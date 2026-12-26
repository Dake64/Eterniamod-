# tools/gen_poster.ps1 -- the #mod-news poster of a finished subclass (2026-12-05).
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_poster.ps1 -Name gunslinger -Out docs\discord-posts\<date>-gunslinger-finished.png
#
# The layout of the 0.8 posters (the Cursed Mage's, the Elementalist's, the Archer's): a title and
# a line, three cards for the mechanic, the armour sets WORN (frame 0 of the mod's own sheets over
# the vanilla player's skin), the weapons with their signature, and the accessory family. Those
# were drawn by a script that lived in a session's scratch folder and was lost; this one lives in
# tools/. Add a subclass by adding an entry to $posters.
#
# Vanilla's player skin (Player_0_*.xnb) is decoded to %TEMP%\eternia_vanilla by tools/xnbdump --
# the .xnb is COPIED there first, because xnbdump writes its output beside the file it reads.
# Nothing of Re-Logic's goes into the repo: the poster only shows the skin under the mod's armour.
param([Parameter(Mandatory)][string]$Name, [Parameter(Mandatory)][string]$Out)
$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Drawing

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath)
$armorDir = Join-Path $repoRoot "Content\Items\Armor"

$posters = @{
  gunslinger = @{
    Title = 'THE GUNSLINGER'
    Line  = "Weak points only you see, then Dead Eye $([char]0x2014) finished, out now in Eternia 0.9"
    Cards = @(
      @{ Icon='Content\Items\Weapons\Ranger\MythrilRipper.png'; Head='THE WEAK POINTS'; Text='Only you see them on foes and bosses: a coloured rhombus and a verb' }
      @{ Icon='Content\Items\Weapons\Ranger\Suppressor.png';    Head='THE VERBS';       Text='Shatter, interrupt, cripple, disarm, expose, rupture: the bullet crits and does it' }
      @{ Icon='Content\Items\Weapons\Ranger\VortexRipper.png';  Head='DEAD EYE';        Text='Q: the next shot flies to the point nearest your cursor and hits x5' }
    )
    Sets = @(
      @{ Stage='EARLY HARDMODE';              Name='DUELIST';        Head='DuelistTricorne';  Body='DuelistCoat';        Legs='DuelistBoots';          Bonus='The Sight: points look 20% bigger, verbs last 20% longer' }
      @{ Stage='AFTER THE MECHANICAL BOSSES'; Name='GUNSLINGER RIG'; Head='GunslingerRigHelm'; Body='GunslingerRigChest'; Legs='GunslingerRigGreaves'; Bonus='The Rhythm: your points scar 35% shorter' }
      @{ Stage='AFTER GOLEM';                 Name='MARSHAL';        Head='MarshalHat';       Body='MarshalDuster';      Legs='MarshalSpurs';          Bonus='The Shot: the called shot hits 50% harder, its verb lasts 50% longer' }
    )
    WeaponsHead = 'FIFTEEN GUNS, EACH WITH ITS OWN SIGNATURE'
    Weapons = @(
      @('ScrapPistol','Scrap Pistol','HEAVY 5TH ROUND'), @('TwinDerringer','Twin Derringer','TWO BARRELS'),
      @('RattlerSMG','Rattler SMG','POISON'), @('Chatterbox','Chatterbox','CLOSE AND HARD'),
      @('HellfireRepeater','Hellfire Repeater','BURNS'), @('MythrilRipper','Mythril Ripper','BIGGER POINTS'),
      @('Autoloader','Autoloader','EXTRA PELLETS'), @('Suppressor','Suppressor','FEEDS DEAD EYE'),
      @('TwinVortexSMG','Twin Vortex SMG','PIERCES'), @('FrostSweeper','Frost Sweeper','FROSTBURN'),
      @('ChlorophyteAutogun','Chlorophyte Autogun','SPORE BURST'), @('SpectralShredder','Spectral Shredder','THROUGH WALLS'),
      @('StormMinigun','Storm Minigun','THUNDER ROUNDS'), @('VortexRipper','Vortex Ripper','FASTER BULLETS'),
      @('SingularityBarrage','Singularity Barrage','COLLAPSES')
    )
    WeaponDir = 'Content\Items\Weapons\Ranger'
    FamilyHead = 'AN ACCESSORY FAMILY THAT FUSES INTO ONE'
    Family = @(
      @('RecoilDamper','Recoil Damper'), @('HotStreakRig','Hot Streak Rig'), @('DeadEyeRegulator','Dead Eye Regulator'),
      @('QuickdrawHolster','Quickdraw Holster'), @('EternalSight','Eternal Sight'), @('DuelCovenant','Covenant of the Duel')
    )
    FamilyDir = 'Content\Items\Accessories'
  }
  energy = @{
    Title = 'THE ENERGY GUNNER'
    Line  = "The heat is spent in one ray $([char]0x2014) finished, out now in Eternia 0.10"
    Cards = @(
      @{ Icon='Content\Items\Weapons\Ranger\PulseSMG.png';       Head='THE HEAT';      Text='Every shot of an energy weapon stores its damage in the heat' }
      @{ Icon='Content\Items\Weapons\Ranger\HyperBeam.png';      Head='THE DISCHARGE'; Text='Q: the stored heat comes out as a ray through every foe in its line' }
      @{ Icon='Content\Items\Weapons\Ranger\StellarRailgun.png'; Head='THE RED LINE';  Text='After Plantera a Discharge from 90% is an OVERLOAD, x1.5' }
    )
    Sets = @(
      @{ Stage='EARLY HARDMODE';              Name='COILWRIGHT';   Head='CoilwrightGoggles'; Body='CoilwrightHarness'; Legs='CoilwrightBoots';    Bonus='The Cycle: the Discharge is ready with 10% less heat' }
      @{ Stage='AFTER THE MECHANICAL BOSSES'; Name='REACTOR SUIT'; Head='ReactorSuitHelm';   Body='ReactorSuitChest';  Legs='ReactorSuitGreaves'; Bonus='The Discharge: shots heat 15% less, the ray pays 20% more' }
      @{ Stage='AFTER GOLEM';                 Name='FUSION EXO';   Head='FusionExoHelm';     Body='FusionExoPlate';    Legs='FusionExoGreaves';   Bonus='The Red Line: it starts at 80%, and the Overload hits x1.75' }
    )
    WeaponsHead = '21 ENERGY WEAPONS, EACH WITH ITS OWN SIGNATURE'
    Weapons = @(
      @('PulseSMG','Pulse SMG','COLD BURST'), @('PlasmaCarbine','Plasma Carbine','HOT ROUNDS'),
      @('LaserRifle','Laser Rifle','STEADY LINE'), @('BeamPistol','Beam Pistol','SPEARHEAD'),
      @('RailgunMkII','Railgun Mk II','DEAD WEIGHT'), @('PlasmaShotgun','Plasma Shotgun','POINT-BLANK'),
      @('TeslaCannon','Tesla Cannon','EXTRA ARC'), @('IonRifle','Ion Rifle','ION CHARGE'),
      @('PhotonBlaster','Photon Blaster','PHOTON PUSH'), @('HyperBeam','Hyper Beam','HELD BEAM'),
      @('PulseAccelerator','Pulse Accelerator','ACCELERATES'), @('QuantumRifle','Quantum Rifle','QUANTUM LEAP'),
      @('ArcCannon','Arc Cannon','ELECTRIFIED'), @('FusionRifle','Fusion Rifle','RUNS HOT'),
      @('NeutronLauncher','Neutron Launcher','GRAVITY'), @('NovaCannon','Nova Cannon','NOVA'),
      @('CelestialBeam','Celestial Beam','STARFALL'), @('AntimatterCannon','Antimatter Cannon','ANNIHILATION'),
      @('EterniaReactorCannon','Reactor Cannon','TWIN REACTOR'), @('SingularityRifle','Singularity Rifle','SINGULARITY'),
      @('StellarRailgun','Stellar Railgun','STELLAR TRAIL')
    )
    WeaponDir = 'Content\Items\Weapons\Ranger'
    FamilyHead = 'THE REACTOR FAMILY FUSES INTO ONE'
    Family = @(
      @('CoolantRig','Coolant Rig'), @('HeatSinkArray','Heat Sink Array'), @('RefractoryPlating','Refractory Plating'),
      @('ArcCondenser','Arc Condenser'), @('EternalSight','Eternal Sight'), @('ReactorCovenant','Covenant of the Reactor')
    )
    FamilyDir = 'Content\Items\Accessories'
  }
  advanced = @{
    Title = 'THE ADVANCED SUMMONER'
    Line  = "The Summoner improved: fill the army, then ASCEND $([char]0x2014) finished, out now in Eternia 0.10"
    Cards = @(
      @{ Icon='Content\Items\Weapons\Summoner\SentinelBeacon.png';  Head='THE COMMAND BAR'; Text="Your summons fill it, vanilla's too: twice as fast on the foe you mark" }
      @{ Icon='Content\Items\Weapons\Promotion\FusionWhip.png';     Head='THE ASCENSION';   Text='Q: for 6 s they shine, hit 20% harder and echo every blow' }
      @{ Icon='Content\Items\Weapons\Summoner\SingularityCore.png'; Head='THE LAST LIGHT';  Text='After the Moon Lord, as it ends every summon bursts upon a foe' }
    )
    Sets = @(
      @{ Stage='EARLY HARDMODE';              Name='HERALD';         Head='HeraldCap';         Body='HeraldMantle';       Legs='HeraldBoots';          Bonus='The Bar: it fills 25% faster, x3 on the marked foe' }
      @{ Stage='AFTER THE MECHANICAL BOSSES'; Name='LEGION REGALIA'; Head='LegionRegaliaHood'; Body='LegionRegaliaChest'; Legs='LegionRegaliaLeggings'; Bonus='The Ascension: 1 s longer, its echoes 10% stronger' }
      @{ Stage='AFTER GOLEM';                 Name='ASCENDANT';      Head='AscendantCrown';    Body='AscendantRobe';      Legs='AscendantLeggings';     Bonus='The Army: +2 slots, and the Ascension ignores 10 more defense' }
    )
    WeaponsHead = 'SEVEN LEGION STAVES, EACH CREATURE HALF A SLOT, AND THREE WHIPS'
    Weapons = @(
      @('WispLantern','Wisp Lantern','SPARK'), @('SpiritBanner','Spirit Banner','VANGUARD'),
      @('ConstructCore','Construct Core','BALLAST'), @('FusionMatrix','Fusion Matrix','ARMORBREAKER'),
      @('SentinelBeacon','Sentinel Beacon','DISCHARGE'), @('PhantomReliquary','Phantom Reliquary','LANCE'),
      @('SingularityCore','Singularity Core','VOID'), @('Weapons\Promotion\FusionWhip','Fusion Whip','CALLS ASCEND'),
      @('FusionLash','Fusion Lash','MARKS'), @('LegionLash','Legion Lash','MARKS')
    )
    WeaponDir = 'Content\Items\Weapons\Summoner'
    FamilyHead = 'THE HOST FAMILY FUSES INTO ONE'
    Family = @(
      @('CommandersSigil',"Commander's Sigil"), @('LegionStandard','Legion Standard'), @('OverclockGovernor',"Herald's Horn"),
      @('WarlordsBanner',"Warlord's Banner"), @('EternalCrown','Eternal Crown'), @('HostCovenant','Covenant of the Host')
    )
    FamilyDir = 'Content\Items\Accessories'
  }
  beast = @{
    Title = 'THE BEAST TAMER'
    Line  = "What you tame is what you get $([char]0x2014) finished, out now in Eternia 0.10"
    Cards = @(
      @{ Icon='Content\Items\Weapons\Promotion\BeastWhip.png';     Head='TAMING';      Text='Bring a creature under 20%, lash it and feed it: it joins your Stable' }
      @{ Icon='Content\Items\Weapons\Summoner\BloodfangWhip.png'; Head='FEROCITY';    Text="Your creatures' bites open a wound, and the blood fills the bar" }
      @{ Icon='Content\Items\Weapons\Summoner\AlphasLash.png';    Head='PRIMAL FORM'; Text="Q: your leader turns primal, x2.5, with its family's own attack" }
    )
    Sets = @(
      @{ Stage='EARLY HARDMODE';              Name='WILDSTALKER'; Head='WildstalkerHood'; Body='WildstalkerCoat'; Legs='WildstalkerBoots'; Bonus='The Blood: Ferocity fills 25% faster' }
      @{ Stage='AFTER THE MECHANICAL BOSSES'; Name='ALPHAHIDE';   Head='AlphahideHood';   Body='AlphahideChest';  Legs='AlphahideGreaves'; Bonus='The Pack: creatures +20% life, tamer whips heal 30% more' }
      @{ Stage='AFTER GOLEM';                 Name='PRIMEVAL';    Head='PrimevalSkull';   Body='PrimevalPlate';   Legs='PrimevalGreaves';  Bonus='The Form: +2 slots, the Primal Form 20% harder and 2 s longer' }
    )
    WeaponsHead = 'WHIPS THAT HEAL OR WOUND, AND FIVE MYTHIC BEASTS ONLY A BEAST TAMER CAN TAME'
    FitEach = $true
    Weapons = @(
      @('Weapons\Promotion\BeastWhip','Beast Whip','HEALS 6%'), @('BloodfangWhip','Bloodfang Whip','WOUND 5 S'),
      @('BeastcallerWhip','Beastcaller Whip','HEALS 8%'), @('FeralLash','Feral Lash','WOUND 6 S'),
      @('SavageLash','Savage Lash','WOUND AND POISON'), @('WildmendLash','Wildmend Lash','HEALS 10%'),
      @('AlphasLash',"Alpha's Lash",'WOUND 8 S'), @('TamerWhistle',"Tamer's Whistle",'CALLS THE PACK'),
      @('..\NPCs\Mythic\Griffin_Tamed','Griffin','DIVES',10), @('..\NPCs\Mythic\Manticore_Tamed','Manticore','TAIL SPIKES',10),
      @('..\NPCs\Mythic\Phoenix_Tamed','Phoenix','REBORN ONCE',10), @('..\NPCs\Mythic\Hydra_Tamed','Hydra','THREE HEADS',10),
      @('..\NPCs\Mythic\StarDragon_Tamed','Star Dragon','STAR BREATH',10)
    )
    WeaponDir = 'Content\Items\Weapons\Summoner'
    FamilyHead = 'THE PACK FAMILY FUSES INTO ONE'
    Family = @(
      @('AlphasFang',"Alpha's Fang"), @('BeastlordsCollar',"Beastlord's Collar"), @('PrimalTotem','Primal Totem'),
      @('WildheartMantle','Wildheart Mantle'), @('EternalCrown','Eternal Crown'), @('WildCovenant','Covenant of the Wild')
    )
    FamilyDir = 'Content\Items\Accessories'
  }
  tech = @{
    Title = 'THE TECH SUMMONER'
    Line  = "Your drones become your armour $([char]0x2014) finished, out now in Eternia 0.10"
    Cards = @(
      @{ Icon='Content\Projectiles\Summoner\ScoutDrone.png'; Frames=4; Head='SCRAP';       Text='Your drones knock pieces off foes: walk over them to fill the bar' }
      @{ Icon='Content\Projectiles\Summoner\TeslaDrone.png'; Frames=4; Head='ASSEMBLE';    Text='Q: your drones stick to you as a suit, with plates and a weapon you fire' }
      @{ Icon='Content\Projectiles\Summoner\OmegaDrone.png'; Frames=4; Head='THE ARSENAL'; Text='From Plantera a shoulder turret; from the Moon Lord, every kind' }
    )
    Sets = @(
      @{ Stage='EARLY HARDMODE';              Name='SALVAGER';    Head='SalvagerMask';    Body='SalvagerRig';        Legs='SalvagerBoots';      Bonus='The Scrap: the bar fills 25% faster, scrap flies in from farther' }
      @{ Stage='AFTER THE MECHANICAL BOSSES'; Name='EXOFRAME';    Head='ExoframeHelm';    Body='ExoframeChest';      Legs='ExoframeGreaves';    Bonus='The Suit: plates 20% thicker, the suit 2 s longer' }
      @{ Stage='AFTER GOLEM';                 Name='DREADNOUGHT'; Head='DreadnoughtHelm'; Body='DreadnoughtChassis'; Legs='DreadnoughtGreaves'; Bonus="The Arsenal: +2 slots, the suit's weapon and turrets 10% harder" }
    )
    WeaponsHead = 'SEVEN DRONES, EACH ITS OWN SUIT, AND THREE WHIPS'
    FitEach = $true
    Weapons = @(
      @('..\Projectiles\Summoner\ScoutDrone','Scout Drone','ARM BLASTER',4), @('..\Projectiles\Summoner\RepeaterDrone','Repeater Drone','MINIGUN',4),
      @('..\Projectiles\Summoner\TeslaDrone','Tesla Drone','TESLA GAUNTLET',4), @('..\Projectiles\Summoner\PlasmaDrone','Plasma Drone','PLASMA CANNON',4),
      @('..\Projectiles\Summoner\RailDrone','Rail Drone','RAILGUN ARM',4), @('..\Projectiles\Summoner\MissileDrone','Missile Drone','SHOULDER LAUNCHER',4),
      @('..\Projectiles\Summoner\OmegaDrone','Omega Drone','OMEGA MATRIX',4), @('Weapons\Promotion\TechWhip','Tech Whip','MARKS'),
      @('CircuitLash','Circuit Lash','MARKS'), @('OmegaLash','Omega Lash','MARKS')
    )
    WeaponDir = 'Content\Items\Weapons\Summoner'
    FamilyHead = 'THE MACHINE FAMILY FUSES INTO ONE'
    Family = @(
      @('CapacitorBank','Capacitor Bank'), @('FusionCapacitor','Fusion Capacitor'), @('ReactivePlating','Reactive Plating'),
      @('AssemblyCore','Assembly Core'), @('EternalCrown','Eternal Crown'), @('MachineCovenant','Covenant of the Machine')
    )
    FamilyDir = 'Content\Items\Accessories'
  }
}
if (-not $posters.ContainsKey($Name)) { throw "No poster called '$Name' (have: $($posters.Keys -join ', '))." }
$P = $posters[$Name]

# --- vanilla's player skin, decoded once into %TEMP% ----------------------------------------
$work = Join-Path $env:TEMP "eternia_vanilla"; New-Item -ItemType Directory -Force $work | Out-Null
$images = if ($env:TERRARIA_IMAGES) { $env:TERRARIA_IMAGES } else { "D:\Steam\steamapps\common\Terraria\Content\Images" }
$skinParts = @('Player_0_0','Player_0_1','Player_0_2','Player_0_3','Player_0_10')
$toDecode = @()
foreach ($s in $skinParts) { if (-not (Test-Path (Join-Path $work "$s.rgba"))) { Copy-Item (Join-Path $images "$s.xnb") (Join-Path $work "$s.xnb") -Force; $toDecode += (Join-Path $work "$s.xnb") } }
if ($toDecode.Count) { & dotnet run --project (Join-Path $repoRoot "tools\xnbdump") -- @toDecode | Out-Null; if ($LASTEXITCODE) { throw "xnbdump failed" } }
function Rgba($s){ $d=(Get-Content (Join-Path $work "$s.dim")) -split ' '; @{ W=[int]$d[0]; H=[int]$d[1]; D=[IO.File]::ReadAllBytes((Join-Path $work "$s.rgba")) } }
function LoadPng($p){ $i=[System.Drawing.Image]::FromFile($p); $b=New-Object System.Drawing.Bitmap $i; $i.Dispose(); return $b }

# one worn frame: the skin (tinted), the eyes, then the armour layers in the game's order
function WornFrame($set){
  $f = New-Object System.Drawing.Bitmap 40,56
  $skin = @(255,125,90)
  foreach ($part in @('Player_0_3','Player_0_10','Player_0_0')) {
    $r = Rgba $part
    for ($y=0;$y -lt 56;$y++){ for ($x=0;$x -lt 40;$x++){ $i=($y*$r.W+$x)*4; $a=$r.D[$i+3]; if ($a -gt 8) {
      $k = 255.0/$a; $f.SetPixel($x,$y,[System.Drawing.Color]::FromArgb(255,[int][Math]::Min(255,$r.D[$i]*$k*$skin[0]/255),[int][Math]::Min(255,$r.D[$i+1]*$k*$skin[1]/255),[int][Math]::Min(255,$r.D[$i+2]*$k*$skin[2]/255))) } } }
  }
  foreach ($eye in @(@('Player_0_1',@(255,255,255)),@('Player_0_2',@(70,60,110)))) {
    $r = Rgba $eye[0]; $c = $eye[1]
    for ($y=0;$y -lt 56;$y++){ for ($x=0;$x -lt 40;$x++){ $i=($y*$r.W+$x)*4; $a=$r.D[$i+3]; if ($a -gt 8) {
      $k = 255.0/$a; $f.SetPixel($x,$y,[System.Drawing.Color]::FromArgb(255,[int][Math]::Min(255,$r.D[$i]*$k*$c[0]/255),[int][Math]::Min(255,$r.D[$i+1]*$k*$c[1]/255),[int][Math]::Min(255,$r.D[$i+2]*$k*$c[2]/255))) } } }
  }
  $head = LoadPng (Join-Path $armorDir "$($set.Head)_Head.png")
  $body = LoadPng (Join-Path $armorDir "$($set.Body)_Body.png")
  $legs = LoadPng (Join-Path $armorDir "$($set.Legs)_Legs.png")
  $backPath = Join-Path $armorDir "$($set.Body)_Back.png"
  $layers = @()
  if (Test-Path $backPath) { $layers += @{S=(LoadPng $backPath);X=0;Y=0} }
  $layers += @(@{S=$body;X=320;Y=0},@{S=$legs;X=0;Y=0},@{S=$body;X=0;Y=0},@{S=$head;X=0;Y=0},@{S=$body;X=80;Y=0},@{S=$body;X=0;Y=56})
  foreach ($l in $layers) { for ($y=0;$y -lt 56;$y++){ for ($x=0;$x -lt 40;$x++){ $c=$l.S.GetPixel($l.X+$x,$l.Y+$y); if ($c.A -gt 8) { $f.SetPixel($x,$y,$c) } } } }
  $head.Dispose(); $body.Dispose(); $legs.Dispose()
  return $f
}

# --- the poster -------------------------------------------------------------------------------
# More than two rows of weapons (the Energy Gunner's 21) push the family down and the poster longer.
$extra = [Math]::Max(0, [Math]::Ceiling($P.Weapons.Count / 8) - 2) * 130
$W = 1280; $H = 1110 + $extra
# A weapon id with a folder in it ('Weapons\Promotion\TechWhip') lives under Content\Items, not WeaponDir.
# An icon from a sheet: frame 0 of $frames stacked frames (a drone's 4, a great beast's 10).
# a great beast is large: its frame without the empty margin, at one pixel for each of its art's 2x2 blocks
function Halved($b){
  $x0=$b.Width; $y0=$b.Height; $x1=0; $y1=0
  for ($y=0;$y -lt $b.Height;$y+=2){ for ($x=0;$x -lt $b.Width;$x+=2){ if ($b.GetPixel($x,$y).A -gt 0) { if ($x -lt $x0){$x0=$x}; if ($x -gt $x1){$x1=$x}; if ($y -lt $y0){$y0=$y}; if ($y -gt $y1){$y1=$y} } } }
  $h = New-Object System.Drawing.Bitmap ([int](($x1-$x0)/2+1)),([int](($y1-$y0)/2+1))
  for ($y=0;$y -lt $h.Height;$y++){ for ($x=0;$x -lt $h.Width;$x++){ $h.SetPixel($x,$y,$b.GetPixel($x0+2*$x,$y0+2*$y)) } }
  $b.Dispose(); return $h
}
function LoadIcon($path, $frames){
  $b = LoadPng ([IO.Path]::GetFullPath($path))
  if ($frames -gt 1) { $c = $b.Clone((New-Object System.Drawing.Rectangle 0,0,$b.Width,([int]($b.Height/$frames))), $b.PixelFormat); $b.Dispose(); if ($path -match '_Tamed\.png$') { return Halved $c }; return $c }
  return $b
}
# D-060: an animated weapon's PNG is a strip of frames, listed in WeaponAnimationSystem.cs;
# the poster shows its frame 0.
$animatedWeapons = @{}
foreach ($m in [regex]::Matches((Get-Content -Raw (Join-Path $repoRoot "Content\Systems\WeaponAnimationSystem.cs")), '\("(\w+)",\s*(\d+),\s*\d+\)')) { $animatedWeapons[$m.Groups[1].Value] = [int]$m.Groups[2].Value }
function WeaponFrames($wp){ if ($wp.Count -gt 3) { return [int]$wp[3] }; $n = Split-Path $wp[0] -Leaf; if ($animatedWeapons.ContainsKey($n)) { return $animatedWeapons[$n] }; return 1 }
function WeaponPng($id){ if ($id.Contains('\')) { Join-Path $repoRoot "Content\Items\$id.png" } else { Join-Path $repoRoot (Join-Path $P.WeaponDir "$id.png") } }
$bmp = New-Object System.Drawing.Bitmap $W,$H
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.SmoothingMode = 'AntiAlias'; $g.TextRenderingHint = 'AntiAliasGridFit'
$bg = New-Object System.Drawing.Drawing2D.LinearGradientBrush (New-Object System.Drawing.Rectangle 0,0,$W,$H), ([System.Drawing.Color]::FromArgb(255,34,29,20)), ([System.Drawing.Color]::FromArgb(255,16,14,12)), 90
$g.FillRectangle($bg,0,0,$W,$H)
function Glow($cx,$cy,$rx,$ry,$a,$col){
  $path = New-Object System.Drawing.Drawing2D.GraphicsPath; $path.AddEllipse([float]($cx-$rx),[float]($cy-$ry),[float](2*$rx),[float](2*$ry))
  $br = New-Object System.Drawing.Drawing2D.PathGradientBrush $path
  $br.CenterColor = [System.Drawing.Color]::FromArgb($a,$col[0],$col[1],$col[2]); $br.SurroundColors = @([System.Drawing.Color]::FromArgb(0,$col[0],$col[1],$col[2]))
  $g.FillPath($br,$path); $br.Dispose(); $path.Dispose()
}
Glow ($W/2) 70 520 160 60 @(255,190,90)
$gold = [System.Drawing.Color]::FromArgb(255,240,190,80); $goldB = New-Object System.Drawing.SolidBrush $gold
$white = [System.Drawing.Brushes]::White
$soft = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255,214,210,200))
$stageB = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255,206,176,112))
$center = New-Object System.Drawing.StringFormat; $center.Alignment = 'Center'
function F($size,$style='Regular',$fam='Segoe UI'){ New-Object System.Drawing.Font $fam,$size,([System.Drawing.FontStyle]$style) }
function TextC($s,$font,$brush,$cx,$y,$w){ $g.DrawString($s,$font,$brush,(New-Object System.Drawing.RectangleF ([float]($cx-$w/2)),([float]$y),([float]$w),400),$center) }
function Pixel($img,$x,$y,$k){ $g.InterpolationMode='NearestNeighbor'; $g.PixelOffsetMode='Half'; $g.DrawImage($img,[float]$x,[float]$y,[float]($img.Width*$k),[float]($img.Height*$k)); $g.PixelOffsetMode='Default' }
function FitK($img,$bw,$bh){ [Math]::Max(1,[int][Math]::Floor([Math]::Min($bw/$img.Width,$bh/$img.Height))) }

TextC $P.Title (F 40 'Bold') $white ($W/2) 22 1200
TextC $P.Line (F 15) $soft ($W/2) 92 1200

# the three cards
$cw = 390; $ch = 86; $cy = 136
for ($i=0;$i -lt 3;$i++){
  $cx = 18 + $i*427; $c = $P.Cards[$i]
  $rp = New-Object System.Drawing.Drawing2D.GraphicsPath; $r=8
  $rp.AddArc($cx,$cy,2*$r,2*$r,180,90); $rp.AddArc($cx+$cw-2*$r,$cy,2*$r,2*$r,270,90); $rp.AddArc($cx+$cw-2*$r,$cy+$ch-2*$r,2*$r,2*$r,0,90); $rp.AddArc($cx,$cy+$ch-2*$r,2*$r,2*$r,90,90); $rp.CloseFigure()
  $g.FillPath((New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(200,46,39,24))),$rp)
  $g.DrawPath((New-Object System.Drawing.Pen ([System.Drawing.Color]::FromArgb(255,118,98,52)),1.2),$rp)
  $ic = LoadIcon (Join-Path $repoRoot $c.Icon) $c.Frames; $k = FitK $ic 40 34
  Pixel $ic ($cx+34-$ic.Width*$k/2) ($cy+$ch/2-$ic.Height*$k/2) $k; $ic.Dispose()
  $g.DrawString($c.Head,(F 12 'Bold'),$goldB,[float]($cx+62),[float]($cy+12))
  $g.DrawString($c.Text,(F 10.5),$soft,(New-Object System.Drawing.RectangleF ([float]($cx+62)),([float]($cy+36)),([float]($cw-74)),48))
}

# the sets, worn
$n = $P.Sets.Count
for ($i=0;$i -lt $n;$i++){
  $s = $P.Sets[$i]; $mx = [int]($W*(2*$i+1)/(2*$n))
  Glow $mx 380 150 150 70 @(255,190,100)
  $fr = WornFrame $s; Pixel $fr ($mx-100) 236 5; $fr.Dispose()
  TextC $s.Stage (F 9 'Bold') $stageB $mx 522 400
  TextC $s.Name (F 18 'Bold') $white $mx 538 400
  TextC $s.Bonus (F 10.5) $soft $mx 574 340
}

# the weapons
TextC $P.WeaponsHead (F 12 'Bold') $goldB ($W/2) 640 1200
$per = 8; $cell = 160
$wk = ($P.Weapons | % { $ic = LoadIcon (WeaponPng $_[0]) (WeaponFrames $_); FitK $ic 148 64; $ic.Dispose() } | Measure-Object -Minimum).Minimum   # one scale for all: sizes compare
for ($i=0;$i -lt $P.Weapons.Count;$i++){
  $row = [Math]::Floor($i/$per); $col = $i % $per
  $inRow = [Math]::Min($per, $P.Weapons.Count - $row*$per)
  $mx = ($W - $inRow*$cell)/2 + $col*$cell + $cell/2; $y = 672 + $row*130
  $wp = $P.Weapons[$i]
  Glow $mx ($y+30) 46 34 70 @(255,190,100)
  $ic = LoadIcon (WeaponPng $wp[0]) (WeaponFrames $wp); $k = if ($P.FitEach) { [Math]::Min(4, (FitK $ic 148 64)) } else { $wk }
  Pixel $ic ($mx-$ic.Width*$k/2) ($y+30-$ic.Height*$k/2) $k; $ic.Dispose()
  TextC $wp[1] (F 10.5 'Bold') $white $mx ($y+68) $cell
  TextC $wp[2] (F 7.5 'Bold') $goldB $mx ($y+88) $cell
}

# the family
TextC $P.FamilyHead (F 12 'Bold') $goldB ($W/2) (940 + $extra) 1200
$fc = $W / $P.Family.Count
$fk = ($P.Family | % { $ic = LoadPng (Join-Path $repoRoot (Join-Path $P.FamilyDir "$($_[0]).png")); FitK $ic 72 64; $ic.Dispose() } | Measure-Object -Minimum).Minimum
for ($i=0;$i -lt $P.Family.Count;$i++){
  $mx = $fc*$i + $fc/2; $y = 974 + $extra; $fa = $P.Family[$i]
  Glow $mx ($y+30) 46 34 70 @(255,190,100)
  $ic = LoadPng (Join-Path $repoRoot (Join-Path $P.FamilyDir "$($fa[0]).png")); $k = $fk
  Pixel $ic ($mx-$ic.Width*$k/2) ($y+30-$ic.Height*$k/2) $k; $ic.Dispose()
  TextC $fa[1] (F 10.5 'Bold') $white $mx ($y+68) $fc
}

$g.DrawString("Eternia $([char]0x00B7) an RPG overhaul for Terraria",(F 8.5),$stageB,[float]22,[float]($H-26))
$g.Dispose()
$outPath = if ([IO.Path]::IsPathRooted($Out)) { $Out } else { Join-Path $repoRoot $Out }
$bmp.Save($outPath,[System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
Write-Host "poster -> $outPath"
