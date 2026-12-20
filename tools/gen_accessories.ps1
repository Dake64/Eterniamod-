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
# Covenant shows the family and its class's Eternal piece. All four classes are here (70 pieces: the
# Warrior 2026-12-13, the Ranger, the Mage and the Summoner 2026-12-16). The closed subclasses'
# pieces (D-061: today the Necromancer's Bone Phylactery, Lich's Sigil and Soul Conduit) are left
# to gen_items.ps1 until those subclasses open.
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

# CHAINBOUND PAULDRON (Prototype-01's Warrior form drops it, D-070; for any Warrior: when you are hit,
# your next strike hits harder): the pauldron of the Vessel of the Blade, in the boss's own bone and
# chain -- the very pauldron gen_bosses.ps1 draws on the Warrior form's off shoulder (its polygons,
# turned 25 degrees and scaled to 0.44): three plates of bone layered down the arm under a horn,
# etched, the phase-3 crack of violet light pulsing down the top plate, a dark chain bound across it
# and its loose end swinging off the left.
$items += @{ n='ChainboundPauldron'; W=16; H=16; t=8; dark='0C0814'; glow=@('gl', 'glH')
  pal=@{ bn='B0A2C0'; hn='D4C8E0'; ch='554870'; gl='9B43EF'; glH='F0D8FF' }
  fr=@{ gl=@('9B43EF', 'B866FF', '8236D0', 'C27AFF') }
  d={ param($g, $f)
    # the boss's layout (x, y) -> the icon's art pixels (the horn's base is widened: at this size
    # the boss's own reads as a stick)
    function PdAt($lx, $ly) { $r = 25 * [Math]::PI / 180; $dx = $lx - 21; $dy = $ly + 3
      @((($dx * [Math]::Cos($r) + $dy * [Math]::Sin($r)) * 0.44 + 6.4), ((-$dx * [Math]::Sin($r) + $dy * [Math]::Cos($r)) * 0.44 + 8.8)) }
    function PdPoly($lp) { $o = @(); for ($i = 0; $i -lt $lp.Count; $i += 2) { $q = PdAt $lp[$i] $lp[$i + 1]; $o += $q[0]; $o += $q[1] }; ,$o }
    function PdIn($pts, $px, $py) { $in = $false; $n = $pts.Count / 2; $j = $n - 1
      for ($i = 0; $i -lt $n; $i++) { $xi = $pts[2 * $i]; $yi = $pts[2 * $i + 1]; $xj = $pts[2 * $j]; $yj = $pts[2 * $j + 1]
        if ((($yi -gt $py) -ne ($yj -gt $py)) -and ($px -lt ($xj - $xi) * ($py - $yi) / ($yj - $yi) + $xi)) { $in = -not $in }; $j = $i }
      $in }
    function PdLine($lx0, $ly0, $lx1, $ly1, $k) { $a = PdAt $lx0 $ly0; $b = PdAt $lx1 $ly1
      WL $g ([int][Math]::Floor($a[0])) ([int][Math]::Floor($a[1])) ([int][Math]::Floor($b[0])) ([int][Math]::Floor($b[1])) $k }
    # the plates, the lowest first so each one above laps over it; the horn last
    foreach ($pl in @(@('bn', @(19,6, 27,9, 33,13, 31,18, 24,15)), @('bn', @(17,-1, 25,1, 32,5, 33,11, 26,10, 19,5)), @('bn', @(9,-9, 18,-14, 27,-12, 33,-4, 31,4, 24,2, 16,-2)), @('hn', @(18,-12, 22.5,-24, 27,-13)))) {
      $key = $pl[0]; $pts = PdPoly $pl[1]
      AFill $g 0 0 16 16 { param($px, $py) PdIn $pts $px $py } { param($x, $y, $d, $s)
        if ($d -eq 1) { return ASide $s $key }; if ($d -eq 2 -and $s -lt 0) { return '!' + $key + 'L' }; return '!' + $key }
    }
    # the middle plate's etched line; the crack of light down the top plate's right half (the boss's
    # phase-3 crack), its spark flaring
    PdLine 21 3 30 7 '!bnD'
    WL $g 6 5 9 7 '!gl'
    if ($f -eq 1 -or $f -eq 3) { WP $g 7 6 '!glH' }
    # the chain bound along the top plate's lower edge: ring, bar, ring (a ring an oval 4 wide, the
    # bone showing through it), its far end tucked under the plate
    AStamp $g 2 8 @('.KK.', 'K..N', '.NN.') @{ K='!chL'; N='!chD' }
    WP $g 6 9 '!ch'; WP $g 7 9 '!ch'
    AStamp $g 8 8 @('.KK.', 'K..N', '.NN.') @{ K='!chL'; N='!chD' }
    WP $g 12 9 '!chD'
    # its loose end, hanging free off the left and swinging
    $sw = @(0, -1, 0, 1)[$f]
    WP $g 2 11 '!ch'; WP $g 2 12 '!chL'; WP $g (2 + [Math]::Max(0, $sw)) 13 '!chD'; WP $g (2 + $sw) 14 '!chL'; WP $g (2 + $sw) 15 '!chD'
  } }

# =================================================================================================
# THE RANGER
# -------------------------------------------------------------------------------------------------
# The hunt (the Archer's Concentration and Hawk's Eye): leather, brass, glass and the eye's gold.

# HUNTER'S LENS (Concentration fills faster; ranged crit): a brass monocle hung on a cord, a reticle
# in the glass with its red mark at the heart; a glint sweeps across it.
$items += @{ n='HuntersLens'; W=13; H=17; t=8; dark='100C08'; glow=@('wh')
  pal=@{ br='C89A48'; cd='5A3A22'; gl='A8D8C8'; rt='4E8A74'; rd='E83A3A'; wh='FFFFFF' }
  d={ param($g, $f)
    WP $g 3 0 '!cd'; WP $g 4 1 '!cd'; WP $g 5 2 '!cd'; WP $g 9 0 '!cdD'; WP $g 8 1 '!cdD'; WP $g 7 2 '!cdD'   # the cord
    WP $g 6 3 '!brL'                                                          # the bail
    $sw = @(-4, -2, 0, 99)[$f]
    WC $g 6.5 10.5 0 6.6 { param($dx, $dy, $r)
      if ($r -gt 4.7) { $t = $dx + $dy; if ($t -lt -2) { return '!brL' }; if ($t -gt 2) { return '!brD' }; return '!br' }
      if ([Math]::Abs($dx + $dy - $sw) -lt 0.8 -and [Math]::Abs($dx - $dy) -lt 2.8) { return '!wh' }   # the glint
      if ($r -gt 3.9 -and $dx + $dy -gt 1) { return '!glD' }
      if ([Math]::Abs($dx) -lt 0.5 -and [Math]::Abs($dy) -lt 0.5) { return '!rd' }
      if (([Math]::Abs($dx) -lt 0.5 -or [Math]::Abs($dy) -lt 0.5) -and $r -lt 3.4) { return '!rt' }   # the reticle
      return '!gl' }
  } }

# FALCON EYE (the Lens set in a falcon's eye; the Hawk's Eye lasts longer, its Perfect Shots hit
# harder): a peregrine's head, slate hood and black moustache, its eye the Lens in a gold ring; the
# eye narrows and burns gold.
$items += @{ n='FalconEye'; W=15; H=15; t=8; dark='0E0C12'; glow=@()
  pal=@{ sl='5A6478'; cr='E8DCC0'; mk='1E1A24'; yw='E8B830'; hn='3A4050'; gd='D8A848'; pp='140C08'; wh='FFFFFF'; ir='C88A20' }
  fr=@{ ir=@('B87818', 'D89A28', 'FFD050', 'D89A28') }
  d={ param($g, $f)
    AFill $g 0 0 15 15 { param($px, $py) $ex = ($px - 8.4) / 6.0; $ey = ($py - 6.6) / 6.0; ($ex * $ex + $ey * $ey -le 1) -or ($py -ge 8 -and $px -ge 5 + ($py - 8) * 0.4) } { param($x, $y, $d, $s)
      if ($x -ge 4 -and $x -le 5 -and $y -ge 8 -and $y -le 11) { return '!mk' }                                   # the moustache
      if (($y -ge 9 -and $x -le 10) -or $y -ge 12) { if ($d -eq 1) { return ASide $s 'cr' }; return '!cr' }     # cheek and throat
      if ($d -eq 1) { return ASide $s 'sl' }; if ($y -le 2) { return '!slL' }; return '!sl' }                    # the hood
    foreach ($q in @(@(4, 3), @(5, 3), @(6, 3), @(7, 3))) { WP $g $q[0] $q[1] '!slD' }                            # the brow
    $pr = @(1.0, 0.8, 0.5, 0.8)[$f]
    WC $g 6.0 6.0 0 2.6 { param($dx, $dy, $r) if ($r -gt 1.7) { if ($dx + $dy -lt 0) { return '!gdL' }; return '!gd' }; if ($r -lt $pr) { return '!pp' }; return '!ir' }
    WP $g 5 5 '!wh'
    WP $g 2 5 '!yw'; WP $g 3 5 '!yw'; WP $g 1 6 '!hnL'; WP $g 2 6 '!hn'; WP $g 3 6 '!yw'                          # the beak, hooked
    WP $g 0 7 '!hnL'; WP $g 1 7 '!hn'; WP $g 2 7 '!hnD'; WP $g 0 8 '!hn'; WP $g 1 8 '!hnD'; WP $g 1 9 '!hnD'
  } }

# STEADY NERVE (the Lens strapped to an archer's bracer; a blow rattles Concentration less, +5
# defense): a leather arm guard standing up, bowed to the arm and narrowing to the wrist, stitched
# down its sides, two straps wrapped round it, the Lens set in its boss; it glints, the strap's
# end swings.
$items += @{ n='SteadyNerve'; W=13; H=17; t=9; dark='120A06'; glow=@('wh')
  pal=@{ lt='9A6234'; st='4E3020'; th='E8D0A0'; br='D0A048'; gl='A8D8C8'; wh='FFFFFF' }
  d={ param($g, $f)
    AFill $g 1 0 11 17 { param($px, $py) $cx = 5.5 + 0.7 * [Math]::Sin($py / 17 * [Math]::PI); $hw = 5.0 - $py * 0.12 - $(if ($py -lt 1 -or $py -gt 16) { 1.2 } else { 0 }); [Math]::Abs($px - $cx) -le $hw } { param($x, $y, $d, $s)
      if ($d -eq 1) { return ASide $s 'lt' }; if ($d -eq 2 -and ($y % 2 -eq 0)) { return '!th' }                    # the stitching
      if ($x -le 3) { return '!ltL' }; if ($x -ge 8) { return '!ltD' }; return '!lt' }
    foreach ($sy in 3, 12) { $hw = 5.0 - $sy * 0.12; $cx = 6.5 + 0.7 * [Math]::Sin($sy / 17 * [Math]::PI); $x0 = [int][Math]::Floor($cx - $hw - 0.5); $x1 = [int][Math]::Ceiling($cx + $hw - 0.5)
      for ($x = $x0; $x -le $x1; $x++) { WP $g $x $sy '!stL'; WP $g $x ($sy + 1) '!st' }                               # the straps, wrapped round
      WP $g ($x1 - 1) $sy '!brL'; WP $g ($x1 - 1) ($sy + 1) '!br'; WP $g $x1 $sy '!brD'; WP $g $x1 ($sy + 1) '!brD' }   # their buckles
    $sw = @(-3, -1, 1, 99)[$f]
    WC $g 6.5 8.5 0 2.9 { param($dx, $dy, $r) if ($r -gt 1.9) { if ($dx + $dy -lt 0) { return '!brL' }; return '!brD' }
      if ([Math]::Abs($dx + $dy - $sw) -lt 0.6) { return '!wh' }; if ($dx + $dy -gt 0.5) { return '!glD' }; return '!gl' }
    $sx = @(0, 1, 0, 0)[$f]; WP $g (12 - $sx) 14 '!st'; WP $g (12 - $sx) 15 '!stD'                                     # the strap's end
  } }
# HUNTMASTER'S SCOPE (the Falcon Eye and the Steady Nerve in one scope): a brass spyglass, its grip
# bound in the bracer's leather and a hawk feather hanging off it; light runs up the brass and the
# lens flares.
$items += @{ n='HuntmastersScope'; W=17; H=17; t=8; dark='100A06'; glow=@('ln', 'wh')
  pal=@{ br='C89A48'; gd='E8C060'; lt='8A5A30'; ln='A8E0D0'; wh='FFFFFF'; cd='4A2E1A'; fe='8A6A48'; ft='E8E0D0' }
  d={ param($g, $f)
    $run = 17 + 2 * $f
    for ($y = 0; $y -lt 17; $y++) { for ($x = 0; $x -lt 17; $x++) { $al = $x + 16 - $y; $ac = $x + $y - 16; $aa = [Math]::Abs($ac); $k = ''
      if ($al -ge 2 -and $al -le 6 -and $aa -le 1) { $k = $(if ($al -le 3) { '!brD' } elseif ($ac -lt 0) { '!brL' } else { '!br' }) }                       # the eyepiece
      elseif ($al -ge 7 -and $al -le 14 -and $aa -le 2) { $k = $(if ($al % 3 -eq 0) { '!ltD' } elseif ($ac -le -2) { '!ltL' } elseif ($ac -ge 2) { '!ltD' } else { '!lt' }) }   # the grip
      elseif ($al -ge 15 -and $al -le 16 -and $aa -le 3) { $k = $(if ($ac -lt 0) { '!gdL' } else { '!gd' }) }                                               # the collar
      elseif ($al -ge 17 -and $al -le 25 -and $aa -le 2) { $k = $(if ($al -eq $run -or $al -eq $run + 1) { '!gdL' } elseif ($ac -le -2) { '!brL' } elseif ($ac -ge 2) { '!brD' } else { '!br' }) }   # the tube
      elseif ($al -ge 26 -and $al -le 29 -and $aa -le 3) { $k = $(if ($ac -lt 0) { '!brL' } elseif ($ac -ge 3) { '!brD' } else { '!br' }) }                 # the hood
      elseif ($al -eq 30 -and $aa -le 2) { $k = $(if ($f -eq 2 -or ($f -eq 1 -and $ac -eq 0)) { '!wh' } else { '!ln' }) }                                 # the lens
      if ($k) { WP $g $x $y $k } } }
    WP $g 7 13 '!cd'                                                                                                 # the feather's cord
    $o = @(0, 1, 0, -1)[$f]
    WP $g (6 + $o) 14 '!fe'; WP $g (7 + $o) 14 '!ft'; WP $g (6 + $o) 15 '!feD'; WP $g (7 + $o) 15 '!fe'; WP $g (6 + $o) 16 '!feD'
  } }

# COVENANT OF THE HUNT (the whole hunt and the Eternal Sight): a gold hawk displayed, an arrow in its
# talons and the Ranger's green stone on its breast; the wings beat and the stone burns.
$items += @{ n='HuntCovenant'; W=17; H=15; t=8; dark='140E04'; glow=@('em', 'emL')
  pal=@{ gd='D8A848'; hn='5A4A3A'; mk='1A1208'; em='3AA048'; wd='9A6A3A'; fl='C8343A'; sv='C8CCD8' }
  fr=@{ em=@('3AA048', '5AC064', '8AF094', '5AC064') }
  d={ param($g, $f)
    $lift = @(0, -1, 0, 1)[$f]
    AFill $g 0 0 17 15 { param($px, $py) $ax = [Math]::Abs($px - 8.5)
      $wy = $py - $(if ($ax -ge 4) { $lift } else { 0 }); $top = 6 - ($ax - 2) * 0.85; $th = 2.2 + ($ax - 2) * 0.35 + ([Math]::Floor($ax) % 2)
      $wing = ($ax -ge 1.5 -and $ax -le 8.4 -and $wy -ge $top -and $wy -le $top + $th)
      $body = ((($px - 8.5) / 2.6) * (($px - 8.5) / 2.6) + (($py - 8) / 3.6) * (($py - 8) / 3.6)) -le 1
      $head = (($px - 8.2) * ($px - 8.2) + ($py - 2.6) * ($py - 2.6)) -le 3.3
      $tail = ($py -ge 11 -and $py -le 14.5 -and [Math]::Abs($px - 8.5) -le 0.8 + ($py - 11) * 0.7)
      $wing -or $body -or $head -or $tail } { param($x, $y, $d, $s)
      if ($d -eq 1) { return ASide $s 'gd' }; if ($y -ge 12 -and ($x % 2 -eq 0)) { return '!gdD' }; return '!gd' }
    WP $g 7 2 '!mk'; WP $g 6 2 '!hnL'; WP $g 6 3 '!hnD'                                                          # the eye and the beak
    WC $g 8.5 7.5 0 2.3 { param($dx, $dy, $r) if ($r -gt 1.6) { if ($dx + $dy -lt 0) { return '!gdL' }; return '!gdD' }; if ($r -lt 0.8) { return '!emL' }; return '!em' }
    WB $g 1 11 13 11 '!wd'                                                                                           # the arrow
    WP $g 0 10 '!fl'; WP $g 1 10 '!flL'; WP $g 0 12 '!flD'; WP $g 1 12 '!fl'; WP $g 2 10 '!fl'; WP $g 2 12 '!flD'
    WP $g 14 10 '!svL'; WP $g 14 11 '!sv'; WP $g 14 12 '!svD'; WP $g 15 11 '!sv'; WP $g 16 11 '!svL'
    WP $g 7 11 '!gdD'; WP $g 9 11 '!gdD'                                                                             # the talons
  } }

# -------------------------------------------------------------------------------------------------
# The duel (the Gunslinger's weak points and Dead Eye): steel, brass, leather and the gun's heat.

# RECOIL DAMPER (+ranged attack speed; weak points look bigger): the spring damper off a gun's stock,
# a red rubber pad on a coiled spring over a brass foot; it takes the kick and springs back.
$items += @{ n='RecoilDamper'; W=12; H=16; t=6; dark='100A0A'; glow=@()
  pal=@{ rb='A83A34'; sv='B8C0CC'; br='C89A48'; rd='5A6070' }
  d={ param($g, $f)
    $top = @(1, 3, 4, 2)[$f]
    WB $g 5 ($top + 1) 6 13 'rd'                                                                                     # the rod
    $span = (13 - ($top + 3)) / 3.5
    for ($i = 0; $i -lt 4; $i++) { $yc = $top + 3.5 + $i * $span
      AEllRing $g 6.0 $yc 4.9 1.5 3.5 0.5 { param($dx, $dy) if ($dy -lt 0) { '!svD' } elseif ($dx -lt -1.5) { '!svL' } else { '!sv' } } }   # the spring
    WB $g 1 $top 10 ($top + 1) 'rb'                                                                                  # the pad
    WB $g 2 ($top + 2) 9 ($top + 2) 'br'                                                                             # its plate
    WB $g 2 14 9 14 'br'; WB $g 1 15 10 15 '!brD'                                                                    # the foot
  } }

# HOT STREAK RIG (the Damper heated into a gun-hot rig; +ranged damage, a hit point scars shorter): a
# leather bandolier with a brass buckle, four rounds standing in its loops; they heat one by one --
# the streak -- and at the end all four burn.
$items += @{ n='HotStreakRig'; W=16; H=13; t=8; dark='140A06'; glow=@('ht', 'htH', 'hz')
  pal=@{ lt='8A4E2A'; br='D8A848'; cu='B86A3A'; ht='FF8A30'; htH='FFE070'; hz='FFC080' }
  d={ param($g, $f)
    $yc = @(); for ($x = 0; $x -lt 16; $x++) { $u = ($x + 0.5 - 8) / 8; $yc += [int][Math]::Round(10 - 1.6 * $u * $u) }
    for ($x = 0; $x -lt 16; $x++) { WP $g $x ($yc[$x] - 1) '!ltL'; WP $g $x $yc[$x] '!lt'; WP $g $x ($yc[$x] + 1) '!ltD' }   # the belt
    WP $g 14 ($yc[14] - 1) '!brL'; WP $g 14 ($yc[14] + 1) '!brD'; WP $g 15 ($yc[15] - 1) '!br'; WP $g 15 ($yc[15] + 1) '!brD'   # its buckle
    $rounds = @(1, 5, 8, 11)
    for ($i = 0; $i -lt 4; $i++) { $x = $rounds[$i]; $b = [Math]::Min($yc[$x], $yc[$x + 1]) - 1
      WP $g $x $b '!ltD'; WP $g ($x + 1) $b '!ltD'                                                                   # the loop
      for ($y = $b - 3; $y -le $b - 1; $y++) { WP $g $x $y '!brL'; WP $g ($x + 1) $y '!brD' }                       # the casing
      $tip = $(if ($f -eq 3) { '!htH' } elseif ($i -eq $f) { '!htH' } elseif ($i -lt $f) { '!ht' } else { '!cu' })
      WP $g $x ($b - 4) $tip; WP $g ($x + 1) ($b - 4) $tip; WP $g $x ($b - 5) $tip }                               # the bullet
    if ($f -ge 1) { WP $g ($rounds[$f - 1]) ($yc[$rounds[$f - 1]] - 8) '!hz' }; if ($f -eq 3) { WP $g 9 ($yc[8] - 8) '!hz'; WP $g 12 ($yc[11] - 9) '!hz' }   # heat off the hot ones
  } }

# DEAD EYE REGULATOR (the Damper tuned into a regulator for the key; Dead Eye rests less): a gold
# pocket watch, a red mark at noon; its hand sweeps round and strikes the mark -- the called shot.
$items += @{ n='DeadEyeRegulator'; W=13; H=17; t=7; dark='140C04'; glow=@('rdH')
  pal=@{ gd='D8A848'; fc='EEE4CC'; tk='5A4A3A'; hd='2A2A34'; rd='C02A2A'; rdH='FF5A4A' }
  d={ param($g, $f)
    AEllRing $g 6.5 1.8 2.2 1.7 1.0 0.6 { param($dx, $dy) if ($dx + $dy -lt 0) { '!gdL' } else { '!gd' } }      # the bow
    WP $g 6 3 '!gd'                                                                                                  # the crown
    WC $g 6.5 10.5 0 6.4 { param($dx, $dy, $r)
      if ($r -gt 5.0) { if ($dx + $dy -lt -1.5) { return '!gdL' }; if ($dx + $dy -gt 1.5) { return '!gdD' }; return '!gd' }
      if ($r -gt 4.1 -and $dx + $dy -gt 0) { return '!fcD' }; return '!fc' }
    $mk = $(if ($f -eq 0) { '!rdH' } else { '!rd' }); WP $g 6 5 $mk; WP $g 6 6 $mk                                  # the mark at noon
    WP $g 10 10 '!tk'; WP $g 6 15 '!tk'; WP $g 2 10 '!tk'                                                            # the hours
    $hand = @(@(@(6, 9), @(6, 8), @(6, 7)), @(@(7, 10), @(8, 10), @(9, 10)), @(@(6, 11), @(6, 12), @(6, 13)), @(@(5, 10), @(4, 10), @(3, 10)))[$f]
    foreach ($q in $hand) { WP $g $q[0] $q[1] '!hd' }; WP $g 6 10 '!gdL'
  } }

# QUICKDRAW HOLSTER (the Hot Streak Rig and the Dead Eye Regulator in one holster): a stitched leather
# holster, a revolver's grip and hammer standing out of it, the Regulator's dial set in it as a
# concho; the dial's hand goes round and the hammer glints.
$items += @{ n='QuickdrawHolster'; W=14; H=17; t=8; dark='120A06'; glow=@('wh')
  pal=@{ lt='8A4E2A'; th='E8D0A0'; wd='6A3A20'; sv='9AA0AC'; gd='D8A848'; fc='EEE4CC'; hd='2A2A34'; wh='FFFFFF' }
  d={ param($g, $f)
    $h = $(if ($f -eq 1) { '!wh' } else { '!svL' })
    AStamp $g 0 0 @('77........', '123.......', '.123...8..', '..1234554.', '...124664.', '....44444.') @{ '7' = '!gd'; '1' = '!wdL'; '2' = '!wd'; '3' = '!wdD'; '4' = '!sv'; '5' = '!svL'; '6' = '!svD'; '8' = $h }   # the revolver's grip, hammer and cylinder (map keys are case-blind: digits)
    WP $g 2 2 '!wdD'; WP $g 3 3 '!wdD'                                                                               # the grip's checkering
    AFill $g 3 6 10 11 { param($px, $py) [Math]::Abs($px - 5 - $py * 0.12) -le 4.9 - $py * 0.28 -and -not ($py -gt 9.6 -and [Math]::Abs($px - 6.2) -gt 1.6) } { param($x, $y, $d, $s)
      if ($d -eq 1) { return ASide $s 'lt' }; if ($d -eq 2 -and (($x + $y) % 2 -eq 0)) { return '!th' }; return '!lt' }
    WC $g 8.0 10.0 0 2.4 { param($dx, $dy, $r) if ($r -gt 1.5) { if ($dx + $dy -lt 0) { return '!gdL' }; return '!gdD' }; return '!fc' }
    $q = @(@(7, 8), @(8, 9), @(7, 10), @(6, 9))[$f]; WP $g 7 9 '!hd'; WP $g $q[0] $q[1] '!hd'                        # the dial's hand
  } }

# COVENANT OF THE DUEL (the whole duel and the Eternal Sight): a lawman's six-pointed gold star, a
# crimson boss at its heart and the Ranger's green stone in it; a glint runs round the points.
$items += @{ n='DuelCovenant'; W=16; H=16; t=8; dark='140C04'; glow=@('em', 'emL', 'wh')
  pal=@{ gd='E0B048'; cr='8A1E2A'; em='3AA048'; wh='FFFFFF' }
  fr=@{ em=@('3AA048', '5AC064', '8AF094', '5AC064') }
  d={ param($g, $f)
    AFill $g 0 0 16 16 { param($px, $py) $dx = $px - 8; $dy = $py - 8; $r = [Math]::Sqrt($dx * $dx + $dy * $dy); $t = [Math]::Atan2($dy, $dx) + [Math]::PI / 2
      $k = [Math]::Round($t / ([Math]::PI / 3)); $off = [Math]::Abs($t - $k * [Math]::PI / 3) * $r
      ($r -le 4.4) -or ($r -le 6.6 -and $off -le (6.6 - $r) * 0.75 + 0.5) } { param($x, $y, $d, $s)
      $dx = $x + 0.5 - 8; $dy = $y + 0.5 - 8; $r = [Math]::Sqrt($dx * $dx + $dy * $dy)
      if ($r -le 2.9) { if ($r -le 1.6) { if ($r -le 0.8) { return '!emL' }; return '!em' }; return '!cr' }
      if ($d -eq 1) { return ASide $s 'gd' }; if ($r -le 3.9) { return '!gdD' }; return '!gd' }
    for ($i = 0; $i -lt 6; $i++) { $a = -[Math]::PI / 2 + $i * [Math]::PI / 3; $cx = 8 + 6.6 * [Math]::Cos($a); $cy = 8 + 6.6 * [Math]::Sin($a)
      WC $g $cx $cy 0 1.15 { param($dx, $dy, $r) if ($dx + $dy -lt 0) { '!gdL' } else { '!gd' } } }               # the balls on its points
    $gi = @(5, 0, 1, -1)[$f]
    if ($gi -ge 0) { $a = -[Math]::PI / 2 + $gi * [Math]::PI / 3; WP $g ([Math]::Floor(8 + 6.4 * [Math]::Cos($a) - 0.5)) ([Math]::Floor(8 + 6.4 * [Math]::Sin($a) - 0.5)) '!wh' }
  } }

# -------------------------------------------------------------------------------------------------
# The reactor (the Energy Gunner's heat): steel, copper, ceramic and the coolant's mint.

# COOLANT RIG (energy shots heat less): a canister of coolant -- steel caps, a glass belly of mint
# coolant, a hose from the lid to its side -- and bubbles rising through it.
$items += @{ n='CoolantRig'; W=12; H=17; t=7; dark='0A1014'; glow=@('cl', 'clL', 'bu')
  pal=@{ sv='9AA4B4'; gl='C8E8F0'; cl='50E8C8'; bu='E0FFF8'; hs='3A4450' }
  d={ param($g, $f)
    WP $g 8 1 '!hs'; WP $g 9 0 '!hsL'; WP $g 10 0 '!hs'; WP $g 11 1 '!hs'; WP $g 11 2 '!hsD'; WP $g 11 3 '!hsD'; WP $g 10 4 '!hsD'   # the hose
    for ($y = 4; $y -le 13; $y++) { for ($x = 2; $x -le 9; $x++) {
      $wet = $y -ge 6; $m = $(if ($wet) { 'cl' } else { 'gl' })
      $k = $(if ($x -eq 2) { '!' + $m + 'L' } elseif ($x -eq 9) { '!' + $m + 'D' } elseif ($y -eq 6) { '!clL' } else { '!' + $m })
      WP $g $x $y $k } }
    WB $g 2 2 9 3 'sv'; WB $g 2 14 9 15 'sv'; WB $g 3 16 8 16 '!svD'                                               # the caps and the foot
    foreach ($b in @(@(4, 13, 0), @(7, 12, 2), @(5, 13, 1))) { $by = $b[1] - 2 * (($f + $b[2]) % 4); if ($by -ge 7) { WP $g $b[0] $by '!bu' } }   # bubbles
  } }

# HEAT SINK ARRAY (the Coolant Rig built out into a heat sink; what the heat stored cools slower): a
# row of steel fins on a copper block, the coolant pipe run through them; the heat climbs the fins.
$items += @{ n='HeatSinkArray'; W=15; H=14; t=7; dark='0A0C10'; glow=@('ht', 'htH', 'cl', 'clL')
  pal=@{ al='A8B0BC'; cu='C8784A'; ht='FF7A30'; htH='FFD070'; cl='50E8C8' }
  d={ param($g, $f)
    WB $g 0 11 14 13 'cu'                                                                                            # the copper block
    $band = @(9, 4, 2, 9)[$f]
    for ($i = 0; $i -lt 8; $i++) { $x = 2 * $i; $top = 1 + ($i % 2)
      for ($y = $top; $y -le 10; $y++) { $k = $(if ($f -lt 3 -and $y -eq $band) { '!htH' } elseif ($f -lt 3 -and $y -eq $band + 1) { '!ht' } elseif ($y -eq $top) { '!alL' } else { '!al' }); WP $g $x $y $k } }   # the fins
    for ($x = 0; $x -le 14; $x++) { WP $g $x 6 $(if ($x % 2 -eq 0) { '!clL' } else { '!cl' }); WP $g $x 7 '!clD' }   # the coolant pipe
  } }

# REFRACTORY PLATING (the Coolant Rig plated against the red; +6 defense, an overheat burns half): a
# bevelled plate of white ceramic, its corners cut, a bolt in each, a seam across it -- and a crack
# through it glowing red-hot and cooling.
$items += @{ n='RefractoryPlating'; W=15; H=15; t=8; dark='100C0C'; glow=@('ht', 'htH')
  pal=@{ ce='DCD8D0'; bt='6A707C'; ht='FF5A2A'; htH='FFC060' }
  fr=@{ ht=@('FF3A20', 'FF7A30', 'D84A28', '9A3A30'); htH=@('FFD070', 'FFE8A0', 'FF9A50', 'D86A40') }
  d={ param($g, $f)
    AFill $g 0 0 15 15 { param($px, $py) $dx = [Math]::Abs($px - 7.5); $dy = [Math]::Abs($py - 7.5); ($dx -le 7.4) -and ($dy -le 7.4) -and ($dx + $dy -le 11.2) } { param($x, $y, $d, $s)
      if ($d -le 2) { if ($s -lt 0) { return '!ceL' }; if ($s -gt 0) { return '!ceD' }; return '!ce' }              # the bevel
      if ($x - $y -eq 3 -or $x - $y -eq 4) { return '!ceD' }                                                          # the seam
      return '!ce' }
    foreach ($q in @(@(4, 4), @(10, 4), @(4, 10), @(10, 10))) { WP $g $q[0] $q[1] '!btL'; WP $g ($q[0] + 1) ($q[1] + 1) '!btD'; WP $g ($q[0] + 1) $q[1] '!bt'; WP $g $q[0] ($q[1] + 1) '!bt' }   # the bolts
    foreach ($q in @(@(5, 3), @(6, 4), @(6, 5), @(7, 6), @(8, 7), @(8, 8), @(9, 9), @(9, 10), @(10, 11))) { WP $g $q[0] $q[1] '!ht' }   # the crack
    WP $g 7 6 '!htH'; WP $g 8 8 '!htH'
  } }

# ARC CONDENSER (the Heat Sink Array and the Refractory Plating wound into one condenser): a steel
# can wound in copper, two ceramic terminals on its lid, and an arc snapping between them.
$items += @{ n='ArcCondenser'; W=14; H=17; t=5; dark='0A0C12'; glow=@('ar', 'arH')
  pal=@{ sv='9AA4B4'; cu='C8784A'; ce='E0DCD4'; ar='70E0FF'; arH='E8FFFF' }
  d={ param($g, $f)
    for ($y = 6; $y -le 15; $y++) { for ($x = 2; $x -le 11; $x++) { $m = $(if ($y % 2 -eq 1 -and $y -lt 15) { 'cu' } else { 'sv' })
      WP $g $x $y $(if ($x -eq 2) { '!' + $m + 'L' } elseif ($x -eq 11) { '!' + $m + 'D' } else { '!' + $m }) } }  # the can, wound in copper
    WB $g 1 16 12 16 '!svD'; WB $g 3 5 10 5 '!svL'                                                                   # the foot and the lid
    foreach ($tx in 3, 9) { WP $g $tx 4 '!ceL'; WP $g ($tx + 1) 4 '!ce'; WP $g $tx 3 '!ce'; WP $g ($tx + 1) 3 '!ceD'; WP $g $tx 2 '!svL'; WP $g ($tx + 1) 2 '!sv' }   # the terminals
    $arc = @(@(@(5, 2), @(6, 1), @(7, 2), @(8, 1)), @(@(5, 1), @(6, 2), @(7, 1), @(8, 2)), @(@(5, 2), @(6, 2), @(7, 0), @(8, 1)), @(@(5, 1), @(6, 0), @(7, 1), @(8, 2)))[$f]
    for ($i = 0; $i -lt 4; $i++) { WP $g $arc[$i][0] $arc[$i][1] $(if ($i -eq 1 -or $i -eq 2) { '!arH' } else { '!ar' }) }   # the arc
  } }

# COVENANT OF THE REACTOR (the whole reactor and the Eternal Sight): a hexagonal reactor housing rimmed
# in gold, six vents round a mint core with an eye's slit in it; the vents light in turn.
$items += @{ n='ReactorCovenant'; W=16; H=16; t=7; dark='0A0E10'; glow=@('co', 'coL', 'vt')
  pal=@{ gd='D8A848'; st='5A6474'; co='50E8C8'; vt='80FFD8'; pp='0A2A24' }
  fr=@{ co=@('40D0B0', '50E8C8', '80FFE0', '50E8C8') }
  d={ param($g, $f)
    AFill $g 0 0 16 16 { param($px, $py) $dx = [Math]::Abs($px - 8); $dy = [Math]::Abs($py - 8); ($dx -le 6.9) -and ($dx * 0.5 + $dy * 0.866 -le 6.9) } { param($x, $y, $d, $s)
      $dx = $x + 0.5 - 8; $dy = $y + 0.5 - 8; $r = [Math]::Sqrt($dx * $dx + $dy * $dy)
      if ($d -le 2) { if ($d -eq 1) { return ASide $s 'gd' }; return '!gdD' }
      if ($r -le 3.0) { if ($r -le 2.0) { return '!coL' }; return '!co' }
      $a = ([Math]::Atan2($dy, $dx) + 2 * [Math]::PI) % (2 * [Math]::PI); $i = [Math]::Round($a / ([Math]::PI / 3)) % 6; $off = [Math]::Abs($a - $i * [Math]::PI / 3); if ($off -gt [Math]::PI) { $off = 2 * [Math]::PI - $off }
      if ($r -ge 3.6 -and $off * $r -le 0.7) { if (($i % 3) -eq ($f % 3)) { return '!vt' }; return '!stD' }         # the vents
      if ($dx + $dy -lt 0) { return '!stL' }; return '!st' }
    WB $g 7 6 8 9 '!pp'; WP $g 7 5 '!pp'; WP $g 8 10 '!pp'                                                           # the eye's slit
  } }

# -------------------------------------------------------------------------------------------------
# The capstone and the soul.

# ETERNAL SIGHT (the Ranger's capstone: the hunt, the duel and the reactor at once): a gold-rimmed
# eye, a green iris, three stones on its brow -- the Archer's gold, the Gunslinger's red, the Energy
# Gunner's mint -- lit in turn, then all three as the eye flares.
$items += @{ n='EternalSight'; W=16; H=14; t=9; dark='0E0A06'; glow=@('a1', 'b1', 'c1')
  pal=@{ gd='D8B050'; sc='F0ECE0'; ir='3AA048'; pp='0E140C'; wh='FFFFFF'; a1='FFD670'; a2='8A6A20'; b1='FF6A5A'; b2='8A2A24'; c1='80FFD8'; c2='2A8A70' }
  fr=@{ ir=@('3AA048', '3AA048', '3AA048', '76D27E') }
  d={ param($g, $f)
    AFill $g 0 2 16 9 { param($px, $py) $u = ($px - 8) / 8.0; $h = 1 - $u * $u; if ($h -le 0) { return $false }; ($py -ge 4.6 - 4.4 * $h) -and ($py -le 4.6 + 4.0 * $h) } { param($x, $y, $d, $s)
      if ($d -eq 1) { return ASide $s 'gd' }; return '!sc' }
    WC $g 8 6.6 0 2.9 { param($dx, $dy, $r) if ($r -lt 1.1) { '!pp' } elseif ($r -lt 2.1) { '!ir' } else { '!irD' } }
    WP $g 7 5 '!wh'
    $on = @(@(1, 0, 0), @(0, 1, 0), @(0, 0, 1), @(1, 1, 1))[$f]; $st = @(@(3, 2, 'a'), @(7, 0, 'b'), @(11, 2, 'c'))
    for ($i = 0; $i -lt 3; $i++) { $q = $st[$i]; WB $g $q[0] $q[1] ($q[0] + 1) ($q[1] + 1) $(if ($on[$i]) { '!' + $q[2] + '1' } else { '!' + $q[2] + '2' }) }   # the three stones
    WB $g 7 11 8 11 '!gd'; WB $g 7 12 8 12 '!ir'; WP $g 7 13 '!gdD'; WP $g 8 13 '!gdD'                             # the drop beneath
  } }

# SOUL OF THE HUNT (+ranged damage, crit and speed, for any Ranger): a knapped flint arrowhead, barbed,
# bound with sinew to a stub of shaft, cracked down its ridge -- the Ranger's soul burning green through
# the crack and flickering off its point.
$items += @{ n='SoulOfTheHunt'; W=13; H=17; t=7; dark='0A0C08'; glow=@('sl', 'slH')
  pal=@{ fl='8A8478'; sn='A87A48'; wd='7A5030'; sl='76D27E'; slH='FFFFFF' }
  fr=@{ sl=@('76D27E', '9AF0A0', '5AC064', '86E08E') }
  d={ param($g, $f)
    AFill $g 0 2 13 11 { param($px, $py) $ax = [Math]::Abs($px - 6.5)
      if ($py -lt 8.5) { return $ax -le 0.5 + $py * 0.68 }                                                          # the blade
      ($ax -le 1.6) -or ($ax -ge 3.4 -and $ax -le 6.3 - ($py - 8.5) * 1.1) } { param($x, $y, $d, $s)                  # the neck and the barbs
      if ($d -eq 1) { return ASide $s 'fl' }; if ($x -lt 6) { return '!flL' }; if ($x -gt 6) { return '!flD' }; return '!fl' }   # lit and shaded either side of the ridge
    WP $g 4 7 '!fl'; WP $g 3 9 '!fl'; WP $g 9 8 '!fl'                                                               # knapping chips
    for ($y = 13; $y -le 15; $y++) { WP $g 5 $y $(if ($y % 2) { '!snL' } else { '!sn' }); WP $g 6 $y '!sn'; WP $g 7 $y '!snD' }   # the sinew binding
    WP $g 6 16 '!wd'; WP $g 5 16 '!wdL'; WP $g 7 16 '!wdD'                                                          # the shaft
    foreach ($q in @(@(6, 5), @(7, 6), @(6, 7), @(6, 8), @(7, 9), @(6, 10), @(6, 11))) { WP $g $q[0] $q[1] '!sl' }   # the crack
    WP $g 6 8 '!slH'
    $fl = @(@(@(6, 2), @(6, 1), @(7, 0)), @(@(6, 2), @(7, 1), @(6, 0)), @(@(6, 2), @(6, 1), @(5, 0)), @(@(6, 2), @(7, 1), @(7, 0)))[$f]
    foreach ($q in $fl) { WP $g $q[0] $q[1] '!sl' }; WP $g 6 3 '!slH'
  } }

# CHAINSTRING (Prototype-01's Ranger form drops it, D-070; for any Ranger: when you are hit, your next
# shot within 3 seconds deals 50% more and an arrow or bullet pierces every foe): a length of the
# Vessel of the Bow's string -- its chain of light (PrototypeRangerForm draws it between the bow's
# tips) -- coiled in a loop of twelve links, bright faces and dark sides in turn, its two ends
# hanging out of the bottom of the coil to either side (like a coiled cord's two tails; tips on one
# line through the loop read as a ring on a skewer, 2026-12-18), each still knotted to one of the
# bow's horned bone tips, curling outward. A pulse of white light runs round the coil and the tips
# glint in turn.
$items += @{ n='Chainstring'; W=15; H=15; t=8; dark='0C0814'; glow=@('gl', 'glH')
  pal=@{ bn='B0A2C0'; hn='D4C8E0'; gl='9B43EF'; glH='F0D8FF'; lk='4E1F86' }
  fr=@{ gl=@('9B43EF', 'B866FF', '8236D0', 'C27AFF') }
  d={ param($g, $f)
    # the coil: twelve links round, the faces lit, the sides dark; the light runs round the faces
    $lit = @(0, 1, 3, 4)[$f]
    AEllRing $g 7.5 5.8 5.4 4.6 3.3 2.5 { param($dx, $dy)
      $seg = [int][Math]::Floor(((([Math]::Atan2($dy, $dx) + [Math]::PI) / (2 * [Math]::PI)) * 12) + 0.5) % 12
      if ($seg % 2) { return '!lk' }; if ($seg / 2 -eq $lit) { return '!glH' }; return '!gl' }
    # the two tails, uneven as a coil hangs (two even ones read as legs): a long one down to the
    # left, a short one out to the right
    WP $g 3 10 '!gl'; WP $g 2 11 '!lk'; WP $g 2 12 '!gl'; WP $g 11 10 '!gl'
    # the bow's horned tips knotted to them: the long tail's pointing down, the short one's hooking up
    foreach ($q in @(@(1, 13, 'bn'), @(2, 13, 'bnD'), @(0, 14, 'hn'), @(1, 14, 'bnD'),
                     @(12, 11, 'bn'), @(13, 11, 'bnD'), @(13, 10, 'hn'), @(14, 9, 'hn'))) {
      WP $g $q[0] $q[1] ('!' + $q[2]) }
    # the tips glint in turn
    if ($f -eq 1) { WP $g 14 9 '!glH' }; if ($f -eq 3) { WP $g 0 14 '!glH' }
  } }

# =================================================================================================
# THE MAGE (the Necromancer's three pieces wait for their subclass, D-061)
# -------------------------------------------------------------------------------------------------
# The well (the Infinity Mage's Overflow and Overload): silver, gold, deep blue mana and starlight.

# STARWELL CHARM (+mana, spells cheaper; the Overflow settles slower): a little stone wellhead on a
# silver chain, deep blue water in it and a star reflected there, twinkling.
$items += @{ n='StarwellCharm'; W=13; H=16; t=8; dark='0A0C18'; glow=@('sr', 'srH')
  pal=@{ ch='C0C8D8'; st='8A8C9C'; wa='1A2A6A'; sr='9AC8FF'; srH='FFFFFF' }
  d={ param($g, $f)
    WP $g 3 0 '!chL'; WP $g 4 1 '!ch'; WP $g 5 2 '!ch'; WP $g 9 0 '!chD'; WP $g 8 1 '!chD'; WP $g 7 2 '!chD'; WP $g 6 3 '!chL'   # the chain
    for ($y = 3; $y -lt 16; $y++) { for ($x = 0; $x -lt 13; $x++) { $px = $x + 0.5; $py = $y + 0.5; $dn = ($px - 6.5) / 6.0
      if ([Math]::Abs($dn) -gt 1) { continue }; $e = [Math]::Sqrt(1 - $dn * $dn); $top = 6.6 - 2.4 * $e; $front = 6.6 + 2.4 * $e; $bot = 13.6 + 1.6 * $e
      if ($py -lt $top) { continue }
      if ($py -lt $front) { $rim = ($py -lt $top + 1) -or ($py -gt $front - 1) -or [Math]::Abs($dn) -gt 0.75; WP $g $x $y $(if (-not $rim) { '!wa' } elseif ($dn -lt 0) { '!stL' } else { '!st' }); continue }   # the rim and the water
      if ($py -gt $bot) { continue }
      $ry = [int][Math]::Floor($py - $front); $joint = (($x + [Math]::Floor($ry / 2) * 2) % 4) -eq 0
      WP $g $x $y $(if ($py -gt $bot - 1) { '!stD' } elseif ($ry % 2 -eq 1 -or $joint) { '!stD' } elseif ($dn -lt -0.6) { '!stL' } else { '!st' }) } }   # the stones of its wall
    switch ($f) { 0 { WP $g 6 6 '!sr' } 1 { WP $g 6 6 '!srH'; WP $g 5 6 '!sr'; WP $g 7 6 '!sr'; WP $g 6 5 '!sr'; WP $g 6 7 '!sr' } 2 { WP $g 6 6 '!srH'; WP $g 5 6 '!sr'; WP $g 7 6 '!sr' } }   # the star in the water
  } }

# SIPHON RING (the Starwell set in a ring that drinks; the Overflow builds faster): a silver ring, a
# gold cup holding a blue stone -- and motes of mana drawn in to it along a spiral.
$items += @{ n='SiphonRing'; W=15; H=15; t=7; dark='0C0C18'; glow=@('mo', 'gm', 'gmL')
  pal=@{ sv='C8D0E0'; gd='D8A848'; gm='3A6AE0'; mo='A0D0FF' }
  fr=@{ gm=@('3A6AE0', '4A7AF0', '6A9AFF', '4A7AF0') }
  d={ param($g, $f)
    AEllRing $g 7.5 10.8 6.6 3.4 4.6 1.6 { param($dx, $dy) if ($dy -lt -0.5) { '!svD' } elseif ($dx -lt -2) { '!svL' } else { '!sv' } }   # the band
    WB $g 5 6 9 6 '!gdL'; WB $g 6 7 8 7 '!gd'; WP $g 7 8 '!gdD'                                                      # the cup
    WC $g 7.5 3.6 0 2.7 { param($dx, $dy, $r) if ($r -lt 1.0) { '!gmL' } elseif ($dx + $dy -gt 1.2) { '!gmD' } else { '!gm' } }   # the stone
    for ($i = 0; $i -lt 3; $i++) { $a = ($f + $i) * [Math]::PI / 2 + $i * 2.1; $r = 6.2 - 0.9 * (($f + $i) % 4); $p = MAt 7.5 4.6 $r $a; WP $g $p[0] $p[1] '!mo' }   # the motes, drawn in
  } }

# OVERLOAD CORE (the Starwell fused to a sorcerer's emblem; the Overload runs longer): a gold-rimmed
# emblem of violet enamel, a mana core at its heart cracking open -- and three drops orbiting it,
# the Overload's drops.
$items += @{ n='OverloadCore'; W=15; H=15; t=7; dark='0C0A18'; glow=@('co', 'coH', 'dr', 'drL')
  pal=@{ gd='D8A848'; en='5A2A8A'; co='4A8AFF'; coH='E8F4FF'; dr='6AAAFF' }
  fr=@{ co=@('3A7AF0', '4A8AFF', '7AB0FF', '4A8AFF') }
  d={ param($g, $f)
    WC $g 7.5 7.5 0 7.4 { param($dx, $dy, $r)
      if ($r -gt 6.0) { if ($dx + $dy -lt -2) { return '!gdL' }; if ($dx + $dy -gt 2) { return '!gdD' }; return '!gd' }   # the gold rim
      if ($r -gt 5.2) { return '!enD' }
      if ($r -lt 2.9) { if ($r -lt 1.2) { return '!coH' }; return '!co' }                                              # the core
      if ($dx + $dy -lt -3) { return '!enL' }; return '!en' }
    foreach ($a in 0, 1, 2, 3) { $p = MAt 7.5 7.5 6.6 ($a * [Math]::PI / 2 - [Math]::PI / 4); WP $g $p[0] $p[1] '!gdL' }   # studs on the rim
    WP $g 9 5 '!coH'; WP $g 10 4 '!co'; WP $g 5 9 '!co'                                                                # the core cracking open
    for ($i = 0; $i -lt 3; $i++) { $a = $i * 2 * [Math]::PI / 3 + $f * [Math]::PI / 6 - [Math]::PI / 2; $p = MAt 7.5 7.5 4.1 $a; WP $g $p[0] $p[1] '!drL'; WP $g $p[0] ($p[1] + 1) '!dr' }   # the drops, orbiting
  } }

# INFINITY LOOP (the Siphon Ring and the Overload Core closed into one loop): a band of silver bent
# into the infinity sign, and a light of mana running round it without end.
$items += @{ n='InfinityLoop'; W=17; H=9; t=6; dark='0C0C18'; glow=@('mn', 'mnL')
  pal=@{ sv='C8D0E0'; mn='4A8AFF'; mnL='C0E0FF' }
  d={ param($g, $f)
    $pts = @(); for ($i = 0; $i -lt 160; $i++) { $t = $i * 2 * [Math]::PI / 160; $q = 1 + [Math]::Sin($t) * [Math]::Sin($t); $pts += ,@((8.5 + 7.4 * [Math]::Cos($t) / $q), (4.5 + 7.4 * [Math]::Sin($t) * [Math]::Cos($t) / $q), $i) }
    $head = ($f * 40 + 10) % 160
    for ($y = 0; $y -lt 9; $y++) { for ($x = 0; $x -lt 17; $x++) { $px = $x + 0.5; $py = $y + 0.5; $best = 99; $bi = 0; $by = 0
      foreach ($p in $pts) { $dd = ($p[0] - $px) * ($p[0] - $px) + ($p[1] - $py) * ($p[1] - $py); if ($dd -lt $best) { $best = $dd; $bi = $p[2]; $by = $p[1] } }
      if ($best -gt 1.3) { continue }
      $lag = ($head - $bi + 160) % 160
      WP $g $x $y $(if ($lag -le 4) { '!mnL' } elseif ($lag -le 14) { '!mn' } elseif ($py -lt $by - 0.3) { '!svL' } elseif ($py -gt $by + 0.3) { '!svD' } else { '!sv' }) } }
  } }

# BOUNDLESS COVENANT (the whole well and the Eternal Grimoire, sealed in one vessel): a round crystal
# flask brimming with starry mana under a gold stopper and a halo; the mana runs over, down its side.
$items += @{ n='BoundlessCovenant'; W=13; H=17; t=8; dark='0C0A18'; glow=@('hl', 'hlD', 'mn', 'mnL', 'sr')
  pal=@{ hl='FFF0B0'; gd='D8A848'; gl='C8D8F0'; mn='4A5AE0'; sr='FFFFFF' }
  d={ param($g, $f)
    AEllRing $g 6.5 1.5 4.4 1.5 2.6 0.5 { param($dx, $dy) if ($dy -lt 0) { '!hlD' } else { '!hl' } }                 # the halo, floating over it
    WP $g 5 4 '!gdL'; WP $g 6 4 '!gd'; WP $g 7 4 '!gdD'                                                                # the stopper
    WP $g 5 5 '!glL'; WP $g 6 5 '!mnL'; WP $g 7 5 '!glD'                                                               # the neck, brimming
    WC $g 6.5 11.5 0 5.4 { param($dx, $dy, $r)
      if ($r -gt 4.5) { if ($dx + $dy -lt -1) { return '!glL' }; if ($dx + $dy -gt 1) { return '!glD' }; return '!gl' }   # the glass
      if ($dy -lt -3.4) { return '!mnL' }; if ($dx + $dy -gt 2) { return '!mnD' }; return '!mn' }                       # the mana in it
    $st = @(@(@(4, 10), @(8, 13)), @(@(5, 12), @(8, 9)), @(@(4, 10), @(7, 14)), @(@(6, 11), @(9, 12)))[$f]; foreach ($q in $st) { WP $g $q[0] $q[1] '!sr' }   # stars in it
    $dp = @(@(8, 6), @(9, 7), @(11, 9), @(11, 12))[$f]; WP $g $dp[0] $dp[1] '!mnL'                                    # the overflow, running down
  } }

# -------------------------------------------------------------------------------------------------
# The curse (the Cursed Mage's Corruption): black iron, bone, violet curse and the blight's lime.

# CURSED TALISMAN (+25 worn Corruption; slower): a shackle of black iron hung from a broken link, a
# curse rune burning on its front, a wisp rising through it.
$items += @{ n='CursedTalisman'; W=13; H=16; t=8; dark='0A0812'; glow=@('cu', 'wi')
  pal=@{ ir='4A4458'; cu='B050F0'; wi='8A4AC0' }
  fr=@{ cu=@('8A3AC8', 'B050F0', 'D890FF', 'B050F0') }
  d={ param($g, $f)
    AEllRing $g 6.5 2.6 2.4 2.6 1.0 1.2 { param($dx, $dy) if ($dx -gt 1.2 -and $dy -gt -0.5 -and $dy -lt 0.8) { '' } elseif ($dx + $dy -lt 0) { '!irL' } else { '!ir' } }   # the broken link
    AEllRing $g 6.5 10.4 6.0 5.2 3.7 3.0 { param($dx, $dy) if ($dx + $dy -lt -3) { '!irL' } elseif ($dx + $dy -gt 3) { '!irD' } else { '!ir' } }   # the shackle
    WB $g 5 4 7 5 '!irD'                                                                                               # its eye
    foreach ($q in @(@(5, 14), @(6, 13), @(7, 14), @(6, 15), @(1, 10), @(11, 10))) { WP $g $q[0] $q[1] '!cu' }        # the curse burning in it
    $wy = @(11, 9, 7, 99)[$f]; if ($wy -lt 99) { WP $g 6 $wy '!wi'; WP $g (6 + ($f % 2)) ($wy - 1) '!wi' }             # a wisp rising
  } }

# PACT SEAL (the Talisman sealed to a sorcerer's emblem; healing potions heal less): a pact on
# parchment between its rolled ends, a seal of violet wax with a horned sigil pressed in it,
# glowing, its ribbons hanging.
$items += @{ n='PactSeal'; W=16; H=15; t=8; dark='120A0A'; glow=@('sg')
  pal=@{ pc='E0CCA0'; ink='7A5A3A'; wx='7A2AA8'; sg='E0A0FF' }
  fr=@{ sg=@('B070E0', 'E0A0FF', 'B070E0', '9050C0') }
  d={ param($g, $f)
    WB $g 3 3 12 9 '!pc'; WB $g 3 3 12 3 '!pcL'                                                                         # the pact
    foreach ($ly in 5, 7) { for ($x = 4; $x -le 11; $x++) { if (($x + $ly) % 3 -ne 0) { WP $g $x $ly '!ink' } } }        # its lines
    foreach ($ex in 0, 13) { for ($y = 2; $y -le 10; $y++) { WP $g $ex $y '!pcL'; WP $g ($ex + 1) $y '!pc'; WP $g ($ex + 2) $y '!pcD' } }   # its rolled ends
    WP $g 5 13 '!wxD'; WP $g 10 13 '!wxD'; WP $g 4 14 '!wx'; WP $g 11 14 '!wx'                                          # the ribbons
    WC $g 7.5 10.5 0 3.2 { param($dx, $dy, $r) if ($r -gt 2.3) { if ($dx + $dy -lt 0) { '!wxL' } else { '!wxD' } } else { '!wx' } }   # the wax
    foreach ($q in @(@(6, 9), @(9, 9), @(7, 10), @(8, 10), @(7, 11), @(8, 11))) { WP $g $q[0] $q[1] '!sg' }             # the horned sigil
  } }

# BLIGHTED HEART (the Talisman fused to a Philosopher's Stone; -30 life): a heart of dark flesh,
# thorned, the blight's lime veins through it -- beating.
$items += @{ n='BlightedHeart'; W=13; H=13; t=7; dark='0A0610'; glow=@('bl')
  pal=@{ fh='4A1E4A'; bl='A0E040'; th='2A2030' }
  fr=@{ bl=@('A0E040', 'D8FF80', '80C030', 'A0E040') }
  d={ param($g, $f)
    $sw = $(if ($f -eq 1) { 0.4 } else { 0 })
    AFill $g 0 0 13 13 { param($px, $py) $l = ($px - 3.6) * ($px - 3.6) + ($py - 3.8) * ($py - 3.8) -le (3.3 + $sw) * (3.3 + $sw); $r = ($px - 9.4) * ($px - 9.4) + ($py - 3.8) * ($py - 3.8) -le (3.3 + $sw) * (3.3 + $sw)
      $tri = $py -ge 3.8 -and [Math]::Abs($px - 6.5) -le (6.4 + $sw) * (1 - ($py - 3.8) / (9.0 + $sw)); $l -or $r -or $tri } { param($x, $y, $d, $s) if ($d -eq 1) { return ASide $s 'fh' }; if ($x -le 3 -and $y -le 4) { return '!fhL' }; return '!fh' }
    foreach ($q in @(@(6, 2), @(6, 3), @(6, 4), @(5, 5), @(7, 5), @(4, 6), @(8, 6), @(8, 7), @(9, 8), @(5, 7), @(6, 8), @(6, 9), @(3, 5))) { WP $g $q[0] $q[1] '!bl' }   # the blight's veins
    foreach ($q in @(@(2, 0), @(10, 0), @(0, 5), @(12, 5))) { WP $g $q[0] $q[1] '!th' }                                # thorns
  } }

# RUINSTONE (the Pact Seal and the Blighted Heart set into one stone): a shard of black stone split
# down its length, the curse's violet light pouring out of the split as it opens and closes,
# blight in its veins.
$items += @{ n='Ruinstone'; W=15; H=16; t=8; dark='08060C'; glow=@('vg', 'vgH', 'bl')
  pal=@{ ob='3A3444'; vg='A040E0'; vgH='F0C0FF'; bl='A0E040' }
  fr=@{ vg=@('8030C0', 'B050F0', 'D080FF', 'B050F0') }
  d={ param($g, $f)
    $sep = @(0, 1, 1, 0)[$f]
    $zig = @(0, 0, 1, 1, 0, 0, -1, -1, 0, 0, 1, 1, 0, 0, 0, 0)
    $hw = @(1.0, 2.2, 3.4, 4.6, 5.4, 5.8, 5.6, 5.9, 5.4, 5.0, 4.6, 4.0, 3.2, 2.4, 1.6, 0.8)
    for ($y = 0; $y -lt 16; $y++) { $gx = 7 + $zig[$y]
      for ($x = 0; $x -lt 15; $x++) { $ax = [Math]::Abs($x + 0.5 - 7.5); if ($ax -gt $hw[$y]) { continue }
        if ($x -eq $gx) { for ($k = -$sep; $k -le $sep; $k++) { WP $g ($x + $k) $y $(if ($k -eq 0 -and ($y % 4 -eq 1)) { '!vgH' } else { '!vg' }) }; continue }   # the split
        $nx = $(if ($x -lt $gx) { $x - $sep } else { $x + $sep })
        WP $g $nx $y $(if ($ax -gt $hw[$y] - 1) { $(if ($x -lt $gx) { '!obL' } else { '!obD' }) } elseif ($x -lt $gx) { '!ob' } else { '!obD' }) } }
    foreach ($q in @(@(3, 6), @(4, 7), @(4, 8), @(11, 9), @(10, 10))) { WP $g $(if ($q[0] -lt 7) { $q[0] - $sep } else { $q[0] + $sep }) $q[1] '!bl' }   # blight in its veins
  } }

# COVENANT OF RUIN (the whole curse and the Eternal Grimoire): a crown of black thorns ringing an
# eye of void, violet-rimmed, its pupil a slit that narrows.
$items += @{ n='RuinCovenant'; W=16; H=15; t=8; dark='08060C'; glow=@('vt', 'vtL')
  pal=@{ ir='3A3444'; vd='1A0A2A'; vt='B050F0'; pp='060208' }
  fr=@{ vt=@('9040D8', 'B050F0', 'D890FF', 'B050F0') }
  d={ param($g, $f)
    $band = { param($dx, $dy) if ($dx + $dy -lt -1) { '!irL' } elseif ($dx + $dy -gt 2) { '!irD' } else { '!ir' } }
    AEllRing $g 8 8.6 7.6 2.8 6.0 1.4 { param($dx, $dy) if ($dy -lt 0) { & $band $dx $dy } }                          # the crown, behind
    $sl = @(0.9, 0.6, 0.4, 0.6)[$f]
    WC $g 8 7.2 0 4.2 { param($dx, $dy, $r) if ($r -gt 3.2) { if ($dx + $dy -lt 0) { '!vtL' } else { '!vt' } } elseif ([Math]::Abs($dx) -lt $sl -and [Math]::Abs($dy) -lt 2.4) { '!pp' } else { '!vd' } }   # the void's eye
    AEllRing $g 8 8.6 7.6 2.8 6.0 1.4 { param($dx, $dy) if ($dy -ge 0) { & $band $dx $dy } }                         # and in front
    foreach ($tx in 1, 4, 11, 14) { $u = ($tx + 0.5 - 8) / 7.6; $ty = [int][Math]::Floor(8.6 - 2.8 * [Math]::Sqrt([Math]::Max(0.0, 1 - $u * $u))) - 1; WP $g $tx $ty '!irL'; if ($tx -eq 4 -or $tx -eq 11) { WP $g $tx ($ty - 1) '!ir' } }   # thorns up
    foreach ($tx in 3, 8, 12) { $u = ($tx + 0.5 - 8) / 7.6; $ty = [int][Math]::Ceiling(8.6 + 2.8 * [Math]::Sqrt([Math]::Max(0.0, 1 - $u * $u))); WP $g $tx $ty '!irD' }   # and down
  } }

# BLOOD CURSE (+45 worn Corruption; -20 life): a heart of red stone with a black nail driven through
# it, blood running off the nail's point.
$items += @{ n='BloodCurse'; W=12; H=15; t=8; dark='120406'; glow=@('bd')
  pal=@{ rh='A01828'; ir='3A3444'; bd='E02838' }
  d={ param($g, $f)
    AFill $g 0 3 11 9 { param($px, $py) $l = ($px - 2.9) * ($px - 2.9) + ($py - 2.6) * ($py - 2.6) -le 7.0; $r = ($px - 8.1) * ($px - 8.1) + ($py - 2.6) * ($py - 2.6) -le 7.0; $tri = $py -ge 2.6 -and [Math]::Abs($px - 5.5) -le 5.4 * (1 - ($py - 2.6) / 6.6); $l -or $r -or $tri } { param($x, $y, $d, $s) if ($d -eq 1) { return ASide $s 'rh' }; if ($x -le 3 -and $y -le 3) { return '!rhL' }; return '!rh' }
    WL $g 10 1 3 11 '!ir'; WP $g 10 0 '!irL'; WP $g 11 1 '!irD'; WP $g 9 0 '!irL'                                     # the nail
    WP $g 4 10 '!bd'; $dy = @(12, 13, 14, 99)[$f]; if ($dy -lt 99) { WP $g 3 $dy '!bd' }                               # the blood
  } }

# WEAK CURSE (+20 worn Corruption; -2 defense; "the safer curse"): a token of bone on a cord, a faint
# curse glowing in its crack.
$items += @{ n='WeakCurse'; W=11; H=14; t=10; dark='100C10'; glow=@('cu')
  pal=@{ cd='5A4A3A'; bn='D8CCB0'; cu='9A50D0' }
  fr=@{ cu=@('7A40A8', '9A50D0', '7A40A8', '6A3A90') }
  d={ param($g, $f)
    WP $g 4 0 '!cd'; WP $g 6 0 '!cdD'; WP $g 5 1 '!cd'; WP $g 5 2 '!cd'                                                 # the cord
    WC $g 5.5 8.0 0 4.6 { param($dx, $dy, $r) if ($r -gt 3.6) { if ($dx + $dy -lt 0) { '!bnL' } else { '!bnD' } } else { '!bn' } }   # the bone token
    foreach ($q in @(@(5, 5), @(4, 6), @(6, 7), @(5, 8), @(6, 9), @(5, 10))) { WP $g $q[0] $q[1] '!cu' }               # the curse in its crack
    WP $g 3 6 '!bnD'; WP $g 7 10 '!bnD'
  } }

# -------------------------------------------------------------------------------------------------
# The elements (the Elementalist's Link): gold, glass and the four elements -- fire, water, wind, earth.

# ATTUNEMENT CHARM (every cast fills the Link more): a gold diamond on a chain, four element stones
# round a white heart -- fire, water, wind, earth -- lighting in turn.
$items += @{ n='AttunementCharm'; W=13; H=16; t=8; dark='0E0A08'; glow=@('f1', 'w1', 'a1', 'e1', 'cr')
  pal=@{ ch='C0C8D8'; gd='D8A848'; cr='FFFFFF'; f1='FF8A50'; f2='A84020'; w1='7AB8FF'; w2='3A70C0'; a1='C0FFD8'; a2='5AA880'; e1='F0C070'; e2='9A7838' }
  d={ param($g, $f)
    WP $g 3 0 '!chL'; WP $g 4 1 '!ch'; WP $g 5 2 '!ch'; WP $g 9 0 '!chD'; WP $g 8 1 '!chD'; WP $g 7 2 '!chD'            # the chain
    AFill $g 0 3 13 13 { param($px, $py) [Math]::Abs($px - 6.5) + [Math]::Abs($py - 6.5) -le 6.4 } { param($x, $y, $d, $s) if ($d -eq 1) { return ASide $s 'gd' }; if ($d -eq 2) { return '!gdD' }; return '!gd' }
    $st = @(@(6, 6, 'f'), @(9, 9, 'w'), @(6, 12, 'a'), @(3, 9, 'e'))
    for ($i = 0; $i -lt 4; $i++) { $q = $st[$i]; $k = $(if ($i -eq $f) { '!' + $q[2] + '1' } else { '!' + $q[2] + '2' })
      foreach ($o in @(@(0, 0), @(-1, 0), @(1, 0), @(0, -1), @(0, 1))) { WP $g ($q[0] + $o[0]) ($q[1] + $o[1]) $k } }  # the four stones
    WP $g 6 9 '!cr'
  } }

# ELEMENTAL PRISM (the Charm cut into a prism; mastery grows faster): a glass prism, white light going
# in on one side and the four elements coming out the other, shimmering.
$items += @{ n='ElementalPrism'; W=16; H=14; t=6; dark='0C0C14'; glow=@('wb', 'r1', 'r2', 'r3', 'r4')
  pal=@{ gl='C8E0F0'; wb='FFFFFF'; r1='FF6A30'; r2='5AA0FF'; r3='A0F0C0'; r4='E0B060' }
  d={ param($g, $f)
    for ($x = 0; $x -le 3; $x++) { WP $g $x 7 '!wb' }                                                                  # the white light going in
    AFill $g 2 1 11 12 { param($px, $py) [Math]::Abs($px - 5.5) -le $py * 0.47 } { param($x, $y, $d, $s)
      if ($d -eq 1) { if ($x -lt 5) { return '!glL' }; return '!glD' }; if ($x -eq 5) { return '!glL' }; if ($x -gt 5) { return '!glD' }; return '!gl' }   # the prism
    $len = @(@(4, 5, 4, 5), @(5, 4, 5, 4), @(5, 5, 4, 4), @(4, 4, 5, 5))[$f]; $slope = @(-0.45, -0.15, 0.15, 0.45); $keys = @('!r1', '!r2', '!r3', '!r4')
    for ($i = 0; $i -lt 4; $i++) { for ($k = 0; $k -le $len[$i]; $k++) { WP $g (11 + $k) ([int][Math]::Round(7 + ($k + 1) * $slope[$i] * 2.0)) $keys[$i] } }   # the four elements out
  } }

# PRIMAL CONVERGENCE (the Charm bound to a Mana Flower; the Surge lasts longer): a flower of four
# petals, one per element, the Charm's white heart in it; each petal brightens in turn.
$items += @{ n='PrimalConvergence'; W=15; H=16; t=8; dark='0C0A08'; glow=@('cr', 'f1', 'w1', 'a1', 'e1')
  pal=@{ sm='4A8A3A'; cr='FFFFFF'; f1='FF9A60'; f2='C85028'; w1='8AC0FF'; w2='3A70C8'; a1='C8FFE0'; a2='60B088'; e1='F0C878'; e2='A07838' }
  d={ param($g, $f)
    WL $g 7 8 7 15 '!sm'; WP $g 6 15 '!smD'; WP $g 8 15 '!smD'                                                         # the stem
    WP $g 6 13 '!smL'; WP $g 5 12 '!smL'; WP $g 4 12 '!sm'; WP $g 8 14 '!sm'; WP $g 9 13 '!smL'; WP $g 10 13 '!sm'      # its leaves
    $pet = @(@(7.5, 3.5, 'f'), @(11.1, 7.1, 'w'), @(7.5, 10.7, 'a'), @(3.9, 7.1, 'e'))
    for ($i = 0; $i -lt 4; $i++) { $q = $pet[$i]; $lit = ($i -eq $f)
      WC $g $q[0] $q[1] 0 2.5 { param($dx, $dy, $r) if ($lit -or ($dx + $dy -lt -0.5)) { '!' + $q[2] + '1' } else { '!' + $q[2] + '2' } } }   # the four petals
    WC $g 7.5 7.1 0 1.6 { param($dx, $dy, $r) if ($r -lt 0.8) { '!cr' } else { '!crD' } }                              # the Charm at its heart
  } }

# ELEMENTAL NEXUS (the Prism and the Convergence set into one crystal): crystals rising from a rock,
# and the four elements orbiting them as motes of light.
$items += @{ n='ElementalNexus'; W=15; H=16; t=7; dark='0A0C12'; glow=@('m1', 'm2', 'm3', 'm4')
  pal=@{ rk='7A6A58'; cy='9ED8F0'; m1='FF7A40'; m2='5AA0FF'; m3='A0F8C8'; m4='F0C060' }
  d={ param($g, $f)
    $motes = @(); for ($i = 0; $i -lt 4; $i++) { $a = $i * [Math]::PI / 2 + $f * [Math]::PI / 8; $motes += ,@(([int][Math]::Floor(7.5 + 6.6 * [Math]::Cos($a))), ([int][Math]::Floor(8.5 + 2.4 * [Math]::Sin($a))), [Math]::Sin($a), ('!m' + ($i + 1))) }
    foreach ($m in $motes) { if ($m[2] -lt 0) { WP $g $m[0] $m[1] $m[3]; WP $g ($m[0] + 1) $m[1] $m[3] } }           # the motes behind
    WB $g 3 13 11 13 '!rkL'; WB $g 2 14 12 14 '!rk'; WB $g 3 15 11 15 '!rkD'                                           # the rock
    foreach ($c in @(@(3, 6), @(11, 4), @(7, 1))) { $cx = $c[0]                                                       # the crystals: a point, then three wide
      WP $g $cx $c[1] '!cyL'; for ($y = $c[1] + 1; $y -le 12; $y++) { WP $g ($cx - 1) $y '!cyL'; WP $g $cx $y $(if ($y -ge 11) { '!cyD' } else { '!cy' }); WP $g ($cx + 1) $y '!cyD' } }
    foreach ($m in $motes) { if ($m[2] -ge 0) { WP $g $m[0] $m[1] $m[3]; WP $g ($m[0] + 1) $m[1] $m[3] } }          # and in front
  } }

# PRIMORDIAL COVENANT (the whole element family and the Eternal Grimoire): a medallion of grey stone
# in a gold rim, runes round it, the four element stones at its quarters and the spirit at its
# heart; the stones light in turn, then all with the spirit.
$items += @{ n='PrimordialCovenant'; W=16; H=16; t=8; dark='0C0A08'; glow=@('cr', 'f1', 'w1', 'a1', 'e1')
  pal=@{ gd='D8A848'; sn='6A6070'; cr='FFFFFF'; f1='FF8A50'; f2='A84020'; w1='7AB8FF'; w2='3A70C0'; a1='C0FFD8'; a2='5AA880'; e1='F0C070'; e2='9A7838' }
  d={ param($g, $f)
    WC $g 8 8 0 7.6 { param($dx, $dy, $r)
      if ($r -gt 6.3) { if ($dx + $dy -lt -2) { return '!gdL' }; if ($dx + $dy -gt 2) { return '!gdD' }; return '!gd' }   # the gold rim
      if ($r -gt 5.3 -and ([int][Math]::Floor(([Math]::Atan2($dy, $dx) + 4) * 3) % 2 -eq 0)) { return '!snL' }            # runes round it
      if ($dx + $dy -lt -4) { return '!snL' }; if ($dx + $dy -gt 4) { return '!snD' }; return '!sn' }
    $st = @(@(7, 3, 'f'), @(12, 7, 'w'), @(7, 12, 'a'), @(3, 7, 'e'))
    for ($i = 0; $i -lt 4; $i++) { $q = $st[$i]; MDia $g $q[0] $q[1] 1 1 $(if (($i -eq $f) -or ($f -eq 3)) { '!' + $q[2] + '1' } else { '!' + $q[2] + '2' }) }   # the four stones
    WC $g 8 8 0 1.7 { param($dx, $dy, $r) if ($r -lt 0.8 -or $f -eq 3) { '!cr' } else { '!crD' } }                    # the spirit
  } }

# -------------------------------------------------------------------------------------------------
# The capstone and the soul.

# ETERNAL GRIMOIRE (the Mage's capstone: every Mage mechanic at once): a closed grimoire bound in deep
# violet and gold, a stone on its cover that turns through the Mage's lights -- the well's blue, the
# curse's violet, the elements' fire -- and then burns white.
$items += @{ n='EternalGrimoire'; W=15; H=15; t=9; dark='0C0A14'; glow=@('gm', 'wh')
  pal=@{ cv='3A2A6A'; gd='D8A848'; pg='E8DCC0'; pgS='A89878'; gm='4A8AFF'; wh='FFFFFF' }
  fr=@{ gm=@('4A8AFF', 'B050F0', 'FF7A40', 'F0F0FF') }
  d={ param($g, $f)
    MBook $g 7 5 6 5 'cv' 'gd'                                                                                         # the grimoire
    MDia $g 7 5 1 1 '!gm'; WP $g 7 5 '!wh'                                                                             # the stone on its cover
    foreach ($q in @(@(7, 1), @(11, 5), @(3, 5), @(7, 9))) { WP $g $q[0] $q[1] '!gdL' }                                # gold studs round it
  } }

# SOUL OF EMBER (+magic damage and mana, for any Mage): a lump of coal, embers in its pores, cracked
# down the middle -- the Mage's soul burning blue through the crack and flickering off its top.
$items += @{ n='SoulOfEmber'; W=13; H=17; t=7; dark='0A0A12'; glow=@('sl', 'slH', 'em')
  pal=@{ cl='3A3238'; em='D85A28'; sl='8AAAFF'; slH='FFFFFF' }
  fr=@{ sl=@('8AAAFF', 'AAC8FF', '6A8AF0', '9AB8FF') }
  d={ param($g, $f)
    AFill $g 0 4 13 13 { param($px, $py) $a = [Math]::Atan2($py - 6.5, $px - 6.5); $rr = 6.0 + 0.5 * [Math]::Sin(5 * $a) + 0.3 * [Math]::Cos(3 * $a); (($px - 6.5) * ($px - 6.5) + ($py - 6.5) * ($py - 6.5) * 1.3) -le $rr * $rr } { param($x, $y, $d, $s)
      if ($d -eq 1) { return ASide $s 'cl' }; if ((($x * 7 + $y * 3) % 11) -eq 0) { return '!em' }; if ($x -le 4 -and $y -le 4) { return '!clL' }; return '!cl' }   # the coal, embers in its pores
    foreach ($q in @(@(6, 6), @(7, 7), @(6, 8), @(6, 9), @(7, 10), @(7, 11), @(6, 12), @(6, 13))) { WP $g $q[0] $q[1] '!sl' }   # the crack
    WP $g 7 9 '!slH'
    $fl = @(@(@(6, 4), @(6, 3), @(7, 2)), @(@(6, 4), @(7, 3), @(6, 2), @(6, 1)), @(@(6, 4), @(6, 3), @(5, 2)), @(@(6, 4), @(7, 3), @(7, 2)))[$f]
    foreach ($q in $fl) { WP $g $q[0] $q[1] '!sl' }; WP $g 6 5 '!slH'
  } }

# CROWN SHARD (Prototype-01's Mage form drops it, D-070; for any Mage: when you are hit, your spells
# cost half the mana for 3 seconds): one of the three shards of the Vessel of the Tome's broken crown
# (gen_bosses.ps1, Draw01Mage, part 10), larger, leaning like vanilla's icons -- a long point of the
# boss's bone from the snapped foot (bottom left, broken across in rough steps) to its tip (top
# right), in two facets split by a ridge (the upper-left one lit, the lower-right one in the bone's
# tone, darker toward the break), the boss's rune on it as a spark of light with a white heart, and
# a crack of the same light running up from the break into it; motes fall off the break as it
# floats.
$items += @{ n='CrownShard'; W=15; H=17; t=8; dark='0C0814'; glow=@('gl', 'glH')
  pal=@{ bn='B0A2C0'; hn='D4C8E0'; gl='9B43EF'; glH='F0D8FF' }
  fr=@{ gl=@('9B43EF', 'B866FF', '8236D0', 'C27AFF') }
  d={ param($g, $f)
    # (px, py) -> (t along the shard from the break, s across it: < 0 the upper-left side)
    function CsTS($px, $py) { $dx = $px - 2.0; $dy = $py - 14.2; @(($dx * 0.614 - $dy * 0.789), ($dx * 0.789 + $dy * 0.614)) }
    function CsIn($px, $py) { $q = CsTS $px $py; $t = $q[0]; $s = $q[1]
      $w = $(if ($t -lt 6) { 2.5 + $t * 0.12 } else { 3.2 * (17.0 - $t) / 11.0 })
      $foot = $(if ($s -lt -1.0) { 1.4 } elseif ($s -gt 1.0) { 0.7 } else { 0.0 })   # the break, in steps
      $t -ge $foot -and $t -le 17.0 -and [Math]::Abs($s) -le $w }
    AFill $g 0 0 15 16 { param($px, $py) CsIn $px $py } { param($x, $y, $d, $sd)
      if ($d -eq 1) { return ASide $sd 'bn' }; $q = CsTS ($x + 0.5) ($y + 0.5)
      if ($q[1] -lt -0.3) { return '!hn' }; if ($q[0] -lt 5) { return '!bnD' }; return '!bn' }
    # the rune: a spark of light with a white heart, two thirds of the way up the ridge
    foreach ($q in @(@(8, 5), @(7, 6), @(9, 6), @(8, 7))) { WP $g $q[0] $q[1] '!gl' }
    WP $g 8 6 '!glH'
    # the crack from the break up into it, zigzagging along the ridge
    foreach ($q in @(@(2, 13), @(3, 12), @(3, 11), @(4, 10), @(5, 9), @(6, 8), @(7, 7))) { WP $g $q[0] $q[1] '!gl' }
    # a glint running up the ridge to the point (gone on the last frame)
    if ($f -lt 3) { $gt = @(@(9, 4), @(10, 3), @(11, 2))[$f]; WP $g $gt[0] $gt[1] '!glH' }
    # motes falling off the break as it floats
    $mt = @(@(@(2, 15), @(4, 16)), @(@(3, 16), @(1, 15)), @(@(2, 16), @(5, 15)), @(@(1, 16), @(4, 15)))[$f]
    foreach ($q in $mt) { WP $g $q[0] $q[1] '!gl' }
  } }

# =================================================================================================
# THE SUMMONER (the Necromancer's three pieces wait for their subclass, D-061)
# -------------------------------------------------------------------------------------------------
# The beast (the Beast Tamer's Ferocity and Primal Form): ivory, leather, fur, carved wood, amber eyes.

# ALPHA'S FANG (Ferocity builds faster; the pack hits harder): a great curved fang on a leather cord,
# an amber bead at its root; a gleam runs down it.
$items += @{ n='AlphasFang'; W=12; H=16; t=8; dark='140C06'; glow=@('wh', 'am')
  pal=@{ cd='7A4A28'; fg='E8DCC0'; rt='9A7A58'; am='F0A030'; wh='FFFFFF' }
  fr=@{ am=@('E09028', 'F0A030', 'FFC860', 'F0A030') }
  d={ param($g, $f)
    WP $g 2 0 '!cdL'; WP $g 3 1 '!cd'; WP $g 4 2 '!cd'; WP $g 9 0 '!cdD'; WP $g 8 1 '!cdD'; WP $g 7 2 '!cdD'          # the cord
    WB $g 5 3 6 4 '!am'                                                                                                # the bead
    AFill $g 0 5 12 11 { param($px, $py) $c = 6.5 - 0.035 * $py * $py; [Math]::Abs($px - $c) -le 2.7 * (1 - $py / 11.5) } { param($x, $y, $d, $s)
      if ($y -le 1) { if ($s -gt 0) { return '!rtD' }; return '!rt' }                                                   # the root
      if ($d -eq 1) { return ASide $s 'fg' }; $c = 6.5 - 0.035 * ($y + 0.5) * ($y + 0.5); if ($x + 0.5 -lt $c) { return '!fgL' }; return '!fg' }
    $gy = @(2, 5, 8, 99)[$f]; if ($gy -lt 99) { $gx = [int][Math]::Floor(6.5 - 0.035 * ($gy + 0.5) * ($gy + 0.5) - 0.6); WP $g $gx (5 + $gy) '!wh' }   # the gleam
  } }

# BEASTLORD'S COLLAR (the Fang on a collar; the creatures' life grows): a studded leather collar, a
# brass buckle, a steel ring at its front and the Fang hanging from it, swinging.
$items += @{ n='BeastlordsCollar'; W=16; H=14; t=8; dark='140C06'; glow=@()
  pal=@{ lt='8A4E2A'; st='B8C0C8'; br='D0A048'; fg='E8DCC0' }
  d={ param($g, $f)
    AEllRing $g 8 5.0 7.8 4.6 5.6 2.6 { param($dx, $dy) if ($dy -lt -0.5) { '!ltD' } elseif ($dy -gt 2.6) { '!ltD' } elseif ($dx -lt -3) { '!ltL' } else { '!lt' } }   # the collar
    foreach ($a in 0.45, 1.0, 2.15, 2.7) { $p = MAt 8 5.0 6.6 $a; WP $g $p[0] ([int][Math]::Floor(5.0 + 3.7 * [Math]::Sin($a))) '!stL' }   # the studs
    WB $g 0 4 1 4 '!brL'; WB $g 0 5 1 5 '!br'; WB $g 0 6 1 6 '!brD'                                                    # the buckle
    WP $g 7 10 '!st'; WP $g 8 10 '!stD'                                                                                # the ring
    $sx = @(0, 1, 0, -1)[$f]
    WP $g (7 + [Math]::Min(0, $sx)) 11 '!fgL'; WP $g (8 + [Math]::Max(0, $sx)) 11 '!fg'; WP $g (7 + $sx) 12 '!fgL'; WP $g (8 + $sx) 12 '!fgD'; WP $g (7 + $sx) 13 '!fg'   # the Fang
  } }

# PRIMAL TOTEM (the Fang carved into a totem; Primal Form lasts longer): a beast's head carved in wood
# on its pole, horns of bone, jade paint on its cheeks -- its amber eyes flaring.
$items += @{ n='PrimalTotem'; W=12; H=17; t=8; dark='140A06'; glow=@('ey', 'eyH')
  pal=@{ wd='9A6438'; bn='E0D4B8'; jd='4AB088'; ey='F0A030'; eyH='FFF0A0' }
  fr=@{ ey=@('C07820', 'F0A030', 'FFC050', 'F0A030') }
  d={ param($g, $f)
    for ($y = 13; $y -le 16; $y++) { WP $g 5 $y '!wdL'; WP $g 6 $y '!wdD' }                                           # the pole
    WP $g 0 0 '!bnL'; WP $g 0 1 '!bn'; WP $g 1 2 '!bn'; WP $g 2 2 '!bnD'; WP $g 11 0 '!bn'; WP $g 11 1 '!bnD'; WP $g 10 2 '!bnD'; WP $g 9 2 '!bnD'   # the horns
    AFill $g 1 3 10 10 { param($px, $py) -not (($px -lt 1 -or $px -gt 9) -and ($py -lt 1 -or $py -gt 8)) } { param($x, $y, $d, $s)
      if ($d -eq 1) { return ASide $s 'wd' }; if ($y -eq 2) { return '!wdD' }                                         # the brow
      if ($y -eq 7 -and $x -ge 3 -and $x -le 6) { return '!wdD' }                                                       # the mouth
      if ($x -ge 4 -and $x -le 5 -and $y -ge 4 -and $y -le 6) { return '!wdL' }                                         # the snout
      if ($x -le 2) { return '!wdL' }; return '!wd' }
    WP $g 2 8 '!jd'; WP $g 9 8 '!jdD'; WP $g 2 9 '!jdD'; WP $g 9 9 '!jdD'                                             # the paint
    WP $g 4 10 '!bn'; WP $g 7 10 '!bn'                                                                                 # its fangs
    $e = $(if ($f -eq 2) { '!eyH' } else { '!ey' }); WP $g 3 6 $e; WP $g 4 6 '!ey'; WP $g 7 6 '!ey'; WP $g 8 6 $e      # the eyes
    if ($f -eq 2) { WP $g 2 5 '!ey'; WP $g 9 5 '!ey' }
  } }

# WILDHEART MANTLE (the Collar and the Totem worn as one): a hunter's cloak of deep green, open down
# the front on its dark lining, a thick collar of tawny fur at the shoulders and a gold beast's head
# for a clasp, amber-eyed; its hem sways.
$items += @{ n='WildheartMantle'; W=16; H=15; t=8; dark='0C0A06'; glow=@('ey')
  pal=@{ cl='3A6A3A'; ln='2A1A14'; fu='B08850'; gd='D8A848'; ey='FFB040' }
  fr=@{ ey=@('E09028', 'FFB040', 'FFD070', 'FFB040') }
  d={ param($g, $f)
    for ($y = 4; $y -le 14; $y++) { $hw = 3.4 + ($y - 4) * 0.45
      for ($x = 0; $x -lt 16; $x++) { $o = $x + 0.5 - 8; if ([Math]::Abs($o) -gt $hw) { continue }
        $hem = 13 + [int][Math]::Round(0.6 * [Math]::Sin($x * 1.1 - $f * [Math]::PI / 2)); if ($y -gt $hem) { continue }
        if ([Math]::Abs($o) -lt ($y - 8) * 0.45) { WP $g $x $y '!ln'; continue }                                      # the opening, on the lining
        $k = $(if ($y -eq $hem) { '!clD' } elseif ([Math]::Abs($o) -gt $hw - 1) { $(if ($o -lt 0) { '!clL' } else { '!clD' }) } elseif ((($x + 1) % 3) -eq 0) { '!clD' } elseif ($o -lt 0) { '!clL' } else { '!cl' })
        WP $g $x $y $k } }                                                                                             # the cloak and its folds
    AEllRing $g 8 3.2 7.2 2.6 0 0 { param($dx, $dy) if ($dy -gt 1.6 -and ([int][Math]::Floor($dx + 8) % 2) -eq 0) { '' } elseif ($dy -lt -0.8) { '!fuL' } elseif ($dx -gt 3) { '!fuD' } else { '!fu' } }   # the fur collar, tufted
    WP $g 7 2 '!gdL'; WP $g 8 2 '!gd'; WP $g 6 3 '!gdL'; WP $g 9 3 '!gdD'; WP $g 7 4 '!gdD'; WP $g 8 4 '!gdD'          # the clasp
    WP $g 7 3 '!ey'; WP $g 8 3 '!ey'
  } }
# COVENANT OF THE WILD (the whole beast family and the Eternal Crown): an antlered beast's skull, a
# jade stone set in its brow, amber light kindling in its sockets.
$items += @{ n='WildCovenant'; W=16; H=16; t=8; dark='100A06'; glow=@('ey', 'jdH')
  pal=@{ bn='D8CCB0'; an='A88A60'; so='2A1E18'; jd='3AA078'; jdH='C0FFE0'; ey='F0A030' }
  fr=@{ ey=@('804010', 'C07020', 'F0A030', 'FFD060') }
  d={ param($g, $f)
    foreach ($q in @(@(5, 4), @(4, 3), @(3, 3), @(2, 2), @(1, 1), @(0, 0), @(4, 2), @(4, 1), @(5, 0), @(2, 1), @(2, 0), @(1, 3), @(0, 3))) { WP $g $q[0] $q[1] '!anL'; WP $g (15 - $q[0]) $q[1] '!an' }   # the antlers: a beam and its tines
    AFill $g 0 0 16 16 { param($px, $py) $cr = (($px - 8) / 4.6) * (($px - 8) / 4.6) + (($py - 8) / 3.4) * (($py - 8) / 3.4) -le 1; $sn = $py -ge 9 -and $py -le 15.6 -and [Math]::Abs($px - 8) -le 3.0 - ($py - 9) * 0.25; $cr -or $sn } { param($x, $y, $d, $s)
      if ($d -eq 1) { return ASide $s 'bn' }; if ($x -le 6 -and $y -le 8) { return '!bnL' }; if ($y -ge 13) { return '!bnD' }; return '!bn' }
    WP $g 5 8 '!so'; WP $g 6 8 '!so'; WP $g 9 8 '!so'; WP $g 10 8 '!so'; WP $g 5 9 '!so'; WP $g 10 9 '!so'             # the sockets
    WP $g 6 9 '!ey'; WP $g 9 9 '!ey'                                                                                   # their light
    WP $g 7 13 '!so'; WP $g 8 13 '!so'                                                                                 # the nose
    WP $g 7 5 '!jdL'; WP $g 8 5 $(if ($f -eq 3) { '!jdH' } else { '!jd' }); WP $g 7 6 '!jd'; WP $g 8 6 '!jdD'          # the stone
  } }

# -------------------------------------------------------------------------------------------------
# The host (the Advanced Summoner's Command and Ascension): gold, royal blue, war red, amber.

# COMMANDER'S SIGIL (Command builds faster): a gold-rimmed shield of royal blue, three chevrons of
# rank lighting one by one from the bottom up, then all three.
$items += @{ n='CommandersSigil'; W=14; H=15; t=8; dark='0C0A18'; glow=@('chH')
  pal=@{ gd='D8A848'; bl='2A3A8A'; ch='C88A30'; chH='FFD670' }
  d={ param($g, $f)
    AFill $g 0 0 14 15 { param($px, $py) $hw = $(if ($py -lt 7) { 6.9 } else { 6.9 * [Math]::Sqrt([Math]::Max(0.0, 1 - (($py - 7) / 8.0) * (($py - 7) / 8.0))) }); [Math]::Abs($px - 7) -le $hw } { param($x, $y, $d, $s)
      if ($d -eq 1) { return ASide $s 'gd' }; if ($x -le 3 -or $y -le 2) { return '!blL' }; return '!bl' }
    for ($i = 0; $i -lt 3; $i++) { $yb = 12 - $i * 3; $k = $(if ($i -eq $f -or $f -eq 3) { '!chH' } else { '!chD' })
      for ($x = 3; $x -le 10; $x++) { $dd = [Math]::Abs($x + 0.5 - 7); WP $g $x ($yb - [int][Math]::Floor((3.5 - $dd) * 0.7)) $k } }   # the chevrons
  } }

# LEGION STANDARD (the Sigil raised on a standard; Ascension comes sooner): a royal blue banner on a
# crossbar, gold-trimmed, the Sigil's chevron on it; it waves.
$items += @{ n='LegionStandard'; W=14; H=17; t=8; dark='0C0A14'; glow=@()
  pal=@{ wd='8A5A34'; gd='D8A848'; cl='2A3A8A'; ch='FFC860' }
  d={ param($g, $f)
    WP $g 2 0 '!gdL'; WB $g 1 1 3 1 '!gd'; WP $g 2 2 '!gdD'                                                            # the finial
    for ($y = 3; $y -le 16; $y++) { WP $g 2 $y '!wdL'; WP $g 3 $y '!wdD' }                                            # the pole
    WB $g 4 3 12 3 '!wd'; WP $g 13 3 '!gd'                                                                             # the crossbar
    for ($x = 4; $x -le 12; $x++) { $ph = ($x - 4) * 0.9 - $f * [Math]::PI / 2; $bot = 12 + [int][Math]::Round([Math]::Sin($ph)); if ($x -eq 8) { $bot -= 2 } elseif ($x -eq 7 -or $x -eq 9) { $bot -= 1 }
      $tone = $(if ([Math]::Cos($ph) -gt 0.3) { '!clL' } elseif ([Math]::Cos($ph) -lt -0.3) { '!clD' } else { '!cl' })
      for ($y = 4; $y -lt $bot; $y++) { WP $g $x $y $tone }; WP $g $x $bot '!gd' }                                    # the banner and its trim
    WP $g 7 8 '!ch'; WP $g 8 7 '!ch'; WP $g 9 8 '!ch'; WP $g 6 9 '!chD'; WP $g 10 9 '!chD'                             # the chevron
  } }

# HERALD'S HORN (OverclockGovernor: the Sigil hung on a horn; echoes answer the call): a curved horn of
# gold, a silver mouthpiece, the Sigil hanging from it -- and its call going out in rings.
$items += @{ n='OverclockGovernor'; W=16; H=14; t=7; dark='100C08'; glow=@('sw')
  pal=@{ gd='D8A848'; sv='C8D0E0'; bo='2A1A10'; bl='2A3A8A'; sw='FFE8A0' }
  d={ param($g, $f)
    for ($i = 0; $i -le 24; $i++) { $t = $i / 24.0; $u = 1 - $t
      $cx = $u * $u * 1.5 + 2 * $u * $t * 4.5 + $t * $t * 10.0; $cy = $u * $u * 2.0 + 2 * $u * $t * 13.0 + $t * $t * 6.0; $rr = 0.75 + 1.05 * [Math]::Pow($t, 1.5)
      $mk = $(if ($t -lt 0.12) { 'sv' } else { 'gd' })
      WC $g $cx $cy 0 $rr { param($dx, $dy, $r) if ($dx + $dy -lt -0.4 * $rr) { '!' + $mk + 'L' } elseif ($dx + $dy -gt 0.4 * $rr) { '!' + $mk + 'D' } else { '!' + $mk } } }   # the tube
    WC $g 10.5 5.6 0 2.6 { param($dx, $dy, $r) if ($r -lt 1.5 -and $dx - $dy -gt -1) { '!bo' } elseif ($dx + $dy -lt 0) { '!gdL' } else { '!gdD' } }   # the bell
    WP $g 6 10 '!svD'; WP $g 5 11 '!gdL'; WP $g 6 11 '!gd'; WP $g 7 11 '!gdD'; WP $g 5 12 '!gd'; WP $g 6 12 '!bl'; WP $g 7 12 '!gdD'; WP $g 6 13 '!gdD'   # the Sigil hanging
    $rings = @(@(), @(3.2), @(3.2, 4.6), @(4.6))[$f]
    foreach ($ra in $rings) { MArc $g 10.5 5.6 $ra ($ra + 0.9) (-1.4) (0.2) { param($dx, $dy, $r) if (10.5 + $dx -gt 15.5 -or 5.6 + $dy -lt 0) { '' } else { '!sw' } } }   # the call
  } }

# WARLORD'S BANNER (the Standard and the Horn raised together): a great war banner of red, its two
# tails cut and trimmed in gold, three chevrons on it, the Horn hung from the crossbar; it waves.
$items += @{ n='WarlordsBanner'; W=16; H=17; t=8; dark='120808'; glow=@()
  pal=@{ wd='8A5A34'; gd='D8A848'; cl='9A2A2A'; ch='FFC860' }
  d={ param($g, $f)
    WP $g 1 0 '!gdL'; WB $g 0 1 2 1 '!gd'; WP $g 1 2 '!gdD'                                                            # the finial
    for ($y = 3; $y -le 16; $y++) { WP $g 1 $y '!wdL'; WP $g 2 $y '!wdD' }                                            # the pole
    WB $g 3 3 14 3 '!wd'; WP $g 15 3 '!gd'                                                                             # the crossbar
    for ($x = 3; $x -le 12; $x++) { $ph = ($x - 3) * 0.8 - $f * [Math]::PI / 2; $bot = 14 + [int][Math]::Round([Math]::Sin($ph)); if ($x -ge 7 -and $x -le 8) { $bot -= 3 } elseif ($x -eq 6 -or $x -eq 9) { $bot -= 1 }
      $tone = $(if ([Math]::Cos($ph) -gt 0.3) { '!clL' } elseif ([Math]::Cos($ph) -lt -0.3) { '!clD' } else { '!cl' })
      for ($y = 4; $y -lt $bot; $y++) { WP $g $x $y $tone }; WP $g $x $bot '!gd' }                                    # the banner and its two tails
    foreach ($yb in 7, 9, 11) { WP $g 6 $yb '!ch'; WP $g 7 ($yb - 1) '!ch'; WP $g 8 ($yb - 1) '!ch'; WP $g 9 $yb '!ch' }   # three chevrons
    WP $g 14 4 '!wdD'; WP $g 14 5 '!gdL'; WP $g 13 6 '!gd'; WP $g 14 6 '!gd'; WP $g 15 6 '!gdD'; WP $g 14 7 '!gdD'; WP $g 15 5 '!gd'   # the Horn hung there
  } }

# COVENANT OF THE HOST (the whole host family and the Eternal Crown): a gold halo over white wings and
# an amber heart -- and the halo's echoes rising off it, one after another.
$items += @{ n='HostCovenant'; W=16; H=15; t=8; dark='0C0A14'; glow=@('hl', 'ec', 'am')
  pal=@{ hl='FFE8A0'; wg='E8E4F0'; am='F0A030'; ec='FFE0A0' }
  fr=@{ am=@('E09028', 'F0A030', 'FFC860', 'F0A030') }
  d={ param($g, $f)
    $ecr = @(5.4, 6.4, 7.4, 0)[$f]; if ($ecr -gt 0) { AEllRing $g 8 3.4 $ecr ($ecr * 0.42) ($ecr - 1) ($ecr * 0.42 - 0.6) { param($dx, $dy) if ($dy -lt 0) { '!ec' } } }   # the echo
    $wing = { param($px, $py) $o = [Math]::Abs($px - 8); if ($o -lt 0.6 -or $o -gt 7.9) { return $false }; $yt = 6.4 - ($o - 0.6) * 0.5; $yb = 8.0 + ($o - 0.6) * 0.75 + $(if ([int][Math]::Floor($o) % 2) { 0.8 } else { 0 }); ($py -ge $yt) -and ($py -le $yb) }
    AFill $g 0 0 16 15 $wing { param($x, $y, $d, $s) $o = [Math]::Abs($x + 0.5 - 8)
      if ($d -eq 1) { return ASide $s 'wg' }; if (([int][Math]::Floor($o) % 2) -eq 0 -and $y -ge 8) { return '!wgD' }; return '!wg' }   # the wings
    AEllRing $g 8 3.4 4.6 1.9 3.0 0.7 { param($dx, $dy) if ($dy -lt 0) { '!hlD' } else { '!hl' } }                    # the halo
    WC $g 8 8.6 0 1.9 { param($dx, $dy, $r) if ($r -lt 0.8) { '!amL' } else { '!am' } }                                # the heart
  } }

# -------------------------------------------------------------------------------------------------
# The machine (the Tech Summoner's scrap, suit, plates and turrets): steel, copper, cyan energy.

# CAPACITOR BANK (more scrap from kills; the suit charges faster): three copper-wound cells on a steel
# plate, their windows filling with charge in turn, a spark jumping between them.
$items += @{ n='CapacitorBank'; W=14; H=14; t=6; dark='0A0C10'; glow=@('en', 'enH', 'sp')
  pal=@{ st='9AA4B0'; cu='B86A3A'; wn='1A2A30'; en='3AC8E0'; enH='C0FFFF'; sp='FFFFFF' }
  d={ param($g, $f)
    $lv = @(@(2, 4, 6, 7), @(1, 3, 5, 7), @(3, 5, 7, 2))
    for ($i = 0; $i -lt 3; $i++) { $x0 = $i * 5
      WP $g ($x0 + 1) 1 '!stL'; WP $g ($x0 + 2) 1 '!st'; WB $g $x0 2 ($x0 + 3) 2 '!st'                                # the cap
      for ($y = 3; $y -le 11; $y++) { WP $g $x0 $y '!cuL'; WP $g ($x0 + 3) $y '!cuD'; WP $g ($x0 + 1) $y '!cu'; WP $g ($x0 + 2) $y '!cuD' }   # the body
      $fill = $lv[$i][$f]; for ($y = 4; $y -le 10; $y++) { $k = $(if ($y -gt 10 - $fill) { $(if ($y -eq 11 - $fill) { '!enH' } else { '!en' }) } else { '!wn' }); WP $g ($x0 + 1) $y $k; WP $g ($x0 + 2) $y $k } }   # the window
    WB $g 0 12 13 12 '!stL'; WB $g 0 13 13 13 '!stD'                                                                   # the plate
    if ($f -eq 1) { WP $g 4 1 '!sp' }; if ($f -eq 3) { WP $g 9 1 '!sp' }                                              # a spark
  } }

# FUSION CAPACITOR (the Bank fused into one core; the suit's charge holds): a steel capsule, a glass
# chamber in it and a fusion core pulsing there, copper coils at both ends.
$items += @{ n='FusionCapacitor'; W=13; H=16; t=6; dark='0A0C10'; glow=@('co', 'coH')
  pal=@{ st='9AA4B0'; cu='B86A3A'; gl='1E3A44'; co='3AC8E0'; coH='E0FFFF' }
  d={ param($g, $f)
    WB $g 3 0 9 0 '!stL'; WB $g 2 1 10 2 '!st'; WB $g 3 13 9 13 '!st'; WB $g 2 14 10 14 '!stD'; WB $g 3 15 9 15 '!stD'   # the caps
    WB $g 2 3 10 3 '!cuL'; WB $g 2 12 10 12 '!cuD'                                                                     # the coils
    for ($y = 4; $y -le 11; $y++) { WP $g 1 $y '!stL'; WP $g 11 $y '!stD'; for ($x = 2; $x -le 10; $x++) { WP $g $x $y $(if ($x -eq 2) { '!glL' } else { '!gl' }) } }   # the chamber
    $rr = @(2.0, 2.6, 3.1, 2.6)[$f]
    WC $g 6.5 8 0 $rr { param($dx, $dy, $r) if ($r -lt 1.1) { '!coH' } elseif ($r -gt $rr - 0.7) { '!coD' } else { '!co' } }   # the core
  } }

# REACTIVE PLATING (the Bank wired into a plate; the plates answer a blow): a hexagonal steel plate,
# bevelled, a cyan node at its heart -- and a ripple of energy running out across it.
$items += @{ n='ReactivePlating'; W=15; H=15; t=7; dark='0A0C10'; glow=@('en', 'rp')
  pal=@{ st='8A94A0'; en='3AC8E0'; rp='9AF0FF' }
  fr=@{ rp=@('C0FFFF', '9AF0FF', '5AD0E8', '3A90A8') }
  d={ param($g, $f)
    AFill $g 0 0 15 15 { param($px, $py) $dx = [Math]::Abs($px - 7.5); $dy = [Math]::Abs($py - 7.5); ($dx -le 6.6) -and ($dx * 0.5 + $dy * 0.866 -le 6.5) } { param($x, $y, $d, $s)
      if ($d -le 2) { if ($s -lt 0) { return '!stL' }; if ($s -gt 0) { return '!stD' }; return '!st' }; return '!st' }   # the plate
    $rr = @(1.6, 2.8, 4.0, 5.0)[$f]
    WC $g 7.5 7.5 ($rr - 0.6) ($rr + 0.4) { param($dx, $dy, $r) $ax = [Math]::Abs($dx); $ay = [Math]::Abs($dy); if (($ax -le 4.6) -and ($ax * 0.5 + $ay * 0.866 -le 4.5)) { '!rp' } }   # the ripple
    WB $g 7 7 7 7 '!en'; WP $g 6 7 '!enD'; WP $g 8 7 '!enD'; WP $g 7 6 '!enD'; WP $g 7 8 '!enD'                        # the node
  } }

# ASSEMBLY CORE (the Capacitor and the Plating built into one core; the turrets assemble faster): a
# steel gear turning round a cyan hexagonal core.
$items += @{ n='AssemblyCore'; W=16; H=16; t=6; dark='0A0C10'; glow=@('co', 'coH')
  pal=@{ st='9AA4B0'; co='3AC8E0'; coH='E0FFFF' }
  d={ param($g, $f)
    $off = $f * [Math]::PI / 16
    WC $g 8 8 0 7.8 { param($dx, $dy, $r) $an = [Math]::Atan2($dy, $dx) + $off; $ph = (($an % (2 * [Math]::PI / 8)) + 2 * [Math]::PI / 8) % (2 * [Math]::PI / 8)
      if ($r -gt 6.2 -and $ph -gt [Math]::PI / 8) { return '' }                                                           # between the teeth
      if ($r -lt 3.4) { $ax = [Math]::Abs($dx); $ay = [Math]::Abs($dy); if (($ax -le 2.9) -and ($ax * 0.5 + $ay * 0.866 -le 2.8)) { if ($r -lt 1.2) { return '!coH' }; return '!co' }; return '!stD' }   # the core
      if ($r -lt 4.3) { return '!stD' }
      if ($dx + $dy -lt -2) { return '!stL' }; if ($dx + $dy -gt 2) { return '!stD' }; return '!st' }
    foreach ($a in 0, 1, 2, 3, 4, 5) { $p = MAt 8 8 5.3 ($a * [Math]::PI / 3 + $off); WP $g $p[0] $p[1] '!stD' }        # its bolt holes
  } }

# COVENANT OF THE MACHINE (the whole machine family and the Eternal Crown): a great cog ring riveted
# in gold, a cyan core held in its heart and two drones orbiting it.
$items += @{ n='MachineCovenant'; W=16; H=16; t=7; dark='0A0C10'; glow=@('co', 'coH', 'ey')
  pal=@{ st='8A94A0'; gd='D8A848'; co='3AC8E0'; coH='E0FFFF'; dr='C0C8D0'; ey='3AE8FF' }
  d={ param($g, $f)
    WC $g 8 8 5.0 7.8 { param($dx, $dy, $r) $an = [Math]::Atan2($dy, $dx); $ph = (($an % (2 * [Math]::PI / 10)) + 2 * [Math]::PI / 10) % (2 * [Math]::PI / 10)
      if ($r -gt 6.7 -and $ph -gt [Math]::PI / 10) { return '' }
      if ($dx + $dy -lt -2) { return '!stL' }; if ($dx + $dy -gt 2) { return '!stD' }; return '!st' }                 # the cog ring
    foreach ($a in 0, 1, 2, 3) { $p = MAt 8 8 5.8 ($a * [Math]::PI / 2 + [Math]::PI / 4); WP $g $p[0] $p[1] '!gdL' }   # gold rivets
    WC $g 8 8 0 1.8 { param($dx, $dy, $r) if ($r -lt 0.8) { '!coH' } else { '!co' } }                                  # the core
    for ($i = 0; $i -lt 2; $i++) { $p = MAt 8 8 3.4 ($f * [Math]::PI / 4 + $i * [Math]::PI)
      WP $g ($p[0] - 1) ($p[1] - 1) '!drL'; WP $g $p[0] ($p[1] - 1) '!dr'; WP $g ($p[0] - 1) $p[1] '!ey'; WP $g $p[0] $p[1] '!drD' }   # the drones
  } }

# -------------------------------------------------------------------------------------------------
# The capstone and the soul.

# ETERNAL CROWN (the Summoner's capstone: every Summoner mechanic at once): a gold crown, pearls on
# its three points and three stones on its band -- the beast's jade, the host's amber, the machine's
# cyan -- lighting in turn, then all.
$items += @{ n='EternalCrown'; W=16; H=13; t=8; dark='100C08'; glow=@('g1', 'g2', 'g3')
  pal=@{ gd='D8A848'; pr='F0ECE0'; g1='5AE0A0'; g2='FFC040'; g3='5AE8FF'; h1='2A7A58'; h2='9A6A20'; h3='2A7A8A' }
  d={ param($g, $f)
    foreach ($sp in @(@(2.5, 3), @(7.5, 0.6), @(12.5, 3), @(5.0, 6), @(10.0, 6))) { for ($y = [int][Math]::Ceiling($sp[1]); $y -le 7; $y++) { $hw = ($y - $sp[1]) * 0.45 + 0.5
      for ($x = [int][Math]::Floor($sp[0] - $hw); $x -le [int][Math]::Ceiling($sp[0] + $hw) - 1; $x++) { WP $g $x $y $(if ($x + 0.5 -lt $sp[0]) { '!gdL' } else { '!gd' }) } } }   # the points
    WB $g 1 8 14 8 '!gdL'; WB $g 1 9 14 10 '!gd'; WB $g 1 11 14 11 '!gdD'; WB $g 2 12 13 12 '!gdD'                      # the band
    WP $g 2 2 '!pr'; WP $g 7 0 '!pr'; WP $g 12 2 '!pr'                                                                 # the pearls
    $st = @(@(2, 'g1', 'h1'), @(7, 'g2', 'h2'), @(12, 'g3', 'h3'))
    for ($i = 0; $i -lt 3; $i++) { $q = $st[$i]; $k = $(if ($i -eq $f -or $f -eq 3) { '!' + $q[1] } else { '!' + $q[2] }); WB $g $q[0] 9 ($q[0] + 1) 10 $k }   # the three stones
  } }

# SOUL OF THE PACK (+summon damage and minion slots, for any Summoner): a paw print of stone, cracked
# through its pad -- the Summoner's soul burning amber in the crack and flickering up between the toes.
$items += @{ n='SoulOfThePack'; W=14; H=16; t=7; dark='0C0A08'; glow=@('sl', 'slH')
  pal=@{ sn='A09080'; sl='FFB040'; slH='FFFFFF' }
  fr=@{ sl=@('FFB040', 'FFD670', 'E09028', 'FFC860') }
  d={ param($g, $f)
    AFill $g 0 0 14 16 { param($px, $py) $pad = (($px - 7) / 4.8) * (($px - 7) / 4.8) + (($py - 12.2) / 3.4) * (($py - 12.2) / 3.4) -le 1
      $toe = $false; foreach ($t in @(@(1.8, 6.4), @(5.2, 3.4), @(8.8, 3.4), @(12.2, 6.4))) { if ((($px - $t[0]) * ($px - $t[0]) + ($py - $t[1]) * ($py - $t[1]) * 0.7) -le 3.4) { $toe = $true } }
      $pad -or $toe } { param($x, $y, $d, $s)
      if ($d -eq 1) { return ASide $s 'sn' }; if ($x -le 4 -and $y -le 11) { return '!snL' }; return '!sn' }
    foreach ($q in @(@(7, 10), @(6, 11), @(7, 12), @(7, 13), @(6, 14))) { WP $g $q[0] $q[1] '!sl' }; WP $g 7 12 '!slH' # the crack
    $fl = @(@(@(7, 9), @(7, 8)), @(@(7, 9), @(6, 8), @(7, 7)), @(@(7, 9), @(7, 8)), @(@(7, 9), @(7, 8), @(7, 7), @(6, 6)))[$f]
    foreach ($q in $fl) { WP $g $q[0] $q[1] '!sl' }
  } }

# WHIPCLAW (Prototype-01's Summoner form drops it, D-070; for any Summoner: when you are hit, your
# summons deal 50% more for 3 seconds): the hook at the end of the Vessel of the Whip's chain -- a
# claw of bone rising out of a metal ring, curling over the top and hooking back down to its point,
# a spur on its back and a barb inside the point, a violet crack along it. A light runs up the
# crack and the point glints. (First drawing, 2026-12-19: the claw's foot hid the ring, which read
# as a dark foot, and a hanging link read as a smudge; the claw now starts higher and the ring
# shows its hole.)
$items += @{ n='Whipclaw'; W=14; H=16; t=8; dark='0C0814'; glow=@('gl', 'glH')
  pal=@{ bn='B0A2C0'; mt='7A7490'; gl='9B43EF'; glH='F0D8FF' }
  fr=@{ gl=@('9B43EF', 'B866FF', '8236D0', 'C27AFF') }
  d={ param($g, $f)
    # the ring the chain is tied to, its hole clear
    WC $g 4.4 13.0 1.1 2.3 { param($dx, $dy, $r) if ($dx + $dy -lt -0.6) { '!mtL' } elseif ($dx + $dy -gt 0.6) { '!mtD' } else { '!mt' } }
    # the claw: an arc round (7.2, 8.6) from the lower left (150 deg) over the top to the right
    # (335 deg), thick at the ring and thinning to the point, which hooks down; the spur and the barb
    $hk = { param($px, $py)
      $dx = $px - 7.2; $dy = $py - 8.6; $r = [Math]::Sqrt($dx * $dx + $dy * $dy)
      $t = ([Math]::Atan2($dy, $dx) * 180 / [Math]::PI + 360) % 360; if ($t -lt 150) { $t += 360 }
      if ($t -gt 335) { return @{ in = $false } }
      $s = ($t - 150) / 185.0; $w = 3.0 * [Math]::Pow(1 - $s, 0.8) + 0.6
      $in = [Math]::Abs($r - 4.6) -le $w / 2
      if (-not $in -and [Math]::Abs($t - 220) -le 11) { $in = $r -le 4.6 + $w / 2 + 2.2 * (1 - [Math]::Abs($t - 220) / 11) }   # the spur
      if (-not $in -and [Math]::Abs($t - 305) -le 10) { $in = $r -ge 4.6 - $w / 2 - 1.8 * (1 - [Math]::Abs($t - 305) / 10) -and $r -le 4.6 }   # the barb
      return @{ in = $in; r = $r; s = $s } }
    $run = @(0.18, 0.34, 0.5, 0.66)[$f]
    AFill $g 0 0 14 16 { param($px, $py) (& $hk $px $py).in } { param($x, $y, $d, $sd)
      $q = & $hk ($x + 0.5) ($y + 0.5)
      if ($d -eq 1) { return ASide $sd 'bn' }
      if ([Math]::Abs($q.r - 4.6) -lt 0.6 -and $q.s -ge 0.04 -and $q.s -le 0.74) { if ([Math]::Abs($q.s - $run) -lt 0.07) { return '!glH' }; return '!gl' }   # the crack
      if ($q.r -gt 4.6) { return '!bnL' }; return '!bn' }
    # the point glints
    if ($f -eq 3) { WP $g 11 7 '!glH' }
  } }

# =================================================================================================
$Only = $env:ETERNIA_ONLY
$lightK = 0.62; $rimK = @(0.76, 0.76); $mergeT = 10   # stronger than the weapons' 0.50: vanilla's accessories are small and bright (Shark Tooth Necklace contrast 0.89)
$made = @()
foreach ($s in $items) {
  if ($Only -and -not (($Only -split ',') -contains $s.n)) { continue }
  $target = @(Get-ChildItem $accDir -Recurse -Filter ($s.n + '.png'))
  # A new piece (its class just written next to it) gets its first PNG here, beside its class.
  if ($target.Count -eq 0 -and (Test-Path (Join-Path $accDir ($s.n + '.cs')))) { $target = @(New-Object System.IO.FileInfo (Join-Path $accDir ($s.n + '.png'))) }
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
