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
            // Precompute all possible win lines
            int[][] winLines = new int[][]
            {
                new[] {0, 0, 0, 1, 0, 2}, // Row 0
                new[] {1, 0, 1, 1, 1, 2}, // Row 1
                new[] {2, 0, 2, 1, 2, 2}, // Row 2
                new[] {0, 0, 1, 0, 2, 0}, // Col 0
                new[] {0, 1, 1, 1, 2, 1}, // Col 1
                new[] {0, 2, 1, 2, 2, 2}, // Col 2
                new[] {0, 0, 1, 1, 2, 2}, // Diagonal TL-BR
                new[] {0, 2, 1, 1, 2, 0}  // Diagonal BL-TR
            };

            for (int i = 0; i < winLines.Length; i++)
            {
                var line = winLines[i];
                var a = Board[line[0], line[1]];
                var b = Board[line[2], line[3]];
                var c = Board[line[4], line[5]];
                if (a == b && b == c && a != CellValue.Empty)
                {
                    WinLinePosition? pos = i < 3 ? (WinLinePosition)i :
                                           i < 6 ? (WinLinePosition)(i) :
                                           i == 6 ? WinLinePosition.DiagonalTLBR : WinLinePosition.DiagonalBLTR;
                    return new(true, a, pos);
                }
            }

            bool hasEmptyCells = Board.Cast<CellValue>().Any(x => x == CellValue.Empty);
            return new(!hasEmptyCells, CellValue.Empty, null);
        }
    }
}