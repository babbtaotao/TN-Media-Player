using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace TNMediaPlayer.Models
{
    public class MediaBookmark : INotifyPropertyChanged
    {
        private string _title = string.Empty;
        private TimeSpan _time;
        private double _percentage;
        private string _type = "jump";
        private int _numericId = 1;

        public Guid Id { get; set; } = Guid.NewGuid();

        [JsonPropertyName("id")]
        public int NumericId
        {
            get => _numericId;
            set
            {
                if (_numericId != value)
                {
                    _numericId = value;
                    OnPropertyChanged();
                }
            }
        }

        public string MediaFilePath { get; set; } = string.Empty;

        public TimeSpan Time
        {
            get => _time;
            set
            {
                if (_time != value)
                {
                    _time = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(FormattedTime));
                    OnPropertyChanged(nameof(PositionMs));
                }
            }
        }

        [JsonPropertyName("position_ms")]
        public long PositionMs => (long)Time.TotalMilliseconds;

        [JsonPropertyName("type")]
        public string Type
        {
            get => _type;
            set
            {
                if (_type != value)
                {
                    _type = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsJump));
                    OnPropertyChanged(nameof(IsStart));
                }
            }
        }

        [JsonIgnore]
        public bool IsJump => string.Equals(Type, "jump", StringComparison.OrdinalIgnoreCase);

        [JsonIgnore]
        public bool IsStart => !IsJump;

        [JsonPropertyName("note")]
        public string Title
        {
            get => _title;
            set
            {
                if (_title != value)
                {
                    _title = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Note));
                }
            }
        }

        [JsonIgnore]
        public string Note
        {
            get => Title;
            set => Title = value;
        }

        [JsonIgnore]
        public double Percentage
        {
            get => _percentage;
            set
            {
                if (Math.Abs(_percentage - value) > 0.0001)
                {
                    _percentage = value;
                    OnPropertyChanged();
                }
            }
        }

        [JsonPropertyName("formatted_time")]
        public string FormattedTime => Time.TotalHours >= 1
            ? Time.ToString(@"hh\:mm\:ss")
            : Time.ToString(@"mm\:ss");

        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
