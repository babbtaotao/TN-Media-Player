using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows.Threading;

namespace TNMediaPlayer.Services
{
    public class SlideshowGroup : INotifyPropertyChanged
    {
        private string _name = "Album 1";
        private bool _isIncludedInMix = true;

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public bool IsIncludedInMix
        {
            get => _isIncludedInMix;
            set { _isIncludedInMix = value; OnPropertyChanged(); }
        }

        public ObservableCollection<string> Images { get; } = new();
        public ObservableCollection<string> SourceFolders { get; } = new();

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
    }

    public class SlideshowJsonData
    {
        public string? name { get; set; }
        public int interval_seconds { get; set; } = 5;
        public bool is_shuffle { get; set; } = false;
        public bool is_mix_mode { get; set; } = false;
        public int count { get; set; } = 0;
        public List<string> images { get; set; } = new();
        public List<string> folders { get; set; } = new();
    }

    public sealed class SlideshowLibraryData
    {
        public int interval_seconds { get; set; } = 5;
        public bool is_shuffle { get; set; }
        public bool is_mix_mode { get; set; }
        public string? active_group { get; set; }
        public List<SlideshowLibraryGroupData> groups { get; set; } = new();
    }

    public sealed class SlideshowLibraryGroupData
    {
        public string name { get; set; } = "Album";
        public bool included_in_mix { get; set; } = true;
        public List<string> images { get; set; } = new();
        public List<string> folders { get; set; } = new();
    }

    public class SlideshowService : INotifyPropertyChanged
    {
        private static readonly Lazy<SlideshowService> _instance = new(() => new SlideshowService());
        public static SlideshowService Instance => _instance.Value;

        private static readonly HashSet<string> SupportedImageExts = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".webp", ".bmp", ".gif"
        };

        private readonly DispatcherTimer _timer;
        private readonly Random _rand = new();

        public ObservableCollection<SlideshowGroup> Groups { get; } = new();

        private SlideshowGroup _activeGroup;
        public SlideshowGroup ActiveGroup
        {
            get => _activeGroup;
            set
            {
                if (_activeGroup != value && value != null)
                {
                    _activeGroup = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Images));
                    GroupChanged?.Invoke(_activeGroup);
                    StateChanged?.Invoke(IsEnabled);
                }
            }
        }

        // Forwarding property for seamless backwards compatibility
        public ObservableCollection<string> Images => ActiveGroup.Images;

        public int IntervalSeconds { get; set; } = 5;
        public bool IsShuffle { get; set; } = false;
        public bool IsMixMode { get; set; } = false;
        public bool IsEnabled { get; set; } = false;
        public bool IsPaused { get; private set; } = false;
        public bool IsRunning => IsEnabled;

        public int CurrentIndex { get; private set; } = -1;
        public string? CurrentImagePath { get; private set; }

        public event Action<string?>? ImageChanged;
        public event Action<bool>? StateChanged;
        public event Action<SlideshowGroup>? GroupChanged;
        public event PropertyChangedEventHandler? PropertyChanged;

        private int _elapsedSeconds = 0;
        private string? _queueImagePathBeforeTemp;

        private SlideshowService()
        {
            _activeGroup = new SlideshowGroup { Name = "Album 1" };
            LoadLibrary();
            if (Groups.Count == 0) Groups.Add(_activeGroup);

            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _timer.Tick += Timer_Tick;
        }

        private static string LibraryPath => SharedDataPaths.GetFile("slideshow_library.json");

        public bool SaveLibrary()
        {
            try
            {
                var data = new SlideshowLibraryData
                {
                    interval_seconds = IntervalSeconds,
                    is_shuffle = IsShuffle,
                    is_mix_mode = IsMixMode,
                    active_group = ActiveGroup.Name,
                    groups = Groups.Select(group => new SlideshowLibraryGroupData
                    {
                        name = group.Name,
                        included_in_mix = group.IsIncludedInMix,
                        images = group.Images.ToList(),
                        folders = group.SourceFolders.ToList()
                    }).ToList()
                };
                string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
                SharedDataPaths.WriteAllTextAtomic(LibraryPath, json);
                return true;
            }
            catch { return false; }
        }

        private void LoadLibrary()
        {
            try
            {
                if (!File.Exists(LibraryPath)) return;
                var data = JsonSerializer.Deserialize<SlideshowLibraryData>(File.ReadAllText(LibraryPath));
                if (data?.groups == null || data.groups.Count == 0) return;
                Groups.Clear();
                foreach (var saved in data.groups)
                {
                    var group = new SlideshowGroup
                    {
                        Name = string.IsNullOrWhiteSpace(saved.name) ? $"Album {Groups.Count + 1}" : saved.name,
                        IsIncludedInMix = saved.included_in_mix
                    };
                    foreach (string image in saved.images.Where(File.Exists).Distinct(StringComparer.OrdinalIgnoreCase)) group.Images.Add(image);
                    foreach (string folder in saved.folders.Where(Directory.Exists).Distinct(StringComparer.OrdinalIgnoreCase)) group.SourceFolders.Add(folder);
                    Groups.Add(group);
                }
                IntervalSeconds = Math.Clamp(data.interval_seconds, 1, 60);
                IsShuffle = data.is_shuffle;
                IsMixMode = data.is_mix_mode;
                _activeGroup = Groups.FirstOrDefault(g => string.Equals(g.Name, data.active_group, StringComparison.OrdinalIgnoreCase)) ?? Groups[0];
            }
            catch { Groups.Clear(); }
        }

        public SlideshowGroup CreateGroup(string? name = null)
        {
            string groupName = string.IsNullOrWhiteSpace(name) ? $"Album {Groups.Count + 1}" : name;
            var group = new SlideshowGroup { Name = groupName, IsIncludedInMix = true };
            Groups.Add(group);
            ActiveGroup = group;
            return group;
        }

        public void RemoveGroup(SlideshowGroup group)
        {
            if (Groups.Count <= 1 || !Groups.Contains(group)) return;
            Groups.Remove(group);
            if (ActiveGroup == group)
            {
                ActiveGroup = Groups[0];
            }
        }

        public void Start()
        {
            _queueImagePathBeforeTemp = null;
            RefreshLinkedFolders();
            int total = IsMixMode
                ? Groups.Where(g => g.IsIncludedInMix).Sum(g => g.Images.Count)
                : Images.Count;

            if (total == 0) return;
            IsEnabled = true;
            IsPaused = false;
            _elapsedSeconds = 0;
            _timer.Start();

            if (IsMixMode)
            {
                NextSlide();
            }
            else
            {
                if (CurrentIndex < 0 || CurrentIndex >= Images.Count)
                {
                    CurrentIndex = 0;
                }
                CurrentImagePath = Images[CurrentIndex];
                ImageChanged?.Invoke(CurrentImagePath);
                StateChanged?.Invoke(true);
            }
        }

        public void Stop()
        {
            _queueImagePathBeforeTemp = null;
            IsEnabled = false;
            IsPaused = false;
            _timer.Stop();
            _elapsedSeconds = 0;
            StateChanged?.Invoke(false);
        }

        public bool TogglePause()
        {
            if (!IsEnabled) return false;
            IsPaused = !IsPaused;
            if (IsPaused) _timer.Stop(); else _timer.Start();
            StateChanged?.Invoke(true);
            return IsPaused;
        }

        public void Toggle()
        {
            if (IsEnabled) Stop();
            else Start();
        }

        public bool ToggleShuffle()
        {
            IsShuffle = !IsShuffle;
            StateChanged?.Invoke(IsEnabled);
            return IsShuffle;
        }

        public bool ToggleMixMode()
        {
            IsMixMode = !IsMixMode;
            StateChanged?.Invoke(IsEnabled);
            return IsMixMode;
        }

        public void SetInterval(int seconds)
        {
            IntervalSeconds = Math.Clamp(seconds, 1, 60);
            _elapsedSeconds = 0;
            StateChanged?.Invoke(IsEnabled);
        }

        public void ChangeInterval(int delta)
        {
            SetInterval(IntervalSeconds + delta);
        }

        public void ShowImageTemporarily(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath)) return;
            if (IsEnabled && _queueImagePathBeforeTemp == null)
                _queueImagePathBeforeTemp = CurrentImagePath;
            _elapsedSeconds = 0;
            CurrentImagePath = imagePath;
            ImageChanged?.Invoke(CurrentImagePath);
        }

        public void NextSlide()
        {
            string? queueAnchor = _queueImagePathBeforeTemp ?? CurrentImagePath;
            _queueImagePathBeforeTemp = null;

            if (IsMixMode)
            {
                var mixPool = new List<(SlideshowGroup group, string path, int idx)>();
                foreach (var g in Groups.Where(g => g.IsIncludedInMix))
                {
                    for (int i = 0; i < g.Images.Count; i++)
                    {
                        mixPool.Add((g, g.Images[i], i));
                    }
                }

                if (mixPool.Count == 0) return;

                int nextIdx;
                if (IsShuffle && mixPool.Count > 1)
                {
                    do
                    {
                        nextIdx = _rand.Next(mixPool.Count);
                    } while (mixPool[nextIdx].path == queueAnchor && mixPool.Count > 1);
                }
                else
                {
                    int curPoolIdx = mixPool.FindIndex(m => m.path == queueAnchor);
                    nextIdx = (curPoolIdx + 1) % mixPool.Count;
                }

                var pick = mixPool[nextIdx];
                _activeGroup = pick.group;
                OnPropertyChanged(nameof(ActiveGroup));
                OnPropertyChanged(nameof(Images));
                CurrentIndex = pick.idx;
                CurrentImagePath = pick.path;
                _elapsedSeconds = 0;
                ImageChanged?.Invoke(CurrentImagePath);
                StateChanged?.Invoke(IsEnabled);
                GroupChanged?.Invoke(_activeGroup);
                return;
            }

            // Single Active Album
            if (Images.Count == 0) return;

            if (IsShuffle && Images.Count > 1)
            {
                int next;
                do
                {
                    next = _rand.Next(Images.Count);
                } while (next == CurrentIndex && Images.Count > 1);
                CurrentIndex = next;
            }
            else
            {
                CurrentIndex = (CurrentIndex + 1) % Images.Count;
            }

            _elapsedSeconds = 0;
            CurrentImagePath = Images[CurrentIndex];
            ImageChanged?.Invoke(CurrentImagePath);
            StateChanged?.Invoke(IsEnabled);
        }

        public void PreviousSlide()
        {
            string? queueAnchor = _queueImagePathBeforeTemp ?? CurrentImagePath;
            _queueImagePathBeforeTemp = null;

            if (IsMixMode)
            {
                var mixPool = new List<(SlideshowGroup group, string path, int idx)>();
                foreach (var g in Groups.Where(g => g.IsIncludedInMix))
                {
                    for (int i = 0; i < g.Images.Count; i++)
                    {
                        mixPool.Add((g, g.Images[i], i));
                    }
                }

                if (mixPool.Count == 0) return;

                int curPoolIdx = mixPool.FindIndex(m => m.path == queueAnchor);
                int prevIdx = curPoolIdx - 1;
                if (prevIdx < 0) prevIdx = mixPool.Count - 1;

                var pick = mixPool[prevIdx];
                _activeGroup = pick.group;
                OnPropertyChanged(nameof(ActiveGroup));
                OnPropertyChanged(nameof(Images));
                CurrentIndex = pick.idx;
                CurrentImagePath = pick.path;
                _elapsedSeconds = 0;
                ImageChanged?.Invoke(CurrentImagePath);
                StateChanged?.Invoke(IsEnabled);
                GroupChanged?.Invoke(_activeGroup);
                return;
            }

            if (Images.Count == 0) return;

            CurrentIndex--;
            if (CurrentIndex < 0)
            {
                CurrentIndex = Images.Count - 1;
            }

            _elapsedSeconds = 0;
            CurrentImagePath = Images[CurrentIndex];
            ImageChanged?.Invoke(CurrentImagePath);
            StateChanged?.Invoke(IsEnabled);
        }

        public void RestoreState(string? groupName, string? imagePath, int intervalSeconds,
            bool shuffle, bool mixMode, bool enabled)
        {
            var group = Groups.FirstOrDefault(g => string.Equals(g.Name, groupName, StringComparison.OrdinalIgnoreCase));
            if (group != null) ActiveGroup = group;
            IntervalSeconds = Math.Clamp(intervalSeconds <= 0 ? 5 : intervalSeconds, 1, 60);
            IsShuffle = shuffle;
            IsMixMode = mixMode;
            if (!string.IsNullOrWhiteSpace(imagePath))
            {
                var owner = Groups.FirstOrDefault(g => g.Images.Contains(imagePath));
                if (owner != null)
                {
                    ActiveGroup = owner;
                    CurrentIndex = owner.Images.IndexOf(imagePath);
                    CurrentImagePath = imagePath;
                    ImageChanged?.Invoke(imagePath);
                }
            }
            if (enabled) Start(); else Stop();
            StateChanged?.Invoke(IsEnabled);
        }

        public void AddImages(IEnumerable<string> paths)
        {
            var known = BuildKnownPathSet(ActiveGroup);
            int added = 0;
            foreach (var p in paths)
            {
                if (string.IsNullOrWhiteSpace(p) || !File.Exists(p) || !SupportedImageExts.Contains(Path.GetExtension(p)))
                    continue;
                string fullPath = NormalizePath(p);
                if (known.Add(fullPath))
                {
                    ActiveGroup.Images.Add(fullPath);
                    added++;
                }
            }
            if (added > 0) StateChanged?.Invoke(IsEnabled);
            else StateChanged?.Invoke(IsEnabled);
        }

        public int AddFolder(string folderPath)
        {
            if (!Directory.Exists(folderPath)) return 0;
            string normalized = NormalizeFolderPath(folderPath);
            if (!ActiveGroup.SourceFolders.Any(p => string.Equals(p, normalized, StringComparison.OrdinalIgnoreCase)))
                ActiveGroup.SourceFolders.Add(normalized);
            int added = RefreshFolderIntoGroup(ActiveGroup, normalized);
            if (added > 0) StateChanged?.Invoke(IsEnabled);
            return added;
        }

        public int RefreshLinkedFolders()
        {
            int added = 0;
            IEnumerable<SlideshowGroup> groups = IsMixMode
                ? Groups.Where(g => g.IsIncludedInMix)
                : new[] { ActiveGroup };
            foreach (var group in groups)
            {
                foreach (string folder in group.SourceFolders.ToList())
                    added += RefreshFolderIntoGroup(group, folder);
            }
            if (added > 0) StateChanged?.Invoke(IsEnabled);
            return added;
        }

        /// <summary>
        /// Scans linked folders and the parent folders of existing images for new image files,
        /// appending newly discovered files without duplicating existing entries.
        /// </summary>
        public int RefreshImagesFromSources(bool includeAllMixGroups = false)
        {
            int added = 0;
            IEnumerable<SlideshowGroup> groups = includeAllMixGroups && IsMixMode
                ? Groups.Where(g => g.IsIncludedInMix || g == ActiveGroup).Distinct()
                : new[] { ActiveGroup };

            foreach (var group in groups)
            {
                added += RefreshGroupImages(group);
            }

            if (added > 0) StateChanged?.Invoke(IsEnabled);
            return added;
        }

        public int RefreshGroupImages(SlideshowGroup group)
        {
            var known = BuildKnownPathSet(group);
            var imageParentFolders = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (string existing in group.Images.ToList())
            {
                if (string.IsNullOrWhiteSpace(existing)) continue;
                string? dir = Path.GetDirectoryName(NormalizePath(existing));
                if (!string.IsNullOrWhiteSpace(dir))
                {
                    imageParentFolders.Add(NormalizeFolderPath(dir));
                }
            }

            int added = 0;
            var scannedRecursiveFolders = new List<string>();

            foreach (string folder in group.SourceFolders.ToList())
            {
                if (string.IsNullOrWhiteSpace(folder)) continue;
                string normalizedFolder = NormalizeFolderPath(folder);
                if (!Directory.Exists(normalizedFolder)) continue;

                added += ScanFolderIntoGroup(group, normalizedFolder, SearchOption.AllDirectories, known);
                scannedRecursiveFolders.Add(normalizedFolder);
            }

            foreach (string dir in imageParentFolders)
            {
                if (!Directory.Exists(dir) || IsCoveredByRecursiveFolders(dir, scannedRecursiveFolders))
                    continue;

                added += ScanFolderIntoGroup(group, dir, SearchOption.TopDirectoryOnly, known);
            }

            return added;
        }

        private static int RefreshFolderIntoGroup(SlideshowGroup group, string folderPath)
        {
            var known = BuildKnownPathSet(group);
            return ScanFolderIntoGroup(group, folderPath, SearchOption.AllDirectories, known);
        }

        private static HashSet<string> BuildKnownPathSet(SlideshowGroup group)
        {
            var known = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string existing in group.Images)
            {
                if (string.IsNullOrWhiteSpace(existing)) continue;
                known.Add(existing);
                known.Add(NormalizePath(existing));
            }
            return known;
        }

        private static string NormalizePath(string path)
        {
            try { return Path.GetFullPath(path); }
            catch { return path; }
        }

        private static string NormalizeFolderPath(string folderPath)
        {
            string full = NormalizePath(folderPath);
            string? root = Path.GetPathRoot(full);
            if (!string.IsNullOrEmpty(root) && string.Equals(full, root, StringComparison.OrdinalIgnoreCase))
                return full;
            return full.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        }

        private static bool IsCoveredByRecursiveFolders(string dir, List<string> recursiveFolders)
        {
            foreach (string parent in recursiveFolders)
            {
                if (string.Equals(dir, parent, StringComparison.OrdinalIgnoreCase))
                    return true;

                string prefix = parent.EndsWith(Path.DirectorySeparatorChar)
                    ? parent
                    : parent + Path.DirectorySeparatorChar;
                if (dir.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        private static int ScanFolderIntoGroup(SlideshowGroup group, string folderPath, SearchOption searchOption, HashSet<string> known)
        {
            if (!Directory.Exists(folderPath)) return 0;
            int added = 0;
            try
            {
                var options = new EnumerationOptions
                {
                    RecurseSubdirectories = searchOption == SearchOption.AllDirectories,
                    IgnoreInaccessible = true
                };
                foreach (string file in Directory.EnumerateFiles(folderPath, "*.*", options).OrderBy(p => p, StringComparer.OrdinalIgnoreCase))
                {
                    if (!SupportedImageExts.Contains(Path.GetExtension(file))) continue;
                    string fullPath = NormalizePath(file);
                    if (known.Add(fullPath))
                    {
                        group.Images.Add(fullPath);
                        added++;
                    }
                }
            }
            catch (UnauthorizedAccessException) { }
            catch (IOException) { }
            return added;
        }

        public void RemoveImage(string path)
        {
            if (Images.Remove(path))
            {
                if (CurrentImagePath == path)
                {
                    if (Images.Count > 0) NextSlide();
                    else Stop();
                }
                StateChanged?.Invoke(IsEnabled);
            }
        }

        public void Clear()
        {
            Images.Clear();
            ActiveGroup.SourceFolders.Clear();
            CurrentIndex = -1;
            CurrentImagePath = null;
            Stop();
            StateChanged?.Invoke(IsEnabled);
        }

        public int ImportFromJson(string jsonPath)
        {
            if (ImportJson(jsonPath)) return Images.Count;
            return 0;
        }

        public bool ExportToJson(string jsonPath, string name = "Photo Slideshow")
        {
            return ExportJson(jsonPath, name);
        }

        public bool ImportJson(string jsonPath)
        {
            try
            {
                if (!File.Exists(jsonPath)) return false;
                string content = File.ReadAllText(jsonPath);
                var data = JsonSerializer.Deserialize<SlideshowJsonData>(content);
                if (data != null && data.images != null && data.images.Count > 0)
                {
                    Clear();
                    IntervalSeconds = Math.Clamp(data.interval_seconds, 1, 60);
                    IsShuffle = data.is_shuffle;
                    IsMixMode = data.is_mix_mode;
                    foreach (string folder in data.folders ?? new List<string>())
                    {
                        if (Directory.Exists(folder) && !ActiveGroup.SourceFolders.Any(p => string.Equals(p, folder, StringComparison.OrdinalIgnoreCase)))
                            ActiveGroup.SourceFolders.Add(folder);
                    }
                    AddImages(data.images);
                    return true;
                }
            }
            catch { }
            return false;
        }

        public bool ExportJson(string jsonPath, string name = "Photo Slideshow")
        {
            try
            {
                var data = new SlideshowJsonData
                {
                    name = name,
                    interval_seconds = IntervalSeconds,
                    is_shuffle = IsShuffle,
                    is_mix_mode = IsMixMode,
                    count = Images.Count,
                    images = Images.ToList(),
                    folders = ActiveGroup.SourceFolders.ToList()
                };
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(data, options);
                File.WriteAllText(jsonPath, json);
                return true;
            }
            catch { }
            return false;
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            int total = IsMixMode
                ? Groups.Where(g => g.IsIncludedInMix).Sum(g => g.Images.Count)
                : Images.Count;

            if (!IsEnabled || total == 0) return;

            _elapsedSeconds++;
            if (_elapsedSeconds >= IntervalSeconds)
            {
                NextSlide();
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string? propName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
    }
}
