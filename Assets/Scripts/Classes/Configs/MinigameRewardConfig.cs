using UnityEngine;

public class MinigameRewardConfig
{
    public static string ConfigLocation => $"{Application.streamingAssetsPath}/MinigameRewards.json";

    readonly SaveController<MinigameRewardConfig> saveController =
        new SaveController<MinigameRewardConfig>(ConfigLocation, false);

    public TicTacToeConfig TicTacToe;
    public HangmanConfig Hangman;

    public void Load()
    {
        saveController.Load(out MinigameRewardConfig config);
        TicTacToe = config.TicTacToe;
        Hangman = config.Hangman;
    }
}