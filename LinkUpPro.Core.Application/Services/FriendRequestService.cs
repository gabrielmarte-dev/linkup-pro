using AutoMapper;
using LinkUpPro.Core.Application.Common;
using LinkUpPro.Core.Application.DTOs.Friends;
using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Interfaces;
using LinkUpPro.Core.Domain.Enums;

namespace LinkUpPro.Core.Application.Services
{
    public class FriendRequestService : GenericService<FriendRequestDto, FriendRequest, int>, IFriendRequestService
    {
        private readonly IFriendRequestRepository _friendRequestRepository;
        private readonly IFriendshipRepository _friendshipRepository;
        private readonly IUserRepository _userRepository;
        private readonly IFriendService _friendService;

        public FriendRequestService(
            IFriendRequestRepository friendRequestRepository,
            IFriendshipRepository friendshipRepository,
            IUserRepository userRepository,
            IFriendService friendService,
            IMapper mapper) : base(friendRequestRepository, mapper)
        {
            _friendRequestRepository = friendRequestRepository;
            _friendshipRepository = friendshipRepository;
            _userRepository = userRepository;
            _friendService = friendService;
        }

        public async Task<Result> SendRequestAsync(string senderId, string receiverId)
        {
            if (senderId == receiverId)
            {
                return Result.Failure("No puede enviarse una solicitud de amistad a sí mismo.");
            }

            var sender = await _userRepository.GetByIdAsync(senderId);
            var receiver = await _userRepository.GetByIdAsync(receiverId);
            if (sender == null || !sender.IsActive || receiver == null || !receiver.IsActive)
            {
                return Result.Failure("No se puede enviar la solicitud porque uno de los usuarios se encuentra inactivo.");
            }

            var areFriends = await _friendshipRepository.AreFriendsAsync(senderId, receiverId);
            if (areFriends)
            {
                return Result.Failure("Este usuario ya forma parte de su lista de amigos.");
            }

            var hasPendingSender = await _friendRequestRepository.GetPendingRequestAsync(senderId, receiverId);
            if (hasPendingSender != null)
            {
                return Result.Failure("Ya envió una solicitud de amistad a este usuario y se encuentra pendiente de respuesta.");
            }

            var hasPendingReceiver = await _friendRequestRepository.GetPendingRequestAsync(receiverId, senderId);
            if (hasPendingReceiver != null)
            {
                return Result.Failure("Este usuario ya le envió una solicitud de amistad. Debe aceptarla o rechazarla desde sus solicitudes pendientes.");
            }

            var request = new FriendRequest
            {
                SenderId = senderId,
                ReceiverId = receiverId,
                State = FriendRequestState.Pending,
                IsVisibleForSender = true,
                CreatedAt = DateTime.UtcNow
            };

            await _friendRequestRepository.AddAsync(request);
            return Result.Success();
        }

        public async Task<Result> AcceptRequestAsync(int requestId, string receiverId)
        {
            var req = await _friendRequestRepository.GetByIdAsync(requestId);
            if (req == null || req.State != FriendRequestState.Pending || req.ReceiverId != receiverId)
            {
                return Result.Failure("Esta solicitud ya no se encuentra disponible para ser aceptada.");
            }

            var sender = await _userRepository.GetByIdAsync(req.SenderId);
            var receiver = await _userRepository.GetByIdAsync(req.ReceiverId);
            if (sender == null || !sender.IsActive || receiver == null || !receiver.IsActive)
            {
                return Result.Failure("No se puede aceptar la solicitud porque uno de los usuarios se encuentra inactivo.");
            }

            var areFriends = await _friendshipRepository.AreFriendsAsync(req.SenderId, req.ReceiverId);
            if (areFriends)
            {
                return Result.Failure("Este usuario ya forma parte de su lista de amigos.");
            }

            // Preparar actualizacion de la solicitud
            req.State = FriendRequestState.Accepted;
            req.RespondedAt = DateTime.UtcNow;

            // Preparar creacion o reactivacion de la amistad
            var friendship = await _friendshipRepository.GetByIdsAsync(req.SenderId, req.ReceiverId);
            bool isNewFriendship = friendship == null;

            if (isNewFriendship)
            {
                var id1 = string.Compare(req.SenderId, req.ReceiverId) < 0 ? req.SenderId : req.ReceiverId;
                var id2 = string.Compare(req.SenderId, req.ReceiverId) < 0 ? req.ReceiverId : req.SenderId;

                friendship = new Friendship
                {
                    UserId1 = id1,
                    UserId2 = id2,
                    Status = FriendshipStatus.Active,
                    CreatedAt = DateTime.UtcNow
                };
            }
            else
            {
                friendship!.Status = FriendshipStatus.Active;
                friendship.UpdatedAt = DateTime.UtcNow;
            }

            try
            {
                // Guardar ambas entidades en una sola transaccion en base de datos
                await _friendshipRepository.AcceptRequestTransactionAsync(req, friendship, isNewFriendship);
            }
            catch
            {
                return Result.Failure("Ocurrió un error al procesar la aceptación de la solicitud.");
            }

            return Result.Success();
        }

        public async Task<Result> RejectRequestAsync(int requestId, string receiverId)
        {
            var req = await _friendRequestRepository.GetByIdAsync(requestId);
            if (req == null || req.State != FriendRequestState.Pending || req.ReceiverId != receiverId)
            {
                return Result.Failure("Esta solicitud ya no se encuentra disponible para ser rechazada.");
            }

            var sender = await _userRepository.GetByIdAsync(req.SenderId);
            var receiver = await _userRepository.GetByIdAsync(req.ReceiverId);
            if (sender == null || !sender.IsActive || receiver == null || !receiver.IsActive)
            {
                return Result.Failure("No se puede rechazar la solicitud porque uno de los usuarios se encuentra inactivo.");
            }

            req.State = FriendRequestState.Rejected;
            req.RespondedAt = DateTime.UtcNow;

            await _friendRequestRepository.UpdateAsync(req, req.Id);
            return Result.Success();
        }

        public async Task<Result> CancelRequestAsync(int requestId, string senderId)
        {
            var req = await _friendRequestRepository.GetByIdAsync(requestId);
            if (req == null || req.State != FriendRequestState.Pending || req.SenderId != senderId)
            {
                return Result.Failure("Esta solicitud ya no se encuentra disponible para ser cancelada.");
            }

            var sender = await _userRepository.GetByIdAsync(req.SenderId);
            var receiver = await _userRepository.GetByIdAsync(req.ReceiverId);
            if (sender == null || !sender.IsActive || receiver == null || !receiver.IsActive)
            {
                return Result.Failure("No se puede cancelar la solicitud porque uno de los usuarios se encuentra inactivo.");
            }

            req.State = FriendRequestState.Cancelled;
            req.RespondedAt = DateTime.UtcNow;

            await _friendRequestRepository.UpdateAsync(req, req.Id);
            return Result.Success();
        }

        public async Task<Result> DeleteFromHistoryAsync(int requestId, string senderId)
        {
            var req = await _friendRequestRepository.GetByIdAsync(requestId);
            if (req == null || req.SenderId != senderId)
            {
                return Result.Failure("La solicitud seleccionada no se encuentra disponible.");
            }

            if (req.State == FriendRequestState.Pending || req.State == FriendRequestState.Cancelled)
            {
                return Result.Failure("Solo puede eliminar del historial solicitudes aceptadas o rechazadas.");
            }

            if (!req.IsVisibleForSender)
            {
                return Result.Failure("La solicitud ya ha sido eliminada del historial.");
            }

            req.IsVisibleForSender = false;
            await _friendRequestRepository.UpdateAsync(req, req.Id);
            return Result.Success();
        }

        public async Task<Result<List<FriendRequestDto>>> GetPendingReceivedRequestsAsync(string receiverId)
        {
            var list = await _friendRequestRepository.GetPendingReceivedRequestsAsync(receiverId);
            var dtos = new List<FriendRequestDto>();

            foreach (var r in list)
            {
                var dto = _mapper.Map<FriendRequestDto>(r);
                var mutual = await _friendService.GetMutualFriendsCountAsync(r.SenderId, r.ReceiverId);
                dto.MutualFriendsCount = mutual.Value;
                dtos.Add(dto);
            }

            return Result<List<FriendRequestDto>>.Success(dtos);
        }

        public async Task<Result<List<FriendRequestDto>>> GetSentRequestsHistoryAsync(string senderId)
        {
            var list = await _friendRequestRepository.GetSentRequestsHistoryAsync(senderId);
            var dtos = new List<FriendRequestDto>();

            foreach (var r in list)
            {
                var dto = _mapper.Map<FriendRequestDto>(r);
                var mutual = await _friendService.GetMutualFriendsCountAsync(r.SenderId, r.ReceiverId);
                dto.MutualFriendsCount = mutual.Value;
                dtos.Add(dto);
            }

            return Result<List<FriendRequestDto>>.Success(dtos);
        }

        public async Task<Result<int>> GetPendingReceivedRequestsCountAsync(string receiverId)
        {
            var count = await _friendRequestRepository.CountPendingReceivedRequestsAsync(receiverId);
            return Result<int>.Success(count);
        }

        public async Task<Result<List<FriendDto>>> GetEligibleUsersForRequestAsync(string userId, string? searchUsername = null)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null || !user.IsActive)
            {
                return Result<List<FriendDto>>.Failure("El usuario no existe o está inactivo.");
            }

            var allActiveUsers = await _userRepository.GetActiveUsersSearchAsync(userId, searchUsername);
            var list = new List<FriendDto>();

            foreach (var otherUser in allActiveUsers)
            {
                var areFriends = await _friendshipRepository.AreFriendsAsync(userId, otherUser.Id);
                if (areFriends) continue;

                var hasPending = await _friendRequestRepository.HasAnyPendingRequestAsync(userId, otherUser.Id);
                if (hasPending) continue;

                var mutualResult = await _friendService.GetMutualFriendsCountAsync(userId, otherUser.Id);
                list.Add(new FriendDto
                {
                    Id = otherUser.Id,
                    FirstName = otherUser.FirstName,
                    LastName = otherUser.LastName,
                    Username = otherUser.UserName,
                    ProfilePicturePath = otherUser.ProfilePicturePath,
                    MutualFriendsCount = mutualResult.Value
                });
            }

            var ordered = list.OrderBy(u => $"{u.FirstName} {u.LastName}").ToList();
            return Result<List<FriendDto>>.Success(ordered);
        }
    }
}
