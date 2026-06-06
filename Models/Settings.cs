using System;

namespace EyePatcher.Models
{
    public class Settings
    {
        public bool IsEyeProtectionEnabled { get; set; } = true;
        public int ScreenWarmth { get; set; } = 65;
        public bool IsBlinkReminderEnabled { get; set; } = true;
        public int BlinkReminderDuration { get; set; } = 5;
        public string[] BlinkReminderMessages { get; set; } = new[]
        {
            "该眨眼了！保护眼睛从每一次眨眼开始",
            "眨眨眼睛，让眼球休息一下",
            "别忘了眨眼哦，眼睛需要湿润",
            "休息一下，眨眨眼睛吧",
            "眼睛也需要呼吸，眨眨眼"
        };
        public int BlinkInitialProbability { get; set; } = 10;
        public int BlinkProbabilityIncrease { get; set; } = 5;
        public int BlinkProbabilityIncreaseInterval { get; set; } = 10;
        public bool Is202020Enabled { get; set; } = true;
        public int SmallBreakInterval { get; set; } = 20;
        public int SmallBreakDuration { get; set; } = 20;
        public string[] SmallBreakMessages { get; set; } = new[]
        {
            "20-20-20 法则：看看20英尺外的物体20秒",
            "休息一下，看看远处的风景",
            "让眼睛放松一下，看看窗外",
            "闭上眼睛休息20秒吧",
            "眼球运动时间到，看看远处"
        };
        public bool IsLongBreakEnabled { get; set; } = true;
        public bool NotifyBeforeLongBreak { get; set; } = true;
        public int LongBreakInterval { get; set; } = 120;
        public int LongBreakDuration { get; set; } = 5;
        public string[] LongBreakMessages { get; set; } = new[]
        {
            "长时间工作了，休息5分钟吧",
            "该起身活动一下了",
            "眼睛需要更长的休息时间",
            "伸个懒腰，休息一会儿",
            "离开电脑，放松一下身心"
        };
        public int ActivityCheckInterval { get; set; } = 30;
        public bool StartMinimized { get; set; } = false;
        public bool RunOnStartup { get; set; } = false;
        public string BlinkReminderBgColor { get; set; } = "#FFE8F5E9";
        public string BlinkReminderBorderColor { get; set; } = "#FF4CAF50";
        public string BlinkReminderTextColor { get; set; } = "#2E7D32";
        public string BreakWindowBgColor { get; set; } = "#FFF3E0";
        public string BreakWindowBorderColor { get; set; } = "#FF9800";
        public string BreakWindowTextColor { get; set; } = "#E65100";
        public string ThemeStyle { get; set; } = "Square";
        public string ColorMode { get; set; } = "Light";
        public string Language { get; set; } = "zh-CN";
        public int WindowBorderThickness { get; set; } = 2;
        public double BlinkReminderOpacity { get; set; } = 1.0;
        public double FloatingWindowSpeed { get; set; } = 3.0;
        public bool IsSystemNotificationEnabled { get; set; } = true;
        public bool AllowSkipBreak { get; set; } = true;
        public bool ForcedBreak { get; set; } = false;
        public bool StopTimerWhenIdle { get; set; } = true;
        public int SystemNotificationInterval { get; set; } = 30;
        public string[] SystemNotificationMessages { get; set; } = new[]
        {
            "别忘了定期眨眼，保护眼睛健康",
            "长时间使用电脑，记得让眼睛休息一下",
            "眼睛是心灵的窗户，请好好保护它",
            "每小时给眼睛放个假吧",
            "保持适当距离，远离屏幕伤害",
            "多看看绿色植物，让眼睛放松",
            "今天你眨眼了吗？",
            "记得做眼保健操哦",
            "让眼睛适当休息，工作更有效率",
            "屏幕亮度适中，保护视力"
        };
    }
}
