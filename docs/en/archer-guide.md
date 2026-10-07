# Archer guide

A complete guide to playing the Archer from scratch, as if you were watching a video of how it is
played. Every number comes from the code as of this guide; if the balance changes, check them.

> Status on 2026-10-03: **FINISHED (arrives in 0.8)**, rebuilt from the ground up and with the hunt
> balanced in simulated fights; whatever needs fixing, the people who play it will say. The Archer
> finally has a **skill on the Q**: **MARK YOUR PREY** -- your arrows hit it harder and every one
> that strikes it fills your **CONCENTRATION** -- and, at a full bar, open the **HAWK'S EYE**: five
> seconds in which **every arrow is a Perfect Shot** that bends toward your prey. (Up to 0.7 it had
> no skill: the Perfect Shot went off by itself at a full bar, and the bar only filled if you
> stopped shooting.)

---

## 1. What you are

The Archer is the Ranger **of the bow and the hunt**: pick a prey, chase it down and finish it with
the Hawk's Eye. Your identity is:
**mark the prey with Q -> shoot it: every arrow that strikes it fills Concentration -> full bar ->
Q: the HAWK'S EYE -> five seconds of Perfect Shots that seek your prey -> the key rests -> again.**

- **The prey** (§5): Q marks the foe nearest your cursor. Your arrows hit it 10% harder and **every
  arrow that strikes it fills 5 Concentration**. When it falls, the mark **jumps** to the nearest
  foe.
- **Concentration** (0 to 100, §4): it fills by hunting -- every arrow into your prey -- and by
  patience -- holding your fire, faster standing still. The higher it is, the harder your arrows
  hit. A blow takes some away.
- **The Hawk's Eye** (§5): at a full bar, Q opens it. **All** your arrows are Perfect Shots: 35%
  more damage, +20% crit, through armour, faster, and **they bend toward your prey**. It spends the
  bar, and the key rests 10 s after it closes.
- **Distance** (§4): from 10 tiles away your arrows gain damage, up to +40% at 50 tiles.
- On promotion you also gain a flat **+15% arrow damage** and **+8% ranged crit**.
- You will see it all: over your head, **FOCUS** with five diamonds (Concentration; during the Eye,
  the time it has left) and above them **HAWK'S EYE READY**, the Eye with its seconds, or **EYE
  RESTS**; beside them, **PREY** if you have one. **Your prey wears four golden corners** (orange
  during the Eye). In multiplayer the others see your prey -- in white -- and your golden Perfect
  Shots.

## 2. How you become an Archer

**Before hardmode you are NOT an Archer** -- you are a base Ranger. You become one by **killing the
Wall of Flesh at level 20**, and your subclass is decided by your **highest affinity** among the Ranger's
(Energy, **Bow**, Gun, Music).

- To come out an Archer, your **Bow affinity** must be the highest.
- You raise it by spending passive points in the **Bow branch** of the Ranger's tree.
- Before the Wall, talk to the **Eternal -> "Read my soul"**: it tells you which subclass you lean
  toward.
- The base Ranger **already learns Concentration**: patience fills it and its bonus raises your
  arrows, but every shot spends 10. The prey, the Hawk's Eye and the Perfect Shots come with the
  promotion.
- On promotion you receive the **Longbow** (36 / 26 t) and **250 wooden arrows**.

> **All through pre-hardmode: climb the Bow branch.** It is what makes you an Archer, and its nodes
> already give attack speed, crit and arrow damage to any Ranger.

## 3. ⚙️ Required setup (do not skip it)

tModLoader **does not assign keys automatically**. Go to `Esc -> Controls` and check:

- **"Class Skill"** -- marks the prey and opens the Hawk's Eye. If it is blank, give it a key (Q,
  for example). Without it there is no prey and no Eye, and the Archer looks broken. *(It is
  everyone's #1 mistake.)*

The **P** key opens your menu (Soul / Stats / Passives / Codex, in tabs).

## 4. Concentration -- the bar, patience and distance

**How it fills:**
- **Hunting:** every arrow that strikes your prey fills **5** (Tracker: 8). That is what fills the
  bar in a fight, because you shoot without stopping.
- **Patience:** if you are not shooting (nor holding a drawn bow), after 0.3 s it fills by itself:
  **0.9 a tick standing still** (empty to full in about 2 s) and **0.35 on the move**. Eagle Eye
  speeds it up by 50%. **A foe within 12 tiles cuts it off** -- the Archer wants distance; critters
  and town NPCs do not count.
- **It does not fill during the Hawk's Eye**: the Eye spent it.
- **A blow takes 30** (Steady Hands half; Steady Nerve 65% less; the tiers, §6).
- On death it empties, the Eye closes and you lose your prey.

**What it gives:** at **31 or more**, +5% damage and arrow speed; at **61 or more**, +10% and **+5%
crit**. Full Draw doubles it (+10% / +20% and +10% crit).

**Distance (the sniper):** at 10 tiles or less, nothing; from there it climbs to **+40% at 50
tiles** (Marksman: +60%). Volley adds +25% to a foe that still has all its life.

## 5. Q -- the PREY and the HAWK'S EYE

**Marking the prey** (Q, with the bar not yet full or with the Eye resting):
- It marks the foe **nearest your cursor**, within 20 tiles of it and 70 of you; if there is none
  there, the one nearest you. **MARKED** appears over it and four golden corners frame it. Marking
  again waits half a second. With no one in reach: **NO PREY**.
- Your arrows hit it **10% harder** (Hunter's Mark +10%, the Stalker set +10%, the Covenant +10%),
  and every one that strikes it fills the bar.
- If it **falls to your arrows**, the mark **jumps to the nearest foe** within 30 tiles (Tireless
  Pursuit: 45, and the jump fills 15). If it leaves another way (despawns, someone else kills it),
  you lose it.
- With the Eye open you can mark another prey too: the Eye turns toward it.

**The HAWK'S EYE** (Q with a full bar and the key ready; **HAWK'S EYE READY** shows):
- If you aim at another foe, it marks it first. Then: **HAWK'S EYE**, a flash and an orange ring,
  and your body glows.
- It lasts **5 s** (more with the tiers, Long Watch and the gear). **It spends the whole bar.**
- **Every arrow you loose inside it is a Perfect Shot:** **+35% damage** (Storm of Arrows +45%; the
  gear, Sky Sovereign and the tiers add more), **+20% crit**, **ignores 15 defense** (True Flight:
  30), pierces **3 more foes** with Piercing Shot, flies 40% faster and is 20% bigger, leaves **a
  golden trail everyone sees**, and **bends toward your prey** within 40 tiles (Keen Talons: twice
  as hard, from 50). It works with any bow, vanilla ones too (the Tsunami and the Phantasm
  included).
- When it closes: **THE EYE CLOSES**, and the key **rests 10 s** (Unblinking: 8; the gear takes
  more off, never under 1 s). If the bar fills while it rests, you see **EYE RESTS** with the
  seconds.
- **The keystone, LEGEND OF THE HUNT:** every **8th Perfect Shot is LEGENDARY** (**LEGENDARY
  SHOT!**): 80% harder than a plain arrow, +50% crit, ignores 40 defense, pierces everything and
  bursts in gold; and **every prey that falls inside the Eye keeps it open 1 s longer** (3 s at most
  per Eye: **+1 s** shows).

## 6. The 3 tiers of your mechanic (they grow with the world)

| Tier | Unlocks at | The Eye | Perfect Shots | Concentration |
|---|---|---|---|---|
| **Awakened** | Wall of Flesh | 5 s | +35% | -- |
| **Deep** | Plantera | **6 s** | **+10% more** | fills **20%** faster; a blow takes **15%** less |
| **Perfect** | Moon Lord | **7 s** | **+20% more** | **40%** faster; **30%** less |

> 🔔 **How you find out:** when Plantera dies (and later the Moon Lord), about two seconds after,
> the Awakening ceremony plays again with the banner **YOUR MECHANIC DEEPENS** and the line of what
> the Eye gained; the chat repeats it. It shows once per character and tier.

## 7. The passive tree (Bow branch)

Nineteen nodes in a chain and the keystone. Each gives **a bonus for any Ranger** and **a turn of
the hunt for the Archer**:

| Node | Cost | Any Ranger | The Archer |
|---|---|---|---|
| **Bow Precision** | 1 | +5% ranged attack speed | your arrows fly 10% faster |
| **Eagle Eye** | 1 | +10% crit | patience fills the bar 50% faster |
| **Hunter Instinct** | 2 | +15% arrow damage | a foe your arrows fell fills 22 |
| **Piercing Shot** | 2 | +5 armor penetration | a Perfect Shot pierces 3 more foes |
| **Storm of Arrows** | 3 | +10% ranged attack speed | a Perfect Shot hits 45% harder, not 35% |
| **Marksman** | 3 | +8% ranged damage | distance gives half again: up to +60% at 50 tiles |
| **True Flight** | 3 | +8% crit | a Perfect Shot ignores 30 defense, not 15 |
| **Volley** | 4 | +8% ranged attack speed | +25% to a foe at full health |
| **Hunter's Mark** | 4 | +6% ranged damage | your arrows hit your prey 20% harder, not 10% |
| **Tracker** | 4 | +4% crit | every arrow that strikes your prey fills 8, not 5 |
| **Steady Hands** | 5 | +4 defense | a blow takes half the Concentration |
| **Keen Talons** | 5 | +5 armor penetration | in the Eye, your arrows bend twice as hard, from 50 tiles |
| **Long Watch** | 5 | +5% ranged damage | the Hawk's Eye lasts 1 s longer |
| **Tireless Pursuit** | 6 | +20 max life | the mark jumps up to 45 tiles, and the jump fills 15 |
| **Exposed Prey** | 6 | +5 armor penetration | your arrows ignore 15 of your prey's defense |
| **Full Draw** | 6 | +5% ranged damage | the bar's bonus doubles: +10% from 31, +20% and +10% crit from 61 |
| **Flurry** | 7 | +4% crit | after the Eye closes, your bows shoot 15% faster until the key is ready |
| **Unblinking** | 7 | +20 max life | the key rests 8 s after the Eye, not 10 |
| **Sky Sovereign** | 7 | +5% ranged damage | every Perfect Shot gains another +10% (and the Legendary) |
| **LEGEND OF THE HUNT** (keystone) | 8 | -- | every 8th Perfect Shot is Legendary, and every prey that falls inside the Eye lengthens it 1 s (3 s at most) |

(The keystone was **HAWKEYE** up to 0.7: +30% crit for -12% damage, with nothing of the hunt in it.
Whoever had it gets their 5 points back; the branch's filler nodes are refunded too.)

## 8. Stats -- what to raise

**Bow affinity first** (it decides the subclass and gives ranged crit). Then **Power** (+0.25% all
damage per point: it multiplies every arrow, **and with them the Perfect Shots**), **Precision**
(+0.1% crit per point: the Eye already adds +20%, and a crit doubles the hit) and **Vitality** (+3
life and +0.05% damage reduction per point: every blow costs Concentration, and you have to keep
shooting). **Focus is useless**: it is mana.

## 9. Bows by stage -- the Archer's arsenal

All of them sit between **0.85x and 1x** the vanilla bow of their stage, counting the arrow and
what their signature adds on one foe (the Tsunami with its five arrows, the Phantasm with its
four). Everything else -- the hunt, the tree, the gear -- goes on top.

| Bow | Where | Damage / time | Signature |
|---|---|---|---|
| **Hunter's Branch** | 12 wood + 4 gel, work bench | 5 / 23 t | its arrows fly a little faster |
| **Woodland Longbow** | The Merchant, after the Eye of Cthulhu | 9 / 24 t | up to +20% damage with distance: from 15 tiles, in full at 40 |
| **Falcon Bow** | 8 evil bars + 10 wood, anvil | 10 / 24 t | every third arrow hits 30% harder, with +15% crit |
| **Wind Whisper** | Sky island chests | 9 / 20 t | its arrows pierce one more and accelerate |
| **Jungle Stinger** | 8 stingers + 6 spores + 3 vines, anvil | 8 / 22 t | poisons, and hits a poisoned foe 15% harder |
| **Corrupt Hunter** | 12 demonite + 8 shadow scales | 15 / 18 t | Ichor: lowers their defense |
| **Crimson Hunter** | 12 crimtane + 8 tissue samples | 15 / 18 t | crits heal you 3 life |
| **Molten Longbow** | 14 hellstone, anvil | 24 / 20 t | burns; a Perfect Shot bursts and burns the foes around for half the hit |
| **Longbow** | On promotion | 36 / 26 t | -- |
| **Mythril Precision Bow** | 12 mythril/orichalcum + 6 souls of light | 25 / 16 t | a Perfect Shot ignores 20 defense |
| **Frostpiercer** | Ice Mimic (1 in 3) | 32 / 16 t | chills and frostburns; a Perfect Shot freezes normal foes |
| **Chlorophyte Sniper Bow** | 14 chlorophyte | 58 / 13 t | its arrows correct their course toward nearby foes |
| **Eclipse Recurve** | Mothron (1 in 5) | 145 / 13 t | pierces four more, and hits 15% harder for every foe it already passed |
| **Temple Judgement** | Golem (1 in 3) | 174 / 15 t | a Perfect Shot pierces everything and releases a shockwave: half the hit to the foes around |
| **Dragonbone Bow** | Duke Fishron (1 in 4) | 107 / 15 t | every arrow looses a dragon that strikes each foe in its path once, for 60% |
| **Celestial Horizon** | 6 fragments of each pillar, Ancient Manipulator | 144 / 14 t | every 8th Perfect Shot calls a rain of five stars on the target, 40% each |
| **Eternal Horizon** | 16 luminite + 10 solar + 10 stardust | 147 / 14 t | every 3rd Perfect Shot looses a Constellation Arrow: it strikes each foe once, ignores half their defense and hits up to twice as hard with distance |

(Up to 0.8 the bows ran from 0.5x -- the Temple Judgement -- to 2.4x -- the Falcon Bow -- their
stage: the early ones were fast bows at full damage, and the arrow, counted on every shot, doubled
them.)

## 10. Armour and accessories

**Armour:** a ladder, each rung one part of the hunt (the set bonus only works as an Archer; the
pieces give damage and crit to any Ranger):

| Set | Stage | Set bonus |
|---|---|---|
| **Hunter's Garb** | Pre-hardmode (bones and cobwebs) | Concentration fills 30% faster (any Ranger) |
| **Stalker** | Adamantite / titanium + souls of night | **THE PREY:** your arrows hit it 10% harder, and every one that strikes it fills 50% more |
| **Hawkeye Garb** | Chlorophyte + souls of sight | **THE RHYTHM:** Concentration fills 40% faster, and the key rests 2 s less after the Eye |
| **Sunhawk** | Shroomite + Nullsteel + souls of flight (after Golem) | **THE EYE:** it lasts 1 s longer, its Perfect Shots hit 15% harder, and it leaves you 30 Concentration as it closes |

**Accessories -- the hunt family:** they fuse, and a fused piece gives what its parts gave in **a
single slot** plus its own gift (and will not be worn beside what it absorbed):

```
Hunter's Lens -+- Falcon Eye ----+
               +- Steady Nerve --+- Huntmaster's Scope -+
Eternal Sight ------------------------------------------+- Covenant of the Hunt
```

| Accessory | Recipe | What it gives |
|---|---|---|
| **Hunter's Lens** | Aglet + 8 leather + 10 feathers, anvil | Concentration 25% faster, +4% crit (any Ranger) |
| **Falcon Eye** | Lens + Magic Quiver + Ranger Emblem | the Lens's share, +6% damage; the Eye lasts 1 s longer and its Perfect Shots hit 15% harder |
| **Steady Nerve** | Lens + Cross Necklace + 8 hallowed bars | the Lens's share, +4% damage and +5 defense; a blow takes 65% less and your prey fills 25% more |
| **Huntmaster's Scope** | Falcon Eye + Steady Nerve + 10 shroomite | both in one slot, and the key rests 1 s less after the Eye |
| **Eternal Sight** | Soul of the Hunt + Avenger Emblem + 12 luminite | the Ranger's capstone: it feeds all three Ranger mechanics |
| **Covenant of the Hunt** | Scope + Eternal Sight + 8 luminite | the whole family and the Eternal Sight in one slot, and your arrows hit your prey 10% harder |

## 11. 🔁 The combat loop

**The rhythm:** Q to mark -> shoot it: every arrow that strikes it fills 5 -> **full bar: Q** ->
five seconds of Perfect Shots that seek it -> the key rests -> fill the bar again (the prey stays
marked).

**Against a boss:** mark it at the start -- the golden corners tell you it is still your prey --,
get **far away** (30 to 50 tiles: up to +40%) and shoot it without stopping: the bar fills in
seconds. **Open the Eye when the boss can really be hit** (not when it turns invulnerable or
vanishes): it is five seconds, used or not. Between Eyes, a high bar already gives you +10%. **From
Plantera** the Eye lasts 6 s and hits harder; **from the Moon Lord**, 7 s.

**Against hordes:** mark one; when it falls, the mark jumps to the next by itself. Hunter Instinct
gives you 22 back for every kill, Piercing Shot pierces rows inside the Eye, and the Molten Longbow
and the Temple Judgement burst among them with every Perfect Shot.

**When NOT to open the Eye:** with nothing to shoot, or with the boss invulnerable: the Eye lasts
what it lasts, and the bar does not fill while it runs.

**Patience is your safety net:** if you have to stop shooting to dodge, the bar fills by itself
(faster standing still) -- unless a foe is on top of you.

> 📋 **When the boss dies**, the damage meter grows with the **YOUR FIGHT** card: hits taken,
> damage taken and deaths.

## 12. Common mistakes

- ❌ **Q does nothing** -> the key is unassigned (§3), or there is no foe near your cursor (**NO
  PREY**), or the Eye is resting (**HAWK'S EYE x s**).
- ❌ **The bar does not rise** -> while you shoot, only the arrows that **strike your prey** fill
  it: mark it (Q) and aim at it. Patience only counts when you are not shooting, and not with a foe
  within 12 tiles. During the Eye it does not rise.
- ❌ **I lost my prey** -> it fell with no one within 30 tiles to jump to, or it despawned; mark it
  again.
- ❌ **My Perfect Shots do not seek** -> they only bend toward your prey, and within 40 tiles at
  most (50 with Keen Talons). Without a prey they fly straight.
- ❌ **My Concentration dropped all at once** -> a blow takes 30. Steady Hands, the Steady Nerve and
  the tiers soften it.
- ❌ **I am waiting for the Perfect Shot at a full bar** -> since 0.8 it no longer fires by itself:
  a full bar waits for Q, and opens the Eye.

---

## 13. Boss by boss -- PRE-HARDMODE

> ⚠️ **Before the Wall you are NOT an Archer yet** -- you are a base Ranger. You have no prey and no
> Eye, but **you already learn Concentration** (patience fills it, its bonus raises your arrows,
> and every shot spends 10) and **the mod's bows are already yours**. Your pre-HM goal: **raise Bow
> affinity** to come out an Archer.

| Boss | Bow | Armour | Accessories |
|---|---|---|---|
| **King Slime** | **Hunter's Branch** (wood + gel) | Vanilla / the mod's ore | Hermes Boots, Cloud in a Bottle |
| **Eye of Cthulhu** | Hunter's Branch -> **Falcon Bow** (evil bars) or **Wind Whisper** (sky islands) | Vanilla | **Hunter's Lens** (Aglet + leather + feathers) |
| **Eater / Brain** | **Woodland Longbow** (the Merchant, after the Eye) / Falcon Bow | Vanilla / **Hunter's Garb** | Hunter's Lens |
| **Queen Bee** | **Jungle Stinger** (stingers + spores + vines) | Hunter's Garb | Hunter's Lens |
| **Skeletron** | **Corrupt / Crimson Hunter** (their bars + scales or tissue) | Hunter's Garb | Hunter's Lens, Obsidian Skull |
| **Deerclops** | Corrupt / Crimson Hunter | Hunter's Garb | Hunter's Lens |
| **Prototype-01** (the mod's boss) | **Molten Longbow** (hellstone) | Hunter's Garb | Hunter's Lens, boots + balloon |
| **Wall of Flesh** | Molten Longbow: the best bow for the Wall | Hunter's Garb | Hunter's Lens, Archery potions |

**How to summon Prototype-01:** the **Corrupted Soul Core** -- buy it from the Eternal for 3 gold as
soon as you carry a class Soul, or craft it at an anvil from 2 Ancient Battery + 6 Energy Crystal +
10 Damaged Circuit. It closes pre-hardmode.

> ✨ **Killing the Wall at level 20 makes you an Archer** and you receive the **Longbow (36 / 26 t)** and 250
> wooden arrows. Here the prey, the Hawk's Eye and the other half of the nodes begin.

---

## 14. Boss by boss -- HARDMODE

> Now you ARE an Archer: you have the prey, the full Concentration and the Hawk's Eye. Your
> mechanic's unlocks: **Deep on killing Plantera** (the Eye lasts 6 s and hits harder), **Perfect
> on killing the Moon Lord** (7 s). **Golden rule:** mark, hunt, and open the Eye where it counts.

| Boss | Bow | Armour | Key accessories |
|---|---|---|---|
| **Queen Slime** | Longbow -> **Mythril Precision Bow** (mythril + souls of light) | **Stalker** (adamantite / titanium + souls of night): your prey fills more | Hunter's Lens -> **Falcon Eye** (Lens + Magic Quiver + Ranger Emblem) |
| **The Twins** | Mythril Precision Bow; mark them one at a time | Stalker | Falcon Eye |
| **The Destroyer** | **Frostpiercer** (Ice Mimic) or Mythril; Piercing Shot pierces its segments | Stalker | Falcon Eye, **Steady Nerve** (Lens + Cross Necklace + hallowed bars) |
| **Skeletron Prime** | Frostpiercer / Mythril Precision Bow; mark him, not the arms | Stalker | Falcon Eye + Steady Nerve |
| **Prototype-02** (the mod's boss) | **Chlorophyte Sniper Bow** (chlorophyte) | **Hawkeye Garb** (chlorophyte + souls of sight): the Eye comes back sooner | Falcon Eye + Steady Nerve |
| **Plantera** 🔓 Deep | Chlorophyte Sniper Bow: it corrects its course toward her | Hawkeye Garb | With shroomite, **Huntmaster's Scope** (Falcon Eye + Steady Nerve): both in one slot |
| **Golem** | **Eclipse Recurve** (Mothron) -> after it, **Temple Judgement** (1 in 3) | Hawkeye Garb -> **Sunhawk** (shroomite + Nullsteel + souls of flight): the Eye longer and stronger | Huntmaster's Scope |
| **Duke Fishron** | Temple Judgement -> after it, **Dragonbone Bow** (1 in 4) or the Tsunami | Sunhawk | Scope |
| **Empress of Light** | Dragonbone Bow / Tsunami | Sunhawk | Scope, Avenger Emblem |
| **Lunatic Cultist** | Dragonbone Bow | Sunhawk | Scope |
| **Pillars** | **Celestial Horizon** (six fragments of each pillar) | Sunhawk | Scope |
| **Moon Lord** 🔓 Perfect | Celestial Horizon -> after it, **Eternal Horizon** or the Phantasm | Sunhawk | **Eternal Sight** -> with the Scope and 8 luminite bars, **Covenant of the Hunt**: the whole family in one slot |

**How to summon Prototype-02:** the **Awakened Soul Core** -- 6 Prototype Core (from Prototype-01) +
3 Souls of Might + 3 of Sight + 3 of Fright, at a Mythril/Orichalcum anvil. After the three
mechanical bosses.

> ✨ **Against multi-part bosses (the Twins, the Destroyer, the Moon Lord):** mark the part you are
> shooting; when it falls, the mark jumps to the next, and the Eye bends your arrows toward it.
