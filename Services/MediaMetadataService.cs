using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TNMediaPlayer.Models;

namespace TNMediaPlayer.Services
{
    public sealed class MediaMetadata
    {
        public string Title { get; set; } = string.Empty;
        public string Artist { get; set; } = string.Empty;
        public string AlbumArtist { get; set; } = string.Empty;
        public string Album { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public string Year { get; set; } = string.Empty;
        public string TrackNumber { get; set; } = string.Empty;
        public byte[]? CoverArt { get; set; }
        public bool HasTagData { get; set; }
    }

    public static class MediaMetadataService
    {
        public static MediaMetadata Read(string filePath)
        {
            var result = new MediaMetadata();
            if (!File.Exists(filePath) || !Path.GetExtension(filePath).Equals(".mp3", StringComparison.OrdinalIgnoreCase))
                return result;
            try
            {
                using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var reader = new BinaryReader(stream);
                if (stream.Length >= 10)
                {
                    byte[] header = reader.ReadBytes(10);
                    if (header[0] == (byte)'I' && header[1] == (byte)'D' && header[2] == (byte)'3')
                    {
                        int version = header[3];
                        int tagSize = SynchSafe(header, 6);
                        long tagEnd = Math.Min(stream.Length, 10L + tagSize);
                        while (stream.Position + 10 <= tagEnd)
                        {
                            byte[] frameHeader = reader.ReadBytes(10);
                            if (frameHeader.All(b => b == 0)) break;
                            string id = Encoding.ASCII.GetString(frameHeader, 0, 4);
                            int size = version >= 4 ? SynchSafe(frameHeader, 4) : ReadBigEndian(frameHeader, 4);
                            if (size <= 0 || stream.Position + size > tagEnd) break;
                            byte[] data = reader.ReadBytes(size);
                            switch (id)
                            {
                                case "TIT2": result.Title = DecodeText(data); break;
                                case "TPE1": result.Artist = DecodeText(data); break;
                                case "TPE2": result.AlbumArtist = DecodeText(data); break;
                                case "TALB": result.Album = DecodeText(data); break;
                                case "TCON": result.Genre = DecodeText(data); break;
                                case "TDRC": case "TYER": result.Year = DecodeText(data); break;
                                case "TRCK": result.TrackNumber = DecodeText(data); break;
                                case "APIC": result.CoverArt ??= DecodePicture(data); break;
                            }
                        }
                    }
                }
                ReadId3V1(stream, result);
                result.HasTagData = !string.IsNullOrWhiteSpace(result.Title) || !string.IsNullOrWhiteSpace(result.Artist) ||
                    !string.IsNullOrWhiteSpace(result.Album) || result.CoverArt?.Length > 0;
            }
            catch { }
            return result;
        }

        public static bool Enrich(MediaItem item, bool overwriteExistingTagValues = false)
        {
            if (item == null || item.IsVideo) return false;
            var metadata = Read(item.FilePath);
            return Apply(item, metadata, overwriteExistingTagValues);
        }

        public static bool Apply(MediaItem item, MediaMetadata metadata, bool overwriteExistingTagValues = false)
        {
            if (!metadata.HasTagData) return false;
            string fileFallback = Path.GetFileNameWithoutExtension(item.FilePath);
            item.Title = !string.IsNullOrWhiteSpace(metadata.Title) ? metadata.Title.Trim() :
                (!string.IsNullOrWhiteSpace(item.Title) ? item.Title : fileFallback);
            if (overwriteExistingTagValues || string.IsNullOrWhiteSpace(item.Artist)) item.Artist = metadata.Artist.Trim();
            if (overwriteExistingTagValues || string.IsNullOrWhiteSpace(item.Album)) item.Album = metadata.Album.Trim();
            if (overwriteExistingTagValues || string.IsNullOrWhiteSpace(item.Genre)) item.Genre = metadata.Genre.Trim();
            if (overwriteExistingTagValues || string.IsNullOrWhiteSpace(item.Year)) item.Year = metadata.Year.Trim();
            if (overwriteExistingTagValues || string.IsNullOrWhiteSpace(item.TrackNumber)) item.TrackNumber = metadata.TrackNumber.Trim();
            if (metadata.CoverArt?.Length > 0) item.CoverArtData = metadata.CoverArt;
            item.HasEmbeddedMetadata = true;
            item.NotifyMetadataChanged();
            return true;
        }

        public static void WriteMp3(string filePath, MediaMetadata metadata)
        {
            if (!File.Exists(filePath) || !Path.GetExtension(filePath).Equals(".mp3", StringComparison.OrdinalIgnoreCase))
                throw new NotSupportedException("Only MP3 ID3 metadata can currently be written.");

            byte[] source = File.ReadAllBytes(filePath);
            int audioStart = 0;
            int version = 3;
            var preservedFrames = new List<(string Id, byte[] Flags, byte[] Data)>();
            var replaced = new HashSet<string>(StringComparer.Ordinal) { "TIT2", "TPE1", "TPE2", "TALB", "TCON", "TDRC", "TYER", "TRCK", "APIC" };

            if (source.Length >= 10 && source[0] == 'I' && source[1] == 'D' && source[2] == '3')
            {
                version = source[3] is 3 or 4 ? source[3] : 3;
                int oldTagSize = SynchSafe(source, 6);
                audioStart = Math.Min(source.Length, 10 + oldTagSize);
                int position = 10;
                while (position + 10 <= audioStart)
                {
                    string id = Encoding.ASCII.GetString(source, position, 4);
                    if (string.IsNullOrWhiteSpace(id) || id.Any(ch => !char.IsLetterOrDigit(ch))) break;
                    int size = version >= 4 ? SynchSafe(source, position + 4) : ReadBigEndian(source, position + 4);
                    if (size <= 0 || position + 10 + size > audioStart) break;
                    if (!replaced.Contains(id))
                        preservedFrames.Add((id, source.Skip(position + 8).Take(2).ToArray(), source.Skip(position + 10).Take(size).ToArray()));
                    position += 10 + size;
                }
            }

            int audioEnd = source.Length;
            if (audioEnd - audioStart >= 128 && Encoding.ASCII.GetString(source, audioEnd - 128, 3) == "TAG")
                audioEnd -= 128; // Avoid stale ID3v1 values reviving fields the user cleared.

            using var frames = new MemoryStream();
            foreach (var frame in preservedFrames) WriteFrame(frames, frame.Id, frame.Data, version, frame.Flags);
            WriteTextFrame(frames, "TIT2", metadata.Title, version);
            WriteTextFrame(frames, "TPE1", metadata.Artist, version);
            WriteTextFrame(frames, "TPE2", metadata.AlbumArtist, version);
            WriteTextFrame(frames, "TALB", metadata.Album, version);
            WriteTextFrame(frames, "TCON", metadata.Genre, version);
            WriteTextFrame(frames, version >= 4 ? "TDRC" : "TYER", metadata.Year, version);
            WriteTextFrame(frames, "TRCK", metadata.TrackNumber, version);
            if (metadata.CoverArt?.Length > 0) WritePictureFrame(frames, metadata.CoverArt, version);

            const int padding = 1024;
            int tagBodySize = checked((int)frames.Length + padding);
            string tempPath = filePath + ".tnmeta.tmp";
            try
            {
                using (var output = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    output.Write(new byte[] { (byte)'I', (byte)'D', (byte)'3', (byte)version, 0, 0 });
                    output.Write(ToSynchSafe(tagBodySize));
                    frames.Position = 0;
                    frames.CopyTo(output);
                    output.Write(new byte[padding]);
                    output.Write(source, audioStart, audioEnd - audioStart);
                    output.Flush(true);
                }
                File.Move(tempPath, filePath, true);
            }
            finally
            {
                if (File.Exists(tempPath)) File.Delete(tempPath);
            }
        }

        private static void WriteTextFrame(Stream output, string id, string? value, int version)
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            byte[] text;
            byte[] data;
            if (version >= 4)
            {
                text = Encoding.UTF8.GetBytes(value.Trim());
                data = new byte[text.Length + 1];
                data[0] = 3;
                Buffer.BlockCopy(text, 0, data, 1, text.Length);
            }
            else
            {
                text = Encoding.Unicode.GetBytes(value.Trim());
                data = new byte[text.Length + 3];
                data[0] = 1; data[1] = 0xFF; data[2] = 0xFE;
                Buffer.BlockCopy(text, 0, data, 3, text.Length);
            }
            WriteFrame(output, id, data, version, new byte[2]);
        }

        private static void WritePictureFrame(Stream output, byte[] picture, int version)
        {
            string mime = picture.Length > 3 && picture[0] == 0x89 && picture[1] == 0x50 ? "image/png" : "image/jpeg";
            byte[] mimeBytes = Encoding.ASCII.GetBytes(mime);
            byte[] data = new byte[1 + mimeBytes.Length + 1 + 1 + 1 + picture.Length];
            data[0] = 0;
            Buffer.BlockCopy(mimeBytes, 0, data, 1, mimeBytes.Length);
            int pos = 1 + mimeBytes.Length;
            data[pos++] = 0;
            data[pos++] = 3; // Front cover
            data[pos++] = 0; // Empty description
            Buffer.BlockCopy(picture, 0, data, pos, picture.Length);
            WriteFrame(output, "APIC", data, version, new byte[2]);
        }

        private static void WriteFrame(Stream output, string id, byte[] data, int version, byte[] flags)
        {
            output.Write(Encoding.ASCII.GetBytes(id));
            output.Write(version >= 4 ? ToSynchSafe(data.Length) : ToBigEndian(data.Length));
            output.Write(flags.Length == 2 ? flags : new byte[2]);
            output.Write(data);
        }

        private static byte[] ToSynchSafe(int value) => new[]
        {
            (byte)((value >> 21) & 0x7F), (byte)((value >> 14) & 0x7F),
            (byte)((value >> 7) & 0x7F), (byte)(value & 0x7F)
        };

        private static byte[] ToBigEndian(int value) => new[]
        {
            (byte)(value >> 24), (byte)(value >> 16), (byte)(value >> 8), (byte)value
        };

        private static int SynchSafe(byte[] bytes, int offset) =>
            ((bytes[offset] & 0x7F) << 21) | ((bytes[offset + 1] & 0x7F) << 14) |
            ((bytes[offset + 2] & 0x7F) << 7) | (bytes[offset + 3] & 0x7F);

        private static int ReadBigEndian(byte[] bytes, int offset) =>
            (bytes[offset] << 24) | (bytes[offset + 1] << 16) | (bytes[offset + 2] << 8) | bytes[offset + 3];

        private static string DecodeText(byte[] data)
        {
            if (data.Length < 2) return string.Empty;
            int encoding = data[0];
            byte[] text = data.Skip(1).ToArray();
            string value = encoding switch
            {
                1 => Encoding.Unicode.GetString(text),
                2 => Encoding.BigEndianUnicode.GetString(text),
                3 => Encoding.UTF8.GetString(text),
                _ => Encoding.Latin1.GetString(text)
            };
            return value.Trim('\0', '\uFEFF', '\uFFFE', ' ', '\r', '\n');
        }

        private static byte[]? DecodePicture(byte[] data)
        {
            if (data.Length < 8) return null;
            int encoding = data[0];
            int mimeEnd = Array.IndexOf(data, (byte)0, 1);
            if (mimeEnd < 0 || mimeEnd + 2 >= data.Length) return null;
            int descriptionStart = mimeEnd + 2;
            int pictureStart;
            if (encoding is 1 or 2)
            {
                pictureStart = descriptionStart;
                while (pictureStart + 1 < data.Length && (data[pictureStart] != 0 || data[pictureStart + 1] != 0)) pictureStart += 2;
                pictureStart += 2;
            }
            else
            {
                int descriptionEnd = Array.IndexOf(data, (byte)0, descriptionStart);
                pictureStart = descriptionEnd < 0 ? descriptionStart : descriptionEnd + 1;
            }
            if (pictureStart >= data.Length) return null;
            return data.Skip(pictureStart).ToArray();
        }

        private static void ReadId3V1(FileStream stream, MediaMetadata result)
        {
            if (stream.Length < 128) return;
            stream.Position = stream.Length - 128;
            byte[] tag = new byte[128];
            _ = stream.Read(tag, 0, tag.Length);
            if (Encoding.ASCII.GetString(tag, 0, 3) != "TAG") return;
            string Get(int start, int count) => Encoding.Latin1.GetString(tag, start, count).Trim('\0', ' ');
            if (string.IsNullOrWhiteSpace(result.Title)) result.Title = Get(3, 30);
            if (string.IsNullOrWhiteSpace(result.Artist)) result.Artist = Get(33, 30);
            if (string.IsNullOrWhiteSpace(result.Album)) result.Album = Get(63, 30);
            if (string.IsNullOrWhiteSpace(result.Year)) result.Year = Get(93, 4);
        }
    }
}
