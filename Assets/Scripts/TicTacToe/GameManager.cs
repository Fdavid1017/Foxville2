using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace TicTacToe
{
    public class GameManager : MonoBehaviour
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

            if (result.gameFinished)
            {
                Debug.Log(result);
                currentPlayer = CellValue.Empty;
                onGameEnded?.Invoke(result.position);
            }
        }

        internal (bool gameFinished, bool hasWinner, WinLinePosition? position, CellValue winner) CheckWin()
        {
            // Check rows, columns, and diagonals for a win
            for (int i = 0; i < 3; i++)
            {
                if (board[i, 0] == board[i, 1] && board[i, 1] == board[i, 2] && board[i, 0] != CellValue.Empty)
                {
                    return (true, true, (WinLinePosition)i, board[i, 0]);
                }

                if (board[0, i] == board[1, i] && board[1, i] == board[2, i] && board[0, i] != CellValue.Empty)
                {
                    return (true, true, (WinLinePosition)(i + 3), board[0, i]);
                }
            }

            if (board[0, 0] == board[1, 1] && board[1, 1] == board[2, 2] && board[0, 0] != CellValue.Empty)
            {
                return (true, true, WinLinePosition.DiagonalTLBR, board[0, 0]);
            }

            if (board[0, 2] == board[1, 1] && board[1, 1] == board[2, 0] && board[0, 2] != CellValue.Empty)
            {
                return (true, true, WinLinePosition.DiagonalBLTR, board[0, 2]);
            }

            // Check if has empty cells
            bool hasEmptyCells = board.Cast<CellValue>().Any(x => x == CellValue.Empty);
            return (!hasEmptyCells, false, null, CellValue.Empty);
        }
    }
}