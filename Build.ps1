$ErrorActionPreference = 'Stop'

$framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319'
$compiler = Join-Path $framework 'csc.exe'
if (!(Test-Path -LiteralPath $compiler)) {
    throw 'The Windows .NET Framework C# compiler is required.'
}

$output = Join-Path $PSScriptRoot 'TwitchChatWindow.exe'
$sources = @(
    (Join-Path $PSScriptRoot 'Overlay.cs')
    (Join-Path $PSScriptRoot 'TwitchChat.cs')
    (Join-Path $PSScriptRoot 'StreamMetrics.cs')
)
$manifest = Join-Path $PSScriptRoot 'app.manifest'
$icon = Join-Path $PSScriptRoot 'branding\TwitchChatWindow.ico'
$version = (Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot 'VERSION')).Trim()
if ($version -notmatch '^\d+\.\d+\.\d+$') {
    throw 'VERSION must contain major.minor.patch.'
}
$assemblyVersion = "$version.0"
$temp = New-Item -ItemType Directory -Path (Join-Path ([System.IO.Path]::GetTempPath()) ([guid]::NewGuid().ToString()))
try {
    $versionSource = Join-Path $temp.FullName 'Version.cs'
    @"
using System.Reflection;
[assembly: AssemblyVersion("$assemblyVersion")]
[assembly: AssemblyFileVersion("$assemblyVersion")]
[assembly: AssemblyInformationalVersion("$version")]
"@ | Set-Content -LiteralPath $versionSource -Encoding UTF8
    $buildManifest = Join-Path $temp.FullName 'app.manifest'
    (Get-Content -Raw -LiteralPath $manifest).Replace('@ASSEMBLY_VERSION@', $assemblyVersion) |
        Set-Content -LiteralPath $buildManifest -Encoding UTF8

    & $compiler /nologo /target:winexe /platform:anycpu /optimize+ /codepage:65001 /warnaserror+ `
        /reference:System.Net.Http.dll /reference:System.Runtime.Serialization.dll "/win32manifest:$buildManifest" "/win32icon:$icon" "/out:$output" @sources $versionSource
    if ($LASTEXITCODE -ne 0) {
        throw "Build failed with exit code $LASTEXITCODE."
    }
} finally {
    Remove-Item -Recurse -Force -LiteralPath $temp.FullName
}

Write-Output $output
