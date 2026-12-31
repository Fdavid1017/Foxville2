using UnityEngine;

public class MinigameRewardConfig
{
    public class ScoreReward
    {
        public int PointsPerPayout;
        public int CoinsPerPayout;

        public int CoinsForScore(int score) => PointsPerPayout > 0
            ? (int)((long)score * CoinsPerPayout / PointsPerPayout)
            : 0;
    }

    readonly SaveController<MinigameRewardConfig> saveController = new(ConfigLocation, false);

    public float Cleanliness;
    public float Fatigue;
    public HangmanConfig Hangman;
    public PixelColoringConfig PixelColoring;
    public TicTacToeConfig TicTacToe;
    public ScoreReward FoxRunner;
    public ScoreReward MoonlightCave;
    public ScoreReward Moonhopp;
    public ScoreReward FoxSorting;
    public int RockPaperScissorsWin;

    public static string ConfigLocation => $"{Application.streamingAssetsPath}/MinigameRewards.json";

    public void Load()
    {
        saveController.Load(out var config);
        Cleanliness = config.Cleanliness;
        Fatigue = config.Fatigue;
        TicTacToe = config.TicTacToe;
        Hangman = config.Hangman;
        PixelColoring = config.PixelColoring;
        FoxRunner = config.FoxRunner;
        MoonlightCave = config.MoonlightCave;
        Moonhopp = config.Moonhopp;
        FoxSorting = config.FoxSorting;
        RockPaperScissorsWin = config.RockPaperScissorsWin;
    }
}
