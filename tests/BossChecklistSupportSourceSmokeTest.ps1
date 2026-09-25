$ErrorActionPreference = "Stop"

# BOSS CHECKLIST, SOFTLY (0.4, item 6 of the owner's list). If Boss Checklist is loaded, both
# Prototypes go into its log through its Mod.Call -- found by name, no reference, every argument
# a plain type or a delegate, any fault logged and swallowed -- so Eternia loads and plays the
# same without it. The downed flag it reads is the WORLD's memory (EterniaDownedBosses): set on
# the authority when the boss falls, saved with the world, sent with the world data.

$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    return Get-Content -Raw $path
}

$support = Read-File (Join-Path $repoRoot "Content\Systems\BossChecklistSupport.cs")
$downed  = Read-File (Join-Path $repoRoot "Content\Systems\EterniaDownedBosses.cs")
$boss    = Read-File (Join-Path $repoRoot "Content\NPCs\Bosses\PrototypeBoss.cs")
$build   = Read-File (Join-Path $repoRoot "build.txt")
$hjson   = Read-File (Join-Path $repoRoot "en-US.hjson")

# --- 1. Soft: found by name, never referenced, never allowed to break the load -------------------
if ($build -match '(?im)^\s*(modReferences|weakReferences)\s*=.*BossChecklist') { throw "Boss Checklist must not be a build reference (soft integration: TryGetMod only)." }
if ($support -match '(?m)^using BossChecklist') { throw "No using of Boss Checklist's namespace: the integration is by Mod.Call alone." }
if ($support -notmatch 'if \(!ModLoader\.TryGetMod\("BossChecklist", out Mod bossChecklist\)\)\s*\{\s*return;') { throw "BossChecklistSupport must look Boss Checklist up by name and return quietly when it is not there." }
if ($support -notmatch 'public override void PostSetupContent\(\)') { throw "The log is filled in PostSetupContent (every mod's content exists by then)." }
if ($support -notmatch 'try\s*\{[\s\S]+?\}\s*catch \(Exception e\)\s*\{\s*Mod\.Logger\.Warn\(') { throw "A fault on Boss Checklist's side is logged and swallowed, never thrown into the load." }

# --- 2. Both Prototypes, in the Codex's order, with the world's flag and their summon item -------
if ($support -notmatch 'public const float Prototype01Progression = 6\.5f;' -or $support -notmatch 'public const float Prototype02Progression = 8\.5f;') { throw "Prototype-01 sits between Deerclops (6) and the Wall (7); Prototype-02 between Queen Slime (8) and the Twins (9)." }
if ($support -notmatch 'nameof\(Prototype01\),\s*Prototype01Progression,\s*\(\) => EterniaDownedBosses\.DownedPrototype01,\s*ModContent\.NPCType<Prototype01>\(\),\s*ModContent\.ItemType<CorruptedSoulCore>\(\),') { throw "Prototype-01 is logged with its progression, the world's flag, its NPC and the Corrupted Soul Core." }
if ($support -notmatch 'nameof\(Prototype02\),\s*Prototype02Progression,\s*\(\) => EterniaDownedBosses\.DownedPrototype02,\s*ModContent\.NPCType<Prototype02>\(\),\s*ModContent\.ItemType<AwakenedSoulCore>\(\),') { throw "Prototype-02 is logged with its progression, the world's flag, its NPC and the Awakened Soul Core." }
if ($support -notmatch 'bossChecklist\.Call\(\s*"LogBoss",\s*Mod,\s*name,\s*progression,\s*downed,\s*npcType,') { throw "The call is Boss Checklist's LogBoss with its positional arguments in order." }
if ($support -notmatch '\["spawnItems"\] = spawnItem,' -or $support -notmatch '\["spawnInfo"\] = spawnInfo,') { throw "The extra info carries the summon item and the summon text." }
if ($support -notmatch 'Language\.GetOrRegister\(\$"Mods\.\{Mod\.Name\}\.BossChecklist\.\{name\}\.SpawnInfo", \(\) => fallback\)') { throw "The summon text is a LocalizedText from the mod's own file, with the literal as its default." }

# --- 3. The world's memory ------------------------------------------------------------------
foreach ($pin in @(
    'public static bool DownedPrototype01;', 'public static bool DownedPrototype02;',
    'public override void OnWorldLoad\(\)', 'public override void OnWorldUnload\(\)',
    'public override void SaveWorldData\(TagCompound tag\)', 'public override void LoadWorldData\(TagCompound tag\)',
    'DownedPrototype01 = tag\.GetBool\("DownedPrototype01"\);', 'DownedPrototype02 = tag\.GetBool\("DownedPrototype02"\);',
    'public override void NetSend\(BinaryWriter writer\)', 'public override void NetReceive\(BinaryReader reader\)')) {
    if ($downed -notmatch $pin) { throw "EterniaDownedBosses is missing: $pin" }
}
$mark = [regex]::Match($downed, 'public static void MarkBeaten\(int npcType\)([\s\S]+?)\n        \}').Groups[1].Value
if ($mark -notmatch 'if \(npcType == ModContent\.NPCType<Prototype01>\(\)\)\s*\{\s*DownedPrototype01 = true;' -or $mark -notmatch 'if \(Main\.netMode == NetmodeID\.Server\)\s*\{\s*NetMessage\.SendData\(MessageID\.WorldData\);') { throw "MarkBeaten sets the flag for the boss that fell and sends the world data from the server." }
if ($boss -notmatch 'public override void OnKill\(\) => Systems\.EterniaDownedBosses\.MarkBeaten\(Type\);') { throw "PrototypeBoss.OnKill must mark the world's flag." }

# --- 4. The summon texts are in the localization file (block or flat, tML rewrites it) -----------
foreach ($name in @('Prototype01', 'Prototype02')) {
    $inBlock = $hjson -match "(?ms)BossChecklist:\s*\{[^}]*$name\.SpawnInfo:\s*Use a"
    $flat = $hjson -match "BossChecklist\.$name\.SpawnInfo:\s*Use a"
    if (-not ($inBlock -or $flat)) { throw "en-US.hjson is missing Mods.ETERNIA.BossChecklist.$name.SpawnInfo." }
}

Write-Host "Boss Checklist support source smoke test passed."
