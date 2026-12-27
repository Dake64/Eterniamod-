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

(The numbers, the recipes and what each one does come out of the game, as of 0.12. **Left** and
**right** are the clicks; **hold** is keeping the button down.)

| When | Weapon | Damage | What it does | How to get it |
|---|---|---|---|---|
| From the start | **Hunter's Branch** | 5 | **Left:** Faster on the run, straighter standing still. **Right:** Spring back loosing 2 arrows | 12 Wood + 4 Gel |
| From the start | **Wind Whisper** | 9 | **Left:** Arrows gather speed as they fly. **Hold left:** They follow your cursor | Chests of the sky islands |
| From the start | **Training Bow** | 9 | **Hold left:** And let go right as the string clicks: 135% | 10 Wood |
| The evil biome, the jungle, the Underworld | **Jungle Stinger** | 7 | The arrow stays as a hive; the next ones shake out wasps | 8 Stinger + 6 Jungle Spores + 3 Vine |
| The evil biome, the jungle, the Underworld | **Woodland Longbow** | 9 | **Left:** Harder the farther the foe. **Right:** Shoot at the sky: it falls on the cursor, over any wall | Sold by the Merchant once the Eye of Cthulhu is down |
| The evil biome, the jungle, the Underworld | **Falcon Bow** | 10 | **Left:** Every third arrow is a falcon that stays with you. **Right:** Whistle: they all stoop | **Hunter's Branch** + 1 Gold/Platinum Bow + 5 Demonite/Crimtane Bar |
| The evil biome, the jungle, the Underworld | **Corrupt Hunter** | 15 | Ichor; an arrow in the ground leaps out under the nearest foe | **Training Bow** + 1 Demon Bow + 8 Shadow Scale |
| The evil biome, the jungle, the Underworld | **Crimson Hunter** | 15 | **Left:** Arrows stay in the foe on threads of blood. **Right:** Tear them out and drink | **Training Bow** + 1 Tendon Bow + 8 Tissue Sample |
| The evil biome, the jungle, the Underworld | **Revenite Longbow** | 19 | **Left:** A heavy arrow. **Hold left:** A stake that nails the foe to the wall | 13 Revenite Bar |
| The evil biome, the jungle, the Underworld | **Molten Longbow** | 24 | An arrow in the ground raises a curtain of fire: shoot through it | **Corrupt Hunter** + 1 Molten Fury |
| Early hardmode | **Mythril Precision Bow** | 25 | Hit the ring where your arrow is stuck: the fifth goes through | **Falcon Bow** + 1 Mythril/Orichalcum Repeater + 6 Soul of Light |
| Early hardmode | **Frostpiercer** | 26 | 4 arrows close a foe in ice; the next one breaks it | Dropped by Ice Mimic (33.3%) |
| Early hardmode | **Longbow** | 36 | **Hold left** standing still: 3 breaths, up to 360% | Your gift when you awaken |
| After the mechanical bosses | **Nullsteel Repeater** | 46 | **Left:** A fast repeater. **Right:** A bolt with a cable: it takes you, or brings the foe | **Revenite Longbow** + 10 Nullsteel Bar |
| After the mechanical bosses | **Chlorophyte Sniper Bow** | 58 | **Left:** Arrows plant roots; hit one rooted foe and you hit them all. **Right:** Pull the roots tight | **Jungle Stinger** + 1 Chlorophyte Shotbow |
| After Plantera | **Eclipse Recurve** | 145 | **Left:** Suns; a sun and a moon together make an eclipse. **Right:** Loose moons, that pass through 4 foes | Dropped by Mothron (20%) |
| After Golem | **Temple Judgement** | 174 | **Left:** Arrows in the ground are pillars with sunbeams between. **Right:** Stand a pillar in the air | Dropped by Golem (33.3%) |
| After Golem | **Dragonbone Bow** | 107 | **Left:** A ghost dragon with every arrow. **Hold left:** Two dragons, 280% each, through walls | Dropped by Duke Fishron (25%) |
| After Golem | **Celestial Horizon** | 144 | **Left:** Your arrows go up and fall as stars. **Right:** Open the ring of stars at the cursor | **Mythril Precision Bow** + 1 Daedalus Stormbow + 5 Solar Fragment + 5 Vortex Fragment + 5 Nebula Fragment + 5 Stardust Fragment |
| After the Moon Lord | **Eternal Horizon** | 147 | **Left:** Every third Perfect Shot is a Constellation Arrow. **Hold left:** One shot cuts the sky, 1000% | **Celestial Horizon** + 1 Phantasm + 12 Luminite Bar + 8 Stardust Fragment |

## 10. Armour and accessories

**Armour:** a ladder: each of your sets **is made from the one before**. The pieces serve any
Ranger; the bonus of all three, from the second set on, only works as an Archer. The six made of the
mod's metals (Soulstone, Animite, Revenite, Wraithite, Aetherium and Nullsteel) serve **any class**:

| When | Set | Defense | The pieces | With all three | Made of |
|---|---|---|---|---|---|
| From the start | **Soulstone** | 10 | +2% critical chance / +2% damage / +5% movement speed | +6% damage for your Soul's class | 33 Soulstone Bar |
| From the start | **Animite** | 16 | +4% critical chance / +4% damage / +8% movement speed | +10% damage for your Soul's class, and +2 defense | the Soulstone set + 27 Animite Bar |
| The evil biome, the jungle, the Underworld | **Revenite** | 22 | +6% critical chance / +6% damage / +10% movement speed | +14% damage and +5% crit for your Soul's class, and +4 defense | the Animite set + 33 Revenite Bar |
| After Skeletron | **Hunter's** | 17 | +6% ranged critical strike chance / +8% ranged damage / +6% ranged speed and +8% movement speed | Concentration charges 30% faster | 105 Bone + 90 Cobweb |
| Early hardmode | **Stalker's** | 27 | +6% ranged damage and +4% ranged critical strike chance / +8% ranged damage and +4% ranged critical strike chance / +4% ranged critical strike chance and +8% movement speed | Your arrows hit your prey 10% harder, and every arrow that strikes it fills 50% more Concentration | the Hunter's set + 25 Adamantite/Titanium Bar + 20 Soul of Night |
| Early hardmode | **Wraithite** | 36 | +6% critical chance / +7% damage / +3% crit and +10% movement speed | +16% damage for your Soul's class, and +4 defense | 48 Wraithite Bar |
| Early hardmode | **Aetherium** | 46 | +8% critical chance / +9% damage / +4% damage and +12% movement speed | +22% damage and +6% crit for your Soul's class, and +6 defense | the Wraithite set + 33 Aetherium Bar |
| After the mechanical bosses | **Hawkeye** | 39 | +12% ranged critical strike chance / +14% ranged damage / +6% ranged critical strike chance and +8% movement speed | Concentration fills 40% faster, and after your Hawk's Eye closes the key rests 2 seconds less | the Stalker's set + 31 Chlorophyte Bar + 26 Soul of Sight |
| After the mechanical bosses | **Nullsteel** | 58 | +10% critical chance / +12% damage / +5% damage and +14% movement speed | +30% damage and +10% crit for your Soul's class, and +8 defense | the Aetherium set + 40 Nullsteel Bar |
| After Plantera | **Sunhawk** | 43 | +12% ranged damage and +6% ranged critical strike chance / +14% ranged damage and 20% chance not to consume ammo / +8% ranged critical strike chance and +10% movement speed | Your Hawk's Eye lasts 1 second longer and its Perfect Shots hit 15% harder; when it closes, 30 Concentration stays | the Hawkeye set + 21 Shroomite Bar + 21 Nullsteel Bar + 20 Soul of Flight |

**Accessories -- the hunt family:** they fuse, and a fused piece gives what its parts gave in **one
slot** plus a gift of its own (and is not worn beside what it absorbed). The table ends with the
ones that serve your whole class:

```
Hunter's Lens -+- Falcon Eye ----+
               +- Steady Nerve --+- Huntmaster's Scope -+
Eternal Sight ------------------------------------------+- Covenant of the Hunt
```

| Accessory | What it does | Made of |
|---|---|---|
| **Hunter's Lens** | Concentration fills 25% faster. +4% ranged critical strike chance | 1 Aglet + 8 Leather + 10 Feather |
| **Falcon Eye** | +6% ranged damage and +4% ranged critical strike chance; Concentration fills 25% faster. Archer: your Hawk's Eye lasts 1 second longer and its Perfect Shots hit 15% harder | **Hunter's Lens** + 1 Magic Quiver + 1 Ranger Emblem |
| **Steady Nerve** | +4% ranged damage, +4% ranged critical strike chance and +5 defense; Concentration fills 25% faster. Archer: a blow rattles your Concentration 65% less, and every arrow that strikes your prey fills 25% more | **Hunter's Lens** + 1 Cross Necklace + 8 Hallowed Bar |
| **Huntmaster's Scope** | +10% ranged damage, +4% ranged critical strike chance and +5 defense; Concentration fills 25% faster. Archer: your Hawk's Eye lasts 1 second longer and its Perfect Shots hit 15% harder; a blow rattles your Concentration 65% less, and every arrow that strikes your prey fills 25% more. After your Hawk's Eye closes, the key rests 1 second less | **Falcon Eye** + **Steady Nerve** + 10 Shroomite Bar |
| **Covenant of the Hunt** | +24% ranged damage, +12% ranged critical strike chance and +5 defense; Concentration fills 62.5% faster. Archer: your Hawk's Eye lasts 1 second longer and its Perfect Shots hit 30% harder; a blow rattles your Concentration 65% less; every arrow that strikes your prey fills 25% more and hits it 10% harder; after the eye closes the key rests 1 second less | **Huntmaster's Scope** + **Eternal Sight** + 8 Luminite Bar |
| **Soul of the Hunt** | For any Ranger. +6% ranged damage, +3% crit, +5% move speed | 8 Leather + 12 Feather + 8 Iron/Lead Bar, or sold by the Eternal |
| **Chainstring** | For any Ranger. +6% ranged damage, +4% ranged crit. When you are hit, it pulls taut: your next shot within 3 seconds deals 50% more damage, and an arrow or bullet pierces every enemy | Dropped by Prototype-01 (always) |
| **Eternal Sight** | The Ranger's capstone. +14% ranged damage and +8% ranged critical strike chance. It feeds all three Ranger mechanics at once:. Energy Gunner: your energy shots heat 15% less, and the Discharge pays 10% more. Archer: Concentration fills 30% faster, and Perfect Shots hit 15% harder. Gunslinger: weak points look 15% bigger to your bullets, and every verb lasts 10% longer | **Soul of the Hunt** + 1 Avenger Emblem + 12 Luminite Bar |
| **Fletcher's Satchel** | For any Ranger. +4% ranged critical strike chance. 15% chance not to use ammunition. Every eighth shot deals 40% more damage | 8 Leather + 6 Feather + 6 Revenite Bar |
| **Longshot Monocle** | For any Ranger. +8% ranged damage, +4% ranged critical strike chance. 15% chance not to use ammunition, and every eighth shot deals 40% more damage. Your shots deal 1% more damage for every 5 tiles between you and the foe, up to 12% | **Fletcher's Satchel** + 1 Ranger Emblem + 4 Lens + 8 Soul of Light |
| **Ricochet Compass** | For any Ranger. +10% ranged damage, +8% ranged critical strike chance. 15% chance not to use ammunition, every eighth shot deals 40% more, and distance adds up to 12%. A shot that kills leaps on to the nearest foe within 20 tiles with 75% of its damage | **Longshot Monocle** + 6 Beetle Husk + 8 Shroomite Bar |
| **Kestrel Wings** | For any Ranger. Allows flight and slow fall. Hold Down while flying to hover. +6% ranged critical strike chance while you are in the air | 20 Soul of Flight + 15 Feather + 10 Soul of Light |
| **Windreader Wings** | For any Ranger. Allows flight and slow fall. Hold Down while flying to hover. +10% ranged critical strike chance while you are in the air | **Kestrel Wings** + 8 Shroomite Bar + 8 Ectoplasm |
| **Winged Terraspark Boots** | Everything the Terraspark Boots do and everything your wings do, in one slot. Join them with another pair to change their wings: you get back the ones they had | 1 Terraspark Boots + 1 any wings + 5 Soul of Might + 5 Soul of Sight + 5 Soul of Fright |
| **Fourfold Wings** | Four wings, one of each Soul. Allows flight and slow fall, and hovering with Down while flying. Hold Down without flying to dive: the ground breaks where you land, for 170 melee damage within 11 tiles. Out of flight, they drink your mana for 2 more seconds; every minion slot in use adds flight time, up to 1.25 seconds. +10% ranged critical strike chance while you are in the air | **Meteorfall Wings** + 8 Refined Prototype Core + 10 Luminite Bar + 20 Soul of Flight |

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

| Boss | Weapons | Armour | Accessories | How |
|---|---|---|---|---|
| **King Slime** | Hunter's Branch (5), Training Bow (9) | Soulstone (10) | Hunter's Lens, Soul of the Hunt, Hermes Boots, Cloud in a Bottle | Stand on a platform above it and shoot down |
| **Eye of Cthulhu** | Wind Whisper (9), Hunter's Branch (5) | Animite (16) | Hunter's Lens, Soul of the Hunt, Shark Tooth Necklace | Shoot while it hovers, run sideways when it charges |
| **Eater / Brain** | Falcon Bow (10), Jungle Stinger (7) | Animite (16) | Hunter's Lens, Soul of the Hunt, Shark Tooth Necklace, Band of Regeneration | Eater: shoot along its body. Brain: the Creepers first |
| **Queen Bee** | Crimson Hunter (15), Woodland Longbow (9) | Revenite (22) | Hunter's Lens, Soul of the Hunt, Shark Tooth Necklace | Dodge her charges up and down, shoot while she hovers |
| **Skeletron** | Molten Longbow (24), Revenite Longbow (19) | Revenite (22) | Hunter's Lens, Soul of the Hunt, Obsidian Skull | The hands first, then the head. Finish before dawn |
| **Deerclops** | Molten Longbow (24), Revenite Longbow (19) | Hunter's (17) | Hunter's Lens, Soul of the Hunt, Obsidian Shield | Do not run far: away from everyone it cannot be hurt |
| **Prototype-01** | Molten Longbow (24), Revenite Longbow (19) | Hunter's (17) | Hunter's Lens, Soul of the Hunt, Obsidian Shield, Lightning Boots | It copies YOUR class. Its attacks come in order, then it rests with the core bare: shoot then |
| **Wall of Flesh** | Molten Longbow (24) | Hunter's (17) | Hunter's Lens, Chainstring, Archery Potion, Shark Tooth Necklace | A long bridge across the Underworld; aim at the eyes |

**How to call Prototype-01:** with the **Corrupted Soul Core**. The Eternal sells it for 3 gold once
you carry a class Soul, or it is made at an anvil (2 Ancient Battery + 6 Energy Crystal + 10 Damaged
Circuit). It is **four bosses in one**: it takes the form of YOUR Soul, so to you it comes with a
bow, like a Ranger. Its attacks always come **in the same order**, and at the end it rests **with
its core bare**: that is your moment.

**What it drops:** Prototype Cores, Soul Alloy, the Soulforged Sabre, the accessory of its form (for
you, the **Chainstring**) and the **Prototype Learning Module**, which gives **+5% experience
forever** (one per character).

> ✨ **Killing the Wall at level 20 makes you an Archer** and you receive the **Longbow (36 / 26 t)** and 250
> wooden arrows. Here the prey, the Hawk's Eye and the other half of the nodes begin.

---

## 14. Boss by boss -- HARDMODE

> Now you ARE an Archer: you have the prey, the full Concentration and the Hawk's Eye. Your
> mechanic's unlocks: **Deep on killing Plantera** (the Eye lasts 6 s and hits harder), **Perfect
> on killing the Moon Lord** (7 s). **Golden rule:** mark, hunt, and open the Eye where it counts.

| Boss | Weapons | Armour | Accessories | How |
|---|---|---|---|---|
| **Queen Slime** | Longbow (36), Mythril Precision Bow (25) | Stalker's (27) | Falcon Eye, Wings, Ranger Emblem | Keep a platform over her; at half life she flies |
| **The Twins** | Mythril Precision Bow (25), Longbow (36) | Stalker's (27) | Falcon Eye, Wings, Ranger Emblem | One at a time: Retinazer first, it never stops shooting |
| **The Destroyer** | Frostpiercer (26), Mythril Precision Bow (25) | Stalker's (27) | Falcon Eye, Wings, Cross Necklace | Whatever pierces hits many segments. Its probes drop hearts |
| **Skeletron Prime** | Frostpiercer (26), Mythril Precision Bow (25) | Stalker's (27) | Falcon Eye, Steady Nerve, Wings, Ranger Emblem | Go for the head, the arms can wait. Only at night |
| **Prototype-02** | Chlorophyte Sniper Bow (58), Nullsteel Repeater (46) | Hawkeye (39) | Falcon Eye, Steady Nerve, Avenger Emblem | Woken with the Awakened Soul Core, once the 3 mechanical bosses are down |
| **Plantera** | Chlorophyte Sniper Bow (58), Nullsteel Repeater (46) | Hawkeye (39) | Falcon Eye, Steady Nerve, Avenger Emblem, Charm of Myths | Dig a wide arena in the underground jungle before you break the bulb |
| **Golem** | Eclipse Recurve (145), Chlorophyte Sniper Bow (58) | Sunhawk (43) | Huntmaster's Scope, Sniper Scope, Ankh Shield | It barely moves: keep your distance from its fists |
| **Duke Fishron / Empress of Light** | Temple Judgement (174), Eclipse Recurve (145) | Sunhawk (43) | Huntmaster's Scope, Destroyer Emblem, Master Ninja Gear | Duke: on the beach, run in circles. Empress: only at night |
| **Lunatic Cultist + Pillars** | Dragonbone Bow (107), Temple Judgement (174) | Sunhawk (43) | Huntmaster's Scope, Celestial Shell, Sniper Scope | Never hit his copies. Then the 4 Pillars: kill their armies to drop the shields |
| **Moon Lord** | Celestial Horizon (144), Dragonbone Bow (107) | Sunhawk (43) | Huntmaster's Scope, Celestial Shell, Ankh Shield | Hit each eye while it is open: the hands, the head, then the core |
| **After the Moon Lord** | Eternal Horizon (147) | Sunhawk (43) | Eternal Sight, Covenant of the Hunt | Luminite and the Pillars' fragments make your last pieces |

**How to call Prototype-02:** with the **Awakened Soul Core**. In hardmode the Eternal sells it for
12 gold, or it is made from 6 Prototype Core + 3 Soul of Might + 3 Soul of Sight + 3 Soul of Fright.
It drops the Refined Prototype Core and the Soulforged Greatsaber.

> ✨ **Against multi-part bosses (the Twins, the Destroyer, the Moon Lord):** mark the part you are
> shooting; when it falls, the mark jumps to the next, and the Eye bends your arrows toward it.
