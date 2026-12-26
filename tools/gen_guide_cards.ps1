# tools/gen_guide_cards.ps1 -- the pictures of a subclass guide in #guides (2026-12-13).
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_guide_cards.ps1 -Name swordsman
#
# The owner, 2026-12-13: "a las guias de discord las hagas mas visuales y mas de entender y que no
# sea tanto texto porque abruma leer tanto". A guide in #guides is a short text
# (docs/discord-guides/<name>.md), pictures and the full guide as a file. This script draws:
#
#   <name>-play.png  HOW IT PLAYS: how you get the subclass, its three steps, how it grows.
#   start-gear.png   the map of the twelve subclasses, the second picture of "Start here".
#
# Since D-085 (0.12) the gear of a subclass -- its road boss by boss and every weapon, armour and
# accessory -- is drawn by tools/gen_guides.js. -Gear draws the old one-page <name>-gear.png.
#
# Both go to docs/discord-guides/. The look is the #mod-news posters' (tools/gen_poster.ps1: the
# worn armour over vanilla's player skin decoded into %TEMP%, never into the repo), tinted with
# the subclass's colour. Add a subclass by adding an entry to $cards; every line on a card is a
# player's line, short, in English, and true to the code (the numbers come from the guide).
param([Parameter(Mandatory)][string]$Name, [switch]$Gear)
$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Drawing

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSCommandPath)
$armorDir = Join-Path $repoRoot "Content\Items\Armor"
$outDir = Join-Path $repoRoot "docs\discord-guides"
New-Item -ItemType Directory -Force $outDir | Out-Null

# A sprite is named by its bare file name (BloodletterBlade, Wide): it is looked up under Content\
# (every name there is unique but PrototypeCore). An armour set names its three pieces.
$cards = [ordered]@{
  start = @{
    Kind='start'; Title='START HERE'; Line='Eternia in one minute: a Soul, a class, a level, a subclass'; Accent=@(190,150,255)
    Tip="Bind the Class Skill key first (Settings $([char]0x2192) Controls $([char]0x2192) Mod Controls): every subclass's power is on it."
  }
  swordsman = @{
    Title='THE SWORDSMAN'; Line='The master of bleeding: make them bleed, then execute them all'; Accent=@(220,50,64)
    Soul='WarriorSoul'; Branch='BLEED'; Who='SWORDSMAN'; Gift='BloodletterBlade'
    Steps=@(
      @{ Icon='SanguineCleaver'; Head='MAKE THEM BLEED'; Text='Every hit of your sword opens a wound. Most of your swords also throw a bleeding slash: use it on flying bosses.' }
      @{ Gauge=0.7; Head='FILL THE CRIMSON TRAIL'; Text='Hit an enemy that is ALREADY bleeding: +3. Every enemy bleeding from your wound: +1 a second.' }
      @{ Icon='Wide'; Head='Q: CRIMSON EXECUTION'; Text='Past the line at 70 the gauge pulses. Press Q: every bleeding enemy near you is hit at once.' }
    )
    Tiers=@(
      @{ Boss='AFTER THE WALL OF FLESH'; Name='FINISHER';     Text='20 tiles. Executes what you made bleed' }
      @{ Boss='AFTER PLANTERA';          Name='HEMORRHAGE';   Text='32 tiles. The Q opens a wound on the rest, for your next Q' }
      @{ Boss='AFTER THE MOON LORD';     Name='ANNIHILATION'; Text='50 tiles. Under 25% life dies at once (not bosses)' }
    )
    Tip='One-hit kills give nothing: a dead enemy never bled. Hit, let it bleed, then execute.'
    WeaponsHead='YOUR SWORD AT EACH STAGE (the higher the damage the better: as a Swordsman every hit bleeds)'
    Weapons=@(
      @('BloodletterBlade','Bloodletter Blade','WALL OF FLESH'), @('SanguineCleaver','Sanguine Cleaver','EARLY HARDMODE'),
      @('HallowedBloodletter','Hallowed Bloodletter','MECHANICAL BOSSES'), @('ChlorophyteHemoblade','Chlorophyte Hemoblade','PLANTERA'),
      @('CrimsonRequiem','Crimson Requiem','LUNATIC CULTIST'), @('Exsanguinator','Exsanguinator','MOON LORD')
    )
    Sets=@(
      @{ Stage='FROM EARLY HARDMODE';   Name='HEMOCARNAGE'; Head='HemocarnageHelm'; Body='HemocarnageChest'; Legs='HemocarnageGreaves'; Bonus='The economy: the gauge fills x1.6' }
      @{ Stage='AFTER SKELETRON PRIME'; Name='GOREWROUGHT'; Head='GorewroughtHelm'; Body='GorewroughtChest'; Legs='GorewroughtGreaves'; Bonus='The wound: +20% vs bleeding, the Q hits x2' }
      @{ Stage='AFTER GOLEM';           Name='CARNIFEX';    Head='CarnifexHood';    Body='CarnifexPlate';    Legs='CarnifexGreaves';    Bonus='The executioner: Q x2.5, each kill refunds 15' }
    )
    FamilyHead='THE TRAIL ACCESSORIES FUSE INTO ONE (hardmode: they do nothing before the Wall)'
    Family=@( @('BloodletterBand','Bloodletter Band'), @('HemophageSigil','Hemophage Sigil'), @('CrimsonChalice','Crimson Chalice'), @('CrimsonReliquary','Crimson Reliquary'), @('SanguineCovenant','Sanguine Covenant') )
    FamilyNote="Band $([char]0x2192) Sigil and Chalice $([char]0x2192) Reliquary (both in one slot) $([char]0x2192) Covenant, after the Moon Lord: the whole family in one slot."
  }
  fighter = @{
    Title='THE FIGHTER'; Line='Fists that chain: build the Combo, then sacrifice it to open the Gates'; Accent=@(240,140,40)
    Soul='WarriorSoul'; Branch='COMBO'; Who='FIGHTER'; Gift='TrainingGauntlet'
    Steps=@(
      @{ Icon='MythrilBrawlers'; Head='PUNCH UP CLOSE'; Text='Every punch that lands builds Combo. Within 10 tiles it hits for 100%. Stop hitting and it drains; get hit and it halves.' }
      @{ Gauge=1.0; GaugeLabel='MAX'; Head='REACH THE TOP'; Text='The top of your Combo is 20 at first (more with sets and accessories). The readout says MAX.' }
      @{ Icon='FighterRemateProjectile'; Head='Q: OPEN A GATE'; Text='Sacrifice the whole chain: a Gate opens, +25% damage, +15% speed. Fill it again inside and the next Gate opens on top.' }
    )
    Tiers=@(
      @{ Boss='AFTER THE WALL OF FLESH'; Name='AWAKENED';  Text='Three Gates: Breath, Pulse and Blood' }
      @{ Boss='AFTER PLANTERA';          Name='DEEPENED';  Text='The Gate of Bone. Gates 25% stronger; time out only halves the chain' }
      @{ Boss='AFTER THE MOON LORD';     Name='PERFECTED'; Text='The Gate of Dusk. Gates 75% stronger; at the top the clock stops' }
    )
    Tip='Stay close: a punch hits for 100% within 10 tiles and only 50% at the end of its reach.'
    WeaponsHead='YOUR FISTS AT EACH STAGE (each one has a trick only it does)'
    Weapons=@(
      @('TrainingGauntlet','Training Gauntlet','WALL OF FLESH'), @('MythrilBrawlers','Mythril Brawlers','EARLY HARDMODE'),
      @('HallowedKnuckles','Hallowed Knuckles','MECHANICAL BOSSES'), @('NightfallGauntlets','Nightfall Gauntlets','PLANTERA'),
      @('PlaguebringerFists','Plaguebringer Fists','GOLEM'), @('LuminiteKnuckles','Luminite Knuckles','MOON LORD'),
      @('EternalFury','Eternal Fury','ENDGAME')
    )
    Sets=@(
      @{ Stage='FROM EARLY HARDMODE';   Name='IRONKNUCKLE'; Head='IronknuckleHelm'; Body='IronknuckleChest'; Legs='IronknuckleGreaves'; Bonus='The chain: +8 to the top, +2 s before it drains' }
      @{ Stage='AFTER SKELETRON PRIME'; Name='IRONCHAIN';   Head='IronchainHelm';   Body='IronchainChest';   Legs='IronchainGreaves';   Bonus='The chain holds: a hit costs a quarter, not half' }
      @{ Stage='AFTER GOLEM';           Name='TITANFIST';   Head='TitanfistHelm';   Body='TitanfistChest';   Legs='TitanfistGreaves';   Bonus='The finisher: Gates last 25% longer, burn 25% stronger' }
    )
    FamilyHead='THE COMBO ACCESSORIES FUSE INTO ONE'
    Family=@( @('BrawlersWraps',"Brawler's Wraps"), @('ChainBreaker','Chain Breaker'), @('EndlessRhythm','Endless Rhythm'), @('UnbrokenWraps','Unbroken Wraps'), @('IronCovenant','Iron Covenant') )
    FamilyNote="Wraps $([char]0x2192) Chain Breaker and Endless Rhythm $([char]0x2192) Unbroken Wraps (both in one slot) $([char]0x2192) Iron Covenant, after the Moon Lord."
  }
  guardian = @{
    Title='THE GUARDIAN'; Line='The wall that hits back: your defense is your damage'; Accent=@(80,150,235)
    Soul='WarriorSoul'; Branch='DEFENSE'; Who='GUARDIAN'; Gift='TrainingShield'
    Steps=@(
      @{ Icon='HallowedBulwark'; Head='RAISE THE SHIELD'; Text='Hold the click: the aura pulses damage into everything around you. Every 6 defense adds +1 to it.' }
      @{ Gauge=1.0; GaugeLabel='FULL'; Head='FILL YOUR GUARD'; Text='Only with the shield UP: +4 for each pulse that lands, +12 for each hit you take. Eight hits fill it.' }
      @{ Icon='EternalAegis'; Head='Q: BASTION'; Text='Plant the shield for 4 s: the aura doubles, you take 20% less. It ends in a RETALIATION that returns what you absorbed.' }
    )
    Tiers=@(
      @{ Boss='AFTER THE WALL OF FLESH'; Name='AWAKENED';  Text='Every hit you take is returned to all within 11 tiles' }
      @{ Boss='AFTER PLANTERA';          Name='DEEPENED';  Text='It returns the whole hit; the Retaliation stuns' }
      @{ Boss='AFTER THE MOON LORD';     Name='PERFECTED'; Text='x1.5 and 18 tiles; the Retaliation heals you' }
    )
    Tip='Plant the Bastion just BEFORE the boss hits you: the more you absorb, the harder you hit back.'
    WeaponsHead='YOUR SHIELD AT EACH STAGE (the aura hits for the number on the shield)'
    Weapons=@(
      @('TrainingShield','Training Shield','WALL OF FLESH'), @('MythrilBulwark','Mythril Bulwark','EARLY HARDMODE'),
      @('HallowedBulwark','Hallowed Bulwark','MECHANICAL BOSSES'), @('PlaguebringerWall','Plaguebringer Wall','PLANTERA'),
      @('LuminiteBarrier','Luminite Barrier','MOON LORD'), @('EternalAegis','Eternal Aegis','ENDGAME')
    )
    Sets=@(
      @{ Stage='FROM EARLY HARDMODE';         Name='WARDPLATE';     Head='WardplateHelm';    Body='WardplateChest';    Legs='WardplateGreaves';    Bonus='The aura: +25% damage, +20% reach' }
      @{ Stage='AFTER THE MECHANICAL BOSSES'; Name='AEGIS BULWARK'; Head='AegisBulwarkHelm'; Body='AegisBulwarkChest'; Legs='AegisBulwarkGreaves'; Bonus='The wall: +35% damage, +20% reach, 6% less damage taken' }
      @{ Stage='AFTER GOLEM';                 Name='RAMPART';       Head='RampartHelm';      Body='RampartChest';      Legs='RampartGreaves';      Bonus='The Bastion: 25% longer, the Retaliation 25% wider' }
    )
    FamilyHead='THE SHIELD ACCESSORIES FUSE INTO ONE'
    Family=@( @('BulwarkCharm','Bulwark Charm'), @('AegisCore','Aegis Core'), @('ResonatingWard','Resonating Ward'), @('Wardstone','Wardstone'), @('EternalBulwark','Eternal Bulwark'), @('AdamantCovenant','Adamant Covenant') )
    FamilyNote="Charm $([char]0x2192) Aegis Core and Resonating Ward $([char]0x2192) Wardstone (both in one slot) $([char]0x2192) with the Eternal Bulwark, the Adamant Covenant."
  }
  infinity = @{
    Title='THE INFINITY MAGE'; Line='The Mage you know, upgraded: fill the well, then cast for free and twice'; Accent=@(120,140,255)
    Soul='MageSoul'; Branch='INFINITY'; Who='INFINITY MAGE'; Gift='InfinityTome'
    Steps=@(
      @{ Icon='RecursionScepter'; Head='CAST YOUR SPELLS'; Text='Every spell you PAY mana for fills the well: the Infinity weapons, vanilla ones, any that is not another subclass''s.' }
      @{ Gauge=1.0; GaugeLabel='FULL'; Head='FILL THE WELL'; Text='The fuller it is, the harder you hit: +15% at the top. Stop casting for 1.5 s and it starts to drain.' }
      @{ Icon='CodexOfTheInfinite'; Head='Q: ARCANE OVERLOAD'; Text='5 s of free spells. Drops of mana orbit you and fire a bolt with every spell; your mana takes half of every blow.' }
    )
    Tiers=@(
      @{ Boss='AFTER THE WALL OF FLESH'; Name='AWAKENED';  Text='The Overload burns the whole well; up to 3 drops' }
      @{ Boss='AFTER PLANTERA';          Name='DEEPENED';  Text='It keeps half the well; 4 drops, rests 5 s' }
      @{ Boss='AFTER THE MOON LORD';     Name='PERFECTED'; Text='It keeps the whole well and lasts 7.5 s; 5 drops' }
    )
    Tip='Never stop casting: in the Overload every spell adds a drop, and every drop fires with every spell.'
    WeaponsHead='YOUR WEAPON AT EACH STAGE (vanilla magic weapons fill the well too)'
    Weapons=@(
      @('InfinityTome','Infinity Tome','WALL OF FLESH'), @('ArcaneSiphon','Arcane Siphon','EARLY HARDMODE'),
      @('RecursionScepter','Recursion Scepter','MECHANICAL BOSSES'), @('Loopstaff','Loopstaff','PLANTERA'),
      @('BoundlessOrb','Boundless Orb','GOLEM'), @('CodexOfTheInfinite','Codex of the Infinite','MOON LORD')
    )
    Sets=@(
      @{ Stage='FROM EARLY HARDMODE';         Name='MANAWEAVE'; Head='ManaweaveHat';  Body='ManaweaveRobe';  Legs='ManaweaveLeggings';  Bonus='The well: fills 20% faster, drains 20% slower' }
      @{ Stage='AFTER THE MECHANICAL BOSSES'; Name='EVERFLOW';  Head='EverflowCrown'; Body='EverflowRobe';   Legs='EverflowLeggings';   Bonus='The brim: with the well full, -20% cost, +12% damage' }
      @{ Stage='AFTER GOLEM';                 Name='BOUNDLESS'; Head='BoundlessCrown'; Body='BoundlessRobe'; Legs='BoundlessLeggings';  Bonus='The Overload: 25% longer, 10% harder, keeps more well' }
    )
    FamilyHead='THE WELL ACCESSORIES FUSE INTO ONE'
    Family=@( @('StarwellCharm','Starwell Charm'), @('SiphonRing','Siphon Ring'), @('OverloadCore','Overload Core'), @('InfinityLoop','Infinity Loop'), @('EternalGrimoire','Eternal Grimoire'), @('BoundlessCovenant','Boundless Covenant') )
    FamilyNote="Charm $([char]0x2192) Siphon Ring and Overload Core $([char]0x2192) Infinity Loop (both in one slot) $([char]0x2192) with the Eternal Grimoire, the Boundless Covenant."
  }
  cursed = @{
    Title='THE CURSED MAGE'; Line='Power and poison are the same thing: wear curses, then unleash them'; Accent=@(170,80,230)
    Soul='MageSoul'; Branch='CURSE'; Who='CURSED MAGE'; Gift='CursedApprenticeTome'
    Steps=@(
      @{ Icon='PactSeal'; Head='WEAR YOUR CURSES'; Text='Curse accessories and sets give Corruption, up to 200. Only what you WEAR gives it; weapons never do.' }
      @{ Gauge=0.5; GaugeLabel='100'; Head='CORRUPTION IS POWER'; Text='Each point: harder spells, faster casting, faster Cursed Energy (your mana, turned). Past 175 you Collapse.' }
      @{ Icon='ScepterOfTheEnd'; Head='Q: CURSED BURST'; Text='Spend it all: for 8 s your spells hit +0.5% per point (+100% at 200). It eats your life, but never below 1.' }
    )
    Tiers=@(
      @{ Boss='AFTER THE WALL OF FLESH'; Name='AWAKENED';  Text='+0.5% per point spent; rests 10 s' }
      @{ Boss='AFTER PLANTERA';          Name='DEEPENED';  Text='+0.75% per point spent; rests 7 s' }
      @{ Boss='AFTER THE MOON LORD';     Name='PERFECTED'; Text='+1% per point: 200 points = +200% for 8 s' }
    )
    Tip='Take Dark Ritual first (the Curse branch''s first node): it turns your mana into Cursed Energy for your curse weapons.'
    WeaponsHead='YOUR CURSES AT EACH STAGE (14 vanilla curse weapons work too)'
    Weapons=@(
      @('CursedApprenticeTome','Cursed Apprentice Tome','WALL OF FLESH'), @('GrimoireOfSin','Grimoire of Sin','EARLY HARDMODE'),
      @('TomeOfTheAbyss','Tome of the Abyss','ADAMANTITE BARS'), @('DoomOrb','Doom Orb','PLANTERA'),
      @('ScepterOfTheEnd','Scepter of the End','MOON LORD'), @('NecronomiconOfEternia','Necronomicon of Eternia','ENDGAME')
    )
    Sets=@(
      @{ Stage='FROM EARLY HARDMODE'; Name='HEXBINDER';   Head='HexbinderHat';   Body='HexbinderRobe';   Legs='HexbinderLeggings';   Bonus='The climb: Corruption back 20% faster, +1 Energy a second' }
      @{ Stage='AFTER PLANTERA';      Name='BLIGHTWEAVE'; Head='BlightweaveHood'; Body='BlightweaveRobe'; Legs='BlightweaveLeggings'; Bonus='The edge: +40 Corruption, the Collapse line 10 higher' }
      @{ Stage='AFTER GOLEM';         Name='RUINSWORN';   Head='RuinswornHood';  Body='RuinswornRobe';   Legs='RuinswornLeggings';   Bonus='The Burst: 15% stronger, 15% longer, +20 Energy back' }
    )
    FamilyHead='THE CURSE ACCESSORIES FUSE INTO ONE (each one gives Corruption)'
    Family=@( @('CursedTalisman','Cursed Talisman'), @('PactSeal','Pact Seal'), @('BlightedHeart','Blighted Heart'), @('Ruinstone','Ruinstone'), @('EternalGrimoire','Eternal Grimoire'), @('RuinCovenant','Covenant of Ruin') )
    FamilyNote="Talisman $([char]0x2192) Pact Seal and Blighted Heart $([char]0x2192) Ruinstone (both in one slot) $([char]0x2192) with the Eternal Grimoire, the Covenant of Ruin."
  }
  elementalist = @{
    Title='THE ELEMENTALIST'; Line='One element, mastered whole: fill the Link, then infuse every spell'; Accent=@(60,200,170)
    Soul='MageSoul'; Branch='ELEMENTAL'; Who='ELEMENTALIST'; Gift='ElementalApprenticeStaff'
    Steps=@(
      @{ Icon='GrimoireOfFiveElements'; Head='CHOOSE YOUR ELEMENT'; Text='Feed one chain of the Elemental branch: Fire, Water, Wind or Earth. It reshapes every magic weapon you hold.' }
      @{ Gauge=1.0; GaugeLabel='FULL'; Head='FILL THE LINK'; Text='Every spell that costs mana fills it: about 10 s of casting. Every cast also grows your element''s mastery.' }
      @{ Icon='HeartOfGaia'; Head='Q: INFUSION'; Text='For 8 s your missiles become your element''s: bigger, harder, each its own way. Your staves awaken.' }
    )
    Tiers=@(
      @{ Boss='AFTER THE WALL OF FLESH'; Name='AWAKENED';  Text='The infusion: x1, 8 s' }
      @{ Boss='AFTER PLANTERA';          Name='DEEPENED';  Text='x1.5 damage, 10 s' }
      @{ Boss='AFTER THE MOON LORD';     Name='PERFECTED'; Text='x2 damage, 12 s' }
    )
    Tip='Your element is the chain you fed most: there is no switch. A Soul Reforge hands your points back.'
    WeaponsHead='YOUR STAFF AT EACH STAGE (any magic weapon takes your element)'
    Weapons=@(
      @('ElementalApprenticeStaff','Elemental Apprentice Staff','WALL OF FLESH'), @('PhoenixStaff','Phoenix Staff','EARLY HARDMODE'),
      @('GlacialScepter','Glacial Scepter','ADAMANTITE BARS'), @('SeismicScepter','Seismic Scepter','GOLEM'), @('CataclysmStaff','Cataclysm Staff','NEBULA PILLAR'), @('HeartOfGaia','Heart of Gaia','MOON LORD')
    )
    Sets=@(
      @{ Stage='FROM EARLY HARDMODE';      Name='ATTUNER';      Head='AttunerWrap';       Body='AttunerMantle';     Legs='AttunerLeggings';      Bonus='The Link: fills 25% more, +1 a second on its own' }
      @{ Stage='AFTER A MECHANICAL BOSS';  Name='PRISMATIC';    Head='PrismaticHood';     Body='PrismaticRobe';     Legs='PrismaticLeggings';    Bonus='The mastery: grows twice as fast' }
      @{ Stage='AFTER GOLEM';              Name='QUINTESSENCE'; Head='QuintessenceCrown'; Body='QuintessenceRobe';  Legs='QuintessenceLeggings'; Bonus='The infusion: 25% harder, 15% longer, leaves 20 Link' }
    )
    FamilyHead='THE ELEMENT ACCESSORIES FUSE INTO ONE'
    Family=@( @('AttunementCharm','Attunement Charm'), @('ElementalPrism','Elemental Prism'), @('PrimalConvergence','Primal Convergence'), @('ElementalNexus','Elemental Nexus'), @('EternalGrimoire','Eternal Grimoire'), @('PrimordialCovenant','Primordial Covenant') )
    FamilyNote="Charm $([char]0x2192) Prism and Convergence $([char]0x2192) Nexus (both in one slot) $([char]0x2192) with the Eternal Grimoire, the Primordial Covenant."
  }
  archer = @{
    Title='THE ARCHER'; Line='The bow and the hunt: mark your prey, then finish it with the Hawk''s Eye'; Accent=@(120,195,85)
    Soul='RangerSoul'; Branch='BOW'; Who='ARCHER'; Gift='Longbow'
    Steps=@(
      @{ Icon='Frostpiercer'; Head='Q: MARK YOUR PREY'; Text='Q marks the foe nearest your cursor. Your arrows hit it 10% harder; when it falls, the mark jumps to the next.' }
      @{ Gauge=1.0; GaugeLabel='FULL'; Head='FILL CONCENTRATION'; Text='Every arrow into your prey fills 5. Holding your fire fills it too. A blow you take empties 30.' }
      @{ Icon='EternalHorizon'; Head='Q: THE HAWK''S EYE'; Text='At a full bar: 5 s in which every arrow is a Perfect Shot, +35% damage, and seeks your prey.' }
    )
    Tiers=@(
      @{ Boss='AFTER THE WALL OF FLESH'; Name='AWAKENED';  Text='The Hawk''s Eye: 5 s, +35%' }
      @{ Boss='AFTER PLANTERA';          Name='DEEPENED';  Text='6 s and +10% more; the bar fills 20% faster' }
      @{ Boss='AFTER THE MOON LORD';     Name='PERFECTED'; Text='7 s and +20% more; the bar fills 40% faster' }
    )
    Tip='Keep your distance: a foe within 12 tiles stops your patience from filling the bar.'
    WeaponsHead='YOUR BOW AT EACH STAGE (vanilla bows work too)'
    Weapons=@(
      @('Longbow','Longbow','WALL OF FLESH'), @('MythrilPrecisionBow','Mythril Precision Bow','EARLY HARDMODE'),
      @('ChlorophyteSniperBow','Chlorophyte Sniper Bow','CHLOROPHYTE'), @('TempleJudgement','Temple Judgement','GOLEM'),
      @('CelestialHorizon','Celestial Horizon','PILLARS'), @('EternalHorizon','Eternal Horizon','MOON LORD')
    )
    Sets=@(
      @{ Stage='FROM EARLY HARDMODE'; Name='STALKER';      Head='StalkerCap';      Body='StalkerJerkin';      Legs='StalkerLeggings';      Bonus='The prey: arrows hit it 10% harder, fill 50% more' }
      @{ Stage='AFTER CHLOROPHYTE';   Name='HAWKEYE GARB'; Head='HawkeyeGarbHood'; Body='HawkeyeGarbChest';   Legs='HawkeyeGarbLeggings';  Bonus='The rhythm: the bar fills 40% faster, Q rests 2 s less' }
      @{ Stage='AFTER GOLEM';         Name='SUNHAWK';      Head='SunhawkHelm';     Body='SunhawkCuirass';     Legs='SunhawkGreaves';       Bonus='The Eye: 1 s longer, 15% harder, leaves you 30' }
    )
    FamilyHead='THE HUNT ACCESSORIES FUSE INTO ONE'
    Family=@( @('HuntersLens','Hunter''s Lens'), @('FalconEye','Falcon Eye'), @('SteadyNerve','Steady Nerve'), @('HuntmastersScope','Huntmaster''s Scope'), @('EternalSight','Eternal Sight'), @('HuntCovenant','Covenant of the Hunt') )
    FamilyNote="Lens $([char]0x2192) Falcon Eye and Steady Nerve $([char]0x2192) Huntmaster's Scope (both in one slot) $([char]0x2192) with the Eternal Sight, the Covenant of the Hunt."
  }
  gunslinger = @{
    Title='THE GUNSLINGER'; Line='It does not hit harder: it hits where it matters'; Accent=@(225,170,60)
    Soul='RangerSoul'; Branch='GUN'; Who='GUNSLINGER'; Gift='TrainingPistol'
    Steps=@(
      @{ Icon='DeadEyeRegulator'; Head='SEE THE WEAK POINTS'; Text='Only you see them: a rhombus on the foe, one colour per verb. Shatter, Interrupt, Cripple, Disarm, Rupture.' }
      @{ Icon='MythrilRipper'; Head='SHOOT THE POINT'; Text='A bullet whose line crosses it does the verb and is a crit. The point then scars for 6 s: WHEN you hit matters.' }
      @{ Icon='VortexRipper'; Head='Q: DEAD EYE'; Text='Q picks the point nearest your cursor. Your next bullet flies to it by itself, does the verb in full and hits x5.' }
    )
    Tiers=@(
      @{ Boss='AFTER THE WALL OF FLESH'; Name='WEAK POINT I';   Text='One fixed point per foe' }
      @{ Boss='AFTER PLANTERA';          Name='WEAK POINT II';  Text='Several points, in layers: break one, find the next' }
      @{ Boss='AFTER THE MOON LORD';     Name='WEAK POINT III'; Text='Windows when the foe shoots: hit on the ring to blow the attack up' }
    )
    Tip='Dead Eye multiplies the bullet: pistols and rifles are worth the most. Shoot, pause, shoot.'
    WeaponsHead='YOUR GUN AT EACH STAGE (vanilla guns work too)'
    Weapons=@(
      @('TrainingPistol','Training Pistol','WALL OF FLESH'), @('MythrilRipper','Mythril Ripper','EARLY HARDMODE'),
      @('Suppressor','Suppressor','HALLOWED BARS'), @('ChlorophyteAutogun','Chlorophyte Autogun','CHLOROPHYTE'),
      @('SpectralShredder','Spectral Shredder','SPECTRE BARS'), @('SingularityBarrage','Singularity Barrage','MOON LORD')
    )
    Sets=@(
      @{ Stage='FROM EARLY HARDMODE'; Name='DUELIST';        Head='DuelistTricorne';  Body='DuelistCoat';        Legs='DuelistBoots';        Bonus='The sight: points 20% bigger, verbs 20% longer' }
      @{ Stage='AFTER CHLOROPHYTE';   Name='GUNSLINGER RIG'; Head='GunslingerRigHelm'; Body='GunslingerRigChest'; Legs='GunslingerRigGreaves'; Bonus='The rhythm: your points scar 35% shorter' }
      @{ Stage='AFTER GOLEM';         Name='MARSHAL';        Head='MarshalHat';       Body='MarshalDuster';      Legs='MarshalSpurs';        Bonus='The shot: Dead Eye 50% harder, its verb 50% longer' }
    )
    FamilyHead='THE DUEL ACCESSORIES FUSE INTO ONE'
    Family=@( @('RecoilDamper','Recoil Damper'), @('HotStreakRig','Hot Streak Rig'), @('DeadEyeRegulator','Dead Eye Regulator'), @('QuickdrawHolster','Quickdraw Holster'), @('EternalSight','Eternal Sight'), @('DuelCovenant','Covenant of the Duel') )
    FamilyNote="Damper $([char]0x2192) Hot Streak Rig and Dead Eye Regulator $([char]0x2192) Quickdraw Holster (both in one slot) $([char]0x2192) with the Eternal Sight, the Covenant of the Duel."
  }
  energy = @{
    Title='THE ENERGY GUNNER'; Line='Charge and discharge: fire, watch the heat climb, let it all out'; Accent=@(70,195,255)
    Soul='RangerSoul'; Branch='ENERGY'; Who='ENERGY GUNNER'; Gift='EnergySidearm'
    Steps=@(
      @{ Icon='PulseSMG'; Head='FIRE: IT HEATS'; Text='Energy weapons use no ammo. Every shot heats the weapon and STORES its damage. Stop firing and it cools.' }
      @{ Gauge=0.9; GaugeLabel='90%'; Head='DON''T BURN'; Text='Any weapon fills in about 5 s of steady fire. At 100% you overheat: it burns you and locks the weapon.' }
      @{ Icon='EterniaReactorCannon'; Head='Q: THE DISCHARGE'; Text='From 30% heat: all of it leaves as a ray that pierces a whole line and pays back what you stored.' }
    )
    Tiers=@(
      @{ Boss='AFTER THE WALL OF FLESH'; Name='AWAKENED';  Text='The Discharge, no cooldown: the heat is the cost' }
      @{ Boss='AFTER PLANTERA';          Name='DEEPENED';  Text='The red line: discharge at 90% for an OVERLOAD, x1.5' }
      @{ Boss='AFTER THE MOON LORD';     Name='PERFECTED'; Text='The ray follows your cursor; an overheat no longer locks' }
    )
    Tip='Discharge just before you burn: the hotter the weapon, the bigger the ray.'
    WeaponsHead='YOUR ENERGY WEAPON AT EACH STAGE (21 in all, each with a signature)'
    Weapons=@(
      @('EnergySidearm','Energy Sidearm','WALL OF FLESH'), @('PulseSMG','Pulse SMG','EARLY HARDMODE'),
      @('TeslaCannon','Tesla Cannon','HALLOWED BARS'), @('HyperBeam','Hyper Beam','CHLOROPHYTE'),
      @('FusionRifle','Fusion Rifle','SPECTRE BARS'), @('StellarRailgun','Stellar Railgun','MOON LORD')
    )
    Sets=@(
      @{ Stage='FROM EARLY HARDMODE'; Name='COILWRIGHT';   Head='CoilwrightGoggles'; Body='CoilwrightHarness'; Legs='CoilwrightBoots';   Bonus='The cycle: Discharge from 20%, stored heat cools slower' }
      @{ Stage='AFTER CHLOROPHYTE';   Name='REACTOR SUIT'; Head='ReactorSuitHelm';   Body='ReactorSuitChest';  Legs='ReactorSuitGreaves'; Bonus='The Discharge: shots heat 15% less, it pays 20% more' }
      @{ Stage='AFTER GOLEM';         Name='FUSION EXO';   Head='FusionExoHelm';     Body='FusionExoPlate';    Legs='FusionExoGreaves';  Bonus='The red line: starts at 80%, the Overload x1.75' }
    )
    FamilyHead='THE REACTOR ACCESSORIES FUSE INTO ONE'
    Family=@( @('CoolantRig','Coolant Rig'), @('HeatSinkArray','Heat Sink Array'), @('RefractoryPlating','Refractory Plating'), @('ArcCondenser','Arc Condenser'), @('EternalSight','Eternal Sight'), @('ReactorCovenant','Covenant of the Reactor') )
    FamilyNote="Coolant Rig $([char]0x2192) Heat Sink Array and Refractory Plating $([char]0x2192) Arc Condenser (both in one slot) $([char]0x2192) with the Eternal Sight, the Covenant of the Reactor."
  }
  advanced = @{
    Title='THE ADVANCED SUMMONER'; Line='The Summoner, improved: more slots than anyone, and a key that empowers them all'; Accent=@(255,120,180)
    Soul='SummonerSoul'; Branch='FUSION'; Who='ADVANCED SUMMONER'; Gift='FusionWhip'
    Steps=@(
      @{ Icon='PhantomReliquary'; Head='FILL EVERY SLOT'; Text='Any summon counts, vanilla''s too. The bar fills while they hit: with half your slots, it takes twice as long.' }
      @{ Gauge=1.0; GaugeLabel='FULL'; Head='MARK THE FOE'; Text='Your whip marks a foe: on it, your summons fill the COMMAND bar twice as fast. The whip itself fills nothing.' }
      @{ Icon='SingularityCore'; Head='Q: ASCENSION'; Text='6 s: your summons grow, shine and hit 20% harder, and every hit throws an echo at another foe.' }
    )
    Tiers=@(
      @{ Boss='AFTER THE WALL OF FLESH'; Name='AWAKENED';  Text='6 s, +20%, a 20% echo' }
      @{ Boss='AFTER PLANTERA';          Name='DEEPENED';  Text='7 s; the echo leaps to two foes' }
      @{ Boss='AFTER THE MOON LORD';     Name='PERFECTED'; Text='8 s, +30%; as it ends, every summon bursts on a foe' }
    )
    Tip='Each legion creature takes half a slot, and hits harder the more of them are alive.'
    WeaponsHead='THE LEGION AT EACH STAGE (the strong staves are fused from the ones you have)'
    Weapons=@(
      @('WispLantern','Wisp Lantern','THE START'), @('SpiritBanner','Spirit Banner','SKELETRON'),
      @('FusionMatrix','Fusion Matrix','EARLY HARDMODE'), @('SentinelBeacon','Sentinel Beacon','MECHANICAL BOSSES'),
      @('PhantomReliquary','Phantom Reliquary','PLANTERA'), @('SingularityCore','Singularity Core','MOON LORD')
    )
    Sets=@(
      @{ Stage='FROM EARLY HARDMODE'; Name='HERALD';         Head='HeraldCap';         Body='HeraldMantle';       Legs='HeraldBoots';           Bonus='The bar: fills 25% faster, x3 on the marked foe' }
      @{ Stage='AFTER CHLOROPHYTE';   Name='LEGION REGALIA'; Head='LegionRegaliaHood'; Body='LegionRegaliaChest'; Legs='LegionRegaliaLeggings'; Bonus='The Ascension: 1 s longer, echoes carry 10% more' }
      @{ Stage='AFTER GOLEM';         Name='ASCENDANT';      Head='AscendantCrown';    Body='AscendantRobe';      Legs='AscendantLeggings';     Bonus='The army: +2 slots; ascended, they ignore 10 defense' }
    )
    FamilyHead='THE HOST ACCESSORIES FUSE INTO ONE'
    Family=@( @('CommandersSigil','Commander''s Sigil'), @('LegionStandard','Legion Standard'), @('OverclockGovernor','Herald''s Horn'), @('WarlordsBanner','Warlord''s Banner'), @('EternalCrown','Eternal Crown'), @('HostCovenant','Covenant of the Host') )
    FamilyNote="Sigil $([char]0x2192) Legion Standard and Herald's Horn $([char]0x2192) Warlord's Banner (both in one slot) $([char]0x2192) with the Eternal Crown, the Covenant of the Host."
  }
  beast = @{
    Title='THE BEAST TAMER'; Line='Tame real creatures, raise your pack, and unleash its primal form'; Accent=@(205,105,55)
    Soul='SummonerSoul'; Branch='BEAST'; Who='BEAST TAMER'; Gift='BeastWhip'
    Steps=@(
      @{ Icon='Griffin_Tamed'; Head='TAME A CREATURE'; Text='Carry its food, weaken it below 20%, lash it with your whip and feed it. It is yours: name it, level it up.' }
      @{ Gauge=1.0; GaugeLabel='FULL'; Head='MAKE THEM BLEED'; Text='Your creatures and combat whips open the beast wound. Ferocity fills while your foes bleed, and with every prey that dies.' }
      @{ Icon='Manticore'; Head='Q: PRIMAL FORM'; Text='Your leader grows, glows and hits 2.5 times harder for 12 s, attacking its family''s way: pounce, swoop, volley.' }
    )
    Tiers=@(
      @{ Boss='AFTER THE WALL OF FLESH'; Name='AWAKENED';  Text='Your leader: x2.5, 12 s' }
      @{ Boss='AFTER PLANTERA';          Name='DEEPENED';  Text='Two creatures, x1.8 each, 14 s' }
      @{ Boss='AFTER THE MOON LORD';     Name='PERFECTED'; Text='The whole pack, x1.1 each, 16 s' }
    )
    Tip='At 0 life a creature faints until it eats. Only tamer whips and its own food heal it.'
    WeaponsHead='YOUR WHIPS: COMBAT ONES OPEN THE WOUND, TAMER ONES HEAL YOUR PACK'
    Weapons=@(
      @('BeastWhip','Beast Whip (tamer)','WALL OF FLESH'), @('BeastcallerWhip','Beastcaller Whip (tamer)','EARLY HARDMODE'),
      @('FeralLash','Feral Lash','MECHANICAL BOSSES'), @('SavageLash','Savage Lash','PLANTERA'),
      @('WildmendLash','Wildmend Lash (tamer)','PLANTERA'), @('AlphasLash','Alpha''s Lash','MOON LORD')
    )
    Sets=@(
      @{ Stage='FROM EARLY HARDMODE';         Name='WILDSTALKER'; Head='WildstalkerHood'; Body='WildstalkerCoat'; Legs='WildstalkerBoots'; Bonus='The blood: Ferocity 25% faster, +5 per bleeding prey' }
      @{ Stage='AFTER THE MECHANICAL BOSSES'; Name='ALPHAHIDE';   Head='AlphahideHood';   Body='AlphahideChest';  Legs='AlphahideGreaves'; Bonus='The pack: creatures +20% life, tamer whips heal 30% more' }
      @{ Stage='AFTER GOLEM';                 Name='PRIMEVAL';    Head='PrimevalSkull';   Body='PrimevalPlate';   Legs='PrimevalGreaves';  Bonus='The form: +2 slots, 20% harder, 2 s longer' }
    )
    FamilyHead='THE PACK ACCESSORIES FUSE INTO ONE'
    Family=@( @('AlphasFang','Alpha''s Fang'), @('BeastlordsCollar','Beastlord''s Collar'), @('PrimalTotem','Primal Totem'), @('WildheartMantle','Wildheart Mantle'), @('EternalCrown','Eternal Crown'), @('WildCovenant','Covenant of the Wild') )
    FamilyNote="Fang $([char]0x2192) Beastlord's Collar and Primal Totem $([char]0x2192) Wildheart Mantle (both in one slot) $([char]0x2192) with the Eternal Crown, the Covenant of the Wild."
  }
  tech = @{
    Title='THE TECH SUMMONER'; Line='Build your drones, gather their scrap, then wear them'; Accent=@(150,180,205)
    Soul='SummonerSoul'; Branch='TECH'; Who='TECH SUMMONER'; Gift='TechWhip'
    Steps=@(
      @{ Icon='TeslaDroneKit'; Head='DEPLOY YOUR DRONES'; Text='Drones are built from tech parts, never found. Fill your slots with them: other summons do not join the suit.' }
      @{ Gauge=1.0; GaugeLabel='FULL'; Head='PICK UP THE SCRAP'; Text='Your drones knock pieces off your foes. Walk over them: each fills 5% of the bar, which never drains.' }
      @{ Icon='OmegaDroneKit'; Head='Q: ASSEMBLE'; Text='10 s wearing your drones: their plates take the blows, and your click fires a weapon with your whole fleet''s strength.' }
    )
    Tiers=@(
      @{ Boss='AFTER THE WALL OF FLESH'; Name='AWAKENED';  Text='The suit of the drone you have the most of' }
      @{ Boss='AFTER PLANTERA';          Name='DEEPENED';  Text='Your second drone kind joins as a shoulder turret' }
      @{ Boss='AFTER THE MOON LORD';     Name='PERFECTED'; Text='Every kind you have out joins, each with its turret' }
    )
    Tip='Seven suits, one per drone kind: the Tesla electrocutes, the Rail pierces the line, the Missile seeks.'
    WeaponsHead='YOUR DRONES AT EACH STAGE (each takes one slot)'
    Weapons=@(
      @('ScoutDroneKit','Scout Drone','THE START'), @('TeslaDroneKit','Tesla Drone','METEORITE'),
      @('PlasmaDroneKit','Plasma Drone','EARLY HARDMODE'), @('RailDroneKit','Rail Drone','MECHANICAL BOSSES'),
      @('MissileDroneKit','Missile Drone','PLANTERA'), @('OmegaDroneKit','Omega Drone','MOON LORD')
    )
    Sets=@(
      @{ Stage='FROM EARLY HARDMODE'; Name='SALVAGER';    Head='SalvagerMask';    Body='SalvagerRig';        Legs='SalvagerBoots';      Bonus='The scrap: the bar 25% faster, scrap flies from farther' }
      @{ Stage='AFTER CHLOROPHYTE';   Name='EXOFRAME';    Head='ExoframeHelm';    Body='ExoframeChest';      Legs='ExoframeGreaves';    Bonus='The suit: plates 20% thicker, 2 s longer' }
      @{ Stage='AFTER GOLEM';         Name='DREADNOUGHT'; Head='DreadnoughtHelm'; Body='DreadnoughtChassis'; Legs='DreadnoughtGreaves'; Bonus='The arsenal: +2 slots, weapon and turrets 10% harder' }
    )
    FamilyHead='THE MACHINE ACCESSORIES FUSE INTO ONE'
    Family=@( @('CapacitorBank','Capacitor Bank'), @('FusionCapacitor','Fusion Capacitor'), @('ReactivePlating','Reactive Plating'), @('AssemblyCore','Assembly Core'), @('EternalCrown','Eternal Crown'), @('MachineCovenant','Covenant of the Machine') )
    FamilyNote="Bank $([char]0x2192) Fusion Capacitor and Reactive Plating $([char]0x2192) Assembly Core (both in one slot) $([char]0x2192) with the Eternal Crown, the Covenant of the Machine."
  }
}
if ($Name -eq 'all') { foreach ($k in @($cards.Keys)) { & $PSCommandPath -Name $k -Gear:$Gear; if ($LASTEXITCODE) { exit 1 } }; return }
if (-not $cards.Contains($Name)) { throw "No guide card called '$Name' (have: $($cards.Keys -join ', '))." }
$C = $cards[$Name]
$accent = [System.Drawing.Color]::FromArgb(255, $C.Accent[0], $C.Accent[1], $C.Accent[2])
# the panels are neutral; their edges and the tip take the subclass colour
$panel = [System.Drawing.Color]::FromArgb(228, 34, 32, 38)
$edge = [System.Drawing.Color]::FromArgb(150, $C.Accent[0], $C.Accent[1], $C.Accent[2])
$tipFill = [System.Drawing.Color]::FromArgb(235, [int]($C.Accent[0]*0.3), [int]($C.Accent[1]*0.3), [int]($C.Accent[2]*0.3))

# --- the sprites ------------------------------------------------------------------------------
function LoadPng($p){ $i=[System.Drawing.Image]::FromFile($p); $b=New-Object System.Drawing.Bitmap $i; $i.Dispose(); return $b }
# D-060: an animated item's PNG is a strip of frames, listed in WeaponAnimationSystem.cs; a card
# shows frame 0.
$animated = @{}
foreach ($m in [regex]::Matches((Get-Content -Raw (Join-Path $repoRoot "Content\Systems\WeaponAnimationSystem.cs")), '\("(\w+)",\s*(\d+),\s*\d+\)')) { $animated[$m.Groups[1].Value] = [int]$m.Groups[2].Value }
$pngIndex = @{}
foreach ($f in Get-ChildItem (Join-Path $repoRoot "Content") -Recurse -Filter *.png) { if ($pngIndex.ContainsKey($f.BaseName)) { $pngIndex[$f.BaseName] = $null } else { $pngIndex[$f.BaseName] = $f.FullName } }
function Res($n){
  if (-not $pngIndex.ContainsKey($n)) { throw "No sprite called $n under Content\." }
  if (-not $pngIndex[$n]) { throw "More than one sprite is called $n; this card cannot tell which." }
  return $pngIndex[$n]
}
# the great beasts are NPC sheets of BeastSheet.Frames frames (tools/gen_beasts.js); a card shows the first
$mythicFrames = [int]([regex]::Match((Get-Content -Raw (Join-Path $repoRoot "Content\NPCs\Mythic\BeastSheet.cs")), ' Frames = (\d+)').Groups[1].Value)
if ($mythicFrames -lt 2) { throw "BeastSheet.cs no longer says how many frames its sheets have." }
# the Eternal is a town NPC sheet; a card shows its first frame (EternalNPC.cs)
$eternalFrames = [int]([regex]::Match((Get-Content -Raw (Join-Path $repoRoot "Content\NPCs\EternalNPC.cs")), 'npcFrameCount\[NPC\.type\]\s*=\s*(\d+)').Groups[1].Value)
if ($eternalFrames -lt 2) { throw "EternalNPC.cs no longer says how many frames its sheet has." }
# a great beast is large: its frame without the empty margin, at one pixel for each of its art's 2x2 blocks
function Halved($b){
  $x0=$b.Width; $y0=$b.Height; $x1=0; $y1=0
  for ($y=0;$y -lt $b.Height;$y+=2){ for ($x=0;$x -lt $b.Width;$x+=2){ if ($b.GetPixel($x,$y).A -gt 0) { if ($x -lt $x0){$x0=$x}; if ($x -gt $x1){$x1=$x}; if ($y -lt $y0){$y0=$y}; if ($y -gt $y1){$y1=$y} } } }
  $h = New-Object System.Drawing.Bitmap ([int](($x1-$x0)/2+1)),([int](($y1-$y0)/2+1))
  for ($y=0;$y -lt $h.Height;$y++){ for ($x=0;$x -lt $h.Width;$x++){ $h.SetPixel($x,$y,$b.GetPixel($x0+2*$x,$y0+2*$y)) } }
  $b.Dispose(); return $h
}
function LoadIcon($n){
  $path = Res $n
  $b = LoadPng $path
  if ($path -match '\\NPCs\\Mythic\\') { $animated[$n] = $mythicFrames }
  if ($n -eq 'EternalNPC') { $animated[$n] = $eternalFrames }
  if ($animated.ContainsKey($n) -and $animated[$n] -gt 1) {
    $c = $b.Clone((New-Object System.Drawing.Rectangle 0,0,$b.Width,([int]($b.Height/$animated[$n]))), $b.PixelFormat); $b.Dispose(); if ($path -match '\\NPCs\\Mythic\\') { return Halved $c }; return $c
  }
  return $b
}

# vanilla's player skin, decoded once into %TEMP% (as tools/gen_poster.ps1 does)
$work = Join-Path $env:TEMP "eternia_vanilla"; New-Item -ItemType Directory -Force $work | Out-Null
$images = if ($env:TERRARIA_IMAGES) { $env:TERRARIA_IMAGES } else { "D:\Steam\steamapps\common\Terraria\Content\Images" }
$toDecode = @()
foreach ($s in @('Player_0_0','Player_0_1','Player_0_2','Player_0_3','Player_0_10')) { if (-not (Test-Path (Join-Path $work "$s.rgba"))) { Copy-Item (Join-Path $images "$s.xnb") (Join-Path $work "$s.xnb") -Force; $toDecode += (Join-Path $work "$s.xnb") } }
if ($toDecode.Count) { & dotnet run --project (Join-Path $repoRoot "tools\xnbdump") -- @toDecode | Out-Null; if ($LASTEXITCODE) { throw "xnbdump failed" } }
function Rgba($s){ $d=(Get-Content (Join-Path $work "$s.dim")) -split ' '; @{ W=[int]$d[0]; H=[int]$d[1]; D=[IO.File]::ReadAllBytes((Join-Path $work "$s.rgba")) } }
function WornFrame($set){
  $f = New-Object System.Drawing.Bitmap 40,56
  foreach ($part in @(@('Player_0_3',@(255,125,90)),@('Player_0_10',@(255,125,90)),@('Player_0_0',@(255,125,90)),@('Player_0_1',@(255,255,255)),@('Player_0_2',@(70,60,110)))) {
    $r = Rgba $part[0]; $c = $part[1]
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

# --- drawing ----------------------------------------------------------------------------------
$W = 1280
$script:g = $null
function NewCanvas($h){
  $b = New-Object System.Drawing.Bitmap $W,$h
  $script:g = [System.Drawing.Graphics]::FromImage($b)
  $script:g.SmoothingMode = 'AntiAlias'; $script:g.TextRenderingHint = 'AntiAliasGridFit'
  $bg = New-Object System.Drawing.Drawing2D.LinearGradientBrush (New-Object System.Drawing.Rectangle 0,0,$W,$h), ([System.Drawing.Color]::FromArgb(255,26,25,30)), ([System.Drawing.Color]::FromArgb(255,13,12,15)), 90
  $script:g.FillRectangle($bg,0,0,$W,$h); $bg.Dispose()
  Glow ($W/2) 60 560 150 70 $C.Accent
  return $b
}
function Glow($cx,$cy,$rx,$ry,$a,$col){
  $path = New-Object System.Drawing.Drawing2D.GraphicsPath; $path.AddEllipse([float]($cx-$rx),[float]($cy-$ry),[float](2*$rx),[float](2*$ry))
  $br = New-Object System.Drawing.Drawing2D.PathGradientBrush $path
  $br.CenterColor = [System.Drawing.Color]::FromArgb($a,$col[0],$col[1],$col[2]); $br.SurroundColors = @([System.Drawing.Color]::FromArgb(0,$col[0],$col[1],$col[2]))
  $script:g.FillPath($br,$path); $br.Dispose(); $path.Dispose()
}
function F($size,$style='Regular'){ New-Object System.Drawing.Font 'Segoe UI',$size,([System.Drawing.FontStyle]$style) }
$white = [System.Drawing.Brushes]::White
$soft = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255,218,212,210))
$dim = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255,160,150,150))
$accentB = New-Object System.Drawing.SolidBrush $accent
$accentL = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255,[Math]::Min(255,$C.Accent[0]+60),[Math]::Min(255,$C.Accent[1]+60),[Math]::Min(255,$C.Accent[2]+60)))
$center = New-Object System.Drawing.StringFormat; $center.Alignment = 'Center'
function TextC($s,$font,$brush,$cx,$y,$w){ $script:g.DrawString($s,$font,$brush,(New-Object System.Drawing.RectangleF ([float]($cx-$w/2)),([float]$y),([float]$w),400),$center) }
function TextBox($s,$font,$brush,$x,$y,$w,$h){ $script:g.DrawString($s,$font,$brush,(New-Object System.Drawing.RectangleF ([float]$x),([float]$y),([float]$w),([float]$h))) }
function Pixel($img,$x,$y,$k){ $script:g.InterpolationMode='NearestNeighbor'; $script:g.PixelOffsetMode='Half'; $script:g.DrawImage($img,[float]$x,[float]$y,[float]($img.Width*$k),[float]($img.Height*$k)); $script:g.PixelOffsetMode='Default' }
function FitK($img,$bw,$bh){ [Math]::Max(1,[int][Math]::Floor([Math]::Min($bw/$img.Width,$bh/$img.Height))) }
function Round($x,$y,$w,$h,$r,$fill,$line){
  $p = New-Object System.Drawing.Drawing2D.GraphicsPath
  $p.AddArc($x,$y,2*$r,2*$r,180,90); $p.AddArc($x+$w-2*$r,$y,2*$r,2*$r,270,90); $p.AddArc($x+$w-2*$r,$y+$h-2*$r,2*$r,2*$r,0,90); $p.AddArc($x,$y+$h-2*$r,2*$r,2*$r,90,90); $p.CloseFigure()
  if ($fill) { $b = New-Object System.Drawing.SolidBrush $fill; $script:g.FillPath($b,$p); $b.Dispose() }
  if ($line) { $pen = New-Object System.Drawing.Pen $line,1.4; $script:g.DrawPath($pen,$p); $pen.Dispose() }
  $p.Dispose()
}
function Chevron($cx,$cy,$size){
  $pts = [System.Drawing.PointF[]]@((New-Object System.Drawing.PointF ([float]($cx-$size/2)),([float]($cy-$size))), (New-Object System.Drawing.PointF ([float]($cx+$size/2)),([float]$cy)), (New-Object System.Drawing.PointF ([float]($cx-$size/2)),([float]($cy+$size))))
  $script:g.FillPolygon($accentB,$pts)
}
function Header($s,$y){
  TextC $s (F 13 'Bold') $accentL ($W/2) $y 1240
  $pen = New-Object System.Drawing.Pen ([System.Drawing.Color]::FromArgb(110,$C.Accent[0],$C.Accent[1],$C.Accent[2])),1
  $script:g.DrawLine($pen,40,$y+30,$W-40,$y+30); $pen.Dispose()
}
function Icon($rel,$cx,$cy,$bw,$bh,$maxK=6){
  $ic = LoadIcon $rel; $k = [Math]::Min($maxK,(FitK $ic $bw $bh))
  Pixel $ic ($cx-$ic.Width*$k/2) ($cy-$ic.Height*$k/2) $k; $ic.Dispose()
}
function Gauge($cx,$cy,$fill,$label){
  $w = 190; $h = 26; $x = $cx-$w/2; $y = $cy-$h/2
  Round $x $y $w $h 6 ([System.Drawing.Color]::FromArgb(255,40,30,34)) ([System.Drawing.Color]::FromArgb(255,120,100,104))
  Round ($x+3) ($y+3) (($w-6)*$fill) ($h-6) 4 $accent $null
  $lx = $x + $w*$fill
  $pen = New-Object System.Drawing.Pen ([System.Drawing.Color]::White),2; $script:g.DrawLine($pen,$lx,$y-6,$lx,$y+$h+6); $pen.Dispose()
  $lab = if ($label) { $label } else { [string][int]($fill*100) }
  TextC $lab (F 10 'Bold') $white ([Math]::Min($lx, $x+$w-30)) ($y+$h+6) 80
}
function Footer($h){ $script:g.DrawString("Eternia $([char]0x00B7) an RPG overhaul for Terraria",(F 8.5),$dim,[float]22,[float]($h-26)) }

# === "Start here": the first steps, then the map of the twelve subclasses ======================
if ($C.Kind -eq 'start') {
  $H1 = 930
  $bmp = NewCanvas $H1
  TextC $C.Title (F 40 'Bold') $white ($W/2) 18 1200
  TextC $C.Line (F 15) $soft ($W/2) 84 1200

  Header 'YOUR FIRST STEPS' 128
  $steps = @(
    @{ Icon='EternalNPC';  Head='MEET THE ETERNAL';  Text='The town NPC that comes with Eternia. Take an Empty Soul from it.' }
    @{ Souls=$true;        Head='CHOOSE YOUR CLASS'; Text='Craft the Empty Soul into a Warrior, Mage, Ranger or Summoner Soul.' }
    @{ Icon='WarriorSoul'; Head='WEAR IT';           Text='Put the Soul in an accessory slot. Now every kill gives you EXP.' }
    @{ Key='P';            Head='OPEN THE MENU';     Text='P opens your Soul, your Stats, your Passives and the boss Codex.' }
  )
  $cw = 284; $cg = 28; $cx0 = ($W - (4*$cw + 3*$cg))/2; $cyy = 174; $ch = 250
  for ($i=0;$i -lt 4;$i++){
    $s = $steps[$i]; $x = $cx0 + $i*($cw+$cg)
    Round $x $cyy $cw $ch 12 $panel $edge
    Glow ($x+$cw/2) ($cyy+80) 100 52 60 $C.Accent
    $script:g.FillEllipse($accentB,[float]($x+14),[float]($cyy+12),34,34)
    TextC ([string]($i+1)) (F 15 'Bold') $white ($x+31) ($cyy+15) 34
    if ($s.Souls) { $j = 0; foreach ($sn in 'WarriorSoul','MageSoul','RangerSoul','SummonerSoul') { Icon $sn ($x+$cw/2-81+$j*54) ($cyy+80) 48 64 3; $j++ } }
    elseif ($s.Key) {
      Round ($x+$cw/2-36) ($cyy+44) 72 72 10 ([System.Drawing.Color]::FromArgb(255,52,48,58)) ([System.Drawing.Color]::FromArgb(255,210,200,220))
      TextC $s.Key (F 30 'Bold') $white ($x+$cw/2) ($cyy+52) 72
    }
    else { Icon $s.Icon ($x+$cw/2) ($cyy+80) 160 112 3 }
    TextC $s.Head (F 14 'Bold') $white ($x+$cw/2) ($cyy+142) ($cw-16)
    TextC $s.Text (F 11) $soft ($x+$cw/2) ($cyy+172) ($cw-30)
    if ($i -lt 3) { Chevron ($x+$cw+$cg/2) ($cyy+$ch/2) 10 }
  }

  # the two rules of the Soul, in red: they are the ones that kill
  Header 'THE TWO SOUL RULES' 446
  $rules = @(
    @{ Head='ALWAYS WEAR YOUR SOUL'; Text='Own a class Soul but take it off, and a heavy penalty falls on your damage, defense and speed.' }
    @{ Head='STAY IN YOUR CLASS';    Text='With a Soul on, a weapon of another class KILLS you. Not a penalty: death.' }
  )
  $rw = ($W - 80 - 30)/2
  for ($i=0;$i -lt 2;$i++){
    $x = 40 + $i*($rw+30); $y = 492
    Round $x $y $rw 110 12 ([System.Drawing.Color]::FromArgb(235,62,22,28)) ([System.Drawing.Color]::FromArgb(255,225,75,85))
    $script:g.FillEllipse((New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255,225,75,85))),[float]($x+22),[float]($y+31),48,48)
    TextC '!' (F 24 'Bold') $white ($x+46) ($y+34) 48
    TextBox $rules[$i].Head (F 16 'Bold') $white ($x+90) ($y+16) ($rw-110) 30
    TextBox $rules[$i].Text (F 11.5) $soft ($x+90) ($y+50) ($rw-110) 56
  }

  # how a soul grows
  Header 'HOW YOU GROW' 626
  $grow = @(
    @{ Head='LEVEL UP';          Text='Kills give EXP. Each level: 3 stat points and 1 passive point.' }
    @{ Head='THE LEVEL CAP';     Text='A new world caps you at 10. Every boss of the Codex raises it, up to 100.' }
    @{ Head='THE WALL OF FLESH'; Text='Kill it at level 20: the branch you fed most makes your subclass.' }
    @{ Head='HARDMODE';          Text='Your subclass and its Q. Plantera and the Moon Lord make it stronger.' }
  )
  for ($i=0;$i -lt 4;$i++){
    $x = $cx0 + $i*($cw+$cg); $y = 672
    Round $x $y $cw 120 12 $panel $edge
    TextC $grow[$i].Head (F 13 'Bold') $accentL ($x+$cw/2) ($y+14) ($cw-16)
    TextC $grow[$i].Text (F 11) $soft ($x+$cw/2) ($y+42) ($cw-30)
    if ($i -lt 3) { Chevron ($x+$cw+$cg/2) ($y+60) 10 }
  }

  Round 40 814 ($W-80) 58 10 $tipFill $accent
  TextC "TIP: $($C.Tip)" (F 12.5 'Bold') $white ($W/2) 830 ($W-120)
  Footer $H1
  $script:g.Dispose()
  $play = Join-Path $outDir "$Name-play.png"; $bmp.Save($play,[System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()

  # picture 2: the twelve subclasses, from the cards above (their colour, gift and Q)
  $H2 = 980
  $bmp = NewCanvas $H2
  TextC 'THE TWELVE SUBCLASSES' (F 30 'Bold') $white ($W/2) 18 1200
  TextC 'At the Wall of Flesh, level 20: the branch you fed most decides which one you become' (F 13) $soft ($W/2) 70 1200
  $classes = @(
    @{ Name='WARRIOR';  Soul='WarriorSoul';  Subs=@('swordsman','fighter','guardian') }
    @{ Name='MAGE';     Soul='MageSoul';     Subs=@('infinity','cursed','elementalist') }
    @{ Name='RANGER';   Soul='RangerSoul';   Subs=@('archer','gunslinger','energy') }
    @{ Name='SUMMONER'; Soul='SummonerSoul'; Subs=@('advanced','beast','tech') }
  )
  $colW = 290; $colG = 18; $col0 = ($W - (4*$colW + 3*$colG))/2
  for ($c=0;$c -lt 4;$c++){
    $cl = $classes[$c]; $x = $col0 + $c*($colW+$colG)
    # the class name, with its Soul just left of it
    $nameW = $script:g.MeasureString($cl.Name, (F 18 'Bold')).Width
    Icon $cl.Soul ($x+$colW/2+14-$nameW/2-22) 136 40 48 2
    TextC $cl.Name (F 18 'Bold') $white ($x+$colW/2+14) 120 ($colW-40)
    for ($r=0;$r -lt 3;$r++){
      $sc = $cards[$cl.Subs[$r]]; $col = $sc.Accent; $y = 176 + $r*256; $h = 240
      Round $x $y $colW $h 12 $panel ([System.Drawing.Color]::FromArgb(170,$col[0],$col[1],$col[2]))
      Glow ($x+$colW/2) ($y+60) 100 46 70 $col
      Icon $sc.Gift ($x+$colW/2) ($y+60) 200 92 3
      $light = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255,[Math]::Min(255,$col[0]+60),[Math]::Min(255,$col[1]+60),[Math]::Min(255,$col[2]+60)))
      TextC ($sc.Title -replace '^THE ','') (F 16 'Bold') $light ($x+$colW/2) ($y+112) $colW
      TextC "$($sc.Branch) BRANCH" (F 9 'Bold') $dim ($x+$colW/2) ($y+140) $colW
      $q = ($sc.Steps | Where-Object { $_.Head -like 'Q:*' } | Select-Object -Last 1).Head
      TextC $q (F 11 'Bold') $white ($x+$colW/2) ($y+160) $colW
      TextC $sc.Line (F 10) $soft ($x+$colW/2) ($y+184) ($colW-24)
      $light.Dispose()
    }
  }
  Footer $H2
  $script:g.Dispose()
  $gearPng = Join-Path $outDir "$Name-gear.png"; $bmp.Save($gearPng,[System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
  Write-Host "guide cards -> $play, $gearPng"
  return
}

# === picture 1: how it plays =================================================================
$H1 = 900
$bmp = NewCanvas $H1
TextC $C.Title (F 40 'Bold') $white ($W/2) 18 1200
TextC $C.Line (F 15) $soft ($W/2) 84 1200

# how you get it: four chips joined by arrows
Header 'HOW YOU GET IT' 128
$soulName = ($C.Soul -replace 'Soul$', '').ToUpper()
$article = if ($C.Who -match '^[AEIOU]') { 'an' } else { 'a' }
$path = @(
  @{ Icon=$C.Soul; Text="Carry the $soulName SOUL" }
  @{ Text="Spend your points in the $($C.Branch) branch" }
  @{ Text='Kill the WALL OF FLESH at level 20' }
  @{ Icon=$C.Gift; Text="You are $article $($C.Who)" }
)
$n = $path.Count; $chipW = 262; $gap = 40; $x0 = ($W - ($n*$chipW + ($n-1)*$gap))/2; $cy = 172
for ($i=0;$i -lt $n;$i++){
  $p = $path[$i]; $x = $x0 + $i*($chipW+$gap)
  Round $x $cy $chipW 64 10 ($panel) ($edge)
  if ($p.Icon) { Icon $p.Icon ($x+34) ($cy+32) 44 52 2; TextBox $p.Text (F 11.5 'Bold') $white ($x+62) ($cy+12) ($chipW-70) 50 }
  else { TextBox $p.Text (F 11.5 'Bold') $white ($x+16) ($cy+12) ($chipW-28) 50 }
  if ($i -lt $n-1) { Chevron ($x+$chipW+$gap/2) ($cy+32) 10 }
}

# how to play: three numbered steps
Header 'HOW TO PLAY' 266
$sw = 384; $sh = 270; $sgap = 34; $sx0 = ($W - (3*$sw + 2*$sgap))/2; $sy = 312
for ($i=0;$i -lt 3;$i++){
  $s = $C.Steps[$i]; $x = $sx0 + $i*($sw+$sgap)
  Round $x $sy $sw $sh 12 ($panel) ($edge)
  Glow ($x+$sw/2) ($sy+84) 120 60 60 $C.Accent
  $script:g.FillEllipse($accentB,[float]($x+16),[float]($sy+14),40,40)
  TextC ([string]($i+1)) (F 18 'Bold') $white ($x+36) ($sy+17) 40
  if ($s.Gauge) { Gauge ($x+$sw/2) ($sy+84) $s.Gauge $s.GaugeLabel } else { Icon $s.Icon ($x+$sw/2) ($sy+86) 200 92 4 }
  TextC $s.Head (F 15 'Bold') $white ($x+$sw/2) ($sy+142) ($sw-20)
  TextC $s.Text (F 11.5) $soft ($x+$sw/2) ($sy+176) ($sw-36)
  if ($i -lt 2) { Chevron ($x+$sw+$sgap/2) ($sy+$sh/2) 12 }
}

# it grows: one card per tier, its boss above
Header 'IT GROWS WITH THE WORLD' 608
$tw = 384; $th = 118; $ty = 654
for ($i=0;$i -lt 3;$i++){
  $t = $C.Tiers[$i]; $x = $sx0 + $i*($tw+$sgap)
  Round $x $ty $tw $th 12 ($panel) ($edge)
  TextC $t.Boss (F 9.5 'Bold') $accentL ($x+$tw/2) ($ty+12) $tw
  TextC $t.Name (F 19 'Bold') $white ($x+$tw/2) ($ty+32) $tw
  TextC $t.Text (F 11) $soft ($x+$tw/2) ($ty+70) ($tw-30)
  if ($i -lt 2) { Chevron ($x+$tw+$sgap/2) ($ty+$th/2) 10 }
}

# the one tip
Round 40 798 ($W-80) 58 10 $tipFill $accent
TextC "TIP: $($C.Tip)" (F 12.5 'Bold') $white ($W/2) 814 ($W-120)
Footer $H1
$script:g.Dispose()
$play = Join-Path $outDir "$Name-play.png"; $bmp.Save($play,[System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
if (-not $Gear) { Write-Host "guide card -> $play"; return }

# === picture 2: your gear =====================================================================
$H2 = 1010
$bmp = NewCanvas $H2
TextC "$($C.Title): YOUR GEAR" (F 30 'Bold') $white ($W/2) 18 1200

# the weapon at each stage, along a line
Header $C.WeaponsHead 84
$nw = $C.Weapons.Count; $cell = [Math]::Min(200, [int](($W-80)/$nw)); $wx0 = ($W - $nw*$cell)/2; $wy = 132
# each weapon at the largest whole scale that fits its cell, at most 3x: a tome is not drawn smaller
# just because a long sword shares its row
$pen = New-Object System.Drawing.Pen ([System.Drawing.Color]::FromArgb(150,$C.Accent[0],$C.Accent[1],$C.Accent[2])),2
$script:g.DrawLine($pen,[float]($wx0+$cell/2),[float]($wy+118),[float]($wx0+$cell*($nw-0.5)),[float]($wy+118)); $pen.Dispose()
for ($i=0;$i -lt $nw;$i++){
  $wp = $C.Weapons[$i]; $mx = $wx0 + $i*$cell + $cell/2
  Glow $mx ($wy+46) 60 44 60 $C.Accent
  $ic = LoadIcon $wp[0]; $wk = [Math]::Min(3, (FitK $ic ($cell-40) 76)); Pixel $ic ($mx-$ic.Width*$wk/2) ($wy+46-$ic.Height*$wk/2) $wk; $ic.Dispose()
  TextC $wp[1] (F 11 'Bold') $white $mx ($wy+90) $cell
  $script:g.FillEllipse($accentB,[float]($mx-6),[float]($wy+112),12,12)
  TextC $wp[2] (F 8.5 'Bold') $accentL $mx ($wy+130) $cell
}

# the armour sets, worn
Header 'YOUR ARMOUR IN HARDMODE' 300
$ns = $C.Sets.Count
for ($i=0;$i -lt $ns;$i++){
  $s = $C.Sets[$i]; $mx = [int]($W*(2*$i+1)/(2*$ns))
  Glow $mx 480 150 140 70 $C.Accent
  $fr = WornFrame $s; Pixel $fr ($mx-100) 344 5; $fr.Dispose()
  TextC $s.Stage (F 9.5 'Bold') $accentL $mx 630 400
  TextC $s.Name (F 19 'Bold') $white $mx 648 400
  TextC $s.Bonus (F 11.5) $soft $mx 686 360
  if ($i -lt $ns-1) { Chevron ($mx + $W/(2*$ns)) 480 12 }
}

# the accessory family
Header $C.FamilyHead 750
$nf = $C.Family.Count; $fc = [Math]::Min(230, [int](($W-80)/$nf)); $fx0 = ($W - $nf*$fc)/2
$fk = ($C.Family | ForEach-Object { $ic = LoadIcon $_[0]; FitK $ic 120 110; $ic.Dispose() } | Measure-Object -Minimum).Minimum
for ($i=0;$i -lt $nf;$i++){
  $fa = $C.Family[$i]; $mx = $fx0 + $i*$fc + $fc/2; $y = 796
  Glow $mx ($y+50) 60 50 70 $C.Accent
  $ic = LoadIcon $fa[0]; Pixel $ic ($mx-$ic.Width*$fk/2) ($y+50-$ic.Height*$fk/2) $fk; $ic.Dispose()
  TextC $fa[1] (F 11 'Bold') $white $mx ($y+106) $fc
  if ($i -lt $nf-1) { Chevron ($mx+$fc/2) ($y+50) 9 }
}
TextC $C.FamilyNote (F 11.5) $soft ($W/2) 940 1200
Footer $H2
$script:g.Dispose()
$gearPng = Join-Path $outDir "$Name-gear.png"; $bmp.Save($gearPng,[System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()

Write-Host "guide cards -> $play, $gearPng"
