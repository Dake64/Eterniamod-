$ErrorActionPreference = "Stop"

# THE FULL-SET LOOK AND THE GLOW OF EVERY ARMOUR SET (owner, 2026-12-16: "las armaduras tiene
# efectos visuales cuando tiene el set completo?" -- they had none -- then "si ... haz los efectos").
#
# What this pins:
#   1. Every set drawn in tools/armor-sets has ONE row in Content/Systems/ArmorSetLooks.cs, naming
#      the same three pieces (a typo there would silently drop the set's look).
#   2. The aura ring belongs to the top of each ladder (a set whose drawing says "definitive",
#      "last" or "top"), and only to those.
#   3. The looks never switch on vanilla's afterimages or outlines (armorEffectDraw*): the subclass
#      powers already use those as their own sign (the Fighter's Gates, the Cursed Burst, the
#      Overload, the Bastion), and a set that always wore them would hide that sign.
#   4. The glow: a set whose drawing names glow keys ships at least one _Glow sheet; every _Glow
#      sheet belongs to such a set; EterniaArmor draws it over the piece and skips afterimages.
#   5. The particles are a client's own: the look does nothing on a server.

$repoRoot = Split-Path -Parent $PSScriptRoot
$setsDir = Join-Path $repoRoot "tools\armor-sets"
$armorDir = Join-Path $repoRoot "Content\Items\Armor"
$looksFile = Join-Path $repoRoot "Content\Systems\ArmorSetLooks.cs"
$fxFile = Join-Path $repoRoot "Content\Systems\ArmorSetFx.cs"
$globalFile = Join-Path $repoRoot "Content\Globals\ArmorSetLooksGlobalItem.cs"
$baseFile = Join-Path $armorDir "EterniaArmor.cs"

$looks = Get-Content -Raw $looksFile
$fx = Get-Content -Raw $fxFile
$global = Get-Content -Raw $globalFile
$base = Get-Content -Raw $baseFile

# --- 1. one row per drawn set, same pieces -------------------------------------------------------
$rowPattern = 'new ArmorSetLook\("(\w+)", "(\w+)", "(\w+)", "(\w+)", Fx\.(\w+), Spot\.(\w+), (\d+), ([\d.]+)f, (true|false),'
$rows = @{}
foreach ($m in [regex]::Matches($looks, $rowPattern)) {
    $name = $m.Groups[1].Value
    if ($rows.ContainsKey($name)) { throw "ArmorSetLooks has two rows for $name." }
    $rows[$name] = @{ Helm = $m.Groups[2].Value; Chest = $m.Groups[3].Value; Greaves = $m.Groups[4].Value; Top = ($m.Groups[9].Value -eq "true") }
}

$sets = @{}
foreach ($file in Get-ChildItem $setsDir -Filter *.js) {
    $text = Get-Content -Raw $file.FullName
    $name = [regex]::Match($text, 'name:\s*"([^"]+)"').Groups[1].Value
    $sets[$name] = @{
        Helm = [regex]::Match($text, 'helmItem:\s*"([^"]+)"').Groups[1].Value
        Chest = [regex]::Match($text, 'bodyItem:\s*"([^"]+)"').Groups[1].Value
        Greaves = [regex]::Match($text, 'legsItem:\s*"([^"]+)"').Groups[1].Value
        Glow = [regex]::Match($text, '\n\s*glow:\s*"([^"]*)"').Groups[1].Value
        Top = ($text -match '^//[^\n]*(definitive rung|last rung|the top of)')
    }
}

if ($rows.Count -ne $sets.Count) { throw "ArmorSetLooks has $($rows.Count) rows for $($sets.Count) drawn sets; every set needs exactly one." }
foreach ($name in $sets.Keys) {
    if (-not $rows.ContainsKey($name)) { throw "$name is drawn in tools\armor-sets but has no row in ArmorSetLooks: wearing it would show nothing." }
    foreach ($part in "Helm", "Chest", "Greaves") {
        if ($rows[$name][$part] -ne $sets[$name][$part]) { throw "ArmorSetLooks names $($rows[$name][$part]) as the $name $part; the drawing says $($sets[$name][$part])." }
    }
}

# --- 2. the aura ring is the top rung's ----------------------------------------------------------
foreach ($name in $sets.Keys) {
    if ($rows[$name].Top -ne $sets[$name].Top) {
        $want = if ($sets[$name].Top) { "is the top of its ladder and should pulse the aura" } else { "is not the top of its ladder and should not pulse the aura" }
        throw "$name $want (ArmorSetLooks, the 'top' argument)."
    }
}

# --- 3. no vanilla afterimages or outlines from a set ---------------------------------------------
foreach ($pair in @(@("ArmorSetLooks.cs", $looks), @("ArmorSetFx.cs", $fx), @("ArmorSetLooksGlobalItem.cs", $global))) {
    if ($pair[1] -match 'armorEffectDraw') { throw "$($pair[0]) switches on a vanilla armorEffectDraw layer; those are the subclass powers' sign -- use the aura ring." }
}

# --- 4. the glow ---------------------------------------------------------------------------------
$glowSheets = Get-ChildItem $armorDir -Filter "*_Glow.png"
$pieceOwner = @{}
foreach ($name in $sets.Keys) { foreach ($part in "Helm", "Chest", "Greaves") { $pieceOwner[$sets[$name][$part]] = $name } }

foreach ($sheet in $glowSheets) {
    $piece = $sheet.Name -replace '_(Head|Body|Legs|Back)_Glow\.png$', ''
    if (-not $pieceOwner.ContainsKey($piece)) { throw "$($sheet.Name) belongs to no drawn set." }
    $owner = $pieceOwner[$piece]
    if (-not $sets[$owner].Glow) { throw "$($sheet.Name) is left over: $owner names no glow keys any more (delete it, with the owner's yes)." }
}
foreach ($name in $sets.Keys) {
    $keys = $sets[$name].Glow
    if (-not $keys) { continue }
    if ($keys -match 'o') { throw "$name lights its outline ('o' in its glow keys): only what the drawing calls light shines." }
    $own = $glowSheets | Where-Object { $pieceOwner[($_.Name -replace '_(Head|Body|Legs|Back)_Glow\.png$', '')] -eq $name }
    if (-not $own) { throw "$name names glow keys '$keys' but ships no _Glow sheet: run node tools\gen_armor_sets.js." }
}

if ($base -notmatch 'override bool ModifyEquipTextureDraw' -or $base -notmatch 'ArmorGlow\.For\(equipTexture\)') {
    throw "EterniaArmor must draw each piece's _Glow sheet over it (ModifyEquipTextureDraw + ArmorGlow.For)."
}
if ($base -notmatch 'drawInfo\.shadow != 0f') { throw "EterniaArmor's glow must skip the afterimages (drawInfo.shadow), as vanilla glow masks do." }

# --- 5. a client's own ---------------------------------------------------------------------------
if ($global -notmatch 'Main\.dedServ') { throw "ArmorSetLooksGlobalItem must do nothing on a server: the look is particles and light." }
if ($global -notmatch 'override string IsVanitySet' -or $global -notmatch 'override void UpdateVanitySet') {
    throw "The look follows what the body SHOWS (IsVanitySet / UpdateVanitySet), vanity slots included, like vanilla."
}

$tops = ($rows.Values | Where-Object { $_.Top }).Count
Write-Host "Armor set looks smoke test passed ($($rows.Count) sets, $tops with the aura ring, $($glowSheets.Count) glow sheets)."
