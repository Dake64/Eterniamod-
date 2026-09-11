$ErrorActionPreference = "Stop"

# Eternia's weapons, accessories and armour pieces used to share a handful of placeholder
# icons: every warrior accessory WAS the Warrior Soul, every gauntlet WAS the Training
# Gauntlet, and 21 energy weapons WERE the Ranger Soul. They now have their own art, and
# the placeholder Texture overrides that hid it have been removed.
#
# Two things can break as a result, and both are silent until the game refuses to load:
#
#   1. A class with no PNG beside it. With the placeholder gone there is no fallback, so
#      tModLoader cannot resolve its texture. THIS IS A HARD LOAD FAILURE.
#   2. A regeneration that quietly emits the same image twice. That is not a crash, it is
#      worse in a way: two different items become indistinguishable in an inventory, which
#      is exactly the state this work was undoing.

Add-Type -AssemblyName System.Drawing

$repoRoot = Split-Path -Parent $PSScriptRoot
$itemsDir = Join-Path $repoRoot "Content\Items"

# --- 1. Every item class can resolve a texture -------------------------------
#
# A class resolves either through an explicit Texture override (which must point at a real
# file) or by autoloading "<its folder>\<its name>.png".

$missing = @()
$checked = 0

Get-ChildItem $itemsDir -Recurse -Filter *.cs | ForEach-Object {
    $dir = $_.DirectoryName
    $text = Get-Content -Raw $_.FullName

    # Explicit overrides declared anywhere in this file, by class.
    $lines = Get-Content $_.FullName
    $current = ''
    $explicit = @{}
    for ($i = 0; $i -lt $lines.Count; $i++) {
        if ($lines[$i] -match 'class\s+([A-Za-z0-9_]+)') { $current = $Matches[1] }
        if ($current -eq '') { continue }
        if ($lines[$i] -match 'override\s+string\s+Texture\s*=>\s*"([^"]+)"') { $explicit[$current] = $Matches[1] }
        elseif ($lines[$i] -match 'override\s+string\s+Texture\s*=>\s*$' -and $i + 1 -lt $lines.Count -and
                $lines[$i + 1] -match '"([^"]+)"') { $explicit[$current] = $Matches[1] }
        elseif ($lines[$i] -match 'override\s+string\s+Texture\s*=>\s*TexturePath') { $explicit[$current] = '<indirect>' }
        elseif ($lines[$i] -match 'override\s+string\s+TexturePath\s*=>') { $explicit[$current] = '<indirect>' }
    }

    foreach ($m in [regex]::Matches($text, 'public\s+(abstract\s+)?class\s+([A-Za-z0-9_]+)\s*:\s*([A-Za-z0-9_]+)')) {
        if ($m.Groups[1].Value -ne '') { continue }          # abstract bases carry no icon of their own
        $name = $m.Groups[2].Value
        $checked++

        if ($explicit.ContainsKey($name)) {
            $target = $explicit[$name]
            if ($target -eq '<indirect>') { continue }        # points at another item's art on purpose
            $rel = ($target -replace '^ETERNIA/', '') -replace '/', '\'
            if (-not (Test-Path (Join-Path $repoRoot ($rel + ".png")))) {
                $missing += "$name declares '$target' but no such PNG exists"
            }
            continue
        }

        # No override: it autoloads from beside its source file.
        if (-not (Test-Path (Join-Path $dir ($name + ".png")))) {
            $rel = $dir.Substring($repoRoot.Length + 1)
            $missing += "$name has no $rel\$name.png and no Texture override"
        }
    }
}

if ($missing.Count -gt 0) {
    $shown = ($missing | Select-Object -First 8) -join "`n  "
    throw "$($missing.Count) item(s) cannot resolve a texture -- the mod would fail to load:`n  $shown"
}

# --- 2. No placeholder art left ----------------------------------------------
#
# Pointing a weapon or an accessory at a class Soul is what this work removed. The Souls
# themselves and the armour class bases are allowed to reference them.

$placeholders = @()
foreach ($area in @("Weapons", "Accessories")) {
    Get-ChildItem (Join-Path $itemsDir $area) -Recurse -Filter *.cs | ForEach-Object {
        if ($_.FullName -like "*\Promotion\*") { return }     # deliberately reuses other weapons' art
        $t = Get-Content -Raw $_.FullName
        if ($t -match 'Items/Souls/') { $placeholders += $_.Name }
    }
}
if ($placeholders.Count -gt 0) {
    throw "$($placeholders.Count) file(s) still use a class Soul as placeholder art: $($placeholders -join ', ')"
}

# --- 3. No two items ship the same image -------------------------------------

foreach ($area in @("Weapons", "Accessories", "Armor")) {
    $hashes = @{}
    $dupes = @()
    Get-ChildItem (Join-Path $itemsDir $area) -Recurse -Filter *.png | ForEach-Object {
        if ($_.Name -match "_(Head|Body|Legs|Back|Head_Glow).png$") { return }   # equip sheets, not icons
        $h = (Get-FileHash $_.FullName -Algorithm MD5).Hash
        if ($hashes.ContainsKey($h)) { $dupes += "$($_.BaseName) == $($hashes[$h])" }
        else { $hashes[$h] = $_.BaseName }
    }
    if ($dupes.Count -gt 0) {
        $shown = ($dupes | Select-Object -First 6) -join ', '
        throw "$area has $($dupes.Count) pair(s) of items shipping an identical image: $shown"
    }
}

Write-Host "Item sprite source smoke test passed ($checked item classes, every texture resolves, no duplicate images)."
