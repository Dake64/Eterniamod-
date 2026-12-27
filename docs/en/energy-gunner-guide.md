# Energy Gunner guide

A complete guide to playing the Energy Gunner from scratch, as if you were watching a video of how
it is played. Every number comes from the code as of this guide; if the balance changes, check them.

> Status on 2026-12-05: **FINISHED (out in 0.10)**, rebuilt from the ground up on the owner's design
> -- **the heat is spent** -- and balanced in simulated fights. Nobody has played it yet: whatever
> needs fixing, the people who play it will say. Up to 0.9 its heat was a thermostat (more damage
> between 70 and 99%) and it had nothing on the skill key.

---

## 1. What you are

The Energy Gunner **charges and discharges.** Its energy weapons use no ammo: every shot **heats**
the weapon and **stores its damage** in that heat. With the skill key you let it all out at once as
**the DISCHARGE**: a **ray** that pierces everything in a line and pays back what you stored. Your
identity is: **fire -> watch the heat climb -> discharge just before you burn.**

- **The heat** (§4): it climbs with every shot and keeps its damage; stop firing and it cools, and
  what it stored cools with it. At 100% you **overheat**: it burns you and locks the weapon.
- **The Discharge** (§5): the skill key, from **30%** heat. All the heat leaves as a ray and drops
  to 0. **No fixed cooldown: the heat is the cost.**
- **Three tiers** (§6): the Discharge; after Plantera, **the red line** (a Discharge at 90% or more is
  an **OVERLOAD**); after the Moon Lord, the ray lasts longer, **follows your cursor**, and an overheat
  no longer locks.
- **The signatures** (§10): each of your 21 weapons does something of its own (and some change your
  Discharge).
- On promotion you also get a flat **+12% ranged damage** and **+5% crit**.
- You see all of it: over your head, **the heat bar** with a **gold mark** (ready, at 30%) and **the
  red line** (at 90%, dim until Plantera), and a readout of what it will pay: **DISCHARGE 306** or
  **OVERLOAD 459**.

## 2. How you become an Energy Gunner

**Before hardmode you are NOT an Energy Gunner** -- you are a base Ranger. You become one by
**killing the Wall of Flesh at level 20**, and the subclass is decided by your **highest affinity**
among the Ranger's (**Energy**, Bow, Gun, Music).

- To come out an Energy Gunner, your **Energy affinity** must be the highest: raise it with the
  **Energy branch** of the tree.
- Before the Wall, talk to the **Eternal -> "Read my soul"**: it tells you which subclass you lean to.
- On promotion you receive the **Energy Sidearm** (32 / 20 ticks): your first energy weapon. **It
  pings and says "READY"** the moment your heat is enough to Discharge: it teaches you the key.
- The heat and the Discharge arrive on promotion. The mod's energy weapons can be crafted from the
  start of hardmode.

## 3. ⚙️ Required setup (don't skip it)

tModLoader **does not bind the keys for you**. Go to `Esc -> Controls` and check:

- **"Class Skill"** -- the Discharge. If it is blank, bind a key (Q, for example). *(It is everyone's
  #1 mistake.)*

The **P** key opens your menu (Soul / Stats / Passives / Codex in tabs).

## 4. The heat

**The six rules:**

1. **Only energy weapons heat** (the mod's 21 and the Energy Sidearm). Vanilla's and the
   Gunslinger's do not. There is no lock: you can carry any weapon.
2. **Every shot stores its damage** in the heat (the weapon's damage with your bonuses, every bolt:
   the shotgun stores its five pellets).
3. **Every one of your weapons fills in about 5 seconds of steady fire**, fast or slow (the ones that
   "run hot", sooner). So you Discharge about as often with any of them.
4. **Stop firing for half a second and the heat cools** (100 to 0 in about 3 seconds), and what it
   stored cools in the same proportion: the Discharge pays for the heat you still **have**.
5. **Holding the heat gives little:** fire rate only, **+5%** from 40% and **+10%** from 70%. The big
   damage is in the Discharge.
6. **At 100% you overheat:** it deals you **30 damage**, sets you on fire for 3 s, and the weapon is
   **locked** until it cools to 30% (60% after Plantera; after the Moon Lord it no longer locks: it
   vents to 40% and you keep firing, but it still burns).

> Someone who **never** presses the key overheats again and again and loses about **half** their
> damage before the Moon Lord. The key is not an extra: it is the subclass.

## 5. The skill key -- the DISCHARGE

- It needs **30%** heat (25% with Capacitor; 20% with the Coilwright set; never under 10%). If you
  are short, it says **DISCHARGE AT 30%** and spends nothing.
- **All the heat leaves as a ray** fifty tiles long, straight from your hand: it pierces every foe in
  the line and **stops at walls**. It lasts **1 second** and strikes **6 times** (one every 10 ticks).
- **It pays 20% of what the heat stored**, split over those 6 strikes. It never crits, so the bar's
  figure is exact (on a foe that stays in the ray, minus its defense).
- **A longer ray strikes more times**, every strike as strong: the Moon Lord's (1.5 s, 9 strikes) pays
  half again; Long Exposure and the Laser Rifle, a third more.
- **Your weapons keep firing while the ray is out**, and the heat they build is already your next
  Discharge.
- The heat drops to **0** (to 15% with Afterglow), and what it stored too.
- **The rhythm:** a Discharge every 4-5 seconds of steady fire. The ideal moment is **just before the
  shot that would overheat you**; after Plantera, that is already **past the red line**.

## 6. The 3 tiers of your mechanic (they grow with the world)

| Tier | When | What changes |
|---|---|---|
| **AWAKENED** | On awakening (the Wall) | The Discharge. Overheated: locked until 30%. |
| **DEEPENED** | When **Plantera** dies | **The red line (90%):** a Discharge there or higher is an **OVERLOAD**: it pays **x1.5** and its line **keeps burning for 3 s** (a tenth of a strike every half second to whatever stands on it). Overheated: freed at 60%. The Discharge pays 10% more. |
| **PERFECTED** | When the **Moon Lord** dies | An overheat **no longer locks** (it vents to 40%; it still burns). The ray lasts **1.5 s** (9 strikes) and **follows your cursor**. The Discharge pays 20% more. |

> 🔔 When Plantera (and later the Moon Lord) dies, about two seconds later the Awakening ceremony
> plays again with **YOUR MECHANIC DEEPENS** and what you gained.

## 7. The passive tree (Energy branch)

Nineteen nodes in a chain and the keystone. Each gives **a bonus to any Ranger** and **a turn of the
Discharge for the Energy Gunner**:

| Node | Cost | Any Ranger | The Energy Gunner |
|---|---|---|---|
| **Heat Sink** | 1 | +4% ranged damage | the heat waits 1 s more before it cools |
| **Capacitor** | 1 | +4% ranged speed | the Discharge is ready from 25% |
| **Focused Lens** | 2 | +10% crit | the ray is a third wider |
| **Thermal Feedback** | 2 | +6% ranged damage | your shots heat 15% more |
| **Overclock** | 3 | +8% ranged speed | the hot zone's fire rate starts at 30% |
| **Refractory Lining** | 3 | +6 defense | an overheat burns a third less |
| **Expanded Core** | 3 | +5% ranged damage | +20 max heat (more stored damage fits) |
| **Scorch** | 4 | +10% crit | the Discharge sets foes on fire for 4 s |
| **Afterglow** | 4 | +5% ranged damage | the Discharge leaves you at 15%, not 0 |
| **Long Exposure** | 4 | +5% ranged damage | the ray lasts a third longer and strikes a third more |
| **Chain Reaction** | 5 | +20 life | every foe the Discharge kills gives you back 10% heat |
| **Red Zone** | 5 | +4% crit | the red line starts at 85% (from Plantera) |
| **Plasma Conduits** | 5 | +5 armor penetration | the ray goes through walls |
| **Emergency Vent** | 6 | +20 life | an overheat frees the weapon 25% sooner |
| **Overload Coil** | 6 | +5% ranged damage | the Overload hits x1.75, not x1.5 |
| **Lingering Charge** | 6 | +4% crit | for 3 s after the ray, your energy shots hit 15% harder (and fly bigger) |
| **Burning Ground** | 7 | +5% ranged damage | the burning line lasts and burns twice as much |
| **Pressure Valve** | 7 | +20 life | an overheat strikes the foes within 14 tiles for 10% of what the heat held |
| **Twin Coils** | 7 | +5% ranged damage | the Discharge fires a second, thin ray at the nearest foe at least 10° off the first (40% of each strike) |
| **MELTDOWN** (keystone) | 8 | -- | at 100%, instead of locking, a free Discharge fires by itself, and it is **always** an Overload (even before Plantera), with its burning line; the burn still hurts |

(The 8 old nodes -- Energy Core, Overcharge, Plasma Reactor... -- and the Overcharged Core keystone
were retired in 0.10: whoever had them gets their points back.)

## 8. Stats -- what to raise

**Energy affinity first** (it decides the subclass). Then **Power** (more damage a shot: more stored
damage **and** a bigger Discharge), **Precision** (crit: your shots do crit, though the ray does not)
and **Vitality** (overheating burns). **Focus does nothing for you**: it is mana.

## 9. Armour and accessories

**Armour:** a ladder: each of your sets **is made from the one before**. The pieces serve any
Ranger; the bonus of all three, from the second set on, only works as an Energy Gunner. The six made
of the mod's metals (Soulstone, Animite, Revenite, Wraithite, Aetherium and Nullsteel) serve **any
class**:

| When | Set | Defense | The pieces | With all three | Made of |
|---|---|---|---|---|---|
| From the start | **Soulstone** | 10 | +2% critical chance / +2% damage / +5% movement speed | +6% damage for your Soul's class | 33 Soulstone Bar |
| From the start | **Animite** | 16 | +4% critical chance / +4% damage / +8% movement speed | +10% damage for your Soul's class, and +2 defense | the Soulstone set + 27 Animite Bar |
| The evil biome, the jungle, the Underworld | **Revenite** | 22 | +6% critical chance / +6% damage / +10% movement speed | +14% damage and +5% crit for your Soul's class, and +4 defense | the Animite set + 33 Revenite Bar |
| After Skeletron | **Hunter's** | 17 | +6% ranged critical strike chance / +8% ranged damage / +6% ranged speed and +8% movement speed | Concentration charges 30% faster | 105 Bone + 90 Cobweb |
| Early hardmode | **Coilwright** | 27 | +6% ranged damage and +4% ranged critical strike chance / +8% ranged damage and +4% ranged critical strike chance / +4% ranged critical strike chance and +8% movement speed | The Discharge is ready with 10% less heat, and as your heat cools, what it stored cools half as fast | the Hunter's set + 25 Adamantite/Titanium Bar + 15 Energy Crystal + 20 Soul of Light |
| Early hardmode | **Wraithite** | 36 | +6% critical chance / +7% damage / +3% crit and +10% movement speed | +16% damage for your Soul's class, and +4 defense | 48 Wraithite Bar |
| Early hardmode | **Aetherium** | 46 | +8% critical chance / +9% damage / +4% damage and +12% movement speed | +22% damage and +6% crit for your Soul's class, and +6 defense | the Wraithite set + 33 Aetherium Bar |
| After the mechanical bosses | **Reactor** | 39 | +10% ranged critical strike chance / +14% ranged damage / +6% ranged speed and +8% movement speed | Your energy shots heat 15% less, so more of them fit in the heat, and the Discharge pays 20% more | the Coilwright set + 26 Chlorophyte Bar + 30 Plasma Core + 19 Ancient Battery |
| After the mechanical bosses | **Nullsteel** | 58 | +10% critical chance / +12% damage / +5% damage and +14% movement speed | +30% damage and +10% crit for your Soul's class, and +8 defense | the Aetherium set + 40 Nullsteel Bar |
| After Plantera | **Fusion Exo** | 43 | +12% ranged damage and +6% ranged critical strike chance / +14% ranged damage and +4% ranged critical strike chance / +8% ranged critical strike chance and +10% movement speed | The red line starts 10% lower, and an OVERLOAD multiplies by 0.25 more | the Reactor set + 21 Shroomite Bar + 21 Nullsteel Bar + 15 Plasma Core |

**Accessories -- the reactor family:** they fuse, and a fused piece gives what its parts gave in
**one slot** plus a gift of its own (and is not worn beside what it absorbed). The table ends with
the ones that serve your whole class:

```
Coolant Rig ─┬─ Heat Sink Array ─────┐
             └─ Refractory Plating ──┴─ Arc Condenser ─┐
Eternal Sight ─────────────────────────────────────────┴─ Covenant of the Reactor
```

| Accessory | What it does | Made of |
|---|---|---|
| **Coolant Rig** | +4% ranged critical strike chance. Energy Gunner: your energy shots heat 10% less, so more of them fit before the red | 12 Energetic Fragment + 8 Damaged Circuit + 1 Shackle |
| **Heat Sink Array** | +10% ranged critical strike chance. Energy Gunner: your energy shots heat 10% less, and as your heat cools, what it stored cools 25% slower | **Coolant Rig** + 1 Ranger Emblem + 8 Ancient Battery |
| **Refractory Plating** | +4% ranged critical strike chance and +6 defense. Energy Gunner: your energy shots heat 10% less, and an overheat burns half as much | **Coolant Rig** + 1 Obsidian Shield + 6 Hallowed Bar |
| **Arc Condenser** | +10% ranged critical strike chance and +6 defense. Energy Gunner: your energy shots heat 10% less; as your heat cools, what it stored cools 25% slower; an overheat burns half as much. The Discharge pays 15% more | **Heat Sink Array** + **Refractory Plating** + 10 Shroomite Bar |
| **Covenant of the Reactor** | +14% ranged damage, +18% ranged critical strike chance and +6 defense. Energy Gunner: your energy shots heat 23.5% less; as your heat cools, what it stored cools 25% slower; an overheat burns half as much; the Discharge pays 45% more | **Arc Condenser** + **Eternal Sight** + 8 Luminite Bar |
| **Soul of the Hunt** | For any Ranger. +6% ranged damage, +3% crit, +5% move speed | 8 Leather + 12 Feather + 8 Iron/Lead Bar, or sold by the Eternal |
| **Chainstring** | For any Ranger. +6% ranged damage, +4% ranged crit. When you are hit, it pulls taut: your next shot within 3 seconds deals 50% more damage, and an arrow or bullet pierces every enemy | Dropped by Prototype-01 (always) |
| **Eternal Sight** | The Ranger's capstone. +14% ranged damage and +8% ranged critical strike chance. It feeds all three Ranger mechanics at once:. Energy Gunner: your energy shots heat 15% less, and the Discharge pays 10% more. Archer: Concentration fills 30% faster, and Perfect Shots hit 15% harder. Gunslinger: weak points look 15% bigger to your bullets, and every verb lasts 10% longer | **Soul of the Hunt** + 1 Avenger Emblem + 12 Luminite Bar |
| **Fletcher's Satchel** | For any Ranger. +4% ranged critical strike chance. 15% chance not to use ammunition. Every eighth shot deals 40% more damage | 8 Leather + 6 Feather + 6 Revenite Bar |
| **Longshot Monocle** | For any Ranger. +8% ranged damage, +4% ranged critical strike chance. 15% chance not to use ammunition, and every eighth shot deals 40% more damage. Your shots deal 1% more damage for every 5 tiles between you and the foe, up to 12% | **Fletcher's Satchel** + 1 Ranger Emblem + 4 Lens + 8 Soul of Light |
| **Ricochet Compass** | For any Ranger. +10% ranged damage, +8% ranged critical strike chance. 15% chance not to use ammunition, every eighth shot deals 40% more, and distance adds up to 12%. A shot that kills leaps on to the nearest foe within 20 tiles with 75% of its damage | **Longshot Monocle** + 6 Beetle Husk + 8 Shroomite Bar |
| **Kestrel Wings** | For any Ranger. Allows flight and slow fall. Hold Down while flying to hover. +6% ranged critical strike chance while you are in the air | 20 Soul of Flight + 15 Feather + 10 Soul of Light |
| **Windreader Wings** | For any Ranger. Allows flight and slow fall. Hold Down while flying to hover. +10% ranged critical strike chance while you are in the air | **Kestrel Wings** + 8 Shroomite Bar + 8 Ectoplasm |
| **Winged Terraspark Boots** | Everything the Terraspark Boots do and everything your wings do, in one slot. Join them with another pair to change their wings: you get back the ones they had | 1 Terraspark Boots + 1 any wings + 5 Soul of Might + 5 Soul of Sight + 5 Soul of Fright |
| **Fourfold Wings** | Four wings, one of each Soul. Allows flight and slow fall, and hovering with Down while flying. Hold Down without flying to dive: the ground breaks where you land, for 170 melee damage within 11 tiles. Out of flight, they drink your mana for 2 more seconds; every minion slot in use adds flight time, up to 1.25 seconds. +10% ranged critical strike chance while you are in the air | **Meteorfall Wings** + 8 Refined Prototype Core + 10 Luminite Bar + 20 Soul of Flight |

**Tonic:** the **Coolant Draught** cools faster, heats 15% less and halves an overheat's burn (it no
longer cancels it: filling to 100% for free would not be a decision).

## 10. Weapons by stage -- the arsenal

Every weapon sits between **0.92x and 1.00x** the vanilla bullet gun of its stage (counting what its
signature adds on a single foe). The quick ones heat little with each shot (the Pulse SMG, 2 of 100)
and the slow ones a lot (the Railgun Mk II, 13). **The lab prototypes**, the ones before the Wall,
take bullets and do not heat: they are any Ranger's.

(The numbers, the recipes and what each one does come out of the game, as of 0.12. **Left** and
**right** are the clicks; **hold** is keeping the button down.)

| When | Weapon | Damage | What it does | How to get it |
|---|---|---|---|---|
| The evil biome, the jungle, the Underworld | **Experimental Plasma Shotgun** | 9 | **Left:** Five blobs of plasma. **Right:** Pump it, up to 3 times: 5 more blobs each | 15 Energetic Fragment + 6 Plasma Core + 10 Energy Crystal |
| The evil biome, the jungle, the Underworld | **Pulse Launcher** | 12 | **Left:** Charges that stick, up to 10. **Right:** Set them all off | 12 Energetic Fragment + 8 Energy Crystal + 3 Plasma Core |
| The evil biome, the jungle, the Underworld | **Experimental Photon Rifle** | 28 | **Left:** Light that bounces off walls and leaves threads. **Right:** Light every thread as a beam | 1 Space Gun + 8 Energy Crystal + 5 Plasma Core |
| After Skeletron | **Spark Carbine** | 11 | **Left:** Moving charges it: charged shots leap. **Right:** Let the charge go as thunder, up to 600% | 8 Energetic Fragment + 6 Damaged Circuit + 8 Iron/Lead Bar |
| After Skeletron | **Tesla Repeater** | 15 | **Left:** A stream of charged beads. **Right:** Nodes in the air that throw the beads as lightning | 12 Energetic Fragment + 8 Damaged Circuit + 4 Energy Crystal |
| After Skeletron | **Coil Pistol** | 20 | **Left:** Shoot a coin out of the air: up to 500%. **Right:** Flip a coin, 3 in the air | 1 Flintlock Pistol + 8 Energetic Fragment + 5 Damaged Circuit |
| After Skeletron | **Electromagnetic Rifle** | 38 | **Left:** Darts make foes north or south, and the two crash. **Right:** Turn the magnets round | 12 Energetic Fragment + 6 Energy Crystal + 10 Damaged Circuit |
| After Skeletron | **Unstable Plasma Cannon** | 68 | **Hold left** to charge, 500% in the red; past it, it goes off in your hands | 12 Energy Crystal + 6 Plasma Core + 10 Damaged Circuit |
| After Skeletron | **Railgun Prototype** | 78 | **Left:** Slow and exact. **Right:** Plant it: 500% through everything | 8 Plasma Core + 12 Energy Crystal + 12 Damaged Circuit |
| Early hardmode | **Pulse SMG** | 26 | **Left:** A small gun with a big boiler. **Right:** Vent the steam: up to 700%, and 20 heat less | 8 Mythril/Orichalcum Bar + 14 Energy Crystal |
| Early hardmode | **Plasma Carbine** | 30 | Sticky drops: the 10th sets them all off for 250% | **Spark Carbine** + 8 Mythril/Orichalcum Bar + 8 Energy Crystal |
| Early hardmode | **Energy Sidearm** | 32 | Every 8th shot the clip flies up: shoot as it lands for 200% | Your gift when you awaken |
| Early hardmode | **Laser Rifle** | 43 | Every 3rd shot draws a line on the floor that goes up | 8 Mythril/Orichalcum Bar + 10 Energy Crystal + 6 Soul of Light |
| Early hardmode | **Beam Pistol** | 52 | Up close the beam is a sabre: 160% to all of them | **Coil Pistol** + 8 Mythril/Orichalcum Bar + 4 Plasma Core + 8 Soul of Light |
| Early hardmode | **Railgun Mk II** | 130 | **Left:** Steel rods that stay stuck, up to 6. **Right:** The magnet: they all come home through the foes | **Railgun Prototype** + 10 Adamantite/Titanium Bar + 2 Plasma Core + 3 Ancient Battery |
| After the mechanical bosses | **Tesla Cannon** | 44 | **Left:** Lightning that leaps to two more foes. **Right:** A slow ball of thunder | **Tesla Repeater** + 10 Hallowed Bar + 10 Energy Crystal + 8 Soul of Night |
| After the mechanical bosses | **Ion Rifle** | 55 | **Left:** Bolts that curve into foes. **Right:** After 8 hits: a ray from the satellite | **Electromagnetic Rifle** + 10 Hallowed Bar + 5 Plasma Core + 8 Soul of Sight |
| After the mechanical bosses | **Plasma Shotgun** | 21 | Its flash eats the shots in front of you and gives them back | **Experimental Plasma Shotgun** + 1 Onyx Blaster + 5 Adamantite/Titanium Bar + 4 Plasma Core + 8 Soul of Might |
| After the mechanical bosses | **Pulse Accelerator** | 25 | **Left:** Faster with every shot in a row. **Right:** Change gear while the needle is in the green | **Pulse SMG** + 10 Chlorophyte Bar + 10 Energy Crystal + 6 Soul of Fright |
| After the mechanical bosses | **Hyper Beam** | 34 | **Left:** A fast, piercing beam. **Hold right** up to 12 shots and loose them as one wave | **Laser Rifle** + 12 Chlorophyte Bar + 12 Plasma Core + 6 Ancient Battery |
| After the mechanical bosses | **Quantum Rifle** | 49 | **Left:** Guided bolts that leave a door where they end. **Right:** Step through the nearest door | **Ion Rifle** + 12 Chlorophyte Bar + 8 Plasma Core + 4 Ancient Battery |
| After the mechanical bosses | **Photon Blaster** | 54 | **Hold left** in three steps: 260%, 560%, 1040% | **Experimental Photon Rifle** + 10 Chlorophyte Bar + 6 Plasma Core + 5 Ancient Battery, or dropped by Martian Saucer (25%) |
| After the mechanical bosses | **Arc Cannon** | 69 | **Hold left** on a foe: one stream that bites harder and harder | **Tesla Cannon** + 10 Chlorophyte Bar + 8 Plasma Core + 8 Soul of Fright |
| After Plantera | **Fusion Rifle** | 60 | **Left:** Runs hot, and pays past the red line. **Hold left:** 7 cells leave together | **Beam Pistol** + 10 Spectre Bar + 8 Plasma Core + 5 Ancient Battery |
| After Plantera | **Nova Cannon** | 81 | **Left:** Every shot is a star that dies on impact. **Right:** A small sun that grows: shoot it | **Unstable Plasma Cannon** + 1 Super Star Shooter + 8 Spectre Bar + 8 Plasma Core + 6 Ancient Battery |
| After Plantera | **Neutron Launcher** | 121 | **Left:** Guided stars that pull foes in. **Right:** A heavy star: feed it 6 and it caves in | **Pulse Launcher** + 10 Spectre Bar + 8 Ancient Battery + 8 Plasma Core |
| After the Moon Lord | **Celestial Beam** | 94 | **Left:** Every eighth shot calls a star down. **Right:** A prism: your rays come out in seven colours | **Hyper Beam** + 10 Luminite Bar + 14 Nebula Fragment + 8 Ancient Battery |
| After the Moon Lord | **Eternia Reactor Cannon** | 117 | Keep firing and two cannons unfold over your shoulders | **Fusion Rifle** + 14 Luminite Bar + 16 Stardust Fragment + 12 Ancient Battery, or dropped by Moon Lord (11.1%) |
| After the Moon Lord | **Antimatter Cannon** | 254 | **Left:** Antimatter: the blast grows with your heat. **Right:** Matter: where the two meet, 300% | **Nova Cannon** + 10 Luminite Bar + 12 Vortex Fragment + 8 Ancient Battery |
| After the Moon Lord | **Singularity Rifle** | 362 | **Left:** A bolt through everything; every fifth opens a well. **Right:** A hole that swallows shots and spits back | **Quantum Rifle** + 1 Vortex Beater + 10 Luminite Bar + 10 Ancient Battery |
| After the Moon Lord | **Stellar Railgun** | 443 | **Left:** Every foe it strikes is struck again. **Right:** Gather 4 shots into one: 760% | **Railgun Mk II** + 14 Luminite Bar + 16 Solar Fragment + 12 Ancient Battery |

**The materials:** the **Energy Crystal** and the **Plasma Core** drop from **Meteor Heads** (1 in 4
and 1 in 15) and from the Martians; the **Ancient Battery** from **Dungeon** enemies (1 in 20), the
Martians and some chests; the **Energetic Fragment** from Meteor Heads, and the **Damaged Circuit**
from the Dungeon.

## 11. 🔁 The combat loop

**The rhythm:** fire -> the heat climbs (the bar passes the gold mark) -> **keep going** almost to the
end -> **the key just before the shot that would overheat you** -> the ray goes out and you keep
firing -> again.

**Against a boss:** before the Moon Lord the ray is fixed: **aim before you press** and don't fire it
if the boss is about to move. After Plantera, Discharge **past the red line**: the Overload pays x1.5
and leaves the ground burning under the boss. After the Moon Lord, the ray follows you: sweep it.

**Against crowds:** line them up. The ray pierces them all; with Twin Coils, a second ray finds
another; the Reactor Cannon covers twice the ground.

**If you go over:** the weapon locks and burns you. With **MELTDOWN**, reaching 100% no longer locks:
a free Overload fires by itself (but it burns all the same).

## 12. Common mistakes

- ❌ **The key does nothing** -> check `Esc -> Controls -> Class Skill`. If it says **DISCHARGE AT
  30%**, you are short of heat.
- ❌ **I overheat all the time** -> you are forgetting the key. Discharge as soon as the heat passes
  the red line (or near the end before Plantera).
- ❌ **My Discharge hits for little** -> you discharged with little heat, or stopped firing and what
  it stored cooled. Discharge with the weapon hot and no long pauses.
- ❌ **The ray missed the boss** -> before the Moon Lord the ray does not move: aim first, or use the
  Hyper Beam.
- ❌ **My vanilla gun doesn't heat** -> only energy weapons heat.
- ❌ **Where is the critical zone's +20% damage?** -> gone since 0.10: holding the heat only gives fire
  rate; the damage is in the Discharge.

---

## 13. Progression by boss -- PRE-HARDMODE

> ⚠️ **Before the Wall you are NOT an Energy Gunner** -- you are a base Ranger, with no heat or
> Discharge. Your pre-hardmode goal: **raise Energy affinity** (the tree's Energy branch) and gather
> materials.

| Boss | Weapons | Armour | Accessories | How |
|---|---|---|---|---|
| **King Slime** | Scrap Pistol (9), Hunter's Branch (5) | Soulstone (10) | Soul of the Hunt, Hermes Boots, Cloud in a Bottle | Stand on a platform above it and shoot down |
| **Eye of Cthulhu** | Rattler SMG (5), Wind Whisper (9) | Animite (16) | Soul of the Hunt, Shark Tooth Necklace | Shoot while it hovers, run sideways when it charges |
| **Eater / Brain** | Chatterbox (9), Rattler SMG (5) | Animite (16) | Soul of the Hunt, Shark Tooth Necklace, Band of Regeneration | Eater: shoot along its body. Brain: the Creepers first |
| **Queen Bee** | Experimental Photon Rifle (28), Pulse Launcher (12) | Revenite (22) | Soul of the Hunt, Shark Tooth Necklace | Dodge her charges up and down, shoot while she hovers |
| **Skeletron** | Experimental Photon Rifle (28), Experimental Plasma Shotgun (9) | Revenite (22) | Soul of the Hunt, Obsidian Skull | The hands first, then the head. Finish before dawn |
| **Deerclops** | Coil Pistol (20), Spark Carbine (11) | Hunter's (17) | Soul of the Hunt, Obsidian Shield | Do not run far: away from everyone it cannot be hurt |
| **Prototype-01** | Electromagnetic Rifle (38), Tesla Repeater (15) | Hunter's (17) | Soul of the Hunt, Obsidian Shield, Lightning Boots | It copies YOUR class. Its attacks come in order, then it rests with the core bare: shoot then |
| **Wall of Flesh** | Unstable Plasma Cannon (68), Railgun Prototype (78) | Hunter's (17) | Soul of the Hunt, Chainstring, Archery Potion, Shark Tooth Necklace | A long bridge across the Underworld; aim at the eyes |

**How to call Prototype-01:** with the **Corrupted Soul Core**. The Eternal sells it for 3 gold once
you carry a class Soul, or it is made at an anvil (2 Ancient Battery + 6 Energy Crystal + 10 Damaged
Circuit). It is **four bosses in one**: it takes the form of YOUR Soul, so to you it comes with a
bow, like a Ranger. Its attacks always come **in the same order**, and at the end it rests **with
its core bare**: that is your moment.

**What it drops:** Prototype Cores, Soul Alloy, the Soulforged Sabre, the accessory of its form (for
you, the **Chainstring**) and the **Prototype Learning Module**, which gives **+5% experience
forever** (one per character).

> ✨ **Killing the Wall at level 20 makes you an Energy Gunner** and gives you the **Energy Sidearm**.
> The heat and the Discharge start here.

## 14. Progression by boss -- HARDMODE

> Now you ARE an Energy Gunner. Your mechanic's unlocks: **the red line when Plantera dies**, **the
> sweeping ray when the Moon Lord dies**. **Golden rule:** don't sit on the heat; spend it.

| Boss | Weapons | Armour | Accessories | How |
|---|---|---|---|---|
| **Queen Slime** | Energy Sidearm (32), Laser Rifle (43) | Coilwright (27) | Coolant Rig, Wings, Ranger Emblem | Keep a platform over her; at half life she flies |
| **The Twins** | Pulse SMG (26), Beam Pistol (52) | Coilwright (27) | Heat Sink Array, Wings, Ranger Emblem | One at a time: Retinazer first, it never stops shooting |
| **The Destroyer** | Railgun Mk II (130), Plasma Carbine (30) | Coilwright (27) | Heat Sink Array, Wings, Cross Necklace | Whatever pierces hits many segments. Its probes drop hearts |
| **Skeletron Prime** | Tesla Cannon (44), Ion Rifle (55) | Coilwright (27) | Heat Sink Array, Wings, Ranger Emblem | Go for the head, the arms can wait. Only at night |
| **Prototype-02** | Arc Cannon (69), Pulse Accelerator (25) | Reactor (39) | Heat Sink Array, Refractory Plating, Avenger Emblem | Woken with the Awakened Soul Core, once the 3 mechanical bosses are down |
| **Plantera** | Hyper Beam (34), Quantum Rifle (49) | Reactor (39) | Heat Sink Array, Refractory Plating, Avenger Emblem, Charm of Myths | Dig a wide arena in the underground jungle before you break the bulb |
| **Golem** | Fusion Rifle (60), Nova Cannon (81) | Fusion Exo (43) | Arc Condenser, Sniper Scope, Ankh Shield | It barely moves: keep your distance from its fists |
| **Duke Fishron / Empress of Light** | Neutron Launcher (121), Fusion Rifle (60) | Fusion Exo (43) | Arc Condenser, Destroyer Emblem, Master Ninja Gear | Duke: on the beach, run in circles. Empress: only at night |
| **Lunatic Cultist + Pillars** | Nova Cannon (81), Fusion Rifle (60) | Fusion Exo (43) | Arc Condenser, Celestial Shell, Sniper Scope | Never hit his copies. Then the 4 Pillars: kill their armies to drop the shields |
| **Moon Lord** | Fusion Rifle (60), Neutron Launcher (121) | Fusion Exo (43) | Arc Condenser, Celestial Shell, Ankh Shield | Hit each eye while it is open: the hands, the head, then the core |
| **After the Moon Lord** | Celestial Beam (94), Stellar Railgun (443) | Fusion Exo (43) | Eternal Sight, Covenant of the Reactor | Luminite and the Pillars' fragments make your last pieces |

**How to call Prototype-02:** with the **Awakened Soul Core**. In hardmode the Eternal sells it for
12 gold, or it is made from 6 Prototype Core + 3 Soul of Might + 3 Soul of Sight + 3 Soul of Fright.
It drops the Refined Prototype Core and the Soulforged Greatsaber.
