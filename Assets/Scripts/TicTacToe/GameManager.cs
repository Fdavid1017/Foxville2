using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace TicTacToe
{
    public class GameManager : SingletonBehaviour<GameManager>
    {
        private CellValue[,] board = new CellValue[3, 3]
        {
            { CellValue.Empty, CellValue.Empty, CellValue.Empty },
            { CellValue.Empty, CellValue.Empty, CellValue.Empty },
            { CellValue.Empty, CellValue.Empty, CellValue.Empty }
        };

        private CellValue currentPlayer = CellValue.X;

        [HideInInspector]
        public UnityEvent<(int x, int y, CellValue state)> onCellChange = new();

        [HideInInspector]
        public UnityEvent<WinLinePosition?> onGameEnded = new();

        public void MakeMove(int x, int y)
        {
            if (currentPlayer == CellValue.Empty)
            {
                Debug.LogError("Game is over, cannot make a move.");
                return;
            }

            board[x, y] = currentPlayer;
            onCellChange?.Invoke((x, y, currentPlayer));
            currentPlayer = currentPlayer == CellValue.X ? CellValue.O : CellValue.X;

            var result = CheckWin();

            if (result.GameFinished)
            {
                Debug.Log(result);
                currentPlayer = CellValue.Empty;
                onGameEnded?.Invoke(result.Position);
            }
        }

        internal GameState CheckWin()
        {
            // Check rows, columns, and diagonals for a win
            for (int i = 0; i < 3; i++)
            {
                if (board[i, 0] == board[i, 1] && board[i, 1] == board[i, 2] && board[i, 0] != CellValue.Empty)
                {
                    return new(true, true, board[i, 0], (WinLinePosition)i);
                }

                if (board[0, i] == board[1, i] && board[1, i] == board[2, i] && board[0, i] != CellValue.Empty)
                {
                    return new(true, true, board[0, i], (WinLinePosition)(i + 3));
                }
            }

            if (board[0, 0] == board[1, 1] && board[1, 1] == board[2, 2] && board[0, 0] != CellValue.Empty)
            {
                return new(true, true, board[0, 0], WinLinePosition.DiagonalTLBR);
            }

            if (board[0, 2] == board[1, 1] && board[1, 1] == board[2, 0] && board[0, 2] != CellValue.Empty)
            {
                return new(true, true, board[0, 2], WinLinePosition.DiagonalBLTR);
            }

            // Check if has empty cells
            bool hasEmptyCells = board.Cast<CellValue>().Any(x => x == CellValue.Empty);
            return new(!hasEmptyCells, false, CellValue.Empty, null);
        }
    }
}