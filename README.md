# RecompLauncher Library Plugin for Playnite

Playnite library plugin (`GameLibrary`) that syncs your installed **RecompLauncher** games (`%APPDATA%\com.recomplauncher.app\library.json`) into Playnite.

## Features

- **Installed games sync** from `library.json` (including multi-game recomps `<recomp>--<game>`).
- **Launch via RecompLauncher (`--play <id>`)** by default to preserve cloud saves, playtime tracking, and the quick menu, with an option in settings to switch to **direct executable launch**.
- **Metadata & artwork** imported from `cache\pc-catalog.json` and custom local images (`cover_file`, `hero_file`, `icon_file`).
- **Playtime & last played** synced from `library.json`.

## Installation

1. Double-click `dist\RecompLauncherLibrary.pext` (or drag and drop it onto the Playnite window) to install, including on portable Playnite installations.
2. Or copy the contents of `bin\Release\` (`RecompLauncherLibrary.dll`, `extension.yaml`, `icon.png`) into Playnite's `Extensions\RecompLauncherLibrary\` folder.
3. Restart Playnite and run **Update Game Library** (or configure the plugin in *Settings → Libraries → RecompLauncher*).

## Build

Run `.\build.ps1` in PowerShell.
