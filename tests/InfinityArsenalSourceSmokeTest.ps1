$ErrorActionPreference = "Stop"

# THE INFINITY ARSENAL (2026-09-23, the Infinity Mage pass): eight weapons of pure mana, one per
# stage, each a plain magic weapon for anyone with a SIGNATURE on its tooltip that reads better in
# the well. What has to stay true:
#   - eight weapons on one base (InfinityWeapon), Item.damage literal in each file, a damage and
#     rarity ladder that only climbs, a recipe at the right station for its stage;
#   - every signature is named, described, and DONE. Since 2026-12-24 (D-077) each is a gesture of its own,
#     cast by its own spell in Projectiles/Infinity (InfinityMovesSourceSmokeTest holds them to it): the
#     lights, the constellation, the cup, the threads, the splitting, the ring, the hole, the nine gates.
#     Here: that each does what its tooltip says, with the tooltip's own numbers;
#   - the well is fed by rhythm and through FeedOverflow (sealed under the Overload), on the owner's client
#     only; a free right click is no cast and feeds nothing;
#   - nothing pays twice: the Overload's drops fire their own bolts, not the arsenal's spells;
#   - sprites from the generators, names in the hjson, and the promotion tome on its own art.

$repoRoot = Split-Path -Parent $PSScriptRoot
$magic = Join-Path $repoRoot "Content\Items\Weapons\Magic"
function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    Get-Content -Raw $path
}

$base  = Read-File (Join-Path $magic "InfinityWeapon.cs")
$bolt  = Read-File (Join-Path $repoRoot "Content\Projectiles\ManaBolt.cs")
$mage2 = Read-File (Join-Path $repoRoot "Content\Players\InfinityMagePlayer.cs")
$mage  = Read-File (Join-Path $repoRoot "Content\Players\InfinityMagePlayer.cs")

# --- 1. The ladder ------------------------------------------------------------------------------------
$ladder = @(
    @{ Name = "ManaSpark";          Damage = 10; Mana = 4;  Rare = "White";    Station = "WorkBenches";          Signature = "Kindle" },
    @{ Name = "StarlitWand";        Damage = 16; Mana = 8;  Rare = "Blue";     Station = "Anvils";               Signature = "Constellation" },
    @{ Name = "WellspringTome";     Damage = 35; Mana = 16; Rare = "Orange";   Station = "Anvils";               Signature = "Overfill" },
    @{ Name = "ArcaneSiphon";       Damage = 49; Mana = 16; Rare = "LightRed"; Station = "MythrilAnvil";         Signature = "Siphon" },
    @{ Name = "RecursionScepter";   Damage = 56; Mana = 20; Rare = "Pink";     Station = "MythrilAnvil";         Signature = "Recursion" },
    @{ Name = "Loopstaff";          Damage = 64; Mana = 24; Rare = "Lime";     Station = "MythrilAnvil";         Signature = "Loop" },
    @{ Name = "BoundlessOrb";       Damage = 81; Mana = 28; Rare = "Yellow";   Station = "MythrilAnvil";         Signature = "Singularity" },
    @{ Name = "CodexOfTheInfinite"; Damage = 71; Mana = 32; Rare = "Red";      Station = "LunarCraftingStation"; Signature = "The Nine Gates" })
$hjson = Read-File (Join-Path $repoRoot "en-US.hjson")
$previousPerCast = 0
$previousMana = 0
foreach ($w in $ladder) {
    $src = Read-File (Join-Path $magic "$($w.Name).cs")
    if ($src -notmatch "class $($w.Name)\s*:\s*InfinityWeapon") { throw "$($w.Name) must be an InfinityWeapon." }
    if ($src -notmatch "Item\.damage = $($w.Damage);") { throw "$($w.Name) must declare Item.damage = $($w.Damage); in plain sight." }
    # What a cast costs only climbs. Doubled on 2026-09-26 (the owner: "aumentar el costo de mana de
    # ellas para que la eficiencia valga la pena"): the sticker price is the arsenal's, the
    # Infinity Mage's efficiency is what makes it cheap.
    if ($src -notmatch "mana: $($w.Mana),") { throw "$($w.Name) costs $($w.Mana) mana a cast." }
    if ($w.Mana -lt $previousMana) { throw "$($w.Name) costs less mana ($($w.Mana)) than the rung before ($previousMana): the arsenal's price only climbs." }
    $previousMana = $w.Mana
    if ($src -notmatch "rare: ItemRarityID\.$($w.Rare)\b") { throw "$($w.Name) is $($w.Rare) (its stage)." }
    if ($src -notmatch "\.AddTile\(TileID\.$($w.Station)\)") { throw "$($w.Name) is made at the $($w.Station) (its stage)." }
    if ($src -notmatch "SignatureName => `"$($w.Signature)`";" -or $src -notmatch 'SignatureText => \$?"[^\r\n]{20,}";') { throw "$($w.Name) names and describes its signature ($($w.Signature))." }
    if (-not (Test-Path (Join-Path $magic "$($w.Name).png"))) { throw "$($w.Name).png is missing; run tools\gen_items.ps1." }
    if ($hjson -notmatch "$($w.Name)\s*:\s*\{" -and $hjson -notmatch "$($w.Name)\.DisplayName") { throw "en-US.hjson has no entry for $($w.Name)." }

    # What a cast is worth only climbs (the Codex, held, throws three weapons a use).
    $perCast = if ($w.Name -eq "CodexOfTheInfinite") { $w.Damage * 3 } else { $w.Damage }
    if ($perCast -le $previousPerCast) { throw "$($w.Name) is worth $perCast a cast, not more than the rung before ($previousPerCast): the ladder only climbs." }
    $previousPerCast = $perCast
}
if ($base -notmatch 'public abstract class InfinityWeapon : ModItem' -or $base -notmatch 'new TooltipLine\(Mod, "EterniaInfinitySignature", \$"SIGNATURE - \{SignatureName\}: \{SignatureText\}"\)') {
    throw "InfinityWeapon puts the signature on the tooltip, the shields' way."
}
if ($base -notmatch 'Item\.shoot = ModContent\.ProjectileType<ManaBolt>\(\);') { throw "An Infinity weapon with no gesture to make fires the ManaBolt." }

# --- 2. Every signature is DONE --------------------------------------------------------------------------
function Spell($name) { return Read-File (Join-Path $repoRoot "Content\Projectiles\Infinity\$name.cs") }
$spark = Read-File (Join-Path $magic "ManaSpark.cs")
if ($spark -notmatch 'lit\.Count >= MostLights' -or $spark -notmatch 'cast\.Cast<KindledStar>' -or $spark -notmatch '\.Throw\(1 \+ i \* 4\)') { throw "Kindle: right click throws the lights, and all of them together are one star." }
$wand = Spell "HungStar"
if ($wand -notmatch 'all\.Count >= StarlitWand\.MostStars' -or $wand -notmatch 'PureMana\.Killed\(target\)[\s\S]{0,80}PureMana\.GiveBack\(Owner, ManaBolt\.StarTitheMana, ManaBolt\.StarTitheOverflow\);') { throw "Constellation: the last star closes the figure, and a kill pays its tithe." }
$tome = Read-File (Join-Path $magic "WellspringTome.cs")
if ($tome -notmatch 'player\.statMana >= player\.statManaMax2 \|\| Brimming\(player\)' -or $tome -notmatch 'quick \? 2f : 1f') { throw "Overfill: the cup fills twice as fast with the mana full, or the well brimming." }
$threads = Spell "SiphonThreads"
if ($threads -notmatch 'PureMana\.GiveBack\(Owner, ManaBolt\.SiphonMana, ManaBolt\.SiphonOverflow\);') { throw "Siphon: a drink hands back mana and feeds the well." }
$scepter = Read-File (Join-Path $magic "RecursionScepter.cs")
if ($scepter -notmatch 'float share = Brimming\(cast\.Player\) \? BrimShare : ChildShare;') { throw "Recursion: its pieces keep more of the blow when brimming." }
$loopstaff = Read-File (Join-Path $magic "Loopstaff.cs")
$ring = Spell "LoopRing"
if ($loopstaff -notmatch 'cast\.Player\.GetManaCost\(Item\) / 2\)' -or $ring -notmatch 'PureMana\.GiveBack\(Owner, \(int\)Projectile\.ai\[2\], 0f\);' -or $ring -notmatch '\.Missed\(\)' -or $ring -notmatch '\.Caught\(\)') { throw "A caught ring hands back half its cost and heats the next; a ring missed loses the heat." }
$hole = Spell "OpenHollow"
if ($hole -notmatch 'PureMana\.Overloaded\(Owner\)') { throw "The Boundless Orb's hole grows faster in the Overload." }
$codex = Read-File (Join-Path $magic "CodexOfTheInfinite.cs")
if ($codex -notmatch 'public override float EchoFractionFor\(Player player, float fraction\) => 1f;') { throw "The Codex's echo carries the whole spell." }
if ($mage2 -notmatch 'fraction = weapon\.EchoFractionFor\(Player, fraction\);') { throw "The Overload's drops ask the weapon what the echo carries." }

# --- 3. The well is fed through the mechanic, on the owner's client, and a free right click feeds it nothing ---
if ($mage -notmatch 'public void FeedOverflow\(float amount\)\s*\{\s*if \(!IsActiveInfinityMage\(\) \|\| Overloaded\)\s*\{\s*return;\s*\}\s*AddOverflow\(amount\);') { throw "FeedOverflow is sealed under the Overload and goes through AddOverflow (the tree's multipliers)." }
if ($mage -notmatch 'altFunctionUse == 2') { throw "A right click that costs no mana is no cast: it fills no well (OnConsumeMana)." }
foreach ($k in 'HungStar', 'SiphonThreads', 'LoopRing') {
    $c = Spell $k; $at = $c.IndexOf('PureMana.GiveBack('); $before = $c.Substring([Math]::Max(0, $at - 420), [Math]::Min(420, $at))
    if ($before -notmatch '\bMine\b' -and $c -notmatch 'if \(Mine[^\r\n]*\)[\s\S]{0,240}Caught\(\);') { throw "$k pays on the owner's client only." }
}
# Signature shapes are set on EVERY client (ai travels; OnSpawn only runs where the bolt was cast).
if ($bolt -match 'public override void OnSpawn' -or $bolt -notmatch 'if \(Projectile\.localAI\[0\] == 0f\)\s*\{\s*Projectile\.localAI\[0\] = 1f;\s*Setup\(\);') { throw "The bolt's signature shape is set on the first tick of every client, not in OnSpawn." }

# --- 4. The hole: pulls where NPCs live, never a boss -----------------------------------------------------------
if ($hole -notmatch 'if \(!Light\(npc\)\)') { throw "The pull moves NPCs only where they are simulated, and never a boss (Light)." }

# --- 5. Sprites and names ----------------------------------------------------------------------------------------------------
foreach ($png in @("Content\Projectiles\ManaBolt.png", "Content\Projectiles\ManaSingularity.png", "Content\Items\Weapons\Promotion\InfinityTome.png")) {
    if (-not (Test-Path (Join-Path $repoRoot $png))) { throw "$png is missing; run the generators." }
}
$bolts = Read-File (Join-Path $repoRoot "tools\gen_bolts.ps1")
if ($bolts -notmatch "n='ManaBolt'" -or $bolts -notmatch "n='ManaSingularity'") { throw "The two projectiles are drawn by tools\gen_bolts.ps1." }
if ($hjson -notmatch 'ManaBolt\.DisplayName: Mana Bolt' -or $hjson -notmatch 'ManaSingularity\.DisplayName: Mana Singularity') { throw "The projectiles have their names in the hjson (so tML does not add them itself)." }
$tomeReward = Read-File (Join-Path $repoRoot "Content\Items\Weapons\Promotion\InfinityTome.cs")
if ($tomeReward -notmatch '"ETERNIA/Content/Items/Weapons/Promotion/InfinityTome"') { throw "The Infinity Tome wears its own art, not the Cursed Apprentice Tome's." }
if ($tomeReward -notmatch 'Item\.mana = 8;') { throw "The Infinity Tome costs 8 mana a page (doubled 2026-09-26, like the arsenal)." }
$gen = Read-File (Join-Path $repoRoot "tools\gen_items.ps1")
$materialsBlock = [regex]::Match($gen, '\$materials = \[ordered\]@\{([\s\S]+?)\n\}').Groups[1].Value
foreach ($key in @("ManaSpark", "Starlit", "Wellspring", "ArcaneSiphon", "Recursion", "Loopstaff", "BoundlessOrb", "Infinite", "InfinityTome")) {
    # In MATERIALS (matched first), or 'Spark' and 'Arc' win: the Mana Spark came out as the Spark Rod's twin.
    if ($materialsBlock -notmatch "'$key'=@\(") { throw "tools\gen_items.ps1 must list '$key' among the MATERIALS, or a short material key ('Spark', 'Arc') takes its icon." }
}

# --- 6. Every weapon's bolt LOOKS like its own (2026-09-25) -------------------------------------------
# Owner: "trataste de hacer que cada arma sea unica y especial en cuestion de proyectil?" -- the
# arsenal fired one near-white dart tinted seven ways (in flight the Mana Spark and the Arcane Siphon
# were the same shot in two colours, and the Boundless Orb fired the Codex's). Each signature has a
# look of its own now, drawn by tools\gen_bolts.ps1 and picked by ManaBolt.PreDraw.
$signatures = @{}
foreach ($w in $ladder) {
    $src = Read-File (Join-Path $magic "$($w.Name).cs")
    $sig = [regex]::Match($src, 'protected override int Signature => ManaBolt\.(\w+);').Groups[1].Value
    if (-not $sig) { throw "$($w.Name) must tag its bolt with a ManaBolt signature." }
    if ($signatures.ContainsKey($sig)) { throw "$($w.Name) and $($signatures[$sig]) fire the same bolt ($sig): every weapon has a look of its own." }
    $signatures[$sig] = $w.Name
}
# The look table follows the signature numbers (the Codex's runes apart: one per glyph).
$consts = @{}
$signatureBlock = [regex]::Match($bolt, 'public const int Spark = 0;[\s\S]*?\r?\n\s*\r?\n').Value
foreach ($m in [regex]::Matches($signatureBlock, 'public const int (\w+) = (\d+);')) { $consts[[int]$m.Groups[2].Value] = $m.Groups[1].Value }
if ($consts.Count -lt 10) { throw "ManaBolt's signature numbers (Spark = 0 ... Orb = 9) must stand together." }
$lookPaths = @([regex]::Match($bolt, 'LookPaths =\s*\{([^}]+)\}').Groups[1].Value -split ',' | ForEach-Object { $_.Trim() } | Where-Object { $_ })
if ($lookPaths.Count -ne $consts.Count) { throw "ManaBolt.LookPaths has $($lookPaths.Count) looks for $($consts.Count) signatures." }
for ($i = 0; $i -lt $lookPaths.Count; $i++) {
    $expected = if ($consts[$i] -eq 'Infinite') { 'null' } else { '"ETERNIA/Content/Projectiles/ManaBolt_' + $consts[$i] + '"' }
    if ($lookPaths[$i] -cne $expected) { throw "ManaBolt.LookPaths[$i] is $($lookPaths[$i]), but signature $i is $($consts[$i]): the looks must follow the signature numbers (ETERNIA/ prefix)." }
}
$looks = @($consts.Values | Where-Object { $_ -ne 'Infinite' } | ForEach-Object { "ManaBolt_$_" }) + @("ManaBolt_Rune0", "ManaBolt_Rune1", "ManaBolt_Rune2")
Add-Type -AssemblyName System.Drawing
foreach ($look in $looks) {
    $png = Join-Path $repoRoot "Content\Projectiles\$look.png"
    if (-not (Test-Path $png)) { throw "$look.png is missing; run tools\gen_bolts.ps1." }
    if ($bolts -notmatch "n='$look'") { throw "$look is drawn by tools\gen_bolts.ps1." }
    $img = [System.Drawing.Image]::FromFile($png)
    try { if ($img.Width -gt 48 -or $img.Height -gt 48 -or $img.Width -lt 4) { throw "$look.png is $($img.Width)x$($img.Height): bolts are small (4-48 px)." } } finally { $img.Dispose() }
}
if ($bolt -notmatch 'looks\[i\] = ModContent\.Request<Texture2D>\(LookPaths\[i\]\);' -or $bolt -notmatch 'runes\[i\] = ModContent\.Request<Texture2D>\(RunePaths\[i\]\);') { throw "ManaBolt loads every look." }
foreach ($r in 0..2) {
    if ($bolt -cnotmatch ('"ETERNIA/Content/Projectiles/ManaBolt_Rune' + $r + '"')) { throw "ManaBolt loads the Codex's rune $r (ETERNIA/ prefix, case and all)." }
}
if ($bolt -notmatch 'public override bool PreDraw\(ref Color lightColor\)[\s\S]*?Main\.EntitySpriteDraw\(texture, Projectile\.Center \+ offset - Main\.screenPosition[\s\S]*?return false;') { throw "ManaBolt draws its own look (PreDraw returns false after drawing it)." }
if ($bolt -match 'IsEcho') { throw "The ghost echo retired (2026-09-26): the Overload's drops fire the echo." }
# The promotion tome's charms are its own, and it says what they do.
if ($tomeReward -notmatch 'Item\.shoot = ModContent\.ProjectileType<Talisman>\(\);' -or $tomeReward -notmatch 'SIGNATURE - Talismans: ' -or $tomeReward -match 'FireBoltProjectile') { throw "The Infinity Tome throws its talismans, and says so in the arsenal's way." }
$tomeEntry = [regex]::Match($hjson, 'InfinityTome: \{[\s\S]+?\n\t\t\t\}').Value
if ($tomeEntry -match 'Tooltip: ""') { throw "The Infinity Tome's tooltip was empty: it must say what the tome is." }

Write-Host "Infinity arsenal source smoke test passed."
