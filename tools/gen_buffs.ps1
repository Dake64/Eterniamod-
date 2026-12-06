$ErrorActionPreference="Stop"
. (Join-Path $PSScriptRoot "sprite-kit.ps1")

# tools/gen_buffs.ps1 -- icons for the 20 buffs that had none of their own: the 14 potion buffs (they showed
# the Empty Soul), the three minion buffs (the Summoner Soul) and Soul Violation (it reused
# Soul Less), plus Bleed and Soul Less, which turned out to share one image. Vanilla buff icons are 32x32 at 2x2 (Buff_1..25 decoded: 100 % 2x2 blocks), so
# each icon here is 16x16 art px.
#
# A potion buff is the potion's flask with its liquid and a white glyph for what it does, so
# the buff bar reads at a glance: sword, sparkle, arrow, paw, chevrons, shield, snowflake,
# bolt, eye, fist, fang, gear. The Eternal Feast is food, not a flask. The minion buffs are
# the family's mark (paw, three wisps, a drone) and Soul Violation is a soul gem cracked open.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_buffs.ps1

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath)
$buffs = Join-Path $repoRoot "Content\Buffs"

# glyphs drawn in the liquid (white), centred around (8, 10)
$glyphs = @{
  sword    = { param($g) Seg $g 5.5 12.5 10.5 7.5 1.1 'gl'; Seg $g 6 8 7.5 9.5 0.8 'gl' }
  sparkle  = { param($g) Seg $g 8 7 8 13 0.9 'gl'; Seg $g 5 10 11 10 0.9 'gl'; Px $g 6 8 'gl'; Px $g 10 12 'gl' }
  arrow    = { param($g) Seg $g 5.5 12.5 10.5 7.5 1.0 'gl'; Seg $g 8 7.5 10.5 7.5 0.9 'gl'; Seg $g 10.5 7.5 10.5 10 0.9 'gl' }
  paw      = { param($g) Ellipse $g 8 11.2 2.2 1.7 'gl'; Px $g 5.5 8.5 'gl'; Px $g 7.2 7.6 'gl'; Px $g 8.8 7.6 'gl'; Px $g 10.5 8.5 'gl' }
  chevron  = { param($g) Poly $g @(8,7,11.5,10.5,10,11.5,8,9.4,6,11.5,4.5,10.5) 'gl' }
  chevron2 = { param($g) Poly $g @(8,6.6,11.2,9.6,10,10.4,8,8.6,6,10.4,4.8,9.6) 'gl'; Poly $g @(8,10,11.2,13,10,13.8,8,12,6,13.8,4.8,13) 'gl' }
  shield   = { param($g) Poly $g @(5,7.5,11,7.5,11,10.5,8,13.5,5,10.5) 'gl'; Px $g 8 9.6 'lq2' }
  snow     = { param($g) Seg $g 8 7 8 13 0.8 'gl'; Seg $g 5.2 8.5 10.8 11.5 0.8 'gl'; Seg $g 5.2 11.5 10.8 8.5 0.8 'gl' }
  bolt     = { param($g) Poly $g @(9,6.5,6,10.4,8,10.4,7,13.8,10.4,9.4,8.4,9.4) 'gl' }
  eye      = { param($g) Ellipse $g 8 10.2 3.4 2 'gl'; Ellipse $g 8 10.2 1.3 1.3 'lq2' }
  fist     = { param($g) Box $g 5.5 8.5 10.5 12.5 'gl'; Px $g 5.5 9.5 'lq2'; Px $g 7 9.5 'lq2'; Px $g 8.5 9.5 'lq2' }
  fang     = { param($g) Poly $g @(5.5,7.5,8,7.5,7.2,13.5) 'gl'; Poly $g @(8.4,7.5,10.8,7.5,9.6,12.5) 'gl' }
  gear     = { param($g) Ellipse $g 8 10.2 2.8 2.8 'gl'; foreach ($a in 0,45,90,135,180,225,270,315) { $r=[Math]::PI*$a/180; Px $g (8+3.5*[Math]::Cos($r)) (10.2+3.5*[Math]::Sin($r)) 'gl' }; Ellipse $g 8 10.2 1.1 1.1 'lq2' }
}

function Flask($g,$glyph){
  Box $g 6.5 0 9.4 1 'cork'
  Box $g 6 1 9.9 4.5 'glass'
  Ellipse $g 8 10 5.6 5.4 'glass'
  # the liquid fills the flask from a little below the shoulder
  for ($y=7;$y -le 15;$y++){ for ($x=2;$x -le 13;$x++){ $dx=($x+0.5-8)/5.6; $dy=($y+0.5-10)/5.4; if ($dx*$dx+$dy*$dy -le 0.72) { Px $g $x $y 'lq' } } }
  & $glyphs[$glyph] $g
  Px $g 4 8 'shine'; Px $g 4 9 'shine'
}

$potions = @(
 @{ n='WarriorsBrewBuff';      lq='C83030'; glyph='sword' },
 @{ n='ArcanistsBrewBuff';     lq='6A50E0'; glyph='sparkle' },
 @{ n='HuntersBrewBuff';       lq='3E9A3A'; glyph='arrow' },
 @{ n='PackleadersBrewBuff';   lq='D08A28'; glyph='paw' },
 @{ n='BattleTonicBuff';       lq='E0A020'; glyph='chevron' },
 @{ n='GrandBattleTonicBuff';  lq='F0C040'; glyph='chevron2' },
 @{ n='WardingTonicBuff';      lq='4A7AB0'; glyph='shield' },
 @{ n='CoolantDraughtBuff';    lq='40C8E8'; glyph='snow' },
 @{ n='AdrenalineDraughtBuff'; lq='FF5A3A'; glyph='bolt' },
 @{ n='FocusDraughtBuff';      lq='30B0A0'; glyph='eye' },
 @{ n='WarcryDraughtBuff';     lq='C04020'; glyph='fist' },
 @{ n='BloodlustDraughtBuff';  lq='8A1020'; glyph='fang' },
 @{ n='OverdriveDraughtBuff';  lq='3A7AFF'; glyph='gear' }
)

$made=@()
foreach ($p in $potions) {
  $g = NewGrid 16 16
  Flask $g $p.glyph
  $lq = C $p.lq
  $pal = @{ cork=(Tone '8A6A42'); glass=(Tone 'B8C8D8' 0.4 0.3); lq=(Tone $p.lq 0.28 0.3); gl='FFFFFF'; lq2=(Hex (Mix $lq ([System.Drawing.Color]::Black) 0.35)); shine='FFFFFF' }
  $bmp = Finish $g $pal '1A1E2A' @('gl','shine','lq2')
  SavePng $bmp (Join-Path $buffs ($p.n + ".png")); $made += @{N=$p.n;B=$bmp;F=1}
}

# Eternal Feast: a roast on the bone with a curl of steam
$g = NewGrid 16 16
Seg $g 3 13.5 7 9.5 2.2 'bone'; Ellipse $g 2.6 13.6 1.5 1.5 'bone'
Ellipse $g 10 7.6 4.8 4.4 'meat'; Ellipse $g 11.5 6.8 2 1.6 'crust'
Seg $g 9 1 9.6 2.6 0.8 'steam'; Seg $g 12 0.4 11.4 2.4 0.8 'steam'
$bmp = Finish $g @{ bone=(Tone 'F0E8D0' 0.2 0.3); meat=(Tone 'A85030'); crust=(Tone 'D08050' 0.3 0.3); steam='E0E8F0' } '2A1A12' @('steam')
SavePng $bmp (Join-Path $buffs "EternalFeastBuff.png"); $made += @{N='EternalFeastBuff';B=$bmp;F=1}

# Beast pack: a paw on a dark disc
$g = NewGrid 16 16
Ellipse $g 8 8 7.4 7.4 'disc'
Ellipse $g 8 10 3 2.4 'paw'; Ellipse $g 4.4 6.4 1.3 1.3 'paw'; Ellipse $g 6.8 4.8 1.3 1.3 'paw'; Ellipse $g 9.4 4.8 1.3 1.3 'paw'; Ellipse $g 11.8 6.4 1.3 1.3 'paw'
$bmp = Finish $g @{ disc=(Tone '3A2A1A' 0.2 0.3); paw=(Tone 'E0A040' 0.3 0.3) } '14100A'
SavePng $bmp (Join-Path $buffs "BeastMinionBuff.png"); $made += @{N='BeastMinionBuff';B=$bmp;F=1}

# Legion: three wisps in a triangle
$g = NewGrid 16 16
Ellipse $g 8 8 7.4 7.4 'disc'
foreach ($c in @(@(8,4.4),@(4.6,10.4),@(11.4,10.4))) { Poly $g @(($c[0]-1.6),($c[1]+1),$c[0],($c[1]-2.6),($c[0]+1.6),($c[1]+1)) 'wisp'; Ellipse $g $c[0] ($c[1]+1) 1.8 1.7 'wisp'; Px $g $c[0] ($c[1]+1) 'core' }
$bmp = Finish $g @{ disc=(Tone '221A34' 0.2 0.3); wisp=(Tone 'B070FF' 0.3 0.3); core='F4E8FF' } '0E0A18' @('core')
SavePng $bmp (Join-Path $buffs "LegionMinionBuff.png"); $made += @{N='LegionMinionBuff';B=$bmp;F=1}

# Drones: a quadcopter seen from the side
$g = NewGrid 16 16
Ellipse $g 8 8 7.4 7.4 'disc'
Seg $g 2.5 5 13.5 5 1.0 'rotor'; Seg $g 5 5.6 5 7.4 1.0 'dark'; Seg $g 11 5.6 11 7.4 1.0 'dark'
Ellipse $g 8 9.6 4.6 2.6 'hull'; Ellipse $g 10.4 9.6 1.4 1.4 'lens'; Px $g 5.6 9.4 'led'
$bmp = Finish $g @{ disc=(Tone '1C2430' 0.2 0.3); rotor='A8B4C0'; dark='2A3038'; hull=(Tone 'A0A8B0'); lens='40E0FF'; led='FF4040' } '0C1018' @('rotor','lens','led')
SavePng $bmp (Join-Path $buffs "DroneMinionBuff.png"); $made += @{N='DroneMinionBuff';B=$bmp;F=1}

# Soul Violation: a soul gem split by a crack, glowing red where it broke
$g = NewGrid 16 16
Poly $g @(8,0.6,13.4,6,8,15.4,2.6,6) 'gem'
Poly $g @(8,3,11,6,8,12.6,5,6) 'gem2'
Seg $g 8.6 2.4 7 6.6 0.9 'crack'; Seg $g 7 6.6 9.2 9.6 0.9 'crack'; Seg $g 9.2 9.6 7.6 13.4 0.9 'crack'
Px $g 6 5.4 'ember'; Px $g 10 8.8 'ember'; Px $g 8.4 11.4 'ember'
$bmp = Finish $g @{ gem=(Tone '6A2A38' 0.25 0.35); gem2=(Tone '9A3A48' 0.3 0.3); crack='140608'; ember='FF6A50' } '1A0A0E' @('crack','ember')
SavePng $bmp (Join-Path $buffs "SoulViolationDebuff.png"); $made += @{N='SoulViolationDebuff';B=$bmp;F=1}


# ---- The two old icons turned out to be the SAME image (BuffIconSourceSmokeTest caught it):
# Bleed and Soul Less shared one 30x30. Bleed is a drop of blood over a cut; Soul Less is a
# soul gem gone dark and hollow.
$g = NewGrid 16 16
Poly $g @(8,0.6,12.6,8,8,9,3.4,8) 'drop'; Ellipse $g 8 9.6 4.6 4.4 'drop'
Ellipse $g 6.4 9 1.2 1.4 'shine'
Seg $g 2 14.5 14 14.5 1.2 'cut'; Px $g 4 13 'drip'; Px $g 11 13 'drip'
$bmp = Finish $g @{ drop=(Tone 'C41E2D' 0.3 0.35); shine='FFC0C8'; cut='4A0A12'; drip='E04050' } '2A060A' @('shine','drip')
SavePng $bmp (Join-Path $buffs "BleedDebuff.png"); $made += @{N='BleedDebuff';B=$bmp;F=1}

$g = NewGrid 16 16
Poly $g @(8,0.6,13.4,6,8,15.4,2.6,6) 'gem'
Poly $g @(8,3.4,10.8,6,8,12.2,5.2,6) 'hollow'
Seg $g 5.6 7.6 10.4 11.4 0.9 'x'; Seg $g 10.4 7.6 5.6 11.4 0.9 'x'
$bmp = Finish $g @{ gem=(Tone '5A5A66' 0.25 0.35); hollow='1A1A22'; x='8A8A96' } '141418' @('hollow','x')
SavePng $bmp (Join-Path $buffs "SoulLessDebuff.png"); $made += @{N='SoulLessDebuff';B=$bmp;F=1}

# ---- The Elementalist's Ice on an NPC (2026-09-24): the chill, the deep chill and the freeze.
# A snowflake on a frost disc; the same, darker and ringed; a block of ice with a foe's shadow
# caught inside.
$g = NewGrid 16 16
Ellipse $g 8 8 7.4 7.4 'disc'
Seg $g 8 2.2 8 13.8 1.0 'flake'; Seg $g 3 5.2 13 10.8 1.0 'flake'; Seg $g 3 10.8 13 5.2 1.0 'flake'
Px $g 6.6 3.4 'flake'; Px $g 9.4 3.4 'flake'; Px $g 6.6 12.6 'flake'; Px $g 9.4 12.6 'flake'; Px $g 8 8 'core'
$bmp = Finish $g @{ disc=(Tone '1E3A5A' 0.2 0.3); flake=(Tone 'C8F0FF' 0.2 0.2); core='FFFFFF' } '0A1420' @('core')
SavePng $bmp (Join-Path $buffs "ElementalChill.png"); $made += @{N='ElementalChill';B=$bmp;F=1}

$g = NewGrid 16 16
Ellipse $g 8 8 7.4 7.4 'ring'; Ellipse $g 8 8 6 6 'disc'
Seg $g 8 3.2 8 12.8 1.1 'flake'; Seg $g 3.8 5.6 12.2 10.4 1.1 'flake'; Seg $g 3.8 10.4 12.2 5.6 1.1 'flake'
Px $g 8 8 'core'
$bmp = Finish $g @{ ring=(Tone '4AA0E0' 0.25 0.3); disc=(Tone '0E2440' 0.2 0.3); flake=(Tone '80D8FF' 0.25 0.25); core='E8FAFF' } '06101C' @('core')
SavePng $bmp (Join-Path $buffs "ElementalDeepChill.png"); $made += @{N='ElementalDeepChill';B=$bmp;F=1}

$g = NewGrid 16 16
Poly $g @(3,2,13,2,14.4,4,14.4,14,2,14,1.6,4) 'ice'
Ellipse $g 8 9 3.4 3.8 'shadow'
Seg $g 3.6 3.6 6 3.6 0.9 'shine'; Seg $g 3.6 3.6 3.6 6 0.9 'shine'; Px $g 12.4 12 'shine'
$bmp = Finish $g @{ ice=(Tone '9ADCF8' 0.25 0.3); shadow=(Tone '3A6A8A' 0.2 0.2); shine='FFFFFF' } '10283A' @('shine')
SavePng $bmp (Join-Path $buffs "ElementalFrozen.png"); $made += @{N='ElementalFrozen';B=$bmp;F=1}

# ---- Two Energy Gunner signatures on an NPC (D-051, step 5, 2026-12-05). ELECTRIFIED (the Arc
# Cannon: 8 defense off): a steel plate cracked by a yellow lightning bolt. ION CHARGE (the Ion
# Rifle): a dark disc ringed in cyan, five charge dots round a white ion.
$g = NewGrid 16 16
Poly $g @(2,2.5,14,2.5,14,9,8,14.6,2,9) 'plate'
Poly $g @(9.6,1.2,5,8.4,7.8,8.4,6,14.8,11.4,6.6,8.6,6.6,10.6,1.2) 'bolt'
Seg $g 3.4 4 5.4 4 0.8 'shine'
$bmp = Finish $g @{ plate=(Tone '7A8290' 0.25 0.3); bolt=(Tone 'FFE85A' 0.2 0.2); shine='E8EEF4' } '262A32' @('bolt','shine')
SavePng $bmp (Join-Path $buffs "Electrified.png"); $made += @{N='Electrified';B=$bmp;F=1}

$g = NewGrid 16 16
Ellipse $g 8 8 7.4 7.4 'ring'; Ellipse $g 8 8 5.8 5.8 'disc'
for ($i=0;$i -lt 5;$i++) { $a=-[Math]::PI/2+$i*2*[Math]::PI/5; Px $g (8+4*[Math]::Cos($a)) (8+4*[Math]::Sin($a)) 'charge' }
Ellipse $g 8 8 1.6 1.6 'core'
$bmp = Finish $g @{ ring=(Tone '40C8E8' 0.25 0.3); disc=(Tone '102838' 0.2 0.3); charge='A0F4FF'; core='FFFFFF' } '06141C' @('charge','core')
SavePng $bmp (Join-Path $buffs "IonCharge.png"); $made += @{N='IonCharge';B=$bmp;F=1}

Montage $made (Join-Path $env:TEMP "eternia_buffs_preview.png") 4 6
Write-Host ("{0} buff icons (preview: {1}\eternia_buffs_preview.png)" -f $made.Count,$env:TEMP)
