using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace TNMediaPlayer.Services
{
    public static class WallpaperService
    {
        private const int SpiSetDesktopWallpaper = 20;
        private const int SpifUpdateIniFile = 0x01;
        private const int SpifSendWinIniChange = 0x02;

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool SystemParametersInfo(int action, int parameter, string value, int flags);

        public static bool SetFill(string imagePath, out string message)
        {
            try
            {
                if (!File.Exists(imagePath))
                {
                    message = "Current slideshow image was not found.";
                    return false;
                }

                string wallpaperPath = SharedDataPaths.GetFile("current_wallpaper.bmp", false);
                using (var input = File.OpenRead(imagePath))
                {
                    var decoder = BitmapDecoder.Create(input, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
                    var encoder = new BmpBitmapEncoder();
                    encoder.Frames.Add(decoder.Frames[0]);
                    using var output = File.Create(wallpaperPath);
                    encoder.Save(output);
                }

                using (RegistryKey? desktop = Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop", true))
                {
                    // Windows wallpaper style 10 = Fill, TileWallpaper 0 = no tiling.
                    desktop?.SetValue("WallpaperStyle", "10");
                    desktop?.SetValue("TileWallpaper", "0");
                }

                bool ok = SystemParametersInfo(SpiSetDesktopWallpaper, 0, wallpaperPath,
                    SpifUpdateIniFile | SpifSendWinIniChange);
                message = ok ? "Wallpaper set to Fill." : $"Windows rejected the wallpaper change ({Marshal.GetLastWin32Error()}).";
                return ok;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return false;
            }
        }
    }
}
