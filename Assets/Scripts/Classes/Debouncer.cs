using System;
using System.Threading;
using Cysharp.Threading.Tasks;

public class Debouncer
{
    readonly Action action;
    readonly float debounceTime;
    CancellationTokenSource cts;

    public Debouncer(float ms, Action action)
    {
        debounceTime = ms;
        this.action = action;
    }

    public void Call()
    {
        cts?.Cancel();
        cts = new CancellationTokenSource();
        DebounceCall(cts.Token).Forget();
    }

    async UniTask DebounceCall(CancellationToken cancellationToken)
    {
        await UniTask.Delay(TimeSpan.FromMilliseconds(debounceTime), cancellationToken: cancellationToken);

        if (!cancellationToken.IsCancellationRequested)
        {
            action();
        }
    }
}