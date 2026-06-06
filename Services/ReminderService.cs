using EyePatcher.Models;
using System;
using System.Windows;
using System.Windows.Threading;

namespace EyePatcher.Services
{
    public class ReminderService
    {
        private DispatcherTimer _blinkTimer;
        private DispatcherTimer _smallBreakTimer;
        private DispatcherTimer _longBreakTimer;
        private DispatcherTimer _breakCountdownTimer;
        private DispatcherTimer _longBreakWarningTimer;
        private Settings _settings;
        private ActivityMonitorService _activityMonitor;
        private int _remainingSeconds;
        private bool _isInBreak = false;
        private int _activeMinutesForSmallBreak = 0;
        private int _activeMinutesForLongBreak = 0;
        private int _currentBlinkProbability = 10;
        private int _activeMinutesForProbabilityIncrease = 0;
        private Random _random = new Random();

        public event Action<string, string, int> BreakStarted;
        public event Action<string, string, int> ForcedBreakStarted;
        public event Action<int> BreakCountdown;
        public event Action BreakEnded;
        public event Action<string> BlinkReminder;
        public event Action<int> ActiveMinutesUpdated;
        public event Action<string> LongBreakWarning;

        public bool IsInBreak => _isInBreak;
        public int ActiveMinutesForSmallBreak => _activeMinutesForSmallBreak;
        public int ActiveMinutesForLongBreak => _activeMinutesForLongBreak;

        public ReminderService(Settings settings, ActivityMonitorService activityMonitor)
        {
            _settings = settings;
            _activityMonitor = activityMonitor;
            _currentBlinkProbability = _settings.BlinkInitialProbability;
            InitializeTimers();
            SubscribeToEvents();
        }

        private void InitializeTimers()
        {
            _blinkTimer = new DispatcherTimer();
            _blinkTimer.Interval = TimeSpan.FromMinutes(1);
            _blinkTimer.Tick += BlinkTimer_Tick;

            _smallBreakTimer = new DispatcherTimer();
            _smallBreakTimer.Interval = TimeSpan.FromMinutes(1);
            _smallBreakTimer.Tick += SmallBreakTimer_Tick;

            _longBreakTimer = new DispatcherTimer();
            _longBreakTimer.Interval = TimeSpan.FromMinutes(1);
            _longBreakTimer.Tick += LongBreakTimer_Tick;

            _breakCountdownTimer = new DispatcherTimer();
            _breakCountdownTimer.Interval = TimeSpan.FromSeconds(1);
            _breakCountdownTimer.Tick += BreakCountdownTimer_Tick;

            _longBreakWarningTimer = new DispatcherTimer();
            _longBreakWarningTimer.Interval = TimeSpan.FromMinutes(1);
            _longBreakWarningTimer.Tick += LongBreakWarningTimer_Tick;
        }

        private void SubscribeToEvents()
        {
            _activityMonitor.ActiveMinutesUpdated += ActivityMonitor_ActiveMinutesUpdated;
        }

        private void ActivityMonitor_ActiveMinutesUpdated(int activeMinutes)
        {
            ActiveMinutesUpdated?.Invoke(activeMinutes);
        }

        public void UpdateSettings(Settings settings)
        {
            _settings = settings;
            _currentBlinkProbability = _settings.BlinkInitialProbability;
            _activityMonitor.UpdateCheckInterval(_settings.ActivityCheckInterval);
            RestartTimers();
        }

        public void Start()
        {
            RestartTimers();
            _activityMonitor.Start();
        }

        public void Stop()
        {
            _blinkTimer.Stop();
            _smallBreakTimer.Stop();
            _longBreakTimer.Stop();
            _breakCountdownTimer.Stop();
            _longBreakWarningTimer.Stop();
            _activityMonitor.Stop();
        }

        public void SkipBreak()
        {
            if (_isInBreak)
            {
                EndBreak();
            }
        }

        public void StartManualBreak(string title, string message, int durationSeconds)
        {
            if (_isInBreak) return;

            _isInBreak = true;
            _remainingSeconds = durationSeconds;

            bool useForcedBreak = _settings.ForcedBreak && durationSeconds >= 60;
            if (useForcedBreak)
            {
                ForcedBreakStarted?.Invoke(title, message, durationSeconds);
            }
            else
            {
                BreakStarted?.Invoke(title, message, durationSeconds);
            }

            _breakCountdownTimer.Start();
            _blinkTimer.Stop();
            _smallBreakTimer.Stop();
            _longBreakTimer.Stop();
            _longBreakWarningTimer.Stop();
        }

        private void RestartTimers()
        {
            Stop();

            if (_settings.IsBlinkReminderEnabled)
            {
                _blinkTimer.Start();
            }

            if (_settings.Is202020Enabled)
            {
                _smallBreakTimer.Start();
            }

            if (_settings.IsLongBreakEnabled)
            {
                _longBreakTimer.Start();
                if (_settings.NotifyBeforeLongBreak)
                {
                    _longBreakWarningTimer.Start();
                }
            }

            _activityMonitor.Start();
        }

        private void BlinkTimer_Tick(object sender, EventArgs e)
        {
            if (!_settings.IsBlinkReminderEnabled || _isInBreak) return;

            _activeMinutesForProbabilityIncrease++;
            if (_activeMinutesForProbabilityIncrease >= _settings.BlinkProbabilityIncreaseInterval)
            {
                _currentBlinkProbability += _settings.BlinkProbabilityIncrease;
                _currentBlinkProbability = Math.Min(_currentBlinkProbability, 100);
                _activeMinutesForProbabilityIncrease = 0;
            }

            int randomNumber = _random.Next(0, 100);
            if (randomNumber < _currentBlinkProbability)
            {
                var messages = _settings.BlinkReminderMessages;
                if (messages != null && messages.Length > 0)
                {
                    string message = messages[_random.Next(messages.Length)];
                    BlinkReminder?.Invoke(message);
                }
            }
        }

        private void SmallBreakTimer_Tick(object sender, EventArgs e)
        {
            if (!_settings.Is202020Enabled || _isInBreak) return;

            _activeMinutesForSmallBreak++;
            if (_activeMinutesForSmallBreak >= _settings.SmallBreakInterval)
            {
                var messages = _settings.SmallBreakMessages;
                string message = LanguageService.GetString("Break.Small.DefaultMessage");
                if (messages != null && messages.Length > 0)
                {
                    message = messages[_random.Next(messages.Length)];
                }
                StartBreak(LanguageService.GetString("Break.Small.Title"), message, _settings.SmallBreakDuration);
            }
        }

        private void LongBreakTimer_Tick(object sender, EventArgs e)
        {
            if (!_settings.IsLongBreakEnabled || _isInBreak) return;

            _activeMinutesForLongBreak++;
            if (_activeMinutesForLongBreak >= _settings.LongBreakInterval)
            {
                var messages = _settings.LongBreakMessages;
                string message = LanguageService.GetString("Break.Long.DefaultMessage");
                if (messages != null && messages.Length > 0)
                {
                    message = messages[_random.Next(messages.Length)];
                }
                StartBreak(LanguageService.GetString("Break.Long.Title"), message, _settings.LongBreakDuration * 60);
                _currentBlinkProbability = _settings.BlinkInitialProbability;
                _activeMinutesForProbabilityIncrease = 0;
                _activeMinutesForSmallBreak = 0;
                _activeMinutesForLongBreak = 0;
                _longBreakWarningTimer.Stop();
            }
        }

        private void LongBreakWarningTimer_Tick(object sender, EventArgs e)
        {
            if (!_settings.NotifyBeforeLongBreak || !_settings.IsLongBreakEnabled || _isInBreak) return;

            int remainingMinutes = _settings.LongBreakInterval - _activeMinutesForLongBreak;
            if (remainingMinutes == 1)
            {
                LongBreakWarning?.Invoke(LanguageService.GetString("Notification.LongBreakWarning"));
            }
        }

        private void StartBreak(string title, string message, int durationSeconds)
        {
            if (_isInBreak) return;

            _isInBreak = true;
            _remainingSeconds = durationSeconds;

            bool useForcedBreak = _settings.ForcedBreak && durationSeconds >= 60;
            if (useForcedBreak)
            {
                ForcedBreakStarted?.Invoke(title, message, durationSeconds);
            }
            else
            {
                BreakStarted?.Invoke(title, message, durationSeconds);
            }

            _breakCountdownTimer.Start();
            _blinkTimer.Stop();
            _smallBreakTimer.Stop();
            _longBreakTimer.Stop();
            _longBreakWarningTimer.Stop();
        }

        private void BreakCountdownTimer_Tick(object sender, EventArgs e)
        {
            _remainingSeconds--;
            BreakCountdown?.Invoke(_remainingSeconds);

            if (_remainingSeconds <= 0)
            {
                EndBreak();
            }
        }

        private void EndBreak()
        {
            _isInBreak = false;
            _breakCountdownTimer.Stop();
            BreakEnded?.Invoke();
            RestartTimers();
        }
    }
}
