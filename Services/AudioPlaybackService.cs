using System;
using System.IO;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using NAudio.CoreAudioApi;
using System.Threading;

namespace TNMediaPlayer.Services
{
    /// <summary>
    /// Audio-only playback engine using NAudio.
    /// Keeping audio outside WPF MediaElement completely avoids the MediaElement/layered-window
    /// deadlock and freeze that occurs when AllowsTransparency="True" is enabled.
    /// </summary>
    public sealed class AudioPlaybackService : IDisposable
    {
        public static AudioPlaybackService Instance { get; } = new();

        private WaveStream? _reader;
        private WaveOutEvent? _output;
        private EqualizerSampleProvider? _eqProvider;
        private VolumeNormalizationSampleProvider? _normalizationProvider;
        private VarispeedSampleProvider? _speedProvider;
        private FadeInOutSampleProvider? _fadeProvider;
        private WaveOutEvent? _fadingOutput;
        private WaveStream? _fadingReader;
        private Timer? _crossfadeCleanupTimer;
        private float _volume = 0.8f;
        private double _playbackSpeed = 1.0;
        private bool _manualStop;
        private bool _isVolumeNormalizationEnabled = true;
        private double _crossfadeDurationSeconds;
        private readonly object _deviceRecoverySync = new();
        private Timer? _deviceMonitorTimer;
        private Timer? _deviceRecoveryTimer;
        private bool _deviceRecoveryEnabled = true;
        private int _deviceRetrySeconds = 2;
        private int _deviceMaxRetryMinutes = 5;
        private DateTime _deviceRecoveryStartedUtc;
        private string? _currentFilePath;
        private string? _lastDefaultDeviceId;
        private TimeSpan _recoveryPosition;
        private bool _resumeAfterRecovery;
        private Exception? _lastDeviceError;
        private bool _isRecoveringDevice;
        private bool _disposed;

        public event Action? MediaEnded;
        public event Action<Exception>? MediaFailed;
        public event Action<string>? DeviceStatusChanged;

        public bool HasMedia => _reader != null;
        public bool IsPlaying => _output?.PlaybackState == PlaybackState.Playing;
        public bool IsRecoveringDevice => _isRecoveringDevice;
        public TimeSpan Duration => _reader?.TotalTime ?? TimeSpan.Zero;

        public bool IsVolumeNormalizationEnabled
        {
            get => _isVolumeNormalizationEnabled;
            set
            {
                _isVolumeNormalizationEnabled = value;
                if (_normalizationProvider != null) _normalizationProvider.Enabled = value;
            }
        }

        public double CrossfadeDurationSeconds
        {
            get => _crossfadeDurationSeconds;
            set => _crossfadeDurationSeconds = Math.Clamp(value, 0, 30);
        }

        public double PlaybackSpeed
        {
            get => _playbackSpeed;
            set
            {
                _playbackSpeed = Math.Clamp(value, 0.20, 4.0);
                if (_speedProvider != null)
                {
                    _speedProvider.PlaybackSpeed = (float)_playbackSpeed;
                }
            }
        }

        public TimeSpan Position
        {
            get => _reader?.CurrentTime ?? TimeSpan.Zero;
            set
            {
                if (_reader == null) return;
                TimeSpan clamped = value < TimeSpan.Zero ? TimeSpan.Zero :
                    value > _reader.TotalTime ? _reader.TotalTime : value;
                _reader.CurrentTime = clamped;
                _speedProvider?.Reset();
            }
        }

        public float Volume
        {
            get => _volume;
            set
            {
                _volume = Math.Clamp(value, 0, 1);
                if (_output != null) _output.Volume = _volume;
            }
        }

        private AudioPlaybackService()
        {
            EqualizerService.Instance.GainsChanged += (s, e) => _eqProvider?.UpdateGains(EqualizerService.Instance.CurrentGains);
            EqualizerService.Instance.PresetChanged += (s, p) => _eqProvider?.UpdateGains(p.Gains);
        }

        public void ConfigureDeviceRecovery(bool enabled, int retrySeconds, int maxRetryMinutes)
        {
            _deviceRecoveryEnabled = enabled;
            _deviceRetrySeconds = Math.Clamp(retrySeconds, 1, 10);
            _deviceMaxRetryMinutes = Math.Clamp(maxRetryMinutes, 0, 1440);
            _deviceMonitorTimer?.Dispose();
            _deviceMonitorTimer = null;
            if (!enabled)
            {
                CancelDeviceRecovery();
                DeviceStatusChanged?.Invoke("Automatic audio-device recovery is OFF");
                return;
            }

            _deviceMonitorTimer = new Timer(_ => MonitorDefaultDevice(), null,
                TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(_deviceRetrySeconds));
        }

        public (string Name, bool IsBluetooth, bool IsAvailable) GetDefaultOutputDeviceInfo()
        {
            try
            {
                using var enumerator = new MMDeviceEnumerator();
                using var device = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
                string name = device.FriendlyName ?? "Windows default output";
                return (name, LooksLikeBluetooth(name), device.State == DeviceState.Active);
            }
            catch
            {
                return ("No active Windows output device", false, false);
            }
        }

        public void ReconnectOutputNow()
        {
            if (_reader == null || string.IsNullOrWhiteSpace(_currentFilePath))
            {
                PublishCurrentDeviceStatus();
                return;
            }
            BeginDeviceRecovery(new IOException("Manual audio reconnect requested."), true);
        }

        public void Open(string filePath, double requestedCrossfadeSeconds = 0)
        {
            CancelDeviceRecovery();
            double fadeSeconds = Math.Clamp(requestedCrossfadeSeconds, 0, 30);
            // The caller knows whether this is an automatic end-of-track transition.
            // Do not rely on PlaybackState here: WaveOut can report Stopped while its
            // final buffered audio is still audible, which used to silently cancel the overlap.
            bool crossfade = fadeSeconds > 1.0 && _output != null && _reader != null;
            if (!crossfade) DisposeCurrent();
            try
            {
                WaveStream stream;
                try
                {
                    stream = new AudioFileReader(filePath);
                }
                catch
                {
                    stream = new MediaFoundationReader(filePath);
                }

                var eqProvider = new EqualizerSampleProvider(stream.ToSampleProvider());
                var normalizationProvider = new VolumeNormalizationSampleProvider(eqProvider)
                {
                    Enabled = _isVolumeNormalizationEnabled
                };
                var speedProvider = new VarispeedSampleProvider(normalizationProvider)
                {
                    PlaybackSpeed = (float)_playbackSpeed
                };
                var fadeProvider = new FadeInOutSampleProvider(speedProvider, crossfade);
                var output = new WaveOutEvent
                {
                    DesiredLatency = 100,
                    NumberOfBuffers = 3,
                    Volume = _volume
                };
                output.Init(fadeProvider);

                if (crossfade)
                {
                    DisposeFading();
                    _fadingOutput = _output;
                    _fadingReader = _reader;
                    _fadingOutput!.PlaybackStopped -= Output_PlaybackStopped;
                    _fadeProvider?.BeginFadeOut(fadeSeconds * 1000.0);
                    fadeProvider.BeginFadeIn(fadeSeconds * 1000.0);
                    _crossfadeCleanupTimer = new Timer(_ => DisposeFading(), null,
                        TimeSpan.FromSeconds(fadeSeconds + 0.35), Timeout.InfiniteTimeSpan);
                }

                _reader = stream;
                _eqProvider = eqProvider;
                _normalizationProvider = normalizationProvider;
                _speedProvider = speedProvider;
                _fadeProvider = fadeProvider;
                _output = output;
                _output.PlaybackStopped += Output_PlaybackStopped;
                _currentFilePath = filePath;
                _lastDefaultDeviceId = TryGetDefaultDeviceId();
            }
            catch
            {
                DisposeCurrent();
                throw;
            }
        }

        public void Play()
        {
            if (_output == null || _reader == null) return;
            if (_reader.Position >= _reader.Length)
            {
                _reader.Position = 0;
            }
            _manualStop = false;
            _output.Play();
        }

        public void Pause() => _output?.Pause();

        public void Stop()
        {
            _manualStop = true;
            _output?.Stop();
            if (_reader != null) _reader.CurrentTime = TimeSpan.Zero;
            _speedProvider?.Reset();
        }

        private void Output_PlaybackStopped(object? sender, StoppedEventArgs e)
        {
            if (e.Exception != null)
            {
                if (_deviceRecoveryEnabled && !_manualStop)
                    BeginDeviceRecovery(e.Exception);
                else
                    MediaFailed?.Invoke(e.Exception);
                return;
            }

            bool reachedEnd = _reader != null &&
                (_reader.Position >= _reader.Length ||
                 (_reader.TotalTime > TimeSpan.Zero && _reader.CurrentTime >= _reader.TotalTime - TimeSpan.FromSeconds(1.0)));

            if (!_manualStop && reachedEnd)
                MediaEnded?.Invoke();
        }

        private void MonitorDefaultDevice()
        {
            if (_disposed || !_deviceRecoveryEnabled || _isRecoveringDevice || !IsPlaying || _reader == null)
                return;

            string? currentId = TryGetDefaultDeviceId();
            if (string.IsNullOrWhiteSpace(currentId))
            {
                BeginDeviceRecovery(new IOException("The Windows audio output is unavailable."));
                return;
            }

            if (!string.IsNullOrWhiteSpace(_lastDefaultDeviceId) &&
                !string.Equals(currentId, _lastDefaultDeviceId, StringComparison.OrdinalIgnoreCase))
            {
                BeginDeviceRecovery(new IOException("The Windows default audio output changed."));
            }
            _lastDefaultDeviceId = currentId;
        }

        private void BeginDeviceRecovery(Exception error, bool force = false)
        {
            if ((!_deviceRecoveryEnabled && !force) || _disposed) return;
            lock (_deviceRecoverySync)
            {
                _lastDeviceError = error;
                if (_isRecoveringDevice) return;
                _isRecoveringDevice = true;
                _deviceRecoveryStartedUtc = DateTime.UtcNow;
                _recoveryPosition = Position;
                _resumeAfterRecovery = IsPlaying || !_manualStop;
                DeviceStatusChanged?.Invoke($"Audio output lost — retrying every {_deviceRetrySeconds}s");
                _deviceRecoveryTimer = new Timer(_ => AttemptDeviceRecovery(), null,
                    TimeSpan.Zero, TimeSpan.FromSeconds(_deviceRetrySeconds));
            }
        }

        private void AttemptDeviceRecovery()
        {
            lock (_deviceRecoverySync)
            {
                if (!_isRecoveringDevice || _disposed) return;
                if (_deviceMaxRetryMinutes > 0 &&
                    DateTime.UtcNow - _deviceRecoveryStartedUtc >= TimeSpan.FromMinutes(_deviceMaxRetryMinutes))
                {
                    Exception error = _lastDeviceError ?? new IOException("Audio output recovery timed out.");
                    CancelDeviceRecoveryCore();
                    DeviceStatusChanged?.Invoke($"Audio recovery stopped after {_deviceMaxRetryMinutes} minute(s)");
                    MediaFailed?.Invoke(error);
                    return;
                }

                var info = GetDefaultOutputDeviceInfo();
                if (!info.IsAvailable || string.IsNullOrWhiteSpace(_currentFilePath) || !File.Exists(_currentFilePath))
                    return;

                string path = _currentFilePath;
                TimeSpan position = Position > _recoveryPosition ? Position : _recoveryPosition;
                bool resume = _resumeAfterRecovery;
                try
                {
                    DisposeCurrent();
                    OpenCore(path, 0);
                    Position = position;
                    if (resume) Play();
                    CancelDeviceRecoveryCore();
                    DeviceStatusChanged?.Invoke($"Audio reconnected: {info.Name}");
                }
                catch (Exception ex)
                {
                    _lastDeviceError = ex;
                }
            }
        }

        private void OpenCore(string filePath, double requestedCrossfadeSeconds)
        {
            // Open() cancels a recovery attempt by design. During recovery we temporarily
            // mark it inactive, rebuild normally, then let the caller publish success.
            bool recovering = _isRecoveringDevice;
            _isRecoveringDevice = false;
            try { Open(filePath, requestedCrossfadeSeconds); }
            finally { _isRecoveringDevice = recovering; }
        }

        private string? TryGetDefaultDeviceId()
        {
            try
            {
                using var enumerator = new MMDeviceEnumerator();
                using var device = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
                return device.State == DeviceState.Active ? device.ID : null;
            }
            catch { return null; }
        }

        private static bool LooksLikeBluetooth(string name) =>
            name.Contains("Bluetooth", StringComparison.OrdinalIgnoreCase) ||
            name.Contains("A2DP", StringComparison.OrdinalIgnoreCase) ||
            name.Contains("Hands-Free AG", StringComparison.OrdinalIgnoreCase);

        private void PublishCurrentDeviceStatus()
        {
            var info = GetDefaultOutputDeviceInfo();
            DeviceStatusChanged?.Invoke(info.IsAvailable
                ? $"Current output: {info.Name} ({(info.IsBluetooth ? "Bluetooth" : "standard/unknown type")})"
                : info.Name);
        }

        private void CancelDeviceRecovery()
        {
            lock (_deviceRecoverySync) CancelDeviceRecoveryCore();
        }

        private void CancelDeviceRecoveryCore()
        {
            _isRecoveringDevice = false;
            var timer = Interlocked.Exchange(ref _deviceRecoveryTimer, null);
            try { timer?.Dispose(); } catch { }
        }

        private void DisposeCurrent()
        {
            var output = _output;
            _output = null;
            if (output != null)
            {
                output.PlaybackStopped -= Output_PlaybackStopped;
                try { output.Stop(); } catch { }
                output.Dispose();
            }

            _speedProvider = null;
            _fadeProvider = null;
            _normalizationProvider = null;
            _eqProvider = null;
            _reader?.Dispose();
            _reader = null;
            DisposeFading();
        }

        private void DisposeFading()
        {
            var timer = Interlocked.Exchange(ref _crossfadeCleanupTimer, null);
            try { timer?.Dispose(); } catch { }
            var output = Interlocked.Exchange(ref _fadingOutput, null);
            var reader = Interlocked.Exchange(ref _fadingReader, null);
            try { output?.Stop(); } catch { }
            try { output?.Dispose(); } catch { }
            try { reader?.Dispose(); } catch { }
        }

        public void Dispose()
        {
            _disposed = true;
            _deviceMonitorTimer?.Dispose();
            CancelDeviceRecovery();
            DisposeCurrent();
        }
    }

    /// <summary>
    /// Pure C# linear-interpolating sample provider for speed/varispeed playback without external native dependencies.
    /// Supports mono, stereo, and multichannel audio streams cleanly.
    /// </summary>
    public sealed class VarispeedSampleProvider : ISampleProvider
    {
        private readonly ISampleProvider _source;
        private readonly int _channels;
        private readonly float[] _prevFrame;
        private readonly float[] _nextFrame;
        private double _fraction = 0.0;
        private float _speed = 1.0f;
        private bool _hasFrames = false;

        public WaveFormat WaveFormat => _source.WaveFormat;

        public float PlaybackSpeed
        {
            get => _speed;
            set => _speed = Math.Clamp(value, 0.20f, 4.0f);
        }

        public VarispeedSampleProvider(ISampleProvider source)
        {
            _source = source;
            _channels = source.WaveFormat.Channels;
            _prevFrame = new float[_channels];
            _nextFrame = new float[_channels];
        }

        public void Reset()
        {
            _hasFrames = false;
            _fraction = 0.0;
            Array.Clear(_prevFrame, 0, _channels);
            Array.Clear(_nextFrame, 0, _channels);
        }

        public int Read(float[] buffer, int offset, int count)
        {
            if (Math.Abs(_speed - 1.0f) < 0.005f)
            {
                _hasFrames = false;
                return _source.Read(buffer, offset, count);
            }

            int samplesWritten = 0;

            if (!_hasFrames)
            {
                int r = _source.Read(_prevFrame, 0, _channels);
                if (r < _channels) return 0;
                r = _source.Read(_nextFrame, 0, _channels);
                if (r < _channels)
                {
                    Array.Copy(_prevFrame, 0, buffer, offset, _channels);
                    return _channels;
                }
                _hasFrames = true;
                _fraction = 0.0;
            }

            while (samplesWritten + _channels <= count)
            {
                float frac = (float)_fraction;
                for (int ch = 0; ch < _channels; ch++)
                {
                    buffer[offset + samplesWritten + ch] = _prevFrame[ch] + (_nextFrame[ch] - _prevFrame[ch]) * frac;
                }
                samplesWritten += _channels;

                _fraction += _speed;
                while (_fraction >= 1.0)
                {
                    _fraction -= 1.0;
                    Array.Copy(_nextFrame, _prevFrame, _channels);
                    int read = _source.Read(_nextFrame, 0, _channels);
                    if (read < _channels)
                    {
                        return samplesWritten;
                    }
                }
            }

            return samplesWritten;
        }
    }
}
