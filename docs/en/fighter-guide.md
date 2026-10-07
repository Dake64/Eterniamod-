# Fighter Guide — the Combo Warrior

> Status as of 2026-09-17: **finished subclass**, the mod's second after the Swordsman. The owner
> played it and tuned it live through the day (the Gates, the drain, the sets, the stats panel):
> "I think it's good like this, the Fighter is a playable class now". The numbers are that
> session's; fine balance against each boss stays open to what shows up in play. On 2026-10-03
> the Gates were balanced in simulated fights (§2, "The balance").

## 1. What you are

The Fighter fights **with fists**: every fist weapon throws a short punch that **builds Combo**.
Combo is a counter (base 20, a 2.5 s window) that **fades if you stop hitting** — and faster and
faster: half a second of grace and then the bar drains accelerating, so without hitting a 2.5 s
window is gone in ~1.4 s (with Adrenaline Rush, ~1.8 s). And it **splits in half if you get
hit**. The subclass turns that counter into damage, speed and movement, and **spends** it on
opening a Gate.

- **Pre-hardmode** any Warrior with fists builds Combo, **and the Combo branch already works** from
  the first point (damage, speed and movement per point, cap, window, retention): the points you
  put in to become a Fighter pay from day one, like the Bleed ones. The subclass exists from the
  Wall of Flesh and level 20 (dominant affinity: **Combo**) and adds the **Finisher** (the Remate) and the
  chain that learns to hold.
- **Distance rules:** the punch deals 100% point-blank (**≤ 10 tiles**), 80% close (≤ 20), 65% at
  mid range (≤ 35) and 50% beyond. Hitting **close** is the style.
- **Every fist throws ITS punch and has ITS signature:** the projectile is the hand of the weapon
  you hold (wraps, knuckle bar, claw, boxing glove, crystal...) and leaves its signature's trail;
  the signature is the one thing only that fist does (§5). None of them touch Combo.
- **Skill key (Q by default):** the **Finisher**.

## 2. The Finisher: the Gates

Like Rock Lee: **reach the top of your Combo — whatever it is — and press Q to sacrifice the whole
chain and open the first Gate.** Inside the Gate **every punch builds +1 extra Combo**, so you
refill the chain fast; **reach the top again and sacrifice it again: the NEXT Gate opens on top of
the first, which stays open.** And again the next. Gates open one after another, each adds its
effect to the ones before, and they all close together when the clock the first sacrifice set
runs out (every Gate on top adds a second to it). The loop: reach the top → sacrifice → punch like crazy → reach the top → the next Gate
→ … Sacrificing the chain isn't a trade: with the Gates open you're stronger than you'd be
holding it, and you rebuild it inside.

- **When:** only at the **top** (`MAX` on the readout). With less, the key says `COMBO 14/20` and
  spends nothing. The top is whatever yours is (20 base, 30 with Unbroken Chain, more with sets
  and accessories): a higher top sacrifices more and gives more power, but **no Gate asks for a
  number**.
- **Power:** two parts that add up. For every point sacrificed **in the chain of Gates** (they
  accumulate): +1% melee damage, +0.5% attack speed, +0.5% movement, up to 40 accumulated. **And a
  step for every open Gate: +5% damage, +5% speed, +5% movement.** With a top of 20: the first
  Gate is already **+25% damage, +15% speed, +15% movement**; the third with 40 accumulated,
  **+55 / +35 / +35**. **And they grow with the world:** the Gates' damage and speed rise 25% after
  Plantera and 75% after the Moon Lord (the fifth with 40 accumulated: **+114% damage, +79%
  speed**). The readout shows it in numbers under the clock (`+25% DMG  +15% SPD`). (Until
  2026-10-03 it was +1.5 / +1 / +1 per point and +10 / +8 / +8 per Gate, with no growth: see "The
  balance" below.)
- **You transform:** the body shows the Gates — a faint shadow with the first, trails as you move
  with the second, the pulsing outline with the third, the dash ghosts with the fourth and the
  forbidden glow with the fifth — and a flame in the Gate's colour rises from the body (one more
  tongue per Gate). **And the punch grows:** 12% bigger (sprite and hitbox) and 6% faster per
  Gate, with a trail in the Gate's colour; from the third on, every hit booms (a deep sound and a
  camera shake).
- **Time:** the **first** sacrifice sets the clock to **3 s + 0.1 s per point** (5 s with 20, 6 s
  with 30, 7 s with 40), and **every Gate you open on top adds 1 s**. To climb you have to get back
  to the top within that time: with Breath (+1 per hit) that's about ten punches.
- **At the world's last Gate** (the 3rd when you awaken, the 4th after Plantera, the 5th after the
  Moon Lord) one more sacrifice **stokes it** (`BURNS ON`): it adds power (up to 40 accumulated)
  and throws the Hook, **but no time**. With the power already at its top, a stoke only trades your
  chain for the Hook: holding the chain is often worth more.
- **Rest:** when they close, **10 s** before you can start another chain (8 s with Ring General);
  the readout's tag counts it down (`REST 7s`). **With Gates open the key is never resting**: the
  next sacrifice is the goal.
- **How they're extended:** from the tree, **Open Stance** (the clock +25%) and **Inner Gate**
  (+25% power), plus Relentless (each sacrifice leaves 10), Second Wind (each sacrifice heals) and
  Ring General; from armour, **Titanfist** (the clock +25% and the power +25%). They multiply: with
  both, a first sacrifice of 20 sets ≈ 7.8 s and every Gate on top adds ≈ 1.6 s.
- **The Hook (Gancho) is every sacrifice's opening blow:** you throw a **huge fist toward the
  cursor**, up to 14 tiles; the first enemy it touches takes **30 + 10 × Combo sacrificed** and is
  launched into the air (bosses don't move, but they pay); anything within 4 tiles of the impact
  takes half. If nobody is in front of you, the Gate opens anyway: the state is the prize, the
  Hook the tip.

The Gates, in the order they open; each one opens on top of the ones before it:

| Gate | Sacrifice | What it adds | From |
|---|---|---|---|
| **1 · Gate of Breath** | 1st | The state itself; every punch builds +1 more Combo | Wall of Flesh |
| **2 · Gate of Pulse** | 2nd | **Every punch pulses**: everything within 3 tiles of the enemy hit takes half the blow | Wall of Flesh |
| **3 · Gate of Blood** | 3rd | Every punch **heals 1.5%** of its damage (at least 1) | Wall of Flesh |
| **4 · Gate of Bone** | 4th | **No knockback and no debuff touches you** (the ones you had are shaken off when it opens; the Soul penalties, the potion/mana/Rod sicknesses and boss mechanics don't count) | **Plantera** (Deepened) |
| **5 · Gate of Dusk** | 5th | When it closes it **throws another Hook** at the nearest enemy with the chain you rebuilt — without spending it | **Moon Lord** (Perfected) |

**How it evolves:** when you awaken you have three Gates (Breath, Pulse, Blood). **Plantera** opens
the fourth, Bone — and the chain also halves instead of being lost, +3 top and +1 s of window. The
**Moon Lord** opens the fifth, Dusk — and the chain keeps two thirds, the top doesn't consume the
window, +6 top and +2 s. The Eternal tells you which Gate comes next when he reads your soul.

**The balance (2026-10-03).** A player killed Skeletron Prime in Master Mode in about thirty
seconds with the Hallowed Knuckles. The simulation (`tools/sim_fighter_gates.ps1`, like the Cursed
Mage's, the Elementalist's and the Archer's) confirmed it: every sacrifice set the clock again —
the last Gate's stoke too —, Breath refills the chain in two seconds and the rest was 1.5 s, so the
Gates never closed (open 94–99% of the fight) and gave **+83% to +136%** at every stage, twice the
Burst, the infusion and the hunt. Now they're a window: the first sacrifice sets the clock, every
Gate on top adds a second, they rest 10 s, their power is lower and it grows with the world and
the Titanfist. The result: **+24% early in hardmode, +28% after the mechanical bosses, +47% after
Plantera, +57% in the Moon Lord fight and +96% after it** (Gates open 45–72% of the fight). And
the Hallowed Knuckles' burst no longer hits the enemy you punched (it hit it twice).

**No Gate repeats the tree** (reviewed on 2026-09-17): Pulse used to be "taking a hit doesn't split
the chain" — that's Thousand Cuts, which every deep Fighter has — and Bone gave damage reduction,
which Rope-a-Dope and the keystone already give. What a Gate gives is of another kind: the area
pulse, the life steal, the body that doesn't yield, the closing Hook. Breath (+1 Combo per punch)
is the ladder's fuel, not a bonus: the tree's Combo nodes are conditional (crit, point-blank, third
hit, after a hit) and they add to it.

**The opening grows with the Gate.** Opening a Gate is a ceremony, and every number in it depends
on which one you open: dust rings around you (one per Gate, wider and faster each time), a wash in
the Gate's colour over the whole screen (deeper per Gate), a camera blow (stronger and longer),
and the Gate's numeral and name over you, rising and glowing (bigger and brighter per Gate), with
the Combo it cost underneath. From the third on a pillar of sparks rises too; the sound gets
deeper per Gate and from the fourth it roars; the fifth opens with a white flash. The first is a
blink and a shove (half a second); the fifth, a blaze (1.2 s) — and since they open one after
another, the ceremony climbs by itself.

On screen: the number and the aura change to the Gate's colour (orange, ember, crimson, bone,
gold), its name appears, and under the window meter a second meter shows the time it has left. At
the top, the tag says what the key will do: `GATE READY` (the first), `NEXT GATE` (the next) or
`BURN ON` (stoke the last one); while the Gates rest, it counts the rest down (`REST 7s`). If
the key fails, it says so in big letters:

| Text | Reason |
|---|---|
| `COMBO 14/20` | you're not at the top |
| `ON COOLDOWN` | less than 10 s since the Gates closed (8 with Ring General) |
| `GATE OF PULSE - x20!` | you opened the second Gate sacrificing 20 |
| `GATE OF BLOOD BURNS ON - x20!` | you stoked the world's last Gate |

## 3. The 3 tiers of your mechanic (they grow with the world)

| Tier | Unlocked by | What changes |
|---|---|---|
| **Awakened** | Wall of Flesh | Three Gates (Breath, Pulse, Blood). The whole chain is lost when the window runs out |
| **Deepened** | Plantera | **The Gate of Bone opens** (4th sacrifice: no knockback and no debuffs). **The Gates burn 25% stronger** (damage and speed). The window only **halves the chain**; +3 top and +1 s of window |
| **Perfected** | Moon Lord | **The Gate of Dusk opens** (5th sacrifice: when it closes it throws another Hook). **The Gates burn 75% stronger than when you awoke.** The chain keeps two thirds, **and at the top the window doesn't run**; +6 top and +2 s |

When Plantera and the Moon Lord die you'll see the **YOUR MECHANIC DEEPENS** banner with your
subclass's lesson.

## 4. The passive tree (Combo branch)

Raise it in order. The first eight (1-1-2-2-3-3-3-4):

- **Combo Instinct** and **Limit Breaker** (+1% melee damage per point each): your damage. It's a
  melee damage stat: open the inventory with the chain up and you'll see the fist's damage rise.
- **Adrenaline Rush** (+1.5 s of window), **Flow State** (+0.6% speed per point), **Perfect
  Rhythm** (+0.5% movement per point).
- **Rapid Blows** (crits and point-blank hits give +1 Combo), **Unbroken Chain** (+10 top),
  **Thousand Cuts** (you don't lose Combo when you take damage).

The eleven deep ones (2026-09-13; readjusted on 2026-09-17 after the Gates), costs
4-4-5-5-5-6-6-6-6-7-7:

| Node | Cost | What it does |
|---|---|---|
| **Counterpunch** | 4 | The first punch after taking a hit gives +3 Combo |
| **Follow-Through** | 4 | The Hook flies 50% farther and confuses whoever it launches for 2 s (bosses exempt) |
| **Second Wind** | 5 | Opening a Gate heals 1% of max life for every 10 Combo spent (max 5%) |
| **Sure Footing** | 5 | +1 s of window, and the window drains 30% slower when you stop hitting |
| **Open Stance** | 5 | **Gates last 25% longer** |
| **Relentless** | 6 | Opening a Gate leaves 10 Combo instead of spending it all |
| **Rope-a-Dope** | 6 | +8% damage reduction above half Combo |
| **One-Two** | 6 | Every third punch in a row on the same enemy gives +1 Combo |
| **Inner Gate** | 6 | **Gates are 25% stronger** (damage, attack speed and movement) |
| **Bare-Knuckle** | 7 | Point-blank punches give +1 more Combo |
| **Ring General** | 7 | The rest between Gates is two seconds shorter (8 s instead of 10) |

What changed on 2026-09-17 and why: the branch has twenty nodes like every branch (that's the
tree's shape), so the Gate nodes take the places the Gates had left weak. **Knockout** was folded
into Follow-Through (the Hook is the opening blow now, not the prize); **Haymaker** was retired (it
rewarded *holding* the chain at the top, with the keystone's own trigger and number, when a Gate
asks you to *spend* it); and Sure Footing's half about taking a hit was dead code (it required
Thousand Cuts, which already keeps the whole chain), so it now slows the drain, as promised when
the drain was accelerated.

**Keystone — Perpetual Motion (8):** at the top of your Combo, +15% melee damage, +10% speed and
+8% damage reduction. The full branch costs 88 points: more than you'll have, on purpose.

## 5. Fists by stage

Every fist has **a signature**: the one thing only it does. None of them touch Combo (that's the
subclass's job) and none repeats another fist's. The punch you throw is **that fist's hand** (each
with its own shape) and leaves its signature's trail.

| Stage | Fist | Damage | Signature | How |
|---|---|---|---|---|
| Start | Padded Fists | 8 | **Flurry:** every third punch that lands throws a free jab (½ damage) | 12 wood |
| Start | Iron Knuckles | 11 | **Pierce:** the punch goes through the first enemy and hits a second | 8 iron + 5 wood |
| Underground | Prospector's Gauntlets | 15 | **Gold Rush:** Midas for 5 s (they drop more coins when they die) | only in underground chests |
| Jungle | Thornfist Gauntlets | 17 | **Bramble:** Poison 6 s; every 4th punch on a poisoned enemy bursts into spores (70 px, ½ damage, poison) | 12 stingers + 6 spores + 2 vines (or Queen Bee) |
| Hellstone | Molten Knuckles | 20 | **Heat:** On Fire 4 s; every punch on a burning enemy heats the knuckles, +5% damage per charge up to +25% (they cool 2 s after the last hit) | 12 hellstone + 5 wood |
| Pre-HM close | Bloodfeast Gauntlets | 24 | **Feast:** 1 in 3 hits steals 2 life; under half the enemy's life, all of them; a kill heals 10 | drop only: Brain of Cthulhu (1/2) / Eater of Worlds |
| Promotion | Training Gauntlet | 34 (slow) | **Footwork:** every punch that lands gives Swiftness for 1.5 s | a gift when you become a Fighter |
| Early HM | Mythril Brawlers | 42 | **Icicles:** Frostburn 4 s; a punch on an enemy with Frostburn drops an icicle on it (1 in 2, 60% damage) | 12 mythril/orichalcum + 5 wood |
| Post-mechs | Hallowed Knuckles | 54 | **Radiance:** +12% crit; a critical punch bursts into light (100 px, 60% damage to everything around the enemy; since 2026-10-03 not to the enemy itself, which it hit twice) | 12 Hallowed + 8 Souls of Light |
| Post-Plantera (Eclipse) | Nightfall Gauntlets | 64 | **Eclipse:** Ichor 5 s; the punch's shadow jumps to the next enemy within 240 px (60% damage) | Broken Hero Sword (Mothron, post-Plantera Eclipse) + 12 Hallowed |
| Post-Golem | Plaguebringer Fists | 78 | **Contagion:** Venom 5 s; a venomed enemy that dies to punches infects everything within 120 px (40% damage, Venom) | 12 Chlorophyte + 6 Beetle Husk |
| Post-Moon Lord | Luminite Knuckles | 98 | **Gravity:** the knockback goes TOWARD you: every hit drags the enemy point-blank; once there, it barely moves | 12 Luminite bars + 5 solar fragments |
| Endgame | Eternal Fury | 116 | **Fury:** Shadowflame 4 s; every punch that lands stacks Fury (max 10): +3% attack speed per stack; it fades 1.5 s after the last hit | Luminite Knuckles + 6 of each fragment |

No fist touches Combo: the subclass does that. Pick by damage and by signature.

## 6. Armour — the Fighter's ladder (three sets, three identities)

And three **looks** (since 2026-09-17; before, the three hardmode sets were grey suits with
Steelbound's silhouette): **Ironknuckle** is the boxer — bare head with a two-tailed orange band,
a ribbed steel-blue chestplate, iron gauntlets and wrapped legs; **Ironchain** is the mail — a coif
and dark-iron mail with rust and a crimson spur; **Titanfist** is the titan — a violet Nullsteel
helm with the eyes bare, a gold guard over the jaw and a crest of three gold flames (the Gates
burning), pauldrons, a champion's belt in gold and greaves with a gold stripe. The accents follow
the Gates: orange (Breath), crimson (Blood), gold (Dusk).

1. **Steelbound** (pre-HM: 14/20 hellstone + leather; 23 def): +3 top and +1 s. Good for any
   Warrior.
2. **Ironknuckle** (Adamantite/Titanium + Souls of Night; 40 def) — *the chain*: +8 top and +2 s of
   window. More to build. From the moment you enter hardmode.
3. **Ironchain** (12/18/14 Hallowed + 8/10/8 Souls of Might; 53 def, lime rarity) — *the chain
   holds*: +6 top, **a hit taken costs you a quarter of your Combo instead of half**, and opening
   a Gate **gives you back a quarter** of what it spends. From Skeletron Prime (until 2026-09-13
   it was a second Adamantite set almost identical to Ironknuckle).
4. **Titanfist** (6/8/6 Beetle Husk + 8/12/10 Nullsteel + 6/8/6 Souls of Might; 72 def, cyan
   rarity) — *the finisher*, **the definitive pre-Moon Lord set**: +10 top, +2 s, **Gates last 25%
   longer** (since 2026-09-17: the definitive set touches the prize, not just the opening blow)
   **and burn 25% stronger** (since 2026-10-03), **and the Hook hits 50% harder and flies 4 tiles
   farther**. Pieces: +12% crit +6% damage / +18%
   damage +10% speed / +8% crit +12% movement. From Golem.

## 7. Accessories — the Combo family (it fuses into one)

- **Brawler's Wraps** (10 leather + 8 iron): +3 top, +0.75 s, +5% speed.
- **Chain Breaker** (Wraps + Warrior Emblem + 10 Hallowed): +8 top, +8% speed.
- **Endless Rhythm** (Wraps + Power Glove + 8 Souls of Might): +3 top, +3 s of window, +8% damage.
- **Unbroken Wraps** (Chain Breaker + Endless Rhythm + 8 Souls of Sight, Mythril anvil): **both in
  one slot** — +11 top, +3 s, +8% speed, +8% damage.
- **Iron Covenant** (Unbroken Wraps + Eternal Bulwark + 8 Luminite bars, Ancient Manipulator):
  **the whole family and the Warrior capstone in one hand** — +16 top, +4.5 s, +8% speed, +20%
  damage, +12 defense, plus what the Bulwark gave the Swordsman and the Guardian.
- **Rule:** a combined piece can't be equipped next to the ones it absorbed, and the Iron Covenant
  and the Sanguine Covenant can't be worn together (both contain the Bulwark).
- **Adrenaline Draught** (water + Daybloom + Blinkroot): +5 top and +2 s while it lasts.

## 8. Stats — what to raise

**Combo affinity**: it makes you a Fighter and gives +0.12% melee speed per point (up to 100).
After that, **Power** (+0.25% damage per point).

## 9. Pre-hardmode bosses — boss by boss

> There's no Finisher here yet, but **the Combo branch does work**: Combo Instinct and Limit Breaker
> give damage per point, Flow State speed, Unbroken Chain the top, Thousand Cuts keeps your chain
> when you take a hit. With the chain at the top, fists compete with swords; without a chain, they
> don't. The Combo accessories (Wraps, Chain Breaker…) count from now on too. The mod's ores by
> depth: **Soulstone** (surface/underground, set 8/14/11 bars) → **Animite** (10/16/13) →
> **Revenite** (deep caverns, 12/20/16). All three sets are good for any class.

| Boss | Fist | Armour | Accessories | How |
|---|---|---|---|---|
| **King Slime** | Iron Knuckles (11; 8 iron + 5 wood) | Soulstone or vanilla | Hermes Boots, Cloud in a Bottle, Shackle | It stands still between jumps: hit it **up close** and practise not dropping the chain; the small slimes are good for keeping it |
| **Eye of Cthulhu** | Prospector's Gauntlets (15; underground chests) or Iron Knuckles | Soulstone / Animite | + Band of Regeneration | It flies and charges: the punch has little reach, hit it on the turn after each charge, not chasing it |
| **Eater / Brain** | Thornfist Gauntlets (17; 12 stingers + 6 spores + 2 vines, or Queen Bee) | Animite | + Feral Claws | They drop the **Bloodfeast Gauntlets** (24, life steal; Brain 1/2, Eater on death). The Eater passes right by you: punches to the body |
| **Queen Bee** | Thornfist (17) or Bloodfeast (24) | Animite / Revenite | + Shark Tooth Necklace | When she charges horizontally it's your moment; clear the bees with punches without leaving her side |
| **Skeletron** | Bloodfeast (24) / Molten Knuckles (20; 12 hellstone + 5 wood) | Revenite | + Obsidian Shield | The hands come to you: hit them; the head only when it spins close. Bloodfeast's life steal makes up for the punishment of fighting up close |
| **Deerclops** | Bloodfeast / Molten | Revenite | + Fledgling Wings if you have them | Slow and standing: the fist's ideal scenario. Step out of its ice spikes and come back |
| **Prototype-01** (the mod's boss) | Bloodfeast (24) or Molten (20) | Revenite (the mod's pre-HM top) or **Steelbound** (23 def; its +3 top and +1 s of window already count) | Feral Claws, Cross Necklace, boots + balloon | **Summon:** Corrupted Soul Core — the Eternal sells it for 3 gold, or 2 Ancient Battery + 6 Energy Crystal + 10 Damaged Circuit. Three phases: hit it when it closes in, back off from the core when it pulses. **Loot:** Prototype Core, Soul Alloy, **Soulforged Sabre (30)** and the **Prototype Learning Module** (+5% EXP forever, one per character) |
| **Wall of Flesh** 🔓 | **Bloodfeast (24)** with the chain at the top (+40% with Combo Instinct and Limit Breaker) hits like the **Soulforged Sabre (30)**, which is a sword and doesn't build Combo; if your chain keeps getting split, the sword | Steelbound or Revenite | Wings, Feral Claws, Rage and Lifeforce potions | Build the bridge. When it dies, if your dominant affinity is Combo and you're level 20: **you become a Fighter**, get the **Training Gauntlet (34)** and your Combo **awakens** |

## 10. Hardmode bosses — boss by boss

> Now besides the Combo damage you have **the Gates**, and the chain learns to hold at Plantera and
> the Moon Lord. **Golden rule:** sacrifice at the top with the boss in the Hook's reach; inside the
> Gate punch nonstop up to the top again and sacrifice again to open the next one on top; when they
> close they rest 10 s: hold the chain at the top (its damage still counts) and start again as soon
> as the rest is over. The mod's HM ores: **Wraithite** (caverns) →
> **Aetherium** → **Nullsteel** (near the underworld), all with a set and a bar.

| Boss | Fist | Armour | Accessories | How |
|---|---|---|---|---|
| **Queen Slime** | Training Gauntlet (34) → **Mythril Brawlers (42)** (12 mythril/orichalcum + 5 wood) | Wraithite → **Ironknuckle** as soon as you have Adamantite/Titanium (12/18/14 bars + Souls of Night; 40 def, +8 top, +2 s) | **Brawler's Wraps** (10 leather + 8 iron), Wings, boots | Her crystals and minions are free chain. She lands between jumps: open the Gate there with the Hook |
| **The Twins** | Mythril Brawlers (42) | Ironknuckle | Wraps, Mechanical Glove, Cross Necklace (hits taken split the chain: iframes are worth double) | The Fighter's worst boss: they fly. Hit Spazmatism when it charges (it comes on top of you by itself); leave Retinazer for last. Open the Gate when one passes close, with the Hook aimed at it |
| **The Destroyer** | Mythril Brawlers | Ironknuckle | Wraps, Ankh Shield in progress | The Fighter's best boss: every segment that passes is a punch, the chain never drops. Take it to the top and **open Gate after Gate with the Hook at the head**; the impact splashes the segments close by |
| **Skeletron Prime** | Mythril → with Hallowed, **Hallowed Knuckles (54)** (12 Hallowed + 8 Souls of Light) | Ironknuckle → once Prime falls, **Ironchain** (12/18/14 Hallowed + 8/10/8 Souls of Might; 53 def): a hit costs you a quarter of the chain and opening a Gate gives a quarter back | **Chain Breaker** (Wraps + Warrior Emblem + 10 Hallowed) and **Endless Rhythm** (Wraps + Power Glove + 8 Souls of Might) | The arms come to you: they're chain. The head spins close in its spin phase: that's the Gate |
| **Prototype-02** (the mod's boss) | Hallowed Knuckles (54) | Ironchain | **Unbroken Wraps** (Chain Breaker + Endless Rhythm + 8 Souls of Sight): both in one slot | **Summon:** Awakened Soul Core (6 Prototype Core + 3 Souls of Might, Sight and Fright). It drops the **Soulforged Greatsaber (70)**: a sword without Combo, the highest raw DPS until Plaguebringer — good against flying bosses where Combo doesn't pay |
| **Plantera** 🔓 | Hallowed Knuckles (54) | Ironchain | Unbroken Wraps, Charm of Myths | A big arena. In phase 1 she follows you at fist pace: top and Gate. In phase 2 her tentacles are chain. When she dies the **Gate of Bone** opens (4th sacrifice), the Gates burn 25% stronger, the window only halves the chain (+3 top, +1 s) and you'll see the **DEEPENED** banner |
| **Golem** | With the Eclipse (Mothron, post-Plantera), **Nightfall Gauntlets (64)** (Broken Hero Sword + 12 Hallowed) | Ironchain → with its Beetle Husks, **Titanfist** (6/8/6 Husk + 8/12/10 Nullsteel + 6/8/6 Souls of Might; 72 def): Hook ×1.5 and +4 tiles, Gates +25% time and power | Unbroken Wraps, Fire Gauntlet | Standing and slow: the other boss made for you. Punches to the body, a Gate at every top. Its loose fists are extra chain |
| **Duke Fishron** | **Plaguebringer Fists (78)** (12 Chlorophyte + 6 Beetle Husk) | Titanfist | Wings are a must, Master Ninja Gear (the dash puts you close), Frozen Turtle Shell | Hard: it charges and leaves. Hit it on its charges (it passes over you), open the Gate when it climbs back from below. Rope-a-Dope and Sure Footing pay here |
| **Empress of Light** | Plaguebringer (78) | Titanfist | Ankh Shield, Master Ninja Gear, Star Veil | By day it's suicide for a brawler; at night, hit her on her horizontal passes and save the Gate for when she stands still casting |
| **Lunatic Cultist** | Plaguebringer (78) | Titanfist | The full kit | He stands still between attacks: top + Gate. Careful with the clone: don't hit it |
| **Moon Lord** 🔓 | Plaguebringer (78); **Luminite Knuckles (98)** and **Eternal Fury (116)** are post-ML | Titanfist | **Eternal Bulwark** (Soul of Steel + Avenger Emblem + 12 Luminite bars) → **Iron Covenant** (Unbroken Wraps + Bulwark + 8 Luminite): the whole family in one hand | The hands and the head open their eye at intervals: punches to the open eye, a Gate when it closes and you're close. When he dies the **Gate of Dusk** opens (5th sacrifice), the Gates burn 75% stronger than when you awoke, the window doesn't run at the top and the chain keeps two thirds (+6 top, +2 s), banner **PERFECTED** |

## 11. Common mistakes

- ❌ **Combo won't go past 20** → without Unbroken Chain or accessories the top is 20; and without
  fists there's no chain.
- ❌ **The Q does nothing** → read the text: `COMBO 14/20` (you're not at the top: the Gate asks for
  the whole chain) or `ON COOLDOWN` (the Gates closed less than 10 s ago).
- ❌ **I lose the chain on every hit I take** → Thousand Cuts (keeps it) or Ironchain (you lose a
  quarter).
- ❌ **The window runs out while I reposition** → Endless Rhythm / Unbroken Wraps (+3 s),
  Adrenaline Rush, Sure Footing (+1 s and the drain 30% slower); from Plantera on the window only
  halves the chain.
