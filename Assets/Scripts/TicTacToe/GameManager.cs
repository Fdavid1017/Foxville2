using MainGame;
using UnityEngine;
using UnityEngine.Events;

namespace TicTacToe
{
    public class GameManager : MonoBehaviour
    {
        [HideInInspector]
        public UnityEvent<(int x, int y, CellValue state)> onCellChange = new();

        public UnityEvent onMoveEnded = new();

        [HideInInspector]
        public UnityEvent<GameState> onGameEnded = new();

        public Difficulties Difficulty = Difficulties.Easy;
        public Vector2 AIWaitTime = new(0.25f, 1.25f);
        CellValue _playerValue = CellValue.X;
        CellValue aiValue = CellValue.O;
        BoardController boardController = new();
        MinigameRewardConfig config;
        PetStatsHelper petStatsHelper;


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
            config = new MinigameRewardConfig();
            config.Load();

            petStatsHelper = new PetStatsHelper();
        }

        public void StartGame()
        {
            boardController = new BoardController();
            CurrentPlayer = PlayerValue;
        }

        public void MakeMove(byte x, byte y)
        {
            if (CurrentPlayer == CellValue.Empty)
            {
                Debug.LogError("Game is over, cannot make a move.");
                return;
            }

            if (boardController.Board[x, y] != CellValue.Empty) return;
            FoxAudio.Play(CurrentPlayer == PlayerValue ? FoxAudio.Cue.Mark : FoxAudio.Cue.Place);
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
                Invoke(nameof(MakeAIMove), Random.Range(AIWaitTime.x, AIWaitTime.y));
            }

            onMoveEnded?.Invoke();
        }

        void GameEnded(GameState result)
        {
            FoxAudio.Play(!result.Position.HasValue ? FoxAudio.Cue.Draw :
                result.Winner == PlayerValue ? FoxAudio.Cue.Win : FoxAudio.Cue.Lose);
            onGameEnded?.Invoke(result);
            float reward = 0;
            if (result.Position.HasValue)
            {
                // Someone won
                if (result.Winner == PlayerValue)
                {
                    // Player
                    reward = config.TicTacToe.Win.Money;
                    petStatsHelper.PetStatValues.Mood += config.TicTacToe.Win.Mood;
                }
                else
                {
                    // AI
                    reward = config.TicTacToe.Lose.Money;
                    petStatsHelper.PetStatValues.Mood += config.TicTacToe.Lose.Mood;
                }
            }
            else
            {
                // Tie
                reward = config.TicTacToe.Tie.Money;
                petStatsHelper.PetStatValues.Mood += config.TicTacToe.Tie.Mood;
            }

            reward *= config.TicTacToe.DifficultyMultiplier[Difficulty];

            petStatsHelper.PetStatValues.Money += Mathf.RoundToInt(reward);
            petStatsHelper.PetStatValues.Cleanliness -= config.Cleanliness;
            petStatsHelper.PetStatValues.Fatigue -= config.Fatigue;
            petStatsHelper.Save();
        }

        void MakeAIMove()
        {
            var nextMove = Difficulty switch
            {
                Difficulties.Easy => new EasyTicTacToeAI().GetNextMove(boardController.Board, aiValue, PlayerValue),
                Difficulties.Medium => new MediumTicTacToeAI().GetNextMove(boardController.Board, aiValue, PlayerValue),
                Difficulties.Hard => new HardTicTacToeAI().GetNextMove(boardController.Board, aiValue, PlayerValue),
                Difficulties.Impossible => new ImpossibleTicTacToeAI().GetNextMove(boardController.Board, aiValue, PlayerValue),
                _ => Vector2.zero
            };

            MakeMove((byte)nextMove.x, (byte)nextMove.y);
        }
    }
}