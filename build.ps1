$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    $compilerPath = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
    if (!(Test-Path -LiteralPath $compilerPath)) {
        $compilerPath = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
    }
    $metadataDir = Join-Path $env:WINDIR 'System32\WinMetadata'
    & $compilerPath /nologo /target:winexe /win32icon:AppIcon.ico /resource:AppIcon.ico,CubbyIcon /optimize+ /nowarn:1690,162,649 '/out:Cubby.exe' "/r:$metadataDir\Windows.Foundation.winmd" "/r:$metadataDir\Windows.UI.winmd" /r:System.Runtime.dll /r:System.Runtime.WindowsRuntime.dll /r:System.Numerics.dll /r:System.Numerics.Vectors.dll /r:System.Runtime.InteropServices.WindowsRuntime.dll /r:System.Management.dll Cubby.cs ManagedShortcuts.cs FolderAppearance.cs UnifiedSettings.cs DesktopTiles.cs
    if ($LASTEXITCODE -ne 0) { throw "Compiler failed with exit code $LASTEXITCODE" }
    Write-Output 'Build succeeded. The app has not been launched or installed.'
} finally {
    Pop-Location
}
