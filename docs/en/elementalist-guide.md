# Elementalist guide

A complete guide to playing the Elementalist from scratch, as if you were watching a video of how
it's played. Every number comes from the code as of this guide; if the balance is adjusted,
check them again.

> Status as of 2026-09-25: **the whole pass is in, IN PROGRESS until it's played.** The Ultimate on
> the skill key with a charge any spell fills, elements that really do something, the Elemental
> branch written to its keystone (CATACLYSM), the three-set armour ladder, the accessory family that
> fuses and the arsenal with its signatures are all in 0.6. The numbers are a first proposal: nobody
> has played them yet. **First thing to watch:** how heavy CATACLYSM hits.

---

## 1. What you are

The Elementalist is the Mage of **five elements, one at a time**: Fire, Ice, Lightning, Wind and
Earth. The active element reshapes **every** magic weapon you hold, and every spell charges that
element's big blow. Your identity is:
**pick the element → cast it with any magic weapon → the charge fills → unleash its ULTIMATE with
Q → switch element for whatever comes next.**

- **The active element** (§4) reshapes every magic weapon, vanilla or the mod's: Fire hits harder
  and burns, Ice truly slows and freezes, Lightning arcs to the next foe, Wind is cheaper, faster
  and pierces, Earth armours you and bursts rock around every hit.
- **The note key** (N by default, "Change Note / Element") cycles the five, with a short rest.
- **The charge** (0 to 100, §5): every spell that costs mana fills it, from any magic weapon, and
  raises that element's **mastery**.
- **Q, with a full charge, unleashes the ULTIMATE** of the active element (§5): real damage to
  everything around you, plus its element's own effect.
- On promotion you also get a flat **+15% magic damage** and **+20 maximum mana**.
- You'll see all of it: over your head there are **five gems** (the active one large and lit); above
  them the element and its mastery (`FIRE  Lv.3`), below them **the charge** in its colour and what
  the element is doing to your spells (`+12% MAGIC  BURNS`), and on top **ULTIMATE READY** or the
  **SURGE** with its time. When you unleash the Ultimate the screen washes in its colour, the camera
  shakes and its name appears with the mastery. In multiplayer the others see your Ultimates.

## 2. How you become an Elementalist

**Before hardmode you are NOT an Elementalist** — you're a base Mage. You become one by **killing
the Wall of Flesh**, and the subclass is decided by your **highest affinity** among the Mage's
(**Elemental**, Curse, Infinity, Shadow, Arcane).

- To come out an Elementalist, your **Elemental affinity** must be the highest.
- You raise it by spending passive points in the **Elemental branch** of the Mage tree.
- Before the Wall, talk to the **Eternal → "Read my soul"**: it tells you which subclass you're
  heading for.

> **All through pre-hardmode: raise the Elemental branch.** It's what guarantees you come out an
> Elementalist — and **it already works before the promotion**: the first five element nodes give
> magic damage (or defense) to any Mage, and the affinity gives **+0.18% magic damage per point**
> (up to +18%). What the promotion adds is the active element, the charge, the Ultimate and the
> other half of every node.

## 3. ⚙️ Required setup (don't skip it)

tModLoader **does not bind the keys automatically**. Go to `Esc → Controls` and check two:

- **"Class Skill"** — the Ultimate. If it's blank, bind a key (Q, for example). Without it, the
  Ultimate never fires and looks broken. *(It's everyone's #1 mistake.)*
- **"Change Note / Element"** — switches element (N by default). It's the same key the Virtuoso
  uses for its note.

The Ultimate had its own key (**Z**, "Elemental Ultimate") until 2026-09-24: it's gone. **It's
your Class Skill**, the same key every subclass uses.

The **P** key opens your menu (Soul / Stats / Passives / Codex in tabs).

## 4. The five elements — what the active one does (and the switch)

Once promoted, the active element applies to **everything** you cast with a magic weapon:

| Element | On you | On every hit | Its nodes |
|---|---|---|---|
| **Fire** | +12% magic damage | burns **4 s**; +15% damage to what is already burning | Ember Fury (burns 6 s), Pyromancer (+30% to burning foes) |
| **Ice** | — | Frostburn 3 s and **a chill that really slows** for 2 s (lesser foes move 40% less, bosses 15%); one hit in 8 **freezes** a lesser foe for 0.75 s | Deep Freeze (55% / 20%), Absolute Zero (freezes one hit in 4) |
| **Lightning** | projectiles 25% faster | half the hits **arc** half the damage to the nearest foe (16 tiles) | Chain Master (every hit), Tempest (two arcs) |
| **Wind** | −15% mana cost, +15% cast speed, projectiles 25% faster | **+1 pierce** | Gale Force (+2), Tempest Winds (projectiles 40% faster) |
| **Earth** | +12 defense and no knockback with a magic weapon in hand | a **rock burst**: half the hit to foes within 6 tiles | Tremor (7.5 tiles), Tectonic (almost 9) |

Bosses **never freeze**: a freeze on a boss is a deep chill.

**The switch:** it rests **0.75 s** (Elemental Flux −20 ticks, Grand Attunement −15, and the gear:
§10), never under 8 ticks. **From Plantera** the rest is halved; **from the Moon Lord** there is no
rest at all: you flow between the five.

**The SURGE** (with the **Momentum Shift** node): every element switch gives you **+15% magic
damage for 3 s** (with Grand Attunement: +25% for 5 s). The gear and the tiers make it longer
(§6, §10).

## 5. The Q key — the charge, the mastery and the ULTIMATE

**The charge** (0 to 100):

| What | How much |
|---|---|
| Every spell that costs mana (any magic weapon) | **2 + 0.1 per point of mana**: 2.6 with the Ember Spark (6 mana), 3 with a 10-mana bolt, 3.6 with the Heart of Gaia (16) |
| Primordial Tide / Attuner set / the accessory family | every spell charges **25% / 25% / 10%** more |
| Attuner set | also **+1 a second** on its own |
| After an Ultimate | back to 0 (the Quintessence set leaves 20) |
| On death | it empties |

Casting without pause, 8 to 15 seconds fill it depending on the staff. Weapons that spend no mana
(the curse weapons spend Energy) **don't charge it**.

**The mastery:** every spell cast in an element counts for **that** element: a level every 50
casts, up to **10**. Every level past the first gives **+10%** to that element's Ultimate.

**The ULTIMATE** (Q with a full charge) strikes **every foe around you** for
**200 × mastery × tier** (level 1: 200; mastery 10: 380; ×1.5 from Plantera and ×2 from the Moon
Lord: §6), in a ring of **20 tiles** (26 and 32 with the tiers). The ring reaches its exact edge:
**you see the reach**. The key **rests 2 s** and the charge is spent. And every element does its
own thing:

| Element | Ultimate | What it does besides | Its mastery (ring 3) |
|---|---|---|---|
| Fire | **INFERNO** | everything it reaches burns with **Hellfire for 10 s** | Pyromancer: hits 30% harder |
| Ice | **BLIZZARD** | **Frostbite 8 s**; lesser foes **frozen for 2 s**, bosses chilled deep for 5 s | Absolute Zero: twice as long |
| Lightning | **THUNDERSTORM** | only the **5 nearest**, at **160%**: the single-target one | Tempest: strikes 3 more (8) |
| Wind | **CYCLONE** | at 80%; lesser foes are **blasted away** and confused for 4 s; you get Swiftness for 5 s | Tempest Winds: reaches 25% further |
| Earth | **EARTHQUAKE** | at **120%**, and **Ichor for 10 s** (it breaks their armour) | Tectonic: hits 30% harder |

It always tells you what's going on:
- `CHARGE 64/100` → not enough charge
- `ON COOLDOWN` → the key is resting
- `INFERNO` (or whichever) → unleashed!

Its damage is **fixed**: your magic damage bonuses and Power don't raise it; the mastery, the tier,
the nodes and the gear do (the Quintessence set +25%, the Primordial Covenant +25%).

**CATACLYSM** (the keystone, §7): your Ultimate **unleashes all five at once**, each at **its own
mastery** and **40%** of its weight — every burn, freeze, arc, gale and quake. The five rings go out
one after another, with the word CATACLYSM.

## 6. The 3 tiers of your mechanic (they grow with the world)

| Tier | Unlocked by | Ultimate damage | Reach | Element switch | Surge |
|---|---|---|---|---|---|
| **Awakened** | Wall of Flesh | ×1 | ×1 (20 tiles) | 0.75 s | — |
| **Deepened** | Plantera | **×1.5** | **×1.3** | **halved** (and 15 ticks off) | **+1 s** |
| **Perfected** | Moon Lord | **×2** | **×1.6** | **no rest** | **+2 s** |

> 🔔 **How you find out:** when Plantera dies (and later the Moon Lord), about two seconds later the
> Awakening ceremony plays again under the banner **YOUR MECHANIC DEEPENS**, with the line saying
> what the Ultimate gained; the chat repeats it. It shows once per character and per tier.

## 7. The passive tree (Elemental branch)

The branch is a **fan**: Elemental Flux opens it, and from it come **five chains of three**, one per
element, side by side (each node needs only the one below it in **its** element). **Momentum Shift**
joins them needing **any one mastery**: finish one element and go on. Every node gives its plain
Mage share; the element and Ultimate part is the promoted Elementalist's.

| Node | Cost | What it does |
|---|---|---|
| Elemental Flux | 2 | hardmode: you switch element 20 ticks faster |
| Kindling (Fire) | 1 | +6% magic damage |
| Frost Touch (Ice) | 1 | +6% magic damage |
| Static Charge (Lightning) | 1 | +6% magic damage |
| Zephyr (Wind) | 1 | +5% magic damage · −5% mana cost |
| Stone Skin (Earth) | 1 | +5 defense |
| Ember Fury | 2 | +8% magic damage · Fire burns 6 s, not 4 |
| Deep Freeze | 2 | +10% magic crit · Ice's chill slows harder (55% / 20%) |
| Chain Master | 2 | +8% magic damage · Lightning arcs on every hit |
| Gale Force | 2 | −10% mana cost · Wind gives +2 pierce |
| Tremor | 2 | +8% magic damage · Earth's burst reaches 7.5 tiles |
| **Pyromancer** | 3 | +10% magic damage · +30% to burning foes · **the INFERNO hits 30% harder** |
| **Absolute Zero** | 3 | +8% magic damage · Ice freezes one hit in 4 · **the BLIZZARD freezes twice as long** |
| **Tempest** | 3 | +8% magic damage, +8% crit · two arcs · **the THUNDERSTORM strikes 3 more foes** |
| **Tempest Winds** | 3 | +12% magic damage · projectiles 40% faster · **the CYCLONE reaches 25% further** |
| **Tectonic** | 3 | +8 defense, +10% magic damage · the burst at almost 9 tiles · **the EARTHQUAKE hits 30% harder** |
| Momentum Shift | 3 | every element switch gives the SURGE: +15% magic damage for 3 s |
| Grand Attunement | 4 | you switch 15 ticks faster; the Surge gives +25% for 5 s |
| **Primordial Tide** | 5 | +8% magic damage · **every spell charges the Ultimate 25% more** |
| **Cataclysm** (keystone) | 6 | your Ultimate unleashes **all five elements at once**, each at its own mastery and 40% |

The whole branch costs **50 points**; the shortest path to CATACLYSM (Flux, one chain, Momentum,
Grand, Primordial and the keystone) costs **26**.

**Suggested order:** Flux and the first five element nodes before the Wall (damage and defense for
any Mage), then **the chain of the element you use most** up to its mastery (its Ultimate grows with
it), **Momentum Shift** and **Grand Attunement** (the Surge), **Primordial Tide** (more Ultimates)
and the keystone last; then the other chains. (The old keystone was "+25% magic damage, +25% mana
cost" for any Mage; if you bought it in the old tree, loading the save refunds its 5 points — and
the one of the filler node "Elemental Adept" — and you buy it again at the summit.)

## 8. Stats — what to raise

**Elemental affinity first** (it decides the subclass and gives magic damage). Then **Power**
(+0.25% damage of everything per point: it multiplies your spells, though **not the Ultimate**,
which has fixed damage), **Focus** (+3 mana per point and +1 regeneration every two: more mana is
more spells in a row, and every spell is charge), **Precision** (+0.1% crit per point) and
**Vitality** (+3 life and +0.05% damage reduction per point).

## 9. Weapons by stage — the elemental arsenal

Fifteen staves, one per stage, plus the promotion reward. **Any Mage** can use them. Each prints
on its tooltip **its ELEMENT** — what every hit does, for anyone: Fire burns, Ice puts Frostburn on
for 2 s and chills, Lightning arcs a third of the hit, Wind pierces one more, Earth bursts a quarter
of the hit within 3 tiles — and, the hardmode ones, **its SIGNATURE**. If you're an Elementalist,
your active element comes on top.

| Stage | Staff (how to get it) | Damage · mana · rhythm | Element | Signature |
|---|---|---|---|---|
| Start | **Ember Spark** (15 torches + 10 wood, work bench) | 18 · 6 · 24 t | Fire | — |
| Ice | **Boreal Staff** (in half the ice chests) | 25 · 6 · 26 t | Ice | — |
| King Slime | **Spark Rod** (1 in 2 King Slimes) | 29 · 7 · 18 t | Lightning | — (a very fast bolt) |
| Clouds | **Gale Scepter** (25 clouds + 10 wood, anvil) | 34 · 7 · 22 t | Wind | — |
| Granite | **Granite Core** (1 in 12 granite elementals / golems) | 40 · 8 · 30 t | Earth | — |
| Underworld | **Magma Tome** (15 hellstone + 10 obsidian, anvil) | 47 · 9 · 28 t | Fire | **Hellfire**: its fire is Hellfire |
| Skeletron | **Elemental Sage Scepter** (1 in 2 Skeletrons) | 56 · 10 · 24 t | the five, in turn | — |
| Promotion | **Elemental Apprentice Staff** (the Wall's reward) | 34 · 5 · 20 t | your active element | — (its fire, ice and lightning grow with the mastery) |
| First bars | **Phoenix Staff** (12 mythril / orichalcum + 10 hellstone) | 72 · 10 · 22 t | Fire | **Phoenix**: bursts into flame, a third of the hit to everything within 5 tiles |
| Adamantite | **Glacial Scepter** (12 adamantite / titanium + 25 ice blocks) | 80 · 11 · 24 t | Ice | **Glacier**: a great crystal; one hit in 5 freezes a lesser foe for 1.5 s |
| Adamantite | **Storm Orb** (12 adamantite / titanium + 8 souls of light) | 88 · 11 · 16 t | Lightning | **Ricochet**: leaps to the next foe, twice |
| Pirates | **Hurricane Staff** (1 in 3 Pirate Captains / Flying Dutchmen) | 96 · 12 · 20 t | Wind | **Squall**: pierces five foes and hurls them away |
| Golem | **Seismic Scepter** (1 in 2 Golems) | 104 · 12 · 28 t | Earth | **Aftershock**: the rock burst twice as wide (6 tiles), for half the hit |
| The five | **Grimoire of the Five Elements** (the five hardmode staves, mythril anvil) | 118 · 14 · 22 t | the five | **Fivefold**: every fifth cast looses all five elements at once, at 40% |
| Nebula Pillar | **Cataclysm Staff** (1 in 2 Nebula Pillars) | 135 · 14 · 20 t | the five | **Attuned**: every bolt carries the signature of its element's hardmode staff |
| Moon Lord | **Heart of Gaia** (the Grimoire + 15 luminite + 8 nebula fragments, Ancient Manipulator) | 155 · 16 · 18 t | the five | **Worldheart**: attuned, and fivefold with each one's signature |

Times are ticks per cast (60 = 1 s). **The staves of the five** fire your active element if you're
an Elementalist, and each of the five in turn for anyone else.

> **Which weapon works against which boss, the Codex tells you:** in each boss's **BY RARITY** tab,
> the **TIME** column is how long the weapon in your hand would take to kill it.

## 10. Armour and accessories

- **Pre-HM:** the mod's Mage set is **Emberweave** (−14% mana cost and a lot of regeneration), or
  vanilla mage gear (Jungle, Meteor).
- **Hardmode — the Elementalist's ladder (three sets):** each one reaches **a different part of the
  loop**, and the set bonus only works if you're an Elementalist (the pieces give Mage power to
  anyone).
  1. **Attuner** (10/14/12 Adamantite or Titanium + 6/8/6 Souls of Light; 27 def, pink rarity) —
     *the charge*: every spell charges the Ultimate **25% more** and the charge rises **1 a second**
     on its own. An ivory **turban** with a sky stone at the brow and a feather, over an ochre robe.
     From the moment you enter Hardmode.
  2. **Prismatic** (12/18/14 hallowed bars + 8/10/8 Souls of Light; 33 def, light purple rarity) —
     *the flow*: you switch element **20 ticks faster** and every Surge lasts **3 s longer**. The
     wide, pale hood. After a mechanical boss.
  3. **Quintessence** (8/12/10 spectre bars + 8/12/10 Nullsteel + 6/8/6 Souls of Sight; 43 def, cyan
     rarity) — *the Ultimate*: it hits **25% harder**, reaches **15% further** and **leaves 20
     charge behind**. A **gold crown with five crystals**, one per element, over a sapphire robe and
     a gold cape. The definitive set before the Moon Lord.
- **Accessories — the element family (it fuses into one):**

  ```
  Attunement Charm ─┬─ Elemental Prism ──────┐
                    └─ Primal Convergence ───┴─ Elemental Nexus ─┐
  Eternal Grimoire ──────────────────────────────────────────────┴─ Primordial Covenant
  ```

  - **Attunement Charm** (Band of Starpower — or a Panic Necklace in a Crimson world — + 10 fallen
    stars, anvil): **+5% magic damage** for any Mage; once promoted, you switch 10 ticks faster and
    every spell charges 10% more. **It works pre-HM.**
  - **Elemental Prism** (Charm + Sorcerer Emblem + 10 Souls of Light) — *the flow*: the Charm's
    share, +9% magic in all and an **almost instant** switch (25 ticks off in all).
  - **Primal Convergence** (Charm + Mana Flower + 10 Souls of Sight) — *the Surge*: the Charm's
    share, +12% magic in all, +40 mana and **every Surge 4 s longer**.
  - **Elemental Nexus** (Prism + Convergence + 10 ectoplasm; post-Plantera): **both on one slot**
    (the Charm counted once) and its own: **the Ultimate reaches 20% further**.
  - **Eternal Grimoire** (the Mage capstone, post-Moon Lord): +14% magic, +60 mana, and it serves
    the Mage's four mechanics — for you, a faster switch and 2 s more Surge.
  - **Primordial Covenant** (Nexus + Eternal Grimoire + 8 luminite bars, Ancient Manipulator): **the
    whole family and the capstone on one finger** — +30% magic, +100 mana, everything above, the
    Grimoire's gifts to the other Mages, and its own: **the Ultimate hits 25% harder**. It can't be
    worn beside the other two covenants (Boundless Covenant, Covenant of Ruin): all three carry the
    Grimoire.
  - **Rule:** a combined piece **can't be equipped next to the pieces it absorbed**.
- **Vanilla that counts:** all magic and "all" damage (Sorcerer / Celestial Emblem, Avenger /
  Destroyer Emblem, Magic Power potions), magic crit, and **mana** (Mana Flower, Magic / Celestial
  Cuffs, Mana Regeneration potions): more mana is more spells, and every spell is charge.

## 11. 🔁 The combat loop

**The rhythm:** pick the element for what's in front of you → cast → the charge fills → **Q when
there's something to hit** → switch element for what's next (with Momentum Shift, every switch is
a Surge).

**Which element, when:**
- **Fire** for single-target damage (+12% and +15% to burning foes); its INFERNO burns a crowd.
- **Ice** to control: it slows everything you hit and freezes lesser foes; its BLIZZARD freezes a
  room.
- **Lightning** against groups (the arcs) — and its THUNDERSTORM is **the boss Ultimate**: the five
  nearest at 160%.
- **Wind** for the economy (cheap mana, fast casting) and lines (it pierces); its CYCLONE is your
  **escape**: it throws them off, confuses them and speeds you up.
- **Earth** to hold on (+12 defense, no knockback) and against hordes (the burst); its EARTHQUAKE
  breaks their armour (Ichor) before the damage window.

**Against a boss:** cast in Fire or Lightning; with a full charge, switch to **Lightning** and
unleash the THUNDERSTORM (or to **Earth** for the Ichor). **From Plantera** the Ultimate hits ×1.5
and the switch costs half; **from the Moon Lord** ×2 and you switch with no rest. With
**CATACLYSM** the element no longer matters for the Ultimate: all five come out — switch only for
what the element does to your spells.

**Against hordes:** Ice or Earth to cast, and the Ultimate at 20-32 tiles clears the room.

**When NOT to unleash it:** with the boss invulnerable or outside the ring (the charge is spent all
the same).

> 📋 **When the boss dies**, the damage meter grows with the **YOUR FIGHT** card: hits taken,
> damage taken and deaths.

## 12. Common mistakes

- ❌ **Q does nothing** → the key isn't bound (§3), or you lack charge (`CHARGE 64/100`), or it's
  resting (`ON COOLDOWN`).
- ❌ **I'm looking for Z** → it's gone: the Ultimate is your Class Skill.
- ❌ **The element doesn't change** → the "Change Note / Element" key isn't bound, or it's resting
  (you hear a click).
- ❌ **The charge doesn't rise** → only spells that **cost mana** fill it; the curse weapons spend
  Energy and don't charge.
- ❌ **My mastery won't pass Lv.1** → it counts casts **in the active element**: switch element to
  raise the others.
- ❌ **I raise Power for the Ultimate** → its damage is fixed: Power raises your spells, not the
  Ultimate.
- ❌ **Ice doesn't freeze the boss** → bosses never freeze: they chill (15%, 20% with Deep Freeze).
- ❌ **I died with a full charge** → on death the charge empties. Unleash it first.

---

## 13. Progression by boss — PRE-HARDMODE

> ⚠️ **Before the Wall you are NOT an Elementalist yet** — you're a base Mage. You have no active
> element, charge or Ultimate. But **the elemental staves are already yours** (each with its
> element) and **so is the Elemental branch**: its first nodes are magic damage and defense for any
> Mage. Your only pre-HM goal: **raise Elemental affinity** to come out an Elementalist.

| Boss | Weapon | Armour | Accessories |
|---|---|---|---|
| **King Slime** | **Ember Spark** (torches + wood) or the Eternal's Apprentice Wand | Vanilla / the mod's ore | Hermes Boots, Cloud in a Bottle |
| **Eye of Cthulhu** | Ember Spark → **Spark Rod** (King Slime) or **Gale Scepter** (clouds) | Vanilla | Band of Starpower / Panic Necklace → **Attunement Charm** (+ 10 stars) |
| **Eater / Brain** | Spark Rod / Gale Scepter; **Boreal Staff** if you open ice chests | Vanilla / Jungle | Attunement Charm |
| **Queen Bee** | Gale Scepter (it pierces her bees); **Granite Core** if you go down to the granite | **Emberweave** (for the mana) | Attunement Charm, Mana Flower |
| **Skeletron** | **Magma Tome** (hellstone + obsidian) | Emberweave | Attunement Charm, Obsidian Skull |
| **Deerclops** | Magma Tome / **Elemental Sage Scepter** (Skeletron, 1 in 2) | Emberweave | Attunement Charm |
| **Prototype-01** (the mod's boss) | Elemental Sage Scepter | Emberweave | Attunement Charm, Mana Flower, boots + balloon |
| **Wall of Flesh** | Elemental Sage Scepter (the five in turn) or Magma Tome | Emberweave | Attunement Charm, Magic Power potions |

**How to summon Prototype-01:** the **Corrupted Soul Core** — buy it from the Eternal for 3 gold as
soon as you carry a class Soul, or craft it at an anvil from 2 Ancient Battery + 6 Energy Crystal +
10 Damaged Circuit. It's the close of pre-hardmode.

> ✨ **When you kill the Wall you become an Elementalist** and receive the **Elemental Apprentice
> Staff (34 / 20 t, 5 mana)**, which fires your active element. Here the active element, the charge,
> the Ultimate and the other half of the nodes begin.

---

## 14. Progression by boss — HARDMODE

> Now you ARE an Elementalist: you have the active element, the charge and the Ultimate. Your
> mechanic's unlocks: **Deepened when Plantera dies** (Ultimate ×1.5, more reach, the switch halved),
> **Perfected when the Moon Lord dies** (×2, no rest). **Golden rule:** cast in the element the
> fight asks for, and unleash the Ultimate of the one that ends it.

| Boss | Weapon | Armour | Key accessories |
|---|---|---|---|
| **Queen Slime** | Elemental Apprentice Staff → **Phoenix Staff** (mythril + hellstone) | **Attuner** (Adamantite / Titanium + souls of light): the Ultimate comes sooner | Attunement Charm → **Elemental Prism** (Charm + Sorcerer Emblem) |
| **The Twins** | Phoenix Staff: it bursts between the two | Attuner | Elemental Prism |
| **The Destroyer** | **Storm Orb** (adamantite + souls of light): it leaps between its segments; the Ultimate reaches them all | Attuner | Elemental Prism |
| **Skeletron Prime** | **Glacial Scepter** (adamantite + ice): it freezes what it throws | Attuner → **Prismatic** (hallowed + souls of light) | Prism, **Primal Convergence** (Charm + Mana Flower) |
| **Prototype-02** (the mod's boss) | Storm Orb / Glacial Scepter | Prismatic | Prism / Convergence |
| **Plantera** 🔓 Deepened | Storm Orb / Phoenix Staff: her hooks and tentacles | Prismatic | With ectoplasm, **Elemental Nexus** (Prism + Convergence): both on one slot and the Ultimate further |
| **Golem** | Glacial / Storm → after it, **Seismic Scepter** (1 in 2) | Prismatic → **Quintessence** (spectre + Nullsteel + souls of sight): the strongest Ultimate | Elemental Nexus |
| **Duke Fishron** | Seismic Scepter / **Hurricane Staff** (pirates) | Quintessence | Nexus. THUNDERSTORM against him; CYCLONE for his Sharkrons |
| **Empress of Light** | **Grimoire of the Five Elements** (the five hardmode staves) | Quintessence | Nexus, Celestial Emblem |
| **Lunatic Cultist** | Grimoire of the Five Elements | Quintessence | Nexus |
| **Pillars** | Grimoire → **Cataclysm Staff** (Nebula Pillar, 1 in 2) | Quintessence | Nexus |
| **Moon Lord** 🔓 Perfected | Cataclysm Staff → after it, **Heart of Gaia** | Quintessence | **Eternal Grimoire** → with the Nexus and 8 luminite bars, **Primordial Covenant**: the whole family on one slot |

**How to summon Prototype-02:** the **Awakened Soul Core** — 6 Prototype Core (from Prototype-01) +
3 Souls of Might + 3 of Sight + 3 of Fright, at a Mythril/Orichalcum anvil. After the three
mechanical bosses.

> ✨ **Against multi-part bosses (Twins, Destroyer, Moon Lord):** the Ultimate strikes every part
> inside the ring at once; the THUNDERSTORM picks the five nearest.
