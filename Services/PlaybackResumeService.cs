using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace TNMediaPlayer.Services
{
    /// <summary>
    /// Service to remember playback positions of audio and video media files.
    /// Enables seamless "Resume Playback" experience for long videos, movies, and podcasts.
    /// </summary>
    public class PlaybackResumeService
    {
        private static readonly Lazy<PlaybackResumeService> _instance = new(() => new PlaybackResumeService());
        public static PlaybackResumeService Instance => _instance.Value;

        private readonly string _storagePath;
        private readonly Dictionary<string, double> _positions = new(StringComparer.OrdinalIgnoreCase);
        private readonly object _lock = new();
        private DateTime _lastDiskSaveUtc = DateTime.MinValue;

        private PlaybackResumeService()
        {
            _storagePath = SharedDataPaths.GetFile("resume_positions.json");
            Load();
        }

        public void SavePosition(string filePath, double currentSeconds, double totalSeconds)
        {
            if (string.IsNullOrWhiteSpace(filePath)) return;

            lock (_lock)
            {
                // Only remember if played past 5s and not within 10s of the end
                if (currentSeconds > 5.0 && (totalSeconds <= 0 || currentSeconds < totalSeconds - 10.0))
                {
                    _positions[filePath] = currentSeconds;
                }
                else
                {
                    _positions.Remove(filePath);
                }
            }

            Save();
        }

        public double? GetPosition(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath)) return null;

            lock (_lock)
            {
                if (_positions.TryGetValue(filePath, out double sec) && sec > 5.0)
                {
                    return sec;
                }
            }

            return null;
        }

        public void ClearPosition(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath)) return;

            lock (_lock)
            {
                _positions.Remove(filePath);
            }

            Save(force: true);
        }

        public void ClearAll()
        {
            lock (_lock)
            {
                _positions.Clear();
            }

            Save(force: true);
        }

        private void Save(bool force = false)
        {
            try
            {
                if (!force && DateTime.UtcNow - _lastDiskSaveUtc < TimeSpan.FromSeconds(10)) return;
                lock (_lock)
                {
                    string json = JsonSerializer.Serialize(_positions, new JsonSerializerOptions { WriteIndented = true });
                    SharedDataPaths.WriteAllTextAtomic(_storagePath, json);
                    _lastDiskSaveUtc = DateTime.UtcNow;
                }
            }
            catch { }
        }

        private void Load()
        {
            try
            {
                foreach (string candidate in SharedDataPaths.GetRecoveryCandidates(_storagePath))
                {
                    Dictionary<string, double>? dict = null;
                    try { dict = JsonSerializer.Deserialize<Dictionary<string, double>>(File.ReadAllText(candidate)); }
                    catch { }
                    if (dict != null)
                    {
                        lock (_lock)
                        {
                            _positions.Clear();
                            foreach (var kvp in dict)
                            {
                                if (kvp.Value > 5.0)
                                {
                                    _positions[kvp.Key] = kvp.Value;
                                }
                            }
                        }
                        break;
                    }
                }
            }
            catch { }
        }
    }
}
