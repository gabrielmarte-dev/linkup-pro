namespace LinkUpPro.Core.Domain.Entities
{
    public class MatchAttack
    {
        public int Id { get; set; }
        public int MatchId { get; set; }
        public string AttackerId { get; set; } = string.Empty;
        public int TargetRow { get; set; }
        public int TargetCol { get; set; }
        public bool IsHit { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation properties
        public BattleshipMatch Match { get; set; } = null!;
        public User Attacker { get; set; } = null!;
    }
}
