using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;

namespace TNMediaPlayer.Services
{
    public sealed class CrashRecoveryState
    {
        public DateTime SavedAt { get; set; }
        public string? ActivePlaylistId { get; set; }
        public string? MediaPath { get; set; }
        public double PositionSeconds { get; set; }
        public bool WasPlaying { get; set; }
        public bool SlideshowEnabled { get; set; }
        public string? SlideshowGroupName { get; set; }
        public string? SlideshowImagePath { get; set; }
        public int SlideshowIntervalSeconds { get; set; }
        public bool SlideshowShuffle { get; set; }
        public bool SlideshowMixMode { get; set; }
        public List<SlideshowRecoveryGroup> SlideshowGroups { get; set; } = new();
    }

    public sealed class SlideshowRecoveryGroup
    {
        public string Name { get; set; } = "Album";
        public bool IsIncludedInMix { get; set; }
        public List<string> Images { get; set; } = new();
        public List<string> SourceFolders { get; set; } = new();
    }

    public static class CrashRecoveryService
    {
        private static string StatePath => SharedDataPaths.GetFile("crash_recovery.json", false);
        private static string MarkerPath => SharedDataPaths.GetFile("session_running.lock", false);

        public static bool BeginSession()
        {
            bool crashed = File.Exists(MarkerPath);
            try { File.WriteAllText(MarkerPath, DateTime.UtcNow.ToString("O")); } catch { }
            return crashed;
        }

        public static void Save(CrashRecoveryState state)
        {
            try
            {
                state.SavedAt = DateTime.Now;
                SharedDataPaths.WriteAllTextAtomic(StatePath,
                    JsonSerializer.Serialize(state, new JsonSerializerOptions { WriteIndented = true }));
            }
            catch { }
        }

        public static CrashRecoveryState? Load()
        {
            foreach (string candidate in SharedDataPaths.GetRecoveryCandidates(StatePath))
            {
                try
                {
                    var state = JsonSerializer.Deserialize<CrashRecoveryState>(File.ReadAllText(candidate));
                    if (state != null) return state;
                }
                catch { }
            }
            return null;
        }

        public static void EndSession()
        {
            try { if (File.Exists(MarkerPath)) File.Delete(MarkerPath); } catch { }
        }
    }
}
