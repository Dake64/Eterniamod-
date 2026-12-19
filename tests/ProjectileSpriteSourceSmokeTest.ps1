$ErrorActionPreference = "Stop"

# 22 projectiles had no sprite of their own. The five base bolts (Fire/Ice/Lightning/Cursed
# bolt, the Fighter's punch) were tModLoader's "MOD" placeholder logo -- the apprentice wand
# shot an 80x80 logo -- and fourteen more borrowed one of those through a Texture override
# (every Ranger energy bolt, the boss's drone/plasma bolt/shockwave, the curse bolt and orb,
# the elemental bolt, the practice yoyo). The bone spike, thorn seed and ember patch borrowed
# a slash and never drew. tools/gen_bolts.ps1 draws all 22 at 2x2. This pins:
#   - each of the 22 has its own PNG beside the class, 2x2-pure, no Texture override, and none
#     of them is the "MOD" logo any more (no 80x80, no 16x16 "M");
#   - darts point up on the sheet, so every bolt that flies straight turns itself with
#     velocity.ToRotation() + PiOver2 (the four apprentice bolts never rotated at all);
#   - the three planted Swordsman effects draw their sprite (PreDraw => false is gone).
# Since 2026-12-05 a bolt may be animated: its sheet stacks N frames top to bottom and its class
# declares Main.projFrames = N. Then the sheet must split into N equal frames, each one within
# the 4-48 px limit and not empty, and the class must step through them (ProjectileFx.Animate or
# its own Projectile.frame). The same pass animated four more (the Overload's drop and its bolt,
# the Boundless Orb's singularity, the fleet's DroneLaser), so they are measured here too; the
# Overload's two name their own PNG in a Texture override, which is allowed (it is their file).
# A dart drawn with ProjectileFx.Draw passes headFirst: true, so its hitbox sits on its head as
# vanilla's drawing placed it; centred, the head ran up to 11 px past the hitbox into walls.

Add-Type -AssemblyName System.Drawing
$repoRoot = Split-Path -Parent $PSScriptRoot
$proj = Join-Path $repoRoot "Content\Projectiles"

$sprites = @(
    @{ N='FireBoltProjectile'; D='' }, @{ N='IceBoltProjectile'; D='' }, @{ N='LightningBoltProjectile'; D='' }, @{ N='CursedBoltProjectile'; D='' }, @{ N='FighterPunchProjectile'; D='' },
    @{ N='EnergyBolt'; D='Ranger' }, @{ N='EnergyChainBolt'; D='Ranger' }, @{ N='EnergyHomingBolt'; D='Ranger' }, @{ N='EnergyPlasmaBolt'; D='Ranger' },
    @{ N='ConstellationArrow'; D='Ranger' }, @{ N='StarShard'; D='Ranger' }, @{ N='SpectralDragon'; D='Ranger' },
    @{ N='PrototypeDrone'; D='Bosses' }, @{ N='PrototypeSoulWisp'; D='Bosses' }, @{ N='PrototypeChainLash'; D='Bosses' }, @{ N='PrototypePlasmaBolt'; D='Bosses' }, @{ N='PrototypeShockwave'; D='Bosses' },
    @{ N='PrototypeWarningLine'; D='Bosses' }, @{ N='PrototypeExecutionRift'; D='Bosses' }, @{ N='PrototypeBladeStrike'; D='Bosses' }, @{ N='PrototypeGroundRupture'; D='Bosses' },
    @{ N='PrototypeRuneTrap'; D='Bosses' }, @{ N='PrototypeRunePillar'; D='Bosses' }, @{ N='PrototypeArcaneOrb'; D='Bosses' }, @{ N='PrototypeArcaneBeam'; D='Bosses' }, @{ N='PrototypeFallingStar'; D='Bosses' },
    @{ N='PrototypeBoneArrow'; D='Bosses' }, @{ N='PrototypePiercingShot'; D='Bosses' },
    @{ N='CurseBolt'; D='' }, @{ N='CurseOrb'; D='' }, @{ N='ElementalArsenalBolt'; D='' }, @{ N='PracticeYoyoProjectile'; D='Promotion' },
    @{ N='BoneSpike'; D='Warrior' }, @{ N='ThornSeed'; D='Warrior' }, @{ N='EmberPatch'; D='Warrior' },
    @{ N='OverloadDrop'; D='' }, @{ N='OverloadDropBolt'; D='' }, @{ N='ManaSingularity'; D='' }, @{ N='DroneLaser'; D='Summoner' },
    @{ N='SuitBolt'; D='Summoner' }, @{ N='TeslaArc'; D='Summoner' }, @{ N='PlasmaOrb'; D='Summoner' }, @{ N='RailBeam'; D='Summoner' }, @{ N='DroneMissile'; D='Summoner' }
)
$darts = @('FireBoltProjectile','IceBoltProjectile','LightningBoltProjectile','CursedBoltProjectile','EnergyBolt','EnergyChainBolt','EnergyHomingBolt','ConstellationArrow','SpectralDragon','PrototypePlasmaBolt','OverloadDropBolt','DroneLaser','SuitBolt','RailBeam','DroneMissile','PrototypeFallingStar','PrototypeBoneArrow','PrototypePiercingShot')
$planted = @('BoneSpike','ThornSeed','EmberPatch')

foreach ($s in $sprites) {
    $dir = if ($s.D) { Join-Path $proj $s.D } else { $proj }
    $cs = Join-Path $dir ($s.N + ".cs"); $png = Join-Path $dir ($s.N + ".png")
    if (-not (Test-Path $png)) { throw "$($s.N) has no sprite ($png)." }
    $src = Get-Content -Raw $cs
    $own = "ETERNIA/Content/Projectiles/" + $(if ($s.D) { $s.D + "/" } else { "" }) + $s.N
    if ($src -match 'override\s+string\s+Texture\s*=>\s*"([^"]*)"' -and $Matches[1] -ne $own) { throw "$($s.N) overrides Texture with $($Matches[1]); it must draw its own $($s.N).png." }
    if ($src -match 'override\s+string\s+Texture' -and $src -notmatch [regex]::Escape("`"$own`"")) { throw "$($s.N) overrides Texture; it must draw its own $($s.N).png." }
    if ($darts -contains $s.N -and $src -notmatch 'Projectile\.velocity\.ToRotation\(\) \+ MathHelper\.PiOver2') { throw "$($s.N) is a dart drawn pointing up but never turns along its flight." }
    if ($darts -contains $s.N -and $src -match 'ProjectileFx\.Draw\(' -and $src -notmatch 'ProjectileFx\.Draw\([^;]*headFirst:\s*true') { throw "$($s.N) is a dart drawn by ProjectileFx without headFirst: its head would run past its hitbox." }
    if ($planted -contains $s.N -and $src -match 'PreDraw.*=>\s*false') { throw "$($s.N) still suppresses its sprite; it has one now." }
    $frames = if ($src -match 'Main\.projFrames\[(?:Type|Projectile\.type)\]\s*=\s*(\d+)') { [int]$Matches[1] } else { 1 }
    if ($frames -gt 1 -and $src -notmatch 'ProjectileFx\.Animate\(' -and $src -notmatch 'Projectile\.frame\s*(\+\+|=)') { throw "$($s.N) declares $frames frames but never steps through them." }
    $img = [System.Drawing.Image]::FromFile($png); $bmp = New-Object System.Drawing.Bitmap $img; $img.Dispose()
    try {
        if ($bmp.Width -eq 80 -and $bmp.Height -eq 80) { throw "$($s.N).png is 80x80: that is the size of the MOD placeholder logo." }
        if ($bmp.Height % $frames -ne 0) { throw "$($s.N).png is $($bmp.Height) px tall: that does not split into $frames frames." }
        $fh = $bmp.Height / $frames
        if ($bmp.Width -gt 48 -or $fh -gt 48 -or $bmp.Width -lt 4 -or $fh -lt 4) { throw "$($s.N).png frames are $($bmp.Width)x$fh; bolts are small (4-48 px a side)." }
        for ($f = 0; $f -lt $frames; $f++) {
            $filled = 0
            for ($y = $f * $fh; $y -lt ($f + 1) * $fh; $y += 2) { for ($x = 0; $x -lt $bmp.Width; $x += 2) {
                $a = $bmp.GetPixel($x, $y); $b = $bmp.GetPixel($x + 1, $y); $c = $bmp.GetPixel($x, $y + 1); $d = $bmp.GetPixel($x + 1, $y + 1)
                if ($a.A -eq 0 -and $b.A -eq 0 -and $c.A -eq 0 -and $d.A -eq 0) { continue }
                $filled++
                if ($a.ToArgb() -ne $b.ToArgb() -or $a.ToArgb() -ne $c.ToArgb() -or $a.ToArgb() -ne $d.ToArgb()) { throw "$($s.N).png is not 2x2-pure at ($x,$y)." }
            } }
            if ($filled -lt 3) { throw "$($s.N).png frame $f is empty." }
        }
    } finally { $bmp.Dispose() }
}

Write-Host "Projectile sprite source smoke test passed."
