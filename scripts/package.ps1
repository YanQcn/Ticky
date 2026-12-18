[CmdletBinding()]
param([string]$OutputDirectory = (Join-Path (Split-Path $PSScriptRoot) 'bin'))
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$work = Join-Path ([IO.Path]::GetTempPath()) ('Ticky-build-' + [guid]::NewGuid())
$null = New-Item -ItemType Directory -Path $work
$out = (New-Item -ItemType Directory -Force -Path $OutputDirectory).FullName
# Build in isolation. The running app, its data and the tracked previews are untouched.
foreach ($name in 'Ticky.cs','Features.cs','Ticky.ico','build.ps1') {
    Copy-Item -LiteralPath (Join-Path $root $name) -Destination $work
}
Push-Location $work
try {
    & .\build.ps1
    if ($LASTEXITCODE -ne 0 -or !(Test-Path Ticky.exe)) { throw 'Compilation failed' }
    $app = Start-Process -FilePath "$work\Ticky.exe" -ArgumentList '--test' -WorkingDirectory $work -PassThru -WindowStyle Hidden
    if (!$app.WaitForExit(90000)) { throw 'Ticky self-test timeout' }
    if ($app.ExitCode -ne 0 -or !(Test-Path test.log) -or (Get-Content test.log -Raw) -notmatch '^PASS ') {
        if (Test-Path test.log) { Get-Content test.log }
        throw 'Self-test failed'
    }
    Write-Host 'Ticky self-test passed.'
    $files = @('Ticky.exe','LICENSE','使用说明.txt','QuickStart.txt')
    foreach ($name in $files[1..3]) {
        Copy-Item -LiteralPath (Join-Path $root $name) -Destination $work
    }
    $zip = Join-Path $out 'Ticky-Windows.zip'
    Compress-Archive -LiteralPath $files -DestinationPath $zip -Force
    $check = Join-Path $work 'unpacked'
    Expand-Archive -LiteralPath $zip -DestinationPath $check
    if (Compare-Object $files (Get-ChildItem $check -Force -Name)) { throw 'Unexpected ZIP contents' }
    foreach ($name in $files) {
        if ((Get-FileHash -LiteralPath $name).Hash -ne (Get-FileHash -LiteralPath (Join-Path $check $name)).Hash) {
            throw "ZIP round-trip failed for $name"
        }
    }
    $hash = (Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash.ToLowerInvariant()
    "$hash  Ticky-Windows.zip" | Set-Content -LiteralPath "$zip.sha256" -Encoding ASCII
    Write-Host "Verified $zip ($hash)"
} finally {
    Pop-Location
}
