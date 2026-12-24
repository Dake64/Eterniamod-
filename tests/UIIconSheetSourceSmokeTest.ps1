$ErrorActionPreference = "Stop"

# THE MENU'S ICONS (2026-12-20). Owner, on the Soul page: "si puedes mejorarlas dimelas te puedes
# apoyar con pixel art tambien para la ui". The pages of the hub draw their icons from one sheet,
# Content/UI/EterniaIcons.png, which tools/gen_ui_icons.js draws (never by hand, D-028).
# EterniaIcons.Icon finds a cell by its NUMBER, so the enum and the generator's ICONS must list the
# same names in the same order: an icon added in the middle of one list and not the other would
# show the wrong picture on every icon after it. And the sheet must be the size that list needs.

Add-Type -AssemblyName System.Drawing
$repoRoot = Split-Path -Parent $PSScriptRoot
$cs = Get-Content -Raw (Join-Path $repoRoot "Content\UI\EterniaIcons.cs")
$js = Get-Content -Raw (Join-Path $repoRoot "tools\gen_ui_icons.js")

$enum = [regex]::Match($cs, 'public enum Icon\s*\{([\s\S]*?)\}')
if (-not $enum.Success) { throw "EterniaIcons.cs must declare 'public enum Icon'." }
$body = [regex]::Replace($enum.Groups[1].Value, '//[^\n]*', '')
$enumNames = @($body -split ',' | ForEach-Object { $_.Trim() } | Where-Object { $_ -ne '' })

$jsNames = @([regex]::Matches($js, '(?m)^\s*\["(\w+)",') | ForEach-Object { $_.Groups[1].Value })

if ($enumNames.Count -lt 40) { throw "Expected 40+ icons in EterniaIcons.Icon; found $($enumNames.Count)." }
if ($enumNames.Count -ne $jsNames.Count) { throw "EterniaIcons.Icon has $($enumNames.Count) names, gen_ui_icons.js draws $($jsNames.Count)." }
for ($i = 0; $i -lt $enumNames.Count; $i++) {
    if ($enumNames[$i] -ne $jsNames[$i]) { throw "Icon $i is '$($enumNames[$i])' in EterniaIcons.cs but '$($jsNames[$i])' in gen_ui_icons.js: keep the two lists in the same order." }
}

if ($cs -notmatch 'public const int Cell = 24;' -or $cs -notmatch 'private const int Columns = 8;' -or $js -notmatch 'const CELL = 12;' -or $js -notmatch 'const COLUMNS = 8;') {
    throw "The sheet's cells are 12x12 art pixels (24 px at 2x), eight a row, in both files."
}

$png = Join-Path $repoRoot "Content\UI\EterniaIcons.png"
if (-not (Test-Path $png)) { throw "Content/UI/EterniaIcons.png is missing: run node tools/gen_ui_icons.js." }
$img = [System.Drawing.Image]::FromFile($png)
try {
    $rows = [math]::Ceiling($enumNames.Count / 8)
    if ($img.Width -ne 8 * 24 -or $img.Height -ne $rows * 24) { throw "EterniaIcons.png is $($img.Width)x$($img.Height); $($enumNames.Count) icons need $(8 * 24)x$($rows * 24). Run node tools/gen_ui_icons.js." }
} finally { $img.Dispose() }

if ($cs -notmatch 'public override void Unload\(\)\s*\{\s*sheet = null;') { throw "EterniaIcons must drop its texture on Unload (a static Asset outlives a reload)." }

Write-Host "UI icon sheet source smoke test passed."
