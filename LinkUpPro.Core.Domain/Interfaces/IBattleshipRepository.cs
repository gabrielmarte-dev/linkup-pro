using LinkUpPro.Core.Domain.Entities;

namespace LinkUpPro.Core.Domain.Interfaces
{
    public interface IBattleshipRepository : IGenericRepository<BattleshipMatch, int>
    {
        Task<List<BattleshipMatch>> GetActiveMatchesForUserAsync(string userId);
        Task<List<BattleshipMatch>> GetMatchHistoryForUserAsync(string userId);
        Task<BattleshipMatch?> GetMatchDetailsAsync(int matchId);
        Task<bool> HasActiveMatchBetweenUsersAsync(string userId1, string userId2);
    }
}
