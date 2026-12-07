using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using TNMediaPlayer.Models;

namespace TNMediaPlayer.Services
{
    public class PlaylistData
    {
        [JsonPropertyName("playlist_id")]
        public string PlaylistId { get; set; } = Guid.NewGuid().ToString();

        [JsonPropertyName("is_included_in_mix")]
        public bool IsIncludedInMix { get; set; } = true;
        [JsonPropertyName("playlist_name")]
        public string PlaylistName { get; set; } = "TN Playlist";

        [JsonPropertyName("updated_at")]
        public string UpdatedAt { get; set; } = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        [JsonPropertyName("total_items")]
        public int TotalItems { get; set; }

        [JsonPropertyName("items")]
        public List<MediaItem> Items { get; set; } = new();
    }

    public static class PlaylistService
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            PropertyNameCaseInsensitive = true
        };

        public static void ExportPlaylist(string filePath, IEnumerable<MediaItem> items, string name = "TN Playlist")
        {
            var data = new PlaylistData
            {
                PlaylistName = name,
                UpdatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                Items = new List<MediaItem>(items)
            };
            data.TotalItems = data.Items.Count;

            string json = JsonSerializer.Serialize(data, JsonOptions);
            File.WriteAllText(filePath, json);
        }

        public static List<MediaItem> ImportPlaylist(string filePath)
        {
            return TryImportPlaylist(filePath, out var data, out _) ? data.Items : new List<MediaItem>();
        }

        public static bool TryImportPlaylist(string filePath, out PlaylistData data, out string error)
        {
            data = new PlaylistData();
            error = string.Empty;
            if (!File.Exists(filePath))
            {
                error = "File not found.";
                return false;
            }

            try
            {
                string json = File.ReadAllText(filePath);
                using var document = JsonDocument.Parse(json);
                if (document.RootElement.ValueKind != JsonValueKind.Object ||
                    !document.RootElement.TryGetProperty("playlist_name", out var nameElement) ||
                    nameElement.ValueKind != JsonValueKind.String ||
                    !document.RootElement.TryGetProperty("items", out var itemsElement) ||
                    itemsElement.ValueKind != JsonValueKind.Array)
                {
                    error = "This JSON file is not a TN Media Player playlist.";
                    return false;
                }

                var imported = JsonSerializer.Deserialize<PlaylistData>(json, JsonOptions);
                if (imported?.Items != null)
                {
                    // Validate items and restore any missing file properties.
                    foreach (var item in imported.Items)
                    {
                        if (File.Exists(item.FilePath))
                        {
                            var fi = new FileInfo(item.FilePath);
                            if (string.IsNullOrEmpty(item.FileName)) item.FileName = fi.Name;
                            if (string.IsNullOrEmpty(item.Title)) item.Title = Path.GetFileNameWithoutExtension(fi.Name);
                            if (string.IsNullOrEmpty(item.Extension)) item.Extension = fi.Extension.ToUpperInvariant().TrimStart('.');
                            if (item.FileSizeBytes <= 0) item.FileSizeBytes = fi.Length;
                        }
                    }

                    data = imported;
                    return true;
                }
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }

            error = "The playlist has no readable items collection.";
            return false;
        }
    }
}
