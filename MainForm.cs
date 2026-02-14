namespace WallTurbo;

public partial class MainForm : Form
{
    private WallTurboSettings _settings = WallTurboSettings.CreateDefaults();
    private WallpaperEngine? _engine;
    private bool _advancedVisible;
    private bool _exitRequested;

    public MainForm()
    {
        InitializeComponent();
        InitializeSelectors();
        trayIcon.Icon = SystemIcons.Application;
        LoadSettings();

        if (Environment.GetCommandLineArgs().Contains("--autostart"))
        {
            Load += (s, e) =>
            {
                if (!string.IsNullOrWhiteSpace(_settings.VideoPath) && File.Exists(_settings.VideoPath))
                {
                    try
                    {
                        Logger.Log($"Autostart: Creating WallpaperEngine for: {_settings.VideoPath}");
                        _engine = new WallpaperEngine(_settings.VideoPath!, CloneSettings(_settings));
                        bool started = _engine.Start();

                        if (!started)
                        {
                            Logger.Log("Autostart: WallpaperEngine failed to start.");
                            _engine.Dispose();
                            _engine = null;
                        }
                        else
                        {
                            Logger.Log("Autostart: Wallpaper applied successfully.");
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Log("Autostart: Exception applying wallpaper", ex);
                    }
                }
                HideToTray();
            };
        }
    }

    private void InitializeSelectors()
    {
        cboQuality.Items.AddRange(
        [
            "1080p",
            "1440p",
            "4K",
            "Original"
        ]);

        cboStretchMode.Items.AddRange(
        [
            "Stretch",
            "Fit",
            "Fill",
            "Center"
        ]);
    }

    private void LoadSettings()
    {
        _settings = SettingsStore.Load();
        _settings.RunAtStartup = true; // Always enable run at startup
        StartupManager.SetEnabled(true);
        SettingsStore.Save(_settings);

        if (!_settings.FirstRunCompleted)
        {
            _settings.RunAtStartup = true;
            StartupManager.SetEnabled(true);
            _settings.FirstRunCompleted = true;
            SettingsStore.Save(_settings);
        }

        if (_settings.RunAtStartup != StartupManager.IsEnabled())
        {
            StartupManager.SetEnabled(_settings.RunAtStartup);
        }

        ApplySettingsToUi();
        pnlAdvanced.Visible = false;
        pnlSettings.Visible = !string.IsNullOrWhiteSpace(_settings.VideoPath);
        lblSelectedVideo.Text = string.IsNullOrWhiteSpace(_settings.VideoPath)
            ? "No .mp4 selected"
            : _settings.VideoPath;
    }

    private void ApplySettingsToUi()
    {
        cboQuality.SelectedIndex = _settings.QualityPreset switch
        {
            QualityPreset.P1080 => 0,
            QualityPreset.P1440 => 1,
            QualityPreset.P2160 => 2,
            _ => 3
        };

        trkFps.Value = Math.Clamp(_settings.Fps, trkFps.Minimum, trkFps.Maximum);
        lblFpsValue.Text = trkFps.Value.ToString();

        cboStretchMode.SelectedIndex = _settings.StretchMode switch
        {
            StretchMode.Stretch => 0,
            StretchMode.Fit => 1,
            StretchMode.Fill => 2,
            _ => 3
        };

        chkMute.Checked = _settings.MuteAudio;
        chkHardwareAcceleration.Checked = _settings.HardwareAcceleration;
        chkRunAtStartup.Checked = _settings.RunAtStartup;
    }

    private void PullUiToSettings()
    {
        _settings.QualityPreset = cboQuality.SelectedIndex switch
        {
            0 => QualityPreset.P1080,
            1 => QualityPreset.P1440,
            2 => QualityPreset.P2160,
            _ => QualityPreset.Original
        };

        _settings.Fps = trkFps.Value;
        _settings.StretchMode = cboStretchMode.SelectedIndex switch
        {
            1 => StretchMode.Fit,
            2 => StretchMode.Fill,
            3 => StretchMode.Center,
            _ => StretchMode.Stretch
        };
        _settings.MuteAudio = chkMute.Checked;
        _settings.HardwareAcceleration = chkHardwareAcceleration.Checked;
        _settings.RunAtStartup = chkRunAtStartup.Checked;
    }

    private void btnVideoSelector_Click(object? sender, EventArgs e)
    {
        if (openVideoDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        _settings.VideoPath = openVideoDialog.FileName;
        _settings.ResetVideoOptions();
        ApplySettingsToUi();
        lblSelectedVideo.Text = _settings.VideoPath;
        pnlSettings.Visible = true;
        pnlAdvanced.Visible = false;
        _advancedVisible = false;
        btnAdvancedToggle.Text = "Advanced settings";
        SettingsStore.Save(_settings);
    }

    private void trkFps_Scroll(object? sender, EventArgs e)
    {
        lblFpsValue.Text = trkFps.Value.ToString();
    }

    private void btnAdvancedToggle_Click(object? sender, EventArgs e)
    {
        _advancedVisible = !_advancedVisible;
        pnlAdvanced.Visible = _advancedVisible;
        btnAdvancedToggle.Text = _advancedVisible ? "Advanced settings (hide)" : "Advanced settings";
    }

    private void btnApplyNow_Click(object? sender, EventArgs e)
    {
        Logger.Log("Apply Now clicked.");
        if (string.IsNullOrWhiteSpace(_settings.VideoPath) || !File.Exists(_settings.VideoPath))
        {
            MessageBox.Show(this, "Select a valid .mp4 file before applying.", "WallTurbo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        PullUiToSettings();
        StartupManager.SetEnabled(_settings.RunAtStartup);
        SettingsStore.Save(_settings);

        try
        {
            StopWallpaper();

            Logger.Log($"Creating WallpaperEngine for: {_settings.VideoPath}");
            _engine = new WallpaperEngine(_settings.VideoPath!, CloneSettings(_settings));
            bool started = _engine.Start();

            if (!started)
            {
                Logger.Log("WallpaperEngine failed to start.");
                _engine.Dispose();
                _engine = null;
                MessageBox.Show(this, "Failed to apply wallpaper.\nCheck logs.txt for details.", "WallTurbo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                Logger.Log("Wallpaper applied successfully.");
                HideToTray();
            }
        }
        catch (Exception ex)
        {
            Logger.Log("Exception in Apply Now", ex);
            MessageBox.Show(this, $"Failed to apply wallpaper: {ex.Message}\nCheck logs.txt for details.", "WallTurbo", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static WallTurboSettings CloneSettings(WallTurboSettings input)
    {
        return new WallTurboSettings
        {
            VideoPath = input.VideoPath,
            QualityPreset = input.QualityPreset,
            Fps = input.Fps,
            StretchMode = input.StretchMode,
            MuteAudio = input.MuteAudio,
            HardwareAcceleration = input.HardwareAcceleration,
            RunAtStartup = input.RunAtStartup,
            FirstRunCompleted = input.FirstRunCompleted
        };
    }

    private void HideToTray()
    {
        Hide();
        ShowInTaskbar = false;
    }

    private void ShowFromTray()
    {
        ShowInTaskbar = true;
        Show();
        WindowState = FormWindowState.Normal;
        Activate();
    }

    private void trayIcon_DoubleClick(object? sender, EventArgs e)
    {
        ShowFromTray();
    }

    private void trayOpenMenuItem_Click(object? sender, EventArgs e)
    {
        ShowFromTray();
    }

    private void trayExitMenuItem_Click(object? sender, EventArgs e)
    {
        _exitRequested = true;
        Close();
    }

    private void MainForm_Resize(object? sender, EventArgs e)
    {
        if (WindowState == FormWindowState.Minimized)
        {
            HideToTray();
        }
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!_exitRequested)
        {
            Logger.Log($"FormClosing cancelled (reason: {e.CloseReason}); hiding to tray.");
            e.Cancel = true;
            HideToTray();
            return;
        }

        Logger.Log($"Form closing (reason: {e.CloseReason}); stopping wallpaper.");
        trayIcon.Visible = false;
        StopWallpaper();
    }

    private void StopWallpaper()
    {
        if (_engine is null)
        {
            return;
        }

        _engine.Stop();
        _engine.Dispose();
        _engine = null;
    }
}
