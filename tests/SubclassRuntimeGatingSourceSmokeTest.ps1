$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$contentRoot = Join-Path $repoRoot "Content"

$elementalist = Get-Content -Raw (Join-Path $contentRoot "Players\ElementalistPlayer.cs")
$virtuoso = Get-Content -Raw (Join-Path $contentRoot "Players\VirtuosoPlayer.cs")
$cursedMage = Get-Content -Raw (Join-Path $contentRoot "Players\CursedMagePlayer.cs")
$archer = Get-Content -Raw (Join-Path $contentRoot "Players\ArcherPlayer.cs")
$energyGunner = Get-Content -Raw (Join-Path $contentRoot "Players\EnergyShooterPlayer.cs")
$berserker = Get-Content -Raw (Join-Path $contentRoot "Players\BerserkerPlayer.cs")
$berserkerSkill = Get-Content -Raw (Join-Path $contentRoot "Players\BerserkerSkillPlayer.cs")
$fighter = Get-Content -Raw (Join-Path $contentRoot "Players\FighterPlayer.cs")
$guardian = Get-Content -Raw (Join-Path $contentRoot "Players\GuardianPlayer.cs")
$gunner = Get-Content -Raw (Join-Path $contentRoot "Players\GunnerPlayer.cs")
$necromancer = Get-Content -Raw (Join-Path $contentRoot "Players\NecromancerPlayer.cs")
$stunner = Get-Content -Raw (Join-Path $contentRoot "Players\StunnerPlayer.cs")
$swordsman = Get-Content -Raw (Join-Path $contentRoot "Players\SwordsmanPlayer.cs")
$yoyoMaster = Get-Content -Raw (Join-Path $contentRoot "Players\YoyoMasterPlayer.cs")
$baseClass = Get-Content -Raw (Join-Path $contentRoot "Players\BaseClassPlayer.cs")
$subclassEffects = Get-Content -Raw (Join-Path $contentRoot "Players\SubclassEffectsPlayer.cs")
$fighterProjectile = Get-Content -Raw (Join-Path $contentRoot "Projectiles\FighterPunchProjectile.cs")
$subclassLockHelper = Get-Content -Raw (Join-Path $contentRoot "Items\Weapons\Promotion\SubclassLockHelper.cs")

if ($elementalist -notmatch "public bool IsActiveElementalist\(") {
    throw "ElementalistPlayer should expose IsActiveElementalist so delayed projectiles can verify subclass ownership."
}

$activeElementalist = [regex]::Match(
    $elementalist,
    'public bool IsActiveElementalist\([\s\S]+?\n\s*}',
    [System.Text.RegularExpressions.RegexOptions]::Singleline).Value

if ($activeElementalist -notmatch "GetModPlayer<EterniaPlayer>\(\)" -or
    $activeElementalist -notmatch "HasClassSoul" -or
    $activeElementalist -notmatch "(Active|Effective)Soul == SoulId\.Mage") {
    throw "ElementalistPlayer.IsActiveElementalist should require an equipped Mage class Soul, not only a subclass name."
}

foreach ($method in @("GainCharge", "GainMastery")) {
    $pattern = "public bool $method[\s\S]*?if \(!IsActiveElementalist\(\)\)"

    if ($elementalist -notmatch $pattern) {
        throw "ElementalistPlayer.$method should refuse progression when the player is not Elementalist."
    }
}

foreach ($projectileName in @(
    "FireBoltProjectile.cs",
    "IceBoltProjectile.cs",
    "LightningBoltProjectile.cs")) {
    $projectile = Get-Content -Raw (Join-Path $contentRoot "Projectiles\$projectileName")

    if ($projectile -notmatch "if \(!elementalist\.IsActiveElementalist\(\)\)") {
        throw "$projectileName should stop OnHitNPC subclass effects when the owner is no longer Elementalist."
    }

    if ($projectile -match "elementalist\.(FireAffinity|WaterAffinity|WindAffinity|EarthAffinity)\+\+") {
        throw "$projectileName should use ElementalistPlayer.GainMastery instead of mutating mastery fields directly."
    }
}

$elementalStaff = Get-Content -Raw (Join-Path $contentRoot "Items\Weapons\Magic\ElementalApprenticeStaff.cs")
if ($elementalStaff -match "elementalist\.(FireAffinity|WaterAffinity|WindAffinity|EarthAffinity)\+\+") {
    throw "ElementalApprenticeStaff should use ElementalistPlayer.GainMastery instead of mutating mastery fields directly."
}

if ($virtuoso -notmatch "public bool IsActiveVirtuoso\(") {
    throw "VirtuosoPlayer should centralize runtime subclass checks."
}

$activeVirtuoso = [regex]::Match(
    $virtuoso,
    'public bool IsActiveVirtuoso\([\s\S]+?\n\s*}',
    [System.Text.RegularExpressions.RegexOptions]::Singleline).Value

if ($activeVirtuoso -notmatch "GetModPlayer<EterniaPlayer>\(\)" -or
    $activeVirtuoso -notmatch "HasClassSoul" -or
    $activeVirtuoso -notmatch "(Active|Effective)Soul == SoulId\.Ranger") {
    throw "VirtuosoPlayer.IsActiveVirtuoso should require an equipped Ranger class Soul, not only a subclass name."
}

foreach ($method in @("ModifyWeaponDamage", "PostUpdateRunSpeeds")) {
    $pattern = "override .* $method[\s\S]*?if \(!IsActiveVirtuoso\(\)\)"

    if ($virtuoso -notmatch $pattern) {
        throw "VirtuosoPlayer.$method should verify active Virtuoso before applying temporary buffs."
    }
}

if ($cursedMage -notmatch "public bool IsActiveCursedMage\(") {
    throw "CursedMagePlayer should expose IsActiveCursedMage for projectile and resource gating."
}

$activeCursedMage = [regex]::Match(
    $cursedMage,
    'public bool IsActiveCursedMage\([\s\S]+?\n\s*}',
    [System.Text.RegularExpressions.RegexOptions]::Singleline).Value

if ($activeCursedMage -notmatch "GetModPlayer<EterniaPlayer>\(\)" -or
    $activeCursedMage -notmatch "HasClassSoul" -or
    $activeCursedMage -notmatch "(Active|Effective)Soul == SoulId\.Mage") {
    throw "CursedMagePlayer.IsActiveCursedMage should require an equipped Mage class Soul, not only a subclass name."
}

foreach ($check in @(
    @{
        Name="ArcherPlayer"
        Content=$archer
        Helper="IsActiveArcher"
        Soul="Ranger"
        Methods=@("PostUpdate", "CanUseItem", "ModifyWeaponDamage", "ModifyWeaponCrit", "ModifyShootStats", "OnHitNPCWithProj", "OnHurt")
    },
    @{
        Name="EnergyShooterPlayer"
        Content=$energyGunner
        Helper="IsActiveEnergyGunner"
        Soul="Ranger"
        Methods=@("PostUpdate", "CanUseItem", "ModifyWeaponDamage", "UseSpeedMultiplier", "OnHitNPCWithProj")
    },
    @{
        Name="BerserkerPlayer"
        Content=$berserker
        Helper="IsActiveBerserker"
        Soul="Warrior"
        Methods=@("PostUpdateEquips", "PostUpdate", "OnHitNPCWithItem", "OnHitNPCWithProj", "OnHurt")
    })) {
    if ($check.Content -notmatch "public bool $($check.Helper)\(") {
        throw "$($check.Name) should expose $($check.Helper) for runtime subclass checks."
    }

    $helperBody = [regex]::Match(
        $check.Content,
        "public bool $($check.Helper)\([\s\S]+?\n\s*}",
        [System.Text.RegularExpressions.RegexOptions]::Singleline).Value

    if ($helperBody -notmatch "GetModPlayer<EterniaPlayer>\(\)" -or
        $helperBody -notmatch "HasClassSoul" -or
        $helperBody -notmatch "(Active|Effective)Soul == SoulId\.$($check.Soul)") {
        throw "$($check.Name).$($check.Helper) should require an equipped $($check.Soul) class Soul, not only a subclass name."
    }

    foreach ($method in $check.Methods) {
        $methodBody = [regex]::Match(
            $check.Content,
            "(override .* $method|public .* $method)\([\s\S]+?\n\s*}",
            [System.Text.RegularExpressions.RegexOptions]::Singleline).Value

        if ($methodBody -notmatch "!$($check.Helper)\(\)") {
            throw "$($check.Name).$method should gate behavior with $($check.Helper)()."
        }
    }
}

if ($berserkerSkill -notmatch "GetModPlayer<BerserkerPlayer>\(\)\.IsActiveBerserker\(\)") {
    throw "BerserkerSkillPlayer should use BerserkerPlayer.IsActiveBerserker so the skill also requires an equipped Warrior Soul."
}

foreach ($check in @(
    @{
        Name="GuardianPlayer"
        Content=$guardian
        Helper="IsActiveGuardian"
        Soul="Warrior"
        Methods=@("ResetEffects", "OnHurt")
    },
    @{
        Name="GunnerPlayer"
        Content=$gunner
        Helper="IsActiveGunner"
        Soul="Ranger"
        Methods=@("PostUpdate", "ModifyShootStats", "ModifyWeaponCrit", "UseSpeedMultiplier", "OnHitNPCWithProj")
    },
    @{
        Name="NecromancerPlayer"
        Content=$necromancer
        Helper="IsActiveNecromancer"
        Soul="Mage"
        Methods=@("PostUpdate")
    },
    @{
        Name="StunnerPlayer"
        Content=$stunner
        Helper="IsActiveStunner"
        Soul="Warrior"
        Methods=@("PostUpdate", "ModifyHitNPCWithItem", "OnHitNPCWithItem")
    },
    @{
        Name="SwordsmanPlayer"
        Content=$swordsman
        Helper="IsActiveSwordsman"
        Soul="Warrior"
        Methods=@("OnHitNPCWithItem")
    },
    @{
        Name="YoyoMasterPlayer"
        Content=$yoyoMaster
        Helper="IsActiveYoyoMaster"
        Soul="Warrior"
        Methods=@("PostUpdate", "ModifyHitNPCWithProj")
    })) {
    if ($check.Content -notmatch "public bool $($check.Helper)\(") {
        throw "$($check.Name) should expose $($check.Helper) for runtime subclass checks."
    }

    $helperBody = [regex]::Match(
        $check.Content,
        "public bool $($check.Helper)\([\s\S]+?\n\s*}",
        [System.Text.RegularExpressions.RegexOptions]::Singleline).Value

    if ($helperBody -notmatch "GetModPlayer<EterniaPlayer>\(\)" -or
        $helperBody -notmatch "HasClassSoul" -or
        $helperBody -notmatch "(Active|Effective)Soul == SoulId\.$($check.Soul)") {
        throw "$($check.Name).$($check.Helper) should require an equipped $($check.Soul) class Soul, not only a subclass name."
    }

    foreach ($method in $check.Methods) {
        $methodBody = [regex]::Match(
            $check.Content,
            "(override .* $method|public .* $method)\([\s\S]+?\n\s*}",
            [System.Text.RegularExpressions.RegexOptions]::Singleline).Value

        if ($methodBody -notmatch "!$($check.Helper)\(\)") {
            throw "$($check.Name).$method should gate behavior with $($check.Helper)()."
        }
    }
}

# FighterPlayer: the Combo is Warrior-wide -- it builds pre-hardmode AND its passive branch
# works on it there (2026-09-16: the points sunk into the branch to become a Peleador used to
# do nothing until the Wall), so the counter AND the payoff gate on IsActiveWarrior; only the
# Remate and the deepening are the promoted Fighter's. IsActiveWarrior carries the
# equipped-Warrior-Soul requirement.
$fighterWarriorBody = [regex]::Match(
    $fighter,
    "public bool IsActiveWarrior\([\s\S]+?\n\s*}",
    [System.Text.RegularExpressions.RegexOptions]::Singleline).Value

if ($fighterWarriorBody -notmatch "GetModPlayer<EterniaPlayer>\(\)" -or
    $fighterWarriorBody -notmatch "HasClassSoul" -or
    $fighterWarriorBody -notmatch "(Active|Effective)Soul == SoulId\.Warrior") {
    throw "FighterPlayer.IsActiveWarrior should require an equipped Warrior class Soul."
}

if ($fighter -notmatch 'public bool IsActiveFighter\(' -or
    $fighter -notmatch 'CurrentSubclass ==\s*"Fighter"') {
    throw "FighterPlayer.IsActiveFighter should add the Fighter subclass on top of IsActiveWarrior."
}

foreach ($m in @("PostUpdate", "AddCombo")) {
    $body = [regex]::Match(
        $fighter,
        "(override .* $m|public .* $m)\([\s\S]+?\n\s*}",
        [System.Text.RegularExpressions.RegexOptions]::Singleline).Value

    if ($body -notmatch "!IsActiveWarrior\(\)") {
        throw "FighterPlayer.$m (Combo counter) should gate on IsActiveWarrior (it builds pre-hardmode)."
    }
}

$comboMult = [regex]::Match(
    $fighter,
    "public .* GetComboMultiplier\([\s\S]+?\n\s*}",
    [System.Text.RegularExpressions.RegexOptions]::Singleline).Value

$comboMultBody = [regex]::Match(
    $fighter,
    "public float GetComboMultiplier\(\)[\s\S]+?return 1f \+ Combo \* perCombo;").Value

if ($comboMult -notmatch "!IsActiveWarrior\(\)" -or
    [string]::IsNullOrEmpty($comboMultBody) -or $comboMultBody -match "IsActiveFighter") {
    throw "FighterPlayer.GetComboMultiplier works for any Warrior (the branch pays before the promotion): gate on IsActiveWarrior, not IsActiveFighter."
}

if ($fighterProjectile -notmatch "GetModPlayer<FighterPlayer>\(\)" -or
    $fighterProjectile -notmatch "fighterPlayer\.IsActiveWarrior\(\)") {
    throw "FighterPunchProjectile should gate its punch/combo logic with FighterPlayer.IsActiveWarrior() (works pre-hardmode)."
}

if ($subclassLockHelper -notmatch "GetModPlayer<EterniaPlayer>\(\)" -or
    $subclassLockHelper -notmatch "HasClassSoul" -or
    $subclassLockHelper -notmatch "ClassPromotionRules\.IsPromotionForSoul") {
    throw "SubclassLockHelper.PlayerHasSubclass should require an active class Soul that owns the requested promotion."
}

if ($baseClass -notmatch "private bool IsActiveBaseClass\(SoulId expectedSoul,\s*string expectedSubclass\)") {
    throw "BaseClassPlayer should centralize base class runtime checks through IsActiveBaseClass."
}

foreach ($base in @(
    @{ Soul="Warrior"; Subclass="Warrior" },
    @{ Soul="Mage"; Subclass="Mage" },
    @{ Soul="Ranger"; Subclass="Ranger" },
    @{ Soul="Summoner"; Subclass="Summoner" })) {
    $pattern = "IsActiveBaseClass\(SoulId\.$($base.Soul),\s*`"$($base.Subclass)`"\)"

    if ($baseClass -notmatch $pattern) {
        throw "BaseClassPlayer should gate $($base.Subclass) resources/effects with an equipped $($base.Soul) Soul."
    }
}

if ($subclassEffects -notmatch "private bool IsActiveSubclass\(SoulId expectedSoul,\s*string expectedSubclass\)") {
    throw "SubclassEffectsPlayer should centralize promotion checks through IsActiveSubclass."
}

foreach ($promotion in @(
    @{ Soul="Warrior"; Subclass="Swordsman" },
    @{ Soul="Warrior"; Subclass="Fighter" },
    @{ Soul="Warrior"; Subclass="Guardian" },
    @{ Soul="Warrior"; Subclass="Yoyo Master" },
    @{ Soul="Warrior"; Subclass="Berserker" },
    @{ Soul="Warrior"; Subclass="Stunner" },
    @{ Soul="Ranger"; Subclass="Energy Gunner" },
    @{ Soul="Ranger"; Subclass="Archer" },
    @{ Soul="Ranger"; Subclass="Gunner" },
    @{ Soul="Ranger"; Subclass="Virtuoso" },
    @{ Soul="Mage"; Subclass="Elementalist" },
    @{ Soul="Mage"; Subclass="Cursed Mage" },
    @{ Soul="Mage"; Subclass="Infinity Mage" },
    @{ Soul="Mage"; Subclass="Arcane Bard" },
    @{ Soul="Mage"; Subclass="Necromancer" },
    @{ Soul="Summoner"; Subclass="Beast Tamer" },
    @{ Soul="Summoner"; Subclass="Advanced Summoner" },
    @{ Soul="Summoner"; Subclass="Tech Summoner" })) {
    $pattern = "IsActiveSubclass\(SoulId\.$($promotion.Soul),\s*`"$($promotion.Subclass)`"\)"

    if ($subclassEffects -notmatch $pattern) {
        throw "SubclassEffectsPlayer should gate $($promotion.Subclass) effects with an equipped $($promotion.Soul) Soul."
    }
}

Write-Host "Subclass runtime gating source smoke test passed."
