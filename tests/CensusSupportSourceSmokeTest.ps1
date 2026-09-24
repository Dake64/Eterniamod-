$ErrorActionPreference = "Stop"

# CENSUS (2026-09-24). Owner: "si el census". Census - Town NPC Checklist (2.6 million players)
# shows in the housing panel which town NPCs are missing and how each one arrives; for a modded
# NPC it reads the localization key <NPC>.Census.SpawnCondition. The Eternal carries its line, and
# Eternia takes no dependency on Census: without it the key is simply unused.
#
# tModLoader rewrites en-US.hjson on load and may flatten a block into dotted keys, so both forms
# are accepted (EternalNPC: { Census.SpawnCondition: ... } or EternalNPC.Census.SpawnCondition: ...).

$repoRoot = Split-Path -Parent $PSScriptRoot
$hjson = Get-Content -Raw -Encoding UTF8 (Join-Path $repoRoot "en-US.hjson")
$build = Get-Content -Raw (Join-Path $repoRoot "build.txt")

$line = [regex]::Match($hjson, '(?s)EternalNPC(?:\.|: \{).{0,400}?Census(?:\.|: \{\s*)SpawnCondition:\s*([^\r\n]+)')
if (-not $line.Success) { throw "en-US.hjson needs the Eternal's Census.SpawnCondition (how the Eternal arrives)." }
$text = $line.Groups[1].Value.Trim()
if ($text -notmatch 'Soul') { throw "The Eternal's Census line says how he comes: to anyone who has no Soul yet (got: $text)." }
if ($build -match 'Census') { throw "build.txt must not reference Census: the line is read only when a player runs it." }

Write-Host "Census support source smoke test passed."
