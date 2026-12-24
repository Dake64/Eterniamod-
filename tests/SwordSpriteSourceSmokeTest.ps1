$ErrorActionPreference = "Stop"

# The Swordsman blades used to share one placeholder texture ("MOD") and throw one near-blank
# slash sprite. Every blade now ships its OWN sprite, and the slash projectile draws a shape
# chosen by the weapon's style. This test pins that the art exists and stays wired, so nobody
# silently falls back to the placeholder again.

$repoRoot = Split-Path -Parent $PSScriptRoot
$warrior = Join-Path $repoRoot "Content\Items\Weapons\Warrior"
$promo   = Join-Path $repoRoot "Content\Items\Weapons\Promotion"
$proj    = Join-Path $repoRoot "Content\Projectiles\Warrior"

$warriorBlades = @('TrainingBlade','SerratedIronBlade','SilverlightRapier','HuntersWarblade',
'CorruptorsRipper','DreadReaver','Thornrender','BonewardenSabre','ReveniteCleaver','MoltenGutripper',
'QuicksilverFang','SanguineCleaver','HallowedBloodletter','NullsteelReaver','ChlorophyteHemoblade',
'TitansGutcleaver','CrimsonRequiem','Exsanguinator')

# --- Every Warrior blade has its own PNG and no placeholder Texture override -----
foreach ($n in $warriorBlades) {
    $png = Join-Path $warrior ($n + ".png")
    if (-not (Test-Path $png)) {
        throw "$n is missing its own sprite ($n.png)."
    }
    $src = Get-Content -Raw (Join-Path $warrior ($n + ".cs"))
    if ($src -match 'override string Texture') {
        throw "$n still overrides Texture (should default to its own $n.png)."
    }
    if ($src -match 'TrainingGauntlet' -or $src -match 'Souls/WarriorSoul') {
        throw "$n still points at a placeholder texture."
    }
}

# --- The signature Bloodletter Blade points its TexturePath at its own sprite -----
if (-not (Test-Path (Join-Path $promo "BloodletterBlade.png"))) {
    throw "BloodletterBlade is missing its own sprite."
}
$blSrc = Get-Content -Raw (Join-Path $promo "BloodletterBlade.cs")
if ($blSrc -notmatch 'Promotion/BloodletterBlade') {
    throw "BloodletterBlade should point TexturePath at its own sprite."
}
if ($blSrc -match 'TrainingGauntlet') {
    throw "BloodletterBlade still points at the placeholder."
}

# --- The slash projectile draws a shape chosen by style ------------------------
#
# This used to pin FOUR shared shapes (base/_Heavy/_Pierce/_Return). That was the design the
# owner called out: nineteen styles, four crescents, "the same sprite". The slash art is now
# one sprite per SlashStyle, and SwordSlashSpriteSourceSmokeTest owns every assertion about it
# (one file per enum value, untinted draw, distinctness, hue = the weapon's SlashColor). Here
# we only keep the wiring: the projectile draws itself and picks by style.
$slashSrc = Get-Content -Raw (Join-Path $proj "CrimsonSlash.cs")
if ($slashSrc -notmatch 'PreDraw') {
    throw "CrimsonSlash should draw itself (PreDraw) to pick a per-style shape."
}
if ($slashSrc -notmatch 'styleTextures\[\(int\)style\]') {
    throw "CrimsonSlash draw does not select its texture by style."
}
if (-not (Test-Path (Join-Path $proj "Slashes"))) {
    throw "Content\Projectiles\Warrior\Slashes is missing -- the per-style slash sprites live there."
}

# --- The blades are Terraria-sized, not hairs ---------------------------------------
#
# The owner's screenshot (2026-09-11): beside a vanilla broadsword the katana was a hair. The
# old sprites had big canvases and a 1x blade three texture pixels wide. Measured off twenty
# vanilla swords decoded from Item_*.xnb: 32-80px per side, blades 6-10 texture px thick,
# 100% 2x2 blocks. So each sword here is 56-80px square -- a katana is LONG; the
# first pass at 44-64 read as daggers in the hand --, 2x2-pure, and a horizontal scanline
# through its middle band crosses at least 8px of blade (the old ones crossed 2-4).
#
# D-060 (2026-12-11): each sword is now a vertical strip of square frames (its animation,
# Content/Systems/WeaponAnimationSystem.cs). The size and the scanline are measured on frame 0;
# the 2x2 rule on the whole strip.
#
# D-069 (2026-12-16): a sword redrawn with codixel ships a _Glow sheet beside it -- its light alone,
# drawn over the blade -- which is an overlay, not a sword: it is not measured here; nor is its _Hilt (D-078), a part of it.
Add-Type -AssemblyName System.Drawing
$swordFiles = @(Get-ChildItem $warrior -Filter *.png | Where-Object { $_.Name -notmatch '_(Glow|Hilt)\.png$' }) + @(Get-ChildItem (Join-Path $repoRoot "Content\Items\Weapons\Boss") -Filter "Soulforged*.png" | Where-Object { $_.Name -notmatch '_Glow\.png$' }) + @(Get-ChildItem $promo -Filter "BloodletterBlade.png")
if ($swordFiles.Count -lt 21) { throw "Expected 21 sword sprites; found $($swordFiles.Count)." }
foreach ($f in $swordFiles) {
    $img = [System.Drawing.Image]::FromFile($f.FullName); $bmp = New-Object System.Drawing.Bitmap $img; $img.Dispose()
    try {
        $fh = $bmp.Width
        if ($bmp.Height % $fh -ne 0) { throw "$($f.BaseName) is $($bmp.Width)x$($bmp.Height): not a strip of square frames." }
        if ($bmp.Width -lt 50 -or $bmp.Width -gt 84) { throw "$($f.BaseName)'s frame is $($bmp.Width)x$fh; vanilla katanas run 50-80px (Katana 50, Muramasa 64, Breaker Blade 80) and ours 56-80." }
        $runs = @()
        for ($y = [int]($fh * 0.3); $y -lt [int]($fh * 0.7); $y++) {
            $run = 0; $best = 0
            for ($x = 0; $x -lt $bmp.Width; $x++) { if ($bmp.GetPixel($x, $y).A -gt 8) { $run++; if ($run -gt $best) { $best = $run } } else { $run = 0 } }
            if ($best -gt 0) { $runs += $best }
        }
        $median = ($runs | Sort-Object)[[int]($runs.Count / 2)]
        if ($median -lt 8) { throw "$($f.BaseName)'s blade is $median px across a scanline; that is a hair next to a vanilla broadsword (8+ px)." }
        for ($y = 0; $y -lt $bmp.Height - 1; $y += 2) { for ($x = 0; $x -lt $bmp.Width - 1; $x += 2) {
            $p0 = $bmp.GetPixel($x, $y); $q = $bmp.GetPixel($x + 1, $y); $r = $bmp.GetPixel($x, $y + 1); $s2 = $bmp.GetPixel($x + 1, $y + 1)
            if ($p0.A -lt 8 -and $q.A -lt 8 -and $r.A -lt 8 -and $s2.A -lt 8) { continue }
            if ($q -ne $p0 -or $r -ne $p0 -or $s2 -ne $p0) { throw "$($f.BaseName) breaks the 2x2 pixel scale at ($x,$y)." }
        } }
    } finally { $bmp.Dispose() }
}
if (-not (Test-Path (Join-Path $repoRoot "tools\gen_swords.ps1"))) { throw "tools\gen_swords.ps1 is missing; the swords could not be regenerated." }

Write-Host "Sword sprite source smoke test passed ($($swordFiles.Count) swords, Terraria-sized, 2x2)."
