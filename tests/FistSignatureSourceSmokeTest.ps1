$ErrorActionPreference = "Stop"

# Every fist does ONE thing only it does. Owner, 2026-09-14: "haz que cada uno tenga un sprite
# diferente y que hagan cosas unicas" -- until then most fists were "a debuff for N seconds" and
# two of them the same debuff. Now each has a signature in one of three IFistWeapon hooks
# (ConfigurePunch / ModifyPunchHit / OnPunchHit), built from FistEffects (Inflict, Burst, Echo,
# NearestOtherEnemy) and the FistBurst projectile. This pins each signature, that no debuff is
# two fists' signature, and the plumbing the signatures rest on.

$repoRoot = Split-Path -Parent $PSScriptRoot
$fistDir = Join-Path $repoRoot "Content\Items\Weapons\Fighter"

function Src($name) { return Get-Content -Raw (Join-Path $fistDir "$name.cs") }
function Pin($name, $src, $pattern, $what) {
    if ($src -notmatch $pattern) { throw "$name lost its signature: $what." }
}

# --- 1. Thirteen signatures ---------------------------------------------------------------------

$s = Src "PaddedFists"
Pin "PaddedFists" $s 'punch\.ai\[1\] != FighterPunchProjectile\.KindHand' "FLURRY counts hand punches only (a jab never earns a jab)"
Pin "PaddedFists" $s '\+\+landed < 3' "FLURRY fires on the third landed punch"
Pin "PaddedFists" $s 'FistEffects\.Echo\(owner, owner\.Center, target\.Center, FighterPunchProjectile\.KindJab, punch\.damage / 2, punch\.knockBack\)' "FLURRY throws a half-damage jab from the hand at the target"

$s = Src "IronKnuckles"
Pin "IronKnuckles" $s 'public void ConfigurePunch\(Projectile punch\)\s*\{\s*punch\.penetrate = 2;' "THROUGH: the punch pierces one more enemy"

$s = Src "ProspectorsGauntlets"
Pin "ProspectorsGauntlets" $s 'FistEffects\.Inflict\(target, BuffID\.Midas, 300\)' "GOLD FEVER: Midas for 5 s"

$s = Src "ThornfistGauntlets"
Pin "ThornfistGauntlets" $s 'bool wasPoisoned = target\.HasBuff\(BuffID\.Poisoned\);' "BRAMBLE reads the poison before applying it"
Pin "ThornfistGauntlets" $s 'FistEffects\.Inflict\(target, BuffID\.Poisoned, 360\)' "BRAMBLE: Poisoned for 6 s"
Pin "ThornfistGauntlets" $s 'if \(!wasPoisoned \|\| \+\+onPoisoned < 4\)' "BRAMBLE bursts on the fourth punch on a poisoned foe"
Pin "ThornfistGauntlets" $s 'FistEffects\.Burst\(owner, target\.Center, 70, punch\.damage / 2, BuffID\.Poisoned, DustID\.JungleSpore\)' "BRAMBLE's spore burst (70 px, half damage, Poisoned)"

$s = Src "MoltenKnuckles"
Pin "MoltenKnuckles" $s 'modifiers\.SourceDamage \*= 1f \+ 0\.05f \* heat;' "HEAT: +5 % damage a stack"
Pin "MoltenKnuckles" $s 'heat = System\.Math\.Min\(heat \+ 1, 5\);' "HEAT caps at 5 stacks"
Pin "MoltenKnuckles" $s 'if \(wasBurning\)' "HEAT stacks only on a burning foe"
Pin "MoltenKnuckles" $s 'public override void UpdateInventory\(Player player\)\s*\{\s*if \(heat > 0 && --heatTimer <= 0\)\s*\{\s*heat = 0;' "HEAT cools when the timer runs out"
Pin "MoltenKnuckles" $s 'heatTimer = 120;' "HEAT lasts 2 s past the last hit"

$s = Src "BloodfeastGauntlets"
Pin "BloodfeastGauntlets" $s 'if \(target\.life <= 0\)\s*\{\s*Feed\(owner, 10\);' "FEAST: a kill feeds 10"
Pin "BloodfeastGauntlets" $s 'bool wounded = target\.life < target\.lifeMax / 2;' "FEAST reads the foe's half-health line"
Pin "BloodfeastGauntlets" $s 'if \(wounded \|\| Main\.rand\.NextBool\(3\)\)\s*\{\s*Feed\(owner, 2\);' "FEAST: 2 life on one hit in three, every hit below half"
Pin "BloodfeastGauntlets" $s 'amount = System\.Math\.Min\(amount, owner\.statLifeMax2 - owner\.statLife\);' "FEAST never overheals"

$s = Src "TrainingGauntlet"
Pin "TrainingGauntlet" $s 'owner\.AddBuff\(BuffID\.Swiftness, 90\);' "FOOTWORK: Swiftness for 1.5 s on every hit"

$s = Src "MythrilBrawlers"
Pin "MythrilBrawlers" $s 'bool wasFrostburned = target\.HasBuff\(BuffID\.Frostburn\);' "ICICLES read the frostburn before applying it"
Pin "MythrilBrawlers" $s 'if \(!wasFrostburned \|\| owner\.whoAmI != Main\.myPlayer \|\| !Main\.rand\.NextBool\(2\)\)' "ICICLES: one hit in two on a frostburned foe, owner side only"
Pin "MythrilBrawlers" $s 'ProjectileID\.FrostBoltSword,\s*punch\.damage \* 3 / 5,' "ICICLES: an icicle at 60 % damage"
Pin "MythrilBrawlers" $s 'target\.Center \+ new Vector2\(Main\.rand\.Next\(-24, 25\), -200f\)' "ICICLES fall from above the target"

$s = Src "HallowedKnuckles"
Pin "HallowedKnuckles" $s 'Item\.crit = 12;' "RADIANCE: +12 % crit"
Pin "HallowedKnuckles" $s 'if \(hit\.Crit\)\s*\{\s*FistEffects\.Burst\(owner, target\.Center, 100, punch\.damage \* 3 / 5, 0, DustID\.Enchanted_Gold, target\);' "RADIANCE: a crit bursts into light around the foe (100 px, 60 %, no debuff; since 2026-10-03 not on the foe itself, which it struck twice)"

$s = Src "NightfallGauntlets"
Pin "NightfallGauntlets" $s 'FistEffects\.Inflict\(target, BuffID\.Ichor, 300\)' "ECLIPSE: Ichor for 5 s"
Pin "NightfallGauntlets" $s 'punch\.ai\[1\] != FighterPunchProjectile\.KindHand' "ECLIPSE: a shadow never casts another"
Pin "NightfallGauntlets" $s 'NPC next = FistEffects\.NearestOtherEnemy\(target, target\.Center, 240f\);' "ECLIPSE jumps to the nearest other enemy within 240 px"
Pin "NightfallGauntlets" $s 'FistEffects\.Echo\(owner, target\.Center, next\.Center, FighterPunchProjectile\.KindShadow, punch\.damage \* 3 / 5, punch\.knockBack\)' "ECLIPSE's shadow punch at 60 % from the target on to the next"

$s = Src "PlaguebringerFists"
Pin "PlaguebringerFists" $s 'bool wasVenomed = target\.HasBuff\(BuffID\.Venom\);' "CONTAGION reads the venom before applying it"
Pin "PlaguebringerFists" $s 'FistEffects\.Inflict\(target, BuffID\.Venom, 300\)' "CONTAGION: Venom for 5 s"
Pin "PlaguebringerFists" $s 'if \(wasVenomed && target\.life <= 0\)\s*\{\s*FistEffects\.Burst\(owner, target\.Center, 120, punch\.damage \* 2 / 5, BuffID\.Venom, DustID\.Venom\);' "CONTAGION: a venomed foe that dies spreads Venom (120 px, 40 %)"

$s = Src "LuminiteKnuckles"
Pin "LuminiteKnuckles" $s 'modifiers\.HitDirectionOverride = target\.Center\.X < owner\.Center\.X \? 1 : -1;' "GRAVITY: the knockback runs toward the owner"
Pin "LuminiteKnuckles" $s 'if \(distance <= 48f\)\s*\{\s*modifiers\.Knockback \*= 0\.25f;\s*return;' "GRAVITY: at point-blank the foe barely moves"
Pin "LuminiteKnuckles" $s 'modifiers\.Knockback \*= 1\.5f;' "GRAVITY pulls harder than it would push"

$s = Src "EternalFury"
Pin "EternalFury" $s 'public override float UseSpeedMultiplier\(Player player\) => 1f \+ 0\.03f \* fury;' "FURY: +3 % attack speed a stack"
Pin "EternalFury" $s 'fury = System\.Math\.Min\(fury \+ 1, 10\);' "FURY caps at 10 stacks"
Pin "EternalFury" $s 'furyTimer = 90;' "FURY fades 1.5 s after the last hit"
Pin "EternalFury" $s 'FistEffects\.Inflict\(target, BuffID\.ShadowFlame, 240\)' "FURY keeps Shadowflame for 4 s"
if ($s -match 'BuffID\.Ichor' -or $s -match 'statLife') { throw "EternalFury's Ichor and lifesteal moved to other fists' signatures; it keeps Shadowflame + Fury only." }

# --- 2. No debuff is two fists' signature; every fist has one ---------------------------------

$owners = @{}
$fists = Get-ChildItem -Path $fistDir -Filter "*.cs" | Where-Object { $_.Name -ne "FistEffects.cs" }
foreach ($file in $fists) {
    $src = Get-Content -Raw $file.FullName
    foreach ($m in [regex]::Matches($src, 'FistEffects\.Inflict\(target, BuffID\.(\w+),')) {
        $buff = $m.Groups[1].Value
        if ($owners.ContainsKey($buff) -and $owners[$buff] -ne $file.BaseName) { throw "$buff is the signature of both $($owners[$buff]) and $($file.BaseName); one debuff, one fist." }
        $owners[$buff] = $file.BaseName
    }
    $hooks = @('void ConfigurePunch\(', 'void ModifyPunchHit\(', 'void OnPunchHit\(') | Where-Object { $src -match $_ }
    if ($hooks.Count -eq 0) { throw "$($file.BaseName) has no signature: implement ConfigurePunch, ModifyPunchHit or OnPunchHit." }
    if ($src -match 'target\.AddBuff\(') { throw "$($file.BaseName) applies a debuff by hand; route it through FistEffects.Inflict." }
}
if ($fists.Count -ne 13) { throw "Expected 13 fists; found $($fists.Count). Give the new one a signature and pin it here." }

# --- 3. The plumbing -------------------------------------------------------------------------

$iface = Get-Content -Raw (Join-Path $repoRoot "Content\Items\IFistWeapon.cs")
foreach ($hook in @('void ConfigurePunch\(Projectile punch\) \{ \}', 'void ModifyPunchHit\(Player owner, NPC target, Projectile punch, ref NPC\.HitModifiers modifiers\) \{ \}', 'void OnPunchHit\(Player owner, NPC target, Projectile punch, NPC\.HitInfo hit\) \{ \}')) {
    if ($iface -notmatch $hook) { throw "IFistWeapon must declare the optional hook $hook." }
}

$punch = Get-Content -Raw (Join-Path $repoRoot "Content\Projectiles\FighterPunchProjectile.cs")
if ($punch -notmatch 'Projectile\.usesLocalNPCImmunity = true;' -or $punch -notmatch 'Projectile\.localNPCHitCooldown = -1;') {
    throw "The punch needs local NPC immunity, or a jab/shadow thrown right after a hit bounces off vanilla's 10-frame owner immunity."
}
if ($punch -notmatch 'public const float KindHand = 0f;' -or $punch -notmatch 'public const float KindJab = 1f;' -or $punch -notmatch 'public const float KindShadow = 2f;') {
    throw "The punch must name its kinds (hand / jab / shadow) in ai[1]."
}
if ($punch -notmatch 'fist\.ConfigurePunch\(Projectile\);' -or $punch -notmatch 'fist\.ModifyPunchHit\(player, target, Projectile, ref modifiers\);' -or $punch -notmatch 'fist\.OnPunchHit\(player, target, Projectile, hit\);') {
    throw "The punch must call the fist's three hooks (ConfigurePunch at spawn, ModifyPunchHit, OnPunchHit with the punch and the hit)."
}
if ($punch -notmatch 'if \(Kind == KindShadow\)') { throw "A shadow punch should draw as a shadow (PreDraw tint by kind)." }

$effects = Get-Content -Raw (Join-Path $fistDir "FistEffects.cs")
if ($effects -notmatch 'public static void Burst\(Player owner, Vector2 center, int radius, int damage, int buff, int dust, NPC exclude = null\)') { throw "FistEffects.Burst(owner, center, radius, damage, buff, dust, exclude) is missing (exclude: the foe the burst skips, since the Gate of Pulse, 2026-09-17)." }
if ($effects -notmatch 'ModContent\.ProjectileType<FistBurst>\(\),\s*damage,\s*0f,\s*owner\.whoAmI,\s*radius,\s*buff,\s*dust\)') { throw "Burst must hand radius / buff / dust to FistBurst through ai[0..2]." }
if ($effects -notmatch 'public static void Echo\(Player owner, Vector2 from, Vector2 toward, float kind, int damage, float knockback\)') { throw "FistEffects.Echo(owner, from, toward, kind, damage, knockback) is missing." }
if ($effects -notmatch 'ModContent\.ProjectileType<FighterPunchProjectile>\(\),\s*damage,\s*knockback,\s*owner\.whoAmI,\s*0f,\s*kind\)') { throw "Echo must throw a FighterPunchProjectile with its kind in ai[1]." }
if ($effects -notmatch 'if \(owner\.whoAmI != Main\.myPlayer \|\| damage <= 0\)') { throw "Burst and Echo spawn on the owner's side only." }
if ($effects -notmatch 'public static NPC NearestOtherEnemy\(NPC except, Vector2 center, float range\)') { throw "FistEffects.NearestOtherEnemy is missing." }
if ($effects -notmatch 'npc == except \|\| npc\.friendly \|\| npc\.CountsAsACritter \|\| !npc\.CanBeChasedBy\(\)') { throw "NearestOtherEnemy must skip the foe just hit, friendlies, critters and the unchaseable." }

$burst = Get-Content -Raw (Join-Path $repoRoot "Content\Projectiles\FistBurst.cs")
if ($burst -notmatch 'public override string Texture => "ETERNIA/Content/Projectiles/FighterPunchProjectile";' -or $burst -notmatch 'public override bool PreDraw\(ref Color lightColor\) => false;') {
    throw "FistBurst never draws: it borrows the punch's texture and returns false from PreDraw."
}
if ($burst -notmatch 'Projectile\.usesLocalNPCImmunity = true;' -or $burst -notmatch 'Projectile\.localNPCHitCooldown = -1;' -or $burst -notmatch 'Projectile\.penetrate = -1;') {
    throw "FistBurst hits everything inside once."
}
if ($burst -notmatch 'if \(Projectile\.localAI\[0\] != 0f\)\s*\{\s*return;' -or $burst -notmatch 'Projectile\.width = radius \* 2;') {
    throw "FistBurst sizes itself on its first AI tick (remote clients never run OnSpawn)."
}
if ($burst -notmatch 'FistEffects\.Inflict\(target, buff, FistEffects\.BurstDebuffTicks\);') { throw "FistBurst puts its debuff on through FistEffects.Inflict." }

# --- 4. The tooltips say what the signature does --------------------------------------------

$hjson = Get-Content -Raw (Join-Path $repoRoot "en-US.hjson")
$tips = [ordered]@{
    PaddedFists = 'free jab'; IronKnuckles = 'pierces'; ProspectorsGauntlets = 'more coins'; ThornfistGauntlets = 'bursts spores'
    MoltenKnuckles = 'heat the knuckles'; BloodfeastGauntlets = 'a kill feeds you'; TrainingGauntlet = 'Swiftness'; MythrilBrawlers = 'icicle'
    HallowedKnuckles = 'bursts into light'; NightfallGauntlets = 'shadow jumps'; PlaguebringerFists = 'spreads the plague'
    LuminiteKnuckles = 'pull foes toward you'; EternalFury = 'stacks Fury'
}
foreach ($name in $tips.Keys) {
    $block = [regex]::Match($hjson, "(?s)\t\t\t$name`: \{(.*?)\n\t\t\t\}").Groups[1].Value
    if ($block -notmatch [regex]::Escape($tips[$name])) { throw "$name's tooltip in en-US.hjson should mention its signature ('$($tips[$name])')." }
}

Write-Host "Fist signature source smoke test passed (13 fists, 13 signatures, $($owners.Count) debuffs each owned by one fist)."
