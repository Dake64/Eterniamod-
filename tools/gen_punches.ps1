$ErrorActionPreference="Stop"
. (Join-Path $PSScriptRoot "sprite-kit.ps1")

# tools/gen_punches.ps1 -- one punch sprite PER FIST WEAPON, at Terraria's 2x2 pixel scale.
#
# Every fist threw the same FighterPunchProjectile with the same tan fist (owner, 2026-09-14:
# "el sprite del misil es el mismo vdd?" and then "haz que cada uno tenga un sprite diferente").
# So each weapon throws a DIFFERENT HAND, not a recolour: the wraps, the knuckle-duster bar,
# the prospector's gold plate, the thorns, the lava cracks and flames, the open crimson claw,
# the boxing glove, the ice shards, the halo, the crescent behind the eclipse fist, the drips,
# the faceted crystal, the aura of spikes. Each is painted in its material (the same seeds
# tools/gen_items.ps1 uses for the icon, so fist and punch match in the hand), the knuckles in
# the colour of its signature where it has one, and the later tiers grow a pixel. The
# projectile draws <Fist>_Punch.png from beside the item (IFistWeapon.PunchTexture) and trails
# IFistWeapon.PunchDust.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_punches.ps1

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath)
$fistDir = Join-Path $repoRoot "Content\Items\Weapons\Fighter"

# name, material seed, knuckle accent (the signature's colour), fist size s, canvas c, fist
# offset ox/oy inside the canvas (room for what sticks out: thorns, flames, halo, drips, aura)
$fists = @(
 @{ n='PaddedFists';          m='9A8A6A'; k='D8C8A8'; s=13; c=13; ox=0; oy=0 },
 @{ n='IronKnuckles';         m='8A8A92'; k='C8CCD2'; s=13; c=13; ox=0; oy=0 },
 @{ n='ProspectorsGauntlets'; m='8A6A3A'; k='FFE060'; s=13; c=13; ox=0; oy=0 },
 @{ n='ThornfistGauntlets';   m='3E6B2A'; k='C8FF60'; s=14; c=17; ox=1; oy=3 },   # poison
 @{ n='MoltenKnuckles';       m='6A2A18'; k='FF7A20'; s=14; c=17; ox=1; oy=3 },   # fire
 @{ n='BloodfeastGauntlets';  m='B01E2D'; k='FF6A72'; s=14; c=15; ox=0; oy=0 },   # blood
 @{ n='TrainingGauntlet';     m='B8B8C0'; k='F8F8FF'; s=15; c=15; ox=0; oy=0 },
 @{ n='MythrilBrawlers';      m='4AA890'; k='A0E8FF'; s=15; c=18; ox=1; oy=3 },   # frost
 @{ n='HallowedKnuckles';     m='F0E4B0'; k='FFE070'; s=15; c=18; ox=1; oy=3 },   # light
 @{ n='NightfallGauntlets';   m='2A2040'; k='FFD040'; s=16; c=18; ox=1; oy=2 },   # ichor
 @{ n='PlaguebringerFists';   m='6A8A3A'; k='C8FF60'; s=16; c=18; ox=1; oy=0 },   # venom
 @{ n='LuminiteKnuckles';     m='78E0D8'; k='FFFFFF'; s=17; c=17; ox=0; oy=0 },   # gravity
 @{ n='EternalFury';          m='D0B060'; k='A060FF'; s=13; c=18; ox=2.5; oy=2.5 } # fury
)

# Fist-box coordinates: a fraction of the fist size, offset into the canvas. $ox/$oy/$s are
# the caller's (PowerShell's dynamic scope), set per fist below.
function FX($f){ return $ox + $f * $s }
function FY($f){ return $oy + $f * $s }

# A horizontal band painted only over cells that already hold something (a wrap, a seam).
function Band($g,$y,$x0,$x1,$k){
  $yy=[int][Math]::Floor($y)
  for ($x=[Math]::Floor($x0);$x -le [Math]::Floor($x1);$x++){ if ((At $g $x $yy) -ne '') { Px $g $x $yy $k } }
}

# The closed fist most of the weapons share: a rounded palm, four knuckles across the top,
# three finger lines, the thumb tucked in at the lower left. Knuckle accents optional.
function Fist($g,$knuckles=$true,$lines=$true){
  $c = 0.5
  Ellipse $g (FX $c) ((FY $c) + 1.1) ($s * 0.44) ($s * 0.36) 'ki'
  Box $g (FX 0.16) (FY 0.24) (FX 0.84) (FY 0.48) 'ki'
  $xs = @(0.24, 0.41, 0.59, 0.76)
  foreach ($fx in $xs) { Ellipse $g (FX $fx) (FY 0.25) ($s * 0.1) ($s * 0.11) 'ki' }
  if ($lines) { foreach ($fx in @(0.33, 0.5, 0.67)) { Seg $g (FX $fx) (FY 0.29) (FX $fx) (FY 0.47) 0.7 'line' } }
  Seg $g (FX 0.17) (FY 0.64) (FX 0.36) (FY 0.79) ($s * 0.11) 'ki'
  if ($knuckles) { foreach ($fx in $xs) { Px $g (FX $fx) (FY 0.2) 'knuckle' } }
}

# A spike (triangle) from a base segment to a tip, in art pixels.
function Spike($g,$bx,$by,$tx,$ty,$half,$k){
  $vx=$tx-$bx; $vy=$ty-$by; $L=[Math]::Sqrt($vx*$vx+$vy*$vy); if ($L -le 0) { return }
  $px=-$vy/$L*$half; $py=$vx/$L*$half
  Poly $g @(($bx+$px),($by+$py),($bx-$px),($by-$py),$tx,$ty) $k
}

$made = @()
# Since 2026-12-24 (D-078) a fist drawn by tools/weapons/Fists.js brings its punch with it (node
# tools/gen_weapons.js --only Fists) and is skipped here; its shapes below stay as they were.
$byJs = @(Get-ChildItem (Join-Path $PSScriptRoot 'weapons') -Filter *.js | % { [regex]::Matches((Get-Content -Raw $_.FullName), 'path:\s*"[^"]*/(\w+)"') | % { $_.Groups[1].Value } })
foreach ($f in $fists) {
  if ($byJs -contains $f.n) { continue }
  $s = $f.s; $ox = $f.ox; $oy = $f.oy
  $g = NewGrid $f.c $f.c
  $m = C $f.m
  $pal = @{
    ki=(Tone $f.m 0.3 0.3); line=(Hex (Mix $m ([System.Drawing.Color]::Black) 0.45)); knuckle=$f.k
    wrap='E8DCC0'; wrapd='7A6A4A'; bar=(Tone '5A5A66' 0.35 0.3); rivet='D8DCE4'
    plate=(Tone 'D8A830' 0.3 0.35); nugget='FFE060'; cuff=(Tone '4A4A56' 0.3 0.3)
    thorn='6A9A3A'; thornt='D8FF80'; vine='2A4A1A'
    lava='FF6A10'; flame='FF9A20'; flamec='FFE060'; claw='F0E0D0'; lace='F8F8FF'
    ice='90E0FF'; icec='FFFFFF'; halo='FFF0A0'
    moon=(Tone 'F0D060' 0.25 0.35); drip=(Tone '8AB040' 0.3 0.35); spot='3A4A1A'; bub='D8FF90'
    facet='D0FFFF'; core='FFFFFF'; aura='8040E0'; aurac='D0A0FF'
  }
  $flat = @('knuckle','wrapd','rivet','nugget','thorn','thornt','lava','flame','flamec','claw','lace','ice','icec','halo','spot','bub','facet','core','aura','aurac')

  switch ($f.n) {
    'PaddedFists' {
      # Cloth wraps: two bands across the palm, the knot at the right with its tail hanging out.
      Fist $g $false $true
      Band $g (FY 0.5) (FX 0.1) (FX 0.9) 'wrap'
      Band $g (FY 0.72) (FX 0.1) (FX 0.9) 'wrap'
      Px $g (FX 0.86) (FY 0.6) 'wrapd'
      Px $g (FX 0.96) (FY 0.62) 'wrap'; Px $g (FX 0.96) (FY 0.7) 'wrap'
    }
    'IronKnuckles' {
      # A knuckle-duster bar riveted across the top of the knuckles.
      Fist $g $false $true
      Box $g (FX 0.14) (FY 0.14) (FX 0.86) (FY 0.24) 'bar'
      foreach ($fx in @(0.24, 0.41, 0.59, 0.76)) { Px $g (FX $fx) (FY 0.19) 'rivet' }
    }
    'ProspectorsGauntlets' {
      # A leather gauntlet with a gold plate on the back, two nuggets set in it, a flared cuff.
      Fist $g $true $true
      Box $g (FX 0.3) (FY 0.36) (FX 0.7) (FY 0.56) 'plate'
      Px $g (FX 0.38) (FY 0.44) 'nugget'; Px $g (FX 0.62) (FY 0.48) 'nugget'
      Box $g (FX 0.06) (FY 0.8) (FX 0.94) (FY 0.92) 'cuff'
    }
    'ThornfistGauntlets' {
      # Three thorns rising from the knuckles, a vine wound across the palm.
      Fist $g $true $true
      foreach ($p in @(@(0.3,3),@(0.5,3.5),@(0.7,3))) { Spike $g (FX $p[0]) (FY 0.22) (FX $p[0]) ((FY 0.22) - $p[1]) 1.1 'thorn'; Px $g (FX $p[0]) ((FY 0.22) - $p[1] + 0.5) 'thornt' }
      Seg $g (FX 0.15) (FY 0.74) (FX 0.85) (FY 0.56) 0.8 'vine'
    }
    'MoltenKnuckles' {
      # Cooled rock cracked with lava, flames licking off the knuckles.
      Fist $g $true $false
      Seg $g (FX 0.3) (FY 0.44) (FX 0.5) (FY 0.6) 0.6 'lava'
      Seg $g (FX 0.5) (FY 0.6) (FX 0.72) (FY 0.5) 0.6 'lava'
      Seg $g (FX 0.46) (FY 0.6) (FX 0.4) (FY 0.8) 0.6 'lava'
      foreach ($p in @(@(0.3,3.2),@(0.5,4.4),@(0.7,2.8))) { Spike $g (FX $p[0]) (FY 0.2) (FX $p[0]) ((FY 0.2) - $p[1]) 1.3 'flame'; Px $g (FX $p[0]) ((FY 0.2) - 1) 'flamec' }
    }
    'BloodfeastGauntlets' {
      # Not a fist: an open crimson claw, four fingers splayed, bone talons at the tips.
      Ellipse $g (FX 0.5) (FY 0.64) ($s * 0.34) ($s * 0.26) 'ki'
      $fingers = @(@(0.3,0.5,0.1,0.14),@(0.42,0.44,0.36,0.03),@(0.58,0.44,0.64,0.03),@(0.7,0.5,0.9,0.14))
      foreach ($p in $fingers) { Seg $g (FX $p[0]) (FY $p[1]) (FX $p[2]) (FY $p[3]) ($s * 0.15) 'ki' }
      foreach ($p in $fingers) { Px $g (FX $p[2]) (FY $p[3]) 'claw' }
      Seg $g (FX 0.24) (FY 0.74) (FX 0.06) (FY 0.6) ($s * 0.14) 'ki'; Px $g (FX 0.06) (FY 0.58) 'claw'
      foreach ($p in $fingers) { Px $g (FX $p[0]) (FY ($p[1] - 0.06)) 'knuckle' }
    }
    'TrainingGauntlet' {
      # A boxing glove: one big rounded mitt, the thumb bulge, laces up the back, a cuff.
      Ellipse $g (FX 0.5) (FY 0.4) ($s * 0.44) ($s * 0.34) 'ki'
      Box $g (FX 0.1) (FY 0.4) (FX 0.9) (FY 0.62) 'ki'
      Ellipse $g (FX 0.2) (FY 0.62) ($s * 0.16) ($s * 0.14) 'ki'
      Box $g (FX 0.24) (FY 0.72) (FX 0.76) (FY 0.92) 'cuff'
      Seg $g (FX 0.5) (FY 0.26) (FX 0.5) (FY 0.62) 0.7 'lace'
      foreach ($p in @(@(0.4,0.36),@(0.6,0.36),@(0.4,0.5),@(0.6,0.5))) { Px $g (FX $p[0]) (FY $p[1]) 'lace' }
    }
    'MythrilBrawlers' {
      # Ice shards grown out of the knuckles, a white glint in each.
      Fist $g $true $true
      foreach ($p in @(@(0.28,3.6),@(0.5,4.6),@(0.72,3.6))) {
        Poly $g @(((FX $p[0]) - 1.3),(FY 0.24),((FX $p[0]) + 1.3),(FY 0.24),((FX $p[0]) + 0.5),((FY 0.24) - $p[1]),((FX $p[0]) - 0.7),((FY 0.24) - $p[1] + 1.2)) 'ice'
        Px $g (FX $p[0]) ((FY 0.24) - 1.5) 'icec'
      }
    }
    'HallowedKnuckles' {
      # A halo floating above the fist.
      Fist $g $true $true
      $hx = [Math]::Floor((FX 0.5)); $hy = [Math]::Floor(((FY 0.2) - 3))
      foreach ($d in @(-1,0,1)) { Px $g ($hx + $d) $hy 'halo'; Px $g ($hx + $d) ($hy + 2) 'halo' }
      Px $g ($hx - 2) ($hy + 1) 'halo'; Px $g ($hx + 2) ($hy + 1) 'halo'
    }
    'NightfallGauntlets' {
      # The crescent of an eclipse behind a fist of night.
      Ellipse $g (FX 0.62) (FY 0.36) ($s * 0.5) ($s * 0.5) 'moon'
      Ellipse $g (FX 0.46) (FY 0.44) ($s * 0.46) ($s * 0.46) ''
      Fist $g $true $true
    }
    'PlaguebringerFists' {
      # A sick green fist: plague spots on the palm, a bubble, drips running off the bottom.
      Fist $g $true $true
      foreach ($p in @(@(0.35,0.52),@(0.62,0.58),@(0.5,0.74))) { Px $g (FX $p[0]) (FY $p[1]) 'spot' }
      Px $g (FX 0.74) (FY 0.42) 'bub'
      foreach ($p in @(@(0.3,2.4),@(0.55,3.4),@(0.76,1.8))) { Seg $g (FX $p[0]) ((FY 0.86) + 1) (FX $p[0]) ((FY 0.86) + $p[1]) 0.9 'drip' }
    }
    'LuminiteKnuckles' {
      # Not flesh: a faceted crystal hand, diamond knuckles, a white core.
      Poly $g @((FX 0.12),(FY 0.36),(FX 0.5),(FY 0.22),(FX 0.9),(FY 0.36),(FX 0.9),(FY 0.76),(FX 0.5),(FY 0.96),(FX 0.12),(FY 0.76)) 'ki'
      foreach ($fx in @(0.26,0.5,0.74)) { Poly $g @((FX $fx),(FY 0.1),((FX $fx) + 1.8),(FY 0.26),(FX $fx),(FY 0.42),((FX $fx) - 1.8),(FY 0.26)) 'ki' }
      Poly $g @((FX 0.04),(FY 0.62),(FX 0.28),(FY 0.6),(FX 0.34),(FY 0.8),(FX 0.12),(FY 0.86)) 'ki'
      Seg $g (FX 0.5) (FY 0.46) (FX 0.5) (FY 0.9) 0.6 'facet'
      Seg $g (FX 0.22) (FY 0.56) (FX 0.82) (FY 0.56) 0.6 'facet'
      foreach ($fx in @(0.26,0.5,0.74)) { Px $g (FX $fx) (FY 0.24) 'knuckle' }
      Px $g (FX 0.5) (FY 0.6) 'core'
    }
    'EternalFury' {
      # A fist inside an aura of eight spikes.
      $cx = FX 0.5; $cy = (FY 0.5) + 0.6
      for ($i = 0; $i -lt 8; $i++) {
        $a = $i * [Math]::PI / 4; $dx = [Math]::Cos($a); $dy = [Math]::Sin($a)
        Spike $g ($cx + $dx * ($s * 0.28)) ($cy + $dy * ($s * 0.24)) ($cx + $dx * ($s * 0.5 + 2.4)) ($cy + $dy * ($s * 0.44 + 2.6)) 2.3 'aura'
        Px $g ($cx + $dx * ($s * 0.5 + 1.8)) ($cy + $dy * ($s * 0.44 + 2)) 'aurac'
      }
      Fist $g $true $true
    }
    default { throw "no shape for $($f.n)" }
  }

  $bmp = Finish $g $pal (Hex (Mix $m ([System.Drawing.Color]::Black) 0.6)) $flat
  SavePng $bmp (Join-Path $fistDir ($f.n + "_Punch.png"))
  $made += @{N=$f.n;B=$bmp;F=1}
  Write-Host ("  {0,-22} {1}x{2}" -f $f.n,$bmp.Width,$bmp.Height)
}
# THE GANCHO (2026-09-16): the Peleador's Remate is a huge fist thrown at the cursor
# (Content/Projectiles/FighterRemateProjectile). Twice the size of any punch, the Fighter's
# orange with gold knuckles and a rim of sparks; drawn knuckles-up, the projectile turns it
# along its flight. Written beside the projectile, not beside a weapon.
$s = 22; $ox = 1; $oy = 1
$g = NewGrid 24 24
$m = C 'D8843A'
$pal = @{
  ki=(Tone 'D8843A' 0.3 0.3); line=(Hex (Mix $m ([System.Drawing.Color]::Black) 0.45)); knuckle='FFE070'; spark='FFF0A0'
}
Fist $g $true $true
foreach ($p in @(@(0.06,0.3),@(0.94,0.3),@(0.02,0.55),@(0.98,0.55),@(0.5,0.02),@(0.28,0.06),@(0.72,0.06))) { Px $g (FX $p[0]) (FY $p[1]) 'spark' }
$bmp = Finish $g $pal (Hex (Mix $m ([System.Drawing.Color]::Black) 0.6)) @('knuckle','spark')
SavePng $bmp (Join-Path $repoRoot "Content\Projectiles\FighterRemateProjectile.png")
$made += @{N='Gancho (Remate)';B=$bmp;F=1}
Write-Host ("  {0,-22} {1}x{2}" -f 'FighterRemateProjectile',$bmp.Width,$bmp.Height)

Montage $made (Join-Path $env:TEMP "eternia_punches_preview.png") 5 7
Write-Host ("{0} punch sprites (preview: {1}\eternia_punches_preview.png)" -f $made.Count,$env:TEMP)
