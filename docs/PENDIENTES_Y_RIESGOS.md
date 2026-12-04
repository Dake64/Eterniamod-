# Pendientes y riesgos

Aquí van los bugs, las dudas y lo que falta probar. Cuando algo se resuelve, se marca
**RESUELTO (fecha)** y se deja una línea de cómo; no se borra. El historial anterior (julio a
octubre) está en `roadmap-known-issues.md`.

Prioridad: **P1** = antes de publicar · **P2** = pronto · **P3** = cuando haya tiempo.

## Pruebas que faltan (dentro del juego)

- **P1 · Cargar la 0.9 con tModLoader 2026.10.3.1.** Compila, pero nadie ha abierto el juego con
  esta versión. Mirar `client.log` al cargar.
- **P1 · Lo nuevo de la 0.9 sin jugar:** topes de nivel, el Despertar a nivel 20, LIMIT BROKEN y
  el Gunslinger completo.
- **P1 · Multijugador con dos clientes** contra un servidor: nunca se ha hecho. Lista de qué
  revisar en `roadmap-known-issues.md` (sangrado visible en el otro cliente, Códice en los dos,
  EXP repartida por daño, medidor de daño del jefe). Incluir ahora al Gunslinger y sus puntos
  débiles.
- **P2 · Subclases publicadas sin jugar:** Cursed Mage, Elementalist y Archer. Esperar reportes
  en el Discord.
- **P2 · Personaje nuevo:** la lista "FIRST STEPS" bajo la barra de EXP y el mensaje con las
  teclas reales; debe desaparecer al equipar el Alma de clase.

## Por hacer

- **P1 · Publicar la 0.9:** fecharla, que el dueño la suba, verificar el `.tmod` subido, anunciar
  y responder el hilo "Level caps" de goober (borrador listo). El post del Gunslinger en
  #guides es simulación hasta el sí.
- **P2 · Las 10 subclases a medias** (lista en `ESTADO_ACTUAL.md`). Siguiente recomendada: Energy
  Gunner. Falta la respuesta del dueño y diseñarla con `/grill-me`.
- **P2 · Yoyo Master:** renombrar su nodo "Weakpoint Detection", que choca con los puntos débiles
  del Gunslinger.
- **P2 · Arsenal de energía:** sus armas no tienen prueba de DPS contra vanilla (regla D-025);
  arcos, armas de fuego, magia y espadas sí la tienen (`tests/*DpsSourceSmokeTest.ps1`).
- **P2 · Arte:** la Training Pistol conserva el dibujo genérico de septiembre (no entró en los 15
  redibujados), y `WeakPointBurst` usa prestada la textura del puñetazo del Fighter.
- **P2 · Sprites a mejorar** (auditoría con `tools/sprite_check.ps1`, 2026-12-04: 337 iconos sin
  armaduras, 48 con avisos; reglas en la skill `eternia-sprites`):
  - *Piezas flotando sueltas* (vistas a ojo): la bobina de Railgun Prototype, Railgun Mk II y
    Stellar Railgun (tres cuadros bajo el cañón); los pines de Command Chip y Prototype Learning
    Module. Sin revisar a ojo: Soul Ascension, Gale Scepter, Storm Orb, Construct Core, Fusion
    Matrix, Sentinel Beacon, Singularity Core.
  - *Poco contraste, se ven apagados:* Nullsteel Reaver (0,17, casi una mancha negra), Thorn Lash
    y Revenite Lash (0,25), Apprentice Wand y Primal Totem (0,26), Starlit Wand y Revenite Scepter
    (0,31), Resonant Crossbow (0,33). Vanilla va de 0,37 a 0,86.
  - *Contorno claro:* Damaged Circuit (marco claro, se lee como un cuadro), Crimson Reliquary,
    Primal Convergence, Primal Totem, Primordial Covenant, Nightfall Barrier, Soulforged
    Greatsaber, Crimson Requiem y tres puñetazos (Molten, Mythril, Thornfist).
  - *Sombreado de almohada:* Glacial Shield, Bonewarden Sabre, Molten Gutripper, Thornrender.
  - *Estilo, no error:* la "luz desde abajo" de 15 espadas es el filo templado de las katanas; el
    ruido de la Scrap Pistol, sus remiendos. Lo mismo el Beastlord's Collar, a revisar a ojo.
  - Falta pasar las armaduras (hojas grandes: de una en una) y los proyectiles.
- **P2 · Textos de la interfaz** que siguen escritos en el código y no en `en-US.hjson`.
- **P3 · Paneles de abajo a la izquierda:** cada uno usa su propio margen fijo; falta un ayudante
  común en `EterniaUI`.
- **P3 · Aviso de compilación** en `Content/Players/HeldItemOnBackLayer.cs:80`: escribir
  `TileID.Dirt` en vez de `0`.
- **P3 · Lector de números de vanilla:** las herramientas `ilitems`/`ilstore` se perdieron (vivían
  en una carpeta temporal). Rehacerlas en `tools/` la próxima vez que haga falta balancear.
- **P3 · Documentos viejos con datos desactualizados:** `gameplay-systems.md` (el Invocador aún
  lista al Nigromante), `technical-architecture.md` (datos de guardado de julio) y
  `testing-verification.md` (habla de 49 pruebas).

## Decisiones que esperan al dueño

- ¿Le entramos al **Energy Gunner** como siguiente subclase?
- **Puntos por nivel:** ¿se ajustan a lo que dicen las simulaciones?
- **Armas de puño:** ¿pasada de balance contra vanilla?
- **Keystones:** ¿el +25 se queda?
- **Rendimientos decrecientes** en stats: ¿sí o no?
- **#dev-log del Discord:** ¿conectar el webhook de GitHub? (la URL va solo al portapapeles).
- **Plugin de Aseprite** (OpenScaleOrg, trae 5 de las skills pedidas: pixel-art, pixel-animation,
  pixel-dithering, sprite-export, aseprite-live): ¿instalarlo? Necesita instalar `uv` (Python),
  un servidor con 125 herramientas y una extensión en Aseprite (`D:\aseritee\build\bin`) que pide
  acceso a red. Y choca con D-028: el arte del mod sale de scripts, no se dibuja a mano. Sin
  instalar (2026-12-04).

## Riesgos

- **El disco C: anda justo de espacio** (se llenó por completo el 2026-12-04; tras liberar quedaron
  4,4 GB). Sin espacio fallan la compilación, git, OneDrive y el juego. Si un comando falla sin
  motivo claro, revisar primero el espacio libre.
- **La carpeta del mod está dentro de OneDrive.** OneDrive puede bloquear archivos mientras
  sincroniza (falla la compilación con "archivo en uso") o crear copias en conflicto. Si pasa,
  pausar OneDrive mientras se compila.
- **240 commits sin subir a GitHub** (según git). La única copia completa está en este PC y en
  OneDrive. Conviene hacer `git push` cuando el dueño lo autorice.
- **tModLoader se actualiza solo por Steam** (pasó de 2026.8.3.0 a 2026.10.3.1). Una actualización
  puede cambiar métodos. Tras cada actualización: compilar y abrir el juego.
- **tModLoader reescribe `en-US.hjson` al cargar.** Si esas líneas automáticas entran en un commit,
  ensucian el historial. Nunca añadirlas a un commit.
- **Las pruebas revisan el código, no el juego.** Algo puede pasar las 184 y fallar al jugar.
- **Discord:** publicar o borrar no se deshace del todo. Todo es simulación hasta el sí del dueño,
  nunca se borran mensajes y el token no sale de `%USERPROFILE%\.eternia`.
- **Multijugador:** lo visual que otros ven de ti (aura del Guardián, funda en la espalda) usa
  datos locales y puede no verse en los demás. No afecta al juego.
