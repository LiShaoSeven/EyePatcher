using System;
using System.Runtime.InteropServices;

namespace EyePatcher.Services
{
    public class ScreenService
    {
        [DllImport("gdi32.dll", SetLastError = true)]
        private static extern bool SetDeviceGammaRamp(IntPtr hdc, ref RAMP lpRamp);

        [DllImport("user32.dll")]
        private static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern int ReleaseDC(IntPtr hWnd, IntPtr hdc);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        private struct RAMP
        {
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
            public ushort[] Red;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
            public ushort[] Green;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
            public ushort[] Blue;
        }

        private bool _isWarmModeActive = false;
        private RAMP _originalRamp;

        public bool IsWarmModeActive => _isWarmModeActive;

        public void ApplyWarmFilter(int warmthPercentage)
        {
            if (!_isWarmModeActive)
            {
                CaptureCurrentGamma();
            }

            var ramp = new RAMP();
            ramp.Red = new ushort[256];
            ramp.Green = new ushort[256];
            ramp.Blue = new ushort[256];

            double warmFactor = warmthPercentage / 100.0;

            for (int i = 0; i < 256; i++)
            {
                double intensity = i / 255.0;
                double blueReduction = 1.0 - warmFactor * 0.6;
                double greenReduction = 1.0 - warmFactor * 0.2;

                ramp.Red[i] = (ushort)(65535 * Math.Min(1.0, intensity + warmFactor * 0.1));
                ramp.Green[i] = (ushort)(65535 * intensity * greenReduction);
                ramp.Blue[i] = (ushort)(65535 * intensity * blueReduction);
            }

            IntPtr hdc = GetDC(IntPtr.Zero);
            try
            {
                if (hdc != IntPtr.Zero)
                {
                    if (!SetDeviceGammaRamp(hdc, ref ramp))
                    {
                        int err = Marshal.GetLastWin32Error();
                        System.Diagnostics.Debug.WriteLine($"SetDeviceGammaRamp failed: {err}");
                    }
                }
            }
            finally
            {
                if (hdc != IntPtr.Zero)
                    ReleaseDC(IntPtr.Zero, hdc);
            }

            _isWarmModeActive = true;
        }

        public void RestoreNormal()
        {
            if (_isWarmModeActive)
            {
                IntPtr hdc = GetDC(IntPtr.Zero);
                try
                {
                    if (hdc != IntPtr.Zero)
                    {
                        if (!SetDeviceGammaRamp(hdc, ref _originalRamp))
                        {
                            int err = Marshal.GetLastWin32Error();
                            System.Diagnostics.Debug.WriteLine($"SetDeviceGammaRamp (restore) failed: {err}");
                        }
                    }
                }
                finally
                {
                    if (hdc != IntPtr.Zero)
                        ReleaseDC(IntPtr.Zero, hdc);
                }
                _isWarmModeActive = false;
            }
        }

        private void CaptureCurrentGamma()
        {
            _originalRamp = new RAMP();
            _originalRamp.Red = new ushort[256];
            _originalRamp.Green = new ushort[256];
            _originalRamp.Blue = new ushort[256];

            for (int i = 0; i < 256; i++)
            {
                _originalRamp.Red[i] = _originalRamp.Green[i] = _originalRamp.Blue[i] = (ushort)(i * 257);
            }
        }
    }
}