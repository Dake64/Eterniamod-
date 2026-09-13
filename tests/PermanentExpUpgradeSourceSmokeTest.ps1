$ErrorActionPreference = "Stop"

# The Prototype Learning Module: Prototype-01's permanent, ONCE-per-character +5% EXP upgrade
# (owner, 2026-09-13: "un item consumible que te haga ganar un 5% mas de exp y solo se pueda
# consumir una vez"). This pins the three things that make it work: the item is gated and
# owner-safe, the character remembers it across saves, and the bonus is applied where EXP is
# actually received.

$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    return Get-Content -Raw $path
}

$item  = Read-File (Join-Path $repoRoot "Content\Items\Consumables\PrototypeLearningModule.cs")
$level = Read-File (Join-Path $repoRoot "Content\Players\EterniaLevelPlayer.cs")
$boss  = Read-File (Join-Path $repoRoot "Content\NPCs\Bosses\Prototype01.cs")
$hjson = Read-File (Join-Path $repoRoot "en-US.hjson")

# --- 1. The item: a consumable held up like a Life Crystal, usable ONCE ------------------

if ($item -notmatch 'public const int ExpBonusPercent = 5;') {
    throw "The module should grant exactly +5% EXP (ExpBonusPercent = 5)."
}
if ($item -notmatch 'Item\.consumable = true;' -or $item -notmatch 'ItemUseStyleID\.HoldUp') {
    throw "The module is a consumable held up over the head, like every permanent upgrade."
}
if ($item -notmatch 'CanUseItem\(Player player\) =>\s*!player\.GetModPlayer<EterniaLevelPlayer>\(\)\.HasPermanentUpgrade\(UpgradeKey\)') {
    throw "A second copy must be unusable: CanUseItem has to check HasPermanentUpgrade."
}
if ($item -notmatch 'TryTakePermanentUpgrade\(UpgradeKey, ExpBonusPercent\)') {
    throw "UseItem should record the upgrade through TryTakePermanentUpgrade (which refuses a repeat)."
}
if ($item -notmatch 'if \(player\.whoAmI != Main\.myPlayer\)') {
    throw "Only the owning client may write the character's ledger (UseItem runs on every client)."
}
if ($item -notmatch '"Already absorbed: one per character"') {
    throw "An absorbed module should say so in its tooltip, so a second copy is not a mystery."
}

# --- 2. The character remembers ---------------------------------------------------------

if ($level -notmatch 'tag\["permanentUpgrades"\] = permanentUpgrades\.ToList\(\);' -or
    $level -notmatch 'tag\["permanentExpBonus"\] = PermanentExpBonusPercent;') {
    throw "EterniaLevelPlayer must save the upgrade keys AND the bonus they add up to."
}
if ($level -notmatch 'tag\.GetList<string>\("permanentUpgrades"\)' -or
    $level -notmatch 'tag\.GetInt\("permanentExpBonus"\)') {
    throw "EterniaLevelPlayer must load the upgrade keys and the bonus back."
}
if ($level -notmatch 'if \(!permanentUpgrades\.Add\(key\)\)\s*\{\s*return false;') {
    throw "TryTakePermanentUpgrade must refuse a key already taken -- that is what makes it once per character."
}

# --- 3. The bonus is applied where EXP is RECEIVED, before it is banked ------------------

$add = [regex]::Match($level, "public bool AddExperience\(int amount\)(.*?)\n        \}", 'Singleline').Groups[1].Value
if ([string]::IsNullOrEmpty($add)) { throw "Could not find AddExperience." }

$scaleAt = $add.IndexOf("amount * (1f + PermanentExpBonusPercent / 100f)")
$bankAt = $add.IndexOf("currentExp += amount;")
if ($scaleAt -lt 0 -or $bankAt -lt 0 -or $scaleAt -gt $bankAt) {
    throw "AddExperience must multiply the incoming amount by the permanent bonus BEFORE banking it."
}

# --- 4. Prototype-01 drops it, every kill ---------------------------------------------

if ($boss -notmatch 'ItemDropRule\.Common\(ModContent\.ItemType<PrototypeLearningModule>\(\)\)') {
    throw "Prototype-01 should drop the Prototype Learning Module on every kill."
}

# --- 5. It has a name, a tooltip and 2x2 art ------------------------------------------

$block = [regex]::Match($hjson, "(?m)^\s*PrototypeLearningModule\s*:\s*\{([^}]*)\}").Groups[1].Value
if ($block -notmatch "(?m)^\s*DisplayName\s*:\s*\S" -or $block -notmatch "(?m)^\s*Tooltip\s*:") {
    throw "PrototypeLearningModule needs a DisplayName and a Tooltip in en-US.hjson."
}
if ($block -notmatch "5% more experience" -or $block -notmatch "One per character") {
    throw "The tooltip should state the +5% experience and that it is one per character."
}

$png = Join-Path $repoRoot "Content\Items\Consumables\PrototypeLearningModule.png"
if (-not (Test-Path $png)) { throw "PrototypeLearningModule.png is missing; run tools\gen_items.ps1." }

Write-Host "Permanent EXP upgrade source smoke test passed."
