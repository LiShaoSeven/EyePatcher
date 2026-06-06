using EyePatcher.Models;
using EyePatcher.Helpers;
using EyePatcher.Services;
using System;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace EyePatcher.Views
{
    public partial class FloatingBlinkWindow : Window
    {
        private IntPtr _hwnd;
        private double _x, _y;
        private double _vx, _vy;
        
        private double _screenWidth;
        private double _screenHeight;
        private double _windowWidth;
        private double _windowHeight;

        private Settings _settings;

        private DateTime _lastUpdate;
        private TimeSpan _frameInterval;

        public FloatingBlinkWindow(Settings settings = null)
        {
            InitializeComponent();
            _settings = settings;
            
            if (settings != null)
            {
                ApplySettings(settings);
            }
            
            Loaded += FloatingBlinkWindow_Loaded;
            Closing += FloatingBlinkWindow_Closing;
        }

        private void FloatingBlinkWindow_Loaded(object sender, RoutedEventArgs e)
        {
            SetupMovement();
        }

        private void FloatingBlinkWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            CompositionTarget.Rendering -= OnRendering;
        }

        private void ApplySettings(Settings settings)
        {
            try
            {
                var bgColor = (Color)ColorConverter.ConvertFromString(settings.BlinkReminderBgColor);
                var borderColor = (Color)ColorConverter.ConvertFromString(settings.BlinkReminderBorderColor);
                var textColor = (Color)ColorConverter.ConvertFromString(settings.BlinkReminderTextColor);

                MainBorder.Background = new SolidColorBrush(bgColor);
                MainBorder.BorderBrush = new SolidColorBrush(borderColor);
                MainBorder.BorderThickness = new Thickness(settings.WindowBorderThickness);
                MainBorder.CornerRadius = new CornerRadius(settings.ThemeStyle == "Square" ? 0 : 8);
                MessageText.Foreground = new SolidColorBrush(textColor);
                
                var messages = settings.BlinkReminderMessages;
                if (messages != null && messages.Length > 0)
                {
                    var random = new Random();
                    MessageText.Text = messages[random.Next(messages.Length)];
                }
                
                Opacity = settings.BlinkReminderOpacity * 0.7;
                ResourceIcon.Source = IconService.GetRandomResourceIcon();
            }
            catch
            {
            }
        }

        private void SetupMovement()
        {
            _hwnd = new WindowInteropHelper(this).Handle;
            WindowsServices.MakeWindowUnfocusable(_hwnd);

            _screenWidth = SystemParameters.PrimaryScreenWidth;
            _screenHeight = SystemParameters.PrimaryScreenHeight;
            
            UpdateLayout();
            _windowWidth = ActualWidth;
            _windowHeight = ActualHeight;

            var random = new Random();
            
            double speed = (_settings?.FloatingWindowSpeed ?? 3) * 0.5;
            double angle = random.NextDouble() * Math.PI * 2;
            
            _vx = Math.Cos(angle) * speed;
            _vy = Math.Sin(angle) * speed;

            _x = random.NextDouble() * (_screenWidth - _windowWidth);
            _y = random.NextDouble() * (_screenHeight - _windowHeight);
            
            Left = _x;
            Top = _y;

            _lastUpdate = DateTime.Now;
            _frameInterval = TimeSpan.FromMilliseconds(16.67);
            CompositionTarget.Rendering += OnRendering;
        }

        private void OnRendering(object sender, EventArgs e)
        {
            var now = DateTime.Now;
            var elapsed = now - _lastUpdate;
            
            if (elapsed < _frameInterval)
                return;
            
            _lastUpdate = now;

            double speed = (_settings?.FloatingWindowSpeed ?? 3) * 0.5;
            double dx = _vx / Math.Sqrt(_vx * _vx + _vy * _vy) * speed;
            double dy = _vy / Math.Sqrt(_vx * _vx + _vy * _vy) * speed;
            
            _x += dx;
            _y += dy;

            if (_x < 0)
            {
                _x = 0;
                _vx = Math.Abs(_vx);
            }
            else if (_x > _screenWidth - _windowWidth)
            {
                _x = _screenWidth - _windowWidth;
                _vx = -Math.Abs(_vx);
            }

            if (_y < 0)
            {
                _y = 0;
                _vy = Math.Abs(_vy);
            }
            else if (_y > _screenHeight - _windowHeight)
            {
                _y = _screenHeight - _windowHeight;
                _vy = -Math.Abs(_vy);
            }

            Left = _x;
            Top = _y;
        }

        private void FloatingBlinkWindow_Activated(object sender, EventArgs e)
        {
            if (_hwnd != IntPtr.Zero)
            {
                WindowsServices.MakeWindowUnfocusable(_hwnd);
            }
        }

        private void FloatingBlinkWindow_PreviewMouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            e.Handled = true;
        }

        private void FloatingBlinkWindow_PreviewMouseUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            e.Handled = true;
        }

        private void FloatingBlinkWindow_PreviewMouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            e.Handled = true;
        }

        private void FloatingBlinkWindow_PreviewMouseRightButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            e.Handled = true;
        }

        public void Stop()
        {
            CompositionTarget.Rendering -= OnRendering;
            Close();
        }
    }
}
