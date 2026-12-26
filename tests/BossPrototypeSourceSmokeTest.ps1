$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-File($rel) {
    $p = Join-Path $repoRoot $rel
    if (-not (Test-Path $p)) { throw "Missing expected file: $rel" }
    return Get-Content -Raw $p
}

# The whole fight lives in the shared base; each version is a thin subclass that only tunes
# numbers and loot.
$base = Read-File "Content\NPCs\Bosses\PrototypeBoss.cs"
$p01 = Read-File "Content\NPCs\Bosses\Prototype01.cs"
$p02 = Read-File "Content\NPCs\Bosses\Prototype02.cs"

# --- It is an actual boss ----------------------------------------------------

if ($base -notmatch "NPC\.boss\s*=\s*true") {
    throw "The Prototype line should be bosses."
}

# --- Three escalating phases keyed off the exposed core ----------------------

if ($base -notmatch "0\.70f" -or $base -notmatch "0\.35f") {
    throw "The Prototype should have three phases at 70% and 35% life."
}

if ($base -notmatch "OnPhaseChange") {
    throw "The Prototype should react when it changes phase (the core overloads)."
}

# --- The weapon modules (the whole point of the fight) -----------------------

foreach ($module in @("SwordDash", "PlasmaVolley", "LanceCharge", "DroneSpawn", "CoreVent")) {
    if ($base -notmatch $module) {
        throw "The Prototype should have its '$module' weapon module."
    }
}

if ($base -notmatch "phase >= 2" -or $base -notmatch "phase >= 3") {
    throw "The Prototype's drones and core vent should be gated to later phases."
}

# Boss-spawned projectiles must be server-authoritative.
if ($base -notmatch "netMode != NetmodeID\.MultiplayerClient") {
    throw "The Prototype should only spawn projectiles server-side."
}

# --- Custom placeholder draw -------------------------------------------------

if ($base -notmatch "PreDraw" -or $base -notmatch "DrawCore") {
    throw "The Prototype should custom-draw its placeholder body and glowing core."
}

# --- Two versions, tuned through the shared base -----------------------------

if ($p01 -notmatch "class Prototype01\s*:\s*PrototypeBoss" -or
    $p02 -notmatch "class Prototype02\s*:\s*PrototypeBoss") {
    throw "Prototype-01 and Prototype-02 should both extend the shared PrototypeBoss."
}

# The boss bar and the map marker need a REGISTERED boss head, and tModLoader only registers
# "<Texture>_Head_Boss" for classes marked [AutoloadBossHead]. Both Prototypes had the PNG and
# not the attribute, so neither showed a health bar (owner, 2026-09-12). The attribute has to
# sit on each CONCRETE class, right above its declaration.
foreach ($pair in @(@('Prototype01', $p01), @('Prototype02', $p02))) {
    if ($pair[1] -notmatch ('\[AutoloadBossHead\]\s*\r?\n\s*public class ' + $pair[0] + '\s*:\s*PrototypeBoss')) {
        throw "$($pair[0]) must be marked [AutoloadBossHead] or its _Head_Boss texture is never registered and the boss bar never draws."
    }
}

# Prototype-02 is the Hardmode escalation: sturdier + hits harder.
if ($p02 -notmatch "BaseLife" -or $p02 -notmatch "ProjectileDamageScale") {
    throw "Prototype-02 should turn the dials up (life + damage)."
}

# Prototype-01 is pre-Hardmode and must move like it (owner, 2026-09-12: "se mueve demasiado
# para ser pre-hardmode"): its own SpeedScale below 1, and a phase 1 in the shared fight that
# winds up longer and dashes/charges slower than phases 2 and 3.
if ($p01 -notmatch "protected override float SpeedScale => 0\.75f;") {
    throw "Prototype-01 should override SpeedScale to 0.75 so a pre-Hardmode boss is readable."
}
if ($base -notmatch "phase == 3 \? 10 : phase == 2 \? 16 : 22" -or
    $base -notmatch "phase == 3 \? 26f : phase == 2 \? 21f : 18f" -or
    $base -notmatch "phase == 3 \? 33f : phase == 2 \? 27f : 22f") {
    throw "PrototypeBoss phase 1 must be the learning phase: 22-tick dash wind-up, 18 px/tick dash, 22 px/tick lance (before SpeedScale)."
}
if ($p02 -match "SpeedScale => 0\.") {
    throw "Prototype-02 is the Hardmode rebuild and must keep its speed above 1."
}

# ...and keep its distance in phase 1 (owner, same day: "se acerca demasiado al personaje
# muchas veces"): half the phase-1 attacks ranged, a wider and longer hover between attacks,
# and the sword dash winding up from a stand-off spot instead of drifting onto the player.
# The extra ranged attack is the volley, or for chained 01 the chain lash (2026-12-11), which
# also lashes from a stand-off spot 300 px aside.
if ($base -notmatch 'if \(phase == 1\)\s*\{\s*pool\.Add\(HasChains \? Action\.ChainLash : Action\.PlasmaVolley\);' -or
    $base -notmatch 'MoveToward\(player\.Center \+ new Vector2\(side \* 300f, -160f\)' -or
    $base -notmatch 'side \* \(phase == 1 \? 360f : 300f\)' -or
    $base -notmatch 'int hover = phase == 3 \? 26 : phase == 2 \? 36 : 64;' -or
    $base -notmatch 'MoveToward\(player\.Center \+ new Vector2\(windSide \* 200f, -70f\), 6f, 0\.25f\);' -or
    $base -match 'MoveToward\(player\.Center, 6f, 0\.25f\);') {
    throw "PrototypeBoss phase 1 must keep its distance: extra volley in the pool, 360 px anchor, 64-tick hover, dash wind-up from a stand-off spot."
}

# ...and hit like one (owner, same day: "tiene mucho daño a comparación de los demás"). The
# shared 42/64 contact and full-strength bolts are Wall-of-Flesh numbers; 01 is fought between
# Skeletron and the Wall. Every bolt, the core vent included, goes through ProjectileDamageScale.
if ($p01 -notmatch "protected override int BaseContactDamage => 34;" -or
    $p01 -notmatch "protected override int Phase3ContactDamage => 48;" -or
    $p01 -notmatch "protected override float ProjectileDamageScale => 0\.75f;") {
    throw "Prototype-01 should hit at pre-Hardmode strength: 34 / 48 contact and 0.75x bolt damage."
}
if ($base -match "ScaledDamage\(28\)") {
    throw "The core vent's shockwave must go through ProjectileDamageScale like every other bolt."
}

foreach ($drop in @("PrototypeCore", "SoulAlloy", "SoulforgedSabre")) {
    if ($p01 -notmatch $drop) {
        throw "Prototype-01 should drop $drop."
    }
}

foreach ($drop in @("RefinedPrototypeCore", "SoulAlloy", "SoulforgedGreatsaber")) {
    if ($p02 -notmatch $drop) {
        throw "Prototype-02 should drop $drop."
    }
}

# --- Projectiles: hostile arsenal + the friendly weapon slash ----------------

foreach ($proj in @("PrototypePlasmaBolt", "PrototypeEnergySlash", "PrototypeClawSlash", "PrototypeDrone", "PrototypeSoulWisp", "PrototypeChainLash", "PrototypeShockwave")) {
    $p = Read-File "Content\Projectiles\Bosses\$proj.cs"
    if ($p -notmatch "Projectile\.hostile\s*=\s*true") {
        throw "$proj should be a hostile boss projectile."
    }
}

# Each Prototype fires in its own colour (2026-12-11): 01 violet, 02 gold. The boss writes which
# one fired into every shot's ai[2], and the shared shots paint themselves from it.
$base = Read-File "Content\NPCs\Bosses\PrototypeBoss.cs"
$spawns = ([regex]::Matches($base, 'Projectile\.NewProjectile\(')).Count
$coloured = ([regex]::Matches($base, 'Main\.myPlayer, [^;]*ShotColour\);')).Count
if ($spawns -eq 0 -or $coloured -ne $spawns) {
    throw "PrototypeBoss spawns $spawns shots but only $coloured carry ShotColour in ai2; a shot would burn the wrong boss's colour."
}
foreach ($shot in @("PrototypePlasmaBolt", "PrototypeShockwave")) {
    $p = Read-File "Content\Projectiles\Bosses\$shot.cs"
    if ($p -notmatch "PrototypeShotColors\.Glow\(Projectile" -or $p -match "DustID\.BlueTorch") {
        throw "$shot should take its colour from PrototypeShotColors (ai[2]), not the old ice-blue."
    }
}
# The hunters each boss throws (PrototypeSeeker): their own sprites, the boss's light and dust.
$seeker = Read-File "Content\Projectiles\Bosses\PrototypeSeeker.cs"
if ($seeker -notmatch "PrototypeShotColors\.Dust\(Projectile" -or $seeker -match "DustID\.BlueTorch") {
    throw "PrototypeSeeker should burst in its boss's colour (PrototypeShotColors), not the old ice-blue."
}
foreach ($hunter in @("PrototypeDrone", "PrototypeSoulWisp")) {
    if ((Read-File "Content\Projectiles\Bosses\$hunter.cs") -notmatch ": PrototypeSeeker") {
        throw "$hunter should hunt the way PrototypeSeeker does."
    }
}
if ((Read-File "Content\NPCs\Bosses\Prototype01.cs") -notmatch "SeekerType => ModContent\.ProjectileType<PrototypeSoulWisp>") {
    throw "Prototype-01 throws wisps of its soul-fire, not drones (SeekerType => PrototypeSoulWisp)."
}
# 01 is still chained and lashes its chains (D-056): warned first, harmless until it cracks out.
if ((Read-File "Content\NPCs\Bosses\Prototype01.cs") -notmatch "HasChains => true") {
    throw "Prototype-01 is chained: it should lash its chains (HasChains => true)."
}
$lash = Read-File "Content\Projectiles\Bosses\PrototypeChainLash.cs"
if ($lash -notmatch "if \(!Live\)" -or $lash -notmatch "CheckAABBvLineCollision") {
    throw "PrototypeChainLash should hurt along its line only while it is live, never while it warns."
}
if ((Read-File "Content\NPCs\Bosses\Prototype02.cs") -notmatch "ShotColour => PrototypeShotColors\.Repaired") {
    throw "Prototype-02's shots should burn gold (ShotColour => PrototypeShotColors.Repaired)."
}
# 01 has no sword since D-056: its rush rakes claw marks; 02 keeps the sword arc.
if ((Read-File "Content\NPCs\Bosses\Prototype01.cs") -notmatch "SlashType => ModContent\.ProjectileType<PrototypeClawSlash>") {
    throw "Prototype-01 has only claws: its rush should leave PrototypeClawSlash."
}

$slash = Read-File "Content\Projectiles\Bosses\SoulSlash.cs"
if ($slash -notmatch "Projectile\.friendly\s*=\s*true") {
    throw "SoulSlash (the weapon's shot) should be friendly."
}

# --- Summon items spawn the right boss and are craftable ---------------------

$summon1 = Read-File "Content\Items\Bosses\CorruptedSoulCore.cs"
if ($summon1 -notmatch "SpawnOnPlayer" -or $summon1 -notmatch "NPCType<Prototype01>") {
    throw "CorruptedSoulCore should summon Prototype-01."
}
if ($summon1 -notmatch "AnyNPCs") {
    throw "CorruptedSoulCore should not summon a second Prototype-01 while one is alive."
}

$summon2 = Read-File "Content\Items\Bosses\AwakenedSoulCore.cs"
if ($summon2 -notmatch "SpawnOnPlayer" -or $summon2 -notmatch "NPCType<Prototype02>") {
    throw "AwakenedSoulCore should summon Prototype-02."
}
if ($summon2 -notmatch "Main\.hardMode") {
    throw "AwakenedSoulCore should be a Hardmode summon."
}

# --- Boss Codex integration (lazy build so ModContent types are safe) --------

$codex = Read-File "Content\Progression\BossCodex.cs"

if ($codex -notmatch "ModContent\.NPCType<Prototype01>" -or $codex -notmatch "ModContent\.NPCType<Prototype02>") {
    throw "BossCodex should list both Prototypes as real, trackable entries."
}

if ($codex -notmatch "EnsureBuilt") {
    throw "BossCodex must build lazily -- a static ctor can't resolve modded NPC types."
}

# --- Localization (accept tModLoader's flat OR block form) -------------------

$loc = Read-File "en-US.hjson"

foreach ($npc in @("Prototype01", "Prototype02")) {
    $flat = $loc -match "$npc\.DisplayName:\s*Prototype"
    $block = $loc -match "(?ms)$npc`:\s*\{[^}]*DisplayName:\s*Prototype"
    if (-not ($flat -or $block)) {
        throw "en-US.hjson should localize $npc's name."
    }
}

foreach ($item in @("CorruptedSoulCore", "PrototypeCore", "SoulAlloy", "SoulforgedSabre",
                     "AwakenedSoulCore", "RefinedPrototypeCore", "SoulforgedGreatsaber")) {
    $flat = $loc -match "\b${item}\.DisplayName:"
    $block = $loc -match "(?ms)\b${item}:\s*\{[^}]*DisplayName:"
    if (-not ($flat -or $block)) {
        throw "en-US.hjson should localize $item."
    }
}

# Their deaths (2026-12-11): each dies its own way, over a death clock, before it really dies.
# The killing blow must not end it at once (CheckDead holds it at 1 life and starts the clock in
# NPC.ai[1]); the real blow comes from the server or single player alone, an InstantKill sent to
# every client (or a client keeps a boss the server has buried); while it dies it neither moves to
# attack nor hurts, and its chain lashes go with it.
$base = Read-File "Content\NPCs\Bosses\PrototypeBoss.cs"
$p01 = Read-File "Content\NPCs\Bosses\Prototype01.cs"
$p02 = Read-File "Content\NPCs\Bosses\Prototype02.cs"
$lash = Read-File "Content\Projectiles\Bosses\PrototypeChainLash.cs"
foreach ($pin in @(
    'public override bool CheckDead\(\)',
    'NPC\.ai\[1\] = 1f;',
    'NPC\.life = 1;',
    'public bool Dying => NPC\.ai\[1\] > 0f;',
    # (2026-12-19, D-071: the death still comes first; a form's entrance then keeps the summoner as its target)
    'if \(Dying\)\s*\{\s*DoDeath\(\);\s*return;\s*\}\s*(?:(?://[^\n]*\n\s*)*if \(!Arriving\)\s*\{\s*)?NPC\.TargetClosest\(\);',
    'InstantKill = true',
    'if \(t >= DeathTicks && Main\.netMode != NetmodeID\.MultiplayerClient\)',
    'NetMessage\.SendStrikeNPC\(NPC, hit\)',
    'NPC\.damage = 0;',
    'DrawDeath\(spriteBatch, body, glow',
    'public override void UpdateLifeRegen\(ref int damage\)')) {
    if ($base -notmatch $pin) { throw "PrototypeBoss lost a piece of its death: $pin" }
}
if ($base -match 'if \(NPC\.life <= 0\)\s*\{[^}]*ParticleBursts\.Sparks\(soul, CoreColor, 70') { throw "The killing blow plays the final burst again; it belongs at the end of the death (FinalBurst)." }
foreach ($boss in @(@{N='Prototype01';S=$p01}, @{N='Prototype02';S=$p02})) {
    foreach ($hook in @('protected override void DeathFx\(int t\)', 'protected override void DrawDeath\(', 'protected override void DeathBurst\(Vector2 soul\)', 'protected override int DeathTicks')) {
        if ($boss.S -notmatch $hook) { throw "$($boss.N) should die its own way: $hook" }
    }
}
if ($p01 -notmatch 'private int CutRow\(' -or $p01 -notmatch 'body\.GetData\(') { throw "Prototype-01 should burn away from the feet up (CutRow over its own pixels)." }
if ($p02 -notmatch 'protected override Vector2 DeathDrift' -or $p02 -notmatch 'TextureAssets\.MagicPixel') { throw "Prototype-02 should rise as its rays of light break out." }
if ($lash -notmatch 'prototype\.Dying') { throw "A chain lash should end when its Prototype begins to die." }

# The hitbox (2026-12-11). It used to be 92x112 round the core, high in the chest, so the legs and
# most of the head could not be struck. Now NPC.Center is the middle of the body (the frame is
# drawn centred on it) and the hitbox covers it head to feet; the fight itself -- moving, aiming,
# shooting, its light and bursts, the soul and the weak spots -- runs from the CORE, CoreLift
# above. Contact damage keeps the old 92x112 round the core (ModifyCollisionData).
foreach ($pin in @(
    'public Vector2 Core => NPC\.Center \+ new Vector2\(0f, -CoreLift\);',
    'NPC\.width = HitboxWidth;',
    'NPC\.height = HitboxHeight;',
    'public override bool ModifyCollisionData\(',
    'npcHitbox = new Rectangle\(\(int\)Core\.X - ContactWidth / 2, \(int\)Core\.Y - ContactHeight / 2, ContactWidth, ContactHeight\);',
    'private const int ContactWidth = 92;',
    'private const int ContactHeight = 112;',
    'Vector2 origin = new Vector2\(body\.Width / 2f, frameHeight / 2f\);',
    'Vector2 corePos = pos \+ new Vector2\(0f, -CoreLift - 6f\);',
    'private float SocketY => -\(CoreLift \+ 6f\) / \(HitboxHeight / 2f\);',
    'Vector2 delta = target - Core;')) {
    if ($base -notmatch $pin) { throw "PrototypeBoss lost a piece of its hitbox: $pin" }
}
foreach ($src in @(@{N='PrototypeBoss';S=$base}, @{N='Prototype01';S=$p01}, @{N='Prototype02';S=$p02})) {
    if ($src.S -match 'NPC\.Center \+ new Vector2\(0f, -6f') { throw "$($src.N) puts the soul at NPC.Center + (0,-6); the soul is the core's, Core + (0,-6)." }
}
foreach ($boss in @(@{N='Prototype01';S=$p01}, @{N='Prototype02';S=$p02})) {
    if ($boss.S -notmatch 'protected override int HitboxWidth => \d+;' -or $boss.S -notmatch 'protected override int HitboxHeight => \d+;') { throw "$($boss.N) should size its own hitbox to its body." }
}
# (2026-12-25, D-079: the body is a skeleton now, so the shackle is where its wrist is.)
if ($lash -notmatch 'right == \(boss\.spriteDirection == 1\) \? prototype\.Rig\.Wrist : prototype\.Rig\.FreeWrist') { throw "A chain lash should leave from the shackle on the side it lashes toward (the skeleton's wrist), not the middle of the body." }

Write-Host "Boss Prototype source smoke test passed."
