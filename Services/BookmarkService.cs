using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using TNMediaPlayer.Models;

namespace TNMediaPlayer.Services
{
    public class BookmarkService
    {
        private static readonly Lazy<BookmarkService> _instance = new(() => new BookmarkService());
        public static BookmarkService Instance => _instance.Value;

        public ObservableCollection<MediaBookmark> CurrentBookmarks { get; } = new();

        public bool IsBatchUpdating { get; set; } = false;

        private readonly Dictionary<string, List<MediaBookmark>> _fallbackStore = new(StringComparer.OrdinalIgnoreCase);
        private readonly string _appDataStorageFile;
        private string _activeMediaFilePath = string.Empty;

        private BookmarkService()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string dir = Path.Combine(appData, "TNMediaPlayer");
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            _appDataStorageFile = Path.Combine(dir, "saved_bookmarks.json");
            LoadFallbackFromDisk();
        }

        public string GetJsonFilePath(string mediaFilePath)
        {
            if (string.IsNullOrWhiteSpace(mediaFilePath)) return string.Empty;
            return Path.ChangeExtension(mediaFilePath, ".json");
        }

        public void LoadBookmarksForMedia(string filePath, TimeSpan totalDuration)
        {
            _activeMediaFilePath = filePath;
            CurrentBookmarks.Clear();
            if (string.IsNullOrWhiteSpace(filePath)) return;

            string jsonPath = GetJsonFilePath(filePath);
            bool loadedFromFile = false;

            // 1. Try loading directly from <media_file>.json in the same folder
            if (!string.IsNullOrEmpty(jsonPath) && File.Exists(jsonPath))
            {
                try
                {
                    string json = File.ReadAllText(jsonPath);
                    var doc = JsonSerializer.Deserialize<MediaBookmarkFileDto>(json);
                    if (doc?.Bookmarks != null && doc.Bookmarks.Count > 0)
                    {
                        var sortedItems = doc.Bookmarks.OrderBy(b => b.PositionMs).ToList();
                        foreach (var item in sortedItems)
                        {
                            var bookmark = new MediaBookmark
                            {
                                NumericId = item.Id,
                                MediaFilePath = filePath,
                                Time = TimeSpan.FromMilliseconds(item.PositionMs),
                                Type = item.Type ?? "jump",
                                Title = string.IsNullOrWhiteSpace(item.Note) ? $"Bookmark {item.Id}" : item.Note,
                                CreatedAt = DateTime.TryParse(item.CreatedAt, out var dt) ? dt : DateTime.Now
                            };

                            if (totalDuration > TimeSpan.Zero)
                            {
                                bookmark.Percentage = Math.Clamp(bookmark.Time.TotalSeconds / totalDuration.TotalSeconds, 0, 1);
                            }

                            bookmark.PropertyChanged += Bookmark_PropertyChanged;
                            CurrentBookmarks.Add(bookmark);
                        }
                        loadedFromFile = true;
                    }
                }
                catch
                {
                    // If parse error, fall back to fallback store
                }
            }

            // 2. Fallback to cached store if no local json file
            if (!loadedFromFile && _fallbackStore.TryGetValue(filePath, out var fallbackList))
            {
                var sorted = fallbackList.OrderBy(b => b.Time).ToList();
                foreach (var b in sorted)
                {
                    if (totalDuration > TimeSpan.Zero)
                    {
                        b.Percentage = Math.Clamp(b.Time.TotalSeconds / totalDuration.TotalSeconds, 0, 1);
                    }
                    b.PropertyChanged += Bookmark_PropertyChanged;
                    CurrentBookmarks.Add(b);
                }
            }
        }

        private void Bookmark_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (IsBatchUpdating) return;
            if (e.PropertyName is nameof(MediaBookmark.Title) or nameof(MediaBookmark.Type))
            {
                SaveCurrentMediaBookmarks();
            }
        }

        public void RefreshPercentages(TimeSpan totalDuration)
        {
            if (totalDuration <= TimeSpan.Zero) return;
            foreach (var b in CurrentBookmarks)
            {
                b.Percentage = Math.Clamp(b.Time.TotalSeconds / totalDuration.TotalSeconds, 0, 1);
            }
        }

        public MediaBookmark AddBookmark(string filePath, TimeSpan time, TimeSpan totalDuration, string? customTitle = null, string type = "jump")
        {
            if (string.IsNullOrWhiteSpace(filePath)) filePath = _activeMediaFilePath;
            if (string.IsNullOrWhiteSpace(filePath)) filePath = "UnknownMedia";
            _activeMediaFilePath = filePath;

            double pct = (totalDuration > TimeSpan.Zero)
                ? Math.Clamp(time.TotalSeconds / totalDuration.TotalSeconds, 0, 1)
                : 0.0;

            int nextId = CurrentBookmarks.Count > 0 ? CurrentBookmarks.Max(b => b.NumericId) + 1 : 1;
            string defaultName = string.Equals(type, "jump", StringComparison.OrdinalIgnoreCase)
                ? $"Jump Point {CurrentBookmarks.Count(b => b.IsJump) + 1}"
                : $"Bookmark {CurrentBookmarks.Count(b => b.IsStart) + 1}";

            string title = string.IsNullOrWhiteSpace(customTitle)
                ? defaultName
                : customTitle;

            var bookmark = new MediaBookmark
            {
                NumericId = nextId,
                MediaFilePath = filePath,
                Time = time,
                Title = title,
                Type = type,
                Percentage = pct,
                CreatedAt = DateTime.Now
            };

            bookmark.PropertyChanged += Bookmark_PropertyChanged;

            // Insert sorted by time
            int insertIndex = 0;
            while (insertIndex < CurrentBookmarks.Count && CurrentBookmarks[insertIndex].Time < bookmark.Time)
            {
                insertIndex++;
            }
            CurrentBookmarks.Insert(insertIndex, bookmark);

            // Re-sequence numeric IDs neatly
            for (int i = 0; i < CurrentBookmarks.Count; i++)
            {
                CurrentBookmarks[i].NumericId = i + 1;
            }

            SaveCurrentMediaBookmarks();
            return bookmark;
        }

        public void RemoveBookmark(MediaBookmark bookmark)
        {
            bookmark.PropertyChanged -= Bookmark_PropertyChanged;
            CurrentBookmarks.Remove(bookmark);

            // Re-sequence IDs
            for (int i = 0; i < CurrentBookmarks.Count; i++)
            {
                CurrentBookmarks[i].NumericId = i + 1;
            }

            SaveCurrentMediaBookmarks();
        }

        public void SortBookmarks()
        {
            try
            {
                var sorted = CurrentBookmarks.OrderBy(b => b.Time).ToList();
                for (int i = 0; i < sorted.Count; i++)
                {
                    sorted[i].NumericId = i + 1;
                    int oldIndex = CurrentBookmarks.IndexOf(sorted[i]);
                    if (oldIndex != i && oldIndex >= 0 && i < CurrentBookmarks.Count)
                    {
                        CurrentBookmarks.Move(oldIndex, i);
                    }
                }
                SaveCurrentMediaBookmarks();
            }
            catch { }
        }

        public void ClearBookmarksForMedia(string filePath)
        {
            foreach (var b in CurrentBookmarks)
            {
                b.PropertyChanged -= Bookmark_PropertyChanged;
            }
            CurrentBookmarks.Clear();

            string jsonPath = GetJsonFilePath(filePath);
            if (!string.IsNullOrEmpty(jsonPath) && File.Exists(jsonPath))
            {
                try
                {
                    File.Delete(jsonPath);
                }
                catch { }
            }

            if (!string.IsNullOrEmpty(filePath))
            {
                _fallbackStore.Remove(filePath);
            }
            SaveFallbackToDisk();
        }

        public MediaBookmark? GetNextBookmark(TimeSpan currentPosition)
        {
            if (CurrentBookmarks.Count == 0) return null;

            var sorted = CurrentBookmarks.OrderBy(b => b.Time).ToList();

            // Ahead by > 150ms to prevent getting stuck
            var next = sorted.FirstOrDefault(b => b.Time > currentPosition + TimeSpan.FromMilliseconds(150));

            // If reached the end, loop back to the first one at the front!
            return next ?? sorted[0];
        }

        public MediaBookmark? GetPreviousBookmark(TimeSpan currentPosition)
        {
            if (CurrentBookmarks.Count == 0) return null;

            var sorted = CurrentBookmarks.OrderBy(b => b.Time).ToList();

            // Requirement 13: Instant 1-click jump to left without resistance
            // If current position is within 1.2 seconds of a bookmark, jump to the bookmark BEFORE it
            var currentOrPassed = sorted.LastOrDefault(b => b.Time <= currentPosition + TimeSpan.FromMilliseconds(50));
            if (currentOrPassed != null)
            {
                int idx = sorted.IndexOf(currentOrPassed);
                if ((currentPosition - currentOrPassed.Time).TotalSeconds < 1.2)
                {
                    int prevIdx = idx - 1;
                    if (prevIdx < 0) prevIdx = sorted.Count - 1;
                    return sorted[prevIdx];
                }
                else
                {
                    return currentOrPassed;
                }
            }

            return sorted[^1];
        }

        public MediaBookmark? GetAutoJumpTarget(MediaBookmark jumpPoint)
        {
            if (CurrentBookmarks.Count == 0) return null;

            var sorted = CurrentBookmarks.OrderBy(b => b.Time).ToList();

            // 1. Look for the next 'start' bookmark after this jump point
            var nextStart = sorted.FirstOrDefault(b => b.IsStart && b.Time > jumpPoint.Time + TimeSpan.FromMilliseconds(200));

            // 2. If reached end, loop back to the first 'start' bookmark (continuous auto-loop)
            if (nextStart == null)
            {
                nextStart = sorted.FirstOrDefault(b => b.IsStart);
            }

            // 3. Fallback: if no 'start' bookmarks exist, jump to the next bookmark or loop to first
            if (nextStart == null)
            {
                nextStart = sorted.FirstOrDefault(b => b.Time > jumpPoint.Time + TimeSpan.FromMilliseconds(200)) ?? sorted[0];
            }

            return nextStart;
        }

        public void SaveCurrentMediaBookmarks()
        {
            if (string.IsNullOrWhiteSpace(_activeMediaFilePath)) return;

            string filePath = _activeMediaFilePath;
            string jsonPath = GetJsonFilePath(filePath);

            var sorted = CurrentBookmarks.OrderBy(b => b.Time).ToList();

            var fileDto = new MediaBookmarkFileDto
            {
                MediaFile = filePath,
                MediaName = Path.GetFileName(filePath),
                UpdatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                Count = sorted.Count,
                Bookmarks = sorted.Select((b, index) => new BookmarkItemDto
                {
                    Id = index + 1,
                    PositionMs = (long)b.Time.TotalMilliseconds,
                    Type = string.IsNullOrEmpty(b.Type) ? "jump" : b.Type,
                    FormattedTime = b.FormattedTime,
                    CreatedAt = b.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                    Note = b.Title
                }).ToList()
            };

            // 1. Try saving directly into <media_file>.json
            try
            {
                if (!string.IsNullOrEmpty(jsonPath))
                {
                    string json = JsonSerializer.Serialize(fileDto, new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });
                    File.WriteAllText(jsonPath, json);
                }
            }
            catch
            {
                // In case file is in write-protected directory, continue to fallback
            }

            // 2. Also keep in fallback cache
            _fallbackStore[filePath] = sorted;
            SaveFallbackToDisk();
        }

        public void ExportToFile(string targetPath)
        {
            if (string.IsNullOrWhiteSpace(_activeMediaFilePath)) return;
            string filePath = _activeMediaFilePath;
            var sorted = CurrentBookmarks.OrderBy(b => b.Time).ToList();

            var fileDto = new MediaBookmarkFileDto
            {
                MediaFile = filePath,
                MediaName = Path.GetFileName(filePath),
                UpdatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                Count = sorted.Count,
                Bookmarks = sorted.Select((b, index) => new BookmarkItemDto
                {
                    Id = index + 1,
                    PositionMs = (long)b.Time.TotalMilliseconds,
                    Type = string.IsNullOrEmpty(b.Type) ? "jump" : b.Type,
                    FormattedTime = b.FormattedTime,
                    CreatedAt = b.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                    Note = b.Title
                }).ToList()
            };

            string json = JsonSerializer.Serialize(fileDto, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(targetPath, json);
        }

        public int ImportFromFile(string targetPath, string currentMediaFile, TimeSpan totalDuration)
        {
            if (!File.Exists(targetPath)) return 0;

            string json = File.ReadAllText(targetPath);
            var fileDto = JsonSerializer.Deserialize<MediaBookmarkFileDto>(json);
            if (fileDto?.Bookmarks == null || fileDto.Bookmarks.Count == 0) return 0;

            int count = 0;
            foreach (var item in fileDto.Bookmarks)
            {
                AddBookmark(currentMediaFile, TimeSpan.FromMilliseconds(item.PositionMs), totalDuration, item.Note, item.Type ?? "jump");
                count++;
            }
            return count;
        }

        private void SaveFallbackToDisk()
        {
            try
            {
                var dict = new Dictionary<string, MediaBookmarkFileDto>();
                foreach (var kvp in _fallbackStore)
                {
                    dict[kvp.Key] = new MediaBookmarkFileDto
                    {
                        MediaFile = kvp.Key,
                        MediaName = Path.GetFileName(kvp.Key),
                        UpdatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        Count = kvp.Value.Count,
                        Bookmarks = kvp.Value.Select((b, index) => new BookmarkItemDto
                        {
                            Id = index + 1,
                            PositionMs = (long)b.Time.TotalMilliseconds,
                            Type = b.Type,
                            FormattedTime = b.FormattedTime,
                            CreatedAt = b.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                            Note = b.Title
                        }).ToList()
                    };
                }

                string json = JsonSerializer.Serialize(dict, new JsonSerializerOptions { WriteIndented = false });
                File.WriteAllText(_appDataStorageFile, json);
            }
            catch { }
        }

        private void LoadFallbackFromDisk()
        {
            try
            {
                if (!File.Exists(_appDataStorageFile)) return;

                string json = File.ReadAllText(_appDataStorageFile);
                var dict = JsonSerializer.Deserialize<Dictionary<string, MediaBookmarkFileDto>>(json);
                if (dict == null) return;

                _fallbackStore.Clear();
                foreach (var kvp in dict)
                {
                    var list = kvp.Value.Bookmarks.Select(d => new MediaBookmark
                    {
                        NumericId = d.Id,
                        MediaFilePath = kvp.Key,
                        Time = TimeSpan.FromMilliseconds(d.PositionMs),
                        Type = d.Type,
                        Title = d.Note,
                        CreatedAt = DateTime.TryParse(d.CreatedAt, out var dt) ? dt : DateTime.Now
                    }).ToList();

                    _fallbackStore[kvp.Key] = list;
                }
            }
            catch { }
        }

        // ================= DTO CLASSES MATCHING EXACT USER JSON FORMAT =================
        public class MediaBookmarkFileDto
        {
            [JsonPropertyName("media_file")]
            public string MediaFile { get; set; } = string.Empty;

            [JsonPropertyName("media_name")]
            public string MediaName { get; set; } = string.Empty;

            [JsonPropertyName("updated_at")]
            public string UpdatedAt { get; set; } = string.Empty;

            [JsonPropertyName("count")]
            public int Count { get; set; }

            [JsonPropertyName("bookmarks")]
            public List<BookmarkItemDto> Bookmarks { get; set; } = new();
        }

        public class BookmarkItemDto
        {
            [JsonPropertyName("id")]
            public int Id { get; set; }

            [JsonPropertyName("position_ms")]
            public long PositionMs { get; set; }

            [JsonPropertyName("type")]
            public string Type { get; set; } = "start";

            [JsonPropertyName("formatted_time")]
            public string FormattedTime { get; set; } = string.Empty;

            [JsonPropertyName("created_at")]
            public string CreatedAt { get; set; } = string.Empty;

            [JsonPropertyName("note")]
            public string Note { get; set; } = string.Empty;
        }
    }
}
