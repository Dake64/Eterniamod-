$ErrorActionPreference = "Stop"

# The Bleed branch's back half (owner, 2026-09-13): "antes de ese estaba normal, costaba de menos
# a mas, y todos los que le siguen cuestan solo 1". The five generated path nodes after Merciless
# (Bleed Adept, Focus...) cost 1 for affinity alone. They are replaced by seven hand-authored
# Swordsman nodes, each read by code, and the cost never drops along the whole branch; the
# keystone is the summit.

$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    return Get-Content -Raw $path
}

$registry = Read-File (Join-Path $repoRoot "Content\Passives\PassiveRegistry.cs")
$skill    = Read-File (Join-Path $repoRoot "Content\Players\SwordsmanSkillPlayer.cs")
$sword    = Read-File (Join-Path $repoRoot "Content\Players\SwordsmanPlayer.cs")
$bleed    = Read-File (Join-Path $repoRoot "Content\Players\WarriorBleedPlayer.cs")
$slash    = Read-File (Join-Path $repoRoot "Content\Projectiles\Warrior\CrimsonSlash.cs")
$global   = Read-File (Join-Path $repoRoot "Content\NPCs\BleedGlobalNPC.cs")

# --- 1. Every Bleed node, in order, with its cost ------------------------------------------

$nodes = @()
foreach ($m in [regex]::Matches($registry, 'new PassiveNode\(\s*"([^"]+)",\s*"[^"]*",\s*(\d+),\s*"Bleed",\s*(\d+)', 'Singleline')) {
    $nodes += @{ Name = $m.Groups[1].Value; Cost = [int]$m.Groups[2].Value; Affinity = [int]$m.Groups[3].Value }
}

$expected = @("Sword Mastery", "Blood Flow", "Execution", "Hemorrhage", "Crimson Reaper", "Rupture", "Hemoplague",
    "Exsanguinate", "Bloodthirst", "Blood Tithe", "Open Veins", "Merciless",
    "Arterial Strike", "Clean Cut", "Executioner's Eye", "Bloodrush", "Blood Debt", "Wide Cut", "Deathmark")

if ($nodes.Count -ne $expected.Count) {
    throw "The Bleed branch should have $($expected.Count) hand-authored nodes (BranchTarget 20 minus the keystone, so no generated filler); found $($nodes.Count)."
}
for ($i = 0; $i -lt $expected.Count; $i++) {
    if ($nodes[$i].Name -ne $expected[$i]) { throw "Bleed node $($i + 1) should be '$($expected[$i])', found '$($nodes[$i].Name)'." }
}

# Costs never drop ("de menos a mas"), and the seven new ones climb 5 5 5 6 6 6 7.
for ($i = 1; $i -lt $nodes.Count; $i++) {
    if ($nodes[$i].Cost -lt $nodes[$i - 1].Cost) {
        throw "Bleed costs must never drop: '$($nodes[$i].Name)' costs $($nodes[$i].Cost) after '$($nodes[$i - 1].Name)' at $($nodes[$i - 1].Cost)."
    }
}
$tail = ($nodes[12..18] | ForEach-Object { $_.Cost }) -join " "
if ($tail -ne "5 5 5 6 6 6 7") {
    throw "The seven nodes after Merciless should cost 5 5 5 6 6 6 7; found $tail."
}

# --- 2. The keystone is the summit: one more than the node before it, never under 5 ---------

if ($registry -notmatch 'int keystoneCost =\s*System\.Math\.Max\(5, previousCost \+ 1\);') {
    throw "The keystone's cost should be Max(5, previous node's cost + 1), so an authored-to-the-end branch keeps climbing and a padded one keeps its 5."
}
if ($registry -notmatch 'previousCost = 1;') {
    throw "A generated path node still costs 1, and the keystone after it must know that."
}

# --- 3. Every new node is READ by code (a node nothing reads is a lie in the tooltip) --------

$reads = @{
    "Arterial Strike"   = @{ Src = $skill; P = 'HasActivePassive\("Arterial Strike"\)[\s\S]{0,120}executeDamage = \(int\)\(executeDamage \* 1\.3f\)' }
    "Clean Cut"         = @{ Src = $slash; P = 'HasActivePassive\("Clean Cut"\)[\s\S]{0,80}Projectile\.timeLeft = \(int\)\(Projectile\.timeLeft \* 1\.25f\)' }
    "Executioner's Eye" = @{ Src = $bleed; P = 'HasActivePassive\("Executioner\x27s Eye"\)[\s\S]{0,60}modifiers\.CritDamage \+= 0\.20f' }
    "Bloodrush"         = @{ Src = $sword; P = 'HasActivePassive\("Bloodrush"\)[\s\S]{0,80}Player\.moveSpeed \+= 0\.10f;[\s\S]{0,40}GetAttackSpeed\(DamageClass\.Melee\) \+= 0\.05f' }
    "Blood Debt"        = @{ Src = $skill; P = 'if \(bloodDebt && killedAny\)\s*\{\s*refund \+= 10;' }
    "Wide Cut"          = @{ Src = $skill; P = 'HasActivePassive\("Wide Cut"\)[\s\S]{0,40}radius \+= 64f' }
    "Deathmark"         = @{ Src = $skill; P = 'if \(deathmark && wasBleeding && !killed\)[\s\S]{0,80}DeathmarkTimer = 300' }
}
foreach ($name in $reads.Keys) {
    if ($reads[$name].Src -notmatch $reads[$name].P) { throw "The '$name' node must be applied by code: $($reads[$name].P)" }
}

# Executioner's Eye on BOTH hit paths (swing and slash); Deathmark read on both, before the
# bleeding gate (the mark outlives a short wound), with its timer ticking on the NPC.
if (([regex]::Matches($bleed, 'HasActivePassive\("Executioner\x27s Eye"\)')).Count -lt 2) {
    throw "Executioner's Eye must apply to the direct swing AND the thrown slash."
}
if (([regex]::Matches($bleed, 'ApplyDeathmark\(target, ref modifiers\);')).Count -lt 2) {
    throw "Deathmark must be read on both hit paths."
}
if ($global -notmatch 'public int DeathmarkTimer;' -or $global -notmatch 'if \(DeathmarkTimer > 0\)\s*\{\s*DeathmarkTimer--;') {
    throw "BleedGlobalNPC must carry and tick DeathmarkTimer."
}

# Bloodrush reads the income scan's count, which must be cleared when you stop being a Swordsman.
if ($sword -notmatch 'BleedingFromMyWounds = bleeding;' -or $sword -notmatch 'BleedingFromMyWounds = 0;') {
    throw "SwordsmanPlayer must publish (and clear) how many foes bleed from your wounds for Bloodrush."
}

Write-Host "Swordsman passive ladder source smoke test passed ($($nodes.Count) Bleed nodes, costs $(($nodes | ForEach-Object { $_.Cost }) -join ' '))."
