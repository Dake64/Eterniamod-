# tools/mp-server-smoke.ps1 -- boots a DEDICATED tModLoader server with ONLY Eternia enabled,
# in an isolated save directory, and reports whether the mod loaded server-side.
#
# Why: everything in Content runs on a dedicated server too (no graphics, no local player,
# Main.dedServ true), and nothing in the test suite can exercise that path. This is the closest
# thing to "does it start online" that can run unattended. It does NOT join a client; that is
# still a hands-on test.
#
# What it uses: the .tmod the game last BUILT (Mods\Eternia.tmod) -- build + reload in-game first,
# or this checks yesterday's code. The isolated save directory means the owner's enabled.json,
# worlds and other mods are never touched.
#
#   powershell -NoProfile -ExecutionPolicy Bypass -File tools\mp-server-smoke.ps1 [-Seconds 90]

param([int]$Seconds = 90)

$ErrorActionPreference = "Stop"

$tml = if ($env:TMODLOADER_DIR) { $env:TMODLOADER_DIR } else { "D:\Steam\steamapps\common\tModLoader" }
$saves = Join-Path ([Environment]::GetFolderPath("MyDocuments")) "My Games\Terraria\tModLoader"
$built = Join-Path $saves "Mods\Eternia.tmod"

if (-not (Test-Path (Join-Path $tml "tModLoader.dll"))) { throw "tModLoader not found at $tml (set TMODLOADER_DIR)." }
if (-not (Test-Path $built)) { throw "No built mod at $built; build + reload in-game first." }

$work = Join-Path $env:TEMP "eternia_mp_smoke"
if (Test-Path $work) { Remove-Item -Recurse -Force $work }
New-Item -ItemType Directory -Force (Join-Path $work "Mods") | Out-Null
New-Item -ItemType Directory -Force (Join-Path $work "Worlds") | Out-Null
# (the mod is named after its folder, ETERNIA since 0.5, and tML tells the letters' case apart: "Eternia" enables nothing)
Copy-Item $built (Join-Path $work "Mods\ETERNIA.tmod")
'["ETERNIA"]' | Set-Content -Encoding ASCII (Join-Path $work "Mods\enabled.json")

$world = Join-Path $work "Worlds\mp_smoke.wld"
$out = Join-Path $work "server-stdout.txt"
$err = Join-Path $work "server-stderr.txt"

$dotnet = Join-Path $tml "dotnet\dotnet.exe"
if (-not (Test-Path $dotnet)) { $dotnet = "dotnet" }

$args = @(
    (Join-Path $tml "tModLoader.dll"), "-server", "-nosteam", "-noupnp",
    "-tmlsavedirectory", $work,
    "-world", $world, "-autocreate", "1", "-worldname", "mp_smoke", "-seed", "eternia",
    "-port", "7777", "-maxplayers", "4"
)

Write-Host ("Starting dedicated server (built mod from {0:yyyy-MM-dd HH:mm})..." -f (Get-Item $built).LastWriteTime)
$p = Start-Process -FilePath $dotnet -ArgumentList $args -WorkingDirectory $tml -RedirectStandardOutput $out -RedirectStandardError $err -PassThru -NoNewWindow

$started = $false
$deadline = (Get-Date).AddSeconds($Seconds)
while ((Get-Date) -lt $deadline) {
    Start-Sleep -Seconds 3
    if ($p.HasExited) { break }
    $text = if (Test-Path $out) { Get-Content -Raw $out } else { "" }
    if ($text -match "Server started|Listening on port") { $started = $true; break }
}

if (-not $p.HasExited) { Stop-Process -Id $p.Id -Force }
Start-Sleep -Seconds 1
function Read-Text($path) {
    if (-not (Test-Path $path)) { return "" }
    $t = Get-Content -Raw $path
    if ($null -eq $t) { return "" }
    return [string]$t
}

$stdout = Read-Text $out
$stderr = Read-Text $err
$log = Join-Path $tml "tModLoader-Logs\server.log"
$logText = Read-Text $log

# The mod's own load lines, and anything that smells like a failure. tML clears the console
# window on a server (Console.Clear) and, with stdout redirected, that throws an IOException it
# catches and logs itself ("Silently Caught Exception ... ConsolePal.Clear"): console noise, not
# a mod problem, so those are dropped.
$loaded = ($logText -match "Finalizing Content: ETERNIA") -and ($logText -match "Mod Load Completed")
$errors = @()
$lines = $logText -split "`n"
for ($i = 0; $i -lt $lines.Count; $i++) {
    $line = $lines[$i]
    if ($line -match "Silently Caught Exception") {
        $next = ""
        for ($j = 1; $j -le 4 -and ($i + $j) -lt $lines.Count; $j++) { $next += $lines[$i + $j] }
        if ($next -match "IOException|ConsolePal") { continue }
    }
    if ($line -match "\[ERROR\]|\[FATAL\]|Failed to load|An error occurred while loading|Unhandled exception") { $errors += $line.Trim() }
}
$errors = @($errors | Select-Object -Last 15)

Write-Host ("server started: {0}" -f $started)
Write-Host ("Eternia loaded server-side: {0}" -f $loaded)
if ($errors.Count -gt 0) {
    Write-Host "errors in server.log:"
    $errors | ForEach-Object { Write-Host ("  " + $_) }
}
if ($stderr.Trim().Length -gt 0) { Write-Host "stderr:"; Write-Host $stderr }

if (-not $started -or -not $loaded -or $errors.Count -gt 0) {
    Write-Host ("full stdout: {0}`nfull server.log: {1}" -f $out, $log)
    exit 1
}

Write-Host "Dedicated server smoke test passed: Eternia loads on a server and the world came up."
