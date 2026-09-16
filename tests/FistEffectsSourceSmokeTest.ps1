$ErrorActionPreference = "Stop"

# A fist's secondary effect must LAND. Owner, 2026-09-13: "no veo que envenene el Thornfist
# Gauntlets" -- the jungle fists poisoned through AddBuff, and vanilla marks the jungle's own
# creatures immune to Poisoned. Every fist now inflicts through FistEffects.Inflict, which lifts
# the immunity first (the Warrior's bleed rule) and, online, asks the server to do the same.
# (2026-09-14: the signatures pass moved Ichor and lifesteal off Luminite / Eternal Fury and
# gave the Prospector's Gauntlets Midas, so 7 fists inflict a debuff now, and no two the same.)

$repoRoot = Split-Path -Parent $PSScriptRoot
$fistDir = Join-Path $repoRoot "Content\Items\Weapons\Fighter"

$effects = Get-Content -Raw (Join-Path $fistDir "FistEffects.cs")
$mod = Get-Content -Raw (Join-Path $repoRoot "ETERNIA.cs")

# --- 1. No fist applies a debuff by hand any more --------------------------------------------

$inflicting = 0
foreach ($file in Get-ChildItem -Path $fistDir -Filter "*.cs") {
    if ($file.Name -eq "FistEffects.cs") { continue }
    $src = Get-Content -Raw $file.FullName
    if ($src -match 'target\.AddBuff\(') {
        throw "$($file.BaseName) applies a debuff with target.AddBuff; route it through FistEffects.Inflict so immunity is lifted."
    }
    if ($src -match 'FistEffects\.Inflict\(target, BuffID\.\w+, \d+\)') { $inflicting++ }
}
if ($inflicting -lt 7) { throw "Expected at least 7 fists with a FistEffects.Inflict debuff (Thornfist, Molten, Mythril, Nightfall, Plaguebringer, Eternal Fury, Prospectors); found $inflicting." }

# --- 2. Inflict lifts the immunity before applying, quietly online, and tells the server ----

$inflict = [regex]::Match($effects, "public static void Inflict\(NPC target, int buff, int ticks\)(.*?)\n        \}", 'Singleline').Groups[1].Value
if ([string]::IsNullOrEmpty($inflict)) { throw "FistEffects needs Inflict(target, buff, ticks)." }
if ($inflict.IndexOf("target.buffImmune[buff] = false;") -lt 0 -or $inflict.IndexOf("target.buffImmune[buff] = false;") -gt $inflict.IndexOf("target.AddBuff(")) {
    throw "Inflict must lift target.buffImmune[buff] BEFORE AddBuff, or the jungle stays immune to the jungle fists."
}
if ($inflict -notmatch 'quiet: Main\.netMode == NetmodeID\.MultiplayerClient') {
    throw "On a multiplayer client Inflict must AddBuff quietly (the packet asks the server)."
}
if ($inflict -notmatch 'EterniaMessageType\.InflictDebuff' -or $inflict -notmatch 'packet\.Send\(\);') {
    throw "On a multiplayer client Inflict must send an InflictDebuff packet."
}

# --- 3. The server lifts the immunity too, and clamps what a client sends ----------------------

$receive = [regex]::Match($effects, "public static void Receive\(int target, int buff, int ticks\)(.*?)\n        \}", 'Singleline').Groups[1].Value
if ($receive -notmatch 'npc\.buffImmune\[buff\] = false;' -or $receive -notmatch 'npc\.AddBuff\(buff, System\.Math\.Clamp\(ticks, 1, 60 \* 60\)\)') {
    throw "FistEffects.Receive must lift the immunity on the server and clamp the duration."
}
if ($receive -notmatch 'buff >= BuffLoader\.BuffCount') { throw "Receive must reject a buff id outside the loaded range." }
if ($mod -notmatch 'case EterniaMessageType\.InflictDebuff:' -or $mod -notmatch 'FistEffects\.Receive\(target, buff, ticks\)') {
    throw "HandlePacket must route InflictDebuff to FistEffects.Receive on the server."
}

Write-Host "Fist effects source smoke test passed ($inflicting fists inflict through FistEffects)."
