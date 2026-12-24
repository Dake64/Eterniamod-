$ErrorActionPreference = "Stop"

# The Shield weapon category: holding left-click raises the shield and, after a brief
# spin-up (~0.5s), projects a Defensive Aura that pulses damage to nearby enemies while
# the shield is held. Any class can use it; the Guardian (Escudero) gets the most out
# of it (aura scales with Defense). This pins that mechanic to source.

$repoRoot = Split-Path -Parent $PSScriptRoot
$c = Join-Path $repoRoot "Content"

$iface = Get-Content -Raw (Join-Path $c "Items\IShieldWeapon.cs")
$aura = Get-Content -Raw (Join-Path $c "Projectiles\Guardian\DefensiveAuraProjectile.cs")
$guardian = Get-Content -Raw (Join-Path $c "Players\GuardianPlayer.cs")

# --- The interface exposes the aura identity + effect hooks -------------------
foreach ($member in @("AuraPulseInterval", "AuraRadius", "AuraColor",
                      "void OnAuraHit\(", "void OnAuraPulse\(")) {
    if ($iface -notmatch $member) {
        throw "IShieldWeapon should expose $member."
    }
}

# --- The aura is a channelled controller -------------------------------------
if ($aura -notmatch "class DefensiveAuraProjectile\s*:\s*ModProjectile") {
    throw "DefensiveAuraProjectile should be a ModProjectile."
}

# Disappears the instant the shield is lowered (owner stops channelling).
if ($aura -notmatch "owner\.channel" -or $aura -notmatch "Projectile\.Kill\(\)") {
    throw "The aura should end the moment the owner stops channelling the shield."
}

# THE RING (2026-09-17): the aura is DRAWN, not left to a few motes of dust; PreDraw draws it
# and returns false: the reused placeholder texture (a slash) must never be painted.
# THE BARRIER (2026-12-20, the owner: "mejora la animacion del aura que genera para hacer dano"):
# the 2-px hairline vanished against the sky and the white GemDiamond dust read as static. Now it
# is drawn cell by cell on the 2x2 art grid in MagicPixel (a midpoint circle: no doubled cells):
# a barrier of hexagons brightest by the edge, the edge over it, a WAVE thrown out to the edge on
# every pulse (on every screen: the timer runs everywhere) that is full bright when the pulse
# lands, the edge ringing when it arrives -- less on fast shields, for the 3-flashes-a-second
# rule -- sparks off the foes struck, and planted, gold with battlements and an inner ring.
$preDraw = [regex]::Match($aura, "public override bool PreDraw\(ref Color lightColor\)\s*\{([\s\S]+?)\n        \}").Groups[1].Value
if ([string]::IsNullOrEmpty($preDraw)) { throw "DefensiveAuraProjectile must override PreDraw to draw the ring itself." }
if ($preDraw -match "TextureAssets\.Projectile" -or $preDraw -match "Request<Texture2D>" -or $preDraw -notmatch "return false;") {
    throw "DefensiveAuraProjectile.PreDraw must draw the ring from segments and return false: the placeholder slash texture is never painted."
}
foreach ($pin in @("private static void Ring\(Vector2 origin, int r, Color light, float reach\)", "err \+= 2 \* \(y - x\) \+ 1;", "private static void Cell\(Vector2 origin, int x, int y, Color light\)", "TextureAssets\.MagicPixel\.Value", "Particle\.Snap\(Projectile\.Center - Main\.screenPosition\)", "private static bool OnHexEdge\(int x, int y\)", "DrawHexBand\(origin, r - BarrierDepth, r - 1,", "DrawWave\(origin, r, age, newestWave, color\);", "DrawWave\(origin, r, age \+ pulseInterval, previousWave, color\);", "previousWave = newestWave;\s*newestWave = UnlandedWave;", "float calm = Math\.Min\(1f, pulseInterval / 15f\);", "StrikeFx\(npc\.Center, tint\);", "StrikeFxInside\(owner\.Center, radius, tint\);", "DrawBattlements\(origin, r,", "Ring\(origin, r / 2,", "GuardianBastion\.BastionColor")) {
    if ($aura -notmatch $pin) { throw "The aura ring lost part of its drawing: $pin" }
}
if ($aura -match "DustID\.GemDiamond") { throw "The white diamond dust on the aura's edge read as static (2026-12-20): motes of the barrier's own colour rise off it instead." }
# A pulse that lands: the ring flashes (localAI[1]), a tick is heard, and the Guardian builds Guard.
if ($aura -notmatch "Projectile\.localAI\[1\] = FlashTicks;" -or $aura -notmatch "DD2_WitherBeastAuraPulse" -or $aura -notmatch "guardian\.OnAuraPulseLanded\(landed\);") {
    throw "A pulse that lands must flash the ring, play the pulse tick and report the foes hit to GuardianPlayer.OnAuraPulseLanded."
}
# Armed: a chime, once, at the end of the warm-up.
if ($aura -notmatch "if \(Projectile\.ai\[0\] == WarmupTicks\)[\s\S]{0,200}DD2_DefenseTowerSpawn") {
    throw "The aura must chime once when it arms."
}

# Spin-up (~0.5s = 30 ticks) before it deals damage.
if ($aura -notmatch "WarmupTicks\s*=\s*30") {
    throw "The aura should take ~0.5s (30 ticks) to spin up before dealing damage."
}

# Reads the held shield's identity and applies its personality effect.
if ($aura -notmatch "is not IShieldWeapon" -and $aura -notmatch "is IShieldWeapon") {
    throw "The aura should read the held IShieldWeapon."
}
if ($aura -notmatch "OnAuraHit\(" -or $aura -notmatch "OnAuraPulse\(") {
    throw "The aura should apply the shield's OnAuraHit / OnAuraPulse effects."
}

# Deals damage manually, in the shields' own class (ShieldDamage: neutral to every Soul, and the
# aura's bonuses are its stat), read LIVE from the weapon's own number each pulse -- so what the
# tooltip says is what the aura does (owner, 2026-09-18: "me pongo armadura pero no veo que el
# numero del dano cambie").
if ($aura -notmatch "SimpleStrikeNPC" -or $aura -notmatch "ModContent\.GetInstance<ShieldDamage>\(\)") {
    throw "The aura should pulse ShieldDamage-class damage to enemies in radius."
}
if ($aura -notmatch 'owner\.GetWeaponDamage\(owner\.HeldItem\) \* shield\.PulseDamageMult\(owner\)' -or $aura -match 'Projectile\.damage \* guardian') {
    throw "The aura's pulse must be the weapon's live damage (GetWeaponDamage), not Projectile.damage times a hidden multiplier."
}
$damageClass = Get-Content -Raw (Join-Path $c "DamageClasses\ShieldDamage.cs")
if ($damageClass -notmatch 'class ShieldDamage\s*:\s*DamageClass' -or $damageClass -notmatch 'damageClass == Generic \? StatInheritanceData\.Full : StatInheritanceData\.None' -or $damageClass -notmatch 'GetEffectInheritance\(DamageClass damageClass\) => false') {
    throw "ShieldDamage inherits every Generic modifier (Power) and belongs to no class."
}
$rules = Get-Content -Raw (Join-Path $c "Souls\SoulRules.cs")
if ($rules -notmatch 'NeutralClassNames\.Contains\(item\.DamageType\.Name\)' -or $rules -notmatch '\{ "ShieldDamage" \}') {
    throw "SoulRules must treat the ShieldDamage class as neutral (by name: the file is compiled on its own by the behaviour test)."
}

# Pulses apply knockback (so the aura visibly pushes enemies, not 0 knockback).
if ($aura -notmatch "Projectile\.knockBack") {
    throw "The aura pulse should apply the shield's knockback."
}

# Uses a small radius (hug the enemy). Radius comes from the shield.
if ($aura -notmatch "AuraRadius") {
    throw "The aura radius should come from the shield's AuraRadius."
}

# --- Guardian (Escudero) payoff: aura scales with Defense, AS A STAT ON THE WEAPON ---------
if ($guardian -notmatch "ShieldDamageBonus" -or
    $guardian -notmatch "AuraRadiusMultiplier") {
    throw "GuardianPlayer should expose the aura scaling helpers."
}

# The damage scaling: any active Warrior's shield scales with its Defense (a Fighter or an
# unpromoted Warrior testing a shield saw the number never move while it was the Guardian's
# alone); the promotion adds the flat quarter. The defense enters as BASE damage, a point per
# six, not as a percentage: at 1% per 4 a Wooden Shield with 25 defense gained one point and a
# new plate none ("sigue estando igual", owner, with the screenshot); a point per three with the
# old bases read 46 on an Iron Shield in Soulstone ("muy alto para ser un arma inicial").
$auraDmg = [regex]::Match(
    $guardian,
    "public float ShieldDamageBonus\(\)[\s\S]+?\n {8}\}",
    [System.Text.RegularExpressions.RegexOptions]::Singleline).Value

if ($auraDmg -notmatch "IsActiveGuardian\(\)" -or $auraDmg -match "statDefense" -or
    $guardian -notmatch "public const float DefenseToBaseDamage = 1f / 6f;" -or
    $guardian -notmatch "public float ShieldBaseDamageFromDefense\(\)\s*\{\s*return IsActiveWarrior\(\) \? finalDefense \* DefenseToBaseDamage : 0f;") {
    throw "The defense's share of the aura is BASE damage, a point per six, for any active Warrior (ShieldBaseDamageFromDefense); ShieldDamageBonus keeps the percentages, with the quarter reserved for the Guardian."
}

# Both shares are applied as the ShieldDamage stat every frame (so the weapon's number is live):
# the defense as Base, the rest as a percentage. The multiplier the Retaliation and the readout
# use is the stat's percentage part (their defense term is their own).
if ($guardian -notmatch 'private int finalDefense;' -or $guardian -notmatch 'public override void PostUpdate\(\)\s*\{\s*finalDefense = Player\.statDefense;') {
    throw "The aura's base damage must read the frame's FINAL defense, recorded at the top of PostUpdate (statDefense is still being built in PostUpdateEquips)."
}
if ($guardian -notmatch 'Player\.GetDamage<ShieldDamage>\(\)\.Base \+= ShieldBaseDamageFromDefense\(\);\s*Player\.GetDamage<ShieldDamage>\(\) \+= ShieldDamageBonus\(\);' -or
    $guardian -notmatch 'public float AuraDamageMultiplier\(\)\s*\{\s*StatModifier stat = Player\.GetTotalDamage<ShieldDamage>\(\);\s*return stat\.Additive \* stat\.Multiplicative;') {
    throw "GuardianPlayer must apply the defense's share as Base and the rest as a percentage of the ShieldDamage stat in PostUpdateEquips, and AuraDamageMultiplier must be that stat's percentage part."
}

# The aura must actually apply the Guardian's radius multiplier.
if ($aura -notmatch "AuraRadiusMultiplier\(\)") {
    throw "DefensiveAuraProjectile should apply the Guardian's aura radius multiplier."
}

# The Escudero's aura damage must include a flat weapon bonus (not only defense): the quarter
# and the Defense scaling come AFTER the promotion check, so any Warrior keeps the tree's and
# the accessories' share (the Defense branch works before the promotion, 2026-09-17, like the
# Combo and Bleed ones).
if ($auraDmg -notmatch "return bonus \+ 0\.25f;") {
    throw "ShieldDamageBonus should give the promoted Guardian a flat quarter on top (its own weapon)."
}
if ($auraDmg -notmatch "if \(!IsActiveWarrior\(\)\)[\s\S]{0,80}return 0f;" -or $auraDmg -notmatch "if \(!IsActiveGuardian\(\)\)[\s\S]{0,60}return bonus;") {
    throw "ShieldDamageBonus: any Warrior gets the tree and the accessories; only the promoted Guardian gets the quarter."
}

# --- Guard bonus: any class takes less damage while the aura is up (survive the hug) -
$shieldPlayer = Get-Content -Raw (Join-Path $c "Players\ShieldPlayer.cs")
if ($shieldPlayer -notmatch "class ShieldPlayer\s*:\s*ModPlayer" -or
    $shieldPlayer -notmatch "bool AuraUp => [\w.]*DefensiveAuraProjectile\.Stands\(Player\);" -or      # out AND on the arm: a shield thrown or planted guards nobody (D-077)
    $shieldPlayer -notmatch "Player\.endurance\s*\+=") {
    throw "ShieldPlayer should grant a guard damage-reduction while the shield aura is up."
}

# --- The Defense passive tree shapes the Escudero's aura ----------------------
# Damage nodes, radius nodes, pulse-speed nodes and a per-pulse effect are all read
# from the Defense tree in GuardianPlayer.
foreach ($node in @("Iron Wall", "Fortress Body", "Aegis",   # aura damage
                    "Shield Training", "Bulwark",             # aura radius
                    "Unbreakable", "Stonewall",               # aura pulse speed
                    "Last Bastion")) {                         # per-pulse effect
    if ($guardian -notmatch ('HasDefensePassive\("' + [regex]::Escape($node) + '"\)')) {
        throw "GuardianPlayer should read the Defense passive '$node' to shape the aura."
    }
}

if ($guardian -notmatch "public float AuraPulseMultiplier\(" -or
    $guardian -notmatch "public void ApplyGuardianAuraPulse\(") {
    throw "GuardianPlayer should expose aura pulse-speed and per-pulse passive hooks."
}

# The aura must actually use the pulse-speed multiplier + per-pulse Guardian effect.
if ($aura -notmatch "AuraPulseMultiplier\(\)" -or
    $aura -notmatch "ApplyGuardianAuraPulse\(") {
    throw "DefensiveAuraProjectile should apply the Guardian's pulse speed and per-pulse effects."
}

Write-Host "Shield aura source smoke test passed."
