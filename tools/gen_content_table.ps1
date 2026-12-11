$ErrorActionPreference = "Stop"

# tools/gen_content_table.ps1 -- writes docs/CONTENIDO.md, the table of every item, NPC and boss
# of the mod, READ FROM THE CODE (2026-12-04, the owner: "una tabla con cada item/NPC/jefe ...
# sirve para no inventar numeros diferentes cada vez"). Every number in it is the number in the
# .cs file, so the table can never disagree with the game: change an item, run this again.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_content_table.ps1
#
# The only column a person writes is "Estado" (idea / hecho / probado): it is kept across runs,
# row by row (by class name). A new item starts as "hecho" (it is in the code); "probado" is for
# the owner to mark once it has been played.
#
# How each column is read:
#   Nombre visible  -- en-US.hjson (Items.<Class>.DisplayName / NPCs.<Class>.DisplayName)
#   Daño / Uso      -- Item.damage / Item.useTime, or the first two numbers of the base class's
#                      Set...Defaults(damage, useTime, ...) helper; Uso is ticks (60 = 1 second)
#   Defensa         -- Item.defense or SetArmorDefaults(defense, ...)
#   Rareza          -- the first ItemRarityID.X in the file
#   Receta          -- the first CreateRecipe() chain: ingredients (count + name) @ crafting station
#   Cómo se obtiene -- "Receta" when it has one, plus every OTHER file that hands the item out
#                      (ItemType<Class> outside a recipe): a drop names the NPCID case above it.

$repo = Split-Path -Parent (Split-Path -Parent $PSCommandPath)
$content = Join-Path $repo 'Content'
$itemsDir = Join-Path $content 'Items'
$out = Join-Path $repo 'docs\CONTENIDO.md'
$hjson = [IO.File]::ReadAllText((Join-Path $repo 'en-US.hjson'))

# ---------- the Estado column the owner wrote, kept by class name ----------
$keep = @{}
if (Test-Path $out) {
  foreach ($l in [IO.File]::ReadAllLines($out)) {
    if ($l -match '^\| `(\w+)` \|' -and $l -match '\|\s*([^|]*?)\s*\|\s*$') { $cls = ($l -split '`')[1]; $keep[$cls] = $Matches[1] }
  }
}

# ---------- every source file, once ----------
$files = @(Get-ChildItem $content -Recurse -Filter *.cs | Sort-Object FullName | ForEach-Object { @{ Name = $_.BaseName; Path = $_.FullName; Lines = [IO.File]::ReadAllLines($_.FullName); Text = [IO.File]::ReadAllText($_.FullName) } })

# ---------- names from the hjson (block form and flat form) ----------
function SectionText($section) {
  $m = [regex]::Match($hjson, "(?m)^\t\t${section}:\s*\{")
  if (-not $m.Success) { return '' }
  $next = [regex]::Match($hjson.Substring($m.Index + $m.Length), "(?m)^\t\t\w+:\s*\{")
  if ($next.Success) { return $hjson.Substring($m.Index, $m.Length + $next.Index) }
  return $hjson.Substring($m.Index)
}
$sections = @{ Items = (SectionText 'Items'); NPCs = (SectionText 'NPCs') }
function DisplayName($section, $cls) {
  $t = $sections[$section]
  $m = [regex]::Match($t, "(?m)^\t\t\t${cls}\.DisplayName:\s*(.+?)\s*$")
  if ($m.Success) { return $m.Groups[1].Value }
  $m = [regex]::Match($t, "(?m)^\t\t\t${cls}:\s*\{")
  if (-not $m.Success) { return '' }
  $body = $t.Substring($m.Index + $m.Length)
  $end = [regex]::Match($body, "(?m)^\t\t\t\}")
  if ($end.Success) { $body = $body.Substring(0, $end.Index) }
  $d = [regex]::Match($body, "(?m)^\t\t\t\tDisplayName:\s*(.+?)\s*$")
  if ($d.Success) { return $d.Groups[1].Value }
  return ''
}

# ---------- which classes are items: ModItem and every abstract base that derives from it ----------
# (a generic base too: PrototypeBag<TBoss> is an item base, and its bags name it without the <...>)
$bases = New-Object 'System.Collections.Generic.HashSet[string]'; [void]$bases.Add('ModItem')
do {
  $grew = $false
  foreach ($f in $files) {
    foreach ($m in [regex]::Matches($f.Text, "abstract class (\w+)(?:<[^>]*>)?\s*:\s*(\w+)")) {
      if ($bases.Contains($m.Groups[2].Value) -and $bases.Add($m.Groups[1].Value)) { $grew = $true }
    }
  }
} while ($grew)

function Cell($s) { return ($s -replace '\|', '/' -replace '\s+', ' ').Trim() }

function RecipeOf($text) {
  $i = $text.IndexOf('CreateRecipe(')
  if ($i -lt 0) { return '' }
  $count = ([regex]::Matches($text, 'CreateRecipe\(')).Count
  $j = $text.IndexOf('.Register()', $i); if ($j -lt 0) { $j = [Math]::Min($text.Length, $i + 1500) }
  $chain = $text.Substring($i, $j - $i)
  $parts = @(); $tiles = @()
  $rx = 'AddIngredient<(?<a>\w+)>\(\s*(?<n>\d*)\s*\)|AddIngredient\(\s*ItemID\.(?<a>\w+)\s*(?:,\s*(?<n>\d+))?\s*\)|AddIngredient\(\s*ModContent\.ItemType<(?<a>\w+)>\(\)\s*(?:,\s*(?<n>\d+))?\s*\)|AddRecipeGroup\(\s*(?:RecipeGroupID\.)?"?(?<g>[\w.]+)"?\s*(?:,\s*(?<n>\d+))?\s*\)|AddTile\(\s*TileID\.(?<t>\w+)\s*\)|AddTile<(?<t>\w+)>\(\)'
  foreach ($m in [regex]::Matches($chain, $rx)) {
    $n = if ($m.Groups['n'].Value) { $m.Groups['n'].Value } else { '1' }
    if ($m.Groups['a'].Success) { $parts += "$n $($m.Groups['a'].Value)" }
    elseif ($m.Groups['g'].Success) { $parts += "$n $($m.Groups['g'].Value) (grupo)" }
    elseif ($m.Groups['t'].Success) { $tiles += $m.Groups['t'].Value }
  }
  $s = ($parts -join ', ')
  if ($tiles.Count) { $s += ' @ ' + ($tiles -join ', ') }
  if ($count -gt 1) { $s += " (+$($count - 1) receta(s) más)" }
  return $s
}

# who hands the class out: every reference outside its own file that is not an ingredient
function SourcesOf($cls, $ownPath, $kind) {
  $found = New-Object System.Collections.Generic.List[string]
  $pat = "$kind<\s*$cls\s*>"
  foreach ($f in $files) {
    if ($f.Path -eq $ownPath) { continue }
    if ($f.Path -match '\\UI\\') { continue }   # the menus show items, they do not give them
    for ($k = 0; $k -lt $f.Lines.Count; $k++) {
      $line = $f.Lines[$k]
      if ($line -notmatch $pat -or $line -match 'AddIngredient') { continue }
      $label = "vía $($f.Name)"
      for ($u = $k; $u -ge [Math]::Max(0, $k - 12); $u--) {
        if ($f.Lines[$u] -match 'case NPCID\.(\w+)') { $label = "drop $($Matches[1]) ($($f.Name))"; break }
      }
      $ch = [regex]::Match($line + ' ' + ($(if ($k + 1 -lt $f.Lines.Count) { $f.Lines[$k + 1] } else { '' })), "$kind<\s*$cls\s*>\(\)\s*\)?\s*,\s*(\d+)")
      if ($ch.Success -and $label -like 'drop*') { $label += " 1/$($ch.Groups[1].Value)" }
      if (-not $found.Contains($label)) { $found.Add($label) }
    }
  }
  if ($found.Count -gt 3) { return (($found | Select-Object -First 3) -join '; ') + "; +$($found.Count - 3) más" }
  return ($found -join '; ')
}

# ---------- items ----------
$rows = @{}
# A file can hold several items (an armour set is its helmet, its body and its legs): every class
# declared in it is read from its own declaration to the next one.
foreach ($f in ($files | Where-Object { $_.Path.StartsWith($itemsDir) })) {
 $decls = @([regex]::Matches($f.Text, '(?m)^[ \t]*(?:public |internal )?(?:sealed )?(?<mod>abstract |static )?class (?<n>\w+)\s*:\s*(?<b>\w+)'))
 for ($di = 0; $di -lt $decls.Count; $di++) {
  $d = $decls[$di]
  if ($d.Groups['mod'].Value) { continue }
  $base = $d.Groups['b'].Value
  if (-not $bases.Contains($base)) { continue }
  $n = $d.Groups['n'].Value
  $endAt = if ($di + 1 -lt $decls.Count) { $decls[$di + 1].Index } else { $f.Text.Length }
  $t = $f.Text.Substring($d.Index, $endAt - $d.Index)
  $folder = (Split-Path $f.Path -Parent).Substring($itemsDir.Length).TrimStart('\')
  if (-not $folder) { $folder = '(raíz)' }

  $dmg = ''; $use = ''
  if ($t -match 'Item\.damage\s*=\s*(\d+)') { $dmg = $Matches[1] }
  if ($t -match 'Item\.useTime\s*=\s*(\d+)') { $use = $Matches[1] }
  $h = [regex]::Match($t, 'Set(?:Bow|Gun|Energy|Curse|Elemental|Staff|Kit|Whip)Defaults\(\s*(?:damage:\s*)?(\d+)\s*,\s*(?:useTime:\s*)?(\d+)')
  if ($h.Success) { if (-not $dmg) { $dmg = $h.Groups[1].Value }; if (-not $use) { $use = $h.Groups[2].Value } }
  $h = [regex]::Match($t, 'SetGrimoireDefaults\(\s*(?:damage:\s*)?(\d+)'); if ($h.Success -and -not $dmg) { $dmg = $h.Groups[1].Value }
  $h = [regex]::Match($t, 'SetInfinityDefaults\([^)]*useTime:\s*(\d+)'); if ($h.Success -and -not $use) { $use = $h.Groups[1].Value }
  $def = ''
  if ($t -match 'Item\.defense\s*=\s*(\d+)') { $def = $Matches[1] }
  elseif ($t -match 'SetArmorDefaults\(\s*(?:defense:\s*)?(\d+)') { $def = $Matches[1] }
  $rare = ''
  if ($t -match 'ItemRarityID\.(\w+)') { $rare = $Matches[1] } elseif ($t -match 'Item\.rare\s*=\s*(-?\d+)') { $rare = $Matches[1] }

  $recipe = RecipeOf $t
  $how = @(); if ($recipe) { $how += 'Receta' }
  $src = SourcesOf $n $f.Path 'ItemType'; if ($src) { $how += $src }
  $estado = if ($keep.ContainsKey($n)) { $keep[$n] } else { 'hecho' }
  if (-not $rows.ContainsKey($folder)) { $rows[$folder] = New-Object System.Collections.Generic.List[string] }
  $rows[$folder].Add(('| `{0}` | {1} | {2} | {3} | {4} | {5} | {6} | {7} | {8} | {9} |' -f $n, (Cell (DisplayName 'Items' $n)), $base, $dmg, $use, $def, $rare, (Cell $recipe), (Cell ($how -join '; ')), $estado))
 }
}

# ---------- NPCs and bosses ----------
$npcRows = New-Object System.Collections.Generic.List[string]
foreach ($f in ($files | Where-Object { $_.Path -match '\\NPCs\\' })) {
  $n = $f.Name; $t = $f.Text
  $m = [regex]::Match($t, "class $n\s*:\s*(\w+)")
  if (-not $m.Success -or $t -match "abstract class $n\b") { continue }
  $base = $m.Groups[1].Value
  if ($base -ne 'ModNPC' -and $base -ne 'PrototypeBoss' -and $base -ne 'MythicCreature') { continue }
  # a Prototype that does not override a number keeps PrototypeBoss's (protected virtual int BaseLife => ...)
  $parentText = ($files | Where-Object { $_.Name -eq $base } | Select-Object -First 1).Text
  function Num($a, $b) {
    if ($t -match $a) { return $Matches[1] }; if ($t -match $b) { return $Matches[1] }
    if ($parentText -and $parentText -match $b) { return $Matches[1] }; return ''
  }
  $life = Num 'NPC\.lifeMax\s*=\s*(\d+)' 'BaseLife\s*=>\s*(\d+)'
  $dmg = Num 'NPC\.damage\s*=\s*(\d+)' 'BaseContactDamage\s*=>\s*(\d+)'
  $def = Num 'NPC\.defense\s*=\s*(\d+)' 'BaseDefense\s*=>\s*(\d+)'
  $kind = if ($base -eq 'PrototypeBoss' -or $t -match 'NPC\.boss\s*=\s*true') { 'Jefe' } elseif ($t -match 'townNPC\s*=\s*true|TownNPC') { 'NPC del pueblo' } else { 'NPC' }
  $src = SourcesOf $n $f.Path 'NPCType'
  $estado = if ($keep.ContainsKey($n)) { $keep[$n] } else { 'hecho' }
  $npcRows.Add(('| `{0}` | {1} | {2} | {3} | {4} | {5} | {6} | {7} |' -f $n, (Cell (DisplayName 'NPCs' $n)), $kind, $life, $dmg, $def, (Cell $src), $estado))
}

# ---------- the page ----------
$titles = [ordered]@{
  'Weapons\Warrior' = 'Armas -- Guerrero (espadas)'; 'Weapons\Fighter' = 'Armas -- Peleador (puños)'; 'Weapons\Guardian' = 'Armas -- Guardián (escudos)'
  'Weapons\Magic' = 'Armas -- Mago'; 'Weapons\Ranger' = 'Armas -- Ranger'; 'Weapons\Summoner' = 'Armas -- Invocador'
  'Weapons\Promotion' = 'Armas de promoción (la que da cada subclase)'; 'Weapons\Boss' = 'Armas de jefe'
  'Armor' = 'Armaduras (una fila por pieza)'; 'Armor\Developer' = 'Armadura de desarrollador'
  'Accessories' = 'Accesorios'; 'Accessories\Curses' = 'Accesorios -- maldiciones'
  'Consumables' = 'Consumibles'; 'Materials' = 'Materiales'; 'Souls' = 'Almas'; 'Bosses' = 'Invocadores de jefe'; 'Placeable' = 'Colocables'
  'Taming' = 'Domado (lo que sueltan las criaturas míticas y sus manjares)'
}
$sb = New-Object System.Text.StringBuilder
$total = 0; foreach ($k in $rows.Keys) { $total += $rows[$k].Count }
[void]$sb.AppendLine('# Contenido del mod')
[void]$sb.AppendLine()
[void]$sb.AppendLine('> **Archivo generado.** No edites los números a mano: salen del código. Para actualizarlo, corre')
[void]$sb.AppendLine('> `powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_content_table.ps1`.')
[void]$sb.AppendLine('> Lo único que se escribe a mano es la columna **Estado** (`idea` / `hecho` / `probado`): el')
[void]$sb.AppendLine('> generador la conserva fila por fila. Un objeto nuevo entra como `hecho`; márcalo `probado`')
[void]$sb.AppendLine('> cuando lo hayas jugado.')
[void]$sb.AppendLine()
[void]$sb.AppendLine(("**{0} objetos y {1} NPCs/jefes.** Uso = ticks por uso (60 = 1 segundo). Daño, uso y defensa son" -f $total, $npcRows.Count))
[void]$sb.AppendLine('los de base: sin las bonificaciones de clase, árbol, stats ni munición. Una casilla vacía significa')
[void]$sb.AppendLine('que el código no fija ese número de forma directa (por ejemplo un accesorio no tiene daño).')
[void]$sb.AppendLine()
[void]$sb.AppendLine('**Cómo se obtiene:** `Receta` = se craftea (la receta está en su columna). `drop Enemigo (Archivo) 1/N`')
[void]$sb.AppendLine('= lo suelta ese enemigo, 1 vez de cada N. `vía Archivo` = otro archivo del código lo menciona fuera de')
[void]$sb.AppendLine('una receta: puede ser quien lo da (una tienda, una recompensa, un cofre) o solo quien lo revisa;')
[void]$sb.AppendLine('abre ese archivo para saber cuál de las dos.')
[void]$sb.AppendLine()
$order = @($titles.Keys) + @($rows.Keys | Where-Object { -not $titles.Contains($_) } | Sort-Object)
foreach ($k in $order) {
  if (-not $rows.ContainsKey($k)) { continue }
  $title = if ($titles.Contains($k)) { $titles[$k] } else { $k }
  [void]$sb.AppendLine("## $title ($($rows[$k].Count))")
  [void]$sb.AppendLine()
  [void]$sb.AppendLine('| Clase (código) | Nombre visible | Base | Daño | Uso | Defensa | Rareza | Receta | Cómo se obtiene | Estado |')
  [void]$sb.AppendLine('|---|---|---|---|---|---|---|---|---|---|')
  foreach ($r in ($rows[$k] | Sort-Object)) { [void]$sb.AppendLine($r) }
  [void]$sb.AppendLine()
}
[void]$sb.AppendLine("## NPCs y jefes ($($npcRows.Count))")
[void]$sb.AppendLine()
[void]$sb.AppendLine('| Clase (código) | Nombre visible | Tipo | Vida | Daño | Defensa | Cómo aparece | Estado |')
[void]$sb.AppendLine('|---|---|---|---|---|---|---|---|')
foreach ($r in ($npcRows | Sort-Object)) { [void]$sb.AppendLine($r) }
[IO.File]::WriteAllText($out, $sb.ToString().Replace("`r`n", "`n"), (New-Object System.Text.UTF8Encoding $false))
Write-Host ("docs\CONTENIDO.md: {0} objetos, {1} NPCs/jefes" -f $total, $npcRows.Count)
