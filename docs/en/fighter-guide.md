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

(The numbers, the recipes and what each one does come out of the game, as of 0.12. **Left** and
**right** are the clicks; **hold** is keeping the button down.)

| When | Weapon | Damage | What it does | How to get it |
|---|---|---|---|---|
| From the start | **Padded Fists** | 8 | Fist, elbow, flying knee; every third punch throws a free jab | 12 Wood |
| From the start | **Iron Knuckles** | 11 | **Left:** The punch goes through one foe into the next. **Hold left** standing still: up to 3 breaths, one huge punch | **Padded Fists** + 8 Iron/Lead Bar |
| From the start | **Prospector's Gauntlets** | 15 | **Left:** Foes drop more coins. **Right:** Toss a coin; punch near it and the blow leaps coin to coin | Chests underground, or dropped by Undead Miner (12.5%) |
| The evil biome, the jungle, the Underworld | **Thornfist Gauntlets** | 17 | **Left:** Poison; every fourth punch on it bursts spores. **Right:** Leap onto a foe and climb it | 1 Thorn Chakram + 2 Vine, or dropped by Queen Bee (33.3%) |
| The evil biome, the jungle, the Underworld | **Molten Knuckles** | 20 | **Left:** Fire; punching a burning foe heats the knuckles. **Hold left** to rain blows, let go for the uppercut | **Iron Knuckles** + 10 Hellstone Bar |
| The evil biome, the jungle, the Underworld | **Bloodfeast Gauntlets** | 24 | **Left:** Some hits sip life, and every hit does below half health. **Right:** Grab a foe, chew it and throw it | Dropped by Eater / Brain (50%) |
| Early hardmode | **Training Gauntlet** | 34 | **Left:** Every punch quickens you. **Right:** Slip back untouched; the next punch is a counter | Your gift when you awaken (the Eternal sells one too) |
| Early hardmode | **Mythril Brawlers** | 42 | **Left:** Frostburn, and icicles that fall on the frozen. **Right:** Punch the ground: a row of ice runs ahead | **Molten Knuckles** + 10 Mythril/Orichalcum Bar |
| After the mechanical bosses | **Hallowed Knuckles** | 54 | Crits burst into light; click as the fist glints for an exact flash | **Mythril Brawlers** + 1 Pwnhammer + 10 Hallowed Bar |
| After Plantera | **Nightfall Gauntlets** | 64 | Ichor; your shadow stands behind the foe and throws every punch again | **Hallowed Knuckles** + 1 Broken Hero Sword + 6 Hallowed Bar, or dropped by Mothron (25%) |
| After Plantera | **Plaguebringer Fists** | 78 | Venom; touch five points and the figure bursts for 390% | **Thornfist Gauntlets** + 1 Chlorophyte Warhammer + 6 Beetle Husk, or dropped by Plantera (33.3%) |
| After the Moon Lord | **Luminite Knuckles** | 98 | **Left:** The punch pulls foes in. **Right:** The punch pushes: do both to one foe and the two collide | **Nightfall Gauntlets** + 1 Solar Eruption + 10 Luminite Bar |
| After the Moon Lord | **Eternal Fury** | 116 | Shadowflame; every punch stacks Fury, and at ten you have six more arms | **Plaguebringer Fists** + **Luminite Knuckles** + 4 Solar Fragment + 4 Vortex Fragment + 4 Nebula Fragment + 4 Stardust Fragment |

## 6. Armour — the Fighter's ladder (three sets, three identities)

**Armour:** a ladder: each of your sets **is made from the one before**. The pieces serve any
Warrior; the bonus of all three, from the second set on, only works as a Fighter. The six made of
the mod's metals (Soulstone, Animite, Revenite, Wraithite, Aetherium and Nullsteel) serve **any
class**:

| When | Set | Defense | The pieces | With all three | Made of |
|---|---|---|---|---|---|
| From the start | **Soulstone** | 10 | +2% critical chance / +2% damage / +5% movement speed | +6% damage for your Soul's class | 33 Soulstone Bar |
| From the start | **Animite** | 16 | +4% critical chance / +4% damage / +8% movement speed | +10% damage for your Soul's class, and +2 defense | the Soulstone set + 27 Animite Bar |
| The evil biome, the jungle, the Underworld | **Steelbound** | 23 | +5% melee critical strike chance / +7% melee damage / +6% melee speed and movement speed | +3 max Combo, and the Combo window lasts 1 second longer | 50 Hellstone Bar + 20 Leather |
| The evil biome, the jungle, the Underworld | **Revenite** | 22 | +6% critical chance / +6% damage / +10% movement speed | +14% damage and +5% crit for your Soul's class, and +4 defense | the Animite set + 33 Revenite Bar |
| Early hardmode | **Ironknuckle** | 40 | +6% melee speed / +10% melee damage and +6% melee speed / +6% melee critical strike chance and +10% movement speed | Combo caps 8 higher and lasts 2s longer | the Steelbound set + 31 Adamantite/Titanium Bar + 20 Soul of Night |
| Early hardmode | **Wraithite** | 36 | +6% critical chance / +7% damage / +3% crit and +10% movement speed | +16% damage for your Soul's class, and +4 defense | 48 Wraithite Bar |
| Early hardmode | **Aetherium** | 46 | +8% critical chance / +9% damage / +4% damage and +12% movement speed | +22% damage and +6% crit for your Soul's class, and +6 defense | the Wraithite set + 33 Aetherium Bar |
| After the mechanical bosses | **Ironchain** | 53 | +8% melee critical strike chance / +10% melee damage / +10% melee speed and +8% movement speed | +6 max Combo; a hit taken costs a quarter of your Combo instead of half, and a sacrifice gives back a quarter of the Combo it spends | the Ironknuckle set + 31 Hallowed Bar + 26 Soul of Might |
| After the mechanical bosses | **Nullsteel** | 58 | +10% critical chance / +12% damage / +5% damage and +14% movement speed | +30% damage and +10% crit for your Soul's class, and +8 defense | the Aetherium set + 40 Nullsteel Bar |
| After Golem | **Titanfist** | 72 | +12% melee critical strike chance and +6% melee damage / +18% melee damage and +10% melee speed / +8% melee critical strike chance and +12% movement speed | +10 max Combo and a 2s longer window. Your gates stay open 25% longer and burn 25% stronger; the Hook hits 50% harder and reaches 4 tiles further | the Ironchain set + 14 Beetle Husk + 21 Nullsteel Bar + 20 Soul of Might |

## 7. Accessories — the Combo family (it fuses into one)

**Accessories -- the Combo family:** they fuse, and a fused piece gives what its parts gave in **one
slot** plus a gift of its own (and is not worn beside what it absorbed). The table ends with the
ones that serve your whole class:

```
Brawler's Wraps ─┬─ Chain Breaker ───┐
                 └─ Endless Rhythm ──┴─ Unbroken Wraps ─┐
Eternal Bulwark ────────────────────────────────────────┴─ Iron Covenant
```

| Accessory | What it does | Made of |
|---|---|---|
| **Brawler's Wraps** | +3 max Combo and a longer window before it drops | 10 Leather + 8 Iron/Lead Bar |
| **Chain Breaker** | +8 max Combo. A bigger ceiling means a bigger payoff at the top | **Brawler's Wraps** + 1 Warrior Emblem + 10 Hallowed Bar |
| **Endless Rhythm** | The Combo window runs 3 seconds longer -- reposition and dodge without dropping your chain | **Brawler's Wraps** + 1 Power Glove + 8 Soul of Might |
| **Unbroken Wraps** | +11 max Combo and a 3s longer Combo window, +8% melee speed, +8% melee damage | **Chain Breaker** + **Endless Rhythm** + 8 Soul of Sight |
| **Iron Covenant** | +16 max Combo and a 4.5s longer Combo window, +8% melee speed, +20% melee damage, +12 defense. Crimson Trail floods in 30% faster; your aura hits 20% harder and reaches 15% further | **Unbroken Wraps** + **Eternal Bulwark** + 8 Luminite Bar |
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

> The Iron Covenant and the Sanguine Covenant are not worn together: both contain the Bulwark. And
> the **Adrenaline Draught** (water + Daybloom + Blinkroot) gives +5 max Combo and +2 s while it
> lasts.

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

| Boss | Weapons | Armour | Accessories | How |
|---|---|---|---|---|
| **King Slime** | Padded Fists (8), Iron Knuckles (11) | Soulstone (10) | Brawler's Wraps, Soul of Steel, Hermes Boots, Cloud in a Bottle | It stands still between jumps: hit it then, and clear the small slimes |
| **Eye of Cthulhu** | Prospector's Gauntlets (15), Iron Knuckles (11) | Animite (16) | Brawler's Wraps, Soul of Steel, Band of Regeneration, Shackle | It comes to you: hit it on the turn after each charge |
| **Eater / Brain** | Thornfist Gauntlets (17), Prospector's Gauntlets (15) | Animite (16) | Brawler's Wraps, Soul of Steel, Feral Claws | Eater: stand where its body passes. Brain: the Creepers first |
| **Queen Bee** | Bloodfeast Gauntlets (24), Thornfist Gauntlets (17) | Revenite (22) | Brawler's Wraps, Soul of Steel, Feral Claws, Shark Tooth Necklace | She charges in a straight line: jump, and hit her as she passes |
| **Skeletron** | Bloodfeast Gauntlets (24), Molten Knuckles (20) | Steelbound (23) | Brawler's Wraps, Soul of Steel, Feral Claws, Obsidian Skull | The hands first, then the head. Finish before dawn |
| **Deerclops** | Bloodfeast Gauntlets (24), Molten Knuckles (20) | Steelbound (23) | Brawler's Wraps, Soul of Steel, Obsidian Shield | Stay close: far from everyone it cannot be hurt. Step out of the ice spikes |
| **Prototype-01** | Bloodfeast Gauntlets (24), Molten Knuckles (20) | Steelbound (23) | Brawler's Wraps, Soul of Steel, Obsidian Shield, Lightning Boots | It copies YOUR class. Its attacks come in order, then it rests with the core bare: hit then |
| **Wall of Flesh** | Bloodfeast Gauntlets (24), Molten Knuckles (20) | Steelbound (23) | Brawler's Wraps, Chainbound Pauldron, Rage and Ironskin Potions | A long bridge across the Underworld, and never stop walking |

**How to call Prototype-01:** with the **Corrupted Soul Core**. The Eternal sells it for 3 gold once
you carry a class Soul, or it is made at an anvil (2 Ancient Battery + 6 Energy Crystal + 10 Damaged
Circuit). It is **four bosses in one**: it takes the form of YOUR Soul, so to you it comes with a
sword in its hand, like a Warrior. Its attacks always come **in the same order**, and at the end it
rests **with its core bare**: that is your moment.

**What it drops:** Prototype Cores, Soul Alloy, the Soulforged Sabre, the accessory of its form (for
you, the **Chainbound Pauldron**) and the **Prototype Learning Module**, which gives **+5%
experience forever** (one per character).

## 10. Hardmode bosses — boss by boss

> Now besides the Combo damage you have **the Gates**, and the chain learns to hold at Plantera and
> the Moon Lord. **Golden rule:** sacrifice at the top with the boss in the Hook's reach; inside the
> Gate punch nonstop up to the top again and sacrifice again to open the next one on top; when they
> close they rest 10 s: hold the chain at the top (its damage still counts) and start again as soon
> as the rest is over. The mod's HM ores: **Wraithite** (caverns) →
> **Aetherium** → **Nullsteel** (near the underworld), all with a set and a bar.

| Boss | Weapons | Armour | Accessories | How |
|---|---|---|---|---|
| **Queen Slime** | Training Gauntlet (34), Mythril Brawlers (42) | Ironknuckle (40) | Brawler's Wraps, Wings, Warrior Emblem | She lands between jumps: that is your moment. At half life she flies |
| **The Twins** | Mythril Brawlers (42) | Ironknuckle (40) | Brawler's Wraps, Wings, Cross Necklace | One at a time: Spazmatism comes close by itself |
| **The Destroyer** | Mythril Brawlers (42), Hallowed Knuckles (54) | Ironknuckle (40) | Chain Breaker, Wings, Power Glove | Every segment that passes is a hit. Its probes drop hearts |
| **Skeletron Prime** | Hallowed Knuckles (54) | Ironchain (53) | Chain Breaker, Endless Rhythm, Wings, Warrior Emblem | Go for the head, the arms can wait. Only at night |
| **Prototype-02** | Hallowed Knuckles (54) | Ironchain (53) | Unbroken Wraps, Avenger Emblem, Mechanical Glove | Woken with the Awakened Soul Core, once the 3 mechanical bosses are down |
| **Plantera** | Hallowed Knuckles (54) | Ironchain (53) | Unbroken Wraps, Mechanical Glove, Charm of Myths | Dig a wide arena in the underground jungle before you break the bulb |
| **Golem** | Nightfall Gauntlets (64), Plaguebringer Fists (78) | Ironchain (53) | Unbroken Wraps, Fire Gauntlet, Ankh Shield | It barely moves: stay on it, and jump its fists |
| **Duke Fishron / Empress of Light** | Plaguebringer Fists (78), Nightfall Gauntlets (64) | Titanfist (72) | Unbroken Wraps, Celestial Stone, Master Ninja Gear | Duke: on the beach, hit him as he charges. Empress: only at night |
| **Lunatic Cultist + Pillars** | Plaguebringer Fists (78), Nightfall Gauntlets (64) | Titanfist (72) | Unbroken Wraps, Celestial Shell, Ankh Shield | Never hit his copies. Then the 4 Pillars: kill their armies to drop the shields |
| **Moon Lord** | Plaguebringer Fists (78) | Titanfist (72) | Unbroken Wraps, Celestial Shell, Ankh Shield | Hit each eye while it is open: the hands, the head, then the core |
| **After the Moon Lord** | Luminite Knuckles (98), Eternal Fury (116) | Titanfist (72) | Eternal Bulwark, Iron Covenant | Luminite and the Pillars' fragments make your last pieces |

**How to call Prototype-02:** with the **Awakened Soul Core**. In hardmode the Eternal sells it for
12 gold, or it is made from 6 Prototype Core + 3 Soul of Might + 3 Soul of Sight + 3 Soul of Fright.
It drops the Refined Prototype Core and the Soulforged Greatsaber.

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
