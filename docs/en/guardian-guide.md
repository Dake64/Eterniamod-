# Guardian Guide

A complete guide to playing the Guardian from zero, as if you were watching a video of how it's
played. Every number comes from the code as of this guide; if the balance changes, check them.

> Status as of 2026-09-19: **finished subclass** (the third, after the Swordsman and the Fighter).
> The full pass is done (Guard and Bastion, the drawn aura, the signatures and shapes of the
> thirteen shields, Rampart, the accessory family, the 19 Defense nodes, the reworked keystone)
> and the owner played it and balanced it live on 09-18 (shield damage, the tree's defense, the
> aura's reach). The numbers in this guide are the ones that ship in 0.4.

---

## 1. What you are

The Guardian is **the wall that hits back**. Your identity isn't hitting — it's:
**raise the shield → let the aura pulse damage into everything around you → take the hits to
fill your Guard → plant the Bastion → give it all back at once in a Retaliation.**

- Your weapon is the **shield**: hold the click and it goes up; after half a second it projects
  the **Defensive Aura**, a ring (8–13 tiles depending on the shield) that pulses damage into
  everything inside it for as long as you hold it up. With the shield up you take **10% less**
  damage.
- **Your damage is your defense.** The aura of any Warrior with a shield adds **+1 base damage
  for every 6 points of defense** (with 25 defense a Wooden Shield of 9 becomes 13; with 93, an
  Eternal Aegis of 86 becomes 101), and the promoted Guardian gets 25% more on top. Shields have
  their own damage class ("shield damage"): everything that raises the aura (armour, tree,
  accessories, sets) is a stat of the weapon, **the number in the inventory changes as soon as
  you put a piece on**, and the aura hits exactly that number.
- **The Reflect** (from the promotion on): every hit you take is returned to everything within
  **11 tiles** (half the hit + your defense). Automatic; it grows with the world (§6).
- **Every shield has ITS signature and ITS shape** (§9): splinters, temper, frost, rot,
  eruption, sanctuary, discipline, resonance, radiance, eclipse, plague, lunar tide, aegis.
- You'll see all of it: the aura is **drawn** (a ring that flashes with every pulse that lands),
  it sounds when it forms and when it lands, and over your head there's a **readout**: the Guard
  is **a shield that fills from the tip** (planted, the same shield in gold emptying with the
  Bastion), with the Bastion's state and what the Reflect does at your tier. In multiplayer the
  others see your Bastion too.

## 2. How you become a Guardian

**Before hardmode you are NOT a Guardian** — you're a base Warrior. You become one by **killing
the Wall of Flesh at level 20**, and your **highest affinity** decides the subclass.

- To come out a Guardian, your **Defense affinity** must be the highest.
- You raise it by spending passive points in the **Defense branch**.
- Before the Wall, talk to the **Eternal → "Read my soul"**: he tells you which subclass you're
  heading for.

> **All through pre-hardmode: raise the Defense branch.** It's what guarantees coming out a
> Guardian — and, unlike other branches, **it already works before the promotion**: every node
> widens your aura and several make it hit harder or pulse faster (§7). A Warrior with a shield
> plays Guardian from day one; what the promotion adds is the extra quarter of damage, the
> Reflect, the Guard and the Bastion.

## 3. ⚙️ Required setup (don't skip it)

tModLoader **doesn't bind the skill key automatically**. Go to
`Settings → Controls → Keybindings → Mod Controls → "Class Skill"`. If it's blank, give it a key.
Without this, your ability does nothing and looks broken. *(It's everyone's #1 mistake.)*

The **P** key opens your menu (Soul / Stats / Passives / Codex in tabs). (It was M until
2026-09-19: M is the game's full map, and a single press opened both.)

## 4. The bar — how the Guard charges

A bar from **0 to 100**. Golden rule:

> **It only rises with the shield UP.** Shield down, no Guard.

| Source | How much |
|---|---|
| An aura pulse that **lands** | **+4** (+1 for each extra enemy under the aura, cap 8) |
| A hit you **take** with the shield up | **+12** |
| Shield down | 2 s of grace; then it drops 1 point every 4 ticks (empty in ~7 s) |

Multipliers: Shield Wall ×1.25 (tree), Training Shield ×1.25 (while you hold it), Wardstone
×1.15, Rampart ×1.2. **Steadfast** makes it never drop with the shield down.

Tanking is the fast way: **eight hits taken fill the shield**; hugging a single enemy it takes
about 7 s. When it fills a bell rings and the readout shows **BASTION READY**. It's a resource you
**build by enduring**, not something that's always full.

## 5. The Q — Bastion and Retaliation

**BASTION** (Q with a full Guard and the shield up): you plant the shield in the ground for
**4 s**.

- You don't move and **nothing moves you** (no knockback).
- The aura **doubles its radius and its rhythm** (it pulses twice as fast).
- You take **20% less** damage.
- **Every hit you take is counted** by its damage *before* your defense (`ABSORBED` on the
  readout).
- The Guard goes back to zero when you plant. Held Ground (+1 s) and Rampart (×1.25) make it
  longer.

The Bastion ends **by time, by lowering the shield or by pressing Q again** (letting go early is a
decision: you took the big hit, let go). And it always ends with the

**RETALIATION:** an explosion on everything within **17 tiles** (1.5× the Reflect's radius):

> **damage = (absorbed × 2 + defense × 3) × all the aura's multipliers**

The floor (defense × 3) makes a Bastion nobody hit still land, like a falling wall; the absorbed
damage, doubled, is the reward for enduring. With the keystone it's **tripled**, and the Eternal
Aegis adds **one more time**. The readout shows you live **ABSORBED n → RETURNS m** with the same
formula it fires. Afterwards, **3 s** of rest for the key.

It always tells you what's happening:
- `GUARD 64/100` → you still need to charge
- `RAISE A SHIELD` → your shield isn't up (raise it before pressing)
- `ON COOLDOWN` → the 3 s after the Retaliation
- `BASTION` → planted; `RETALIATION - 900!` → returned!

## 6. The 3 tiers of your mechanic (they grow with the world)

| Tier | Unlocked by | Reflect | Retaliation |
|---|---|---|---|
| **Awakened** | Wall of Flesh | Returns **half** the hit + your defense, within 11 tiles | Damage and knockback |
| **Deepened** | Plantera | Returns the **whole** hit and **stuns** what it touches for 1 s (bosses a third) | **Stuns** what it hits (1.5 s; bosses 0.5 s) |
| **Perfected** | Moon Lord | ×1.5, stuns 2 s and reaches **18 tiles** | **Heals you** 10% of what it returns (capped at a quarter of your life) |

> 🔔 **How you find out:** when Plantera dies (and later the Moon Lord), about two seconds later
> the Awakening ceremony plays again with the title **YOUR MECHANIC DEEPENS** and a line with what
> changed (`The RETALIATION STUNS what it hits` / `The RETALIATION HEALS you`); the chat repeats
> it. It shows once per character and per tier; if your world was already past Plantera, you'll
> see it the next time you enter.

## 7. The passive tree (Defense branch)

Nineteen hand-written nodes and the keystone; no node repeats what the armour or accessories
give: each one changes **how** the wall works, and **they all widen the aura** (+230% radius with
the whole branch: the tree is the Guardian's biggest source of reach).

| Node | Cost | What it does |
|---|---|---|
| Shield Training | 1 | +2 def · aura +20% radius |
| Iron Wall | 1 | +4 def · aura +10% damage and +30% radius |
| Fortress Body | 2 | +6% damage reduction · aura +15% damage and +10% radius |
| Bulwark | 2 | +5 def · aura +10% radius |
| Unbreakable | 3 | +5% reduction · the aura pulses 15% faster and reaches 10% farther |
| Aegis | 3 | +5 def · aura +20% damage and +15% radius |
| Stonewall | 3 | +4% reduction · the aura pulses 15% faster and reaches 10% farther |
| Last Bastion | 4 | +20 life · the aura heals you with each pulse (2 life, half the time) and reaches 10% farther |
| **Shield Wall** | 4 | The Guard rises 25% faster · aura +10% radius |
| **Held Ground** | 4 | The Bastion lasts 1 s longer · aura +10% radius |
| **Riposte** | 5 | The Reflect reaches 1.5× farther; the aura 10% more |
| **Steadfast** | 5 | The Guard **doesn't drop** with the shield down · aura +10% radius |
| **Counterweight** | 5 | The Retaliation reaches 25% farther and pushes twice as hard · aura +10% radius |
| **Iron Resolve** | 6 | Planted, you take another 10% less · aura +10% radius |
| **Unyielding** | 6 | The Retaliation hits 20% harder · aura +10% radius |
| **Aftershock** | 6 | A second explosion, at half strength, one second after the Retaliation · aura +10% radius |
| **Phalanx** | 6 | With the shield up you take another 10% less; the aura reaches 10% farther |
| **Tremor** | 7 | Planting the shield is already a blow: everything within 11 tiles takes 3× your defense and is thrown back · aura +10% radius |
| **Anvil** | 7 | Every hit counted while planted weighs 1.5× · aura +15% radius |
| **Immovable Object** (keystone) | 8 | With the shield up, +15% damage reduction and no knockback (any Warrior with a shield); the Retaliation returns the absorbed damage **tripled** |

The first eight cost 19 points and are the aura's base (damage, rhythm, radius, Last Bastion's
heal); the eleven new ones cost 61 and the keystone 8: **88 in total**. A pure Guardian reaches
the keystone farming post-Moon Lord — on purpose: the tree has to be more than you can fill so
that choosing matters.

**Suggested order:** the first eight, **Shield Wall** and **Steadfast** as soon as you have the Q
(more Bastions), **Anvil** and **Unyielding** when the boss hits hard, **Tremor** for hordes, and
the keystone last. Unlike the Swordsman's, **this keystone is priceless**: it's damage reduction
and zero knockback with the shield up, and ×3 on the Retaliation. Take it.

## 8. Stats — what to raise

**Defense affinity, no question.** It's doubly valuable: it decides that you're a Guardian **AND**
it gives +1 defense for every 12 points (up to 100) — and every point of defense is aura damage,
the Retaliation's floor and Reflect damage. After that, **Vitality** (+3 life and +0.05% damage
reduction per point: more hits endured = more Guard and more absorbed) and **Power** (+0.25%
damage per point: the aura inherits the "all damage" bonuses). **Precision is useless**: the aura
doesn't crit.

## 9. Shields by stage (each with its signature)

Any shield works for any class (it doesn't break the Soul's rules); the Training Shield is the
only one only a Guardian can use. Since the aura hits **the number you see on the weapon** and
pulses at a fixed rhythm, **pick by damage and by signature**.

| Stage | Shield (how to get it) | Damage / pulse | Radius | Signature |
|---|---|---|---|---|
| Start | Wooden Shield (25 wood, work bench) | 9 / 20 t | 8.1 tiles | **SPLINTERS:** every third pulse that lands throws 3 splinters at enemies within 2× the radius |
| Iron | Iron Shield (12 iron/lead) | 12 / 20 t | 8.75 tiles | **TEMPER:** +1 def per pulse that lands with the shield up, cap 8 |
| World evil | Corrupt Shield (**drop**: Brain 1/2, Eater on death) | 15 / 18 t | 9.4 tiles | **ROT:** every pulse strips 4 armour (5 stacks) for ALL the hits it takes, from anyone |
| Ice | Glacial Shield (50 ice + 8 silver/tungsten; also in underground chests) | 17 / 18 t | 10 tiles | **FROST:** slows and frostburns; every third pulse in a row on an enemy **freezes** it |
| Underworld | Ember Shield (12 hellstone) | 20 / 16 t | 10.5 tiles | **ERUPTION:** On Fire; every fourth pulse that lands throws 5 embers that fall burning around you |
| Pre-Wall | Holy Shield (12 gold/platinum + 10 fallen stars) | 24 / 16 t | 11.7 tiles | **SANCTUARY:** you and the allies inside the aura get Ironskin (+8 def) and a light heal |
| Promotion | **Training Shield** (the Wall's reward; the Eternal sells it for 2 gold) | 30 / 15 t | 10 tiles | **DISCIPLINE:** the Guard rises 25% faster (Guardian only) |
| Mythril | Mythril Bulwark (14 mythril/orichalcum) | 33 / 16 t | 9.7 tiles | **RESONANCE:** every pulse that lands in a row makes the next one 5% stronger (cap +40%); a miss breaks the streak |
| Hallowed | Hallowed Bulwark (14 Hallowed + 8 Souls of Light; 1/4 drop from the mechanical bosses) | 41 / 16 t | 10 tiles | **RADIANCE:** Cursed Inferno; every pulse that lands fires a star at the **farthest** enemy within 2× the radius |
| Eclipse | Nightfall Barrier (Broken Hero Sword + 12 Hallowed; 1/4 drop from Mothron) | 48 / 15 t | 10.4 tiles | **ECLIPSE:** Ichor; at night the aura reaches 25% farther and hits 20% harder |
| Plantera / Golem | Plaguebringer Wall (14 Chlorophyte + 6 Beetle Husk; 1/3 drop from Plantera) | 57 / 15 t | 10.8 tiles | **PLAGUE:** Venom + Cursed Inferno; every pulse stacks Plague (+4% damage taken from anyone, 5 stacks) |
| Moon Lord | Luminite Barrier (14 Luminite + 6 solar fragments) | 70 / 14 t | 11.25 tiles (breathes) | **LUNAR TIDE:** Ichor + heal; the aura breathes between 85% and 135% of its radius every 4 s, and at the crest it hits 20% harder |
| Peak | **Eternal Aegis** (Luminite Barrier + 6 of each fragment, Ancient Manipulator) | 86 / 14 t | 13 tiles | **AEGIS:** Shadowflame + Ichor + heal; the Retaliation returns the absorbed damage **one more time** and reaches **twice** as far |

The times are ticks between pulses (60 = 1 s): a 16 t shield pulses almost 4 times a second, and
the tree, the Resonating Ward and the Bastion speed it up. The table's damage is the **base**:
your defense, the tree, accessories and sets raise it (§1) and you see it on the weapon. The
signatures that throw things (splinters, embers, star) are game projectiles painted as Generic
damage.

> **Which shield works against which boss is in the Codex:** in each boss's **BY RARITY** tab,
> the **TIME** column is how long the shield in your hand would take to kill it at that rarity
> (real pulses against its defense). Swap shields with the Codex open and compare.

## 10. Armour and accessories

- **Pre-HM:** there's no shield-oriented Warrior set (Steelbound powers Combo, another branch).
  Use the mod's ores (Soulstone → Animite → Revenite) or vanilla armour: **what matters is total
  defense**, because every point is aura damage.
- **Hardmode — the Guardian's ladder (three sets):**
  1. **Wardplate** (12/18/12 Adamantite/Titanium + 6/8/6 Souls of Night; 64 def, pink-violet
     rarity) — *the aura*: **+25% damage and +20% radius**; the chestplate +5% damage reduction.
     From the moment you enter hardmode.
  2. **Aegis Bulwark** (12/18/14 Hallowed + 8/10/8 Souls of Might; 74 def, lime rarity) — *the
     wall*: **+35% damage and +20% radius, +6% reduction**; chestplate +4% reduction, greaves +3
     regen. From the mechanical bosses.
  3. **Rampart** (6/8/6 Beetle Husk + 8/12/10 Nullsteel bars + 6/8/6 Souls of Might; 93 def, cyan
     rarity) — *the Bastion*, **the definitive pre-Moon Lord set**: **the Bastion lasts 25%
     longer, the Retaliation reaches 25% farther and the Guard rises 20% faster**; helmet +10%
     aura, chestplate +6% reduction, greaves +4 regen and +6% speed. A dark-iron bucket helm with
     a glowing cross visor. From Golem: it takes you through Fishron, the Empress, the Cultist and
     the Pillars, and it's what you wear against the Moon Lord.
- **Accessories — the shield family (it fuses into one):**

  ```
  Bulwark Charm ─┬─ Aegis Core ───────┐
                 └─ Resonating Ward ──┴─ Wardstone ─┐
  Eternal Bulwark ───────────────────────────────────┴─ Adamant Covenant
  ```

  - **Bulwark Charm** (Shackle + 14 iron): aura +12% radius, +4 def. **Works pre-HM.**
  - **Aegis Core** (Charm + Warrior Emblem + 12 Hallowed): aura +30% damage, +8 def.
  - **Resonating Ward** (Charm + Obsidian Shield + 10 Souls of Might): the aura pulses 30% faster
    and reaches 25% farther, +5 def.
  - **Wardstone** (Core + Ward + 10 Chlorophyte, Mythril anvil; post-Plantera): **both in one
    slot** — +30% damage, ×0.7 rhythm, +25% radius, +13 def, **and the Guard rises 15% faster**.
    The prize is the slot it frees.
  - **Eternal Bulwark** (Soul of Steel + Avenger Emblem + 12 Luminite bars; post-Moon Lord): aura
    +20% damage and +15% radius, +12% melee, +12 def (and gifts for the Fighter and the
    Swordsman).
  - **Adamant Covenant** (Wardstone + Eternal Bulwark + 8 Luminite bars, Ancient Manipulator):
    **the whole family and the Warrior capstone in one slot** — +50% aura, ×0.7 rhythm, +40%
    radius, +25 def, Guard ×1.15 **and the Retaliation hits 25% harder**. Three slots → one.
  - **Rule:** a combined piece **can't be equipped next to the pieces it absorbed** (the game
    stops you when you drag it), and the three covenants (Sanguine, the Fighter's and Adamant)
    reject each other because all three contain the Bulwark.
- **Which vanilla accessories count and which don't.** The aura inherits the **all damage**
  bonuses: Avenger Emblem, Destroyer Emblem, Celestial Stone / Shell, the Wrath potion and the
  Power stat **do** raise it. The **melee** ones — Warrior Emblem, Fire Gauntlet, Feral Claws,
  attack speed — **don't** (it isn't melee and it isn't a swung weapon), and neither does crit —
  Rage, Precision — (the aura doesn't crit). What always works: **defense** (Ironskin, Obsidian /
  Ankh Shield) and **damage reduction** (Endurance, Frozen Turtle Shell, Worm Scarf).

## 11. 🔁 The combat loop

**Against groups:** shield up and step into the middle → the aura pulses at all of them → every
pulse that lands gives +4 (+1 per extra enemy) → the bar fills by itself → **Q** planted in the
centre: double aura, double pulse rate, and when it ends the Retaliation (with **Tremor** when
you plant and **Aftershock** after) clears the screen.

**Against a boss:** stick to it with the shield up (10% less damage, the aura working) → let it
hit you: **eight hits fill the Guard** → when the boss is on top of you or about to be, **Q**:
Bastion → endure the burst (20% less damage, everything that comes in is counted) → let go with
**Q** right after the big hit, or let it drop after 4 s. With Anvil and the keystone, a 200 hit
comes back as 200 × 1.5 × 3 = 900 + the floor (defense × 3), × the aura's multipliers, into
everything within 17 tiles.

**From Plantera on** the Retaliation **stuns** (1.5 s; bosses 0.5 s) and the Reflect returns the
whole hit: the horde that piles onto you freezes with every hit it lands on you. **From the Moon
Lord on** the Retaliation **heals you** 10% of what it returns: the Bastion goes from "endure" to
"recover".

**When NOT to plant:** in the air, in lava, or with the boss far away and heading somewhere else
(a Bastion nobody hits returns only the floor). And remember that planting sets the Guard to
zero: if the boss is about to leave, better keep it.

> 📋 **When the boss dies**, the damage meter grows with the **YOUR FIGHT** card: hits taken,
> damage taken, deaths, and for you **RETALIATIONS** and **ABSORBED > RETURNED**. If what you
> returned is low, you planted late; if you absorbed a lot and returned little, you're missing
> Anvil or the keystone. It's your balance sheet for every fight.

## 12. Common mistakes

- ❌ **The Q does nothing** → the key isn't bound (§3).
- ❌ **The Guard doesn't rise** → it only rises with the shield **up** and pulses that **land**
  (or hits taken). If nobody is in the aura, there's no Guard: get closer.
- ❌ **`RAISE A SHIELD` shows up** → raise the shield (hold the click) before pressing Q.
- ❌ **The Bastion ends by itself** → it lasts 4 s; lowering the shield (releasing the click) ends
  it. Held Ground and Rampart make it longer.
- ❌ **The Retaliation hits weakly** → you absorbed nothing: the floor is defense × 3. Plant the
  shield when the boss is about to hit you, not when it's already gone. Anvil and the keystone
  multiply what you absorb.
- ❌ **The Guard empties while I reposition** → Steadfast (it doesn't drop with the shield down)
  or raise the shield again within 2 s.
- ❌ **I end up planted in the air / in lava** → the Bastion plants your feet wherever you are:
  watch where you plant it. Q again lets go.
- ❌ **The shield's damage doesn't change with the Warrior Emblem / Fire Gauntlet** → they're
  melee; the aura only inherits "all damage" (§10). Wear defense.
- ❌ **You raise stats other than Defense affinity** → you leave damage, Guard and Retaliation on
  the table.
- ❌ **I died planted / with a full Guard** → on death the Bastion ends without a Retaliation, the
  Guard empties and (for the Fighter) the Gates close. The wall fell: it gets back up.

---

## 13. Boss progression — PRE-HARDMODE

> ⚠️ **Before the Wall you are NOT a Guardian yet** — you're a base Warrior. You have no Guard, no
> Bastion, no Reflect. But **the aura is already yours**: any shield projects it, your defense is
> already its base damage (+1 for every 6), and the Defense branch and the **Bulwark Charm**
> already shape it. Your only pre-HM goal: **raise Defense affinity** in the tree to come out a
> Guardian, and **total defense** on your body. The style is the same from start to finish:
> **stick to the boss with the shield up** and let the aura work. The Holy Shield with Sanctuary
> is a group's best friend.

**The mod's pre-HM ores** (they appear from the start, by depth): **Soulstone** (T1,
surface/underground) → **Animite** (T2) → **Revenite** (T3, deep caverns). Each has its own armour
set and bar.

| Boss | Shield (how to get it) | Armour | Accessories (vanilla) |
|---|---|---|---|
| **King Slime** | Wooden Shield (25 wood) → Iron Shield (12 iron) | Soulstone (8/14 bars) or vanilla | Hermes Boots, Cloud in a Bottle, Shackle (+1 def) |
| **Eye of Cthulhu** | Iron Shield (TEMPER: +1 def per pulse, cap 8) | Soulstone / Animite | + Band of Regeneration, **Bulwark Charm** (Shackle + 14 iron: +4 def, aura +12% radius) |
| **Eater / Brain** | Glacial Shield (50 ice + 8 silver; or underground chests) — they drop the **Corrupt Shield** (Brain 1/2, Eater on death) | Animite (10/16 bars) | + Worm Scarf / Brain of Confusion if you play Expert |
| **Queen Bee** | Corrupt Shield (ROT: −4 armour per stack, 5 stacks, for the whole group) or Ember Shield (12 hellstone) | Animite / Revenite | + Honey Comb (releases bees every time you get hit — and you'll get hit a lot) |
| **Skeletron** | Ember Shield (ERUPTION) → Holy Shield (12 gold + 10 fallen stars) | Revenite (12/20 bars) | + Cobalt Shield (dungeon) → **Obsidian Shield**: no knockback outside the Bastion |
| **Deerclops** | Holy Shield (SANCTUARY: Ironskin and a heal for you and the group) | Revenite | + Obsidian Shield, Band of Regeneration |
| **Prototype-01** (the mod's boss) | Holy Shield | **Revenite** (the mod's pre-HM top) or Steelbound (hellstone; its bonus is for Combo, not the shield, but it's the best pre-HM defense) | Obsidian Shield, Cross Necklace (here yes: pre-HM there's no Guard to lose), boots + balloon |
| **Wall of Flesh** | Holy Shield (24 base, ~35 with your defense and nodes) — it pulses almost 4 times a second in an area: against the mouth and the eyes at once it performs like a 40-damage sword | Steelbound / Revenite | Wings or boots, Obsidian Shield, Ironskin / Endurance / Regeneration potions |

**How to summon Prototype-01:** the **Corrupted Soul Core** — buy it from the Eternal for 3 gold
once you carry a class Soul, or craft it at an anvil with 2 Ancient Battery (1/20 from Dungeon
enemies) + 6 Energy Crystal (1/4 from Meteor Heads) + 10 Damaged Circuit (1/2 from the Dungeon).
All pre-hardmode. It's the close of pre-hardmode: go with the Wall's kit. Endure its modules with
the shield up and let the aura peel them.

**What Prototype-01 drops:** 8-15 Prototype Core, 2-4 Soul Alloy, the Soulforged Sabre (30, a
sword: no use to you) and the **Prototype Learning Module**: a consumable you raise over your head
like a Life Crystal that gives you **+5% experience forever**. It's **one per character**: the
second copy can't be used and is only good for another player or for selling.

**The Wall:** walk backwards with the shield up pressed against the mouth; the Hungry die by
themselves inside the aura and each one that comes in feeds your signature's splinters, embers or
stars.

> 🛡️ **When you kill the Wall at level 20 you become a Guardian** and get the **Training Shield (30 / 15 t,
> DISCIPLINE)** — your signature weapon, the one that teaches the Bastion. Here the Guard, the Q
> and the Reflect begin, and the aura gains its extra quarter. From here on, the defense you wear
> counts three times: aura, the Retaliation's floor and the Reflect.

---

## 14. Boss progression — HARDMODE

> Now you ARE a Guardian: you have Guard, Bastion, Retaliation and Reflect. Your mechanic's
> unlocks: **Deepened when you kill Plantera** (stun), **Perfected when you kill the Moon Lord**
> (it heals you). **Golden rule:** fill the Guard enduring what the boss throws at you, plant the
> Bastion when the boss is on top of you (double aura), endure the burst and let go with Q right
> after the big hit.

**The mod's HM ores** (seeded when you enter hardmode): **Wraithite** (caverns) → **Aetherium**
(deep caverns) → **Nullsteel** (near the underworld). All three have a set and a bar; Nullsteel is
also **Rampart**'s bar.

| Boss | Shield | Armour | Key accessories |
|---|---|---|---|
| **Queen Slime** | Training Shield (DISCIPLINE: Guard ×1.25) | Wraithite → **Wardplate** as soon as you have Adamantite/Titanium (12/18/12 bars + Souls of Night): aura +25% damage, +20% radius | Bulwark Charm, wings, Obsidian Shield. She lands on you: plant the Bastion on her landing and let go after the stomp |
| **The Twins** | Mythril Bulwark (14 mythril/orichalcum; RESONANCE) | Wardplate | **Resonating Ward** (Charm + Obsidian Shield + 10 Souls of Might: rhythm ×0.7, +25% radius). Bastion when Spazmatism charges: its charges go through the double aura |
| **The Destroyer** | Mythril Bulwark — its segments feed Resonance's streak pulse after pulse | Wardplate | Resonating Ward, Charm of Myths. It's the dream boss: it coils through your aura and every segment that touches you is +12 Guard |
| **Skeletron Prime** | Mythril Bulwark → with the three mechanical bosses dead, **Hallowed Bulwark (41)** (14 Hallowed + 8 Souls of Light; or the 1/4 drop) | Wardplate → once Prime falls, **Aegis Bulwark** (12/18/14 Hallowed + 8/10/8 Souls of Might): aura +35%, +6% reduction | **Aegis Core** (Charm + Warrior Emblem + 12 Hallowed: aura +30%, +8 def), Frozen Turtle Shell (25% less damage under half life: more hits endured). Endure the arms with the shield up and return them |
| **Prototype-02** (the mod's boss) | Hallowed Bulwark (RADIANCE) | Aegis Bulwark | Aegis Core + Resonating Ward, Ankh Shield in progress |
| **Plantera** 🔓 Deepened | Hallowed Bulwark / **Nightfall Barrier (48)** at night (Broken Hero Sword + 12 Hallowed; or the 1/4 drop from Mothron) | Aegis Bulwark | With Chlorophyte, **Wardstone** (Core + Ward + 10 Chlorophyte): both in one slot and Guard ×1.15. Her hooks and seeds fill the Guard fast; plant the Bastion pressed against her bulb. She drops the **Plaguebringer Wall** (1/3) |
| **Golem** | **Plaguebringer Wall (57)** (14 Chlorophyte + 6 Beetle Husk; or Plantera's drop) | Aegis Bulwark → with its Beetle Husks, **Rampart** (6/8/6 Husk + 8/12/10 Nullsteel + 6/8/6 Souls of Might): the definitive pre-Moon Lord set | Wardstone, **Paladin's Shield** (post-Plantera dungeon: it absorbs 25% of the damage your nearby allies take — in co-op it's free Guard and it's exactly your job), Celestial Stone (+10% all damage: it counts). Static and punching: five Plague stacks in seconds |
| **Duke Fishron** | Plaguebringer Wall | Rampart | Wardstone, Ankh Shield, wings are a must, Celestial Shell. His charges go through the aura: Bastion with a full Guard before the third, and let go as he passes |
| **Empress of Light** | Plaguebringer / Nightfall (at night) | Rampart | Ankh Shield, Celestial Shell. **Don't hug her by day**: she's the only one you shouldn't. At night, yes |
| **Lunatic Cultist** | Plaguebringer / Nightfall | Rampart | Stick to him between teleports; the Reflect returns every orb whole |
| **Pillars** | Plaguebringer Wall | Rampart | The hordes are the aura's dinner: **Tremor** when you plant and **Aftershock** after clear screens |
| **Moon Lord** 🔓 Perfected | **Luminite Barrier (70)** (14 Luminite + 6 solar) → after the Pillars, **Eternal Aegis (86)** (Luminite Barrier + 6 of each fragment) | Rampart (Bastion ×1.25, Retaliation +25% reach, Guard ×1.2) | **Eternal Bulwark** (Soul of Steel + Avenger Emblem + 12 Luminite bars) → with the Wardstone and 8 Luminite bars, **Adamant Covenant**: the whole family in one slot (+50% aura, +25 def, Retaliation +25%). Destroyer Emblem, Celestial Shell. His beams and phantasmal bolts fill the Guard by themselves; with the Aegis the Retaliation returns ×3 (×4 with the keystone) within 34 tiles (42 with Rampart), and from here on it **heals you** 10% of what it returns |

**How to summon Prototype-02:** the **Awakened Soul Core** — 6 Prototype Core (from Prototype-01)
+ 3 Souls of Might + 3 of Sight + 3 of Fright, at a Mythril/Orichalcum anvil. That is, after the
three mechanical bosses. It drops the **Soulforged Greatsaber (70, melee, not a shield)** and
10-18 Refined Prototype Core. Endure its modules with the shield up, like the first one, and plant
the Bastion when its fast phase has you pinned.

> 🛡️ **Against multi-part bosses (Twins, Destroyer, Moon Lord):** every part that touches you with
> the shield up is +12 Guard and every part inside the aura is a pulse that lands (+1 per extra
> enemy). It's your mechanic's best scenario: the Guard fills in seconds and the Retaliation, with
> its double radius, reaches all of them.

> **Armour note:** there's no shield-oriented pre-HM Warrior set (Steelbound powers Combo). Until
> Wardplate, the mod's ores or vanilla — what matters pre-HM is the affinity and total defense.
