$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot
$publishDir = Join-Path $root "artifacts\publish\win-x64"
$installerDir = Join-Path $root "artifacts\installer"
$controlCanSource = Join-Path $root "bin\x64\Debug\net8.0-windows\ControlCAN.dll"
$issPath = Join-Path $PSScriptRoot "W12_7S.iss"
$portableZip = Join-Path $installerDir "W12_7S_Portable_1.0.0_x64.zip"

New-Item -ItemType Directory -Force -Path $publishDir | Out-Null
New-Item -ItemType Directory -Force -Path $installerDir | Out-Null

dotnet publish (Join-Path $root "W12_7S.csproj") `
    -c Release `
    -r win-x64 `
    --self-contained true `
    -p:PublishSingleFile=false `
    -p:PublishReadyToRun=false `
    -o $publishDir

if (Test-Path $controlCanSource) {
    Copy-Item -LiteralPath $controlCanSource -Destination (Join-Path $publishDir "ControlCAN.dll") -Force
}
else {
    Write-Warning "ControlCAN.dll was not found. Copy it to $publishDir manually."
}

if (Test-Path $portableZip) {
    Remove-Item -LiteralPath $portableZip -Force
}

Compress-Archive -Path (Join-Path $publishDir "*") -DestinationPath $portableZip -Force

$isccCandidates = @(
    "C:\Program Files (x86)\Inno Setup 6\ISCC.exe",
    "C:\Program Files\Inno Setup 6\ISCC.exe"
)

$iscc = $isccCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1

if ($iscc) {
    & $iscc $issPath
    Write-Host "安装包已生成到 $installerDir"
}
else {
    Write-Warning "Inno Setup was not found. Portable package created: $portableZip"
    Write-Warning "Install Inno Setup 6 and run this script again to build the setup exe."
}
