using EyePatcher.Models;
using EyePatcher.Helpers;
using EyePatcher.Services;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace EyePatcher.Views
{
    public partial class ForcedBreakWindow : Window
    {
        private int _remainingSeconds;
        private DispatcherTimer _timer;
        private Settings _settings;

        public ForcedBreakWindow(string title, string message, int durationSeconds, Settings settings)
        {
            InitializeComponent();
            _settings = settings;
            _remainingSeconds = durationSeconds;

            TitleText.Text = title;
            MessageText.Text = message;
            ApplyCustomColors(settings);
            ApplyTheme(settings.ThemeStyle);
            ResourceIcon.Source = IconService.GetRandomResourceIcon();
            UpdateCountdown(durationSeconds);

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        private void ApplyCustomColors(Settings settings)
        {
            try
            {
                var bgColor = (Color)ColorConverter.ConvertFromString(settings.BreakWindowBgColor);
                var borderColor = (Color)ColorConverter.ConvertFromString(settings.BreakWindowBorderColor);
                var textColor = (Color)ColorConverter.ConvertFromString(settings.BreakWindowTextColor);

                MainBorder.Background = new SolidColorBrush(bgColor);
                MainBorder.BorderBrush = new SolidColorBrush(borderColor);
                TitleText.Foreground = new SolidColorBrush(textColor);
                MessageText.Foreground = new SolidColorBrush(Color.FromArgb(200, textColor.R, textColor.G, textColor.B));
                CountdownText.Foreground = new SolidColorBrush(textColor);
            }
            catch
            {
            }
        }

        private void ApplyTheme(string theme)
        {
            if (theme == "Square")
            {
                MainBorder.CornerRadius = new CornerRadius(0);
            }
            else
            {
                MainBorder.CornerRadius = new CornerRadius(0);
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _remainingSeconds--;
            UpdateCountdown(_remainingSeconds);

            if (_remainingSeconds <= 0)
            {
                CloseWindow();
            }
        }

        private void UpdateCountdown(int seconds)
        {
            if (seconds > 60)
            {
                var minutes = seconds / 60;
                var remainingSeconds = seconds % 60;
                string minuteUnit = LanguageService.GetString("Time.Minute");
                string secondUnit = LanguageService.GetString("Time.Second");
                CountdownText.Text = $"{minutes}{minuteUnit} {remainingSeconds}{secondUnit}";
            }
            else
            {
                CountdownText.Text = $"{seconds}{LanguageService.GetString("Time.Second")}";
            }
        }

        private void CloseWindow()
        {
            _timer?.Stop();
            Dispatcher.Invoke(() => Close());
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            _timer?.Stop();
            base.OnClosing(e);
        }
    }
}
