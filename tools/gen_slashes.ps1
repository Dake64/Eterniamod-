$ErrorActionPreference="Stop"
Add-Type -AssemblyName System.Drawing

# tools/gen_slashes.ps1 -- regenerates Content/Projectiles/Warrior/Slashes/*.png
#
# Run it after changing any sword's SlashColor, or the SlashStyle enum. The sprites' colours
# are GENERATED from each weapon's SlashColor (read out of its .cs), and
# tests/SwordSlashSpriteSourceSmokeTest.ps1 checks that they still agree -- so a colour change
# without a regeneration fails the suite on purpose.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_slashes.ps1
#
# Writes a preview montage to %TEMP%\eternia_slashes_montage.png.

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath)
$scratch = $env:TEMP
# ---- HSL so the ramps can shift hue instead of just darkening ---------------

function ToHsl($col){
  $r=$col.R/255.0; $gg=$col.G/255.0; $b=$col.B/255.0
  $mx=[Math]::Max($r,[Math]::Max($gg,$b)); $mn=[Math]::Min($r,[Math]::Min($gg,$b))
  $l=($mx+$mn)/2.0; $d=$mx-$mn
  if($d -lt 1e-6){ return @(0.0,0.0,$l) }
  $s = if($l -gt 0.5){ $d/(2.0-$mx-$mn) } else { $d/($mx+$mn) }
  $h = 0.0
  if($mx -eq $r){ $h=(($gg-$b)/$d); if($gg -lt $b){$h+=6.0} }
  elseif($mx -eq $gg){ $h=(($b-$r)/$d)+2.0 }
  else{ $h=(($r-$gg)/$d)+4.0 }
  return @(($h*60.0),$s,$l)
}
function Hue2Rgb($p,$q,$t){
  if($t -lt 0){$t+=1}; if($t -gt 1){$t-=1}
  if($t -lt (1.0/6)){ return ($p+($q-$p)*6*$t) }
  if($t -lt 0.5){ return $q }
  if($t -lt (2.0/3)){ return ($p+($q-$p)*((2.0/3)-$t)*6) }
  return $p
}
function FromHsl($h,$s,$l){
  while($h -lt 0){$h+=360}; while($h -ge 360){$h-=360}
  $hn=$h/360.0
  if($s -lt 1e-6){ $v=[int][Math]::Round($l*255); return [System.Drawing.Color]::FromArgb(255,$v,$v,$v) }
  $q = if($l -lt 0.5){ $l*(1+$s) } else { $l+$s-$l*$s }
  $p = 2*$l-$q
  $r=Hue2Rgb $p $q ($hn+1.0/3); $g=Hue2Rgb $p $q $hn; $b=Hue2Rgb $p $q ($hn-1.0/3)
  return [System.Drawing.Color]::FromArgb(255,
    [int][Math]::Round([Math]::Max(0.0,[Math]::Min(1.0,$r))*255),
    [int][Math]::Round([Math]::Max(0.0,[Math]::Min(1.0,$g))*255),
    [int][Math]::Round([Math]::Max(0.0,[Math]::Min(1.0,$b))*255))
}
# shortest-arc pull of a hue toward an anchor
function PullHue($h,$anchor,$amt){
  $d=$anchor-$h
  while($d -gt 180){$d-=360}; while($d -lt -180){$d+=360}
  return ($h+$d*$amt)
}

$SHADOW_ANCHOR=265.0    # shadows lean cool
$LIGHT_ANCHOR=48.0      # highlights lean warm

# Build one ramp of $steps tones from a seed colour.
function Ramp($seed,$steps,$lo,$hi,$satLo,$satHi){
  $hsl=ToHsl $seed
  $out=@()
  for($i=0;$i -lt $steps;$i++){
    $t = if($steps -eq 1){0.5}else{ $i/[double]($steps-1) }
    $l = $lo+($hi-$lo)*[Math]::Pow($t,0.88)
    $s = $hsl[1]*($satLo+($satHi-$satLo)*$t)
    # shift: -1..+1 across the ramp, pulled toward cool at the bottom, warm at the top
    $k = ($t-0.5)*2.0
    $h = if($k -lt 0){ PullHue $hsl[0] $SHADOW_ANCHOR (0.20*(-$k)) } else { PullHue $hsl[0] $LIGHT_ANCHOR (0.18*$k) }
    $out += (FromHsl $h ([Math]::Max(0.0,[Math]::Min(1.0,$s))) $l)
  }
  return ,$out
}

# ===========================================================================
# SWORD SLASHES -- one sprite per SlashStyle, so no two blades throw the same cut.
#
# What was there: four white crescents (base / _Heavy / _Pierce / _Return), each ONE flat
# value with no outline, tinted by the weapon's colour at draw time. Nineteen styles shared
# them, so thirteen blades threw the identical shape in a slightly different red. That is
# what the owner saw: "los proyectiles de las espadas tienen el mismo sprite".
#
# Measured off 36 Calamity sword beams (Projectiles/Melee, real pixels = file/2):
#   - HARD alpha. 0% semi-transparent pixels in 35 of 36. No feathering.
#   - 4-8 colours per sprite, spanning the whole value range (lum ~30 -> ~240): a dark
#     rim, a saturated body, a bright core, a hot near-white tip.
#   - COLOUR BAKED IN (0% grey palettes in 30 of 36). Only a handful are white masks
#     tinted in code -- and those are the flat-looking ones.
#   - 16-24px for early beams, 30-45px late. One frame.
#   - Interior structure: streaks along the sweep, ragged trailing edges, detached
#     fragments behind the horns. Never a flat fill.
#
# So each style here is: its own SILHOUETTE (a fang, a lens, an S, a chevron, a slab...),
# rendered with a 7-tone ramp seeded from the weapon's OWN SlashColor read out of its .cs,
# hue-shifted (shadows cool, highlights warm), a 1px dark outline, a bright core that
# follows the leading edge, streaks, and per-style debris. Binary alpha.
#
# 2026-09-12: written as 2x2 blocks like every vanilla texture (see docs/decision-log.md, "La
# escala de pixel de Terraria es 2x2"). The shape specs below stay in SHEET coordinates; the
# renderer samples them at art resolution (half) and writes each art pixel as a 2x2 block, so
# the files keep their size and CrimsonSlash's reach/scale arithmetic is untouched.
#
# All sprites point +x (the code sets rotation = velocity.ToRotation()), except the two
# Soul arcs which point -y (their code adds PiOver2).
# ===========================================================================

$outDir = Join-Path $repoRoot "Content\Projectiles\Warrior\Slashes"
New-Item -ItemType Directory -Force $outDir | Out-Null

# ---- The weapon colours come from the code, not from this file ------------------------
$weaponDir = Join-Path $repoRoot "Content\Items\Weapons"   # the Bloodletter lives under Promotion
$seedOf = @{}
foreach($f in Get-ChildItem $weaponDir -Recurse -Filter *.cs){
  $s = Get-Content -Raw $f.FullName
  if($s -notmatch 'SlashStyle\.(\w+)'){ continue }
  $st = $Matches[1]
  if($s -notmatch 'SlashColor\s*=>\s*new Color\(\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)\s*\)'){ throw "$($f.Name): no SlashColor" }
  $seedOf[$st] = [System.Drawing.Color]::FromArgb(255,[int]$Matches[1],[int]$Matches[2],[int]$Matches[3])
}
if($seedOf.Count -ne 19){ throw "expected 19 styled weapons, found $($seedOf.Count)" }

# ---- geometry primitives (pixel centres) -------------------------------------------
function Dd($x,$y,$cx,$cy){ [Math]::Sqrt(($x-$cx)*($x-$cx)+($y-$cy)*($y-$cy)) }
function CircIn($x,$y,$cx,$cy,$r){ (Dd $x $y $cx $cy) -le $r }
# crescent pointing +x: big circle minus a smaller one shifted LEFT (convex edge leads)
function CrescIn($x,$y,$cx,$cy,$rb,$off,$rs){ (CircIn $x $y $cx $cy $rb) -and -not (CircIn $x $y ($cx-$off) $cy $rs) }
# crescent pointing -y (for the Soul arcs): the carve circle shifted DOWN
function CrescUpIn($x,$y,$cx,$cy,$rb,$off,$rs){ (CircIn $x $y $cx $cy $rb) -and -not (CircIn $x $y $cx ($cy+$off) $rs) }
# vesica lens: pointed both ends, half-length L, half-thickness T
function LensIn($x,$y,$cx,$cy,$L,$T){
  $R=($L*$L+$T*$T)/(2.0*$T); $k=$R-$T
  ((Dd $x $y $cx ($cy-$k)) -le $R) -and ((Dd $x $y $cx ($cy+$k)) -le $R)
}
# stroke along a segment, half-thickness tapering t0 -> t1
function SegIn($x,$y,$x0,$y0,$x1,$y1,$t0,$t1){
  $vx=$x1-$x0;$vy=$y1-$y0;$L2=$vx*$vx+$vy*$vy
  $t=(($x-$x0)*$vx+($y-$y0)*$vy)/$L2
  if($t -lt 0 -or $t -gt 1){ return $false }
  $th=$t0+($t1-$t0)*$t
  return ((Dd $x $y ($x0+$vx*$t) ($y0+$vy*$t)) -le $th)
}
# stroke along a circular arc from angle a0 to a1 (degrees, a0<a1 going clockwise on screen),
# half-thickness tapering t0 -> t1 along it
function ArcIn($x,$y,$cx,$cy,$r,$a0,$a1,$t0,$t1){
  $ang=[Math]::Atan2($y-$cy,$x-$cx)*180.0/[Math]::PI
  $rel=$ang-$a0; while($rel -lt 0){$rel+=360}; while($rel -ge 360){$rel-=360}
  $span=$a1-$a0
  if($rel -gt $span){ return $false }
  $t=$rel/$span
  $th=$t0+($t1-$t0)*$t
  return ([Math]::Abs((Dd $x $y $cx $cy)-$r) -le $th)
}
# a sine-wave stroke from x0 to x1: centreline cy + A sin, half-thickness th0 -> th1, head pointed
function WaveIn($x,$y,$x0,$x1,$cy,$A,$period,$th0,$th1){
  if($x -lt $x0 -or $x -gt $x1){ return $false }
  $u=($x-$x0)/($x1-$x0)
  $c=$cy+$A*[Math]::Sin(($x-$x0)*2*[Math]::PI/$period)
  $th=$th0+($th1-$th0)*$u
  if($u -gt 0.82){ $th=$th*(1.0-($u-0.82)/0.18)+0.4 }   # pointed head
  return ([Math]::Abs($y-$c) -le $th)
}
function PolyIn($x,$y,$pts){   # even-odd polygon
  $inside=$false; $n=$pts.Count; $j=$n-1
  for($i=0; $i -lt $n; $i++){
    $xi=$pts[$i][0];$yi=$pts[$i][1];$xj=$pts[$j][0];$yj=$pts[$j][1]
    if((($yi -gt $y) -ne ($yj -gt $y)) -and ($x -lt ($xj-$xi)*($y-$yi)/($yj-$yi)+$xi)){ $inside=-not $inside }
    $j=$i
  }
  return $inside
}
# deterministic hash noise 0..1
function Hn($x,$y,$s){ $v=[Math]::Sin($x*12.9898+$y*78.233+$s*37.719)*43758.5453; return ($v-[Math]::Floor($v)) }

# ---- the renderer ------------------------------------------------------------------
# $spec: @{ W;H; In={param($x,$y)}; Up=$false; Outline=$true; Streak='radial'|'linear'|'none';
#           Cx;Cy (streak centre); Core=3; Cinders=@(@(x,y,level)...); Seed=Color; Name }
function Render($spec){
  $sheetW=$spec.W; $sheetH=$spec.H
  # the art grid: half the sheet; every art pixel becomes a 2x2 block on the way out
  $cw=[int][Math]::Ceiling($sheetW/2.0); $chh=[int][Math]::Ceiling($sheetH/2.0)
  $ramp = Ramp $spec.Seed 7 0.12 0.94 1.15 0.50
  $inside = New-Object 'bool[,]' $cw,$chh
  for($y=0;$y -lt $chh;$y++){ for($x=0;$x -lt $cw;$x++){
    $inside[$x,$y] = [bool](& $spec.In (($x+0.5)*2.0) (($y+0.5)*2.0))
  }}
  # chamfer distance to the outside (4-neighbour), boundary pixels = 0
  $dist = New-Object 'int[,]' $cw,$chh
  $INF=9999
  for($y=0;$y -lt $chh;$y++){ for($x=0;$x -lt $cw;$x++){
    if(-not $inside[$x,$y]){ $dist[$x,$y]=-1; continue }
    $edge = ($x -eq 0 -or $y -eq 0 -or $x -eq $cw-1 -or $y -eq $chh-1)
    # comma binds tighter than minus: [$x-1,$y] is $x - (1,$y). Parenthesise.
    if(-not $edge){ $edge = (-not $inside[($x-1),$y]) -or (-not $inside[($x+1),$y]) -or (-not $inside[$x,($y-1)]) -or (-not $inside[$x,($y+1)]) }
    $dist[$x,$y] = if($edge){0}else{$INF}
  }}
  for($y=0;$y -lt $chh;$y++){ for($x=0;$x -lt $cw;$x++){ if($dist[$x,$y] -le 0){continue}
    $m=$dist[$x,$y]
    if($x -gt 0){ $xm=$x-1; $n1=$dist[$xm,$y]; if($n1 -ge 0 -and $n1+1 -lt $m){ $m=$n1+1 } }
    if($y -gt 0){ $ym=$y-1; $n2=$dist[$x,$ym]; if($n2 -ge 0 -and $n2+1 -lt $m){ $m=$n2+1 } }
    $dist[$x,$y]=$m }}
  for($y=$chh-1;$y -ge 0;$y--){ for($x=$cw-1;$x -ge 0;$x--){ if($dist[$x,$y] -le 0){continue}
    $m=$dist[$x,$y]
    if($x -lt $cw-1){ $xp=$x+1; $n1=$dist[$xp,$y]; if($n1 -ge 0 -and $n1+1 -lt $m){ $m=$n1+1 } }
    if($y -lt $chh-1){ $yp=$y+1; $n2=$dist[$x,$yp]; if($n2 -ge 0 -and $n2+1 -lt $m){ $m=$n2+1 } }
    $dist[$x,$y]=$m }}
  # bbox for the lead gradient
  $minX=$cw;$maxX=-1;$minY=$chh;$maxY=-1
  for($y=0;$y -lt $chh;$y++){ for($x=0;$x -lt $cw;$x++){ if($inside[$x,$y]){ if($x -lt $minX){$minX=$x}; if($x -gt $maxX){$maxX=$x}; if($y -lt $minY){$minY=$y}; if($y -gt $maxY){$maxY=$y} } } }
  if($maxX -lt 0){ throw "$($spec.Name): empty shape" }

  $coreSheet = if($spec.Core){$spec.Core}else{3.0}
  $core = [Math]::Max(1.0, $coreSheet / 2.0)   # thresholds were tuned in sheet px; the field is in art px now
  $outline = if($spec.ContainsKey('Outline')){$spec.Outline}else{$true}
  $streakMode = if($spec.Streak){$spec.Streak}else{'radial'}
  $bmp = New-Object System.Drawing.Bitmap ($cw*2),($chh*2)
  $put = { param($px,$py,$col) $bmp.SetPixel($px*2,$py*2,$col); $bmp.SetPixel($px*2+1,$py*2,$col); $bmp.SetPixel($px*2,$py*2+1,$col); $bmp.SetPixel($px*2+1,$py*2+1,$col) }
  for($y=0;$y -lt $chh;$y++){ for($x=0;$x -lt $cw;$x++){
    if(-not $inside[$x,$y]){ continue }
    $d=$dist[$x,$y]
    $lead = if($spec.Up){ ($maxY-$y)/[double][Math]::Max(1,($maxY-$minY)) } else { ($x-$minX)/[double][Math]::Max(1,($maxX-$minX)) }
    # The outline stops short of the leading edge: the front burns through it (the reference's
    # white leading rims), and a 1px tip would otherwise be nothing but outline.
    if($d -eq 0 -and $outline -and $lead -le 0.88){ & $put $x $y $ramp[0]; continue }
    $cv = [Math]::Min(1.0, [Math]::Max(0.0,($d-1))/$core)
    # The core brightens with thickness, but LESS at the trailing end: a claw's thick base must
    # not outglow its tip. Energy gathers at the front.
    $v = 0.22 + 0.30*$lead + 0.42*$cv*(0.35+0.65*$lead)
    # streaks: bright strands raking through the body
    if($streakMode -ne 'none' -and $d -ge 1){
      if($streakMode -eq 'radial'){ $sx=($x+0.5)*2.0; $sy=($y+0.5)*2.0; $ang=[Math]::Atan2($sy-$spec.Cy,$sx-$spec.Cx); $sv=[Math]::Sin($ang*$spec.StreakK + (Dd $sx $sy $spec.Cx $spec.Cy)*0.35) }
      else { $sv=[Math]::Sin($y*1.5 + $x*0.56 + 1.3) }
      if($sv -gt 0.62){ $v += 0.16*(0.4+0.6*$lead) } elseif($sv -lt -0.72){ $v -= 0.10 }
    }
    if($lead -gt 0.88){ $v = [Math]::Max($v, 0.92) }   # hot tip on the leading edge, outline included
    if($v -gt 1.0){$v=1.0}; if($v -lt 0.0){$v=0.0}
    $lvl = 1 + [int][Math]::Floor($v*5.999)
    if($lvl -gt 6){$lvl=6}
    & $put $x $y $ramp[$lvl]
  }}
  # cinders / motes: tiny detached bits with no outline
  if($spec.Cinders){ foreach($c in $spec.Cinders){ $px=[int][Math]::Floor($c[0]/2.0);$py=[int][Math]::Floor($c[1]/2.0); if($px -ge 0 -and $py -ge 0 -and $px -lt $cw -and $py -lt $chh){ & $put $px $py $ramp[[int]$c[2]] } } }
  $bmp.Save((Join-Path $outDir ($spec.Name+".png")),[System.Drawing.Imaging.ImageFormat]::Png)
  return $bmp
}

$made=@()

# =============================== the nineteen ===================================

# CLEAN -- Training Blade. The honest reference: a plain crescent, nothing added.
$made += Render @{ Name='Clean'; W=44; H=44; Seed=$seedOf.Clean; Cx=18; Cy=22; StreakK=9
  In={ param($x,$y) CrescIn $x $y 20 22 20 6 17 } }

# RIPPING -- Serrated Iron. A short ragged shard: saw teeth bitten out of the trailing edge,
# two slivers torn loose behind it.
$made += Render @{ Name='Ripping'; W=36; H=36; Seed=$seedOf.Ripping; Cx=14; Cy=18; StreakK=11; Core=2
  In={ param($x,$y)
    if(CircIn $x $y 19 18 15){
      # the carve circle's radius runs a triangle wave with the angle: a saw-toothed inner edge
      $ang=[Math]::Atan2($y-18,$x-13)
      $ph=(($ang*7.0/[Math]::PI) % 2.0); if($ph -lt 0){$ph+=2.0}
      $tri=[Math]::Abs($ph-1.0)
      return ((Dd $x $y 13 18) -gt (10.0+3.8*$tri))
    }
    (SegIn $x $y 2 5 9 10 2.2 0.8) -or (SegIn $x $y 1 31 8 27 2.2 0.8)
  } }

# LANCE -- Silverlight Rapier. A long thin needle; the core is a spine down the middle.
$made += Render @{ Name='Lance'; W=68; H=22; Seed=$seedOf.Lance; Streak='none'; Core=2
  In={ param($x,$y) LensIn $x $y 34 11 33 5.5 } }

# LUNGE -- Hunter's Warblade. A claw: thick at the base, hooking up and forward to a point.
$made += Render @{ Name='Lunge'; W=48; H=40; Seed=$seedOf.Lunge; Cx=37; Cy=50; StreakK=14; Core=2.5
  In={ param($x,$y) (ArcIn $x $y 37 50 36.9 213 284 6.5 0.6) -or (CircIn $x $y 8 31 5.5) } }

# SERPENT -- Corruptor's Ripper. An S that thickens toward a pointed head.
$made += Render @{ Name='Serpent'; W=56; H=36; Seed=$seedOf.Serpent; Streak='linear'; Core=2
  In={ param($x,$y) WaveIn $x $y 3 54 18 7 34 2.0 6.0 } }

# GROWING -- Dread Reaver. A fat crescent, heavy through the middle and heavier below: the
# carve sits high, so the lower horn drags.
$made += Render @{ Name='Growing'; W=76; H=76; Seed=$seedOf.Growing; Cx=30; Cy=38; StreakK=7; Core=5
  In={ param($x,$y) (CircIn $x $y 36 38 35) -and -not (CircIn $x $y 22 33 27) } }

# SEEDING -- Thornrender. A crescent with thorns standing off its leading edge.
$made += Render @{ Name='Seeding'; W=52; H=52; Seed=$seedOf.Seeding; Cx=20; Cy=26; StreakK=9; Core=3
  In={ param($x,$y)
    if(CrescIn $x $y 22 26 22 7 18){ return $true }
    foreach($th in @(@(43,15,49,9),@(44.5,26,52,26),@(43,37,49,43),@(34,7,36,1),@(34,45,36,51))){
      if(SegIn $x $y $th[0] $th[1] $th[2] $th[3] 2.2 0.5){ return $true } }
    $false } }

# QUICK -- Bonewarden Sabre. A short dry cut: a thin sliver with two notches, bone-white.
# (Thickened from 3.6 to 5.2 for the 2x2 pass: at art resolution a 3.6px lens was rim and
# nothing else -- four tones, no body.)
$made += Render @{ Name='Quick'; W=48; H=24; Seed=$seedOf.Quick; Streak='none'; Core=2
  In={ param($x,$y)
    if(LensIn $x $y 25 12 22 5.2){ return -not ((CircIn $x $y 16 7.6 2.2) -or (CircIn $x $y 30 7.6 2.2)) }
    CircIn $x $y 4 16 2.0 } }   # one chip knocked loose

# BRAKING -- Revenite Cleaver. A wedge: blunt heavy head, tail tapering behind it.
$made += Render @{ Name='Braking'; W=52; H=40; Seed=$seedOf.Braking; Streak='linear'; Core=4
  In={ param($x,$y) (CircIn $x $y 37 20 12.5) -or (SegIn $x $y 37 20 4 20 11 2.5) } }

# EMBER -- Molten Gutripper. A crescent whose horns crumble into cinders that trail behind.
$emberCinders=@(); for($i=0;$i -lt 14;$i++){ $emberCinders += ,@((2+ (Hn $i 3 1)*16), (6+(Hn $i 7 2)*40), (3+[int]((Hn $i 11 3)*3.99))) }
$made += Render @{ Name='Ember'; W=52; H=52; Seed=$seedOf.Ember; Cx=20; Cy=26; StreakK=10; Core=3; Cinders=$emberCinders
  In={ param($x,$y)
    if(-not (CrescIn $x $y 24 26 22 7 18)){ return $false }
    # the trailing horns are eaten away
    $lead=($x-2)/44.0
    if($lead -lt 0.42 -and (Hn ([int]$x) ([int]$y) 5) -lt (0.55-$lead)){ return $false }
    $true } }

# ECHO -- Bloodletter. An elegant thin arc with a second, finer edge running inside it.
$made += Render @{ Name='Echo'; W=48; H=48; Seed=$seedOf.Echo; Cx=14; Cy=24; StreakK=10; Core=1.5
  In={ param($x,$y) (ArcIn $x $y 14 24 27 -62 62 2.4 2.4) -or (ArcIn $x $y 14 24 20 -48 48 1.2 1.2) } }

# CROSS -- Quicksilver Fang. Two fangs crossing in an X, each tapering to a point.
$made += Render @{ Name='Cross'; W=48; H=48; Seed=$seedOf.Cross; Streak='linear'; Core=2
  In={ param($x,$y) (SegIn $x $y 5 5 44 44 5.5 0.8) -or (SegIn $x $y 5 43 44 4 5.5 0.8) } }

# WIDE -- Sanguine Cleaver. A cleaver head: a thick D, the leading edge cut dead flat.
$made += Render @{ Name='Wide'; W=60; H=80; Seed=$seedOf.Wide; Cx=12; Cy=40; StreakK=6; Core=5
  In={ param($x,$y) (CrescIn $x $y 30 40 36 18 24) -and ($x -le 54) } }

# SHATTER -- Hallowed Bloodletter. A crescent split into facets, shards already flying off it.
$made += Render @{ Name='Shatter'; W=52; H=52; Seed=$seedOf.Shatter; Cx=20; Cy=26; StreakK=8; Core=3
  In={ param($x,$y)
    $b = CrescIn $x $y 24 26 22 7 18
    if($b){ foreach($ck in @(@(30,8,44,20),@(26,26,46,30),@(30,44,44,32))){ if(SegIn $x $y $ck[0] $ck[1] $ck[2] $ck[3] 0.7 0.7){ return $false } } ; return $true }
    (PolyIn $x $y @(@(2,5),@(11,2),@(9,13))) -or (PolyIn $x $y @(@(1,39),@(10,46),@(3,50))) -or (PolyIn $x $y @(@(46,5),@(51,11),@(44,13))) -or (PolyIn $x $y @(@(45,42),@(51,44),@(47,50)))
  } }

# RETURN -- Nullsteel Reaver. A boomerang: two heavy arms meeting at the elbow.
$made += Render @{ Name='Return'; W=48; H=48; Seed=$seedOf.Return; Streak='linear'; Core=3
  In={ param($x,$y) (SegIn $x $y 41 24 9 6 5.5 4.2) -or (SegIn $x $y 41 24 9 42 5.5 4.2) -or (CircIn $x $y 41 24 5.5) } }

# HOMING -- Chlorophyte Hemoblade. A leaf: pointed tip, a midrib, a short stem.
# (Two veins instead of four for the 2x2 pass: four cut the leaf into strips too thin to hold
# a body tone at art resolution.)
$made += Render @{ Name='Homing'; W=44; H=32; Seed=$seedOf.Homing; Streak='none'; Core=4
  In={ param($x,$y)
    if(LensIn $x $y 24 16 19 8.5){
      # veins: dark lines angled off the midrib toward the tip
      foreach($v in @(@(17,16,27,8),@(17,16,27,24))){ if(SegIn $x $y $v[0] $v[1] $v[2] $v[3] 0.55 0.55){ return $false } }
      return $true
    }
    SegIn $x $y 6 16 1 16 1.4 0.8 } }

# QUAKE -- Titan's Gutcleaver. The widest, slowest cleave: a slab with cracks through it.
$made += Render @{ Name='Quake'; W=84; H=96; Seed=$seedOf.Quake; Cx=-26; Cy=48; StreakK=40; Core=6
  In={ param($x,$y)
    # a thick, gently curved band with blunt radial ends -- a slab, not a moon
    if(ArcIn $x $y -26 48 84 -27 27 12 12){
      foreach($ck in @(@(52,12,66,22),@(58,40,74,44),@(50,70,66,78),@(48,52,58,60))){ if(SegIn $x $y $ck[0] $ck[1] $ck[2] $ck[3] 0.8 0.8){ return $false } }
      return $true
    }
    # rubble shaken loose behind it
    (PolyIn $x $y @(@(36,20),@(43,17),@(41,26))) -or (PolyIn $x $y @(@(34,50),@(40,46),@(42,55),@(35,56))) -or (PolyIn $x $y @(@(38,74),@(45,72),@(44,80)))
  } }

# MARK -- Crimson Requiem. A sigil: the crescent with a ring branded in its hollow.
$made += Render @{ Name='Mark'; W=52; H=52; Seed=$seedOf.Mark; Cx=20; Cy=26; StreakK=9; Core=3
  In={ param($x,$y)
    if(CrescIn $x $y 26 26 22 7 18){ return $true }
    $d = Dd $x $y 17 26
    ($d -le 8.2 -and $d -ge 5.8) -or ($d -le 2.2) } }

# PHANTOM -- Exsanguinator. A spectral arc, no outline, tatters trailing off both horns.
$made += Render @{ Name='Phantom'; W=56; H=48; Seed=$seedOf.Phantom; Cx=20; Cy=24; StreakK=12; Core=2; Outline=$false
  In={ param($x,$y)
    # the arc itself frays at the horns
    if(ArcIn $x $y 22 24 24 -58 58 3.8 3.8){   # 3.0 -> 3.8 for the 2x2 pass: a 3px arc held four tones at art resolution
      $ang=[Math]::Abs([Math]::Atan2($y-24,$x-22))*180.0/[Math]::PI
      if($ang -lt 36){ return $true }
      return ((Hn ([int]($x/2)) ([int]($y/2)) 9) -gt 0.30)
    }
    # tatters: thinner arcs behind, broken into dashes
    foreach($t in @(@(15,24,26,-88,-50,2.2),@(15,24,26,50,88,2.2),@(6,24,30,-78,-44,1.5),@(6,24,30,44,78,1.5))){
      if(ArcIn $x $y $t[0] $t[1] $t[2] $t[3] $t[4] $t[5] $t[5]){ if((Hn ([int]($x/2)) ([int]($y/2)) 9) -gt 0.34){ return $true } } }
    $false } }

# =============================== the three others ================================

# GUILLOTINE -- the Sanguine Cleaver's charged payload: a heavy cleaver head, flat edge leading.
# Its colour is the Sanguine Cleaver's own SlashColor: the payload of that blade, not a new red.
$made += Render @{ Name='Guillotine'; W=72; H=72; Seed=$seedOf.Wide; Streak='linear'; Core=12
  In={ param($x,$y)
    (PolyIn $x $y @(@(8,14),@(54,4),@(66,36),@(54,68),@(8,58),@(16,36))) -and -not (SegIn $x $y 17 22 17 50 1.2 1.2) } }

# SOULSLASH -- the Soulforged Sabre's arc. Points UP: the code rotates by +90 deg. Violet since
# 2026-12-13 (D-065): the Sabre is Prototype-01's and its core is violet (D-056); it was ice-blue,
# the old machine's, and the Greatsaber threw the same arc -- it has its own now, SoulGreatSlash.
$made += Render @{ Name='SoulSlash'; W=52; H=52; Seed=[System.Drawing.Color]::FromArgb(255,200,120,255); Up=$true; Cx=26; Cy=34; StreakK=9; Core=3
  In={ param($x,$y) CrescUpIn $x $y 26 30 24 8 20 } }

# SOULGREATSLASH -- the Soulforged Greatsaber's own arc (D-065): Prototype-02's gold (D-057), and
# heavier -- a great crescent with a second, smaller one riding inside it. Points UP.
$made += Render @{ Name='SoulGreatSlash'; W=64; H=64; Seed=[System.Drawing.Color]::FromArgb(255,255,214,106); Up=$true; Cx=32; Cy=44; StreakK=11; Core=3
  In={ param($x,$y) ($y -lt 54) -and ((CrescUpIn $x $y 32 36 30 9 25) -or (CrescUpIn $x $y 32 48 18 6 15)) } }   # cut at 54: no stray tips

# PROTOTYPEENERGYSLASH -- Prototype-02's sword arc (D-057): the Vessel Repaired's great sword
# swings gold, like its core. Big, the rim darker. (Ice-blue until 2026-12-11, the old machine's.)
$made += Render @{ Name='PrototypeEnergySlash'; W=60; H=60; Seed=[System.Drawing.Color]::FromArgb(255,255,196,84); Up=$true; Cx=30; Cy=40; StreakK=11; Core=3
  In={ param($x,$y) CrescUpIn $x $y 30 34 28 9 23 } }

# PROTOTYPECLAWSLASH -- Prototype-01's rake (D-056, 2026-12-11): the Failed Vessel has no sword,
# only its claws, so its rush leaves three violet claw marks side by side. Points UP.
$made += Render @{ Name='PrototypeClawSlash'; W=64; H=68; Seed=[System.Drawing.Color]::FromArgb(255,178,96,255); Up=$true; Cx=32; Cy=60; StreakK=7; Core=2
  In={ param($x,$y) foreach ($c in @(@(12,38),@(31,32),@(50,38))) { $cx=$c[0]+40; $cy=$c[1]; if ((ArcIn $x $y $cx $cy 40 146 186 1.0 5.4) -or (ArcIn $x $y $cx $cy 40 186 216 5.4 1.2)) { return $true } }; return $false } }

# PROTOTYPECLEAVEWAVE -- the crescent Prototype-01 throws off its greatsword as a Warrior (D-070,
# 2026-12-18): the 01's violet, wide and heavy like a greatsword's cut, its back edge bitten into
# three teeth like the bone blade it came from. Points UP.
$made += Render @{ Name='PrototypeCleaveWave'; W=72; H=64; Seed=[System.Drawing.Color]::FromArgb(255,190,104,255); Up=$true; Cx=36; Cy=44; StreakK=12; Core=3
  In={ param($x,$y) ($y -lt 56) -and (CrescUpIn $x $y 36 40 34 10 28) -and -not ((CircIn $x $y 20 38 4) -or (CircIn $x $y 36 34 4) -or (CircIn $x $y 52 38 4)) } }
# ...and the same crescent off Prototype-02's two swords (D-097, 2026-12-27), in the Warrior's embers.
$made += Render @{ Name='PrototypeCleaveWaveEmber'; W=72; H=64; Seed=[System.Drawing.Color]::FromArgb(255,255,118,48); Up=$true; Cx=36; Cy=44; StreakK=12; Core=3
  In={ param($x,$y) ($y -lt 56) -and (CrescUpIn $x $y 36 40 34 10 28) -and -not ((CircIn $x $y 20 38 4) -or (CircIn $x $y 36 34 4) -or (CircIn $x $y 52 38 4)) } }

# =============================== preview =========================================
$cell=100; $cols=6; $rows=[int][Math]::Ceiling($made.Count/$cols)
$mont=New-Object System.Drawing.Bitmap ($cell*$cols),($cell*$rows)
$mg=[System.Drawing.Graphics]::FromImage($mont)
$mg.InterpolationMode=[System.Drawing.Drawing2D.InterpolationMode]::NearestNeighbor
$mg.PixelOffsetMode=[System.Drawing.Drawing2D.PixelOffsetMode]::Half
$mg.Clear([System.Drawing.Color]::FromArgb(255,24,22,30))
for($i=0;$i -lt $made.Count;$i++){
  $b=$made[$i]; $s=[Math]::Min(2.0,[Math]::Min(92.0/$b.Width,92.0/$b.Height)); $s=[Math]::Max(1.0,[Math]::Floor($s))
  $w=[int]($b.Width*$s);$h=[int]($b.Height*$s)
  # [int] rounds half-to-even; Floor is what a grid needs
  $cx=($i % $cols)*$cell+($cell-$w)/2; $cy=[Math]::Floor($i/$cols)*$cell+($cell-$h)/2
  $mg.DrawImage($b,[int]$cx,[int]$cy,$w,$h)
}
$mg.Dispose()
$mont.Save((Join-Path $scratch "eternia_slashes_montage.png"),[System.Drawing.Imaging.ImageFormat]::Png)
foreach($b in $made){ $b.Dispose() }
Write-Host ("{0} slash sprites -> {1}" -f $made.Count,$outDir)
