# Cursed Mage guide

A complete guide to playing the Cursed Mage from scratch, as if you were watching a video of how
it's played. Every number comes from the code as of this guide; if the balance is adjusted,
check them again.

> Status as of 2026-10-01: **finished subclass** (the fifth, and the Mage's second) in 0.7. The
> owner reworked it idea by idea and calls it ready; the Burst was balanced in simulated fights. If
> something feels off when you play it, say so in #bug-reports and it gets fixed.
>
> 0.6 brought the whole pass: Corruption with its Burst on the skill key and the Collapse that
> drains, the Curse branch written to its keystone (PACT OF RUIN), the three-set armour ladder, the
> accessory family that fuses and the arsenal that prints its price. 0.7 reworked it:
>
> 2026-09-30: **Dark Ritual, the Curse branch's first node, unlocks Cursed Energy**, and the Energy
> **is your mana**: the mana display turns into **purple drops** instead of stars (§1).
>
> The same day, more of the owner's ideas: Energy **comes from Corruption alone** (at 0 nothing
> comes back); **weapons only spend Energy**; Corruption **comes from the curse accessories and
> sets you wear**, and every curse accessory brings **its curse**; the **Burst spends all of it** and
> it comes back on its own in 10 s; and **only curse weapons cast with the Energy**: the mod's 13 and
> 14 cursed-looking vanilla ones (§9). And the path finally has **pre-hardmode armour**: the
> **Ritualist** set (§10), +2 Energy a second and Shadowflame on your curses. And **every curse
> weapon has its own signature and its own bolt** (§9), with the numbers checked against the other
> weapons: none goes past the vanilla weapon of its stage.
>
> 2026-10-01: **the Burst is no longer an explosion.** You spend your Corruption and for 8 s your
> spells hit **+0.5% harder per point spent**, while the curse **eats your life** (§5).

---

## 1. What you are

The Cursed Mage is the Mage whose **power and poison are the same thing**. You put on cursed
things, and each one corrupts you: Corruption makes you hit harder, cast faster and make Energy,
and at the same time it takes away defense, life and staying power, and every cursed thing also
charges its own curse. Your identity is: **load yourself with curses → hit harder the more
corrupted you are → unleash it all with the CURSED BURST, hitting far harder for a few seconds and
paying with your life → wait for it to come back.**

- **Cursed Energy is unlocked by Dark Ritual**, the Curse branch's first node: **your mana turns
  into it**. The mana display becomes **purple drops** instead of stars (in all three styles:
  Classic, Fancy and Bars), and you see it happen: **CURSED ENERGY** over you.
  - It's the same pool: its max is your **max mana** (Mana Crystals, Focus and mana gear raise it)
    and **mana potions refill it**.
  - **It doesn't regenerate like mana**: normal regeneration (and the Band, the potion and the
    Arcane Crystal that raise it) never touches it. It comes back at its own pace: **3 per
    second** before the promotion (5 with the Ritualist set), and once promoted **from your
    Corruption alone**: the more you have, the more it makes, and **at 0 it makes nothing** (§4).
    The refunds come on top.
  - **Curse weapons only cast with it**: without Dark Ritual they don't fire, and their tooltip
    tells you why. A Mage promoted to another subclass (Infinity, Elementalist…) keeps its normal
    mana and can't use them.
  - **Only curse weapons use it**: the mod's 13 and 14 cursed-looking vanilla ones (§9). Every
    other magic weapon (Water Bolt, Space Gun, other subclasses') doesn't cast with Cursed Energy,
    and its tooltip says so. **No weapon builds Corruption**, not even the curse ones.
- **Corruption** goes from 0 to 200, only exists once you're promoted, and **comes from the curse
  accessories and sets you wear** (§4, §10). Every point is magic damage, cast speed and Energy
  regen; every point costs defense, max life and damage taken. **Every curse accessory also brings
  its curse**: a drawback of its own. **Past 175, the Collapse drains your life** (§5).
- **The Q key, from 25 Corruption, unleashes the CURSED BURST** (§5): **you spend all your
  Corruption** and for 8 s your spells hit **+0.5% harder per point spent** (+50% at 100, +100% at
  200), while **the curse eats 1 life per second for every 20 points** (never below 1). The
  Corruption comes back on its own to what you wear in 10 s, and it gives you Energy back.
- On promotion you also get a flat **+20% magic damage** and **−20 max life**.
- You'll see all of it: over your head there's **a corked flask that fills**: your Corruption in
  bright purple and, after a Burst, in dim purple what is still coming back (`CORRUPTION 40/95`),
  and **the Collapse line marked on the glass**; past the line it all turns red and pulses. Beside it, a small vial with your
  Energy (the same as the purple drops of the mana display); above it **BURST READY**,
  `BURST IN 4.2 s`, **COLLAPSE** or, with the Burst running, **UNLEASHED 6.0 s**; below it what
  it's doing to you (`+25% MAGIC  -5 DEF  -20 LIFE`; with the Burst, `+100% MAGIC  -10 LIFE A
  SECOND`), or `NO CORRUPTION, NO ENERGY` at 0. On your body: a shadow and shadowflame from the
  halfway mark, blood in the Collapse, and with the Burst afterimages, a pulsing outline and
  shadowflame rising off you. In multiplayer, others see your Burst.

## 2. How you become a Cursed Mage

**Before hardmode you are NOT a Cursed Mage** — you're a base Mage. You become one by **killing
the Wall of Flesh at level 20**, and the subclass is decided by your **highest affinity** among the Mage's
(Elemental, **Curse**, Infinity, Shadow, Arcane).

- To come out a Cursed Mage, your **Curse affinity** must be the highest.
- You raise it by spending passive points in the **Curse branch** of the Mage's tree.
- Before the Wall, talk to the **Eternal → "Read my soul"**: it tells you which subclass you're
  heading for.

> **Throughout pre-hardmode: level the Curse branch.** It's what guarantees you come out a Cursed
> Mage — and **it already works before the promotion**: its first node, **Dark Ritual, turns your
> mana into Cursed Energy** (without it, curse weapons don't cast), its first nodes give magic
> damage, penetration and crit to any Mage, and the affinity gives **+0.18% magic damage per
> point** (up to +18%). What the promotion adds is Corruption (and with it your curse
> accessories, which do nothing before the Wall), the Burst and the other half of every node.

## 3. ⚙️ Required setup (don't skip it)

tModLoader **doesn't bind the skill key automatically**. Go to
`Esc → Controls → "Class Skill"`. If it's blank, bind a key. Without this, the Burst never fires
and it looks broken. *(It's everyone's #1 mistake.)*

The Burst had a key of its own (**V**, "Cursed Burst") until 2026-09-24: it's gone. **It's your
Class Skill**, the same key every subclass uses.

The **P** key opens your menu (Soul / Stats / Passives / Codex in tabs).

## 4. Corruption — where it comes from and what it does

A scale from **0 to 200**. **Only what you wear gives it** (since 2026-09-30; every spell raised it
before):

| What | How much |
|---|---|
| What you wear (curse accessories and sets) | the sum of it all, **up to 200**: that is your Corruption |
| Weapons (curse ones or not) | **nothing**: they only spend Energy |
| The Cursed Burst | **spends all of it**; it comes back on its own to what you wear in **10 s** (Hexbinder +20%, Hex Weaver +25%, Lingering Hex +50% faster) |
| On death or entering the world | you start at 0 and it comes back to what you wear in 10 s |

The more curse gear, the more power and the more risk: with enough you cross the Collapse line
(175) and it drains you until you unleash the Burst (§5).

**What it gives you, per point:** +0.25% magic damage (Cursed Blood: +0.375%), +0.1% cast speed
(Doom Bringer: +0.15%), and **faster Energy**:

| Corruption | 0 | 1-25 | 26-50 | 51-75 | 76-100 | 101-150 | 151+ |
|---|---|---|---|---|---|---|---|
| Energy per second | **0** | 1 | 2 | 4 | 6 | 8 | 12 |

(plus Dark Ritual +1, Unholy Vigor +2, Hexbinder +1 and every milestone +1, **as long as you have
Corruption**). **Energy doesn't make itself: at 0 Corruption nothing comes back, not even the
bonuses.** With your curse gear on you always have Corruption, except right after a Burst, while it
comes back. Before the promotion (from Dark Ritual on), with no Corruption yet, it comes back at a
flat **3 per second** (5 with the Ritualist set). Mana's normal regeneration never touches it; mana
potions do refill it.

**What it costs you, per point:** −1 defense every 20 (Withering Curse: half), −1 max life every 5
(Soul Rot: every 8), and 0.15% more damage taken (Profane Ward: half). At 100 Corruption: **+25%
magic, +10% speed, −5 defense, −20 life, +15% damage taken.**

## 5. The Q key — the Cursed Burst (and the Collapse)

**CURSED BURST** (Q with 25 Corruption or more): **you unleash the curse through yourself** (since
2026-10-01; it used to be an explosion around you).

- **You spend all your Corruption**, your gear's included (Residual Malice keeps a quarter), and
  for **8 s** your spells hit **+0.5% harder per point spent**: at 100, **+50%**; at 200,
  **+100%**. ×1.5 from Plantera and ×2 from the Moon Lord (§6).
- **The price:** while it lasts, the curse **eats 1 life per second for every 20 points spent**
  (at 200: 10 per second; **Profane Ward halves it**), through defense. **It never takes you below
  1**: it leaves you on the edge, it doesn't kill you. And while it lasts, **the Energy comes back as
  if you still carried the Corruption you spent**: the power comes with something to cast it with.
- The Corruption **comes back on its own to what you wear in 10 s** (it starts coming back as soon
  as you spend it), and it **gives you 40 Energy back** (Malediction: 70; +20 with Sovereign of
  Ruin, +20 with Ruinsworn).
- The key **rests while the power runs and 10 s more** once it fades (7 s from Plantera, 5 s from
  the Moon Lord; Dark Reprieve −2 s).
- What makes it stronger **adds up**, it doesn't multiply: Blight +25%, Cataclysmic Pact +10%,
  Ruinsworn +15%, the Necronomicon in hand +15% and PACT OF RUIN +15% if you unleash it from over
  the Collapse line. Widening Doom makes it last 2 s longer and Ruinsworn 15%. Power and your other
  magic damage bonuses add up the same way.
- You see it: **afterimages and a pulsing outline** on your body, shadowflame rising off you and
  blood falling: the curse taking its due.

It always tells you what's happening:
- `CORRUPTION 12/25` → you're short on Corruption
- `ON COOLDOWN` → the key is resting
- `ALREADY UNLEASHED` → the power is already running
- `UNLEASHED +100%` → unleashed!, with the power you bought; `THE CURSE RECEDES` when it ends

**THE COLLAPSE:** from **175** Corruption (190 with Malediction; Blightweave raises it 10) the
curse **drains 24 life per second**, through any defense and with no invincibility frames, **only
while the key is ready**: neither during the Burst's power nor while it rests afterwards (with no
valve to open, it killed you between Bursts). The Burst brings you down, since it spends all the
Corruption. If you die like that, the message says so; on respawn you start at 0.

## 6. The 3 tiers of your mechanic (they grow with the world)

| Tier | Unlocked by | Burst power | Per point spent | Q rest (after the power) |
|---|---|---|---|---|
| **Awakened** | Wall of Flesh | ×1 | +0.5% | 10 s |
| **Deepened** | Plantera | **×1.5** | **+0.75%** | **7 s** |
| **Perfected** | Moon Lord | **×2** | **+1%** | **5 s** |

At Perfected, unleashing 200 Corruption gives you **+200% magic damage** for 8 s, and eats 10
life a second (5 with Profane Ward).

> 🔔 **How you find out:** when Plantera dies (and later the Moon Lord), about two seconds later
> the Awakening ceremony plays again with the banner **YOUR MECHANIC DEEPENS** and a line with
> what the Burst gained; the chat repeats it. It shows only once per character and per tier.

## 7. The passive tree (Curse branch)

Nineteen hand-written nodes and the keystone. They all give their plain Mage share; from Cursed
Blood on, each one **also** gives a turn of the loop to the promoted Cursed Mage.

| Node | Cost | What it does |
|---|---|---|
| Dark Ritual | 1 | **Your mana turns into Cursed Energy** (purple drops; without it no curse casts) · +3% magic damage · +1 Energy per second |
| Forbidden Hex | 1 | +4 magic armor penetration |
| Cursed Blood | 2 | +15% magic damage · each point of Corruption gives half again the damage |
| Withering Curse | 2 | +5 penetration · Corruption takes half the defense |
| Doom Bringer | 3 | +12% magic damage · each point gives half again the speed |
| Soul Rot | 3 | +5 penetration · Corruption takes 1 life every 8 points, not every 5 |
| Blight | 3 | +8% magic damage · the Burst's power, 25% stronger |
| Malediction | 4 | +8% magic crit · the Burst gives back 70 (not 40) and the Collapse starts at 190 |
| **Hex Weaver** | 4 | +3% magic damage · after a Burst your Corruption comes back 25% faster |
| **Lingering Hex** | 4 | +4 penetration · after a Burst your Corruption comes back 50% faster |
| **Unholy Vigor** | 5 | +20 max life · +2 Energy per second |
| **Black Sacrament** | 5 | +8% magic damage · from 100 Corruption, +10% magic damage |
| **Grave Tithe** | 5 | +4% magic crit · every magic kill gives back 6 Energy |
| **Cataclysmic Pact** | 6 | +5 penetration · the Burst's power, 10% stronger |
| **Widening Doom** | 6 | +5% magic damage · the Burst's power lasts 2 s longer |
| **Profane Ward** | 6 | +4 defense · the extra damage Corruption makes you take is halved, and so is the life the Burst's power eats |
| **Dark Reprieve** | 7 | +20 max life · the Burst rests 2 s less |
| **Residual Malice** | 7 | +5% magic damage · a quarter of your Corruption survives the Burst |
| **Sovereign of Ruin** | 7 | +4% magic crit · while the Burst's power runs your magic inflicts Cursed Inferno, and it gives back 20 more Energy |
| **Pact of Ruin** (keystone) | 8 | Over the Collapse line your spells hit **30%** harder, and a Burst unleashed from there is **15% stronger** |

The first eight cost 19 points; the eleven new ones 62 and the keystone 8: **89 in total**.

**Suggested order:** **Dark Ritual first** (without it you have no Energy), the first eight before
the Wall (damage and penetration for any Mage), then
**Hex Weaver** and **Unholy Vigor** as soon as you promote (a fast comeback and having Energy is
everything at first), **Black Sacrament** (from 100 you're already paid), **Cataclysmic Pact**,
**Widening Doom** and **Dark Reprieve** when the Burst becomes your big moment (Plantera), **Profane
Ward** if you spend a lot of time up top, and the keystone last. **Pact of Ruin has no fixed
price**: the price is the Collapse itself. (The old one was "+30% magic damage, −40 life" for any
Mage; if you bought it in the old tree, loading the save gives its 5 points back and you buy it
again at the summit.)

## 8. Stats — what to raise

**Curse affinity first** (it decides the subclass and gives magic damage). Then **Power** (+0.25%
all damage per point, which adds up with the Burst's power)
and **Vitality** (+3 life and +0.05% damage reduction per point): Corruption eats your life and
the Collapse drains it. **Precision** helps too (+0.1% crit per point). **Focus** gives +3 max mana
per point, and your mana is your Energy: it raises your max Energy (its mana regen does nothing
for you).

## 9. Weapons by stage — the cursed arsenal

Curse weapons spend **Cursed Energy** (your mana from Dark Ritual on; without it they do not cast):
each one says on its tooltip what a cast costs you. **None builds Corruption**: what you wear does
that. And **14 cursed-looking vanilla weapons** are yours too (the second table): with your mana
turned, they are the only magic weapons that cast besides the mod's.

(The numbers, the recipes and what each one does come out of the game, as of 0.12. **Left** and
**right** are the clicks; **hold** is keeping the button down.)

| When | Weapon | Damage | What it does | How to get it |
|---|---|---|---|---|
| From the start | **Initiate's Grimoire** | 10 · 3 Energy | **Left:** Nails that stay in the foe and hex it, up to 5. **Right:** A hammer sinks them all | 15 Wood + 10 Cobweb |
| The evil biome, the jungle, the Underworld | **Eclipse Staff** | 8 · 2 Energy | **Left:** A black sun over you throws rays and grows with each. **Right:** The sun falls where you point | 10 Demonite/Crimtane Bar |
| The evil biome, the jungle, the Underworld | **Void Rod** | 20 · 6 Energy | **Left:** Pierces 3 foes and drags them along. **Right:** Open a mouth of the void: in by one, out by the other | 8 Demonite/Crimtane Bar + 15 Cobweb |
| The evil biome, the jungle, the Underworld | **Forbidden Tome** | 16 · 8 Energy | **Hold left:** A maw opens under the cursor; let go to shut it | **Initiate's Grimoire** + 1 Vilethorn/Crimson Rod + 6 Shadow Scale/Tissue Sample |
| The evil biome, the jungle, the Underworld | **Abyssal Codex** | 41 · 18 Energy | **Left:** A slow skull that grows as it flies. **Right:** It bites right where it is | **Forbidden Tome** + 1 Water Bolt/Book of Skulls/Demon Scythe + 10 Hellstone Bar |
| Early hardmode | **Cursed Apprentice Tome** | 40 · 3 Energy | **Left:** Every cast is a word: STOP, FALL, BREAK. **Right:** Swallow a word and say the next | Your gift when you awaken |
| Early hardmode | **Grimoire of Sin** | 51 · 6 Energy | **Left:** Leaps between foes and turns the wheel of seven sins. **Right:** Commit the sin on top | **Initiate's Grimoire** + 10 Mythril/Orichalcum Bar + 6 Soul of Night |
| Early hardmode | **Cursed Staff** | 57 · 8 Energy | **Left:** Flames stand where you point: draw a circle and it shuts. **Right:** Shut the circle now | **Void Rod** + 10 Mythril/Orichalcum Bar + 10 Soul of Night |
| Early hardmode | **Tome of the Abyss** | 64 · 10 Energy | **Hold left:** Three tentacles hold the foes and squeeze | **Abyssal Codex** + 1 Cursed Flames/Golden Shower + 8 Adamantite/Titanium Bar |
| After the mechanical bosses | **Doom Orb** | 32 · 12 Energy | **Left:** Looses a chained beast: 3 bites a cast. **Right:** Haul it home with whatever it has bitten | **Eclipse Staff** + 10 Chlorophyte Bar + 8 Soul of Night |
| After the mechanical bosses | **Book of Collapse** | 80 · 14 Energy | Two giant pages clap shut on the foe and pull in the rest | **Tome of the Abyss** + 10 Chlorophyte Bar + 8 Soul of Fright |
| After the Moon Lord | **Scepter of the End** | 105 · 16 Energy | **Left:** An hourglass on every foe: a blade falls at blow number 10. **Right:** Every sentence falls at once | **Cursed Staff** + 10 Luminite Bar + 6 Nebula Fragment |
| After the Moon Lord | **Necronomicon of Eternia** | 130 · 18 Energy | **Left:** What it kills rises as a hunting wraith. **Right:** At 100 Corruption: a domain where nothing misses | **Book of Collapse** + **Scepter of the End** + 1 Nebula Arcanum + 12 Luminite Bar |

What they leave behind (the pool, the flames, the nails, the wraith) is a curse too: the Corruption,
the tree, the Hex's marks and the Ritualist's Shadowflame reach it.

**The cursed vanilla weapons** spend their mana cost in Cursed Energy; their tooltip says `CURSE`
and the cost in Energy:

| Stage | Vanilla weapon | Damage · cost | Where it comes from |
|---|---|---|---|
| Pre-HM | **Vilethorn** | 10 · 10 | the Shadow Orbs (Corruption) |
| Pre-HM | **Crimson Rod** | 12 · 30 | the Crimson Hearts (Crimson) |
| Pre-HM | **Demon Scythe** | 35 · 14 | the Underworld's Demons |
| Pre-HM | **Book of Skulls** | 29 · 18 | Skeletron |
| Hardmode | **Cursed Flames** | 55 · 9 | Spell Tome + Cursed Flames (Corruption) |
| Hardmode | **Golden Shower** | 30 · 7 | Spell Tome + Ichor (Crimson) |
| Hardmode | **Clinger Staff** | 43 · 40 | the Corrupt Mimic |
| Hardmode | **Soul Drain** | 35 · 10 | the Crimson Mimic |
| Hardmode | **Unholy Trident** | 88 · 19 | the Underworld's Red Devils |
| Hardmode | **Shadowflame Hex Doll** | 32 · 6 | the Goblin Summoner |
| Hardmode | **Shadowbeam Staff** | 80 · 7 | the dungeon's Necromancers (post-Plantera) |
| Hardmode | **Spectre Staff** | 65 · 15 | the dungeon's Ragged Casters |
| Hardmode | **Inferno Fork** | 70 · 18 | the dungeon's Diabolists |
| Hardmode | **Bat Scepter** | 45 · 6 | Pumpking (Pumpkin Moon) |

**Energy is the leash:** with little Corruption the big weapons get cast little; up top (with the
nodes, the gear and the Burst's refund) they get cast most of the time. There is no second pool
any more: a mana staff spends the same Energy. **Tip:** more max mana is more Energy (Mana
Crystals, Focus, Band of Starpower), and a mana potion refills it at once.

> **Which boss each weapon is good against, the Codex tells you:** in each boss's **BY RARITY**
> tab, the **TIME** column is how long the weapon in your hand would take to kill it.

## 10. Armour and accessories

**Armour:** a ladder: each of your sets **is made from the one before**. The pieces serve any Mage;
the bonus of all three, from the second set on, only works as a Cursed Mage. The six made of the
mod's metals (Soulstone, Animite, Revenite, Wraithite, Aetherium and Nullsteel) serve **any class**:

| When | Set | Defense | The pieces | With all three | Made of |
|---|---|---|---|---|---|
| From the start | **Soulstone** | 10 | +2% critical chance / +2% damage / +5% movement speed | +6% damage for your Soul's class | 33 Soulstone Bar |
| From the start | **Animite** | 16 | +4% critical chance / +4% damage / +8% movement speed | +10% damage for your Soul's class, and +2 defense | the Soulstone set + 27 Animite Bar |
| The evil biome, the jungle, the Underworld | **Ritualist** | 14 | +6% magic critical strike chance and +40 maximum mana / +8% magic damage and +40 maximum mana / +40 maximum mana and +8% movement speed | With Cursed Energy: you regain 2 more a second, and your curse spells leave Shadowflame | 36 Demonite/Crimtane Bar + 24 Shadow Scale/Tissue Sample |
| The evil biome, the jungle, the Underworld | **Revenite** | 22 | +6% critical chance / +6% damage / +10% movement speed | +14% damage and +5% crit for your Soul's class, and +4 defense | the Animite set + 33 Revenite Bar |
| Early hardmode | **Hexbinder** | 27 | +6% magic damage and +4% magic critical strike chance / +9% magic damage / +5% magic critical strike chance and +6% movement speed | After a Cursed Burst your Corruption comes back 20% faster, and you regain 1 more Cursed Energy a second | the Ritualist set + 25 Adamantite/Titanium Bar + 20 Soul of Night |
| Early hardmode | **Wraithite** | 36 | +6% critical chance / +7% damage / +3% crit and +10% movement speed | +16% damage for your Soul's class, and +4 defense | 48 Wraithite Bar |
| Early hardmode | **Aetherium** | 46 | +8% critical chance / +9% damage / +4% damage and +12% movement speed | +22% damage and +6% crit for your Soul's class, and +6 defense | the Wraithite set + 33 Aetherium Bar |
| After the mechanical bosses | **Nullsteel** | 58 | +10% critical chance / +12% damage / +5% damage and +14% movement speed | +30% damage and +10% crit for your Soul's class, and +8 defense | the Aetherium set + 40 Nullsteel Bar |
| After Plantera | **Blightweave** | 30 | +8% magic damage and +60 maximum mana / +16% magic damage and +60 maximum mana / +8% magic critical strike chance and +8% movement speed | +40 worn Corruption, and the Collapse starts 10 points higher. Your power and your poison, both. | the Hexbinder set + 31 Spectre Bar + 32 Soul of Night |
| After Plantera | **Ruinsworn** | 43 | +12% magic damage and +6% magic critical strike chance / +14% magic damage and +20 maximum life / +8% magic critical strike chance and +10% movement speed | Your Cursed Burst's power is 15% stronger, lasts 15% longer and hands back 20 more Cursed Energy | the Blightweave set + 21 Spectre Bar + 21 Nullsteel Bar + 20 Soul of Fright |

**The Ritualist is the cursed path's armour before the Wall**, and its bonus asks for the Energy
(Dark Ritual). Once you are a Cursed Mage, that +2 only runs with Corruption, like all your regen
(§4).

**Accessories -- the curse family:** they fuse, and a fused piece gives what its parts gave in **one
slot** plus a gift of its own (and is not worn beside what it absorbed). The table ends with the
ones that serve your whole class:

```
Cursed Talisman ─┬─ Pact Seal ───────┐
                 └─ Blighted Heart ──┴─ Ruinstone ─┐
Eternal Grimoire ──────────────────────────────────┴─ Covenant of Ruin
```

| Accessory | What it does | Made of |
|---|---|---|
| **Weak Curse** | The safer curse. Binds a Cursed Mage alone:. +20 worn Corruption. Curse: -2 defense | 5 Rotten Chunk + 1 Fallen Star |
| **Blood Curse** | The curse paid in blood. Binds a Cursed Mage alone:. +45 worn Corruption. Curse: -20 maximum life | 5 Vertebra + 3 Fallen Star |
| **Cursed Talisman** | A shackle's curse. Binds a Cursed Mage alone:. +25 worn Corruption. Curse: -10% movement speed | 1 Shackle + 8 Demonite/Crimtane Bar + 6 Rotten Chunk |
| **Pact Seal** | +60 worn Corruption. Curses: -10% movement speed; healing potions heal 25% less | **Cursed Talisman** + 1 Sorcerer Emblem + 12 Soul of Night |
| **Blighted Heart** | The reckless pact: the Cursed Talisman, fused to a Philosopher's Stone. Binds a Cursed Mage alone:. +60 worn Corruption. Curses: -10% movement speed; -30 maximum life | **Cursed Talisman** + 1 Philosopher's Stone + 12 Soul of Fright |
| **Ruinstone** | +95 worn Corruption. Curses: -10% movement speed; healing potions heal 25% less; -30 maximum life | **Pact Seal** + **Blighted Heart** + 10 Ectoplasm |
| **Covenant of Ruin** | +14% magic damage, +60 maximum mana. Cursed Mage: +130 worn Corruption. Curses (a Cursed Mage's alone): -10% movement speed; healing potions heal 25% less; -30 maximum life | **Ruinstone** + **Eternal Grimoire** + 8 Luminite Bar |
| **Soul of Ember** | For any Mage. +6% magic damage, +40 mana, faster mana regen | 12 Fallen Star + 8 Silver/Tungsten Bar, or sold by the Eternal |
| **Crown Shard** | For any Mage. +6% magic damage, +4% magic crit. When you are hit, its rune wakes: for 3 seconds your spells cost half the mana | Dropped by Prototype-01 (always) |
| **Eternal Grimoire** | The Mage's capstone. Serves every Mage mechanic at once -- attunement, Corruption, the undead's toll, and the Infinity Mage's well (it weighs 5% more) | **Soul of Ember** + 1 Avenger Emblem + 12 Luminite Bar |
| **Inkwell of Stars** | For any Mage. +4% magic critical strike chance, +20 maximum mana. A foe killed by your magic gives back 20 mana, at most once a second | 1 Black Ink + 8 Fallen Star + 8 Revenite Bar |
| **Leyline Lantern** | For any Mage. +10% magic damage, +4% magic critical strike chance, +40 maximum mana. A foe killed by your magic gives back 20 mana, at most once a second. Stand still for a second to find the ley line: +10% magic damage and much faster mana regeneration until you move | **Inkwell of Stars** + 1 Sorcerer Emblem + 12 Crystal Shard + 8 Soul of Light |
| **Starfall Astrolabe** | For any Mage. +10% magic damage, +6% magic critical strike chance, +60 maximum mana. Gives back 20 mana for a kill and finds the ley line when you stand still, as the Lantern did. Every 120 mana or Cursed Energy spent calls down a star on the last foe you struck, with 12% of the spells that fed it | **Leyline Lantern** + 6 Beetle Husk + 8 Ectoplasm |
| **Vellum Wings** | For any Mage. Allows flight and slow fall. When the flight runs out, keep holding Jump: they drink your mana for 1 more second | 20 Soul of Flight + 1 Spell Tome + 10 Crystal Shard |
| **Starwritten Wings** | For any Mage. Allows flight and slow fall. When the flight runs out, keep holding Jump: they drink your mana for 2 more seconds | **Vellum Wings** + 15 Fallen Star + 8 Ectoplasm |
| **Winged Terraspark Boots** | Everything the Terraspark Boots do and everything your wings do, in one slot. Join them with another pair to change their wings: you get back the ones they had | 1 Terraspark Boots + 1 any wings + 5 Soul of Might + 5 Soul of Sight + 5 Soul of Fright |
| **Fourfold Wings** | Four wings, one of each Soul. Allows flight and slow fall, and hovering with Down while flying. Hold Down without flying to dive: the ground breaks where you land, for 170 melee damage within 11 tiles. Out of flight, they drink your mana for 2 more seconds; every minion slot in use adds flight time, up to 1.25 seconds. +10% ranged critical strike chance while you are in the air | **Meteorfall Wings** + 8 Refined Prototype Core + 10 Luminite Bar + 20 Soul of Flight |

  **Each one gives Corruption and a curse, nothing else** (since 2026-09-30; they gave Energy,
  damage and Burst bonuses before). **Both only touch a Cursed Mage**: before the Wall they do
  nothing, good or bad.

**It counts up to 200:** past 175 you enter the Collapse (§5). You choose how many curses you wear.

**Vanilla that counts:** all magic and "all" damage (Sorcerer / Celestial Emblem, Avenger /
Destroyer Emblem, Magic Power potions), magic crit, and **life and defense** (Worm Scarf, Frozen
Turtle Shell, Ironskin / Endurance potions): Corruption takes them away.

## 11. 🔁 The combat loop

**The rhythm:** your curses load you with Corruption → you hit harder and make Energy → you cast
(it only spends Energy) → **Q when you're about to hit for real**: the Burst spends all the
Corruption, gives you 8 s of power and Energy back, and costs you life → it comes back on its own in
10 s → again. From the first second of every fight you carry your gear's load.

**Against a boss:** wear gear for 100-170: it's your damage zone. Unleash the Burst when the boss is
in reach and you have the Energy to cast nonstop for those 8 s; while it comes back you hit less and
make less Energy. **From Plantera** the power is ×1.5 and the key rests 7 s; **from the Moon Lord**,
×2 and 5 s. With **Pact of Ruin**, wear gear that crosses the line: your spells hit 30% harder while
the Collapse drains you, and a Burst unleashed from there is 15% stronger.

**Against hordes:** the Burst makes all your spells stronger, and the area ones spread it: the
Forbidden Tome opens its maw under the pack, the Tome of the Abyss holds three, the Grimoire of Sin
leaps from one to the next and the Book of Collapse pulls them together; the Doom Orb's beast drags
them home to you.

**When NOT to unleash it:** with the boss invulnerable or far away, with little life (the Burst eats
life: at 200 Corruption, up to 80 in 8 s) or with no Energy to make use of it. It spends it all:
you lose the Corruption, its speed and its Energy for the 10 s it takes to come back.

> 📋 **When the boss dies**, the damage meter grows the **YOUR FIGHT** card: hits taken, damage
> taken and deaths. If you die a lot, check how long you spent in the Collapse.

## 12. Common mistakes

- ❌ **Q does nothing** → the key is unbound (§3), or you're short on Corruption
  (`CORRUPTION 12/25`), or it's resting (`ON COOLDOWN`), or it's already running (`ALREADY UNLEASHED`).
- ❌ **I'm looking for V** → it's gone: the Burst is your Class Skill.
- ❌ **I have no Corruption** → it comes from the **curse accessories and sets** you wear, and only
  as a Cursed Mage. Weapons don't raise it.
- ❌ **My curse weapons don't fire** → you're missing **Dark Ritual**, the Curse branch's first
  node (the tooltip says so). If you promoted to another Mage subclass, they're not yours any more.
- ❌ **My Water Bolt (or any other magic weapon) doesn't fire** → your mana is Cursed Energy: you
  only cast curses, the mod's 13 and the 14 vanilla ones in §9.
- ❌ **I run out of Energy** → the big weapons cost a lot: raise your Corruption (more Energy),
  unleash the Burst (it refunds Energy), raise your max mana or drink a mana potion. A mana staff is no
  second pool any more: it spends the same one.
- ❌ **My mana doesn't regenerate like before** → it isn't mana any more: it's Cursed Energy, and
  once promoted it only comes back with Corruption (§4). **At 0 nothing comes back**
  (`NO CORRUPTION, NO ENERGY`): put on curse gear or drink a mana potion.
- ❌ **I keep losing life** → your gear crosses the Collapse line (175): **unleash the Burst**, or
  take one curse off. If it's while the Burst runs, that's its price: it lasts 8 s and never takes
  you below 1.
- ❌ **After the Burst I make no Energy** → Corruption comes back in 10 s and the Energy with it:
  unleash it with a full load, or hurry the comeback (Hexbinder, Hex Weaver, Lingering Hex).
- ❌ **The Burst didn't drop me to zero** → Residual Malice keeps a quarter.
- ❌ **The Burst doesn't damage enemies** → it's no longer an explosion: it's power for your
  spells. Cast nonstop while it lasts.
- ❌ **I died up top** → on respawn you start at 0 and Corruption comes back in 10 s. Vitality and
  Profane Ward help you hold on.

---

## 13. Progression by boss — PRE-HARDMODE

> ⚠️ **Before the Wall you are NOT a Cursed Mage yet** — you're a base Mage. You have no Corruption
> and no Burst: only Energy, **from the moment you take Dark Ritual** (your mana turns into purple
> drops; 3 per second). **The Curse branch is already yours**: its first nodes are magic damage
> and penetration for any Mage, and the affinity gives magic damage. Curse accessories do nothing
> until the Wall: make them and keep them. **The Ritualist set already works**: its bonus runs from
> Dark Ritual on. Your only pre-HM goal: **raise your Curse affinity** to come out a Cursed Mage.

| Boss | Weapons | Armour | Accessories | How |
|---|---|---|---|---|
| **King Slime** | Initiate's Grimoire (10) | Soulstone (10) | Soul of Ember, Hermes Boots, Cloud in a Bottle | Stand on a platform above it and shoot down |
| **Eye of Cthulhu** | Initiate's Grimoire (10) | Animite (16) | Soul of Ember, Band of Starpower | Shoot while it hovers, run sideways when it charges |
| **Eater / Brain** | Void Rod (20), Eclipse Staff (8) | Animite (16) | Soul of Ember, Band of Regeneration | Eater: shoot along its body. Brain: the Creepers first |
| **Queen Bee** | Forbidden Tome (16), Void Rod (20) | Ritualist (14) | Soul of Ember, Mana Flower | Dodge her charges up and down, shoot while she hovers |
| **Skeletron** | Abyssal Codex (41), Forbidden Tome (16) | Ritualist (14) | Soul of Ember, Mana Flower, Obsidian Skull | The hands first, then the head. Finish before dawn |
| **Deerclops** | Abyssal Codex (41), Forbidden Tome (16) | Ritualist (14) | Soul of Ember, Mana Flower, Obsidian Shield | Do not run far: away from everyone it cannot be hurt |
| **Prototype-01** | Abyssal Codex (41), Forbidden Tome (16) | Ritualist (14) | Soul of Ember, Mana Flower, Lightning Boots | It copies YOUR class. Its attacks come in order, then it rests with the core bare: shoot then |
| **Wall of Flesh** | Abyssal Codex (41), Forbidden Tome (16) | Ritualist (14) | Soul of Ember, Crown Shard, Magic Power and Mana Regeneration Potions | A long bridge across the Underworld; aim at the eyes |

**How to call Prototype-01:** with the **Corrupted Soul Core**. The Eternal sells it for 3 gold once
you carry a class Soul, or it is made at an anvil (2 Ancient Battery + 6 Energy Crystal + 10 Damaged
Circuit). It is **four bosses in one**: it takes the form of YOUR Soul, so to you it comes with a
crown and spells, like a Mage. Its attacks always come **in the same order**, and at the end it
rests **with its core bare**: that is your moment.

**What it drops:** Prototype Cores, Soul Alloy, the Soulforged Sabre, the accessory of its form (for
you, the **Crown Shard**) and the **Prototype Learning Module**, which gives **+5% experience
forever** (one per character).

> ✨ **When you kill the Wall at level 20 you become a Cursed Mage** and receive the **Cursed Apprentice Tome
> (40 / 20 t, 3 Energy)**. Corruption (your curse accessories wake up), the Burst and the other
> half of the nodes start here.

---

## 14. Progression by boss — HARDMODE

> Now you ARE a Cursed Mage: you have Corruption, the Burst and the Collapse. Your mechanic's
> unlocks: **Deepened when you kill Plantera** (Burst power ×1.5, a 7 s rest), **Perfected when
> you kill the Moon Lord** (×2, 5 s). **Golden rule:** choose your load of curses (100-170 is the
> zone), unleash the Burst when you're about to hit for real, and if your gear crosses the line,
> unleash it before it drains you (or, with Pact of Ruin, live there).

| Boss | Weapons | Armour | Accessories | How |
|---|---|---|---|---|
| **Queen Slime** | Cursed Apprentice Tome (40), Grimoire of Sin (51) | Hexbinder (27) | Cursed Talisman, Blood Curse, Wings, Sorcerer Emblem | Keep a platform over her; at half life she flies |
| **The Twins** | Cursed Staff (57), Grimoire of Sin (51) | Hexbinder (27) | Pact Seal, Blood Curse, Wings, Sorcerer Emblem | One at a time: Retinazer first, it never stops shooting |
| **The Destroyer** | Tome of the Abyss (64), Cursed Staff (57) | Hexbinder (27) | Pact Seal, Blood Curse, Celestial Cuffs | Whatever pierces hits many segments. Its probes drop hearts |
| **Skeletron Prime** | Tome of the Abyss (64), Cursed Staff (57) | Hexbinder (27) | Pact Seal, Blood Curse, Celestial Cuffs, Sorcerer Emblem | Go for the head, the arms can wait. Only at night |
| **Prototype-02** | Book of Collapse (80), Doom Orb (32) | Hexbinder (27) | Pact Seal, Blighted Heart, Celestial Emblem | Woken with the Awakened Soul Core, once the 3 mechanical bosses are down |
| **Plantera** | Book of Collapse (80), Doom Orb (32) | Hexbinder (27) | Pact Seal, Blighted Heart, Celestial Emblem, Charm of Myths | Dig a wide arena in the underground jungle before you break the bulb |
| **Golem** | Book of Collapse (80), Doom Orb (32) | Blightweave (30) | Ruinstone, Celestial Emblem, Ankh Shield | It barely moves: keep your distance from its fists |
| **Duke Fishron / Empress of Light** | Book of Collapse (80), Doom Orb (32) | Ruinsworn (43) | Ruinstone, Celestial Stone, Master Ninja Gear | Duke: on the beach, run in circles. Empress: only at night |
| **Lunatic Cultist + Pillars** | Book of Collapse (80), Doom Orb (32) | Ruinsworn (43) | Ruinstone, Celestial Shell, Celestial Emblem | Never hit his copies. Then the 4 Pillars: kill their armies to drop the shields |
| **Moon Lord** | Book of Collapse (80) | Ruinsworn (43) | Ruinstone, Celestial Shell, Ankh Shield | Hit each eye while it is open: the hands, the head, then the core |
| **After the Moon Lord** | Scepter of the End (105), Necronomicon of Eternia (130) | Ruinsworn (43) | Eternal Grimoire, Covenant of Ruin | Luminite and the Pillars' fragments make your last pieces |

**How to call Prototype-02:** with the **Awakened Soul Core**. In hardmode the Eternal sells it for
12 gold, or it is made from 6 Prototype Core + 3 Soul of Might + 3 Soul of Sight + 3 Soul of Fright.
It drops the Refined Prototype Core and the Soulforged Greatsaber.

> ✨ **Against multi-part bosses (Twins, Destroyer, Moon Lord):** unleash the Burst when several
> parts are in reach: its 8 s of power count for all your spells, and the Grimoire of Sin or the
> Book of Collapse spread it.
