$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$contentRoot = Join-Path $repoRoot "Content"

$sourceFiles = Get-ChildItem -Path $contentRoot -Recurse -File -Filter *.cs
$joinedSource = ($sourceFiles | ForEach-Object { Get-Content -Raw $_.FullName }) -join "`n"

if ($joinedSource -cmatch '"Eternia/') {
    throw "Texture paths should use the canonical mod name prefix ETERNIA/, not Eternia/."
}

$violation = Get-Content -Raw (Join-Path $contentRoot "Buffs\SoulViolationDebuff.cs")

foreach ($pair in @(
    @{Name="SoulViolationDebuff"; Content=$violation})) {
    if ($pair.Content -notmatch 'override string Texture =>' -or
        $pair.Content -notmatch '"ETERNIA/Content/Buffs/SoulLessDebuff"') {
        throw "$($pair.Name) should reuse the existing SoulLessDebuff texture through an uppercase ETERNIA/ resource path."
    }
}

$subclassLocked = Get-Content -Raw (Join-Path $contentRoot "Items\Weapons\Promotion\SubclassLockedItem.cs")
if ($subclassLocked -notmatch 'public override string Texture => TexturePath') {
    throw "Promotion weapons should inherit a Texture override from SubclassLockedItem."
}

Get-ChildItem -Path (Join-Path $contentRoot "Items\Weapons\Promotion") -File -Filter *.cs |
    Where-Object { $_.Name -notin @("SubclassLockedItem.cs", "SubclassLockHelper.cs") } |
    ForEach-Object {
        $content = Get-Content -Raw $_.FullName

        if ($content -notmatch 'protected override string TexturePath =>') {
            throw "$($_.Name) should provide TexturePath because promotion weapons currently reuse existing sprites."
        }

        if ($content -notmatch '"ETERNIA/Content/Items/') {
            throw "$($_.Name) should point TexturePath at a canonical ETERNIA/ item texture."
        }
    }

$yoyoProjectile = Get-Content -Raw (Join-Path $contentRoot "Projectiles\Promotion\PracticeYoyoProjectile.cs")
if ($yoyoProjectile -notmatch 'override string Texture =>' -or
    $yoyoProjectile -notmatch '"ETERNIA/Content/Items/Weapons/Fighter/TrainingGauntlet"') {
    throw "PracticeYoyoProjectile should reuse an existing texture through an explicit ETERNIA/ Texture override."
}

# The whips, the minions and the drone bolt each have their own sheet beside the class now
# (tools/gen_whips.ps1, tools/gen_summons.ps1); no summon may fall back to the class Soul icon
# or to another projectile's texture. SummonSpriteSourceSmokeTest checks the sheets themselves.
foreach ($folder in @("Projectiles\Summoner", "Projectiles\Necromancer")) {
    Get-ChildItem -Path (Join-Path $contentRoot $folder) -File -Filter *.cs | ForEach-Object {
        $content = Get-Content -Raw $_.FullName
        if ($content -match 'override\s+string\s+Texture\s*=>') {
            throw "$($_.Name) overrides Texture; every summon draws its own sheet beside the class."
        }
    }
}

[regex]::Matches($joinedSource, '"ETERNIA/Content/[^"]+"') |
    ForEach-Object {
        $resourcePath =
            $_.Value.Trim('"').Substring("ETERNIA/".Length)

        # A literal ending in "/" is a FOLDER the code completes at runtime (CrimsonSlash builds
        # "Slashes/" + style). The folder must exist and hold sprites; which sprites is the job
        # of the test that knows what gets appended (SwordSlashSpriteSourceSmokeTest).
        if ($resourcePath.EndsWith("/")) {
            $dirPath = Join-Path $repoRoot $resourcePath.TrimEnd('/')
            if (-not (Test-Path $dirPath -PathType Container)) {
                throw "Texture folder prefix points at a missing folder: $($_.Value)."
            }
            if (-not (Get-ChildItem $dirPath -Filter *.png)) {
                throw "Texture folder prefix points at a folder with no sprites: $($_.Value)."
            }
            return
        }

        $pngPath =
            Join-Path $repoRoot ($resourcePath + ".png")

        if (-not (Test-Path $pngPath)) {
            throw "Texture override points at missing resource: $($_.Value)."
        }
    }

Write-Host "Resource texture path source smoke test passed."
