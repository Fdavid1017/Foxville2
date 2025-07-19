using System.Collections.Generic;
using UnityEngine;

namespace TicTacToe
{
    /// <summary>
    /// Prioritizes the block that would make the bot win.
    /// If not block found like that, than prioritizes the block that would be the 3rd mark for the enemy in a row. (MediumTicTacToeAI)
    /// </summary>
    public class HardTicTacToeAI : TicTacToeAIBase
    {
        public override Vector2 GetNextMove(CellValue[,] board, CellValue ai, CellValue enemy)
        {
            ValidateBoard(board);
            
            // Check if the bpt has 2 mark in a row
            List<Vector2> priorityBlocks = GetPriorityBlocksForMark(board, enemy);

            return priorityBlocks.Count > 0
                ? priorityBlocks[Random.Range(0, priorityBlocks.Count)]
                : new MediumTicTacToeAI().GetNextMove(board, ai, enemy);
        }
    }
}