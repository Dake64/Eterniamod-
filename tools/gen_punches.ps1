$ErrorActionPreference="Stop"
. (Join-Path $PSScriptRoot "sprite-kit.ps1")

# tools/gen_punches.ps1 -- one punch sprite PER FIST WEAPON, at Terraria's 2x2 pixel scale.
#
# Every fist threw the same FighterPunchProjectile with the same tan fist (owner, 2026-09-14:
# "el sprite del misil es el mismo vdd?"), while every Swordsman blade had a slash of its own.
# The fist is still a fist -- the shape is what makes the punch read as a punch -- but each
# weapon paints it in ITS material (the same seeds tools/gen_items.ps1 uses for the item icon,
# so fist and punch match in the hand), marks the knuckles in the colour of its on-hit effect,
# and the later tiers grow a pixel. The projectile draws <Fist>_Punch.png from beside the item
# (IFistWeapon.PunchTexture) and trails IFistWeapon.PunchDust.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_punches.ps1

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath)
$fistDir = Join-Path $repoRoot "Content\Items\Weapons\Fighter"

# name, material seed (main), knuckle accent (the effect), size (art px, square)
$fists = @(
 @{ n='PaddedFists';          m='9A8A6A'; k='D8C8A8'; s=13 },
 @{ n='IronKnuckles';         m='8A8A92'; k='C8CCD2'; s=13 },
 @{ n='ProspectorsGauntlets'; m='8A6A3A'; k='E0B040'; s=13 },
 @{ n='ThornfistGauntlets';   m='3E6B2A'; k='C8FF60'; s=14 },   # poison
 @{ n='MoltenKnuckles';       m='8A2A10'; k='FF7A20'; s=14 },   # on fire
 @{ n='BloodfeastGauntlets';  m='B01E2D'; k='FF6A72'; s=14 },   # life steal
 @{ n='TrainingGauntlet';     m='7A7A84'; k='C8C8D0'; s=15 },
 @{ n='MythrilBrawlers';      m='4AA890'; k='A0E8FF'; s=15 },   # frostburn
 @{ n='HallowedKnuckles';     m='F0E4B0'; k='90FF80'; s=15 },   # cursed inferno
 @{ n='NightfallGauntlets';   m='2A2040'; k='FFD040'; s=16 },   # ichor
 @{ n='PlaguebringerFists';   m='6A8A3A'; k='C8FF60'; s=16 },   # venom
 @{ n='LuminiteKnuckles';     m='78E0D8'; k='FFD040'; s=17 },   # ichor
 @{ n='EternalFury';          m='D0B060'; k='A060FF'; s=17 }    # shadowflame
)

# The fist: a rounded palm with four knuckles across the top, three finger lines, and the thumb
# tucked in at the lower left. Drawn on an s x s grid so a bigger tier is a bigger hand.
function DrawFist($g,$s,$knuckle){
  $c = $s / 2.0
  Ellipse $g $c ($c + 1.1) ($s * 0.44) ($s * 0.36) 'ki'
  Box $g ($s * 0.16) ($s * 0.24) ($s * 0.84) ($s * 0.48) 'ki'
  $xs = @(0.24, 0.41, 0.59, 0.76) | ForEach-Object { $_ * $s }
  foreach ($x in $xs) { Ellipse $g $x ($s * 0.25) ($s * 0.1) ($s * 0.11) 'ki' }
  foreach ($x in @(($s * 0.33), ($s * 0.5), ($s * 0.67))) { Seg $g $x ($s * 0.29) $x ($s * 0.47) 0.7 'line' }
  Seg $g ($s * 0.17) ($s * 0.64) ($s * 0.36) ($s * 0.79) ($s * 0.11) 'ki'
  # the knuckles glow in the colour of what the fist does on a hit
  foreach ($x in $xs) { Px $g $x ($s * 0.2) 'knuckle' }
  Px $g ($s * 0.9) ($s * 0.16) 'glow'; Px $g ($s * 0.08) ($s * 0.16) 'glow'; Px $g ($s * 0.5) ($s * 0.04) 'glow'
}

$made = @()
foreach ($f in $fists) {
  $s = $f.s
  $g = NewGrid $s $s
  DrawFist $g $s $f.k
  $tone = Tone $f.m 0.3 0.3
  $pal = @{ ki=$tone; line=(Hex (Mix (C $f.m) ([System.Drawing.Color]::Black) 0.45)); knuckle=$f.k; glow='FFF8D0' }
  $bmp = Finish $g $pal (Hex (Mix (C $f.m) ([System.Drawing.Color]::Black) 0.6)) @('glow','knuckle')
  SavePng $bmp (Join-Path $fistDir ($f.n + "_Punch.png"))
  $made += @{N=$f.n;B=$bmp;F=1}
  Write-Host ("  {0,-22} {1}x{2}" -f $f.n,$bmp.Width,$bmp.Height)
}
Montage $made (Join-Path $env:TEMP "eternia_punches_preview.png") 4 7
Write-Host ("{0} punch sprites (preview: {1}\eternia_punches_preview.png)" -f $made.Count,$env:TEMP)
