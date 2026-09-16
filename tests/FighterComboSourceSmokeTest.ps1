$ErrorActionPreference = "Stop"

# The Peleador (Fighter) redesign:
#  - Combo is 20 base / 2.5s base, and grants NOTHING on its own; every effect comes
#    from the Combo passive branch (damage/atk-speed/move per point, bigger cap,
#    longer window, generation, conservation, Frenzy at max).
#  - Its punch does full damage point-blank and much less at reach.
#  - A Remate (Skill key) spends the whole Combo on a burst.

$repoRoot = Split-Path -Parent $PSScriptRoot
$c = Join-Path $repoRoot "Content"

$fighter = Get-Content -Raw (Join-Path $c "Players\FighterPlayer.cs")
$skill = Get-Content -Raw (Join-Path $c "Players\FighterSkillPlayer.cs")
$punch = Get-Content -Raw (Join-Path $c "Projectiles\FighterPunchProjectile.cs")
$stats = Get-Content -Raw (Join-Path $c "Players\EterniaStatsPlayer.cs")
$registry = Get-Content -Raw (Join-Path $c "Passives\PassiveRegistry.cs")

# --- Base values from the spec (20 / 2.5s) -----------------------------------
if ($fighter -notmatch "BaseMaxCombo = 20") {
    throw "FighterPlayer base max Combo should be 20 (was 50)."
}
if ($fighter -notmatch "BaseComboDuration = 150") {
    throw "FighterPlayer base Combo window should be 150 ticks (2.5s)."
}

# --- Any Warrior builds the Combo (IsActiveWarrior carries the Soul requirement) --------------
if ($fighter -notmatch "public bool IsActiveWarrior\(") {
    throw "FighterPlayer should expose IsActiveWarrior so the Combo counter works pre-hardmode."
}


# --- The branch works BEFORE the promotion (2026-09-16) ----------------------------------------
# Owner: "todas las pasivas ayudan al combo pero no te sirve si es prehardmode". A Warrior has
# to sink twenty-odd points into the Combo branch to become a Peleador, and until now every
# one of them did nothing until the Wall of Flesh (the Bleed branch, by contrast, always worked
# for any Warrior). Now the Combo's passives read for any active Warrior; what stays the
# promoted Fighter's is the Remate and the deepening tiers.
$comboUi = Get-Content -Raw (Join-Path $c "UI\FighterComboUI.cs")
foreach ($node in @("Combo Instinct", "Limit Breaker", "Flow State", "Perfect Rhythm", "Adrenaline Rush",
                    "Unbroken Chain", "Rapid Blows", "Thousand Cuts", "Counterpunch", "Haymaker",
                    "Sure Footing", "Rope-a-Dope", "One-Two", "Bare-Knuckle", "Perpetual Motion")) {
    if ($fighter -match ('IsActiveFighter\(\)\s*&&\s*HasActivePassive\("' + [regex]::Escape($node) + '"\)') -or
        $fighter -match ('IsActiveFighter\(\)\s*&&\s*AtMaxCombo\s*&&\s*HasActivePassive\("' + [regex]::Escape($node) + '"\)')) {
        throw "'$node' must work for any Warrior before the promotion; it is gated on IsActiveFighter."
    }
}
# The Combo's STATS are set in PostUpdateEquips, for any Warrior with a chain. They used to
# be set in PostUpdate -- after the frame's item use, and ResetEffects wipes stats before the
# next -- so Flow State, Rope-a-Dope and Frenzy reached the tooltip and never a punch. And
# the Combo's damage is a melee STAT now (not a multiplier inside the punch), so the weapon's
# damage on the tooltip climbs with the chain (owner: "no se ve que cambie el dano del arma").
$statBlock = [regex]::Match($fighter, 'public override void PostUpdateEquips\(\)\s*\{([\s\S]+?)\n        \}').Groups[1].Value
if ([string]::IsNullOrEmpty($statBlock)) { throw "FighterPlayer needs PostUpdateEquips for the Combo's stats." }
if ($statBlock -notmatch '^\s*if \(!IsActiveWarrior\(\) \|\| Combo <= 0\)') { throw "The Combo stat block runs for any Warrior with Combo > 0 (found a different gate)." }
if ($statBlock -notmatch 'Player\.GetDamage\(DamageClass\.Melee\) \+= GetComboMultiplier\(\) - 1f;') { throw "Combo Instinct / Limit Breaker must be applied as melee damage STAT (visible on the weapon), from GetComboMultiplier." }
foreach ($pair in @(
    @{ N = "Flow State";       P = 'HasActivePassive\("Flow State"\)\)\s*\{\s*Player\.GetAttackSpeed\(DamageClass\.Melee\) \+= Combo \* 0\.006f;' },
    @{ N = "Perfect Rhythm";   P = 'HasActivePassive\("Perfect Rhythm"\)\)\s*\{\s*Player\.moveSpeed \+= Combo \* 0\.005f;' },
    @{ N = "Rope-a-Dope";      P = 'HasActivePassive\("Rope-a-Dope"\)\)\s*\{\s*Player\.endurance \+= 0\.08f;' },
    @{ N = "Perpetual Motion"; P = 'HasActivePassive\("Perpetual Motion"\)\)\s*\{\s*Player\.GetDamage\(DamageClass\.Melee\) \+= 0\.15f;' })) {
    if ($statBlock -notmatch $pair.P) { throw "'$($pair.N)' must set its stat inside PostUpdateEquips, where it reaches the punch." }
}
$postUpdate = [regex]::Match($fighter, 'public override void PostUpdate\(\)\s*\{([\s\S]+?)\n        \}').Groups[1].Value
if ($postUpdate -match 'GetDamage\(|GetAttackSpeed\(|moveSpeed \+=|endurance \+=') { throw "No stat may be set in PostUpdate: it is wiped before the next frame's item use." }
if ($punch -match 'multiplier \*=\s*fighterPlayer\.GetComboMultiplier\(\);') { throw "The punch must not multiply the Combo damage in again: it is already in the melee stat." }
if ($fighter -notmatch 'public override void OnHurt\(Player\.HurtInfo info\)\s*\{\s*if \(!IsActiveWarrior\(\)\)') { throw "Any Warrior's Combo is at risk on hurt (Thousand Cuts and Sure Footing matter pre-hardmode)." }
if ($comboUi -notmatch 'fighterPlayer\.IsActiveWarrior\(\)') { throw "The Combo HUD must show for any Warrior building one, not only the promoted Fighter." }
# ...and the promotion keeps what is the promotion's.
if ($fighter -notmatch 'int tier = IsActiveFighter\(\)\s*\?\s*MechanicTier\.Current\(\)\s*:\s*MechanicTier\.Awakened;') { throw "The deepening tiers (the chain learning to hold) stay the promoted Fighter's." }
if ($skill -notmatch 'if \(!fighter\.IsActiveFighter\(\)\)\s*\{\s*return;') { throw "The Remate stays the promoted Fighter's." }


# --- Combo is passive-driven: every Combo-branch node is read in FighterPlayer -
foreach ($node in @(
    "Combo Instinct", "Limit Breaker", "Flow State", "Perfect Rhythm",
    "Adrenaline Rush", "Unbroken Chain", "Rapid Blows", "Thousand Cuts",
    "Perpetual Motion")) {
    if ($fighter -notmatch ('HasActivePassive\("' + [regex]::Escape($node) + '"\)')) {
        throw "FighterPlayer should read the Combo passive '$node' (its effect is passive-driven)."
    }
}

# --- Those Combo nodes must NOT still give flat stats in EterniaStatsPlayer ---
foreach ($node in @("Combo Instinct", "Flow State", "Perfect Rhythm",
                    "Rapid Blows", "Unbroken Chain", "Thousand Cuts")) {
    if ($stats -match ('HasActivePassive\(soulPlayer\.ActiveSoul, "' + [regex]::Escape($node) + '"\)')) {
        throw "'$node' should modify the Combo in FighterPlayer, not give a flat stat in EterniaStatsPlayer."
    }
}

# --- Conservation on hurt + generation on crit/point-blank --------------------
if ($fighter -notmatch "OnHurt" -or $fighter -notmatch "ComboGainForHit") {
    throw "FighterPlayer should lose Combo on hurt (unless conserved) and expose ComboGainForHit."
}

# --- Frenzy at max Combo (keystone) ------------------------------------------
if ($fighter -notmatch "AtMaxCombo" -or $registry -notmatch "FRENZY") {
    throw "Max Combo should grant Frenzy (Perpetual Motion keystone)."
}

# --- The Remate finisher is the GANCHO (2026-09-16) --------------------------------------------
# It was a shockwave around the player -- the Swordsman's Crimson Execution in other clothes
# (owner: "eso no seria similar al espadachin"). Now the Skill key throws a huge fist at the
# cursor, as far as the reach, that hits the FIRST foe it meets for 30 + 10 x Combo and launches
# it; what stands beside the impact takes half. Direction is the player's; a fist that finds
# nothing gives half the Combo back.
$remate = Get-Content -Raw (Join-Path $c "Projectiles\FighterRemateProjectile.cs")
if ($skill -notmatch "class FighterSkillPlayer\s*:\s*ModPlayer" -or
    $skill -notmatch "EterniaKeybinds\.SkillKey" -or
    $skill -notmatch "int spent = fighter\.Combo;" -or
    $skill -notmatch "fighter\.Combo = kept;") {
    throw "FighterSkillPlayer should spend the Combo on the Remate via the Skill key."
}
if ($skill -match "SimpleStrikeNPC") { throw "The Remate is no longer a strike around the player; it is thrown (FighterRemateProjectile)." }
if ($skill -notmatch '\(Main\.MouseWorld - Player\.Center\)\.SafeNormalize\(Vector2\.UnitX \* Player\.direction\)') { throw "The gancho flies toward the cursor (the facing when the cursor is on the player)." }
if ($skill -notmatch 'private bool AnyTargetInPath\(Vector2 direction, float reach\)' -or $skill -notmatch 'FighterRemateProjectile\.HalfWidth \+ half') { throw "NOTHING IN REACH means nothing in the fist's PATH: within the reach along the direction and within the fist's width of it." }
if ($skill -notmatch 'int damage = \(int\)\(\(30 \+ combo \* 10\) \* AccRemateDamageMult\);') { throw "The gancho's damage is 30 + 10 x Combo, times the set." }
if ($skill -notmatch 'public const float LaunchKnockback = 12f;' -or $skill -notmatch 'LaunchKnockback,\s*Player\.whoAmI,\s*combo,\s*knockout \? 1f : 0f,\s*reach\)') {
    throw "The gancho is thrown with a launcher's knockback (12) and carries the Combo spent, the Knockout flag and the reach in ai[0..2]."
}
if ($skill -notmatch 'ModContent\.ProjectileType<FighterRemateProjectile>\(\)') { throw "The Remate spawns FighterRemateProjectile." }
if ($remate -notmatch 'Projectile\.penetrate = 1;' -or $remate -notmatch 'Projectile\.usesLocalNPCImmunity = true;') { throw "The gancho hits the FIRST foe it meets, once." }
if ($remate -notmatch 'Projectile\.timeLeft = \(int\)System\.Math\.Ceiling\(reach / Speed\);') { throw "The gancho flies exactly the reach (ai[2]) and is gone, on every client alike." }
if ($remate -notmatch 'ModContent\.ProjectileType<FistBurst>\(\),\s*System\.Math\.Max\(1, Projectile\.damage / 2\),' -or $remate -notmatch 'Main\.projectile\[index\]\.localAI\[1\] = target\.whoAmI \+ 1;') {
    throw "The impact splashes half the blow through a FistBurst that skips the launched foe (its index in localAI[1])."
}
$burstSrc = Get-Content -Raw (Join-Path $c "Projectiles\FistBurst.cs")
if ($burstSrc -notmatch 'public override bool\? CanHitNPC\(NPC target\)[\s\S]{0,200}target\.whoAmI == \(int\)Projectile\.localAI\[1\] - 1') { throw "FistBurst must skip the foe named in localAI[1]." }
if ($remate -notmatch 'if \(landed \|\| Main\.myPlayer != Projectile\.owner\)[\s\S]{0,320}AddCombo\(spent / 2\)') { throw "A gancho that finds nothing gives half the Combo back (owner side, only when it did not land)." }
if ($remate -notmatch 'Projectile\.rotation = Projectile\.velocity\.ToRotation\(\) \+ MathHelper\.PiOver2;') { throw "The fist leads with its knuckles along the flight." }
if (-not (Test-Path (Join-Path $c "Projectiles\FighterRemateProjectile.png"))) { throw "The gancho needs its sprite (tools/gen_punches.ps1)." }

# --- The drain accelerates when you stop hitting (2026-09-16) -----------------------------------
# Owner: "que si no pegas la barra se baje mas rapido para que sientan un castigo de no pegar, en
# un futuro la velocidad de bajada se mejorara con el arbol de pasivas". Half a second of grace,
# then the window bleeds out faster every tick; ComboDrainMult is the hook the tree will pull.
if ($fighter -notmatch 'public const int ComboDrainGraceTicks = 30;' -or $fighter -notmatch 'public const int ComboDrainRampTicks = 24;') {
    throw "The drain has a 30-tick grace and ramps every 24 ticks."
}
if ($fighter -notmatch 'public float ComboDrainMult = 1f;' -or $fighter -notmatch 'ComboDrainMult = 1f;\s*\}') { throw "ComboDrainMult is the tree's hook: public, and reset to 1 every frame." }
if ($fighter -notmatch 'public float ComboDrainRate =>\s*1f \+ System\.Math\.Max\(0, ticksSinceHit - ComboDrainGraceTicks\) / \(float\)ComboDrainRampTicks \* ComboDrainMult;') {
    throw "ComboDrainRate = 1 + max(0, sinceHit - grace) / ramp * ComboDrainMult."
}
if ($fighter -notmatch 'drainCarry \+= ComboDrainRate;[\s\S]{0,120}ComboTimer -= drain;') { throw "The window must drain by ComboDrainRate per tick (fractions carried over), not by 1." }
if ($fighter -match 'ComboTimer--;') { throw "The flat one-per-tick drain is gone." }
if ($fighter -notmatch 'ComboTimer = EffectiveComboDuration;\s*ticksSinceHit = 0;\s*drainCarry = 0f;') { throw "A hit restarts the window AND the drain (AddCombo)." }
if ($fighter -notmatch 'public void RestartWindow\(\)[\s\S]{0,200}ticksSinceHit = 0;') { throw "RestartWindow resets the drain too (the Remate uses it)." }
if ($skill -notmatch 'fighter\.RestartWindow\(\);' -or $skill -match 'fighter\.ComboTimer =') { throw "The Remate restarts the chain through FighterPlayer.RestartWindow, never by writing ComboTimer." }

# --- The readout: the count pops, the meter reads the real window and reddens with the drain --
$comboUi = Get-Content -Raw (Join-Path $c "UI\FighterComboUI.cs")
if ($comboUi -match '/ 120f') { throw "The window meter must read ComboWindowNow, not a hard-coded 120." }
if ($comboUi -notmatch 'fighterPlayer\.ComboTimer / \(float\)window' -or $comboUi -notmatch 'fighterPlayer\.ComboWindowNow') { throw "The window meter is ComboTimer over ComboWindowNow." }
if ($comboUi -notmatch 'fighterPlayer\.ComboDrainRate') { throw "The meter must show the drain (ComboDrainRate): it reddens and flickers as the chain bleeds out." }
if ($comboUi -notmatch 'if \(combo > lastCombo\)\s*\{\s*popTicks = PopLength;') { throw "The count pops on every hit." }
if ($comboUi -notmatch 'fighterPlayer\.HoldingPeak') { throw "A held peak (Perfected) shows as a full gold meter." }
if ($comboUi -notmatch 'FighterSkillPlayer\.MinCombo' -or $comboUi -notmatch '"REMATE"') { throw "A ready Remate is tagged (promoted Fighter, Combo >= MinCombo)." }
if ($comboUi -match 'SkillKey|GetAssignedKeys') { throw "The readout never prints the skill key (players rebind)." }
if ($comboUi -notmatch 'Segments = 13') { throw "The window meter is a 13-segment gauge like the mod's other gauges." }

# --- Punch: full damage point-blank, much less at reach ----------------------
# Owner, 2026-09-16: point-blank is "10 bloques aproximado", the rest scaled from it. Ten,
# twenty, thirty-five tiles (16 px each); Combo generation reads the same point-blank band.
if ($punch -notmatch "public const float PointBlankRange = 160f;" -or
    $punch -notmatch "public const float CloseRange = 320f;" -or
    $punch -notmatch "public const float MidRange = 560f;") {
    throw "FighterPunchProjectile's bands are 160 / 320 / 560 px (10 / 20 / 35 tiles)."
}
if ($punch -notmatch "distance <= PointBlankRange\)[\s\S]{0,80}multiplier = 1f;" -or
    $punch -notmatch "distance <= CloseRange\)[\s\S]{0,80}multiplier = 0\.8f;" -or
    $punch -notmatch "distance <= MidRange\)[\s\S]{0,80}multiplier = 0\.65f;" -or
    $punch -notmatch "multiplier = 0\.5f;") {
    throw "FighterPunchProjectile should do 100 / 80 / 65 / 50 % across its four bands."
}
if ($punch -notmatch "Projectile\.Center\) <= PointBlankRange;") {
    throw "Point-blank Combo generation (Rapid Blows, Bare-Knuckle) must use the same PointBlankRange."
}
if ($punch -match "<= 60f") { throw "The old 60 px point-blank is gone; use the named bands." }

Write-Host "Fighter combo source smoke test passed."
