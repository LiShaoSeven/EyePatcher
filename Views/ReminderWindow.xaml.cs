using EyePatcher.Models;
using EyePatcher.Services;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace EyePatcher.Views
{
    public partial class ReminderWindow : Window
    {
        private DispatcherTimer _closeTimer;
        private int _durationSeconds;
        private int _remainingSeconds;

        public event Action Skip;

        public ReminderWindow(string title, string message, int durationSeconds)
        {
            InitializeComponent();
            TitleText.Text = title;
            MessageText.Text = message;
            _durationSeconds = durationSeconds;
            _remainingSeconds = durationSeconds;
            UpdateCountdown(durationSeconds);
            InitializeTimer();
        }

        public ReminderWindow(string title, string message, int durationSeconds, Settings settings)
        {
            InitializeComponent();
            TitleText.Text = title;
            MessageText.Text = message;
            _durationSeconds = durationSeconds;
            _remainingSeconds = durationSeconds;
            ApplyCustomColors(settings);
            ApplyTheme(settings.ThemeStyle);
            ResourceIcon.Source = IconService.GetRandomResourceIcon();
            SkipButton.Content = LanguageService.GetString("Break.Skip");
            SkipButton.Visibility = settings.AllowSkipBreak ? Visibility.Visible : Visibility.Collapsed;
            UpdateCountdown(durationSeconds);
            InitializeTimer();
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
                MainBorder.BorderThickness = new Thickness(settings.WindowBorderThickness);
                SkipButton.BorderBrush = new SolidColorBrush(borderColor);
                SkipButton.BorderThickness = new Thickness(settings.WindowBorderThickness);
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
                MainBorder.CornerRadius = new CornerRadius(8);
            }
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
            UpdateCountdown(_remainingSeconds);

            if (_remainingSeconds <= 0)
            {
                CloseWindow();
            }
        }

        public void UpdateCountdown(int seconds)
        {
            Dispatcher.Invoke(() =>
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
            });
        }

        private void CloseWindow()
        {
            _closeTimer?.Stop();
            Skip?.Invoke();
            Dispatcher.Invoke(() => Close());
        }

        private void SkipButton_Click(object sender, RoutedEventArgs e)
        {
            CloseWindow();
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            _closeTimer?.Stop();
            base.OnClosing(e);
        }
    }
}
