namespace TicTacToe
{
    public class GameState
    {
        public bool GameFinished;
        public bool HasWinner;
        public CellValue Winner;
        public WinLinePosition? Position;

        public GameState(bool gameFinished,
            bool hasWinner = false,
            CellValue winner = CellValue.Empty,
            WinLinePosition? position = null
        )
        {
            GameFinished = gameFinished;
            HasWinner = hasWinner;
            Winner = winner;
            Position = position;
        }
    }
}