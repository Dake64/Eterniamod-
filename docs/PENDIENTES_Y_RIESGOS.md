# Pendientes y riesgos

Aquí van los bugs, las dudas y lo que falta probar. Cuando algo se resuelve, se marca
**RESUELTO (fecha)** y se deja una línea de cómo; no se borra. El historial anterior (julio a
octubre) está en `roadmap-known-issues.md`.

Prioridad: **P1** = antes de publicar · **P2** = pronto · **P3** = cuando haya tiempo.

## Pruebas que faltan (dentro del juego)

- ~~**P1 · Cargar la 0.9 con tModLoader 2026.10.3.1.**~~ **RESUELTO (2026-12-05):** cargó sin
  errores al publicarla (`client.log`).
- **P1 · Lo nuevo de la 0.9, ya publicado y sin jugar:** topes de nivel, el Despertar a nivel 20,
  LIMIT BROKEN y el Gunslinger completo. Lista paso a paso: `docs/PRUEBA_0.9.md`. Vigilar
  #bug-reports.
- **P1 · Multijugador con dos clientes** contra un servidor: nunca se ha hecho. Lista de qué
  revisar en `roadmap-known-issues.md` (sangrado visible en el otro cliente, Códice en los dos,
  EXP repartida por daño, medidor de daño del jefe). Incluir ahora al Gunslinger y sus puntos
  débiles.
- **P2 · Subclases publicadas sin jugar:** Cursed Mage, Elementalist y Archer. Esperar reportes
  en el Discord.
- **P2 · Personaje nuevo:** la lista "FIRST STEPS" bajo la barra de EXP y el mensaje con las
  teclas reales; debe desaparecer al equipar el Alma de clase.
- **P1 · La funda en la espalda (D-034):** arreglada el 2026-12-04 (se dibujaba transparente:
  tomaba `drawInfo.itemColor`, que vale 0 mientras no se usa el ítem). Sin ver en el juego:
  `docs/PRUEBA_0.9.md`, prueba 2, paso 5. Si sale mal colocada o del revés, ajustar el
  desplazamiento (-6 px) y el giro en `HeldItemOnBackLayer.cs`.
- **P2 · Los proyectiles animados (2026-12-05):** 20 con frames y casi todos con estela
  (`ProjectileFx`). Sin ver en el juego: `PRUEBA_0.9.md`, prueba 7. Mirar sobre todo dos cosas:
  - **Alineación.** Los dardos llevan la caja de golpe en la cabeza (`headFirst`). Los tajos
    Soul Slash y Prototype Energy Slash ahora se dibujan centrados en su caja. Que el dibujo de
    tModLoader los dejaba descentrados se dedujo de cómo vanilla coloca el sprite (y de que
    existan `DrawOffsetX` y `DrawOriginOffsetY`), pero no se ha visto.
  - **Ritmo.** El de cada animación se ajusta con el segundo número de `ProjectileFx.Animate`.
- **P2 · El Eterno sin forma (2026-12-05, D-050):** sin ver en el juego (`PRUEBA_0.9.md`,
  prueba 7, paso 4). Revisar:
  - que flotar se vea bien: la cola acaba unos 2 píxeles de arte sobre la línea del suelo;
  - que sentado encaje en la silla;
  - que el gorro de fiesta (`HatOffsetY` 4 en `EternalNPC.cs`) caiga sobre la capucha (su pico
    está en la misma fila que el del dibujo viejo);
  - que de noche se distinga: es oscuro a propósito y solo lo ilumina su farol.
  - El rediseño humano del mismo día (capucha dorada, capa, botas) lo rechazó el dueño; no se
    guardó en ningún commit.
- **P3 · Idea: que el Eterno ondule también quieto.** Hoy, parado, usa un solo dibujo, como
  todos los NPC del pueblo (`AnimationType = NPCID.Guide`). Hacerlo necesitaría su propio
  `FindFrame` y probar que no rompa sentarse ni lanzar. Solo si el dueño lo pide.

## Por hacer

- ~~**P1 · Publicar la 0.9**~~ **HECHO (2026-12-05):** subida por el dueño y verificada
  (SHA-256 igual al build local); anunciada; guías, #mod-news y el hilo "Level caps" (Added) al
  día. Detalle en `change-log.md`.
- **P1 · La descripción de la página del Workshop es la de septiembre:** habla del Gunner y su
  Momentum, dice "Twelve subclasses" y no trae la invitación al Discord. tModLoader no la cambia
  al actualizar. El dueño la pega a mano en Steam ("Editar título y descripción") desde
  `description_workshop.txt`.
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
  - *Piezas flotando sueltas:* ~~las bobinas de los tres railguns y las patas de Command Chip y
    Prototype Learning Module~~ **RESUELTO (2026-12-04)**. ~~Soul Ascension, Gale Scepter, Storm
    Orb, Construct Core, Fusion Matrix, Sentinel Beacon, Singularity Core~~ **RESUELTO
    (2026-12-05):** 0 sueltos medidos.
  - *Poco contraste, se ven apagados:* ~~Nullsteel Reaver (0,17)~~ **RESUELTO (2026-12-04)**.
    ~~Thorn y Revenite Lash, Apprentice Wand, Primal Totem, Starlit Wand, Revenite Scepter,
    Resonant Crossbow~~ **RESUELTO (2026-12-05):** ahora de 0,45 a 0,57 (vanilla: 0,37-0,86).
  - ~~*Los 18 látigos tienen la misma silueta de lupa*~~ **RESUELTO (2026-12-05):** mango y
    cordón en S como vanilla (`WhipCoilPath` en `sprite-kit.ps1`), con una marca por familia.
  - ~~*Contorno claro:* Damaged Circuit, Nightfall Barrier, Primal Totem, Primal
    Convergence~~ **RESUELTO (2026-12-05)** (Nightfall Barrier: el disco de sombra era del
    color del contorno, 0 % → 81 %; ahora lleva corona). Los demás son estilo, ver la skill:
    Soulforged Greatsaber, Crimson Requiem y los tres puñetazos (lo que brilla), Crimson
    Reliquary (vidrio, como las pociones de vanilla) y Primordial Covenant (gemas en el borde).
  - *Sombreado de almohada:* Bonewarden Sabre, Molten Gutripper, Thornrender: vanilla hace lo
    mismo en sus espadas curvas (Muramasa +0,95). Glacial Shield: el rombo de hielo del centro
    brilla a propósito. Se dejan.
  - *Estilo, no error* (lista completa en la skill `eternia-sprites`): la luz de las katanas, el
    ruido de la Scrap Pistol, el contorno claro de lo que brilla, las chispas de las
    animaciones, el poco contraste de los proyectiles de energía, los cascos con cresta.
  - ~~Falta pasar las armaduras~~ **HECHO (2026-12-05):** iconos medidos; arreglados Carnifex
    (0,32 → 0,48) y el halo de Legion Regalia. Las hojas puestas solo cambiaron de color.
  - **Sin ver en el juego:** todo lo anterior (ver `PRUEBA_0.9.md`).
- **P2 · Textos de la interfaz** que siguen escritos en el código y no en `en-US.hjson`.
- **P3 · Paneles de abajo a la izquierda:** cada uno usa su propio margen fijo; falta un ayudante
  común en `EterniaUI`.
- ~~**P3 · Aviso de compilación** en `Content/Players/HeldItemOnBackLayer.cs:80`.~~ **RESUELTO
  (2026-12-04):** `createTile > -1` (-1 = "no coloca nada"); compila sin avisos.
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
- ~~**Látigos:** ¿rediseño la silueta de los 18?~~ **HECHO (2026-12-05).**
- **Proyectiles por arma:** las tres familias que cambian de dibujo según el arma (`ManaBolt` del
  Infinito, `CurseBolt` del Maldito, `ElementalArsenalBolt` del Elementalista: 46 dibujos) ya
  giran, tiemblan y dejan estela por código, pero no tienen frames. ¿Se animan también? Es
  trabajo largo: un diseño de 4 frames por dibujo y que su `PreDraw` lea el frame.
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
- ~~**240 commits sin subir a GitHub.**~~ **RESUELTO (2026-12-04):** `git push` con el sí del
  dueño; la rama `soul-penalty-english-townnpc` quedó al día en GitHub (`b72e0e7`).
- **tModLoader se actualiza solo por Steam** (pasó de 2026.8.3.0 a 2026.10.3.1). Una actualización
  puede cambiar métodos. Tras cada actualización: compilar y abrir el juego.
- **tModLoader reescribe `en-US.hjson` al cargar.** Si esas líneas automáticas entran en un commit,
  ensucian el historial. Nunca añadirlas a un commit.
- **Las pruebas revisan el código, no el juego.** Algo puede pasar las 184 y fallar al jugar.
- **Discord:** publicar o borrar no se deshace del todo. Todo es simulación hasta el sí del dueño,
  nunca se borran mensajes y el token no sale de `%USERPROFILE%\.eternia`.
- **Multijugador:** lo visual que otros ven de ti (aura del Guardián, funda en la espalda) usa
  datos locales y puede no verse en los demás. No afecta al juego.
