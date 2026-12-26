$ErrorActionPreference = "Stop"

# THE HOST FAMILY (D-052, Advanced Summoner step 4, 2026-12-06; the owner: "si a todo"): the
# Advanced Summoner's accessories are ONE family with two combined tiers, the mirror of the Reactor:
#
#   Commander's Sigil -+- Legion Standard --+
#                      +- Herald's Horn ----+- Warlord's Banner -+
#   Eternal Crown ------------------------------------------------+- Covenant of the Host
#
# The Sigil is the BAR (Command fills faster), the Standard the ECHO (it carries more of the hit),
# the Horn the ASCENSION (a second longer; the OverclockGovernor class, renamed in the game only, so
# saves keep it). A combined piece gives what its parts gave in ONE slot -- the Sigil counted once --
# plus its own gift (the banner: the key rests 2 s less; the covenant: the Ascension hits 10%
# harder), and refuses to be equipped next to anything it absorbs.
#
# What it replaced: four loose pieces -- the Standard and the Governor fed the OLD Overclock and
# the Legion bonus, and nothing combined them.

$repoRoot = Split-Path -Parent $PSScriptRoot
$accDir = Join-Path $repoRoot "Content\Items\Accessories"
function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    Get-Content -Raw $path
}

$family   = Read-File (Join-Path $repoRoot "Content\Items\HostFamily.cs")
$sigil    = Read-File (Join-Path $accDir "CommandersSigil.cs")
$standard = Read-File (Join-Path $accDir "LegionStandard.cs")
$horn     = Read-File (Join-Path $accDir "OverclockGovernor.cs")
$banner   = Read-File (Join-Path $accDir "WarlordsBanner.cs")
$crown    = Read-File (Join-Path $accDir "EternalCrown.cs")
$coven    = Read-File (Join-Path $accDir "HostCovenant.cs")
$player   = Read-File (Join-Path $repoRoot "Content\Players\AdvancedSummonerPlayer.cs")

# --- The parts, so the sums below stay sums ---------------------------------------------------------
$sigilShare = "host\.AccCommandRateMult \*= 1\.30f;\s*player\.GetDamage\(DamageClass\.Summon\) \+= 0\.05f;"
if ($sigil -notmatch ("// The sigil's own\s*" + $sigilShare)) { throw "Commander's Sigil: Command 30% faster, +5% summon damage." }
$standardOwn = "player\.maxMinions \+= 1;\s*host\.AccEchoShare \+= 0\.10f;"
$hornOwn     = "player\.maxMinions \+= 1;\s*host\.AccAscensionBonusTicks \+= 60;"
foreach ($half in @(@{ N = "LegionStandard"; S = $standard; Own = $standardOwn; K = "standard" }, @{ N = "Herald's Horn"; S = $horn; Own = $hornOwn; K = "horn" })) {
    if ($half.S -notmatch ("// The sigil's share\s*" + $sigilShare)) { throw "$($half.N) gives what the Commander's Sigil gave (it absorbs it)." }
    if ($half.S -notmatch ("// The $($half.K)'s own\s*" + $half.Own)) { throw "$($half.N) adds its scroll's or scarab's slot and its own turn of the Ascension." }
}
if ($horn -match "GetAttackSpeed") { throw "The Herald's Horn no longer gives whip speed: the sigil, a slot and a longer Ascension (D-052, section 5)." }
if ($standard -match "1\.40f") { throw "The Legion Standard carries the Sigil's 30%, not its old 40%." }

# --- The combined pieces give what their parts gave, in one slot, plus their own -------------------
if ($banner -notmatch ("// The sigil's share, once\s*" + $sigilShare) -or
    $banner -notmatch ("// The standard's share\s*" + $standardOwn) -or
    $banner -notmatch ("// The horn's share\s*" + $hornOwn) -or
    $banner -notmatch "// The banner's own\s*host\.AccRestCutTicks \+= AscensionRules\.BannerRestCutTicks;") {
    throw "The Warlord's Banner carries the Sigil once, the Standard and the Horn, and adds its own: the key rests 2 s less."
}
# The Crown's share (every Summoner's capstone), copied by the covenant.
$crownPins = @('tamer\.AccFerocityGainMult \*= 1\.30f;', 'tamer\.AccFrenzyDamage \+= 0\.12f;', 'tech\.AccScrapGainMult \*= 1\.30f;',
               'tech\.AccPlateBonus \+= 0\.10f;', '\.AccCommandRateMult \*= 1\.30f;', '\.AccEchoShare \+= 0\.05f;',
               'player\.GetDamage\(DamageClass\.Summon\) \+= 0\.14f;', 'player\.maxMinions \+= 2;')
foreach ($pin in $crownPins) {
    if ($crown -notmatch $pin) { throw "The Eternal Crown changed ('$pin'); the Covenant of the Host copies its share -- update both." }
    if ($coven -notmatch $pin) { throw "The Covenant of the Host must carry the Crown's '$pin'." }
}
$bannerShare = "// The banner's share[^\n]*\s*host\.AccCommandRateMult \*= 1\.30f;\s*player\.GetDamage\(DamageClass\.Summon\) \+= 0\.05f;\s*player\.maxMinions \+= 2;\s*host\.AccEchoShare \+= 0\.10f;\s*host\.AccAscensionBonusTicks \+= 60;\s*host\.AccRestCutTicks \+= AscensionRules\.BannerRestCutTicks;"
if ($coven -notmatch $bannerShare) { throw "The Covenant of the Host carries the Banner's whole share." }
if ($coven -notmatch "// The covenant's own\s*host\.AccAscensionDamage \+= 0\.10f;") { throw "The Covenant of the Host adds its own: the Ascension hits 10% harder." }

# --- Forged FROM their parts, at their tier -----------------------------------------------------------
if ($sigil -notmatch 'ItemID\.Shackle' -or $sigil -notmatch 'TileID\.Anvils') { throw "The Commander's Sigil is pre-hardmode (a Shackle at an anvil)." }
if ($standard -notmatch 'AddIngredient<CommandersSigil>\(1\)' -or $standard -notmatch 'ItemID\.SummonerEmblem' -or $standard -notmatch 'TileID\.MythrilAnvil') { throw "The Legion Standard is the Sigil with the Summoner Emblem, early in hardmode like its sisters' first relics (D-087: the Necromantic Scroll only drops after Plantera)." }
if ($horn -notmatch 'AddIngredient<CommandersSigil>\(1\)' -or $horn -notmatch 'ItemID\.HallowedBar' -or $horn -notmatch 'ItemID\.SoulofSight') { throw "The Herald's Horn is the Sigil with hallowed bars and souls of sight, after the mechanical bosses (D-087)." }
if ($banner -notmatch 'AddIngredient<LegionStandard>\(1\)' -or $banner -notmatch 'AddIngredient<OverclockGovernor>\(1\)' -or $banner -notmatch 'ItemID\.Ectoplasm') { throw "The Warlord's Banner is forged from the Standard and the Horn, after Plantera (Ectoplasm)." }
if ($coven -notmatch 'AddIngredient<WarlordsBanner>\(1\)' -or $coven -notmatch 'AddIngredient<EternalCrown>\(1\)' -or $coven -notmatch 'TileID\.LunarCraftingStation') { throw "The Covenant of the Host is forged from the Banner and the Eternal Crown at the Ancient Manipulator." }

# --- Absorption, both directions ------------------------------------------------------------------------
if ($family -notmatch '!Absorbs\(equipped\.type, incoming\.type\) && !Absorbs\(incoming\.type, equipped\.type\)') { throw "HostFamily checks absorption in both directions." }
$absorbs = [regex]::Match($family, "private static bool Absorbs\(int whole, int part\)(.*?)\n        \}", 'Singleline').Groups[1].Value
if ($absorbs -notmatch 'ItemType<LegionStandard>\(\) \|\| whole == ModContent\.ItemType<OverclockGovernor>\(\)\)\s*\{\s*return part == ModContent\.ItemType<CommandersSigil>\(\);') { throw "The Standard and the Horn must absorb the Sigil." }
foreach ($part in @("CommandersSigil", "LegionStandard", "OverclockGovernor")) {
    if ($absorbs -notmatch "whole == ModContent\.ItemType<WarlordsBanner>\(\)\)\s*\{[^}]*?ItemType<$part>\(\)") { throw "The Warlord's Banner must absorb $part." }
}
foreach ($part in @("CommandersSigil", "LegionStandard", "OverclockGovernor", "WarlordsBanner", "EternalCrown")) {
    if ($absorbs -notmatch "whole == ModContent\.ItemType<HostCovenant>\(\)\)\s*\{[^}]*?ItemType<$part>\(\)") { throw "The Covenant of the Host must refuse $part." }
}
foreach ($member in @(@{ N = "CommandersSigil"; S = $sigil }, @{ N = "LegionStandard"; S = $standard }, @{ N = "OverclockGovernor"; S = $horn }, @{ N = "WarlordsBanner"; S = $banner }, @{ N = "EternalCrown"; S = $crown }, @{ N = "HostCovenant"; S = $coven })) {
    if ($member.S -notmatch 'HostFamily\.CanEquipTogether\(equippedItem, incomingItem\)') { throw "$($member.N) must route CanAccessoryBeEquippedWith through HostFamily." }
}

# --- The player reads every hook the family pulls ---------------------------------------------------
foreach ($pin in @('AscensionRules\.FillPerTick\(Player\.slotsMinions, Player\.maxMinions, true, OnMarked, rate, markedMult\)', 'float rate = AccCommandRateMult \* rateMult;',
                   'AscensionRules\.EchoBaseExtra\(deepEcho\) \+ AccEchoShare', '\+ AccAscensionBonusTicks',
                   'AscensionRules\.RestFor\(MechanicTier\.Current\(\), shortVigil, AccRestCutTicks\)', 'AscensionRules\.AscensionBonusFor\(MechanicTier\.Current\(\), exaltation\) \+ AccAscensionDamage')) {
    if ($player -notmatch $pin) { throw "AdvancedSummonerPlayer must read every hook the family pulls ('$pin')." }
}

# --- Their own sprites, from the generator -------------------------------------------------------------
foreach ($name in @("CommandersSigil", "LegionStandard", "OverclockGovernor", "WarlordsBanner", "EternalCrown", "HostCovenant")) {
    if (-not (Test-Path (Join-Path $accDir "$name.png"))) { throw "$name.png is missing; run tools\gen_items.ps1." }
}
$gen = Read-File (Join-Path $repoRoot "tools\gen_items.ps1")
foreach ($rule in @(@{ N = "OverclockGovernor"; K = "horn"; Before = "Governor" }, @{ N = "WarlordsBanner"; K = "warbanner"; Before = "Standard" }, @{ N = "HostCovenant"; K = "hostseal"; Before = "Covenant" })) {
    $line = "elseif (`$n -match '$($rule.N)') { `$k='$($rule.K)' }"
    if ($gen -notmatch [regex]::Escape($line)) { throw "tools\gen_items.ps1 must draw $($rule.N) as its own shape ($($rule.K))." }
    if ($gen -notmatch "    '$($rule.K)' \{") { throw "tools\gen_items.ps1 has no '$($rule.K)' shape." }
}
if ($gen.IndexOf("elseif (`$n -match 'OverclockGovernor')") -gt $gen.IndexOf("Damper|Governor|")) { throw "The Herald's Horn's rule must come before the generic gadget rule (Governor)." }
if ($gen.IndexOf("elseif (`$n -match 'HostCovenant')") -gt $gen.IndexOf("elseif (`$n -match 'Covenant')")) { throw "The Covenant of the Host's rule must come before the generic Covenant rule." }

# --- The texts say what the code does, and nothing of the Overclock or the Legion bonus ------------------
$hjson = Read-File (Join-Path $repoRoot "en-US.hjson")
foreach ($name in @("CommandersSigil", "LegionStandard", "OverclockGovernor", "WarlordsBanner", "EternalCrown", "HostCovenant")) {
    if ($hjson -notmatch "$name\s*:\s*\{" -and $hjson -notmatch "$name\.DisplayName") { throw "en-US.hjson has no entry for $name." }
}
foreach ($old in @("Overclock comes around sooner", "A full roster is worth far more", "Overclock -- the window", "Overclock Governor")) {
    if ($hjson -match [regex]::Escape($old)) { throw "A host text still promises the old Overclock or Legion: '$old'." }
}
foreach ($new in @("Herald's Horn", "Warlord's Banner", "Covenant of the Host")) {
    if ($hjson -notmatch [regex]::Escape("DisplayName: $new")) { throw "The family's names: '$new' is missing." }
}

Write-Host "Host family source smoke test passed."
