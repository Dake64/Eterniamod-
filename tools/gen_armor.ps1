$ErrorActionPreference="Stop"
Add-Type -AssemblyName System.Drawing

# tools/gen_armor.ps1 -- the 48 armour sets ON THE PLAYER, at Terraria's pixel scale.
#
# What this replaces (2026-09-11):
#   - helmets: the 40x40 INVENTORY ICON blitted into every frame of the head sheet, at 1x --
#     twice the game's pixel density and roughly twice the head's size. That is the "dome"
#     in the comparison that started this.
#   - chests and legs: no sheets at all; they borrowed vanilla equip slots (Turtle,
#     Orichalcum...), so a Steelbound helm walked around on a Molten body.
#
# What this does: for each set, a _Head (40x1120), a _Body (360x224 composite) and a _Legs
# (40x1120), all authored on a 20x28 art grid per frame and written as 2x2 blocks, on the
# game's own pose masks (tools/vanilla-masks.ps1). Four sets also get a _Back cape. The
# inventory icons are the pieces AS WORN, cropped from frame 0, the way vanilla's are.
#
# Since 2026-12-16 the sets are moving, one by one, to tools/gen_armor_sets.js, where each set
# is its own codixel drawing instead of a family recoloured (D-067). A set lives in ONE of the
# two scripts: Soulstone has left this table.
#
# The sets keep their identities from docs/armor-design.md: the same seven palette seeds
# per set and the same family per piece (greathelm, deephood, chitin, robeflow, tassets...),
# now drawn as families of small shapes that fit the body instead of one big icon.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_armor.ps1
#   (needs the game on disk; see vanilla-masks.ps1)

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath)
$armorDir = Join-Path $repoRoot "Content\Items\Armor"
. (Join-Path $repoRoot "tools\vanilla-masks.ps1")
Initialize-VanillaMasks $repoRoot

# ---- the sets -----------------------------------------------------------------------------
# NOTE: hashtable keys are case-insensitive in PowerShell -- H (class) and h (highlight) would collide, hence hc/cc/lc.
# helm families: greathelm crownhelm wingedhelm demonhorn coif deephood (opt ... horns) diadem (opt band, halo) flamecrest
#                optic brimhat beastskull ritualmask wizardhat witchhat turban elementcrown huntercap hawkhelm
#                tricorne marshalhat goggles fusionhelm heraldcap sunburst weldmask mechhead
# chest families: pauldronplate bracedplate chitin corearmor chainmail aegis robeflow mantle
#                 tatters cape rig duster coilrig
# legs families:  tassets spurred wraps techgreaves robehem
$sets = @(
 @{n='Animite';      hc='AnimiteHelm';      cc='AnimiteChest';      lc='AnimiteGreaves';      helm='wingedhelm'; hopt='';        chest='pauldronplate'; legs='spurred';     m='C0902E';k='8A6418';b='4A3524';s='4A3408';h='F0C86A';a='E8E0C0';o='241A06'},
 @{n='Revenite';     hc='ReveniteHelm';     cc='ReveniteChest';     lc='ReveniteGreaves';     helm='greathelm';  hopt='fin';     chest='chitin';        legs='tassets';     m='2E6A44';k='1A4028';b='A89878';s='0C1C12';h='6ABE84';a='C43838';o='061008'},
 @{n='Wraithite';    hc='WraithiteHelm';    cc='WraithiteChest';    lc='WraithiteGreaves';    helm='deephood';   hopt='tail';    chest='cape';   ctorso='plate';  legs='wraps';       m='7A2030';k='4A0E1A';b='B8AC90';s='240408';h='C4505E';a='F0A0AC';o='16040A'},
 @{n='Nullsteel';    hc='NullsteelHelm';    cc='NullsteelChest';    lc='NullsteelGreaves';    helm='wingedhelm'; hopt='';        chest='corearmor';     legs='techgreaves'; m='3A2A58';k='241A3A';b='9A7A3A';s='0E0818';h='7A5EB0';a='B060FF';o='0A0614'},
 @{n='Aetherium';    hc='AetheriumHelm';    cc='AetheriumChest';    lc='AetheriumGreaves';    helm='crownhelm';  hopt='';        chest='corearmor';     legs='techgreaves'; m='4A8AC8';k='2A5A94';b='C8B268';s='12283F';h='9AD0F8';a='F0F4FF';o='081420'},

 @{n='Steelbound';   hc='SteelboundHelm';   cc='SteelboundChest';   lc='SteelboundGreaves';   helm='greathelm';  hopt='rivets';  chest='bracedplate';   legs='tassets';     m='8A5030';k='5A3018';b='4A3524';s='2A1408';h='C08050';a='D8A030';o='180A04'},
 @{n='Ironknuckle';  hc='IronknuckleHelm';  cc='IronknuckleChest';  lc='IronknuckleGreaves';  helm='diadem';     hopt='band';    chest='chitin';        legs='wraps';       m='4E5A70';k='323A4A';b='9A6A3C';s='1C2030';h='8A98B4';a='FF9A30';o='10141C'},
 @{n='Wardplate';    hc='WardplateHelm';    cc='WardplateChest';    lc='WardplateGreaves';    helm='greathelm';  hopt='tall';    chest='corearmor';     legs='spurred';     m='4A6E9A';k='2E4668';b='8A6A2E';s='141F30';h='8AB0D8';a='E8D070';o='0A1018'},
 @{n='Ironchain';    hc='IronchainHelm';    cc='IronchainChest';    lc='IronchainGreaves';    helm='coif';       hopt='';        chest='chainmail';     legs='spurred';     m='5A4E48';k='36302C';b='8A3A2A';s='1C1814';h='9A8E86';a='E03848';o='0E0C0A'},
 @{n='Titanfist';    hc='TitanfistHelm';    cc='TitanfistChest';    lc='TitanfistGreaves';    helm='flamecrest'; hopt='';        chest='pauldronplate'; legs='techgreaves'; m='4A4060';k='2C2640';b='D0A848';s='16121E';h='8C82AC';a='FFD060';o='0A0812'},
 @{n='Hemocarnage';  hc='HemocarnageHelm';  cc='HemocarnageChest';  lc='HemocarnageGreaves';  helm='demonhorn';  hopt='';        chest='chitin';        legs='spurred';     m='8A1420';k='5A0810';b='B0A488';s='260406';h='D0303E';a='FF6070';o='140204'},
 @{n='Gorewrought';  hc='GorewroughtHelm';  cc='GorewroughtChest';  lc='GorewroughtGreaves';  helm='greathelm';  hopt='plume';   chest='bracedplate';   legs='tassets';     m='6E1A34';k='42101E';b='D8C4A0';s='1E0610';h='A8405E';a='F0C050';o='10020A'},
 @{n='Carnifex';     hc='CarnifexHood';     cc='CarnifexPlate';     lc='CarnifexGreaves';     helm='deephood';   hopt='ironmask';chest='cape';   ctorso='plate';  legs='tassets';     m='463C48';k='2C2434';b='7A0C18';s='161018';h='847896';a='FF2038';o='060406'},   # 2026-12-05: lifted off the outline (m was 2E262E): the set read as a black smear, contrast 0.32
 @{n='AegisBulwark'; hc='AegisBulwarkHelm'; cc='AegisBulwarkChest'; lc='AegisBulwarkGreaves'; helm='wingedhelm'; hopt='';        chest='aegis';         legs='tassets';     m='C8A24A';k='8A6A20';b='24406A';s='40300A';h='F8E0A0';a='6ED0F0';o='241A04'},
 @{n='Rampart';      hc='RampartHelm';      cc='RampartChest';      lc='RampartGreaves';      helm='greathelm';  hopt='cross';   chest='pauldronplate'; legs='spurred';     m='3A3F4A';k='22262E';b='8A9AB0';s='101216';h='6C7484';a='96C8FF';o='08090C'},

 @{n='Emberweave';   hc='EmberweaveHood';   cc='EmberweaveRobe';    lc='EmberweaveLeggings';  helm='deephood';   hopt='peak';        chest='robeflow';      legs='robehem';     m='A03412';k='6A1E08';b='3A3038';s='280A04';h='E87A20';a='FFD060';o='180602'},
 @{n='Manaweave';    hc='ManaweaveHat';     cc='ManaweaveRobe';     lc='ManaweaveLeggings';   helm='wizardhat';  hopt='';        chest='robeflow';      legs='robehem';     m='4A3A8A';k='2E2260';b='C8C0E0';s='140E30';h='7A68C0';a='FFD070';o='0A0818'},
 @{n='Everflow';     hc='EverflowCrown';    cc='EverflowRobe';      lc='EverflowLeggings';    helm='diadem';     hopt='';        chest='mantle';        legs='robehem';     m='2E7A8A';k='185060';b='B8C0B0';s='0A2028';h='6EC0D0';a='A8F0FF';o='061418'},
 @{n='Boundless';    hc='BoundlessCrown';   cc='BoundlessRobe';     lc='BoundlessLeggings';   helm='diadem';     hopt='halo';    chest='cape';   ctorso='robe';   legs='robehem';     m='6A80E0';k='3E50B0';b='F0ECFF';s='1A2258';h='A8B8FF';a='C8D4FF';o='0A0E22'},
 @{n='Attuner';      hc='AttunerWrap';      cc='AttunerMantle';     lc='AttunerLeggings';     helm='turban';     hopt='';        chest='mantle';        legs='robehem';     m='B8864A';k='7A5428';b='E8DCC0';s='2E1E0C';h='E0B878';a='3AC0E8';o='160E04'},
 @{n='Prismatic';    hc='PrismaticHood';    cc='PrismaticRobe';     lc='PrismaticLeggings';   helm='deephood';   hopt='wide';        chest='robeflow';      legs='robehem';     m='C8C0E8';k='8A80B0';b='6A4A9A';s='3E3860';h='FFFFFF';a='E060C0';o='1A1830'},
 @{n='Quintessence'; hc='QuintessenceCrown'; cc='QuintessenceRobe'; lc='QuintessenceLeggings'; helm='elementcrown'; hopt='';  chest='cape';   ctorso='robe';   legs='robehem';     m='1C2A5E';k='101838';b='D09A30';s='080C1E';h='4A5CA0';a='F4F0FF';o='04061A'},
 @{n='Ritualist';    hc='RitualistHood';    cc='RitualistRobe';     lc='RitualistLeggings';   helm='deephood';   hopt='veil';    chest='mantle';        legs='robehem';     m='3A3440';k='24202A';b='C8B898';s='100C14';h='6A6078';a='B070F0';o='08060A'},
 @{n='Hexbinder';    hc='HexbinderHat';     cc='HexbinderRobe';     lc='HexbinderLeggings';   helm='witchhat';   hopt='';        chest='robeflow';      legs='robehem';     m='3E2458';k='26143A';b='8A7040';s='120A1C';h='6A4A90';a='D060F0';o='0A0612'},
 @{n='Blightweave';  hc='BlightweaveHood';  cc='BlightweaveRobe';   lc='BlightweaveLeggings'; helm='deephood';   hopt='tatty';        chest='tatters';       legs='robehem';     m='4A6A28';k='2E4416';b='8A8460';s='121C08';h='8AB050';a='C8FF60';o='0A1204'},
 @{n='Ruinsworn';    hc='RuinswornHood';    cc='RuinswornRobe';     lc='RuinswornLeggings';   helm='deephood';   hopt='horns';   chest='cape';   ctorso='robe';   legs='robehem';     m='3A1020';k='220810';b='D8C8B0';s='14040A';h='7A2A40';a='B060FF';o='0A0206'},
 @{n='LichRegalia';  hc='LichRegaliaHood';  cc='LichRegaliaRobe';   lc='LichRegaliaLeggings'; helm='deephood';   hopt='crownpeak';        chest='cape';   ctorso='robe';   legs='robehem';     m='2A2440';k='181428';b='BCB49C';s='0A0814';h='5A5080';a='60E8D0';o='060410'},

 @{n='HuntersGarb';  hc='HuntersGarbHood';  cc='HuntersGarbChest';  lc='HuntersGarbLeggings'; helm='deephood';   hopt='feather'; chest='rig';           legs='wraps';       m='6A5432';k='46351C';b='6A6A3A';s='20180C';h='A0885C';a='8A9A48';o='120C06'},
 @{n='Stalker';      hc='StalkerCap';       cc='StalkerJerkin';     lc='StalkerLeggings';     helm='huntercap';  hopt='';        chest='chitin';        legs='spurred';     m='4A4A52';k='2E2E36';b='6A4A30';s='16161C';h='7E7E8A';a='D83A3A';o='0A0A0E'},
 @{n='HawkeyeGarb';  hc='HawkeyeGarbHood';  cc='HawkeyeGarbChest';  lc='HawkeyeGarbLeggings'; helm='deephood';   hopt='lens';    chest='cape';   ctorso='rig';    legs='wraps';       m='3A6A4A';k='24462E';b='8A6A44';s='0E1E14';h='72B088';a='E8C040';o='061008'},
 @{n='Sunhawk';      hc='SunhawkHelm';      cc='SunhawkCuirass';    lc='SunhawkGreaves';      helm='hawkhelm';   hopt='';        chest='cape';   ctorso='plate';  legs='tassets';     m='A86A2E';k='6E4418';b='E8DCC0';s='2A1A08';h='E0A860';a='FFB040';o='140A02'},
 @{n='Duelist';      hc='DuelistTricorne';  cc='DuelistCoat';       lc='DuelistBoots';        helm='tricorne';   hopt='';        chest='tatters';       legs='wraps';       m='7A1A2A';k='4E0E1A';b='C8C8D0';s='1A0408';h='A83A4A';a='F0F0F8';o='0E0206'},
 @{n='GunslingerRig';hc='GunslingerRigHelm';cc='GunslingerRigChest';lc='GunslingerRigGreaves';helm='brimhat';    hopt='';        chest='duster';        legs='spurred';     m='4A4038';k='302820';b='A07A30';s='161210';h='847264';a='FF9030';o='0C0A08'},
 @{n='Marshal';      hc='MarshalHat';       cc='MarshalDuster';     lc='MarshalSpurs';        helm='marshalhat'; hopt='';        chest='cape';   ctorso='rig';    legs='spurred';     m='D8CDB0';k='A89A78';b='C89A30';s='3A3020';h='F4ECD8';a='FFD050';o='1A140A'},
 @{n='ReactorSuit';  hc='ReactorSuitHelm';  cc='ReactorSuitChest';  lc='ReactorSuitGreaves';  helm='optic';      hopt='antenna'; chest='corearmor';     legs='techgreaves'; m='2A4A5A';k='183038';b='7A8A94';s='0A1618';h='5A98B0';a='50FFC8';o='040C10'},
 @{n='Coilwright';   hc='CoilwrightGoggles';cc='CoilwrightHarness'; lc='CoilwrightBoots';     helm='goggles';    hopt='';        chest='coilrig';       legs='wraps';       m='6A4A30';k='44301C';b='C87038';s='1E140A';h='9A7450';a='48D8F0';o='100A04'},
 @{n='FusionExo';    hc='FusionExoHelm';    cc='FusionExoPlate';    lc='FusionExoGreaves';    helm='fusionhelm'; hopt='';        chest='pauldronplate'; legs='tassets';     m='C8CCD6';k='8E94A2';b='4A505C';s='2A2E36';h='F0F2F8';a='FF7030';o='16181E'},

 @{n='Packmaster';   hc='PackmasterHood';   cc='PackmasterChest';   lc='PackmasterLeggings';  helm='beastskull'; hopt='horn';    chest='cape';   ctorso='rig';    legs='wraps';       m='7A6A4A';k='50442E';b='C0B492';s='262014';h='B0A078';a='C05030';o='140F08'},
 @{n='Wildstalker';  hc='WildstalkerHood';  cc='WildstalkerCoat';   lc='WildstalkerBoots';    helm='deephood';   hopt='ears';    chest='tatters';       legs='spurred';     m='4E5A3A';k='323A24';b='8A8A84';s='141A0E';h='7E8A5C';a='D04A2A';o='0A0E06'},   # the Beast Tamer's first rung (2026-12-08): a wolf pelt worn as a hood, its ears still on, red eyes in the shadow
 @{n='Alphahide';    hc='AlphahideHood';    cc='AlphahideChest';    lc='AlphahideGreaves';    helm='beastskull'; hopt='tusks';   chest='chitin';        legs='wraps';       m='6A4030';k='44281C';b='BCAC88';s='1E120C';h='A0704E';a='E8B040';o='100A06'},
 @{n='Primeval';     hc='PrimevalSkull';    cc='PrimevalPlate';     lc='PrimevalGreaves';     helm='beastskull'; hopt='antlers'; chest='pauldronplate'; legs='tassets';     m='2E6A5A';k='1A4238';b='D8C890';s='0A1E18';h='5AA890';a='60F0B0';o='06120E'},   # the Beast Tamer's last rung (2026-12-08): the skull crowned with antlers, its socket lit green, jade plate
 @{n='Herald';       hc='HeraldCap';        cc='HeraldMantle';      lc='HeraldBoots';         helm='heraldcap';  hopt='';        chest='mantle';        legs='wraps';       m='2E4A86';k='1C2E5A';b='D8C8A0';s='0C1630';h='5A7AC0';a='F0D060';o='080E1E'},
 @{n='LegionRegalia';hc='LegionRegaliaHood';cc='LegionRegaliaChest';lc='LegionRegaliaLeggings';helm='ritualmask';hopt='';        chest='cape';   ctorso='robe';   legs='robehem';     m='4A2A6A';k='2E1844';b='A88C40';s='140A1E';h='8A5EB0';a='F0C040';o='0A0612'},
 @{n='Ascendant';    hc='AscendantCrown';   cc='AscendantRobe';     lc='AscendantLeggings';   helm='sunburst';   hopt='';        chest='robeflow';      legs='robehem';     m='E8E0D0';k='B0A48A';b='D0A040';s='4A4030';h='FFFFFF';a='FFE890';o='1E1A12'},
 @{n='Salvager';     hc='SalvagerMask';     cc='SalvagerRig';       lc='SalvagerBoots';       helm='weldmask';   hopt='';        chest='rig';           legs='wraps';       m='C89A28';k='8A6414';b='5A4636';s='2A1E06';h='F0CC60';a='58D0FF';o='140E04'},   # the Tech Summoner's first rung (2026-12-10): a welder's mask flipped down, hazard yellow and scorched, the arc's blue in its lens, a soot-leather rig
 @{n='Exoframe';     hc='ExoframeHelm';     cc='ExoframeChest';     lc='ExoframeGreaves';     helm='optic';      hopt='visor';   chest='chitin';        legs='techgreaves'; m='2A5A54';k='183A36';b='A8B49C';s='0A1A18';h='60A89E';a='A0FF60';o='041210'},
 @{n='Dreadnought';  hc='DreadnoughtHelm';  cc='DreadnoughtChassis';lc='DreadnoughtGreaves';  helm='mechhead';   hopt='';        chest='pauldronplate'; legs='tassets';     m='3C4458';k='262C3C';b='A8B0BC';s='0E1018';h='7480A0';a='FF4A3A';o='080A10'}    # the Tech Summoner's last rung (2026-12-10): a war machine's box head, one red eye in a dark slot, gunmetal plate
)

# ---- palette: the set's seven seeds become the tones the families paint with ----------------
function C($hex){ [System.Drawing.Color]::FromArgb(255,[Convert]::ToInt32($hex.Substring(0,2),16),[Convert]::ToInt32($hex.Substring(2,2),16),[Convert]::ToInt32($hex.Substring(4,2),16)) }
function Scale($c,$f){ [System.Drawing.Color]::FromArgb(255,[Math]::Min(255,[int]($c.R*$f)),[Math]::Min(255,[int]($c.G*$f)),[Math]::Min(255,[int]($c.B*$f))) }
function Toward($c,$t,$k){ [System.Drawing.Color]::FromArgb(255,[int]($c.R+($t.R-$c.R)*$k),[int]($c.G+($t.G-$c.G)*$k),[int]($c.B+($t.B-$c.B)*$k)) }
$white = [System.Drawing.Color]::FromArgb(255,255,255,255)
function BuildPalette($sd){
  $m=C $sd.m; $k=C $sd.k; $s=C $sd.s; $h=C $sd.h; $bb=C $sd.b; $a=C $sd.a; $o=C $sd.o
  return @{
    O=$o; S=$s; K=$k; M=$m; H=$h; W=(Toward $h $white 0.55)
    B0=(Scale $bb 0.68); B=$bb; B1=(Toward $bb $white 0.28)
    ML=(Toward $m $h 0.45); MS=(Toward $m $k 0.5)                    # the body's mid-lit / mid-dark (PaintPlate)
    BL=(Toward $bb (Toward $bb $white 0.28) 0.5); BS=(Toward $bb (Scale $bb 0.68) 0.5)
    A0=(Scale $a 0.66); A=$a; A1=(Toward $a $white 0.45)
    F=(Scale $s 0.6)                                   # the shadow inside a hood
    E0=(C 'FF6E32'); E1=(C '4696FF'); E2=(C '96F0AA'); E3=(C 'D2A064')   # the four elements: fire, water, wind, earth (ElementalAttunement.ColorOf) -- five until 2026-10-01
  }
}

# ---- small helpers ---------------------------------------------------------------------
function Rows($m,$rows,$dy){ foreach ($r in $rows) { for ($x=$r[1];$x -le $r[2];$x++){ if ($x -ge 0 -and $x -lt 20 -and ($r[0]+$dy) -ge 0 -and ($r[0]+$dy) -lt 28) { $m[$x,($r[0]+$dy)] = $true } } } }
# (not "Clear": that is an alias of Clear-Host, and aliases outrank functions -- the face never opened)
function ClearBox($m,$x0,$y0,$x1,$y1){ for ($y=$y0;$y -le $y1;$y++){ for ($x=$x0;$x -le $x1;$x++){ if ($x -ge 0 -and $x -lt 20 -and $y -ge 0 -and $y -lt 28) { $m[$x,$y]=$false } } } }
function Line($g,$pts,$c,$dy=0){ foreach ($p in $pts) { Put $g $p[0] ($p[1]+$dy) $c } }
function Fill($g,$x0,$y0,$x1,$y1,$c){ for ($y=$y0;$y -le $y1;$y++){ for ($x=$x0;$x -le $x1;$x++){ Put $g $x $y $c } } }
function InMask($m,$x,$y){ if ($x -lt 0 -or $y -lt 0 -or $x -ge 20 -or $y -ge 28) { return $false }; return $m[$x,$y] }

# the closed helm shell every plate helm starts from: x5-15, y5-14 (+dy)
$shellRows = @(@(5,7,13),@(6,6,14),@(7,5,15),@(8,5,15),@(9,5,15),@(10,5,15),@(11,5,15),@(12,5,15),@(13,6,15),@(14,7,14))

# =========================== HELMS ===================================================
function DrawHelm($g,$fam,$opt,$dy){
  switch ($fam) {
    'greathelm' {
      $m=NewMask; Rows $m $shellRows $dy; PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'
      Fill $g 11 (10+$dy) 14 (10+$dy) 'S'; Fill $g 11 (9+$dy) 14 (9+$dy) 'H'      # visor slit under a brow ridge
      Fill $g 13 (11+$dy) 13 (12+$dy) 'K'                                          # nasal bar
      Fill $g 11 (13+$dy) 15 (13+$dy) 'K'                                          # cheek guard
      switch ($opt) {
        'crest'  { Fill $g 8 (4+$dy) 12 (4+$dy) 'A'; Put $g 10 (3+$dy) 'A1'; Put $g 9 (3+$dy) 'A0' }
        'tall'   { Fill $g 9 (2+$dy) 11 (4+$dy) 'A'; Put $g 10 (1+$dy) 'A1'; Put $g 8 (4+$dy) 'A0'; Put $g 12 (4+$dy) 'A0' }
        'fin'    { Line $g @(@(7,4),@(8,3),@(9,3),@(10,2),@(11,3),@(12,3),@(13,4)) 'A' $dy; Put $g 10 (1+$dy) 'A1' }
        'rivets' { Put $g 7 (7+$dy) 'H'; Put $g 9 (7+$dy) 'H'; Put $g 11 (7+$dy) 'H'; Put $g 13 (7+$dy) 'H' }
        'plume'  { Fill $g 9 (3+$dy) 11 (4+$dy) 'A'; Put $g 9 (2+$dy) 'A1'; Put $g 10 (2+$dy) 'A1'; Line $g @(@(8,2),@(7,2),@(6,3),@(5,4),@(4,5),@(3,6)) 'A' $dy; Put $g 4 (6+$dy) 'A0'; Put $g 3 (7+$dy) 'A0' }   # a horsetail crest sweeping back off the crown (Gorewrought)
        'cross'  { Fill $g 6 (4+$dy) 14 (4+$dy) 'B'; Put $g 6 (4+$dy) 'B1'; Put $g 14 (4+$dy) 'B0'; Fill $g 4 (8+$dy) 4 (11+$dy) 'B'; Fill $g 16 (8+$dy) 16 (11+$dy) 'B'; Put $g 4 (11+$dy) 'B0'; Put $g 16 (11+$dy) 'B0'; Fill $g 12 (6+$dy) 12 (12+$dy) 'A'; Fill $g 10 (9+$dy) 14 (9+$dy) 'A'; Put $g 12 (9+$dy) 'A1'; Put $g 12 (12+$dy) 'A0'; Fill $g 11 (13+$dy) 15 (13+$dy) 'B' }   # the bucket helm: a flat steel rim wider than the crown, cheek plates out past the shell, a lit cross-visor down the face (Rampart)
      }
    }
    'crownhelm' {
      $m=NewMask; Rows $m $shellRows $dy; PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'
      Fill $g 11 (10+$dy) 14 (10+$dy) 'S'; Fill $g 13 (11+$dy) 13 (12+$dy) 'K'
      Fill $g 7 (4+$dy) 13 (4+$dy) 'A'; Line $g @(@(7,3),@(10,3),@(13,3),@(10,2)) 'A' $dy; Put $g 10 (1+$dy) 'A1'; Put $g 10 (6+$dy) 'W'
    }
    'wingedhelm' {
      $m=NewMask; Rows $m $shellRows $dy; ClearBox $m 11 (8+$dy) 15 (13+$dy)         # the face stays open
      PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'
      Fill $g 11 (8+$dy) 11 (11+$dy) 'K'; Put $g 11 (7+$dy) 'H'                    # nasal bar hanging off the brow
      Line $g @(@(4,7),@(3,7),@(3,6),@(2,6),@(2,5),@(4,9),@(3,9),@(2,9)) 'A' $dy; Put $g 2 (4+$dy) 'A1'; Put $g 1 (9+$dy) 'A1'     # wing plates sweeping back
    }
    'demonhorn' {
      $m=NewMask; Rows $m $shellRows $dy; PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'
      Fill $g 11 (10+$dy) 14 (10+$dy) 'S'; Fill $g 11 (13+$dy) 15 (13+$dy) 'K'
      Line $g @(@(6,4),@(7,4),@(5,3),@(6,3),@(4,2),@(5,2),@(4,1)) 'B' $dy; Put $g 5 (0+$dy) 'B1'; Put $g 4 (1+$dy) 'B1'; Put $g 7 (5+$dy) 'B0'     # back horn, two pixels thick at the root
      Line $g @(@(13,4),@(14,4),@(14,3),@(15,3),@(15,2),@(16,2)) 'B' $dy; Put $g 16 (1+$dy) 'B1'; Put $g 13 (5+$dy) 'B0'      # front horn
    }
    'coif' {
      $m=NewMask; Rows $m $shellRows $dy; ClearBox $m 11 (8+$dy) 15 (13+$dy)
      PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'
      for ($y=6;$y -le 13;$y++){ for ($x=6;$x -le 10;$x++){ if ((InMask $m $x ($y+$dy)) -and (Get $g $x ($y+$dy)) -ne 'O' -and (($x+$y) % 2 -eq 0)) { Put $g $x ($y+$dy) 'K' } } }   # mail
      Fill $g 6 (7+$dy) 14 (7+$dy) 'B'                                             # leather brow band
    }
    'deephood' {
      $m=NewMask; Rows $m @(@(4,6,12),@(5,5,14),@(6,5,15),@(7,5,15),@(8,5,15),@(9,5,15),@(10,5,15),@(11,5,15),@(12,5,15),@(13,5,15),@(14,6,14)) $dy
      Rows $m @(@(9,4,4),@(10,4,4),@(11,4,4),@(12,3,4),@(13,3,4),@(14,3,3),@(15,3,3)) $dy   # cloth trailing down the back
      # Seven hoods in the mod; the cut of the cloth is what tells them apart at a glance,
      # before the colour does. Each option changes the SILHOUETTE, not just the paint.
      switch ($opt) {
        'peak'  { Rows $m @(@(3,7,10),@(2,8,9),@(1,8,8)) $dy }                                    # a tall pointed cowl
        'wide'  { Rows $m @(@(7,4,16),@(8,4,16),@(9,3,16),@(10,3,16),@(11,4,16)) $dy }           # sides that droop wide
        'tail'  { Rows $m @(@(15,2,3),@(16,2,2),@(17,1,2),@(18,1,1)) $dy }                       # cloth trailing far down
        'tatty' { Rows $m @(@(15,2,2),@(16,3,3)) $dy; ClearBox $m 3 (13+$dy) 3 (13+$dy); ClearBox $m 4 (11+$dy) 4 (11+$dy) }   # torn, holes in it
        'crownpeak' { Rows $m @(@(3,8,12),@(2,9,11),@(1,10,10)) $dy }
        'veil'  { Rows $m @(@(3,8,11),@(2,9,10),@(15,11,15),@(16,12,14)) $dy }                    # a low point, and a veil hanging past the chin
        'ears'  { Rows $m @(@(3,6,8),@(2,6,7),@(1,6,6),@(3,10,12),@(2,11,12),@(1,12,12)) $dy }   # a wolf's pelt, its two ears still standing on the crown (Wildstalker)
      }
      PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'
      Fill $g 11 (9+$dy) 14 (13+$dy) 'F'; Fill $g 15 (10+$dy) 15 (12+$dy) 'F'      # the face is shadow
      Put $g 12 (10+$dy) 'A'; Put $g 13 (10+$dy) 'A'                               # lit eyes
      switch ($opt) {
        'feather'   { Line $g @(@(5,4),@(4,3),@(3,2)) 'A' $dy; Put $g 2 (1+$dy) 'A1' }
        'lens'      { Put $g 13 (10+$dy) 'A'; Put $g 14 (10+$dy) 'A'; Put $g 14 (9+$dy) 'A0'; Put $g 13 (10+$dy) 'W'; Put $g 16 (10+$dy) 'A0'; Put $g 16 (9+$dy) 'A' }   # the monocle's rim stands off the face
        'crownpeak' { Fill $g 6 (6+$dy) 14 (6+$dy) 'B'; Put $g 10 (6+$dy) 'B1' }                # a bone circlet round the cowl
        'tatty'     { Put $g 4 (11+$dy) 'F' }
        'ears'      { Put $g 7 (3+$dy) 'B'; Put $g 11 (3+$dy) 'B'; Put $g 12 (10+$dy) 'A1' }    # the pale inside of the ears, and one eye catching the light
        'veil'      {
          # THE RITUALIST'S VEIL (the Cursed Mage's pre-hardmode rung, 2026-09-30): only the eyes
          # show -- the cloth drops over the mouth and hangs past the chin, a bone-bead hem at
          # its end, and the lit eyes above it.
          Fill $g 11 (11+$dy) 14 (14+$dy) 'M'; Fill $g 11 (11+$dy) 14 (11+$dy) 'K'; Fill $g 12 (15+$dy) 14 (15+$dy) 'S'
          Put $g 12 (16+$dy) 'B'; Put $g 13 (16+$dy) 'B1'; Put $g 14 (16+$dy) 'B'
          Put $g 12 (10+$dy) 'A1'; Put $g 13 (10+$dy) 'A1'
        }
        'ironmask'  { Fill $g 11 (9+$dy) 15 (13+$dy) 'K'; Fill $g 11 (10+$dy) 14 (10+$dy) 'A'; Put $g 15 (10+$dy) 'A0'; Put $g 12 (12+$dy) 'S'; Put $g 14 (12+$dy) 'S'; Put $g 11 (13+$dy) 'O'; Put $g 15 (9+$dy) 'H' }   # the executioner: an iron mask under the hood, one glowing slit (Carnifex)
        'horns'     {
          # THE PACT'S PRICE (Ruinsworn, the Cursed Mage's last rung): two horns of pale bone
          # grown out through the cowl, curling back and forward, and eyes burning violet.
          # Not the Warrior's horned helm (Hemocarnage): cloth, with the horns grown through it.
          Line $g @(@(6,4),@(7,4),@(5,3),@(6,3),@(4,2),@(5,2)) 'B' $dy; Put $g 4 (1+$dy) 'B1'; Put $g 3 (2+$dy) 'B0'; Put $g 7 (5+$dy) 'B0'      # the back horn sweeps out and back, two pixels thick at the root
          Line $g @(@(11,4),@(12,4),@(12,3),@(13,3),@(13,2),@(14,2)) 'B' $dy; Put $g 14 (1+$dy) 'B1'; Put $g 15 (2+$dy) 'B0'; Put $g 11 (5+$dy) 'B0'   # the front horn sweeps out and forward
          Put $g 12 (10+$dy) 'A1'; Put $g 13 (10+$dy) 'A1'
        }
      }
    }
    'diadem' {
      Fill $g 6 (6+$dy) 14 (6+$dy) 'A'; Fill $g 8 (6+$dy) 10 (6+$dy) 'A1'; Put $g 6 (6+$dy) 'A0'; Put $g 14 (6+$dy) 'A0'
      if ($opt -eq 'band') {
        # a fighter's headband: the same band, no peak, two tails knotted at the back and trailing (Ironknuckle)
        Fill $g 6 (7+$dy) 14 (7+$dy) 'A0'; Put $g 9 (7+$dy) 'A'; Put $g 12 (7+$dy) 'A'
        Line $g @(@(5,7),@(4,8),@(4,9),@(3,10)) 'A' $dy; Put $g 5 (8+$dy) 'A0'; Put $g 3 (11+$dy) 'A0'; Put $g 5 (9+$dy) 'A1'
      } else {
        Line $g @(@(8,5),@(10,5),@(10,4),@(12,5)) 'A' $dy; Put $g 10 (3+$dy) 'A1'; Put $g 8 (4+$dy) 'A0'; Put $g 12 (4+$dy) 'A0'
      }
      if ($opt -eq 'halo') {
        # the well worn as a halo (Boundless, the Infinity Mage's last rung): a flat ring of light
        # floating over the peak, seen edge-on -- lit on top, its ends a shade down
        Fill $g 8 (1+$dy) 12 (1+$dy) 'A'; Put $g 10 (1+$dy) 'A1'; Put $g 7 (2+$dy) 'A0'; Put $g 13 (2+$dy) 'A0'; Put $g 9 (1+$dy) 'W'
      }
      Put $g 13 (6+$dy) 'W'
    }
    'wizardhat' {
      # THE MAGE'S OWN HAT (Manaweave, the Infinity Mage's first rung): the plain Mage's
      # silhouette -- vanilla's Wizard Hat -- because the Infinity Mage IS the plain Mage,
      # perfected. A tall cone leaning back to a drooping tip, a wide brim, a band with a rune.
      $m=NewMask; Rows $m @(@(1,4,7),@(2,6,10),@(3,7,11),@(4,7,12),@(5,7,13),@(6,6,14)) $dy
      PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'
      Put $g 3 (2+$dy) 'K'; Put $g 3 (3+$dy) 'O'                                              # the tip droops behind
      Fill $g 6 (6+$dy) 14 (6+$dy) 'B'; Put $g 7 (6+$dy) 'B0'; Put $g 13 (6+$dy) 'B1'          # the band
      Put $g 11 (6+$dy) 'A'; Put $g 11 (5+$dy) 'A1'; Put $g 12 (6+$dy) 'A0'                    # the rune on it
      Fill $g 3 (7+$dy) 16 (7+$dy) 'K'; Fill $g 4 (7+$dy) 15 (7+$dy) 'M'; Put $g 3 (7+$dy) 'O'; Put $g 16 (7+$dy) 'O'   # the brim
      Fill $g 6 (8+$dy) 14 (8+$dy) 'S'                                                        # its shadow on the brow
    }
    'witchhat' {
      # THE HEX-CASTER'S HAT (Hexbinder, the Cursed Mage's first rung): not the Mage's own
      # wizard hat (Manaweave, its tip drooping behind) -- a crooked witch's hat, the cone
      # bent FORWARD over the face, a wide brim drooping at the front, a band with a lit buckle.
      $m=NewMask; Rows $m @(@(1,12,13),@(2,10,12),@(3,9,11),@(4,8,12),@(5,7,13),@(6,6,14)) $dy
      PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'
      Put $g 14 (1+$dy) 'K'; Put $g 14 (2+$dy) 'O'                                            # the bent tip hangs forward
      Fill $g 6 (6+$dy) 14 (6+$dy) 'B'; Put $g 6 (6+$dy) 'B0'; Put $g 14 (6+$dy) 'B1'          # the band
      Fill $g 9 (6+$dy) 10 (6+$dy) 'A'; Put $g 9 (5+$dy) 'A1'                                   # its buckle, lit
      Fill $g 2 (7+$dy) 17 (7+$dy) 'K'; Fill $g 3 (7+$dy) 16 (7+$dy) 'M'; Put $g 2 (7+$dy) 'O'; Put $g 17 (8+$dy) 'O'   # the brim, drooping at the front
      Fill $g 6 (8+$dy) 14 (8+$dy) 'S'                                                          # its shadow on the brow
    }
    'turban' {
      # THE ATTUNER'S WRAP (Attuner, the Elementalist's first rung): cloth wound round the head in
      # folds that climb to the front, a sky stone at the brow with a plume leaning back behind it,
      # and a tail of cloth down the nape. Not a hood (five Mage sets wear one), not a hat.
      $m=NewMask; Rows $m @(@(3,8,12),@(4,6,14),@(5,5,15),@(6,5,15),@(7,5,15),@(8,5,10),@(9,5,8)) $dy
      Rows $m @(@(9,4,4),@(10,3,4),@(11,3,4),@(12,3,3),@(13,3,3)) $dy                        # the tail down the nape
      PaintPlate $g $m 'B' 'B1' 'B0' 'O' 'S' 'W'
      Line $g @(@(6,6),@(7,6),@(8,5),@(9,5),@(10,4),@(11,4)) 'B0' $dy                          # the folds, climbing to the front
      Line $g @(@(7,8),@(8,7),@(9,7),@(10,6),@(11,6),@(12,5),@(13,5)) 'B0' $dy
      Fill $g 13 (6+$dy) 14 (7+$dy) 'A'; Put $g 13 (6+$dy) 'A1'; Put $g 14 (7+$dy) 'A0'           # the stone at the brow
      Put $g 12 (3+$dy) 'K'; Line $g @(@(12,2),@(11,1),@(10,0)) 'M' $dy; Line $g @(@(11,2),@(10,1)) 'H' $dy   # the plume: a feather two pixels wide, leaning back (one pixel read as an antenna)
    }
    'elementcrown' {
      # THE FOUR, CROWNED (Quintessence, the Elementalist's last rung): a gold circlet and four
      # crystals set in it, one per element -- fire, water, wind, earth, back to front -- the two
      # in the middle the tallest, and a white stone at the centre of the band. (Five crystals,
      # with ice and lightning, until the Elementalist kept four elements on 2026-10-01.)
      Fill $g 6 (6+$dy) 14 (6+$dy) 'B'; Fill $g 8 (6+$dy) 10 (6+$dy) 'B1'; Put $g 6 (6+$dy) 'B0'; Put $g 14 (6+$dy) 'B0'   # the circlet
      Fill $g 6 (7+$dy) 14 (7+$dy) 'B0'                                                                                  # its lower rim, in shade
      Put $g 7 (5+$dy) 'E0'; Put $g 7 (4+$dy) 'E0'                                                                      # fire
      Put $g 9 (5+$dy) 'E1'; Put $g 9 (4+$dy) 'E1'; Put $g 9 (3+$dy) 'E1'; Put $g 9 (2+$dy) 'E1'                     # water, tall
      Put $g 11 (5+$dy) 'E2'; Put $g 11 (4+$dy) 'E2'; Put $g 11 (3+$dy) 'E2'; Put $g 11 (2+$dy) 'E2'                 # wind, tall
      Put $g 13 (5+$dy) 'E3'; Put $g 13 (4+$dy) 'E3'                                                                    # earth
      Put $g 10 (6+$dy) 'A'; Put $g 11 (6+$dy) 'A1'                                                                      # the white stone
    }
    'huntercap' {
      # THE STALKER'S CAP (Stalker, the Archer's first rung, 2026-10-02): not a hood -- the Ranger's
      # other two leather sets wear one -- a hunter's cap cocked forward, its back turned up in a
      # flap, a leather band, and a long red feather standing up and back off the band: the mark.
      $m=NewMask; Rows $m @(@(3,8,12),@(4,7,13),@(5,6,15),@(6,5,16)) $dy
      Rows $m @(@(4,5,5),@(3,4,5),@(2,4,4)) $dy                                                # the turned-up flap at the back
      PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'
      Fill $g 6 (6+$dy) 14 (6+$dy) 'B'; Put $g 6 (6+$dy) 'B0'; Put $g 14 (6+$dy) 'B1'            # the band
      Put $g 16 (6+$dy) 'K'                                                                    # the bill's edge, forward
      Line $g @(@(7,5),@(7,4),@(6,3),@(6,2),@(5,1),@(5,0)) 'A' $dy; Line $g @(@(8,4),@(7,3),@(7,2),@(6,1)) 'A0' $dy; Put $g 4 (0+$dy) 'A1'   # the feather, two pixels wide, standing up and back
      Fill $g 6 (7+$dy) 15 (7+$dy) 'S'                                                         # the cap's shadow on the brow
    }
    'hawkhelm' {
      # THE HAWK (Sunhawk, the Archer's last rung, 2026-10-02): a closed bronze helm whose front is a
      # golden hooked beak over the face, one lit eye in the slit above it, and cream feathers swept
      # back off the crown in three ranks. Not a hood, not a cap, not a horn: the raptor itself.
      $m=NewMask; Rows $m $shellRows $dy; PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'
      Fill $g 11 (9+$dy) 14 (9+$dy) 'S'; Put $g 13 (9+$dy) 'A'; Put $g 14 (9+$dy) 'A1'           # the eye in its slit
      Fill $g 11 (8+$dy) 15 (8+$dy) 'K'                                                        # the brow ridge over it
      $bk=NewMask; Rows $bk @(@(10,14,16),@(11,15,17),@(12,16,17),@(13,16,16)) $dy              # the beak, hooked down past the face
      for ($y=0;$y -lt 28;$y++){ for ($x=0;$x -lt 20;$x++){ if ($bk[$x,$y]) { Put $g $x $y 'A' } } }
      Put $g 16 (10+$dy) 'A1'; Put $g 17 (12+$dy) 'A0'; Put $g 16 (13+$dy) 'A0'; Put $g 15 (12+$dy) 'K'
      Line $g @(@(8,4),@(7,4),@(6,4),@(5,4),@(4,5),@(3,5),@(2,6)) 'B' $dy; Put $g 1 (6+$dy) 'B1'; Put $g 9 (4+$dy) 'B1'   # the upper rank of feathers, lying back off the crown
      Line $g @(@(5,6),@(4,6),@(3,7),@(2,8)) 'B0' $dy; Put $g 1 (8+$dy) 'B'                                         # the lower rank, in its shade
      Line $g @(@(4,9),@(3,9),@(2,10)) 'B' $dy; Put $g 1 (10+$dy) 'B1'                                               # a third at the nape
    }
    'flamecrest' {
      # THE TITAN (Titanfist, 2026-09-17): a steel cap that leaves the eyes open, a gold guard over
      # the jaw, and a crest of three gold flames rising off the crown -- the gates burning on
      # the Peleador who opened them all. Not horns (Hemocarnage), not a crown (the old one).
      $m=NewMask; Rows $m $shellRows $dy; ClearBox $m 11 (8+$dy) 15 (10+$dy)          # the eyes stay open
      PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'
      Fill $g 11 (11+$dy) 15 (13+$dy) 'A'; Fill $g 12 (11+$dy) 14 (11+$dy) 'A1'; Fill $g 11 (13+$dy) 15 (13+$dy) 'A0'   # the jaw guard
      Put $g 12 (12+$dy) 'K'; Put $g 14 (12+$dy) 'K'                                                                  # its vents
      Put $g 10 (4+$dy) 'A0'; Line $g @(@(10,3),@(10,2)) 'A' $dy; Put $g 10 (1+$dy) 'A1'                              # the centre tongue, tallest, darker at its root
      Put $g 8 (4+$dy) 'A0'; Put $g 7 (3+$dy) 'A'; Put $g 7 (2+$dy) 'A1'                                             # the back tongue leans back
      Put $g 12 (4+$dy) 'A0'; Put $g 13 (3+$dy) 'A'; Put $g 13 (2+$dy) 'A1'                                          # the front tongue leans forward
    }
    'optic' {
      $m=NewMask; Rows $m $shellRows $dy; PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'
      Fill $g 11 (8+$dy) 14 (11+$dy) 'A'; Put $g 12 (9+$dy) 'W'; Put $g 11 (8+$dy) 'A0'; Put $g 14 (11+$dy) 'A0'   # the lens
      Fill $g 6 (7+$dy) 10 (7+$dy) 'H'
      if ($opt -eq 'antenna') { Fill $g 6 (2+$dy) 6 (4+$dy) 'K'; Put $g 6 (1+$dy) 'A' }
      if ($opt -eq 'visor')   { Fill $g 10 (8+$dy) 15 (8+$dy) 'A'; Fill $g 11 (12+$dy) 14 (12+$dy) 'K' }
    }
    'goggles' {
      # THE COILWRIGHT'S GOGGLES (Coilwright, the Energy Gunner's first rung, 2026-12-05): a
      # tinkerer's leather cap snug to the brow, an ear flap down the back, and big copper-rimmed
      # goggles strapped over the eyes, their lens lit with the class's cyan. Not the Reactor's
      # closed optic (a helm), not a hat: the workshop.
      $m=NewMask; Rows $m @(@(3,8,12),@(4,6,14),@(5,5,15),@(6,5,15),@(7,5,14)) $dy
      Rows $m @(@(8,5,7),@(9,5,7),@(10,5,6)) $dy                                              # the ear flap down the back
      PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'
      Line $g @(@(8,3),@(9,4),@(10,5),@(10,6)) 'K' $dy                                          # the cap's seam, crown to brow
      Put $g 6 (10+$dy) 'B'                                                                    # the flap's copper snap
      Fill $g 6 (9+$dy) 10 (9+$dy) 'K'                                                         # the strap round the head
      Fill $g 11 (8+$dy) 15 (11+$dy) 'B'; Put $g 11 (8+$dy) 'B1'; Put $g 15 (11+$dy) 'B0'; Put $g 11 (11+$dy) 'B0'   # the copper rim
      Fill $g 12 (9+$dy) 14 (10+$dy) 'A'; Put $g 12 (9+$dy) 'A1'; Put $g 14 (10+$dy) 'A0'         # the lens, lit
      Put $g 16 (9+$dy) 'K'; Put $g 16 (10+$dy) 'K'                                             # the rim's edge, forward
    }
    'fusionhelm' {
      # THE FUSION EXO'S HELM (Fusion Exo, the Energy Gunner's last rung, 2026-12-05): a closed white
      # helm with one wide visor burning fusion-orange across the face and round the side, a dark
      # frame above and below it, a steel cell over the ear, and a low ridge down the crown. Not the
      # Reactor's round optic: the visor is a band, the shell is pale.
      $m=NewMask; Rows $m $shellRows $dy; Rows $m @(@(4,8,12)) $dy; PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'
      Fill $g 9 (8+$dy) 15 (8+$dy) 'S'; Fill $g 10 (11+$dy) 15 (11+$dy) 'S'                      # the visor's frame
      Fill $g 9 (9+$dy) 15 (10+$dy) 'A'; Put $g 9 (9+$dy) 'A0'; Put $g 9 (10+$dy) 'A0'; Put $g 14 (9+$dy) 'A1'; Put $g 15 (9+$dy) 'A1'   # the visor band, hottest at the front
      Fill $g 6 (10+$dy) 7 (12+$dy) 'B'; Put $g 6 (10+$dy) 'B1'; Put $g 7 (11+$dy) 'A'              # the cell over the ear, lit
      Line $g @(@(8,4),@(9,4),@(10,4),@(11,4),@(12,4)) 'B' $dy; Put $g 10 (4+$dy) 'B1'                # the ridge down the crown
      Put $g 12 (13+$dy) 'S'; Put $g 14 (13+$dy) 'S'                                            # the chin vents
    }
    'tricorne' {
      # THE DUELIST'S TRICORNE (Duelist, the Gunslinger's first rung, 2026-10-07): a low crown and a
      # brim cocked up into a point at the front and one at the back, laced in silver along its
      # edge, a white cockade on the side. Not the Rig's flat brim, not a cap: the duel's hat.
      $m=NewMask; Rows $m @(@(4,8,12),@(5,7,13),@(6,6,14)) $dy; PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'
      Fill $g 3 (7+$dy) 17 (7+$dy) 'M'; Fill $g 6 (7+$dy) 14 (7+$dy) 'H'                                           # the brim
      Fill $g 3 (6+$dy) 4 (6+$dy) 'M'; Fill $g 2 (5+$dy) 3 (5+$dy) 'M'; Put $g 2 (4+$dy) 'B'                       # cocked up at the back...
      Fill $g 16 (6+$dy) 17 (6+$dy) 'M'; Fill $g 17 (5+$dy) 18 (5+$dy) 'M'; Put $g 18 (4+$dy) 'B'                  # ...and at the front, into points
      Fill $g 5 (8+$dy) 15 (8+$dy) 'B0'; Put $g 4 (7+$dy) 'B'; Put $g 16 (7+$dy) 'B'; Put $g 3 (6+$dy) 'B1'; Put $g 17 (6+$dy) 'B1'   # the silver lace
      Fill $g 10 (5+$dy) 11 (6+$dy) 'A'; Put $g 10 (5+$dy) 'A1'; Put $g 11 (6+$dy) 'A0'                            # the cockade
    }
    'marshalhat' {
      # THE MARSHAL'S HAT (Marshal, the Gunslinger's last rung, 2026-10-07): a tall crown pinched at
      # the top, a wide brim curled up at both ends, a gold band, and the star of the law pinned to
      # the crown's front. Paler and taller than the Rig's: high noon.
      $m=NewMask; Rows $m @(@(1,8,12),@(2,7,13),@(3,7,13),@(4,7,13),@(5,7,13),@(6,6,14)) $dy; PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'
      Put $g 10 (1+$dy) 'K'; Put $g 10 (2+$dy) 'K'                                                                   # the pinch in the crown
      Fill $g 6 (6+$dy) 14 (6+$dy) 'B'; Put $g 6 (6+$dy) 'B0'; Put $g 14 (6+$dy) 'B1'                               # the gold band
      Put $g 12 (3+$dy) 'A1'; Fill $g 11 (4+$dy) 13 (4+$dy) 'A'; Put $g 12 (5+$dy) 'A0'                             # the star
      Fill $g 3 (7+$dy) 17 (7+$dy) 'K'; Fill $g 4 (7+$dy) 16 (7+$dy) 'M'; Fill $g 6 (7+$dy) 14 (7+$dy) 'H'          # the wide brim...
      Fill $g 2 (6+$dy) 3 (6+$dy) 'M'; Fill $g 17 (6+$dy) 18 (6+$dy) 'M'; Fill $g 1 (5+$dy) 2 (5+$dy) 'K'; Fill $g 18 (5+$dy) 19 (5+$dy) 'K'   # ...curled up at both ends
      Fill $g 5 (8+$dy) 15 (8+$dy) 'O'
    }
    'brimhat' {
      $m=NewMask; Rows $m @(@(2,7,13),@(3,7,13),@(4,7,13),@(5,7,13),@(6,6,14)) $dy; PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'
      Fill $g 7 (6+$dy) 13 (6+$dy) 'B'; Put $g 12 (6+$dy) 'A'                        # band and clasp
      Fill $g 4 (7+$dy) 16 (7+$dy) 'K'; Fill $g 5 (7+$dy) 15 (7+$dy) 'M'; Put $g 4 (7+$dy) 'O'; Put $g 16 (7+$dy) 'O'   # brim
      Fill $g 5 (8+$dy) 15 (8+$dy) 'O'
    }
    'beastskull' {
      $m=NewMask; Rows $m @(@(4,7,13),@(5,6,14),@(6,5,15),@(7,5,15),@(8,5,15),@(9,5,14)) $dy
      PaintPlate $g $m 'B' 'B1' 'B0' 'O' 'S' 'W'                                             # the skull
      Put $g 12 (7+$dy) 'S'; Put $g 13 (7+$dy) 'S'; Put $g 12 (8+$dy) 'S'          # its socket, over the wearer's eyes
      $hide=NewMask; Rows $hide @(@(10,5,10),@(11,5,10),@(12,5,10),@(13,5,10),@(14,6,10)) $dy
      PaintPlate $g $hide 'M' 'H' 'K' 'O' 'S'                                           # hide down the back of the head
      Fill $g 13 (12+$dy) 15 (13+$dy) 'B'; Put $g 15 (12+$dy) 'B1'                 # the jaw
      if ($opt -eq 'horn')  { Line $g @(@(6,3),@(5,2),@(4,1)) 'B' $dy; Put $g 4 (0+$dy) 'B1' }
      if ($opt -eq 'tusks') { Put $g 16 (11+$dy) 'B1'; Put $g 16 (10+$dy) 'B'; Put $g 16 (13+$dy) 'B1' }
      if ($opt -eq 'antlers') {
        # THE PRIMEVAL (the Beast Tamer's last rung, 2026-12-08): the skull crowned with two antlers
        # that branch back and forward, and a green fire lit in its socket -- older than the alpha.
        Line $g @(@(7,3),@(6,2),@(5,2),@(4,2),@(3,1)) 'B' $dy; Put $g 5 (1+$dy) 'B1'; Put $g 3 (1+$dy) 'B1'; Put $g 7 (3+$dy) 'B0'
        Line $g @(@(12,3),@(13,2),@(14,2),@(15,2),@(16,1)) 'B' $dy; Put $g 14 (1+$dy) 'B1'; Put $g 16 (1+$dy) 'B1'; Put $g 12 (3+$dy) 'B0'
        Put $g 12 (7+$dy) 'A'; Put $g 13 (7+$dy) 'A1'; Put $g 12 (8+$dy) 'A0'
      }
    }
    'ritualmask' {
      $m=NewMask; Rows $m @(@(5,6,10),@(6,5,10),@(7,5,10),@(8,5,10),@(9,5,10),@(10,5,10),@(11,5,10),@(12,5,10),@(13,6,10)) $dy
      PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'                                              # cloth over the back of the head
      Fill $g 10 (7+$dy) 15 (13+$dy) 'A'; Fill $g 10 (7+$dy) 10 (13+$dy) 'A0'; Put $g 15 (7+$dy) 'A1'   # the mask
      Fill $g 12 (9+$dy) 13 (9+$dy) 'S'; Fill $g 12 (12+$dy) 14 (12+$dy) 'S'
      Line $g @(@(5,4),@(6,3),@(7,3),@(8,2),@(9,2),@(10,2),@(11,3),@(12,3),@(13,4),@(14,4),@(15,5),@(4,7)) 'A0' $dy   # the halo: one unbroken arc (seven separate dots, four of them floating, read as dust at 1x; 2026-12-05)
      Put $g 6 (2+$dy) 'A1'; Put $g 9 (1+$dy) 'A1'; Put $g 12 (2+$dy) 'A1'                # and its spikes, standing on it
    }
    'heraldcap' {
      # THE HERALD'S CAP (Herald, the Advanced Summoner's first rung, 2026-12-06): a soft blue crown
      # puffed forward over a padded parchment roll, a long cloth tail hanging off its back down the
      # nape, and the host's gold badge on the roll at the front. Not a hood (no shadowed face), not
      # a brim: the one who announces the host.
      # One mask for crown, roll and tail, so the outline runs round the whole cap (a two-row roll
      # painted on its own was all outline: the cap read as a black blob, 2026-12-06).
      $m=NewMask; Rows $m @(@(1,8,12),@(2,7,14),@(3,6,15),@(4,6,15),@(5,5,16),@(6,5,16),@(7,5,16)) $dy
      Rows $m @(@(4,4,5),@(5,3,4),@(6,3,4),@(7,3,4),@(8,3,4),@(9,3,3),@(10,2,3),@(11,2,3),@(12,2,2)) $dy   # the tail down the nape
      PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'
      Fill $g 6 (5+$dy) 15 (5+$dy) 'B1'; Fill $g 6 (6+$dy) 15 (6+$dy) 'B'                        # the padded roll, lit on top
      Put $g 6 (6+$dy) 'B0'; Put $g 9 (6+$dy) 'B0'; Put $g 12 (6+$dy) 'B0'                      # its quilting
      Fill $g 14 (5+$dy) 15 (6+$dy) 'A'; Put $g 14 (5+$dy) 'A1'; Put $g 15 (6+$dy) 'A0'          # the badge at the front
    }
    'sunburst' {
      # THE ASCENDANT'S CROWN (Ascendant, the Advanced Summoner's last rung, 2026-12-06): an ivory cap
      # under a gold band, and rays of light standing round it like a sunburst -- the middle one the
      # tallest, the outer ones leaning out -- with a white stone at the front. Not the Mage's diadem
      # (a band and a peak), not the Elementalist's four crystals: the crown the host gives.
      $m=NewMask; Rows $m @(@(3,7,13),@(4,6,14),@(5,6,14)) $dy; PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'   # the cap (three rows, so the ivory shows inside its outline)
      Fill $g 6 (6+$dy) 14 (6+$dy) 'B'; Put $g 6 (6+$dy) 'B0'; Put $g 14 (6+$dy) 'B1'          # the band...
      Fill $g 6 (7+$dy) 14 (7+$dy) 'B0'                                                        # ...its lower rim, in shade
      Put $g 12 (6+$dy) 'A'; Put $g 13 (6+$dy) 'W'                                              # the stone at the front
      Line $g @(@(10,3),@(10,2),@(10,1)) 'A' $dy; Put $g 10 (0+$dy) 'A1'                         # the middle ray, tallest
      Line $g @(@(8,3),@(8,2)) 'A' $dy; Put $g 8 (1+$dy) 'A1'                                    # the inner rays
      Line $g @(@(12,3),@(12,2)) 'A' $dy; Put $g 12 (1+$dy) 'A1'
      Line $g @(@(6,4),@(5,3)) 'A' $dy; Put $g 4 (2+$dy) 'A1'                                    # the outer rays lean out
      Line $g @(@(14,4),@(15,3)) 'A' $dy; Put $g 16 (2+$dy) 'A1'
    }
    'weldmask' {
      # THE SALVAGER'S MASK (Salvager, the Tech Summoner's first rung, 2026-12-10): a welder's mask
      # flipped down -- a flat shield standing out past the face, its chin jutting forward, one dark
      # lens across it with the arc's blue caught in it, the hinge bolt at the temple -- over a
      # leather cap snug to the crown. Not the Coilwright's goggles (a cap and two lenses), not a
      # closed helm: the scrapyard.
      $cap=NewMask; Rows $cap @(@(4,7,11),@(5,6,11),@(6,5,11),@(7,5,11),@(8,5,10),@(9,5,10),@(10,5,10),@(11,5,10),@(12,6,10)) $dy   # down over the nape
      PaintPlate $g $cap 'B' 'B1' 'B0' 'O' 'S' 'W'                                              # the leather cap
      $m=NewMask; Rows $m @(@(5,12,15),@(6,12,16),@(7,12,16),@(8,11,16),@(9,11,17),@(10,11,17),@(11,11,17),@(12,11,17),@(13,12,17),@(14,13,16)) $dy
      PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'                                                  # the shield, down over the face
      Fill $g 13 (9+$dy) 16 (10+$dy) 'S'; Put $g 12 (9+$dy) 'K'; Put $g 12 (10+$dy) 'K'          # the dark lens...
      Put $g 14 (9+$dy) 'A'; Put $g 15 (9+$dy) 'A1'; Put $g 13 (10+$dy) 'A0'                      # ...the arc's blue caught in it
      Fill $g 12 (11+$dy) 16 (11+$dy) 'K'                                                       # the lens's frame, under it
      Put $g 11 (9+$dy) 'B1'; Put $g 11 (10+$dy) 'B0'                                           # the hinge bolt at the temple
      Put $g 14 (13+$dy) 'K'; Put $g 16 (13+$dy) 'K'                                            # the breathing slots in the chin
    }
    'mechhead' {
      # THE DREADNOUGHT'S HEAD (Dreadnought, the Tech Summoner's last rung, 2026-12-10): a war
      # machine's head -- a box wider than the skull with a flat top, one red eye burning in a dark
      # slot across the front, a steel grille for a jaw, a sensor fin on the crown and an exhaust
      # stub at the back. Not the Reactor's optic (a round lens), not a knight's greathelm (a visor
      # slit): the machine.
      $m=NewMask; Rows $m @(@(4,6,15),@(5,5,16),@(6,4,16),@(7,4,16),@(8,4,16),@(9,4,16),@(10,4,16),@(11,4,16),@(12,5,16),@(13,6,16),@(14,7,15)) $dy
      PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'
      Fill $g 10 (7+$dy) 16 (7+$dy) 'H'                                                         # the brow over the slot
      Fill $g 10 (8+$dy) 16 (9+$dy) 'S'                                                         # the eye slot
      Put $g 13 (8+$dy) 'A0'; Put $g 14 (8+$dy) 'A'; Put $g 15 (8+$dy) 'A1'; Put $g 14 (9+$dy) 'A0'   # the red eye, burning forward
      Fill $g 12 (11+$dy) 16 (12+$dy) 'B'; Put $g 12 (11+$dy) 'B1'                              # the steel jaw...
      Put $g 13 (12+$dy) 'K'; Put $g 15 (12+$dy) 'K'; Put $g 14 (11+$dy) 'B0'                    # ...its grille
      Fill $g 9 (3+$dy) 12 (3+$dy) 'B'; Put $g 10 (2+$dy) 'B1'; Put $g 12 (3+$dy) 'B0'           # the sensor fin on the crown
      Put $g 6 (3+$dy) 'B0'; Put $g 6 (2+$dy) 'B'; Put $g 7 (3+$dy) 'K'                         # the exhaust stub at the back, standing on the crown
      Fill $g 5 (9+$dy) 6 (10+$dy) 'K'; Put $g 5 (9+$dy) 'B0'                                   # the vent over the ear
    }
  }
}

# =========================== CHESTS ==================================================
$plateChests = @('pauldronplate','bracedplate','chitin','corearmor','chainmail','aegis')

function DrawTorsoFamily($g,$m,$fam,$sd){
  $box = MaskBox $m; $top=$box[2]; $bottom=$box[3]
  if ($fam -eq 'cape') { $fam = switch ($sd.ctorso) { 'plate' {'pauldronplate'} 'rig' {'rig'} default {'robeflow'} } }
  switch ($fam) {
    'pauldronplate' { PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'; for ($x=0;$x -lt 20;$x++){ if ($m[$x,($bottom-1)]) { Put $g $x ($bottom-1) 'B' } }; Put $g 12 ($bottom-1) 'A' }
    'bracedplate'   { PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'; Line $g @(@(7,($top+2)),@(8,($top+3)),@(9,($top+4)),@(10,($top+5)),@(13,($top+2)),@(12,($top+3)),@(11,($top+4))) 'B'; Put $g 7 ($top+1) 'H'; Put $g 13 ($top+1) 'H'; for ($x=0;$x -lt 20;$x++){ if ($m[$x,($bottom-1)]) { Put $g $x ($bottom-1) 'B' } } }
    'chitin'        { PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'; foreach ($yy in @(($top+2),($top+4),($top+6))) { for ($x=0;$x -lt 20;$x++){ if ($m[$x,$yy] -and (Get $g $x $yy) -ne 'O') { Put $g $x $yy 'K' } } } }
    'corearmor'     { PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'; Fill $g 10 ($top+2) 11 ($top+3) 'A'; Put $g 10 ($top+2) 'W'; for ($y=$top+1;$y -le $bottom-1;$y++){ if ($m[8,$y]) { Put $g 8 $y 'K' }; if ($m[13,$y]) { Put $g 13 $y 'K' } } }
    'chainmail'     { PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'; for ($y=$top;$y -le $bottom;$y++){ for ($x=0;$x -lt 20;$x++){ if ($m[$x,$y] -and (Get $g $x $y) -ne 'O' -and (($x+$y) % 2 -eq 0)) { Put $g $x $y 'K' } } }; for ($x=0;$x -lt 20;$x++){ if ($m[$x,($bottom-1)]) { Put $g $x ($bottom-1) 'B' } } }
    'aegis'         { PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'; Fill $g 11 ($top+1) 13 ($top+2) 'A'; Put $g 12 ($top+3) 'A'; Put $g 12 ($top+1) 'A1'; Put $g 11 ($top+2) 'A0' }
    'robeflow'      { PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'; for ($y=$top+1;$y -le $bottom-1;$y++){ if ($m[12,$y]) { Put $g 12 $y 'H' } }; Line $g @(@(7,($bottom-1)),@(8,($bottom-2)),@(9,($bottom-3)),@(10,($bottom-4)),@(11,($bottom-5))) 'A' }
    'mantle'        { PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'; for ($y=$top;$y -le $top+1;$y++){ for ($x=0;$x -lt 20;$x++){ if ($m[$x,$y] -and (Get $g $x $y) -ne 'O') { Put $g $x $y 'B' } } }; for ($x=0;$x -lt 20;$x++){ if ($m[$x,($top+2)] -and (Get $g $x ($top+2)) -ne 'O') { Put $g $x ($top+2) 'B0' } } }
    'tatters'       { PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'; foreach ($x in @(6,8,10,12,14)) { if ($m[$x,$bottom]) { Put $g $x ($bottom+1) 'K'; if ($x -eq 10) { Put $g $x ($bottom+2) 'O' } } } }
    'rig'           { PaintPlate $g $m 'B' 'B1' 'B0' 'O' 'S' 'W'; Line $g @(@(7,($top+1)),@(8,($top+2)),@(9,($top+3)),@(10,($top+4)),@(11,($top+5)),@(12,($top+6))) 'K'; Fill $g 8 ($bottom-1) 9 ($bottom-1) 'K'; Put $g 8 ($bottom-2) 'H'; Put $g 12 ($bottom-1) 'K' }
    'duster'        { PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'; Put $g 12 ($top+1) 'H'; Put $g 13 ($top+2) 'H'; Put $g 12 ($top+2) 'H'; for ($x=6;$x -le 9;$x++){ if ($m[$x,$bottom]) { Put $g $x ($bottom+1) 'M'; Put $g $x ($bottom+2) 'K' } }; Put $g 6 ($bottom+2) 'O'; Put $g 9 ($bottom+2) 'O' }
    # the Coilwright's harness (2026-12-05): leather, a copper strap across it, an energy crystal at the chest, a belt
    'coilrig'       { PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'; Line $g @(@(7,($top+1)),@(8,($top+2)),@(9,($top+3)),@(10,($top+4)),@(11,($top+5)),@(12,($top+6))) 'B'; Fill $g 11 ($top+1) 12 ($top+2) 'A'; Put $g 11 ($top+1) 'A1'; Put $g 12 ($top+2) 'A0'; for ($x=0;$x -lt 20;$x++){ if ($m[$x,($bottom-1)] -and (Get $g $x ($bottom-1)) -ne 'O') { Put $g $x ($bottom-1) 'K' } }; Put $g 10 ($bottom-1) 'B1' }
  }
}

function DrawShoulder($g,$fam,$sd){
  if ($fam -eq 'cape') { $fam = switch ($sd.ctorso) { 'plate' {'pauldronplate'} 'rig' {'rig'} default {'mantle'} } }
  $m=NewMask
  switch ($fam) {
    'pauldronplate' { Rows $m @(@(12,4,8),@(13,3,8),@(14,3,8),@(15,4,7)) 0; PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'; Put $g 5 12 'H'; Put $g 6 12 'H' }
    'bracedplate'   { Rows $m @(@(12,4,8),@(13,3,8),@(14,3,8),@(15,4,7)) 0; PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'; Put $g 6 13 'H' }
    'chitin'        { Rows $m @(@(12,4,8),@(13,3,8),@(14,3,8),@(15,4,7)) 0; PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'; Put $g 4 11 'A'; Put $g 4 10 'A1'; Put $g 6 14 'K' }
    'corearmor'     { Rows $m @(@(12,3,8),@(13,3,8),@(14,3,8),@(15,3,8)) 0; PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'; Fill $g 4 13 7 13 'A' }
    'chainmail'     { Rows $m @(@(12,4,8),@(13,4,8),@(14,4,7)) 0; PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'; Put $g 5 13 'K'; Put $g 7 13 'K' }
    'aegis'         { Rows $m @(@(11,4,8),@(12,3,8),@(13,3,8),@(14,3,8),@(15,4,7)) 0; PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'; Fill $g 4 12 7 12 'H'; Put $g 5 13 'A' }
    'mantle'        { Rows $m @(@(12,4,8),@(13,4,8)) 0; PaintPlate $g $m 'B' 'B1' 'B0' 'O' 'S' 'W' }
    'rig'           { Rows $m @(@(12,4,8),@(13,4,8)) 0; PaintPlate $g $m 'B' 'B1' 'B0' 'O' 'S' 'W'; Put $g 6 12 'K' }
    # the Coilwright's shoulder: a copper coil, its windings in shade, a spark of the crystal on top
    'coilrig'       { Rows $m @(@(12,4,8),@(13,3,8),@(14,3,8),@(15,4,8)) 0; PaintPlate $g $m 'B' 'B1' 'B0' 'O' 'S' 'W'; foreach ($yy in @(13,15)) { for ($x=3;$x -le 8;$x++){ if ($m[$x,$yy] -and (Get $g $x $yy) -ne 'O') { Put $g $x $yy 'B0' } } }; Put $g 6 11 'A'; Put $g 6 10 'A1' }
    default         { }                                                             # robes carry nothing on the shoulder
  }
}

function DrawArmFamily($g,$arm,$hand,$fam){
  $u = MaskUnion $arm $hand
  if ((MaskCount $u) -eq 0) { return }
  if ($plateChests -contains $fam -or ($fam -eq 'cape' -and $script:ctorso -eq 'plate')) {
    PaintPlate $g $u 'M' 'H' 'K' 'O' 'S'
    for ($y=0;$y -lt 28;$y++){ for ($x=0;$x -lt 20;$x++){ if ($hand[$x,$y] -and (Get $g $x $y) -ne 'O') { Put $g $x $y 'K' } } }   # gauntlet
  } else {
    PaintPlate $g $u 'M' 'H' 'K' 'O' 'S'
    for ($y=0;$y -lt 28;$y++){ for ($x=0;$x -lt 20;$x++){ if ($hand[$x,$y] -and (Get $g $x $y) -ne 'O') { Put $g $x $y 'B' } } }   # glove / cuff
  }
}

# =========================== CAPE (five sets) ========================================
function DrawCape($g,$f){
  $dy = HeadBob $f
  $sway = 0
  if ($f -ge 6) { $sway = @(0,-1,-1,0,0,1,1,0,0,-1,-1,0,0,1)[($f-6) % 14] }
  if ($f -eq 5) { $sway = -2 }
  $m = NewMask
  for ($y=13;$y -le 24;$y++){
    $t = ($y-13)/11.0
    $lean = [int][Math]::Round($sway*$t)
    $x0 = 2 - [int][Math]::Floor($t*2) + $lean; $x1 = 7 + $lean          # hangs off the back (left) edge of the torso
    for ($x=$x0;$x -le $x1;$x++){ if ($x -ge 0 -and $x -lt 20) { $m[$x,($y+$dy)] = $true } }
  }
  PaintPlate $g $m 'B' 'B1' 'B0' 'O' 'S' 'W'
  for ($y=15;$y -le 23;$y++){ $lean=[int][Math]::Round($sway*(($y-13)/11.0)); if (InMask $m (4+$lean) ($y+$dy)) { Put $g (4+$lean) ($y+$dy) 'B0' } }
  for ($x=2;$x -le 7;$x++){ if (InMask $m $x (13+$dy)) { Put $g $x (13+$dy) 'K' } }
}

# =========================== LEGS ====================================================
function DrawLegsFamily($g,$m,$fam){
  $box = MaskBox $m; $top=$box[2]; $bottom=$box[3]
  $knee = $top + [int][Math]::Floor(($bottom-$top)/2)
  if ($fam -eq 'robehem') {
    # a skirt: each row filled from the mask's leftmost to its rightmost, so it covers both legs
    $sk = NewMask
    for ($y=$top;$y -le $bottom-1;$y++){ $lo=99;$hi=-1; for ($x=0;$x -lt 20;$x++){ if ($m[$x,$y]) { if($x -lt $lo){$lo=$x}; if($x -gt $hi){$hi=$x} } }; if ($hi -ge 0) { for ($x=$lo;$x -le $hi;$x++){ $sk[$x,$y]=$true } } }
    for ($x=0;$x -lt 20;$x++){ if ($m[$x,$bottom]) { $sk[$x,$bottom]=$true } }
    PaintPlate $g $sk 'M' 'H' 'K' 'O' 'S'
    for ($x=0;$x -lt 20;$x++){ if ($sk[$x,($bottom-1)] -and (Get $g $x ($bottom-1)) -ne 'O') { Put $g $x ($bottom-1) 'B' } }
    for ($y=$top+1;$y -le $bottom-2;$y++){ if ($sk[10,$y] -and (Get $g 10 $y) -ne 'O') { Put $g 10 $y 'K' } }
    for ($x=0;$x -lt 20;$x++){ if ($m[$x,$bottom] -and (Get $g $x $bottom) -ne 'O') { Put $g $x $bottom 'K' } }
    return
  }
  PaintPlate $g $m 'M' 'H' 'K' 'O' 'S' 'W'
  switch ($fam) {
    'tassets'     { for ($x=0;$x -lt 20;$x++){ if ($m[$x,$top] -and (Get $g $x $top) -ne 'O') { Put $g $x $top 'B' }; if ($m[$x,($top+1)] -and (Get $g $x ($top+1)) -ne 'O') { Put $g $x ($top+1) 'B0' }; if ($m[$x,$bottom] -and (Get $g $x $bottom) -ne 'O') { Put $g $x $bottom 'K' } } }
    'spurred'     { $lx=99; for ($x=0;$x -lt 20;$x++){ if ($m[$x,$bottom] -and $x -lt $lx) { $lx=$x }; if ($m[$x,$bottom] -and (Get $g $x $bottom) -ne 'O') { Put $g $x $bottom 'K' } }; if ($lx -gt 0 -and $lx -lt 99) { Put $g ($lx-1) $bottom 'A' }; $rx=-1; for ($x=19;$x -ge 0;$x--){ if ($m[$x,$knee]) { $rx=$x; break } }; if ($rx -ge 1) { Put $g ($rx-1) $knee 'H' } }
    'wraps'       { for ($y=$top;$y -le $bottom-2;$y++){ if ((($y-$top) % 2) -eq 1) { for ($x=0;$x -lt 20;$x++){ if ($m[$x,$y] -and (Get $g $x $y) -ne 'O') { Put $g $x $y 'B' } } } }; for ($y=$bottom-1;$y -le $bottom;$y++){ for ($x=0;$x -lt 20;$x++){ if ($m[$x,$y] -and (Get $g $x $y) -ne 'O') { Put $g $x $y 'K' } } } }
    'techgreaves' { $rx=-1; for ($x=19;$x -ge 0;$x--){ if ($m[$x,$knee]) { $rx=$x; break } }; if ($rx -ge 1) { for ($y=$knee;$y -le $bottom-1;$y++){ if ($m[($rx-1),$y]) { Put $g ($rx-1) $y 'A' } } }; for ($x=0;$x -lt 20;$x++){ if ($m[$x,$bottom] -and (Get $g $x $bottom) -ne 'O') { Put $g $x $bottom 'K' } }; if ($rx -ge 0) { Put $g $rx $bottom 'H' } }
  }
}

# =========================== RENDER EVERY SET ========================================
function CropIcon($src,$sx,$sy,$sw,$sh,$path){
  $icon = New-Object System.Drawing.Bitmap ($sw*2),($sh*2)
  for ($y=0;$y -lt $sh*2;$y++){ for ($x=0;$x -lt $sw*2;$x++){ $c=$src.GetPixel($sx*2+$x,$sy*2+$y); if ($c.A -gt 8) { $icon.SetPixel($x,$y,$c) } } }
  $icon.Save($path,[System.Drawing.Imaging.ImageFormat]::Png); $icon.Dispose()
}

$previews = @()
foreach ($sd in $sets) {
  $pal = BuildPalette $sd
  $script:ctorso = $sd.ctorso

  # head
  $head = New-Object System.Drawing.Bitmap 40,1120
  for ($f=0;$f -lt 20;$f++){ $g=NewCanvas; DrawHelm $g $sd.helm $sd.hopt (HeadBob $f); Blit $head $g 0 ($f*56) $pal }
  $head.Save((Join-Path $armorDir ($sd.hc + "_Head.png")),[System.Drawing.Imaging.ImageFormat]::Png)

  # body
  $body = New-Object System.Drawing.Bitmap 360,224
  foreach ($cell in @(@(0,0),@(1,0),@(0,2),@(1,2))) { $m = CellMask $copperBody ($cell[0]*40) ($cell[1]*56); $g=NewCanvas; DrawTorsoFamily $g $m $sd.chest $sd; Blit $body $g ($cell[0]*40) ($cell[1]*56) $pal }
  foreach ($cell in @(@(0,1),@(0,3))) { $g=NewCanvas; DrawShoulder $g $sd.chest $sd; Blit $body $g ($cell[0]*40) ($cell[1]*56) $pal }
  for ($col=2;$col -le 8;$col++){ for ($row=0;$row -lt 4;$row++){ $arm = CellMask $armSkin ($col*40) ($row*56); $hand = CellMask $handSkin ($col*40) ($row*56); $g=NewCanvas; DrawArmFamily $g $arm $hand $sd.chest; Blit $body $g ($col*40) ($row*56) $pal } }
  $body.Save((Join-Path $armorDir ($sd.cc + "_Body.png")),[System.Drawing.Imaging.ImageFormat]::Png)

  # cape
  $back = $null
  if ($sd.chest -eq 'cape') {
    $back = New-Object System.Drawing.Bitmap 40,1120
    for ($f=0;$f -lt 20;$f++){ $g=NewCanvas; DrawCape $g $f; Blit $back $g 0 ($f*56) $pal }
    $back.Save((Join-Path $armorDir ($sd.cc + "_Back.png")),[System.Drawing.Imaging.ImageFormat]::Png)
  }

  # legs
  $legs = New-Object System.Drawing.Bitmap 40,1120
  for ($f=0;$f -lt 20;$f++){ $m = MaskUnion (CellMask $legSkin 0 ($f*56)) (CellMask $copperLegs 0 ($f*56)); $g=NewCanvas; DrawLegsFamily $g $m $sd.legs; Blit $legs $g 0 ($f*56) $pal }
  $legs.Save((Join-Path $armorDir ($sd.lc + "_Legs.png")),[System.Drawing.Imaging.ImageFormat]::Png)

  # icons: the pieces as worn
  CropIcon $head 1 0 18 16 (Join-Path $armorDir ($sd.hc + ".png"))
  $chestIcon = New-Object System.Drawing.Bitmap 40,56
  foreach ($layer in @(@{X=320;Y=0},@{X=0;Y=0},@{X=80;Y=0},@{X=0;Y=56})) { for ($y=0;$y -lt 56;$y++){ for ($x=0;$x -lt 40;$x++){ $c=$body.GetPixel($layer.X+$x,$layer.Y+$y); if ($c.A -gt 8) { $chestIcon.SetPixel($x,$y,$c) } } } }
  CropIcon $chestIcon 2 10 15 13 (Join-Path $armorDir ($sd.cc + ".png"))
  CropIcon $legs 3 19 15 9 (Join-Path $armorDir ($sd.lc + ".png"))
  $chestIcon.Dispose()

  # preview frame 0: cape, back arm, legs, torso, head, front arm, shoulder
  $frame = New-Object System.Drawing.Bitmap 40,56
  $layers = @()
  if ($back) { $layers += @{S=$back;X=0;Y=0} }
  $layers += @(@{S=$body;X=320;Y=0},@{S=$legs;X=0;Y=0},@{S=$body;X=0;Y=0},@{S=$head;X=0;Y=0},@{S=$body;X=80;Y=0},@{S=$body;X=0;Y=56})
  foreach ($layer in $layers) { for ($y=0;$y -lt 56;$y++){ for ($x=0;$x -lt 40;$x++){ $c=$layer.S.GetPixel($layer.X+$x,$layer.Y+$y); if ($c.A -gt 8) { $frame.SetPixel($x,$y,$c) } } } }
  $previews += @{N=$sd.n;F=$frame}

  $head.Dispose(); $body.Dispose(); $legs.Dispose(); if ($back) { $back.Dispose() }
  Write-Host ("  {0}" -f $sd.n)
}

# ---- preview montage: all the sets worn, over the player's own skin, at 3x ----------------------
$skinFrame = New-Object System.Drawing.Bitmap 40,56
foreach ($part in @($script:torsoSkin,$script:legSkin,$script:headSkin)) { for ($y=0;$y -lt 56;$y++){ for ($x=0;$x -lt 40;$x++){ $a=(AlphaAt $part $x $y); if ($a -gt 8) { $i=(($y*$part.W)+$x)*4; $skinFrame.SetPixel($x,$y,[System.Drawing.Color]::FromArgb(255,$part.D[$i],$part.D[$i+1],$part.D[$i+2])) } } } }
$cell=196; $cols=7; $rows=[Math]::Ceiling($previews.Count/$cols)
$mont=New-Object System.Drawing.Bitmap ($cell*$cols),($cell*$rows)
$mg=[System.Drawing.Graphics]::FromImage($mont); $mg.InterpolationMode=[System.Drawing.Drawing2D.InterpolationMode]::NearestNeighbor; $mg.PixelOffsetMode=[System.Drawing.Drawing2D.PixelOffsetMode]::Half
$mg.Clear([System.Drawing.Color]::FromArgb(255,96,150,214))
$font=New-Object System.Drawing.Font "Arial",9; $brush=New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::White)
for ($i=0;$i -lt $previews.Count;$i++){
  $composite = New-Object System.Drawing.Bitmap 40,56
  for ($y=0;$y -lt 56;$y++){ for ($x=0;$x -lt 40;$x++){ $c=$skinFrame.GetPixel($x,$y); if ($c.A -gt 8) { $composite.SetPixel($x,$y,$c) }; $c=$previews[$i].F.GetPixel($x,$y); if ($c.A -gt 8) { $composite.SetPixel($x,$y,$c) } } }
  $cx=($i % $cols)*$cell; $cy=[Math]::Floor($i/$cols)*$cell
  $mg.DrawImage($composite,$cx+38,$cy+18,120,168); $mg.DrawString($previews[$i].N,$font,$brush,[float]($cx+4),[float]($cy+2))
  $composite.Dispose(); $previews[$i].F.Dispose()
}
$mg.Dispose(); $mont.Save((Join-Path $env:TEMP "eternia_armor_preview.png"),[System.Drawing.Imaging.ImageFormat]::Png); $mont.Dispose(); $skinFrame.Dispose()

# docs/armor-reference mirrors the shipped icons, so the design doc never shows stale art.
$refDir = Join-Path $repoRoot "docs\armor-reference"
New-Item -ItemType Directory -Force $refDir | Out-Null
# only this script's own sets: the codixel sets (tools/gen_armor_sets.js, D-067) keep theirs
foreach ($sd in $sets) { Get-ChildItem $refDir -Filter ($sd.n + "_*.png") | Remove-Item -Force }
foreach ($sd in $sets) {
  foreach ($pair in @(@{K=$sd.hc;S="Head"},@{K=$sd.cc;S="Body"},@{K=$sd.lc;S="Legs"})) {
    Copy-Item (Join-Path $armorDir ($pair.K + ".png")) (Join-Path $refDir ($sd.n + "_" + $pair.S + ".png")) -Force
  }
}
Write-Host ("{0} sets -> {1}  (preview: {2}\eternia_armor_preview.png)" -f $sets.Count,$armorDir,$env:TEMP)
