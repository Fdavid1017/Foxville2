using System.Collections.Generic;
using UnityEngine;

namespace TicTacToe
{
    /// <summary>
    /// Medium difficulty AI for tic tac toe
    /// Prioritizes the block that would be the 3rd mark for the enemy in a row.
    /// If no block found like that, than places one randomly. (EasyTicTacToeAI)
    /// </summary>
    public class MediumTicTacToeAI : TicTacToeAIBase
    {
        public override Vector2 GetNextMove(CellValue[,] board, CellValue ai, CellValue enemy)
        {
            ValidateBoard(board);
            
            // Check if the player has 2 mark in a row
            List<Vector2> priorityBlocks = GetPriorityBlocksForMark(board, enemy);

            return priorityBlocks.Count > 0
                ? priorityBlocks[Random.Range(0, priorityBlocks.Count)]
                : new EasyTicTacToeAI().GetNextMove(board, ai, enemy);
        }
    }
}