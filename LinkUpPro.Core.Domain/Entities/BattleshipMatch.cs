using LinkUpPro.Core.Domain.Enums;

namespace LinkUpPro.Core.Domain.Entities
{
    public class BattleshipMatch
    {
        public int Id { get; set; }
        public string Player1Id { get; set; } = string.Empty;
        public string Player2Id { get; set; } = string.Empty;
        public MatchState State { get; set; }
        public string? CurrentTurnUserId { get; set; }
        public DateTime? LastTurnDate { get; set; }
        public string? WinnerId { get; set; }
        public WinnerReason? WinnerReason { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? FinishedAt { get; set; }

        // Navigation properties
        public User Player1 { get; set; } = null!;
        public User Player2 { get; set; } = null!;
        public User? Winner { get; set; }
        public ICollection<MatchShip> Ships { get; set; } = new List<MatchShip>();
        public ICollection<MatchAttack> Attacks { get; set; } = new List<MatchAttack>();
    }
}
