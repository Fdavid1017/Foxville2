using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;

public sealed class ShopMoneyDisplay
{
    readonly Label value;
    readonly Label delta;
    IVisualElementScheduledItem tick;
    int target;
    int shown;
    int start;
    float started;

    public ShopMoneyDisplay(Label value, int initial, bool compact = false)
    {
        this.value = value;
        target = shown = initial;
        value.text = initial.ToPrintFormat();
        delta = new Label { pickingMode = PickingMode.Ignore };
        var style = delta.style;
        style.position = Position.Absolute;
        style.top = Length.Percent(100);
        style.right = 0;
        style.fontSize = 30;
        style.paddingLeft = style.paddingRight = 14;
        style.paddingTop = style.paddingBottom = 3;
        style.borderTopLeftRadius = style.borderTopRightRadius = 14;
        style.borderBottomLeftRadius = style.borderBottomRightRadius = 14;
        if (compact)
        {
            style.height = 24;
            style.fontSize = 22;
            style.marginTop = style.marginBottom = 0;
            style.paddingTop = style.paddingBottom = 0;
            style.unityTextAlign = TextAnchor.MiddleCenter;
        }
        style.display = DisplayStyle.None;
        value.parent.Add(delta);
    }

    public void Set(int balance)
    {
        if (target == balance) return;
        long change = (long)balance - target;
        target = balance;
        start = shown;
        started = Time.unscaledTime;
        delta.text = (change > 0 ? "+" : "−") + System.Math.Abs(change).ToString("N0", CultureInfo.GetCultureInfo("hu-HU"));
        delta.style.color = change > 0 ? (Color)new Color32(62, 100, 37, 255) : (Color)new Color32(151, 60, 33, 255);
        delta.style.backgroundColor = (Color)new Color32(255, 236, 212, 255);
        delta.style.display = DisplayStyle.Flex;
        tick?.Pause();
        tick = value.schedule.Execute(Update).Every(16);
    }

    void Update()
    {
        float t = Mathf.Clamp01((Time.unscaledTime - started) / 1.5f);
        shown = MoneyFeedback.BalanceAt(start, target, t);
        value.text = shown.ToPrintFormat();
        if (Time.unscaledTime - started < 1.85f) return;
        tick?.Pause();
        delta.style.display = DisplayStyle.None;
    }

    public void Dispose()
    {
        tick?.Pause();
        delta.RemoveFromHierarchy();
    }
}
