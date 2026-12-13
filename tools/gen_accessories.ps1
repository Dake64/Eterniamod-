$ErrorActionPreference = "Stop"

# tools/gen_accessories.ps1 -- the accessories, one by one (D-063, extending D-060 to them).
#
# Until 2026-12-13 gen_items.ps1 drew them by a word of the name: every "Charm", "Sigil" or "Seal" came
# out as the same pendant on a cord, every "Plating" or "Ward" as the same plate, every "Rig" or
# "Capacitor" as the same box with two lights -- recoloured. Here each is drawn from its name and from
# what it does, at vanilla's size (Shark Tooth Necklace 14x15, Band of Regeneration 14x10 art
# pixels), and it MOVES: 4 frames, registered in Content/Systems/WeaponAnimationSystem.cs like the
# weapons (in the inventory slot and on the ground; an accessory is not drawn on the player).
#
# A combined accessory shows its parts (the Reliquary holds the Sigil on the Chalice's foot); a
# Covenant shows the family and its class's Eternal piece. The six closed subclasses' pieces (D-061:
# today the Necromancer's Bone Phylactery, Lich's Sigil and Soul Conduit) are left to gen_items.ps1
# until those subclasses open.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_accessories.ps1
#   ($env:ETERNIA_ONLY = 'HemophageSigil,CrimsonChalice' draws just those)
#
# Each item: n (class name), W x H art pixels, t (ticks a frame: WeaponAnimationSystem must agree),
# dark (what its outline sinks toward), glow (keys that cast no outline: light, blood, sparks),
# pal (key -> hex; the L and D tones are made by WTones unless given), fr (a key's colour per frame),
# d (the drawing: param($g, $f), art coordinates, WP adds the outline's border).

. (Join-Path $PSScriptRoot "weapon-kit.ps1")
$repoRoot = Split-Path -Parent $PSScriptRoot
$accDir = Join-Path $repoRoot "Content\Items\Accessories"
$items = @()

# ---- helpers (prefixed names: a design's scriptblock runs inside them and would see their variables)

# Fill a shape. $in (px, py) -> is the pixel whose centre is (px, py) inside (local coordinates);
# $skin (x, y, d, s) -> key, where d is how many pixels in from the edge (1 = the edge) and s which
# edge is nearer: -1 the top or the left (lit), +1 the bottom or the right (shaded), 0 even.
function AFill($g, $afX, $afY, $afW, $afH, $afIn, $afSkin) {
  $afM = New-Object 'bool[,]' $afW, $afH
  for ($afj = 0; $afj -lt $afH; $afj++) { for ($afi = 0; $afi -lt $afW; $afi++) { $afM[$afi, $afj] = [bool](& $afIn ($afi + 0.5) ($afj + 0.5)) } }
  for ($afj = 0; $afj -lt $afH; $afj++) { for ($afi = 0; $afi -lt $afW; $afi++) { if (-not $afM[$afi, $afj]) { continue }
    $afU = 1; while ($afj - $afU -ge 0 -and $afM[$afi, ($afj - $afU)]) { $afU++ }
    $afL = 1; while ($afi - $afL -ge 0 -and $afM[($afi - $afL), $afj]) { $afL++ }
    $afD = 1; while ($afj + $afD -lt $afH -and $afM[$afi, ($afj + $afD)]) { $afD++ }
    $afR = 1; while ($afi + $afR -lt $afW -and $afM[($afi + $afR), $afj]) { $afR++ }
    $afLit = [Math]::Min($afU, $afL); $afDk = [Math]::Min($afD, $afR)
    $afS = $(if ($afLit -lt $afDk) { -1 } elseif ($afDk -lt $afLit) { 1 } else { 0 })
    $afK = [string](& $afSkin $afi $afj ([Math]::Min($afLit, $afDk)) $afS)
    if ($afK) { WP $g ($afX + $afi) ($afY + $afj) $afK } } }
}
# The edge tone of a material: lit on the top-left side, shaded on the bottom-right, plain between.
function ASide($asS, $asK) { if ($asS -lt 0) { return '!' + $asK + 'L' }; if ($asS -gt 0) { return '!' + $asK + 'D' }; return '!' + $asK }
# A rim $arW pixels wide of $arRim round a face of $arFace (the rim lit top-left, shaded bottom-right).
function ARim($arD, $arS, $arRim, $arFace, $arW) { if ($arD -le $arW) { return ASide $arS $arRim }; return '!' + $arFace }
# Rows of characters in art coordinates; '.' leaves the pixel alone; $map: char -> key.
function AStamp($g, $atX, $atY, $atRows, $atMap) { for ($atR = 0; $atR -lt $atRows.Count; $atR++) { $atRow = $atRows[$atR]; for ($atC = 0; $atC -lt $atRow.Length; $atC++) { $atCh = [string]$atRow[$atC]; if ($atCh -ne '.') { WP $g ($atX + $atC) ($atY + $atR) $atMap[$atCh] } } } }
# A ring between two ellipses round (cx, cy) in art coordinates; $fn (dx, dy) -> key ('' skips).
function AEllRing($g, $aeCx, $aeCy, $aeRx, $aeRy, $aeIx, $aeIy, $aeFn) {
  $aeW = $g.GetLength(0) - 2; $aeH = $g.GetLength(1) - 2
  for ($aeY = 0; $aeY -lt $aeH; $aeY++) { for ($aeX = 0; $aeX -lt $aeW; $aeX++) {
    $aeDx = $aeX + 0.5 - $aeCx; $aeDy = $aeY + 0.5 - $aeCy
    $aeO = ($aeDx / $aeRx) * ($aeDx / $aeRx) + ($aeDy / $aeRy) * ($aeDy / $aeRy)
    $aeI = $(if ($aeIx -gt 0) { ($aeDx / $aeIx) * ($aeDx / $aeIx) + ($aeDy / $aeIy) * ($aeDy / $aeIy) } else { 2 })
    if ($aeO -le 1 -and $aeI -gt 1) { $aeK = [string](& $aeFn $aeDx $aeDy); if ($aeK) { WP $g $aeX $aeY $aeK } } } }
}

# =================================================================================================
# THE WARRIOR
# -------------------------------------------------------------------------------------------------
# The Crimson line (the Swordsman's Crimson Trail): blood, bone and dark crimson iron.

# HEMOPHAGE SIGIL (Crimson Trail floods in faster; "your technique comes back around"): a crimson
# seal ringed with fangs -- the blood-eater -- and in its maw the trail turning round on itself; a
# drop of blood swells on the lowest fang and falls.
$items += @{ n='HemophageSigil'; W=15; H=18; t=8; dark='14040A'; glow=@('bl', 'blH')
  pal=@{ ir='6A1E28'; cv='2A0610'; bn='E8DCC0'; bl='E02838'; blH='FF8A80' }
  d={ param($g, $f)
    AFill $g 0 0 15 15 { param($px, $py) $dx = $px - 7.5; $dy = $py - 7.0; $r = [Math]::Sqrt($dx * $dx + $dy * $dy); $t = [Math]::Atan2($dy, $dx)
      $k = [Math]::Round($t / ([Math]::PI / 4)); $off = [Math]::Abs($t - $k * [Math]::PI / 4) * $r
      ($r -le 4.9) -or ($r -le 7.2 -and $off -le (7.2 - $r) * 0.62) } { param($x, $y, $d, $s)
      $dx = $x + 0.5 - 7.5; $dy = $y + 0.5 - 7.0; $r = [Math]::Sqrt($dx * $dx + $dy * $dy)
      if ($r -gt 4.9) { if ($dx + $dy -lt -0.5) { return '!bnL' }; if ($dx + $dy -gt 0.5) { return '!bnD' }; return '!bn' }   # a fang
      if ($r -gt 3.6) { return ASide $s 'ir' }                                                                                # the seal's rim
      $a = ([Math]::Atan2($dy, $dx) - $f * [Math]::PI / 2 + 4 * [Math]::PI) % (2 * [Math]::PI)                              # the trail, turning
      if ($r -ge 2.1 -and $a -le 3.5) { if ($a -le 0.9) { return '!blH' }; return '!bl' }
      return '!cv' }
    switch ($f) { 0 { WP $g 7 14 '!bl' } 1 { WP $g 7 14 '!bl'; WP $g 7 15 '!bl' } 2 { WP $g 7 14 '!bl'; WP $g 7 16 '!bl' } 3 { WP $g 7 17 '!bl' } }
  } }

# BLOODLETTER BAND (Crimson Trail banked faster off every bleeding wound): a leather armband, buckled,
# with a fleam -- the barber's bloodletting blade -- standing off it; blood runs down the blade's
# edge and pools on the band.
$items += @{ n='BloodletterBand'; W=15; H=13; t=9; dark='160A06'; glow=@('bl', 'blH')
  pal=@{ lt='8A4428'; in='3A1A10'; bk='D8B058'; sv='D0D4DE'; bl='D82434'; blH='FF7A70' }
  d={ param($g, $f)
    # the fleam (the band covers its root)
    $blade = @(@(14), @(13, 14), @(12, 13), @(11, 12, 13), @(10, 11, 12))
    for ($y = 0; $y -lt $blade.Count; $y++) { $row = $blade[$y]; for ($i = 0; $i -lt $row.Count; $i++) {
      $k = $(if ($i -eq 0) { '!svL' } elseif ($i -eq $row.Count - 1) { '!svD' } else { '!sv' }); WP $g $row[$i] $y $k } }
    # the band seen from above and in front: its opening, then the leather wall, stitched, buckled
    for ($y = 3; $y -le 12; $y++) { for ($x = 0; $x -le 12; $x++) { $dx = ($x + 0.5 - 6.5) / 6.4
      if ([Math]::Abs($dx) -gt 1) { continue }; $top = 5.6 - 2.4 * [Math]::Sqrt(1 - $dx * $dx); $bot = 9.6 + 2.4 * [Math]::Sqrt(1 - $dx * $dx); $mid = 5.6 + 2.4 * [Math]::Sqrt(1 - $dx * $dx)
      if ($y + 0.5 -lt $top -or $y + 0.5 -gt $bot) { continue }
      if ($y + 0.5 -lt $mid) { $inner = [Math]::Abs($dx) -lt 0.78 -and ($y + 0.5) -gt $top + 1; WP $g $x $y $(if ($inner) { '!in' } elseif ($dx -lt 0) { '!ltL' } else { '!lt' }); continue }
      $k = $(if ($y + 0.5 -gt $bot - 1) { '!ltD' } elseif ([Math]::Abs($dx) -gt 0.85) { $(if ($dx -lt 0) { '!ltL' } else { '!ltD' }) } elseif (([Math]::Round($y + 0.5 - $mid) -eq 1) -and ($x % 2 -eq 0)) { '!ltL' } else { '!lt' })
      WP $g $x $y $k } }
    AStamp $g 5 9 @('###', '#.#', '###') @{ '#' = '!bk' }                    # the buckle
    switch ($f) { 0 { WP $g 14 0 '!blH' } 1 { WP $g 13 1 '!bl'; WP $g 14 0 '!bl' } 2 { WP $g 12 2 '!bl'; WP $g 11 3 '!blH' } 3 { WP $g 10 4 '!bl'; WP $g 9 5 '!bl'; WP $g 10 5 '!bl' } }
  } }

# CRIMSON CHALICE (Crimson Trail builds faster; crits drink it back as life): a gold goblet brimming
# with blood, a garnet on its bowl; a drop falls into it, splashes and rings out.
$items += @{ n='CrimsonChalice'; W=13; H=18; t=8; dark='160C04'; glow=@('bl', 'blH')
  pal=@{ gd='D0A040'; rb='B01830'; bl='C81A30'; blH='FF7A70' }
  d={ param($g, $f)
    $hw = @{ 4 = 5.6; 5 = 5.6; 6 = 5.3; 7 = 4.9; 8 = 4.3; 9 = 3.5; 10 = 2.4 }
    foreach ($y in 4..10) { for ($x = 0; $x -lt 13; $x++) { $dx = [Math]::Abs($x + 0.5 - 6.5); if ($dx -gt $hw[$y]) { continue }
      $edge = $dx -gt $hw[$y] - 1
      $k = $(if ($y -eq 4) { '!gdL' } elseif ($y -eq 5 -and -not $edge) { '!bl' } elseif ($edge -and $x -lt 6) { '!gdL' } elseif ($edge) { '!gdD' } elseif ($y -ge 9) { '!gdD' } else { '!gd' })
      WP $g $x $y $k } }
    WP $g 6 7 '!rb'; WP $g 6 6 '!rbL'                                        # the garnet
    WB $g 6 11 6 13 'gd'; WB $g 5 12 7 12 'gd'                              # the stem and its knop
    WB $g 4 14 8 14 'gd'; WB $g 2 15 10 16 'gd'                              # the foot
    switch ($f) {
      0 { WP $g 6 0 '!bl' }
      1 { WP $g 6 2 '!bl'; WP $g 6 1 '!bl' }
      2 { WP $g 5 3 '!blH'; WP $g 7 3 '!blH'; WP $g 6 5 '!blH' }
      3 { WP $g 3 5 '!blH'; WP $g 9 5 '!blH' } }
  } }

# CRIMSON RELIQUARY (the Sigil and the Chalice, forged into one): a monstrance -- the Chalice's gold
# stem and foot raising a sunburst, and behind its glass the Hemophage Sigil's maw, the trail
# turning in it.
$items += @{ n='CrimsonReliquary'; W=15; H=19; t=8; dark='160A04'; glow=@('bl', 'blH', 'gl', 'glL')
  pal=@{ gd='D8A848'; cv='2A0610'; bl='E02838'; blH='FF8A80'; gl='F0D8D8'; glL='FFFFFF' }
  d={ param($g, $f)
    AFill $g 0 0 15 14 { param($px, $py) $dx = $px - 7.5; $dy = $py - 6.5; $r = [Math]::Sqrt($dx * $dx + $dy * $dy); $t = [Math]::Atan2($dy, $dx)
      $k = [Math]::Round($t / ([Math]::PI / 4)); $off = [Math]::Abs($t - $k * [Math]::PI / 4) * $r
      ($r -le 5.4) -or ($r -le 7.3 -and $off -le 0.8 -and -not ($dy -gt 0 -and [Math]::Abs($dx) -lt 1.5)) } { param($x, $y, $d, $s)
      $dx = $x + 0.5 - 7.5; $dy = $y + 0.5 - 6.5; $r = [Math]::Sqrt($dx * $dx + $dy * $dy)
      if ($r -gt 4.2) { return ASide $s 'gd' }                                 # the sunburst and its ring
      if ($r -gt 3.3) { if ($dx + $dy -lt -2) { return '!glL' }; return '!gl' }   # the glass
      $a = ([Math]::Atan2($dy, $dx) - $f * [Math]::PI / 2 + 4 * [Math]::PI) % (2 * [Math]::PI)
      if ($r -ge 1.5 -and $a -le 3.5) { if ($a -le 0.9) { return '!blH' }; return '!bl' }
      return '!cv' }
    WB $g 7 12 7 14 'gd'; WB $g 6 13 8 13 'gd'                              # the stem and its knop
    WB $g 5 15 9 15 'gd'; WB $g 3 16 11 17 'gd'                             # the foot
    if ($f -eq 1) { WP $g 5 4 '!glL' }                                       # a glint crossing the glass
  } }

# SANGUINE COVENANT (the whole Crimson family and the Eternal Bulwark, "on one finger"): a gold
# signet ring, its ruby gripped by four fangs; the stone beats like a heart.
$items += @{ n='SanguineCovenant'; W=15; H=15; t=8; dark='160406'; glow=@('wh')
  pal=@{ gd='D8A848'; bn='E8DCC0'; rb='C01830'; wh='FFFFFF' }
  fr=@{ rb=@('B01428', 'E0283C', 'C01830', 'B01428') }
  d={ param($g, $f)
    AEllRing $g 7.5 10.5 6.6 3.8 4.9 2.2 { param($dx, $dy) if ($dy -lt -0.5) { '!gdD' } elseif ($dx -lt 0) { '!gdL' } else { '!gd' } }   # the band
    WC $g 7.5 5.0 3.4 4.6 { param($dx, $dy, $r) if ($dx + $dy -lt 0) { '!gdL' } else { '!gdD' } }                                       # the bezel
    WC $g 7.5 5.0 0 3.4 { param($dx, $dy, $r)                                                                                            # the ruby
      if ([Math]::Abs($dx) + [Math]::Abs($dy) -le 1.6) { return '!rbL' }; if ($dx + $dy -lt 0) { return '!rb' }; return '!rbD' }
    foreach ($a in 45, 135, 225, 315) { $r = [Math]::PI * $a / 180; WP $g ([Math]::Floor(7.5 + 4.6 * [Math]::Cos($r))) ([Math]::Floor(5.0 + 4.6 * [Math]::Sin($r))) '!bn' }   # the four fangs
    $gl = @(@(6, 3), @(6, 3), @(7, 4), @(5, 4))[$f]; WP $g $gl[0] $gl[1] '!wh'
  } }

# -------------------------------------------------------------------------------------------------
# The Combo line (the Fighter's Combo): cloth wraps, iron, and the orange of a hit.

# BRAWLER'S WRAPS (+3 max Combo and a longer window): a roll of hand-wrap, its loose end trailing
# and rippling as if just pulled.
$items += @{ n='BrawlersWraps'; W=16; H=14; t=7; dark='14100C'; glow=@()
  pal=@{ cl='ECE4D0'; cr='6A4A2A'; rd='C83A2A' }
  d={ param($g, $f)
    # the loose end: a flat strip, lit along its top, a red stripe down it, waving
    for ($x = 8; $x -le 15; $x++) { $y = 5 + [Math]::Round([Math]::Sin(($x - 8) * 0.9 - $f * [Math]::PI / 2) * 1.2 - ($x - 8) * 0.3)
      WP $g $x $y '!clL'; WP $g $x ($y + 1) '!rd'; WP $g $x ($y + 2) '!clD' }
    WC $g 5.0 8.5 0 4.8 { param($dx, $dy, $r)                                # the roll, round a cardboard core
      if ($r -lt 1.7) { if ($r -lt 0.9) { return '' }; return '!cr' }
      if ($r -gt 2.8 -and $r -lt 3.4) { return '!clD' }
      if ($r -gt 3.9) { if ($dx + $dy -lt 0) { return '!clL' }; return '!clD' }; return '!cl' }
  } }

# CHAIN BREAKER (+8 max Combo: "a bigger ceiling"): two links of a heavy chain, the second snapped
# open where the first tore through it; sparks fly off the break.
$items += @{ n='ChainBreaker'; W=16; H=14; t=6; dark='0C0A0A'; glow=@('sp', 'spH')
  pal=@{ ir='8A8894'; sp='FFA030'; spH='FFF4B0' }
  d={ param($g, $f)
    AEllRing $g 4.4 9.4 4.4 2.8 3.0 1.2 { param($dx, $dy) if ($dy -lt -0.6) { '!irL' } elseif ($dy -gt 0.6) { '!irD' } else { '!ir' } }
    AEllRing $g 11.6 4.4 4.4 2.8 3.0 1.2 { param($dx, $dy) $a = [Math]::Atan2($dy, $dx) * 180 / [Math]::PI
      if ($a -gt 100 -and $a -lt 200) { return '' }                            # the break
      if ($a -ge 200 -and $a -lt 222) { return '!irL' }                        # its torn ends, bright
      if ($dy -lt -0.6) { '!irL' } elseif ($dy -gt 0.6) { '!irD' } else { '!ir' } }
    $sp = @(@(@(8, 7, 'spH'), @(9, 6, 'sp'), @(7, 8, 'sp')), @(@(7, 6, 'sp'), @(10, 8, 'spH'), @(8, 4, 'sp'), @(9, 9, 'sp')), @(@(6, 5, 'sp'), @(11, 9, 'sp'), @(8, 3, 'spH'), @(10, 2, 'sp')), @(@(8, 7, 'sp'), @(12, 10, 'sp')))[$f]
    foreach ($q in $sp) { WP $g $q[0] $q[1] ('!' + $q[2]) }
  } }

# ENDLESS RHYTHM (the Combo window runs 3 seconds longer): a metronome of dark wood, its pendulum
# swinging -- the beat that does not drop.
$items += @{ n='EndlessRhythm'; W=13; H=16; t=8; dark='120A06'; glow=@()
  pal=@{ wd='8A5A34'; pn='E0D0A8'; ar='3A3844'; bk='F0C050' }
  d={ param($g, $f)
    AFill $g 0 1 13 15 { param($px, $py) [Math]::Abs($px - 6.5) -le 1.4 + ($py - 0.5) * 0.36 } { param($x, $y, $d, $s)
      $hw = 1.4 + $y * 0.36; if ($y -ge 12) { return ASide $s 'wd' }
      if ($d -eq 1) { return ASide $s 'wd' }
      if ([Math]::Abs($x + 0.5 - 6.5) -le $hw - 1.5 -and $y -ge 3) { if (($y % 2) -eq 0 -and [Math]::Abs($x + 0.5 - 6.5) -le 0.6) { return '!pnD' }; return '!pn' }   # the scale, marked
      return '!wd' }
    $deg = @(-24, 0, 24, 0)[$f]; $r = $deg * [Math]::PI / 180
    $px = 6.5; $py = 12.0; $tx = $px + 11 * [Math]::Sin($r); $ty = $py - 11 * [Math]::Cos($r)
    WLine $g ([Math]::Floor($px) + 1) ([Math]::Floor($py) + 1) ([Math]::Floor($tx) + 1) ([Math]::Floor($ty) + 1) '!ar'
    $wx = [Math]::Floor($px + 6.0 * [Math]::Sin($r)); $wy = [Math]::Floor($py - 6.0 * [Math]::Cos($r))
    AStamp $g ($wx - 1) $wy @('lmm', 'mmd') @{ 'l' = '!bkL'; 'm' = '!bk'; 'd' = '!bkD' }   # the weight
  } }

# UNBROKEN WRAPS (the Chain Breaker and the Endless Rhythm, forged into one): a fist bound in wraps,
# a broken chain wound round the wrist, and the knuckles glowing on the beat.
$items += @{ n='UnbrokenWraps'; W=13; H=15; t=8; dark='14100C'; glow=@('em', 'emH')
  pal=@{ wr='D8C8A4'; ir='8A8894'; em='FF8A30'; emH='FFE0A0' }
  d={ param($g, $f)
    $beat = ($f -eq 0 -or $f -eq 2)
    # the fist from the front: four wrapped fingers folded over, the thumb across them, the wrist
    $rows = @('.kk.kk.kk.kk.', 'lwwdwwdwwdwwd', 'lwwdwwdwwdwwd', 'lmmmmmmmmmmmd', 'lwwdwwdwwdwwd', 'lttttttwwwwwd', 'ldwwwwtttwwwd', '.dwwwwwwwwwd.', '..lwwwwwwwd..', '..lwmwmwmwd..')
    AStamp $g 0 0 $rows @{ 'k' = $(if ($beat) { '!em' } else { '!wrL' }); 'l' = '!wrL'; 'w' = '!wr'; 'd' = '!wrD'; 'm' = '!wrD'; 't' = '!wrL' }
    if ($beat) { WP $g 5 0 '!emH' }
    # the broken chain round the wrist, its end hanging
    AStamp $g 1 10 @('.##..##..##', '#..##..##..#', '.##..##..##') @{ '#' = '!ir' }
    AStamp $g 11 13 @('#.', '.#') @{ '#' = '!irD' }
  } }

# IRON COVENANT (the whole Combo family and the Eternal Bulwark, "on one hand"): an open hand of
# iron raised in the oath, the seal in its palm, a gold cuff at the wrist; the fingertips light one
# by one, counting the combo.
$items += @{ n='IronCovenant'; W=13; H=15; t=7; dark='0C0A0A'; glow=@('em')
  pal=@{ ir='8C8A98'; gd='D8A848'; em='FF9A40' }
  d={ param($g, $f)
    $rows = @('.....LD......', '...LDLDLD....', '...LDLDLDLD..', '...LDLDLDLD..', '...LDLDLDLD..', 'L..LDLDLDLD..', 'LL.LDLDLDLD..', '.LLMMMMMMMMD.', '..LMMMMMMMMD.', '..LMMGGGMMMD.', '..LMMGHGMMMD.', '..LMMGGGMMMD.', '...LMMMMMMD..', '....ccccc....', '....ccccc....')
    AStamp $g 0 0 $rows @{ 'L' = '!irL'; 'D' = '!irD'; 'M' = '!ir'; 'G' = '!gd'; 'H' = '!gdL'; 'c' = 'gd' }
    $tip = @(@(3, 1), @(5, 0), @(7, 1), @(9, 2))[$f]; WP $g $tip[0] $tip[1] '!em'; WP $g ($tip[0] + 1) $tip[1] '!em'
  } }

# -------------------------------------------------------------------------------------------------
# The aura line (the Guardian's aura): steel, gold, and the cyan of the aura.

# BULWARK CHARM (the aura projects 12% wider; +4 defense): a little stone tower on a silver bail,
# its gate dark -- and the aura breaking off its walls in rings.
$items += @{ n='BulwarkCharm'; W=15; H=17; t=8; dark='0E1018'; glow=@('au', 'auD')
  pal=@{ sv='C0CCE0'; st='9A9CAA'; dk='22202C'; au='70E0FF'; auD='3A90C0' }
  d={ param($g, $f)
    WC $g 7.5 1.6 0.9 1.9 { param($dx, $dy, $r) if ($dy -lt 0.6) { if ($dx -lt 0) { '!svL' } else { '!sv' } } }   # the bail
    foreach ($m in @(@(3, 4), @(6, 8), @(10, 11))) { WB $g $m[0] 3 $m[1] 4 'st' }                                  # the merlons
    AFill $g 3 5 9 11 { param($px, $py) $true } { param($x, $y, $d, $s)
      if ($d -eq 1) { return ASide $s 'st' }; if (($y -eq 3 -or $y -eq 7) -or ((($x + [Math]::Floor($y / 4)) % 3) -eq 0 -and ($y % 4) -ne 3)) { return '!stD' }; return '!st' }
    AStamp $g 6 11 @('.#.', '###', '###', '###', '###') @{ '#' = '!dk' }                                          # the gate
    switch ($f) { 0 { foreach ($y in 8..11) { WP $g 1 $y '!au'; WP $g 13 $y '!au' } }
                  1 { foreach ($y in 7..12) { WP $g 0 $y '!auD'; WP $g 14 $y '!auD' } }
                  3 { foreach ($y in 9..10) { WP $g 1 $y '!auD'; WP $g 13 $y '!auD' } } }
  } }

# AEGIS CORE (+30% aura damage, and the aura scales with Defense): a core of light held in a steel
# armillary, one band turning round it, the light swelling as it turns.
$items += @{ n='AegisCore'; W=14; H=14; t=7; dark='0E1018'; glow=@('co', 'coH')
  pal=@{ sv='B8C2D4'; gd='D8A848'; co='FFD860'; coH='FFFFFF' }
  fr=@{ co=@('F0C040', 'FFD860', 'FFE890', 'FFD860') }
  d={ param($g, $f)
    AEllRing $g 7 7 5.8 1.8 4.6 0.7 { param($dx, $dy) if ($dy -lt 0) { '!svD' } }               # the fixed band, behind
    WC $g 7 7 0 2.7 { param($dx, $dy, $r) if ($r -lt 1.2) { '!coH' } else { '!co' } }           # the core
    AEllRing $g 7 7 5.8 1.8 4.6 0.7 { param($dx, $dy) if ($dy -ge 0) { if ($dx -lt 0) { '!svL' } else { '!sv' } } }   # and in front
    $rx = @(5.2, 3.0, 1.0, 3.0)[$f]
    AEllRing $g 7 7 $rx 6.0 ([Math]::Max(0.0, $rx - 1.3)) 4.8 { param($dx, $dy) if ($dx -lt 0) { '!svL' } else { '!svD' } }   # the turning band
    WP $g 6 0 '!gdL'; WP $g 7 0 '!gd'; WP $g 6 13 '!gd'; WP $g 7 13 '!gdD'                        # its pins
  } }

# RESONATING WARD (the aura pulses faster and reaches wider: "the crowd-control build"): a steel
# tuning fork, its prongs ringing and the note going out in rings of aura.
$items += @{ n='ResonatingWard'; W=15; H=17; t=5; dark='0E1018'; glow=@('rs', 'rsD')
  pal=@{ sv='C8D0E0'; gd='D8A848'; rs='80E8FF'; rsD='3A90C0' }
  d={ param($g, $f)
    $bend = @(0, 1, 0, -1)[$f]
    for ($y = 1; $y -le 9; $y++) { $o = $(if ($y -le 4) { $bend } else { 0 })
      WP $g (4 - $o) $y '!svL'; WP $g (5 - $o) $y '!sv'; WP $g (9 + $o) $y '!sv'; WP $g (10 + $o) $y '!svD' }
    WB $g 4 10 10 10 'sv'; WB $g 5 11 9 11 'sv'                              # the U
    WB $g 7 12 7 16 'sv'; WP $g 7 12 '!gdL'; WP $g 7 16 '!gdD'                 # the stem, its ferrule and foot
    switch ($f) { 1 { foreach ($y in 2..5) { WP $g 2 $y '!rs'; WP $g 12 $y '!rs' } }
                  2 { foreach ($y in 1..6) { WP $g 1 $y '!rsD'; WP $g 13 $y '!rsD' } }
                  3 { foreach ($y in 2..5) { WP $g 0 $y '!rsD'; WP $g 14 $y '!rsD' } } }
  } }

# WARDSTONE (the Aegis Core and the Resonating Ward, set into one stone): a standing stone with the
# core's light set in its face and the fork's rings carved round it; the light runs out ring by ring.
$items += @{ n='Wardstone'; W=13; H=17; t=8; dark='0C0E14'; glow=@('co', 'coH', 'rg')
  pal=@{ gs='8A90A4'; co='FFD860'; coH='FFFFFF'; rg='80E8FF' }
  d={ param($g, $f)
    # a standing stone, its top worked to a point and leaning a little
    AFill $g 0 0 13 17 { param($px, $py) $hw = [Math]::Min(5.2 + $py * 0.08, 0.8 + $py * 1.3); [Math]::Abs($px - 6.5 - (4 - [Math]::Min($py, 4)) * 0.25) -le $hw } { param($x, $y, $d, $s)
      $dx = $x + 0.5 - 6.5; $dy = $y + 0.5 - 8.5; $r = [Math]::Sqrt($dx * $dx + $dy * $dy)
      if ($r -lt 1.9) { if ($r -lt 0.8) { return '!coH' }; return '!co' }
      if ([Math]::Abs($r - 3.3) -lt 0.5 -and $d -gt 1) { if ($f -eq 1) { return '!rg' }; return '!gsD' }
      if ([Math]::Abs($r - 5.0) -lt 0.5 -and $d -gt 1 -and $y -gt 4) { if ($f -eq 2) { return '!rg' }; return '!gsD' }
      if ($d -eq 1) { return ASide $s 'gs' }; return '!gs' }
    WP $g 3 15 '!gsD'; WP $g 9 3 '!gsL'                                         # weathering
  } }

# ADAMANT COVENANT (the whole shield family and the Eternal Bulwark, "on one seal"): a seal stamp --
# a gold knob and neck, an adamant block -- and the aura spreading out from under it as it presses.
$items += @{ n='AdamantCovenant'; W=13; H=17; t=8; dark='0C1014'; glow=@('au', 'auD', 'sf')
  pal=@{ gd='D8A848'; ad='A0E0D8'; sf='C0FFF8'; au='70E0FF'; auD='3A90C0' }
  d={ param($g, $f)
    WC $g 6.5 2.5 0 2.5 { param($dx, $dy, $r) if ($dx + $dy -lt -0.5) { '!gdL' } elseif ($dx + $dy -gt 0.5) { '!gdD' } else { '!gd' } }   # the knob
    WB $g 5 4 7 8 'gd'; WB $g 4 5 8 5 'gd'; WB $g 4 8 8 8 'gd'                # the neck and its collars
    AFill $g 1 9 11 5 { param($px, $py) $true } { param($x, $y, $d, $s) if ($y -eq 0) { return '!gd' }; if ($x -eq $y + 2) { return '!adL' }; ASide $s 'ad' }   # the adamant block
    WB $g 2 14 10 14 '!sf'                                                     # its face
    $w = @(2, 4, 6, 0)[$f]; if ($w -gt 0) { for ($x = 6 - $w; $x -le 6 + $w; $x++) { WP $g $x 15 $(if ([Math]::Abs($x - 6) -ge $w - 1) { '!auD' } else { '!au' }) } }
  } }

# -------------------------------------------------------------------------------------------------
# The capstone and the soul.

# ETERNAL BULWARK (the Warrior's capstone: Combo, Crimson Trail and the aura at once): a gold-rimmed
# shield of night, three stones set in it -- the Crimson red, the Combo orange, the aura blue -- lit
# in turn, then all three.
$items += @{ n='EternalBulwark'; W=14; H=17; t=9; dark='0C0A14'; glow=@('r1', 'r2', 'o1', 'o2', 'b1', 'b2')
  pal=@{ gd='D8B050'; nf='242044'; r1='FF6070'; r2='901828'; o1='FFB060'; o2='A05010'; b1='90C8FF'; b2='2A4898' }
  d={ param($g, $f)
    AFill $g 0 0 14 17 { param($px, $py) $dx = [Math]::Abs($px - 7); if ($py -lt 9) { return $dx -le 6.6 }; $t = ($py - 9) / 8.2; $dx -le 6.6 * [Math]::Sqrt([Math]::Max(0.0, 1 - $t * $t)) } { param($x, $y, $d, $s)
      if ($d -le 2) { return ASide $s 'gd' }; if ($d -eq 3 -and $s -lt 0) { return '!nfD' }; if ($d -eq 3 -and $s -gt 0) { return '!nfL' }; return '!nf' }
    $on = @(@(1, 0, 0), @(0, 1, 0), @(0, 0, 1), @(1, 1, 1))[$f]
    $gems = @(@(4, 5, 'r'), @(8, 5, 'o'), @(6, 10, 'b'))
    for ($i = 0; $i -lt 3; $i++) { $q = $gems[$i]; $k = $(if ($on[$i]) { '!' + $q[2] + '1' } else { '!' + $q[2] + '2' })
      WB $g $q[0] $q[1] ($q[0] + 1) ($q[1] + 1) $k }
  } }

# SOUL OF STEEL (+melee damage, crit and defense, for any Warrior): a heart of steel cracked down the
# middle, the Warrior's soul burning through the crack and flickering out of its top.
$items += @{ n='SoulOfSteel'; W=13; H=17; t=7; dark='0C0A10'; glow=@('sl', 'slH')
  pal=@{ sv='B0B8C8'; sl='FF6A72'; slH='FFFFFF' }
  fr=@{ sl=@('FF6A72', 'FF8A90', 'E05058', 'FF7A80') }
  d={ param($g, $f)
    AFill $g 0 3 13 14 { param($px, $py) $l = ($px - 3.3) * ($px - 3.3) + ($py - 3.4) * ($py - 3.4) -le 10.9; $r = ($px - 9.7) * ($px - 9.7) + ($py - 3.4) * ($py - 3.4) -le 10.9
      $tri = $py -ge 3.4 -and [Math]::Abs($px - 6.5) -le 6.5 * (1 - ($py - 3.4) / 10.4); $l -or $r -or $tri } { param($x, $y, $d, $s) ASide $s 'sv' }
    foreach ($q in @(@(6, 5), @(7, 6), @(7, 7), @(6, 8), @(6, 9), @(7, 10), @(7, 11), @(6, 12))) { WP $g $q[0] $q[1] '!sl' }   # the crack
    WP $g 7 7 '!slH'
    $fl = @(@(@(6, 4), @(6, 3), @(7, 2)), @(@(6, 4), @(7, 3), @(6, 2), @(6, 1)), @(@(6, 4), @(6, 3), @(5, 2)), @(@(6, 4), @(7, 3), @(7, 2)))[$f]
    foreach ($q in $fl) { WP $g $q[0] $q[1] '!sl' }; WP $g 6 4 '!slH'
  } }

# =================================================================================================
$Only = $env:ETERNIA_ONLY
$lightK = 0.62; $rimK = @(0.76, 0.76); $mergeT = 10   # stronger than the weapons' 0.50: vanilla's accessories are small and bright (Shark Tooth Necklace contrast 0.89)
$made = @()
foreach ($s in $items) {
  if ($Only -and -not (($Only -split ',') -contains $s.n)) { continue }
  $target = @(Get-ChildItem $accDir -Recurse -Filter ($s.n + '.png'))
  if ($target.Count -ne 1) { throw "$($s.n): expected one PNG under Content\Items\Accessories, found $($target.Count)." }
  $tones = WTones $s.pal $lightK
  $frames = @()
  for ($f = 0; $f -lt 4; $f++) {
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
  $sheet.Save($target[0].FullName, [System.Drawing.Imaging.ImageFormat]::Png)
  $made += @{ N=$s.n; B=$sheet; F=4; FH=[int]($sheet.Height / 4) }
  Write-Host ("  {0,-20} {1}x{2} a frame   (`"{0}`", 4, {3})," -f $s.n, $sheet.Width, ($sheet.Height / 4), $s.t)
}
$prev = Join-Path $env:TEMP "eternia_accessories_preview.png"
WPreview $made $prev 3
foreach ($m in $made) { $m.B.Dispose() }
Write-Host ("{0} accessories (preview: {1})" -f $made.Count, $prev)
