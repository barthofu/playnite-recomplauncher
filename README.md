# RecompLauncher Library Plugin for Playnite

Extension Playnite (`GameLibrary`) permettant de synchroniser automatiquement vos jeux installés dans **RecompLauncher** (`%APPDATA%\com.recomplauncher.app\library.json`).

## Fonctionnalités

- **Synchronisation des jeux installés** depuis `library.json` (y compris les recomps multi-jeux `<recomp>--<game>`).
- **Lancement via RecompLauncher (`--play <id>`)** par défaut pour conserver les sauvegardes cloud, le suivi du temps de jeu et le menu rapide, avec possibilité de basculer en **lancement direct de l'exécutable** dans les paramètres de l'extension.
- **Métadonnées et jaquettes** importées depuis `cache\pc-catalog.json` et les images personnalisées (`cover_file`, `hero_file`, `icon_file`).
- **Temps de jeu et dernière activité** synchronisés depuis `library.json`.

## Installation

1. Double-cliquez sur `dist\RecompLauncherLibrary.pext` (ou glissez-le dans la fenêtre de Playnite) pour l'installer, même sur une version portable de Playnite.
2. Ou copiez le contenu de `bin\Release\` (`RecompLauncherLibrary.dll`, `extension.yaml`, `icon.png`) dans `%APPDATA%\Playnite\Extensions\RecompLauncherLibrary\`.
3. Redémarrez Playnite puis lancez **Mettre à jour la bibliothèque de jeux** (ou configurez l'extension dans *Paramètres → Bibliothèques → RecompLauncher*).

## Compiler

Exécutez `.\build.ps1` avec PowerShell.
