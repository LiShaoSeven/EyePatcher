using System;
using System.Runtime.InteropServices;
using System.Windows.Media;

namespace EyePatcher.Helpers
{
    public static class WindowsServices
    {
        private const int GWL_EXSTYLE = -20;

        private const uint SWP_NOZORDER = 0x0004;
        private const uint SWP_NOACTIVATE = 0x0010;
        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOACTIVATE_NOREPOS = 0x0010;

        private const int DWMWINDOWATTRIBUTE_CAPTION_COLOR = 35;
        private const int DWMWINDOWATTRIBUTE_USE_IMMERSIVE_DARK_MODE = 20;

        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hwnd, int index);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hwnd, int index, int newStyle);

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int attrSize);

        public static void SetTitleBarColor(IntPtr hwnd, Color color)
        {
            try
            {
                int rgbColor = (color.B << 16) | (color.G << 8) | color.R;
                DwmSetWindowAttribute(hwnd, DWMWINDOWATTRIBUTE_CAPTION_COLOR, ref rgbColor, sizeof(int));
                
                int darkMode = color == Colors.Black ? 1 : 0;
                DwmSetWindowAttribute(hwnd, DWMWINDOWATTRIBUTE_USE_IMMERSIVE_DARK_MODE, ref darkMode, sizeof(int));
            }
            catch { }
        }

        public static void MakeWindowUnfocusable(IntPtr hwnd)
        {
            int exStyle = GetWindowLong(hwnd, GWL_EXSTYLE);
            exStyle |= 0x08000000 | 0x00000020;
            SetWindowLong(hwnd, GWL_EXSTYLE, exStyle);
        }

        public static void MoveWindow(IntPtr hwnd, double x, double y)
        {
            SetWindowPos(hwnd, new IntPtr(1), (int)Math.Round(x), (int)Math.Round(y), 0, 0, SWP_NOZORDER | SWP_NOACTIVATE | SWP_NOSIZE);
        }
    }
}
