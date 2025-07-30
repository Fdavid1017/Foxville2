using UnityEngine;

public class MinigameRewardConfig
{
    public static string ConfigLocation => $"{Application.streamingAssetsPath}/MinigameRewards.json";

    readonly SaveController<MinigameRewardConfig> saveController = new(ConfigLocation, false);

    public float Cleanliness;
    public float Fatigue;
    public TicTacToeConfig TicTacToe;
    public HangmanConfig Hangman;

    public void Load()
    {
        saveController.Load(out var config);
        Cleanliness = config.Cleanliness;
        Fatigue = config.Fatigue;
        TicTacToe = config.TicTacToe;
        Hangman = config.Hangman;
    }
}