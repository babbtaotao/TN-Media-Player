using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace TNMediaPlayer.Models
{
    public class PlaylistGroup : INotifyPropertyChanged
    {
        private string _name = "Playlist 1";
        private bool _isIncludedInMix = true;
        private ObservableCollection<MediaItem> _items = new();

        public PlaylistGroup()
        {
            _items.CollectionChanged += OnItemsCollectionChanged;
        }

        [JsonPropertyName("id")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [JsonPropertyName("name")]
        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonPropertyName("is_included_in_mix")]
        public bool IsIncludedInMix
        {
            get => _isIncludedInMix;
            set
            {
                if (_isIncludedInMix != value)
                {
                    _isIncludedInMix = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonPropertyName("items")]
        public ObservableCollection<MediaItem> Items
        {
            get => _items;
            set
            {
                if (_items != null) _items.CollectionChanged -= OnItemsCollectionChanged;
                _items = value ?? new ObservableCollection<MediaItem>();
                _items.CollectionChanged += OnItemsCollectionChanged;
                OnPropertyChanged();
                NotifyStatsChanged();
            }
        }

        private void OnItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            NotifyStatsChanged();
        }

        [JsonIgnore]
        public int TotalCount => Items?.Count ?? 0;

        [JsonIgnore]
        public string FormattedCount => $"{TotalCount} tracks / เพลง";

        [JsonIgnore]
        public TimeSpan TotalDuration => Items == null ? TimeSpan.Zero : TimeSpan.FromSeconds(Items.Sum(i => i.Duration.TotalSeconds));

        [JsonIgnore]
        public string FormattedDuration
        {
            get
            {
                var td = TotalDuration;
                if (td.TotalHours >= 1)
                    return $"{(int)td.TotalHours}h {td.Minutes}m";
                return $"{td.Minutes}m {td.Seconds}s";
            }
        }

        [JsonIgnore]
        public int AverageBpm
        {
            get
            {
                if (Items == null || Items.Count == 0) return 0;
                var withBpm = Items.Where(i => i.Bpm > 0).ToList();
                return withBpm.Count > 0 ? (int)Math.Round(withBpm.Average(i => i.Bpm)) : 0;
            }
        }

        public void NotifyStatsChanged()
        {
            OnPropertyChanged(nameof(TotalCount));
            OnPropertyChanged(nameof(FormattedCount));
            OnPropertyChanged(nameof(TotalDuration));
            OnPropertyChanged(nameof(FormattedDuration));
            OnPropertyChanged(nameof(AverageBpm));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }
    }
}
