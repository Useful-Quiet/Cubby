$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    $compilerPath = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
    if (!(Test-Path -LiteralPath $compilerPath)) { $compilerPath = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe' }
    $testDir = Join-Path $PSScriptRoot 'test-output'
    New-Item -ItemType Directory -Path $testDir -Force | Out-Null
    $testExe = Join-Path $testDir 'ManagedShortcutsTests.exe'
    & $compilerPath /nologo /target:exe "/out:$testExe" ManagedShortcuts.cs ManagedShortcutsTests.cs
    if ($LASTEXITCODE -ne 0) { throw 'Test compilation failed' }
    & $testExe $testDir
    if ($LASTEXITCODE -ne 0) { throw 'Shortcut tests failed' }
    $metadataDir = Join-Path $env:WINDIR 'System32\WinMetadata'
    $featureExe = Join-Path $testDir 'FolderFeatureTests.exe'
    & $compilerPath /nologo /target:exe /main:FolderFeatureTests "/out:$featureExe" /resource:AppIcon.ico,CubbyIcon /nowarn:1690,162,649 "/r:$metadataDir\Windows.Foundation.winmd" "/r:$metadataDir\Windows.UI.winmd" /r:System.Runtime.dll /r:System.Runtime.WindowsRuntime.dll /r:System.Numerics.dll /r:System.Numerics.Vectors.dll /r:System.Runtime.InteropServices.WindowsRuntime.dll /r:System.Management.dll Cubby.cs ManagedShortcuts.cs FolderAppearance.cs UnifiedSettings.cs DesktopTiles.cs FolderFeatureTests.cs
    if ($LASTEXITCODE -ne 0) { throw 'Folder appearance test compilation failed' }
    & $featureExe $testDir
    if ($LASTEXITCODE -ne 0) { throw 'Folder appearance tests failed' }
} finally { Pop-Location }
