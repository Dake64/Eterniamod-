$ErrorActionPreference = "Stop"

# The subclasses whose signature mechanic used to have no HUD (Arcane Bard, Advanced Summoner,
# Yoyo Master -- the Infinity Mage until 2026-09-19, when its Overflow became a well that fills,
# InfinityOverflowUI; the Beast Tamer until 2026-12-08, when its bar took on the PRIMAL FORM,
# BeastTamerUI; and the Tech Summoner until 2026-12-09, when its Power Core became SCRAP and the
# suit's PLATES, TechSummonerUI) show a resource bar, like the other subclasses already do.
# One consolidated ModSystem surfaces the three. This pins that bar to its source, and pins the
# Infinity Mage, the Beast Tamer and the Tech Summoner OUT of it: two readouts of one resource
# would sit on top of each other (the Beast Tamer's and the Tech Summoner's did).

$repoRoot = Split-Path -Parent $PSScriptRoot
$ui = Join-Path $repoRoot "Content\UI\SubclassResourceUI.cs"

if (-not (Test-Path $ui)) {
    throw "Missing Content\UI\SubclassResourceUI.cs (HUD bars for the 5 mechanics)."
}

$src = Get-Content -Raw $ui

# It draws a bar as an interface layer (same pattern as the other resource UIs).
if ($src -notmatch "ModifyInterfaceLayers" -or
    $src -notmatch "DrawFloatingResourceBar" -or
    $src -notmatch "ShouldDraw(PlayerUI|WorldOverlay)") {
    throw "SubclassResourceUI should draw a resource bar via ModifyInterfaceLayers/DrawFloatingResourceBar."
}

# A resource bar must never print a keybind. Players rebind the skill key, so a hardcoded
# letter ("Q: ROAR") silently goes stale and lies to everyone who changed it.
$uiRoot = Join-Path (Split-Path -Parent $PSScriptRoot) "Content\UI"

Get-ChildItem -File $uiRoot -Filter "*.cs" | ForEach-Object {
    $body = ($(Get-Content -Raw $_.FullName) -split "`n" |
        Where-Object { $_ -notmatch '^\s*//' }) -join "`n"

    # Key names are 1-2 characters ("Q: EXECUTE"), which is what distinguishes a keybind
    # prompt from a legitimate label plus value ("RAGE: 42").
    if ($body -match '"[A-Z0-9]{1,2}:\s') {
        throw ("$($_.Name) hardcodes a keybind in UI text. Show the resource value instead; " +
            "the ready state is already conveyed by the gauge itself.")
    }
}

# It must surface each of the five mechanics (active check + resource field).
foreach ($token in @(
    "IsActiveArcaneBard", "Crescendo",
    "IsActiveYoyoMaster", "precisionStacks")) {
    if ($src -notmatch [regex]::Escape($token)) {
        throw "SubclassResourceUI should surface '$token'."
    }
}

# The Infinity Mage draws its own well (InfinityOverflowUI): the generic bar must not draw it too.
if ($src -match "IsActiveInfinityMage") {
    throw "SubclassResourceUI must not draw the Infinity Mage: its Overflow is the well in InfinityOverflowUI."
}

# The Beast Tamer draws its own bar (BeastTamerUI: Ferocity, then the PRIMAL FORM and its time).
if ($src -match "IsActiveBeastTamer") {
    throw "SubclassResourceUI must not draw the Beast Tamer: BeastTamerUI draws its bar (D-053 step 4)."
}
$beastUi = Get-Content -Raw (Join-Path $uiRoot "BeastTamerUI.cs")
foreach ($token in @("IsActiveBeastTamer", "ShouldDrawWorldOverlay", "GaugeArt.Paw", "beast.Ferocity", "beast.InForm", '"PRIMAL FORM"')) {
    if ($beastUi -notmatch [regex]::Escape($token)) {
        throw "BeastTamerUI should draw the Beast Tamer's bar ('$token')."
    }
}

# The Tech Summoner draws its own bar too (TechSummonerUI: SCRAP, ASSEMBLE READY, the suit's PLATES).
if ($src -match "IsActiveTechSummoner") {
    throw "SubclassResourceUI must not draw the Tech Summoner: TechSummonerUI draws its bar (D-054 step 1)."
}
$techUi = Get-Content -Raw (Join-Path $uiRoot "TechSummonerUI.cs")
foreach ($token in @("IsActiveTechSummoner", "ShouldDrawWorldOverlay", "GaugeArt.Gear", "tech.Scrap", "tech.Suited", '"PLATES"', '"ASSEMBLE"')) {
    if ($techUi -notmatch [regex]::Escape($token)) {
        throw "TechSummonerUI should draw the Tech Summoner's bar ('$token')."
    }
}


# The Advanced Summoner's Command was drawn twice until 2026-12-26, a flat bar of its own and this one on
# top of it: its crown (AdvancedSummonerUI) is the only one.
if ($src -match "IsActiveAdvancedSummoner") {
    throw "SubclassResourceUI must not draw the Advanced Summoner: AdvancedSummonerUI draws its crown (D-086)."
}

Write-Host "Subclass resource UI source smoke test passed."
