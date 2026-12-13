$ErrorActionPreference = "Stop"

# EVERY BOW FIRES ITS OWN ARROW (D-065, 2026-12-13; the owner: "quiero q cada proyectil se sienta
# unico como en calamity", and for the ammo: "deja algunas q se conviertan y otras q conserven su
# efecto"). The 16 Archer bows, the Archer's Longbow and the Ranger's three bows fired vanilla's
# arrows. Now each has an arrow of its own in Content/Projectiles/Ranger/Bows (a BowArrow: a
# GunRound with a Wooden Arrow's numbers and vanilla's arrow flight, the fall included), its sprite
# from tools/gen_bow_arrows.ps1. The rule for the ammo, as the guns' (GunRoundsSourceSmokeTest):
#   - a bow whose signature IS its arrow (fire, frost, a stinger, ichor, blood, the dragon, the
#     eclipse, the sun, the stars) CONVERTS: any arrow becomes its own, the ammo adds its damage,
#     knockback and speed -- the DPS tests count the ammo's damage the same, so the windows hold;
#   - a bow whose signature is how it shoots KEEPS the arrow's effect, the arrow wearing its look.
# Either way it is still an arrow (Projectile.arrow), so the Archer's mechanics -- which read arrows
# by that flag -- read it as before, and a Perfect Shot's arrow is drawn bigger. The Virtuoso's
# Resonant Crossbow waits with its closed subclass (D-061).

$repoRoot = Split-Path -Parent $PSScriptRoot
function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    Get-Content -Raw $path
}
function Find-Item($name) {
    $f = Get-ChildItem (Join-Path $repoRoot "Content\Items") -Recurse -Filter "$name.cs" | Select-Object -First 1
    if (-not $f) { throw "Missing bow $name.cs" }
    Get-Content -Raw $f.FullName
}

$convert = [ordered]@{
    'MoltenLongbow' = 'MoltenArrow'; 'Frostpiercer' = 'RimeArrow'; 'JungleStinger' = 'StingerArrow'; 'CorruptHunter' = 'BlightArrow'; 'CrimsonHunter' = 'BloodArrow'
    'DragonboneBow' = 'DragonboneArrow'; 'EclipseRecurve' = 'EclipseArrow'; 'TempleJudgement' = 'JudgementArrow'; 'CelestialHorizon' = 'HorizonArrow'; 'EternalHorizon' = 'EternityArrow'
}
$keep = [ordered]@{
    'HuntersBranch' = 'BranchArrow'; 'WoodlandLongbow' = 'WoodlandArrow'; 'FalconBow' = 'FalconArrow'; 'MythrilPrecisionBow' = 'MythrilArrow'; 'WindWhisper' = 'WhisperArrow'; 'ChlorophyteSniperBow' = 'SniperArrow'
}
$others = [ordered]@{ 'Longbow' = 'LongbowArrow'; 'NullsteelRepeater' = 'NullsteelBolt'; 'ReveniteLongbow' = 'ReveniteArrow'; 'TrainingBow' = 'TrainingArrow' }
$closed = @('ResonantCrossbow')

# --- 1. Every bow, its own arrow, and no two share one --------------------------------------------
$all = @{}
foreach ($m in @($convert, $keep, $others)) { foreach ($k in $m.Keys) { $all[$k] = $m[$k] } }
if (@($all.Values | Select-Object -Unique).Count -ne $all.Count) { throw "Two bows share an arrow; each fires its own (D-065)." }

Get-ChildItem (Join-Path $repoRoot "Content\Items") -Recurse -Filter *.cs | ForEach-Object {
    $src = Get-Content -Raw $_.FullName
    if ($src -match 'useAmmo\s*=\s*AmmoID\.Arrow' -and $src -notmatch 'abstract class' -and -not $all.ContainsKey($_.BaseName) -and $closed -notcontains $_.BaseName) {
        throw "$($_.BaseName) fires arrows but has no arrow of its own in this test (D-065)."
    }
}
foreach ($g in $convert.Keys + $keep.Keys) {
    $src = Find-Item $g
    if ($src -notmatch "class $g\s*:\s*ArcherBow") { throw "$g should be an ArcherBow." }
    if ($src -notmatch "public override int Round => ModContent\.ProjectileType<$($all[$g])>\(\);") { throw "$g must fire its own arrow, $($all[$g])." }
    $converts = $src -match 'public override bool ConvertsAmmo => true;'
    if ($convert.Contains($g) -and -not $converts) { throw "$g's signature is its arrow: it converts its ammo." }
    if ($keep.Contains($g) -and $converts) { throw "$g's signature is how it shoots: it keeps the arrow's effect." }
}
foreach ($g in $others.Keys) {
    $src = Find-Item $g
    if ($src -notmatch "class $g : \w+, IOwnRound" -or $src -notmatch "public int Round => ModContent\.ProjectileType<$($others[$g])>\(\);" -or $src -notmatch 'public bool ConvertsAmmo => false;') {
        throw "$g keeps its arrow's effect, wearing its $($others[$g])."
    }
}

# --- 2. The bow base: converts or dresses, and marks the Perfect Shot ------------------------------
$base = Read-File (Join-Path $repoRoot "Content\Items\Weapons\Ranger\ArcherBow.cs")
foreach ($pin in @('public abstract class ArcherBow : ModItem, IOwnRound', 'public abstract int Round \{ get; \}', 'public virtual bool ConvertsAmmo => false;',
                   'if \(ConvertsAmmo\)\s*\{\s*type = Round;', 'if \(perfect\)\s*\{\s*GunRoundLook\.MarkHeavy\(Main\.projectile\[p\]\);')) {
    if ($base -notmatch $pin) { throw "ArcherBow must carry '$pin'." }
}

# --- 3. Each arrow: an arrow with a Wooden Arrow's flight, only its look its own -------------------
$arrowDir = Join-Path $repoRoot "Content\Projectiles\Ranger\Bows"
$bowArrow = Read-File (Join-Path $arrowDir "BowArrow.cs")
foreach ($pin in @('public abstract class BowArrow : GunRound', 'Projectile\.width = 10;', 'Projectile\.height = 10;', 'Projectile\.aiStyle = ProjAIStyleID\.Arrow;',
                   'AIType = ProjectileID\.WoodenArrowFriendly;', 'Projectile\.arrow = true;', 'protected override bool Flash => false;', 'KillSound => SoundID\.Dig;')) {
    if ($bowArrow -notmatch $pin) { throw "BowArrow must carry '$pin' (a Wooden Arrow's numbers and flight)." }
}
$gunRound = Read-File (Join-Path $repoRoot "Content\Projectiles\Ranger\Guns\GunRound.cs")
if ($gunRound -match 'localAI\[0\]') { throw "GunRound keeps its age in a field: an arrow's vanilla AI may use localAI." }

$gen = Read-File (Join-Path $repoRoot "tools\gen_bow_arrows.ps1")
$hjson = Read-File (Join-Path $repoRoot "en-US.hjson")
Add-Type -AssemblyName System.Drawing
foreach ($g in $all.Keys) {
    $r = $all[$g]
    $src = Read-File (Join-Path $arrowDir "$r.cs")
    if ($src -notmatch "public class $r : BowArrow\b") { throw "$r must be a BowArrow." }
    if ($src -notmatch 'protected override Color Hue') { throw "$r must have its own colour." }
    if ($src -notmatch "// The [^\n]*'s own arrow \(D-065\)") { throw "$r's comment must say whose arrow it is." }
    foreach ($forbidden in @('override void SetDefaults', 'override void AI\(', 'override void ModifyHitNPC', 'override void OnHitNPC', '\.damage\s*=', '\.penetrate\s*=', '\.velocity\s*=', 'aiStyle')) {
        if ($src -match $forbidden) { throw "$r changes an arrow's mechanics ('$forbidden'); an arrow of its own is only a look (D-065)." }
    }
    if ($gen -notmatch "n='$r'") { throw "tools\gen_bow_arrows.ps1 must draw $r." }
    $png = Join-Path $arrowDir "$r.png"
    if (-not (Test-Path $png)) { throw "$r has no sprite; run tools\gen_bow_arrows.ps1." }
    $bmp = [System.Drawing.Bitmap]::FromFile($png)
    try {
        if ($bmp.Height % 4 -ne 0) { throw "$r.png must split into 4 frames." }
        $fh = $bmp.Height / 4
        if ($bmp.Width -gt 16 -or $fh -gt 40 -or $fh -lt 16) { throw "$r.png frames are $($bmp.Width)x$fh; an arrow is about a vanilla arrow's size." }
        for ($y = 0; $y -lt $bmp.Height; $y += 2) { for ($x = 0; $x -lt $bmp.Width; $x += 2) {
            $a = $bmp.GetPixel($x, $y).ToArgb()
            if ($a -ne $bmp.GetPixel($x + 1, $y).ToArgb() -or $a -ne $bmp.GetPixel($x, $y + 1).ToArgb() -or $a -ne $bmp.GetPixel($x + 1, $y + 1).ToArgb()) { throw "$r.png is not 2x2-pure at ($x,$y)." }
        } }
    } finally { $bmp.Dispose() }
    if ($hjson -notmatch "$r\.DisplayName" -and $hjson -notmatch "(?s)\t\t\t$r\s*:\s*\{\s*DisplayName") { throw "en-US.hjson has no name for $r." }
}
$classes = @(Get-ChildItem $arrowDir -Filter *.cs | ForEach-Object BaseName | Where-Object { $_ -ne 'BowArrow' })
foreach ($c in $classes) { if ($all.Values -notcontains $c) { throw "$c.cs is in Bows\ but no bow fires it in this test; add it." } }

Write-Host "Bow arrows source smoke test passed ($($all.Count) bows: $($convert.Count) convert, $($keep.Count + $others.Count) keep the arrow)."
