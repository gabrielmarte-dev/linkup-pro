using LinkUpPro.Core.Application.Common;
using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Interfaces;
using LinkUpPro.Core.Domain.Enums;

namespace LinkUpPro.Core.Application.Services
{
    public class PostReactionService : IPostReactionService
    {
        private readonly IPostReactionRepository _postReactionRepository;
        private readonly IPostRepository _postRepository;
        private readonly IFriendshipRepository _friendshipRepository;
        private readonly INotificationService _notificationService;

        public PostReactionService(
            IPostReactionRepository postReactionRepository,
            IPostRepository postRepository,
            IFriendshipRepository friendshipRepository,
            INotificationService notificationService)
        {
            _postReactionRepository = postReactionRepository;
            _postRepository = postRepository;
            _friendshipRepository = friendshipRepository;
            _notificationService = notificationService;
        }

        public async Task<Result> ReactAsync(string userId, int postId, ReactionType reactionType)
        {
            var post = await _postRepository.GetByIdAsync(postId);
            if (post == null || post.IsDeleted)
            {
                return Result.Failure("La publicación no se encuentra disponible.");
            }

            // Validar acceso segun privacidad
            if (post.UserId != userId)
            {
                if (post.Privacy == PostPrivacy.OnlyMe)
                {
                    return Result.Failure("No posee permisos para realizar esta acción.");
                }

                if (post.Privacy == PostPrivacy.FriendsOnly)
                {
                    var areFriends = await _friendshipRepository.AreFriendsAsync(userId, post.UserId);
                    if (!areFriends)
                    {
                        return Result.Failure("No posee permisos para realizar esta acción.");
                    }
                }
            }

            var existing = await _postReactionRepository.GetByKeysAsync(postId, userId);
            if (existing == null)
            {
                var newReaction = new PostReaction
                {
                    PostId = postId,
                    UserId = userId,
                    ReactionType = reactionType,
                    CreatedAt = DateTime.UtcNow
                };
                await _postReactionRepository.AddAsync(newReaction);
            }
            else
            {
                if (existing.ReactionType != reactionType)
                {
                    existing.ReactionType = reactionType;
                    await _postReactionRepository.UpdateAsync(existing, string.Empty);
                }
            }

            // Generar o actualizar notificacion al autor del post (si es otro usuario)
            if (post.UserId != userId)
            {
                await _notificationService.CreateNotificationAsync(post.UserId, userId, NotificationActivityType.Reaction, postId);
            }

            return Result.Success();
        }

        public async Task<Result> RemoveReactionAsync(string userId, int postId)
        {
            var existing = await _postReactionRepository.GetByKeysAsync(postId, userId);
            if (existing != null)
            {
                await _postReactionRepository.DeleteAsync(existing);
            }
            return Result.Success();
        }
    }
}
