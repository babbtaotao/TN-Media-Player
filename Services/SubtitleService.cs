using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using TNMediaPlayer.Models;

namespace TNMediaPlayer.Services
{
    public class SubtitleService
    {
        private static readonly Lazy<SubtitleService> _instance = new(() => new SubtitleService());
        public static SubtitleService Instance => _instance.Value;

        public List<SubtitleItem> Subtitles { get; } = new();
        public bool IsEnabled { get; set; } = true;
        public string? CurrentSubtitleFile { get; private set; }

        public event EventHandler? SubtitleLoaded;

        private SubtitleService() { }

        public bool AutoDetectSubtitle(string mediaFilePath)
        {
            if (string.IsNullOrEmpty(mediaFilePath) || !File.Exists(mediaFilePath))
                return false;

            string dir = Path.GetDirectoryName(mediaFilePath) ?? "";
            string baseName = Path.GetFileNameWithoutExtension(mediaFilePath);

            // Candidate search order: exact matching name first, then language variants
            string[] extensions = { ".srt", ".vtt" };
            string[] suffixes = { "", ".th", ".thai", ".en", ".eng" };

            foreach (var suffix in suffixes)
            {
                foreach (var ext in extensions)
                {
                    string candidate = Path.Combine(dir, $"{baseName}{suffix}{ext}");
                    if (File.Exists(candidate))
                    {
                        return LoadFromFile(candidate);
                    }
                }
            }

            // Fallback: any .srt/.vtt starting with media base name
            try
            {
                var dirInfo = new DirectoryInfo(dir);
                var match = dirInfo.GetFiles($"{baseName}*.srt")
                                   .Concat(dirInfo.GetFiles($"{baseName}*.vtt"))
                                   .FirstOrDefault();
                if (match != null)
                {
                    return LoadFromFile(match.FullName);
                }
            }
            catch
            {
                // Ignore directory enumeration errors
            }

            Clear();
            return false;
        }

        public bool LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath)) return false;

            try
            {
                string text = File.ReadAllText(filePath, Encoding.UTF8);
                string ext = Path.GetExtension(filePath).ToLowerInvariant();

                List<SubtitleItem> parsed = ext switch
                {
                    ".srt" => ParseSrt(text),
                    ".vtt" => ParseVtt(text),
                    _ => ParseSrt(text)
                };

                Subtitles.Clear();
                Subtitles.AddRange(parsed);
                CurrentSubtitleFile = filePath;
                SubtitleLoaded?.Invoke(this, EventArgs.Empty);
                return Subtitles.Count > 0;
            }
            catch
            {
                return false;
            }
        }

        public void Clear()
        {
            Subtitles.Clear();
            CurrentSubtitleFile = null;
            SubtitleLoaded?.Invoke(this, EventArgs.Empty);
        }

        public string? GetCurrentText(TimeSpan current)
        {
            if (!IsEnabled || Subtitles.Count == 0) return null;

            for (int i = 0; i < Subtitles.Count; i++)
            {
                var sub = Subtitles[i];
                if (current >= sub.Start && current <= sub.End)
                {
                    return sub.Text;
                }
            }
            return null;
        }

        private static List<SubtitleItem> ParseSrt(string content)
        {
            var list = new List<SubtitleItem>();
            // Normalize line endings
            content = content.Replace("\r\n", "\n").Replace("\r", "\n");
            var blocks = Regex.Split(content, @"\n\s*\n");

            var timeRegex = new Regex(@"(\d{1,2}:\d{2}:\d{2}[,\.]\d{1,3})\s*-->\s*(\d{1,2}:\d{2}:\d{2}[,\.]\d{1,3})");

            int index = 1;
            foreach (var block in blocks)
            {
                var lines = block.Split('\n', StringSplitOptions.RemoveEmptyEntries);
                if (lines.Length < 2) continue;

                Match? match = null;
                int textStartIndex = 1;

                for (int i = 0; i < lines.Length; i++)
                {
                    var m = timeRegex.Match(lines[i]);
                    if (m.Success)
                    {
                        match = m;
                        textStartIndex = i + 1;
                        break;
                    }
                }

                if (match != null && match.Success)
                {
                    if (TryParseTimestamp(match.Groups[1].Value, out TimeSpan start) &&
                        TryParseTimestamp(match.Groups[2].Value, out TimeSpan end))
                    {
                        var textLines = new List<string>();
                        for (int i = textStartIndex; i < lines.Length; i++)
                        {
                            string cleaned = StripHtmlTags(lines[i].Trim());
                            if (!string.IsNullOrEmpty(cleaned))
                            {
                                textLines.Add(cleaned);
                            }
                        }

                        if (textLines.Count > 0)
                        {
                            list.Add(new SubtitleItem
                            {
                                Index = index++,
                                Start = start,
                                End = end,
                                Text = string.Join(Environment.NewLine, textLines)
                            });
                        }
                    }
                }
            }

            return list;
        }

        private static List<SubtitleItem> ParseVtt(string content)
        {
            var list = new List<SubtitleItem>();
            content = content.Replace("\r\n", "\n").Replace("\r", "\n");
            var blocks = Regex.Split(content, @"\n\s*\n");

            var timeRegex = new Regex(@"(?:(\d{1,2}:)?\d{2}:\d{2}[\.]\d{1,3})\s*-->\s*(?:(\d{1,2}:)?\d{2}:\d{2}[\.]\d{1,3})");

            int index = 1;
            foreach (var block in blocks)
            {
                if (block.StartsWith("WEBVTT", StringComparison.OrdinalIgnoreCase)) continue;

                var lines = block.Split('\n', StringSplitOptions.RemoveEmptyEntries);
                if (lines.Length < 1) continue;

                Match? match = null;
                int textStartIndex = 0;

                for (int i = 0; i < lines.Length; i++)
                {
                    var m = timeRegex.Match(lines[i]);
                    if (m.Success)
                    {
                        match = m;
                        textStartIndex = i + 1;
                        break;
                    }
                }

                if (match != null && match.Success)
                {
                    string raw = match.Value;
                    var parts = raw.Split(new[] { "-->" }, StringSplitOptions.TrimEntries);
                    if (parts.Length == 2 &&
                        TryParseTimestamp(parts[0], out TimeSpan start) &&
                        TryParseTimestamp(parts[1], out TimeSpan end))
                    {
                        var textLines = new List<string>();
                        for (int i = textStartIndex; i < lines.Length; i++)
                        {
                            string cleaned = StripHtmlTags(lines[i].Trim());
                            if (!string.IsNullOrEmpty(cleaned))
                            {
                                textLines.Add(cleaned);
                            }
                        }

                        if (textLines.Count > 0)
                        {
                            list.Add(new SubtitleItem
                            {
                                Index = index++,
                                Start = start,
                                End = end,
                                Text = string.Join(Environment.NewLine, textLines)
                            });
                        }
                    }
                }
            }

            return list;
        }

        private static bool TryParseTimestamp(string ts, out TimeSpan time)
        {
            time = TimeSpan.Zero;
            ts = ts.Trim().Replace(',', '.');

            // Format might be mm:ss.fff or hh:mm:ss.fff
            string[] parts = ts.Split(':');
            try
            {
                if (parts.Length == 2)
                {
                    // mm:ss.fff
                    int min = int.Parse(parts[0], CultureInfo.InvariantCulture);
                    double sec = double.Parse(parts[1], CultureInfo.InvariantCulture);
                    time = TimeSpan.FromMinutes(min) + TimeSpan.FromSeconds(sec);
                    return true;
                }
                else if (parts.Length == 3)
                {
                    // hh:mm:ss.fff
                    int hours = int.Parse(parts[0], CultureInfo.InvariantCulture);
                    int min = int.Parse(parts[1], CultureInfo.InvariantCulture);
                    double sec = double.Parse(parts[2], CultureInfo.InvariantCulture);
                    time = TimeSpan.FromHours(hours) + TimeSpan.FromMinutes(min) + TimeSpan.FromSeconds(sec);
                    return true;
                }
            }
            catch
            {
                return false;
            }

            return false;
        }

        private static string StripHtmlTags(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            return Regex.Replace(input, "<.*?>", string.Empty);
        }
    }
}
