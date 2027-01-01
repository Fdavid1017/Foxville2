using Velopack;
using Velopack.Locators;
using Velopack.Logging;

namespace Foxville.Launcher;

internal sealed class UpdateWindow : Form
{
    private readonly CancellationTokenSource skip = new();
    private readonly Label status = new() { AutoSize = true, Text = "Checking for updates..." };
    private readonly ProgressBar progress = new() { Dock = DockStyle.Fill, Style = ProgressBarStyle.Marquee };
    private readonly string[] gameArguments;

    internal UpdateWindow(string[] gameArguments)
    {
        this.gameArguments = gameArguments;
        Text = "Foxville";
        ClientSize = new Size(380, 128);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var skipButton = new Button { Text = "Skip and play", AutoSize = true, Anchor = AnchorStyles.Right };
        skipButton.Click += (_, _) => Close();
        CancelButton = skipButton;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12),
            ColumnCount = 1,
            RowCount = 3
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(status, 0, 0);
        progress.Margin = new Padding(3, 10, 3, 10);
        layout.Controls.Add(progress, 0, 1);
        layout.Controls.Add(skipButton, 0, 2);
        Controls.Add(layout);
    }

    protected override async void OnShown(EventArgs eventArgs)
    {
        base.OnShown(eventArgs);
        CancellationToken token = skip.Token;

        try
        {
            var releases = new ReleaseManager();
            if (!releases.IsInstalled)
                return;

            UpdateInfo? update = await Task.Run(releases.CheckForUpdatesAsync)
                .WaitAsync(TimeSpan.FromSeconds(4), token);
            if (update is null)
                return;

            status.Text = $"Downloading Foxville {update.TargetFullRelease.Version}...";
            progress.Style = ProgressBarStyle.Continuous;
            var report = new Progress<int>(value =>
            {
                if (!IsDisposed && !token.IsCancellationRequested)
                    progress.Value = Math.Clamp(value, 0, 100);
            });

            await Task.Run(() => releases.PrepareAsync(update, report, token), token);
            if (!token.IsCancellationRequested && !Program.IsGameRunning())
                releases.ApplyUpdatesAndRestart(update.TargetFullRelease, gameArguments);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            VelopackLocator.Current.Log.Warn(exception, "Starting the installed version of Foxville.");
        }
        finally
        {
            if (!IsDisposed)
                Close();
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs eventArgs)
    {
        skip.Cancel();
        base.OnFormClosing(eventArgs);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            skip.Dispose();
        base.Dispose(disposing);
    }
}
