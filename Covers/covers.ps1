# Started by "Get covers.bat"
$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$top = Split-Path -Parent $here
$titles = Join-Path $top 'APPS\APP_RIPTOPLCROSSBAR\titles.txt'
if (-not (Test-Path $titles)) {
    Write-Host 'Extract the whole RiptOPL-Crossbar-USB.zip first, then start this from the extracted folder.'
    exit 1
}
Add-Type -Path (Join-Path $here 'covers.cs') -ReferencedAssemblies System.Drawing
Write-Host 'PS2 covers for RiptOPL'
Write-Host ''
Write-Host '  1  North America   (about 1,900 covers, 350 MB to download)'
Write-Host '  2  Europe          (about 3,400 covers, 600 MB)'
Write-Host '  3  Japan and Asia  (about 4,500 covers, 800 MB)'
Write-Host '  4  All of them'
Write-Host ''
do { $pick = (Read-Host 'Which games? Type a number and press Enter').Trim() } until ($pick -match '^[1-4]$')
Write-Host ''
Write-Host 'You can close this window at any time. The next run goes on from there.'
$failed = [Covers]::Run($titles, (Join-Path $here 'downloaded'), $top, [int]$pick)
Write-Host ''
if (Test-Path (Join-Path $top 'ART\art.tar')) {
    Write-Host 'Done. Copy the ART folder to the PS2''s internal drive, next to APPS and THM.'
}
if ($failed -gt 0) { exit 1 }
