using Microsoft.Win32;
using Playnite.SDK;
using Playnite.SDK.Data;
using Playnite.SDK.Models;
using RecompLauncherLibrary.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace RecompLauncherLibrary
{
    public static class RecompDataReader
    {
        private static readonly ILogger Logger = LogManager.GetLogger();
        private const string CatalogBaseUrl = "https://recomplauncher.com";

        public static string GetDefaultDataDir()
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            return Path.Combine(appData, "com.recomplauncher.app");
        }

        public static string GetDefaultLauncherExe()
        {
            var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var defaultPath = Path.Combine(localAppData, "RecompLauncher", "recomplauncher.exe");
            if (File.Exists(defaultPath))
            {
                return defaultPath;
            }

            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Classes\recomplauncher\shell\open\command"))
                {
                    var cmd = key?.GetValue(null) as string;
                    if (!string.IsNullOrWhiteSpace(cmd))
                    {
                        var trimmed = cmd.Trim();
                        if (trimmed.StartsWith("\""))
                        {
                            var endQuote = trimmed.IndexOf('"', 1);
                            if (endQuote > 1)
                            {
                                var exe = trimmed.Substring(1, endQuote - 1);
                                if (File.Exists(exe))
                                {
                                    return exe;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Debug(ex, "Failed to query registry for recomplauncher.exe");
            }

            return defaultPath;
        }

        public static RecompLibraryFile LoadLibrary(string dataDir)
        {
            if (string.IsNullOrWhiteSpace(dataDir))
            {
                return null;
            }

            var libraryPath = Path.Combine(dataDir, "library.json");
            if (!File.Exists(libraryPath))
            {
                return null;
            }

            try
            {
                using (var fs = new FileStream(libraryPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var sr = new StreamReader(fs))
                {
                    var json = sr.ReadToEnd();
                    return Serialization.FromJson<RecompLibraryFile>(json);
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex, $"Failed to read RecompLauncher library.json at {libraryPath}");
                return null;
            }
        }

        public static Dictionary<string, RecompCatalogApp> LoadCatalog(string dataDir)
        {
            var map = new Dictionary<string, RecompCatalogApp>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(dataDir))
            {
                return map;
            }

            var catalogPath = Path.Combine(dataDir, "cache", "pc-catalog.json");
            if (!File.Exists(catalogPath))
            {
                return map;
            }

            try
            {
                using (var fs = new FileStream(catalogPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var sr = new StreamReader(fs))
                {
                    var json = sr.ReadToEnd();
                    var catalog = Serialization.FromJson<RecompCatalogFile>(json);
                    if (catalog?.Apps != null)
                    {
                        foreach (var app in catalog.Apps)
                        {
                            if (!string.IsNullOrWhiteSpace(app.Id) && !map.ContainsKey(app.Id))
                            {
                                map[app.Id] = app;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex, $"Failed to read RecompLauncher pc-catalog.json at {catalogPath}");
            }

            return map;
        }

        public static string ResolveDirectExePath(RecompInstalled installed)
        {
            if (installed == null || string.IsNullOrWhiteSpace(installed.Path) || string.IsNullOrWhiteSpace(installed.Exe))
            {
                return null;
            }

            var exeRel = installed.Exe.Replace('/', Path.DirectorySeparatorChar);
            return Path.IsPathRooted(exeRel) ? exeRel : Path.Combine(installed.Path, exeRel);
        }

        public static string SplitGameId(string gameId, out string subGameId)
        {
            subGameId = null;
            if (string.IsNullOrEmpty(gameId))
            {
                return gameId;
            }

            var idx = gameId.LastIndexOf("--", StringComparison.Ordinal);
            if (idx > 0 && idx + 2 < gameId.Length)
            {
                var sub = gameId.Substring(idx + 2);
                if (sub.All(c => (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9')))
                {
                    subGameId = sub;
                    return gameId.Substring(0, idx);
                }
            }

            return gameId;
        }

        public static IEnumerable<GameMetadata> BuildGameMetadataList(
            RecompLibraryFile library,
            Dictionary<string, RecompCatalogApp> catalog,
            RecompLauncherSettings settings)
        {
            if (library?.Installed == null)
            {
                yield break;
            }

            foreach (var kvp in library.Installed)
            {
                var recompId = kvp.Key;
                var installed = kvp.Value;
                if (installed == null)
                {
                    continue;
                }

                catalog.TryGetValue(recompId, out var catApp);

                // Multi-game recomp support (e.g. cogbox--gow2)
                var hasMultipleSubGames = catApp?.Games != null && catApp.Games.Count >= 2;
                if (hasMultipleSubGames)
                {
                    foreach (var sub in catApp.Games)
                    {
                        var fullId = $"{recompId}--{sub.Id}";
                        RecompSubGamePlayed subPlayed = null;
                        installed.Games?.TryGetValue(sub.Id, out subPlayed);
                        yield return CreateGameMetadata(fullId, installed, catApp, sub, subPlayed, settings);
                    }
                }
                else
                {
                    yield return CreateGameMetadata(recompId, installed, catApp, null, null, settings);
                }
            }
        }

        public static GameMetadata CreateGameMetadata(
            string fullGameId,
            RecompInstalled installed,
            RecompCatalogApp catApp,
            RecompCatalogSubGame subGame,
            RecompSubGamePlayed subPlayed,
            RecompLauncherSettings settings)
        {
            var isInstalled = !string.IsNullOrWhiteSpace(installed.Path) && Directory.Exists(installed.Path);

            string displayName;
            if (subGame != null)
            {
                displayName = subGame.Name;
            }
            else if (settings.UseOriginalGameName && !string.IsNullOrWhiteSpace(catApp?.Game ?? installed.Game))
            {
                displayName = catApp?.Game ?? installed.Game;
            }
            else
            {
                displayName = !string.IsNullOrWhiteSpace(installed.Name)
                    ? installed.Name
                    : (catApp?.Name ?? fullGameId);
            }

            var meta = new GameMetadata
            {
                GameId = fullGameId,
                Name = displayName,
                IsInstalled = isInstalled,
                InstallDirectory = installed.Path,
                Version = !string.IsNullOrWhiteSpace(installed.Version) ? installed.Version : installed.Tag,
                Source = new MetadataNameProperty("RecompLauncher"),
                Platforms = new HashSet<MetadataProperty> { new MetadataSpecProperty("pc_windows") }
            };

            if (settings.SyncPlaytime)
            {
                var secs = subPlayed != null ? subPlayed.PlayedSecs : installed.PlayedSecs;
                var last = subPlayed != null ? subPlayed.LastPlayed : installed.LastPlayed;

                if (secs > 0)
                {
                    meta.Playtime = secs;
                }

                if (last > 0)
                {
                    meta.LastActivity = DateTimeOffset.FromUnixTimeSeconds((long)last).LocalDateTime;
                }
            }

            if (settings.SyncMetadata)
            {
                ApplyCatalogAndArtMetadata(meta, installed, catApp, subGame);
            }

            return meta;
        }

        public static void ApplyCatalogAndArtMetadata(
            GameMetadata meta,
            RecompInstalled installed,
            RecompCatalogApp catApp,
            RecompCatalogSubGame subGame)
        {
            if (catApp != null)
            {
                var summary = !string.IsNullOrWhiteSpace(catApp.About?.Summary)
                    ? catApp.About.Summary
                    : (!string.IsNullOrWhiteSpace(catApp.Description) ? catApp.Description : catApp.Blurb);

                if (!string.IsNullOrWhiteSpace(summary))
                {
                    meta.Description = summary;
                }

                var dev = !string.IsNullOrWhiteSpace(catApp.About?.Developer) ? catApp.About.Developer : catApp.Author;
                if (!string.IsNullOrWhiteSpace(dev))
                {
                    meta.Developers = new HashSet<MetadataProperty> { new MetadataNameProperty(dev) };
                }

                if (!string.IsNullOrWhiteSpace(catApp.About?.Publisher))
                {
                    meta.Publishers = new HashSet<MetadataProperty> { new MetadataNameProperty(catApp.About.Publisher) };
                }

                if (catApp.About?.Genres != null && catApp.About.Genres.Count > 0)
                {
                    meta.Genres = new HashSet<MetadataProperty>(
                        catApp.About.Genres.Where(g => !string.IsNullOrWhiteSpace(g)).Select(g => new MetadataNameProperty(g)));
                }
                else if (!string.IsNullOrWhiteSpace(catApp.Genre))
                {
                    meta.Genres = new HashSet<MetadataProperty> { new MetadataNameProperty(CultureInfo.InvariantCulture.TextInfo.ToTitleCase(catApp.Genre)) };
                }

                var tags = new HashSet<MetadataProperty> { new MetadataNameProperty("Recomp") };
                if (catApp.Tags != null)
                {
                    foreach (var t in catApp.Tags.Where(x => !string.IsNullOrWhiteSpace(x)))
                    {
                        tags.Add(new MetadataNameProperty(t));
                    }
                }
                meta.Tags = tags;

                if (catApp.Features != null && catApp.Features.Count > 0)
                {
                    meta.Features = new HashSet<MetadataProperty>(
                        catApp.Features.Where(f => !string.IsNullOrWhiteSpace(f)).Select(f => new MetadataNameProperty(f)));
                }

                if (!string.IsNullOrWhiteSpace(catApp.About?.Series))
                {
                    meta.Series = new HashSet<MetadataProperty> { new MetadataNameProperty(catApp.About.Series) };
                }

                if (catApp.About?.Rating.HasValue == true)
                {
                    meta.CommunityScore = catApp.About.Rating.Value;
                }

                var relStr = !string.IsNullOrWhiteSpace(catApp.About?.Released) ? catApp.About.Released : catApp.Released;
                if (DateTime.TryParse(relStr, CultureInfo.InvariantCulture, DateTimeStyles.None, out var relDate))
                {
                    meta.ReleaseDate = new ReleaseDate(relDate);
                }

                var links = new List<Link>();
                var repo = !string.IsNullOrWhiteSpace(installed?.Repo) ? installed.Repo : catApp.Repo;
                if (!string.IsNullOrWhiteSpace(repo))
                {
                    links.Add(new Link("GitHub", $"https://github.com/{repo}"));
                }
                if (!string.IsNullOrWhiteSpace(catApp.About?.Url))
                {
                    links.Add(new Link("IGDB", catApp.About.Url));
                }
                links.Add(new Link("RecompLauncher", $"{CatalogBaseUrl}/game/{catApp.Id}"));
                meta.Links = links;
            }
            else if (!string.IsNullOrWhiteSpace(installed?.Repo))
            {
                meta.Links = new List<Link> { new Link("GitHub", $"https://github.com/{installed.Repo}") };
            }

            // Artwork: local custom file in library.json takes priority, then sub-game catalog art, then catalog art
            var cover = PickArt(installed?.CoverFile, subGame?.ProjectCover, subGame?.Cover, catApp?.ProjectCover, catApp?.Cover);
            if (cover != null)
            {
                meta.CoverImage = cover;
            }

            var hero = PickArt(installed?.HeroFile, subGame?.ProjectHero, subGame?.Hero, catApp?.ProjectHero, catApp?.Hero);
            if (hero != null)
            {
                meta.BackgroundImage = hero;
            }

            var icon = PickArt(installed?.IconFile, subGame?.ProjectIcon, subGame?.Icon, catApp?.ProjectIcon, catApp?.Icon);
            if (icon != null)
            {
                meta.Icon = icon;
            }
        }

        private static MetadataFile PickArt(string localFile, params string[] remoteUrls)
        {
            if (!string.IsNullOrWhiteSpace(localFile) && File.Exists(localFile))
            {
                return new MetadataFile(localFile);
            }

            foreach (var url in remoteUrls)
            {
                if (string.IsNullOrWhiteSpace(url))
                {
                    continue;
                }

                var fullUrl = url.StartsWith("/") ? $"{CatalogBaseUrl}{url}" : url;
                return new MetadataFile(fullUrl);
            }

            return null;
        }
    }
}
