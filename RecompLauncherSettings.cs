using Playnite.SDK;
using Playnite.SDK.Data;
using System.Collections.Generic;
using System.IO;

namespace RecompLauncherLibrary
{
    public enum RecompLaunchMode
    {
        RecompLauncher = 0,
        DirectExecutable = 1
    }

    public class RecompLauncherSettings : ObservableObject
    {
        private string dataDirectory = RecompDataReader.GetDefaultDataDir();
        private string launcherExecutable = RecompDataReader.GetDefaultLauncherExe();
        private RecompLaunchMode launchMode = RecompLaunchMode.RecompLauncher;
        private bool syncPlaytime = true;
        private bool syncMetadata = true;
        private bool useOriginalGameName = false;

        public string DataDirectory
        {
            get => dataDirectory;
            set => SetValue(ref dataDirectory, value);
        }

        public string LauncherExecutable
        {
            get => launcherExecutable;
            set => SetValue(ref launcherExecutable, value);
        }

        public RecompLaunchMode LaunchMode
        {
            get => launchMode;
            set => SetValue(ref launchMode, value);
        }

        public bool SyncPlaytime
        {
            get => syncPlaytime;
            set => SetValue(ref syncPlaytime, value);
        }

        public bool SyncMetadata
        {
            get => syncMetadata;
            set => SetValue(ref syncMetadata, value);
        }

        public bool UseOriginalGameName
        {
            get => useOriginalGameName;
            set => SetValue(ref useOriginalGameName, value);
        }
    }

    public class RecompLauncherSettingsViewModel : ObservableObject, ISettings
    {
        private readonly RecompLauncherLibrary plugin;
        private RecompLauncherSettings editingClone;
        private RecompLauncherSettings settings;

        public RecompLauncherSettings Settings
        {
            get => settings;
            set
            {
                settings = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsRecompLaunchMode));
                OnPropertyChanged(nameof(IsDirectLaunchMode));
            }
        }

        public bool IsRecompLaunchMode
        {
            get => Settings?.LaunchMode == RecompLaunchMode.RecompLauncher;
            set
            {
                if (value && Settings != null)
                {
                    Settings.LaunchMode = RecompLaunchMode.RecompLauncher;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsDirectLaunchMode));
                }
            }
        }

        public bool IsDirectLaunchMode
        {
            get => Settings?.LaunchMode == RecompLaunchMode.DirectExecutable;
            set
            {
                if (value && Settings != null)
                {
                    Settings.LaunchMode = RecompLaunchMode.DirectExecutable;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsRecompLaunchMode));
                }
            }
        }

        public RecompLauncherSettingsViewModel(RecompLauncherLibrary plugin)
        {
            this.plugin = plugin;
            var savedSettings = plugin.LoadPluginSettings<RecompLauncherSettings>();
            Settings = savedSettings ?? new RecompLauncherSettings();

            if (string.IsNullOrWhiteSpace(Settings.DataDirectory))
            {
                Settings.DataDirectory = RecompDataReader.GetDefaultDataDir();
            }

            if (string.IsNullOrWhiteSpace(Settings.LauncherExecutable))
            {
                Settings.LauncherExecutable = RecompDataReader.GetDefaultLauncherExe();
            }
        }

        public void BeginEdit()
        {
            editingClone = Serialization.GetClone(Settings);
        }

        public void CancelEdit()
        {
            Settings = editingClone;
        }

        public void EndEdit()
        {
            plugin.SavePluginSettings(Settings);
        }

        public bool VerifySettings(out List<string> errors)
        {
            errors = new List<string>();

            if (string.IsNullOrWhiteSpace(Settings.DataDirectory) || !Directory.Exists(Settings.DataDirectory))
            {
                errors.Add($"Le dossier de données RecompLauncher est introuvable : {Settings.DataDirectory}");
            }

            if (Settings.LaunchMode == RecompLaunchMode.RecompLauncher &&
                (string.IsNullOrWhiteSpace(Settings.LauncherExecutable) || !File.Exists(Settings.LauncherExecutable)))
            {
                errors.Add($"L'exécutable RecompLauncher est introuvable : {Settings.LauncherExecutable}");
            }

            return errors.Count == 0;
        }
    }
}
