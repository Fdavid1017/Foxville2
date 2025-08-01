using UnityEngine;

namespace TicTacToe
{
    public interface ITicTacToeAI
    {
        /// <summary>
        ///     Get the next move for the AI based on the current board state.
        /// </summary>
        /// <param name="board">Board with the current state of the game</param>
        /// <param name="ai">Ai player's sign</param>
        /// <param name="enemy">Enemy player's sign</param>
        /// <returns>Selected position by the ai to play</returns>
        Vector2 GetNextMove(CellValue[,] board, CellValue ai, CellValue enemy);
    }
}