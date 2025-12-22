#nullable enable
using System;
using System.Diagnostics;
using UnityEngine;

public static class MethodMeasure
{
    public static T MeasureExecutionTime<T>(Func<T> func, string? name = null, bool disabled = false)
    {
#if DEBUG
        if (disabled)
            return func();

        var methodName = name ?? func.Method.Name;
        Stopwatch sw = Stopwatch.StartNew();
        T result = func();
        sw.Stop();
        UnityEngine.Debug.Log($"Method <b>{methodName}</b> took {sw.Elapsed.TotalMilliseconds:N} ms");
        return result;
#else
        return func();
#endif
    }

    public static void MeasureExecutionTime(Action action, string? name = null, bool disabled = false)
    {
#if DEBUG
        if (disabled)
        {
            action();
            return;
        }

        var methodName = name ?? action.Method.Name;
        Stopwatch sw = Stopwatch.StartNew();
        action();
        sw.Stop();
        UnityEngine.Debug.Log($"Method <b>{methodName}</b> took {sw.Elapsed.TotalMilliseconds:N} ms");
#else
        action();
#endif
    }
}