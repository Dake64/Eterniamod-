# Referencia técnica de tModLoader (solo lo comprobado)

Cada nota de aquí se comprobó en este PC o en este proyecto. Si algo deja de ser cierto (por
ejemplo, tras una actualización), se corrige aquí con la fecha. Lo que no está comprobado no
entra: va a `PENDIENTES_Y_RIESGOS.md` como duda.

## Versión instalada (comprobado 2026-12-04)

- `D:\Steam\steamapps\common\tModLoader\tModLoader.dll` = **1.4.4.9+2026.10.3.1**, rama estable.
  Corre Terraria **1.4.4.9**.
- Steam la actualiza solo: la 0.8 se armó con la 2026.8.3.0. El último arranque del juego que
  registra `client.log` también fue con la 2026.8.3.0, así que la versión nueva aún no se ha
  abierto con el mod.
- El mod compila contra la 2026.10.3.1 sin avisos ni errores (el único aviso se quitó el
  2026-12-04).

## Cómo confirmar una API antes de usarla

1. **Sin internet:** `D:\Steam\steamapps\common\tModLoader\tModLoader.xml` documenta cada método
   de la versión instalada. Buscar el nombre, por ejemplo:
   `Select-String -Path 'D:\Steam\steamapps\common\tModLoader\tModLoader.xml' -Pattern 'ModPlayer\.UpdateBadLifeRegen'`
   Si no aparece, el método no existe en esta versión.
2. **Compilar** (comando abajo): si el método no existe, falla.
3. **Ejemplos:** el ExampleMod del repositorio de tModLoader (no está instalado aquí) y la wiki de
   tML. Usar la versión que coincida con la instalada.

## Proyecto y comandos

- `ETERNIA.csproj` importa `..\tModLoader.targets` y compila para .NET 8 (`net8.0`). Saca
  `tools/**` de la compilación (allí hay proyectos de ayuda sueltos).
- `build.txt`: `displayName = Eternia`, `author = DAKE`, `homepage` = el Discord, `version = 0.9`,
  `buildIgnore = tools\*, docs\*, tests\*, *.md`: ni los documentos ni `CLAUDE.md` entran en el
  `.tmod`.
- **Compilar sin empaquetar:** `dotnet msbuild ETERNIA.csproj -restore -t:Compile -nologo -v:q`
  (en PowerShell; Git Bash estropea los argumentos `-p:`). Escribe `obj/Debug/net8.0/ETERNIA.dll`
  y no toca el `.tmod`. `-p:BuildMod=false` NO funciona.
- **Empaquetar:** `dotnet build ETERNIA.csproj` escribe
  `...\My Games\Terraria\tModLoader\Mods\ETERNIA.tmod`. Con el juego cerrado.
- **Las pruebas** de `tests/` leen el código; nunca detectaron un error de compilación. Después de
  tocar C#, compilar siempre.
- **Registro del juego:** `D:\Steam\steamapps\common\tModLoader\tModLoader-Logs\client.log`. Su
  primera línea dice con qué versión de tML arrancó.
- `tools\tmod-inspect.ps1 <.tmod>` lee la cabecera de un `.tmod` (nombre, versión, archivos).
- `tools\mp-server-smoke.ps1` levanta un servidor dedicado aislado y comprueba que el mod carga.

## Nombre del mod y textos

- tModLoader nombra el mod con el **nombre de la carpeta**: `ETERNIA`. Las búsquedas de mod por
  nombre ignoran mayúsculas, pero **las claves de texto no**: el bloque del `.hjson` tiene que ser
  `ETERNIA`. La 0.5 salió sin textos por esto.
- El archivo vivo es `en-US.hjson` en la raíz: `Mods: { ETERNIA: { Keybinds, Buffs, Items, ... } }`.
  `Localization/en-US_Mods.ETERNIA.hjson` existe pero vacío (2 bytes), y así se queda.
- **tML reescribe `en-US.hjson` al cargar el mod** (añade entradas y a veces las aplana). Las
  pruebas aceptan las dos formas (bloque y plana). Al hacer commit de textos: partir de la copia
  de HEAD (`git show HEAD:en-US.hjson`), añadir solo las líneas propias y dejar fuera las que
  puso tML.
- El mod no tiene `ModConfig`: no hay opciones para el jugador.

## Arte

- Escala de Terraria: **cada píxel del dibujo son 2x2 píxeles** en el PNG.
  `tests/PixelScaleSourceSmokeTest.ps1` lo exige a todo PNG de `Content/`.
- Los PNG se generan con scripts de `tools/` (ítems: `gen_items.ps1` con `sprite-kit.ps1`;
  logo del mod: `gen_icon.js`). Se cambia el script y se regenera; no se edita el PNG a mano.
- **El logo de Steam va aparte:** al publicar, tModLoader manda `icon_workshop.png` de la carpeta del mod y, solo si no existe, `icon.png`
  (`UIModSourceItem.PublishMod`, leído en el `tModLoader.dll` de esta versión el 2026-12-30). El juego usa `icon.png` (80x80) y `icon_small.png` (30x30).
  Las demás fotos de la página no las manda tModLoader: se suben a mano en Steam.
- **Revisar un sprite:** `tools\sprite_check.ps1 -Path <png o carpeta> -Vanilla <par>` mide
  contorno, contraste, luz, piezas sueltas y tamaño, y arma una hoja junto al ítem de vanilla
  (en `%TEMP%`). Reglas y límites: `.claude/skills/eternia-sprites/SKILL.md`.
- **Número de un ítem de vanilla:** `dotnet run --project tools\xnbdump -- --itemid FlintlockPistol`
  lo lee del `tModLoader.dll` instalado (la pistola de chispa es la 95). Su textura es
  `...\Terraria\Content\Images\Item_<número>.xnb`.
- tML busca la textura con el mismo nombre y carpeta que la clase. Si una clase sobrescribe
  `Texture`, usa la de otra (ejemplo: `WeakPointBurst` usa la del puñetazo del Fighter).
- **Proyectiles animados y con estela:** `Content/Projectiles/ProjectileFx.cs` (2026-12-05).
  - Frames apilados en vertical. La clase declara `Main.projFrames[Type] = N` y avanza
    `Projectile.frame` en `AI` (`ProjectileFx.Animate`). `gen_bolts.ps1` los dibuja con `frames=N`.
  - La estela: `ProjectileID.Sets.TrailCacheLength` (por defecto 10) y `TrailingMode`. El modo 0
    guarda solo la posición. El modo 2 guarda también el giro y la dirección (`oldRot`,
    `oldSpriteDirection`). Comprobado en `tModLoader.xml` el 2026-12-05.
  - `extraUpdates = 1` corre `AI` dos veces por tick: el contador de frames va al doble.
  - **Sin ver en el juego:** el dibujo por defecto de un proyectil más grande que su caja de golpe
    no lo centra en ella (por eso existen `DrawOffsetX` y `DrawOriginOffsetY`). `ProjectileFx` sí
    lo centra; con `headFirst` deja la caja sobre la cabeza de los dardos.

## Números de vanilla

- El juego corre la 1.4.4.9, pero la wiki (terraria.wiki.gg) ya muestra la 1.4.5: sus cifras
  pueden no coincidir. Fuente fiable: el propio `tModLoader.dll` (`Item.SetDefaults`).
- Lector (2026-12-06; sustituye a `ilitems`/`ilstore`, que se perdieron): `tools/xnbdump`.
  `--itemstats <ItemID...>` y `--projstats <ProjectileID...>` dan la constante que el
  `SetDefaults` de vanilla escribe en cada campo, sin ejecutar nada; `--il <Tipo> <Método>`
  muestra el código de un método con nombres (fuente de las cadencias de las invocaciones).
- Un enemigo solo reacciona a los efectos que `NPC.UpdateNPC_BuffSetFlags` convierte en una marca
  (28 en la 1.4.4.9; la lista está en `tests/NpcDebuffSourceSmokeTest.ps1`). Slow, Chilled,
  Frozen, Electrified y Bleeding son de jugador: en un enemigo no hacen nada. Usar los del mod.

## Patrones del proyecto que ya funcionan

- **Daño periódico al propio jugador:** `ModPlayer.UpdateBadLifeRegen`, no `Player.Hurt` (un
  golpe da invencibilidad).
- **Multijugador:** lo que el servidor necesita para hacer daño o dar crédito viaja en un
  `ModPacket`; el estado de un NPC lo escribe el servidor; la copia remota de un jugador solo
  muestra.
- **Interfaz:** todo pasa por `EterniaUI` (paneles, texto, botones, límites de pantalla); los
  paneles grandes se cierran entre sí con `EterniaUI.CloseMajorPanelsExcept`.
- **Subclase activa:** cada `ModPlayer` de subclase expone `IsActive...()`, que cruza el Alma
  activa con `SubclassPlayer.CurrentSubclass`. Los efectos lo comprueban antes de aplicarse.
- **Boss Checklist:** soporte suave, sin dependencia (los Prototipos aparecen si está instalado).
- **Jefe que depende de quién lo invoca (2026-12-18, D-070; compila, sin jugar):**
  `ModNPC.OnSpawn(IEntitySource)` corre solo en el servidor o en un jugador; con
  `NPC.SpawnOnPlayer` la fuente es `EntitySource_BossSpawn`, cuyo `Target` es el jugador que lo
  invocó. Lo elegido se guarda en `NPC.ai[0]`, que Terraria manda con el NPC. El nombre se cambia
  con `ModNPC.ModifyTypeName(ref string)`. El resto del estado de la IA viaja en
  `SendExtraAI`/`ReceiveExtraAI` cuando el servidor pone `NPC.netUpdate = true`; `ai[]` se lee
  antes que `ReceiveExtraAI`. En los Prototipos, el primer tic de un ataque cuenta 1, no 0.
- **Capas de dibujo del jugador (`PlayerDrawLayer`):** `drawInfo.itemColor` vale **(0,0,0,0)**
  mientras el ítem no se está usando (comprobado 2026-12-04 en los `client.log` viejos: 3714 de
  3719 dibujos de la funda con alfa 0). Para dibujar el ítem en reposo, el color es
  `item.GetAlpha(Lighting.GetColor(player.Center.ToTileCoordinates()))`. Las capas de vanilla
  siempre son visibles y se saltan el dibujo por dentro: ser hija de `BackAcc` no oculta nada.

- **Dibujar al personaje dentro de una ventana (2026-12-23, D-075; leído en `tModLoader.dll`, compila, sin
  jugar):** `Main.PlayerRenderer.DrawPlayer` escribe directo en la pantalla, no en el `SpriteBatch`: sin
  cerrar antes el lote de la interfaz, el personaje queda DEBAJO de la página. Vanilla
  (`Main.DrawClothesWindow`) hace `End`, `Begin(Immediate, ..., Main.UIScaleMatrix)`, dibuja y sigue. La capa
  de interfaz (`GameInterfaceLayer.Draw`) abre el suyo con `Begin(Deferred, null x5, matriz)`: así hay
  que dejarlo. Posición = la de la página + `Main.screenPosition`; la escala crece desde los pies.
  `Player.socialIgnoreLight = true` lo pinta a plena luz (`isFullbright` es solo para maniquíes). Ya
  hecho en `Content/UI/PlayerPortrait.cs`: usar ese.
- **NPC de pueblo sin `[AutoloadHead]` (2026-12-23, leído en `tModLoader.dll`):**
  `NPCHeadLoader.GetNPCHeadSlot` devuelve -1. El menú de casas y el mapa se lo saltan, pero
  `Main.DrawNPCHousesInWorld` usa ese -1 como índice y da un error: se pierden los estandartes que
  faltaban por dibujar, también los de vanilla. `GameInterfaceLayer.Draw` se traga el error (no sale en
  `client.log`). Además el NPC no llega solo a una casa libre (`NPCLoader.CanTownNPCSpawn` pide una
  cabeza) y su casa no viaja por la red (`NetMessage.SendNPCHousesAndTravelShop`).

- **Orden de un tick del jugador (2026-12-26, leído en `tModLoader.dll` y comprobado en el motor):** `ResetEffects` → efectos
  (`UpdateBuffs`) → … → uso del arma (`ItemCheck`); los proyectiles se mueven DESPUÉS de todos los jugadores. Así, un efecto que
  pregunta "¿hay alguna invocación fuera?" lee siempre una respuesta recién borrada si la borra `ResetEffects`: hay que guardar la del
  tick anterior (`BeastMinionPlayer`, `DroneMinionPlayer`, `LegionMinionPlayer`). Las pruebas que leen el código no lo ven.
- **Proyectil más rápido que su tamaño:** el motor solo mira dónde está en cada paso, no por dónde pasó. Si el paso es más largo que el
  proyectil y el enemigo juntos, se lo salta a ciertas distancias. Se arregla en `Colliding` con la línea recorrida (`GunRound`).
- **`TextureAssets.MagicPixel` mide 1x1000, no 1x1** (2026-12-26, medido con `tools/xnbdump`): al pintarla en una posición con escala hay
  que darle el trozo `new Rectangle(0, 0, 1, 1)`; dentro de un rectángulo de destino da igual. Lo vigila `MagicPixelSourceSmokeTest`.
- **Alas de un mod que se quedan quietas en el aire (2026-12-27, leído en `Player.Update` y `WingMovement`):** el `hover` de `WingStats` solo cambia
  la velocidad de lado. Frenar la subida (x0,9, y a cero entre -2 y 1) lo hace el juego solo para sus alas 22, 28, 30, 31, 33, 35, 37 y 45, por
  número. En un mod se hace en `ModPlayer.PreUpdateMovement` (`ClassWingPlayer`).
- **La hoja de unas alas puestas:** 4 poses en vertical, alto total 248; el ancho es libre, porque el juego las centra 9 px detrás del jugador.
- **Saber a qué velocidad aterrizas:** el último tick de la caída lo recorta el suelo; hay que mirar los dos últimos.
- **Usar un arma en el motor real sin abrir el juego:** `tools/engine-bench.ps1` (la cabecera explica los casos).

## Workshop

- **Qué sube el botón Publicar (2026-12-23, leído en `tModLoader.dll`):** el `.tmod` ya armado, sin
  compilar otra vez. `changelog.txt` y el icono salen de la carpeta del código; las descripciones, de
  dentro del `.tmod`. Si al cargar el mod cambió su `.hjson`, el botón pide recompilar antes. Un
  `.tmod` compilado en Debug se rechaza (`dotnet build` sin `-c Release`).
- **Qué copia se carga:** la de **versión más alta**, sea local o del Workshop; con el mismo número,
  la local. El código en curso nunca debe tener un número menor que el publicado.
- **Al cargar, tModLoader reescribe el `.hjson` de la carpeta con la que se armó el `.tmod`** con los
  textos de ese `.tmod`: armar una versión vieja desde la carpeta en curso puede pisar textos nuevos.
- **Armar y publicar otra versión sin tocar la de trabajo:** `-tmlsavedirectory <carpeta>` cambia Mods,
  ModSources, mundos y personajes a esa carpeta. Armar como el juego (Release), desde la carpeta de
  tModLoader: `dotnet\dotnet.exe tModLoader.dll -server -build <código> -tmlsavedirectory <carpeta>`.
- `description_workshop.txt`: máximo 7900 caracteres. `changelog.txt` (raíz) son las notas de
  la subida; tML lo lee al publicar. A veces la descripción de la página hay que pegarla a mano.
- Una versión se cierra con el `.tmod` subido: después de publicar, comprobar con
  `tmod-inspect` qué versión tiene.
