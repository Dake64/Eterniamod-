$ErrorActionPreference = "Stop"

# The Cursed Mage arsenal: 5 pre-hardmode + 7 hardmode weapons. Each is a CurseWeapon
# that runs on Cursed Energy (not mana): CanUseItem gates on energy, Shoot consumes it --
# and that is all a cast does. The hardmode ones built Corruption per cast until 2026-09-30
# (the owner: "las armas consumiran energia maldita y los accesorios te daran corrupcion"):
# what you wear carries it now. Damage rises tier to tier. None are subclass-locked. The numbers
# were checked against the other weapons on 2026-09-30, when each got its signature (MagicDps
# counts what a signature adds on one foe; CurseSignaturesSourceSmokeTest pins the signatures).

$repoRoot = Split-Path -Parent $PSScriptRoot
$m = Join-Path $repoRoot "Content\Items\Weapons\Magic"

# In progression order.
$line = @(
    @{ Name = "InitiatesGrimoire";     Dmg = 10  },
    @{ Name = "VoidRod";               Dmg = 20  },
    @{ Name = "ForbiddenTome";         Dmg = 16  },
    @{ Name = "EclipseStaff";          Dmg = 8   },  # rapid; low per-hit (7 until its rays took in the black sun, D-077)
    @{ Name = "AbyssalCodex";          Dmg = 41  },
    @{ Name = "GrimoireOfSin";         Dmg = 51  },
    @{ Name = "CursedStaff";           Dmg = 57  },
    @{ Name = "TomeOfTheAbyss";        Dmg = 64  },
    @{ Name = "DoomOrb";               Dmg = 32  },  # three bites a cast
    @{ Name = "BookOfCollapse";        Dmg = 80  },
    @{ Name = "ScepterOfTheEnd";       Dmg = 105 },
    @{ Name = "NecronomiconOfEternia"; Dmg = 130 }
)

foreach ($entry in $line) {
    $path = Join-Path $m "$($entry.Name).cs"
    if (!(Test-Path $path)) {
        throw "Missing curse weapon '$($entry.Name)'."
    }

    $c = Get-Content -Raw $path

    if ($c -notmatch ":\s*CurseWeapon") {
        throw "$($entry.Name) should extend CurseWeapon."
    }
    if ($c -notmatch "public override int EnergyCost =>") {
        throw "$($entry.Name) should declare an EnergyCost."
    }
    if ($c -notmatch "CreateRecipe\(\)") {
        throw "$($entry.Name) should be craftable."
    }
    if ($c -match "SubclassLockHelper" -or $c -match "SubclassLockedItem") {
        throw "$($entry.Name) must NOT be subclass-locked (any Mage can use curse weapons)."
    }

    $dmg = [int][regex]::Match($c, "SetCurseDefaults\((\d+)").Groups[1].Value
    if ($dmg -ne $entry.Dmg) {
        throw "$($entry.Name) should do $($entry.Dmg) damage but does $dmg."
    }

    if ($c -match "CorruptionPerCast|AddTemporaryCorruption") {
        throw "$($entry.Name) builds Corruption: a curse weapon only spends Energy since 2026-09-30."
    }
}

# The promotion's tome and the Doom Orb's orb built it too (a point a cast, a point a hit).
foreach ($other in @("Content\Items\Weapons\Magic\CursedApprenticeTome.cs", "Content\Projectiles\CurseOrb.cs")) {
    if ((Get-Content -Raw (Join-Path $repoRoot $other)) -match "AddTemporaryCorruption|builds \d+ Corruption") {
        throw "$other builds Corruption: what you wear carries it now."
    }
}

# --- Base class enforces the two-resource contract ---------------------------
$base = Get-Content -Raw (Join-Path $m "CurseWeapon.cs")
# The cost is the discounted one since the curse family (2026-09-24): the Weak Curse takes a
# point off, never under one.
if ($base -notmatch "ConsumeEnergy\(cursed\.EnergyCostOf\(EnergyCost\)\)") {
    throw "CurseWeapon should consume Cursed Energy on cast."
}
if ($base -match "CorruptionPerCast|AddTemporaryCorruption|builds .* Corruption a cast") {
    throw "CurseWeapon must not build Corruption, nor print that it does: what you wear carries it (2026-09-30)."
}
if ($base -notmatch "CanUseItem" -or $base -notmatch "CursedEnergy >= cursed\.EnergyCostOf\(EnergyCost\)") {
    throw "CurseWeapon.CanUseItem should gate on Cursed Energy."
}
if ($base -notmatch "ModifyWeaponDamage" -or $base -notmatch "CorruptionDamageMultiplier") {
    throw "CurseWeapon should let damage scale with Corruption."
}

# --- Corruption scaling weapons ----------------------------------------------
$staff = Get-Content -Raw (Join-Path $m "CursedStaff.cs")
if ($staff -notmatch "corruption > 50") {
    throw "Cursed Staff should scale its damage past 50 corruption."
}
$collapse = Get-Content -Raw (Join-Path $m "BookOfCollapse.cs")
if ($collapse -notmatch "corruption > 150") {
    throw "Book of Collapse should spike past 150 corruption."
}
$necro = Get-Content -Raw (Join-Path $m "NecronomiconOfEternia.cs")
if ($necro -notmatch "BurstMultiplier => " -or $necro -notmatch "corruption \* 0\.004") {
    throw "The Necronomicon should scale with corruption and amplify Cursed Burst."
}

Write-Host "Curse arsenal source smoke test passed."
