using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Controls;
using TNMediaPlayer.Services;

namespace TNMediaPlayer
{
    public partial class CelebrationWindow : Window
    {
        private const int GwlExStyle = -20;
        private const int WsExTransparent = 0x00000020;
        private const int WsExToolWindow = 0x00000080;
        private const int WsExNoActivate = 0x08000000;
        private readonly Random _random = new();
        private readonly Point _origin;
        private readonly int _round;
        private readonly int _trackCount;
        private readonly double _seconds;
        private readonly bool _isTest;

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hwnd, int index);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hwnd, int index, int newStyle);

        public CelebrationWindow(Point screenOrigin, int round, int trackCount, double seconds, bool isTest)
        {
            InitializeComponent();
            Left = SystemParameters.VirtualScreenLeft;
            Top = SystemParameters.VirtualScreenTop;
            Width = SystemParameters.VirtualScreenWidth;
            Height = SystemParameters.VirtualScreenHeight;
            _origin = new Point(screenOrigin.X - Left, screenOrigin.Y - Top);
            _round = Math.Max(1, round);
            _trackCount = Math.Max(0, trackCount);
            _seconds = Math.Clamp(seconds, 1.0, 60.0);
            _isTest = isTest;
            SourceInitialized += MakeClickThrough;
            Loaded += CelebrationWindow_Loaded;
        }

        private void MakeClickThrough(object? sender, EventArgs e)
        {
            IntPtr handle = new WindowInteropHelper(this).Handle;
            int style = GetWindowLong(handle, GwlExStyle);
            SetWindowLong(handle, GwlExStyle, style | WsExTransparent | WsExToolWindow | WsExNoActivate);
        }

        private void CelebrationWindow_Loaded(object sender, RoutedEventArgs e)
        {
            AddFlash();
            AddMessage();

            // A long, screen-wide show: multiple staggered shells keep launching for
            // most of the ten-second celebration rather than flashing only once.
            int burstCount = Math.Clamp((int)Math.Ceiling(_seconds * 2.2), 3, 80);
            double particleSeconds = Math.Min(2.7, Math.Max(0.5, _seconds * 0.38));
            double launchSpan = Math.Max(0, _seconds - particleSeconds);
            for (int burst = 0; burst < burstCount; burst++)
            {
                var delay = TimeSpan.FromSeconds(burstCount == 1 ? 0 : launchSpan * burst / (burstCount - 1.0));
                Point center = burst == 0
                    ? _origin
                    : new Point(
                        Width * (0.08 + _random.NextDouble() * 0.84),
                        Height * (0.12 + _random.NextDouble() * 0.58));
                AddBurst(center, delay, burst % 4 == 0 ? 34 : 25, particleSeconds);
            }

            var lifetime = new System.Windows.Threading.DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(_seconds + 0.2)
            };
            lifetime.Tick += (_, _) =>
            {
                lifetime.Stop();
                Close();
            };
            lifetime.Start();
        }

        private void AddFlash()
        {
            var flash = new Ellipse
            {
                Width = 36,
                Height = 36,
                IsHitTestVisible = false,
                Fill = new RadialGradientBrush(
                    Color.FromArgb(230, 255, 255, 255),
                    Color.FromArgb(0, 0, 210, 255))
            };
            Canvas.SetLeft(flash, _origin.X - 18);
            Canvas.SetTop(flash, _origin.Y - 18);
            EffectCanvas.Children.Add(flash);
            flash.RenderTransformOrigin = new Point(0.5, 0.5);
            flash.RenderTransform = new ScaleTransform(1, 1);
            var scale = new DoubleAnimation(1, 24, TimeSpan.FromMilliseconds(650))
            {
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };
            ((ScaleTransform)flash.RenderTransform).BeginAnimation(ScaleTransform.ScaleXProperty, scale);
            ((ScaleTransform)flash.RenderTransform).BeginAnimation(ScaleTransform.ScaleYProperty, scale);
            flash.BeginAnimation(OpacityProperty, new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(850)));
        }

        private void AddMessage()
        {
            string title = LocalizationService.Instance["CelebrationTitle"];
            string detail = _isTest
                ? LocalizationService.Instance["CelebrationTestMessage"]
                : string.Format(LocalizationService.Instance["CelebrationRoundMessage"], _round, _trackCount);
            var panel = new StackPanel();
            panel.Children.Add(new TextBlock
            {
                Text = $"🎆  {title}  🎆",
                Foreground = Brushes.White,
                FontSize = 36,
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                Effect = new System.Windows.Media.Effects.DropShadowEffect
                {
                    Color = Color.FromRgb(0, 220, 255), BlurRadius = 20, ShadowDepth = 0, Opacity = 1
                }
            });
            panel.Children.Add(new TextBlock
            {
                Text = detail,
                Foreground = new SolidColorBrush(Color.FromRgb(255, 230, 100)),
                FontSize = 19,
                FontWeight = FontWeights.SemiBold,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 4, 0, 0)
            });
            var card = new Border
            {
                Child = panel,
                Padding = new Thickness(34, 20, 34, 20),
                CornerRadius = new CornerRadius(22),
                Background = new SolidColorBrush(Color.FromArgb(188, 8, 12, 28)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(220, 0, 220, 255)),
                BorderThickness = new Thickness(1.5),
                Opacity = 0
            };
            card.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            Canvas.SetLeft(card, Math.Clamp(_origin.X - card.DesiredSize.Width / 2, 8, Math.Max(8, Width - card.DesiredSize.Width - 8)));
            Canvas.SetTop(card, Math.Clamp(_origin.Y - 135, 8, Math.Max(8, Height - card.DesiredSize.Height - 8)));
            EffectCanvas.Children.Add(card);
            card.RenderTransform = new TranslateTransform(0, 25);
            var opacity = new DoubleAnimationUsingKeyFrames();
            opacity.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.Zero)));
            opacity.KeyFrames.Add(new EasingDoubleKeyFrame(1, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(Math.Min(0.45, _seconds * 0.18))), new QuadraticEase { EasingMode = EasingMode.EaseOut }));
            opacity.KeyFrames.Add(new LinearDoubleKeyFrame(1, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(_seconds * 0.86))));
            opacity.KeyFrames.Add(new EasingDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(_seconds * 0.98)), new QuadraticEase { EasingMode = EasingMode.EaseIn }));
            card.BeginAnimation(OpacityProperty, opacity);
            ((TranslateTransform)card.RenderTransform).BeginAnimation(TranslateTransform.YProperty,
                new DoubleAnimation(25, -18, TimeSpan.FromSeconds(_seconds * 0.96))
                { BeginTime = TimeSpan.FromMilliseconds(250), EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut } });
        }

        private void AddBurst(Point center, TimeSpan delay, int particleCount, double particleSeconds)
        {
            Color[] colors =
            {
                Color.FromRgb(0, 229, 255), Color.FromRgb(255, 64, 220),
                Color.FromRgb(255, 222, 60), Color.FromRgb(120, 255, 120),
                Color.FromRgb(150, 100, 255), Color.FromRgb(255, 120, 45)
            };

            for (int i = 0; i < particleCount; i++)
            {
                double size = _random.NextDouble() * 5 + 3;
                double angle = Math.PI * 2 * i / particleCount + (_random.NextDouble() - 0.5) * 0.28;
                double distance = 150 + _random.NextDouble() * 260;
                double endX = center.X + Math.Cos(angle) * distance;
                double endY = center.Y + Math.Sin(angle) * distance + 45;
                var particle = new Ellipse
                {
                    Width = size,
                    Height = size,
                    Fill = new SolidColorBrush(colors[_random.Next(colors.Length)]),
                    Opacity = 0,
                    Effect = new System.Windows.Media.Effects.DropShadowEffect
                    {
                        Color = colors[_random.Next(colors.Length)], BlurRadius = 9, ShadowDepth = 0, Opacity = 0.95
                    }
                };
                Canvas.SetLeft(particle, center.X);
                Canvas.SetTop(particle, center.Y);
                EffectCanvas.Children.Add(particle);
                var duration = TimeSpan.FromSeconds(particleSeconds * (0.78 + _random.NextDouble() * 0.22));
                particle.BeginAnimation(Canvas.LeftProperty, new DoubleAnimation(center.X, endX, duration)
                { BeginTime = delay, EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut } });
                particle.BeginAnimation(Canvas.TopProperty, new DoubleAnimation(center.Y, endY, duration)
                { BeginTime = delay, EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut } });
                particle.BeginAnimation(OpacityProperty, new DoubleAnimation
                {
                    From = 1, To = 0, BeginTime = delay, Duration = duration,
                    DecelerationRatio = 0.35
                });
            }
        }
    }
}
