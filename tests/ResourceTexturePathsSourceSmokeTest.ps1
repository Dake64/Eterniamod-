$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$contentRoot = Join-Path $repoRoot "Content"

$sourceFiles = Get-ChildItem -Path $contentRoot -Recurse -File -Filter *.cs
$joinedSource = ($sourceFiles | ForEach-Object { Get-Content -Raw $_.FullName }) -join "`n"

if ($joinedSource -cmatch '"Eternia/') {
    throw "Texture paths should use the canonical mod name prefix ETERNIA/, not Eternia/."
}

# Every buff draws its own icon (tools/gen_buffs.ps1): the potion buffs used to inherit the
# Empty Soul, the minion buffs the Summoner Soul, and Soul Violation reused Soul Less.
Get-ChildItem -Path (Join-Path $contentRoot "Buffs") -File -Filter *.cs | ForEach-Object {
    if ((Get-Content -Raw $_.FullName) -match 'override\s+string\s+Texture\s*=>') {
        throw "$($_.Name) overrides Texture; every buff has its own icon beside the class."
    }
}

# The same for the items that carried real art nobody saw: the enemy souls, the Soul cores,
# the Prototype cores, Soul Alloy, Soul Ascension and Soul Reforge all had a PNG beside the
# class AND a Texture override pointing at a class Soul, so the placeholder won.
foreach ($shadowed in @("Items\Souls\EnemySoul.cs", "Items\Bosses\AwakenedSoulCore.cs", "Items\Bosses\CorruptedSoulCore.cs",
                        "Items\Materials\PrototypeCore.cs", "Items\Materials\RefinedPrototypeCore.cs", "Items\Materials\SoulAlloy.cs",
                        "Items\Souls\SoulAscension.cs", "Items\Souls\SoulReforge.cs",
                        "Items\Materials\TechMaterial.cs", "Items\Materials\DroneComponent.cs")) {
    if ((Get-Content -Raw (Join-Path $contentRoot $shadowed)) -match 'override\s+string\s+Texture\s*=>') {
        throw "$shadowed overrides Texture again; its own PNG beside the class would be shadowed by a placeholder."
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
            throw "$($_.Name) should provide TexturePath (SubclassLockedItem.Texture reads it)."
        }

        if ($content -notmatch '"ETERNIA/Content/Items/') {
            throw "$($_.Name) should point TexturePath at a canonical ETERNIA/ item texture."
        }

        # A promotion weapon with its own PNG beside it shows THAT PNG (2026-12-05): eight of them
        # had one and borrowed another texture anyway -- the Training Pistol, the Longbow, the
        # Resonant Crossbow and the Energy Sidearm showed the Ranger Soul, the Impact Mace a
        # shield, the Rage Cleaver and the Practice Yoyo the Fighter's gauntlet, the Arcane Focus
        # a staff -- so the drawings tools/gen_items.ps1 made for them were never seen.
        $own = Join-Path $_.DirectoryName ($_.BaseName + ".png")
        if ((Test-Path $own) -and $content -notmatch ('protected override string TexturePath =>\s*"ETERNIA/Content/Items/Weapons/Promotion/' + $_.BaseName + '"')) {
            throw "$($_.Name) has its own $($_.BaseName).png beside it, but TexturePath borrows another texture: the player never sees its drawing."
        }
    }

# The whips, the minions, every bolt and the Ranger's shots each have their own sheet beside
# the class now (tools/gen_whips.ps1, gen_summons.ps1, gen_bolts.ps1); no projectile in these
# folders may fall back to a class Soul icon or to another projectile's texture.
# SummonSpriteSourceSmokeTest and ProjectileSpriteSourceSmokeTest check the sheets themselves.
foreach ($folder in @("Projectiles\Summoner", "Projectiles\Necromancer", "Projectiles\Ranger", "Projectiles\Bosses", "Projectiles\Promotion")) {
    Get-ChildItem -Path (Join-Path $contentRoot $folder) -File -Filter *.cs | ForEach-Object {
        $content = Get-Content -Raw $_.FullName
        # What changes shape as it moves -- a ring of fire, flames on the ground -- is no sprite: it is
        # drawn cell by cell (ArtCells, D-077, 2026-12-23) and only NAMES a texture, because tModLoader
        # asks for one. It must never draw it.
        $preDraw = [regex]::Match($content, 'override bool PreDraw\([\s\S]*?\n        \}').Value
        $byCells = $preDraw -match 'ArtCells\.Begin\(\);' -and $preDraw -notmatch 'return true;|base\.PreDraw' -and $content -notmatch 'TextureAssets\.Projectile|ProjectileFx\.Draw'
        if ($content -match 'override\s+string\s+Texture\s*=>\s*"ETERNIA/Content/[^"]*/([A-Za-z0-9_]+)"' -and $Matches[1] -ne $_.BaseName -and -not ($byCells -and $Matches[1] -eq 'RuneCircle')) {
            throw "$($_.Name) borrows another texture ($($Matches[1])); every projectile here draws its own sprite (the boss slashes keep theirs under Warrior/Slashes, named after the class)."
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
