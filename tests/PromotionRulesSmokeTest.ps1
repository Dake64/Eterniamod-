$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$servicePath = Join-Path $repoRoot "Content\Progression\ClassPromotionRules.cs"
$soulIdPath = Join-Path $repoRoot "Content\Souls\SoulId.cs"
$releasePath = Join-Path $repoRoot "Content\Progression\ReleaseState.cs"

if (!(Test-Path $servicePath)) {
    throw "Missing required source file: $servicePath"
}

$tempRoot = Join-Path ([System.IO.Path]::GetTempPath()) ("eternia-promotion-test-" + [System.Guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $tempRoot | Out-Null

try {
    $programPath = Join-Path $tempRoot "Program.cs"
    $projectPath = Join-Path $tempRoot "PromotionRulesSmokeTest.csproj"

    @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <Compile Include="$soulIdPath" Link="SoulId.cs" />
    <Compile Include="$servicePath" Link="ClassPromotionRules.cs" />
    <Compile Include="$releasePath" Link="ReleaseState.cs" />
  </ItemGroup>
</Project>
"@ | Set-Content -Path $projectPath -Encoding UTF8

    @'
using Eternia.Content.Progression;
using Eternia.Content.Souls;

static void AssertEqual(string expected, string actual, string scenario)
{
    if (!string.Equals(expected, actual, StringComparison.Ordinal))
    {
        throw new Exception($"{scenario}: expected '{expected}', got '{actual}'");
    }
}

var none = ClassAffinitySnapshot.Empty;

AssertEqual("None", ClassPromotionRules.ResolveSubclass(SoulId.None, hardMode: false, none), "no soul");
AssertEqual("None", ClassPromotionRules.ResolveSubclass(SoulId.Empty, hardMode: false, none), "empty soul");

AssertEqual("Warrior", ClassPromotionRules.ResolveSubclass(SoulId.Warrior, hardMode: false, none), "warrior base");
AssertEqual("Mage", ClassPromotionRules.ResolveSubclass(SoulId.Mage, hardMode: false, none), "mage base");
AssertEqual("Ranger", ClassPromotionRules.ResolveSubclass(SoulId.Ranger, hardMode: false, none), "ranger base");
AssertEqual("Summoner", ClassPromotionRules.ResolveSubclass(SoulId.Summoner, hardMode: false, none), "summoner base");

AssertEqual("Warrior", ClassPromotionRules.ResolveSubclass(SoulId.Warrior, hardMode: true, none), "warrior hardmode with no affinity");
AssertEqual("Mage", ClassPromotionRules.ResolveSubclass(SoulId.Mage, hardMode: true, none), "mage hardmode with no affinity");
AssertEqual("Ranger", ClassPromotionRules.ResolveSubclass(SoulId.Ranger, hardMode: true, none), "ranger hardmode with no affinity");
AssertEqual("Summoner", ClassPromotionRules.ResolveSubclass(SoulId.Summoner, hardMode: true, none), "summoner hardmode with no affinity");

AssertEqual(
    "Fighter",
    ClassPromotionRules.ResolveSubclass(
        SoulId.Warrior,
        hardMode: true,
        none with { ComboAffinity = 3 }),
    "warrior combo promotion");

AssertEqual(
    "Cursed Mage",
    ClassPromotionRules.ResolveSubclass(
        SoulId.Mage,
        hardMode: true,
        none with { CurseAffinity = 4 }),
    "mage curse promotion");

AssertEqual(
    "Archer",
    ClassPromotionRules.ResolveSubclass(
        SoulId.Ranger,
        hardMode: true,
        none with { BowAffinity = 2 }),
    "ranger bow promotion");

// 2026-09-19: the Infinity path is the Infinity Mage's again; the Necromancer is a MAGE
// subclass with a route of its own, Shadow (moved from the Summoner's tree).
AssertEqual(
    "Infinity Mage",
    ClassPromotionRules.ResolveSubclass(
        SoulId.Mage,
        hardMode: true,
        none with { InfinityAffinity = 5 }),
    "mage infinity promotion (Infinity Mage)");

// 2026-12-12 (D-061): a subclass still being built is closed -- no promotion into it, no lock
// on it, its affinity counts for nothing -- until ReleaseState lists it. The Necromancer is the
// example: Shadow leads to it only once it is finished.
bool necroOpen = ReleaseState.IsFinished("Necromancer");

AssertEqual(
    necroOpen ? "Necromancer" : "Mage",
    ClassPromotionRules.ResolveSubclass(
        SoulId.Mage,
        hardMode: true,
        none with { ShadowAffinity = 5 }),
    "mage shadow promotion (Necromancer only once finished)");

AssertEqual(
    necroOpen ? "Shadow" : "Curse",
    ClassPromotionRules.GetDominantAffinityName(
        SoulId.Mage,
        none with { CurseAffinity = 5, ShadowAffinity = 6 }),
    "mage dominant affinity name (a closed Shadow does not count)");

// Every promotion of every Soul: reachable through its own affinity exactly when finished.
foreach (var pair in ClassPromotionRules.PromotionAffinity)
{
    bool open = ReleaseState.IsFinished(pair.Key);

    if (ClassPromotionRules.IsPromotionOpen(pair.Key) != open || ClassPromotionRules.IsAffinityOpen(pair.Value) != open)
    {
        throw new Exception($"{pair.Key} / {pair.Value}: open should follow ReleaseState ({open})");
    }
}

foreach (SoulId soul in new[] { SoulId.Warrior, SoulId.Mage, SoulId.Ranger, SoulId.Summoner })
{
    foreach (string promotion in ClassPromotionRules.PromotionsFor(soul))
    {
        if (!ClassPromotionRules.PromotionAffinity.ContainsKey(promotion))
        {
            throw new Exception($"{promotion} has no affinity in PromotionAffinity");
        }

        bool open = ReleaseState.IsFinished(promotion);

        AssertEqual(
            open ? promotion : "None",
            ClassPromotionRules.SanitizeLockedPromotion(soul, promotion),
            $"a saved lock on {promotion} (finished: {open})");

        if (!open)
        {
            AssertEqual(
                ClassPromotionRules.GetBaseClassName(soul),
                ClassPromotionRules.ResolveSubclass(soul, hardMode: true, none, lockedPromotion: promotion),
                $"a lock on the closed {promotion} is ignored");
        }
    }
}

if (ReleaseState.IsFinished("Berserker") == false)
{
    AssertEqual(
        "Warrior",
        ClassPromotionRules.ResolveSubclass(
            SoulId.Warrior,
            hardMode: true,
            none with { RageAffinity = 9 }),
        "a closed Rage alone promotes no one");

    AssertEqual(
        "Guardian",
        ClassPromotionRules.ResolveSubclass(
            SoulId.Warrior,
            hardMode: true,
            none with { RageAffinity = 9, DefenseAffinity = 1 }),
        "a closed Rage loses to any finished branch");
}

AssertEqual(
    "Beast Tamer",
    ClassPromotionRules.ResolveSubclass(
        SoulId.Summoner,
        hardMode: true,
        none with { BeastAffinity = 5, ShadowAffinity = 50 }),
    "summoner ignores Shadow (it is the Mage's now)");

AssertEqual(
    "Beast",
    ClassPromotionRules.GetDominantAffinityName(
        SoulId.Summoner,
        none with { BeastAffinity = 5, ShadowAffinity = 50 }),
    "summoner dominant affinity name ignores Shadow");

if (ClassPromotionRules.GetDominantAffinityValue(
    SoulId.Summoner,
    none with { ShadowAffinity = 5 }) != 0)
{
    throw new Exception("summoner dominant affinity value: Shadow must not count, expected 0");
}

AssertEqual(
    "None",
    ClassPromotionRules.GetDominantAffinityName(
        SoulId.Mage,
        none),
    "empty dominant affinity name");

if (ClassPromotionRules.GetDominantAffinityValue(SoulId.Mage, none) != 0)
{
    throw new Exception("empty dominant affinity value: expected 0");
}

AssertEqual(
    "Warrior",
    ClassPromotionRules.ResolveSubclass(
        SoulId.Warrior,
        hardMode: false,
        none with { BleedAffinity = 5 },
        lockedPromotion: "Swordsman"),
    "locked warrior promotion ignored before hardmode");

AssertEqual(
    "Swordsman",
    ClassPromotionRules.ResolveSubclass(
        SoulId.Warrior,
        hardMode: true,
        none with { ComboAffinity = 10 },
        lockedPromotion: "Swordsman"),
    "locked warrior promotion overrides later dominant affinity");

AssertEqual(
    "Fighter",
    ClassPromotionRules.ResolveSubclass(
        SoulId.Warrior,
        hardMode: true,
        none with { ComboAffinity = 10 },
        lockedPromotion: "Necromancer"),
    "invalid locked promotion ignored for active soul");

Console.WriteLine("Promotion rules smoke test passed.");
'@ | Set-Content -Path $programPath -Encoding UTF8

    dotnet run --project $projectPath

    if ($LASTEXITCODE -ne 0) {
        throw "Promotion rules smoke test executable failed with exit code $LASTEXITCODE."
    }
}
finally {
    if (Test-Path $tempRoot) {
        Remove-Item -LiteralPath $tempRoot -Recurse -Force
    }
}
