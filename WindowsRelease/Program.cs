using System.ComponentModel;
using System.Diagnostics;
using System.Security.Principal;
using Velopack;
using Velopack.Locators;
using Velopack.Logging;

namespace Foxville.Launcher;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        bool restarted = false;
        VelopackApp.Build()
            .SetAutoApplyOnStartup(false)
            .OnRestarted(_ => restarted = true)
            .Run();

        using var identity = WindowsIdentity.GetCurrent();
        using var launchLock = new Mutex(false, $@"Global\Foxville.Launcher.{identity.User!.Value}");
        if (!TryAcquire(launchLock, restarted ? TimeSpan.FromSeconds(2) : TimeSpan.Zero))
            return;

        try
        {
            if (IsGameRunning() || (!restarted && IsUpdaterRunning()))
                return;

            ApplicationConfiguration.Initialize();
            if (!restarted)
            {
                using var window = new UpdateWindow(args);
                Application.Run(window);
            }

            if (!IsGameRunning())
                StartGame(args);
        }
        finally
        {
            launchLock.ReleaseMutex();
        }
    }

    internal static bool IsGameRunning()
    {
        bool running = false;
        foreach (Process game in Process.GetProcessesByName("Foxville"))
        {
            using (game)
                running |= !game.HasExited;
        }
        return running;
    }

    private static bool IsUpdaterRunning()
    {
        string? updater = VelopackLocator.Current.UpdateExePath;
        if (updater is null)
            return false;

        bool running = false;
        foreach (Process process in Process.GetProcessesByName(Path.GetFileNameWithoutExtension(updater)))
        {
            using (process)
            {
                try
                {
                    running |= string.Equals(process.MainModule?.FileName, updater, StringComparison.OrdinalIgnoreCase);
                }
                catch (Exception exception) when (exception is InvalidOperationException or Win32Exception)
                {
                }
            }
        }
        return running;
    }

    private static bool TryAcquire(Mutex launchLock, TimeSpan timeout)
    {
        try
        {
            return launchLock.WaitOne(timeout);
        }
        catch (AbandonedMutexException)
        {
            return true;
        }
    }

    private static void StartGame(string[] args)
    {
        try
        {
            var start = new ProcessStartInfo(Path.Combine(AppContext.BaseDirectory, "Foxville.exe"))
            {
                WorkingDirectory = AppContext.BaseDirectory,
                UseShellExecute = false
            };
            foreach (string argument in args)
                start.ArgumentList.Add(argument);

            using Process game = Process.Start(start) ?? throw new InvalidOperationException("The game did not start.");
            game.WaitForExit();
        }
        catch (Exception exception) when (exception is InvalidOperationException or Win32Exception)
        {
            VelopackLocator.Current.Log.Warn(exception, "Foxville could not be started.");
            MessageBox.Show("Foxville could not be started.", "Foxville", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
