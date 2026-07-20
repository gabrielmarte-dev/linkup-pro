namespace LinkUpPro.Core.Application.ViewModels.Battleship
{
    public class SetupBoardViewModel
    {
        public int MatchId { get; set; }
        public bool WaitingForOpponent { get; set; }
        public bool HasPatrolBoat { get; set; }
        public bool HasSubmarine { get; set; }
        public bool HasDestroyer { get; set; }
        public bool HasBattleship { get; set; }
        public bool HasCarrier { get; set; }
        
        // Matriz 12x12 (1-indexed, usar 13x13) para indicar celdas ocupadas por barcos propios
        public bool[,] OwnBoard { get; set; } = new bool[13, 13];
    }
}
