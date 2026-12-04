# ETERNIA: instrucciones para Claude

Mod de Terraria (tModLoader): un RPG de clases atadas a un Alma (Soul), con subclases
desde el Muro de Carne. Dueño: DAKE. Respóndele siempre en español sencillo.

## Al empezar cada sesión, lee en este orden

1. `docs/ESTADO_ACTUAL.md`: qué funciona, qué está a medias y el siguiente paso.
2. `docs/PROYECTO.md`: qué es el mod, qué sí y qué no entra, y para quién es.
3. Solo lo que pida la tarea:
   - `docs/CONTENIDO.md`: tabla de todos los objetos (se genera, ver Comandos).
   - `docs/DECISIONES.md`: decisiones vigentes (D-001, D-002…).
   - `docs/PENDIENTES_Y_RIESGOS.md`: bugs, dudas y riesgos abiertos.
   - `docs/REFERENCIA_TMODLOADER.md`: notas técnicas ya comprobadas.
   - Detalle: `docs/gameplay-systems.md`, `docs/technical-architecture.md` y
     `docs/<subclase>-guide.md`.
   - Historial: `docs/change-log.md` y `docs/decision-log.md`. Son muy largos:
     busca en ellos, no los leas enteros.

## Datos fijos

- tModLoader 1.4.4.9 estable, compilación 2026.10.3.1, en `D:\Steam\steamapps\common\tModLoader`.
- Carpeta del mod (dentro de OneDrive):
  `C:\Users\USUARIO\OneDrive\Documentos\My Games\Terraria\tModLoader\ModSources\ETERNIA`.
- Nombre interno: `ETERNIA` (tML lo toma del nombre de la carpeta).
- Versión en `build.txt`: 0.9, sin publicar. La publicada en el Workshop es la 0.8.
- Registro de errores del juego:
  `D:\Steam\steamapps\common\tModLoader\tModLoader-Logs\client.log`.
- Código y textos del juego en inglés; documentos y conversación en español.

## Comandos (PowerShell, desde la carpeta del mod)

- Compilar sin empaquetar (sirve con el juego abierto):
  `dotnet msbuild ETERNIA.csproj -restore -t:Compile -nologo -v:q`
- Empaquetar el `.tmod` (con el juego CERRADO): `dotnet build ETERNIA.csproj`
- Pruebas automáticas (unas 184; revisan el código, no el juego):
  `Get-ChildItem tests -Filter *.ps1 | % { powershell -NoProfile -ExecutionPolicy Bypass -File $_.FullName | Out-Null; if ($LASTEXITCODE) { "FALLA $($_.Name)" } }`
- Regenerar la tabla de contenido (conserva la columna Estado):
  `powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_content_table.ps1`
- Ver qué versión trae un `.tmod`: `tools\tmod-inspect.ps1 <ruta del .tmod>`

## Reglas de trabajo

1. **API real.** Antes de usar un método o un hook de tModLoader, confírmalo en ESTA versión:
   ExampleMod, la wiki de tML o el propio `tModLoader.dll`. No inventes métodos. Si no
   estás seguro, dilo.
2. **Pasos pequeños.** Un cambio a la vez. Compila después de cada uno. Si falla, lee el
   error (o `client.log`) y arréglalo antes de seguir.
3. **Qué probar.** Cuando compile, di exactamente qué probar en el juego, paso a paso.
4. **Sin "listo" falso.** No digas "listo" si no compiló. Di con claridad qué no se pudo
   probar (por ejemplo: "compila y pasan las pruebas, pero no lo probé dentro del juego").
5. **Commits.** Cada vez que algo funcione, PREGUNTA si quiero guardar un punto con git
   (commit). Hazlo solo si digo que sí. Nunca `git push` sin permiso.
6. **No borrar ni sobrescribir** nada que ya exista sin preguntarme primero. Antes de crear un
   archivo, comprueba que no existe (`tests/` tiene muchos nombres parecidos).
7. **Estructura estándar de tML:** una clase por archivo; su `.png` con el mismo nombre y en
   la misma carpeta; los textos del juego en el `.hjson` de localización.
8. **Este archivo, corto** (menos de 120 líneas). El detalle va en `docs/`.
9. Las decisiones importantes van a `docs/DECISIONES.md`; los bugs y las dudas, a
   `docs/PENDIENTES_Y_RIESGOS.md`.
10. Explica en lenguaje sencillo, sin jerga innecesaria.
11. **Al terminar cada sesión, actualiza `docs/ESTADO_ACTUAL.md`** (qué cambió, qué quedó a
    medias y cuál es el siguiente paso). Los cambios grandes también van a `docs/change-log.md`.

## Skills

- Las de Eternia (`.claude/skills/eternia-*`), una por tarea: `sprites`, `balance`, `design`,
  `csharp`, `testing`, `debugging`, `vfx`, `ui`, `sound`, `localization`, `docs` y
  `vanilla-research`. Úsalas.
- Las públicas (en `%USERPROFILE%\.claude\skills`): `grill-me`, `game-feel`, `game-ai`,
  `game-research-websearch`. Dan ideas; si chocan con Eternia, manda la `eternia-*` (D-049).

## Trampas conocidas (detalle en `docs/REFERENCIA_TMODLOADER.md`)

- **Textos:** el archivo vivo es `en-US.hjson` en la RAÍZ, bloque `Mods: { ETERNIA: {`.
  tModLoader lo reescribe al cargar: nunca metas en un commit las líneas que añade solo.
  `Localization/en-US_Mods.ETERNIA.hjson` se queda vacío.
- **Arte:** escala 2x2 (cada píxel del dibujo ocupa 2x2). Los sprites salen de los scripts
  de `tools/` (por ejemplo `gen_items.ps1`); se regeneran, no se retocan a mano. Reglas y flujo:
  skill `eternia-sprites`; revisor: `tools\sprite_check.ps1` (compara con vanilla).
- **Números de vanilla:** se sacan de `tModLoader.dll` (1.4.4.9), no de la wiki (que ya
  muestra la 1.4.5). Un arma no pasa de 1,7 veces el DPS de una vanilla de su etapa.
- **Cambios que ve el jugador:** van al CHANGELOG de `description.txt` y de
  `description_workshop.txt` (máximo 7900 caracteres) y a `changelog.txt`.
- **Versiones:** una versión se cierra con el `.tmod` SUBIDO, no con el commit. Antes de subir
  de versión, se anuncia.
- **Nada de enlaces a GitHub** en textos para jugadores (las pruebas lo impiden). La puerta
  del mod es el Discord.
- **Discord** (`tools/discord.ps1`): todo es simulación hasta que el dueño diga que sí. El
  token nunca se pide, ni se muestra, ni entra al repo.
- **Multijugador:** la copia remota de un jugador nunca decide ni golpea; el estado de un
  NPC lo escribe el servidor.
