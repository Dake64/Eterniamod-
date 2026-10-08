$ErrorActionPreference = "Stop"

# THE WEAK POINTS' RULES (2026-10-07, the Gunslinger pass; docs/gunslinger-weak-points.md). The
# owner's design ("Mecánica principal: Weak Points"), then "bueno hazlo": the Gunslinger does not hit
# harder, it hits where it matters -- a point is a zone and a verb, the bullet's LINE decides, a point
# that acted scars, a boss is capped, and the class skill calls the shot.
#
# Compiles Content/Progression/WeakPointRules.cs alone (no Terraria types) and runs its rules.

$repoRoot = Split-Path -Parent $PSScriptRoot
$rulesPath = Join-Path $repoRoot "Content\Progression\WeakPointRules.cs"
if (!(Test-Path $rulesPath)) { throw "Missing Content\Progression\WeakPointRules.cs." }
$rules = Get-Content -Raw $rulesPath
if ($rules -match 'using Terraria|using Microsoft') { throw "WeakPointRules must stay free of Terraria and XNA types (this test compiles it alone)." }

# The tiers it mirrors are MechanicTier's.
$tier = Get-Content -Raw (Join-Path $repoRoot "Content\Progression\MechanicTier.cs")
foreach ($pair in @(@("TierOne", "Awakened"), @("TierTwo", "Deepened"), @("TierThree", "Perfected"))) {
    $mine = [regex]::Match($rules, "public const int $($pair[0]) = (\d+);").Groups[1].Value
    $theirs = [regex]::Match($tier, "public const int $($pair[1]) = (\d+);").Groups[1].Value
    if ($mine -eq "" -or $mine -ne $theirs) { throw "WeakPointRules.$($pair[0]) ($mine) must equal MechanicTier.$($pair[1]) ($theirs)." }
}

$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("eternia-weakpoints-test-" + [System.Guid]::NewGuid().ToString("N"))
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
    <Compile Include="$rulesPath" Link="WeakPointRules.cs" />
  </ItemGroup>
</Project>
"@ | Set-Content -Path (Join-Path $tempRoot "WeakPointsTest.csproj") -Encoding UTF8

    @'
using Eternia.Content.Progression;

static void Eq(float expected, float actual, string scenario)
{
    if (Math.Abs(expected - actual) > 0.0001f) throw new Exception($"{scenario}: expected {expected}, got {actual}");
}

static void True(bool condition, string scenario)
{
    if (!condition) throw new Exception(scenario);
}

// --- THE LINE DECIDES: the course carried on through the foe, not the first pixel ---------------
// A bullet flying right along y = 0 from x = 0 to x = 100; a point at x = 50.
True(WeakPointRules.LineCrosses(0, 0, 100, 0, 50, 10, 16) >= 0f, "a point 10 px off the course, radius 16: crossed");
True(WeakPointRules.LineCrosses(0, 0, 100, 0, 50, 20, 16) < 0f, "a point 20 px off the course, radius 16: missed");
Eq(0.5f, WeakPointRules.LineCrosses(0, 0, 100, 0, 50, 0, 16), "the closest approach is halfway");
True(WeakPointRules.LineCrosses(0, 0, 100, 0, -40, 0, 16) < 0f, "a point behind the shooter is never crossed");
True(WeakPointRules.LineCrosses(0, 0, 100, 0, 112, 0, 16) >= 0f, "the far side of the point still counts within its radius");
True(WeakPointRules.LineCrosses(5, 5, 5, 5, 5, 5, 16) >= 0f, "a still bullet on the point counts");
True(WeakPointRules.MinRadius >= 16f, "a point is two tiles across at least");

// --- A point that acted SCARS: fire rate never multiplies a verb ------------------------------
Eq(360, WeakPointRules.ScarFor(1f), "a scar is six seconds");
Eq(WeakPointRules.MinScarTicks, WeakPointRules.ScarFor(0.01f), "and never under two, whatever the gear takes off");

// --- The families ------------------------------------------------------------------------------
Eq(1f, WeakPointRules.FamilyMult(GunFamily.Pistol, 1, false), "a pistol: the verb in full");
Eq(1.5f, WeakPointRules.FamilyMult(GunFamily.Rifle, 1, false), "a rifle: half again as long");
Eq(0.5f, WeakPointRules.FamilyMult(GunFamily.Suppression, 1, false), "a hose: half");
Eq(1f, WeakPointRules.FamilyMult(GunFamily.Suppression, 1, true), "a hose's called shot: in full");
Eq(0.5f, WeakPointRules.FamilyMult(GunFamily.Shotgun, 2, false), "two pellets of a blast: half");
Eq(1.5f, WeakPointRules.FamilyMult(GunFamily.Shotgun, 3, false), "three pellets of a blast: POINT BLANK");
True(WeakPointRules.Classify(5, false) == GunFamily.Suppression, "a 5-tick gun is a hose (the Megashark, the Chain Gun)");
True(WeakPointRules.Classify(15, false) == GunFamily.Pistol, "a 15-tick gun is a pistol (the Handgun)");
True(WeakPointRules.Classify(36, false) == GunFamily.Rifle, "a 36-tick gun is a rifle (the Sniper Rifle)");
True(WeakPointRules.Classify(45, true) == GunFamily.Shotgun, "a shotgun is a shotgun, whatever its speed");

// --- DEAD EYE: the key's rest deepens ---------------------------------------------------------
Eq(600, WeakPointRules.RestFor(1, 0), "ten seconds at the Awakening");
Eq(480, WeakPointRules.RestFor(2, 0), "eight after Plantera");
Eq(360, WeakPointRules.RestFor(3, 0), "six after the Moon Lord");
Eq(240, WeakPointRules.RestFor(3, 10000), "never under four seconds, whatever the gear cuts (the called shot is damage)");

// --- THE DEAD EYE SHOT (the balance pass, tools\sim_gunslinger_weakpoints.ps1) --------------------
Eq(5f, WeakPointRules.CalledShotFor(1), "the called bullet hits five times as hard");
Eq(5f, WeakPointRules.CalledShotFor(2), "...after Plantera too (its rest is shorter)");
Eq(6f, WeakPointRules.CalledShotFor(3), "...six after the Moon Lord");

// --- The boss caps: a boss is never shattered, slowed or exposed like a common foe -------------
True(WeakPointRules.BossShatterShare <= WeakPointRules.ShatterShare / 2f, "a boss ignores at most half the defense share a common foe does");
True(WeakPointRules.BossCrippleSlow <= 0.10f, "a boss is slowed 10% at most");
True(WeakPointRules.BossExposeBonus <= 0.08f, "a boss is exposed +8% at most");
True(WeakPointRules.BossInterruptRest >= 1200, "Interrupt reaches a boss part once every 20 seconds at most");
True(WeakPointRules.BossInterruptCut < WeakPointRules.InterruptCut, "a boss loses less of its volley than a common foe its shots");

// --- The windows (Weak Point III) -------------------------------------------------------------
True(!WeakPointRules.IsCountershot(0), "a closed window is no countershot");
True(WeakPointRules.IsCountershot(WeakPointRules.ContraTicks), "the ring touches the point: the last ticks are the countershot");
True(!WeakPointRules.IsCountershot(WeakPointRules.ContraTicks + 1), "before the ring touches it, a plain interrupt");
True(WeakPointRules.ContraTicks < WeakPointRules.WindowTicks, "the countershot is the end of a window, not all of it");

// --- The Prototypes' Core Vent: it learns to cover itself ------------------------------------
Eq(1f, WeakPointRules.VentWindowShare(0), "the first vent: its whole window");
Eq(0.75f, WeakPointRules.VentWindowShare(1), "a vent cut once: a quarter shorter");
Eq(0.40f, WeakPointRules.VentWindowShare(9), "never under 40%");

// --- Expose is Weak Point II's -----------------------------------------------------------------
Eq(2, WeakPointRules.MinTierFor(WeakVerb.Expose, 1), "a head that exposes never shows before Plantera");
Eq(1, WeakPointRules.MinTierFor(WeakVerb.Shatter, 1), "Shatter is there from the Awakening");

// --- Every verb has its word and its own shape ------------------------------------------------
var shapes = new HashSet<string>();
foreach (WeakVerb v in Enum.GetValues(typeof(WeakVerb)))
{
    True(!string.IsNullOrEmpty(WeakPointRules.Word(v)), $"{v} has a word");
    string[] g = WeakPointRules.Glyph(v);
    True(g.Length == 5 && g.All(r => r.Length == 5), $"{v}'s glyph is five by five");
    True(shapes.Add(string.Join("|", g)), $"{v}'s glyph is its own (a verb reads without its colour)");
}

Console.WriteLine("Weak point rules OK.");
'@ | Set-Content -Path (Join-Path $tempRoot "Program.cs") -Encoding UTF8

    dotnet run --project (Join-Path $tempRoot "WeakPointsTest.csproj")
    if ($LASTEXITCODE -ne 0) { throw "The weak point rules failed (see above)." }
}
finally {
    Remove-Item -Recurse -Force $tempRoot -ErrorAction SilentlyContinue
}

Write-Host "Weak point rules smoke test passed."
