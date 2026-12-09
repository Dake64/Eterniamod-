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
tame** the 15 creatures from before the Wall and start your collection (they don't level up yet).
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

**The five steps:**

1. **Carry its food** in your inventory (each one's diet is in §10). Without it, the lash is a
   normal hit: it can kill it.
2. **Weaken it** below **20%** of its life (30% with Gentle Hand).
3. **Lash it with your whip**: it is **SUBDUED**. It drops, glows gold, doesn't fight, can't die,
   and shows a **taming bar** and a **time line** (**30 s**; 45 with Patient Hunter).
4. **Feed it**: with its food in your hand, **click on it** (15 tiles away at most). Each meal fills
   part of the bar over 1.5 s; the strong ones need more (2 to 6 meals).
5. With the bar full **it's yours** and goes into your Stable. The first time you also receive the
   **Tamer's Whistle**.

- **If anyone hits it** while it's subdued (you or another player), the bar drops 10% and the
  taming comes out worse. If time runs out, it gets up and fights again.
- **Perfect food** (golden critters, the Golden Delight, the Golden Carp) fills the bar on its own
  and adds quality.
- **Quality** (0-100): half of how clean the taming was, +20 for a perfect meal, and more if the
  creature was rare (Uncommon +5 … Nightmare +50). Grades: Crude, Fair (30), Good (50), Fine
  (70), Perfect (90). It gives up to **+15% damage**.
- **Bosses are never tamed.**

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

**Levels:** every point of damage a creature deals is a point of experience, **only at your side
while you are a Beast Tamer** (dummies, critters and statues don't count). Level L to L+1 takes
100 × L × L. Each species has its **ceiling** (10 before the Wall; 15, 20, 25 and 30 in hardmode)
and at it hits **15% harder**, spread over the levels. A bat will never hit like a griffin: keep
taming what's new.

## 6. Life and healing

- Its life comes from **your max life** by its size: small **40%**, normal **70%**, large
  **120%**, and **+3% per level**.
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
    3 venom streams the Hydra, 7 stars the Dragon. The five new ones **change their sprite**.
- The bar goes back to 0. When it ends, **the key rests 15 s**.
- **The fewer transform, the stronger each one:** the leader alone ×2.5; two (after Plantera) ×1.8
  each; the whole pack (after the Moon Lord) ×1.1 each. Gear and the branch multiply on top ("the
  form hits X% harder").

## 9. The 3 tiers of your mechanic (they grow with the world)

| Tier | When | What changes |
|---|---|---|
| **AWAKENED** | On awakening (the Wall) | Your leader: 12 s, ×2.5. 15 s rest. |
| **DEEPENED** | When **Plantera** dies | **Two creatures** (the leader and the highest-level one), ×1.8 each, **14 s**. **12 s** rest. Ferocity fills 20% faster, drains 15% slower and the form hits 10% harder. |
| **PERFECTED** | When the **Moon Lord** dies | **The whole pack**, ×1.1 each, **16 s**. **10 s** rest. Ferocity fills 40% faster, drains 30% slower and the form hits 20% harder. |

> 🔔 When Plantera dies (and later the Moon Lord), about two seconds later the Awakening ceremony
> plays again with **YOUR MECHANIC DEEPENS** and what you gained.

## 10. The creatures

**Damage**: a freshly tamed one's, before its quality, its level and your bonuses. **Ceiling**: its
max level. The ones from before the Wall can be tamed by any Summoner; the hardmode ones, only by
the Beast Tamer.

| Creature | Where | Family | Eats | Slots | Damage | Ceiling | Its own |
|---|---|---|---|---|---|---|---|
| **Slime** | surface | walks (hops) | fruit or mushrooms | ½ | 4 | 10 | keeps its colour |
| **Demon Eye** | surface, at night | flies | meat | ½ | 4 | 10 | |
| **Cave Bat** | caves | flies | insects | ½ | 4 | 10 | very fast |
| **Vulture** | desert | flies | meat | 1 | 9 | 10 | |
| **Crab** | ocean | walks | fish | 1 | 9 | 10 | |
| **Wall Creeper** | spider nests | walks | insects | 1 | 15 | 10 | poisons |
| **Antlion Charger** | desert | walks | insects | 1 | 15 | 10 | |
| **Snow Flinx** | snow | walks | fruit or mushrooms | ½ | 7 | 10 | |
| **Ice Bat** | ice caves | flies | insects | ½ | 7 | 10 | chills |
| **Hornet** | jungle | shoots | fruit or mushrooms | 1 | 21 | 10 | stingers that poison |
| **Jungle Bat** | jungle | flies | insects | ½ | 7 | 10 | |
| **Shark** | ocean | swims | fish | 2 | 30 | 10 | +25% in water; slower out of it |
| **Eater of Souls** | Corruption | flies | meat | 1 | 15 | 10 | |
| **Crimera** | Crimson | flies | meat | 1 | 15 | 10 | |
| **Hellbat** | Underworld | flies | insects (Lavafly) | ½ | 10 | 10 | burns |
| **Unicorn** | the Hallow | walks | fruit or mushrooms | 1 | 32 | 15 | gallops |
| **Pigron** | ice caves | flies | meat | 1 | 31 | 15 | |
| **Basilisk** | underground desert | walks | meat | 1 | 33 | 15 | |
| **Griffin** (new) | the Hallow's sky | flies | its delicacy | 1 | 34 | 15 | form: SKYFALL |
| **Manticore** (new) | desert, after a mechanical boss | walks | its delicacy | 1 | 36 | 20 | spines that poison |
| **Phoenix** (new) | Underworld, after a mechanical boss | flies | its delicacy | 1 | 40 | 20 | burns; reborn once every time you call it |
| **Hydra** (new, mini-boss) | jungle, after Plantera | walks | its delicacy | 2 | 170 | 25 | spits venom |
| **Star Dragon** (new) | space, after the Moon Lord | flies | its delicacy | 2 | 210 | 30 | star breath |

**The delicacies** are cooked at the Cooking Pot: **Griffin's** (cooked fish, 6 pixie dust, 2
souls of flight), **Manticore's** (fish, 4 antlion mandibles, a soul of might), **Phoenix's** (3
Fireblossom, 2 hellstone bars, a soul of fright), **Hydra's** (2 fish, 2 chlorophyte bars, 5 jungle
spores) and **Star Dragon's** (fish, 5 fallen stars, 2 luminite bars). The wild mythics spawn for
everyone and drop their material (Griffin Feather, Manticore Spine, Phoenix Ember, Hydra Scale,
Star Dragon Scale): your gear is made from it.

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

**Armour:** a ladder, each rung one part of the trade (the set bonus works only as a Beast Tamer;
the pieces give slots and damage to any Summoner):

| Set | Stage | Pieces | Set bonus |
|---|---|---|---|
| **Wildstalker** (wolf hood) | Leather + Souls of Night + griffin feathers (early hardmode) | +2 slots, +14% damage, +6% whip speed, +8% movement | **THE BLOOD:** Ferocity fills 25% faster and every prey that dies bleeding gives 5 more |
| **Alphahide** | Chlorophyte + manticore spines (after the mechs) | +2 slots, +22% damage, +10% whip speed, +8% movement | **THE PACK:** your creatures have 20% more life and your tamer whips heal 30% more |
| **Primeval** (antlered skull) | Beetle husk + hydra scales + Souls of Might (after Golem) | +2 slots, +34% damage, +10% movement | **THE FORM:** +2 slots, and PRIMAL FORM hits 20% harder and lasts 2 s longer |

**Accessories -- the Pack family:** they fuse, and the fused piece gives what its parts gave in
**a single slot** plus a gift of its own (and isn't worn alongside what it absorbed):

```
Alpha's Fang ─┬─ Beastlord's Collar ──┐
              └─ Primal Totem ────────┴─ Wildheart Mantle ─┐
Eternal Crown ─────────────────────────────────────────────┴─ Covenant of the Wild
```

| Accessory | Recipe | Any Summoner | The Beast Tamer |
|---|---|---|---|
| **Alpha's Fang** | 10 leather + 6 stingers + 3 vines, anvil (before the Wall) | +5% damage | Ferocity 30% faster |
| **Beastlord's Collar** | Fang + Summoner Emblem + 8 Souls of Night | +1 slot, +5% | the Fang's, and your creatures 10% more life |
| **Primal Totem** | Fang + 4 griffin feathers + 8 Souls of Light | +1 slot, +5% | the Fang's, and the form hits 10% harder |
| **Wildheart Mantle** | Collar + Totem + 10 ectoplasm (after Plantera) | +2 slots, +5% | all of the above, and the key rests 2 s less (never under 5 s) |
| **Eternal Crown** | Soul of the Pack + Avenger Emblem + 12 luminite | +2 slots, +14% | Ferocity 30% faster and the form 12% harder (and its own for the Advanced Summoner and the Tech Summoner) |
| **Covenant of the Wild** | Mantle + Eternal Crown + 2 Star Dragon scales + 8 luminite | +4 slots, +19% | all of the above (Ferocity 69% faster, the form 22% harder) and the form lasts 2 s longer |

> The Beastlord's Collar and the Primal Totem can be worn together (two slots; that way the Fang's
> share counts twice); the Wildheart Mantle joins them in one and counts the Fang once. The Covenant
> of the Wild and the Covenant of the Host carry the same Crown: they're not worn together.

## 14. The whips

Two families. **Combat** whips open the **beast wound** (the blood that fills Ferocity) and hit
between 0.85 and 1 times the vanilla whip of their stage. **Tamer** whips heal your creatures as
they pass and hit for less (0.70-0.85): healing is their job. **Mid-fight you choose which one you
hold.**

| Whip | Family | Damage / ticks | Recipe (stage) | Its own |
|---|---|---|---|---|
| **Beast Whip** | tamer | 30 / 26 | on promotion | heals 6%; +12 to the target |
| **Bloodfang Whip** | combat | 31 / 25 | 10 demonite or crimtane bars + 6 scales, anvil (before the Wall; any Summoner) | opens the wound 5 s; +7 to the target |
| **Beastcaller Whip** | tamer | 32 / 26 | 8 mythril or orichalcum bars + 6 leather (early hardmode) | heals 8%; +12 to the target |
| **Feral Lash** | combat | 45 / 24 | 12 hallowed bars + 8 Souls of Might (after the mechs) | opens the wound 6 s; +16 to the target |
| **Savage Lash** | combat | 80 / 22 | 16 chlorophyte + 6 ectoplasm (after Plantera) | opens the wound 7 s and poisons; +20 to the target |
| **Wildmend Lash** | tamer | 66 / 24 | 14 chlorophyte + 2 Life Fruit + 4 ectoplasm (after Plantera) | heals 10%; +8 to the target |
| **Alpha's Lash** | combat | 110 / 20 | 12 luminite + 6 solar fragments (after the Moon Lord) | opens the wound 8 s; +26 to the target |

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
- ❌ **I can't subdue it / the lash killed it** → you don't carry its food (the lash was a normal
  hit), it wasn't below 20%, it's a hardmode one and you're not a Beast Tamer yet, or it's a boss.
- ❌ **Ferocity won't climb** → nothing bleeds from your wound: your creatures aren't biting, or
  you only hold a tamer whip (it opens no wound).
- ❌ **My creatures don't level up** → they only level at your side while you're a Beast Tamer
  (not before promotion); dummies and statues don't count; or they're at their ceiling.
- ❌ **The whistle doesn't call it** → it has fainted (**FEED** in the Stable), it's resting (set
  it **IN PACK**) or it doesn't fit in your slots (**PACK** in red).
- ❌ **I'm looking for my six old beasts** → they left in 0.10: their staves are keepsakes and the
  old nodes gave their points back.

---

## 17. Progression by boss -- PRE-HARDMODE

> ⚠️ **Before the Wall you are NOT a Beast Tamer**, but **you already tame**: start the collection.
> Your pre-HM goal: **raise Beast affinity** (Beast branch of the tree) and fill your Stable.

| Stage | What to do |
|---|---|
| **The start** | Any whip and its food: tame a **Slime** (fruit) or a **Demon Eye** (meat: a bunny with the bug net). Craft the **Tamer's Whistle** (8 wood) |
| **Caves and biomes** | **Wall Creeper**, **Antlion Charger**, **Snow Flinx**, **Ice Bat**, **Hornet**, **Jungle Bat**, **Shark**, **Crab** (carry bait, fruit and fish) |
| **The jungle** | **Alpha's Fang** (leather, stingers, vines) |
| **Eater of Worlds / Brain of Cthulhu** | **Bloodfang Whip** (evil bars + scales); **Eater of Souls** or **Crimera** |
| **The Underworld** | **Hellbat** (with a Lavafly) |
| **Wall of Flesh** | At level 20 with Beast affinity in the lead |

> ✨ **Killing the Wall at level 20 makes you a Beast Tamer** and you receive the **Beast Whip**.
> Here Ferocity, PRIMAL FORM and your creatures' levels begin.

## 18. Progression by boss -- HARDMODE

> Now you ARE a Beast Tamer. Your mechanic's unlocks: **two transform when Plantera dies**, **the
> whole pack when the Moon Lord dies**. **Golden rule:** tame what's new at every stage; the old
> ones stay at their ceiling.

| Boss | Creatures | Whips | Armour | Accessories |
|---|---|---|---|---|
| **Queen Slime / The Twins** | Unicorn, Pigron, Basilisk, **Griffin** | Bloodfang + **Beastcaller** | **Wildstalker** | Fang → **Collar** + **Totem** |
| **The Destroyer / Skeletron Prime** | **Manticore** and **Phoenix** (they appear after the first mech) | **Feral Lash** + Beastcaller | Wildstalker → **Alphahide** | Collar + Totem |
| **Prototype-02** (the mod's boss) | Manticore, Phoenix | Feral + Beastcaller | Alphahide | Collar + Totem |
| **Plantera** 🔓 two transform | **Hydra** (the jungle's mini-boss) | **Savage** + **Wildmend** | Alphahide | **Wildheart Mantle** |
| **Golem** | Hydra | Savage + Wildmend | Alphahide → **Primeval** | Wildheart Mantle |
| **Duke Fishron / Empress of Light / Lunatic Cultist** | Hydra | Savage + Wildmend | Primeval | Wildheart Mantle |
| **Moon Lord** 🔓 the whole pack | → **Star Dragon** | **Alpha's Lash** + Wildmend | Primeval | Mantle + **Eternal Crown** → **Covenant of the Wild** |

**How to summon Prototype-02:** the **Awakened Soul Core** -- 6 Prototype Core (from Prototype-01) +
3 Souls of Might + 3 of Sight + 3 of Fright, at a Mythril/Orichalcum anvil.
