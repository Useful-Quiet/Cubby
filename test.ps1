$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    $compilerPath = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
    if (!(Test-Path -LiteralPath $compilerPath)) { $compilerPath = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe' }
    $testDir = Join-Path $PSScriptRoot 'test-output'
    New-Item -ItemType Directory -Path $testDir -Force | Out-Null
    $testExe = Join-Path $testDir 'ManagedShortcutsTests.exe'
    & $compilerPath /nologo /target:exe "/out:$testExe" ManagedShortcuts.cs ShortcutRecovery.cs ManagedShortcutsTests.cs
    if ($LASTEXITCODE -ne 0) { throw 'Test compilation failed' }
    & $testExe $testDir
    if ($LASTEXITCODE -ne 0) { throw 'Shortcut tests failed' }
    $iconResources = @(Get-ChildItem (Join-Path $PSScriptRoot 'Icons') -Filter '*.ico' | Sort-Object Name | ForEach-Object { '/resource:' + $_.FullName + ',Category.' + $_.BaseName })
    $iconResources += @(Get-ChildItem (Join-Path $PSScriptRoot 'Icons') -Filter '*.png' | Sort-Object Name | ForEach-Object { '/resource:' + $_.FullName + ',CategoryPng.' + $_.BaseName })
    $metadataDir = Join-Path $env:WINDIR 'System32\WinMetadata'
    $featureExe = Join-Path $testDir 'FolderFeatureTests.exe'
    & $compilerPath /nologo /target:exe /main:FolderFeatureTests "/out:$featureExe" /resource:AppIcon.ico,CubbyIcon /nowarn:1690,162,649 "/r:$metadataDir\Windows.Foundation.winmd" "/r:$metadataDir\Windows.UI.winmd" /r:System.Runtime.dll /r:System.Runtime.WindowsRuntime.dll /r:System.Numerics.dll /r:System.Numerics.Vectors.dll /r:System.Runtime.InteropServices.WindowsRuntime.dll /r:System.Management.dll /r:System.Web.Extensions.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll @iconResources Cubby.cs DesktopTransfer.cs ShortcutRecovery.cs DesktopRecovery.cs GitHubUpdater.cs PopupDismissal.cs CubbyStorage.cs CategoryIcons.cs ManagedShortcuts.cs FolderAppearance.cs UnifiedSettings.cs DesktopTiles.cs FolderFeatureTests.cs
    if ($LASTEXITCODE -ne 0) { throw 'Folder appearance test compilation failed' }
    & $featureExe $testDir
    if ($LASTEXITCODE -ne 0) { throw 'Folder appearance tests failed' }
} finally { Pop-Location }
