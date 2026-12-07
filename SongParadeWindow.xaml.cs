using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using TNMediaPlayer.Services;

namespace TNMediaPlayer
{
    public partial class SongParadeWindow : Window
    {
        private const int GwlExStyle = -20;
        private const int WsExTransparent = 0x20;
        private const int WsExToolWindow = 0x80;
        private const int WsExNoActivate = 0x08000000;
        private readonly string _title;
        private readonly string _fileName;
        private readonly string _artist;
        private readonly string _album;
        private readonly byte[]? _coverArt;
        private readonly double _seconds;
        private readonly string _speed;
        private readonly int _fontSizeLevel;
        private readonly int _verticalPosition;
        private readonly bool _rightToLeft;
        private readonly string _effectTheme;
        private readonly string _colorTheme;
        private readonly double _scale;
        private readonly double _widthRatio;
        private readonly Random _random = new();

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hwnd, int index);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hwnd, int index, int newStyle);

        public SongParadeWindow(string title, string fileName, string artist, string album,
            byte[]? coverArt, double seconds, string speed, int fontSizeLevel,
            int verticalPosition, string direction, string effectTheme, string colorTheme, double opacity,
            int widthPercent = 70)
        {
            InitializeComponent();
            Left = SystemParameters.VirtualScreenLeft;
            Top = SystemParameters.VirtualScreenTop;
            Width = SystemParameters.VirtualScreenWidth;
            Height = SystemParameters.VirtualScreenHeight;
            _title = string.IsNullOrWhiteSpace(title) ? fileName : title;
            _fileName = fileName;
            _artist = artist;
            _album = album;
            _coverArt = coverArt;
            _seconds = Math.Clamp(seconds, 3, 30);
            _speed = speed;
            _fontSizeLevel = Math.Clamp(fontSizeLevel, 1, 10);
            _verticalPosition = Math.Clamp(verticalPosition, 1, 10);
            _rightToLeft = direction == "RightToLeft";
            _effectTheme = effectTheme;
            _colorTheme = colorTheme;
            _widthRatio = Math.Clamp(widthPercent, 30, 95) / 100.0;
            Opacity = Math.Clamp(opacity, 0.10, 1.0);
            // Ten useful steps: compact enough for small screens, bold enough for TV-sized displays.
            _scale = 0.60 + ((_fontSizeLevel - 1) * (1.00 / 9.0));
            SourceInitialized += MakeClickThrough;
            Loaded += SongParadeWindow_Loaded;
        }

        private void MakeClickThrough(object? sender, EventArgs e)
        {
            IntPtr handle = new WindowInteropHelper(this).Handle;
            SetWindowLong(handle, GwlExStyle,
                GetWindowLong(handle, GwlExStyle) | WsExTransparent | WsExToolWindow | WsExNoActivate);
        }

        private void SongParadeWindow_Loaded(object sender, RoutedEventArgs e)
        {
            var card = CreateCard();
            double maxCardWidth = Math.Max(260, Width * _widthRatio);
            card.Measure(new Size(maxCardWidth, double.PositiveInfinity));
            double cardWidth = Math.Min(card.DesiredSize.Width, maxCardWidth);
            double centerX = (Width - cardWidth) / 2.0;
            double topLimit = 40.0;
            double bottomLimit = Math.Max(topLimit, Height - card.DesiredSize.Height - 55.0);
            double positionRatio = (_verticalPosition - 1) / 9.0;
            double laneY = topLimit + ((bottomLimit - topLimit) * positionRatio);
            double startX = _rightToLeft ? Width + 100 : -card.DesiredSize.Width - 80;
            double endX = _rightToLeft ? -card.DesiredSize.Width - 100 : Width + 100;
            Canvas.SetLeft(card, startX);
            Canvas.SetTop(card, laneY);
            ParadeCanvas.Children.Add(card);

            double speedFactor = _speed switch { "Fast" => 1.5, "Normal" => 1.0, _ => 0.65 };
            double enterSeconds = Math.Clamp(2.2 / speedFactor, 0.8, _seconds * 0.38);
            double exitSeconds = Math.Clamp(1.8 / speedFactor, 0.7, _seconds * 0.32);
            double exitStart = Math.Max(enterSeconds + 0.6, _seconds - exitSeconds);

            var x = new DoubleAnimationUsingKeyFrames();
            x.KeyFrames.Add(new EasingDoubleKeyFrame(startX, KeyTime.FromTimeSpan(TimeSpan.Zero)));
            x.KeyFrames.Add(new EasingDoubleKeyFrame(centerX, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(enterSeconds)), new BackEase { Amplitude = 0.22, EasingMode = EasingMode.EaseOut }));
            x.KeyFrames.Add(new LinearDoubleKeyFrame(centerX + (_rightToLeft ? -18 : 18), KeyTime.FromTimeSpan(TimeSpan.FromSeconds(exitStart))));
            x.KeyFrames.Add(new EasingDoubleKeyFrame(endX, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(_seconds)), new QuadraticEase { EasingMode = EasingMode.EaseIn }));
            card.BeginAnimation(Canvas.LeftProperty, x);

            var y = new DoubleAnimationUsingKeyFrames();
            y.KeyFrames.Add(new LinearDoubleKeyFrame(laneY + 24, KeyTime.FromTimeSpan(TimeSpan.Zero)));
            y.KeyFrames.Add(new EasingDoubleKeyFrame(laneY, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(enterSeconds)), new SineEase { EasingMode = EasingMode.EaseOut }));
            y.KeyFrames.Add(new EasingDoubleKeyFrame(laneY - 16, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(exitStart)), new SineEase { EasingMode = EasingMode.EaseInOut }));
            y.KeyFrames.Add(new EasingDoubleKeyFrame(laneY - 55, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(_seconds)), new SineEase { EasingMode = EasingMode.EaseIn }));
            card.BeginAnimation(Canvas.TopProperty, y);

            var opacity = new DoubleAnimationUsingKeyFrames();
            opacity.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.Zero)));
            opacity.KeyFrames.Add(new EasingDoubleKeyFrame(1, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(Math.Min(0.65, enterSeconds * 0.45)))));
            opacity.KeyFrames.Add(new LinearDoubleKeyFrame(1, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(exitStart))));
            opacity.KeyFrames.Add(new EasingDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(_seconds))));
            card.BeginAnimation(OpacityProperty, opacity);

            if (_effectTheme != "NoParticles") AddNoteTrail(laneY, _seconds);
            var closeTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(_seconds + 0.25) };
            closeTimer.Tick += (_, _) => { closeTimer.Stop(); Close(); };
            closeTimer.Start();
        }

        private Border CreateCard()
        {
            var palette = GetPalette();
            double maxCardWidth = Math.Max(260, Width * _widthRatio);
            double maxTextWidth = Math.Max(160, maxCardWidth - (136 * _scale));
            var icon = new TextBlock
            {
                Text = "♫", FontSize = 34 * _scale, FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(palette[2]),
                VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 14, 0)
            };
            var texts = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            texts.Children.Add(new TextBlock
            {
                Text = LocalizationService.Instance["SongParadeNowPlaying"].ToUpperInvariant(),
                Foreground = new SolidColorBrush(palette[0]), FontSize = 11 * _scale,
                FontWeight = FontWeights.Bold
            });
            texts.Children.Add(new TextBlock
            {
                Text = _title, Foreground = Brushes.White, FontSize = 28 * _scale,
                FontWeight = FontWeights.Bold, MaxWidth = maxTextWidth,
                TextTrimming = TextTrimming.CharacterEllipsis
            });
            string artistAlbum = string.Join("  •  ", new[] { _artist, _album }.Where(value => !string.IsNullOrWhiteSpace(value)));
            if (!string.IsNullOrWhiteSpace(artistAlbum))
            {
                texts.Children.Add(new TextBlock
                {
                    Text = artistAlbum, Foreground = new SolidColorBrush(palette[2]),
                    FontSize = 14 * _scale, FontWeight = FontWeights.SemiBold,
                    MaxWidth = maxTextWidth, TextTrimming = TextTrimming.CharacterEllipsis,
                    Margin = new Thickness(0, 2, 0, 0)
                });
            }
            texts.Children.Add(new TextBlock
            {
                Text = _fileName, Foreground = new SolidColorBrush(Color.FromRgb(205, 213, 230)),
                FontSize = 12 * _scale, MaxWidth = maxTextWidth,
                TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(0, 3, 0, 0)
            });
            var row = new StackPanel { Orientation = Orientation.Horizontal };
            if (_coverArt?.Length > 0)
            {
                try
                {
                    var bitmap = new BitmapImage();
                    using var coverStream = new System.IO.MemoryStream(_coverArt);
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.DecodePixelWidth = 96;
                    bitmap.StreamSource = coverStream;
                    bitmap.EndInit();
                    bitmap.Freeze();
                    row.Children.Add(new Border
                    {
                        Width = 72 * _scale, Height = 72 * _scale, CornerRadius = new CornerRadius(12 * _scale),
                        Margin = new Thickness(0, 0, 16 * _scale, 0), ClipToBounds = true,
                        Child = new Image { Source = bitmap, Stretch = Stretch.UniformToFill }
                    });
                }
                catch { row.Children.Add(icon); }
            }
            else row.Children.Add(icon);
            row.Children.Add(texts);
            return new Border
            {
                Child = row, MaxWidth = maxCardWidth, Padding = new Thickness(24 * _scale, 14 * _scale, 28 * _scale, 14 * _scale), CornerRadius = new CornerRadius(24 * _scale),
                Background = new LinearGradientBrush(
                    Color.FromArgb(224, 12, 18, 42), Color.FromArgb(215, (byte)(palette[1].R / 5), (byte)(palette[1].G / 5), (byte)(palette[1].B / 5)), 0),
                BorderBrush = new LinearGradientBrush(
                    palette[0], palette[1], 0),
                BorderThickness = new Thickness(1.5), Opacity = 0,
                Effect = new DropShadowEffect { Color = palette[0], BlurRadius = 26, ShadowDepth = 0, Opacity = 0.85 }
            };
        }

        private void AddNoteTrail(double laneY, double seconds)
        {
            var palette = GetPalette();
            string[] glyphs = GetThemeGlyphs();
            int particleCount = _effectTheme is "Rain" or "Snow" or "Confetti" ? 32 : 20;
            for (int i = 0; i < particleCount; i++)
            {
                Color color = palette[i % palette.Length];
                var note = new TextBlock
                {
                    Text = glyphs[i % glyphs.Length], FontSize = (12 + _random.Next(5, 18)) * _scale,
                    Foreground = new SolidColorBrush(color), Opacity = 0,
                    Effect = new DropShadowEffect { Color = color, BlurRadius = 10, ShadowDepth = 0 }
                };
                double y = _effectTheme is "Rain" or "Snow" ? _random.NextDouble() * Height * 0.65 : laneY + _random.Next(-55, 95);
                double noteStartX = _rightToLeft ? Width + 60 : -60;
                double noteEndX = _rightToLeft ? -60 : Width + 60;
                if (_effectTheme is "Rain" or "Snow" or "WaterRipples")
                {
                    noteStartX = _random.NextDouble() * Width;
                    noteEndX = noteStartX + (_rightToLeft ? -60 : 60);
                }
                Canvas.SetLeft(note, noteStartX);
                Canvas.SetTop(note, y);
                ParadeCanvas.Children.Add(note);
                double delay = 0.15 + i * Math.Max(0.12, seconds / 35.0);
                double life = Math.Min(4.2, Math.Max(2.0, seconds * 0.42));
                note.BeginAnimation(Canvas.LeftProperty, new DoubleAnimation(noteStartX, noteEndX, TimeSpan.FromSeconds(life)) { BeginTime = TimeSpan.FromSeconds(delay) });
                double endY = _effectTheme switch
                {
                    "Rain" => Math.Min(Height, y + 360),
                    "Snow" => Math.Min(Height, y + 220),
                    "Leaves" or "Petals" or "Butterflies" or "Bees" => y + _random.Next(-90, 90),
                    "WaterRipples" => y + 5,
                    _ => y - _random.Next(25, 100)
                };
                note.BeginAnimation(Canvas.TopProperty, new DoubleAnimation(y, endY, TimeSpan.FromSeconds(life)) { BeginTime = TimeSpan.FromSeconds(delay) });
                note.BeginAnimation(OpacityProperty, new DoubleAnimation { From = 0.9, To = 0, Duration = TimeSpan.FromSeconds(life), BeginTime = TimeSpan.FromSeconds(delay) });
            }

            if (_effectTheme is "WaterRipples" or "WifiWaves" or "Aurora") AddExpandingWaves(laneY, seconds, palette);
            if (_effectTheme == "Lightning") AddLightning(seconds, palette[0]);
        }

        private string[] GetThemeGlyphs() => _effectTheme switch
        {
            "Stars" => new[] { "✦", "★", "✧", "⋆" },
            "Leaves" => new[] { "❧", "♧", "❦", "⌁" },
            "WaterRipples" => new[] { "○", "◌", "◎" },
            "Rain" => new[] { "│", "╵", "⋮" },
            "Lightning" => new[] { "ϟ", "⚡", "⌁" },
            "WifiWaves" => new[] { ")", "))", "·" },
            "Wind" => new[] { "≈", "≋", "〜", "➟" },
            "Fireflies" => new[] { "•", "∙", "✦", "·" },
            "Butterflies" => new[] { "🦋", "ʚɞ", "ƸӜƷ" },
            "Bees" => new[] { "🐝", "•", "≈" },
            "Bubbles" => new[] { "○", "◯", "◌", "°" },
            "Snow" => new[] { "❄", "❅", "✧", "·" },
            "Hearts" => new[] { "♥", "♡", "❤" },
            "Sparks" => new[] { "✦", "×", "+", "·" },
            "Comets" => new[] { "☄", "➶", "✦" },
            "Petals" => new[] { "❀", "❁", "✿", "·" },
            "Confetti" => new[] { "▪", "▰", "◆", "●" },
            "Aurora" => new[] { "〰", "〜", "✧" },
            "Galaxy" => new[] { "✦", "⊹", "☾", "·", "○" },
            _ => new[] { "♪", "♫", "♩", "✦", "•" }
        };

        private Color[] GetPalette() => _colorTheme switch
        {
            "Cyan" => new[] { Color.FromRgb(0, 229, 255), Color.FromRgb(64, 196, 255), Color.FromRgb(178, 255, 255) },
            "Purple" => new[] { Color.FromRgb(180, 90, 255), Color.FromRgb(255, 72, 220), Color.FromRgb(215, 190, 255) },
            "Gold" => new[] { Color.FromRgb(255, 204, 64), Color.FromRgb(255, 145, 40), Color.FromRgb(255, 239, 160) },
            "Green" => new[] { Color.FromRgb(80, 235, 120), Color.FromRgb(20, 180, 110), Color.FromRgb(190, 255, 160) },
            "Ocean" => new[] { Color.FromRgb(0, 190, 220), Color.FromRgb(35, 95, 255), Color.FromRgb(130, 245, 255) },
            "Sunset" => new[] { Color.FromRgb(255, 95, 80), Color.FromRgb(255, 55, 170), Color.FromRgb(255, 190, 80) },
            "Rose" => new[] { Color.FromRgb(255, 95, 165), Color.FromRgb(210, 55, 125), Color.FromRgb(255, 195, 220) },
            "Ice" => new[] { Color.FromRgb(180, 240, 255), Color.FromRgb(100, 175, 255), Color.FromRgb(240, 255, 255) },
            "Mono" => new[] { Color.FromRgb(235, 240, 250), Color.FromRgb(145, 155, 175), Color.FromRgb(255, 255, 255) },
            _ => new[] { Colors.Cyan, Colors.Magenta, Colors.Gold, Colors.MediumPurple, Colors.LimeGreen }
        };

        private void AddExpandingWaves(double laneY, double seconds, Color[] palette)
        {
            for (int i = 0; i < 5; i++)
            {
                var ring = new Ellipse
                {
                    Width = 30, Height = 30, Stroke = new SolidColorBrush(palette[i % palette.Length]),
                    StrokeThickness = 2, Opacity = 0, RenderTransformOrigin = new Point(0.5, 0.5),
                    RenderTransform = new ScaleTransform(0.2, 0.2)
                };
                Canvas.SetLeft(ring, Width * 0.5 - 15);
                Canvas.SetTop(ring, laneY + 25);
                ParadeCanvas.Children.Add(ring);
                double delay = 0.5 + i * 0.55;
                var scale = (ScaleTransform)ring.RenderTransform;
                scale.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(0.2, 10, TimeSpan.FromSeconds(2.6)) { BeginTime = TimeSpan.FromSeconds(delay) });
                scale.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(0.2, _effectTheme == "WifiWaves" ? 4 : 7, TimeSpan.FromSeconds(2.6)) { BeginTime = TimeSpan.FromSeconds(delay) });
                ring.BeginAnimation(OpacityProperty, new DoubleAnimation(0.75, 0, TimeSpan.FromSeconds(2.6)) { BeginTime = TimeSpan.FromSeconds(delay) });
            }
        }

        private void AddLightning(double seconds, Color color)
        {
            var bolt = new Polyline
            {
                Stroke = new SolidColorBrush(color), StrokeThickness = 5, Opacity = 0,
                Effect = new DropShadowEffect { Color = color, BlurRadius = 30, ShadowDepth = 0, Opacity = 1 },
                Points = new PointCollection { new(Width * .58, 0), new(Width * .49, Height * .30), new(Width * .56, Height * .30), new(Width * .44, Height * .72), new(Width * .50, Height * .40), new(Width * .43, Height * .40) }
            };
            ParadeCanvas.Children.Add(bolt);
            var flash = new DoubleAnimationUsingKeyFrames();
            flash.KeyFrames.Add(new DiscreteDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.Zero)));
            flash.KeyFrames.Add(new DiscreteDoubleKeyFrame(1, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(.55))));
            flash.KeyFrames.Add(new DiscreteDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(.72))));
            flash.KeyFrames.Add(new DiscreteDoubleKeyFrame(.9, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(.84))));
            flash.KeyFrames.Add(new EasingDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(1.25))));
            bolt.BeginAnimation(OpacityProperty, flash);
        }
    }
}
