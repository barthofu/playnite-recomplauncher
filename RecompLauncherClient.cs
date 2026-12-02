using Playnite.SDK;
using System.Diagnostics;
using System.IO;
using System.Reflection;

namespace RecompLauncherLibrary
{
    public class RecompLauncherClient : LibraryClient
    {
        private readonly RecompLauncherLibrary plugin;

        public RecompLauncherClient(RecompLauncherLibrary plugin)
        {
            this.plugin = plugin;
        }

        public override bool IsInstalled
        {
            get
            {
                var exe = plugin.SettingsViewModel.Settings.LauncherExecutable;
                return !string.IsNullOrWhiteSpace(exe) && File.Exists(exe);
            }
        }

        public override string Icon
        {
            get
            {
                var dir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                var iconPath = Path.Combine(dir ?? string.Empty, "icon.png");
                return File.Exists(iconPath) ? iconPath : base.Icon;
            }
        }

        public override void Open()
        {
            var exe = plugin.SettingsViewModel.Settings.LauncherExecutable;
            if (!string.IsNullOrWhiteSpace(exe) && File.Exists(exe))
            {
                Process.Start(new ProcessStartInfo(exe)
                {
                    WorkingDirectory = Path.GetDirectoryName(exe),
                    UseShellExecute = true
                });
            }
        }
    }
}
