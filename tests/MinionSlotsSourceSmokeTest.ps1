$ErrorActionPreference = "Stop"

# HOW MANY MINION SLOTS A SUMMONER CAN PUT TOGETHER (D-087, 2026-12-26; the owner: "balancea los espacios de
# minions"). What a creature hits for a slot was measured long ago (SummonDps, BeastDps, TechDps: 0.85x to 1x
# vanilla); how many slots add up was not. The three simulations weighed the subclasses with 7 / 9 / 10 / 13 / 15,
# and the game let you wear 10 / 11 / 14 / 15 / 18: twice a vanilla Summoner's. This test adds up, from the code,
# the most slots each subclass can wear at each stage, without potions, and holds them to the table below.
#
# Vanilla's own best, read from Terraria 1.4.4.9's code (Player.UpdateEquip, UpdateArmorSets, ApplyEquipFunctional):
#   before the Wall   1 + Bee 2 + Pygmy Necklace                                   =  4
#   early hardmode    1 + Spider 3 + Necklace                                      =  5
#   after the mechs   1 + Hallowed 3 + Necklace                                    =  5
#   after Plantera    1 + Tiki or Spooky 4 + Necklace, Necromantic Scroll, Scarab  =  8
#   after Golem       the same                                                     =  8
#   after Moon Lord   1 + Stardust 5 + the three                                   =  9
# (The Summoning Potion and the Bewitching Table give one more each, to everyone.)

$repoRoot = Split-Path -Parent $PSScriptRoot
function Read-Code([string]$path) { Get-Content (Join-Path $repoRoot $path) -Raw }
function Slots([string]$code) { $n = 0; foreach ($m in [regex]::Matches($code, 'maxMinions \+= (\d+);')) { $n += [int]$m.Groups[1].Value }; $n }
function Set-Slots([string]$name) { Slots (Read-Code "Content\Items\Armor\${name}Set.cs") }
function Relic([string]$name) { Slots (Read-Code "Content\Items\Accessories\$name.cs") }

# --- what the class and its subclasses give -------------------------------------------------------------------
$class = Slots (Read-Code "Content\Players\BaseClassPlayer.cs")
$effects = Read-Code "Content\Players\SubclassEffectsPlayer.cs"
function Promotion([string]$subclass) {
    $block = [regex]::Match($effects, "IsActiveSubclass\(SoulId\.Summoner, `"$subclass`"\)\)([\s\S]+?)\n            \}").Groups[1].Value
    if ($block -match 'maxMinions \+= AscensionRules\.PromotionSlots;') { return [int][regex]::Match((Read-Code "Content\Progression\AscensionRules.cs"), 'PromotionSlots = (\d+);').Groups[1].Value }
    Slots $block
}

$sisters = [ordered]@{
    "Advanced Summoner" = @{ Sets = @("Herald", "LegionRegalia", "Ascendant"); First = @("LegionStandard"); Both = @("LegionStandard", "OverclockGovernor"); Whole = "WarlordsBanner"; Covenant = "HostCovenant"; Player = "AdvancedSummonerPlayer" }
    "Beast Tamer"       = @{ Sets = @("Wildstalker", "Alphahide", "Primeval"); First = @("BeastlordsCollar", "PrimalTotem"); Both = @("BeastlordsCollar", "PrimalTotem"); Whole = "WildheartMantle"; Covenant = "WildCovenant"; Player = "BeastTamerPlayer" }
    "Tech Summoner"     = @{ Sets = @("Salvager", "Exoframe", "Dreadnought"); First = @("FusionCapacitor", "ReactivePlating"); Both = @("FusionCapacitor", "ReactivePlating"); Whole = "AssemblyCore"; Covenant = "MachineCovenant"; Player = "TechSummonerPlayer" }
}
$starter = Set-Slots "Packmaster"
$soul = Relic "SoulOfThePack"
$necklace = 1; $scroll = 1; $scarab = 1

# --- the rule that keeps them apart ---------------------------------------------------------------------------
$rule = Read-Code "Content\Globals\MinionSlotGlobalItem.cs"
foreach ($counted in @('ItemID\.NecromanticScroll', 'ItemID\.PapyrusScarab', 'SoulOfThePack')) { if ($rule -notmatch $counted) { throw "A relic with slots is not worn with ${counted}: MinionSlotGlobalItem should name it." } }
if ($rule -match 'item\.type == ItemID\.PygmyNecklace') { throw "The Pygmy Necklace IS worn with the relics: the simulations counted it." }
$text = Read-Code "en-US.hjson"
$relics = @("EternalCrown") + @($sisters.Values | ForEach-Object { $_.Both; $_.Whole; $_.Covenant })
foreach ($relic in $relics) {
    if ((Relic $relic) -le 0) { throw "$relic is listed as a relic with slots and gives none." }
    if ($rule -notmatch "\b$relic\b") { throw "MinionSlotGlobalItem forgets $relic." }
    if ($text -notmatch "(?m)^\s+${relic}: \{[\s\S]{0,700}?Will not be worn with the Soul of the Pack, the Necromantic Scroll or the Papyrus Scarab") { throw "$relic should say what it will not be worn with." }
}
# Every other accessory with slots would add itself on top.
foreach ($file in Get-ChildItem (Join-Path $repoRoot "Content\Items\Accessories") -Filter *.cs) {
    if ((Slots (Get-Content $file.FullName -Raw)) -gt 0 -and $relics -notcontains $file.BaseName -and $file.BaseName -ne "SoulOfThePack") { throw "$($file.BaseName) gives minion slots: add it to MinionSlotGlobalItem and to this test." }
}

# --- the sum, stage by stage ----------------------------------------------------------------------------------
$stages = @("before the Wall", "early hardmode", "after the mechs", "after Plantera", "after Golem", "after Moon Lord")
$most = @(6, 8, 9, 11, 13, 15)
$vanilla = @(4, 5, 5, 8, 8, 9)
$ladders = @{}
foreach ($name in $sisters.Keys) {
    $s = $sisters[$name]
    if ((Read-Code "Content\Players\$($s.Player).cs") -notmatch 'maxMinions \+= branchSlots;') { throw "$name gets its branch's slots from branchSlots." }
    $promotion = Promotion $name
    if ($promotion -lt $class) { throw "Becoming a $name costs a minion slot (the base Summoner has $class, the subclass $promotion)." }
    $sets = @($s.Sets | ForEach-Object { Set-Slots $_ })
    # A set kept from before must never beat the new one.
    $armour = @($starter, [Math]::Max($starter, $sets[0]), [Math]::Max($starter, $sets[1]), [Math]::Max($starter, $sets[1]), [Math]::Max($starter, $sets[2]), [Math]::Max($starter, $sets[2]))
    $branch = @(0, 1, 2, 3, 3, 4)
    $first = 0; $s.First | ForEach-Object { $first += Relic $_ }
    $both = 0; $s.Both | ForEach-Object { $both += Relic $_ }
    $worn = @(0, $first, $both, (Relic $s.Whole), (Relic $s.Whole), (Relic $s.Covenant))
    $loose = @($soul, $soul, $soul, ($soul + $scroll + $scarab), ($soul + $scroll + $scarab), ($soul + $scroll + $scarab))
    $ladder = @()
    for ($i = 0; $i -lt 6; $i++) { $ladder += 1 + $(if ($i -eq 0) { $class } else { $promotion }) + $branch[$i] + $armour[$i] + $necklace + [Math]::Max($worn[$i], $loose[$i]) }
    for ($i = 0; $i -lt 6; $i++) {
        if ($ladder[$i] -gt $most[$i]) { throw "$name can put together $($ladder[$i]) minion slots $($stages[$i]): the balance was measured with $($most[$i]) (vanilla: $($vanilla[$i]))." }
        if ($i -gt 0 -and $ladder[$i] -lt $ladder[$i - 1]) { throw "$name loses minion slots $($stages[$i]): $($ladder -join ' / ')." }
    }
    if ($sets[0] -lt $starter -or $sets[1] -lt $sets[0] -or $sets[2] -lt $sets[1]) { throw "$name's armour ladder loses slots on the way up: $starter, $($sets -join ', ')." }
    $ladders[$name] = $ladder
}
for ($i = 2; $i -lt 6; $i++) { if (@($ladders.Values | ForEach-Object { $_[$i] } | Sort-Object -Unique).Count -ne 1) { throw "The three Summoners were weighed with the same slots, and $($stages[$i]) they differ." } }

Write-Host "Minion slots source smoke test passed ($(@($ladders.Keys | ForEach-Object { "${_}: $($ladders[$_] -join '/')" }) -join '; '); vanilla $($vanilla -join '/'))."
