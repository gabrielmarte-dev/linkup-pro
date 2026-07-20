using AutoMapper;
using LinkUpPro.Core.Application.Common;
using LinkUpPro.Core.Application.DTOs.Notifications;
using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Interfaces;
using LinkUpPro.Core.Domain.Enums;

namespace LinkUpPro.Core.Application.Services
{
    public class NotificationService : GenericService<NotificationDto, Notification, int>, INotificationService
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IUserRepository _userRepository;
        private readonly IFriendshipRepository _friendshipRepository;
        private readonly IPostReactionRepository _postReactionRepository;

        public NotificationService(
            INotificationRepository notificationRepository,
            IUserRepository userRepository,
            IFriendshipRepository friendshipRepository,
            IPostReactionRepository postReactionRepository,
            IMapper mapper) : base(notificationRepository, mapper)
        {
            _notificationRepository = notificationRepository;
            _userRepository = userRepository;
            _friendshipRepository = friendshipRepository;
            _postReactionRepository = postReactionRepository;
        }

        public async Task<Result<List<NotificationDto>>> GetUserNotificationsAsync(string userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null || !user.IsActive)
            {
                return Result<List<NotificationDto>>.Failure("El usuario no existe o está inactivo.");
            }

            var notifications = await _notificationRepository.GetUserNotificationsAsync(userId);
            var dtos = new List<NotificationDto>();

            foreach (var n in notifications)
            {
                // Solo mostrar si el actor sigue activo
                if (n.Actor != null && n.Actor.IsActive)
                {
                    var dto = _mapper.Map<NotificationDto>(n);
                    dto.IsFriendWithCurrentUser = await _friendshipRepository.AreFriendsAsync(userId, n.ActorId);
                    dtos.Add(dto);
                }
            }

            return Result<List<NotificationDto>>.Success(dtos);
        }

        public async Task<Result> MarkAllAsReadAsync(string userId)
        {
            await _notificationRepository.MarkAllAsReadAsync(userId);
            return Result.Success();
        }

        public async Task<Result> MarkAsReadAsync(int notificationId, string userId)
        {
            var notification = await _notificationRepository.GetByIdAsync(notificationId);
            if (notification == null || notification.RecipientId != userId)
            {
                return Result.Failure("La notificación no está disponible.");
            }

            notification.IsRead = true;
            await _notificationRepository.UpdateAsync(notification, notification.Id);
            return Result.Success();
        }

        public async Task<Result<int>> GetUnreadNotificationsCountAsync(string userId)
        {
            var notifications = await _notificationRepository.GetUserNotificationsAsync(userId);
            var count = notifications.Count(n => !n.IsRead && n.Actor != null && n.Actor.IsActive);
            return Result<int>.Success(count);
        }

        public async Task CreateNotificationAsync(string recipientId, string actorId, NotificationActivityType activityType, int relatedPostId)
        {
            // Filtro de Auto-Generacion: No notificar a uno mismo
            if (recipientId == actorId) return;

            var actor = await _userRepository.GetByIdAsync(actorId);
            if (actor == null || !actor.IsActive) return;

            var recipient = await _userRepository.GetByIdAsync(recipientId);
            if (recipient == null || !recipient.IsActive) return;

            var actorUsername = actor.UserName;

            // Caso especial: Actualizacion en Reacciones
            if (activityType == NotificationActivityType.Reaction)
            {
                var reaction = await _postReactionRepository.GetByKeysAsync(relatedPostId, actorId);
                if (reaction == null) return;

                var reactionStr = reaction.ReactionType == ReactionType.Like ? "Me gusta" : "No me gusta";
                var description = $"{actorUsername} reaccionó con {reactionStr} a tu publicación.";

                var existing = await _notificationRepository.GetPendingReactionNotificationAsync(recipientId, actorId, relatedPostId);
                if (existing != null)
                {
                    // Actualizar notificacion existente
                    existing.Description = description;
                    existing.CreatedAt = DateTime.UtcNow;
                    await _notificationRepository.UpdateAsync(existing, existing.Id);
                    return;
                }

                // Crear nueva
                var newNotif = new Notification
                {
                    RecipientId = recipientId,
                    ActorId = actorId,
                    ActivityType = activityType,
                    Description = description,
                    RelatedPostId = relatedPostId,
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                };
                await _notificationRepository.AddAsync(newNotif);
            }
            else
            {
                // Para Comentarios y Respuestas
                string description = string.Empty;
                if (activityType == NotificationActivityType.Comment)
                {
                    description = $"{actorUsername} comentó tu publicación.";
                }
                else if (activityType == NotificationActivityType.Reply)
                {
                    description = $"{actorUsername} respondió a tu comentario.";
                }

                var newNotif = new Notification
                {
                    RecipientId = recipientId,
                    ActorId = actorId,
                    ActivityType = activityType,
                    Description = description,
                    RelatedPostId = relatedPostId,
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                };
                await _notificationRepository.AddAsync(newNotif);
            }
        }
    }
}
