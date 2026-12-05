$ErrorActionPreference="Stop"
Add-Type -AssemblyName System.Drawing

# tools/gen_eternal.ps1 -- the Eternal (the mod's town NPC) at Terraria's pixel scale.
#
#   Content/NPCs/EternalNPC.png       40x1400: 25 frames of 40x56, the 1.4 town-NPC layout
#   Content/NPCs/EternalNPC_Head.png  28x28: the map / housing icon
#
# Frame roles, the 1.4 layout for a 25-frame town NPC (ExtraFramesCount 9, AttackFrameCount 4):
#     0        standing
#     1        falling
#     2-15     walking (14)
#     16       sitting
#     17-20    talking / reacting
#     21-24    attacking: wind-up, wind-up, throw, release
# Vanilla NPC sheets face LEFT (the Guide's throwing arm reaches x=0): the front is the low x.
#
# WHAT THE ETERNAL IS (owner, 2026-12-05; docs/DECISIONES.md D-050): a being WITHOUT FORM that
# makes you wonder, drawn in ITS OWN palette -- the fourteen colours in $pal, the ones it has
# had since 2026-09-10, and no others. No body under the shroud: no shoulders, arms, hands,
# waist, legs or feet. It does not stand on the ground; it floats. Nothing gold.
#
# History:
#   2026-09-10  a hooded keeper in the mod's violet with a leather mantle and sash, carrying a
#               caged soul-light; redrawn at 2x and facing left (the first sheet was 1x, faced
#               right and showed a walking pose in every frame).
#   2026-12-05  redrawn as a robed man: a gold-rimmed hood, capelet, cape, belt, boots, a glove
#               and a brass lantern. REJECTED by the owner the same day: "el eternal tiene que
#               ser un ser que no tiene forma y tiene que generar misterio con la misma paleta
#               de colores". Do not give it a body again.
#   2026-12-05  this drawing:
#     - a deep cowl whose brim overhangs a void; in the void two calm lights and nothing else;
#     - no neck, no shoulders: the cowl drapes straight into a body of smoke that trails back
#       and ends in ONE tail, the way a spirit ends (four strands side by side read as legs),
#       with two threads under its front; every strand breaks into specks at its end, and
#       nothing reaches the ground line (texture row 53);
#     - its edges are never still: each walking frame ripples them, the tail flicks, and motes
#       of soul rise under it and go out;
#     - no arm: a thin tendril of shadow reaches out of it to the lantern's leather loop (in
#       the wind-up it comes out of its back instead -- it has no side it must reach from);
#     - dark at its heart. The only light on it is the crown of the cowl, the rim over the
#       void, and what the soul it carries throws on its front: the tones rise with nearness
#       to the lantern, so it is lit only by the light it holds;
#     - the lantern: a worn leather loop, a dark cage, the soul white at its heart -- still
#       the one bright thing (the sprite test counts it and wants it on the left).
#   The tones are picked from the palette by rule (Shade); Finish only scales them to 2x, so
#   no colour outside $pal can appear.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_eternal.ps1

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath)
$outDir = Join-Path $repoRoot "Content\NPCs"
. (Join-Path $repoRoot "tools\sprite-kit.ps1")     # NewGrid, Px, Finish (as a 2x blit), Stack, SavePng

$pal = @{
  O='0A0812'; S='1C1630'; K='2E2648'; M='4A3E68'; H='6E6090'; W='9C90B8'   # the shroud, darkest to lightest
  B0='463C26'; B='6A5A3A'; B1='8E7C56'                                     # worn leather: the lantern's loop
  A0='8C7CC8'; A='C8B8FF'; A1='E8E0FF'; L='FFFFFF'                         # the soul-light, and its eyes
  F='120E20'                                                                # the void inside the cowl
}
$allKeys = @($pal.Keys)                 # every key is drawn as it is: no outline, no shading added
$ladder = @('O','S','K','M','H','W')

function In($m,$x,$y){ $x -ge 0 -and $y -ge 0 -and $x -lt $m.GetLength(0) -and $y -lt $m.GetLength(1) -and $m[$x,$y] }
function MarkPx($m,$x,$y){ $x=[int][Math]::Floor($x); $y=[int][Math]::Floor($y); if ($x -ge 0 -and $y -ge 0 -and $x -lt $m.GetLength(0) -and $y -lt $m.GetLength(1)) { $m[$x,$y] = $true } }

# A strand of smoke: from ($x,$y) at angle $a (0 = straight down, + = toward the back), bending
# by $curl per pixel, $w0 wide at its root and thinning; its last fifth breaks into specks.
function Strand($m,$dust,[double]$x,[double]$y,[double]$a,[double]$curl,[double]$len,[double]$w0){
  $n = [int]($len/0.5)
  for ($i=0;$i -le $n;$i++){
    $t = $i*0.5/$len
    if ($t -gt 0.8) { if (($i % 3) -eq 1) { MarkPx $dust $x $y } }
    else { $w = $w0*(1-$t*1.05) + 0.5; for ($xx=$x-$w/2; $xx -lt $x+$w/2; $xx+=0.5){ MarkPx $m $xx $y } }
    $a += $curl*0.5; $x += [Math]::Sin($a)*0.5; $y += [Math]::Cos($a)*0.5
  }
}

# The tones of the shroud $m into $g. $vx,$vy,$vrx,$vry: the cowl's opening (a void); $crownY:
# rows above it are the cowl, whose top catches the light; $root: rows from it down are smoke,
# with no hard edge; $lc: the lantern's centre (or $null), whose light lifts the tones near it.
function Shade($g,$m,$vx,$vy,$vrx,$vry,$crownY,$root,$lc){
  $w=$m.GetLength(0); $h=$m.GetLength(1)
  for ($y=0;$y -lt $h;$y++){ for ($x=0;$x -lt $w;$x++){
    if (-not $m[$x,$y]) { continue }
    $gl = Glow $lc $x $y
    $ev = [Math]::Pow(($x+0.5-$vx)/$vrx,2) + [Math]::Pow(($y+0.5-$vy)/$vry,2)
    if ($ev -le 1.0) { $g[$x,$y] = 'F'; continue }
    $edgeP = -not (In $m ($x-1) $y) -or -not (In $m ($x+1) $y) -or -not (In $m $x ($y-1)) -or -not (In $m $x ($y+1))
    if ($edgeP) {
      if ($ev -le 1.9 -and $x+0.5 -lt $vx) { $g[$x,$y] = 'O' }                              # the void opens to the front
      elseif ($y -ge $root) { $g[$x,$y] = if ($gl -gt 0.9) { 'K' } else { 'S' } }          # smoke: a soft edge
      else { $g[$x,$y] = if ($gl -gt 1.5) { 'S' } else { 'O' } }
      continue
    }
    $up=1; while (In $m $x ($y-$up)) { $up++ }
    $lf=1; while (In $m ($x-$lf) $y) { $lf++ }
    $rt=1; while (In $m ($x+$rt) $y) { $rt++ }
    $dn=1; while (In $m $x ($y+$dn)) { $dn++ }
    $v = 2.3
    if ($y -lt $crownY -and $up -le 2) { $v += 1.6 } elseif ($y -lt $crownY -and $up -le 3) { $v += 0.7 }   # the crown
    if ($ev -le 1.75 -and $y+0.5 -lt $vy+0.5) { $v = 3.6 + 0.6*[int]($y+0.5 -lt $vy-1.5) }   # the rim over the void
    elseif ($ev -le 1.75) { $v = 1.6 }                                                         # its lower lip, in shadow
    if ($rt -le 2) { $v -= 1.0 }                                                               # the side away from the light
    if ([Math]::Min([Math]::Min($up,$lf),[Math]::Min($rt,$dn)) -ge 3 -and $y -ge $crownY) { $v -= 0.7 }   # dark at the heart
    if ($y -ge $root) { $v -= 0.4 }
    $v += $gl
    $g[$x,$y] = $ladder[[int][Math]::Max(1,[Math]::Min(5,[Math]::Round($v)))]
  } }
}
function Glow($lc,$x,$y){
  if ($null -eq $lc) { return 0.0 }
  $d = [Math]::Sqrt([Math]::Pow($x+0.5-$lc[0],2) + [Math]::Pow($y+0.5-$lc[1],2))
  return 2.7*[Math]::Pow([Math]::Max(0, 1 - $d/8.5),1.2)
}

# The shroud's two edges, row by row (art grid 20x28): a cowl whose brim overhangs the void,
# draping straight into the smoke -- no neck, no shoulders, no waist.
$edge = @{
   2=@(9.2,11.2);  3=@(7.8,12.8);  4=@(6.6,13.8);  5=@(5.6,14.4);  6=@(5.0,14.8)
   7=@(5.0,15.0);  8=@(5.2,15.0);  9=@(5.4,15.2); 10=@(5.6,15.2); 11=@(6.0,15.4)
  12=@(6.6,15.6); 13=@(6.8,15.8); 14=@(6.8,16.0); 15=@(7.0,16.0); 16=@(7.4,16.0)
  17=@(8.0,15.8); 18=@(8.8,15.4)
}

# One frame. bob/drop: lifts or settles it; ph: the phase of its ripple; lean: the cowl leans
# (+ = back); trail: the smoke drifts back; sa/scurl/slen: where the tail goes and how it
# curls; lx/ly: the lantern's centre; tx/ty: where the tendril leaves the shroud.
function DrawEternal($p){
  $g = NewGrid 20 28
  $m = New-Object 'bool[,]' 20,28
  $dust = New-Object 'bool[,]' 20,28
  $dy = $p.bob + $p.drop; $ph = $p.ph
  # --- the shroud, its edges never quite still ---------------------------------------------
  foreach ($y in 2..18) {
    $k = [Math]::Max(0,(18 - $y)/16.0)               # the lean moves the cowl most
    $body = [Math]::Max(0,($y - 10)/8.0)             # the ripple and the drift move the smoke most
    $L = $edge[$y][0] + $p.lean*$k + $p.trail*$body*$body + 0.45*$body*[Math]::Sin(0.9*$y + $ph)
    $R = $edge[$y][1] + $p.lean*$k + $p.trail*$body*1.3 + 0.45*$body*[Math]::Sin(0.8*$y + $ph + 2.0)
    for ($x=0;$x -lt 20;$x++){ if ($x+0.5 -ge $L -and $x+0.5 -le $R) { MarkPx $m $x ($y+$dy) } }
  }
  # --- below it nothing but smoke: one tail, and two threads that give out ------------------
  $root = 18.2 + $dy
  Strand $m $dust (12.2+$p.trail) $root $p.sa $p.scurl (7.4+$p.slen+0.5*[Math]::Sin($ph)) 6.2
  if (-not $p.nothreads) {
    Strand $m $dust (9.4+$p.trail*0.6) ($root+0.2) (0.15+$p.sa*0.3) (0.06*[Math]::Sin($ph+1.0)) 3.4 1.4
    Strand $m $dust (11.2+$p.trail*0.8) ($root+0.6) (0.25+$p.sa*0.3) (0.06*[Math]::Sin($ph+2.4)) 3.0 1.2
  }
  # --- the tendril that holds the light: shadow reaching out, not an arm -------------------
  $lx = $p.lx; $ly = $p.ly
  $t0x = $p.tx; $t0y = $p.ty + $dy
  $hx = $lx + 0.5; $hy = $ly - 3.5
  $cx = ($t0x + $hx)/2 + $p.tbx; $cy = [Math]::Min($t0y,$hy) - 2.6 + $p.tby
  $tend = New-Object 'bool[,]' 20,28
  for ($i=0;$i -le 30;$i++){ $t=$i/30.0
    $x = (1-$t)*(1-$t)*$t0x + 2*(1-$t)*$t*$cx + $t*$t*$hx
    $y = (1-$t)*(1-$t)*$t0y + 2*(1-$t)*$t*$cy + $t*$t*$hy
    if (-not (In $m ([int][Math]::Floor($x)) ([int][Math]::Floor($y)))) { MarkPx $tend $x $y }
  }
  # --- tone --------------------------------------------------------------------------------
  $lc = @(($lx + 0.5), ($ly + 0.5))
  $vx = $p.vx; $vy = 8.4 + $dy
  Shade $g $m $vx $vy 2.3 2.9 (12+$dy) $root $lc
  for ($y=0;$y -lt 28;$y++){ for ($x=0;$x -lt 20;$x++){
    if ($g[$x,$y] -ne '') { continue }
    $gl = Glow $lc $x $y
    if ($dust[$x,$y]) { $g[$x,$y] = if ($gl -gt 0.6) { 'K' } else { 'S' } }
    elseif ($tend[$x,$y]) { $g[$x,$y] = if ($gl -gt 1.4) { 'H' } elseif ($gl -gt 0.7) { 'M' } else { 'K' } }
  } }
  # --- the two calm lights in the void ------------------------------------------------------
  $ex = [int][Math]::Floor($vx - 1.2); $ey = [int][Math]::Floor($vy)
  $eye = if ($p.eyes -eq 'closed') { 'S' } else { 'A' }
  Px $g $ex $ey $eye; Px $g ($ex+2) $ey $eye
  # --- motes of soul rising under it --------------------------------------------------------
  foreach ($q in $p.motes) { if ((At $g $q[0] $q[1]) -eq '') { Px $g $q[0] $q[1] 'A0' } }
  # --- the lantern: a worn leather loop, a dark cage, the soul white at its heart ------------
  Px $g $lx ($ly-3) 'B1'; Px $g $lx ($ly-4) 'B'
  Px $g ($lx-1) ($ly-2) 'O'; Px $g $lx ($ly-2) 'K'; Px $g ($lx+1) ($ly-2) 'O'
  for ($y=$ly-1;$y -le $ly+2;$y++){ Px $g ($lx-2) $y 'K'; Px $g ($lx+2) $y 'K'; for ($x=$lx-1;$x -le $lx+1;$x++){ Px $g $x $y 'A' } }
  Px $g ($lx-2) ($ly-1) 'O'; Px $g ($lx+2) ($ly-1) 'O'; Px $g ($lx-2) ($ly+2) 'O'; Px $g ($lx+2) ($ly+2) 'O'
  Px $g $lx $ly 'L'; Px $g $lx ($ly+1) 'A1'; Px $g ($lx-1) $ly 'A1'
  Px $g ($lx+1) ($ly+2) 'A0'; Px $g ($lx-1) ($ly+2) 'A0'
  Px $g ($lx-1) ($ly+3) 'O'; Px $g $lx ($ly+3) 'O'; Px $g ($lx+1) ($ly+3) 'O'
  if ($p.pulse) { Px $g ($lx+1) $ly 'A1'; Px $g ($lx-1) ($ly+1) 'A1' }                    # the soul breathes
  if ($p.orb) { Px $g 0 12 'L'; Px $g 1 12 'A1'; Px $g 0 11 'A'; Px $g 0 13 'A0'; Px $g 2 12 'A0' }   # the light let go
  return ,$g
}

# Two motes on a slow rise: $u counts frames; each lives 12 of every 14, rising and drifting back.
function Motes($u){
  $out = @()
  for ($k=0;$k -lt 2;$k++){ $v = ($u + 7*$k) % 14; if ($v -lt 12) { $out += ,@((10 + 5*$k + [int][Math]::Floor($v/4)), (26 - [int][Math]::Floor($v/2.8))) } }
  return ,$out
}

# Each frame's pose (the roles in the header).
function Pose($f){
  $p = @{ bob=0; drop=0; ph=0.6; lean=0.0; trail=0.0; vx=7.2
          lx=3; ly=16; tx=7.0; ty=13.8; tbx=0; tby=0
          sa=0.45; scurl=0.10; slen=0; nothreads=$false
          eyes=''; pulse=$false; orb=$false; motes=(Motes 3) }
  if ($f -eq 1) {                                                  # falling: the tail streams up behind
    $p.ph=2.0; $p.lean=0.4; $p.ly=13; $p.ty=12.6; $p.sa=1.35; $p.scurl=0.16; $p.slen=-1.6; $p.nothreads=$true
    $p.motes=@(@(8,21),@(13,22))
  } elseif ($f -ge 2 -and $f -le 15) {                             # gliding: one slow cycle over 14 frames
    $ph = ($f-2)/14.0*2*[Math]::PI
    $p.ph = $ph
    $p.bob = if ([Math]::Sin($ph) -gt 0.3) { -1 } else { 0 }
    $p.lean = -0.5; $p.trail = 0.3; $p.vx = 7.0
    $p.sa = 0.7 + 0.12*[Math]::Sin($ph); $p.scurl = 0.07 + 0.05*[Math]::Sin($ph+1.5); $p.slen = 0.2
    $sw = $ph - 1.2                                                # the lantern swings a beat behind
    $p.lx = 3 + [int][Math]::Round([Math]::Sin($sw)*0.7); $p.ly = 16 + [int][Math]::Round([Math]::Cos($sw)*0.6)
    $p.motes = Motes ($f-2)
  } elseif ($f -eq 16) {                                           # seated: the tail curls forward over the seat
    $p.drop=1; $p.ly=14; $p.ty=12.8; $p.sa=-0.95; $p.scurl=-0.04; $p.slen=-0.8; $p.nothreads=$true
    $p.motes=@(@(2,25),@(16,24))
  } elseif ($f -ge 17 -and $f -le 20) {                            # talking: the light breathes; a blink
    $p.ph = 0.6 + ($f-17)*0.5
    $p.pulse = (($f % 2) -eq 1); if ($f -eq 19) { $p.eyes='closed' }
    $p.motes = Motes (3 + ($f-17)*2)
  }
  elseif ($f -eq 21) { $p.lean=0.5; $p.lx=5; $p.ly=15; $p.tx=7.2; $p.ty=13.4 }                                     # drawing the light in
  elseif ($f -eq 22) { $p.lean=0.9; $p.lx=16; $p.ly=5; $p.tx=14.4; $p.ty=9.8; $p.tbx=1.4; $p.tby=0.4 }             # up, out of its back
  elseif ($f -eq 23) { $p.lean=-1.2; $p.trail=1.0; $p.vx=6.4; $p.lx=2; $p.ly=12; $p.tx=6.4; $p.ty=12.4; $p.sa=0.8 } # the throw
  elseif ($f -eq 24) { $p.lean=-0.5; $p.trail=0.4; $p.lx=3; $p.ly=15; $p.orb=$true }                                # release
  return $p
}

$frames = @()
for ($f=0;$f -lt 25;$f++){ $frames += ,(Finish (DrawEternal (Pose $f)) $pal $pal.O $allKeys) }
$sheet = Stack $frames
SavePng $sheet (Join-Path $outDir "EternalNPC.png")

# --- the map / housing icon: the cowl, the void and its two lights, the smoke giving out; 14x14 art
$ig = NewGrid 14 14
$im = New-Object 'bool[,]' 14,14
$idust = New-Object 'bool[,]' 14,14
$iedge = @{ 1=@(5.6,8.2); 2=@(4.4,9.8); 3=@(3.4,10.8); 4=@(2.6,11.6); 5=@(2.0,12.0); 6=@(1.8,12.2)
            7=@(2.0,12.4); 8=@(2.4,12.4); 9=@(3.0,12.6); 10=@(3.6,12.6); 11=@(4.4,12.4) }
foreach ($y in 1..11) { for ($x=0;$x -lt 14;$x++){ if ($x+0.5 -ge $iedge[$y][0] -and $x+0.5 -le $iedge[$y][1]) { $im[$x,$y] = $true } } }
Strand $im $idust 8.4 11.6 0.6 0.12 3.4 5.6
Shade $ig $im 4.6 6.6 2.2 2.7 9 11.6 $null
for ($y=0;$y -lt 14;$y++){ for ($x=0;$x -lt 14;$x++){ if ($ig[$x,$y] -eq '' -and $idust[$x,$y]) { $ig[$x,$y] = 'S' } } }
Px $ig 3 6 'A'; Px $ig 5 6 'A'
$icon = Finish $ig $pal $pal.O $allKeys
SavePng $icon (Join-Path $outDir "EternalNPC_Head.png")

# --- preview: idle, fall, four glide frames, sit, talk, the throw, at 4x --------------------
$show = @(0,1,2,5,9,12,16,17,19,21,22,23,24)
$prev = New-Object System.Drawing.Bitmap ($show.Count*180),244
$pg=[System.Drawing.Graphics]::FromImage($prev); $pg.InterpolationMode=[System.Drawing.Drawing2D.InterpolationMode]::NearestNeighbor; $pg.PixelOffsetMode=[System.Drawing.Drawing2D.PixelOffsetMode]::Half
$pg.Clear([System.Drawing.Color]::FromArgb(255,96,150,214))
$font=New-Object System.Drawing.Font "Arial",10; $brush=New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::White)
for ($i=0;$i -lt $show.Count;$i++){
  $src = New-Object System.Drawing.Rectangle 0,($show[$i]*56),40,56
  $pg.DrawImage($sheet,(New-Object System.Drawing.Rectangle ($i*180+10),18,160,224),$src,[System.Drawing.GraphicsUnit]::Pixel); $pg.DrawString("f$($show[$i])",$font,$brush,[float]($i*180+10),2)
}
$pg.Dispose(); $prev.Save((Join-Path $env:TEMP "eternia_eternal_preview.png"),[System.Drawing.Imaging.ImageFormat]::Png); $prev.Dispose()
$sheet.Dispose(); $icon.Dispose()
Write-Host "Eternal -> $outDir (25 frames at 2x, icon 28x28; preview $env:TEMP\eternia_eternal_preview.png)"
