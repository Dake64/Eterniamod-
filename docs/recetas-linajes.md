# Linajes de recetas (D-083)

> **Se genera** con `node tools/gen_recipe_lines.js` leyendo las recetas del código: no se edita a mano.
> La regla: un arma nueva se hace con la que ya llevas, que se gasta y ocupa el lugar de parte de los lingotes. Lo vigila
> `tests/RecipeLinesSourceSmokeTest.ps1`.

244 de 313 armas y piezas de armadura con receta salen de una anterior del mod. Las demás **empiezan** una línea
(la primera de cada una). En las armaduras, cada pieza sale de la misma pieza del conjunto anterior: casco de casco.

**59 armas piden además un arma de Terraria** (en negrita; D-094), de su misma clase y de su etapa o anterior: el
escudo se queda con la lanza, el libro con otro libro, el arco con el arco. Ocupa el lugar de los lingotes que ella misma
cuesta. Todas se pueden volver a conseguir: se hacen, se compran o salen de cofres y jefes. Donde el mundo da una u otra,
vale cualquiera de las dos.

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
| Molten Gutripper | Hunter's Warblade | **Volcano** |
| Sanguine Cleaver | Molten Gutripper | 10 Adamantite/Titanium Bar |
| Titan's Gutcleaver | Sanguine Cleaver | 8 Beetle Husk, 8 Chlorophyte Bar |
| Silverlight Rapier | Training Blade | 8 Silver/Tungsten Bar |
| Quicksilver Fang | Silverlight Rapier | 10 Mythril/Orichalcum Bar |
| Hallowed Bloodletter | Quicksilver Fang | **Excalibur**, 5 Soul of Might, 5 Soul of Sight, 5 Soul of Fright |
| Crimson Requiem | Hallowed Bloodletter | **Night's Edge**, 1 Broken Hero Sword, 8 Chlorophyte Bar |
| Exsanguinator | Crimson Requiem | **Solar Eruption**, 12 Luminite Bar |
| Corruptor's Ripper | Serrated Iron Blade | **Light's Bane/Blood Butcherer**, 5 Shadow Scale/Tissue Sample |
| Thornrender | (empieza la línea) | **Blade of Grass**, 12 Bee Wax |
| Chlorophyte Hemoblade | Thornrender | **Chlorophyte Saber** |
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
| Hallowed Knuckles | Mythril Brawlers | **Pwnhammer**, 10 Hallowed Bar |
| Nightfall Gauntlets | Hallowed Knuckles | 1 Broken Hero Sword, 6 Hallowed Bar |
| Luminite Knuckles | Nightfall Gauntlets | **Solar Eruption**, 10 Luminite Bar |
| Eternal Fury | Plaguebringer Fists + Luminite Knuckles | 4 Fragment Solar, 4 Fragment Vortex, 4 Fragment Nebula, 4 Fragment Stardust |
| Thornfist Gauntlets | (empieza la línea) | **Thorn Chakram**, 2 Vine |
| Plaguebringer Fists | Thornfist Gauntlets | **Chlorophyte Warhammer**, 6 Beetle Husk |

## Escudos (Guardian)

- **Wooden Shield** → Iron Shield → Holy Shield → Hallowed Bulwark → Nightfall Barrier → Luminite Barrier → Eternal Aegis
- *desde Iron Shield* → Ember Shield → Mythril Bulwark → Plaguebringer Wall → *se une en Eternal Aegis*
- **Glacial Shield**

### Lo que pide cada una además de la anterior

| Se hace | Con | Y |
|---|---|---|
| Iron Shield | Wooden Shield | 10 Iron Bar |
| Holy Shield | Iron Shield | **Spear/Trident**, 6 Gold/Platinum Bar, 10 Fallen Star |
| Hallowed Bulwark | Holy Shield | **Gungnir**, 8 Soul of Light |
| Nightfall Barrier | Hallowed Bulwark | 1 Broken Hero Sword, 6 Hallowed Bar |
| Luminite Barrier | Nightfall Barrier | **Daybreak**, 10 Luminite Bar |
| Eternal Aegis | Plaguebringer Wall + Luminite Barrier | 4 Fragment Solar, 4 Fragment Vortex, 4 Fragment Nebula, 4 Fragment Stardust |
| Ember Shield | Iron Shield | 10 Hellstone Bar |
| Mythril Bulwark | Ember Shield | **Mythril/Orichalcum Halberd** |
| Plaguebringer Wall | Mythril Bulwark | **Chlorophyte Partisan**, 6 Beetle Husk |
| Glacial Shield | (empieza la línea) | **Ice Blade/Ice Boomerang**, 50 Ice Block |

## Bastones (Elementalist)

- **Apprentice Wand**
- **Ember Spark** → Magma Tome → Phoenix Staff → Grimoire of the Four Elements → Heart of Gaia
- **Gale Scepter** → Storm Orb → *se une en Grimoire of the Four Elements*
- **Glacial Scepter** → *se une en Grimoire of the Four Elements*

### Lo que pide cada una además de la anterior

| Se hace | Con | Y |
|---|---|---|
| Magma Tome | Ember Spark | **Wand of Sparking/Frosting**, 12 Hellstone Bar |
| Phoenix Staff | Magma Tome | **Flower of Fire/Flamelash**, 6 Mythril/Orichalcum Bar |
| Grimoire of the Four Elements | Phoenix Staff + Glacial Scepter + Storm Orb | 1 Hurricane Staff, 1 Seismic Scepter |
| Heart of Gaia | Grimoire of the Four Elements | **Nebula Arcanum**, 15 Luminite Bar |
| Storm Orb | Gale Scepter | **Thunder Zapper/Nimbus Rod**, 6 Adamantite/Titanium Bar, 8 Soul of Light |
| Glacial Scepter | (empieza la línea) | **Ice Rod**, 8 Adamantite/Titanium Bar |

## Infinito (Infinity Mage)

- **Mana Spark** → Starlit Wand → Recursion Scepter → Loopstaff → Codex of the Infinite
- **Wellspring Tome** → Arcane Siphon → Boundless Orb → *se une en Codex of the Infinite*
- **Revenite Scepter** → Nullsteel Scepter

### Lo que pide cada una además de la anterior

| Se hace | Con | Y |
|---|---|---|
| Starlit Wand | Mana Spark | **Sapphire/Emerald Staff**, 6 Fallen Star |
| Recursion Scepter | Starlit Wand | **Rainbow Rod**, 6 Hallowed Bar |
| Loopstaff | Recursion Scepter | 10 Chlorophyte Bar, 6 Ectoplasm |
| Codex of the Infinite | Loopstaff + Boundless Orb | **Nebula Blaze**, 10 Luminite Bar |
| Wellspring Tome | (empieza la línea) | **Ruby/Diamond Staff**, 8 Hellstone Bar, 10 Fallen Star |
| Arcane Siphon | Wellspring Tome | **Crystal Storm**, 8 Soul of Night |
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
| Forbidden Tome | Initiate's Grimoire | **Vilethorn/Crimson Rod**, 6 Shadow Scale/Tissue Sample |
| Abyssal Codex | Forbidden Tome | **Water Bolt/Book of Skulls/Demon Scythe**, 10 Hellstone Bar |
| Tome of the Abyss | Abyssal Codex | **Cursed Flames/Golden Shower**, 8 Adamantite/Titanium Bar |
| Book of Collapse | Tome of the Abyss | 10 Chlorophyte Bar, 8 Soul of Fright |
| Necronomicon of Eternia | Book of Collapse + Scepter of the End | **Nebula Arcanum**, 12 Luminite Bar |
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
| Corrupt Hunter | Training Bow | **Demon Bow**, 8 Shadow Scale |
| Molten Longbow | Corrupt Hunter o Crimson Hunter | **Molten Fury** |
| Crimson Hunter | Training Bow | **Tendon Bow**, 8 Tissue Sample |
| Falcon Bow | Hunter's Branch | **Gold/Platinum Bow**, 5 Demonite/Crimtane Bar |
| Mythril Precision Bow | Falcon Bow | **Mythril/Orichalcum Repeater**, 6 Soul of Light |
| Celestial Horizon | Mythril Precision Bow | **Daedalus Stormbow**, 5 Fragment Solar, 5 Fragment Vortex, 5 Fragment Nebula, 5 Fragment Stardust |
| Eternal Horizon | Celestial Horizon | **Phantasm**, 12 Luminite Bar, 8 Fragment Stardust |
| Chlorophyte Sniper Bow | Jungle Stinger | **Chlorophyte Shotbow** |
| Nullsteel Repeater | Revenite Longbow | 10 Nullsteel Bar |

## Armas de fuego (Gunslinger)

- **Scrap Pistol** → Twin Derringer → Mythril Ripper → Suppressor
- **Rattler SMG** → Twin Vortex SMG → Singularity Barrage
- **Chatterbox** → Autoloader → Frost Sweeper
- **Hellfire Repeater** → Chlorophyte Autogun → Spectral Shredder → Vortex Ripper

### Lo que pide cada una además de la anterior

| Se hace | Con | Y |
|---|---|---|
| Twin Derringer | Scrap Pistol | **Flintlock Pistol**, 6 Silver/Tungsten Bar |
| Mythril Ripper | Twin Derringer | **Phoenix Blaster**, 6 Mythril/Orichalcum Bar, 6 Soul of Light |
| Suppressor | Mythril Ripper | 8 Hallowed Bar, 8 Soul of Night |
| Twin Vortex SMG | Rattler SMG | **Minishark**, 8 Hallowed Bar, 8 Soul of Sight |
| Singularity Barrage | Twin Vortex SMG | 14 Luminite Bar, 12 Fragment Vortex |
| Chatterbox | (empieza la línea) | **Boomstick**, 8 Gold/Platinum Bar, 1 Illegal Gun Parts |
| Autoloader | Chatterbox | **Shotgun**, 6 Adamantite/Titanium Bar, 8 Soul of Light |
| Frost Sweeper | Autoloader | 8 Hallowed Bar, 8 Soul of Might, 30 Ice Block |
| Hellfire Repeater | (empieza la línea) | **Musket/The Undertaker**, 10 Hellstone Bar |
| Chlorophyte Autogun | Hellfire Repeater | 12 Chlorophyte Bar |
| Spectral Shredder | Chlorophyte Autogun | 10 Spectre Bar |
| Vortex Ripper | Spectral Shredder | **Vortex Beater** |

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
| Coil Pistol | (empieza la línea) | **Flintlock Pistol**, 8 Energetic Fragment, 5 Damaged Circuit |
| Beam Pistol | Coil Pistol | 8 Mythril/Orichalcum Bar, 4 Plasma Core, 8 Soul of Light |
| Fusion Rifle | Beam Pistol | 10 Spectre Bar, 8 Plasma Core, 5 Ancient Battery |
| Eternia Reactor Cannon | Fusion Rifle | 14 Luminite Bar, 16 Fragment Stardust, 12 Ancient Battery |
| Plasma Carbine | Spark Carbine | 8 Mythril/Orichalcum Bar, 8 Energy Crystal |
| Tesla Cannon | Tesla Repeater | 10 Hallowed Bar, 10 Energy Crystal, 8 Soul of Night |
| Arc Cannon | Tesla Cannon | 10 Chlorophyte Bar, 8 Plasma Core, 8 Soul of Fright |
| Ion Rifle | Electromagnetic Rifle | 10 Hallowed Bar, 5 Plasma Core, 8 Soul of Sight |
| Quantum Rifle | Ion Rifle | 12 Chlorophyte Bar, 8 Plasma Core, 4 Ancient Battery |
| Singularity Rifle | Quantum Rifle | **Vortex Beater**, 10 Luminite Bar, 10 Ancient Battery |
| Railgun Mk II | Railgun Prototype | 10 Adamantite/Titanium Bar, 2 Plasma Core, 3 Ancient Battery |
| Stellar Railgun | Railgun Mk II | 14 Luminite Bar, 16 Fragment Solar, 12 Ancient Battery |
| Plasma Shotgun | Experimental Plasma Shotgun | **Onyx Blaster**, 5 Adamantite/Titanium Bar, 4 Plasma Core, 8 Soul of Might |
| Experimental Photon Rifle | (empieza la línea) | **Space Gun**, 8 Energy Crystal, 5 Plasma Core |
| Photon Blaster | Experimental Photon Rifle | 10 Chlorophyte Bar, 6 Plasma Core, 5 Ancient Battery |
| Nova Cannon | Unstable Plasma Cannon | **Super Star Shooter**, 8 Spectre Bar, 8 Plasma Core, 6 Ancient Battery |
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
| Feral Lash | Bloodfang Whip | **Durendal**, 8 Soul of Might |
| Savage Lash | Feral Lash | 12 Chlorophyte Bar, 6 Ectoplasm |
| Alpha's Lash | Savage Lash | 10 Luminite Bar, 6 Fragment Solar |
| Molten Lash | Leather Lash | 10 Hellstone Bar |
| Fusion Lash | Molten Lash | 6 Mythril/Orichalcum Bar, 6 Soul of Light |
| Legion Lash | Fusion Lash | 10 Luminite Bar, 6 Fragment Nebula |
| Beastcaller Whip | Leather Lash | **Spinal Tap**, 8 Mythril/Orichalcum Bar |
| Wildmend Lash | Beastcaller Whip | 14 Chlorophyte Bar, 2 Life Fruit, 4 Ectoplasm |
| Thorn Lash | (empieza la línea) | **Snapthorn**, 4 Vine |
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
| Construct Core | Spirit Banner + Wisp Lantern | **Imp Staff** |
| Fusion Matrix | Construct Core + Spirit Banner | **Spider Staff**, 6 Mythril/Orichalcum Bar, 6 Soul of Light |
| Sentinel Beacon | Fusion Matrix + Construct Core | **Optic Staff** |
| Phantom Reliquary | Sentinel Beacon + Fusion Matrix | 10 Spectre Bar |
| Singularity Core | Phantom Reliquary + Sentinel Beacon | **Stardust Cell Staff**, 12 Luminite Bar |
| Tesla Drone Kit | Scout Drone Kit | 1 Drone Chassis, 1 Servo Core, 1 Command Chip, 4 Plasma Core |
| Plasma Drone Kit | Tesla Drone Kit | 1 Drone Chassis, 1 Servo Core, 1 Command Chip, 4 Plasma Core, 8 Mythril/Orichalcum Bar |
| Missile Drone Kit | Plasma Drone Kit | 2 Drone Chassis, 1 Servo Core, 2 Command Chip, 10 Ancient Battery, 8 Chlorophyte Bar, 6 Ectoplasm |
| Omega Drone Kit | Missile Drone Kit | 1 Drone Chassis, 1 Servo Core, 1 Command Chip, 8 Ancient Battery, 10 Luminite Bar |
| Repeater Drone Kit | Scout Drone Kit | **Minishark**, 1 Drone Chassis, 1 Servo Core, 1 Command Chip |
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
