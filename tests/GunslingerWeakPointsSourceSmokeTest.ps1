$ErrorActionPreference = "Stop"

# THE GUNSLINGER'S WEAK POINTS, wired into the game (2026-10-07, the Gunslinger pass;
# docs/gunslinger-weak-points.md). The owner wrote the design ("Mecánica principal: Weak Points":
# "No tengo que dispararle al enemigo; tengo que encontrar dónde dispararle", "No quiero que esta
# mecánica termine convirtiéndose simplemente en: Weak Point = +50% damage") and took the four
# recommendations with "bueno hazlo": Momentum out, the arsenal toward pistols, rifles and
# shotguns, the name GUNSLINGER, and DEAD EYE on the class skill as the called shot.
# tests/WeakPointRulesSmokeTest.ps1 runs the numbers; this checks the game reads them.

$repoRoot = Split-Path -Parent $PSScriptRoot
$c = Join-Path $repoRoot "Content"
function Read-Src($rel) {
    $path = Join-Path $c $rel
    if (!(Test-Path $path)) { throw "Missing Content\$rel." }
    Get-Content -Raw $path
}
function Need($text, $pattern, $why) { if ($text -notmatch $pattern) { throw $why } }

$player = Read-Src "Players\GunslingerPlayer.cs"
$bullet = Read-Src "Globals\WeakPointGlobalProjectile.cs"
$foe = Read-Src "Globals\WeakPointGlobalNPC.cs"
$profiles = Read-Src "Progression\WeakPointProfiles.cs"
$proto = Read-Src "NPCs\Bosses\PrototypeBoss.cs"
$rules = Read-Src "Progression\ClassPromotionRules.cs"
$ui = Read-Src "UI\GunslingerUI.cs"
$mod = Get-Content -Raw (Join-Path $repoRoot "ETERNIA.cs")

# --- The name: the Gunner is the Gunslinger, and its saves carry over -------------------------
Need $rules '"Energy Gunner", "Archer", "Gunslinger", "Virtuoso"' "The Ranger's promotions must list the Gunslinger."
Need $rules '\{ "Gunner", "Gunslinger" \}' "LegacyPromotions must carry a save locked as a Gunner to the Gunslinger."
Need $player 'CurrentSubclass == "Gunslinger"' "GunslingerPlayer must gate on the Gunslinger."
foreach ($gone in @("Players\GunnerPlayer.cs", "Globals\GunnerGlobalProjectile.cs", "UI\GunnerUI.cs")) {
    if (Test-Path (Join-Path $c $gone)) { throw "$gone ran Momentum and the automatic Dead Eye; it must stay gone." }
}
Get-ChildItem -Path $c -Recurse -Filter *.cs | ForEach-Object {
    $src = Get-Content -Raw $_.FullName
    if ($src -match 'AccMomentum|AccDeadEye|GetModPlayer<(Players\.)?GunnerPlayer>') {
        throw "$($_.Name) still feeds Momentum or the old Dead Eye; the Gunslinger's hooks are GunslingerPlayer's."
    }
}

# --- THE KEY: DEAD EYE calls the shot --------------------------------------------------------
Need $player 'EterniaKeybinds\.SkillKey\.JustPressed[\s\S]*?TryDeadEye\(\)' "The class skill key must run Dead Eye."
Need $player 'SetCooldown\(WeakPointRules\.RestFor\(MechanicTier\.Current\(\), AccRestCut\)\)' "Dead Eye's rest must come from WeakPointRules.RestFor (10/8/6 s by tier)."
Need $player '"NO WEAK POINT"' "With no point near the cursor, Dead Eye must say so and spend nothing."
Need $player 'CalledTimer = WeakPointRules\.CalledArmTicks' "Dead Eye must wait CalledArmTicks for the shot."
Need $bullet 'TakeCalledShot\(out int npc, out int spot\)' "The first bullet after the key must take the call."
Need $bullet 'WeakPointRules\.CalledTurn' "A called shot must bend to its point."

# --- THE LINE DECIDES, and the bullet is a crit ----------------------------------------------
Need $bullet 'public override void ModifyHitNPC[\s\S]*?WeakPointRules\.LineCrosses\(' "The hit must measure the bullet's course through the foe (WeakPointRules.LineCrosses), not where it first touched."
Need $bullet 'projectile\.Center - projectile\.velocity' "The course starts where the bullet was a tick before the hit."
Need $bullet 'modifiers\.SetCrit\(\)' "A bullet that crosses a point is a crit."
Need $bullet 'Family == GunFamily\.Rifle && tier >= WeakPointRules\.TierTwo' "From Plantera a rifle's bullet does every point it lines up."
Need $bullet 'Calm \? WeakPointRules\.CalmRadius' "A calm pistol shot sees a bigger point."
Need $bullet 'ItemID\.Boomstick[\s\S]*?ItemID\.Shotgun[\s\S]*?ItemID\.TacticalShotgun[\s\S]*?ItemID\.OnyxBlaster[\s\S]*?ItemID\.QuadBarrelShotgun' "Vanilla's shotguns must read as shotguns."
Need $player 'family == GunFamily\.Shotgun && !called[\s\S]*?blasts' "A shotgun's pellets must gather into one verb."
Need $player 'pellets >= WeakPointRules\.PointBlankPellets' "Three pellets of one blast are POINT BLANK."

# --- THE VERB: never "+50% damage" -------------------------------------------------------------
Need $foe 'modifiers\.ScalingArmorPenetration \+= ShatterShare' "Shatter makes every hit ignore part of the defense."
Need $foe 'modifiers\.FinalDamage \*= 1f \+ ExposeBonus' "Expose is the one damage verb: one timer, never stacked."
Need $foe 'public override bool PreAI\(NPC npc\)[\s\S]*?!boss && \(Freeze > 0 \|\| Broken > 0\)' "Only a common foe freezes; a boss never loses its AI."
Need $foe 'npc\.position -= npc\.velocity \* CrippleSlow' "Cripple takes speed off before the move."
Need $foe 'Scar\[index\] = scarTicks' "A point that acted scars."
if ($foe -notmatch 'Math\.Min\(power, WeakPointRules\.BossShatterShare\)' -or
    $foe -notmatch 'Math\.Min\(power, WeakPointRules\.BossCrippleSlow\)' -or
    $foe -notmatch 'Math\.Min\(power, WeakPointRules\.BossExposeBonus\)' -or
    $foe -notmatch 'BossRest = WeakPointRules\.BossInterruptRest') {
    throw "A boss's verbs must be capped (Shatter, Cripple, Expose) and Interrupt must rest 20 s on it."
}
Need $foe 'spot\.Verb == WeakVerb\.Interrupt && BossRest > 0' "A resting boss part shows no Interrupt point."

# --- The foes' shots: cut, never killed with their death ---------------------------------------
Need $bullet 'source is EntitySource_Parent parent && parent\.Entity is NPC shooter' "A foe's projectile must remember who shot it."
Need $bullet 'state\.Cut > 0' "A foe whose shots are cut loses them as they spawn."
Need $bullet 'projectile\.active = false[\s\S]*?MessageID\.KillProjectile' "A cut shot vanishes without its death (no burst, no spawn) and the server tells the clients."
if ($bullet -match 'projectile\.Kill\(\)') { throw "A cut shot must not Kill(): its death could burst or spawn more." }
Need $foe 'WeakPointGlobalProjectile\.CutInFlight' "A COUNTERSHOT takes what the foe has in flight."

# --- Multiplayer: the owner's hit, applied by the server, on every screen ---------------------
Need $mod 'case EterniaMessageType\.WeakPoint:' "The WeakPoint packet must be routed."
Need $foe 'spots\[index\]\.Verb != verb' "The server trusts a point only if the foe has it with that verb."
Need $foe 'Main\.netMode == NetmodeID\.Server\)\s*\{\s*Send\(mod, npc, index, verb, ticks, power, scarTicks, flags, ignoreClient: whoAmI\)' "The server relays the verb to the other clients."
Need $player 'Main\.netMode == NetmodeID\.MultiplayerClient\)\s*\{\s*WeakPointGlobalNPC\.Send\(' "The owner sends its verb to the server."

# --- Who has points -------------------------------------------------------------------------------
Need $profiles 'noSpots\.Add\(NPCID\.CultistBossClone\)' "The Cultist's clones show no point: the Gunslinger sees which one is real."
Need $profiles 'return npc\.boss \? bossCore : none;' "A boss of another mod gets a core; its common foes get nothing."
Need $profiles 'Paladin' "The Paladin carries Weak Point II's layers."
Need $profiles 'revealedBy: 0' "A point can be revealed by another's scar (the layers)."

# --- The Prototypes' Core Vent: the authored window -------------------------------------------
Need $proto 'class PrototypeBoss : ModNPC, IWeakPointBoss' "The Prototypes must write their own weak points."
Need $proto 'VentFirstWave = 20 \+ WeakPointRules\.VentTelegraph' "The vent's first wave comes VentTelegraph ticks later (the warning, for every class)."
Need $proto 'NPC\.ai\[2\] = \(int\)\(\(VentRing - 1\) \* WeakPointRules\.VentWindowShare\(\(int\)NPC\.ai\[3\]\)\)' "The window runs until the ring, a quarter shorter for every vent cut."
Need $proto 'public void OnWindowHit[\s\S]*?NPC\.ai\[2\] = 0f;[\s\S]*?NPC\.ai\[3\]\+\+;[\s\S]*?BeginReposition\(\);' "A hit in the open core cuts the vent and counts the cut."
Need $proto 'if \(NPC\.ai\[2\] > 0f\)\s*\{\s*NPC\.ai\[2\]--;' "The window counts down on every machine (a client's copy of the action is not the server's)."

# --- What the Gunslinger sees -----------------------------------------------------------------
Need $foe 'public override void PostDraw[\s\S]*?IsActiveGunslinger\(\)' "Only the Gunslinger sees the points."
Need $foe 'public const int Bright = 6;' "Six points shine; the rest are faint dots."
Need $foe 'WeakPointRules\.Glyph\(verb\)' "Every point shows its verb's shape."
Need $ui 'DEAD EYE READY' "The readout must say when Dead Eye is ready."
Need $ui 'WeakPointRules\.TierName\(tier\)' "The readout names the stage: WEAK POINT I, II or III."

Write-Host "Gunslinger weak points source smoke test passed."
