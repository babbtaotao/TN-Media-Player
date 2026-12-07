using System;
using System.IO;
using System.Text;
using System.Linq;

namespace TNMediaPlayer.Services
{
    public static class PlaybackDiagnostics
    {
        private static readonly object Sync = new();
        private static bool _enabled;
        private static int _maxSizeMb = 5;
        private static string? _currentLogFilePath;

        public static bool Enabled
        {
            get { lock (Sync) return _enabled; }
        }

        public static string LogDirectory => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "TNMediaPlayer", "logs");

        public static string? GetLatestExistingLogFilePath()
        {
            lock (Sync)
            {
                if (_currentLogFilePath != null && File.Exists(_currentLogFilePath)) return _currentLogFilePath;
                if (!Directory.Exists(LogDirectory)) return null;
                return Directory.EnumerateFiles(LogDirectory, "playback-*.log")
                    .OrderByDescending(path => File.GetLastWriteTimeUtc(path))
                    .FirstOrDefault();
            }
        }

        public static void Configure(bool enabled, int maxSizeMb)
        {
            lock (Sync)
            {
                bool wasEnabled = _enabled;
                _enabled = enabled;
                _maxSizeMb = Math.Clamp(maxSizeMb, 1, 100);
                if (!enabled)
                {
                    _currentLogFilePath = null;
                    return;
                }

                Directory.CreateDirectory(LogDirectory);
                _currentLogFilePath = FindCurrentDailyLogFile();
                if (!wasEnabled)
                    AppendLine("LOGGING_ENABLED", $"MaxFileSizeMb={_maxSizeMb}");
            }
        }

        public static void Log(string eventName, string details = "")
        {
            try
            {
                lock (Sync)
                {
                    if (!_enabled) return;
                    AppendLine(eventName, details);
                }
            }
            catch { }
        }

        private static void AppendLine(string eventName, string details)
        {
            RotateIfNeeded();
            string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} | {eventName} | {details}{Environment.NewLine}";
            File.AppendAllText(_currentLogFilePath!, line, new UTF8Encoding(false));
        }

        private static string FindCurrentDailyLogFile()
        {
            string datePrefix = $"playback-{DateTime.Now:yyyy-MM-dd}";
            var dailyFiles = Directory.EnumerateFiles(LogDirectory, $"{datePrefix}*.log")
                .Select(path => new { Path = path, Number = ParseDailySequence(path, datePrefix) })
                .Where(item => item.Number > 0)
                .OrderByDescending(item => item.Number)
                .FirstOrDefault();
            return dailyFiles?.Path ?? Path.Combine(LogDirectory, $"{datePrefix}.log");
        }

        private static int ParseDailySequence(string path, string datePrefix)
        {
            string name = Path.GetFileNameWithoutExtension(path);
            if (string.Equals(name, datePrefix, StringComparison.OrdinalIgnoreCase)) return 1;
            string sequencePrefix = datePrefix + "-";
            return name.StartsWith(sequencePrefix, StringComparison.OrdinalIgnoreCase) &&
                   int.TryParse(name[sequencePrefix.Length..], out int number) ? number : 0;
        }

        private static void RotateIfNeeded()
        {
            string datePrefix = $"playback-{DateTime.Now:yyyy-MM-dd}";
            if (_currentLogFilePath == null ||
                !Path.GetFileName(_currentLogFilePath).StartsWith(datePrefix, StringComparison.OrdinalIgnoreCase))
            {
                _currentLogFilePath = FindCurrentDailyLogFile();
            }
            long limit = (long)_maxSizeMb * 1024 * 1024;
            if (!File.Exists(_currentLogFilePath) || new FileInfo(_currentLogFilePath).Length < limit) return;
            int next = Math.Max(2, ParseDailySequence(_currentLogFilePath, datePrefix) + 1);
            _currentLogFilePath = Path.Combine(LogDirectory, $"{datePrefix}-{next:0000}.log");
        }
    }
}
