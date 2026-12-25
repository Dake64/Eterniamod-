$ErrorActionPreference = "Stop"

# The summons had no art of their own: every Summoner minion (pack, legion, fleet) drew the
# Summoner Soul icon, the five undead shared one skeleton, the drone bolt borrowed the
# lightning bolt, the whips were a bare coloured line and the three promotion whips had the
# Soul icon in the inventory. The owner asked for real sprites ("dale con todo").
#
# What has to stay true (tools/gen_summons.ps1, tools/gen_whips.ps1, and the bases that draw
# them):
#   - every concrete minion has its OWN sheet beside its class, 4 frames stacked, each frame
#     within the vanilla minion range (measured off decoded vanilla sheets: 28-56 px a side,
#     3-8 frames), 100 % 2x2 blocks, and the frames actually differ (it animates);
#   - the four bases declare Main.projFrames = 4 and advance Projectile.frame; the drones no
#     longer spin their sprite (a barrel that rotates in place is wrong) and face the target;
#   - the undead subclasses no longer force projFrames = 1 or point at the skeleton;
#   - every whip projectile has a 22x140 sheet (five 22x28 frames: handle, three lash, tip,
#     the vanilla layout) and the base draws it frame by frame along the control points;
#   - the promotion whips point TexturePath at their own 40x40 icons;
#   - the drone bolt has its own sprite.

Add-Type -AssemblyName System.Drawing
$repoRoot = Split-Path -Parent $PSScriptRoot
$summ  = Join-Path $repoRoot "Content\Projectiles\Summoner"
$necro = Join-Path $repoRoot "Content\Projectiles\Necromancer"
$promo = Join-Path $repoRoot "Content\Items\Weapons\Promotion"

function Load-Bitmap($path) { $img = [System.Drawing.Image]::FromFile($path); $bmp = New-Object System.Drawing.Bitmap $img; $img.Dispose(); return $bmp }

# 2x2 purity: every filled 2x2 block (even-aligned) is one colour; returns filled block count
function Assert-TwoByTwo($bmp, $name) {
    if ($bmp.Width % 2 -ne 0 -or $bmp.Height % 2 -ne 0) { throw "$name is $($bmp.Width)x$($bmp.Height): not an even size, cannot be 2x2 blocks." }
    $filled = 0
    for ($y = 0; $y -lt $bmp.Height; $y += 2) { for ($x = 0; $x -lt $bmp.Width; $x += 2) {
        $a = $bmp.GetPixel($x, $y); $b = $bmp.GetPixel($x + 1, $y); $c = $bmp.GetPixel($x, $y + 1); $d = $bmp.GetPixel($x + 1, $y + 1)
        if ($a.A -eq 0 -and $b.A -eq 0 -and $c.A -eq 0 -and $d.A -eq 0) { continue }
        $filled++
        if ($a.ToArgb() -ne $b.ToArgb() -or $a.ToArgb() -ne $c.ToArgb() -or $a.ToArgb() -ne $d.ToArgb()) { throw "$name is not 2x2-pure at ($x,$y): Terraria art is 2x2 blocks per pixel." }
    } }
    return $filled
}

function Frame-Signature($bmp, $y0, $h) {
    $sb = New-Object System.Text.StringBuilder
    for ($y = $y0; $y -lt $y0 + $h; $y += 2) { for ($x = 0; $x -lt $bmp.Width; $x += 2) { [void]$sb.Append($bmp.GetPixel($x, $y).ToArgb()); [void]$sb.Append(',') } }
    return $sb.ToString()
}

$legion = @('WispMinion','SpiritSoldierMinion','ArcaneConstructMinion','FusionGolemMinion','ArcSentinelMinion','SingularityWraithMinion')
$fleet  = @('ScoutDrone','RepeaterDrone','TeslaDrone','RailDrone','PlasmaDrone','MissileDrone','OmegaDrone')
$raised = @('SkeletonMinion','ZombieMinion','DemonEyeMinion','EyeSpiritMinion','GuardianSlimeMinion')

# --- every minion: own sheet, 4 frames of vanilla size, 2x2, animated ------------------
$minions = @()
foreach ($n in $legion + $fleet) { $minions += @{ N = $n; Dir = $summ } }
foreach ($n in $raised) { $minions += @{ N = $n; Dir = $necro } }
foreach ($m in $minions) {
    $png = Join-Path $m.Dir ($m.N + ".png")
    if (-not (Test-Path $png)) { throw "$($m.N) has no sheet ($png)." }
    $src = Get-Content -Raw (Join-Path $m.Dir ($m.N + ".cs"))
    if ($src -match 'override\s+string\s+Texture') { throw "$($m.N) overrides Texture; it must draw its own $($m.N).png." }
    if ($src -match 'projFrames\[[^\]]+\]\s*=\s*1') { throw "$($m.N) forces a single frame; the family base declares the 4-frame sheet." }
    $bmp = Load-Bitmap $png
    try {
        if ($bmp.Height % 4 -ne 0) { throw "$($m.N) sheet is $($bmp.Width)x$($bmp.Height): not four stacked frames." }
        $fh = $bmp.Height / 4
        if ($bmp.Width -lt 20 -or $bmp.Width -gt 64 -or $fh -lt 20 -or $fh -gt 64) { throw "$($m.N) frame is $($bmp.Width)x$fh; vanilla minions run 28-56 px a side (Wisp/Scout are the small end at 22-30)." }
        $filled = Assert-TwoByTwo $bmp $m.N
        if ($filled -lt 40) { throw "$($m.N) sheet has only $filled filled blocks; that is not a creature." }
        $sigs = @{}
        for ($f = 0; $f -lt 4; $f++) {
            $sig = Frame-Signature $bmp ($f * $fh) $fh
            if ($sig -notmatch '[1-9]') { throw "$($m.N) frame $f is empty." }
            $sigs[$sig] = $true
        }
        if ($sigs.Count -lt 2) { throw "$($m.N): all four frames are identical; the sheet does not animate." }
    } finally { $bmp.Dispose() }
}

# --- the Beast Tamer's old pack is gone (D-053, 2026-12-07): its tamed creatures draw their own
# vanilla sprite at runtime (TamedCreatureMinion), so the generator must not bring the six back.
$gen = Get-Content -Raw (Join-Path $repoRoot "tools\gen_summons.ps1")
foreach ($n in @('WolfMinion','BoarMinion','BearMinion','RaptorMinion','SabertoothMinion','WyvernMinion')) {
    if ($gen -match "n='$n'") { throw "tools/gen_summons.ps1 still draws $n; the old pack was deleted (D-053)." }
    if (Test-Path (Join-Path $summ ($n + ".png"))) { throw "$n.png is left over from the old pack (D-053)." }
}

# --- the family bases declare and advance the frames; drones stopped spinning ------------
foreach ($pair in @(
    @{ File = (Join-Path $summ "LegionMinion.cs");      Name = "LegionMinion" },
    @{ File = (Join-Path $summ "DroneMinion.cs");       Name = "DroneMinion" },
    @{ File = (Join-Path $necro "BaseNecroMinion.cs");  Name = "BaseNecroMinion" })) {
    $b = Get-Content -Raw $pair.File
    if ($b -match 'SummonerSoul' -or $b -match 'override\s+string\s+Texture') { throw "$($pair.Name) still points its family at a placeholder texture." }
    if ($b -notmatch 'public const int Frames = 4;' -or $b -notmatch 'Main\.projFrames\[Type\] = Frames;') { throw "$($pair.Name) must declare the 4-frame sheet (Main.projFrames[Type] = Frames)." }
    if ($b -notmatch 'Projectile\.frame = \(Projectile\.frame \+ 1\) % Frames;') { throw "$($pair.Name) never advances Projectile.frame; the sheet would sit on frame 0." }
    if ($b -notmatch 'Projectile\.spriteDirection =') { throw "$($pair.Name) never sets spriteDirection; the sprites face right and must flip." }
}
$drone = Get-Content -Raw (Join-Path $summ "DroneMinion.cs")
if ($drone -match 'Projectile\.rotation \+= ') { throw "DroneMinion spins its sprite in place; a drone with a barrel must stay upright and face its target." }
if ($drone -notmatch 'target\.Center\.X >= Projectile\.Center\.X \? 1 : -1') { throw "DroneMinion should turn to face the target it is shooting." }

# --- the whips: a 22x140 five-frame sheet each, drawn frame by frame ---------------------
$whipBase = Get-Content -Raw (Join-Path $summ "BaseEterniaWhipProjectile.cs")
foreach ($req in @('texture\.Frame\(1, SheetFrames, 0, 0\)', 'private const int SheetFrames = 5;', 'FrameOrigin = new Vector2\(11f, 8f\)',
                   'source\.Y = frameHeight \* 4;', 'diff\.ToRotation\(\) - MathHelper\.PiOver2', 'TextureAssets\.Projectile\[Type\]\.Value', 'Main\.instance\.LoadProjectile\(Type\)')) {
    if ($whipBase -notmatch $req) { throw "BaseEterniaWhipProjectile.PreDraw no longer draws the sheet along the whip: missing '$req'." }
}
if ($whipBase -match 'SummonerSoul') { throw "BaseEterniaWhipProjectile still names the Summoner Soul placeholder." }
$whips = Get-ChildItem $summ -Filter "*WhipProjectile.cs" | Where-Object { $_.Name -ne "BaseEterniaWhipProjectile.cs" }
if ($whips.Count -lt 13) { throw "Expected 13 whip projectiles; found $($whips.Count)." }
foreach ($w in $whips) {
    $png = Join-Path $summ ($w.BaseName + ".png")
    if (-not (Test-Path $png)) { throw "$($w.BaseName) has no whip sheet." }
    $bmp = Load-Bitmap $png
    try {
        if ($bmp.Width -ne 22 -or $bmp.Height -ne 140) { throw "$($w.BaseName) sheet is $($bmp.Width)x$($bmp.Height); the whip layout is 22x140 (five 22x28 frames, as vanilla)." }
        [void](Assert-TwoByTwo $bmp $w.BaseName)
        for ($f = 0; $f -lt 5; $f++) { if ((Frame-Signature $bmp ($f * 28) 28) -notmatch '[1-9]') { throw "$($w.BaseName) frame $f (0 handle, 1-3 lash, 4 tip) is empty." } }
    } finally { $bmp.Dispose() }
}

# --- the promotion whips carry their own icons -------------------------------------------
# Since D-069 (2026-12-17) they move like the other whips: four frames stacked, of 52x52 since they were
# drawn again (D-078, 2026-12-25; they were 40x40), from tools/weapons/SummonerWhips.js and listed in WeaponAnimationSystem.
foreach ($n in @('BeastWhip','FusionWhip','TechWhip')) {
    $src = Get-Content -Raw (Join-Path $promo ($n + ".cs"))
    if ($src -notmatch "`"ETERNIA/Content/Items/Weapons/Promotion/$n`"") { throw "$n should point TexturePath at its own icon." }
    $png = Join-Path $promo ($n + ".png")
    if (-not (Test-Path $png)) { throw "$n icon is missing." }
    $bmp = Load-Bitmap $png
    try { if ($bmp.Width -ne 52 -or $bmp.Height -ne 208) { throw "$n icon is $($bmp.Width)x$($bmp.Height), expected four 52x52 frames (52x208)." }; [void](Assert-TwoByTwo $bmp $n) } finally { $bmp.Dispose() }
}

# --- the drone bolt ------------------------------------------------------------------------
$laser = Get-Content -Raw (Join-Path $summ "DroneLaser.cs")
if ($laser -match 'LightningBoltProjectile' -or $laser -match 'override\s+string\s+Texture') { throw "DroneLaser still borrows the lightning bolt." }
if (-not (Test-Path (Join-Path $summ "DroneLaser.png"))) { throw "DroneLaser has no sprite." }

Write-Host "Summon sprite source smoke test passed."
