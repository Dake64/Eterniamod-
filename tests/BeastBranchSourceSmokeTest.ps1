$ErrorActionPreference = "Stop"

# THE BEAST BRANCH, written to the keystone (2026-12-08, the Beast Tamer pass, step 6 of D-053;
# docs/beast-tamer-taming.md, section 12). It was eight nodes about the old Ferocity (two of them a
# minion slot for any Summoner, one a crit summons never land), eleven generated path nodes and APEX
# ALPHA (a flat +30% summon damage / -1 minion). Now: nineteen nodes, each a plain Summoner bonus AND
# one turn of taming, life, healing, Ferocity or the PRIMAL FORM for the Beast Tamer (its four minion
# slots among them), and the WILD HUNT at the top. This test checks that every card does what it
# says, that the numbers it quotes are the rules', and that a save holding the old nodes gets its
# points back.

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
$player = Read-Src "Players\BeastTamerPlayer.cs"
$tamingPlayer = Read-Src "Players\BeastTamingPlayer.cs"
$keystones = Read-Src "Players\KeystonePlayer.cs"
$primal = Read-Src "Taming\PrimalFormRules.cs"
$rules = Read-Src "Taming\TamingRules.cs"
$creature = Read-Src "Taming\TamedCreature.cs"
$minion = Read-Src "Projectiles\Summoner\TamedCreatureMinion.cs"
$whip = Read-Src "Projectiles\Summoner\BaseEterniaWhipProjectile.cs"
$taming = Read-Src "Globals\TamingGlobalNPC.cs"
$tameable = Read-Src "Globals\TameableGlobalNPC.cs"
$hud = Read-Src "UI\BeastTamerUI.cs"
$mod = Get-Content -Raw (Join-Path $repoRoot "ETERNIA.cs")

# --- Nineteen nodes, one chain, the costs of the other written branches -------------------------
$beast = [regex]::Matches($registry, 'new PassiveNode\(\s*"([^"]+)",\s*"((?:[^"\\]|\\.)*)",\s*(\d+),\s*"Beast",\s*\d+,\s*"([^"]*)"')
$names = @($beast | ForEach-Object { $_.Groups[1].Value })
$costs = @($beast | ForEach-Object { [int]$_.Groups[3].Value })
$expected = @("Scent of Blood", "Gentle Hand", "Growing Pack", "Mending Lash", "Thick Hide", "Primal Might", "Patient Hunter",
    "Den of Many", "Lingering Rage", "Feast of Prey", "Long Hunt", "Deep Wounds", "Great Pack", "Will to Live",
    "Ironhide Form", "Seasoned Pack", "Swift Return", "Boundless Pack", "Alpha's Call")
if (($names -join ",") -ne ($expected -join ",")) { throw "The Beast branch should be the pack's nineteen nodes, in order (found: $($names -join ', '))." }
if (($costs -join ",") -ne "1,1,2,2,3,3,3,4,4,4,5,5,5,6,6,6,7,7,7") { throw "The Beast branch's costs climb like the Energy, Bow, Gun and Fusion branches'." }
for ($i = 0; $i -lt $beast.Count; $i++) {
    $want = if ($i -eq 0) { "" } else { $names[$i - 1] }
    if ($beast[$i].Groups[4].Value -ne $want) { throw "'$($names[$i])' should need '$want' (one chain to the keystone)." }
    if ($beast[$i].Groups[2].Value -notmatch ' - Beast Tamer: ') { throw "'$($names[$i])' must say its plain bonus AND what it does for the Beast Tamer." }
}

# The four slots sit at nodes 3, 8, 13 and 18, and they are the Beast Tamer's only (as D-052 made the
# Fusion branch's the Advanced Summoner's).
foreach ($i in 2, 7, 12, 17) {
    if ($beast[$i].Groups[2].Value -notmatch ' - Beast Tamer: \+1 minion slot$') { throw "Node $($i + 1) ('$($names[$i])') gives the Beast Tamer its slot." }
}
if (([regex]::Matches(($beast | ForEach-Object { $_.Groups[2].Value }) -join "|", 'minion slot')).Count -ne 4) { throw "Exactly four Beast nodes give a minion slot." }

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
foreach ($m in $beast) {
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
    # The plain half is the same for every Summoner: never a minion slot (the slots are the subclass's).
    if ($block -match 'maxMinions') { throw "'$node' must not give every Summoner a minion slot (the slots are the Beast Tamer's)." }
}

# --- Each card's Beast Tamer turn, and the code that does it --------------------------------------
Need $player 'private void ApplyBranch\(\)\s*\{\s*bool on = IsActiveBeastTamer\(\);' "The nodes turn the taming and the form only for the Beast Tamer."
Need $player 'public override void PostUpdateEquips\(\)\s*\{\s*ApplyBranch\(\);' "The branch is read every frame (PostUpdateEquips -> ApplyBranch)."

$cards = @(
    @{ Node = "Scent of Blood"; Card = 'Ferocity fills 25% faster'
       Code = @(@($player, 'scentOfBlood = on && HasBeast\("Scent of Blood"\)'), @($player, 'scentOfBlood \? PrimalFormRules\.ScentOfBloodFill : 1f'),
                @($player, 'PrimalFormRules\.FillPerBleeding \* bleeding / 60f \* GainMult')) },
    @{ Node = "Gentle Hand"; Card = 'a creature can be subdued at 30% of its life, not 20%'
       Code = @(@($player, 'gentleHand = on && HasBeast\("Gentle Hand"\)'), @($player, 'TamingRules\.SubdueLifeFor\(gentleHand\)'),
                @($taming, 'bool weak = npc\.life <= npc\.lifeMax \* tamer\.SubdueLife;'), @($tameable, 'GetModPlayer<BeastTamerPlayer>\(\)\.SubdueLife'),
                # The server holds no passives: the strike tells it, and it checks the line it was told.
                @($taming, 'tamer\.SubdueLife > TamingRules\.SubdueLife \? 1 : 0'), @($mod, 'TamingRules\.SubdueLifeFor\(gentleHand\) \+ 1\)')) },
    @{ Node = "Growing Pack"; Card = '+1 minion slot'
       Code = @(@($player, 'HasBeast\("Growing Pack"\) \? 1 : 0'), @($player, 'Player\.maxMinions \+= branchSlots;')) },
    @{ Node = "Mending Lash"; Card = 'your tamer whips heal half again as much'
       Code = @(@($player, 'mendingLash = on && HasBeast\("Mending Lash"\)'), @($player, 'mendingLash \? TamingRules\.MendingLashMult : 1f'),
                @($whip, 'TamingRules\.WhipHeal\(use\.Item\.type\) \*\s*Main\.player\[Projectile\.owner\]\.GetModPlayer<BeastTamerPlayer>\(\)\.WhipHealMult')) },
    @{ Node = "Thick Hide"; Card = 'your creatures have 15% more life'
       Code = @(@($player, 'thickHide = on && HasBeast\("Thick Hide"\)'), @($player, 'thickHide \? 1f \+ TamingRules\.ThickHideLife : 1f'),
                @($creature, 'owner\.GetModPlayer<BeastTamerPlayer>\(\)\.CreatureLifeMult\)'), @($rules, 'LifePerLevel\) \* lifeMult\)\);')) },
    @{ Node = "Primal Might"; Card = 'the PRIMAL FORM hits 15% harder and knocks foes back twice as hard'
       Code = @(@($player, 'primalMight = on && HasBeast\("Primal Might"\)'), @($player, 'primalMight \? PrimalFormRules\.PrimalMightDamage : 0f'),
                @($player, 'primalMight \? PrimalFormRules\.PrimalMightKnockback : PrimalFormRules\.FormKnockback'),
                @($minion, 'modifiers\.SourceDamage \*= tamer\.FormDamage;\s*modifiers\.Knockback\.Flat \+= tamer\.FormKnockback;')) },
    @{ Node = "Patient Hunter"; Card = 'a subdued creature stays down 45 seconds, not 30, and eats twice as fast'
       Code = @(@($player, 'patientHunter = on && HasBeast\("Patient Hunter"\)'), @($taming, 'StartSubdue\(npc, player\.whoAmI, tamer\.PatientHunter\)'),
                @($taming, 'tamer\.PatientHunter \? 2 : 0'), @($mod, 'StartSubdue\(npc, whoAmI, \(branch & 2\) != 0\)'),
                @($taming, 'taming\.Timer = TamingRules\.SubdueTicksFor\(patient\);'), @($taming, 'if \(Patient\)\s*\{\s*rate \*= TamingRules\.PatientMealSpeed;'),
                @($taming, 'bitWriter\.WriteBit\(Patient\);'), @($taming, 'Patient = bitReader\.ReadBit\(\);')) },
    @{ Node = "Den of Many"; Card = '+1 minion slot'
       Code = @(,@($player, 'HasBeast\("Den of Many"\) \? 1 : 0')) },
    @{ Node = "Lingering Rage"; Card = 'Ferocity waits 10 seconds before it drains, not 5, and drains 40% slower'
       Code = @(@($player, 'lingeringRage = on && HasBeast\("Lingering Rage"\)'), @($player, 'lingeringRage \? PrimalFormRules\.LingeringDrainMult : 1f'),
                @($player, 'lingeringRage \? PrimalFormRules\.LingeringCalmTicks : PrimalFormRules\.CalmTicks'), @($player, '\+\+calmTimer > CalmTicks\)')) },
    @{ Node = "Feast of Prey"; Card = 'a prey that dies bleeding gives 15 Ferocity, not 10'
       Code = @(@($player, 'feastOfPrey = on && HasBeast\("Feast of Prey"\)'), @($player, 'feastOfPrey \? PrimalFormRules\.FeastFillPerPrey : PrimalFormRules\.FillPerPrey'),
                @($player, 'Ferocity \+ FillPerPrey \* GainMult')) },
    @{ Node = "Long Hunt"; Card = 'the PRIMAL FORM lasts 3 seconds longer'
       Code = @(@($player, 'longHunt = on && HasBeast\("Long Hunt"\)'), @($player, 'PrimalFormRules\.DurationTicks\(tier\) \+ \(longHunt \? PrimalFormRules\.LongHuntTicks : 0\)')) },
    @{ Node = "Deep Wounds"; Card = 'Ferocity counts four bleeding foes at once, not three'
       Code = @(@($player, 'deepWounds = on && HasBeast\("Deep Wounds"\)'), @($player, 'deepWounds \? PrimalFormRules\.DeepWoundsCounted : PrimalFormRules\.BleedingCounted'),
                @($player, 'count < counted')) },
    @{ Node = "Great Pack"; Card = '+1 minion slot'
       Code = @(,@($player, 'HasBeast\("Great Pack"\) \? 1 : 0')) },
    @{ Node = "Will to Live"; Card = 'once each call, the blow that would make a creature faint leaves it at 1 life'
       Code = @(@($player, 'willToLive = on && HasBeast\("Will to Live"\)'), @($minion, 'if \(tamer\.WillToLive && !heldOn && damage >= creature\.Life\(player\)\)'),
                @($minion, 'creature\.Health = Math\.Min\(creature\.Health, 1f / creature\.MaxLife\(player\)\);')) },
    @{ Node = "Ironhide Form"; Card = 'the PRIMAL FORM takes half of every blow, not two thirds'
       Code = @(@($player, 'ironhideForm = on && HasBeast\("Ironhide Form"\)'), @($player, 'ironhideForm \? PrimalFormRules\.IronhideLifeMult : PrimalFormRules\.LifeMult'),
                @($minion, 'damage / tamer\.FormLifeMult')) },
    @{ Node = "Seasoned Pack"; Card = 'your creatures gain experience 50% faster'
       Code = @(@($player, 'seasonedPack = on && HasBeast\("Seasoned Pack"\)'), @($player, 'seasonedPack \? TamingRules\.SeasonedPackExperience : 1f'),
                @($tamingPlayer, 'amount \* Player\.GetModPlayer<BeastTamerPlayer>\(\)\.ExperienceMult')) },
    @{ Node = "Swift Return"; Card = 'the key rests 4 seconds less after the PRIMAL FORM'
       Code = @(@($player, 'swiftReturn = on && HasBeast\("Swift Return"\)'), @($player, 'PrimalFormRules\.RestTicks\(tier\) - \(swiftReturn \? PrimalFormRules\.SwiftReturnCutTicks : 0\)'),
                @($player, 'skill\.SetCooldown\(duration \+ rest\);')) },
    @{ Node = "Boundless Pack"; Card = '+1 minion slot'
       Code = @(,@($player, 'HasBeast\("Boundless Pack"\) \? 1 : 0')) },
    @{ Node = "Alpha's Call"; Card = 'the PRIMAL FORM turns one more creature (two before Plantera, three before the Moon Lord)'
       Code = @(@($player, "alphasCall = on && HasBeast\(`"Alpha's Call`"\)"), @($player, 'ChooseForm\(PrimalFormRules\.TransformedFor\(tier, alphasCall\)\)'),
                @($primal, 'return alphasCall && count != int\.MaxValue \? count \+ 1 : count;')) })
foreach ($pair in $cards) {
    if ($registry -notmatch [regex]::Escape(" - Beast Tamer: " + $pair.Card + '"')) { throw "'$($pair.Node)' no longer promises '$($pair.Card)' on its card." }
    foreach ($code in $pair.Code) {
        if ($code[0] -notmatch $code[1]) { throw "'$($pair.Node)' promises '$($pair.Card)' but the code does not do it ($($code[1]) missing)." }
    }
}
if ($cards.Count -ne $expected.Count) { throw "Every Beast node needs its card checked here." }

# --- The numbers the cards quote ------------------------------------------------------------------
function Const-Value($text, $name) {
    $m = [regex]::Match($text, "public const (?:float|int) $name = ([^;]+);")
    if (!$m.Success) { return $null }
    $expr = $m.Groups[1].Value.Trim().TrimEnd('f')
    $mul = [regex]::Match($expr, '^(\d+) \* (\d+)$')
    if ($mul.Success) { return [double]$mul.Groups[1].Value * [double]$mul.Groups[2].Value }
    return [double]$expr
}
$promisedForm = @{ ScentOfBloodFill = 1.25; PrimalMightDamage = 0.15; PrimalMightKnockback = 3; FormKnockback = 1.5
                   LingeringCalmTicks = 600; CalmTicks = 300; LingeringDrainMult = 0.6; FeastFillPerPrey = 15; FillPerPrey = 10
                   LongHuntTicks = 180; DeepWoundsCounted = 4; BleedingCounted = 3; IronhideLifeMult = 2; LifeMult = 1.5
                   SwiftReturnCutTicks = 240; BranchSlot = 1 }
foreach ($k in $promisedForm.Keys) {
    $v = Const-Value $primal $k
    if ($null -eq $v -or [math]::Abs($v - $promisedForm[$k]) -gt 0.0001) { throw "PrimalFormRules.$k must stay $($promisedForm[$k]): a card promises it." }
}
$promisedTaming = @{ GentleHandSubdueLife = 0.30; SubdueLife = 0.20; PatientSubdueTicks = 2700; SubdueTicks = 1800; PatientMealSpeed = 2
                     MendingLashMult = 1.5; ThickHideLife = 0.15; SeasonedPackExperience = 1.5 }
foreach ($k in $promisedTaming.Keys) {
    $v = Const-Value $rules $k
    if ($null -eq $v -or [math]::Abs($v - $promisedTaming[$k]) -gt 0.0001) { throw "TamingRules.$k must stay $($promisedTaming[$k]): a card promises it." }
}

# --- THE WILD HUNT: the summit is the form's, not a flat trade ------------------------------------
Need $registry '"Beast" => "Wild Hunt",' "The Beast keystone is the WILD HUNT (APEX ALPHA was a flat trade that touched nothing of the taming)."
if ($registry -notmatch [regex]::Escape('"Beast" => "KEYSTONE - WILD HUNT: during the PRIMAL FORM the prey that die bleeding still feed Ferocity, and if the bar is full when the form ends, the hunt goes on: the form begins again at once, without resting (once; the second form ends with the rest).",')) {
    throw "The keystone's card must say what the WILD HUNT does."
}
if ($keystones -match 'case "Beast":\s*Player\.') { throw "The WILD HUNT is held by BeastTamerPlayer, not a flat always-on stat in KeystonePlayer." }
Need $player 'WildHuntNode = PassiveRegistry\.KeystoneName\("Beast"\);' "The WILD HUNT is read by the registry's own name (the tree and the effect never disagree)."
Need $player 'wildHunt = on && HasBeast\(WildHuntNode\);' "The WILD HUNT is the Beast Tamer's."
Need $player 'if \(!IsActiveBeastTamer\(\) \|\| \(InForm && !wildHunt\)\)' "During the form only the WILD HUNT lets the prey feed the bar."
Need $player 'else if \(FormTimer == 0 && wildHunt && Ferocity >= MaxFerocity && huntChains < PrimalFormRules\.WildHuntChains\)\s*\{[^}]*HuntGoesOn\(\);' "A full bar as the form ends turns the pack again -- while the hunt may still go on."
# Step 9 (tools\sim_beast_primal.ps1): unbounded, prey dying around kept the pack PRIMAL 98% of the time.
Need $primal 'public const int WildHuntChains = 1;' "The WILD HUNT goes on once: the second form ends with the rest."
Need $player 'huntChains = 0;\s*if \(!BeginForm\(skill\)\)' "The key's form starts the hunt's count over."
Need $player 'return;\s*\}\s*huntChains\+\+;' "Every time the hunt goes on, it counts."
Need $hud 'beast\.HuntMayGoOn \?' "The bar shows the hunt only while it can still go on."
Need $player 'if \(!AnyPrimalOut\(\)\)\s*\{\s*FormTimer = 0;\s*\}\s*else if' "A form that ended because no transformed creature is out does not start again."
Need $player 'private void HuntGoesOn\(\)\s*\{\s*if \(!BeginForm\(Player\.GetModPlayer<SkillPlayer>\(\)\)\)' "The hunt goes on through the same BeginForm the key uses (the rest starts over after it)."
Need $player '"THE HUNT GOES ON!"' "The player is told the hunt goes on."
Need $hud 'hunt \{hunt\}%' "The bar shows how far the hunt has come during the form."

# --- A save holding the old branch gets its points back -------------------------------------------
$retired = @{ "Wild Bond" = 1; "Alpha Beast" = 1; "Primal Instinct" = 2; "Pack Leader" = 2; "Savage Alpha" = 3
              "Feral Roar" = 3; "Bloodhound" = 3; "Apex Predator" = 4; "Apex Alpha" = 5 }
foreach ($k in $retired.Keys) {
    if ($registry -notmatch [regex]::Escape("[`"$k`"] = $($retired[$k]),")) { throw "A save holding '$k' (bought at $($retired[$k])) must drop it and get its points back (RetiredPassives)." }
    if ($registry -match 'new PassiveNode\(\s*"' + [regex]::Escape($k) + '"') { throw "'$k' is retired: no node may carry its name any more." }
    if ($stats -match 'HasActivePassive\(soulPlayer\.ActiveSoul, "' + [regex]::Escape($k) + '"\)') { throw "'$k' is retired: EterniaStatsPlayer must not read it." }
    if ($player -match 'HasBeast\("' + [regex]::Escape($k) + '"\)' -or $player -match [regex]::Escape("`"$k`"")) { throw "'$k' is retired: BeastTamerPlayer must not read it." }
}

Write-Host "Beast branch source smoke test passed."
