using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using System.Windows.Media;

namespace TNMediaPlayer.Models
{
    public class MediaItem : INotifyPropertyChanged
    {
        private bool _isSkipped = false;
        private int _rating = 0;
        private int _playCount = 0;
        private DateTime _fileDate = DateTime.Now;
        private TimeSpan _duration = TimeSpan.Zero;
        private int _bpm = 0;
        private int _priority = 0;
        private bool _isNowPlaying;
        private int _nowPlayingVisualPhase;

        private static readonly Color[] NowPlayingColors =
        {
            Color.FromRgb(38, 230, 255), Color.FromRgb(255, 85, 216),
            Color.FromRgb(255, 216, 61), Color.FromRgb(98, 255, 154),
            Color.FromRgb(157, 114, 255)
        };

        [JsonIgnore]
        public bool IsNowPlaying
        {
            get => _isNowPlaying;
            set
            {
                if (_isNowPlaying != value)
                {
                    _isNowPlaying = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(NowPlayingNoteBrush));
                    OnPropertyChanged(nameof(NowPlayingNoteScale));
                    OnPropertyChanged(nameof(NowPlayingTitleOffset));
                    OnPropertyChanged(nameof(NowPlayingOpacity));
                }
            }
        }

        [JsonIgnore]
        public int NowPlayingVisualPhase
        {
            get => _nowPlayingVisualPhase;
            set
            {
                int normalized = Math.Abs(value) % NowPlayingColors.Length;
                if (_nowPlayingVisualPhase == normalized) return;
                _nowPlayingVisualPhase = normalized;
                OnPropertyChanged();
                OnPropertyChanged(nameof(NowPlayingNoteBrush));
                OnPropertyChanged(nameof(NowPlayingNoteScale));
                OnPropertyChanged(nameof(NowPlayingTitleOffset));
                OnPropertyChanged(nameof(NowPlayingOpacity));
            }
        }

        [JsonIgnore]
        public Brush NowPlayingNoteBrush
        {
            get
            {
                var brush = new SolidColorBrush(IsNowPlaying
                    ? NowPlayingColors[_nowPlayingVisualPhase]
                    : Color.FromRgb(150, 160, 180));
                brush.Freeze();
                return brush;
            }
        }

        [JsonIgnore]
        public double NowPlayingNoteScale => IsNowPlaying ? 0.96 + (_nowPlayingVisualPhase % 3) * 0.1 : 1.0;

        [JsonIgnore]
        public double NowPlayingTitleOffset => IsNowPlaying ? (_nowPlayingVisualPhase % 3) * 2.5 : 0.0;

        [JsonIgnore]
        public double NowPlayingOpacity => IsNowPlaying ? 0.82 + (_nowPlayingVisualPhase % 2) * 0.18 : 1.0;

        [JsonPropertyName("priority")]
        public int Priority
        {
            get => _priority;
            set
            {
                int clamped = Math.Clamp(value, 0, 9);
                if (_priority != clamped)
                {
                    _priority = clamped;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(FormattedPriority));
                }
            }
        }

        [JsonIgnore]
        public string FormattedPriority => _priority > 0 ? $"P{_priority}" : "P0";

        [JsonPropertyName("bpm")]
        public int Bpm
        {
            get => _bpm;
            set
            {
                if (_bpm != value)
                {
                    _bpm = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(FormattedBpm));
                }
            }
        }

        [JsonIgnore]
        public string FormattedBpm => _bpm > 0 ? $"{_bpm} BPM" : "";

        [JsonIgnore]
        public string Tag { get; set; } = string.Empty;

        [JsonIgnore]
        public int BitrateKbps
        {
            get
            {
                if (Duration.TotalSeconds > 0 && FileSizeBytes > 0)
                {
                    return (int)Math.Round((FileSizeBytes * 8.0) / (Duration.TotalSeconds * 1000.0));
                }
                return 0;
            }
        }

        [JsonIgnore]
        public string FormattedBitrate => BitrateKbps > 0 ? $"{BitrateKbps} kbps" : "";

        [JsonPropertyName("file_path")]
        public string FilePath { get; set; } = string.Empty;

        [JsonPropertyName("file_name")]
        public string FileName { get; set; } = string.Empty;

        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("artist")]
        public string Artist { get; set; } = string.Empty;

        [JsonPropertyName("album")]
        public string Album { get; set; } = string.Empty;

        [JsonPropertyName("genre")]
        public string Genre { get; set; } = string.Empty;

        [JsonPropertyName("year")]
        public string Year { get; set; } = string.Empty;

        [JsonPropertyName("track_number")]
        public string TrackNumber { get; set; } = string.Empty;

        [JsonIgnore]
        public byte[]? CoverArtData { get; set; }

        [JsonIgnore]
        public bool HasEmbeddedMetadata { get; set; }

        [JsonPropertyName("play_count")]
        public int PlayCount
        {
            get => _playCount;
            set
            {
                if (_playCount != value)
                {
                    _playCount = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(FormattedPlayCount));
                }
            }
        }

        [JsonPropertyName("file_date")]
        public DateTime FileDate
        {
            get => _fileDate;
            set
            {
                if (_fileDate != value)
                {
                    _fileDate = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(FormattedDate));
                }
            }
        }

        [JsonPropertyName("duration_seconds")]
        public double DurationSeconds
        {
            get => Duration.TotalSeconds;
            set => Duration = TimeSpan.FromSeconds(value);
        }

        [JsonIgnore]
        public TimeSpan Duration
        {
            get => _duration;
            set
            {
                if (_duration != value)
                {
                    _duration = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(FormattedDuration));
                }
            }
        }

        [JsonPropertyName("is_video")]
        public bool IsVideo { get; set; } = true;

        [JsonPropertyName("extension")]
        public string Extension { get; set; } = string.Empty;

        [JsonPropertyName("file_size_bytes")]
        public long FileSizeBytes { get; set; }

        [JsonPropertyName("is_skipped")]
        public bool IsSkipped
        {
            get => _isSkipped;
            set
            {
                if (_isSkipped != value)
                {
                    _isSkipped = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(StatusText));
                    OnPropertyChanged(nameof(DisplayOpacity));
                }
            }
        }

        [JsonPropertyName("rating")]
        public int Rating
        {
            get => _rating;
            set
            {
                int clamped = Math.Clamp(value, 0, 5);
                if (_rating != clamped)
                {
                    _rating = clamped;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(RatingStars));
                    OnPropertyChanged(nameof(RatingFilledStars));
                    OnPropertyChanged(nameof(RatingEmptyStars));
                }
            }
        }

        [JsonIgnore]
        public string RatingStars => _rating switch
        {
            1 => "★☆☆☆☆",
            2 => "★★☆☆☆",
            3 => "★★★☆☆",
            4 => "★★★★☆",
            5 => "★★★★★",
            _ => "☆☆☆☆☆"
        };

        [JsonIgnore]
        public string RatingFilledStars => new string('★', Math.Clamp(_rating, 0, 5));

        [JsonIgnore]
        public string RatingEmptyStars => new string('☆', 5 - Math.Clamp(_rating, 0, 5));

        [JsonIgnore]
        public double DisplayOpacity => IsSkipped ? 0.45 : 1.0;

        [JsonIgnore]
        public string StatusText => IsSkipped ? "⏭️ Skipped (ข้าม)" : "Active";

        [JsonIgnore]
        public string FormattedDuration => Duration.TotalHours >= 1 
            ? Duration.ToString(@"hh\:mm\:ss") 
            : Duration.ToString(@"mm\:ss");

        [JsonIgnore]
        public string FormattedSize
        {
            get
            {
                if (FileSizeBytes <= 0) return "";
                double mb = FileSizeBytes / (1024.0 * 1024.0);
                return mb > 1024 ? $"{(mb / 1024.0):F2} GB" : $"{mb:F1} MB";
            }
        }

        [JsonIgnore]
        public string FormattedPlayCount => PlayCount > 0 ? $"▶ {PlayCount}x" : "▶ 0";

        [JsonIgnore]
        public string FormattedDate => FileDate != DateTime.MinValue ? FileDate.ToString("yyyy-MM-dd") : "";

        public static MediaItem FromFile(string filePath)
        {
            var fi = new FileInfo(filePath);
            string ext = fi.Extension.ToLowerInvariant();
            bool isVid = ext is ".mp4" or ".mkv" or ".avi" or ".mov" or ".wmv" or ".webm" or ".m4v" or ".flv" or ".3gp"
                or ".ts" or ".mts" or ".m2ts";

            var item = new MediaItem
            {
                FilePath = filePath,
                FileName = fi.Name,
                Title = Path.GetFileNameWithoutExtension(fi.Name),
                Extension = ext.ToUpperInvariant().TrimStart('.'),
                FileSizeBytes = fi.Exists ? fi.Length : 0,
                FileDate = fi.Exists ? fi.LastWriteTime : DateTime.Now,
                IsVideo = isVid,
                IsSkipped = false,
                PlayCount = 0
            };
            Services.MediaMetadataService.Enrich(item);
            return item;
        }

        public void NotifyMetadataChanged()
        {
            OnPropertyChanged(nameof(Title));
            OnPropertyChanged(nameof(Artist));
            OnPropertyChanged(nameof(Album));
            OnPropertyChanged(nameof(Genre));
            OnPropertyChanged(nameof(Year));
            OnPropertyChanged(nameof(TrackNumber));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}
