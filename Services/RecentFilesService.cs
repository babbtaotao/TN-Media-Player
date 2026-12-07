using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace TNMediaPlayer.Services
{
    public class RecentFilesService
    {
        private static readonly Lazy<RecentFilesService> _instance = new(() => new RecentFilesService());
        public static RecentFilesService Instance => _instance.Value;

        private const int MaxItems = 30;
        private readonly string _storagePath;

        public ObservableCollection<string> RecentFiles { get; } = new();

        public event Action? RecentFilesChanged;

        private RecentFilesService()
        {
            string appData = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "TNMediaPlayer");

            if (!Directory.Exists(appData))
            {
                try { Directory.CreateDirectory(appData); } catch { }
            }

            _storagePath = Path.Combine(appData, "recent_files.json");
            Load();
        }

        public void Add(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath)) return;

            // Remove if already exists so we can bump to top
            int existingIndex = -1;
            for (int i = 0; i < RecentFiles.Count; i++)
            {
                if (string.Equals(RecentFiles[i], filePath, StringComparison.OrdinalIgnoreCase))
                {
                    existingIndex = i;
                    break;
                }
            }

            if (existingIndex >= 0)
            {
                RecentFiles.RemoveAt(existingIndex);
            }

            RecentFiles.Insert(0, filePath);

            while (RecentFiles.Count > MaxItems)
            {
                RecentFiles.RemoveAt(RecentFiles.Count - 1);
            }

            Save();
            RecentFilesChanged?.Invoke();
        }

        public void Clear()
        {
            RecentFiles.Clear();
            Save();
            RecentFilesChanged?.Invoke();
        }

        private void Save()
        {
            try
            {
                string json = JsonSerializer.Serialize(RecentFiles.ToList(), new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_storagePath, json);
            }
            catch { }
        }

        private void Load()
        {
            try
            {
                if (File.Exists(_storagePath))
                {
                    string json = File.ReadAllText(_storagePath);
                    var list = JsonSerializer.Deserialize<string[]>(json);
                    if (list != null)
                    {
                        RecentFiles.Clear();
                        foreach (var path in list.Where(File.Exists).Take(MaxItems))
                        {
                            RecentFiles.Add(path);
                        }
                    }
                }
            }
            catch { }
        }
    }
}
