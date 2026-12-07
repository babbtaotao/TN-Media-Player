using System;
using System.Collections.Generic;
using System.Linq;

namespace TNMediaPlayer.Services
{
    public class EqualizerPreset
    {
        public string NameEn { get; set; } = string.Empty;
        public string NameTh { get; set; } = string.Empty;
        public string Name => LocalizationService.Instance.IsThai ? NameTh : NameEn;
        public string Emoji { get; set; } = "🎵";
        public string DisplayName => $"{Emoji} {Name}";
        public double[] Gains { get; set; } = new double[10];

        public EqualizerPreset(string nameEn, string nameTh, string emoji, params double[] gains)
        {
            NameEn = nameEn;
            NameTh = nameTh;
            Emoji = emoji;
            Gains = gains.Length == 10 ? gains : new double[10];
        }
    }

    public class EqualizerService
    {
        private static readonly Lazy<EqualizerService> _instance = new(() => new EqualizerService());
        public static EqualizerService Instance => _instance.Value;

        public static readonly string[] BandFrequencies = new[]
        {
            "32 Hz", "64 Hz", "125 Hz", "250 Hz", "500 Hz",
            "1 kHz", "2 kHz", "4 kHz", "8 kHz", "16 kHz"
        };

        public static readonly float[] BandFrequenciesHz = new float[]
        {
            32f, 64f, 125f, 250f, 500f, 1000f, 2000f, 4000f, 8000f, 16000f
        };

        public List<EqualizerPreset> Presets { get; } = new();

        private EqualizerPreset _currentPreset;
        public EqualizerPreset CurrentPreset
        {
            get => _currentPreset;
            set
            {
                if (_currentPreset != value && value != null)
                {
                    _currentPreset = value;
                    Array.Copy(value.Gains, _currentGains, 10);
                    PresetChanged?.Invoke(this, _currentPreset);
                }
            }
        }

        private readonly double[] _currentGains = new double[10];
        public double[] CurrentGains => _currentGains;

        public event EventHandler<EqualizerPreset>? PresetChanged;
        public event EventHandler? GainsChanged;

        private EqualizerService()
        {
            Presets.Add(new EqualizerPreset("Flat", "Flat (ปกติ)", "🎵", 0, 0, 0, 0, 0, 0, 0, 0, 0, 0));
            Presets.Add(new EqualizerPreset("Pop", "Pop (ป็อป)", "🎤", 1.5, 2.5, 4.0, 3.0, 1.0, -1.0, 1.5, 3.0, 3.5, 2.5));
            Presets.Add(new EqualizerPreset("Rock", "Rock (ร็อค)", "🎸", 5.5, 4.0, -0.5, -2.5, 1.0, 3.0, 5.0, 6.0, 5.5, 4.5));
            Presets.Add(new EqualizerPreset("Jazz", "Jazz (แจ๊ส)", "🎷", 3.5, 2.5, 1.0, 1.5, -1.5, -1.5, 0.0, 2.0, 3.5, 4.0));
            Presets.Add(new EqualizerPreset("Classical", "Classical (คลาสสิก)", "🎻", 4.5, 3.5, 2.5, 2.0, -1.5, -1.5, 0.0, 2.0, 3.0, 3.5));
            Presets.Add(new EqualizerPreset("Dance / EDM", "Dance / EDM", "🪩", 6.5, 5.5, 3.0, 0.5, 2.0, 3.5, 4.5, 5.0, 4.0, 2.0));
            Presets.Add(new EqualizerPreset("Techno", "Techno (เทคโน)", "⚡", 6.0, 5.0, 2.0, 0.0, -2.0, 2.0, 4.5, 5.5, 5.0, 3.5));
            Presets.Add(new EqualizerPreset("Bass Boost", "Bass Boost (เบสหนัก)", "🔊", 8.0, 7.0, 5.0, 3.0, 1.5, 0.0, 0.0, 0.0, 0.0, 0.0));
            Presets.Add(new EqualizerPreset("Treble Boost", "Treble Boost (แหลมใส)", "✨", 0.0, 0.0, 0.0, 0.0, 0.0, 1.5, 3.5, 5.5, 7.0, 8.0));
            Presets.Add(new EqualizerPreset("Vocal Boost", "Vocal Boost (เน้นเสียงร้อง)", "🗣️", -2.0, -2.5, -1.0, 2.5, 5.0, 5.5, 4.0, 2.0, 0.0, -2.0));
            Presets.Add(new EqualizerPreset("Acoustic", "Acoustic (อะคูสติก)", "🪕", 3.5, 3.0, 2.0, 1.0, 1.5, 2.5, 3.5, 4.0, 3.5, 3.0));
            Presets.Add(new EqualizerPreset("Party / Club", "Party / Club (ปาร์ตี้)", "🎉", 5.5, 5.0, 3.5, 2.0, 2.0, 3.0, 4.0, 4.5, 4.0, 3.5));

            _currentPreset = Presets[0];
            Array.Copy(_currentPreset.Gains, _currentGains, 10);
        }

        public void SetBandGain(int bandIndex, double gainDb)
        {
            if (bandIndex < 0 || bandIndex >= 10) return;
            _currentGains[bandIndex] = Math.Clamp(gainDb, -12.0, 12.0);
            GainsChanged?.Invoke(this, EventArgs.Empty);
        }

        public void SetPreset(string presetName)
        {
            var found = Presets.FirstOrDefault(p => p.NameEn.StartsWith(presetName, StringComparison.OrdinalIgnoreCase) ||
                                                    p.NameTh.StartsWith(presetName, StringComparison.OrdinalIgnoreCase) ||
                                                    p.NameEn.Contains(presetName, StringComparison.OrdinalIgnoreCase) ||
                                                    p.NameTh.Contains(presetName, StringComparison.OrdinalIgnoreCase));
            if (found != null)
            {
                CurrentPreset = found;
            }
        }

        public EqualizerPreset CyclePreset()
        {
            int idx = Presets.IndexOf(_currentPreset);
            int nextIdx = (idx + 1) % Presets.Count;
            CurrentPreset = Presets[nextIdx];
            return CurrentPreset;
        }

        /// <summary>
        /// Applies the current 10-band EQ gains smoothly to 36 spectrum visualizer bands.
        /// </summary>
        public void ApplyEqualizerCurve(double[] spectrumBands)
        {
            if (spectrumBands == null || spectrumBands.Length == 0) return;

            int n = spectrumBands.Length;
            for (int i = 0; i < n; i++)
            {
                // Map band index (0..n-1) to 10 EQ bands (0..9)
                double pos = (i / (double)(n - 1)) * 9.0;
                int leftIdx = (int)Math.Floor(pos);
                int rightIdx = Math.Min(9, leftIdx + 1);
                double t = pos - leftIdx;

                double gainDb = _currentGains[leftIdx] * (1.0 - t) + _currentGains[rightIdx] * t;
                double multiplier = Math.Pow(10.0, gainDb / 24.0); // Smooth scaling
                spectrumBands[i] = Math.Clamp(spectrumBands[i] * multiplier, 0.0, 1.0);
            }
        }
    }
}
