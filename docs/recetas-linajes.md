# Linajes de recetas (D-083)

> **Se genera** con `node tools/gen_recipe_lines.js` leyendo las recetas del código: no se edita a mano.
> La regla: un arma nueva se hace con la que ya llevas, que se gasta y ocupa el lugar de parte de los lingotes. Lo vigila
> `tests/RecipeLinesSourceSmokeTest.ps1`.

244 de 313 armas y piezas de armadura con receta salen de una anterior del mod. Las demás **empiezan** una línea
(la primera de cada una). En las armaduras, cada pieza sale de la misma pieza del conjunto anterior: casco de casco.

## Espadas (Swordsman)

- **Training Blade** → Serrated Iron Blade → Hunter's Warblade → Molten Gutripper → Sanguine Cleaver → Titan's Gutcleaver
- *desde Training Blade* → Silverlight Rapier → Quicksilver Fang → Hallowed Bloodletter → Crimson Requiem → Exsanguinator
- *desde Serrated Iron Blade* → Corruptor's Ripper
- **Thornrender** → Chlorophyte Hemoblade
- **Revenite Cleaver** → Nullsteel Reaver
- **Soulforged Sabre** → Soulforged Greatsaber

### Lo que pide cada una además de la anterior

| Se hace | Con | Y |
|---|---|---|
| Serrated Iron Blade | Training Blade | 8 Iron Bar |
| Hunter's Warblade | Serrated Iron Blade | 10 Gold/Platinum Bar |
| Molten Gutripper | Hunter's Warblade | 10 Hellstone Bar |
| Sanguine Cleaver | Molten Gutripper | 10 Adamantite/Titanium Bar |
| Titan's Gutcleaver | Sanguine Cleaver | 8 Beetle Husk, 8 Chlorophyte Bar |
| Silverlight Rapier | Training Blade | 8 Silver/Tungsten Bar |
| Quicksilver Fang | Silverlight Rapier | 10 Mythril/Orichalcum Bar |
| Hallowed Bloodletter | Quicksilver Fang | 10 Hallowed Bar, 5 Soul of Might, 5 Soul of Sight, 5 Soul of Fright |
| Crimson Requiem | Hallowed Bloodletter | 1 Broken Hero Sword, 6 Hallowed Bar, 8 Chlorophyte Bar |
| Exsanguinator | Crimson Requiem | 12 Luminite Bar, 10 Fragment Solar |
| Corruptor's Ripper | Serrated Iron Blade | 8 Demonite/Crimtane Bar, 5 Shadow Scale/Tissue Sample |
| Chlorophyte Hemoblade | Thornrender | 12 Chlorophyte Bar |
| Nullsteel Reaver | Revenite Cleaver | 10 Nullsteel Bar |
| Soulforged Greatsaber | Soulforged Sabre | 8 Refined Prototype Core |

## Puños (Fighter)

- **Padded Fists** → Iron Knuckles → Molten Knuckles → Mythril Brawlers → Hallowed Knuckles → Nightfall Gauntlets → Luminite Knuckles → Eternal Fury
- **Thornfist Gauntlets** → Plaguebringer Fists → *se une en Eternal Fury*

### Lo que pide cada una además de la anterior

| Se hace | Con | Y |
|---|---|---|
| Iron Knuckles | Padded Fists | 8 Iron Bar |
| Molten Knuckles | Iron Knuckles | 10 Hellstone Bar |
| Mythril Brawlers | Molten Knuckles | 10 Mythril/Orichalcum Bar |
| Hallowed Knuckles | Mythril Brawlers | 10 Hallowed Bar, 8 Soul of Light |
| Nightfall Gauntlets | Hallowed Knuckles | 1 Broken Hero Sword, 6 Hallowed Bar |
| Luminite Knuckles | Nightfall Gauntlets | 10 Luminite Bar, 5 Fragment Solar |
| Eternal Fury | Plaguebringer Fists + Luminite Knuckles | 4 Fragment Solar, 4 Fragment Vortex, 4 Fragment Nebula, 4 Fragment Stardust |
| Plaguebringer Fists | Thornfist Gauntlets | 8 Chlorophyte Bar, 6 Beetle Husk |

## Escudos (Guardian)

- **Wooden Shield** → Iron Shield → Holy Shield → Hallowed Bulwark → Nightfall Barrier → Luminite Barrier → Eternal Aegis
- *desde Iron Shield* → Ember Shield → Mythril Bulwark → Plaguebringer Wall → *se une en Eternal Aegis*
- **Glacial Shield**

### Lo que pide cada una además de la anterior

| Se hace | Con | Y |
|---|---|---|
| Iron Shield | Wooden Shield | 10 Iron Bar |
| Holy Shield | Iron Shield | 10 Gold/Platinum Bar, 10 Fallen Star |
| Hallowed Bulwark | Holy Shield | 10 Hallowed Bar, 8 Soul of Light |
| Nightfall Barrier | Hallowed Bulwark | 1 Broken Hero Sword, 6 Hallowed Bar |
| Luminite Barrier | Nightfall Barrier | 10 Luminite Bar, 6 Fragment Solar |
| Eternal Aegis | Plaguebringer Wall + Luminite Barrier | 4 Fragment Solar, 4 Fragment Vortex, 4 Fragment Nebula, 4 Fragment Stardust |
| Ember Shield | Iron Shield | 10 Hellstone Bar |
| Mythril Bulwark | Ember Shield | 10 Mythril/Orichalcum Bar |
| Plaguebringer Wall | Mythril Bulwark | 10 Chlorophyte Bar, 6 Beetle Husk |

## Bastones (Elementalist)

- **Apprentice Wand**
- **Ember Spark** → Magma Tome → Phoenix Staff → Grimoire of the Four Elements → Heart of Gaia
- **Gale Scepter** → Storm Orb → *se une en Grimoire of the Four Elements*
- **Glacial Scepter** → *se une en Grimoire of the Four Elements*

### Lo que pide cada una además de la anterior

| Se hace | Con | Y |
|---|---|---|
| Magma Tome | Ember Spark | 12 Hellstone Bar, 10 Obsidian |
| Phoenix Staff | Magma Tome | 10 Mythril/Orichalcum Bar |
| Grimoire of the Four Elements | Phoenix Staff + Glacial Scepter + Storm Orb | 1 Hurricane Staff, 1 Seismic Scepter |
| Heart of Gaia | Grimoire of the Four Elements | 15 Luminite Bar, 8 Fragment Nebula |
| Storm Orb | Gale Scepter | 10 Adamantite/Titanium Bar, 8 Soul of Light |

## Infinito (Infinity Mage)

- **Mana Spark** → Starlit Wand → Recursion Scepter → Loopstaff → Codex of the Infinite
- **Wellspring Tome** → Arcane Siphon → Boundless Orb → *se une en Codex of the Infinite*
- **Revenite Scepter** → Nullsteel Scepter

### Lo que pide cada una además de la anterior

| Se hace | Con | Y |
|---|---|---|
| Starlit Wand | Mana Spark | 6 Fallen Star, 6 Sapphire |
| Recursion Scepter | Starlit Wand | 10 Hallowed Bar, 8 Soul of Sight |
| Loopstaff | Recursion Scepter | 10 Chlorophyte Bar, 6 Ectoplasm |
| Codex of the Infinite | Loopstaff + Boundless Orb | 10 Luminite Bar, 8 Fragment Nebula |
| Arcane Siphon | Wellspring Tome | 8 Soul of Light, 8 Soul of Night, 8 Crystal Shard |
| Boundless Orb | Arcane Siphon | 10 Spectre Bar, 8 Nullsteel Bar |
| Nullsteel Scepter | Revenite Scepter | 10 Nullsteel Bar |

## Maldiciones (Cursed Mage)

- **Initiate's Grimoire** → Forbidden Tome → Abyssal Codex → Tome of the Abyss → Book of Collapse → Necronomicon of Eternia
- *desde Initiate's Grimoire* → Grimoire of Sin
- **Void Rod** → Cursed Staff → Scepter of the End → *se une en Necronomicon of Eternia*
- **Eclipse Staff** → Doom Orb

### Lo que pide cada una además de la anterior

| Se hace | Con | Y |
|---|---|---|
| Forbidden Tome | Initiate's Grimoire | 6 Demonite/Crimtane Bar, 6 Shadow Scale/Tissue Sample |
| Abyssal Codex | Forbidden Tome | 10 Hellstone Bar, 8 Obsidian |
| Tome of the Abyss | Abyssal Codex | 10 Adamantite/Titanium Bar, 10 Soul of Night |
| Book of Collapse | Tome of the Abyss | 10 Chlorophyte Bar, 8 Soul of Fright |
| Necronomicon of Eternia | Book of Collapse + Scepter of the End | 12 Luminite Bar, 8 Fragment Nebula |
| Grimoire of Sin | Initiate's Grimoire | 10 Mythril/Orichalcum Bar, 6 Soul of Night |
| Cursed Staff | Void Rod | 10 Mythril/Orichalcum Bar, 10 Soul of Night |
| Scepter of the End | Cursed Staff | 10 Luminite Bar, 6 Fragment Nebula |
| Doom Orb | Eclipse Staff | 10 Chlorophyte Bar, 8 Soul of Night |

## Arcos (Archer)

- **Training Bow** → Corrupt Hunter → Molten Longbow
- *desde Training Bow* → Crimson Hunter → *se une en Molten Longbow*
- **Hunter's Branch** → Falcon Bow → Mythril Precision Bow → Celestial Horizon → Eternal Horizon
- **Jungle Stinger** → Chlorophyte Sniper Bow
- **Revenite Longbow** → Nullsteel Repeater

### Lo que pide cada una además de la anterior

| Se hace | Con | Y |
|---|---|---|
| Corrupt Hunter | Training Bow | 10 Demonite Bar, 8 Shadow Scale |
| Molten Longbow | Corrupt Hunter o Crimson Hunter | 10 Hellstone Bar |
| Crimson Hunter | Training Bow | 10 Crimtane Bar, 8 Tissue Sample |
| Falcon Bow | Hunter's Branch | 8 Demonite/Crimtane Bar |
| Mythril Precision Bow | Falcon Bow | 10 Mythril/Orichalcum Bar, 6 Soul of Light |
| Celestial Horizon | Mythril Precision Bow | 5 Fragment Solar, 5 Fragment Vortex, 5 Fragment Nebula, 5 Fragment Stardust |
| Eternal Horizon | Celestial Horizon | 12 Luminite Bar, 8 Fragment Solar, 8 Fragment Stardust |
| Chlorophyte Sniper Bow | Jungle Stinger | 10 Chlorophyte Bar |
| Nullsteel Repeater | Revenite Longbow | 10 Nullsteel Bar |

## Armas de fuego (Gunslinger)

- **Scrap Pistol** → Twin Derringer → Mythril Ripper → Suppressor
- **Rattler SMG** → Twin Vortex SMG → Singularity Barrage
- **Chatterbox** → Autoloader → Frost Sweeper
- **Hellfire Repeater** → Chlorophyte Autogun → Spectral Shredder → Vortex Ripper

### Lo que pide cada una además de la anterior

| Se hace | Con | Y |
|---|---|---|
| Twin Derringer | Scrap Pistol | 6 Silver/Tungsten Bar |
| Mythril Ripper | Twin Derringer | 10 Mythril/Orichalcum Bar, 6 Soul of Light |
| Suppressor | Mythril Ripper | 8 Hallowed Bar, 8 Soul of Night |
| Twin Vortex SMG | Rattler SMG | 8 Hallowed Bar, 8 Soul of Sight |
| Singularity Barrage | Twin Vortex SMG | 14 Luminite Bar, 12 Fragment Vortex |
| Autoloader | Chatterbox | 10 Adamantite/Titanium Bar, 8 Soul of Light |
| Frost Sweeper | Autoloader | 8 Hallowed Bar, 8 Soul of Might, 30 Ice Block |
| Chlorophyte Autogun | Hellfire Repeater | 12 Chlorophyte Bar |
| Spectral Shredder | Chlorophyte Autogun | 10 Spectre Bar |
| Vortex Ripper | Spectral Shredder | 14 Fragment Vortex |

## Energía (Energy Gunner)

- **Coil Pistol** → Beam Pistol → Fusion Rifle → Eternia Reactor Cannon
- **Spark Carbine** → Plasma Carbine
- **Tesla Repeater** → Tesla Cannon → Arc Cannon
- **Electromagnetic Rifle** → Ion Rifle → Quantum Rifle → Singularity Rifle
- **Railgun Prototype** → Railgun Mk II → Stellar Railgun
- **Experimental Plasma Shotgun** → Plasma Shotgun
- **Experimental Photon Rifle** → Photon Blaster
- **Unstable Plasma Cannon** → Nova Cannon → Antimatter Cannon
- **Pulse Launcher** → Neutron Launcher
- **Laser Rifle** → Hyper Beam → Celestial Beam
- **Pulse SMG** → Pulse Accelerator

### Lo que pide cada una además de la anterior

| Se hace | Con | Y |
|---|---|---|
| Beam Pistol | Coil Pistol | 8 Mythril/Orichalcum Bar, 4 Plasma Core, 8 Soul of Light |
| Fusion Rifle | Beam Pistol | 10 Spectre Bar, 8 Plasma Core, 5 Ancient Battery |
| Eternia Reactor Cannon | Fusion Rifle | 14 Luminite Bar, 16 Fragment Stardust, 12 Ancient Battery |
| Plasma Carbine | Spark Carbine | 8 Mythril/Orichalcum Bar, 8 Energy Crystal |
| Tesla Cannon | Tesla Repeater | 10 Hallowed Bar, 10 Energy Crystal, 8 Soul of Night |
| Arc Cannon | Tesla Cannon | 10 Chlorophyte Bar, 8 Plasma Core, 8 Soul of Fright |
| Ion Rifle | Electromagnetic Rifle | 10 Hallowed Bar, 5 Plasma Core, 8 Soul of Sight |
| Quantum Rifle | Ion Rifle | 12 Chlorophyte Bar, 8 Plasma Core, 4 Ancient Battery |
| Singularity Rifle | Quantum Rifle | 10 Luminite Bar, 14 Fragment Vortex, 10 Ancient Battery |
| Railgun Mk II | Railgun Prototype | 10 Adamantite/Titanium Bar, 2 Plasma Core, 3 Ancient Battery |
| Stellar Railgun | Railgun Mk II | 14 Luminite Bar, 16 Fragment Solar, 12 Ancient Battery |
| Plasma Shotgun | Experimental Plasma Shotgun | 10 Adamantite/Titanium Bar, 4 Plasma Core, 8 Soul of Might |
| Photon Blaster | Experimental Photon Rifle | 10 Chlorophyte Bar, 6 Plasma Core, 5 Ancient Battery |
| Nova Cannon | Unstable Plasma Cannon | 10 Spectre Bar, 8 Plasma Core, 6 Ancient Battery |
| Antimatter Cannon | Nova Cannon | 10 Luminite Bar, 12 Fragment Vortex, 8 Ancient Battery |
| Neutron Launcher | Pulse Launcher | 10 Spectre Bar, 8 Ancient Battery, 8 Plasma Core |
| Hyper Beam | Laser Rifle | 12 Chlorophyte Bar, 12 Plasma Core, 6 Ancient Battery |
| Celestial Beam | Hyper Beam | 10 Luminite Bar, 14 Fragment Nebula, 8 Ancient Battery |
| Pulse Accelerator | Pulse SMG | 10 Chlorophyte Bar, 10 Energy Crystal, 6 Soul of Fright |

## Látigos (Summoner)

- **Training Whip** → Leather Lash → Bloodfang Whip → Feral Lash → Savage Lash → Alpha's Lash
- *desde Leather Lash* → Molten Lash → Fusion Lash → Legion Lash
- *desde Leather Lash* → Beastcaller Whip → Wildmend Lash
- **Thorn Lash**
- **Circuit Lash** → Omega Lash
- **Revenite Lash** → Nullsteel Lash

### Lo que pide cada una además de la anterior

| Se hace | Con | Y |
|---|---|---|
| Leather Lash | Training Whip | 6 Leather, 6 Iron Bar |
| Bloodfang Whip | Leather Lash | 8 Demonite/Crimtane Bar, 6 Shadow Scale/Tissue Sample |
| Feral Lash | Bloodfang Whip | 10 Hallowed Bar, 8 Soul of Might |
| Savage Lash | Feral Lash | 12 Chlorophyte Bar, 6 Ectoplasm |
| Alpha's Lash | Savage Lash | 10 Luminite Bar, 6 Fragment Solar |
| Molten Lash | Leather Lash | 10 Hellstone Bar |
| Fusion Lash | Molten Lash | 6 Mythril/Orichalcum Bar, 6 Soul of Light |
| Legion Lash | Fusion Lash | 10 Luminite Bar, 6 Fragment Nebula |
| Beastcaller Whip | Leather Lash | 8 Mythril/Orichalcum Bar, 4 Leather |
| Wildmend Lash | Beastcaller Whip | 14 Chlorophyte Bar, 2 Life Fruit, 4 Ectoplasm |
| Omega Lash | Circuit Lash | 10 Luminite Bar, 8 Ancient Battery |
| Nullsteel Lash | Revenite Lash | 10 Nullsteel Bar |

## Legión y drones (Summoner)

- **Wisp Lantern** → Spirit Banner → Construct Core → Fusion Matrix → Sentinel Beacon → Phantom Reliquary → Singularity Core
- **Scout Drone Kit** → Tesla Drone Kit → Plasma Drone Kit → Missile Drone Kit → Omega Drone Kit
- *desde Scout Drone Kit* → Repeater Drone Kit → Rail Drone Kit

### Lo que pide cada una además de la anterior

| Se hace | Con | Y |
|---|---|---|
| Spirit Banner | Wisp Lantern | 15 Bone |
| Construct Core | Spirit Banner + Wisp Lantern | 10 Hellstone Bar |
| Fusion Matrix | Construct Core + Spirit Banner | 10 Mythril/Orichalcum Bar, 6 Soul of Light |
| Sentinel Beacon | Fusion Matrix + Construct Core | 12 Hallowed Bar, 8 Soul of Sight |
| Phantom Reliquary | Sentinel Beacon + Fusion Matrix | 10 Spectre Bar |
| Singularity Core | Phantom Reliquary + Sentinel Beacon | 12 Luminite Bar, 8 Fragment Nebula |
| Tesla Drone Kit | Scout Drone Kit | 1 Drone Chassis, 1 Servo Core, 1 Command Chip, 4 Plasma Core |
| Plasma Drone Kit | Tesla Drone Kit | 1 Drone Chassis, 1 Servo Core, 1 Command Chip, 4 Plasma Core, 8 Mythril/Orichalcum Bar |
| Missile Drone Kit | Plasma Drone Kit | 2 Drone Chassis, 1 Servo Core, 2 Command Chip, 10 Ancient Battery, 8 Chlorophyte Bar, 6 Ectoplasm |
| Omega Drone Kit | Missile Drone Kit | 1 Drone Chassis, 1 Servo Core, 1 Command Chip, 8 Ancient Battery, 10 Luminite Bar |
| Repeater Drone Kit | Scout Drone Kit | 1 Drone Chassis, 1 Servo Core, 1 Command Chip, 10 Energetic Fragment |
| Rail Drone Kit | Repeater Drone Kit | 2 Drone Chassis, 1 Servo Core, 1 Command Chip, 6 Ancient Battery, 8 Hallowed Bar |

## Grimorios (Necromancer)

- **Grimoire of Death** → Commander's Grimoire → Titan Grimoire → Dead King's Grimoire
- *desde Grimoire of Death* → Arcane Grimoire → Void Grimoire
- *desde Grimoire of Death* → Grimoire of Sacrifice → Swarm Grimoire
- *desde Grimoire of Death* → War Grimoire → Plague Grimoire
- *desde Grimoire of Death* → Lich Grimoire

### Lo que pide cada una además de la anterior

| Se hace | Con | Y |
|---|---|---|
| Commander's Grimoire | Grimoire of Death | 5 Feather |
| Titan Grimoire | Commander's Grimoire | 8 Adamantite/Titanium Bar, 10 Soul of Might |
| Dead King's Grimoire | Titan Grimoire | 10 Hallowed Bar, 8 Soul of Fright, 8 Soul of Might, 8 Soul of Sight |
| Arcane Grimoire | Grimoire of Death | 8 Fallen Star |
| Void Grimoire | Arcane Grimoire | 8 Adamantite/Titanium Bar, 10 Soul of Fright |
| Grimoire of Sacrifice | Grimoire of Death | 1 Life Crystal |
| Swarm Grimoire | Grimoire of Sacrifice | 8 Mythril/Orichalcum Bar, 10 Soul of Light |
| War Grimoire | Grimoire of Death | 8 Rotten Chunk |
| Plague Grimoire | War Grimoire | 8 Mythril/Orichalcum Bar, 8 Cursed Flame |
| Lich Grimoire | Grimoire of Death | 8 Mythril/Orichalcum Bar, 10 Soul of Night |

## Armaduras

- **Soulstone** → Animite → Revenite
- **Wraithite** → Aetherium → Nullsteel
- **Steelbound** → Hemocarnage → Gorewrought → Carnifex
- *desde Steelbound* → Ironknuckle → Ironchain → Titanfist
- *desde Steelbound* → Wardplate → Aegis Bulwark → Rampart
- **Emberweave** → Attuner → Prismatic → Quintessence
- *desde Emberweave* → Manaweave → Everflow → Boundless
- **Ritualist** → Hexbinder → Blightweave → Ruinsworn
- **Hunters Garb** → Coilwright → Reactor Suit → Fusion Exo
- *desde Hunters Garb* → Duelist → Gunslinger Rig → Marshal
- *desde Hunters Garb* → Stalker → Hawkeye Garb → Sunhawk
- **Packmaster** → Herald → Legion Regalia → Ascendant
- *desde Packmaster* → Salvager → Exoframe → Dreadnought
- *desde Packmaster* → Wildstalker → Alphahide → Primeval
- **Lich Regalia**

### Lo que pide cada una además de la anterior

| Se hace | Con | Y |
|---|---|---|
| Animite | Soulstone | 7 Animite Bar (el casco) |
| Revenite | Animite | 8 Revenite Bar (el casco) |
| Aetherium | Wraithite | 8 Aetherium Bar (el casco) |
| Nullsteel | Aetherium | 10 Nullsteel Bar (el casco) |
| Hemocarnage | Steelbound | 8 Adamantite/Titanium Bar, 6 Soul of Night (el casco) |
| Gorewrought | Hemocarnage | 8 Hallowed Bar, 8 Soul of Fright (el casco) |
| Carnifex | Gorewrought | 4 Beetle Husk, 6 Nullsteel Bar, 6 Soul of Fright (el casco) |
| Ironknuckle | Steelbound | 8 Adamantite/Titanium Bar, 6 Soul of Night (el casco) |
| Ironchain | Ironknuckle | 8 Hallowed Bar, 8 Soul of Might (el casco) |
| Titanfist | Ironchain | 4 Beetle Husk, 6 Nullsteel Bar, 6 Soul of Might (el casco) |
| Wardplate | Steelbound | 8 Adamantite/Titanium Bar, 6 Soul of Night (el casco) |
| Aegis Bulwark | Wardplate | 8 Hallowed Bar, 8 Soul of Might (el casco) |
| Rampart | Aegis Bulwark | 4 Beetle Husk, 6 Nullsteel Bar, 6 Soul of Might (el casco) |
| Attuner | Emberweave | 7 Adamantite/Titanium Bar, 6 Soul of Light (el casco) |
| Prismatic | Attuner | 8 Hallowed Bar, 8 Soul of Light (el casco) |
| Quintessence | Prismatic | 6 Spectre Bar, 6 Nullsteel Bar, 6 Soul of Sight (el casco) |
| Manaweave | Emberweave | 7 Adamantite/Titanium Bar, 6 Soul of Night (el casco) |
| Everflow | Manaweave | 8 Hallowed Bar, 8 Soul of Light (el casco) |
| Boundless | Everflow | 6 Spectre Bar, 6 Nullsteel Bar, 6 Soul of Might (el casco) |
| Hexbinder | Ritualist | 7 Adamantite/Titanium Bar, 6 Soul of Night (el casco) |
| Blightweave | Hexbinder | 8 Spectre Bar, 10 Soul of Night (el casco) |
| Ruinsworn | Blightweave | 6 Spectre Bar, 6 Nullsteel Bar, 6 Soul of Fright (el casco) |
| Coilwright | Hunters Garb | 7 Adamantite/Titanium Bar, 4 Energy Crystal, 6 Soul of Light (el casco) |
| Reactor Suit | Coilwright | 7 Chlorophyte Bar, 8 Plasma Core, 5 Ancient Battery (el casco) |
| Fusion Exo | Reactor Suit | 6 Shroomite Bar, 6 Nullsteel Bar, 4 Plasma Core (el casco) |
| Duelist | Hunters Garb | 7 Adamantite/Titanium Bar, 6 Soul of Light (el casco) |
| Gunslinger Rig | Duelist | 8 Chlorophyte Bar, 8 Soul of Might (el casco) |
| Marshal | Gunslinger Rig | 6 Shroomite Bar, 6 Nullsteel Bar, 6 Soul of Fright (el casco) |
| Stalker | Hunters Garb | 7 Adamantite/Titanium Bar, 6 Soul of Night (el casco) |
| Hawkeye Garb | Stalker | 8 Chlorophyte Bar, 8 Soul of Sight (el casco) |
| Sunhawk | Hawkeye Garb | 6 Shroomite Bar, 6 Nullsteel Bar, 6 Soul of Flight (el casco) |
| Herald | Packmaster | 7 Adamantite/Titanium Bar, 8 Silk, 6 Soul of Light (el casco) |
| Legion Regalia | Herald | 7 Chlorophyte Bar, 8 Soul of Light (el casco) |
| Ascendant | Legion Regalia | 4 Beetle Husk, 6 Nullsteel Bar, 6 Soul of Sight (el casco) |
| Salvager | Packmaster | 7 Adamantite/Titanium Bar, 8 Damaged Circuit, 6 Soul of Night (el casco) |
| Exoframe | Salvager | 7 Chlorophyte Bar, 3 Drone Chassis, 3 Command Chip (el casco) |
| Dreadnought | Exoframe | 4 Beetle Husk, 6 Nullsteel Bar, 6 Soul of Fright (el casco) |
| Wildstalker | Packmaster | 6 Leather, 6 Soul of Night, 2 Griffin Feather (el casco) |
| Alphahide | Wildstalker | 7 Chlorophyte Bar, 2 Manticore Spine (el casco) |
| Primeval | Alphahide | 4 Beetle Husk, 1 Hydra Scale, 6 Soul of Might (el casco) |

Aparte: Tamer's Whistle (se hace de madera y no mejora: llama a tus criaturas domadas).
