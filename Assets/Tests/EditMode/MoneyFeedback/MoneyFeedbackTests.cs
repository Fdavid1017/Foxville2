#if UNITY_EDITOR
using System;
using System.Reflection;
using NUnit.Framework;

public class MoneyFeedbackTests
{
    static Type Feedback => Type.GetType("MoneyFeedback, Assembly-CSharp", true);

    static object Call(string method, params object[] args) =>
        Feedback.GetMethod(method, BindingFlags.Public | BindingFlags.Static).Invoke(null, args);

    [SetUp]
    public void Reset()
    {
        Feedback.GetMethod("Reset", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, null);
    }

    [TestCase(100, 200, 0, 100)]
    [TestCase(100, 200, .5, 175)]
    [TestCase(200, 100, .5, 125)]
    [TestCase(200, 100, 1, 100)]
    public void BalanceUsesEaseOutAndEndsExactly(int start, int end, double progress, int expected)
    {
        Assert.AreEqual(expected, Call("BalanceAt", start, end, progress));
    }

    [Test]
    public void RewardsAggregateAndAreConsumedOnce()
    {
        Call("RecordReward", 100, 120);
        Call("RecordReward", 120, 150);
        object[] args = { 150, 0 };
        Assert.IsTrue((bool)Call("TryConsumeReward", args));
        Assert.AreEqual(100, args[1]);
        Assert.IsFalse((bool)Call("TryConsumeReward", args));
    }

    [Test]
    public void NoRewardOrStaleBalanceDoesNotReplay()
    {
        Call("RecordReward", 100, 100);
        Assert.IsFalse((bool)Call("TryConsumeReward", 100, 0));
        Call("RecordReward", 100, 120);
        Assert.IsFalse((bool)Call("TryConsumeReward", 130, 0));
        Assert.IsFalse((bool)Call("TryConsumeReward", 120, 0));
    }
}
#endif
