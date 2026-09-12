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

Add-Type -AssemblyName System.Drawing
$repoRoot = Split-Path -Parent $PSScriptRoot
$proj = Join-Path $repoRoot "Content\Projectiles"

$sprites = @(
    @{ N='FireBoltProjectile'; D='' }, @{ N='IceBoltProjectile'; D='' }, @{ N='LightningBoltProjectile'; D='' }, @{ N='CursedBoltProjectile'; D='' }, @{ N='FighterPunchProjectile'; D='' },
    @{ N='EnergyBolt'; D='Ranger' }, @{ N='EnergyChainBolt'; D='Ranger' }, @{ N='EnergyHomingBolt'; D='Ranger' }, @{ N='EnergyPlasmaBolt'; D='Ranger' },
    @{ N='ConstellationArrow'; D='Ranger' }, @{ N='StarShard'; D='Ranger' }, @{ N='SpectralDragon'; D='Ranger' },
    @{ N='PrototypeDrone'; D='Bosses' }, @{ N='PrototypePlasmaBolt'; D='Bosses' }, @{ N='PrototypeShockwave'; D='Bosses' },
    @{ N='CurseBolt'; D='' }, @{ N='CurseOrb'; D='' }, @{ N='ElementalArsenalBolt'; D='' }, @{ N='PracticeYoyoProjectile'; D='Promotion' },
    @{ N='BoneSpike'; D='Warrior' }, @{ N='ThornSeed'; D='Warrior' }, @{ N='EmberPatch'; D='Warrior' }
)
$darts = @('FireBoltProjectile','IceBoltProjectile','LightningBoltProjectile','CursedBoltProjectile','EnergyBolt','EnergyChainBolt','EnergyHomingBolt','ConstellationArrow','SpectralDragon','PrototypePlasmaBolt')
$planted = @('BoneSpike','ThornSeed','EmberPatch')

foreach ($s in $sprites) {
    $dir = if ($s.D) { Join-Path $proj $s.D } else { $proj }
    $cs = Join-Path $dir ($s.N + ".cs"); $png = Join-Path $dir ($s.N + ".png")
    if (-not (Test-Path $png)) { throw "$($s.N) has no sprite ($png)." }
    $src = Get-Content -Raw $cs
    if ($src -match 'override\s+string\s+Texture') { throw "$($s.N) overrides Texture; it must draw its own $($s.N).png." }
    if ($darts -contains $s.N -and $src -notmatch 'Projectile\.velocity\.ToRotation\(\) \+ MathHelper\.PiOver2') { throw "$($s.N) is a dart drawn pointing up but never turns along its flight." }
    if ($planted -contains $s.N -and $src -match 'PreDraw.*=>\s*false') { throw "$($s.N) still suppresses its sprite; it has one now." }
    $img = [System.Drawing.Image]::FromFile($png); $bmp = New-Object System.Drawing.Bitmap $img; $img.Dispose()
    try {
        if ($bmp.Width -eq 80 -and $bmp.Height -eq 80) { throw "$($s.N).png is 80x80: that is the size of the MOD placeholder logo." }
        if ($bmp.Width -gt 48 -or $bmp.Height -gt 48 -or $bmp.Width -lt 4 -or $bmp.Height -lt 4) { throw "$($s.N).png is $($bmp.Width)x$($bmp.Height); bolts are small (4-48 px a side)." }
        $filled = 0
        for ($y = 0; $y -lt $bmp.Height; $y += 2) { for ($x = 0; $x -lt $bmp.Width; $x += 2) {
            $a = $bmp.GetPixel($x, $y); $b = $bmp.GetPixel($x + 1, $y); $c = $bmp.GetPixel($x, $y + 1); $d = $bmp.GetPixel($x + 1, $y + 1)
            if ($a.A -eq 0 -and $b.A -eq 0 -and $c.A -eq 0 -and $d.A -eq 0) { continue }
            $filled++
            if ($a.ToArgb() -ne $b.ToArgb() -or $a.ToArgb() -ne $c.ToArgb() -or $a.ToArgb() -ne $d.ToArgb()) { throw "$($s.N).png is not 2x2-pure at ($x,$y)." }
        } }
        if ($filled -lt 3) { throw "$($s.N).png is empty." }
    } finally { $bmp.Dispose() }
}

Write-Host "Projectile sprite source smoke test passed."
