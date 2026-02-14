using System.Text.Json;

namespace WallTurbo;

public enum QualityPreset
{
    P1080,
    P1440,
    P2160,
    Original
}

public enum StretchMode
{
    Stretch,
    Fit,
    Fill,
    Center
}

public sealed class WallTurboSettings
{
    public string? VideoPath { get; set; }
    public QualityPreset QualityPreset { get; set; } = QualityPreset.P1080;
    public int Fps { get; set; } = 30;
    public StretchMode StretchMode { get; set; } = StretchMode.Stretch;
    public bool MuteAudio { get; set; } = true;
    public bool HardwareAcceleration { get; set; } = true;
    public bool RunAtStartup { get; set; } = true;
    public bool FirstRunCompleted { get; set; }
    /// <summary>When true, the user has accepted the TOS and checked "Don't show again".</summary>
    public bool TosDialogAccepted { get; set; }

    public static WallTurboSettings CreateDefaults()
    {
        return new WallTurboSettings();
    }

    public void ResetVideoOptions()
    {
        QualityPreset = QualityPreset.P1080;
        Fps = 30;
        StretchMode = StretchMode.Stretch;
        MuteAudio = true;
        HardwareAcceleration = true;
    }
}

public static class SettingsStore
{
    private static readonly string ConfigDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "WallTurbo");

    private static readonly string ConfigPath = Path.Combine(ConfigDirectory, "settings.json");

    public static WallTurboSettings Load()
    {
        try
        {
            if (!File.Exists(ConfigPath))
            {
                return WallTurboSettings.CreateDefaults();
            }

            string json = File.ReadAllText(ConfigPath);
            WallTurboSettings? settings = JsonSerializer.Deserialize<WallTurboSettings>(json);
            return settings ?? WallTurboSettings.CreateDefaults();
        }
        catch
        {
            return WallTurboSettings.CreateDefaults();
        }
    }

    public static void Save(WallTurboSettings settings)
    {
        Directory.CreateDirectory(ConfigDirectory);
        string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(ConfigPath, json);
    }
}
