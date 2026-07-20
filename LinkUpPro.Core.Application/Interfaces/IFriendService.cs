using LinkUpPro.Core.Application.Common;
using LinkUpPro.Core.Application.DTOs.Friends;
using LinkUpPro.Core.Domain.Entities;

namespace LinkUpPro.Core.Application.Interfaces
{
    public interface IFriendService : IGenericService<FriendDto, Friendship, string>
    {
        Task<Result<List<FriendDto>>> GetFriendsListAsync(string userId, string? searchName = null);
        Task<Result> RemoveFriendAsync(string userId, string friendId);
        Task<Result<List<FriendDto>>> GetMutualFriendsAsync(string userId, string friendId);
        Task<Result<int>> GetMutualFriendsCountAsync(string userId1, string userId2);
        Task<Result<int>> GetFriendsCountAsync(string userId);
    }
}
