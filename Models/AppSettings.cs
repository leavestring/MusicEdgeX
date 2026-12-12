namespace MusicEdge.Models;

public sealed class AppSettings
{
    public const int MinLyricOffsetMs = -3000;
    public const int MaxLyricOffsetMs = 3000;
    public const int LyricOffsetStepMs = 100;

    public string EdgeSide { get; set; } = "Right";

    public int HoverDelayMs { get; set; } = 300;

    public int CollapseDelayMs { get; set; } = 650;

    public int HideDelayMs { get; set; } = 1400;

    public bool DisableInFullscreen { get; set; } = true;

    public bool AutoStart { get; set; } = false;

    public bool StartPinned { get; set; } = false;

    public bool UsePlayerCap { get; set; } = true;

    public string PlayerCapHost { get; set; } = "127.0.0.1:8765";

    public string PlayerCapPlayer { get; set; } = string.Empty;

    public int LyricOffsetMs { get; set; }
    public int LyricFontSize { get; set; } = 24;
    public bool ShowTranslation { get; set; } = true;

    public AppSettings Clone() => new()
    {
        EdgeSide = EdgeSide,
        HoverDelayMs = HoverDelayMs,
        CollapseDelayMs = CollapseDelayMs,
        HideDelayMs = HideDelayMs,
        DisableInFullscreen = DisableInFullscreen,
        AutoStart = AutoStart,
        StartPinned = StartPinned,
        UsePlayerCap = UsePlayerCap,
        PlayerCapHost = PlayerCapHost,
        PlayerCapPlayer = PlayerCapPlayer,
        LyricOffsetMs = LyricOffsetMs,
        LyricFontSize = LyricFontSize,
        ShowTranslation = ShowTranslation
    };
}
