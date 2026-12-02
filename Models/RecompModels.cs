using Playnite.SDK.Data;
using System.Collections.Generic;

namespace RecompLauncherLibrary.Models
{
    public class RecompLibraryFile
    {
        [SerializationPropertyName("format")]
        public int Format { get; set; }

        [SerializationPropertyName("installed")]
        public Dictionary<string, RecompInstalled> Installed { get; set; } = new Dictionary<string, RecompInstalled>();
    }

    public class RecompInstalled
    {
        [SerializationPropertyName("id")]
        public string Id { get; set; }

        [SerializationPropertyName("name")]
        public string Name { get; set; }

        [SerializationPropertyName("game")]
        public string Game { get; set; }

        [SerializationPropertyName("repo")]
        public string Repo { get; set; }

        [SerializationPropertyName("tag")]
        public string Tag { get; set; }

        [SerializationPropertyName("version")]
        public string Version { get; set; }

        [SerializationPropertyName("path")]
        public string Path { get; set; }

        [SerializationPropertyName("exe")]
        public string Exe { get; set; }

        [SerializationPropertyName("size")]
        public ulong Size { get; set; }

        [SerializationPropertyName("played_secs")]
        public ulong PlayedSecs { get; set; }

        [SerializationPropertyName("last_played")]
        public ulong LastPlayed { get; set; }

        [SerializationPropertyName("args")]
        public string Args { get; set; }

        [SerializationPropertyName("local")]
        public bool Local { get; set; }

        [SerializationPropertyName("cover_file")]
        public string CoverFile { get; set; }

        [SerializationPropertyName("hero_file")]
        public string HeroFile { get; set; }

        [SerializationPropertyName("logo_file")]
        public string LogoFile { get; set; }

        [SerializationPropertyName("icon_file")]
        public string IconFile { get; set; }

        [SerializationPropertyName("games")]
        public Dictionary<string, RecompSubGamePlayed> Games { get; set; }
    }

    public class RecompSubGamePlayed
    {
        [SerializationPropertyName("played_secs")]
        public ulong PlayedSecs { get; set; }

        [SerializationPropertyName("last_played")]
        public ulong LastPlayed { get; set; }
    }

    public class RecompCatalogFile
    {
        [SerializationPropertyName("apps")]
        public List<RecompCatalogApp> Apps { get; set; } = new List<RecompCatalogApp>();
    }

    public class RecompCatalogApp
    {
        [SerializationPropertyName("id")]
        public string Id { get; set; }

        [SerializationPropertyName("name")]
        public string Name { get; set; }

        [SerializationPropertyName("game")]
        public string Game { get; set; }

        [SerializationPropertyName("author")]
        public string Author { get; set; }

        [SerializationPropertyName("blurb")]
        public string Blurb { get; set; }

        [SerializationPropertyName("description")]
        public string Description { get; set; }

        [SerializationPropertyName("origin")]
        public string Origin { get; set; }

        [SerializationPropertyName("genre")]
        public string Genre { get; set; }

        [SerializationPropertyName("released")]
        public string Released { get; set; }

        [SerializationPropertyName("repo")]
        public string Repo { get; set; }

        [SerializationPropertyName("cover")]
        public string Cover { get; set; }

        [SerializationPropertyName("hero")]
        public string Hero { get; set; }

        [SerializationPropertyName("icon")]
        public string Icon { get; set; }

        [SerializationPropertyName("logo")]
        public string Logo { get; set; }

        [SerializationPropertyName("project_cover")]
        public string ProjectCover { get; set; }

        [SerializationPropertyName("project_hero")]
        public string ProjectHero { get; set; }

        [SerializationPropertyName("project_icon")]
        public string ProjectIcon { get; set; }

        [SerializationPropertyName("project_logo")]
        public string ProjectLogo { get; set; }

        [SerializationPropertyName("tags")]
        public List<string> Tags { get; set; }

        [SerializationPropertyName("features")]
        public List<string> Features { get; set; }

        [SerializationPropertyName("about")]
        public RecompCatalogAbout About { get; set; }

        [SerializationPropertyName("games")]
        public List<RecompCatalogSubGame> Games { get; set; }
    }

    public class RecompCatalogAbout
    {
        [SerializationPropertyName("name")]
        public string Name { get; set; }

        [SerializationPropertyName("developer")]
        public string Developer { get; set; }

        [SerializationPropertyName("publisher")]
        public string Publisher { get; set; }

        [SerializationPropertyName("summary")]
        public string Summary { get; set; }

        [SerializationPropertyName("genres")]
        public List<string> Genres { get; set; }

        [SerializationPropertyName("platforms")]
        public List<string> Platforms { get; set; }

        [SerializationPropertyName("released")]
        public string Released { get; set; }

        [SerializationPropertyName("rating")]
        public int? Rating { get; set; }

        [SerializationPropertyName("series")]
        public string Series { get; set; }

        [SerializationPropertyName("url")]
        public string Url { get; set; }
    }

    public class RecompCatalogSubGame
    {
        [SerializationPropertyName("id")]
        public string Id { get; set; }

        [SerializationPropertyName("name")]
        public string Name { get; set; }

        [SerializationPropertyName("cover")]
        public string Cover { get; set; }

        [SerializationPropertyName("hero")]
        public string Hero { get; set; }

        [SerializationPropertyName("icon")]
        public string Icon { get; set; }

        [SerializationPropertyName("logo")]
        public string Logo { get; set; }

        [SerializationPropertyName("project_cover")]
        public string ProjectCover { get; set; }

        [SerializationPropertyName("project_hero")]
        public string ProjectHero { get; set; }

        [SerializationPropertyName("project_icon")]
        public string ProjectIcon { get; set; }

        [SerializationPropertyName("project_logo")]
        public string ProjectLogo { get; set; }
    }
}
