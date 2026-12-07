using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using TNMediaPlayer.Models;
using TNMediaPlayer.Services;

namespace TNMediaPlayer
{
    public partial class ScheduleManagerWindow : Window
    {
        private sealed class PlaylistChoice { public string Id { get; set; } = ""; public string Name { get; set; } = ""; public bool IsSelected { get; set; } }
        private readonly MainWindow _main;
        private readonly ObservableCollection<PlaylistChoice> _choices = new();
        private ScheduledSession? _editing;
        private CheckBox[] WeekdayChecks => new[] { DayMon, DayTue, DayWed, DayThu, DayFri, DaySat, DaySun };

        public ScheduleManagerWindow(MainWindow main)
        {
            InitializeComponent(); Owner = main; _main = main;
            LstSchedules.ItemsSource = SchedulerService.Instance.ScheduledSessions;
            foreach (var group in main.PlaylistGroups) _choices.Add(new PlaylistChoice { Id = group.Id, Name = group.Name });
            LstPlaylistChoices.ItemsSource = _choices;
            CmbRecurrence.SelectedIndex = 0; CmbSource.SelectedIndex = 0; DateRun.SelectedDate = DateTime.Today;
            NewEditor();
        }
        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) { if (e.LeftButton == MouseButtonState.Pressed) DragMove(); }
        private void Close_Click(object sender, RoutedEventArgs e) => Close();
        private void New_Click(object sender, RoutedEventArgs e) { LstSchedules.SelectedItem = null; NewEditor(); }
        private void NewEditor()
        {
            _editing = null; TxtName.Text = LocalizationService.Instance["ScheduleDefaultName"]; DateRun.SelectedDate = DateTime.Today;
            TxtTime.Text = DateTime.Now.AddMinutes(5).ToString("HH:mm"); TxtDuration.Text = "5"; CmbRecurrence.SelectedIndex = 0; CmbSource.SelectedIndex = 0;
            ChkEnabled.IsChecked = ChkSmartQueue.IsChecked = ChkKeepMinimized.IsChecked = ChkFadeOut.IsChecked = true; RbEndStop.IsChecked = true;
            foreach (var day in WeekdayChecks) day.IsChecked = false;
            foreach (var x in _choices) x.IsSelected = false; LstPlaylistChoices.Items.Refresh();
        }
        private void LstSchedules_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LstSchedules.SelectedItem is not ScheduledSession s) return; _editing = s; TxtName.Text = s.Name; DateRun.SelectedDate = s.NextRun.Date; TxtTime.Text = s.NextRun.ToString("HH:mm"); TxtDuration.Text = s.DurationMinutes.ToString();
            CmbRecurrence.SelectedIndex = s.Recurrence == "SelectedDays" ? 3 : s.Recurrence == "Weekly" ? 2 : s.Recurrence == "Daily" ? 1 : 0; CmbSource.SelectedIndex = s.SourceMode == "Selected" ? 2 : s.SourceMode == "Single" ? 1 : 0;
            foreach (var day in WeekdayChecks) day.IsChecked = int.TryParse(day.Tag?.ToString(), out int value) && s.Weekdays.Contains(value);
            ChkEnabled.IsChecked = s.IsEnabled; ChkSmartQueue.IsChecked = s.UseSmartQueue; ChkKeepMinimized.IsChecked = s.KeepMinimized; ChkFadeOut.IsChecked = s.FadeOut; RbEndExit.IsChecked = s.EndAction == "CloseApp"; RbEndStop.IsChecked = !RbEndExit.IsChecked;
            foreach (var x in _choices) x.IsSelected = s.PlaylistIds.Contains(x.Id); LstPlaylistChoices.Items.Refresh();
        }
        private void CmbSource_SelectionChanged(object sender, SelectionChangedEventArgs e) { if (LstPlaylistChoices != null) LstPlaylistChoices.IsEnabled = (CmbSource.SelectedItem as ComboBoxItem)?.Tag?.ToString() != "Current"; }
        private void CmbRecurrence_SelectionChanged(object sender, SelectionChangedEventArgs e) { if (PnlWeekdays != null) PnlWeekdays.Visibility = (CmbRecurrence.SelectedItem as ComboBoxItem)?.Tag?.ToString() == "SelectedDays" ? Visibility.Visible : Visibility.Collapsed; }
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (LstSchedules.SelectedItem is ScheduledSession s)
            {
                SchedulerService.Instance.RemoveSchedule(s);
                NewEditor();
                TxtStatus.Text = LocalizationService.Instance.IsThai ? "ลบตารางเวลาที่เลือกแล้ว" : "Selected schedule deleted.";
            }
        }

        private void ClearAll_Click(object sender, RoutedEventArgs e)
        {
            if (SchedulerService.Instance.ScheduledSessions.Count == 0)
            {
                TxtStatus.Text = LocalizationService.Instance.IsThai ? "ไม่มีตารางเวลาให้ล้าง" : "There are no schedules to clear.";
                return;
            }

            var result = MessageBox.Show(this,
                LocalizationService.Instance.IsThai
                    ? "ต้องการลบตารางเวลาที่บันทึกไว้ทั้งหมดหรือไม่?"
                    : "Delete all saved schedules?",
                LocalizationService.Instance["ScheduleClearAll"],
                MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result != MessageBoxResult.Yes) return;

            SchedulerService.Instance.ClearSchedules();
            LstSchedules.SelectedItem = null;
            NewEditor();
            TxtStatus.Text = LocalizationService.Instance.IsThai ? "ล้างตารางเวลาทั้งหมดแล้ว" : "All schedules cleared.";
        }

        private void Save_Click(object sender, RoutedEventArgs e) => TrySaveSchedule();

        private void SaveAndWait_Click(object sender, RoutedEventArgs e)
        {
            if (!TrySaveSchedule()) return;
            Close();
            _main.Dispatcher.BeginInvoke(new Action(_main.StopAndMinimizeForSchedule));
        }

        private bool TrySaveSchedule()
        {
            if (!DateRun.SelectedDate.HasValue || !TimeSpan.TryParseExact(TxtTime.Text.Trim(), new[] { @"h\:mm", @"hh\:mm" }, CultureInfo.InvariantCulture, out var time) || !int.TryParse(TxtDuration.Text, out int duration)) { TxtStatus.Text = LocalizationService.Instance["ScheduleInvalid"]; return false; }
            string source = (CmbSource.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "Current"; var selected = _choices.Where(x => x.IsSelected).Select(x => x.Id).ToList();
            if (source != "Current" && (selected.Count == 0 || (source == "Single" && selected.Count != 1))) { TxtStatus.Text = LocalizationService.Instance["ScheduleChoosePlaylist"]; return false; }
            string recurrence = (CmbRecurrence.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "Once";
            var weekdays = WeekdayChecks.Where(x => x.IsChecked == true).Select(x => int.Parse(x.Tag.ToString()!)).ToList();
            if (recurrence == "SelectedDays" && weekdays.Count == 0) { TxtStatus.Text = LocalizationService.Instance["ScheduleChooseDaysError"]; return false; }
            var s = _editing ?? new ScheduledSession(); s.Name = string.IsNullOrWhiteSpace(TxtName.Text) ? LocalizationService.Instance["ScheduleDefaultName"] : TxtName.Text.Trim(); s.NextRun = DateRun.SelectedDate.Value.Date + time; s.DurationMinutes = Math.Clamp(duration, 1, 1440);
            s.Recurrence = recurrence; s.Weekdays = weekdays; if (recurrence == "SelectedDays") s.NextRun = FindNextSelectedDay(s.NextRun, weekdays);
            s.SourceMode = source; s.PlaylistIds = source == "Single" ? selected.Take(1).ToList() : selected; s.IsEnabled = ChkEnabled.IsChecked == true; s.UseSmartQueue = ChkSmartQueue.IsChecked == true; s.KeepMinimized = ChkKeepMinimized.IsChecked == true; s.FadeOut = ChkFadeOut.IsChecked == true; s.EndAction = RbEndExit.IsChecked == true ? "CloseApp" : "StopPlayback"; s.RefreshDisplay();
            SchedulerService.Instance.AddOrUpdateSchedule(s); _editing = s; LstSchedules.SelectedItem = s; TxtStatus.Text = LocalizationService.Instance["ScheduleSavedStatus"];
            return true;
        }

        private static DateTime FindNextSelectedDay(DateTime candidate, System.Collections.Generic.IReadOnlyCollection<int> weekdays)
        {
            for (int i = 0; i < 7; i++)
            {
                var result = candidate.AddDays(i);
                if (weekdays.Contains((int)result.DayOfWeek)) return result;
            }
            return candidate;
        }
    }
}
