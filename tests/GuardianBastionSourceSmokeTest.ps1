$ErrorActionPreference = "Stop"

# THE BASTION (2026-09-17). Owner, on the review of the Guardian ("checa la siguiente subclase
# del escudo" -> "si hazlo"): the Escudero had no skill -- the sheet said "Skill: READY" over
# nothing -- and its reflect was invisible and automatic. Now:
#   GUARD        builds only with the shield up: a pulse that lands (+4, +1 per further foe, 8
#                at most), a blow the raised shield takes (+12); down, two seconds of grace and
#                then a point every four ticks.
#   BASTION      at FULL Guard, with the shield up, the key PLANTS the shield: four seconds
#                without moving and without being moved, the aura at twice the reach and twice
#                the pace, a fifth less taken, and every blow COUNTED at its full weight.
#   RETALIATION  the stance ends (time, the shield lowered, the key again) and the count comes
#                back doubled, plus three per point of defense, times every aura multiplier, to
#                everything within the reflect's reach and a half. Plantera: it stuns (bosses a
#                third). Moon Lord: a tenth of it heals you, a quarter of your life at most.
# One source of numbers (GuardianBastion), the state in GuardianPlayer / GuardianSkillPlayer,
# the readout and the screen in GuardianBastionUI, the sheet and the ceremonies in step.

$repoRoot = Split-Path -Parent $PSScriptRoot
$bastion = Get-Content -Raw (Join-Path $repoRoot "Content\Progression\GuardianBastion.cs")
$guardian = Get-Content -Raw (Join-Path $repoRoot "Content\Players\GuardianPlayer.cs")
$skill = Get-Content -Raw (Join-Path $repoRoot "Content\Players\GuardianSkillPlayer.cs")
$ui = Get-Content -Raw (Join-Path $repoRoot "Content\UI\GuardianBastionUI.cs")
$aura = Get-Content -Raw (Join-Path $repoRoot "Content\Projectiles\Guardian\DefensiveAuraProjectile.cs")
$effects = Get-Content -Raw (Join-Path $repoRoot "Content\Players\SubclassEffectsPlayer.cs")
$soul = Get-Content -Raw (Join-Path $repoRoot "Content\UI\SoulUI.cs")
$ceremony = Get-Content -Raw (Join-Path $repoRoot "Content\Systems\AwakeningCeremony.cs")
$eternal = Get-Content -Raw (Join-Path $repoRoot "Content\NPCs\EternalNPC.cs")

# --- One source of numbers --------------------------------------------------------------------
foreach ($const in @(
    'GuardMax = 100;', 'GuardPerPulse = 4;', 'GuardPerExtraFoe = 1;', 'GuardPerPulseCap = 8;', 'GuardPerHit = 12;',
    'GuardGraceTicks = 120;', 'GuardDecayEvery = 4;',
    'BastionTicks = 240;', 'BastionRadiusMult = 2f;', 'BastionPulseMult = 0\.5f;', 'BastionEndurance = 0\.20f;',
    'ReturnMult = 2f;', 'DefenseToDamage = 3;', 'RetaliationRadiusMult = 1\.5f;', 'RetaliationKnockback = 8f;',
    'StunTicks = 90;', 'BossStunTicks = 30;', 'HealFraction = 0\.10f;', 'HealCapOfMaxLife = 0\.25f;', 'Cooldown = 180;')) {
    if ($bastion -notmatch $const) { throw "GuardianBastion must hold '$const' (the one place the Bastion's numbers live)." }
}
if ($bastion -notmatch 'return Math\.Max\(1, \(int\)\(\(absorbed \* ReturnMult \+ defense \* DefenseToDamage\) \* auraMult\)\);') { throw "RetaliationDamage = (absorbed x 2 + defense x 3) x the aura multiplier, one at least." }
if ($bastion -notmatch 'return Math\.Min\(GuardPerPulseCap, GuardPerPulse \+ GuardPerExtraFoe \* \(foes - 1\)\);') { throw "GuardForPulse = 4 + 1 per further foe, 8 at most." }

# --- Guard: the resource, in GuardianPlayer -----------------------------------------------------
if ($guardian -notmatch 'public int Guard;' -or $guardian -notmatch 'public bool GuardFull => Guard >= GuardianBastion\.GuardMax;' -or $guardian -notmatch 'public bool AuraUp =>') { throw "GuardianPlayer carries Guard, GuardFull and AuraUp." }
if ($guardian -notmatch 'public void OnAuraPulseLanded\(int foes\)[\s\S]{0,200}AddGuard\(GuardianBastion\.GuardForPulse\(foes\)\);') { throw "A pulse that lands builds Guard through GuardianBastion.GuardForPulse." }
if ($guardian -notmatch 'Guard = System\.Math\.Min\(GuardianBastion\.GuardMax, Guard \+ \(int\)System\.Math\.Ceiling\(amount \* AccGuardGainMult\)\);') { throw "Guard is capped at GuardMax and scaled by AccGuardGainMult." }
if ($guardian -notmatch 'if \(before < GuardianBastion\.GuardMax && GuardFull\)[\s\S]{0,120}DD2_DefenseTowerSpawn') { throw "Guard filling chimes once." }
$onHurt = [regex]::Match($guardian, 'public override void OnHurt\(Player\.HurtInfo info\)([\s\S]+?)\n        \}').Groups[1].Value
if ($onHurt -notmatch 'if \(AuraUp\)\s*\{\s*AddGuard\(GuardianBastion\.GuardPerHit\);' -or $onHurt -notmatch 'if \(bastion\.Planted\)\s*\{\s*bastion\.Absorb\(info\.SourceDamage\);') { throw "OnHurt: a blow the raised shield takes builds Guard; planted, it is counted at its SourceDamage (before defense)." }
if ($onHurt -notmatch '\.stunTimer = npc\.boss \? stun / 3 : stun;') { throw "The reflect's stagger holds a boss for a third (it hits you every second)." }
$postUpdate = [regex]::Match($guardian, 'public override void PostUpdate\(\)([\s\S]+?)\n        \}').Groups[1].Value
if ($postUpdate -notmatch 'if \(AuraUp\)\s*\{\s*guardDownTicks = 0;\s*return;' -or $postUpdate -notmatch 'guardDownTicks > GuardianBastion\.GuardGraceTicks' -or $postUpdate -notmatch 'guardDownTicks % GuardianBastion\.GuardDecayEvery == 0') { throw "Guard holds while the shield is up; down, it bleeds after the grace, a point every DecayEvery ticks." }
if ($guardian -notmatch 'if \(!IsActiveGuardian\(\)\)\s*\{\s*Guard = 0;') { throw "Guard is the promoted Guardian's: it clears when the Soul or the subclass is gone." }
foreach ($hook in @('AccGuardGainMult = 1f;', 'AccBastionDurationMult = 1f;', 'AccRetaliationMult = 1f;', 'AccRetaliationRadiusMult = 1f;')) {
    if ($guardian -notmatch [regex]::Escape($hook)) { throw "GuardianPlayer resets the equipment hook '$hook' every frame." }
}
if ($guardian -notmatch 'mult \*= GuardianBastion\.BastionRadiusMult;' -or $guardian -notmatch 'mult \*= GuardianBastion\.BastionPulseMult;') { throw "Planted, the aura's radius and pulse multipliers carry the Bastion's factors." }
# The duplicate +8 is gone: the promotion's flat bonuses live in SubclassEffectsPlayer only.
if ($guardian -match 'statDefense \+= 8' -or $guardian -match 'lifeRegen \+= 5') { throw "GuardianPlayer must not carry the promotion's flat +8 defense / +5 regen (SubclassEffectsPlayer does)." }
if ($effects -notmatch 'IsActiveSubclass\(SoulId\.Warrior, "Guardian"\)[\s\S]{0,400}statDefense \+= 8;[\s\S]{0,200}endurance \+= 0\.08f;[\s\S]{0,100}lifeRegen \+= 5;') { throw "SubclassEffectsPlayer gives the Guardian +8 defense, +8% reduction and +5 regen in one place." }

# --- The stance and the burst, in GuardianSkillPlayer ---------------------------------------------
if ($skill -notmatch 'public bool Planted => BastionTicksLeft > 0;') { throw "GuardianSkillPlayer.Planted is the stance." }
$triggers = [regex]::Match($skill, 'public override void ProcessTriggers\(TriggersSet triggersSet\)([\s\S]+?)\n        \}').Groups[1].Value
if ($triggers -notmatch '!guardian\.IsActiveGuardian\(\)' -or $triggers -notmatch 'EterniaKeybinds\.SkillKey\.JustPressed') { throw "The Bastion is the promoted Guardian's, on the class skill key." }
if ($triggers -notmatch 'if \(Planted\)\s*\{\s*Retaliate\("RELEASED"\);') { throw "Planted, the key again releases the burst early." }
if ($triggers -notmatch 'Announce\("ON COOLDOWN"' -or $triggers -notmatch 'Announce\("RAISE A SHIELD"' -or $triggers -notmatch 'Announce\(\$"GUARD \{guardian\.Guard\}/\{GuardianBastion\.GuardMax\}"') { throw "A failed press says why: on cooldown, no shield up, Guard not full." }
if ($triggers -notmatch '!guardian\.AuraUp \|\| Player\.HeldItem\?\.ModItem is not IShieldWeapon' -or $triggers -notmatch '!guardian\.GuardFull') { throw "The Bastion needs the shield up and Guard full." }
if ($skill -notmatch 'guardian\.Guard = 0;\s*Absorbed = 0;\s*BastionDuration = \(int\)\(GuardianBastion\.BastionTicks \* guardian\.AccBastionDurationMult\);\s*BastionTicksLeft = BastionDuration;') { throw "Planting spends Guard and sets the stance's timer (scaled by AccBastionDurationMult)." }
if ($skill -notmatch 'DD2_MonkStaffGroundImpact' -or $skill -notmatch 'GuardianBastionUI\.FirePlant\(Player\.Center\);' -or $skill -notmatch 'Announce\("BASTION", color\);') { throw "Planting has its thud, its screen and its word." }
$equips = [regex]::Match($skill, 'public override void PostUpdateEquips\(\)([\s\S]+?)\n        \}').Groups[1].Value
if ($equips -notmatch 'Player\.noKnockback = true;' -or $equips -notmatch 'Player\.endurance \+= GuardianBastion\.BastionEndurance;' -or $equips -notmatch 'Player\.maxRunSpeed = 0f;' -or $equips -notmatch 'armorEffectDrawOutlines = true;') { throw "Planted: nothing moves you, a fifth less taken, no run, and the body shows it." }
$movement = [regex]::Match($skill, 'public override void PreUpdateMovement\(\)([\s\S]+?)\n        \}').Groups[1].Value
if ($movement -notmatch 'Player\.velocity\.X = 0f;' -or $movement -notmatch 'Player\.controlJump = false;') { throw "Planted feet: sideways velocity and the controls that would carry you off are swallowed." }
$post = [regex]::Match($skill, 'public override void PostUpdate\(\)([\s\S]+?)\n        \}').Groups[1].Value
if ($post -notmatch 'if \(!guardian\.AuraUp\)\s*\{\s*Retaliate\("SHIELD DOWN"\);' -or $post -notmatch 'if \(BastionTicksLeft == 0\)\s*\{\s*Retaliate\("BASTION FALLS"\);') { throw "The stance ends with the burst: the shield lowered, or the time run out." }
$retaliate = [regex]::Match($skill, 'private void Retaliate\(string reason\)([\s\S]+?)\n        \}').Groups[1].Value
if ($retaliate -notmatch 'SetCooldown\(GuardianBastion\.Cooldown\);' -or $retaliate -notmatch 'GuardianBastion\.RetaliationDamage\(absorbed, Player\.statDefense, guardian\.AuraDamageMultiplier\(\)\)\s*\* guardian\.AccRetaliationMult\);' -or $retaliate -notmatch 'GuardianPlayer\.ReflectRadius \* GuardianBastion\.RetaliationRadiusMult \* guardian\.AccRetaliationRadiusMult;') { throw "The Retaliation: the cooldown, the damage formula with the hook, the reach from the reflect's." }
if ($retaliate -notmatch 'if \(Player\.whoAmI == Main\.myPlayer\)' -or $retaliate -notmatch 'SimpleStrikeNPC\(' -or $retaliate -notmatch 'GuardianBastion\.RetaliationKnockback,') { throw "Only the owner strikes, with the burst's knockback." }
if ($retaliate -notmatch 'if \(tier >= MechanicTier\.Deepened\)[\s\S]{0,160}npc\.boss \? GuardianBastion\.BossStunTicks : GuardianBastion\.StunTicks;') { throw "Deepened (Plantera): the burst stuns, a boss for a third." }
if ($retaliate -notmatch 'if \(tier >= MechanicTier\.Perfected && dealt > 0\)[\s\S]{0,400}GuardianBastion\.HealFraction[\s\S]{0,200}GuardianBastion\.HealCapOfMaxLife') { throw "Perfected (Moon Lord): a tenth of what it dealt heals, capped by HealCapOfMaxLife." }
if ($retaliate -notmatch 'GuardianBastionUI\.FireRetaliation\(damage, struck, Player\.Center\);' -or $retaliate -notmatch 'Announce\(\$"RETALIATION - \{damage\}!", color\);') { throw "The burst has its screen and its number." }

# --- The readout and the screen ---------------------------------------------------------------------
if ($ui -notmatch 'public static void FirePlant\(Vector2 at\)' -or $ui -notmatch 'public static void FireRetaliation\(int damage, int struck, Vector2 at\)' -or $ui -notmatch 'PunchCameraModifier') { throw "GuardianBastionUI fires the planting and the burst on the screen, with a camera punch." }
foreach ($word in @('"GUARD"', '"BASTION READY"', '"RAISE A SHIELD"', 'ABSORBED \{bastion\.Absorbed\}  ->  RETURNS \{returns\}', '"REFLECT HALF"', '"REFLECT FULL \+ STAGGER"', '"REFLECT x1\.5, 18 TILES"', 'EterniaUI\.ClampWorldAnchored\(')) {
    if ($ui -notmatch $word) { throw "The Guardian's readout is missing $word." }
}
if ($ui -notmatch 'GuardianBastion\.RetaliationDamage\(bastion\.Absorbed, player\.statDefense, guardian\.AuraDamageMultiplier\(\)\)') { throw "The readout shows what the Retaliation would return RIGHT NOW, from the same formula." }
if ($ui -notmatch 'if \(!guardian\.IsActiveGuardian\(\)\)\s*\{\s*return;') { throw "The readout is the promoted Guardian's." }

# --- The sheet, the ceremonies, the Eternal -----------------------------------------------------------
if ($soul -notmatch 'case "Guardian":\s*return player\.GetModPlayer<GuardianPlayer>\(\)\.Guard / \(float\)GuardianBastion\.GuardMax;') { throw "The sheet's gauge for a Guardian is Guard." }
if ($soul -notmatch 'Guard full: plant the shield for a Bastion' -or $soul -notmatch 'the Retaliation returns \{returns\}' -or $soul -notmatch 'parts\.Add\("Bastion \(planted\)"' -or $soul -notmatch 'parts\.Add\("Shield up \(guard\)"') { throw "The sheet explains the Bastion under the skill and lists the stance and the raised shield as reduction sources." }
if ($ceremony -notmatch 'Hold the line to build GUARD, then press \{KEY\} to plant a BASTION that returns everything it absorbs\.') { throw "The Awakening tells a Guardian how Guard builds and what the key does." }
if ($ceremony -notmatch '"Guardian" => final\s*\? \$"The RETALIATION HEALS' -or $ceremony -notmatch ': \$"The RETALIATION STUNS what it hits') { throw "The deepening lessons name what Plantera and the Moon Lord teach the Retaliation." }
if ($eternal -notmatch 'if \(subclass == "Guardian"\)[\s\S]{0,900}the Retaliation will[\s\S]{0,40}STUN what it hits' -or $eternal -notmatch 'a tenth of what it returns will') { throw "The Eternal tells a Guardian what the next milestone brings." }

Write-Host "Guardian bastion source smoke test passed."
