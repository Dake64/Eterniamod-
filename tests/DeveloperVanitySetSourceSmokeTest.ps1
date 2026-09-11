$ErrorActionPreference = "Stop"

# Dake's Sovereign set: the developer vanity set. This test asks what the game needs to wear
# it, not whether files exist (docs/decision-log.md, 2026-09-10):
#
#   - each piece registers its equip slot (AutoloadEquip) and is vanity, not armour;
#   - the crown hides the face, the mantle hides skin and arms and brings its cape, the
#     greaves hide the skin below -- the flags that make the sheets the only thing drawn;
#   - the ember glow is added as a fullbright DrawData, the set effects hang off the mantle;
#   - it drops the way vanilla dev sets do (any boss bag, 1 in 20, the whole set);
#   - every sheet is the exact size the game slices, every frame/cell the game reads is
#     drawn, the walk cycle actually varies, and the glow is a subset of the helm;
#   - and the art is at TERRARIA'S PIXEL SCALE: 2x2 texture pixels per art pixel, which
#     is what every vanilla sheet measures (see tools/gen_devset.ps1). A 1x sprite on the
#     player is a high-res hat on a low-res body.

Add-Type -AssemblyName System.Drawing

$repoRoot = Split-Path -Parent $PSScriptRoot
$devDir = Join-Path $repoRoot "Content\Items\Armor\Developer"
$src = Get-Content -Raw (Join-Path $devDir "DakesSovereignSet.cs")

function Read-Bitmap($path) {
    $s = [System.Drawing.Image]::FromFile($path)
    try { return New-Object System.Drawing.Bitmap $s } finally { $s.Dispose() }
}

# --- 1. The three pieces, wired --------------------------------------------------------

foreach ($piece in @(
    @{ Class = "DakesSovereignCrown";   Type = "Head" },
    @{ Class = "DakesSovereignMantle";  Type = "Body" },
    @{ Class = "DakesSovereignGreaves"; Type = "Legs" })) {
    $pattern = '\[AutoloadEquip\(EquipType\.' + $piece.Type + '\)\]\s*public class ' + $piece.Class + '\b'
    if ($src -notmatch $pattern) {
        throw "$($piece.Class) lacks [AutoloadEquip(EquipType.$($piece.Type))]; its slot would be -1 and it could not be worn."
    }
}

if (([regex]::Matches($src, 'Item\.vanity = true')).Count -lt 3) {
    throw "All three developer pieces must be vanity (Item.vanity = true)."
}
if ($src -match 'Item\.defense\s*=') {
    throw "The developer set is vanity; it must not carry defense."
}

# The crown is a full helm: nothing of the wearer shows.
if ($src -notmatch 'ArmorIDs\.Head\.Sets\.DrawHead\[Item\.headSlot\] = false') {
    throw "DakesSovereignCrown must set DrawHead = false; the face would show through the visor."
}

# The mantle draws its own arms and brings the cape.
foreach ($flag in @('HidesArms\[body\] = true', 'HidesTopSkin\[body\] = true', 'IncludedCapeBack\[body\] = back', 'IncludedCapeBackFemale\[body\] = back')) {
    if ($src -notmatch $flag) { throw "DakesSovereignMantle is missing ArmorIDs.Body.Sets.$flag." }
}
if ($src -notmatch 'EquipLoader\.AddEquipTexture\(Mod, "ETERNIA/Content/Items/Armor/Developer/DakesSovereignMantle_Back", EquipType\.Back, this\)') {
    throw "The cape (_Back) is not registered as a Back equip texture; IncludedCapeBack would point at nothing."
}
if ($src -notmatch 'ArmorIDs\.Legs\.Sets\.HidesBottomSkin\[Item\.legSlot\] = true') {
    throw "DakesSovereignGreaves must hide the skin below."
}

# Set effects: the glow, the shadow trail, the dark flame.
if ($src -notmatch 'ModifyEquipTextureDraw' -or $src -notmatch 'DrawDataCache\.Add\(ember\)' -or $src -notmatch 'ember\.color = Color\.White') {
    throw "The crown no longer adds the fullbright glow DrawData for the ember eyes."
}
if ($src -notmatch 'IsVanitySet' -or $src -notmatch 'armorEffectDrawShadow = true' -or $src -notmatch 'UpdateVanitySet') {
    throw "The set effects (IsVanitySet / ArmorSetShadows / UpdateVanitySet) are missing from the mantle."
}
if ($src -notmatch 'DustID\.Shadowflame') {
    throw "UpdateVanitySet should breathe dark flame (DustID.Shadowflame)."
}

# --- 2. It drops like a developer set --------------------------------------------------

$drop = Get-Content -Raw (Join-Path $repoRoot "Content\Globals\DeveloperSetDropGlobalItem.cs")
if ($drop -notmatch 'ModifyItemLoot' -or $drop -notmatch 'ItemID\.Sets\.BossBag\[item\.type\]') {
    throw "DeveloperSetDropGlobalItem must add the set to boss Treasure Bags via ModifyItemLoot."
}
if ($drop -notmatch 'SetChanceDenominator = 20') {
    throw "The developer set should follow vanilla's 1-in-20 bag chance."
}
if ($drop -notmatch 'OnSuccess\(ItemDropRule\.Common\(ModContent\.ItemType<DakesSovereignMantle>\(\)\)\)' -or
    $drop -notmatch 'OnSuccess\(ItemDropRule\.Common\(ModContent\.ItemType<DakesSovereignGreaves>\(\)\)\)') {
    throw "The mantle and greaves must ride on the crown's roll (OnSuccess) so the set never drops in pieces."
}
if ($src -match 'AddRecipes') {
    throw "Developer sets are not craftable."
}

# --- 3. The sheets: sizes the game slices, frames the game reads ----------------------

function Assert-Sheet($name, $w, $h) {
    $p = Join-Path $devDir $name
    if (-not (Test-Path $p)) { throw "Missing $name." }
    $b = Read-Bitmap $p
    if ($b.Width -ne $w -or $b.Height -ne $h) { $b.Dispose(); throw "$name is $($b.Width)x$($b.Height); the game needs ${w}x${h}." }
    return $b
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

# Terraria's pixel scale: every filled 2x2 block must be one colour.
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

$head = Assert-Sheet "DakesSovereignCrown_Head.png" 40 1120
$glow = Assert-Sheet "DakesSovereignCrown_Head_Glow.png" 40 1120
$body = Assert-Sheet "DakesSovereignMantle_Body.png" 360 224
$back = Assert-Sheet "DakesSovereignMantle_Back.png" 40 1120
$legs = Assert-Sheet "DakesSovereignGreaves_Legs.png" 40 1120

try {
    foreach ($pair in @(@{B=$head;N="_Head"}, @{B=$glow;N="_Head_Glow"}, @{B=$body;N="_Body"}, @{B=$back;N="_Back"}, @{B=$legs;N="_Legs"})) {
        Assert-TwoByTwo $pair.B $pair.N
    }

    # 20 frames each for head, cape, legs; none empty; the walk actually moves.
    # The head only bobs (two poses, like the player's own head sheet); the cape sways and
    # the legs walk, so they need more.
    foreach ($strip in @(@{B=$head;N="_Head";Min=120;Poses=2}, @{B=$back;N="_Back";Min=60;Poses=3}, @{B=$legs;N="_Legs";Min=60;Poses=3})) {
        $sigs = @{}
        for ($f = 0; $f -lt 20; $f++) {
            $n = Count-Region $strip.B 0 ($f * 56) 40 56
            if ($n -lt $strip.Min) { throw "$($strip.N) frame $f is empty or nearly so ($n px); the game would draw a gap in that pose." }
            $sigs[(Region-Signature $strip.B 0 ($f * 56) 40 56)] = 1
        }
        if ($sigs.Count -lt $strip.Poses) { throw "$($strip.N) has only $($sigs.Count) distinct frames out of 20; it does not follow the walk." }
    }

    # The glow is nothing but a few ember pixels, and every one of them is on the helm.
    $glowPx = Count-Region $glow 0 0 40 1120
    if ($glowPx -lt 20) { throw "_Head_Glow is empty; the eyes would not burn." }
    if ($glowPx -gt 400) { throw "_Head_Glow has $glowPx pixels; it should be the ember pixels alone, not a second helm." }
    for ($y = 0; $y -lt 1120; $y++) { for ($x = 0; $x -lt 40; $x++) {
        if ($glow.GetPixel($x, $y).A -gt 8 -and $head.GetPixel($x, $y).A -lt 8) { throw "_Head_Glow lights pixel ($x,$y) that the helm does not draw." }
    } }

    # The composite body: torso cells, the front shoulder, and the arms.
    foreach ($cell in @(@(0,0), @(1,0), @(0,2), @(1,2))) {
        if ((Count-Region $body ($cell[0] * 40) ($cell[1] * 56) 40 56) -lt 100) { throw "_Body torso cell ($($cell[0]),$($cell[1])) is empty; the chest would vanish in that pose." }
    }
    foreach ($cell in @(@(0,1), @(0,3))) {
        if ((Count-Region $body ($cell[0] * 40) ($cell[1] * 56) 40 56) -lt 40) { throw "_Body shoulder cell ($($cell[0]),$($cell[1])) is empty; the pauldron is gone." }
    }
    $armCells = 0
    for ($col = 2; $col -le 8; $col++) { for ($row = 0; $row -lt 4; $row++) { if ((Count-Region $body ($col * 40) ($row * 56) 40 56) -gt 0) { $armCells++ } } }
    if ($armCells -lt 24) { throw "_Body draws only $armCells of the arm cells; with HidesArms the missing poses would have no arm at all." }
}
finally {
    $head.Dispose(); $glow.Dispose(); $body.Dispose(); $back.Dispose(); $legs.Dispose()
}

# Icons: present, drawn, not placeholders.
foreach ($icon in @("DakesSovereignCrown.png", "DakesSovereignMantle.png", "DakesSovereignGreaves.png")) {
    $p = Join-Path $devDir $icon
    if (-not (Test-Path $p)) { throw "Missing icon $icon." }
    $b = Read-Bitmap $p
    try {
        $n = Count-Region $b 0 0 $b.Width $b.Height
        if ($n -lt 40) { throw "$icon is nearly empty." }
        if ($n -ge $b.Width * $b.Height) { throw "$icon is a solid rectangle -- a placeholder." }
        Assert-TwoByTwo $b $icon
    } finally { $b.Dispose() }
}

# --- 4. Names, and the tools that make the art reproducible ----------------------------

$hjson = Get-Content -Raw (Join-Path $repoRoot "en-US.hjson")
foreach ($name in @("DakesSovereignCrown", "DakesSovereignMantle", "DakesSovereignGreaves")) {
    if ($hjson -notmatch "$name\s*:\s*\{") { throw "en-US.hjson has no entry for $name; it would show as its class name in game." }
}

if (-not (Test-Path (Join-Path $repoRoot "tools\gen_devset.ps1"))) { throw "tools\gen_devset.ps1 is missing; the set could not be regenerated." }
if (-not (Test-Path (Join-Path $repoRoot "tools\xnbdump\Program.cs"))) { throw "tools\xnbdump is missing; the generator cannot read the game's pose masks." }
$csproj = Get-Content -Raw (Join-Path $repoRoot "ETERNIA.csproj")
if ($csproj -notmatch 'Compile Remove="tools/\*\*"') { throw "ETERNIA.csproj must exclude tools/** or the decoder's Program.cs gets compiled into the mod." }

Write-Host "Developer vanity set smoke test passed (3 pieces, 5 sheets at 2x2, glow subset, bag drop 1/20)."
