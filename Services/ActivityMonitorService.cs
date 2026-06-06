using System;
using System.Runtime.InteropServices;
using System.Windows.Threading;

namespace EyePatcher.Services
{
    public class ActivityMonitorService
    {
        [DllImport("user32.dll")]
        private static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);

        [StructLayout(LayoutKind.Sequential)]
        private struct LASTINPUTINFO
        {
            public uint cbSize;
            public uint dwTime;
        }

        private DispatcherTimer _checkTimer;
        private int _checkIntervalSeconds;
        private DateTime _lastActiveTime;
        private int _activeMinutes = 0;
        private bool _wasActiveInInterval = false;
        private bool _stopTimerWhenIdle = true;

        public event Action<int> ActiveMinutesUpdated;

        public int ActiveMinutes => _activeMinutes;
        public DateTime LastActiveTime => _lastActiveTime;

        public ActivityMonitorService(int checkIntervalSeconds, bool stopTimerWhenIdle = true)
        {
            _checkIntervalSeconds = checkIntervalSeconds;
            _stopTimerWhenIdle = stopTimerWhenIdle;
            _lastActiveTime = DateTime.Now;
            InitializeTimer();
        }

        private void InitializeTimer()
        {
            _checkTimer = new DispatcherTimer();
            _checkTimer.Interval = TimeSpan.FromSeconds(_checkIntervalSeconds);
            _checkTimer.Tick += CheckTimer_Tick;
            _checkTimer.Start();
        }

        private void CheckTimer_Tick(object sender, EventArgs e)
        {
            if (IsUserActive())
            {
                _wasActiveInInterval = true;
                _lastActiveTime = DateTime.Now;
            }
            else
            {
                _wasActiveInInterval = false;
            }

            if (_wasActiveInInterval || !_stopTimerWhenIdle)
            {
                _activeMinutes++;
                ActiveMinutesUpdated?.Invoke(_activeMinutes);
            }
        }

        public bool IsUserActive()
        {
            try
            {
                LASTINPUTINFO info = new LASTINPUTINFO();
                info.cbSize = (uint)Marshal.SizeOf(info);
                if (GetLastInputInfo(ref info))
                {
                    uint idleTime = (uint)Environment.TickCount - info.dwTime;
                    return idleTime < (uint)(_checkIntervalSeconds * 1000);
                }
            }
            catch
            {
            }
            return false;
        }

        public void ResetActiveMinutes()
        {
            _activeMinutes = 0;
            ActiveMinutesUpdated?.Invoke(0);
        }

        public void UpdateCheckInterval(int seconds)
        {
            _checkIntervalSeconds = seconds;
            _checkTimer.Interval = TimeSpan.FromSeconds(_checkIntervalSeconds);
        }

        public void UpdateStopTimerWhenIdle(bool stopTimerWhenIdle)
        {
            _stopTimerWhenIdle = stopTimerWhenIdle;
        }

        public void Stop()
        {
            _checkTimer?.Stop();
        }

        public void Start()
        {
            _checkTimer?.Start();
        }
    }
}
