﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿using EyePatcher.Models;
using EyePatcher.Services;
using ModernWpf;
using ModernWpf.Controls;
using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace EyePatcher
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            string currentProcessName = Process.GetCurrentProcess().ProcessName;
            Process[] processes = Process.GetProcessesByName(currentProcessName);
            
            if (processes.Length > 1)
            {
                MessageBox.Show(LanguageService.GetString("Msg.AlreadyRunning"), LanguageService.GetString("Msg.Info"), MessageBoxButton.OK, MessageBoxImage.Warning);
                Application.Current.Shutdown();
                return;
            }

            var settings = Helpers.SettingsManager.LoadSettings();
            
            LanguageService.SetLanguage(settings.Language);
            
            MainWindow = new MainWindow();
            MainWindow.Loaded += (s, args) => ApplyTheme(settings.ThemeStyle, settings.ColorMode);
            
            if (settings.StartMinimized)
            {
                MainWindow.Hide();
            }
            else
            {
                MainWindow.Show();
            }
        }

        public static void ApplyTheme(string themeStyle, string colorMode)
        {
            if (colorMode == "Dark")
            {
                ThemeManager.Current.ApplicationTheme = ApplicationTheme.Dark;
            }
            else
            {
                ThemeManager.Current.ApplicationTheme = ApplicationTheme.Light;
            }
            
            if (themeStyle == "Square")
            {
                SetCornerRadius(0);
            }
            else
            {
                SetCornerRadius(8);
            }
        }

        private static void SetCornerRadius(double radius)
        {
            Application.Current.Resources["ControlCornerRadius"] = new CornerRadius(radius);
            Application.Current.Resources["OverlayCornerRadius"] = new CornerRadius(radius);
        }

        public static void SetCornerRadiusValue(string themeStyle)
        {
            double radius = themeStyle == "Windows10" ? 0 : 8;
            Application.Current.Resources["ControlCornerRadius"] = new CornerRadius(radius);
            Application.Current.Resources["OverlayCornerRadius"] = new CornerRadius(radius);
        }

        protected override void OnExit(ExitEventArgs e)
        {
            base.OnExit(e);
        }
    }
}
