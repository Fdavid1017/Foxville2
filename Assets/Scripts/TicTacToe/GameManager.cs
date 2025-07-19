using System;
using System.Linq;
using MainGame;
using UnityEngine;
using UnityEngine.Events;

namespace TicTacToe
{
    public class GameManager : MonoBehaviour
    {
        BoardController boardController = new();
        CellValue currentPlayer = CellValue.X;

        [HideInInspector]
        public UnityEvent<(int x, int y, CellValue state)> onCellChange = new();

        [HideInInspector]
        public UnityEvent<WinLinePosition?> onGameEnded = new();

        public Difficulties Difficulties = Difficulties.Easy;

        public void MakeMove(int x, int y)
        {
            if (currentPlayer == CellValue.Empty)
            {
                Debug.LogError("Game is over, cannot make a move.");
                return;
            }

            boardController.Board[x, y] = currentPlayer;
            onCellChange?.Invoke((x, y, currentPlayer));
            var prevPlayer = currentPlayer;
            currentPlayer = currentPlayer == CellValue.X ? CellValue.O : CellValue.X;

            var result = boardController.CheckWin();

            if (result.GameFinished)
            {
                Debug.Log(result);
                currentPlayer = CellValue.Empty;
                onGameEnded?.Invoke(result.Position);
            }
            else if (prevPlayer == CellValue.X)
            {
                MakeAIMove();
            }
        }

        private void MakeAIMove()
        {
            Vector2 nextMove = Vector2.zero;
            switch (Difficulties)
            {
                case Difficulties.Easy:
                    nextMove = new EasyTicTacToeAI().GetNextMove(boardController.Board, CellValue.O, CellValue.X);
                    break;
                case Difficulties.Medium:
                    nextMove = new MediumTicTacToeAI().GetNextMove(boardController.Board, CellValue.O, CellValue.X);
                    break;
                case Difficulties.Hard:
                    nextMove = new HardTicTacToeAI().GetNextMove(boardController.Board, CellValue.O, CellValue.X);
                    break;
                case Difficulties.Impossible:
                    nextMove = new ImpossibleTicTacToeAI().GetNextMove(boardController.Board, CellValue.O, CellValue.X);
                    break;
            }

            Debug.Log(nextMove);
            MakeMove((int)nextMove.x, (int)nextMove.y);
        }
    }
}