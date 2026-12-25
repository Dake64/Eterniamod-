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
#   * The Bow branch was eight nodes with stale cards, then eleven generated path nodes and HAWKEYE,
#     a flat trade. It is written to the keystone now: nineteen nodes, each a plain Ranger bonus and
#     one turn of the hunt, and LEGEND OF THE HUNT at the top (section 8).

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
if ($post -notmatch "if \(!Eye && !drawing && ticksSinceFire > ArcherHunt\.PatienceDelay && !blocked\)" -or
    $post -notmatch "bool drawing = Player\.itemAnimation > 0 && IsBow\(Player\.HeldItem\);" -or
    $post -notmatch "Player\.velocity\.Length\(\) < 0\.5f" -or $post -notmatch "still \? ArcherHunt\.StillRegen : ArcherHunt\.MovingRegen" -or
    $post -notmatch "bool blocked = IsActiveArcher\(\) && EnemyTooClose\(\);") {
    throw "PATIENCE: hold your fire and the bar fills, faster standing still -- never inside the Hawk's Eye, never with a foe at your throat, never while a bow is still drawn (a slow bow filled it between its own shots)."
}
# The Perfect tag holds the whole Hawk's Eye (a drawn bow -- the Phantasm -- looses its arrows long
# after the use began); the Legendary one, the firing tick. And only a bow's arrows take it.
if ($post -notmatch "if \(ticksSinceFire > 1\)\s*\{\s*ShotIsPerfect = IsActiveArcher\(\) && Eye;\s*ShotIsLegendary = false;") {
    throw "Inside the Hawk's Eye every arrow a bow looses is a Perfect Shot, whenever it is loosed; a Legendary Shot is the firing tick's."
}
if ($global -notmatch "if \(archer == null \|\| source is not EntitySource_ItemUse use \|\| use\.Item\?\.useAmmo != AmmoID\.Arrow\)") {
    throw "Only an arrow a bow looses takes the Perfect Shot (not a sentry's, not a trap's)."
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
if ($onHit -notmatch 'if \(target\.whoAmI == Prey && !Eye\)\s*\{\s*AddFocus\(\(HasPassive\("Tracker"\) \? ArcherHunt\.TrackerPreyFocus : ArcherHunt\.PreyFocus\) \* AccFocusRegenMult \* AccPreyFocusMult\);' -or
    $onHit -notmatch "if \(target\.whoAmI == Prey\)\s*\{[\s\S]*?Jump\(target\);") {
    throw "THE HUNT: every arrow that strikes the prey fills the bar (never inside the Hawk's Eye), and a fallen prey's mark jumps."
}
$jump = Get-Block $player "private void Jump(NPC from)"
if ($jump -notmatch "ArcherHunt\.JumpRange" -or $jump -notmatch "npc\.CanBeChasedBy\(\)" -or $jump -notmatch "SetPrey\(next\);") { throw "The mark jumps to the nearest foe within JumpRange." }
$open = Get-Block $player "private void OpenEye()"
if ($open -notmatch "int ticks = ArcherHunt\.EyeTicksFor\(AccEyeBonusTicks\);" -or $open -notmatch "Focus = 0f;" -or
    $open -notmatch "SetCooldown\(ticks \+ rest\)" -or $open -notmatch "SendHunt\(Mod, Player\.whoAmI, HuntEye, ticks, ignoreClient: -1\)") {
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
if ($crit -notmatch "crit \+= ArcherHunt\.LegendaryCrit;" -or $crit -notmatch "crit \+= ArcherHunt\.PerfectCrit;" -or $crit -notmatch "crit \+= ArcherHunt\.HighCrit \* FullDraw\(\);") {
    throw "A Perfect Shot is a crit far more often (a Legendary more still), and a high bar adds its own."
}
if ((Const "PerfectDamage") -ne 1.35 -or (Const "StormPerfectDamage") -ne 1.45 -or (Const "LegendaryDamage") -ne 1.8 -or (Const "PerfectCrit") -ne 20 -or (Const "LegendaryCrit") -ne 50 -or (Const "LegendaryEvery") -ne 8) {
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
if ($postAI -notmatch "if \(!shaped\)" -or $postAI -notmatch "DustID\.GoldFlame" -or $postAI -notmatch "if \(projectile\.owner == Main\.myPlayer && projectile\.ModProjectile is not StaffSpell\)\s*\{\s*Seek\(projectile\);") {
    throw "A Perfect Shot trails gold on every client, and the owner bends it toward the prey (not what a bow sends that goes its own way: D-077)."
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

# --- 7. The tiers shape it -------------------------------------------------------------------------
$tier = Read-File "Content\Players\MechanicTierPlayer.cs"
if ($tier -notmatch "archer\.AccFocusRegenMult \+= gain;" -or $tier -notmatch "archer\.AccFocusLossMult \*= slower;" -or
    $tier -notmatch "archer\.AccPerfectDamage \+= power;" -or $tier -notmatch "archer\.AccEyeBonusTicks \+= window;") {
    throw "The tiers: Concentration faster and steadier, Perfect Shots harder, the Hawk's Eye longer."
}
# The armour ladder's hooks (2026-10-02): Stalker the prey, Hawkeye Garb the rhythm, Sunhawk the eye.
$reset = Get-Block $player "public override void ResetEffects()"
$end = Get-Block $player "private void EndEye()"
if ($reset -notmatch "AccPreyFocusMult = 1f;" -or $reset -notmatch "AccEyeRestCut = 0;" -or $reset -notmatch "AccEyeKeep = 0f;" -or
    $open -notmatch "rest = System\.Math\.Max\(ArcherHunt\.MinEyeRest, rest - AccEyeRestCut\);" -or (Const "MinEyeRest") -ne 60 -or
    $end -notmatch "AddFocus\(AccEyeKeep\);") {
    throw "The gear's hooks: the prey's fill (AccPreyFocusMult), the key's rest cut (never under MinEyeRest), and the Concentration the eye leaves (AccEyeKeep) -- reset every frame."
}
$ceremony = Read-File "Content\Systems\AwakeningCeremony.cs"
if ($ceremony -notmatch "MARK YOUR PREY" -or $ceremony -notmatch 'opens the HAWK''S EYE' -or $ceremony -notmatch '"Archer" => \$"Your HAWK''S EYE lasts \{window\} longer') {
    throw "The Awakening says what the hunt is, and what the tiers add."
}

# --- 8. The Bow branch, written to the keystone ------------------------------------------------------
# Nineteen nodes in a chain, each a plain Ranger bonus (EterniaStatsPlayer) and one turn of the hunt
# for the promoted Archer -- and every card says what the code does, with the code's own numbers.
$registry = Read-File "Content\Passives\PassiveRegistry.cs"
$stats    = Read-File "Content\Players\EterniaStatsPlayer.cs"
$keystone = Read-File "Content\Players\KeystonePlayer.cs"

$bowNodes = [regex]::Matches($registry, 'new PassiveNode\(\s*"([^"]+)",\s*"([^"]*)",\s*(\d+),\s*"Bow",\s*(\d+),\s*"([^"]*)"')
if ($bowNodes.Count -ne 19) { throw "The Bow branch carries $($bowNodes.Count) authored nodes; it is written to the keystone (19 + LEGEND OF THE HUNT)." }

$ladder = @(
    @{ Name = "Bow Precision"; Cost = 1 }, @{ Name = "Eagle Eye"; Cost = 1 }, @{ Name = "Hunter Instinct"; Cost = 2 },
    @{ Name = "Piercing Shot"; Cost = 2 }, @{ Name = "Storm of Arrows"; Cost = 3 }, @{ Name = "Marksman"; Cost = 3 },
    @{ Name = "True Flight"; Cost = 3 }, @{ Name = "Volley"; Cost = 4 }, @{ Name = "Hunter's Mark"; Cost = 4 },
    @{ Name = "Tracker"; Cost = 4 }, @{ Name = "Steady Hands"; Cost = 5 }, @{ Name = "Keen Talons"; Cost = 5 },
    @{ Name = "Long Watch"; Cost = 5 }, @{ Name = "Tireless Pursuit"; Cost = 6 }, @{ Name = "Exposed Prey"; Cost = 6 },
    @{ Name = "Full Draw"; Cost = 6 }, @{ Name = "Flurry"; Cost = 7 }, @{ Name = "Unblinking"; Cost = 7 },
    @{ Name = "Sky Sovereign"; Cost = 7 })
$previous = ""
$lastAffinity = 0
for ($i = 0; $i -lt $ladder.Count; $i++) {
    $node = $bowNodes[$i]
    $name = $node.Groups[1].Value
    if ($name -ne $ladder[$i].Name) { throw "Bow node $i is '$name'; expected '$($ladder[$i].Name)' (the branch is a chain: the order is the path)." }
    if ([int]$node.Groups[3].Value -ne $ladder[$i].Cost) { throw "'$name' costs $($node.Groups[3].Value); expected $($ladder[$i].Cost) -- the ladder only climbs." }
    if ([int]$node.Groups[4].Value -lt $lastAffinity) { throw "'$name' gives less affinity than the node before it." }
    if ($node.Groups[5].Value -ne $previous) { throw "'$name' should follow '$previous'." }
    if ($node.Groups[2].Value -notmatch ' - Archer: ') { throw "The card of '$name' should read '<plain Ranger bonus> - Archer: <its turn of the hunt>'." }
    if ($stats -notmatch ('HasActivePassive\(soulPlayer\.ActiveSoul, "' + [regex]::Escape($name) + '"\)')) { throw "EterniaStatsPlayer should give '$name' its plain Ranger bonus." }
    $previous = $name
    $lastAffinity = [int]$node.Groups[4].Value
}

$cards = @(
    @{ Node = "Bow Precision"; Src = $player; Card = 'your arrows fly 10% faster'
       Code = @('if \(IsActiveArcher\(\) && HasPassive\("Bow Precision"\)\)\s*\{\s*velocity \*= ArcherHunt\.BowPrecisionVelocity;') },
    @{ Node = "Eagle Eye"; Src = $player; Card = 'patience fills your Concentration half again as fast'
       Code = @('if \(IsActiveArcher\(\) && HasPassive\("Eagle Eye"\)\)\s*\{\s*regen \*= ArcherHunt\.EagleEyeRegen;') },
    @{ Node = "Hunter Instinct"; Src = $player; Card = 'a foe your arrows fell fills 22 Concentration'
       Code = @('if \(HasPassive\("Hunter Instinct"\) && !Eye\)\s*\{\s*AddFocus\(ArcherHunt\.HunterInstinctFocus\);') },
    @{ Node = "Piercing Shot"; Src = $global; Card = 'a Perfect Shot pierces 3 more foes'
       Code = @('"Piercing Shot"\) && projectile\.penetrate > 0\)\s*\{\s*projectile\.penetrate \+= ArcherHunt\.PiercingShotPierce;') },
    @{ Node = "Storm of Arrows"; Src = $player; Card = 'a Perfect Shot hits 45% harder than a plain arrow, not 35%'
       Code = @('HasPassive\("Storm of Arrows"\) \? ArcherHunt\.StormPerfectDamage : ArcherHunt\.PerfectDamage\) \+ AccPerfectDamage') },
    @{ Node = "Marksman"; Src = $global; Card = 'the distance bonus is half again: up to +60% from 50 tiles away, not +40%'
       Code = @('ArcherHunt\.DistanceBonusAt\(tiles, stats\.HasActivePassive\(soul\.ActiveSoul, "Marksman"\)\)') },
    @{ Node = "True Flight"; Src = $global; Card = 'a Perfect Shot ignores 30 defense, not 15'
       Code = @('"True Flight"\)\s*\? ArcherHunt\.TrueFlightArmorPen\s*: ArcherHunt\.PerfectArmorPen') },
    @{ Node = "Volley"; Src = $global; Card = 'your arrows hit a foe still at full health 25% harder'
       Code = @('HasActivePassive\(soul\.ActiveSoul, "Volley"\) &&\s*target\.life >= target\.lifeMax\)\s*\{\s*bonus \+= ArcherHunt\.VolleyBonus;') },
    @{ Node = "Hunter's Mark"; Src = $player; Card = 'your arrows hit your prey 20% harder, not 10%'
       Code = @('if \(HasPassive\("Hunter''s Mark"\)\)\s*\{\s*AccPreyBonus \+= ArcherHunt\.HuntersMarkPreyBonus;') },
    @{ Node = "Tracker"; Src = $player; Card = 'every arrow that strikes your prey fills 8 Concentration, not 5'
       Code = @('AddFocus\(\(HasPassive\("Tracker"\) \? ArcherHunt\.TrackerPreyFocus : ArcherHunt\.PreyFocus\) \* AccFocusRegenMult \* AccPreyFocusMult\)') },
    @{ Node = "Steady Hands"; Src = $player; Card = 'a blow rattles your Concentration half as much'
       Code = @('if \(HasPassive\("Steady Hands"\)\)\s*\{\s*AccFocusLossMult \*= ArcherHunt\.SteadyHandsLoss;') },
    @{ Node = "Keen Talons"; Src = $global; Card = 'inside the Hawk''s Eye your arrows bend toward your prey twice as hard, from 50 tiles away, not 40'
       Code = @('bool keen = archer\.HasPassive\("Keen Talons"\);', 'keen \? ArcherHunt\.KeenTalonsSeekRange : ArcherHunt\.EyeSeekRange',
                'keen \? ArcherHunt\.EyeSeekTurn \* ArcherHunt\.KeenTalonsTurn : ArcherHunt\.EyeSeekTurn') },
    @{ Node = "Long Watch"; Src = $player; Card = 'your Hawk''s Eye lasts a second longer'
       Code = @('if \(HasPassive\("Long Watch"\)\)\s*\{\s*AccEyeBonusTicks \+= ArcherHunt\.LongWatchTicks;') },
    @{ Node = "Tireless Pursuit"; Src = $player; Card = 'when your prey falls the mark jumps up to 45 tiles, not 30, and the jump fills 15 Concentration'
       Code = @('bool pursuit = HasPassive\("Tireless Pursuit"\);', 'pursuit \? ArcherHunt\.PursuitJumpRange : ArcherHunt\.JumpRange',
                'if \(pursuit && !Eye\)\s*\{\s*AddFocus\(ArcherHunt\.PursuitFocus \* AccFocusRegenMult\);') },
    @{ Node = "Exposed Prey"; Src = $global; Card = 'your arrows ignore 15 of your prey''s defense'
       Code = @('if \(target\.whoAmI == archer\.Prey\)\s*\{[^}]*if \(stats\.HasActivePassive\(soul\.ActiveSoul, "Exposed Prey"\)\)\s*\{\s*modifiers\.ArmorPenetration \+= ArcherHunt\.ExposedPreyArmorPen;') },
    @{ Node = "Full Draw"; Src = $player; Card = 'your bar''s own bonus is doubled: +10% damage from 31 Concentration, +20% and +10% crit from 61'
       Code = @('return IsActiveArcher\(\) && HasPassive\("Full Draw"\) \? ArcherHunt\.FullDrawMult : 1f;', 'return ArcherHunt\.HighBonus \* FullDraw\(\);',
                'ArcherHunt\.MidBonus \* FullDraw\(\)', 'crit \+= ArcherHunt\.HighCrit \* FullDraw\(\);') },
    @{ Node = "Flurry"; Src = $player; Card = 'after your Hawk''s Eye closes, your bows shoot 15% faster until the key is ready again'
       Code = @('public override float UseSpeedMultiplier\(Item item\)\s*\{\s*return IsActiveArcher\(\) && !Eye && !Player\.GetModPlayer<SkillPlayer>\(\)\.CanUseSkill\(\) && IsBow\(item\) && HasPassive\("Flurry"\)\s*\? ArcherHunt\.FlurrySpeed\s*: 1f;') },
    @{ Node = "Unblinking"; Src = $player; Card = 'after your Hawk''s Eye closes the key rests 8 s, not 10'
       Code = @('int rest = HasPassive\("Unblinking"\) \? ArcherHunt\.UnblinkingRest : ArcherHunt\.EyeRest;', 'SetCooldown\(ticks \+ rest\)') },
    @{ Node = "Sky Sovereign"; Src = $player; Card = 'every Perfect Shot gains another +10% (45% harder than a plain arrow, 55% with Storm of Arrows), and so does a Legendary Shot'
       Code = @('if \(HasPassive\("Sky Sovereign"\)\)\s*\{\s*AccPerfectDamage \+= ArcherHunt\.SkySovereignPerfect;', 'damage \*= ArcherHunt\.LegendaryDamage \+ AccPerfectDamage;') })
foreach ($pair in $cards) {
    if ($registry -notmatch [regex]::Escape($pair.Card)) { throw "'$($pair.Node)' no longer promises '$($pair.Card)' on its card." }
    foreach ($pattern in $pair.Code) {
        if ($pair.Src -notmatch $pattern) { throw "'$($pair.Node)' promises '$($pair.Card)' but the code does not do it." }
    }
}
$equips = Get-Block $player "public override void PostUpdateEquips()"
if ($equips -notmatch "if \(!IsActiveArcher\(\)\)\s*\{\s*return;\s*\}\s*ApplyBranch\(\);") {
    throw "The promoted Archer's Bow nodes ride the hooks every frame (PostUpdateEquips -> ApplyBranch)."
}

# The numbers the cards quote.
$promised = @{
    BowPrecisionVelocity = 1.1; EagleEyeRegen = 1.5; HunterInstinctFocus = 22; PiercingShotPierce = 3; StormPerfectDamage = 1.45; PerfectDamage = 1.35
    MarksmanDistance = 1.5; TrueFlightArmorPen = 30; PerfectArmorPen = 15; VolleyBonus = 0.25; PreyBonus = 0.1; HuntersMarkPreyBonus = 0.1
    TrackerPreyFocus = 8; PreyFocus = 5; SteadyHandsLoss = 0.5; KeenTalonsTurn = 2; KeenTalonsSeekRange = 800; EyeSeekRange = 640; LongWatchTicks = 60
    PursuitJumpRange = 720; JumpRange = 480; PursuitFocus = 15; ExposedPreyArmorPen = 15; FullDrawMult = 2; MidBonus = 0.05; HighBonus = 0.1; HighCrit = 5
    MidBar = 31; HighBar = 61; FlurrySpeed = 1.15; UnblinkingRest = 480; EyeRest = 600; SkySovereignPerfect = 0.10
    LegendaryDamage = 1.8; LegendaryCrit = 50; LegendaryArmorPen = 40; LegendFallTicks = 60; LegendMaxTicks = 180 }
foreach ($k in $promised.Keys) {
    if ([math]::Abs((Const $k) - $promised[$k]) -gt 0.0001) { throw "ArcherHunt.$k must stay $($promised[$k]): a card promises it." }
}

# LEGEND OF THE HUNT: the summit is the hunt's, not a flat trade.
if ($registry -notmatch '"Bow" => "Legend of the Hunt",') { throw "The Bow keystone is LEGEND OF THE HUNT (HAWKEYE sat beside the HAWK'S EYE and touched nothing of the hunt)." }
if ($registry -notmatch [regex]::Escape('"Bow" => "KEYSTONE - LEGEND OF THE HUNT: every 8th Perfect Shot is a LEGENDARY SHOT (80% harder than a plain arrow, +50% crit, through 40 defense, piercing everything), and a prey felled inside the Hawk''s Eye keeps it open a second longer (3 s more at most).",')) {
    throw "The keystone's card must say what LEGEND OF THE HUNT does, with its own numbers."
}
if ($keystone -match 'case "Bow":\s*Player\.') { throw "LEGEND OF THE HUNT is held by ArcherPlayer, not a flat always-on stat in KeystonePlayer." }
if ($registry -notmatch '\["Hawkeye"\] = 5,') { throw "A save holding HAWKEYE (bought at 5) must drop it and get its 5 points back (RetiredPassives)." }
$lengthen = Get-Block $player "private void LengthenEye()"
if ($lengthen -notmatch "int add = System\.Math\.Min\(ArcherHunt\.LegendFallTicks, ArcherHunt\.LegendMaxTicks - eyeLengthened\);" -or
    $lengthen -notmatch "skill\.SetCooldown\(skill\.SkillCooldown \+ add\);" -or
    $lengthen -notmatch "SendHunt\(Mod, Player\.whoAmI, HuntEyeLonger, add, ignoreClient: -1\)" -or
    $onHit -notmatch "if \(Eye && HasKeystone\(PassiveRegistry_KeystoneBow\)\)\s*\{\s*LengthenEye\(\);\s*\}\s*Jump\(target\);" -or
    $open -notmatch "eyeLengthened = 0;") {
    throw "LEGEND OF THE HUNT: a prey felled inside the Hawk's Eye keeps it open a second longer (three at most an eye), the key's rest waits for it, and every client is told."
}
if ($receive -notmatch "else if \(kind == HuntEyeLonger && Eye && value > 0\)\s*\{\s*EyeTimer \+= value;\s*EyeTicksTotal \+= value;") { throw "A remote copy wears the longer eye too." }

Write-Host "Archer hunt source smoke test passed."
