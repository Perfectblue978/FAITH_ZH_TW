$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$output = Join-Path $root 'build'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $compiler)) {
    $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
}
if (-not (Test-Path -LiteralPath $compiler)) { throw '.NET Framework C# compiler not found.' }
New-Item -ItemType Directory -Path $output -Force | Out-Null
& $compiler /nologo /codepage:65001 /optimize+ ("/out:" + (Join-Path $output 'Patch.exe')) (Join-Path $PSScriptRoot 'PlayerInstaller.cs')
if ($LASTEXITCODE -ne 0) { throw 'Compilation failed.' }
