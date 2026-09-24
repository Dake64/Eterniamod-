$ErrorActionPreference = "Stop"

# KEYBIND DEFAULTS: explicit, unique, localised -- and NEVER ON A VANILLA KEY (2026-09-19). A
# mod keybind never takes a key away from the game: both fire. The menu shipped on M --
# vanilla's "Toggle Full Map" -- so a fresh install pressing M opened the full-screen map AND
# the Eternia menu over it, with the map's own cursor drawn under our panel: "i cannot spend
# passive points, the mouse disappears when i try" (elitehunter912, Workshop, 2026-09-18).
# "Change Note" sat on R, vanilla's Quick Mount. This pins every default against vanilla's 1.4
# defaults, and the two guards that keep the menu and the full-screen map apart for anyone who
# keeps an old binding.

$repoRoot = Split-Path -Parent $PSScriptRoot

function Read-File($path) {
    if (-not (Test-Path $path)) { throw "Missing expected file: $path" }
    return Get-Content -Raw $path
}

$keybinds = Read-File (Join-Path $repoRoot "Content\Systems\EterniaKeybinds.cs")
$hub      = Read-File (Join-Path $repoRoot "Content\UI\EterniaHubUI.cs")
$ui       = Read-File (Join-Path $repoRoot "Content\UI\EterniaUI.cs")

# --- 1. Every registration has an explicit default, and no two share a key ------------------
$registrations = [regex]::Matches(
    $keybinds,
    'KeybindLoader\.RegisterKeybind\(\s*Mod,\s*"([^"]+)",\s*"([^"]+)"\s*\)',
    [System.Text.RegularExpressions.RegexOptions]::Singleline)

# Was 7 before the four per-panel keys (Soul/Stats/Passives/Codex) were retired in favour of
# the single hub key plus clickable tabs, and 5 until the Cursed Burst joined the Class Skill
# key (2026-09-24): menu, skill, note, ultimate.
if ($registrations.Count -lt 4) { throw "Expected all Eternia keybind registrations to use explicit default keys (found $($registrations.Count))." }

# Vanilla 1.4 PC defaults (terraria.wiki.gg, Game controls): the keys a mod must leave alone.
$vanilla = @{
    "M" = "Toggle Full Map"; "Tab" = "Map Style"; "R" = "Quick Mount"; "H" = "Quick Heal"; "J" = "Quick Mana";
    "B" = "Quick Buff"; "E" = "Grapple"; "Escape" = "Inventory"; "Space" = "Jump";
    "W" = "Up"; "A" = "Left"; "S" = "Down"; "D" = "Right"; "LeftShift" = "Auto Select"; "LeftControl" = "Smart Cursor";
    "F1" = "Loadout 1"; "F2" = "Loadout 2"; "F3" = "Loadout 3"; "F4" = "Camera Mode"; "F11" = "Hide UI";
    "OemPlus" = "Map Zoom In"; "OemMinus" = "Map Zoom Out"
}

$defaults = @{}
foreach ($m in $registrations) {
    $name = $m.Groups[1].Value
    $key = $m.Groups[2].Value

    if ($vanilla.ContainsKey($key)) { throw "'$name' defaults to $key, which vanilla already uses for '$($vanilla[$key])': both would fire on one press." }
    if ($defaults.ContainsKey($key)) { throw "Duplicate default key '$key' for '$($defaults[$key])' and '$name'." }
    $defaults[$key] = $name
}

if ($defaults["P"] -ne "Open Eternia Menu") { throw "The menu's default is P (free in vanilla; the key ExampleMod reaches for)." }
if ($defaults["N"] -ne "Change Note") { throw "Change Note's default is N (R is vanilla's Quick Mount)." }
if ($defaults["Q"] -ne "Class Skill") { throw "Class Skill stays on Q (Throw is unbound in 1.4)." }
if ($keybinds -notmatch '"Elemental Ultimate",\s*"Z"') { throw "Elemental Ultimate should default to Z so it does not collide with Class Skill on Q." }
if ($keybinds -match 'CursedBurst|"Cursed Burst"') { throw "The Cursed Burst is the Cursed Mage's Class Skill (Q), not a key of its own: every subclass skill is on one key." }

# --- 2. The guards for anyone who keeps an old binding on M -----------------------------------
if ($hub -notmatch 'if \(IsOpen && Main\.mapFullscreen\)\s*\{\s*Main\.mapFullscreen = false;') {
    throw "While the Eternia menu is open the full-screen map must be closed every frame (a shared key opens both)."
}
$gate = [regex]::Match($ui, 'public static bool ShouldDrawPlayerUI\(Player player\)([\s\S]+?)\n        \}').Groups[1].Value
if ($gate -notmatch '!Main\.mapFullscreen') {
    throw "Nothing of the mod's UI draws over the full-screen map: ShouldDrawPlayerUI must exclude Main.mapFullscreen."
}

# --- 3. Every keybind is localised, none is stale, no generated double-spaced labels ---------
foreach ($localizationPath in @((Join-Path $repoRoot "en-US.hjson"))) {
    $localization = Get-Content -Raw $localizationPath

    if ($localization -match "Class  Skill|Change  Note|Elemental  Ultimate|Cursed  Burst|Toggle  Passive|Toggle  Stats|Toggle  Soul|U I") {
        throw "Keybind localization in $localizationPath should not contain generated double-spaced labels."
    }

    $localizedKeybinds = [regex]::Matches(
        $localization,
        '"([^"]+)\.DisplayName"\s*:',
        [System.Text.RegularExpressions.RegexOptions]::Singleline) |
        ForEach-Object { $_.Groups[1].Value } |
        Sort-Object -Unique

    foreach ($name in $defaults.Values) {
        if ($localizedKeybinds -notcontains $name) {
            throw "Keybind localization in $localizationPath is missing '$name.DisplayName'."
        }
    }

    foreach ($name in $localizedKeybinds) {
        if ($defaults.Values -notcontains $name) {
            throw "Keybind localization in $localizationPath contains stale keybind '$name.DisplayName'."
        }
    }
}

Write-Host "Keybind defaults source smoke test passed."
