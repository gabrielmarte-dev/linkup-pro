using LinkUpPro.Core.Domain.Entities;

namespace LinkUpPro.Core.Domain.Interfaces
{
    public interface IFriendRequestRepository : IGenericRepository<FriendRequest, int>
    {
        Task<FriendRequest?> GetPendingRequestAsync(string senderId, string receiverId);
        Task<bool> HasAnyPendingRequestAsync(string userId1, string userId2);
        Task<List<FriendRequest>> GetPendingReceivedRequestsAsync(string receiverId);
        Task<List<FriendRequest>> GetSentRequestsHistoryAsync(string senderId);
        Task<int> CountPendingReceivedRequestsAsync(string receiverId);
    }
}
