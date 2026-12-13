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
} finally { Pop-Location }
