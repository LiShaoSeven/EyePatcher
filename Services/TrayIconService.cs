using System;
using System.Windows;
using System.Windows.Forms;
using System.Drawing;
using System.IO;
using System.Reflection;

namespace EyePatcher.Services
{
    public class TrayIconService : IDisposable
    {
        private NotifyIcon _notifyIcon;
        private Window _mainWindow;
        private bool _isEyeProtectionOn;

        public event Action ShowMainWindow;
        public event Action Exit;
        public event Action ShowSettings;
        public event Action TogglePause;

        public TrayIconService(Window mainWindow)
        {
            _mainWindow = mainWindow;
            InitializeTrayIcon();
        }

        private void InitializeTrayIcon()
        {
            _notifyIcon = new NotifyIcon();
            
            string basePath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            
            string iconPath = Path.Combine(basePath, "Res", "icon.ico");
            if (File.Exists(iconPath))
            {
                _notifyIcon.Icon = new Icon(iconPath);
            }
            else
            {
                _notifyIcon.Icon = System.Drawing.SystemIcons.Application;
            }
            
            _notifyIcon.Visible = true;
            _notifyIcon.Text = LanguageService.GetString("Tray.Default");

            var contextMenu = new ContextMenuStrip();
            
            var openMainWindowItem = new ToolStripMenuItem(LanguageService.GetString("Tray.Open"), LoadImageFromFile(basePath, "EyeJi-idle.png"));
            openMainWindowItem.Click += (s, e) => ShowMainWindow?.Invoke();
            contextMenu.Items.Add(openMainWindowItem);

            var pauseItem = new ToolStripMenuItem(LanguageService.GetString("Btn.Pause"), LoadImageFromFile(basePath, "ui/stop.png"));
            pauseItem.Click += (s, e) => TogglePause?.Invoke();
            contextMenu.Items.Add(pauseItem);

            var settingsItem = new ToolStripMenuItem(LanguageService.GetString("Btn.Settings"), LoadImageFromFile(basePath, "ui/setting.png"));
            settingsItem.Click += (s, e) => ShowSettings?.Invoke();
            contextMenu.Items.Add(settingsItem);

            contextMenu.Items.Add(new ToolStripSeparator());

            var exitItem = new ToolStripMenuItem(LanguageService.GetString("Btn.Exit"), LoadImageFromFile(basePath, "ui/delete.png"));
            exitItem.Click += (s, e) => Exit?.Invoke();
            contextMenu.Items.Add(exitItem);

            _notifyIcon.ContextMenuStrip = contextMenu;
            _notifyIcon.DoubleClick += (s, e) => ShowMainWindow?.Invoke();
        }

        private Image LoadImageFromFile(string basePath, string relativePath)
        {
            try
            {
                string imagePath = Path.Combine(basePath, "Res", relativePath);
                if (File.Exists(imagePath))
                {
                    return Image.FromFile(imagePath);
                }
            }
            catch { }
            return null;
        }

        public void UpdateEyeProtectionStatus(bool isOn)
        {
            _isEyeProtectionOn = isOn;
            _notifyIcon.Text = isOn ? LanguageService.GetString("Tray.EyeProtectionOn") : LanguageService.GetString("Tray.EyeProtectionOff");
        }

        public void ShowBalloonTip(string title, string message, ToolTipIcon icon = ToolTipIcon.Info)
        {
            _notifyIcon.ShowBalloonTip(3000, title, message, icon);
        }

        public void Dispose()
        {
            _notifyIcon?.Dispose();
        }
    }
}
