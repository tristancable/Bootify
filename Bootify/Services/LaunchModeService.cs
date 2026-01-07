using Microsoft.Win32;

namespace Bootify.Services
{
    public class LaunchModeService
    {
        private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";

        private const string AppName = "Bootify";

        public bool LaunchedFromStartup()
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey);
            return key?.GetValue(AppName) != null;
        }
    }
}