using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Win32;

namespace TNMediaPlayer
{
    public partial class SpriteBrowserWindow : Window
    {
        public sealed record SpriteFile(string FullPath, string FileName, string Kind);

        private readonly List<BitmapFrame> _frames = new();
        private readonly List<TimeSpan> _delays = new();
        private readonly DispatcherTimer _timer = new(DispatcherPriority.Normal);
        private int _frameIndex;

        public string? SelectedFile { get; private set; }

        public SpriteBrowserWindow(string? initialFolder)
        {
            InitializeComponent();
            _timer.Tick += PreviewTimer_Tick;
            Closed += (_, _) => _timer.Stop();

            string folder = initialFolder ?? Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
            if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
                folder = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            LoadFolder(folder);
        }

        private void BrowseFolder_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFolderDialog
            {
                Title = "Choose GIF / PNG Folder / เลือกโฟลเดอร์ภาพ",
                InitialDirectory = Directory.Exists(TxtFolder.Text) ? TxtFolder.Text : null,
                Multiselect = false
            };
            if (dialog.ShowDialog(this) == true) LoadFolder(dialog.FolderName);
        }

        private void LoadFolder(string folder)
        {
            _timer.Stop();
            ClearPreview();
            TxtFolder.Text = folder;
            var files = Directory.EnumerateFiles(folder)
                .Where(path => Path.GetExtension(path).Equals(".gif", StringComparison.OrdinalIgnoreCase) ||
                               Path.GetExtension(path).Equals(".png", StringComparison.OrdinalIgnoreCase))
                .OrderBy(path => Path.GetFileName(path), StringComparer.CurrentCultureIgnoreCase)
                .Select(path => new SpriteFile(path, Path.GetFileName(path),
                    Path.GetExtension(path).Equals(".gif", StringComparison.OrdinalIgnoreCase) ? "GIF Animation" : "PNG Image"))
                .ToList();
            LstFiles.ItemsSource = files;
            TxtCount.Text = $"{files.Count} GIF / PNG file(s)";
        }

        private void Files_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LstFiles.SelectedItem is not SpriteFile file) return;
            LoadPreview(file.FullPath);
        }

        private void LoadPreview(string path)
        {
            _timer.Stop();
            ClearPreview();
            try
            {
                using var stream = File.OpenRead(path);
                BitmapDecoder decoder = BitmapDecoder.Create(stream,
                    BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
                foreach (BitmapFrame frame in decoder.Frames)
                {
                    if (frame.CanFreeze) frame.Freeze();
                    _frames.Add(frame);
                    _delays.Add(ReadFrameDelay(frame));
                }
                if (_frames.Count == 0) throw new InvalidDataException();

                SelectedFile = path;
                BtnUse.IsEnabled = true;
                TxtEmpty.Visibility = Visibility.Collapsed;
                PreviewImage.Source = _frames[0];
                UpdateDetails();
                if (_frames.Count > 1)
                {
                    _timer.Interval = _delays[0];
                    _timer.Start();
                }
            }
            catch
            {
                TxtEmpty.Text = "ไม่สามารถ Preview ไฟล์นี้ได้ / Cannot preview this file";
                TxtEmpty.Visibility = Visibility.Visible;
            }
        }

        private void PreviewTimer_Tick(object? sender, EventArgs e)
        {
            _frameIndex = (_frameIndex + 1) % _frames.Count;
            PreviewImage.Source = null;
            PreviewImage.Source = _frames[_frameIndex];
            _timer.Interval = _delays[_frameIndex];
            UpdateDetails();
        }

        private void UpdateDetails()
        {
            BitmapFrame frame = _frames[_frameIndex];
            TxtDetails.Text = $"{frame.PixelWidth} × {frame.PixelHeight}  ·  frame {_frameIndex + 1}/{_frames.Count}";
        }

        private void ClearPreview()
        {
            _frames.Clear();
            _delays.Clear();
            _frameIndex = 0;
            SelectedFile = null;
            BtnUse.IsEnabled = false;
            PreviewImage.Source = null;
            TxtDetails.Text = string.Empty;
            TxtEmpty.Text = "คลิก GIF หรือ PNG ทางซ้ายเพื่อดู Preview ก่อนเลือก\nSelect a file to preview it here";
            TxtEmpty.Visibility = Visibility.Visible;
        }

        private static TimeSpan ReadFrameDelay(BitmapFrame frame)
        {
            try
            {
                if (frame.Metadata is BitmapMetadata metadata &&
                    metadata.GetQuery("/grctlext/Delay") is ushort hundredths && hundredths > 0)
                    return TimeSpan.FromMilliseconds(Math.Clamp(hundredths * 10.0, 20, 2000));
            }
            catch { }
            return TimeSpan.FromMilliseconds(100);
        }

        private void Use_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedFile != null) DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}
