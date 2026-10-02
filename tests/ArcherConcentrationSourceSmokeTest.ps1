$ErrorActionPreference = "Stop"

# THE ARCHER'S HUNT (2026-10-02, the Archer pass; the owner: "me gusta la idea de marca de presa y
# ojo de halcón" -> "Las dos en la Q"). What the audit found and this pins shut:
#   * The Archer had no skill: the PERFECT SHOT went off by itself on the first arrow at a full
#     bar, the bar filled only while you held your fire, and every arrow spent 16 of it -- you
#     stopped shooting to be able to shoot well. Now the CLASS SKILL marks your PREY (every arrow
#     that strikes it fills Concentration) and, at a full bar, opens the HAWK'S EYE: a few seconds
#     in which every arrow is a Perfect Shot bending toward the prey. A full bar waits for the key.
#   * The Perfect Shot's gold showed only on the archer's own screen: it travels with the arrow.
#   * The keystone made every eighth Perfect Shot Legendary and its card did not say so.
#   * A bunny or a town NPC within twelve tiles stopped the patience: critters and friends never count.

$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-File($relative) {
    $path = Join-Path $repoRoot $relative
    if (-not (Test-Path $path)) { throw "Missing expected file: $relative" }
    return Get-Content -Raw $path
}

function Get-Block($source, $signature) {
    return [regex]::Match($source, [regex]::Escape($signature) + "[\s\S]+?\n {8}\}").Value
}

$player  = Read-File "Content\Players\ArcherPlayer.cs"
$numbers = Read-File "Content\Progression\ArcherHunt.cs"
$global  = Read-File "Content\Globals\ArcherGlobalProjectile.cs"
$reticle = Read-File "Content\Globals\ArcherPreyGlobalNPC.cs"
$ui      = Read-File "Content\UI\ArcherFocusUI.cs"
$mod     = Read-File "ETERNIA.cs"

function Const($name) {
    $m = [regex]::Match($numbers, "public const (?:float|int) $name = ([0-9.]+)f?;")
    if (-not $m.Success) { throw "ArcherHunt.$name is missing." }
    return [double]$m.Groups[1].Value
}

# --- 1. Concentration: the backbone, the patience, the blow ----------------------------------------
foreach ($member in @("public float Focus;", "public const float MaxFocus = ArcherHunt.MaxFocus;", "public bool ShotIsPerfect;", "public bool ShotIsLegendary;",
                      "public int Prey = -1;", "public int EyeTimer;", "public bool EyeReady =>", "public NPC PreyNpc")) {
    if ($player -notmatch [regex]::Escape($member)) { throw "ArcherPlayer should expose '$member'." }
}
if ((Const "MaxFocus") -ne 100) { throw "Concentration runs 0 to 100." }
if ($player -notmatch "bool IsRangerLearning\(") { throw "A base Ranger learns Concentration before the promotion (IsRangerLearning)." }
$post = Get-Block $player "public override void PostUpdate()"
if ($post -notmatch "if \(!Eye && ticksSinceFire > ArcherHunt\.PatienceDelay && !blocked\)" -or
    $post -notmatch "Player\.velocity\.Length\(\) < 0\.5f" -or $post -notmatch "still \? ArcherHunt\.StillRegen : ArcherHunt\.MovingRegen" -or
    $post -notmatch "bool blocked = IsActiveArcher\(\) && EnemyTooClose\(\);") {
    throw "PATIENCE: hold your fire and the bar fills, faster standing still -- never inside the Hawk's Eye, never with a foe at your throat."
}
if ($post -match "JustPressed") { throw "PostUpdate runs for every copy of every player: the Archer's key is read in ProcessTriggers." }
$close = Get-Block $player "private bool EnemyTooClose()"
if ($close -notmatch "npc\.CountsAsACritter" -or $close -notmatch "npc\.friendly" -or $close -notmatch "ArcherHunt\.BlockRange") {
    throw "A critter or a friend never stops the patience; a foe within BlockRange does."
}
$hurt = Get-Block $player "public override void OnHurt(Player.HurtInfo info)"
if ($hurt -notmatch "ArcherHunt\.HurtLoss \* AccFocusLossMult") { throw "A blow rattles the bar by HurtLoss (Steady Nerve and the tiers soften it)." }
$shoot = Get-Block $player "public override void ModifyShootStats("
if ($shoot -notmatch "if \(!IsActiveArcher\(\)\)\s*\{\s*Focus = System\.Math\.Max\(0f, Focus - ArcherHunt\.LearningShotCost\);" -or $shoot -match "Focus -= IsActiveArcher\(\) \? 16f") {
    throw "Only a base Ranger learning it spends the bar shot by shot: the promoted Archer spends it on the Hawk's Eye alone."
}
if ($player -match "ShotIsPerfect = IsActiveArcher\(\) && Focus >= MaxFocus") { throw "A full bar no longer fires the Perfect Shot by itself: it waits for the key (2026-10-02)." }

# --- 2. The key: mark the prey; at a full bar, open the Hawk's Eye --------------------------------
$triggers = Get-Block $player "public override void ProcessTriggers(TriggersSet triggersSet)"
if ($triggers -notmatch "if \(!IsActiveArcher\(\)\)" -or $triggers -notmatch "EterniaKeybinds\.SkillKey\.JustPressed\)\s*\{\s*TryHunt\(\);") {
    throw "The hunt is the Class Skill, read in ProcessTriggers."
}
$try = Get-Block $player "private void TryHunt()"
if ($try -notmatch "if \(FocusFull && !Eye && skill\.CanUseSkill\(\)\)" -or $try -notmatch "OpenEye\(\);" -or
    $try -notmatch "if \(markRest > 0\)" -or $try -notmatch 'Announce\("NO PREY"' -or $try -notmatch "SetPrey\(aimed\);") {
    throw "The key: a full bar with the key ready opens the Hawk's Eye (marking the foe at the cursor first); otherwise it marks -- and says when there is no prey."
}
$find = Get-Block $player "private NPC FindPrey()"
if ($find -notmatch "Vector2\.Distance\(Main\.MouseWorld, npc\.Center\)" -or $find -notmatch "ArcherHunt\.MarkPickRadius" -or
    $find -notmatch "ArcherHunt\.MarkRange" -or $find -notmatch "npc\.CanBeChasedBy\(\)") {
    throw "The prey is the foe nearest your cursor (within MarkPickRadius of it, MarkRange of you) -- a foe that can be chased, never a critter."
}
$onHit = Get-Block $player "public override void OnHitNPCWithProj("
if ($onHit -notmatch "if \(target\.whoAmI == Prey && !Eye\)\s*\{\s*AddFocus\(ArcherHunt\.PreyFocus \* AccFocusRegenMult\);" -or
    $onHit -notmatch "if \(target\.whoAmI == Prey\)\s*\{\s*Jump\(target\);") {
    throw "THE HUNT: every arrow that strikes the prey fills the bar (never inside the Hawk's Eye), and a fallen prey's mark jumps."
}
$jump = Get-Block $player "private void Jump(NPC from)"
if ($jump -notmatch "ArcherHunt\.JumpRange" -or $jump -notmatch "npc\.CanBeChasedBy\(\)" -or $jump -notmatch "SetPrey\(next\);") { throw "The mark jumps to the nearest foe within JumpRange." }
$open = Get-Block $player "private void OpenEye()"
if ($open -notmatch "int ticks = ArcherHunt\.EyeTicksFor\(AccEyeBonusTicks\);" -or $open -notmatch "Focus = 0f;" -or
    $open -notmatch "SetCooldown\(ticks \+ ArcherHunt\.EyeRest\)" -or $open -notmatch "SendHunt\(Mod, Player\.whoAmI, HuntEye, ticks, ignoreClient: -1\)") {
    throw "The Hawk's Eye: its seconds (the tiers' and the gear's on top), the bar spent, the key resting until EyeRest after it closes, and every client told."
}
if ((Const "EyeTicks") -ne 300 -or (Const "EyeRest") -ne 600 -or $numbers -notmatch "return EyeTicks \+ System\.Math\.Max\(0, bonusTicks\);") {
    throw "The Hawk's Eye lasts five seconds (and what the tiers add); the key rests ten after it closes."
}
$kill = Get-Block $player "public override void Kill("
if ($kill -notmatch "Focus = 0f;" -or $kill -notmatch "EyeTimer = 0;" -or $kill -notmatch "Prey = -1;") { throw "Death empties the bar, closes the eye and lets go of the prey." }

# --- 3. The Perfect Shot: every arrow inside the Hawk's Eye ----------------------------------------
$can = Get-Block $player "public override bool CanUseItem(Item item)"
if ($can -notmatch "ShotIsPerfect = IsActiveArcher\(\) && Eye;" -or $can -notmatch "perfectShotCount % ArcherHunt\.LegendaryEvery == 0") {
    throw "Inside the Hawk's Eye every arrow is a Perfect Shot; with the keystone, every eighth is Legendary."
}
$damage = Get-Block $player "public override void ModifyWeaponDamage(Item item, ref StatModifier damage)"
if ($damage -notmatch "damage \*= ArcherHunt\.LegendaryDamage \+ AccPerfectDamage;" -or
    $damage -notmatch 'HasPassive\("Storm of Arrows"\) \? ArcherHunt\.StormPerfectDamage : ArcherHunt\.PerfectDamage\) \+ AccPerfectDamage') {
    throw "A Perfect Shot hits PerfectDamage harder (Storm of Arrows more), a Legendary LegendaryDamage."
}
$crit = Get-Block $player "public override void ModifyWeaponCrit(Item item, ref float crit)"
if ($crit -notmatch "crit \+= ArcherHunt\.LegendaryCrit;" -or $crit -notmatch "crit \+= ArcherHunt\.PerfectCrit;" -or $crit -notmatch "crit \+= ArcherHunt\.HighCrit;") {
    throw "A Perfect Shot is a crit far more often (a Legendary more still), and a high bar adds its own."
}
if ((Const "PerfectDamage") -ne 1.35 -or (Const "StormPerfectDamage") -ne 1.55 -or (Const "LegendaryDamage") -ne 1.8 -or (Const "PerfectCrit") -ne 25 -or (Const "LegendaryCrit") -ne 50 -or (Const "LegendaryEvery") -ne 8) {
    throw "The Perfect Shot's numbers changed: update the cards and the guide."
}

# --- 4. The arrows: the sniper, the prey's share, the gold that travels, the bend ---------------------
if ($global -notmatch "public override bool AppliesToEntity\(Projectile entity, bool lateInstantiation\) => lateInstantiation && entity\.arrow;") {
    throw "The Archer's arrow global applies to arrows alone (it carries data with every one)."
}
if ($global -notmatch "binaryWriter\.Write\(\(byte\)\(legendary \? 2 : perfect \? 1 : 0\)\);" -or
    $global -notmatch "byte state = binaryReader\.ReadByte\(\);\s*legendary = state == 2;\s*perfect = state == 1;") {
    throw "The Perfect Shot travels with the arrow (Send/ReceiveExtraAI): every screen sees the gold."
}
$postAI = Get-Block $global "public override void PostAI(Projectile projectile)"
if ($postAI -notmatch "if \(!shaped\)" -or $postAI -notmatch "DustID\.GoldFlame" -or $postAI -notmatch "if \(projectile\.owner == Main\.myPlayer\)\s*\{\s*Seek\(projectile\);") {
    throw "A Perfect Shot trails gold on every client, and the owner bends it toward the prey."
}
$seek = Get-Block $global "private static void Seek(Projectile projectile)"
if ($seek -notmatch "archer\?\.PreyNpc" -or $seek -notmatch "ArcherHunt\.EyeSeekRange" -or $seek -notmatch "ArcherHunt\.EyeSeekTurn" -or $seek -notmatch "projectile\.netUpdate = true;") {
    throw "The Hawk's Eye's arrows bend toward the prey within EyeSeekRange, and the bend is synced."
}
$modify = Get-Block $global "public override void ModifyHitNPC("
if ($modify -notmatch 'ArcherHunt\.DistanceBonusAt\(tiles, stats\.HasActivePassive\(soul\.ActiveSoul, "Marksman"\)\)' -or
    $modify -notmatch "if \(target\.whoAmI == archer\.Prey\)\s*\{\s*bonus \+= ArcherHunt\.PreyBonus \+ archer\.AccPreyBonus;" -or
    $modify -notmatch 'HasActivePassive\(soul\.ActiveSoul, "Volley"\) &&\s*target\.life >= target\.lifeMax') {
    throw "The arrow's bite: the sniper's distance (Marksman more), Volley on a foe at full health, and the prey's share."
}
if ($numbers -notmatch "return t \* DistanceBonus \* \(marksman \? MarksmanDistance : 1f\);" -or (Const "DistanceBonus") -ne 0.4 -or (Const "DistanceStart") -ne 10 -or (Const "DistanceFull") -ne 50) {
    throw "The sniper: 10 tiles nothing, 50 or more +40%, Marksman half again."
}
$spawn = Get-Block $global "public override void OnSpawn(Projectile projectile, IEntitySource source)"
if ($spawn -notmatch '"True Flight"\)\s*\? ArcherHunt\.TrueFlightArmorPen\s*: ArcherHunt\.PerfectArmorPen' -or
    $spawn -notmatch '"Piercing Shot"\) && projectile\.penetrate > 0' -or $spawn -notmatch "projectile\.penetrate = -1; // pierces everything") {
    throw "A Perfect Shot punches through armour (True Flight more) and foes (Piercing Shot); a Legendary pierces everything."
}

# --- 5. Multiplayer: the owner hunts; every screen sees the prey and the eye ------------------------
if ($player -notmatch "packet\.Write\(\(byte\)EterniaMessageType\.ArcherHunt\);\s*packet\.Write\(\(byte\)who\);\s*packet\.Write\(kind\);\s*packet\.Write\(value\);") {
    throw "The hunt's packet: who, what (a mark or the eye), and its value."
}
$receive = Get-Block $player "public void ReceiveHunt(byte kind, int value)"
if ($receive -notmatch "if \(Player\.whoAmI == Main\.myPlayer\)" -or $receive -notmatch "BeginEye\(value\);" -or $receive -match "AddFocus|SetCooldown") {
    throw "A remote copy wears the mark and the eye and never fills or spends; the owner's own copy ignores the echo."
}
$case = [regex]::Match($mod, "case EterniaMessageType\.ArcherHunt:[\s\S]+?ArcherPlayer\.SendHunt\([^\n]+").Value
if ($case -notmatch "int who = reader\.ReadByte\(\);\s*byte kind = reader\.ReadByte\(\);\s*int value = reader\.ReadInt32\(\);" -or
    $case -notmatch "who = whoAmI;" -or $case -notmatch "ReceiveHunt\(kind, value\)" -or $case -notmatch "SendHunt\(this, who, kind, value, ignoreClient: whoAmI\)") {
    throw "ETERNIA.HandlePacket applies the hunt to the sender's copy and relays it to every other client, field for field."
}

# --- 6. The readout and the reticle --------------------------------------------------------------
if ($ui -notmatch "EterniaUI\.GuardedDraw\(" -or $ui -notmatch '"HAWK''S EYE READY"' -or $ui -notmatch 'HAWK''S EYE \{archer\.EyeTimer / 60f:0\.0\} s' -or $ui -match '"PERFECT READY"') {
    throw "The readout: HAWK'S EYE READY at a full bar with the key ready, the eye's seconds while it runs -- no PERFECT READY."
}
if ($reticle -notmatch "class ArcherPreyGlobalNPC : GlobalNPC" -or $reticle -notmatch "public override void PostDraw\(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor\)" -or
    $reticle -notmatch "archer\.Prey != npc\.whoAmI") {
    throw "The prey wears a reticle drawn in the world (ArcherPreyGlobalNPC)."
}

# --- 7. The tiers and the tree shape it ---------------------------------------------------------
$tier = Read-File "Content\Players\MechanicTierPlayer.cs"
if ($tier -notmatch "archer\.AccFocusRegenMult \+= gain;" -or $tier -notmatch "archer\.AccFocusLossMult \*= slower;" -or
    $tier -notmatch "archer\.AccPerfectDamage \+= power;" -or $tier -notmatch "archer\.AccEyeBonusTicks \+= window;") {
    throw "The tiers: Concentration faster and steadier, Perfect Shots harder, the Hawk's Eye longer."
}
$ceremony = Read-File "Content\Systems\AwakeningCeremony.cs"
if ($ceremony -notmatch "MARK YOUR PREY" -or $ceremony -notmatch 'opens the HAWK''S EYE' -or $ceremony -notmatch '"Archer" => \$"Your HAWK''S EYE lasts \{window\} longer') {
    throw "The Awakening says what the hunt is, and what the tiers add."
}
foreach ($node in @("Eagle Eye", "Hunter Instinct", "Storm of Arrows")) {
    if ($player -notmatch "HasPassive\(`"$node`"\)") { throw "Bow node '$node' should shape the hunt in ArcherPlayer." }
}

Write-Host "Archer hunt source smoke test passed."
