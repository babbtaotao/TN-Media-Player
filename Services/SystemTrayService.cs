using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace TNMediaPlayer.Services
{
    public class SystemTrayService : IDisposable
    {
        private static readonly Lazy<SystemTrayService> _instance = new(() => new SystemTrayService());
        public static SystemTrayService Instance => _instance.Value;

        public const int WM_USER = 0x0400;
        public const int WM_TRAYICON = WM_USER + 101;

        public const int WM_LBUTTONUP = 0x0202;
        public const int WM_LBUTTONDBLCLK = 0x0203;
        public const int WM_RBUTTONUP = 0x0205;

        private const int NIM_ADD = 0x00000000;
        private const int NIM_MODIFY = 0x00000001;
        private const int NIM_DELETE = 0x00000002;

        private const int NIF_MESSAGE = 0x00000001;
        private const int NIF_ICON = 0x00000002;
        private const int NIF_TIP = 0x00000004;
        private const int NIF_INFO = 0x00000010;

        private const int NIIF_INFO = 0x00000001;

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct NOTIFYICONDATA
        {
            public int cbSize;
            public IntPtr hWnd;
            public int uID;
            public int uFlags;
            public int uCallbackMessage;
            public IntPtr hIcon;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string szTip;
            public int dwState;
            public int dwStateMask;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
            public string szInfo;
            public int uTimeoutOrVersion;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
            public string szInfoTitle;
            public int dwInfoFlags;
            public Guid guidItem;
            public IntPtr hBalloonIcon;
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern bool Shell_NotifyIcon(int dwMessage, ref NOTIFYICONDATA lpData);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool DestroyIcon(IntPtr handle);

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern IntPtr LoadImage(IntPtr hinst, string lpszName, uint uType, int cxDesired, int cyDesired, uint fuLoad);

        [DllImport("shell32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr ExtractIcon(IntPtr hInst, string lpszExeFileName, int nIconIndex);

        private IntPtr _hwnd = IntPtr.Zero;
        private IntPtr _hIcon = IntPtr.Zero;
        private bool _isAdded = false;

        public event Action? DoubleClick;
        public event Action? RightClick;

        private SystemTrayService() { }

        public void Initialize(Window window, string iconFilePath, string tip)
        {
            var helper = new WindowInteropHelper(window);
            _hwnd = helper.Handle;

            if (File.Exists(iconFilePath))
            {
                // IMAGE_ICON = 1, LR_LOADFROMFILE = 0x0010
                _hIcon = LoadImage(IntPtr.Zero, iconFilePath, 1, 16, 16, 0x0010);
            }

            if (_hIcon == IntPtr.Zero)
            {
                string? exe = Environment.ProcessPath;
                if (!string.IsNullOrEmpty(exe) && File.Exists(exe))
                {
                    _hIcon = ExtractIcon(IntPtr.Zero, exe, 0);
                }
            }

            var source = HwndSource.FromHwnd(_hwnd);
            source?.AddHook(WndProc);

            AddIcon(tip);
        }

        private void AddIcon(string tip)
        {
            if (_hwnd == IntPtr.Zero || _isAdded) return;

            var data = new NOTIFYICONDATA
            {
                cbSize = Marshal.SizeOf<NOTIFYICONDATA>(),
                hWnd = _hwnd,
                uID = 1001,
                uFlags = NIF_MESSAGE | NIF_ICON | NIF_TIP,
                uCallbackMessage = WM_TRAYICON,
                hIcon = _hIcon,
                szTip = Truncate(tip, 127)
            };

            _isAdded = Shell_NotifyIcon(NIM_ADD, ref data);
        }

        public void UpdateTip(string tip)
        {
            if (!_isAdded || _hwnd == IntPtr.Zero) return;

            var data = new NOTIFYICONDATA
            {
                cbSize = Marshal.SizeOf<NOTIFYICONDATA>(),
                hWnd = _hwnd,
                uID = 1001,
                uFlags = NIF_TIP,
                szTip = Truncate(tip, 127)
            };

            Shell_NotifyIcon(NIM_MODIFY, ref data);
        }

        public void ShowNotification(string title, string message)
        {
            if (!_isAdded || _hwnd == IntPtr.Zero) return;

            var data = new NOTIFYICONDATA
            {
                cbSize = Marshal.SizeOf<NOTIFYICONDATA>(),
                hWnd = _hwnd,
                uID = 1001,
                uFlags = NIF_INFO,
                szInfoTitle = Truncate(title, 63),
                szInfo = Truncate(message, 255),
                dwInfoFlags = NIIF_INFO
            };

            Shell_NotifyIcon(NIM_MODIFY, ref data);
        }

        public void Remove()
        {
            if (!_isAdded || _hwnd == IntPtr.Zero) return;

            var data = new NOTIFYICONDATA
            {
                cbSize = Marshal.SizeOf<NOTIFYICONDATA>(),
                hWnd = _hwnd,
                uID = 1001
            };

            Shell_NotifyIcon(NIM_DELETE, ref data);
            _isAdded = false;

            if (_hIcon != IntPtr.Zero)
            {
                DestroyIcon(_hIcon);
                _hIcon = IntPtr.Zero;
            }
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_TRAYICON)
            {
                int mouseMsg = lParam.ToInt32();
                if (mouseMsg == WM_LBUTTONDBLCLK || mouseMsg == WM_LBUTTONUP)
                {
                    DoubleClick?.Invoke();
                    handled = true;
                }
                else if (mouseMsg == WM_RBUTTONUP)
                {
                    RightClick?.Invoke();
                    handled = true;
                }
            }
            return IntPtr.Zero;
        }

        private static string Truncate(string val, int max)
        {
            if (string.IsNullOrEmpty(val)) return "";
            return val.Length <= max ? val : val.Substring(0, max);
        }

        public void Dispose()
        {
            Remove();
        }
    }
}
