$ErrorActionPreference = "Stop"

# THE TECH BRANCH, written to the keystone (2026-12-10, the Tech Summoner pass, step 5 of D-054;
# docs/tech-summoner-assemble.md, section 9). It was eight nodes about the old Power Core and the
# drones (two of them a minion slot for any Summoner, three a crit summons never land), eleven
# generated path nodes and COMBAT PROTOCOL (a flat +30% summon crit / -12% summon attack speed).
# Now: nineteen nodes, each a plain Summoner bonus AND one turn of the scrap, the plates, the suit,
# its weapon or its turrets for the Tech Summoner (its four minion slots among them), and ENDLESS
# ASSEMBLY at the top. This test checks that every card does what it says, that the numbers it
# quotes are the rules', that a save holding the old nodes gets its points back, and that nothing
# hands the Tech Summoner the summon crit summons never land.

$repoRoot = Split-Path -Parent $PSScriptRoot
$c = Join-Path $repoRoot "Content"
function Read-Src($rel) {
    $path = Join-Path $c $rel
    if (!(Test-Path $path)) { throw "Missing Content\$rel." }
    Get-Content -Raw $path
}
function Need($text, $pattern, $why) { if ($text -notmatch $pattern) { throw $why } }

$registry = Read-Src "Passives\PassiveRegistry.cs"
$stats = Read-Src "Players\EterniaStatsPlayer.cs"
$player = Read-Src "Players\TechSummonerPlayer.cs"
$keystones = Read-Src "Players\KeystonePlayer.cs"
$milestones = Read-Src "Players\MilestonePlayer.cs"
$soulUI = Read-Src "UI\SoulUI.cs"
$rules = Read-Src "Tech\AssembleRules.cs"
$weapon = Read-Src "Tech\SuitWeapon.cs"
$scrap = Read-Src "Tech\ScrapSystem.cs"
$drone = Read-Src "Projectiles\Summoner\DroneMinion.cs"

# --- Nineteen nodes, one chain, the costs of the other written branches -------------------------
$tech = [regex]::Matches($registry, 'new PassiveNode\(\s*"([^"]+)",\s*"((?:[^"\\]|\\.)*)",\s*(\d+),\s*"Tech",\s*\d+,\s*"([^"]*)"')
$names = @($tech | ForEach-Object { $_.Groups[1].Value })
$costs = @($tech | ForEach-Object { [int]$_.Groups[3].Value })
$expected = @("Salvage Protocol", "Targeting Uplink", "Spare Chassis", "Reinforced Plating", "Calibrated Arms", "Extended Frame",
    "Field Repairs", "Hangar Bay", "Quick Release", "Turret Servos", "Rapid Cycling", "Reactive Armor", "Assembly Line",
    "Self-Repair", "Full Load", "Steady Arms", "Scrap Furnace", "Grand Hangar", "Final Plate")
if (($names -join ",") -ne ($expected -join ",")) { throw "The Tech branch should be ASSEMBLE's nineteen nodes, in order (found: $($names -join ', '))." }
if (($costs -join ",") -ne "1,1,2,2,3,3,3,4,4,4,5,5,5,6,6,6,7,7,7") { throw "The Tech branch's costs climb like the Beast and Fusion branches'." }
for ($i = 0; $i -lt $tech.Count; $i++) {
    $want = if ($i -eq 0) { "" } else { $names[$i - 1] }
    if ($tech[$i].Groups[4].Value -ne $want) { throw "'$($names[$i])' should need '$want' (one chain to the keystone)." }
    if ($tech[$i].Groups[2].Value -notmatch ' - Tech Summoner: ') { throw "'$($names[$i])' must say its plain bonus AND what it does for the Tech Summoner." }
}

# The four slots sit at nodes 3, 8, 13 and 18, and they are the Tech Summoner's only (D-052, D-053).
foreach ($i in 2, 7, 12, 17) {
    if ($tech[$i].Groups[2].Value -notmatch ' - Tech Summoner: \+1 minion slot$') { throw "Node $($i + 1) ('$($names[$i])') gives the Tech Summoner its slot." }
}
if (([regex]::Matches(($tech | ForEach-Object { $_.Groups[2].Value }) -join "|", 'minion slot')).Count -ne 4) { throw "Exactly four Tech nodes give a minion slot." }

# --- The plain Summoner bonus: what the card says before the dash, EterniaStatsPlayer gives -------
$plain = @{
    '^\+(\d+)% summon damage'              = 'Player\.GetDamage\(DamageClass\.Summon\) \+= 0\.0{0}f;'
    '^\+(\d+)% whip speed'                 = 'Player\.GetAttackSpeed\(DamageClass\.Summon\) \+= 0\.0{0}f;'
    '^\+(\d+)% whip range'                 = 'Player\.whipRangeMultiplier \+= 0\.{0}f;'
    '^\+(\d+)% summon knockback'           = 'Player\.GetKnockback\(DamageClass\.Summon\) \+= 0\.{0}f;'
    '^\+(\d+) sentry slot'                 = 'Player\.maxTurrets \+= {0};'
    '^\+(\d+) defense'                     = 'Player\.statDefense \+= {0};'
    '^\+(\d+) max life'                    = 'Player\.statLifeMax2 \+= {0};'
    '^\+(\d+) summon armor penetration'    = 'Player\.GetArmorPenetration\(DamageClass\.Summon\) \+= {0};'
}
foreach ($m in $tech) {
    $node = $m.Groups[1].Value
    $card = $m.Groups[2].Value
    $block = [regex]::Match($stats, 'HasActivePassive\(soulPlayer\.ActiveSoul, "' + [regex]::Escape($node) + '"\)\)\s*\{([^}]*)\}').Groups[1].Value
    if ($block -eq "") { throw "EterniaStatsPlayer should give '$node' its plain Summoner bonus." }
    $found = $false
    foreach ($k in $plain.Keys) {
        $pm = [regex]::Match($card, $k)
        if (!$pm.Success) { continue }
        $n = $pm.Groups[1].Value
        $pattern = $plain[$k] -f $n
        if ($k -match 'damage|whip speed' -and $n.Length -gt 1) { $pattern = $plain[$k].Replace('0\.0{0}', '0\.' + $n) }
        if ($block -notmatch $pattern) { throw "'$node' promises '$($pm.Value)' but EterniaStatsPlayer gives: $($block.Trim())" }
        $found = $true
    }
    if (!$found) { throw "'$node''s card opens with a plain bonus this test does not know: '$card'." }
    if ($block -match 'maxMinions') { throw "'$node' must not give every Summoner a minion slot (the slots are the Tech Summoner's)." }
    if ($block -match 'GetCritChance') { throw "'$node' must not give summon crit: summons never land a crit." }
}

# --- Each card's Tech Summoner turn, and the code that does it ------------------------------------
Need $player 'private void ApplyBranch\(\)\s*\{\s*bool on = IsActiveTechSummoner\(\);' "The nodes turn the suit only for the Tech Summoner."
Need $player 'public override void PostUpdateEquips\(\)\s*\{\s*ApplyBranch\(\);' "The branch is read every frame (PostUpdateEquips -> ApplyBranch)."

$cards = @(
    @{ Node = "Salvage Protocol"; Card = 'each piece of scrap fills the bar 25% more'
       Code = @(@($player, 'salvageProtocol = on && HasTech\("Salvage Protocol"\)'), @($player, 'salvageProtocol \? 1f \+ AssembleRules\.SalvageScrapBonus : 1f')) },
    @{ Node = "Targeting Uplink"; Card = 'your drones find targets 40% farther out, and scrap flies to you from twice as far'
       Code = @(@($player, 'targetingUplink = on && HasTech\("Targeting Uplink"\)'), @($drone, 'Range \* AssembleRules\.UplinkRangeMult'),
                @($player, 'targetingUplink \? AssembleRules\.UplinkMagnetMult : 1f'), @($scrap, 'AssembleRules\.MagnetRange \* tech\.MagnetMult')) },
    @{ Node = "Spare Chassis"; Card = '+1 minion slot'
       Code = @(@($player, 'HasTech\("Spare Chassis"\) \? 1 : 0'), @($player, 'Player\.maxMinions \+= branchSlots;')) },
    @{ Node = "Reinforced Plating"; Card = "the suit's plates are 15% thicker"
       Code = @(@($player, 'reinforcedPlating = on && HasTech\("Reinforced Plating"\)'), @($player, 'reinforcedPlating \? AssembleRules\.ReinforcedPlates : 0f'),
                @($player, 'AssembleRules\.Plates\(SlotsOf\(drones\), Player\.statLifeMax2, WornPlateMult\(\)\)')) },
    @{ Node = "Calibrated Arms"; Card = "the suit's weapon hits 10% harder"
       Code = @(@($player, 'calibratedArms = on && HasTech\("Calibrated Arms"\)'), @($player, 'calibratedArms \? AssembleRules\.CalibratedDamage : 0f'),
                @($weapon, 'tech\.SuitDamageMult \* AssembleRules\.ShotSeconds\(kind\)')) },
    @{ Node = "Extended Frame"; Card = 'the suit holds 2 seconds longer'
       Code = @(@($player, 'extendedFrame = on && HasTech\("Extended Frame"\)'), @($player, 'extendedFrame \? AssembleRules\.ExtendedFrameTicks : 0')) },
    @{ Node = "Field Repairs"; Card = 'when the plates break, your drones reboot in 3 seconds, not 5'
       Code = @(@($player, 'fieldRepairs = on && HasTech\("Field Repairs"\)'), @($player, 'fieldRepairs \? AssembleRules\.FieldRepairRebootTicks : AssembleRules\.RebootTicks'),
                @($player, 'drone\.EndDock\(reboot\);')) },
    @{ Node = "Hangar Bay"; Card = '+1 minion slot'
       Code = @(,@($player, 'HasTech\("Hangar Bay"\) \? 1 : 0')) },
    @{ Node = "Quick Release"; Card = 'the key rests 3 seconds less after the suit'
       Code = @(@($player, 'quickRelease = on && HasTech\("Quick Release"\)'), @($player, 'quickRelease \? AssembleRules\.QuickReleaseTicks : 0')) },
    @{ Node = "Turret Servos"; Card = 'your turrets fire 25% faster (from Plantera)'
       Code = @(@($player, 'turretServos = on && HasTech\("Turret Servos"\)'), @($weapon, 'tech\.TurretServos \? AssembleRules\.TurretServosCadence : 1f')) },
    @{ Node = "Rapid Cycling"; Card = "your drones fire 15% faster, and the suit's weapon carries it"
       Code = @(@($player, 'rapidCycling = on && HasTech\("Rapid Cycling"\)'), @($drone, '\? \(int\)\(ShotCooldown \* AssembleRules\.RapidCyclingCadence\)'),
                @($drone, 'Projectile\.damage \* 60f / Math\.Max\(1, EffectiveCooldown\(player\)\)')) },
    @{ Node = "Reactive Armor"; Card = "the plates' answer to a blow hits 50% harder"
       Code = @(@($player, 'reactiveArmor = on && HasTech\("Reactive Armor"\)'), @($player, 'reactiveArmor \? AssembleRules\.ReactiveRetortMult : 1f'),
                @($weapon, 'ShotDamage\(player, tech, SuitKind\.Tesla\) \* AssembleRules\.RetortShare \* tech\.RetortMult'),
                @($weapon, 'ShotDamage\(player, tech, SuitKind\.Plasma\) \* AssembleRules\.RetortShare \* tech\.RetortMult'),
                @($weapon, 'ShotDamage\(player, tech, SuitKind\.Missile\) \* AssembleRules\.RetortShare \* tech\.RetortMult')) },
    @{ Node = "Assembly Line"; Card = '+1 minion slot'
       Code = @(,@($player, 'HasTech\("Assembly Line"\) \? 1 : 0')) },
    @{ Node = "Self-Repair"; Card = 'the plates mend 1% of their strength every second'
       Code = @(@($player, 'selfRepair = on && HasTech\("Self-Repair"\)'), @($player, 'if \(selfRepair && SuitTimer % 60 == 0 && Plates < MaxPlates\)'),
                @($player, 'MaxPlates \* AssembleRules\.SelfRepairPerSecond')) },
    @{ Node = "Full Load"; Card = 'ASSEMBLE leaves a fifth of the scrap in the bar'
       Code = @(@($player, 'fullLoad = on && HasTech\("Full Load"\)'), @($player, 'Scrap = fullLoad \? MaxScrap \* AssembleRules\.FullLoadScrap : 0f;')) },
    @{ Node = "Steady Arms"; Card = "while the plates hold over half, the suit's weapon hits 15% harder"
       Code = @(@($player, 'steadyArms = on && HasTech\("Steady Arms"\)'), @($player, 'steadyArms && Plates \* 2 > MaxPlates \? AssembleRules\.SteadyArmsDamage : 0f')) },
    @{ Node = "Scrap Furnace"; Card = "every foe the suit's weapon kills holds the suit 1 second longer (6 more at most)"
       Code = @(@($player, 'scrapFurnace = on && HasTech\("Scrap Furnace"\)'), @($player, 'furnaceTicks < AssembleRules\.FurnaceMaxTicks'),
                @($player, 'SuitTimer \+= AssembleRules\.FurnaceTicks;'), @($player, 'drone\.ExtendDock\(AssembleRules\.FurnaceTicks\);'),
                @($drone, 'public void ExtendDock\(int ticks\)')) },
    @{ Node = "Grand Hangar"; Card = '+1 minion slot'
       Code = @(,@($player, 'HasTech\("Grand Hangar"\) \? 1 : 0')) },
    @{ Node = "Final Plate"; Card = 'once each suit, the blow that would break the plates leaves them at 1'
       Code = @(@($player, 'finalPlate = on && HasTech\("Final Plate"\)'), @($player, 'if \(finalPlate && !finalPlateUsed\)'),
                @($player, 'finalPlateUsed = true;\s*Plates = 1;'), @($player, 'finalPlateUsed = false;')) })
foreach ($pair in $cards) {
    if ($registry -notmatch [regex]::Escape(" - Tech Summoner: " + $pair.Card + '"')) { throw "'$($pair.Node)' no longer promises '$($pair.Card)' on its card." }
    foreach ($code in $pair.Code) {
        if ($code[0] -notmatch $code[1]) { throw "'$($pair.Node)' promises '$($pair.Card)' but the code does not do it ($($code[1]) missing)." }
    }
}
if ($cards.Count -ne $expected.Count) { throw "Every Tech node needs its card checked here." }

# --- The numbers the cards quote ------------------------------------------------------------------
function Const-Value($text, $name) {
    $m = [regex]::Match($text, "public const (?:float|int) $name = ([^;]+);")
    if (!$m.Success) { return $null }
    $expr = $m.Groups[1].Value.Trim().TrimEnd('f')
    $mul = [regex]::Match($expr, '^(\d+) \* (\d+)$')
    if ($mul.Success) { return [double]$mul.Groups[1].Value * [double]$mul.Groups[2].Value }
    return [double]$expr
}
$promised = @{ SalvageScrapBonus = 0.25; UplinkRangeMult = 1.4; UplinkMagnetMult = 2; BranchSlot = 1; ReinforcedPlates = 0.15
               CalibratedDamage = 0.10; ExtendedFrameTicks = 120; FieldRepairRebootTicks = 180; RebootTicks = 300; QuickReleaseTicks = 180
               TurretServosCadence = 0.8; RapidCyclingCadence = 0.87; ReactiveRetortMult = 1.5; SelfRepairPerSecond = 0.01
               FullLoadScrap = 0.2; SteadyArmsDamage = 0.15; FurnaceTicks = 60; FurnaceMaxTicks = 360; EndlessAssemblyChains = 1 }
foreach ($k in $promised.Keys) {
    $v = Const-Value $rules $k
    if ($null -eq $v -or [math]::Abs($v - $promised[$k]) -gt 0.0001) { throw "AssembleRules.$k must stay $($promised[$k]): a card promises it." }
}

# --- ENDLESS ASSEMBLY: the summit is the suit's, not a flat trade ---------------------------------
Need $registry '"Tech" => "Endless Assembly",' "The Tech keystone is ENDLESS ASSEMBLY (COMBAT PROTOCOL was a flat trade in a crit summons never land)."
if ($registry -notmatch [regex]::Escape('"Tech" => "KEYSTONE - ENDLESS ASSEMBLY: in the suit the scrap still falls from everything its weapon hits, and if the bar is full when the suit comes off on the clock, your drones ASSEMBLE again at once, without resting (once; the second suit ends with the rest).",')) {
    throw "The keystone's card must say what ENDLESS ASSEMBLY does."
}
if ($keystones -match 'case "Tech":\s*Player\.') { throw "ENDLESS ASSEMBLY is held by TechSummonerPlayer, not a flat always-on stat in KeystonePlayer." }
Need $player 'EndlessAssemblyNode = PassiveRegistry\.KeystoneName\("Tech"\);' "ENDLESS ASSEMBLY is read by the registry's own name (the tree and the effect never disagree)."
Need $player 'endlessAssembly = on && HasTech\(EndlessAssemblyNode\);' "ENDLESS ASSEMBLY is the Tech Summoner's."
Need $player 'Wears\(SuitKind\.Repeater\) \|\| endlessAssembly\)' "With ENDLESS ASSEMBLY the scrap is picked up in the suit."
Need $player '\(suitShot && endlessAssembly\)' "With ENDLESS ASSEMBLY the suit's shots knock scrap off what they hit."
Need $player 'bool goesOn = SuitTimer <= 0 && endlessAssembly && Scrap >= MaxScrap &&\s*assemblyChains < AssembleRules\.EndlessAssemblyChains;' "Only a suit run out on the clock with a full bar goes on -- while it may still go on."
Need $player 'if \(goesOn && Assemble\(Player\.GetModPlayer<SkillPlayer>\(\)\)\)\s*\{\s*assemblyChains\+\+;' "The suit goes on through the same Assemble the key uses, and it counts."
Need $player 'assemblyChains = 0;\s*if \(!Assemble\(skill\)\)' "The key's suit starts the count over."
Need $player '"THE ASSEMBLY GOES ON!"' "The player is told the suit goes on."

# --- A save holding the old branch gets its points back -------------------------------------------
$retired = @{ "Tech Protocol" = 1; "Combat AI" = 1; "War Machine" = 2; "Overclocked Core" = 2; "Autonomous Legion" = 3
              "Targeting Array" = 3; "Nanoswarm" = 3; "Drone Fleet" = 4; "Combat Protocol" = 5 }
foreach ($k in $retired.Keys) {
    if ($registry -notmatch [regex]::Escape("[`"$k`"] = $($retired[$k]),")) { throw "A save holding '$k' (bought at $($retired[$k])) must drop it and get its points back (RetiredPassives)." }
    if ($registry -match 'new PassiveNode\(\s*"' + [regex]::Escape($k) + '"') { throw "'$k' is retired: no node may carry its name any more." }
    if ($stats -match 'HasActivePassive\(soulPlayer\.ActiveSoul, "' + [regex]::Escape($k) + '"\)') { throw "'$k' is retired: EterniaStatsPlayer must not read it." }
    if ($player -match 'HasTech\("' + [regex]::Escape($k) + '"\)') { throw "'$k' is retired: TechSummonerPlayer must not read it." }
    if ($drone -match [regex]::Escape("`"$k`"")) { throw "'$k' is retired: the drones must not read it." }
}

# --- No summon crit for the Tech Summoner: summons never land one --------------------------------
if ($stats -match 'GetCritChance\(DamageClass\.Summon\) \+= AffinityCap\(TechAffinity\)') { throw "The Tech affinity must not give summon crit (summons never land one)." }
Need $stats 'Player\.GetArmorPenetration\(DamageClass\.Summon\) \+= AffinityCap\(TechAffinity\) / 10;' "The Tech affinity gives the summons armor penetration."
Need $registry '"Tech" => "\+summon armor penetration",' "The Tech affinity's text says what it gives."
$milestone = [regex]::Match($milestones, 'case "Tech Summoner":([^}]*?)break;').Groups[1].Value
if ($milestone -eq "" -or $milestone -match 'GetCritChance') { throw "The Tech Summoner's milestones must not give summon crit." }
Need $milestone 'Player\.GetArmorPenetration\(DamageClass\.Summon\) \+= m \* 2;' "The Tech Summoner's milestones give armor penetration."
Need $milestones '"Tech Summoner" => "summon armor pen\.",' "The milestone label says armor penetration."
Need $soulUI 'soul == SoulId\.Summoner \? Cap\(s\.TechAffinity\) / 10 : 0f;' "The Soul page shows the Tech affinity's armor penetration."
if ($soulUI -match 'SoulId\.Summoner => Cap\(s\.TechAffinity\) \* 0\.12f') { throw "The Soul page must not show the Tech affinity as crit any more." }
Need $soulUI '"Tech Summoner" => 2f' "The Soul page shows the Tech Summoner's milestone armor penetration."

Write-Host "Tech branch source smoke test passed."
