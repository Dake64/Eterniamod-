# Tech Summoner Guide

A complete guide to playing the Tech Summoner from scratch, as if you were watching a video of
how it's played. Every number comes from the code as of this guide; if the balance changes, check
them again.

> Status as of 2026-12-10: **FINISHED (ships in 0.10)**, rebuilt from scratch on the owner's idea
> —**your robots stick to your body and give you armour and a special weapon, different for
> every summon**— and balanced in simulated fights (`tools/sim_tech_assemble.ps1`). Nobody has
> played it yet: what needs fixing, the players will tell. Until 0.9 it had a Power Core that
> charged on its own and a Q that gave 5 s of extra damage (the Overdrive).

---

## 1. What you are

The Tech Summoner **builds its drones** and, once it has gathered enough scrap, **wears them**:
the drones fly to you, stick to your body and give you **a suit with plates and a weapon you
fire yourself**. Your identity is: **deploy the fleet → pick up the scrap → ASSEMBLE.**

- **The SCRAP bar** (§4): your drones knock **pieces** off your foes; you pick them up by walking
  over them and they fill the bar.
- **ASSEMBLE** (§5): the Q with a full bar. For **10 s** you wear your drones: their **plates**
  take the blows and your click fires **the suit's weapon**, which carries the strength of **your
  whole fleet**. Then the Q **rests**.
- **Seven suits** (§6): the suit is the one of the drone you have the most of. Each brings **its
  weapon and its armour's gift**: the Tesla electrocutes, the Rail pierces the whole line, the
  Missile fires seeking missiles…
- **Three tiers** (§7): the suit; after Plantera your second drone kind joins as a **shoulder
  turret**; after the Moon Lord, **all** your drone kinds.
- **The drones** (§11): seven kits you build from tech parts (never found ready-made).
- On promotion you get **+1 minion slot**, **+12% summon damage** and **+5 defense**; your tree
  branch gives you **4 more slots** (yours only).
- You'll see it all: above your head, **SCRAP** with its bar; full, **ASSEMBLE - READY**; while
  the Q rests, **rest 12s**; in the suit, **PLATES** with the suit and its seconds (for example
  **Tesla +2 8s**: a Tesla suit with two turrets and 8 s left).

## 2. How you become a Tech Summoner

**Before Hardmode you are NOT a Tech Summoner** — you're a base Summoner. You become one by
**killing the Wall of Flesh at level 20**, and the subclass is decided by your **highest
affinity** among the Summoner's (**Beast**, **Fusion**, **Tech**).

- To come out a Tech Summoner, your **Tech affinity** must be the highest: raise it with the
  **Tech branch** of the tree.
- Before the Wall, talk to the **Eternal → "Read my soul"**: it tells you which subclass you're
  heading for.
- On promotion you receive the **Tech Whip** (32 damage, 24 ticks; your summons hit its target
  for **+12**).
- Anyone can use the drone kits from the start; the bar, the scrap and ASSEMBLE come with the
  promotion.

## 3. ⚙️ Required setup (don't skip it)

tModLoader **does not bind keys automatically**. Go to `Esc → Controls` and check:

- **"Class Skill"** — ASSEMBLE. If it's blank, bind a key (Q, for example). *(It's everyone's #1
  mistake.)*

The **P** key opens your menu (Soul / Stats / Passives / Codex in tabs).

## 4. The SCRAP bar

**The five rules:**

1. **Only your drones knock pieces off** (their beams and their missiles). Not the whip, not
   vanilla summons.
2. Each drone knocks off **about one piece every 7 s of fire** (0.14 a second), quick or slow: a
   slow Rail scavenges as much as a quick Omega. A foe that dies to your drones drops **3**.
3. **The pieces fall to the ground and you have to walk over them.** Close by (about 7 tiles)
   they fly to you, like items. They last **8 s** and blink before they go. They are **yours
   only**: in multiplayer each player sees and picks up their own.
4. **Each piece fills 5%** (20 pieces, the whole bar).
5. **The bar doesn't drain** out of combat (the scrap is yours), but it doesn't fill on its own
   either. Inside the suit no scrap falls and none is picked up (except with the Repeater suit or
   ENDLESS ASSEMBLY).

> Gear and the branch fill it faster: the Capacitor Bank by 30%, Salvage Protocol by 25%, the
> Salvager set by 25% (and scrap flies to you from farther away). With each stage's gear, against
> a boss the bar takes about **4-11 s**, roughly as long as the Q rests.

## 5. The Q — ASSEMBLE

With a full bar and **at least one drone out**, press Q (without drones it says "No drone is out:
deploy one first" and spends nothing):

- **Your drones fly to you and stick** (arm, shoulders, back, legs…). **"ASSEMBLE: TESLA!"** pops
  up (or whichever suit it is). The bar goes back to 0.
- **The suit lasts 10 s.** Meanwhile your drones don't fight on their own: **you do the
  fighting.**
- **The suit's weapon:** your click fires it at the cursor. Whatever you held waits (no weapons,
  no pickaxe, no blocks; **potions work**). Its strength is **your whole fleet's**: what all the
  stuck drones would deal per second, **x1.1** (x1.3 from Plantera), plus your gear's bonuses.
  So every drone counts, whatever its kind.
- **The plates:** **10% of your max life for each slot of stuck drones**, and they take the blows before
  you do. A blow that fits entirely in the plates **costs you no life** (it sounds like metal); a
  bigger one comes through weaker and breaks them. Broken: **"PLATES BROKEN!"**, the drones fall
  throwing sparks and **take 5 s to reboot** (they don't fight or count for another Q).
- **Taking it off:** the suit ends when its time runs out, when the plates break, when you die or
  **when you press Q again** (the drones come off and go back to fighting). Afterwards, **the Q
  rests 15 s** (less with gear; never under 5).

## 6. The seven suits

The suit is the one of the **drone kind you have the most of out** (a tie: the most advanced).
Its weapon and its armour's gift:

| Suit | The weapon (you fire it) | Its armour's gift |
|---|---|---|
| **Scout** | **arm blaster:** a shot every 12 ticks that bends a little toward the foe | light: plates 20% thinner, +25% speed and you jump higher |
| **Repeater** | **minigun:** while you hold, it spins up from a shot every 12 ticks to one every 4 in 1.5 s | its bullets keep knocking scrap off inside the suit, and each piece fills 1.5 times |
| **Tesla** | **Tesla gauntlet:** an arc every 24 ticks that jumps between 4 foes and electrifies them (-8 defense) | whoever hits you with its body gets a shock |
| **Plasma** | **plasma cannon:** a slow orb every 36 ticks that bursts on contact and burns 3 s | red-hot plates: they burn whoever hits you with its body |
| **Rail** | **railgun arm:** hold the click and it fires by itself once charged; it pierces the whole line | the heaviest: plates 50% thicker, 15% slower |
| **Missile** | **shoulder launcher:** a fan of 3 missiles every 45 ticks, each seeking its own foe | if something hits you with its body, the plates burst and **throw back** everything around you |
| **Omega** | **Omega matrix:** bursts of 3 shots every 30 ticks; each shot pierces 3 foes and electrifies | the full kit: plates 30% thicker and +15% speed |

> The plates' answers (Tesla, Plasma, Missile) fire whether the plates stop the blow or it comes
> through, at most once every half second.

## 7. The 3 tiers of your mechanic (they grow with the world)

| Tier | When | What changes |
|---|---|---|
| **AWAKENED** | On awakening (the Wall) | The suit of the kind you have the most of. The weapon carries **x1.1** the fleet. |
| **DEEPENED** | When **Plantera** dies | **THE SHOULDER TURRET:** your **second** drone kind joins as a **shoulder turret** that fires its weapon on its own at the nearest foe it can see. The suit's weapon carries **x1.3** the fleet. |
| **PERFECTED** | When the **Moon Lord** dies | **THE FULL ARSENAL:** **every** other kind you have out joins, each with its turret **and its armour's gift** (plates and speed add up; they all answer at once). |

- From Plantera, besides, scrap fills 20% faster and the plates and the weapon are 10% stronger
  (after the Moon Lord, 40% and 20%).
- **The suit always lasts 10 s and the Q always rests 15 s**: what grows is its strength and its
  turrets.
- A turret deals **40%** of what the drones of its kind would, **on top of** the suit's weapon.
- "ASSEMBLE: TESLA +2!" tells you how many turrets you carry.

> 🔔 When Plantera dies (and later the Moon Lord), about two seconds later the Awakening ceremony
> plays again with **YOUR MECHANIC DEEPENS** and what you gained.

## 8. The passive tree (Tech branch)

Nineteen nodes in a chain and the keystone. Each gives **a bonus for any Summoner** and **a twist
on the scrap, the plates or the suit for the Tech Summoner**. The **slots** of nodes 3, 8, 13 and
18 are for the Tech Summoner only:

| Node | Cost | Any Summoner | The Tech Summoner |
|---|---|---|---|
| **Salvage Protocol** | 1 | +4% summon damage | each piece of scrap fills 25% more |
| **Targeting Uplink** | 1 | +6% whip speed | your drones find targets 40% farther out, and scrap flies to you from twice as far |
| **Spare Chassis** | 2 | +4% summon damage | **+1 slot** |
| **Reinforced Plating** | 2 | +10% whip range | plates 15% thicker |
| **Calibrated Arms** | 3 | +5% summon damage | the suit's weapon hits 10% harder |
| **Extended Frame** | 3 | +25% summon knockback | the suit holds 2 s longer |
| **Field Repairs** | 3 | +1 sentry slot | when the plates break, your drones reboot in 3 s, not 5 |
| **Hangar Bay** | 4 | +4% summon damage | **+1 slot** |
| **Quick Release** | 4 | +20 max life | the Q rests 3 s less |
| **Turret Servos** | 4 | +5% summon damage | your turrets fire 25% faster (from Plantera) |
| **Rapid Cycling** | 5 | +6% whip speed | your drones fire 15% faster, and the suit's weapon carries it |
| **Reactive Armor** | 5 | +5 summon armor penetration | the plates' answer to a blow hits 50% harder |
| **Assembly Line** | 5 | +4% summon damage | **+1 slot** |
| **Self-Repair** | 6 | +6 defense | the plates mend 1% every second |
| **Full Load** | 6 | +5% summon damage | ASSEMBLE leaves a fifth of the scrap in the bar |
| **Steady Arms** | 6 | +20 max life | while the plates hold over half, the weapon hits 15% harder |
| **Scrap Furnace** | 7 | +5% summon damage | every foe the suit's weapon kills holds the suit 1 s longer (6 at most) |
| **Grand Hangar** | 7 | +4% summon damage | **+1 slot** |
| **Final Plate** | 7 | +20 max life | once each suit, the blow that would break the plates leaves them at 1 |
| **ENDLESS ASSEMBLY** (keystone) | 8 | — | in the suit, scrap still falls from what its weapon hits; if the bar is full when the suit comes off on the clock, your drones **assemble again at once**, without resting (once; the second suit ends with the rest) |

(The 8 old nodes —Tech Protocol, War Machine, Nanoswarm…— and the COMBAT PROTOCOL keystone were
retired in 0.10: whoever had them gets their points back. They gave summons crit, and summons
never crit.)

## 9. Stats — what to raise

**Tech affinity first** (it defines the subclass; it also gives your summons **armor
penetration**, up to 10). Then **Power** (+% to all damage: your drones and the suit's weapon
too), **Vitality** (life, and with it **thicker plates**: they are 10% of your max life per
drone) and **Agility** (in the suit you move and aim at once). **Precision is useless: summons
never crit.** **Focus is nearly useless**: you only pay the mana to summon.

Each Tech Summoner milestone gives **+2 summon armor penetration** and **+2% summon damage**.

## 10. Armour and accessories

**Armour:** a ladder: each of your sets **is made from the one before**. The pieces serve any
Summoner; the bonus of all three, from the second set on, only works as a Tech Summoner. The six
made of the mod's metals (Soulstone, Animite, Revenite, Wraithite, Aetherium and Nullsteel) serve
**any class**:

| When | Set | Defense | The pieces | With all three | Made of |
|---|---|---|---|---|---|
| From the start | **Soulstone** | 10 | +2% critical chance / +2% damage / +5% movement speed | +6% damage for your Soul's class | 33 Soulstone Bar |
| From the start | **Animite** | 16 | +4% critical chance / +4% damage / +8% movement speed | +10% damage for your Soul's class, and +2 defense | the Soulstone set + 27 Animite Bar |
| The evil biome, the jungle, the Underworld | **Revenite** | 22 | +6% critical chance / +6% damage / +10% movement speed | +14% damage and +5% crit for your Soul's class, and +4 defense | the Animite set + 33 Revenite Bar |
| The evil biome, the jungle, the Underworld | **Packmaster's** | 14 | +1 minion / +10% summon damage / +5% summon damage and +8% movement speed | +1 minion, and your whip tags bite deeper | 36 Bee Wax + 20 Leather |
| Early hardmode | **Salvager's** | 22 | +1 minion and +6% summon damage / +1 minion and +8% summon damage / +6% whip speed and +8% movement speed | Scrap fills the bar 25% faster, and it flies to you from 50% farther | the Packmaster's set + 25 Adamantite/Titanium Bar + 30 Damaged Circuit + 20 Soul of Night |
| Early hardmode | **Wraithite** | 36 | +6% critical chance / +7% damage / +3% crit and +10% movement speed | +16% damage for your Soul's class, and +4 defense | 48 Wraithite Bar |
| Early hardmode | **Aetherium** | 46 | +8% critical chance / +9% damage / +4% damage and +12% movement speed | +22% damage and +6% crit for your Soul's class, and +6 defense | the Wraithite set + 33 Aetherium Bar |
| After the mechanical bosses | **Exoframe** | 34 | +1 minion and +8% summon damage / +1 minion and +14% summon damage / +10% whip speed and +8% movement speed | The suit's plates are 20% thicker, and it lasts 2 seconds longer | the Salvager's set + 26 Chlorophyte Bar + 8 Drone Chassis + 7 Command Chip + 9 Servo Core |
| After the mechanical bosses | **Nullsteel** | 58 | +10% critical chance / +12% damage / +5% damage and +14% movement speed | +30% damage and +10% crit for your Soul's class, and +8 defense | the Aetherium set + 40 Nullsteel Bar |
| After Golem | **Dreadnought** | 37 | +1 minion and +12% summon damage / +1 minion and +14% summon damage / +8% summon damage and +10% movement speed | +2 minion slots, and the suit's weapon and its turrets hit 10% harder | the Exoframe set + 14 Beetle Husk + 20 Nullsteel Bar + 20 Soul of Fright |

**Accessories -- the Machine family:** they fuse, and a fused piece gives what its parts gave in
**one slot** plus a gift of its own (and is not worn beside what it absorbed). The table ends with
the ones that serve your whole class:

```
Capacitor Bank ─┬─ Fusion Capacitor ──┐
                └─ Reactive Plating ──┴─ Assembly Core ─┐
Eternal Crown ──────────────────────────────────────────┴─ Covenant of the Machine
```

| Accessory | What it does | Made of |
|---|---|---|
| **Capacitor Bank** | +5% summon damage. Tech Summoner: scrap fills the bar 30% faster | 8 Energy Crystal + 10 Damaged Circuit |
| **Fusion Capacitor** | +5% summon damage and +1 minion. Tech Summoner: scrap fills the bar 30% faster, and the suit lasts 2 seconds longer | **Capacitor Bank** + 1 Summoner Emblem + 10 Ancient Battery |
| **Reactive Plating** | +5% summon damage and +1 minion. Tech Summoner: scrap fills the bar 30% faster, and the suit's plates are 10% thicker | **Capacitor Bank** + 6 Plasma Core + 8 Soul of Light |
| **Assembly Core** | The Capacitor and the Plating, built into one. +5% summon damage and +2 minions. Tech Summoner: scrap fills the bar 30% faster; the suit lasts 2 seconds longer and its plates are 10% thicker, and after it the key rests 2 seconds less | **Fusion Capacitor** + **Reactive Plating** + 10 Ectoplasm |
| **Covenant of the Machine** | +19% summon damage and +4 minions. Tech Summoner: scrap fills the bar 69% faster; the suit lasts 2 seconds longer, its plates are 20% thicker and its weapon and turrets hit 10% harder; after it, the key rests 2 seconds less | **Assembly Core** + **Eternal Crown** + 8 Luminite Bar |
| **Soul of the Pack** | For any Summoner. +6% summon damage, +1 minion | 8 Leather + 20 Bone + 2 Vine, or sold by the Eternal |
| **Whipclaw** | For any Summoner. +6% summon damage. When you are hit, it spurs your pack: for 3 seconds your minions, sentries and whips deal 50% more damage | Dropped by Prototype-01 (always) |
| **Eternal Crown** | The Summoner's capstone: +14% summon damage and +2 minions. Beast Tamer: Ferocity fills 30% faster, and the Primal Form hits 12% harder. Tech Summoner: scrap fills the bar 30% faster, and the suit's plates are 10% thicker. Advanced Summoner: Command fills 30% faster, and the Ascension's echoes carry 5% more of the hit | **Soul of the Pack** + 1 Avenger Emblem + 12 Luminite Bar |
| **Shepherd's Bell** | For any Summoner. +5% summon damage. A foe struck by your whip takes 5% more damage from your summons for 4 seconds | 6 Gold/Platinum Bar + 4 Leather + 6 Revenite Bar |
| **Menagerie Ring** | For any Summoner. +8% summon damage. A foe struck by your whip takes 5% more damage from your summons for 4 seconds. +2% summon damage for each different kind of summon you have out, up to 8% | **Shepherd's Bell** + 1 Summoner Emblem + 10 Spider Fang + 8 Soul of Light |
| **Choirstone** | For any Summoner. +10% summon damage. Keeps the Bell's mark and the Ring's bonus for a mixed herd. Every 25 blows of your summons ring out at once: 6% of what they dealt, to every foe within 10 tiles of the last | **Menagerie Ring** + 6 Beetle Husk + 8 Ectoplasm |
| **Broodmoth Wings** | For any Summoner. Allows flight and slow fall. Your army lifts you: every minion slot in use is more flight time, up to 0.75 seconds | 20 Soul of Flight + 12 Spider Fang + 10 Soul of Night |
| **Swarmqueen Wings** | For any Summoner. Allows flight and slow fall. Your army lifts you: every minion slot in use is more flight time, up to 1.25 seconds | **Broodmoth Wings** + 12 Bee Wax + 8 Ectoplasm |
| **Winged Terraspark Boots** | Everything the Terraspark Boots do and everything your wings do, in one slot. Join them with another pair to change their wings: you get back the ones they had | 1 Terraspark Boots + 1 any wings + 5 Soul of Might + 5 Soul of Sight + 5 Soul of Fright |
| **Fourfold Wings** | Four wings, one of each Soul. Allows flight and slow fall, and hovering with Down while flying. Hold Down without flying to dive: the ground breaks where you land, for 170 melee damage within 11 tiles. Out of flight, they drink your mana for 2 more seconds; every minion slot in use adds flight time, up to 1.25 seconds. +10% ranged critical strike chance while you are in the air | **Meteorfall Wings** + 8 Refined Prototype Core + 10 Luminite Bar + 20 Soul of Flight |

> The three Summoner covenants (the Host's, the Wild's and the Machine's) share the Eternal Crown:
> none can be worn with another or with the Crown.

> **How many minions fit:** the pieces of this family that give minions, and the Eternal Crown, are
> worn with the Pygmy Necklace, but not with the Soul of the Pack, the Necromantic Scroll or the
> Papyrus Scarab: a right click swaps one for the other.

## 11. Weapons by stage — the drones

**Drones are built, never found.** First the three parts, at an anvil:

| Part | Recipe |
|---|---|
| **Drone Chassis** | 10 Energetic Fragment + 5 Damaged Circuit |
| **Servo Core** | 5 Energy Crystal + 4 Damaged Circuit |
| **Command Chip** | 8 Damaged Circuit + 3 Energy Crystal |

**Where the world's tech salvage comes from:** **Meteor Heads** drop Energetic Fragment (always),
Energy Crystal and sometimes a Plasma Core; **Dungeon** enemies (Angry Bones, Dark Caster, Cursed
Skull), Damaged Circuit and sometimes an Ancient Battery; the **Martian invasion**, Energy
Crystal, Plasma Core and Ancient Battery. There are batteries in chests too.

**The kits.** The Scout takes **half a slot**; the Missile and the Omega, machines of war, **two**;
the others, **one**. Per slot, each drone hits between **0.89x and 0.96x** the vanilla summon of its stage. Since 0.12 **each model flies and fights in its own way**.

**The whips** are the Tech Summoner's only. Outside the suit they **mark**: your drones attack the
marked foe and hit it harder.

(The numbers, the recipes and what each one does come out of the game, as of 0.12. **Left** and
**right** are the clicks; **hold** is keeping the button down.)

| When | Weapon | Damage | What it does | How to get it |
|---|---|---|---|---|
| From the start | **Training Whip** | 8 | Only the tip cracks: 160% there | 10 Wood |
| From the start | **Leather Lash** | 15 | **Left:** Tags foes, and weakens beasts to tame. **Right:** The lasso: drags a small foe to your feet | **Training Whip** + 6 Leather + 6 Iron/Lead Bar |
| The evil biome, the jungle, the Underworld | **Thorn Lash** | 23 | **Left:** Poison; barbs that miss take root. **Right:** A volley of 5 poison barbs | 1 Snapthorn + 4 Vine |
| The evil biome, the jungle, the Underworld | **Revenite Lash** | 16 | A cord to your nearest creature, that flies into the foe | 13 Revenite Bar |
| The evil biome, the jungle, the Underworld | **Bloodfang Whip** | 25 | Bites going and tears coming back; tagged foes bleed | **Leather Lash** + 8 Demonite/Crimtane Bar + 6 Shadow Scale/Tissue Sample |
| The evil biome, the jungle, the Underworld | **Molten Lash** | 40 | **Left:** Sets tagged foes ablaze. **Hold left:** A ring of fire that grows; let go and it lashes | **Leather Lash** + 10 Hellstone Bar |
| After Skeletron | **Scout Drone Kit** | 18 · 10 mana | SCOUT: lights the foe, and every drone's shots bend to it | 1 Drone Chassis + 1 Servo Core + 1 Command Chip |
| After Skeletron | **Repeater Drone Kit** | 20 · 10 mana | REPEATER: flies over the foe firing 5 rounds | **Scout Drone Kit** + 1 Minishark + 1 Drone Chassis + 1 Servo Core + 1 Command Chip |
| After Skeletron | **Tesla Drone Kit** | 39 · 12 mana | TESLA: a fence of lightning between two of them | **Scout Drone Kit** + 1 Drone Chassis + 1 Servo Core + 1 Command Chip + 4 Plasma Core |
| Early hardmode | **Tech Whip** | 32 | A claw: picks up scrap and hurls it with the next lash | Your gift when you awaken |
| Early hardmode | **Circuit Lash** | 37 | Stays plugged in: current runs from the foe to your drones | 8 Mythril/Orichalcum Bar + 10 Damaged Circuit |
| Early hardmode | **Plasma Drone Kit** | 63 · 12 mana | PLASMA: a bomber, two bombs a pass | **Tesla Drone Kit** + 1 Drone Chassis + 1 Servo Core + 1 Command Chip + 4 Plasma Core + 8 Mythril/Orichalcum Bar |
| After the mechanical bosses | **Rail Drone Kit** | 125 · 14 mana | RAIL: a sniper whose round goes through 3 foes | **Repeater Drone Kit** + 2 Drone Chassis + 1 Servo Core + 1 Command Chip + 6 Ancient Battery + 8 Hallowed Bar |
| After the mechanical bosses | **Nullsteel Lash** | 40 | Its tip comes out behind the foe, up to 24 tiles away, through walls | **Revenite Lash** + 10 Nullsteel Bar |
| After Plantera | **Missile Drone Kit** | 510 · 15 mana | MISSILE: three missiles that seek and burst | **Plasma Drone Kit** + 2 Drone Chassis + 1 Servo Core + 2 Command Chip + 10 Ancient Battery + 8 Chlorophyte Bar + 6 Ectoplasm |
| After the Moon Lord | **Omega Lash** | 108 | **Left:** Marks the foe for the whole fleet. **Hold right:** Draw a route and 5 drones fly it firing | **Circuit Lash** + 10 Luminite Bar + 8 Ancient Battery |
| After the Moon Lord | **Omega Drone Kit** | 282 · 16 mana | **Left:** OMEGA: a wedge that never stops firing. **Right:** 3 or more join into a WARSHIP for 6 s | **Missile Drone Kit** + 1 Drone Chassis + 1 Servo Core + 1 Command Chip + 8 Ancient Battery + 10 Luminite Bar |

**Vanilla summons fight too**, but they **don't drop scrap and don't join the suit**: the suit is
made of drones. Fill your slots with drones.

## 12. 🔁 The combat loop

**The rhythm:** deploy your drones → **mark the boss** with the whip → your drones knock pieces
off it → **walk over them** → **ASSEMBLE - READY** → **Q** → 10 s firing the suit's weapon (aim:
now the damage is yours) → the Q rests 15 s while you gather scrap again → again.

**Which drones to bring:**
- **Before Plantera** only the suit counts: bring **a single kind**, the best you have.
- **From Plantera** bring **two kinds**: the one you have the most of is the suit and the other,
  the turret.
- **From the Moon Lord** every kind you bring is one more turret and adds its armour's gift: the
  Omega as the suit and a few of the others.

**Against a boss:** stay close to it to pick up the pieces your drones knock off. With full plates
you can take hits (Steady Arms rewards keeping them) and don't spend the Q if the boss is about to
change phase far from you.

**Against crowds:** foes that die drop 3 pieces: the bar fills very fast. The Tesla, the Plasma
and the Omega hit several at once, and Scrap Furnace holds the suit longer with every kill.

## 13. Common mistakes

- ❌ **Q does nothing** → check `Esc → Controls → Class Skill`. If the bar doesn't say **READY**,
  it isn't full yet; if it says **rest**, the Q is resting; if "No drone is out" pops up, deploy a
  drone.
- ❌ **The bar doesn't rise** → only your **drones** knock pieces off (not the whip or vanilla
  summons), and **you have to walk over them**: they last 8 s on the ground.
- ❌ **The suit ended early** → the plates broke (**PLATES BROKEN!**): your drones take 5 s to
  come back. More life, Reinforced Plating and the Exoframe thicken them.
- ❌ **I can't use my weapon in the suit** → that's how it works: in the suit you fire the suit's
  weapon. Potions do work.
- ❌ **My suit isn't the one I wanted** → it's the drone kind you have the most of out. Bring more
  of that one.
- ❌ **I'm looking for the Power Core or the Overdrive** → they're gone since 0.10: the scrap and
  ASSEMBLE replace them. The old nodes refunded their points.

---

## 14. Boss progression — PRE-HARDMODE

> ⚠️ **Before the Wall you are NOT a Tech Summoner** — you're a base Summoner, with no bar and no
> ASSEMBLE. Your pre-HM goal: **raise Tech affinity** (the tree's Tech branch) and build your
> first drones.

| Boss | Weapons | Armour | Accessories | How |
|---|---|---|---|---|
| **King Slime** | Training Whip (8), Leather Lash (15) | Soulstone (10) | Soul of the Pack, Hermes Boots, Cloud in a Bottle | Stay on a platform and keep your whip on the King |
| **Eye of Cthulhu** | Leather Lash (15) | Animite (16) | Soul of the Pack, Band of Regeneration | Run sideways on a long platform and keep the whip on it |
| **Eater / Brain** | Thorn Lash (23), Leather Lash (15) | Animite (16) | Soul of the Pack, Band of Regeneration, Feral Claws (your whip) | Eater: whip any segment. Brain: the Creepers first |
| **Queen Bee** | Bloodfang Whip (25), Thorn Lash (23) | Revenite (22) | Soul of the Pack, Feral Claws (your whip) | Fight in the open: clear her nest before you wake her |
| **Skeletron** | Molten Lash (40), Bloodfang Whip (25) | Packmaster's (14) | Soul of the Pack, Pygmy Necklace (Witch Doctor) | Mark a hand, then the other, then the head. Finish before dawn |
| **Deerclops** | Repeater Drone Kit (20), Scout Drone Kit (18) | Packmaster's (14) | Capacitor Bank, Soul of the Pack, Pygmy Necklace, Bewitching Table | Do not run far: away from everyone it cannot be hurt |
| **Prototype-01** | Tesla Drone Kit (39), Scout Drone Kit (18) | Packmaster's (14) | Capacitor Bank, Soul of the Pack, Pygmy Necklace, Lightning Boots | It copies YOUR class. Its attacks come in order, then it rests with the core bare: whip it then |
| **Wall of Flesh** | Tesla Drone Kit (39), Molten Lash (40) | Packmaster's (14) | Capacitor Bank, Whipclaw, Summoning Potion, Bewitching Table | A long bridge across the Underworld; keep the whip on the mouth |

**How to call Prototype-01:** with the **Corrupted Soul Core**. The Eternal sells it for 3 gold once
you carry a class Soul, or it is made at an anvil (2 Ancient Battery + 6 Energy Crystal + 10 Damaged
Circuit). It is **four bosses in one**: it takes the form of YOUR Soul, so to you it comes with a
whip and its creatures, like a Summoner. Its attacks always come **in the same order**, and at the
end it rests **with its core bare**: that is your moment.

**What it drops:** Prototype Cores, Soul Alloy, the Soulforged Sabre, the accessory of its form (for
you, the **Whipclaw**) and the **Prototype Learning Module**, which gives **+5% experience forever**
(one per character).

> ✨ **Killing the Wall at level 20 makes you a Tech Summoner** and gives you the **Tech Whip**.
> The scrap and ASSEMBLE start here.

## 15. Boss progression — HARDMODE

> Now you ARE a Tech Summoner. Your mechanic's unlocks: **the shoulder turret when Plantera
> dies** and **the full arsenal when the Moon Lord dies**. **Golden rule:** every slot full of
> drones, and walk over the scrap.

| Boss | Weapons | Armour | Accessories | How |
|---|---|---|---|---|
| **Queen Slime** | Tech Whip (32), Plasma Drone Kit (63) | Salvager's (22) | Capacitor Bank, Wings, Summoner Emblem | Mark her, not her slimes. At half life she flies |
| **The Twins** | Plasma Drone Kit (63), Circuit Lash (37) | Salvager's (22) | Fusion Capacitor, Reactive Plating, Wings, Summoner Emblem | Mark one until it falls, then the other |
| **The Destroyer** | Rail Drone Kit (125), Circuit Lash (37) | Salvager's (22) | Fusion Capacitor, Reactive Plating, Wings, Pygmy Necklace | Mark any segment and stay high. Its probes drop hearts |
| **Skeletron Prime** | Rail Drone Kit (125), Circuit Lash (37) | Salvager's (22) | Fusion Capacitor, Reactive Plating, Wings, Summoner Emblem | Mark the head, not the arms. Only at night |
| **Prototype-02** | Rail Drone Kit (125), Nullsteel Lash (40) | Exoframe (34) | Fusion Capacitor, Reactive Plating, Avenger Emblem | Woken with the Awakened Soul Core, once the 3 mechanical bosses are down |
| **Plantera** | Rail Drone Kit (125), Nullsteel Lash (40) | Exoframe (34) | Fusion Capacitor, Reactive Plating, Avenger Emblem, Charm of Myths | Dig a wide arena in the underground jungle before you break the bulb |
| **Golem** | Missile Drone Kit (510), Rail Drone Kit (125) | Exoframe (34) | Assembly Core, Hercules Beetle, Pygmy Necklace | It barely moves: your pack does the work, you jump its fists |
| **Duke Fishron / Empress of Light** | Missile Drone Kit (510), Rail Drone Kit (125) | Dreadnought (37) | Assembly Core, Pygmy Necklace, Master Ninja Gear | Duke: on the beach, run in circles. Empress: only at night |
| **Lunatic Cultist + Pillars** | Missile Drone Kit (510), Rail Drone Kit (125) | Dreadnought (37) | Assembly Core, Pygmy Necklace, Celestial Shell | Never mark his copies. Then the 4 Pillars: kill their armies to drop the shields |
| **Moon Lord** | Missile Drone Kit (510), Rail Drone Kit (125) | Dreadnought (37) | Assembly Core, Pygmy Necklace, Ankh Shield | Mark each eye while it is open: the hands, the head, then the core |
| **After the Moon Lord** | Omega Drone Kit (282), Omega Lash (108) | Dreadnought (37) | Eternal Crown, Covenant of the Machine | Luminite and the Pillars' fragments make your last pieces |

**How to call Prototype-02:** with the **Awakened Soul Core**. In hardmode the Eternal sells it for
12 gold, or it is made from 6 Prototype Core + 3 Soul of Might + 3 Soul of Sight + 3 Soul of Fright.
It drops the Refined Prototype Core and the Soulforged Greatsaber.
