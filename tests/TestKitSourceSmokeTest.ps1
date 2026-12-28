$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot

# THE OWNER'S TEST COMMAND (D-101, 2026-12-27): /eternia kit <subclass> <boss>. It replaces everything a character has and says
# which bosses its world has beaten, so what matters here are its locks:
#   1. no player ever has it: it loads only where tools\kits.txt is, and tools\ never enters the .tmod;
#   2. it never touches a real game: single player, and a character AND a world whose names begin with "Kit";
#   3. the kits are the guides' own roads, for the twelve subclasses against every stop.

$command = Get-Content -Raw -Encoding UTF8 (Join-Path $repoRoot "Content\Testing\KitCommand.cs")
$kit = Get-Content -Raw -Encoding UTF8 (Join-Path $repoRoot "Content\Testing\Kit.cs")
$build = Get-Content -Raw (Join-Path $repoRoot "build.txt")

if ($command -notmatch 'IsLoadingEnabled\(Mod mod\) => !Main\.dedServ && File\.Exists\(Table\)' -or
    $command -notmatch '"ModSources", "ETERNIA", "tools", "kits\.txt"') {
    throw "The test command must load only where the source folder has tools\kits.txt: no player may have it."
}

if ($build -notmatch '(?m)^buildIgnore\s*=.*tools\\\*') {
    throw "build.txt must leave tools\ out of the .tmod: the test command's table lives there."
}

if ($command -notmatch 'Prefix = "Kit"' -or
    $command -notmatch 'IsForTests\(string name\) => name != null && name\.StartsWith\(Prefix, StringComparison\.OrdinalIgnoreCase\)') {
    throw "Only names that begin with Kit are for tests."
}

# The three locks come before anything is given, brought or changed.
$single = $command.IndexOf('Main.netMode != NetmodeID.SinglePlayer')
$names = $command.IndexOf('!IsForTests(caller.Player.name) || !IsForTests(Main.worldName)')

foreach ($act in 'Give(caller, ', 'Kit.Bring(', 'Main.dayTime =') {
    $at = $command.IndexOf($act)

    if ($single -lt 0 -or $names -lt $single -or $at -lt $names) {
        throw "Single player, and the two names, must be asked before '$act'."
    }
}

# Nothing else in the mod may give a kit.
$others = Get-ChildItem (Join-Path $repoRoot "Content") -Recurse -Filter *.cs |
    Where-Object { $_.Directory.Name -ne "Testing" } |
    Where-Object { (Get-Content -Raw $_.FullName) -match 'Content\.Testing|\bKitCommand\b' }

if ($others) {
    throw "The game must not know the test command: $($others.Name -join ', ')."
}

# The table: in step with the guides, twelve subclasses by nineteen stops, and the code knows them all.
node (Join-Path $repoRoot "tools\gen_kits.js") --check | Out-Null

if ($LASTEXITCODE) {
    throw "tools\kits.txt is not in step with the guides' roads: node tools/gen_kits.js"
}

$rows = @(Get-Content -Encoding UTF8 (Join-Path $repoRoot "tools\kits.txt") | Where-Object { $_ -notmatch '^#' } | ForEach-Object { , $_.Split('|') })
$stops = @([regex]::Matches($kit, 'new\("([A-Z0-9]+)", "') | ForEach-Object { $_.Groups[1].Value })
$subclasses = @([regex]::Matches($kit, 'new\("([A-Za-z ]+)", SoulId\.') | ForEach-Object { $_.Groups[1].Value })

if ($stops.Count -ne 19 -or $subclasses.Count -ne 12 -or $rows.Count -ne 228) {
    throw "Twelve subclasses against nineteen stops: found $($subclasses.Count), $($stops.Count) and $($rows.Count) kits."
}

for ($i = 0; $i -lt $rows.Count; $i++) {
    $row = $rows[$i]

    if ($row.Count -ne 8 -or $subclasses -notcontains $row[0] -or $row[1] -ne $stops[$i % 19]) {
        throw "Kit $($i + 1) ($($row[0]) $($row[1])) is not one the command knows, or is out of order."
    }

    if (-not $row[2] -or @($row[3].Split(' ')).Count -ne 3 -or @($row[4].Split(' ')).Count -lt 4) {
        throw "$($row[0]) $($row[1]) needs a weapon, three pieces of armour and four accessories."
    }
}

Write-Host "Test kit source smoke test passed."
