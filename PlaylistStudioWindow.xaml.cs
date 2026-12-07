using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using Microsoft.Win32;
using TNMediaPlayer.Models;
using TNMediaPlayer.Services;

namespace TNMediaPlayer
{
    public partial class PlaylistStudioWindow : Window
    {
        private readonly MainWindow _mainWindow;
        private PlaylistGroup? _selectedGroup;
        private readonly DispatcherTimer _syncTimer;
        private List<MediaItem> _filteredTracks = new();
        private bool _isLoadingSmartQueueSettings;
        private bool _isRefreshingGroups;
        private string? _columnSortKey;
        private bool _columnSortAscending = true;
        private static bool _followNowPlayingPreference;
        private string? _lastAutoFollowPath;
        private double _groupsPaneWidth = 290;
        private readonly Dictionary<string, GridViewColumn> _allTrackColumns = new(StringComparer.Ordinal);
        private static string L(string thai, string english) => LocalizationService.Instance.IsThai ? thai : english;

        private IReadOnlyList<KeyValuePair<string, string>> SmartQueueRuleOptions => LocalizationService.Instance.IsThai
            ? new List<KeyValuePair<string, string>>
        {
            new("None", "— ไม่ใช้กฎ —"),
            new("PriorityHigh", "Priority สูงก่อน (9 → 0)"),
            new("BpmFast", "เพลงเร็วก่อน (BPM สูง)"),
            new("BpmSlow", "เพลงช้าก่อน (BPM ต่ำ)"),
            new("RatingHigh", "ดาวมากก่อน (5★ → 0★)"),
            new("DurationLong", "เพลงยาวก่อน"),
            new("DurationShort", "เพลงสั้นก่อน"),
            new("LeastPlayed", "เล่นน้อยครั้งก่อน"),
            new("MostPlayed", "เพลงที่เปิดบ่อยก่อน"),
            new("Newest", "ไฟล์ใหม่ก่อน"),
            new("NameAsc", "ชื่อเพลง A → Z")
        }
            : new List<KeyValuePair<string, string>>
        {
            new("None", "— Do not use —"),
            new("PriorityHigh", "Higher priority first (9 → 0)"),
            new("BpmFast", "Faster tracks first (higher BPM)"),
            new("BpmSlow", "Slower tracks first (lower BPM)"),
            new("RatingHigh", "Higher rating first (5★ → 0★)"),
            new("DurationLong", "Longer tracks first"),
            new("DurationShort", "Shorter tracks first"),
            new("LeastPlayed", "Least-played tracks first"),
            new("MostPlayed", "Most-played tracks first"),
            new("Newest", "Newest files first"),
            new("NameAsc", "Track name A → Z")
        };

        public PlaylistStudioWindow(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow ?? throw new ArgumentNullException(nameof(mainWindow));

            foreach (var column in TracksGridView.Columns.ToList())
            {
                if (column.Header is GridViewColumnHeader header && header.Tag is string key)
                    _allTrackColumns[key] = column;
            }
            PlaylistColumnSettingsService.Instance.Changed += ApplyTrackColumnSettings;

            // Sync timer updates "Now Playing" status and track counts smoothly
            _syncTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
            _syncTimer.Tick += SyncTimer_Tick;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ApplyTrackColumnSettings();
            ApplySmartQueueLanguage();
            RefreshGroupsList();

            // Select active group or first group
            if (_mainWindow.ActiveGroup != null && _mainWindow.PlaylistGroups.Contains(_mainWindow.ActiveGroup))
            {
                LstGroups.SelectedItem = _mainWindow.ActiveGroup;
            }
            else if (_mainWindow.PlaylistGroups.Count > 0)
            {
                LstGroups.SelectedIndex = 0;
            }

            // Sync Play Mode ComboBox
            if (_mainWindow.IsMixMode)
            {
                CmbPlayMode.SelectedIndex = 0; // Mix Mode
            }
            else if (_mainWindow.PlayGroupsSequentially)
            {
                CmbPlayMode.SelectedIndex = 1; // Sequential
            }
            else
            {
                CmbPlayMode.SelectedIndex = 2; // Loop Group
            }

            LoadSmartQueueSettings();
            UpdatePlaybackModeControls();
            ChkFollowNowPlaying.IsChecked = _followNowPlayingPreference;
            UpdateDockLockVisual(_mainWindow.IsStudioDockLocked);

            _syncTimer.Start();
            UpdateStudioStatus();
        }

        private void ApplyTrackColumnSettings()
        {
            if (!Dispatcher.CheckAccess()) { Dispatcher.Invoke(ApplyTrackColumnSettings); return; }
            TracksGridView.Columns.Clear();
            foreach (var option in PlaylistColumnSettingsService.Instance.Options.Where(x => x.IsVisible))
                if (_allTrackColumns.TryGetValue(option.Key, out var column)) TracksGridView.Columns.Add(column);
        }

        private void ApplySmartQueueLanguage()
        {
            bool th = LocalizationService.Instance.IsThai;
            ChkSmartQueue.Content = th ? "Smart Queue · เล่นตามกฎหลายชั้น" : "Smart Queue · Multi-level playback rules";
            TxtSmartPriorityHint.Text = th ? "ชั้น 1 สำคัญที่สุด" : "Level 1 has the highest priority";
            TxtSmartQueueDescription.Text = th
                ? "เลือกกฎ 1 ก่อน แล้วช่องถัดไปจึงเปิด · เลือกเพียง 1–4 กฎได้ · กฎที่เลือกแล้วจะไม่ซ้ำ (Smart Queue มีผลเหนือ Shuffle)"
                : "Choose rule 1 to unlock the next rule. Select 1–4 unique rules. Smart Queue takes precedence over Shuffle.";
            TxtSmartRule1Label.Text = th ? "1 · กฎหลัก" : "1 · Primary rule";
            TxtSmartRule2Label.Text = th ? "2 · กฎรอง" : "2 · Secondary rule";
            TxtSmartRule3Label.Text = th ? "3 · กฎรอง" : "3 · Secondary rule";
            TxtSmartRule4Label.Text = th ? "4 · กฎสุดท้าย" : "4 · Final rule";
            TxtSmartBpmLabel.Text = th ? "เกณฑ์ BPM:" : "BPM threshold:";
            TxtSmartBpmHint.Text = th ? "· ช้า ≤ ค่านี้ / เร็ว ≥ ค่านี้" : "· Slow ≤ value / Fast ≥ value";
            TxtSmartDurationLabel.Text = th ? "เกณฑ์ความยาว:" : "Duration threshold:";
            TxtSmartDurationHint.Text = th ? "นาที · ยาว ≥ ค่านี้ / สั้น ≤ ค่านี้" : "minutes · Long ≥ value / Short ≤ value";
        }

        private void LoadSmartQueueSettings()
        {
            _isLoadingSmartQueueSettings = true;
            try
            {
                var combos = new[] { CmbSmartRule1, CmbSmartRule2, CmbSmartRule3, CmbSmartRule4 };
                foreach (var combo in combos)
                {
                    combo.DisplayMemberPath = "Value";
                    combo.SelectedValuePath = "Key";
                }
                ApplySmartQueueRuleCascade(_mainWindow.SmartQueueRules.ToList());
                ChkSmartQueue.IsChecked = _mainWindow.IsSmartQueueEnabled;
                TxtSmartBpm.Text = _mainWindow.SmartQueueBpmThreshold.ToString();
                TxtSmartDuration.Text = _mainWindow.SmartQueueDurationMinutes.ToString("0.#");
            }
            finally
            {
                _isLoadingSmartQueueSettings = false;
            }
        }

        private List<string> ApplySmartQueueRuleCascade(IReadOnlyList<string>? requestedRules = null)
        {
            var combos = new[] { CmbSmartRule1, CmbSmartRule2, CmbSmartRule3, CmbSmartRule4 };
            var selected = Enumerable.Range(0, combos.Length)
                .Select(i => requestedRules != null && i < requestedRules.Count
                    ? requestedRules[i]
                    : combos[i].SelectedValue?.ToString() ?? "None")
                .ToList();

            bool previousLoadingState = _isLoadingSmartQueueSettings;
            _isLoadingSmartQueueSettings = true;
            try
            {
                for (int i = 0; i < combos.Length; i++)
                {
                    bool isUnlocked = i == 0 || selected[i - 1] != "None";
                    combos[i].IsEnabled = isUnlocked;
                    if (!isUnlocked || string.IsNullOrWhiteSpace(selected[i]) ||
                        (selected[i] != "None" && selected.Take(i).Contains(selected[i], StringComparer.Ordinal)))
                    {
                        selected[i] = "None";
                    }

                    var usedEarlier = selected.Take(i).Where(rule => rule != "None").ToHashSet(StringComparer.Ordinal);
                    combos[i].ItemsSource = SmartQueueRuleOptions
                        .Where(option => option.Key == "None" || !usedEarlier.Contains(option.Key))
                        .ToList();
                    combos[i].SelectedValue = selected[i];
                    if (combos[i].SelectedIndex < 0)
                    {
                        selected[i] = "None";
                        combos[i].SelectedValue = "None";
                    }
                }
            }
            finally
            {
                _isLoadingSmartQueueSettings = previousLoadingState;
            }
            return selected;
        }

        private void SmartQueueSetting_Changed(object sender, RoutedEventArgs e)
        {
            if (_isLoadingSmartQueueSettings || !IsLoaded) return;
            var combos = new[] { CmbSmartRule1, CmbSmartRule2, CmbSmartRule3, CmbSmartRule4 };
            var requestedRules = combos.Select(combo => combo.SelectedValue?.ToString() ?? "None").ToList();
            var rules = ApplySmartQueueRuleCascade(requestedRules);
            if (!int.TryParse(TxtSmartBpm.Text, out int bpm)) bpm = _mainWindow.SmartQueueBpmThreshold;
            if (!double.TryParse(TxtSmartDuration.Text, out double minutes)) minutes = _mainWindow.SmartQueueDurationMinutes;
            bpm = Math.Clamp(bpm, 40, 240);
            minutes = Math.Clamp(minutes, 0.5, 60.0);
            TxtSmartBpm.Text = bpm.ToString();
            TxtSmartDuration.Text = minutes.ToString("0.#");
            _mainWindow.ConfigureSmartQueue(ChkSmartQueue.IsChecked == true, rules, bpm, minutes);
            int activeRuleCount = rules.Count(rule => rule != "None");
            TxtStudioStatus.Text = ChkSmartQueue.IsChecked == true
                ? (LocalizationService.Instance.IsThai
                    ? $"Smart Queue เปิดอยู่ · ใช้ {activeRuleCount} กฎตามลำดับ"
                    : $"Smart Queue is enabled · {activeRuleCount} rule(s) applied in order")
                : (LocalizationService.Instance.IsThai
                    ? "Smart Queue ปิดอยู่ · ใช้ Shuffle/ลำดับ Playlist ตามปกติ"
                    : "Smart Queue is disabled · using the normal Shuffle/playlist order");
            UpdatePlaybackModeControls();
        }

        private void BtnStudioShuffle_Click(object sender, RoutedEventArgs e)
        {
            _mainWindow.ToggleShuffleMode();
            UpdatePlaybackModeControls();
        }

        private void BtnStudioRepeat_Click(object sender, RoutedEventArgs e)
        {
            _mainWindow.CycleRepeatMode();
            UpdatePlaybackModeControls();
        }

        private void UpdatePlaybackModeControls()
        {
            if (TxtStudioShuffle == null || TxtStudioRepeat == null) return;
            TxtStudioShuffle.Text = _mainWindow.IsShuffleEnabled
                ? (LocalizationService.Instance.IsThai ? "สุ่มเพลง: เปิด" : "Shuffle: ON")
                : (LocalizationService.Instance.IsThai ? "สุ่มเพลง: ปิด" : "Shuffle: OFF");
            TxtStudioRepeat.Text = _mainWindow.RepeatMode switch
            {
                1 => LocalizationService.Instance.IsThai ? "วนซ้ำ: ทั้งหมด" : "Repeat: All",
                2 => LocalizationService.Instance.IsThai ? "วนซ้ำ: เพลงเดียว" : "Repeat: One",
                _ => LocalizationService.Instance.IsThai ? "วนซ้ำ: ปิด" : "Repeat: Off"
            };
            BtnStudioShuffle.IsEnabled = !_mainWindow.IsSmartQueueEnabled;
            BtnStudioShuffle.Opacity = BtnStudioShuffle.IsEnabled ? 1.0 : 0.5;
        }

        private void SyncTimer_Tick(object? sender, EventArgs e)
        {
            UpdatePlaybackModeControls();
            // Update Now Playing indicator on status bar
            if (_mainWindow.CurrentMedia != null)
            {
                _mainWindow.CurrentMedia.NowPlayingVisualPhase++;
                TxtStudioNowPlaying.Text = L($"เครื่องเล่นหลัก: 🎵 {_mainWindow.CurrentMedia.Title}", $"Main player: 🎵 {_mainWindow.CurrentMedia.Title}");
                if (ChkFollowNowPlaying.IsChecked == true &&
                    !string.Equals(_lastAutoFollowPath, _mainWindow.CurrentMedia.FilePath, StringComparison.OrdinalIgnoreCase))
                {
                    _lastAutoFollowPath = _mainWindow.CurrentMedia.FilePath;
                    LocateNowPlaying();
                }
            }
            else
            {
                TxtStudioNowPlaying.Text = L("เครื่องเล่นหลัก: หยุดเล่น", "Main player: Idle");
            }
        }

        private void BtnLocateNowPlaying_Click(object sender, RoutedEventArgs e)
            => LocateNowPlaying();

        private void FollowNowPlaying_Changed(object sender, RoutedEventArgs e)
        {
            if (!IsLoaded) return;
            _followNowPlayingPreference = ChkFollowNowPlaying.IsChecked == true;
            _lastAutoFollowPath = null;
            if (_followNowPlayingPreference) LocateNowPlaying();
        }

        private void LocateNowPlaying()
        {
            var current = _mainWindow.CurrentMedia;
            if (current == null)
            {
                TxtStudioStatus.Text = LocalizationService.Instance["StudioNowPlayingNotFound"];
                return;
            }

            var group = _mainWindow.PlaylistGroups.FirstOrDefault(g => g.Items.Any(item =>
                ReferenceEquals(item, current) || string.Equals(item.FilePath, current.FilePath, StringComparison.OrdinalIgnoreCase)));
            if (group == null)
            {
                TxtStudioStatus.Text = LocalizationService.Instance["StudioNowPlayingNotFound"];
                return;
            }

            // A search filter may hide the current track, so clear it before locating.
            if (!string.IsNullOrEmpty(TxtSearch.Text)) TxtSearch.Text = string.Empty;
            LstGroups.SelectedItem = group;
            LstGroups.ScrollIntoView(group);

            Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() =>
            {
                var visibleItem = _filteredTracks.FirstOrDefault(item =>
                    ReferenceEquals(item, current) || string.Equals(item.FilePath, current.FilePath, StringComparison.OrdinalIgnoreCase));
                if (visibleItem == null)
                {
                    TxtStudioStatus.Text = LocalizationService.Instance["StudioNowPlayingNotFound"];
                    return;
                }

                LvTracks.SelectedItem = visibleItem;
                LvTracks.ScrollIntoView(visibleItem);
                LvTracks.UpdateLayout();
                if (LvTracks.ItemContainerGenerator.ContainerFromItem(visibleItem) is ListViewItem row)
                    row.Focus();
                TxtStudioStatus.Text = $"◎ {LocalizationService.Instance["StudioLocateNowPlaying"]}: {current.Title}";
            }));
        }

        // ================= GROUPS MANAGEMENT =================

        private void RefreshGroupsList()
        {
            var selectedGroup = _selectedGroup ?? LstGroups.SelectedItem as PlaylistGroup;
            _isRefreshingGroups = true;
            try
            {
                LstGroups.ItemsSource = null;
                LstGroups.ItemsSource = _mainWindow.PlaylistGroups;
                if (selectedGroup != null && _mainWindow.PlaylistGroups.Contains(selectedGroup))
                {
                    LstGroups.SelectedItem = selectedGroup;
                }
            }
            finally
            {
                _isRefreshingGroups = false;
            }
            TxtGroupsCountBadge.Text = L($"{_mainWindow.PlaylistGroups.Count} กลุ่ม", $"{_mainWindow.PlaylistGroups.Count} groups");
            RefreshTargetGroupsCombo();
            UpdateStudioStatus();
        }

        private void RefreshTargetGroupsCombo()
        {
            if (CmbTargetGroup == null) return;
            var current = LstGroups.SelectedItem as PlaylistGroup;
            var targets = _mainWindow.PlaylistGroups.Where(g => g != current).Select(g => g.Name).ToList();
            CmbTargetGroup.ItemsSource = null;
            CmbTargetGroup.ItemsSource = targets;
            if (targets.Count > 0) CmbTargetGroup.SelectedIndex = 0;
        }

        private void LstGroups_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isRefreshingGroups && LstGroups.SelectedItem == null) return;

            _selectedGroup = LstGroups.SelectedItem as PlaylistGroup;
            if (_selectedGroup == null && _mainWindow.PlaylistGroups.Count > 0)
            {
                _selectedGroup = _mainWindow.PlaylistGroups[0];
                LstGroups.SelectedItem = _selectedGroup;
            }

            if (_selectedGroup != null)
            {
                // Synchronize active group with MainWindow
                _mainWindow.ActiveGroup = _selectedGroup;
                TxtActiveGroupTitle.Text = $"📂 {_selectedGroup.Name}";
                UpdateActiveGroupStats();
                ApplyTrackFilterAndSort();
                RefreshTargetGroupsCombo();
            }
        }

        private void UpdateActiveGroupStats()
        {
            if (_selectedGroup == null) return;
            _selectedGroup.NotifyStatsChanged();
            TxtActiveGroupStats.Text = L(
                $"{_selectedGroup.TotalCount} เพลง • {_selectedGroup.FormattedDuration} • เฉลี่ย {_selectedGroup.AverageBpm} BPM",
                $"{_selectedGroup.TotalCount} tracks • {_selectedGroup.FormattedDuration} • Average {_selectedGroup.AverageBpm} BPM");
        }

        private void BtnNewGroup_Click(object sender, RoutedEventArgs e)
        {
            int nextNum = _mainWindow.PlaylistGroups.Count + 1;
            string defaultName = $"Playlist {nextNum}";
            _mainWindow.PromptForInput(
                LocalizationService.Instance.IsThai ? "สร้างกลุ่มเพลงใหม่" : "Create New Playlist Group",
                defaultName,
                newName =>
                {
                    if (!string.IsNullOrWhiteSpace(newName))
                    {
                        var newGrp = new PlaylistGroup { Name = newName.Trim(), IsIncludedInMix = true };
                        _mainWindow.PlaylistGroups.Add(newGrp);
                        RefreshGroupsList();
                        LstGroups.SelectedItem = newGrp;
                        _mainWindow.AutoSavePlaylists();
                        _mainWindow.ShowOsd("📁", L($"สร้างกลุ่ม: {newGrp.Name}", $"Created group: {newGrp.Name}"));
                    }
                });
        }

        private void BtnRenameGroup_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedGroup == null) return;
            var curGroup = _selectedGroup;
            _mainWindow.PromptForInput(
                LocalizationService.Instance.IsThai ? $"แก้ไขชื่อ Playlist '{curGroup.Name}'" : $"Edit Playlist Name '{curGroup.Name}'",
                curGroup.Name,
                newName =>
                {
                    if (!string.IsNullOrWhiteSpace(newName))
                    {
                        curGroup.Name = newName.Trim();
                        TxtActiveGroupTitle.Text = $"📂 {curGroup.Name}";
                        _mainWindow.AutoSavePlaylists();
                        RefreshGroupsList();
                        LstGroups.SelectedItem = curGroup;
                        _mainWindow.ShowOsd("✏️", L($"เปลี่ยนชื่อเป็น: {curGroup.Name}", $"Renamed to: {curGroup.Name}"));
                    }
                });
        }

        private void BtnMoveGroupUp_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedGroup == null) return;
            int idx = _mainWindow.PlaylistGroups.IndexOf(_selectedGroup);
            if (idx > 0)
            {
                _mainWindow.PlaylistGroups.Move(idx, idx - 1);
                LstGroups.SelectedItem = _selectedGroup;
                _mainWindow.AutoSavePlaylists();
            }
        }

        private void BtnMoveGroupDown_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedGroup == null) return;
            int idx = _mainWindow.PlaylistGroups.IndexOf(_selectedGroup);
            if (idx >= 0 && idx < _mainWindow.PlaylistGroups.Count - 1)
            {
                _mainWindow.PlaylistGroups.Move(idx, idx + 1);
                LstGroups.SelectedItem = _selectedGroup;
                _mainWindow.AutoSavePlaylists();
            }
        }

        private void BtnDeleteGroup_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedGroup == null) return;
            if (_mainWindow.PlaylistGroups.Count <= 1)
            {
                _mainWindow.ShowOsd("⚠️", LocalizationService.Instance.IsThai ? "ไม่สามารถลบกลุ่มสุดท้ายได้!" : "Cannot delete the only remaining group!");
                return;
            }

            var toRemove = _selectedGroup;
            int idx = _mainWindow.PlaylistGroups.IndexOf(toRemove);
            _mainWindow.PlaylistGroups.Remove(toRemove);
            _mainWindow.AutoSavePlaylists();

            int nextIdx = Math.Clamp(idx, 0, _mainWindow.PlaylistGroups.Count - 1);
            RefreshGroupsList();
            LstGroups.SelectedIndex = nextIdx;
            _mainWindow.ShowOsd("🗑️", L($"ลบกลุ่ม: {toRemove.Name}", $"Deleted group: {toRemove.Name}"));
        }

        private void MenuPlayGroup_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedGroup != null && _selectedGroup.Items.Count > 0)
            {
                _mainWindow.ActiveGroup = _selectedGroup;
                _mainWindow.PlayMediaItem(_selectedGroup.Items[0]);
                _mainWindow.ShowOsd("▶️", L($"เล่นกลุ่ม: {_selectedGroup.Name}", $"Playing group: {_selectedGroup.Name}"));
            }
        }

        private void GroupMix_Changed(object sender, RoutedEventArgs e)
        {
            if (!IsLoaded) return;
            _mainWindow.AutoSavePlaylists();
        }

        // ================= TRACKS FILTER & SORTING =================

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!IsLoaded || TxtSearchWatermark == null || BtnClearSearch == null) return;
            string query = TxtSearch.Text.Trim();
            TxtSearchWatermark.Visibility = string.IsNullOrEmpty(query) ? Visibility.Visible : Visibility.Collapsed;
            BtnClearSearch.Visibility = string.IsNullOrEmpty(query) ? Visibility.Collapsed : Visibility.Visible;
            ApplyTrackFilterAndSort();
        }

        private void BtnClearSearch_Click(object sender, RoutedEventArgs e)
        {
            TxtSearch.Text = "";
        }

        private void CmbStudioSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;
            _columnSortKey = null;
            ApplyTrackFilterAndSort();
            UpdateColumnSortIndicators();
        }

        private void GridViewColumnHeader_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not GridViewColumnHeader header || header.Tag is not string key) return;
            if (string.Equals(_columnSortKey, key, StringComparison.Ordinal))
                _columnSortAscending = !_columnSortAscending;
            else
            {
                _columnSortKey = key;
                _columnSortAscending = key is "Index" or "Title" or "Artist" or "Album" or "Extension" or "Path";
            }
            ApplyTrackFilterAndSort();
            UpdateColumnSortIndicators();
            if (header.Content is string headerText)
            {
                string cleanTitle = headerText.TrimEnd(' ', '▲', '▼');
                TxtStudioStatus.Text = L(
                    $"จัดเรียงตาม: {cleanTitle} {(_columnSortAscending ? "▲" : "▼")}",
                    $"Sorted by: {cleanTitle} {(_columnSortAscending ? "▲" : "▼")}");
            }
        }

        private void UpdateColumnSortIndicators()
        {
            if (LvTracks?.View is not GridView view) return;
            foreach (var column in view.Columns)
            {
                if (column.Header is not GridViewColumnHeader header || header.Tag is not string key || header.Content is not string text) continue;
                string baseText = text.TrimEnd(' ', '▲', '▼');
                header.Content = key == _columnSortKey ? $"{baseText} {(_columnSortAscending ? "▲" : "▼")}" : baseText;
            }
        }

        private void ApplyTrackFilterAndSort()
        {
            if (_selectedGroup == null || LvTracks == null) return;

            string query = TxtSearch?.Text?.Trim().ToLowerInvariant() ?? "";
            var items = _selectedGroup.Items.AsEnumerable();

            if (!string.IsNullOrEmpty(query))
            {
                items = items.Where(i =>
                    (i.Title?.ToLowerInvariant().Contains(query) == true) ||
                    (i.Artist?.ToLowerInvariant().Contains(query) == true) ||
                    (i.Album?.ToLowerInvariant().Contains(query) == true) ||
                    (i.FileName?.ToLowerInvariant().Contains(query) == true) ||
                    (i.FormattedBpm?.ToLowerInvariant().Contains(query) == true) ||
                    (i.Extension?.ToLowerInvariant().Contains(query) == true));
            }

            // Column-header sorting takes precedence over the preset dropdown.
            if (_columnSortKey != null)
            {
                Dictionary<MediaItem, int>? indexMap = _columnSortKey == "Index"
                    ? _selectedGroup.Items.Select((item, idx) => (item, idx)).ToDictionary(x => x.item, x => x.idx)
                    : null;

                items = (_columnSortKey, _columnSortAscending) switch
                {
                    ("Index", true) => items.OrderBy(i => indexMap!.GetValueOrDefault(i, int.MaxValue)),
                    ("Index", false) => items.OrderByDescending(i => indexMap!.GetValueOrDefault(i, -1)),
                    ("Status", true) => items.OrderByDescending(i => i.IsNowPlaying).ThenBy(i => i.IsSkipped),
                    ("Status", false) => items.OrderByDescending(i => i.IsSkipped).ThenBy(i => i.IsNowPlaying),
                    ("Title", true) => items.OrderBy(i => i.Title, StringComparer.CurrentCultureIgnoreCase),
                    ("Title", false) => items.OrderByDescending(i => i.Title, StringComparer.CurrentCultureIgnoreCase),
                    ("Artist", true) => items.OrderBy(i => i.Artist, StringComparer.CurrentCultureIgnoreCase),
                    ("Artist", false) => items.OrderByDescending(i => i.Artist, StringComparer.CurrentCultureIgnoreCase),
                    ("Album", true) => items.OrderBy(i => i.Album, StringComparer.CurrentCultureIgnoreCase),
                    ("Album", false) => items.OrderByDescending(i => i.Album, StringComparer.CurrentCultureIgnoreCase),
                    ("Priority", true) => items.OrderBy(i => i.Priority),
                    ("Priority", false) => items.OrderByDescending(i => i.Priority),
                    ("Bpm", true) => items.OrderBy(i => i.Bpm <= 0 ? int.MaxValue : i.Bpm),
                    ("Bpm", false) => items.OrderByDescending(i => i.Bpm > 0).ThenByDescending(i => i.Bpm),
                    ("Duration", true) => items.OrderBy(i => i.Duration),
                    ("Duration", false) => items.OrderByDescending(i => i.Duration),
                    ("Rating", true) => items.OrderBy(i => i.Rating),
                    ("Rating", false) => items.OrderByDescending(i => i.Rating),
                    ("PlayCount", true) => items.OrderBy(i => i.PlayCount),
                    ("PlayCount", false) => items.OrderByDescending(i => i.PlayCount),
                    ("Extension", true) => items.OrderBy(i => i.Extension, StringComparer.OrdinalIgnoreCase),
                    ("Extension", false) => items.OrderByDescending(i => i.Extension, StringComparer.OrdinalIgnoreCase),
                    ("Size", true) => items.OrderBy(i => i.FileSizeBytes),
                    ("Size", false) => items.OrderByDescending(i => i.FileSizeBytes),
                    ("Path", true) => items.OrderBy(i => i.FilePath, StringComparer.CurrentCultureIgnoreCase),
                    ("Path", false) => items.OrderByDescending(i => i.FilePath, StringComparer.CurrentCultureIgnoreCase),
                    _ => items
                };
            }
            else
            {
                string sortTag = (CmbStudioSort?.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "NameAsc";
                items = sortTag switch
                {
                    "NameDesc" => items.OrderByDescending(i => i.Title),
                    "BpmDesc" => items.OrderByDescending(i => i.Bpm),
                    "BpmAsc" => items.OrderBy(i => i.Bpm <= 0 ? 9999 : i.Bpm),
                    "DurationDesc" => items.OrderByDescending(i => i.Duration),
                    "RatingDesc" => items.OrderByDescending(i => i.Rating),
                    "PlaysDesc" => items.OrderByDescending(i => i.PlayCount),
                    _ => items.OrderBy(i => i.Title)
                };
            }

            _filteredTracks = items.ToList();

            // Set index tags for track numbering
            for (int i = 0; i < _filteredTracks.Count; i++)
            {
                _filteredTracks[i].Tag = (i + 1).ToString();
            }

            LvTracks.ItemsSource = null;
            LvTracks.ItemsSource = _filteredTracks;
            UpdateActiveGroupStats();
            UpdateStudioStatus();
        }

        // ================= TRACK ACTIONS & MULTI-SELECT =================

        private void LvTracks_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (LvTracks.SelectedItem is MediaItem item)
            {
                if (_selectedGroup != null) _mainWindow.ActiveGroup = _selectedGroup;
                _mainWindow.PlayMediaItem(item);
                _mainWindow.ShowOsd("▶️", item.Title);
            }
        }

        private void LvTracks_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int count = LvTracks.SelectedItems.Count;
            if (count > 0)
            {
                TxtStudioStatus.Text = L($"เลือกอยู่ {count} เพลง ในกลุ่ม '{_selectedGroup?.Name}'", $"{count} track(s) selected in '{_selectedGroup?.Name}'");
            }
            else
            {
                UpdateStudioStatus();
            }
        }

        private void BtnPlaySelected_Click(object sender, RoutedEventArgs e)
        {
            if (LvTracks.SelectedItem is MediaItem item)
            {
                if (_selectedGroup != null) _mainWindow.ActiveGroup = _selectedGroup;
                _mainWindow.PlayMediaItem(item);
                _mainWindow.ShowOsd("▶️", item.Title);
                return;
            }

            // Opening F4 does not select a track automatically. Treat Play with no
            // row selected as "start this group/queue" instead of doing nothing.
            if (_selectedGroup == null || _selectedGroup.Items.Count == 0)
            {
                TxtStudioStatus.Text = L("กลุ่มนี้ยังไม่มีเพลง", "This group has no tracks");
                return;
            }

            _mainWindow.ActiveGroup = _selectedGroup;
            _mainWindow.PlayNextQueuedTrack();
            if (_mainWindow.CurrentMedia != null)
            {
                _mainWindow.ShowOsd("▶️", _mainWindow.CurrentMedia.Title);
                TxtStudioStatus.Text = _mainWindow.IsSmartQueueEnabled
                    ? L($"Smart Queue กำลังเล่น {_mainWindow.CurrentMedia.Rating}★ · {_mainWindow.CurrentMedia.Title}",
                        $"Smart Queue playing {_mainWindow.CurrentMedia.Rating}★ · {_mainWindow.CurrentMedia.Title}")
                    : L($"กำลังเล่น: {_mainWindow.CurrentMedia.Title}", $"Playing: {_mainWindow.CurrentMedia.Title}");
            }
        }

        private void BtnStartNewQueue_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedGroup == null || _selectedGroup.Items.Count == 0)
            {
                TxtStudioStatus.Text = L("กลุ่มนี้ยังไม่มีเพลง", "This group has no tracks");
                return;
            }
            _mainWindow.StartNewQueue(_selectedGroup);
            TxtStudioStatus.Text = LocalizationService.Instance["StudioNewQueueStarted"];
        }

        private void MenuEditMetadata_Click(object sender, RoutedEventArgs e)
        {
            if (LvTracks.SelectedItem is not MediaItem item) return;
            if (!Path.GetExtension(item.FilePath).Equals(".mp3", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(this, LocalizationService.Instance["MetadataMp3Only"], LocalizationService.Instance["MetadataEditorTitle"], MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var editor = new MetadataEditorWindow(_mainWindow, item) { Owner = this };
            if (editor.ShowDialog() == true)
            {
                _mainWindow.AutoSavePlaylists();
                ApplyTrackFilterAndSort();
                TxtStudioStatus.Text = LocalizationService.Instance["MetadataSaved"];
            }
        }

        private void BtnDeleteSelected_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedGroup == null) return;
            var selected = LvTracks.SelectedItems.OfType<MediaItem>().ToList();
            if (selected.Count == 0 && LvTracks.SelectedItem is MediaItem single)
            {
                selected.Add(single);
            }

            if (selected.Count > 0)
            {
                foreach (var item in selected)
                {
                    _selectedGroup.Items.Remove(item);
                }
                _mainWindow.AutoSavePlaylists();
                _mainWindow.UpdatePlaylistGroupCounts();
                ApplyTrackFilterAndSort();
                _mainWindow.ShowOsd("🗑️", L($"ลบ {selected.Count} เพลงจากกลุ่มแล้ว", $"Removed {selected.Count} track(s) from the group"));
            }
        }

        private void BtnSelectAll_Click(object sender, RoutedEventArgs e)
        {
            LvTracks.SelectAll();
        }

        private void BtnMoveToGroup_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedGroup == null) return;
            string? targetName = CmbTargetGroup.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(targetName)) return;

            var targetGroup = _mainWindow.PlaylistGroups.FirstOrDefault(g => g.Name == targetName);
            if (targetGroup == null || targetGroup == _selectedGroup) return;

            var selected = LvTracks.SelectedItems.OfType<MediaItem>().ToList();
            if (selected.Count == 0 && LvTracks.SelectedItem is MediaItem single)
            {
                selected.Add(single);
            }

            if (selected.Count > 0)
            {
                foreach (var item in selected)
                {
                    _selectedGroup.Items.Remove(item);
                    targetGroup.Items.Add(item);
                }
                _mainWindow.AutoSavePlaylists();
                _mainWindow.UpdatePlaylistGroupCounts();
                ApplyTrackFilterAndSort();
                RefreshGroupsList();
                _mainWindow.ShowOsd("📁", L($"ย้าย {selected.Count} เพลง ไปยัง '{targetGroup.Name}'", $"Moved {selected.Count} track(s) to '{targetGroup.Name}'"));
            }
        }

        private void MenuContextMoveSelected_Click(object sender, RoutedEventArgs e)
        {
            BtnMoveToGroup_Click(sender, e);
        }

        private void MenuSetRating_Click(object sender, RoutedEventArgs e)
        {
            if (sender is MenuItem mi && int.TryParse(mi.Tag?.ToString(), out int stars))
            {
                var selected = LvTracks.SelectedItems.OfType<MediaItem>().ToList();
                if (selected.Count == 0 && LvTracks.SelectedItem is MediaItem single)
                {
                    selected.Add(single);
                }
                foreach (var itm in selected)
                {
                    itm.Rating = stars;
                }
                _mainWindow.AutoSavePlaylists();
                _mainWindow.ShowOsd("⭐", L($"ให้คะแนน {stars} ดาว ({selected.Count} เพลง)", $"Rated {stars} star(s) ({selected.Count} track(s))"));
            }
        }

        private void MenuSetPriority_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not MenuItem menu || !int.TryParse(menu.Tag?.ToString(), out int priority)) return;
            var selected = LvTracks.SelectedItems.OfType<MediaItem>().ToList();
            if (selected.Count == 0 && LvTracks.SelectedItem is MediaItem single) selected.Add(single);
            foreach (var item in selected) item.Priority = priority;
            _mainWindow.AutoSavePlaylists();
            _mainWindow.ShowOsd("◆", LocalizationService.Instance.IsThai
                ? $"Priority {priority} · {selected.Count} เพลง"
                : $"Priority {priority} · {selected.Count} track(s)");
            TxtStudioStatus.Text = LocalizationService.Instance.IsThai
                ? $"ตั้ง Priority {priority} ให้ {selected.Count} เพลงแล้ว (9 สูงสุด)"
                : $"Priority {priority} assigned to {selected.Count} track(s) (9 is highest)";
        }

        private void MenuResetPlays_Click(object sender, RoutedEventArgs e)
        {
            var selected = LvTracks.SelectedItems.OfType<MediaItem>().ToList();
            if (selected.Count == 0 && LvTracks.SelectedItem is MediaItem single)
            {
                selected.Add(single);
            }
            foreach (var itm in selected)
            {
                itm.PlayCount = 0;
            }
            _mainWindow.AutoSavePlaylists();
            _mainWindow.ShowOsd("🔄", L($"รีเซ็ตจำนวนรอบเล่นเป็น 0 ({selected.Count} เพลง)", $"Reset play count to 0 ({selected.Count} track(s))"));
        }

        private void MenuOpenExplorer_Click(object sender, RoutedEventArgs e)
        {
            if (LvTracks.SelectedItem is MediaItem item && File.Exists(item.FilePath))
            {
                try
                {
                    Process.Start("explorer.exe", $"/select,\"{item.FilePath}\"");
                }
                catch { }
            }
        }

        // ================= IMPORT, EXPORT & FILE ADDING =================

        private void BtnAddFiles_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Title = L("เลือกไฟล์เพลงหรือวิดีโอ", "Select Media Files"),
                Filter = "All Supported Media|*.mp3;*.wav;*.flac;*.m4a;*.aac;*.ogg;*.wma;*.mp4;*.mkv;*.avi;*.mov;*.wmv;*.webm|Audio Files|*.mp3;*.wav;*.flac;*.m4a;*.aac;*.ogg;*.wma|Video Files|*.mp4;*.mkv;*.avi;*.mov;*.wmv;*.webm|All Files|*.*",
                Multiselect = true
            };

            if (dlg.ShowDialog() == true && dlg.FileNames.Length > 0)
            {
                AddFilesToSelectedGroup(dlg.FileNames);
            }
        }

        private void BtnAddFolder_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFolderDialog
            {
                Title = L("เลือกโฟลเดอร์เพลง", "Select Folder to Add All Media")
            };

            if (dlg.ShowDialog() == true && !string.IsNullOrWhiteSpace(dlg.FolderName))
            {
                try
                {
                    var files = Directory.GetFiles(dlg.FolderName, "*.*", SearchOption.AllDirectories)
                        .Where(f => MainWindow.IsSupportedFormat(Path.GetExtension(f).ToLowerInvariant()));
                    AddFilesToSelectedGroup(files);
                }
                catch (Exception ex)
                {
                    _mainWindow.ShowOsd("⚠️", "Error reading folder: " + ex.Message);
                }
            }
        }

        private void AddFilesToSelectedGroup(IEnumerable<string> filePaths)
        {
            if (_selectedGroup == null) return;
            var curActive = _mainWindow.ActiveGroup;
            _mainWindow.ActiveGroup = _selectedGroup;
            _mainWindow.AddFilesToPlaylist(filePaths, autoPlay: false);
            _mainWindow.ActiveGroup = curActive;

            ApplyTrackFilterAndSort();
            RefreshGroupsList();
            _mainWindow.ShowOsd("➕", L($"เพิ่มเพลงเข้ากลุ่ม '{_selectedGroup.Name}' เรียบร้อย", $"Added tracks to '{_selectedGroup.Name}'"));
        }

        private void BtnImport_Click(object sender, RoutedEventArgs e)
        {
            _mainWindow.BtnImportPlaylist_Click(sender, e);
            RefreshGroupsList();
            ApplyTrackFilterAndSort();
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            _mainWindow.BtnExportPlaylist_Click(sender, e);
        }

        private void BtnSavePlaylist_Click(object sender, RoutedEventArgs e)
        {
            _mainWindow.AutoSavePlaylists();
            _mainWindow.ShowOsd("💾", L("บันทึก Playlist ล่าสุดแล้ว", "Playlists saved"));
            TxtStudioStatus.Text = L("บันทึก Playlist และรายการเพลง/หนังล่าสุดเรียบร้อยแล้ว",
                "Saved the latest playlists and media items.");
        }

        // ================= DRAG & DROP =================

        private void LstGroups_DragOver(object sender, DragEventArgs e)
        {
            if (GetDroppedPlaylistFiles(e).Count > 0)
            {
                e.Effects = DragDropEffects.Copy;
                e.Handled = true;
            }
        }

        private void LstGroups_Drop(object sender, DragEventArgs e)
        {
            var playlistFiles = GetDroppedPlaylistFiles(e);
            if (playlistFiles.Count == 0) return;

            e.Handled = true;
            ImportDroppedPlaylists(playlistFiles, 0);
        }

        private static List<string> GetDroppedPlaylistFiles(DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return new List<string>();
            return ((string[]?)e.Data.GetData(DataFormats.FileDrop) ?? Array.Empty<string>())
                .Where(path => File.Exists(path) && string.Equals(Path.GetExtension(path), ".json", StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        private void ImportDroppedPlaylists(IReadOnlyList<string> files, int index)
        {
            if (index >= files.Count) return;

            string filePath = files[index];
            if (!PlaylistService.TryImportPlaylist(filePath, out var imported, out var error))
            {
                MessageBox.Show(this,
                    L($"ไฟล์ '{Path.GetFileName(filePath)}' ไม่ใช่ Playlist JSON ที่รองรับ\n\n{error}",
                      $"'{Path.GetFileName(filePath)}' is not a supported playlist JSON.\n\n{error}"),
                    L("นำเข้า Playlist ไม่สำเร็จ", "Playlist Import Failed"),
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                ImportDroppedPlaylists(files, index + 1);
                return;
            }

            string suggestedName = string.IsNullOrWhiteSpace(imported.PlaylistName)
                ? Path.GetFileNameWithoutExtension(filePath)
                : imported.PlaylistName.Trim();
            _mainWindow.PromptForInput(
                L("ตั้งชื่อ Playlist ที่นำเข้า", "Name Imported Playlist"),
                suggestedName,
                newName =>
                {
                    if (!string.IsNullOrWhiteSpace(newName))
                    {
                        var newGroup = new PlaylistGroup
                        {
                            Name = newName.Trim(),
                            IsIncludedInMix = imported.IsIncludedInMix,
                            Items = new ObservableCollection<MediaItem>(imported.Items)
                        };
                        _mainWindow.PlaylistGroups.Add(newGroup);
                        _selectedGroup = newGroup;
                        RefreshGroupsList();
                        LstGroups.SelectedItem = newGroup;
                        LstGroups.ScrollIntoView(newGroup);
                        _mainWindow.AutoSavePlaylists();
                        _mainWindow.ShowOsd("📥", L($"นำเข้า '{newGroup.Name}' แล้ว {newGroup.Items.Count} เพลง",
                            $"Imported '{newGroup.Name}' with {newGroup.Items.Count} tracks"));
                    }

                    _mainWindow.Dispatcher.BeginInvoke(new Action(() => ImportDroppedPlaylists(files, index + 1)));
                });
        }

        private void Window_DragOver(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effects = DragDropEffects.Copy;
            }
            else
            {
                e.Effects = DragDropEffects.None;
            }
            e.Handled = true;
        }

        private void Window_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files != null && files.Length > 0)
                {
                    var mediaFiles = new List<string>();
                    foreach (var path in files)
                    {
                        if (File.Exists(path) && MainWindow.IsSupportedFormat(Path.GetExtension(path).ToLowerInvariant()))
                        {
                            mediaFiles.Add(path);
                        }
                        else if (Directory.Exists(path))
                        {
                            var subFiles = Directory.GetFiles(path, "*.*", SearchOption.AllDirectories)
                                .Where(f => MainWindow.IsSupportedFormat(Path.GetExtension(f).ToLowerInvariant()));
                            mediaFiles.AddRange(subFiles);
                        }
                    }
                    if (mediaFiles.Count > 0)
                    {
                        AddFilesToSelectedGroup(mediaFiles);
                    }
                }
            }
        }

        // ================= PLAY MODE & STATUS =================

        private void CmbPlayMode_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;
            int idx = CmbPlayMode.SelectedIndex;
            if (idx == 0) // Mix All
            {
                _mainWindow.IsMixMode = true;
                _mainWindow.PlayGroupsSequentially = false;
                _mainWindow.ShowOsd("🔀", L("โหมดผสม: สุ่มเพลงข้ามทุกกลุ่ม", "Mix Mode: shuffle across all groups"));
            }
            else if (idx == 1) // Sequential
            {
                _mainWindow.IsMixMode = false;
                _mainWindow.PlayGroupsSequentially = true;
                _mainWindow.ShowOsd("🔁", L("โหมดเรียงลำดับ: เล่นตามกลุ่ม 1 ➔ 2 ➔ 3", "Sequential Mode: play groups 1 ➔ 2 ➔ 3"));
            }
            else // Loop Group
            {
                _mainWindow.IsMixMode = false;
                _mainWindow.PlayGroupsSequentially = false;
                _mainWindow.ShowOsd("🔂", L("วนกลุ่ม: เล่นซ้ำเฉพาะกลุ่มปัจจุบัน", "Loop Group: repeat the current group"));
            }
        }

        private void BtnStudioTogglePlay_Click(object sender, RoutedEventArgs e)
        {
            _mainWindow.TogglePlayPause();
        }

        private void BtnStudioPrevious_Click(object sender, RoutedEventArgs e)
        {
            _mainWindow.PlayPreviousQueuedTrack();
        }

        private void BtnStudioNext_Click(object sender, RoutedEventArgs e)
        {
            _mainWindow.PlayNextQueuedTrack();
        }

        private void BtnStudioHome_Click(object sender, RoutedEventArgs e)
        {
            PlayVisibleBoundary(first: true);
        }

        private void BtnStudioEnd_Click(object sender, RoutedEventArgs e)
        {
            PlayVisibleBoundary(first: false);
        }

        private void PlayVisibleBoundary(bool first)
        {
            var item = first ? _filteredTracks.FirstOrDefault() : _filteredTracks.LastOrDefault();
            if (item == null)
            {
                TxtStudioStatus.Text = L("ไม่มีเพลงที่แสดงอยู่", "No visible tracks");
                return;
            }

            if (_selectedGroup != null) _mainWindow.ActiveGroup = _selectedGroup;
            LvTracks.SelectedItem = item;
            LvTracks.ScrollIntoView(item);
            _mainWindow.PlayMediaItem(item);
            TxtStudioStatus.Text = $"{(first ? "Home" : "End")} · {item.Title}";
        }

        private void UpdateStudioStatus()
        {
            int totalGroups = _mainWindow.PlaylistGroups.Count;
            int totalSongs = _mainWindow.PlaylistGroups.Sum(g => g.Items.Count);
            double totalSecs = _mainWindow.PlaylistGroups.Sum(g => g.Items.Sum(i => i.Duration.TotalSeconds));
            var totalTime = TimeSpan.FromSeconds(totalSecs);

            string timeStr = LocalizationService.Instance.IsThai
                ? (totalTime.TotalHours >= 1 ? $"{(int)totalTime.TotalHours} ชม. {totalTime.Minutes} นาที" : $"{totalTime.Minutes} นาที {totalTime.Seconds} วินาที")
                : (totalTime.TotalHours >= 1 ? $"{(int)totalTime.TotalHours} hr {totalTime.Minutes} min" : $"{totalTime.Minutes} min {totalTime.Seconds} sec");

            TxtStudioStatus.Text = L(
                $"พร้อมใช้งาน • ทั้งหมด {totalGroups} กลุ่ม • {totalSongs} เพลง • เวลารวม {timeStr}",
                $"Ready • {totalGroups} groups • {totalSongs} tracks • Total duration {timeStr}");
        }

        // ================= WINDOW CONTROLS & SHORTCUTS =================

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            bool isCtrl = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;

            if (e.Key == Key.Escape)
            {
                Close();
                e.Handled = true;
            }
            else if (e.Key == Key.F4)
            {
                Close();
                e.Handled = true;
            }
            else if (e.Key == Key.Delete)
            {
                BtnDeleteSelected_Click(this, new RoutedEventArgs());
                e.Handled = true;
            }
            else if (isCtrl && e.Key == Key.A)
            {
                LvTracks.SelectAll();
                e.Handled = true;
            }
            else if (e.Key == Key.Space && !TxtSearch.IsFocused)
            {
                _mainWindow.TogglePlayPause();
                e.Handled = true;
            }
        }

        private void BtnMinimize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void BtnMaximize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        }

        private void BtnToggleGroupsPane_Click(object sender, RoutedEventArgs e)
        {
            if (ColGroupsPane.Width.Value > 0)
            {
                _groupsPaneWidth = Math.Max(230, ColGroupsPane.ActualWidth);
                ColGroupsPane.Width = new GridLength(0);
                BtnToggleGroupsPane.Content = "▶";
                BtnToggleGroupsPane.ToolTip = "Show playlist names / แสดงรายชื่อ Playlist";
            }
            else
            {
                ColGroupsPane.Width = new GridLength(_groupsPaneWidth);
                BtnToggleGroupsPane.Content = "◀";
                BtnToggleGroupsPane.ToolTip = "Hide playlist names / ซ่อนรายชื่อ Playlist";
            }
        }

        private void BtnDockLock_Click(object sender, RoutedEventArgs e)
            => _mainWindow.ToggleStudioDockLock();

        public void UpdateDockLockVisual(bool locked)
        {
            if (BtnDockLock == null) return;
            BtnDockLock.Content = locked ? "🔒" : "🔓";
            BtnDockLock.ToolTip = locked
                ? "Windows locked together — click to unlock / ล็อคอยู่ กดเพื่อปลด"
                : "Windows move separately — click to lock / แยกอิสระ กดเพื่อล็อค";
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            PlaylistColumnSettingsService.Instance.Changed -= ApplyTrackColumnSettings;
            _syncTimer.Stop();
            base.OnClosed(e);
        }
    }
}
