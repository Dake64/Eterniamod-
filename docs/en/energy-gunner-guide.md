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

**Armour:** a ladder, each rung one part of the craft (the set bonus only works as an Energy Gunner;
the pieces give damage and crit to any Ranger):

| Set | Stage | Set bonus |
|---|---|---|
| **Coilwright** (a cap with copper goggles and a cyan lens) | Adamantite / titanium + Energy Crystal + Souls of Light | **THE CYCLE:** the Discharge is ready with 10% less heat (20%; 15% with Capacitor), and what the heat stored cools half as fast |
| **Reactor Suit** | Chlorophyte + Plasma Core + Ancient Battery | **THE DISCHARGE:** your shots heat 15% less (more of them fit) and the Discharge pays 20% more |
| **Fusion Exo** (a white helmet with an orange visor) | Shroomite + Nullsteel + Plasma Core (after Golem) | **THE RED LINE:** it starts 10% lower (80%; 75% with Red Zone) and the Overload multiplies by 0.25 more (x1.75; x2 with Overload Coil) |

**Accessories -- the reactor family:** they fuse, and the fused piece gives what its parts did in
**one slot** plus a gift of its own (and cannot be worn with what it absorbed):

```
Coolant Rig ─┬─ Heat Sink Array ─────┐
             └─ Refractory Plating ──┴─ Arc Condenser ─┐
Eternal Sight ─────────────────────────────────────────┴─ Covenant of the Reactor
```

| Accessory | Recipe | What it gives |
|---|---|---|
| **Coolant Rig** | 12 Energetic Fragment + 8 Damaged Circuit + Shackle, anvil | shots 10% cooler, +4% crit |
| **Heat Sink Array** | Rig + Ranger Emblem + 8 Ancient Battery | the Rig's, what the heat stored cools 25% slower, +6% crit |
| **Refractory Plating** | Rig + Obsidian Shield + 6 Hallowed Bars | the Rig's, an overheat burns half, +6 defense |
| **Arc Condenser** | Array + Plating + 10 Shroomite Bars | both in one slot, and the Discharge pays 15% more |
| **Eternal Sight** | Soul of the Hunt + Avenger Emblem + 12 Luminite | the Ranger's capstone: for you, shots 15% cooler and the Discharge 10% stronger |
| **Covenant of the Reactor** | Condenser + Eternal Sight + 8 Luminite | the whole family and the Sight in one slot, and the Discharge pays 20% more (45% in all) |

**Tonic:** the **Coolant Draught** cools faster, heats 15% less and halves an overheat's burn (it no
longer cancels it: filling to 100% for free would not be a decision).

## 10. Weapons by stage -- the arsenal

Every weapon sits between **0.92x and 1.00x** the vanilla bullet gun of its stage (counting what its
signature adds on a single foe), and each has its **signature**. The "heat" column is what one shot
heats (out of 100):

| Weapon | Damage / ticks | Heat | Stage / recipe | Signature |
|---|---|---|---|---|
| **Energy Sidearm** | 32 / 20 | 6.7 | on promotion | pings and says **READY** the moment you can Discharge |
| **Pulse SMG** | 26 / 6 | 2 | 8 Mythril/Orichalcum + 14 Energy Crystal | **Cold burst:** after 1 s of steady fire, every shot heats half |
| **Plasma Carbine** | 30 / 7 | 2.3 | 8 Mythril + 12 Energy Crystal | **Hot rounds:** from 40%, its bolts set foes on fire for 2 s |
| **Laser Rifle** | 43 / 10 | 3.3 | 8 Mythril + 10 Energy Crystal + 6 Souls of Light | **Steady line:** its heat never changes; its Discharge lasts a third longer (a third more strikes) |
| **Beam Pistol** | 52 / 12 | 4 | 10 Mythril + 4 Plasma Core + 8 Souls of Light | **Spearhead:** every foe it pierces gives you +1 heat and stores its damage |
| **Railgun Mk II** | 130 / 30 | 13 | 14 Adamantite/Titanium + 8 Plasma Core + 3 Ancient Battery | **Dead weight:** runs hot; from 60%, it knocks back and pierces twice as much |
| **Plasma Shotgun** | 21 / 26 x5 | 8.7 | 12 Adamantite + 8 Plasma Core + 8 Souls of Might | **Point-blank:** within 6 tiles, the pellets burst on the target too (+25%) |
| **Tesla Cannon** | 44 / 9 | 3 | 12 Hallowed + 14 Energy Crystal + 8 Souls of Night | **Extra arc:** from 70%, it leaps to one more foe |
| **Ion Rifle** | 55 / 12 | 4 | 12 Hallowed + 6 Plasma Core + 8 Souls of Sight | **Ion charge:** every hit charges the foe: your energy shots hit it 3% harder a charge (5 at most, 4 s) |
| **Photon Blaster** | 54 / 11 | 3.7 | 14 Chlorophyte + 10 Plasma Core + 5 Ancient Battery (or the Martian Saucer, 1 in 4) | **Photon push:** its knockback grows with the heat, twice as hard at full |
| **Hyper Beam** | 34 / 7 | 2.3 | 16 Chlorophyte + 14 Plasma Core + 6 Ancient Battery | **Held beam:** its Discharge follows your cursor even before the Moon Lord |
| **Pulse Accelerator** | 25 / 6 | 2 | 12 Chlorophyte + 16 Energy Crystal + 6 Souls of Fright | **Accelerates:** +2% fire rate for every shot in a row, +20% at most; a pause or a Discharge resets it |
| **Quantum Rifle** | 49 / 12 | 4 | 16 Chlorophyte + 10 Plasma Core + 4 Ancient Battery | **Quantum leap:** one shot in five fires twice |
| **Arc Cannon** | 69 / 14 | 4.7 | 14 Chlorophyte + 8 Plasma Core + 8 Souls of Fright | **Electrified:** its arcs take 8 defense off for 4 s |
| **Fusion Rifle** | 60 / 11 | 4.8 | 14 Spectre + 10 Plasma Core + 5 Ancient Battery | **Runs hot:** it heats 30% more, but past the red line it hits 25% harder |
| **Neutron Launcher** | 121 / 18 | 6 | 12 Spectre + 8 Ancient Battery + 10 Plasma Core | **Gravity:** its orb pulls nearby foes in a little (never a boss, never through walls) |
| **Nova Cannon** | 81 / 16 | 5.3 | 12 Spectre + 12 Plasma Core + 6 Ancient Battery | **Nova:** its blast strikes the target too, for a third |
| **Celestial Beam** | 94 / 6 | 2 | 14 Luminite + 18 Nebula + 8 Ancient Battery | **Starfall:** every 8th shot calls a star down on the foe it strikes (twice the damage) |
| **Antimatter Cannon** | 254 / 13 | 4.3 | 12 Luminite + 15 Vortex + 8 Ancient Battery | **Annihilation:** its blast grows with the heat, twice as wide at full |
| **Eternia Reactor Cannon** | 117 / 12 x2 | 4 | 18 Luminite + 20 Stardust + 15 Ancient Battery (or the Moon Lord, rare) | **Twin reactor:** its Discharge fires two rays, each half as strong: on a boss the same, on a crowd twice the ground |
| **Singularity Rifle** | 362 / 20 | 6.7 | 14 Luminite + 18 Vortex + 10 Ancient Battery | **Singularity:** every 5th shot opens a well that pulls foes in for 1 s and strikes them |
| **Stellar Railgun** | 443 / 34 | 11.3 | 18 Luminite + 20 Solar + 12 Ancient Battery | **Stellar trail:** every foe it strikes is struck again, for half |

All are crafted at a Mythril/Orichalcum Anvil (the Luminite ones at the Ancient Manipulator).
**The materials:** the **Energy Crystal** and the **Plasma Core** drop from **Meteor Heads** (1 in 4
and 1 in 15) and from the Martians; the **Ancient Battery** from **Dungeon** enemies (1 in 20), the
Martians and some chests. The **Energetic Fragment** (Meteor Heads) and the **Damaged Circuit**
(Dungeon) are for the Coolant Rig.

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

| Stage | What to do |
|---|---|
| **Meteorite** | Kill **Meteor Heads**: Energetic Fragments, Energy Crystals and the odd Plasma Core |
| **Dungeon** (after Skeletron) | Damaged Circuits and the odd Ancient Battery. Craft the **Coolant Rig** (fragments + circuits + Shackle) |
| **Wall of Flesh** | At level 20, with the Energy affinity in front |

> ✨ **Killing the Wall at level 20 makes you an Energy Gunner** and gives you the **Energy Sidearm**.
> The heat and the Discharge start here.

## 14. Progression by boss -- HARDMODE

> Now you ARE an Energy Gunner. Your mechanic's unlocks: **the red line when Plantera dies**, **the
> sweeping ray when the Moon Lord dies**. **Golden rule:** don't sit on the heat; spend it.

| Boss | Weapon | Armour | Accessories |
|---|---|---|---|
| **Queen Slime / The Twins** | **Laser Rifle** / **Pulse SMG** / **Beam Pistol** | **Coilwright** | Coolant Rig |
| **The Destroyer** | **Railgun Mk II** / **Plasma Shotgun** | Coilwright | Coolant Rig |
| **Skeletron Prime** | **Tesla Cannon** / **Ion Rifle** | Coilwright | **Heat Sink Array** or **Refractory Plating** |
| **Prototype-02** (mod boss) | **Arc Cannon** / **Pulse Accelerator** | **Reactor Suit** | Heat Sink Array |
| **Plantera** 🔓 red line | Arc Cannon / **Hyper Beam** | Reactor Suit | Array or Plating |
| **Golem** | **Nova Cannon** / **Fusion Rifle** | Reactor Suit -> **Fusion Exo** | **Arc Condenser** |
| **Duke Fishron / Empress of Light** | Fusion Rifle / **Neutron Launcher** | Fusion Exo | Arc Condenser |
| **Lunatic Cultist** | Nova Cannon | Fusion Exo | Arc Condenser |
| **Moon Lord** 🔓 sweeping ray | Fusion Rifle -> **Celestial Beam** / **Stellar Railgun** | Fusion Exo | Arc Condenser -> **Covenant of the Reactor** |

**How to summon Prototype-02:** the **Awakened Soul Core** -- 6 Prototype Cores (from Prototype-01)
+ 3 Souls of Might + 3 of Sight + 3 of Fright, at a Mythril/Orichalcum Anvil.
