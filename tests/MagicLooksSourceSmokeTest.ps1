$ErrorActionPreference = "Stop"

# EVERY MAGIC WEAPON'S SHOT LOOKS ITS OWN (D-065, 2026-12-13; the owner: "quiero q cada proyectil se
# sienta unico como en calamity, que se sienta fantaseoso y asi, y que las armas no ocupen el mismo
# proyectil"). The family of magic:
#   - the Nullsteel Scepter fired the Revenite Scepter's yellow bolt: since 2026-12-24 (D-077) neither
#     fires a bolt at all -- one hammers nails that lightning runs between (ReveniteNail, NailArc), the
#     other swings a ball of soul metal (NullSphere). Its void surge (NullsteelSurge, a
#     LightningBoltProjectile that only changes the look) waits for whoever wants one;
#   - the three arsenals (Infinity, Curse, Elemental) keep one projectile each, because a
#     signature, what it leaves behind and its economy live together -- but every weapon already
#     tags its bolt with a signature of its own and a sprite of its own, and now each signature
#     also has its own flight motes, ribbon and death (ManaBoltLook, CurseBoltLook,
#     ElementalBoltLook) instead of the same fading copies and vanilla dust;
#   - the starter bolts and the Doom Orb get a ribbon and a death of their own too.
# Only the look changes: the look sheets touch no number, no hit and no mana.

$repoRoot = Split-Path -Parent $PSScriptRoot
function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    Get-Content -Raw $path
}
$proj = Join-Path $repoRoot "Content\Projectiles"

# --- 1. The two scepters share nothing ----------------------------------------------------------
$revenite = Read-File (Join-Path $repoRoot "Content\Items\Weapons\Magic\ReveniteScepter.cs")
$nullsteel = Read-File (Join-Path $repoRoot "Content\Items\Weapons\Magic\NullsteelScepter.cs")
if ($revenite -notmatch 'Item\.shoot = ModContent\.ProjectileType<ReveniteNail>\(\);') { throw "The Revenite Scepter hammers its nails (D-077)." }
if ($nullsteel -notmatch 'Item\.shoot = ModContent\.ProjectileType<NullSphere>\(\);') { throw "The Nullsteel Scepter swings its own ball of soul metal (D-077)." }
$surge = Read-File (Join-Path $proj "NullsteelSurge.cs")
if ($surge -notmatch 'public class NullsteelSurge : LightningBoltProjectile') { throw "NullsteelSurge inherits the lightning bolt's flight and strike." }
foreach ($forbidden in @('override void SetDefaults', 'override void AI\(', 'override void OnHitNPC', 'ModifyHitNPC', '\.damage\s*=', '\.penetrate\s*=')) {
    if ($surge -match $forbidden) { throw "NullsteelSurge changes the bolt's mechanics ('$forbidden'); it is only a look (D-065)." }
}
$bolt = Read-File (Join-Path $proj "LightningBoltProjectile.cs")
foreach ($pin in @('protected virtual Color Bolt', 'protected virtual void Trail\(\)', 'ShotFx\.Ribbon\(Projectile, Bolt')) {
    if ($bolt -notmatch $pin) { throw "LightningBoltProjectile must carry '$pin' so a surge of its own can look its own." }
}
if ((Read-File (Join-Path $repoRoot "tools\gen_bolts.ps1")) -notmatch "n='NullsteelSurge'") { throw "tools\gen_bolts.ps1 must draw NullsteelSurge." }
if ((Read-File (Join-Path $repoRoot "en-US.hjson")) -notmatch 'NullsteelSurge\.DisplayName') { throw "en-US.hjson has no name for NullsteelSurge." }
Add-Type -AssemblyName System.Drawing
$bmp = [System.Drawing.Bitmap]::FromFile((Join-Path $proj "NullsteelSurge.png"))
try {
    if ($bmp.Height % 4 -ne 0) { throw "NullsteelSurge.png must split into its 4 frames." }
    for ($y = 0; $y -lt $bmp.Height; $y += 2) { for ($x = 0; $x -lt $bmp.Width; $x += 2) {
        $a = $bmp.GetPixel($x, $y).ToArgb()
        if ($a -ne $bmp.GetPixel($x + 1, $y).ToArgb() -or $a -ne $bmp.GetPixel($x, $y + 1).ToArgb() -or $a -ne $bmp.GetPixel($x + 1, $y + 1).ToArgb()) { throw "NullsteelSurge.png is not 2x2-pure at ($x,$y)." }
    } }
} finally { $bmp.Dispose() }

# --- 2. No two arsenal weapons share a signature (their sprite and now their look) -------------------
$sigs = @{}
Get-ChildItem (Join-Path $repoRoot "Content\Items") -Recurse -Filter *.cs | ForEach-Object {
    $m = [regex]::Match((Get-Content -Raw $_.FullName), 'override int Signature\s*=>\s*(ManaBolt|CurseSignatures|ElementalSignature)\.(\w+);')
    if ($m.Success) {
        $key = $m.Groups[1].Value + '.' + $m.Groups[2].Value
        if ($sigs.ContainsKey($key)) { throw "$($_.BaseName) and $($sigs[$key]) share $key; each weapon has its own (D-065)." }
        $sigs[$key] = $_.BaseName
    }
}
if ($sigs.Count -lt 30) { throw "Only $($sigs.Count) arsenal weapons tag a signature; expected the three arsenals (30+)." }

# --- 3. Each look sheet gives every signature its ribbon and its death ------------------------------
# The signature numbers: the run of constants before the first that is not one (the cut).
function Constants($src, $cut) {
    $i = $src.IndexOf($cut)
    if ($i -lt 0) { throw "Missing '$cut'." }
    [regex]::Matches($src.Substring(0, $i), 'public const int (\w+) = \d+;') | ForEach-Object { $_.Groups[1].Value }
}
function Section($src, $name) {
    $m = [regex]::Match($src, "public static void $name\([\s\S]*?(?=\n        public static void |\n        private static void |\n    \}\s*\n\}\s*$)")
    if (-not $m.Success) { throw "Missing $name in a look sheet." }
    $m.Value
}
$sheets = @(
    @{ Bolt = 'ManaBolt'; Look = 'ManaBoltLook'; Prefix = 'ManaBolt'; Consts = (Constants (Read-File (Join-Path $proj "ManaBolt.cs")) 'public const int StarTitheMana'); NoRibbon = @(); NoBurst = @() },
    @{ Bolt = 'CurseBolt'; Look = 'CurseBoltLook'; Prefix = 'CurseSignatures'; Consts = (Constants (Read-File (Join-Path $repoRoot "Content\Progression\CurseSignatures.cs")) 'public const int Count'); NoRibbon = @('Doom', 'Pool', 'Flame'); NoBurst = @('Doom') },
    @{ Bolt = 'ElementalArsenalBolt'; Look = 'ElementalBoltLook'; Prefix = 'ElementalSignature'; Consts = (Constants (Read-File (Join-Path $repoRoot "Content\Items\Weapons\Magic\ElementalSignature.cs")) 'public const int Count' | Where-Object { $_ -ne 'None' }); NoRibbon = @(); NoBurst = @() }
)
foreach ($s in $sheets) {
    $look = Read-File (Join-Path $proj "$($s.Look).cs")
    $paint = Section $look 'Paint'
    $burst = Section $look 'Burst'
    if (@($s.Consts).Count -lt 10) { throw "$($s.Look): read only $(@($s.Consts).Count) signatures." }
    foreach ($c in $s.Consts) {
        if ($s.NoRibbon -notcontains $c -and $paint -notmatch "case $($s.Prefix)\.$c\b") { throw "$($s.Look).Paint gives $($s.Prefix).$c no ribbon of its own." }
        if ($s.NoBurst -notcontains $c -and $burst -notmatch "case $($s.Prefix)\.$c\b") { throw "$($s.Look).Burst gives $($s.Prefix).$c no death of its own." }
    }
    foreach ($forbidden in @('\.damage\s*=', 'penetrate', 'velocity\s*=', 'NewProjectile', 'StrikeNPC', 'AddBuff', 'statMana', 'netUpdate')) {
        if ($look -match $forbidden) { throw "$($s.Look) touches '$forbidden'; a look sheet is only a look (D-065)." }
    }
    $src = Read-File (Join-Path $proj "$($s.Bolt).cs")
    foreach ($call in @('Fly', 'Paint', 'Burst')) {
        if ($src -notmatch "$($s.Look)\.$call\(Projectile") { throw "$($s.Bolt) must call $($s.Look).$call." }
    }
    foreach ($old in @('TrailDust', 'ShedDust', 'ElementDust')) {
        if ($src -match $old) { throw "$($s.Bolt) still sheds the old vanilla dust ($old); its flight is its look sheet's." }
    }
}

# --- 4. The starter bolts and the Doom Orb leave ribbons of their own --------------------------------
foreach ($n in @('FireBoltProjectile', 'IceBoltProjectile', 'CursedBoltProjectile', 'CurseOrb')) {
    $src = Read-File (Join-Path $proj "$n.cs")
    if ($src -notmatch 'ShotFx\.Ribbon\(Projectile') { throw "$n must leave a ribbon of its own (D-065)." }
    if ($src -match 'public override void AI\(\)[\s\S]*?Dust\.NewDust\(\s*Projectile\.position') { throw "$n still sheds vanilla dust as it flies; its motes are its own (D-065)." }
}

Write-Host "Magic looks source smoke test passed ($($sigs.Count) arsenal weapons, each its own signature and look; the two scepters, a way each)."
