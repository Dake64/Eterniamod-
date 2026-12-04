# Estado actual

Última actualización: **2026-12-04**. Se reescribe al final de cada sesión.

## Versiones

- **Publicada en el Workshop:** 0.8 (commit `9ffba42`, 2026-10-07), armada con tModLoader 2026.8.3.0.
- **En desarrollo:** 0.9 (`build.txt` ya dice 0.9). No publicada. Hay un `.tmod` de prueba
  armado el 2026-10-07, solo para validar.
- **Rama de trabajo:** `soul-penalty-english-townnpc` (último commit `f05acdb`). `master` está muy
  atrás y, según git, GitHub no tiene los últimos 240 commits de esta rama (no se ha hecho
  `git push`).

## Qué funciona (comprobado 2026-12-04)

- **Compila** con el tModLoader actualizado (2026.10.3.1), con un solo aviso menor en
  `Content/Players/HeldItemOnBackLayer.cs:80` (pide escribir `TileID.Dirt` en vez de `0`).
- **Las 184 pruebas automáticas pasan.** Ojo: revisan el código, no el juego.
- **8 subclases terminadas** (lista oficial en `Content/Progression/ReleaseState.cs`): Swordsman,
  Fighter, Guardian, Infinity Mage, Cursed Mage, Elementalist, Archer y Gunslinger. Cada una tiene
  mecánica, habilidad en la Q, rama completa del árbol, escalera de armaduras, familia de
  accesorios y arsenal balanceado contra vanilla.
- Sistemas base: Almas y castigos, niveles y stats, árbol de pasivas, el Despertar, el Eterno
  (NPC con tienda), Prototipos 01 y 02, Códice de Jefes, rarezas de enemigos, Ascensión del Alma,
  pociones y tónicos, multijugador básico (sangrado, EXP repartida por daño, Códice).
- **Contenido:** 447 objetos y 3 NPC/jefes (tabla completa en `CONTENIDO.md`).

## Hecho pero SIN probar dentro del juego

- Lo nuevo de la 0.9: **topes de nivel** (cada jefe sube el tope, de 10 a 100), **el Despertar a
  nivel 20** y la animación **LIMIT BROKEN**.
- **El Gunslinger** completo, incluidos los 15 sprites nuevos de sus armas (`f05acdb`).
- El Cursed Mage, el Elementalist y el Archer: publicados en la 0.7 y la 0.8, pero el dueño no
  los ha jugado; se esperan reportes de los jugadores.
- Que el mod cargue bien con tModLoader 2026.10.3.1 (compila, pero no se ha abierto el juego).

## A medias (10 subclases)

- **Se ven en el árbol, pero aún cambian:** Energy Gunner, Necromancer, Beast Tamer, Advanced
  Summoner, Tech Summoner.
- **Ocultas en el árbol** (su rama no se muestra): Berserker, Stunner, Yoyo Master, Arcane Bard,
  Virtuoso.
- El juego avisa en cada una que "todavía se está construyendo".

## Roto o con dudas

- Nada roto conocido en la compilación ni en las pruebas.
- Pendientes y riesgos abiertos: ver `PENDIENTES_Y_RIESGOS.md` (la prueba de multijugador con
  dos clientes nunca se ha hecho).

## Siguiente paso concreto

1. **Abrir el juego** con la 0.9 y comprobar que carga sin errores con el tModLoader nuevo
   (mirar `client.log`). Probar: un personaje nuevo, subir al nivel 10, ver el tope y el LIMIT
   BROKEN al matar un jefe, y un Gunslinger en hardmode.
2. Con eso, publicar la 0.9 (el dueño la sube; luego se verifica, se anuncia y se responde el
   hilo "Level caps" de goober en el Discord).
3. Después, la siguiente subclase: **Energy Gunner** (recomendado). Diseñarla primero con
   `/grill-me`.

## Esta sesión (2026-12-04)

- Se instaló la skill **grill-me** (en `C:\Users\USUARIO\.claude\skills\`). rtk y caveman no se
  instalaron (ver la conversación: riesgos de seguridad y choque con las reglas).
- Se creó la estructura de documentos: `CLAUDE.md`, `PROYECTO.md`, este archivo,
  `DECISIONES.md`, `PENDIENTES_Y_RIESGOS.md`, `REFERENCIA_TMODLOADER.md` y `CONTENIDO.md` (con su
  generador `tools/gen_content_table.ps1`).
- Guardado en un commit con el sí del dueño ("si haz el commit"). Pruebas: 184/184.
- Se buscaron skills de sprites y desarrollo de juegos: ninguna pública sirve tal cual (IA de
  pago, Python, sin escala 2x2). El dueño eligió una propia: la skill **`eternia-sprites`**
  (`.claude/skills/`) y el revisor **`tools/sprite_check.ps1`**, que compara cada sprite con su
  par de vanilla. Auditoría de 337 iconos: 48 con avisos; la lista está en
  `PENDIENTES_Y_RIESGOS.md` ("Sprites a mejorar").
- El disco C: se llenó a mitad de la sesión; el dueño liberó espacio (quedaban 4,4 GB).
- Se revisaron las 27 skills pedidas en 6 repositorios. Instaladas sin cambios (fuera del repo,
  en `%USERPROFILE%\.claude\skills`): `game-feel`, `game-ai`, `game-research-websearch`. Creadas
  para Eternia en `.claude/skills/`: `eternia-balance`, `-design`, `-testing`, `-debugging`,
  `-csharp`, `-vfx`, `-ui`, `-sound`, `-localization`, `-docs`, `-vanilla-research` (D-049; detalle
  en `change-log.md`). El plugin de Aseprite queda a decisión del dueño (`PENDIENTES_Y_RIESGOS.md`).
  Ningún código cambió; pruebas 184/184.

**Siguiente paso con los sprites (cuando el dueño quiera):** arreglar primero las piezas que
flotan (railguns, chips) y los sprites apagados (Nullsteel Reaver, los látigos Thorn/Revenite),
regenerando desde `tools/` y revisando cada uno con `sprite_check.ps1`.
