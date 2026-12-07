using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using TNMediaPlayer.Services;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace TNMediaPlayer.Controls
{
    public class AudioVisualizer : FrameworkElement
    {
        public static readonly DependencyProperty IsPlayingProperty =
            DependencyProperty.Register(nameof(IsPlaying), typeof(bool), typeof(AudioVisualizer),
                new PropertyMetadata(false, OnIsPlayingChanged));

        public static readonly DependencyProperty BarBrushProperty =
            DependencyProperty.Register(nameof(BarBrush), typeof(Brush), typeof(AudioVisualizer),
                new FrameworkPropertyMetadata(Brushes.DodgerBlue, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ColorSchemeProperty =
            DependencyProperty.Register(nameof(ColorScheme), typeof(string), typeof(AudioVisualizer),
                new FrameworkPropertyMetadata("Rainbow", FrameworkPropertyMetadataOptions.AffectsRender));

        public bool IsPlaying
        {
            get => (bool)GetValue(IsPlayingProperty);
            set => SetValue(IsPlayingProperty, value);
        }

        public Brush BarBrush
        {
            get => (Brush)GetValue(BarBrushProperty);
            set => SetValue(BarBrushProperty, value);
        }

        public string ColorScheme
        {
            get => (string)GetValue(ColorSchemeProperty);
            set => SetValue(ColorSchemeProperty, value);
        }

        public static readonly DependencyProperty AnimSpeedProperty =
            DependencyProperty.Register(nameof(AnimSpeed), typeof(double), typeof(AudioVisualizer),
                new FrameworkPropertyMetadata(1.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public double AnimSpeed
        {
            get => (double)GetValue(AnimSpeedProperty);
            set => SetValue(AnimSpeedProperty, value);
        }

        public static readonly DependencyProperty BarWidthPercentProperty =
            DependencyProperty.Register(nameof(BarWidthPercent), typeof(double), typeof(AudioVisualizer),
                new FrameworkPropertyMetadata(70.0, FrameworkPropertyMetadataOptions.AffectsRender));

        /// <summary>Width of each spectrum line inside its fixed slot (15-100%).</summary>
        public double BarWidthPercent
        {
            get => (double)GetValue(BarWidthPercentProperty);
            set => SetValue(BarWidthPercentProperty, Math.Clamp(value, 15.0, 100.0));
        }

        // Clean & Curated 6 High-Quality EQ Styles (Requirement 2, 3, 4, 5)
        public static readonly string[] StyleNames = new[]
        {
            "❌ EQ Off (Visualizer Disabled)",
            "🌈 Spectrum Bars (Modern Rainbow Glow)",
            "✨ Mirror Spectrum (Centered Reflection)",
            "🚀 Rainbow Peak Spectrum (Upward Bars)",
            "⚡ Dual-Edge Spectrum (Top & Bottom)",
            "🐢 Kawaii Neon Turtle (Premium)"
        };

        public static readonly string[] ColorSchemeNames = new[]
        {
            "Rainbow (🌈 Vivid Rainbow)",
            "Theme (🎨 Application Theme)",
            "Neon Cyan (💎 Electric Cyan)",
            "Sunset (🌅 Orange & Pink)",
            "Cyber Pink (💖 Pink & Purple)",
            "Emerald (🍀 Matrix Green)",
            "Golden Sun (☀️ Golden Glow)"
        };

        public int StyleIndex { get; set; } = 2; // Default: ✨ Mirror Spectrum (สะท้อนคู่กึ่งกลาง)
        public string CurrentStyleName => StyleNames[Math.Abs(StyleIndex) % StyleNames.Length];

        public string CycleStyle()
        {
            StyleIndex = (StyleIndex + 1) % StyleNames.Length;
            if (StyleIndex != 0)
            {
                TriggerPreviewPulse();
            }
            InvalidateVisual();
            return CurrentStyleName;
        }

        public string CycleColorScheme()
        {
            int currentIdx = 0;
            for (int i = 0; i < ColorSchemeNames.Length; i++)
            {
                if (ColorSchemeNames[i].StartsWith(ColorScheme ?? "", StringComparison.OrdinalIgnoreCase))
                {
                    currentIdx = i;
                    break;
                }
            }

            int nextIdx = (currentIdx + 1) % ColorSchemeNames.Length;
            string key = ColorSchemeNames[nextIdx].Split(' ')[0];
            ColorScheme = key;
            InvalidateVisual();
            return ColorSchemeNames[nextIdx];
        }

        private const int BarCount = 36;
        private readonly double[] _barHeights = new double[BarCount];
        private readonly double[] _targetHeights = new double[BarCount];
        private readonly object _spectrumLock = new();
        private readonly DispatcherTimer _timer;
        private DispatcherTimer? _demoTimer;
        private double _phase = 0.0;
        private double _rainbowShift = 0.0;
        private DateTime _lastSpectrumAt = DateTime.MinValue;

        // Turtle Animation State
        private double _turtleX = -1;
        private double _turtleY = -1;
        private double _turtleVx = 1.8;
        private double _turtleVy = 1.1;

        // User-selected transparent PNG or animated GIF wanderer.
        private readonly List<BitmapSource> _customSpriteFrames = new();
        private readonly List<TimeSpan> _customSpriteFrameDelays = new();
        private int _customSpriteFrame;
        private DateTime _customSpriteNextFrameAt = DateTime.MinValue;
        private double _customSpriteX = -1;
        private double _customSpriteY = -1;
        private double _customSpriteVx = 1.55;
        private double _customSpriteVy = 1.15;
        public string? CustomSpritePath { get; private set; }
        public int CustomSpriteFrameCount => _customSpriteFrames.Count;
        public double CustomSpriteSizePercent { get; set; } = 22.0;
        public double CustomSpriteSpeed { get; set; } = 1.0;
        private double _customSpritePlaybackSpeed = 1.0;
        public double CustomSpritePlaybackSpeed
        {
            get => _customSpritePlaybackSpeed;
            set
            {
                _customSpritePlaybackSpeed = Math.Clamp(value, 0.01, 25.0);
                _customSpriteNextFrameAt = DateTime.MinValue;
            }
        }
        public double CustomSpriteOpacityPercent { get; set; } = 100.0;
        public bool IsCustomSpriteOverlayEnabled { get; set; } = true;
        private bool _isSpriteAnimationActive;
        public bool IsSpriteAnimationActive
        {
            get => _isSpriteAnimationActive;
            set
            {
                _isSpriteAnimationActive = value;
                UpdateAnimationTimer();
                InvalidateVisual();
            }
        }
        public double EqRenderHeight { get; set; } = 500.0;
        public double EqOpacityPercent { get; set; } = 80.0;

        public AudioVisualizer()
        {
            _timer = new DispatcherTimer(DispatcherPriority.Render)
            {
                Interval = TimeSpan.FromMilliseconds(30) // ~33 fps silky smooth
            };
            _timer.Tick += OnTick;
        }

        private static void OnIsPlayingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is AudioVisualizer viz)
            {
                if (!(bool)e.NewValue)
                {
                    for (int i = 0; i < BarCount; i++)
                    {
                        viz._barHeights[i] = 0.0;
                    }
                }
                viz.UpdateAnimationTimer();
                viz.InvalidateVisual();
            }
        }

        private void UpdateAnimationTimer()
        {
            if (IsPlaying || _isSpriteAnimationActive) _timer.Start();
            else _timer.Stop();
        }

        public void TriggerPreviewPulse()
        {
            lock (_spectrumLock)
            {
                for (int i = 0; i < BarCount; i++)
                {
                    double p = Math.Sin((i / (double)BarCount) * Math.PI) * 0.72;
                    _targetHeights[i] = p;
                    _barHeights[i] = p * 0.80;
                }
                _lastSpectrumAt = DateTime.UtcNow;
            }

            if (!_timer.IsEnabled)
            {
                _timer.Start();
                _demoTimer?.Stop();
                _demoTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3.5) };
                _demoTimer.Tick += (s, e) =>
                {
                    _demoTimer.Stop();
                    if (!IsPlaying && !_isSpriteAnimationActive)
                    {
                        _timer.Stop();
                        for (int i = 0; i < BarCount; i++) _barHeights[i] = 0.0;
                        InvalidateVisual();
                    }
                };
                _demoTimer.Start();
            }
            InvalidateVisual();
        }

        private void OnTick(object? sender, EventArgs e)
        {
            double speed = Math.Clamp(AnimSpeed, 0.05, 3.0);
            _phase += 0.12 * speed;
            _rainbowShift = (_rainbowShift + 2.5 * speed) % 360.0;

            lock (_spectrumLock)
            {
                bool hasFreshAudio = DateTime.UtcNow - _lastSpectrumAt < TimeSpan.FromMilliseconds(400);
                for (int i = 0; i < BarCount; i++)
                {
                    double target = hasFreshAudio ? _targetHeights[i] : 0;
                    double smoothing = target > _barHeights[i] ? 0.65 : 0.18;
                    _barHeights[i] += (target - _barHeights[i]) * smoothing;
                }
            }

            InvalidateVisual();
        }

        public void SetSpectrum(IReadOnlyList<double> bands)
        {
            lock (_spectrumLock)
            {
                int count = Math.Min(BarCount, bands.Count);
                double[] adjusted = new double[count];
                for (int i = 0; i < count; i++)
                {
                    adjusted[i] = Math.Clamp(bands[i], 0, 1);
                }

                // Apply active 10-Band EQ Genre Preset curve (Pop, Rock, Bass Boost, etc.)
                EqualizerService.Instance.ApplyEqualizerCurve(adjusted);

                for (int i = 0; i < count; i++)
                    _targetHeights[i] = adjusted[i];
                for (int i = count; i < BarCount; i++)
                    _targetHeights[i] = 0;
                _lastSpectrumAt = DateTime.UtcNow;
            }
        }

        public Brush GetBarBrush(int barIndex, int totalBars, double alpha = 1.0)
        {
            string scheme = ColorScheme ?? "Rainbow";

            if (scheme.StartsWith("Rainbow", StringComparison.OrdinalIgnoreCase))
            {
                double hue = ((barIndex / (double)totalBars) * 320.0 + _rainbowShift) % 360.0;
                Color c = HsvToRgb(hue, 0.92, 0.98);
                c.A = (byte)(alpha * 255);
                var b = new SolidColorBrush(c);
                b.Freeze();
                return b;
            }
            else if (scheme.StartsWith("NeonCyan", StringComparison.OrdinalIgnoreCase))
            {
                Color c = Color.FromArgb((byte)(alpha * 255), 0, 240, 255);
                var b = new SolidColorBrush(c);
                b.Freeze();
                return b;
            }
            else if (scheme.StartsWith("Sunset", StringComparison.OrdinalIgnoreCase))
            {
                double t = barIndex / (double)totalBars;
                byte r = (byte)(255 * (1.0 - t * 0.1));
                byte g = (byte)(60 + (t * 140));
                byte bVal = (byte)(180 * (1.0 - t));
                Color c = Color.FromArgb((byte)(alpha * 255), r, g, bVal);
                var b = new SolidColorBrush(c);
                b.Freeze();
                return b;
            }
            else if (scheme.StartsWith("CyberPink", StringComparison.OrdinalIgnoreCase))
            {
                double t = barIndex / (double)totalBars;
                Color c = Color.FromArgb((byte)(alpha * 255), (byte)(255 - t * 60), 0, (byte)(140 + t * 115));
                var b = new SolidColorBrush(c);
                b.Freeze();
                return b;
            }
            else if (scheme.StartsWith("Emerald", StringComparison.OrdinalIgnoreCase))
            {
                double t = barIndex / (double)totalBars;
                Color c = Color.FromArgb((byte)(alpha * 255), (byte)(20 + t * 40), 255, (byte)(120 + t * 50));
                var b = new SolidColorBrush(c);
                b.Freeze();
                return b;
            }
            else if (scheme.StartsWith("Golden", StringComparison.OrdinalIgnoreCase))
            {
                double t = barIndex / (double)totalBars;
                Color c = Color.FromArgb((byte)(alpha * 255), 255, (byte)(185 + t * 60), (byte)(20 + t * 60));
                var b = new SolidColorBrush(c);
                b.Freeze();
                return b;
            }

            // Fallback: Theme Brush
            if (BarBrush is SolidColorBrush scb)
            {
                if (alpha < 0.99)
                {
                    var c = scb.Color;
                    c.A = (byte)(alpha * 255);
                    var b = new SolidColorBrush(c);
                    b.Freeze();
                    return b;
                }
                return BarBrush;
            }

            return BarBrush ?? Brushes.DodgerBlue;
        }

        private static Color HsvToRgb(double h, double s, double v)
        {
            double c = v * s;
            double x = c * (1 - Math.Abs((h / 60.0 % 2) - 1));
            double m = v - c;
            double r = 0, g = 0, b = 0;

            if (h < 60) { r = c; g = x; }
            else if (h < 120) { r = x; g = c; }
            else if (h < 180) { g = c; b = x; }
            else if (h < 240) { g = x; b = c; }
            else if (h < 300) { r = x; b = c; }
            else { r = c; b = x; }

            return Color.FromRgb((byte)((r + m) * 255), (byte)((g + m) * 255), (byte)((b + m) * 255));
        }

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);

            double width = ActualWidth;
            double height = ActualHeight;
            if (width <= 0 || height <= 0) return;

            int style = Math.Abs(StyleIndex) % StyleNames.Length;

            double graphHeight = Math.Min(height, Math.Clamp(EqRenderHeight, 120.0, 1000.0));
            double graphTop = Math.Max(0.0, (height - graphHeight) / 2.0);
            dc.PushOpacity(Math.Clamp(EqOpacityPercent / 100.0, 0.0, 1.0));
            dc.PushTransform(new TranslateTransform(0, graphTop));
            switch (style)
            {
                case 0:
                    break;
                case 1:
                    RenderBars(dc, width, graphHeight);
                    break;
                case 2:
                    RenderMirrorSpectrum(dc, width, graphHeight);
                    break;
                case 3:
                    RenderRainbowPeakSpectrum(dc, width, graphHeight);
                    break;
                case 4:
                    RenderDualEdgeSpectrum(dc, width, graphHeight);
                    break;
                case 5:
                    RenderSwimmingTurtle(dc, width, graphHeight);
                    break;
                default:
                    RenderMirrorSpectrum(dc, width, graphHeight);
                    break;
            }
            dc.Pop();
            dc.Pop();

            // The sprite is a fully independent full-stage overlay, not an EQ style.
            if (IsCustomSpriteOverlayEnabled)
                RenderCustomSpriteWanderer(dc, width, height);
        }

        public bool LoadCustomSprite(string path)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) return false;

                // A numbered PNG (pic01.png, walk_001.png, etc.) automatically loads
                // its contiguous siblings from the same folder as animation frames.
                if (Path.GetExtension(path).Equals(".png", StringComparison.OrdinalIgnoreCase))
                {
                    IReadOnlyList<string> sequence = FindPngSequence(path);
                    if (sequence.Count > 1)
                    {
                        var frames = new List<BitmapSource>(sequence.Count);
                        foreach (string framePath in sequence)
                        {
                            using var frameStream = File.OpenRead(framePath);
                            BitmapDecoder decoder = BitmapDecoder.Create(frameStream,
                                BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
                            if (decoder.Frames.Count == 0) return false;
                            BitmapFrame frame = decoder.Frames[0];
                            if (frame.CanFreeze) frame.Freeze();
                            frames.Add(frame);
                        }
                        ApplyCustomSpriteFrames(frames, path,
                            Enumerable.Repeat(TimeSpan.FromMilliseconds(100), frames.Count).ToList());
                        return true;
                    }
                }

                using var stream = File.OpenRead(path);
                return LoadCustomSprite(stream, path);
            }
            catch
            {
                return false;
            }
        }

        public bool LoadCustomSprite(System.IO.Stream stream, string identifier)
        {
            try
            {
                BitmapDecoder decoder = BitmapDecoder.Create(stream,
                    BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
                if (decoder.Frames.Count == 0) return false;

                var loaded = new List<BitmapSource>(decoder.Frames.Count);
                var delays = new List<TimeSpan>(decoder.Frames.Count);
                foreach (BitmapFrame frame in decoder.Frames)
                {
                    delays.Add(ReadGifFrameDelay(frame));
                    if (frame.CanFreeze) frame.Freeze();
                    loaded.Add(frame);
                }

                ApplyCustomSpriteFrames(loaded, identifier, delays);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static TimeSpan ReadGifFrameDelay(BitmapFrame frame)
        {
            try
            {
                if (frame.Metadata is BitmapMetadata metadata &&
                    metadata.GetQuery("/grctlext/Delay") is ushort hundredths && hundredths > 0)
                    return TimeSpan.FromMilliseconds(Math.Max(20.0, hundredths * 10.0));
            }
            catch
            {
                // Some decoders do not expose GIF timing metadata.
            }
            return TimeSpan.FromMilliseconds(100);
        }

        private void ApplyCustomSpriteFrames(IEnumerable<BitmapSource> frames, string identifier,
            IEnumerable<TimeSpan>? frameDelays = null)
        {
            _customSpriteFrames.Clear();
            _customSpriteFrames.AddRange(frames);
            _customSpriteFrameDelays.Clear();
            if (frameDelays != null) _customSpriteFrameDelays.AddRange(frameDelays);
            while (_customSpriteFrameDelays.Count < _customSpriteFrames.Count)
                _customSpriteFrameDelays.Add(TimeSpan.FromMilliseconds(100));
            _customSpriteFrame = 0;
            _customSpriteNextFrameAt = DateTime.UtcNow + GetCurrentSpriteFrameDuration();
            _customSpriteX = -1;
            _customSpriteY = -1;
            CustomSpritePath = identifier;
            InvalidateVisual();
        }

        private static IReadOnlyList<string> FindPngSequence(string selectedPath)
        {
            const int maxFrames = 300;
            string? directory = Path.GetDirectoryName(selectedPath);
            string stem = Path.GetFileNameWithoutExtension(selectedPath);
            Match selectedMatch = Regex.Match(stem, @"^(.*?)(\d+)$", RegexOptions.CultureInvariant);
            if (directory == null || !selectedMatch.Success ||
                !int.TryParse(selectedMatch.Groups[2].Value, out int selectedNumber))
                return new[] { selectedPath };

            string prefix = selectedMatch.Groups[1].Value;
            int digitCount = selectedMatch.Groups[2].Value.Length;
            var numberedFiles = new Dictionary<int, string>();

            foreach (string candidate in Directory.EnumerateFiles(directory, "*.png"))
            {
                string candidateStem = Path.GetFileNameWithoutExtension(candidate);
                Match match = Regex.Match(candidateStem, @"^(.*?)(\d+)$", RegexOptions.CultureInvariant);
                if (!match.Success || match.Groups[2].Value.Length != digitCount ||
                    !match.Groups[1].Value.Equals(prefix, StringComparison.OrdinalIgnoreCase) ||
                    !int.TryParse(match.Groups[2].Value, out int number))
                    continue;
                numberedFiles.TryAdd(number, candidate);
            }

            if (!numberedFiles.ContainsKey(selectedNumber)) return new[] { selectedPath };

            int first = selectedNumber;
            while (numberedFiles.ContainsKey(first - 1)) first--;

            var result = new List<string>();
            for (int number = first; result.Count < maxFrames && numberedFiles.TryGetValue(number, out string? file); number++)
                result.Add(file);
            return result.Count > 0 ? result : new[] { selectedPath };
        }

        private void RenderCustomSpriteWanderer(DrawingContext dc, double width, double height)
        {
            if (_customSpriteFrames.Count == 0) return;

            AdvanceCustomSpriteFrame();
            BitmapSource frame = _customSpriteFrames[_customSpriteFrame % _customSpriteFrames.Count];
            double size = Math.Clamp(Math.Min(width, height) * (CustomSpriteSizePercent / 100.0), 40.0, 220.0);
            double aspect = frame.PixelHeight > 0 ? frame.PixelWidth / (double)frame.PixelHeight : 1.0;
            double drawW = aspect >= 1.0 ? size : size * aspect;
            double drawH = aspect >= 1.0 ? size / aspect : size;
            double halfW = drawW / 2.0;
            double halfH = drawH / 2.0;

            if (_customSpriteX < 0 || _customSpriteY < 0)
            {
                _customSpriteX = width * 0.5;
                _customSpriteY = height * 0.5;
            }

            double bass = (_barHeights[0] + _barHeights[1] + _barHeights[2] + _barHeights[3]) / 4.0;
            double motion = Math.Clamp(CustomSpriteSpeed, 0.01, 25.0) * (1.0 + bass * 1.8);
            _customSpriteX += _customSpriteVx * motion;
            _customSpriteY += _customSpriteVy * motion;

            if (_customSpriteX >= width - halfW) { _customSpriteX = width - halfW; _customSpriteVx = -Math.Abs(_customSpriteVx); }
            if (_customSpriteX <= halfW) { _customSpriteX = halfW; _customSpriteVx = Math.Abs(_customSpriteVx); }
            if (_customSpriteY >= height - halfH) { _customSpriteY = height - halfH; _customSpriteVy = -Math.Abs(_customSpriteVy); }
            if (_customSpriteY <= halfH) { _customSpriteY = halfH; _customSpriteVy = Math.Abs(_customSpriteVy); }

            double bob = Math.Sin(_phase * 1.8) * Math.Min(7.0, size * 0.04);
            dc.PushOpacity(Math.Clamp(CustomSpriteOpacityPercent / 100.0, 0.0, 1.0));
            dc.DrawImage(frame, new Rect(_customSpriteX - halfW, _customSpriteY - halfH + bob, drawW, drawH));
            dc.Pop();
        }

        private TimeSpan GetCurrentSpriteFrameDuration()
        {
            double speed = Math.Clamp(CustomSpritePlaybackSpeed, 0.01, 25.0);
            TimeSpan original = _customSpriteFrameDelays.Count > 0
                ? _customSpriteFrameDelays[_customSpriteFrame % _customSpriteFrameDelays.Count]
                : TimeSpan.FromMilliseconds(100);
            return TimeSpan.FromMilliseconds(Math.Max(1.0, original.TotalMilliseconds / speed));
        }

        private void AdvanceCustomSpriteFrame()
        {
            if (_customSpriteFrames.Count <= 1) return;
            DateTime now = DateTime.UtcNow;
            if (_customSpriteNextFrameAt == DateTime.MinValue)
                _customSpriteNextFrameAt = now + GetCurrentSpriteFrameDuration();

            int safety = _customSpriteFrames.Count;
            while (now >= _customSpriteNextFrameAt && safety-- > 0)
            {
                _customSpriteFrame = (_customSpriteFrame + 1) % _customSpriteFrames.Count;
                _customSpriteNextFrameAt += GetCurrentSpriteFrameDuration();
            }
        }

        // Style 1: 🌈 Spectrum Bars (Modern Rainbow Glow)
        private void RenderBars(DrawingContext dc, double width, double height)
        {
            double slotWidth = width / BarCount;
            double barWidth = slotWidth * Math.Clamp(BarWidthPercent / 100.0, 0.15, 1.0);
            double minBarHeight = 4.0;

            for (int i = 0; i < BarCount; i++)
            {
                double val = Math.Clamp(_barHeights[i], 0.0, 1.0);
                double boosted = Math.Pow(val, 0.70) * 1.35;
                double barH = Math.Clamp(boosted * height * 0.98, minBarHeight, height * 0.98);
                double x = i * slotWidth + (slotWidth - barWidth) / 2.0;
                double y = height - barH;

                Brush brush = GetBarBrush(i, BarCount);
                var rect = new Rect(x, y, barWidth, barH);
                dc.DrawRoundedRectangle(brush, null, rect, barWidth / 2, barWidth / 2);
            }
        }

        // Style 2: ✨ Mirror Spectrum (สะท้อนคู่กึ่งกลาง พุ่งสุดขอบบนล่าง)
        private void RenderMirrorSpectrum(DrawingContext dc, double width, double height)
        {
            double midY = height / 2.0;
            double slotWidth = width / BarCount;
            double barWidth = slotWidth * Math.Clamp(BarWidthPercent / 100.0, 0.15, 1.0);

            for (int i = 0; i < BarCount; i++)
            {
                // Dynamic power curve expansion: makes medium & loud signals punch high toward top and bottom!
                double val = Math.Clamp(_barHeights[i], 0.0, 1.0);
                double boosted = Math.Pow(val, 0.65) * 1.55;
                double halfH = Math.Clamp(boosted * midY, 4.0, midY * 0.98);
                double x = i * slotWidth + (slotWidth - barWidth) / 2.0;
                double topY = midY - halfH;
                double totalH = halfH * 2.0;

                Brush brush = GetBarBrush(i, BarCount);
                var rect = new Rect(x, topY, barWidth, totalH);
                dc.DrawRoundedRectangle(brush, null, rect, barWidth / 2, barWidth / 2);
            }
        }

        // Style 3: 🚀 Rainbow Peak Spectrum (แท่งสีรุ้งพุ่งทางเดียว จากล่างขึ้นบน ไม่ Mirror) (Requirement 3)
        private void RenderRainbowPeakSpectrum(DrawingContext dc, double width, double height)
        {
            double slotWidth = width / BarCount;
            double barWidth = slotWidth * Math.Clamp(BarWidthPercent / 100.0, 0.15, 1.0);

            for (int i = 0; i < BarCount; i++)
            {
                // Dynamic power curve expansion: single directional jump from bottom up to near ceiling!
                double val = Math.Clamp(_barHeights[i], 0.0, 1.0);
                double boosted = Math.Pow(val, 0.65) * 1.55;
                double barH = Math.Clamp(boosted * height * 0.96, 4.0, height * 0.98);
                double x = i * slotWidth + (slotWidth - barWidth) / 2.0;
                double y = height - barH;

                Brush brush = GetBarBrush(i, BarCount, 0.92);
                var rect = new Rect(x, y, barWidth, barH);
                dc.DrawRoundedRectangle(brush, null, rect, barWidth / 2, barWidth / 2);
            }
        }

        // Style 4: ⚡ Dual-Edge Spectrum (สีรุ้งประกบ บนลงล่าง & ล่างขึ้นบน ไม่ Mirror จากตรงกลาง) (Requirement 4)
        private void RenderDualEdgeSpectrum(DrawingContext dc, double width, double height)
        {
            double maxHalfH = height * 0.48; // Each edge extends up to 48% towards center
            double slotWidth = width / BarCount;
            double barWidth = slotWidth * Math.Clamp(BarWidthPercent / 100.0, 0.15, 1.0);

            for (int i = 0; i < BarCount; i++)
            {
                double val = Math.Clamp(_barHeights[i], 0.0, 1.0);
                double boosted = Math.Pow(val, 0.65) * 1.55;
                double edgeH = Math.Clamp(boosted * maxHalfH, 4.0, maxHalfH);
                double x = i * slotWidth + (slotWidth - barWidth) / 2.0;

                Brush brush = GetBarBrush(i, BarCount, 0.92);

                // 1. Top bar: anchored at ceiling (y = 0) and shooting downward
                var topRect = new Rect(x, 0, barWidth, edgeH);
                dc.DrawRoundedRectangle(brush, null, topRect, barWidth / 2, barWidth / 2);

                // 2. Bottom bar: anchored at floor (y = height - edgeH) and shooting upward
                var botRect = new Rect(x, height - edgeH, barWidth, edgeH);
                dc.DrawRoundedRectangle(brush, null, botRect, barWidth / 2, barWidth / 2);
            }
        }

        // Style 5: 🐢 Kawaii Neon Turtle (เต่าทะเลนีออน อัปเกรดพรีเมียม) (Requirement 5)
        private void RenderSwimmingTurtle(DrawingContext dc, double width, double height)
        {
            double baseScale = Math.Min(width / 600.0, height / 280.0);
            baseScale = Math.Clamp(baseScale, 0.40, 1.25);

            double marginX = Math.Min(60 * baseScale, width * 0.18);
            double marginY = Math.Min(40 * baseScale, height * 0.22);
            if (marginX < 10) marginX = 10;
            if (marginY < 10) marginY = 10;

            // Initialize position
            if (_turtleX < 0 || _turtleY < 0)
            {
                _turtleX = width * 0.5;
                _turtleY = height * 0.5;
            }
            else
            {
                _turtleX = Math.Clamp(_turtleX, marginX, Math.Max(marginX, width - marginX));
                _turtleY = Math.Clamp(_turtleY, marginY, Math.Max(marginY, height - marginY));
            }

            // Audio Beat intensity (bass frequencies 0..4)
            double bass = (_barHeights[0] + _barHeights[1] + _barHeights[2] + _barHeights[3]) / 4.0;
            double speedMod = 1.0 + (bass * 2.2);

            // Move turtle
            double animSpd = Math.Clamp(AnimSpeed, 0.05, 3.0);
            _turtleX += _turtleVx * speedMod * animSpd;
            _turtleY += _turtleVy * speedMod * animSpd;

            if (_turtleX > width - marginX)
            {
                _turtleX = width - marginX;
                _turtleVx = -Math.Abs(_turtleVx);
            }
            else if (_turtleX < marginX)
            {
                _turtleX = marginX;
                _turtleVx = Math.Abs(_turtleVx);
            }

            if (_turtleY > height - marginY)
            {
                _turtleY = height - marginY;
                _turtleVy = -Math.Abs(_turtleVy);
            }
            else if (_turtleY < marginY)
            {
                _turtleY = marginY;
                _turtleVy = Math.Abs(_turtleVy);
            }

            // Heading angle
            double angleDeg = Math.Atan2(_turtleVy, _turtleVx) * (180.0 / Math.PI);

            // 1. Shimmering Underwater Caustic Light Rays
            for (int ray = 0; ray < 4; ray++)
            {
                double rayX = (width * 0.25 * ray + Math.Sin(_phase * 0.6 + ray) * 40 * baseScale) % width;
                var rayBrush = new LinearGradientBrush(
                    Color.FromArgb((byte)(30 + bass * 40), 0, 240, 255),
                    Color.FromArgb(0, 0, 240, 255),
                    new Point(0, 0), new Point(0.4, 1.0));
                rayBrush.Freeze();
                var rayGeo = new StreamGeometry();
                using (var ctx = rayGeo.Open())
                {
                    ctx.BeginFigure(new Point(rayX, 0), true, true);
                    ctx.LineTo(new Point(rayX + 35 * baseScale, 0), false, false);
                    ctx.LineTo(new Point(rayX + 90 * baseScale, height), false, false);
                    ctx.LineTo(new Point(rayX + 30 * baseScale, height), false, false);
                }
                rayGeo.Freeze();
                dc.DrawGeometry(rayBrush, null, rayGeo);
            }

            // 2. Trailing Magical Bioluminescent Neon Bubbles
            for (int b = 0; b < 12; b++)
            {
                double bx = (_turtleX - Math.Cos(angleDeg * Math.PI / 180.0) * (20 + b * 14 * baseScale) + Math.Sin(_phase * 2.0 + b) * 8 * baseScale);
                double by = (_turtleY - Math.Sin(angleDeg * Math.PI / 180.0) * (20 + b * 14 * baseScale) - (Math.Sin(_phase * 1.5 + b) * 10 * baseScale));
                double bubbleR = (2.5 + (b % 3) * 1.8 + bass * 2.5) * baseScale;
                var bubbleBrush = new RadialGradientBrush(
                    Color.FromArgb(160, 200, 255, 255),
                    Color.FromArgb(40, 0, 230, 255));
                bubbleBrush.Freeze();
                var bubblePen = new Pen(new SolidColorBrush(Color.FromArgb(180, 220, 255, 255)), 1.0 * baseScale);
                bubblePen.Freeze();
                dc.DrawEllipse(bubbleBrush, bubblePen, new Point(bx, by), bubbleR, bubbleR);
                dc.DrawEllipse(Brushes.White, null, new Point(bx - bubbleR * 0.35, by - bubbleR * 0.35), bubbleR * 0.3, bubbleR * 0.3);
            }

            // 3. Draw Mommy Turtle
            DrawKawaiiTurtleUnit(dc, _turtleX, _turtleY, angleDeg, 1.05 * baseScale, bass);

            // 4. Baby Turtle swimming cutely behind
            double lagDist = 58 * baseScale;
            double headingRad = angleDeg * (Math.PI / 180.0);
            double babyX = _turtleX - Math.Cos(headingRad) * lagDist;
            double babyY = _turtleY - Math.Sin(headingRad) * lagDist;
            DrawKawaiiTurtleUnit(dc, babyX, babyY, angleDeg + Math.Sin(_phase * 3.5) * 14, 0.58 * baseScale, bass);

            // 5. Soft Bottom Glow Spectrum Shelf
            double miniH = height * 0.20;
            double barW = width / BarCount;
            for (int i = 0; i < BarCount; i++)
            {
                double h = Math.Max(2, _barHeights[i] * miniH);
                var b = GetBarBrush(i, BarCount, 0.45);
                dc.DrawRoundedRectangle(b, null, new Rect(i * barW, height - h, barW * 0.8, h), 2, 2);
            }
        }

        private void DrawKawaiiTurtleUnit(DrawingContext dc, double x, double y, double angleDeg, double scale, double bass)
        {
            var transform = new TransformGroup();
            transform.Children.Add(new RotateTransform(angleDeg, 0, 0));
            transform.Children.Add(new TranslateTransform(x, y));
            dc.PushTransform(transform);

            // Paddling oscillation
            double paddleAngle = Math.Sin(_phase * 4.8 * (1.0 + bass * 1.4)) * 28.0;

            // Skin & Shell Brushes
            var skinBrush = new LinearGradientBrush(
                Color.FromRgb(46, 204, 113),
                Color.FromRgb(0, 180, 216),
                new Point(0, 0), new Point(1, 1));
            skinBrush.Freeze();

            var rimPen = new Pen(new SolidColorBrush(Color.FromArgb(220, 255, 255, 255)), 1.8 * scale);
            rimPen.Freeze();

            // 1. Front Hydrofoil Flippers (Curved natural sea-turtle fins)
            // Left front
            dc.PushTransform(new RotateTransform(-paddleAngle, -8 * scale, -18 * scale));
            var leftFlipper = new StreamGeometry();
            using (var ctx = leftFlipper.Open())
            {
                ctx.BeginFigure(new Point(-8 * scale, -14 * scale), true, true);
                ctx.BezierTo(new Point(10 * scale, -32 * scale), new Point(28 * scale, -42 * scale), new Point(36 * scale, -30 * scale), true, false);
                ctx.BezierTo(new Point(28 * scale, -22 * scale), new Point(12 * scale, -16 * scale), new Point(-8 * scale, -14 * scale), true, false);
            }
            leftFlipper.Freeze();
            dc.DrawGeometry(skinBrush, rimPen, leftFlipper);
            dc.Pop();

            // Right front
            dc.PushTransform(new RotateTransform(paddleAngle, -8 * scale, 18 * scale));
            var rightFlipper = new StreamGeometry();
            using (var ctx = rightFlipper.Open())
            {
                ctx.BeginFigure(new Point(-8 * scale, 14 * scale), true, true);
                ctx.BezierTo(new Point(10 * scale, 32 * scale), new Point(28 * scale, 42 * scale), new Point(36 * scale, 30 * scale), true, false);
                ctx.BezierTo(new Point(28 * scale, 22 * scale), new Point(12 * scale, 16 * scale), new Point(-8 * scale, 14 * scale), true, false);
            }
            rightFlipper.Freeze();
            dc.DrawGeometry(skinBrush, rimPen, rightFlipper);
            dc.Pop();

            // 2. Rear Steering Flippers
            dc.DrawEllipse(skinBrush, rimPen, new Point(-26 * scale, -16 * scale), 12 * scale, 6 * scale);
            dc.DrawEllipse(skinBrush, rimPen, new Point(-26 * scale, 16 * scale), 12 * scale, 6 * scale);

            // 3. Cute Tail
            dc.DrawEllipse(skinBrush, null, new Point(-33 * scale, 0), 8 * scale, 4 * scale);

            // 4. Kawaii Head with Blushing Cheeks & Big Glossy Eyes
            dc.DrawEllipse(skinBrush, rimPen, new Point(34 * scale, 0), 16 * scale, 12 * scale);

            // Cute Pink Cheeks
            var blushBrush = new RadialGradientBrush(Color.FromArgb(130, 255, 130, 160), Color.FromArgb(0, 255, 130, 160));
            blushBrush.Freeze();
            dc.DrawEllipse(blushBrush, null, new Point(32 * scale, -8 * scale), 5 * scale, 4 * scale);
            dc.DrawEllipse(blushBrush, null, new Point(32 * scale, 8 * scale), 5 * scale, 4 * scale);

            // Anime Glossy Eyes
            // Left eye
            dc.DrawEllipse(new SolidColorBrush(Color.FromRgb(15, 23, 42)), null, new Point(36 * scale, -6 * scale), 4.5 * scale, 4.5 * scale);
            dc.DrawEllipse(new SolidColorBrush(Color.FromRgb(0, 229, 255)), null, new Point(36.5 * scale, -6 * scale), 3.0 * scale, 3.0 * scale);
            dc.DrawEllipse(Brushes.White, null, new Point(35.5 * scale, -7 * scale), 1.6 * scale, 1.6 * scale);
            dc.DrawEllipse(Brushes.White, null, new Point(37.5 * scale, -5 * scale), 0.8 * scale, 0.8 * scale);

            // Right eye
            dc.DrawEllipse(new SolidColorBrush(Color.FromRgb(15, 23, 42)), null, new Point(36 * scale, 6 * scale), 4.5 * scale, 4.5 * scale);
            dc.DrawEllipse(new SolidColorBrush(Color.FromRgb(0, 229, 255)), null, new Point(36.5 * scale, 6 * scale), 3.0 * scale, 3.0 * scale);
            dc.DrawEllipse(Brushes.White, null, new Point(35.5 * scale, 5 * scale), 1.6 * scale, 1.6 * scale);
            dc.DrawEllipse(Brushes.White, null, new Point(37.5 * scale, 7 * scale), 0.8 * scale, 0.8 * scale);

            // Cute Gentle Smile
            var smilePen = new Pen(new SolidColorBrush(Color.FromRgb(10, 80, 60)), 1.2 * scale);
            smilePen.Freeze();
            var smileGeo = new StreamGeometry();
            using (var ctx = smileGeo.Open())
            {
                ctx.BeginFigure(new Point(43 * scale, -3 * scale), false, false);
                ctx.QuadraticBezierTo(new Point(46 * scale, 0), new Point(43 * scale, 3 * scale), true, false);
            }
            smileGeo.Freeze();
            dc.DrawGeometry(null, smilePen, smileGeo);

            // 5. Glowing Translucent Rainbow Shell
            Brush shellBrush = GetBarBrush((int)(_phase * 3.5) % BarCount, BarCount, 0.95);
            var shellBorderPen = new Pen(new SolidColorBrush(Color.FromArgb(240, 255, 255, 255)), 2.5 * scale);
            shellBorderPen.Freeze();
            dc.DrawEllipse(shellBrush, shellBorderPen, new Point(0, 0), 32 * scale, 24 * scale);

            // Pulsing Neon Shell Scutes (Hexagonal Mosaic)
            double scutePulse = (1.0 + bass * 0.35);
            var scutePen = new Pen(new SolidColorBrush(Color.FromArgb(200, 255, 255, 255)), 1.4 * scale);
            scutePen.Freeze();
            dc.DrawEllipse(null, scutePen, new Point(-10 * scale, 0), 8 * scale * scutePulse, 7 * scale * scutePulse);
            dc.DrawEllipse(null, scutePen, new Point(10 * scale, 0), 8 * scale * scutePulse, 7 * scale * scutePulse);
            dc.DrawEllipse(null, scutePen, new Point(0, -9 * scale), 6 * scale * scutePulse, 5 * scale * scutePulse);
            dc.DrawEllipse(null, scutePen, new Point(0, 9 * scale), 6 * scale * scutePulse, 5 * scale * scutePulse);
            dc.DrawEllipse(null, scutePen, new Point(0, 0), 5 * scale * scutePulse, 5 * scale * scutePulse);

            dc.Pop(); // Restore transform
        }
    }
}
