using LibVLCSharp.Shared;

namespace WallTurbo;

/// <summary>
/// Manages video wallpaper playback.
/// Creates a hidden host window, parents it into Progman behind desktop icons,
/// and tells VLC to render directly into it.
/// </summary>
public sealed class WallpaperEngine : IDisposable
{
    private readonly LibVLC _libVlc;
    private readonly MediaPlayer _mediaPlayer;
    private Media? _media;
    private readonly string _videoPath;
    private readonly WallTurboSettings _settings;
    private readonly Form _hostForm;
    private bool _disposed;

    public WallpaperEngine(string videoPath, WallTurboSettings settings)
    {
        Logger.Log($"WallpaperEngine ctor: {videoPath}");
        _videoPath = videoPath;
        _settings = settings;

        // Create a minimal host form -- it will be reparented into Progman.
        _hostForm = new Form
        {
            FormBorderStyle = FormBorderStyle.None,
            ShowInTaskbar = false,
            StartPosition = FormStartPosition.Manual,
            BackColor = System.Drawing.Color.Black,
            Bounds = Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1920, 1080)
        };
        // Force handle creation without showing in taskbar.
        _ = _hostForm.Handle;

        try
        {
            Core.Initialize();
            Logger.Log("LibVLC Core initialized.");
        }
        catch (Exception ex)
        {
            Logger.Log("LibVLC Core init failed", ex);
            throw;
        }

        List<string> vlcOptions = ["--no-video-title-show"];
        if (!settings.HardwareAcceleration)
        {
            vlcOptions.Add("--avcodec-hw=none");
        }

        _libVlc = new LibVLC(vlcOptions.ToArray());
        _mediaPlayer = new MediaPlayer(_libVlc)
        {
            EnableHardwareDecoding = settings.HardwareAcceleration,
            Mute = settings.MuteAudio
        };
        _mediaPlayer.EndReached += MediaPlayer_EndReached;
        _mediaPlayer.EncounteredError += (_, _) => Logger.Log("MediaPlayer encountered playback error.");
        _mediaPlayer.Playing += (_, _) => Logger.Log("MediaPlayer: now playing.");
        _mediaPlayer.Stopped += (_, _) => Logger.Log("MediaPlayer: stopped.");
    }

    public bool Start()
    {
        Logger.Log("WallpaperEngine.Start called.");

        if (_disposed)
        {
            Logger.Log("WallpaperEngine already disposed.");
            return false;
        }

        // Parent the host form into Progman, behind SHELLDLL_DefView.
        IntPtr hostHwnd = Win32Interop.SetupWallpaperHost(_hostForm.Handle);
        if (hostHwnd == IntPtr.Zero)
        {
            Logger.Log("WallpaperEngine: SetupWallpaperHost failed.");
            return false;
        }

        // Show the host form (it's now a child of Progman, behind icons).
        _hostForm.Show();
        Logger.Log($"WallpaperEngine: Host form shown, HWND: {hostHwnd}");

        // Tell VLC to render into the host form.
        _mediaPlayer.Hwnd = hostHwnd;
        Logger.Log($"WallpaperEngine: Set VLC HWND to host form.");

        // Create media and play.
        _media?.Dispose();
        _media = new Media(_libVlc, new Uri(_videoPath));
        _media.AddOption(":input-repeat=65535");
        if (_settings.MuteAudio)
        {
            _media.AddOption(":no-audio");
        }

        ApplyVideoSettings();

        bool started = _mediaPlayer.Play(_media);
        Logger.Log($"WallpaperEngine: Play returned {started}");
        return started;
    }

    public void Stop()
    {
        Logger.Log("WallpaperEngine.Stop called.");
        if (_disposed) return;

        try
        {
            if (_mediaPlayer.IsPlaying)
            {
                _mediaPlayer.Stop();
            }
            _mediaPlayer.Hwnd = IntPtr.Zero;
            _hostForm.Hide();
        }
        catch (Exception ex)
        {
            Logger.Log("Error in Stop", ex);
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        Logger.Log("WallpaperEngine.Dispose called.");
        _mediaPlayer.EndReached -= MediaPlayer_EndReached;
        Stop();
        _media?.Dispose();
        _mediaPlayer.Dispose();
        _libVlc.Dispose();
        _hostForm.Close();
        _hostForm.Dispose();
    }

    private void MediaPlayer_EndReached(object? sender, EventArgs e)
    {
        if (_disposed || _media is null) return;

        Logger.Log("MediaPlayer_EndReached: Restarting playback.");
        ThreadPool.QueueUserWorkItem(_ =>
        {
            if (_disposed || _media is null) return;
            try
            {
                _mediaPlayer.Play(_media);
            }
            catch (Exception ex)
            {
                Logger.Log("Error restarting playback", ex);
            }
        });
    }

    private void ApplyVideoSettings()
    {
        var screen = Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1920, 1080);

        _mediaPlayer.AspectRatio = _settings.StretchMode switch
        {
            StretchMode.Stretch => $"{screen.Width}:{screen.Height}",
            StretchMode.Fill => $"{screen.Width}:{screen.Height}",
            _ => null
        };

        float scale = _settings.QualityPreset switch
        {
            QualityPreset.P1080 => Math.Min(1f, 1080f / Math.Max(1, screen.Height)),
            QualityPreset.P1440 => Math.Min(1f, 1440f / Math.Max(1, screen.Height)),
            QualityPreset.P2160 => Math.Min(1f, 2160f / Math.Max(1, screen.Height)),
            _ => 0f
        };
        if (scale > 0f)
        {
            _mediaPlayer.Scale = scale;
        }
    }
}
