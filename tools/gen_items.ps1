$ErrorActionPreference="Stop"
. (Join-Path $PSScriptRoot "sprite-kit.ps1")

# tools/gen_items.ps1 -- every item icon that is not a sword, an armour piece, an ore or a bar,
# at Terraria's 2x2 pixel scale: ~260 icons across the Ranger, Summoner, Magic, Fighter and
# Guardian arsenals, the promotion weapons, the accessories, the potions, the materials, the
# Souls and the two boss summons.
#
# The previous set (docs/item-sprites.md) was drawn at 1x on 48x48 canvases -- three to six
# times vanilla's pixel density -- and its generator never entered the repo. Same two rules,
# at art resolution and at vanilla sizes (Wooden Bow 16x32, Lesser Healing Potion 20x26,
# Iron Bar 30x24, Magic Missile 26x26, Iron Pickaxe 32x32, measured off decoded Item_*.xnb):
#
#   the SHAPE comes from the class's base and its name (ArcherBow is a bow, the Gunslinger's
#   GunnerGuns are drawn one by one, SpecializedGrimoire is a tome, BeastStaff a
#   totem, LegionStaff a standard/lantern/core, DroneKit a folded drone, ElementalStaff and
#   CurseWeapon split into staff/sceptre/wand/rod/tome/orb, accessories by their noun...);
#
#   the PALETTE comes from the material the name names (Molten is hellstone, Mythril is
#   mithril, Nullsteel is void steel, Plasma is plasma...), with a per-class fallback.
#
# Two icons must never be the same image (ItemSpriteSourceSmokeTest): after rendering, a
# sprite whose pixels match an earlier one gets its accent hue turned and is drawn again.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_items.ps1

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath)
$items = Join-Path $repoRoot "Content\Items"

# ============================== materials ==============================
# keyword -> main / accent / grip(secondary). First match in the name wins, longest keys first.
$materials = [ordered]@{
  'Nullsteel'=@('3A2A58','B060FF','1E1630'); 'Revenite'=@('2E6A44','C43838','1A3A28'); 'Wraithite'=@('7A2030','F0A0AC','3A0C18')
  'Animite'=@('C0902E','E8E0C0','6A4A14'); 'Aetherium'=@('4A8AC8','F0F4FF','24486A'); 'Soulstone'=@('9AA0AA','B8A24A','4A5058')
  'Chlorophyte'=@('3AA85A','A6F0B8','1A4A2A'); 'Luminite'=@('78E0D8','FFFFFF','2A6A66'); 'Hallowed'=@('F0E4B0','FFFFFF','B08030'); 'Holy'=@('F0E4B0','FFFFFF','B08030')
  'Mythril'=@('4AA890','C8FFE8','1E5A4A'); 'Molten'=@('8A2A10','FF7A20','3A1006'); 'Hellfire'=@('8A2A10','FF7A20','3A1006'); 'Magma'=@('8A2A10','FF7A20','3A1006'); 'Ember'=@('A03818','FFB040','3A1006'); 'Phoenix'=@('D04A18','FFD060','5A1806')
  'Frost'=@('8AC8F0','FFFFFF','2A5A8A'); 'Glacial'=@('8AC8F0','FFFFFF','2A5A8A'); 'Boreal'=@('8AC8F0','FFFFFF','2A5A8A'); 'Coolant'=@('60C8E0','FFFFFF','20607A')
  'Nightfall'=@('2A2040','B060FF','100A20'); 'Eclipse'=@('2A2040','FFB040','100A20'); 'Void'=@('1A1420','B060FF','0A0810'); 'Abyss'=@('1A2030','60A0FF','080C18'); 'Doom'=@('3A1A48','C060FF','180A20')
  'Cursed'=@('4A2A6A','B0FF3A','200E30'); 'Forbidden'=@('4A2A6A','FF6080','200E30'); 'Sin'=@('4A1A2A','FF4060','200810'); 'Necro'=@('3A3A2A','B0FF60','181810'); 'Lich'=@('6A6A5A','B0FF60','2A2A20'); 'Dead'=@('6A6A5A','B0FF60','2A2A20'); 'Death'=@('3A3A3A','E0E0D0','181818'); 'Sacrifice'=@('6A1A20','FF6070','2A0810'); 'Collapse'=@('2A2A3A','FF8040','101018'); 'End'=@('20182A','FF2060','0C0814')
  'Corrupt'=@('5A3A7A','B0FF3A','2A1A3A'); 'Crimson'=@('B01E2D','FF6A72','3A0808'); 'Blood'=@('B01E2D','FF6A72','3A0808'); 'Hemophage'=@('8A1020','FF6070','3A0808'); 'Bloodletter'=@('B01E2D','F0C8CC','3A0808'); 'Sanguine'=@('7A0C18','FFD060','2A0408')
  'Jungle'=@('3E7A2A','C8F060','1A3A12'); 'Thorn'=@('3E6B2A','C23A3A','1E2E12'); 'Woodland'=@('6A4A2A','A0D060','3A2810'); 'Gaia'=@('5A7A3A','F0C060','2A3A18'); 'Granite'=@('3A4A6A','60A0FF','1A2438'); 'Seismic'=@('7A6A4A','FFB040','3A3020'); 'Plague'=@('6A8A3A','C8FF60','2A3A10'); 'Plaguebringer'=@('6A8A3A','C8FF60','2A3A10')
  'Titan'=@('B0762A','FFD070','5A3A10'); 'Temple'=@('B09040','FFE080','5A4818'); 'Dragonbone'=@('E8E0C8','80C0FF','8A7A5A'); 'Bone'=@('E8E0C8','FFFDF0','8A7A5A'); 'Spectral'=@('8AB0D8','E8F8FF','3A5A7A'); 'Spirit'=@('9A90D8','E8E0FF','3A3A7A'); 'Wisp'=@('B070FF','F0E0FF','5A2A9A')
  'Storm'=@('4A6AA0','A0F0FF','1E3050'); 'Tesla'=@('6A7A90','80E0FF','283038'); 'Arc'=@('5A7AA0','A0F0FF','203048'); 'Spark'=@('6A6A50','FFF060','2A2A18'); 'Coil'=@('8A6A40','FFD060','3A2A10'); 'Electromagnetic'=@('4A5A70','80C0FF','1A2434')
  'Plasma'=@('6A4A8A','FF7040','2A1A3A'); 'Nova'=@('8A4A6A','FFD080','3A1A2A'); 'Fusion'=@('4A5A80','E0F0FF','1E2438'); 'Ion'=@('3A6A6A','90FFE8','183030'); 'Photon'=@('A0A0B0','FFFFA0','404050'); 'Pulse'=@('5A5A6A','60E0FF','24242E'); 'Laser'=@('6A4A4A','FF4040','2A1A1A'); 'Beam'=@('6A6A7A','FFFFFF','2A2A34'); 'Hyper'=@('7A3A6A','FF60FF','300E28'); 'Neutron'=@('3A3A4A','FFFFFF','16161E'); 'Quantum'=@('2A4A6A','B0FFFF','101E30'); 'Singularity'=@('1A1428','C080FF','08060E'); 'Antimatter'=@('2A1A3A','FF60C0','0E0818'); 'Railgun'=@('50586A','A0B0C0','202630'); 'Rail'=@('50586A','A0B0C0','202630'); 'Stellar'=@('2A2A5A','FFE080','101028'); 'Celestial'=@('3A3A7A','FFF0A0','16163A'); 'Eternal'=@('D0B060','FFFFFF','6A5020'); 'Reactor'=@('6A6A6A','60FF80','2A2A2A'); 'Eternia'=@('D0B060','FFFFFF','6A5020'); 'Energy'=@('6A7A8A','60E0FF','2A3038'); 'Energetic'=@('6A7A8A','60E0FF','2A3038')
  'Vortex'=@('2A6A70','80FFE0','103038'); 'Wind'=@('B8C8D0','FFFFFF','58686E'); 'Gale'=@('B8C8D0','FFFFFF','58686E'); 'Hurricane'=@('8AA0B0','E0FFFF','3A4A56'); 'Falcon'=@('8A6A40','F0E0B0','3A2A14'); 'Hunter'=@('5A6E3A','C9E08A','2E3A1E'); 'Hunt'=@('5A6E3A','C9E08A','2E3A1E'); 'Eagle'=@('8A6A40','F0E0B0','3A2A14'); 'Whisper'=@('B8C8D0','FFFFFF','58686E')
  'Iron'=@('8A8A92','C8CCD2','3E3E44'); 'Steel'=@('7A8A9A','C8D8E8','303A44'); 'Scrap'=@('7A5A3A','C08048','3A2A18'); 'Wooden'=@('8A6A42','C8A070','4A3416'); 'Wood'=@('8A6A42','C8A070','4A3416'); 'Leather'=@('8B4A20','C08048','3A1E0C'); 'Padded'=@('9A8A6A','D8C8A8','4A4030'); 'Training'=@('8A6A42','C8A070','4A3416'); 'Practice'=@('8A6A42','C8A070','4A3416'); 'Beginner'=@('6A5A4A','C0B0A0','2A2018'); 'Apprentice'=@('6A6A9A','C0C0FF','2A2A4A'); 'Initiate'=@('5A4A6A','C0A0E0','241C30'); 'Prototype'=@('8A9AA0','60E0FF','3A4448'); 'Experimental'=@('8A9AA0','60E0FF','3A4448'); 'Ancient'=@('8A7A5A','F0D090','3A3020'); 'Damaged'=@('6A5A50','C08040','2A2420')
  'Alpha'=@('C89860','FFD060','5A3A18'); 'Feral'=@('C07A30','F8F0E0','5A3010'); 'Savage'=@('C86A20','F8F0E0','5A2A08'); 'Beast'=@('C89860','F0E0C0','5A3A18'); 'Wolf'=@('6E7A8A','F0B030','2A2E36'); 'Boar'=@('7A4A32','F4ECD4','2E1A12'); 'Ursine'=@('5A3A24','F0C040','1E140C'); 'Sabertooth'=@('C08A46','FFFFFF','4A2E14'); 'Raptor'=@('4E8A3E','F0E040','1C3418'); 'Wyrm'=@('4A3A8A','F0F060','1A1030'); 'Pack'=@('C89860','F0E0C0','5A3A18')
  # the Infinity arsenal (2026-09-23): names, not materials, but they must beat 'Spark' and 'Arc'
  # the hunt family (2026-10-02): names, not materials, but they must beat 'Falcon' and 'Hunt'
  'FalconEye'=@('8A6A40','FFB040','3A2A14'); 'Huntmaster'=@('B08A40','FFB040','5A4018'); 'HuntCovenant'=@('3A2A14','FFB040','8A6A40');
  # the duel family (2026-10-07): the holster's leather and brass, the covenant's crimson and gold
  'Quickdraw'=@('6A4024','E0B050','2A180C'); 'DuelCovenant'=@('7A1A2A','FFD050','3A0A12'); 'ReactorCovenant'=@('6A7080','FF8030','1C2028');
  # the host family (2026-12-06, D-052): the herald's blue on a brass horn, the war banner's crimson, the covenant's ivory and light
  # the Tamer's Whistle (2026-12-07, D-053): carved antler, a gold band, the grip a dark horn
  'TamerWhistle'=@('D8C8A0','F0C050','6A4A28');
  # the Wildmend Lash (2026-12-07, D-053 step 3): a living green vine with pink buds that heal, a wooden grip
  'Wildmend'=@('3E9E4E','F4A6C0','5A3A1E');
  # the pack family (2026-12-08, D-053 step 7): the mantle a wolf's grey-brown pelt with amber eyes,
  # the covenant a forest-green field torn by blood-red claws
  'Wildheart'=@('7A6A54','FF8030','3A2E20'); 'WildCovenant'=@('2E5A3A','FF5A3A','10281A'); 'AssemblyCore'=@('5A6A7A','60FFA0','8A9AAA'); 'MachineCovenant'=@('3C4458','60FFA0','1A1E28');
  'OverclockGovernor'=@('2E4A86','F0D060','0C1630'); 'WarlordsBanner'=@('7A2A2A','FFD060','300C0C'); 'HostCovenant'=@('E8E0D0','FFE890','4A4030'); 'PhantomReliquary'=@('6A8AB0','D8F4FF','24344A');
  # the Gunslinger's guns that name no material (2026-10-07): they fell back to the Ranger's olive,
  # four alike -- the gold scattergun, the adamantite auto-shotgun, the matte silenced pistol, the gel SMG
  'Chatterbox'=@('B08A30','FFE080','5A4410'); 'Autoloader'=@('A03040','FF8090','4A1018'); 'Suppressor'=@('3A3A42','FFD060','1A1A20'); 'Rattler'=@('5A6A8A','80C8FF','2A3448');
  # and the Derringer, drawn on its own since 2026-10-07: nickel and gold, not the Ranger's olive
  'Derringer'=@('B8B8C0','E8C060','6A4A2A');
  # and the Training Pistol (2026-12-05): blued steel, brass, walnut -- 'Training' alone is the wood of the practice gear
  'TrainingPistol'=@('5E6878','E0B050','6A4024');
  'ManaSpark'=@('5A4A8A','A0D8FF','3A2A1A'); 'Starlit'=@('3A4A9A','FFE8A0','1E2448'); 'Wellspring'=@('2E6A9A','A8E8FF','1A2A48'); 'ArcaneSiphon'=@('5A3A9A','D0A8FF','24163A'); 'Recursion'=@('2E7A9A','B0F0FF','183848'); 'Loopstaff'=@('2E8A7A','B0FFE0','143A34'); 'BoundlessOrb'=@('6A80E0','FFFFFF','24306A'); 'Infinite'=@('D8DCF0','8AB0FF','3A3A5A'); 'InfinityTome'=@('4A5AB0','C8D4FF','1E2450');
}
# nouns: consulted only when no MATERIAL word matched (a VoidGrimoire is void, not "grimoire")
$nouns = [ordered]@{
  'Legion'=@('8A80D0','C0FFFF','2A2A5A'); 'Commander'=@('8A3040','FFD060','3A0C18'); 'War'=@('7A2A2A','FFD060','300C0C'); 'Swarm'=@('6A8A3A','D0FF80','2A3A10'); 'Arcane'=@('6A50E0','F0E0FF','2A1E60'); 'Starwell'=@('4A3A8A','FFD070','1E163A'); 'Siphon'=@('3A4A9A','A0C8FF','1A2048'); 'Overload'=@('6A80E0','E8F0FF','24306A'); 'InfinityLoop'=@('5A70D0','C8D4FF','20285A'); 'BoundlessCovenant'=@('7A8CE8','FFFFFF','2A3070'); 'Ruinstone'=@('4A1A3A','D060F0','200A1C'); 'RuinCovenant'=@('2A1030','B060FF','0C0612'); 'PrimordialCovenant'=@('1C2A5E','FFFFFF','0C1430'); 'Construct'=@('8A8A96','C080FF','38384A'); 'Sentinel'=@('3A6AA0','A0F0FF','204060'); 'Drone'=@('A0A8B0','40E0FF','3A424A'); 'Omega'=@('2E2E38','60F0FF','E0B040'); 'Scout'=@('A0A8B0','40E0FF','3A424A'); 'Repeater'=@('6A7078','FF9020','2A3034'); 'Missile'=@('5E6A4C','FF6A30','2C3222'); 'Circuit'=@('4A6A5A','60FF80','1A2A20'); 'Servo'=@('7A7A80','FF9020','303034'); 'Chip'=@('2A5A3A','60FF80','102818'); 'Battery'=@('4A4A50','FFE040','1C1C20'); 'Chassis'=@('8A9098','40E0FF','3A3E44'); 'Capacitor'=@('4A4A5A','60E0FF','1C1C24'); 'Overclock'=@('5A4A3A','FF9020','24180C'); 'Reactive'=@('6A7A8A','FF4040','2A3038'); 'Heat'=@('7A4A3A','FF8040','30180C'); 'Recoil'=@('5A5A5A','FFE060','202020'); 'Refractory'=@('8A8A7A','FFFFFF','3A3A30'); 'SteadyNerve'=@('7A4A26','E8C040','3A2410'); 'Steady'=@('6A6A5A','FFFFFF','2A2A24'); 'Hot'=@('9A3A2A','FFC040','3A100A'); 'Endless'=@('8A2A30','FFD060','3A0C10'); 'Chain'=@('6A6A72','FFB040','2A2A30'); 'Resonating'=@('5A6A9A','C0E0FF','24304A'); 'Resonant'=@('D8B048','80E0FF','4A3418'); 'Bulwark'=@('6A7080','C8D8E8','2A2E38'); 'Aegis'=@('B09040','FFFFFF','5A4818'); 'Brawler'=@('8A5A3A','F0D0B0','3A2414'); 'Attunement'=@('4A5AA0','C0E0FF','1E2650'); 'Blighted'=@('4A3A5A','B0FF40','1C1424'); 'Phylactery'=@('3A6A4A','C0FFC0','182A1E'); 'Elemental'=@('6A5A9A','FFD060','2A2450'); 'Primal'=@('7A5A2A','FF8030','32240C'); 'Conduit'=@('5A7A9A','80FFFF','203040'); 'Pact'=@('4A2A4A','FF60A0','1E101E'); 'Chalice'=@('B09040','FF3040','5A4818'); 'Crown'=@('D0B060','FFFFFF','6A5020'); 'Grimoire'=@('5A3A6A','FFD060','24162A'); 'Sight'=@('5A6A4A','FFFFFF','24301C'); 'Lens'=@('6A5A3A','A0F0FF','2A2410'); 'Eye'=@('5A6A4A','FFFFFF','24301C'); 'Nerve'=@('6A6A5A','FFFFFF','2A2A24'); 'Sigil'=@('6A2A3A','FFD060','2A0C16'); 'Talisman'=@('4A2A6A','B0FF3A','200E30'); 'Charm'=@('4A5AA0','C0E0FF','1E2650'); 'Collar'=@('7A4A2A','FFD060','32180C'); 'Wraps'=@('9A8A6A','D8C8A8','4A4030'); 'Standard'=@('8A80D0','FFD060','2A2A5A'); 'Totem'=@('7A5A2A','FF8030','32240C'); 'Fang'=@('E8E0C8','FFD060','8A7A5A'); 'Seal'=@('4A2A4A','FF60A0','1E101E'); 'Heart'=@('A02030','FF6070','40080E'); 'Prism'=@('C0D0E0','FFFFFF','506070'); 'Core'=@('6A7A8A','60E0FF','2A3038'); 'Plating'=@('6A7080','C8D8E8','2A2E38'); 'Rig'=@('5A5A5A','FFE060','202020'); 'Damper'=@('5A5A5A','FFE060','202020'); 'Governor'=@('5A4A3A','FF9020','24180C'); 'Regulator'=@('5A5A5A','FFE060','202020'); 'Array'=@('7A4A3A','FF8040','30180C'); 'Breaker'=@('6A6A72','FFB040','2A2A30'); 'Rhythm'=@('8A2A30','FFD060','3A0C10'); 'Streak'=@('9A3A2A','FFC040','3A100A'); 'Ward'=@('5A6A9A','C0E0FF','24304A'); 'Wardstone'=@('4A5A7A','96C8FF','1E2638'); 'Adamant'=@('3A3F4A','96C8FF','101216'); 'Bank'=@('4A4A5A','60E0FF','1C1C24'); 'Convergence'=@('7A5A2A','FF8030','32240C'); 'Soul'=@('7AB8D8','FFFFFF','2A4A5A'); 'Empty'=@('9A9AA4','E0E0E8','4A4A54'); 'Awakened'=@('D0A040','FFF0A0','6A4A10'); 'Corrupted'=@('6A3A9A','E0A0FF','2A1440'); 'Ascension'=@('F0A040','FFF0C0','7A4010'); 'Reforge'=@('A060E0','F0E0FF','48207A')
}
$classFallback = @{ Ranger=@('5A6E3A','C9E08A','2E3A1E'); Summoner=@('C89860','F0E0C0','5A3A18'); Magic=@('6A50E0','F0E0FF','2A1E60'); Fighter=@('8A5A3A','F0D0B0','3A2414'); Guardian=@('7A8A9A','C8D8E8','303A44'); Warrior=@('B01E2D','FF6A72','3A0808'); Mage=@('6A50E0','F0E0FF','2A1E60'); Other=@('8A8A92','C8CCD2','3E3E44') }

# Longest key first; among keys of one length, the FIRST DECLARED wins (the tables are [ordered]
# for exactly this reason: "first match in the name wins"). Written out by hand because Windows
# PowerShell's Sort-Object is not stable -- its tie order shifted whenever a key was added, and
# one new material flipped the palette of unrelated items whose names match two keys of the same
# length (EmberSpark: Ember vs Spark).
function MatchKey($name,$table){
  $best = $null; $bestLen = -1
  foreach ($k in $table.Keys) {
    if ($k.Length -le $bestLen) { continue }
    if ($name -match $k) { $best = $k; $bestLen = $k.Length }
  }
  return $best
}
function MaterialOf($name,$class){
  $k = MatchKey $name $materials; if ($k) { return $materials[$k] }
  $k = MatchKey $name $nouns; if ($k) { return $nouns[$k] }
  if ($classFallback.ContainsKey($class)) { return $classFallback[$class] }
  return $classFallback.Other
}
# palette: m=main 3-tone, a=accent fixed, g=grip/secondary 3-tone, plus dark, light, wood, steel, string, glass
function PalFor($mat,$hueTurn=0){
  $main = C $mat[0]; $acc = C $mat[1]; $grip = C $mat[2]
  if ($hueTurn -ne 0) { $acc = Mix $acc ([System.Drawing.Color]::FromArgb(255,(($acc.R+80*$hueTurn) % 256),(($acc.G+130*$hueTurn) % 256),(($acc.B+200*$hueTurn) % 256))) 0.5 }
  return @{ m=(Tone (Hex $main)); a=(Hex $acc); g=(Tone (Hex $grip) 0.28 0.35); dark=(Hex (Mix $main ([System.Drawing.Color]::Black) 0.6)); light=(Hex (Mix $main ([System.Drawing.Color]::White) 0.55))
            wood=(Tone '8A6A42'); steel=(Tone '7A8290'); string='E8E0D0'; glass=(Tone 'C8D8E8' 0.4 0.3); gold=(Tone 'D0B060'); bone=(Tone 'E8E0C8' 0.25 0.3); white='FFFFFF'; leather=(Tone '6A4A2A')
            shine='DCE2EA'   # a glint on bare steel (the guns' barrels): 'light' is the material's own tint, pink on hellstone
            e0='FF6E32'; e1='4696FF'; e2='96F0AA'; e3='D2A064' }   # the four elements (ElementalAttunement.ColorOf): fire, water, wind, earth -- five, with ice and lightning, until 2026-10-01
}
function Ho($name,$s){ $v=0; foreach ($ch in $name.ToCharArray()) { $v = ($v*31 + [int]$ch + $s) % 100003 }; return $v }

# ============================== shapes (facing right, canvas art px) ==============================
function Shp-Bow($g,$n,$w,$h){
  # a bow standing upright, string on the left, grip in the middle; longbows are taller
  # the limbs bow to the RIGHT (belly at the middle), tips back to the string on the left
  $tipX = $w*0.28; $R = $h*0.46; $cy = $h/2; $bulge = $w*0.42
  for ($y=1;$y -lt $h-1;$y++){ $t=($y-$cy)/$R; if ([Math]::Abs($t) -gt 1) { continue }; $x = $tipX + [Math]::Sqrt(1-$t*$t)*$bulge; Px $g $x $y 'm'; Px $g ($x+1) $y 'm'; if ([Math]::Abs($t) -lt 0.6) { Px $g ($x+2) $y 'm' } }
  Seg $g ($tipX+0.5) 1.5 ($tipX+0.5) ($h-1.5) 0.6 'string'
  $cx = $tipX + $bulge
  Box $g ($cx-0.4) ($cy-2) ($cx+2) ($cy+2) 'g'
  # decorations sit ON the limb: x follows the same curve
  $lx = { param($yy) $t=($yy-$cy)/$R; if ([Math]::Abs($t) -ge 1) { return $tipX }; return $tipX + [Math]::Sqrt(1-$t*$t)*$bulge }
  if ($n -match 'Recurve|Eclipse|Horizon') { Px $g ((& $lx 2)+0.5) 2 'a'; Px $g ((& $lx ($h-3))+0.5) ($h-3) 'a' }
  if ($n -match 'Sniper|Precision|Judgement') { Box $g ($cx-1) ($cy-6.5) ($cx+1.6) ($cy-4.6) 'steel' }
  if ($n -match 'Dragon|Bone') { Px $g ((& $lx ($cy-5))+1) ($cy-5) 'a'; Px $g ((& $lx ($cy+5))+1) ($cy+5) 'a' }
  Px $g ((& $lx ($cy-3))+1) ($cy-3) 'a'; Px $g ((& $lx ($cy+3))+1) ($cy+3) 'a'
}
function Shp-Crossbow($g,$n,$w,$h){
  # Read the way vanilla's repeaters read (Hallowed, Adamantite; 2026-12-05): a wooden butt, a long
  # steel body, the limb a thick ")" at the front with the string behind it, a bolt along the top,
  # and the accent as a row of lights on the body. (It was a grey cross -- a straight bar through a
  # stick -- at contrast 0.33 and 62 % of a repeater's length. Its name matched no material, so it
  # fell back to iron grey; 'Resonant' is now brass with cyan lights, among the nouns.)
  $sy = $h*0.58; $lx = $w-4.5
  Poly $g @(1,($sy-1.2),5,($sy-1.2),6,($sy+1.4),3.5,($sy+2.6),1,($sy+2.6)) 'wood'
  Seg $g 5 $sy ($w-2.5) $sy 2.4 'steel'
  Poly $g @(($w*0.38),($sy+1),($w*0.5),($sy+1),($w*0.46),($h-0.5),($w*0.35),($h-0.5)) 'g'
  Seg $g ($lx-1.6) 1.2 ($lx-1.6) ($h-1) 0.6 'string'
  $limb = @(@(($lx-1.4),0.6),@(($lx+0.3),2.6),@(($lx+0.8),$sy),@(($lx+0.3),($h-2.4)),@(($lx-1.4),($h-0.4)))
  for ($i=0;$i -lt 4;$i++) { Seg $g $limb[$i][0] $limb[$i][1] $limb[$i+1][0] $limb[$i+1][1] 2.3 'm' }
  Seg $g 6 ($sy-1.8) ($w-1.6) ($sy-1.8) 0.9 'gold'; Px $g ($w-1.2) ($sy-1.8) 'light'
  foreach ($x in @(8,10,12)) { Px $g $x $sy 'a' }
}
function Shp-Gun($g,$n,$w,$h,$kind){
  $by = $h*0.45
  switch ($kind) {
    'pistol'  { Box $g 1 ($by-1.5) ($w*0.55) ($by+1.5) 'm'; Box $g ($w*0.55) ($by-1.5) ($w-1.2) ($by+1) 'steel'; Poly $g @(($w*0.3),($by+1.5),($w*0.5),($by+1.5),($w*0.44),($h-1),($w*0.26),($h-1)) 'g'; Px $g ($w-2) ($by-2) 'a' }
    'smg'     { Box $g 1 ($by-2) ($w*0.62) ($by+2) 'm'; Box $g ($w*0.62) ($by-1.6) ($w-1.2) ($by+0.8) 'steel'; Poly $g @(($w*0.32),($by+2),($w*0.5),($by+2),($w*0.46),($h-1),($w*0.3),($h-1)) 'g'; Box $g ($w*0.52) ($by+2) ($w*0.6) ($h-2) 'g'; Px $g ($w*0.2) ($by-3) 'a'; Box $g 0.6 ($by-1) 1.4 ($by+1) 'g' }
    'shotgun' { Box $g 1 ($by-1.5) ($w*0.3) ($by+2.5) 'wood'; Box $g ($w*0.3) ($by-2) ($w*0.62) ($by+2) 'm'; Seg $g ($w*0.62) ($by-1) ($w-1.2) ($by-1) 1.6 'steel'; Seg $g ($w*0.62) ($by+1) ($w-1.2) ($by+1) 1.6 'steel'; Poly $g @(($w*0.36),($by+2),($w*0.48),($by+2),($w*0.44),($h-1),($w*0.34),($h-1)) 'g'; Px $g ($w*0.2) $by 'a' }
    'rifle'   { Box $g 1 ($by-1) ($w*0.28) ($by+2.5) 'wood'; Box $g ($w*0.28) ($by-2) ($w*0.6) ($by+2) 'm'; Seg $g ($w*0.6) $by ($w-1.2) $by 1.8 'steel'; Box $g ($w*0.38) ($by-4) ($w*0.52) ($by-2.4) 'steel'; Px $g ($w*0.45) ($by-3.2) 'a'; Poly $g @(($w*0.34),($by+2),($w*0.44),($by+2),($w*0.42),($h-1),($w*0.32),($h-1)) 'g' }
    'minigun' { Box $g 1 ($by-3) ($w*0.5) ($by+3) 'm'; foreach ($dy in @(-2.4,0,2.4)) { Seg $g ($w*0.5) ($by+$dy) ($w-1.2) ($by+$dy) 1.2 'steel' }; Box $g ($w*0.4) ($by+3) ($w*0.52) ($h-1) 'g'; Box $g 0.6 ($by-2) 1.6 ($by+2) 'g'; Px $g ($w*0.25) $by 'a'; Px $g ($w*0.35) $by 'a' }
    'cannon'  { Poly $g @(1,($by-2),($w*0.45),($by-3.5),($w-1.2),($by-2.6),($w-1.2),($by+2.6),($w*0.45),($by+3.5),1,($by+2)) 'm'; Ellipse $g ($w*0.3) $by 2.4 3.2 'g'; Ellipse $g ($w-2.6) $by 1.2 2.2 'dark'; Px $g ($w*0.3) $by 'a'; Box $g ($w*0.36) ($by+3) ($w*0.48) ($h-1) 'g' }
    'railgun' { Box $g 1 ($by-2) ($w*0.4) ($by+2) 'm'; Seg $g ($w*0.4) $by ($w-1.2) $by 2.2 'steel'; foreach ($x in @(0.5,0.62,0.74)) { Px $g ($w*$x) ($by-2) 'a'; Px $g ($w*$x) ($by+1) 'a' }; Poly $g @(($w*0.2),($by+2),($w*0.34),($by+2),($w*0.3),($h-1),($w*0.18),($h-1)) 'g'; Px $g ($w-1.6) $by 'light' }
    'energy'  { Poly $g @(1,($by-2),($w*0.5),($by-2.6),($w*0.7),($by-1.8),($w-1.2),($by-1),($w-1.2),($by+1),($w*0.7),($by+1.8),($w*0.5),($by+2.6),1,($by+2)) 'm'; Ellipse $g ($w*0.5) $by 2.2 1.6 'g'; Ellipse $g ($w*0.5) $by 1.0 0.9 'a'; Px $g ($w-1.6) $by 'a'; Poly $g @(($w*0.26),($by+2),($w*0.4),($by+2),($w*0.36),($h-1),($w*0.24),($h-1)) 'g'; Seg $g ($w*0.62) ($by-1) ($w-2) ($by-1) 0.6 'light' }
  }
}
# THE GUNSLINGER'S GUNS, drawn one by one (2026-10-07; the owner: "puedes mejorar los sprites de
# las armas"). They were the family shapes -- every pistol the same three boxes in another colour,
# at about two thirds of vanilla's size. Now each gun is its own drawing at vanilla's size (the
# Flintlock is 18x11 art pixels, the Revolver 26x13, the Sniper Rifle 31x12, the Megashark 35x14,
# measured off the decoded Item_*.xnb), facing right, with its signature on it: the Scrap Pistol's
# patched scrap and bound grip, the Derringer's over-under barrels and pearl grip, the Ripper's
# cylinder, the Suppressor's silencer, the Hellfire's lever and flames, the Chlorophyte's leaf
# stock and scope, the Shredder's spectral vents, the Vortex's swirl, the Chatterbox's sawn-off
# barrels, the Autoloader's shells, the Sweeper's ice, the Rattler's wire stock, the twin SMGs, the
# Storm's lightning and the Singularity's void.
# Keys: m main (the material), g grip, a accent (a flat glow, no rim), steel, wood, leather, gold,
# bone, glass, dark, shine (a glint on steel). Barrels are three pixels thick: the rim, a core, the
# rim. Nothing floats: every pixel touches the gun, or it reads as dust at 1x.
$GunslingerGunSizes = @{
  ScrapPistol=@(18,11); TwinDerringer=@(16,11); MythrilRipper=@(24,13); Suppressor=@(26,11)
  HellfireRepeater=@(30,11); ChlorophyteAutogun=@(31,12); SpectralShredder=@(32,12); VortexRipper=@(33,13)
  Chatterbox=@(22,10); Autoloader=@(26,10); FrostSweeper=@(26,11)
  RattlerSMG=@(22,12); TwinVortexSMG=@(24,13); StormMinigun=@(34,15); SingularityBarrage=@(36,16)
  TrainingPistol=@(20,12)   # the promotion's gun (Weapons\Promotion), drawn with the family
}
function Shp-GunslingerGun($g,$n,$w,$h){
  # a pistol grip slanting down and back from the frame
  function Grip($x0,$y0,$x1,$len,$k){ Poly $g @($x0,$y0,$x1,$y0,($x1-1.6),($y0+$len),($x0-1.6),($y0+$len)) $k }
  # a trigger guard: a small dark loop under the frame
  function Guard($x,$y){ Px $g $x $y 'dark'; Px $g ($x+1) ($y+1) 'dark'; Px $g ($x+2) ($y+1) 'dark'; Px $g ($x+3) $y 'dark' }
  switch ($n) {
    'ScrapPistol' {
      Box $g 8 2 17 4 'steel'                                   # the barrel, a scrap pipe
      Px $g 12 3 'g'; Px $g 13 3 'g'                            # a wire clamp round it
      Box $g 3 2 9 6 'm'                                        # the frame, hammered scrap
      Box $g 5 3 6 4 'g'; Px $g 4 3 'a'; Px $g 8 5 'a'          # a patch plate and its rivets
      Px $g 3 1 'm'; Px $g 4 1 'm'                              # the hammer
      Grip 3 6 7 4 'leather'; Seg $g 1.6 8.5 5.8 8.5 0.9 'g'    # a leather-wrapped grip, bound
      Guard 7 6; Px $g 16 1 'steel'; Px $g 10 3 'shine'; Px $g 15 3 'shine'
    }
    'TwinDerringer' {
      Box $g 6 1 15 5 'steel'; Seg $g 6 3.5 15 3.5 0.9 'dark'   # two barrels, over and under
      Box $g 3 1 7 6 'm'; Px $g 6 2 'gold'; Px $g 4 3 'gold'; Px $g 5 4 'gold'   # the frame, engraved
      Px $g 3 0 'm'                                             # the hammer
      Grip 3 6 7 4 'bone'                                       # a pearl bird's-head grip
      Px $g 7 7 'gold'; Px $g 9 2 'shine'; Px $g 12 4 'shine'   # the spur trigger, the barrels' shine
    }
    'MythrilRipper' {
      Box $g 11 2 23 4 'm'; Box $g 11 5 18 5 'm'                # the long barrel and its under-lug
      Box $g 5 2 12 7 'm'                                       # the frame
      Ellipse $g 9 5 2.7 2.5 'steel'                            # the cylinder...
      Px $g 8 4 'dark'; Px $g 10 4 'dark'; Px $g 9 6 'dark'     # ...and its chambers
      Box $g 4 0 5 1 'steel'                                    # the hammer
      Grip 4 7 8 5 'g'; Px $g 4 9 'a'                           # the grip, a mithril medallion
      Guard 8 8; Px $g 22 1 'm'; Px $g 14 3 'shine'; Px $g 18 3 'shine'
    }
    'Suppressor' {
      Box $g 3 2 13 5 'm'                                       # the slide, matte
      Px $g 4 3 'dark'; Px $g 5 3 'dark'; Px $g 6 3 'dark'      # its serrations
      Box $g 13 2 25 5 'steel'                                  # the silencer...
      Seg $g 17.5 2.5 17.5 4.5 0.9 'dark'; Seg $g 21.5 2.5 21.5 4.5 0.9 'dark'   # ...in its rings
      Px $g 12 3 'a'; Box $g 5 6 12 6 'm'                       # a gold sight, the frame below
      Grip 3 6 7 5 'wood'; Px $g 4 8 'a'                        # a walnut grip, a gold inlay
      Guard 8 7; Px $g 15 3 'shine'; Px $g 23 3 'shine'
    }
    'HellfireRepeater' {
      Poly $g @(0,4.5,8.5,3,8.5,7,3.5,9,0,9) 'wood'             # the stock
      Box $g 8 2 14 6 'm'                                       # the receiver, hellstone
      Box $g 14 2 29 4 'steel'; Box $g 14 5 25 6 'gold'         # the barrel and the tube magazine under it
      Box $g 20 2 20 6 'g'                                      # a band round both
      Seg $g 9.5 7.5 12.5 7.5 0.9 'steel'; Seg $g 12.5 7.5 12.5 9.5 0.9 'steel'; Seg $g 9.5 9.5 12.5 9.5 0.9 'steel'   # the lever's loop
      Px $g 11 4 'a'; Px $g 24 1 'a'; Px $g 26 1 'a'; Px $g 26 0 'a'; Px $g 28 1 'a'   # an ember in the receiver, flames licking off the barrel
      Px $g 16 3 'shine'; Px $g 22 3 'shine'; Px $g 26 3 'shine'
    }
    'ChlorophyteAutogun' {
      Poly $g @(0,6,3,4,9.5,3,9.5,7.5,3,8.5) 'm'                # the stock, a leaf...
      Seg $g 1.5 6.2 8.5 5.5 0.9 'a'                            # ...and its vein
      Box $g 9 3 16 7 'm'                                       # the receiver
      Box $g 16 4 30 6 'steel'; Box $g 23 4 23 6 'm'            # the barrel, a chlorophyte band
      Box $g 10 0 15 2 'steel'; Px $g 15 1 'glass'              # the scope, its lens
      Poly $g @(16,4,18,1.5,21,1,19.5,3,17,4.5) 'm'             # a leaf growing off the barrel
      Grip 9 7 12 4 'g'; Box $g 14 8 15 10 'steel'              # the grip, the magazine
      Px $g 12 5 'a'; Px $g 19 5 'shine'; Px $g 27 5 'shine'
    }
    'SpectralShredder' {
      Poly $g @(0,4.5,9.5,3,9.5,7.5,5,9.5,0,8.5) 'm'            # the stock, spectral
      Box $g 9 2 17 7 'm'                                       # the receiver...
      Px $g 11 4 'a'; Px $g 13 4 'a'; Px $g 15 4 'a'            # ...its runes
      Box $g 17 3 31 5 'g'                                      # the barrel, dark...
      foreach ($x in 18,19,22,23,26,27) { Px $g $x 4 'a' }      # ...the spectre burning in its vents
      Poly $g @(28,3,31,1.5,31,3) 'm'                           # a ghostly sight
      Grip 9 7 12 4 'g'; Px $g 30 4 'a'
    }
    'VortexRipper' {
      Poly $g @(0,5.5,4,3,16,3,18.5,5,18.5,8.5,4,8.5,0,7.5) 'm' # the body, sleek
      Poly $g @(12,3.5,15.5,0.5,17.5,0.5,16.5,3.5) 'm'          # a swept fin
      Ellipse $g 10.5 6 2.6 2.6 'g'; Ellipse $g 10.5 6 1.1 1.1 'a'   # the vortex, its eye
      Seg $g 2 7.5 7 7.5 0.9 'a'; Seg $g 14 7.5 17 7.5 0.9 'a'  # the glow along its belly
      Box $g 18 4 32 6 'steel'                                  # the barrel...
      Px $g 22 5 'dark'; Px $g 26 5 'dark'                      # ...in segments
      Grip 6 8.5 9 4 'g'
      Px $g 31 5 'a'; Px $g 20 5 'shine'; Px $g 24 5 'shine'
    }
    'Chatterbox' {
      Box $g 9 1 21 5 'steel'; Seg $g 9 3.5 21 3.5 0.9 'dark'   # two short barrels, sawn off
      Box $g 15 1 15 5 'gold'                                   # a brass band
      Box $g 6 1 10 6 'm'                                       # the breech, brass
      Px $g 6 0 'm'; Px $g 8 0 'm'                              # two hammers
      Poly $g @(1,3,7,3,7,6.5,4,9,1,9,0,6) 'wood'               # a short pistol grip
      Px $g 8 2 'a'; Guard 7 6; Px $g 12 2 'shine'; Px $g 18 4 'shine'
    }
    'Autoloader' {
      Poly $g @(0,3,6.5,2,7,6.5,3,8.5,0,8.5) 'm'                # the stock
      Box $g 6 1 13 6 'm'; Box $g 10 2 11 2 'dark'              # the receiver, its port
      Box $g 13 1 24 3 'steel'                                  # the barrel
      Box $g 13 4 22 6 'g'; Px $g 15 5 'a'; Px $g 17 5 'a'; Px $g 19 5 'a'   # the tube, shells showing
      Box $g 24 0 25 4 'steel'                                  # the muzzle brake
      Grip 6 6 9 3 'g'; Px $g 10 7 'dark'
      Px $g 15 2 'shine'; Px $g 18 2 'shine'; Px $g 21 2 'shine'
    }
    'FrostSweeper' {
      Poly $g @(0,3,7,2,7,6.5,3,8.5,0,8.5) 'm'                  # the stock, frost-blue
      Box $g 7 2 13 6 'steel'                                   # the receiver
      Box $g 13 2 22 5 'm'                                      # the wide barrel...
      Poly $g @(22,1.5,25.5,0,25.5,7,22,5.5) 'steel'            # ...flaring to the muzzle
      foreach ($p in @(@(10,1),@(10,0),@(11,1),@(16,1),@(16,0),@(17,1),@(19,1))) { Px $g $p[0] $p[1] 'a' }   # ice growing along the top
      Grip 7 6 10 4 'g'; Px $g 15 3 'shine'; Px $g 19 3 'shine'
    }
    'RattlerSMG' {
      Box $g 4 3 14 7 'm'                                       # the receiver
      Box $g 14 4 20 6 'steel'                                  # the barrel shroud...
      Px $g 15 5 'dark'; Px $g 17 5 'dark'; Px $g 19 5 'dark'   # ...and its holes
      Px $g 21 5 'steel'; Box $g 6 2 12 2 'steel'; Px $g 6 1 'steel'; Px $g 19 3 'steel'   # the muzzle, the rail and its sights
      Poly $g @(9,8,11.5,8,12.5,11.5,10,11.5) 'steel'           # the stick magazine
      Grip 4 7 7 4 'g'
      Seg $g 0.5 4 4 4 0.9 'steel'; Seg $g 0.5 4 0.5 7 0.9 'steel'; Seg $g 0.5 7 4 6 0.9 'steel'   # the wire stock
      Px $g 12 4 'a'; Px $g 8 4 'dark'; Px $g 9 4 'dark'        # the gel window, the port
    }
    'TwinVortexSMG' {
      Box $g 9 0 18 3 'g'; Box $g 18 1 23 3 'steel'             # the second gun, behind and above
      Px $g 11 1 'a'; Px $g 20 2 'shine'
      Box $g 4 4 14 8 'm'; Box $g 14 5 21 7 'steel'             # the first, in front
      Px $g 16 6 'dark'; Px $g 18 6 'dark'; Px $g 22 6 'steel'
      Poly $g @(9,9,11.5,9,12,12.5,9.5,12.5) 'steel'; Grip 4 8 7 4 'g'   # its magazine and grip
      Px $g 7 5 'a'; Px $g 12 6 'a'
    }
    'StormMinigun' {
      Box $g 2 3 13 10 'm'; Px $g 2 3 ''; Px $g 2 10 ''         # the housing, its corners rounded
      Box $g 0 5 1 8 'g'                                        # the rear handle
      Box $g 13 3 31 10 'steel'                                 # the barrels...
      Seg $g 13 5.5 31 5.5 0.9 'dark'; Seg $g 13 8.5 31 8.5 0.9 'dark'   # ...three of them
      Box $g 18 3 18 10 'g'; Box $g 26 3 26 10 'g'              # the clamps
      Box $g 31 2 32 11 'steel'                                 # the muzzle plate
      Box $g 5 1 11 1 'steel'; Px $g 5 2 'steel'; Px $g 11 2 'steel'   # the carry handle
      Box $g 4 11 9 14 'g'; Grip 10 10 13 4 'g'                 # the ammo box, the grip
      foreach ($p in @(@(9,4),@(8,5),@(7,6),@(8,6),@(9,6),@(8,7),@(7,8))) { Px $g $p[0] $p[1] 'a' }   # a bolt of lightning on the housing
      Px $g 20 4 'shine'; Px $g 23 4 'shine'; Px $g 28 4 'shine'
    }
    'SingularityBarrage' {
      Poly $g @(1,5,4,3,14,3,16.5,5,16.5,11.5,4,12.5,1,10.5) 'm'   # the housing
      Ellipse $g 9 7.5 3.6 3.6 'a'; Ellipse $g 9 7.5 2.5 2.5 'dark'; Px $g 9 7 'white'   # the void, ringed in light
      Box $g 16 4 34 11 'steel'                                 # the barrels...
      Seg $g 16 6.5 34 6.5 0.9 'dark'; Seg $g 16 9.5 34 9.5 0.9 'dark'   # ...three of them
      Box $g 22 4 22 11 'a'; Box $g 29 4 29 11 'a'              # energy bands
      Box $g 34 3 35 12 'steel'                                 # the muzzle
      Grip 11 11.5 14 4 'g'
      Px $g 25 5 'shine'; Px $g 32 5 'shine'
    }
    'TrainingPistol' {
      # The Gunslinger's first gun, given at the promotion (2026-12-05): a plain service revolver.
      # It drew the generic family pistol, and the game showed the Ranger Soul in its place
      # (TexturePath borrowed it). Shorter than the Mythril Ripper, no under-lug, two chambers.
      Box $g 10 2 19 4 'steel'                                  # a plain barrel
      Px $g 18 1 'a'                                            # a brass front sight (flat: as 'gold' the rim ate it)
      Box $g 4 2 11 6 'm'                                       # the frame, blued service steel
      Ellipse $g 8.5 4 2.4 2.2 'steel'                          # the cylinder...
      Px $g 8 3 'dark'; Px $g 9 5 'dark'                        # ...and its chambers
      Px $g 4 1 'steel'; Px $g 3 0 'steel'                      # the hammer, cocked back
      Grip 3 7 8 4 'wood'; Px $g 4 9 'a'                        # a walnut grip (as 'g', four wide, the rim left it black), the brass practice mark
      Guard 8 7; Px $g 13 3 'shine'; Px $g 17 3 'shine'
    }
  }
}
function Shp-WhipCoil($g,$n,$w,$h){
  # Read the way vanilla's whips read (Leather Whip, Snapthorn, Spinal Tap, decoded 2026-12-04):
  # a leather handle across the bottom-left with a metal pommel, then the cord -- three pixels
  # thick, so it keeps a lit core inside its rim -- dropping into a U and climbing the right
  # side to a tip that curls back over the top. (It was a closed ring with a square tip off to
  # one side: every lash read as a magnifying glass, and the thin ring was all rim.)
  # The path and the marks along it live in sprite-kit.ps1 (gen_whips.ps1 draws the same coil).
  $sx = $w/20.0; $sy = $h/20.0
  $pts = WhipCoilPath $sx $sy
  $fam = if ($n -match 'Thorn|Revenite|Wildmend') { 'thorn' } elseif ($n -match 'Circuit|Fusion|Legion|Omega|Tech') { 'tech' } elseif ($n -match 'Beast|Feral|Savage|Alpha|Bloodfang') { 'beast' } elseif ($n -match 'Molten') { 'fire' } else { 'plain' }
  $grip = if ($fam -eq 'tech') { 'steel' } else { 'leather' }
  # the handle and its pommel
  Seg $g (2.2*$sx) (17.8*$sy) (6.0*$sx) (14.0*$sy) 2.8 $grip
  Box $g (1*$sx) (17*$sy) (2.9*$sx) (18.9*$sy) $(if ($fam -eq 'tech') { 'g' } else { 'steel' })
  # the cord
  for ($i=0; $i -lt $pts.Count-1; $i++) { Seg $g $pts[$i][0] $pts[$i][1] $pts[$i+1][0] $pts[$i+1][1] 3.0 'm' }
  # the ferrule, over the cord's root (the beasts' accent lives here: their tip is a bone fang)
  Box $g (6*$sx) (12.6*$sy) (7.6*$sx) (14.2*$sy) $(if ($fam -eq 'tech' -or $fam -eq 'beast') { 'a' } else { 'steel' })
  # points along the cord, every 2.6 art pixels, with the normal pointing out of the loop
  $marks = PathMarks $pts 2.6 @((13.2*$sx),(9.6*$sy))
  # thorns touch the cord's outside; metal bands every other mark (every mark read as noise);
  # leather gets a braid notch
  switch ($fam) {
    'thorn' { $k=0; foreach ($m in $marks) { if ($k % 2 -eq 0) { Px $g ($m[0]+$m[2]*1.9) ($m[1]+$m[3]*1.9) 'a' }; $k++ } }
    'tech'  { $k=0; foreach ($m in $marks) { if ($k % 2 -eq 0) { Px $g $m[0] $m[1] 'steel'; Px $g ($m[0]+$m[2]) ($m[1]+$m[3]) 'steel' }; $k++ } }
    'plain' { $k=0; foreach ($m in $marks) { if ($k % 2 -eq 1) { Px $g $m[0] $m[1] 'g' }; $k++ } }
    default { }
  }
  # the tip, curled back inside the top of the loop
  $tx = $pts[-1][0]; $ty = $pts[-1][1]
  switch ($fam) {
    'beast' { Poly $g @(($tx-0.6),($ty-0.6),($tx+1.6),($ty+0.2),($tx-0.2),($ty+3.2)) 'bone' }
    'fire'  { Ellipse $g $tx ($ty+0.6) 1.5 1.6 'a'; Px $g ($tx-1) ($ty+2.4) 'a'; Px $g $tx $ty 'light' }
    'tech'  { Ellipse $g $tx ($ty+0.4) 1.3 1.3 'a' }
    default { Ellipse $g $tx ($ty+0.4) 1.2 1.2 'a' }
  }
}
function Shp-Book($g,$n,$w,$h){
  Box $g 1 1 ($w-2) ($h-2) 'g'
  Box $g 2.5 2 ($w-2.5) ($h-3) 'm'
  Box $g 1 ($h-2.4) ($w-2) ($h-1.4) 'light'
  Seg $g 2.2 2 2.2 ($h-2.5) 0.8 'dark'
  $cx=$w/2+0.5; $cy=$h/2-0.5
  if ($n -match 'Infinite|InfinityTome') { Ellipse $g ($cx-1.7) $cy 1.6 1.3 'a'; Ellipse $g ($cx+1.7) $cy 1.6 1.3 'a'; Px $g ($cx-1.7) $cy 'm'; Px $g ($cx+1.7) $cy 'm' }   # the Infinity Mage's books: a lemniscate, not a skull
  # The Cursed Mage's books (2026-09-24): eight of its thirteen weapons are books, and they wore
  # two covers between them (a skull or a cross) -- the Abyssal Codex and the Tome of the Abyss
  # were twins. Each keeps its palette and gets a cover of its own.
  elseif ($n -match 'ForbiddenTome') { Seg $g ($cx-3) ($cy-3) ($cx+3) ($cy+3) 0.9 'a'; Seg $g ($cx+3) ($cy-3) ($cx-3) ($cy+3) 0.9 'a'; Box $g ($cx-1) ($cy-1) ($cx+1) ($cy+1) 'light' }   # chained shut, a lock where the chains cross
  elseif ($n -match 'TomeOfTheAbyss') { Ellipse $g $cx $cy 2.8 1.6 'a'; Ellipse $g $cx $cy 1 1 'dark' }   # the abyss looks back: an eye
  elseif ($n -match 'BookOfCollapse') { Seg $g ($cx-1) ($cy-4) ($cx+1) ($cy-1) 0.9 'a'; Seg $g ($cx+1) ($cy-1) ($cx-1) ($cy+1) 0.9 'a'; Seg $g ($cx-1) ($cy+1) ($cx+1) ($cy+4) 0.9 'a' }   # the cover cracked top to bottom
  elseif ($n -match 'GrimoireOfSin') { Ellipse $g $cx ($cy+1) 1.8 1.8 'a'; Ellipse $g $cx ($cy+1) 0.8 0.8 'm'; Seg $g ($cx-1.8) $cy ($cx-3) ($cy-3) 0.9 'a'; Seg $g ($cx+1.8) $cy ($cx+3) ($cy-3) 0.9 'a' }   # a horned ring
  elseif ($n -match 'CursedApprenticeTome') { Poly $g @(($cx-2.5),($cy-2),($cx+2.5),($cy-2),$cx,($cy+2.5)) 'a'; Px $g $cx ($cy-0.5) 'dark' }   # the apprentice's first rune: a triangle pointing down
  elseif ($n -match 'FiveElements') { $gems = @('e0','e1','e2','e3'); for ($i=0;$i -lt 4;$i++) { $r=[Math]::PI*(-90+$i*90)/180; Px $g ($cx+2.6*[Math]::Cos($r)) ($cy+2.6*[Math]::Sin($r)) $gems[$i] }; Px $g $cx $cy 'white' }   # the four elements round a white heart (the Grimoire of the Four Elements since 2026-10-01) (it wore the skull every 'Grimoire' gets: that rule came first)
  elseif ($n -match 'Necro|Death|Dead|Lich|Grimoire|Codex') { Ellipse $g $cx $cy 2.4 2.6 'a'; Px $g ($cx-1) $cy 'dark'; Px $g ($cx+1) $cy 'dark'; Box $g ($cx-1) ($cy+1.6) ($cx+1) ($cy+2) 'dark' }
  elseif ($n -match 'Five|Elemental|Arcane') { foreach ($a in 0,72,144,216,288) { $r=[Math]::PI*$a/180; Px $g ($cx+2.6*[Math]::Cos($r-1.57)) ($cy+2.6*[Math]::Sin($r-1.57)) 'a' }; Px $g $cx $cy 'a' }
  elseif ($n -match 'Magma|Ember|Fire') { Poly $g @(($cx-2),($cy+2),$cx,($cy-3),($cx+2),($cy+2)) 'a' }
  else { Seg $g $cx ($cy-3) $cx ($cy+3) 0.9 'a'; Seg $g ($cx-2.5) $cy ($cx+2.5) $cy 0.9 'a' }
  Px $g ($w-3) 3 'a'; Px $g ($w-3) ($h-4) 'a'
}
function Shp-Totem($g,$n,$w,$h){
  Seg $g ($w*0.3) ($h-1.5) ($w*0.7) 3 2.6 'wood'
  Ellipse $g ($w*0.68) 4.5 3.2 3.2 'm'
  Px $g ($w*0.68+1) 3.6 'a'; Poly $g @(($w*0.68-2.6),2.4,($w*0.68-1.4),0.2,($w*0.68-0.4),2.6) 'm'; Poly $g @(($w*0.68+0.4),2.6,($w*0.68+1.6),0.2,($w*0.68+2.6),2.4) 'm'
  Box $g ($w*0.68-1.2) 6.2 ($w*0.68+1.2) 6.8 'dark'
  foreach ($y in @(($h*0.5),($h*0.65),($h*0.8))) { Seg $g ($w*0.46-($y-$h*0.5)*0.4) $y ($w*0.54-($y-$h*0.5)*0.4) $y 0.8 'a' }
  Px $g ($w*0.3) ($h-1.5) 'g'
}
function Shp-Whistle($g,$n,$w,$h){
  # THE TAMER'S WHISTLE (2026-12-07, D-053): a carved antler whistle lying across, a dark horn
  # mouthpiece on the left, the sound hole cut in its top, a gold band near the rounded closed end
  # and a leather tassel hanging from it. Thick and short, so it reads at 1x in the hotbar (a thin
  # cord looping under it broke into loose pixels under the outline, 2026-12-07).
  Seg $g 3 5.5 ($w-4) 5.5 4.2 'm'                         # the body
  Ellipse $g ($w-3.6) 5.5 2.6 2.6 'm'                     # its rounded closed end
  Poly $g @(0.3,4.2,3.6,3.6,3.6,7.4,0.3,6.8) 'g'          # the mouthpiece, dark horn
  Box $g 5.5 3.4 7 4.2 'dark'                             # the sound hole
  Seg $g 4.2 4.4 9.5 4.4 0.6 'light'                      # the light along its top
  Seg $g ($w-6) 3 ($w-6) 8 1.3 'a'                        # the gold band
  Seg $g ($w-3) 8 ($w-2.4) ($h-0.8) 1.3 'leather'         # the tassel
  Px $g 8 4.4 'white'                                     # a glint
}
function Shp-Banner($g,$n,$w,$h){
  Seg $g ($w*0.25) ($h-1.5) ($w*0.25) 1.5 1.4 'wood'; Px $g ($w*0.25) 1 'gold'
  if ($n -match 'Lantern') { Box $g ($w*0.35) 3 ($w*0.85) ($h*0.7) 'steel'; Box $g ($w*0.42) 4.5 ($w*0.78) ($h*0.62) 'a'; Seg $g ($w*0.35) 3 ($w*0.25) 2 0.8 'steel' }
  elseif ($n -match 'Core|Matrix|Beacon') { Ellipse $g ($w*0.6) ($h*0.35) ($w*0.3) ($w*0.3) 'm'; Ellipse $g ($w*0.6) ($h*0.35) ($w*0.15) ($w*0.15) 'a'; Seg $g ($w*0.25) ($h*0.35) ($w*0.3) ($h*0.35) 1 'steel'; $yb = $h*0.35+$w*0.3+1; Seg $g ($w*0.25) $yb ($w*0.6+3) $yb 0.9 'steel'; foreach ($k in 0,1,2) { Px $g ($w*0.6-3+$k*3) ($yb+1) 'a' } }   # the lights hang from a crossbar (two floated, 2026-12-04)
  elseif ($n -match 'Reliquary') { Poly $g @(($w*0.6),0.3,($w*0.75),3.8,($w*0.45),3.8) 'steel'; Box $g ($w*0.38) 4 ($w*0.87) ($h*0.63) 'm'; Seg $g ($w*0.38) 4.2 ($w*0.87) 4.2 0.9 'gold'; Seg $g ($w*0.38) ($h*0.61) ($w*0.87) ($h*0.61) 0.9 'gold'; Box $g ($w*0.48) 5.6 ($w*0.77) ($h*0.55) 'a'; Px $g ($w*0.62) 7.6 'white'; Seg $g ($w*0.38) 5 ($w*0.25) 4.6 0.9 'gold' }   # the Phantom Reliquary (2026-12-06): a gold-bound casket hung from the pole, the phantom glowing in its window, a lance-head crowning it
  else { Poly $g @(($w*0.3),2,($w-1.5),2,($w-2.5),($h*0.5),($w-1.5),($h*0.7),($w*0.3),($h*0.7)) 'm'; Seg $g ($w*0.45) 4 ($w*0.45) ($h*0.6) 0.8 'a'; Px $g ($w*0.7) ($h*0.3) 'a' }
}
function Shp-DroneKit($g,$n,$w,$h){
  Box $g 1 ($h*0.45) ($w-2) ($h-1.5) 'g'; Box $g 2 ($h*0.55) ($w-3) ($h-2.5) 'steel'
  Ellipse $g ($w*0.5) ($h*0.35) ($w*0.3) ($h*0.18) 'm'; Seg $g ($w*0.15) ($h*0.1) ($w*0.85) ($h*0.1) 0.9 'light'; Seg $g ($w*0.5) ($h*0.12) ($w*0.5) ($h*0.2) 0.9 'dark'
  Px $g ($w*0.62) ($h*0.35) 'a'; Px $g ($w*0.3) ($h*0.72) 'a'; Px $g ($w*0.7) ($h*0.72) 'a'
}
function Shp-Staff($g,$n,$w,$h,$kind){
  # diagonal: foot bottom-left, head top-right
  $shaft = if ($kind -eq 'rod') { 'steel' } else { 'wood' }
  Seg $g 2 ($h-2) ($w-4) 4 1.8 $shaft
  switch ($kind) {
    'staff'   { Ellipse $g ($w-3.5) 3.5 2.6 2.6 'm'; Ellipse $g ($w-3.5) 3.5 1.2 1.2 'a'; Px $g ($w-6) 6 'g'; Px $g ($w-2.4) 6.2 'g' }
    'sceptre' { Poly $g @(($w-7),5.5,($w-1.5),5.5,($w-2.5),1.5,($w-4.2),3.5,($w-6),1.5) 'gold'; Ellipse $g ($w-4.2) 4.2 1.3 1.3 'a'; if ($n -notmatch 'ElementalSage|Cataclysm|HeartOfGaia') { Px $g ($w-4.8) 3.6 'white' } }   # a glint on the gem: the Revenite Scepter's dark red stone left it at contrast 0.31 (2026-12-05)
    'wand'    { Seg $g ($w-5.4) 5.4 ($w-4.4) 4.4 1.6 'gold'; Ellipse $g ($w-2.8) 2.8 1.8 1.8 'm'; Px $g ($w-2.8) 2.8 'a'; Px $g ($w-3.4) 2.0 'white' }   # a round gem with a glint on a gold collar: the one-pixel gem left the wands at contrast 0.26
    'rod'     { Box $g ($w-5) 1.5 ($w-2) 5 'm'; Px $g ($w-3.5) 3 'a'; Seg $g ($w-3.5) 0.5 ($w-3.5) 1.5 0.8 'a' }
    'orb'     { Ellipse $g ($w*0.5) ($h*0.45) ($w*0.36) ($w*0.36) 'm'; Ellipse $g ($w*0.5) ($h*0.45) ($w*0.18) ($w*0.18) 'a'; Px $g ($w*0.36) ($h*0.32) 'light'; Box $g ($w*0.3) ($h*0.82) ($w*0.7) ($h*0.92) 'gold' }
  }
  # The staves of many elements wear them in their heads (2026-09-24): the Sage, the Cataclysm and
  # the Heart of Gaia fire the Elementalist's element, and looked like any staff. Four since
  # 2026-10-01 (fire, water, wind, earth), set round a white heart.
  if ($n -match 'ElementalSage|Cataclysm|HeartOfGaia') {
    $hx = if ($kind -eq 'sceptre') { $w-4.2 } else { $w-3.5 }; $hy = if ($kind -eq 'sceptre') { 4.2 } else { 3.5 }
    $tones = @('e0','e1','e2','e3')
    for ($i=0;$i -lt 4;$i++) { $r=[Math]::PI*(-90+$i*90)/180; Px $g ($hx+1.6*[Math]::Cos($r)) ($hy+1.6*[Math]::Sin($r)) $tones[$i] }
    Px $g $hx $hy 'white'
  }
  # a spark off the head, in two steps that touch (the second floated two pixels away, 2026-12-04)
  if ($n -match 'Phoenix|Storm|Hurricane|Gale') { Px $g ($w-6) 1.5 'a'; Px $g ($w-5) 0.5 'a' }
}
function Shp-Gauntlet($g,$n,$w,$h){
  Box $g 2 ($h*0.45) ($w-3) ($h-2) 'g'                              # the cuff
  Ellipse $g ($w*0.52) ($h*0.42) ($w*0.4) ($h*0.28) 'm'             # the fist
  foreach ($k in 0..3) { Ellipse $g (3+$k*(($w-6)/3)) ($h*0.22) 1.3 1.5 'm' }
  foreach ($k in 1..3) { Seg $g (3+$k*(($w-6)/3)-1.5) ($h*0.28) (3+$k*(($w-6)/3)-1.5) ($h*0.5) 0.6 'dark' }
  Box $g 2 ($h*0.62) ($w-3) ($h*0.66) 'a'
  if ($n -match 'Knuckles|Brawler') { foreach ($k in 0..3) { Px $g (3+$k*(($w-6)/3)) ($h*0.14) 'steel' } }
  if ($n -match 'Thorn|Plague|Blood') { Px $g 1.5 ($h*0.3) 'a'; Px $g ($w-2.5) ($h*0.3) 'a' }
}
function Shp-Shield($g,$n,$w,$h){
  # Thirteen shields, thirteen silhouettes (2026-09-18): the fists got thirteen hands, and the
  # shield line was one heater recoloured thirteen times. Every shield reads as its own object
  # before its colour does: a buckler, a heater, a kite, a jagged evil plate, a flame-crested
  # plate, a sun disc, a tower, a bossed heater, a winged plate, a crescent, a pavise, a
  # hexagonal crystal, an ornate gem-set disc.
  $cx=$w/2; $cy=$h/2
  switch -regex ($n) {
    'Wooden'    { Ellipse $g $cx $cy ($w*0.44) ($h*0.44) 'wood'; Ellipse $g $cx $cy ($w*0.34) ($h*0.34) 'm'; Ellipse $g $cx $cy 1.6 1.6 'steel'; foreach ($p in @(@($cx,2.5),@($cx,($h-3.5)),@(2.5,$cy),@(($w-3.5),$cy))) { Px $g $p[0] $p[1] 'dark' } }   # round buckler, a steel boss, four nails
    'Training'  { Box $g 2 1.5 ($w-3) ($h-2) 'wood'; Box $g 3 2.5 ($w-4) ($h-3) 'm'; Box $g 2 ($cy-0.5) ($w-3) ($cy+0.5) 'steel'; foreach ($p in @(@(3,3),@(($w-4),3),@(3,($h-4)),@(($w-4),($h-4)))) { Px $g $p[0] $p[1] 'steel' }; Px $g $cx ($cy-3) 'a' }   # tower shield: a plank rectangle with a steel band
    'Iron'      { Poly $g @(1.5,2,($w-2.5),2,($w-2.5),($h*0.55),$cx,($h-1.5),1.5,($h*0.55)) 'g'; Poly $g @(3,3.5,($w-4),3.5,($w-4),($h*0.52),$cx,($h-3.5),3,($h*0.52)) 'm'; Seg $g $cx 4 $cx ($h*0.6) 0.9 'a'; Seg $g ($w*0.3) ($h*0.35) ($w*0.7) ($h*0.35) 0.9 'a'; foreach ($p in @(@(3,4),@(($w-4),4))) { Px $g $p[0] $p[1] 'steel' } }   # the heater, cross-banded, riveted
    'Glacial'   { Poly $g @($cx,1,($w-2),4,($w-2.5),($h*0.5),$cx,($h-1),2.5,($h*0.5),2,4) 'g'; Poly $g @($cx,3,($w-3.5),5,($w-4),($h*0.48),$cx,($h-3),4,($h*0.48),3.5,5) 'm'; Poly $g @($cx,($cy-3),($cx+1.5),$cy,$cx,($cy+3),($cx-1.5),$cy) 'light'; Px $g $cx $cy 'white' }   # tall kite, an ice-diamond crest
    'Corrupt'   { Poly $g @(2,2.5,4,4,6,2,8,4,10,2,($w-2),3,($w-2.5),($h*0.55),$cx,($h-1.5),1.5,($h*0.55)) 'g'; Poly $g @(3.5,4.5,($w-4),4.5,($w-4),($h*0.52),$cx,($h-3.5),3.5,($h*0.52)) 'm'; Ellipse $g $cx ($cy+0.5) 2 1.4 'dark'; Px $g $cx ($cy+0.5) 'a'; Px $g 1.5 ($h*0.4) 'a'; Px $g ($w-2.5) ($h*0.4) 'a' }   # jagged top, an eye in the plate, thorns at the sides
    'Ember'     { Poly $g @(1.5,4,($w-2.5),4,($w-2.5),($h*0.58),$cx,($h-1.5),1.5,($h*0.58)) 'g'; Poly $g @(3,5.5,($w-4),5.5,($w-4),($h*0.55),$cx,($h-3.5),3,($h*0.55)) 'm'; foreach ($p in @(@(3,2.5),@(($cx-1),1.5),@($cx,0.5),@(($cx+1),1.5),@(($w-4),2.5),@(4,3.5),@(($w-5),3.5))) { Px $g $p[0] $p[1] 'a' }; Px $g $cx 2.5 'light'; Seg $g $cx 6 $cx ($h*0.62) 0.9 'a' }   # a flame crest licking off the top edge
    'Holy'      { Ellipse $g $cx $cy ($w*0.46) ($h*0.44) 'gold'; Ellipse $g $cx $cy ($w*0.34) ($h*0.32) 'm'; foreach ($d in @(@(1,1),@(-1,1),@(1,-1),@(-1,-1))) { Seg $g ($cx+$d[0]*1.5) ($cy+$d[1]*1.5) ($cx+$d[0]*4) ($cy+$d[1]*4.2) 0.8 'light' }; Seg $g $cx ($cy-4.5) $cx ($cy+4.5) 0.8 'light'; Seg $g ($cx-4.5) $cy ($cx+4.5) $cy 0.8 'light'; Ellipse $g $cx $cy 1.6 1.6 'white' }   # sun disc: eight rays from a white heart
    'Mythril'   { Poly $g @(1.5,2,($w-2.5),2,($w-2.5),($h*0.55),$cx,($h-1.5),1.5,($h*0.55)) 'g'; Poly $g @(3,3.5,($w-4),3.5,($w-4),($h*0.52),$cx,($h-3.5),3,($h*0.52)) 'm'; Box $g 2.5 2.5 ($w-3.5) 4 'light'; Ellipse $g $cx ($cy+0.5) 2.2 2.2 'g'; Px $g $cx ($cy+0.5) 'a'; Px $g 2 4.5 'steel'; Px $g ($w-3) 4.5 'steel' }   # the heater with a bright top rail and a central boss
    'Hallowed'  { Poly $g @(2,3,($w-3),3,($w-2.5),($h*0.55),$cx,($h-1.5),1.5,($h*0.55)) 'g'; Poly $g @(3.5,4.5,($w-4.5),4.5,($w-4.5),($h*0.52),$cx,($h-3.5),3.5,($h*0.52)) 'm'; foreach ($p in @(@(0.5,0.5),@(1.5,1.5),@(2.5,2),@(($w-1.5),0.5),@(($w-2.5),1.5),@(($w-3.5),2))) { Px $g $p[0] $p[1] 'a' }; Px $g 1 2.5 'light'; Px $g ($w-2) 2.5 'light'; Px $g $cx ($cy+0.5) 'white' }   # wing tips sweeping off both shoulders
    'Nightfall' { Ellipse $g $cx $cy ($w*0.44) ($h*0.44) 'm'; Ellipse $g ($cx+2.6) ($cy-1.2) ($w*0.34) ($h*0.34) 'g'; foreach ($a in -70,-35,0,35,70) { $r=[Math]::PI*$a/180; Px $g (($cx+2.6)+($w*0.34-0.4)*[Math]::Cos($r)) (($cy-1.2)+($h*0.34-0.4)*[Math]::Sin($r)) 'a' }; foreach ($a in 200,240,280,320) { $r=[Math]::PI*$a/180; Px $g ($cx+$w*0.42*[Math]::Cos($r)) ($cy+$h*0.42*[Math]::Sin($r)) 'a' }; Px $g ($cx-2.5) ($cy+1) 'light' }   # an eclipse: the disc bitten by its own shadow, a lit rim; the shadow wears a corona (2026-12-05: drawn in the outline's colour, the disc read as a black egg, rim 0 %)
    'Plague'    { Box $g 2 1 ($w-3) ($h-1.5) 'g'; Box $g 3 2 ($w-4) ($h-2.5) 'm'; Seg $g $cx 1 $cx ($h-1.5) 1.1 'a'; foreach ($y in @(3.5,($cy),($h-4))) { Px $g 2.5 $y 'dark'; Px $g ($w-3.5) $y 'dark' }; Box $g ($cx-2.5) ($cy-0.5) ($cx+2.5) ($cy+0.5) 'a' }   # pavise: a tall wall with a spine down its middle
    'Luminite'  { Poly $g @($cx,1,($w-1.5),($h*0.3),($w-1.5),($h*0.7),$cx,($h-1),1.5,($h*0.7),1.5,($h*0.3)) 'g'; Poly $g @($cx,3,($w-3.5),($h*0.34),($w-3.5),($h*0.66),$cx,($h-3),3.5,($h*0.66),3.5,($h*0.34)) 'm'; Poly $g @($cx,($cy-2.5),($cx+2.2),$cy,$cx,($cy+2.5),($cx-2.2),$cy) 'a'; Seg $g ($cx-3.5) ($h*0.34) $cx 3 0.6 'light'; Px $g $cx $cy 'white' }   # a hexagonal crystal, faceted
    'Eternal'   { Poly $g @($cx,0.5,($w-0.5),$cy,$cx,($h-0.5),0.5,$cy) 'gold'; Ellipse $g $cx $cy ($w*0.4) ($h*0.4) 'gold'; Ellipse $g $cx $cy ($w*0.3) ($h*0.3) 'm'; Ellipse $g $cx $cy 2.2 2.2 'a'; Px $g $cx $cy 'white'; foreach ($d in @(@(1,1),@(-1,1),@(1,-1),@(-1,-1))) { Px $g ($cx+$d[0]*3.6) ($cy+$d[1]*3.8) 'light' }; Px $g $cx 1.5 'light'; Px $g $cx ($h-2.5) 'light' }   # the ornate disc: a gem in a gold ring, studded, four points at the cardinals
    default     { Poly $g @(1.5,2,($w-2.5),2,($w-2.5),($h*0.55),$cx,($h-1.5),1.5,($h*0.55)) 'g'; Poly $g @(3,3.5,($w-4),3.5,($w-4),($h*0.52),$cx,($h-3.5),3,($h*0.52)) 'm'; Seg $g $cx 4 $cx ($h*0.6) 0.9 'a' }
  }
}
function Shp-Mace($g,$n,$w,$h){ Seg $g 2 ($h-2) ($w*0.55) ($h*0.45) 1.8 'wood'; Ellipse $g ($w*0.68) ($h*0.3) ($w*0.24) ($w*0.24) 'steel'; foreach ($a in 0,60,120,180,240,300) { $r=[Math]::PI*$a/180; Px $g ($w*0.68+$w*0.3*[Math]::Cos($r)) ($h*0.3+$w*0.3*[Math]::Sin($r)) 'm' }; Px $g ($w*0.68) ($h*0.3) 'a' }
function Shp-Cleaver($g,$n,$w,$h){ Seg $g 2 ($h-2) ($w*0.4) ($h*0.6) 2 'leather'; Poly $g @(($w*0.35),($h*0.62),($w-1.5),($h*0.08),($w-1.5),($h*0.42),($w*0.55),($h*0.78)) 'm'; Seg $g ($w*0.5) ($h*0.5) ($w-3) ($h*0.14) 0.8 'light'; Px $g ($w*0.7) ($h*0.5) 'a' }
function Shp-Yoyo($g,$n,$w,$h){ Ellipse $g ($w/2) ($h/2) ($w*0.42) ($w*0.42) 'wood'; Ellipse $g ($w/2) ($h/2) ($w*0.26) ($w*0.26) 'm'; Px $g ($w/2) ($h/2) 'dark'; Seg $g ($w/2) ($h/2-$w*0.42) ($w/2+2) 0.5 0.6 'string'; Px $g ($w*0.36) ($h*0.36) 'light' }
function Shp-Accessory($g,$n,$w,$h,$kind){
  $cx=$w/2; $cy=$h/2
  switch ($kind) {
    'pendant' { Seg $g ($cx-4) 1 $cx ($h*0.35) 0.7 'gold'; Seg $g ($cx+4) 1 $cx ($h*0.35) 0.7 'gold'; Poly $g @($cx,($h*0.32),($cx+3.5),($cy+1),$cx,($h-1.5),($cx-3.5),($cy+1)) 'm'; Px $g $cx ($cy+1) 'a' }
    'ring'    { Ellipse $g $cx $cy ($w*0.36) ($h*0.36) 'gold'; Ellipse $g $cx $cy ($w*0.22) ($h*0.22) ''; Ellipse $g $cx ($cy-$h*0.32) 2 1.8 'm'; Px $g $cx ($cy-$h*0.32) 'a' }
    'band'    { Ellipse $g $cx $cy ($w*0.42) ($h*0.3) 'g'; Ellipse $g $cx $cy ($w*0.3) ($h*0.18) ''; Box $g ($cx-2) ($cy-$h*0.32) ($cx+2) ($cy-$h*0.22) 'm'; Px $g $cx ($cy-$h*0.27) 'a' }
    'lens'    { Ellipse $g $cx $cy ($w*0.36) ($h*0.36) 'steel'; Ellipse $g $cx $cy ($w*0.26) ($h*0.26) 'glass'; Ellipse $g $cx $cy ($w*0.1) ($h*0.1) 'a'; Seg $g ($cx+$w*0.3) ($cy+$h*0.3) ($w-1.5) ($h-1.5) 1.2 'steel'; Px $g ($cx-$w*0.14) ($cy-$h*0.14) 'white' }
    'plate'   { Poly $g @(2,2,($w-3),2,($w-2),($h*0.55),$cx,($h-1.5),1,($h*0.55)) 'm'; Box $g 3.5 3.5 ($w-4.5) 4.5 'light'; Seg $g $cx 4 $cx ($h*0.7) 0.8 'a'; foreach ($p in @(@(3,3),@(($w-4),3))) { Px $g $p[0] $p[1] 'steel' } }
    'gadget'  { Box $g 1.5 ($h*0.3) ($w-2.5) ($h-2) 'g'; Box $g 3 ($h*0.4) ($w-4) ($h-3.5) 'steel'; foreach ($k in 0..2) { Px $g (4+$k*3) ($h*0.5) 'a' }; Box $g 4 ($h*0.7) ($w-5) ($h*0.78) 'dark'; Seg $g ($cx-3) ($h*0.3) ($cx-3) 1 0.8 'steel'; Seg $g ($cx+3) ($h*0.3) ($cx+3) 1 0.8 'steel' }
    'totem'   { Seg $g $cx ($h-1.5) $cx 2 3.2 'wood'; Ellipse $g $cx 4 2.6 2.4 'm'; Px $g ($cx+1) 3.6 'a'; foreach ($y in @(($h*0.5),($h*0.7))) { Box $g ($cx-2) $y ($cx+1.9) ($y+1.2) 'g'; Box $g ($cx-1) $y ($cx+0.9) ($y+1.2) 'a' } }   # a pole wide enough for a lit core; the bands as wide as the pole, their colour inside the rim (it bled over the edge)
    'crown'   { Poly $g @(2,($h-3),($w-3),($h-3),($w-3),($h*0.4),($w*0.75),($h*0.6),$cx,($h*0.15),($w*0.25),($h*0.6),2,($h*0.4)) 'gold'; Px $g $cx ($h*0.45) 'a'; Px $g ($w*0.25) ($h*0.7) 'a'; Px $g ($w*0.75) ($h*0.7) 'a' }
    'chalice' { Poly $g @(2,2,($w-3),2,($w*0.7),($h*0.5),($w*0.3),($h*0.5)) 'gold'; Box $g ($cx-1) ($h*0.5) ($cx+1) ($h*0.8) 'gold'; Box $g ($cx-3) ($h*0.8) ($cx+3) ($h-1.5) 'gold'; Box $g 3 3 ($w-4) 4 'a' }
    'heart'   { Ellipse $g ($cx-2.2) ($cy-2) 3 3 'm'; Ellipse $g ($cx+2.2) ($cy-2) 3 3 'm'; Poly $g @(($cx-5),($cy-1),($cx+5),($cy-1),$cx,($h-1.5)) 'm'; Px $g ($cx-3) ($cy-3) 'light'; Px $g $cx ($cy+1) 'a' }
    'book'    { Shp-Book $g $n $w $h }
    'prism'   { Poly $g @($cx,1.5,($w-2),($h-2),2,($h-2)) 'glass'; Poly $g @($cx,5,($w-5),($h-3.5),5,($h-3.5)) 'm'; Px $g $cx ($h*0.6) 'a'; Px $g ($cx-1) ($h*0.45) 'white' }
    'jar'     { Box $g ($cx-2) 1 ($cx+2) 2.5 'wood'; Box $g ($cx-4) 2.5 ($cx+4) ($h-2) 'glass'; Box $g ($cx-3) ($h*0.45) ($cx+3) ($h-3) 'm'; Px $g $cx ($h*0.65) 'a'; Px $g ($cx-2.6) 4 'white' }
    'fang'    { Poly $g @(($cx-3),2,($cx+3),2,($cx+1),($h-1.5)) 'bone'; Ellipse $g $cx 2.6 3.4 1.8 'g'; Px $g $cx 2.4 'a' }
    'medal'   { Poly $g @(($cx-3),1,($cx+3),1,($cx+2),($h*0.42),($cx-2),($h*0.42)) 'g'; Ellipse $g $cx ($h*0.66) ($w*0.3) ($w*0.3) 'gold'; Ellipse $g $cx ($h*0.66) ($w*0.16) ($w*0.16) 'm'; Px $g $cx ($h*0.66) 'a' }
    'collar'  { Ellipse $g $cx $cy ($w*0.42) ($h*0.34) 'leather'; Ellipse $g $cx $cy ($w*0.3) ($h*0.22) ''; foreach ($a in 200,250,300,340) { $r=[Math]::PI*$a/180; Px $g ($cx+$w*0.36*[Math]::Cos($r)) ($cy+$h*0.28*[Math]::Sin($r)) 'steel' }; Ellipse $g $cx ($cy+$h*0.34) 1.8 1.8 'm'; Px $g $cx ($cy+$h*0.34) 'a' }
    'standard'{ Seg $g ($w*0.25) ($h-1.5) ($w*0.25) 1.5 1.4 'wood'; Poly $g @(($w*0.3),2,($w-1.5),2,($w-2.5),($h*0.45),($w-1.5),($h*0.62),($w*0.3),($h*0.62)) 'm'; Px $g ($w*0.6) ($h*0.3) 'a'; Px $g ($w*0.25) 1 'gold' }
    'wraps'   { Box $g 2 ($h*0.2) ($w-3) ($h*0.8) 'g'; foreach ($y in @(($h*0.3),($h*0.45),($h*0.6),($h*0.75))) { Seg $g 2 $y ($w-3) ($y+1) 0.7 'dark' }; Px $g ($w-4) ($h*0.35) 'a' }
    'core'    { Ellipse $g $cx $cy ($w*0.38) ($h*0.38) 'g'; Ellipse $g $cx $cy ($w*0.26) ($h*0.26) 'm'; Ellipse $g $cx $cy ($w*0.12) ($h*0.12) 'a'; foreach ($a in 45,135,225,315) { $r=[Math]::PI*$a/180; Px $g ($cx+$w*0.44*[Math]::Cos($r)) ($cy+$h*0.44*[Math]::Sin($r)) 'steel' } }
    'fiveprism' {
      # THE ELEMENTAL PRISM: a white beam into a glass prism, the four elements fanning out of its
      # far face as one band that fans open -- fire, water, wind, earth, top to bottom, the order of
      # the gems. (Single-pixel diagonal rays read as confetti.)
      Seg $g 0 9.5 4 9.5 0.8 'white'
      Poly $g @(5.5,2,10.5,13.5,0.5,13.5) 'glass'; Poly $g @(5.5,5.5,8.3,12,2.7,12) 'm'; Px $g 4.5 8 'white'
      $rays = @('e0','e1','e2','e3')
      for ($i=0;$i -lt 4;$i++) { for ($x=8;$x -lt $w;$x++) { Px $g $x (6.5 + $i + [Math]::Floor(($x-8) * ($i-1.5) * 0.3)) $rays[$i] } }
    }
    'nexus' {
      # THE ELEMENTAL NEXUS: the Prism and the Convergence set into one cut crystal -- a tall
      # hexagonal stone holding the four elements in bands, fire to earth, lit at its crown.
      Poly $g @($cx,0.5,($w-1.5),4,($w-1.5),($h-4.5),$cx,($h-0.5),1.5,($h-4.5),1.5,4) 'glass'
      $bands = @('e0','e1','e2','e3')
      for ($i=0;$i -lt 4;$i++) { $x0 = 3+$i*2; for ($y=4;$y -le ($h-5);$y++){ for ($x=$x0;$x -le ($x0+1);$x++){ if ((At $g $x $y) -eq 'glass') { Px $g $x $y $bands[$i] } } } }
      Px $g $cx 1.5 'white'; Px $g ($cx-1) 2.5 'white'; Px $g $cx ($h-2) 'white'
    }
    'pentacle' {
      # THE PRIMORDIAL COVENANT: a gold ring set with the classical pentacle -- the spirit (white) at
      # the top point, then water, fire, earth and wind round the star -- the star drawn in gold
      # across a dark field, a white heart where its lines meet. (Five elements, one at each point,
      # until the Elementalist kept four on 2026-10-01.)
      Ellipse $g $cx $cy ($w*0.46) ($w*0.46) 'gold'; Ellipse $g $cx $cy ($w*0.31) ($w*0.31) 'm'
      $pts = @(); for ($i=0;$i -lt 5;$i++) { $r=[Math]::PI*(-90+$i*72)/180; $pts += ,@(($cx+$w*0.3*[Math]::Cos($r)),($cy+$w*0.3*[Math]::Sin($r))) }
      for ($i=0;$i -lt 5;$i++) { $a=$pts[$i]; $b=$pts[($i+2)%5]; Seg $g $a[0] $a[1] $b[0] $b[1] 0.5 'gold' }
      $gems = @('white','e1','e0','e3','e2')
      for ($i=0;$i -lt 5;$i++) { $r=[Math]::PI*(-90+$i*72)/180; $gx=$cx+$w*0.38*[Math]::Cos($r); $gy=$cy+$w*0.38*[Math]::Sin($r); Box $g ($gx-0.5) ($gy-0.5) ($gx+0.5) ($gy+0.5) $gems[$i] }
      Px $g $cx $cy 'white'
    }
    'falconeye' {
      # THE FALCON EYE (the hunt family's eye half, 2026-10-02): a falcon's head in profile, facing
      # right -- brown feathers, the dark "moustache" stripe under the eye, a grey hooked beak with
      # a gold cere, and the eye itself: dark, ringed in gold, a glint in it.
      Ellipse $g ($cx-0.5) ($cy+1) ($w*0.42) ($h*0.36) 'm'
      Poly $g @(1,6,3.5,2.5,6,4.5) 'm'                                                       # the crown, swept back
      Poly $g @(10.5,6.5,13.6,8.6,12.2,11.2,10.5,10) 'steel'; Px $g 13.2 9.8 'dark'; Box $g 10 6.8 11 7.8 'gold'   # the hooked beak and its cere
      Seg $g 8 9.5 6.8 14 1.3 'g'                                                             # the moustache stripe
      Ellipse $g 8 7 2.1 2.1 'gold'; Ellipse $g 8 7 1.3 1.3 'dark'; Px $g 7.5 6.5 'white'     # the eye, ringed in gold
      Seg $g 5.5 4.8 10 5.2 0.6 'g'                                                           # the brow over it
      Px $g 3 10 'light'; Px $g 4 12 'light'                                                  # feather marks on the cheek
    }
    'bracer' {
      # THE STEADY NERVE (the hunt family's prey half, 2026-10-02): the Hunter's Lens strapped to an
      # archer's leather bracer -- the bracer laid corner to corner, wide at the elbow and tapered
      # to the wrist, laced across, and the Lens set in gold at its top.
      Poly $g @(0.8,6,6,1,13.4,11,8.6,15.4) 'm'                                               # the bracer
      Seg $g 1.6 6.6 9 14.6 0.5 'g'; Seg $g 6.6 1.8 12.6 10.8 0.5 'g'                          # its stitched edges
      foreach ($k in 0..2) { $x=6.4+$k*1.9; $y=9.4+$k*1.9; Seg $g ($x-1.6) ($y+0.6) ($x+1.4) ($y-1.8) 0.6 'string' }   # the laces across it
      Ellipse $g 5.6 5.6 2.4 2.4 'gold'; Ellipse $g 5.6 5.6 1.5 1.5 'glass'; Px $g 5.1 5 'white'   # the Lens, set in gold
      Px $g 6.2 6.2 'a'
    }
    'scope' {
      # THE HUNTMASTER'S SCOPE (the Eye and the Nerve in one piece, 2026-10-02): a brass spyglass
      # lying corner to corner -- a leather-wrapped eyepiece at the bottom, two dark bands down the
      # tube, the wide objective at the top with its glass lit, and an orange glint at its rim.
      Seg $g 3.6 12.4 9.6 5.4 3.4 'm'                                                         # the tube
      Seg $g 9 6 11.8 2.8 4.6 'm'                                                             # the objective, wider
      Ellipse $g 12 2.6 1.8 1.8 'glass'; Px $g 11.6 2 'white'                                 # its glass
      Seg $g 1.4 14.6 4.2 11.6 2.6 'leather'                                                  # the eyepiece, wrapped
      Seg $g 4.8 8.6 7.4 11.2 0.6 'dark'; Seg $g 7.4 5.8 10 8.4 0.6 'dark'                    # the bands
      Px $g 9.8 3.2 'a'                                                                       # the glint
    }
    'hawkseal' {
      # THE COVENANT OF THE HUNT (2026-10-02): a gold seal round a dark field, a hawk's eye on it --
      # orange iris, dark pupil, the gold stripe under it -- and three cream feathers hanging below:
      # the whole hunt and the Eternal Sight, sworn on one seal.
      Seg $g ($cx-2.6) 11.4 ($cx-3.8) 15 1.7 'bone'; Seg $g $cx 11.6 $cx 15.4 1.7 'bone'; Seg $g ($cx+2.6) 11.4 ($cx+3.8) 15 1.7 'bone'   # the feathers
      Px $g ($cx-3.6) 15.2 'g'; Px $g $cx 15.6 'g'; Px $g ($cx+3.6) 15.2 'g'                 # their tips
      Ellipse $g $cx 6.5 5.6 5.6 'gold'; Ellipse $g $cx 6.5 4 4 'm'                           # the seal
      Ellipse $g ($cx+0.5) 6.2 1.9 1.9 'a'; Px $g ($cx+0.6) 6.2 'dark'; Px $g ($cx-0.2) 5.4 'white'   # the eye
      Seg $g ($cx+0.4) 8.4 ($cx-0.6) 10 0.6 'gold'                                            # the stripe under it
      Seg $g ($cx-2.6) 4.4 ($cx+2.4) 4.6 0.5 'gold'                                           # the brow
    }
    'condenser' {
      # THE ARC CONDENSER (the reactor family's combined tier, D-051): the Heat Sink Array and the
      # Refractory Plating wound into one capacitor -- a steel can standing upright, copper coil
      # wound round it, a glowing gauge low on its side, two terminals on its cap and a cyan arc
      # leaping between them.
      Box $g 3 5 ($w-4) ($h-1.5) 'm'                                                          # the can
      Box $g 2 3.5 ($w-3) 5 'steel'                                                           # its cap
      foreach ($k in 0..2) { $y = 6.5 + $k*2.4; Seg $g 3 $y ($w-4) ($y+0.9) 0.6 'gold' }     # the coil, wound round it
      Box $g 5 ($h-4.5) ($w-6) ($h-3) 'a'                                                     # the gauge, lit
      Seg $g 4.5 3.5 4.5 1.6 0.7 'steel'; Seg $g ($w-5.5) 3.5 ($w-5.5) 1.6 0.7 'steel'        # the terminals
      foreach ($p in @(@(5,1),@(6,0),@(7,1),@(8,0))) { Px $g $p[0] $p[1] 'a' }                # the arc between them
    }
    'reactorseal' {
      # THE COVENANT OF THE REACTOR (D-051): a gold seal round a vented steel housing, four spokes
      # out from a burning core -- orange going white at its heart: the whole reactor and the
      # Eternal Sight, sworn on one seal.
      Ellipse $g $cx $cy ($w*0.46) ($w*0.46) 'gold'                                           # the seal
      Ellipse $g $cx $cy ($w*0.3) ($w*0.3) 'm'                                                # the housing
      foreach ($a in 45,135,225,315) { $r=[Math]::PI*$a/180; Seg $g ($cx+2.2*[Math]::Cos($r)) ($cy+2.2*[Math]::Sin($r)) ($cx+$w*0.27*[Math]::Cos($r)) ($cy+$w*0.27*[Math]::Sin($r)) 0.7 'g' }   # the vents, dark slots
      Ellipse $g $cx $cy 2.2 2.2 'a'                                                          # the core, burning
      Px $g $cx $cy 'white'; Px $g ($cx-1) ($cy-1) 'white'                                    # its white heart
      foreach ($a in 0,90,180,270) { $r=[Math]::PI*$a/180; Px $g ($cx+$w*0.4*[Math]::Cos($r)) ($cy+$w*0.4*[Math]::Sin($r)) 'light' }   # studs on the seal
    }
    'horn' {
      # THE HERALD'S HORN (the host family, D-052; the OverclockGovernor class): a brass horn lying
      # across, the mouthpiece low on the left, the bell flaring up on the right, and the
      # herald's blue pennant hanging from the tube, the host's gold badge on it.
      # (Drawn thick: the outline takes a pixel off every edge, and a thin tube and bell vanished.)
      Poly $g @(3,7.5,10,6,10,15.5,6.5,12.8,3,15.5) 'm'                                    # the pennant, swallowtailed
      Ellipse $g 6.5 10.6 1.7 1.7 'a'                                                    # the badge
      Seg $g 0.8 8.6 9.4 5.4 2.2 'gold'                                                    # the tube
      Poly $g @(8.4,3.6,13.8,0,13.8,10,8.4,7.8) 'gold'                                       # the bell, flaring
      Px $g 0.4 8.8 'steel'                                                                # the mouthpiece
      Px $g 11 3.6 'white'; Px $g 5 6.8 'white'                                          # glints on the brass
    }
    'warbanner' {
      # THE WARLORD'S BANNER (the host family's combined tier, D-052): the Standard and the Horn borne
      # as one -- a pole with a gold finial, a crossbar, and a crimson banner hanging from it,
      # swallowtailed, two gold swords crossed on it and a gold hem along its top.
      Seg $g 2 ($h-0.5) 2 1.5 1.4 'wood'                                                      # the pole
      Ellipse $g 2 1.2 1.2 1.2 'gold'                                                         # its finial
      Seg $g 1.5 2.6 ($w-1.5) 2.6 1 'gold'                                                    # the crossbar
      Poly $g @(3.4,3.2,($w-2),3.2,($w-2),($h-2),(($w+1.4)/2),($h-5),3.4,($h-2)) 'm'           # the banner, swallowtailed
      Seg $g 3.6 4 ($w-2.2) 4 0.6 'g'                                                         # its hem
      Seg $g 5.4 6 10.4 11 0.6 'a'; Seg $g 10.4 6 5.4 11 0.6 'a'                              # the crossed swords
      Seg $g 4.8 10.4 6 11.6 0.5 'gold'; Seg $g 11 10.4 9.8 11.6 0.5 'gold'                   # their hilts
    }
    'hostseal' {
      # THE COVENANT OF THE HOST (D-052): a gold seal ringed with rays of light, an ivory field, and
      # a gold crown on it -- the whole host and the Eternal Crown, sworn on one seal; the light of
      # the Ascendant's crown.
      foreach ($a in 0,45,90,135,180,225,270,315) {                                           # the rays, the straight ones longer
        $r=[Math]::PI*$a/180; $len = if ($a % 90 -eq 0) { $w*0.5 } else { $w*0.48 }
        Seg $g ($cx+$w*0.28*[Math]::Cos($r)) ($cy+$w*0.28*[Math]::Sin($r)) ($cx+$len*[Math]::Cos($r)) ($cy+$len*[Math]::Sin($r)) 1.2 'a'
      }
      Ellipse $g $cx $cy ($w*0.32) ($w*0.32) 'gold'                                           # the seal
      Ellipse $g $cx $cy ($w*0.23) ($w*0.23) 'm'                                              # the ivory field
      Poly $g @(($cx-2.4),($cy+1.6),($cx+2.4),($cy+1.6),($cx+2.4),($cy-1.4),($cx+1.2),($cy-0.2),$cx,($cy-2.2),($cx-1.2),($cy-0.2),($cx-2.4),($cy-1.4)) 'gold'   # the crown
      Px $g $cx ($cy+0.6) 'a'                                                                 # its stone
    }
    'pelt' {
      # THE WILDHEART MANTLE (the pack family's combined tier, D-053): the Collar and the Totem worn
      # as one -- a wolf's pelt thrown over the shoulders, its head at the top with both ears up and
      # its eyes lit, the fur hanging to a ragged hem, and the Alpha's Fang as the clasp at the throat.
      Poly $g @(2.5,5.5,($w-3.5),5.5,($w-1),($h-2.5),($w-3.5),($h-4),($cx+1.5),($h-1.5),$cx,($h-3.5),($cx-1.5),($h-1.5),3.5,($h-4),1,($h-2.5)) 'm'   # the pelt, a ragged hem
      foreach ($x in @(4.5,($w-5.5))) { Seg $g $x 8 $x ($h-4.5) 0.6 'g' }                    # the fur's dark streaks
      Poly $g @(($cx-3.4),3.2,($cx-2.6),0.4,($cx-1),2.2) 'm'; Poly $g @(($cx+1),2.2,($cx+2.6),0.4,($cx+3.4),3.2) 'm'   # the ears
      Ellipse $g $cx 4.2 3.4 2.6 'm'                                                          # the head
      Ellipse $g $cx 5.8 1.4 1.1 'g'                                                          # the muzzle
      Px $g ($cx-1.6) 3.8 'a'; Px $g ($cx+1.4) 3.8 'a'                                        # the eyes, lit
      Poly $g @(($cx-1.2),7.4,($cx+1.2),7.4,$cx,10.2) 'bone'                                  # the fang clasp
    }
    'wildseal' {
      # THE COVENANT OF THE WILD (D-053): a gold seal round a forest-green field, three claw marks
      # torn across it, blood-red, and three fangs hanging below: the whole pack and the Eternal
      # Crown, sworn on one seal.
      foreach ($dx in @(-3,0,3)) { Poly $g @(($cx+$dx-1.1),10.8,($cx+$dx+1.1),10.8,($cx+$dx),(15.4-[Math]::Abs($dx)*0.3)) 'bone' }   # the fangs
      Ellipse $g $cx 6.5 5.6 5.6 'gold'; Ellipse $g $cx 6.5 4 4 'm'                           # the seal
      foreach ($k in @(-1,0,1)) { Seg $g ($cx+1.2+$k*1.8) 4 ($cx-1.2+$k*1.8) 9 0.6 'a' }     # the claw marks
    }
    'dronecore' {
      # THE ASSEMBLY CORE (the tech family's combined tier, D-054): the Fusion Capacitor and the
      # Reactive Plating built into one -- a round core lit green at its heart in a steel housing,
      # four drone arms out to the corners, each ending in its rotor: the drones' own heart.
      foreach ($a in 45,135,225,315) {
        $r=[Math]::PI*$a/180; $ex=$cx+$w*0.32*[Math]::Cos($r); $ey=$cy+$h*0.32*[Math]::Sin($r)
        Seg $g $cx $cy $ex $ey 1.7 'm'                                                        # the arm (thick enough to keep a body inside its outline)
        $tone = if ($a -eq 225) { 'light' } else { 'g' }                                      # (the rotor up and back catches the light)
        Ellipse $g $ex $ey 2.8 1.6 $tone                                                      # its rotor
      }
      Ellipse $g $cx $cy ($w*0.27) ($w*0.27) 'm'                                              # the housing
      Ellipse $g $cx $cy ($w*0.14) ($w*0.14) 'a'                                              # the core, lit
      Px $g $cx $cy 'white'                                                                   # its white heart
    }
    'machineseal' {
      # THE COVENANT OF THE MACHINE (D-054): a gold seal cut as a cog, its eight teeth standing out,
      # a dark steel field, and the core lit green at its hub: the whole machine and the
      # Eternal Crown, sworn on one seal.
      foreach ($a in 0,45,90,135,180,225,270,315) {                                           # the cog's teeth
        $r=[Math]::PI*$a/180
        Seg $g ($cx+$w*0.3*[Math]::Cos($r)) ($cy+$w*0.3*[Math]::Sin($r)) ($cx+$w*0.46*[Math]::Cos($r)) ($cy+$w*0.46*[Math]::Sin($r)) 2.2 'gold'
      }
      Ellipse $g $cx $cy ($w*0.37) ($w*0.37) 'gold'                                           # the seal
      Ellipse $g $cx $cy ($w*0.24) ($w*0.24) 'm'                                              # the steel field
      Ellipse $g $cx $cy ($w*0.12) ($w*0.12) 'a'                                              # the core at its hub
      Px $g $cx $cy 'white'
    }
  }
}
function Shp-Potion($g,$n,$w,$h,$kind){
  $cx=$w/2
  switch ($kind) {
    'brew'    { Box $g ($cx-1.5) 0.5 ($cx+1.5) 1.5 'wood'; Box $g ($cx-2) 1.5 ($cx+2) ($h*0.35) 'glass'; Ellipse $g $cx ($h*0.66) ($w*0.42) ($h*0.32) 'glass'; for ($y=[int]($h*0.5);$y -lt $h;$y++){ for ($x=0;$x -lt $w;$x++){ $dx=($x+0.5-$cx)/($w*0.42); $dy=($y+0.5-$h*0.66)/($h*0.32); if ($dx*$dx+$dy*$dy -le 0.7) { Px $g $x $y 'lq' } } }; Px $g ($cx-$w*0.24) ($h*0.56) 'white' }
    'tonic'   { Box $g ($cx-1.5) 0.5 ($cx+1.5) 1.5 'wood'; Box $g ($cx-2) 1.5 ($cx+2) 4 'glass'; Box $g 1.5 4 ($w-2.5) ($h-1.5) 'glass'; Box $g 2.5 ($h*0.45) ($w-3.5) ($h-2.5) 'lq'; Box $g 3 6 4 ($h*0.4) 'white' }
    'draught' { Box $g ($cx-1) 0.5 ($cx+1) 1.5 'wood'; Box $g ($cx-1.5) 1.5 ($cx+1.5) 3.5 'glass'; Poly $g @(($cx-2),3.5,($cx+2),3.5,($cx+3),($h-1.5),($cx-3),($h-1.5)) 'glass'; Poly $g @(($cx-2.3),($h*0.45),($cx+2.3),($h*0.45),($cx+2.6),($h-2.5),($cx-2.6),($h-2.5)) 'lq'; Px $g ($cx-1.5) 5 'white' }
    'feast'   { Ellipse $g $cx ($h*0.7) ($w*0.46) ($h*0.22) 'steel'; Ellipse $g $cx ($h*0.66) ($w*0.36) ($h*0.14) 'glass'; Ellipse $g ($cx+1) ($h*0.45) ($w*0.24) ($h*0.22) 'lq'; Seg $g ($cx-4) ($h*0.6) ($cx-6.5) ($h*0.38) 1.6 'bone'; Px $g ($cx+2) ($h*0.36) 'white'; Seg $g ($cx+1) ($h*0.12) ($cx+1.6) ($h*0.22) 0.8 'string' }
  }
}
# The chip's legs touch its body, at the same places on all four sides (2026-12-04: they
# floated a pixel off on two sides, and tools/sprite_check.ps1 counted 8 loose pixels). The
# railgun's coils wrap its barrel for the same reason.
function Shp-Material($g,$n,$w,$h,$kind){
  $cx=$w/2; $cy=$h/2
  switch ($kind) {
    'battery' { Box $g 2 3 ($w-3) ($h-2) 'g'; Box $g ($cx-2) 1 ($cx+2) 3 'steel'; Box $g 3.5 ($h*0.35) ($w-4.5) ($h*0.65) 'm'; Seg $g $cx ($h*0.4) $cx ($h*0.6) 0.9 'a'; Seg $g ($cx-1.5) $cy ($cx+1.5) $cy 0.9 'a' }
    'chip'    { Box $g 3 3 ($w-4) ($h-4) 'g'; Box $g 5 5 ($w-6) ($h-6) 'm'; foreach ($p in @(3,5,($w-6),($w-4))) { Px $g $p 2 'steel'; Px $g $p ($h-3) 'steel'; Px $g 2 $p 'steel'; Px $g ($w-3) $p 'steel' }; Px $g $cx $cy 'a' }
    'circuit' { Box $g 1.5 2 ($w-2.5) ($h-3) 'm'; foreach ($p in @(@(3,4),@(7,4),@(3,9),@(9,9))) { Seg $g $p[0] $p[1] ($p[0]+3) $p[1] 0.7 'a' }; Box $g ($cx-1.5) ($cy-1.5) ($cx+1.5) ($cy+1.5) 'dark'; Poly $g @(($w-3),($h-3),($w-6),($h-3),($w-3),($h-6)) '' ; Px $g 4 ($h-5) 'steel' }   # the board in the main tone: in 'g', the darkest, its rim came out lighter than its middle
    'chassis' { Ellipse $g $cx ($cy+1) ($w*0.42) ($h*0.26) 'm'; Seg $g 2 ($cy-3) ($w-3) ($cy-3) 0.9 'steel'; Seg $g ($cx-4) ($cy-3) ($cx-4) ($cy-1) 0.9 'dark'; Seg $g ($cx+4) ($cy-3) ($cx+4) ($cy-1) 0.9 'dark'; Px $g ($cx+2) ($cy+1) 'a'; Box $g ($cx-3) ($cy+3.5) ($cx+3) ($cy+4.5) 'dark' }
    'fragment'{ Poly $g @(($cx-1),1.5,($w-2),($cy-2),($cx+2),($h-2),2,($cy+2)) 'm'; Poly $g @($cx,4,($w-5),($cy-1),($cx+1),($h-5),4.5,($cy+1)) 'light'; Px $g $cx $cy 'a' }
    'crystal' { Poly $g @($cx,1,($cx+4),($h*0.4),($cx+2.5),($h-1.5),($cx-2.5),($h-1.5),($cx-4),($h*0.4)) 'm'; Poly $g @($cx,4,($cx+1.8),($h*0.42),$cx,($h*0.8),($cx-1.8),($h*0.42)) 'light'; Px $g $cx ($h*0.5) 'a' }
    'plasma'  { Ellipse $g $cx $cy ($w*0.4) ($h*0.4) 'g'; Ellipse $g $cx $cy ($w*0.28) ($h*0.28) 'm'; Ellipse $g $cx $cy ($w*0.14) ($h*0.14) 'a'; foreach ($a in 0,90,180,270) { $r=[Math]::PI*$a/180; Px $g ($cx+$w*0.44*[Math]::Cos($r)) ($cy+$h*0.44*[Math]::Sin($r)) 'steel' } }
    'ringcore'{ Ellipse $g $cx $cy ($w*0.42) ($h*0.42) 'steel'; Ellipse $g $cx $cy ($w*0.3) ($h*0.3) 'g'; Ellipse $g $cx $cy ($w*0.2) ($h*0.2) 'a'; Box $g ($cx-3) ($h-2.5) ($cx+3) ($h-1) 'steel'; Px $g ($cx-$w*0.12) ($cy-$h*0.12) 'white' }
    'servo'   { Box $g 2 ($cy-3) ($w-3) ($cy+3) 'g'; Ellipse $g ($cx-2) $cy 3 3 'steel'; Px $g ($cx-2) $cy 'dark'; Box $g ($cx+2) ($cy-1.5) ($w-3) ($cy+1.5) 'm'; Px $g ($w-3.5) $cy 'a' }
    'alloy'   { Poly $g @(3,3,12,3,14,6,5,6) 'light'; Poly $g @(1,6,10,6,10,11,1,11) 'm'; Poly $g @(10,6,14,6,14,11,10,11) 'g'; Px $g 6 8 'a'; Px $g 8 9 'a' }
  }
}
function Shp-SoulGem($g,$n,$w,$h){
  $cx=$w/2; $cy=$h/2
  Poly $g @($cx,1,($w-2),($h*0.4),$cx,($h-1.5),2,($h*0.4)) 'm'
  Poly $g @($cx,3.5,($w-4.5),($h*0.42),$cx,($h-4),4.5,($h*0.42)) 'light'
  Poly $g @($cx,6,($cx+2),($h*0.45),$cx,($h-6.5),($cx-2),($h*0.45)) 'a'
  Px $g ($cx-2.5) ($h*0.32) 'white'
  if ($n -match 'Ascension') { Poly $g @($cx,0,($cx+2.5),2.5,($cx-2.5),2.5) 'a'; Px $g 1 ($h*0.4) 'a'; Px $g ($w-2) ($h*0.4) 'a' }   # the side glints on the gem's widest row, touching it (they floated)
  if ($n -match 'Reforge') { Box $g ($w-5) ($h-5) ($w-1.5) ($h-3) 'steel'; Seg $g ($w-3.5) ($h-3) ($w-3.5) ($h-1) 1 'wood' }
  if ($n -match 'Empty') { Seg $g ($cx-2.5) ($cy-2.5) ($cx+2.5) ($cy+2.5) 0.8 'dark'; Seg $g ($cx+2.5) ($cy-2.5) ($cx-2.5) ($cy+2.5) 0.8 'dark' }
}
function Shp-Wisp($g,$n,$w,$h){
  $cx=$w/2
  Poly $g @(($cx-3.5),($h*0.5),$cx,1,($cx+3.5),($h*0.5)) 'm'; Ellipse $g $cx ($h*0.62) ($w*0.32) ($h*0.28) 'm'
  Ellipse $g $cx ($h*0.66) ($w*0.16) ($h*0.14) 'light'
  if ($n -match 'Eye') { Ellipse $g $cx ($h*0.6) 2.6 2.6 'white'; Ellipse $g ($cx+0.6) ($h*0.6) 1.2 1.2 'a' }
  elseif ($n -match 'Slime') { Ellipse $g $cx ($h*0.66) ($w*0.24) ($h*0.16) 'a'; Px $g ($cx-1.5) ($h*0.62) 'dark'; Px $g ($cx+1.5) ($h*0.62) 'dark' }
  elseif ($n -match 'Zombie') { Px $g ($cx-1.5) ($h*0.58) 'dark'; Px $g ($cx+1.5) ($h*0.58) 'dark'; Seg $g ($cx-1.5) ($h*0.72) ($cx+1.5) ($h*0.72) 0.7 'dark' }
  else { Px $g ($cx-1.5) ($h*0.58) 'dark'; Px $g ($cx+1.5) ($h*0.58) 'dark' }
}
function Shp-SoulCore($g,$n,$w,$h){
  $cx=$w/2; $cy=$h*0.46
  Box $g ($cx-4) ($h-3) ($cx+4) ($h-1.5) 'steel'; Box $g ($cx-2) ($h-5) ($cx+2) ($h-3) 'steel'
  Ellipse $g $cx $cy ($w*0.42) ($w*0.42) 'g'; Ellipse $g $cx $cy ($w*0.32) ($w*0.32) 'dark'; Ellipse $g $cx $cy ($w*0.22) ($w*0.22) 'm'; Ellipse $g $cx $cy ($w*0.1) ($w*0.1) 'a'
  foreach ($a in 0,90,180,270) { $r=[Math]::PI*$a/180; Px $g ($cx+$w*0.42*[Math]::Cos($r)) ($cy+$w*0.42*[Math]::Sin($r)) 'a' }
  Px $g ($cx-$w*0.14) ($cy-$w*0.14) 'white'
}

# ============================== the roster: shape by base class and name ==============================
function ShapeFor($name,$base,$folder){
  $n=$name
  switch -regex ($folder) {
    'Ranger' {
      # Since 2026-12-12 every firearm is gen_guns.ps1's (D-060) and skipped above; what follows only
      # draws a NEW gun until it gets its own design there. The Gunslinger's (2026-10-07) were drawn
      # one by one (Shp-GunslingerGun); a gun not in that table is drawn by its FAMILY -- how it reads
      # the weak points, GunnerGun.Family, read from the source -- not by its name.
      if ($base -eq 'GunnerGun' -and $GunslingerGunSizes.ContainsKey($n)) { $sz = $GunslingerGunSizes[$n]; return @{ s='gsgun'; w=$sz[0]; h=$sz[1] } }
      if ($base -eq 'GunnerGun' -and $script:gunFamily) {
        switch ($script:gunFamily) {
          'Pistol'  { return @{ s='gun'; k='pistol'; w=13; h=9 } }
          'Rifle'   { return @{ s='gun'; k='rifle'; w=22; h=9 } }
          'Shotgun' { return @{ s='gun'; k='shotgun'; w=22; h=9 } }
          default   { if ($n -match 'Minigun|Barrage') { return @{ s='gun'; k='minigun'; w=22; h=12 } } else { return @{ s='gun'; k='smg'; w=16; h=10 } } }
        }
      }
      # Since 2026-12-12 every bow is gen_bows.ps1's (D-060) and skipped above; this only draws a NEW one.
      if ($base -eq 'ArcherBow' -or $n -match 'Bow$|Longbow|Recurve|Horizon|Hunter$|Stinger|Frostpiercer|Whisper|Branch|Judgement') { return @{ s='bow'; w=10; h=18 } }
      if ($base -eq 'EnergyWeapon' -or $n -match 'Beam|Laser|Photon|Plasma|Pulse|Ion|Fusion|Quantum|Tesla|Arc|Nova|Antimatter|Neutron|Singularity|Coil|Spark|Electromagnetic|Reactor|Railgun|Stellar|Celestial') {
        if ($n -match 'Railgun|Rail') { return @{ s='gun'; k='railgun'; w=24; h=9 } }
        if ($n -match 'Cannon|Launcher') { return @{ s='gun'; k='cannon'; w=22; h=12 } }
        if ($n -match 'Pistol|Blaster|Sidearm') { return @{ s='gun'; k='energy'; w=14; h=9 } }
        return @{ s='gun'; k='energy'; w=20; h=10 }
      }
      if ($n -match 'Minigun|Autogun|Barrage|Autoloader') { return @{ s='gun'; k='minigun'; w=22; h=12 } }
      if ($n -match 'Shotgun|Sweeper|Shredder|Ripper') { return @{ s='gun'; k='shotgun'; w=22; h=9 } }
      if ($n -match 'SMG|Chatterbox|Rattler|Derringer') { return @{ s='gun'; k='smg'; w=16; h=10 } }
      if ($n -match 'Pistol|Derringer|Sidearm') { return @{ s='gun'; k='pistol'; w=13; h=9 } }
      if ($n -match 'Cannon|Launcher') { return @{ s='gun'; k='cannon'; w=22; h=12 } }
      return @{ s='gun'; k='rifle'; w=22; h=9 }
    }
    'Summoner' {
      # Since 2026-12-12 every Summoner weapon (whips, grimoires, drone kits, standards, totems, the
      # Whistle) is gen_summon_items.ps1's (D-060) and skipped above; this only draws a NEW one.
      if ($base -eq 'SummonerWhip' -or $n -match 'Lash|Whip') { return @{ s='whip'; w=20; h=20 } }
      if ($base -eq 'SpecializedGrimoire' -or $n -match 'Grimoire|Book') { return @{ s='book'; w=12; h=14 } }
      if ($n -match 'Whistle') { return @{ s='whistle'; w=16; h=12 } }   # the Tamer's Whistle (D-053)
      if ($base -eq 'BeastStaff') { return @{ s='totem'; w=10; h=20 } }
      if ($base -eq 'LegionStaff') { return @{ s='banner'; w=12; h=20 } }
      if ($base -eq 'DroneKit') { return @{ s='dronekit'; w=14; h=12 } }
      return @{ s='totem'; w=10; h=20 }
    }
    'Magic' {
      # Since 2026-12-12 every magic weapon is gen_magic.ps1's (D-060) and skipped above; this only
      # draws a NEW one.
      if ($n -match 'Tome|Codex|Book|Grimoire|Necronomicon') { return @{ s='book'; w=12; h=14 } }
      if ($n -match 'Orb') { return @{ s='staff'; k='orb'; w=12; h=14 } }
      if ($n -match 'Wand') { return @{ s='staff'; k='wand'; w=12; h=12 } }
      if ($n -match 'Rod|Spark') { return @{ s='staff'; k='rod'; w=13; h=14 } }
      if ($n -match 'Scepter|Sceptre') { return @{ s='staff'; k='sceptre'; w=14; h=16 } }
      return @{ s='staff'; k='staff'; w=14; h=20 }
    }
    'Fighter' {
      # Since 2026-12-12 every fist is gen_fists.ps1's (D-060) and skipped above; this only draws a
      # NEW one. (The punches, <Fist>_Punch.png, are gen_punches.ps1's.)
      return @{ s='gauntlet'; w=13; h=13 }
    }
    'Guardian' {
      # Since 2026-12-12 every shield is gen_shields.ps1's (D-060: the same thirteen silhouettes, at
      # vanilla's size, animated) and skipped above; this only draws a NEW one.
      return @{ s='shield'; w=12; h=15 }
    }
    'Promotion' {
      if ($GunslingerGunSizes.ContainsKey($n)) { $sz = $GunslingerGunSizes[$n]; return @{ s='gsgun'; w=$sz[0]; h=$sz[1] } }
      if ($n -match 'Yoyo') { return @{ s='yoyo'; w=10; h=10 } }
      if ($n -match 'Cleaver') { return @{ s='cleaver'; w=16; h=16 } }
      if ($n -match 'Mace') { return @{ s='mace'; w=16; h=16 } }
      if ($n -match 'Tome|Grimoire') { return @{ s='book'; w=12; h=14 } }
      if ($n -match 'Focus') { return @{ s='staff'; k='orb'; w=12; h=14 } }
      if ($n -match 'Crossbow') { return @{ s='crossbow'; w=22; h=12 } }   # 18 was 62 % of a repeater's length (2026-12-05)
      if ($n -match 'bow$|Longbow') { return @{ s='bow'; w=10; h=20 } }
      if ($n -match 'Pistol') { return @{ s='gun'; k='pistol'; w=13; h=9 } }
      if ($n -match 'Sidearm') { return @{ s='gun'; k='energy'; w=14; h=9 } }
      return @{ s='gauntlet'; w=13; h=13 }
    }
    'Accessories' {
      # Since 2026-12-13 the accessories move to gen_accessories.ps1 family by family (D-063: each
      # its own object, animated) and are skipped above; this still draws the families not yet
      # redrawn, the closed subclasses' pieces (D-061) and any NEW one.
      $k = 'medal'
      if ($n -match 'Charm|Talisman|Sigil|Seal|Pact|Conduit|Attunement') { $k='pendant' }
      elseif ($n -match 'Band|Ring|Rhythm') { $k='ring' }
      elseif ($n -match 'Collar') { $k='collar' }
      elseif ($n -match 'Wraps|Breaker') { $k='wraps' }
      elseif ($n -match 'FalconEye') { $k='falconeye' }          # the hunt's eye: a falcon's head, its dark eye ringed in gold (all four of the family were the Lens's magnifier)
      elseif ($n -match 'SteadyNerve') { $k='bracer' }           # the steady arm: an archer's leather bracer, strapped, a gold boss
      elseif ($n -match 'HuntmastersScope') { $k='scope' }       # the Eye and the Nerve mounted in one brass spyglass
      elseif ($n -match 'HuntCovenant') { $k='hawkseal' }        # the hunt's covenant: a gold seal round a hawk's eye, three feathers hanging
      elseif ($n -match 'QuickdrawHolster') { $k='bracer' }      # the Rig and the Regulator stitched into one leather holster, a brass buckle
      elseif ($n -match 'DuelCovenant') { $k='medal' }           # the duel's covenant: the star of the law struck in gold on crimson
      elseif ($n -match 'ArcCondenser') { $k='condenser' }       # the Heat Sink and the Plating wound into one capacitor: a steel can, copper coil, an arc between its terminals
      elseif ($n -match 'ReactorCovenant') { $k='reactorseal' }  # the reactor's covenant: a gold seal round a burning core in a vented housing
      elseif ($n -match 'OverclockGovernor') { $k='horn' }      # the Herald's Horn (the class kept its old name): a brass horn, the herald's blue pennant hanging from it
      elseif ($n -match 'WarlordsBanner') { $k='warbanner' }    # the Standard and the Horn borne as one: a crossbar banner, swallowtailed, two swords crossed on it
      elseif ($n -match 'HostCovenant') { $k='hostseal' }       # the host's covenant: a gold seal ringed with rays of light round a crown on ivory
      elseif ($n -match 'WildheartMantle') { $k='pelt' }        # the Collar and the Totem worn as one: a wolf's pelt over the shoulders, the Fang its clasp
      elseif ($n -match 'WildCovenant') { $k='wildseal' }       # the pack's covenant: a gold seal, three claw marks torn across green, three fangs hanging
      elseif ($n -match 'AssemblyCore') { $k='dronecore' }      # the Capacitor and the Plating built into one: a core lit green, four drone arms with their rotors
      elseif ($n -match 'MachineCovenant') { $k='machineseal' } # the machine's covenant: a gold seal cut as a cog, the core lit at its hub
      elseif ($n -match 'Lens|Eye|Sight|Nerve') { $k='lens' }
      elseif ($n -match 'Wardstone') { $k='prism' }      # the Core and the Ward set into one cut stone, not a third plate
      elseif ($n -match 'Plating|Bulwark|Aegis|Ward') { $k='plate' }
      elseif ($n -match 'Rig|Array|Damper|Governor|Regulator|Bank|Capacitor|HeatSink|Sink') { $k='gadget' }
      elseif ($n -match 'Totem|Convergence') { $k='totem' }
      elseif ($n -match 'Standard') { $k='standard' }
      elseif ($n -match 'Crown') { $k='crown' }
      elseif ($n -match 'Chalice') { $k='chalice' }
      elseif ($n -match 'Reliquary') { $k='jar' }        # the Sigil and the Chalice, sealed in one casket
      elseif ($n -match 'IronCovenant') { $k='plate' }      # the Fighter's covenant is an iron seal, not a pendant (a pendant read as the Weak Curse)
      elseif ($n -match 'AdamantCovenant') { $k='medal' }   # the Escudero's covenant is a medal struck from the wall: the family is all plates, so the seal is not one
      elseif ($n -match 'InfinityLoop') { $k='prism' }      # the Ring and the Core closed into one cut stone, the well crystallised (the Wardstone's rule)
      elseif ($n -match 'BoundlessCovenant') { $k='jar' }   # the Mage's covenant is the well itself sealed in glass (the crown is fixed gold, and the Summoner's)
      elseif ($n -match 'Ruinstone') { $k='prism' }       # the Seal and the Heart set into one cut stone (the Wardstone's and the Loop's rule)
      elseif ($n -match 'RuinCovenant') { $k='core' }     # the curse's covenant is a black sun: the whole family bound round the Grimoire's heart
      elseif ($n -match 'PrimordialCovenant') { $k='pentacle' }   # the element covenant is a gold ring set with the five at the points of a star, bound round the Grimoire's white heart
      elseif ($n -match 'ElementalNexus') { $k='nexus' }   # the Prism and the Convergence set into one cut crystal that holds all five, in bands
      elseif ($n -match 'ElementalPrism') { $k='fiveprism' }   # a prism splitting a white beam into the five elements (it was a plain grey prism)
      elseif ($n -match 'Covenant') { $k='pendant' }     # the whole family sworn on one seal
      elseif ($n -match 'Heart') { $k='heart' }
      elseif ($n -match 'Grimoire') { $k='book' }
      elseif ($n -match 'Prism') { $k='prism' }
      elseif ($n -match 'Phylactery') { $k='jar' }
      elseif ($n -match 'Fang') { $k='fang' }
      elseif ($n -match 'Core|Soul') { $k='core' }
      elseif ($n -match 'Curse') { $k='pendant' }
      return @{ s='acc'; k=$k; w=14; h=16 }
    }
    'Consumables' {
      if ($n -match 'Module') { return @{ s='mat'; k='chip'; w=14; h=14 } }   # the Prototype Learning Module: a chip, not a bottle
      if ($n -match 'Feast') { return @{ s='potion'; k='feast'; w=16; h=12 } }
      if ($n -match 'Tonic') { return @{ s='potion'; k='tonic'; w=10; h=14 } }
      if ($n -match 'Draught') { return @{ s='potion'; k='draught'; w=9; h=14 } }
      return @{ s='potion'; k='brew'; w=10; h=13 }
    }
    'Materials' {
      if ($n -match 'Battery') { return @{ s='mat'; k='battery'; w=10; h=14 } }
      if ($n -match 'Chip') { return @{ s='mat'; k='chip'; w=14; h=14 } }
      if ($n -match 'Circuit') { return @{ s='mat'; k='circuit'; w=14; h=13 } }
      if ($n -match 'Chassis') { return @{ s='mat'; k='chassis'; w=15; h=12 } }
      if ($n -match 'Fragment') { return @{ s='mat'; k='fragment'; w=12; h=14 } }
      if ($n -match 'Crystal') { return @{ s='mat'; k='crystal'; w=11; h=15 } }
      if ($n -match 'Plasma') { return @{ s='mat'; k='plasma'; w=13; h=13 } }
      if ($n -match 'Prototype') { return @{ s='mat'; k='ringcore'; w=14; h=16 } }
      if ($n -match 'Servo') { return @{ s='mat'; k='servo'; w=14; h=10 } }
      return @{ s='mat'; k='alloy'; w=15; h=12 }
    }
    'Souls' {
      if ($base -eq 'EnemySoul') { return @{ s='wisp'; w=12; h=15 } }
      return @{ s='soulgem'; w=12; h=16 }
    }
    'Bosses' { return @{ s='soulcore'; w=14; h=17 } }
  }
  return @{ s='medal'; w=14; h=16 }
}
function Draw-Shape($g,$spec,$n){
  $w=$spec.w; $h=$spec.h
  switch ($spec.s) {
    'bow'      { Shp-Bow $g $n $w $h }
    'crossbow' { Shp-Crossbow $g $n $w $h }
    'gun'      { Shp-Gun $g $n $w $h $spec.k }
    'gsgun'    { Shp-GunslingerGun $g $n $w $h }
    'whip'     { Shp-WhipCoil $g $n $w $h }
    'book'     { Shp-Book $g $n $w $h }
    'totem'    { Shp-Totem $g $n $w $h }
    'whistle'  { Shp-Whistle $g $n $w $h }
    'banner'   { Shp-Banner $g $n $w $h }
    'dronekit' { Shp-DroneKit $g $n $w $h }
    'staff'    { Shp-Staff $g $n $w $h $spec.k }
    'gauntlet' { Shp-Gauntlet $g $n $w $h }
    'shield'   { Shp-Shield $g $n $w $h }
    'mace'     { Shp-Mace $g $n $w $h }
    'cleaver'  { Shp-Cleaver $g $n $w $h }
    'yoyo'     { Shp-Yoyo $g $n $w $h }
    'acc'      { Shp-Accessory $g $n $w $h $spec.k }
    'potion'   { Shp-Potion $g $n $w $h $spec.k }
    'mat'      { Shp-Material $g $n $w $h $spec.k }
    'soulgem'  { Shp-SoulGem $g $n $w $h }
    'wisp'     { Shp-Wisp $g $n $w $h }
    'soulcore' { Shp-SoulCore $g $n $w $h }
    default    { Shp-Accessory $g $n $w $h 'medal' }
  }
}

# potion liquids: the same colours as the buff icons
$liquids = @{ WarriorsBrew='C83030'; ArcanistsBrew='6A50E0'; HuntersBrew='3E9A3A'; PackleadersBrew='D08A28'; BattleTonic='E0A020'; GrandBattleTonic='F0C040'; WardingTonic='4A7AB0'; CoolantDraught='40C8E8'; AdrenalineDraught='FF5A3A'; FocusDraught='30B0A0'; WarcryDraught='C04020'; BloodlustDraught='8A1020'; OverdriveDraught='3A7AFF'; EternalFeast='A85030' }
# souls: the class colours
$soulColours = @{ WarriorSoul=@('B01E2D','FF6A72','3A0808'); RangerSoul=@('3E9A3A','C9E08A','1A3A18'); MageSoul=@('4A50C8','C0C0FF','1E2060'); SummonerSoul=@('D08A28','F0E0C0','5A3A10'); EmptySoul=@('9A9AA4','E0E0E8','4A4A54'); DemonEyeSoul=@('C03040','FF8090','40080E'); EyeOfCthulhuSoul=@('C03040','FFFFFF','40080E'); KingSlimeSoul=@('4080E0','B0D8FF','183060'); ZombieSoul=@('6E8A5A','C0F090','2A3A20'); SoulAscension=@('F0A040','FFF0C0','7A4010'); SoulReforge=@('A060E0','F0E0FF','48207A') }

$skip = @('SubclassLockedItem','SubclassLockHelper','EterniaAccessory','ClassSoulItem','EnemySoul','EterniaConsumable','TechMaterial','DroneComponent','ArcherBow','EnergyWeapon','GunnerGun','IEnergyWeapon','BeastStaff','DroneKit','LegionStaff','SpecializedGrimoire','SummonerWhip','CurseWeapon','ElementalStaff','BloodletterBlade','BeastWhip','FusionWhip','TechWhip')
# The weapons with their own design (D-060) belong to the generators that dot-source the weapon kit
# (gen_swords.ps1, gen_guns.ps1...): every @{ n='Name' ... } they list is theirs, not drawn here.
foreach ($kitGen in (Get-ChildItem $PSScriptRoot -Filter 'gen_*.ps1')) {
  $kitSrc = Get-Content -Raw $kitGen.FullName
  if ($kitSrc -match '(?m)^\s*\.\s+.*weapon-kit\.ps1') { foreach ($m in [regex]::Matches($kitSrc, "@\{\s*n='(\w+)'")) { $skip += $m.Groups[1].Value } }
}
# The weapons redrawn one by one with codixel (D-069) are gen_weapons.js's: every sprite a design in
# tools/weapons writes.
foreach ($js in (Get-ChildItem (Join-Path $PSScriptRoot 'weapons') -Filter *.js)) { foreach ($m in [regex]::Matches((Get-Content -Raw $js.FullName), 'path:\s*"[^"]*/(\w+)"')) { $skip += $m.Groups[1].Value } }
$folders = @('Weapons\Ranger','Weapons\Summoner','Weapons\Magic','Weapons\Fighter','Weapons\Guardian','Weapons\Promotion','Accessories','Accessories\Curses','Consumables','Materials','Souls','Bosses')

$made=@(); $signatures=@{}; $count=0
foreach ($folder in $folders) {
  $dir = Join-Path $items $folder
  foreach ($f in (Get-ChildItem $dir -Filter *.cs | Sort-Object Name)) {
    $n = $f.BaseName
    if ($skip -contains $n) { continue }
    $src = Get-Content -Raw $f.FullName
    if ($src -match "abstract class $n\b" -or $src -match "interface $n\b" -or $src -match "static class $n\b") { continue }
    if ($folder -eq 'Materials' -and $n -match 'Bar$|^(SoulAlloy|EnergyCrystal|EnergeticFragment)$') { continue }    # gen_ores.js's (D-082)
    $base = if ($src -match "class $n\s*:\s*(\w+)") { $Matches[1] } else { 'ModItem' }
    $script:gunFamily = if ($base -eq 'GunnerGun' -and $src -match 'Family => GunFamily\.(\w+);') { $Matches[1] } else { $null }
    $classHint = if ($folder -match 'Ranger') { 'Ranger' } elseif ($folder -match 'Summoner') { 'Summoner' } elseif ($folder -match 'Magic') { 'Magic' } elseif ($folder -match 'Fighter') { 'Fighter' } elseif ($folder -match 'Guardian') { 'Guardian' } elseif ($base -match '^(Warrior|Ranger|Mage|Summoner)Accessory') { $Matches[1] } else { 'Other' }
    $spec = ShapeFor $n $base $folder.Split('\')[-1].Replace('Curses','Accessories')
    $mat = if ($soulColours.ContainsKey($n)) { $soulColours[$n] } else { MaterialOf $n $classHint }
    $turn = 0
    while ($true) {
      $pal = PalFor $mat $turn
      if ($liquids.ContainsKey($n)) { $pal['lq'] = (Tone $liquids[$n] 0.28 0.3) }
      $g = NewGrid $spec.w $spec.h
      Draw-Shape $g $spec $n
      $noRim = @('white','string','a','e0','e1','e2','e3')
      $bmp = Finish $g $pal $pal.dark $noRim
      # signature of the rendered pixels; a duplicate turns the accent and draws again
      $sb = New-Object System.Text.StringBuilder
      for ($y=0;$y -lt $bmp.Height;$y+=2){ for ($x=0;$x -lt $bmp.Width;$x+=2){ [void]$sb.Append($bmp.GetPixel($x,$y).ToArgb()) } }
      $sig = $sb.ToString()
      if (-not $signatures.ContainsKey($sig)) { $signatures[$sig] = $n; break }
      $bmp.Dispose(); $turn++
      if ($turn -gt 6) { throw "$n cannot be made distinct from $($signatures[$sig])" }
    }
    SavePng $bmp (Join-Path $dir ($n + ".png"))
    $made += @{N=$n;B=$bmp;F=1}; $count++
  }
}
Montage $made (Join-Path $env:TEMP "eternia_items_preview.png") 3 12
Write-Host ("{0} item icons (preview: {1}\eternia_items_preview.png)" -f $count,$env:TEMP)
