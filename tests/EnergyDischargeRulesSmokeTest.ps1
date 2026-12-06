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
Eq(300f, R.Total(1000f, 0f, false, R.OverloadMult), "1000 stored: the ray pays 300");
Eq(360f, R.Total(1000f, 0.2f, false, R.OverloadMult), "+20% Discharge power: 360");
Eq(300f, R.Total(1000f, -5f, false, R.OverloadMult), "a negative power never takes from it");
Eq(0f, R.Total(0f, 0.5f, true, R.OverloadMult), "nothing stored: nothing to pay");
True(R.Share > 0f && R.Share < 1f, "it pays back a SHARE (what was fired already hit once)");

// --- THE RED LINE: an Overload, from Plantera only ---------------------------------------------
True(!R.IsOverload(95f, R.TierOne, R.RedLinePercent), "at the Awakening there is no red line");
True(R.IsOverload(90f, R.TierTwo, R.RedLinePercent), "from Plantera, 90% is the red line");
True(!R.IsOverload(89.9f, R.TierTwo, R.RedLinePercent), "...and 89.9% is not");
True(R.IsOverload(87f, R.TierTwo, R.RedZonePercent), "Red Zone lowers the line to 85%");
Eq(450f, R.Total(1000f, 0f, R.IsOverload(95f, R.TierTwo, R.RedLinePercent), R.OverloadMult), "an Overload pays x1.5");
Eq(300f, R.Total(1000f, 0f, R.IsOverload(95f, R.TierOne, R.RedLinePercent), R.OverloadMult), "...but not before Plantera");
Eq(525f, R.Total(1000f, 0f, true, R.OverloadCoilMult), "Overload Coil: x1.75");
Eq(630f, R.Total(1000f, 0.2f, true, R.OverloadCoilMult), "the gear's power and the Overload multiply");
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

// --- THE ENERGY BRANCH: the numbers its cards quote (step 2) ------------------------------------
Eq(60, R.HeatSinkDelayTicks, "Heat Sink: the heat waits a second more");
Eq(25f, R.CapacitorReadyPercent, "Capacitor: ready from 25%");
True(R.CapacitorReadyPercent < R.ReadyPercent, "...which is sooner than 30%");
Eq(4f / 3f, R.FocusedLensWidth, "Focused Lens: a third wider");
Eq(1.15f, R.ThermalFeedbackHeat, "Thermal Feedback: shots heat 15% more");
Eq(30f, R.OverclockHotPercent, "Overclock: the hot zone from 30%");
Eq(20f, R.ExpandedCoreHeat, "Expanded Core: +20 max heat");
Eq(240, R.ScorchBurnTicks, "Scorch: four seconds on fire");
Eq(15f, R.AfterglowPercent, "Afterglow: the Discharge leaves 15%");
True(R.AfterglowPercent < R.ReadyPercent && R.AfterglowPercent < R.CapacitorReadyPercent, "Afterglow never leaves the next Discharge ready at once");
Eq(80, R.RayTicksFor(R.TierOne, R.LongExposureLength), "Long Exposure: 80 ticks at the Awakening");
Eq(120, R.RayTicksFor(R.TierThree, R.LongExposureLength), "...and 120 after the Moon Lord");
Eq(0.10f, R.ChainReactionHeat, "Chain Reaction: a kill gives back 10% heat");
Eq(85f, R.RedZonePercent, "Red Zone: the red line from 85%");
Eq(1.75f, R.OverloadCoilMult, "Overload Coil: x1.75");
Eq(180, R.LingeringChargeTicks, "Lingering Charge: 3 seconds");
Eq(0.15f, R.LingeringChargeDamage, "...15% harder");
Eq(2f, R.BurningGroundMult, "Burning Ground: twice");
Eq(0.10f, R.PressureValveShare, "Pressure Valve: a tenth of what the heat held");
True(R.PressureValveRadius >= 160f && R.PressureValveRadius <= 320f, "...on the foes NEAR you (10-20 tiles)");
Eq(0.40f, R.TwinCoilsShare, "Twin Coils: 40% of a strike");

// The overheat with the branch: Emergency Vent frees the weapon 25% sooner (counted from the top);
// Refractory Lining burns a third less.
Eq(0.475f, R.ReleaseFor(R.TierOne, true), "Emergency Vent at the Awakening: freed at 47.5%, not 30%");
Eq(0.70f, R.ReleaseFor(R.TierTwo, true), "...and at 70%, not 60%, after Plantera");
Eq(0.40f, R.ReleaseFor(R.TierThree, true), "after the Moon Lord it never locked: the vent stays at 40%");
Eq(0.30f, R.ReleaseFor(R.TierOne, false), "without the node: the same as before");
Eq(30, R.BurnFor(false), "an overheat burns 30");
Eq(20, R.BurnFor(true), "Refractory Lining: 20");

// --- THE ARMOUR (step 3): what the sets move, and the floors ------------------------------------
Eq(20f, R.ReadyFor(R.ReadyPercent, 10f), "Coilwright: ready from 20%");
Eq(15f, R.ReadyFor(R.CapacitorReadyPercent, 10f), "...15% with Capacitor");
Eq(10f, R.ReadyFor(R.ReadyPercent, 90f), "never below the 10% floor");
Eq(30f, R.ReadyFor(R.ReadyPercent, -5f), "a negative drop never raises it");
Eq(80f, R.RedLineFor(R.RedLinePercent, 10f), "the Fusion Exo: the red line from 80%");
Eq(75f, R.RedLineFor(R.RedZonePercent, 10f), "...75% with Red Zone");
Eq(R.CriticalPercent, R.RedLineFor(R.RedLinePercent, 50f), "the red line never drops into the critical zone");
Eq(750f, R.StoredAfterCooling(1000f, 80f, 40f, 0.5f), "Coilwright: half the heat gone, a quarter of the store gone");
Eq(500f, R.StoredAfterCooling(1000f, 80f, 40f, 0f), "without it: half");
Eq(0f, R.StoredAfterCooling(1000f, 80f, 0f, 0.5f), "cold, it holds nothing all the same");
Eq(950f, R.StoredAfterCooling(1000f, 80f, 40f, 5f), "the keep is capped at 90% (it can never hold all of it)");

Console.WriteLine("Discharge rules OK.");
'@ | Set-Content -Path (Join-Path $tempRoot "Program.cs") -Encoding UTF8

    dotnet run --project (Join-Path $tempRoot "DischargeTest.csproj")
    if ($LASTEXITCODE -ne 0) { throw "The Discharge rules failed (see above)." }
}
finally {
    Remove-Item -Recurse -Force $tempRoot -ErrorAction SilentlyContinue
}

Write-Host "Discharge rules smoke test passed."
