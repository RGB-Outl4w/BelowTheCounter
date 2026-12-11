param(
    [string] $GameDir = $env:PROBABLY_STOLEN_GAME_DIR,
    [switch] $InstallLocal
)

$ErrorActionPreference = 'Stop'
$project = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..')).Path
if (-not $GameDir) {
    $GameDir = Join-Path ${env:ProgramFiles(x86)} 'Steam/steamapps/common/Probably Stolen'
}
$GameDir = (Resolve-Path -LiteralPath $GameDir).Path
dotnet build (Join-Path $project 'BelowTheCounter.csproj') -c Release "-p:GameDir=$GameDir"
if ($LASTEXITCODE -ne 0) { throw 'Mod build failed.' }

$build = Join-Path $project 'bin/Release/netstandard2.1'
$package = Join-Path $project 'dist/BelowTheCounter'
New-Item -ItemType Directory -Force -Path $package | Out-Null
$entries = 'BelowTheCounter.dll', 'manifest.xml', 'Data', 'Localization', 'Textures'
foreach ($entry in $entries) {
    $source = if ($entry -eq 'BelowTheCounter.dll') { $build } else { $project }
    Copy-Item -LiteralPath (Join-Path $source $entry) -Destination $package -Recurse -Force
}

$dll = Join-Path $package 'BelowTheCounter.dll'
dotnet build (Join-Path $project 'tests/Verify.csproj') -c Release "-p:GameDir=$GameDir"
if ($LASTEXITCODE -ne 0) { throw 'Verification build failed.' }
dotnet (Join-Path $project 'tests/bin/Release/net10.0/Verify.dll') $dll $GameDir
if ($LASTEXITCODE -ne 0) { throw 'Package verification failed.' }

[xml] $manifest = Get-Content -LiteralPath (Join-Path $package 'manifest.xml') -Raw
$archive = Join-Path (Split-Path -Parent $package) "BelowTheCounter-$($manifest.Manifest.ModVersion).zip"
Compress-Archive -LiteralPath $package -DestinationPath $archive -Force

if ($InstallLocal) {
    $mods = Join-Path $GameDir 'Mods'
    $installed = Join-Path $mods 'BelowTheCounter'
    if (Get-Process 'Probably Stolen' -ErrorAction SilentlyContinue) {
        throw 'Close Probably Stolen before replacing the local test build.'
    }
    New-Item -ItemType Directory -Force -Path $installed | Out-Null
    foreach ($entry in $entries) {
        Copy-Item -LiteralPath (Join-Path $package $entry) -Destination $installed -Recurse -Force
    }
    Write-Output "Installed locally at $installed"
}
Write-Output "Workshop content folder $package"
Write-Output "Local install archive $archive"
