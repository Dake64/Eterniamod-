$ErrorActionPreference = "Stop"

# WHICH BUILD IS ON THE WORKSHOP? (2026-09-17). The published 0.2 turned out to be commit eeb8876,
# hours before the day's work, and the CHANGELOG had credited that work to it. The rule since
# (docs/decision-log.md): a version is closed by the .tmod that was uploaded, not by the commits,
# and tools/tmod-inspect.ps1 is how a build is identified -- its packed description.txt names the
# commit. This test pins the tool's contract and, where a built .tmod exists, runs it for real.

$repoRoot = Split-Path -Parent $PSScriptRoot
$tool = Join-Path $repoRoot "tools\tmod-inspect.ps1"
if (-not (Test-Path $tool)) { throw "tools/tmod-inspect.ps1 is missing: it is how a published build is identified." }
$src = Get-Content -Raw $tool
foreach ($pin in @('\[switch\] \$List', '\[string\] \$Extract', '\[string\] \$OutFile', 'if \(\$magic -ne "TMOD"\)', '\$name = \$r\.ReadString\(\)', '\$version = \$r\.ReadString\(\)', 'DeflateStream', 'is not packed in')) {
    if ($src -notmatch $pin) { throw "tmod-inspect.ps1 lost part of its contract: $pin" }
}
if ($src -notmatch [regex]::Escape('steamapps\workshop\content\1281930\3801748753')) { throw "tmod-inspect.ps1's header names the Workshop copy's path (the mod's item id is 3801748753)." }

# The real thing, when the game has built the mod on this machine.
$built = Join-Path (Split-Path -Parent (Split-Path -Parent $repoRoot)) "Mods\ETERNIA.tmod"
if (Test-Path $built) {
    $head = & powershell -NoProfile -ExecutionPolicy Bypass -File $tool $built 2>&1 | Select-Object -First 1
    if ($head -notmatch '^Eternia \d+\.\d+(?:\.\d+)? \(tModLoader [\d.]+\), \d+ files, \d+ bytes$') { throw "tmod-inspect.ps1 should read the built mod's name, version and file count; it said: $head" }
    $desc = (& powershell -NoProfile -ExecutionPolicy Bypass -File $tool $built -Extract description.txt 2>&1) -join "`n"
    if ($desc -notmatch 'STATE OF THE MOD \(\d+\.\d+(?:\.\d+)?\)') { throw "tmod-inspect.ps1 -Extract description.txt should inflate the packed description (it carries the STATE OF THE MOD line)." }
    $list = & powershell -NoProfile -ExecutionPolicy Bypass -File $tool $built -List 2>&1
    if (-not ($list -contains 'description.txt') -or -not ($list -contains 'Info')) { throw "tmod-inspect.ps1 -List should name every packed file (description.txt and Info at least)." }
    Write-Host "tmod-inspect ran against $built ($head)."
} else {
    Write-Host "No built .tmod at $built; the tool's contract is pinned, its run is skipped."
}

Write-Host "Tmod inspect source smoke test passed."
