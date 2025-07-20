using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TicTacToe
{
    public abstract class TicTacToeAIBase : ITicTacToeAI
    {
        public abstract Vector2 GetNextMove(CellValue[,] board, CellValue ai, CellValue enemy);

        protected void ValidateBoard(CellValue[,] board)
        {
            if (new BoardController(board).IsFull)
                throw new Exception("Board is full, cannot make a move.");
        }

        protected List<Vector2> GetPriorityBlocksForMark(CellValue[,] board, CellValue marker)
        {
            List<Vector2> priorityBlocks = new List<Vector2>();

            // Use helper to process all win lines
            foreach (var line in GetAllWinLines())
            {
                var section = line.Select(pos => (new Vector2(pos.x, pos.y), board[pos.x, pos.y])).ToArray();
                AddToEmptyBlocks(section);
            }

            return priorityBlocks;

            /* =====   LOCAL FUNCTIONS   ===== */

            void AddToEmptyBlocks((Vector2 position, CellValue value)[] section)
            {
                int? emptyBlockIndex = Get3RdBlockIndexInSectionForMark(section, marker);
                if (emptyBlockIndex.HasValue)
                    priorityBlocks.Add(section[emptyBlockIndex.Value].position);
            }
        }

        private static IEnumerable<(int x, int y)[]> GetAllWinLines()
        {
            // Rows
            for (int x = 0; x < 3; x++)
                yield return new[] { (x, 0), (x, 1), (x, 2) };
            // Columns
            for (int y = 0; y < 3; y++)
                yield return new[] { (0, y), (1, y), (2, y) };
            // Diagonals
            yield return new[] { (0, 0), (1, 1), (2, 2) };
            yield return new[] { (0, 2), (1, 1), (2, 0) };
        }

        private int? Get3RdBlockIndexInSectionForMark((Vector2 position, CellValue value)[] section,
            CellValue lookForMark)
        {
            int marksCountInSection = section.Count(x => x.value == lookForMark);
            if (marksCountInSection == 2)
            {
                for (int i = 0; i < section.Length; i++)
                {
                    if (section[i].value == CellValue.Empty)
                        return i;
                }
            }

            return null;
        }
    }
}