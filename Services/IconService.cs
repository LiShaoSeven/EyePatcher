using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace EyePatcher.Services
{
    public static class IconService
    {
        private static Random _random = new Random();

        // 眼睛图标
        private static BitmapImage _eyeIdleIcon;
        private static BitmapImage _eyeSmileIcon;
        private static BitmapImage _eyeTipsIcon;

        // UI 图标
        private static BitmapImage _moonIcon;
        private static BitmapImage _stopIcon;
        private static BitmapImage _startIcon;
        private static BitmapImage _overIcon;
        private static BitmapImage _smallIcon;
        private static BitmapImage _bigIcon;
        private static BitmapImage _newIcon;
        private static BitmapImage _deleteIcon;
        private static BitmapImage _settingIcon;
        private static BitmapImage _minimizeIcon;
        private static BitmapImage _antivetimeIcon;
        private static BitmapImage _runtimeIcon;
        private static BitmapImage _statIcon;
        private static BitmapImage _tipsIcon;
        private static BitmapImage _bottomIcon;

        static IconService()
        {
            LoadIcons();
        }

        private static void LoadIcons()
        {
            try
            {
                // 眼睛图标
                _eyeIdleIcon = LoadIconFromResource("pack://application:,,,/EyePatcher;component/Res/EyeJi-idle.png");
                _eyeSmileIcon = LoadIconFromResource("pack://application:,,,/EyePatcher;component/Res/EyeJi-smile.png");
                _eyeTipsIcon = LoadIconFromResource("pack://application:,,,/EyePatcher;component/Res/EyeJi-tips.png");

                // UI 图标
                _moonIcon = LoadIconFromResource("pack://application:,,,/EyePatcher;component/Res/ui/moon.png");
                _stopIcon = LoadIconFromResource("pack://application:,,,/EyePatcher;component/Res/ui/stop.png");
                _startIcon = LoadIconFromResource("pack://application:,,,/EyePatcher;component/Res/ui/start.png");
                _overIcon = LoadIconFromResource("pack://application:,,,/EyePatcher;component/Res/ui/over.png");
                _smallIcon = LoadIconFromResource("pack://application:,,,/EyePatcher;component/Res/ui/small.png");
                _bigIcon = LoadIconFromResource("pack://application:,,,/EyePatcher;component/Res/ui/big.png");
                _newIcon = LoadIconFromResource("pack://application:,,,/EyePatcher;component/Res/ui/new.png");
                _deleteIcon = LoadIconFromResource("pack://application:,,,/EyePatcher;component/Res/ui/delete.png");
                _settingIcon = LoadIconFromResource("pack://application:,,,/EyePatcher;component/Res/ui/setting.png");
                _minimizeIcon = LoadIconFromResource("pack://application:,,,/EyePatcher;component/Res/ui/minimize.png");
                _antivetimeIcon = LoadIconFromResource("pack://application:,,,/EyePatcher;component/Res/ui/antivetime.png");
                _runtimeIcon = LoadIconFromResource("pack://application:,,,/EyePatcher;component/Res/ui/runtime.png");
                _statIcon = LoadIconFromResource("pack://application:,,,/EyePatcher;component/Res/ui/stat.png");
                _tipsIcon = LoadIconFromResource("pack://application:,,,/EyePatcher;component/Res/ui/tips.png");
                _bottomIcon = LoadIconFromResource("pack://application:,,,/EyePatcher;component/Res/ui/bottom.png");
            }
            catch
            {
                // 如果加载失败，保持 null
            }
        }

        private static BitmapImage LoadIconFromResource(string uri)
        {
            try
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(uri, UriKind.Absolute);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                return bitmap;
            }
            catch
            {
                return null;
            }
        }

        public static ImageSource GetRandomResourceIcon()
        {
            var icons = new[] { _eyeIdleIcon, _eyeSmileIcon, _eyeTipsIcon };
            var validIcons = Array.FindAll(icons, i => i != null);
            
            if (validIcons.Length == 0)
                return null;

            return validIcons[_random.Next(validIcons.Length)];
        }

        // UI 图标属性
        public static ImageSource MoonIcon => _moonIcon;
        public static ImageSource StopIcon => _stopIcon;
        public static ImageSource StartIcon => _startIcon;
        public static ImageSource OverIcon => _overIcon;
        public static ImageSource SmallIcon => _smallIcon;
        public static ImageSource BigIcon => _bigIcon;
        public static ImageSource NewIcon => _newIcon;
        public static ImageSource DeleteIcon => _deleteIcon;
        public static ImageSource SettingIcon => _settingIcon;
        public static ImageSource MinimizeIcon => _minimizeIcon;
        public static ImageSource AntivetimeIcon => _antivetimeIcon;
        public static ImageSource RuntimeIcon => _runtimeIcon;
        public static ImageSource StatIcon => _statIcon;
        public static ImageSource TipsIcon => _tipsIcon;
        public static ImageSource BottomIcon => _bottomIcon;

        public static bool HasResourceIcons => _eyeIdleIcon != null && _eyeSmileIcon != null && _eyeTipsIcon != null;
        public static bool HasUIIcons => _moonIcon != null;

        public static ImageSource LoadResourceIcon(string iconName)
        {
            switch (iconName.ToLower())
            {
                case "moon": return _moonIcon;
                case "stop": return _stopIcon;
                case "start": return _startIcon;
                case "over": return _overIcon;
                case "small": return _smallIcon;
                case "big": return _bigIcon;
                case "new": return _newIcon;
                case "delete": return _deleteIcon;
                case "setting": return _settingIcon;
                case "minimize": return _minimizeIcon;
                case "activetime": return _antivetimeIcon;
                case "runtime": return _runtimeIcon;
                case "stat": return _statIcon;
                case "tips": return _tipsIcon;
                case "bottom": return _bottomIcon;
                default: return null;
            }
        }
    }
}
