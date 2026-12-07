using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;
using TNMediaPlayer.Services;

namespace TNMediaPlayer
{
    public sealed class SlideshowImageItem : INotifyPropertyChanged
    {
        private ImageSource? _thumbnail;
        private CancellationTokenSource? _loadCts;

        public SlideshowImageItem(int index, string fullPath)
        {
            Index = index;
            FullPath = fullPath;
            FileName = Path.GetFileName(fullPath);
            FolderPath = Path.GetDirectoryName(fullPath) ?? string.Empty;
            Extension = Path.GetExtension(fullPath).TrimStart('.').ToUpperInvariant();
        }

        public int Index { get; set; }
        public string FullPath { get; }
        public string FileName { get; }
        public string FolderPath { get; }
        public string Extension { get; }

        public ImageSource? Thumbnail
        {
            get => _thumbnail;
            private set
            {
                if (!ReferenceEquals(_thumbnail, value))
                {
                    _thumbnail = value;
                    OnPropertyChanged();
                }
            }
        }

        public async Task LoadThumbnailAsync()
        {
            if (SlideshowThumbnailCacheService.Instance.TryGetMemoryCached(FullPath, out var cached) && cached != null)
            {
                Thumbnail = cached;
                return;
            }

            CancelThumbnailLoad(clearBitmap: false);
            var cts = new CancellationTokenSource();
            _loadCts = cts;
            CancellationToken token = cts.Token;

            ImageSource? loaded = await SlideshowThumbnailCacheService.Instance.GetThumbnailAsync(FullPath, token);
            if (!token.IsCancellationRequested && ReferenceEquals(_loadCts, cts))
            {
                Thumbnail = loaded;
            }
        }

        public void CancelThumbnailLoad(bool clearBitmap = true)
        {
            if (_loadCts != null)
            {
                try { _loadCts.Cancel(); } catch { }
                _loadCts.Dispose();
                _loadCts = null;
            }

            if (clearBitmap)
                Thumbnail = null;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? propName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
    }

    public partial class SlideshowStudioWindow : Window
    {
        private SlideshowService Service => SlideshowService.Instance;

        private readonly ObservableCollection<SlideshowImageItem> _items = new();
        private SlideshowGroup? _boundGroup;
        private bool _needsImageSync = true;
        private bool _syncQueued;
        private bool _isThumbMode;

        public SlideshowStudioWindow()
        {
            InitializeComponent();
            Width = Math.Min(Width, Math.Max(MinWidth, SystemParameters.WorkArea.Width - 24));
            Height = Math.Min(Height, Math.Max(MinHeight, SystemParameters.WorkArea.Height - 24));
            LstImages.ItemsSource = _items;
            LstAlbums.ItemsSource = Service.Groups;
            LstAlbums.SelectedItem = Service.ActiveGroup;
            Service.StateChanged += Service_StateChanged;
            ApplyViewModeVisuals();
            Refresh();
        }

        protected override void OnClosed(EventArgs e)
        {
            Service.StateChanged -= Service_StateChanged;
            DetachBoundGroup();
            SlideshowThumbnailCacheService.Instance.StopPrewarm();
            foreach (var item in _items)
                item.CancelThumbnailLoad(clearBitmap: true);
            base.OnClosed(e);
        }

        private void Service_StateChanged(bool _) => Dispatcher.Invoke(Refresh);

        private void DetachBoundGroup()
        {
            if (_boundGroup != null)
            {
                _boundGroup.Images.CollectionChanged -= ActiveGroup_ImagesChanged;
                _boundGroup = null;
            }
        }

        private void ActiveGroup_ImagesChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            _needsImageSync = true;
            if (_syncQueued) return;
            _syncQueued = true;
            Dispatcher.BeginInvoke(() =>
            {
                _syncQueued = false;
                if (_needsImageSync)
                    Refresh();
            });
        }

        private void SyncImageItems(bool forceRebuild = false)
        {
            var group = Service.ActiveGroup;
            bool groupChanged = !ReferenceEquals(_boundGroup, group);

            if (groupChanged)
            {
                DetachBoundGroup();
                _boundGroup = group;
                _boundGroup.Images.CollectionChanged += ActiveGroup_ImagesChanged;
            }

            if (!groupChanged && !forceRebuild && !_needsImageSync)
                return;

            _needsImageSync = false;

            foreach (var old in _items)
                old.CancelThumbnailLoad(clearBitmap: true);

            _items.Clear();
            var images = group.Images;
            for (int i = 0; i < images.Count; i++)
            {
                _items.Add(new SlideshowImageItem(i + 1, images[i]));
            }

            StartPrewarmForCurrentAlbum(images);
        }

        private void StartPrewarmForCurrentAlbum(IReadOnlyCollection<string> images)
        {
            if (images.Count == 0)
            {
                SlideshowThumbnailCacheService.Instance.StopPrewarm();
                TxtCacheStatus.Text = string.Empty;
                return;
            }

            var snapshot = images.ToList();
            TxtCacheStatus.Text = $"Thumb cache: 0/{snapshot.Count}";
            SlideshowThumbnailCacheService.Instance.StartPrewarm(snapshot, (done, total, built) =>
            {
                if (!IsLoaded) return;
                Dispatcher.BeginInvoke(() =>
                {
                    if (!IsLoaded) return;
                    TxtCacheStatus.Text = done < total
                        ? $"Thumb cache: {done}/{total}"
                        : (built > 0 ? $"✓ Thumb cache ready ({total}, +{built} new)" : $"✓ Thumb cache ready ({total})");
                });
            });
        }

        private void Refresh()
        {
            if (!ReferenceEquals(_boundGroup, Service.ActiveGroup) || _needsImageSync)
                SyncImageItems();

            if (!ReferenceEquals(LstAlbums.SelectedItem, Service.ActiveGroup))
                LstAlbums.SelectedItem = Service.ActiveGroup;

            TxtAlbumTitle.Text = $"{Service.ActiveGroup.Name} · {Service.Images.Count} images · {Service.ActiveGroup.SourceFolders.Count} linked folder(s)";
            TxtInterval.Text = $"{Service.IntervalSeconds} s";
            BtnStartStop.Content = Service.IsEnabled ? "■ Stop Slideshow" : "▶ Start Slideshow";
            BtnPauseResume.Content = Service.IsPaused ? "Resume Slideshow" : "Pause Slideshow";
            BtnPauseResume.IsEnabled = Service.IsEnabled;
            BtnShuffle.Content = $"Shuffle: {(Service.IsShuffle ? "ON" : "OFF")}";
            BtnMix.Content = $"Mix Albums: {(Service.IsMixMode ? "ON" : "OFF")}";
            if (string.IsNullOrWhiteSpace(TxtStatus.Text))
                UpdateDefaultStatusText();
        }

        private void UpdateDefaultStatusText()
        {
            TxtStatus.Text = _isThumbMode
                ? "โหมด Thumb (Virtualized + Disk Cache) · Double-click เพื่อเปิดภาพบนหน้าหลักทันที · เลือกหลายรายการเพื่อลบ"
                : "โหมด Detail (เปิดเร็วไม่ค้าง) · Double-click เพื่อเปิดภาพบนหน้าหลักทันที · กำลังเตรียม Thumb Cache เบื้องหลัง";
        }

        private void LstImages_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (LstImages.SelectedItem is not SlideshowImageItem item) return;
            if (Owner is MainWindow main)
            {
                main.PreviewSlideshowImageFromStudio(item.FullPath);
                TxtStatus.Text = SlideshowService.Instance.IsEnabled
                    ? $"▶ แสดงภาพแทรกชั่วขณะ: {item.FileName} (จะกลับเข้าคิว Slideshow เดิมในรอบถัดไป)"
                    : $"▶ แสดงภาพบนหน้าหลักแล้ว: {item.FileName}";
            }
        }

        private void SetViewMode(bool thumbMode)
        {
            if (_isThumbMode == thumbMode) return;
            if (!thumbMode)
            {
                foreach (var item in _items)
                    item.CancelThumbnailLoad(clearBitmap: true);
            }

            _isThumbMode = thumbMode;
            ApplyViewModeVisuals();
            UpdateDefaultStatusText();
        }

        private void ApplyViewModeVisuals()
        {
            LstImages.ItemsPanel = (ItemsPanelTemplate)FindResource(_isThumbMode ? "ThumbItemsPanel" : "DetailItemsPanel");
            LstImages.ItemTemplate = (DataTemplate)FindResource(_isThumbMode ? "ThumbItemTemplate" : "DetailItemTemplate");
            DetailHeaderRow.Visibility = _isThumbMode ? Visibility.Collapsed : Visibility.Visible;
            BtnViewDetail.Style = (Style)FindResource(_isThumbMode ? "SurfaceButton" : "AccentButton");
            BtnViewThumb.Style = (Style)FindResource(_isThumbMode ? "AccentButton" : "SurfaceButton");
        }

        private void ViewDetail_Click(object sender, RoutedEventArgs e) => SetViewMode(false);
        private void ViewThumb_Click(object sender, RoutedEventArgs e) => SetViewMode(true);

        private void ThumbItem_Loaded(object sender, RoutedEventArgs e)
        {
            if (_isThumbMode && sender is FrameworkElement fe && fe.DataContext is SlideshowImageItem item)
                _ = item.LoadThumbnailAsync();
        }

        private void ThumbItem_Unloaded(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement fe && fe.DataContext is SlideshowImageItem item)
                item.CancelThumbnailLoad(clearBitmap: true);
        }

        private void ThumbItem_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (e.OldValue is SlideshowImageItem oldItem)
                oldItem.CancelThumbnailLoad(clearBitmap: true);
            if (_isThumbMode && sender is FrameworkElement fe && fe.IsLoaded && e.NewValue is SlideshowImageItem newItem)
                _ = newItem.LoadThumbnailAsync();
        }

        private void Albums_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LstAlbums.SelectedItem is SlideshowGroup g)
            {
                Service.ActiveGroup = g;
                _needsImageSync = true;
            }
            Refresh();
        }

        private void NewAlbum_Click(object sender, RoutedEventArgs e)
        {
            var g = Service.CreateGroup();
            LstAlbums.SelectedItem = g;
            _needsImageSync = true;
            Refresh();
        }

        private void Albums_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (ItemsControl.ContainerFromElement(LstAlbums, e.OriginalSource as DependencyObject) is ListBoxItem item)
                item.IsSelected = true;
        }

        private void RenameAlbum_Click(object sender, RoutedEventArgs e)
        {
            if (LstAlbums.SelectedItem is not SlideshowGroup group) return;
            string? newName = PromptForAlbumName(group.Name);
            if (string.IsNullOrWhiteSpace(newName)) return;
            group.Name = newName.Trim();
            Service.SaveLibrary();
            Refresh();
            TxtStatus.Text = $"✓ Renamed album to: {group.Name}";
        }

        private string? PromptForAlbumName(string currentName)
        {
            var input = new TextBox { Text = currentName, Margin = new Thickness(0, 8, 0, 12), MinWidth = 300 };
            var ok = new Button { Content = "OK", Width = 76, Margin = new Thickness(0, 0, 6, 0), IsDefault = true };
            var cancel = new Button { Content = "Cancel", Width = 76, IsCancel = true };
            var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            buttons.Children.Add(ok);
            buttons.Children.Add(cancel);
            var panel = new StackPanel { Margin = new Thickness(16) };
            panel.Children.Add(new TextBlock { Text = "Album name / ชื่อ Album", FontWeight = FontWeights.SemiBold });
            panel.Children.Add(input);
            panel.Children.Add(buttons);
            var dialog = new Window
            {
                Title = "Rename Album / เปลี่ยนชื่อ Album",
                Owner = this,
                Width = 380,
                Height = 155,
                ResizeMode = ResizeMode.NoResize,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Content = panel
            };
            dialog.SetResourceReference(BackgroundProperty, "Brush.Surface");
            dialog.SetResourceReference(ForegroundProperty, "Brush.TextPrimary");
            bool accepted = false;
            ok.Click += (_, _) => { accepted = true; dialog.Close(); };
            dialog.Loaded += (_, _) => { input.Focus(); input.SelectAll(); };
            dialog.ShowDialog();
            return accepted ? input.Text : null;
        }

        private void DeleteAlbum_Click(object sender, RoutedEventArgs e)
        {
            if (LstAlbums.SelectedItem is not SlideshowGroup group) return;
            if (Service.Groups.Count <= 1)
            {
                MessageBox.Show(this, "ต้องมีอย่างน้อย 1 Album / At least one album is required.", "Slideshow Studio", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (MessageBox.Show(this, $"Delete album '{group.Name}'?\nลบ Album นี้และรายการภาพภายในหรือไม่?", "Slideshow Studio",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
            Service.RemoveGroup(group);
            Service.SaveLibrary();
            LstAlbums.SelectedItem = Service.ActiveGroup;
            _needsImageSync = true;
            Refresh();
            TxtStatus.Text = $"Deleted album: {group.Name}";
        }

        private void StartStop_Click(object sender, RoutedEventArgs e)
        {
            int before = Service.Images.Count;
            Service.Toggle();
            if (Service.IsEnabled && Service.Images.Count > before)
                _needsImageSync = true;
            Refresh();
            if (Service.IsEnabled && Service.Images.Count > before)
                TxtStatus.Text = $"พบภาพใหม่ {Service.Images.Count - before} ภาพจากโฟลเดอร์ที่เชื่อมไว้ · Slideshow started.";
        }

        private void PauseResume_Click(object sender, RoutedEventArgs e)
        {
            if (!Service.IsEnabled)
            {
                TxtStatus.Text = "ยังไม่ได้เริ่ม Slideshow · กด Start Slideshow ก่อน";
                (Owner as MainWindow)?.ShowOsd("!", "Slideshow is not running");
                return;
            }

            bool paused = Service.TogglePause();
            Refresh();
            TxtStatus.Text = paused ? "⏸ Slideshow PAUSED · คงภาพปัจจุบันไว้" : "▶ Slideshow RESUMED · เล่นภาพต่อ";
            (Owner as MainWindow)?.ShowOsd(paused ? "Ⅱ" : "▶", paused ? "Slideshow Paused" : "Slideshow Resumed");
        }

        private void SetWallpaper_Click(object sender, RoutedEventArgs e)
        {
            string? path = Service.CurrentImagePath;
            if (string.IsNullOrWhiteSpace(path)) { TxtStatus.Text = "No current slideshow image / ยังไม่มีภาพที่กำลังแสดง"; return; }
            bool ok = WallpaperService.SetFill(path, out string message);
            TxtStatus.Text = ok ? $"✓ Wallpaper: {Path.GetFileName(path)} · Fill" : $"⚠ Wallpaper failed: {message}";
        }

        private void Shuffle_Click(object sender, RoutedEventArgs e) { Service.ToggleShuffle(); Refresh(); }
        private void Mix_Click(object sender, RoutedEventArgs e) { Service.ToggleMixMode(); Refresh(); }
        private void IntervalMinus_Click(object sender, RoutedEventArgs e) { Service.ChangeInterval(-1); Refresh(); }
        private void IntervalPlus_Click(object sender, RoutedEventArgs e) { Service.ChangeInterval(1); Refresh(); }

        private void AddImages_Click(object sender, RoutedEventArgs e)
        {
            var d = new OpenFileDialog { Filter = "Images|*.jpg;*.jpeg;*.png;*.webp;*.bmp;*.gif", Multiselect = true };
            if (d.ShowDialog(this) == true)
            {
                Service.AddImages(d.FileNames);
                _needsImageSync = true;
            }
            Refresh();
        }

        private void AddFolder_Click(object sender, RoutedEventArgs e)
        {
            var d = new OpenFolderDialog { Title = "Choose image folder" };
            if (d.ShowDialog(this) == true)
            {
                int added = Service.AddFolder(d.FolderName);
                _needsImageSync = true;
                Refresh();
                TxtStatus.Text = $"Linked folder: {d.FolderName} · added {added} new image(s). จะตรวจภาพใหม่อีกครั้งก่อนเริ่ม Slideshow";
            }
        }

        private void RefreshImages_Click(object sender, RoutedEventArgs e)
        {
            int beforeActive = Service.Images.Count;
            bool hasAnySource = Service.IsMixMode
                ? Service.Groups.Any(g => (g.IsIncludedInMix || g == Service.ActiveGroup) && (g.Images.Count > 0 || g.SourceFolders.Count > 0))
                : Service.ActiveGroup.Images.Count > 0 || Service.ActiveGroup.SourceFolders.Count > 0;

            if (!hasAnySource)
            {
                Refresh();
                TxtStatus.Text = "ยังไม่มีรายการภาพหรือโฟลเดอร์ในอัลบั้มนี้ · กรุณา Add Images หรือ Add Folder ก่อน";
                return;
            }

            int addedTotal = Service.RefreshImagesFromSources(includeAllMixGroups: Service.IsMixMode);
            int addedActive = Service.Images.Count - beforeActive;
            if (addedTotal > 0) _needsImageSync = true;
            Refresh();

            if (addedTotal > 0)
            {
                TxtStatus.Text = Service.IsMixMode && addedTotal != addedActive
                    ? $"↻ พบภาพใหม่ {addedTotal} ภาพ (อัลบั้มนี้ +{addedActive}, รวม {Service.Images.Count} ภาพ)"
                    : $"↻ พบภาพใหม่ {addedTotal} ภาพ · เพิ่มเข้าอัลบั้มแล้วโดยไม่ซ้ำเดิม (รวม {Service.Images.Count} ภาพ)";
                (Owner as MainWindow)?.ShowOsd("↻", $"+{addedTotal} new photos");
            }
            else
            {
                TxtStatus.Text = $"↻ ไม่พบไฟล์ภาพใหม่ · รายการภาพเป็นปัจจุบันแล้ว ({Service.Images.Count} images)";
                (Owner as MainWindow)?.ShowOsd("↻", "No new photos");
            }
        }

        private void SaveLibrary_Click(object sender, RoutedEventArgs e)
        {
            bool saved = Service.SaveLibrary();
            TxtStatus.Text = saved
                ? $"✓ Saved · บันทึก Slideshow แล้ว ({Service.Groups.Count} albums, {Service.Groups.Sum(g => g.Images.Count)} images, {Service.Groups.Sum(g => g.SourceFolders.Count)} linked folders)"
                : "⚠ Save failed · บันทึก Slideshow ไม่สำเร็จ";
        }

        private void Import_Click(object sender, RoutedEventArgs e)
        {
            var d = new OpenFileDialog { Filter = "Slideshow JSON|*.json" };
            if (d.ShowDialog(this) == true)
            {
                Service.ImportJson(d.FileName);
                _needsImageSync = true;
            }
            Refresh();
        }

        private void Export_Click(object sender, RoutedEventArgs e)
        {
            var d = new SaveFileDialog { Filter = "Slideshow JSON|*.json", FileName = Service.ActiveGroup.Name + ".json" };
            if (d.ShowDialog(this) == true) Service.ExportJson(d.FileName, Service.ActiveGroup.Name);
        }

        private void RemoveSelected_Click(object sender, RoutedEventArgs e)
        {
            var selectedPaths = LstImages.SelectedItems
                .OfType<SlideshowImageItem>()
                .Select(item => item.FullPath)
                .ToList();
            if (selectedPaths.Count == 0) return;

            foreach (string path in selectedPaths)
                Service.RemoveImage(path);

            _needsImageSync = true;
            Refresh();
            TxtStatus.Text = $"Removed {selectedPaths.Count} image(s).";
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show(this, "Clear every image in this album?", "Slideshow Studio", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                Service.Clear();
                _needsImageSync = true;
            }
            Refresh();
        }

        private void Window_DragOver(object sender, DragEventArgs e)
        {
            e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
            e.Handled = true;
        }

        private void Window_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(DataFormats.FileDrop) is not string[] paths) return;
            foreach (var p in paths)
            {
                if (Directory.Exists(p)) Service.AddFolder(p);
                else Service.AddImages(new[] { p });
            }
            _needsImageSync = true;
            Refresh();
        }

        private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
        private void Maximize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        private void Close_Click(object sender, RoutedEventArgs e) => Close();

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.F5) { e.Handled = true; Close(); }
            else if (e.Key == Key.Space && (Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift)
            {
                e.Handled = true;
                PauseResume_Click(this, new RoutedEventArgs());
            }
        }
    }
}
