using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace TNMediaPlayer.Services
{
    public sealed class PlaylistColumnOption : INotifyPropertyChanged
    {
        private bool _isVisible;
        public string Key { get; init; } = "";
        public string Label { get; init; } = "";
        public bool IsVisible
        {
            get => _isVisible;
            set { if (_isVisible == value) return; _isVisible = value; OnPropertyChanged(); }
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public sealed class PlaylistColumnSettingsService
    {
        private static readonly Lazy<PlaylistColumnSettingsService> LazyInstance = new(() => new PlaylistColumnSettingsService());
        public static PlaylistColumnSettingsService Instance => LazyInstance.Value;

        private static readonly (string Key, string Label)[] AllColumns =
        {
            ("Index", "#"), ("Status", "Status"), ("Title", "Track Title"),
            ("Artist", "Artist"), ("Album", "Album"), ("Priority", "Priority"),
            ("Bpm", "Tempo (BPM)"), ("Duration", "Duration"), ("Rating", "Rating"),
            ("PlayCount", "Plays"), ("Extension", "Type"), ("Size", "Size"), ("Path", "File Path")
        };
        private static readonly HashSet<string> DefaultVisible = new(StringComparer.Ordinal)
            { "Index", "Status", "Title", "Priority", "Bpm", "Duration", "Rating" };

        public ObservableCollection<PlaylistColumnOption> Options { get; } = new();
        public event Action? Changed;

        private PlaylistColumnSettingsService() => Load();

        public void Move(PlaylistColumnOption option, int delta)
        {
            int from = Options.IndexOf(option);
            int to = from + delta;
            if (from < 0 || to < 0 || to >= Options.Count) return;
            Options.Move(from, to);
            SaveAndNotify();
        }

        public void ShowAll()
        {
            foreach (var option in Options) option.IsVisible = true;
            SaveAndNotify();
        }

        public void ResetDefaults()
        {
            Options.Clear();
            foreach (var column in AllColumns)
                Options.Add(new PlaylistColumnOption { Key = column.Key, Label = column.Label, IsVisible = DefaultVisible.Contains(column.Key) });
            SaveAndNotify();
        }

        public void SaveAndNotify()
        {
            Save();
            Changed?.Invoke();
        }

        private static string SettingsPath => SharedDataPaths.GetFile("playlist_columns.json");

        private void Load()
        {
            try
            {
                if (File.Exists(SettingsPath))
                {
                    var saved = JsonSerializer.Deserialize<List<PlaylistColumnOption>>(File.ReadAllText(SettingsPath));
                    if (saved != null)
                    {
                        foreach (var item in saved.Where(x => AllColumns.Any(c => c.Key == x.Key))) Options.Add(item);
                        foreach (var column in AllColumns.Where(c => Options.All(x => x.Key != c.Key)))
                            Options.Add(new PlaylistColumnOption { Key = column.Key, Label = column.Label, IsVisible = DefaultVisible.Contains(column.Key) });
                    }
                }
            }
            catch { }
            if (Options.Count == 0)
            {
                foreach (var column in AllColumns)
                    Options.Add(new PlaylistColumnOption { Key = column.Key, Label = column.Label, IsVisible = DefaultVisible.Contains(column.Key) });
            }
        }

        private void Save()
        {
            try
            {
                string json = JsonSerializer.Serialize(Options.ToList(), new JsonSerializerOptions { WriteIndented = true });
                SharedDataPaths.WriteAllTextAtomic(SettingsPath, json);
            }
            catch { }
        }
    }
}
