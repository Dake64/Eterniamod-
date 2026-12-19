$ErrorActionPreference="Stop"
. (Join-Path $PSScriptRoot "sprite-kit.ps1")

# tools/gen_bosses.ps1 -- Prototype-01 and Prototype-02 at Terraria's 2x2 pixel scale (D-056, D-057).
#
# THE FAILED VESSEL AND THE VESSEL REPAIRED (2026-12-11). The owner rejected the old pair
# ("siento que el sprite fue hecho por un niño"), an ancient-machine redraw ("quiero que se vea
# más fantasioso, así como se ven los del Calamity... que no parezca solo un robot, sino que
# parezca un recipiente") and then a reliquary urn (D-055, replaced). He then gave a design
# document and a reference picture for 01 ("quiero que se parezca a la de la foto"), and for 02:
# "rediseña el 02 reparado y que se vea más majestuoso".
#   Prototype-01, THE FAILED VESSEL (D-056, docs/prototype01-design.md): a tall chained prisoner
#     of dark armour under jagged bone, a broken crown, one violet star of an eye, the violet core
#     high in the chest, four chains in an X to anchors of light, violet flames all over it. Its
#     header is at Draw01.
#   Prototype-02, THE VESSEL REPAIRED (D-057, docs/prototype02-design.md): the same body rebuilt
#     and crowned -- 01's cracks mended with gold, a gold crown under a whole halo, the core sealed
#     in gold, 01's chains reforged into wings of blades, a crimson cape, an orb of light and a
#     great sword; its energy gold. Its header is at Draw02.
#
# Each part is drawn on its OWN grid and finished on its own (its own outline and its own light),
# then the parts are stacked back to front, so overlapping parts keep a line between them.
# Everything is drawn in coordinates RELATIVE TO THE SOUL (0,0), and SetT places and scales that
# layout on the canvas: the Soul sits 3 art px above the frame centre, which is where
# PrototypeBoss.DrawCore burns its glow (the centre plus (0,-6) texture px) -- plus each boss's
# 'lift' (both: 32 art px, their cores sit high in the chest), which the code knows as CoreLift.
#
# Kept from the old test's lessons: a boss is a DARK mass (mean luminance under 90, so it reads as
# a silhouette against the sky) with hot lights in it (peak over 180). The boss-bar icons are the
# heads alone (18x18 art -> 36x36), each body has a <name>_Glow sheet of its lights alone (see
# Compose), and PrototypeCore is a soft stepped glow (16x16 art -> 32x32, alpha in 2x2 blocks)
# that DrawCore scales and tints.
# PowerShell names ignore case: $Y and $y are ONE variable (a loop that used both hung this script
# for twenty minutes on 2026-12-11).
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_bosses.ps1

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath)
$dir = Join-Path $repoRoot "Content\NPCs\Bosses"
$Outline = '0F0B08'

# ---- the layout transform: relative coordinates (the Soul at 0,0) -> canvas art pixels
function SetT($art,$s){ $script:Art=$art; $script:TX=$art/2; $script:TY=$art/2-3; $script:TS=$s }
function tx($x){ $script:TX + $x*$script:TS }
function ty($y){ $script:TY + $y*$script:TS }
function NewPart { return ,(NewGrid $script:Art $script:Art) }
function rPx($g,$p,$k){ Px $g (tx $p[0]) (ty $p[1]) $k }
function rBox($g,$p,$k){ Box $g (tx $p[0]) (ty $p[1]) (tx $p[2]) (ty $p[3]) $k }
function rEll($g,$p,$k){ Ellipse $g (tx $p[0]) (ty $p[1]) ($p[2]*$script:TS) ($p[3]*$script:TS) $k }
function rSeg($g,$p,$th,$k){ $t = if ($th -le 1) { 1 } else { $th*$script:TS }; Seg $g (tx $p[0]) (ty $p[1]) (tx $p[2]) (ty $p[3]) $t $k }
function rPoly($g,$pts,$k){ $o=New-Object 'double[]' $pts.Count; for ($i=0;$i -lt $pts.Count;$i++){ $o[$i] = if ($i % 2 -eq 0) { tx $pts[$i] } else { ty $pts[$i] } }; Poly $g $o $k }
# An elliptical ring; $gap = @(fromDeg,toDeg) leaves an arc out (screen angles, -90 = straight up).
function rRing($g,$p,$th,$k,$gap=$null){
  $cx=tx $p[0]; $cy=ty $p[1]; $rx=$p[2]*$script:TS; $ry=$p[3]*$script:TS; $t=[Math]::Max(0.5,$th*$script:TS/2)
  for ($y=[Math]::Floor($cy-$ry-$t-1);$y -le [Math]::Ceiling($cy+$ry+$t+1);$y++){ for ($x=[Math]::Floor($cx-$rx-$t-1);$x -le [Math]::Ceiling($cx+$rx+$t+1);$x++){
    $dx=$x+0.5-$cx; $dy=$y+0.5-$cy
    $n=[Math]::Sqrt(($dx/$rx)*($dx/$rx)+($dy/$ry)*($dy/$ry))
    if ([Math]::Abs($n-1)*(($rx+$ry)/2) -gt $t) { continue }
    if ($gap) { $a=[Math]::Atan2($dy,$dx)*180/[Math]::PI; if ($a -ge $gap[0] -and $a -le $gap[1]) { continue } }
    Px $g $x $y $k
  } }
}
# Each part finished alone, then stacked back to front on one frame. Also returns the frame's
# GLOW MASK: only the lights ($glowKeys) still on top once every part is stacked, in their own
# colours, the rest transparent. PrototypeBoss.PreDraw adds it over the body, pulsing, with a
# soft copy a step out each way (the bloom) and along the afterimages.
function Compose($layers,$pal,$noRim,$glowKeys){
  $side = $script:Art*2
  $bmp = New-Object System.Drawing.Bitmap $side,$side
  $gr = [System.Drawing.Graphics]::FromImage($bmp)
  foreach ($L in $layers) { $b = Finish $L $pal $Outline $noRim; $gr.DrawImageUnscaled($b,0,0); $b.Dispose() }
  $gr.Dispose()
  $W = $script:Art; $top = NewGrid $W $W
  foreach ($L in $layers) { for ($y=0;$y -lt $W;$y++){ for ($x=0;$x -lt $W;$x++){ $k=$L[$x,$y]; if ($k -ne '') { $top[$x,$y]=$k } } } }
  $glow = New-Object System.Drawing.Bitmap $side,$side
  for ($y=0;$y -lt $W;$y++){ for ($x=0;$x -lt $W;$x++){
    $k=$top[$x,$y]; if (-not ($glowKeys -contains $k)) { continue }
    $c = C $pal[$k]
    $glow.SetPixel($x*2,$y*2,$c); $glow.SetPixel($x*2+1,$y*2,$c); $glow.SetPixel($x*2,$y*2+1,$c); $glow.SetPixel($x*2+1,$y*2+1,$c)
  } }
  return @($bmp,$glow)
}

# ============================== PROTOTYPE-01 ==============================
# THE FAILED VESSEL (2026-12-11, D-056): the owner's design document, then his reference picture
# ("pero quiero que se parezca a la de la foto"), which this follows. A tall, thin prisoner of
# dark armour under jagged plates of bone: a tall bone cowl with a broken crown and two swept
# horns round a black face whose one eye is a violet STAR; the violet core burning high in the
# chest; tattered violet cloth from the waist and behind the arms; long legs apart, spiked knees,
# pointed feet; big ringed shackles on both wrists, each with TWO heavy chains -- one up, one
# down -- out to the edges, where a rune of light holds them (the picture lets them leave its
# frame; in the game the frame is invisible, so they end on their anchors); more chain wrapped
# round the hips and the shins; long hooked talons; small violet flames licking off the whole
# body. The three things it never loses: the CHAINS, the BROKEN SKULL and the VIOLET CORE.
# Laid out at 1 unit = 1 art pixel (s = 1) with the core at (0,0). The core sits high in the
# body, so the layout is lifted 32 art px (the 'lift' in the sheet loop) to centre the figure in
# its frame; Prototype01.CoreLift (64 texture px) tells PreDraw where the core is.

# One flat link: an oval ring lying along (ux,uy), $a long and $b wide (half-sizes, layout units),
# its hole cut through so the sky shows in it. (PowerShell names ignore case: $cX and $x are two
# names here on purpose -- $X and $x would be one variable, and the loop would chase its bound.)
function OvalLink($g,$cx,$cy,$ux,$uy,$a,$b,$key){
  $px0=tx $cx; $py0=ty $cy; $ra=$a*$script:TS; $rb=$b*$script:TS; $ha=[Math]::Max(0.6,$ra-2); $hb=[Math]::Max(0.5,$rb-2)
  $r=[Math]::Ceiling([Math]::Max($ra,$rb))+1
  $y0=[Math]::Floor($py0-$r); $y1=[Math]::Ceiling($py0+$r); $x0=[Math]::Floor($px0-$r); $x1=[Math]::Ceiling($px0+$r)
  for ($y=$y0;$y -le $y1;$y++){ for ($x=$x0;$x -le $x1;$x++){
    $dx=$x+0.5-$px0; $dy=$y+0.5-$py0; $p=$dx*$ux+$dy*$uy; $q=-$dx*$uy+$dy*$ux
    if (($p*$p)/($ra*$ra)+($q*$q)/($rb*$rb) -gt 1) { continue }
    if (($p*$p)/($ha*$ha)+($q*$q)/($hb*$hb) -le 1) { Px $g $x $y ''; continue }
    Px $g $x $y $key
  } }
}
# Heavy chain along a curve (p0 -> p2, bending toward p1): flat oval links and edge-on links (a
# short bar through them) in turn, every $step units; $len and $wid size the flat links.
function ChainCurve($g,$p0,$p1,$p2,$step,$len,$wid,$key){
  $pts = New-Object System.Collections.ArrayList
  for ($i=0;$i -le 120;$i++){ $t=$i/120; $u=1-$t
    [void]$pts.Add(@(($u*$u*$p0[0]+2*$u*$t*$p1[0]+$t*$t*$p2[0]),($u*$u*$p0[1]+2*$u*$t*$p1[1]+$t*$t*$p2[1]))) }
  $acc=$step; $n=0
  for ($i=1;$i -lt $pts.Count;$i++){
    $dx=$pts[$i][0]-$pts[$i-1][0]; $dy=$pts[$i][1]-$pts[$i-1][1]; $d=[Math]::Sqrt($dx*$dx+$dy*$dy); $acc+=$d
    if ($acc -lt $step) { continue }
    $acc=0; if ($d -eq 0) { $d=1 }; $ux=$dx/$d; $uy=$dy/$d; $cx=$pts[$i][0]; $cy=$pts[$i][1]; $h=$len/2
    if ($n % 2 -eq 0) {
      OvalLink $g $cx $cy $ux $uy $h ($wid/2) $key
    } else {
      $e=$h*0.8
      rSeg $g @(($cx-$ux*$e),($cy-$uy*$e),($cx+$ux*$e),($cy+$uy*$e)) 3 $key
    }
    $n++
  }
}
# Where a big chain ends: a small rune-star holding it, twinkling. Painted flat, not in the glow
# sheet: the anchor stays where the containment holds it, so it must not streak in the
# afterimages when the body charges.
function Anchor($g,$x,$y,$f){
  $r = @(3,4,3,2)[$f]
  rSeg $g @($x,($y-$r),$x,($y+$r)) 1 'seal'; rSeg $g @(($x-$r),$y,($x+$r),$y) 1 'seal'
  foreach ($d in @(@(-1,-1),@(1,-1),@(-1,1),@(1,1))) { rPx $g @(($x+$d[0]),($y+$d[1])) 'seal' }
  rPx $g @($x,$y) 'sealhot'
}
# A heavy ringed shackle round a wrist: a short thick cylinder seen from the front, two dark
# grooves, and the band between them burning.
function Manacle($g,$x,$y,$w,$h,$band){
  $a=$w/2; $b=$h/2
  rPoly $g @(($x-$a+1),($y-$b), ($x+$a-1),($y-$b), ($x+$a),($y-$b+1.5), ($x+$a),($y+$b-1.5), ($x+$a-1),($y+$b), ($x-$a+1),($y+$b), ($x-$a),($y+$b-1.5), ($x-$a),($y-$b+1.5)) 'metal'
  rBox $g @(($x-$a+0.5),($y-$b+2),($x+$a-0.5),($y-$b+2)) 'shadow'
  rBox $g @(($x-$a+0.5),($y+$b-2),($x+$a-0.5),($y+$b-2)) 'shadow'
  rBox $g @(($x-$a+1),$y,($x+$a-1),$y) $band
}
# A long hand of bone hanging from a wrist: the palm, four long fingers that spread and hook
# their talons back in, and a thumb toward the body. $m = 1 for the left hand, -1 for the right.
function TalonHand($g,$px,$py,$m){
  rEll $g @($px,$py,3.6,3.2) 'bone'
  $fs = @(@(-2.6,1, -7,6, -8.2,12, -6.6,15.5), @(-1,2.2, -3.4,9, -3,15, -1.6,18.5), @(1,2.2, 1.2,9, 2,14.5, 3.4,17), @(2.6,1, 5,6, 6,10.5, 7.4,12.5))
  foreach ($q in $fs) {
    $x0=$px+$q[0]*$m; $y0=$py+$q[1]; $x1=$px+$q[2]*$m; $y1=$py+$q[3]; $x2=$px+$q[4]*$m; $y2=$py+$q[5]; $x3=$px+$q[6]*$m; $y3=$py+$q[7]
    rSeg $g @($x0,$y0,$x1,$y1) 3 'bone'; rSeg $g @($x1,$y1,$x2,$y2) 2.4 'bone'; rSeg $g @($x2,$y2,$x3,$y3) 1 'talon'
  }
  rSeg $g @(($px+3*$m),($py-1),($px+6*$m),($py+1)) 2.4 'bone'; rSeg $g @(($px+6*$m),($py+1),($px+7.5*$m),($py+4)) 1 'talon'
}
# A little violet flame licking up from (x,y): a dim outer tongue round a bright inner one; it
# flickers and leans with the frame ($i shifts its beat so the flames do not move together).
function Lick($g,$x,$y,$h,$f,$i){
  $hh = $h + @(0,1.5,-1,1)[($f+$i)%4]; $ln = @(0,1,0,-1)[($f+$i)%4]; $w = 1.2 + $h*0.22
  rPoly $g @(($x-$w),$y, ($x-$w*0.6+$ln*0.3),($y-$hh*0.45), ($x+$ln),($y-$hh), ($x+$w*0.5+$ln*0.5),($y-$hh*0.55), ($x+$w*0.3),($y-$hh*0.32), ($x+$w),$y) 'glowdim'
  rPoly $g @(($x-$w*0.5),$y, ($x+$ln*0.6),($y-$hh*0.62), ($x+$w*0.5),$y) 'glow'
}
# The one eye: a four-pointed star of light in the black face.
function StarEye($g,$x,$y,$r){
  rSeg $g @($x,($y-$r),$x,($y+$r)) 1 'glow'; rSeg $g @(($x-$r+1),$y,($x+$r-1),$y) 1 'glow'
  foreach ($d in @(@(-1,-1),@(1,-1),@(-1,1),@(1,1))) { rPx $g @(($x+$d[0]),($y+$d[1])) 'glowdim' }
  foreach ($d in @(@(0,-1),@(0,1),@(-1,0),@(1,0))) { rPx $g @(($x+$d[0]),($y+$d[1])) 'core' }
  rPx $g @($x,$y) 'hot'
}

function Draw01($layers,$f){
  $sw = @(0,1,0,-1)[$f]                 # the chains sag and the cloth sways
  $hb = @(1,0,-1,0)[$f]                 # the hands and their shackles hang a beat behind
  $hx = @(0,0.5,1,0.5)[$f]              # the head lolls
  if ($script:P3) { $hx = 0 }           # PHASE 3, UNCHAINED: it holds its head up
  $pulse = if ($f % 2 -eq 0) { 'glow' } else { 'glowdim' }
  $other = if ($f % 2 -eq 0) { 'glowdim' } else { 'glow' }

  # 1. behind everything: the four chains out to their anchors, the cloth behind the arms and
  #    beside the legs
  $back = NewPart
  if ($script:P3) {
    # PHASE 3: the chains have SNAPPED. The anchors are gone; torn lengths swing from the
    # shackles, flung up and hanging down, their broken ends still glowing.
    ChainCurve $back @(-36,(23+$hb)) @(-46,(13+$sw)) @(-53,(2+$sw*2)) 6 9 6.4 'chain'
    ChainCurve $back @(-33,(29+$hb)) @(-38,(44+$sw)) @(-36,(60+$sw*2)) 6 9 6.4 'chain'
    ChainCurve $back @(35,(23+$hb)) @(45,(13-$sw)) @(52,(2-$sw*2)) 6 9 6.4 'chain'
    ChainCurve $back @(32,(29+$hb)) @(37,(44-$sw)) @(35,(60-$sw*2)) 6 9 6.4 'chain'
    foreach ($e in @(@(-53,(2+$sw*2)),@(-36,(60+$sw*2)),@(52,(2-$sw*2)),@(35,(60-$sw*2)))) {
      rPx $back @($e[0],$e[1]) 'sealhot'; rPx $back @(($e[0]+1),($e[1]+1)) 'seal'; rPx $back @(($e[0]-1),($e[1]-1)) 'seal'
    }
  } else {
    ChainCurve $back @(-36,(23+$hb)) @(-58,(17+$sw)) @(-79,6) 6 9 6.4 'chain'
    ChainCurve $back @(-33,(29+$hb)) @(-40,(70+$sw)) @(-79,75) 6 9 6.4 'chain'
    ChainCurve $back @(35,(23+$hb)) @(57,(17-$sw)) @(78,6) 6 9 6.4 'chain'
    ChainCurve $back @(32,(29+$hb)) @(39,(70-$sw)) @(78,75) 6 9 6.4 'chain'
    Anchor $back (-79) 6 $f; Anchor $back 78 6 (($f+2)%4); Anchor $back (-79) 75 (($f+1)%4); Anchor $back 78 75 (($f+3)%4)
  }
  rPoly $back @(-16,-6, -12,-4, -13,10, -13,(26+$sw), -15,19, -17,(31+$sw), -18.5,12, -19,2) 'cloth'
  rPoly $back @(16,-6, 12,-4, 13,10, 13,(26-$sw), 15,19, 17,(31-$sw), 18.5,12, 19,2) 'cloth'
  rPoly $back @(-12,30, -7,30, -12,(56+$sw), -15,(50+$sw), -17.5,(58+$sw), -16,40) 'cloth'
  rPoly $back @(12,30, 7,30, 12,(57-$sw), 15,(51-$sw), 18.5,(59-$sw), 16,40) 'cloth'
  [void]$layers.Add($back)

  # 2. the legs: long and apart, dark armour ending in pointed feet
  $legs = NewPart
  rSeg $legs @(-5,33,-10,57) 10 'armor'; rSeg $legs @(-10,57,-18,93) 8 'armor'
  rPoly $legs @(-23,91, -14,91, -15,98, -20,105, -27,113, -25,103, -26,97) 'armor'
  rSeg $legs @(6,33,12,59) 10 'armor'; rSeg $legs @(12,59,20,94) 8 'armor'
  rPoly $legs @(15,92, 24,92, 26,97, 30,113, 24,105, 19,99) 'armor'
  [void]$layers.Add($legs)

  # 3. the bone over the legs: thigh plates, spiked knees, shin shards, a spike down each foot
  $lp = NewPart
  rPoly $lp @(-6,36, -11,36, -14,50, -11,55, -7,49) 'bone'
  rPoly $lp @(7,36, 12,36, 15,51, 12,56, 8,50) 'bone'
  rPoly $lp @(-6,53, -13,52, -20.5,56, -14,62, -7,61) 'bone'
  rPoly $lp @(8,55, 15,54, 22.5,58, 16,64, 9,63) 'bone'
  rPoly $lp @(-10,64, -16,63, -19.5,69.5, -17,78, -12,78) 'bone'
  rPoly $lp @(-14,80, -20,79, -23.5,85.5, -21,92, -16,92) 'bone'
  rPoly $lp @(12,66, 18,65, 21.5,71.5, 19,80, 14,80) 'bone'
  rPoly $lp @(16,82, 22,81, 25.5,87.5, 23,94, 18,94) 'bone'
  rPoly $lp @(-20,97, -24,97, -27,111, -22,103) 'bone'
  rPoly $lp @(20,97, 24,97, 29,111, 24,104) 'bone'
  if ($script:P3) {
    rSeg $lp @(-9,39,-11,48) 1 'glow'; rSeg $lp @(10,40,12,50) 1 'glowdim'
    rSeg $lp @(-14,66,-17,75) 1 'glowdim'; rSeg $lp @(17,68,19,77) 1 'glow'
  }
  [void]$layers.Add($lp)

  # 4. chain wrapped round the shins (snapped off in phase 3)
  if (-not $script:P3) {
    $coil = NewPart
    ChainCurve $coil @(-21,67) @(-14.5,72) @(-8,68) 5 6.5 5 'chain'
    ChainCurve $coil @(12,80) @(18,85) @(25,81) 5 6.5 5 'chain'
    [void]$layers.Add($coil)
  }

  # 5. the body: dark armour from the shoulders to the hips, open over the core
  $torso = NewPart
  rBox $torso @(-2,-12,2,-7) 'armor'
  rPoly $torso @(-11,-7, 11,-7, 12.5,2, 9.5,10, 7,14, 6.5,22, 11,23, 14,30, 10.5,36, -10.5,36, -14,30, -11,23, -6.5,22, -7,14, -9.5,10, -12.5,2) 'armor'
  rEll $torso @(0,0,4.6,4.6) 'shadow'
  [void]$layers.Add($torso)

  # 6. the bone plates over it, and the core: a star of light in the open chest, with cracks of
  #    light running out of it (one up the neck to the skull)
  $chest = NewPart
  rPoly $chest @(-12,-6, -4,-8, -3,-5, -5.5,1.5, -10,5, -13,1.5) 'bone'
  rPoly $chest @(12,-6, 4,-8, 3,-5, 5.5,1.5, 10,5, 13,1.5) 'bone'
  rPoly $chest @(-12,5, -4.5,5.5, -4,8.5, -10.5,10) 'bone'
  rPoly $chest @(12,5, 4.5,5.5, 4,8.5, 10.5,10) 'bone'
  foreach ($y in 11,15,19) { $w = if ($y -eq 19) { 4.5 } else { 5.5 }
    rPoly $chest @((-$w),$y, 0,($y+1.5), $w,$y, ($w-1),($y+2.6), 0,($y+4), (1-$w),($y+2.6)) 'bone' }
  rPoly $chest @(-15,24, -9,23, -9.5,33, -16,32, -18.5,28) 'bone'
  rPoly $chest @(15,24, 9,23, 9.5,33, 16,32, 18.5,28) 'bone'
  rSeg $chest @(0,-4,0,4) 1 'core'; rSeg $chest @(-4,0,4,0) 1 'core'
  rPoly $chest @(0,-2.6, 2.6,0, 0,2.6, -2.6,0) 'hot'
  foreach ($d in @(@(-2,-2),@(2,-2),@(-2,2),@(2,2))) { rPx $chest @($d[0],$d[1]) 'glow' }
  rSeg $chest @(0,-5,0,-11) 1 $pulse
  rSeg $chest @(4,3,7.5,6) 1 $other; rSeg $chest @(-4,-3,-7.5,-5.5) 1 'glowdim'
  if ($script:P3) {
    rSeg $chest @(-7.5,-5.5,-11,-2) 1 'glow'; rSeg $chest @(7.5,6,11,9) 1 'glow'
    rSeg $chest @(4,-3,9,-5) 1 $pulse; rSeg $chest @(-4,3,-8,7.5) 1 $other
    rSeg $chest @(0,12,0,22) 1 'glowdim'; rSeg $chest @(-12,26,-15,30) 1 'glow'; rSeg $chest @(12,26,15,30) 1 'glowdim'
  }
  [void]$layers.Add($chest)

  # 7. the tattered cloth hanging in front, and the chain looped twice round the hips over it
  $cloth = NewPart
  rPoly $cloth @(-7,26, 7,26, 8.5,38, 10,52, 11,(62+$sw), 8.5,57, 6.5,(66+$sw), 4,58.5, 1.5,(68+$sw), -1,59, -4,(66-$sw), -6.5,58, -9,(63-$sw), -10.5,54, -8.5,38) 'cloth'
  rSeg $cloth @(-3,31,-4,56) 1 'fold'; rSeg $cloth @(3.5,31,4.5,55) 1 'fold'
  [void]$layers.Add($cloth)
  $belt = NewPart
  ChainCurve $belt @(-14,24) @(0,31) @(14,24) 4.5 5 4 'chain'
  if (-not $script:P3) { ChainCurve $belt @(-15,28.5) @(0,36.5) @(15,28.5) 4.5 5 4 'chain' }
  [void]$layers.Add($belt)

  # 8. the long arms (dark, under bone shards, a spike at each elbow) and the jagged pauldrons
  $arms = NewPart
  rSeg $arms @(-16,-4,-23,10) 8 'armor'; rSeg $arms @(-23,10,-29.5,22) 7 'armor'
  rSeg $arms @(16,-4,22,11) 8 'armor'; rSeg $arms @(22,11,28.5,22) 7 'armor'
  [void]$layers.Add($arms)
  $ap = NewPart
  rPoly $ap @(-15,-2, -21,-2, -25,8, -21,10) 'bone'
  rPoly $ap @(-21,7, -32,3.5, -25,14) 'bone'
  rPoly $ap @(-23,13, -28.5,12, -32.5,20, -27,22) 'bone'
  rPoly $ap @(15,-2, 21,-2, 24.5,8.5, 20.5,10.5) 'bone'
  rPoly $ap @(20.5,8, 31.5,4.5, 24.5,15.5) 'bone'
  rPoly $ap @(22.5,14, 28,13, 32,20, 26.5,22) 'bone'
  [void]$layers.Add($ap)
  $pa = NewPart
  rPoly $pa @(-8,-8, -14,-11, -18,-19, -20.5,-11, -28.5,-13.5, -24,-5, -29,1.5, -20,-0.5, -14,-2.5) 'bone'
  rPoly $pa @(8,-8, 14,-11.5, 19,-20, 21.5,-11, 28,-14, 24,-4.5, 29,2, 20,-0.5, 14,-2.5) 'bone'
  rSeg $pa @(-17,-8,-21,-4) 1 'etch'; rSeg $pa @(17,-8,21,-4) 1 'etch'
  rSeg $pa @(-12,-5,-17,-7) 1 $other
  if ($script:P3) { rSeg $pa @(-19,-15,-23,-8) 1 'glow'; rSeg $pa @(18,-16,22,-8) 1 'glow'; rSeg $pa @(12,-5,17,-7) 1 $pulse }
  [void]$layers.Add($pa)

  # 9. the head: two horns swept up and out, a tall cowl of bone round a black face, its crown
  #    broken open from inside, and the one star of an eye; it lolls a little
  $head = NewPart
  rPoly $head @((-5+$hx),-25, (-9+$hx),-31, (-13+$hx),-35, (-16.5+$hx),-41, (-13.5+$hx),-31, (-9.5+$hx),-22) 'bone'
  rPoly $head @((5+$hx),-26, (9+$hx),-32, (12.5+$hx),-36, (15.5+$hx),-42, (13.5+$hx),-31.5, (9.5+$hx),-22) 'bone'
  rPoly $head @((-9+$hx),-29, (-7+$hx),-35, (-4.5+$hx),-39.5, (-2.5+$hx),-33, (2.5+$hx),-33, (4.5+$hx),-39, (7+$hx),-34.5, (9+$hx),-29, (9+$hx),-22, (6+$hx),-15, (2+$hx),-10.5, (0+$hx),-9.5, (-2+$hx),-10.5, (-6+$hx),-15, (-9+$hx),-22) 'bone'
  rPoly $head @((-5.5+$hx),-27, (5.5+$hx),-27, (5.5+$hx),-21, (3.5+$hx),-15.5, (0+$hx),-12.5, (-3.5+$hx),-15.5, (-5.5+$hx),-21) 'shadow'
  rPoly $head @((-2+$hx),-32.5, (2+$hx),-32.5, (0.8+$hx),-28.5, (-0.8+$hx),-28.5) 'shadow'
  StarEye $head (0+$hx) (-21) ((@(4,5,4,3)[$f]) + $(if ($script:P3) { 1 } else { 0 }))
  if ($script:P3) { rSeg $head @(-6,-35,-4,-29) 1 'glow'; rSeg $head @(5,-34,7,-28) 1 'glowdim'; rSeg $head @(-8,-24,-6,-17) 1 $other }
  rSeg $head @((-7+$hx),-28,(-5.5+$hx),-24) 1 'etch'; rSeg $head @((7.5+$hx),-27,(8+$hx),-23) 1 'etch'
  rSeg $head @((-0.5+$hx),-30,(-3+$hx),-27.5) 1 $pulse
  [void]$layers.Add($head)

  # 10. the hands, and over them the shackles fused round the wrists
  $hands = NewPart
  TalonHand $hands (-32) (33+$hb) 1
  TalonHand $hands 31 (33+$hb) (-1)
  [void]$layers.Add($hands)
  $cuffs = NewPart
  Manacle $cuffs (-31) (25+$hb) 12 9 $pulse
  Manacle $cuffs 30 (25+$hb) 12 9 $other
  [void]$layers.Add($cuffs)

  # 11. in front: the flames licking off the whole body, and flecks of energy drifting up
  $fire = NewPart
  $spots = @(@(0,-32,11),@(-4.5,-37,6),@(5,-36.5,7),@(-11,-26,6),@(11,-29,5),@(-20,-17,7),@(21,-18,6),@(-27,-3,5),@(28,-1,5),@(-29,11,4),@(30,13,4),@(-37,21,6),@(37,21,6),@(-17,30,5),@(17,29,5),@(-19,60,6),@(21,70,6),@(-23,83,5),@(25,87,5),@(-11,98,5),@(14,102,5))
  $grow = if ($script:P3) { 1.3 } else { 1 }
  $i=0; foreach ($s in $spots) { Lick $fire $s[0] $s[1] ($s[2]*$grow) $f $i; $i++ }
  $flecks = @(@(-8,-42),@(9,-43),@(-18,-31),@(20,-24),@(-31,-18),@(32,-6),@(-36,6),@(37,10),@(-45,30),@(46,34),@(-25,46),@(28,50),@(-29,72),@(31,66),@(-6,106),@(8,92))
  $k=0
  foreach ($p in $flecks) {
    $y = $p[1] - (($f + $k) % 4); $key = if ($k % 3 -eq 0) { 'glow' } else { 'glowdim' }
    rPx $fire @($p[0],$y) $key; rPx $fire @($p[0],($y-1)) $key; $k++
  }
  [void]$layers.Add($fire)
}

# ============================== PROTOTYPE-01 AS A WARRIOR ==============================
# THE VESSEL OF THE BLADE (D-070, 2026-12-18; docs/prototype01-forms.md). Woken by a Warrior, the
# vessel copies it (the owner: "que se sienta que son 4 bosses en 1"): the same broken skull, star
# eye and violet core (D-056: it never loses them, nor its chains), but standing as a knight -- a
# closed breastplate of bone round the core, a huge layered pauldron on its off shoulder, a
# chain-wrapped gauntlet for a fist, a skirt of bone plates over violet cloth, legs planted wide,
# a ragged violet cape, and its chains worn as a MANTLE down its back. It holds its head up.
# Its SWORD ARM is not in this sheet: the forward arm (layout x < 0) is drawn by the game, turned
# from the shoulder by every cut (Prototype01_WarriorArm and _WarriorBlade, below the sheet loop;
# PrototypeWarriorForm). The sheet keeps only the shoulder it turns from, at (-17,-4).
# PHASE 3: the mantle SNAPS (torn lengths swing from the shoulders, their ends glowing), the cape
# is torn short, the pauldron cracks open with light, the flames grow.
function Draw01Warrior($layers,$f){
  $sw = @(0,1,0,-1)[$f]                 # the cape and the hanging chain sway
  $pulse = if ($f % 2 -eq 0) { 'glow' } else { 'glowdim' }
  $other = if ($f % 2 -eq 0) { 'glowdim' } else { 'glow' }

  # 1. behind everything: the cape and the chain mantle down the back
  $back = NewPart
  if ($script:P3) {
    rPoly $back @(-15,-8, 15,-8, 22,18, 25,(40+$sw), 20,(35+$sw), 17,(52+$sw), 11,(41+$sw), 6,(56+$sw), 0,44, -6,(55-$sw), -11,(42-$sw), -17,(51-$sw), -21,(36-$sw), -25,(41-$sw), -22,18) 'cloth'
    rSeg $back @(-12,8,-16,40) 1 'fold'; rSeg $back @(12,8,16,40) 1 'fold'
  } else {
    rPoly $back @(-15,-8, 15,-8, 23,22, 28,(70+$sw), 23,(63+$sw), 20,(80+$sw), 14,(71+$sw), 8,(86+$sw), 2,(75+$sw), -4,(87-$sw), -10,(73-$sw), -16,(83-$sw), -21,(65-$sw), -26,(73-$sw), -23,22) 'cloth'
    rSeg $back @(-12,8,-18,62) 1 'fold'; rSeg $back @(12,8,19,64) 1 'fold'; rSeg $back @(-3,30,-4,80) 1 'fold'
  }
  [void]$layers.Add($back)
  $mantle = NewPart
  if ($script:P3) {
    ChainCurve $mantle @(-13,-9) @(-25,4) @(-28,(22+$sw)) 6 8 5.6 'chain'
    ChainCurve $mantle @(13,-9) @(25,6) @(30,(18-$sw)) 6 8 5.6 'chain'
    foreach ($e in @(@(-28,(22+$sw)),@(30,(18-$sw)))) {
      rPx $mantle @($e[0],$e[1]) 'sealhot'; rPx $mantle @(($e[0]+1),($e[1]+1)) 'seal'; rPx $mantle @(($e[0]-1),($e[1]-1)) 'seal'
    }
  } else {
    ChainCurve $mantle @(-13,-9) @(-27,22) @(-21,(66+$sw)) 6 8 5.6 'chain'
    ChainCurve $mantle @(13,-9) @(28,24) @(22,(68-$sw)) 6 8 5.6 'chain'
  }
  [void]$layers.Add($mantle)

  # 2. the legs: planted wide, heavy armour down to pointed sabatons
  $legs = NewPart
  rSeg $legs @(-6,32,-14,58) 11 'armor'; rSeg $legs @(-14,58,-21,94) 9 'armor'
  rPoly $legs @(-27,91, -15,91, -15,99, -18,105, -31,112, -29,104, -30,97) 'armor'
  rSeg $legs @(6,32,14,58) 11 'armor'; rSeg $legs @(14,58,22,94) 9 'armor'
  rPoly $legs @(16,91, 27,91, 30,97, 32,112, 22,105, 18,99) 'armor'
  [void]$layers.Add($legs)

  # 3. the bone over the legs: thigh plates, round knee cops with a spike, long greaves, toe caps
  $lp = NewPart
  rPoly $lp @(-5,35, -12,35, -16,50, -13,55, -7,49) 'bone'
  rPoly $lp @(7,35, 13,35, 17,51, 14,56, 8,50) 'bone'
  rPoly $lp @(-9,54, -16,52, -25,55, -17,58, -20,64, -12,63) 'bone'
  rPoly $lp @(10,55, 17,53, 26,56, 18,59, 21,65, 13,64) 'bone'
  rPoly $lp @(-13,66, -19,65, -23,80, -21,92, -16,92, -15,80) 'bone'
  rPoly $lp @(15,67, 21,66, 25,81, 24,93, 19,93, 17,81) 'bone'
  rPoly $lp @(-22,97, -26,97, -31,111, -24,104) 'bone'
  rPoly $lp @(21,97, 25,97, 31,111, 25,105) 'bone'
  rSeg $lp @(-18,68,-20,88) 1 'etch'; rSeg $lp @(20,69,22,89) 1 'etch'
  rSeg $lp @(-14,56,-19,57) 1 'etch'; rSeg $lp @(15,57,20,58) 1 'etch'
  if ($script:P3) {
    rSeg $lp @(-9,39,-12,48) 1 'glow'; rSeg $lp @(11,40,13,50) 1 'glowdim'
    rSeg $lp @(-17,70,-19,84) 1 'glowdim'; rSeg $lp @(19,71,21,85) 1 'glow'
  }
  [void]$layers.Add($lp)

  # 4. the skirt: violet cloth from the hips, and over it plates of bone like a knight's tassets
  $skirt = NewPart
  rPoly $skirt @(-13,26, 13,26, 15,40, 14,(53+$sw), 10,(47+$sw), 5,(55+$sw), 1,48, -3,(55-$sw), -7,(48-$sw), -11,(54-$sw), -15,40) 'cloth'
  rSeg $skirt @(-9,34,-11,50) 1 'fold'; rSeg $skirt @(9,34,11,49) 1 'fold'
  [void]$layers.Add($skirt)
  $tas = NewPart
  rPoly $tas @(-14,28, -6,28, -6,40, -10,46, -15,40) 'bone'
  rPoly $tas @(14,28, 6,28, 6,40, 10,46, 15,40) 'bone'
  rPoly $tas @(-5,29, 5,29, 5,41, 0,48, -5,41) 'bone'
  rSeg $tas @(-10,31,-10,41) 1 'etch'; rSeg $tas @(10,31,10,41) 1 'etch'; rSeg $tas @(0,32,0,44) 1 'etch'
  if ($script:P3) { rSeg $tas @(-12,33,-8,38) 1 $pulse; rSeg $tas @(2,34,-1,40) 1 'glowdim' }
  [void]$layers.Add($tas)

  # 5. the body: armour from the collar to the hips, broad at the shoulders
  $torso = NewPart
  rBox $torso @(-3,-12,3,-7) 'armor'
  rPoly $torso @(-15,-8, 15,-8, 16,2, 12,12, 9,18, 10,24, 13,28, -13,28, -10,24, -9,18, -12,12, -16,2) 'armor'
  rEll $torso @(0,0,4.6,4.6) 'shadow'
  [void]$layers.Add($torso)

  # 6. the breastplate: two bone plates closed round the core, a bone gorget, three bands down the
  #    belly; the core a star of light in its window, cracks of light running out of it
  $chest = NewPart
  rPoly $chest @(-14,-7, -3,-9, -3,-5, -5.5,0, -4,5, -9,9, -14,6, -15.5,0) 'bone'
  rPoly $chest @(14,-7, 3,-9, 3,-5, 5.5,0, 4,5, 9,9, 14,6, 15.5,0) 'bone'
  rPoly $chest @(-6,-12, 6,-12, 7.5,-8.5, 0,-6.5, -7.5,-8.5) 'bone'
  foreach ($y in 10,14.5,19) { $w = if ($y -eq 19) { 5.5 } else { 6.5 }
    rPoly $chest @((-$w),$y, 0,($y+1.5), $w,$y, ($w-1),($y+2.6), 0,($y+4), (1-$w),($y+2.6)) 'bone' }
  rSeg $chest @(-12,-4,-6,-6) 1 'etch'; rSeg $chest @(12,-4,6,-6) 1 'etch'
  rSeg $chest @(-13,2,-9,6) 1 'etch'; rSeg $chest @(13,2,9,6) 1 'etch'
  rSeg $chest @(0,-4,0,4) 1 'core'; rSeg $chest @(-4,0,4,0) 1 'core'
  rPoly $chest @(0,-2.6, 2.6,0, 0,2.6, -2.6,0) 'hot'
  foreach ($d in @(@(-2,-2),@(2,-2),@(-2,2),@(2,2))) { rPx $chest @($d[0],$d[1]) 'glow' }
  rSeg $chest @(0,-5,0,-10) 1 $pulse
  rSeg $chest @(-4,-3,-8,-6) 1 'glowdim'; rSeg $chest @(4,3,7,7) 1 $other
  if ($script:P3) {
    rSeg $chest @(-8,-6,-12,-2) 1 'glow'; rSeg $chest @(7,7,11,8) 1 'glow'
    rSeg $chest @(4,-3,9,-5) 1 $pulse; rSeg $chest @(-4,3,-8,7) 1 $other
    rSeg $chest @(0,12,0,22) 1 'glowdim'
  }
  [void]$layers.Add($chest)

  # 7. the chain looped round the hips over the tassets (one loop left in phase 3)
  $belt = NewPart
  ChainCurve $belt @(-14,26) @(0,32) @(14,26) 4.5 5 4 'chain'
  if (-not $script:P3) { ChainCurve $belt @(-14,29.5) @(0,36) @(14,29.5) 4.5 5 4 'chain' }
  [void]$layers.Add($belt)

  # 8. the off arm, hanging: dark armour, a bone vambrace, a heavy gauntlet for a fist with chain
  #    wrapped round the forearm and a length of it hanging from the fist
  $arm = NewPart
  rSeg $arm @(17,-4,24,10) 9 'armor'; rSeg $arm @(24,10,28,24) 8 'armor'
  [void]$layers.Add($arm)
  $gaunt = NewPart
  rPoly $gaunt @(21,11, 27,9, 31,21, 26,24) 'bone'
  rPoly $gaunt @(22,24, 32,22, 35,28, 34,35, 25,37, 21,31) 'bone'
  rSeg $gaunt @(24,34,33,32) 1 'etch'; rSeg $gaunt @(26,30,33,28.5) 1 'etch'
  if ($script:P3) { rSeg $gaunt @(25,13,28,20) 1 'glow' }
  [void]$layers.Add($gaunt)
  $wrap = NewPart
  ChainCurve $wrap @(20,13) @(26,16) @(31,12) 4 5 4 'chain'
  ChainCurve $wrap @(21,18) @(27,21) @(32,17) 4 5 4 'chain'
  ChainCurve $wrap @(31,30) @(37,(42+$sw)) @(34,(54+$sw*2)) 5 6 4.6 'chain'
  [void]$layers.Add($wrap)

  # 9. the pauldrons: on the off shoulder three plates of bone layered down the arm under a horn;
  #    on the sword shoulder a low cap the arm turns under
  $pa = NewPart
  rPoly $pa @(9,-9, 18,-14, 27,-12, 33,-4, 31,4, 24,2, 16,-2) 'bone'
  rPoly $pa @(17,-1, 25,1, 32,5, 33,11, 26,10, 19,5) 'bone'
  rPoly $pa @(19,6, 27,9, 33,13, 31,18, 24,15) 'bone'
  rPoly $pa @(19,-12, 23,-23, 26,-13) 'bone'
  rPoly $pa @(-9,-9, -16,-12, -22,-9, -23,-2, -18,0, -12,-3) 'bone'
  rSeg $pa @(15,-8,27,-6) 1 'etch'; rSeg $pa @(21,3,30,7) 1 'etch'; rSeg $pa @(-12,-7,-19,-6) 1 'etch'
  rSeg $pa @(24,-9,28,-5) 1 $other
  if ($script:P3) { rSeg $pa @(18,-11,24,-2) 1 'glow'; rSeg $pa @(27,2,30,10) 1 $pulse; rSeg $pa @(-15,-10,-19,-4) 1 'glowdim' }
  [void]$layers.Add($pa)

  # 10. the head: 01's horns, broken bone crown and black face round the star of its eye -- held up
  $head = NewPart
  rPoly $head @(-5,-25, -9,-31, -13,-35, -16.5,-41, -13.5,-31, -9.5,-22) 'bone'
  rPoly $head @(5,-26, 9,-32, 12.5,-36, 15.5,-42, 13.5,-31.5, 9.5,-22) 'bone'
  rPoly $head @(-9,-29, -7,-35, -4.5,-39.5, -2.5,-33, 2.5,-33, 4.5,-39, 7,-34.5, 9,-29, 9,-22, 6,-15, 2,-10.5, 0,-9.5, -2,-10.5, -6,-15, -9,-22) 'bone'
  rPoly $head @(-5.5,-27, 5.5,-27, 5.5,-21, 3.5,-15.5, 0,-12.5, -3.5,-15.5, -5.5,-21) 'shadow'
  rPoly $head @(-2,-32.5, 2,-32.5, 0.8,-28.5, -0.8,-28.5) 'shadow'
  StarEye $head 0 (-21) ((@(4,5,4,3)[$f]) + $(if ($script:P3) { 1 } else { 0 }))
  if ($script:P3) { rSeg $head @(-6,-35,-4,-29) 1 'glow'; rSeg $head @(5,-34,7,-28) 1 'glowdim' }
  rSeg $head @(-7,-28,-5.5,-24) 1 'etch'; rSeg $head @(7.5,-27,8,-23) 1 'etch'
  rSeg $head @(-0.5,-30,-3,-27.5) 1 $pulse
  [void]$layers.Add($head)

  # 11. in front: the flames licking off it, and flecks of energy drifting up
  $fire = NewPart
  $spots = @(@(0,-32,11),@(-4.5,-37,6),@(5,-36.5,7),@(-11,-26,6),@(11,-29,5),@(23,-23,7),@(32,-5,5),@(-21,-11,6),@(35,26,5),@(-16,5,4),@(-15,30,5),@(15,30,5),@(-24,54,6),@(26,55,6),@(-23,82,5),@(26,84,5),@(-13,100,4),@(16,101,4))
  $grow = if ($script:P3) { 1.3 } else { 1 }
  $i=0; foreach ($s in $spots) { Lick $fire $s[0] $s[1] ($s[2]*$grow) $f $i; $i++ }
  $flecks = @(@(-8,-42),@(9,-43),@(-18,-31),@(24,-30),@(-30,-14),@(36,-8),@(-34,8),@(39,14),@(-36,32),@(42,40),@(-28,48),@(32,50),@(-31,74),@(33,70),@(-6,106),@(8,94))
  $k=0
  foreach ($p in $flecks) {
    $y = $p[1] - (($f + $k) % 4); $key = if ($k % 3 -eq 0) { 'glow' } else { 'glowdim' }
    rPx $fire @($p[0],$y) $key; rPx $fire @($p[0],($y-1)) $key; $k++
  }
  [void]$layers.Add($fire)
}

# ============================== PROTOTYPE-01 AS A MAGE ==============================
# THE VESSEL OF THE TOME (D-070, 2026-12-18; docs/prototype01-forms.md section 4). Woken by a
# Mage, the vessel copies it: the same broken skull, star eye and violet core (D-056), dressed as a
# sorcerer that FLOATS -- no legs: a long robe flaring from the chest to a ragged hem that burns
# where its feet would be. A high fan collar of bone plates behind the head, a stole of bone plates
# with runes hanging down both sides of the chest and over the robe, wide sleeves, its chain worn
# as a belt with two lengths hanging, a row of runes round the hem, and a broken crown floating
# over the skull (three rune shards).
# Its STAFF ARM is not in this sheet: the forward arm (layout x < 0) is drawn by the game, turned
# from the shoulder (-17,-4) like the Warrior's (Prototype01_MageArm and _MageStaff, below the
# sheet loop; PrototypeMageForm). Its TOME floats in the game too (Prototype01_MageTome), above the
# off hand, held out open at (33,-2) under it, chained to the shackle on that wrist (31,4).
# PHASE 3: the robe is torn short, the runes of the stole, the collar and the hem burn bright, the
# crown's shards flare, the flames grow (the tome's chain snaps in the game).
function Draw01Mage($layers,$f){
  $sw = @(0,1,0,-1)[$f]                 # the hem and the hanging chain sway
  $pulse = if ($f % 2 -eq 0) { 'glow' } else { 'glowdim' }
  $other = if ($f % 2 -eq 0) { 'glowdim' } else { 'glow' }
  $rune = if ($script:P3) { $pulse } else { 'glowdim' }

  # 1. behind everything: the robe, from the shoulders down to its ragged hem (no legs: it floats)
  $robe = NewPart
  if ($script:P3) {
    rPoly $robe @(-15,-8, 15,-8, 18,10, 21,34, 25,54, 28,(66+$sw), 24,(62+$sw), 21,(78+$sw), 16,(66+$sw), 12,(84+$sw), 7,70, 2,80, -3,70, -8,(83-$sw), -13,(67-$sw), -18,(79-$sw), -22,(63-$sw), -27,(70-$sw), -25,54, -21,34, -18,10) 'cloth'
    rSeg $robe @(-9,30,-13,74) 1 'fold'; rSeg $robe @(9,30,13,72) 1 'fold'; rSeg $robe @(-1,34,-1,72) 1 'fold'
  } else {
    rPoly $robe @(-15,-8, 15,-8, 18,10, 21,34, 25,58, 29,(80+$sw), 31,(92+$sw), 25,(86+$sw), 22,(98+$sw), 16,(89+$sw), 11,(101+$sw), 5,92, 0,103, -5,92, -11,(101-$sw), -16,(89-$sw), -22,(98-$sw), -25,(86-$sw), -31,(92-$sw), -29,(80-$sw), -25,58, -21,34, -18,10) 'cloth'
    rSeg $robe @(-9,30,-15,90) 1 'fold'; rSeg $robe @(9,30,16,89) 1 'fold'; rSeg $robe @(-1,34,-1,94) 1 'fold'
    rSeg $robe @(-18,44,-24,82) 1 'fold'; rSeg $robe @(18,44,24,82) 1 'fold'
  }
  # the robe open down the front over a dark under-robe, between the two ends of the stole
  if ($script:P3) { rPoly $robe @(-7,28, 7,28, 8.5,60, 4,66, 0,62, -4,67, -8.5,60) 'armor' }
  else { rPoly $robe @(-7,28, 7,28, 9,80, 4,86, 0,82, -4,87, -9,80) 'armor' }
  # a row of runes round the hem, small glyphs of two pixels
  $hemY = if ($script:P3) { 58 } else { 78 }
  foreach ($x in -22,-14,-6,6,14,22) { $y = $hemY + [Math]::Abs($x)/6
    rPx $robe @($x,$y) $rune; rPx $robe @($x,($y-1)) $rune; rPx $robe @(($x+1),($y+1)) 'glowdim' }
  [void]$layers.Add($robe)

  # 2. the fan collar: three broad bone plates each side, standing up behind the head, each on its
  #    own part so a line parts them (the outermost behind)
  $low = NewPart; $mid = NewPart; $high = NewPart
  foreach ($m in 1,-1) {
    rPoly $low @((-11*$m),-9, (-18*$m),-15, (-28*$m),-18, (-22*$m),-10, (-15*$m),-8) 'bone'
    rSeg $low @((-15*$m),-10,(-24*$m),-15) 1 'etch'; rPx $low @((-21*$m),-13) $rune
    rPoly $mid @((-7*$m),-10, (-13*$m),-21, (-23*$m),-31, (-19*$m),-17, (-12*$m),-10) 'bone'
    rSeg $mid @((-11*$m),-13,(-19*$m),-26) 1 'etch'; rPx $mid @((-16*$m),-19) $rune
    rPoly $high @((-3*$m),-11, (-7*$m),-24, (-15*$m),-37, (-13*$m),-22, (-8*$m),-11) 'bone'
    rSeg $high @((-6*$m),-14,(-12*$m),-31) 1 'etch'
  }
  if ($script:P3) { rSeg $mid @(-13,-15,-18,-25) 1 'glow'; rSeg $mid @(13,-15,18,-25) 1 $other; rSeg $low @(-17,-11,-23,-14) 1 $pulse }
  [void]$layers.Add($low); [void]$layers.Add($mid); [void]$layers.Add($high)

  # 3. the body: armour from the collar to the waist, under the robe's opening
  $torso = NewPart
  rBox $torso @(-3,-12,3,-7) 'armor'
  rPoly $torso @(-13,-8, 13,-8, 14,2, 11,12, 9,20, 11,28, -11,28, -9,20, -11,12, -14,2) 'armor'
  rEll $torso @(0,0,4.6,4.6) 'shadow'
  [void]$layers.Add($torso)

  # 4. the chest: two bone plates round the core, and the core a star of light, cracks running out
  $chest = NewPart
  rPoly $chest @(-12,-6, -4,-8, -3,-5, -5.5,1.5, -9,6, -12.5,2) 'bone'
  rPoly $chest @(12,-6, 4,-8, 3,-5, 5.5,1.5, 9,6, 12.5,2) 'bone'
  foreach ($y in 10,15) { rPoly $chest @(-5,$y, 0,($y+1.5), 5,$y, 4,($y+2.6), 0,($y+4), -4,($y+2.6)) 'bone' }
  rSeg $chest @(0,-4,0,4) 1 'core'; rSeg $chest @(-4,0,4,0) 1 'core'
  rPoly $chest @(0,-2.6, 2.6,0, 0,2.6, -2.6,0) 'hot'
  foreach ($d in @(@(-2,-2),@(2,-2),@(-2,2),@(2,2))) { rPx $chest @($d[0],$d[1]) 'glow' }
  rSeg $chest @(0,-5,0,-10) 1 $pulse
  rSeg $chest @(-4,-3,-8,-6) 1 'glowdim'; rSeg $chest @(4,3,7,7) 1 $other
  if ($script:P3) { rSeg $chest @(-8,-6,-11,-2) 1 'glow'; rSeg $chest @(7,7,10,9) 1 'glow'; rSeg $chest @(0,12,0,20) 1 'glowdim' }
  [void]$layers.Add($chest)

  # 5. the chain as a belt, and two lengths of it hanging from the hips
  $belt = NewPart
  ChainCurve $belt @(-13,24) @(0,31) @(13,24) 4.5 5 4 'chain'
  ChainCurve $belt @(-12,27) @(-17,(42+$sw)) @(-14,(56+$sw*2)) 5 6 4.6 'chain'
  if (-not $script:P3) { ChainCurve $belt @(12,27) @(17,(40-$sw)) @(15,(52-$sw*2)) 5 6 4.6 'chain' }
  else { rPx $belt @(15,(40-$sw)) 'sealhot'; rPx $belt @(16,(41-$sw)) 'seal' }
  [void]$layers.Add($belt)

  # 6. the stole: a strip of bone plates down each side of the chest and on over the robe, a rune
  #    in every plate, swaying at its end
  $stole = NewPart
  $last = if ($script:P3) { 38 } else { 49 }
  foreach ($m in -1,1) {
    $k = 0
    for ($y = -6; $y -le $last; $y += 11) {
      $cx = $m * (10 + [Math]::Max(0,$y)/24) + $(if ($y -gt 30) { $sw * ($y-30)/30 } else { 0 })
      rPoly $stole @(($cx-3.4),$y, ($cx+3.4),($y+0.6), ($cx+3.4),($y+8.4), $cx,($y+10.2), ($cx-3.4),($y+8.4)) 'bone'
      rSeg $stole @(($cx-2),($y+1.6),($cx+2),($y+1.9)) 1 'etch'
      if ($k % 2 -eq 0) { rPx $stole @($cx,($y+5)) $rune; rPx $stole @($cx,($y+4)) $rune; rPx $stole @(($cx-1),($y+5)) 'glowdim'; rPx $stole @(($cx+1),($y+5)) 'glowdim' }
      else { rPx $stole @($cx,($y+5)) 'etch' }
      $k++
    }
    # its end: a point, and a ring of bone hanging from it
    $tipY = $last + 11; $cx = $m * (10 + $tipY/24) + $sw * 1.3
    rPoly $stole @(($cx-2.6),$tipY, ($cx+2.6),$tipY, $cx,($tipY+6)) 'bone'
    rRing $stole @($cx,($tipY+9),1.8,2) 1 'bone'
  }
  [void]$layers.Add($stole)

  # 7. the off arm, held out: a wide sleeve drooping from the forearm, a bone hand open palm up under
  #    where the tome floats, the shackle on its wrist
  $arm = NewPart
  rSeg $arm @(17,-3,23,12) 8 'cloth'
  rPoly $arm @(19,7, 26,9, 31,1, 35,4, 35,15, 31,26, 26,22, 21,15) 'cloth'
  rSeg $arm @(25,12,29,22) 1 'fold'
  [void]$layers.Add($arm)
  $hand = NewPart
  rEll $hand @(33,-1,2.8,2.4) 'bone'
  rSeg $hand @(31.4,-2.6,30.2,-7) 1.6 'bone'; rSeg $hand @(33,-3,33,-8.4) 1.6 'bone'; rSeg $hand @(34.6,-2.6,36,-7) 1.6 'bone'
  rSeg $hand @(35,0,37.6,-2) 1.6 'bone'
  rPx $hand @(30,-8) 'talon'; rPx $hand @(33,-9) 'talon'; rPx $hand @(36,-8) 'talon'
  [void]$layers.Add($hand)
  $cuff = NewPart
  Manacle $cuff 31.5 4 9 6 $other
  [void]$layers.Add($cuff)

  # 8. the shoulders: a cloth mantle over each, a bone cap on it; the staff arm turns under the
  #    forward one (-17,-4)
  $mant = NewPart
  foreach ($m in -1,1) { rPoly $mant @((9*$m),-10, (17*$m),-11, (24*$m),-5, (25*$m),4, (19*$m),3, (13*$m),-2) 'cloth' }
  [void]$layers.Add($mant)
  $caps = NewPart
  foreach ($m in -1,1) { rPoly $caps @((11*$m),-10, (18*$m),-12.5, (23*$m),-7, (21*$m),-2.5, (14*$m),-5) 'bone'; rSeg $caps @((14*$m),-8,(20*$m),-7) 1 'etch' }
  if ($script:P3) { rSeg $caps @(16,-10,20,-5) 1 'glow' }
  [void]$layers.Add($caps)

  # 9. the head: 01's horns, broken bone crown and black face round the star of its eye -- held up
  $head = NewPart
  rPoly $head @(-5,-25, -9,-31, -13,-35, -16.5,-41, -13.5,-31, -9.5,-22) 'bone'
  rPoly $head @(5,-26, 9,-32, 12.5,-36, 15.5,-42, 13.5,-31.5, 9.5,-22) 'bone'
  rPoly $head @(-9,-29, -7,-35, -4.5,-39.5, -2.5,-33, 2.5,-33, 4.5,-39, 7,-34.5, 9,-29, 9,-22, 6,-15, 2,-10.5, 0,-9.5, -2,-10.5, -6,-15, -9,-22) 'bone'
  rPoly $head @(-5.5,-27, 5.5,-27, 5.5,-21, 3.5,-15.5, 0,-12.5, -3.5,-15.5, -5.5,-21) 'shadow'
  rPoly $head @(-2,-32.5, 2,-32.5, 0.8,-28.5, -0.8,-28.5) 'shadow'
  StarEye $head 0 (-21) ((@(4,5,4,3)[$f]) + $(if ($script:P3) { 1 } else { 0 }))
  if ($script:P3) { rSeg $head @(-6,-35,-4,-29) 1 'glow'; rSeg $head @(5,-34,7,-28) 1 'glowdim' }
  rSeg $head @(-7,-28,-5.5,-24) 1 'etch'; rSeg $head @(7.5,-27,8,-23) 1 'etch'
  rSeg $head @(-0.5,-30,-3,-27.5) 1 $pulse
  [void]$layers.Add($head)

  # 10. the broken crown floating over the skull: three shards of bone, each with a rune, bobbing
  #     out of step
  $crown = NewPart
  $i = 0
  foreach ($s in @(@(-9,-44.5),@(0,-46.5),@(9,-44.5))) {
    $y = $s[1] + @(0,1,0,-1)[($f + $i) % 4] * 0.5; $x = $s[0]
    rPoly $crown @($x,($y-2.5), ($x+1.8),$y, $x,($y+2.5), ($x-1.8),$y) 'bone'
    rPx $crown @($x,$y) $(if ($script:P3) { 'hot' } elseif ($i -eq 1) { $pulse } else { 'glowdim' })
    $i++
  }
  [void]$layers.Add($crown)

  # 11. in front: the flames licking off it -- the hem burns -- and flecks of energy drifting up
  $fire = NewPart
  $spots = @(@(0,-32,11),@(-4.5,-37,6),@(5,-36.5,7),@(-11,-26,6),@(11,-29,5),@(-26,-19,5),@(26,-19,5),@(-24,-6,5),@(25,-5,5),@(34,25,5),@(-16,30,4),@(16,30,4))
  if ($script:P3) { $spots += @(@(-22,66,6),@(-12,78,7),@(-2,74,6),@(9,79,7),@(20,74,6)) }
  else { $spots += @(@(-26,88,6),@(-16,94,7),@(-4,97,6),@(7,98,7),@(19,94,6),@(28,89,5)) }
  $grow = if ($script:P3) { 1.3 } else { 1 }
  $i=0; foreach ($s in $spots) { Lick $fire $s[0] $s[1] ($s[2]*$grow) $f $i; $i++ }
  $flecks = @(@(-8,-42),@(13,-46),@(-18,-33),@(24,-32),@(-31,-12),@(34,-14),@(-34,8),@(38,10),@(-34,32),@(38,36),@(-30,52),@(32,50),@(-32,74),@(33,70),@(-10,104),@(12,102))
  $k=0
  foreach ($p in $flecks) {
    $y = $p[1] - (($f + $k) % 4); $key = if ($k % 3 -eq 0) { 'glow' } else { 'glowdim' }
    rPx $fire @($p[0],$y) $key; rPx $fire @($p[0],($y-1)) $key; $k++
  }
  [void]$layers.Add($fire)
}

# ============================== PROTOTYPE-01 AS A RANGER ==============================
# THE VESSEL OF THE BOW (D-070, 2026-12-18; docs/prototype01-forms.md section 5). Woken by a
# Ranger, the vessel copies it: the same broken skull, star eye and violet core (D-056), as a lean
# HUNTER -- a peaked violet hood behind the skull (the horns through it, the face open), a long torn
# cloak blown back, a mantle of bone FEATHERS on both shoulders, a QUIVER of bone on its back with
# violet-fletched arrows over the far shoulder, its chain worn as a BANDOLIER across the chest with
# bone arrowheads tucked in it, a short skirt, legs in a hunter's stride (the near leg forward and
# bent, the far one back on its toes).
# BOTH ARMS are drawn by the game (Prototype01_RangerArm, _RangerBow and _RangerHand, below the
# sheet loop; PrototypeRangerForm): the bow arm turns from the near shoulder (-17,-4) and the
# drawing arm from the far one (17,-4); the sheet keeps only the shoulders under the feathers.
# PHASE 3: the hood burns down to a ragged crown of flame, the cloak is torn short, the bandolier
# snaps (both ends hang, glowing), the quiver's arrows catch fire, the feathers crack with light,
# the flames grow.
# A feather of bone from its root (x0,y0) to its point (x1,y1), $w wide at its widest, its quill
# etched down the middle.
function Feather($g,$x0,$y0,$x1,$y1,$w){
  $dx=$x1-$x0; $dy=$y1-$y0; $d=[Math]::Sqrt($dx*$dx+$dy*$dy); $ux=$dx/$d; $uy=$dy/$d; $nx=-$uy*$w/2; $ny=$ux*$w/2
  $mx=$x0+$dx*0.45; $my=$y0+$dy*0.45
  rPoly $g @(($x0+$nx*0.5),($y0+$ny*0.5), ($mx+$nx),($my+$ny), $x1,$y1, ($mx-$nx),($my-$ny), ($x0-$nx*0.5),($y0-$ny*0.5)) 'bone'
  rSeg $g @(($x0+$ux),($y0+$uy),($x0+$dx*0.8),($y0+$dy*0.8)) 1 'etch'
}
function Draw01Ranger($layers,$f){
  $sw = @(0,1,0,-1)[$f]                 # the cloak and the hanging chain sway
  $pulse = if ($f % 2 -eq 0) { 'glow' } else { 'glowdim' }
  $other = if ($f % 2 -eq 0) { 'glowdim' } else { 'glow' }

  # 1. behind everything: the hood behind the skull and the long cloak, blown back (+x)
  $cloak = NewPart
  if ($script:P3) {
    rPoly $cloak @(-14,-10, 14,-10, 22,14, 26,36, 29,(52+$sw), 24,(47+$sw), 20,(58+$sw), 14,(48+$sw), 8,56, 2,47, -4,(55-$sw), -10,(46-$sw), -16,(53-$sw), -21,(42-$sw), -20,14) 'cloth'
    rSeg $cloak @(-9,10,-12,44) 1 'fold'; rSeg $cloak @(10,10,14,44) 1 'fold'
    foreach ($q in @(@(24,47),@(14,48),@(2,47),@(-10,46),@(-21,42))) { rPx $cloak @($q[0],($q[1]+$sw)) $pulse }
    # the hood burnt down to a ragged ring round the skull
    rPoly $cloak @(-13,-12, -15,-24, -12,-32, -8,-29, -5,-37, -1,-33, 3,-39, 6,-32, 10,-34, 14,-24, 13,-12) 'cloth'
  } else {
    rPoly $cloak @(-14,-10, 14,-10, 22,14, 28,44, 31,(74+$sw), 26,(68+$sw), 23,(86+$sw), 17,(76+$sw), 12,(90+$sw), 6,80, 0,88, -6,(79-$sw), -11,(86-$sw), -16,(74-$sw), -21,(80-$sw), -24,(66-$sw), -22,40, -19,14) 'cloth'
    rSeg $cloak @(-9,10,-15,76) 1 'fold'; rSeg $cloak @(10,10,19,78) 1 'fold'; rSeg $cloak @(0,30,0,82) 1 'fold'; rSeg $cloak @(20,30,26,66) 1 'fold'
    # the peaked hood, its point bent back
    rPoly $cloak @(-13,-12, -15,-26, -13,-37, -8,-44, -1,-47.5, 5,-49, 9,-45.5, 13,-37, 15,-26, 13,-12) 'cloth'
    rSeg $cloak @(-11,-30,-6,-42) 1 'fold'; rSeg $cloak @(11,-30,7,-43) 1 'fold'
  }
  [void]$layers.Add($cloak)

  # 2. the quiver slung across its back, over the far shoulder: a slanted tube of dark leather (a
  #    tube of bone read as a third arm, 2026-12-18) with a bone lip, a bone band and a bone foot,
  #    its arrows' violet vanes standing out of it (burning in phase 3)
  $quiver = NewPart
  rPoly $quiver @(8,-24, 14,-27, 24,12, 18,15) 'armor'
  rSeg $quiver @(8,-24.5,14.5,-27.5) 2 'bone'
  rSeg $quiver @(13,-4.5,19,-7.5) 1.4 'bone'
  rPoly $quiver @(18,15, 24,12, 25,15, 20.5,17.5) 'bone'
  rPx $quiver @(16,-6) $(if ($script:P3) { 'glow' } else { 'glowdim' })
  [void]$layers.Add($quiver)
  $arrows = NewPart
  foreach ($a in @(@(11,-24,8,-41),@(13,-25,12,-44),@(15,-26,17,-43),@(16,-26,21,-40))) {
    rSeg $arrows @($a[0],$a[1],$a[2],$a[3]) 1 'talon'
    $vx = $a[2]; $vy = $a[3]
    rPoly $arrows @(($vx-1.6),($vy+5), $vx,($vy-0.5), ($vx+1.6),($vy+5)) $(if ($script:P3) { 'glow' } else { 'glowdim' })
    rPx $arrows @($vx,($vy+2)) $(if ($script:P3) { 'hot' } else { $pulse })
  }
  [void]$layers.Add($arrows)

  # 3. the legs in a stride: the near one (-x) forward and bent, the far one back on its toes
  $legs = NewPart
  rSeg $legs @(-5,32,-17,54) 10 'armor'; rSeg $legs @(-17,54,-21,91) 8 'armor'
  rPoly $legs @(-27,89, -16,89, -15,96, -19,101, -33,105, -30,98) 'armor'
  rSeg $legs @(6,32,15,58) 10 'armor'; rSeg $legs @(15,58,25,89) 8 'armor'
  rPoly $legs @(20,86, 30,86, 33,93, 35,104, 26,99, 21,93) 'armor'
  [void]$layers.Add($legs)
  $lp = NewPart
  rPoly $lp @(-4,35, -11,35, -17,48, -14,53, -8,47) 'bone'
  rPoly $lp @(7,35, 13,35, 18,50, 15,55, 9,49) 'bone'
  rPoly $lp @(-13,52, -21,51, -27,55, -20,57, -22,63, -15,61) 'bone'
  rPoly $lp @(12,56, 19,55, 26,59, 19,61, 21,66, 15,63) 'bone'
  rPoly $lp @(-16,64, -22,64, -25,80, -23,90, -18,90, -17,79) 'bone'
  rPoly $lp @(17,66, 22,64, 28,79, 28,89, 24,89, 21,79) 'bone'
  rPoly $lp @(-24,95, -28,95, -33,104, -26,101) 'bone'
  rPoly $lp @(28,96, 32,95, 35,104, 30,101) 'bone'
  rSeg $lp @(-20,67,-22,86) 1 'etch'; rSeg $lp @(21,68,24,85) 1 'etch'
  if ($script:P3) { rSeg $lp @(-8,38,-13,47) 1 'glow'; rSeg $lp @(-19,68,-21,82) 1 'glowdim'; rSeg $lp @(21,70,23,84) 1 $pulse }
  [void]$layers.Add($lp)

  # 4. the short skirt, and two bone plates on the hips
  $skirt = NewPart
  rPoly $skirt @(-13,26, 13,26, 15,38, 12,(48+$sw), 7,42, 2,(50+$sw), -3,43, -8,(49-$sw), -13,40) 'cloth'
  rSeg $skirt @(-8,30,-9,44) 1 'fold'; rSeg $skirt @(8,30,9,44) 1 'fold'
  [void]$layers.Add($skirt)
  $tas = NewPart
  rPoly $tas @(-14,27, -7,27, -7,36, -11,41, -15,36) 'bone'
  rPoly $tas @(14,27, 7,27, 7,36, 11,41, 15,36) 'bone'
  rSeg $tas @(-11,29,-11,37) 1 'etch'; rSeg $tas @(11,29,11,37) 1 'etch'
  [void]$layers.Add($tas)

  # 5. the body: lean armour from the collar to the hips
  $torso = NewPart
  rBox $torso @(-3,-12,3,-7) 'armor'
  rPoly $torso @(-13,-8, 13,-8, 14,2, 11,12, 9,20, 11,28, -11,28, -9,20, -11,12, -14,2) 'armor'
  rEll $torso @(0,0,4.6,4.6) 'shadow'
  [void]$layers.Add($torso)

  # 6. the chest: two bone plates round the core and two ribs under it; the core a star of light
  $chest = NewPart
  rPoly $chest @(-12,-6, -4,-8, -3,-5, -5.5,1.5, -9,6, -12.5,2) 'bone'
  rPoly $chest @(12,-6, 4,-8, 3,-5, 5.5,1.5, 9,6, 12.5,2) 'bone'
  foreach ($y in 10,15) { rPoly $chest @(-5,$y, 0,($y+1.5), 5,$y, 4,($y+2.6), 0,($y+4), -4,($y+2.6)) 'bone' }
  rSeg $chest @(0,-4,0,4) 1 'core'; rSeg $chest @(-4,0,4,0) 1 'core'
  rPoly $chest @(0,-2.6, 2.6,0, 0,2.6, -2.6,0) 'hot'
  foreach ($d in @(@(-2,-2),@(2,-2),@(-2,2),@(2,2))) { rPx $chest @($d[0],$d[1]) 'glow' }
  rSeg $chest @(0,-5,0,-10) 1 $pulse
  rSeg $chest @(-4,-3,-8,-6) 1 'glowdim'; rSeg $chest @(4,3,7,7) 1 $other
  if ($script:P3) { rSeg $chest @(-8,-6,-11,-2) 1 'glow'; rSeg $chest @(7,7,10,9) 1 'glow'; rSeg $chest @(0,12,0,20) 1 'glowdim' }
  [void]$layers.Add($chest)

  # 7. the bandolier: its chain from the near shoulder across the chest to the far hip, bone
  #    arrowheads tucked in it; in phase 3 snapped, both ends hanging and glowing
  $band = NewPart
  if ($script:P3) {
    ChainCurve $band @(-13,-9) @(-17,4) @(-14,(18+$sw)) 4.5 5 4 'chain'
    ChainCurve $band @(13,26) @(17,34) @(15,(44+$sw)) 4.5 5 4 'chain'
    foreach ($e in @(@(-14,(18+$sw)),@(15,(44+$sw)))) { rPx $band @($e[0],$e[1]) 'sealhot'; rPx $band @(($e[0]+1),($e[1]+1)) 'seal' }
  } else {
    ChainCurve $band @(-13,-9) @(-3,7) @(13,26) 4.5 5 4 'chain'
    foreach ($q in @(@(-7,1),@(0,10),@(6,17))) { rPoly $band @(($q[0]-1.6),($q[1]-1), ($q[0]+0.5),($q[1]-5), ($q[0]+1.8),($q[1]-0.4)) 'talon' }
  }
  [void]$layers.Add($band)

  # 8. the feather mantle: long feathers of bone fanning off both shoulders, the far side's broader
  #    (the arms turn under it, from (-17,-4) and (17,-4))
  $fb = NewPart; $ff = NewPart
  foreach ($q in @(@(14,-11,30,8,5.4),@(16,-12,31,-1,5),@(13,-12,25,14,5),@(15,-13,28,-8,4.4))) { Feather $fb $q[0] $q[1] $q[2] $q[3] $q[4] }
  foreach ($q in @(@(-13,-11,-27,5,5),@(-15,-12,-28,-3,4.6),@(-12,-12,-22,10,4.6))) { Feather $fb $q[0] $q[1] $q[2] $q[3] $q[4] }
  foreach ($m in -1,1) { rPoly $ff @((9*$m),-11, (17*$m),-13.5, (22*$m),-8, (20*$m),-3, (13*$m),-6) 'bone'; rSeg $ff @((13*$m),-9,(19*$m),-8) 1 'etch' }
  if ($script:P3) { rSeg $fb @(20,-6,27,4) 1 'glow'; rSeg $fb @(-18,-5,-24,2) 1 $pulse; rSeg $ff @(15,-11,19,-6) 1 'glow' }
  else { rPx $ff @(17,-10) $other; rPx $ff @(-17,-10) $pulse }
  [void]$layers.Add($fb); [void]$layers.Add($ff)

  # 9. the head: 01's horns, broken bone crown and black face round the star of its eye -- held up
  $head = NewPart
  rPoly $head @(-5,-25, -9,-31, -13,-35, -16.5,-41, -13.5,-31, -9.5,-22) 'bone'
  rPoly $head @(5,-26, 9,-32, 12.5,-36, 15.5,-42, 13.5,-31.5, 9.5,-22) 'bone'
  rPoly $head @(-9,-29, -7,-35, -4.5,-39.5, -2.5,-33, 2.5,-33, 4.5,-39, 7,-34.5, 9,-29, 9,-22, 6,-15, 2,-10.5, 0,-9.5, -2,-10.5, -6,-15, -9,-22) 'bone'
  rPoly $head @(-5.5,-27, 5.5,-27, 5.5,-21, 3.5,-15.5, 0,-12.5, -3.5,-15.5, -5.5,-21) 'shadow'
  rPoly $head @(-2,-32.5, 2,-32.5, 0.8,-28.5, -0.8,-28.5) 'shadow'
  StarEye $head 0 (-21) ((@(4,5,4,3)[$f]) + $(if ($script:P3) { 1 } else { 0 }))
  if ($script:P3) { rSeg $head @(-6,-35,-4,-29) 1 'glow'; rSeg $head @(5,-34,7,-28) 1 'glowdim' }
  rSeg $head @(-7,-28,-5.5,-24) 1 'etch'; rSeg $head @(7.5,-27,8,-23) 1 'etch'
  rSeg $head @(-0.5,-30,-3,-27.5) 1 $pulse
  [void]$layers.Add($head)

  # 10. in front: the flames licking off it (the hood burns in phase 3) and flecks drifting up
  $fire = NewPart
  $spots = @(@(0,-32,9),@(-4.5,-37,5),@(5,-36.5,6),@(-11,-26,5),@(11,-29,5),@(26,-2,5),@(-25,0,5),@(-16,30,4),@(16,30,4),@(-24,92,5),@(30,90,5))
  if ($script:P3) { $spots += @(@(-12,-30,8),@(-5,-34,8),@(3,-35,8),@(10,-33,8),@(13,-36,6),@(17,-37,5),@(26,48,6),@(-20,42,6)) }
  else { $spots += @(@(25,70,5),@(-20,76,5)) }
  $grow = if ($script:P3) { 1.3 } else { 1 }
  $i=0; foreach ($s in $spots) { Lick $fire $s[0] $s[1] ($s[2]*$grow) $f $i; $i++ }
  $flecks = @(@(-8,-44),@(13,-46),@(-18,-33),@(24,-34),@(-31,-12),@(34,-14),@(-34,8),@(38,10),@(-34,32),@(38,36),@(-30,52),@(34,50),@(-32,74),@(35,72),@(-12,106),@(14,104))
  $k=0
  foreach ($p in $flecks) {
    $y = $p[1] - (($f + $k) % 4); $key = if ($k % 3 -eq 0) { 'glow' } else { 'glowdim' }
    rPx $fire @($p[0],$y) $key; rPx $fire @($p[0],($y-1)) $key; $k++
  }
  [void]$layers.Add($fire)
}

# ============================== PROTOTYPE-01 AS A SUMMONER ==============================
# THE VESSEL OF THE WHIP (D-070, 2026-12-18; docs/prototype01-forms.md section 6). Woken by a
# Summoner, the vessel copies it: the same broken skull, star eye and violet core (D-056), as a TAMER
# of bone -- a long heavy coat open down the front, a high COLLAR of bone spikes fanning behind the
# skull, its far hand RAISED beside its head with a rune burning in the open palm (the summoner's
# call), its chain worn as a belt with three bone charms hanging, legs planted wide -- and its CHEST A
# CAGE: ribs of bone like bars round the core, the souls of its creatures glinting in the dark
# between them. Its pack comes out of there.
# THE WHIP ARM is drawn by the game (Prototype01_SummonerArm and _SummonerHook, below the sheet loop;
# the chain between them, a link at a time; PrototypeSummonerForm): it turns from the near shoulder
# (-17,-4), and the sheet keeps only the shoulder under its cap.
# PHASE 3: the cage BURSTS -- its bars snapped and bent outward, their ends burning, the dark inside
# ablaze -- the coat is torn short and burns at its hem, the collar's spikes break and burn, the
# charms light up, the flames grow.
function Draw01Summoner($layers,$f){
  $sw = @(0,1,0,-1)[$f]                 # the coat's tails and the charms sway
  $pulse = if ($f % 2 -eq 0) { 'glow' } else { 'glowdim' }
  $other = if ($f % 2 -eq 0) { 'glowdim' } else { 'glow' }

  # 1. behind everything: the collar of bone spikes fanning behind the skull, and the coat's back
  $back = NewPart
  if ($script:P3) {
    rPoly $back @(-16,-10, 16,-10, 21,12, 25,30, 27,(46+$sw), 22,(41+$sw), 17,(49+$sw), 11,42, 5,48, -1,41, -7,(47-$sw), -13,(40-$sw), -19,(46-$sw), -22,(36-$sw), -21,12) 'cloth'
  } else {
    rPoly $back @(-16,-10, 16,-10, 22,12, 27,40, 30,(70+$sw), 25,(66+$sw), 21,(78+$sw), 15,(70+$sw), 9,76, 3,70, -3,(77-$sw), -9,(69-$sw), -15,(76-$sw), -21,(66-$sw), -25,(70-$sw), -24,40, -21,12) 'cloth'
    rSeg $back @(-9,12,-14,70) 1 'fold'; rSeg $back @(10,12,17,70) 1 'fold'; rSeg $back @(0,30,1,72) 1 'fold'
  }
  [void]$layers.Add($back)
  $collar = NewPart
  $spikes = @(@(-12,-12,-25,-27,4), @(-9,-14,-19,-38,4.4), @(-4,-15,-8,-46,4.6), @(4,-15,8,-46,4.6), @(9,-14,19,-38,4.4), @(12,-12,25,-27,4))
  foreach ($q in $spikes) {
    $x1 = $q[2]; $y1 = $q[3]
    if ($script:P3) { $x1 = $q[0] + ($q[2]-$q[0])*0.62; $y1 = $q[1] + ($q[3]-$q[1])*0.62 }
    $dx=$x1-$q[0]; $dy=$y1-$q[1]; $d=[Math]::Sqrt($dx*$dx+$dy*$dy); $nx=-$dy/$d*$q[4]/2; $ny=$dx/$d*$q[4]/2
    rPoly $collar @(($q[0]+$nx),($q[1]+$ny), $x1,$y1, ($q[0]-$nx),($q[1]-$ny)) 'bone'
    rSeg $collar @($q[0],$q[1],($q[0]+$dx*0.7),($q[1]+$dy*0.7)) 1 'etch'
    if ($script:P3) { rPx $collar @($x1,$y1) 'hot'; rPx $collar @(($x1-$dx/$d),($y1-$dy/$d)) 'glow' }
  }
  # the band the spikes stand in, round the back of the neck
  rPoly $collar @(-14,-9, -12,-15, 0,-17, 12,-15, 14,-9, 0,-12) 'armor'
  [void]$layers.Add($collar)

  # 2. the far arm, raised beside the head: the sleeve up to a bone cuff, the open hand of bone, a
  #    rune burning in the palm (its centre at (29,-31): PrototypeSummonerForm.Palm)
  $fa = NewPart
  rSeg $fa @(16,-6,26,-12) 7 'cloth'; rSeg $fa @(26,-12,29,-24) 6 'cloth'
  rSeg $fa @(21,-9,27,-14) 1 'fold'
  [void]$layers.Add($fa)
  $fh = NewPart
  rPoly $fh @(25.5,-22, 32.5,-22, 32.5,-26, 25.5,-26) 'bone'
  rEll $fh @(29,-31,3.8,3.6) 'bone'
  foreach ($q in @(@(26,-33,23.5,-39,22.5,-43), @(28,-34,27.5,-41,27,-46), @(30.5,-34,32,-41,33,-45), @(32,-32,35,-37,37,-40))) {
    rSeg $fh @($q[0],$q[1],$q[2],$q[3]) 2.2 'bone'; rSeg $fh @($q[2],$q[3],$q[4],$q[5]) 1 'talon'
  }
  rSeg $fh @(25.5,-29,22.5,-30) 2 'bone'; rPx $fh @(21.5,-30.5) 'talon'
  # the rune in the palm: a ring with a dot, burning
  foreach ($d in @(@(-1.5,0),@(1.5,0),@(0,-1.5),@(0,1.5))) { rPx $fh @((29+$d[0]),(-31+$d[1])) 'rune' }
  rPx $fh @(29,-31) $(if ($script:P3) { 'hot' } else { $pulse })
  [void]$layers.Add($fh)

  # 3. the legs planted wide, bone greaves over dark armour, feet pointing out
  $legs = NewPart
  rSeg $legs @(-5,32,-14,58) 10 'armor'; rSeg $legs @(-14,58,-19,92) 8 'armor'
  rPoly $legs @(-24,89, -14,89, -13,96, -17,101, -31,104, -28,97) 'armor'
  rSeg $legs @(5,32,14,58) 10 'armor'; rSeg $legs @(14,58,19,92) 8 'armor'
  rPoly $legs @(14,89, 24,89, 28,97, 31,104, 17,101, 13,96) 'armor'
  [void]$layers.Add($legs)
  $lp = NewPart
  foreach ($m in -1,1) {
    rPoly $lp @((-9*$m),53, (-17*$m),52, (-22*$m),56, (-15*$m),58, (-17*$m),64, (-11*$m),61) 'bone'
    rPoly $lp @((-14*$m),64, (-20*$m),64, (-23*$m),80, (-21*$m),90, (-16*$m),90, (-15*$m),79) 'bone'
    rPoly $lp @((-22*$m),95, (-27*$m),95, (-31*$m),104, (-24*$m),101) 'bone'
    rSeg $lp @((-18*$m),67,(-20*$m),86) 1 'etch'
  }
  if ($script:P3) { rSeg $lp @(-17,68,-19,82) 1 'glowdim'; rSeg $lp @(18,70,20,84) 1 $pulse }
  [void]$layers.Add($lp)

  # 4. the body: dark armour from the collar to the hips
  $torso = NewPart
  rBox $torso @(-3,-12,3,-8) 'armor'
  rPoly $torso @(-14,-9, 14,-9, 15,4, 12,16, 10,24, 12,30, -12,30, -10,24, -12,16, -15,4) 'armor'
  [void]$layers.Add($torso)

  # 5. THE CAGE: its dark inside (ablaze in phase 3), the souls glinting in it, the core high in it,
  #    and the bars -- four pairs of ribs from the breastbone round to the sides
  $cage = NewPart
  rEll $cage @(0,5,11,13.5) $(if ($script:P3) { 'glowdim' } else { 'shadow' })
  $souls = @(@(-6,9),@(5,12),@(-3,15),@(7,4),@(-7,2),@(2,17))
  $k = 0
  foreach ($s in $souls) {
    $key = if ((($k + $f) % 3) -eq 0) { 'hot' } elseif ((($k + $f) % 3) -eq 1) { 'glow' } else { 'glowdim' }
    if ($script:P3) { $key = if ($key -eq 'glowdim') { 'glow' } else { 'hot' } }
    rPx $cage @($s[0],$s[1]) $key; $k++
  }
  rSeg $cage @(0,-4,0,4) 1 'core'; rSeg $cage @(-4,0,4,0) 1 'core'
  rPoly $cage @(0,-2.6, 2.6,0, 0,2.6, -2.6,0) 'hot'
  foreach ($d in @(@(-2,-2),@(2,-2),@(-2,2),@(2,2))) { rPx $cage @($d[0],$d[1]) 'glow' }
  [void]$layers.Add($cage)
  $bars = NewPart
  # the breastbone: a plate at the collar and a bar from under the core down
  rPoly $bars @(-4,-10, 4,-10, 3,-5.5, 0,-4, -3,-5.5) 'bone'
  rSeg $bars @(0,5,0,19) 2.4 'bone'
  foreach ($y in -5,2,9,16) {
    foreach ($m in -1,1) {
      if ($script:P3 -and $y -ne -5) {
        # snapped and bent outward, the broken end burning
        rSeg $bars @((1.5*$m),$y,(7*$m),($y-1)) 2 'bone'
        rSeg $bars @((7*$m),($y-1),(13*$m),($y-4)) 1.6 'bone'
        rPx $bars @((13.5*$m),($y-4.5)) 'hot'; rPx $bars @((12*$m),($y-3.5)) 'glow'
      } else {
        rSeg $bars @((1.5*$m),$y,(8*$m),($y-1.6)) 2 'bone'
        rSeg $bars @((8*$m),($y-1.6),(11.5*$m),($y+1.8)) 2 'bone'
        rSeg $bars @((11.5*$m),($y+1.8),(10.5*$m),($y+5)) 1.6 'bone'
      }
    }
  }
  [void]$layers.Add($bars)

  # 6. the belt of chain round the hips, three lengths hanging from it, each with a bone charm
  $belt = NewPart
  ChainCurve $belt @(-13,25) @(0,29) @(13,25) 4.5 5 4 'chain'
  foreach ($q in @(@(-8,27,0),@(2,29,1),@(10,27,2))) {
    $x = $q[0]; $y0 = $q[1]; $len = 9 + $q[2]*2; $s = @(0,1,0,-1)[($f + $q[2]) % 4]
    $ex = $x + $s; $ey = $y0 + $len
    rSeg $belt @($x,$y0,$ex,$ey) 1 'chain'
    rPoly $belt @(($ex-2.4),($ey+0.5), $ex,($ey-1.5), ($ex+2.4),($ey+0.5), $ex,($ey+5)) 'bone'
    rPx $belt @($ex,($ey+1.5)) $(if ($script:P3) { 'hot' } elseif ($q[2] -eq 1) { $pulse } else { $other })
  }
  [void]$layers.Add($belt)

  # 7. the coat's front: two long flaps falling from the shoulders on either side of the open front,
  #    over the thighs, a trim of bone down their inner edges; torn short and burning in phase 3
  $coat = NewPart
  if ($script:P3) {
    rPoly $coat @(-15,-10, -9,-8, -12,12, -14,30, -15,(42-$sw), -19,(37-$sw), -23,(43-$sw), -25,30, -22,10) 'cloth'
    rPoly $coat @(15,-10, 9,-8, 12,12, 14,30, 16,(44+$sw), 20,(38+$sw), 24,(45+$sw), 26,30, 23,10) 'cloth'
    foreach ($q in @(@(-19,(37-$sw)),@(-15,(42-$sw)),@(20,(38+$sw)),@(24,(45+$sw)))) { rPx $coat @($q[0],$q[1]) $pulse }
  } else {
    rPoly $coat @(-15,-10, -9,-8, -12,12, -15,34, -16,(64-$sw), -20,(58-$sw), -24,(66-$sw), -27,(56-$sw), -26,30, -22,10) 'cloth'
    rPoly $coat @(15,-10, 9,-8, 12,12, 15,34, 17,(66+$sw), 21,(60+$sw), 25,(68+$sw), 28,(57+$sw), 27,30, 23,10) 'cloth'
    rSeg $coat @(-20,14,-22,56) 1 'fold'; rSeg $coat @(21,14,23,58) 1 'fold'
  }
  $hem = if ($script:P3) { 40 } else { 62 }
  rSeg $coat @(-10,-8,-13,12) 1.5 'bone'; rSeg $coat @(-13,12,-15.5,$hem) 1.5 'bone'
  rSeg $coat @(10,-8,13,12) 1.5 'bone'; rSeg $coat @(13,12,15.5,$hem) 1.5 'bone'
  [void]$layers.Add($coat)

  # 8. the shoulders: a bone cap on the far one (the near one is the arm's own, drawn by the game)
  $sh = NewPart
  rPoly $sh @(11,-12, 19,-14, 23,-8, 20,-2, 13,-5) 'bone'; rSeg $sh @(14,-10,20,-9) 1 'etch'
  if ($script:P3) { rSeg $sh @(15,-7,19,-4) 1 'glow' } else { rPx $sh @(18,-11) $other }
  [void]$layers.Add($sh)

  # 9. the head: 01's horns, broken bone crown and black face round the star of its eye
  $head = NewPart
  rPoly $head @(-5,-25, -9,-31, -13,-35, -16.5,-41, -13.5,-31, -9.5,-22) 'bone'
  rPoly $head @(5,-26, 9,-32, 12.5,-36, 15.5,-42, 13.5,-31.5, 9.5,-22) 'bone'
  rPoly $head @(-9,-29, -7,-35, -4.5,-39.5, -2.5,-33, 2.5,-33, 4.5,-39, 7,-34.5, 9,-29, 9,-22, 6,-15, 2,-10.5, 0,-9.5, -2,-10.5, -6,-15, -9,-22) 'bone'
  rPoly $head @(-5.5,-27, 5.5,-27, 5.5,-21, 3.5,-15.5, 0,-12.5, -3.5,-15.5, -5.5,-21) 'shadow'
  rPoly $head @(-2,-32.5, 2,-32.5, 0.8,-28.5, -0.8,-28.5) 'shadow'
  StarEye $head 0 (-21) ((@(4,5,4,3)[$f]) + $(if ($script:P3) { 1 } else { 0 }))
  if ($script:P3) { rSeg $head @(-6,-35,-4,-29) 1 'glow'; rSeg $head @(5,-34,7,-28) 1 'glowdim' }
  rSeg $head @(-7,-28,-5.5,-24) 1 'etch'; rSeg $head @(7.5,-27,8,-23) 1 'etch'
  rSeg $head @(-0.5,-30,-3,-27.5) 1 $pulse
  [void]$layers.Add($head)

  # 10. in front: the flames licking off it (the collar burns in phase 3) and flecks drifting up
  $fire = NewPart
  $spots = @(@(0,-32,8),@(-4.5,-37,5),@(5,-36.5,5),@(-11,-26,5),@(11,-29,5),@(29,-40,5),@(-26,2,5),@(26,0,5),@(-16,30,4),@(16,30,4),@(-24,94,5),@(26,94,5))
  if ($script:P3) { $spots += @(@(-15,-34,7),@(-8,-40,8),@(8,-40,8),@(15,-34,7),@(-22,40,6),@(22,42,6),@(0,20,6)) }
  else { $spots += @(@(-23,60,5),@(24,62,5)) }
  $grow = if ($script:P3) { 1.3 } else { 1 }
  $i=0; foreach ($s in $spots) { Lick $fire $s[0] $s[1] ($s[2]*$grow) $f $i; $i++ }
  $flecks = @(@(-8,-46),@(14,-47),@(-20,-38),@(36,-44),@(-31,-12),@(34,-16),@(-34,8),@(38,10),@(-34,32),@(38,36),@(-32,52),@(36,50),@(-32,74),@(35,72),@(-12,108),@(14,108))
  $k=0
  foreach ($p in $flecks) {
    $y = $p[1] - (($f + $k) % 4); $key = if ($k % 3 -eq 0) { 'glow' } else { 'glowdim' }
    rPx $fire @($p[0],$y) $key; rPx $fire @($p[0],($y-1)) $key; $k++
  }
  [void]$layers.Add($fire)
}

# ============================== PROTOTYPE-02 ==============================
# THE VESSEL REPAIRED (2026-12-11, D-057). The owner: "si rediseña el 02 reparado y que se vea mas
# majestuoso". The same body as Prototype-01, rebuilt and crowned: every crack of 01 mended with
# gold in the same places; the broken crown replaced by a crown of gold under a whole halo with
# turning rays; the eye a star of gold; the core SEALED in a gold rosette, a gold chain hung
# beneath it like an order's collar; the shackles gilded into bracers, a couple of links left
# hanging from the raised one; and the four chains that held 01 reforged into WINGS -- four blades a side
# fanning up from its back, dark steel with gold spines and tips. A royal crimson cape with a gold
# hem falls behind it and a clean tabard with the star hangs in front; it stands upright, one
# hand raised with an orb of light (it shoots plasma), the other holding a great sword point down.
# Ivory, gold, crimson and dark steel; its energy is gold, never 01's violet.
# Laid out on 01's skeleton at 1.15x and lifted the same 32 art px (Prototype02.CoreLift = 64).

# Scale a flat point list about (cx,cy) by k.
function Grow($pts,$cx,$cy,$k){ $o=New-Object 'double[]' $pts.Count; for ($i=0;$i -lt $pts.Count;$i+=2){ $o[$i]=$cx+($pts[$i]-$cx)*$k; $o[$i+1]=$cy+($pts[$i+1]-$cy)*$k }; return ,$o }
# A plate of ivory with a rim of gold: the plate grown by $k in gold on the layer behind, the
# plate itself on the layer in front.
function GiltPlate($back,$front,$pts,$k){
  $mx=0; $my=0; $n=$pts.Count/2; for ($i=0;$i -lt $pts.Count;$i+=2){ $mx+=$pts[$i]; $my+=$pts[$i+1] }; $mx/=$n; $my/=$n
  rPoly $back (Grow $pts $mx $my $k) 'gold'; rPoly $front $pts 'bone'
}
# One wing blade from its root at (rx,ry), $len long at $deg above the horizontal, outward ($m = 1
# to the left, -1 to the right), $w wide: dark steel, a gold spine inlaid, a gold tip.
function WingBlade($g,$rx,$ry,$deg,$len,$m,$w){
  $a=$deg*[Math]::PI/180; $dx=-$m*[Math]::Cos($a); $dy=-[Math]::Sin($a); $nx=-$dy; $ny=$dx
  $ex=$rx+$dx*$len; $ey=$ry+$dy*$len; $mx=$rx+$dx*$len*0.32; $my=$ry+$dy*$len*0.32
  rPoly $g @(($rx+$nx*1.2),($ry+$ny*1.2), ($mx+$nx*$w),($my+$ny*$w), $ex,$ey, ($mx-$nx*$w),($my-$ny*$w), ($rx-$nx*1.2),($ry-$ny*1.2)) 'wing'
  $qx=$rx+$dx*$len*0.76; $qy=$ry+$dy*$len*0.76; $qw=$w*0.5
  rPoly $g @(($qx+$nx*$qw),($qy+$ny*$qw), $ex,$ey, ($qx-$nx*$qw),($qy-$ny*$qw)) 'gold'
  rSeg $g @(($rx+$dx*3),($ry+$dy*3),$qx,$qy) 1 'gilt'
}

function Draw02($layers,$f){
  $sw = @(0,1,0,-1)[$f]                 # the cape sways
  $ob = @(0,-0.5,-1,-0.5)[$f]           # the orb floats over the palm
  $pulse = if ($f % 2 -eq 0) { 'glow' } else { 'glowdim' }
  $other = if ($f % 2 -eq 0) { 'glowdim' } else { 'glow' }
  # PHASE 3, THE GOLD CRACKS: every mended crack splits open again and its light leaks out
  # (the gold lines turn to light), the halo breaks, a point of the crown snaps, the cape tears,
  # a blade is gone from each wing (it has been throwing them) and the orb burns out of hand.
  $mend = if ($script:P3) { 'hot' } else { 'gilt' }

  # 1. the wings: 01's four chains reforged, four blades a side fanning up from its back
  $wings = NewPart
  foreach ($m in 1,-1) {
    $k = 0
    foreach ($bl in @(@(14,48,4.6),@(35,57,5.2),@(56,52,5),@(76,41,4.2))) {
      if (-not ($script:P3 -and $k -eq 1)) {
        WingBlade $wings (-12*$m) (-6) ($bl[0] + @(0,1.5,0,-1.5)[($f+$k)%4]) $bl[1] $m $bl[2]
      }
      $k++
    }
  }
  [void]$layers.Add($wings)

  # 2. the halo, whole, its twelve rays turning (phase 3: broken open at the upper left, two
  #    pieces drifting off, half its rays gone)
  $halo = NewPart
  if ($script:P3) {
    rRing $halo @(0,-25,15.5,15.5) 1.8 'halo' @(-168,-92)
    $dr = @(0,0.5,1,0.5)[$f]
    rSeg $halo @((-10-$dr),(-43-$dr),(-4-$dr),(-45-$dr)) 2 'halo'
    rSeg $halo @((-21-$dr),(-35-$dr),(-17.5-$dr),(-40.5-$dr)) 2 'halo'
    rPx $halo @((-7-$dr),(-44-$dr)) 'hot'
  } else {
    rRing $halo @(0,-25,15.5,15.5) 1.8 'halo'
  }
  for ($i=0;$i -lt 12;$i++){
    if ($script:P3 -and $i % 2 -eq 1) { continue }
    $a=($i*30+$f*7.5)*[Math]::PI/180; $r1 = if ($i % 2 -eq 0) { 23 } else { 20 }
    rSeg $halo @((17.5*[Math]::Cos($a)),(-25+17.5*[Math]::Sin($a)),($r1*[Math]::Cos($a)),(-25+$r1*[Math]::Sin($a))) 1 'ray'
  }
  [void]$layers.Add($halo)

  # 3. the royal cape, crimson, flaring to a hem of gold
  $cape = NewPart
  $hem = @(@((31+$sw),100), @(22,(106+$sw)), @(11,102), @(0,(107+$sw)), @(-11,102), @(-22,(106+$sw)), @((-31+$sw),100))
  if ($script:P3) { $hem = @(@((31+$sw),93), @(25,(104+$sw)), @(19,96), @(11,103), @(4,95), @(0,(106+$sw)), @(-6,97), @(-13,104), @(-18,95), @(-25,(103+$sw)), @((-31+$sw),94)) }
  $pts = @(-14,-8, 14,-8, 21,18, 27,58)
  foreach ($p in $hem) { $pts += $p[0]; $pts += $p[1] }
  $pts += @(-27,58, -21,18)
  rPoly $cape $pts 'cloth'
  rSeg $cape @(-12,22,-17,98) 1 'lining'; rSeg $cape @(12,22,17,98) 1 'lining'; rSeg $cape @(0,40,0,100) 1 'lining'
  # the gold runs one step inside the edge, so the dark outline stays whole outside it
  for ($i=1;$i -lt $hem.Count;$i++){ rSeg $cape @(($hem[$i-1][0]*0.94),($hem[$i-1][1]-2.2),($hem[$i][0]*0.94),($hem[$i][1]-2.2)) 1.2 'gilt' }
  foreach ($m in 1,-1) { rSeg $cape @((19.4*$m),19,(25.2*$m),58) 1 'gilt'; rSeg $cape @((25.2*$m),58,((29.1*$m)+$sw*0.94),(97.8-$(if ($script:P3) { 6 } else { 0 }))) 1 'gilt' }
  if ($script:P3) { rPoly $cape @(-25,44, -22.5,51, -24,60, -26.5,52) ''; rPoly $cape @(23.5,72, 26,80, 24.5,89, 22,81) '' }
  [void]$layers.Add($cape)

  # 4. the legs (01's), greaves of dark steel, knees and toes of gold, the cracks mended, and gold
  #    bands where 01's chains were wrapped
  $legs = NewPart
  rSeg $legs @(-5,33,-10,57) 10 'armor'; rSeg $legs @(-10,57,-18,93) 8 'armor'
  rPoly $legs @(-23,91, -14,91, -15,98, -20,105, -27,113, -25,103, -26,97) 'armor'
  rSeg $legs @(6,33,12,59) 10 'armor'; rSeg $legs @(12,59,20,94) 8 'armor'
  rPoly $legs @(15,92, 24,92, 26,97, 30,113, 24,105, 19,99) 'armor'
  [void]$layers.Add($legs)
  $lp = NewPart
  rPoly $lp @(-6,36, -11,36, -14,50, -11,55, -7,49) 'bone'
  rPoly $lp @(7,36, 12,36, 15,51, 12,56, 8,50) 'bone'
  rPoly $lp @(-6,53, -13,52, -20.5,56, -14,62, -7,61) 'gold'
  rPoly $lp @(8,55, 15,54, 22.5,58, 16,64, 9,63) 'gold'
  rPoly $lp @(-10,64, -16,63, -19.5,69.5, -17,78, -12,78) 'bone'
  rPoly $lp @(-14,80, -20,79, -23.5,85.5, -21,92, -16,92) 'bone'
  rPoly $lp @(12,66, 18,65, 21.5,71.5, 19,80, 14,80) 'bone'
  rPoly $lp @(16,82, 22,81, 25.5,87.5, 23,94, 18,94) 'bone'
  rPoly $lp @(-20,97, -24,97, -27,111, -22,103) 'gold'
  rPoly $lp @(20,97, 24,97, 29,111, 24,104) 'gold'
  rSeg $lp @(-9,40,-11,47) 1 $mend; rSeg $lp @(-14,67,-16,74) 1 $mend; rSeg $lp @(16,69,17,76) 1 $mend; rSeg $lp @(19,85,21,90) 1 $mend
  if ($script:P3) { rSeg $lp @(-11,47,-9,53) 1 'glow'; rSeg $lp @(10,40,13,49) 1 'glow'; rSeg $lp @(-17,82,-21,89) 1 'glow' }
  [void]$layers.Add($lp)
  $bands = NewPart
  rSeg $bands @(-17.5,70.5,-8.8,71.5) 2.4 'gold'; rSeg $bands @(13,81.5,21.8,82.5) 2.4 'gold'
  [void]$layers.Add($bands)

  # 5. the body (01's) and its plates, the cracks mended with gold, the core sealed in a gold
  #    rosette, the crack up its neck closed with gold
  $torso = NewPart
  rBox $torso @(-2,-12,2,-7) 'armor'
  rPoly $torso @(-11,-7, 11,-7, 12.5,2, 9.5,10, 7,14, 6.5,22, 11,23, 14,30, 10.5,36, -10.5,36, -14,30, -11,23, -6.5,22, -7,14, -9.5,10, -12.5,2) 'armor'
  [void]$layers.Add($torso)
  $chest = NewPart
  rPoly $chest @(-12,-6, -4,-8, -3,-5, -5.5,1.5, -10,5, -13,1.5) 'bone'
  rPoly $chest @(12,-6, 4,-8, 3,-5, 5.5,1.5, 10,5, 13,1.5) 'bone'
  rPoly $chest @(-12,5, -4.5,5.5, -4,8.5, -10.5,10) 'bone'
  rPoly $chest @(12,5, 4.5,5.5, 4,8.5, 10.5,10) 'bone'
  foreach ($y in 11,15,19) { $w = if ($y -eq 19) { 4.5 } else { 5.5 }
    rPoly $chest @((-$w),$y, 0,($y+1.5), $w,$y, ($w-1),($y+2.6), 0,($y+4), (1-$w),($y+2.6)) 'bone' }
  rPoly $chest @(-15,24, -9,23, -9.5,33, -16,32, -18.5,28) 'bone'
  rPoly $chest @(15,24, 9,23, 9.5,33, 16,32, 18.5,28) 'bone'
  rSeg $chest @(-10,-4,-7,0) 1 $mend; rSeg $chest @(9,-5,7,1) 1 $mend; rSeg $chest @(-10,6,-7,8.5) 1 $mend; rSeg $chest @(-14,26,-12,30) 1 $mend
  rEll $chest @(0,0,5.4,5.4) 'gold'; rEll $chest @(0,0,3.7,3.7) 'shadow'
  $prongs = if ($script:P3) { @(@(1,1),@(-1,-1)) } else { @(@(1,1),@(-1,1),@(1,-1),@(-1,-1)) }
  foreach ($d in $prongs) { rSeg $chest @((3.6*$d[0]),(3.6*$d[1]),(6.6*$d[0]),(6.6*$d[1])) 1.8 'gold' }
  if ($script:P3) {
    rSeg $chest @(-4,4,-9,9.5) 1 'hot'; rSeg $chest @(4,-4,9,-7) 1 'hot'; rSeg $chest @(-7,0,-12,-1) 1 $pulse
    rSeg $chest @(9,-7,12,-3) 1 'glow'; rSeg $chest @(-9,9.5,-11.5,7) 1 'glow'
    rSeg $chest @(0,12,0,21) 1 'glow'; rSeg $chest @(12,26,15,31) 1 'hot'; rSeg $chest @(-15,26,-12,31) 1 'glow'
  }
  rSeg $chest @(0,-3,0,3) 1 'core'; rSeg $chest @(-3,0,3,0) 1 'core'
  rPoly $chest @(0,-1.8, 1.8,0, 0,1.8, -1.8,0) 'hot'
  rSeg $chest @(0,-5.5,0,-11) 1 $mend
  [void]$layers.Add($chest)

  # 6. a gold chain hung under the sealed core, with its pendant
  $order = NewPart
  ChainCurve $order @(-11,-6) @(0,22) @(11,-6) 4.5 6 5 'gold'
  rPoly $order @(0,6.5, 2.4,9.2, 0,12.5, -2.4,9.2) 'gold'; rPx $order @(0,9.2) $pulse
  [void]$layers.Add($order)

  # 7. the tabard, clean and pointed, the star of gold on it, and a gold chain for a belt
  $tab = NewPart
  rPoly $tab @(-7,26, 7,26, 8.5,40, (9.5+$sw*0.5),58, 0,(67+$sw), (-9.5+$sw*0.5),58, -8.5,40) 'cloth'
  $edge = @(@(-7,26),@(-8.5,40),@((-9.5+$sw*0.5),58),@(0,(67+$sw)),@((9.5+$sw*0.5),58),@(8.5,40),@(7,26))
  for ($i=1;$i -lt $edge.Count;$i++){ rSeg $tab @($edge[$i-1][0],$edge[$i-1][1],$edge[$i][0],$edge[$i][1]) 1.2 'gilt' }
  rSeg $tab @(0,37,0,51) 1 'gilt'; rSeg $tab @(-4.5,44,4.5,44) 1 'gilt'; rPx $tab @(0,44) 'core'
  foreach ($d in @(@(-1,-1),@(1,-1),@(-1,1),@(1,1))) { rPx $tab @($d[0],(44+$d[1])) 'gilt' }
  [void]$layers.Add($tab)
  $belt = NewPart
  ChainCurve $belt @(-14,24) @(0,31) @(14,24) 4.5 5 4 'gold'
  rPoly $belt @(-2.6,25.5, 2.6,25.5, 2.6,30.5, -2.6,30.5) 'gold'; rPx $belt @(0,28) $other
  [void]$layers.Add($belt)

  # 8. the great sword, held point down at its right side
  $sword = NewPart
  rSeg $sword @(29.5,19,29.5,35) 2.4 'armor'
  rPoly $sword @(27,36, 32,36, 32.5,88, 29.5,100, 26.5,88) 'steel'
  rSeg $sword @(29.5,38.5,29.5,86) 1 'gilt'
  rPoly $sword @(21,33.5, 38,33.5, 36.5,37, 22.5,37) 'gold'
  rPoly $sword @(21,33.5, 18.5,30.5, 23,35) 'gold'; rPoly $sword @(38,33.5, 40.5,30.5, 36,35) 'gold'
  rEll $sword @(29.5,18,2.3,2.3) 'gold'; rPx $sword @(29.5,18) 'core'
  [void]$layers.Add($sword)

  # 9. the arms: the left raised to hold the orb up, the right down to the sword
  $arms = NewPart
  rSeg $arms @(-16,-4,-26,7) 8 'armor'; rSeg $arms @(-26,7,-33,-4) 7 'armor'
  rSeg $arms @(16,-4,22,11) 8 'armor'; rSeg $arms @(22,11,28.5,22) 7 'armor'
  [void]$layers.Add($arms)
  $ap = NewPart
  rPoly $ap @(-16,-1.5, -21.5,-2.5, -26.5,4.5, -23,8) 'bone'
  rPoly $ap @(-24,8, -27,15.5, -29.5,7) 'gold'
  rPoly $ap @(-27.5,3, -30.5,-3.5, -34.5,-2.5, -31,5) 'bone'
  rPoly $ap @(15,-2, 21,-2, 24.5,8.5, 20.5,10.5) 'bone'
  rPoly $ap @(20.5,8, 31.5,4.5, 24.5,15.5) 'gold'
  rPoly $ap @(22.5,14, 28,13, 32,20, 26.5,22) 'bone'
  rSeg $ap @(-19,1,-22,5) 1 $mend; rSeg $ap @(18,1,21,6) 1 $mend
  [void]$layers.Add($ap)

  # 10. the pauldrons, 01's jagged shape, rimmed in gold; a high gold gorget
  $pb = NewPart; $pf = NewPart
  GiltPlate $pb $pf @(-8,-8, -14,-11, -18,-19, -20.5,-11, -28.5,-13.5, -24,-5, -29,1.5, -20,-0.5, -14,-2.5) 1.12
  GiltPlate $pb $pf @(8,-8, 14,-11.5, 19,-20, 21.5,-11, 28,-14, 24,-4.5, 29,2, 20,-0.5, 14,-2.5) 1.12
  rSeg $pf @(-17,-8,-21,-4) 1 $mend; rSeg $pf @(17,-8,21,-4) 1 $mend
  if ($script:P3) { rSeg $pf @(-21,-4,-24,-9) 1 'hot'; rSeg $pf @(-14,-5,-19,-14) 1 'glow'; rSeg $pf @(21,-4,25,-10) 1 'hot'; rSeg $pf @(14,-6,18,-15) 1 'glow' }
  rPoly $pf @(-7.5,-10.5, 7.5,-10.5, 6,-6.5, 0,-4.5, -6,-6.5) 'gold'; rPx $pf @(0,-7.5) $pulse
  [void]$layers.Add($pb); [void]$layers.Add($pf)

  # 11. the head, upright: 01's cowl made whole, its cracks mended, gold tips on its horns, a
  #     crown of gold where the crown broke, and the star of its eye now gold
  $head = NewPart
  rPoly $head @(-5,-25, -9,-31, -13,-35, -16.5,-41, -13.5,-31, -9.5,-22) 'bone'
  rPoly $head @(5,-26, 9,-32, 12.5,-36, 15.5,-42, 13.5,-31.5, 9.5,-22) 'bone'
  rPoly $head @(-14.5,-36, -16.5,-41, -13,-35.5) 'gold'; rPoly $head @(13.5,-36.5, 15.5,-42, 12.5,-36) 'gold'
  rPoly $head @(-9,-29, -6,-33, 6,-33, 9,-29, 9,-22, 6,-15, 2,-10.5, 0,-9.5, -2,-10.5, -6,-15, -9,-22) 'bone'
  rPoly $head @(-5.5,-27, 5.5,-27, 5.5,-21, 3.5,-15.5, 0,-12.5, -3.5,-15.5, -5.5,-21) 'shadow'
  rSeg $head @(-7,-28,-5.5,-24) 1 $mend; rSeg $head @(7.5,-27,8,-23) 1 $mend
  if ($script:P3) { rSeg $head @(-5.5,-24,-7.5,-18) 1 'glow'; rSeg $head @(8,-23,6,-17) 1 'glow'; rSeg $head @(-3,-31,-6,-29) 1 'hot' }
  StarEye $head 0 (-21) (@(4,5,4,3)[$f])
  [void]$layers.Add($head)
  $crown = NewPart
  if ($script:P3) {
    # a point snapped off, its stump glowing
    rPoly $crown @(-8.5,-30.5, -9,-37, -6.5,-34, -5,-36.5, -3.5,-35.5, -2,-35, 0,-45, 2,-35, 4,-41.5, 6.5,-34, 9,-37, 8.5,-30.5) 'gold'
    rPx $crown @(-4.5,-36) 'glow'
  } else {
    rPoly $crown @(-8.5,-30.5, -9,-37, -6.5,-34, -4,-41.5, -2,-35, 0,-45, 2,-35, 4,-41.5, 6.5,-34, 9,-37, 8.5,-30.5) 'gold'
  }
  rPx $crown @(0,-38) 'core'; rPx $crown @(-4,-35) $other; rPx $crown @(4,-35) $other
  [void]$layers.Add($crown)

  # 12. the hands -- the left palm up, its fingers curled round the orb; the right closed on the
  #     grip -- and the bracers that were shackles, a couple of gold links left hanging
  $hands = NewPart
  rEll $hands @(-34,-7,3.4,2.6) 'bone'
  foreach ($q in @(@(-37,-8,-39,-13,-38,-16), @(-35.5,-9,-36.5,-14.5,-35.5,-17), @(-33,-9,-32,-14.5,-33,-17), @(-31,-8,-29.5,-12.5,-30.5,-15))) {
    rSeg $hands @($q[0],$q[1],$q[2],$q[3]) 2.4 'bone'; rSeg $hands @($q[2],$q[3],$q[4],$q[5]) 1 'talon'
  }
  rEll $hands @(29.5,27,3.7,3.3) 'bone'
  foreach ($y in 25.8,27.8) { rSeg $hands @(26.8,$y,32.2,$y) 1 'etch' }
  [void]$layers.Add($hands)
  $cuffs = NewPart
  Manacle $cuffs (-33) (-2.5) 10 6 $pulse
  Manacle $cuffs 28.5 22.5 11 7 $other
  ChainCurve $cuffs @(-37.5,-0.5) @(-39.5,5) @(-38.5,(10+$sw)) 4.5 5.5 4.4 'gold'
  [void]$layers.Add($cuffs)

  # 13. in front: the orb of light over the raised palm, and gold dust falling from the wings
  $orb = NewPart
  $og = if ($script:P3) { 1.3 } else { 1 }
  rRing $orb @(-34.5,(-18+$ob),(7.5*$og),(2.4*$og)) 1 'ray'
  if ($script:P3) { rRing $orb @(-34.5,(-18+$ob),(2.4*$og),(7*$og)) 1 'ray' }
  rEll $orb @(-34.5,(-18+$ob),(4.4*$og),(4.4*$og)) 'glow'
  rEll $orb @(-34.5,(-18+$ob),(2.6*$og),(2.6*$og)) 'core'
  rEll $orb @(-35.2,(-18.8+$ob),1.2,1.2) 'hot'
  $mp = @(@(-58,-14),@(-52,-34),@(-36,-44),@(-20,-38),@(58,-14),@(52,-34),@(36,-44),@(20,-38),@(-24,-48),@(25,-49),@(-46,8),@(47,10))
  if ($script:P3) { $mp += @(@(-12,-46),@(-30,-30),@(31,-28),@(-42,-4),@(44,-2),@(-16,4),@(17,6)) }
  $k=0
  foreach ($p in $mp) {
    $y = $p[1] + (($f + $k) % 4); $key = if ($k % 3 -eq 0) { 'ray' } else { 'glowdim' }
    rPx $orb @($p[0],$y) $key; rPx $orb @($p[0],($y+1)) $key; $k++
  }
  [void]$layers.Add($orb)
}

# Prototype-01's palette is the owner's (design document, 2026-12-11): deep shadow 171321, dark
# armour 302442, worn metal 665477, cracked bone A99AB8, energy 9B43EF, bright core D77BFF,
# corruption 4D174F, highlights E8D9F4. Violet is only the energy: bone, dark metal and light
# have to carry the contrast. The cloth is the one exception, after the owner's picture: a
# violet lit toward the energy, its folds sinking into the corruption colour.
$pal01 = @{
  bone=(Tone 'A99AB8' 0.34 0.45); armor=(Tone '302442' 0.32 0.4); metal=(Tone '665477' 0.3 0.42)
  cloth=@{ m='4A2270'; l='6A3A9E'; s='35103F' }; chain=(Tone '665A7E' 0.38 0.45)
  talon='CFC2DE'; seal='9B43EF'; sealhot='D77BFF'; fold='4D174F'; shadow='171321'; etch='171321'
  hot='E8D9F4'; core='D77BFF'; glow='9B43EF'; glowdim='5E2A96'; rune='B566FF'
  page=(Tone 'B9AEC9' 0.3 0.4)
}
# Prototype-02's palette (D-057): 01's body restored -- its bone polished to ivory, its armour a
# dark royal steel -- with gold for every repair, a crimson cape, and gold for its energy.
$pal02 = @{
  bone=(Tone 'CBC1B0' 0.3 0.45); armor=(Tone '28223E' 0.34 0.4); metal=(Tone 'C39433' 0.36 0.42); gold=(Tone 'C39433' 0.36 0.42)
  wing=(Tone '3A3556' 0.3 0.42); steel=(Tone '8C8FA6' 0.4 0.42); cloth=@{ m='7A1F2F'; l='A0343F'; s='4A101C' }
  talon='EDE3D0'; gilt='EBC152'; lining='4A101C'; shadow='15111E'; etch='15111E'
  hot='FFF7DC'; core='FFE27E'; glow='FFC640'; glowdim='C8892C'; halo='E9B23E'; ray='FFD86A'
}

# Four frames of an idle, stacked (Main.npcFrameCount = 4; PrototypeBoss.FindFrame cycles): the
# whole vessel hovers one art pixel up and down (a row offset when the frames are stacked); the
# tail, the cloth and the chain sway; the shards and the hands float out of step with the body;
# 01's broken halo sheds its pieces, its light drips and its last rune flickers; 02's halo rays
# and Soul rays turn and its runes, seals and eyes pulse.
$Frames = 4
$made=@()
foreach ($b in @(@{n='Prototype01'; art=172; s=1.0; lift=32; outline='120E1A'; draw=${function:Draw01}; pal=$pal01; noRim=@('hot','core','glow','glowdim','rune','talon','seal','sealhot'); glow=@('hot','core','glow','glowdim','rune')},
                 @{n='Prototype01_Warrior'; art=172; s=1.0; lift=32; outline='120E1A'; draw=${function:Draw01Warrior}; pal=$pal01; noRim=@('hot','core','glow','glowdim','rune','talon','seal','sealhot'); glow=@('hot','core','glow','glowdim','rune')},
                 @{n='Prototype01_Mage'; art=172; s=1.0; lift=32; outline='120E1A'; draw=${function:Draw01Mage}; pal=$pal01; noRim=@('hot','core','glow','glowdim','rune','talon','seal','sealhot'); glow=@('hot','core','glow','glowdim','rune')},
                 @{n='Prototype01_Ranger'; art=172; s=1.0; lift=32; outline='120E1A'; draw=${function:Draw01Ranger}; pal=$pal01; noRim=@('hot','core','glow','glowdim','rune','talon','seal','sealhot'); glow=@('hot','core','glow','glowdim','rune')},
                 @{n='Prototype01_Summoner'; art=172; s=1.0; lift=32; outline='120E1A'; draw=${function:Draw01Summoner}; pal=$pal01; noRim=@('hot','core','glow','glowdim','rune','talon','seal','sealhot'); glow=@('hot','core','glow','glowdim','rune')},
                 @{n='Prototype02'; art=200; s=1.15; lift=32; outline='120E14'; draw=${function:Draw02}; pal=$pal02; noRim=@('hot','core','glow','glowdim','halo','ray','talon'); glow=@('hot','core','glow','glowdim','halo','ray')})) {
  # ETERNIA_ONLY=<name>: only the sheets and pieces whose name starts with it, and no icons (to try
  # one form's art quickly). Unset, everything is drawn as always.
  if ($env:ETERNIA_ONLY -and $b.n -notlike "$($env:ETERNIA_ONLY)*") { continue }
  # Each boss twice: as it starts, and its PHASE 3 sheet (<name>_Phase3 and its _Glow), which
  # PrototypeBoss.PreDraw swaps in under 35% life: 01 unchained, 02 with its gold cracked open.
  foreach ($p3 in $false,$true) {
  $script:P3 = $p3
  $suffix = if ($p3) { '_Phase3' } else { '' }
  SetT $b.art $b.s
  if ($b.lift) { $script:TY -= $b.lift }
  $Outline = $b.outline
  $side = $b.art * 2
  $sheet = New-Object System.Drawing.Bitmap $side,($side*$Frames)
  $glowSheet = New-Object System.Drawing.Bitmap $side,($side*$Frames)
  $gr=[System.Drawing.Graphics]::FromImage($sheet); $gr.CompositingMode=[System.Drawing.Drawing2D.CompositingMode]::SourceCopy
  $gg=[System.Drawing.Graphics]::FromImage($glowSheet); $gg.CompositingMode=[System.Drawing.Drawing2D.CompositingMode]::SourceCopy
  for ($f=0;$f -lt $Frames;$f++){
    $layers = New-Object System.Collections.ArrayList
    & $b.draw $layers $f
    $out = Compose $layers $b.pal $b.noRim $b.glow
    $bob = @(0,1,0,-1)[$f]
    $gr.DrawImageUnscaled($out[0], 0, $f*$side + $bob*2)
    $gg.DrawImageUnscaled($out[1], 0, $f*$side + $bob*2)
    $out[0].Dispose(); $out[1].Dispose()
  }
  $gr.Dispose(); $gg.Dispose()
  SavePng $sheet (Join-Path $dir ($b.n + $suffix + ".png")); $made += @{N=($b.n + $suffix);B=$sheet;F=$Frames}
  SavePng $glowSheet (Join-Path $dir ($b.n + $suffix + "_Glow.png")); $made += @{N=($b.n + $suffix + "_Glow");B=$glowSheet;F=$Frames}
  Write-Host ("  {0,-18} {1}x{2}  ({3} frames of {4}x{4}, and its glow mask)" -f ($b.n + $suffix),$sheet.Width,$sheet.Height,$Frames,$side)
  }
}
$script:P3 = $false

# ---- Prototype-01 as a Warrior: its SWORD ARM and its GREATSWORD (D-070), drawn apart from the
# body because the game turns them (PrototypeWarriorForm): the arm from the shoulder, the blade from
# the fist. Each lies along +x from its pivot, on the MIDDLE row of its frame, so the flip the game
# uses when it faces left keeps the pivot where it is. Two frames each, stacked: as it starts, and
# in phase 3. Their _Glow sheets hold the lights alone, like the body's.
#   ARM (50x20 art per frame; pivot art (7,10) = PrototypeWarriorForm.ArmPivot (14,20)): a bone
#   shoulder cop over the joint, dark armour, a spiked elbow cop, a bone vambrace with a rune, and
#   a heavy gauntlet closed round the grip, 34 art px from the shoulder (ArmLength 68).
#   BLADE (98x24 art per frame; pivot art (5,12) = BladePivot (10,24)): a greatsword of fused bone
#   as long as half the body -- a knob of a pommel, a grip wrapped in chain, a guard of two horns
#   curving toward the point, and a broad blade of bone vertebrae with teeth along its back, a pale
#   cutting edge and a violet crack down its middle, 90 art px from the fist to the point
#   (GripToTip 180; the edge hurts past art 12 = GuardAt 24). Phase 3: the crack bursts open and
#   burns along the whole blade.
function ComposeFlat($layers,$pal,$noRim,$glowKeys,$W,$H){
  $bmp = New-Object System.Drawing.Bitmap ($W*2),($H*2)
  $gr = [System.Drawing.Graphics]::FromImage($bmp)
  foreach ($L in $layers) { $b = Finish $L $pal $Outline $noRim; $gr.DrawImageUnscaled($b,0,0); $b.Dispose() }
  $gr.Dispose()
  $top = NewGrid $W $H
  foreach ($L in $layers) { for ($y=0;$y -lt $H;$y++){ for ($x=0;$x -lt $W;$x++){ $k=$L[$x,$y]; if ($k -ne '') { $top[$x,$y]=$k } } } }
  $glow = New-Object System.Drawing.Bitmap ($W*2),($H*2)
  for ($y=0;$y -lt $H;$y++){ for ($x=0;$x -lt $W;$x++){
    $k=$top[$x,$y]; if (-not ($glowKeys -contains $k)) { continue }
    $c = C $pal[$k]
    $glow.SetPixel($x*2,$y*2,$c); $glow.SetPixel($x*2+1,$y*2,$c); $glow.SetPixel($x*2,$y*2+1,$c); $glow.SetPixel($x*2+1,$y*2+1,$c)
  } }
  return @($bmp,$glow)
}
function WarriorArm($p3){
  $W=50; $H=20; $L = New-Object System.Collections.ArrayList
  $a = NewGrid $W $H
  Seg $a 9 10 24 10 7 'armor'; Seg $a 27 10 38 10 6 'armor'
  [void]$L.Add($a)
  $b = NewGrid $W $H
  Poly $b @(21,6, 27,5, 29.5,10, 27,15, 21,14) 'bone'
  Poly $b @(23,14, 27.5,14, 25,19.5) 'bone'
  Poly $b @(28,7, 37,6.5, 38,10, 37,13.5, 28,13) 'bone'
  Seg $b 30 8 30 12 1 'etch'; Seg $b 34 8 34 12 1 'etch'
  Px $b 32 10 $(if ($p3) { 'core' } else { 'rune' })
  if ($p3) { Seg $b 23 7 27 12 1 'glow'; Seg $b 29 9 36 11 1 'glowdim' }
  [void]$L.Add($b)
  $fist = NewGrid $W $H
  Poly $fist @(37,5, 45,5.5, 47.5,8, 47.5,13, 45,15, 37,15) 'bone'
  Seg $fist 45 6.5 45 13.5 1 'etch'; Seg $fist 39 9 44 9 1 'etch'; Seg $fist 39 12 44 12 1 'etch'
  [void]$L.Add($fist)
  $c = NewGrid $W $H
  Ellipse $c 7 10 6.5 6.5 'bone'
  Seg $c 3 8 10 6 1 'etch'
  if ($p3) { Seg $c 5 12 9 15 1 'glow' }
  [void]$L.Add($c)
  return ,$L
}
function WarriorBlade($p3){
  $W=98; $H=24; $L = New-Object System.Collections.ArrayList
  $g = NewGrid $W $H
  Ellipse $g 2.2 12 2.2 2.8 'bone'
  Box $g 3 10 10 13 'armor'
  [void]$L.Add($g)
  $cord = NewGrid $W $H
  foreach ($x in 4,7) { Seg $cord $x 9.5 ($x+2) 14.5 1.6 'chain' }
  [void]$L.Add($cord)
  $bl = NewGrid $W $H
  Poly $bl @(13,6.5, 80,7.5, 95.5,12, 80,16.5, 13,17.5) 'bone'
  foreach ($x in 20,29,38,47,56,65) { Poly $bl @($x,7.2, ($x+3),3.2, ($x+5.5),7.4) 'bone' }
  foreach ($x in 24,33,42,51,60,69,77) { Seg $bl $x 7.5 $x 9.5 1 'etch' }
  Seg $bl 15 16.2 80 15.2 1 'talon'; Seg $bl 80 15.2 94 12.4 1 'talon'
  [void]$L.Add($bl)
  $cr = NewGrid $W $H
  $zig = @(@(16,12),@(26,11),@(34,13),@(44,11.5),@(54,12.5),@(64,11),@(74,12.5),@(82,12))
  for ($i=0;$i -lt $zig.Count-1;$i++){
    $p=$zig[$i]; $q=$zig[$i+1]
    if ($p3) { Seg $cr $p[0] $p[1] $q[0] $q[1] 2.6 'glow' }
    Seg $cr $p[0] $p[1] $q[0] $q[1] 1 $(if ($p3) { 'core' } else { 'glow' })
  }
  if ($p3) { foreach ($p in $zig) { Px $cr $p[0] $p[1] 'hot' } }
  else { foreach ($p in @($zig[1],$zig[3],$zig[5])) { Px $cr $p[0] $p[1] 'core' } }
  [void]$L.Add($cr)
  $gd = NewGrid $W $H
  Poly $gd @(10,9, 12,4, 15.5,0.5, 14.5,5, 13.5,9, 13.5,15, 14.5,19, 15.5,23.5, 12,20, 10,15) 'bone'
  Seg $gd 11.5 6 11.5 18 1 'etch'
  Px $gd 12 12 $(if ($p3) { 'hot' } else { 'core' })
  [void]$L.Add($gd)
  if ($p3) {
    $fl = NewGrid $W $H
    foreach ($x in 24,40,56,72) { Poly $fl @(($x-1.5),7, $x,2, ($x+1.5),7) 'glowdim'; Px $fl $x 5 'glow' }
    [void]$L.Add($fl)
  }
  return ,$L
}
# ---- Prototype-01 as a Mage: its STAFF ARM, its STAFF and its TOME (D-070), drawn apart from the
# body because the game moves them (PrototypeMageForm). Like the Warrior's pieces, each lies along
# +x from its pivot on the MIDDLE row of its frame (a flip keeps the pivot in place).
#   ARM (46x20 art per frame; pivot art (7,10) = PrototypeMageForm.ArmPivot (14,20)): a cloth
#   shoulder with a bone cap, a wide sleeve flaring to a bell with a bone cuff and a rune, and a
#   bone fist closed round the staff, 34 art px from the shoulder (ArmLength 68).
#   STAFF (112x24 art per frame; pivot art (20,12) = StaffPivot (40,24), the grip): a long staff of
#   bone with knuckled joints, a heel spike below the grip, chain wrapped above it, a violet crack
#   up the shaft, and at its head three bone claws holding an orb of light, 80 art px from the
#   grip (OrbAt 160). Phase 3: the crack burns and the orb swells.
#   TOME (30x24 art per frame; pivot its centre = TomePivot (30,24)): an open book of bone, its
#   pale pages curving up from the spine over the block of pages, script on the left page and a
#   rune burning on the right, a horn at each corner, a clasp at the foot of its spine (art 15,22,
#   20 px under the pivot) where the chain holds it. FOUR frames: a page lifts, stands and falls (the game turns them while it casts).
#   Phase 3 (four more frames): its pages burn at their edges and its clasp is torn.
function MageArm($p3,$f){
  $W=46; $H=20; $L = New-Object System.Collections.ArrayList
  # the sleeve fits the arm; what hangs is a ragged fall of cloth under the forearm (+y is the
  # arm's lower side in every pose the game turns it to, and stays so when it is flipped)
  $tail = NewGrid $W $H
  Poly $tail @(18,12, 34,13, 33.5,18.8, 30,16.8, 26.5,19.4, 22.5,16.6, 19,18) 'cloth'
  Seg $tail 24 13.5 25.5 17.5 1 'fold'; Seg $tail 30 13.5 30.5 16 1 'fold'
  [void]$L.Add($tail)
  $s = NewGrid $W $H
  Seg $s 9 10 24 10 6.5 'cloth'
  Poly $s @(20,6.5, 34,5.6, 36,7, 36,13, 34,14.4, 20,13.5) 'cloth'
  Seg $s 25 8 33 7.4 1 'fold'
  [void]$L.Add($s)
  $cf = NewGrid $W $H
  Poly $cf @(34.5,5, 38,4.6, 38.5,15.4, 34.5,15) 'bone'
  Px $cf 36.5 10 $(if ($p3) { 'core' } else { 'rune' })
  if ($p3) { Seg $cf 36.5 6 36.5 8 1 'glow' }
  [void]$L.Add($cf)
  $fist = NewGrid $W $H
  Poly $fist @(38.5,6, 43,5.5, 45.5,8, 45.5,12.5, 43,14.5, 38.5,14) 'bone'
  Seg $fist 40.5 8.5 44 8.5 1 'etch'; Seg $fist 40.5 11.5 44 11.5 1 'etch'
  [void]$L.Add($fist)
  $c = NewGrid $W $H
  Ellipse $c 7 10 6.5 6.5 'cloth'
  [void]$L.Add($c)
  $cap = NewGrid $W $H
  Poly $cap @(2,6, 8,3.5, 13,6, 12,12, 4,12.5) 'bone'
  Seg $cap 4 8 10 6 1 'etch'
  if ($p3) { Seg $cap 6 11 10 8 1 'glow' }
  [void]$L.Add($cap)
  return ,$L
}
function MageStaff($p3,$f){
  $W=112; $H=24; $L = New-Object System.Collections.ArrayList
  $sh = NewGrid $W $H
  Poly $sh @(1,12, 7,10, 90,10.6, 90,13.4, 7,14) 'bone'
  foreach ($x in 34,50,66,80) { Ellipse $sh $x 12 2.2 2.7 'bone'; Seg $sh $x 10 $x 14 1 'etch' }
  Seg $sh 8 12 16 12 1 'etch'
  [void]$L.Add($sh)
  $cord = NewGrid $W $H
  foreach ($x in 24,27,30) { Seg $cord $x 9.5 ($x+2) 14.5 1.6 'chain' }
  [void]$L.Add($cord)
  $cr = NewGrid $W $H
  $zig = @(@(36,12),@(44,11.4),@(52,12.6),@(60,11.4),@(70,12.6),@(78,11.6),@(88,12))
  for ($i=0;$i -lt $zig.Count-1;$i++){ $p=$zig[$i]; $q=$zig[$i+1]; Seg $cr $p[0] $p[1] $q[0] $q[1] 1 $(if ($p3) { 'core' } else { 'glowdim' }) }
  if ($p3) { foreach ($p in $zig) { Px $cr $p[0] $p[1] 'hot' } }
  [void]$L.Add($cr)
  $back = NewGrid $W $H
  Poly $back @(88,8.5, 92,7.5, 93.5,12, 92,16.5, 88,15.5) 'bone'
  Poly $back @(93,11, 104,10.8, 109.5,12, 104,13.2, 93,13) 'bone'
  [void]$L.Add($back)
  $orb = NewGrid $W $H
  $r = if ($p3) { 5.6 } else { 5 }
  Ellipse $orb 100 12 $r $r 'core'
  Ellipse $orb 100 12 ($r*0.6) ($r*0.6) $(if ($p3) { 'hot' } else { 'glow' })
  Px $orb 99 11 'hot'; Px $orb 98 10 'hot'
  [void]$L.Add($orb)
  $cl = NewGrid $W $H
  Poly $cl @(91,8.5, 96,3.6, 102,2.6, 107,5, 103.5,5.2, 98.5,6.6, 94.5,10) 'bone'
  Poly $cl @(91,15.5, 96,20.4, 102,21.4, 107,19, 103.5,18.8, 98.5,17.4, 94.5,14) 'bone'
  Seg $cl 95 6.6 100 4.6 1 'etch'; Seg $cl 95 17.4 100 19.4 1 'etch'
  Px $cl 107 5 'talon'; Px $cl 107 19 'talon'
  if ($p3) { Px $cl 96 5 'glow'; Px $cl 96 19 'glow' }
  [void]$L.Add($cl)
  return ,$L
}
function MageTome($p3,$f){
  $W=30; $H=24; $L = New-Object System.Collections.ArrayList
  # the covers spread behind the pages, a bone horn at each outer corner
  $cv = NewGrid $W $H
  Poly $cv @(0.5,5, 15,8.5, 29.5,5, 29.5,20.5, 15,23, 0.5,20.5) 'bone'
  Poly $cv @(0.5,5, 1.5,1.5, 3.5,5.4) 'bone'; Poly $cv @(29.5,5, 28.5,1.5, 26.5,5.4) 'bone'
  if ($p3) { Seg $cv 2 20 6 21 1 'glow'; Seg $cv 24 21 28 20 1 'glowdim' }
  [void]$L.Add($cv)
  # the block of pages under them, its edges showing
  $blk = NewGrid $W $H
  Poly $blk @(2,17.4, 6,16.6, 10.5,17, 14.6,19.6, 19.5,17, 24,16.6, 28,17.4, 28,19.6, 24,18.8, 19.5,19.2, 15,21.8, 10.5,19.2, 6,18.8, 2,19.6) 'page'
  Seg $blk 3 18.6 13 20.4 1 'etch'; Seg $blk 17 20.4 27 18.6 1 'etch'
  [void]$L.Add($blk)
  # the open pages, curving up from the spine; lines of script on the left, a rune on the right
  $pg = NewGrid $W $H
  Poly $pg @(14.4,7.2, 10.5,4.4, 6,3.8, 2,5, 2,17.2, 6,16.2, 10.5,16.6, 14.4,19) 'page'
  Poly $pg @(15.6,7.2, 19.5,4.4, 24,3.8, 28,5, 28,17.2, 24,16.2, 19.5,16.6, 15.6,19) 'page'
  Seg $pg 15 7.4 15 19 1 'etch'
  foreach ($y in 7.4,9.6,11.8,14) { Seg $pg 4 ($y-0.3) 12 ($y+0.9) 1 'etch' }
  $rk = if ($p3) { 'core' } else { 'glow' }
  foreach ($d in @(@(21.5,7.2),@(24,9.4),@(24,12.6),@(21.5,14.6),@(19,12.6),@(19,9.4))) { Px $pg $d[0] $d[1] $rk }
  Px $pg 21.5 10.9 'hot'; Px $pg 21.5 9 'glowdim'; Px $pg 21.5 12.8 'glowdim'
  [void]$L.Add($pg)
  # the turning page: it lifts off the right page, stands, and falls onto the left
  $tp = NewGrid $W $H
  switch ($f) {
    1 { Poly $tp @(15.6,7.2, 19.5,3, 22.5,1.4, 22.5,14.4, 19.5,15.6, 15.6,19) 'page'; Seg $tp 17.5 8 20.5 5 1 'etch' }
    2 { Poly $tp @(14.2,7, 14.4,0.6, 15.6,0.6, 15.8,7, 15.6,19, 14.4,19) 'page' }
    3 { Poly $tp @(14.4,7.2, 10.5,3, 7.5,1.4, 7.5,14.4, 10.5,15.6, 14.4,19) 'page'; Seg $tp 12.5 8 9.5 5 1 'etch' }
  }
  [void]$L.Add($tp)
  if ($p3) {
    # phase 3: the pages burn at their edges, and the clasp is torn
    $fl = NewGrid $W $H
    $h = @(0,1,0,-1)
    $i = 0
    foreach ($x in 4,9,21,26) {
      $top = 1.2 - $h[($f + $i) % 4] * 0.8
      Poly $fl @(($x-1.8),5, $x,$top, ($x+1.8),5) 'glowdim'; Px $fl $x 3.8 'glow'; $i++
    }
    Px $fl 15 22.6 'sealhot'; Px $fl 16 22 'seal'
    [void]$L.Add($fl)
  } else {
    $cl = NewGrid $W $H
    Ellipse $cl 15 22.2 1.6 1.4 'metal'
    [void]$L.Add($cl)
  }
  return ,$L
}
# ---- Prototype-01 as a Ranger: its BOW ARM, its BOW and its DRAWING ARM (D-070), drawn apart from
# the body because the game moves them (PrototypeRangerForm). Like the others, each lies along +x
# from its pivot on the MIDDLE row of its frame (a flip keeps the pivot in place). The STRING is not
# drawn here: the game draws it, a 2x2 pixel at a time, from tip to tip or back to the fingers.
#   ARM (46x20 art per frame; pivot art (7,10) = PrototypeRangerForm.ArmPivot (14,20)): a bone cap
#   over the shoulder, dark armour, a bone elbow plate, a long bone archer's bracer with a rune,
#   and a bone fist round the grip 34 art px from the shoulder (ArmLength 68).
#   BOW (28x104 art per frame; pivot art (16,52) = BowPivot (32,104), the grip): a longbow of bone
#   vertebrae lying ACROSS the arm, its limbs bending back toward the archer to horned tips at art
#   (3.5,2) and (3.5,102) -- 25 px back and 100 out from the grip (TipBack, TipOut), where the game
#   ties the string -- a violet crack down each limb, the grip wrapped in chain with a rune in it
#   and a prong of an arrow rest above it. Phase 3: the cracks burn and flames lick off the limbs.
#   DRAWING ARM (40x16 art per frame; pivot art (5,8) = HandPivot (10,16)): a bone cap, dark
#   armour, a bone vambrace with a rune, and a bone hand with two fingers hooked round where the
#   string runs, at art (37,8) -- 64 px from the shoulder (DrawArmLength).
function RangerArm($p3,$f){
  $W=46; $H=20; $L = New-Object System.Collections.ArrayList
  $a = NewGrid $W $H
  Seg $a 9 10 24 10 6.5 'armor'; Seg $a 26 10 37 10 5.5 'armor'
  [void]$L.Add($a)
  $b = NewGrid $W $H
  Poly $b @(20,6, 26,5, 28.5,10, 26,15, 20,14) 'bone'
  Poly $b @(27,6.5, 37,6, 38.5,10, 37,14, 27,13.5) 'bone'
  Seg $b 30 7 30 13 1 'etch'; Seg $b 35 7 35 13 1 'etch'
  Px $b 32.5 10 $(if ($p3) { 'core' } else { 'rune' })
  if ($p3) { Seg $b 22 7 25 12 1 'glow'; Seg $b 28 9 34 11 1 'glowdim' }
  [void]$L.Add($b)
  $fist = NewGrid $W $H
  Poly $fist @(38,6, 44,5.5, 46,8, 46,12.5, 44,14.5, 38,14) 'bone'
  Seg $fist 40 8.5 44.5 8.5 1 'etch'; Seg $fist 40 11.5 44.5 11.5 1 'etch'
  [void]$L.Add($fist)
  $cap = NewGrid $W $H
  Poly $cap @(2,6, 8,3.5, 13,6, 12,12, 4,12.5) 'bone'
  Seg $cap 4 8 10 6 1 'etch'
  if ($p3) { Seg $cap 6 11 10 8 1 'glow' }
  [void]$L.Add($cap)
  return ,$L
}
function RangerBow($p3,$f){
  $W=28; $H=104; $L = New-Object System.Collections.ArrayList
  # the upper limb's line, grip to tip (the lower one is its mirror, y -> 104 - y)
  $line = @(@(16,46),@(17,38),@(17,30),@(15,22),@(12,14),@(8,7),@(3.5,2))
  $lim = NewGrid $W $H
  foreach ($m in 0,1) {
    for ($i=0;$i -lt $line.Count-1;$i++){
      $p=$line[$i]; $q=$line[$i+1]; $th = 7.4 - $i*0.7
      $py = if ($m) { 104 - $p[1] } else { $p[1] }; $qy = if ($m) { 104 - $q[1] } else { $q[1] }
      Seg $lim $p[0] $py $q[0] $qy $th 'bone'
    }
  }
  [void]$L.Add($lim)
  # the vertebrae: a knob on the limb's back at every joint, and a line across it
  $vt = NewGrid $W $H
  foreach ($m in 0,1) {
    for ($i=1;$i -lt $line.Count-1;$i++){
      $p=$line[$i]; $y = if ($m) { 104 - $p[1] } else { $p[1] }
      Ellipse $vt ($p[0]+2.6) $y 2 1.6 'bone'; Seg $vt ($p[0]-2.2) $y ($p[0]+1.6) $y 1 'etch'
    }
  }
  [void]$L.Add($vt)
  # the crack of light down each limb
  $cr = NewGrid $W $H
  foreach ($m in 0,1) {
    for ($i=1;$i -lt $line.Count-2;$i++){
      $p=$line[$i]; $q=$line[$i+1]
      $py = if ($m) { 104 - $p[1] } else { $p[1] }; $qy = if ($m) { 104 - $q[1] } else { $q[1] }
      Seg $cr ($p[0]-0.6) $py ($q[0]-0.6) $qy 1 $(if ($p3) { 'core' } else { 'glowdim' })
    }
    if ($p3) { foreach ($p in $line[1..4]) { $y = if ($m) { 104 - $p[1] } else { $p[1] }; Px $cr ($p[0]-0.6) $y 'hot' } }
  }
  [void]$L.Add($cr)
  # the horned tips, curling forward, where the string is tied
  $tp = NewGrid $W $H
  foreach ($m in 0,1) {
    $y0 = if ($m) { 102 } else { 2 }; $s = if ($m) { -1 } else { 1 }
    Poly $tp @(2.5,($y0+1.5*$s), 4.5,($y0-1.5*$s), 8.5,($y0-2*$s), 10.5,($y0-0.5*$s), 7,($y0+0.5*$s), 4.5,($y0+3*$s)) 'bone'
    Px $tp 10.5 ($y0-0.5*$s) 'talon'
  }
  [void]$L.Add($tp)
  # the grip wrapped in chain, a rune in it, the arrow rest above it
  $gp = NewGrid $W $H
  Poly $gp @(12,44, 19,44, 20.5,47, 20.5,57, 19,60, 12,60, 10.5,57, 10.5,47) 'bone'
  Poly $gp @(19,44, 24,42.5, 21,46) 'bone'
  [void]$L.Add($gp)
  $cord = NewGrid $W $H
  foreach ($y in 46,49,55,58) { Seg $cord 10.5 $y 20.5 ($y+1.5) 1.6 'chain' }
  Px $cord 15.5 52 $(if ($p3) { 'hot' } else { 'rune' })
  [void]$L.Add($cord)
  if ($p3) {
    $fl = NewGrid $W $H
    # small flames off the limbs' backs, flickering out of step
    $h = @(0,1,0,-1); $i = 0
    foreach ($q in @(@(15,16),@(20,30),@(20,74),@(15,88))) {
      $x = $q[0] + $h[($f + $i) % 4] * 0.8; $y = $q[1]
      Poly $fl @(($x-2),($y-1.6), ($x+3.5),$y, ($x-2),($y+1.6)) 'glowdim'; Px $fl ($x-0.5) $y 'glow'; $i++
    }
    [void]$L.Add($fl)
  }
  return ,$L
}
function RangerHand($p3,$f){
  $W=40; $H=16; $L = New-Object System.Collections.ArrayList
  $a = NewGrid $W $H
  Seg $a 7 8 31 8 5 'armor'
  [void]$L.Add($a)
  $b = NewGrid $W $H
  Poly $b @(17,5, 29,4.6, 30.5,8, 29,11.4, 17,11) 'bone'
  Seg $b 20 5.5 20 10.5 1 'etch'; Seg $b 27 5.2 27 10.8 1 'etch'
  Px $b 23.5 8 $(if ($p3) { 'core' } else { 'rune' })
  if ($p3) { Seg $b 18 6.5 22 9.5 1 'glow' }
  [void]$L.Add($b)
  $hand = NewGrid $W $H
  Ellipse $hand 33 8 2.8 3.2 'bone'
  Seg $hand 34.5 5.6 38 5.6 1.5 'bone'; Seg $hand 34.5 10.4 38 10.4 1.5 'bone'
  Px $hand 38.5 6.6 'talon'; Px $hand 38.5 9.4 'talon'
  [void]$L.Add($hand)
  $cap = NewGrid $W $H
  Ellipse $cap 5 8 4.6 4.6 'bone'
  Seg $cap 3 6 7 5 1 'etch'
  if ($p3) { Seg $cap 3 10 6 11 1 'glow' }
  [void]$L.Add($cap)
  return ,$L
}
# ---- Prototype-01 as a Summoner: its WHIP ARM and the HOOK at the whip's end (D-070), drawn apart
# from the body because the game moves them (PrototypeSummonerForm); the chain between them is the
# game's, a link at a time (PrototypeChainLash's links). Like the others, each lies along +x from its
# pivot on the MIDDLE row of its frame.
#   ARM (56x20 art per frame; pivot art (7,10) = PrototypeSummonerForm.ArmPivot (14,20)): a bone cap
#   over the shoulder, the coat's sleeve to a bone cuff with a rune, a bone fist round the whip's
#   handle -- a haft of bone with chain wound round it, and a ring at its end, art (53,10), 92 px
#   from the shoulder (HandleEnd), where the whip's chain is tied.
#   HOOK (16x12 art per frame; pivot art (2,6) = HookPivot (4,12), the ring the last link holds): a
#   shank of bone curving up into a barbed point, a back barb under it, a violet crack along it.
#   Phase 3: the crack burns and a flame licks off its back.
# And its CREATURES (PrototypeBoneHound, PrototypeBoneWing, PrototypeBoneTotem), drawn the same way
# -- their own outline and light, a _Glow sheet of their lights -- and saved beside their classes in
# Content/Projectiles/Bosses: 4 frames each, and 4 more burning (phase 3).
#   HOUND (34x22 art, running RIGHT, paws on the bottom row): a low hound of bone -- a horned wolf's
#   skull, a cage of ribs with a soul glinting in it, a tail of bone with a glowing tip -- 4 frames of
#   a gallop (the far legs darker, behind). Burning: flames along its back.
#   WING (24x18 art, flying RIGHT): a horned skull on two wings of bone and violet membrane (the far
#   one darker, behind), a short tail -- 4 frames of a wingbeat. Burning: the wings' edges burn.
#   TOTEM (16x40 art, standing): a column of vertebrae on a mound of broken ground, chain wound up
#   it, a rune in it, and on top a horned skull, its jaws open on a flame (art row 10 = the shots'
#   start, 20 px under its top: PrototypeBoneTotem.Jaws) -- 4 frames of the flame. Burning: the
#   column cracks with light.
function SummonerArm($p3,$f){
  $W=56; $H=20; $L = New-Object System.Collections.ArrayList
  $s = NewGrid $W $H
  Seg $s 9 10 24 10 6.5 'cloth'
  Poly $s @(20,6, 34,5.4, 35.5,7, 35.5,13, 34,14.6, 20,14) 'cloth'
  Seg $s 24 8 33 7.4 1 'fold'
  [void]$L.Add($s)
  $cf = NewGrid $W $H
  Poly $cf @(34.5,5, 38,4.6, 38.5,15.4, 34.5,15) 'bone'
  Px $cf 36.5 10 $(if ($p3) { 'core' } else { 'rune' })
  if ($p3) { Seg $cf 36.5 6 36.5 8 1 'glow' }
  [void]$L.Add($cf)
  $hd = NewGrid $W $H
  Poly $hd @(44,8, 51,8.6, 51,11.4, 44,12) 'bone'
  Ellipse $hd 53 10 2 2.4 'metal'
  [void]$L.Add($hd)
  $wr = NewGrid $W $H
  Seg $wr 46.5 7.8 47.5 12.2 1.4 'chain'; Seg $wr 49 8.2 50 11.8 1.4 'chain'
  Px $wr 53 10 $(if ($p3) { 'glow' } else { 'glowdim' })
  [void]$L.Add($wr)
  $fist = NewGrid $W $H
  Poly $fist @(38.5,6, 43,5.5, 45.5,8, 45.5,12.5, 43,14.5, 38.5,14) 'bone'
  Seg $fist 40.5 8.5 44 8.5 1 'etch'; Seg $fist 40.5 11.5 44 11.5 1 'etch'
  [void]$L.Add($fist)
  $cap = NewGrid $W $H
  Poly $cap @(2,6, 8,3.5, 13,6, 12,12, 4,12.5) 'bone'
  Seg $cap 4 8 10 6 1 'etch'
  if ($p3) { Seg $cap 6 11 10 8 1 'glow' }
  [void]$L.Add($cap)
  return ,$L
}
function SummonerHook($p3,$f){
  $W=16; $H=12; $L = New-Object System.Collections.ArrayList
  $r = NewGrid $W $H
  Ellipse $r 2.2 6 1.8 2.2 'metal'
  [void]$L.Add($r)
  $hk = NewGrid $W $H
  Poly $hk @(3.5,3.6, 10,3.4, 12,2, 13.4,0, 15.8,1, 15.2,5.2, 12.8,8.4, 3.5,8.4) 'bone'
  Poly $hk @(8.5,8, 12,11.6, 13,8) 'bone'
  [void]$L.Add($hk)
  $c = NewGrid $W $H
  Seg $c 5 6 12 5.6 1 $(if ($p3) { 'core' } else { 'glowdim' })
  Px $c 14.6 1.2 'talon'; Px $c 12 10 'talon'
  if ($p3) { Px $c 8 6 'hot'; Poly $c @(6.5,4.6, 8,1.6, 9.5,4.4) 'glowdim'; Px $c 8 3.4 'glow' }
  [void]$L.Add($c)
  return ,$L
}
function BoneHound($p3,$f){
  $W=34; $H=22; $L = New-Object System.Collections.ArrayList
  $by = @(0,-1,0,0)[$f]
  # the legs, by frame: (knee, paw) for the front and the back pair; the far pair half a stride on
  $legs = @(
    @(@(25,16),@(29,20.5),@(5,16),@(2,20.5)),
    @(@(24,15),@(21,19),@(7,15),@(12,19)),
    @(@(19,16),@(17,20.5),@(12,16),@(14,20.5)),
    @(@(23,16),@(24,20.5),@(7,16),@(6,20.5)))
  $far = $legs[($f + 2) % 4]; $near = $legs[$f]
  $fl = NewGrid $W $H
  foreach ($q in @(@(21,(12+$by),$far[0],$far[1]),@(9,(12+$by),$far[2],$far[3]))) {
    Seg $fl $q[0] $q[1] $q[2][0] $q[2][1] 2.2 'metal'; Seg $fl $q[2][0] $q[2][1] $q[3][0] $q[3][1] 1.8 'metal'
  }
  [void]$L.Add($fl)
  # the tail, the pelvis, the cage of ribs and the neck
  $b = NewGrid $W $H
  Seg $b 6 (8.5+$by) 3.5 (6+$by) 1.8 'bone'; Seg $b 3.5 (6+$by) 1.5 (3+$by) 1.4 'bone'
  Ellipse $b 8 (9.5+$by) 3 2.4 'bone'
  Seg $b 8 (9+$by) 22 (8+$by) 2.4 'bone'
  Ellipse $b 15 (10.5+$by) 6.5 4.2 'bone'
  Seg $b 21 (8+$by) 26 (7+$by) 3 'bone'
  [void]$L.Add($b)
  $in = NewGrid $W $H
  Ellipse $in 15 (11+$by) 4.6 2.6 $(if ($p3) { 'glowdim' } else { 'shadow' })
  foreach ($x in 12,15,18) { Seg $in $x (8.5+$by) $x (13.5+$by) 1 'bone' }
  Px $in 13.5 (11+$by) $(if ($p3) { 'hot' } else { @('glow','glowdim','glow','core')[$f] })
  Px $in 1 (2+$by) $(if ($p3) { 'hot' } else { @('glow','glowdim','glowdim','glow')[$f] })
  [void]$L.Add($in)
  # the near legs, in front
  $nl = NewGrid $W $H
  foreach ($q in @(@(21,(12+$by),$near[0],$near[1]),@(9,(12+$by),$near[2],$near[3]))) {
    Seg $nl $q[0] $q[1] $q[2][0] $q[2][1] 2.4 'bone'; Seg $nl $q[2][0] $q[2][1] $q[3][0] $q[3][1] 2 'bone'
    Px $nl ($q[3][0]+1) $q[3][1] 'talon'
  }
  [void]$L.Add($nl)
  # the skull: a wolf's, snout to the right, a horn swept back, its jaw and teeth, its eye
  $sk = NewGrid $W $H
  Poly $sk @(24,(4.5+$by), 29,(4+$by), 33,(6.5+$by), 33.5,(8.5+$by), 30,(9.5+$by), 27,(11+$by), 24,(9.5+$by)) 'bone'
  Poly $sk @(26,(10+$by), 32,(9.6+$by), 31,(11.8+$by), 27,(12.2+$by)) 'bone'
  Poly $sk @(25,(5+$by), 22,(1+$by), 20.5,(0.5+$by), 23,(3.8+$by)) 'bone'
  Seg $sk 28 (8.2+$by) 32.5 (8.4+$by) 1 'etch'
  [void]$L.Add($sk)
  $ey = NewGrid $W $H
  Px $ey 27 (6.5+$by) $(if ($p3) { 'hot' } else { 'glow' }); Px $ey 30 (10+$by) 'talon'; Px $ey 32 (9.8+$by) 'talon'
  [void]$L.Add($ey)
  if ($p3) {
    $fire = NewGrid $W $H
    $i = 0
    foreach ($x in 10,15,20) {
      $tall = 3.5 + @(0,1,0,-1)[($f + $i) % 4]
      Poly $fire @(($x-1.6),(7+$by), $x,(7-$tall+$by), ($x+1.6),(7+$by)) 'glowdim'; Px $fire $x (6+$by) 'glow'; $i++
    }
    [void]$L.Add($fire)
  }
  return ,$L
}
function BoneWing($p3,$f){
  $W=24; $H=18; $L = New-Object System.Collections.ArrayList
  # each frame: elbow, tip, and the trailing edge back to the body
  $wf = @(
    @(@(8,1.5),@(1,0.5),@(2,8),@(9,10)),
    @(@(6,4),@(0.5,5),@(1.5,11),@(9,11.5)),
    @(@(7,13),@(1.5,17),@(7,17.5),@(11,12.5)),
    @(@(6,7),@(0.5,9),@(3,14),@(9,12)))[$f]
  # (the near membrane is soul-light, in the glow sheet: dark cloth there read as a fish's fin,
  # 2026-12-18; the far one is dark, behind)
  foreach ($side in 'far','near') {
    $o = if ($side -eq 'far') { @(2,-1) } else { @(0,0) }
    $mem = if ($side -eq 'far') { 'cloth' } else { 'glowdim' }; $bn = if ($side -eq 'far') { 'metal' } else { 'bone' }
    $S = @((12+$o[0]),(8+$o[1])); $E = @(($wf[0][0]+$o[0]),($wf[0][1]+$o[1])); $T = @(($wf[1][0]+$o[0]),($wf[1][1]+$o[1]))
    $A = @(($wf[2][0]+$o[0]),($wf[2][1]+$o[1])); $B = @(($wf[3][0]+$o[0]),($wf[3][1]+$o[1]))
    $m = NewGrid $W $H
    Poly $m @($S[0],$S[1], $E[0],$E[1], $T[0],$T[1], $A[0],$A[1], $B[0],$B[1]) $mem
    [void]$L.Add($m)
    $g = NewGrid $W $H
    Seg $g $S[0] $S[1] $E[0] $E[1] 1.8 $bn; Seg $g $E[0] $E[1] $T[0] $T[1] 1.2 $bn; Seg $g $E[0] $E[1] $A[0] $A[1] 1 $bn
    if ($p3 -and $side -eq 'near') { Seg $g $T[0] $T[1] $A[0] $A[1] 1 'glowdim'; Px $g $T[0] $T[1] 'glow' }
    [void]$L.Add($g)
  }
  # the tail and the skull, horned, facing right
  $sk = NewGrid $W $H
  Seg $sk 12 9.5 6 11 1.6 'bone'; Seg $sk 6 11 2.5 13 1 'bone'
  Poly $sk @(12,5.5, 17,4.5, 21,6.5, 23,9.5, 20.5,11.5, 16,12.5, 12.5,11) 'bone'
  Poly $sk @(14.5,5.5, 11.5,1.5, 10,0.5, 11,3, 12.8,6) 'bone'
  Seg $sk 17 10.6 22 10.2 1 'etch'
  [void]$L.Add($sk)
  $ey = NewGrid $W $H
  Box $ey 16.5 7 18.5 9 'shadow'
  Px $ey 17.5 8 $(if ($p3) { 'hot' } else { 'glow' }); Px $ey 21 11 'talon'; Px $ey 19 11.4 'talon'
  Px $ey 2 13.5 $(if ($p3) { 'glow' } else { @('glowdim','glow','glowdim','glow')[$f] })
  [void]$L.Add($ey)
  return ,$L
}
function BoneTotem($p3,$f){
  $W=16; $H=40; $L = New-Object System.Collections.ArrayList
  # the mound of broken ground it stands in, shards of bone in it
  $md = NewGrid $W $H
  Poly $md @(0.5,39.5, 2,35.5, 5,33.8, 11,33.8, 14,35.5, 15.5,39.5) 'armor'
  [void]$L.Add($md)
  $sh = NewGrid $W $H
  Poly $sh @(2,39.5, 3,35, 4.5,39.5) 'bone'; Poly $sh @(11.5,39.5, 13,36, 14.2,39.5) 'bone'
  [void]$L.Add($sh)
  # the column: a dark core, vertebrae up it with a spike either side, chain wound round it, a rune
  $cl = NewGrid $W $H
  Seg $cl 8 13 8 34 3.2 'armor'
  [void]$L.Add($cl)
  $vt = NewGrid $W $H
  foreach ($y in 31,26.5,22,17.5) {
    Ellipse $vt 8 $y 4.2 2.2 'bone'; Seg $vt 5 $y 11 $y 1 'etch'
    Poly $vt @(4,$y, 1.5,($y-2.2), 4.6,($y-1.2)) 'bone'; Poly $vt @(12,$y, 14.5,($y-2.2), 11.4,($y-1.2)) 'bone'
  }
  [void]$L.Add($vt)
  $ch = NewGrid $W $H
  Seg $ch 3.5 31 12.5 24 1.4 'chain'; Seg $ch 12.5 24 3.5 18.5 1.4 'chain'
  Px $ch 8 22 $(if ($p3) { 'hot' } else { @('rune','glow','rune','glowdim')[$f] })
  if ($p3) { Seg $ch 8 14 8 33 1 'glowdim'; Px $ch 8 26.5 'glow'; Px $ch 8 17.5 'glow' }
  [void]$L.Add($ch)
  # the skull on top: horned, facing out, its eyes lit, its jaws open on a flame
  $sk = NewGrid $W $H
  Poly $sk @(3.5,5, 5,2.5, 8,1.5, 11,2.5, 12.5,5, 12.5,9, 10.5,11.5, 8,12.5, 5.5,11.5, 3.5,9) 'bone'
  Poly $sk @(3.8,5, 0.6,1.6, 0.6,0.6, 2.8,2, 4.8,3.4) 'bone'; Poly $sk @(12.2,5, 15.4,1.6, 15.4,0.6, 13.2,2, 11.2,3.4) 'bone'
  # its face: two dark sockets, a nose, a wide mouth low in the jaw (a flame over the face read as a
  # goblet, 2026-12-18)
  Box $sk 4 4 6 6 'shadow'; Box $sk 10 4 12 6 'shadow'; Px $sk 8 7 'shadow'
  Box $sk 5 9 11 11 'shadow'; Px $sk 6 9 'talon'; Px $sk 10 9 'talon'; Px $sk 8 9 'talon'
  [void]$L.Add($sk)
  $fl = NewGrid $W $H
  Px $fl 5 5 $(if ($p3) { 'hot' } else { 'glow' }); Px $fl 11 5 $(if ($p3) { 'hot' } else { 'glow' })
  # the flame out of its mouth (art row 10 = the shots' start, 20 px under its top)
  $lean = @(0,0.5,0,-0.5)[$f]; $tall = @(0,1,0.5,1)[$f] + $(if ($p3) { 1.5 } else { 0 })
  Poly $fl @(6,11, (7.5+$lean),(8.5-$tall), 8,9.6, (8.6+$lean),(8-$tall), 10,11) 'glow'
  Px $fl 8 10 'hot'
  if ($p3) { Px $fl 5 3 'glowdim'; Px $fl 11 3 'glowdim' }
  [void]$L.Add($fl)
  return ,$L
}
$Outline = '120E1A'
$wNoRim = @('hot','core','glow','glowdim','rune','talon','seal','sealhot'); $wGlow = @('hot','core','glow','glowdim','rune')
$projDir = Join-Path $repoRoot "Content\Projectiles\Bosses"
# Each piece holds 'per' frames as it starts and as many more for phase 3, stacked.
foreach ($piece in @(@{n='Prototype01_WarriorArm'; W=50; H=20; draw=${function:WarriorArm}}, @{n='Prototype01_WarriorBlade'; W=98; H=24; draw=${function:WarriorBlade}},
                     @{n='Prototype01_MageArm'; W=46; H=20; draw=${function:MageArm}}, @{n='Prototype01_MageStaff'; W=112; H=24; draw=${function:MageStaff}},
                     @{n='Prototype01_MageTome'; W=30; H=24; per=4; draw=${function:MageTome}},
                     @{n='Prototype01_RangerArm'; W=46; H=20; draw=${function:RangerArm}}, @{n='Prototype01_RangerBow'; W=28; H=104; draw=${function:RangerBow}},
                     @{n='Prototype01_RangerHand'; W=40; H=16; draw=${function:RangerHand}},
                     @{n='Prototype01_SummonerArm'; W=56; H=20; draw=${function:SummonerArm}}, @{n='Prototype01_SummonerHook'; W=16; H=12; draw=${function:SummonerHook}},
                     @{n='PrototypeBoneHound'; tag='Prototype01_Summoner'; W=34; H=22; per=4; draw=${function:BoneHound}; dir=$projDir},
                     @{n='PrototypeBoneWing'; tag='Prototype01_Summoner'; W=24; H=18; per=4; draw=${function:BoneWing}; dir=$projDir},
                     @{n='PrototypeBoneTotem'; tag='Prototype01_Summoner'; W=16; H=40; per=4; draw=${function:BoneTotem}; dir=$projDir})) {
  # A creature goes by its form's name for ETERNIA_ONLY (tag), and is saved beside its class (dir).
  $only = if ($piece.tag) { $piece.tag } else { $piece.n }
  if ($env:ETERNIA_ONLY -and $only -notlike "$($env:ETERNIA_ONLY)*") { continue }
  $into = if ($piece.dir) { $piece.dir } else { $dir }
  $per = if ($piece.per) { $piece.per } else { 1 }; $total = $per * 2
  $sheet = New-Object System.Drawing.Bitmap ($piece.W*2),($piece.H*2*$total)
  $glowSheet = New-Object System.Drawing.Bitmap ($piece.W*2),($piece.H*2*$total)
  $gr=[System.Drawing.Graphics]::FromImage($sheet); $gg=[System.Drawing.Graphics]::FromImage($glowSheet)
  for ($fr=0; $fr -lt $total; $fr++) {
    $out = ComposeFlat (& $piece.draw ($fr -ge $per) ($fr % $per)) $pal01 $wNoRim $wGlow $piece.W $piece.H
    $gr.DrawImageUnscaled($out[0], 0, $fr*$piece.H*2); $gg.DrawImageUnscaled($out[1], 0, $fr*$piece.H*2)
    $out[0].Dispose(); $out[1].Dispose()
  }
  $gr.Dispose(); $gg.Dispose()
  SavePng $sheet (Join-Path $into ($piece.n + ".png")); $made += @{N=$piece.n;B=$sheet;F=$total}
  SavePng $glowSheet (Join-Path $into ($piece.n + "_Glow.png")); $made += @{N=($piece.n + "_Glow");B=$glowSheet;F=$total}
  Write-Host ("  {0,-24} {1}x{2}  ({3} frames, and its glow mask)" -f $piece.n,$sheet.Width,$sheet.Height,$total)
}

if (-not $env:ETERNIA_ONLY) {
# ---- boss-bar icons: the masks alone at 18x18 art
# 01: the bone cowl, its horns and broken crown, the black face and its one star of an eye
$g = NewGrid 18 18
Poly $g @(5.5,7, 3.5,4, 1.5,1.5, 4.5,3.5, 7,5.5) 'bone'
Poly $g @(12.5,7, 14.5,4, 16.5,1.5, 13.5,3.5, 11,5.5) 'bone'
Poly $g @(4,7, 6,3.5, 7.5,1.5, 8.5,4, 9.5,4, 10.5,1.5, 12,3.5, 14,7, 14,11, 12,14, 9,16.5, 6,14, 4,11) 'bone'
Poly $g @(6,7, 12,7, 12,10.5, 10.5,13, 9,14.5, 7.5,13, 6,10.5) 'shadow'
Box $g 8 4 9 5 'shadow'; Px $g 8 3 'glow'; Px $g 9 2 'glowdim'
Px $g 9 7 'glowdim'; Px $g 9 8 'glow'; Px $g 9 9 'hot'; Px $g 9 10 'glow'; Px $g 9 11 'glowdim'; Px $g 8 9 'glow'; Px $g 10 9 'glow'; Px $g 7 9 'glowdim'; Px $g 11 9 'glowdim'
$bmp = Finish $g $pal01 '120E1A' @('hot','core','glow','glowdim'); SavePng $bmp (Join-Path $dir "Prototype01_Head_Boss.png"); $made += @{N='Prototype01_Head_Boss';B=$bmp;F=1}
# 02: the same cowl made whole under a gold crown and its halo, the star of its eye gold
$g = NewGrid 18 18
for ($y=0;$y -lt 18;$y++){ for ($x=0;$x -lt 18;$x++){ $d=[Math]::Sqrt(($x+0.5-9)*($x+0.5-9)+($y+0.5-9)*($y+0.5-9)); if ($d -ge 7.3 -and $d -le 8.4) { Px $g $x $y 'halo' } } }
Poly $g @(5.5,8, 3.5,5.5, 2,3, 4.5,4.5, 7,6.5) 'bone'; Poly $g @(12.5,8, 14.5,5.5, 16,3, 13.5,4.5, 11,6.5) 'bone'
Poly $g @(4,8, 6,5.5, 12,5.5, 14,8, 14,11.5, 12,14.5, 9,16.5, 6,14.5, 4,11.5) 'bone'
Poly $g @(5,6.5, 5,2.5, 6.5,4, 8,1.2, 9.5,3.5, 11,1.2, 12.5,4, 14,2.5, 14,6.5) 'gold'; Px $g 9 4 'core'
Poly $g @(6,8, 12,8, 12,11, 10.5,13.5, 9,15, 7.5,13.5, 6,11) 'shadow'
Px $g 9 8 'glowdim'; Px $g 9 9 'glow'; Px $g 9 10 'hot'; Px $g 9 11 'glow'; Px $g 9 12 'glowdim'; Px $g 8 10 'glow'; Px $g 10 10 'glow'
Px $g 6 9 'gilt'; Px $g 6 10 'gilt'
$bmp = Finish $g $pal02 '120E14' @('hot','core','glow','glowdim','halo','gilt'); SavePng $bmp (Join-Path $dir "Prototype02_Head_Boss.png"); $made += @{N='Prototype02_Head_Boss';B=$bmp;F=1}

# ---- the core glow: a soft white ball, alpha stepping down in rings, every ring 2x2 blocks
$core = New-Object System.Drawing.Bitmap 32,32
for ($y=0;$y -lt 16;$y++){ for ($x=0;$x -lt 16;$x++){
  $d = [Math]::Sqrt(($x+0.5-8)*($x+0.5-8)+($y+0.5-8)*($y+0.5-8))
  $a = if ($d -le 2.5) { 255 } elseif ($d -le 4) { 200 } elseif ($d -le 5.5) { 130 } elseif ($d -le 7) { 70 } elseif ($d -le 8) { 30 } else { 0 }
  if ($a -eq 0) { continue }
  $col = [System.Drawing.Color]::FromArgb($a,255,255,255)
  $core.SetPixel($x*2,$y*2,$col); $core.SetPixel($x*2+1,$y*2,$col); $core.SetPixel($x*2,$y*2+1,$col); $core.SetPixel($x*2+1,$y*2+1,$col)
} }
SavePng $core (Join-Path $dir "PrototypeCore.png"); $made += @{N='PrototypeCore';B=$core;F=1}

}
Montage $made (Join-Path $env:TEMP "eternia_bosses_preview.png") 2 3
Write-Host ("{0} boss sprites (preview: {1}\eternia_bosses_preview.png)" -f $made.Count,$env:TEMP)
