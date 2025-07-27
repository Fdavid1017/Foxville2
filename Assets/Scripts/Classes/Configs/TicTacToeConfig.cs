using System.Collections.Generic;
using MainGame;

public class TicTacToeConfig
{
    public TicTacToeReward Win;
    public TicTacToeReward Tie;
    public TicTacToeReward Lose;
    public Dictionary<Difficulties, float> DifficultyMultiplier;
    
    public class TicTacToeReward
    {
        public int Money;
        public float Mood;
    }
}