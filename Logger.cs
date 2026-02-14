using System.Text;

namespace WallTurbo;

public static class Logger
{
    private static readonly string LogPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs.txt");
    private static readonly object LockObj = new();

    public static void Initialize()
    {
        lock (LockObj)
        {
            try
            {
                File.WriteAllText(LogPath, $"=== WallTurbo Log Started at {DateTime.Now} ==={Environment.NewLine}");
                Log($"OS Version: {Environment.OSVersion}");
                Log($"64-bit Process: {Environment.Is64BitProcess}");
                Log($"Admin: {Program.IsAdministrator()}");
            }
            catch (Exception ex)
            {
                // If we can't write logs, we are in trouble, but don't crash app
                System.Diagnostics.Debug.WriteLine($"Failed to init logger: {ex}");
            }
        }
    }

    public static void Log(string message)
    {
        lock (LockObj)
        {
            try
            {
                string line = $"[{DateTime.Now:HH:mm:ss.fff}] {message}";
                File.AppendAllText(LogPath, line + Environment.NewLine);
            }
            catch { }
        }
    }

    public static void Log(string message, Exception ex)
    {
        Log($"{message}{Environment.NewLine}Exception: {ex.GetType().Name}: {ex.Message}{Environment.NewLine}Stack Trace: {ex.StackTrace}");
    }
}