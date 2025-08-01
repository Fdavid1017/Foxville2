namespace TicTacToe
{
    public class GameState
    {
        public bool GameFinished;
        public WinLinePosition? Position;
        public CellValue Winner;

        public GameState(bool gameFinished,
            CellValue winner = CellValue.Empty,
            WinLinePosition? position = null
        )
        {
            GameFinished = gameFinished;
            Winner = winner;
            Position = position;
        }

        public override string ToString()
        {
            return $"GameFinished: {GameFinished}, " +
                   $"Winner: {Winner}, " +
                   $"Position: {Position}";
        }
    }
}