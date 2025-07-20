using System;
using System.Linq;

namespace TicTacToe
{
    public class BoardController
    {
        private CellValue[,] _board;

        public CellValue[,] Board
        {
            get => _board;
            set
            {
                if (value.GetLength(0) != 3 || value.GetLength(1) != 3)
                    throw new ArgumentException("Board must be a 3x3 array.");
                _board = value;
            }
        }

        public BoardController()
        {
            Board = new CellValue[3, 3]
            {
                { CellValue.Empty, CellValue.Empty, CellValue.Empty },
                { CellValue.Empty, CellValue.Empty, CellValue.Empty },
                { CellValue.Empty, CellValue.Empty, CellValue.Empty }
            };
        }

        public BoardController(CellValue[,] board)
        {
            Board = board;
        }

        public bool IsFull =>
            Board.Cast<CellValue>().All(x => x != CellValue.Empty);

        public GameState CheckWin()
        {
            // Check rows, columns, and diagonals for a win
            for (int i = 0; i < 3; i++)
            {
                if (Board[i, 0] == Board[i, 1]
                    && Board[i, 1] == Board[i, 2]
                    && Board[i, 0] != CellValue.Empty)
                {
                    return new(true, Board[i, 0], (WinLinePosition)i);
                }

                if (Board[0, i] == Board[1, i]
                    && Board[1, i] == Board[2, i]
                    && Board[0, i] != CellValue.Empty)
                {
                    return new(true, Board[0, i], (WinLinePosition)(i + 3));
                }
            }

            if (Board[0, 0] == Board[1, 1]
                && Board[1, 1] == Board[2, 2]
                && Board[0, 0] != CellValue.Empty)
            {
                return new(true, Board[0, 0], WinLinePosition.DiagonalTLBR);
            }

            if (Board[0, 2] == Board[1, 1]
                && Board[1, 1] == Board[2, 0]
                && Board[0, 2] != CellValue.Empty)
            {
                return new(true, Board[0, 2], WinLinePosition.DiagonalBLTR);
            }

            // Check if has empty cells
            bool hasEmptyCells = Board.Cast<CellValue>().Any(x => x == CellValue.Empty);
            return new(!hasEmptyCells, CellValue.Empty, null);
        }
    }
}