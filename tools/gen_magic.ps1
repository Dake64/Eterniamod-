$ErrorActionPreference = "Stop"

# tools/gen_magic.ps1 -- every magic weapon, one by one (D-060): the Cursed Mage's 13, the Infinity
# Mage's 8 and the Apprentice Wand, the Elementalist's 16, and the Mage ore ladder's two sceptres.
#
# Until 2026-12-12 gen_items.ps1 drew them from five templates: a 1-pixel stick with a dot, or an
# upright book with a symbol, recoloured. Now each is drawn from its name and what it does, the way
# vanilla draws its own:
#   * STAVES, SCEPTRES AND WANDS lie on the diagonal, butt bottom-left, head top-right (the Mage
#     bases set Item.staff, so the game turns them 45 degrees to aim). The shaft is two pixels on
#     the 45-degree line, its upper-left pixel lit and its lower-right one shaded (MShaft). Vanilla
#     1.4.4.9 (art px): wands 13x14 (Wand of Sparking), sceptres 15x15 (Bat Sceptre), staves 20-24
#     (Amethyst 21x20, Spectre 22x24, Shadowbeam 24x24).
#   * TOMES are a closed book seen from above at a slant -- a diamond cover over the page block,
#     the pages showing along the two lower edges (MBook). Vanilla: 14x15 (Water Bolt, Lunar Flare).
#   * ORBS sit in a claw stand (Doom, Storm, Boundless), like vanilla's Nebula Arcanum (17x16).
# Each moves (4 frames, Content/Systems/WeaponAnimationSystem.cs): a spider lowers itself from the
# Initiate's Grimoire, the moon-dark sun's corona turns on the Eclipse Staff, the eye in the Doom
# Orb looks round, sand runs through the Sceptre of the End's hourglass, the Wellspring's cup fills
# and spills, a light runs the Codex of the Infinite's infinity, the phoenix beats its wings, the
# world turns inside the Heart of Gaia...
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_magic.ps1
#   ($env:ETERNIA_ONLY = 'DoomOrb,Loopstaff' draws just those)

. (Join-Path $PSScriptRoot "weapon-kit.ps1")
$repoRoot = Split-Path -Parent $PSScriptRoot
$magic = Join-Path $repoRoot "Content\Items\Weapons\Magic"
$mages = @()

# ---- helpers (art coordinates; WP adds the outline pad). Parameter names carry a prefix because a
# design's scriptblock runs inside them and would see their variables (PowerShell scopes by call).

# A shaft on the 45-degree diagonal from its butt (x0, y0), $len steps up-right, $th 1 or 2 wide:
# the upper-left pixel lit ('mL'), the lower-right one shaded ('mD'); one pixel wide, plain.
function MShaft($g, $msX, $msY, $msLen, $msTh, $msM) {
  for ($msI = 0; $msI -lt $msLen; $msI++) {
    if ($msTh -eq 1) { WP $g ($msX + $msI) ($msY - $msI) ('!' + $msM) }
    else { WP $g ($msX + $msI) ($msY - $msI) ('!' + $msM + 'L'); WP $g ($msX + $msI + 1) ($msY - $msI) ('!' + $msM + 'D') }
  }
}
# A staff: the shaft, with a band of $band at each step in $bands.
function MStaff($g, $mtX, $mtY, $mtLen, $mtM, $mtBand, $mtBands) {
  MShaft $g $mtX $mtY $mtLen 2 $mtM
  foreach ($mtK in $mtBands) { MShaft $g ($mtX + $mtK) ($mtY - $mtK) 1 2 $mtBand }
}
# A diamond round pixel (cx, cy): u = dx - dy runs along the up-right edges, v = dx + dy along the
# down-right ones; inside when |u| <= A and |v| <= B. $fn: a key, or a scriptblock (u, v) -> key.
function MDia($g, $mdCx, $mdCy, $mdA, $mdB, $mdFn) {
  $mdR = $mdA + $mdB
  for ($mdY = -$mdR; $mdY -le $mdR; $mdY++) { for ($mdX = -$mdR; $mdX -le $mdR; $mdX++) {
    $mdU = $mdX - $mdY; $mdV = $mdX + $mdY
    if ([Math]::Abs($mdU) -le $mdA -and [Math]::Abs($mdV) -le $mdB) {
      $mdK = $(if ($mdFn -is [scriptblock]) { [string](& $mdFn $mdU $mdV) } else { $mdFn })
      if ($mdK) { WP $g ($mdCx + $mdX) ($mdCy + $mdY) $mdK }
    }
  } }
}
# A closed tome as vanilla draws one: the diamond cover over the page block (paper, then its
# shadow, showing as two rows along the lower edges) over the back cover. The cover's outer
# lattice line is its trim (one pixel, a 45-degree step like vanilla's): lit on the upper-left
# edge, shaded on the lower-right one. (Two lines of trim left the cover a small diamond in a
# frame, 2026-12-12.)
function MBook($g, $mbCx, $mbCy, $mbA, $mbB, $mbCover, $mbTrim) {
  MDia $g $mbCx ($mbCy + 3) $mbA $mbB ('!' + $mbCover + 'D')
  MDia $g $mbCx ($mbCy + 2) $mbA $mbB '!pgS'
  MDia $g $mbCx ($mbCy + 1) $mbA $mbB '!pg'
  MDia $g $mbCx $mbCy $mbA $mbB { param($u, $v) if ($v -le -$mbB) { '!' + $mbTrim + 'L' } elseif ($v -ge $mbB) { '!' + $mbTrim + 'D' } elseif ([Math]::Abs($u) -ge $mbA) { '!' + $mbTrim } else { '!' + $mbCover } }
}
# A pointed shard (a long rhombus) round (cx, cy) along the 45-degree axis: |u|/A + |v|/B <= 1,
# its upper-left face lit, its lower-right face shaded.
function MShard($g, $msCx, $msCy, $msA, $msB, $msM) {
  MDia $g $msCx $msCy $msA $msB { param($u, $v) if ([Math]::Abs($u) / $msA + [Math]::Abs($v) / $msB -gt 1.0001) { '' } elseif ($v -lt 0) { '!' + $msM + 'L' } elseif ($v -gt 0) { '!' + $msM + 'D' } else { '!' + $msM } }
}
# Claws gripping an orb: one short tine per angle, from radius r0 out to r1.
function MClaws($g, $mwCx, $mwCy, $mwR0, $mwR1, $mwAngles, $mwK) {
  foreach ($mwA in $mwAngles) { $mwP = MAt $mwCx $mwCy $mwR0 $mwA; $mwQ = MAt $mwCx $mwCy $mwR1 $mwA; WL $g $mwP[0] $mwP[1] $mwQ[0] $mwQ[1] $mwK }
}
# A cut gem or a glass ball: a disc lit on its upper-left, shaded round its lower-right rim.
function MGem($g, $mgCx, $mgCy, $mgR, $mgM) {
  WC $g $mgCx $mgCy 0 $mgR { param($dx, $dy, $r) if (($dx + $dy) -gt 0.35 * $mgR -and $r -gt $mgR - 1.1) { '!' + $mgM + 'D' } elseif (($dx + $dy) -lt -0.5 * $mgR) { '!' + $mgM + 'L' } else { '!' + $mgM } }
}
# Rows of characters from (x0, y0); '.' leaves the pixel alone. $map: char -> key (a PowerShell
# hashtable: 'a' and 'A' are one key).
function MStamp($g, $mpX, $mpY, $mpRows, $mpMap) {
  for ($mpR = 0; $mpR -lt $mpRows.Count; $mpR++) { $mpRow = $mpRows[$mpR]; for ($mpC = 0; $mpC -lt $mpRow.Length; $mpC++) { $mpCh = [string]$mpRow[$mpC]; if ($mpCh -ne '.') { WP $g ($mpX + $mpC) ($mpY + $mpR) $mpMap[$mpCh] } } }
}
# The pixel at radius r, angle a (radians; y grows down) from the point (cx, cy).
function MAt($maCx, $maCy, $maR, $maA) { return @([int][Math]::Floor($maCx + $maR * [Math]::Cos($maA)), [int][Math]::Floor($maCy + $maR * [Math]::Sin($maA))) }
function MPol($g, $mlCx, $mlCy, $mlR, $mlA, $mlK) { $mlP = MAt $mlCx $mlCy $mlR $mlA; WP $g $mlP[0] $mlP[1] $mlK }
# The part of a ring r0..r1 round (cx, cy) whose angle lies between a0 and a1 (radians, y down:
# 0 = right, pi/2 = down, pi = left; a0 < a1, both may pass 2*pi). $k: a key, or a scriptblock
# (dx, dy, r) -> key, as WC's.
function MArc($g, $mcCx, $mcCy, $mcR0, $mcR1, $mcA0, $mcA1, $mcK) {
  WC $g $mcCx $mcCy $mcR0 $mcR1 { param($dx, $dy, $r) $an = [Math]::Atan2($dy, $dx); while ($an -lt $mcA0) { $an += 2 * [Math]::PI }
    if ($an -gt $mcA1) { '' } elseif ($mcK -is [scriptblock]) { & $mcK $dx $dy $r } else { $mcK } }
}

# ================================ THE CURSED MAGE ================================

# The first grimoire: a dull book wrapped in cobweb, a fan of web in its top corner -- and its
# spider lowers itself from the corner on a thread, and climbs back.
$mages += @{ n='InitiatesGrimoire'; W=13; H=15; t=10; dark='120E14'; glow=@('th')
  pal=@{ cv='4A3A5A'; tr='9A9488'; web='A49EAE'; th='D8D4CC'; sp='1E1820'; spE='E04A4A' }
  d={ param($g,$f)
    MBook $g 5 5 5 5 'cv' 'tr'
    WL $g 5 1 3 3 '!web'; WL $g 5 1 5 4 '!web'; WL $g 5 1 7 3 '!web'; WP $g 4 3 '!web'; WP $g 6 3 '!web'
    $len = @(1,2,3,2)[$f]; WL $g 11 5 11 (5 + $len - 1) '!th'; $sy = 5 + $len
    MStamp $g 10 $sy @('l.l','ses','l.l') @{ l='!sp'; s='!sp'; e='!spE' } } }

# Given at the promotion: a deep violet tome with a shadowflame burning on its cover.
$mages += @{ n='CursedApprenticeTome'; W=11; H=14; t=7; dark='100A16'; glow=@('fl','flHot')
  pal=@{ cv='3A2450'; tr='A890C0'; fl='B060FF'; flHot='F0D0FF' }
  d={ param($g,$f)
    MBook $g 5 5 5 5 'cv' 'tr'
    $rows = @( @('..f..','.fhf.','.fhf.','fhhhf','.fff.'), @('...f.','..ff.','.fhf.','fhhhf','.fff.'), @('.f...','.ff..','.fhf.','fhhhf','.fff.'), @('..f..','..f..','.fhf.','fhhhf','.fff.') )[$f]
    MStamp $g 3 2 $rows @{ f='!fl'; h='!flHot' } } }

# A rod of ebon with a hole in the world at its tip: a void ringed in violet, and motes of light
# spiralling into it.
$mages += @{ n='VoidRod'; W=15; H=15; t=8; dark='0C0814'; glow=@('rg','mt')
  pal=@{ sh='3A2E48'; bd='6A4A8A'; vd='08040E'; rg='8A40E0'; mt='D8A8FF' }
  fr=@{ rg=@('7A30D0','A050FF','E0B0FF','A050FF') }
  d={ param($g,$f)
    MStaff $g 1 13 7 'sh' 'bd' @(2,5)
    WC $g 10.5 4.5 2.2 3.0 '!rg'; WC $g 10.5 4.5 0 2.2 '!vd'
    $r = @(4.4,3.9,3.4,4.4)[$f]; $a = $f * [Math]::PI / 3
    MPol $g 10.5 4.5 $r $a '!mt'; MPol $g 10.5 4.5 $r ($a + [Math]::PI) '!mt' } }

# Evil bars, a rapid stream, and every sixth bolt a black sun: the staff's head is that sun, its
# corona turning.
$mages += @{ n='EclipseStaff'; W=19; H=19; t=7; dark='0C0A10'; glow=@('cr','crHot')
  pal=@{ ec='2E2638'; bd='6A5A7A'; cl='5A4A6A'; bs='0E0A14'; cr='FF8A2A'; crHot='FFE07A' }
  d={ param($g,$f)
    MStaff $g 1 17 10 'ec' 'bd' @(3,7)
    MShaft $g 11 7 1 2 'cl'
    for ($k=0;$k -lt 4;$k++){ $a = $k * [Math]::PI / 2 + $f * [Math]::PI / 8
      MPol $g 14.5 4.5 3.2 $a '!crHot'; MPol $g 14.5 4.5 4.1 $a '!cr'; MPol $g 14.5 4.5 3.2 ($a + [Math]::PI / 4) '!cr' }
    WC $g 14.5 4.5 0 2.3 '!bs' } }

# Chained shut and padlocked -- and still the cursed ooze seeps out of its pages and drips.
$mages += @{ n='ForbiddenTome'; W=11; H=17; t=8; dark='120C14'; glow=@('oz')
  pal=@{ cv='3E2A44'; tr='6A5A70'; ch='9A98A0'; lk='C8A040'; kh='1A1418'; oz='8AE040' }
  d={ param($g,$f)
    MBook $g 5 5 5 5 'cv' 'tr'
    for ($i=-2;$i -le 2;$i++){ $k = $(if ($i % 2) { '!chD' } else { '!ch' }); WP $g (5 + $i) (5 - $i) $k; WP $g (5 + $i) (5 + $i) $k }
    WP $g 5 4 '!lkD'; WB $g 4 5 6 6 '!lk'; WP $g 4 5 '!lkL'; WP $g 5 6 '!kh'
    WP $g 3 9 '!oz'
    foreach ($y in @(@(14), @(14,15), @(14,16), @(14))[$f]) { WP $g 5 $y '!oz' } } }

# Hellstone and obsidian, a skull on the cover whose sockets burn brighter -- the slow skull it
# throws grows as it flies.
$mages += @{ n='AbyssalCodex'; W=13; H=16; t=8; dark='140808'; glow=@('ey')
  pal=@{ cv='3A2228'; tr='A84A2A'; bn='E0D8C8'; ey='FF6A2A' }
  fr=@{ ey=@('8A2A10','FF6A2A','FFD27A','FF6A2A') }
  d={ param($g,$f)
    MBook $g 6 6 6 6 'cv' 'tr'
    MStamp $g 4 4 @('.bbb.','bbbbb','bebeb','bbbbb','.b.b.') @{ b='!bn'; e='!ey' } } }

# Cursed fire in an iron brazier on a staff of night-forged metal: the flame flickers.
$mages += @{ n='CursedStaff'; W=19; H=20; t=6; dark='0E0C12'; glow=@('cf','cfHot','cfD')
  pal=@{ sh='4A4458'; bd='5A7A4A'; br='2E2A34'; cf='5AE04A'; cfHot='E0FFB0' }
  d={ param($g,$f)
    MStaff $g 1 19 11 'sh' 'bd' @(3,7)
    MStamp $g 11 6 @('b.....b','bb...bb','.bbbbb.','...b...') @{ b='br' }
    $rows = @(
      @('...d...','..dfd..','..fhf.d','.dfhfdf','dfhhhfd','.fhhhf.'),
      @('....d..','...dfd.','..dfhf.','d.fhhfd','dfhhhfd','.fhhhf.'),
      @('..d....','.dfd...','.dfhfd.','.fhhhfd','dfhhhfd','.fhhhf.'),
      @('...d...','..dfd..','d.fhf..','fdfhfd.','dfhhhfd','.fhhhf.') )[$f]
    MStamp $g 11 1 $rows @{ d='!cfD'; f='!cf'; h='!cfHot' }; WB $g 13 7 15 7 '!cfHot' } }

# Crimson leather, gilt edges, a red sigil -- and a chain hanging from its corner, swinging: its
# bolt leaps on to two foes more.
$mages += @{ n='GrimoireOfSin'; W=14; H=14; t=9; dark='140608'; glow=@('sg')
  pal=@{ cv='5A1A24'; tr='C8A040'; sg='FF4A4A'; ch='9A9AA0' }
  d={ param($g,$f)
    MBook $g 5 5 5 5 'cv' 'tr'
    MStamp $g 3 4 @('sssss','.s.s.','..s..') @{ s='!sg' }
    $o = @(@(0,0,0,0), @(0,0,1,1), @(0,1,1,2), @(0,0,1,1))[$f]
    for ($i=0;$i -lt 4;$i++){ WP $g (11 + $o[$i]) (6 + $i) $(if ($i % 2) { '!chD' } else { '!ch' }) } } }

# Night-blue covers trimmed in adamantite; a rift down the cover opens, throws its shards, and
# closes again.
$mages += @{ n='TomeOfTheAbyss'; W=13; H=16; t=8; dark='0A0C18'; glow=@('rf','rfHot','sd')
  pal=@{ cv='1E2440'; tr='C83A5A'; rf='B070FF'; rfHot='F0D8FF'; rfD='5A3A8A'; sd='E0C8FF' }
  d={ param($g,$f)
    MBook $g 6 6 6 6 'cv' 'tr'
    switch ($f) {
      0 { WL $g 6 4 6 8 '!rfD' }
      1 { WL $g 6 3 6 9 '!rf' }
      2 { WL $g 6 3 6 9 '!rf'; WB $g 5 5 7 7 '!rf'; WP $g 6 6 '!rfHot'; WP $g 3 4 '!sd'; WP $g 9 4 '!sd'; WP $g 8 9 '!sd' }
      3 { WL $g 6 3 6 9 '!rf'; WP $g 2 3 '!sd'; WP $g 10 3 '!sd'; WP $g 9 10 '!sd' } } } }

# A dark glass orb gripped in a claw on a short haft, an eye inside it looking round for what to
# hunt. (A Cursed Mage weapon is held as a staff, so the orb sits at the top-right.)
$mages += @{ n='DoomOrb'; W=15; H=15; t=9; dark='0C0812'; glow=@('ir','pu')
  pal=@{ og='3A2850'; ir='E03A3A'; pu='100808'; cl='6A5A70'; hi='E8D8FF' }
  d={ param($g,$f)
    MStaff $g 0 14 6 'cl' 'cl' @()
    MGem $g 9.5 5.0 4.3 'og'
    MClaws $g 9.5 5.0 3.6 5.2 @((0.52 * [Math]::PI), (0.75 * [Math]::PI), (0.98 * [Math]::PI)) '!clL'
    $ox = @(-1,0,1,0)[$f]; $oy = @(0,1,0,-1)[$f]; WC $g (9.5 + $ox) (5.0 + $oy) 0 1.7 '!ir'; WP $g (9 + $ox) (4 + $oy) '!pu'; WP $g (9 + $ox) (5 + $oy) '!pu'
    WP $g 7 2 '!hi'; WP $g 8 1 '!hi' } }

# Rings of light close in on a dark point on its cover and flash there: the spell implodes and
# drags the crowd to it. (A three-armed vortex read as a pinwheel, 2026-12-12.)
$mages += @{ n='BookOfCollapse'; W=13; H=16; t=7; dark='0A100C'; glow=@('vx','vxHot')
  pal=@{ cv='24302A'; tr='4A9A3A'; vx='FF8A3A'; vxHot='FFD08A'; vc='0A0806' }
  d={ param($g,$f)
    MBook $g 6 6 6 6 'cv' 'tr'
    $r = @(4,3,2,1)[$f]
    MDia $g 6 6 4 4 { param($u, $v) $d = [Math]::Max([Math]::Abs($u), [Math]::Abs($v)); if ($d -eq $r) { '!vx' } else { '' } }
    if ($f -eq 3) { WP $g 6 6 '!vxHot'; WP $g 5 6 '!vx'; WP $g 7 6 '!vx'; WP $g 6 5 '!vx'; WP $g 6 7 '!vx' } else { WP $g 6 6 '!vc' } } }

# The last word: an hourglass of luminite on a dark sceptre, its nebula sand running down -- what
# it struck, it strikes again when the sand is out.
$mages += @{ n='ScepterOfTheEnd'; W=17; H=19; t=9; dark='0A1014'; glow=@('sn')
  pal=@{ sh='2A3A44'; bd='4AB8A8'; lm='6AE0C8'; gs='3A4A6A'; sn='FF6AC8' }
  d={ param($g,$f)
    MStaff $g 0 18 10 'sh' 'bd' @(2,5)
    # caps and posts of luminite; the glass pinched to a one-pixel waist
    MStamp $g 10 0 @('CCCCCCC','P.....P','P.....P','P.....P','P.....P','P.....P','P.....P','P.....P','CCCCCCC') @{ C='lm'; P='!lmD' }
    $glass = @('.ggggg.','.ggggg.','..ggg..','...g...','..ggg..','.ggggg.','.ggggg.')
    $sand = @(
      @('.sssss.','.sssss.','..sss..','...s...','...s...','...s...','..sss..'),
      @('.......','.sssss.','..sss..','...s...','...s...','..sss..','.sssss.'),
      @('.......','.......','..sss..','...s...','..sss..','.sssss.','.sssss.'),
      @('.......','.......','.......','.......','..sss..','.sssss.','.sssss.') )[$f]
    MStamp $g 10 1 $glass @{ g='!gs' }
    MStamp $g 10 1 $sand @{ s='!sn' } } }

# The peak of the Cursed Mage: a great tome with a dead face on its cover, its eyes kindling --
# and a specter rising out of its pages, as what it kills rises to hunt.
$mages += @{ n='NecronomiconOfEternia'; W=13; H=18; t=8; dark='100A0C'; glow=@('ey','gh','ghD')
  pal=@{ cv='3A2A2E'; tr='7A6A50'; fc='C8BCA8'; ey='A0FF6A'; gh='B8F0E0'; ghD='5A8A80' }
  fr=@{ ey=@('5A9A3A','A0FF6A','E0FFC0','A0FF6A') }
  d={ param($g,$f)
    MBook $g 6 8 6 6 'cv' 'tr'
    MStamp $g 4 6 @('.fff.','fffff','fefef','fffff','.fnf.','.t.t.') @{ f='!fc'; e='!ey'; n='!fcD'; t='!fcL' }
    $gy = @(3,2,1,0)[$f]; $gk = $(if ($f -eq 3) { '!ghD' } else { '!gh' })
    MStamp $g 5 $gy @('.g.','ggg','g.g') @{ g=$gk } } }

# ================================ THE INFINITY MAGE ================================

# The Eternal's first wand for a mage: pale wood and a small crystal that fills with charge, row
# by row, and flashes when it is full.
$mages += @{ n='ApprenticeWand'; W=12; H=12; t=9; dark='14100C'; glow=@('cyH','fl')
  pal=@{ wd='B8875A'; bd='6A8AA8'; cy='3A7A9A'; cyH='7AE8F8'; fl='F0FFFF' }
  d={ param($g,$f)
    MStaff $g 0 11 7 'wd' 'bd' @(4)
    $rows = @('.c.','ccc','ccc','.c.')
    for ($r=0;$r -lt 4;$r++){ $lit = (3 - $r) -le $f; MStamp $g 7 (1 + $r) @($rows[$r]) @{ c=$(if ($lit) { '!cyH' } else { '!cy' }) } }
    if ($f -eq 3) { WP $g 10 0 '!fl'; WP $g 6 0 '!fl' } } }

# Wood and three fallen stars: a rod tipped with a star, a mote of mana circling it -- every
# fifth cast is free.
$mages += @{ n='ManaSpark'; W=13; H=13; t=8; dark='16100A'; glow=@('st','stH','mn')
  pal=@{ wd='8A5A32'; bd='5A7AD8'; st='FFD84A'; stH='FFFFD0'; mn='7AC8FF' }
  fr=@{ stH=@('FFF0A0','FFFFE8','FFF0A0','FFE070') }
  d={ param($g,$f)
    MStaff $g 0 12 8 'wd' 'bd' @(3)
    MStamp $g 7 0 @('..s..','.sss.','sshss','.sss.','.s.s.') @{ s='!st'; h='!stH' }
    MPol $g 9.5 2.5 4.0 ($f * [Math]::PI / 2 - [Math]::PI / 4) '!mn' } }

# Stars and sapphires: a silver wand with a sapphire set in a gold cross. A star falls into the
# gem -- the tithe -- and it glints.
$mages += @{ n='StarlitWand'; W=13; H=13; t=8; dark='0E1020'; glow=@('tw','fs')
  pal=@{ sv='C0C8D8'; au='E0B040'; sa='2A5AD0'; tw='FFFFFF'; fs='FFE88A' }
  d={ param($g,$f)
    MStaff $g 0 12 7 'sv' 'au' @(2,5)
    WP $g 9 0 '!au'; WP $g 12 3 '!au'; WP $g 6 3 '!auD'; WP $g 9 6 '!auD'
    MGem $g 9.5 3.5 2.5 'sa'
    switch ($f) { 0 { WP $g 12 0 '!fs' } 1 { WP $g 11 1 '!fs'; WP $g 12 0 '!fsD' } 2 { WP $g 8 2 '!tw' } 3 { WP $g 8 2 '!tw'; WP $g 7 2 '!tw'; WP $g 8 1 '!tw'; WP $g 9 2 '!tw'; WP $g 8 3 '!tw' } } } }

# The wellspring overfills: a cup on the cover fills, brims and spills over.
$mages += @{ n='WellspringTome'; W=13; H=16; t=9; dark='0A1222'; glow=@('wa','waH')
  pal=@{ cv='2A4A8A'; tr='8AC8E0'; cp='D8D8E8'; wa='5AC8FF'; waH='D8F8FF' }
  d={ param($g,$f)
    MBook $g 6 6 6 6 'cv' 'tr'
    MStamp $g 3 3 @('c.....c','.c...c.','..ccc..','...c...','..ccc..') @{ c='!cp' }
    $lv = @(@(), @(4), @(3,4), @(3,4))[$f]
    foreach ($y in $lv) { $w = $(if ($y -eq 3) { 5 } else { 3 }); WB $g (6 - [int](($w - 1) / 2)) $y (6 + [int](($w - 1) / 2)) $y '!wa' }
    if ($f -eq 2) { WP $g 6 2 '!waH' }
    if ($f -eq 3) { WP $g 3 2 '!waH'; WP $g 9 2 '!waH'; WP $g 2 4 '!wa'; WP $g 10 4 '!wa' } } }

# Crystal and the souls of light and night: the head is a fanged crystal mouth, and a light mote
# and a dark one spiral into it -- it drinks what it strikes.
$mages += @{ n='ArcaneSiphon'; W=19; H=19; t=7; dark='140A18'; glow=@('ml','md','in')
  pal=@{ pw='C8A88A'; bd='E07AE0'; cr='C860E0'; in='3A1048'; ml='FFE0F8'; md='8A40C8' }
  d={ param($g,$f)
    MStaff $g 0 18 10 'pw' 'bd' @(3,7)
    MArc $g 14.0 5.0 2.4 3.9 (0.0 * [Math]::PI) (1.5 * [Math]::PI) { param($dx, $dy, $r) if (($dx + $dy) -gt 1.5) { '!crD' } elseif (($dx + $dy) -lt -1.5) { '!crL' } else { '!cr' } }
    WC $g 14.0 5.0 0 2.4 '!in'
    MClaws $g 14.0 5.0 3.9 5.6 @((0.25 * [Math]::PI), (0.75 * [Math]::PI), (1.2 * [Math]::PI)) '!crL'
    WP $g 16 3 '!crL'; WP $g 12 4 '!crD'
    $r = @(5.4,4.2,3.0,1.6)[$f]; $a = -[Math]::PI / 4 + $f * 0.5
    MPol $g 14.0 5.0 $r ($a - 0.7) '!ml'; MPol $g 14.0 5.0 $r ($a + 0.7) '!md' } }

# Hallowed metal, and a head that holds itself: a diamond in a diamond in a diamond. The light
# falls inward, ring by ring -- the killing bolt splits, and splits again.
$mages += @{ n='RecursionScepter'; W=16; H=16; t=8; dark='1A1410'; glow=@('r1H','r2H')
  pal=@{ hw='E0D4A8'; bd='E890C8'; r0='C89A30'; r1='D86AB8'; r2='E8E0FF'; r1H='FFD0F0'; r2H='FFFFFF' }
  fr=@{ r0=@('F0C850','C89A30','C89A30','C89A30'); r0L=@('FFF0B0','E4C788','E4C788','E4C788'); r0D=@('B88A28','896B31','896B31','896B31') }
  d={ param($g,$f)
    MStaff $g 0 15 10 'hw' 'bd' @(3,6)
    MDia $g 12 4 4 4 { param($u, $v) $d = [Math]::Max([Math]::Abs($u), [Math]::Abs($v)); if ($d -ge 3) { $(if ($v -lt 0) { '!r0L' } elseif ($v -gt 0 -and $d -eq 4) { '!r0D' } else { '!r0' }) } elseif ($d -eq 2) { $(if ($f -eq 1) { '!r1H' } else { '!r1' }) } else { $(if ($f -eq 2) { '!r2H' } else { '!r2' }) } } } }

# Chlorophyte and ectoplasm: the head is a loop of living metal, a spectral spark running round
# it -- the bolt goes out and comes back.
$mages += @{ n='Loopstaff'; W=19; H=19; t=6; dark='0C1A0C'; glow=@('sp','spD')
  pal=@{ ch='5AB83A'; ec='A8F0E8'; sp='E0FFF8'; spD='6AC8C0' }
  d={ param($g,$f)
    MStaff $g 0 18 10 'ch' 'ec' @(3,7)
    WC $g 14.0 5.0 2.4 3.5 { param($dx, $dy, $r) if (($dx + $dy) -gt 1.2) { '!chD' } elseif (($dx + $dy) -lt -1.2) { '!chL' } else { '!ch' } }
    $a = $f * [Math]::PI / 2 + [Math]::PI / 4
    MPol $g 14.0 5.0 3.1 $a '!sp'; MPol $g 14.0 5.0 3.1 ($a - 0.55) '!spD' } }

# Spectre glass on a nullsteel stand, and no bottom to it: a hole in the middle, its ring of
# light turning -- a singularity held up to the foe.
$mages += @{ n='BoundlessOrb'; W=14; H=16; t=8; dark='0A0814'; glow=@('ac','acH')
  pal=@{ ns='3A2A58'; nv='B060FF'; sg='7AA8D8'; vd='06040C'; ac='B060FF'; acH='F0D8FF'; hi='E8F4FF' }
  d={ param($g,$f)
    WB $g 3 14 10 15 'ns'; WB $g 5 12 8 13 'ns'; WP $g 4 12 '!nv'; WP $g 9 12 '!nv'
    WL $g 2 11 1 8 '!nsL'; WL $g 11 11 12 8 '!ns'
    MGem $g 6.5 6.0 5.2 'sg'
    # the ring of light: a tilted ellipse, its far half behind the hole and its near half in front;
    # a bright stretch runs round it
    foreach ($half in 0, 1) {
      if ($half -eq 1) { WC $g 6.5 6.0 0 2.3 '!vd' }
      for ($i=0;$i -lt 32;$i++){ $an = $i * [Math]::PI / 16; $near = [Math]::Sin($an) -gt 0
        if ($near -ne ($half -eq 1)) { continue }
        $x = 6.5 + 4.6 * [Math]::Cos($an); $y = 6.0 + 1.3 * [Math]::Sin($an) - 0.15 * 4.6 * [Math]::Cos($an)
        $hot = (WMod ($i - 8 * $f) 32) -lt 5
        WPut $g ([Math]::Floor($x) + 1) ([Math]::Floor($y) + 1) $(if ($hot) { '!acH' } else { '!ac' }) } }
    WP $g 3 3 '!hi'; WP $g 4 2 '!hi' } }

# Luminite and the nebula: an infinity on its cover, and a light running round and round it --
# three bolts at once, for as long as you like.
$mages += @{ n='CodexOfTheInfinite'; W=13; H=16; t=6; dark='120A1A'; glow=@('in','inH','inM')
  pal=@{ cv='4A2468'; tr='5AD8C0'; in='C878E8'; inM='E8B0FF'; inH='FFFFFF' }
  d={ param($g,$f)
    MBook $g 6 6 6 6 'cv' 'tr'
    $path = @(@(6,6),@(7,5),@(8,5),@(9,6),@(8,7),@(7,7),@(6,6),@(5,5),@(4,5),@(3,6),@(4,7),@(5,7))
    for ($i=0;$i -lt 12;$i++){ $d = WMod ($i - 3 * $f) 12; $k = $(if ($d -eq 0) { '!inH' } elseif ($d -eq 11 -or $d -eq 1) { '!inM' } else { '!in' }); WP $g $path[$i][0] $path[$i][1] $k } } }

# ================================ THE ELEMENTALIST ================================

# The first fire: a charred stick with an ember at its end, cinders rising off it.
$mages += @{ n='EmberSpark'; W=12; H=12; t=8; dark='140A06'; glow=@('em','emH','cn')
  pal=@{ cw='4A3428'; bd='2A1E18'; em='FF6A2A'; emH='FFE07A'; cn='FFA040' }
  fr=@{ emH=@('FFC860','FFE89A','FFFFD0','FFE89A') }
  d={ param($g,$f)
    MStaff $g 0 11 7 'cw' 'bd' @(2,4)
    MStamp $g 7 2 @('.e.','ehe','ee.') @{ e='!em'; h='!emH' }
    foreach ($p in @(@(@(9,1)), @(@(10,0),@(8,1)), @(@(7,0)), @(@(9,0),@(10,1)))[$f]) { WP $g $p[0] $p[1] '!cn' } } }

# King Slime's gel on a brass rod, and a forked striker at its head: a spark leaps the gap.
$mages += @{ n='SparkRod'; W=13; H=13; t=6; dark='140E06'; glow=@('sk','skH')
  pal=@{ br='C8963A'; gl='3A7AE0'; fk='D8A040'; sk='FFC84A'; skH='FFFFE0' }
  d={ param($g,$f)
    MStaff $g 0 12 7 'br' 'gl' @(3)
    WL $g 7 4 7 1 '!fkL'; WL $g 8 5 11 5 '!fk'; WP $g 6 1 '!fkL'; WP $g 11 6 '!fkD'
    switch ($f) { 0 { WP $g 8 1 '!sk' } 1 { WP $g 8 1 '!sk'; WP $g 11 4 '!sk' } 2 { WP $g 8 1 '!skH'; WP $g 9 2 '!sk'; WP $g 9 3 '!skH'; WP $g 10 3 '!sk'; WP $g 11 4 '!skH' } 3 { WP $g 9 2 '!sk'; WP $g 10 3 '!sk' } } } }

# Boreal wood from the ice chests and a long icicle for a head; a glint runs up it.
$mages += @{ n='BorealStaff'; W=18; H=18; t=8; dark='0C141C'; glow=@('gl')
  pal=@{ bw='7A6450'; bd='A8E0F8'; ic='9AD8F0'; gl='FFFFFF' }
  d={ param($g,$f)
    MStaff $g 0 17 10 'bw' 'bd' @(3,7)
    MShaft $g 10 7 6 2 'ic'; WP $g 16 1 '!icL'; WP $g 17 0 '!icL'
    WP $g 11 5 '!ic'; WP $g 10 5 '!icL'; WP $g 12 8 '!icD'; WP $g 13 8 '!icD'
    $i = @(0,2,4,6)[$f]; WP $g (10 + $i) (7 - $i) '!gl' } }

# Granite: a core of living rock floats between the prongs, its blue veins pulsing as it bobs.
$mages += @{ n='GraniteCore'; W=18; H=18; t=9; dark='0A0E18'; glow=@('vn')
  pal=@{ gr='3A4258'; bd='7A8AA8'; gc='3E4660'; vn='5AB4FF' }
  fr=@{ vn=@('3A7AC8','5AB4FF','A8E0FF','5AB4FF') }
  d={ param($g,$f)
    MStaff $g 0 17 9 'gr' 'bd' @(3,6)
    MClaws $g 12.5 4.5 2.8 4.7 @((0.5 * [Math]::PI), (0.75 * [Math]::PI), (1.0 * [Math]::PI)) '!bd'
    $oy = @(0,-1,0,1)[$f]
    MGem $g 12.5 (4.5 + $oy) 3.3 'gc'
    WP $g 11 (3 + $oy) '!vn'; WP $g 12 (4 + $oy) '!vn'; WP $g 13 (4 + $oy) '!vn'; WP $g 13 (5 + $oy) '!vn'; WP $g 14 (3 + $oy) '!vn' } }

# The sky islands: a sunplate sceptre with a cloud for a head, a gust curling round it. (Three
# fanned feathers read as a trident, 2026-12-12.)
$mages += @{ n='GaleScepter'; W=17; H=17; t=7; dark='121828'; glow=@('gu','guD')
  pal=@{ sk='8AA0B8'; sp='E8C060'; cd='E8EEF4'; gu='A8F0FF'; guD='5AB8D8' }
  d={ param($g,$f)
    MStaff $g 0 16 9 'sk' 'sp' @(2,6)
    $cloud = { param($dx, $dy, $r) if ($dy -gt 1.0) { '!cdD' } elseif ($dy -lt -1.2) { '!cdL' } else { '!cd' } }
    WC $g 10.5 6.0 0 2.3 $cloud; WC $g 13.0 3.5 0 2.6 $cloud; WC $g 14.5 6.5 0 1.9 $cloud
    for ($i=0;$i -lt 3;$i++){ $an = $f * [Math]::PI / 2 + $i * 0.42
      MPol $g 12.5 5.0 5.2 $an $(if ($i -eq 2) { '!gu' } else { '!guD' }) } } }

# An obsidian tome cracked by the hellstone in it: the cracks breathe and the flame glyph burns.
$mages += @{ n='MagmaTome'; W=13; H=16; t=7; dark='140806'; glow=@('mg','fl','flH')
  pal=@{ cv='2E2430'; tr='A83A2A'; mg='FF6A1A'; fl='FF9A2A'; flH='FFF0A0' }
  fr=@{ mg=@('C83A10','FF6A1A','FFA040','FF6A1A') }
  d={ param($g,$f)
    MBook $g 6 6 6 6 'cv' 'tr'
    WL $g 2 6 4 6 '!mg'; WL $g 8 3 9 4 '!mg'; WL $g 8 8 9 9 '!mg'; WP $g 3 7 '!mg'
    $rows = @( @('.f.','fhf','fhf','.f.'), @('..f','.ff','fhf','.f.'), @('.f.','.f.','fhf','.f.'), @('f..','ff.','fhf','.f.') )[$f]
    MStamp $g 5 4 $rows @{ f='!fl'; h='!flH' } } }

# Skeletron's bone and four gems, one for each element; the light passes from one to the next.
$mages += @{ n='ElementalSageScepter'; W=16; H=16; t=9; dark='16120C'; glow=@('e0H','e1H','e2H','e3H')
  pal=@{ bn='D8CCB0'; bd='6A5A4A'; e0='B83A2A'; e1='2A5AC0'; e2='4AA85A'; e3='A8782A'; e0H='FF9A6A'; e1H='8AD0FF'; e2H='B0FFB0'; e3H='FFD88A' }
  d={ param($g,$f)
    MStaff $g 0 15 9 'bn' 'bd' @(2,5)
    WC $g 12.0 4.0 1.6 2.6 { param($dx, $dy, $r) if (($dx + $dy) -gt 0.8) { '!bnD' } elseif (($dx + $dy) -lt -0.8) { '!bnL' } else { '!bn' } }
    $at = @(@(11,0),@(14,3),@(11,6),@(8,3))
    for ($i=0;$i -lt 4;$i++){ $k = $(if ($i -eq $f) { "!e${i}H" } else { "!e$i" }); WB $g $at[$i][0] $at[$i][1] ($at[$i][0] + 1) ($at[$i][1] + 1) $k } } }

# Given at the promotion: a plain staff with a prism that takes the colour of each element in turn.
$mages += @{ n='ElementalApprenticeStaff'; W=18; H=18; t=8; dark='14100C'; glow=@()
  pal=@{ wd='8A6A48'; sv='C0C8D0'; pr='C83A2A' }
  fr=@{ pr=@('C83A2A','2A6AD0','4AB85A','B8882A'); prL=@('FF9A6A','8AD8FF','B8FFB0','FFE08A'); prD=@('6A1A1A','1A2A6A','1A5A2A','5A3A10') }
  d={ param($g,$f)
    MStaff $g 0 17 10 'wd' 'sv' @(3,7,9)
    MArc $g 13.0 4.5 2.6 3.5 (0.25 * [Math]::PI) (1.25 * [Math]::PI) '!sv'
    MGem $g 13.0 4.5 2.7 'pr' } }

# Mythril and hellstone, and a phoenix on its head, beating its wings.
$mages += @{ n='PhoenixStaff'; W=18; H=20; t=6; dark='160806'; glow=@('ph','phH','phT')
  pal=@{ my='3A9A8A'; hs='8A2A1A'; ph='FF7A1A'; phH='FFE07A'; phT='D82A1A' }
  d={ param($g,$f)
    MStaff $g 0 19 10 'my' 'hs' @(3,7)
    WB $g 9 9 14 9 'my'; WP $g 8 8 '!myL'; WP $g 15 8 '!myL'
    $rows = @(
      @('w...b...w','ww.bhb.ww','.wwwhwww.','..twhwt..','...thh...','...ttt...','....t....'),
      @('....b....','...bhb...','wwwwhwwww','.wwthtww.','...thh...','...ttt...','....t....'),
      @('....b....','...bhb...','..wwhww..','.wwthtww.','ww.thh.ww','...ttt...','....t....'),
      @('....b....','...bhb...','wwwwhwwww','.wwthtww.','...thh...','...ttt...','....t....') )[$f]
    MStamp $g 7 2 $rows @{ w='!ph'; b='!phH'; h='!phH'; t='!phT' } } }

# Adamantite and a glacier's heart: a faceted block of ice for a head, a glint sweeping its faces.
$mages += @{ n='GlacialScepter'; W=17; H=17; t=8; dark='0C1420'; glow=@('gl')
  pal=@{ ad='C83A4A'; bd='E8E0E8'; ic='9AD8F0'; gl='FFFFFF' }
  d={ param($g,$f)
    MStaff $g 0 16 9 'ad' 'bd' @(2,5)
    MShard $g 10 3 4 2 'ic'; MShard $g 14 7 4 2 'ic'
    MShard $g 12 5 7 3 'ic'
    $gu = @(-5,-2,1,4)[$f]
    MDia $g 12 5 7 3 { param($u, $v) if (($u -eq $gu -or $u -eq $gu + 1) -and [Math]::Abs($u) / 7 + [Math]::Abs($v) / 3 -le 1 -and $v -le 0) { '!gl' } else { '' } } } }

# A storm held in glass: dark cloud inside, lightning forking through it, gripped by a claw.
$mages += @{ n='StormOrb'; W=15; H=15; t=6; dark='0A0E18'; glow=@('lt','ltH')
  pal=@{ hd='8A90A8'; au='E8C860'; gs='4A6A9A'; cl='2A3448'; lt='FFF07A'; ltH='FFFFFF'; hi='E8F4FF' }
  fr=@{ gs=@('4A6A9A','4A6A9A','6A8AC0','4A6A9A') }
  d={ param($g,$f)
    MStaff $g 0 14 6 'hd' 'au' @(3)
    MGem $g 9.5 5.0 4.3 'gs'
    MClaws $g 9.5 5.0 3.6 5.2 @((0.52 * [Math]::PI), (0.75 * [Math]::PI), (0.98 * [Math]::PI)) '!au'
    WB $g 7 3 11 4 '!cl'; WB $g 8 2 10 2 '!cl'
    switch ($f) { 1 { WP $g 9 5 '!lt'; WP $g 10 6 '!lt' } 2 { WP $g 9 5 '!ltH'; WP $g 10 6 '!ltH'; WP $g 9 7 '!lt'; WP $g 11 7 '!lt'; WP $g 12 8 '!lt' } }
    WP $g 7 2 '!hi'; WP $g 8 1 '!hi' } }

# A squall in a funnel, spinning on a ship's staff (the pirates'): the stripes turn round it.
$mages += @{ n='HurricaneStaff'; W=19; H=19; t=5; dark='10141C'; glow=@()
  pal=@{ dk='6A4A2A'; bs='C8A040'; tn='A8C0D4'; tnS='5A7A98'; db='8A7A5A' }
  d={ param($g,$f)
    MStaff $g 0 18 11 'dk' 'bs' @(3,7)
    $rows = @('.tttttttt','tttttttt.','.ttttttt.','..tttttt.','..ttttt..','...tttt..','...ttt...','....tt...','....t....')
    for ($r=0;$r -lt $rows.Count;$r++){ for ($c=0;$c -lt 9;$c++){ if ($rows[$r][$c] -eq 't') {
      $s = WMod ($r - $f) 4; $edge = $c -eq 0 -or $rows[$r][$c - 1] -ne 't'
      WP $g (7 + $c) $r $(if ($edge) { '!tnL' } elseif ($s -lt 2) { '!tn' } else { '!tnS' }) } } }
    $d = @(@(6,2,17,5), @(9,-0,15,7), @(16,1,6,6), @(13,8,9,0))[$f]; WP $g $d[0] $d[1] '!db'; WP $g $d[2] $d[3] '!db' } }

# Golem's stone: a lihzahrd sceptre with a spearhead of rock, its sun-crack glowing, two shards
# of stone hovering beside it.
$mages += @{ n='SeismicScepter'; W=17; H=17; t=8; dark='140A06'; glow=@('cr')
  pal=@{ lz='A0502A'; bd='E0A040'; rk='8A7A68'; cr='FFB040'; pb='6A5C4E' }
  fr=@{ cr=@('C87A20','FFB040','FFE08A','FFB040') }
  d={ param($g,$f)
    MStaff $g 0 16 9 'lz' 'bd' @(2,5)
    MShard $g 12 4 8 3 'rk'
    WP $g 10 6 '!cr'; WP $g 11 5 '!cr'; WP $g 12 4 '!cr'; WP $g 13 4 '!cr'; WP $g 14 2 '!cr'
    $o = @(0,-1,0,1)[$f]
    MStamp $g 8 (1 + $o) @('pp','.p') @{ p='pb' }; MStamp $g 15 (7 - $o) @('p.','pp') @{ p='pb' } } }

# The four elements quarter its cover -- fire, water, earth and wind -- and each lights in turn
# round the glyph in the middle.
$mages += @{ n='GrimoireOfFiveElements'; W=13; H=16; t=8; dark='120E0C'; glow=@('gy')
  pal=@{ cv='3A3030'; tr='D8B040'; qf='A83A2A'; qw='2A5AA8'; qe='7A5A2A'; qn='3A8A4A'; qfB='FF7A4A'; qwB='6AB0FF'; qeB='D8A050'; qnB='7AE08A'; gy='FFFFFF' }
  d={ param($g,$f)
    MBook $g 6 6 6 6 'cv' 'tr'
    MDia $g 6 6 4 4 { param($u, $v)
      if ($u -eq 0 -or $v -eq 0) { return '!trD' }
      $q = $(if ($u -gt 0 -and $v -lt 0) { 0 } elseif ($u -gt 0 -and $v -gt 0) { 1 } elseif ($u -lt 0 -and $v -gt 0) { 2 } else { 3 })
      $k = @('qf','qw','qe','qn')[$q]; if ($q -eq $f) { '!' + $k + 'B' } else { '!' + $k } }
    WP $g 6 6 '!gy' } }

# Fragments of the Nebula Pillar: a dark nebula heart with four comets, one per element, wheeling
# round it.
$mages += @{ n='CataclysmStaff'; W=21; H=21; t=6; dark='10081A'; glow=@('c0','c1','c2','c3','tl')
  pal=@{ nb='6A2A8A'; nf='FF6AD8'; nc='3A1A5A'; c0='FF7A3A'; c1='6AB8FF'; c2='8AE88A'; c3='E8C060'; tl='C890E8' }
  d={ param($g,$f)
    MStaff $g 0 20 11 'nb' 'nf' @(3,7,10)
    MGem $g 15.0 5.0 3.2 'nc'; WP $g 15 5 '!nf'; WP $g 14 4 '!nf'; WP $g 16 6 '!tl'
    for ($i=0;$i -lt 4;$i++){ $a = ($i + $f) * [Math]::PI / 2 - [Math]::PI / 4
      MPol $g 15.0 5.0 5.0 ($a - 0.62) '!tl'; MPol $g 15.0 5.0 5.0 ($a - 0.31) "!c$i"; MPol $g 15.0 5.0 5.0 $a "!c$i" } } }

# The world-heart: a small world turning inside a cage of luminite leaves, on a staff of the
# Moon Lord's metal.
$mages += @{ n='HeartOfGaia'; W=21; H=21; t=8; dark='081410'; glow=@()
  pal=@{ lm='3AA898'; lf='6AD86A'; lfL='C8FFB0'; oc='2A5AB8'; ld='4AA83A'; hi='F4FFFC'; cl='E8F0F4' }
  d={ param($g,$f)
    MStaff $g 0 20 11 'lm' 'lf' @(3,7,10)
    MArc $g 14.5 5.5 3.8 4.8 (-0.1 * [Math]::PI) (1.1 * [Math]::PI) '!lf'
    $map = @('..##....','.###..#.','..#..###','......#.','.##.....','###...##','.#....#.')
    WC $g 14.5 5.5 0 3.9 { param($dx, $dy, $r)
      $col = WMod ([int][Math]::Floor($dx + 4) + 2 * $f) 8; $row = [int][Math]::Floor($dy + 3.5)
      $land = $row -ge 0 -and $row -lt 7 -and $map[$row][$col] -eq '#'
      $m = $(if ($land) { 'ld' } else { 'oc' })
      if (($dx + $dy) -gt 2.4) { '!' + $m + 'D' } elseif (($dx + $dy) -lt -3.0) { '!' + $m + 'L' } else { '!' + $m } }
    foreach ($c in @(@(0,-2), @(3,1), @(-2,2))) { $cx = WMod ($c[0] + 4 + $f * 2) 8; $q = @([int](10.5 + $cx), [int](5 + $c[1]))
      $dx = $q[0] + 0.5 - 14.5; $dy = $q[1] + 0.5 - 5.5; if ([Math]::Sqrt($dx * $dx + $dy * $dy) -lt 3.4) { WP $g $q[0] $q[1] '!cl' } }
    WP $g 12 3 '!hi'; WP $g 13 2 '!hi'
    WP $g 14 0 '!lf'; WP $g 15 0 '!lfL'; WP $g 15 1 '!lf' } }

# ================================ THE MAGE'S ORE LADDER ================================
# Two sceptres held out like a pistol (useStyle Shoot, not a staff), so they lie flat, head to the
# right, like vanilla's Aqua Sceptre.

# Revenite: a green soul-metal rod, a red crystal gripped in three prongs at its end, pulsing.
$mages += @{ n='ReveniteScepter'; W=20; H=8; t=8; dark='0A140E'; glow=@('rc','rcH')
  pal=@{ rv='2E6A44'; rvL='8AD0A0'; gp='1E3A2A'; rc='C43838'; rcH='FF9A8A'; pg='7AA88A'; gl='FFF4F0' }
  fr=@{ rcH=@('E87070','FF9A8A','FFE0D8','FF9A8A') }
  d={ param($g,$f)
    WB $g 0 3 4 4 'gp'; WB $g 5 3 12 4 'rv'; WB $g 2 2 3 5 'rv'
    WB $g 13 2 14 5 'rv'; WL $g 15 1 16 0 '!pgL'; WL $g 15 6 16 7 '!pg'; WB $g 15 3 15 4 'rv'
    WB $g 16 2 18 5 '!rc'; WP $g 19 3 '!rc'; WP $g 19 4 '!rc'; WP $g 17 3 '!rcH'; WP $g 16 2 '!rcH'; WB $g 16 5 18 5 '!rcD'; WP $g 17 2 '!gl'; WB $g 6 3 11 3 '!rvL' } }

# Nullsteel: dense and heavy, a block of a head with the void inside it, swelling and drawing in.
$mages += @{ n='NullsteelScepter'; W=21; H=9; t=8; dark='0C0814'; glow=@('vd','vdH','mt')
  pal=@{ ns='3A2A58'; gp='241838'; bd='6A5A98'; vd='B060FF'; vdH='F0D8FF'; mt='D8A8FF'; hl='C8B8F0' }
  d={ param($g,$f)
    WB $g 0 3 3 5 'gp'; WB $g 4 3 9 5 'ns'; WB $g 6 3 6 5 'bd'
    WB $g 10 2 12 6 'ns'; WB $g 10 2 12 2 'bd'
    WB $g 13 0 19 1 'ns'; WB $g 18 2 19 2 'ns'; WB $g 13 7 19 8 'ns'; WB $g 18 6 19 6 'ns'; WB $g 14 1 18 1 '!hl'; WB $g 11 3 11 5 '!hl'
    $r = @(1.4,1.9,2.4,1.9)[$f]
    WC $g 16.0 4.5 0 $r '!vd'; WP $g 15 4 '!vdH'; WP $g 16 4 '!vdH'
    $m = @(@(14,3), @(17,6), @(18,4), @(14,5))[$f]; WP $g $m[0] $m[1] '!mt' } }

# ---------------------------------------------------------------------------------------------
$Only = $env:ETERNIA_ONLY
# As gen_bows.ps1: lit tops pushed toward warm white, one rim tone per material, near-twin colours
# folded into one. Every tome shares its page block's paper.
$lightK = 0.50; $rimK = @(0.76, 0.76); $mergeT = 10
$paper = @{ pg='E6DCC4'; pgS='9A8E7A' }
$made = @()
foreach ($s in $mages) {
  if ($Only -and -not (($Only -split ',') -contains $s.n)) { continue }
  foreach ($k in $paper.Keys) { if (-not $s.pal.ContainsKey($k)) { $s.pal[$k] = $paper[$k] } }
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
  $sheet.Save((Join-Path $magic ($s.n + ".png")), [System.Drawing.Imaging.ImageFormat]::Png)
  $made += @{ N=$s.n; B=$sheet; F=4; FH=[int]($sheet.Height / 4) }
  Write-Host ("  {0,-26} {1}x{2} a frame   (`"{0}`", 4, {3})," -f $s.n, $sheet.Width, ($sheet.Height / 4), $s.t)
}
$prev = Join-Path $env:TEMP "eternia_magic_preview.png"
WPreview $made $prev 3
foreach ($m in $made) { $m.B.Dispose() }
Write-Host ("{0} magic weapons (preview: {1})" -f $made.Count, $prev)
