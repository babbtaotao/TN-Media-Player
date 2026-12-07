using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace TNMediaPlayer.Services
{
    /// <summary>
    /// Persistent disk-backed thumbnail cache with bounded in-memory LRU and background pre-warming.
    /// </summary>
    public sealed class SlideshowThumbnailCacheService
    {
        private static readonly Lazy<SlideshowThumbnailCacheService> _instance = new(() => new SlideshowThumbnailCacheService());
        public static SlideshowThumbnailCacheService Instance => _instance.Value;

        private const int MaxThumbDimension = 180;
        private const int MaxMemoryEntries = 450;

        private readonly string _cacheFolder;
        private readonly SemaphoreSlim _visibleGate;
        private readonly object _lruLock = new();
        private readonly Dictionary<string, LinkedListNode<(string Key, BitmapSource Image)>> _memoryCache = new(StringComparer.OrdinalIgnoreCase);
        private readonly LinkedList<(string Key, BitmapSource Image)> _lruOrder = new();

        private CancellationTokenSource? _prewarmCts;
        private readonly object _prewarmLock = new();
        private volatile int _activeVisibleLoads;

        private SlideshowThumbnailCacheService()
        {
            _cacheFolder = Path.Combine(SharedDataPaths.Root, "cache", "thumbs");
            Directory.CreateDirectory(_cacheFolder);
            int concurrency = Math.Clamp(Environment.ProcessorCount / 2, 2, 4);
            _visibleGate = new SemaphoreSlim(concurrency, concurrency);
        }

        public string CacheFolder => _cacheFolder;

        public bool TryGetMemoryCached(string sourcePath, out BitmapSource? image)
        {
            if (string.IsNullOrWhiteSpace(sourcePath))
            {
                image = null;
                return false;
            }

            lock (_lruLock)
            {
                if (_memoryCache.TryGetValue(sourcePath, out var node))
                {
                    _lruOrder.Remove(node);
                    _lruOrder.AddFirst(node);
                    image = node.Value.Image;
                    return true;
                }
            }

            image = null;
            return false;
        }

        public async Task<BitmapSource?> GetThumbnailAsync(string sourcePath, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(sourcePath) || cancellationToken.IsCancellationRequested)
                return null;

            if (TryGetMemoryCached(sourcePath, out var cached))
                return cached;

            Interlocked.Increment(ref _activeVisibleLoads);
            bool acquired = false;
            try
            {
                await _visibleGate.WaitAsync(cancellationToken).ConfigureAwait(false);
                acquired = true;

                if (cancellationToken.IsCancellationRequested)
                    return null;

                if (TryGetMemoryCached(sourcePath, out cached))
                    return cached;

                BitmapSource? loaded = await Task.Run(() => LoadOrBuildThumbnail(sourcePath, cancellationToken), cancellationToken)
                    .ConfigureAwait(false);

                if (loaded != null)
                    PutMemoryCache(sourcePath, loaded);

                return loaded;
            }
            catch (OperationCanceledException)
            {
                return null;
            }
            catch
            {
                return null;
            }
            finally
            {
                if (acquired)
                    _visibleGate.Release();
                Interlocked.Decrement(ref _activeVisibleLoads);
            }
        }

        public void StartPrewarm(IReadOnlyList<string> sourcePaths, Action<int, int, int>? onProgress = null)
        {
            StopPrewarm();
            if (sourcePaths == null || sourcePaths.Count == 0) return;

            var cts = new CancellationTokenSource();
            lock (_prewarmLock)
            {
                _prewarmCts = cts;
            }

            var snapshot = new List<string>(sourcePaths);
            CancellationToken ct = cts.Token;

            _ = Task.Run(async () =>
            {
                int total = snapshot.Count;
                int processed = 0;
                int built = 0;
                long lastReportTick = Environment.TickCount64;

                try
                {
                    var options = new ParallelOptions
                    {
                        MaxDegreeOfParallelism = 2,
                        CancellationToken = ct
                    };

                    await Parallel.ForEachAsync(snapshot, options, async (path, token) =>
                    {
                        while (_activeVisibleLoads > 0 && !token.IsCancellationRequested)
                        {
                            await Task.Delay(35, token).ConfigureAwait(false);
                        }

                        if (token.IsCancellationRequested) return;

                        try
                        {
                            if (EnsureDiskThumbnail(path, token))
                                Interlocked.Increment(ref built);
                        }
                        catch (OperationCanceledException) { }
                        catch { }

                        int done = Interlocked.Increment(ref processed);
                        long now = Environment.TickCount64;
                        if (done == total || now - Interlocked.Read(ref lastReportTick) >= 250)
                        {
                            Interlocked.Exchange(ref lastReportTick, now);
                            onProgress?.Invoke(done, total, Volatile.Read(ref built));
                        }
                    }).ConfigureAwait(false);
                }
                catch (OperationCanceledException) { }
                catch { }
            }, ct);
        }

        public void StopPrewarm()
        {
            lock (_prewarmLock)
            {
                if (_prewarmCts != null)
                {
                    try { _prewarmCts.Cancel(); } catch { }
                    _prewarmCts.Dispose();
                    _prewarmCts = null;
                }
            }
        }

        private void PutMemoryCache(string sourcePath, BitmapSource image)
        {
            lock (_lruLock)
            {
                if (_memoryCache.TryGetValue(sourcePath, out var existing))
                {
                    _lruOrder.Remove(existing);
                    existing.Value = (sourcePath, image);
                    _lruOrder.AddFirst(existing);
                    return;
                }

                var node = new LinkedListNode<(string Key, BitmapSource Image)>((sourcePath, image));
                _memoryCache[sourcePath] = node;
                _lruOrder.AddFirst(node);

                while (_memoryCache.Count > MaxMemoryEntries && _lruOrder.Last != null)
                {
                    var last = _lruOrder.Last;
                    _lruOrder.RemoveLast();
                    _memoryCache.Remove(last.Value.Key);
                }
            }
        }

        private string GetCacheFilePath(string sourcePath)
        {
            string normalized = sourcePath.Trim().ToLowerInvariant();
            byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(normalized));
            string hex = Convert.ToHexString(hash);
            return Path.Combine(_cacheFolder, hex + ".thumb");
        }

        private static bool IsDiskCacheFresh(string sourcePath, string cachePath)
        {
            if (!File.Exists(cachePath) || !File.Exists(sourcePath))
                return false;

            try
            {
                DateTime srcWrite = File.GetLastWriteTimeUtc(sourcePath);
                DateTime cacheWrite = File.GetLastWriteTimeUtc(cachePath);
                return cacheWrite >= srcWrite;
            }
            catch
            {
                return false;
            }
        }

        private bool EnsureDiskThumbnail(string sourcePath, CancellationToken ct)
        {
            if (ct.IsCancellationRequested || string.IsNullOrWhiteSpace(sourcePath) || !File.Exists(sourcePath))
                return false;

            string cachePath = GetCacheFilePath(sourcePath);
            if (IsDiskCacheFresh(sourcePath, cachePath))
                return false;

            BitmapSource? thumb = DecodeScaledBitmap(sourcePath);
            if (thumb == null || ct.IsCancellationRequested)
                return false;

            SaveThumbnailToDisk(thumb, sourcePath, cachePath);
            return true;
        }

        private BitmapSource? LoadOrBuildThumbnail(string sourcePath, CancellationToken ct)
        {
            if (ct.IsCancellationRequested || !File.Exists(sourcePath))
                return null;

            string cachePath = GetCacheFilePath(sourcePath);
            if (IsDiskCacheFresh(sourcePath, cachePath))
            {
                BitmapSource? fromCache = LoadBitmapFromDisk(cachePath);
                if (fromCache != null)
                    return fromCache;
            }

            if (ct.IsCancellationRequested)
                return null;

            BitmapSource? decoded = DecodeScaledBitmap(sourcePath);
            if (decoded != null)
                SaveThumbnailToDisk(decoded, sourcePath, cachePath);

            return decoded;
        }

        private static BitmapSource? LoadBitmapFromDisk(string cachePath)
        {
            try
            {
                using var stream = new FileStream(cachePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.StreamSource = stream;
                bmp.EndInit();
                bmp.Freeze();
                return bmp;
            }
            catch
            {
                return null;
            }
        }

        private static BitmapSource? DecodeScaledBitmap(string sourcePath)
        {
            try
            {
                using var stream = new FileStream(sourcePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                int pixelWidth = 0;
                int pixelHeight = 0;

                try
                {
                    var decoder = BitmapDecoder.Create(stream, BitmapCreateOptions.DelayCreation, BitmapCacheOption.None);
                    if (decoder.Frames.Count > 0)
                    {
                        pixelWidth = decoder.Frames[0].PixelWidth;
                        pixelHeight = decoder.Frames[0].PixelHeight;
                    }
                }
                catch { }

                stream.Position = 0;
                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.CreateOptions = BitmapCreateOptions.IgnoreColorProfile;

                if (pixelWidth > 0 && pixelHeight > 0)
                {
                    if (pixelWidth >= pixelHeight)
                        bmp.DecodePixelWidth = Math.Min(MaxThumbDimension, pixelWidth);
                    else
                        bmp.DecodePixelHeight = Math.Min(MaxThumbDimension, pixelHeight);
                }
                else
                {
                    bmp.DecodePixelWidth = MaxThumbDimension;
                }

                bmp.StreamSource = stream;
                bmp.EndInit();
                bmp.Freeze();
                return bmp;
            }
            catch
            {
                return null;
            }
        }

        private static void SaveThumbnailToDisk(BitmapSource thumb, string sourcePath, string cachePath)
        {
            string tempPath = $"{cachePath}.{Environment.CurrentManagedThreadId}.tmp";
            try
            {
                string? dir = Path.GetDirectoryName(cachePath);
                if (!string.IsNullOrEmpty(dir))
                    Directory.CreateDirectory(dir);

                string ext = Path.GetExtension(sourcePath);
                bool usePng = ext.Equals(".png", StringComparison.OrdinalIgnoreCase)
                           || ext.Equals(".gif", StringComparison.OrdinalIgnoreCase)
                           || ext.Equals(".webp", StringComparison.OrdinalIgnoreCase);

                BitmapEncoder encoder = usePng
                    ? new PngBitmapEncoder()
                    : new JpegBitmapEncoder { QualityLevel = 84 };

                encoder.Frames.Add(BitmapFrame.Create(thumb));
                using (var fs = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    encoder.Save(fs);
                }

                File.Move(tempPath, cachePath, overwrite: true);
            }
            catch
            {
                try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
            }
        }
    }
}
