using Playnite.SDK;
using Playnite.SDK.Models;
using RecompLauncherLibrary.Models;
using System.Linq;

namespace RecompLauncherLibrary
{
    public class RecompMetadataProvider : LibraryMetadataProvider
    {
        private readonly RecompLauncherSettings settings;

        public RecompMetadataProvider(RecompLauncherSettings settings)
        {
            this.settings = settings;
        }

        public override GameMetadata GetMetadata(Game game)
        {
            var library = RecompDataReader.LoadLibrary(settings.DataDirectory);
            var catalog = RecompDataReader.LoadCatalog(settings.DataDirectory);
            var recompId = RecompDataReader.SplitGameId(game.GameId, out var subGameId);

            RecompInstalled installed = null;
            library?.Installed?.TryGetValue(recompId, out installed);

            RecompCatalogApp catApp = null;
            catalog.TryGetValue(recompId, out catApp);

            if (installed == null && catApp == null)
            {
                return new GameMetadata();
            }

            RecompCatalogSubGame subGame = null;
            if (!string.IsNullOrEmpty(subGameId) && catApp?.Games != null)
            {
                subGame = catApp.Games.FirstOrDefault(g => g.Id == subGameId);
            }

            var meta = new GameMetadata();
            RecompDataReader.ApplyCatalogAndArtMetadata(meta, installed, catApp, subGame);
            return meta;
        }
    }
}
