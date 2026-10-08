# Gunslinger guide

A complete guide to playing the Gunslinger from scratch, as if you were watching a video of how it
is played. Every number comes from the code as of this guide; if the balance changes, check them.

> Status on 2026-10-07: **FINISHED (arrives in 0.9)**, rebuilt from the ground up on the owner's idea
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
- On promotion you get the **Training Pistol** (30 / 18 t) and **250 musket balls**.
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

| Gun | Family | Damage / ticks | Stage / how | Signature |
|---|---|---|---|---|
| **Scrap Pistol** | Pistol | 7 / 13 | 8 iron bars + 5 wood, anvil | every 5th shot is a heavy round: +60% |
| **Twin Derringer** | Pistol | 7 / 24 x2 | 10 silver or tungsten bars | both barrels: two bullets a shot |
| **Rattler SMG** | Hose | 5 / 8 | 14 iron + 10 gel | 1 bullet in 5 poisons |
| **Chatterbox** | Shotgun | 9 / 45 x4 | 12 gold or platinum + Illegal Gun Parts | within 6 tiles, every pellet hits 20% harder |
| **Hellfire Repeater** | Rifle | 58 / 26 | 14 hellstone | every bullet burns: the gun for the Wall |
| **Mythril Ripper** | Pistol | 40 / 12 | 12 mythril or orichalcum + 6 souls of light | points look 30% bigger |
| **Autoloader** | Shotgun | 12 / 40 x5 | 12 adamantite or titanium + 8 souls of light | every 3rd blast loads two more pellets |
| **Suppressor** | Pistol | 56 / 14 | 10 hallowed + 8 souls of night | every verb it does gives Dead Eye back 1 s |
| **Twin Vortex SMG** | Hose | 13 / 10 x2 | 10 hallowed + 8 souls of sight | every bullet pierces one more foe |
| **Frost Sweeper** | Shotgun | 18 / 36 x6 | 10 hallowed + 8 souls of might + 30 ice | Frostburn |
| **Chlorophyte Autogun** | Rifle | 86 / 20 | 16 chlorophyte | a verb bursts into spores: poisons everything within 6 tiles |
| **Spectral Shredder** | Rifle | 145 / 24 | 14 spectre bars | its bullets pass through walls |
| **Storm Minigun** | Hose | 24 / 4 | Martian Saucer (1 in 4) | every 8th bullet is a thunder round: double |
| **Vortex Ripper** | Rifle | 180 / 18 | 18 vortex fragments, Ancient Manipulator (before the Moon Lord) | its bullets fly 50% faster |
| **Singularity Barrage** | Hose | 50 / 4 | 18 luminite + 14 vortex | every 20th bullet collapses: bursts within 5 tiles, 3x the bullet |

Vanilla's serve too (the Handgun, the Venus Magnum and the Sniper Rifle are fine pistols and rifles
for Dead Eye).

## 11. Armour and accessories

**Armour:** a ladder, each rung one part of the craft (the set bonus works only as a Gunslinger; the
pieces give damage and crit to any Ranger):

| Set | Stage | Set bonus |
|---|---|---|
| **Duelist** (a tricorne and a crimson coat) | Adamantite / titanium + souls of light | **THE SIGHT:** points look 20% bigger and your verbs last 20% longer |
| **Gunslinger Rig** (the brim hat and the duster) | Chlorophyte + souls of might | **THE RHYTHM:** your points scar 35% shorter |
| **Marshal** (a tall hat with the star) | Shroomite + Nullsteel + souls of fright (after Golem) | **THE SHOT:** the called shot hits 50% harder and its verb lasts 50% longer |

**Accessories -- the duel family:** they fuse, and the fused piece gives what its parts gave in **one
slot** plus its own gift (and is not worn beside what it absorbed):

```
Recoil Damper -+- Hot Streak Rig -----+
               +- Dead Eye Regulator -+- Quickdraw Holster -+
Eternal Sight ----------------------------------------------+- Covenant of the Duel
```

| Accessory | Recipe | What it gives |
|---|---|---|
| **Recoil Damper** | Shackle + 12 iron + 6 leather, anvil | points 15% bigger, +5% attack speed |
| **Hot Streak Rig** | Damper + Ranger Emblem + 8 souls of might | the Damper's, +6% damage and scars 20% shorter |
| **Dead Eye Regulator** | Damper + 8 hallowed + 8 souls of sight | the Damper's, +6% crit, Dead Eye 1 s less and verbs 15% longer |
| **Quickdraw Holster** | Rig + Regulator + 10 shroomite | both in one slot, and Dead Eye another second less (2 s in all) |
| **Eternal Sight** | Soul of the Hunt + Avenger Emblem + 12 luminite | the Ranger's capstone: it feeds all three mechanics |
| **Covenant of the Duel** | Holster + Eternal Sight + 8 luminite | the whole family and the Sight in one slot, and the called shot hits 20% harder. Not worn beside the Covenant of the Hunt |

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

| Boss | Gun | Armour | Accessories |
|---|---|---|---|
| **King Slime** | **Scrap Pistol** (iron + wood) | Vanilla | Hermes Boots, Cloud in a Bottle |
| **Eye of Cthulhu** | **Twin Derringer** (silver) or **Rattler SMG** (iron + gel) | Vanilla | **Recoil Damper** |
| **Eater / Brain** | **Chatterbox** (gold + Illegal Gun Parts) | Vanilla | Recoil Damper |
| **Queen Bee / Skeletron** | Chatterbox / Twin Derringer | Vanilla | Recoil Damper, Obsidian Skull |
| **Prototype-01** (the mod's boss) | **Hellfire Repeater** (hellstone) | Vanilla | Recoil Damper |
| **Wall of Flesh** | Hellfire Repeater: the gun for the Wall | Vanilla | Recoil Damper, Archery potions |

> ✨ **Kill the Wall at level 20 and you become a Gunslinger**, with the **Training Pistol** and 250
> bullets. The weak points and Dead Eye start here.

## 15. Boss progression -- HARDMODE

> Now you ARE a Gunslinger. Your mechanic's unlocks: **WEAK POINT II when Plantera dies**, **WEAK
> POINT III when the Moon Lord dies**. **Golden rule:** read, pick, and keep Dead Eye for what counts.

| Boss | Gun | Armour | Its weak points |
|---|---|---|---|
| **Queen Slime** | **Mythril Ripper** / **Autoloader** | **Duelist** | 🔵 the crown (cuts its crystal volley), 🟡 the core |
| **The Twins** | Mythril Ripper | Duelist | 🔵 Retinazer's lens and Spazmatism's mouth, 🟡 behind |
| **The Destroyer** | Twin Vortex SMG / Autoloader | Duelist | 🟢 the head (slows it), 🔵 every segment (cuts its laser), 🟠 the probes |
| **Skeletron Prime** | **Suppressor** | Duelist | 🟡 the head; 🔵 the cannon and the laser; 🟢 the saw and the vice |
| **Prototype-02** (the mod's boss) | **Chlorophyte Autogun** | **Gunslinger Rig** | 🔵 the core in the Core Vent (cuts the attack), 🟡 the wounded core |
| **Plantera** 🔓 II | Chlorophyte Autogun / Frost Sweeper | Gunslinger Rig | 🔵 the mouth (the seeds), 🔴 behind; 🟢 every hook |
| **Golem** | **Spectral Shredder** | Gunslinger Rig -> **Marshal** | 🟡 the body; 🔵 the head (its lasers); 🟢 the fists |
| **Duke Fishron** | Spectral Shredder / Storm Minigun | Marshal | 🔵 the gills, 🔴 the head |
| **Empress of Light** | Spectral Shredder | Marshal | 🔵 the wings' core, 🔴 the head |
| **Lunatic Cultist** | **Vortex Ripper** | Marshal | 🔵 the hands, 🔴 the head. **The clones have no points: you see which one is real** |
| **Moon Lord** 🔓 III | Vortex Ripper -> **Singularity Barrage** | Marshal | 🔵 the forehead eye (cuts the deathray) and the hands' eyes, 🟡 and 🔴 the core |

Accessories: **Hot Streak Rig** and **Dead Eye Regulator** after the mechanical bosses -> **Quickdraw
Holster** with shroomite -> **Covenant of the Duel** after the Moon Lord.

**How to summon Prototype-02:** the **Awakened Soul Core** -- 6 Prototype Cores (from Prototype-01)
+ 3 Souls of Might + 3 of Sight + 3 of Fright, at a Mythril/Orichalcum anvil.
