using LinkUpPro.Core.Domain.Enums;

namespace LinkUpPro.Core.Domain.Entities
{
    public class MatchShip
    {
        public int Id { get; set; }
        public int MatchId { get; set; }
        public string PlayerId { get; set; } = string.Empty;
        public ShipType ShipType { get; set; }
        public int OriginRow { get; set; }
        public int OriginCol { get; set; }
        public ShipDirection Direction { get; set; }

        // Navigation properties
        public BattleshipMatch Match { get; set; } = null!;
        public User Player { get; set; } = null!;
    }
}
