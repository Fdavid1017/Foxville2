using System.Collections.Generic;
using MainGame;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace TicTacToe
{
    public class GameManager : MonoBehaviour
    {
        BoardController boardController = new();
        private CellValue aiValue = CellValue.O;

        [HideInInspector]
        public UnityEvent<(int x, int y, CellValue state)> onCellChange = new();
        public UnityEvent onMoveEnded = new();

        [HideInInspector]
        public UnityEvent<GameState> onGameEnded = new();

        public Difficulties Difficulty = Difficulties.Easy;
        public Vector2 AIWaitTime = new Vector2(0.25f, 1.25f);

        private CellValue _playerValue = CellValue.X;

        public CellValue PlayerValue
        {
            get => _playerValue;
            set
            {
                _playerValue = value;
                aiValue = value == CellValue.X ? CellValue.O : CellValue.X;
                CurrentPlayer = _playerValue;
            }
        }

        public CellValue CurrentPlayer { get; private set; } = CellValue.X;

        public bool IsPlayersTurn => CurrentPlayer == PlayerValue;

        public void StartGame()
        {
            boardController = new();
            CurrentPlayer = PlayerValue;
        }

        public void MakeMove(byte x, byte y)
        {
            if (CurrentPlayer == CellValue.Empty)
            {
                Debug.LogError("Game is over, cannot make a move.");
                return;
            }

            boardController.Board[x, y] = CurrentPlayer;
            onCellChange?.Invoke((x, y, CurrentPlayer));
            CurrentPlayer = CurrentPlayer == CellValue.X ? CellValue.O : CellValue.X;

            var result = boardController.CheckWin();

            if (result.GameFinished)
            {
                CurrentPlayer = CellValue.Empty;
                onGameEnded?.Invoke(result);
            }
            else if (CurrentPlayer == aiValue)
            {
                Invoke(nameof(MakeAIMove), UnityEngine.Random.Range(AIWaitTime.x, AIWaitTime.y));
            }
            
            onMoveEnded?.Invoke();
        }

        void MakeAIMove()
        {
            Vector2 nextMove = Vector2.zero;
            switch (Difficulty)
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

            MakeMove((byte)nextMove.x, (byte)nextMove.y);
        }
    }
}