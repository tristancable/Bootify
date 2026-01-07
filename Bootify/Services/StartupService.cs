using Microsoft.Win32;
using System.Reflection;

namespace Bootify.Services
{
    public class StartupService
    {
        private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";

        private const string AppName = "Bootify";

        public void Enable()
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey, true);
            key?.SetValue(AppName, GetAppPath());
        }

        public void Disable()
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey, true);
            key?.DeleteValue(AppName, false);
        }

        public bool IsEnabled()
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey, false);
            return key?.GetValue(AppName) != null;
        }

        public static string GetAppPath()
        {
            return Assembly.GetExecutingAssembly().Location;
        }
    }
}