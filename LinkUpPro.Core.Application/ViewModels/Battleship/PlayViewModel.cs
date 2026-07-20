namespace LinkUpPro.Core.Application.ViewModels.Battleship
{
    public class PlayViewModel
    {
        public int MatchId { get; set; }
        public string OpponentName { get; set; } = string.Empty;
        public string OpponentUsername { get; set; } = string.Empty;
        public bool IsMyTurn { get; set; }
        public string StatusFeedback { get; set; } = string.Empty;

        // Tablero de Ataques: 12x12 grid (1-indexed). ' ' = Vacio, 'M' = Fallo (Agua/Verde), 'H' = Acierto (Rojo)
        public char[,] AttackBoard { get; set; } = new char[13, 13];

        // Mi Tablero: 12x12 grid (1-indexed). ' ' = Vacio, 'S' = Barco intacto, 'H' = Barco alcanzado (Rojo), 'M' = Disparo oponente al agua (Verde)
        public char[,] OwnBoard { get; set; } = new char[13, 13];
    }
}
