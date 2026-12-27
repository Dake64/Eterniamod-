$ErrorActionPreference = "Stop"

# PROTOTYPE-01'S ENTRANCE (D-071, 2026-12-19; docs/prototype01-forms.md). The owner: "cuando ocupes
# el invocador del prototipo 1 tenga una animacion especial dependiendo la soul que tengas para que
# se sienta unico", and chose: both parts (the core rises from the hand in the Soul's colour and
# shoots up, then each form arrives its own way), the name big across the screen, and about four
# seconds the summoner can move through while the boss neither strikes nor can be struck.
# What this pins:
#
#   1. THE FRAME (PrototypeBoss): with a form, the intro is the form's entrance; it cannot be struck
#      and deals no contact damage, keeps the summoner as its target, lasts ArrivalTicks (4 s), and
#      the spot it began on travels with the fight's state, so every client shows the same entrance.
#   2. THE RITUAL AND THE NAME (PrototypeForm, PrototypeTitleUI): the same for every form; the
#      name is shown by each client (never a server) for 2.5 s; the core is not drawn in the hand.
#   3. EACH FORM its own arrival and its own Soul colour (SoulUI's), and nothing in an arrival
#      can hurt: no shots, no live whip; vanilla sounds only; at most one flash of its own (the
#      rule is three a second at most, and the ritual has one).

$repoRoot = Split-Path -Parent $PSScriptRoot
$bossDir = Join-Path $repoRoot "Content\NPCs\Bosses"

$base = Get-Content -Raw (Join-Path $bossDir "PrototypeBoss.cs")
$formBase = Get-Content -Raw (Join-Path $bossDir "PrototypeForm.cs")
$p01 = Get-Content -Raw (Join-Path $bossDir "Prototype01.cs")
$title = Get-Content -Raw (Join-Path $repoRoot "Content\UI\PrototypeTitleUI.cs")
$core = Get-Content -Raw (Join-Path $repoRoot "Content\Items\Bosses\CorruptedSoulCore.cs")

# --- 1. The frame ----------------------------------------------------------------------------
if ($base -notmatch '(?s)private void DoIntro\(Player player\)\s*\{.*?if \(Form != null\)\s*\{\s*DoArrival\(player\);\s*return;') { throw "With a form, Prototype-01's intro must be the form's entrance (DoArrival)." }
if ($base -notmatch '(?s)private void DoArrival\(Player summoner\)\s*\{.*?NPC\.dontTakeDamage = true;\s*NPC\.damage = 0;') { throw "During the entrance the boss can neither be struck nor deal contact damage." }
if ($base -notmatch '(?s)private void DoArrival\(Player summoner\)\s*\{.*?if \(actionTimer >= PrototypeForm\.ArrivalTicks\)\s*\{\s*BeginReposition\(\);') { throw "The entrance must end after ArrivalTicks and start the fight." }
if ($base -notmatch 'internal bool Arriving => action == Action\.Intro && Form != null && !Dying;') { throw "PrototypeBoss.Arriving: the intro of a form, while it is not dying." }
if ($base -notmatch '(?s)if \(!Arriving\)\s*\{\s*NPC\.TargetClosest\(\);') { throw "During the entrance the boss keeps the summoner as its target (no TargetClosest)." }
if ($base -notmatch '(?s)writer\.Write\(introSpot\.X\);\s*writer\.Write\(introSpot\.Y\);\s*writer\.Write\(\(sbyte\)introSide\);' -or
    $base -notmatch 'introSpot = new Vector2\(reader\.ReadSingle\(\), reader\.ReadSingle\(\)\);') {
    throw "The entrance's spot and side must travel in SendExtraAI / ReceiveExtraAI (every client shows the same entrance)."
}
if ($base -notmatch '(?s)if \(Arriving\)\s*\{\s*Form\.DrawEntrance\(.*?opacity \*= Form\.ArrivalOpacity;') { throw "PreDraw must draw the entrance and show the body only as much as it has arrived." }
# (2026-12-27, D-097: finding the summoner is shared by both Prototypes, in PrototypeBoss.FindSummoner.)
if ($p01 -notmatch 'Player summoner = FindSummoner\(source\);' -or $base -notmatch '(?s)protected Player FindSummoner\(IEntitySource source\)\s*\{.*?NPC\.target = summoner\.whoAmI;') { throw "Prototype-01's first target is the player who summoned it (the entrance is theirs)." }

# --- 2. The ritual and the name --------------------------------------------------------------
if ($formBase -notmatch 'public const int ArrivalTicks = 240;') { throw "The entrance lasts about four seconds (ArrivalTicks = 240), as the owner chose." }
if ($formBase -notmatch 'public const int RitualTicks = 60;' -or $formBase -notmatch 'public const int TitleTick = 170;') { throw "The ritual (60 ticks) and the name (at tick 170) keep their place in the entrance." }
if ($formBase -notmatch '(?s)if \(timer == TitleTick && !Main\.dedServ\)\s*\{\s*UI\.PrototypeTitleUI\.Show\(') { throw "The form's name is shown at TitleTick, on clients only." }
if ($formBase -notmatch '(?s)private void Ritual\(Player summoner, int timer\)\s*\{.*?if \(Main\.dedServ\)\s*\{\s*return;') { throw "The ritual's particles are drawn by clients only." }
if ($formBase -notmatch 'public virtual Color SoulColour => Color\.White;') { throw "PrototypeForm.SoulColour: each form gives its Soul's colour." }
if ($title -notmatch 'class PrototypeTitleUI : ModSystem') { throw "PrototypeTitleUI is a ModSystem (its own interface layer)." }
if ($title -notmatch 'if \(Main\.dedServ \|\|') { throw "The name is never shown on a server." }
if ($title -notmatch 'DisplayTicks = 150;') { throw "The name stays about 2.5 seconds (150 ticks), as the owner chose." }
if ($title -notmatch 'Utils\.DrawBorderStringBig\(') { throw "The name is drawn big (DrawBorderStringBig)." }
# (2026-12-25, D-079: the chained vessel has its own entrance too, so this holds for every Soul and for none.)
if ($core -notmatch 'Item\.noUseGraphic = true;' -or $core -match 'UseSound') { throw "The core is not drawn in the raised hand (the ritual draws it) and does not roar over the ritual." }

# --- 3. Each form ----------------------------------------------------------------------------
$forms = @{
    "PrototypeWarriorForm"  = "OrangeRed"
    "PrototypeMageForm"     = "DeepSkyBlue"
    "PrototypeRangerForm"   = "LimeGreen"
    "PrototypeSummonerForm" = "MediumPurple"
    "PrototypeChainedForm"  = ""
}
foreach ($name in $forms.Keys) {
    $src = Get-Content -Raw (Join-Path $bossDir "$name.cs")
    if ($forms[$name] -and $src -notmatch "public override Color SoulColour => Color\.$($forms[$name]);") { throw "$name : its Soul colour is $($forms[$name]) (SoulUI's)." }
    # (The chained vessel's drawing in it are its own chains, let down from the sky: DrawBonds, over and behind the body.)
    foreach ($hook in 'ArrivalCenter', 'ArrivalAlpha', 'ArrivalEffects', $(if ($name -eq 'PrototypeChainedForm') { 'DrawBonds' } else { 'DrawArrival' })) {
        if ($src -notmatch "(protected|public) override \w+ $hook\(") { throw "$name must make its own arrival ($hook)." }
    }

    $m = [regex]::Match($src, '(?s)// The entrance \(D-071.*?// (Geometry|Drawing)')
    if (-not $m.Success) { throw "$name : its arrival must sit in its own section ('The entrance (D-071)')." }
    $arrival = $m.Value
    # (the form's own Spawn(...) and Call...(...) make hurting shots and creatures; ParticleSystem.Spawn only draws)
    if ($arrival -match 'NewProjectile|StartCrack\(|(?<![\w.])Spawn\(|Call(Hound|Wing|Totem)\(|live = true') { throw "$name : nothing in its arrival can hurt (no shots, no creatures, no live whip)." }
    if ($arrival -match 'new SoundStyle\(') { throw "$name : its arrival uses vanilla sounds only." }
    if (([regex]::Matches($arrival, 'ParticleBursts\.Flash\(')).Count -gt 1) { throw "$name : at most one flash of its own in its arrival (three a second at most)." }
}

# --- 4. The Warrior's sword ------------------------------------------------------------------
# The owner (2026-12-19), having seen it: the sword that falls from the sky must be the one in its
# hand, and the entrance more menacing ("que infunda temor") and more exaggerated. So its own blade
# (sheet and glow) falls at twice its size, buries itself, and the hand takes that very sword where
# it stands; the world darkens and a heart beats while it comes.
$warrior = Get-Content -Raw (Join-Path $bossDir "PrototypeWarriorForm.cs")
$wm = [regex]::Match($warrior, '(?s)// The entrance \(D-071\).*?// Geometry').Value
if ($wm -notmatch 'Load\(ref bladeAsset, "Prototype01_WarriorBlade"\)' -or $wm -notmatch 'Load\(ref bladeGlowAsset, "Prototype01_WarriorBlade_Glow"\)') { throw "The Warrior's falling sword is the sword of its hand (Prototype01_WarriorBlade and its glow), not a drawing of its own." }
if ($wm -notmatch 'private const float GiantScale = 2f;') { throw "The falling sword is twice its size, a whole scale (crisp pixels)." }
if ($warrior -notmatch 'tScale = arriving < BodyLands \? 0\.02f : GiantScale;') { throw "The hand takes the giant sword as it is (same size) the moment it lands on the hilt." }
if ($wm -notmatch 'BuriedGrip\(PlantPoint\(spot, side\)\) - HandDown') { throw "The vessel lands with its hand on the buried sword's hilt." }
# (2026-12-25: darkening the world is every form's helper now, PrototypeForm.Darken.)
if ($wm -notmatch 'Darken\(spriteBatch' -or $wm -notmatch 'Heartbeats' -or $formBase -notmatch '(?s)void Darken\(.*?TextureAssets\.MagicPixel') { throw "The Warrior's entrance darkens the world and beats like a heart." }

Write-Host "Prototype entrance source smoke test passed (the form's entrance cannot strike or be struck, keeps the summoner, lasts 4 s and is synced; the ritual and the name on clients; each form its own arrival and Soul colour, harmless, vanilla sounds, one flash at most)."
