$ErrorActionPreference = "Stop"

# tools/gen_bows.ps1 -- every bow and crossbow, one by one (D-060): the Archer's 16 bows, the
# Ranger's Training Bow and his two ore-ladder bows (Revenite Longbow, Nullsteel Repeater), and the
# promotion's Longbow (the Archer) and Resonant Crossbow (the Virtuoso).
#
# Until 2026-12-12 gen_items.ps1 drew them: the 18 bows were one thin D recoloured, smaller than
# vanilla's, with a thick white string. Now each is drawn from its name and what it does, and moves
# (4 frames, stacked; Content/Systems/WeaponAnimationSystem.cs): the Falcon Bow's three pips count
# to its third shot, a worm peeks out of the Corrupt Hunter's grip, the Crimson Hunter's heart
# beats, lava runs the Molten Longbow, the Longbow's string hums, the Mythril Precision Bow's cams
# turn, an icicle grows on the Frostpiercer and breaks, the moon crosses the Eclipse Recurve's sun,
# the Celestial Horizon's four fragments flare in turn, the Resonant Crossbow's fork rings...
#
# A bow lies as vanilla's do: the string a straight line on the left, the limbs bowing out to the
# right like a D, the grip at the middle. BowCurve draws the limbs: one row at a time, the inner
# pixel (toward the string, toward the light) lit and the outer one shaded. Sizes sit on vanilla
# 1.4.4.9 (art px): Wooden Bow 8x16, Demon Bow 9x20, Molten Fury 9x18, Tendon Bow 11x20, Pulse Bow
# 14x23, Daedalus Stormbow 15x31, Phantasm 16x27; the repeaters 26x10.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_bows.ps1
#   ($env:ETERNIA_ONLY = 'FalconBow,Longbow' draws just those)

. (Join-Path $PSScriptRoot "weapon-kit.ps1")
$repoRoot = Split-Path -Parent $PSScriptRoot
$ranger = Join-Path $repoRoot "Content\Items\Weapons\Ranger"
$promo  = Join-Path $repoRoot "Content\Items\Weapons\Promotion"
$bows = @()

# A bow's curve: t runs 0 (top tip) to 1 (bottom tip); the D sits x0 at the tips and x0 + a at the
# grip, round like vanilla's (a half ellipse, $q 0.5; higher is flatter at the tips, a sine-like
# V). A recurve's tips ($hook px, over the last $hl of each limb) curl forward, away from the
# string, after the limb has met it. $wob bends a crooked branch.
function DCurve($x0, $a, $hook = 0, $hl = 0, $wob = 0, $q = 0.6) {
  return { param($t)
    $t = [Math]::Max(0.0, [Math]::Min(1.0, $t)); $e = [Math]::Min($t, 1 - $t)
    if ($hl -gt 0 -and $e -lt $hl) { $v = $x0 + $hook * [Math]::Pow(($hl - $e) / $hl, 1.5) }
    else { $u = 2 * ($t - $hl) / (1 - 2 * $hl) - 1; $v = $x0 + $a * [Math]::Pow([Math]::Max(0.0, 1 - $u * $u), $q) }
    $v + $wob * [Math]::Sin(4 * [Math]::PI * $t) }.GetNewClosure()
}
function BowRound($v) { return [int][Math]::Round($v, [MidpointRounding]::AwayFromZero) }
function BowX($xf, $t) { return (BowRound (& $xf $t)) }
# A limb row's span (inner x, outer x): the band the curve sweeps through the row, $th wide. On a
# slope the row widens -- a diagonal limb stays as thick as an upright one instead of breaking
# into a staircase of 2-pixel steps.
function BowSpan($xf, $y, $y0, $y1, $th) {
  $ca = & $xf (($y - 0.5 - $y0) / [double]($y1 - $y0)); $cb = & $xf (($y + 0.5 - $y0) / [double]($y1 - $y0))
  return @((BowRound ([Math]::Min($ca, $cb))), ((BowRound ([Math]::Max($ca, $cb))) + $th - 1))
}
# The usual tones across a limb: the inner pixel (toward the string, the light) lit, the outer one
# shaded, any between plain.
function BowTone($m, $k, $n) { return '!' + $m + $(if ($k -eq 0) { 'L' } elseif ($k -eq $n - 1) { 'D' } else { '' }) }
# The limbs, row by row from $y0 to $y1. $m is a material (BowTone), or a scriptblock
# (t, k, n, y) -> the final key, k counting 0 (inner) to n-1 (outer).
function BowCurve($g, $y0, $y1, $xf, $th, $m) {
  for ($bcY = $y0; $bcY -le $y1; $bcY++) {
    $bcT = ($bcY - $y0) / [double]($y1 - $y0)
    $bcS = BowSpan $xf $bcY $y0 $y1 $th
    $bcN = $bcS[1] - $bcS[0] + 1
    for ($bcI = 0; $bcI -lt $bcN; $bcI++) {
      $bcK = $(if ($m -is [scriptblock]) { [string](& $m $bcT $bcI $bcN $bcY) } else { BowTone $m $bcI $bcN })
      if ($bcK) { WP $g ($bcS[0] + $bcI) $bcY $bcK }
    }
  }
}
# The string: straight down column $x, between the rows where the limbs meet it.
function BowString($g, $x, $y0, $y1, $hl, $key) {
  $d = $(if ($hl -gt 0) { [int][Math]::Ceiling($hl * ($y1 - $y0)) } else { 1 })
  WL $g $x ($y0 + $d) $x ($y1 - $d) $key
}

# ================================ THE RANGER'S PLAIN BOWS ================================

# The Ranger's first bow: pale practice wood, a red-and-white grip, and a red ribbon tied at the
# string's nocking point that flutters.
$bows += @{ n='TrainingBow'; W=10; H=18; t=11; dark='1A120C'; glow=@('str')
  pal=@{ w='B08860'; tp='5A3A24'; str='C8C0B0'; cl='C83A3A'; cw='E8E4DC'; rb='D83A3A' }
  d={ param($g,$f)
    $xf = DCurve 2 5
    BowString $g 2 0 17 0 '!str'
    BowCurve $g 0 17 $xf 2 { param($t,$k,$n,$y) if ($y -eq 7 -or $y -eq 10) { '!cl' } elseif ($y -eq 8 -or $y -eq 9) { '!cw' } else { BowTone 'w' $k $n } }
    WP $g 2 0 '!tp'; WP $g 2 17 '!tp'
    foreach ($p in @(@(@(1,8),@(0,9)), @(@(1,8),@(0,8),@(0,9)), @(@(1,8),@(1,9),@(0,10)), @(@(1,8),@(0,8)))[$f]) { WP $g $p[0] $p[1] '!rb' } } }

# A bent branch with its bark on, a knot or two, a twig that kept its leaves, vine round the grip
# and a string of gel. The leaves flutter.
$bows += @{ n='HuntersBranch'; W=11; H=18; t=10; dark='1A120A'; glow=@('str')
  pal=@{ bk='7A5434'; knot='3E2A1A'; vn='4A8A2A'; lf='6AB03A'; str='7AB4E0' }
  d={ param($g,$f)
    $xf = DCurve 1 5 -wob 0.6
    BowString $g 1 0 17 0 '!str'
    BowCurve $g 0 17 $xf 2 { param($t,$k,$n,$y) if ($y -ge 7 -and $y -le 10 -and ($y % 2 -eq 1)) { '!vn' } elseif ($k -eq $n - 1 -and ($y -eq 5 -or $y -eq 12)) { '!knot' } else { BowTone 'bk' $k $n } }
    $h = (BowSpan $xf 4 0 17 2)[1]; WL $g ($h + 1) 4 ($h + 2) 2 '!bk'; $ex = $h + 2
    foreach ($p in @(@(@(1,1),@(0,1)), @(@(1,2),@(0,1)), @(@(1,1),@(1,0)), @(@(1,2),@(1,1)))[$f]) { WP $g ($ex + $p[0]) $p[1] '!lf' }
    $h = (BowSpan $xf 14 0 17 2)[1]; WP $g ($h + 1) 14 '!lf'
    foreach ($p in @(@(2,14), @(2,15), @(1,15), @(2,15))[$f]) { WP $g ($h + $p[0]) $p[1] '!lf' } } }

# A tall slender longbow of pale ash with carved rings and horn nocks: built to shoot far. A
# firefly circles it.
$bows += @{ n='WoodlandLongbow'; W=10; H=22; t=11; dark='1C140C'; glow=@('str','ff')
  pal=@{ w='C8A878'; rg='7A5A38'; lt='6A3E22'; hn='EDE2C8'; str='B0A488'; ff='E8FF6A' }
  d={ param($g,$f)
    $xf = DCurve 1 4.5
    BowString $g 1 0 21 0 '!str'
    BowCurve $g 0 21 $xf 2 { param($t,$k,$n,$y) if ($y -eq 4 -or $y -eq 17) { '!rg' } elseif ($y -ge 9 -and $y -le 12) { BowTone 'lt' $k $n } else { BowTone 'w' $k $n } }
    WP $g 1 0 '!hn'; WP $g 1 21 '!hn'
    $p = @(@(7,1),@(9,2),@(9,5),@(8,3))[$f]; WP $g $p[0] $p[1] '!ff' } }

# Its limbs are a falcon's wings, a cream feather tip on every other row; a falcon's head looks out from the
# grip. Three pips on the grip count the shots to the third, which strikes harder -- then flash.
$bows += @{ n='FalconBow'; W=12; H=20; t=10; dark='1A120C'; glow=@('str','eye','pOn','pFl')
  pal=@{ fb='8A5A34'; fc='E8D8B0'; fd='3A2A1E'; gw='3A2A1E'; fh='6A4A30'; bk='F0C040'; eye='FFE060'; ch='E8D8B0'; pOn='FFD860'; pOff='5A4426'; pFl='FFFFFF'; str='C8BCA0' }
  d={ param($g,$f)
    $xf = DCurve 1 5
    BowString $g 1 0 19 0 '!str'
    BowCurve $g 0 19 $xf 3 { param($t,$k,$n,$y) if ($y -ge 8 -and $y -le 11) { $(if ($k -lt $n - 1) { BowTone 'gw' $k ($n - 1) } else { '' }) } elseif ($k -eq $n - 1 -and $y -ge 2 -and $y -le 17) { $(if ($y % 2) { '!fc' } else { '' }) } elseif ($k -eq $n - 1) { '' } else { BowTone 'fb' $k ($n - 1) } }
    $s = BowSpan $xf 9 0 19 2; $h = $s[1]
    WB $g ($h + 1) 8 ($h + 2) 10 'fh'; WP $g ($h + 2) 8 '!eye'; WP $g ($h + 1) 10 '!ch'; WP $g ($h + 3) 9 '!bk'; WP $g ($h + 3) 10 '!bk'
    $lit = @(1,2,3,3)[$f]; for ($i=0;$i -lt 3;$i++){ WP $g ($s[0] - 1) (8 + $i) $(if ($f -eq 3) { '!pFl' } elseif ($i -lt $lit) { '!pOn' } else { '!pOff' }) } } }

# A bow of sky: cloud-blue limbs whose tips curl like wind, a feather at the grip -- and the wind
# streaming past it.
$bows += @{ n='WindWhisper'; W=11; H=20; t=8; dark='101A2C'; glow=@('str','wd')
  pal=@{ sk='7AAEDC'; sw='F4FAFF'; gr='5A88C0'; fe='FFFFFF'; str='C0DCF8'; wd='DDF2FF' }
  d={ param($g,$f)
    foreach ($row in 5,14) { $s = WMod (3 * $f + $(if ($row -eq 5) { 0 } else { 6 })) 12; for ($i=0;$i -lt 3;$i++){ WP $g ($s - 1 + $i) $row '!wd' } }
    $xf = DCurve 1 5 -hook 1.5 -hl 0.12
    BowString $g 1 0 19 0.12 '!str'
    BowCurve $g 0 19 $xf 2 { param($t,$k,$n,$y) if ($y -ge 8 -and $y -le 11) { BowTone 'gr' $k $n } else { BowTone 'sk' $k $n } }
    WP $g ((BowSpan $xf 0 0 19 2)[1]) 0 '!sw'; WP $g ((BowSpan $xf 19 0 19 2)[1]) 19 '!sw'
    $h = (BowSpan $xf 11 0 19 2)[1]; WP $g ($h + 1) 11 '!fe'; WP $g ($h + 1) 12 '!fe'; WP $g ($h + 2) 13 '!fe' } }

# Jungle wood wound with vine, a hornet's stinger at each tip -- and a hornet buzzing round it.
$bows += @{ n='JungleStinger'; W=11; H=20; t=9; dark='14180A'; glow=@('str','hw')
  pal=@{ jw='6A7A2A'; vn='2E8A2A'; sy='F0D040'; sk='2A2420'; stp='1A1414'; gr='4A3A1E'; str='A8B888'; hy='F0D040'; hk='2A2420'; hw='E8F4FF' }
  d={ param($g,$f)
    $xf = DCurve 1 5
    BowString $g 1 1 18 0 '!str'
    BowCurve $g 1 18 $xf 2 { param($t,$k,$n,$y) if ($y -le 3 -or $y -ge 16) { $(if ($y -eq 2 -or $y -eq 17) { '!sk' } else { '!sy' }) } elseif ($y -ge 8 -and $y -le 11) { BowTone 'gr' $k $n } elseif ($k -eq $n - 1 -and $y % 3 -eq 2) { '!vn' } else { BowTone 'jw' $k $n } }
    WP $g 1 0 '!stp'; WP $g 1 19 '!stp'
    $p = @(@(7,1),@(9,3),@(9,6),@(8,2))[$f]; WP $g $p[0] $p[1] '!hy'; WP $g ($p[0] + 1) $p[1] '!hk'; WP $g $p[0] ($p[1] - 1) '!hw' } }

# Demonite limbs with ebon thorns; a vile worm coils round the grip and peeks out to bite.
$bows += @{ n='CorruptHunter'; W=11; H=20; t=10; dark='120C18'; glow=@('str')
  pal=@{ dm='6A4A9A'; spk='A890C8'; str='9A88B8'; wm='B07A98'; wseg='6A4462'; wmth='E05A6A' }
  d={ param($g,$f)
    $xf = DCurve 1 5
    BowString $g 1 0 19 0 '!str'
    BowCurve $g 0 19 $xf 2 { param($t,$k,$n,$y) if ($y -ge 7 -and $y -le 12) { $(if ($y % 2) { '!wm' } else { '!wseg' }) } else { BowTone 'dm' $k $n } }
    foreach ($sy in 3,6,13,16) { $h = (BowSpan $xf $sy 0 19 2)[1]; $dy = $(if ($sy -lt 10) { -1 } else { 1 }); WP $g ($h + 1) $sy '!spk'; WP $g ($h + 2) ($sy + $dy) '!spk' }
    $h = (BowSpan $xf 9 0 19 2)[1]; $len = @(0,1,2,1)[$f]
    if ($len -ge 1) { WP $g ($h + 1) 9 '!wm' }
    if ($len -ge 2) { WP $g ($h + 2) 9 '!wm'; WP $g ($h + 2) 10 '!wmth' } } }

# Crimtane limbs set with teeth, a string of red sinew, and a heart at the grip that beats: its
# critical hits heal.
$bows += @{ n='CrimsonHunter'; W=12; H=20; t=8; dark='1A0808'; glow=@('str')
  pal=@{ ct='A82A2A'; th='F0E8D8'; str='B04848'; ht='E0303A'; htL='FF8A8A'; gr='5A1A1E' }
  d={ param($g,$f)
    $xf = DCurve 1 5
    BowString $g 1 0 19 0 '!str'
    BowCurve $g 0 19 $xf 2 { param($t,$k,$n,$y) if ($y -ge 8 -and $y -le 11) { BowTone 'gr' $k $n } else { BowTone 'ct' $k $n } }
    foreach ($ty in 3,6,13,16) { WP $g ((BowSpan $xf $ty 0 19 2)[1] + 1) $ty '!th' }
    $hx = (BowSpan $xf 9 0 19 2)[1]
    if ($f % 2 -eq 0) { foreach ($x in 0,1,3,4) { WP $g ($hx + $x) 8 '!ht' }; WB $g $hx 9 ($hx + 4) 9 '!ht'; WB $g ($hx + 1) 10 ($hx + 3) 10 '!ht'; WP $g ($hx + 2) 11 '!ht'; WP $g $hx 8 '!htL' }
    else { WP $g ($hx + 1) 9 '!ht'; WP $g ($hx + 3) 9 '!ht'; WB $g ($hx + 1) 10 ($hx + 3) 10 '!ht'; WP $g ($hx + 2) 11 '!ht'; WP $g ($hx + 1) 9 '!htL' } } }

# Hellstone limbs split by lava that runs down them, a dark ember string, sparks rising off the top.
$bows += @{ n='MoltenLongbow'; W=10; H=22; t=9; dark='140806'; glow=@('str','lv','lvHot','em')
  pal=@{ hs='5A2A24'; hsL='8A4A3A'; lv='FF8C28'; lvHot='FFE07A'; str='A04428'; em='FFB040'; gr='2A1A18' }
  d={ param($g,$f)
    $xf = DCurve 1 4.5
    BowString $g 1 0 21 0 '!str'
    BowCurve $g 0 21 $xf 2 { param($t,$k,$n,$y) if ($y -ge 9 -and $y -le 12) { BowTone 'gr' $k $n } elseif ($k -eq $n - 1) { '!hsD' } elseif ($y % 4 -eq 0) { '!hsL' } elseif ((WMod ($y - 2 * $f) 8) -lt 2) { '!lvHot' } else { '!lv' } }
    foreach ($p in @(@(,@(8,4)), @(@(8,2),@(9,5)), @(,@(8,0)), @(,@(9,3)))[$f]) { WP $g $p[0] $p[1] '!em' } } }

# ================================ THE ARCHER'S PROMOTION ================================

# The Archer's longbow, given when the Wall falls: plain yew, a leather grip, horn nocks -- and a
# string that hums.
$bows += @{ n='Longbow'; dir=$promo; W=9; H=22; t=12; dark='1A100A'; glow=@('str')
  pal=@{ yw='C88A4A'; lt='5A3422'; hn='EDE2C8'; str='B8AE98' }
  d={ param($g,$f)
    $xf = DCurve 1 4
    $o = @(0,1,0,-1)[$f]; for ($y=1;$y -le 20;$y++){ WP $g (BowRound (1 + $o * [Math]::Sin([Math]::PI * ($y - 1) / 19))) $y '!str' }
    BowCurve $g 0 21 $xf 2 { param($t,$k,$n,$y) if ($y -ge 9 -and $y -le 12) { BowTone 'lt' $k $n } else { BowTone 'yw' $k $n } }
    WP $g 1 0 '!hn'; WP $g 1 21 '!hn' } }

# ================================ THE ORE LADDER ================================

# Soul-metal limbs, dark green, set with three red soul-stones each that wake from the grip out --
# it drives an arrow harder than anything at its tier.
$bows += @{ n='ReveniteLongbow'; W=10; H=22; t=11; dark='0C1410'; glow=@('str','gmOn')
  pal=@{ rvL='5AAA78'; rv='2E6A44'; rvD='1A4028'; gm='6A1818'; gmOn='FF5050'; str='A8B8A8'; gr='1E2A22'; acc='C43838' }
  d={ param($g,$f)
    $xf = DCurve 1 4.5
    $gems = @{ 8=0; 13=0; 5=1; 16=1; 2=2; 19=2 }
    BowString $g 1 0 21 0 '!str'
    BowCurve $g 0 21 $xf 2 { param($t,$k,$n,$y) if ($y -eq 10 -or $y -eq 11) { '!acc' } elseif ($y -eq 9 -or $y -eq 12) { BowTone 'gr' $k $n } elseif ($gems.ContainsKey($y) -and $k -eq $n - 1) { $(if ($gems[$y] -eq $f) { '!gmOn' } else { '!gm' }) } else { BowTone 'rv' $k $n } } } }

# ================================ THE ARCHER'S HARDMODE BOWS ================================

# A compound bow: a straight mythril riser, short stiff limbs, cams at the tips, a sight pin and
# a stabilizer. The cams turn; the sight pin brightens -- the Perfect Shot.
$bows += @{ n='MythrilPrecisionBow'; W=13; H=24; t=9; dark='0E1818'; glow=@('str','pin')
  pal=@{ my='5AA8A0'; cm='C8D0D8'; nt='2A3438'; hub='3A4448'; gr='2A3A3A'; sr='8A9AA0'; pin='7AFFE8'; stab='3A4448'; wt='6A7A80'; str='A8B8B8' }
  fr=@{ pin=@('3AB8A0','7AFFE8','FFFFFF','7AFFE8') }
  d={ param($g,$f)
    WL $g 1 2 1 21 '!str'
    foreach ($cy in 2,21) { WB $g 2 ($cy - 1) 4 ($cy + 1) 'cm'; WP $g 3 $cy '!hub'; $n = @(@(0,-1),@(1,0),@(0,1),@(-1,0))[$f]; WP $g (3 + $n[0]) ($cy + $n[1]) '!nt' }
    WL $g 4 3 7 7 'my'; WL $g 5 3 8 7 'my'; WL $g 4 20 7 16 'my'; WL $g 5 20 8 16 'my'
    WB $g 7 7 8 16 'my'; WB $g 7 10 8 13 'gr'
    WB $g 9 8 10 8 'sr'; WP $g 11 7 'sr'; WP $g 12 8 'sr'; WP $g 11 9 'sr'; WP $g 11 8 '!pin'
    WB $g 9 14 11 14 'stab'; WB $g 12 13 12 15 'wt' } }

# Limbs of ice with crystals growing out of them and a frozen core at the grip; an icicle grows
# under the lower tip, longer and longer, and breaks.
$bows += @{ n='Frostpiercer'; W=12; H=24; t=9; dark='0E1626'; glow=@('str','core')
  pal=@{ icL='F0FCFF'; ic='9AD4F0'; icD='5A9AC8'; cr='C8F0FF'; cg='3A78B0'; core='E8FFFF'; str='B0D8F0'; drip='E8F8FF' }
  fr=@{ core=@('A8E8FF','E8FFFF','FFFFFF','E8FFFF') }
  d={ param($g,$f)
    $xf = DCurve 1 5
    BowString $g 1 0 20 0 '!str'
    BowCurve $g 0 20 $xf 2 { param($t,$k,$n,$y) if ($y -eq 10) { '!core' } elseif ($y -eq 9 -or $y -eq 11) { BowTone 'cg' $k $n } else { BowTone 'ic' $k $n } }
    foreach ($cy in 3,6,14,17) { $h = (BowSpan $xf $cy 0 20 2)[1]; $dy = $(if ($cy -lt 10) { -1 } else { 1 }); WP $g ($h + 1) $cy '!cr'; WP $g ($h + 2) ($cy + $dy) '!cr' }
    $h = (BowSpan $xf 10 0 20 2)[1]; WP $g ($h + 1) 10 '!cr'
    $len = @(1,2,3,0)[$f]; for ($i=1;$i -le $len;$i++){ WP $g 1 (20 + $i) '!drip' }
    if ($f -eq 3) { WP $g 1 23 '!drip' } } }

# Chlorophyte grown into a bow: leaves at the tips, glowing crystals in the limbs, a seed pod for a
# grip -- and a tendril that uncurls from it, feeling for the target its arrows home on.
$bows += @{ n='ChlorophyteSniperBow'; W=13; H=26; t=10; dark='0C1A0C'; glow=@('str','cx')
  pal=@{ cp='4AA040'; lf='8AE05A'; lfD='3A8A2A'; sd='2E6A2A'; cx='B8FF8A'; td='7AD04A'; str='A8C890' }
  d={ param($g,$f)
    $xf = DCurve 1 6
    BowString $g 1 0 25 0 '!str'
    BowCurve $g 0 25 $xf 2 { param($t,$k,$n,$y) if ($y -ge 11 -and $y -le 14) { BowTone 'sd' $k $n } elseif (($y -eq 7 -or $y -eq 18) -and $k -eq $n - 1) { '!cx' } else { BowTone 'cp' $k $n } }
    foreach ($ly in 3,22) { $h = (BowSpan $xf $ly 0 25 2)[1]; $dy = $(if ($ly -lt 12) { -1 } else { 1 }); WP $g ($h + 1) $ly '!lf'; WP $g ($h + 2) ($ly + $dy) '!lf'; WP $g ($h + 1) ($ly + $dy) '!lfD' }
    $h = (BowSpan $xf 12 0 25 2)[1]; WB $g ($h + 1) 11 ($h + 1) 14 'sd'
    foreach ($p in @(@(@(0,0),@(1,-1)), @(@(0,0),@(1,0),@(2,-1)), @(@(0,0),@(1,0),@(2,0),@(2,-1)), @(@(0,0),@(1,0),@(2,-1)))[$f]) { WP $g ($h + 2 + $p[0]) (12 + $p[1]) '!td' } } }

# A black recurve rimmed in orange corona, with a sun at the grip that the moon crosses: partial,
# deeper, total (the corona blazes), past.
$bows += @{ n='EclipseRecurve'; W=13; H=26; t=10; dark='0C0A10'; glow=@('str','sun','cor')
  pal=@{ ec='2A2434'; ecL='4A4060'; co='FF8A2A'; str='A898B8'; gr='1A1622'; sun='FFB040'; moon='140E1A'; cor='FFE08A' }
  d={ param($g,$f)
    $mo = @(-2,-1,0,1)[$f]
    if ($mo -eq 0) { WC $g 11 13 2.1 2.9 '!cor' }
    $xf = DCurve 1 6 -hook 2.5 -hl 0.12
    BowString $g 1 0 25 0.12 '!str'
    BowCurve $g 0 25 $xf 2 { param($t,$k,$n,$y) if ($y -ge 11 -and $y -le 14) { BowTone 'gr' $k $n } elseif ($k -eq $n - 1) { '!co' } elseif ($k -eq 0) { '!ecL' } else { '!ec' } }
    WC $g 11 13 0 2.1 '!sun'
    for ($y=11;$y -le 14;$y++){ for ($x=9;$x -le 12;$x++){ $sd = [Math]::Sqrt([Math]::Pow($x + 0.5 - 11, 2) + [Math]::Pow($y + 0.5 - 13, 2)); $md = [Math]::Sqrt([Math]::Pow($x + 0.5 - 11 - $mo, 2) + [Math]::Pow($y + 0.5 - 13, 2)); if ($sd -le 2.1 -and $md -le 2.1) { WP $g $x $y '!moon' } } } } }

# Lihzahrd brick, mortar between the courses; glyphs in the limbs light one after another like the
# temple's traps, and a golem's face at the grip looks out with burning eyes.
$bows += @{ n='TempleJudgement'; W=13; H=26; t=10; dark='1A0C06'; glow=@('str','gOn','eye')
  pal=@{ lz='B8642A'; lzL='E0A060'; lzD='7A3A1A'; lzM='5A2A12'; gOn='FFD84A'; gOff='7A4A1A'; gf='9A5A2A'; eye='FFE060'; str='C8B880' }
  fr=@{ eye=@('C89A2A','FFE060','FFFFA0','FFE060') }
  d={ param($g,$f)
    $xf = DCurve 1 5.5
    $glyph = @{ 2=0; 23=0; 5=1; 20=1; 8=2; 17=2 }
    BowString $g 1 0 25 0 '!str'
    BowCurve $g 0 25 $xf 3 { param($t,$k,$n,$y) if ($glyph.ContainsKey($y) -and $k -eq 1) { $(if ($glyph[$y] -eq $f -or $f -eq 3) { '!gOn' } else { '!gOff' }) } elseif ($y % 3 -eq 0 -and $k -ne 0) { '!lzM' } elseif ($k -eq 0) { '!lzL' } elseif ($k -eq $n - 1) { '!lzD' } else { '!lz' } }
    WB $g 8 11 12 14 'gf'; WP $g 9 12 '!eye'; WP $g 11 12 '!eye'; WB $g 9 14 11 14 '!lzM' } }

# A dragon's spine bent into a bow, ribs jutting from it, and the dragon's skull at the grip with a
# sea-green eye; a mist of the deep curls up from its jaws.
$bows += @{ n='DragonboneBow'; W=14; H=28; t=9; dark='14120C'; glow=@('str','eye','ms')
  pal=@{ bn='E0D8C0'; bnL='FFF8E8'; bnD='A89A80'; vt='8A7C64'; rib='D8D0B8'; sk='E8E0C8'; eye='6AF0E0'; jw='C8C0A8'; tooth='FFFFFF'; ms='A0F0E8'; str='90C8C0' }
  fr=@{ eye=@('3AB8A8','6AF0E0','C8FFF8','6AF0E0') }
  d={ param($g,$f)
    $xf = DCurve 1 6
    BowString $g 1 0 27 0 '!str'
    BowCurve $g 0 27 $xf 2 { param($t,$k,$n,$y) if ($y % 3 -eq 0) { '!vt' } elseif ($k -eq 0) { '!bnL' } elseif ($k -eq $n - 1) { '!bnD' } else { '!bn' } }
    foreach ($ry in 4,7,10) { $h = (BowSpan $xf $ry 0 27 2)[1]; WL $g ($h + 1) $ry ($h + 2) ($ry - 1) '!rib'; $ly = 27 - $ry; $h = (BowSpan $xf $ly 0 27 2)[1]; WL $g ($h + 1) $ly ($h + 2) ($ly + 1) '!rib' }
    $gx = (BowSpan $xf 13 0 27 2)[1] - 1; WB $g $gx 12 ($gx + 1) 15 'sk'
    WB $g ($gx + 2) 12 ($gx + 5) 13 'sk'; WP $g ($gx + 3) 12 '!eye'; WB $g ($gx + 2) 14 ($gx + 4) 14 'jw'; WP $g ($gx + 5) 14 '!tooth'
    foreach ($p in @(@(,@(6,11)), @(@(6,10),@(6,11)), @(@(6,9),@(6,10)), @(,@(6,8)))[$f]) { WP $g ($gx + $p[0]) $p[1] '!ms' } } }

# ================================ THE ARCHER'S LUNAR BOWS ================================

# Built from the four pillars' fragments, a band of each along both limbs -- stardust at the tips,
# then nebula, vortex, solar at the grip -- and they flare in turn.
$bows += @{ n='CelestialHorizon'; W=14; H=30; t=9; dark='0A0A18'; glow=@('str','soHot','voHot','neHot','sdHot','st')
  pal=@{ so='E8642A'; vo='2AB898'; ne='C83AB0'; sd='4A88E8'; soHot='FFD8A0'; voHot='B0FFE8'; neHot='FFB8F0'; sdHot='C8E0FF'; lm='6AE0C8'; st='FFFFFF'; str='A8D0E8' }
  d={ param($g,$f)
    $segs = @('sd','ne','vo','so'); $hot = @('so','vo','ne','sd')[$f]
    $xf = DCurve 1 6.5 -hook 1.5 -hl 0.08
    BowString $g 1 0 29 0.08 '!str'
    BowCurve $g 0 29 $xf 2 { param($t,$k,$n,$y) if ($y -ge 13 -and $y -le 16) { BowTone 'lm' $k $n } else { $s = $segs[[Math]::Min(3, [int][Math]::Floor([Math]::Min($t, 1 - $t) / 0.125))]; if ($s -ceq $hot) { '!' + $s + 'Hot' } else { BowTone $s $k $n } } }
    $h = (BowSpan $xf 14 0 29 2)[1]
    WP $g ($h + 2) 14 '!st'; WP $g ($h + 2) 15 '!st'; WP $g ($h + 1) 14 'lm'; WP $g ($h + 1) 15 'lm' } }

# Luminite limbs rimmed in gold, the top bow of all. Set in the grip, ringed in gold, a void with
# two lights; along the limbs a dawn climbs from the tips toward it.
$bows += @{ n='EternalHorizon'; W=15; H=30; t=10; dark='060A10'; glow=@('str','li','dw','dwT')
  pal=@{ lu='4AB8A8'; luL='C8FFF4'; luD='2A6A70'; au='E8C060'; vd='0A0610'; li='E8FFF8'; liD='3A5A5A'; dw='FFF4C0'; dwT='FFC870'; str='B8E8E0' }
  d={ param($g,$f)
    $yd = [int][Math]::Round(@(0.1,0.2,0.3,0.4)[$f] * 29)
    $xf = DCurve 1 7 -hook 2.5 -hl 0.1
    BowString $g 1 0 29 0.1 '!str'
    BowCurve $g 0 29 $xf 3 { param($t,$k,$n,$y) if ($k -eq $n - 1) { '!au' } elseif ($k -eq 0 -and ($y -eq $yd -or $y -eq 29 - $yd)) { '!dw' } elseif ($k -eq 0 -and ($y -eq $yd - 1 -or $y -eq 30 - $yd)) { '!dwT' } elseif ($k -eq 0) { '!luL' } else { '!lu' } }
    $s = BowSpan $xf 14 0 29 3; $cx = ($s[0] + $s[1]) / 2.0 + 0.5
    WC $g $cx 15 2.2 3.15 '!au'; WC $g $cx 15 0 2.2 '!vd'
    $l = $(if ($f -eq 2) { '!liD' } else { '!li' }); WP $g ([int]($cx - 1.5)) 14 $l; WP $g ([int]($cx + 0.5)) 14 $l } }

# ================================ CROSSBOWS ================================

# The top of the Ranger's ore ladder: a fast soul-metal repeater, a magazine of bolts on its back
# feeding one into the groove each shot; its prod is broken nullsteel held together by the void.
$bows += @{ n='NullsteelRepeater'; W=28; H=13; t=8; dark='0C0814'; glow=@('str','vd','btH')
  pal=@{ nsL='6A5A98'; ns='3A2A58'; nsD='241838'; vd='B060FF'; rl='5A5070'; mg='2A2040'; bt='C8C0D8'; btH='B060FF'; g='241C34'; trig='120C1A'; str='C8B8E8' }
  fr=@{ vd=@('8040D0','B060FF','F0D8FF','B060FF') }
  d={ param($g,$f)
    WL $g 25 0 19 5 '!str'; WL $g 25 12 19 7 '!str'
    WB $g 0 5 2 9 'ns'; WB $g 3 6 11 8 'ns'
    WB $g 12 5 22 7 'ns'; WB $g 13 5 21 5 'rl'
    WB $g 9 1 13 4 'mg'
    WL $g 23 5 25 0 'ns'; WL $g 22 5 24 0 'ns'; WL $g 23 7 25 12 'ns'; WL $g 22 7 24 12 'ns'
    WP $g 23 2 '!vd'; WP $g 24 2 '!vd'; WP $g 23 10 '!vd'; WP $g 24 10 '!vd'
    $bx = @(14,15,16,17)[$f]; WB $g $bx 4 ($bx + 3) 4 '!bt'; WP $g ($bx + 4) 4 '!btH'
    WB $g 7 9 9 10 'g'; WB $g 6 11 8 12 'g'; WP $g 10 9 '!trig' } }

# The Virtuoso's crossbow: golden wood, a prod curled like a lyre's horns, a tuning fork at its
# nose. The fork rings -- the wave spreads -- and a note rises off the stock.
$bows += @{ n='ResonantCrossbow'; dir=$promo; W=29; H=14; t=8; dark='1A1208'; glow=@('str','rg','note')
  pal=@{ gw='C8963A'; dk='6A4A2A'; pr='D8B048'; tf='D8DCE4'; str='F0E8D0'; rg='FFE8A0'; note='FFE070'; g='5A3A22'; trig='1E1610' }
  d={ param($g,$f)
    WL $g 22 1 16 6 '!str'; WL $g 22 12 16 7 '!str'
    WB $g 0 6 2 9 'gw'; WB $g 3 6 12 8 'gw'; WB $g 13 6 20 7 'gw'; WB $g 14 6 19 6 'dk'
    WL $g 20 5 22 1 'pr'; WP $g 23 0 'pr'; WL $g 20 8 22 12 'pr'; WP $g 23 13 'pr'
    WB $g 21 6 22 7 'tf'; WB $g 23 5 25 5 'tf'; WB $g 23 8 25 8 'tf'
    foreach ($p in @(@(), @(@(26,6),@(26,7)), @(@(27,5),@(27,6),@(27,7),@(27,8)), @(@(28,4),@(28,9)))[$f]) { WP $g $p[0] $p[1] '!rg' }
    $ny = @(5,4,3,2)[$f]; WP $g 4 $ny '!note'; WP $g 5 $ny '!note'; WP $g 5 ($ny - 1) '!note'; WP $g 5 ($ny - 2) '!note'; WP $g 6 ($ny - 2) '!note'
    WB $g 7 9 9 10 'g'; WB $g 6 11 8 12 'g'; WP $g 10 9 '!trig' } }

# ---------------------------------------------------------------------------------------------
$Only = $env:ETERNIA_ONLY
# As gen_guns.ps1: lit tops pushed toward warm white, one rim tone per material, near-twin colours
# folded into one.
$lightK = 0.50; $rimK = @(0.76, 0.76); $mergeT = 10
$made = @()
# Redrawn one by one with codixel (D-069): a sprite that a design in tools/weapons writes belongs to
# gen_weapons.js and is skipped here.
$byJs = @(Get-ChildItem (Join-Path $PSScriptRoot 'weapons') -Filter *.js | % { [regex]::Matches((Get-Content -Raw $_.FullName), 'path:\s*"[^"]*/(\w+)"') | % { $_.Groups[1].Value } })
foreach ($s in $bows) {
  if ($Only -and -not (($Only -split ',') -contains $s.n)) { continue }
  if ($byJs -contains $s.n) { continue }
  $dir = $(if ($s.dir) { $s.dir } else { $ranger })
  $tones = WTones $s.pal $lightK
  $frames = @()
  for ($f=0;$f -lt 4;$f++){
    # A part whose colour changes frame by frame keeps its frame-0 rim: an outline never flickers.
    $pal = WCopyPal $tones; $ol = @{}
    if ($s.fr) { foreach ($k in $s.fr.Keys) { $pal[$k] = $s.fr[$k][$f]; if (-not ($s.glow -ccontains $k)) { $pal[$k + '~rim'] = $tones[$k]; $ol[$k] = $k + '~rim' } } }
    $g = WGrid ($s.W + 2) ($s.H + 2)
    $script:F = $f
    & $s.d $g $f
    $g = WShade $g
    $g = WOutline $g $s.glow
    $frames += (WRender $g $pal $s.dark $ol $rimK)
  }
  WMerge $frames $mergeT
  $sheet = WStack $frames; foreach ($b in $frames) { $b.Dispose() }
  $sheet.Save((Join-Path $dir ($s.n + ".png")), [System.Drawing.Imaging.ImageFormat]::Png)
  $made += @{ N=$s.n; B=$sheet; F=4; FH=[int]($sheet.Height / 4) }
  Write-Host ("  {0,-22} {1}x{2} a frame   (`"{0}`", 4, {3})," -f $s.n, $sheet.Width, ($sheet.Height / 4), $s.t)
}
$prev = Join-Path $env:TEMP "eternia_bows_preview.png"
WPreview $made $prev 3
foreach ($m in $made) { $m.B.Dispose() }
Write-Host ("{0} bows (preview: {1})" -f $made.Count, $prev)
