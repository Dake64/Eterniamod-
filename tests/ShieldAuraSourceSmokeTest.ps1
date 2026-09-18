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

# THE RING (2026-09-17): the aura is DRAWN -- a circle of MagicPixel segments at its edge
# (crisp at every radius, no texture), that flashes and throws a second ring on a pulse that
# lands, and turns gold with an inner ring while the Bastion is planted. PreDraw draws the ring
# and returns false: the reused placeholder texture (a slash) must never be painted.
$preDraw = [regex]::Match($aura, "public override bool PreDraw\(ref Color lightColor\)\s*\{([\s\S]+?)\n        \}").Groups[1].Value
if ([string]::IsNullOrEmpty($preDraw)) { throw "DefensiveAuraProjectile must override PreDraw to draw the ring itself." }
if ($preDraw -match "TextureAssets\.Projectile" -or $preDraw -match "Request<Texture2D>" -or $preDraw -notmatch "return false;") {
    throw "DefensiveAuraProjectile.PreDraw must draw the ring from segments and return false: the placeholder slash texture is never painted."
}
foreach ($pin in @("private static void DrawCircle\(Vector2 center, float radius, float thickness, Color color\)", "TextureAssets\.MagicPixel\.Value", "DrawCircle\(center, radius, thickness, color \* alpha\);", "float thrown = radius \* \(1f \+ 0\.25f \* \(1f - flash\)\);", "DrawCircle\(center, radius \* 0\.5f, 2f,", "GuardianBastion\.BastionColor")) {
    if ($aura -notmatch $pin) { throw "The aura ring lost part of its drawing: $pin" }
}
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

# Deals damage manually, class-neutral (Generic) so any class can use a shield.
if ($aura -notmatch "SimpleStrikeNPC" -or $aura -notmatch "DamageClass\.Generic") {
    throw "The aura should pulse Generic damage to enemies in radius."
}

# Pulses apply knockback (so the aura visibly pushes enemies, not 0 knockback).
if ($aura -notmatch "Projectile\.knockBack") {
    throw "The aura pulse should apply the shield's knockback."
}

# Uses a small radius (hug the enemy). Radius comes from the shield.
if ($aura -notmatch "AuraRadius") {
    throw "The aura radius should come from the shield's AuraRadius."
}

# --- Guardian (Escudero) payoff: aura scales with Defense --------------------
if ($guardian -notmatch "AuraDamageMultiplier" -or
    $guardian -notmatch "AuraRadiusMultiplier") {
    throw "GuardianPlayer should expose the aura scaling helpers."
}

# The damage scaling must be gated on being an active Guardian and use Defense.
$auraDmg = [regex]::Match(
    $guardian,
    "public float AuraDamageMultiplier\(\)[\s\S]+?\n {8}\}",
    [System.Text.RegularExpressions.RegexOptions]::Singleline).Value

if ($auraDmg -notmatch "IsActiveGuardian\(\)" -or
    $auraDmg -notmatch "statDefense") {
    throw "AuraDamageMultiplier should scale with Defense only for an active Guardian."
}

# The aura must actually apply the Guardian multipliers.
if ($aura -notmatch "AuraDamageMultiplier\(\)" -or
    $aura -notmatch "AuraRadiusMultiplier\(\)") {
    throw "DefensiveAuraProjectile should apply the Guardian's aura multipliers."
}

# The Escudero's aura damage must include a flat weapon bonus (not only defense): the quarter
# and the Defense scaling come AFTER the promotion check, so any Warrior keeps the tree's and
# the accessories' share (the Defense branch works before the promotion, 2026-09-17, like the
# Combo and Bleed ones).
if ($auraDmg -notmatch "return mult \+ 0\.25f \+ \(Player\.statDefense \* 0\.01f / 4f\);") {
    throw "AuraDamageMultiplier should give the promoted Guardian a flat quarter plus the Defense scaling (its own weapon)."
}
if ($auraDmg -notmatch "if \(!IsActiveWarrior\(\)\)[\s\S]{0,80}return 1f;" -or $auraDmg -notmatch "float mult = 1f \+ AccAuraDamage;[\s\S]+?if \(!IsActiveGuardian\(\)\)[\s\S]{0,60}return mult;") {
    throw "AuraDamageMultiplier: any Warrior gets the tree and accessory share; only the promoted Guardian gets the quarter and the Defense scaling."
}

# --- Guard bonus: any class takes less damage while the aura is up (survive the hug) -
$shieldPlayer = Get-Content -Raw (Join-Path $c "Players\ShieldPlayer.cs")
if ($shieldPlayer -notmatch "class ShieldPlayer\s*:\s*ModPlayer" -or
    $shieldPlayer -notmatch "ownedProjectileCounts" -or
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
