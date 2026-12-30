$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$description = Get-Content -Raw (Join-Path $repoRoot "description.txt")
$workshop = Get-Content -Raw (Join-Path $repoRoot "description_workshop.txt")
$build = Get-Content -Raw (Join-Path $repoRoot "build.txt")

foreach ($pair in @(
    @{Name="description.txt"; Content=$description},
    @{Name="description_workshop.txt"; Content=$workshop})) {
    if ($pair.Content -match "Modify this file|This description will show up") {
        throw "$($pair.Name) should not contain the default tModLoader template text."
    }

    foreach ($term in @("Soul", "Warrior", "Mage", "Ranger", "Summoner", "promotion")) {
        if ($pair.Content -notmatch $term) {
            throw "$($pair.Name) should describe the core Eternia class/Soul loop and mention '$term'."
        }
    }
}

if ($build -notmatch "displayName = Eternia") {
    throw "build.txt should keep the Eternia display name."
}

# The version, the STATE OF THE MOD and the CHANGELOG move together (owner, 2026-09-16: "en la
# descripcion del mod puedes agregar los cambios que hacemos y decir que si funciona"). Every
# published build bumps build.txt, and both descriptions carry that version's state line and a
# changelog entry at the top -- so nobody ships 0.3 with a page that still says 0.2.
$version = [regex]::Match($build, '(?m)^version = (\d+\.\d+(?:\.\d+)?)\s*$').Groups[1].Value
if ([string]::IsNullOrEmpty($version)) { throw "build.txt needs a version = X.Y line." }
$escaped = [regex]::Escape($version)
foreach ($pair in @(
    @{Name="description.txt"; Content=$description},
    @{Name="description_workshop.txt"; Content=$workshop})) {
    $text = $pair.Content
    if ($text -notmatch "STATE OF THE MOD \($escaped\)") { throw "$($pair.Name) must carry a 'STATE OF THE MOD ($version)' section: say what works, honestly." }
    foreach ($word in @('playtested', 'not balance-tested', 'multiplayer', 'experimental')) {
        if ($text -notmatch $word) { throw "$($pair.Name)'s state section should say what is $word." }
    }
    $changelog = [regex]::Match($text, '(?s)CHANGELOG\s*\n(.*)$').Groups[1].Value
    if ([string]::IsNullOrEmpty($changelog)) { throw "$($pair.Name) needs a CHANGELOG section at the end." }
    if ($changelog -notmatch ("^" + $escaped + " \(\d{4}-\d{2}-\d{2}\)")) { throw "$($pair.Name)'s CHANGELOG must start with the current version '$version (YYYY-MM-DD)': add this build's entry." }
    if ($changelog -notmatch '(?m)^0\.1') { throw "$($pair.Name)'s CHANGELOG keeps the first public build (0.1) at the bottom." }
    if ($text -notmatch "FIRST STEPS") { throw "$($pair.Name) tells a new player the first steps (the Eternal, equip the Soul, the keys)." }
}

# Steam caps a Workshop description at 8000 characters and tModLoader refuses to publish past
# it. The CHANGELOG grows with every change (2026-09-17: it crossed 8200), so the rule is: the
# current version's entry in full, every older version one line, the full history in the in-game
# description -- and this pin, with headroom, so a publish never fails on it.
$workshopChars = $workshop.Replace("`r", "").Length
if ($workshopChars -gt 7900) { throw "description_workshop.txt is $workshopChars characters; Steam's limit is 8000. Collapse an older CHANGELOG version to one line or tighten the current entry." }

# The guides have no wiki (owner, 2026-09-16: "como podriamos mostrar las guias a los jugadores
# porque no tengo wiki del mod"). Since 2026-10-06 the players' door is the DISCORD, not GitHub
# (owner: "puedes quitar el link de github de todas partes para que no salga y se metan mejor al
# discord"): the guides are one post each in #guides, build.txt's homepage -- the "Visit the
# Mod's Homepage" button on the in-game mod page -- opens the Discord, and both descriptions send
# players there. GitHub stays the source (the README, docs/), never a link a player is given.
$guidesUrl = "https://discord.gg/FSdekkxq6Y"
if ($build -notmatch ("(?m)^homepage = " + [regex]::Escape($guidesUrl) + "\s*$")) { throw "build.txt needs 'homepage = $guidesUrl' so the in-game mod page opens the Discord, where the guides are." }
foreach ($pair in @(
    @{Name="description.txt"; Content=$description},
    @{Name="description_workshop.txt"; Content=$workshop})) {
    if ($pair.Content -notmatch "GUIDES" -or $pair.Content -notmatch "#guides" -or $pair.Content -notmatch [regex]::Escape($guidesUrl)) { throw "$($pair.Name) must carry a GUIDES section sending players to the Discord's #guides ($guidesUrl)." }
}
$playerFacing = [ordered]@{
    "build.txt" = $build; "description.txt" = $description; "description_workshop.txt" = $workshop
    "changelog.txt" = (Get-Content -Raw (Join-Path $repoRoot "changelog.txt"))
    "en-US.hjson" = (Get-Content -Raw (Join-Path $repoRoot "en-US.hjson"))
}
foreach ($name in $playerFacing.Keys) {
    if ($playerFacing[$name] -match '(?i)github') { throw "$name mentions GitHub: players are sent to the Discord, not to GitHub." }
}
foreach ($file in Get-ChildItem (Join-Path $repoRoot "Content") -Recurse -Filter *.cs) {
    if ((Get-Content -Raw $file.FullName) -match '(?i)"[^"\r\n]*github[^"\r\n]*"') { throw "$($file.Name) shows players a text that mentions GitHub: send them to the Discord." }
}
$readme = Get-Content -Raw (Join-Path $repoRoot "README.md")
foreach ($link in @("docs/progression-guide.md", "docs/swordsman-guide.md", "docs/fighter-guide.md", "docs/guardian-guide.md")) {
    if ($readme -notmatch [regex]::Escape($link)) { throw "The root README (the players' landing page) must link $link." }
    if (-not (Test-Path (Join-Path $repoRoot $link))) { throw "$link is linked from the README but does not exist." }
}
# The guides in English (owner, 2026-09-23: "mejor haz que las guias sean en ingles"): every
# subclass guide has its translation in docs\en\ -- the one the Discord's #guides posts, linked
# from the README -- and the translation keeps its original's shape: the same "## " sections and
# the same table rows, so a guide changed in one language and not the other shows up here.
foreach ($name in @("swordsman-guide.md", "fighter-guide.md", "guardian-guide.md", "infinity-mage-guide.md", "cursed-mage-guide.md", "elementalist-guide.md", "archer-guide.md", "gunslinger-guide.md", "energy-gunner-guide.md", "advanced-summoner-guide.md", "beast-tamer-guide.md")) {
    $englishPath = Join-Path $repoRoot "docs\en\$name"
    if (-not (Test-Path $englishPath)) { throw "docs\en\$name is missing: the Discord posts the English guides." }
    $spanish = Get-Content -Raw -Encoding UTF8 (Join-Path $repoRoot "docs\$name")
    $english = Get-Content -Raw -Encoding UTF8 $englishPath
    foreach ($shape in @(@{ What = "sections"; Pattern = '(?m)^## ' }, @{ What = "table rows"; Pattern = '(?m)^\s*\|' })) {
        $inSpanish = [regex]::Matches($spanish, $shape.Pattern).Count
        $inEnglish = [regex]::Matches($english, $shape.Pattern).Count
        if ($inSpanish -ne $inEnglish) { throw "docs\en\$name has $inEnglish $($shape.What) and docs\$name $inSpanish -- a guide changed in one language only: update the other." }
    }
    if ($readme -notmatch [regex]::Escape("docs/en/$name")) { throw "The root README must link the English guide docs/en/$name." }
}
if ($build -notmatch 'buildIgnore = .*\*\.md') { throw "The README and the guides are markdown; buildIgnore must keep *.md out of the .tmod." }

# The .tmod ships whatever buildIgnore does not exclude. docs\ (650 KB) and tests\ (830 KB)
# were being packed into the mod for nothing; tools\ was already excluded.
foreach ($folder in @('tools', 'docs', 'tests')) {
    if ($build -notmatch ("buildIgnore = .*" + $folder + '\\\*')) {
        throw "build.txt buildIgnore should exclude $folder\* from the .tmod."
    }
}

# The mod icon was tModLoader's "MOD" placeholder logo (and its "M" for the small one) -- the
# first thing anyone installing the mod saw. tools/gen_icon.js draws the mod's own: the crystal
# of the Soul with its four fires (D-105). Pinned by size and by NOT being the placeholder.
# icon_workshop.png is what tModLoader sends to Steam (icon.png only if it is missing): the same
# drawing, big, square and under Steam's 1 MB for a preview, and kept out of the .tmod.
Add-Type -AssemblyName System.Drawing
foreach ($pair in @(
    @{ File = "icon.png";       Size = 80; Placeholder = "73D5BFAC3CAEB689017238C2556BF42C" },
    @{ File = "icon_small.png"; Size = 30; Placeholder = "B6312497F1D2820F337AA8EC14209077" })) {
    $path = Join-Path $repoRoot $pair.File
    if (-not (Test-Path $path)) { throw "$($pair.File) is missing; tModLoader would show no icon." }
    if ((Get-FileHash $path -Algorithm MD5).Hash -eq $pair.Placeholder) { throw "$($pair.File) is still tModLoader's placeholder logo." }
    $img = [System.Drawing.Image]::FromFile($path)
    try {
        if ($img.Width -ne $pair.Size -or $img.Height -ne $pair.Size) { throw "$($pair.File) is $($img.Width)x$($img.Height); tModLoader requires $($pair.Size)x$($pair.Size)." }
    } finally { $img.Dispose() }
}
$steam = Join-Path $repoRoot "icon_workshop.png"
if (-not (Test-Path $steam)) { throw "icon_workshop.png is missing; Steam would get the 80x80 icon blown up." }
if ((Get-Item $steam).Length -ge 1MB) { throw "icon_workshop.png must stay under 1 MB, Steam's limit for a preview." }
$img = [System.Drawing.Image]::FromFile($steam)
try { if ($img.Width -ne $img.Height -or $img.Width -lt 512) { throw "icon_workshop.png is $($img.Width)x$($img.Height); it should be square and at least 512." } } finally { $img.Dispose() }
if ($build -notmatch 'buildIgnore = .*icon_workshop\.png') { throw "build.txt buildIgnore should exclude icon_workshop.png from the .tmod: only the upload uses it." }

# The community (owner, 2026-09-23: "en la descripcion puedes agregar este link que es el del
# grupo del discord"): both descriptions carry the invite, so a player on the Workshop page and a
# player on the in-game mod page both find where to report and talk balance.
$discord = "https://discord.gg/FSdekkxq6Y"
foreach ($pair in @(
    @{Name="description.txt"; Content=$description},
    @{Name="description_workshop.txt"; Content=$workshop})) {
    if ($pair.Content -notmatch [regex]::Escape($discord)) { throw "$($pair.Name) must carry the Discord invite ($discord)." }
}

# The Workshop CHANGE NOTES: tModLoader reads changelog.txt from the mod's source folder when it
# publishes (the literal sits among its publish properties -- displayname, author, homepage,
# description, changelog), so the notes of an upload are this file. It moves with the version,
# like the descriptions: an upload whose notes still describe the last one lies on Steam.
$notesPath = Join-Path $repoRoot "changelog.txt"
if (-not (Test-Path $notesPath)) { throw "changelog.txt is missing: tModLoader uploads it as the Workshop change notes." }
$notes = Get-Content -Raw $notesPath
if ($notes -notmatch ("^" + $escaped + "\b")) { throw "changelog.txt must open with the current version ($version): it is this upload's change notes." }
if ($notes -notmatch [regex]::Escape($discord)) { throw "changelog.txt should close with the Discord invite." }

Write-Host "Mod metadata source smoke test passed (version $version, state and changelog in step)."
