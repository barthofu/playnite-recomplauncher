$ErrorActionPreference = "Stop"
$root = $PSScriptRoot
$pkgDir = Join-Path $root "packages"

function Ensure-NuGetPkg($id, $ver) {
    $dest = Join-Path $pkgDir "$id.$ver"
    if (Test-Path $dest) { return }
    New-Item -ItemType Directory -Force -Path $pkgDir | Out-Null
    $lower = $id.ToLower()
    $url = "https://api.nuget.org/v3-flatcontainer/$lower/$ver/$lower.$ver.nupkg"
    $zip = Join-Path $pkgDir "$id.$ver.zip"
    Write-Host "Restoring $id $ver..."
    Invoke-WebRequest -Uri $url -OutFile $zip -UseBasicParsing
    Expand-Archive -Path $zip -DestinationPath $dest -Force
    Remove-Item $zip -Force
}

Ensure-NuGetPkg "PlayniteSDK" "6.11.0"
Ensure-NuGetPkg "Microsoft.NETFramework.ReferenceAssemblies.net462" "1.0.3"

$refPath = Join-Path $pkgDir "Microsoft.NETFramework.ReferenceAssemblies.net462.1.0.3\build\.NETFramework\v4.6.2"
$msbuild = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\2022\BuildTools\Msbuild\Current\Bin\MSBuild.exe"
if (-not (Test-Path $msbuild)) {
    $vswhere = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
    if (Test-Path $vswhere) {
        $msbuild = & $vswhere -latest -requires Microsoft.Component.MSBuild -find MSBuild\**\Bin\MSBuild.exe | Select-Object -First 1
    }
}
if (-not $msbuild -or -not (Test-Path $msbuild)) {
    throw "MSBuild.exe introuvable. Installez Visual Studio ou Build Tools."
}

& $msbuild (Join-Path $root "RecompLauncherLibrary.csproj") /p:Configuration=Release /p:FrameworkPathOverride="$refPath" /nologo /v:minimal

$releaseDir = Join-Path $root "bin\Release"
$distDir = Join-Path $root "dist"
New-Item -ItemType Directory -Force -Path $distDir | Out-Null

$pextZip = Join-Path $distDir "RecompLauncherLibrary.zip"
$pextFile = Join-Path $distDir "RecompLauncherLibrary.pext"
if (Test-Path $pextZip) { Remove-Item $pextZip -Force }
if (Test-Path $pextFile) { Remove-Item $pextFile -Force }

Compress-Archive -Path @(
    (Join-Path $releaseDir "RecompLauncherLibrary.dll"),
    (Join-Path $releaseDir "extension.yaml"),
    (Join-Path $releaseDir "icon.png")
) -DestinationPath $pextZip -Force
Move-Item $pextZip $pextFile -Force

$scoopExtDir = Join-Path $env:USERPROFILE "scoop\apps\playnite\current\Extensions\RecompLauncherLibrary"
$appDataExtDir = Join-Path $env:APPDATA "Playnite\Extensions\RecompLauncherLibrary"
$targets = @()
if (Test-Path (Join-Path $env:USERPROFILE "scoop\apps\playnite\current\Extensions")) {
    $targets += $scoopExtDir
}
if (Test-Path (Join-Path $env:APPDATA "Playnite")) {
    $targets += $appDataExtDir
}

foreach ($targetDir in $targets) {
    if (Test-Path (Join-Path $targetDir "RecompLauncherLibrary.dll")) {
        try {
            Copy-Item (Join-Path $releaseDir "RecompLauncherLibrary.dll") $targetDir -Force
            Copy-Item (Join-Path $releaseDir "extension.yaml") $targetDir -Force
            Copy-Item (Join-Path $releaseDir "icon.png") $targetDir -Force
            Write-Host "Installed -> $targetDir"
        } catch {
            Write-Warning "Impossible de copier vers $targetDir (Playnite est peut-être ouvert)."
        }
    } else {
        New-Item -ItemType Directory -Force -Path $targetDir | Out-Null
        Copy-Item (Join-Path $releaseDir "RecompLauncherLibrary.dll") $targetDir -Force
        Copy-Item (Join-Path $releaseDir "extension.yaml") $targetDir -Force
        Copy-Item (Join-Path $releaseDir "icon.png") $targetDir -Force
        Write-Host "Installed -> $targetDir"
    }
}

Write-Host "Build OK -> $pextFile"
