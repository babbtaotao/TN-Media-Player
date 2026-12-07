using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace TNMediaPlayer
{
    public partial class SpritePreviewWindow : Window
    {
        private readonly List<BitmapFrame> _frames = new();
        private readonly List<TimeSpan> _delays = new();
        private readonly DispatcherTimer _timer = new(DispatcherPriority.Render);
        private int _frameIndex;

        public bool ChooseAnother { get; private set; }

        public SpritePreviewWindow(string fileName)
        {
            InitializeComponent();
            TxtFileName.Text = fileName;
            Closed += (_, _) => _timer.Stop();

            try
            {
                using var stream = File.OpenRead(fileName);
                BitmapDecoder decoder = BitmapDecoder.Create(stream,
                    BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);

                foreach (BitmapFrame frame in decoder.Frames)
                {
                    if (frame.CanFreeze) frame.Freeze();
                    _frames.Add(frame);
                    _delays.Add(ReadFrameDelay(frame));
                }

                if (_frames.Count == 0) throw new InvalidDataException("No image frames found.");
                PreviewImage.Source = _frames[0];
                TxtDetails.Text = $"{Path.GetFileName(fileName)}  ·  {_frames[0].PixelWidth} × {_frames[0].PixelHeight}  ·  {_frames.Count} frame(s)";
                if (_frames.Count > 1)
                {
                    _timer.Tick += Timer_Tick;
                    ScheduleNextFrame();
                    _timer.Start();
                }
            }
            catch
            {
                TxtError.Text = "ไม่สามารถแสดงตัวอย่างไฟล์นี้ได้\nCannot preview this image.";
                TxtError.Visibility = Visibility.Visible;
                BtnUse.IsEnabled = false;
                TxtDetails.Text = Path.GetFileName(fileName);
            }
        }

        private static TimeSpan ReadFrameDelay(BitmapFrame frame)
        {
            try
            {
                if (frame.Metadata is BitmapMetadata metadata &&
                    metadata.GetQuery("/grctlext/Delay") is ushort hundredths && hundredths > 0)
                    return TimeSpan.FromMilliseconds(Math.Max(20, hundredths * 10));
            }
            catch { }
            return TimeSpan.FromMilliseconds(100);
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            _frameIndex = (_frameIndex + 1) % _frames.Count;
            PreviewImage.Source = _frames[_frameIndex];
            ScheduleNextFrame();
        }

        private void ScheduleNextFrame()
        {
            _timer.Interval = _delays[_frameIndex];
        }

        private void Use_Click(object sender, RoutedEventArgs e) => DialogResult = true;

        private void ChooseAnother_Click(object sender, RoutedEventArgs e)
        {
            ChooseAnother = true;
            DialogResult = false;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}
