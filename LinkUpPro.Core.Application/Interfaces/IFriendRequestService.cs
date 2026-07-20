using LinkUpPro.Core.Application.Common;
using LinkUpPro.Core.Application.DTOs.Friends;
using LinkUpPro.Core.Domain.Entities;

namespace LinkUpPro.Core.Application.Interfaces
{
    public interface IFriendRequestService : IGenericService<FriendRequestDto, FriendRequest, int>
    {
        Task<Result> SendRequestAsync(string senderId, string receiverId);
        Task<Result> AcceptRequestAsync(int requestId, string receiverId);
        Task<Result> RejectRequestAsync(int requestId, string receiverId);
        Task<Result> CancelRequestAsync(int requestId, string senderId);
        Task<Result> DeleteFromHistoryAsync(int requestId, string senderId);
        Task<Result<List<FriendRequestDto>>> GetPendingReceivedRequestsAsync(string receiverId);
        Task<Result<List<FriendRequestDto>>> GetSentRequestsHistoryAsync(string senderId);
        Task<Result<int>> GetPendingReceivedRequestsCountAsync(string receiverId);
        Task<Result<List<FriendDto>>> GetEligibleUsersForRequestAsync(string userId, string? searchUsername = null);
    }
}
