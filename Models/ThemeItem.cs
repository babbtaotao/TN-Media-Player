using System.Windows.Media;

namespace TNMediaPlayer.Models
{
    public class ThemeItem
    {
        public string Id { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
        public string NameTh { get; set; } = string.Empty;
        public bool IsDark { get; set; }

        public Color PrimaryAccent { get; set; }
        public Color PrimaryAccentHover { get; set; }
        public Color Background { get; set; }
        public Color Surface { get; set; }
        public Color SurfaceHover { get; set; }
        public Color Border { get; set; }
        public Color TextPrimary { get; set; }
        public Color TextSecondary { get; set; }
        public Color SliderTrack { get; set; }
        public Color SliderProgress { get; set; }
        public Color BookmarkMarker { get; set; }

        public string DisplayName(bool isThai) => isThai ? $"{NameTh} ({NameEn})" : $"{NameEn} ({NameTh})";

        public override string ToString() => NameEn;
    }
}
