using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Interfaces;
using LinkUpPro.Core.Domain.Enums;
using LinkUpPro.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public class FriendRequestRepository : GenericRepository<FriendRequest, int>, IFriendRequestRepository
    {
        public FriendRequestRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<FriendRequest?> GetPendingRequestAsync(string senderId, string receiverId)
        {
            return await _context.FriendRequests
                .FirstOrDefaultAsync(r => r.SenderId == senderId && r.ReceiverId == receiverId && r.State == FriendRequestState.Pending);
        }

        public async Task<bool> HasAnyPendingRequestAsync(string userId1, string userId2)
        {
            return await _context.FriendRequests
                .AnyAsync(r => ((r.SenderId == userId1 && r.ReceiverId == userId2) || 
                                (r.SenderId == userId2 && r.ReceiverId == userId1)) && 
                               r.State == FriendRequestState.Pending);
        }

        public async Task<List<FriendRequest>> GetPendingReceivedRequestsAsync(string receiverId)
        {
            return await _context.FriendRequests
                .Include(r => r.Sender)
                .Where(r => r.ReceiverId == receiverId && r.State == FriendRequestState.Pending && r.Sender.IsActive)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<FriendRequest>> GetSentRequestsHistoryAsync(string senderId)
        {
            return await _context.FriendRequests
                .Include(r => r.Receiver)
                .Where(r => r.SenderId == senderId && r.IsVisibleForSender && r.Receiver.IsActive && r.State != FriendRequestState.Cancelled)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<int> CountPendingReceivedRequestsAsync(string receiverId)
        {
            return await _context.FriendRequests
                .CountAsync(r => r.ReceiverId == receiverId && r.State == FriendRequestState.Pending && r.Sender.IsActive);
        }
    }
}
