using Microsoft.Win32;

namespace WallTurbo;

public static class StartupManager
{
    private const string RunKeyPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
    private const string AppName = "WallTurbo";

    public static bool IsEnabled()
    {
        using RegistryKey? runKey = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: false);
        string? value = runKey?.GetValue(AppName) as string;
        return !string.IsNullOrWhiteSpace(value);
    }

    public static void SetEnabled(bool enabled)
    {
        using RegistryKey? runKey = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: true);
        if (runKey is null)
        {
            return;
        }

        if (enabled)
        {
            string exePath = Application.ExecutablePath;
            runKey.SetValue(AppName, $"\"{exePath}\" --autostart");
        }
        else if (runKey.GetValue(AppName) is not null)
        {
            runKey.DeleteValue(AppName);
        }
    }
}
