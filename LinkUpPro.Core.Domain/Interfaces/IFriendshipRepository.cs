using LinkUpPro.Core.Domain.Entities;

namespace LinkUpPro.Core.Domain.Interfaces
{
    public interface IFriendshipRepository : IGenericRepository<Friendship, string>
    {
        Task<Friendship?> GetByIdsAsync(string userId1, string userId2);
        Task<List<Friendship>> GetFriendsListAsync(string userId, string? searchName = null);
        Task<bool> AreFriendsAsync(string userId1, string userId2);
        Task AcceptRequestTransactionAsync(FriendRequest request, Friendship friendship, bool isNewFriendship);
    }
}
