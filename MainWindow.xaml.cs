using EyePatcher.Models;
using EyePatcher.Services;
using EyePatcher.Views;
using System;
using System.Windows;
using System.Windows.Threading;

namespace EyePatcher
{
    public partial class MainWindow : Window
    {
        private Settings _settings;
        private ScreenService _screenService;
        private ReminderService _reminderService;
        private ActivityMonitorService _activityMonitor;
        private TrayIconService _trayIconService;
        private ReminderWindow _currentBreakWindow;
        private ForcedBreakWindow _currentForcedBreakWindow;
        private BlinkReminderWindow _currentBlinkWindow;
        private System.Collections.Generic.List<FloatingBlinkWindow> _floatingWindows = new System.Collections.Generic.List<FloatingBlinkWindow>();

        private DispatcherTimer _runTimeTimer;
        private DispatcherTimer _systemNotificationTimer;
        private int _runTimeSeconds = 0;
        private int _pauseSeconds = 0;
        private bool _isPaused = false;
        private int _remainingProbabilityIncreaseMinutes = 10;
        private DateTime _startTime;

        public MainWindow()
        {
            LoadSettings();
            InitializeComponent();

            ApplyResourceIcons();
            UpdateLanguageUI();
            Title = LanguageService.GetString("App.Title");

            WarmthSlider.ValueChanged += WarmthSlider_ValueChanged;

            _startTime = DateTime.Now;
            InitializeServices();
            InitializeRunTimeTimer();
            InitializeSystemNotificationTimer();
            UpdateUI();

            Loaded += MainWindow_Loaded;
            
            LanguageService.LanguageChanged += LanguageService_LanguageChanged;
        }

        private void LanguageService_LanguageChanged()
        {
            UpdateLanguageUI();
            UpdateUI();
            Title = LanguageService.GetString("App.Title");
        }

        private void UpdateLanguageUI()
        {
            TitleText.Text = LanguageService.GetString("App.Title");
            SubtitleText.Text = LanguageService.GetString("App.Subtitle");
            SmallBreakBtnText.Text = LanguageService.GetString("Btn.SmallBreak");
            LongBreakBtnText.Text = LanguageService.GetString("Btn.LongBreak");
            CreateFloatingBtnText.Text = LanguageService.GetString("Btn.CreateFloating");
            ClearFloatingBtnText.Text = LanguageService.GetString("Btn.ClearFloating");
            EyeProtectionText.Text = LanguageService.GetString("Btn.EyeProtection");
            WarmthLabel.Content = LanguageService.GetString("Settings.Warmth");
            WarmthColdText.Text = LanguageService.GetString("Settings.WarmthCold");
            WarmthWarmText.Text = LanguageService.GetString("Settings.WarmthWarm");
            PauseBtnText.Text = LanguageService.GetString("Btn.Pause");
            StopBtnText.Text = LanguageService.GetString("Btn.Stop");
            StatusTitleLabel.Content = LanguageService.GetString("Status.Title");
            ActiveTimeLabel.Text = LanguageService.GetString("Status.ActiveTime") + ": ";
            RunTimeLabel.Text = LanguageService.GetString("Status.RunTime") + ": ";
            SmallBreakLabel.Text = LanguageService.GetString("Status.SmallBreak") + ": ";
            LongBreakLabel.Text = LanguageService.GetString("Status.LongBreak") + ": ";
            PauseStatusLabel.Text = LanguageService.GetString("Status.PauseStatus") + ": ";
            NextProbabilityLabel.Text = LanguageService.GetString("Status.NextProbability") + ": ";
            SettingsBtnText.Text = LanguageService.GetString("Btn.Settings");
            MinimizeBtnText.Text = LanguageService.GetString("Btn.Minimize");
            BottomText.Text = LanguageService.GetString("Bottom.Text");
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
        }

        private void ApplyResourceIcons()
        {
            ResourceIcon.Source = IconService.GetRandomResourceIcon();
            MoonIcon.Source = IconService.LoadResourceIcon("moon");
            PauseIcon.Source = IconService.LoadResourceIcon("stop");
            StopIcon.Source = IconService.LoadResourceIcon("over");
            SmallBreakIcon.Source = IconService.LoadResourceIcon("small");
            LongBreakIcon.Source = IconService.LoadResourceIcon("big");
            CreateFloatingIcon.Source = IconService.LoadResourceIcon("new");
            ClearFloatingIcon.Source = IconService.LoadResourceIcon("delete");
            SettingsIcon.Source = IconService.LoadResourceIcon("setting");
            BottomIcon.Source = IconService.LoadResourceIcon("bottom");
            StatIcon.Source = IconService.LoadResourceIcon("stat");
            ActiveTimeIcon.Source = IconService.LoadResourceIcon("activetime");
            RunTimeIcon.Source = IconService.LoadResourceIcon("runtime");
            SmallBreakStatusIcon.Source = IconService.LoadResourceIcon("small");
            LongBreakStatusIcon.Source = IconService.LoadResourceIcon("big");
            PauseStatusIcon.Source = IconService.LoadResourceIcon("stop");
            SettingsIcon.Source = IconService.LoadResourceIcon("setting");
            MinimizeIcon.Source = IconService.LoadResourceIcon("minimize");
            BottomIcon.Source = IconService.LoadResourceIcon("bottom");
        }

        private void LoadSettings()
        {
            _settings = Helpers.SettingsManager.LoadSettings();
        }

        private void InitializeServices()
        {
            _screenService = new ScreenService();
            _activityMonitor = new ActivityMonitorService(_settings.ActivityCheckInterval, _settings.StopTimerWhenIdle);
            _reminderService = new ReminderService(_settings, _activityMonitor);
            _trayIconService = new TrayIconService(this);

            _reminderService.BlinkReminder += OnBlinkReminder;
            _reminderService.BreakStarted += OnBreakStarted;
            _reminderService.ForcedBreakStarted += OnForcedBreakStarted;
            _reminderService.BreakCountdown += OnBreakCountdown;
            _reminderService.BreakEnded += OnBreakEnded;
            _reminderService.ActiveMinutesUpdated += OnActiveMinutesUpdated;
            _reminderService.LongBreakWarning += OnLongBreakWarning;

            _trayIconService.ShowMainWindow += ShowWindow;
            _trayIconService.Exit += ExitApplication;
            _trayIconService.ShowSettings += ShowSettingsWindow;
            _trayIconService.TogglePause += TogglePause;

            if (_settings.IsEyeProtectionEnabled)
            {
                ApplyEyeProtection();
            }

            _reminderService.Start();
        }

        private void InitializeRunTimeTimer()
        {
            _runTimeTimer = new DispatcherTimer();
            _runTimeTimer.Interval = TimeSpan.FromSeconds(1);
            _runTimeTimer.Tick += RunTimeTimer_Tick;
            _runTimeTimer.Start();
        }

        private void InitializeSystemNotificationTimer()
        {
            _systemNotificationTimer = new DispatcherTimer();
            _systemNotificationTimer.Interval = TimeSpan.FromMinutes(_settings.SystemNotificationInterval);
            _systemNotificationTimer.Tick += SystemNotificationTimer_Tick;
            if (_settings.IsSystemNotificationEnabled)
            {
                _systemNotificationTimer.Start();
            }
        }

        private void SystemNotificationTimer_Tick(object sender, EventArgs e)
        {
            if (!_isPaused && _settings.IsSystemNotificationEnabled)
            {
                ShowRandomSystemNotification();
            }
        }

        private void ShowRandomSystemNotification()
        {
            var messages = _settings.SystemNotificationMessages;
            if (messages != null && messages.Length > 0)
            {
                var random = new Random();
                string message = messages[random.Next(messages.Length)];
                _trayIconService.ShowBalloonTip(LanguageService.GetString("Notification.System"), message, System.Windows.Forms.ToolTipIcon.Info);
            }
        }

        private void RunTimeTimer_Tick(object sender, EventArgs e)
        {
            _runTimeSeconds++;
            UpdateRunTimeDisplay();
            UpdateProbabilityCountdown();
            UpdateBreakCountdownDisplay();
            
            if (_isPaused)
            {
                _pauseSeconds++;
                PauseInfoText.Text = string.Format(LanguageService.GetString("Tooltip.PauseInfo"), _pauseSeconds, LanguageService.GetString("Time.Second"));
            }
        }

        private void UpdateRunTimeDisplay()
        {
            int minutes = _runTimeSeconds / 60;
            int hours = minutes / 60;
            int remainingMinutes = minutes % 60;

            string hourUnit = LanguageService.GetString("Time.Hour");
            string minuteUnit = LanguageService.GetString("Time.Minute");
            if (hours > 0)
            {
                RunTimeText.Text = $"{hours}{hourUnit}{remainingMinutes}{minuteUnit}";
            }
            else
            {
                RunTimeText.Text = $"{minutes}{minuteUnit}";
            }
        }

        private void UpdateProbabilityCountdown()
        {
            if (!_isPaused)
            {
                _remainingProbabilityIncreaseMinutes--;
                if (_remainingProbabilityIncreaseMinutes <= 0)
                {
                    _remainingProbabilityIncreaseMinutes = _settings.BlinkProbabilityIncreaseInterval;
                }
            }
        }

        private void UpdateUI()
        {
            EyeProtectionToggle.IsChecked = _settings.IsEyeProtectionEnabled;
            WarmthSlider.Value = _settings.ScreenWarmth;
            WarmthValue.Text = $"{_settings.ScreenWarmth}%";

            SmallBreakStatus.Text = _settings.Is202020Enabled ? LanguageService.GetString("Status.Enabled") : LanguageService.GetString("Status.Disabled");
            LongBreakStatus.Text = _settings.IsLongBreakEnabled ? LanguageService.GetString("Status.Enabled") : LanguageService.GetString("Status.Disabled");

            PauseStatusText.Text = LanguageService.GetString("Status.NotPaused");
            PauseInfoText.Text = string.Format(LanguageService.GetString("Tooltip.PauseInfo"), 0, LanguageService.GetString("Time.Second"));

            ApplyResourceIcons();
        }

        private void ApplyEyeProtection()
        {
            _screenService.ApplyWarmFilter(_settings.ScreenWarmth);
            _trayIconService.UpdateEyeProtectionStatus(true);
            EyeProtectionText.Text = "护眼色模式";
        }

        private void RemoveEyeProtection()
        {
            _screenService.RestoreNormal();
            _trayIconService.UpdateEyeProtectionStatus(false);
            EyeProtectionText.Text = "护眼色已关闭";
        }

        private void ToggleEyeProtection()
        {
            if (_screenService.IsWarmModeActive)
            {
                RemoveEyeProtection();
                EyeProtectionToggle.IsChecked = false;
                _settings.IsEyeProtectionEnabled = false;
            }
            else
            {
                ApplyEyeProtection();
                EyeProtectionToggle.IsChecked = true;
                _settings.IsEyeProtectionEnabled = true;
            }
            SaveSettings();
        }

        private void EyeProtectionToggle_Checked(object sender, RoutedEventArgs e)
        {
            ApplyEyeProtection();
            _settings.IsEyeProtectionEnabled = true;
            SaveSettings();
        }

        private void EyeProtectionToggle_Unchecked(object sender, RoutedEventArgs e)
        {
            RemoveEyeProtection();
            _settings.IsEyeProtectionEnabled = false;
            SaveSettings();
        }

        private void WarmthSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_settings == null) return;
            if (WarmthSlider == null || WarmthValue == null) return;

            _settings.ScreenWarmth = (int)WarmthSlider.Value;
            WarmthValue.Text = $"{_settings.ScreenWarmth}%";

            if (_screenService != null && _screenService.IsWarmModeActive)
            {
                _screenService.ApplyWarmFilter(_settings.ScreenWarmth);
            }
            SaveSettings();
        }

        private void PauseBtn_Click(object sender, RoutedEventArgs e)
        {
            TogglePause();
        }

        private void TogglePause()
        {
            if (_isPaused)
            {
                ResumeEyeProtection();
            }
            else
            {
                PauseEyeProtection();
            }
        }

        private void PauseEyeProtection()
        {
            _isPaused = true;
            _pauseSeconds = 0;
            PauseBtnText.Text = LanguageService.GetString("Btn.Resume");
            PauseIcon.Source = IconService.StartIcon;
            PauseBtn.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(227, 242, 253));
            PauseStatusText.Text = LanguageService.GetString("Status.Paused");
            PauseStatusText.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(244, 67, 54));
            _trayIconService.ShowBalloonTip(LanguageService.GetString("Notification.Paused"), LanguageService.GetString("Notification.PausedDesc"));
        }

        private void ResumeEyeProtection()
        {
            _isPaused = false;
            PauseBtnText.Text = LanguageService.GetString("Btn.Pause");
            PauseIcon.Source = IconService.StopIcon;
            PauseBtn.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 243, 224));
            PauseStatusText.Text = LanguageService.GetString("Status.NotPaused");
            PauseStatusText.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(76, 175, 80));
            PauseInfoText.Text = string.Format(LanguageService.GetString("Tooltip.PauseInfo"), 0, LanguageService.GetString("Time.Second"));
            _trayIconService.ShowBalloonTip(LanguageService.GetString("Notification.Resumed"), LanguageService.GetString("Notification.ResumedDesc"));
        }

        private void StopBtn_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                LanguageService.GetString("Msg.ConfirmStop"),
                LanguageService.GetString("Msg.ConfirmStopTitle"),
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                ExitApplication();
            }
        }

        private void SmallBreakNowBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!_isPaused)
            {
                if (_reminderService.IsInBreak)
                {
                    MessageBox.Show(LanguageService.GetString("Msg.AlreadyInBreak"), LanguageService.GetString("Msg.Info"), MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                _reminderService.SkipBreak();
                var random = new Random();
                var messages = _settings.SmallBreakMessages;
                string message = LanguageService.GetString("Break.Small.DefaultMessage");
                if (messages != null && messages.Length > 0)
                {
                    message = messages[random.Next(messages.Length)];
                }
                _reminderService.StartManualBreak(LanguageService.GetString("Btn.SmallBreak"), message, _settings.SmallBreakDuration);
            }
            else
            {
                MessageBox.Show(LanguageService.GetString("Msg.PausedWarning"), LanguageService.GetString("Msg.Info"), MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void LongBreakNowBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!_isPaused)
            {
                if (_reminderService.IsInBreak)
                {
                    MessageBox.Show(LanguageService.GetString("Msg.AlreadyInBreak"), LanguageService.GetString("Msg.Info"), MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                _reminderService.SkipBreak();
                var random = new Random();
                var messages = _settings.LongBreakMessages;
                string message = LanguageService.GetString("Break.Long.DefaultMessage");
                if (messages != null && messages.Length > 0)
                {
                    message = messages[random.Next(messages.Length)];
                }
                int durationSeconds = _settings.LongBreakDuration * 60;
                _reminderService.StartManualBreak(LanguageService.GetString("Btn.LongBreak"), message, durationSeconds);
            }
            else
            {
                MessageBox.Show(LanguageService.GetString("Msg.PausedWarning"), LanguageService.GetString("Msg.Info"), MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void CreateFloatingBtn_Click(object sender, RoutedEventArgs e)
        {
            var floatingWindow = new FloatingBlinkWindow(_settings);
            _floatingWindows.Add(floatingWindow);
            floatingWindow.Show();
            floatingWindow.Closed += (s, args) => _floatingWindows.Remove(floatingWindow);
        }

        private void ClearFloatingBtn_Click(object sender, RoutedEventArgs e)
        {
            foreach (var window in _floatingWindows.ToArray())
            {
                window.Stop();
            }
            _floatingWindows.Clear();
        }

        private void SettingsBtn_Click(object sender, RoutedEventArgs e)
        {
            ShowSettingsWindow();
        }

        private void MinimizeBtn_Click(object sender, RoutedEventArgs e)
        {
            Hide();
        }

        private void ShowSettingsWindow()
        {
            var settingsWindow = new SettingsWindow(_settings);
            if (settingsWindow.ShowDialog() == true)
            {
                UpdateUI();
                _reminderService.UpdateSettings(_settings);
                _activityMonitor.UpdateStopTimerWhenIdle(_settings.StopTimerWhenIdle);

                if (_settings.IsEyeProtectionEnabled && !_screenService.IsWarmModeActive)
                {
                    ApplyEyeProtection();
                }
                else if (!_settings.IsEyeProtectionEnabled && _screenService.IsWarmModeActive)
                {
                    RemoveEyeProtection();
                }

                ApplyResourceIcons();
                SaveSettings();
            }
        }

        private void OnBlinkReminder(string message)
        {
            if (!_isPaused)
            {
                _currentBlinkWindow = new BlinkReminderWindow(_settings);
                _currentBlinkWindow.Show();
            }
        }

        private void OnBreakStarted(string title, string message, int durationSeconds)
        {
            if (_currentBreakWindow != null)
            {
                _currentBreakWindow.Close();
                _currentBreakWindow = null;
            }
            _currentBreakWindow = new ReminderWindow(title, message, durationSeconds, _settings);
            _currentBreakWindow.Skip += () => _reminderService.SkipBreak();
            _currentBreakWindow.Show();
        }

        private void OnForcedBreakStarted(string title, string message, int durationSeconds)
        {
            if (_currentForcedBreakWindow != null)
            {
                _currentForcedBreakWindow.Close();
                _currentForcedBreakWindow = null;
            }
            _currentForcedBreakWindow = new ForcedBreakWindow(title, message, durationSeconds, _settings);
            _currentForcedBreakWindow.Closed += (s, e) =>
            {
                _currentForcedBreakWindow = null;
                _reminderService.SkipBreak();
            };
            _currentForcedBreakWindow.Show();
        }

        private void OnBreakCountdown(int seconds)
        {
        }

        private void OnBreakEnded()
        {
            if (_currentBreakWindow != null)
            {
                _currentBreakWindow.Close();
                _currentBreakWindow = null;
            }
            if (_currentForcedBreakWindow != null)
            {
                _currentForcedBreakWindow.Close();
                _currentForcedBreakWindow = null;
            }
        }

        private void OnLongBreakWarning(string message)
        {
            if (!_isPaused && _settings.NotifyBeforeLongBreak)
            {
                _trayIconService.ShowBalloonTip(LanguageService.GetString("Notification.LongBreakWarning"), message, System.Windows.Forms.ToolTipIcon.Info);
            }
        }

        private void OnActiveMinutesUpdated(int activeMinutes)
        {
            ActiveTimeText.Text = $"{activeMinutes}{LanguageService.GetString("Time.Minute")}";
        }

        private void UpdateBreakCountdownDisplay()
        {
            if (_reminderService != null)
            {
                int smallBreakRemaining = _settings.SmallBreakInterval - _reminderService.ActiveMinutesForSmallBreak;
                int longBreakRemaining = _settings.LongBreakInterval - _reminderService.ActiveMinutesForLongBreak;

                string minuteUnit = LanguageService.GetString("Time.Minute");
                string comingSoon = LanguageService.GetString("Time.ComingSoon");

                if (smallBreakRemaining > 0)
                {
                    SmallBreakCountdown.Text = $"({smallBreakRemaining}{minuteUnit}{LanguageService.GetString("Time.Later")})";
                }
                else
                {
                    SmallBreakCountdown.Text = $"({comingSoon})";
                }

                if (longBreakRemaining > 0)
                {
                    LongBreakCountdown.Text = $"({longBreakRemaining}{minuteUnit}{LanguageService.GetString("Time.Later")})";
                }
                else
                {
                    LongBreakCountdown.Text = $"({comingSoon})";
                }
            }
        }

        private void SaveSettings()
        {
            Helpers.SettingsManager.SaveSettings(_settings);
        }

        private void ShowWindow()
        {
            Show();
            WindowState = WindowState.Normal;
        }

        private void ExitApplication()
        {
            _runTimeTimer?.Stop();
            _systemNotificationTimer?.Stop();
            _reminderService?.Stop();
            _screenService?.RestoreNormal();
            _trayIconService?.Dispose();
            Application.Current.Shutdown();
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = true;
            Hide();
        }

        protected override void OnClosed(EventArgs e)
        {
            _runTimeTimer?.Stop();
            _systemNotificationTimer?.Stop();
            _trayIconService?.Dispose();
            base.OnClosed(e);
        }
    }
}
