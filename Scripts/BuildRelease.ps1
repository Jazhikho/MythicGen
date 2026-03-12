param(
    [string]$Configuration = "release",
    [string]$VersionLabel = "v0.1.0.0-rc",
    [string]$GodotExecutable = "godot-mono.exe"
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot
$artifacts = Join-Path $root "artifacts"
$staging = Join-Path $artifacts $VersionLabel
$windowsOutput = Join-Path $staging "windows"
$linuxOutput = Join-Path $staging "linux"
$releaseDocs = Join-Path $root "Docs\\Releases\\v0.1.0.0"
$sampleDocs = Join-Path $root "Content\\Samples\\CosmologyDossiers"

New-Item -ItemType Directory -Force -Path $windowsOutput | Out-Null
New-Item -ItemType Directory -Force -Path $linuxOutput | Out-Null

Push-Location $root
try {
    dotnet build MythicWorldGen.sln
    & $GodotExecutable --path . --headless --export-$Configuration "Windows Desktop" (Join-Path $windowsOutput "MythicWorldGen.exe")
    & $GodotExecutable --path . --headless --export-$Configuration "Linux/X11" (Join-Path $linuxOutput "MythicWorldGen.x86_64")

    Copy-Item README.md -Destination (Join-Path $windowsOutput "README.md") -Force
    Copy-Item README.md -Destination (Join-Path $linuxOutput "README.md") -Force
    Copy-Item LICENSE -Destination (Join-Path $windowsOutput "LICENSE") -Force
    Copy-Item LICENSE -Destination (Join-Path $linuxOutput "LICENSE") -Force
    Copy-Item $releaseDocs -Destination (Join-Path $windowsOutput "ReleaseDocs") -Recurse -Force
    Copy-Item $releaseDocs -Destination (Join-Path $linuxOutput "ReleaseDocs") -Recurse -Force
    Copy-Item $sampleDocs -Destination (Join-Path $windowsOutput "Samples") -Recurse -Force
    Copy-Item $sampleDocs -Destination (Join-Path $linuxOutput "Samples") -Recurse -Force
    Copy-Item (Join-Path $root "Schemas\\CosmologyDossier.v1.schema.json") -Destination (Join-Path $windowsOutput "CosmologyDossier.v1.schema.json") -Force
    Copy-Item (Join-Path $root "Schemas\\CosmologyDossier.v1.schema.json") -Destination (Join-Path $linuxOutput "CosmologyDossier.v1.schema.json") -Force

    Compress-Archive -Path (Join-Path $windowsOutput "*") -DestinationPath (Join-Path $artifacts "$VersionLabel-windows.zip") -Force
    Compress-Archive -Path (Join-Path $linuxOutput "*") -DestinationPath (Join-Path $artifacts "$VersionLabel-linux.zip") -Force
}
finally {
    Pop-Location
}
