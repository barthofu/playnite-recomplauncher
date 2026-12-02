using Playnite.SDK;
using Playnite.SDK.Models;
using Playnite.SDK.Plugins;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Windows.Controls;

namespace RecompLauncherLibrary
{
    public class RecompLauncherLibrary : LibraryPlugin
    {
        private static readonly ILogger Logger = LogManager.GetLogger();

        public RecompLauncherSettingsViewModel SettingsViewModel { get; }

        public override Guid Id { get; } = Guid.Parse("b8e4c2a1-9d3f-4e7b-8a1c-5f2d9e4b7a01");
        public override string Name => "RecompLauncher";
        public override LibraryClient Client { get; }

        public override string LibraryIcon
        {
            get
            {
                var dir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                var iconPath = Path.Combine(dir ?? string.Empty, "icon.png");
                return File.Exists(iconPath) ? iconPath : base.LibraryIcon;
            }
        }

        public RecompLauncherLibrary(IPlayniteAPI api) : base(api)
        {
            SettingsViewModel = new RecompLauncherSettingsViewModel(this);
            Client = new RecompLauncherClient(this);
            Properties = new LibraryPluginProperties
            {
                HasSettings = true,
                HasCustomizedGameImport = false
            };
        }

        public override IEnumerable<GameMetadata> GetGames(LibraryGetGamesArgs args)
        {
            var settings = SettingsViewModel.Settings;
            var library = RecompDataReader.LoadLibrary(settings.DataDirectory);
            if (library == null)
            {
                Logger.Warn($"RecompLauncher library.json not found in {settings.DataDirectory}");
                return new List<GameMetadata>();
            }

            var catalog = settings.SyncMetadata
                ? RecompDataReader.LoadCatalog(settings.DataDirectory)
                : new Dictionary<string, Models.RecompCatalogApp>();

            return new List<GameMetadata>(RecompDataReader.BuildGameMetadataList(library, catalog, settings));
        }

        public override IEnumerable<PlayController> GetPlayActions(GetPlayActionsArgs args)
        {
            if (args.Game.PluginId != Id)
            {
                yield break;
            }

            var settings = SettingsViewModel.Settings;
            var launcherExe = settings.LauncherExecutable;
            var useLauncher = settings.LaunchMode == RecompLaunchMode.RecompLauncher
                && !string.IsNullOrWhiteSpace(launcherExe)
                && File.Exists(launcherExe);

            if (useLauncher)
            {
                var hasInstallDir = !string.IsNullOrWhiteSpace(args.Game.InstallDirectory)
                    && Directory.Exists(args.Game.InstallDirectory);

                yield return new AutomaticPlayController(args.Game)
                {
                    Name = "Lancer via RecompLauncher",
                    Type = AutomaticPlayActionType.File,
                    Path = launcherExe,
                    Arguments = $"--play {args.Game.GameId}",
                    WorkingDir = Path.GetDirectoryName(launcherExe),
                    TrackingMode = hasInstallDir ? TrackingMode.Directory : TrackingMode.Default,
                    TrackingPath = hasInstallDir ? args.Game.InstallDirectory : string.Empty,
                    InitialTrackingDelay = 2000
                };
                yield break;
            }

            // Direct executable mode (or fallback if recomplauncher.exe is missing)
            var library = RecompDataReader.LoadLibrary(settings.DataDirectory);
            var recompId = RecompDataReader.SplitGameId(args.Game.GameId, out _);
            if (library?.Installed != null && library.Installed.TryGetValue(recompId, out var installed))
            {
                var directExe = RecompDataReader.ResolveDirectExePath(installed);
                if (!string.IsNullOrWhiteSpace(directExe) && File.Exists(directExe))
                {
                    yield return new AutomaticPlayController(args.Game)
                    {
                        Name = "Lancer directement",
                        Type = AutomaticPlayActionType.File,
                        Path = directExe,
                        Arguments = installed.Args ?? string.Empty,
                        WorkingDir = installed.Path,
                        TrackingMode = TrackingMode.Process
                    };
                }
            }
        }

        public override LibraryMetadataProvider GetMetadataDownloader()
        {
            return new RecompMetadataProvider(SettingsViewModel.Settings);
        }

        public override ISettings GetSettings(bool firstRunSettings)
        {
            return SettingsViewModel;
        }

        public override UserControl GetSettingsView(bool firstRunSettings)
        {
            return new RecompLauncherSettingsView(PlayniteApi);
        }
    }
}
