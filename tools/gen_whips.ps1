$ErrorActionPreference="Stop"
. (Join-Path $PSScriptRoot "sprite-kit.ps1")

# tools/gen_whips.ps1 -- the 19 whip projectile sheets and the three promotion whips' icons.
# (2026-12-13, D-065: the Revenite and Nullsteel Lashes swung the Training Whip's lash, and the
# Beastcaller Whip, the Fusion Lash and the Circuit Lash their promotion whip's; each has its own
# sheet now, the last five rows of the table.)
#
# The whips were drawn as a plain coloured line (MagicPixel) between the control points.
# Measured off the vanilla whip projectiles (Projectile_847/848/912-914 decoded from XNB):
# a 22x140 sheet, five frames of 28 stacked -- handle, three lash segments, tip -- with the
# lash running DOWN the sheet; the draw code rotates each frame along the whip. Same layout
# here, 11x14 art px per frame at 2x2: frame 0 the handle (pommel up, the hand 4 art px from
# the top), frames 1-3 the lash from thick to thin, frame 4 the business end.
#
# The three promotion whips (BeastWhip, FusionWhip, TechWhip) had no icon of their own (they
# borrowed the Summoner Soul); they get a coiled-whip icon at 20x20 art.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_whips.ps1

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath)
$proj = Join-Path $repoRoot "Content\Projectiles\Summoner"
$promo = Join-Path $repoRoot "Content\Items\Weapons\Promotion"

# lash: rope (twisted), leather (braid), vine (leafy), sinew (fleshy), chain (links), hide (fur
# tufts), plates (bone plates), energy (glowing beads), cable (banded with lights)
# tip: knot, popper, thorn, fang, spike, claw, tooth, jaw, crystal, blade, node, emitter, bloom
# grip: wood, leather, bone, metal, rune, tech, skull
$whips = @(
 @{ n='TrainingWhipProjectile'; lash='rope';    tip='knot';    grip='wood';    lc='9070B8'; hc='8A6A48'; ac='C0A0E8'; outline='2A1E3A' },
 @{ n='LeatherWhipProjectile';  lash='leather'; tip='popper';  grip='leather'; lc='A85E2C'; hc='5A3018'; ac='C08048'; outline='2A180C' },
 @{ n='ThornWhipProjectile';    lash='vine';    tip='thorn';   grip='wood';    lc='6B8E23'; hc='6A4A2A'; ac='B0D050'; outline='16240A' },
 @{ n='BloodfangWhipProjectile';lash='sinew';   tip='fang';    grip='bone';    lc='B01830'; hc='E0D8C0'; ac='FF6070'; outline='300810' },
 @{ n='MoltenWhipProjectile';   lash='chain';   tip='spike';   grip='metal';   lc='6A3A2A'; hc='4A3A3A'; ac='FF8020'; outline='1E0A06' },
 @{ n='BeastWhipProjectile';    lash='hide';    tip='claw';    grip='bone';    lc='C89860'; hc='E8E0C8'; ac='F0E0C0'; outline='2E1E0C' },
 @{ n='FeralWhipProjectile';    lash='hide';    tip='tooth';   grip='leather'; lc='D07828'; hc='6A3A1A'; ac='F8F0E0'; outline='2E160A' },
 @{ n='SavageWhipProjectile';   lash='plates';  tip='jaw';     grip='bone';    lc='C86A20'; hc='E8E0C8'; ac='F8F0E0'; outline='2A1408' },
 @{ n='AlphaWhipProjectile';    lash='plates';  tip='claw';    grip='skull';   lc='E89030'; hc='F0E8D0'; ac='FFD060'; outline='2E180A' },
 @{ n='FusionWhipProjectile';   lash='energy';  tip='crystal'; grip='rune';    lc='8AA0D0'; hc='4A5A80'; ac='E0F0FF'; outline='16203A' },
 @{ n='LegionWhipProjectile';   lash='energy';  tip='blade';   grip='rune';    lc='B090FF'; hc='4A3A80'; ac='F0E0FF'; outline='1E1440' },
 @{ n='TechWhipProjectile';     lash='cable';   tip='node';    grip='tech';    lc='5A6470'; hc='3A424C'; ac='40E0FF'; outline='121820' },
 @{ n='OmegaWhipProjectile';    lash='cable';   tip='emitter'; grip='tech';    lc='2E2E38'; hc='E0B040'; ac='78E6FF'; outline='0E0E14' },
 # the Wildmend Lash (2026-12-07, D-053 step 3): the tamer whip that heals -- a living vine, a pink bloom at the end
 @{ n='WildmendWhipProjectile'; lash='vine';    tip='bloom';   grip='wood';    lc='3E9E4E'; hc='6A4A2A'; ac='F4A6C0'; outline='102A14' },
 # D-065: whips of their own for the five that shared one
 @{ n='ReveniteLashProjectile';    lash='chain';   tip='spike';   grip='metal';   lc='2E6A44'; hc='3A4A40'; ac='E65050'; outline='0C1410' },
 @{ n='NullsteelLashProjectile';   lash='plates';  tip='blade';   grip='metal';   lc='4A3670'; hc='2A1E40'; ac='B060FF'; outline='0C0814' },
 @{ n='BeastcallerWhipProjectile'; lash='leather'; tip='claw';    grip='bone';    lc='8A6A3A'; hc='E8E0C8'; ac='7CD060'; outline='22180A' },
 @{ n='FusionLashProjectile';      lash='energy';  tip='spike';   grip='rune';    lc='60C8C0'; hc='2A4A5A'; ac='E0FFF8'; outline='0E2026' },
 @{ n='CircuitLashProjectile';     lash='cable';   tip='spike';   grip='tech';    lc='3A5A44'; hc='2E3A34'; ac='60FF90'; outline='0E1810' }
)

function WhipPal($d){
  return @{ lash=(Tone $d.lc); dark=(Hex (Mix (C $d.lc) ([System.Drawing.Color]::Black) 0.45)); grip=(Tone $d.hc); acc=$d.ac; glow=$d.ac; leaf=(Tone '5A9A30'); white='F4F0E8'; band=(Hex (Mix (C $d.hc) ([System.Drawing.Color]::Black) 0.35)) }
}

# ---- frame 0: the handle. Pommel at the top, the hand at y=4, the lash leaving the bottom.
function DrawGrip($g,$d){
  switch ($d.grip) {
    'wood'    { Box $g 3.5 0 7.4 1.4 'grip'; Seg $g 5.5 1.5 5.5 12 3.0 'grip'; foreach ($y in @(4,7,10)) { Seg $g 4 $y 7 $y 0.7 'band' }; Box $g 3.5 12 7.4 13.4 'band' }
    'leather' { Box $g 3.5 0 7.4 1.4 'band'; Seg $g 5.5 1.5 5.5 12 3.0 'grip'; foreach ($y in @(3,5,7,9,11)) { Seg $g 4 $y 7 ($y+0.8) 0.7 'band' }; Box $g 3.5 12 7.4 13.4 'band' }
    'bone'    { Ellipse $g 5.5 1.2 2.4 1.4 'grip'; Seg $g 5.5 2 5.5 12 2.6 'grip'; Ellipse $g 5.5 12.4 2.2 1.3 'grip'; Px $g 4.5 6 'band'; Px $g 6.5 8 'band' }
    'metal'   { Box $g 3 0 8 1.4 'band'; Seg $g 5.5 1.5 5.5 12 3.0 'grip'; foreach ($y in @(3.5,6.5,9.5)) { Seg $g 4 $y 7 $y 0.9 'band' }; Box $g 3 12 8 13.4 'band'; Px $g 5.5 12.6 'glow' }
    'rune'    { Ellipse $g 5.5 1.4 2.4 1.5 'grip'; Seg $g 5.5 2 5.5 12 2.8 'grip'; Px $g 5.5 5 'glow'; Px $g 5.5 8 'glow'; Px $g 4.5 6.5 'glow'; Px $g 6.5 6.5 'glow'; Box $g 3.5 12 7.4 13.4 'band' }
    'tech'    { Box $g 3 0 8 1.8 'band'; Seg $g 5.5 2 5.5 12 3.2 'grip'; foreach ($y in @(3,6,9)) { Seg $g 4 $y 7 $y 0.8 'band' }; Px $g 7.2 4.5 'glow'; Px $g 7.2 7.5 'glow'; Box $g 3 12 8 13.4 'band'; Px $g 5.5 13 'glow' }
    'skull'   { Ellipse $g 5.5 2 2.8 2.2 'grip'; Px $g 4.4 1.8 'dark'; Px $g 6.6 1.8 'dark'; Box $g 4.6 3.6 6.4 4.4 'grip'; Seg $g 5.5 4.5 5.5 12 2.8 'grip'; foreach ($y in @(6.5,9.5)) { Seg $g 4 $y 7 $y 0.8 'band' }; Box $g 3.5 12 7.4 13.4 'band' }
  }
}

# ---- frames 1-3: a length of lash centred on y=4, thick -> thin along the whip.
function DrawLash($g,$d,$k){
  $th = @(3.2,2.6,2.0)[$k]
  switch ($d.lash) {
    'rope'    { Seg $g 5.5 0 5.5 8 ($th+1) 'lash'; for ($y=0;$y -lt 8;$y+=2) { Px $g (4 + (($y/2) % 3)) $y 'acc'; Px $g (4 + (($y/2) % 3)) ($y+1) 'acc' } }   # a twist, in strands two pixels long
    'leather' { Seg $g 5.5 0 5.5 8 ($th+1) 'lash'; for ($y=0;$y -lt 8;$y++) { Px $g (4 + ($y % 3)) $y 'acc' } }   # a braid: light strands on the diagonal, one pixel wider so the core shows (was a flat stripe, contrast 0.24; vanilla's Projectile_841 0.55)
    'vine'    { Seg $g 5.5 0 5.5 8 ($th*0.85) 'lash'; Px $g (5.5+$th/2+0.4) 2 'leaf'; Px $g (5.5-$th/2-0.4) 5 'leaf'; if ($k -lt 2) { Px $g (5.5+$th/2+0.4) 6 'acc' } }
    'sinew'   { Seg $g 5.5 0 5.5 8 $th 'lash'; Seg $g 5.5 1 5.5 7 0.8 'dark'; Px $g (5.5+$th/2-0.3) 3 'acc' }
    'chain'   { for ($y=0.5;$y -lt 8;$y+=3) { Ellipse $g 5.5 ($y+1) ($th/2+0.3) 1.4 'lash'; Px $g 5.5 ($y+1) 'glow' } }
    'hide'    { Seg $g 5.5 0 5.5 8 $th 'lash'; Px $g (5.5-$th/2-0.5) 1.5 'dark'; Px $g (5.5+$th/2+0.4) 4.5 'dark'; Px $g (5.5-$th/2-0.5) 6.5 'dark' }
    'plates'  { Seg $g 5.5 0 5.5 8 ($th*0.8) 'lash'; for ($y=0.5;$y -lt 8;$y+=2.5) { Box $g (5.5-$th/2-0.3) $y (5.5+$th/2+0.3) ($y+1) 'grip' } }
    'energy'  { Seg $g 5.5 0 5.5 8 ($th*0.7) 'lash'; for ($y=1;$y -lt 8;$y+=3) { Ellipse $g 5.5 $y ($th/2+0.4) ($th/2+0.4) 'lash'; Px $g 5.5 $y 'glow' } }
    'cable'   { Seg $g 5.5 0 5.5 8 $th 'lash'; for ($y=1;$y -lt 8;$y+=3) { Seg $g (5.5-$th/2) $y (5.5+$th/2) $y 0.7 'band' }; Px $g 5.5 2.5 'glow'; Px $g 5.5 5.5 'glow' }
  }
}

# ---- frame 4: the tip, starting at y=0 and pointing down.
function DrawTip($g,$d){
  Seg $g 5.5 0 5.5 4 1.8 'lash'
  switch ($d.tip) {
    'knot'    { Ellipse $g 5.5 6.2 2.4 2.4 'lash'; Px $g 5.5 6.2 'dark'; Seg $g 5.5 8 5.5 10.5 1.2 'lash' }
    'popper'  { Poly $g @(4,4,7,4,7.6,11,5.5,13,3.4,11) 'lash'; Seg $g 5.5 6 5.5 11 0.6 'dark' }
    'thorn'   { Ellipse $g 5.5 5.6 2.2 1.8 'leaf'; Poly $g @(4,6.4,7,6.4,5.5,13.4) 'acc'; Px $g 3.2 4.6 'leaf'; Px $g 7.8 4.6 'leaf' }
    'fang'    { Ellipse $g 5.5 5.2 2.4 1.8 'lash'; Poly $g @(3.8,6,7.2,6,5.5,13.6) 'white'; Px $g 5.5 12.6 'acc' }
    'spike'   { Box $g 3.6 4 7.4 6.4 'grip'; Poly $g @(3.6,6.4,7.4,6.4,5.5,13.6) 'grip'; Seg $g 5.5 7 5.5 12.4 0.8 'glow' }
    'claw'    { Ellipse $g 5.5 5.4 2.4 1.8 'lash'; Poly $g @(3.4,6,6,6,7.6,10,6.2,13.6,4.8,10) 'white'; Poly $g @(6.2,6,7.8,6.4,8.6,9.6,7.4,11.8,7,9.4) 'white' }
    'tooth'   { Ellipse $g 5.5 5.4 2.4 1.8 'lash'; Poly $g @(3.8,6.2,7.2,6.2,6.4,13.6,4.6,13.6) 'white'; Poly $g @(2.6,5,4,5.4,3.4,9) 'white'; Poly $g @(8.4,5,7,5.4,7.6,9) 'white' }
    'jaw'     { Ellipse $g 5.5 6 3.2 2.4 'grip'; Poly $g @(2.6,7.4,4,7.4,3.4,11.4) 'white'; Poly $g @(4.6,7.8,6.4,7.8,5.5,13.6) 'white'; Poly $g @(7,7.4,8.4,7.4,7.6,11.4) 'white'; Px $g 4.4 5.6 'dark'; Px $g 6.6 5.6 'dark' }
    'crystal' { Poly $g @(5.5,3.6,8.2,7.4,5.5,13.6,2.8,7.4) 'lash'; Poly $g @(5.5,5.4,6.8,7.4,5.5,11,4.2,7.4) 'glow' }
    'blade'   { Poly $g @(3.6,4,7.4,4,6.6,6,7.2,13.6,5.5,12,3.8,13.6,4.4,6) 'lash'; Seg $g 5.5 6 5.5 12.4 0.7 'glow' }
    'node'    { Box $g 3.6 4 7.4 7.4 'grip'; Ellipse $g 5.5 9.6 2.6 2.6 'lash'; Ellipse $g 5.5 9.6 1.3 1.3 'glow'; Px $g 3 12 'glow'; Px $g 7 12 'glow'; Px $g 5 12 'glow'; Px $g 5 13 'glow' }   # three prongs touching the node (two floated)
    'bloom'   { Ellipse $g 5.5 5 1.5 1.2 'leaf'; foreach ($c in @(@(5.5,6.8),@(3.6,8.2),@(7.4,8.2),@(4.3,10.5),@(6.7,10.5))) { Ellipse $g $c[0] $c[1] 1.5 1.5 'acc' }; Px $g 5.5 8.8 'white' }   # five petals round a white heart, on a green sepal
    'emitter' { Box $g 3.2 4 7.8 6.4 'grip'; Poly $g @(3.2,6.4,7.8,6.4,6.8,10.4,4.2,10.4) 'grip'; Ellipse $g 5.5 9.4 1.6 1.6 'glow'; Seg $g 5.5 10.4 5.5 13.6 1.4 'glow'; Px $g 3 8 'acc'; Px $g 8 8 'acc' }
  }
}

$made=@()
# Redrawn one by one with codixel (D-069): a sprite that a design in tools/weapons writes belongs to
# gen_weapons.js and is skipped here.
$byJs = @(Get-ChildItem (Join-Path $PSScriptRoot 'weapons') -Filter *.js | % { [regex]::Matches((Get-Content -Raw $_.FullName), 'path:\s*"[^"]*/(\w+)"') | % { $_.Groups[1].Value } })
foreach ($d in $whips) {
  if ($byJs -contains $d.n) { continue }
  $pal = WhipPal $d
  $frames=@()
  for ($k=0;$k -lt 5;$k++){
    $g = NewGrid 11 14
    if ($k -eq 0) { DrawGrip $g $d } elseif ($k -eq 4) { DrawTip $g $d } else { DrawLash $g $d ($k-1) }
    $frames += ,(Finish $g $pal $d.outline @('glow'))
  }
  $sheet = Stack $frames
  SavePng $sheet (Join-Path $proj ($d.n + ".png"))
  $made += @{N=$d.n;B=$sheet;F=5}
  Write-Host ("  {0,-26} {1}x{2}" -f $d.n,$sheet.Width,$sheet.Height)
}

# ---- the three promotion whip icons: a coiled lash, the handle bottom-left, the tip loose.
$icons = @(
 @{ n='BeastWhip';  src='BeastWhipProjectile' },
 @{ n='FusionWhip'; src='FusionWhipProjectile' },
 @{ n='TechWhip';   src='TechWhipProjectile' }
)
foreach ($ic in $icons) {
  if ($byJs -contains $ic.n) { continue }   # redrawn in tools/weapons/SummonerWhips.js (D-069)
  $d = $whips | Where-Object { $_.n -eq $ic.src }
  $pal = WhipPal $d
  $g = NewGrid 20 20
  # The same coil as the other fifteen whip icons (sprite-kit.ps1's WhipCoilPath, vanilla's
  # silhouette); until 2026-12-04 a fat ring with the tip hanging off it, which read as a
  # magnifying glass. The handle and its pommel, the cord three pixels thick, the ferrule.
  $pts = WhipCoilPath
  Seg $g 2.2 17.8 6.0 14.0 2.8 'grip'
  Box $g 1 17 2.9 18.9 'band'
  for ($i=0; $i -lt $pts.Count-1; $i++) { Seg $g $pts[$i][0] $pts[$i][1] $pts[$i+1][0] $pts[$i+1][1] 3.0 'lash' }
  Box $g 6 12.6 7.6 14.2 'band'
  if ($d.grip -eq 'tech' -or $d.grip -eq 'rune') { Px $g 4 15 'glow' }
  # the lash's own detail, every other mark: fur tufts out of the loop, energy beads, cable bands
  $marks = PathMarks $pts 2.6 @(13.2,9.6)
  $k = 0
  foreach ($m in $marks) {
    if ($k % 2 -eq 0) {
      switch ($d.lash) {
        'hide'   { Px $g ($m[0]+$m[2]*1.9) ($m[1]+$m[3]*1.9) 'dark' }
        'energy' { Px $g $m[0] $m[1] 'glow' }
        'cable'  { Px $g $m[0] $m[1] 'band'; if ($k % 4 -eq 0) { Px $g ($m[0]+$m[2]) ($m[1]+$m[3]) 'glow' } }
      }
    }
    $k++
  }
  # the tip, curled back inside the top of the loop
  $tx = $pts[-1][0]; $ty = $pts[-1][1]
  switch ($d.tip) {
    'claw'    { Poly $g @(($tx-0.6),($ty-0.6),($tx+1.6),($ty+0.2),($tx-0.2),($ty+3.2)) 'white' }
    'crystal' { Poly $g @($tx,($ty-1.2),($tx+1.6),($ty+0.8),$tx,($ty+2.8),($tx-1.6),($ty+0.8)) 'lash'; Px $g $tx ($ty+0.8) 'glow' }
    'node'    { Ellipse $g $tx ($ty+0.4) 1.5 1.5 'lash'; Px $g $tx ($ty+0.4) 'glow' }
  }
  $bmp = Finish $g $pal $d.outline @('glow')
  SavePng $bmp (Join-Path $promo ($ic.n + ".png"))
  $made += @{N=$ic.n;B=$bmp;F=1}
  Write-Host ("  {0,-26} {1}x{2}" -f $ic.n,$bmp.Width,$bmp.Height)
}
Montage $made (Join-Path $env:TEMP "eternia_whips_preview.png") 3 4
Write-Host ("{0} whip sheets + icons (preview: {1}\eternia_whips_preview.png)" -f $made.Count,$env:TEMP)
