using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace TNMediaPlayer.Services
{
    public static class FileAssociationService
    {
        [DllImport("shell32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern void SHChangeNotify(uint wEventId, uint uFlags, IntPtr dwItem1, IntPtr dwItem2);

        private const uint SHCNE_ASSOCCHANGED = 0x08000000;
        private const uint SHCNF_IDLIST = 0x0000;

        public static readonly string[] SupportedExtensions = new[]
        {
            ".mp3", ".mp4", ".mkv", ".wav", ".flac", ".avi", ".webm",
            ".m4a", ".aac", ".ogg", ".wma", ".mov", ".wmv", ".m4v",
            ".ts", ".mts", ".m2ts"
        };

        private const string ProgId = "TNMediaPlayer.MediaFile";

        public static bool IsAssociated()
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(@"Software\Classes\.mp3");
                return key?.GetValue(null)?.ToString() == ProgId;
            }
            catch
            {
                return false;
            }
        }

        public static bool AssociateAll()
        {
            try
            {
                string? exePath = Environment.ProcessPath;
                if (string.IsNullOrEmpty(exePath) || !File.Exists(exePath))
                {
                    exePath = Process.GetCurrentProcess().MainModule?.FileName;
                }
                if (string.IsNullOrEmpty(exePath)) return false;

                // 1. Register ProgId in HKCU\Software\Classes
                using (var progKey = Registry.CurrentUser.CreateSubKey($@"Software\Classes\{ProgId}"))
                {
                    progKey.SetValue(null, "TN Media Player Media File");
                    using var iconKey = progKey.CreateSubKey("DefaultIcon");
                    iconKey.SetValue(null, $"\"{exePath}\",0");

                    using var cmdKey = progKey.CreateSubKey(@"shell\open\command");
                    cmdKey.SetValue(null, $"\"{exePath}\" \"%1\"");
                }

                // 2. Associate all media extensions
                using var backupKey = Registry.CurrentUser.CreateSubKey(@"Software\TNMediaPlayer\BackupAssoc");
                foreach (string ext in SupportedExtensions)
                {
                    using var extKey = Registry.CurrentUser.CreateSubKey($@"Software\Classes\{ext}");
                    object? currentVal = extKey.GetValue(null);
                    if (currentVal != null && currentVal.ToString() != ProgId)
                    {
                        backupKey?.SetValue(ext, currentVal.ToString()!);
                    }
                    extKey.SetValue(null, ProgId);
                }

                // 3. Notify Windows Shell of association change
                SHChangeNotify(SHCNE_ASSOCCHANGED, SHCNF_IDLIST, IntPtr.Zero, IntPtr.Zero);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Keeps an existing Windows file association pointed at the currently
        /// running build and asks Explorer to reload the embedded application icon.
        /// This is intentionally a no-op when the user has not associated media
        /// files with TN Media Player.
        /// </summary>
        public static void RefreshExistingAssociationIcon()
        {
            try
            {
                if (!IsAssociated()) return;

                string? exePath = Environment.ProcessPath;
                if (string.IsNullOrEmpty(exePath) || !File.Exists(exePath))
                {
                    exePath = Process.GetCurrentProcess().MainModule?.FileName;
                }
                if (string.IsNullOrEmpty(exePath)) return;

                using var progKey = Registry.CurrentUser.CreateSubKey($@"Software\Classes\{ProgId}");
                using (var iconKey = progKey.CreateSubKey("DefaultIcon"))
                {
                    iconKey.SetValue(null, $"\"{exePath}\",0");
                }
                using (var cmdKey = progKey.CreateSubKey(@"shell\open\command"))
                {
                    cmdKey.SetValue(null, $"\"{exePath}\" \"%1\"");
                }

                SHChangeNotify(SHCNE_ASSOCCHANGED, SHCNF_IDLIST, IntPtr.Zero, IntPtr.Zero);
            }
            catch
            {
                // Icon refresh is cosmetic and must never block application startup.
            }
        }

        public static bool UnassociateAll()
        {
            try
            {
                using var backupKey = Registry.CurrentUser.OpenSubKey(@"Software\TNMediaPlayer\BackupAssoc");
                foreach (string ext in SupportedExtensions)
                {
                    using var extKey = Registry.CurrentUser.OpenSubKey($@"Software\Classes\{ext}", writable: true);
                    if (extKey != null)
                    {
                        if (extKey.GetValue(null)?.ToString() == ProgId)
                        {
                            object? orig = backupKey?.GetValue(ext);
                            if (orig != null)
                            {
                                extKey.SetValue(null, orig.ToString()!);
                            }
                            else
                            {
                                extKey.DeleteValue("", false);
                            }
                        }
                    }
                }

                try
                {
                    Registry.CurrentUser.DeleteSubKeyTree($@"Software\Classes\{ProgId}", false);
                    Registry.CurrentUser.DeleteSubKeyTree(@"Software\TNMediaPlayer\BackupAssoc", false);
                }
                catch { }

                SHChangeNotify(SHCNE_ASSOCCHANGED, SHCNF_IDLIST, IntPtr.Zero, IntPtr.Zero);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool IsRunOnStartup()
        {
            try
            {
                using var runKey = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run");
                return runKey?.GetValue("TNMediaPlayer") != null;
            }
            catch
            {
                return false;
            }
        }

        public static bool SetRunOnStartup(bool enable)
        {
            try
            {
                using var runKey = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", writable: true);
                if (runKey == null) return false;

                if (enable)
                {
                    string? exePath = Environment.ProcessPath ?? Process.GetCurrentProcess().MainModule?.FileName;
                    if (!string.IsNullOrEmpty(exePath))
                    {
                        runKey.SetValue("TNMediaPlayer", $"\"{exePath}\"");
                        return true;
                    }
                    return false;
                }
                else
                {
                    runKey.DeleteValue("TNMediaPlayer", false);
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
