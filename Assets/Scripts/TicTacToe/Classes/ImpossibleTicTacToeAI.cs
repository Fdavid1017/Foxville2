using System;
using UnityEngine;

namespace TicTacToe
{
    /// <summary>
    /// Implements the Minimax algorithm to find the best move for the AI.
    /// </summary>
    public class ImpossibleTicTacToeAI : TicTacToeAIBase
    {
        public override Vector2 GetNextMove(CellValue[,] board, CellValue ai, CellValue enemy)
        {
            int bestScore = int.MinValue;
            Vector2 bestMove = new Vector2(-1, -1);

            for (int x = 0; x < 3; x++)
            {
                for (int y = 0; y < 3; y++)
                {
                    if (board[x, y] == CellValue.Empty)
                    {
                        board[x, y] = ai;
                        int score = Minimax(board, false, ai, enemy);
                        board[x, y] = CellValue.Empty;

                        if (score > bestScore)
                        {
                            bestScore = score;
                            bestMove = new Vector2(x, y);
                        }
                    }
                }
            }

            return bestMove;
        }

        private int Minimax(CellValue[,] board, bool isMaximizing, CellValue ai, CellValue enemy)
        {
            var boardController = new BoardController(board);
            CellValue winner = boardController.CheckWin().Winner;
            if (winner == ai) return 10;
            if (winner == enemy) return -10;
            if (boardController.IsFull) return 0;

            if (isMaximizing)
            {
                int bestScore = int.MinValue;
                for (int x = 0; x < 3; x++)
                {
                    for (int y = 0; y < 3; y++)
                    {
                        if (board[x, y] == CellValue.Empty)
                        {
                            board[x, y] = ai;
                            int score = Minimax(board, false, ai, enemy);
                            board[x, y] = CellValue.Empty;
                            bestScore = Math.Max(score, bestScore);
                        }
                    }
                }

                return bestScore;
            }
            else
            {
                int bestScore = int.MaxValue;
                for (int x = 0; x < 3; x++)
                {
                    for (int y = 0; y < 3; y++)
                    {
                        if (board[x, y] == CellValue.Empty)
                        {
                            board[x, y] = enemy;
                            int score = Minimax(board, true, ai, enemy);
                            board[x, y] = CellValue.Empty;
                            bestScore = Math.Min(score, bestScore);
                        }
                    }
                }

                return bestScore;
            }
        }
    }
}