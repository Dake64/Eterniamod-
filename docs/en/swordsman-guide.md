# Swordsman Guide

A complete guide to playing the Swordsman from scratch, as if you were watching a video of how
it's played. Every number comes from the code as of this guide; if the balance changes, check them.

---

## 1. What you are

The Swordsman is the **master of bleeding**. Your identity isn't one big hit — it's:
**make things bleed → store that blood in a gauge (the Crimson Trail) → spend it on an
Execution** that bursts everything bleeding around you.

## 2. How you become a Swordsman

**Before hardmode you are NOT a Swordsman** — you're a base Warrior. You become one when you
**kill the Wall of Flesh**, and your **highest affinity** decides the subclass.

- To become a Swordsman, your **Bleed affinity** must be the highest.
- You raise it by spending passive points in the **Bleed branch**.
- Before the Wall, talk to the **Eternal → "Read my soul"**: he tells you which subclass you're
  heading for.

> **All through pre-hardmode: raise the Bleed branch.** That's what guarantees the Swordsman.

## 3. ⚙️ Required setup (don't skip it)

tModLoader **does not bind the skill key automatically**. Go to
`Settings → Controls → Keybindings → Mod Controls → "Class Skill"`. If it's blank, give it a key.
Without this, your ability does nothing and looks broken. *(It's everyone's #1 mistake.)*

The **P** key opens your menu (Soul / Stats / Passives / Codex tabs). (It was M until
2026-09-19: M is the game's full map, and one press opened both.)

## 4. The gauge — how the Crimson Trail fills

It goes from **0 to 100** and shows as a **drop of blood** beside your character, at head height
(since 2026-12-19; it used to be a bar). It fills from the bottom and turns darker and thicker,
clotting, the more you have; **every 20, another drop lands beside it**, each its own size (alone
at 0, ringed with blood at 100). From 35 it runs down its front; under it, the number. The golden
rule:

> **You only collect from blood that is ALREADY flowing.** The hit that *opens* the wound gives nothing.

| Source | How much |
|---|---|
| Hitting an enemy **that is already bleeding** | **+3** (at most 2 collections every half second) |
| Every second, per enemy bleeding from your wound | **+1** (up to 3 enemies) |

Plus **+1 per Milestone**, and then multipliers (accessories, armour, mechanic tier).

Enemies you kill in one hit **give nothing** (they never got to bleed). It's a resource you
**build during the fight**, not something that's always full.

## 5. The Q — Crimson Execution

- **Costs 70.** (It was 50; raised in the 2026-09-12 playtest: the gauge filled too fast.) The
  drop has a **notch on its right at the 70% mark**: when the blood passes it, the notch turns gold
  and the drop **beats and drips**: you're ready. Full (100), it spills over.
- **Cooldown: 1 second.** (It was 1.5; lowered in the 2026-09-12 playtest.)
- It strikes **EVERY bleeding enemy** near you, all at once.
- **Damage per enemy = 50 + (your Bleed Affinity × 5).** With 80 affinity that's **450 per
  enemy**.

It always tells you what's going on:
- `CRIMSON 34/70` → you still need to charge
- `NOTHING BLEEDING` → nothing is bleeding nearby (it spends nothing; from Plantera on,
  `NOTHING IN RANGE`: nobody is near)
- `CRIMSON EXECUTION!` → it fires!

## 6. The 3 tiers of your mechanic (they grow with the world)

| Tier | Unlocked by | What changes |
|---|---|---|
| **Finisher** | Wall of Flesh | Radius 20 tiles. Finishes only what YOU made bleed |
| **Hemorrhage** | Plantera | Radius 32. The execution **makes the area bleed by itself**: whatever was ALREADY bleeding takes the hit; whatever wasn't is left **open** (`OPENED`) for your next Q. Killing a healthy enemy is Annihilation's job |
| **Annihilation** | Moon Lord | Radius 50. Anything left under 25% life **dies instantly** (bosses exempt) |

> 🔔 **How you find out (since 2026-09-12):** when Plantera dies (and later the Moon Lord), about
> two seconds later the Awakening ceremony plays again with the title **YOUR MECHANIC DEEPENS**:
> the banner says **HEMORRHAGE** (or **ANNIHILATION**) and explains in one line what changed; the
> chat repeats it in case you miss it among the loot. It shows once per character and per tier;
> if your world was already past Plantera, you'll see it the next time you enter.

## 7. The passive tree (Bleed branch)

Raise it in order. The best value:
- **Execution** (+15% vs bleeding) and **Exsanguinate** (+25% vs bleeding) — since everything you
  hit is already bleeding, they're always on.
- **Blood Tithe** (+2 Trail per hit), **Open Veins** (passive income counts 2 more enemies),
  **Merciless** (the execution costs 10 less) — they feed your resource.
- **Rupture** and **Hemoplague** — stronger, longer bleeding.

**After Merciless** (since 2026-09-13: seven real nodes instead of +2-affinity filler at 1 point;
costs keep climbing 5-5-5-6-6-6-7 and the keystone costs 8):

| Node | Cost | What it does |
|---|---|---|
| **Arterial Strike** | 5 | Crimson Execution hits 30% harder |
| **Clean Cut** | 5 | Your bleeding slash flies 25% farther |
| **Executioner's Eye** | 5 | Your crits against bleeding enemies deal 20% more |
| **Bloodrush** | 6 | +10% movement speed and +5% attack speed while something bleeds from your wound |
| **Blood Debt** | 6 | The Execution refunds 10 Trail if it kills |
| **Wide Cut** | 6 | The Execution reaches 4 tiles farther (at all three tiers) |
| **Deathmark** | 7 | Whatever survives your Execution takes 15% more damage from you for 5 s |

The full branch costs 84 points (36 up to Merciless, 40 for the seven new ones, 8 for the
keystone): a pure Swordsman reaches the keystone while already farming post-Moon Lord. That's on
purpose: the tree has to be bigger than your points so that choosing matters.

**Keystone (Hemorrhagic Frenzy):** +20% melee damage, but the execution costs **+25**. Take it
only if you want to hit hard and execute rarely. If you want to "execute a lot", **don't take it**.

## 8. Stats — what to raise

**Bleed Affinity, no question.** It's doubly valuable: it makes you a Swordsman **AND** it scales
the damage of your bleeding and your execution (`50 + affinity×5`). Every point there is worth
more than anywhere else.

## 9. Weapons by stage

Any **bleeding blade**. As a Swordsman your hits **always** apply bleeding (you skip the roll the
other Warriors make), so **pick by raw DAMAGE**.

| Stage | Weapon | Damage |
|---|---|---|
| Pre-HM | Bloodletter Blade | 30 |
| Post-Wall | Sanguine Cleaver (14 Adamantite/Titanium bars) | 48 |
| Mechanical bosses | Hallowed Bloodletter | 62 |
| Post-Plantera | Crimson Requiem | 92 |
| Endgame | Exsanguinator (Luminite bars) | 112 |

**Bonus:** your swords throw a **ranged bleeding slash** (25–40 tiles depending on the sword; the
three starter ones, shorter) that also bleeds and charges the gauge. Use it against flying
bosses. **Before the Wall the slash deals 70% of the sword's damage; in hardmode, 100%. It flies at most once every half second** (since 2026-09-24: on every swing, a fast sword threw it four times a second and hit twice as hard as a vanilla sword of its tier).

## 10. Armour and accessories

- **Pre-HM:** there's no bleed-oriented Warrior set (Steelbound powers Combo, another branch). Use
  generic ore (Revenite) or vanilla armour while you raise your affinity.
- **Hardmode — the Swordsman's ladder (three sets, three identities):**
  1. **Hemocarnage** (Adamantite/Titanium + Souls of Night; 43 def, pink-violet rarity) — *the
     economy*: Trail ×1.6. The technique always charged. From the moment you enter Hardmode.
  2. **Gorewrought** (Hallowed + Souls of Fright, 12/18/14 bars + 8/10/8 souls; 53 def, lime
     rarity) — *the wound*: **+20% damage against bleeding enemies, your wounds bleed 3 s
     longer and Crimson Execution hits ×2**. Pieces: +10% crit / +14% damage +6% speed /
     +8% crit +10% movement. It deliberately gives up Hemocarnage's extra Trail: it's the
     "I hit harder" answer to its "I execute more often"; you choose. From Skeletron Prime.
  3. **Carnifex** (6/8/6 Beetle Husk + 8/12/10 Nullsteel bars + 6/8/6 Souls of Fright; 72 def,
     cyan rarity) — *the executioner*, **the definitive pre-Moon Lord set**: Trail ×1.3, +25%
     against bleeding, the Execution hits ×2.5 **and every enemy it kills refunds 15 Trail** (the
     "toll": in a horde the Q chains by itself; against a boss it refunds nothing, because a boss
     never dies to the execution). Pieces: +12% crit +6% damage / +18% damage +10% speed / +8%
     crit +12% movement. From Golem: it carries you through Fishron, the Empress, the Cultist,
     the Pillars, and it's what you wear against the Moon Lord.
- **Accessories — the Trail family (since 2026-09-13 it fuses into one):**
  - **Bloodletter Band** (Shackle + 8 evil bars + 6 scales): ×1.3 and +4% crit. Does nothing pre-HM.
  - **Hemophage Sigil** (Band + Warrior Emblem + 10 Souls of Night): ×1.35 and +5% melee.
  - **Crimson Chalice** (Band + Cross Necklace + 8 Souls of Fright): ×1.35, +8% crit, regen and a
    little life steal.
  - **Crimson Reliquary** (Sigil + Chalice + 8 Souls of Sight, Mythril anvil): **both in a single
    slot** — ×1.8 Trail, +5% melee, +12% crit, regen and life steal. It gives the same as the two
    pieces (×1.82); the prize is the slot it frees.
  - **Sanguine Covenant** (Reliquary + Eternal Bulwark + 8 Luminite bars, Ancient Manipulator;
    post-Moon Lord): **the whole family and the Warrior capstone on one finger** — ×2.3 Trail,
    +17% melee, +12% crit, +12 defense, regen, and what the Bulwark gave the Fighter and the
    Guardian. Three slots → one.
  - **Rule:** a combined piece **can't be equipped next to the pieces it absorbed** (the game
    refuses the drag): the multipliers multiply and would count twice.

## 11. 🔁 The combat loop

**Against groups:** hit to make several enemies bleed → the drop fills → once its notch turns
gold (70), **Q** → you burst everything that bleeds.

**Against a boss:** hit it (it bleeds from the first hit, you collect +1/s) → use the ranged slash
when it pulls away → save the Q for when you have 70 and it's still bleeding nearby.

**From Plantera on** everything changes: a single Q makes everything within 32 tiles bleed, so
against multi-part bosses (Moon Lord) one press sets them all bleeding at once. Mind the order:
the Q **cuts what was already bleeding and opens what wasn't** (you'll see `OPENED`); it doesn't
kill a healthy enemy — that's Annihilation, from the Moon Lord on. The rhythm is to open with one
Q (or with the sword) and execute with the next.

## 12. Common mistakes

- ❌ **The Q does nothing** → the key isn't bound (§3).
- ❌ **The gauge doesn't rise** → you're hitting enemies that aren't bleeding yet, or killing them
  in one hit.
- ❌ **`NOTHING BLEEDING` shows up** → the bleeding ran out; hit and execute more often.
- ❌ **Raising stats other than Bleed Affinity** → you're leaving damage on the table.

---

## 13. Boss progression — PRE-HARDMODE

> ⚠️ **Before the Wall you are NOT a Swordsman yet** — you're a base Warrior. You have no Crimson
> Trail and no Q; your bleeding is just a damage-over-time. That's why the Trail accessories
> (Bloodletter Band, Hemophage Sigil…) **do nothing here** — use normal melee accessories.
> Your only pre-HM goal: **raise Bleed affinity** in the tree to become a Swordsman.

**The mod's pre-HM ores** (present from the start, by depth): **Soulstone** (T1,
surface/underground) → **Animite** (T2) → **Revenite** (T3, deep caverns). Each has its own
armour set and bar.

| Boss | Bleeding sword (how to get it) | Armour | Accessories (vanilla) |
|---|---|---|---|
| **King Slime** | Serrated Iron Blade (9) — 8 iron/lead bars + 5 wood | Soulstone (8/14 bars) or vanilla | Hermes Boots, Cloud in a Bottle, Shackle |
| **Eye of Cthulhu** | Silverlight Rapier (10, silver/tungsten) → EoC drops the **Dread Reaver (19)** at 50% | Soulstone / Animite | + Band of Regeneration |
| **Eater / Brain** | **Corruptor's Ripper (16)** — 10 demonite/crimtane bars + 5 scales/tissue; or Hunter's Warblade (15, gold/platinum) | Animite (10/16 bars) | + Feral Claws (melee speed) |
| **Queen Bee** | **Thornrender (24)** — she drops it at 33%, or 12 wax + 8 stingers + 6 spores | Animite / Revenite | + Shark Tooth Necklace |
| **Skeletron** | Thornrender / **Bonewarden Sabre (19)** — dungeon chests, or 1/60 from Angry Bones, Dark Caster and Cursed Skull | Revenite (12/20 bars) | + Obsidian Shield |
| **Deerclops** | Bonewarden Sabre (19) | Revenite | + Fledgling Wings if you have them |
| **Prototype-01** (the mod's boss) | **Revenite Cleaver (22)** (14 Revenite bars) or **Molten Gutripper (25)** (12 hellstone + 5 wood) | **Revenite** (the mod's pre-HM top) or Steelbound (hellstone; its bonus is Combo, not bleeding) | Feral Claws, Cross Necklace, boots + balloon |
| **Wall of Flesh** | **Soulforged Sabre (30)** — Prototype-01 drops it; it's melee and **doesn't bleed**, but it's by far the best pre-HM DPS (30/20 and its crescent). A bleeding alternative: Molten Gutripper (25) | Revenite or vanilla Molten | Wings, Feral Claws, Rage/Lifeforce potions |

**How to summon Prototype-01:** the **Corrupted Soul Core** — buy it from the Eternal for 3 gold
once you carry a class Soul, or craft it at an anvil with 2 Ancient Battery (1/20 from Dungeon
enemies) + 6 Energy Crystal (1/4 from Meteor Heads) + 10 Damaged Circuit (1/2 from the Dungeon).
All pre-hardmode. It closes pre-hardmode: go with your Wall kit.

**What Prototype-01 drops:** 8-15 Prototype Core, 2-4 Soul Alloy, the Soulforged Sabre and, since
2026-09-13, the **Prototype Learning Module**: a consumable you raise over your head like a Life
Crystal that gives you **+5% experience forever**. It's **one per character**: a second copy can't
be used (its tooltip says so) and is only good for another player or for selling.

> 🩸 **When you kill the Wall at level 20 you become a Swordsman** and receive the **Bloodletter Blade (30)** —
> your signature weapon. Here the Crimson Trail and the Q begin. From here on, a sword that
> **bleeds** is always worth more than one that hits a little harder and doesn't bleed (the
> Sabre): the Trail is paid for with open wounds.

---

## 14. Boss progression — HARDMODE

> Now you ARE a Swordsman: you have the gauge, the Q, and the Trail accessories work. Your
> mechanic's unlocks: **Hemorrhage when Plantera dies**, **Annihilation when the Moon Lord dies**.

**The mod's HM ores** (seeded when you enter Hardmode): **Wraithite** (caverns) → **Aetherium**
(deep caverns) → **Nullsteel** (near the underworld). All three have a set and a bar; Nullsteel
also makes the **Nullsteel Reaver (62)**.

| Boss | Bleeding sword | Armour | Key accessories |
|---|---|---|---|
| **Queen Slime** | Bloodletter Blade (30) → **Quicksilver Fang (32)** (12 Mythril/Orichalcum + 4 wood) | Wraithite → **Hemocarnage** as soon as you have Adamantite/Titanium (12/18 bars + Souls of Night) | **Hemophage Sigil** (Bloodletter Band + Warrior Emblem + 10 Souls of Night): ×1.35 Trail. Wings, boots |
| **The Twins** | **Sanguine Cleaver (48)** (14 Adamantite/Titanium bars + 6 wood) — use the **ranged slash** (reaches ~28 tiles; the charged guillotine, 16-23), they fly | Hemocarnage (+60% Trail) | Hemophage Sigil, Mechanical Glove, wings |
| **The Destroyer** | Sanguine Cleaver (48) — your bleeding catches on **every segment** | Hemocarnage | Hemophage Sigil, Ankh Shield in progress |
| **Skeletron Prime** | Sanguine Cleaver (48) → with the three mechs dead, **Hallowed Bloodletter (62)** (14 Hallowed + 5 Might + 5 Sight + 5 Fright) | Hemocarnage → once Prime falls, **Gorewrought** (12/18/14 Hallowed + 8/10/8 Souls of Fright): +20% vs bleeding, +3 s wounds, Q ×2 | + with Souls of Fright, **Crimson Chalice** (Bloodletter Band + Cross Necklace + 8 Souls of Fright): ×1.35; with the Sigil, ×1.82 |
| **Prototype-02** (the mod's boss) | Hallowed Bloodletter (62) / Nullsteel Reaver (62) | Gorewrought | With the three mechs dead, **Crimson Reliquary** (Sigil + Chalice + 8 Souls of Sight): both in one slot, ×1.8 |
| **Plantera** 🔓 | Hallowed Bloodletter / Nullsteel Reaver (62) / **Chlorophyte Hemoblade (64)** (16 bars) | Gorewrought | Crimson Reliquary |
| **Golem** | Chlorophyte Hemoblade (64) → its Beetle Husks make the next one | Gorewrought → with its Beetle Husks, **Carnifex** (6/8/6 Husk + 8/12/10 Nullsteel + 6/8/6 Souls of Fright): the definitive pre-Moon Lord set | Fire Gauntlet, Celestial Stone |
| **Duke Fishron** | **Titan's Gutcleaver (84)** (8 Beetle Husk + 12 Chlorophyte) | Carnifex | Wings are a must, Celestial Shell |
| **Empress of Light** | Titan's Gutcleaver (84) | Carnifex | Ankh Shield, Master Ninja Gear |
| **Lunatic Cultist** | **Crimson Requiem (92)** (Broken Hero Sword + 12 Hallowed + 8 Chlorophyte; Mothron drops it at 25%) | Carnifex | the full kit |
| **Moon Lord** 🔓 | Crimson Requiem (92) → after the Pillars, **Exsanguinator (112)** (16 Luminite bars + 10 solar fragments) | Carnifex (Trail ×1.3, +25% vs bleeding, Q ×2.5 and 15 Trail per kill) | **Eternal Bulwark** (Soul of Steel + Avenger Emblem + 12 Luminite bars): ×1.3 Trail + 12% melee → with the Reliquary and 8 Luminite bars, **Sanguine Covenant**: the whole family in one slot (×2.3, +17% melee, +12 def) |

**How to summon Prototype-02:** the **Awakened Soul Core** — 6 Prototype Core (from Prototype-01)
+ 3 Souls of Might + 3 of Sight + 3 of Fright. In other words, after the three mechs. It drops
the **Soulforged Greatsaber (70, melee, doesn't bleed)**: strong raw damage (about a Chlorophyte
Hemoblade's), but no Trail. Good for Golem/Duke if you're missing the Titan's; a bad idea if you
rely on the Q.

> 🩸 **Against multi-part bosses (Twins, Destroyer, Moon Lord):** from Plantera on, a single Q
> makes EVERY part bleed at once and each one pays you passive income. It's your mechanic's best
> scenario.

> **Armour note:** there's no bleed-oriented pre-HM Warrior set (Steelbound powers Combo). Until
> Hemocarnage, use the mod's ores or vanilla — what matters pre-HM is the affinity.
