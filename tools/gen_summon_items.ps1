$ErrorActionPreference = "Stop"

# tools/gen_summon_items.ps1 -- the Summoner's weapons, one by one (D-060): the 16 whips, the
# Necromancer's 12 grimoires, the Tech Summoner's 7 drone kits, the Advanced Summoner's 7 legion
# standards, the 6 keepsake totems of the old pack and the Tamer's Whistle. (Not to be confused
# with gen_summons.ps1, which draws the minions, and gen_whips.ps1, the whip projectiles.)
#
# Until 2026-12-12 gen_items.ps1 drew them from five templates: one hooked whip recoloured
# sixteen times, one upright book with a face, one grey box, a pole with a dot, a stick. Now each
# is drawn from its name and what it does, held the way the game holds it:
#   * WHIPS lie on the diagonal like vanilla's (Leather Whip 19x17, Firecracker 19x20 art px):
#     the grip bottom-left, the lash curling up to the tip. Each wears its projectile's look
#     (gen_whips.ps1: rope, braid, vine, sinew, chain, hide, plates, energy, cable) and sways
#     (a wave runs down the lash, 4 frames).
#   * GRIMOIRES are used held UP (ItemUseStyleID.HoldUp), so they are drawn OPEN, face on, a
#     spell rising off the pages -- and never mistaken for the Mage's closed tomes.
#   * DRONE KITS are held like a pistol: the drone side on, its gun to the right, rotors turning.
#   * LEGION STANDARDS are held like a pistol too (no Item.staff), so they stand upright.
#   * TOTEMS (keepsakes now, D-053) and the WHISTLE are small upright carvings.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_summon_items.ps1
#   ($env:ETERNIA_ONLY = 'ThornLash,TitanGrimoire' draws just those)

. (Join-Path $PSScriptRoot "weapon-kit.ps1")
$repoRoot = Split-Path -Parent $PSScriptRoot
$summ = Join-Path $repoRoot "Content\Items\Weapons\Summoner"
$items = @()

# ---- whip helpers (art coordinates). Prefixed parameter names: see weapon-kit.ps1.

# The lash: a Catmull-Rom curve through $pts, each point after the first pushed down-right by a
# wave ($amp px at the tip, travelling down the lash over the 4 frames). Returns the pixels in
# order, one per step, 8-connected, L-corners removed (a clean one-pixel line).
function SPath($spPts, $spF, $spAmp) {
  $spN = $spPts.Count; $spQ = @()
  for ($spI = 0; $spI -lt $spN; $spI++) {
    $spK = $spI / ($spN - 1); $spD = $spAmp * $spK * [Math]::Sin(2 * [Math]::PI * $spF / 4 - $spI * 0.9)
    $spQ += ,@(($spPts[$spI][0] + 0.7 * $spD), ($spPts[$spI][1] + 0.7 * $spD)) }
  $spRaw = New-Object System.Collections.Generic.List[object]
  for ($spI = 0; $spI -lt $spN - 1; $spI++) {
    $p0 = $spQ[[Math]::Max(0, $spI - 1)]; $p1 = $spQ[$spI]; $p2 = $spQ[$spI + 1]; $p3 = $spQ[[Math]::Min($spN - 1, $spI + 2)]
    for ($spS = 0; $spS -lt 12; $spS++) { $t = $spS / 12; $t2 = $t * $t; $t3 = $t2 * $t
      $x = 0.5 * ((2 * $p1[0]) + (-$p0[0] + $p2[0]) * $t + (2 * $p0[0] - 5 * $p1[0] + 4 * $p2[0] - $p3[0]) * $t2 + (-$p0[0] + 3 * $p1[0] - 3 * $p2[0] + $p3[0]) * $t3)
      $y = 0.5 * ((2 * $p1[1]) + (-$p0[1] + $p2[1]) * $t + (2 * $p0[1] - 5 * $p1[1] + 4 * $p2[1] - $p3[1]) * $t2 + (-$p0[1] + 3 * $p1[1] - 3 * $p2[1] + $p3[1]) * $t3)
      $spRaw.Add(@([int][Math]::Round($x), [int][Math]::Round($y))) } }
  $spRaw.Add(@([int][Math]::Round($spQ[$spN - 1][0]), [int][Math]::Round($spQ[$spN - 1][1])))
  # one pixel per step: drop repeats, fill gaps with straight steps
  $spOut = New-Object System.Collections.Generic.List[object]
  foreach ($spP in $spRaw) {
    if ($spOut.Count -eq 0) { $spOut.Add($spP); continue }
    $spL = $spOut[$spOut.Count - 1]
    while ([Math]::Max([Math]::Abs($spP[0] - $spL[0]), [Math]::Abs($spP[1] - $spL[1])) -gt 1) {
      $spL = @(($spL[0] + [Math]::Sign($spP[0] - $spL[0])), ($spL[1] + [Math]::Sign($spP[1] - $spL[1]))); $spOut.Add($spL) }
    if ($spP[0] -ne $spL[0] -or $spP[1] -ne $spL[1]) { $spOut.Add($spP) } }
  # L-corners: a pixel whose neighbours touch each other diagonally is a corner -- drop it
  $spI = 1
  while ($spI -lt $spOut.Count - 1) { $a = $spOut[$spI - 1]; $c = $spOut[$spI + 1]
    if ([Math]::Abs($a[0] - $c[0]) -eq 1 -and [Math]::Abs($a[1] - $c[1]) -eq 1) { $spOut.RemoveAt($spI) } else { $spI++ } }
  return ,$spOut.ToArray()
}
# Draws the lash's pixels: $pat (j, L) -> a material (its tone: 'm', 'mL' or 'mD'); the first $thick of
# the lash (a share, 0..1) gets a second pixel on its shadow side (below a flat run, right of a
# steep one) in the material's D tone.
function SDraw($g, $sdPix, $sdPat, $sdThick) {
  $sdL = $sdPix.Count
  for ($sdJ = 0; $sdJ -lt $sdL; $sdJ++) {
    $sdM = [string](& $sdPat $sdJ $sdL); if (-not $sdM) { continue }
    $sdP = $sdPix[$sdJ]; WP $g $sdP[0] $sdP[1] ('!' + $sdM)
    if ($sdJ -lt $sdThick * $sdL) {
      $sdA = $sdPix[[Math]::Max(0, $sdJ - 1)]; $sdB = $sdPix[[Math]::Min($sdL - 1, $sdJ + 1)]
      $sdDx = $sdB[0] - $sdA[0]; $sdDy = $sdB[1] - $sdA[1]
      $sdO = $(if ([Math]::Abs($sdDx) -ge [Math]::Abs($sdDy)) { @(0, 1) } else { @(1, 0) })
      WP $g ($sdP[0] + $sdO[0]) ($sdP[1] + $sdO[1]) ('!' + ($sdM -creplace '[LD]$', '') + 'D') } }
}
# The grip: a 2-wide haft up-right from the butt (0, H-1), $len long, bands of $band, and a pommel.
function SGrip($g, $sgH, $sgLen, $sgM, $sgBand, $sgBands, $sgPommel) {
  MStaff $g 0 ($sgH - 1) $sgLen $sgM $sgBand $sgBands
  if ($sgPommel) { WP $g 0 ($sgH - 1) $sgPommel; WP $g 0 ($sgH - 2) $sgPommel; WP $g 1 ($sgH - 1) $sgPommel }
}

# An OPEN book, face on, 15 wide, its pages from row $y0 (outer corners) to $y0 + 7: the left page
# lit, the right page a shade darker, the gutter shaded, the pages' top edge dipping to the spine;
# the cover shows round the sides and under the pages. $lines: rows of text on the pages.
function GOpen($g, $goY, $goCover, $goPage, $goLines) {
  for ($goX = 0; $goX -lt 15; $goX++) {
    $goD = [Math]::Abs($goX - 7)                                   # 0 at the spine
    $goTop = $goY + $(if ($goD -eq 0) { 2 } elseif ($goD -le 2) { 1 } else { 0 })
    $goBot = $goY + 6 + $(if ($goD -le 1) { 1 } else { 0 })
    if ($goD -eq 7) { for ($goR = $goY + 1; $goR -le $goY + 7; $goR++) { WP $g $goX $goR ('!' + $goCover) }; continue }
    for ($goR = $goTop; $goR -le $goBot; $goR++) {
      $goK = $(if ($goD -eq 0) { $goPage + 'S' } elseif ($goD -eq 1) { $goPage + 'D' } elseif ($goX -gt 7) { $goPage + 'R' } else { $goPage })
      WP $g $goX $goR ('!' + $goK) }
    WP $g $goX ($goBot + 1) ('!' + $goCover); if ($goD -le 5) { WP $g $goX ($goBot + 2) ('!' + $goCover + 'D') } }
  if ($goLines) { foreach ($goR in @(($goY + 2), ($goY + 4))) { WL $g 2 $goR 4 $goR '!tx'; WL $g 10 $goR 12 $goR '!tx' } }
}

# A quadcopter seen from above round (cx, cy): four arms out to the corners (sx, sy away), a rotor
# guard on each (a ring 5 px across) and a blade in it that turns an eighth of a turn a frame; the
# two diagonals turn opposite ways, as real ones do. The body goes on top, drawn by the design.
function DQuad($g, $dqF, $dqCx, $dqCy, $dqSx, $dqSy, $dqArm, $dqRing, $dqBlade) {
  foreach ($dqS in @(@(-1,-1,0), @(1,-1,1), @(-1,1,1), @(1,1,0))) {
    $dqX = $dqCx + $dqS[0] * $dqSx; $dqY = $dqCy + $dqS[1] * $dqSy
    WL $g $dqCx $dqCy $dqX $dqY ('!' + $dqArm)
    WC $g ($dqX + 0.5) ($dqY + 0.5) 1.5 2.5 ('!' + $dqRing)
    $dqP = $(if ($dqS[2]) { WMod (-$dqF) 4 } else { $dqF })
    $dqD = @(@(1,0), @(1,1), @(0,1), @(1,-1))[$dqP]
    WL $g ($dqX - $dqD[0]) ($dqY - $dqD[1]) ($dqX + $dqD[0]) ($dqY + $dqD[1]) ('!' + $dqBlade)
  }
}
# An upright pole, 2 wide: its left column plain, its right one shaded.
function LPole($g, $lpX, $lpY0, $lpY1, $lpM) { WL $g $lpX $lpY0 $lpX $lpY1 ('!' + $lpM); WL $g ($lpX + 1) $lpY0 ($lpX + 1) $lpY1 ('!' + $lpM + 'D') }

# A shape mirrored across the grip's diagonal (x + y = 17): the same curve, bending the other way.
# Sixteen whips, sixteen shapes: eight drawn, eight mirrored. Kept one pixel off the edge.
function SMir($smPts) {
  $smO = @(,@(6,12))
  for ($smI = 1; $smI -lt $smPts.Count; $smI++) {
    $smO += ,@([Math]::Min(16, [Math]::Max(1, 17 - $smPts[$smI][1])), [Math]::Min(16, [Math]::Max(1, 17 - $smPts[$smI][0]))) }
  return ,$smO
}

# The lash shapes (art px, from the grip's top at about (5, 12) on an 18x18 canvas).
$whipS     = @(@(6,12),@(9,13),@(12,12),@(13,9),@(11,7),@(9,5),@(10,2),@(13,1),@(16,1))
$whipHook  = @(@(6,12),@(7,9),@(8,6),@(10,3),@(13,1),@(16,2),@(17,5),@(16,8))
$whipCoil  = @(@(6,12),@(9,13),@(12,13),@(15,11),@(16.5,7.5),@(15,4),@(11.5,3),@(8.5,4.5),@(8,7.5),@(9.5,10),@(12,10.5),@(14,8.5),@(13.5,6.5))
$whipCurl  = @(@(6,12),@(9,10),@(11,7),@(12,4),@(13.5,1.2),@(16,0.8),@(17.2,3.5),@(16,6.2),@(13.6,6.2),@(13,4.2))
$whipLoop  = @(@(6,12),@(9,10),@(12,8),@(14,5),@(13,2.5),@(10.5,2.5),@(9.5,5),@(12,6.5),@(15,5.5),@(17,2.5),@(17,0.5))
$whipStep  = @(@(6,12),@(9,12),@(11,10),@(11,7),@(13,5),@(16,5),@(17,2))
$whipZig   = @(@(6,12),@(9,11),@(8,8),@(11,7),@(10,4),@(13,3),@(16,1))
$whipArc   = @(@(6,12),@(10,13),@(14,11),@(16,7),@(16,3),@(15,0))
$whipWave  = @(@(6,12),@(8,9),@(11,10),@(13,7),@(12,4),@(15,3),@(17,1))

# ================================ WHIPS ================================

# The starter: a twisted rope on a plain wooden grip, a knot at its end.
$items += @{ n='TrainingWhip'; W=18; H=18; t=9; dark='1E1610'; glow=@()
  pal=@{ gw='8A6A48'; bd='5A4430'; rp='B8A0D8'; kn='8A70B0' }
  d={ param($g,$f)
    SGrip $g 18 5 'gw' 'bd' @(2) '!bdD'
    $p = SPath $whipS $f 1.2; SDraw $g $p { param($j, $L) $(if (([Math]::Floor($j / 2)) % 2) { 'rpL' } else { 'rp' }) } 0.65
    $e = $p[$p.Count - 1]; WB $g ($e[0]) ($e[1]) ($e[0] + 1) ($e[1] + 1) '!kn'; WP $g ($e[0]) ($e[1]) '!knL' } }

# Leather, braided, coiled up the way a whip is hung; the popper at its end flicks open.
$items += @{ n='LeatherLash'; W=18; H=18; t=8; dark='1E1008'; glow=@()
  pal=@{ lg='5A3018'; bd='C08048'; lt='A85E2C'; pp='D8A070' }
  d={ param($g,$f)
    SGrip $g 18 5 'lg' 'bd' @(1,3) '!bd'
    $p = SPath $whipCoil $f 0.6; SDraw $g $p { param($j, $L) $(if (([Math]::Floor($j / 2)) % 2) { 'ltL' } else { 'lt' }) } 0.35
    $e = $p[$p.Count - 1]; $o = @(0,1,0,-1)[$f]
    WP $g ($e[0] + 1) ($e[1] - 1 + [Math]::Max(0, $o)) '!pp'; WP $g ($e[0] + 1) ($e[1] + [Math]::Max(0, $o)) '!ppL'; WP $g ($e[0]) ($e[1] - 1) '!pp' } }

# Jungle barbs: a vine with leaves along it and a thorn for a tip; the leaves stir.
$items += @{ n='ThornLash'; W=18; H=18; t=8; dark='12200A'; glow=@()
  pal=@{ wd='6A4A2A'; bd='B0D050'; vn='6B8E23'; lf='9AC83A'; th='E8E0A0' }
  d={ param($g,$f)
    SGrip $g 18 5 'wd' 'bd' @(2) '!wdD'
    $p = SPath $whipWave $f 1.2; SDraw $g $p { param($j, $L) $(if ($j % 3 -eq 0) { 'vnL' } else { 'vn' }) } 0.5
    for ($j = 3; $j -lt $p.Count - 2; $j += 4) { $q = $p[$j]; $s = $(if ((($j / 4) + $f) % 2) { -1 } else { 0 }); WP $g ($q[0] - 1) ($q[1] - 1 + $s) '!lf'; WP $g ($q[0] - 1) ($q[1] + $s) '!lfD' }
    $e = $p[$p.Count - 1]; WP $g ($e[0] + 1) ($e[1] - 1) '!th'; WP $g ($e[0] + 1) ($e[1]) '!thD'; WP $g ($e[0] + 2) ($e[1] - 2) '!thL' } }

# Raw sinew on a bone grip, a fang at its end -- and a drop of blood falls off the fang.
$items += @{ n='BloodfangWhip'; W=18; H=18; t=8; dark='2A0810'; glow=@('bl')
  pal=@{ bn='E0D8C0'; bd='8A2A2A'; sn='B01830'; fg='F4F0E0'; bl='E0283A' }
  d={ param($g,$f)
    SGrip $g 18 5 'bn' 'bd' @(2) '!bnL'
    $p = SPath $whipHook $f 1.0; SDraw $g $p { param($j, $L) $(if ($j % 3 -eq 1) { 'snD' } else { 'sn' }) } 0.6
    $e = $p[$p.Count - 1]; WP $g ($e[0]) ($e[1] + 1) '!fg'; WP $g ($e[0] - 1) ($e[1] + 2) '!fgD'; WP $g ($e[0] + 1) ($e[1]) '!fgL'
    $dy = @(3,4,5,6)[$f]; if ($e[1] + $dy -lt 18) { WP $g ($e[0] - 1) ($e[1] + $dy) '!bl' } } }

# Hellstone chain, link by link, thrown in a loop, a spike at its end; heat runs down the links.
$items += @{ n='MoltenLash'; W=18; H=18; t=7; dark='1E0A06'; glow=@('ht','sp')
  pal=@{ mt='4A3A3A'; bd='8A4A2A'; ch='7A4A3A'; ht='FF8020'; sp='FFB040' }
  fr=@{ sp=@('FF9A30','FFC860','FFE8A0','FFC860') }
  d={ param($g,$f)
    SGrip $g 18 5 'mt' 'bd' @(1,3) '!bdL'
    $p = SPath $whipLoop $f 0.5
    SDraw $g $p { param($j, $L) $h = (WMod ($j - 3 * $f) 12) -lt 2; $(if ($h) { 'ht' } elseif ($j % 2) { 'chL' } else { 'chD' }) } 0.3
    $e = $p[$p.Count - 1]; WP $g ($e[0] + 1) ($e[1]) '!sp'; WP $g ($e[0] + 2) ($e[1]) '!sp'; WP $g ($e[0] + 1) ($e[1] - 1) '!sp' } }

# Revenite: a green soul-metal cord with its red stones set along it, waking one by one.
$items += @{ n='ReveniteLash'; W=18; H=18; t=8; dark='0A140E'; glow=@('rsH')
  pal=@{ rv='2E6A44'; bd='1E3A2A'; cd='4A8A5A'; rs='C43838'; rsH='FF8A7A' }
  d={ param($g,$f)
    SGrip $g 18 5 'rv' 'bd' @(2) '!rs'
    $p = SPath $whipStep $f 1.0
    SDraw $g $p { param($j, $L) if ($j % 5 -eq 2) { $(if ((([int][Math]::Floor($j / 5)) % 4) -eq $f) { 'rsH' } else { 'rs' }) } else { 'cd' } } 0.5
    $e = $p[$p.Count - 1]; WP $g ($e[0]) ($e[1] - 1) '!rs'; WP $g ($e[0] - 1) ($e[1] - 1) '!rsD' } }

# Nullsteel: a void-dark cord, beads of the void strung on it, a light running down them.
$items += @{ n='NullsteelLash'; W=18; H=18; t=7; dark='0C0814'; glow=@('vd','vdH')
  pal=@{ ns='3A2A58'; bd='6A5A98'; cd='2E2440'; vd='8A40D0'; vdH='E0B8FF' }
  d={ param($g,$f)
    SGrip $g 18 5 'ns' 'bd' @(1,3) '!vd'
    $p = SPath $whipZig $f 1.0
    SDraw $g $p { param($j, $L) if ($j % 3 -eq 0) { $(if ((WMod ($j - 3 * $f) 12) -lt 3) { 'vdH' } else { 'vd' }) } else { 'cdL' } } 0.45
    $e = $p[$p.Count - 1]; WB $g ($e[0]) ($e[1] - 1) ($e[0] + 1) ($e[1]) '!vd'; WP $g ($e[0]) ($e[1] - 1) '!vdH' } }

# The first Hardmode tamer whip: hide with tufts of fur on a bone grip, three claws at its end.
$items += @{ n='BeastcallerWhip'; W=18; H=18; t=9; dark='2E1E0C'; glow=@()
  pal=@{ bn='E8E0C8'; bd='8A6A3A'; hd='C89860'; fu='E8D0A0'; cw='F4F0E8' }
  d={ param($g,$f)
    SGrip $g 18 5 'bn' 'bd' @(2) '!bnL'
    $p = SPath (SMir $whipS) $f 1.0; SDraw $g $p { param($j, $L) 'hd' } 0.65
    for ($j = 2; $j -lt $p.Count - 1; $j += 3) { $q = $p[$j]; WP $g ($q[0]) ($q[1] - 1) '!fu' }
    $e = $p[$p.Count - 1]; WP $g ($e[0] + 1) ($e[1] - 1) '!cw'; WP $g ($e[0] + 1) ($e[1] + 1) '!cw'; WP $g ($e[0] + 2) ($e[1]) '!cwD' } }

# Hallowed and mighty: hide striped like a great cat's, its tip curled in like a fern, a tooth at
# its end.
$items += @{ n='FeralLash'; W=18; H=18; t=8; dark='2E160A'; glow=@()
  pal=@{ lg='6A3A1A'; bd='E8C060'; hd='D07828'; st='2A1A10'; th='F8F0E0' }
  d={ param($g,$f)
    SGrip $g 18 5 'lg' 'bd' @(1,3) '!bdL'
    $p = SPath $whipCurl $f 0.6; SDraw $g $p { param($j, $L) $(if ($j % 4 -eq 1) { 'st' } else { 'hd' }) } 0.35
    $e = $p[$p.Count - 1]; WP $g ($e[0]) ($e[1]) '!th'; WP $g ($e[0] - 1) ($e[1]) '!th'; WP $g ($e[0] - 1) ($e[1] + 1) '!thD' } }

# Chlorophyte and bone: a lash of bone plates, and a jaw at its end that snaps shut and open,
# dripping poison.
$items += @{ n='SavageLash'; W=18; H=18; t=7; dark='2A1408'; glow=@('ps')
  pal=@{ bn='E8E0C8'; bd='5A9A30'; pl='C86A20'; jw='F8F0E0'; ps='8AE040' }
  d={ param($g,$f)
    SGrip $g 18 5 'bn' 'bd' @(1,3) '!bdL'
    $p = SPath (SMir $whipHook) $f 0.9; SDraw $g $p { param($j, $L) $(if ($j % 3 -eq 0) { 'plL' } else { 'pl' }) } 0.55
    $e = $p[$p.Count - 1]; $open = @(1,0,0,1)[$f]
    WP $g ($e[0] + 1) ($e[1] - 1 - $open) '!jw'; WP $g ($e[0] + 2) ($e[1] - 1 - $open) '!jwD'
    WP $g ($e[0] + 1) ($e[1] + 1 + $open) '!jw'; WP $g ($e[0] + 2) ($e[1] + 1 + $open) '!jwD'
    if ($f -eq 2) { WP $g ($e[0]) ($e[1] + 3) '!ps' } } }

# The endgame tamer whip: gold-orange plates of the Solar fragments, a skull for a pommel, a
# great claw at its end in a flare of sunfire.
$items += @{ n='AlphasLash'; W=18; H=18; t=6; dark='2E180A'; glow=@('fl','flH')
  pal=@{ sk='F0E8D0'; bd='E89030'; pl='E89030'; cw='FFF4D8'; fl='FF8A2A'; flH='FFE07A' }
  d={ param($g,$f)
    MStaff $g 1 16 4 'sk' 'bd' @(2)
    MStamp $g 0 15 @('ss.','sks','.s.') @{ s='!sk'; k='!skD' }
    $p = SPath $whipArc $f 1.0; SDraw $g $p { param($j, $L) $(if ($j % 4 -eq 3) { 'plD' } else { 'pl' }) } 0.55
    $e = $p[$p.Count - 1]
    WP $g ($e[0] - 1) ($e[1]) '!cw'; WP $g ($e[0] + 1) ($e[1]) '!cw'; WP $g ($e[0]) ($e[1] - 1) '!cwD'
    foreach ($q in @(@(@(0,-2)), @(@(-1,-2),@(1,-2)), @(@(0,-2),@(-1,-3),@(1,-3)), @(@(1,-2)))[$f]) { WP $g ($e[0] + $q[0]) ($e[1] + $q[1]) $(if ($q[1] -eq -3) { '!flH' } else { '!fl' }) } } }

# The first Hardmode legion whip: a lash of beads of light that pulse down it, a crystal at its
# end, runes on its grip.
$items += @{ n='FusionLash'; W=18; H=18; t=6; dark='16203A'; glow=@('bdH','cr')
  pal=@{ rn='4A5A80'; rb='8AA0D0'; ln='6A80B0'; bdH='E0F0FF'; cr='B8E0FF' }
  d={ param($g,$f)
    SGrip $g 18 5 'rn' 'rb' @(1,3) '!rb'
    $p = SPath (SMir $whipZig) $f 0.9
    SDraw $g $p { param($j, $L) if ($j % 2 -eq 0 -and (WMod ($j - 2 * $f) 8) -lt 2) { 'bdH' } else { 'ln' } } 0.4
    $e = $p[$p.Count - 1]; MDia $g ($e[0] + 1) ($e[1]) 2 2 { param($u, $v) if ($v -lt 0) { '!crL' } elseif ($v -gt 0) { '!crD' } else { '!cr' } } } }

# The endgame legion whip: violet energy, a blade at its end that glints, runes on its grip.
$items += @{ n='LegionLash'; W=18; H=18; t=7; dark='1E1440'; glow=@('en','enH','gl')
  pal=@{ rn='4A3A80'; rb='B090FF'; en='B090FF'; enH='F0E0FF'; bl='D8D0F0'; gl='FFFFFF' }
  d={ param($g,$f)
    SGrip $g 18 5 'rn' 'rb' @(1,3) '!rb'
    $p = SPath (SMir $whipWave) $f 1.0; SDraw $g $p { param($j, $L) $(if ($j % 4 -eq 0) { 'enH' } else { 'en' }) } 0.6
    $e = $p[$p.Count - 1]; MShard $g ($e[0] + 1) ($e[1] - 1) 4 1 'bl'
    $gi = @(-1,0,1,2)[$f]; WP $g ($e[0] + $gi) ($e[1] - $gi) '!gl' } }

# The first Hardmode fleet whip: a grey cable, banded, cyan light running down it to a node.
$items += @{ n='CircuitLash'; W=18; H=18; t=6; dark='121820'; glow=@('lt','nd')
  pal=@{ tc='3A424C'; tb='5A6470'; cb='5A6470'; lt='40E0FF'; nd='40E0FF' }
  fr=@{ nd=@('2AA0C0','40E0FF','B0F4FF','40E0FF') }
  d={ param($g,$f)
    SGrip $g 18 5 'tc' 'tb' @(1,3) '!lt'
    $p = SPath (SMir $whipStep) $f 0.8; SDraw $g $p { param($j, $L) $(if ((WMod ($j - 2 * $f) 8) -eq 0) { 'lt' } else { 'cb' }) } 0.5
    $e = $p[$p.Count - 1]; WB $g ($e[0]) ($e[1] - 1) ($e[0] + 1) ($e[1]) 'cb'; WP $g ($e[0] + 1) ($e[1] - 1) '!nd' } }

# The endgame fleet whip: black cable banded in gold, cyan light racing down it to an emitter
# whose prongs arc.
$items += @{ n='OmegaLash'; W=18; H=18; t=5; dark='0E0E14'; glow=@('lt','arc')
  pal=@{ tc='2E2E38'; au='E0B040'; cb='2E2E38'; lt='78E6FF'; arc='C8F8FF' }
  d={ param($g,$f)
    SGrip $g 18 5 'tc' 'au' @(1,3) '!au'
    $p = SPath (SMir $whipLoop) $f 0.5; SDraw $g $p { param($j, $L) $(if ((WMod ($j - 3 * $f) 12) -lt 2) { 'lt' } elseif ($j % 4 -eq 0) { 'au' } else { 'cbL' }) } 0.3
    $e = $p[$p.Count - 1]; WP $g ($e[0]) ($e[1] - 1) '!au'; WP $g ($e[0]) ($e[1] + 1) '!au'; WP $g ($e[0] + 1) ($e[1] - 1) '!auD'; WP $g ($e[0] + 1) ($e[1] + 1) '!auD'
    if ($f % 2) { WP $g ($e[0] + 1) ($e[1]) '!arc'; WP $g ($e[0] + 2) ($e[1]) '!arc' } } }

# The tamer whip that heals: a living vine, a pink bloom at its end opening and closing.
$items += @{ n='WildmendLash'; W=18; H=18; t=9; dark='102A14'; glow=@()
  pal=@{ wd='6A4A2A'; bd='3E9E4E'; vn='3E9E4E'; lf='7AD06A'; pk='F4A6C0'; ct='FFE07A' }
  d={ param($g,$f)
    SGrip $g 18 5 'wd' 'bd' @(2) '!lf'
    $p = SPath (SMir $whipArc) $f 1.0; SDraw $g $p { param($j, $L) $(if ($j % 3 -eq 0) { 'vnL' } else { 'vn' }) } 0.5
    for ($j = 4; $j -lt $p.Count - 2; $j += 5) { $q = $p[$j]; WP $g ($q[0] + 1) ($q[1] - 1) '!lf' }
    $e = $p[$p.Count - 1]; $o = @(1,2,2,1)[$f]
    WP $g ($e[0]) ($e[1] - $o) '!pk'; WP $g ($e[0] - $o) ($e[1]) '!pk'; WP $g ($e[0] + $o) ($e[1]) '!pkD'; WP $g ($e[0]) ($e[1] + $o) '!pkD'
    if ($o -eq 2) { WP $g ($e[0]) ($e[1] - 1) '!pkL'; WP $g ($e[0] - 1) ($e[1]) '!pkL'; WP $g ($e[0] + 1) ($e[1]) '!pk'; WP $g ($e[0]) ($e[1] + 1) '!pk' }
    WP $g ($e[0]) ($e[1]) '!ct' } }

# ================================ GRIMOIRES (the Necromancer) ================================
# Held up open: what each one does to the army rises off its pages.

# The basic grimoire: black leather, bone pages, a skull across them with green eyes -- and a soul
# rising off it.
$items += @{ n='GrimoireOfDeath'; W=15; H=16; t=8; dark='14101A'; glow=@('so','soD','ey')
  pal=@{ cv='2A2430'; pg='E0D8C0'; pgR='C8BEA4'; pgD='A89E88'; pgS='7A7064'; tx='8A8070'; sk='3A3440'; ey='8AF0B0'; so='B8FFD0'; soD='4AA86A' }
  d={ param($g,$f)
    GOpen $g 6 'cv' 'pg' $false
    MStamp $g 5 7 @('.sss.','seses','sssss','.s.s.') @{ s='!sk'; e='!ey' }
    $y = @(3,2,1,0)[$f]; $x = 7 + @(0,0,-1,0)[$f]
    WB $g $x $y ($x + 1) ($y + 1) '!so'; WP $g ($x + @(0,1,0,1)[$f]) ($y + 2) '!soD' } }

# The Necromancer's first book: worn brown, yellowed pages -- and a little bone skull, its first
# raising, bobbing up out of the gutter.
$items += @{ n='BeginnerNecromancyBook'; W=15; H=16; t=10; dark='1A120C'; glow=@()
  pal=@{ cv='6A4A2A'; pg='E0CC98'; pgR='C8B480'; pgD='A8946A'; pgS='7A6A4A'; tx='8A7450'; bn='F0E8D0'; ey='2A1A10' }
  d={ param($g,$f)
    GOpen $g 6 'cv' 'pg' $true
    $y = @(4,2,1,2)[$f]
    MStamp $g 5 $y @('.bbb.','bebeb','bbbbb','.b.b.') @{ b='!bn'; e='!ey' }; WP $g 7 ($y + 2) '!bnD' } }

# Arcane: blue covers, and a circle of runes floating over the pages, a mote of mana running round it.
$items += @{ n='ArcaneGrimoire'; W=15; H=16; t=8; dark='0E1430'; glow=@('rn','mn')
  pal=@{ cv='2A3A8A'; pg='E0E4F0'; pgR='C4CCE0'; pgD='A0A8C4'; pgS='6A7498'; tx='8A94B8'; rn='5AA0FF'; mn='E0FFFF' }
  d={ param($g,$f)
    GOpen $g 6 'cv' 'pg' $true
    WC $g 7.5 2.8 1.5 2.6 '!rn'; WP $g 7 2 '!rn'
    $q = MAt 7.5 2.8 2.1 ($f * [Math]::PI / 2 - [Math]::PI / 4); WP $g $q[0] $q[1] '!mn' } }

# The Commander's: red leather trimmed in gold, a banner on its pages, a white quill for a
# bookmark swaying above them.
$items += @{ n='CommanderGrimoire'; W=15; H=16; t=9; dark='1E0A0C'; glow=@()
  pal=@{ cv='8A1E24'; pg='F0E4C8'; pgR='D8CAA8'; pgD='B0A284'; pgS='7A6A54'; tx='8A7A5A'; au='E0B040'; fe='F4F4F0'; bn='C83A3A' }
  d={ param($g,$f)
    GOpen $g 6 'cv' 'pg' $false
    WL $g 3 7 3 11 '!au'; WB $g 4 7 5 9 '!bn'; WP $g 5 10 '!bn'
    WL $g 9 8 12 8 '!tx'; WL $g 9 10 12 10 '!tx'
    $o = @(0,1,0,-1)[$f]
    WL $g 7 7 (8 + $o) 3 '!fe'; WP $g (9 + $o) 2 '!fe'; WP $g (9 + $o) 3 '!feD'; WP $g (7 + $o) 3 '!feD' } }

# The Dead King's: black and gold, a dead king's skull on its pages -- and his crown floating
# over the book, its jewel catching the light.
$items += @{ n='DeadKingGrimoire'; W=15; H=16; t=9; dark='16120A'; glow=@('ey','jw')
  pal=@{ cv='2A2228'; pg='D8D0B8'; pgR='C0B8A0'; pgD='A09880'; pgS='6A6458'; tx='8A8270'; sk='E8E0D0'; ey='FFD040'; au='E8B838'; jw='FF4A6A' }
  fr=@{ jw=@('C02848','FF4A6A','FFC0D0','FF4A6A') }
  d={ param($g,$f)
    GOpen $g 7 'cv' 'pg' $false
    MStamp $g 5 8 @('.sss.','sesms','sssss','.s.s.') @{ s='!skD'; e='!ey'; m='!ey' }
    $cy = @(1,0,1,2)[$f]
    MStamp $g 4 $cy @('a.a.a.a','aaaaaaa','aajaaaa') @{ a='!au'; j='!jw' } } }

# The Lich's: a phylactery set where the pages meet, and drops of life drawn up into it.
$items += @{ n='LichGrimoire'; W=15; H=16; t=8; dark='0E0A16'; glow=@('ph','lf')
  pal=@{ cv='2A3A44'; pg='C8D0C8'; pgR='ACB6AE'; pgD='8E9890'; pgS='5A6460'; tx='6A7470'; ph='B060FF'; lf='FF4A5A' }
  fr=@{ ph=@('8A40D0','B060FF','E8C8FF','B060FF') }
  d={ param($g,$f)
    GOpen $g 6 'cv' 'pg' $true
    MDia $g 7 4 2 2 { param($u, $v) if ($v -lt 0) { '!phL' } elseif ($v -gt 0) { '!phD' } else { '!ph' } }
    $l = @(@(3,11),@(4,9),@(5,7),@(5,5))[$f]; $r = @(@(11,11),@(10,9),@(9,7),@(9,5))[(($f + 2) % 4)]
    WP $g $l[0] $l[1] '!lf'; WP $g $r[0] $r[1] '!lf' } }

# The Plague's: stained, sickly covers, blotched pages, and flies circling over it.
$items += @{ n='PlagueGrimoire'; W=15; H=16; t=6; dark='141808'; glow=@('ms','fl','wg')
  pal=@{ cv='5A5A2A'; pg='C8C898'; pgR='B0B080'; pgD='949466'; pgS='646444'; tx='7A7A50'; bl='8AA83A'; fl='1E1E14'; wg='D0E0C8'; ms='A8E040' }
  d={ param($g,$f)
    GOpen $g 6 'cv' 'pg' $true
    WB $g 3 9 4 10 '!bl'; WP $g 11 8 '!bl'; WB $g 9 10 10 11 '!bl'
    for ($k = 0; $k -lt 3; $k++) { $a = $f * [Math]::PI / 2 + $k * 2.1; $q = MAt 7.5 3.0 (2.6 + ($k % 2)) $a; WP $g $q[0] $q[1] '!fl'; WP $g $q[0] ($q[1] - 1) '!wg' }
    WP $g 7 (5 - ($f % 2)) '!ms' } }

# Sacrifice: crimson, a heart on its page with a dagger driven into it, the blood running off the
# book.
$items += @{ n='SacrificeGrimoire'; W=15; H=16; t=8; dark='1E0608'; glow=@('bl')
  pal=@{ cv='6A1018'; pg='E8D8C8'; pgR='D0BEAE'; pgD='AE9C8E'; pgS='7A6A60'; tx='8A7468'; ht='E0283A'; kn='D8DCE8'; hd='5A3A2A'; au='E0B040'; bl='C81A2A' }
  d={ param($g,$f)
    GOpen $g 6 'cv' 'pg' $false
    WL $g 2 8 5 8 '!tx'; WL $g 2 10 5 10 '!tx'; WL $g 2 12 4 12 '!tx'
    MStamp $g 9 8 @('hh.hh','hhhhh','.hhh.','..h..') @{ h='!ht' }; WP $g 9 8 '!htL'; WP $g 10 9 '!htL'
    WL $g 11 1 11 3 '!hd'; WL $g 10 4 12 4 '!au'; WL $g 11 5 11 8 '!kn'
    if ($f -lt 3) { WP $g 11 (12 + $f) '!bl' } else { WB $g 10 14 12 14 '!blD' } } }

# Swarm: pale covers, and a flock of tiny bats wheeling over the pages, wings beating.
$items += @{ n='SwarmGrimoire'; W=15; H=16; t=6; dark='141418'; glow=@('bt','bw')
  pal=@{ cv='8A8A9A'; pg='E8E8E0'; pgR='D0D0C8'; pgD='B0B0A8'; pgS='7A7A74'; tx='8A8A84'; bt='4A3A5E'; bw='A898C8' }
  d={ param($g,$f)
    GOpen $g 6 'cv' 'pg' $true
    for ($k = 0; $k -lt 3; $k++) { $a = $f * [Math]::PI / 6 + $k * 2 * [Math]::PI / 3; $q = MAt 7.5 2.6 3.6 $a; $up = (($f + $k) % 2) -eq 0
      $wi = $(if ($up) { -1 } else { 0 }); $wo = $(if ($up) { -2 } else { 1 }); WP $g $q[0] $q[1] '!bt'
      foreach ($sx in -1, 1) { WP $g ($q[0] + $sx) ($q[1] + $wi) '!bw'; WP $g ($q[0] + 2 * $sx) ($q[1] + $wo) '!bw' } } } }

# The Titan's: a book bound in stone banded with iron, a huge skull across both pages whose jaw
# drops open and shuts.
$items += @{ n='TitanGrimoire'; W=15; H=16; t=9; dark='121214'; glow=@('ey')
  pal=@{ cv='6A6A70'; ir='3A3A44'; pg='D8D0C0'; pgR='C0B8A8'; pgD='A09888'; pgS='6A6460'; tx='8A8478'; sk='4A4450'; ey='FF6A2A' }
  d={ param($g,$f)
    GOpen $g 5 'cv' 'pg' $false
    WL $g 0 7 0 8 '!ir'; WL $g 14 7 14 8 '!ir'; WL $g 0 10 0 11 '!ir'; WL $g 14 10 14 11 '!ir'
    $jaw = @(0,1,1,0)[$f]
    MStamp $g 3 5 @('.sssssss.','sssssssss','ss.sss.ss','ssesssess','sssssssss') @{ s='!sk'; e='!ey' }
    MStamp $g 4 (10 + $jaw) @('s.s.s.s','.sssss.') @{ s='!skD' } } }

# The Void's: black covers trimmed in violet, its pages a hole in the world with a slit-eyed eye in
# it looking about, shadowflame licking up off them.
$items += @{ n='VoidGrimoire'; W=15; H=16; t=7; dark='0A0610'; glow=@('ey','sf','sfH')
  pal=@{ cv='1E1428'; pg='2A1E3A'; pgR='221830'; pgD='1A1226'; pgS='100A18'; tx='3A2A50'; ey='E4CCFF'; pu='0A0610'; sf='8A3AE0'; sfH='E0B0FF'; tr='8A5AC8' }
  d={ param($g,$f)
    GOpen $g 6 'cv' 'pg' $false
    WL $g 0 7 0 12 '!tr'; WL $g 14 7 14 12 '!tr'
    $ex = @(0,1,0,-1)[$f]; WB $g 4 9 10 9 '!ey'; WB $g 5 8 9 8 '!ey'; WB $g 5 10 9 10 '!ey'; WB $g (6 + $ex) 8 (8 + $ex) 10 '!sf'; WP $g (7 + $ex) 9 '!pu'
    $rows = @( @('.f...f.','.ff.fh.','fhf.fhf'), @('..f..f.','.fh.ff.','fhf.fhf'), @('.f..f..','.ff.hf.','fhf.fhf'), @('f....f.','ff..fh.','fhf.fhf') )[$f]
    MStamp $g 4 3 $rows @{ f='!sf'; h='!sfH' } } }

# War: rust-red leather studded with iron, and two swords crossed, standing up out of its pages, a
# glint running up one blade.
$items += @{ n='WarGrimoire'; W=15; H=16; t=8; dark='1A0A08'; glow=@('gl')
  pal=@{ cv='7A2A1E'; st='5A5A64'; pg='E0D0B8'; pgR='C8B8A0'; pgD='A89880'; pgS='766A5A'; tx='8A7A64'; bl='C8CCD8'; au='E0B040'; gl='FFFFFF' }
  d={ param($g,$f)
    for ($i = 0; $i -le 5; $i++) { WP $g (4 + $i) (7 - $i) '!bl'; WP $g (5 + $i) (7 - $i) '!blD'; WP $g (10 - $i) (7 - $i) '!bl'; WP $g (11 - $i) (7 - $i) '!blD' }
    WP $g 9 2 '!blL'; WP $g 5 2 '!blL'
    GOpen $g 6 'cv' 'pg' $true
    WP $g 3 6 '!au'; WP $g 5 5 '!au'; WP $g 9 5 '!au'; WP $g 11 6 '!au'
    WP $g 0 8 '!st'; WP $g 0 11 '!st'; WP $g 14 8 '!st'; WP $g 14 11 '!st'
    $k = @(5,4,3,2)[$f]; WP $g (11 - $k) $k '!gl' } }

# ================================ DRONE KITS (the Tech Summoner) ================================
# Held like a pistol, drawn from ABOVE, nose to the right: four rotors on an X of arms is the drone
# everyone reads (side on, two masts and a blade read as a table). Each has its own body and gun.

# The first build: a small grey pod, a red camera eye at its nose that blinks.
$items += @{ n='ScoutDroneKit'; W=15; H=13; t=5; dark='12161C'; glow=@('ln')
  pal=@{ hl='A8B0BC'; rg='5A6270'; rt='E8EEF8'; ln='FF3A3A' }
  fr=@{ ln=@('FF3A3A','FF9A9A','FF3A3A','6A1A1A') }
  d={ param($g,$f)
    DQuad $g $f 7 6 5 4 'rgD' 'rg' 'rt'
    MGem $g 7.5 6.5 2.3 'hl'; WP $g 9 6 '!ln'; WP $g 9 7 '!lnD' } }

# Rapid fire: an olive body with an ammunition drum on its back, twin barrels out front, the
# muzzles flashing by turns.
$items += @{ n='RepeaterDroneKit'; W=17; H=13; t=4; dark='14160E'; glow=@('mz')
  pal=@{ hl='6A7A4A'; rg='3E4A2A'; rt='E0E8D0'; br='3A3E44'; am='D8B048'; mz='FFE07A' }
  d={ param($g,$f)
    DQuad $g $f 7 6 5 4 'rgD' 'rg' 'rt'
    WB $g 5 4 9 8 'hl'; WP $g 5 4 ''; WP $g 9 4 ''; WP $g 5 8 ''; WP $g 9 8 ''
    MGem $g 7.0 6.5 1.5 'am'
    WL $g 10 5 15 5 '!br'; WL $g 10 7 15 7 '!br'
    if ($f % 2) { WP $g 16 7 '!mz' } else { WP $g 16 5 '!mz' } } }

# Tesla: a copper coil round a charged ball on its back, two prongs at its nose and the spark
# jumping between them.
$items += @{ n='TeslaDroneKit'; W=16; H=13; t=5; dark='10141C'; glow=@('arc','bl')
  pal=@{ hl='5A6A8A'; rg='34405A'; rt='E0E8F8'; cu='C87A3A'; bl='A8E8FF'; arc='E0FFFF'; pr='C8C8D0' }
  fr=@{ bl=@('6AB0D0','A8E8FF','F0FFFF','A8E8FF') }
  d={ param($g,$f)
    DQuad $g $f 7 6 5 4 'rgD' 'rg' 'rt'
    WB $g 5 4 10 8 'hl'; WP $g 5 4 ''; WP $g 5 8 ''
    WC $g 7.5 6.5 1.0 2.3 { param($dx, $dy, $r) $(if (($dx + $dy) -gt 0) { '!cuD' } else { '!cu' }) }; WC $g 7.5 6.5 0 1.0 '!bl'
    WL $g 11 5 13 5 '!pr'; WL $g 11 7 13 7 '!pr'
    foreach ($q in @( @(@(14,5),@(14,6),@(14,7)), @(@(13,6),@(14,6)), @(@(14,5),@(15,6),@(14,7)), @() )[$f]) { WP $g $q[0] $q[1] '!arc' } } }

# Plasma: a dark round hull, its core glowing hotter and hotter, a heavy cannon out front.
$items += @{ n='PlasmaDroneKit'; W=17; H=13; t=6; dark='141014'; glow=@('pl','mz')
  pal=@{ hl='4A4458'; rg='2E2A38'; rt='E0DCE8'; br='2E2A34'; pl='FF6A3A'; mz='FFB07A' }
  fr=@{ pl=@('C83A2A','FF6A3A','FFB070','FF6A3A') }
  d={ param($g,$f)
    DQuad $g $f 7 6 5 4 'rgD' 'rg' 'rt'
    MGem $g 7.5 6.5 2.7 'hl'; WB $g 7 6 8 7 '!pl'
    WB $g 10 6 14 7 'br'; WP $g 15 6 '!mz'; WP $g 15 7 '!mzD'
    if ($f -eq 2) { WP $g 16 6 '!mz'; WP $g 16 7 '!mz' } } }

# Rail: a long hallowed body and two gold rails reaching far out front, a charge sliding down them.
$items += @{ n='RailDroneKit'; W=19; H=15; t=5; dark='14120A'; glow=@('ch','chD')
  pal=@{ hl='E0D8B8'; rg='8A7A4A'; rt='FFF8E8'; rl='C8A040'; ch='A8F0FF'; chD='4AA0C8' }
  d={ param($g,$f)
    DQuad $g $f 7 7 5 5 'rgD' 'rg' 'rt'
    WB $g 4 5 10 9 'hl'; WP $g 4 5 ''; WP $g 4 9 ''
    WL $g 10 6 18 6 '!rl'; WL $g 10 8 18 8 '!rlD'
    $x = 11 + 2 * $f; WP $g $x 7 '!ch'; WP $g ($x - 1) 7 '!chD' } }

# Missiles: a chlorophyte body with two launch tubes; a missile leaves the upper one on a flame.
$items += @{ n='MissileDroneKit'; W=17; H=15; t=6; dark='0C140A'; glow=@('ex')
  pal=@{ hl='5AA83A'; rg='2E5A22'; rt='E8F8E0'; pd='3A4A3A'; ms='F0F0E8'; nz='D83A2A'; ex='FFC860' }
  d={ param($g,$f)
    DQuad $g $f 7 7 5 5 'rgD' 'rg' 'rt'
    WB $g 4 6 10 8 'hl'; WP $g 4 6 ''; WP $g 4 8 ''
    WL $g 5 5 10 5 '!pd'; WL $g 5 9 10 9 '!pd'
    WL $g 8 9 10 9 '!ms'; WP $g 11 9 '!nz'
    $mx = @(10,12,14,16)[$f]; WL $g ($mx - 2) 5 $mx 5 '!ms'; WP $g ($mx + 1) 5 '!nz'
    if ($f -ge 1) { WP $g ($mx - 3) 5 '!ex' } } }

# The engineer's masterpiece: a sleek arrowhead of luminite, a stripe down its back, and a long
# cannon whose core charges cyan.
$items += @{ n='OmegaDroneKit'; W=20; H=15; t=5; dark='08100E'; glow=@('cr','crH')
  pal=@{ hl='3AA898'; rg='1E5A50'; rt='E8FFFA'; pn='1E2E30'; br='2A3438'; cr='4AD8FF'; crH='E0FFFF' }
  fr=@{ cr=@('2A90B0','4AD8FF','A8F4FF','4AD8FF') }
  d={ param($g,$f)
    DQuad $g $f 8 7 6 5 'rgD' 'rg' 'rt'
    MStamp $g 3 4 @('hhhhhh....','hhhhhhhhh.','hhhhhhhhhh','hhhhhhhhh.','hhhhhh....') @{ h='hl' }
    WL $g 4 6 9 6 '!pn'; WP $g 2 5 'hl'; WP $g 2 7 'hl'
    WL $g 13 6 18 6 '!br'; WB $g 10 6 11 6 '!cr'; WP $g 19 6 '!crH' } }
# ================================ LEGION STANDARDS (the Advanced Summoner) ================================
# Held like a pistol (no Item.staff), so they stand upright: a pole and what crowns it.

# The seed of the legion: a wooden crook with a lantern hanging from it, its glass lit by the wisp
# inside; the lantern sways.
$items += @{ n='WispLantern'; W=12; H=20; t=9; dark='1A120A'; glow=@('ws','wsH')
  pal=@{ wd='A07A50'; ir='4A4448'; gl='A8E0F0'; ws='3AB0F0'; wsH='FFFFFF' }
  d={ param($g,$f)
    LPole $g 2 3 19 'wd'; WL $g 3 2 5 1 '!wd'; WL $g 6 1 8 2 '!wd'
    $o = @(0,1,0,-1)[$f]
    WL $g 8 3 (8 + $o) 4 '!ir'
    $x = 6 + $o; MStamp $g $x 5 @('.iii.','i...i','i...i','i...i','i...i','iiiii') @{ i='!ir' }
    WB $g ($x + 1) 6 ($x + 3) 9 '!gl'
    MStamp $g ($x + 1) 6 @(@('.w.','wsw','.w.','...'), @('.w.','.w.','wsw','...'), @('...','.w.','wsw','.w.'), @('.w.','wsw','wsw','...'))[$f] @{ w='!ws'; s='!wsH' } } }

# Two wisps made a soldier: a bone pole with a skull at its top and a ghostly banner rippling
# from its crossbar, a ghost's face on it.
$items += @{ n='SpiritBanner'; W=12; H=20; t=8; dark='121A1E'; glow=@('cl','clD')
  pal=@{ bn='E0D8C0'; cl='A8E8F0'; clD='5AA8C0'; ey='2A5A6A'; sk='E8E0D0' }
  d={ param($g,$f)
    LPole $g 2 3 19 'bn'; MStamp $g 1 0 @('ss.','sss','s.s') @{ s='!sk' }; WP $g 3 1 '!skD'
    WL $g 4 3 11 3 '!bnD'
    for ($y = 4; $y -le 13; $y++) { $o = [int][Math]::Round(0.8 * [Math]::Sin(2 * [Math]::PI * $f / 4 + $y * 0.8) * (($y - 4) / 9))
      $x1 = 10 - $(if ($y -eq 13) { 3 } elseif ($y -eq 12) { 1 } else { 0 })
      for ($x = 5; $x -le $x1; $x++) { WP $g ($x + $o) $y $(if ($x -eq $x1 -or $y -ge 12) { '!clD' } else { '!cl' }) } }
    foreach ($q in @(@(6,7),@(8,7),@(7,9),@(7,10))) { $o = [int][Math]::Round(0.8 * [Math]::Sin(2 * [Math]::PI * $f / 4 + $q[1] * 0.8) * (($q[1] - 4) / 9)); WP $g ($q[0] + $o) $q[1] '!ey' } } }

# Soldier and wisp forged into matter: a cube of stone floats over the fork of a hellstone pole,
# the rune down its edge pulsing.
$items += @{ n='ConstructCore'; W=12; H=20; t=9; dark='1A0806'; glow=@('rn','cr')
  pal=@{ hs='5A2A22'; cr='FF7A2A'; st='8A8078'; rn='FFA040' }
  fr=@{ rn=@('C86A20','FFA040','FFE0A0','FFA040') }
  d={ param($g,$f)
    LPole $g 5 11 19 'hs'; WP $g 5 14 '!cr'; WP $g 6 17 '!cr'
    WL $g 2 9 4 11 '!hs'; WL $g 9 9 7 11 '!hsD'
    $o = @(0,-1,0,1)[$f]
    MStamp $g 2 (0 + $o) @('..ttt..','ttttttt','llltrrr','lllcrrr','lllcrrr','lllcrrr','.llcrr.','...c...') @{ t='!stL'; l='!st'; r='!stD'; c='!rn' } } }

# Construct and soldier collapse into a golem: a stone diamond at the top, two cores inside it
# circling each other as they fuse.
$items += @{ n='FusionMatrix'; W=12; H=20; t=6; dark='1A1418'; glow=@('c1','c2')
  pal=@{ st='9A8A8A'; in='2A1A2A'; c1='FFE0F8'; c2='E080C8' }
  d={ param($g,$f)
    LPole $g 5 10 19 'st'
    MDia $g 6 5 4 4 { param($u, $v) if ([Math]::Max([Math]::Abs($u), [Math]::Abs($v)) -ge 3) { if ($v -lt 0) { '!stL' } elseif ($v -gt 0) { '!stD' } else { '!st' } } else { '!in' } }
    $q = @(@(-1,0),@(0,-1),@(1,0),@(0,1))[$f]
    WP $g (6 + $q[0]) (5 + $q[1]) '!c1'; WP $g (6 - $q[0]) (5 - $q[1]) '!c2' } }

# Refined into arc energy: a hallowed lamp on a pole, a prism burning inside its cage, sparks
# jumping off its sides.
$items += @{ n='SentinelBeacon'; W=12; H=20; t=5; dark='14120A'; glow=@('pr','arc')
  pal=@{ hw='E0C860'; pr='8AF0A0'; arc='E0FFE8' }
  d={ param($g,$f)
    LPole $g 5 11 19 'hw'
    MStamp $g 2 0 @('...rr...','..rrrr..','.rrrrrr.','.c....c.','.c....c.','.c....c.','.c....c.','.c....c.','cccccccc','..cccc..') @{ r='hw'; c='!hwD' }
    MStamp $g 4 4 @('.pp.','pppp','pppp','.pp.') @{ p='!pr' }; WP $g 5 4 '!prL'; WP $g 4 5 '!prL'
    $arcs = @( @(@(1,4),@(0,5),@(1,6)), @(@(10,5),@(11,6),@(10,7)), @(@(0,6),@(1,7),@(11,4),@(10,5)), @() )[$f]
    foreach ($q in $arcs) { WP $g $q[0] $q[1] '!arc' } } }

# Bound to a spectre: a small shrine at the top of a spectre pole, a ghost light in its arched
# window, and a phantom lance hovering over it, flickering.
$items += @{ n='PhantomReliquary'; W=12; H=20; t=7; dark='0E1420'; glow=@('ln','lnD','gh')
  pal=@{ sp='8AB8E0'; rq='C8D0E0'; rf='4A5A80'; gh='B8F4FF'; ln='D8F8FF'; lnD='6AA8D0' }
  d={ param($g,$f)
    LPole $g 5 14 19 'sp'
    MStamp $g 3 6 @('..rr..','.rrrr.','rrrrrr','qqqqqq','qqggqq','qqggqq','qqggqq','qqqqqq') @{ r='!rf'; q='rq'; g='!gh' }
    $o = @(0,-1,0,1)[$f]; $k = $(if ($f -eq 3) { '!lnD' } else { '!ln' })
    WL $g 5 (1 + $o) 5 (4 + $o) $k; WL $g 6 (1 + $o) 6 (4 + $o) '!lnD'; WP $g 5 (0 + $o) $k; WP $g 4 (2 + $o) '!lnD'; WP $g 7 (2 + $o) '!lnD' } }

# The final fusion: a hole in the world on a luminite pole -- a black sun, its rim burning, its rays
# flickering, a bright point running round it.
$items += @{ n='SingularityCore'; W=12; H=20; t=6; dark='0A0812'; glow=@('acD','acH')
  pal=@{ lm='3AA898'; vd='06040C'; ac='E070F0'; acD='8A3AB0'; acH='FFE8FF' }
  d={ param($g,$f)
    LPole $g 5 11 19 'lm'; WL $g 4 10 7 10 '!lmL'
    $k0 = $(if ($f % 2) { [Math]::PI / 4 } else { 0 })
    for ($k = 0; $k -lt 4; $k++) { $a = $k0 + $k * [Math]::PI / 2 - [Math]::PI / 2; if ($k -eq 1 -and $f % 2 -eq 0) { continue }; foreach ($r in 4.4, 5.2) { MPol $g 6.0 5.6 $r $a '!acD' } }
    WC $g 6.0 5.6 3.0 3.9 '!ac'
    WC $g 6.0 5.6 0 3.0 '!vd'
    $q = MAt 6.0 5.6 3.4 ($f * [Math]::PI / 2 - 2.0); WP $g $q[0] $q[1] '!acH' } }

# ================================ KEEPSAKES OF THE OLD PACK (D-053) ================================
# They summon nothing now: a carved head on a short pole, and the faintest glow left in its eyes.

# The wolf: grey, ears up, fangs bared.
$items += @{ n='WolfFangTotem'; W=11; H=19; t=12; dark='14161A'; glow=@('ey')
  pal=@{ wd='6A5A48'; gy='8A909A'; fg='F0ECE0'; ey='8AE0FF' }
  fr=@{ ey=@('4A8AA0','8AE0FF','4A8AA0','2A5A70') }
  d={ param($g,$f)
    LPole $g 4 9 18 'wd'
    MStamp $g 1 0 @('g.......g','gg.....gg','ggggggggg','gegg.ggeg','.ggggggg.','..ggggg..','..fgggf..','...ggg...') @{ g='gy'; e='!ey'; f='!fg' } } }

# The boar: bristled brown hide, tusks curling up, a broad snout.
$items += @{ n='BoarhideTotem'; W=11; H=19; t=12; dark='1A100A'; glow=@('ey')
  pal=@{ wd='6A5A48'; hd='7A4A2A'; sn='C88A6A'; tk='F4F0E0'; ey='FFB040'; wr='C8A060' }
  fr=@{ ey=@('A06020','FFB040','A06020','6A3A10') }
  d={ param($g,$f)
    LPole $g 4 9 18 'wd'; WB $g 4 11 5 12 '!wr'
    MStamp $g 0 1 @('.hhhhhhhhh.','hhhhhhhhhhh','hhehhhhheh.','t.hhhhhhh.t','t.hsssssh.t','.thsnsnsht.','...sssss...') @{ h='hd'; e='!ey'; t='!tk'; s='sn'; n='!snD' } } }

# The raptor: its sickle claw, curling up and over from a scaled toe to a point, an amber stone set
# where it meets the pole.
$items += @{ n='RaptorTalon'; W=11; H=19; t=12; dark='14100A'; glow=@('st')
  pal=@{ wd='6A5A48'; sc='4A6A3A'; cw='F0E6CC'; st='FFB840' }
  fr=@{ st=@('C08020','FFB840','C08020','8A5A18') }
  d={ param($g,$f)
    LPole $g 6 10 18 'wd'
    MArc $g 4.6 7.2 2.2 5.4 (-[Math]::PI) (0.32 * [Math]::PI) { param($dx, $dy, $r)
      $an = [Math]::Atan2($dy, $dx); if ($an -lt -[Math]::PI + 0.01) { $an += 2 * [Math]::PI }
      $s = ($an + [Math]::PI) / (1.32 * [Math]::PI); if ($s -lt 0 -or $s -gt 1) { return '' }
      if ($r -gt 2.2 + 0.8 + 2.4 * $s) { return '' }
      if ($s -gt 0.82) { '!sc' } elseif ($r -lt 2.9) { '!cwD' } elseif ($r -gt 2.2 + 0.1 + 2.4 * $s) { '!cwL' } else { '!cw' } }
    WB $g 6 10 7 10 '!st' } }

# The bear: a broad dark head, round ears, a pale muzzle.
$items += @{ n='UrsineTotem'; W=11; H=19; t=12; dark='140C08'; glow=@('ey')
  pal=@{ wd='6A5A48'; br='5A3A22'; mz='B89470'; ns='1E1410'; ey='FFD060' }
  fr=@{ ey=@('A08030','FFD060','A08030','6A5020') }
  d={ param($g,$f)
    LPole $g 4 9 18 'wd'
    MStamp $g 0 0 @('bb.....bb.','bbbbbbbbbb','.bbbbbbbb.','.bebbbbeb.','.bbmmmmbb.','.bbmnnmbb.','..bmmmmb..','...bbbb...') @{ b='br'; e='!ey'; m='mz'; n='!ns' } } }

# The sabertooth: a tawny great cat, two long fangs.
$items += @{ n='SabertoothFang'; W=11; H=19; t=12; dark='1A1008'; glow=@('ey')
  pal=@{ wd='6A5A48'; tw='C89050'; dk='6A4020'; fg='F8F4E8'; ey='C8FF6A' }
  fr=@{ ey=@('7AA040','C8FF6A','7AA040','4A6A20') }
  d={ param($g,$f)
    LPole $g 4 9 18 'wd'
    MStamp $g 0 0 @('t.......t','tt.....tt','ttttttttt','tettdttet','.ttdddtt.','..ttttt..','..f...f..','..f...f..') @{ t='tw'; e='!ey'; d='!dk'; f='!fg' } } }

# The wyvern: a horned blue-violet head, horns sweeping back.
$items += @{ n='Wyrmcaller'; W=11; H=19; t=12; dark='0C0A18'; glow=@('ey')
  pal=@{ wd='6A5A48'; wy='5A5AB8'; hn='E0D8F0'; ey='FF7AE0' }
  fr=@{ ey=@('A04A90','FF7AE0','A04A90','6A2A60') }
  d={ param($g,$f)
    LPole $g 4 9 18 'wd'
    MStamp $g 0 0 @('h.......h','.h.....h.','..wwwww..','.wwwwwww.','.weww.ew.','..wwwww..','...www...','...www...') @{ h='!hn'; w='wy'; e='!ey' } } }

# ================================ THE TAMER'S WHISTLE ================================
# A bone whistle: the mouthpiece, the round chamber, the window -- and, blown, a note rising from
# the window.
$items += @{ n='TamerWhistle'; W=12; H=12; t=8; dark='1A120A'; glow=@('nt')
  pal=@{ bn='E8DCC0'; wn='2A1A10'; nt='FFE07A' }
  d={ param($g,$f)
    WB $g 0 5 6 6 'bn'; WC $g 8.5 7.5 0 3.2 'bn'
    WB $g 4 5 5 5 '!wn'
    $y = @(2,1,0,0)[$f]; $x = 3 + @(0,0,1,1)[$f]; $k = $(if ($f -eq 3) { '!ntD' } else { '!nt' })
    MStamp $g $x $y @('.n','.n','nn') @{ n=$k } } }

# ---------------------------------------------------------------------------------------------
$Only = $env:ETERNIA_ONLY
# As gen_magic.ps1: lit tops pushed toward warm white, one rim tone per material, near-twin
# colours folded into one.
$lightK = 0.50; $rimK = @(0.76, 0.76); $mergeT = 10
$made = @()
# Redrawn one by one with codixel (D-069): a sprite that a design in tools/weapons writes belongs to
# gen_weapons.js and is skipped here.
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
  $sheet.Save((Join-Path $summ ($s.n + ".png")), [System.Drawing.Imaging.ImageFormat]::Png)
  $made += @{ N=$s.n; B=$sheet; F=4; FH=[int]($sheet.Height / 4) }
  Write-Host ("  {0,-24} {1}x{2} a frame   (`"{0}`", 4, {3})," -f $s.n, $sheet.Width, ($sheet.Height / 4), $s.t)
}
$prev = Join-Path $env:TEMP "eternia_summon_items_preview.png"
WPreview $made $prev 3
foreach ($m in $made) { $m.B.Dispose() }
Write-Host ("{0} summoner weapons (preview: {1})" -f $made.Count, $prev)
