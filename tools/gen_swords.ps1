$ErrorActionPreference="Stop"
Add-Type -AssemblyName System.Drawing

# tools/gen_swords.ps1 -- the Swordsman's 20 blades and the two Soulforged sabres, at
# Terraria's pixel scale and at Terraria's proportions.
#
# What was wrong (the owner's screenshot, 2026-09-11): next to a vanilla broadsword the mod's
# katana was a hair. The old sprites were 46-69px canvases drawn at 1x with a 3.5px blade --
# the CANVAS was bigger than vanilla's, the BLADE was a third as thick. Measured off twenty
# vanilla swords decoded from Item_*.xnb: 16-40 art px per side (32-80 texture), blades 3-5
# art px thick with a one-pixel bright edge, 9-27 tones, and every one of them 2x2 blocks.
#
# So: a 28/34/40 art-pixel canvas by size class (the first pass at 22/27/32 read as daggers), a 3-6 art-pixel blade by profile, an edge
# line, a spine shadow, hamon on the curved profiles, a wrapped grip, a tsuba, and each
# blade's own signal from docs/swordsman-weapons.md (teeth, thorns, a fuller, a crack, a
# broken tip, rivets, an energy tip, a hook). Written at 2x.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_swords.ps1

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath)
$warrior = Join-Path $repoRoot "Content\Items\Weapons\Warrior"
$promo   = Join-Path $repoRoot "Content\Items\Weapons\Promotion"
$boss    = Join-Path $repoRoot "Content\Items\Weapons\Boss"

$swords = @(
 @{n='TrainingBlade';       dir=$warrior; size='S'; profile='katana';    tsuba='small';  base='9AA0A8';hi='C7CCD2';sh='4A4E55';edge='E6ECF2';gcol='6E6E6E';grip='6B4A2E';accent='9AA0A8'},
 @{n='SerratedIronBlade';   dir=$warrior; size='S'; profile='katana';    tsuba='square'; serrated=$true; base='7E5B3A';hi='B08050';sh='3A2A1A';edge='D24A3A';gcol='5A4A2A';grip='4A3320';accent='D24A3A'},
 @{n='SilverlightRapier';   dir=$warrior; size='M'; profile='chokuto';   tsuba='square'; base='DDE6F0';hi='FFFFFF';sh='8A93A6';edge='FFFFFF';gcol='B9C7DA';grip='6B7080';accent='DDE6F0'},
 @{n='HuntersWarblade';     dir=$warrior; size='S'; profile='broad';     tsuba='disc';   base='5A6E3A';hi='8FA65A';sh='2E3A1E';edge='C9E08A';gcol='7A5A32';grip='C9A06A';accent='5A6E3A'},
 @{n='CorruptorsRipper';    dir=$warrior; size='M'; profile='katana';    tsuba='disc';   thorny=$true; glow=$true; base='6A3A8A';hi='9A5ABF';sh='2A102A';edge='B0FF3A';gcol='3A1A4A';grip='2A102A';accent='B0FF3A'},
 @{n='DreadReaver';         dir=$warrior; size='M'; profile='heavy';     tsuba='disc';   base='7A1A20';hi='B0303A';sh='2A0808';edge='E05050';gcol='3A3A3A';grip='2A2A2A';accent='7A1A20'},
 @{n='Thornrender';         dir=$warrior; size='M'; profile='katana';    tsuba='disc';   thorny=$true; base='3E6B2A';hi='6FA83A';sh='1E2E12';edge='C23A3A';gcol='5A4A2A';grip='4A3320';accent='C23A3A'},
 @{n='BonewardenSabre';     dir=$warrior; size='M'; profile='nodachi';   tsuba='disc';   base='E8E0C8';hi='FFFDF0';sh='A89878';edge='FFFDF0';gcol='C8B89A';grip='8A7A5A';accent='8A1A20'},
 @{n='ReveniteCleaver';     dir=$warrior; size='M'; profile='heavy';     tsuba='square'; base='2E5A3A';hi='4A8A5A';sh='12241A';edge='7ABF8A';gcol='1A3A24';grip='12241A';accent='B03030'},
 @{n='MoltenGutripper';     dir=$warrior; size='M'; profile='katana';    tsuba='disc';   jagged=$true; glow=$true; base='8A2A10';hi='FFD060';sh='2A0A05';edge='FF7A20';gcol='3A1A0A';grip='2A0A05';accent='FF7A20'},
 @{n='BloodletterBlade';    dir=$promo;   size='M'; profile='katana';    tsuba='big';    channel=$true; glow=$true; base='B91E2D';hi='FF6A72';sh='3A0808';edge='F0C8CC';gcol='7A1018';grip='3A0808';accent='FF3A44'},
 @{n='QuicksilverFang';     dir=$warrior; size='S'; profile='wakizashi'; tsuba='small';  base='C8D0DA';hi='FFFFFF';sh='7A8494';edge='FFFFFF';gcol='9AA4B4';grip='5A6472';accent='C23A3A'},
 @{n='SanguineCleaver';     dir=$warrior; size='L'; profile='odachi';    tsuba='big';    base='8A1420';hi='C83040';sh='2A0808';edge='E85060';gcol='5A5A5A';grip='2A0808';accent='8A1420'},
 @{n='HallowedBloodletter'; dir=$warrior; size='M'; profile='katana';    tsuba='big';    channel=$true; glow=$true; base='F0E4B0';hi='FFFFFF';sh='B08030';edge='FFF6D0';gcol='B08030';grip='7A5A20';accent='C23A3A'},
 @{n='NullsteelReaver';     dir=$warrior; size='M'; profile='nodachi';   tsuba='square'; crack=$true; brokenTip=$true; glow=$true; base='443660';hi='7A68A4';sh='221C38';edge='5A2A8A';gcol='56447A';grip='2A2238';accent='B060FF'},   # 2026-12-04: was base 1A1420, the outline's own colour -- a black smear at contrast 0.17; now 0.40 (Night's Edge 0.37)
 @{n='ChlorophyteHemoblade';dir=$warrior; size='M'; profile='katana';    tsuba='disc';   channel=$true; glow=$true; base='3AA85A';hi='7AE89A';sh='1A4A2A';edge='A6F0B8';gcol='1A4A2A';grip='123018';accent='C23030'},
 @{n='TitansGutcleaver';    dir=$warrior; size='L'; profile='odachi';    tsuba='big';    rivets=$true; base='B0762A';hi='E8A850';sh='5A3A10';edge='FFD070';gcol='5A3A10';grip='3A2408';accent='C23030'},
 @{n='CrimsonRequiem';      dir=$warrior; size='M'; profile='nodachi';   tsuba='big';    channel=$true; energyTip=$true; glow=$true; base='C41E30';hi='FF6A72';sh='3A0810';edge='FF4A58';gcol='7A1018';grip='3A0810';accent='F0D0D4'},
 @{n='Exsanguinator';       dir=$warrior; size='M'; profile='needle';    tsuba='disc';   channel=$true; hookTip=$true; glow=$true; base='78F0DC';hi='C8FFF6';sh='2A6A64';edge='C8FFF6';gcol='2A6A64';grip='1A4A44';accent='C23040'},
 @{n='SoulforgedSabre';     dir=$boss;    size='M'; profile='katana';    tsuba='disc';   channel=$true; glow=$true; base='6AA8D8';hi='B8E4FF';sh='2A4A6A';edge='E8F8FF';gcol='3A5A7A';grip='1A2A3A';accent='C8F0FF'},
 @{n='SoulforgedGreatsaber';dir=$boss;    size='L'; profile='odachi';    tsuba='big';    channel=$true; glow=$true; energyTip=$true; base='6AA8D8';hi='B8E4FF';sh='2A4A6A';edge='E8F8FF';gcol='3A5A7A';grip='1A2A3A';accent='C8F0FF'}
)

function C($hex){ [System.Drawing.Color]::FromArgb(255,[Convert]::ToInt32($hex.Substring(0,2),16),[Convert]::ToInt32($hex.Substring(2,2),16),[Convert]::ToInt32($hex.Substring(4,2),16)) }
function Mix($a,$b,$k){ [System.Drawing.Color]::FromArgb(255,[int]($a.R+($b.R-$a.R)*$k),[int]($a.G+($b.G-$a.G)*$k),[int]($a.B+($b.B-$a.B)*$k)) }
$outlineColor = [System.Drawing.Color]::FromArgb(255,16,14,20)
$sizes = @{ S=28; M=34; L=40 }   # 56/68/80 texture px: the vanilla Katana is 50, Muramasa 64, Breaker Blade 80. A katana is LONG; the first pass at 22/27/32 read as daggers in the hand.

# profile: blade half-width (art px), bow (sori, art px at mid-blade), reach along the axis,
# where the grip ends
$profiles = @{
  katana    = @{ w=2.2; sori=1.3; reach=0.98; hand=0.31 }
  chokuto   = @{ w=1.8; sori=0.0; reach=1.00; hand=0.28 }
  needle    = @{ w=1.4; sori=0.4; reach=1.00; hand=0.28 }
  wakizashi = @{ w=2.1; sori=2.2; reach=0.80; hand=0.34 }
  broad     = @{ w=2.7; sori=1.2; reach=0.94; hand=0.30 }
  heavy     = @{ w=3.1; sori=0.9; reach=0.92; hand=0.29 }
  nodachi   = @{ w=2.6; sori=1.6; reach=1.00; hand=0.33 }
  odachi    = @{ w=3.4; sori=1.4; reach=0.98; hand=0.30 }
}
$tsubas = @{ small=1.9; square=2.4; disc=2.8; big=3.4 }

function Render($def){
  $N = $sizes[$def.size]
  $pr = $profiles[$def.profile]
  $pal = @{
    O=$outlineColor; M=(C $def.base); H=(C $def.hi); S=(C $def.sh); E=(C $def.edge)
    C=(C $def.gcol); G=(C $def.grip); G2=(Mix (C $def.grip) (C $def.hi) 0.35); A=(C $def.accent)
    H2=(Mix (C $def.hi) (C $def.edge) 0.5); C2=(Mix (C $def.gcol) (C $def.hi) 0.4)
  }
  $grid = New-Object 'string[,]' $N,$N
  for ($y=0;$y -lt $N;$y++){ for ($x=0;$x -lt $N;$x++){ $grid[$x,$y]='' } }

  # the axis: pommel bottom-left, tip top-right, the Terraria diagonal
  $p0x = 2.0; $p0y = $N - 3.0; $p1x = $N - 3.0; $p1y = 2.0
  $ddx = $p1x-$p0x; $ddy = $p1y-$p0y; $len = [Math]::Sqrt($ddx*$ddx+$ddy*$ddy)
  $ax = $ddx/$len; $ay = $ddy/$len
  $px = -$ay; $py = $ax                     # perpendicular: positive = down-right = the cutting edge
  $reach = $pr.reach; if ($def.brokenTip) { $reach = $reach - 0.12 }
  $hand = $pr.hand
  $tsubaR = $tsubas[$def.tsuba]

  # the first pass decides what each pixel is; the second draws outlines where a blade
  # pixel meets the outside, so every part reads with the same 1px rim vanilla has
  $kind = New-Object 'string[,]' $N,$N
  for ($y=0;$y -lt $N;$y++){ for ($x=0;$x -lt $N;$x++){
    $vx = ($x+0.5)-$p0x; $vy = ($y+0.5)-$p0y
    $t = ($vx*$ax+$vy*$ay)/$len
    $d = $vx*$px+$vy*$py
    $k = ''
    if ($t -ge $hand+0.02 -and $t -le $reach) {
      # the blade: bowed toward the spine, tapering to the point, its edge on the +d side
      $u = ($t-$hand)/($reach-$hand)
      $bow = -$pr.sori * 4.0*$u*(1.0-$u)
      if ($def.hookTip -and $u -gt 0.8) { $bow += ($u-0.8)/0.2 * 2.2 }               # the tip curls to the edge side
      $dd = $d - $bow
      $hw = $pr.w
      $taper = if ($def.brokenTip) { 1.0 } else { [Math]::Min(1.0, (1.0-$u)/0.22) }
      $hw = $hw * [Math]::Pow($taper, 0.75)
      if ($def.jagged)   { $hw += 0.45 * ((([int][Math]::Floor($t*$len) * 7) % 3) - 1) / 2.0 }
      if ($def.serrated -and $dd -gt 0 -and (([int][Math]::Floor($t*$len/2.2)) % 2) -eq 0 -and $u -lt 0.9) { $hw -= 0.9 }   # teeth bitten from the edge
      if ($hw -lt 0.5) { $hw = 0.5 }
      if ([Math]::Abs($dd) -le $hw) {
        if ($dd -gt 0 -and $hw-$dd -lt 1.1) { $k = if ($def.glow) { 'A' } else { 'E' } }   # the edge line
        elseif ($dd -lt 0 -and $hw+$dd -lt 1.1) { $k = 'S' }                                # the spine in shadow
        elseif ($def.channel -and [Math]::Abs($dd) -lt 0.55 -and $u -gt 0.05 -and $u -lt 0.85) { $k = 'S' }   # the fuller
        elseif ($def.rivets -and [Math]::Abs($dd) -lt 0.6 -and $u -gt 0.1 -and $u -lt 0.85 -and (([int][Math]::Floor($t*$len/3.0)) % 2) -eq 0) { $k = 'H2' }
        elseif (($def.profile -in @('katana','nodachi','odachi','wakizashi')) -and $dd -gt 0 -and [Math]::Abs($dd - ($hw*0.45 + 0.5*[Math]::Sin($t*$len*0.9))) -lt 0.45) { $k = 'H2' }   # hamon
        elseif ($dd -gt 0) { $k = 'H' } else { $k = 'M' }
        if ($def.crack -and [Math]::Abs($u-0.55) -lt 0.05 -and [Math]::Abs($dd - (1.5*[Math]::Sin($t*$len*3.0))) -lt 0.6) { $k = 'O' }   # a crack across it
      }
      # thorns off the spine
      if ($k -eq '' -and $def.thorny -and $dd -lt 0 -and $dd -ge -($hw+2.0) -and $u -gt 0.3 -and $u -lt 0.92 -and (([int][Math]::Floor($t*$len/3.0)) % 3) -eq 0 -and ([Math]::Abs($dd)-$hw) -lt (2.2 - 1.6*((($t*$len) % 3.0)/3.0))) { $k = 'S' }
    }
    elseif ($t -ge $hand-0.03 -and $t -lt $hand+0.02) {
      # the tsuba
      $r = $tsubaR
      if ($def.tsuba -eq 'disc' -or $def.tsuba -eq 'big') { $span = (($t-($hand-0.03))/0.05); $r = $tsubaR * [Math]::Sqrt([Math]::Max(0.0, 1.0-[Math]::Pow(2.0*$span-1.0,2))) + 0.6 }
      if ([Math]::Abs($d) -le $r) { $k = if ([Math]::Abs($d) -gt $r-1.1) { 'C' } else { 'C2' } }
    }
    elseif ($t -ge 0.06 -and $t -lt $hand-0.03) {
      # the grip, wrapped
      if ([Math]::Abs($d) -le 1.35) { $k = if ((([int][Math]::Floor($t*$len/2.0)) % 2) -eq 0) { 'G' } else { 'G2' } }
    }
    elseif ($t -ge 0.0 -and $t -lt 0.06) {
      if ([Math]::Abs($d) -le 1.7) { $k = 'C' }                                              # the pommel
    }
    # the light let out past the point
    if ($k -eq '' -and $def.energyTip -and $t -gt $reach -and $t -lt $reach+0.07 -and [Math]::Abs($d) -lt 0.9) { $k = 'A' }
    $kind[$x,$y] = $k
  } }

  # outline: any filled pixel with an empty 4-neighbour becomes the rim (except the energy tip)
  for ($y=0;$y -lt $N;$y++){ for ($x=0;$x -lt $N;$x++){
    $k = $kind[$x,$y]; if ($k -eq '') { continue }
    if ($k -eq 'A' -and $def.energyTip -and $k -ne 'E') { $grid[$x,$y] = 'A'; continue }
    $edge = ($x -eq 0) -or ($y -eq 0) -or ($x -eq $N-1) -or ($y -eq $N-1)
    if (-not $edge) { $edge = ($kind[($x-1),$y] -eq '') -or ($kind[($x+1),$y] -eq '') -or ($kind[$x,($y-1)] -eq '') -or ($kind[$x,($y+1)] -eq '') }
    $grid[$x,$y] = if ($edge -and $k -ne 'O') { 'O' } else { $k }
  } }

  # 2x2 blocks
  $bmp = New-Object System.Drawing.Bitmap ($N*2),($N*2)
  for ($y=0;$y -lt $N;$y++){ for ($x=0;$x -lt $N;$x++){ $k=$grid[$x,$y]; if ($k -eq '') { continue }
    $c=$pal[$k]; $bmp.SetPixel($x*2,$y*2,$c); $bmp.SetPixel($x*2+1,$y*2,$c); $bmp.SetPixel($x*2,$y*2+1,$c); $bmp.SetPixel($x*2+1,$y*2+1,$c) } }
  return $bmp
}

$made = @()
foreach ($def in $swords) {
  $bmp = Render $def
  $bmp.Save((Join-Path $def.dir ($def.n + ".png")),[System.Drawing.Imaging.ImageFormat]::Png)
  $made += @{N=$def.n;B=$bmp}
  Write-Host ("  {0,-22} {1}x{1}" -f $def.n,$bmp.Width)
}

# preview at 3x on an inventory-dark ground
$cell=110; $cols=6; $rows=[Math]::Ceiling($made.Count/$cols)
$mont=New-Object System.Drawing.Bitmap ($cell*$cols),($cell*$rows)
$g=[System.Drawing.Graphics]::FromImage($mont); $g.InterpolationMode=[System.Drawing.Drawing2D.InterpolationMode]::NearestNeighbor; $g.PixelOffsetMode=[System.Drawing.Drawing2D.PixelOffsetMode]::Half
$g.Clear([System.Drawing.Color]::FromArgb(255,52,48,84))
$pen=New-Object System.Drawing.Pen ([System.Drawing.Color]::FromArgb(255,80,76,120))
for ($i=0;$i -lt $made.Count;$i++){
  $b=$made[$i].B; $cx=($i % $cols)*$cell; $cy=[Math]::Floor($i/$cols)*$cell
  $g.DrawRectangle($pen,$cx,$cy,$cell-1,$cell-1)
  $zoom = [Math]::Floor([Math]::Min(3, ($cell-10)/[Math]::Max($b.Width,$b.Height))); $w=$b.Width*$zoom; $h=$b.Height*$zoom
  $g.DrawImage($b,$cx+($cell-$w)/2,$cy+($cell-$h)/2,$w,$h); $b.Dispose()
}
$g.Dispose(); $mont.Save((Join-Path $env:TEMP "eternia_swords_preview.png"),[System.Drawing.Imaging.ImageFormat]::Png); $mont.Dispose()
Write-Host ("{0} swords (preview: {1}\eternia_swords_preview.png)" -f $made.Count,$env:TEMP)
