using System;
using System.Threading;
using System.Threading.Tasks;
using NAudio.CoreAudioApi;
using NAudio.Dsp;
using NAudio.Wave;

namespace TNMediaPlayer.Services
{
    /// <summary>
    /// Captures the default Windows playback endpoint and publishes a real-time FFT spectrum.
    /// MediaElement does not expose PCM samples, so WASAPI loopback is used for visualization.
    /// </summary>
    public sealed class AudioSpectrumService : IDisposable
    {
        public static AudioSpectrumService Instance { get; } = new();

        public const int BandCount = 36;
        private const int FftLength = 2048;
        private static readonly Guid IeeeFloatSubFormat = new("00000003-0000-0010-8000-00aa00389b71");
        private readonly Complex[] _fftBuffer = new Complex[FftLength];
        private int _fftPosition;
        private WasapiLoopbackCapture? _capture;
        private WaveFormat? _format;
        private readonly object _stateLock = new();
        private long _lastDataUtcTicks;
        private int _restartScheduled;

        public event Action<double[]>? SpectrumAvailable;
        public bool IsRunning
        {
            get { lock (_stateLock) return _capture != null; }
        }

        private AudioSpectrumService() { }

        public void Start()
        {
            lock (_stateLock)
            {
                if (_capture != null) return;

                try
                {
                    _capture = new WasapiLoopbackCapture();
                    _format = _capture.WaveFormat;
                    _capture.DataAvailable += Capture_DataAvailable;
                    _capture.RecordingStopped += Capture_RecordingStopped;
                    Interlocked.Exchange(ref _lastDataUtcTicks, DateTime.UtcNow.Ticks);
                    _capture.StartRecording();
                }
                catch
                {
                    var failedCapture = _capture;
                    _capture = null;
                    _format = null;
                    failedCapture?.Dispose();
                    throw;
                }
            }
        }

        public void Stop()
        {
            WasapiLoopbackCapture? capture;
            lock (_stateLock)
            {
                capture = _capture;
                _capture = null;
                _format = null;
                _fftPosition = 0;
            }
            if (capture == null) return;

            capture.DataAvailable -= Capture_DataAvailable;
            capture.RecordingStopped -= Capture_RecordingStopped;
            try { capture.StopRecording(); } catch { }
            capture.Dispose();
        }

        private void Capture_RecordingStopped(object? sender, StoppedEventArgs e)
        {
            // A loopback capture can stop without reporting an exception (for example after
            // an endpoint sleep or device-format change). Treat every unexpected stop as
            // recoverable. An intentional Stop() unsubscribes this handler first.
            Stop();
            ScheduleRestart();
        }

        private void ScheduleRestart()
        {
            if (Interlocked.Exchange(ref _restartScheduled, 1) != 0) return;

            _ = Task.Run(async () =>
            {
                await Task.Delay(1200).ConfigureAwait(false);
                try { Start(); } catch { }
                finally { Interlocked.Exchange(ref _restartScheduled, 0); }
            });
        }

        /// <summary>
        /// Restarts a capture that still exists but has silently stopped delivering data.
        /// Call this only while audio is expected to be playing.
        /// </summary>
        public bool EnsureHealthy(TimeSpan staleAfter)
        {
            long ticks = Interlocked.Read(ref _lastDataUtcTicks);
            bool stale = ticks <= 0 || DateTime.UtcNow - new DateTime(ticks, DateTimeKind.Utc) >= staleAfter;
            if (IsRunning && !stale) return false;

            Stop();
            Start();
            return true;
        }

        private void Capture_DataAvailable(object? sender, WaveInEventArgs e)
        {
            var format = _format;
            if (format == null || e.BytesRecorded <= 0) return;
            Interlocked.Exchange(ref _lastDataUtcTicks, DateTime.UtcNow.Ticks);

            int bytesPerSample = format.BitsPerSample / 8;
            int frameSize = bytesPerSample * format.Channels;
            if (bytesPerSample <= 0 || frameSize <= 0) return;

            for (int offset = 0; offset + frameSize <= e.BytesRecorded; offset += frameSize)
            {
                double mono = 0;
                for (int channel = 0; channel < format.Channels; channel++)
                    mono += ReadSample(e.Buffer, offset + channel * bytesPerSample, format);
                mono /= format.Channels;

                double window = FastFourierTransform.HammingWindow(_fftPosition, FftLength);
                _fftBuffer[_fftPosition].X = (float)(mono * window);
                _fftBuffer[_fftPosition].Y = 0;
                _fftPosition++;

                if (_fftPosition == FftLength)
                {
                    PublishSpectrum(format.SampleRate);
                    _fftPosition = 0;
                }
            }
        }

        private static double ReadSample(byte[] buffer, int offset, WaveFormat format)
        {
            bool isFloat = format.Encoding == WaveFormatEncoding.IeeeFloat ||
                (format is WaveFormatExtensible extensible && extensible.SubFormat == IeeeFloatSubFormat);
            if (isFloat && format.BitsPerSample == 32)
                return BitConverter.ToSingle(buffer, offset);

            return format.BitsPerSample switch
            {
                16 => BitConverter.ToInt16(buffer, offset) / 32768.0,
                24 => ReadInt24(buffer, offset) / 8388608.0,
                32 => BitConverter.ToInt32(buffer, offset) / 2147483648.0,
                _ => 0
            };
        }

        private static int ReadInt24(byte[] buffer, int offset)
        {
            int value = buffer[offset] | (buffer[offset + 1] << 8) | (buffer[offset + 2] << 16);
            return (value & 0x800000) != 0 ? value | unchecked((int)0xFF000000) : value;
        }

        private void PublishSpectrum(int sampleRate)
        {
            FastFourierTransform.FFT(true, 11, _fftBuffer);
            var bands = new double[BandCount];
            const double minFrequency = 45;
            double maxFrequency = Math.Min(18000, sampleRate / 2.0);

            for (int band = 0; band < BandCount; band++)
            {
                double f0 = minFrequency * Math.Pow(maxFrequency / minFrequency, band / (double)BandCount);
                double f1 = minFrequency * Math.Pow(maxFrequency / minFrequency, (band + 1) / (double)BandCount);
                int firstBin = Math.Max(1, (int)(f0 * FftLength / sampleRate));
                int lastBin = Math.Min(FftLength / 2 - 1, Math.Max(firstBin, (int)(f1 * FftLength / sampleRate)));
                double peak = 0;

                for (int bin = firstBin; bin <= lastBin; bin++)
                {
                    double magnitude = Math.Sqrt(
                        _fftBuffer[bin].X * _fftBuffer[bin].X +
                        _fftBuffer[bin].Y * _fftBuffer[bin].Y);
                    peak = Math.Max(peak, magnitude);
                }

                double db = 20 * Math.Log10(Math.Max(peak, 1e-7));
                bands[band] = Math.Clamp((db + 75) / 62, 0, 1);
            }

            SpectrumAvailable?.Invoke(bands);
        }

        public void Dispose() => Stop();
    }
}
