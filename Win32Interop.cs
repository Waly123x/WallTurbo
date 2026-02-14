using System.Runtime.InteropServices;
using System.Text;

namespace WallTurbo;

internal static class Win32Interop
{
    private const uint ProgmanSpawnWorkerMessage = 0x052C;
    private const uint SmtoNormal = 0x0000;
    private const uint SwpNoactivate = 0x0010;
    private const uint SwpShowwindow = 0x0040;

    private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr FindWindow(string? lpClassName, string? lpWindowName);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr FindWindowEx(
        IntPtr hWndParent,
        IntPtr hWndChildAfter,
        string? lpszClass,
        string? lpszWindow);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr SendMessageTimeout(
        IntPtr hWnd,
        uint msg,
        IntPtr wParam,
        IntPtr lParam,
        uint fuFlags,
        uint uTimeout,
        out IntPtr lpdwResult);

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SetWindowPos(
        IntPtr hWnd,
        IntPtr hWndInsertAfter,
        int x,
        int y,
        int cx,
        int cy,
        uint uFlags);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

    [StructLayout(LayoutKind.Sequential)]
    public struct RECT
    {
        public int Left, Top, Right, Bottom;
        public int Width => Right - Left;
        public int Height => Bottom - Top;
    }

    /// <summary>
    /// Sets up a wallpaper host window behind the desktop icons.
    /// Creates a child of Progman, positioned behind SHELLDLL_DefView.
    /// Returns the HWND that VLC should render into.
    /// </summary>
    public static IntPtr SetupWallpaperHost(IntPtr formHandle)
    {
        IntPtr progman = FindWindow("Progman", null);
        if (progman == IntPtr.Zero)
        {
            Logger.Log("SetupWallpaperHost: Progman not found.");
            return IntPtr.Zero;
        }

        Logger.Log($"SetupWallpaperHost: Progman HWND: {progman}");

        // Send 0x052C to Progman. DynamicWallpaper/weebp use wParam=0xD to spawn the WorkerW on Win10/11.
        _ = SendMessageTimeout(progman, ProgmanSpawnWorkerMessage, (IntPtr)0xD, IntPtr.Zero, SmtoNormal, 1000, out _);
        _ = SendMessageTimeout(progman, ProgmanSpawnWorkerMessage, (IntPtr)0xD, (IntPtr)1, SmtoNormal, 1000, out _);
        Logger.Log("SetupWallpaperHost: Sent 0x052C (wParam=0xD).");

        // Give the shell time to create the WorkerW.
        System.Threading.Thread.Sleep(500);

        // Find the window that contains SHELLDLL_DefView (desktop icons).
        IntPtr shellDefView = FindWindowEx(progman, IntPtr.Zero, "SHELLDLL_DefView", null);
        IntPtr defViewParent = progman;

        if (shellDefView == IntPtr.Zero)
        {
            Logger.Log("SetupWallpaperHost: SHELLDLL_DefView not in Progman, checking WorkerW windows...");
            EnumWindows((topHandle, _) =>
            {
                IntPtr sv = FindWindowEx(topHandle, IntPtr.Zero, "SHELLDLL_DefView", null);
                if (sv != IntPtr.Zero)
                {
                    shellDefView = sv;
                    defViewParent = topHandle;
                    Logger.Log($"SetupWallpaperHost: Found SHELLDLL_DefView in HWND {topHandle}");
                    return false;
                }
                return true;
            }, IntPtr.Zero);
        }

        if (shellDefView == IntPtr.Zero)
        {
            Logger.Log("SetupWallpaperHost: Could not find SHELLDLL_DefView anywhere.");
            return IntPtr.Zero;
        }

        Logger.Log($"SetupWallpaperHost: SHELLDLL_DefView HWND: {shellDefView}, Parent: {defViewParent}");

        // Find the empty WorkerW - try multiple strategies for different Windows versions.
        IntPtr emptyWorkerW = FindWindowEx(IntPtr.Zero, defViewParent, "WorkerW", null);
        if (emptyWorkerW == IntPtr.Zero)
            emptyWorkerW = FindWindowEx(progman, shellDefView, "WorkerW", null);  // Sibling of DefView under Progman
        if (emptyWorkerW == IntPtr.Zero)
            emptyWorkerW = FindWindowEx(progman, IntPtr.Zero, "WorkerW", null);   // Child of Progman

        IntPtr parentHwnd;
        IntPtr insertAfter;
        if (emptyWorkerW != IntPtr.Zero)
        {
            Logger.Log($"SetupWallpaperHost: Using empty WorkerW HWND: {emptyWorkerW}");
            parentHwnd = emptyWorkerW;
            insertAfter = IntPtr.Zero;
        }
        else
        {
            Logger.Log("SetupWallpaperHost: No empty WorkerW, using Progman and placing behind DefView.");
            parentHwnd = progman;
            insertAfter = shellDefView;
        }

        // Get screen dimensions.
        var screen = Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1920, 1080);
        Logger.Log($"SetupWallpaperHost: Screen: {screen.Width}x{screen.Height}");

        IntPtr prevParent = SetParent(formHandle, parentHwnd);
        Logger.Log($"SetupWallpaperHost: SetParent result (prev): {prevParent}");

        bool posResult = SetWindowPos(
            formHandle,
            insertAfter,
            0, 0,
            screen.Width, screen.Height,
            SwpNoactivate | SwpShowwindow);

        Logger.Log($"SetupWallpaperHost: SetWindowPos result: {posResult}");

        return formHandle;
    }
}
