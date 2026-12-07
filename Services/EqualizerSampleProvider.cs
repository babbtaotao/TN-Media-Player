using System;
using NAudio.Wave;
using NAudio.Dsp;

namespace TNMediaPlayer.Services
{
    /// <summary>
    /// Real-time 10-band hardware-level DSP audio equalizer sample provider.
    /// Filters audio samples dynamically across 10 frequency bands for all audio channels.
    /// </summary>
    public class EqualizerSampleProvider : ISampleProvider
    {
        private readonly ISampleProvider _source;
        private readonly BiQuadFilter[,] _filters; // [10 bands, channels]
        private readonly float[] _bandFrequencies = EqualizerService.BandFrequenciesHz;
        private readonly int _channels;
        private readonly float _sampleRate;
        private readonly object _lock = new();
        private bool _isFlat = true;

        public WaveFormat WaveFormat => _source.WaveFormat;

        public EqualizerSampleProvider(ISampleProvider source)
        {
            _source = source ?? throw new ArgumentNullException(nameof(source));
            _channels = Math.Max(1, source.WaveFormat.Channels);
            _sampleRate = source.WaveFormat.SampleRate;
            _filters = new BiQuadFilter[10, _channels];

            for (int b = 0; b < 10; b++)
            {
                float freq = _bandFrequencies[b];
                // Nyquist safety: frequency must be below sampleRate / 2
                if (freq >= _sampleRate * 0.45f)
                {
                    freq = _sampleRate * 0.45f;
                }

                for (int ch = 0; ch < _channels; ch++)
                {
                    _filters[b, ch] = BiQuadFilter.PeakingEQ(_sampleRate, freq, 1.414f, 0f);
                }
            }

            UpdateGains(EqualizerService.Instance.CurrentGains);
        }

        public void UpdateGains(double[] gains)
        {
            if (gains == null || gains.Length < 10) return;

            lock (_lock)
            {
                bool flat = true;
                for (int b = 0; b < 10; b++)
                {
                    float g = (float)Math.Clamp(gains[b], -12.0, 12.0);
                    if (Math.Abs(g) > 0.05f) flat = false;

                    float freq = _bandFrequencies[b];
                    if (freq >= _sampleRate * 0.45f)
                    {
                        freq = _sampleRate * 0.45f;
                    }

                    for (int ch = 0; ch < _channels; ch++)
                    {
                        _filters[b, ch].SetPeakingEq(_sampleRate, freq, 1.414f, g);
                    }
                }
                _isFlat = flat;
            }
        }

        public int Read(float[] buffer, int offset, int count)
        {
            int samplesRead = _source.Read(buffer, offset, count);
            if (_isFlat || samplesRead <= 0) return samplesRead;

            lock (_lock)
            {
                for (int i = 0; i < samplesRead; i += _channels)
                {
                    for (int ch = 0; ch < _channels; ch++)
                    {
                        int index = offset + i + ch;
                        if (index >= buffer.Length) break;

                        float sample = buffer[index];
                        for (int b = 0; b < 10; b++)
                        {
                            sample = _filters[b, ch].Transform(sample);
                        }

                        // Soft-clip to prevent clipping distortion if user boosts multiple bands high
                        if (sample > 1.0f) sample = 1.0f;
                        else if (sample < -1.0f) sample = -1.0f;

                        buffer[index] = sample;
                    }
                }
            }

            return samplesRead;
        }
    }
}
