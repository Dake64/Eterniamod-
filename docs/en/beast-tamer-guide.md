# Beast Tamer guide

A complete guide to playing the Beast Tamer from scratch, as if you were watching a video of how it
is played. Every number comes from the code as of this guide; if the balance changes, check them.

> Status on 2026-12-09: **FINISHED (out in 0.10)**, rebuilt from the ground up on the owner's design
> -- **what you tame is what you get** -- and balanced against vanilla (every creature hits, per
> slot, between 0.85 and 1 times the vanilla summon of its stage) and in simulated fights
> (`tools/sim_beast_primal.ps1`). Nobody has played it yet: whatever needs fixing, the people who
> play it will say. Up to 0.9 it had six fixed beasts on staves and a Primal Roar.

---

## 1. What you are

The Beast Tamer **tames real creatures**: the bat you subdue is **that** bat, with its own sprite,
and it fights at your side. You keep them in your **Stable**, name them, level them up and choose
which ones come out. Your identity is: **tame → pick your pack → make them bleed → PRIMAL FORM.**

- **Taming** (§4): you subdue a weakened creature with your whip and feed it. Any Summoner tames
  the 15 from before the Wall; in hardmode, **only you** tame the 8 hardmode ones.
- **The Stable** (§5): all your creatures, with their name, level, quality and life. The
  **whistle** calls your pack.
- **They have life** (§6): at 0 they **faint** and don't come back until they eat. Only **tamer
  whips** and **their food** heal them.
- **FEROCITY** (§7): it fills with **blood**, while your foes bleed from your beast wound.
- **PRIMAL FORM** (§8): the skill key with a full bar. **Your leader transforms**: it grows,
  glows, hits **2.5 times harder** and attacks in its family's way.
- **Three tiers** (§9): after Plantera **two** transform; after the Moon Lord, **the whole pack**.
- On promotion you gain **+1 minion slot** and **+15% summon damage**; your tree branch gives you
  **4 more slots** (yours only).
- You'll see it over your head: **FEROCITY** with its number while it fills, **PRIMAL FORM** with
  **READY** when it's full, **rest 8s** while the key rests and, during the form, the seconds it
  has left (and **hunt 40%** if you have the WILD HUNT).

## 2. How you become a Beast Tamer

**Before hardmode you are NOT a Beast Tamer**: you're a base Summoner. **But you can already
tame** the 15 creatures from before the Wall and start your collection, and they **already level up** by fighting.
You become one by **killing the Wall of Flesh at level 20**, and your subclass is decided by your
**highest affinity** among the Summoner's (**Beast**, **Fusion**, **Tech**).

- To come out a Beast Tamer, your **Beast affinity** must be the highest: raise it with the
  **Beast branch** of the tree.
- Before the Wall, talk to the **Eternal → "Read my soul"**: it tells you which subclass you're
  heading for.
- On promotion you receive the **Beast Whip** (30 damage, 26 ticks; your summons hit its target for
  **+12**). It's your first **tamer whip**: it heals **6%** of their life to every creature of
  yours it passes over.

## 3. ⚙️ Required setup (don't skip it)

tModLoader **does not bind keys automatically**. Go to `Esc → Controls` and check:

- **"Class Skill"**: PRIMAL FORM. If it's blank, give it a key (Q, for example).
  *(It's everyone's #1 mistake.)*

The **P** key opens your menu (Soul / Stats / Passives / Codex / **Stable** in tabs).

## 4. Taming

**First of all: learn it.** You can only tame what the **Beastkeeper** has taught you. Hunt a few of that creature, bring them what it drops
(2 to 5 pieces; the list is in §10), open their **Field Guide** and press **HAND OVER** on its page. It's once per kind and stays with your
character. The **Slime** is free, and the ones you already had in the Stable count as learned. Until you have learned it, it's prey like any
other: neither your whip nor your summons subdue it.

**The five steps:**

1. **Carry its food** in your inventory (each one's diet is in §10). With it, your whip and your
   summons never kill the creature. Without it they don't either, **if you have none of its kind
   yet** (one at a time); if you already have one, it can die.
2. **Weaken it** below **20%** of its life (30% with Gentle Hand).
3. **Lash it with your whip, or let your summons do it**: it is **SUBDUED**. It falls to the ground and lies still, doesn't
   fight, and shows a **taming bar** and a **time line** (**30 s**; 45 with Patient Hunter). Under it,
   what it eats: **feed** if you have it, **bring** if you don't.
4. **Feed it**: with its food in your hand, **click on it** (15 tiles away at most). Each meal fills
   part of the bar over 1.5 s; the strong ones need more (2 to 6 meals).
5. With the bar full **it's yours** and goes into your Stable. The first time you also receive the
   **Tamer's Whistle**.

- **If anyone hits it** while it's subdued (you or another player), the bar drops 10% and the
  taming comes out worse. Summons don't touch it. If time runs out, it gets up and fights again; if
  you never fed it and don't carry its food, that one can die.
- **Perfect food** (golden critters, the Golden Delight, the Golden Carp) fills the bar on its own
  and adds quality.
- **Quality** (0-100): half of how clean the taming was, +20 for a perfect meal, and more if the
  creature was rare (Uncommon +5 … Nightmare +50). Grades: Crude, Fair (30), Good (50), Fine
  (70), Perfect (90). It gives up to **+15% damage**.
- **Bosses are never tamed.**

**Don't know what it eats?** The **Beastkeeper** tells you that too: they move into a free house as soon as anybody in the world
carries a Summoner Soul. Their **Field Guide** tells where every creature lives and everything it eats (the ones you
haven't met are shadows; the hardmode ones appear once the Wall falls). They sell a bug net and one simple food of each kind.

| Diet | Food |
|---|---|
| Meat | critters caught with the bug net (Bunny, Bird, Squirrel, Frog, Mouse, Duck…) or fish |
| Fruit or mushrooms | fruit (Apple, Banana…), Mushroom, Glowing Mushroom |
| Insects | bait: Worm, Firefly, Grasshopper, Lavafly… |
| Fish | Bass and the other fish |
| Delicacy | each mythic creature has its own, made at the cooking pot (§10) |

## 5. The Stable and the whistle

**The Stable** is the **STABLE** tab of the menu (P); it also opens with a **right click on the
whistle**. It holds up to **60** creatures, one row each:

- its **portrait** and its **name** (click to type another, up to 16 letters), its species and its
  slots;
- its **quality** and grade, its **level** with the experience bar, its **life** (with **FEED**)
  and its **damage**;
- **IN PACK / RESTING** (whether the whistle calls it), **LEAD** (the leader) and **RELEASE** (let
  it go for good; takes two clicks).

**The whistle** (Tamer's Whistle; 8 wood at a work bench) sends home the ones that are out and
calls your **pack**: the leader first, then the others from newest to oldest, as many as fit in
your slots (**PACK** turns red if they don't fit). The resting and the fainted don't come out.

**The leader** is the first one you tame, until you choose another: it's the one that transforms.

**Levels:** every point of damage a creature deals is a point of experience, **with any
Summoner**, even before you have a subclass (dummies, critters and statues don't count). Level L to L+1 takes
100 × L × L. Each species has its **ceiling** (10 before the Wall; 15, 20, 25 and 30 in hardmode)
and at it hits **15% harder**, spread over the levels. A bat will never hit like a griffin: keep
taming what's new.

## 6. Life and healing

- Its life comes from **your max life** by its size: small **40%**, normal **70%**, large
  **120%**, of legend (Hydra, Star Dragon) **160%**, and **+3% per level**.
- Foes hurt it: a body with its damage, a shot with double. The original creature's defense takes
  off half its value. After every blow, **1 s** in which it can't be hurt.
- **At 0 it faints**: it leaves the fight and the whistle **won't call it** until it eats. It is
  never lost.
- **Only two cures:**
  - **tamer whips**: they heal every creature of yours the lash passes over, once per lash (Beast
    Whip **6%**, Beastcaller **8%**, Wildmend **10%** of its life; ×1.5 with Mending Lash and 30%
    more with the Alphahide set). They hit foes for less;
  - **FEED** in the Stable: spends one meal of its diet, heals it **in full** and, if it had
    fainted, **gets it back up**.
- Nothing else: neither resting nor time. A hurt creature stays hurt.

> Pressed against a boss of its stage the whole time, a creature lasts about 12-22 s (in Expert,
> 5-9). With a tamer whip in hand, in classic you heal it faster than it gets hurt.

## 7. FEROCITY

**The five rules:**

1. **It fills with blood**: **+4 per second** for every foe bleeding from **your** beast wound
   (3 at once at most: 12 per second; 4 with Deep Wounds).
2. **The wound is opened** by your creatures' blows (3 s; each blow extends it 1.5 s, up to 8 s)
   and by your **combat whips** (Bloodfang, Feral, Savage, Alpha's). Tamer whips don't.
3. **Every prey that dies bleeding** gives **+10** at once (15 with Feast of Prey; 5 more with the
   Wildstalker set).
4. Without blood, it waits **5 s** and then drains (from full to empty in 30 s).
5. **Hitting doesn't fill it** and holding it full gives nothing: **spending it** does. It doesn't
   fill during the form.

> Gear fills it faster: the Alpha's Fang (and every piece that carries it) 30%, the Wildstalker set
> 25%, Scent of Blood 25%. Against a lone boss only one bleeds: without gear it takes 25 s; with
> your stage's gear and the branch, 10 to 17 s.

## 8. The skill key -- PRIMAL FORM

With the bar full, press the key:

- **Your leader transforms** (if it's not out, the highest-level one). If you have none out, the
  Ferocity isn't spent and a warning tells you to blow the whistle.
- It lasts **12 s**: it grows 50%, wears an aura of its colour, its eyes glow and it leaves a
  trail. **It hits 2.5 times harder**, moves 40% faster and takes two thirds of every blow.
  Transforming **doesn't heal**; if the transformed ones faint or go back to the Stable, the form
  ends.
- **It attacks in its family's way:**
  - **POUNCE** (walkers): every so often it leaps at its prey and lands in a shockwave.
  - **SWOOP** (flyers): it dashes in a straight line through its prey. The Griffin ends every dive
    in **SKYFALL**, a bigger shockwave.
  - **VOLLEY** (the Hornet): every shot is a fan of 5 stingers.
  - **FRENZY** (the Shark): it bites twice as often and its wounds last twice as long.
  - The mythics also fire **a fan**: 5 spines the Manticore, a ring of 8 flames the Phoenix,
    3 venom streams the Hydra, 7 stars the Dragon. The five **grow to their wild size**.
- The bar goes back to 0. When it ends, **the key rests 15 s**.
- **The fewer transform, the stronger each one:** the leader alone ×1.8; two (after Plantera) ×1.4
  each; the whole pack (after the Moon Lord) ×1.1 each. Gear and the branch multiply on top ("the
  form hits X% harder").

## 9. The 3 tiers of your mechanic (they grow with the world)

| Tier | When | What changes |
|---|---|---|
| **AWAKENED** | On awakening (the Wall) | Your leader: 12 s, ×1.8. 15 s rest. |
| **DEEPENED** | When **Plantera** dies | **Two creatures** (the leader and the highest-level one), ×1.4 each, **14 s**. **12 s** rest. Ferocity fills 20% faster, drains 15% slower and the form hits 10% harder. |
| **PERFECTED** | When the **Moon Lord** dies | **The whole pack**, ×1.1 each, **16 s**. **10 s** rest. Ferocity fills 40% faster, drains 30% slower and the form hits 20% harder. |

> 🔔 When Plantera dies (and later the Moon Lord), about two seconds later the Awakening ceremony
> plays again with **YOUR MECHANIC DEEPENS** and what you gained.

## 10. The creatures

**Damage**: a freshly tamed one's, before its quality, its level and your bonuses. **Ceiling**: its
max level. The ones from before the Wall can be tamed by any Summoner; the hardmode ones, only by
the Beast Tamer. **Lesson**: what the Beastkeeper takes for teaching it to you (one to six hunts).

| Creature | Where | Family | Eats | Slots | Damage | Ceiling | Its own | Lesson |
|---|---|---|---|---|---|---|---|---|
| **Slime** | surface | walks (hops) | fruit or mushrooms | ½ | 4 | 10 | keeps its colour | free |
| **Demon Eye** | surface, at night | flies | meat | ½ | 4 | 10 | | 2 Lens |
| **Cave Bat** | caves | flies | insects | ½ | 4 | 10 | very fast | 3 Cave Bat Wing |
| **Vulture** | desert | flies | meat | 1 | 9 | 10 | | 2 Vulture Feather |
| **Crab** | ocean | walks | fish | 1 | 9 | 10 | | 2 Crab Claw |
| **Wall Creeper** | spider nests | walks | insects | 1 | 15 | 10 | poisons | 2 Wall Creeper Leg |
| **Antlion Charger** | desert | walks | insects | 1 | 15 | 10 | | 2 Antlion Mandible |
| **Snow Flinx** | snow | walks | fruit or mushrooms | ½ | 7 | 10 | | 4 Flinx Fur |
| **Ice Bat** | ice caves | flies | insects | ½ | 7 | 10 | chills | 3 Ice Bat Fang |
| **Hornet** | jungle | shoots | fruit or mushrooms | 1 | 21 | 10 | stingers that poison | 3 Stinger |
| **Jungle Bat** | jungle | flies | insects | ½ | 7 | 10 | | 3 Jungle Bat Ear |
| **Shark** | ocean | swims | fish | 2 | 30 | 10 | +25% in water; slower out of it | 3 Shark Fin |
| **Eater of Souls** | Corruption | flies | meat | 1 | 15 | 10 | | 2 Rotten Chunk |
| **Crimera** | Crimson | flies | meat | 1 | 15 | 10 | | 2 Vertebra |
| **Hellbat** | Underworld | flies | insects (Lavafly) | ½ | 10 | 10 | burns | 3 Hellbat Claw |
| **Unicorn** | the Hallow | walks | fruit or mushrooms | 1 | 32 | 15 | gallops | 3 Unicorn Horn |
| **Pigron** | ice caves reached by the Corruption, the Crimson or the Hallow | flies | meat | 1 | 31 | 15 | | 2 Pigron Snout |
| **Basilisk** | underground desert | walks | meat | 1 | 33 | 15 | | 5 Sturdy Fossil |
| **Griffin** (new) | the Hallow's sky | flies | its delicacy | 2 | 63 | 15 | form: SKYFALL | 3 Griffin Feather |
| **Manticore** (new) | desert, after a mechanical boss | walks | its delicacy | 2 | 68 | 20 | spines that poison | 3 Manticore Spine |
| **Phoenix** (new) | Underworld, after a mechanical boss | flies | its delicacy | 2 | 77 | 20 | burns; reborn once every time you call it | 3 Phoenix Ember |
| **Hydra** (new, mini-boss) | jungle, after Plantera | walks | its delicacy | 3 | 245 | 25 | spits venom | 3 Hydra Scale |
| **Star Dragon** (new) | space, after the Moon Lord | flies | its delicacy | 3 | 300 | 30 | star breath | 3 Star Dragon Scale |

**The delicacies** are cooked at the Cooking Pot: **Griffin's** (cooked fish, 6 pixie dust, 2
souls of flight), **Manticore's** (fish, 4 antlion mandibles, a soul of might), **Phoenix's** (3
Fireblossom, 2 hellstone bars, a soul of fright), **Hydra's** (2 fish, 2 chlorophyte bars, 5 jungle
spores) and **Star Dragon's** (fish, 5 fallen stars, 2 luminite bars). The wild mythics spawn for
everyone and drop their material (Griffin Feather, Manticore Spine, Phoenix Ember, Hydra Scale,
Star Dragon Scale): your gear is made from it.

**Hunting the five great ones.** In the wild they are huge, and they fight in turns: they roam, **give a signal**, strike and rest.
The signal is always the same: they stop, roar, and the place the blow comes from glows. Get out of the way then, and hit them
while they rest. When weak they tire: they drool, move slower and signal for longer; that is the whip's moment. There is only one of
each at a time.

| Beast | Life | What it does |
|---|---|---|
| **Griffin** | 1200 | dives at you; below half life, twice in a row |
| **Manticore** | 2800 | spines from its tail (3; below half life, 5) and, the next turn, a pounce |
| **Phoenix** | 1800 | a fan of flames; every third time it crosses the sky and rains them. Reborn once |
| **Hydra** | 9000 | its three heads spit one after another (below half life, two rounds); up close, it lunges |
| **Star Dragon** | 18000 | a stream of stars and, the next turn, it falls like a comet (below half life, two) |

## 11. The passive tree (Beast branch)

Nineteen nodes in a chain, and the keystone. Each one gives **a bonus for any Summoner** and **a
twist of taming, life or PRIMAL FORM for the Beast Tamer**. The **slots** of nodes 3, 8, 13 and 18
are the Beast Tamer's only:

| Node | Cost | Any Summoner | The Beast Tamer |
|---|---|---|---|
| **Scent of Blood** | 1 | +4% summon damage | Ferocity fills 25% faster |
| **Gentle Hand** | 1 | +6% whip speed | you subdue at 30% life, not 20% |
| **Growing Pack** | 2 | +4% summon damage | **+1 slot** |
| **Mending Lash** | 2 | +10% whip range | your tamer whips heal ×1.5 |
| **Thick Hide** | 3 | +5% summon damage | your creatures have 15% more life |
| **Primal Might** | 3 | +25% summon knockback | the form hits 15% harder and knocks back twice as hard |
| **Patient Hunter** | 3 | +1 sentry slot | subdued for 45 s, not 30, and eats twice as fast |
| **Den of Many** | 4 | +4% summon damage | **+1 slot** |
| **Lingering Rage** | 4 | +20 max life | Ferocity waits 10 s before draining, and drains 40% slower |
| **Feast of Prey** | 4 | +5% summon damage | a prey that dies bleeding gives 15, not 10 |
| **Long Hunt** | 5 | +6% whip speed | the form lasts 3 s longer |
| **Deep Wounds** | 5 | +5 summon armor penetration | 4 bleeding foes count at once, not 3 |
| **Great Pack** | 5 | +4% summon damage | **+1 slot** |
| **Will to Live** | 6 | +6 defense | once per call, the blow that would make it faint leaves it at 1 life |
| **Ironhide Form** | 6 | +5% summon damage | the form takes half of every blow, not two thirds |
| **Seasoned Pack** | 6 | +20 max life | your creatures gain experience 50% faster |
| **Swift Return** | 7 | +5% summon damage | the key rests 4 s less after the form (never under 5 s) |
| **Boundless Pack** | 7 | +4% summon damage | **+1 slot** |
| **Alpha's Call** | 7 | +20 max life | one more creature transforms (two before Plantera, three before the Moon Lord) |
| **WILD HUNT** (keystone) | 8 | -- | during the form, prey that die bleeding keep filling Ferocity; if it's full when the form ends, the form starts again without resting, **once** (the second one ends with its rest) |

(The old nodes -- Wild Bond, Alpha Beast, Primal Instinct, Pack Leader, Savage Alpha, Feral Roar,
Bloodhound, Apex Predator -- and the Apex Alpha keystone were retired in 0.10: whoever had them gets
their points back.)

## 12. Stats -- what to raise

**Beast affinity first** (it decides the subclass). Then **Power** (+% to all damage: your
creatures too), **Vitality** (your life is your creatures' life: they grow with it) and **Agility**
(moving while your pack fights). **Precision is useless: summons never crit.** **Focus is nearly
useless**: the whistle costs no mana.

## 13. Armour and accessories

**Armour:** a ladder: each of your sets **is made from the one before**. The pieces serve any
Summoner; the bonus of all three, from the second set on, only works as a Beast Tamer. The six made
of the mod's metals (Soulstone, Animite, Revenite, Wraithite, Aetherium and Nullsteel) serve **any
class**:

| When | Set | Defense | The pieces | With all three | Made of |
|---|---|---|---|---|---|
| From the start | **Soulstone** | 10 | +2% critical chance / +2% damage / +5% movement speed | +6% damage for your Soul's class | 33 Soulstone Bar |
| From the start | **Animite** | 16 | +4% critical chance / +4% damage / +8% movement speed | +10% damage for your Soul's class, and +2 defense | the Soulstone set + 27 Animite Bar |
| The evil biome, the jungle, the Underworld | **Revenite** | 22 | +6% critical chance / +6% damage / +10% movement speed | +14% damage and +5% crit for your Soul's class, and +4 defense | the Animite set + 33 Revenite Bar |
| The evil biome, the jungle, the Underworld | **Packmaster's** | 14 | +1 minion / +10% summon damage / +5% summon damage and +8% movement speed | +1 minion, and your whip tags bite deeper | 36 Bee Wax + 20 Leather |
| Early hardmode | **Wildstalker** | 22 | +1 minion and +6% summon damage / +1 minion and +8% summon damage / +6% whip speed and +8% movement speed | Ferocity fills 25% faster, and every prey that dies bleeding gives 5 more | the Packmaster's set + 21 Leather + 20 Soul of Night + 7 Griffin Feather |
| Early hardmode | **Wraithite** | 36 | +6% critical chance / +7% damage / +3% crit and +10% movement speed | +16% damage for your Soul's class, and +4 defense | 48 Wraithite Bar |
| Early hardmode | **Aetherium** | 46 | +8% critical chance / +9% damage / +4% damage and +12% movement speed | +22% damage and +6% crit for your Soul's class, and +6 defense | the Wraithite set + 33 Aetherium Bar |
| After the mechanical bosses | **Alphahide** | 34 | +1 minion and +8% summon damage / +1 minion and +14% summon damage / +10% whip speed and +8% movement speed | Your creatures have 20% more life, and your tamer whips heal 30% more | the Wildstalker set + 26 Chlorophyte Bar + 7 Manticore Spine |
| After the mechanical bosses | **Nullsteel** | 58 | +10% critical chance / +12% damage / +5% damage and +14% movement speed | +30% damage and +10% crit for your Soul's class, and +8 defense | the Aetherium set + 40 Nullsteel Bar |
| After Golem | **Primeval** | 37 | +1 minion and +12% summon damage / +1 minion and +14% summon damage / +8% summon damage and +10% movement speed | +2 minion slots, and the Primal Form hits 20% harder and lasts 2 seconds longer | the Alphahide set + 14 Beetle Husk + 4 Hydra Scale + 20 Soul of Might |

**Accessories -- the Pack family:** they fuse, and a fused piece gives what its parts gave in **one
slot** plus a gift of its own (and is not worn beside what it absorbed). The table ends with the
ones that serve your whole class:

```
Alpha's Fang ─┬─ Beastlord's Collar ──┐
              └─ Primal Totem ────────┴─ Wildheart Mantle ─┐
Eternal Crown ─────────────────────────────────────────────┴─ Covenant of the Wild
```

| Accessory | What it does | Made of |
|---|---|---|
| **Alpha's Fang** | +5% summon damage. Beast Tamer: Ferocity fills 30% faster | 10 Leather + 6 Stinger + 3 Vine |
| **Beastlord's Collar** | +5% summon damage and +1 minion. Beast Tamer: Ferocity fills 30% faster, and your creatures have 10% more life | **Alpha's Fang** + 1 Summoner Emblem + 8 Soul of Night |
| **Primal Totem** | +5% summon damage and +1 minion. Beast Tamer: Ferocity fills 30% faster, and the Primal Form hits 10% harder | **Alpha's Fang** + 4 Griffin Feather + 8 Soul of Light |
| **Wildheart Mantle** | The Collar and the Totem, worn as one. +5% summon damage and +2 minions. Beast Tamer: Ferocity fills 30% faster; your creatures have 10% more life; the Primal Form hits 10% harder, and after it the key rests 2 seconds less | **Beastlord's Collar** + **Primal Totem** + 10 Ectoplasm |
| **Covenant of the Wild** | +19% summon damage and +4 minions. Beast Tamer: Ferocity fills 69% faster; your creatures have 10% more life; the Primal Form hits 22% harder and lasts 2 seconds longer, and after it the key rests 2 seconds less | **Wildheart Mantle** + **Eternal Crown** + 2 Star Dragon Scale + 8 Luminite Bar |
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

> The Beastlord's Collar and the Primal Totem can be worn together (two slots; that way the Fang's
> share counts twice); the Wildheart Mantle joins them in one and counts the Fang once. The Covenant
> of the Wild and the Covenant of the Host carry the same Crown: they're not worn together.

> **How many minions fit:** the pieces of this family that give minions, and the Eternal Crown, are
> worn with the Pygmy Necklace, but not with the Soul of the Pack, the Necromantic Scroll or the
> Papyrus Scarab: a right click swaps one for the other.

## 14. The whips

Two families. **Combat** whips open the **beast wound** (the blood that fills Ferocity) and hit
between 0.85 and 1 times the vanilla whip of their stage. **Tamer** whips heal your creatures as
they pass and hit for less (0.70-0.85): healing is their job. **Mid-fight you choose which one you
hold.**

(The numbers, the recipes and what each one does come out of the game, as of 0.12. **Left** and
**right** are the clicks; **hold** is keeping the button down.)

| When | Weapon | Damage | What it does | How to get it |
|---|---|---|---|---|
| From the start | **Tamer's Whistle** | — | **Left:** Calls your pack, the leader first. **Right:** The Stable. HOLD: they come to your side, unhurt for 3 s | 8 Wood |
| From the start | **Training Whip** | 8 | Only the tip cracks: 160% there | 10 Wood |
| From the start | **Leather Lash** | 15 | **Left:** Tags foes, and weakens beasts to tame. **Right:** The lasso: drags a small foe to your feet | **Training Whip** + 6 Leather + 6 Iron/Lead Bar |
| The evil biome, the jungle, the Underworld | **Thorn Lash** | 23 | **Left:** Poison; barbs that miss take root. **Right:** A volley of 5 poison barbs | 1 Snapthorn + 4 Vine |
| The evil biome, the jungle, the Underworld | **Revenite Lash** | 16 | A cord to your nearest creature, that flies into the foe | 13 Revenite Bar |
| The evil biome, the jungle, the Underworld | **Bloodfang Whip** | 25 | Bites going and tears coming back; tagged foes bleed | **Leather Lash** + 8 Demonite/Crimtane Bar + 6 Shadow Scale/Tissue Sample |
| The evil biome, the jungle, the Underworld | **Molten Lash** | 40 | **Left:** Sets tagged foes ablaze. **Hold left:** A ring of fire that grows; let go and it lashes | **Leather Lash** + 10 Hellstone Bar |
| Early hardmode | **Beast Whip** | 30 | Heals your creatures 6%; two of them jump on the foe | Your gift when you awaken |
| Early hardmode | **Beastcaller Whip** | 32 | Heals 8%. Crack it up, ahead or down: three orders for the pack | **Leather Lash** + 1 Spinal Tap + 8 Mythril/Orichalcum Bar |
| After the mechanical bosses | **Feral Lash** | 45 | Two whips; where they cross, a cut for 35% more | **Bloodfang Whip** + 1 Durendal + 8 Soul of Might |
| After the mechanical bosses | **Nullsteel Lash** | 40 | Its tip comes out behind the foe, up to 24 tiles away, through walls | **Revenite Lash** + 10 Nullsteel Bar |
| After Plantera | **Wildmend Lash** | 66 | Heals 10%, and opens flowers that keep healing | **Beastcaller Whip** + 14 Chlorophyte Bar + 2 Life Fruit + 4 Ectoplasm |
| After Plantera | **Savage Lash** | 80 | **Left:** Bleeds and poisons. **Hold left:** It winds round the foe and tightens | **Feral Lash** + 12 Chlorophyte Bar + 6 Ectoplasm |
| After the Moon Lord | **Alpha's Lash** | 110 | A ghost wolf: every 3rd lash bites for 140% and the pack leaps | **Savage Lash** + 10 Luminite Bar + 6 Solar Fragment |

The hardmode whips and the Beast Whip are the Beast Tamer's only.

## 15. 🔁 The combat loop

**The rhythm:** whistle → your pack comes out (leader first) → they bite and the foe bleeds →
Ferocity climbs (the combat whip keeps the wound open) → **PRIMAL FORM** with **READY** → **key**
→ 12 s of form → rest → again. **Switch whips** as needed: combat for the blood, tamer when your
pack is hurt.

**Against a boss:** only one bleeds, so the bar takes a while (10 to 17 s with gear and the
branch). Keep a tamer whip at hand: a boss makes your creatures faint. The WILD HUNT doesn't repeat
here: no prey dies during the form.

**Against crowds:** up to three bleed at once (four with Deep Wounds) and every prey that falls
fills the bar at once. With the WILD HUNT, the form repeats once in a row.

## 16. Common mistakes

- ❌ **The key does nothing** → check `Esc → Controls → Class Skill`. If the bar doesn't say
  **READY**, it isn't full yet; if it says **rest**, the key is resting; if **"No creature is
  out"** appears, blow the whistle.
- ❌ **I can't subdue it / the lash killed it** → you don't carry its food (without it, and
  with one of its kind already in your Stable, the hit can kill it), it wasn't below 20%, it's a hardmode one and you're not a Beast Tamer yet, or it's a boss.
- ❌ **Ferocity won't climb** → nothing bleeds from your wound: your creatures aren't biting, or
  you only hold a tamer whip (it opens no wound).
- ❌ **My creatures don't level up** → they only level while you wear your Summoner Soul; dummies
  and statues don't count; or they're at their ceiling.
- ❌ **The whistle doesn't call it** → it has fainted (**FEED** in the Stable), it's resting (set
  it **IN PACK**) or it doesn't fit in your slots (**PACK** in red).
- ❌ **I'm looking for my six old beasts** → they left in 0.10: their staves are keepsakes and the
  old nodes gave their points back.

---

## 17. Progression by boss -- PRE-HARDMODE

> ⚠️ **Before the Wall you are NOT a Beast Tamer**, but **you already tame**: start the collection.
> Your pre-HM goal: **raise Beast affinity** (Beast branch of the tree) and fill your Stable.

| Boss | Weapons | Armour | Accessories | How |
|---|---|---|---|---|
| **King Slime** | Tamer's Whistle, Leather Lash (15) | Soulstone (10) | Soul of the Pack, Hermes Boots, Cloud in a Bottle | Stay on a platform and keep your whip on the King. **Tame:** Slime, Cave Bat, Demon Eye |
| **Eye of Cthulhu** | Leather Lash (15) | Animite (16) | Soul of the Pack, Band of Regeneration | Run sideways on a long platform and keep the whip on it. **Tame:** Crab, Vulture, Snow Flinx |
| **Eater / Brain** | Thorn Lash (23), Leather Lash (15) | Animite (16) | Alpha's Fang, Band of Regeneration, Feral Claws (your whip) | Eater: whip any segment. Brain: the Creepers first. **Tame:** Hornet, Shark, Wall Creeper |
| **Queen Bee** | Bloodfang Whip (25), Thorn Lash (23) | Revenite (22) | Alpha's Fang, Feral Claws (your whip) | Fight in the open: clear her nest before you wake her. **Tame:** Eater of Souls or Crimera |
| **Skeletron** | Molten Lash (40), Bloodfang Whip (25) | Packmaster's (14) | Alpha's Fang, Pygmy Necklace (Witch Doctor) | Mark a hand, then the other, then the head. Finish before dawn. **Tame:** Hellbat (with a Lavafly) |
| **Deerclops** | Molten Lash (40), Bloodfang Whip (25) | Packmaster's (14) | Alpha's Fang, Pygmy Necklace, Bewitching Table | Do not run far: away from everyone it cannot be hurt |
| **Prototype-01** | Molten Lash (40), Bloodfang Whip (25) | Packmaster's (14) | Alpha's Fang, Pygmy Necklace, Lightning Boots | It copies YOUR class. Its attacks come in order, then it rests with the core bare: whip it then |
| **Wall of Flesh** | Molten Lash (40), Bloodfang Whip (25) | Packmaster's (14) | Alpha's Fang, Whipclaw, Summoning Potion, Bewitching Table | A long bridge across the Underworld; keep the whip on the mouth |

**How to call Prototype-01:** with the **Corrupted Soul Core**. The Eternal sells it for 3 gold once
you carry a class Soul, or it is made at an anvil (2 Ancient Battery + 6 Energy Crystal + 10 Damaged
Circuit). It is **four bosses in one**: it takes the form of YOUR Soul, so to you it comes with a
whip and its creatures, like a Summoner. Its attacks always come **in the same order**, and at the
end it rests **with its core bare**: that is your moment.

**What it drops:** Prototype Cores, Soul Alloy, the Soulforged Sabre, the accessory of its form (for
you, the **Whipclaw**) and the **Prototype Learning Module**, which gives **+5% experience forever**
(one per character).

> ✨ **Killing the Wall at level 20 makes you a Beast Tamer** and you receive the **Beast Whip**.
> Here Ferocity, PRIMAL FORM and your creatures' levels begin.

## 18. Progression by boss -- HARDMODE

> Now you ARE a Beast Tamer. Your mechanic's unlocks: **two transform when Plantera dies**, **the
> whole pack when the Moon Lord dies**. **Golden rule:** tame what's new at every stage; the old
> ones stay at their ceiling.

| Boss | Weapons | Armour | Accessories | How |
|---|---|---|---|---|
| **Queen Slime** | Beast Whip (30), Beastcaller Whip (32) | Packmaster's (14) | Beastlord's Collar, Primal Totem, Wings, Summoner Emblem | Mark her, not her slimes. At half life she flies. **Tame:** Unicorn, Pigron, Basilisk |
| **The Twins** | Beastcaller Whip (32) | Wildstalker (22) | Beastlord's Collar, Primal Totem, Wings, Summoner Emblem | Mark one until it falls, then the other. **Tame:** Griffin |
| **The Destroyer** | Beastcaller Whip (32) | Wildstalker (22) | Beastlord's Collar, Primal Totem, Wings, Pygmy Necklace | Mark any segment and stay high. Its probes drop hearts. **Tame:** Manticore, Phoenix |
| **Skeletron Prime** | Feral Lash (45), Beastcaller Whip (32) | Wildstalker (22) | Beastlord's Collar, Primal Totem, Wings, Summoner Emblem | Mark the head, not the arms. Only at night |
| **Prototype-02** | Feral Lash (45), Nullsteel Lash (40) | Alphahide (34) | Beastlord's Collar, Primal Totem, Avenger Emblem | Woken with the Awakened Soul Core, once the 3 mechanical bosses are down |
| **Plantera** | Feral Lash (45), Nullsteel Lash (40) | Alphahide (34) | Beastlord's Collar, Primal Totem, Avenger Emblem, Charm of Myths | Dig a wide arena in the underground jungle before you break the bulb |
| **Golem** | Savage Lash (80), Wildmend Lash (66) | Alphahide (34) | Wildheart Mantle, Hercules Beetle, Pygmy Necklace | It barely moves: your pack does the work, you jump its fists. **Tame:** Hydra |
| **Duke Fishron / Empress of Light** | Savage Lash (80), Wildmend Lash (66) | Primeval (37) | Wildheart Mantle, Pygmy Necklace, Master Ninja Gear | Duke: on the beach, run in circles. Empress: only at night |
| **Lunatic Cultist + Pillars** | Savage Lash (80), Wildmend Lash (66) | Primeval (37) | Wildheart Mantle, Pygmy Necklace, Celestial Shell | Never mark his copies. Then the 4 Pillars: kill their armies to drop the shields |
| **Moon Lord** | Savage Lash (80), Wildmend Lash (66) | Primeval (37) | Wildheart Mantle, Pygmy Necklace, Ankh Shield | Mark each eye while it is open: the hands, the head, then the core |
| **After the Moon Lord** | Alpha's Lash (110), Wildmend Lash (66) | Primeval (37) | Eternal Crown, Covenant of the Wild | Luminite and the Pillars' fragments make your last pieces. **Tame:** Star Dragon |

**How to call Prototype-02:** with the **Awakened Soul Core**. In hardmode the Eternal sells it for
12 gold, or it is made from 6 Prototype Core + 3 Soul of Might + 3 Soul of Sight + 3 Soul of Fright.
It drops the Refined Prototype Core and the Soulforged Greatsaber.
