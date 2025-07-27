using System;
using MainGame;
using UnityEngine;
using UnityEngine.Events;

namespace TicTacToe
{
    public class GameManager : MonoBehaviour
    {
        BoardController boardController = new();
        CellValue aiValue = CellValue.O;
        CellValue _playerValue = CellValue.X;
        TicTacToeConfig config;
        PetStatsBase petStats;
        SaveController<SaveData<PetStatsBase.PetStatsSaveWrapper>> statsSaveController;

        [HideInInspector]
        public UnityEvent<(int x, int y, CellValue state)> onCellChange = new();

        public UnityEvent onMoveEnded = new();

        [HideInInspector]
        public UnityEvent<GameState> onGameEnded = new();

        public Difficulties Difficulty = Difficulties.Easy;
        public Vector2 AIWaitTime = new Vector2(0.25f, 1.25f);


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

        void Awake()
        {
            var rewards = new MinigameRewardConfig();
            rewards.Load();
            config = rewards.TicTacToe;

            statsSaveController =
                new SaveController<SaveData<PetStatsBase.PetStatsSaveWrapper>>(PetStats.GetSaveLocation());

            var statsLoaded = statsSaveController.Load(out SaveData<PetStatsBase.PetStatsSaveWrapper> saveData);

            if (!statsLoaded)
            {
                throw new Exception("Pet stats cannot be loaded!");
            }

            petStats = (PetStatsBase)saveData.data;
        }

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
                GameEnded(result);
            }
            else if (CurrentPlayer == aiValue)
            {
                Invoke(nameof(MakeAIMove), UnityEngine.Random.Range(AIWaitTime.x, AIWaitTime.y));
            }

            onMoveEnded?.Invoke();
        }

        void GameEnded(GameState result)
        {
            onGameEnded?.Invoke(result);
            float reward = 0;
            if (result.Position.HasValue)
            {
                // Someone won
                if (result.Winner == PlayerValue)
                {
                    // Player
                    reward = config.Win;
                }
                else
                {
                    // AI
                    reward = config.Lose;
                }
            }
            else
            {
                // Tie
                reward = config.Tie;
            }

            reward *= config.DifficultyMultiplier[Difficulty];

            petStats.Money += Mathf.RoundToInt(reward);

            SaveData<PetStatsBase.PetStatsSaveWrapper> saveData = new SaveData<PetStatsBase.PetStatsSaveWrapper>();
            saveData.data = (PetStatsBase.PetStatsSaveWrapper)petStats;
            statsSaveController.Save(saveData);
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