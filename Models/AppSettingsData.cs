using System;
using System.Collections.Generic;

namespace TNMediaPlayer.Models
{
    public class AppSettingsData
    {
        public int ConfigVersion { get; set; } = Services.SharedDataPaths.ConfigVersion;
        public string Language { get; set; } = "en";
        public string ThemeId { get; set; } = "dark_obsidian";
        public double Volume { get; set; } = 0.8;
        public bool IsMuted { get; set; } = false;
        public bool IsVolumeNormalizationEnabled { get; set; } = true;
        public double CrossfadeSeconds { get; set; } = 0.0;
        public double WindowOpacity { get; set; } = 1.0;
        public double SlideshowOpacity { get; set; } = 1.0;
        public int SlideshowIntervalSeconds { get; set; } = 5;
        public bool IsSlideshowFadeEnabled { get; set; } = true;
        public double SlideshowFadeSeconds { get; set; } = 1.5;
        public bool ShowSlideshowFileName { get; set; } = true;
        public bool IsSlideshowTileSidesEnabled { get; set; } = true;
        public bool IsMixMode { get; set; } = true;
        public bool PlayGroupsSequentially { get; set; } = false;
        public bool IsAlwaysOnTop { get; set; } = false;
        public int RepeatMode { get; set; } = 0;
        public bool IsShuffle { get; set; } = true;
        public bool IsAutoJumpEnabled { get; set; } = true;

        // Smart Queue: rules are evaluated from first to fourth, like multi-column sorting.
        public bool IsSmartQueueEnabled { get; set; } = false;
        public List<string> SmartQueueRules { get; set; } = new() { "PriorityHigh", "BpmSlow", "RatingHigh", "DurationLong" };
        public int SmartQueueBpmThreshold { get; set; } = 100;
        public double SmartQueueDurationMinutes { get; set; } = 3.0;

        // Optional playback history. It is intentionally disabled by default.
        public bool IsPlaybackHistoryLogEnabled { get; set; } = false;
        public int PlaybackHistoryLogMaxSizeMb { get; set; } = 5;

        // Periodic live-session recovery after power loss or forced termination.
        public bool IsCrashRecoveryEnabled { get; set; } = true;
        public int CrashRecoveryIntervalSeconds { get; set; } = 30;

        // Automatically rebuild the audio engine when the Windows default output
        // disappears or changes (Bluetooth, HDMI, USB DAC, etc.).
        public bool IsAudioDeviceRecoveryEnabled { get; set; } = true;
        public int AudioDeviceRetrySeconds { get; set; } = 2;
        public int AudioDeviceMaxRetryMinutes { get; set; } = 5;

        // Full-screen fireworks shown whenever a playlist/queue completes a round.
        public bool IsQueueCelebrationEnabled { get; set; } = true;
        public double QueueCelebrationDurationSeconds { get; set; } = 10.0;

        // Animated, click-through track title shown when a new song starts.
        public bool IsSongParadeEnabled { get; set; } = true;
        public double SongParadeDurationSeconds { get; set; } = 10.0;
        public string SongParadeSpeed { get; set; } = "Slow";
        public int SongParadeFontSizeLevel { get; set; } = 5;
        public int SongParadeVerticalPosition { get; set; } = 7;
        public string SongParadeDirection { get; set; } = "LeftToRight";
        public string SongParadeEffectTheme { get; set; } = "MusicNotes";
        public string SongParadeColorTheme { get; set; } = "Rainbow";
        public double SongParadeOpacity { get; set; } = 0.70;
        public int SongParadeWidthPercent { get; set; } = 70;

        // Window Bounds & State (Default: Standard Balanced HD 1040x640)
        public double WindowLeft { get; set; } = -1;
        public double WindowTop { get; set; } = -1;
        public double WindowWidth { get; set; } = 1040;
        public double WindowHeight { get; set; } = 640;
        public bool IsMaximized { get; set; } = false;

        // Visualizer / Equalizer (Default: Style 2 - Mirror Spectrum)
        public int VisualizerStyleIndex { get; set; } = 2;
        public string VisualizerColorScheme { get; set; } = "Rainbow";
        public double VisualizerSpeed { get; set; } = 1.0;
        public double EqHeight { get; set; } = 500.0;
        public double EqOpacity { get; set; } = 80.0;
        public double EqBarWidthPercent { get; set; } = 70.0;
        public string EqPresetName { get; set; } = "Flat";
        public bool IsEqWatchdogEnabled { get; set; } = true;
        public int EqWatchdogIntervalSeconds { get; set; } = 5;
        public string? CustomSpritePath { get; set; }
        public double CustomSpriteSizePercent { get; set; } = 22.0;
        public double CustomSpriteSpeed { get; set; } = 1.0;
        public double CustomSpritePlaybackSpeed { get; set; } = 1.0;
        public double CustomSpriteOpacityPercent { get; set; } = 100.0;
        public bool IsCustomSpriteOverlayEnabled { get; set; } = true;
        public string CustomSpritePlaybackMode { get; set; } = "Music";
        public bool PlayCustomSpriteOnStartup { get; set; } = true;

        // Title Marquee on Hover
        public bool IsMarqueeEnabled { get; set; } = true;
        public double MarqueeSpeed { get; set; } = 0.5;

        // Last Playback State
        public string? ActivePlaylistName { get; set; }
        public string? LastPlayedFilePath { get; set; }
        public double LastPlaybackPositionSeconds { get; set; } = 0.0;
    }
}
