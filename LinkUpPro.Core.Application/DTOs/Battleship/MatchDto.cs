using LinkUpPro.Core.Domain.Enums;

namespace LinkUpPro.Core.Application.DTOs.Battleship
{
    public class MatchDto
    {
        public int Id { get; set; }
        public string Player1Id { get; set; } = string.Empty;
        public string Player1Username { get; set; } = string.Empty;
        public string Player1FirstName { get; set; } = string.Empty;
        public string Player1LastName { get; set; } = string.Empty;
        public string Player1ProfilePicture { get; set; } = string.Empty;

        public string Player2Id { get; set; } = string.Empty;
        public string Player2Username { get; set; } = string.Empty;
        public string Player2FirstName { get; set; } = string.Empty;
        public string Player2LastName { get; set; } = string.Empty;
        public string Player2ProfilePicture { get; set; } = string.Empty;

        public MatchState State { get; set; }
        public string? CurrentTurnUserId { get; set; }
        public DateTime? LastTurnDate { get; set; }
        
        public string? WinnerId { get; set; }
        public string? WinnerUsername { get; set; }
        public WinnerReason? WinnerReason { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? FinishedAt { get; set; }

        public List<MatchShipDto> Ships { get; set; } = new();
        public List<MatchAttackDto> Attacks { get; set; } = new();
    }
}
