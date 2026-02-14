using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Threading;

namespace WallTurbo;

internal static class Program
{
    private const string MutexName = @"Global\WallTurbo_SingleInstance";
    private const int SwShow = 5;

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [STAThread]
    private static void Main()
    {
        Logger.Initialize();
        Logger.Log("Application starting...");

        using var mutex = new Mutex(initiallyOwned: true, MutexName, out bool createdNew);
        if (!createdNew)
        {
            Logger.Log("Another instance found. Focusing existing instance.");
            FocusExistingInstance();
            return;
        }

        ApplicationConfiguration.Initialize();
        try
        {
            var settings = SettingsStore.Load();
            if (!settings.TosDialogAccepted)
            {
                using var tosForm = new TosAcceptForm();
                if (tosForm.ShowDialog() != DialogResult.OK)
                {
                    Logger.Log("User closed TOS dialog without accepting. Exiting.");
                    return;
                }
                settings.TosDialogAccepted = tosForm.DontShowAgain;
                SettingsStore.Save(settings);
                Logger.Log("TOS accepted. DontShowAgain=" + tosForm.DontShowAgain);
            }
            Application.Run(new MainForm());
        }
        catch (Exception ex)
        {
            Logger.Log("Fatal unhandled exception in Main", ex);
            MessageBox.Show($"Fatal error: {ex.Message}", "WallTurbo Crash", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    public static bool IsAdministrator()
    {
        using var identity = WindowsIdentity.GetCurrent();
        var principal = new WindowsPrincipal(identity);
        return principal.IsInRole(WindowsBuiltInRole.Administrator);
    }

    private static void FocusExistingInstance()
    {
        try
        {
            using Process current = Process.GetCurrentProcess();
            Process? existing = Process
                .GetProcessesByName(current.ProcessName)
                .FirstOrDefault(p => p.Id != current.Id);

            if (existing?.MainWindowHandle is IntPtr hWnd && hWnd != IntPtr.Zero)
            {
                ShowWindow(hWnd, SwShow);
                SetForegroundWindow(hWnd);
            }
        }
        catch
        {
            // Best effort only.
        }
    }
}