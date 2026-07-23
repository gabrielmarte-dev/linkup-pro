using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Interfaces;
using LinkUpPro.Core.Domain.Enums;
using LinkUpPro.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace LinkUpPro.Infrastructure.Persistence.Repositories
{
    public class BattleshipRepository : GenericRepository<BattleshipMatch, int>, IBattleshipRepository
    {
        public BattleshipRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<List<BattleshipMatch>> GetActiveMatchesForUserAsync(string userId)
        {
            return await _context.Set<BattleshipMatch>()
                .Include(m => m.Player1)
                .Include(m => m.Player2)
                .Where(m => m.State != MatchState.Finished && (m.Player1Id == userId || m.Player2Id == userId))
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<BattleshipMatch>> GetMatchHistoryForUserAsync(string userId)
        {
            return await _context.Set<BattleshipMatch>()
                .Include(m => m.Player1)
                .Include(m => m.Player2)
                .Include(m => m.Winner)
                .Where(m => m.State == MatchState.Finished && (m.Player1Id == userId || m.Player2Id == userId))
                .OrderByDescending(m => m.FinishedAt)
                .ToListAsync();
        }

        public async Task<BattleshipMatch?> GetMatchDetailsAsync(int matchId)
        {
            return await _context.Set<BattleshipMatch>()
                .Include(m => m.Player1)
                .Include(m => m.Player2)
                .Include(m => m.Winner)
                .Include(m => m.Ships)
                .Include(m => m.Attacks)
                .FirstOrDefaultAsync(m => m.Id == matchId);
        }

        public async Task<bool> HasActiveMatchBetweenUsersAsync(string userId1, string userId2)
        {
            return await _context.Set<BattleshipMatch>()
                .AnyAsync(m => m.State != MatchState.Finished &&
                               ((m.Player1Id == userId1 && m.Player2Id == userId2) ||
                                (m.Player1Id == userId2 && m.Player2Id == userId1)));
        }
    }
}
