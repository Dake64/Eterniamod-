# Gunslinger guide

A complete guide to playing the Gunslinger from scratch, as if you were watching a video of how it
is played. Every number comes from the code as of this guide; if the balance changes, check them.

> Status on 2026-12-05: **FINISHED (out in 0.9)**, rebuilt from the ground up on the owner's idea
> -- **weak points** -- and balanced in simulated fights; whatever needs fixing, the people who play
> it will say. It was the **Gunner** up to 0.8: it ran on **Momentum** and a **Dead Eye** that went off
> by itself. Saves locked as a Gunner wake as a Gunslinger.

---

## 1. What you are

The Gunslinger **does not hit harder: it hits where it matters.** Some foes carry **weak points**
only you can see -- a zone and a **verb** -- and your bullet, if it crosses one, does that verb: it
shatters their armour, cuts an attack, cripples them, disarms them, exposes them. Your identity is:
**read the foe -> pick the point -> shoot at the right moment -> and, with the Q, DEAD EYE: a bullet
that flies to the point by itself and hits five times as hard.**

- **The weak points** (§4): coloured rhombuses on the foe, one colour per verb. Your bullet does
  them if **its line** crosses them; that bullet is a crit, and the point **scars** for 6 s.
- **Dead Eye** (§5): the Q picks the point nearest your cursor; your next shot flies to it, does its
  verb in full and **hits x5** (x6 after the Moon Lord). It is your decisive shot.
- **The gun families** (§6): pistols, rifles, shotguns and hoses read the points differently.
- **Three tiers** (§7): one fixed point; after Plantera, several and in layers; after the Moon Lord,
  **windows** that open when the foe shoots, and the **COUNTERSHOT**.
- On promotion you also get a flat **+12% ranged attack speed** and **+8% ranged damage**.
- You see it all: over your head, **six bullets** (Dead Eye recharging) with **WEAK POINT I/II/III**,
  and above them **DEAD EYE READY x5**, **SHOT CALLED** or the seconds it still needs.

## 2. How you become a Gunslinger

**Before hardmode you are NOT a Gunslinger** -- you are a base Ranger. You become one by **killing
the Wall of Flesh at level 20**, and the subclass is decided by your **highest affinity** among the
Ranger's (Energy, Bow, **Gun**, Music).

- To come out a Gunslinger, your **Gun affinity** must be the highest: raise it with the **Gun
  branch** of the tree.
- Before the Wall, talk to the **Eternal -> "Read my soul"**: it tells you where you are headed.
- On promotion you get the **Training Pistol** (38 / 18 t) and **250 musket balls**.
- The weak points and Dead Eye come with the promotion; the mod's guns are yours before it.

## 3. ⚙️ Required setup (do not skip it)

tModLoader **does not bind the keys automatically**. Go to `Esc -> Controls` and check:

- **"Class Skill"** -- Dead Eye. If it is blank, bind a key (Q, for example). *(Everyone's #1
  mistake.)*

The **P** key opens your menu (Soul / Stats / Passives / Codex in tabs).

## 4. The weak points

**The five rules:**

1. **Only you see them.** They are drawn on the foe: a **rhombus with four ticks** at its corners
   and its verb's shape inside. The **six nearest your cursor** shine; the rest are faint dots.
2. **A point = a zone + a verb.** A verb always has the same colour and shape.
3. **Hitting it does the verb**, and **that bullet is a crit** (a glassy "ting" and the word).
4. **Scar:** the point closes for **6 s** on that foe, for every player (it turns grey and small, and
   grows back). Fire rate multiplies nothing: **when** you hit is what matters.
5. **The bullet's line decides**, not its first pixel: its course is carried on through the foe, so
   a core in the middle **can** be hit. Points are 2 tiles across at least.

**The verbs:**

| Verb | Colour / shape | On a common foe | On a boss (caps) |
|---|---|---|---|
| **SHATTER** | 🟡 ◆ | **everyone's** hits ignore 50% of its defense, 6 s | 25%, 5 s at most |
| **INTERRUPT** | 🔵 ✕ | it freezes 0.75 s and what it shoots is cut for 1 s | cuts **that part's** volley 0.75 s; once every **20 s** a part |
| **CRIPPLE** | 🟢 ▼ | −40% movement, 4 s; fliers sink | −10%, 3 s |
| **DISARM** | 🟠 ⊘ | what it shoots is cut for 4 s | — |
| **EXPOSE** (from Plantera) | 🔴 ● | it takes 15% more from **everyone**, 4 s | +8% |
| **RUPTURE** | 🟣 ★ | it bursts on its neighbours: a 6-tile blast (2x the bullet) and its poison (Ichor, Frostburn...) | — |

**Situational:** some points only count **from behind** (an armour strap: get round it), **in the
air** (a Mimic's lid: while it leaps) or **wounded** (a Prototype's core: under half its life).

> In multiplayer your verbs serve everyone: a shattered or exposed foe takes more from your allies,
> an interrupted or disarmed one stops shooting at them. You are the party's tactical shooter.

## 5. The Q -- DEAD EYE

- The Q picks the **open weak point nearest your cursor** (within 10 tiles of it; the foe within 60
  of you). With none: **NO WEAK POINT**, and nothing is spent.
- Your **next shot within 2 s** is a **called shot**: the bullet flies to that point by itself, does
  its verb **in full** (even from a hose) and **hits x5** (x6 after the Moon Lord).
- The key rests **10 s** (8 after Plantera, 6 after the Moon Lord), **never under 4 s**. The gear and
  the branch shorten it.
- Use it **the moment it is ready**, on the point that matters most: against a boss it is most of
  your extra damage.

## 6. The gun families

| Family | How it reads the points |
|---|---|
| **Pistols and revolvers** | Full verb. A shot **after half a second without firing** sees the point 50% bigger: shoot, pause, shoot. |
| **Rifles** | The verb lasts 50% longer, and from Plantera the bullet does **every point it lines up**. |
| **Shotguns** | One or two pellets on a point: half a verb. **Three or more of one blast: POINT BLANK**, the verb 50% longer. |
| **Hoses** (SMGs, miniguns) | Half a verb; Dead Eye gives them the full one. |

Vanilla guns classify themselves: the shotguns by name (Boomstick, Shotgun, Tactical Shotgun, Onyx
Blaster, Quad-Barrel), **9 ticks or less** = hose, **30 or more** = rifle, the rest pistols. Dead Eye
hits the bullet x5: **the bigger the bullet, the more it is worth** -- pistols and rifles are your
guns; hoses gain less from it.

## 7. The 3 tiers of your mechanic (they grow with the world)

| Tier | When | What changes |
|---|---|---|
| **WEAK POINT I** | On awakening (the Wall) | One point per foe, fixed and sometimes situational. Shatter, Interrupt, Cripple, Disarm and Rupture. |
| **WEAK POINT II** | When **Plantera** dies | **Several points** per foe: you choose. **Layers:** breaking one reveals another (the Paladin's shield -> his head). **Expose** arrives. Rifles align two points. Dead Eye rests 8 s; your verbs last 1 s longer and your scars 15% shorter. |
| **WEAK POINT III** | When the **Moon Lord** dies | The Interrupt points of a foe that shoots become **WINDOWS**: they open (0.8 s) every time it shoots, with a **closing ring**. A hit inside interrupts; a hit **as the ring touches the point** (the ring turns gold) is a **COUNTERSHOT**: the attack blows up on it (3x the bullet, on it and its neighbours; 5x on a boss), its projectiles in flight vanish, and it is **BROKEN** for 2 s (frozen, no defense; a boss does not freeze and loses half, 3 s). Dead Eye hits x6 and rests 6 s; your verbs last 2 s longer and your scars 30% shorter. |

> 🔔 When Plantera (and later the Moon Lord) dies, about two seconds later the Awakening ceremony
> plays again with **YOUR MECHANIC DEEPENS** and what you gained.

## 8. The passive tree (Gun branch)

Nineteen chained nodes and the keystone. Each gives **a bonus for any Ranger** and **a turn of the
weak points for the Gunslinger**:

| Node | Cost | Any Ranger | The Gunslinger |
|---|---|---|---|
| **Quick Trigger** | 1 | +4% ranged attack speed | Dead Eye rests 1 s less |
| **Rapid Chamber** | 1 | +8% ranged attack speed | a pistol shot is "calm" after 1/3 s of silence, not 1/2 |
| **Deadshot** | 2 | +12% ranged crit | Dead Eye picks from 15 tiles of the cursor (not 10) and waits 3 s for your shot (not 2) |
| **Hair Trigger** | 2 | +8% ranged attack speed | points look 15% bigger to your bullets |
| **Bullet Storm** | 3 | +12% ranged damage | two pellets of one blast are POINT BLANK already |
| **Full Auto** | 3 | +8% ranged attack speed | a hose does 3/4 of a verb, not half |
| **Armor Piercing** | 3 | +5 armor penetration | Shatter ignores 65% of the defense, not 50% (a boss, 25%) |
| **Executioner** | 4 | +10% ranged crit | Interrupt freezes 50% longer |
| **Hamstring** | 4 | +6% ranged damage | Cripple slows 55%, not 40% |
| **Trick Shot** | 4 | +4% ranged crit | **any** gun does every point it lines up |
| **Steady Aim** | 5 | +4 defense | all your verbs last 15% longer |
| **Second Wound** | 5 | +5 armor penetration | your points scar 25% shorter |
| **Powder Keg** | 5 | +5% ranged damage | Rupture reaches 50% farther and hits 50% harder |
| **Marked for Death** | 6 | +20 max life | Expose gives +25%, not +15% (a boss, 8%) |
| **Jammed** | 6 | +5 armor penetration | Disarm cuts 6 s, not 4 |
| **Dead Man's Hand** | 6 | +5% ranged damage | the called shot's verb lasts twice as long |
| **Ricochet** | 7 | +4% ranged crit | once a second, the bullet that does a verb ricochets to the nearest open point of another foe (20 tiles) |
| **Hammer Back** | 7 | +20 max life | the last 20 ticks of a window are the COUNTERSHOT, not 12 |
| **High Noon** | 7 | +5% ranged damage | a COUNTERSHOT hits 50% harder and BROKEN lasts 1 s longer |
| **NO BLIND SPOT** (keystone) | 8 | — | every Interrupt and every COUNTERSHOT you land **readies Dead Eye** (a boss still rests 20 s a part) |

(The first eight keep the Gunner's names: whoever bought them keeps them. The keystone was
**TRIGGER DISCIPLINE** -- +28% fire rate for −14% damage --: whoever had it gets their 5 points back,
and the branch's filler nodes are refunded too.)

## 9. Stats -- what to raise

**Gun affinity first** (it decides the subclass and gives fire rate). Then **Power** (+0.25% damage a
point: it multiplies every bullet, **and the Dead Eye shot with them**), **Precision** (crit: the
called shot and every bullet that crosses a point already crit, the rest do not) and **Vitality** (you
stand and aim). **Focus does nothing**: it is mana.

## 10. Guns by stage -- the arsenal

Every gun sits at **0.92x to 0.96x** the vanilla bullet gun of its stage (same bullet), and each has
its own **signature**:

(The numbers, the recipes and what each one does come out of the game, as of 0.12. **Left** and
**right** are the clicks; **hold** is keeping the button down.)

| When | Weapon | Damage | What it does | How to get it |
|---|---|---|---|---|
| From the start | **Rattler SMG** | 5 | **Left:** Suppression: one bullet in five poisons. **Right:** The viper strikes and stays on its foe | 14 Iron/Lead Bar + 10 Gel |
| From the start | **Twin Derringer** | 7 | **Left:** Pistols: the left gun. Fire them in turn to speed up. **Right:** The right gun | **Scrap Pistol** + 1 Flintlock Pistol + 6 Silver/Tungsten Bar |
| From the start | **Scrap Pistol** | 9 | **Left:** Pistol: 8 rounds, and empty it is thrown and bursts. **Right:** Throw it now | 8 Iron/Lead Bar + 5 Wood |
| The evil biome, the jungle, the Underworld | **Chatterbox** | 9 | **Left:** Shotgun: whoever is at its mouth is bitten. **Right:** Both Barrels: 8 pellets | 1 Boomstick + 8 Gold/Platinum Bar + 1 Illegal Gun Parts |
| The evil biome, the jungle, the Underworld | **Hellfire Repeater** | 58 | **Left:** Rifle: fire on every bullet. **Right:** Throw the lever: a ring of fire and a stronger shot | 1 Musket/The Undertaker + 10 Hellstone Bar |
| Early hardmode | **Autoloader** | 12 | **Left:** Shotgun: 5 pellets, 7 in the air. **Right:** The blast throws you the other way, twice | **Chatterbox** + 1 Shotgun + 6 Adamantite/Titanium Bar + 8 Soul of Light |
| Early hardmode | **Training Pistol** | 38 | **Left:** Pistol. **Right:** Duel: when the watch snaps, DRAW for 600% | Your gift when you awaken (the Eternal sells one too) |
| Early hardmode | **Mythril Ripper** | 66 | **Left:** Revolver: weak points look 30% bigger. **Right:** Fan every round at once | **Twin Derringer** + 1 Phoenix Blaster + 6 Mythril/Orichalcum Bar + 6 Soul of Light |
| After the mechanical bosses | **Twin Vortex SMG** | 13 | **Left:** Suppression: two guns, and one covers your back. **Right:** Gun kata: every way at once | **Rattler SMG** + 1 Minishark + 8 Hallowed Bar + 8 Soul of Sight |
| After the mechanical bosses | **Suppressor** | 56 | Pistol: stop firing and you fade; the shot out of the shadow hits 500% | **Mythril Ripper** + 8 Hallowed Bar + 8 Soul of Night |
| After the mechanical bosses | **Frost Sweeper** | 18 | **Left:** Shotgun: six pellets of frost. **Right:** A wall of ice; blast it and it flies on | **Autoloader** + 8 Hallowed Bar + 8 Soul of Might + 30 Ice Block |
| After the mechanical bosses | **Chlorophyte Autogun** | 86 | **Left:** Rifle: weak points burst into spores. **Right:** Plant a flower that shoots with you | **Hellfire Repeater** + 12 Chlorophyte Bar |
| After Plantera | **Spectral Shredder** | 145 | **Left:** Rifle: bullets pass through walls. **Right:** Leave your ghost; again to change places | **Chlorophyte Autogun** + 10 Spectre Bar |
| After Golem | **Storm Minigun** | 25 | **Left:** Suppression: a storm gathers over you; whole, let go for 1400%. **Right:** Turn the barrels | Dropped by Martian Saucer (25%) |
| After Golem | **Vortex Ripper** | 180 | **Left:** Rifle: very fast bullets. **Right:** Stasis: up to 9 stop in the air, then all fly | **Spectral Shredder** + 1 Vortex Beater |
| After the Moon Lord | **Singularity Barrage** | 43 | **Left:** Suppression: cannons open in the air behind you, 5 at most. **Right:** They collapse at the cursor | **Twin Vortex SMG** + 14 Luminite Bar + 12 Vortex Fragment |

Vanilla's serve too (the Handgun, the Venus Magnum and the Sniper Rifle are fine pistols and rifles
for Dead Eye).

## 11. Armour and accessories

**Armour:** a ladder: each of your sets **is made from the one before**. The pieces serve any
Ranger; the bonus of all three, from the second set on, only works as a Gunslinger. The six made of
the mod's metals (Soulstone, Animite, Revenite, Wraithite, Aetherium and Nullsteel) serve **any
class**:

| When | Set | Defense | The pieces | With all three | Made of |
|---|---|---|---|---|---|
| From the start | **Soulstone** | 10 | +2% critical chance / +2% damage / +5% movement speed | +6% damage for your Soul's class | 33 Soulstone Bar |
| From the start | **Animite** | 16 | +4% critical chance / +4% damage / +8% movement speed | +10% damage for your Soul's class, and +2 defense | the Soulstone set + 27 Animite Bar |
| The evil biome, the jungle, the Underworld | **Revenite** | 22 | +6% critical chance / +6% damage / +10% movement speed | +14% damage and +5% crit for your Soul's class, and +4 defense | the Animite set + 33 Revenite Bar |
| After Skeletron | **Hunter's** | 17 | +6% ranged critical strike chance / +8% ranged damage / +6% ranged speed and +8% movement speed | Concentration charges 30% faster | 105 Bone + 90 Cobweb |
| Early hardmode | **Duelist's** | 27 | +6% ranged damage and +4% ranged critical strike chance / +8% ranged damage and +4% ranged critical strike chance / +4% ranged critical strike chance and +8% movement speed | Weak points look 20% bigger to your bullets, and every verb they do lasts 20% longer | the Hunter's set + 25 Adamantite/Titanium Bar + 20 Soul of Light |
| Early hardmode | **Wraithite** | 36 | +6% critical chance / +7% damage / +3% crit and +10% movement speed | +16% damage for your Soul's class, and +4 defense | 48 Wraithite Bar |
| Early hardmode | **Aetherium** | 46 | +8% critical chance / +9% damage / +4% damage and +12% movement speed | +22% damage and +6% crit for your Soul's class, and +6 defense | the Wraithite set + 33 Aetherium Bar |
| After the mechanical bosses | **Gunslinger's** | 39 | +10% ranged attack speed / +14% ranged damage / +6% ranged critical strike chance and +8% movement speed | A weak point you hit scars 35% shorter | the Duelist's set + 31 Chlorophyte Bar + 26 Soul of Might |
| After the mechanical bosses | **Nullsteel** | 58 | +10% critical chance / +12% damage / +5% damage and +14% movement speed | +30% damage and +10% crit for your Soul's class, and +8 defense | the Aetherium set + 40 Nullsteel Bar |
| After Plantera | **Marshal's** | 43 | +12% ranged damage and +6% ranged critical strike chance / +14% ranged damage and 20% chance not to consume ammo / +8% ranged critical strike chance and +10% movement speed | Dead Eye's called shot hits 50% harder, and the verb it does lasts 50% longer | the Gunslinger's set + 21 Shroomite Bar + 21 Nullsteel Bar + 20 Soul of Fright |

**Accessories -- the duel family:** they fuse, and a fused piece gives what its parts gave in **one
slot** plus a gift of its own (and is not worn beside what it absorbed). The table ends with the
ones that serve your whole class:

```
Recoil Damper -+- Hot Streak Rig -----+
               +- Dead Eye Regulator -+- Quickdraw Holster -+
Eternal Sight ----------------------------------------------+- Covenant of the Duel
```

| Accessory | What it does | Made of |
|---|---|---|
| **Recoil Damper** | +5% ranged attack speed. Gunslinger: weak points look 15% bigger to your bullets | 1 Shackle + 12 Iron/Lead Bar + 6 Leather |
| **Hot Streak Rig** | +5% ranged attack speed and +6% ranged damage. Gunslinger: weak points look 15% bigger to your bullets, and a point you hit scars 20% shorter | **Recoil Damper** + 1 Ranger Emblem + 8 Soul of Might |
| **Dead Eye Regulator** | +5% ranged attack speed and +6% ranged critical strike chance. Gunslinger: weak points look 15% bigger to your bullets; Dead Eye rests 1 second less, and every verb of a weak point lasts 15% longer | **Recoil Damper** + 8 Hallowed Bar + 8 Soul of Sight |
| **Quickdraw Holster** | +5% ranged attack speed, +6% ranged damage and +6% ranged critical strike chance. Gunslinger: weak points look 15% bigger to your bullets and scar 20% shorter; every verb lasts 15% longer. Dead Eye rests 2 seconds less | **Hot Streak Rig** + **Dead Eye Regulator** + 10 Shroomite Bar |
| **Covenant of the Duel** | +5% ranged attack speed, +20% ranged damage and +14% ranged critical strike chance. Gunslinger: weak points look 30% bigger to your bullets and scar 20% shorter; every verb lasts 25% longer; Dead Eye rests 2 seconds less, and its called shot hits 20% harder | **Quickdraw Holster** + **Eternal Sight** + 8 Luminite Bar |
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

## 12. 🔁 The combat loop

**The rhythm:** see where the rhombuses shine -> shoot along the line of the point that matters ->
the verb goes off and the point scars -> **Q the moment it is ready**: the x5 shot on the point still
open -> another point, another verb.

**Against a boss:** shatter its **core** (your allies hit harder), and from Plantera **expose its
head**. Keep an eye on the **part that shoots**: cut its volley (once every 20 s). After the Moon
Lord, wait for the **gold ring** for the COUNTERSHOT.

**Against crowds:** cripple the fliers, disarm the archers, interrupt the casters, **rupture** the
glands onto their neighbours. Ricochet chains points from one to the next.

**Prototype-02 (and 01):** when it opens its **Core Vent** (the blue core in its chest flares),
**shoot the core**: the whole attack is cut and the machine stands still for a second. Every time you
cut it, the next window is shorter: it learns to cover itself.

## 13. Common mistakes

- ❌ **The Q says NO WEAK POINT** -> there is no **open** point near your cursor: aim over the foe. A
  grey point is scarring.
- ❌ **I see no rhombuses** -> not every foe has them: the trash (slimes, zombies, bats) does not.
  Other mods' bosses have a core in the middle.
- ❌ **I hit the foe and nothing happens** -> your bullet's **line** did not cross the point; or the
  point is situational (from behind, in the air, wounded).
- ❌ **My minigun barely does verbs** -> a hose does half a verb; use Dead Eye, or Full Auto.
- ❌ **The boss will not be interrupted any more** -> every part rests 20 s after an interrupt (the
  grey rhombus fills meanwhile).
- ❌ **Where is Momentum?** -> gone since 0.9: your resource is reading the foe and picking the moment.

---

## 14. Boss progression -- PRE-HARDMODE

> ⚠️ **Before the Wall you are NOT a Gunslinger** -- you are a base Ranger, without weak points or
> Dead Eye, but **the mod's guns are already yours**. Your pre-HM goal: **raise Gun affinity**.

| Boss | Weapons | Armour | Accessories | How |
|---|---|---|---|---|
| **King Slime** | Scrap Pistol (9), Rattler SMG (5) | Soulstone (10) | Recoil Damper, Soul of the Hunt, Hermes Boots, Cloud in a Bottle | Stand on a platform above it and shoot down |
| **Eye of Cthulhu** | Twin Derringer (7), Rattler SMG (5) | Animite (16) | Recoil Damper, Soul of the Hunt, Shark Tooth Necklace | Shoot while it hovers, run sideways when it charges |
| **Eater / Brain** | Chatterbox (9), Twin Derringer (7) | Animite (16) | Recoil Damper, Soul of the Hunt, Shark Tooth Necklace, Band of Regeneration | Eater: shoot along its body. Brain: the Creepers first |
| **Queen Bee** | Hellfire Repeater (58), Chatterbox (9) | Revenite (22) | Recoil Damper, Soul of the Hunt, Shark Tooth Necklace | Dodge her charges up and down, shoot while she hovers |
| **Skeletron** | Hellfire Repeater (58), Chatterbox (9) | Revenite (22) | Recoil Damper, Soul of the Hunt, Obsidian Skull | The hands first, then the head. Finish before dawn |
| **Deerclops** | Hellfire Repeater (58), Chatterbox (9) | Hunter's (17) | Recoil Damper, Soul of the Hunt, Obsidian Shield | Do not run far: away from everyone it cannot be hurt |
| **Prototype-01** | Hellfire Repeater (58), Chatterbox (9) | Hunter's (17) | Recoil Damper, Soul of the Hunt, Obsidian Shield, Lightning Boots | It copies YOUR class. Its attacks come in order, then it rests with the core bare: shoot then |
| **Wall of Flesh** | Hellfire Repeater (58) | Hunter's (17) | Recoil Damper, Chainstring, Archery Potion, Shark Tooth Necklace | A long bridge across the Underworld; aim at the eyes |

**How to call Prototype-01:** with the **Corrupted Soul Core**. The Eternal sells it for 3 gold once
you carry a class Soul, or it is made at an anvil (2 Ancient Battery + 6 Energy Crystal + 10 Damaged
Circuit). It is **four bosses in one**: it takes the form of YOUR Soul, so to you it comes with a
bow, like a Ranger. Its attacks always come **in the same order**, and at the end it rests **with
its core bare**: that is your moment.

**What it drops:** Prototype Cores, Soul Alloy, the Soulforged Sabre, the accessory of its form (for
you, the **Chainstring**) and the **Prototype Learning Module**, which gives **+5% experience
forever** (one per character).

> ✨ **Kill the Wall at level 20 and you become a Gunslinger**, with the **Training Pistol** and 250
> bullets. The weak points and Dead Eye start here.

## 15. Boss progression -- HARDMODE

> Now you ARE a Gunslinger. Your mechanic's unlocks: **WEAK POINT II when Plantera dies**, **WEAK
> POINT III when the Moon Lord dies**. **Golden rule:** read, pick, and keep Dead Eye for what counts.

| Boss | Weapons | Armour | Accessories | How |
|---|---|---|---|---|
| **Queen Slime** | Training Pistol (38), Mythril Ripper (66) | Duelist's (27) | Recoil Damper, Wings, Ranger Emblem | Keep a platform over her; at half life she flies |
| **The Twins** | Mythril Ripper (66), Autoloader (12) | Duelist's (27) | Recoil Damper, Wings, Ranger Emblem | One at a time: Retinazer first, it never stops shooting |
| **The Destroyer** | Twin Vortex SMG (13), Mythril Ripper (66) | Duelist's (27) | Recoil Damper, Wings, Cross Necklace | Whatever pierces hits many segments. Its probes drop hearts |
| **Skeletron Prime** | Suppressor (56), Frost Sweeper (18) | Duelist's (27) | Recoil Damper, Wings, Ranger Emblem | Go for the head, the arms can wait. Only at night |
| **Prototype-02** | Chlorophyte Autogun (86), Suppressor (56) | Gunslinger's (39) | Hot Streak Rig, Dead Eye Regulator, Avenger Emblem | Woken with the Awakened Soul Core, once the 3 mechanical bosses are down |
| **Plantera** | Chlorophyte Autogun (86), Frost Sweeper (18) | Gunslinger's (39) | Hot Streak Rig, Dead Eye Regulator, Avenger Emblem, Charm of Myths | Dig a wide arena in the underground jungle before you break the bulb |
| **Golem** | Spectral Shredder (145), Chlorophyte Autogun (86) | Marshal's (43) | Quickdraw Holster, Sniper Scope, Ankh Shield | It barely moves: keep your distance from its fists |
| **Duke Fishron / Empress of Light** | Spectral Shredder (145), Storm Minigun (25) | Marshal's (43) | Quickdraw Holster, Destroyer Emblem, Master Ninja Gear | Duke: on the beach, run in circles. Empress: only at night |
| **Lunatic Cultist + Pillars** | Spectral Shredder (145), Storm Minigun (25) | Marshal's (43) | Quickdraw Holster, Celestial Shell, Sniper Scope | Never hit his copies. Then the 4 Pillars: kill their armies to drop the shields |
| **Moon Lord** | Vortex Ripper (180), Storm Minigun (25) | Marshal's (43) | Quickdraw Holster, Celestial Shell, Ankh Shield | Hit each eye while it is open: the hands, the head, then the core |
| **After the Moon Lord** | Singularity Barrage (43) | Marshal's (43) | Eternal Sight, Covenant of the Duel | Luminite and the Pillars' fragments make your last pieces |

**How to call Prototype-02:** with the **Awakened Soul Core**. In hardmode the Eternal sells it for
12 gold, or it is made from 6 Prototype Core + 3 Soul of Might + 3 Soul of Sight + 3 Soul of Fright.
It drops the Refined Prototype Core and the Soulforged Greatsaber.
