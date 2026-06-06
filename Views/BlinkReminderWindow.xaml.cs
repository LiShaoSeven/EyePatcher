using EyePatcher.Models;
using EyePatcher.Services;
using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace EyePatcher.Views
{
    public partial class BlinkReminderWindow : Window
    {
        private DispatcherTimer _closeTimer;
        private int _durationSeconds;
        private int _remainingSeconds;

        public event Action ReminderClosed;

        public BlinkReminderWindow(Settings settings)
        {
            InitializeComponent();
            _durationSeconds = settings.BlinkReminderDuration;
            _remainingSeconds = settings.BlinkReminderDuration;
            
            var random = new Random();
            var messages = settings.BlinkReminderMessages;
            if (messages != null && messages.Length > 0)
            {
                MessageText.Text = messages[random.Next(messages.Length)];
            }
            
            ApplyCustomColors(settings);
            ApplyTheme(settings.ThemeStyle);
            ResourceIcon.Source = IconService.GetRandomResourceIcon();
            UpdateCloseInfo();
            PositionWindow();
            InitializeTimer();
        }

        public BlinkReminderWindow(string message, int durationSeconds)
        {
            InitializeComponent();
            _durationSeconds = durationSeconds;
            _remainingSeconds = durationSeconds;
            MessageText.Text = message;
            UpdateCloseInfo();
            PositionWindow();
            InitializeTimer();
        }

        private void ApplyCustomColors(Settings settings)
        {
            try
            {
                var bgColor = (Color)ColorConverter.ConvertFromString(settings.BlinkReminderBgColor);
                var borderColor = (Color)ColorConverter.ConvertFromString(settings.BlinkReminderBorderColor);
                var textColor = (Color)ColorConverter.ConvertFromString(settings.BlinkReminderTextColor);

                ReminderBorder.Background = new SolidColorBrush(bgColor);
                ReminderBorder.BorderBrush = new SolidColorBrush(borderColor);
                ReminderBorder.BorderThickness = new Thickness(settings.WindowBorderThickness);
                MessageText.Foreground = new SolidColorBrush(textColor);
                Opacity = settings.BlinkReminderOpacity;
            }
            catch
            {
            }
        }

        private void ApplyTheme(string theme)
        {
            if (theme == "Square")
            {
                ReminderBorder.CornerRadius = new CornerRadius(0);
            }
            else
            {
                ReminderBorder.CornerRadius = new CornerRadius(8);
            }
        }

        private void PositionWindow()
        {
            double screenWidth = SystemParameters.PrimaryScreenWidth;
            double screenHeight = SystemParameters.PrimaryScreenHeight;
            Left = (screenWidth - Width) / 2;
            Top = 10;
        }

        private void InitializeTimer()
        {
            _closeTimer = new DispatcherTimer();
            _closeTimer.Interval = TimeSpan.FromSeconds(1);
            _closeTimer.Tick += CloseTimer_Tick;
            _closeTimer.Start();
        }

        private void CloseTimer_Tick(object sender, EventArgs e)
        {
            _remainingSeconds--;
            UpdateCloseInfo();
            
            if (_remainingSeconds <= 0)
            {
                CloseWindow();
            }
        }

        private void UpdateCloseInfo()
        {
            CloseInfo.Text = string.Format(LanguageService.GetString("Blink.CloseInfo"), _remainingSeconds, LanguageService.GetString("Time.Second"));
        }

        private void CloseWindow()
        {
            _closeTimer?.Stop();
            ReminderClosed?.Invoke();
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            _closeTimer?.Stop();
            base.OnClosed(e);
        }
    }
}
