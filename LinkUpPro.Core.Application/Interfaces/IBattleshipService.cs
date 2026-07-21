using LinkUpPro.Core.Application.DTOs.Battleship;
using LinkUpPro.Core.Domain.Entities;
using LinkUpPro.Core.Domain.Enums;
using LinkUpPro.Core.Application.Common;

using LinkUpPro.Core.Application.ViewModels.Battleship;

namespace LinkUpPro.Core.Application.Interfaces
{
    public interface IBattleshipService : IGenericService<MatchDto, BattleshipMatch, int>
    {
        Task<Result<List<MatchDto>>> GetActiveMatchesForUserAsync(string userId);
        Task<Result<List<MatchDto>>> GetMatchHistoryForUserAsync(string userId);
        Task<Result<MatchDto>> GetMatchDetailsAsync(int matchId, string userId);
        Task<Result<MatchDto>> CreateMatchAsync(string creatorUserId, string opponentUserId);
        Task<Result<MatchShipDto>> PositionShipAsync(int matchId, string userId, ShipType shipType, int originRow, int originCol, ShipDirection direction);
        Task<Result<MatchAttackDto>> AttackCellAsync(int matchId, string userId, int row, int col);
        Task<Result<bool>> SurrenderMatchAsync(int matchId, string userId);
        Task CheckAndProcessTimeoutsAsync(string userId);
        
        Task<Result<SetupBoardViewModel>> GetSetupBoardViewModelAsync(int matchId, string userId);
        Task<Result<PlayViewModel>> GetPlayViewModelAsync(int matchId, string userId);
        Task<Result<MatchDetailsViewModel>> GetMatchDetailsViewModelAsync(int matchId, string userId);
    }
}
