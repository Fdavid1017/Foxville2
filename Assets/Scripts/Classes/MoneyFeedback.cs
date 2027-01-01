using UnityEngine;

public static class MoneyFeedback
{
    static bool pending;
    static int from;
    static int to;
    static int shopFrame = -1;
    static int shopBefore;
    static int shopAfter;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset()
    {
        pending = false;
        shopFrame = -1;
    }

    public static void MarkShopTransaction(int before, int after)
    {
        shopFrame = Time.frameCount;
        shopBefore = before;
        shopAfter = after;
    }

    public static bool IsShopTransaction(int before, int after) =>
        shopFrame == Time.frameCount && shopBefore == before && shopAfter == after;

    public static double EaseOutQuad(double progress)
    {
        progress = System.Math.Max(0, System.Math.Min(1, progress));
        return 1 - (1 - progress) * (1 - progress);
    }

    public static int BalanceAt(int start, int end, double progress)
    {
        if (progress >= 1) return end;
        return (int)(start + ((double)end - start) * EaseOutQuad(progress));
    }

    public static void RecordReward(int before, int after)
    {
        if (after <= before) return;
        if (!pending) from = before;
        to = after;
        pending = true;
    }

    public static bool TryConsumeReward(int balance, out int before)
    {
        before = from;
        bool matches = pending && to == balance;
        pending = false;
        return matches;
    }
}
