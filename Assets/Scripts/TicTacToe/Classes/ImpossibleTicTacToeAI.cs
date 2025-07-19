using System;
using UnityEngine;

namespace TicTacToe
{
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
            CellValue winner = new BoardController(board).CheckWin().Winner;
            if (winner == ai) return 10;
            if (winner == enemy) return -10;
            if (IsBoardFull(board)) return 0;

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

        private CellValue GetWinner_(CellValue[,] board)
        {
            // Sorok és oszlopok
            for (int i = 0; i < 3; i++)
            {
                if (board[i, 0] != CellValue.Empty && board[i, 0] == board[i, 1] && board[i, 1] == board[i, 2])
                    return board[i, 0];
                if (board[0, i] != CellValue.Empty && board[0, i] == board[1, i] && board[1, i] == board[2, i])
                    return board[0, i];
            }

            // Átlók
            if (board[0, 0] != CellValue.Empty && board[0, 0] == board[1, 1] && board[1, 1] == board[2, 2])
                return board[0, 0];

            if (board[0, 2] != CellValue.Empty && board[0, 2] == board[1, 1] && board[1, 1] == board[2, 0])
                return board[0, 2];

            return CellValue.Empty;
        }
    }
}