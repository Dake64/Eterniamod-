$ErrorActionPreference = "Stop"

# The armour helmets now use Eternia's OWN equip textures instead of borrowing a vanilla head
# slot. That means each helm declares a texture path, and tModLoader autoloads the equip sheet
# from "<that path>_Head.png".
#
# A DECLARED PATH WITH NO FILE MAKES THE MOD FAIL TO LOAD -- not render oddly, fail outright. So
# this test is the one that matters most in the armour area: every declared texture must exist,
# and every equip sheet must be exactly 40x1120 (20 frames of 40x56), which is the format
# measured off real armour rather than assumed.

Add-Type -AssemblyName System.Drawing

$repoRoot = Split-Path -Parent $PSScriptRoot
$armorDir = Join-Path $repoRoot "Content\Items\Armor"

$declared = 0
$checked = @()

# --- The helm must be EQUIPPABLE, not just have art --------------------------
#
# Shipping the sheet is not enough. Without [AutoloadEquip(EquipType.Head)] nothing ever
# registers that sheet as an equip texture, so EquipLoader.GetEquipSlot returns -1, headSlot
# is -1, and the game refuses to put the helmet on your head.
#
# This test used to pass while every helmet in the mod was unequippable, because it only
# checked that the files existed and were the right size. Existing is not the same as
# working, and that gap is exactly what reached the player.

$missingAttribute = @()

Get-ChildItem -Path $armorDir -Filter "*Set.cs" | ForEach-Object {
    $lines = Get-Content $_.FullName
    $lastClass = -1
    $lastClassName = ""

    for ($i = 0; $i -lt $lines.Count; $i++) {
        if ($lines[$i] -match 'public class ([A-Za-z0-9_]+)\s*:') {
            $lastClass = $i
            $lastClassName = $Matches[1]
        }

        if ($lines[$i] -notmatch 'Item\.headSlot\s*=') { continue }

        # Walk back over attributes and comments above the class declaration.
        $hasAttribute = $false
        for ($j = $lastClass - 1; $j -ge 0 -and $j -ge $lastClass - 6; $j--) {
            if ($lines[$j] -match 'AutoloadEquip\s*\(\s*EquipType\.Head\s*\)') { $hasAttribute = $true; break }
            if ($lines[$j] -match 'public class ') { break }
        }

        if (-not $hasAttribute) {
            $missingAttribute += "$lastClassName ($($_.Name))"
        }

        break
    }
}

if ($missingAttribute.Count -gt 0) {
    $shown = ($missingAttribute | Select-Object -First 5) -join ', '
    throw "$($missingAttribute.Count) helm(s) lack [AutoloadEquip(EquipType.Head)], so their headSlot is -1 and they CANNOT BE EQUIPPED: $shown"
}

Get-ChildItem -Path $armorDir -Filter "*Set.cs" | ForEach-Object {
    $src = Get-Content -Raw $_.FullName

    foreach ($m in [regex]::Matches($src, 'override string Texture => "ETERNIA/([^"]+)"')) {
        $declared++
        $rel = $m.Groups[1].Value -replace '/', '\'
        $icon = Join-Path $repoRoot ($rel + ".png")

        if (-not (Test-Path $icon)) {
            throw "Declared item texture has no file: $rel.png -- the mod would fail to load."
        }

        # A helm that takes its own equip slot must ship the sheet that slot loads.
        if ($src -match [regex]::Escape($m.Groups[1].Value) -and $rel -match '(Helm|Hood|Crown)$') {
            $sheet = Join-Path $repoRoot ($rel + "_Head.png")
            if (-not (Test-Path $sheet)) {
                throw "Helm $rel declares its own equip slot but ships no ${rel}_Head.png."
            }

            $bmp = [System.Drawing.Image]::FromFile($sheet)
            $w = $bmp.Width; $h = $bmp.Height
            $bmp.Dispose()

            if ($w -ne 40 -or $h -ne 1120) {
                throw "Equip sheet ${rel}_Head.png is ${w}x${h}; Terraria needs 40x1120 (20 frames of 40x56)."
            }

            $checked += $rel
        }
    }
}

if ($declared -lt 25) {
    throw "Expected at least 25 helms declaring their own texture; found $declared."
}

# No helm should still be borrowing a vanilla head slot now that it has its own art.
Get-ChildItem -Path $armorDir -Filter "*Set.cs" | ForEach-Object {
    $src = Get-Content -Raw $_.FullName
    if ($src -match 'Item\.headSlot = ArmorIDs\.Head\.') {
        throw "$($_.BaseName) still borrows a vanilla head slot instead of using its own equip texture."
    }
}

Write-Host "Armor equip texture source smoke test passed ($($checked.Count) helms, sheets 40x1120)."
