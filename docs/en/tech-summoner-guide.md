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
- On promotion you get **+12% summon damage** and **+5 defense**; your tree branch gives you **4
  more minion slots** (yours only).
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
- **The plates:** **10% of your max life for each stuck drone**, and they take the blows before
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

**Armour:** a ladder, each rung one part of the craft (the set bonus only works as a Tech
Summoner; the pieces give slots and damage to any Summoner):

| Set | Stage | Pieces | Set bonus |
|---|---|---|---|
| **Salvager** (welder's mask) | Adamantite / titanium + Damaged Circuit + souls of night | +2 slots, +14% damage, +6% whip speed | **THE SCRAP:** the bar fills 25% faster and scrap flies to you from 50% farther |
| **Exoframe** | Chlorophyte + drone parts | +2 slots, +22% damage, +10% whip speed | **THE SUIT:** plates 20% thicker and the suit holds 2 s longer |
| **Dreadnought** (machine head) | Beetle husk + Nullsteel + souls of fright (after Golem) | +2 slots, +34% damage | **THE ARSENAL:** +2 slots, and the suit's weapon and its turrets hit 10% harder |

**Accessories — the Machine family:** they merge, and the merged piece gives what its parts did
in **a single slot** plus its own gift (and can't be worn with what it absorbed):

```
Capacitor Bank ─┬─ Fusion Capacitor ──┐
                └─ Reactive Plating ──┴─ Assembly Core ─┐
Eternal Crown ──────────────────────────────────────────┴─ Covenant of the Machine
```

| Accessory | Recipe | Any Summoner | The Tech Summoner |
|---|---|---|---|
| **Capacitor Bank** | 8 Energy Crystal + 10 Damaged Circuit, anvil (before the Wall) | +5% damage | scrap fills 30% more |
| **Fusion Capacitor** | Bank + Summoner Emblem + 10 Ancient Battery, mythril anvil | +1 slot, +5% | the Bank's and the suit 2 s longer |
| **Reactive Plating** | Bank + 6 Plasma Core + 8 souls of light, mythril anvil | +1 slot, +5% | the Bank's and plates 10% thicker |
| **Assembly Core** | Fusion Capacitor + Reactive Plating + 10 ectoplasm (after Plantera) | +2 slots, +5% | all of the above and the Q rests 2 s less |
| **Eternal Crown** | Soul of the Pack + Avenger Emblem + 12 luminite | +2 slots, +14% | scrap 30% more and plates 10% thicker (and its own for the other two Summoners) |
| **Covenant of the Machine** | Assembly Core + Eternal Crown + 8 luminite | +4 slots, +19% | all of the above (scrap 69% more, suit 2 s longer, plates 20% thicker, Q 2 s less) and the weapon and its turrets hit 10% harder |

> The three Summoner covenants (the Host's, the Wild's and the Machine's) share the Eternal Crown:
> none can be worn with another or with the Crown.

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

**The kits.** Each drone takes **one slot**. Per slot, each drone hits between **0.90x and 0.96x**
the vanilla summon of its stage. Each fires its own way (the Tesla electrifies, the Plasma burns,
the Rail pierces, the Missile seeks and explodes):

| Kit (drone) | Damage / a shot every | Recipe (besides the parts) | Stage |
|---|---|---|---|
| **Scout** | 35 / 48 ticks | 1 chassis, 1 servo, 1 chip; anvil | the Dungeon |
| **Repeater** | 20 / 26 | 2, 2, 1 + 15 Energetic Fragment | the Dungeon |
| **Tesla** | 39 / 38 | 2, 2, 2 + 4 Plasma Core | the end of pre-Hardmode |
| **Plasma** | 63 / 40 | 3, 3, 2 + 8 Plasma Core + 8 mythril/orichalcum; mythril anvil | early Hardmode |
| **Rail** | 125 / 62 | 4, 3, 3 + 6 Ancient Battery + 10 hallowed bars | after the mechs |
| **Missile** | 258 / 52 | 5, 4, 4 + 10 Ancient Battery + 8 chlorophyte + 6 ectoplasm | after Plantera |
| **Omega** | 143 / 24 | 6, 5, 5 + 15 Ancient Battery + 10 luminite; Ancient Manipulator | after the Moon Lord |

**The whips** (Tech Summoner only): the **Tech Whip** (on promotion; 32 / 24 ticks, +12 to its
target), the **Circuit Lash** (37 / 26; 8 mythril/orichalcum + 10 Damaged Circuit; +12) and the
**Omega Lash** (108 / 20; 12 luminite + 8 Ancient Battery; +24). Outside the suit they **mark**:
your drones attack the marked foe and hit it harder.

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

| Stage | What to do |
|---|---|
| **Meteorites** | Kill Meteor Heads: Energetic Fragment, Energy Crystal and the odd Plasma Core |
| **Skeletron** (the Dungeon) | Damaged Circuit from its enemies → the three parts → **Scout** and **Repeater**, and the **Capacitor Bank** |
| **Before the Wall** | **Tesla** (4 Plasma Core) |
| **Wall of Flesh** | At level 20 with Tech affinity in the lead |

> ✨ **Killing the Wall at level 20 makes you a Tech Summoner** and gives you the **Tech Whip**.
> The scrap and ASSEMBLE start here.

## 15. Boss progression — HARDMODE

> Now you ARE a Tech Summoner. Your mechanic's unlocks: **the shoulder turret when Plantera
> dies** and **the full arsenal when the Moon Lord dies**. **Golden rule:** every slot full of
> drones, and walk over the scrap.

| Boss | Drones | Armour | Accessories |
|---|---|---|---|
| **Queen Slime / The Twins** | **Plasma** + Circuit Lash | **Salvager** | Bank → **Fusion Capacitor** or **Reactive Plating** |
| **The Destroyer / Skeletron Prime** | Plasma → **Rail** | Salvager | Fusion Capacitor + Reactive Plating |
| **Prototype-02** (the mod's boss) | Rail | **Exoframe** | Fusion Capacitor + Reactive Plating |
| **Plantera** 🔓 the turret | Rail → **Missile** (and a few Rails as the turret) | Exoframe | **Assembly Core** |
| **Golem** | Missile + Rail | Exoframe → **Dreadnought** | Assembly Core |
| **Duke Fishron / Empress of Light / Lunatic Cultist** | Missile + Rail | Dreadnought | Assembly Core |
| **Moon Lord** 🔓 the full arsenal | **Omega** + Omega Lash, and a few Missiles and Rails | Dreadnought | Assembly Core + **Eternal Crown** → **Covenant of the Machine** |

**How to summon Prototype-02:** the **Awakened Soul Core** — 6 Prototype Core (from
Prototype-01) + 3 Souls of Might + 3 of Sight + 3 of Fright, at a Mythril/Orichalcum anvil.
