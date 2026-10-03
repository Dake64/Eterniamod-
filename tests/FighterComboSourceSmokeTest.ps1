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
                    "Unbroken Chain", "Rapid Blows", "Thousand Cuts", "Counterpunch",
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

# --- The Remate OPENS A GATE (2026-09-16) ---------------------------------------------------------
# Spending the chain on one blow was a wash: the chain IS the Peleador's damage. Owner: "que
# dependa de cuanto combo gastes te den beneficios momentaneos... algo tipo Rock Lee", each
# gate with its own name, the ladder growing at Plantera and the Moon Lord. The Skill key
# spends the chain to open a gate (power and length scale with what was spent; every punch
# inside rebuilds the chain faster) and throws the Gancho at the cursor as the opening blow.
$gates = Get-Content -Raw (Join-Path $c "Progression\FighterGates.cs")
$remate = Get-Content -Raw (Join-Path $c "Projectiles\FighterRemateProjectile.cs")
$ceremony = Get-Content -Raw (Join-Path $c "Systems\AwakeningCeremony.cs")
$eternal = Get-Content -Raw (Join-Path $c "NPCs\EternalNPC.cs")

# The five gates, named, and the world's cap on how many can open.
# 2026-09-17, the owner on the first version: "cuando llegaras a tope de tu combo lo sacrifiques
# no importa cuanto sea y te de un buffo, entonces cuando sea la segunda vez el primer buffo se
# te conserva y se te agrega otro". The gate is no longer picked by the size of one sacrifice
# (8/16/24/32/40): a sacrifice at MAX Combo opens the FIRST gate, the next one the NEXT, on top.
if ($gates -match 'Threshold|GateFor\(') { throw "No thresholds: the gates open one after another, one sacrifice at max Combo each." }
foreach ($name in @("Gate of Breath", "Gate of Pulse", "Gate of Blood", "Gate of Bone", "Gate of Dusk")) {
    if ($gates -notmatch [regex]::Escape('"' + $name + '"')) { throw "The gates have characteristic names; '$name' is missing." }
}
$highest = [regex]::Match($gates, 'public static int HighestFor\(int tier\)([\s\S]+?)\n        \}').Groups[1].Value
if ($highest -notmatch 'MechanicTier\.Perfected\)[\s\S]{0,40}return 5;' -or $highest -notmatch 'MechanicTier\.Deepened\)[\s\S]{0,40}return 4;' -or $highest -notmatch 'return 3;\s*$') {
    throw "Three gates at the Awakening, the fourth at Plantera (Deepened), the fifth at the Moon Lord (Perfected)."
}
if ($gates -notmatch 'BaseDurationTicks = 180;' -or $gates -notmatch 'DurationPerCombo = 6;' -or $gates -notmatch 'SpentCap = 40;' -or $gates -notmatch 'ClimbTicks = 60;') { throw "The first sacrifice sets 3 s + 0.1 s per Combo spent (capped at 40 spent); every gate on top adds a second." }
# 2026-10-03, the balance (tools/sim_fighter_gates.ps1; a player beat Skeletron Prime in Master Mode
# in about thirty seconds): +1.5% / +1% / +1% per Combo and +10% / +8% / +8% a gate, with the
# gates never closing, was +83% to +136% at every stage. Lower now, and growing with the world.
if ($gates -notmatch 'DamagePerCombo = 0\.01f;' -or $gates -notmatch 'AttackSpeedPerCombo = 0\.005f;' -or $gates -notmatch 'MoveSpeedPerCombo = 0\.005f;') { throw "A gate gives +1% damage, +0.5% attack speed and +0.5% move speed per Combo spent." }
$tierPower = [regex]::Match($gates, 'public static float TierPower\(int tier\)([\s\S]+?)\n        \}').Groups[1].Value
if ($tierPower -notmatch 'MechanicTier\.Perfected\)[\s\S]{0,40}return 1\.75f;' -or $tierPower -notmatch 'MechanicTier\.Deepened\)[\s\S]{0,40}return 1\.25f;' -or $tierPower -notmatch 'return 1f;\s*$') {
    throw "The gates' damage and attack speed grow with the world: x1.25 after Plantera (Deepened), x1.75 after the Moon Lord (Perfected)."
}

# The press: at MAX Combo (whatever the cap) the chain is sacrificed, the first gate opens or
# the next one on top of the open ones (or the world's last gate burns on), the gancho flies --
# no target check (the gate is the prize). Below max the key says how far you are; the cooldown
# only exists between chains, once every gate has closed.
if ($skill -notmatch "int spent = fighter\.Combo;" -or $skill -notmatch "fighter\.Combo = kept;") { throw "The Remate sacrifices the chain (Relentless keeps ten, the set refunds a share)." }
if ($skill -notmatch 'if \(!fighter\.AtMaxCombo\)\s*\{\s*Announce\(\$"COMBO \{fighter\.Combo\}/\{fighter\.EffectiveMaxCombo\}"') { throw "The sacrifice is the whole chain AT ITS CAP, whatever the cap is; below it the key says COMBO x/max." }
if ($skill -notmatch 'if \(!GateOpen && !skill\.CanUseSkill\(\)\)') { throw "The cooldown only bites between chains: with a gate open the next sacrifice is the point." }
if ($skill -match 'MinCombo') { throw "MinCombo is gone: max Combo is the only threshold." }
if ($skill -match "NOTHING IN REACH" -or $skill -match "AnyTargetInPath") { throw "A gate opens whether or not anything is in the gancho's path: the state is the prize." }
if ($skill -notmatch 'int highest = FighterGates\.HighestFor\(MechanicTier\.Current\(\)\);') { throw "The world caps how many gates can open (HighestFor)." }
if ($skill -notmatch 'if \(!GateOpen\)\s*\{\s*OpenGate\(1, spent\);' -or $skill -notmatch 'else if \(GateTier < highest\)\s*\{[\s\S]{0,160}OpenGate\(GateTier \+ 1, spent\);' -or $skill -notmatch 'OpenGate\(GateTier, spent\);[\s\S]{0,200}BURNS ON - x\{spent\}!') { throw "First sacrifice: gate 1. Next: the next gate on top. At the world's last gate: it burns on (more power, no time)." }
if ($skill -match 'IS OPEN') { throw "A press with a gate open is the next sacrifice, not a failure." }
if ($skill -match 'SetCooldown\(\s*GateDuration') { throw "The cooldown is no longer set at the opening (it would block the next gate)." }
$close = [regex]::Match($skill, 'private void CloseGate\(\)([\s\S]+?)\n        \}').Groups[1].Value
if ($close -notmatch 'SetCooldown\(\s*fighter\.HasActivePassive\("Ring General"\) \? Cooldown - 120 : Cooldown\);' -or $skill -notmatch 'private const int Cooldown = 600;') { throw "The rest between chains (10 s, 8 s with Ring General; 1.5 s until 2026-10-03) starts when the gates close." }
if ($skill -notmatch 'bool fresh = !GateOpen;' -or $skill -notmatch 'GateSpent = System\.Math\.Min\(\(fresh \? 0 : GateSpent\) \+ spent, FighterGates\.SpentCap\);') { throw "OpenGate: a fresh chain starts its power from zero; every next sacrifice ADDS to it (capped)." }
if ($skill -notmatch 'float durationMult =\s*AccGateDurationMult \* \(fighter\.HasActivePassive\("Open Stance"\) \? 1\.25f : 1f\);' -or $skill -notmatch 'bool climb = !fresh && gate > GateTier;' -or $skill -notmatch 'if \(fresh\)\s*\{\s*GateTicksLeft = FighterGates\.DurationTicks\(spent, durationMult\);' -or $skill -notmatch 'else if \(climb\)\s*\{\s*GateTicksLeft \+= \(int\)\(FighterGates\.ClimbTicks \* durationMult\);') { throw "OpenGate: the FIRST sacrifice sets the clock, every gate on top adds a second (both through the tree's duration hook), a stoke adds none." }
if ($skill -match 'System\.Math\.Max\(GateTicksLeft, duration\)') { throw "A sacrifice no longer sets the clock again (2026-10-03: the stoke at the last gate kept the gates open for good)." }
if ($skill -notmatch 'GateSpent = 0;') { throw "The power resets when the gates close." }
foreach ($hook in @("AccGateDurationMult = 1f;", "AccGatePowerMult = 1f;")) {
    if ($skill -notmatch [regex]::Escape($hook)) { throw "FighterSkillPlayer must reset the tree's gate hook '$hook' every frame." }
}

# Death (2026-09-18 audit) closes every gate at once, with no ceremony and no closing Gancho.
$gateKill = [regex]::Match($skill, 'public override void Kill\(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource\)([\s\S]+?)\n        \}').Groups[1].Value
if ($gateKill -notmatch 'GateTier = 0;' -or $gateKill -notmatch 'GateTicksLeft = 0;' -or $gateKill -notmatch 'openingTicks = 0;') { throw "FighterSkillPlayer.Kill must close the gates (tier, timer, opening)." }
if ($gateKill -match 'CloseGate\(\)') { throw "Death closes the gates without CloseGate's Gancho or cooldown." }

# The gate's power lands before item use (PostUpdateEquips), never in PostUpdate.
$gateStats = [regex]::Match($skill, 'public override void PostUpdateEquips\(\)\s*\{([\s\S]+?)\n        \}').Groups[1].Value
if ($gateStats -notmatch 'float powerMult =\s*AccGatePowerMult\s*\* \(Player\.GetModPlayer<FighterPlayer>\(\)\.HasActivePassive\("Inner Gate"\) \? 1\.25f : 1f\);' -or $gateStats -notmatch 'float tierPower = FighterGates\.TierPower\(MechanicTier\.Current\(\)\);' -or $gateStats -notmatch 'GateDamageBonus = FighterGates\.DamageBonus\(GateTier, GateSpent, powerMult \* tierPower\);' -or $gateStats -notmatch 'GateAttackSpeedBonus = FighterGates\.AttackSpeedBonus\(GateTier, GateSpent, powerMult \* tierPower\);' -or $gateStats -notmatch 'GateMoveSpeedBonus = FighterGates\.MoveSpeedBonus\(GateTier, GateSpent, powerMult\);' -or $gateStats -notmatch 'Player\.GetDamage\(DamageClass\.Melee\) \+= GateDamageBonus;' -or $gateStats -notmatch 'Player\.GetAttackSpeed\(DamageClass\.Melee\) \+= GateAttackSpeedBonus;' -or $gateStats -notmatch 'Player\.moveSpeed \+= GateMoveSpeedBonus;') {
    throw "The open gates' damage, attack speed and move speed come from FighterGates.*Bonus (per Combo sacrificed AND a step per gate, times the tree's hook), set in PostUpdateEquips and kept for the readout."
}
# A REAL power-up (owner, 2026-09-17: "no siento que sea un verdadero powerup"): a step per open
# gate on top of the Combo sacrificed, the body transformed, the punch grown, the numbers shown.
if ($gates -notmatch 'DamagePerGate = 0\.05f;' -or $gates -notmatch 'AttackSpeedPerGate = 0\.05f;' -or $gates -notmatch 'MoveSpeedPerGate = 0\.05f;') { throw "Each open gate is a step of its own: +5% damage, +5% attack speed, +5% move speed (+10 / +8 / +8 until 2026-10-03)." }
if ($gates -notmatch '\(DamagePerCombo \* spent \+ DamagePerGate \* gate\) \* powerMult;' -or $gates -notmatch '\(AttackSpeedPerCombo \* spent \+ AttackSpeedPerGate \* gate\) \* powerMult;' -or $gates -notmatch '\(MoveSpeedPerCombo \* spent \+ MoveSpeedPerGate \* gate\) \* powerMult;') { throw "FighterGates.*Bonus = (per Combo x sacrificed + per gate x gates) x the power hook." }
if ($skill -notmatch 'public float GateDamageBonus;' -or $skill -notmatch 'GateDamageBonus = 0f;') { throw "The gates' bonus this frame is public for the readout, and reset each frame." }
foreach ($layer in @('Player\.armorEffectDrawShadowSubtle = true;', 'if \(GateTier >= 2\)\s*\{\s*Player\.armorEffectDrawShadow = true;', 'if \(GateTier >= 3\)\s*\{\s*Player\.armorEffectDrawOutlines = true;', 'if \(GateTier >= 4\)\s*\{\s*Player\.armorEffectDrawShadowEOCShield = true;', 'if \(GateTier >= 5\)\s*\{\s*Player\.armorEffectDrawOutlinesForbidden = true;')) {
    if ($gateStats -notmatch $layer) { throw "The body shows the gates, one armour-effect layer more per gate (PostUpdateEquips): $layer" }
}
$auraBody = [regex]::Match($skill, 'public override void PostUpdate\(\)\s*\{([\s\S]+?)\n        \}').Groups[1].Value
if ($auraBody -notmatch 'for \(int i = 0; i < GateTier; i\+\+\)\s*\{\s*Dust d = Dust\.NewDustDirect\(Player\.position, Player\.width, Player\.height, DustID\.GoldFlame\);' -or $auraBody -notmatch '0\.5f \+ 0\.25f \* GateTier') { throw "The aura is a flame: one tongue per gate every frame, and light to match." }
if ($gates -notmatch 'PunchScalePerGate = 0\.12f;' -or $gates -notmatch 'PunchSpeedPerGate = 0\.06f;' -or $gates -notmatch 'PunchShakeFromGate = 3;') { throw "The punch grows 12% and speeds up 6% per gate, and rocks the camera from the third." }
if ($punch -notmatch 'if \(gates\.GateOpen\)\s*\{\s*gate = gates\.GateTier;\s*float grow = 1f \+ Progression\.FighterGates\.PunchScalePerGate \* gate;' -or $punch -notmatch 'Projectile\.scale \*= grow;\s*Projectile\.width = \(int\)\(Projectile\.width \* grow\);\s*Projectile\.height = \(int\)\(Projectile\.height \* grow\);' -or $punch -notmatch 'Projectile\.velocity \*= 1f \+ Progression\.FighterGates\.PunchSpeedPerGate \* gate;') { throw "A punch thrown inside the gates is bigger (sprite AND hitbox) and faster, one step per gate (LookAtFist)." }
if ($punch -notmatch 'if \(gate > 0\)\s*\{\s*Color color = Progression\.FighterGates\.ColorOf\(gate\);') { throw "Inside the gates the punch trails the gate's colour." }
if ($punch -notmatch 'gate >= Progression\.FighterGates\.PunchShakeFromGate && Projectile\.owner == Main\.myPlayer[\s\S]{0,400}PunchCameraModifier\(') { throw "From the third gate every hit rocks the camera, on the owner's screen." }
if ($comboUi -notmatch '\$"\+\{damage\}% DMG  \+\{speed\}% SPD"' -or $comboUi -notmatch 'gates\.GateDamageBonus \* 100f' -or $comboUi -notmatch 'gates\.GateAttackSpeedBonus \* 100f') { throw "The readout shows the gates' power in numbers under the timer." }
# Gate of Bone (4): no knockback and no debuff can touch you. (Owner, 2026-09-17: "checa que los
# buffos que dan las puertas no tengan en comun con el arbol": it gave damage reduction, which
# Rope-a-Dope and the keystone already do.) The Soul penalties, the sicknesses that pace potions
# / mana / the Rod of Discord and the bosses' own mechanics are never refused.
if ($gateStats -notmatch 'if \(GateTier >= 4\)\s*\{\s*Player\.noKnockback = true;\s*FighterGates\.BoneImmunity\(Player\);') { throw "Gate of Bone (4): no knockback and immunity to debuffs (BoneImmunity), in PostUpdateEquips." }
if ($gateStats -match 'endurance' -or $skill -match 'BoneDamageReduction') { throw "No gate gives damage reduction: that is Rope-a-Dope's and the keystone's (the tree)." }
if ($skill -notmatch 'if \(gate >= 4\)\s*\{\s*FighterGates\.BoneShakeOff\(Player\);') { throw "The Gate of Bone shakes off the debuffs already on the body when it opens." }
$bone = [regex]::Match($gates, 'public static bool BoneCanRefuse\(int buffType\)([\s\S]+?)\n        \}').Groups[1].Value
if ($bone -notmatch 'Main\.debuff\[buffType\]') { throw "Bone refuses DEBUFFS only." }
foreach ($kept in @('BuffID\.PotionSickness', 'BuffID\.ManaSickness', 'BuffID\.ChaosState', 'BuffID\.Horrified', 'BuffID\.TheTongue', 'BuffID\.MoonLeech', 'BuffID\.NoBuilding', 'ModContent\.BuffType<SoulLessDebuff>\(\)', 'ModContent\.BuffType<SoulViolationDebuff>\(\)')) {
    if ($bone -notmatch ('buffType != ' + $kept)) { throw "Bone must never refuse $kept (Soul penalties, sicknesses and boss mechanics stay)." }
}
if ($gates -notmatch 'public static void BoneImmunity\(Player player\)[\s\S]{0,300}player\.buffImmune\[type\] = true;' -or $gates -notmatch 'public static void BoneShakeOff\(Player player\)[\s\S]{0,300}player\.DelBuff\(slot\);') { throw "BoneImmunity sets buffImmune for every refusable debuff; BoneShakeOff removes the ones already on." }
$skillPost = [regex]::Match($skill, 'public override void PostUpdate\(\)\s*\{([\s\S]+?)\n        \}').Groups[1].Value
if ($skillPost -match 'GetDamage\(|GetAttackSpeed\(|moveSpeed \+=|endurance \+=') { throw "No gate stat may be set in PostUpdate (wiped before the next frame's item use)." }
if ($skillPost -notmatch 'GateTicksLeft--;' -or $skillPost -notmatch 'if \(GateTicksLeft == 0\)\s*\{\s*CloseGate\(\);') { throw "The gate runs down in PostUpdate and closes at zero." }
# The named effects: Breath in the Combo's gain, Pulse in OnHurt, Blood on a landed punch, Dusk at the close.
if ($fighter -notmatch 'GetModPlayer<FighterSkillPlayer>\(\)\.GateOpen\)\s*\{\s*gain \+= Progression\.FighterGates\.BreathExtraCombo;') { throw "Gate of Breath: every punch inside a gate builds +1 Combo more (ComboGainForHit)." }
# Gate of Pulse (2+): every punch PULSES -- a FistBurst of half the blow, three tiles around the
# foe, skipping the foe. (It used to keep the chain through a hit taken: Thousand Cuts, the node
# every deep Peleador has. A gate never repeats the tree.)
if ($fighter -match 'gates\.GateOpen && gates\.GateTier >= 2\)\s*\{\s*return;' -or [regex]::Match($fighter, 'public override void OnHurt\(Player\.HurtInfo info\)([\s\S]+?)\n        \}').Groups[1].Value -match 'GetModPlayer<FighterSkillPlayer>|GateOpen|GateTier') { throw "OnHurt no longer reads the gates: keeping the chain through a hit is Thousand Cuts' (the tree)." }
if ($gates -notmatch 'PulseRadius = 48;' -or $gates -notmatch 'PulseFraction = 0\.5f;') { throw "The pulse reaches three tiles (48 px) around the foe for half the blow." }
if ($fighter -notmatch 'public void OnPunchLanded\(NPC target, NPC\.HitInfo hit, int damageDone\)' -or $fighter -notmatch 'if \(gates\.GateTier >= 2 && target != null\)\s*\{\s*Items\.Weapons\.Fighter\.FistEffects\.Burst\(\s*Player,\s*target\.Center,\s*Progression\.FighterGates\.PulseRadius,\s*System\.Math\.Max\(1, \(int\)\(hit\.SourceDamage \* Progression\.FighterGates\.PulseFraction\)\),\s*0,\s*Terraria\.ID\.DustID\.GoldFlame,\s*target\);') { throw "Gate of Pulse (2+): a landed punch bursts half its damage three tiles around the foe, skipping the foe (OnPunchLanded)." }
if ($fighter -notmatch 'if \(gates\.GateTier < 3\)\s*\{\s*return;' -or $fighter -notmatch 'damageDone \* Progression\.FighterGates\.BloodLifesteal') { throw "Gate of Blood (3+): a landed punch heals 3% of its damage (OnPunchLanded)." }
if ($punch -notmatch 'fighterPlayer\.OnPunchLanded\(target, hit, damageDone\);') { throw "The punch must report its foe, its hit and its damage to OnPunchLanded (Pulse, Blood)." }
if ($gates -notmatch 'BloodLifesteal = 0\.015f;') { throw "The Gate of Blood heals 1.5% of a punch (owner, 2026-09-17: the 3% healed too much)." }
$burstHelper = Get-Content -Raw (Join-Path $c "Items\Weapons\Fighter\FistEffects.cs")
if ($burstHelper -notmatch 'public static void Burst\(Player owner, Vector2 center, int radius, int damage, int buff, int dust, NPC exclude = null\)' -or $burstHelper -notmatch 'Main\.projectile\[index\]\.localAI\[1\] = exclude\.whoAmI \+ 1;') { throw "FistEffects.Burst must take the foe to skip and put its index in the burst's localAI[1]." }
$close = [regex]::Match($skill, 'private void CloseGate\(\)([\s\S]+?)\n        \}').Groups[1].Value
if ($close -notmatch 'if \(gate < 5\)\s*\{\s*return;' -or $close -notmatch '(?m)^\s*Throw\(fighter\.Combo, radius,' -or $close -match 'fighter\.Combo = ') { throw "Gate of Dusk (5): the gate closes with a Gancho of its own at the nearest foe, worth the current chain, without spending it." }

# The opening blow: the gancho at the cursor, first foe, launcher, splash, no refund.
if ($skill -notmatch '\(Main\.MouseWorld - Player\.Center\)\.SafeNormalize\(Vector2\.UnitX \* Player\.direction\)') { throw "The gancho flies toward the cursor (the facing when the cursor is on the player)." }
if ($skill -notmatch 'int damage = \(int\)\(\(30 \+ combo \* 10\) \* AccRemateDamageMult\);') { throw "The gancho's damage is 30 + 10 x Combo, times the set." }
if ($skill -notmatch 'public const float LaunchKnockback = 12f;' -or $skill -notmatch 'LaunchKnockback,\s*Player\.whoAmI,\s*combo,\s*knockout \? 1f : 0f,\s*reach\)') { throw "The gancho is thrown with a launcher's knockback (12) and carries the Combo, the Knockout flag and the reach in ai[0..2]." }
if ($remate -notmatch 'Projectile\.penetrate = 1;' -or $remate -notmatch 'Projectile\.usesLocalNPCImmunity = true;') { throw "The gancho hits the FIRST foe it meets, once." }
if ($remate -notmatch 'Projectile\.timeLeft = \(int\)System\.Math\.Ceiling\(reach / Speed\);') { throw "The gancho flies exactly the reach (ai[2]) and is gone, on every client alike." }
if ($remate -notmatch 'ModContent\.ProjectileType<FistBurst>\(\),\s*System\.Math\.Max\(1, Projectile\.damage / 2\),' -or $remate -notmatch 'Main\.projectile\[index\]\.localAI\[1\] = target\.whoAmI \+ 1;') { throw "The impact splashes half the blow through a FistBurst that skips the launched foe (its index in localAI[1])." }
$burstSrc = Get-Content -Raw (Join-Path $c "Projectiles\FistBurst.cs")
if ($burstSrc -notmatch 'public override bool\? CanHitNPC\(NPC target\)[\s\S]{0,200}target\.whoAmI == \(int\)Projectile\.localAI\[1\] - 1') { throw "FistBurst must skip the foe named in localAI[1]." }
if ($remate -match 'AddCombo\(') { throw "A gancho that finds nothing gives nothing back: the gate it opened was the prize." }
if ($remate -notmatch 'Projectile\.rotation = Projectile\.velocity\.ToRotation\(\) \+ MathHelper\.PiOver2;') { throw "The fist leads with its knuckles along the flight." }
if (-not (Test-Path (Join-Path $c "Projectiles\FighterRemateProjectile.png"))) { throw "The gancho needs its sprite (tools/gen_punches.ps1)." }

# The game teaches the ladder: the Awakening, the two deepenings, the Eternal.
if ($ceremony -notmatch 'OPEN A GATE') { throw "The Awakening's lesson must teach the gate." }
if ($ceremony -notmatch 'The FOURTH GATE opens: a fourth sacrifice in the chain opens the Gate of Bone' -or $ceremony -notmatch 'The FIFTH GATE opens: a fifth sacrifice in the chain opens the Gate of Dusk') { throw "The deepening ceremonies must name the gate that Plantera and the Moon Lord open, as the next sacrifice." }
if ($ceremony -notmatch 'Your gates burn 25% stronger' -or $ceremony -notmatch 'Your gates burn 75% stronger than when you awoke') { throw "The deepening ceremonies must say the gates burn stronger with the world (FighterGates.TierPower: x1.25, x1.75)." }
if ($ceremony -notmatch 'At MAX Combo press \{KEY\} to SACRIFICE the whole chain and OPEN A GATE' -or $ceremony -notmatch 'the NEXT gate opens on top of the first, which stays') { throw "The Awakening's lesson must teach the sacrifice at max and the gates opening one on top of the other." }
if ($eternal -notmatch 'a fourth sacrifice will open' -or $eternal -notmatch 'a fifth " \+\s*"sacrifice, the Gate of Dusk, which closes with a Gancho') { throw "The Eternal tells the Peleador which gate comes next, as the next sacrifice." }
if ($comboUi -notmatch 'FighterGates\.ColorOf\(gates\.GateTier\)' -or $comboUi -notmatch '"GATE READY"' -or $comboUi -notmatch '"NEXT GATE"' -or $comboUi -notmatch '"BURN ON"' -or $comboUi -notmatch 'DrawGate\(') { throw "The Combo readout shows the open gate (its colour, its name, its time) and, at max Combo, what the key does: GATE READY, NEXT GATE or BURN ON." }
if ($comboUi -notmatch 'bool resting = !gateOpen && !skill\.CanUseSkill\(\);' -or $comboUi -notmatch 'resting \? \$"REST \{\(skill\.SkillCooldown \+ 59\) / 60\}s"') { throw "While the gates rest (10 s) the readout counts the rest down instead of promising GATE READY." }

# --- The opening grows with the gate (2026-09-17) -----------------------------------------------
# Owner: "cada vez que abras una puerta tenga animacion y que exagere la animacion depende que
# puerta estas abriendo de menor a mayor". Every number of the ceremony is a function of the
# gate: the screen side (GateOpeningUI: wash, camera punch, numeral + name, the fifth's flare)
# and the world side (OpenGate: rings, sound, the pillar in PostUpdate).
$opening = Get-Content -Raw (Join-Path $c "UI\GateOpeningUI.cs")

if ($opening -notmatch 'public static int TicksFor\(int gate\) => 22 \+ 10 \* gate;' -or $opening -notmatch 'public static float WashFor\(int gate\) => 0\.05f \+ 0\.06f \* gate;') { throw "The opening lasts longer and washes the screen deeper per gate (TicksFor, WashFor)." }
if ($opening -notmatch 'new PunchCameraModifier\(\s*at,\s*Main\.rand\.NextVector2Unit\(\),\s*1\.5f \+ 2\.5f \* gate,\s*5f \+ gate,\s*6 \+ 5 \* gate,') { throw "The camera is punched harder and longer per gate." }
if ($opening -notmatch 'float nameScale = 0\.9f \+ 0\.15f \* gate;' -or $opening -notmatch 'int glowCopies = 4 \+ 2 \* gate;' -or $opening -notmatch 'float glowSpread = 2f \+ gate;') { throw "The gate's name over the player is bigger and glows more per gate." }
if ($opening -notmatch '"I", "II", "III", "IV", "V"' -or $opening -notmatch 'FighterGates\.NameOf\(gate\)\.ToUpper\(\)' -or $opening -notmatch '\$"x\{spent\}"') { throw "The opening shows the gate's numeral, its name and the Combo it cost." }
if ($opening -notmatch 'if \(gate >= 5 && elapsed < 0\.2f\)[\s\S]{0,200}Color\.White \*') { throw "The fifth gate flares white for its first frames." }
if ($opening -notmatch 'if \(!EterniaUI\.ShouldDrawWorldOverlay\(player\)\)' -or $opening -notmatch '"Vanilla: Mouse Text"' -or $opening -notmatch 'anchor = EterniaUI\.ClampWorldAnchored\(anchor, -200, -184, 400, 116\);') { throw "The opening draws under the mouse text, only when the world overlays do, and its name stays on screen (ClampWorldAnchored)." }
if ($opening -notmatch 'if \(Main\.dedServ\)\s*\{\s*return;') { throw "The server has no camera to punch." }

if ($skill -notmatch 'openingTicks = GateOpeningUI\.TicksFor\(gate\);' -or $skill -notmatch 'if \(Player\.whoAmI == Main\.myPlayer\)\s*\{\s*GateOpeningUI\.Fire\(gate, spent, Player\.Center\);') { throw "OpenGate fires the screen-side opening for the opener only, timed by the gate." }
if ($skill -notmatch 'for \(int ring = 1; ring <= gate; ring\+\+\)' -or $skill -notmatch 'int count = 12 \+ 6 \* gate;' -or $skill -notmatch 'direction \* \(2f \+ gate \+ ring\)') { throw "OpenGate throws one ring of dust per gate, each denser, wider and faster per gate." }
if ($skill -notmatch 'SoundID\.Item74 with \{ Volume = 0\.6f \+ 0\.1f \* gate, Pitch = 0\.2f - 0\.12f \* gate \}' -or $skill -notmatch 'if \(gate >= 4\)[\s\S]{0,120}SoundID\.Roar') { throw "The opening's sound deepens per gate and roars from the fourth gate up." }
$openingBody = [regex]::Match($skill, 'private void UpdateOpening\(\)\s*\{([\s\S]+?)\n        \}').Groups[1].Value
if ($openingBody -notmatch 'if \(GateTier < 3\)' -or $openingBody -notmatch '-4f - 1\.5f \* GateTier' -or $openingBody -notmatch 'for \(int i = 0; i < GateTier - 1; i\+\+\)') { throw "From the third gate up a pillar of sparks rises off the player, taller and denser per gate (UpdateOpening)." }
if ($openingBody -match 'GetDamage\(|GetAttackSpeed\(|moveSpeed \+=|endurance \+=') { throw "The opening is a show, not a stat: nothing in UpdateOpening may touch the player's stats." }
if ($skillPost -notmatch '(?m)^\s*UpdateOpening\(\);') { throw "PostUpdate must run the opening (UpdateOpening) every frame." }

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
if ($comboUi -match 'MinCombo' -or $comboUi -notmatch 'fighterPlayer\.IsActiveFighter\(\) && fighterPlayer\.AtMaxCombo' -or $comboUi -notmatch '"GATE READY"') { throw "A ready sacrifice is tagged at MAX Combo (promoted Fighter), never by a fixed threshold." }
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
