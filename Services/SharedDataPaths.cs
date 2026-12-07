using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Linq;

namespace TNMediaPlayer.Services
{
    public static class SharedDataPaths
    {
        public const int ConfigVersion = 1;
        public static string Root { get; } = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TNMediaPlayer");
        private static string LegacyRoot { get; } = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TNMediaPlayer");

        public static string GetFile(string fileName, bool migrateLegacy = true)
        {
            Directory.CreateDirectory(Root);
            string target = Path.Combine(Root, fileName);
            if (migrateLegacy && !File.Exists(target))
            {
                string legacy = Path.Combine(LegacyRoot, fileName);
                if (File.Exists(legacy)) File.Copy(legacy, target, false);
            }
            return target;
        }

        public static void WriteAllTextAtomic(string path, string content)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            CreateRotatingBackup(path);
            string temp = path + ".tmp";
            string backup = path + ".bak";
            File.WriteAllText(temp, content, new UTF8Encoding(false));
            if (File.Exists(path))
            {
                try { File.Replace(temp, path, backup, true); }
                catch { File.Copy(path, backup, true); File.Move(temp, path, true); }
            }
            else File.Move(temp, path);
        }

        public static void CreateRotatingBackup(string path, int keep = 10)
        {
            try
            {
                if (!File.Exists(path)) return;
                // Only preserve syntactically valid JSON as a known-good recovery point.
                using (JsonDocument.Parse(File.ReadAllText(path))) { }
                string folder = Path.Combine(Root, ".recovery", Path.GetFileNameWithoutExtension(path));
                Directory.CreateDirectory(folder);
                string target = Path.Combine(folder, DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".json");
                File.Copy(path, target, false);
                foreach (string old in Directory.GetFiles(folder, "*.json").OrderByDescending(File.GetLastWriteTimeUtc).Skip(Math.Max(1, keep)))
                    File.Delete(old);
            }
            catch { }
        }

        public static string[] GetRecoveryCandidates(string path)
        {
            string folder = Path.Combine(Root, ".recovery", Path.GetFileNameWithoutExtension(path));
            var backups = Directory.Exists(folder)
                ? Directory.GetFiles(folder, "*.json").OrderByDescending(File.GetLastWriteTimeUtc)
                : Enumerable.Empty<string>();
            return (File.Exists(path) ? new[] { path } : Array.Empty<string>()).Concat(backups).ToArray();
        }
    }
}
