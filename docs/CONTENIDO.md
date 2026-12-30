# Contenido del mod

> **Archivo generado.** No edites los números a mano: salen del código. Para actualizarlo, corre
> `powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_content_table.ps1`.
> Lo único que se escribe a mano es la columna **Estado** (`idea` / `hecho` / `probado`): el
> generador la conserva fila por fila. Un objeto nuevo entra como `hecho`; márcalo `probado`
> cuando lo hayas jugado.

**535 objetos y 9 NPCs/jefes.** Uso = ticks por uso (60 = 1 segundo). Daño, uso y defensa son
los de base: sin las bonificaciones de clase, árbol, stats ni munición. Una casilla vacía significa
que el código no fija ese número de forma directa (por ejemplo un accesorio no tiene daño).

**Cómo se obtiene:** `Receta` = se craftea (la receta está en su columna). `drop Enemigo (Archivo) 1/N`
= lo suelta ese enemigo, 1 vez de cada N. `vía Archivo` = otro archivo del código lo menciona fuera de
una receta: puede ser quien lo da (una tienda, una recompensa, un cofre) o solo quien lo revisa;
abre ese archivo para saber cuál de las dos.

## Armas -- Guerrero (espadas) (18)

| Clase (código) | Nombre visible | Base | Daño | Uso | Defensa | Rareza | Receta | Cómo se obtiene | Estado |
|---|---|---|---|---|---|---|---|---|---|
| `BonewardenSabre` | Bonewarden Sabre | ModItem | 19 | 16 |  | Blue |  | drop CursedSkull (SwordsmanDropsGlobalNPC) 1/60; vía SwordsmanChestLoot | hecho |
| `ChlorophyteHemoblade` | Chlorophyte Hemoblade | ModItem | 64 | 15 |  | Lime | 1 Thornrender, 1 ChlorophyteSaber @ MythrilAnvil | Receta | hecho |
| `CorruptorsRipper` | Corruptor's Ripper | ModItem | 16 | 18 |  | Blue | 1 SerratedIronBlade, 1 EterniaEvilSword (grupo), 5 EterniaEvilScale (grupo) @ Anvils | Receta | hecho |
| `CrimsonRequiem` | Crimson Requiem | ModItem | 92 | 22 |  | Yellow | 1 HallowedBloodletter, 1 NightsEdge, 1 BrokenHeroSword, 8 ChlorophyteBar @ MythrilAnvil | Receta; drop Mothron (SwordsmanDropsGlobalNPC) 1/4 | hecho |
| `DreadReaver` | Dread Reaver | ModItem | 19 | 28 |  | Blue |  | drop EyeofCthulhu (SwordsmanDropsGlobalNPC) 1/2 | hecho |
| `Exsanguinator` | Exsanguinator | ModItem | 112 | 14 |  | Red | 1 CrimsonRequiem, 1 SolarEruption, 12 LunarBar @ LunarCraftingStation | Receta | hecho |
| `HallowedBloodletter` | Hallowed Bloodletter | ModItem | 62 | 20 |  | Lime | 1 QuicksilverFang, 1 Excalibur, 5 SoulofMight, 5 SoulofSight, 5 SoulofFright @ MythrilAnvil | Receta | hecho |
| `HuntersWarblade` | Hunter's Warblade | ModItem | 15 | 21 |  | Blue | 1 SerratedIronBlade, 10 EterniaGold (grupo) @ Anvils | Receta | hecho |
| `MoltenGutripper` | Molten Gutripper | ModItem | 25 | 25 |  | Orange | 1 HuntersWarblade, 1 FieryGreatsword @ Anvils | Receta | hecho |
| `NullsteelReaver` | Nullsteel Reaver | ModItem | 62 | 20 |  | Lime | 1 ReveniteCleaver, 10 NullsteelBar @ MythrilAnvil | Receta | hecho |
| `QuicksilverFang` | Quicksilver Fang | ModItem | 32 | 18 |  | Pink | 1 SilverlightRapier, 10 EterniaMythril (grupo) @ MythrilAnvil | Receta | hecho |
| `ReveniteCleaver` | Revenite Cleaver | ModItem | 22 | 20 |  | Green | 14 ReveniteBar @ Anvils | Receta | hecho |
| `SanguineCleaver` | Sanguine Cleaver | ModItem | 48 | 30 |  | LightPurple | 1 MoltenGutripper, 10 EterniaAdamantite (grupo) @ MythrilAnvil | Receta | hecho |
| `SerratedIronBlade` | Serrated Iron Blade | ModItem | 9 | 19 |  | White | 1 TrainingBlade, 8 IronBar (grupo) @ Anvils | Receta | hecho |
| `SilverlightRapier` | Silverlight Rapier | ModItem | 10 | 16 |  | White | 1 TrainingBlade, 8 EterniaSilver (grupo) @ Anvils | Receta | hecho |
| `Thornrender` | Thornrender | ModItem | 24 | 23 |  | Blue | 1 BladeofGrass, 12 BeeWax @ Anvils | Receta; drop QueenBee (SwordsmanDropsGlobalNPC) 1/3 | hecho |
| `TitansGutcleaver` | Titan's Gutcleaver | ModItem | 84 | 32 |  | Yellow | 1 SanguineCleaver, 8 BeetleHusk, 8 ChlorophyteBar @ MythrilAnvil | Receta | hecho |
| `TrainingBlade` | Training Blade | ModItem | 8 | 22 |  | White | 10 Wood @ WorkBenches | Receta | hecho |

## Armas -- Peleador (puños) (13)

| Clase (código) | Nombre visible | Base | Daño | Uso | Defensa | Rareza | Receta | Cómo se obtiene | Estado |
|---|---|---|---|---|---|---|---|---|---|
| `BloodfeastGauntlets` | Bloodfeast Gauntlets | ModItem | 24 | 13 |  | Orange |  | drop BrainofCthulhu (FighterDropsGlobalNPC) 1/2; vía FighterDropsGlobalNPC | hecho |
| `EternalFury` | Eternal Fury | ModItem | 116 | 12 |  | Purple | 1 PlaguebringerFists, 1 LuminiteKnuckles, 4 FragmentSolar, 4 FragmentVortex, 4 FragmentNebula, 4 FragmentStardust @ LunarCraftingStation | Receta | hecho |
| `HallowedKnuckles` | Hallowed Knuckles | ModItem | 54 | 13 |  | Lime | 1 MythrilBrawlers, 1 Pwnhammer, 10 HallowedBar @ MythrilAnvil | Receta | hecho |
| `IronKnuckles` | Iron Knuckles | ModItem | 11 | 13 |  | White | 1 PaddedFists, 8 IronBar (grupo) @ Anvils | Receta | hecho |
| `LuminiteKnuckles` | Luminite Knuckles | ModItem | 98 | 13 |  | Red | 1 NightfallGauntlets, 1 SolarEruption, 10 LunarBar @ LunarCraftingStation | Receta | hecho |
| `MoltenKnuckles` | Molten Knuckles | ModItem | 20 | 14 |  | Orange | 1 IronKnuckles, 10 HellstoneBar @ Anvils | Receta | hecho |
| `MythrilBrawlers` | Mythril Brawlers | ModItem | 42 | 13 |  | LightRed | 1 MoltenKnuckles, 10 EterniaMythril (grupo) @ MythrilAnvil | Receta | hecho |
| `NightfallGauntlets` | Nightfall Gauntlets | ModItem | 64 | 13 |  | Yellow | 1 HallowedKnuckles, 1 BrokenHeroSword, 6 HallowedBar @ MythrilAnvil | Receta; drop Mothron (FighterDropsGlobalNPC) 1/4 | hecho |
| `PaddedFists` | Padded Fists | ModItem | 8 | 13 |  | White | 12 Wood @ WorkBenches | Receta | hecho |
| `PlaguebringerFists` | Plaguebringer Fists | ModItem | 78 | 13 |  | Cyan | 1 ThornfistGauntlets, 1 ChlorophyteWarhammer, 6 BeetleHusk @ MythrilAnvil | Receta; drop Plantera (FighterDropsGlobalNPC) 1/3 | hecho |
| `ProspectorsGauntlets` | Prospector's Gauntlets | ModItem | 15 | 14 |  | Blue |  | drop UndeadMiner (FighterDropsGlobalNPC) 1/8; vía FighterChestLoot | hecho |
| `ThornfistGauntlets` | Thornfist Gauntlets | ModItem | 17 | 13 |  | Green | 1 ThornChakram, 2 Vine @ Anvils | Receta; drop QueenBee (FighterDropsGlobalNPC) 1/3 | hecho |
| `TrainingGauntlet` | Training Gauntlet | ModItem | 34 | 18 |  | LightRed |  | vía EternalNPC; vía PromotionRewardPlayer | hecho |

## Armas -- Guardián (escudos) (13)

| Clase (código) | Nombre visible | Base | Daño | Uso | Defensa | Rareza | Receta | Cómo se obtiene | Estado |
|---|---|---|---|---|---|---|---|---|---|
| `CorruptShield` | Corrupt Shield | ShieldWeapon | 15 |  |  | Green |  | drop BrainofCthulhu (ShieldDropsGlobalNPC) 1/2; vía ShieldDropsGlobalNPC | hecho |
| `EmberShield` | Ember Shield | ShieldWeapon | 20 |  |  | Orange | 1 IronShield, 10 HellstoneBar @ Anvils | Receta | hecho |
| `EternalAegis` | Eternal Aegis | ShieldWeapon | 86 |  |  | Purple | 1 PlaguebringerWall, 1 LuminiteBarrier, 4 FragmentSolar, 4 FragmentVortex, 4 FragmentNebula, 4 FragmentStardust @ LunarCraftingStation | Receta | hecho |
| `GlacialShield` | Glacial Shield | ShieldWeapon | 17 |  |  | Blue | 1 EterniaIceBlade (grupo), 50 IceBlock @ Anvils | Receta; vía ShieldChestLoot | hecho |
| `HallowedBulwark` | Hallowed Bulwark | ShieldWeapon | 41 |  |  | Lime | 1 HolyShield, 1 Gungnir, 8 SoulofLight @ MythrilAnvil | Receta; drop SkeletronPrime (ShieldDropsGlobalNPC) 1/4 | hecho |
| `HolyShield` | Holy Shield | ShieldWeapon | 24 |  |  | Orange | 1 IronShield, 1 EterniaChestSpear (grupo), 6 EterniaGold (grupo), 10 FallenStar @ Anvils | Receta | hecho |
| `IronShield` | Iron Shield | ShieldWeapon | 12 |  |  | White | 1 WoodenShield, 10 IronBar (grupo) @ Anvils | Receta | hecho |
| `LuminiteBarrier` | Luminite Barrier | ShieldWeapon | 70 |  |  | Red | 1 NightfallBarrier, 1 DayBreak, 10 LunarBar @ LunarCraftingStation | Receta | hecho |
| `MythrilBulwark` | Mythril Bulwark | ShieldWeapon | 33 |  |  | LightRed | 1 EmberShield, 1 EterniaMythrilHalberd (grupo) @ MythrilAnvil | Receta | hecho |
| `NightfallBarrier` | Nightfall Barrier | ShieldWeapon | 48 |  |  | Yellow | 1 HallowedBulwark, 1 BrokenHeroSword, 6 HallowedBar @ MythrilAnvil | Receta; drop Mothron (ShieldDropsGlobalNPC) 1/4 | hecho |
| `PlaguebringerWall` | Plaguebringer Wall | ShieldWeapon | 57 |  |  | Cyan | 1 MythrilBulwark, 1 ChlorophytePartisan, 6 BeetleHusk @ MythrilAnvil | Receta; drop Plantera (ShieldDropsGlobalNPC) 1/3 | hecho |
| `TrainingShield` | Training Shield | ShieldWeapon | 30 |  |  | LightRed |  | vía EternalNPC; vía PromotionRewardPlayer | hecho |
| `WoodenShield` | Wooden Shield | ShieldWeapon | 9 |  |  | White | 25 Wood @ WorkBenches | Receta | hecho |

## Armas -- Mago (40)

| Clase (código) | Nombre visible | Base | Daño | Uso | Defensa | Rareza | Receta | Cómo se obtiene | Estado |
|---|---|---|---|---|---|---|---|---|---|
| `AbyssalCodex` | Abyssal Codex | CurseWeapon | 41 | 34 |  | Orange | 1 ForbiddenTome, 1 EterniaOldBook (grupo), 10 HellstoneBar @ Anvils | Receta | hecho |
| `ApprenticeWand` | Apprentice Wand | ModItem | 8 | 24 |  | White | 10 Wood @ WorkBenches | Receta; vía EternalNPC | hecho |
| `ArcaneSiphon` | Arcane Siphon | InfinityWeapon | 49 | 20 |  | LightRed | 1 WellspringTome, 1 CrystalStorm, 8 SoulofNight @ MythrilAnvil | Receta; vía GateArm | hecho |
| `BookOfCollapse` | Book of Collapse | CurseWeapon | 80 | 24 |  | Yellow | 1 TomeOfTheAbyss, 10 ChlorophyteBar, 8 SoulofFright @ MythrilAnvil | Receta | hecho |
| `BorealStaff` | Boreal Staff | ElementalStaff | 21 | 26 |  | Blue |  | vía ElementalChestLoot | hecho |
| `BoundlessOrb` | Boundless Orb | InfinityWeapon | 81 | 26 |  | Yellow | 1 ArcaneSiphon, 10 SpectreBar @ MythrilAnvil | Receta; vía GateArm | hecho |
| `CataclysmStaff` | Cataclysm Staff | ElementalStaff | 190 | 20 |  | Red |  | drop LunarTowerNebula (ElementalDropsGlobalNPC) 1/2 | hecho |
| `CodexOfTheInfinite` | Codex of the Infinite | InfinityWeapon | 71 | 22 |  | Red | 1 Loopstaff, 1 BoundlessOrb, 1 NebulaBlaze, 10 LunarBar @ LunarCraftingStation | Receta; vía GateArm | hecho |
| `CursedApprenticeTome` | Cursed Apprentice Tome | ModItem | 40 | 20 |  | LightRed |  | vía PromotionRewardPlayer | hecho |
| `CursedStaff` | Cursed Staff | CurseWeapon | 57 | 22 |  | LightRed | 1 VoidRod, 10 EterniaMythril (grupo), 10 SoulofNight @ MythrilAnvil | Receta | hecho |
| `DoomOrb` | Doom Orb | CurseWeapon | 32 | 30 |  | Yellow | 1 EclipseStaff, 10 ChlorophyteBar, 8 SoulofNight @ MythrilAnvil | Receta | hecho |
| `EclipseStaff` | Eclipse Staff | CurseWeapon | 8 | 9 |  | Green | 10 EterniaEvilBar (grupo) @ Anvils | Receta | hecho |
| `ElementalApprenticeStaff` | Elemental Apprentice Staff | ModItem | 66 | 20 |  | LightRed |  | vía PromotionRewardPlayer | hecho |
| `ElementalSageScepter` | Elemental Sage Scepter | ElementalStaff | 31 | 24 |  | LightRed |  | drop SkeletronHead (ElementalDropsGlobalNPC) 1/2 | hecho |
| `EmberSpark` | Ember Spark | ElementalStaff | 12 | 24 |  | White | 15 Torch, 10 Wood @ WorkBenches | Receta | hecho |
| `ForbiddenTome` | Forbidden Tome | CurseWeapon | 16 | 28 |  | Green | 1 InitiatesGrimoire, 1 EterniaEvilStaff (grupo), 6 EterniaEvilScale (grupo) @ Anvils | Receta | hecho |
| `GaleScepter` | Gale Scepter | ElementalStaff | 19 | 22 |  | Green | 25 Cloud, 10 Wood @ Anvils | Receta | hecho |
| `GlacialScepter` | Glacial Scepter | ElementalStaff | 82 | 24 |  | Lime | 1 IceRod, 8 EterniaAdamantite (grupo) @ MythrilAnvil | Receta | hecho |
| `GraniteCore` | Granite Core | ElementalStaff | 26 | 30 |  | Orange |  | drop GraniteGolem (ElementalDropsGlobalNPC) 1/12 | hecho |
| `GrimoireOfFiveElements` | Grimoire of the Four Elements | ElementalStaff | 95 | 22 |  | Cyan | 1 PhoenixStaff, 1 GlacialScepter, 1 StormOrb, 1 HurricaneStaff, 1 SeismicScepter @ MythrilAnvil | Receta | hecho |
| `GrimoireOfSin` | Grimoire of Sin | CurseWeapon | 51 | 20 |  | LightRed | 1 InitiatesGrimoire, 10 EterniaMythril (grupo), 6 SoulofNight @ MythrilAnvil | Receta | hecho |
| `HeartOfGaia` | Heart of Gaia | ElementalStaff | 156 | 18 |  | Purple | 1 GrimoireOfFiveElements, 1 NebulaArcanum, 15 LunarBar @ LunarCraftingStation | Receta | hecho |
| `HurricaneStaff` | Hurricane Staff | ElementalStaff | 73 | 20 |  | Yellow |  | drop PirateShip (ElementalDropsGlobalNPC) 1/3 | hecho |
| `InitiatesGrimoire` | Initiate's Grimoire | CurseWeapon | 10 | 22 |  | White | 15 Wood, 10 Cobweb @ WorkBenches | Receta | hecho |
| `Loopstaff` | Loopstaff | InfinityWeapon | 64 | 24 |  | Lime | 1 RecursionScepter, 10 ChlorophyteBar, 6 Ectoplasm @ MythrilAnvil | Receta; vía GateArm | hecho |
| `MagmaTome` | Magma Tome | ElementalStaff | 46 | 28 |  | Orange | 1 EmberSpark, 1 EterniaSparkWand (grupo), 12 HellstoneBar @ Anvils | Receta | hecho |
| `ManaSpark` | Mana Spark | InfinityWeapon | 10 | 20 |  | White | 10 Wood (grupo), 3 FallenStar @ WorkBenches | Receta; vía GateArm | hecho |
| `NecronomiconOfEternia` | Necronomicon of Eternia | CurseWeapon | 130 | 20 |  | Purple | 1 BookOfCollapse, 1 ScepterOfTheEnd, 1 NebulaArcanum, 12 LunarBar @ LunarCraftingStation | Receta | hecho |
| `NullsteelScepter` | Nullsteel Scepter | ModItem | 44 | 20 |  | Lime | 1 ReveniteScepter, 10 NullsteelBar @ MythrilAnvil | Receta | hecho |
| `PhoenixStaff` | Phoenix Staff | ElementalStaff | 75 | 22 |  | LightRed | 1 MagmaTome, 1 EterniaFireStaff (grupo), 6 EterniaMythril (grupo) @ MythrilAnvil | Receta | hecho |
| `RecursionScepter` | Recursion Scepter | InfinityWeapon | 56 | 22 |  | Pink | 1 StarlitWand, 1 RainbowRod, 6 HallowedBar @ MythrilAnvil | Receta; vía GateArm | hecho |
| `ReveniteScepter` | Revenite Scepter | ModItem | 17 | 21 |  | Green | 13 ReveniteBar @ Anvils | Receta | hecho |
| `ScepterOfTheEnd` | Scepter of the End | CurseWeapon | 105 | 22 |  | Red | 1 CursedStaff, 10 LunarBar, 6 FragmentNebula @ LunarCraftingStation | Receta | hecho |
| `SeismicScepter` | Seismic Scepter | ElementalStaff | 136 | 28 |  | Yellow |  | drop Golem (ElementalDropsGlobalNPC) 1/2 | hecho |
| `SparkRod` | Spark Rod | ElementalStaff | 14 | 18 |  | Blue |  | drop KingSlime (ElementalDropsGlobalNPC) 1/2 | hecho |
| `StarlitWand` | Starlit Wand | InfinityWeapon | 16 | 22 |  | Blue | 1 ManaSpark, 1 EterniaGemStaff (grupo), 6 FallenStar @ Anvils | Receta; vía GateArm | hecho |
| `StormOrb` | Storm Orb | ElementalStaff | 58 | 16 |  | Lime | 1 GaleScepter, 1 EterniaStormStaff (grupo), 6 EterniaAdamantite (grupo), 8 SoulofLight @ MythrilAnvil | Receta | hecho |
| `TomeOfTheAbyss` | Tome of the Abyss | CurseWeapon | 64 | 26 |  | Lime | 1 AbyssalCodex, 1 EterniaEvilBook (grupo), 8 EterniaAdamantite (grupo) @ MythrilAnvil | Receta | hecho |
| `VoidRod` | Void Rod | CurseWeapon | 20 | 24 |  | Blue | 8 EterniaEvilBar (grupo), 15 Cobweb @ Anvils | Receta | hecho |
| `WellspringTome` | Wellspring Tome | InfinityWeapon | 35 | 24 |  | Orange | 1 EterniaFineStaff (grupo), 8 HellstoneBar, 10 FallenStar @ Anvils | Receta; vía GateArm | hecho |

## Armas -- Ranger (64)

| Clase (código) | Nombre visible | Base | Daño | Uso | Defensa | Rareza | Receta | Cómo se obtiene | Estado |
|---|---|---|---|---|---|---|---|---|---|
| `AntimatterCannon` | Antimatter Cannon | EnergyWeapon | 254 | 13 |  | Red | 1 NovaCannon, 10 LunarBar, 12 FragmentVortex, 8 AncientBattery @ LunarCraftingStation | Receta | hecho |
| `ArcCannon` | Arc Cannon | EnergyWeapon | 69 | 14 |  | Lime | 1 TeslaCannon, 10 ChlorophyteBar, 8 PlasmaCore, 8 SoulofFright @ MythrilAnvil | Receta | hecho |
| `Autoloader` | Autoloader | GunnerGun | 12 | 40 |  | LightPurple | 1 Chatterbox, 1 Shotgun, 6 EterniaAdamantite (grupo), 8 SoulofLight @ MythrilAnvil | Receta | hecho |
| `BeamPistol` | Beam Pistol | EnergyWeapon | 52 | 12 |  | LightRed | 1 CoilPistol, 8 EterniaMythril (grupo), 4 PlasmaCore, 8 SoulofLight @ MythrilAnvil | Receta | hecho |
| `CelestialBeam` | Celestial Beam | EnergyWeapon | 94 | 6 |  | Red | 1 HyperBeam, 10 LunarBar, 14 FragmentNebula, 8 AncientBattery @ LunarCraftingStation | Receta | hecho |
| `CelestialHorizon` | Celestial Horizon | ArcherBow | 144 | 14 |  | Cyan | 1 MythrilPrecisionBow, 1 DaedalusStormbow, 5 FragmentSolar, 5 FragmentVortex, 5 FragmentNebula, 5 FragmentStardust @ LunarCraftingStation | Receta | hecho |
| `Chatterbox` | Chatterbox | GunnerGun | 9 | 45 |  | Green | 1 Boomstick, 8 EterniaGold (grupo), 1 IllegalGunParts @ Anvils | Receta | hecho |
| `ChlorophyteAutogun` | Chlorophyte Autogun | GunnerGun | 86 | 20 |  | Lime | 1 HellfireRepeater, 12 ChlorophyteBar @ MythrilAnvil | Receta | hecho |
| `ChlorophyteSniperBow` | Chlorophyte Sniper Bow | ArcherBow | 58 | 13 |  | Lime | 1 JungleStinger, 1 ChlorophyteShotbow @ MythrilAnvil | Receta | hecho |
| `CoilPistol` | Coil Pistol | PrototypeGun | 20 | 18 |  | Blue | 1 FlintlockPistol, 8 EnergeticFragment, 5 DamagedCircuit @ Anvils | Receta | hecho |
| `CorruptHunter` | Corrupt Hunter | ArcherBow | 15 | 18 |  | LightRed | 1 TrainingBow, 1 DemonBow, 8 ShadowScale @ Anvils | Receta; vía EterniaRecipeGroups | hecho |
| `CrimsonHunter` | Crimson Hunter | ArcherBow | 15 | 18 |  | LightRed | 1 TrainingBow, 1 TendonBow, 8 TissueSample @ Anvils | Receta; vía EterniaRecipeGroups | hecho |
| `DragonboneBow` | Dragonbone Bow | ArcherBow | 107 | 15 |  | Yellow |  | drop DukeFishron (ArcherObtentionGlobalNPC) 1/4 | hecho |
| `EclipseRecurve` | Eclipse Recurve | ArcherBow | 145 | 13 |  | Yellow |  | drop Mothron (ArcherObtentionGlobalNPC) 1/5 | hecho |
| `ElectromagneticRifle` | Electromagnetic Rifle | PrototypeGun | 38 | 26 |  | Green | 12 EnergeticFragment, 6 EnergyCrystal, 10 DamagedCircuit @ Anvils | Receta | hecho |
| `EternalHorizon` | Eternal Horizon | ArcherBow | 147 | 14 |  | Red | 1 CelestialHorizon, 1 Phantasm, 12 LunarBar, 8 FragmentStardust @ LunarCraftingStation | Receta | hecho |
| `EterniaReactorCannon` | Eternia Reactor Cannon | EnergyWeapon | 117 | 12 |  | Purple | 1 FusionRifle, 14 LunarBar, 16 FragmentStardust, 12 AncientBattery @ LunarCraftingStation | Receta; drop MoonLordCore (EnergyDropsGlobalNPC) 1/9 | hecho |
| `ExperimentalPhotonRifle` | Experimental Photon Rifle | PrototypeGun | 28 | 15 |  | LightRed | 1 SpaceGun, 8 EnergyCrystal, 5 PlasmaCore @ Anvils | Receta | hecho |
| `ExperimentalPlasmaShotgun` | Experimental Plasma Shotgun | PrototypeGun | 9 | 34 |  | Orange | 15 EnergeticFragment, 6 PlasmaCore, 10 EnergyCrystal @ Anvils | Receta | hecho |
| `FalconBow` | Falcon Bow | ArcherBow | 10 | 24 |  | Green | 1 HuntersBranch, 1 EterniaGoldBow (grupo), 5 EterniaEvilBar (grupo) @ Anvils | Receta | hecho |
| `Frostpiercer` | Frostpiercer | ArcherBow | 26 | 16 |  | Pink |  | drop IceMimic (ArcherObtentionGlobalNPC) 1/3 | hecho |
| `FrostSweeper` | Frost Sweeper | GunnerGun | 18 | 36 |  | Lime | 1 Autoloader, 8 HallowedBar, 8 SoulofMight, 30 IceBlock @ MythrilAnvil | Receta | hecho |
| `FusionRifle` | Fusion Rifle | EnergyWeapon | 60 | 11 |  | Yellow | 1 BeamPistol, 10 SpectreBar, 8 PlasmaCore, 5 AncientBattery @ MythrilAnvil | Receta | hecho |
| `HellfireRepeater` | Hellfire Repeater | GunnerGun | 58 | 26 |  | Orange | 1 EterniaOrbGun (grupo), 10 HellstoneBar @ Anvils | Receta | hecho |
| `HuntersBranch` | Hunter's Branch | ArcherBow | 5 | 23 |  | White | 12 Wood, 4 Gel @ WorkBenches | Receta | hecho |
| `HyperBeam` | Hyper Beam | EnergyWeapon | 34 | 7 |  | Yellow | 1 LaserRifle, 12 ChlorophyteBar, 12 PlasmaCore, 6 AncientBattery @ MythrilAnvil | Receta | hecho |
| `IonRifle` | Ion Rifle | EnergyWeapon | 55 | 12 |  | LightPurple | 1 ElectromagneticRifle, 10 HallowedBar, 5 PlasmaCore, 8 SoulofSight @ MythrilAnvil | Receta | hecho |
| `JungleStinger` | Jungle Stinger | ArcherBow | 7 | 22 |  | Orange | 8 Stinger, 6 JungleSpores, 3 Vine @ Anvils | Receta | hecho |
| `LaserRifle` | Laser Rifle | EnergyWeapon | 43 | 10 |  | LightRed | 8 EterniaMythril (grupo), 10 EnergyCrystal, 6 SoulofLight @ MythrilAnvil | Receta | hecho |
| `MoltenLongbow` | Molten Longbow | ArcherBow | 24 | 20 |  | Orange | 1 EterniaHunterBow (grupo), 1 MoltenFury @ Anvils | Receta | hecho |
| `MythrilPrecisionBow` | Mythril Precision Bow | ArcherBow | 25 | 16 |  | LightPurple | 1 FalconBow, 1 EterniaMythrilRepeater (grupo), 6 SoulofLight @ MythrilAnvil | Receta | hecho |
| `MythrilRipper` | Mythril Ripper | GunnerGun | 66 | 12 |  | LightPurple | 1 TwinDerringer, 1 PhoenixBlaster, 6 EterniaMythril (grupo), 6 SoulofLight @ MythrilAnvil | Receta | hecho |
| `NeutronLauncher` | Neutron Launcher | EnergyWeapon | 121 | 18 |  | Cyan | 1 PulseLauncher, 10 SpectreBar, 8 AncientBattery, 8 PlasmaCore @ MythrilAnvil | Receta | hecho |
| `NovaCannon` | Nova Cannon | EnergyWeapon | 81 | 16 |  | Yellow | 1 UnstablePlasmaCannon, 1 SuperStarCannon, 8 SpectreBar, 8 PlasmaCore, 6 AncientBattery @ MythrilAnvil | Receta | hecho |
| `NullsteelRepeater` | Nullsteel Repeater | ModItem | 46 | 18 |  | Lime | 1 ReveniteLongbow, 10 NullsteelBar @ MythrilAnvil | Receta | hecho |
| `PhotonBlaster` | Photon Blaster | EnergyWeapon | 54 | 11 |  | Lime | 1 ExperimentalPhotonRifle, 10 ChlorophyteBar, 6 PlasmaCore, 5 AncientBattery @ MythrilAnvil | Receta; drop MartianSaucerCore (EnergyDropsGlobalNPC) 1/4 | hecho |
| `PlasmaCarbine` | Plasma Carbine | EnergyWeapon | 30 | 7 |  | LightRed | 1 SparkCarbine, 8 EterniaMythril (grupo), 8 EnergyCrystal @ MythrilAnvil | Receta | hecho |
| `PlasmaShotgun` | Plasma Shotgun | EnergyWeapon | 21 | 26 |  | LightPurple | 1 ExperimentalPlasmaShotgun, 1 OnyxBlaster, 5 EterniaAdamantite (grupo), 4 PlasmaCore, 8 SoulofMight @ MythrilAnvil | Receta | hecho |
| `PulseAccelerator` | Pulse Accelerator | EnergyWeapon | 25 | 6 |  | Lime | 1 PulseSMG, 10 ChlorophyteBar, 10 EnergyCrystal, 6 SoulofFright @ MythrilAnvil | Receta | hecho |
| `PulseLauncher` | Pulse Launcher | PrototypeGun | 12 | 25 |  | Orange | 12 EnergeticFragment, 8 EnergyCrystal, 3 PlasmaCore @ Anvils | Receta | hecho |
| `PulseSMG` | Pulse SMG | EnergyWeapon | 26 | 6 |  | LightRed | 8 EterniaMythril (grupo), 14 EnergyCrystal @ MythrilAnvil | Receta | hecho |
| `QuantumRifle` | Quantum Rifle | EnergyWeapon | 49 | 12 |  | Yellow | 1 IonRifle, 12 ChlorophyteBar, 8 PlasmaCore, 4 AncientBattery @ MythrilAnvil | Receta | hecho |
| `RailgunMkII` | Railgun Mk II | EnergyWeapon | 130 | 30 |  | LightPurple | 1 RailgunPrototype, 10 EterniaAdamantite (grupo), 2 PlasmaCore, 3 AncientBattery @ MythrilAnvil | Receta | hecho |
| `RailgunPrototype` | Railgun Prototype | PrototypeGun | 78 | 36 |  | LightRed | 8 PlasmaCore, 12 EnergyCrystal, 12 DamagedCircuit @ Anvils | Receta | hecho |
| `RattlerSMG` | Rattler SMG | GunnerGun | 5 | 8 |  | Blue | 14 IronBar (grupo), 10 Gel @ Anvils | Receta | hecho |
| `ReveniteLongbow` | Revenite Longbow | ModItem | 19 | 22 |  | Green | 13 ReveniteBar @ Anvils | Receta | hecho |
| `ScrapPistol` | Scrap Pistol | GunnerGun | 9 | 13 |  | White | 8 IronBar (grupo), 5 Wood @ Anvils | Receta; vía ThrownScrap | hecho |
| `SingularityBarrage` | Singularity Barrage | GunnerGun | 43 | 4 |  | Red | 1 TwinVortexSMG, 14 LunarBar, 12 FragmentVortex @ LunarCraftingStation | Receta | hecho |
| `SingularityRifle` | Singularity Rifle | EnergyWeapon | 362 | 20 |  | Red | 1 QuantumRifle, 1 VortexBeater, 10 LunarBar, 10 AncientBattery @ LunarCraftingStation | Receta | hecho |
| `SparkCarbine` | Spark Carbine | PrototypeGun | 11 | 12 |  | Blue | 8 EnergeticFragment, 6 DamagedCircuit, 8 IronBar (grupo) @ Anvils | Receta | hecho |
| `SpectralShredder` | Spectral Shredder | GunnerGun | 145 | 24 |  | Yellow | 1 ChlorophyteAutogun, 10 SpectreBar @ MythrilAnvil | Receta; vía GhostGunner | hecho |
| `StellarRailgun` | Stellar Railgun | EnergyWeapon | 443 | 34 |  | Purple | 1 RailgunMkII, 14 LunarBar, 16 FragmentSolar, 12 AncientBattery @ LunarCraftingStation | Receta | hecho |
| `StormMinigun` | Storm Minigun | GunnerGun | 25 | 4 |  | Yellow |  | vía GunnerObtentionGlobalNPC | hecho |
| `Suppressor` | Suppressor | GunnerGun | 56 | 14 |  | Pink | 1 MythrilRipper, 8 HallowedBar, 8 SoulofNight @ MythrilAnvil | Receta | hecho |
| `TempleJudgement` | Temple Judgement | ArcherBow | 174 | 15 |  | Lime |  | drop Golem (ArcherObtentionGlobalNPC) 1/3 | hecho |
| `TeslaCannon` | Tesla Cannon | EnergyWeapon | 44 | 9 |  | LightPurple | 1 TeslaRepeater, 10 HallowedBar, 10 EnergyCrystal, 8 SoulofNight @ MythrilAnvil | Receta | hecho |
| `TeslaRepeater` | Tesla Repeater | PrototypeGun | 15 | 10 |  | Green | 12 EnergeticFragment, 8 DamagedCircuit, 4 EnergyCrystal @ Anvils | Receta | hecho |
| `TrainingBow` | Training Bow | ModItem | 9 | 27 |  | White | 10 Wood @ WorkBenches | Receta; vía EternalNPC | hecho |
| `TwinDerringer` | Twin Derringer | GunnerGun | 7 | 24 |  | Blue | 1 ScrapPistol, 1 FlintlockPistol, 6 EterniaSilver (grupo) @ Anvils | Receta | hecho |
| `TwinVortexSMG` | Twin Vortex SMG | GunnerGun | 13 | 10 |  | Pink | 1 RattlerSMG, 1 Minishark, 8 HallowedBar, 8 SoulofSight @ MythrilAnvil | Receta | hecho |
| `UnstablePlasmaCannon` | Unstable Plasma Cannon | PrototypeGun | 68 | 32 |  | LightRed | 12 EnergyCrystal, 6 PlasmaCore, 10 DamagedCircuit @ Anvils | Receta | hecho |
| `VortexRipper` | Vortex Ripper | GunnerGun | 180 | 18 |  | Cyan | 1 SpectralShredder, 1 VortexBeater @ LunarCraftingStation | Receta | hecho |
| `WindWhisper` | Wind Whisper | ArcherBow | 9 | 20 |  | Green |  | vía ArcherChestLoot | hecho |
| `WoodlandLongbow` | Woodland Longbow | ArcherBow | 9 | 24 |  | Blue |  | vía ArcherObtentionGlobalNPC | hecho |

## Armas -- Invocador (49)

| Clase (código) | Nombre visible | Base | Daño | Uso | Defensa | Rareza | Receta | Cómo se obtiene | Estado |
|---|---|---|---|---|---|---|---|---|---|
| `AlphasLash` | Alpha's Lash | SummonerWhip | 110 | 20 |  | Red | 1 SavageLash, 10 LunarBar, 6 FragmentSolar @ LunarCraftingStation | Receta | hecho |
| `ArcaneGrimoire` | Arcane Grimoire | SpecializedGrimoire | 24 |  |  | Green | 1 GrimoireOfDeath, 8 FallenStar @ WorkBenches | Receta | hecho |
| `BeastcallerWhip` | Beastcaller Whip | SummonerWhip | 32 | 26 |  | LightPurple | 1 LeatherLash, 1 BoneWhip, 8 EterniaMythril (grupo) @ MythrilAnvil | Receta; vía TamingRules | hecho |
| `BeginnerNecromancyBook` | Beginner Necromancy Book | ModItem | 26 | 30 |  | LightRed |  | vía PromotionRewardPlayer | hecho |
| `BloodfangWhip` | Bloodfang Whip | SummonerWhip | 25 | 25 |  | LightRed | 1 LeatherLash, 8 EterniaEvilBar (grupo), 6 EterniaEvilScale (grupo) @ Anvils | Receta | hecho |
| `BoarhideTotem` | Boarhide Totem | BeastStaff | 12 | 34 |  | Blue |  |  | hecho |
| `CircuitLash` | Circuit Lash | SummonerWhip | 37 | 26 |  | LightPurple | 8 EterniaMythril (grupo), 10 DamagedCircuit @ MythrilAnvil | Receta | hecho |
| `CommanderGrimoire` | Commander's Grimoire | SpecializedGrimoire | 26 |  |  | Green | 1 GrimoireOfDeath, 5 Feather @ WorkBenches | Receta | hecho |
| `ConstructCore` | Construct Core | LegionStaff | 27 | 32 |  | LightRed | 1 SpiritBanner, 1 WispLantern, 1 ImpStaff @ Anvils | Receta | hecho |
| `DeadKingGrimoire` | Dead King's Grimoire | SpecializedGrimoire | 60 |  |  | Yellow | 1 TitanGrimoire, 10 HallowedBar, 8 SoulofFright, 8 SoulofMight, 8 SoulofSight @ MythrilAnvil | Receta | hecho |
| `FeralLash` | Feral Lash | SummonerWhip | 45 | 24 |  | Pink | 1 BloodfangWhip, 1 SwordWhip, 8 SoulofMight @ MythrilAnvil | Receta | hecho |
| `FusionLash` | Fusion Lash | SummonerWhip | 38 | 26 |  | LightPurple | 1 MoltenLash, 6 EterniaMythril (grupo), 6 SoulofLight @ MythrilAnvil | Receta | hecho |
| `FusionMatrix` | Fusion Matrix | LegionStaff | 48 | 32 |  | LightPurple | 1 ConstructCore, 1 SpiritBanner, 1 SpiderStaff, 6 EterniaMythril (grupo), 6 SoulofLight @ MythrilAnvil | Receta | hecho |
| `GrimoireOfDeath` | Grimoire of Death | SpecializedGrimoire | 26 |  |  | LightRed | 1 Book, 15 Bone @ WorkBenches | Receta | hecho |
| `LeatherLash` | Leather Lash | SummonerWhip | 15 | 28 |  | Blue | 1 TrainingWhip, 6 Leather, 6 IronBar (grupo) @ Anvils | Receta | hecho |
| `LegionLash` | Legion Lash | SummonerWhip | 100 | 20 |  | Red | 1 FusionLash, 10 LunarBar, 6 FragmentNebula @ LunarCraftingStation | Receta | hecho |
| `LichGrimoire` | Lich Grimoire | SpecializedGrimoire | 50 |  |  | LightRed | 1 GrimoireOfDeath, 8 EterniaMythril (grupo), 10 SoulofNight @ MythrilAnvil | Receta | hecho |
| `MissileDroneKit` | Missile Drone Kit | DroneKit | 510 | 30 |  | Lime | 1 PlasmaDroneKit, 2 DroneChassis, 1 ServoCore, 2 CommandChip, 10 AncientBattery, 8 ChlorophyteBar, 6 Ectoplasm @ MythrilAnvil | Receta | hecho |
| `MoltenLash` | Molten Lash | SummonerWhip | 40 | 24 |  | LightRed | 1 LeatherLash, 10 HellstoneBar @ Anvils | Receta | hecho |
| `NullsteelLash` | Nullsteel Lash | ModItem | 40 | 20 |  | Lime | 1 ReveniteLash, 10 NullsteelBar @ MythrilAnvil | Receta | hecho |
| `OmegaDroneKit` | Omega Drone Kit | DroneKit | 282 | 30 |  | Red | 1 MissileDroneKit, 1 DroneChassis, 1 ServoCore, 1 CommandChip, 8 AncientBattery, 10 LunarBar @ LunarCraftingStation | Receta | hecho |
| `OmegaLash` | Omega Lash | SummonerWhip | 108 | 20 |  | Red | 1 CircuitLash, 10 LunarBar, 8 AncientBattery @ LunarCraftingStation | Receta | hecho |
| `PhantomReliquary` | Phantom Reliquary | LegionStaff | 114 | 30 |  | Yellow | 1 SentinelBeacon, 1 FusionMatrix, 10 SpectreBar @ MythrilAnvil | Receta | hecho |
| `PlagueGrimoire` | Plague Grimoire | SpecializedGrimoire | 50 |  |  | LightRed | 1 WarGrimoire, 8 EterniaMythril (grupo), 8 CursedFlame @ MythrilAnvil (+1 receta(s) más) | Receta | hecho |
| `PlasmaDroneKit` | Plasma Drone Kit | DroneKit | 63 | 30 |  | LightPurple | 1 TeslaDroneKit, 1 DroneChassis, 1 ServoCore, 1 CommandChip, 4 PlasmaCore, 8 EterniaMythril (grupo) @ MythrilAnvil | Receta | hecho |
| `RailDroneKit` | Rail Drone Kit | DroneKit | 125 | 30 |  | Pink | 1 RepeaterDroneKit, 2 DroneChassis, 1 ServoCore, 1 CommandChip, 6 AncientBattery, 8 HallowedBar @ MythrilAnvil | Receta | hecho |
| `RaptorTalon` | Raptor Talon | BeastStaff | 18 | 30 |  | Orange |  |  | hecho |
| `RepeaterDroneKit` | Repeater Drone Kit | DroneKit | 20 | 30 |  | Green | 1 ScoutDroneKit, 1 Minishark, 1 DroneChassis, 1 ServoCore, 1 CommandChip @ Anvils | Receta | hecho |
| `ReveniteLash` | Revenite Lash | ModItem | 16 | 22 |  | Green | 13 ReveniteBar @ Anvils | Receta | hecho |
| `SabertoothFang` | Sabertooth Fang | BeastStaff | 48 | 30 |  | Lime |  |  | hecho |
| `SacrificeGrimoire` | Grimoire of Sacrifice | SpecializedGrimoire | 24 |  |  | Green | 1 GrimoireOfDeath, 1 LifeCrystal @ WorkBenches | Receta | hecho |
| `SavageLash` | Savage Lash | SummonerWhip | 80 | 22 |  | Lime | 1 FeralLash, 12 ChlorophyteBar, 6 Ectoplasm @ MythrilAnvil | Receta | hecho |
| `ScoutDroneKit` | Scout Drone Kit | DroneKit | 18 | 30 |  | Blue | 1 DroneChassis, 1 ServoCore, 1 CommandChip @ Anvils | Receta | hecho |
| `SentinelBeacon` | Sentinel Beacon | LegionStaff | 53 | 30 |  | Pink | 1 FusionMatrix, 1 ConstructCore, 1 OpticStaff @ MythrilAnvil | Receta | hecho |
| `SingularityCore` | Singularity Core | LegionStaff | 138 | 32 |  | Red | 1 PhantomReliquary, 1 SentinelBeacon, 1 StardustCellStaff, 12 LunarBar @ LunarCraftingStation | Receta | hecho |
| `SpiritBanner` | Spirit Banner | LegionStaff | 10 | 32 |  | Blue | 2 WispLantern, 15 Bone @ Anvils | Receta | hecho |
| `SwarmGrimoire` | Swarm Grimoire | SpecializedGrimoire | 46 |  |  | LightRed | 1 SacrificeGrimoire, 8 EterniaMythril (grupo), 10 SoulofLight @ MythrilAnvil | Receta | hecho |
| `TamerWhistle` | Tamer's Whistle | ModItem |  | 30 |  | Blue | 8 Wood (grupo) @ WorkBenches | Receta; vía BeastTamingPlayer | hecho |
| `TeslaDroneKit` | Tesla Drone Kit | DroneKit | 39 | 30 |  | Orange | 1 ScoutDroneKit, 1 DroneChassis, 1 ServoCore, 1 CommandChip, 4 PlasmaCore @ Anvils | Receta | hecho |
| `ThornLash` | Thorn Lash | SummonerWhip | 23 | 26 |  | Orange | 1 ThornWhip, 4 Vine @ Anvils | Receta | hecho |
| `TitanGrimoire` | Titan Grimoire | SpecializedGrimoire | 56 |  |  | LightRed | 1 CommanderGrimoire, 8 EterniaAdamantite (grupo), 10 SoulofMight @ MythrilAnvil | Receta | hecho |
| `TrainingWhip` | Training Whip | ModItem | 8 | 28 |  | White | 10 Wood @ WorkBenches | Receta; vía EternalNPC | hecho |
| `UrsineTotem` | Ursine Totem | BeastStaff | 38 | 34 |  | Pink |  |  | hecho |
| `VoidGrimoire` | Void Grimoire | SpecializedGrimoire | 54 |  |  | Lime | 1 ArcaneGrimoire, 8 EterniaAdamantite (grupo), 10 SoulofFright @ MythrilAnvil | Receta | hecho |
| `WarGrimoire` | War Grimoire | SpecializedGrimoire | 26 |  |  | Green | 1 GrimoireOfDeath, 8 RottenChunk @ WorkBenches (+1 receta(s) más) | Receta | hecho |
| `WildmendLash` | Wildmend Lash | SummonerWhip | 66 | 24 |  | Lime | 1 BeastcallerWhip, 14 ChlorophyteBar, 2 LifeFruit, 4 Ectoplasm @ MythrilAnvil | Receta; vía TamingRules | hecho |
| `WispLantern` | Wisp Lantern | LegionStaff | 5 | 30 |  | White | 12 Wood, 6 Torch @ WorkBenches | Receta | hecho |
| `WolfFangTotem` | Wolf Fang Totem | BeastStaff | 28 | 32 |  | LightPurple |  |  | hecho |
| `Wyrmcaller` | Wyrmcaller | BeastStaff | 62 | 32 |  | Red |  |  | hecho |

## Armas de promoción (la que da cada subclase) (13)

| Clase (código) | Nombre visible | Base | Daño | Uso | Defensa | Rareza | Receta | Cómo se obtiene | Estado |
|---|---|---|---|---|---|---|---|---|---|
| `ArcaneFocus` | Arcane Focus | SubclassLockedItem | 30 | 22 |  | LightRed |  | vía PromotionRewardPlayer | hecho |
| `BeastWhip` | Beast Whip | SubclassLockedItem | 30 | 26 |  | LightRed |  | vía PromotionRewardPlayer; vía TamingRules | hecho |
| `BloodletterBlade` | Bloodletter Blade | SubclassLockedItem | 30 | 24 |  | LightRed |  | vía PromotionRewardPlayer | hecho |
| `EnergySidearm` | Energy Sidearm | SubclassLockedItem | 32 | 20 |  | LightRed |  | vía PromotionRewardPlayer | hecho |
| `FusionWhip` | Fusion Whip | SubclassLockedItem | 26 | 20 |  | LightRed |  | vía PromotionRewardPlayer | hecho |
| `ImpactMace` | Impact Mace | SubclassLockedItem | 50 | 28 |  | LightRed |  | vía PromotionRewardPlayer | hecho |
| `InfinityTome` | Infinity Tome | SubclassLockedItem | 38 | 18 |  | LightRed |  | vía PromotionRewardPlayer; vía GateArm | hecho |
| `Longbow` | Longbow | SubclassLockedItem | 36 | 26 |  | LightRed |  | vía PromotionRewardPlayer | hecho |
| `PracticeYoyo` | Practice Yoyo | SubclassLockedItem | 34 | 24 |  | LightRed |  | vía PromotionRewardPlayer | hecho |
| `RageCleaver` | Rage Cleaver | SubclassLockedItem | 58 | 30 |  | LightRed |  | vía PromotionRewardPlayer | hecho |
| `ResonantCrossbow` | Resonant Crossbow | SubclassLockedItem | 34 | 24 |  | LightRed |  | vía PromotionRewardPlayer | hecho |
| `TechWhip` | Tech Whip | SubclassLockedItem | 32 | 24 |  | LightRed |  | vía PromotionRewardPlayer | hecho |
| `TrainingPistol` | Training Pistol | SubclassLockedItem | 38 | 18 |  | LightRed |  | vía EternalNPC; vía PromotionRewardPlayer | hecho |

## Armas de jefe (2)

| Clase (código) | Nombre visible | Base | Daño | Uso | Defensa | Rareza | Receta | Cómo se obtiene | Estado |
|---|---|---|---|---|---|---|---|---|---|
| `SoulforgedGreatsaber` | Soulforged Greatsaber | ModItem | 70 | 20 |  | Lime | 1 SoulforgedSabre, 8 RefinedPrototypeCore @ MythrilAnvil | Receta; vía Prototype02 | hecho |
| `SoulforgedSabre` | Soulforged Sabre | ModItem | 30 | 20 |  | LightRed | 10 PrototypeCore @ Anvils | Receta; vía Prototype01 | hecho |

## Armaduras (una fila por pieza) (144)

| Clase (código) | Nombre visible | Base | Daño | Uso | Defensa | Rareza | Receta | Cómo se obtiene | Estado |
|---|---|---|---|---|---|---|---|---|---|
| `AegisBulwarkChest` | Aegis Bulwark Plate | WarriorArmor |  |  | 24 | Lime | 1 WardplateChest, 13 HallowedBar, 10 SoulofMight @ MythrilAnvil | Receta | hecho |
| `AegisBulwarkGreaves` | Aegis Bulwark Greaves | WarriorArmor |  |  | 18 | Lime | 1 WardplateGreaves, 10 HallowedBar, 8 SoulofMight @ MythrilAnvil | Receta | hecho |
| `AegisBulwarkHelm` | Aegis Bulwark Helm | WarriorArmor |  |  | 18 | Lime | 1 WardplateHelm, 8 HallowedBar, 8 SoulofMight @ MythrilAnvil | Receta | hecho |
| `AetheriumChest` | Aetherium Mail | SoulMetalArmor |  |  | 18 | Pink | 1 WraithiteChest, 14 AetheriumBar @ MythrilAnvil | Receta | hecho |
| `AetheriumGreaves` | Aetherium Greaves | SoulMetalArmor |  |  | 14 | Pink | 1 WraithiteGreaves, 11 AetheriumBar @ MythrilAnvil | Receta | hecho |
| `AetheriumHelm` | Aetherium Helm | SoulMetalArmor |  |  | 14 | Pink | 1 WraithiteHelm, 8 AetheriumBar @ MythrilAnvil | Receta | hecho |
| `AlphahideChest` | Alphahide Mantle | SummonerArmor |  |  | 14 | Yellow | 1 WildstalkerCoat, 11 ChlorophyteBar, 3 ManticoreSpine @ MythrilAnvil | Receta | hecho |
| `AlphahideGreaves` | Alphahide Greaves | SummonerArmor |  |  | 10 | Yellow | 1 WildstalkerBoots, 8 ChlorophyteBar, 2 ManticoreSpine @ MythrilAnvil | Receta | hecho |
| `AlphahideHood` | Alphahide Hood | SummonerArmor |  |  | 10 | Yellow | 1 WildstalkerHood, 7 ChlorophyteBar, 2 ManticoreSpine @ MythrilAnvil | Receta | hecho |
| `AnimiteChest` | Animite Mail | SoulMetalArmor |  |  | 6 | Blue | 1 SoulstoneChest, 11 AnimiteBar @ Anvils | Receta | hecho |
| `AnimiteGreaves` | Animite Greaves | SoulMetalArmor |  |  | 5 | Blue | 1 SoulstoneGreaves, 9 AnimiteBar @ Anvils | Receta | hecho |
| `AnimiteHelm` | Animite Helm | SoulMetalArmor |  |  | 5 | Blue | 1 SoulstoneHelm, 7 AnimiteBar @ Anvils | Receta | hecho |
| `AscendantCrown` | Ascendant Crown | SummonerArmor |  |  | 11 | Cyan | 1 LegionRegaliaHood, 4 BeetleHusk, 6 NullsteelBar, 6 SoulofSight @ MythrilAnvil | Receta | hecho |
| `AscendantLeggings` | Ascendant Leggings | SummonerArmor |  |  | 11 | Cyan | 1 LegionRegaliaLeggings, 4 BeetleHusk, 7 NullsteelBar, 6 SoulofSight @ MythrilAnvil | Receta | hecho |
| `AscendantRobe` | Ascendant Robe | SummonerArmor |  |  | 15 | Cyan | 1 LegionRegaliaChest, 6 BeetleHusk, 8 NullsteelBar, 8 SoulofSight @ MythrilAnvil | Receta | hecho |
| `AttunerLeggings` | Attuner's Leggings | MageArmor |  |  | 8 | Pink | 1 EmberweaveLeggings, 8 EterniaAdamantite (grupo), 6 SoulofLight @ MythrilAnvil | Receta | hecho |
| `AttunerMantle` | Attuner's Mantle | MageArmor |  |  | 11 | Pink | 1 EmberweaveRobe, 10 EterniaAdamantite (grupo), 8 SoulofLight @ MythrilAnvil | Receta | hecho |
| `AttunerWrap` | Attuner's Wrap | MageArmor |  |  | 8 | Pink | 1 EmberweaveHood, 7 EterniaAdamantite (grupo), 6 SoulofLight @ MythrilAnvil | Receta | hecho |
| `BlightweaveHood` | Blightweave Hood | MageArmor |  |  | 9 | Yellow | 1 HexbinderHat, 8 SpectreBar, 10 SoulofNight @ MythrilAnvil | Receta | hecho |
| `BlightweaveLeggings` | Blightweave Leggings | MageArmor |  |  | 9 | Yellow | 1 HexbinderLeggings, 10 SpectreBar, 10 SoulofNight @ MythrilAnvil | Receta | hecho |
| `BlightweaveRobe` | Blightweave Robe | MageArmor |  |  | 12 | Yellow | 1 HexbinderRobe, 13 SpectreBar, 12 SoulofNight @ MythrilAnvil | Receta | hecho |
| `BoundlessCrown` | Boundless Crown | MageArmor |  |  | 13 | Cyan | 1 EverflowCrown, 6 SpectreBar, 6 NullsteelBar, 6 SoulofMight @ MythrilAnvil | Receta | hecho |
| `BoundlessLeggings` | Boundless Leggings | MageArmor |  |  | 13 | Cyan | 1 EverflowLeggings, 6 SpectreBar, 7 NullsteelBar, 6 SoulofMight @ MythrilAnvil | Receta | hecho |
| `BoundlessRobe` | Boundless Robe | MageArmor |  |  | 17 | Cyan | 1 EverflowRobe, 8 SpectreBar, 8 NullsteelBar, 8 SoulofMight @ MythrilAnvil | Receta | hecho |
| `CarnifexGreaves` | Carnifex Greaves | WarriorArmor |  |  | 21 | Cyan | 1 GorewroughtGreaves, 4 BeetleHusk, 7 NullsteelBar, 6 SoulofFright @ MythrilAnvil | Receta | hecho |
| `CarnifexHood` | Carnifex Hood | WarriorArmor |  |  | 22 | Cyan | 1 GorewroughtHelm, 4 BeetleHusk, 6 NullsteelBar, 6 SoulofFright @ MythrilAnvil | Receta | hecho |
| `CarnifexPlate` | Carnifex Plate | WarriorArmor |  |  | 29 | Cyan | 1 GorewroughtChest, 6 BeetleHusk, 8 NullsteelBar, 8 SoulofFright @ MythrilAnvil | Receta | hecho |
| `CoilwrightBoots` | Coilwright Boots | RangerArmor |  |  | 8 | Pink | 1 HuntersGarbLeggings, 8 EterniaAdamantite (grupo), 5 EnergyCrystal, 6 SoulofLight @ MythrilAnvil | Receta | hecho |
| `CoilwrightGoggles` | Coilwright Goggles | RangerArmor |  |  | 8 | Pink | 1 HuntersGarbHood, 7 EterniaAdamantite (grupo), 4 EnergyCrystal, 6 SoulofLight @ MythrilAnvil | Receta | hecho |
| `CoilwrightHarness` | Coilwright Harness | RangerArmor |  |  | 11 | Pink | 1 HuntersGarbChest, 10 EterniaAdamantite (grupo), 6 EnergyCrystal, 8 SoulofLight @ MythrilAnvil | Receta | hecho |
| `DreadnoughtChassis` | Dreadnought Chassis | SummonerArmor |  |  | 15 | Cyan | 1 ExoframeChest, 6 BeetleHusk, 8 NullsteelBar, 8 SoulofFright @ MythrilAnvil | Receta | hecho |
| `DreadnoughtGreaves` | Dreadnought Greaves | SummonerArmor |  |  | 11 | Cyan | 1 ExoframeGreaves, 4 BeetleHusk, 6 NullsteelBar, 6 SoulofFright @ MythrilAnvil | Receta | hecho |
| `DreadnoughtHelm` | Dreadnought Helm | SummonerArmor |  |  | 11 | Cyan | 1 ExoframeHelm, 4 BeetleHusk, 6 NullsteelBar, 6 SoulofFright @ MythrilAnvil | Receta | hecho |
| `DuelistBoots` | Duelist's Boots | RangerArmor |  |  | 8 | Pink | 1 HuntersGarbLeggings, 8 EterniaAdamantite (grupo), 6 SoulofLight @ MythrilAnvil | Receta | hecho |
| `DuelistCoat` | Duelist's Coat | RangerArmor |  |  | 11 | Pink | 1 HuntersGarbChest, 10 EterniaAdamantite (grupo), 8 SoulofLight @ MythrilAnvil | Receta | hecho |
| `DuelistTricorne` | Duelist's Tricorne | RangerArmor |  |  | 8 | Pink | 1 HuntersGarbHood, 7 EterniaAdamantite (grupo), 6 SoulofLight @ MythrilAnvil | Receta | hecho |
| `EmberweaveHood` | Emberweave Hood | MageArmor |  |  | 4 | Orange | 10 JungleSpores, 6 Stinger @ Anvils | Receta | hecho |
| `EmberweaveLeggings` | Emberweave Leggings | MageArmor |  |  | 4 | Orange | 12 JungleSpores, 4 Stinger @ Anvils | Receta | hecho |
| `EmberweaveRobe` | Emberweave Robe | MageArmor |  |  | 6 | Orange | 14 JungleSpores, 4 Vine @ Anvils | Receta | hecho |
| `EverflowCrown` | Everflow Crown | MageArmor |  |  | 10 | LightPurple | 1 ManaweaveHat, 8 HallowedBar, 8 SoulofLight @ MythrilAnvil | Receta | hecho |
| `EverflowLeggings` | Everflow Leggings | MageArmor |  |  | 10 | LightPurple | 1 ManaweaveLeggings, 10 HallowedBar, 8 SoulofLight @ MythrilAnvil | Receta | hecho |
| `EverflowRobe` | Everflow Robe | MageArmor |  |  | 13 | LightPurple | 1 ManaweaveRobe, 13 HallowedBar, 10 SoulofLight @ MythrilAnvil | Receta | hecho |
| `ExoframeChest` | Engineer's Exoframe | SummonerArmor |  |  | 14 | Yellow | 1 SalvagerRig, 11 ChlorophyteBar, 5 DroneChassis, 5 ServoCore @ MythrilAnvil | Receta | hecho |
| `ExoframeGreaves` | Exoframe Greaves | SummonerArmor |  |  | 10 | Yellow | 1 SalvagerBoots, 8 ChlorophyteBar, 4 ServoCore, 4 CommandChip @ MythrilAnvil | Receta | hecho |
| `ExoframeHelm` | Exoframe Visor | SummonerArmor |  |  | 10 | Yellow | 1 SalvagerMask, 7 ChlorophyteBar, 3 DroneChassis, 3 CommandChip @ MythrilAnvil | Receta | hecho |
| `FusionExoGreaves` | Fusion Exo Greaves | RangerArmor |  |  | 13 | Cyan | 1 ReactorSuitGreaves, 7 ShroomiteBar, 7 NullsteelBar, 5 PlasmaCore @ MythrilAnvil | Receta | hecho |
| `FusionExoHelm` | Fusion Exo Helm | RangerArmor |  |  | 13 | Cyan | 1 ReactorSuitHelm, 6 ShroomiteBar, 6 NullsteelBar, 4 PlasmaCore @ MythrilAnvil | Receta | hecho |
| `FusionExoPlate` | Fusion Exo Plate | RangerArmor |  |  | 17 | Cyan | 1 ReactorSuitChest, 8 ShroomiteBar, 8 NullsteelBar, 6 PlasmaCore @ MythrilAnvil | Receta | hecho |
| `GorewroughtChest` | Gorewrought Chestplate | WarriorArmor |  |  | 21 | Lime | 1 HemocarnageChest, 13 HallowedBar, 10 SoulofFright @ MythrilAnvil | Receta | hecho |
| `GorewroughtGreaves` | Gorewrought Greaves | WarriorArmor |  |  | 16 | Lime | 1 HemocarnageGreaves, 10 HallowedBar, 8 SoulofFright @ MythrilAnvil | Receta | hecho |
| `GorewroughtHelm` | Gorewrought Helm | WarriorArmor |  |  | 16 | Lime | 1 HemocarnageHelm, 8 HallowedBar, 8 SoulofFright @ MythrilAnvil | Receta | hecho |
| `GunslingerRigChest` | Gunslinger's Rig | RangerArmor |  |  | 15 | Lime | 1 DuelistCoat, 13 ChlorophyteBar, 10 SoulofMight @ MythrilAnvil | Receta | hecho |
| `GunslingerRigGreaves` | Gunslinger's Greaves | RangerArmor |  |  | 12 | Lime | 1 DuelistBoots, 10 ChlorophyteBar, 8 SoulofMight @ MythrilAnvil | Receta | hecho |
| `GunslingerRigHelm` | Gunslinger's Hat | RangerArmor |  |  | 12 | Lime | 1 DuelistTricorne, 8 ChlorophyteBar, 8 SoulofMight @ MythrilAnvil | Receta | hecho |
| `HawkeyeGarbChest` | Hawkeye Garb | RangerArmor |  |  | 15 | Lime | 1 StalkerJerkin, 13 ChlorophyteBar, 10 SoulofSight @ MythrilAnvil | Receta | hecho |
| `HawkeyeGarbHood` | Hawkeye Hood | RangerArmor |  |  | 12 | Lime | 1 StalkerCap, 8 ChlorophyteBar, 8 SoulofSight @ MythrilAnvil | Receta | hecho |
| `HawkeyeGarbLeggings` | Hawkeye Leggings | RangerArmor |  |  | 12 | Lime | 1 StalkerLeggings, 10 ChlorophyteBar, 8 SoulofSight @ MythrilAnvil | Receta | hecho |
| `HemocarnageChest` | Hemocarnage Chestplate | WarriorArmor |  |  | 17 | LightPurple | 1 SteelboundChest, 13 EterniaAdamantite (grupo), 8 SoulofNight @ MythrilAnvil | Receta | hecho |
| `HemocarnageGreaves` | Hemocarnage Greaves | WarriorArmor |  |  | 13 | LightPurple | 1 SteelboundGreaves, 10 EterniaAdamantite (grupo), 6 SoulofNight @ MythrilAnvil | Receta | hecho |
| `HemocarnageHelm` | Hemocarnage Helm | WarriorArmor |  |  | 13 | LightPurple | 1 SteelboundHelm, 8 EterniaAdamantite (grupo), 6 SoulofNight @ MythrilAnvil | Receta | hecho |
| `HeraldBoots` | Herald Boots | SummonerArmor |  |  | 7 | Pink | 1 PackmasterLeggings, 8 EterniaAdamantite (grupo), 10 Silk, 6 SoulofLight @ MythrilAnvil | Receta | hecho |
| `HeraldCap` | Herald Cap | SummonerArmor |  |  | 6 | Pink | 1 PackmasterHood, 7 EterniaAdamantite (grupo), 8 Silk, 6 SoulofLight @ MythrilAnvil | Receta | hecho |
| `HeraldMantle` | Herald Mantle | SummonerArmor |  |  | 9 | Pink | 1 PackmasterChest, 10 EterniaAdamantite (grupo), 12 Silk, 8 SoulofLight @ MythrilAnvil | Receta | hecho |
| `HexbinderHat` | Hexbinder Hat | MageArmor |  |  | 8 | Pink | 1 RitualistHood, 7 EterniaAdamantite (grupo), 6 SoulofNight @ MythrilAnvil | Receta | hecho |
| `HexbinderLeggings` | Hexbinder Leggings | MageArmor |  |  | 8 | Pink | 1 RitualistLeggings, 8 EterniaAdamantite (grupo), 6 SoulofNight @ MythrilAnvil | Receta | hecho |
| `HexbinderRobe` | Hexbinder Robe | MageArmor |  |  | 11 | Pink | 1 RitualistRobe, 10 EterniaAdamantite (grupo), 8 SoulofNight @ MythrilAnvil | Receta | hecho |
| `HuntersGarbChest` | Hunter's Garb | RangerArmor |  |  | 7 | Orange | 40 Bone, 35 Cobweb @ Anvils | Receta | hecho |
| `HuntersGarbHood` | Hunter's Hood | RangerArmor |  |  | 5 | Orange | 30 Bone, 25 Cobweb @ Anvils | Receta | hecho |
| `HuntersGarbLeggings` | Hunter's Leggings | RangerArmor |  |  | 5 | Orange | 35 Bone, 30 Cobweb @ Anvils | Receta | hecho |
| `IronchainChest` | Ironchain Chestplate | WarriorArmor |  |  | 21 | Lime | 1 IronknuckleChest, 13 HallowedBar, 10 SoulofMight @ MythrilAnvil | Receta | hecho |
| `IronchainGreaves` | Ironchain Greaves | WarriorArmor |  |  | 16 | Lime | 1 IronknuckleGreaves, 10 HallowedBar, 8 SoulofMight @ MythrilAnvil | Receta | hecho |
| `IronchainHelm` | Ironchain Helm | WarriorArmor |  |  | 16 | Lime | 1 IronknuckleHelm, 8 HallowedBar, 8 SoulofMight @ MythrilAnvil | Receta | hecho |
| `IronknuckleChest` | Ironknuckle Chest | WarriorArmor |  |  | 16 | LightPurple | 1 SteelboundChest, 13 EterniaAdamantite (grupo), 8 SoulofNight @ MythrilAnvil | Receta | hecho |
| `IronknuckleGreaves` | Ironknuckle Greaves | WarriorArmor |  |  | 12 | LightPurple | 1 SteelboundGreaves, 10 EterniaAdamantite (grupo), 6 SoulofNight @ MythrilAnvil | Receta | hecho |
| `IronknuckleHelm` | Ironknuckle Helm | WarriorArmor |  |  | 12 | LightPurple | 1 SteelboundHelm, 8 EterniaAdamantite (grupo), 6 SoulofNight @ MythrilAnvil | Receta | hecho |
| `LegionRegaliaChest` | Legion Regalia | SummonerArmor |  |  | 14 | Yellow | 1 HeraldMantle, 11 ChlorophyteBar, 12 SoulofLight @ MythrilAnvil | Receta | hecho |
| `LegionRegaliaHood` | Legion Crown | SummonerArmor |  |  | 10 | Yellow | 1 HeraldCap, 7 ChlorophyteBar, 8 SoulofLight @ MythrilAnvil | Receta | hecho |
| `LegionRegaliaLeggings` | Legion Leggings | SummonerArmor |  |  | 10 | Yellow | 1 HeraldBoots, 8 ChlorophyteBar, 10 SoulofLight @ MythrilAnvil | Receta | hecho |
| `LichRegaliaHood` | Lich's Crown | MageArmor |  |  | 11 | Yellow | 12 SpectreBar, 12 Ectoplasm @ MythrilAnvil | Receta | hecho |
| `LichRegaliaLeggings` | Lich's Leggings | MageArmor |  |  | 11 | Yellow | 14 SpectreBar, 14 Ectoplasm @ MythrilAnvil | Receta | hecho |
| `LichRegaliaRobe` | Lich's Regalia | MageArmor |  |  | 14 | Yellow | 18 SpectreBar, 18 Ectoplasm @ MythrilAnvil | Receta | hecho |
| `ManaweaveHat` | Manaweave Hat | MageArmor |  |  | 8 | Pink | 1 EmberweaveHood, 7 EterniaAdamantite (grupo), 6 SoulofNight @ MythrilAnvil | Receta | hecho |
| `ManaweaveLeggings` | Manaweave Leggings | MageArmor |  |  | 8 | Pink | 1 EmberweaveLeggings, 8 EterniaAdamantite (grupo), 6 SoulofNight @ MythrilAnvil | Receta | hecho |
| `ManaweaveRobe` | Manaweave Robe | MageArmor |  |  | 11 | Pink | 1 EmberweaveRobe, 11 EterniaAdamantite (grupo), 8 SoulofNight @ MythrilAnvil | Receta | hecho |
| `MarshalDuster` | Marshal's Duster | RangerArmor |  |  | 17 | Cyan | 1 GunslingerRigChest, 8 ShroomiteBar, 8 NullsteelBar, 8 SoulofFright @ MythrilAnvil | Receta | hecho |
| `MarshalHat` | Marshal's Hat | RangerArmor |  |  | 13 | Cyan | 1 GunslingerRigHelm, 6 ShroomiteBar, 6 NullsteelBar, 6 SoulofFright @ MythrilAnvil | Receta | hecho |
| `MarshalSpurs` | Marshal's Spurs | RangerArmor |  |  | 13 | Cyan | 1 GunslingerRigGreaves, 7 ShroomiteBar, 7 NullsteelBar, 6 SoulofFright @ MythrilAnvil | Receta | hecho |
| `NullsteelChest` | Nullsteel Mail | SoulMetalArmor |  |  | 22 | Lime | 1 AetheriumChest, 17 NullsteelBar @ MythrilAnvil | Receta | hecho |
| `NullsteelGreaves` | Nullsteel Greaves | SoulMetalArmor |  |  | 18 | Lime | 1 AetheriumGreaves, 13 NullsteelBar @ MythrilAnvil | Receta | hecho |
| `NullsteelHelm` | Nullsteel Helm | SoulMetalArmor |  |  | 18 | Lime | 1 AetheriumHelm, 10 NullsteelBar @ MythrilAnvil | Receta | hecho |
| `PackmasterChest` | Packmaster's Hide | SummonerArmor |  |  | 6 | Orange | 14 BeeWax, 8 Leather @ Anvils | Receta | hecho |
| `PackmasterHood` | Packmaster's Hood | SummonerArmor |  |  | 4 | Orange | 10 BeeWax, 6 Leather @ Anvils | Receta | hecho |
| `PackmasterLeggings` | Packmaster's Leggings | SummonerArmor |  |  | 4 | Orange | 12 BeeWax, 6 Leather @ Anvils | Receta | hecho |
| `PrimevalGreaves` | Primeval Greaves | SummonerArmor |  |  | 11 | Cyan | 1 AlphahideGreaves, 4 BeetleHusk, 1 HydraScale, 6 SoulofMight @ MythrilAnvil | Receta | hecho |
| `PrimevalPlate` | Primeval Plate | SummonerArmor |  |  | 15 | Cyan | 1 AlphahideChest, 6 BeetleHusk, 2 HydraScale, 8 SoulofMight @ MythrilAnvil | Receta | hecho |
| `PrimevalSkull` | Primeval Skull | SummonerArmor |  |  | 11 | Cyan | 1 AlphahideHood, 4 BeetleHusk, 1 HydraScale, 6 SoulofMight @ MythrilAnvil | Receta | hecho |
| `PrismaticHood` | Prismatic Hood | MageArmor |  |  | 10 | LightPurple | 1 AttunerWrap, 8 HallowedBar, 8 SoulofLight @ MythrilAnvil | Receta | hecho |
| `PrismaticLeggings` | Prismatic Leggings | MageArmor |  |  | 10 | LightPurple | 1 AttunerLeggings, 10 HallowedBar, 8 SoulofLight @ MythrilAnvil | Receta | hecho |
| `PrismaticRobe` | Prismatic Vestments | MageArmor |  |  | 13 | LightPurple | 1 AttunerMantle, 13 HallowedBar, 10 SoulofLight @ MythrilAnvil | Receta | hecho |
| `QuintessenceCrown` | Quintessence Crown | MageArmor |  |  | 13 | Cyan | 1 PrismaticHood, 6 SpectreBar, 6 NullsteelBar, 6 SoulofSight @ MythrilAnvil | Receta | hecho |
| `QuintessenceLeggings` | Quintessence Leggings | MageArmor |  |  | 13 | Cyan | 1 PrismaticLeggings, 7 SpectreBar, 7 NullsteelBar, 6 SoulofSight @ MythrilAnvil | Receta | hecho |
| `QuintessenceRobe` | Quintessence Robe | MageArmor |  |  | 17 | Cyan | 1 PrismaticRobe, 8 SpectreBar, 8 NullsteelBar, 8 SoulofSight @ MythrilAnvil | Receta | hecho |
| `RampartChest` | Rampart Plate | WarriorArmor |  |  | 32 | Cyan | 1 AegisBulwarkChest, 6 BeetleHusk, 8 NullsteelBar, 8 SoulofMight @ MythrilAnvil | Receta | hecho |
| `RampartGreaves` | Rampart Greaves | WarriorArmor |  |  | 23 | Cyan | 1 AegisBulwarkGreaves, 4 BeetleHusk, 7 NullsteelBar, 6 SoulofMight @ MythrilAnvil | Receta | hecho |
| `RampartHelm` | Rampart Helm | WarriorArmor |  |  | 24 | Cyan | 1 AegisBulwarkHelm, 4 BeetleHusk, 6 NullsteelBar, 6 SoulofMight @ MythrilAnvil | Receta | hecho |
| `ReactorSuitChest` | Reactor Suit | RangerArmor |  |  | 15 | Lime | 1 CoilwrightHarness, 11 ChlorophyteBar, 12 PlasmaCore, 8 AncientBattery @ MythrilAnvil | Receta | hecho |
| `ReactorSuitGreaves` | Reactor Greaves | RangerArmor |  |  | 12 | Lime | 1 CoilwrightBoots, 8 ChlorophyteBar, 10 PlasmaCore, 6 AncientBattery @ MythrilAnvil | Receta | hecho |
| `ReactorSuitHelm` | Reactor Visor | RangerArmor |  |  | 12 | Lime | 1 CoilwrightGoggles, 7 ChlorophyteBar, 8 PlasmaCore, 5 AncientBattery @ MythrilAnvil | Receta | hecho |
| `ReveniteChest` | Revenite Mail | SoulMetalArmor |  |  | 8 | Green | 1 AnimiteChest, 14 ReveniteBar @ Anvils | Receta | hecho |
| `ReveniteGreaves` | Revenite Greaves | SoulMetalArmor |  |  | 7 | Green | 1 AnimiteGreaves, 11 ReveniteBar @ Anvils | Receta | hecho |
| `ReveniteHelm` | Revenite Helm | SoulMetalArmor |  |  | 7 | Green | 1 AnimiteHelm, 8 ReveniteBar @ Anvils | Receta | hecho |
| `RitualistHood` | Ritualist Hood | MageArmor |  |  | 4 | Blue | 10 EterniaEvilBar (grupo), 6 EterniaEvilScale (grupo) @ Anvils | Receta | hecho |
| `RitualistLeggings` | Ritualist Leggings | MageArmor |  |  | 4 | Blue | 12 EterniaEvilBar (grupo), 8 EterniaEvilScale (grupo) @ Anvils | Receta | hecho |
| `RitualistRobe` | Ritualist Robe | MageArmor |  |  | 6 | Blue | 14 EterniaEvilBar (grupo), 10 EterniaEvilScale (grupo) @ Anvils | Receta | hecho |
| `RuinswornHood` | Ruinsworn Hood | MageArmor |  |  | 13 | Cyan | 1 BlightweaveHood, 6 SpectreBar, 6 NullsteelBar, 6 SoulofFright @ MythrilAnvil | Receta | hecho |
| `RuinswornLeggings` | Ruinsworn Leggings | MageArmor |  |  | 13 | Cyan | 1 BlightweaveLeggings, 7 SpectreBar, 7 NullsteelBar, 6 SoulofFright @ MythrilAnvil | Receta | hecho |
| `RuinswornRobe` | Ruinsworn Robe | MageArmor |  |  | 17 | Cyan | 1 BlightweaveRobe, 8 SpectreBar, 8 NullsteelBar, 8 SoulofFright @ MythrilAnvil | Receta | hecho |
| `SalvagerBoots` | Salvager's Boots | SummonerArmor |  |  | 7 | Pink | 1 PackmasterLeggings, 8 EterniaAdamantite (grupo), 10 DamagedCircuit, 6 SoulofNight @ MythrilAnvil | Receta | hecho |
| `SalvagerMask` | Salvager's Mask | SummonerArmor |  |  | 6 | Pink | 1 PackmasterHood, 7 EterniaAdamantite (grupo), 8 DamagedCircuit, 6 SoulofNight @ MythrilAnvil | Receta | hecho |
| `SalvagerRig` | Salvager's Rig | SummonerArmor |  |  | 9 | Pink | 1 PackmasterChest, 10 EterniaAdamantite (grupo), 12 DamagedCircuit, 8 SoulofNight @ MythrilAnvil | Receta | hecho |
| `SoulstoneChest` | Soulstone Mail | SoulMetalArmor |  |  | 4 | White | 14 SoulstoneBar @ Anvils | Receta | hecho |
| `SoulstoneGreaves` | Soulstone Greaves | SoulMetalArmor |  |  | 3 | White | 11 SoulstoneBar @ Anvils | Receta | hecho |
| `SoulstoneHelm` | Soulstone Helm | SoulMetalArmor |  |  | 3 | White | 8 SoulstoneBar @ Anvils | Receta | hecho |
| `StalkerCap` | Stalker's Cap | RangerArmor |  |  | 8 | Pink | 1 HuntersGarbHood, 7 EterniaAdamantite (grupo), 6 SoulofNight @ MythrilAnvil | Receta | hecho |
| `StalkerJerkin` | Stalker's Jerkin | RangerArmor |  |  | 11 | Pink | 1 HuntersGarbChest, 10 EterniaAdamantite (grupo), 8 SoulofNight @ MythrilAnvil | Receta | hecho |
| `StalkerLeggings` | Stalker's Leggings | RangerArmor |  |  | 8 | Pink | 1 HuntersGarbLeggings, 8 EterniaAdamantite (grupo), 6 SoulofNight @ MythrilAnvil | Receta | hecho |
| `SteelboundChest` | Steelbound Chestplate | WarriorArmor |  |  | 9 | Orange | 20 HellstoneBar, 8 Leather @ Anvils | Receta | hecho |
| `SteelboundGreaves` | Steelbound Greaves | WarriorArmor |  |  | 7 | Orange | 16 HellstoneBar, 6 Leather @ Anvils | Receta | hecho |
| `SteelboundHelm` | Steelbound Helm | WarriorArmor |  |  | 7 | Orange | 14 HellstoneBar, 6 Leather @ Anvils | Receta | hecho |
| `SunhawkCuirass` | Sunhawk Cuirass | RangerArmor |  |  | 17 | Cyan | 1 HawkeyeGarbChest, 8 ShroomiteBar, 8 NullsteelBar, 8 SoulofFlight @ MythrilAnvil | Receta | hecho |
| `SunhawkGreaves` | Sunhawk Greaves | RangerArmor |  |  | 13 | Cyan | 1 HawkeyeGarbLeggings, 7 ShroomiteBar, 7 NullsteelBar, 6 SoulofFlight @ MythrilAnvil | Receta | hecho |
| `SunhawkHelm` | Sunhawk Helm | RangerArmor |  |  | 13 | Cyan | 1 HawkeyeGarbHood, 6 ShroomiteBar, 6 NullsteelBar, 6 SoulofFlight @ MythrilAnvil | Receta | hecho |
| `TitanfistChest` | Titanfist Chestplate | WarriorArmor |  |  | 29 | Cyan | 1 IronchainChest, 6 BeetleHusk, 8 NullsteelBar, 8 SoulofMight @ MythrilAnvil | Receta | hecho |
| `TitanfistGreaves` | Titanfist Greaves | WarriorArmor |  |  | 21 | Cyan | 1 IronchainGreaves, 4 BeetleHusk, 7 NullsteelBar, 6 SoulofMight @ MythrilAnvil | Receta | hecho |
| `TitanfistHelm` | Titanfist Helm | WarriorArmor |  |  | 22 | Cyan | 1 IronchainHelm, 4 BeetleHusk, 6 NullsteelBar, 6 SoulofMight @ MythrilAnvil | Receta | hecho |
| `WardplateChest` | Wardplate Chest | WarriorArmor |  |  | 20 | LightPurple | 1 SteelboundChest, 13 EterniaAdamantite (grupo), 8 SoulofNight @ MythrilAnvil | Receta | hecho |
| `WardplateGreaves` | Wardplate Greaves | WarriorArmor |  |  | 15 | LightPurple | 1 SteelboundGreaves, 10 EterniaAdamantite (grupo), 6 SoulofNight @ MythrilAnvil | Receta | hecho |
| `WardplateHelm` | Wardplate Helm | WarriorArmor |  |  | 15 | LightPurple | 1 SteelboundHelm, 8 EterniaAdamantite (grupo), 6 SoulofNight @ MythrilAnvil | Receta | hecho |
| `WildstalkerBoots` | Wildstalker Boots | SummonerArmor |  |  | 7 | Pink | 1 PackmasterLeggings, 7 Leather, 6 SoulofNight, 2 GriffinFeather @ MythrilAnvil | Receta | hecho |
| `WildstalkerCoat` | Wildstalker Coat | SummonerArmor |  |  | 9 | Pink | 1 PackmasterChest, 8 Leather, 8 SoulofNight, 3 GriffinFeather @ MythrilAnvil | Receta | hecho |
| `WildstalkerHood` | Wildstalker Hood | SummonerArmor |  |  | 6 | Pink | 1 PackmasterHood, 6 Leather, 6 SoulofNight, 2 GriffinFeather @ MythrilAnvil | Receta | hecho |
| `WraithiteChest` | Wraithite Mail | SoulMetalArmor |  |  | 14 | LightRed | 20 WraithiteBar @ MythrilAnvil | Receta | hecho |
| `WraithiteGreaves` | Wraithite Greaves | SoulMetalArmor |  |  | 11 | LightRed | 16 WraithiteBar @ MythrilAnvil | Receta | hecho |
| `WraithiteHelm` | Wraithite Helm | SoulMetalArmor |  |  | 11 | LightRed | 12 WraithiteBar @ MythrilAnvil | Receta | hecho |

## Armadura de desarrollador (3)

| Clase (código) | Nombre visible | Base | Daño | Uso | Defensa | Rareza | Receta | Cómo se obtiene | Estado |
|---|---|---|---|---|---|---|---|---|---|
| `DakesSovereignCrown` | Dake's Sovereign Crown | ModItem |  |  |  | Expert |  | vía DeveloperSetDropGlobalItem | hecho |
| `DakesSovereignGreaves` | Dake's Sovereign Greaves | ModItem |  |  |  | Expert |  | vía DeveloperSetDropGlobalItem | hecho |
| `DakesSovereignMantle` | Dake's Sovereign Mantle | ModItem |  |  |  | Expert |  | vía DeveloperSetDropGlobalItem | hecho |

## Accesorios (87)

| Clase (código) | Nombre visible | Base | Daño | Uso | Defensa | Rareza | Receta | Cómo se obtiene | Estado |
|---|---|---|---|---|---|---|---|---|---|
| `AdamantCovenant` | Adamant Covenant | WarriorAccessory |  |  |  | Purple | 1 Wardstone, 1 EternalBulwark, 8 LunarBar @ LunarCraftingStation | Receta; vía ComboFamily; vía CrimsonTrailFamily; vía ShieldFamily | hecho |
| `AegisCore` | Aegis Core | WarriorAccessory |  |  |  | Pink | 1 BulwarkCharm, 1 WarriorEmblem, 12 HallowedBar @ MythrilAnvil | Receta; vía ShieldFamily | hecho |
| `AlphasFang` | Alpha's Fang | SummonerAccessory |  |  |  | Green | 10 Leather, 6 Stinger, 3 Vine @ Anvils | Receta; vía PackFamily | hecho |
| `ArcCondenser` | Arc Condenser | RangerAccessory |  |  |  | Lime | 1 HeatSinkArray, 1 RefractoryPlating, 10 ShroomiteBar @ MythrilAnvil | Receta; vía ReactorFamily | hecho |
| `AssemblyCore` | Assembly Core | SummonerAccessory |  |  |  | Lime | 1 FusionCapacitor, 1 ReactivePlating, 10 Ectoplasm @ MythrilAnvil | Receta; vía TechFamily | hecho |
| `AttunementCharm` | Attunement Charm | MageAccessory |  |  |  | Green | 1 BandofStarpower, 10 FallenStar @ Anvils (+1 receta(s) más) | Receta; vía ElementFamily | hecho |
| `BeastlordsCollar` | Beastlord's Collar | SummonerAccessory |  |  |  | Pink | 1 AlphasFang, 1 SummonerEmblem, 8 SoulofNight @ MythrilAnvil | Receta; vía PackFamily | hecho |
| `BlightedHeart` | Blighted Heart | MageAccessory |  |  |  | Yellow | 1 CursedTalisman, 1 PhilosophersStone, 12 SoulofFright @ MythrilAnvil | Receta; vía HexFamily | hecho |
| `BloodletterBand` | Bloodletter's Band | WarriorAccessory |  |  |  | Green | 1 Shackle, 8 EterniaEvilBar (grupo), 6 EterniaEvilScale (grupo) @ Anvils | Receta; vía CrimsonTrailFamily | hecho |
| `BonePhylactery` | Bone Phylactery | MageAccessory |  |  |  | Green | 1 Shackle, 40 Bone @ Anvils | Receta | hecho |
| `BoundlessCovenant` | Boundless Covenant | MageAccessory |  |  |  | Purple | 1 InfinityLoop, 1 EternalGrimoire, 8 LunarBar @ LunarCraftingStation | Receta; vía ElementFamily; vía HexFamily; vía WellFamily | hecho |
| `BrawlersWraps` | Brawler's Wraps | WarriorAccessory |  |  |  | Green | 10 Leather, 8 IronBar (grupo) @ Anvils | Receta; vía ComboFamily | hecho |
| `BulwarkCharm` | Bulwark Charm | WarriorAccessory |  |  |  | Green | 1 Shackle, 14 IronBar (grupo) @ Anvils | Receta; vía ShieldFamily | hecho |
| `CapacitorBank` | Capacitor Bank | SummonerAccessory |  |  |  | Green | 8 EnergyCrystal, 10 DamagedCircuit @ Anvils | Receta; vía TechFamily | hecho |
| `ChainboundPauldron` | Chainbound Pauldron | WarriorAccessory |  |  |  | LightRed |  | vía Prototype01 | hecho |
| `ChainBreaker` | Chain Breaker | WarriorAccessory |  |  |  | Pink | 1 BrawlersWraps, 1 WarriorEmblem, 10 HallowedBar @ MythrilAnvil | Receta; vía ComboFamily | hecho |
| `Chainstring` | Chainstring | RangerAccessory |  |  |  | LightRed |  | vía Prototype01 | hecho |
| `Choirstone` | Choirstone | SummonerAccessory |  |  |  | Yellow | 1 MenagerieRing, 6 BeetleHusk, 8 Ectoplasm @ MythrilAnvil | Receta; vía ClassLines | hecho |
| `CommandersSigil` | Commander's Sigil | SummonerAccessory |  |  |  | Green | 1 Shackle, 25 Bone, 8 EterniaSilver (grupo) @ Anvils | Receta; vía HostFamily | hecho |
| `CoolantRig` | Coolant Rig | RangerAccessory |  |  |  | Green | 12 EnergeticFragment, 8 DamagedCircuit, 1 Shackle @ Anvils | Receta; vía ReactorFamily | hecho |
| `CrimsonChalice` | Crimson Chalice | WarriorAccessory |  |  |  | Yellow | 1 BloodletterBand, 1 CrossNecklace, 8 SoulofFright @ MythrilAnvil | Receta; vía CrimsonTrailFamily | hecho |
| `CrimsonReliquary` | Crimson Reliquary | WarriorAccessory |  |  |  | Yellow | 1 HemophageSigil, 1 CrimsonChalice, 8 SoulofSight @ MythrilAnvil | Receta; vía CrimsonTrailFamily | hecho |
| `CrownShard` | Crown Shard | MageAccessory |  |  |  | LightRed |  | vía Prototype01 | hecho |
| `CursedTalisman` | Cursed Talisman | MageAccessory |  |  |  | Green | 1 Shackle, 8 EterniaEvilBar (grupo), 6 RottenChunk @ Anvils (+1 receta(s) más) | Receta; vía HexFamily | hecho |
| `DeadEyeRegulator` | Dead Eye Regulator | RangerAccessory |  |  |  | Pink | 1 RecoilDamper, 8 HallowedBar, 8 SoulofSight @ MythrilAnvil | Receta; vía DuelFamily | hecho |
| `DuelCovenant` | Covenant of the Duel | RangerAccessory |  |  |  | Purple | 1 QuickdrawHolster, 1 EternalSight, 8 LunarBar @ LunarCraftingStation | Receta; vía DuelFamily; vía ReactorFamily | hecho |
| `ElementalNexus` | Elemental Nexus | MageAccessory |  |  |  | Lime | 1 ElementalPrism, 1 PrimalConvergence, 10 Ectoplasm @ MythrilAnvil | Receta; vía ElementFamily | hecho |
| `ElementalPrism` | Elemental Prism | MageAccessory |  |  |  | Pink | 1 AttunementCharm, 1 SorcererEmblem, 10 SoulofLight @ MythrilAnvil | Receta; vía ElementFamily | hecho |
| `EndlessRhythm` | Endless Rhythm | WarriorAccessory |  |  |  | Yellow | 1 BrawlersWraps, 1 PowerGlove, 8 SoulofMight @ MythrilAnvil | Receta; vía ComboFamily | hecho |
| `EternalBulwark` | Eternal Bulwark | WarriorAccessory |  |  |  | Red | 1 SoulOfSteel, 1 AvengerEmblem, 12 LunarBar @ LunarCraftingStation | Receta; vía ComboFamily; vía CrimsonTrailFamily; vía ShieldFamily | hecho |
| `EternalCrown` | Eternal Crown | SummonerAccessory |  |  |  | Red | 1 SoulOfThePack, 1 AvengerEmblem, 12 LunarBar @ LunarCraftingStation | Receta; vía HostFamily; vía PackFamily; vía TechFamily | hecho |
| `EternalGrimoire` | Eternal Grimoire | MageAccessory |  |  |  | Red | 1 SoulOfEmber, 1 AvengerEmblem, 12 LunarBar @ LunarCraftingStation | Receta; vía ElementFamily; vía HexFamily; vía WellFamily | hecho |
| `EternalSight` | Eternal Sight | RangerAccessory |  |  |  | Red | 1 SoulOfTheHunt, 1 AvengerEmblem, 12 LunarBar @ LunarCraftingStation | Receta; vía DuelFamily; vía HuntFamily; vía ReactorFamily | hecho |
| `FalconEye` | Falcon Eye | RangerAccessory |  |  |  | Pink | 1 HuntersLens, 1 MagicQuiver, 1 RangerEmblem @ MythrilAnvil | Receta; vía HuntFamily | hecho |
| `FirstBloodSpur` | First Blood Spur | WarriorAccessory |  |  |  | Orange | 1 Shackle, 8 ReveniteBar, 6 EterniaEvilScale (grupo) @ Anvils | Receta; vía ClassLines | hecho |
| `FletchersSatchel` | Fletcher's Satchel | RangerAccessory |  |  |  | Orange | 8 Leather, 6 Feather, 6 ReveniteBar @ Anvils | Receta; vía ClassLines | hecho |
| `FusionCapacitor` | Fusion Capacitor | SummonerAccessory |  |  |  | Pink | 1 CapacitorBank, 1 SummonerEmblem, 10 AncientBattery @ MythrilAnvil | Receta; vía TechFamily | hecho |
| `GiantfallGorget` | Giantfall Gorget | WarriorAccessory |  |  |  | Yellow | 1 HeadsmansBuckle, 6 BeetleHusk, 8 NullsteelBar @ MythrilAnvil | Receta; vía ClassLines | hecho |
| `HeadsmansBuckle` | Headsman's Buckle | WarriorAccessory |  |  |  | Pink | 1 FirstBloodSpur, 1 WarriorEmblem, 8 WraithiteBar, 8 SoulofNight @ MythrilAnvil | Receta; vía ClassLines | hecho |
| `HeatSinkArray` | Heat Sink Array | RangerAccessory |  |  |  | Pink | 1 CoolantRig, 1 RangerEmblem, 8 AncientBattery @ MythrilAnvil | Receta; vía ReactorFamily | hecho |
| `HemophageSigil` | Hemophage Sigil | WarriorAccessory |  |  |  | Pink | 1 BloodletterBand, 1 WarriorEmblem, 10 SoulofNight @ MythrilAnvil | Receta; vía CrimsonTrailFamily | hecho |
| `HostCovenant` | Covenant of the Host | SummonerAccessory |  |  |  | Purple | 1 WarlordsBanner, 1 EternalCrown, 8 LunarBar @ LunarCraftingStation | Receta; vía HostFamily; vía PackFamily; vía TechFamily | hecho |
| `HotStreakRig` | Hot Streak Rig | RangerAccessory |  |  |  | Pink | 1 RecoilDamper, 1 RangerEmblem, 8 SoulofMight @ MythrilAnvil | Receta; vía DuelFamily | hecho |
| `HuntCovenant` | Covenant of the Hunt | RangerAccessory |  |  |  | Purple | 1 HuntmastersScope, 1 EternalSight, 8 LunarBar @ LunarCraftingStation | Receta; vía DuelFamily; vía HuntFamily; vía ReactorFamily | hecho |
| `HuntersLens` | Hunter's Lens | RangerAccessory |  |  |  | Green | 1 Aglet, 8 Leather, 10 Feather @ Anvils | Receta; vía HuntFamily | hecho |
| `HuntmastersScope` | Huntmaster's Scope | RangerAccessory |  |  |  | Lime | 1 FalconEye, 1 SteadyNerve, 10 ShroomiteBar @ MythrilAnvil | Receta; vía HuntFamily | hecho |
| `InfinityLoop` | Infinity Loop | MageAccessory |  |  |  | Lime | 1 SiphonRing, 1 OverloadCore, 10 Ectoplasm @ MythrilAnvil | Receta; vía WellFamily | hecho |
| `InkwellOfStars` | Inkwell of Stars | MageAccessory |  |  |  | Orange | 1 BlackInk, 8 FallenStar, 8 ReveniteBar @ Anvils | Receta; vía ClassLines | hecho |
| `IronCovenant` | Iron Covenant | WarriorAccessory |  |  |  | Purple | 1 UnbrokenWraps, 1 EternalBulwark, 8 LunarBar @ LunarCraftingStation | Receta; vía ComboFamily; vía CrimsonTrailFamily; vía ShieldFamily | hecho |
| `LegionStandard` | Legion Standard | SummonerAccessory |  |  |  | Pink | 1 CommandersSigil, 1 SummonerEmblem, 8 SoulofNight @ MythrilAnvil | Receta; vía HostFamily | hecho |
| `LeylineLantern` | Leyline Lantern | MageAccessory |  |  |  | Pink | 1 InkwellOfStars, 1 SorcererEmblem, 12 CrystalShard, 8 SoulofLight @ MythrilAnvil | Receta; vía ClassLines | hecho |
| `LichsSigil` | Lich's Sigil | MageAccessory |  |  |  | Yellow | 1 BonePhylactery, 1 ManaFlower, 15 Ectoplasm @ MythrilAnvil | Receta | hecho |
| `LongshotMonocle` | Longshot Monocle | RangerAccessory |  |  |  | Pink | 1 FletchersSatchel, 1 RangerEmblem, 4 Lens, 8 SoulofLight @ MythrilAnvil | Receta; vía ClassLines | hecho |
| `MachineCovenant` | Covenant of the Machine | SummonerAccessory |  |  |  | Purple | 1 AssemblyCore, 1 EternalCrown, 8 LunarBar @ LunarCraftingStation | Receta; vía TechFamily | hecho |
| `MenagerieRing` | Menagerie Ring | SummonerAccessory |  |  |  | Pink | 1 ShepherdsBell, 1 SummonerEmblem, 10 SpiderFang, 8 SoulofLight @ MythrilAnvil | Receta; vía ClassLines | hecho |
| `OverclockGovernor` | Herald's Horn | SummonerAccessory |  |  |  | Yellow | 1 CommandersSigil, 8 HallowedBar, 10 SoulofSight @ MythrilAnvil | Receta; vía HostFamily | hecho |
| `OverloadCore` | Overload Core | MageAccessory |  |  |  | LightRed | 1 StarwellCharm, 1 SorcererEmblem, 10 SoulofNight @ MythrilAnvil | Receta; vía WellFamily | hecho |
| `PactSeal` | Pact Seal | MageAccessory |  |  |  | Pink | 1 CursedTalisman, 1 SorcererEmblem, 12 SoulofNight @ MythrilAnvil | Receta; vía HexFamily | hecho |
| `PrimalConvergence` | Primal Convergence | MageAccessory |  |  |  | Yellow | 1 AttunementCharm, 1 ManaFlower, 10 SoulofSight @ MythrilAnvil | Receta; vía ElementFamily | hecho |
| `PrimalTotem` | Primal Totem | SummonerAccessory |  |  |  | Pink | 1 AlphasFang, 4 GriffinFeather, 8 SoulofLight @ MythrilAnvil | Receta; vía PackFamily | hecho |
| `PrimordialCovenant` | Primordial Covenant | MageAccessory |  |  |  | Purple | 1 ElementalNexus, 1 EternalGrimoire, 8 LunarBar @ LunarCraftingStation | Receta; vía ElementFamily | hecho |
| `QuickdrawHolster` | Quickdraw Holster | RangerAccessory |  |  |  | Lime | 1 HotStreakRig, 1 DeadEyeRegulator, 10 ShroomiteBar @ MythrilAnvil | Receta; vía DuelFamily | hecho |
| `ReactivePlating` | Reactive Plating | SummonerAccessory |  |  |  | Pink | 1 CapacitorBank, 6 PlasmaCore, 8 SoulofLight @ MythrilAnvil | Receta; vía TechFamily | hecho |
| `ReactorCovenant` | Covenant of the Reactor | RangerAccessory |  |  |  | Purple | 1 ArcCondenser, 1 EternalSight, 8 LunarBar @ LunarCraftingStation | Receta; vía ReactorFamily | hecho |
| `RecoilDamper` | Recoil Damper | RangerAccessory |  |  |  | Green | 1 Shackle, 12 IronBar (grupo), 6 Leather @ Anvils | Receta; vía DuelFamily | hecho |
| `RefractoryPlating` | Refractory Plating | RangerAccessory |  |  |  | Pink | 1 CoolantRig, 1 ObsidianShield, 6 HallowedBar @ MythrilAnvil | Receta; vía ReactorFamily | hecho |
| `ResonatingWard` | Resonating Ward | WarriorAccessory |  |  |  | Yellow | 1 BulwarkCharm, 1 ObsidianShield, 10 SoulofMight @ MythrilAnvil | Receta; vía ShieldFamily | hecho |
| `RicochetCompass` | Ricochet Compass | RangerAccessory |  |  |  | Yellow | 1 LongshotMonocle, 6 BeetleHusk, 8 ShroomiteBar @ MythrilAnvil | Receta; vía ClassLines | hecho |
| `RuinCovenant` | Covenant of Ruin | MageAccessory |  |  |  | Purple | 1 Ruinstone, 1 EternalGrimoire, 8 LunarBar @ LunarCraftingStation | Receta; vía ElementFamily; vía HexFamily | hecho |
| `Ruinstone` | Ruinstone | MageAccessory |  |  |  | Lime | 1 PactSeal, 1 BlightedHeart, 10 Ectoplasm @ MythrilAnvil | Receta; vía HexFamily | hecho |
| `SanguineCovenant` | Sanguine Covenant | WarriorAccessory |  |  |  | Purple | 1 CrimsonReliquary, 1 EternalBulwark, 8 LunarBar @ LunarCraftingStation | Receta; vía ComboFamily; vía CrimsonTrailFamily; vía ShieldFamily | hecho |
| `ShepherdsBell` | Shepherd's Bell | SummonerAccessory |  |  |  | Orange | 6 EterniaGold (grupo), 4 Leather, 6 ReveniteBar @ Anvils | Receta; vía ClassLines | hecho |
| `SiphonRing` | Siphon Ring | MageAccessory |  |  |  | LightRed | 1 StarwellCharm, 10 SoulofLight, 8 CrystalShard @ MythrilAnvil | Receta; vía WellFamily | hecho |
| `SoulConduit` | Soul Conduit | MageAccessory |  |  |  | Pink | 1 BonePhylactery, 1 SorcererEmblem, 12 Ectoplasm @ MythrilAnvil | Receta | hecho |
| `SoulOfEmber` | Soul of Ember | MageAccessory |  |  |  | Blue | 12 FallenStar, 8 EterniaSilver (grupo) @ Anvils | Receta; vía EternalNPC | hecho |
| `SoulOfSteel` | Soul of Steel | WarriorAccessory |  |  |  | Blue | 12 IronBar (grupo), 6 Leather @ Anvils | Receta; vía EternalNPC | hecho |
| `SoulOfTheHunt` | Soul of the Hunt | RangerAccessory |  |  |  | Blue | 8 Leather, 12 Feather, 8 IronBar (grupo) @ Anvils | Receta; vía EternalNPC | hecho |
| `SoulOfThePack` | Soul of the Pack | SummonerAccessory |  |  |  | Blue | 8 Leather, 20 Bone, 2 Vine @ Anvils | Receta; vía EternalNPC | hecho |
| `StarfallAstrolabe` | Starfall Astrolabe | MageAccessory |  |  |  | Yellow | 1 LeylineLantern, 6 BeetleHusk, 8 Ectoplasm @ MythrilAnvil | Receta; vía ClassLines | hecho |
| `StarwellCharm` | Starwell Charm | MageAccessory |  |  |  | Green | 1 ManaCrystal, 10 FallenStar @ Anvils | Receta; vía WellFamily | hecho |
| `SteadyNerve` | Steady Nerve | RangerAccessory |  |  |  | Pink | 1 HuntersLens, 1 CrossNecklace, 8 HallowedBar @ MythrilAnvil | Receta; vía HuntFamily | hecho |
| `UnbrokenWraps` | Unbroken Wraps | WarriorAccessory |  |  |  | Yellow | 1 ChainBreaker, 1 EndlessRhythm, 8 SoulofSight @ MythrilAnvil | Receta; vía ComboFamily | hecho |
| `Wardstone` | Wardstone | WarriorAccessory |  |  |  | Lime | 1 AegisCore, 1 ResonatingWard, 10 ChlorophyteBar @ MythrilAnvil | Receta; vía ShieldFamily | hecho |
| `WarlordsBanner` | Warlord's Banner | SummonerAccessory |  |  |  | Lime | 1 LegionStandard, 1 OverclockGovernor, 10 Ectoplasm @ MythrilAnvil | Receta; vía HostFamily | hecho |
| `Whipclaw` | Whipclaw | SummonerAccessory |  |  |  | LightRed |  | vía Prototype01 | hecho |
| `WildCovenant` | Covenant of the Wild | SummonerAccessory |  |  |  | Purple | 1 WildheartMantle, 1 EternalCrown, 2 StarDragonScale, 8 LunarBar @ LunarCraftingStation | Receta; vía PackFamily; vía TechFamily | hecho |
| `WildheartMantle` | Wildheart Mantle | SummonerAccessory |  |  |  | Lime | 1 BeastlordsCollar, 1 PrimalTotem, 10 Ectoplasm @ MythrilAnvil | Receta; vía PackFamily | hecho |

## Accesorios -- maldiciones (2)

| Clase (código) | Nombre visible | Base | Daño | Uso | Defensa | Rareza | Receta | Cómo se obtiene | Estado |
|---|---|---|---|---|---|---|---|---|---|
| `BloodCurse` | Blood Curse | MageAccessory |  |  |  | Orange | 5 Vertebrae, 3 FallenStar @ WorkBenches (+1 receta(s) más) | Receta | hecho |
| `WeakCurse` | Weak Curse | MageAccessory |  |  |  | Blue | 5 RottenChunk, 1 FallenStar @ WorkBenches (+1 receta(s) más) | Receta | hecho |

## Consumibles (15)

| Clase (código) | Nombre visible | Base | Daño | Uso | Defensa | Rareza | Receta | Cómo se obtiene | Estado |
|---|---|---|---|---|---|---|---|---|---|
| `AdrenalineDraught` | Adrenaline Draught | EterniaConsumable |  |  |  | LightPurple | 1 BottledWater, 1 Daybloom, 1 Blinkroot @ Bottles | Receta | hecho |
| `ArcanistsBrew` | Arcanist's Brew | EterniaConsumable |  |  |  |  | 1 BottledWater, 1 Moonglow @ Bottles | Receta | hecho |
| `BattleTonic` | Battle Tonic | EterniaConsumable |  |  |  |  | 1 WarriorsBrew, 1 ArcanistsBrew, 1 HuntersBrew, 1 PackleadersBrew @ Bottles | Receta | hecho |
| `BloodlustDraught` | Bloodlust Draught | EterniaConsumable |  |  |  | LightPurple | 1 BottledWater, 1 Deathweed, 1 Waterleaf @ Bottles | Receta | hecho |
| `CoolantDraught` | Coolant Draught | EterniaConsumable |  |  |  | LightPurple | 1 BottledWater, 1 Shiverthorn, 1 Blinkroot @ Bottles | Receta | hecho |
| `EternalFeast` | Eternal Feast | EterniaConsumable |  |  |  |  | 5 Mushroom, 2 Daybloom @ CookingPots | Receta | hecho |
| `FocusDraught` | Focus Draught | EterniaConsumable |  |  |  | LightPurple | 1 BottledWater, 1 Moonglow, 1 Blinkroot @ Bottles | Receta | hecho |
| `GrandBattleTonic` | Grand Battle Tonic | EterniaConsumable |  |  |  | LightRed | 2 BattleTonic, 1 SoulofMight, 1 SoulofSight, 1 SoulofFright @ Bottles | Receta | hecho |
| `HuntersBrew` | Hunter's Brew | EterniaConsumable |  |  |  |  | 1 BottledWater, 1 Blinkroot @ Bottles | Receta | hecho |
| `OverdriveDraught` | Overdrive Draught | EterniaConsumable |  |  |  | LightPurple | 1 BottledWater, 1 Shiverthorn, 1 Waterleaf @ Bottles | Receta | hecho |
| `PackleadersBrew` | Packleader's Brew | EterniaConsumable |  |  |  |  | 1 BottledWater, 1 Waterleaf @ Bottles | Receta | hecho |
| `PrototypeLearningModule` | Prototype Learning Module | ModItem |  | 30 |  | Orange |  | vía Prototype01 | hecho |
| `WarcryDraught` | Warcry Draught | EterniaConsumable |  |  |  | LightPurple | 1 BottledWater, 1 Daybloom, 1 Deathweed @ Bottles | Receta | hecho |
| `WardingTonic` | Warding Tonic | EterniaConsumable |  |  |  |  | 1 BottledWater, 1 Shiverthorn, 1 Waterleaf @ Bottles | Receta | hecho |
| `WarriorsBrew` | Warrior's Brew | EterniaConsumable |  |  |  |  | 1 BottledWater, 1 Daybloom @ Bottles | Receta | hecho |

## Materiales (17)

| Clase (código) | Nombre visible | Base | Daño | Uso | Defensa | Rareza | Receta | Cómo se obtiene | Estado |
|---|---|---|---|---|---|---|---|---|---|
| `AetheriumBar` | Aetherium Bar | ModItem |  |  |  | Pink | 4 AetheriumOre @ AdamantiteForge | Receta | hecho |
| `AncientBattery` | Ancient Battery | TechMaterial |  |  |  | LightRed |  | drop CursedSkull (EnergyDropsGlobalNPC) 1/20; drop BrainScrambler (EnergyDropsGlobalNPC) 1/10; vía EnergyChestLoot | hecho |
| `AnimiteBar` | Animite Bar | ModItem |  |  |  | Blue | 4 AnimiteOre @ Furnaces | Receta | hecho |
| `CommandChip` | Command Chip | DroneComponent |  |  |  | Orange | 8 DamagedCircuit, 3 EnergyCrystal @ Anvils | Receta | hecho |
| `DamagedCircuit` | Damaged Circuit | TechMaterial |  |  |  | Blue |  | drop CursedSkull (EnergyDropsGlobalNPC) 1/2 | hecho |
| `DroneChassis` | Drone Chassis | DroneComponent |  |  |  | Blue | 10 EnergeticFragment, 5 DamagedCircuit @ Anvils | Receta | hecho |
| `EnergeticFragment` | Energetic Fragment | TechMaterial |  |  |  | Blue |  | drop MeteorHead (EnergyDropsGlobalNPC) 1/1 | hecho |
| `EnergyCrystal` | Energy Crystal | TechMaterial |  |  |  | Green |  | drop MeteorHead (EnergyDropsGlobalNPC) 1/4; drop BrainScrambler (EnergyDropsGlobalNPC) 1/2 | hecho |
| `NullsteelBar` | Nullsteel Bar | ModItem |  |  |  | Lime | 5 NullsteelOre @ AdamantiteForge | Receta | hecho |
| `PlasmaCore` | Plasma Core | TechMaterial |  |  |  | Orange |  | drop MeteorHead (EnergyDropsGlobalNPC) 1/15; drop BrainScrambler (EnergyDropsGlobalNPC) 1/4 | hecho |
| `PrototypeCore` | Prototype Core | TechMaterial |  |  |  | LightRed |  | vía Prototype01 | hecho |
| `RefinedPrototypeCore` | Refined Prototype Core | TechMaterial |  |  |  | Lime |  | vía Prototype02 | hecho |
| `ReveniteBar` | Revenite Bar | ModItem |  |  |  | Green | 5 ReveniteOre @ Furnaces | Receta | hecho |
| `ServoCore` | Servo Core | DroneComponent |  |  |  | Green | 5 EnergyCrystal, 4 DamagedCircuit @ Anvils | Receta | hecho |
| `SoulAlloy` | Soul Alloy | TechMaterial |  |  |  | Pink |  | vía Prototype01; vía Prototype02 | hecho |
| `SoulstoneBar` | Soulstone Bar | ModItem |  |  |  | White | 3 SoulstoneOre @ Furnaces | Receta | hecho |
| `WraithiteBar` | Wraithite Bar | ModItem |  |  |  | LightRed | 4 WraithiteOre @ AdamantiteForge | Receta | hecho |

## Almas (11)

| Clase (código) | Nombre visible | Base | Daño | Uso | Defensa | Rareza | Receta | Cómo se obtiene | Estado |
|---|---|---|---|---|---|---|---|---|---|
| `DemonEyeSoul` | Demon Eye Soul | EnemySoul |  |  |  |  |  | vía GrimoireRegistry | hecho |
| `EmptySoul` | Empty Soul | ModItem |  |  |  | Gray |  | vía EternalNPC; vía SoulInventory | hecho |
| `EyeOfCthulhuSoul` | Eye of Cthulhu Soul | EnemySoul |  |  |  | LightPurple |  | vía GrimoireRegistry | hecho |
| `KingSlimeSoul` | King Slime Soul | EnemySoul |  |  |  | LightPurple |  | vía GrimoireRegistry | hecho |
| `MageSoul` | Mage Soul | ClassSoulItem |  |  |  |  |  | vía SoulInventory; vía Kit | hecho |
| `RangerSoul` | Ranger Soul | ClassSoulItem |  |  |  |  |  | vía SoulInventory; vía Kit | hecho |
| `SoulAscension` | Soul Ascension | ModItem |  | 45 |  | Pink | 3 SoulAlloy, 2 PrototypeCore, 8 EterniaGold (grupo) @ DemonAltar | Receta | hecho |
| `SoulReforge` | Soul Reforge | ModItem |  | 45 |  | Yellow | 1 EmptySoul, 30 SoulofLight, 30 SoulofNight, 20 EterniaGold (grupo) @ DemonAltar | Receta; vía EternalNPC | hecho |
| `SummonerSoul` | Summoner Soul | ClassSoulItem |  |  |  |  |  | vía SoulInventory; vía Kit | hecho |
| `WarriorSoul` | Warrior Soul | ClassSoulItem |  |  |  |  |  | vía SoulInventory; vía Kit | hecho |
| `ZombieSoul` | Zombie Soul | EnemySoul |  |  |  |  |  | vía GrimoireRegistry | hecho |

## Invocadores de jefe (2)

| Clase (código) | Nombre visible | Base | Daño | Uso | Defensa | Rareza | Receta | Cómo se obtiene | Estado |
|---|---|---|---|---|---|---|---|---|---|
| `AwakenedSoulCore` | Awakened Soul Core | ModItem |  | 30 |  | LightRed | 6 PrototypeCore, 3 SoulofMight, 3 SoulofSight, 3 SoulofFright @ MythrilAnvil | Receta; vía EternalNPC; vía BossGuide; vía BossChecklistSupport | hecho |
| `CorruptedSoulCore` | Corrupted Soul Core | ModItem |  | 30 |  | Orange | 2 AncientBattery, 6 EnergyCrystal, 10 DamagedCircuit @ Anvils | Receta; vía EternalNPC; vía BossGuide; vía BossChecklistSupport | hecho |

## Colocables (6)

| Clase (código) | Nombre visible | Base | Daño | Uso | Defensa | Rareza | Receta | Cómo se obtiene | Estado |
|---|---|---|---|---|---|---|---|---|---|
| `AetheriumOre` | Aetherium | EterniaOreItem |  |  |  |  |  | vía AetheriumOreTile | hecho |
| `AnimiteOre` | Animite | EterniaOreItem |  |  |  |  |  | vía AnimiteOreTile | hecho |
| `NullsteelOre` | Nullsteel | EterniaOreItem |  |  |  |  |  | vía NullsteelOreTile | hecho |
| `ReveniteOre` | Revenite | EterniaOreItem |  |  |  |  |  | vía ReveniteOreTile | hecho |
| `SoulstoneOre` | Soulstone | EterniaOreItem |  |  |  |  |  | vía SoulstoneOreTile | hecho |
| `WraithiteOre` | Wraithite | EterniaOreItem |  |  |  |  |  | vía WraithiteOreTile | hecho |

## Domado (lo que sueltan las criaturas míticas y sus manjares) (18)

| Clase (código) | Nombre visible | Base | Daño | Uso | Defensa | Rareza | Receta | Cómo se obtiene | Estado |
|---|---|---|---|---|---|---|---|---|---|
| `CaveBatWing` | Cave Bat Wing | BeastPart |  |  |  |  |  | vía BeastLessons | hecho |
| `CrabClaw` | Crab Claw | BeastPart |  |  |  |  |  | vía BeastLessons | hecho |
| `GriffinDelicacy` | Griffin's Delicacy | MythicDelicacy |  |  |  | LightRed | 1 CookedFish, 6 PixieDust, 2 SoulofFlight @ CookingPots | Receta; vía TameFood | hecho |
| `GriffinFeather` | Griffin Feather | MythicMaterial |  |  |  | LightRed |  | vía Griffin; vía BeastLessons | hecho |
| `HellbatClaw` | Hellbat Claw | BeastPart |  |  |  | Blue |  | vía BeastLessons | hecho |
| `HydraDelicacy` | Hydra's Delicacy | MythicDelicacy |  |  |  | Lime | 2 CookedFish, 2 ChlorophyteBar, 5 JungleSpores @ CookingPots | Receta; vía TameFood | hecho |
| `HydraScale` | Hydra Scale | MythicMaterial |  |  |  | Lime |  | vía Hydra; vía BeastLessons | hecho |
| `IceBatFang` | Ice Bat Fang | BeastPart |  |  |  |  |  | vía BeastLessons | hecho |
| `JungleBatEar` | Jungle Bat Ear | BeastPart |  |  |  |  |  | vía BeastLessons | hecho |
| `ManticoreDelicacy` | Manticore's Delicacy | MythicDelicacy |  |  |  | Pink | 1 CookedFish, 4 AntlionMandible, 1 SoulofMight @ CookingPots | Receta; vía TameFood | hecho |
| `ManticoreSpine` | Manticore Spine | MythicMaterial |  |  |  | Pink |  | vía Manticore; vía BeastLessons | hecho |
| `PhoenixDelicacy` | Phoenix's Delicacy | MythicDelicacy |  |  |  | Pink | 3 Fireblossom, 2 HellstoneBar, 1 SoulofFright @ CookingPots | Receta; vía TameFood | hecho |
| `PhoenixEmber` | Phoenix Ember | MythicMaterial |  |  |  | Pink |  | vía Phoenix; vía BeastLessons | hecho |
| `PigronSnout` | Pigron Snout | BeastPart |  |  |  | LightRed |  | vía BeastLessons | hecho |
| `StarDragonDelicacy` | Star Dragon's Delicacy | MythicDelicacy |  |  |  | Red | 1 CookedFish, 5 FallenStar, 2 LunarBar @ CookingPots | Receta; vía TameFood | hecho |
| `StarDragonScale` | Star Dragon Scale | MythicMaterial |  |  |  | Red |  | vía StarDragon; vía BeastLessons | hecho |
| `VultureFeather` | Vulture Feather | BeastPart |  |  |  |  |  | vía BeastLessons | hecho |
| `WallCreeperLeg` | Wall Creeper Leg | BeastPart |  |  |  |  |  | vía BeastLessons | hecho |

## Accessories\Wings (10)

| Clase (código) | Nombre visible | Base | Daño | Uso | Defensa | Rareza | Receta | Cómo se obtiene | Estado |
|---|---|---|---|---|---|---|---|---|---|
| `BroodmothWings` | Broodmoth Wings | EterniaWings |  |  |  | Pink | 20 SoulofFlight, 12 SpiderFang, 10 SoulofNight @ MythrilAnvil | Receta | hecho |
| `FourfoldWings` | Fourfold Wings | EterniaWings |  |  |  | Red | 1 EterniaSecondWings (grupo), 8 RefinedPrototypeCore, 10 LunarBar, 20 SoulofFlight @ LunarCraftingStation | Receta | hecho |
| `IronfeatherWings` | Ironfeather Wings | EterniaWings |  |  |  | Pink | 20 SoulofFlight, 10 Feather, 10 WraithiteBar @ MythrilAnvil | Receta | hecho |
| `KestrelWings` | Kestrel Wings | EterniaWings |  |  |  | Pink | 20 SoulofFlight, 15 Feather, 10 SoulofLight @ MythrilAnvil | Receta | hecho |
| `MeteorfallWings` | Meteorfall Wings | EterniaWings |  |  |  | Yellow | 1 IronfeatherWings, 8 NullsteelBar, 8 Ectoplasm @ MythrilAnvil | Receta; vía EterniaRecipeGroups | hecho |
| `StarwrittenWings` | Starwritten Wings | EterniaWings |  |  |  | Yellow | 1 VellumWings, 15 FallenStar, 8 Ectoplasm @ MythrilAnvil | Receta; vía EterniaRecipeGroups | hecho |
| `SwarmqueenWings` | Swarmqueen Wings | EterniaWings |  |  |  | Yellow | 1 BroodmothWings, 12 BeeWax, 8 Ectoplasm @ MythrilAnvil | Receta; vía EterniaRecipeGroups | hecho |
| `VellumWings` | Vellum Wings | EterniaWings |  |  |  | Pink | 20 SoulofFlight, 1 SpellTome, 10 CrystalShard @ MythrilAnvil | Receta | hecho |
| `WindreaderWings` | Windreader Wings | EterniaWings |  |  |  | Yellow | 1 KestrelWings, 8 ShroomiteBar, 8 Ectoplasm @ MythrilAnvil | Receta; vía EterniaRecipeGroups | hecho |
| `WingedTerrasparkBoots` | Winged Terraspark Boots | EterniaAccessory |  |  |  | Yellow | 1 TerrasparkBoots, 1 AnyWings (grupo), 5 SoulofMight, 5 SoulofSight, 5 SoulofFright @ TinkerersWorkbench (+1 receta(s) más) | Receta; vía EterniaRecipeGroups | hecho |

## Bosses\Loot (8)

| Clase (código) | Nombre visible | Base | Daño | Uso | Defensa | Rareza | Receta | Cómo se obtiene | Estado |
|---|---|---|---|---|---|---|---|---|---|
| `Prototype01Bag` | Treasure Bag (Prototype-01) | PrototypeBag |  |  |  |  |  | vía Prototype01 | hecho |
| `Prototype01Mask` | Prototype-01 Mask | PrototypeMask |  |  |  |  |  | vía Prototype01 | hecho |
| `Prototype01Relic` | Prototype-01 Relic | PrototypeRelicItem |  |  |  |  |  | vía Prototype01 | hecho |
| `Prototype01Trophy` | Prototype-01 Trophy | PrototypeTrophyItem |  |  |  |  |  | vía Prototype01 | hecho |
| `Prototype02Bag` | Treasure Bag (Prototype-02) | PrototypeBag |  |  |  |  |  | vía Prototype02 | hecho |
| `Prototype02Mask` | Prototype-02 Mask | PrototypeMask |  |  |  |  |  | vía Prototype02 | hecho |
| `Prototype02Relic` | Prototype-02 Relic | PrototypeRelicItem |  |  |  |  |  | vía Prototype02 | hecho |
| `Prototype02Trophy` | Prototype-02 Trophy | PrototypeTrophyItem |  |  |  |  |  | vía Prototype02 | hecho |

## NPCs y jefes (9)

| Clase (código) | Nombre visible | Tipo | Vida | Daño | Defensa | Cómo aparece | Estado |
|---|---|---|---|---|---|---|---|
| `BeastkeeperNPC` | Beastkeeper | NPC del pueblo | 250 | 10 | 15 | vía KitCommand | hecho |
| `EternalNPC` | Eternal | NPC del pueblo | 250 | 10 | 30 |  | hecho |
| `Griffin` | Griffin | NPC | 1200 | 55 | 20 | vía TameSpeciesRegistry | hecho |
| `Hydra` | Hydra | NPC | 9000 | 95 | 40 | vía TameSpeciesRegistry | hecho |
| `Manticore` | Manticore | NPC | 2800 | 75 | 32 | vía TameSpeciesRegistry | hecho |
| `Phoenix` | Phoenix | NPC | 1800 | 70 | 26 | vía TameSpeciesRegistry | hecho |
| `Prototype01` | Prototype-01 | Jefe | 6000 | 34 | 20 | vía CorruptedSoulCore; vía BossCodex; vía BossGuide; +2 más | hecho |
| `Prototype02` | Prototype-02 | Jefe | 24000 | 70 | 34 | vía AwakenedSoulCore; vía BossCodex; vía BossGuide; +2 más | hecho |
| `StarDragon` | Star Dragon | NPC | 18000 | 150 | 60 | vía TameSpeciesRegistry | hecho |
