$ErrorActionPreference = "Stop"

# PROTOTYPE-01'S FORMS (D-070, 2026-12-18; docs/prototype01-forms.md). The owner: "que dependa de
# la persona que lo activa cambien su forma de patron y sus ataques tambien y que tambien cambie
# visualmente... que se sienta que son 4 bosses en 1". The 01 copies the class Soul of whoever
# wakes it and fights as that class. What this pins:
#
#   1. WHO decides the form: the summoner's Soul, read once on the server as the boss spawns and
#      kept in ai[0] (Terraria sends it with the boss), so every client fights the same form.
#   2. MULTIPLAYER: only the server picks attacks, and the action, its step and its timer travel in
#      SendExtraAI -- a client never rolls its own fight (before 2026-12-18 each one did).
#   3. THE WARRIOR: its score (D-079, 2026-12-25: phrases in a fixed order, no more picks at random)
#      grows by phase, every blow is warned first, every shot carries the
#      Prototype's colour and is spawned for everyone by the server, and its damage stays where
#      the design puts it.
#   3b. THE MAGE (2026-12-18), the same way: its score by phase, every spell warned (a line, the
#      circle of runes, the orb's flicker), its shots coloured and spawned by the server, its
#      damage, the ray that burns only while it sweeps, the blink that cannot be struck.
#   3c. THE RANGER (2026-12-18), the same way.
#   3d. THE SUMMONER (2026-12-18): its creatures (hounds, wings, totems) under their caps, all
#      spawned by the server; every crack glinted first; its whip live only while it cracks.
#   4. Their names in the game text.
#   5. ITS PIECE (the owner chose it, 2026-12-18): the Warrior form drops the Chainbound Pauldron
#      to every player, in every mode, beside the usual spoils -- and only when it fought as a
#      Warrior. Its answer (the next strike after a hit, +50%) is decided by the player's own client.

$repoRoot = Split-Path -Parent $PSScriptRoot
$bossDir = Join-Path $repoRoot "Content\NPCs\Bosses"
$projDir = Join-Path $repoRoot "Content\Projectiles\Bosses"

$base = Get-Content -Raw (Join-Path $bossDir "PrototypeBoss.cs")
$p01 = Get-Content -Raw (Join-Path $bossDir "Prototype01.cs")
$formBase = Get-Content -Raw (Join-Path $bossDir "PrototypeForm.cs")
$warrior = Get-Content -Raw (Join-Path $bossDir "PrototypeWarriorForm.cs")

# --- 1. The form comes from the summoner's Soul --------------------------------------------
if ($p01 -notmatch 'public override void OnSpawn\(Terraria\.DataStructures\.IEntitySource source\)') { throw "Prototype01 must read its form as it spawns (OnSpawn)." }
if ($p01 -notmatch 'Player summoner = FindSummoner\(source\);' -or $base -notmatch '(?s)protected Player FindSummoner\(IEntitySource source\)\s*\{.*?EntitySource_BossSpawn \{ Target: Player player \}') { throw "Prototype01 must take its form from the player who summoned it (EntitySource_BossSpawn.Target)." }
if ($p01 -notmatch 'EffectiveSoul') { throw "Prototype01 must read the summoner's EffectiveSoul (the phase-safe Soul)." }
# (2026-12-18: the Mage joined the Warrior, then the Ranger, then the Summoner; the line grew with each.)
if ($p01 -notmatch 'NPC\.ai\[0\] = soul == Souls\.SoulId\.Warrior \? FormWarrior : soul == Souls\.SoulId\.Mage \? FormMage : soul == Souls\.SoulId\.Ranger \? FormRanger : soul == Souls\.SoulId\.Summoner \? FormSummoner : FormNone;') { throw "Prototype01 must keep its form in ai[0] (a Warrior Soul -> the Warrior; a Mage Soul -> the Mage; a Ranger Soul -> the Ranger; a Summoner Soul -> the Summoner; no Soul or the Empty Soul -> the chained vessel)." }
if ($p01 -notmatch 'NPC\.ai\[0\] == FormWarrior \? new PrototypeWarriorForm\(this\)\s*: NPC\.ai\[0\] == FormMage \? new PrototypeMageForm\(this\)\s*: NPC\.ai\[0\] == FormRanger \? new PrototypeRangerForm\(this\)\s*: NPC\.ai\[0\] == FormSummoner \? new PrototypeSummonerForm\(this\)\s*: new PrototypeChainedForm\(this\)') { throw "Prototype01's Form must follow ai[0] (no Soul: the chained vessel, a form like the others since D-079)." }
if ($p01 -notmatch 'public const float FormWarrior = 1f;' -or $p01 -notmatch 'public const float FormMage = 2f;' -or $p01 -notmatch 'public const float FormRanger = 3f;' -or $p01 -notmatch 'public const float FormSummoner = 4f;') { throw "The forms' numbers in ai[0] are fixed (Warrior 1, Mage 2, Ranger 3, Summoner 4): a saved or synced boss reads them." }
if ($p01 -notmatch 'this\.GetLocalization\("FormWarrior"\)') { throw "Prototype01 must name its Warrior form from the localization file." }
if ($p01 -notmatch 'this\.GetLocalization\("FormMage"\)') { throw "Prototype01 must name its Mage form from the localization file." }
if ($p01 -notmatch 'this\.GetLocalization\("FormRanger"\)') { throw "Prototype01 must name its Ranger form from the localization file." }
if ($p01 -notmatch 'this\.GetLocalization\("FormSummoner"\)') { throw "Prototype01 must name its Summoner form from the localization file." }

# ai[0] is the form's and no one else's.
if ($base -match 'NPC\.ai\[0\]\s*=' ) { throw "PrototypeBoss writes ai[0], which holds Prototype-01's form." }

# --- 2. The server picks; the fight travels to every client ---------------------------------
if ($base -notmatch 'private void ChooseAttack\(\)\s*\{\s*//[^\n]*\n\s*//[^\n]*\n\s*if \(Main\.netMode == NetmodeID\.MultiplayerClient\)\s*\{\s*return;\s*\}') { throw "ChooseAttack must return at once on a multiplayer client: only the server picks attacks." }
if ($base -notmatch 'public override void SendExtraAI\(System\.IO\.BinaryWriter writer\)' -or $base -notmatch 'public override void ReceiveExtraAI\(System\.IO\.BinaryReader reader\)') { throw "PrototypeBoss must send its fight state to the clients (SendExtraAI / ReceiveExtraAI)." }
foreach ($field in @('writer\.Write\(\(int\)action\);', 'writer\.Write\(actionTimer\);', 'writer\.Write\(\(byte\)step\);', 'writer\.Write\(\(byte\)reps\);')) {
    if ($base -notmatch $field) { throw "SendExtraAI must send $field" }
}
foreach ($field in @('action = \(Action\)reader\.ReadInt32\(\);', 'actionTimer = reader\.ReadInt32\(\);', 'step = reader\.ReadByte\(\);', 'reps = reader\.ReadByte\(\);')) {
    if ($base -notmatch $field) { throw "ReceiveExtraAI must read $field" }
}
if ($base -notmatch 'private void StepTo\(int next\)\s*\{\s*step = next;\s*actionTimer = 0;\s*NPC\.netUpdate = true;') { throw "A step change must be sent (StepTo sets netUpdate)." }
if ($base -notmatch 'private void BeginReposition\(\)\s*\{[^}]*NPC\.netUpdate = true;') { throw "The end of an attack must be sent (BeginReposition sets netUpdate)." }
# What a form's attacks lock in travels behind its length, so a client can always skip it.
if ($base -notmatch 'writer\.Write\(\(ushort\)buffer\.Length\);' -or $base -notmatch 'Form\.Receive\(formReader\);') { throw "A form's own state must travel inside the boss's sync, behind its length." }

# THE SCORE (D-079, 2026-12-25; the owner: "mejora el boss prototipo 1, en cuestion de patron de
# ataques"). A form used to fill a pool and pick at random; now it plays phrases of two to four attacks
# in order, each phrase closed by a breather, by phase. What a phase holds is read from its three tables.
function Score($src, $name) {
    $out = @{}
    foreach ($p in @('First', 'Second', 'Third')) {
        $m = [regex]::Match($src, "(?s)private static readonly int\[\]\[\] $p =\s*\{(.*?)\};")
        if (-not $m.Success) { throw "$name has no $p score." }
        $out[$p] = $m.Groups[1].Value
        foreach ($phrase in [regex]::Matches($m.Groups[1].Value, 'new\[\] \{ (.*?) \}')) {
            $n = ([regex]::Matches($phrase.Groups[1].Value, 'FormAction\(\w+\)|PrototypeBoss\.\w+Action')).Count
            if ($n -lt 2 -or $n -gt 4) { throw "$name, $p score: a phrase is two to four attacks before its breather ($n here)." }
        }
        if ([regex]::Matches($m.Groups[1].Value, 'new\[\] \{').Count -lt 3) { throw "$name's $p score should have at least three phrases." }
    }
    if ($src -notmatch 'protected override int\[\]\[\] Score\(int phase\) => phase == 1 \? First : phase == 2 \? Second : Third;') { throw "$name must play First, Second and Third by phase." }
    return $out
}
function Plays($score, $phases, $attack) { foreach ($p in $phases) { if ($score[$p] -notmatch "FormAction\($attack\)") { return $false } }; return $true }
function Never($score, $phases, $attack) { foreach ($p in $phases) { if ($score[$p] -match "FormAction\($attack\)") { return $false } }; return $true }

# --- 3. The Warrior --------------------------------------------------------------------------
if ($warrior -notmatch 'public override string Sheet => "Prototype01_Warrior";') { throw "The Warrior draws from its own sheets (Prototype01_Warrior)." }

# Its score: Cleave, Thrust and Slam from the first; the Whirlwind and the hurled sword from phase 2; its
# Court, the Execution and the core vent (the Gunslinger's window) only in phase 3.
$score = Score $warrior "The Warrior"
foreach ($a in 'Cleave', 'Thrust', 'Slam') { if (-not (Plays $score @('First', 'Second', 'Third') $a)) { throw "The Warrior plays $a in every phase." } }
foreach ($a in 'Whirlwind', 'Hurl') { if (-not (Never $score @('First') $a) -or -not (Plays $score @('Second', 'Third') $a)) { throw "The Warrior's $a belongs to phase 2 and on." } }
foreach ($a in 'Court', 'Execution') { if (-not (Never $score @('First', 'Second') $a) -or -not (Plays $score @('Third') $a)) { throw "The Warrior's $a belongs to phase 3." } }
if ($score.Third -notmatch 'PrototypeBoss\.CoreVentAction' -or ($score.First + $score.Second) -match 'CoreVentAction') { throw "The core vent (the Gunslinger's window) belongs to the Warrior's phase 3 like the shared fight's." }

# Every blow is warned: the point glints or a line marks the path.
foreach ($attack in @('DoThrust', 'DoSlam', 'DoExecution')) {
    if ($warrior -notmatch "(?s)private void $attack\(Player player\).*?Warn\(") { throw "The Warrior's $attack must mark its path first (Warn)." }
}
if ($warrior -notmatch '(?s)private void DoCleave\(Player player\).*?Glint\(\);') { throw "The Warrior's cleave must glint before it falls." }

# Every shot carries the Prototype's colour and is spawned for everyone by the server.
$calls = [regex]::Matches($warrior, 'Projectile\.NewProjectile\(').Count
$colour = [regex]::Matches($warrior, 'Main\.myPlayer, [^;]*Boss\.Colour\);').Count
if ($calls -eq 0 -or $calls -ne $colour) { throw "Every Warrior shot must pass Main.myPlayer and the Prototype's colour (Boss.Colour) in ai[2] ($colour of $calls do)." }
# Each spawn sits behind a Server check in its own method -- except inside Warn, whose every call
# is behind one.
function MethodBefore($src, $index) {
    $start = [Math]::Max($src.LastIndexOf('private void ', $index), $src.LastIndexOf('public override void ', $index))
    return $src.Substring($start, $index - $start)
}
# Is the end of $before inside an "if (... Server ...)" block, or after an "if (!Server ...) { return; }"?
# (2026-12-25: it used to look for the word in the last 400 characters; the Long Night's shot is further in.)
function UnderServer($before) {
    if ($before -match 'if \(!Server[^)]*\)\s*\{\s*(return|break);') { return $true }
    $depth = 0
    for ($i = $before.Length - 1; $i -ge 0; $i--) {
        if ($before[$i] -eq '}') { $depth++ }
        elseif ($before[$i] -eq '{') {
            if ($depth -gt 0) { $depth--; continue }
            $from = [Math]::Max(0, $i - 160)
            if ($before.Substring($from, $i - $from) -match 'if \([^;{}]*(?<!!)\bServer\b[^;{}]*\)\s*$') { return $true }
        }
    }
    return $false
}
foreach ($m in [regex]::Matches($warrior, 'Projectile\.NewProjectile\(')) {
    $before = MethodBefore $warrior $m.Index
    if ($before -match '^private void Warn\(') { continue }
    if ($before -notmatch 'Server') { throw "A Warrior shot is spawned without a Server check: $($before.Substring(0, [Math]::Min(60, $before.Length)))..." }
}
foreach ($m in [regex]::Matches($warrior, '(?<!void )Warn\(')) {
    $before = MethodBefore $warrior $m.Index
    if (-not (UnderServer $before)) { throw "A Warrior warning is spawned without a Server check: $($before.Substring(0, [Math]::Min(60, $before.Length)))..." }
}
if ($warrior -notmatch 'private bool Server => Main\.netMode != NetmodeID\.MultiplayerClient;') { throw "The Warrior's Server check must be the multiplayer client test." }

# Its damage, before the 01's 0.75 and the Expert step (the design table in prototype01-forms.md).
foreach ($d in @('BladeDamage = 28;', 'WaveDamage = 18;', 'RuptureDamage = 24;', 'RiftDamage = 36;', 'CourtDamage = 22;')) {
    if ($warrior -notmatch [regex]::Escape($d)) { throw "The Warrior's damage moved: $d (change the design and this test together)." }
}
if ($warrior -notmatch 'PrototypeBoss\.Damage\(\(int\)\(BladeDamage \* Boss\.DamageScale\)\)') { throw "The Warrior's blade must scale like every Prototype shot (ScaledDamage x the boss's scale)." }

# The blade hurts only while a cut is live, never on the wind-up.
$blade = Get-Content -Raw (Join-Path $projDir "PrototypeBladeStrike.cs")
if ($blade -notmatch 'if \(!Live\)\s*\{\s*return false;\s*\}') { throw "PrototypeBladeStrike must hurt only while the cut is live." }
if ($blade -notmatch 'prototype\.Dying') { throw "PrototypeBladeStrike must go when the boss starts to die." }

# Its shots are hostile; the warning never hurts.
foreach ($p in @('PrototypeBladeStrike', 'PrototypeCleaveWave', 'PrototypeGroundRupture', 'PrototypeExecutionRift', 'PrototypeCourtSword')) {
    $src = Get-Content -Raw (Join-Path $projDir "$p.cs")
    if ($src -notmatch 'Projectile\.hostile = true;' -or $src -notmatch 'Projectile\.friendly = false;') { throw "$p must be a hostile shot." }
}
$court = Get-Content -Raw (Join-Path $projDir "PrototypeCourtSword.cs")
if ($court -notmatch 'public override bool CanHitPlayer\(Player target\) => Flying;' -or $court -notmatch 'private const int Mark = 26;') { throw "A sword of the Court hurts only once it flies, and marks its line for 26 ticks first." }
$warn = Get-Content -Raw (Join-Path $projDir "PrototypeWarningLine.cs")
if ($warn -notmatch 'public override bool\? CanDamage\(\) => false;' -or $warn -notmatch 'Projectile\.hostile = false;') { throw "PrototypeWarningLine is a warning: it must never hurt." }

# A form is drawn and synced through the base's hooks.
foreach ($hook in @('public abstract string Sheet', 'protected abstract int[][] Score(int phase);', 'public abstract void Act', 'public virtual void Send', 'public virtual void Receive')) {
    if ($formBase -notmatch [regex]::Escape($hook)) { throw "PrototypeForm lost $hook" }
}
if ($base -notmatch 'Form\?\.Draw\(spriteBatch, screenPos, tint, opacity, -1\);') { throw "PrototypeBoss must draw its form's pieces over the body (the Warrior's sword arm)." }

# --- 3b. The Mage (2026-12-18) -------------------------------------------------------------
$mage = Get-Content -Raw (Join-Path $bossDir "PrototypeMageForm.cs")
if ($mage -notmatch 'public override string Sheet => "Prototype01_Mage";') { throw "The Mage draws from its own sheets (Prototype01_Mage)." }

# Its score: the runes, the orbs and the blink from the first; the ray and the Mirror from phase 2; the
# Dial, the Starfall and the core vent only in phase 3.
$score = Score $mage "The Mage"
foreach ($a in 'Runes', 'Orbs', 'Blink') { if (-not (Plays $score @('First', 'Third') $a)) { throw "The Mage plays $a from the first." } }
foreach ($a in 'Ray', 'Mirror') { if (-not (Never $score @('First') $a) -or -not (Plays $score @('Second', 'Third') $a)) { throw "The Mage's $a belongs to phase 2 and on." } }
foreach ($a in 'Dial', 'Starfall') { if (-not (Never $score @('First', 'Second') $a) -or -not (Plays $score @('Third') $a)) { throw "The Mage's $a belongs to phase 3." } }
if ($score.Third -notmatch 'PrototypeBoss\.CoreVentAction' -or ($score.First + $score.Second) -match 'CoreVentAction') { throw "The core vent (the Gunslinger's window) belongs to the Mage's phase 3 like the shared fight's." }

# Every spell is warned: a line for the ray and the star columns; the circle of runes is its own
# warning (it never hurts; the pillar it bursts into does); the orb flickers before it flies.
foreach ($attack in @('DoRay', 'DoStarfall')) {
    if ($mage -notmatch "(?s)private void $attack\(Player player\).*?Warn\(") { throw "The Mage's $attack must mark its path first (Warn)." }
}
$trap = Get-Content -Raw (Join-Path $projDir "PrototypeRuneTrap.cs")
if ($trap -notmatch 'public override bool\? CanDamage\(\) => false;' -or $trap -notmatch 'Projectile\.hostile = false;') { throw "PrototypeRuneTrap is the warning: the circle never hurts, only the pillar it bursts into." }
if ($trap -notmatch 'if \(Projectile\.owner == Main\.myPlayer\)\s*\{\s*Projectile\.NewProjectile\(') { throw "Only the trap's owner (the server) raises its pillar; every client would raise its own." }
$orb = Get-Content -Raw (Join-Path $projDir "PrototypeArcaneOrb.cs")
if ($orb -notmatch 'private const int Warn = 18;' -or $orb -notmatch 'Timer >= Launch - Warn') { throw "Each orb flickers for 18 ticks before it is thrown." }
if ($orb -notmatch 'if \(Projectile\.owner == Main\.myPlayer\)\s*\{\s*Projectile\.netUpdate = true;') { throw "The orb's owner (the server) sends the throw, so every client flies it the same way." }

# Every shot carries the Prototype's colour and is spawned for everyone by the server.
$calls = [regex]::Matches($mage, 'Projectile\.NewProjectile\(').Count
$colour = [regex]::Matches($mage, 'Main\.myPlayer, [^;]*Boss\.Colour\);').Count
if ($calls -eq 0 -or $calls -ne $colour) { throw "Every Mage shot must pass Main.myPlayer and the Prototype's colour (Boss.Colour) in ai[2] ($colour of $calls do)." }
foreach ($m in [regex]::Matches($mage, 'Projectile\.NewProjectile\(')) {
    $before = MethodBefore $mage $m.Index
    if ($before -notmatch 'Server') { throw "A Mage shot is spawned without a Server check: $($before.Substring(0, [Math]::Min(60, $before.Length)))..." }
}
foreach ($m in [regex]::Matches($mage, '(?<!void )Warn\(')) {
    $before = MethodBefore $mage $m.Index
    if (-not (UnderServer $before)) { throw "A Mage warning is spawned without a Server check: $($before.Substring(0, [Math]::Min(60, $before.Length)))..." }
}
if ($mage -notmatch 'private bool Server => Main\.netMode != NetmodeID\.MultiplayerClient;') { throw "The Mage's Server check must be the multiplayer client test." }
# The shared Warn is spawned for everyone by the server, in the Prototype's colour.
if ($formBase -notmatch '(?s)protected void Warn\(.*?ModContent\.ProjectileType<PrototypeWarningLine>\(\),\s*0, ticks, Main\.myPlayer, angle, length, Boss\.Colour\);') { throw "PrototypeForm.Warn must spawn a harmless warning line in the Prototype's colour." }

# Its damage, before the 01's 0.75 and the Expert step (the design table in prototype01-forms.md).
foreach ($d in @('OrbDamage = 20;', 'PillarDamage = 26;', 'BeamDamage = 30;', 'SparkDamage = 16;', 'StarDamage = 26;')) {
    if ($mage -notmatch [regex]::Escape($d)) { throw "The Mage's damage moved: $d (change the design and this test together)." }
}
foreach ($d in @('OrbDamage', 'PillarDamage', 'BeamDamage', 'SparkDamage', 'StarDamage')) {
    if ($mage -notmatch "PrototypeBoss\.Damage\(\(int\)\($d \* Boss\.DamageScale\)\)") { throw "The Mage's $d must scale like every Prototype shot (ScaledDamage x the boss's scale)." }
}

# The ray hurts only while it burns, and goes when the boss starts to die.
$beam = Get-Content -Raw (Join-Path $projDir "PrototypeArcaneBeam.cs")
if ($beam -notmatch 'if \(!Live\)\s*\{\s*return false;\s*\}') { throw "PrototypeArcaneBeam must hurt only while the ray burns." }
if ($beam -notmatch 'prototype\.Dying') { throw "PrototypeArcaneBeam must go when the boss starts to die." }
if ($beam -notmatch 'CurrentForm\.Beam\(out from, out angle, out length\)') { throw "PrototypeArcaneBeam must follow the form's staff (Beam)." }
if ($mage -notmatch 'return burning && !Boss\.Dying;') { throw "The Mage's Beam burns only during the sweep, never while it dies." }

# While it has blinked away it can be neither struck nor touched; only the server moves it.
if ($mage -notmatch '(?s)if \(step == 1 \|\|[^\n]*\)\s*\{\s*NPC\.dontTakeDamage = true;\s*NPC\.damage = 0;') { throw "While the Mage is gone (Blink) it must take no damage and deal none." }
if ($mage -notmatch '(?s)if \(Server\)\s*\{\s*float side[^}]*NPC\.Center \+= to - Boss\.Core;[^}]*NPC\.netUpdate = true;') { throw "Only the server moves the Mage on a blink, and sends it." }
if ($mage -notmatch 'NPC\.alpha = alpha;') { throw "The blink's fade is worked out on every machine (NPC.alpha is not synced)." }

# The ray's aim is locked by the server and travels with the boss.
if ($mage -notmatch 'writer\.Write\(aim\);' -or $mage -notmatch 'aim = reader\.ReadSingle\(\);') { throw "The Mage's ray aim must travel in its sync (Send / Receive)." }

# Its shots are hostile.
foreach ($p in @('PrototypeRunePillar', 'PrototypeArcaneOrb', 'PrototypeArcaneBeam', 'PrototypeFallingStar')) {
    $src = Get-Content -Raw (Join-Path $projDir "$p.cs")
    if ($src -notmatch 'Projectile\.hostile = true;' -or $src -notmatch 'Projectile\.friendly = false;') { throw "$p must be a hostile shot." }
}

# --- 3c. The Ranger (2026-12-18) -----------------------------------------------------------
$ranger = Get-Content -Raw (Join-Path $bossDir "PrototypeRangerForm.cs")
if ($ranger -notmatch 'public override string Sheet => "Prototype01_Ranger";') { throw "The Ranger draws from its own sheets (Prototype01_Ranger)." }

# Its score: the volley, the marked shot, the rain and the leap from the first; the Vault from phase 2;
# the Long Night, the sweep and the core vent only in phase 3 (once each round of the score, so never twice
# running).
$score = Score $ranger "The Ranger"
foreach ($a in 'Volley', 'Marked', 'Rain', 'Leap') { if (-not (Plays $score @('First', 'Second', 'Third') $a)) { throw "The Ranger plays $a in every phase." } }
if (-not (Never $score @('First') 'Vault') -or -not (Plays $score @('Second', 'Third') 'Vault')) { throw "The Ranger's Vault belongs to phase 2 and on." }
foreach ($a in 'LongNight', 'Sweep') { if (-not (Never $score @('First', 'Second') $a) -or -not (Plays $score @('Third') $a) -or [regex]::Matches($score.Third, "FormAction\($a\)").Count -ne 1) { throw "The Ranger's $a belongs to phase 3, once a round." } }
if ($score.Third -notmatch 'PrototypeBoss\.CoreVentAction' -or ($score.First + $score.Second) -match 'CoreVentAction') { throw "The core vent (the Gunslinger's window) belongs to the Ranger's phase 3 like the shared fight's." }

# Every arrow is warned: the marked shot's line locks before it flies, the rain's strips are marked
# before they fall; the volley, the leap and the sweep glint as the bow is drawn.
if ($ranger -notmatch '(?s)private void DoMarked\(Player player\).*?Warn\(') { throw "The Ranger's marked shot must mark its line first (Warn)." }
if ($ranger -notmatch '(?s)private void DoRain\(Player player\).*?MarkStrip\(' -or $ranger -notmatch '(?s)private void MarkStrip\(.*?Warn\(') { throw "The Ranger's rain must mark the strips it falls on (MarkStrip -> Warn)." }
foreach ($attack in @('DoVolley', 'DoLeap', 'DoSweep')) {
    if ($ranger -notmatch "(?s)private void $attack\(Player player\).*?Glint\(\);") { throw "The Ranger's $attack must glint before it looses." }
}
# The rain falls on a strip only after its warning has run out (stripAt + StripWarning).
if ($ranger -notmatch 'int first = StripWarning - fall;') { throw "The rain must not reach a strip before its warning ends (first = StripWarning - fall)." }

# Every shot carries the Prototype's colour and is spawned for everyone by the server.
$calls = [regex]::Matches($ranger, 'Projectile\.NewProjectile\(').Count
$colour = [regex]::Matches($ranger, 'Main\.myPlayer, [^;]*Boss\.Colour\);').Count
if ($calls -eq 0 -or $calls -ne $colour) { throw "Every Ranger shot must pass Main.myPlayer and the Prototype's colour (Boss.Colour) in ai[2] ($colour of $calls do)." }
foreach ($m in [regex]::Matches($ranger, 'Projectile\.NewProjectile\(')) {
    $before = MethodBefore $ranger $m.Index
    if ($before -notmatch 'Server') { throw "A Ranger shot is spawned without a Server check: $($before.Substring(0, [Math]::Min(60, $before.Length)))..." }
}
foreach ($m in [regex]::Matches($ranger, '(?<!void )Warn\(')) {
    $before = MethodBefore $ranger $m.Index
    if (-not (UnderServer $before)) { throw "A Ranger warning is spawned without a Server check: $($before.Substring(0, [Math]::Min(60, $before.Length)))..." }
}
if ($ranger -notmatch 'private bool Server => Main\.netMode != NetmodeID\.MultiplayerClient;') { throw "The Ranger's Server check must be the multiplayer client test." }

# Its damage, before the 01's 0.75 and the Expert step (the design table in prototype01-forms.md):
# every arrow goes through Shoot, which scales it like every Prototype shot, and names its damage.
foreach ($d in @('ArrowDamage = 20;', 'PiercingDamage = 32;', 'RainDamage = 18;')) {
    if ($ranger -notmatch [regex]::Escape($d)) { throw "The Ranger's damage moved: $d (change the design and this test together)." }
}
if ($ranger -notmatch '(?s)private void Shoot\(Vector2 from, Vector2 velocity, int type, int damage, float mode\)\s*\{\s*if \(!Server\).*?PrototypeBoss\.Damage\(\(int\)\(damage \* Boss\.DamageScale\)\)') { throw "The Ranger's Shoot must be the server's and scale its damage like every Prototype shot." }
$shots = [regex]::Matches($ranger, '(?<!void )Shoot\(').Count
$named = [regex]::Matches($ranger, '(?<!void )Shoot\([^;]*, (ArrowDamage|PiercingDamage|RainDamage), [01]f\);').Count
if ($shots -eq 0 -or $shots -ne $named) { throw "Every Ranger arrow must name its damage (ArrowDamage, PiercingDamage or RainDamage): $named of $shots do." }

# What the server locks in travels with the boss: the marked shot's aim and the sweep's side.
foreach ($f in @('aim', 'sweepSide')) {
    if ($ranger -notmatch "writer\.Write\($f\);" -or $ranger -notmatch "$f = reader\.ReadSingle\(\);") { throw "The Ranger's $f must travel in its sync (Send / Receive)." }
}

# Its shots are hostile.
foreach ($p in @('PrototypeBoneArrow', 'PrototypePiercingShot', 'PrototypePlantedArrow')) {
    $src = Get-Content -Raw (Join-Path $projDir "$p.cs")
    if ($src -notmatch 'Projectile\.hostile = true;' -or $src -notmatch 'Projectile\.friendly = false;') { throw "$p must be a hostile shot." }
}

$planted = Get-Content -Raw (Join-Path $projDir "PrototypePlantedArrow.cs")
if ($planted -notmatch 'public override bool\? CanDamage\(\) => Stuck \? false : null;' -or $planted -notmatch 'private const int Warn = 20;') { throw "A planted arrow is harmless while it is stuck in the ground, and lights up for 20 ticks before it leaps." }

# --- 3d. The Summoner (2026-12-18) ---------------------------------------------------------
# It fights through what it calls: hounds out of the ground, wings out of its cage, totems that
# spit bolts -- and its own whip. Its creatures are hostile projectiles: dodged, never killed (a
# killable one would give EXP and drops like any enemy; that choice is the owner's, later).
$summoner = Get-Content -Raw (Join-Path $bossDir "PrototypeSummonerForm.cs")
if ($summoner -notmatch 'public override string Sheet => "Prototype01_Summoner";') { throw "The Summoner draws from its own sheets (Prototype01_Summoner)." }

# Its score: the pack, the swarm and the lash from the first; the totem and the hook from phase 2; the Cage,
# the Legion and the core vent only in phase 3. With no room for more hounds it lashes instead; with no
# room for a totem it throws the hook.
$score = Score $summoner "The Summoner"
foreach ($a in 'Pack', 'Swarm', 'Lash') { if (-not (Plays $score @('First', 'Second', 'Third') $a)) { throw "The Summoner plays $a in every phase." } }
if (-not (Never $score @('First') 'Hook') -or -not (Plays $score @('Second', 'Third') 'Hook')) { throw "The Summoner's hook belongs to phase 2 and on." }
if (-not (Never $score @('First') 'Totem') -or -not (Plays $score @('Second') 'Totem')) { throw "The totem belongs to phase 2 and on." }
foreach ($a in 'Cage', 'Legion') { if (-not (Never $score @('First', 'Second') $a) -or -not (Plays $score @('Third') $a) -or [regex]::Matches($score.Third, "FormAction\($a\)").Count -ne 1) { throw "The Summoner's $a belongs to phase 3, once a round." } }
if ($score.Third -notmatch 'PrototypeBoss\.CoreVentAction' -or ($score.First + $score.Second) -match 'CoreVentAction') { throw "The core vent (the Gunslinger's window) belongs to the Summoner's phase 3 like the shared fight's." }
if ($summoner -notmatch '(?s)if \(attack == FormAction\(Pack\) && Count\(ModContent\.ProjectileType<PrototypeBoneHound>\(\)\) >= MaxHounds - 1\)\s*\{\s*return FormAction\(Lash\);' -or
    $summoner -notmatch '(?s)if \(attack == FormAction\(Totem\) && Count\(ModContent\.ProjectileType<PrototypeBoneTotem>\(\)\) >= MaxTotems\)\s*\{\s*return FormAction\(Hook\);') { throw "With its pack full the Summoner lashes, with its totems up it throws the hook (Instead)." }

# Its caps: never more than six hounds or three totems at once (checked again as each is called).
if ($summoner -notmatch 'public const int MaxHounds = 6;' -or $summoner -notmatch 'public const int MaxTotems = 3;') { throw "The Summoner's caps moved (6 hounds, 3 totems)." }
if ($summoner -notmatch '(?s)private void CallHound\(.*?Count\(ModContent\.ProjectileType<PrototypeBoneHound>\(\)\) >= MaxHounds') { throw "A hound must not be called over the cap." }
if ($summoner -notmatch '(?s)private void CallTotem\(.*?Count\(ModContent\.ProjectileType<PrototypeBoneTotem>\(\)\) >= MaxTotems') { throw "A totem must not be called over the cap." }

# Every blow is warned: the whip goes back and the hook glints before every crack and before the
# totems; a hound climbs out of its circle harmless; a wing swells white before it dives.
foreach ($attack in @('DoLash', 'DoTotem', 'DoLegion')) {
    if ($summoner -notmatch "(?s)private void $attack\(Player player\).*?Glint\(\);") { throw "The Summoner's $attack must glint before it cracks." }
}
if ($summoner -notmatch '(?s)if \(t == wind - 8\)\s*\{\s*Glint\(\);\s*\}\s*if \(t >= wind\)\s*\{\s*StartCrack\(\);') { throw "Every lash glints before it starts (wind - 8, then StartCrack)." }

# Every creature and the whip are spawned for everyone by the server, in the Prototype's colour.
$calls = [regex]::Matches($summoner, 'Projectile\.NewProjectile\(').Count
$colour = [regex]::Matches($summoner, 'Main\.myPlayer, [^;]*Boss\.Colour\);').Count
if ($calls -eq 0 -or $calls -ne $colour) { throw "Every Summoner spawn must pass Main.myPlayer and the Prototype's colour (Boss.Colour) in ai[2] ($colour of $calls do)." }
foreach ($m in [regex]::Matches($summoner, 'Projectile\.NewProjectile\(')) {
    $before = MethodBefore $summoner $m.Index
    if ($before -notmatch 'Server') { throw "A Summoner spawn has no Server check: $($before.Substring(0, [Math]::Min(60, $before.Length)))..." }
}
foreach ($call in @('CallHound', 'CallWing', 'CallTotem')) {
    if ($summoner -notmatch "(?s)private void $call\([^)]*\)\s*\{\s*if \(!Server") { throw "$call must be the server's alone." }
}
if ($summoner -notmatch 'private bool Server => Main\.netMode != NetmodeID\.MultiplayerClient;') { throw "The Summoner's Server check must be the multiplayer client test." }
# The spur (a crack in phase 2 and on: every hound leaps) is the server's, and travels with each hound.
if ($summoner -notmatch '(?s)if \(!spur \|\| !Server\)\s*\{\s*return;\s*\}.*?p\.ai\[1\] = 1f;\s*p\.netUpdate = true;') { throw "The spur must be the server's, sent with each hound (ai[1], netUpdate)." }

# Its damage, before the 01's 0.75 and the Expert step (the design table in prototype01-forms.md),
# scaled like every Prototype shot.
foreach ($d in @('WhipDamage = 26;', 'HoundDamage = 18;', 'WingDamage = 18;', 'TotemDamage = 16;', 'RibDamage = 24;')) {
    if ($summoner -notmatch [regex]::Escape($d)) { throw "The Summoner's damage moved: $d (change the design and this test together)." }
}
if ($summoner -notmatch 'PrototypeBoss\.Damage\(\(int\)\(damage \* Boss\.DamageScale\)\)' -or $summoner -notmatch 'PrototypeBoss\.Damage\(\(int\)\(WhipDamage \* Boss\.DamageScale\)\)') { throw "The Summoner's spawns must scale their damage like every Prototype shot." }
# The whip hurts only while a crack flies, never while it dies.
if ($summoner -notmatch 'live = action == FormAction\(Lash\) && k >= 3 && k <= CrackAt \+ 10;') { throw "The whip must be live only in the crack's window." }
if ($summoner -notmatch 'live = step == 2 && t <= HookFly \+ 6;') { throw "The thrown hook hurts only while it flies out." }
$rib = Get-Content -Raw (Join-Path $projDir "PrototypeCageRib.cs")
if ($rib -notmatch 'Projectile\.hostile = true;' -or $rib -notmatch 'Age > Hold') { throw "A rib of the cage is hostile, and only once the ring closes." }
if ($summoner -notmatch '(?s)public override bool Blade\(out Vector2 from, out Vector2 to, out float width\).*?return live && !Boss\.Dying;') { throw "The whip must hurt only while live, and never as it dies." }

# Its creatures: hostile; a hound harmless while it climbs out and while it crumbles, a wing until
# it dives, a totem never (only its bolts hurt, fired by the server's copy alone).
foreach ($p in @('PrototypeBoneHound', 'PrototypeBoneWing', 'PrototypeBoneTotem')) {
    $src = Get-Content -Raw (Join-Path $projDir "$p.cs")
    if ($src -notmatch 'Projectile\.hostile = true;' -or $src -notmatch 'Projectile\.friendly = false;') { throw "$p must be hostile." }
    if ($src -notmatch 'Main\.projFrames\[Type\] = 8;') { throw "$p draws 8 frames (4, and 4 burning)." }
}
$hound = Get-Content -Raw (Join-Path $projDir "PrototypeBoneHound.cs")
$wing = Get-Content -Raw (Join-Path $projDir "PrototypeBoneWing.cs")
$totem = Get-Content -Raw (Join-Path $projDir "PrototypeBoneTotem.cs")
if ($hound -notmatch 'public override bool CanHitPlayer\(Player target\) => Risen && Projectile\.timeLeft > Crumble;') { throw "A hound must not bite while it climbs out or crumbles." }
if ($wing -notmatch 'public override bool CanHitPlayer\(Player target\) => Diving;') { throw "A wing must not hurt until it dives." }
if ($wing -notmatch 'private bool Warning => !Diving && Age >= DiveAt - WarnTicks;') { throw "A wing must warn before it dives." }
if ($totem -notmatch 'public override bool CanHitPlayer\(Player target\) => false;') { throw "A totem must never hurt by touch (only its bolts)." }
if ($totem -notmatch '(?s)if \(Projectile\.owner == Main\.myPlayer[^)]*\)\s*\{[^}]*Projectile\.NewProjectile\(') { throw "A totem's bolts must be fired by its owner's copy alone (the server's)." }

# --- 4. Its name ------------------------------------------------------------------------------
$hjson = Get-Content -Raw (Join-Path $repoRoot "en-US.hjson")
if ($hjson -notmatch 'Prototype01\.FormWarrior:\s*Prototype-01, Vessel of the Blade' -and $hjson -notmatch '(?s)Prototype01:\s*\{[^}]*FormWarrior:\s*Prototype-01, Vessel of the Blade') {
    throw "en-US.hjson must name the Warrior form (NPCs.Prototype01.FormWarrior)."
}
if ($hjson -notmatch 'Prototype01\.FormMage:\s*Prototype-01, Vessel of the Tome' -and $hjson -notmatch '(?s)Prototype01:\s*\{[^}]*FormMage:\s*Prototype-01, Vessel of the Tome') {
    throw "en-US.hjson must name the Mage form (NPCs.Prototype01.FormMage)."
}
if ($hjson -notmatch 'Prototype01\.FormRanger:\s*Prototype-01, Vessel of the Bow' -and $hjson -notmatch '(?s)Prototype01:\s*\{[^}]*FormRanger:\s*Prototype-01, Vessel of the Bow') {
    throw "en-US.hjson must name the Ranger form (NPCs.Prototype01.FormRanger)."
}
if ($hjson -notmatch 'Prototype01\.FormSummoner:\s*Prototype-01, Vessel of the Whip' -and $hjson -notmatch '(?s)Prototype01:\s*\{[^}]*FormSummoner:\s*Prototype-01, Vessel of the Whip') {
    throw "en-US.hjson must name the Summoner form (NPCs.Prototype01.FormSummoner)."
}

# --- 5. Its piece -----------------------------------------------------------------------------
if ($p01 -notmatch 'base\.ModifyNPCLoot\(npcLoot\);') { throw "Prototype01's loot must keep the usual spoils (base.ModifyNPCLoot) and add the form's piece." }
if ($p01 -notmatch 'new DropPerPlayerOnThePlayer\(ModContent\.ItemType<ChainboundPauldron>\(\), 1, 1, 1,\s*new PrototypeFormDropCondition\(FormWarrior, "PrototypeWarriorForm"\)\)') {
    throw "The Warrior form must drop the Chainbound Pauldron to every player (DropPerPlayerOnThePlayer, always), on the Warrior-form condition."
}
$cond = Get-Content -Raw (Join-Path $bossDir "PrototypeFormDropCondition.cs")
if ($cond -notmatch 'info\.npc\.ModNPC is Prototype01 && info\.npc\.ai\[0\] == form') { throw "PrototypeFormDropCondition must read the form from the boss's ai[0]." }
if ($cond -notmatch 'CanShowItemDropInUI\(\) => true') { throw "The bestiary must list the form's piece." }
# A drop condition's text, in either form: tModLoader rewrites en-US.hjson on load and turns the
# flat lines (DropConditions.X: ...) into a block (DropConditions: { X: ... }) -- both are the same
# text (2026-12-19: the flat-only check failed after the owner's Build + Reload).
function Has-DropCondition($name) {
    ($hjson -match "DropConditions\.${name}:") -or ($hjson -match "(?s)DropConditions:\s*\{[^}]*\b${name}:")
}
if (-not (Has-DropCondition 'PrototypeWarriorForm')) { throw "en-US.hjson must describe the Warrior-form drop condition (DropConditions.PrototypeWarriorForm)." }

$pauldron = Get-Content -Raw (Join-Path $repoRoot "Content\Items\Accessories\ChainboundPauldron.cs")
if ($pauldron -notmatch 'class ChainboundPauldron : WarriorAccessory') { throw "The Chainbound Pauldron is a Warrior accessory." }
if ($pauldron -match 'AddRecipes') { throw "The Chainbound Pauldron only drops from the Warrior form; it has no recipe." }
$answer = Get-Content -Raw (Join-Path $repoRoot "Content\Players\ChainboundPauldronPlayer.cs")
if ($answer -notmatch 'Player\.whoAmI != Main\.myPlayer') { throw "ChainboundPauldronPlayer: only the player's own client charges the answer." }
if ($answer -notmatch 'AnswerTicks = 180;' -or $answer -notmatch 'AnswerBonus = 0\.5f;') { throw "The pauldron's answer is 3 seconds and +50% (its tooltip says so)." }
if ($answer -notmatch 'CountsAsClass\(DamageClass\.Melee\)' -or $answer -notmatch 'CountsAsClass<ShieldDamage>\(\)') { throw "The pauldron answers the Warriors' blows: melee and the Guardian's shields." }
if ($hjson -notmatch '(?s)ChainboundPauldron:\s*\{.*?\+6% melee damage, \+5 defense.*?3 seconds deals 50% more damage') { throw "The pauldron's tooltip must say what it does (+6% melee damage, +5 defense, 3 seconds, 50%)." }

# The Mage's piece (the owner chose the Crown Shard, 2026-12-18): the same drop, on its own form.
if ($p01 -notmatch 'new DropPerPlayerOnThePlayer\(ModContent\.ItemType<CrownShard>\(\), 1, 1, 1,\s*new PrototypeFormDropCondition\(FormMage, "PrototypeMageForm"\)\)') {
    throw "The Mage form must drop the Crown Shard to every player (DropPerPlayerOnThePlayer, always), on the Mage-form condition."
}
if (-not (Has-DropCondition 'PrototypeMageForm')) { throw "en-US.hjson must describe the Mage-form drop condition (DropConditions.PrototypeMageForm)." }
$shard = Get-Content -Raw (Join-Path $repoRoot "Content\Items\Accessories\CrownShard.cs")
if ($shard -notmatch 'class CrownShard : MageAccessory') { throw "The Crown Shard is a Mage accessory." }
if ($shard -match 'AddRecipes') { throw "The Crown Shard only drops from the Mage form; it has no recipe." }
$wake = Get-Content -Raw (Join-Path $repoRoot "Content\Players\CrownShardPlayer.cs")
if ($wake -notmatch 'Player\.whoAmI != Main\.myPlayer') { throw "CrownShardPlayer: only the player's own client starts the answer." }
if ($wake -notmatch 'AnswerTicks = 180;' -or $wake -notmatch 'ManaCostScale = 0\.5f;') { throw "The shard's answer is 3 seconds at half the mana (its tooltip says so)." }
if ($wake -notmatch '(?s)PostUpdateEquips\(\).*?Player\.manaCost \*= ManaCostScale') { throw "The shard halves the mana cost after every accessory has had its say (PostUpdateEquips)." }
if ($hjson -notmatch '(?s)CrownShard:\s*\{.*?\+6% magic damage, \+4% magic crit.*?3 seconds your spells cost half the mana') { throw "The shard's tooltip must say what it does (+6% magic damage, +4% magic crit, 3 seconds, half the mana)." }

# The Ranger's piece (the owner chose the Chainstring, 2026-12-18): the same drop, on its own form.
if ($p01 -notmatch 'new DropPerPlayerOnThePlayer\(ModContent\.ItemType<Chainstring>\(\), 1, 1, 1,\s*new PrototypeFormDropCondition\(FormRanger, "PrototypeRangerForm"\)\)') {
    throw "The Ranger form must drop the Chainstring to every player (DropPerPlayerOnThePlayer, always), on the Ranger-form condition."
}
if (-not (Has-DropCondition 'PrototypeRangerForm')) { throw "en-US.hjson must describe the Ranger-form drop condition (DropConditions.PrototypeRangerForm)." }
$string = Get-Content -Raw (Join-Path $repoRoot "Content\Items\Accessories\Chainstring.cs")
if ($string -notmatch 'class Chainstring : RangerAccessory') { throw "The Chainstring is a Ranger accessory." }
if ($string -match 'AddRecipes') { throw "The Chainstring only drops from the Ranger form; it has no recipe." }
$taut = Get-Content -Raw (Join-Path $repoRoot "Content\Players\ChainstringPlayer.cs")
if ($taut -notmatch 'Player\.whoAmI != Main\.myPlayer') { throw "ChainstringPlayer: only the player's own client charges the answer." }
if ($taut -notmatch 'AnswerTicks = 180;' -or $taut -notmatch 'AnswerBonus = 0\.5f;') { throw "The Chainstring's answer is 3 seconds and +50% (its tooltip says so)." }
# One shot: everything one use looses in that tick, and the answer is spent the tick after.
if ($taut -notmatch '(?s)public override void PreUpdate\(\)\s*\{\s*if \(loosedAt != 0 && loosedAt != Main\.GameUpdateCount\)\s*\{\s*answer = 0;') { throw "The Chainstring's answer must be spent once the tick of the answered shot is over." }
$mark = Get-Content -Raw (Join-Path $repoRoot "Content\Globals\ChainstringGlobalProjectile.cs")
if ($mark -notmatch 'source is not EntitySource_ItemUse use \|\| projectile\.owner != Main\.myPlayer') { throw "Only a shot a weapon looses, on its shooter's own client, can be answered." }
# Arrows and bullets pierce, each foe once; a rocket or an energy shot keeps how it ends (it explodes where it hits).
if ($mark -notmatch 'use\.Item\.useAmmo == AmmoID\.Arrow \|\| use\.Item\.useAmmo == AmmoID\.Bullet' -or $mark -notmatch 'projectile\.penetrate = -1;' -or $mark -notmatch 'projectile\.localNPCHitCooldown = -1;') {
    throw "The answered shot pierces every foe, each once -- arrows and bullets only."
}
if ($mark -notmatch 'modifiers\.SourceDamage \*= 1f \+ ChainstringPlayer\.AnswerBonus;') { throw "The answered shot deals the Chainstring's 50% more." }
if ($mark -notmatch 'bitWriter\.WriteBit\(answered\);' -or $mark -notmatch 'answered = bitReader\.ReadBit\(\);') { throw "The answered shot's mark must travel to every client (its violet trail)." }
if ($hjson -notmatch '(?s)Chainstring:\s*\{.*?\+6% ranged damage, \+4% ranged crit.*?next shot within 3 seconds deals 50% more damage, and an arrow or bullet pierces every enemy') { throw "The Chainstring's tooltip must say what it does (+6% ranged damage, +4% ranged crit, 3 seconds, 50%, arrows and bullets pierce)." }

# The Summoner's piece (the owner chose "el garfio del latigo", the Whipclaw, 2026-12-19): the same
# drop, on its own form. Its answer lasts the whole 3 seconds (summons hit many times; it is not
# spent on the first hit) and spurs anything that deals summon damage: minions, sentries and whips.
if ($p01 -notmatch 'new DropPerPlayerOnThePlayer\(ModContent\.ItemType<Whipclaw>\(\), 1, 1, 1,\s*new PrototypeFormDropCondition\(FormSummoner, "PrototypeSummonerForm"\)\)') {
    throw "The Summoner form must drop the Whipclaw to every player (DropPerPlayerOnThePlayer, always), on the Summoner-form condition."
}
if (-not (Has-DropCondition 'PrototypeSummonerForm')) { throw "en-US.hjson must describe the Summoner-form drop condition (DropConditions.PrototypeSummonerForm)." }
$claw = Get-Content -Raw (Join-Path $repoRoot "Content\Items\Accessories\Whipclaw.cs")
if ($claw -notmatch 'class Whipclaw : SummonerAccessory') { throw "The Whipclaw is a Summoner accessory." }
if ($claw -match 'AddRecipes') { throw "The Whipclaw only drops from the Summoner form; it has no recipe." }
if ($claw -notmatch 'GetDamage\(DamageClass\.Summon\) \+= SummonDamage' -or $claw -notmatch 'SummonDamage = 0\.06f;') { throw "The Whipclaw gives +6% summon damage (its tooltip says so)." }
$spur = Get-Content -Raw (Join-Path $repoRoot "Content\Players\WhipclawPlayer.cs")
if ($spur -notmatch 'Player\.whoAmI != Main\.myPlayer') { throw "WhipclawPlayer: only the player's own client charges the answer." }
if ($spur -notmatch 'AnswerTicks = 180;' -or $spur -notmatch 'AnswerBonus = 0\.5f;') { throw "The Whipclaw's answer is 3 seconds and +50% (its tooltip says so)." }
if ($spur -notmatch 'proj\.DamageType\.CountsAsClass\(DamageClass\.Summon\)' -or $spur -notmatch 'modifiers\.SourceDamage \*= 1f \+ AnswerBonus;') { throw "The Whipclaw's answer spurs every summon hit: minions, sentries and whips deal 50% more." }
if ($spur -match '(?s)ModifyHitNPCWithProj.*?answer = 0') { throw "The Whipclaw's answer lasts its whole 3 seconds; a summon's hit does not spend it." }
if ($hjson -notmatch '(?s)Whipclaw:\s*\{.*?\+6% summon damage.*?for 3 seconds your minions, sentries and whips deal 50% more damage') { throw "The Whipclaw's tooltip must say what it does (+6% summon damage, 3 seconds, minions, sentries and whips, 50%)." }

Write-Host "Prototype forms source smoke test passed (the summoner's Soul decides, the server picks and syncs, the Warrior's, the Mage's, the Ranger's and the Summoner's pools, warnings, shots, damage and names, the Summoner's creatures and caps, the four forms' pieces)."
