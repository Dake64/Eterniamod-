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
Near(600, TicksToFill(5f, 5f, false, 1f), "a full army fills the bar in ten seconds");
Near(1200, TicksToFill(2f, 4f, false, 1f), "half the slots: twenty seconds");
Near(300, TicksToFill(5f, 5f, true, 1f), "on the marked foe: twice as fast");
Near(400, TicksToFill(5f, 5f, false, 1.5f), "+50% rate: two thirds of the time");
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
Eq(0.20f, R.DamageBonus, "the summons hit 20% harder");
Eq(600, R.RestTicks, "then the key rests ten seconds");
True(R.GrownScale > 1f && R.GrownScale <= 1.5f, "the summons grow, not balloon");

// --- THE ECHO: 30% of the hit, to one foe, two from Plantera; a lone foe takes it itself ---------
Eq(0.30f, R.EchoShare, "an echo carries 30%");
Eq(30, R.EchoDamage(100, 0f), "100 hit: a 30 echo");
Eq(40, R.EchoDamage(100, 0.10f), "+10% from the gear: 40");
Eq(1, R.EchoDamage(1, 0f), "an echo is never zero");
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

Console.WriteLine("Ascension rules OK.");
'@ | Set-Content -Path (Join-Path $tempRoot "Program.cs") -Encoding UTF8

    dotnet run --project (Join-Path $tempRoot "AscensionTest.csproj")
    if ($LASTEXITCODE -ne 0) { throw "The Ascension rules failed (see above)." }
}
finally {
    Remove-Item -Recurse -Force $tempRoot -ErrorAction SilentlyContinue
}

Write-Host "Ascension rules smoke test passed."
