public static class FoxSortingBridge
{
    public static int Reward(int score)
    {
        var config = new MinigameRewardConfig();
        config.Load();
        return PetStatsHelper.AwardMoney(config.FoxSorting?.CoinsForScore(score) ?? 0);
    }

    public static void Exit()
    {
        AsyncLoader.Instance.LoadLevel(SceneNames.MainScene);
    }
}
