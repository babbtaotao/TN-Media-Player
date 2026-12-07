using System;
using System.Windows.Threading;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using TNMediaPlayer.Models;

namespace TNMediaPlayer.Services
{
    public enum SleepActionType
    {
        StopPlayback,
        CloseApp
    }

    public class SchedulerService
    {
        private static readonly Lazy<SchedulerService> _instance = new(() => new SchedulerService());
        public static SchedulerService Instance => _instance.Value;

        private readonly DispatcherTimer _ticker;

        public bool IsAlarmActive { get; private set; }
        public DateTime? AlarmTime { get; private set; }

        public bool IsSleepActive { get; private set; }
        public DateTime? SleepTime { get; private set; }
        public SleepActionType SleepAction { get; set; } = SleepActionType.StopPlayback;
        public bool IsFadeOutEnabled { get; set; } = true;

        public double RemainingSleepSeconds => IsSleepActive && SleepTime.HasValue ? Math.Max(0, (SleepTime.Value - DateTime.Now).TotalSeconds) : 0;

        public event Action? OnAlarmTriggered;
        public event Action? OnSleepTriggered;
        public event Action<double>? OnSleepFadeTick; // ratio 1.0 -> 0.0 during last 15s
        public event Action<ScheduledSession>? OnScheduledSessionTriggered;
        public event Action? OnScheduledSessionEndTriggered;
        public event Action<double>? OnScheduledSessionFadeTick;
        public bool IsScheduledSessionEndActive { get; private set; }
        public DateTime? ScheduledSessionEndTime { get; private set; }
        public SleepActionType ScheduledSessionEndAction { get; set; } = SleepActionType.StopPlayback;
        public bool IsScheduledSessionFadeOutEnabled { get; set; } = true;
        public ObservableCollection<ScheduledSession> ScheduledSessions { get; } = new();
        private readonly string _schedulesPath;

        private SchedulerService()
        {
            _schedulesPath = SharedDataPaths.GetFile("schedules.json");
            LoadSchedules();
            _ticker = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _ticker.Tick += Ticker_Tick;
            _ticker.Start();
        }

        public void SaveSchedules()
        {
            var document = new { config_version = SharedDataPaths.ConfigVersion, sessions = ScheduledSessions };
            string json = JsonSerializer.Serialize(document, new JsonSerializerOptions
            {
                WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });
            SharedDataPaths.WriteAllTextAtomic(_schedulesPath, json);
        }

        private void LoadSchedules()
        {
            try
            {
                if (!File.Exists(_schedulesPath)) return;
                using var doc = JsonDocument.Parse(File.ReadAllText(_schedulesPath));
                if (!doc.RootElement.TryGetProperty("sessions", out var sessions)) return;
                var loaded = JsonSerializer.Deserialize<List<ScheduledSession>>(sessions.GetRawText(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (loaded == null) return;
                foreach (var session in loaded) ScheduledSessions.Add(session);
            }
            catch { }
        }

        public void AddOrUpdateSchedule(ScheduledSession session)
        {
            int index = ScheduledSessions.ToList().FindIndex(x => x.Id == session.Id);
            if (index >= 0) ScheduledSessions[index] = session;
            else ScheduledSessions.Add(session);
            SaveSchedules();
        }

        public void RemoveSchedule(ScheduledSession session)
        {
            ScheduledSessions.Remove(session);
            SaveSchedules();
        }

        public void ClearSchedules()
        {
            ScheduledSessions.Clear();
            SaveSchedules();
        }

        public void SetAlarm(TimeSpan fromNow)
        {
            AlarmTime = DateTime.Now.Add(fromNow);
            IsAlarmActive = true;
        }

        public void SetAlarmAt(int hour, int minute)
        {
            var now = DateTime.Now;
            var target = new DateTime(now.Year, now.Month, now.Day, hour, minute, 0);
            if (target <= now)
            {
                target = target.AddDays(1);
            }
            AlarmTime = target;
            IsAlarmActive = true;
        }

        public void CancelAlarm()
        {
            IsAlarmActive = false;
            AlarmTime = null;
        }

        public void SetSleep(TimeSpan fromNow)
        {
            SleepTime = DateTime.Now.Add(fromNow);
            IsSleepActive = true;
        }

        public void CancelSleep()
        {
            IsSleepActive = false;
            SleepTime = null;
        }

        public void SetScheduledSessionEnd(TimeSpan fromNow)
        {
            ScheduledSessionEndTime = DateTime.Now.Add(fromNow);
            IsScheduledSessionEndActive = true;
        }

        private void Ticker_Tick(object? sender, EventArgs e)
        {
            var now = DateTime.Now;

            ProcessDueScheduledSessions(now);

            if (IsAlarmActive && AlarmTime.HasValue && now >= AlarmTime.Value)
            {
                IsAlarmActive = false;
                AlarmTime = null;
                OnAlarmTriggered?.Invoke();
            }

            if (IsSleepActive && SleepTime.HasValue)
            {
                if (now >= SleepTime.Value)
                {
                    IsSleepActive = false;
                    SleepTime = null;
                    OnSleepTriggered?.Invoke();
                }
                else if (IsFadeOutEnabled)
                {
                    double remainSec = (SleepTime.Value - now).TotalSeconds;
                    if (remainSec <= 15.0 && remainSec > 0)
                    {
                        OnSleepFadeTick?.Invoke(Math.Clamp(remainSec / 15.0, 0.0, 1.0));
                    }
                }
            }


            if (IsScheduledSessionEndActive && ScheduledSessionEndTime.HasValue)
            {
                if (now >= ScheduledSessionEndTime.Value)
                {
                    IsScheduledSessionEndActive = false;
                    ScheduledSessionEndTime = null;
                    OnScheduledSessionEndTriggered?.Invoke();
                }
                else if (IsScheduledSessionFadeOutEnabled)
                {
                    double remainSec = (ScheduledSessionEndTime.Value - now).TotalSeconds;
                    if (remainSec <= 15.0 && remainSec > 0)
                        OnScheduledSessionFadeTick?.Invoke(Math.Clamp(remainSec / 15.0, 0.0, 1.0));
                }
            }
        }

        private void ProcessDueScheduledSessions(DateTime now)
        {
            var dueSessions = ScheduledSessions
                .Where(x => x.IsEnabled && x.NextRun <= now)
                .ToList();

            foreach (var session in dueSessions)
            {
                // Do not unexpectedly start an old one-time session after the app
                // has been closed for hours or days. A short grace period also
                // covers startup and a temporarily busy UI thread.
                bool shouldTrigger = now - session.NextRun <= TimeSpan.FromMinutes(10);

                // Advance/disable before raising the event so a slow handler can
                // never cause the same schedule to fire again on the next tick.
                if (session.Recurrence == "Daily")
                {
                    do session.NextRun = session.NextRun.AddDays(1); while (session.NextRun <= now);
                }
                else if (session.Recurrence == "Weekly")
                {
                    do session.NextRun = session.NextRun.AddDays(7); while (session.NextRun <= now);
                }
                else if (session.Recurrence == "SelectedDays" && session.Weekdays.Count > 0)
                {
                    do session.NextRun = session.NextRun.AddDays(1);
                    while (session.NextRun <= now || !session.Weekdays.Contains((int)session.NextRun.DayOfWeek));
                }
                else
                {
                    session.IsEnabled = false;
                }

                session.RefreshDisplay();
                SaveSchedules();

                if (shouldTrigger)
                {
                    OnScheduledSessionTriggered?.Invoke(session);
                }
            }
        }

        public string GetStatusString()
        {
            var now = DateTime.Now;
            string status = "";

            if (IsAlarmActive && AlarmTime.HasValue)
            {
                var diff = AlarmTime.Value - now;
                status += $"⏰ Play in {(int)diff.TotalMinutes}m ";
            }

            if (IsSleepActive && SleepTime.HasValue)
            {
                var diff = SleepTime.Value - now;
                status += $"💤 Stop in {(int)diff.TotalMinutes}m ";
            }

            return status.Trim();
        }
    }
}
