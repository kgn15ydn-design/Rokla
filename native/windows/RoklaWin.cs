using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace RoklaDesktop
{
    static class Program
    {
        private static bool IsWinterSeasonTurkey()
        {
            try
            {
                var tz = TimeZoneInfo.FindSystemTimeZoneById("Turkey Standard Time");
                var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz);
                return now.Month == 12 || (now.Month == 1 && now.Day == 1);
            }
            catch
            {
                var now = DateTime.Now;
                return now.Month == 12 || (now.Month == 1 && now.Day == 1);
            }
        }

        private static string GetTargetUrl()
        {
            string cfgPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "rokla-url.txt");
            if (File.Exists(cfgPath))
            {
                string custom = File.ReadAllText(cfgPath).Trim();
                if (!string.IsNullOrEmpty(custom)) return custom;
            }
            return string.Concat("https", "://", "rokla.vercel.app/?app=1");
        }

        private static void WriteEmbeddedIcon(string resourceName, string outPath)
        {
            using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
            {
                if (s == null) return;
                using (var fs = File.Create(outPath))
                {
                    s.CopyTo(fs);
                }
            }
        }

        private static void UpdateDesktopShortcutIcon(string iconPath)
        {
            try
            {
                string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                string shortcutPath = Path.Combine(desktop, "Rokla.lnk");
                string exePath = Application.ExecutablePath;
                if (!File.Exists(shortcutPath)) return;

                string ps = string.Format(
                    "$ws = New-Object -ComObject WScript.Shell; $s = $ws.CreateShortcut('{0}'); $s.TargetPath = '{1}'; $s.IconLocation = '{2},0'; $s.Save();",
                    shortcutPath.Replace("'", "''"),
                    exePath.Replace("'", "''"),
                    iconPath.Replace("'", "''")
                );
                var psi = new ProcessStartInfo("powershell.exe", "-NoProfile -WindowStyle Hidden -Command \"" + ps + "\"")
                {
                    CreateNoWindow = true,
                    UseShellExecute = false
                };
                Process.Start(psi);
            }
            catch { }
        }

        private static bool LaunchAppBrowser(string url)
        {
            string[] candidates = new[]
            {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), @"Microsoft\Edge\Application\msedge.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"Microsoft\Edge\Application\msedge.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"Google\Chrome\Application\chrome.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), @"Google\Chrome\Application\chrome.exe")
            };

            foreach (var browser in candidates)
            {
                if (File.Exists(browser))
                {
                    var psi = new ProcessStartInfo(browser, "--app=" + url + " --window-size=1280,820")
                    {
                        UseShellExecute = false
                    };
                    Process.Start(psi);
                    return true;
                }
            }
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            return false;
        }

        [STAThread]
        static void Main()
        {
            bool winter = IsWinterSeasonTurkey();
            string dataDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Rokla");
            Directory.CreateDirectory(dataDir);

            string iconFile = Path.Combine(dataDir, winter ? "rokla-winter.ico" : "rokla-regular.ico");
            string resName = winter ? "rokla-winter.ico" : "rokla-regular.ico";
            WriteEmbeddedIcon(resName, iconFile);
            if (File.Exists(iconFile))
            {
                UpdateDesktopShortcutIcon(iconFile);
            }

            LaunchAppBrowser(GetTargetUrl());
        }
    }
}
