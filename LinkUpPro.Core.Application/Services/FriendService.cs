using AutoMapper;
using LinkUpPro.Core.Application.Common;
using LinkUpPro.Core.Application.DTOs.Friends;
using LinkUpPro.Core.Application.Interfaces;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Interfaces;
using LinkUpPro.Core.Domain.Enums;

namespace LinkUpPro.Core.Application.Services
{
    public class FriendService : GenericService<FriendDto, Friendship, string>, IFriendService
    {
        private readonly IFriendshipRepository _friendshipRepository;
        private readonly IUserRepository _userRepository;

        public FriendService(
            IFriendshipRepository friendshipRepository,
            IUserRepository userRepository,
            IMapper mapper) : base(friendshipRepository, mapper)
        {
            _friendshipRepository = friendshipRepository;
            _userRepository = userRepository;
        }

        public async Task<Result<List<FriendDto>>> GetFriendsListAsync(string userId, string? searchName = null)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null || !user.IsActive)
            {
                return Result<List<FriendDto>>.Failure("El usuario no existe o está inactivo.");
            }

            var friendships = await _friendshipRepository.GetFriendsListAsync(userId, searchName);
            var list = new List<FriendDto>();
            foreach (var f in friendships)
            {
                var friend = f.UserId1 == userId ? f.User2 : f.User1;
                var mutualCountResult = await GetMutualFriendsCountAsync(userId, friend.Id);
                list.Add(new FriendDto
                {
                    Id = friend.Id,
                    FirstName = friend.FirstName,
                    LastName = friend.LastName,
                    Username = friend.UserName,
                    ProfilePicturePath = friend.ProfilePicturePath,
                    MutualFriendsCount = mutualCountResult.Value
                });
            }
            return Result<List<FriendDto>>.Success(list);
        }

        public async Task<Result> RemoveFriendAsync(string userId, string friendId)
        {
            var friendship = await _friendshipRepository.GetByIdsAsync(userId, friendId);
            if (friendship == null || friendship.Status != FriendshipStatus.Active)
            {
                return Result.Failure("La amistad seleccionada ya no se encuentra disponible.");
            }

            var user = await _userRepository.GetByIdAsync(userId);
            var friend = await _userRepository.GetByIdAsync(friendId);
            if (user == null || !user.IsActive || friend == null || !friend.IsActive)
            {
                return Result.Failure("La amistad seleccionada ya no se encuentra disponible.");
            }

            friendship.Status = FriendshipStatus.Deleted;
            friendship.UpdatedAt = DateTime.UtcNow;

            await _friendshipRepository.UpdateAsync(friendship, friendship.UserId1);
            return Result.Success();
        }

        public async Task<Result<List<FriendDto>>> GetMutualFriendsAsync(string userId, string friendId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            var friend = await _userRepository.GetByIdAsync(friendId);
            if (user == null || !user.IsActive || friend == null || !friend.IsActive)
            {
                return Result<List<FriendDto>>.Failure("No posee permisos para realizar esta acción.");
            }

            var areFriends = await _friendshipRepository.AreFriendsAsync(userId, friendId);
            if (!areFriends)
            {
                return Result<List<FriendDto>>.Failure("No posee permisos para realizar esta acción.");
            }

            var friends1 = await GetFriendsIdsAsync(userId);
            var friends2 = await GetFriendsIdsAsync(friendId);
            friends1.IntersectWith(friends2);
            friends1.Remove(userId);
            friends1.Remove(friendId);

            var list = new List<FriendDto>();
            foreach (var id in friends1)
            {
                var commonFriend = await _userRepository.GetByIdAsync(id);
                if (commonFriend != null && commonFriend.IsActive)
                {
                    var mutualCount = await GetMutualFriendsCountAsync(userId, commonFriend.Id);
                    list.Add(new FriendDto
                    {
                        Id = commonFriend.Id,
                        FirstName = commonFriend.FirstName,
                        LastName = commonFriend.LastName,
                        Username = commonFriend.UserName,
                        ProfilePicturePath = commonFriend.ProfilePicturePath,
                        MutualFriendsCount = mutualCount.Value
                    });
                }
            }

            // Ordenar alfabeticamente
            var orderedList = list.OrderBy(f => $"{f.FirstName} {f.LastName}").ToList();
            return Result<List<FriendDto>>.Success(orderedList);
        }

        public async Task<Result<int>> GetMutualFriendsCountAsync(string userId1, string userId2)
        {
            var friends1 = await GetFriendsIdsAsync(userId1);
            var friends2 = await GetFriendsIdsAsync(userId2);
            friends1.IntersectWith(friends2);
            friends1.Remove(userId1);
            friends1.Remove(userId2);
            return Result<int>.Success(friends1.Count);
        }

        public async Task<Result<int>> GetFriendsCountAsync(string userId)
        {
            var friendships = await _friendshipRepository.GetFriendsListAsync(userId);
            return Result<int>.Success(friendships.Count);
        }

        private async Task<HashSet<string>> GetFriendsIdsAsync(string userId)
        {
            var friendships = await _friendshipRepository.GetFriendsListAsync(userId);
            var ids = new HashSet<string>();
            foreach (var f in friendships)
            {
                ids.Add(f.UserId1 == userId ? f.UserId2 : f.UserId1);
            }
            return ids;
        }
    }
}
