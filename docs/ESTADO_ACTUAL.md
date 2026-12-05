# Estado actual

Última actualización: **2026-12-05**. Se reescribe al final de cada sesión.

## Versiones

- **Publicada en el Workshop:** 0.8 (commit `9ffba42`, 2026-10-07), armada con tModLoader 2026.8.3.0.
- **En desarrollo:** 0.9 (`build.txt` ya dice 0.9). No publicada. El `.tmod` de prueba se volvió
  a armar el 2026-12-05 a las 12:21, con todo lo de ayer y hoy (la funda y todos los sprites) y
  tModLoader 2026.10.3.1 (`tmod-inspect`: ETERNIA 0.9, 801 archivos). Solo para probar; no subido.
- **Rama de trabajo:** `soul-penalty-english-townnpc`, **al día en GitHub** (push del 2026-12-04,
  `b72e0e7`). `master` está muy atrás.

## Qué funciona (comprobado 2026-12-04)

- **Compila** con el tModLoader actualizado (2026.10.3.1), sin avisos ni errores.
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
- **La funda en la espalda**, arreglada el 2026-12-04 (antes se dibujaba transparente).
- **Los sprites redibujados** el 2026-12-04 y 05: 58 PNG del mod. Entre ellos, los 18 látigos
  (iconos y hojas animadas), varitas, cetros, tótems, estandartes, Resonant Crossbow, Nightfall
  Barrier, el oso invocado y el set Carnifex (detalle en `change-log.md`).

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

1. **Abrir el juego** con la 0.9 y seguir `docs/PRUEBA_0.9.md` (5 pruebas, unos 45 min: que
   cargue, personaje nuevo, tope de nivel y LIMIT BROKEN, el Despertar a nivel 20, el
   Gunslinger; más la 6, opcional, de los látigos y sprites nuevos). Después, Claude lee el
   `client.log`.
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
  Ningún código cambió; pruebas 184/184. Guardado en el commit `b72e0e7`.
- `git push` hecho con el sí del dueño: GitHub tiene toda la rama.
- Se armó el `.tmod` de la 0.9 (juego cerrado) y se escribió `docs/PRUEBA_0.9.md`, la lista para
  probarla dentro del juego.
- "Mejora todo lo que puedas" con las skills nuevas (detalle en `change-log.md`):
  - **La funda en la espalda (D-034)** por fin tiene causa y arreglo: se dibujaba transparente
    (`drawInfo.itemColor` vale 0 mientras no se usa el ítem). Ahora toma la luz donde estás. Se
    quitó el diagnóstico que llenaba el `client.log` y el único aviso de compilación. La prueba
    que exigía el fallo ahora exige el arreglo.
  - **Sprites** regenerados desde `tools/` y medidos con `sprite_check.ps1`: las bobinas de los
    railguns y las patas de los chips ya no flotan; Nullsteel Reaver pasa de contraste 0,17 a 0,40.
    Cambiaron exactamente esos 6 PNG.
  - Revisado sin cambios: el código que corre cada tick no crea basura, y no queda registro por
    cuadro en el log.
  - CHANGELOG 0.9 (los tres textos) y `PRUEBA_0.9.md` (prueba 2, paso 5: la funda) al día.
  - Compila sin avisos, 184/184 pruebas, `.tmod` rearmado. **Nada de esto se ha visto en el juego.**
  - Sin guardar en git todavía: falta el sí del dueño.

## Esta sesión (2026-12-05): "mejora todos los sprites y las animaciones" (TERMINADO)

Todo regenerado desde `tools/` (nunca a mano), medido antes y después con `sprite_check.ps1`
contra su par de vanilla y comprobado con huellas SHA1: solo cambiaron los PNG buscados. Detalle
en `change-log.md` (2026-12-05).

- **Los 18 látigos** con la silueta de vanilla (mango y cordón en S; `WhipCoilPath` y
  `PathMarks` en `sprite-kit.ps1`) y una marca por familia. Las hojas animadas del de cuero y el
  de entrenamiento, trenzadas (contraste 0,24 → 0,44 y 0,36 → 0,55; vanilla 0,55).
- **Iconos:** varitas, cetros (brillo en la gema), tótems, Damaged Circuit, estandartes, Gale,
  Storm Orb, Soul Ascension, **Resonant Crossbow** (era una cruz gris; ahora una ballesta de
  latón) y **Nightfall Barrier** (era un huevo negro; ahora un eclipse con corona).
- **Animación:** el oso invocado solo saca garras bajo la pata que pisa.
- **Armaduras:** iconos medidos; Carnifex (0,32 → 0,48) y el halo de Legion Regalia arreglados.
- **Revisado y dejado** (vanilla hace lo mismo): luz de las katanas, contorno claro de lo que
  brilla, chispas de efectos, proyectiles de energía, vidrio, cascos con cresta. Anotado en la
  skill `eternia-sprites`, para no "arreglarlo" otra vez.
- De la auditoría del 2026-12-04 ya no queda ningún icono con poco contraste ni piezas sueltas.
- CHANGELOG 0.9 en los tres textos (Workshop: 7769 de 7900), `PRUEBA_0.9.md` (prueba 6),
  `PENDIENTES_Y_RIESGOS.md` y la skill, al día.
- Compila sin avisos; 184/184 pruebas; `.tmod` rearmado. **Nada de esto se ha visto en el juego.**
- **Sin guardar en git:** 62 PNG, 7 scripts de `tools/`, el arreglo de la funda y los documentos
  (de ayer y de hoy). Falta el sí del dueño. `en-US.hjson` aparece cambiado, pero eso lo hizo
  tModLoader: no entra al commit.
