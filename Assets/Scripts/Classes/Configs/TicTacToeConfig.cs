using System.Collections.Generic;
using MainGame;

public class TicTacToeConfig
{
    public Dictionary<Difficulties, float> DifficultyMultiplier;
    public TicTacToeReward Lose;
    public TicTacToeReward Tie;
    public TicTacToeReward Win;

    public class TicTacToeReward
    {
        public int Money;
        public float Mood;
    }
}