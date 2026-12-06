$ErrorActionPreference = "Stop"

# THE FUSION BRANCH, written to the keystone (2026-12-06, the Advanced Summoner pass, step 2 of D-052;
# docs/advanced-summoner-ascension.md, section 3). It was eight nodes about the old Overclock and the
# Legion bonus, eleven generated path nodes and LIVING SWARM (a flat +2 minions / -15% summon damage).
# Now: nineteen nodes, each a plain Summoner bonus AND one turn of the bar or the Ascension for the
# Advanced Summoner (its four minion slots among them), and ETERNAL HOST at the top. This test checks
# that every card does what it says, that the numbers it quotes are the rules', and that a save
# holding the old nodes gets its points back.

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
$player = Read-Src "Players\AdvancedSummonerPlayer.cs"
$echo = Read-Src "Projectiles\Summoner\AscensionEcho.cs"
$keystones = Read-Src "Players\KeystonePlayer.cs"
$rules = Read-Src "Progression\AscensionRules.cs"
$hud = Read-Src "UI\AdvancedSummonerUI.cs"

# --- Nineteen nodes, one chain, the costs of the other written branches -------------------------
$fusion = [regex]::Matches($registry, 'new PassiveNode\(\s*"([^"]+)",\s*"((?:[^"\\]|\\.)*)",\s*(\d+),\s*"Fusion",\s*\d+,\s*"([^"]*)"')
$names = @($fusion | ForEach-Object { $_.Groups[1].Value })
$costs = @($fusion | ForEach-Object { [int]$_.Groups[3].Value })
$expected = @("Rallying Cry", "Herald's Mark", "Swelling Ranks", "Judgment", "Bright Halo", "Deep Echo", "Far Echo",
    "Gathering Host", "Short Vigil", "Exaltation", "Fading Glory", "Rippling Echo", "Rising Host", "Echoing Lash",
    "Unbroken Command", "Choir of Echoes", "Endless Chorus", "Countless Host", "First Light")
if (($names -join ",") -ne ($expected -join ",")) { throw "The Fusion branch should be the Ascension's nineteen nodes, in order (found: $($names -join ', '))." }
if (($costs -join ",") -ne "1,1,2,2,3,3,3,4,4,4,5,5,5,6,6,6,7,7,7") { throw "The Fusion branch's costs climb like the Energy, Bow and Gun branches'." }
for ($i = 0; $i -lt $fusion.Count; $i++) {
    $want = if ($i -eq 0) { "" } else { $names[$i - 1] }
    if ($fusion[$i].Groups[4].Value -ne $want) { throw "'$($names[$i])' should need '$want' (one chain to the keystone)." }
    if ($fusion[$i].Groups[2].Value -notmatch ' - Advanced Summoner: ') { throw "'$($names[$i])' must say its plain bonus AND what it does for the Advanced Summoner." }
}

# The four slots sit at nodes 3, 8, 13 and 18 (D-052), and they are the Advanced Summoner's only.
foreach ($i in 2, 7, 12, 17) {
    if ($fusion[$i].Groups[2].Value -notmatch ' - Advanced Summoner: \+1 minion slot$') { throw "Node $($i + 1) ('$($names[$i])') gives the Advanced Summoner its slot." }
}
if (([regex]::Matches(($fusion | ForEach-Object { $_.Groups[2].Value }) -join "|", 'minion slot')).Count -ne 4) { throw "Exactly four Fusion nodes give a minion slot." }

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
foreach ($m in $fusion) {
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
    if ($block -match 'maxMinions') { throw "'$node' must not give every Summoner a minion slot (D-052: the slots are the Advanced Summoner's)." }
}

# --- Each card's Advanced Summoner turn, and the code that does it --------------------------------
Need $player 'private void ApplyBranch\(\)\s*\{\s*bool on = IsActiveAdvancedSummoner\(\);' "The nodes turn the Ascension only for the Advanced Summoner."
Need $player 'public override void PostUpdateEquips\(\)\s*\{\s*ApplyBranch\(\);' "The branch is read every frame (PostUpdateEquips -> ApplyBranch)."

$cards = @(
    @{ Node = "Rallying Cry"; Card = 'Command fills 15% faster'
       Code = @(@($player, 'HasFusion\("Rallying Cry"\) \? AscensionRules\.RallyingCryRate'), @($player, 'float rate = AccCommandRateMult \* rateMult;')) },
    @{ Node = "Herald's Mark"; Card = 'the foe you mark fills Command x2.5, not x2'
       Code = @(@($player, "HasFusion\(`"Herald's Mark`"\) \? AscensionRules\.HeraldsMarkMult : AscensionRules\.MarkedMult"), @($player, 'OnMarked, rate, markedMult\)'), @($hud, 'summoner\.MarkedMult')) },
    @{ Node = "Swelling Ranks"; Card = '+1 minion slot'
       Code = @(@($player, 'HasFusion\("Swelling Ranks"\) \? 1 : 0'), @($player, 'Player\.maxMinions \+= branchSlots;')) },
    @{ Node = "Judgment"; Card = 'during the Ascension your summons hit the foe you mark 10% harder'
       Code = @(@($player, 'judgment = on && HasFusion\("Judgment"\)'), @($player, 'if \(judgment && Ascended && Player\.whoAmI == Main\.myPlayer && IsSummonHit\(proj\) && IsMarked\(target\)\)\s*\{\s*modifiers\.SourceDamage \*= 1f \+ AscensionRules\.JudgmentBonus;')) },
    @{ Node = "Bright Halo"; Card = 'the Ascension lasts 1 second longer'
       Code = @(@($player, 'HasFusion\("Bright Halo"\) \? AscensionRules\.BrightHaloTicks : 0'), @($player, '\+ AccAscensionBonusTicks\s*\+ haloTicks;')) },
    @{ Node = "Deep Echo"; Card = 'an echo carries 40% of the hit, not 30%'
       Code = @(@($player, 'deepEcho = on && HasFusion\("Deep Echo"\)'), @($player, 'float extra = AscensionRules\.EchoBaseExtra\(deepEcho\) \+ AccEchoShare;')) },
    @{ Node = "Far Echo"; Card = 'an echo leaps up to 40 tiles, not 25'
       Code = @(@($player, 'farEcho = on && HasFusion\("Far Echo"\)'), @($player, 'FindNearest\(target\.Center, target\.whoAmI, AscensionRules\.EchoReachFor\(farEcho\)\)')) },
    @{ Node = "Gathering Host"; Card = '+1 minion slot'
       Code = @(,@($player, 'HasFusion\("Gathering Host"\) \? 1 : 0')) },
    @{ Node = "Short Vigil"; Card = 'the key rests 7 seconds after the Ascension, not 10'
       Code = @(@($player, 'shortVigil = on && HasFusion\("Short Vigil"\)'), @($player, 'AscensionRules\.RestFor\(shortVigil[,)]')) },
    @{ Node = "Exaltation"; Card = 'in the Ascension your summons hit 30% harder, not 20%'
       Code = @(@($player, 'exaltation = on && HasFusion\("Exaltation"\)'), @($player, 'AscensionRules\.AscensionBonusFor\(exaltation\)')) },
    @{ Node = "Fading Glory"; Card = 'for 3 seconds after the Ascension your summons still hit 10% harder'
       Code = @(@($player, 'fadingGlory = on && HasFusion\("Fading Glory"\)'), @($player, 'if \(fadingGlory\)\s*\{\s*gloryTicks = AscensionRules\.FadingGloryTicks;'),
                @($player, 'else if \(gloryTicks > 0\)\s*\{\s*Player\.GetDamage\(DamageClass\.Summon\) \+= AscensionRules\.FadingGloryBonus;'), @($hud, 'GLORY')) },
    @{ Node = "Rippling Echo"; Card = 'an echo that kills leaps once more'
       Code = @(@($player, 'ripplingEcho = on && HasFusion\("Rippling Echo"\)'), @($player, 'int flags = ripplingEcho \? AscensionEcho\.RippleFlag : 0;'),
                @($echo, 'if \(target\.life <= 0\)\s*\{\s*Main\.player\[Projectile\.owner\]\.GetModPlayer<AdvancedSummonerPlayer>\(\)\.OnEchoKill\(target, Projectile\.damage, Ripple\);'),
                @($player, 'if \(ripple && FindNearest\(dead\.Center, dead\.whoAmI, AscensionRules\.EchoReachFor\(farEcho\)\) > 0\)\s*\{\s*SpawnEcho\(dead\.Center, echoTargets\[0\], damage, 0\);')) },
    @{ Node = "Rising Host"; Card = '+1 minion slot'
       Code = @(,@($player, 'HasFusion\("Rising Host"\) \? 1 : 0')) },
    @{ Node = "Echoing Lash"; Card = 'during the Ascension your whip''s hits throw echoes too'
       Code = @(@($player, 'echoingLash = on && HasFusion\("Echoing Lash"\)'), @($player, 'if \(ProjectileID\.Sets\.IsAWhip\[proj\.type\]\)\s*\{\s*if \(Ascended && echoingLash\)\s*\{\s*Echo\(proj, target, hit\);\s*\}\s*return;')) },
    @{ Node = "Unbroken Command"; Card = 'Command no longer drains when the fighting stops'
       Code = @(@($player, 'unbrokenCommand = on && HasFusion\("Unbroken Command"\)'), @($player, 'else if \(!unbrokenCommand && Command > 0f')) },
    @{ Node = "Choir of Echoes"; Card = 'an echo leaps to one more foe (two from the Awakening, three from Plantera)'
       Code = @(@($player, 'choir = on && HasFusion\("Choir of Echoes"\)'), @($player, 'AscensionRules\.EchoesFor\(tier, others, choir\)')) },
    @{ Node = "Endless Chorus"; Card = 'each summon throws echoes twice as often'
       Code = @(@($player, 'endlessChorus = on && HasFusion\("Endless Chorus"\)'), @($player, 'AscensionRules\.EchoCooldownFor\(endlessChorus\)')) },
    @{ Node = "Countless Host"; Card = '+1 minion slot'
       Code = @(,@($player, 'HasFusion\("Countless Host"\) \? 1 : 0')) },
    @{ Node = "First Light"; Card = 'the Ascension ends in the Last Light at every tier -- at half strength before the Moon Lord'
       Code = @(@($player, 'firstLight = on && HasFusion\("First Light"\)'), @($player, 'if \(AscensionRules\.NovaAtEnd\(tier, firstLight\)\)\s*\{\s*LastLight\(AscensionRules\.NovaShareFor\(tier, firstLight\)\);'),
                @($player, 'AscensionRules\.NovaDamage\(summon\.damage, share\)')) })
foreach ($pair in $cards) {
    if ($registry -notmatch [regex]::Escape(" - Advanced Summoner: " + $pair.Card + '"')) { throw "'$($pair.Node)' no longer promises '$($pair.Card)' on its card." }
    foreach ($code in $pair.Code) {
        if ($code[0] -notmatch $code[1]) { throw "'$($pair.Node)' promises '$($pair.Card)' but the code does not do it ($($code[1]) missing)." }
    }
}
if ($cards.Count -ne $expected.Count) { throw "Every Fusion node needs its card checked here." }

# --- The numbers the cards quote ------------------------------------------------------------------
$promised = @{
    RallyingCryRate = 1.15; HeraldsMarkMult = 2.5; MarkedMult = 2; BranchSlot = 1; JudgmentBonus = 0.10; BrightHaloTicks = 60
    DeepEchoShare = 0.40; EchoShare = 0.30; FarEchoReach = 640; EchoReach = 400; ShortVigilRestTicks = 420; RestTicks = 600
    ExaltationBonus = 0.30; DamageBonus = 0.20; FadingGloryTicks = 180; FadingGloryBonus = 0.10; EndlessChorusCooldownTicks = 5
    EchoCooldownTicks = 10; FirstLightShare = 0.5; EternalHostKillTicks = 30; EternalHostMaxTicks = 180; EternalHostCommand = 25 }
foreach ($k in $promised.Keys) {
    $m = [regex]::Match($rules, "public const (?:float|int) $k = ([0-9.]+)f?;")
    if (!$m.Success -or [math]::Abs([double]$m.Groups[1].Value - $promised[$k]) -gt 0.0001) { throw "AscensionRules.$k must stay $($promised[$k]): a card promises it." }
}

# --- ETERNAL HOST: the summit is the Ascension's, not a flat trade --------------------------------
Need $registry '"Fusion" => "Eternal Host",' "The Fusion keystone is ETERNAL HOST (LIVING SWARM was a flat trade that touched nothing of the class)."
if ($registry -notmatch [regex]::Escape('"Fusion" => "KEYSTONE - ETERNAL HOST: every foe your summons kill during the Ascension prolongs it half a second (3 s more at most), and when it ends Command is left at a quarter.",')) {
    throw "The keystone's card must say what ETERNAL HOST does."
}
if ($keystones -match 'case "Fusion":\s*Player\.') { throw "ETERNAL HOST is held by AdvancedSummonerPlayer, not a flat always-on stat in KeystonePlayer." }
Need $player 'EternalHostNode = PassiveRegistry\.KeystoneName\("Fusion"\);' "ETERNAL HOST is read by the registry's own name (the tree and the effect never disagree)."
Need $player 'eternalHost = on && HasFusion\(EternalHostNode\);' "ETERNAL HOST is the Advanced Summoner's."
Need $player 'if \(!eternalHost \|\| !Ascended \|\| target\.life > 0' "ETERNAL HOST counts only the foes that die during the Ascension."
Need $player 'int add = AscensionRules\.HostExtension\(hostAdded\);' "Each kill adds half a second, up to three."
Need $player 'skill\.SetCooldown\(skill\.SkillCooldown \+ add\);' "The rest still comes after the longer Ascension, whole."
Need $player 'SendAscension\(Mod, Player\.whoAmI, AscensionTicks, ignoreClient: -1\)' "The longer Ascension travels to the others (their summons keep glowing)."
Need $player 'if \(Ascended\)\s*\{\s*AscensionTicks = ticks;' "A remote copy already ascended only takes the new time (no second fanfare)."
Need $player 'if \(eternalHost\)\s*\{\s*Command = AscensionRules\.EternalHostCommand;' "ETERNAL HOST: it ends leaving Command at a quarter."
Need $player 'hostAdded = 0;' "Each Ascension starts with nothing added."
# Kills by the summons themselves and by their echoes both count.
Need $player 'Echo\(proj, target, hit\);\s*OnAscensionKill\(target\);' "A summon's killing hit prolongs it."
Need $player 'public void OnEchoKill\(NPC dead, int damage, bool ripple\)[\s\S]*?OnAscensionKill\(dead\);' "An echo's kill prolongs it."

# --- A save holding the old branch gets its points back -------------------------------------------
$retired = @{ "Fusion Mind" = 1; "Perfect Fusion" = 1; "Ultimate Fusion" = 2; "Synchronized Assault" = 2; "Transcendent Fusion" = 3
              "Hive Mind" = 3; "Overdrive" = 3; "Singularity" = 4; "Living Swarm" = 5 }
foreach ($k in $retired.Keys) {
    if ($registry -notmatch [regex]::Escape("[`"$k`"] = $($retired[$k]),")) { throw "A save holding '$k' (bought at $($retired[$k])) must drop it and get its points back (RetiredPassives)." }
    if ($registry -match 'new PassiveNode\(\s*"' + [regex]::Escape($k) + '"') { throw "'$k' is retired: no node may carry its name any more." }
    if ($stats -match 'HasActivePassive\(soulPlayer\.ActiveSoul, "' + [regex]::Escape($k) + '"\)') { throw "'$k' is retired: EterniaStatsPlayer must not read it." }
    if ($player -match 'HasFusion\("' + [regex]::Escape($k) + '"\)') { throw "'$k' is retired: AdvancedSummonerPlayer must not read it." }
}

Write-Host "Fusion branch source smoke test passed."
