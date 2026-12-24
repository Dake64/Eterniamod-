$ErrorActionPreference = "Stop"

# tools/gen_shields.ps1 -- the Guardian's 13 shields, one by one (D-060).
#
# Since 2026-09-18 each had its own silhouette (gen_items.ps1's Shp-Shield: a buckler, a heater, a
# kite, a jagged evil plate, a flame-crested plate, a sun disc, a tower, a bossed heater, a winged
# plate, an eclipse, a pavise, a hexagonal crystal, an ornate disc), but drawn 8x11 art pixels
# where vanilla's shields are 14-15 wide and 14-19 tall, pillow-shaded and still. Here the same
# thirteen shapes, at vanilla's size, drawn the way vanilla draws a shield seen from the front: a
# rim of its metal, lit along the top-left and shaded along the bottom-right, a bevel inside it,
# the face, and an emblem -- and each moves with its SIGNATURE: a splinter flies off the buckler,
# the iron stud runs through the temper colours, frost glints round the ice crest, the evil eye
# looks about and blinks, flame licks off the ember crest, the sun's rays turn, the chevrons of
# the tower light one by one, rings of resonance spread from the mythril boss, a star twinkles on
# the winged plate, the diamond ring runs along the eclipse, venom bubbles up the pavise's spine,
# the moon crystal breathes (the LUNAR TIDE), and the Aegis's heart turns through the four
# fragments.
#
# A shield is held like a gun (ItemUseStyleID.Shoot, channelled): the game holds it out toward the
# cursor, face on.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_shields.ps1
#   ($env:ETERNIA_ONLY = 'IronShield,EternalAegis' draws just those)

. (Join-Path $PSScriptRoot "weapon-kit.ps1")
$repoRoot = Split-Path -Parent $PSScriptRoot
$shieldDir = Join-Path $repoRoot "Content\Items\Weapons\Guardian"
$items = @()

# ---- helpers (prefixed names: see weapon-kit.ps1)
# (Write [Math]::Max(0.0, x), never [Math]::Max(0, x): with a whole 0 PowerShell picks the integer
# Max and rounds x -- the kite came out a rectangle.)

# Fill a shape. $in (px, py) -> is the pixel whose centre is (px, py) inside (local art
# coordinates, 0..w); $skin (x, y, d, s) -> key, where d is how many pixels in from the edge
# (1 = the edge), and s which edge is nearer: -1 the top or the left (lit), +1 the bottom or the
# right (shaded), 0 as near one as the other.
function HFill($g, $hfX, $hfY, $hfW, $hfH, $hfIn, $hfSkin) {
  $hfM = New-Object 'bool[,]' $hfW, $hfH
  for ($hfj = 0; $hfj -lt $hfH; $hfj++) { for ($hfi = 0; $hfi -lt $hfW; $hfi++) { $hfM[$hfi, $hfj] = [bool](& $hfIn ($hfi + 0.5) ($hfj + 0.5)) } }
  for ($hfj = 0; $hfj -lt $hfH; $hfj++) { for ($hfi = 0; $hfi -lt $hfW; $hfi++) { if (-not $hfM[$hfi, $hfj]) { continue }
    $hfU = 1; while ($hfj - $hfU -ge 0 -and $hfM[$hfi, ($hfj - $hfU)]) { $hfU++ }
    $hfL = 1; while ($hfi - $hfL -ge 0 -and $hfM[($hfi - $hfL), $hfj]) { $hfL++ }
    $hfD = 1; while ($hfj + $hfD -lt $hfH -and $hfM[$hfi, ($hfj + $hfD)]) { $hfD++ }
    $hfR = 1; while ($hfi + $hfR -lt $hfW -and $hfM[($hfi + $hfR), $hfj]) { $hfR++ }
    $hfLit = [Math]::Min($hfU, $hfL); $hfDk = [Math]::Min($hfD, $hfR)
    $hfS = $(if ($hfLit -lt $hfDk) { -1 } elseif ($hfDk -lt $hfLit) { 1 } else { 0 })
    $hfK = [string](& $hfSkin $hfi $hfj ([Math]::Min($hfLit, $hfDk)) $hfS)
    if ($hfK) { WP $g ($hfX + $hfi) ($hfY + $hfj) $hfK } } }
}
# The plain shield skin: a rim $rw pixels wide of $rim, lit on its top-left and shaded on its
# bottom-right, then a one-pixel bevel of the face (lit just inside the shaded rim, shaded just
# inside the lit one -- the rim stands proud), then the face.
function HRim($hrD, $hrS, $hrRim, $hrFace, $hrW) {
  if ($hrD -le $hrW) { if ($hrS -lt 0) { return '!' + $hrRim + 'L' }; if ($hrS -gt 0) { return '!' + $hrRim + 'D' }; return '!' + $hrRim }
  if ($hrD -eq $hrW + 1) { if ($hrS -lt 0) { return '!' + $hrFace + 'D' }; if ($hrS -gt 0) { return '!' + $hrFace + 'L' } }
  return '!' + $hrFace
}
# The half-width of a heater shield at height py: straight sides down to $hhK, then a taper to
# the point at $hhE (the power bends the sides out).
function HHeater($hhPy, $hhHalf, $hhK, $hhE, $hhPow) {
  if ($hhPy -lt $hhK) { return $hhHalf }
  $hhT = ($hhPy - $hhK) / ($hhE - $hhK); if ($hhT -ge 1) { return -1 }
  return $hhHalf * [Math]::Pow(1 - $hhT, $hhPow)
}

# The starter: a round buckler of planks in an iron band, a steel boss -- and a splinter flies
# off its edge (SPLINTERS).
$items += @{ n='WoodenShield'; W=16; H=15; t=9; dark='1A1008'; glow=@()
  pal=@{ ir='8A8A92'; wd='A07040'; st='C8CCD2' }
  d={ param($g,$f)
    HFill $g 0 1 14 14 { param($px, $py) (($px - 7) / 6.9) * (($px - 7) / 6.9) + (($py - 7) / 6.9) * (($py - 7) / 6.9) -le 1 } { param($x, $y, $d, $s)
      if ($d -gt 2 -and (WMod $x 3) -eq 0) { return '!wdD' }
      HRim $d $s 'ir' 'wd' 2 }
    WC $g 7 8 0 2.1 { param($dx, $dy, $r) if ($dx + $dy -lt -1) { '!stL' } elseif ($dx + $dy -gt 1) { '!stD' } else { '!st' } }
    switch ($f) { 1 { WP $g 12 2 '!wd'; WP $g 13 2 '!wdD' } 2 { WP $g 13 1 '!wd'; WP $g 14 0 '!wdD' } 3 { WP $g 15 0 '!wdD' } } } }

# Iron: a heater shield, its rim and its cross bands of bright iron on a dark iron face --
# and the stud where the bands cross runs through the temper colours, straw to blue (TEMPER).
$items += @{ n='IronShield'; W=14; H=16; t=10; dark='14161C'; glow=@()
  pal=@{ ir='C8CCD2'; fc='5A606E'; tp='E8C870' }
  fr=@{ tp=@('E8C870','C08040','8050A0','5070C0') }
  d={ param($g,$f)
    HFill $g 0 0 14 16 { param($px, $py) $hw = HHeater $py 6.5 8 15.9 0.75; $py -ge 0.5 -and [Math]::Abs($px - 7) -le $hw } { param($x, $y, $d, $s)
      if ($d -gt 1 -and ($x -in 6, 7 -or $y -in 5, 6)) { if ($y -eq 5 -or $x -eq 6) { return '!irL' }; return '!ir' }
      HRim $d $s 'ir' 'fc' 1 }
    WB $g 6 5 7 6 '!tp'; WP $g 6 5 '!tpL' } }

# The ice's: a tall kite shield, pale ice round a deep blue face, an ice diamond for a crest --
# frost glints round the diamond (FROST).
$items += @{ n='GlacialShield'; W=12; H=18; t=8; dark='0A1428'; glow=@('gl')
  pal=@{ ic='C8ECFF'; fb='3A7AC8'; cr='E8F8FF'; gl='FFFFFF' }
  d={ param($g,$f)
    HFill $g 0 0 12 18 { param($px, $py) $a = [Math]::Abs($px - 6)
      if ($py -lt 5) { $hw = 5.6 * [Math]::Sqrt([Math]::Max(0.0, 1 - [Math]::Pow((5 - $py) / 4.8, 2))) } else { $hw = 5.6 * [Math]::Pow([Math]::Max(0.0, 1 - ($py - 5) / 12.8), 0.85) }
      $a -le $hw } { param($x, $y, $d, $s) HRim $d $s 'ic' 'fb' 1 }
    MDia $g 5.5 7 3 3 { param($u, $v) if ($u -lt 0 -and $v -lt 0) { '!crL' } elseif ($u -gt 0 -and $v -gt 0) { '!crD' } else { '!cr' } }
    $p = @(@(5,3), @(8,6), @(5,10), @(2,6))[$f]; WP $g $p[0] $p[1] '!gl' } }

# The evil biome's: a dark plate whose top edge is broken into teeth, thorns off its sides, and an
# eye in it that looks about and blinks (ROT).
$items += @{ n='CorruptShield'; W=16; H=16; t=10; dark='06040A'; glow=@('iris')
  pal=@{ rm='7A6A90'; eb='3E3058'; th='D8D0B0'; sc='E0E0B8'; iris='A0E040'; lid='5A4A70' }
  d={ param($g,$f)
    HFill $g 1 0 14 16 { param($px, $py) $hw = HHeater $py 6.6 8 15.9 0.8
      $top = 0.5 + 3 * [Math]::Abs((($px / 3.5) % 1) - 0.5)
      $py -ge $top -and [Math]::Abs($px - 7) -le $hw } { param($x, $y, $d, $s) HRim $d $s 'rm' 'eb' 1 }
    foreach ($p in @(@(0,6,-1), @(15,6,1), @(0,9,-1), @(15,9,1))) { WP $g $p[0] $p[1] '!th' }
    if ($f -eq 3) { WB $g 6 7 9 7 '!lid'; WP $g 5 7 '!lid'; WP $g 10 7 '!lid' }
    else { WB $g 6 6 9 8 '!sc'; WP $g 5 7 '!sc'; WP $g 10 7 '!sc'; $ix = @(7, 6, 8)[$f]; WB $g $ix 6 ($ix + 1) 8 '!iris'; WP $g ($ix + 1) 7 '!iris' } } }

# The Underworld's: a hellstone heater, an obsidian face split by a seam of lava, and a crest of
# flame licking off its top, an ember rising (ERUPTION).
$items += @{ n='EmberShield'; W=14; H=18; t=6; dark='1A0806'; glow=@('lv','fl','flH','em')
  pal=@{ hs='9A4428'; ob='34283E'; lv='FF8A30'; fl='FF9A30'; flH='FFE07A'; em='FFC060' }
  d={ param($g,$f)
    HFill $g 0 3 14 15 { param($px, $py) $hw = HHeater $py 6.5 7 14.9 0.75; $py -ge 0.5 -and [Math]::Abs($px - 7) -le $hw } { param($x, $y, $d, $s)
      if ($d -gt 2 -and $x -in 6, 7 -and $y -ge 3 -and $y -le 11) { return '!lv' }
      HRim $d $s 'hs' 'ob' 2 }
    $fl = @( @('..h....h.....', '.ff..hff..h..', 'ffff.ffff.ff.'), @('...h......h..', '..fh..hf..ff.', '.ffff.fff.fff'),
             @('.h.....h.....', '.ff..ffh..fh.', 'fff..ffff.ff.'), @('....h.....h..', '..ff.hff..ff.', '.fffffff..fff') )[$f]
    MStamp $g 1 1 $fl @{ f='!fl'; h='!flH' }
    WP $g (4 + $f * 2) (0 - [Math]::Floor($f / 2)) '!em' } }

# The last of the pre-Hardmode shields: a sun disc, a gold rim round a white face and a heart of
# light -- its rays of light turning round it (SANCTUARY).
$items += @{ n='HolyShield'; W=17; H=17; t=8; dark='1E1A0A'; glow=@('ry','hl')
  pal=@{ au='E0B040'; hw='F4ECC8'; ry='FFF0A0'; hl='FFFFFF' }
  d={ param($g,$f)
    for ($k = 0; $k -lt 8; $k++) { $a = ($k * 45 + $f * 11.25) * [Math]::PI / 180
      foreach ($r in 6.2, 7.2, 8.1) { $p = MAt 8.5 8.5 $r $a; if ($r -lt 8 -or $k % 2 -eq 0) { WP $g $p[0] $p[1] '!ry' } } }
    HFill $g 2 2 13 13 { param($px, $py) (($px - 6.5) / 6.1) * (($px - 6.5) / 6.1) + (($py - 6.5) / 6.1) * (($py - 6.5) / 6.1) -le 1 } { param($x, $y, $d, $s) HRim $d $s 'au' 'hw' 2 }
    WC $g 8.5 8.5 0 1.8 '!hl' } }

# The Guardian's promotion shield: a tower of planks bound in iron, three red chevrons painted
# up its face -- lighting one by one as the Guard builds (DISCIPLINE).
$items += @{ n='TrainingShield'; W=12; H=17; t=9; dark='1A1008'; glow=@('chH')
  pal=@{ ir='9A9EA8'; wd='8A6038'; ch='B83A2A'; chH='FF8A50' }
  d={ param($g,$f)
    HFill $g 0 0 12 17 { param($px, $py) $c = [Math]::Abs($px - 6) -gt 4.6 -and ($py -lt 1.4 -or $py -gt 15.6); $py -ge (0.5 + 0.12 * [Math]::Abs($px - 6)) -and -not $c } { param($x, $y, $d, $s)
      if ($d -gt 1 -and $y -in 1, 15) { if ($y -eq 1) { return '!irL' }; return '!ir' }
      if ($d -gt 1 -and (WMod $x 3) -eq 1) { return '!wdD' }
      HRim $d $s 'ir' 'wd' 1 }
    for ($c = 0; $c -lt 3; $c++) { $y = 11 - 4 * $c; $k = $(if ($c -lt $f) { '!chH' } else { '!ch' })
      WP $g 6 $y $k; WP $g 5 $y $k; WP $g 4 ($y + 1) $k; WP $g 7 ($y + 1) $k; WP $g 3 ($y + 2) $k; WP $g 8 ($y + 2) $k } } }

# Mythril: a bulwark whose top rail flares past its shoulders, a boss in its middle set with a
# gem -- rings of resonance spreading out from the boss (RESONANCE).
$items += @{ n='MythrilBulwark'; W=16; H=17; t=7; dark='0C1E18'; glow=@('rs','gm')
  pal=@{ ml='A0E8C8'; my='3A9880'; gm='B0FFD0'; rs='C8FFE0' }
  d={ param($g,$f)
    HFill $g 0 0 16 17 { param($px, $py) $hw = $(if ($py -lt 3) { 7.4 } else { HHeater $py 6.4 9 16.9 0.7 }); $py -ge 0.5 -and [Math]::Abs($px - 8) -le $hw } { param($x, $y, $d, $s)
      if ($y -le 2) { if ($y -eq 0) { return '!mlL' }; if ($y -eq 2) { return '!mlD' }; return '!ml' }
      HRim $d $s 'ml' 'my' 1 }
    if ($f -lt 3) { $r = 2.9 + 0.8 * $f; WC $g 8 8.5 ($r - 0.45) ($r + 0.4) '!rs' }
    WC $g 8 8.5 0 2.2 { param($dx, $dy, $r) if ($r -lt 0.9) { '!gm' } elseif ($dx + $dy -lt -0.5) { '!mlL' } else { '!mlD' } } } }

# Hallowed: a cream heater rimmed in gold, a wing spread from each side, a star on its
# face that twinkles (RADIANCE).
$items += @{ n='HallowedBulwark'; W=18; H=16; t=8; dark='1E1A0A'; glow=@('st','stH')
  pal=@{ au='E0B040'; hw='F0E4B0'; wg='FFFFFF'; st='FFC8F0'; stH='FFFFFF' }
  d={ param($g,$f)
    HFill $g 3 1 12 15 { param($px, $py) $hw = HHeater $py 5.6 9 14.9 0.65; $py -ge 0.5 -and [Math]::Abs($px - 6) -le $hw } { param($x, $y, $d, $s) HRim $d $s 'au' 'hw' 1 }
    MStamp $g 0 0 @('w..', 'ww.', 'www', '.ww', 'www', '.ww', '..w') @{ w='!wg' }
    MStamp $g 15 0 @('..w', '.ww', 'www', 'ww.', 'www', 'ww.', 'w..') @{ w='!wg' }
    $big = $f % 2 -eq 1
    WP $g 9 8 '!stH'; foreach ($o in @(@(-1,0), @(1,0), @(0,-1), @(0,1))) { WP $g (9 + $o[0]) (8 + $o[1]) '!st' }
    if ($big) { foreach ($o in @(@(-2,0), @(2,0), @(0,-2), @(0,2))) { WP $g (9 + $o[0]) (8 + $o[1]) '!st' } } } }

# The eclipse's: a round shield dark as the moon gone over the sun, the sun's last sliver a gold
# crescent down its right edge -- and the diamond ring of light running along it (ECLIPSE).
$items += @{ n='NightfallBarrier'; W=16; H=16; t=8; dark='0A0812'; glow=@('gl')
  pal=@{ nf='4A3A70'; au='FFD040'; gl='FFFFFF' }
  d={ param($g,$f)
    HFill $g 1 1 14 14 { param($px, $py) (($px - 7) / 6.9) * (($px - 7) / 6.9) + (($py - 7) / 6.9) * (($py - 7) / 6.9) -le 1 } { param($x, $y, $d, $s)
      $px = $x + 0.5; $py = $y + 0.5
      if ((($px - 5.6) / 6.6) * (($px - 5.6) / 6.6) + (($py - 7) / 6.9) * (($py - 7) / 6.9) -gt 1) { if ($py -lt 5) { return '!auL' }; if ($py -gt 10) { return '!auD' }; return '!au' }
      HRim $d $s 'nf' 'nf' 1 }
    $p = @(@(11,2), @(14,6), @(14,9), @(11,13))[$f]; WP $g $p[0] $p[1] '!gl' } }

# The Plaguebringer's: a tall oval wall, a beetle's back -- two shell halves meeting at a raised
# spine, each with its sheen -- rimmed in chlorophyte -- venom bubbling up the spine (PLAGUE).
$items += @{ n='PlaguebringerWall'; W=14; H=18; t=8; dark='080C04'; glow=@('vm')
  pal=@{ ch='8AC040'; bs='4A3A6A'; sp='7A6A9A'; vm='C8FF60' }
  d={ param($g,$f)
    HFill $g 0 0 14 18 { param($px, $py) (($px - 7) / 6.7) * (($px - 7) / 6.7) + (($py - 9) / 8.8) * (($py - 9) / 8.8) -le 1 } { param($x, $y, $d, $s)
      if ($d -gt 1 -and $x -in 6, 7) { if ($x -eq 6) { return '!spL' }; return '!spD' }
      if ($d -gt 1 -and "$x,$y" -in '3,4', '2,5', '2,6', '2,7', '9,4', '9,5', '9,6') { return '!bsL' }
      HRim $d $s 'ch' 'bs' 1 }
    foreach ($k in 0, 1) { $y = 15 - ((WMod ($f + 2 * $k) 4) * 3); WP $g $(if ($k -eq 0) { 6 } else { 7 }) $y '!vm' } } }

# Luminite: a hexagon of moon crystal, a pale rim round a deep face, a crystal at its heart that
# breathes in and out (LUNAR TIDE).
$items += @{ n='LuminiteBarrier'; W=14; H=17; t=10; dark='061416'; glow=@('cg','gl')
  pal=@{ lm='A8F0E8'; ld='2A7A80'; cg='78E0D8'; gl='FFFFFF' }
  fr=@{ cg=@('58C0B8','78E0D8','B0FFF8','78E0D8') }
  d={ param($g,$f)
    HFill $g 0 0 14 17 { param($px, $py) $a = [Math]::Abs($px - 7); $a -le 6.6 -and ([Math]::Abs($py - 8.5) + 0.62 * $a) -le 8.4 } { param($x, $y, $d, $s)
      $a = [Math]::Abs($x + 0.5 - 7); if ($d -gt 2 -and ([Math]::Abs($y + 0.5 - 8.5) + 0.62 * $a) -le 4.6) { return '!cg' }
      HRim $d $s 'lm' 'ld' 2 }
    WP $g 6 6 '!gl' } }

# The capstone: an ornate disc of gold pointed at the four quarters, a gold ring round a face of
# night, and at its heart a gem that turns through the four fragments (AEGIS).
$items += @{ n='EternalAegis'; W=17; H=17; t=8; dark='14100A'; glow=@('gm','gmH')
  pal=@{ gd='D8B860'; ef='2E2244'; gm='F08030'; gmH='FFFFFF' }
  fr=@{ gm=@('F08030','30D0B0','F060D0','60A0FF') }
  d={ param($g,$f)
    HFill $g 0 0 17 17 { param($px, $py) $dx = [Math]::Abs($px - 8.5); $dy = [Math]::Abs($py - 8.5)
      ($dx * $dx + $dy * $dy) -le 38 -or (($dx + $dy) -le 8.4 -and ($dx -lt 1.2 -or $dy -lt 1.2)) } { param($x, $y, $d, $s)
      $dx = $x + 0.5 - 8.5; $dy = $y + 0.5 - 8.5; $r = [Math]::Sqrt($dx * $dx + $dy * $dy)
      if ($r -ge 3.4 -and $r -le 4.3) { if ($dx + $dy -lt 0) { return '!gdL' }; return '!gdD' }
      HRim $d $s 'gd' 'ef' 2 }
    WC $g 8.5 8.5 0 2.3 '!gm'; WP $g 7 7 '!gmH' } }

# ---------------------------------------------------------------------------------------------
$Only = $env:ETERNIA_ONLY
$lightK = 0.50; $rimK = @(0.76, 0.76); $mergeT = 10
$made = @()
# A shield with a design of its own in tools/weapons (D-069) is drawn by node tools/gen_weapons.js and
# is skipped here.
$byJs = @(Get-ChildItem (Join-Path $PSScriptRoot 'weapons') -Filter *.js | % { [regex]::Matches((Get-Content -Raw $_.FullName), 'path:\s*"[^"]*/(\w+)"') | % { $_.Groups[1].Value } })
foreach ($s in $items) {
  if ($Only -and -not (($Only -split ',') -contains $s.n)) { continue }
  if ($byJs -contains $s.n) { continue }
  $tones = WTones $s.pal $lightK
  $frames = @()
  for ($f=0;$f -lt 4;$f++){
    # A part whose colour changes frame by frame keeps its frame-0 rim: an outline never flickers.
    $pal = WCopyPal $tones; $ol = @{}
    if ($s.fr) { foreach ($k in $s.fr.Keys) { $pal[$k] = $s.fr[$k][$f]; if (-not ($s.glow -ccontains $k)) { $pal[$k + '~rim'] = $tones[$k]; $ol[$k] = $k + '~rim' } } }
    $g = WGrid ($s.W + 2) ($s.H + 2)
    & $s.d $g $f
    $g = WShade $g
    $g = WOutline $g $s.glow
    $frames += (WRender $g $pal $s.dark $ol $rimK)
  }
  WMerge $frames $mergeT
  $sheet = WStack $frames; foreach ($b in $frames) { $b.Dispose() }
  $sheet.Save((Join-Path $shieldDir ($s.n + ".png")), [System.Drawing.Imaging.ImageFormat]::Png)
  $made += @{ N=$s.n; B=$sheet; F=4; FH=[int]($sheet.Height / 4) }
  Write-Host ("  {0,-24} {1}x{2} a frame   (`"{0}`", 4, {3})," -f $s.n, $sheet.Width, ($sheet.Height / 4), $s.t)
}
$prev = Join-Path $env:TEMP "eternia_shields_preview.png"
WPreview $made $prev 3
foreach ($m in $made) { $m.B.Dispose() }
Write-Host ("{0} shields (preview: {1})" -f $made.Count, $prev)
