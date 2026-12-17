$ErrorActionPreference = "Stop"

# tools/gen_guns.ps1 -- every firearm, one by one (D-060): the Gunslinger's 15 and his Training
# Pistol, the Ranger's 9 lab prototypes, the Energy Gunner's 21 and his Energy Sidearm.
#
# Until 2026-12-11 gen_items.ps1 drew them: the Gunslinger's guns one by one but flat, and the 30
# energy and prototype guns from four templates (pistol, rifle, cannon, rail) recoloured -- the
# Laser, Ion and Quantum Rifles were one drawing. Now each gun is drawn from its name and what it
# does, and moves (4 frames, stacked; Content/Systems/WeaponAnimationSystem.cs):
#   the Rattler's tail shakes, the Chatterbox's jaw chatters, the Autoloader's drum turns, the
#   Storm Minigun crackles, a black hole turns in the Singularity Barrage; the Coil Pistol's coils
#   carry current in turn, the Railgun Prototype charges between its open rails; the Pulse
#   Accelerator's light runs ring to ring, ever closer; a star falls through the Celestial Beam's
#   halo...
#
# Side view, muzzle right, light from the top left. Each gun is built in MATERIALS from boxes,
# lines and discs (weapon-kit.ps1: WB, WP, WL, WC); WShade lights the top of every part and
# shades its bottom; a '!key' is a fixed tone (a glow, a glint). Sizes sit on vanilla's 1.4.4.9
# guns (texture px: Flintlock 36x22, Minishark 56x20, Megashark 70x28, S.D.M.G. 66x32,
# Electrosphere Launcher 74x32): a frame is (W+2)*2 x (H+2)*2.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_guns.ps1
#   ($env:ETERNIA_ONLY = 'ScrapPistol,LaserRifle' draws just those)

. (Join-Path $PSScriptRoot "weapon-kit.ps1")
$repoRoot = Split-Path -Parent $PSScriptRoot
$ranger = Join-Path $repoRoot "Content\Items\Weapons\Ranger"
$promo  = Join-Path $repoRoot "Content\Items\Weapons\Promotion"
$guns = @()

# ======================================= THE GUNSLINGER =======================================

# A pipe for a barrel lashed with copper wire to an iron block, a plank for a grip, a bolt for a
# hammer, two nails. The loose end of the wire sways.
$guns += @{ n='ScrapPistol'; W=20; H=11; t=10; dark='16141A'; glow=@()
  pal=@{ i='7C8088'; p='8E9298'; n='62646A'; q='74787E'; r='B06A3A'; w='8C5A34'; k='4A4C54'; nail='D0CCC0'; trig='24242A'; wire='8A4A2A' }
  d={ param($g,$f)
    WB $g 1 0 2 1 'n'; WB $g 1 2 6 4 'i'; WB $g 7 2 17 3 'p'; WB $g 18 1 19 4 'q'
    WB $g 8 1 8 4 'r'; WB $g 12 1 12 4 'r'
    WB $g 2 5 5 6 'w'; WB $g 1 7 4 8 'w'; WB $g 0 9 3 9 'w'; WB $g 0 10 3 10 'n'
    WP $g 3 6 '!nail'; WP $g 2 8 '!nail'
    WP $g 6 5 '!trig'; WP $g 7 5 'k'; WP $g 7 6 'k'; WB $g 5 7 7 7 'k'
    foreach ($p in @(@(@(12,5),@(12,6)), @(@(12,5),@(13,6)), @(@(12,5),@(12,6),@(12,7)), @(@(12,5),@(11,6)))[$f]) { WP $g $p[0] $p[1] '!wire' } } }

# Nickel over-and-under barrels on a gold frame, a pearl bird's-head grip, a spur trigger. A glint
# runs one barrel, then the other.
$guns += @{ n='TwinDerringer'; W=17; H=11; t=7; dark='181820'; glow=@('shine')
  pal=@{ b='C8963A'; f='B88A34'; n='B8BEC8'; crown='E4E8EE'; seam='3A3C48'; p='E0D4E2'; pL='FFFFFF'; pD='9C8CB0'; pin='F2D27A'; spur='D8A848'; shine='FFFFFF' }
  d={ param($g,$f)
    WB $g 4 0 5 0 'b'; WB $g 3 1 4 1 'b'; WB $g 2 2 4 5 'f'
    WB $g 5 1 15 2 'n'; WB $g 16 1 16 2 '!crown'; WB $g 5 3 16 3 '!seam'; WB $g 5 4 15 5 'n'; WB $g 16 4 16 5 '!crown'
    WP $g 3 4 '!pin'
    WB $g 2 6 4 6 'p'; WB $g 1 7 4 7 'p'; WB $g 1 8 3 8 'p'; WB $g 1 9 2 9 'p'; WB $g 0 9 0 10 'b'; WP $g 1 10 'b'
    WP $g 5 6 '!spur'
    WP $g (6 + 3 * $f) 1 '!shine'; WP $g (6 + 3 * (($f + 2) % 4)) 4 '!shine' } }

# A rattlesnake made an SMG: a scaled body, a skeleton stock, the head for a muzzle with a green
# eye and two fangs, the magazine a rattle. The rattle shakes; venom gathers on a fang and falls.
$guns += @{ n='RattlerSMG'; W=23; H=12; t=8; dark='141410'; glow=@('eye','venom')
  pal=@{ w='4A4A40'; b='8A7A4A'; scl='5A4A2E'; m='7A7E86'; h='9A8854'; eye='D8F040'; fang='F4F0E0'; g='4E3A2A'; trig='22221E'; k='3E3E38'; a='E0D2B0'; c='B0A07E'; venom='9CE040' }
  d={ param($g,$f)
    WB $g 0 2 0 5 'w'; WB $g 1 2 4 2 'w'; WB $g 1 5 4 5 'w'
    WB $g 5 1 14 5 'b'; foreach ($p in @(@(7,2),@(9,3),@(11,2),@(13,3),@(7,4),@(11,4))) { WP $g $p[0] $p[1] '!scl' }
    WB $g 15 2 18 3 'm'; WB $g 18 1 21 4 'h'; WB $g 22 2 22 3 'h'; WP $g 20 2 '!eye'; WP $g 19 5 '!fang'; WP $g 21 5 '!fang'
    WB $g 6 6 8 7 'g'; WB $g 5 8 7 9 'g'; WB $g 5 10 7 10 'g'
    WP $g 9 6 '!trig'; WP $g 10 6 'k'; WB $g 9 7 10 7 'k'
    WB $g 11 6 13 6 'a'; WB $g 11 7 13 7 'c'; WB $g 11 8 13 8 'a'; WB $g 11 9 13 9 'c'
    $o = @(0,1,0,-1)[$f]; WB $g (12 + $o) 10 (14 + $o) 10 'a'; WB $g (13 + $o) 11 (14 + $o) 11 'c'
    $v = @($null, @(21,6), @(21,7), @(21,9))[$f]; if ($v) { WP $g $v[0] $v[1] '!venom' } } }

# A sawn-off scattergun of engraved gold whose muzzle is a jaw with teeth -- and it chatters.
$guns += @{ n='Chatterbox'; W=22; H=12; t=6; dark='1A1208'; glow=@()
  pal=@{ w='6A3E24'; b='D0A040'; eng='8A6020'; m='4A5068'; r='C8963A'; j='C89238'; maw='4A1018'; tooth='F8F0DC'; trig='22201E'; k='3A3430' }
  d={ param($g,$f)
    WB $g 2 4 4 6 'w'; WB $g 1 7 4 8 'w'; WB $g 0 9 3 10 'w'
    WB $g 5 2 10 6 'b'; foreach ($p in @(@(7,4),@(8,3),@(8,5),@(6,3))) { WP $g $p[0] $p[1] '!eng' }
    WB $g 11 2 17 3 'm'; WB $g 11 4 17 4 'r'; WB $g 11 5 17 6 'm'
    WP $g 6 7 '!trig'; WP $g 7 7 'k'; WB $g 5 8 7 8 'k'
    $o1 = @(0,1,1,0)[$f]; $o2 = @(0,0,1,1)[$f]
    WB $g 18 (4 - $o1) 20 (4 + $o2) '!maw'
    WB $g 18 (1 - $o1) 21 (3 - $o1) 'j'; WP $g 19 (3 - $o1) '!tooth'; WP $g 21 (3 - $o1) '!tooth'
    WB $g 18 (5 + $o2) 21 (7 + $o2) 'j'; WP $g 20 (5 + $o2) '!tooth' } }

# An adamantite auto-shotgun fed from a drum of shells under its belly; the drum turns, one shell
# coming round to the chamber at a time.
$guns += @{ n='Autoloader'; W=26; H=12; t=7; dark='140A0E'; glow=@('shell')
  pal=@{ d='6A2028'; k='2A1E22'; a='A8303A'; m='6E7280'; t='5A5E6A'; q='4A4E5A'; port='1A1A22'; u='8A8E9C'; slot='2A2830'; shell='E8B040'; shellD='8A4A28'; hub='E0E0E8'; g='5A2E2A'; trig='1E1A1E' }
  d={ param($g,$f)
    WB $g 0 2 0 6 'k'; WB $g 1 2 6 5 'd'; WB $g 1 6 2 6 'd'
    WB $g 7 1 15 5 'a'; WB $g 16 2 22 3 'm'; WB $g 16 4 21 4 't'; WB $g 23 1 25 4 'q'; WP $g 24 2 '!port'; WP $g 24 3 '!port'
    # The drum: a bright steel disc forward of the grip, its four shell slots round a hub.
    WC $g 13.5 8.5 0 2.9 'u'; WP $g 13 8 '!hub'
    $pos = @(@(13,6),@(15,8),@(13,10),@(11,8)); for ($i=0;$i -lt 4;$i++){ WP $g $pos[$i][0] $pos[$i][1] $(if ($i -eq $f) { '!shell' } else { '!shellD' }) }
    WB $g 5 6 7 6 'g'; WB $g 4 7 6 8 'g'; WB $g 3 9 5 10 'g'; WP $g 8 6 '!trig'; WP $g 9 6 'k'; WB $g 8 7 9 7 'k' } }

# A heavy mythril revolver with a long ribbed barrel and a lens sight on top: weak points look
# bigger through it. The lens breathes.
$guns += @{ n='MythrilRipper'; W=25; H=13; t=8; dark='0E1816'; glow=@('lens')
  pal=@{ f='4E7E78'; c='5E948C'; m='6AA8A0'; r='8CC8BC'; q='4A6E6A'; o='3A5450'; lens='6AE0D0'; flute='2A403E'; g='3E2A22'; trig='1E1E22'; k='2E3A38' }
  fr=@{ lens=@('6AE0D0','A6FFF0','FFFFFF','A6FFF0') }
  d={ param($g,$f)
    WB $g 3 2 4 3 'f'; WB $g 4 3 9 7 'f'; WB $g 6 4 10 7 'c'; WP $g 7 5 '!flute'; WP $g 9 5 '!flute'; WP $g 8 6 '!flute'
    WB $g 10 3 22 3 'r'; WB $g 10 4 23 5 'm'; WB $g 13 6 21 6 'm'; WB $g 24 3 24 6 'q'; WP $g 22 2 'r'
    WB $g 15 0 18 0 'o'; WP $g 15 1 'o'; WP $g 18 1 'o'; WB $g 15 2 18 2 'o'; WB $g 16 1 17 1 '!lens'
    WB $g 3 8 5 9 'g'; WB $g 2 10 4 11 'g'; WB $g 2 12 3 12 'g'
    WP $g 6 8 '!trig'; WP $g 7 8 'k'; WB $g 6 9 7 9 'k' } }

# A matte black pistol with a long fat suppressor and a laser under the slide; its red diode
# pulses and, now and then, throws its beam.
$guns += @{ n='Suppressor'; W=26; H=11; t=8; dark='0A0A0E'; glow=@('diode','beam')
  pal=@{ s='2E3036'; f='3E4048'; u='383A42'; groove='1C1C22'; ser='24252A'; g='2A2A30'; k='30323A'; trig='18181C'; l='44464E'; diode='D01A28'; beam='FF4050' }
  fr=@{ diode=@('7A1018','D01A28','FF5A64','D01A28') }
  d={ param($g,$f)
    WB $g 3 1 13 3 's'; WB $g 3 4 12 4 'f'; WB $g 14 1 25 4 'u'; foreach ($x in 17,20,23) { WB $g $x 1 $x 4 '!groove' }
    WP $g 4 2 '!ser'; WP $g 5 2 '!ser'; WP $g 6 2 '!ser'
    WB $g 3 5 6 6 'g'; WB $g 2 7 5 8 'g'; WB $g 2 9 5 9 'g'; WB $g 2 10 5 10 'f'
    WP $g 7 5 '!trig'; WP $g 9 5 'k'; WB $g 7 6 9 6 'k'
    WB $g 10 5 13 6 'l'; WP $g 13 5 '!diode'
    if ($f -eq 2) { WP $g 14 5 '!beam'; WP $g 15 5 '!beam' } } }

# A lever-action rifle with a hellstone receiver cracked through with lava, a charred stock, a
# big lever loop. Lava runs the cracks; flames lick along the barrel.
$guns += @{ n='HellfireRepeater'; W=30; H=11; t=7; dark='120806'; glow=@('lava','lavaHot','flame','flameHot')
  pal=@{ w='4A2A1E'; h='5A1E16'; lava='FF7A20'; lavaHot='FFE07A'; m='3E3A40'; t='4E4A52'; q='2E2A30'; lv='8A8890'; trig='1E1A1A'; flame='FF8A2A'; flameHot='FFE68A' }
  d={ param($g,$f)
    WB $g 0 3 0 6 'h'; WB $g 1 3 7 5 'w'; WB $g 1 6 3 6 'w'
    WB $g 8 2 14 5 'h'; foreach ($p in @(@(8,5),@(9,4),@(10,4),@(11,3),@(12,3),@(13,2),@(11,4),@(12,5))) { WP $g $p[0] $p[1] $(if ((WMod ($p[0] - 2 * $f) 8) -lt 2) { '!lavaHot' } else { '!lava' }) }
    WB $g 15 2 28 3 'm'; WB $g 15 4 21 5 'w'; WB $g 22 4 26 4 't'; WB $g 29 1 29 4 'q'; WP $g 27 1 'q'
    WP $g 9 6 'lv'; WP $g 9 7 'lv'; WB $g 10 8 12 8 'lv'; WP $g 13 7 'lv'; WP $g 13 6 'lv'; WP $g 11 6 '!trig'
    $fl = @(@(@(19,1,'flame'),@(23,0,'flame'),@(23,1,'flameHot')), @(@(20,0,'flame'),@(20,1,'flameHot'),@(24,1,'flame')), @(@(21,1,'flame'),@(25,0,'flame'),@(25,1,'flameHot')), @(@(18,0,'flame'),@(18,1,'flameHot'),@(22,1,'flame')))[$f]
    foreach ($p in $fl) { WP $g $p[0] $p[1] ('!' + $p[2]) } } }

# A pump scattergun carved of ice: a crystal stock, a frosted receiver with a snowflake, icicles
# under the barrel, a flared muzzle full of cold light that glows; frost sparkles round it.
$guns += @{ n='FrostSweeper'; W=28; H=12; t=8; dark='0E1626'; glow=@('frostIn','spark')
  pal=@{ i='9ED4F0'; s='A8B8C8'; b='5A7898'; p='B8E4F8'; icicle='E8F8FF'; m='7AA0C0'; flake='FFFFFF'; g='3A4A5E'; trig='1E2430'; k='3A4656'; crys='D8F4FF'; spark='FFFFFF'; frostIn='6ACCF0' }
  fr=@{ frostIn=@('6ACCF0','A8EEFF','FFFFFF','A8EEFF') }
  d={ param($g,$f)
    WB $g 0 3 6 5 'i'; WB $g 0 6 2 7 'i'; WP $g 2 2 '!crys'; WP $g 4 2 '!crys'
    WB $g 7 2 13 6 's'; foreach ($p in @(@(10,4),@(9,3),@(11,3),@(9,5),@(11,5))) { WP $g $p[0] $p[1] '!flake' }
    WB $g 14 2 24 3 'b'; WB $g 15 4 20 6 'p'
    WP $g 21 4 '!icicle'; WP $g 22 4 '!icicle'; WP $g 22 5 '!icicle'; WP $g 24 4 '!icicle'
    WB $g 25 1 27 4 'm'; WB $g 27 2 27 3 '!frostIn'
    WB $g 6 7 8 8 'g'; WB $g 5 9 7 10 'g'; WP $g 9 7 '!trig'; WP $g 10 7 'k'; WB $g 9 8 10 8 'k'
    $s = @(@(23,0),@(26,0),@(19,1),@(26,5))[$f]; WP $g $s[0] $s[1] '!spark' } }

# A living rifle: a leaf for a stock, vines up the barrel with new leaves, a flower bud for a
# muzzle, and a glass bulb of spores for a magazine. The bulb breathes and lets spores go.
$guns += @{ n='ChlorophyteAutogun'; W=31; H=12; t=9; dark='0C1A0C'; glow=@('sp','spore')
  pal=@{ l='3E9A3A'; rib='A8E070'; c='4AAA4A'; m='2E5A36'; v='6A8A2A'; lf='7ACC40'; q='3E7A34'; u='C8E8C0'; sp='8AE040'; g='5A4228'; trig='1E241A'; spore='C8FF7A' }
  fr=@{ sp=@('5AB02A','8AE040','D8FF8A','8AE040') }
  d={ param($g,$f)
    WB $g 0 3 1 4 'l'; WB $g 2 2 6 5 'l'; WB $g 7 3 7 4 'l'; WB $g 1 3 6 3 '!rib'
    WB $g 8 2 15 5 'c'; WB $g 16 2 29 3 'm'
    WL $g 17 1 19 4 'v'; WL $g 23 1 25 4 'v'; WP $g 16 0 '!lf'; WP $g 17 0 '!lf'; WP $g 22 0 '!lf'; WP $g 23 0 '!lf'
    WB $g 30 1 30 4 'q'
    WB $g 11 6 12 6 'u'; WB $g 10 7 13 9 'u'; WB $g 11 10 12 10 'u'; WB $g 11 7 12 9 '!sp'
    WB $g 6 6 8 7 'g'; WB $g 5 8 7 9 'g'; WP $g 9 6 '!trig'
    $s = @(@(14,8),@(15,7),@(16,6),@(17,5))[$f]; WP $g $s[0] $s[1] '!spore' } }

# A pale rifle with a lantern for a receiver, a soul burning inside it, and a tatter of ghost
# cloth streaming from the stock. The soul flickers; the cloth waves.
$guns += @{ n='SpectralShredder'; W=32; H=12; t=8; dark='0E1820'; glow=@('soul')
  pal=@{ b='D8E4E8'; c='7AC8D0'; f='3A4A5A'; m='9CC8D4'; q='5A7A8A'; g='4A5A66'; trig='1E2830'; soul='8AF0FF' }
  fr=@{ soul=@('4AD0E0','8AF0FF','E0FFFF','8AF0FF') }
  d={ param($g,$f)
    WB $g 1 4 2 5 'c'; foreach ($p in @(@(@(0,3),@(0,4)), @(@(0,4),@(0,5)), @(@(0,5),@(0,6),@(1,6)), @(@(0,4),@(1,3),@(0,3)))[$f]) { WP $g $p[0] $p[1] 'c' }
    WB $g 3 3 8 5 'b'; WB $g 3 6 5 6 'b'
    WB $g 9 2 15 6 'f'; WB $g 11 3 13 5 '!soul'
    WB $g 16 3 30 4 'm'; WB $g 31 2 31 5 'q'; WB $g 20 2 20 5 'f'; WB $g 25 2 25 5 'f'
    WB $g 8 7 10 8 'g'; WB $g 7 9 9 10 'g'; WP $g 11 7 '!trig' } }

# A long vortex rifle: a skeletal stock, a scope, a slender rail threaded through four rings whose
# light turns round and round -- the bullets leave it fast.
$guns += @{ n='VortexRipper'; W=33; H=13; t=6; dark='061212'; glow=@('core','ringHot','lens')
  pal=@{ d='1E3A3A'; v='2E7A6A'; core='8AFFD8'; m='7A9A94'; r='3A5A56'; ringHot='6AFFD0'; q='2A4A46'; g='1E2A2A'; trig='101818'; s='2A4A46'; lens='9AFFE0' }
  fr=@{ core=@('3AE0B0','8AFFD8','E0FFF4','8AFFD8') }
  d={ param($g,$f)
    WB $g 0 4 7 5 'd'; WB $g 0 6 3 7 'd'
    WB $g 8 3 15 7 'v'; WB $g 11 4 12 5 '!core'; WB $g 10 1 14 2 's'; WP $g 14 1 '!lens'
    WB $g 16 4 31 5 'm'; WP $g 32 4 'q'; WP $g 32 5 'q'
    $xs = @(18,22,26,30); for ($i=0;$i -lt 4;$i++){ $lit = 3 + (($i + $f) % 4); for ($y=3;$y -le 6;$y++){ WP $g $xs[$i] $y $(if ($y -eq $lit) { '!ringHot' } else { 'r' }) } }
    WB $g 8 8 10 9 'g'; WB $g 7 10 9 11 'g'; WP $g 11 8 '!trig' } }

# Two SMGs, one held behind the other; their vortex cells light in turn, front then back, and
# each muzzle flashes when its cell is lit.
$guns += @{ n='TwinVortexSMG'; W=27; H=13; t=7; dark='0C0A16'; glow=@('gOn','gOff','flash')
  pal=@{ bk='2E2840'; bkm='3E3C54'; bkq='262234'; fr='6A58A0'; frm='7A7898'; fq='4A4868'; fmag='3A3654'; g='2A2438'; trig='141220'; vent='1A1828'; gOn='5AFFD8'; gOff='2A8A78'; flash='C8FFF0' }
  d={ param($g,$f)
    # The one held behind sits higher and further forward: its body over the front one's barrel,
    # its magazine peeking out above and below that barrel.
    WB $g 8 0 17 3 'bk'; WB $g 18 1 23 2 'bkm'; WB $g 24 0 24 3 'bkq'; WB $g 13 4 14 8 'bk'
    WB $g 0 4 10 8 'fr'; WB $g 11 5 20 6 'frm'; WB $g 21 4 21 7 'fq'; foreach ($x in 13,15,17) { WP $g $x 5 '!vent' }
    WB $g 6 9 8 12 'fmag'; WB $g 1 9 3 10 'g'; WB $g 0 11 2 12 'g'; WP $g 4 9 '!trig'
    $front = $(if ($f -eq 0) { '!gOn' } else { '!gOff' }); $back = $(if ($f -eq 2) { '!gOn' } else { '!gOff' })
    WB $g 3 6 4 6 $front; WB $g 11 1 12 1 $back
    if ($f -eq 0) { WP $g 22 5 '!flash'; WP $g 23 5 '!flash' }
    if ($f -eq 2) { WP $g 25 1 '!flash'; WP $g 26 1 '!flash' } } }

# A true minigun: a carry handle, a storm-grey motor with a lightning sign, a capacitor drum with
# copper coils, three barrels in two clamps -- and lightning crackling round them.
$guns += @{ n='StormMinigun'; W=34; H=15; t=6; dark='101218'; glow=@('arc','arcHot','boltc')
  pal=@{ d='4A4E58'; h='6A7080'; c='3E4250'; coil='B8A040'; m='8A909A'; gap='2A2C34'; r='5A5E6A'; q='3E424C'; g='2E3038'; trig='16181E'; arc='C8E0FF'; arcHot='FFFFFF'; boltc='FFE040' }
  fr=@{ boltc=@('C8A020','FFE040','FFF6A0','FFE040') }
  d={ param($g,$f)
    WB $g 8 0 14 0 'd'; WP $g 8 1 'd'; WP $g 14 1 'd'; WB $g 0 4 3 8 'd'
    WB $g 4 2 14 9 'h'; foreach ($p in @(@(9,4),@(10,5),@(9,6),@(10,7))) { WP $g $p[0] $p[1] '!boltc' }
    WB $g 15 2 30 3 'm'; WB $g 15 5 30 6 'm'; WB $g 15 8 30 9 'm'; WB $g 15 4 30 4 '!gap'; WB $g 15 7 30 7 '!gap'
    WB $g 20 1 20 10 'r'; WB $g 27 1 27 10 'r'; WB $g 31 2 31 3 'q'; WB $g 31 5 31 6 'q'; WB $g 31 8 31 9 'q'
    WB $g 6 10 11 13 'c'; WB $g 7 10 7 13 '!coil'; WB $g 10 10 10 13 '!coil'
    WB $g 2 9 4 10 'g'; WB $g 1 11 3 12 'g'; WP $g 5 10 '!trig'; WB $g 23 10 24 13 'g'
    $a = @(@(@(23,0),@(24,1),@(25,0)), @(@(26,11),@(27,12),@(28,11)), @(@(33,3),@(32,4),@(33,5)), @(@(17,0),@(18,1),@(19,0)))[$f]
    WP $g $a[0][0] $a[0][1] '!arc'; WP $g $a[1][0] $a[1][1] '!arcHot'; WP $g $a[2][0] $a[2][1] '!arc' } }

# The last minigun: its motor is a ring housing a black hole whose disc of light turns, a great
# shroud, three long barrels.
$guns += @{ n='SingularityBarrage'; W=37; H=16; t=6; dark='08060E'; glow=@('acc','accHot')
  pal=@{ d='2A1E38'; h='4A3A6A'; void='05030A'; acc='8A3AE0'; accHot='FFB060'; s='3A3050'; m='6A6280'; gap='1A1428'; r='524870'; q='2E2840'; g='241C30'; trig='100C16' }
  d={ param($g,$f)
    WB $g 9 1 16 1 'd'; WP $g 9 2 'd'; WP $g 16 2 'd'; WB $g 0 5 7 9 'd'
    WC $g 12 7.5 3.2 5.4 'h'; WC $g 12 7.5 0 2.2 '!void'
    WC $g 12 7.5 2.2 3.2 { param($dx,$dy,$r) $s = [Math]::Floor([Math]::Atan2($dy,$dx) / (2 * [Math]::PI) * 8 + 2 * $script:F); if ((WMod $s 8) -lt 2) { '!accHot' } else { '!acc' } }
    WB $g 17 2 22 13 's'
    WB $g 23 3 34 4 'm'; WB $g 23 7 34 8 'm'; WB $g 23 11 34 12 'm'; WB $g 23 5 33 6 '!gap'; WB $g 23 9 33 10 '!gap'
    WB $g 29 2 29 13 'r'; WB $g 35 3 35 4 'q'; WB $g 35 7 35 8 'q'; WB $g 35 11 35 12 'q'
    WB $g 3 10 5 11 'g'; WB $g 2 12 4 13 'g'; WP $g 6 10 '!trig' } }

# The Gunslinger's first gun, given at the promotion: a plain service revolver of steel and
# walnut, a brass bead. Its cylinder turns.
$guns += @{ n='TrainingPistol'; dir=$promo; W=20; H=12; t=10; dark='141820'; glow=@()
  pal=@{ m='9098A4'; f='7A8290'; c='8890A0'; q='5A6270'; bead='E0B050'; flute='3A4250'; w='7A4A2A'; trig='1E1E24'; k='4A505E' }
  d={ param($g,$f)
    WB $g 3 0 4 1 'f'; WB $g 4 1 9 5 'f'; WB $g 6 2 10 5 'c'
    foreach ($k in 0,1) { $y = 2 + (($k * 2 + $f) % 4); WB $g 7 $y 9 $y '!flute' }
    WB $g 10 2 18 3 'm'; WB $g 11 4 15 4 'm'; WP $g 17 1 '!bead'; WB $g 19 2 19 3 'q'
    WB $g 3 6 5 7 'w'; WB $g 2 8 4 9 'w'; WB $g 2 10 4 10 'w'; WB $g 2 11 4 11 'f'
    WP $g 6 6 '!trig'; WP $g 7 6 'k'; WB $g 6 7 7 7 'k' } }

# ===================================== THE RANGER'S PROTOTYPES =====================================
# Lab work that came before the Energy Gunner: tape, bare wire, hazard paint. No Temperature.

# A gauss pistol: three copper coils wound round its barrel, a battery cell for a grip, a red
# wire between. Current runs the coils one after another; a green lamp blinks.
$guns += @{ n='CoilPistol'; W=19; H=11; t=7; dark='12161C'; glow=@('cuHot','led')
  pal=@{ f='6A7A8A'; m='8A96A2'; cu='C07840'; cuHot='FFC070'; q='4A5664'; bt='D8B030'; band='2A2A2A'; wire='C02828'; trig='1E2228'; led='60FF60' }
  fr=@{ led=@('30A030','60FF60','30A030','60FF60') }
  d={ param($g,$f)
    WB $g 3 1 8 5 'f'; WP $g 4 2 '!led'; WB $g 9 2 16 4 'm'
    $xs = @(10,12,14); for ($i=0;$i -lt 3;$i++){ WB $g $xs[$i] 1 $xs[$i] 5 $(if ($i -eq $f) { '!cuHot' } else { 'cu' }) }
    WB $g 17 2 18 4 'q'
    WB $g 3 6 5 9 'bt'; WB $g 3 7 5 7 '!band'; WB $g 3 10 5 10 'q'; WP $g 6 6 '!trig'; WL $g 7 7 10 6 '!wire' } }

# A light carbine with a taped wooden stock, a capacitor on its back, and two copper prongs at
# the muzzle with a spark jumping between them.
$guns += @{ n='SparkCarbine'; W=24; H=10; t=6; dark='141418'; glow=@('spk')
  pal=@{ w='B08A5A'; tape='A8A8A0'; f='A8B0B8'; m='7A8088'; p='C88040'; cap='5A6A7A'; stripe='E0C040'; g='5A4430'; trig='1E1E22'; spk='D8F0FF' }
  d={ param($g,$f)
    WB $g 0 3 6 4 'w'; WB $g 0 5 2 6 'w'; WB $g 4 3 4 4 '!tape'; WB $g 1 5 1 6 '!tape'
    WB $g 7 2 13 5 'f'; WB $g 9 0 12 1 'cap'; WP $g 10 0 '!stripe'
    WB $g 14 3 20 3 'm'; WB $g 14 4 19 4 'm'
    WP $g 20 2 'p'; WB $g 21 1 22 1 'p'; WP $g 20 5 'p'; WB $g 21 6 22 6 'p'
    WB $g 7 6 8 7 'g'; WB $g 6 8 7 9 'g'; WP $g 9 6 '!trig'
    foreach ($p in @(@(@(23,2),@(22,3),@(23,4),@(22,5)), @(@(22,2),@(23,3),@(22,4),@(23,5)), @(@(23,1),@(23,6)), @(@(23,2),@(23,3),@(22,4),@(22,5)))[$f]) { WP $g $p[0] $p[1] '!spk' } } }

# A rifle that carries three horseshoe magnets astride its barrel, red with bright poles; the
# field between their legs glows, magnet by magnet, then all at once.
$guns += @{ n='ElectromagneticRifle'; W=29; H=11; t=7; dark='101216'; glow=@('fld','fldHot')
  pal=@{ d='50545E'; f='6A707C'; m='8C929C'; mgr='C83030'; mgs='D0D4DA'; fld='3A5AA8'; fldHot='A8D0FF'; q='4A505A'; g='30343C'; trig='181A1E' }
  d={ param($g,$f)
    WB $g 0 3 6 5 'd'; WB $g 0 6 2 7 'd'; WB $g 7 2 12 6 'f'; WB $g 13 4 27 5 'm'; WB $g 28 3 28 6 'q'
    $xs = @(14,19,24); for ($i=0;$i -lt 3;$i++){ $x = $xs[$i]
      WB $g $x 1 ($x + 3) 1 'mgr'; WP $g $x 2 'mgr'; WP $g ($x + 3) 2 'mgr'; WP $g $x 3 '!mgs'; WP $g ($x + 3) 3 '!mgs'
      WB $g ($x + 1) 2 ($x + 2) 3 $(if ($i -eq $f -or $f -eq 3) { '!fldHot' } else { '!fld' }) }
    WB $g 7 7 9 8 'g'; WB $g 6 9 8 10 'g'; WP $g 10 7 '!trig' } }

# A white lab rifle with a thumbhole stock, a glass tube along its back where photons run, and a
# prism for a muzzle whose point flashes every colour.
$guns += @{ n='ExperimentalPhotonRifle'; W=30; H=11; t=6; dark='181A22'; glow=@('phHot','prTip')
  pal=@{ w='E0E0E4'; f='D0D2D8'; acc='E07A30'; gl='A8E8F0'; m='9AA0AA'; prism='E8F8FF'; prTip='FF6A6A'; g='3A3E46'; trig='1E2026'; phHot='FFFFFF' }
  fr=@{ prTip=@('FF6A6A','FFE06A','6AFF9A','6AC8FF') }
  d={ param($g,$f)
    WB $g 0 3 7 6 'w'; WB $g 3 5 5 5 ''
    WB $g 8 2 14 6 'f'; WB $g 8 5 14 5 '!acc'
    WB $g 8 0 8 1 'f'; WB $g 25 0 25 1 'f'; WB $g 9 0 24 1 'gl'
    for ($x=9;$x -le 24;$x++){ if ((WMod ($x - 4 * $f) 16) -lt 2) { WP $g $x 0 '!phHot'; WP $g $x 1 '!phHot' } }
    WP $g 16 2 'f'; WP $g 22 2 'f'; WB $g 15 3 26 4 'm'
    WP $g 27 1 '!prism'; WB $g 27 2 28 2 '!prism'; WB $g 27 3 28 4 '!prism'; WB $g 27 5 28 5 '!prism'; WP $g 27 6 '!prism'; WB $g 29 3 29 4 '!prTip'
    WB $g 8 7 10 8 'g'; WB $g 7 9 9 10 'g'; WP $g 11 7 '!trig' } }

# A double-barrelled lab shotgun in hazard orange with a glass canister of plasma clamped on its
# back. The plasma bubbles.
$guns += @{ n='ExperimentalPlasmaShotgun'; W=27; H=12; t=7; dark='141418'; glow=@('pl','bub')
  pal=@{ d='3E4048'; f='D8742A'; hz='1E1E22'; gl='D8E6F0'; pl='E040A8'; bub='FFB0E8'; m='7A808A'; gap='24262C'; q='4E525C'; p='5A4A40'; g='30323A'; trig='18181C' }
  fr=@{ pl=@('C02A8A','E040A8','C02A8A','A02070') }
  d={ param($g,$f)
    WB $g 0 4 6 6 'd'; WB $g 0 7 2 8 'd'
    WB $g 7 3 13 7 'f'; WP $g 8 6 '!hz'; WP $g 10 6 '!hz'; WP $g 12 6 '!hz'
    WB $g 8 0 8 2 'd'; WB $g 15 0 15 2 'd'; WB $g 9 0 14 0 'gl'; WB $g 9 1 14 2 '!pl'
    foreach ($p in @(@(@(10,2),@(13,1)), @(@(11,1),@(13,2)), @(@(10,1),@(12,2)), @(@(12,1),@(14,2)))[$f]) { WP $g $p[0] $p[1] '!bub' }
    WB $g 14 3 24 4 'm'; WB $g 14 5 24 5 '!gap'; WB $g 14 6 24 7 'm'; WB $g 18 3 18 7 'd'; WB $g 25 2 26 8 'q'
    WB $g 15 8 20 9 'p'; WB $g 7 8 9 9 'g'; WB $g 6 10 8 11 'g'; WP $g 10 8 '!trig' } }

# A stubby launcher: a fat olive tube, a wire stock, two energized rounds racked on its back whose
# heads glow in turn.
$guns += @{ n='PulseLauncher'; W=26; H=13; t=8; dark='12140E'; glow=@('hHot','hMid','hDim')
  pal=@{ d='4A4A44'; f='A88A5A'; t='6E7A5A'; q='4A5240'; rd='C8A048'; g='3A3428'; trig='1A1A16'; hHot='A8FFF0'; hMid='4AD8D0'; hDim='2A8A8A' }
  d={ param($g,$f)
    WB $g 0 4 6 4 'd'; WB $g 0 5 0 8 'd'; WB $g 1 8 4 8 'd'; WL $g 4 8 6 6 'd'
    WB $g 7 3 13 8 'f'; WB $g 14 2 23 8 't'; WB $g 19 2 19 8 'q'; WB $g 24 1 25 9 'q'
    WB $g 15 0 16 1 'rd'; WB $g 19 0 20 1 'rd'
    WB $g 17 0 18 1 ('!' + @('hHot','hMid','hDim','hMid')[$f]); WB $g 21 0 22 1 ('!' + @('hDim','hMid','hHot','hMid')[$f])
    WB $g 8 9 10 10 'g'; WB $g 7 11 9 12 'g'; WP $g 11 9 '!trig'; WB $g 16 9 17 11 'g' } }

# An open railgun: two bare rails with nothing between them but the charge creeping toward the
# end, a capacitor bank on its back, hazard paint, a slug waiting in the breech.
$guns += @{ n='RailgunPrototype'; W=33; H=11; t=8; dark='0E1014'; glow=@('chg','chgHot')
  pal=@{ d='4A4E56'; cap='3A6A9A'; div='1E2A3A'; f='6A6E78'; hzy='E8C030'; hzk='1E1E22'; r='9AA2AE'; slug='4A4E58'; g='2E3036'; trig='16181C'; chg='2A4A8A'; chgHot='B0E0FF' }
  d={ param($g,$f)
    WB $g 0 3 6 6 'd'; WB $g 0 7 2 7 'd'
    WB $g 8 0 15 1 'cap'; foreach ($x in 10,12,14) { WB $g $x 0 $x 1 '!div' }
    WB $g 7 2 15 7 'f'; for ($x=7;$x -le 15;$x++){ WP $g $x 6 $(if ($x % 2) { '!hzy' } else { '!hzk' }) }
    WB $g 16 2 32 3 'r'; WB $g 16 6 32 7 'r'
    for ($x=18;$x -le 32;$x++){ for ($y=4;$y -le 5;$y++){ WP $g $x $y $(if ((WMod ($x - 4 * $f) 16) -lt 3) { '!chgHot' } else { '!chg' }) } }
    WB $g 20 2 20 7 'f'; WB $g 26 2 26 7 'f'; WB $g 16 4 17 5 '!slug'
    WB $g 7 8 9 9 'g'; WB $g 6 10 8 10 'g'; WP $g 10 8 '!trig' } }

# A brass repeater with a little Tesla coil on its back: a copper winding under a polished
# sphere that throws arcs.
$guns += @{ n='TeslaRepeater'; W=25; H=12; t=6; dark='141210'; glow=@('arc')
  pal=@{ w='8A5A34'; f='B8903A'; cu='C07840'; tor='D0D8E8'; m='6E7480'; q='4A505A'; g='4A3424'; trig='1E1A16'; arc='C8F0FF' }
  fr=@{ tor=@('A8B0C0','D0D8E8','FFFFFF','D0D8E8') }
  d={ param($g,$f)
    WB $g 0 5 6 6 'w'; WB $g 0 7 2 8 'w'; WB $g 7 4 13 8 'f'
    WB $g 9 2 10 3 'cu'; WB $g 9 0 10 0 '!tor'; WB $g 8 1 11 1 '!tor'
    WB $g 14 5 23 6 'm'; WB $g 17 5 17 6 'cu'; WB $g 20 5 20 6 'cu'; WB $g 24 5 24 6 'q'
    WB $g 7 9 9 10 'g'; WB $g 6 11 8 11 'g'; WP $g 10 9 '!trig'
    foreach ($p in @(@(@(12,0),@(13,1)), @(@(7,0),@(6,1)), @(@(12,1),@(13,2)), @(@(7,1),@(6,2)))[$f]) { WP $g $p[0] $p[1] '!arc' } } }

# A hazard-yellow cannon held together with tape: its containment window is cracked and the
# plasma inside flickers, glows through the vents, and drips out.
$guns += @{ n='UnstablePlasmaCannon'; W=31; H=14; t=9; dark='100E12'; glow=@('pl','drip','ventc')
  pal=@{ d='3A3A40'; f='D0A030'; tape='9A9A96'; gl='B8C8D0'; pl='FF6AF0'; crack='2A2A30'; hz='1E1E22'; m='5A5E68'; ventc='A02AC0'; q='3E424C'; g='2A2A30'; trig='141418'; drip='FF7AF0' }
  fr=@{ pl=@('C83AE0','FF6AF0','E04AE8','FFB0FF'); ventc=@('5A1A6A','A02AC0','5A1A6A','7A2290') }
  d={ param($g,$f)
    WB $g 0 4 5 9 'd'; WB $g 6 2 18 10 'f'; WB $g 7 2 8 10 '!tape'
    for ($x=6;$x -le 18;$x+=2){ WP $g $x 10 '!hz' }
    WB $g 10 4 15 8 'gl'; WB $g 11 5 14 7 '!pl'; WP $g 14 4 '!crack'; WP $g 15 5 '!crack'
    WB $g 19 3 27 9 'm'; foreach ($x in 21,23,25) { WB $g $x 4 $x 8 '!ventc' }; WB $g 28 2 30 10 'q'
    WB $g 8 11 10 12 'g'; WB $g 7 13 9 13 'g'; WP $g 11 11 '!trig'
    foreach ($p in @(@(,@(16,11)), @(@(16,11),@(16,12)), @(,@(16,12)), @(,@(16,13)))[$f]) { WP $g $p[0] $p[1] '!drip' } } }

# ======================================= THE ENERGY GUNNER =======================================

# The Energy Gunner's first gun, given at the promotion: a plain gunmetal sidearm with a heat
# gauge on its side. The gauge fills, then flashes -- the ping that says the Discharge is ready.
$guns += @{ n='EnergySidearm'; dir=$promo; W=18; H=11; t=8; dark='14100E'; glow=@('hOn','hPing','emit')
  pal=@{ f='5A5E68'; s='7A808C'; m='6A6E78'; q='4A4E58'; gz='241E1C'; hOn='FF9A3A'; hOff='4A2E22'; hPing='FFE6A0'; emit='FFB050'; g='4A3E3A'; trig='18161A'; k='4A4C56' }
  fr=@{ emit=@('A06A30','FFB050','FFE6A0','FFB050') }
  d={ param($g,$f)
    WB $g 3 1 11 2 's'; WB $g 2 3 11 5 'f'; WB $g 12 2 15 4 'm'; WB $g 16 2 16 4 'q'; WP $g 17 3 '!emit'
    WB $g 5 3 9 3 '!gz'; $lit = @(1,2,3,3)[$f]
    for ($i=0;$i -lt 3;$i++){ WP $g (5 + 2 * $i) 3 $(if ($f -eq 3) { '!hPing' } elseif ($i -lt $lit) { '!hOn' } else { '!hOff' }) }
    WB $g 3 6 5 7 'g'; WB $g 2 8 4 10 'g'; WP $g 3 9 '!hOff'; WP $g 6 6 '!trig'; WP $g 7 6 'k'; WB $g 6 7 7 7 'k' } }

# SPEARHEAD: a pistol whose emitter is a spear point; the beam's channel runs down to its tip.
$guns += @{ n='BeamPistol'; W=20; H=11; t=6; dark='10141E'; glow=@('ch','chHot')
  pal=@{ f='C8D0DC'; fin='5A6478'; sp='8A9AB8'; ch='4AA0FF'; chHot='E0F4FF'; g='3A4250'; trig='1A1E26'; k='4A5262' }
  d={ param($g,$f)
    WB $g 3 2 10 5 'f'; foreach ($x in 5,7,9) { WP $g $x 1 '!fin' }
    WB $g 11 2 15 2 'sp'; WB $g 11 3 18 4 'sp'; WB $g 11 5 15 5 'sp'
    for ($x=12;$x -le 17;$x++){ WP $g $x 3 $(if ((WMod ($x - 2 * $f) 8) -lt 2) { '!chHot' } else { '!ch' }) }
    WB $g 3 6 5 7 'g'; WB $g 2 8 4 10 'g'; WP $g 3 9 '!hOff'; WP $g 6 6 '!trig'; WP $g 7 6 'k'; WB $g 6 7 7 7 'k' } }

# PHOTON PUSH: a gold blaster with a bell mouth; light flows down its neck and the bell's lip
# blazes -- the push.
$guns += @{ n='PhotonBlaster'; W=22; H=13; t=7; dark='1A1408'; glow=@('core','coreHot','lip','gem')
  pal=@{ f='E0C870'; m='9A8A5A'; bl='C8A848'; core='FFE890'; coreHot='FFFFFF'; lip='FFF0A0'; gem='FFFFC0'; g='5A4830'; trig='1E1A10'; k='6A5A30' }
  fr=@{ lip=@('FFD060','FFF0A0','FFFFFF','FFF0A0') }
  d={ param($g,$f)
    WB $g 3 3 11 7 'f'; WB $g 6 2 8 2 'f'; WP $g 7 1 '!gem'; WB $g 12 4 14 6 'm'
    WB $g 15 3 15 7 'bl'; WB $g 16 2 16 8 'bl'; WB $g 17 1 17 9 'bl'; WB $g 18 0 18 10 '!lip'
    for ($x=12;$x -le 17;$x++){ WP $g $x 5 $(if ((WMod ($x - 2 * $f) 8) -lt 2) { '!coreHot' } else { '!core' }) }
    WB $g 4 8 6 9 'g'; WB $g 3 10 5 11 'g'; WB $g 3 12 5 12 'f'; WP $g 7 8 '!trig'; WP $g 8 8 'k'; WB $g 7 9 8 9 'k' } }

# COLD BURST: a compact SMG built round a cooling fan that spins, a coolant line under the barrel.
$guns += @{ n='PulseSMG'; W=23; H=12; t=5; dark='0E1420'; glow=@('ct')
  pal=@{ f='D8E4F0'; fr='7A90A8'; fanbg='2A3444'; blade='8A9CB4'; hub='E8F0F8'; m='8A96A6'; hole='2A3240'; q='5A6A80'; ct='8AE8FF'; mg='4A5A70'; g='3A4658'; trig='1A2230' }
  fr=@{ ct=@('4AB0E0','8AE8FF','D8FAFF','8AE8FF') }
  d={ param($g,$f)
    WB $g 2 3 3 5 'f'; WB $g 4 2 14 6 'f'
    WC $g 9.5 4.5 1.6 2.6 'fr'; WC $g 9.5 4.5 0 1.6 '!fanbg'
    $bl = $(if ($f % 2) { @(@(8,3),@(10,3),@(8,5),@(10,5)) } else { @(@(9,3),@(9,5),@(8,4),@(10,4)) }); foreach ($p in $bl) { WP $g $p[0] $p[1] '!blade' }; WP $g 9 4 '!hub'
    WB $g 15 3 20 4 'm'; WP $g 16 3 '!hole'; WP $g 18 3 '!hole'; WB $g 21 2 22 5 'q'; WB $g 15 5 19 5 '!ct'
    WB $g 11 7 13 8 'mg'; WB $g 12 9 14 10 'mg'
    WB $g 4 7 6 8 'g'; WB $g 3 9 5 10 'g'; WP $g 7 7 '!trig' } }

# HOT ROUNDS: a slim violet carbine, a magenta plasma window, heat-sink fins above and below the
# barrel that glow orange one after another.
$guns += @{ n='PlasmaCarbine'; W=27; H=11; t=6; dark='0C0812'; glow=@('pch','finHot')
  pal=@{ s='3A2E48'; f='4A3A60'; pch='F06AD0'; m='6A6478'; fin='4A4452'; finHot='FF8A3A'; q='2E2A3A'; g='2A2236'; trig='16121C' }
  fr=@{ pch=@('C03AA0','F06AD0','FFB0F0','F06AD0') }
  d={ param($g,$f)
    WB $g 0 4 5 5 's'; WB $g 0 6 1 7 's'; WB $g 6 3 12 6 'f'; WB $g 8 4 10 4 '!pch'; WB $g 13 4 24 5 'm'
    $xs = @(15,17,19,21); for ($i=0;$i -lt 4;$i++){ $k = $(if ($i -eq $f) { '!finHot' } else { 'fin' }); WB $g $xs[$i] 2 $xs[$i] 3 $k; WB $g $xs[$i] 6 $xs[$i] 7 $k }
    WB $g 25 3 26 6 'q'; WB $g 6 7 8 8 'g'; WB $g 5 9 7 10 'g'; WP $g 9 7 '!trig' } }

# STEADY LINE: the first energy rifle, clean and long: a scope, and a window in the receiver where
# a ruby rod lies between two mirrors with its light running back and forth.
$guns += @{ n='LaserRifle'; W=32; H=11; t=6; dark='141620'; glow=@('rb','rbHot','lens')
  pal=@{ w='E4E6EA'; f='C8CCD4'; win='2A1A24'; rb='B0202C'; rbHot='FF8A8A'; mir='E0E0F0'; s='5A6070'; lens='FF6A6A'; m='9AA0AC'; q='6A707C'; g='4A4E58'; trig='1E2026' }
  d={ param($g,$f)
    WB $g 0 4 7 5 'w'; WB $g 0 3 4 3 'w'; WB $g 0 6 2 6 'w'
    WB $g 8 2 17 6 'f'; WB $g 9 3 16 5 '!win'; WP $g 9 4 '!mir'; WP $g 16 4 '!mir'
    for ($x=10;$x -le 15;$x++){ WP $g $x 4 $(if ((WMod ($x - 2 * $f) 8) -lt 2) { '!rbHot' } else { '!rb' }) }
    WB $g 10 0 14 1 's'; WB $g 15 0 15 1 '!lens'
    WB $g 18 3 30 4 'm'; WB $g 18 5 22 5 'f'; WB $g 31 3 31 4 'q'
    WB $g 8 7 10 8 'g'; WB $g 7 9 9 10 'g'; WP $g 11 7 '!trig' } }

# ION CHARGE: five charge lamps down its side fill up, and ions orbit the emitter ring.
$guns += @{ n='IonRifle'; W=31; H=12; t=8; dark='061416'; glow=@('tip','lampOn','ion')
  pal=@{ d='1E4A50'; f='3A8A90'; m='6AA8B0'; em='2A6A72'; tip='A0FFF8'; g='1E3438'; trig='0E1A1E'; lampOn='8AFFF0'; lampOff='1E3A40'; ion='C8FFFA' }
  d={ param($g,$f)
    WB $g 0 4 6 6 'd'; WB $g 0 7 2 8 'd'; WB $g 7 3 15 7 'f'; WB $g 16 4 27 5 'm'
    $lit = @(1,2,3,5)[$f]; $xs = @(8,10,12,14,16); for ($i=0;$i -lt 5;$i++){ WP $g $xs[$i] 5 $(if ($i -lt $lit) { '!lampOn' } else { '!lampOff' }) }
    WB $g 28 2 29 7 'em'; WB $g 30 4 30 5 '!tip'
    $p = @(@(27,1),@(30,2),@(29,8),@(26,8))[$f]; WP $g $p[0] $p[1] '!ion'
    WB $g 7 8 9 9 'g'; WB $g 6 10 8 11 'g'; WP $g 10 8 '!trig' } }

# EXTRA ARC: a cannon wound with copper whose emitter is a trident; lightning leaps between the
# prongs.
$guns += @{ n='TeslaCannon'; W=30; H=14; t=6; dark='0E1018'; glow=@('ptip','arc','arcHot')
  pal=@{ d='3A4050'; f='5A6A8A'; cu='C88040'; m='4A5060'; p='D09050'; ptip='A8D8FF'; arc='B8E0FF'; arcHot='FFFFFF'; g='2E3440'; trig='161A20' }
  fr=@{ ptip=@('A8D8FF','FFFFFF','A8D8FF','6AA8F0') }
  d={ param($g,$f)
    WB $g 0 5 5 9 'd'; WB $g 6 3 16 10 'f'; foreach ($x in 9,12,15) { WB $g $x 3 $x 10 'cu' }; WB $g 17 5 21 8 'm'
    WB $g 22 6 28 7 'p'; WL $g 22 5 24 3 'p'; WB $g 25 3 27 3 'p'; WL $g 22 8 24 10 'p'; WB $g 25 10 27 10 'p'
    WP $g 28 3 '!ptip'; WB $g 29 6 29 7 '!ptip'; WP $g 28 10 '!ptip'
    $a = @(@(@(27,4),@(26,5)), @(@(26,8),@(27,9)), @(@(27,4),@(26,5),@(26,8),@(27,9)), @(@(28,4),@(28,9)))[$f]
    for ($i=0;$i -lt $a.Count;$i++){ WP $g $a[$i][0] $a[$i][1] $(if ($i % 2) { '!arcHot' } else { '!arc' }) }
    WB $g 6 11 8 12 'g'; WB $g 5 13 7 13 'g'; WP $g 9 11 '!trig' } }

# ELECTRIFIED: a heavy cannon carrying a Jacob's ladder -- two horns on ceramic feet with an arc
# climbing between them.
$guns += @{ n='ArcCannon'; W=33; H=15; t=6; dark='0A0C10'; glow=@('arc','arcHot')
  pal=@{ d='2E3038'; f='484C58'; warn='E8C030'; wbolt='1E1E22'; m='6A707C'; q='3A3E48'; h='B8C0CC'; ins='E8E4DC'; g='26282E'; trig='121418'; arc='D0E8FF'; arcHot='FFFFFF' }
  d={ param($g,$f)
    WB $g 0 7 5 11 'd'; WB $g 6 6 20 12 'f'; WB $g 13 8 16 10 'warn'; WP $g 15 8 '!wbolt'; WP $g 14 9 '!wbolt'; WP $g 15 10 '!wbolt'
    WB $g 21 7 30 10 'm'; WB $g 31 6 32 11 'q'
    WP $g 11 5 '!ins'; WP $g 15 5 '!ins'; WL $g 11 4 9 0 'h'; WL $g 15 4 17 0 'h'
    $y = @(4,3,1,0)[$f]; $lx = @(9,10,10,10,11)[$y]; $rx = @(17,16,16,16,15)[$y]
    for ($x=$lx + 1;$x -lt $rx;$x++){ $yy = $y; if ((($x + $f) % 2) -eq 1 -and $y -gt 0) { $yy = $y - 1 }; WP $g $x $yy $(if ($x -eq [int][Math]::Floor(($lx + $rx) / 2)) { '!arcHot' } else { '!arc' }) }
    WB $g 7 13 9 13 'g'; WB $g 6 14 8 14 'g'; WP $g 10 13 '!trig' } }

# POINT-BLANK: a black-and-magenta pump shotgun with five plasma cells in a holder under the
# barrel -- one shot, five bolts -- lighting down the row.
$guns += @{ n='PlasmaShotgun'; W=29; H=12; t=7; dark='0C060E'; glow=@('cellOn')
  pal=@{ d='2A1E2E'; f='5A3460'; m='6A5A72'; hold='9A8CA4'; cellOn='FF5AE0'; cellOff='A03A90'; p='3A2E40'; q='3A2A44'; g='241A28'; trig='120C14' }
  d={ param($g,$f)
    WB $g 0 4 6 5 'd'; WB $g 0 6 4 6 'd'; WB $g 0 7 2 7 'd'; WB $g 7 3 14 7 'f'; WB $g 15 3 26 4 'm'
    WB $g 15 5 25 6 'hold'; $xs = @(16,18,20,22,24); for ($i=0;$i -lt 5;$i++){ WB $g $xs[$i] 5 $xs[$i] 6 $(if ((WMod ($i - $f) 4) -eq 0) { '!cellOn' } else { '!cellOff' }) }
    WB $g 17 7 22 8 'p'; WB $g 27 2 28 5 'q'
    WB $g 7 8 9 9 'g'; WB $g 6 10 8 11 'g'; WP $g 10 8 '!trig' } }

# RUNS HOT: a fusion core caged in the middle of the rifle, white-hot; the end of the barrel glows
# with the heat.
$guns += @{ n='FusionRifle'; W=32; H=12; t=6; dark='0A0A0E'; glow=@('core')
  pal=@{ d='2A2A30'; f='3E3E48'; cg='6A6A78'; core='FFE08A'; m='5A5A66'; ht='C8502A'; q='3A3A44'; g='24242A'; trig='121216' }
  fr=@{ core=@('FFB040','FFE08A','FFFFFF','FFE08A'); ht=@('8A3A2A','C8502A','FF7A3A','C8502A') }
  d={ param($g,$f)
    WB $g 0 4 7 6 'd'; WB $g 0 7 3 8 'd'; WB $g 8 3 13 8 'f'
    WC $g 17 5.5 2.2 3.4 { param($dx,$dy,$r) if ([Math]::Abs($dx) -lt 0.6 -or [Math]::Abs($dy) -lt 0.6) { '!core' } else { 'cg' } }
    WC $g 17 5.5 0 2.2 '!core'
    WB $g 21 4 26 6 'm'; WB $g 27 4 29 6 '!ht'; WB $g 30 3 31 7 'q'
    WB $g 8 9 10 10 'g'; WB $g 7 11 9 11 'g'; WP $g 11 9 '!trig' } }

# ACCELERATES: a barrel threaded through five rings set ever closer together; the light jumps
# from ring to ring, faster as it goes.
$guns += @{ n='PulseAccelerator'; W=33; H=11; t=5; dark='0A100C'; glow=@('rgHot','rgMid')
  pal=@{ d='3A4A3E'; f='5A6E5E'; m='7A887E'; rg='4A5A50'; rgHot='B0FF6A'; rgMid='6AA048'; q='3A463E'; g='2A342C'; trig='141A16' }
  d={ param($g,$f)
    WB $g 0 4 6 6 'd'; WB $g 7 3 13 7 'f'; WB $g 14 4 30 5 'm'
    $xs = @(16,20,23,25,27); $hot = @(@(0),@(1),@(2,3),@(4))[$f]; $mid = @(@(4),@(0),@(1),@(2,3))[$f]
    for ($i=0;$i -lt 5;$i++){ WB $g $xs[$i] 2 $xs[$i] 7 $(if ($hot -contains $i) { '!rgHot' } elseif ($mid -contains $i) { '!rgMid' } else { 'rg' }) }
    WB $g 31 3 32 6 'q'; WB $g 7 8 9 9 'g'; WB $g 6 10 8 10 'g'; WP $g 10 8 '!trig' } }

# DEAD WEIGHT: an armoured adamantite railgun, closed rails, a slug in the breech window; the heat
# between its rails pulses toward the muzzle.
$guns += @{ n='RailgunMkII'; W=36; H=12; t=8; dark='120608'; glow=@('gap','gHot')
  pal=@{ d='5A1A22'; a='A02A34'; win='1A1014'; slug='C8C8D0'; r='7A7E88'; gap='6A1A10'; gHot='FF8A3A'; q='4A4E58'; g='2E2226'; trig='140E10' }
  d={ param($g,$f)
    WB $g 0 4 7 7 'd'; WB $g 0 8 3 8 'd'; WB $g 8 2 17 8 'a'; WB $g 13 4 16 6 '!win'; WB $g 14 5 16 5 '!slug'
    WB $g 18 2 33 4 'r'; WB $g 18 6 33 8 'r'
    for ($x=18;$x -le 33;$x++){ WP $g $x 5 $(if ((WMod ($x - 4 * $f) 16) -lt 4) { '!gHot' } else { '!gap' }) }
    WB $g 22 1 24 1 'a'; WB $g 29 1 31 1 'a'; WB $g 34 1 35 9 'q'
    WB $g 8 9 10 10 'g'; WB $g 7 11 9 11 'g'; WP $g 11 9 '!trig' } }

# NOVA: a deep-blue cannon whose muzzle is a gold four-pointed star holding a small sun; the sun
# flares.
$guns += @{ n='NovaCannon'; W=31; H=15; t=7; dark='080C1E'; glow=@('sun','flare')
  pal=@{ d='1E2A5A'; f='2E3E7A'; gd='D8A840'; m='3A4A80'; sun='FFD870'; flare='FFE8A0'; g='1E2448'; trig='0E1228' }
  fr=@{ sun=@('FFB040','FFD870','FFFFE0','FFD870') }
  d={ param($g,$f)
    WB $g 0 6 5 10 'd'; WB $g 6 4 16 11 'f'; WB $g 6 4 16 4 'gd'; WB $g 6 11 16 11 'gd'; WB $g 17 6 21 9 'm'
    WC $g 25 7.5 2.3 3.3 'gd'; WC $g 25 7.5 0 2.3 '!sun'
    WB $g 24 1 25 3 'gd'; WB $g 24 12 25 14 'gd'; WB $g 29 7 30 8 'gd'
    foreach ($p in @(@(@(21,3),@(29,12)), @(), @(@(29,3),@(21,12)), @())[$f]) { WP $g $p[0] $p[1] '!flare' }
    WB $g 7 12 9 13 'g'; WB $g 6 14 8 14 'g'; WP $g 10 12 '!trig' } }

# HELD BEAM: a long white lance of a gun with a magenta channel down its length and a focusing
# crystal at the tip; the beam crackles down the channel.
$guns += @{ n='HyperBeam'; W=36; H=10; t=5; dark='100818'; glow=@('chn','chnHot','cr')
  pal=@{ d='4A2A5A'; f='D8C8E8'; fn='A030C0'; m='B8A8D0'; chn='C040E0'; chnHot='FFD0FF'; cr='FFB0F0'; g='3A2848'; trig='1A1022' }
  fr=@{ cr=@('FF6AE0','FFB0F0','FFFFFF','FFB0F0') }
  d={ param($g,$f)
    WB $g 0 3 5 5 'd'; WB $g 0 6 2 6 'd'; WB $g 6 2 12 6 'f'; WB $g 8 1 11 1 'fn'; WB $g 9 7 11 7 'fn'
    WB $g 13 3 28 5 'm'; WB $g 29 4 31 4 'm'
    for ($x=13;$x -le 31;$x++){ WP $g $x 4 $(if ((WMod ($x - 2 * $f) 8) -lt 2) { '!chnHot' } else { '!chn' }) }
    WP $g 33 2 '!cr'; WB $g 32 3 34 3 '!cr'; WB $g 32 4 35 4 '!cr'; WB $g 32 5 34 5 '!cr'; WP $g 33 6 '!cr'
    WB $g 5 7 7 8 'g'; WB $g 4 9 6 9 'g'; WP $g 8 7 '!trig' } }

# GRAVITY: a launcher that holds its neutron orb in two claws; the orb's light turns and a mote
# circles it.
$guns += @{ n='NeutronLauncher'; W=30; H=15; t=7; dark='080A14'; glow=@('orbCore','orb','orbHot','grv')
  pal=@{ d='2A3040'; f='3A4458'; band='5A6A84'; vent='141824'; cl='6A7890'; orbCore='F0FAFF'; orb='6A9AE0'; orbHot='C8E8FF'; grv='A8D0FF'; g='22283A'; trig='10141E' }
  d={ param($g,$f)
    WB $g 0 6 5 10 'd'; WB $g 6 4 17 11 'f'; WB $g 6 7 17 8 'band'; foreach ($x in 9,12,15) { WB $g $x 5 $x 6 '!vent'; WB $g $x 9 $x 10 '!vent' }
    WL $g 18 5 20 3 'cl'; WB $g 21 3 25 3 'cl'; WP $g 26 4 'cl'; WL $g 18 10 20 12 'cl'; WB $g 21 12 25 12 'cl'; WP $g 26 11 'cl'
    WC $g 24 7.5 0 3.2 { param($dx,$dy,$r) if ($r -lt 1.5) { '!orbCore' } elseif ((WMod ([Math]::Floor([Math]::Atan2($dy,$dx) / (2 * [Math]::PI) * 8 + 2 * $script:F)) 8) -lt 2) { '!orbHot' } else { '!orb' } }
    $p = @(@(28,3),@(29,8),@(28,12),@(24,14))[$f]; WP $g $p[0] $p[1] '!grv'
    WB $g 7 12 9 13 'g'; WB $g 6 14 8 14 'g'; WP $g 10 12 '!trig' } }

# QUANTUM LEAP: over its barrel floats a second one that is and isn't there -- whole, broken,
# gone, broken.
$guns += @{ n='QuantumRifle'; W=31; H=13; t=8; dark='08121A'; glow=@('qc','ghost')
  pal=@{ d='2A3A4A'; f='8AC8D8'; qc='6AF0FF'; m='5A7888'; q='3A5464'; ghost='8AF0FF'; g='22303C'; trig='101820' }
  fr=@{ qc=@('6AF0FF','FFFFFF','6AF0FF','3AB0D0') }
  d={ param($g,$f)
    WB $g 0 5 6 7 'd'; WB $g 0 8 2 9 'd'; WB $g 7 4 14 8 'f'; WP $g 11 6 '!qc'; WB $g 15 5 28 6 'm'; WB $g 29 4 30 7 'q'
    if ($f -eq 0) { WB $g 15 2 28 2 '!ghost'; WB $g 29 1 30 3 '!ghost' }
    if ($f -eq 1) { for ($x=15;$x -le 28;$x+=2){ WP $g $x 2 '!ghost' }; WP $g 29 2 '!ghost' }
    if ($f -eq 3) { for ($x=16;$x -le 28;$x+=2){ WP $g $x 2 '!ghost' }; WP $g 30 2 '!ghost' }
    WB $g 7 9 9 10 'g'; WB $g 6 11 8 12 'g'; WP $g 10 9 '!trig' } }

# SINGULARITY: a long dark rifle forked at the muzzle round a black hole, the light bending round
# it turning.
$guns += @{ n='SingularityRifle'; W=36; H=14; t=6; dark='06040C'; glow=@('lens','lensHot')
  pal=@{ d='2A1A3E'; f='3E2A5A'; s='2A2040'; m='5A4A78'; pr='8A7AB0'; bh='000000'; lens='9A5AE0'; lensHot='F0D8FF'; g='1E1430'; trig='0E0A16' }
  d={ param($g,$f)
    WB $g 0 5 7 8 'd'; WB $g 0 9 3 10 'd'; WB $g 8 3 18 9 'f'; WB $g 10 1 16 2 's'; WB $g 19 5 28 7 'm'
    WL $g 27 4 28 3 'pr'; WB $g 29 3 33 3 'pr'; WL $g 27 8 28 9 'pr'; WB $g 29 9 33 9 'pr'
    WC $g 32 6.5 0 1.8 '!bh'
    WC $g 32 6.5 1.8 2.9 { param($dx,$dy,$r) if ((WMod ([Math]::Floor([Math]::Atan2($dy,$dx) / (2 * [Math]::PI) * 8 + 2 * $script:F)) 8) -lt 2) { '!lensHot' } else { '!lens' } }
    WB $g 8 10 10 11 'g'; WB $g 7 12 9 13 'g'; WP $g 11 10 '!trig' } }

# STELLAR TRAIL: a midnight railgun braced in gold, starlight between its rails, a constellation
# on its stock that twinkles star by star, a star at the muzzle.
$guns += @{ n='StellarRailgun'; W=37; H=11; t=9; dark='04060E'; glow=@('sg','cOn','starc','ray')
  pal=@{ d='141A3A'; f='1E2858'; r='2E3A6E'; gd='D8B050'; sg='2A3A8A'; cOn='FFF0B0'; cOff='6A7AB0'; starc='FFFFFF'; ray='FFE8A0'; g='10142E'; trig='080A18' }
  fr=@{ ray=@('FFE8A0','FFFFFF','FFE8A0','B0A070') }
  d={ param($g,$f)
    WB $g 0 3 7 6 'd'; WB $g 0 7 3 7 'd'; WB $g 8 2 17 7 'f'
    WB $g 18 2 34 3 'r'; WB $g 18 6 34 7 'r'; WB $g 18 4 34 5 '!sg'; WB $g 22 2 22 7 'gd'; WB $g 28 2 28 7 'gd'
    $pts = @(@(3,4),@(5,5),@(10,3),@(12,5),@(15,4)); for ($i=0;$i -lt 5;$i++){ WP $g $pts[$i][0] $pts[$i][1] $(if (($i % 4) -eq $f) { '!cOn' } else { '!cOff' }) }
    WB $g 35 4 36 5 '!starc'; WP $g 35 3 '!ray'; WP $g 35 6 '!ray'
    WB $g 9 8 11 9 'g'; WB $g 8 10 10 10 'g'; WP $g 12 8 '!trig' } }

# STARFALL: a pearl-and-gold gun with a golden halo round its barrel; a star falls into it.
$guns += @{ n='CelestialBeam'; W=34; H=13; t=7; dark='1E1810'; glow=@('hl','fs','fsT')
  pal=@{ w='F0ECE4'; f='E8E4DA'; gdl='D8B040'; m='D8D0C0'; q='C89A30'; hl='FFD860'; hlB='B08A30'; fs='FFFFFF'; fsT='FFE8A0'; g='8A7A5A'; trig='3A3020' }
  d={ param($g,$f)
    WB $g 0 5 6 7 'w'; WB $g 0 8 2 8 'w'; WB $g 7 4 16 8 'f'; WB $g 7 6 16 6 '!gdl'; WB $g 17 5 28 7 'm'; WB $g 29 4 30 8 'q'
    foreach ($y in 3,4,8,9) { WP $g 22 $y '!hlB' }; WB $g 23 2 25 2 '!hl'; WB $g 23 10 25 10 '!hl'; WB $g 26 3 26 9 '!hl'
    foreach ($p in @(@(,@(32,0,'fs')), @(@(30,1,'fs'),@(31,0,'fsT')), @(@(28,2,'fs'),@(29,1,'fsT'),@(30,0,'fsT')), @(@(26,2,'fs'),@(27,1,'fsT')))[$f]) { WP $g $p[0] $p[1] ('!' + $p[2]) }
    WB $g 8 9 10 10 'g'; WB $g 7 11 9 12 'g'; WP $g 11 9 '!trig' } }

# ANNIHILATION: a black cannon with a magnetic bottle -- two coils in a cage -- holding a drop
# of antimatter that turns itself inside out.
$guns += @{ n='AntimatterCannon'; W=33; H=15; t=7; dark='060408'; glow=@('amA','fld')
  pal=@{ d='1A121E'; f='241A2A'; pk='FF4AB0'; cl='6A5A7A'; m='4A3E58'; fld='8A3A8A'; amA='FF6AC8'; amB='120814'; q='3A2E48'; g='1A141E'; trig='0A060C' }
  fr=@{ fld=@('8A3A8A','C85AC8','8A3A8A','5A2A5A') }
  d={ param($g,$f)
    WB $g 0 6 5 10 'd'; WB $g 6 4 16 11 'f'; WB $g 6 7 16 7 '!pk'; WB $g 17 6 17 9 'm'
    WB $g 18 3 18 12 'cl'; WB $g 26 3 26 12 'cl'; WB $g 19 3 25 3 'm'; WB $g 19 12 25 12 'm'; WB $g 19 4 25 4 '!fld'; WB $g 19 11 25 11 '!fld'
    WC $g 22 7.5 0 2.6 { param($dx,$dy,$r) if (($r -lt 1.3) -xor (($script:F % 2) -eq 1)) { '!amB' } else { '!amA' } }
    WB $g 27 6 30 9 'm'; WB $g 31 5 32 10 'q'
    WB $g 7 12 9 13 'g'; WB $g 6 14 8 14 'g'; WP $g 10 12 '!trig' } }

# TWIN REACTOR: a white cannon with two green reactor cores and two barrels; the cores pulse in
# turn and their light runs down the barrels.
$guns += @{ n='EterniaReactorCannon'; W=35; H=15; t=7; dark='101216'; glow=@('c1','c2','flowHot')
  pal=@{ d='5A6068'; f='C8CCD4'; c1='6AFF8A'; c2='6AFF8A'; m='8A909A'; q='5A606A'; flowHot='C8FFD8'; g='3A3E46'; trig='1A1C20' }
  fr=@{ c1=@('6AFF8A','D8FFE0','6AFF8A','2A9A4A'); c2=@('6AFF8A','2A9A4A','6AFF8A','D8FFE0') }
  d={ param($g,$f)
    WB $g 0 6 5 10 'd'; WB $g 6 3 17 12 'f'; WB $g 9 5 12 6 '!c1'; WB $g 9 9 12 10 '!c2'
    WB $g 18 3 30 5 'm'; WB $g 18 9 30 11 'm'; WB $g 22 6 22 8 'f'; WB $g 27 6 27 8 'f'
    for ($x=19;$x -le 29;$x++){ if ((WMod ($x - 3 * $f) 12) -lt 2) { WP $g $x 4 '!flowHot' }; if ((WMod ($x - 3 * $f - 6) 12) -lt 2) { WP $g $x 10 '!flowHot' } }
    WB $g 31 2 33 6 'q'; WB $g 31 8 33 12 'q'
    WB $g 7 13 9 14 'g'; WP $g 10 13 '!trig' } }

# ---------------------------------------------------------------------------------------------
$Only = $env:ETERNIA_ONLY
# A part's lit top sinks this far toward warm white: vanilla's gun metal shines near white
# (Megashark contrast 0.86), and a softer light read as mud. One rim tone per material: WShade
# already lights each part's top, and a second rim tone per material doubled the colour count.
$lightK = 0.50; $rimK = @(0.76, 0.76); $mergeT = 10
if ($env:ETERNIA_GUN_MERGE) { $mergeT = [int]$env:ETERNIA_GUN_MERGE }
if ($env:ETERNIA_GUN_LIGHT) { $lightK = [double]$env:ETERNIA_GUN_LIGHT }
if ($env:ETERNIA_GUN_RIM) { $rimK = @($env:ETERNIA_GUN_RIM -split ',' | % { [double]$_ }) }
$made = @()
# Redrawn one by one with codixel (D-069): a sprite that a design in tools/weapons writes belongs to
# gen_weapons.js and is skipped here.
$byJs = @(Get-ChildItem (Join-Path $PSScriptRoot 'weapons') -Filter *.js | % { [regex]::Matches((Get-Content -Raw $_.FullName), 'path:\s*"[^"]*/(\w+)"') | % { $_.Groups[1].Value } })
foreach ($s in $guns) {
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
  Write-Host ("  {0,-26} {1}x{2} a frame   (`"{0}`", 4, {3})," -f $s.n, $sheet.Width, ($sheet.Height / 4), $s.t)
}
$prev = Join-Path $env:TEMP "eternia_guns_preview.png"
WPreview $made $prev 3
foreach ($m in $made) { $m.B.Dispose() }
Write-Host ("{0} guns (preview: {1})" -f $made.Count, $prev)
