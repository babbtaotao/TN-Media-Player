using System;
using System.IO;
using System.Threading.Tasks;
using NAudio.Wave;
using TNMediaPlayer.Models;

namespace TNMediaPlayer.Services
{
    public static class BpmService
    {
        public static async Task<int> DetectBpmAsync(MediaItem item)
        {
            if (item == null || item.IsVideo || string.IsNullOrEmpty(item.FilePath) || !File.Exists(item.FilePath))
                return 120;

            if (item.Bpm > 0)
                return item.Bpm;

            return await Task.Run(() =>
            {
                try
                {
                    // 1. Try reading ID3v2 TBPM Tag
                    int id3Bpm = ReadId3Bpm(item.FilePath);
                    if (id3Bpm >= 40 && id3Bpm <= 240)
                    {
                        item.Bpm = id3Bpm;
                        return id3Bpm;
                    }

                    // 2. Audio Peak Energy Autocorrelation
                    int detectedBpm = EstimateBpmFromAudio(item.FilePath);
                    if (detectedBpm >= 50 && detectedBpm <= 220)
                    {
                        item.Bpm = detectedBpm;
                        return detectedBpm;
                    }
                }
                catch { }

                item.Bpm = 120; // Standard musical default
                return 120;
            });
        }

        private static int ReadId3Bpm(string filePath)
        {
            try
            {
                using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                byte[] header = new byte[10];
                if (fs.Read(header, 0, 10) < 10) return 0;
                if (header[0] == 'I' && header[1] == 'D' && header[2] == '3')
                {
                    int tagSize = ((header[6] & 0x7F) << 21) | ((header[7] & 0x7F) << 14) | ((header[8] & 0x7F) << 7) | (header[9] & 0x7F);
                    int bytesToRead = Math.Min(tagSize, 16384);
                    byte[] tagData = new byte[bytesToRead];
                    int read = fs.Read(tagData, 0, bytesToRead);
                    string text = System.Text.Encoding.ASCII.GetString(tagData, 0, read);
                    int idx = text.IndexOf("TBPM", StringComparison.Ordinal);
                    if (idx >= 0 && idx + 10 < read)
                    {
                        string bpmStr = "";
                        for (int i = idx + 10; i < Math.Min(idx + 22, read); i++)
                        {
                            char c = (char)tagData[i];
                            if (char.IsDigit(c) || c == '.') bpmStr += c;
                            else if (bpmStr.Length > 0) break;
                        }
                        if (double.TryParse(bpmStr, out double bpmVal) && bpmVal >= 40 && bpmVal <= 240)
                            return (int)Math.Round(bpmVal);
                    }
                }
            }
            catch { }
            return 0;
        }

        private static int EstimateBpmFromAudio(string filePath)
        {
            try
            {
                using var reader = new AudioFileReader(filePath);
                int sampleRate = reader.WaveFormat.SampleRate;
                int channels = reader.WaveFormat.Channels;
                if (sampleRate <= 0 || channels <= 0) return 120;

                // Skip intro (start around second 10-15 where beat has kicked in)
                long skipBytes = (long)(Math.Min(12.0, Math.Max(0.0, reader.TotalTime.TotalSeconds * 0.2)) * reader.WaveFormat.AverageBytesPerSecond);
                skipBytes -= (skipBytes % reader.WaveFormat.BlockAlign);
                if (skipBytes < reader.Length)
                {
                    reader.Position = skipBytes;
                }

                // Read ~8 seconds of audio
                int secondsToAnalyze = 8;
                int totalSamples = sampleRate * channels * secondsToAnalyze;
                float[] buffer = new float[totalSamples];
                int samplesRead = reader.Read(buffer, 0, totalSamples);
                if (samplesRead <= sampleRate * channels * 2) return 120;

                // Compute energy in 20ms blocks
                int blockSize = (sampleRate * channels) / 50; // 50 blocks/sec (20ms each)
                int numBlocks = samplesRead / blockSize;
                if (numBlocks < 100) return 120;

                float[] energy = new float[numBlocks];
                for (int b = 0; b < numBlocks; b++)
                {
                    float sum = 0f;
                    int offset = b * blockSize;
                    for (int i = 0; i < blockSize; i += channels)
                    {
                        float s = buffer[offset + i];
                        sum += s * s;
                    }
                    energy[b] = sum / (blockSize / (float)channels);
                }

                // Autocorrelation for tempo lags:
                // 50 blocks/sec -> 1 beat interval:
                // 60 BPM = 50 blocks
                // 120 BPM = 25 blocks
                // 180 BPM = 16.6 blocks
                // Min lag = 14 (214 BPM), Max lag = 55 (54 BPM)
                int minLag = 14;
                int maxLag = Math.Min(55, numBlocks / 3);
                float bestCorr = -1f;
                int bestLag = 25; // default ~120 BPM

                for (int lag = minLag; lag <= maxLag; lag++)
                {
                    float corr = 0f;
                    int count = numBlocks - lag;
                    for (int i = 0; i < count; i++)
                    {
                        corr += energy[i] * energy[i + lag];
                    }
                    corr /= count;

                    if (corr > bestCorr)
                    {
                        bestCorr = corr;
                        bestLag = lag;
                    }
                }

                // BPM = (50 blocks/sec * 60 sec/min) / bestLag
                double bpm = 3000.0 / bestLag;
                while (bpm < 75) bpm *= 2;
                while (bpm > 165) bpm /= 2;

                return (int)Math.Round(bpm);
            }
            catch
            {
                return 120;
            }
        }
    }
}
