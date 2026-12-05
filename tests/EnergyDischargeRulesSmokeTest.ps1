$ErrorActionPreference = "Stop"

# THE DISCHARGE'S RULES (2026-12-05, D-051; docs/energy-gunner-discharge.md). The owner, four rounds
# of /grill-me ("si a todo" x3, "siii esta bien"): the Energy Gunner's heat is SPENT, not ridden --
# every shot stores its damage in the heat, the class skill lets it all out as a ray, holding the
# heat gives fire rate only, and from Plantera a Discharge at the red line is an Overload.
#
# Compiles Content/Progression/EnergyDischargeRules.cs alone (no Terraria types) and runs its rules.

$repoRoot = Split-Path -Parent $PSScriptRoot
$rulesPath = Join-Path $repoRoot "Content\Progression\EnergyDischargeRules.cs"
if (!(Test-Path $rulesPath)) { throw "Missing Content\Progression\EnergyDischargeRules.cs." }
$rules = Get-Content -Raw $rulesPath
if ($rules -match 'using Terraria|using Microsoft') { throw "EnergyDischargeRules must stay free of Terraria and XNA types (this test compiles it alone)." }

# The tiers it mirrors are MechanicTier's.
$tier = Get-Content -Raw (Join-Path $repoRoot "Content\Progression\MechanicTier.cs")
foreach ($pair in @(@("TierOne", "Awakened"), @("TierTwo", "Deepened"), @("TierThree", "Perfected"))) {
    $mine = [regex]::Match($rules, "public const int $($pair[0]) = (\d+);").Groups[1].Value
    $theirs = [regex]::Match($tier, "public const int $($pair[1]) = (\d+);").Groups[1].Value
    if ($mine -eq "" -or $mine -ne $theirs) { throw "EnergyDischargeRules.$($pair[0]) ($mine) must equal MechanicTier.$($pair[1]) ($theirs)." }
}

$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("eternia-discharge-test-" + [System.Guid]::NewGuid().ToString("N"))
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
    <Compile Include="$rulesPath" Link="EnergyDischargeRules.cs" />
  </ItemGroup>
</Project>
"@ | Set-Content -Path (Join-Path $tempRoot "DischargeTest.csproj") -Encoding UTF8

    @'
using Eternia.Content.Progression;
using R = Eternia.Content.Progression.EnergyDischargeRules;

static void Eq(float expected, float actual, string scenario)
{
    if (Math.Abs(expected - actual) > 0.001f) throw new Exception($"{scenario}: expected {expected}, got {actual}");
}

static void True(bool condition, string scenario)
{
    if (!condition) throw new Exception(scenario);
}

// --- THE KEY: from 30% heat --------------------------------------------------------------------
True(!R.Ready(29.9f, R.ReadyPercent), "29.9% heat: not yet");
True(R.Ready(30f, R.ReadyPercent), "30% heat: the Discharge is ready");
Eq(30f, R.ReadyPercent, "the Discharge needs 30%");

// --- What it pays: a share of what the heat stored --------------------------------------------
Eq(300f, R.Total(1000f, 50f, R.TierOne, 0f, R.RedLinePercent, R.OverloadMult), "1000 stored: the ray pays 300");
Eq(360f, R.Total(1000f, 50f, R.TierOne, 0.2f, R.RedLinePercent, R.OverloadMult), "+20% Discharge power: 360");
Eq(300f, R.Total(1000f, 50f, R.TierOne, -5f, R.RedLinePercent, R.OverloadMult), "a negative power never takes from it");
Eq(0f, R.Total(0f, 80f, R.TierTwo, 0.5f, R.RedLinePercent, R.OverloadMult), "nothing stored: nothing to pay");
True(R.Share > 0f && R.Share < 1f, "it pays back a SHARE (what was fired already hit once)");

// --- THE RED LINE: an Overload, from Plantera only ---------------------------------------------
True(!R.IsOverload(95f, R.TierOne, R.RedLinePercent), "at the Awakening there is no red line");
True(R.IsOverload(90f, R.TierTwo, R.RedLinePercent), "from Plantera, 90% is the red line");
True(!R.IsOverload(89.9f, R.TierTwo, R.RedLinePercent), "...and 89.9% is not");
True(R.IsOverload(87f, R.TierTwo, 85f), "a node can lower the line to 85%");
Eq(450f, R.Total(1000f, 95f, R.TierTwo, 0f, R.RedLinePercent, R.OverloadMult), "an Overload pays x1.5");
Eq(300f, R.Total(1000f, 95f, R.TierOne, 0f, R.RedLinePercent, R.OverloadMult), "...but not before Plantera");
Eq(1.5f, R.OverloadMult, "the Overload is x1.5");
True(R.RedLinePercent > R.CriticalPercent, "the red line sits above the critical zone");

// --- The ray: a second, a second and a half from the Moon Lord; a strike every 10 ticks ---------
Eq(60, R.RayTicksFor(R.TierOne, 1f), "a second");
Eq(60, R.RayTicksFor(R.TierTwo, 1f), "a second after Plantera too");
Eq(90, R.RayTicksFor(R.TierThree, 1f), "a second and a half after the Moon Lord");
Eq(80, R.RayTicksFor(R.TierOne, 4f / 3f), "a third longer with a node");
Eq(6, R.StrikesIn(60), "six strikes in a second");
Eq(50, R.PerStrike(300f, 60), "300 over six strikes: 50 each");
Eq(1, R.PerStrike(1f, 60), "a strike is never zero");
True(R.RayTicks % R.HitTicks == 0 && R.PerfectedRayTicks % R.HitTicks == 0, "the strikes divide the ray evenly (the whole total lands)");
True(!R.Sweeps(R.TierTwo) && R.Sweeps(R.TierThree), "the ray follows the cursor from the Moon Lord");

// --- HOLDING the heat gives little: fire rate only (D-018) ---------------------------------------
Eq(0f, R.FireRateBonus(39f, R.HotPercent), "below the hot zone: nothing");
Eq(0.05f, R.FireRateBonus(40f, R.HotPercent), "hot: +5% fire rate");
Eq(0.10f, R.FireRateBonus(75f, R.HotPercent), "critical: +10% fire rate");
Eq(0.05f, R.FireRateBonus(32f, 30f), "a node can open the hot zone at 30%");
True(R.CriticalFireRate <= 0.10f, "holding the heat never gives more than +10% fire rate");

// --- THE OVERHEAT: it locks, then learns to vent ----------------------------------------------
Eq(0.30f, R.ReleaseAt(R.TierOne), "locked until 30% at the Awakening");
Eq(0.60f, R.ReleaseAt(R.TierTwo), "freed at 60% after Plantera");
Eq(0.40f, R.ReleaseAt(R.TierThree), "vents to 40% after the Moon Lord");
True(R.Seizes(R.TierOne) && R.Seizes(R.TierTwo) && !R.Seizes(R.TierThree), "from the Moon Lord an overheat never locks");

// --- What the heat stored cools with it --------------------------------------------------------
Eq(500f, R.StoredAfterCooling(1000f, 80f, 40f), "half the heat gone: half the store gone");
Eq(0f, R.StoredAfterCooling(1000f, 80f, 0f), "cold: nothing stored");
Eq(1000f, R.StoredAfterCooling(1000f, 40f, 80f), "never more than it held");

// --- The Overload's burning line ---------------------------------------------------------------
True(R.ScorchTicks >= 120 && R.ScorchShare < 0.5f, "the line burns a while, for a little");

Console.WriteLine("Discharge rules OK.");
'@ | Set-Content -Path (Join-Path $tempRoot "Program.cs") -Encoding UTF8

    dotnet run --project (Join-Path $tempRoot "DischargeTest.csproj")
    if ($LASTEXITCODE -ne 0) { throw "The Discharge rules failed (see above)." }
}
finally {
    Remove-Item -Recurse -Force $tempRoot -ErrorAction SilentlyContinue
}

Write-Host "Discharge rules smoke test passed."
