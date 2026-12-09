param(
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64",
    [string]$Version
)

$ErrorActionPreference = "Stop"

$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "..")
$project = Join-Path $repoRoot "src\Pickwise\Pickwise.csproj"
$artifacts = Join-Path $repoRoot "artifacts"
$publishDir = Join-Path $artifacts "publish\Pickwise-$Runtime"
$zipPath = Join-Path $artifacts "Pickwise-$Runtime.zip"
$releaseDir = Join-Path $artifacts "releases"

if ([string]::IsNullOrWhiteSpace($Version)) {
    $Version = (& dotnet msbuild $project -getProperty:Version).Trim()
    if ($LASTEXITCODE -ne 0) { throw "Could not read the project version." }
}

New-Item -ItemType Directory -Force -Path $artifacts | Out-Null
if (Test-Path $publishDir) {
    Remove-Item -LiteralPath $publishDir -Recurse -Force
}
if (Test-Path $zipPath) {
    Remove-Item -LiteralPath $zipPath -Force
}

dotnet publish $project -c $Configuration -r $Runtime --self-contained false -o $publishDir
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed." }
Compress-Archive -Path (Join-Path $publishDir "*") -DestinationPath $zipPath -Force

if (-not (Get-Command vpk -ErrorAction SilentlyContinue)) {
    throw "Velopack CLI is required. Install it with: dotnet tool install -g vpk"
}

vpk pack --packId Pickwise --packVersion $Version --packDir $publishDir --mainExe Pickwise.exe --packTitle Pickwise --packAuthors Pickwise --runtime $Runtime --framework net8-x64-desktop --shortcuts StartMenuRoot --outputDir $releaseDir
if ($LASTEXITCODE -ne 0) { throw "vpk pack failed." }

Write-Host "Created portable archive: $zipPath"
Write-Host "Created installer/update release in: $releaseDir"
