using System;
using System.Threading;
using Cysharp.Threading.Tasks;

public class Debouncer
{
    private readonly float debounceTime;
    private readonly Action action;
    private CancellationTokenSource cts;

    public Debouncer(float ms, Action action)
    {
        this.debounceTime = ms;
        this.action = action;
    }

    public void Call()
    {
        cts?.Cancel();
        cts = new CancellationTokenSource();
        DebounceCall(cts.Token).Forget();
    }

    private async UniTask DebounceCall(CancellationToken cancellationToken)
    {
        await UniTask.Delay(TimeSpan.FromMilliseconds(debounceTime), cancellationToken: cancellationToken);

        if (!cancellationToken.IsCancellationRequested)
        {
            action();
        }
    }
}