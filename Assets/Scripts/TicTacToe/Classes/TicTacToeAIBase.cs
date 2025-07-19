using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TicTacToe
{
    public abstract class TicTacToeAIBase : ITicTacToeAI
    {
        public abstract Vector2 GetNextMove(CellValue[,] board, CellValue ai, CellValue enemy);

        protected bool IsBoardFull(CellValue[,] board) =>
            board.Cast<CellValue>().All(x => x != CellValue.Empty);

        protected void ValidateBoard(CellValue[,] board)
        {
            if (IsBoardFull(board))
                throw new Exception("Board is full, cannot make a move.");
        }

        protected List<Vector2> GetPriorityBlocksForMark(CellValue[,] board, CellValue marker)
        {
            List<Vector2> priorityBlocks = new List<Vector2>();

            // Horizontal
            for (int x = 0; x < 3; x++)
            {
                var row = new (Vector2 position, CellValue value)[]
                {
                    (new Vector2(x, 0), board[x, 0]),
                    (new Vector2(x, 1), board[x, 1]),
                    (new Vector2(x, 2), board[x, 2])
                };

                AddToEmptyBlocks(row);
            }

            // Vertical
            for (int x = 0; x < 3; x++)
            {
                var column = new (Vector2 position, CellValue value)[]
                {
                    (new Vector2(0, x), board[0, x]),
                    (new Vector2(1, x), board[1, x]),
                    (new Vector2(2, x), board[2, x])
                };


                AddToEmptyBlocks(column);
            }

            // Diagonal
            var diagonal = new (Vector2 position, CellValue value)[]
            {
                (new Vector2(0, 0), board[0, 0]),
                (new Vector2(1, 1), board[1, 1]),
                (new Vector2(2, 2), board[2, 2])
            };

            AddToEmptyBlocks(diagonal);

            diagonal = new (Vector2 position, CellValue value)[]
            {
                (new Vector2(0, 2), board[0, 2]),
                (new Vector2(1, 1), board[1, 1]),
                (new Vector2(2, 0), board[2, 0])
            };

            AddToEmptyBlocks(diagonal);

            return priorityBlocks;

            /* =====   LOCAL FUNCTIONS   ===== */

            void AddToEmptyBlocks((Vector2 position, CellValue value)[] section)
            {
                int? emptyBlockIndex = Get3RdBlockIndexInSectionForMark(section, marker);
                if (emptyBlockIndex.HasValue)
                    priorityBlocks.Add(section[emptyBlockIndex.Value].position);
            }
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