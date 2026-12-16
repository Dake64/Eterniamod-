$ErrorActionPreference = "Stop"

# Every Eternia armour piece draws its OWN equip sheet on the player: <Helm>_Head.png,
# <Chest>_Body.png, <Legs>_Legs.png, and for four chests a <Chest>_Back.png cape. This test
# asks what the game needs to WEAR them -- not whether files exist (docs/decision-log.md,
# 2026-09-10: "existe y mide X" passed while every helmet was unequippable).
#
#   - every piece carries [AutoloadEquip(<its type>)]: without it nothing registers the
#     sheet, GetEquipSlot returns -1 and the piece cannot be equipped;
#   - no piece borrows a vanilla slot any more (that was the Molten body under a Steelbound
#     helm);
#   - the base class hides the skin the sheets replace and attaches any cape;
#   - every sheet is the exact size the game slices, every frame/cell the game reads is
#     drawn, the walk actually varies;
#   - and every sheet is at Terraria's pixel scale: 2x2 texture pixels per art pixel,
#     which is what every vanilla sheet measures. A 1x helmet on the 2x body was the
#     "dome" that started the rework.

Add-Type -AssemblyName System.Drawing

$repoRoot = Split-Path -Parent $PSScriptRoot
$armorDir = Join-Path $repoRoot "Content\Items\Armor"

function Read-Bitmap($path) {
    $s = [System.Drawing.Image]::FromFile($path)
    try { return New-Object System.Drawing.Bitmap $s } finally { $s.Dispose() }
}
function Count-Region($b, $x0, $y0, $w, $h) {
    $n = 0
    for ($y = $y0; $y -lt $y0 + $h; $y++) { for ($x = $x0; $x -lt $x0 + $w; $x++) { if ($b.GetPixel($x, $y).A -gt 8) { $n++ } } }
    return $n
}
function Region-Signature($b, $x0, $y0, $w, $h) {
    $sb = New-Object System.Text.StringBuilder
    for ($y = $y0; $y -lt $y0 + $h; $y++) { for ($x = $x0; $x -lt $x0 + $w; $x++) { $c = $b.GetPixel($x, $y); if ($c.A -lt 8) { [void]$sb.Append('.') } else { [void]$sb.Append([char](65 + (($c.R + $c.G * 3 + $c.B * 7) % 20))) } } }
    return $sb.ToString()
}
function Assert-TwoByTwo($b, $name) {
    for ($y = 0; $y -lt $b.Height - 1; $y += 2) {
        for ($x = 0; $x -lt $b.Width - 1; $x += 2) {
            $p = $b.GetPixel($x, $y); $q = $b.GetPixel($x + 1, $y); $r = $b.GetPixel($x, $y + 1); $s2 = $b.GetPixel($x + 1, $y + 1)
            if ($p.A -lt 8 -and $q.A -lt 8 -and $r.A -lt 8 -and $s2.A -lt 8) { continue }
            if ($q -ne $p -or $r -ne $p -or $s2 -ne $p) {
                throw "$name breaks the 2x2 pixel scale at ($x,$y); vanilla armour is 100% 2x2 blocks and a 1x sprite looks wrong on the player."
            }
        }
    }
}

# --- 1. Every piece registers its own slot; nothing borrows vanilla --------------------

$pieces = @()     # @{ Class; Type; File }
$missingAttribute = @()

Get-ChildItem -Path $armorDir -Filter "*Set.cs" | ForEach-Object {
    $lines = Get-Content $_.FullName
    $lastClass = -1; $lastClassName = ""

    for ($i = 0; $i -lt $lines.Count; $i++) {
        if ($lines[$i] -match 'public class ([A-Za-z0-9_]+)\s*:') { $lastClass = $i; $lastClassName = $Matches[1] }

        $type = $null
        if ($lines[$i] -match 'Item\.headSlot\s*=') { $type = "Head" }
        elseif ($lines[$i] -match 'Item\.bodySlot\s*=') { $type = "Body" }
        elseif ($lines[$i] -match 'Item\.legSlot\s*=') { $type = "Legs" }
        if ($null -eq $type) { continue }

        if ($lines[$i] -match 'ArmorIDs\.(Head|Body|Legs)\.') {
            throw "$lastClassName still borrows a vanilla equip slot ($($lines[$i].Trim())); it would render as vanilla armour instead of its own sheet."
        }

        $hasAttribute = $false
        for ($j = $lastClass - 1; $j -ge 0 -and $j -ge $lastClass - 6; $j--) {
            if ($lines[$j] -match ('AutoloadEquip\s*\(\s*EquipType\.' + $type + '\s*\)')) { $hasAttribute = $true; break }
            if ($lines[$j] -match 'public class ') { break }
        }
        if (-not $hasAttribute) { $missingAttribute += "$lastClassName ($type)" }

        $pieces += @{ Class = $lastClassName; Type = $type; File = $_.Name }
    }
}

if ($missingAttribute.Count -gt 0) {
    $shown = ($missingAttribute | Select-Object -First 5) -join ', '
    throw "$($missingAttribute.Count) piece(s) lack [AutoloadEquip(EquipType.<Type>)], so their slot is -1 and they CANNOT BE EQUIPPED: $shown"
}

$heads = @($pieces | Where-Object { $_.Type -eq "Head" }); $bodies = @($pieces | Where-Object { $_.Type -eq "Body" }); $legsList = @($pieces | Where-Object { $_.Type -eq "Legs" })
if ($heads.Count -lt 25 -or $bodies.Count -lt 25 -or $legsList.Count -lt 25) {
    throw "Expected 25 helms, 25 chests and 25 legs registering slots; found $($heads.Count)/$($bodies.Count)/$($legsList.Count)."
}

# --- 2. The base class does the wiring the sheets need ----------------------------------

$base = Get-Content -Raw (Join-Path $armorDir "EterniaArmor.cs")
foreach ($need in @('HidesArms\[Item\.bodySlot\] = true', 'HidesTopSkin\[Item\.bodySlot\] = true', 'HidesBottomSkin\[Item\.legSlot\] = true',
                    'EquipLoader\.AddEquipTexture\(Mod, BackTexture, EquipType\.Back, this\)', 'IncludedCapeBack\[Item\.bodySlot\] = back', 'IncludedCapeBackFemale\[Item\.bodySlot\] = back')) {
    if ($base -notmatch $need) { throw "EterniaArmor no longer does '$need'; the sheets would draw over skin, or the capes would not attach." }
}

# --- 3. The sheets --------------------------------------------------------------------

$sheetsChecked = 0
foreach ($piece in $pieces) {
    $suffix = switch ($piece.Type) { "Head" { "_Head" } "Body" { "_Body" } "Legs" { "_Legs" } }
    $path = Join-Path $armorDir ($piece.Class + $suffix + ".png")
    if (-not (Test-Path $path)) { throw "$($piece.Class) declares a $($piece.Type) slot but ships no $($piece.Class)$suffix.png -- the mod would fail to load." }

    $b = Read-Bitmap $path
    try {
        if ($piece.Type -eq "Body") {
            if ($b.Width -ne 360 -or $b.Height -ne 224) { throw "$($piece.Class)_Body.png is $($b.Width)x$($b.Height); the composite body sheet is 360x224." }
            foreach ($cell in @(@(0,0), @(1,0), @(0,2), @(1,2))) {
                if ((Count-Region $b ($cell[0] * 40) ($cell[1] * 56) 40 56) -lt 100) { throw "$($piece.Class)_Body.png torso cell ($($cell[0]),$($cell[1])) is empty; the chest would vanish in that pose." }
            }
            $armCells = 0
            for ($col = 2; $col -le 8; $col++) { for ($row = 0; $row -lt 4; $row++) { if ((Count-Region $b ($col * 40) ($row * 56) 40 56) -gt 0) { $armCells++ } } }
            if ($armCells -lt 24) { throw "$($piece.Class)_Body.png draws only $armCells arm cells; with HidesArms the missing poses would have no arm." }
        }
        else {
            if ($b.Width -ne 40 -or $b.Height -ne 1120) { throw "$($piece.Class)$suffix.png is $($b.Width)x$($b.Height); Terraria needs 40x1120 (20 frames of 40x56)." }
            $sigs = @{}
            $minPx = if ($piece.Type -eq "Head") { 60 } else { 50 }
            for ($f = 0; $f -lt 20; $f++) {
                $n = Count-Region $b 0 ($f * 56) 40 56
                if ($n -lt $minPx) { throw "$($piece.Class)$suffix.png frame $f is empty or nearly so ($n px); the game would draw a gap in that pose." }
                $sigs[(Region-Signature $b 0 ($f * 56) 40 56)] = 1
            }
            # heads only bob (two poses, like the player's own head); legs walk.
            $needPoses = if ($piece.Type -eq "Head") { 2 } else { 3 }
            if ($sigs.Count -lt $needPoses) { throw "$($piece.Class)$suffix.png has only $($sigs.Count) distinct frames out of 20; it does not follow the walk." }
        }
        Assert-TwoByTwo $b ($piece.Class + $suffix + ".png")
        $sheetsChecked++
    }
    finally { $b.Dispose() }
}

# Capes: every _Back.png belongs to a chest, is the strip the game slices, and sways.
$capes = 0
Get-ChildItem -Path $armorDir -Filter "*_Back.png" | ForEach-Object {
    $owner = $_.BaseName -replace '_Back$', ''
    if (-not ($bodies | Where-Object { $_.Class -eq $owner })) { throw "$($_.Name) has no chest class named $owner to attach to." }
    $b = Read-Bitmap $_.FullName
    try {
        if ($b.Width -ne 40 -or $b.Height -ne 1120) { throw "$($_.Name) is $($b.Width)x$($b.Height); a Back equip is 40x1120." }
        $sigs = @{}
        for ($f = 0; $f -lt 20; $f++) { if ((Count-Region $b 0 ($f * 56) 40 56) -lt 40) { throw "$($_.Name) frame $f is empty." }; $sigs[(Region-Signature $b 0 ($f * 56) 40 56)] = 1 }
        if ($sigs.Count -lt 3) { throw "$($_.Name) does not sway; a cape that never moves reads as a board." }
        Assert-TwoByTwo $b $_.Name
    } finally { $b.Dispose() }
    $capes++
}
if ($capes -lt 4) { throw "Expected at least 4 cape sheets (_Back.png); found $capes." }

# --- 4. The generator that made them is in the repo ---------------------------------------

foreach ($tool in @("tools\gen_armor.ps1", "tools\vanilla-masks.ps1", "tools\xnbdump\Program.cs", "tools\gen_armor_sets.js", "tools\armor-kit.js", "tools\codixel\pixel.js", "tools\codixel\LICENSE")) {
    if (-not (Test-Path (Join-Path $repoRoot $tool))) { throw "$tool is missing; the armour sheets could not be regenerated." }
}

# Since 2026-12-16 a set is drawn by ONE of two scripts (D-067): gen_armor.ps1 (the families) or
# tools/gen_armor_sets.js with its own drawing in tools/armor-sets/<set>.js (codixel). A set in
# both would be overwritten by whichever ran last, so its pieces must be in exactly one of them.
$genArmor = Get-Content -Raw (Join-Path $repoRoot "tools\gen_armor.ps1")
$codixelSets = Get-ChildItem -Path (Join-Path $repoRoot "tools\armor-sets") -Filter "*.js"
if ($codixelSets.Count -lt 1) { throw "tools\armor-sets holds no set; Soulstone moved there on 2026-12-16." }
foreach ($setFile in $codixelSets) {
    $src = Get-Content -Raw $setFile.FullName
    foreach ($key in @("helmItem", "bodyItem", "legsItem")) {
        $m = [regex]::Match($src, "$key\s*:\s*""(\w+)""")
        if (-not $m.Success) { throw "$($setFile.Name) does not name its $key." }
        $item = $m.Groups[1].Value
        if ($genArmor -match "(hc|cc|lc)='$item'") { throw "$item is drawn by both tools\gen_armor.ps1 and tools\armor-sets\$($setFile.Name); take its row out of gen_armor.ps1." }
        if (-not (Test-Path (Join-Path $armorDir "$item.png"))) { throw "$item has no icon; run node tools\gen_armor_sets.js." }
    }
}

Write-Host "Armor equip texture source smoke test passed ($sheetsChecked sheets + $capes capes, all at 2x2, no vanilla slots)."
