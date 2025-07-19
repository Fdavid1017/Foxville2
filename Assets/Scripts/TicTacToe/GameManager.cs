using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace TicTacToe
{
    public class GameManager : MonoBehaviour
    {
        private CellState[,] board = new CellState[3, 3]
        {
            { CellState.Empty, CellState.Empty, CellState.Empty },
            { CellState.Empty, CellState.Empty, CellState.Empty },
            { CellState.Empty, CellState.Empty, CellState.Empty }
        };

        private CellState currentPlayer = CellState.X;

        [HideInInspector]
        public UnityEvent<(int x, int y, CellState state)> onCellChange =
            new UnityEvent<(int x, int y, CellState state)>();

        [HideInInspector]
        public UnityEvent<WinLinePosition> onWin = new UnityEvent<WinLinePosition>();

        public void MakeMove(int x, int y)
        {
            if (currentPlayer == CellState.Empty)
            {
                Debug.LogError("Game is over, cannot make a move.");
                return;
            }

            board[x, y] = currentPlayer;
            onCellChange?.Invoke((x, y, currentPlayer));
            currentPlayer = currentPlayer == CellState.X ? CellState.O : CellState.X;

            var result = CheckWin();

            if (result.gameFinished)
            {
                Debug.Log(result);
                currentPlayer = CellState.Empty;

                if (result.hasWinner)
                    onWin?.Invoke(result.position ?? throw new ArgumentNullException(nameof(result.position)));
            }
        }

        internal (bool gameFinished, bool hasWinner, WinLinePosition? position, CellState winner) CheckWin()
        {
            // Check rows, columns, and diagonals for a win
            for (int i = 0; i < 3; i++)
            {
                if (board[i, 0] == board[i, 1] && board[i, 1] == board[i, 2] && board[i, 0] != CellState.Empty)
                {
                    return (true, true, (WinLinePosition)i, board[i, 0]);
                }

                if (board[0, i] == board[1, i] && board[1, i] == board[2, i] && board[0, i] != CellState.Empty)
                {
                    return (true, true, (WinLinePosition)(i + 3), board[0, i]);
                }
            }

            if (board[0, 0] == board[1, 1] && board[1, 1] == board[2, 2] && board[0, 0] != CellState.Empty)
            {
                return (true, true, WinLinePosition.DiagonalTLBR, board[0, 0]);
            }

            if (board[0, 2] == board[1, 1] && board[1, 1] == board[2, 0] && board[0, 2] != CellState.Empty)
            {
                return (true, true, WinLinePosition.DiagonalBLTR, board[0, 2]);
            }

            // Check if has empty cells
            bool hasEmptyCells = board.Cast<CellState>().Any(x => x == CellState.Empty);
            return (!hasEmptyCells, false, null, CellState.Empty);
        }
    }
}