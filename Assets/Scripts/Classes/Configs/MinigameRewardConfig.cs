using UnityEngine;

public class MinigameRewardConfig
{
    readonly SaveController<MinigameRewardConfig> saveController = new(ConfigLocation, false);

    public float Cleanliness;
    public float Fatigue;
    public HangmanConfig Hangman;
    public TicTacToeConfig TicTacToe;
    public PixelColoringConfig PixelColoring;
    
    public static string ConfigLocation => $"{Application.streamingAssetsPath}/MinigameRewards.json";

    public void Load()
    {
        saveController.Load(out var config);
        Cleanliness = config.Cleanliness;
        Fatigue = config.Fatigue;
        TicTacToe = config.TicTacToe;
        Hangman = config.Hangman;
        PixelColoring = config.PixelColoring;
    }
}