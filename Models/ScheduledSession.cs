using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace TNMediaPlayer.Models
{
    public sealed class ScheduledSession : INotifyPropertyChanged
    {
        private bool _isEnabled = true;
        [JsonPropertyName("id")] public string Id { get; set; } = Guid.NewGuid().ToString("N");
        [JsonPropertyName("name")] public string Name { get; set; } = "Scheduled music";
        [JsonPropertyName("enabled")] public bool IsEnabled { get => _isEnabled; set { _isEnabled = value; OnPropertyChanged(); OnPropertyChanged(nameof(StatusText)); } }
        [JsonPropertyName("next_run")] public DateTime NextRun { get; set; } = DateTime.Now.AddMinutes(5);
        [JsonPropertyName("duration_minutes")] public int DurationMinutes { get; set; } = 5;
        [JsonPropertyName("recurrence")] public string Recurrence { get; set; } = "Once";
        [JsonPropertyName("weekdays")] public List<int> Weekdays { get; set; } = new();
        [JsonPropertyName("source_mode")] public string SourceMode { get; set; } = "Current";
        [JsonPropertyName("playlist_ids")] public List<string> PlaylistIds { get; set; } = new();
        [JsonPropertyName("use_smart_queue")] public bool UseSmartQueue { get; set; } = true;
        [JsonPropertyName("keep_minimized")] public bool KeepMinimized { get; set; } = true;
        [JsonPropertyName("fade_out")] public bool FadeOut { get; set; } = true;
        [JsonPropertyName("end_action")] public string EndAction { get; set; } = "StopPlayback";
        [JsonIgnore] public string NextRunText => NextRun.ToString("dd/MM/yyyy HH:mm");
        [JsonIgnore] public string StatusText => IsEnabled ? "● ON" : "○ OFF";
        public void RefreshDisplay() { OnPropertyChanged(nameof(NextRunText)); OnPropertyChanged(nameof(StatusText)); }
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
