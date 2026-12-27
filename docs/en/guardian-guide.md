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

(The numbers, the recipes and what each one does come out of the game, as of 0.12. **Left** and
**right** are the clicks; **hold** is keeping the button down.)

| When | Weapon | Damage | What it does | How to get it |
|---|---|---|---|---|
| From the start | **Wooden Shield** | 9 | **Left:** Every third pulse throws splinters. **Right:** Shove away whoever is in front | 25 Wood |
| From the start | **Iron Shield** | 12 | **Left:** Every pulse that lands adds 1 defense, 8 at most. **Right:** Throw it: bounces between 3 foes | **Wooden Shield** + 10 Iron/Lead Bar |
| From the start | **Glacial Shield** | 17 | **Left:** Slows, frostburns and freezes. **Right:** Ride it like a sled and ram | 1 Ice Blade/Ice Boomerang + 50 Ice Block, or chests underground |
| From the start | **Holy Shield** | 24 | **Left:** Heals you and your team inside the aura. **Right:** Plant it: a dome of light for 8 s | **Iron Shield** + 1 Spear/Trident + 6 Gold/Platinum Bar + 10 Fallen Star |
| The evil biome, the jungle, the Underworld | **Corrupt Shield** | 15 | **Left:** Every pulse strips 4 armour, five times over. **When struck:** Its jaws catch whoever hit you | Dropped by Eater / Brain (50%) |
| The evil biome, the jungle, the Underworld | **Ember Shield** | 20 | **Left:** Sets foes on fire; every fourth pulse throws embers. **Right:** Slam it: a ring of fire | **Iron Shield** + 10 Hellstone Bar |
| Early hardmode | **Training Shield** | 30 | **Left:** Guard builds 25% faster. **Right, a parry** just before the blow: it goes back x4 | Your gift when you awaken (the Eternal sells one too) |
| Early hardmode | **Mythril Bulwark** | 33 | **Left:** Frostburn; pulses in a row hit harder and harder. **Right:** Let out the blows it took in one wave | **Ember Shield** + 1 Mythril/Orichalcum Halberd |
| After the mechanical bosses | **Hallowed Bulwark** | 41 | **Left:** Cursed Inferno, and a star at the farthest foe. **Raised:** Small shots go back as light | **Holy Shield** + 1 Gungnir + 8 Soul of Light, or dropped by any mechanical boss (25%) |
| After Plantera | **Nightfall Barrier** | 48 | **Left:** Ichor; at night it reaches further and hits harder. **Right:** Step through the dark behind the foe | **Hallowed Bulwark** + 1 Broken Hero Sword + 6 Hallowed Bar, or dropped by Mothron (25%) |
| After Plantera | **Plaguebringer Wall** | 57 | **Left:** Venom, and a Plague that makes foes take more damage. **Right:** Grow a living wall for 6 s | **Mythril Bulwark** + 1 Chlorophyte Partisan + 6 Beetle Husk, or dropped by Plantera (33.3%) |
| After the Moon Lord | **Luminite Barrier** | 70 | **Left:** Ichor; the aura breathes like a tide. **As you lower it** at the crest: throws a full moon | **Nightfall Barrier** + 1 Daybreak + 10 Luminite Bar |
| After the Moon Lord | **Eternal Aegis** | 86 | **Left:** The largest aura: the Retaliation returns more, twice as far. **Right:** Four petals no shot can pass | **Plaguebringer Wall** + **Luminite Barrier** + 4 Solar Fragment + 4 Vortex Fragment + 4 Nebula Fragment + 4 Stardust Fragment |

Each shield **pulses** at its own rhythm (three to four times a second), and the tree, the
Resonating Ward and the Bastion speed it up. The table's damage is the **base**: your defense, the
tree, accessories and sets raise it (§1) and you see it on the weapon. Since 0.12 each shield also
has **a second move** on the right click.

> **Which shield works against which boss is in the Codex:** in each boss's **BY RARITY** tab,
> the **TIME** column is how long the shield in your hand would take to kill it at that rarity
> (real pulses against its defense). Swap shields with the Codex open and compare.

## 10. Armour and accessories

**Armour:** a ladder: each of your sets **is made from the one before**. The pieces serve any
Warrior; the bonus of all three, from the second set on, only works as a Guardian. The six made of
the mod's metals (Soulstone, Animite, Revenite, Wraithite, Aetherium and Nullsteel) serve **any
class**:

| When | Set | Defense | The pieces | With all three | Made of |
|---|---|---|---|---|---|
| From the start | **Soulstone** | 10 | +2% critical chance / +2% damage / +5% movement speed | +6% damage for your Soul's class | 33 Soulstone Bar |
| From the start | **Animite** | 16 | +4% critical chance / +4% damage / +8% movement speed | +10% damage for your Soul's class, and +2 defense | the Soulstone set + 27 Animite Bar |
| The evil biome, the jungle, the Underworld | **Steelbound** | 23 | +5% melee critical strike chance / +7% melee damage / +6% melee speed and movement speed | +3 max Combo, and the Combo window lasts 1 second longer | 50 Hellstone Bar + 20 Leather |
| The evil biome, the jungle, the Underworld | **Revenite** | 22 | +6% critical chance / +6% damage / +10% movement speed | +14% damage and +5% crit for your Soul's class, and +4 defense | the Animite set + 33 Revenite Bar |
| Early hardmode | **Wardplate** | 50 | +4 defense / +6 defense and +5% damage reduction / +4 defense | Your Defensive Aura hits 25% harder and reaches further | the Steelbound set + 31 Adamantite/Titanium Bar + 20 Soul of Night |
| Early hardmode | **Wraithite** | 36 | +6% critical chance / +7% damage / +3% crit and +10% movement speed | +16% damage for your Soul's class, and +4 defense | 48 Wraithite Bar |
| Early hardmode | **Aetherium** | 46 | +8% critical chance / +9% damage / +4% damage and +12% movement speed | +22% damage and +6% crit for your Soul's class, and +6 defense | the Wraithite set + 33 Aetherium Bar |
| After the mechanical bosses | **Aegis Bulwark** | 60 | +4 defense / +6 defense and +4% damage reduction / +4 defense and faster life regeneration | +35% aura damage and +20% aura radius. The aura scales with Defense. | the Wardplate set + 31 Hallowed Bar + 26 Soul of Might |
| After the mechanical bosses | **Nullsteel** | 58 | +10% critical chance / +12% damage / +5% damage and +14% movement speed | +30% damage and +10% crit for your Soul's class, and +8 defense | the Aetherium set + 40 Nullsteel Bar |
| After Golem | **Rampart** | 79 | +4 defense and +10% aura damage / +6 defense and +6% damage reduction / +4 defense, faster life regeneration and +6% movement speed | Your Bastion holds 25% longer and the Retaliation reaches 25% further; Guard builds 20% faster. The aura and the Retaliation scale with Defense. | the Aegis Bulwark set + 14 Beetle Husk + 21 Nullsteel Bar + 20 Soul of Might |

What counts is **total defense**: every point is aura damage. Steelbound's bonus is for the Combo,
but your first hardmode set is made from it.

**Accessories -- the shield family:** they fuse, and a fused piece gives what its parts gave in
**one slot** plus a gift of its own (and is not worn beside what it absorbed). The table ends with
the ones that serve your whole class:

```
Bulwark Charm ─┬─ Aegis Core ───────┐
               └─ Resonating Ward ──┴─ Wardstone ─┐
Eternal Bulwark ───────────────────────────────────┴─ Adamant Covenant
```

| Accessory | What it does | Made of |
|---|---|---|
| **Bulwark Charm** | Your defensive aura projects 12% wider. +4 defense | 1 Shackle + 14 Iron/Lead Bar |
| **Aegis Core** | +30% aura damage. The aura already scales with Defense, so the defense this grants feeds back into itself | **Bulwark Charm** + 1 Warrior Emblem + 12 Hallowed Bar |
| **Resonating Ward** | The aura pulses 30% faster and reaches 25% wider. The crowd-control build | **Bulwark Charm** + 1 Obsidian Shield + 10 Soul of Might |
| **Wardstone** | Your aura hits 30% harder, pulses 30% faster and reaches 25% wider; +13 defense. Guard builds 15% faster | **Aegis Core** + **Resonating Ward** + 10 Chlorophyte Bar |
| **Adamant Covenant** | Your aura hits 50% harder, pulses 30% faster and reaches 40% wider; Guard builds 15% faster; +12% melee damage, +25 defense. The Retaliation hits 25% harder; +5 max Combo and a 1.5s longer window; Crimson Trail floods in 30% faster | **Wardstone** + **Eternal Bulwark** + 8 Luminite Bar |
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

**Which vanilla accessories count and which don't.** The aura inherits the **all damage**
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

| Boss | Weapons | Armour | Accessories | How |
|---|---|---|---|---|
| **King Slime** | Wooden Shield (9), Iron Shield (12) | Soulstone (10) | Bulwark Charm, Soul of Steel, Hermes Boots, Cloud in a Bottle | It stands still between jumps: hit it then, and clear the small slimes |
| **Eye of Cthulhu** | Iron Shield (12), Glacial Shield (17) | Animite (16) | Bulwark Charm, Soul of Steel, Band of Regeneration, Shackle | It comes to you: hit it on the turn after each charge |
| **Eater / Brain** | Holy Shield (24), Glacial Shield (17) | Animite (16) | Bulwark Charm, Soul of Steel, Feral Claws | Eater: stand where its body passes. Brain: the Creepers first |
| **Queen Bee** | Holy Shield (24), Corrupt Shield (15) | Revenite (22) | Bulwark Charm, Soul of Steel, Feral Claws, Shark Tooth Necklace | She charges in a straight line: jump, and hit her as she passes |
| **Skeletron** | Holy Shield (24), Ember Shield (20) | Revenite (22) | Bulwark Charm, Soul of Steel, Feral Claws, Obsidian Skull | The hands first, then the head. Finish before dawn |
| **Deerclops** | Holy Shield (24), Ember Shield (20) | Steelbound (23) | Bulwark Charm, Soul of Steel, Obsidian Shield | Stay close: far from everyone it cannot be hurt. Step out of the ice spikes |
| **Prototype-01** | Holy Shield (24), Ember Shield (20) | Steelbound (23) | Bulwark Charm, Soul of Steel, Obsidian Shield, Lightning Boots | It copies YOUR class. Its attacks come in order, then it rests with the core bare: hit then |
| **Wall of Flesh** | Holy Shield (24), Ember Shield (20) | Steelbound (23) | Bulwark Charm, Chainbound Pauldron, Rage and Ironskin Potions | A long bridge across the Underworld, and never stop walking |

**How to call Prototype-01:** with the **Corrupted Soul Core**. The Eternal sells it for 3 gold once
you carry a class Soul, or it is made at an anvil (2 Ancient Battery + 6 Energy Crystal + 10 Damaged
Circuit). It is **four bosses in one**: it takes the form of YOUR Soul, so to you it comes with a
sword in its hand, like a Warrior. Its attacks always come **in the same order**, and at the end it
rests **with its core bare**: that is your moment.

**What it drops:** Prototype Cores, Soul Alloy, the Soulforged Sabre, the accessory of its form (for
you, the **Chainbound Pauldron**) and the **Prototype Learning Module**, which gives **+5%
experience forever** (one per character).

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

| Boss | Weapons | Armour | Accessories | How |
|---|---|---|---|---|
| **Queen Slime** | Training Shield (30), Mythril Bulwark (33) | Wardplate (50) | Bulwark Charm, Wings, Warrior Emblem | She lands between jumps: that is your moment. At half life she flies |
| **The Twins** | Mythril Bulwark (33) | Wardplate (50) | Bulwark Charm, Wings, Cross Necklace | One at a time: Spazmatism comes close by itself |
| **The Destroyer** | Hallowed Bulwark (41), Mythril Bulwark (33) | Wardplate (50) | Bulwark Charm, Wings, Power Glove | Every segment that passes is a hit. Its probes drop hearts |
| **Skeletron Prime** | Hallowed Bulwark (41) | Aegis Bulwark (60) | Aegis Core, Wings, Warrior Emblem | Go for the head, the arms can wait. Only at night |
| **Prototype-02** | Hallowed Bulwark (41) | Aegis Bulwark (60) | Aegis Core, Resonating Ward, Avenger Emblem, Mechanical Glove | Woken with the Awakened Soul Core, once the 3 mechanical bosses are down |
| **Plantera** | Hallowed Bulwark (41) | Aegis Bulwark (60) | Wardstone, Mechanical Glove, Charm of Myths | Dig a wide arena in the underground jungle before you break the bulb |
| **Golem** | Nightfall Barrier (48), Plaguebringer Wall (57) | Aegis Bulwark (60) | Wardstone, Fire Gauntlet, Ankh Shield | It barely moves: stay on it, and jump its fists |
| **Duke Fishron / Empress of Light** | Plaguebringer Wall (57), Nightfall Barrier (48) | Rampart (79) | Wardstone, Celestial Stone, Master Ninja Gear | Duke: on the beach, hit him as he charges. Empress: only at night |
| **Lunatic Cultist + Pillars** | Plaguebringer Wall (57), Nightfall Barrier (48) | Rampart (79) | Wardstone, Celestial Shell, Ankh Shield | Never hit his copies. Then the 4 Pillars: kill their armies to drop the shields |
| **Moon Lord** | Plaguebringer Wall (57) | Rampart (79) | Wardstone, Celestial Shell, Ankh Shield | Hit each eye while it is open: the hands, the head, then the core |
| **After the Moon Lord** | Luminite Barrier (70), Eternal Aegis (86) | Rampart (79) | Eternal Bulwark, Adamant Covenant | Luminite and the Pillars' fragments make your last pieces |

**How to call Prototype-02:** with the **Awakened Soul Core**. In hardmode the Eternal sells it for
12 gold, or it is made from 6 Prototype Core + 3 Soul of Might + 3 Soul of Sight + 3 Soul of Fright.
It drops the Refined Prototype Core and the Soulforged Greatsaber.

> 🛡️ **Against multi-part bosses (Twins, Destroyer, Moon Lord):** every part that touches you with
> the shield up is +12 Guard and every part inside the aura is a pulse that lands (+1 per extra
> enemy). It's your mechanic's best scenario: the Guard fills in seconds and the Retaliation, with
> its double radius, reaches all of them.
