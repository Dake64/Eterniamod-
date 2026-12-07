$ErrorActionPreference = "Stop"

# THE ASCENSION'S RULES (2026-12-06, D-052; docs/advanced-summoner-ascension.md). The owner, three
# rounds of /grill-me ("si a todo" each time): the Advanced Summoner is THE SUMMONER IMPROVED --
# more slots, and a skill that improves its summons. Command fills while the army hits (by the
# slots it fills, x2 on the marked foe); the class skill is the ASCENSION (glow, +20%, an echo of
# every hit); the key rests after it.
#
# Compiles Content/Progression/AscensionRules.cs alone (no Terraria types) and runs its rules.

$repoRoot = Split-Path -Parent $PSScriptRoot
$rulesPath = Join-Path $repoRoot "Content\Progression\AscensionRules.cs"
if (!(Test-Path $rulesPath)) { throw "Missing Content\Progression\AscensionRules.cs." }
$rules = Get-Content -Raw $rulesPath
if ($rules -match 'using Terraria|using Microsoft') { throw "AscensionRules must stay free of Terraria and XNA types (this test compiles it alone)." }

# The tiers it mirrors are MechanicTier's.
$tier = Get-Content -Raw (Join-Path $repoRoot "Content\Progression\MechanicTier.cs")
foreach ($pair in @(@("TierOne", "Awakened"), @("TierTwo", "Deepened"), @("TierThree", "Perfected"))) {
    $mine = [regex]::Match($rules, "public const int $($pair[0]) = (\d+);").Groups[1].Value
    $theirs = [regex]::Match($tier, "public const int $($pair[1]) = (\d+);").Groups[1].Value
    if ($mine -eq "" -or $mine -ne $theirs) { throw "AscensionRules.$($pair[0]) ($mine) must equal MechanicTier.$($pair[1]) ($theirs)." }
}

# The simulation's "now" line is the code's (step 6, tools\sim_advanced_ascension.ps1): if one moves,
# the other must, or the sim balances a game that does not exist.
function RuleConst($name) {
    $m = [regex]::Match($rules, "public const (?:int|float) $name = ([0-9.]+)f?;")
    if (-not $m.Success) { throw "AscensionRules has no constant $name." }
    [double]$m.Groups[1].Value
}
$sim = Get-Content -Raw (Join-Path $repoRoot "tools\sim_advanced_ascension.ps1")
$now = [regex]::Match($sim, '"now"\s*=\s*@\{([^\n]*)\}').Groups[1].Value
$expected = [ordered]@{
    'Durations'       = @((RuleConst "AscensionTicks"), (RuleConst "DeepenedAscensionTicks"), (RuleConst "PerfectedAscensionTicks"))
    'DamageBonus'     = @((RuleConst "DamageBonus"), (RuleConst "DamageBonus"), (RuleConst "PerfectedDamageBonus"))
    'EchoShare'       = @((RuleConst "EchoShare"), (RuleConst "EchoShare"), (RuleConst "PerfectedEchoShare"))
    'RestTicks'       = @((RuleConst "RestTicks"), (RuleConst "DeepenedRestTicks"), (RuleConst "PerfectedRestTicks"))
    'FullArmySeconds' = @(,(RuleConst "FullArmySeconds"))
}
foreach ($key in $expected.Keys) {
    $m = [regex]::Match($now, "$key = @?\(?([0-9., ]+)\)?;?")
    if (-not $m.Success) { throw "The simulation's ""now"" line has no $key." }
    $simValues = @($m.Groups[1].Value -split ',' | ForEach-Object { [double]$_.Trim() })
    if (($simValues -join '/') -ne ($expected[$key] -join '/')) {
        throw "tools\sim_advanced_ascension.ps1 ""now"" says $key = $($simValues -join '/'), the code $($expected[$key] -join '/')."
    }
}
if ($now -notmatch 'Multiply = \$true') { throw "The simulation's ""now"" line must multiply the Ascension's damage, as the code does." }

$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("eternia-ascension-test-" + [System.Guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $tempRoot | Out-Null

try {
    @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>disable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <Compile Include="$rulesPath" Link="AscensionRules.cs" />
  </ItemGroup>
</Project>
"@ | Set-Content -Path (Join-Path $tempRoot "AscensionTest.csproj") -Encoding UTF8

    @'
using Eternia.Content.Progression;
using R = Eternia.Content.Progression.AscensionRules;

static void Eq(float expected, float actual, string scenario)
{
    if (Math.Abs(expected - actual) > 0.001f) throw new Exception($"{scenario}: expected {expected}, got {actual}");
}

static void True(bool condition, string scenario)
{
    if (!condition) throw new Exception(scenario);
}

// Ticks of fighting until the bar is full.
static void Near(int expected, int actual, string scenario)
{
    if (Math.Abs(expected - actual) > 2) throw new Exception($"{scenario}: expected about {expected} ticks, got {actual}");
}

static int TicksToFill(float used, float max, bool marked, float rate)
{
    float command = 0f;
    int ticks = 0;
    while (!R.Ready(command) && ticks < 100000) { command += R.FillPerTick(used, max, true, marked, rate); ticks++; }
    return ticks;
}

// --- THE ARMY: one slot of its own (the branch adds four in step 2) ---------------------------
Eq(1, R.PromotionSlots, "the promotion gives one slot (it was two)");

// --- COMMAND: it fills while the army hits, by the slots it fills -----------------------------
// (Step 6, tools/sim_advanced_ascension.ps1: twenty seconds, not ten -- with the gear and the mark
// the bar filled in one or two, and only the rest held the Ascension back.)
Near(1200, TicksToFill(5f, 5f, false, 1f), "a full army fills the bar in twenty seconds");
Near(2400, TicksToFill(2f, 4f, false, 1f), "half the slots: forty seconds");
Near(600, TicksToFill(5f, 5f, true, 1f), "on the marked foe: twice as fast (ten seconds)");
Near(800, TicksToFill(5f, 5f, false, 1.5f), "+50% rate: two thirds of the time");
Eq(0f, R.FillPerTick(5f, 5f, false, true, 1f), "not fighting: nothing");
Eq(0f, R.FillPerTick(0f, 5f, true, true, 1f), "no army: nothing");
Eq(0f, R.FillPerTick(5f, 5f, true, false, -1f), "a negative rate never empties it");
Eq(R.FillPerTick(5f, 5f, true, false, 1f), R.FillPerTick(7f, 5f, true, false, 1f), "more than the cap counts as a full army, no more");
Eq(R.FillPerTick(1f, 1f, true, false, 1f), R.FillPerTick(1f, 0f, true, false, 1f), "a zero cap counts as a full army (never divides by zero)");
True(!R.Ready(99.9f) && R.Ready(100f) && R.Ready(R.MaxCommand), "ready only when full");

// It drains slowly once the army stops: three seconds of grace, then twenty to empty.
Eq(180, R.CalmDelayTicks, "three seconds before it drains");
Eq(1200, (int)Math.Round(R.MaxCommand / R.CalmDrainPerTick), "then it empties in twenty seconds");
True(R.FightingTicks >= 30 && R.FightingTicks <= 120, "a summon hit keeps the army 'fighting' a moment (slow minions too)");

// --- THE ASCENSION: six, seven, eight seconds ---------------------------------------------------
Eq(360, R.DurationFor(R.TierOne), "six seconds at the Awakening");
Eq(420, R.DurationFor(R.TierTwo), "seven from Plantera");
Eq(480, R.DurationFor(R.TierThree), "eight from the Moon Lord");
Eq(360, R.DurationFor(0), "a world without the tier still gets the base");
Eq(0.20f, R.AscensionBonusFor(R.TierOne, false), "the summons hit 20% harder (a multiplier: AdvancedSummonerSourceSmokeTest)");
Eq(0.20f, R.AscensionBonusFor(R.TierTwo, false), "...still 20% from Plantera");
Eq(0.30f, R.AscensionBonusFor(R.TierThree, false), "...30% from the Moon Lord");
Eq(900, R.RestFor(R.TierOne, false), "then the key rests fifteen seconds");
Eq(720, R.RestFor(R.TierTwo, false), "...twelve from Plantera");
Eq(600, R.RestFor(R.TierThree, false), "...ten from the Moon Lord");
Eq(900, R.RestFor(0, false), "a world without the tier rests the longest");
True(R.GrownScale > 1f && R.GrownScale <= 1.5f, "the summons grow, not balloon");

// --- THE ECHO: 20% of the hit (40% from the Moon Lord), to one foe, two from Plantera; a lone foe
// takes it itself -------------------------------------------------------------------------------------
Eq(0.20f, R.EchoShareFor(R.TierOne), "an echo carries 20%");
Eq(0.20f, R.EchoShareFor(R.TierTwo), "...20% from Plantera");
Eq(0.40f, R.EchoShareFor(R.TierThree), "...twice as much from the Moon Lord");
Eq(20, R.EchoDamage(100, R.TierOne, 0f), "100 hit: a 20 echo");
Eq(30, R.EchoDamage(100, R.TierOne, 0.10f), "+10% from the gear: 30");
Eq(40, R.EchoDamage(100, R.TierThree, 0f), "from the Moon Lord: 40");
Eq(1, R.EchoDamage(1, R.TierOne, 0f), "an echo is never zero");
Eq(1, R.EchoTargetsFor(R.TierOne), "one foe at the Awakening");
Eq(2, R.EchoTargetsFor(R.TierTwo), "two from Plantera");
Eq(2, R.EchoTargetsFor(R.TierThree), "still two from the Moon Lord");
Eq(1, R.EchoesFor(R.TierOne, 0), "alone, the struck foe takes the echo itself");
Eq(1, R.EchoesFor(R.TierThree, 0), "...at every tier: a lone boss takes one echo a hit");
Eq(1, R.EchoesFor(R.TierOne, 5), "a crowd at the Awakening: one echo");
Eq(2, R.EchoesFor(R.TierTwo, 5), "a crowd from Plantera: two");
Eq(1, R.EchoesFor(R.TierTwo, 1), "only one other foe: one echo");
True(R.EchoCooldownTicks >= 5, "a summon echoes at most a few times a second (a fast minion cannot flood it)");
Eq(400, R.EchoReach, "it leaps 25 tiles");

// --- THE LAST LIGHT: from the Moon Lord only ---------------------------------------------------
True(!R.NovaAtEnd(R.TierOne) && !R.NovaAtEnd(R.TierTwo) && R.NovaAtEnd(R.TierThree), "the last burst comes with the Moon Lord");
Eq(40, R.NovaDamage(40), "a full hit of that summon");
Eq(1, R.NovaDamage(0), "a burst is never zero");
True(R.MaxNovas >= 6 && R.MaxNovas <= 16, "a dozen bursts at most");

// --- THE FUSION BRANCH (step 2): what its cards quote ------------------------------------------
Near(1043, TicksToFill(5f, 5f, false, R.RallyingCryRate), "Rallying Cry: 15% faster (twenty seconds become about 17.4)");
Near(480, (int)Math.Round(R.MaxCommand / R.FillPerTick(5f, 5f, true, true, 1f, R.HeraldsMarkMult)), "Herald's Mark: the marked foe x2.5 (eight seconds)");
Eq(R.FillPerTick(5f, 5f, true, true, 1f), R.FillPerTick(5f, 5f, true, true, 1f, R.MarkedMult), "the short form is the x2 one");
Eq(R.FillPerTick(5f, 5f, true, false, 1f), R.FillPerTick(5f, 5f, true, true, 1f, 0.5f), "a mark never fills slower than no mark");
Eq(1, R.BranchSlot, "each Host node: one slot");
Eq(0.10f, R.JudgmentBonus, "Judgment: 10% more on the marked foe");
Eq(60, R.BrightHaloTicks, "Bright Halo: a second longer");
Eq(0.10f, R.EchoBaseExtra(true), "Deep Echo: 10% more of the hit");
Eq(0f, R.EchoBaseExtra(false), "without it: the tier's own");
Eq(30, R.EchoDamage(100, R.TierOne, R.EchoBaseExtra(true)), "Deep Echo: a 100 hit echoes 30");
Eq(50, R.EchoDamage(100, R.TierThree, R.EchoBaseExtra(true)), "...50 from the Moon Lord");
Eq(640, R.EchoReachFor(true), "Far Echo: 40 tiles");
Eq(400, R.EchoReachFor(false), "...25 without it");
Eq(720, R.RestFor(R.TierOne, true), "Short Vigil: the key rests 3 seconds less (12 s)");
Eq(420, R.RestFor(R.TierThree, true), "...7 s from the Moon Lord");
// The accessories (step 4): the Warlord's Banner cuts the rest by 2 s, never under 3 s.
Eq(120, R.BannerRestCutTicks, "the Banner: the key rests 2 seconds less");
Eq(780, R.RestFor(R.TierOne, false, R.BannerRestCutTicks), "...13 s instead of 15");
Eq(600, R.RestFor(R.TierOne, true, R.BannerRestCutTicks), "...10 s with Short Vigil");
Eq(300, R.RestFor(R.TierThree, true, R.BannerRestCutTicks), "...5 s from the Moon Lord with both");
Eq(900, R.RestFor(R.TierOne, false, 0), "no gear: the rest stays whole");
Eq(900, R.RestFor(R.TierOne, false, -60), "a negative cut never lengthens it");
Eq(180, R.RestFor(R.TierThree, true, 10000), "never under 3 seconds, whatever the gear cuts");
Eq(0.30f, R.AscensionBonusFor(R.TierOne, true), "Exaltation: 10% more (+30%)");
Eq(0.40f, R.AscensionBonusFor(R.TierThree, true), "...+40% from the Moon Lord");
Eq(180, R.FadingGloryTicks, "Fading Glory: 3 seconds...");
Eq(0.10f, R.FadingGloryBonus, "...10% harder");
Eq(2, R.EchoTargetsFor(R.TierOne, true), "Choir of Echoes: two foes from the Awakening");
Eq(3, R.EchoTargetsFor(R.TierTwo, true), "...three from Plantera");
Eq(3, R.EchoesFor(R.TierThree, 5, true), "a crowd from Plantera with the Choir: three echoes");
Eq(1, R.EchoesFor(R.TierThree, 0, true), "a lone foe: still one");
True(R.EchoTargetsFor(R.TierThree, true) <= R.MaxEchoTargets, "the search keeps every foe an echo can leap to");
Eq(5, R.EchoCooldownFor(true), "Endless Chorus: twice as often");
Eq(10, R.EchoCooldownFor(false), "...every 10 ticks without it");
True(!R.NovaAtEnd(R.TierOne, false) && R.NovaAtEnd(R.TierOne, true), "First Light: the Last Light at the Awakening");
Eq(0.5f, R.NovaShareFor(R.TierOne, true), "...at half strength");
Eq(0.5f, R.NovaShareFor(R.TierTwo, true), "...after Plantera too");
Eq(1f, R.NovaShareFor(R.TierThree, true), "...whole from the Moon Lord");
Eq(1f, R.NovaShareFor(R.TierThree, false), "the Moon Lord's own Last Light is whole");
Eq(0f, R.NovaShareFor(R.TierTwo, false), "no Last Light before the Moon Lord without First Light");
Eq(20, R.NovaDamage(40, 0.5f), "a half burst of a 40 summon: 20");

// --- ETERNAL HOST: half a second a kill, three seconds at most, a quarter of a bar ------------------
Eq(30, R.HostExtension(0), "a kill: half a second");
Eq(30, R.HostExtension(150), "the sixth kill: the last half second");
Eq(0, R.HostExtension(180), "three seconds more at most");
Eq(10, R.HostExtension(170), "it never passes the cap");
Eq(25f, R.EternalHostCommand, "it ends leaving Command at a quarter");
True(R.EternalHostCommand < R.MaxCommand, "...never ready at once");

Console.WriteLine("Ascension rules OK.");
'@ | Set-Content -Path (Join-Path $tempRoot "Program.cs") -Encoding UTF8

    dotnet run --project (Join-Path $tempRoot "AscensionTest.csproj")
    if ($LASTEXITCODE -ne 0) { throw "The Ascension rules failed (see above)." }
}
finally {
    Remove-Item -Recurse -Force $tempRoot -ErrorAction SilentlyContinue
}

Write-Host "Ascension rules smoke test passed."
