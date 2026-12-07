using System.Windows;
using TNMediaPlayer.Services;

namespace TNMediaPlayer
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            AppDomain.CurrentDomain.UnhandledException += (s, ev) =>
            {
                try
                {
                    string logPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "crash.log");
                    System.IO.File.WriteAllText(logPath, ev.ExceptionObject?.ToString() ?? "Unknown fatal error");
                    MessageBox.Show($"Startup or Fatal Error:\n{ev.ExceptionObject}", "TN Media Player Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                catch { }
            };

            DispatcherUnhandledException += (s, ev) =>
            {
                try
                {
                    string logDirectory = System.IO.Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TNMediaPlayer", "logs");
                    System.IO.Directory.CreateDirectory(logDirectory);
                    string logPath = System.IO.Path.Combine(logDirectory, "crash_dispatcher.log");
                    System.IO.File.WriteAllText(logPath, ev.Exception.ToString());
                    bool animationError = ev.Exception.Message.Contains("Cannot animate", StringComparison.OrdinalIgnoreCase) ||
                        ev.Exception.Message.Contains("frozen", StringComparison.OrdinalIgnoreCase) ||
                        ev.Exception.Message.Contains("immutable", StringComparison.OrdinalIgnoreCase);
                    if (animationError)
                    {
                        // A cosmetic WPF animation must never terminate audio playback.
                        ev.Handled = true;
                        PlaybackDiagnostics.Log("UI_ANIMATION_ERROR_RECOVERED", ev.Exception.ToString());
                    }
                    else
                    {
                        MessageBox.Show($"Application Error:\n{ev.Exception.Message}\n\nLog: {logPath}",
                            "TN Media Player Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch { }
            };

            // Apply default theme (Obsidian Midnight)
            ThemeService.Instance.ApplyTheme(ThemeService.Instance.CurrentTheme);

            // If Windows media-file associations already belong to this app,
            // point them at this build and invalidate Explorer's old icon cache.
            FileAssociationService.RefreshExistingAssociationIcon();
        }
    }
}
