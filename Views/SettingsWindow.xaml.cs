using EyePatcher.Models;
using EyePatcher.Helpers;
using EyePatcher.Services;
using Microsoft.Win32;
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace EyePatcher.Views
{
    public partial class SettingsWindow : Window
    {
        public Settings Settings { get; private set; }

        public SettingsWindow(Settings settings)
        {
            InitializeComponent();
            Settings = settings;
            LoadSettings();
            SetupEventHandlers();
            UpdateColorButtons();
            InitializeLanguageComboBox();
            UpdateLanguageUI();
            LanguageService.LanguageChanged += LanguageService_LanguageChanged;
        }

        private void LanguageService_LanguageChanged()
        {
            UpdateLanguageUI();
            Title = LanguageService.GetString("Settings.Title");
        }

        private void UpdateLanguageUI()
        {
            Title = LanguageService.GetString("Settings.Title");
            SettingsTitle.Text = LanguageService.GetString("Settings.Title");
            EyeProtectionGroupBox.Header = LanguageService.GetString("Settings.EyeProtection");
            EyeProtectionEnabled.Content = LanguageService.GetString("Settings.EnableEyeProtection");
            
            BlinkReminderGroupBox.Header = LanguageService.GetString("Settings.BlinkReminder");
            BlinkReminderEnabled.Content = LanguageService.GetString("Settings.EnableBlinkReminder");
            BlinkDurationLabel.Content = LanguageService.GetString("Settings.BlinkDuration");
            BlinkInitialProbLabel.Content = LanguageService.GetString("Settings.BlinkInitialProbability");
            BlinkProbIncreaseLabel.Content = LanguageService.GetString("Settings.BlinkProbabilityIncrease");
            BlinkProbIntervalLabel.Content = LanguageService.GetString("Settings.BlinkProbabilityInterval");
            FloatingWindowLabel.Content = LanguageService.GetString("Settings.FloatingWindow");
            FloatingSpeedLabel.Content = LanguageService.GetString("Settings.FloatingSpeed");
            FloatingSpeedHint.Content = LanguageService.GetString("Settings.FloatingSpeedHint");
            
            SmallBreakGroupBox.Header = LanguageService.GetString("Settings.SmallBreak");
            SmallBreakEnabled.Content = LanguageService.GetString("Settings.EnableSmallBreak");
            SmallBreakIntervalLabel.Content = LanguageService.GetString("Settings.SmallBreakInterval");
            SmallBreakDurationLabel.Content = LanguageService.GetString("Settings.SmallBreakDuration");
            LongBreakEnabled.Content = LanguageService.GetString("Settings.EnableLongBreak");
            LongBreakIntervalLabel.Content = LanguageService.GetString("Settings.LongBreakInterval");
            LongBreakDurationLabel.Content = LanguageService.GetString("Settings.LongBreakDuration");
            
            ActivityDetectionGroupBox.Header = LanguageService.GetString("Settings.ActivityDetection");
            ActivityIntervalLabel.Content = LanguageService.GetString("Settings.ActivityCheckInterval");
            ActivityIntervalHint.Content = LanguageService.GetString("Settings.ActivityCheckHint");
            StopTimerWhenIdle.Content = LanguageService.GetString("Settings.StopTimerWhenIdle");
            
            StartupGroupBox.Header = LanguageService.GetString("Settings.Startup");
            StartMinimized.Content = LanguageService.GetString("Settings.StartMinimized");
            RunOnStartup.Content = LanguageService.GetString("Settings.RunOnStartup");
            
            SystemNotificationGroupBox.Header = LanguageService.GetString("Settings.SystemNotification");
            SystemNotificationEnabled.Content = LanguageService.GetString("Settings.EnableSystemNotification");
            NotificationIntervalLabel.Content = LanguageService.GetString("Settings.SystemNotificationInterval");
            
            BreakGroupBox.Header = LanguageService.GetString("Settings.Break");
            AllowSkipBreak.Content = LanguageService.GetString("Settings.AllowSkipBreak");
            ForcedBreak.Content = LanguageService.GetString("Settings.ForcedBreak");
            NotifyBeforeLongBreak.Content = LanguageService.GetString("Settings.NotifyBeforeLongBreak");
            
            AppearanceGroupBox.Header = LanguageService.GetString("Settings.Appearance");
            BlinkColorLabel.Content = LanguageService.GetString("Settings.BlinkReminderColor");
            BgColorLabel.Content = LanguageService.GetString("Settings.BackgroundColor");
            BorderColorLabel.Content = LanguageService.GetString("Settings.BorderColor");
            TextColorLabel.Content = LanguageService.GetString("Settings.TextColor");
            BreakColorLabel.Content = LanguageService.GetString("Settings.BreakWindowColor");
            BreakBgColorLabel.Content = LanguageService.GetString("Settings.BackgroundColor");
            BreakBorderColorLabel.Content = LanguageService.GetString("Settings.BorderColor");
            
            WindowAppearanceGroupBox.Header = LanguageService.GetString("Settings.WindowAppearance");
            BorderThicknessLabel.Content = LanguageService.GetString("Settings.WindowBorderThickness");
            BlinkOpacityLabel.Content = LanguageService.GetString("Settings.BlinkReminderOpacity");
            
            ThemeGroupBox.Header = LanguageService.GetString("Settings.Theme");
            ThemeStyleLabel.Content = LanguageService.GetString("Settings.ThemeStyle");
            ThemeSquare.Content = LanguageService.GetString("Settings.ThemeSquare");
            ThemeRounded.Content = LanguageService.GetString("Settings.ThemeRounded");
            ColorModeLabel.Content = LanguageService.GetString("Settings.ColorMode");
            ColorModeLight.Content = LanguageService.GetString("Settings.ColorModeLight");
            ColorModeDark.Content = LanguageService.GetString("Settings.ColorModeDark");
            
            LanguageGroupBox.Header = LanguageService.GetString("Settings.Language");
            LanguageLabel.Content = LanguageService.GetString("Settings.SelectLanguage");
            OpenLanguageFolderBtn.Content = LanguageService.GetString("Settings.OpenLanguageFolder");
            
            MessageGroupBox.Header = LanguageService.GetString("Settings.Messages");
            OpenMessagesBtn.Content = LanguageService.GetString("Settings.OpenMessages");
            
            DebugGroupBox.Header = LanguageService.GetString("Settings.Debug");
            TestBlinkBtn.Content = LanguageService.GetString("Settings.TestBlink");
            TestNotificationBtn.Content = LanguageService.GetString("Settings.TestNotification");
            
            OpenSourceLabel.Content = LanguageService.GetString("Settings.OpenSource");
            
            CancelBtn.Content = LanguageService.GetString("Btn.Cancel");
            SaveBtn.Content = LanguageService.GetString("Btn.Save");
        }

        private void LoadSettings()
        {
            EyeProtectionEnabled.IsChecked = Settings.IsEyeProtectionEnabled;
            ScreenWarmthSlider.Value = Settings.ScreenWarmth;
            ScreenWarmthValue.Text = $"{Settings.ScreenWarmth}%";

            BlinkReminderEnabled.IsChecked = Settings.IsBlinkReminderEnabled;
            BlinkReminderDuration.Text = Settings.BlinkReminderDuration.ToString();
            BlinkInitialProbability.Text = Settings.BlinkInitialProbability.ToString();
            BlinkProbabilityIncrease.Text = Settings.BlinkProbabilityIncrease.ToString();
            BlinkProbabilityIncreaseInterval.Text = Settings.BlinkProbabilityIncreaseInterval.ToString();
            FloatingWindowSpeedSlider.Value = Settings.FloatingWindowSpeed;
            FloatingWindowSpeedValue.Text = Settings.FloatingWindowSpeed.ToString("F1");

            SmallBreakEnabled.IsChecked = Settings.Is202020Enabled;
            SmallBreakInterval.Text = Settings.SmallBreakInterval.ToString();
            SmallBreakDuration.Text = Settings.SmallBreakDuration.ToString();

            LongBreakEnabled.IsChecked = Settings.IsLongBreakEnabled;
            LongBreakInterval.Text = Settings.LongBreakInterval.ToString();
            LongBreakDuration.Text = Settings.LongBreakDuration.ToString();

            ActivityCheckInterval.Text = Settings.ActivityCheckInterval.ToString();

            StartMinimized.IsChecked = Settings.StartMinimized;
            RunOnStartup.IsChecked = Settings.RunOnStartup;

            SystemNotificationEnabled.IsChecked = Settings.IsSystemNotificationEnabled;
            SystemNotificationInterval.Text = Settings.SystemNotificationInterval.ToString();

            AllowSkipBreak.IsChecked = Settings.AllowSkipBreak;
            StopTimerWhenIdle.IsChecked = Settings.StopTimerWhenIdle;
            NotifyBeforeLongBreak.IsChecked = Settings.NotifyBeforeLongBreak;
            ForcedBreak.IsChecked = Settings.ForcedBreak;

            // 恢复6个颜色为初始值
            BlinkBgColor.Text = "#FFE8F5E9";
            BlinkBorderColor.Text = "#FF4CAF50";
            BlinkTextColor.Text = "#2E7D32";
            BreakBgColor.Text = "#FFF3E0";
            BreakBorderColor.Text = "#FF9800";
            BreakTextColor.Text = "#E65100";

            WindowBorderThickness.Text = Settings.WindowBorderThickness.ToString();
            BlinkReminderOpacitySlider.Value = Settings.BlinkReminderOpacity;
            BlinkReminderOpacityValue.Text = Settings.BlinkReminderOpacity.ToString("F1");

            ThemeSquare.IsChecked = Settings.ThemeStyle == "Square";
            ThemeRounded.IsChecked = Settings.ThemeStyle == "Rounded";

            ColorModeLight.IsChecked = Settings.ColorMode == "Light";
            ColorModeDark.IsChecked = Settings.ColorMode == "Dark";

            LanguageComboBox.SelectedValue = Settings.Language;

            UpdateControlStates();
        }

        private void SetupEventHandlers()
        {
            EyeProtectionEnabled.Checked += (s, e) => UpdateControlStates();
            EyeProtectionEnabled.Unchecked += (s, e) => UpdateControlStates();
            BlinkReminderEnabled.Checked += (s, e) => UpdateControlStates();
            BlinkReminderEnabled.Unchecked += (s, e) => UpdateControlStates();
            SmallBreakEnabled.Checked += (s, e) => UpdateControlStates();
            SmallBreakEnabled.Unchecked += (s, e) => UpdateControlStates();
            LongBreakEnabled.Checked += (s, e) => UpdateControlStates();
            LongBreakEnabled.Unchecked += (s, e) => UpdateControlStates();
            SystemNotificationEnabled.Checked += (s, e) => UpdateControlStates();
            SystemNotificationEnabled.Unchecked += (s, e) => UpdateControlStates();
            ScreenWarmthSlider.ValueChanged += (s, e) =>
                ScreenWarmthValue.Text = $"{(int)ScreenWarmthSlider.Value}%";

            BlinkBgColor.TextChanged += (s, e) => UpdateColorButton(BlinkBgColorBtn, BlinkBgColor.Text);
            BlinkBorderColor.TextChanged += (s, e) => UpdateColorButton(BlinkBorderColorBtn, BlinkBorderColor.Text);
            BlinkTextColor.TextChanged += (s, e) => UpdateColorButton(BlinkTextColorBtn, BlinkTextColor.Text);
            BreakBgColor.TextChanged += (s, e) => UpdateColorButton(BreakBgColorBtn, BreakBgColor.Text);
            BreakBorderColor.TextChanged += (s, e) => UpdateColorButton(BreakBorderColorBtn, BreakBorderColor.Text);
            BreakTextColor.TextChanged += (s, e) => UpdateColorButton(BreakTextColorBtn, BreakTextColor.Text);
            BlinkReminderOpacitySlider.ValueChanged += (s, e) => BlinkReminderOpacityValue.Text = BlinkReminderOpacitySlider.Value.ToString("F1");
            FloatingWindowSpeedSlider.ValueChanged += (s, e) => FloatingWindowSpeedValue.Text = FloatingWindowSpeedSlider.Value.ToString("F1");
        }

        private void UpdateColorButtons()
        {
            UpdateColorButton(BlinkBgColorBtn, BlinkBgColor.Text);
            UpdateColorButton(BlinkBorderColorBtn, BlinkBorderColor.Text);
            UpdateColorButton(BlinkTextColorBtn, BlinkTextColor.Text);
            UpdateColorButton(BreakBgColorBtn, BreakBgColor.Text);
            UpdateColorButton(BreakBorderColorBtn, BreakBorderColor.Text);
            UpdateColorButton(BreakTextColorBtn, BreakTextColor.Text);
        }

        private void UpdateColorButton(Button button, string colorHex)
        {
            try
            {
                var color = (Color)ColorConverter.ConvertFromString(colorHex);
                button.Background = new SolidColorBrush(color);
                button.BorderBrush = new SolidColorBrush(Colors.Gray);
            }
            catch
            {
                button.Background = Brushes.Gray;
            }
        }

        private void OpenColorPicker(TextBox targetTextBox, Button targetButton)
        {
            var dlg = new System.Windows.Forms.ColorDialog();
            dlg.Color = System.Drawing.ColorTranslator.FromHtml(targetTextBox.Text);

            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                string hexColor = $"#{dlg.Color.A:X2}{dlg.Color.R:X2}{dlg.Color.G:X2}{dlg.Color.B:X2}";
                targetTextBox.Text = hexColor;
                UpdateColorButton(targetButton, hexColor);
            }
        }

        private void BlinkBgColorBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenColorPicker(BlinkBgColor, BlinkBgColorBtn);
        }

        private void BlinkBorderColorBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenColorPicker(BlinkBorderColor, BlinkBorderColorBtn);
        }

        private void BlinkTextColorBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenColorPicker(BlinkTextColor, BlinkTextColorBtn);
        }

        private void BreakBgColorBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenColorPicker(BreakBgColor, BreakBgColorBtn);
        }

        private void BreakBorderColorBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenColorPicker(BreakBorderColor, BreakBorderColorBtn);
        }

        private void BreakTextColorBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenColorPicker(BreakTextColor, BreakTextColorBtn);
        }

        private void InitializeLanguageComboBox()
        {
            LanguageComboBox.DisplayMemberPath = "NativeName";
            LanguageComboBox.SelectedValuePath = "Code";
            LanguageComboBox.ItemsSource = LanguageService.AvailableLanguages;
        }

        private void OpenLanguageFolderBtn_Click(object sender, RoutedEventArgs e)
        {
            string languageDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Language");
            if (!Directory.Exists(languageDir))
            {
                Directory.CreateDirectory(languageDir);
            }
            System.Diagnostics.Process.Start("explorer.exe", languageDir);
        }

        private void UpdateControlStates()
        {
            ScreenWarmthSlider.IsEnabled = EyeProtectionEnabled.IsChecked ?? false;

            BlinkReminderDuration.IsEnabled = BlinkReminderEnabled.IsChecked ?? false;
            BlinkInitialProbability.IsEnabled = BlinkReminderEnabled.IsChecked ?? false;
            BlinkProbabilityIncrease.IsEnabled = BlinkReminderEnabled.IsChecked ?? false;
            BlinkProbabilityIncreaseInterval.IsEnabled = BlinkReminderEnabled.IsChecked ?? false;

            SmallBreakInterval.IsEnabled = SmallBreakEnabled.IsChecked ?? false;
            SmallBreakDuration.IsEnabled = SmallBreakEnabled.IsChecked ?? false;

            LongBreakInterval.IsEnabled = LongBreakEnabled.IsChecked ?? false;
            LongBreakDuration.IsEnabled = LongBreakEnabled.IsChecked ?? false;

            SystemNotificationInterval.IsEnabled = SystemNotificationEnabled.IsChecked ?? false;
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Settings.IsEyeProtectionEnabled = EyeProtectionEnabled.IsChecked ?? false;
                Settings.ScreenWarmth = (int)ScreenWarmthSlider.Value;

                Settings.IsBlinkReminderEnabled = BlinkReminderEnabled.IsChecked ?? false;
                Settings.BlinkReminderDuration = int.Parse(BlinkReminderDuration.Text);
                Settings.BlinkInitialProbability = int.Parse(BlinkInitialProbability.Text);
                Settings.BlinkProbabilityIncrease = int.Parse(BlinkProbabilityIncrease.Text);
                Settings.BlinkProbabilityIncreaseInterval = int.Parse(BlinkProbabilityIncreaseInterval.Text);
                Settings.FloatingWindowSpeed = FloatingWindowSpeedSlider.Value;

                Settings.Is202020Enabled = SmallBreakEnabled.IsChecked ?? false;
                Settings.SmallBreakInterval = int.Parse(SmallBreakInterval.Text);
                Settings.SmallBreakDuration = int.Parse(SmallBreakDuration.Text);

                Settings.IsLongBreakEnabled = LongBreakEnabled.IsChecked ?? false;
                Settings.LongBreakInterval = int.Parse(LongBreakInterval.Text);
                Settings.LongBreakDuration = int.Parse(LongBreakDuration.Text);

                Settings.ActivityCheckInterval = int.Parse(ActivityCheckInterval.Text);

                Settings.StartMinimized = StartMinimized.IsChecked ?? false;
                Settings.RunOnStartup = RunOnStartup.IsChecked ?? false;

                Settings.IsSystemNotificationEnabled = SystemNotificationEnabled.IsChecked ?? false;
                Settings.SystemNotificationInterval = int.Parse(SystemNotificationInterval.Text);

                Settings.AllowSkipBreak = AllowSkipBreak.IsChecked ?? false;
                Settings.StopTimerWhenIdle = StopTimerWhenIdle.IsChecked ?? false;
                Settings.NotifyBeforeLongBreak = NotifyBeforeLongBreak.IsChecked ?? false;
                Settings.ForcedBreak = ForcedBreak.IsChecked ?? false;

                Settings.BlinkReminderBgColor = BlinkBgColor.Text;
                Settings.BlinkReminderBorderColor = BlinkBorderColor.Text;
                Settings.BlinkReminderTextColor = BlinkTextColor.Text;
                Settings.BreakWindowBgColor = BreakBgColor.Text;
                Settings.BreakWindowBorderColor = BreakBorderColor.Text;
                Settings.BreakWindowTextColor = BreakTextColor.Text;

                Settings.WindowBorderThickness = int.Parse(WindowBorderThickness.Text);
                Settings.BlinkReminderOpacity = BlinkReminderOpacitySlider.Value;

                Settings.ThemeStyle = ThemeSquare.IsChecked ?? false ? "Square" : "Rounded";
                Settings.ColorMode = ColorModeLight.IsChecked ?? false ? "Light" : "Dark";
                Settings.Language = LanguageComboBox.SelectedValue?.ToString() ?? "zh-CN";

                UpdateStartupRegistry();
                
                LanguageService.SetLanguage(Settings.Language);
                UpdateLanguageUI();

                App.ApplyTheme(Settings.ThemeStyle, Settings.ColorMode);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存设置失败: {ex.Message}", "错误",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void TestBlinkBtn_Click(object sender, RoutedEventArgs e)
        {
            var tempSettings = new Settings();
            tempSettings.BlinkReminderDuration = int.Parse(BlinkReminderDuration.Text);
            tempSettings.BlinkReminderBgColor = BlinkBgColor.Text;
            tempSettings.BlinkReminderBorderColor = BlinkBorderColor.Text;
            tempSettings.BlinkReminderTextColor = BlinkTextColor.Text;
            tempSettings.WindowBorderThickness = int.Parse(WindowBorderThickness.Text);
            tempSettings.BlinkReminderOpacity = BlinkReminderOpacitySlider.Value;
            tempSettings.ThemeStyle = ThemeSquare.IsChecked ?? false ? "Square" : "Rounded";
            tempSettings.ColorMode = ColorModeLight.IsChecked ?? false ? "Light" : "Dark";
            tempSettings.FloatingWindowSpeed = FloatingWindowSpeedSlider.Value;
            
            var blinkWindow = new BlinkReminderWindow(tempSettings);
            blinkWindow.Show();
        }

        private void TestNotificationBtn_Click(object sender, RoutedEventArgs e)
        {
            var messages = Settings.SystemNotificationMessages;
            if (messages != null && messages.Length > 0)
            {
                var random = new Random();
                string message = messages[random.Next(messages.Length)];
                System.Windows.Forms.NotifyIcon testNotify = new System.Windows.Forms.NotifyIcon();
                string basePath = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                string iconPath = System.IO.Path.Combine(basePath, "Res", "icon.ico");
                if (System.IO.File.Exists(iconPath))
                {
                    testNotify.Icon = new System.Drawing.Icon(iconPath);
                }
                else
                {
                    testNotify.Icon = System.Drawing.SystemIcons.Application;
                }
                testNotify.Visible = true;
                testNotify.ShowBalloonTip(3000, LanguageService.GetString("Notification.System"), message, System.Windows.Forms.ToolTipIcon.Info);
                System.Threading.Tasks.Task.Delay(5000).ContinueWith(_ => 
                {
                    testNotify.Dispose();
                });
            }
            else
            {
                MessageBox.Show("没有配置系统通知消息", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void OpenMessagesBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string settingsPath = SettingsManager.SettingsPath;
                if (!File.Exists(settingsPath))
                {
                    SettingsManager.SaveSettings(Settings);
                }
                System.Diagnostics.Process.Start("notepad.exe", settingsPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"打开配置文件失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateStartupRegistry()
        {
            var key = Registry.CurrentUser.OpenSubKey(
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true);

            if (key == null) return;

            if (Settings.RunOnStartup)
            {
                key.SetValue("EyePatcher",
                    System.Reflection.Assembly.GetExecutingAssembly().Location);
            }
            else
            {
                key.DeleteValue("EyePatcher", false);
            }
        }
    }
}
