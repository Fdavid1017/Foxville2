using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace TicTacToe
{
    public class GameManager : MonoBehaviour
    {
        BoardController boardController = new();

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

            boardController.Board[x, y] = currentPlayer;
            onCellChange?.Invoke((x, y, currentPlayer));
            currentPlayer = currentPlayer == CellValue.X ? CellValue.O : CellValue.X;

            var result = boardController.CheckWin();

            if (result.GameFinished)
            {
                Debug.Log(result);
                currentPlayer = CellValue.Empty;
                onGameEnded?.Invoke(result.Position);
            }
        }
    }
}