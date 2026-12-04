---
name: eternia-testing
description: Cómo se comprueba un cambio en Eternia antes de decir que funciona. Úsala después de tocar código, textos o arte, al escribir una prueba nueva en tests/, al preparar una versión para publicar, o cuando el dueño pregunte si algo está probado. Cubre las 184 pruebas automáticas de PowerShell, la compilación, el servidor de prueba (tools/mp-server-smoke.ps1) y cómo escribir los pasos para probar dentro del juego en uno y dos jugadores.
---

# Pruebas en Eternia

Tres niveles, de más barato a más caro. Ninguno sustituye al siguiente.

| Nivel | Qué detecta | Qué NO detecta |
|---|---|---|
| 1. Pruebas de `tests/` | patrones del código, textos, escala del arte, DPS contra vanilla | errores de compilación, el juego real |
| 2. Compilar | errores de C# | errores al cargar o al jugar |
| 3. El juego | todo lo demás | (lo hace el dueño) |

## 1. Pruebas automáticas (`tests/*.ps1`)

- Son 184, **leen el código fuente** (no abren el juego). Correrlas todas (PowerShell, carpeta del mod):
  `Get-ChildItem tests -Filter *.ps1 | % { powershell -NoProfile -ExecutionPolicy Bypass -File $_.FullName | Out-Null; if ($LASTEXITCODE) { "FALLA $($_.Name)" } }`
  Sin salida = todas pasan.
- **Forma de una prueba** (ver `tests/PassiveUISourceSmokeTest.ps1`): `$ErrorActionPreference = "Stop"`,
  `$repoRoot = Split-Path -Parent $PSScriptRoot`, leer el archivo con `Get-Content -Raw`, comprobar
  con `-match`/`-notmatch`, `throw "<qué debería pasar>"` si falla y `Write-Host "... passed."` al
  final. El nombre termina en `SourceSmokeTest.ps1` (las 4 que prueban reglas, como
  `SoulRulesBehaviorSmokeTest.ps1`, en `SmokeTest.ps1`).
- **Prueba nueva:** antes de crearla, comprobar que el nombre no existe (`Test-Path`); hay 184 con
  nombres parecidos y una ya se sobrescribió por error. Tras crearla, `git status` debe mostrarla
  con `??` (nueva), no con `M`.
- El comentario de arriba explica **la regla y su porqué** (ver las de DPS): la prueba es también
  documentación.
- Las pruebas de textos aceptan las dos formas del `.hjson` (bloque y plana) porque tModLoader lo
  reescribe (skill `eternia-localization`).
- Si una prueba falla tras un cambio: arreglar el código, no la prueba. Cambiar una prueba solo
  si la regla cambió, y decirlo.

## 2. Compilar

- `dotnet msbuild ETERNIA.csproj -restore -t:Compile -nologo -v:q` (sirve con el juego abierto).
- Hay **un aviso conocido** (`Content/Players/HeldItemOnBackLayer.cs:80`); cualquier otro aviso o
  error es nuevo. Si falla: skill `eternia-debugging`.

## 3. Servidor de prueba

- `tools\mp-server-smoke.ps1` levanta un servidor dedicado aislado con solo Eternia y dice si el
  mod carga en el servidor. Usa el `.tmod` que se armó por última vez: armar antes (con el juego
  cerrado, `dotnet build ETERNIA.csproj`) o se prueba el código de ayer. No conecta clientes.

## 4. Pasos para el juego (los da Claude, los hace el dueño)

Cuando algo compila, decir **exactamente** qué probar (CLAUDE.md, regla 3):

1. Qué personaje (clase, subclase, nivel) y qué mundo (etapa: antes del Muro, hardmode…).
2. Cómo conseguir el objeto o llegar a la situación.
3. Qué hacer, paso a paso, y **qué se debe ver** (número, efecto, texto).
4. Qué mirar si falla: `client.log` (skill `eternia-debugging`).

En multijugador (P1, nunca hecho): dos clientes contra un servidor. La lista de qué revisar está
en `docs/roadmap-known-issues.md` (sangrado visible en el otro cliente, Códice en los dos, EXP
repartida por daño, medidor de daño del jefe) y hoy incluye al Gunslinger y sus puntos débiles.

## 5. Cómo se informa

- **Nunca "listo" sin compilar** (regla 4). Decir con claridad qué se comprobó y qué no:
  "compila y pasan las 184 pruebas, pero no lo probé dentro del juego".
- Lo que falte probar va a `PENDIENTES_Y_RIESGOS.md`, sección "Pruebas que faltan".
- Para efectos de "sensación" (golpes, temblor de pantalla), la skill pública `game-feel` propone
  verificar por número y luego a ojo; aquí el "a ojo" siempre lo hace el dueño en el juego.
