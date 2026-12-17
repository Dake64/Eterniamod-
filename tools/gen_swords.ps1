$ErrorActionPreference = "Stop"

# tools/gen_swords.ps1 -- the Swordsman's blades, the Bloodletter and the two Soulforged sabres.
#
# D-060 (2026-12-11): every weapon has its OWN design. The owner, looking at the old set: all
# twenty were one katana recoloured (one profile function, a material palette -- D-029). Now each
# blade is drawn by hand from its name and what its mechanic does: a butcher's saw, a duellist's
# rapier, a jawbone sabre, a funeral blade through a ring of runes... and each one moves: a drop
# of blood falls, a glint climbs, a rune smoulders, light flows (4 frames, stacked; the code side
# is Content/Systems/WeaponAnimationSystem.cs, the same two lines ExampleMod's soul uses).
#
# Drawn on weapon-kit.ps1's diagonal lattice: a = along the blade (pommel 0 -> point 2N-2),
# b = across it (+ toward the edge, down-right; - toward the spine, up-left, where the light is).
# Sizes stay where the owner's 2026-09-11 screenshot put them (56-80 texture px a side; the
# vanilla Katana is 50, Muramasa 64, Breaker Blade 80): SwordSpriteSourceSmokeTest measures frame 0.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_swords.ps1

. (Join-Path $PSScriptRoot "weapon-kit.ps1")
$repoRoot = Split-Path -Parent $PSScriptRoot
$warrior = Join-Path $repoRoot "Content\Items\Weapons\Warrior"
$promo   = Join-Path $repoRoot "Content\Items\Weapons\Promotion"
$boss    = Join-Path $repoRoot "Content\Items\Weapons\Boss"

# ============================== TRAINING BLADE (28) ==============================
# A practice sword of oak (a bokken): curved like the real thing, nicked from the yard, a cotton
# wrap, a leather guard; a red tassel on the pommel swings.
function TrainingK($a,$b,$f){
  $ab = [Math]::Abs($b)
  if ($a -ge 10 -and $a -le 11 -and $ab -le 1) { return 'woodD' }
  if ($a -ge 12 -and $a -le 21 -and $ab -le 1) { if ((WMod ($a + $b) 4) -lt 2) { return 'wrap' }; return 'wrapD' }
  if ($a -ge 22 -and $a -le 23 -and $ab -le 3) { if ($b -le -2) { return 'hideL' }; return 'hide' }
  if ($a -ge 24 -and $a -le 53) {
    $u = ($a - 24) / 29.0; $c = 1.0 * [Math]::Sin([Math]::PI * $u)
    $sp = $c - 1.6; $ed = $c + 1.6
    if ($a -gt 48) { $q = ($a - 48) * 0.5; $sp += $q; $ed -= $q * 0.6 }
    if ($b -ge $sp -and $b -le $ed) {
      if (($a -eq 33 -or $a -eq 41) -and $b -ge $ed - 0.6) { return '' }
      if ($b -le $sp + 0.6) { return 'woodL' }
      if ($b -ge $ed - 0.6) { return 'woodD' }
      if ([Math]::Abs($b - $c) -lt 0.6 -and (($a -ge 27 -and $a -le 32) -or ($a -ge 37 -and $a -le 44))) { return 'grain' }
      return 'wood'
    }
  }
  return ''
}
function Training($f){
  $g = WLat 28 ${function:TrainingK} $f
  $cx = @(4,5,6,5)[$f]
  WPut $g 5 23 'cord'; WPut $g $cx 24 'cord'
  WPut $g ($cx - 1) 25 'tassel'; WPut $g $cx 25 'tassel'; WPut $g ($cx + 1) 25 'tasselD'; WPut $g ($cx - 1) 26 'tasselD'; WPut $g ($cx + 1) 26 'tasselD'
  return ,(WOutline $g @())
}
$palTraining = @{ woodL='D0A468'; wood='A87642'; woodD='6A4630'; grain='84562E'; wrap='EAE2CE'; wrapD='9E968E'; hide='5A3A26'; hideL='82583A'
  cord='3A2A22'; tassel='D0403A'; tasselD='8E2236' }

# ============================== SERRATED IRON BLADE (30) ==============================
# A butcher's saw: a broad iron slab, straight spine, a cleaver's clipped end, big raked teeth
# down the edge with blood on the ones near the end, a streak of rust, a hole to hang it by.
# A drop of blood gathers on the last tooth and falls.
function SerratedK($a,$b,$f){
  if ($a -ge 3 -and $a -le 5 -and [Math]::Abs($b) -le 2) { if ($b -lt 0) { return 'ironL' }; return 'ironD' }
  if ($a -ge 6 -and $a -le 16 -and [Math]::Abs($b) -le 1) { if (($a % 4) -eq 1) { return 'wrap' }; if ($b -lt 0) { return 'leathL' }; if ($b -gt 0) { return 'leathD' }; return 'leath' }
  if ($a -ge 17 -and $a -le 19 -and $b -ge -6 -and $b -le 5) { if ($b -le -5) { return 'ironL' }; if ($b -ge 4) { return 'ironD' }; return 'bolster' }
  if ($a -ge 20) {
    $endA = 56 - [Math]::Floor(($b + 5) / 2)
    if ($a -gt $endA) { return '' }
    $edge = 3
    if ($a -ge 22 -and $a -le $endA - 1) { $edge = 3 + @(3,2,1,0)[($a - 22) % 4] }
    if ($b -lt -5 -or $b -gt $edge) { return '' }
    if ($b -gt 3) { if ($a -ge 38 -and $b -ge 5) { return 'blood' }; return 'tooth' }
    if ($b -eq 3) { if ($a -ge 44) { return 'blood' }; return 'edge' }
    if ($b -eq 2) { return 'ironD' }
    if ($b -le -5) { return 'ironL' }
    $rs = [Math]::Sin($a * 1.7) * 0.8
    if ($a -ge 24 -and $a -le 33 -and $b -le -2 + $rs -and $b -ge -4) { if ($b -le -3 -and $a -ge 26 -and $a -le 31) { return 'rustD' }; return 'rust' }
    if ($a -ge 39 -and $a -le 43 -and $b -ge -1 -and $b -le 1 + $rs) { return 'rust' }
    if ($b -eq -4) { return 'ironM' }
    return 'iron'
  }
  return ''
}
function Serrated($f){
  $g = WLat 30 ${function:SerratedK} $f
  WPut $g 21 6 'hole'; WPut $g 22 6 'hole'; WPut $g 21 7 'hole'; WPut $g 22 7 'hole'; WPut $g 23 7 'ironL'; WPut $g 22 8 'ironL'; WPut $g 23 8 'ironL'
  $drop = @(@(,@(46,6)), @(@(46,6),@(47,7)), @(@(47,7),@(48,8)), @(,@(49,9)))[$f]
  foreach ($p in $drop) { WPutAB $g $p[0] $p[1] 'drop' }
  return ,(WOutline $g @('drop'))
}
$palSerrated = @{ ironL='C8CCD2'; ironM='9EA4AE'; iron='868C98'; ironD='5C6270'; edge='E6E8EA'; bolster='6E7480'
  leath='6A4428'; leathL='8E5E36'; leathD='4A2C1E'; wrap='2E2A2C'; rust='A05C2E'; rustD='6E3A22'; tooth='BCC0C6'; blood='B0202C'; hole='1A181E'; drop='D8343E' }

# ============================== SILVERLIGHT RAPIER (34) ==============================
# A duellist's rapier: a long needle of a blade, a domed cup with long quillons, a knuckle bow
# down to a pommel set with a pale stone, a wire grip. A glint climbs the blade and bursts into
# a star at the point.
function RapierK($a,$b,$f){
  if ($a -ge 2 -and $a -le 6) { $w = @(1,2,2,2,1)[$a - 2]; if ([Math]::Abs($b) -le $w) { if ($a -eq 4 -and $b -eq 0) { return 'gem' }; if ($b -lt 0) { return 'silvL' }; if ($b -gt 0) { return 'silvD' }; return 'silv' } }
  if ($a -ge 7 -and $a -le 16 -and [Math]::Abs($b) -le 1) { if ((WMod ($a + $b) 4) -lt 2) { return 'wire' }; return 'wireL' }
  if ($a -ge 17 -and $a -le 22) { $w = @(2,4,5,6,6,6)[$a - 17]; if ([Math]::Abs($b) -le $w) { if ($a -eq 22) { return 'cupRim' }; if ($b -le -3) { return 'cupL' }; if ($b -ge 3) { return 'cupD' }; return 'cup' } }
  if ($a -ge 23 -and $a -le 24 -and [Math]::Abs($b) -le 10) { if ([Math]::Abs($b) -ge 9) { return 'silvL' }; return 'silv' }
  if ($a -ge 22 -and $a -le 25 -and [Math]::Abs($b) -ge 9 -and [Math]::Abs($b) -le 10) { return 'silv' }
  if ($a -ge 25 -and $a -le 27 -and [Math]::Abs($b) -le 1) { return 'silvD' }
  if ($a -ge 28 -and $a -le 64) {
    $w = 1; if ($a -gt 56) { $w = 0 }
    if ([Math]::Abs($b) -le $w) {
      if ([Math]::Abs($a - (31 + $f * 9)) -le 1) { return 'glint' }
      if ($b -lt 0) { return 'bladeL' }; if ($b -gt 0) { return 'blade' }; return 'shine'
    }
  }
  if ($a -ge 5 -and $a -le 18) { $c = 3.2 + 3.6 * [Math]::Sin([Math]::PI * ($a - 4) / 16.0); if ([Math]::Abs($b - $c) -le 0.9) { return 'silv' } }
  return ''
}
function Rapier($f){
  $g = WLat 34 ${function:RapierK} $f
  $gl = 31 + $f * 9
  if ($f -lt 3) { WPutAB $g $gl 2 'spark'; WPutAB $g $gl -2 'spark' }
  else { WPutAB $g 65 1 'spark'; WPutAB $g 65 -1 'spark'; WPutAB $g 66 0 'glint'; WPutAB $g 63 1 'spark'; WPutAB $g 63 -1 'spark' }
  return ,(WOutline $g @('spark','glint'))
}
$palRapier = @{ silv='B8C2D0'; silvL='E6ECF4'; silvD='7A869C'; gem='8FD8FF'; wire='3C4864'; wireL='8A98B6'
  cup='C8D2DE'; cupL='F2F4F8'; cupD='8490A8'; cupRim='FFFFFF'; bladeL='DEE6EE'; blade='98A6BC'; shine='FFFFFF'; glint='FFFFFF'; spark='BFE8FF' }

# ============================== HUNTER'S WARBLADE (30) ==============================
# A hunter's machete: wider toward the point, a gut hook bitten into the spine, a blood groove;
# an antler grip bound with cord, a brass bolster; a claw charm swings from the pommel.
function HunterK($a,$b,$f){
  $ab = [Math]::Abs($b)
  if ($a -ge 8 -and $a -le 10 -and $ab -le 2 - [int]($a -ne 9)) { return 'antlerD' }
  if ($a -ge 11 -and $a -le 20 -and $ab -le 1) { if ($a -eq 13 -or $a -eq 17) { return 'cord' }; if ($b -lt 0) { return 'antlerL' }; return 'antler' }
  if ($a -ge 21 -and $a -le 22 -and $ab -le 3) { if ($b -le -2) { return 'brassL' }; return 'brass' }
  if ($a -ge 23 -and $a -le 57) {
    $sp = -3; $ed = 2 + [Math]::Floor(($a - 23) * 0.08)
    if ($a -ge 45 -and $a -le 47) { $sp = -1 }
    if ($a -gt 51) { $sp = -3 + ($a - 51) * 1.1 }
    if ($a -gt 54) { $ed = $ed - ($a - 54) * 1.0 }
    if ($b -ge $sp -and $b -le $ed) {
      if ($b -ge $ed - 0.5) { return 'edge' }
      if ($b -le $sp + 0.5) { return 'steelL' }
      if ($b -eq -1 -and $a -ge 26 -and $a -le 42) { return 'groove' }
      if ($b -ge $ed - 1.5) { return 'steelD' }
      return 'steel'
    }
  }
  return ''
}
function Hunter($f){
  $g = WLat 30 ${function:HunterK} $f
  $cx = @(4,5,4,3)[$f]
  WPut $g 4 26 'cord'; WPut $g $cx 27 'bead'; WPut $g $cx 28 'claw'; WPut $g ($cx + 1) 28 'claw'; WPut $g ($cx + 1) 27 'clawD'
  return ,(WOutline $g @())
}
$palHunter = @{ antler='C8B48C'; antlerL='E6D8B6'; antlerD='8C7858'; cord='4A2E1E'; brass='B08A3A'; brassL='E0C06A'
  steel='6E7E6C'; steelL='AAB8A2'; steelD='46544C'; edge='DCE6D2'; groove='3C4A46'; claw='F0E8D2'; clawD='B8A888'; bead='B82C2C' }

# ============================== CORRUPTOR'S RIPPER (34) ==============================
# Grown, not forged: a wavy blade of Corruption flesh with spines raked along its back and a vein
# of cursed fire down its heart that pulses toward the point; an eye in the guard that blinks;
# cursed flame licks off the tip.
function CorruptK($a,$b,$f){
  $ab = [Math]::Abs($b)
  if ($a -ge 4 -and $a -le 7 -and $ab -le 2 - [int]($a -eq 4 -or $a -eq 7)) { if ($a -eq 6 -and $b -eq 0) { return 'pus' }; return 'flesh' }
  if ($a -ge 8 -and $a -le 19 -and $ab -le 1) { if ((WMod $a 3) -eq 0) { return 'sinew' }; if ($b -lt 0) { return 'fleshL' }; return 'flesh' }
  if ($a -ge 20 -and $a -le 24) {
    $w = @(3,4,4,4,3)[$a - 20]
    if ($ab -le $w) {
      if ($a -ge 21 -and $a -le 23 -and $ab -le 1) { if ($f -eq 2) { return 'lid' }; if ($a -eq 22) { return 'pupil' }; return 'iris' }
      if ($ab -ge $w - 0.5) { return 'fleshD' }; if ($b -lt 0) { return 'fleshL' }; return 'flesh'
    }
  }
  if ($a -ge 25 -and $a -le 63) {
    $c = 0.9 * [Math]::Sin(($a - 25) * 0.5)
    $sp = $c - 2.4; $ed = $c + 2.4
    if ($a -gt 55) { $q = ($a - 55) * 0.3; $sp += $q; $ed -= $q }
    $m = WMod ($a - 27) 7
    if ($a -le 54 -and $m -le 2) { $sp -= 0.3 + $m * 0.9 }
    if ($b -ge $sp -and $b -le $ed) {
      if ([Math]::Abs($b - $c) -lt 0.6 -and $a -le 58) { if ((WMod ($a - 25 - $f * 4) 16) -lt 3) { return 'veinHot' }; return 'vein' }
      if ($b -lt $c - 2.6) { return 'spike' }
      if ($b -le $c - 1.9) { return 'purpL' }
      if ($b -ge $ed - 0.6) { return 'edgeP' }
      if ($b -gt $c) { return 'purpD' }
      return 'purp'
    }
  }
  return ''
}
function Corrupt($f){
  $g = WLat 34 ${function:CorruptK} $f
  $fl = @(@(@(64,0,'flame'),@(65,-1,'flameHot')), @(@(64,0,'flameHot'),@(66,0,'flame')), @(@(64,0,'flame'),@(65,1,'flameHot')), @(@(64,0,'flameHot'),@(65,-1,'flame'),@(66,0,'flame')))[$f]
  foreach ($p in $fl) { WPutAB $g $p[0] $p[1] $p[2] }
  return ,(WOutline $g @('flame','flameHot'))
}
$palCorrupt = @{ flesh='5A3868'; fleshL='80549A'; fleshD='3A2048'; sinew='2A1430'; pus='C2F048'; pupil='160818'; iris='A6F03A'; lid='4A2A5A'
  purp='6A3C8C'; purpL='9C6CC0'; purpD='44245C'; edgeP='C6A6E2'; spike='3A1E4C'; vein='74C828'; veinHot='E8FF8A'; flame='A8F83A'; flameHot='F2FFC4' }

# ============================== DREAD REAVER (36) ==============================
# A falx: a war scythe's blade on a sword's long chain-bound grip, hooking forward; its inner
# edge holds a crimson glow that breathes.
function DreadK($a,$b,$f){
  $ab = [Math]::Abs($b)
  if ($a -ge 3 -and $a -le 5 -and $ab -le 1 - [int]($a -eq 3)) { return 'ironL' }
  if ($a -ge 6 -and $a -le 24 -and $ab -le 1) { $m = WMod $a 4; if ($m -eq 0) { return 'chainL' }; if ($m -eq 1) { return 'chain' }; return 'grip' }
  if ($a -ge 25 -and $a -le 26 -and $ab -le 2) { if ($b -lt 0) { return 'ironL' }; return 'iron' }
  if ($a -ge 27 -and $a -le 66) {
    $u = ($a - 27) / 39.0; $c = 6.0 * $u * $u
    $sp = $c - 2.4; $ed = $c + 2.2
    if ($u -gt 0.8) { $q = ($u - 0.8) / 0.2; $sp += $q * 2.8; $ed -= $q * 1.6 }
    if ($b -ge $sp -and $b -le $ed) {
      if ($b -ge $ed - 0.6) { return 'dread' }
      if ($b -le $sp + 0.6) { return 'redL' }
      if ($b -ge $ed - 1.6) { return 'redD' }
      return 'red'
    }
  }
  return ''
}
function Dread($f){ $g = WLat 36 ${function:DreadK} $f; return ,(WOutline $g @('dread')) }
$palDread = @{ grip='2A2228'; chain='5E5A66'; chainL='94909C'; iron='4A464E'; ironL='7A7680'; red='6E1A26'; redL='9E3240'; redD='46101C'; dread='A01828' }
$dreadFrames = @('7A1222','B01C2E','EC3A4C','B01C2E')

# ============================== THORNRENDER (34) ==============================
# A briar grown into a blade: two strands of wood braided, long thorns off both sides raked
# toward the point, a rose blooming at the guard, a vine grip. Sap gathers on a thorn and falls.
function ThornK($a,$b,$f){
  $ab = [Math]::Abs($b)
  if ($a -ge 4 -and $a -le 6 -and $ab -le 2 - [int]($a -ne 5)) { return 'barkD' }
  if ($a -ge 7 -and $a -le 18 -and $ab -le 1) { if ((WMod ($a + 2 * $b) 4) -lt 2) { return 'vine' }; return 'vineD' }
  if ($a -ge 23 -and $a -le 61) {
    $sp = -2.5; $ed = 2.5
    if ($a -gt 53) { $q = ($a - 53) * 0.32; $sp += $q; $ed -= $q }
    $m = WMod ($a - 26) 8
    if ($a -le 54 -and $m -le 2) { if ((WMod ([Math]::Floor(($a - 26) / 8)) 2) -eq 0) { $sp -= 0.6 + $m * 1.0 } else { $ed += 0.6 + $m * 1.0 } }
    if ($b -ge $sp -and $b -le $ed) {
      if ($b -lt -2.6 -or $b -gt 2.6) { if ($b -lt -4.2 -or $b -gt 4.2) { return 'thornTip' }; return 'thorn' }
      if ((WMod ([Math]::Floor(($a + 2 * $b) / 3)) 2) -eq 0) { if ($b -lt 0) { return 'barkL' }; return 'bark' }
      if ($b -lt 0) { return 'bark' }; return 'barkD'
    }
  }
  return ''
}
function Thorn($f){
  $g = WLat 34 ${function:ThornK} $f
  WStamp $g 8 21 @('.RRd.', 'RdRRd', 'RRcRd', 'dRRdd', '.ddd.') @{ 'R'='rose'; 'd'='roseD'; 'c'='roseC' }
  WPut $g 7 25 'leaf'; WPut $g 6 25 'leaf'; WPut $g 13 21 'leaf'; WPut $g 13 20 'leaf'
  $drop = @(@(,@(20,18)), @(@(20,18),@(20,19)), @(,@(20,20)), @(,@(20,22)))[$f]
  foreach ($p in $drop) { WPut $g $p[0] $p[1] 'sap' }
  return ,(WOutline $g @('sap'))
}
$palThorn = @{ bark='5E4A2E'; barkL='8C7246'; barkD='3A2C1E'; vine='4E6E2E'; vineD='2C4420'; thorn='6E5E3C'; thornTip='CCBC92'
  rose='C82C3C'; roseD='7E1628'; roseC='48101A'; leaf='4E8A2E'; sap='C02432' }

# ============================== REVENITE CLEAVER (34) ==============================
# An executioner's blade of revenite steel, flaring toward a squared end, a long two-hand grip,
# a crossguard with parrying hooks; three nuggets of the ore set down its flat glow in turn -- the
# revenant's heartbeat -- and all at once.
function ReveniteK($a,$b,$f){
  $ab = [Math]::Abs($b)
  if ($a -ge 3 -and $a -le 5 -and $ab -le 2) { if ($b -lt 0) { return 'metalL' }; return 'metalD' }
  if ($a -ge 6 -and $a -le 20 -and $ab -le 1) { if ((WMod $a 6) -eq 2) { return 'ring' }; if ($b -lt 0) { return 'gripL' }; return 'grip' }
  if ($a -ge 21 -and $a -le 22 -and $ab -le 5) { if ($b -le -4) { return 'metalL' }; return 'metal' }
  if ($a -eq 23 -and $ab -ge 4 -and $ab -le 5) { return 'metal' }
  if ($a -ge 24 -and $a -le 61) {
    $sp = -2 - [Math]::Floor(($a - 24) * 0.06); $ed = 2 + [Math]::Floor(($a - 24) * 0.075)
    $end = 61 - [Math]::Floor(($b + 4) * 0.7)
    if ($a -gt $end) { return '' }
    if ($b -ge $sp -and $b -le $ed) {
      foreach ($oa in 33, 43, 53) { $da = [Math]::Abs($a - $oa); if ($da + $ab -le 2) { $i = [int](($oa - 33) / 10); $lit = ($i -eq $f -or $f -eq 3); if ($da + $ab -eq 0) { if ($lit) { return 'oreHot' }; return 'oreLit' }; if ($lit) { return 'oreLit' }; return 'ore' } }
      if ($b -ge $ed - 0.5) { return 'edge' }
      if ($b -le $sp + 0.5) { return 'steelL' }
      if ($b -ge $ed - 1.5) { return 'steelD' }
      return 'steel'
    }
  }
  return ''
}
function Revenite($f){ $g = WLat 34 ${function:ReveniteK} $f; return ,(WOutline $g @()) }
$palRevenite = @{ metal='5A6A62'; metalL='8E9E94'; metalD='3A4640'; grip='2A2420'; gripL='4C4036'; ring='B08A3A'
  steel='3A6A48'; steelL='66A074'; steelD='22422E'; edge='A4DCB0'; ore='2E8C7A'; oreLit='5AD8BC'; oreHot='D8FFF4' }

# ============================== MOLTEN GUTRIPPER (34) ==============================
# Knapped obsidian, its edge flaked like a flint, cracked through with running lava; a hellstone
# grip with glowing seams, a guard of two horns. Lava drips off the edge near the point.
function MoltenK($a,$b,$f){
  $ab = [Math]::Abs($b)
  if ($a -ge 4 -and $a -le 6 -and $ab -le 1) { return 'hellD' }
  if ($a -ge 7 -and $a -le 18 -and $ab -le 1) { if ((WMod $a 4) -eq 1) { if ($b -eq 0) { return 'lava' }; return 'hellD' }; if ($b -lt 0) { return 'hellL' }; return 'hell' }
  if ($a -ge 19 -and $a -le 20 -and $ab -le 3) { if ($b -lt 0) { return 'hellL' }; return 'hellD' }
  if ($a -ge 21 -and $a -le 61) {
    $sp = -3; $ed = 3
    if ((WMod ($a * 7) 5) -lt 2) { $ed = 2 }
    if ((WMod ($a * 3) 7) -lt 1) { $sp = -2 }
    if ($a -gt 52) { $q = ($a - 52) * 0.36; $sp += $q; $ed -= $q }
    if ($b -ge $sp -and $b -le $ed) {
      $crack = [Math]::Round(1.3 * [Math]::Sin(($a - 21) * 0.33))
      if ([Math]::Abs($b - $crack) -lt 0.6 -and $a -ge 24 -and $a -le 54 -and (WMod $a 9) -ne 0) { if ((WMod ($a - 24 - $f * 5) 20) -lt 4) { return 'lavaHot' }; return 'lava' }
      if ($b -ge $ed - 0.5) { return 'glass' }
      if ($b -le $sp + 0.5) { return 'obsL' }
      if ($b -gt 0) { return 'obsD' }
      return 'obs'
    }
  }
  return ''
}
function Molten($f){
  $g = WLat 34 ${function:MoltenK} $f
  foreach ($p in @(@(8,21),@(7,20),@(7,19),@(8,18))) { WPut $g $p[0] $p[1] 'horn' }
  foreach ($p in @(@(12,25),@(13,25),@(14,24),@(15,24))) { WPut $g $p[0] $p[1] 'hornD' }
  $drop = @(@(,@(29,8)), @(@(29,8),@(29,9)), @(,@(29,10)), @(,@(29,12)))[$f]
  foreach ($p in $drop) { WPut $g $p[0] $p[1] 'drip' }
  return ,(WOutline $g @('lava','lavaHot','drip'))
}
$palMolten = @{ hell='6A2A1A'; hellL='904022'; hellD='3E160E'; lava='FF7A20'; lavaHot='FFE07A'; obs='2A1E36'; obsL='4E3E66'; obsD='160E20'; glass='9C8AC4'
  horn='CCB89C'; hornD='8A7458'; drip='FF9A30' }

# ============================== QUICKSILVER FANG (28) ==============================
# A fang of living mercury: short, thick at the root, hooking back like a canine; a mirror's
# dark band down its middle, a ripple running along its edge; a ring guard; a bead of mercury
# drips from the point.
function QuickK($a,$b,$f){
  $ab = [Math]::Abs($b)
  if ($a -ge 5 -and $a -le 7 -and $ab -le 1) { return 'silver' }
  if ($a -ge 8 -and $a -le 14 -and $ab -le 1) { if ((WMod $a 4) -eq 0) { return 'silver' }; if ($b -lt 0) { return 'gripL' }; return 'grip' }
  if ($a -ge 18 -and $a -le 46) {
    $u = ($a - 18) / 28.0; $c = -3.0 * $u * $u
    $hw = 2.8 * (1 - $u) + 0.3
    $rip = 0; if ((WMod ($a - 18 - $f * 3) 9) -lt 2 -and $u -lt 0.85) { $rip = 1 }
    $sp = $c - $hw; $ed = $c + $hw + $rip
    if ($b -ge $sp -and $b -le $ed) {
      if ($b -ge $ed - 0.6 -or $b -le $sp + 0.6) { return 'chromeL' }
      if ([Math]::Abs($b - $c) -lt 0.7) { return 'chromeD' }
      if ($b -lt $c) { return 'chrome' }
      return 'chromeM'
    }
  }
  return ''
}
function Quick($f){
  $g = WLat 28 ${function:QuickK} $f
  WRing $g 8.5 19.5 1.6 2.7 { param($dx,$dy,$r) if ($dx + $dy -lt 0) { 'ringL' } else { 'silver' } }
  $drop = @(@(,@(22,5)), @(@(22,5),@(22,6)), @(,@(22,7)), @(,@(22,9)))[$f]
  foreach ($p in $drop) { WPut $g $p[0] $p[1] 'bead' }
  return ,(WOutline $g @())
}
$palQuick = @{ silver='B8C0CC'; ringL='E8ECF2'; grip='3A3E4E'; gripL='5C6278'; chrome='C8D2DE'; chromeM='A0AEC2'; chromeD='5A6478'; chromeL='FFFFFF'; bead='E6ECF4' }

# ============================== SANGUINE CLEAVER (40) ==============================
# A giant chopper of blood-steel with a belly to its edge; a vial of blood set in a gilded frame
# at the guard fills as you watch (the charge), feeding a channel down the blade.
function SanguineK($a,$b,$f){
  $ab = [Math]::Abs($b)
  if ($a -ge 3 -and $a -le 6 -and $ab -le 2 - [int]($a -eq 3 -or $a -eq 6)) { if ($b -lt 0) { return 'goldL' }; return 'gold' }
  if ($a -ge 7 -and $a -le 23 -and $ab -le 1) { if ((WMod ($a + $b) 4) -lt 2) { return 'wrap' }; return 'wrapL' }
  if ($a -ge 24 -and $a -le 29 -and $ab -le 4) { if ($ab -ge 3.5 -or $a -eq 24 -or $a -eq 29) { if ($b -lt 0) { return 'goldL' }; return 'goldD' }; return 'vial' }
  if ($a -ge 30 -and $a -le 74) {
    $u = ($a - 30) / 44.0
    $sp = -4; $ed = 3 + 2.6 * [Math]::Sin([Math]::PI * [Math]::Min(1.0, $u * 1.15))
    if ($a -gt 66) { $sp = -4 + ($a - 66) * 0.9 }
    if ($a -gt 70) { $ed -= ($a - 70) * 0.8 }
    if ($b -ge $sp -and $b -le $ed) {
      if ($b -ge -1 -and $b -le 0 -and $a -le 62) { if ((WMod ($a - 30 - $f * 5) 20) -lt 3) { return 'bloodHot' }; return 'channel' }
      if ($b -ge $ed - 0.5) { return 'edge' }
      if ($b -le $sp + 0.5) { return 'steelL' }
      if ($b -ge $ed - 1.5) { return 'steelD' }
      return 'steel'
    }
  }
  return ''
}
function Sanguine($f){
  $g = WLat 40 ${function:SanguineK} $f
  $ys = @(); for ($y=0;$y -lt 40;$y++){ for ($x=0;$x -lt 40;$x++){ if ($g[$x,$y] -eq 'vial') { $ys += $y } } }
  $bottom = ($ys | Measure-Object -Maximum).Maximum; $top = ($ys | Measure-Object -Minimum).Minimum
  $level = $bottom - [Math]::Round(($bottom - $top + 1) * ($f + 1) / 4.0) + 1
  for ($y=0;$y -lt 40;$y++){ for ($x=0;$x -lt 40;$x++){ if ($g[$x,$y] -eq 'vial') { $g[$x,$y] = $(if ($y -ge $level) { 'vblood' } else { 'vglass' }) } } }
  return ,(WOutline $g @())
}
$palSanguine = @{ gold='C8963A'; goldL='F2CC6C'; goldD='8A6224'; wrap='5A1420'; wrapL='8C2632'; steel='8A1E2C'; steelL='C4424E'; steelD='561020'; edge='F4BCC4'
  channel='3A0810'; bloodHot='FF5A66'; vglass='D8E6F0'; vblood='C41E30' }

# ============================== HALLOWED BLOODLETTER (34) ==============================
# A holy blade of faceted crystal, double-edged, a pearl sheen and pastel light caught in each
# facet -- the colours climb the blade; a golden guard with white wings and a blood ruby at the
# heart, a white-and-gold grip.
function HallowK($a,$b,$f){
  $ab = [Math]::Abs($b)
  if ($a -ge 3 -and $a -le 7) { $w = @(0,1,2,1,0)[$a - 3]; if ($ab -le $w) { if ($b -lt 0 -or $a -lt 5) { return 'goldL' }; return 'gold' } }
  if ($a -ge 8 -and $a -le 18 -and $ab -le 1) { if ((WMod ($a - $b) 4) -lt 2) { return 'white' }; return 'whiteD' }
  if ($a -ge 19 -and $a -le 21 -and $ab -le 2) { if ($a -eq 20 -and $b -eq 0) { return 'ruby' }; if ($b -lt 0) { return 'goldL' }; return 'gold' }
  if ($a -ge 22 -and $a -le 62) {
    $hw = 2.6; if ($a -gt 52) { $hw = 2.6 * (62 - $a) / 10.0 }
    if ($ab -le $hw + 0.01) {
      if ((WMod ($a - 22) 7) -eq 0) { return 'facet' }
      $hue = @('pink','cyan','lilac','lemon')[(WMod ([Math]::Floor(($a - 22) / 7) - $f) 4)]
      if ($b -lt 0) { if ($b -le -$hw + 0.6) { return 'pearlL' }; return ($hue + 'L') }
      if ($b -ge $hw - 0.6) { return 'pearlD' }
      return $hue
    }
  }
  return ''
}
function Hallow($f){
  $g = WLat 34 ${function:HallowK} $f
  foreach ($s in 1, -1) {
    foreach ($p in @(@(21,3),@(22,4),@(23,5),@(24,6),@(25,7))) { WPutAB $g $p[0] ($s * $p[1]) 'wing' }
    foreach ($p in @(@(20,4),@(21,5),@(22,6),@(23,7),@(19,5),@(20,6),@(21,7))) { WPutAB $g $p[0] ($s * $p[1]) 'wingD' }
  }
  return ,(WOutline $g @())
}
$palHallow = @{ gold='D8A640'; goldL='FFE08A'; white='F4F0E6'; whiteD='B8B0C6'; ruby='E8283E'; pearlL='FFFFFF'; pearlD='ACA4C8'; facet='EEEAF8'
  pink='F0B2D2'; pinkL='FFD8EA'; cyan='A2E0F0'; cyanL='D4F6FF'; lilac='C4AEF0'; lilacL='E4D8FF'; lemon='EEE29A'; lemonL='FFF6CC'; wing='FFFFFF'; wingD='C6C6E0' }

# ============================== BONEWARDEN SABRE (34) ==============================
# The dungeon warden's jaw made a sabre: a curved bone blade, edge convex, set with teeth and a
# fang; a rune of old blood carved down its middle smoulders, and the eyes of the skull on the
# pommel kindle. Two ribs a side close round the hand; the grip is stacked vertebrae.
function BoneC($a){ return 2.6 * [Math]::Sin([Math]::PI * ($a - 22) / 44.0) }
function BoneK($a,$b,$f){
  if ($a -ge 9 -and $a -le 19) { if (($a % 3) -eq 0) { if ([Math]::Abs($b) -le 2) { return 'boneD' } } elseif ([Math]::Abs($b) -le 1) { if ($b -lt 0) { return 'boneL' }; return 'bone' } }
  if ($a -ge 20 -and $a -le 21 -and [Math]::Abs($b) -le 3) { return 'boneD' }
  if ($a -ge 22 -and $a -le 64) {
    $c = BoneC $a
    $sp = $c - 2.0; $ed = $c + 2.0
    if ($a -gt 52) { $q = ($a - 52) / 11.0; $sp += $q * $q * 4.6; $ed -= $q * 1.2 }
    if ($b -ge $sp - 0.5 -and $b -le $ed + 0.5) {
      if ($a -ge 26 -and $a -le 52 -and [Math]::Abs($b - $c) -le 0.5 -and (($a % 5) -ne 0)) { return 'rune' }
      if ($b -le $sp + 0.5) { return 'boneL' }
      if ($b -ge $ed - 0.5) { return 'boneD' }
      if ((($a -eq 33) -or ($a -eq 34)) -and $b -le $c - 0.5) { return 'crack' }
      return 'bone'
    }
    $t = ($a - 25) % 5
    if ($a -ge 25 -and $a -le 46 -and $t -le 1 -and $b -gt $ed + 0.5 -and $b -le $ed + 2.5) { return 'tooth' }
    if ($a -ge 50 -and $a -le 52 -and $b -gt $ed + 0.5 -and $b -le $ed + 3.5 - ($a - 50)) { return 'tooth' }
  }
  return ''
}
function Bonewarden($f){
  $g = WLat 34 ${function:BoneK} $f
  foreach ($s in 1,-1) {
    foreach ($p in @(@(22,2),@(22,4),@(21,5),@(20,6),@(19,7),@(18,8))) { WPutAB $g $p[0] ($s * $p[1]) 'rib' }
    foreach ($p in @(@(24,2),@(24,4),@(23,5),@(22,6))) { WPutAB $g $p[0] ($s * $p[1]) 'rib' }
  }
  WStamp $g 1 26 @('.###.', '#####', '#e#e#', '#####', '.#.#.') @{ '#'='bone'; 'e'=@('socket','ember','glow','ember')[$f] }
  return ,(WOutline $g @())
}
$palBone = @{ bone='DCD2B4'; boneL='F6F0DC'; boneD='A69878'; rib='CEC4A4'; tooth='FFFAEA'; crack='6A5C4A'; socket='2A1E18'; rune='8A1A20'; ember='B02A30'; glow='FF5040' }
$boneFrames = @('7A161C','A0222A','D63442','A0222A')

# ============================== NULLSTEEL REAVER (34) ==============================
# A blade broken into four pieces the void still holds in line: each floats on its own beat, the
# gaps between them burn with void light, the point is a shard on its own.
function NullK($a,$b,$f){
  $ab = [Math]::Abs($b)
  if ($a -ge 3 -and $a -le 5 -and $ab -le 1) { if ($a -eq 4 -and $b -eq 0) { return 'voidHot' }; return 'nullL' }
  if ($a -ge 6 -and $a -le 17 -and $ab -le 1) { if (($a -eq 9 -or $a -eq 13) -and $b -eq 0) { return 'void' }; if ($b -lt 0) { return 'nullL' }; return 'null' }
  if ($a -ge 18 -and $a -le 19 -and $ab -le 4) { if ($ab -ge 3.5) { return 'nullL' }; return 'null' }
  $pieces = @(@(20,32,0), @(36,44,1), @(48,54,2), @(58,64,3))
  $bob = @(@(0,0,0,0), @(0,1,0,-1), @(1,0,-1,0), @(0,-1,0,1))
  foreach ($p in $pieces) {
    $o = $bob[$p[2]][$f]; $aa = $a - $o; $bb = $b + $o
    if ($aa -ge $p[0] -and $aa -le $p[1]) {
      $sp = -3; $ed = 2
      if ($p[2] -eq 3) { $q = ($aa - 58) * 0.5; $sp += $q; $ed -= $q * 0.4 }
      if ($bb -ge $sp -and $bb -le $ed) {
        if ($p[2] -eq 1 -and $aa -eq 40 -and $bb -le 0) { return 'crack' }
        if ($bb -ge $ed - 0.5) { return 'edgeV' }
        if ($bb -le $sp + 0.5) { return 'nullL' }
        return 'null'
      }
    }
  }
  if ($ab -le 1) { foreach ($gap in @(@(33,35),@(45,47),@(55,57))) { if ($a -ge $gap[0] -and $a -le $gap[1]) { if ($b -eq 0) { return 'voidHot' }; return 'void' } } }
  return ''
}
function NullBlade($f){ $g = WLat 34 ${function:NullK} $f; return ,(WOutline $g @('void','voidHot')) }
$palNull = @{ null='483A66'; nullL='7C6AA6'; edgeV='AC94DA'; void='8E3CE4'; voidHot='E4B4FF'; crack='1A1028' }

# ============================== CHLOROPHYTE HEMOBLADE (34) ==============================
# A living leaf for a blade: a midrib and side veins that run forward to its serrated margin --
# red, for it drinks blood, and they pulse like a heartbeat. Curled leaves for a guard, a vine grip.
function ChloroK($a,$b,$f){
  $ab = [Math]::Abs($b)
  if ($a -ge 4 -and $a -le 6 -and $ab -le 1) { return 'stemD' }
  if ($a -ge 7 -and $a -le 18 -and $ab -le 1) { if ((WMod ($a + $b) 4) -lt 2) { return 'stem' }; return 'stemD' }
  if ($a -ge 19 -and $a -le 21 -and $ab -le 3 + [int]($a -eq 20)) { if ($b -lt 0) { return 'leafL' }; return 'leafD' }
  if ($a -ge 22 -and $a -le 63) {
    $u = ($a - 22) / 41.0
    $hw = 3.4 * [Math]::Pow([Math]::Sin([Math]::PI * [Math]::Pow($u, 0.75)), 0.9) + 0.4
    if ($u -lt 0.08) { $hw = 1.2 }
    if ((WMod $a 3) -eq 0 -and $u -gt 0.1 -and $u -lt 0.9) { $hw += 0.7 }
    if ($ab -le $hw) {
      if ($b -eq 0 -and $u -lt 0.92) { return 'midrib' }
      $v = WMod ($a - $ab - 24) 6
      if ($v -lt 0.5 -and $ab -ge 1 -and $ab -le $hw - 1.0 -and $u -lt 0.85) { return 'vein' }
      if ($ab -ge $hw - 0.6) { if ($b -lt 0) { return 'leafL' }; return 'leafD' }
      if ($b -lt 0) { return 'leafM' }
      return 'leaf'
    }
  }
  return ''
}
function Chloro($f){ $g = WLat 34 ${function:ChloroK} $f; return ,(WOutline $g @()) }
$palChloro = @{ stem='3E6A2A'; stemD='24421A'; leaf='46B03A'; leafL='92E25E'; leafM='66C84A'; leafD='2C7C32'; midrib='8A1A22'; vein='8A1A22' }
$chloroFrames = @('7E1820','C42232','7E1820','5E1218')

# ============================== TITAN'S GUTCLEAVER (40) ==============================
# A titan's slab: bronze plates riveted edge to edge with a steel edge welded on, a stepped flat
# end, a massive guard; a rune on each plate wakes in turn, and on the last beat all of them --
# the quake.
function TitanK($a,$b,$f){
  $ab = [Math]::Abs($b)
  if ($a -ge 2 -and $a -le 6 -and $ab -le 2 + [int]($a -ge 3 -and $a -le 5)) { if ($ab -eq 0 -and $a -eq 4) { return 'rivet' }; if ($b -lt 0) { return 'bronzeL' }; return 'bronzeD' }
  if ($a -ge 7 -and $a -le 21 -and $ab -le 1) { if ((WMod $a 5) -eq 2) { return 'bronze' }; if ($b -lt 0) { return 'leathL' }; return 'leath' }
  if ($a -ge 22 -and $a -le 26 -and $ab -le 5) { if (($a -eq 23 -or $a -eq 25) -and $ab -eq 4) { return 'rivet' }; if ($b -le -4) { return 'bronzeL' }; if ($b -ge 4) { return 'bronzeD' }; return 'bronze' }
  if ($a -ge 27 -and $a -le 74) {
    $end = 74 - [Math]::Floor(($b + 4) * 0.9)
    if ($a -gt $end) { return '' }
    if ($ab -le 4) {
      if ($b -eq 4) { return 'edge' }
      if ($b -eq 3) { return 'edgeD' }
      if (@(39,51,63) -contains $a) { return 'seam' }
      $pa = WMod ($a - 27) 12
      if ($b -eq -3 -and ($pa -eq 2 -or $pa -eq 10)) { return 'rivet' }
      $plate = [Math]::Floor(($a - 27) / 12)
      if ($pa -ge 4 -and $pa -le 8 -and $b -ge -1 -and $b -le 1 -and ($pa -eq 6 -or $b -eq 0 -or $pa -eq 5 -or $pa -eq 7)) { if ($plate -eq $f -or $f -eq 3) { return 'runeHot' }; return 'rune' }
      if ($b -eq -4) { return 'bronzeL' }
      if ($b -ge 1) { return 'bronzeD' }
      return 'bronze'
    }
  }
  return ''
}
function Titan($f){ $g = WLat 40 ${function:TitanK} $f; return ,(WOutline $g @()) }
$palTitan = @{ bronze='B0762A'; bronzeL='E8B062'; bronzeD='7A4E1C'; leath='4A3020'; leathL='6C4832'; rivet='F2D692'; seam='5A3A12'; rune='7C5C2C'; runeHot='FFE27A'; edge='E2E6EC'; edgeD='A0A6B2' }

# ============================== CRIMSON REQUIEM (40) ==============================
# A funeral blade: blackened steel with a channel down its heart where crimson light flows to the
# point; it rises through a ring of dark steel set with four runes that turn; past the point the
# light hangs as a shard. A crimson stone for a pommel.
function RequiemK($a,$b,$f){
  if ($a -ge 3 -and $a -le 7) { $w = @(0,1,2,1,0)[$a - 3]; if ([Math]::Abs($b) -le $w) { if ($b -lt 0 -or ($a -eq 4 -and $b -eq -1)) { return 'gemL' }; return 'gem' } }
  if ($a -ge 8 -and $a -le 21 -and [Math]::Abs($b) -le 1) { if ((WMod ($a + 2 * $b) 4) -lt 2) { return 'grip' }; return 'gripL' }
  if ($a -ge 22 -and $a -le 70) {
    $sp = -3; $ed = 3
    if ($a -gt 60) { $ed = 3 - [Math]::Floor(($a - 60) * 0.6) }
    if ($a -gt 65) { $sp = -3 + ($a - 65) }
    if ($b -ge $sp -and $b -le $ed) {
      if ($b -ge -1 -and $b -le 0 -and $a -ge 27 -and $a -le 60) { if ((WMod ($a - 27 - $f * 5) 20) -lt 3) { return 'hot' }; return 'chan' }
      if ($b -eq $ed) { return 'redge' }
      if ($b -eq $sp) { return 'steelL' }
      if ($b -eq $ed - 1) { return 'steelD' }
      return 'steel'
    }
  }
  if ($a -ge 70 -and $a -le 72 -and [Math]::Abs($b) -le (1 - [Math]::Abs($a - 71))) { return 'shard' }
  return ''
}
function Requiem($f){
  $g = WLat 40 ${function:RequiemK} $f
  $script:rf = $f
  WRing $g 14.0 26.0 5.4 6.9 { param($dx,$dy,$r)
    $k = 'ring'; if ($dx + $dy -lt -3.5) { $k = 'ringL' } elseif ($dx + $dy -gt 3.5) { $k = 'ringD' }
    $ang = [Math]::Atan2($dy, $dx) - $script:rf * [Math]::PI / 8
    $m = (($ang % ([Math]::PI / 2)) + [Math]::PI / 2) % ([Math]::PI / 2)
    if ($m -lt 0.26 -and $r -ge 5.6 -and $r -le 6.6) { $k = 'rune' }
    $k }
  return ,(WOutline $g @('shard','hot'))
}
$palRequiem = @{ gem='C8283A'; gemL='FF7A86'; grip='2A1218'; gripL='5A2632'; steel='3A2A34'; steelL='6C5664'; steelD='261A22'
  redge='E2384A'; chan='9A1428'; hot='FFD6DC'; ring='4E3E4A'; ringL='7C6C78'; ringD='2E222C'; rune='FF4A5E'; shard='FFE0E6' }

# ============================== EXSANGUINATOR (34) ==============================
# A syringe made a blade: a plunger for a pommel, finger flanges for a guard, a barrel of teal
# glass with its marks -- filling with blood as you watch -- and a long hooked needle whose
# point burns with spectral light.
function ExsangK($a,$b,$f){
  $ab = [Math]::Abs($b)
  if ($a -ge 2 -and $a -le 4 -and $ab -le 3) { if ($b -lt 0) { return 'steelL' }; return 'steel' }
  if ($a -ge 5 -and $a -le 14 -and $ab -le 0.5) { return 'steel' }
  if ($a -ge 5 -and $a -le 14 -and $ab -le 1 -and (WMod $a 3) -eq 0) { return 'steelD' }
  if ($a -ge 15 -and $a -le 16 -and $ab -le 4) { if ($b -lt 0) { return 'steelL' }; return 'steel' }
  if ($a -ge 17 -and $a -le 44 -and $ab -le 2) {
    if ($b -eq -2) { if ((WMod $a 5) -eq 0) { return 'mark' }; return 'glassL' }
    if ($b -eq 2) { return 'glassD' }
    if ($a -le 20 + $f * 7) { if ($b -lt 0 -and (WMod $a 4) -eq 1) { return 'bloodL' }; return 'blood' }
    return 'glassIn'
  }
  if ($a -ge 45 -and $a -le 47 -and $ab -le 1) { return 'steel' }
  if ($a -ge 48 -and $a -le 64) {
    $c = 0; if ($a -gt 59) { $c = ($a - 59) * 0.5 }
    if ([Math]::Abs($b - $c) -le 0.6 + [int]($a -lt 56) * 0.5) { if ($a -ge 61) { return 'spirit' }; if ($b -le $c - 0.4) { return 'needleL' }; return 'needle' }
  }
  return ''
}
function Exsang($f){ $g = WLat 34 ${function:ExsangK} $f; return ,(WOutline $g @('spirit')) }
$palExsang = @{ steel='A8B4BC'; steelL='DAE4EA'; steelD='6A7682'; glassL='B8FFF4'; glassD='3A8A86'; glassIn='7ED8CC'; mark='EAFFFC'
  blood='B0182C'; bloodL='E04050'; needle='C8D4DC'; needleL='F2F8FF'; spirit='78F0DC' }

# ============================== BLOODLETTER BLADE (34) ==============================
# The Swordsman's own katana: a black-and-crimson wrap, a guard shaped like a red spider lily, a
# gold collar, and a temper line that is a vein of blood -- it runs toward the point.
function BloodletterK($a,$b,$f){
  $ab = [Math]::Abs($b)
  if ($a -ge 3 -and $a -le 4 -and $ab -le 1) { return 'gold' }
  if ($a -ge 5 -and $a -le 15 -and $ab -le 1) { if ((WMod ($a + $b) 4) -eq 0 -or (WMod ($a - $b) 4) -eq 0) { return 'ito' }; return 'same' }
  if ($a -ge 20 -and $a -le 21 -and $ab -le 2) { if ($b -lt 0) { return 'goldL' }; return 'gold' }
  if ($a -ge 22 -and $a -le 63) {
    $u = ($a - 22) / 41.0; $c = -1.4 * [Math]::Sin([Math]::PI * $u * 0.9)
    $sp = $c - 2.0; $ed = $c + 2.0
    if ($a -gt 56) { $q = ($a - 56) / 7.0; $sp += $q * $q * 3.6; $ed -= $q * 0.8 }
    if ($b -ge $sp -and $b -le $ed) {
      if ($a -eq 56 -and $b -gt $sp + 0.5 -and $b -lt $ed - 0.5) { return 'steelD' }
      if ($b -ge $ed - 0.5) { return 'edge' }
      $ham = $c + 0.7 + 0.6 * [Math]::Sin($a * 0.95)
      if ([Math]::Abs($b - $ham) -lt 0.55 -and $a -lt 56) { if ((WMod ($a - 22 - $f * 4) 16) -lt 3) { return 'bloodHot' }; return 'blood' }
      if ($b -le $sp + 0.5) { return 'steelL' }
      if ($b -gt $ham) { return 'steelW' }
      return 'steel'
    }
  }
  return ''
}
function Bloodletter($f){
  $g = WLat 34 ${function:BloodletterK} $f
  WStamp $g 7 22 @('.LdL.', 'LdgdL', 'dghgd', 'LdgdL', '.LdL.') @{ 'L'='lily'; 'd'='lilyD'; 'g'='gold'; 'h'='goldL' }
  return ,(WOutline $g @())
}
$palBloodletter = @{ gold='D8A640'; goldL='FFE08A'; ito='1E1418'; same='A0202E'; steel='B8BCC8'; steelL='E6EAF2'; steelW='D2D6E0'; steelD='6A6E7C'; edge='FFFFFF'
  blood='C8202E'; bloodHot='FF8A94'; lily='DA2A3C'; lilyD='8E1426' }

# ============================== SOULFORGED SABRE (34) -- Prototype-01's ==============================
# 01's colours (gen_bosses.ps1, D-056): lavender bone and dark armour, violet light. A Soul caged
# in the guard pulses; a circuit trace steps across the blade with light running along it; a chip
# out of the spine (01 was never finished); a broken chain hangs from the guard and swings.
function Soul01K($a,$b,$f){
  $ab = [Math]::Abs($b)
  if ($a -ge 4 -and $a -le 6 -and $ab -le 1) { if ($b -lt 0) { return 'metalL' }; return 'metal' }
  if ($a -ge 7 -and $a -le 17 -and $ab -le 1) { if ((WMod $a 4) -eq 1) { return 'boneL' }; if ($b -lt 0) { return 'armorL' }; return 'armor' }
  if ($a -ge 18 -and $a -le 24) {
    $w = @(1,2,3,3,3,2,1)[$a - 18]
    if ($ab -le $w) {
      if (($ab -ge $w - 0.5) -or ($a -eq 21 -and $ab -ge 2)) { if ($b -lt 0) { return 'metalL' }; return 'metal' }
      if ($ab -le 0.5 -and $a -eq 21) { return 'coreHot' }; return 'core'
    }
  }
  if ($a -ge 25 -and $a -le 62) {
    $u = ($a - 25) / 37.0; $c = 1.6 * [Math]::Sin([Math]::PI * $u)
    $sp = $c - 2.2; $ed = $c + 2.0
    if ($a -ge 41 -and $a -le 43) { $sp += 1.0 }
    if ($a -gt 54) { $q = ($a - 54) / 8.0; $sp += $q * $q * 3.8; $ed -= $q * 1.0 }
    if ($b -ge $sp -and $b -le $ed) {
      $tr = $(if ($a -lt 38) { -1 } elseif ($a -lt 40) { 0 } else { 1 })
      if ([Math]::Abs($b - [Math]::Round($c) - $tr) -lt 0.6 -and $a -ge 27 -and $a -le 52) { if ((WMod ($a - 27 - $f * 6) 24) -lt 3) { return 'traceHot' }; return 'trace' }
      if ($b -ge $ed - 0.5) { return 'edge' }
      if ($b -le $sp + 0.5) { return 'boneL' }
      if ($b -gt $c + 0.5) { return 'boneD' }
      return 'bone'
    }
  }
  return ''
}
function Soul01($f){
  $g = WLat 34 ${function:Soul01K} $f
  $sw = @(@(0,0,0), @(0,1,1), @(0,0,0), @(0,-1,-1))[$f]
  WPut $g 12 25 'chain'; WPut $g (12 + $sw[0]) 26 'chainD'; WPut $g (12 + $sw[1]) 27 'chain'; WPut $g (12 + $sw[2]) 28 'chainD'
  return ,(WOutline $g @('core','coreHot'))
}
$palSoul01 = @{ bone='A99AB8'; boneL='D0C6DC'; boneD='7A6C8C'; armor='302442'; armorL='4C3C64'; metal='665477'; metalL='9080A2'
  core='9B43EF'; coreHot='E8D9F4'; trace='5E2A96'; traceHot='D77BFF'; edge='EAE2F6'; chain='6A5E82'; chainD='463C5A' }
$soul01Frames = @('5E2A96','9B43EF','D77BFF','9B43EF')

# ============================== SOULFORGED GREATSABER (40) -- Prototype-02's ==============================
# 02's colours (D-057): 01's body restored -- ivory, a crimson cloth grip, gold for every repair
# and gold light. A great ivory saber mended with gold seams where it cracked (a glint runs them),
# a crescent guard of gold horns round a Soul gem, light past the point.
function Soul02K($a,$b,$f){
  $ab = [Math]::Abs($b)
  if ($a -ge 3 -and $a -le 6 -and $ab -le 2 - [int]($a -eq 3 -or $a -eq 6)) { if (($a -eq 4 -and $b -eq 0) -or ($a -eq 5 -and $ab -eq 1)) { return 'coreHot' }; return 'gold' }
  if ($a -ge 7 -and $a -le 22 -and $ab -le 1) { if ((WMod ($a + 2 * $b) 4) -lt 2) { return 'cloth' }; return 'clothL' }
  if ($a -ge 23 -and $a -le 26 -and $ab -le 3) { if ($a -ge 24 -and $a -le 25 -and $ab -le 1) { return 'core' }; if ($b -lt 0) { return 'goldL' }; return 'goldD' }
  if ($a -ge 27 -and $a -le 74) {
    $u = ($a - 27) / 47.0; $c = 1.8 * [Math]::Sin([Math]::PI * $u)
    $sp = $c - 3.0; $ed = $c + 2.6
    if ($a -gt 64) { $q = ($a - 64) / 10.0; $sp += $q * $q * 5.0; $ed -= $q * 1.4 }
    if ($b -ge $sp -and $b -le $ed) {
      $s1 = ([Math]::Abs($b - ($c - 1.5 + ($a - 34) * 0.55)) -lt 0.6) -and $a -ge 34 -and $a -le 41
      $s2 = ([Math]::Abs($b - ($c + 2.0 - ($a - 47) * 0.6)) -lt 0.6) -and $a -ge 47 -and $a -le 55
      $s3 = ([Math]::Abs($b - ($c - 2.0 + ($a - 58) * 0.5)) -lt 0.6) -and $a -ge 58 -and $a -le 64
      if ($s1 -or $s2 -or $s3) { if ($f -ne 3 -and [Math]::Abs($a - @(37, 51, 61)[$f]) -le 1) { return 'giltHot' }; return 'gilt' }
      if ($b -ge $ed - 0.5) { return 'edge' }
      if ($b -le $sp + 0.5) { return 'ivoryL' }
      if ($b -gt $c + 0.8) { return 'ivoryD' }
      return 'ivory'
    }
  }
  return ''
}
function Soul02($f){
  $g = WLat 40 ${function:Soul02K} $f
  foreach ($p in @(@(24,4),@(25,5),@(27,5),@(29,5))) { WPutAB $g $p[0] $p[1] 'goldD'; WPutAB $g $p[0] (-$p[1]) 'goldL' }
  WPutAB $g 31 5 'gilt'; WPutAB $g 31 -5 'gilt'
  WPutAB $g 76 0 'ray'; if ($f -eq 1 -or $f -eq 2) { WPutAB $g 77 1 'ray'; WPutAB $g 77 -1 'ray' }
  return ,(WOutline $g @('ray','core','coreHot'))
}
$palSoul02 = @{ gold='C39433'; goldL='EBC152'; goldD='8A6420'; cloth='7A1F2F'; clothL='A2363F'; core='FFC640'; coreHot='FFF7DC'
  ivory='CBC1B0'; ivoryL='EFE5D2'; ivoryD='9A9082'; edge='FFF8EC'; gilt='EBC152'; giltHot='FFF7DC'; ray='FFD86A' }

# ---- the set. frames: 4 stacked; ticks: how long each frame shows (WeaponAnimationSystem.cs).
$swords = @(
  @{ n='TrainingBlade';        dir=$warrior; d=${function:Training};    p=$palTraining;    dark='1C1410' },
  @{ n='SerratedIronBlade';    dir=$warrior; d=${function:Serrated};    p=$palSerrated;    dark='141218' },
  @{ n='SilverlightRapier';    dir=$warrior; d=${function:Rapier};      p=$palRapier;      dark='141622' },
  @{ n='HuntersWarblade';      dir=$warrior; d=${function:Hunter};      p=$palHunter;      dark='121612' },
  @{ n='CorruptorsRipper';     dir=$warrior; d=${function:Corrupt};     p=$palCorrupt;     dark='100818' },
  @{ n='DreadReaver';          dir=$warrior; d=${function:Dread};       p=$palDread;       dark='100A0E'; fr=@{ dread=$dreadFrames } },
  @{ n='Thornrender';          dir=$warrior; d=${function:Thorn};       p=$palThorn;       dark='12100A' },
  @{ n='BonewardenSabre';      dir=$warrior; d=${function:Bonewarden};  p=$palBone;        dark='221812'; fr=@{ rune=$boneFrames } },
  @{ n='ReveniteCleaver';      dir=$warrior; d=${function:Revenite};    p=$palRevenite;    dark='0C1410' },
  @{ n='MoltenGutripper';      dir=$warrior; d=${function:Molten};      p=$palMolten;      dark='0C080E'; ol=@{ glass='obsD'; obs='obsD'; obsL='obsD' } },
  @{ n='BloodletterBlade';     dir=$promo;   d=${function:Bloodletter}; p=$palBloodletter; dark='120A10' },
  @{ n='QuicksilverFang';      dir=$warrior; d=${function:Quick};       p=$palQuick;       dark='141822' },
  @{ n='SanguineCleaver';      dir=$warrior; d=${function:Sanguine};    p=$palSanguine;    dark='12060A' },
  @{ n='HallowedBloodletter';  dir=$warrior; d=${function:Hallow};      p=$palHallow;      dark='1A1428' },
  @{ n='NullsteelReaver';      dir=$warrior; d=${function:NullBlade};        p=$palNull;        dark='0E0816' },
  @{ n='ChlorophyteHemoblade'; dir=$warrior; d=${function:Chloro};      p=$palChloro;      dark='0C180C'; fr=@{ vein=$chloroFrames; midrib=$chloroFrames } },
  @{ n='TitansGutcleaver';     dir=$warrior; d=${function:Titan};       p=$palTitan;       dark='180E06' },
  @{ n='CrimsonRequiem';       dir=$warrior; d=${function:Requiem};     p=$palRequiem;     dark='12080E' },
  @{ n='Exsanguinator';        dir=$warrior; d=${function:Exsang};      p=$palExsang;      dark='0C181A' },
  @{ n='SoulforgedSabre';      dir=$boss;    d=${function:Soul01};      p=$palSoul01;      dark='100C18'; fr=@{ core=$soul01Frames } },
  @{ n='SoulforgedGreatsaber'; dir=$boss;    d=${function:Soul02};      p=$palSoul02;      dark='13101C' }
)
$Only = $env:ETERNIA_ONLY   # optional: a comma list of names, to draw just those
$made = @()
# Redrawn one by one with codixel (D-069): a sprite that a design in tools/weapons writes belongs to
# gen_weapons.js and is skipped here.
$byJs = @(Get-ChildItem (Join-Path $PSScriptRoot 'weapons') -Filter *.js | % { [regex]::Matches((Get-Content -Raw $_.FullName), 'path:\s*"[^"]*/(\w+)"') | % { $_.Groups[1].Value } })
foreach ($s in $swords) {
  if ($Only -and -not (($Only -split ',') -contains $s.n)) { continue }
  if ($byJs -contains $s.n) { continue }
  $frames = @()
  for ($f=0;$f -lt 4;$f++){
    $pal = $s.p.Clone(); if ($s.fr) { foreach ($k in $s.fr.Keys) { $pal[$k] = $s.fr[$k][$f] } }
    $ol = $(if ($s.ol) { $s.ol } else { @{} }); $frames += (WRender (& $s.d $f) $pal $s.dark $ol)
  }
  $sheet = WStack $frames; foreach ($b in $frames) { $b.Dispose() }
  $sheet.Save((Join-Path $s.dir ($s.n + ".png")), [System.Drawing.Imaging.ImageFormat]::Png)
  $made += @{ N=$s.n; B=$sheet; F=4; FH=$sheet.Width }
  Write-Host ("  {0,-22} {1}x{2} (4 frames)" -f $s.n, $sheet.Width, $sheet.Height)
}
$prev = Join-Path $env:TEMP "eternia_swords_preview.png"
WPreview $made $prev 3
foreach ($m in $made) { $m.B.Dispose() }
Write-Host ("{0} swords (preview: {1})" -f $made.Count, $prev)
