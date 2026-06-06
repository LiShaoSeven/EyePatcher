using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Web.Script.Serialization;
using System.Windows;

namespace EyePatcher.Services
{
    public static class LanguageService
    {
        public static event Action LanguageChanged;

        public static string CurrentLanguage { get; private set; } = "zh-CN";

        private static Dictionary<string, Dictionary<string, string>> _languageResources = new Dictionary<string, Dictionary<string, string>>();

        private const string FallbackLanguage = "zh-CN";

        static LanguageService()
        {
            LoadDefaultChineseResources();
            LoadAvailableLanguages();
        }

        private static void LoadDefaultChineseResources()
        {
            var entries = new KeyValuePair<string, string>[]
            {
                new KeyValuePair<string, string>("App.Title", "护眼姬"),
                new KeyValuePair<string, string>("App.Subtitle", "又是新的一天~你有好好护眼吗？"),
                new KeyValuePair<string, string>("Btn.SmallBreak", "立即小型休息"),
                new KeyValuePair<string, string>("Btn.LongBreak", "立即大型休息"),
                new KeyValuePair<string, string>("Btn.CreateFloating", "创建浮动提醒"),
                new KeyValuePair<string, string>("Btn.ClearFloating", "清除浮动提醒"),
                new KeyValuePair<string, string>("Btn.EyeProtection", "护眼色模式"),
                new KeyValuePair<string, string>("Btn.Pause", "暂停护眼"),
                new KeyValuePair<string, string>("Btn.Resume", "恢复护眼"),
                new KeyValuePair<string, string>("Btn.Stop", "停止护眼"),
                new KeyValuePair<string, string>("Btn.Settings", "设置"),
                new KeyValuePair<string, string>("Btn.Minimize", "最小化"),
                new KeyValuePair<string, string>("Status.Title", "状态信息"),
                new KeyValuePair<string, string>("Status.ActiveTime", "活动时间"),
                new KeyValuePair<string, string>("Status.RunTime", "本次运行时长"),
                new KeyValuePair<string, string>("Status.SmallBreak", "小型休息"),
                new KeyValuePair<string, string>("Status.LongBreak", "大型休息"),
                new KeyValuePair<string, string>("Status.PauseStatus", "暂停状态"),
                new KeyValuePair<string, string>("Status.NextProbability", "下次概率提升"),
                new KeyValuePair<string, string>("Status.Paused", "已暂停"),
                new KeyValuePair<string, string>("Status.NotPaused", "未暂停"),
                new KeyValuePair<string, string>("Status.Enabled", "已启用"),
                new KeyValuePair<string, string>("Status.Disabled", "已禁用"),
                new KeyValuePair<string, string>("Settings.Title", "设置"),
                new KeyValuePair<string, string>("Settings.EyeProtection", "护眼色设置"),
                new KeyValuePair<string, string>("Settings.BlinkReminder", "眨眼提醒"),
                new KeyValuePair<string, string>("Settings.SmallBreak", "20-20-20 护眼法"),
                new KeyValuePair<string, string>("Settings.ActivityDetection", "活动检测设置"),
                new KeyValuePair<string, string>("Settings.Startup", "启动设置"),
                new KeyValuePair<string, string>("Settings.SystemNotification", "系统通知"),
                new KeyValuePair<string, string>("Settings.Title", "⚙️ 设置"),
                new KeyValuePair<string, string>("Settings.EyeProtection", "护眼色设置"),
                new KeyValuePair<string, string>("Settings.BlinkReminder", "眨眼提醒"),
                new KeyValuePair<string, string>("Settings.SmallBreak", "20-20-20 护眼法"),
                new KeyValuePair<string, string>("Settings.ActivityDetection", "活动检测设置"),
                new KeyValuePair<string, string>("Settings.Startup", "启动设置"),
                new KeyValuePair<string, string>("Settings.SystemNotification", "系统通知"),
                new KeyValuePair<string, string>("Settings.Break", "休息设置"),
                new KeyValuePair<string, string>("Settings.Appearance", "自定义外观"),
                new KeyValuePair<string, string>("Settings.WindowAppearance", "窗口外观"),
                new KeyValuePair<string, string>("Settings.Theme", "主题设置"),
                new KeyValuePair<string, string>("Settings.Language", "语言设置"),
                new KeyValuePair<string, string>("Settings.Messages", "提示文字"),
                new KeyValuePair<string, string>("Settings.OpenMessages", "编辑提示文字"),
                new KeyValuePair<string, string>("Settings.Debug", "调试功能"),
                new KeyValuePair<string, string>("Settings.EnableEyeProtection", "启用护眼色"),
                new KeyValuePair<string, string>("Settings.Warmth", "色温调节"),
                new KeyValuePair<string, string>("Settings.WarmthCold", "冷"),
                new KeyValuePair<string, string>("Settings.WarmthWarm", "暖"),
                new KeyValuePair<string, string>("Settings.EnableBlinkReminder", "启用眨眼提醒"),
                new KeyValuePair<string, string>("Settings.BlinkDuration", "弹窗持续时间(秒)"),
                new KeyValuePair<string, string>("Settings.BlinkInitialProbability", "初始概率(%)"),
                new KeyValuePair<string, string>("Settings.BlinkProbabilityIncrease", "每N分钟增加(%)"),
                new KeyValuePair<string, string>("Settings.BlinkProbabilityInterval", "间隔N分钟"),
                new KeyValuePair<string, string>("Settings.FloatingWindow", "浮动窗口设置"),
                new KeyValuePair<string, string>("Settings.FloatingSpeed", "移动速度"),
                new KeyValuePair<string, string>("Settings.FloatingSpeedHint", " (0.5-10,默认3)"),
                new KeyValuePair<string, string>("Settings.FloatingWindowSpeed", "移动速度"),
                new KeyValuePair<string, string>("Settings.EnableSmallBreak", "启用小型休息"),
                new KeyValuePair<string, string>("Settings.SmallBreakInterval", "活动N分钟后"),
                new KeyValuePair<string, string>("Settings.SmallBreakDuration", "休息N秒"),
                new KeyValuePair<string, string>("Settings.EnableLongBreak", "启用大型休息"),
                new KeyValuePair<string, string>("Settings.LongBreakInterval", "活动N分钟后"),
                new KeyValuePair<string, string>("Settings.LongBreakDuration", "休息N分钟"),
                new KeyValuePair<string, string>("Settings.ActivityCheckInterval", "活动检测间隔(秒)"),
                new KeyValuePair<string, string>("Settings.ActivityCheckHint", " (检测N秒内是否有输入)"),
                new KeyValuePair<string, string>("Settings.StopTimerWhenIdle", "不使用电脑时停止计时"),
                new KeyValuePair<string, string>("Settings.StartMinimized", "启动时最小化到托盘"),
                new KeyValuePair<string, string>("Settings.RunOnStartup", "开机自动启动"),
                new KeyValuePair<string, string>("Settings.EnableSystemNotification", "启用系统通知"),
                new KeyValuePair<string, string>("Settings.SystemNotificationInterval", "通知间隔(分钟)"),
                new KeyValuePair<string, string>("Settings.AllowSkipBreak", "允许跳过休息"),
                new KeyValuePair<string, string>("Settings.ForcedBreak", "强迫休息（超过1分钟的休息全屏显示并阻塞操作）"),
                new KeyValuePair<string, string>("Settings.NotifyBeforeLongBreak", "大型休息前1分钟发送通知"),
                new KeyValuePair<string, string>("Settings.BlinkReminderColor", "眨眼提醒弹窗颜色"),
                new KeyValuePair<string, string>("Settings.BreakWindowColor", "休息弹窗颜色"),
                new KeyValuePair<string, string>("Settings.BackgroundColor", "背景色"),
                new KeyValuePair<string, string>("Settings.BorderColor", "边框色"),
                new KeyValuePair<string, string>("Settings.TextColor", "文字色"),
                new KeyValuePair<string, string>("Settings.WindowBorderThickness", "边框宽度"),
                new KeyValuePair<string, string>("Settings.BlinkReminderOpacity", "眨眼提醒不透明度"),
                new KeyValuePair<string, string>("Settings.ThemeStyle", "窗口主题风格"),
                new KeyValuePair<string, string>("Settings.ThemeSquare", "方角"),
                new KeyValuePair<string, string>("Settings.ThemeRounded", "圆角"),
                new KeyValuePair<string, string>("Settings.ColorMode", "颜色模式"),
                new KeyValuePair<string, string>("Settings.ColorModeLight", "亮色模式"),
                new KeyValuePair<string, string>("Settings.ColorModeDark", "深色模式"),
                new KeyValuePair<string, string>("Settings.SelectLanguage", "选择语言"),
                new KeyValuePair<string, string>("Settings.ConfigPath", "配置文件路径"),
                new KeyValuePair<string, string>("Settings.OpenLanguageFolder", "打开语言文件目录"),
                new KeyValuePair<string, string>("Settings.OpenConfigDir", "打开配置目录"),
                new KeyValuePair<string, string>("Settings.SelectConfigDir", "选择配置目录"),
                new KeyValuePair<string, string>("Settings.TestBlink", "测试眨眼提醒弹窗"),
                new KeyValuePair<string, string>("Settings.TestNotification", "测试系统通知"),
                new KeyValuePair<string, string>("Settings.OpenSource", "引用开源包:ModernWPF"),
                new KeyValuePair<string, string>("Btn.Cancel", "取消"),
                new KeyValuePair<string, string>("Btn.Save", "保存"),
                new KeyValuePair<string, string>("Blink.Reminder", "眨眼提醒"),
                new KeyValuePair<string, string>("Blink.Message1", "该眨眼了！保护眼睛从每一次眨眼开始"),
                new KeyValuePair<string, string>("Blink.Message2", "眨眨眼睛，让眼球休息一下"),
                new KeyValuePair<string, string>("Blink.Message3", "别忘了眨眼哦，眼睛需要湿润"),
                new KeyValuePair<string, string>("Blink.Message4", "休息一下，眨眨眼睛吧"),
                new KeyValuePair<string, string>("Blink.Message5", "眼睛也需要呼吸，眨眨眼"),
                new KeyValuePair<string, string>("Break.Small.Title", "小型休息时间到！"),
                new KeyValuePair<string, string>("Break.Long.Title", "大型休息时间到！"),
                new KeyValuePair<string, string>("Break.Skip", "跳过"),
                new KeyValuePair<string, string>("Break.CloseInfo", "将在 {0}{1}后自动关闭"),
                new KeyValuePair<string, string>("Break.Small.DefaultMessage", "20-20-20 法则：看看20英尺外的物体20秒"),
                new KeyValuePair<string, string>("Break.Long.DefaultMessage", "长时间工作了，休息5分钟吧"),
                new KeyValuePair<string, string>("Notification.Blink", "眨眨眼睛吧！"),
                new KeyValuePair<string, string>("Notification.LongBreakWarning", "大型休息即将开始，请做好准备"),
                new KeyValuePair<string, string>("Notification.Paused", "护眼姬已暂停"),
                new KeyValuePair<string, string>("Notification.PausedDesc", "护眼功能已暂停，所有提醒已停止"),
                new KeyValuePair<string, string>("Notification.Resumed", "护眼姬已恢复"),
                new KeyValuePair<string, string>("Notification.ResumedDesc", "护眼功能已恢复，继续保护您的眼睛"),
                new KeyValuePair<string, string>("Notification.System", "护眼姬温馨提示"),
                new KeyValuePair<string, string>("Tooltip.PauseInfo", "已暂停 {0}{1}"),
                new KeyValuePair<string, string>("Bottom.Text", "保护眼睛，从每一次眨眼开始"),
                new KeyValuePair<string, string>("Tray.Default", "护眼姬 - 保护您的眼睛"),
                new KeyValuePair<string, string>("Tray.Open", "打开主窗口"),
                new KeyValuePair<string, string>("Tray.EyeProtectionOn", "护眼姬 - 护眼色已开启"),
                new KeyValuePair<string, string>("Tray.EyeProtectionOff", "护眼姬 - 护眼色已关闭"),
                new KeyValuePair<string, string>("Btn.Settings", "设置"),
                new KeyValuePair<string, string>("Btn.Exit", "退出"),
                new KeyValuePair<string, string>("Time.Hour", "小时"),
                new KeyValuePair<string, string>("Time.Minute", "分钟"),
                new KeyValuePair<string, string>("Time.Second", "秒"),
                new KeyValuePair<string, string>("Time.ComingSoon", "即将开始"),
                new KeyValuePair<string, string>("Time.Later", "后"),
                new KeyValuePair<string, string>("Msg.Info", "提示"),
                new KeyValuePair<string, string>("Msg.AlreadyInBreak", "当前正在休息中，请等待休息结束"),
                new KeyValuePair<string, string>("Msg.PausedWarning", "护眼功能已暂停，请先恢复护眼"),
                new KeyValuePair<string, string>("Msg.ConfirmStop", "确定要完全停止护眼姬吗？\n这将关闭所有护眼功能和提醒。"),
                new KeyValuePair<string, string>("Msg.ConfirmStopTitle", "确认停止"),
                new KeyValuePair<string, string>("Msg.AlreadyRunning", "本程序已经在运行！")
            };

            var dict = new Dictionary<string, string>();
            foreach (var kv in entries)
            {
                // use indexer to allow later entries to overwrite earlier duplicates
                dict[kv.Key] = kv.Value;
            }

            _languageResources[FallbackLanguage] = dict;
        }

        public static List<LanguageInfo> AvailableLanguages { get; } = new List<LanguageInfo>();

        private static void LoadAvailableLanguages()
        {
            AvailableLanguages.Clear();
            
            AvailableLanguages.Add(new LanguageInfo { Code = "zh-CN", DisplayName = "简体中文", NativeName = "简体中文" });
            
            string languagesDir = GetLanguagesDirectory();
            if (Directory.Exists(languagesDir))
            {
                string[] jsonFiles = Directory.GetFiles(languagesDir, "*.json");
                foreach (string jsonFile in jsonFiles)
                {
                    string fileName = Path.GetFileNameWithoutExtension(jsonFile);
                    if (fileName != "zh-CN")
                    {
                        try
                        {
                            string jsonContent = File.ReadAllText(jsonFile);
                            var serializer = new JavaScriptSerializer();
                            var resources = serializer.Deserialize<Dictionary<string, string>>(jsonContent);
                            
                            string displayName = fileName;
                            string nativeName = fileName;
                            
                            if (resources != null)
                            {
                                if (resources.TryGetValue("Language.DisplayName", out string dn))
                                {
                                    displayName = dn;
                                }
                                if (resources.TryGetValue("Language.NativeName", out string nn))
                                {
                                    nativeName = nn;
                                }
                            }
                            
                            AvailableLanguages.Add(new LanguageInfo
                            {
                                Code = fileName,
                                DisplayName = displayName,
                                NativeName = nativeName
                            });
                        }
                        catch { }
                    }
                }
            }
        }

        public static void SetLanguage(string languageCode)
        {
            if (CurrentLanguage != languageCode)
            {
                CurrentLanguage = languageCode;
                
                if (languageCode != FallbackLanguage)
                {
                    LoadLanguageResources(languageCode);
                }
                
                LanguageChanged?.Invoke();
            }
        }

        private static void LoadLanguageResources(string languageCode)
        {
            string resourcePath = Path.Combine(GetLanguagesDirectory(), $"{languageCode}.json");
            
            if (File.Exists(resourcePath))
            {
                try
                {
                    string jsonContent = File.ReadAllText(resourcePath);
                    var serializer = new JavaScriptSerializer();
                    var externalResources = serializer.Deserialize<Dictionary<string, string>>(jsonContent);
                    if (externalResources != null)
                    {
                        if (!_languageResources.ContainsKey(languageCode))
                        {
                            _languageResources[languageCode] = new Dictionary<string, string>();
                        }
                        else
                        {
                            _languageResources[languageCode].Clear();
                        }
                        foreach (var pair in externalResources)
                        {
                            if (!pair.Key.StartsWith("Language."))
                            {
                                _languageResources[languageCode][pair.Key] = pair.Value;
                            }
                        }
                    }
                }
                catch { }
            }
        }

        public static string GetString(string key)
        {
            if (CurrentLanguage != FallbackLanguage && 
                _languageResources.TryGetValue(CurrentLanguage, out var resources) && 
                resources.TryGetValue(key, out string value))
            {
                return value;
            }

            if (_languageResources.TryGetValue(FallbackLanguage, out var fallbackResources) &&
                fallbackResources.TryGetValue(key, out string fallbackValue))
            {
                return fallbackValue;
            }

            return key;
        }

        public static string GetString(string key, params object[] args)
        {
            string baseString = GetString(key);
            if (args != null && args.Length > 0)
            {
                return string.Format(baseString, args);
            }
            return baseString;
        }

        public static void ApplyLanguageToWindow(Window window)
        {
            var properties = window.GetType().GetProperties();
            foreach (var property in properties)
            {
                if (property.Name.StartsWith("Lang_"))
                {
                    string key = property.Name.Substring(5);
                    string value = GetString(key);
                    if (property.PropertyType == typeof(string))
                    {
                        property.SetValue(window, value);
                    }
                    else if (property.PropertyType == typeof(object))
                    {
                        property.SetValue(window, value);
                    }
                }
            }
        }

        private static string GetLanguagesDirectory()
        {
            return Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Language");
        }
    }

    public class LanguageInfo
    {
        public string Code { get; set; }
        public string DisplayName { get; set; }
        public string NativeName { get; set; }
    }
}