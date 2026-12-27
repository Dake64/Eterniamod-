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

Any **bleeding blade**. As a Swordsman your hits **always** open a wound (you skip the roll the
other Warriors make), and since 0.12 **every sword fights in its own way**: one lays traps, one is a
whip of bone, one beats like a heart. Pick by damage **and by how you like to fight**.

(The numbers, the recipes and what each one does come out of the game, as of 0.12. **Left** and
**right** are the clicks; **hold** is keeping the button down.)

| When | Weapon | Damage | What it does | How to get it |
|---|---|---|---|---|
| From the start | **Training Blade** | 8 | Two cuts, then a third that goes where you aim: up lifts, down pins | 10 Wood |
| From the start | **Serrated Iron Blade** | 9 | **Hold left** to saw inside the foe, let go to tear the wound open | **Training Blade** + 8 Iron/Lead Bar |
| From the start | **Silverlight Rapier** | 10 | **Left:** Quick stitches, and a lunge after every three. **Right:** Pass through the foe untouched | **Training Blade** + 8 Silver/Tungsten Bar |
| From the start | **Hunter's Warblade** | 15 | **Left:** A folding blade: short and quick, or long and heavy. **Right:** Change it; the change strikes too | **Serrated Iron Blade** + 10 Gold/Platinum Bar |
| The evil biome, the jungle, the Underworld | **Dread Reaver** | 19 | Every cut drags foes in; the third is the harvest, double on the dying | Dropped by Eye of Cthulhu (50%) |
| The evil biome, the jungle, the Underworld | **Corruptor's Ripper** | 16 | **Left:** Low backhand cuts and a stab that spits cursed flame. **Right:** Leave its jaws in the ground as a trap | **Serrated Iron Blade** + 1 Light's Bane/Blood Butcherer + 5 Shadow Scale/Tissue Sample |
| The evil biome, the jungle, the Underworld | **Revenite Cleaver** | 22 | A heart beats in it: cut on the beat for a far heavier blow | 14 Revenite Bar |
| The evil biome, the jungle, the Underworld | **Molten Gutripper** | 25 | **Hold left** to heat it; let go white-hot to split the ground | **Hunter's Warblade** + 1 Volcano |
| The evil biome, the jungle, the Underworld | **Thornrender** | 24 | **Left:** Every cut plants a thorn, up to 6. **Right:** They all bloom at once | 1 Blade of Grass + 12 Bee Wax, or dropped by Queen Bee (33.3%) |
| After Skeletron | **Bonewarden Sabre** | 19 | **Left:** Its spine lashes out 15 tiles and bends round walls. **Hold left** to keep it stretched | Chests of the Dungeon, or dropped by Dungeon enemies (1.7%) |
| After Skeletron | **Soulforged Sabre** | 30 | **Left:** Cuts enemy shots back at them; each one charges a chain of soul. **Right:** A guard that turns every shot | 10 Prototype Core, or dropped by Prototype-01 (always) |
| Early hardmode | **Bloodletter Blade** | 30 | **Left:** Two cuts, then a dash through the foe. **Right:** Give it 5% of your life: it grows for 8 s | Your gift when you awaken |
| Early hardmode | **Quicksilver Fang** | 32 | Dagger, sword or spear: it takes the shape the distance asks for | **Silverlight Rapier** + 10 Mythril/Orichalcum Bar |
| Early hardmode | **Sanguine Cleaver** | 48 | **Left:** Wide, heavy cuts. **Hold right** through three steps: the last throws the guillotine | **Molten Gutripper** + 10 Adamantite/Titanium Bar |
| After the mechanical bosses | **Hallowed Bloodletter** | 62 | **Left:** Three souls: wide cuts, long thrusts or two spinning blades. **Right:** Pass to the next soul | **Quicksilver Fang** + 1 Excalibur + 5 Soul of Might + 5 Soul of Sight + 5 Soul of Fright |
| After the mechanical bosses | **Nullsteel Reaver** | 62 | Up close a sword; far away it cuts through a rift where you point | **Revenite Cleaver** + 10 Nullsteel Bar |
| After the mechanical bosses | **Chlorophyte Hemoblade** | 64 | **Hold left:** Thrown, it saws where your cursor is and sheds hunting petals | **Thornrender** + 1 Chlorophyte Saber |
| After the mechanical bosses | **Soulforged Greatsaber** | 70 | **Left:** Heavy cuts; four that land load a soul cell, 3 at most. **Right:** Pull the trigger as it bites | **Soulforged Sabre** + 8 Refined Prototype Core, or dropped by Prototype-02 (always) |
| After Plantera | **Crimson Requiem** | 92 | **Left:** Two cuts and a toll; the fifth mark on a foe goes off. **Hold right:** Petals of blood follow your cursor | **Hallowed Bloodletter** + 1 Night's Edge + 1 Broken Hero Sword + 8 Chlorophyte Bar, or dropped by Mothron (25%) |
| After Golem | **Titan's Gutcleaver** | 84 | **Left:** A chop that breaks the ground and a heave that throws foes up. **Right:** Leap and fall blade first | **Sanguine Cleaver** + 8 Beetle Husk + 8 Chlorophyte Bar |
| After the Moon Lord | **Exsanguinator** | 112 | **Left:** Every thrust draws blood into the barrel. **Right:** Inject it all: the foe bursts from inside | **Crimson Requiem** + 1 Solar Eruption + 12 Luminite Bar |

**The slash that flies:** almost all your swords also throw a **bleeding slash** that opens wounds
and fills the drop. Use it against flying bosses. Before the Wall it deals 70% of the sword's
damage; in hardmode, 100%. It flies at most once every half second. The ones that already reach far
do not have it (the Bonewarden Sabre and the Chlorophyte Hemoblade), and the ones that change shape
only in one of their shapes (Hunter's Warblade, Quicksilver Fang, Hallowed Bloodletter and Nullsteel
Reaver).

## 10. Armour and accessories

**Armour:** a ladder: each of your sets **is made from the one before**. The pieces serve any
Warrior; the bonus of all three, from the second set on, only works as a Swordsman. The six made of
the mod's metals (Soulstone, Animite, Revenite, Wraithite, Aetherium and Nullsteel) serve **any
class**:

| When | Set | Defense | The pieces | With all three | Made of |
|---|---|---|---|---|---|
| From the start | **Soulstone** | 10 | +2% critical chance / +2% damage / +5% movement speed | +6% damage for your Soul's class | 33 Soulstone Bar |
| From the start | **Animite** | 16 | +4% critical chance / +4% damage / +8% movement speed | +10% damage for your Soul's class, and +2 defense | the Soulstone set + 27 Animite Bar |
| The evil biome, the jungle, the Underworld | **Steelbound** | 23 | +5% melee critical strike chance / +7% melee damage / +6% melee speed and movement speed | +3 max Combo, and the Combo window lasts 1 second longer | 50 Hellstone Bar + 20 Leather |
| The evil biome, the jungle, the Underworld | **Revenite** | 22 | +6% critical chance / +6% damage / +10% movement speed | +14% damage and +5% crit for your Soul's class, and +4 defense | the Animite set + 33 Revenite Bar |
| Early hardmode | **Hemocarnage** | 43 | +10% melee critical strike chance / +12% melee damage and a little life steal / +6% melee critical strike chance and +8% movement speed | Crimson Trail builds 60% faster | the Steelbound set + 31 Adamantite/Titanium Bar + 20 Soul of Night |
| Early hardmode | **Wraithite** | 36 | +6% critical chance / +7% damage / +3% crit and +10% movement speed | +16% damage for your Soul's class, and +4 defense | 48 Wraithite Bar |
| Early hardmode | **Aetherium** | 46 | +8% critical chance / +9% damage / +4% damage and +12% movement speed | +22% damage and +6% crit for your Soul's class, and +6 defense | the Wraithite set + 33 Aetherium Bar |
| After the mechanical bosses | **Gorewrought** | 53 | +10% melee critical strike chance / +14% melee damage and +6% melee speed / +8% melee critical strike chance and +10% movement speed | +20% damage against bleeding foes, your wounds bleed 3 seconds longer, and Crimson Execution hits twice as hard | the Hemocarnage set + 31 Hallowed Bar + 26 Soul of Fright |
| After the mechanical bosses | **Nullsteel** | 58 | +10% critical chance / +12% damage / +5% damage and +14% movement speed | +30% damage and +10% crit for your Soul's class, and +8 defense | the Aetherium set + 40 Nullsteel Bar |
| After Golem | **Carnifex** | 72 | +12% melee critical strike chance and +6% melee damage / +18% melee damage and +10% melee speed / +8% melee critical strike chance and +12% movement speed | Crimson Trail builds 30% faster and you deal +25% damage against bleeding foes. Crimson Execution hits 150% harder, and every foe it kills refunds 15 Trail | the Gorewrought set + 14 Beetle Husk + 21 Nullsteel Bar + 20 Soul of Fright |

Steelbound's bonus is for the Combo, not for bleeding; but your first hardmode set is made from it,
so do not throw it away.

**Accessories -- the Trail family:** they fuse, and a fused piece gives what its parts gave in **one
slot** plus a gift of its own (and is not worn beside what it absorbed). The table ends with the
ones that serve your whole class:

```
Bloodletter Band ─┬─ Hemophage Sigil ──┐
                  └─ Crimson Chalice ──┴─ Crimson Reliquary ─┐
Eternal Bulwark ─────────────────────────────────────────────┴─ Sanguine Covenant
```

| Accessory | What it does | Made of |
|---|---|---|
| **Bloodletter's Band** | You bank Crimson Trail 30% faster off every bleeding wound | 1 Shackle + 8 Demonite/Crimtane Bar + 6 Shadow Scale/Tissue Sample |
| **Hemophage Sigil** | Crimson Trail floods in 35% faster, +5% melee damage. Your technique comes back around | **Bloodletter's Band** + 1 Warrior Emblem + 10 Soul of Night |
| **Crimson Chalice** | Crimson Trail builds faster, and your crits drink it back as life | **Bloodletter's Band** + 1 Cross Necklace + 8 Soul of Fright |
| **Crimson Reliquary** | The Sigil and the Chalice, forged into one. Crimson Trail floods in 80% faster, +5% melee damage, +12% melee critical strike chance. Slow life regeneration and a little life steal | **Hemophage Sigil** + **Crimson Chalice** + 8 Soul of Sight |
| **Sanguine Covenant** | Crimson Trail floods in 130% faster, +17% melee damage, +12% melee critical strike chance, +12 defense. Slow life regeneration and a little life steal. Combo caps 5 higher and lasts 1.5s longer; your aura hits 20% harder and reaches 15% further | **Crimson Reliquary** + **Eternal Bulwark** + 8 Luminite Bar |
| **Soul of Steel** | For any Warrior. +6% melee damage, +3% crit, +4 defense | 12 Iron/Lead Bar + 6 Leather, or sold by the Eternal |
| **Chainbound Pauldron** | For any Warrior. +6% melee damage, +5 defense. When you are hit, its chains answer: your next melee or shield strike within 3 seconds deals 50% more damage | Dropped by Prototype-01 (always) |
| **Eternal Bulwark** | The Warrior's capstone. Shores up EVERY Warrior mechanic at once -- Combo, Crimson Trail and the aura -- so it fits whichever subclass you took | **Soul of Steel** + 1 Avenger Emblem + 12 Luminite Bar |
| **First Blood Spur** | For any Warrior. +4% melee critical strike chance. The first blow on a foe at full life deals 40% more damage | 1 Shackle + 8 Revenite Bar + 6 Shadow Scale/Tissue Sample |
| **Headsman's Buckle** | For any Warrior. +10% melee damage, +4% melee critical strike chance. The first blow on a foe at full life deals 40% more damage. Foes below a quarter of their life take 20% more from your blows | **First Blood Spur** + 1 Warrior Emblem + 8 Wraithite Bar + 8 Soul of Night |
| **Giantfall Gorget** | For any Warrior. +10% melee damage, +6% melee critical strike chance, +6 defense. The first blow on a foe at full life deals 40% more damage, and foes below a quarter of their life take 20% more. Every fifth blow in a row on the same foe lands twice, the second for 35% | **Headsman's Buckle** + 6 Beetle Husk + 8 Nullsteel Bar |
| **Ironfeather Wings** | For any Warrior. Allows flight and slow fall. Hold Down in the air to dive: the ground breaks where you land, for 45 melee damage within 7 tiles | 20 Soul of Flight + 10 Feather + 10 Wraithite Bar |
| **Meteorfall Wings** | For any Warrior. Allows flight and slow fall. Hold Down in the air to dive: the ground breaks where you land, for 95 melee damage within 9 tiles | **Ironfeather Wings** + 8 Nullsteel Bar + 8 Ectoplasm |
| **Winged Terraspark Boots** | Everything the Terraspark Boots do and everything your wings do, in one slot. Join them with another pair to change their wings: you get back the ones they had | 1 Terraspark Boots + 1 any wings + 5 Soul of Might + 5 Soul of Sight + 5 Soul of Fright |
| **Fourfold Wings** | Four wings, one of each Soul. Allows flight and slow fall, and hovering with Down while flying. Hold Down without flying to dive: the ground breaks where you land, for 170 melee damage within 11 tiles. Out of flight, they drink your mana for 2 more seconds; every minion slot in use adds flight time, up to 1.25 seconds. +10% ranged critical strike chance while you are in the air | **Meteorfall Wings** + 8 Refined Prototype Core + 10 Luminite Bar + 20 Soul of Flight |

> The Trail accessories **do nothing before the Wall**: you do not have the drop yet.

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

| Boss | Weapons | Armour | Accessories | How |
|---|---|---|---|---|
| **King Slime** | Serrated Iron Blade (9), Silverlight Rapier (10) | Soulstone (10) | Soul of Steel, Hermes Boots, Cloud in a Bottle | It stands still between jumps: hit it then, and clear the small slimes |
| **Eye of Cthulhu** | Hunter's Warblade (15), Silverlight Rapier (10) | Animite (16) | Soul of Steel, Band of Regeneration, Shackle | It comes to you: hit it on the turn after each charge |
| **Eater / Brain** | Dread Reaver (19), Hunter's Warblade (15) | Animite (16) | Soul of Steel, Feral Claws | Eater: stand where its body passes. Brain: the Creepers first |
| **Queen Bee** | Revenite Cleaver (22), Corruptor's Ripper (16) | Revenite (22) | Soul of Steel, Feral Claws, Shark Tooth Necklace | She charges in a straight line: jump, and hit her as she passes |
| **Skeletron** | Thornrender (24), Revenite Cleaver (22) | Revenite (22) | Soul of Steel, Feral Claws, Obsidian Skull | The hands first, then the head. Finish before dawn |
| **Deerclops** | Bonewarden Sabre (19), Thornrender (24) | Revenite (22) | Soul of Steel, Obsidian Shield | Stay close: far from everyone it cannot be hurt. Step out of the ice spikes |
| **Prototype-01** | Molten Gutripper (25), Thornrender (24) | Steelbound (23) | Soul of Steel, Obsidian Shield, Lightning Boots | It copies YOUR class. Its attacks come in order, then it rests with the core bare: hit then |
| **Wall of Flesh** | Soulforged Sabre (30), Molten Gutripper (25) | Steelbound (23) | Soul of Steel, Chainbound Pauldron, Rage and Ironskin Potions | A long bridge across the Underworld, and never stop walking |

**How to call Prototype-01:** with the **Corrupted Soul Core**. The Eternal sells it for 3 gold once
you carry a class Soul, or it is made at an anvil (2 Ancient Battery + 6 Energy Crystal + 10 Damaged
Circuit). It is **four bosses in one**: it takes the form of YOUR Soul, so to you it comes with a
sword in its hand, like a Warrior. Its attacks always come **in the same order**, and at the end it
rests **with its core bare**: that is your moment.

**What it drops:** Prototype Cores, Soul Alloy, the Soulforged Sabre, the accessory of its form (for
you, the **Chainbound Pauldron**) and the **Prototype Learning Module**, which gives **+5%
experience forever** (one per character).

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

| Boss | Weapons | Armour | Accessories | How |
|---|---|---|---|---|
| **Queen Slime** | Bloodletter Blade (30), Quicksilver Fang (32) | Hemocarnage (43) | Hemophage Sigil, Wings, Warrior Emblem | She lands between jumps: that is your moment. At half life she flies |
| **The Twins** | Sanguine Cleaver (48), Quicksilver Fang (32) | Hemocarnage (43) | Hemophage Sigil, Wings, Cross Necklace | One at a time: Spazmatism comes close by itself |
| **The Destroyer** | Sanguine Cleaver (48) | Hemocarnage (43) | Hemophage Sigil, Wings, Power Glove | Every segment that passes is a hit. Its probes drop hearts |
| **Skeletron Prime** | Sanguine Cleaver (48) | Hemocarnage (43) | Hemophage Sigil, Wings, Warrior Emblem | Go for the head, the arms can wait. Only at night |
| **Prototype-02** | Hallowed Bloodletter (62), Nullsteel Reaver (62) | Gorewrought (53) | Crimson Reliquary, Avenger Emblem, Mechanical Glove | Woken with the Awakened Soul Core, once the 3 mechanical bosses are down |
| **Plantera** | Chlorophyte Hemoblade (64), Hallowed Bloodletter (62) | Gorewrought (53) | Crimson Reliquary, Mechanical Glove, Charm of Myths | Dig a wide arena in the underground jungle before you break the bulb |
| **Golem** | Crimson Requiem (92), Chlorophyte Hemoblade (64) | Gorewrought (53) | Crimson Reliquary, Fire Gauntlet, Ankh Shield | It barely moves: stay on it, and jump its fists |
| **Duke Fishron / Empress of Light** | Titan's Gutcleaver (84), Crimson Requiem (92) | Carnifex (72) | Crimson Reliquary, Celestial Stone, Master Ninja Gear | Duke: on the beach, hit him as he charges. Empress: only at night |
| **Lunatic Cultist + Pillars** | Crimson Requiem (92), Titan's Gutcleaver (84) | Carnifex (72) | Crimson Reliquary, Celestial Shell, Ankh Shield | Never hit his copies. Then the 4 Pillars: kill their armies to drop the shields |
| **Moon Lord** | Crimson Requiem (92), Titan's Gutcleaver (84) | Carnifex (72) | Crimson Reliquary, Celestial Shell, Ankh Shield | Hit each eye while it is open: the hands, the head, then the core |
| **After the Moon Lord** | Exsanguinator (112) | Carnifex (72) | Eternal Bulwark, Sanguine Covenant | Luminite and the Pillars' fragments make your last pieces |

**How to call Prototype-02:** with the **Awakened Soul Core**. In hardmode the Eternal sells it for
12 gold, or it is made from 6 Prototype Core + 3 Soul of Might + 3 Soul of Sight + 3 Soul of Fright.
It drops the Refined Prototype Core and the Soulforged Greatsaber.

> 🩸 **Against multi-part bosses (Twins, Destroyer, Moon Lord):** from Plantera on, a single Q
> makes EVERY part bleed at once and each one pays you passive income. It's your mechanic's best
> scenario.
