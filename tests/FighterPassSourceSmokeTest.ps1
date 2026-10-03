$ErrorActionPreference = "Stop"

# THE FIGHTER PASS (owner, 2026-09-13: "sigamos con la siguiente subclase de guerrero que es el de
# combo") -- the same treatment the Swordsman got, pinned in one place:
#   1. the Remate says why a press failed and reaches the deep nodes / armour through hooks;
#   2. an armour LADDER with three identities (Ironknuckle / Ironchain / Titanfist);
#   3. the Combo accessory family fused into one slot (Unbroken Wraps / Iron Covenant);
#   4. eleven real Combo nodes after Thousand Cuts, costs that never drop, every node read.

$repoRoot = Split-Path -Parent $PSScriptRoot
$accDir = Join-Path $repoRoot "Content\Items\Accessories"
$armorDir = Join-Path $repoRoot "Content\Items\Armor"

function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    return Get-Content -Raw $path
}
function Defense-Total($src, $name) {
    $m = [regex]::Matches($src, "defense:\s*(\d+)")
    if ($m.Count -ne 3) { throw "$name should have three pieces with a defense value." }
    $sum = 0; foreach ($x in $m) { $sum += [int]$x.Groups[1].Value }; return $sum
}

$fighter  = Read-File (Join-Path $repoRoot "Content\Players\FighterPlayer.cs")
$skill    = Read-File (Join-Path $repoRoot "Content\Players\FighterSkillPlayer.cs")
$punch    = Read-File (Join-Path $repoRoot "Content\Projectiles\FighterPunchProjectile.cs")
$remate   = Read-File (Join-Path $repoRoot "Content\Projectiles\FighterRemateProjectile.cs")
$registry = Read-File (Join-Path $repoRoot "Content\Passives\PassiveRegistry.cs")
$hjson    = Read-File (Join-Path $repoRoot "en-US.hjson")

# --- 1. The Remate ---------------------------------------------------------------------

# (2026-09-16: the Remate OPENS A GATE and throws the Gancho as the opening blow -- see
# FighterComboSourceSmokeTest. A gate opens whether or not anything is in the fist's path, so
# there is no NOTHING IN REACH any more; the failures are the cooldown between chains and a
# chain below max, and the success names the gate opened -- 2026-09-17: one sacrifice at MAX
# Combo per gate, each opening on top of the last; at the world's last gate it BURNS ON.)
foreach ($say in @('"ON COOLDOWN"', 'COMBO {fighter.Combo}/{fighter.EffectiveMaxCombo}', '{FighterGates.NameOf(1).ToUpper()} - x{spent}!', '{FighterGates.NameOf(GateTier).ToUpper()} - x{spent}!', '{FighterGates.NameOf(GateTier).ToUpper()} BURNS ON - x{spent}!')) {
    if ($skill -notmatch [regex]::Escape($say)) { throw "The Remate must announce '$say' (a silent key reads as broken)." }
}
$atMaxCheck = $skill.IndexOf("if (!fighter.AtMaxCombo)")
if ($atMaxCheck -lt 0 -or $atMaxCheck -gt $skill.IndexOf("int spent = fighter.Combo;")) {
    throw "The Remate must check the chain is at max BEFORE sacrificing it."
}
foreach ($hook in @("AccRemateDamageMult = 1f;", "AccRemateRefundFraction = 0f;", "AccRemateRadiusBonus = 0f;")) {
    if ($skill -notmatch [regex]::Escape($hook)) { throw "FighterSkillPlayer.ResetEffects must reset '$hook'." }
}
if ($skill -notmatch '\(30 \+ combo \* 10\) \* AccRemateDamageMult') { throw "The Remate's damage must scale by AccRemateDamageMult." }
if ($skill -notmatch 'kept \+= \(int\)\(\(spent - kept\) \* AccRemateRefundFraction\);') { throw "The set refund must hand back a share of what the Remate spent." }
if ($fighter -notmatch 'AccHurtComboKeep = 0\.5f;' -or $fighter -notmatch 'Combo = \(int\)\(Combo \* keep\);') {
    throw "A hit taken keeps AccHurtComboKeep of the Combo (half by default), raised by equipment with Math.Max."
}

# --- 2. The armour ladder ----------------------------------------------------------------

$knuckle = Read-File (Join-Path $armorDir "IronknuckleSet.cs")
$chain   = Read-File (Join-Path $armorDir "IronchainSet.cs")
$titan   = Read-File (Join-Path $armorDir "TitanfistSet.cs")

$dK = Defense-Total $knuckle "Ironknuckle"; $dC = Defense-Total $chain "Ironchain"; $dT = Defense-Total $titan "Titanfist"
if (-not ($dK -lt $dC -and $dC -lt $dT)) { throw "Fighter armour defense must rise: Ironknuckle $dK < Ironchain $dC < Titanfist $dT." }
if ($dT -lt 66 -or $dT -gt 75) { throw "Titanfist should sit at Beetle tier (66-75 defense); found $dT." }

if ($knuckle -notmatch '"EterniaAdamantite"') { throw "Ironknuckle stays the first rung (Adamantite)." }
if ($chain -notmatch 'ItemID\.HallowedBar' -or $chain -notmatch 'ItemID\.SoulofMight' -or $chain -match '"EterniaAdamantite"' -or $chain -notmatch 'ItemRarityID\.Lime') {
    throw "Ironchain is the post-mechanical rung now: Hallowed Bars + Souls of Might, Lime -- not a second Adamantite set."
}
if ($titan -notmatch 'ItemID\.BeetleHusk' -or $titan -notmatch 'AddIngredient<NullsteelBar>' -or $titan -notmatch 'ItemRarityID\.Cyan' -or $titan -match 'LunarBar|Fragment') {
    throw "Titanfist is the post-Golem rung: Beetle Husks + Nullsteel, Cyan, nothing Lunar."
}

# Three identities.
if ($chain -notmatch 'AccHurtComboKeep = System\.Math\.Max\(fighter\.AccHurtComboKeep, 0\.75f\)' -or $chain -notmatch 'AccRemateRefundFraction \+= 0\.25f') {
    throw "Ironchain is 'the chain holds': three quarters survive a hit, the Remate refunds a quarter."
}
if ($titan -notmatch 'AccRemateDamageMult \*= 1\.5f' -or $titan -notmatch 'AccRemateRadiusBonus \+= 64f' -or $titan -notmatch 'AccBonusMaxCombo \+= 10' -or $titan -notmatch 'AccGateDurationMult \*= 1\.25f' -or $titan -notmatch 'AccGatePowerMult \*= 1\.25f') {
    throw "Titanfist is 'the finisher': gates last x1.25 (2026-09-17: the definitive set touches the prize) and burn x1.25 (2026-10-03, the gates' balance), the Gancho x1.5 and +64 px, on top of +10 cap."
}

# --- 3. The Combo accessory family -------------------------------------------------------

$breaker = Read-File (Join-Path $accDir "ChainBreaker.cs")
$rhythm  = Read-File (Join-Path $accDir "EndlessRhythm.cs")
$wraps   = Read-File (Join-Path $accDir "UnbrokenWraps.cs")
$coven   = Read-File (Join-Path $accDir "IronCovenant.cs")
$bulw    = Read-File (Join-Path $accDir "EternalBulwark.cs")
$family  = Read-File (Join-Path $repoRoot "Content\Items\ComboFamily.cs")
$crimson = Read-File (Join-Path $repoRoot "Content\Items\CrimsonTrailFamily.cs")

function Cap($src) { [int][regex]::Match($src, "AccBonusMaxCombo \+= (\d+);").Groups[1].Value }
function Win($src) { $m = [regex]::Match($src, "AccBonusComboDuration \+= (\d+);"); if ($m.Success) { [int]$m.Groups[1].Value } else { 0 } }

if ((Cap $wraps) -ne ((Cap $breaker) + (Cap $rhythm)) -or (Win $wraps) -ne ((Win $breaker) + (Win $rhythm))) {
    throw "Unbroken Wraps must give exactly the Chain Breaker's and the Endless Rhythm's cap and window together."
}
if ((Cap $coven) -ne ((Cap $wraps) + 5) -or (Win $coven) -ne ((Win $wraps) + 90)) {
    throw "Iron Covenant must add the Bulwark's Fighter share (+5 cap, +90 window) to the Wraps."
}
if ($coven -notmatch 'AccTrailGainMult \*= 1\.30f' -or $coven -notmatch 'guardian\.AccAuraDamage \+= 0\.20f' -or $coven -notmatch 'player\.statDefense \+= 12') {
    throw "Iron Covenant must keep the Bulwark's gifts to the other Warriors (it stays the capstone)."
}
if ($wraps -notmatch 'AddIngredient<ChainBreaker>\(1\)' -or $wraps -notmatch 'AddIngredient<EndlessRhythm>\(1\)' -or
    $coven -notmatch 'AddIngredient<UnbrokenWraps>\(1\)' -or $coven -notmatch 'AddIngredient<EternalBulwark>\(1\)' -or $coven -notmatch 'TileID\.LunarCraftingStation') {
    throw "The combined pieces are forged FROM their parts (Wraps at the Mythril Anvil, Covenant at the Ancient Manipulator)."
}

$absorbs = [regex]::Match($family, "private static bool Absorbs\(int whole, int part\)(.*?)\n        \}", 'Singleline').Groups[1].Value
foreach ($part in @("BrawlersWraps", "ChainBreaker", "EndlessRhythm")) {
    if ($absorbs -notmatch "ItemType<UnbrokenWraps>\(\)[\s\S]*?ItemType<$part>\(\)") { throw "Unbroken Wraps must absorb $part." }
}
foreach ($part in @("BrawlersWraps", "ChainBreaker", "EndlessRhythm", "UnbrokenWraps", "EternalBulwark", "SanguineCovenant")) {
    if ($absorbs -notmatch "ItemType<IronCovenant>\(\)[\s\S]*?ItemType<$part>\(\)") { throw "Iron Covenant must absorb $part (the two covenants share the Bulwark)." }
}
if ($crimson -notmatch 'ItemType<IronCovenant>\(\)') { throw "Sanguine Covenant must refuse the Iron Covenant too (both contain the Bulwark)." }
foreach ($member in @(@{ N = "BrawlersWraps"; S = (Read-File (Join-Path $accDir "BrawlersWraps.cs")) }, @{ N = "ChainBreaker"; S = $breaker },
    @{ N = "EndlessRhythm"; S = $rhythm }, @{ N = "UnbrokenWraps"; S = $wraps }, @{ N = "IronCovenant"; S = $coven })) {
    if ($member.S -notmatch 'ComboFamily\.CanEquipTogether\(equippedItem, incomingItem\)') { throw "$($member.N) must route CanAccessoryBeEquippedWith through ComboFamily." }
}
if ($bulw -notmatch 'CrimsonTrailFamily\.CanEquipTogether\(equippedItem, incomingItem\)\s*&&\s*ComboFamily\.CanEquipTogether\(equippedItem, incomingItem\)') {
    throw "The Eternal Bulwark belongs to both families and must AND the two checks."
}

# --- 4. The Combo branch: eleven real nodes, costs that never drop -----------------------

$nodes = @()
foreach ($m in [regex]::Matches($registry, 'new PassiveNode\(\s*"([^"]+)",\s*"[^"]*",\s*(\d+),\s*"Combo",\s*(\d+)', 'Singleline')) {
    $nodes += @{ Name = $m.Groups[1].Value; Cost = [int]$m.Groups[2].Value }
}
$expected = @("Combo Instinct", "Adrenaline Rush", "Limit Breaker", "Flow State", "Perfect Rhythm", "Rapid Blows", "Unbroken Chain", "Thousand Cuts",
    "Counterpunch", "Follow-Through", "Second Wind", "Sure Footing", "Open Stance", "Relentless", "Rope-a-Dope", "One-Two", "Inner Gate", "Bare-Knuckle", "Ring General")
if ($nodes.Count -ne $expected.Count) { throw "The Combo branch should have $($expected.Count) hand-authored nodes (no generated filler); found $($nodes.Count)." }
for ($i = 0; $i -lt $expected.Count; $i++) {
    if ($nodes[$i].Name -ne $expected[$i]) { throw "Combo node $($i + 1) should be '$($expected[$i])', found '$($nodes[$i].Name)'." }
    if ($i -gt 0 -and $nodes[$i].Cost -lt $nodes[$i - 1].Cost) { throw "Combo costs must never drop: '$($nodes[$i].Name)' ($($nodes[$i].Cost)) after '$($nodes[$i - 1].Name)' ($($nodes[$i - 1].Cost))." }
}
$tail = ($nodes[8..18] | ForEach-Object { $_.Cost }) -join " "
if ($tail -ne "4 4 5 5 5 6 6 6 6 7 7") { throw "The eleven nodes after Thousand Cuts should cost 4 4 5 5 5 6 6 6 6 7 7; found $tail." }

$reads = @{
    "Follow-Through" = @{ Src = $skill;   P = 'HasActivePassive\("Follow-Through"\)[\s\S]{0,60}radius \*= 1\.5f' }
    "Counterpunch"   = @{ Src = $fighter; P = 'HasActivePassive\("Counterpunch"\)\)\s*\{\s*gain \+= 3;' }
    "Open Stance"    = @{ Src = $skill;   P = 'AccGateDurationMult \* \(fighter\.HasActivePassive\("Open Stance"\) \? 1\.25f : 1f\)' }
    "Inner Gate"     = @{ Src = $skill;   P = 'AccGatePowerMult\s*\* \(Player\.GetModPlayer<FighterPlayer>\(\)\.HasActivePassive\("Inner Gate"\) \? 1\.25f : 1f\)' }
    "Follow-Through daze" = @{ Src = $skill; P = 'bool knockout =\s*Player\.GetModPlayer<FighterPlayer>\(\)\.HasActivePassive\("Follow-Through"\);' }
    "Second Wind"    = @{ Src = $skill;   P = 'HasActivePassive\("Second Wind"\)[\s\S]{0,120}statLifeMax2 \* 0\.01f \* System\.Math\.Min\(5, spent / 10\)' }
    "Sure Footing"   = @{ Src = $fighter; P = 'HasActivePassive\("Sure Footing"\)\)\s*\{\s*ComboDrainMult \*= 0\.7f;' }
    "Follow-Through projectile" = @{ Src = $remate; P = 'Projectile\.ai\[1\] > 0f && !target\.boss[\s\S]{0,140}BuffID\.Confused, 120' }
    "Relentless"     = @{ Src = $skill;   P = 'HasActivePassive\("Relentless"\) \? System\.Math\.Min\(10, spent\) : 0' }
    "Rope-a-Dope"    = @{ Src = $fighter; P = 'HasActivePassive\("Rope-a-Dope"\)\)\s*\{\s*Player\.endurance \+= 0\.08f;' }
    "One-Two"        = @{ Src = $fighter; P = 'HasActivePassive\("One-Two"\)[\s\S]{0,260}\+\+streakHits % 3 == 0' }
    "Bare-Knuckle"   = @{ Src = $fighter; P = 'pointBlank && HasActivePassive\("Bare-Knuckle"\)\)\s*\{\s*gain \+= 1;' }
    "Ring General"   = @{ Src = $skill;   P = 'HasActivePassive\("Ring General"\) \? Cooldown - 120 : Cooldown' }
}
foreach ($name in $reads.Keys) {
    if ($reads[$name].Src -notmatch $reads[$name].P) { throw "The '$name' node must be applied by code: $($reads[$name].P)" }
}
if ($punch -notmatch 'ComboGainForHit\(hit\.Crit, pointBlank, target\)') {
    throw "The punch projectile must feed One-Two (the target)."
}
if ($fighter -notmatch 'HasActivePassive\("Sure Footing"\) \? 60 : 0') { throw "Sure Footing also lengthens the window by a second." }
# 2026-09-17, after the Gates: Haymaker is gone (it rewarded holding the chain at its peak with
# the keystone's own trigger and number, against the gate loop), and Sure Footing's hit clause
# -- dead behind Thousand Cuts, which it requires -- is gone with it.
if ($fighter -match 'Haymaker' -or $punch -match 'PunchDamageBonus' -or $registry -match 'new PassiveNode\(\s*"Haymaker"') { throw "Haymaker was retired on 2026-09-17: no node, no read, no PunchDamageBonus." }
if ($fighter -match 'HasActivePassive\("Sure Footing"\)\)\s*\{\s*keep') { throw "Sure Footing no longer touches the hit clause (dead behind Thousand Cuts); it slows the drain." }
if ($registry -match 'new PassiveNode\(\s*"Knockout"') { throw "Knockout folded into Follow-Through on 2026-09-17 (the Gancho is the opening blow, not the prize)." }

# A retired node must not strand the saves that hold it: its name is dropped on load and its
# cost paid back (PassiveRegistry.RetiredPassives -> EterniaStatsPlayer.LoadData/OnEnterWorld).
$stats = Read-File (Join-Path $repoRoot "Content\Players\EterniaStatsPlayer.cs")
if ($registry -notmatch '\["Haymaker"\] = 5,' -or $registry -notmatch '\["Knockout"\] = 6,') { throw "RetiredPassives must list Haymaker (5) and Knockout (6) with the cost they had." }
if ($registry -notmatch 'public static int DropRetired\(List<string> unlocked, List<string> dropped\)') { throw "PassiveRegistry.DropRetired must remove retired names and return the refund." }
if ($stats -notmatch 'pendingPassiveRefund \+= PassiveRegistry\.DropRetired\(UnlockedPassives, dropped\);' -or $stats -notmatch 'public override void OnEnterWorld\(\)[\s\S]{0,200}passivePoints \+= pendingPassiveRefund;') { throw "EterniaStatsPlayer must drop retired passives on load and refund their cost in OnEnterWorld." }
foreach ($m in [regex]::Matches($registry, '\["([^"]+)"\] = \d+,')) {
    $retired = $m.Groups[1].Value
    if ($registry -match ('new PassiveNode\(\s*"' + [regex]::Escape($retired) + '"')) { throw "'$retired' is listed as retired but still exists as a node." }
}


# --- 5. Named, described, drawn ------------------------------------------------------------

foreach ($item in @("TitanfistHelm", "TitanfistChest", "TitanfistGreaves", "UnbrokenWraps", "IronCovenant")) {
    $block = [regex]::Match($hjson, "(?m)^\s*$item\s*:\s*\{([^}]*)\}").Groups[1].Value
    if ($block -notmatch "(?m)^\s*DisplayName\s*:\s*\S" -or $block -notmatch "(?m)^\s*Tooltip\s*:") { throw "$item needs a DisplayName and a Tooltip in en-US.hjson." }
}
foreach ($png in @("Armor\TitanfistHelm.png", "Armor\TitanfistHelm_Head.png", "Armor\TitanfistChest_Body.png", "Armor\TitanfistGreaves_Legs.png", "Accessories\UnbrokenWraps.png", "Accessories\IronCovenant.png")) {
    if (-not (Test-Path (Join-Path $repoRoot "Content\Items\$png"))) { throw "$png is missing; run the generators." }
}

Write-Host "Fighter pass source smoke test passed (Ironknuckle $dK < Ironchain $dC < Titanfist $dT; $($nodes.Count) Combo nodes, costs $(($nodes | ForEach-Object { $_.Cost }) -join ' '))."
