namespace LinkUpPro.Core.Application.ViewModels.Battleship
{
    public class MatchDetailsViewModel
    {
        public int MatchId { get; set; }
        public string OpponentName { get; set; } = string.Empty;
        public string OpponentUsername { get; set; } = string.Empty;
        public string WinnerDisplay { get; set; } = string.Empty;
        public string OutcomeText { get; set; } = string.Empty;
        public string OutcomeClass { get; set; } = string.Empty;
        public string ReasonText { get; set; } = string.Empty;
        public int DurationHours { get; set; }

        // Tablero de Ataque Propio (Disparos a oponente): ' ' = Vacio, 'M' = Fallo, 'H' = Acierto
        public char[,] AttackBoard { get; set; } = new char[13, 13];

        // Tablero de Ataques del Rival (Disparos recibidos): ' ' = Vacio, 'M' = Fallo, 'H' = Acierto
        public char[,] OpponentAttacksBoard { get; set; } = new char[13, 13];

        // Mi Posicionamiento Original: true = Ocupado por barco, false = Vacio
        public bool[,] OwnShipsBoard { get; set; } = new bool[13, 13];
    }
}
