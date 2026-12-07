using System;
using NAudio.Wave;

namespace TNMediaPlayer.Services
{
    /// <summary>
    /// Slow automatic gain control for consistent perceived track volume, followed
    /// by a peak limiter. Gain rises gently and falls quickly to avoid audible pumping.
    /// </summary>
    public sealed class VolumeNormalizationSampleProvider : ISampleProvider
    {
        private readonly ISampleProvider _source;
        private float _currentGain = 1.0f;

        public WaveFormat WaveFormat => _source.WaveFormat;
        public bool Enabled { get; set; } = true;
        public float TargetRms { get; set; } = 0.18f;

        public VolumeNormalizationSampleProvider(ISampleProvider source)
        {
            _source = source ?? throw new ArgumentNullException(nameof(source));
        }

        public int Read(float[] buffer, int offset, int count)
        {
            int read = _source.Read(buffer, offset, count);
            if (!Enabled || read <= 0) return read;

            double sumSquares = 0;
            float peak = 0;
            for (int i = 0; i < read; i++)
            {
                float sample = buffer[offset + i];
                sumSquares += sample * sample;
                peak = Math.Max(peak, Math.Abs(sample));
            }

            float rms = (float)Math.Sqrt(sumSquares / read);
            float desiredGain = _currentGain;
            // Do not amplify silence or very quiet intros/background noise.
            if (rms > 0.008f)
            {
                desiredGain = Math.Clamp(TargetRms / rms, 0.40f, 3.0f);
                if (peak > 0.0001f) desiredGain = Math.Min(desiredGain, 0.96f / peak);
            }

            // Reduce excessive volume quickly; raise quiet material slowly.
            float smoothing = desiredGain < _currentGain ? 0.18f : 0.012f;
            _currentGain += (desiredGain - _currentGain) * smoothing;

            for (int i = 0; i < read; i++)
            {
                float sample = buffer[offset + i] * _currentGain;
                // Transparent safety limiter for occasional transients.
                if (sample > 0.98f) sample = 0.98f;
                else if (sample < -0.98f) sample = -0.98f;
                buffer[offset + i] = sample;
            }
            return read;
        }
    }
}
