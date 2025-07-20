using System.Linq;
using UnityEngine;
using Random = System.Random;

namespace TicTacToe
{
    /// <summary>
    /// Easy difficulty AI for tic tac toe
    /// Moves randomly to an empty cell.
    /// </summary>
    public class EasyTicTacToeAI : TicTacToeAIBase
    {
        public override Vector2 GetNextMove(CellValue[,] board, CellValue ai, CellValue enemy)
        {
            ValidateBoard(board);

            var emptyPositions = new System.Collections.Generic.List<Vector2>();
            for (byte i = 0; i < 3; i++)
            {
                for (byte j = 0; j < 3; j++)
                {
                    if (board[i, j] == CellValue.Empty)
                    {
                        emptyPositions.Add(new Vector2(i, j));
                    }
                }
            }

            var rand = new Random();
            var choice = emptyPositions[rand.Next(emptyPositions.Count)];
            return choice;
        }
    }
}