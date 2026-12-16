$ErrorActionPreference = "Stop"

# THE GUIDE CARDS (D-066, 2026-12-13). Owner: "a las guias de discord las hagas mas visuales y mas de
# entender y que no sea tanto texto porque abruma leer tanto". A post in #guides is two messages: a
# short text (docs/discord-guides/<card>.md) with the HOW IT PLAYS picture, then the YOUR GEAR
# picture with the full guide as a file. What has to stay true:
#   - every guide the bot posts has its card: the text and both pictures, drawn by
#     tools/gen_guide_cards.ps1 (a picture is regenerated, never painted by hand);
#   - the short text fits one Discord message (2000 characters) and stays SHORT;
#   - no player text links to GitHub (D-046) or names a subclass that is not finished (D-061);
#   - the scripts stay ASCII (Windows PowerShell 5.1 reads a script without a BOM as ANSI).

$repoRoot = Split-Path -Parent $PSScriptRoot
$cardsDir = Join-Path $repoRoot "docs\discord-guides"
$tool = Get-Content -Raw (Join-Path $repoRoot "tools\discord.ps1")
$gen = Join-Path $repoRoot "tools\gen_guide_cards.ps1"
if (-not (Test-Path $gen)) { throw "tools\gen_guide_cards.ps1 draws the guide pictures; it is missing." }
$genSrc = Get-Content -Raw $gen
if ($genSrc -match '[^\x00-\x7F]') { throw "tools\gen_guide_cards.ps1 must stay ASCII (build a symbol with [char], as the arrows do)." }

$cards = @([regex]::Matches($tool, "Card = '(\w+)'; File = '[^']+'") | ForEach-Object { $_.Groups[1].Value })
if ($cards.Count -lt 13) { throw "Every guide in tools\discord.ps1 names its card; found $($cards.Count)." }

# the subclasses that are not finished yet (D-061): no player text names them
$closed = @('Berserker', 'Stunner', 'Yoyo Master', 'Necromancer', 'Arcane Bard', 'Virtuoso')
Add-Type -AssemblyName System.Drawing
foreach ($card in $cards) {
    if ($genSrc -notmatch "(?m)^  $card = @\{") { throw "tools\gen_guide_cards.ps1 has no card '$card'." }
    $md = Join-Path $cardsDir "$card.md"
    if (-not (Test-Path $md)) { throw "docs\discord-guides\$card.md (the short text of its post) is missing." }
    $text = [IO.File]::ReadAllText($md, [Text.Encoding]::UTF8)
    if ($text.Length -gt 1500) { throw "$card.md is $($text.Length) characters: the short text stays short (1500 at most; the full guide goes as a file)." }
    if ($text -match '(?i)github') { throw "$card.md links to GitHub: the players' door is the Discord (D-046)." }
    foreach ($name in $closed) { if ($text -match [regex]::Escape($name)) { throw "$card.md names $name, a subclass that is not finished (D-061)." } }
    foreach ($pic in @("$card-play.png", "$card-gear.png")) {
        $path = Join-Path $cardsDir $pic
        if (-not (Test-Path $path)) { throw "docs\discord-guides\$pic is missing: tools\gen_guide_cards.ps1 -Name $card draws it." }
        $img = [System.Drawing.Image]::FromFile($path)
        $w = $img.Width; $img.Dispose()
        if ($w -ne 1280) { throw "$pic is $w pixels wide; the cards are 1280 (tools\gen_guide_cards.ps1)." }
    }
}
# the full guide that goes with a card is a player's text too
foreach ($m in [regex]::Matches($tool, "File = '([^']+)'")) {
    $full = [IO.File]::ReadAllText((Join-Path $repoRoot $m.Groups[1].Value), [Text.Encoding]::UTF8)
    foreach ($name in $closed) { if ($full -match "\b$([regex]::Escape($name))\b") { throw "$($m.Groups[1].Value) names $name, a subclass that is not finished (D-061)." } }
}

Write-Host "Discord guide cards source smoke test passed."