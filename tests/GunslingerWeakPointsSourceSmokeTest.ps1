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
Need $player 'CalledTimer = HasPassive\("Deadshot"\) \? WeakPointRules\.DeadshotArmTicks : WeakPointRules\.CalledArmTicks' "Dead Eye must wait CalledArmTicks for the shot (Deadshot: DeadshotArmTicks)."
Need $bullet 'TakeCalledShot\(out int npc, out int spot\)' "The first bullet after the key must take the call."
Need $bullet 'WeakPointRules\.CalledTurn' "A called shot must bend to its point."
# THE DEAD EYE SHOT (the balance pass, tools\sim_gunslinger_weakpoints.ps1): the weak points alone gave
# +4% to +18% against a boss; the class's payoff is the one bullet it aims with its key.
Need $bullet 'modifiers\.SourceDamage \*= WeakPointRules\.CalledShotFor\(tier\) \* \(1f \+ gunslinger\.AccCalledDamage\);' "THE DEAD EYE SHOT: the called bullet hits five times as hard (six after the Moon Lord), the Marshal's and the covenant's on top."
$sim = Get-Content -Raw (Join-Path $repoRoot "tools\sim_gunslinger_weakpoints.ps1")
if ($sim -notmatch '"now"    = @\{ BossShatter = 0\.25; BossExpose = 0\.08; Called = @\(5, 5, 6\); Rests = @\(600, 480, 360\); MinRest = 240;') {
    throw "tools\sim_gunslinger_weakpoints.ps1's 'now' rules must be the game's (the boss's caps, the Dead Eye shot x5/x5/x6, the rests 10/8/6 s, never under 4) -- rerun it when they move."
}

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

# --- THE GUN BRANCH: nineteen nodes to the keystone, each card doing what it says --------------
# It was eight nodes speaking of Momentum and the automatic Dead Eye, eleven generated path nodes
# and TRIGGER DISCIPLINE (+28% fire rate, -14% ranged damage). The first eight keep their names (a
# save keeps what it bought); each node is a plain Ranger bonus AND a turn of the weak points.
$registry = Read-Src "Passives\PassiveRegistry.cs"
$keystones = Read-Src "Players\KeystonePlayer.cs"
$wpRules = Read-Src "Progression\WeakPointRules.cs"
$gun = [regex]::Matches($registry, 'new PassiveNode\(\s*"([^"]+)",\s*"((?:[^"\\]|\\.)*)",\s*(\d+),\s*"Gun"')
$names = @($gun | ForEach-Object { $_.Groups[1].Value })
$costs = @($gun | ForEach-Object { [int]$_.Groups[3].Value })
if ($names.Count -ne 19) { throw "The Gun branch is written to the keystone: 19 nodes (found $($names.Count))." }
if (($names[0..7] -join ",") -ne "Quick Trigger,Rapid Chamber,Deadshot,Hair Trigger,Bullet Storm,Full Auto,Armor Piercing,Executioner") {
    throw "The first eight Gun nodes keep their names and order: a save that bought them keeps them."
}
if (($costs -join ",") -ne "1,1,2,2,3,3,3,4,4,4,5,5,5,6,6,6,7,7,7") { throw "The Gun branch's costs climb like the Bow's (the first eight make 19, the Awakening's points)." }
foreach ($m in $gun) { if ($m.Groups[2].Value -notmatch ' - Gunslinger: ') { throw "'$($m.Groups[1].Value)' must say its plain bonus AND what it does for the Gunslinger." } }

$cards = @(
    @{ Node = "Quick Trigger"; Src = $player; Card = 'Dead Eye rests 1 second less'; Code = @('if \(HasPassive\("Quick Trigger"\)\)\s*\{\s*AccRestCut \+= WeakPointRules\.QuickTriggerRestCut;') },
    @{ Node = "Rapid Chamber"; Src = $player; Card = 'a pistol shot is calm after a third of a second of silence, not half'; Code = @('HasPassive\("Rapid Chamber"\) \? WeakPointRules\.RapidCalmTicks : WeakPointRules\.CalmTicks', 'ShotCalm = ticksSinceFire >= CalmTicksNeeded;') },
    @{ Node = "Deadshot"; Src = $player; Card = 'Dead Eye picks a point up to 15 tiles from your cursor, not 10, and waits 3 seconds for your shot, not 2'
       Code = @('HasPassive\("Deadshot"\) \? WeakPointRules\.DeadshotArmTicks : WeakPointRules\.CalledArmTicks', 'HasPassive\("Deadshot"\) \? WeakPointRules\.DeadshotPickRadius : WeakPointRules\.CalledPickRadius') },
    @{ Node = "Hair Trigger"; Src = $player; Card = 'weak points look 15% bigger to your bullets'; Code = @('if \(HasPassive\("Hair Trigger"\)\)\s*\{\s*AccRadiusMult \+= WeakPointRules\.HairTriggerRadius;') },
    @{ Node = "Bullet Storm"; Src = $player; Card = 'two pellets of one blast on one point are POINT BLANK, not three'; Code = @('pellets >= WeakPointRules\.BulletStormPellets && HasPassive\("Bullet Storm"\)') },
    @{ Node = "Full Auto"; Src = $player; Card = 'a hose (SMGs, miniguns) does three quarters of a verb, not half'; Code = @('family == GunFamily\.Suppression && !called && HasPassive\("Full Auto"\)\)\s*\{\s*familyMult = WeakPointRules\.FullAutoMult;') },
    @{ Node = "Armor Piercing"; Src = $player; Card = 'Shatter makes hits ignore 65% of a foe''s defense, not 50% (a boss still 25%)'; Code = @('if \(HasPassive\("Armor Piercing"\)\)\s*\{\s*AccShatterBonus \+= WeakPointRules\.ArmorPiercingShatter;') },
    @{ Node = "Executioner"; Src = $player; Card = 'Interrupt freezes a common foe half again as long'; Code = @('HasPassive\("Executioner"\) \? WeakPointRules\.ExecutionerFreeze : 1f') },
    @{ Node = "Hamstring"; Src = $player; Card = 'Cripple slows a common foe 55%, not 40%'; Code = @('if \(HasPassive\("Hamstring"\)\)\s*\{\s*AccCrippleBonus \+= WeakPointRules\.HamstringSlow;') },
    @{ Node = "Trick Shot"; Src = $bullet; Card = 'any gun''s bullet does every weak point it lines up'; Code = @('Family == GunFamily\.Rifle && tier >= WeakPointRules\.TierTwo \|\| gunslinger\.HasPassive\("Trick Shot"\)') },
    @{ Node = "Steady Aim"; Src = $player; Card = 'every verb of your weak points lasts 15% longer'; Code = @('if \(HasPassive\("Steady Aim"\)\)\s*\{\s*AccEffectMult \+= WeakPointRules\.SteadyAimEffect;') },
    @{ Node = "Second Wound"; Src = $player; Card = 'a weak point you hit scars a quarter shorter'; Code = @('if \(HasPassive\("Second Wound"\)\)\s*\{\s*AccScarMult \*= WeakPointRules\.SecondWoundScar;') },
    @{ Node = "Powder Keg"; Src = $player; Card = 'Rupture''s burst reaches half again as far and hits half again as hard'; Code = @('HasPassive\("Powder Keg"\) \? WeakPointRules\.PowderKegMult : 1f', 'WeakPointRules\.RuptureShare \* keg\),\s*WeakPointRules\.RuptureRadius \* keg') },
    @{ Node = "Marked for Death"; Src = $player; Card = 'Expose makes a foe take 25% more from everyone, not 15% (a boss still 8%)'; Code = @('if \(HasPassive\("Marked for Death"\)\)\s*\{\s*AccExposeBonus \+= WeakPointRules\.MarkedExpose;') },
    @{ Node = "Jammed"; Src = $player; Card = 'Disarm cuts a foe''s shots 6 seconds, not 4'; Code = @('HasPassive\("Jammed"\) \? WeakPointRules\.JammedMult : 1f') },
    @{ Node = "Dead Man's Hand"; Src = $player; Card = 'the called shot''s verb lasts twice as long'; Code = @('called && HasPassive\("Dead Man''s Hand"\)\)\s*\{\s*familyMult \*= WeakPointRules\.DeadMansHandMult;') },
    @{ Node = "Ricochet"; Src = $player; Card = 'once a second, a bullet that does a weak point''s verb ricochets to the nearest open point on another foe within 20 tiles'
       Code = @('ricochetRest > 0 \|\| !HasPassive\("Ricochet"\)', 'ricochetRest = WeakPointRules\.RicochetRest;') },
    @{ Node = "Hammer Back"; Src = $player; Card = 'the last 20 ticks of a window are the COUNTERSHOT, not 12'; Code = @('HasPassive\("Hammer Back"\) \? WeakPointRules\.HammerBackContraTicks : WeakPointRules\.ContraTicks', 'IsCountershot\(window, ContraTicks\)') },
    @{ Node = "High Noon"; Src = $player; Card = 'a COUNTERSHOT hits half again as hard, and BROKEN holds a second longer'; Code = @('bool highNoon = countershot && HasPassive\("High Noon"\);', 'highNoon \? WeakPointRules\.HighNoonShare : 1f') })
foreach ($pair in $cards) {
    if ($registry -notmatch [regex]::Escape($pair.Card)) { throw "'$($pair.Node)' no longer promises '$($pair.Card)' on its card." }
    foreach ($pattern in $pair.Code) {
        if ($pair.Src -notmatch $pattern) { throw "'$($pair.Node)' promises '$($pair.Card)' but the code does not do it." }
    }
}
Need $bullet 'WeakPointRules\.RicochetRange' "Ricochet looks for the next point within RicochetRange."
Need $foe '\(flags & FlagHighNoon\) != 0 \? WeakPointRules\.HighNoonBrokenTicks : 0' "High Noon's BROKEN holds a second longer on every machine."
Need $player 'public override void PostUpdateEquips\(\)\s*\{\s*if \(IsActiveGunslinger\(\)\)\s*\{\s*ApplyBranch\(\);' "The Gunslinger's Gun nodes ride the hooks every frame (PostUpdateEquips -> ApplyBranch)."

# The numbers the cards quote.
$promised = @{
    QuickTriggerRestCut = 60; RapidCalmTicks = 20; CalmTicks = 30; DeadshotPickRadius = 240; CalledPickRadius = 160; DeadshotArmTicks = 180; CalledArmTicks = 120
    HairTriggerRadius = 0.15; BulletStormPellets = 2; PointBlankPellets = 3; FullAutoMult = 0.75; SuppressionMult = 0.5; ArmorPiercingShatter = 0.15
    ShatterShare = 0.5; BossShatterShare = 0.25; ExecutionerFreeze = 1.5; HamstringSlow = 0.15; CrippleSlow = 0.4; SteadyAimEffect = 0.15; SecondWoundScar = 0.75
    PowderKegMult = 1.5; MarkedExpose = 0.1; ExposeBonus = 0.15; BossExposeBonus = 0.08; JammedMult = 1.5; DisarmTicks = 240; DeadMansHandMult = 2
    RicochetRange = 320; RicochetRest = 60; HammerBackContraTicks = 20; ContraTicks = 12; HighNoonShare = 1.5; HighNoonBrokenTicks = 60 }
foreach ($k in $promised.Keys) {
    $m = [regex]::Match($wpRules, "public const (?:float|int) $k = ([0-9.]+)f?;")
    if (!$m.Success -or [math]::Abs([double]$m.Groups[1].Value - $promised[$k]) -gt 0.0001) { throw "WeakPointRules.$k must stay $($promised[$k]): a card promises it." }
}

# NO BLIND SPOT: the summit is the weak points', not a flat trade.
if ($registry -notmatch '"Gun" => "No Blind Spot",') { throw "The Gun keystone is NO BLIND SPOT (TRIGGER DISCIPLINE was a flat trade that touched nothing of the class)." }
if ($registry -notmatch [regex]::Escape('"Gun" => "KEYSTONE - NO BLIND SPOT: every Interrupt and every COUNTERSHOT you land readies Dead Eye at once (a boss''s part still rests 20 seconds before it can be interrupted again).",')) {
    throw "The keystone's card must say what NO BLIND SPOT does."
}
if ($keystones -match 'case "Gun":\s*Player\.') { throw "NO BLIND SPOT is held by GunslingerPlayer, not a flat always-on stat in KeystonePlayer." }
if ($registry -notmatch '\["Trigger Discipline"\] = 5,') { throw "A save holding TRIGGER DISCIPLINE (bought at 5) must drop it and get its 5 points back (RetiredPassives)." }
Need $player '\(point\.Verb == WeakVerb\.Interrupt \|\| countershot\) && HasPassive\(KeystoneGun\)[\s\S]*?skill\.SetCooldown\(0\);' "NO BLIND SPOT: an Interrupt or a COUNTERSHOT readies Dead Eye."

# "Weak point" is the Gunslinger's word (2026-12-05): the Yoyo Master's node was renamed, and a
# save that bought it under the old name keeps it under the new one (no refund, no broken chain).
$yoyo = Read-Src "Players\YoyoMasterPlayer.cs"
$statsPlayer = Read-Src "Players\EterniaStatsPlayer.cs"
if (($registry + $yoyo) -match '"Weakpoint Detection",|HasActivePassive\("Weakpoint Detection"\)') { throw "No passive node may be called 'Weakpoint Detection' any more: weak points are the Gunslinger's (the Yoyo node is TAUT STRING)." }
if ($registry -notmatch '\["Weakpoint Detection"\] = "Taut String",') { throw "RenamedPassives must move a saved 'Weakpoint Detection' to 'Taut String'." }
if ($statsPlayer -notmatch 'PassiveRegistry\.ApplyRenames\(UnlockedPassives\)[\s\S]{0,900}PassiveRegistry\.DropRetired\(UnlockedPassives, dropped\)') { throw "EterniaStatsPlayer must apply RenamedPassives on load, before retired nodes are dropped." }

Write-Host "Gunslinger weak points source smoke test passed."
