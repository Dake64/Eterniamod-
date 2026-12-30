# Estado actual

Última actualización: **2026-12-30**. Se reescribe al final de cada sesión.

## Lo último: logo nuevo y fotos para Steam (D-105) (2026-12-30)

El logo es el cristal del Alma con cuatro fuegos (`node tools/gen_icon.js`); se ve en el juego al compilar y en Steam con la próxima versión publicada. En
`docs/steam` hay ocho fotos para la página y cómo subirlas: **de la 1 a la 6 valen para la 0.12; la 7 y la 8, cuando salga la siguiente**. Las sube el dueño a
mano. Steam ya aprobó la 0.12.

## Antes: primero cazas, luego domas: las lecciones del Beastkeeper (D-104) (2026-12-30, commit `e6cfdcb`)

Para domar una especie hay que llevarle al Beastkeeper unas piezas de lo que suelta (una vez por especie, en su página de la guía). El Slime es gratis y lo que
ya estaba en el Establo cuenta. Ocho piezas nuevas. Compila, 248/248 pruebas y las 23 lecciones medidas en el motor real; **sin ver en el juego ni en dos
jugadores**. Con el personaje Kit: `/eternia cocinero todo`. Qué mirar, en `PENDIENTES_Y_RIESGOS.md`.

**Siguiente:** que el dueño lo mire, junto con el medidor (D-102) y la vuelta de `comando-de-prueba.md`. La **0.12.1 sigue en pausa** hasta que él diga.

## Antes: el Beastkeeper, el cocinero de bestias, y su guía (D-103) (2026-12-30, commit `7ac1c5b`)

Un NPC del pueblo que llega cuando alguien es Invocador, vende una red y cuatro comidas sencillas y te presta el Field Guide: las 23 criaturas, dónde viven
y qué comen, con su dibujo en sombra hasta que las ves. Compila, 247/247 pruebas, medido en el motor real y visto pintado fuera del juego; **sin ver en el
juego**. Hay que darle a "Compilar y recargar"; con el personaje Kit, `/eternia cocinero` lo trae. Qué mirar, en `PENDIENTES_Y_RIESGOS.md`.

## Antes: el medidor de daño del jefe, rehecho (D-102) (2026-12-28)

La cara del jefe, tu cabeza, el color de su rareza y una gráfica viva de tu daño por segundo. Compila, 246/246 pruebas y visto pintado fuera del juego;
guardado y subido a GitHub, **sin ver en el juego**. Hay que darle a "Compilar y recargar". Qué mirar, en `PENDIENTES_Y_RIESGOS.md`.

**Siguiente:** que el dueño lo mire y siga con la vuelta de `comando-de-prueba.md`. La **0.12.1 está en pausa** hasta que él diga (2026-12-28: "todavia no
prepares nada que todavia hay q checar cosas del mod").

## Antes: un comando para probar cualquier subclase contra cualquier jefe (D-101) (2026-12-27)

`/eternia kit swordsman plantera` te deja listo para ese jefe. Solo en este PC y solo con un personaje y un mundo llamados "Kit...". Cómo se usa y
una vuelta para verlo todo: `comando-de-prueba.md`. Compila, 246/246 pruebas y los 228 kits medidos en el motor real; **sin escribirlo en el juego**.
La rama está subida a GitHub, con el medidor de D-102 incluido (el repositorio es público).

**Siguiente:** que el dueño dé la vuelta de `comando-de-prueba.md`; con lo que diga, la **0.12.1**.

## Antes: las criaturas suben de nivel con cualquier Invocador (D-100) (2026-12-27)

Antes solo con un Beast Tamer. Compila, 245/245 pruebas y medido en el motor; guardado, **sin ver en el juego**.

## Antes: jinetes por el suelo y Terraspark con alas (D-098 y D-099) (2026-12-27)

Las invocaciones con patas (jinetes, soldados, constructos, gólems) te siguen en fila por el suelo y ya no en filas por el aire. Accesorio nuevo,
**Winged Terraspark Boots**: las Terraspark y el par de alas que quieras en un hueco. Compila, 245/245 pruebas y medido en el motor real;
guardado (`6ef5e9c` y el commit siguiente), **sin ver en el juego ni en multijugador**. Detalle en `change-log.md`; qué mirar, en `PENDIENTES_Y_RIESGOS.md`.

**Siguiente:** que el dueño lo juegue; si sale una **0.12.1** (la 0.12 subida lleva la cortina de los látigos); y la primera de las tres bestias grandes nuevas, el Ashfang Wyvern.

## Antes: el Prototype-02 completo, en el juego (D-097) (2026-12-27)

Ocho brazos, un par y un arma por Alma, corona y un halo con los cuatro fuegos; pelea con los ataques de las cuatro formas del 01: uno a la vez,
luego dos, luego tres y cuatro. Entrada, cambio de fase, muerte, cabeza del mapa, Códice y botín nuevos. Compila, 244/244 pruebas y visto entero en
el banco de jefes y peleado en el motor real; commit `d1856b4`, **sin ver en el juego ni en multijugador**. Hay que darle a "Compilar y recargar". Detalle en
`prototype02-design.md` y `change-log.md`; qué mirar, en `PENDIENTES_Y_RIESGOS.md`.

## Antes: accesorios de clase, alas y armas de Terraria en las recetas (D-094 a D-096) (2026-12-27)

Doce accesorios nuevos (una línea de tres por clase), nueve alas (dos por clase y las Fourfold) y 59 armas de subclase que piden una de Terraria.
Compila, 243/243 pruebas y medido en el motor real; commits `4ad1df5` y `00463ee`, **sin ver en el juego ni en multijugador**. Detalle en `change-log.md`; qué mirar, en `PENDIENTES_Y_RIESGOS.md`.

## Antes: tus invocaciones ya no matan lo que podrías domar (D-093) (2026-12-27)

La criatura cae rendida si llevas su comida o si aún no tienes una de su especie; en el suelo no la tocan. Compila, 240/240 pruebas y medido en
el motor real con las 23; commit `db2aa09` (con D-091 y D-092), **sin ver en el juego ni en multijugador**. Detalle en `change-log.md`; qué mirar, en
`PENDIENTES_Y_RIESGOS.md`.

## Antes: las invocaciones tienen vida cuando no hay enemigos (D-092) (2026-12-27)

Contigo parado dejan la fila y cada una pasea, se para, mira y hace algún gesto suyo; cuando te vas, te siguen. Compila, 240/240 pruebas y
medido en el motor real junto a las de vanilla; **sin ver en el juego ni en multijugador**. El dueño ya lo compiló (`.tmod` del 27 de
diciembre, 13:35), sin D-093. Detalle en `change-log.md`; qué mirar, en `PENDIENTES_Y_RIESGOS.md`.

## Antes: las invocaciones te siguen y ocupan según su tamaño (D-091) (2026-12-27)

Legión, drones, falange y bestias van en fila detrás de ti y esperan a que te alejes para moverse. Pequeñas ½ hueco, normales 1, grandes 2,
de leyenda 3, con el daño en proporción; la PRIMAL FORM baja a x1,8 / x1,4 / x1,1. Compila, 240/240 pruebas y medido en el motor real;
**sin ver en el juego ni en multijugador**. Detalle en `change-log.md`; qué mirar, en `PENDIENTES_Y_RIESGOS.md`.

## Antes: las cinco bestias grandes, en el juego (D-090) (2026-12-26, commit `c162986`)

Griffin, Manticore, Phoenix, Hydra y Star Dragon con su dibujo nuevo, enormes de salvajes y pequeñas de domadas; pelean por turnos (rondan,
avisan, atacan, descansan) y se cansan con poca vida. La PRIMAL FORM es el tamaño salvaje. Compila, 239/239 pruebas y probado en el motor real;
**sin ver en el juego ni en multijugador**. Detalle en `change-log.md` y `beast-tamer-taming.md`; qué mirar, en `PENDIENTES_Y_RIESGOS.md`.

**Siguiente:** que las pruebe. Después, las tres grandes
nuevas una a una (Ashfang, Rimeback, Stormhorn), las cuatro de antes del Muro y, al final, montar a la líder.

## Antes: látigos más finos y largos (D-088) y toda bestia rendida cae (D-089) (2026-12-26)

Los 19 látigos, más delgados; 14 llegan más lejos, cerca de vanilla. Una criatura domable cae y se queda quieta en cuanto el látigo la deja al
20 % de vida, lleves o no su comida; la comida decide si puede morir. Compila, 239/239 pruebas y probado en el motor real con las 23 especies;
**sin ver en el juego ni en multijugador**. Detalle en `change-log.md`; qué mirar, en `PENDIENTES_Y_RIESGOS.md`.

**Guardado en seis commits el 2026-12-26 (sí del dueño), sin `push`:** campamento de las invocaciones `b87e85e`, medidores y aperturas `360ab78`,
huecos `a90c828`, látigos `39b1ecc`, domar `49ac001` y los dibujos de las doce bestias `c05d4ab`. Cada uno compila y pasa sus pruebas por separado.

**Siguiente:** que el dueño pruebe la 0.12 y todo esto; si sale una 0.12.1. **Ojo: el disco C: tiene menos de 2 GB libres** (lleno, falla git y la compilación).

## Antes: las bestias del Beast Tamer, en dibujo (2026-12-26)

El dueño: "te inspires en monster hunter [...] que se sientan que si es un domador de bestias, mete cosas exotias y fantasticas" y, con una lámina
de otro artista como referencia de **estilo** (no se copia): "que te de miedo y metele contraste de colores y mas detalles". Doce bestias dibujadas en
`tools/beasts/` (`node tools/beasts/show.js <salida.png>`): las cinco que ya existen (Griffin, Manticore, Phoenix, Hydra, Star Dragon), las tres
grandes de la fase 2 (Ashfang, Rimeback, Stormhorn) y cuatro nuevas para antes del Muro (Thornmane Raptor, Geodeback, Wreckback Crab, Lanternbeak).
**Son solo dibujos:** el juego sigue usando los sprites de antes y no hay ni una línea de código nueva.

**Siguiente:** el sí del dueño al aspecto y a la propuesta de juego (señales antes de atacar, partes que se rompen, huir cojeando y dormir, ataques
propios, montar al líder, pocas y grandes). Después, por pasos: las cinco que existen, las tres grandes una a una, las cuatro nuevas.

## Antes: los huecos de invocación (2026-12-26, D-087)

El dueño: "balancea los espacios de minions y aparte" (llegó cortado: **preguntar qué era lo otro**). Tope por etapa 6 / 8 / 9 / 11 / 13 / 15; antes
se juntaban hasta 18 (vanilla, 9). Compila, 238/238 pruebas, **sin ver en el juego**. Detalle en `change-log.md`; qué mirar, en
`PENDIENTES_Y_RIESGOS.md`.

**Siguiente:** que el dueño diga qué era "aparte"; si sale una 0.12.1.

## Antes: un medidor y una apertura para cada subclase (2026-12-26, D-086)

El dueño: "mejorar visualmente las habilidades de las subclases asi como su barra de cargar [...] que fueran unicas pero que se vean bien".
Once medidores dibujados (ojo, tambor, celda, corona, zarpa, engranaje, puño, elemento, escudo, gota de maná y frasco) en vez de barras
planas, y doce aperturas de la Q detrás del personaje. El escudo, la gota y el frasco, tras la captura del dueño. Compila, 237/237 pruebas; visto solo en imágenes hechas con el código real, **sin ver en el juego ni en multijugador**.
Detalle en `change-log.md`; qué mirar, en `PENDIENTES_Y_RIESGOS.md`.

**Siguiente:** que el dueño lo vea en el juego; decidir los commits (el campamento por un lado, esto por otro) y si sale una 0.12.1 con la
cortina de los látigos, el campamento y esto. Entonces, CHANGELOG para jugadores y las guías que dicen "sobre tu cabeza, la barra".

## Antes: las invocaciones esperan a tus lados (2026-12-26)

Campamento único (`SummonCampPlayer`) para la legión, los drones, la falange y las bestias domadas. Medido en el motor, **sin ver en el juego**.
Detalle en `change-log.md`.

## Antes: la cortina bajo los látigos (2026-12-26)

El dueño la vio jugando la 0.12: una franja enorme colgaba de cada látigo. Arreglada (también en la onda de choque de los Prototipos);
compila, 235/235 pruebas, **sin ver en el juego**. **La 0.12 subida la lleva:** el arreglo va en la próxima versión (falta que el dueño diga
cuándo). Detalle en `change-log.md`.

## Antes: la versión 0.12, SUBIDA y anunciada, y las guías en imágenes (2026-12-26, D-085, commit `2713fa9`)

El dueño: "metelo como 0.12 y prepara todo de discord con las nuevas cosas y tambien mejora las guias". Todo el código en curso es la
**0.12**; la 0.11.2 ya no hace falta (la 0.12 lleva el icono del Eterno y las invocaciones). Compila, 234/234 pruebas y el `.tmod`
carga en un servidor aislado; **sin probar en el juego**.

- **Guías:** 8 mensajes por subclase, una imagen en cada uno: mecánica, camino antes del Muro, camino en hardmode, armas (2), armaduras,
  accesorios y la guía completa como archivo. "Start here", 4. Los datos salen del juego.
- **Al cambiar un objeto:** `tools\engine-bench.ps1 -Dump tools\guides\items.json`, `node tools/gen_guides.js`, `node tools/gen_guide_tables.js`.
- **Anuncio, noticia y póster:** `docs/discord-posts/2026-12-26-0.12-*`.

**Subida por el dueño el 2026-12-26 a las 11:40** (`.tmod` de 3 099 341 bytes, 1491 archivos, SHA-256 `dcdd68d9…`; Steam la tiene: 4 856 131
bytes en total). Publicado en Discord ese mismo rato, a petición del dueño: las 13 guías, el anuncio y la noticia con su póster; el reporte
del icono del Eterno lleva la etiqueta Fixed y está archivado (`tools\discord.ps1 archive`, comando nuevo; no se borró nada). **Falta:** que Steam la apruebe. La página pública aún ofrecía el archivo anterior
(3,751 MB) al anunciarla; los jugadores tienen la 0.12 cuando diga unos 4,856 MB. Mirar también que la descripción de la página sea la nueva.

**Siguiente:** jugar la 0.12 (lo primero, las invocaciones y el Prototype-01). Lo que se publicó, por si hay que repetirlo:

    tools\discord.ps1 announce -File docs\discord-posts\2026-12-26-0.12-announcement.md -Yes
    tools\discord.ps1 guides -Yes
    tools\discord.ps1 post -To mod-news -File docs\discord-posts\2026-12-26-0.12-mod-news.md -Attach docs\discord-posts\2026-12-26-0.12-poster.png -Yes
    tools\discord.ps1 tag -Thread 1584631037504262248 -Tag Fixed -Yes

## Antes: las invocaciones arregladas y las recetas (2026-12-26, D-083 y D-084)

Compila, 234/234 pruebas; probado en el motor real con `tools/engine-bench.ps1`; **sin probar en el juego ni en multijugador**.

- **Invocaciones:** legión, drones y criaturas domadas desaparecían un instante después de llamarlas. Ya se quedan y pelean. El fallo
  es de julio: **está también en la versión pública**; sale arreglado en la 0.12.
- **Látigos:** el de otra subclase ya no desaparece en el aire: avisa de quién es. Más cinco fallos encontrados de paso
  (`change-log.md`).
- **Recetas:** cada arma y armadura se hace con la anterior de su línea. La tabla: `recetas-linajes.md`.
- **Banco de pruebas nuevo:** `powershell -NoProfile -ExecutionPolicy Bypass -File tools\engine-bench.ps1 "WispLantern|Advanced Summoner|12|400|call"`.
  Usarlo con toda arma nueva antes de darla por hecha.

Con esto se acaba la lista que dio (armas, Prototype-01, armaduras, rarezas,
minerales, recetas): toca que juegue lo hecho. Qué mirar: `PENDIENTES_Y_RIESGOS.md`.

## Antes: los minerales dibujados otra vez (2026-12-25, D-082, commit `ab84b1e`)

Compila; **sin probar en el juego**. Los seis minerales (bloque, mena y lingote), más Soul Alloy, Energy Crystal y Energetic Fragment.
Se dibujan con `node tools/gen_ores.js` (NO correr `gen_ores.ps1`). Qué mirar: `PENDIENTES_Y_RIESGOS.md`.

## Antes: las rarezas y la llegada de un jefe raro (2026-12-25, D-081, commit `ae61c2f`)

Compila, 232/232 pruebas; **sin probar en el juego ni en multijugador**. Cada rareza tiene su propio motivo en el aura, la placa,
el nombre, el arma del suelo y la escena de pantalla del jefe. Código en `Content/Rarities` y `Content/UI/BossRarityBannerUI.cs`;
arte con `node tools/gen_rarity.js`. Qué mirar: `PENDIENTES_Y_RIESGOS.md`.

## Antes: las 48 armaduras dibujadas otra vez (2026-12-25, D-080, commit `06d9281`)

Compila, 231/231 pruebas; **sin probar en el juego**. Cada set tiene un casco que se reconoce por su contorno y algo propio a la
espalda que se mueve al andar (carcaj, tanques, estandarte, alas, cañones). Se dibujan con `node tools/gen_armor_sets.js` y las
piezas de `tools/armor-forge.js`. Qué mirar: `PENDIENTES_Y_RIESGOS.md` (sobre todo con alas puestas).

## Antes: el Prototype-01 rehecho (2026-12-25, D-079, commit `2767297`)

Orden nueva del dueño: "primero que todo mejora el boss prototipo 1, en cuestion de patron de ataques y diseño y todo".
Compila, 231/231 pruebas; **sin probar en el juego ni en multijugador**. Todo en `prototype01-forms.md`, sección 8.

- **Cuerpo:** cinco dibujos nuevos hechos de piezas con articulaciones (`PrototypeRig`), cada forma con su silueta, su color
  y su cabeza en el mapa. Se dibujan con `node tools/gen_prototype.js`.
- **Pelea:** series fijas por fase y, al final de cada una, un descanso con el núcleo al aire y defensa 0.
- **Ataques nuevos:** Péndulo y Caída libre (sin Alma), espada lanzada y la corte (Guerrero), el espejo y la esfera (Mago), la
  voltereta y la larga noche (Tirador), el garfio y la jaula (Invocador).

## Antes: TODAS las armas terminadas (2026-12-25, D-077 y D-078)

La última familia (7 estandartes de la legión, 7 drones y el silbato) pelea a su manera y está redibujada; 230/230 pruebas;
**sin probar en el juego ni en multijugador**. Código en `Projectiles/Summoner` y su carpeta `SummonMoves`, textos en
`Progression/SummonGestures.cs`, dibujos en `tools/weapons/LegionStandards.js`, `DroneKits.js` y `TamerWhistle.js`. Qué
probar: `PENDIENTES_Y_RIESGOS.md`, "Pruebas que faltan".

- **Legión:** Wisp (enjambre y gran llama), Spirit (falange que para disparos), Construct (cae), Fusion (abraza), Sentinel
  (anillo), Phantom (caballería y carga), Singularity (sale de la sombra).
- **Drones:** Scout (foco), Repeater (pasadas), Tesla (cerca que guías), Plasma (bombas), Rail (francotirador), Missile
  (salva), Omega (cuña y nave de guerra).
- **Silbato:** largo, la manada viene a tu lado y nada la daña tres segundos.

**Hechas en esta ronda, un commit por familia:** espadas, puños, escudos, bastones, magia infinita, maldiciones, arcos, armas de
fuego, prototipos del laboratorio, energía, látigos e invocaciones. Fuera quedan los 12 grimorios del Necromancer y los 6
tótems viejos (preguntar al dueño).

## Versiones

- **Antes, en el Workshop: 0.11.1 EQUIVOCADA** (2026-12-23, 20:17; la 0.12 la sustituye). El dueño publicó desde el juego normal, y
  subió el código en curso: `.tmod` de 1 993 986 bytes, 1340 archivos, SHA-256 `0bf58004…`, con las armas,
  armaduras, formas del Prototype-01 y menús sin probar. **No se anunció.**
- **EN EL WORKSHOP: 0.12** (2026-12-26, esperando la aprobación de Steam): ver "Lo último".
- **SUSTITUIDA POR LA 0.12, NO SUBIR: 0.11.2** (2026-12-23), la corrección: la 0.11 más el icono del Eterno. En
  `%USERPROFILE%\.eternia\release-0.11.2` (la carpeta de la 0.11.1, renombrada); 985 archivos, 1 441 188
  bytes, SHA-256 `bcc3a0a4…`; 208/208 pruebas y carga en un servidor aislado; no abierta en el cliente. El
  dueño: cerrar Terraria, `Publicar-0.11.2.bat`, Publicar. Ya dio su sí al anuncio y a la etiqueta Fixed
  (reporte 1584631037504262248), que salen al comprobar que Steam tiene ese archivo. Dijo haberla
  subido, pero a las 20:34 Steam seguía con la de las 20:17, el **2026-12-24 también** y el **2026-12-25 a las 17:56 igual** (3 750 776 bytes; la última
  nota es la 0.11.1 y la carpeta de la 0.11.2 no se ha abierto): no se puede anunciar todavía.
  **Cuando esté subida:** pasar el código en curso a 0.11.2 (con número menor, tModLoader cargaría la
  del Workshop en vez de la local) y avisar al dueño.
- **Cómo se preparó la 0.11.1 pequeña (historia; sustituida por la 0.11.2).** Es la 0.11 publicada (commit `a6df13d`)
  más el icono de mapa del Eterno, y nada más (D-076). Vive fuera del repo, en
  `%USERPROFILE%\.eternia\release-0.11.1`; `.tmod` de 1 440 933 bytes, SHA-256 `c53d495b…`. Comparada con la del
  Workshop: 985 archivos en las dos; cambian solo la versión, las notas y el atributo de
  `EternalNPC`. Carga en un servidor aislado; **no abierta en el cliente**.
  **Para subirla (el dueño):** cerrar Terraria y abrir `Publicar-0.11.1.bat` de esa carpeta: abre el juego
  con una carpeta propia (no toca Mods, mundos ni personajes); Taller → Fuentes de Mods → ETERNIA →
  Publicar. **Después (con el sí del dueño):** anuncio, etiqueta Fixed en el reporte
  1584631037504262248, y comprobar la copia del Workshop con `tmod-inspect`.
  El código en curso también lleva ya la 0.11.1: con un número menor, tModLoader cargaría la del
  Workshop en vez de la local. La próxima versión es la 0.12 (se anuncia antes).
- **Publicada en el Workshop: 0.11** (subida por el dueño el 2026-12-16 a las 17:13; la copia del
  Workshop es 0.11, 985 archivos). Steam la dejó **esperando la aprobación de los moderadores**:
  la página pública seguía ofreciendo el archivo de la 0.10 (2,882 MB; la 0.11 pesa 3,197 MB). El
  dueño pidió anunciar igual: el anuncio (17:15, pinga a @Release Pings), el post de #mod-news con el
  póster y las 13 guías con el formato de D-066 salieron el 2026-12-16 (las guías terminaron a las
  17:38; comprobado en Discord: imágenes y guía completa adjuntas, mensajes viejos vaciados; la
  edición con archivos funciona). **Falta:** comprobar que Steam la aprobó (la página pública debe
  ofrecer 3,197 MB) y que la descripción de la página sea la nueva (si no, pegar
  `description_workshop.txt` a mano).
- **Anterior: 0.10** (2026-12-10; SHA `FBE8626B…`). Lo que sigue de la 0.9 y la 0.10 es historia.
- **0.11 (historia de cómo se preparó):**
  El dueño la pidió lista para subir ("ahora quiero que prepares todo eso para la siguiente version pa
  subirla"), y después, al pedir los proyectiles nuevos, eligió "esperar y meterlo en la 0.11".
  - **Proyectiles propios (D-065), por familias, de lo más aburrido a lo menos:**
    - **Hecho, sin jugar: el arsenal de energía** (commit `8b66c54`). 21 armas + la Energy Sidearm
      + la estrella del Celestial Beam: 23 clases en `Content/Projectiles/Ranger/Energy`, dibujos de
      `tools/gen_energy_shots.ps1`, el kit `ShotFx` (+ `FlareParticle`, `ArcParticle`),
      `EnergyShotsSourceSmokeTest`. La fuerza no cambió (los DPS de energía siguen en 0,92x-0,96x).
    - **Hecho, sin jugar: las armas de fuego** (commit `7eefc89`). 25 balas propias en
      `Content/Projectiles/Ranger/Guns` (base `GunRound`), dibujos de `tools/gen_gun_rounds.ps1`,
      `GunRoundsSourceSmokeTest`. 17 convierten la munición (8 del Gunslinger cuya firma es su bala y
      los 9 prototipos); 8 la conservan y la visten (`GunRoundLook`): Scrap Pistol, Twin Derringer,
      Chatterbox, Autoloader, Mythril Ripper, Suppressor, Chlorophyte Autogun y Training Pistol. Los
      DPS de armas de fuego no cambian.
    - **Hecho, sin jugar: los arcos** (commit `e8aa8fe`). 20 flechas propias en
      `Content/Projectiles/Ranger/Bows` (base `BowArrow`: los números y el vuelo de la flecha de madera,
      con su caída, y la marca `arrow` para que las mecánicas del Archer la lean), dibujos de
      `tools/gen_bow_arrows.ps1`, `BowArrowsSourceSmokeTest`. 10 convierten (Molten, Frostpiercer, Jungle
      Stinger, Corrupt y Crimson Hunter, Dragonbone, Eclipse, Temple Judgement, Celestial y Eternal
      Horizon); 10 conservan (Hunter's Branch, Woodland, Falcon, Mythril, Wind Whisper, Chlorophyte
      Sniper, Longbow, Nullsteel, Revenite, Training Bow). El Disparo Perfecto se dibuja más grande. La
      Resonant Crossbow (Virtuoso, cerrada) no se tocó. Los DPS de arcos no cambian.
    - **Hecho, sin jugar: la magia** (commit `68e88be`). El Nullsteel Scepter ya no dispara el rayo amarillo del
      Revenite: tiene su propio rayo violeta (`NullsteelSurge`, hereda el golpe y el arco del
      Elementalist). Los tres arsenales (Infinity, Cursed, Elementalist) siguen con un proyectil cada
      uno, porque la firma, lo que deja atrás y su economía viven juntos; pero cada arma ya tenía su
      firma y su dibujo, y ahora cada firma tiene sus motas en vuelo, su estela y su muerte, en una hoja
      de aspecto por arsenal (`ManaBoltLook`, `CurseBoltLook`, `ElementalBoltLook`), en vez de la
      misma estela de copias y el polvo de vanilla. El proyectil del Elementalist no tenía muerte; ya
      la tiene. Los proyectiles de inicio (Apprentice Wand, Arcane Focus, Cursed Apprentice Tome) y el
      Doom Orb, con estela propia. `MagicLooksSourceSmokeTest`. Los DPS de magia no cambian.
    - **Hecho, sin jugar: la última familia (látigos, puños, tajos, invocaciones)** (commit `ef35269`). Cinco
      látigos que usaban el de otro tienen el suyo (Revenite Lash, Nullsteel Lash, Beastcaller Whip,
      Fusion Lash, Circuit Lash: dibujos en `gen_whips.ps1`, los MISMOS números del que usaban). Los 19
      látigos dejan su estela en la punta y chasquean a su manera (`TipTrail`/`Crack` en
      `BaseEterniaWhipProjectile`, a mitad del golpe, como vanilla). El Soulforged Greatsaber lanza su
      propio arco dorado y doble (`SoulGreatSlash`); el del Sabre pasa de hielo a violeta. Los 13 puños
      dejan la estela del color de su nudillo y golpean cada uno a su manera (`PunchLook`) en vez del
      mismo polvo de antorcha. Las espadas del Espadachín (19 estilos) y las invocaciones ya eran únicas:
      no se tocaron. Cuatro pruebas de subclase fijaban el látigo compartido y se actualizaron (la regla
      cambió con D-065). `WhipPunchLooksSourceSmokeTest`. Ningún número cambia.
    - **Con esto, todas las familias de D-065 están hechas.**
  - **Las guías de #guides, con imágenes (D-066; hecho y guardado, sin publicar).** El dueño decidió
    el 2026-12-16 publicarlas **junto con la 0.11** (`guides -Yes` va con el anuncio, abajo). El dueño: "que
    no sea tanto texto porque abruma leer tanto"; aprobó la muestra del Swordsman ("si me gusta
    asi"). Cada guía pasa de 10-25 mensajes a DOS: un texto corto (`docs/discord-guides/<carta>.md`,
    unos 1000 caracteres) con la imagen CÓMO SE JUEGA, y la imagen TU EQUIPO con la guía completa
    adjunta como archivo. Las 26 imágenes (12 subclases + "Start here", que trae el mapa de las 12)
    salen de `tools/gen_guide_cards.ps1 -Name all`. `tools/discord.ps1 guides` ya publica así: edita
    cada post en su sitio, sube una imagen solo si cambió y vacía los mensajes viejos que sobran (no
    borra: lo prohíbe `DiscordToolSourceSmokeTest`). Simulación hecha el 2026-12-13: las 13 guías se
    editan, con 9 a 25 mensajes viejos vaciados cada una. `docs/progression-guide.md` ("Start
    here") corregida: el menú P con pestañas (no L/J/K), el Códice en el menú (no N), doce
    subclases (no dieciocho), los Prototipos nuevos y un "Still to come" sin subclases cerradas.
    Prueba nueva: `DiscordGuideCardsSourceSmokeTest`. **Sin decidir (del dueño):** si el bot puede
    borrar sus propios mensajes sobrantes de #guides; mientras tanto se vacían y se quedan.
    - **Hecho (2026-12-16): los textos de la 0.11 con los proyectiles.** Los tres CHANGELOG ya los
      nombraban (se añadieron con cada familia). El póster ganó la sección "EVERY WEAPON ITS OWN
      SHOT" (los 68 disparos de energía, balas y flechas, girados para volar a la derecha, con una
      estela de su color; `tools/gen_poster_release.ps1`). El anuncio y el post de #mod-news los
      nombran; el anuncio, también las guías nuevas de #guides. Las dos simulaciones, bien.
  - Hecho: `build.txt` 0.11; el CHANGELOG en las dos descripciones (Workshop: 7688 de 7900 el 2026-12-16) y en
    `changelog.txt`; el logo nuevo (D-064); las guías sin subclases cerradas; el póster
    (`docs/discord-posts/2026-12-13-0.11-poster.png`, de `tools/gen_poster_release.ps1`).
  - Lleva: los Prototipos nuevos (D-056 a D-059), las 204 armas redibujadas (D-060), las subclases a
    medias cerradas (D-061), la interfaz de relicario (D-062), los accesorios del Guerrero (D-063) y
    el logo (D-064).
  - **El `.tmod` está armado (2026-12-16, 17:03, `dotnet build` con el juego cerrado):** 0.11, 985
    archivos, con los proyectiles nuevos (comprobado con `tmod-inspect`: `SoulGreatSlash`,
    `ReveniteLashProjectile`, `TeslaOrb`, `HellfireRound`, `MoltenArrow`, `NullsteelSurge`). La fecha
    de la 0.11 pasó a **2026-12-16** en las dos descripciones (si se sube otro día, cambiarla).
  - **Falta:** que el dueño la suba desde el juego (Workshop > Publish; tModLoader la vuelve a armar).
    Después, con su sí: `announce -File docs\discord-posts\2026-12-13-0.11-announcement.md -Yes`,
    `post -To mod-news -File docs\discord-posts\2026-12-13-0.11-mod-news.md -Attach
    docs\discord-posts\2026-12-13-0.11-poster.png -Yes` y `guides -Yes` (las tres ya salieron bien en
    simulación; `guides` ya con el formato nuevo de D-066). Luego comprobar la copia del Workshop (versión y archivos con `tmod-inspect`).
  - **Nada de la 0.11 se ha jugado.** Lo más arriesgado: los Prototipos (ataques, fase 3, muerte, zona
    de golpe, botín) y una partida vieja guardada en una subclase cerrada.
- **0.9:** subida por el dueño el 2026-12-05 a las 13:53 con
  tModLoader 2026.10.3.1 (`2026.10\ETERNIA.tmod`: 801 archivos, SHA-256 `BF0488DF…041483`, igual
  al build local). Anunciada en el Discord el mismo día. Las 0.8 (`2026.8`) y 0.7 (`2026.7`)
  siguen en el Workshop para los tModLoader viejos.
  - Se armó desde `4d02c49` + la preparación que después quedó en el commit `4647150` (las
    fechas, la guía, los textos de Discord y `tools/gen_poster.ps1`).
- **Siguiente versión: 0.10**, abierta el 2026-12-05 con el sí del dueño ("si a todo"). Lleva
  los arreglos pequeños tras la 0.9, 12 efectos que no hacían nada a los enemigos, y el Energy
  Gunner, el Advanced Summoner y el Beast Tamer y el Tech Summoner TERMINADOS (sin jugar): con
  ellos, el Invocador entero. CHANGELOG en las dos descripciones y `changelog.txt` (Workshop: 7846
  de 7900, casi lleno: las versiones 0.1-0.4 y 0.5-0.6 ya van en una línea cada una; en el Workshop, GUIDES ya no repite el enlace del Discord, que está justo debajo).
  Se vuelve a fechar al publicarla.
- **Rama de trabajo:** `soul-penalty-english-townnpc`. GitHub al día hasta `4647150` (push del
  2026-12-05, con el sí del dueño). `master` está muy atrás.

## Qué funciona (comprobado 2026-12-04; cifras al día el 2026-12-06)

- **Compila** con el tModLoader actualizado (2026.10.3.1), sin avisos ni errores.
- **Las 202 pruebas automáticas pasan** (2026-12-12). Ojo: revisan el código, no el juego.
- **12 subclases terminadas** (lista oficial en `Content/Progression/ReleaseState.cs`): Swordsman,
  Fighter, Guardian, Infinity Mage, Cursed Mage, Elementalist, Archer, Gunslinger, Energy Gunner,
  Advanced Summoner, Beast Tamer y Tech Summoner (estas cuatro, en la 0.10 sin publicar y sin jugar). Cada una tiene
  mecánica, habilidad en la Q, rama completa del árbol, escalera de armaduras, familia de
  accesorios y arsenal balanceado contra vanilla.
- **Las otras 6 (Berserker, Stunner, Yoyo Master, Necromancer, Arcane Bard, Virtuoso) son para
  versiones futuras** (D-061, 2026-12-12): las dos descripciones y `changelog.txt`
  ya no las nombran ni las cuentan (dicen "Twelve subclasses" y que vienen más; guardado en
  `21de9a5`). Y en el juego están CERRADAS (`c2764f7`, sin jugar): nadie asciende a ellas; un
  alma guardada en una vuelve a elegir entre las 12 (con un aviso al entrar); sus ramas no se ven
  ni se compran (la de Shadow, del Necromancer, era la única que aún se veía); los puntos que una
  partida vieja tenía en ellas se devuelven. Se abren solas cuando entran en `ReleaseState`.
  Va al CHANGELOG de la 0.11.
- Sistemas base: Almas y castigos, niveles y stats, árbol de pasivas, el Despertar, el Eterno
  (NPC con tienda), Prototipos 01 y 02, Códice de Jefes, rarezas de enemigos, Ascensión del Alma,
  pociones y tónicos, multijugador básico (sangrado, EXP repartida por daño, Códice).
- **Contenido:** 493 objetos y 8 NPC/jefes (tabla completa en `CONTENIDO.md`; al 2026-12-10).

## Publicado en la 0.9 pero SIN probar dentro del juego

- Lo nuevo de la 0.9: **topes de nivel** (cada jefe sube el tope, de 10 a 100), **el Despertar a
  nivel 20** y la animación **LIMIT BROKEN**.
- **El Gunslinger** completo, incluidos los 15 sprites nuevos de sus armas (`f05acdb`).
- El Cursed Mage, el Elementalist y el Archer: publicados en la 0.7 y la 0.8, pero el dueño no
  los ha jugado; se esperan reportes de los jugadores.
- Que el mod cargue bien con tModLoader 2026.10.3.1: **comprobado** al publicar (2026-12-05, `client.log` sin errores); lo demás de la 0.9 sigue sin jugarse.
- **La funda en la espalda**, arreglada el 2026-12-04 (antes se dibujaba transparente).
- **Los sprites redibujados** el 2026-12-04 y 05: 58 PNG del mod. Entre ellos, los 18 látigos
  (iconos y hojas animadas), varitas, cetros, tótems, estandartes, Resonant Crossbow, Nightfall
  Barrier, el oso invocado y el set Carnifex (detalle en `change-log.md`).
- **Los proyectiles animados** (2026-12-05): 20 con frames, casi todos con estela y chispas al
  acabar; los dardos llevan la caja de golpe en la cabeza y dos tajos se dibujan centrados.
- **El Eterno sin forma** (2026-12-05, D-050): capucha con un vacío y dos luces, sin cuerpo;
  humo que acaba en una cola y flota; un zarcillo de sombra sostiene el farol. Solo sus 14
  colores de siempre.

## A medias (6 subclases, para versiones futuras)

- Berserker, Stunner, Yoyo Master, Necromancer, Arcane Bard y Virtuoso están **cerradas** (D-061,
  2026-12-12): nadie asciende a ellas, sus ramas no se ven ni se compran, y los textos para
  jugadores no las nombran. Su código sigue ahí; se abren solas al entrar en `ReleaseState`.

## Roto o con dudas

- Nada roto conocido en la compilación ni en las pruebas.
- Pendientes y riesgos abiertos: ver `PENDIENTES_Y_RIESGOS.md` (la prueba de multijugador con
  dos clientes nunca se ha hecho).

## Siguiente paso concreto

**Una identidad por arma (D-077): la muestra de siete está programada y guardada en su commit, SIN JUGAR
(2026-12-24).** Las armas de D-069 se guardaron antes (`95a276f`); las otras 18 espadas, en `3a70eb8`. Compila y pasan las 218 pruebas.

| Arma | Lo que hace ahora | Archivo |
|---|---|---|
| Quicksilver Fang | daga, espada o lanza según lo lejos que esté el cursor | `Projectiles/Warrior/Moves/MercuryBlade.cs` |
| Bonewarden Sabre | la espina sale 15 casillas y rodea muros; mantenido, se queda estirada | `Moves/VertebraLash.cs` |
| Exsanguinator | cada estocada llena un tercio; clic derecho inyecta todo | `Moves/SyringeThrust.cs` |
| Prospector's Gauntlets | clic derecho lanza monedas; el puñetazo rebota en ellas | `Projectiles/Fighter/` |
| Book of Collapse | dos páginas se cierran sobre el enemigo; nada vuela | `Projectiles/CollapsePages.cs` |
| Vortex Ripper | clic derecho: las balas se paran (9) y salen juntas al cursor | `Ranger/Guns/VortexLance.cs` |
| Molten Lash | mantener: anillo de fuego; soltar: latigazo largo que incendia el suelo | `Projectiles/Summoner/MoltenRing.cs` |

**Y las 18 espadas que faltaban (2026-12-24), SIN JUGAR:** ninguna de las 21 comparte ya el combo; qué hace
cada una, en `identidad-armas.md`, sección 5. Compila y pasan las 218 pruebas.

**Las 21 espadas redibujadas (2026-12-24, D-078), SIN JUGAR:** cada una enseña lo que hace; los
diseños siguen en `tools/weapons` y usan la forja nueva (`tools/weapon-forge.js`). Cinco tienen la empuñadura
aparte (`_Hilt.png`), y en la Sanguine Cleaver y la Soulforged Greatsaber los fotogramas son la carga y los
disparos que quedan. Compila y pasan las 218 pruebas; vistas en el banco de pruebas, no en el juego.
Desde ahora cada familia recibe a la vez su forma de pelear y su redibujado (guardadas en `a6fd52e`).

**Los 13 puños (2026-12-24, D-077 y D-078), SIN JUGAR:** cada uno pelea a su manera (`identidad-armas.md`,
sección 5) y está redibujado: icono, mano puesta (`_Worn`, nueva: antes se veía el icono entero sobre la mano) y
puñetazo, los tres del mismo diseño (`tools/weapons/Fists.js`). Código: `Projectiles/Held/FistMove.cs`,
`Projectiles/Fighter/Moves/` (9 movimientos), `Systems/WornFist.cs`, `Players/FistMovePlayer.cs` y
`NPCs/GrippedNPC.cs` (el enemigo agarrado). Compila y pasan las 219 pruebas; vistos en el banco de pruebas,
no en el juego ni en multijugador.

**Los 13 escudos (2026-12-24, D-077 y D-078), SIN JUGAR:** el aura es la de siempre y cada uno tiene su gesto con
el clic derecho (lanzarlo, deslizarse, clavarlo, parar el golpe…) y su dibujo nuevo; siete enseñan en el
dibujo cómo están (golpes guardados, temple, marea, hambre). Código: `Projectiles/Held/ShieldMove.cs`,
`Projectiles/Guardian/Moves/` (11 movimientos), `Projectiles/Guardian/ShieldEcho.cs` y lo que sueltan,
`Players/ShieldMovePlayer.cs`. Compila y pasan las 220 pruebas; vistos en el banco de pruebas, no en el juego
ni en multijugador.

**Los 19 bastones (2026-12-24, D-077 y D-078), SIN JUGAR:** cada uno lanza a su manera (dibujar, chasquear, petardos,
tornado, árbol del mundo…) y está redibujado; ocho enseñan en el dibujo cómo están. Código: `Projectiles/Mage/` (33
hechizos), `Items/Weapons/Magic/StaffCast.cs`, `ElementalStaff.Gesture` y `Globals/ElementalReactionNPC.cs`. Spark Rod
hace 14 (antes 13) y Elemental Sage Scepter 31 (antes 38). Compila y pasan las 221 pruebas; vistos en el banco de
pruebas, no en el juego ni en multijugador.

**Las 9 armas de la magia infinita (2026-12-24, D-077 y D-078), SIN JUGAR:** luces que se guardan, constelaciones, un
cáliz que se llena, talismanes, hilos que beben, cristales que se parten, un anillo que atrapar, un agujero negro y
nueve puertas; las nueve redibujadas y con cuadros que enseñan cómo están. Código: `Projectiles/Infinity/` (11
hechizos) e `InfinityWeapon.Gesture/SecondUse`. Infinity Tome hace 38 (antes 26); el clic derecho gratis no llena el
pozo. Compila y pasan las 222 pruebas; vistas en el banco, no en el juego ni en multijugador. 

**Las 13 armas malditas (2026-12-24, D-077 y D-078), SIN JUGAR:** clavos y martillo, palabras que ocurren, bocas del
vacío, un sol negro, una boca en el suelo, un cráneo que muerde cuando dices, un círculo de fuego, la rueda de los
siete pecados, tentáculos, una bestia encadenada, dos páginas que aplastan, un reloj con guillotina y un dominio; las
trece redibujadas. Código: `Projectiles/Curses/` (19 hechizos) y `CurseWeapon.Gesture/SecondUse`. Suben el Cursed
Apprentice Tome (28 a 40) y el Eclipse Staff (7 a 8). Compila y pasan las 223 pruebas; vistas en el banco, no en el
juego ni en multijugador. **Con esto el Mago está entero.**

**Los 19 arcos (2026-12-24, D-077 y D-078), SIN JUGAR:** la cuerda con clic, el salto atrás, el tiro al cielo, la
estaca, los halcones, el viento, la colmena, el devorador, los hilos de sangre, la cortina de fuego, los tres
respiros, el mismo punto, el bloque de hielo, las raíces, soles y lunas, los pilares, los dos dragones, la carta de
estrellas y el corte del horizonte; los diecinueve redibujados tensándose. Código: `Projectiles/Ranger/BowMoves/` y
`ArcherBow.Gesture/SecondUse/OnArrowGround`. Bajan el Jungle Stinger (8 a 7) y el Frostpiercer (32 a 26). Compila y
pasan las 224 pruebas; vistos en el banco, no en el juego ni en multijugador.

**Las 17 armas de fuego (2026-12-24, D-077 y D-078), SIN JUGAR:** el duelo, la pistola que se lanza, una derringer por
mano, la víbora, la bestia que muerde, la palanca, seis balas contadas, el salto de escopeta, el muro de hielo, la
flor, el fantasma, la sombra, la kata, la tormenta con ojo, los cañones en el aire y el cable; las diecisiete
redibujadas y sus cuadros son lo que llevan dentro. Código: `Projectiles/Ranger/GunMoves/`, `GunMovePlayer` y
`GunnerGun.Gesture/SecondUse/Ready`. Cambian de daño la Scrap (7 a 9), el Mythril (40 a 66, seis balas), la Training
Pistol (30 a 38), la Storm (24 a 25) y la Singularity (50 a 43). Compila y pasan las 225 pruebas; vistas en el banco,
no en el juego ni en multijugador. **Siguiente familia: prototipos tecnológicos (9)**, luego armas de energía, látigos
e invocaciones.

Lo siguiente, **en el orden del dueño (2026-12-24)**: "si haz comit a todo y termina todas las armas, no me
preguntes" → bastones, magia, arcos, armas de fuego, prototipos, energía, látigos y criaturas, con un commit
por familia **sin preguntar** (nunca push). Después: "mejores los sprites de las armaduras, y también sprites
de los minerales y después mete crafteos, que no todo sea puro item nuevo sino que dependan de otro" → 48
armaduras, menas y lingotes, recetas que parten de un objeto anterior, y mejorar el Prototype-01. Falta que el dueño las juegue (pasos en `PENDIENTES_Y_RIESGOS.md`).
Se miraron en un banco de pruebas fuera del juego (compila los `.cs` reales y los reproduce tick a tick):
vive en la carpeta temporal; falta decidir si pasa a `tools/`.

**Ahora (2026-12-16):** D-065 terminado y guardado (la última familia, `ef35269`); las guías con
imágenes (D-066) guardadas y simuladas. El dueño: las guías salen **con la 0.11**. Lo siguiente:

1. ~~rehacer el CHANGELOG de la 0.11, el póster y los posts del Discord con los proyectiles
   nuevos~~ (hecho el 2026-12-16);
2. ~~armar el `.tmod` y que el dueño lo suba~~ (subido el 2026-12-16, 17:13);
3. ~~el anuncio, el post de #mod-news y `guides -Yes`~~ (publicados el 2026-12-16; ver Versiones).

**Lo nuevo (2026-12-16): rediseñar las armaduras con Codixel.** El dueño: "pueden mejorar todos los
sprites"; eligió empezar por **armaduras y accesorios**, con Codixel **dentro de `tools/`** (cada PNG
sigue saliendo de un script, a 2x2), y pidió "aprender del calamity sus diseños... que se sientan de
fantasía porque el mod es rpg... las armaduras que se sientan únicas y no solo un molde que cambia
pocas cosas", y también inspirarse en anime y manhwas. Diagnóstico: las 48 armaduras salen de ~28
cascos, 13 pecheras y 5 grebas recoloreados (11 sets con la misma capucha, 14 con la misma falda).
Hecha una **muestra del Soulstone** (solo la primera pose, fuera del juego, en el scratchpad de la
sesión): cresta de hoja, visera en T con luz del alma, el cristal del logo en la frente, una
hombrera, tabardo, una V de luz en el pecho, rodilleras que brillan. Al dueño le gustó ("si me
gusto") pero vio el cuerpo "muy ancho y no queda proporcional": la segunda versión mete cada pieza
dentro del cuerpo de vanilla (casco sobre la cabeza, pecho en el torso, hombrera más chica), medida
junto a la armadura de cobre de vanilla. El dueño la aprobó ("si haz el commit y sigue con la
animación"). **Hecho, sin guardar ni meter al juego:** Codixel copiado en `tools/codixel/` (MIT,
con su licencia), `tools/armor-kit.js` (poses, luz, hojas, iconos), `tools/armor-sets/soulstone.js`
(el diseño) y `tools/gen_armor_sets.js` (`--set`, `--out`, `--preview` dibuja la hoja de poses y un
GIF caminando). El Soulstone ya sale en las 20 poses de piernas, las 28 de brazos y el torso; el
icono de las grebas es un par de grebas de pie (no una tira); los tres iconos pasan
`sprite_check` contra el cobre. **Metido al juego** (el dueño: "si mételo al juego y sigue"): sus 6
PNG sobrescritos, fuera de la tabla de `gen_armor.ps1` (que ahora solo borra en
`docs/armor-reference` los iconos de sus propios sets), `ArmorEquipTextureSourceSmokeTest` vigila
que un set viva en un solo script, D-067 apuntada y su fila de `armor-design.md` al día. **Sin
guardar y sin jugar.** Compila y pasan las 208 pruebas; `gen_armor.ps1` se volvió a correr (47 sets,
no cambió ningún otro archivo). El kit ya trae lo que comparten los sets (`stampTorso`, `limb`,
`legBase`) y `--file <x.js> --out <dir>` dibuja un concepto de fuera del repo sin tocar el juego.
El CHANGELOG para jugadores queda para cuando se abra la siguiente versión (se anuncia antes).
Guardado en `7dc1545` (Soulstone + generador + Codixel). **El Animite, metido al juego** (el
dueño: "si haz el commit y mete el animite al juego"; sin guardar y sin jugar): un legionario de
latón (gálea abierta con penacho de marfil a rayas que cae como coleta, banda con runa, coraza
con runa de marfil, pteruges de cuero, hombrera de láminas, brazales con banda de marfil, grebas
con rodilla pulida), `tools/armor-sets/animite.js`, fuera de `gen_armor.ps1`; compila y pasan las
208 pruebas. **Siguiente set, en concepto (scratchpad): el Revenite**, un caparazón verde: casco
cerrado con un cuerno de hueso hacia delante, rendija roja, mandíbulas de hueso y gola; pecho
partido por una grieta roja que brilla, tachas y placa de cinturón de hueso, dos faldones de
caparazón; hombrera con una púa de hueso; muñeca con costura roja y nudillos de hueso; grebas
con costura roja en la rodilla y punteras de hueso. Sus iconos pasan `sprite_check` contra el
platino. Espera el sí del dueño.
Guardado en `13a3b41` (Animite). **Después, las 46 restantes de una vez** (el dueño: "hazlo con
todas las armaduras no me preguntes, ya cuando la subas todas me muestras, si hay una que no me
parecio te digo"): cada set tiene su `tools/armor-sets/<set>.js` (la idea, en su cabecera) y ya
está en el juego. **Sin guardar y sin jugar.** Lo que cambió con ellas:
- `gen_armor.ps1` quedó con la tabla vacía (el script se queda como registro de las familias; si
  se corre, avisa y no toca nada). Antes de borrarlo, preguntar al dueño.
- El kit aprendió: túnicas (`robe: true`, con su falda en el icono), capas (`_Back`, 11 sets), el
  pelo del jugador en la galería (`hair`; el juego ya lo dibuja en los 13 sets que lo piden) y la
  espuela pegada al talón (un píxel fuera de la bota se leía como un punto suelto).
- `SubclassArmorSourceSmokeTest` ya lee los colores y la forma de cada set en su `.js`.
- Arreglos tras mirarlas: el tricornio del Duelist (se leía como cuernos), contraste de las grebas
  de 6 sets (medido contra vanilla: 0,37-0,82), la banda del Herald, la cadena del monóculo del
  Hawkeye y la espuela del Ironchain (quitada).
- Compila y pasan las 208 pruebas (las 17 de arte, otra vez con los PNG finales).
- Las galerías (cinco imágenes por familia) se le enseñaron al dueño; si alguna no le gusta, se
  rehace esa. Notas que se le dieron: la cresta del Sunhawk se lee un poco como pelo crema;
  Packmaster y Alphahide comparten tonos marrón y hueso, con forma distinta.
- El dueño las vio y solo rechazó **el casco del Revenite** ("el casco de revenite no me gusto,
  nomas ese"). Fallos: silueta de cubo, un cuerno como palito en la esquina, "mandíbulas" que eran
  una tira, un bulto suelto en la nuca y la luz solo arriba. Rehecho el mismo día como un casco
  de escarabajo: cúpula, cuerno grueso hacia atrás, ojo compuesto rojo, mandíbula en gancho y nuca
  en punta. Pasa `sprite_check` contra el casco de platino; ya está en el juego.
Guardado en `1c11f3e` (las 46 restantes + el casco nuevo del Revenite; el dueño: "ya se ve mejor").
**Después, los efectos de set (D-068; el dueño: "si haz el commit y haz los efectos"), sin jugar:**
- **El brillo:** 35 sets marcan en su `.js` qué colores son luz (`glow`); el generador saca 90
  hojas `_Glow` y `EterniaArmor` las dibuja encima a plena luz (gancho `ModifyEquipTextureDraw`,
  el mismo del set de desarrollador). La galería tiene un panel NIGHT para verlo. Las llamas
  del Titanfist pasaron a claves propias (mismo color) para que brillen solo ellas.
- **El set completo:** `Content/Systems/ArmorSetLooks.cs` (la tabla de los 48), `ArmorSetLook.cs`,
  `ArmorSetFx.cs` (los efectos con las partículas del mod) y
  `Content/Globals/ArmorSetLooksGlobalItem.cs` (`IsVanitySet`/`UpdateVanitySet`: sigue el
  aspecto, vanidad incluida, y no hace nada en un servidor).
- **La cima de cada escalera** (14 sets): un anillo de aura cada 2,5 s en vez de la estela de
  vanilla, porque esa estela es la señal de poder de las subclases (explicado al dueño).
- Prueba nueva `ArmorSetLooksSourceSmokeTest`; `ArmorSpriteQualitySourceSmokeTest` ya no cuenta las
  `_Glow` como iconos (la regla cambió).
Guardado en `6271ccb` (el dueño: "si haz el commit y sigue con los accesorios"). Falta que el dueño
pruebe los efectos en el juego y diga cuáles cambiar. El CHANGELOG de las armaduras, cuando se abra
la siguiente versión. Codixel necesita Node.js: instalado el 2026-12-16 (v26.15.0,
`C:\Program Files\nodejs`).
**Después, los accesorios de las otras tres clases (D-063), sin guardar y sin jugar:** 53 más en
`tools/gen_accessories.ps1`, cada uno por su nombre y su efecto, con 4 fotogramas, registrados en
`WeaponAnimationSystem` (274 en la tabla). Ranger (17): monóculo de latón, ojo de halcón,
brazal de arquero con la Lente, catalejo, halcón dorado, muelle que absorbe el retroceso,
canana con balas que se calientan una a una, reloj de bolsillo, cartuchera con revólver, estrella
de duelo, bote de refrigerante, disipador de aletas, placa de cerámica con grieta al rojo,
condensador con arco, hexágono del reactor, ojo con tres piedras y punta de flecha con el alma.
Mago (19): pozo con estrella, anillo que absorbe motas, emblema con núcleo y gotas, el infinito
con una luz que corre, frasco de maná con halo; grillete maldito, pacto con sello de cera, corazón
con venas de plaga, piedra partida que se abre, ojo del vacío con corona de espinas, corazón
clavado, ficha de hueso; amuleto de cuatro piedras, prisma, flor de cuatro pétalos, cristales con
motas, medallón de los elementos; grimorio y carbón con el alma azul. Invocador (17): colmillo,
collar con el colmillo, tótem, capa con cuello de piel, cráneo con astas; escudo de galones,
estandarte, cuerno del heraldo (OverclockGovernor), estandarte de guerra, halo con alas; tres
celdas que se cargan, condensador de fusión, placa hexagonal con onda, engranaje con núcleo,
rueda dentada con drones; corona de tres piedras y huella de pata con el alma ámbar. Los 17 del
Guerrero salen idénticos al volver a correr el script. Revisor (fotograma 0 contra Shark Tooth
Necklace): tamaño bien en los 53; contraste 0,59-0,83 (los del Guerrero, ya aprobados, dan
0,59-0,89); los únicos otros avisos son motas sueltas (partículas del Siphon Ring), "almohada" en
dos anillos y el borde de los pétalos que brillan. Compila y pasan las pruebas de arte (16).
Arreglos tras mirarlos (D-030): el brazal (parecía un tronco), las balas (llamas en un cuenco), la
empuñadura (un palito), la placa (una pared de ladrillo), la punta de flecha (un pino), el muelle
comprimido, la cristalería del Nexus, el halo del frasco, el manto (un montón de arena) y el
cuerno (sus ondas no cabían).
Guardado en `80b08ff`, los tres grupos en un solo commit (comparten script y tabla; el dueño: "SI
HAZLO"). Lo siguiente: que el dueño los pruebe en el juego (P2 en pendientes) y diga cuál
rehacer. Las tres piezas del Necromancer siguen en `gen_items.ps1`. **El dueño los probó el
2026-12-16: "ya los probé, se ven bien".**

**Las armas mejoradas en todo (D-069, 2026-12-16/17; sin guardar y sin jugar).** El dueño: "mejora
las armas ... quiero q las mejores en todos los aspectos"; eligió "todo + ataque propio",
"redibujar con Codixel" y "muestra de 4". El estudio (Calamity, anime, la auditoría) está en
`docs/estudio-armas.md`. **La muestra de cuatro está hecha:**
- **Dibujo nuevo** con `node tools/gen_weapons.js` (nuevo; su kit `tools/weapon-kit.js`), un
  diseño por arma en `tools/weapons/<Arma>.js`, con su hoja `_Glow` (lo que brilla). Los
  generadores viejos (`gen_swords`, `gen_guns`, `gen_magic`, `gen_summon_items`, `gen_whips`,
  `gen_items`) se saltan lo que dibuja un diseño (`$byJs`). Los efectos compartidos (fogonazo,
  círculo rúnico) están en `tools/weapons/HeldFx.js`.
- **Molten Gutripper** (espada): se blande sola (`Content/Projectiles/Held/HeldSwing.cs`):
  arco propio con preparación, brazo que sigue la empuñadura, estela de luz y siluetas; combo
  abajo-arriba-REMATE (1,4x de daño y 1,4x de tiempo) que abre una grieta de magma en el suelo
  (`MoltenFissure`, dos erupciones de 25 %, Fuego Infernal). Golpe por niveles: chispas siempre;
  destello en crítico o remate (uno por tajo); temblor solo en el remate. El tajo de sangre sigue
  con su ritmo de siempre. DPS 1,62x la Fiery Greatsword (antes 1,48x; tope 1,7x): la prueba de
  DPS de espadas ahora cuenta el combo (la regla creció, no se aflojó).
- **Chatterbox** (escopeta): se sostiene con las dos manos y retrocede; fogonazo en la boca.
  **Clic derecho, Both Barrels:** 8 perdigones más juntos a la mitad de ritmo (el mismo daño por
  segundo), más empuje, la explosión te echa hacia atrás, humo, anillo y temblor.
- **Elemental Sage Scepter** (bastón): empuja hacia delante al lanzar y abre un círculo rúnico
  del color del elemento. **Clic derecho, Convergence:** los cuatro elementos a la vez, cada uno
  desde su punto del círculo, cruzándose donde apuntas (0,91x el daño por segundo, 3x el maná).
- **Thorn Lash** (látigo): **clic derecho, Barb Volley:** un latigazo más lento cuyo chasquido
  lanza cinco púas venenosas en abanico (`ThornLashBarb`; el mismo daño por segundo); la gota de
  veneno del látigo brilla de noche.
- Lo compartido: `IHeldSwing`, `IHeldWeapon`, `HeldSwingPlayer` (el combo), `HeldWeapon` (el
  arma en la mano; el ataque grande llega a todos los clientes por su `ai[1]`, no por el clic
  derecho), `WeaponGlow` (la hoja de brillo en la mano, al blandir y tirada en el suelo). La funda
  en la espalda sigue viéndolas.
- Prueba nueva: `tests/HeldWeaponsSourceSmokeTest.ps1`. Cambiadas: `SwordDps` (el combo),
  `SwordSprite` y `WeaponAnimation` (una hoja `_Glow` no es un arma; la tabla y el diseño de
  `gen_weapons.js` dicen los mismos fotogramas).
- La muestra se guardó en `963ae52`. El dueño: "si haz el commit y sigue con todas" y, el
  2026-12-17, "continua con todas las armas ... ya cuando regrese y acabes me muestras todas".
- **Familias hechas el 2026-12-17 (sin jugar; compila y pasan las pruebas):**
  - **Espadas (20):** las 17 de sangre del Warrior, la Bloodletter y las dos Soulforged, cada una
    con diseño propio (`tools/weapons/<Espada>.js`), hoja `_Glow`, `IHeldSwing` (se blanden solas)
    y su REMATE propio, una clase en `Content/Projectiles/Warrior/Finishers/` sobre la base
    `Content/Projectiles/Held/HeldFinisher.cs` (dibujados con luz, sin textura). Lo que suma el
    remate cuenta en `SwordDps` (las cuatro que no mide quedan neutras: daño + extra <= tiempo).
    El tajo de sangre arrojado sigue igual (el blandido empieza con el USO:
    `HeldWeaponGlobalItem.UseAnimation` -> `HeldSwingPlayer.PostItemCheck`). El Stunner cuenta el
    golpe del blandido. Su marco es el tamaño del dibujo (mínimo 52 px: regla del dueño en
    `SwordSprite`).
    **Arreglado el 2026-12-19 (compila y pasan las pruebas; sin jugar):** el dueño vio que el
    remate (el círculo que explota de la Revenite, y el de otras espadas) "siempre sale abajo".
    Salía donde estaba la punta en ese instante, y en el remate la hoja ya iba 60° por debajo de
    la puntería: en el suelo. Ahora sale cuando la hoja cruza tu línea de puntería, en ese punto
    (`HeldSwing.StrikePoint`), delante de ti. Los que buscan el suelo (la Molten, la ola de
    sangre, las espinas, las runas) lo buscan bajo ese punto: delante, no a tus pies.
  - **Escudos (13):** diseño propio con brillo (cada uno con su vida de siempre: astilla, temple,
    ojo, llama, rayos, galones...), y se SOSTIENEN ALZADOS (`IHeldWeapon.HeldShield`): de frente,
    inclinados hacia el cursor, y empujan cuando un pulso del aura acierta
    (`HeldWeapon.Brace`, llamado donde el aura destella). Su ataque propio es su FIRMA de siempre.
  - **Puños (13):** un solo archivo `tools/weapons/Fists.js` (una base de guantelete y lo propio
    de cada uno: garras, espinas, esquirlas, guante de boxeo, halo, media luna, cuerno, fragmentos).
    `IFistWeapon` es ahora `IHeldWeapon`: el guantelete se ve en la mano y avanza en cada puñetazo,
    sin fogonazo. Su ataque propio es su FIRMA.
  - **Magia (40):** los tres arsenales y los tres cetros del Mage en `tools/weapons/`
    (`ElementalArsenal.js`, `CurseArsenal.js`, `InfinityArsenal.js`, `MageScepters.js`; piezas
    comunes en `tools/weapon-magic.js`). Las tres bases (`ElementalStaff`, `CurseWeapon`,
    `InfinityWeapon`) son `IHeldWeapon`: bastón en diagonal o tomo recto, agarre y cabeza en las
    fracciones de `Content/Items/HeldStaff.cs`, empuja al lanzar, sin fogonazo, círculo rúnico de su
    color. Su ataque propio es su FIRMA.
  - **Promoción (5 que no son de tirador ni látigo):** `tools/weapons/Promotion.js` (Arcane Focus,
    Infinity Tome, Impact Mace, Rage Cleaver, Practice Yoyo). El foco y el tomo se sostienen; la maza,
    el cuchillo y el yoyo (subclases sin terminar) solo se redibujaron y se animaron.
  - **Arcos y ballestas (21):** `tools/weapons/RangerBows.js` (piezas en `tools/weapon-ranged.js`:
    arco con perfil y curva propios, cuerda sin contorno). `ArcherBow` es `IHeldWeapon`: cada arco
    dice dónde se agarra y por dónde sale la flecha; tensa y no da fogonazo.
  - **Armas de fuego (46 + la Chatterbox de la muestra):** `GunslingerGuns.js` (15),
    `EnergyGuns.js` (22) y `LabGuns.js` (9 prototipos). Cada una su silueta y su pieza propia
    (la serpiente del Rattler, el tambor del Autoloader, la grieta de lava del Hellfire, el agujero
    negro del Singularity, la jaula del Fusion, la estrella del Nova, los imanes del Electromagnético,
    el tubo de cristal del Photon...). `GunnerGun` y `EnergyWeapon` son `IHeldWeapon` con miembros
    virtuales; cada arma da su agarre, su boca, su retroceso y si va a dos manos (la Chatterbox pasó
    a `override`). Los 9 prototipos y las dos de promoción los dan ellas mismas.
  - **Invocador (46):** `SummonerWhips.js` (15 látigos + los 3 de promoción, que ahora se animan:
    su icono pasó de 40x40 a cuatro cuadros, regla cambiada en `SummonSpriteSourceSmokeTest`),
    `NecroGrimoires.js` (12 libros, dibujados ABIERTOS con lo que invocan saliendo de las páginas),
    `LegionStandards.js` (7 estandartes, ahora en diagonal como los bastones de vanilla),
    `DroneKits.js` (7) y `TamerWhistle.js`. Los grimorios (y el libro del principiante), los
    estandartes y los drones son `IHeldWeapon`. Los látigos los sigue blandiendo el látigo de vanilla
    y cada uno conserva su propia hoja de latigazo (`gen_whips.ps1`, D-065). **No se tocaron:** los 6
    bastones de bestia (recuerdos desde D-053: no invocan nada).
  - En todas: hoja `_Glow` donde algo brilla, la misma animación de antes (mismos ticks, la prueba
    lo comprueba ahora contra el diseño), el marco del objeto = el tamaño de su dibujo.
    `HeldWeaponsSourceSmokeTest` tiene una sección por familia. Revisor: los avisos que quedan son
    de estilo (motas sueltas animadas, bordes que brillan, poco contraste en Railgun Mk II y Stellar
    Railgun, 0,49-0,51 contra la Megashark, dentro del rango de vanilla).
- **Enseñado al dueño el 2026-12-18** (12 hojas, una por familia). Compila y pasan las 210 pruebas.
  Guardadas en un solo commit el 2026-12-23, con su sí.
- **Lo siguiente:** probarlas en el juego
  (P1 en pendientes) y que responda las dudas de alcance (P2). Pendiente de su ojo:
  la Molten da "poco contraste" en el revisor (0,55 contra 0,77 de la Fiery Greatsword; la piedra
  negra es a propósito y su brillo va encima).

**Los jefes: el Prototype-01, cuatro jefes en uno (D-070, 2026-12-18; el Guerrero y el Mago guardados, sin jugar).**
El dueño: "ahora mejoremos los bosses" y, para el 01, que cambie de forma, ataques y aspecto según
la clase de quien lo invoca, "que se sienta que son 4 bosses en 1". Aceptó las siete propuestas
("sí a todo, empieza con el guerrero"). Diseño: `docs/prototype01-forms.md`.
- **Hecho (compila; sin jugar): la forma GUERRERO.** Con Alma de Guerrero, el 01 sale como un
  caballero de hueso con un mandoble de hueso que gira desde el hombro (brazo y espada dibujados
  aparte), seis ataques con aviso y su propia fase 3. Sin Alma, con la vacía o con otra Alma: el 01
  de siempre. Base para las demás formas: `PrototypeForm.cs`.
- **Arreglado de paso (multijugador):** solo el servidor elige el ataque y lo manda a todos
  (`SendExtraAI`); antes cada cliente elegía el suyo. Vale para el 01 y el 02.
- **El dueño vio el Guerrero (imágenes) y le gustó** ("me gusta así el guerrero"). Eligió su
  objeto: la **hombrera**, el **Chainbound Pauldron** (hecho, compila; sin jugar). Accesorio para
  cualquier Guerrero: +6 % de daño cuerpo a cuerpo, +5 de defensa, y tras recibir un golpe tu
  siguiente golpe cuerpo a cuerpo o de escudo en 3 s hace +50 %. Cae a cada jugador cuando el 01
  pelea como Guerrero, en todos los modos.
- **Guardado** en `230d644` (el dueño: "si haz el commit y sigue con el mago"), sin las
  armas D-069, que siguen sin guardar, y sin las líneas que tModLoader añade a `en-US.hjson`.
- **Hecho y guardado en un commit propio, `01c8366` (2026-12-18; compila y pasan las 211 pruebas; sin
  jugar; el dueño: "si haz el commit, el crown shard y sigue con el tirador"): la forma MAGO**,
  "Prototype-01, Vessel of the Tome" (Alma de Mago → `ai[0] = 2`). Un hechicero de hueso que
  flota, con túnica, cuello de abanico de hueso, estola con runas, corona rota flotante, un bastón
  de hueso con tres garras y un orbe (brazo y bastón dibujados aparte, giran desde el hombro) y
  un tomo de hueso que flota atado a la muñeca con una cadena (pasa páginas, sube al lanzar; en
  fase 3 la cadena se rompe y el tomo arde). Seis ataques con aviso: runas en el suelo que
  estallan en columnas, orbes que giran alrededor del tomo, rayo que barre un abanico marcado
  por dos líneas, parpadeo al otro lado con anillo de chispas, la descarga del núcleo y una lluvia
  de estrellas por columnas con huecos. Código: `PrototypeMageForm.cs` + 5 proyectiles
  (`PrototypeRuneTrap`, `PrototypeRunePillar`, `PrototypeArcaneOrb`, `PrototypeArcaneBeam`,
  `PrototypeFallingStar`). `Warn` y `FindGround` pasaron del Guerrero a la base `PrototypeForm`.
  Arte: `gen_bosses.ps1` (`Draw01Mage`, `MageArm`, `MageStaff`, `MageTome`; nuevo
  `ETERNIA_ONLY` para dibujar solo unas hojas) y `gen_bolts.ps1`. Arreglos tras mirarlos (D-030):
  el tomo parecía un letrero, la manga un trabuco, la estola una escalera, el cuello agujas, el
  orbe un cuadrito y la estrella se perdía en su línea. Pruebas ampliadas: `PrototypeForms`
  (su regla de `OnSpawn` creció con el Mago), `BossSprite` y `ProjectileSprite`. Pasos de prueba:
  P1 en pendientes.
- **Hecho y guardado en `1b643a5` (compila y pasan las 211 pruebas; sin jugar): el botín del Mago, el
  Crown Shard** (el dueño lo eligió entre tres). Accesorio de Mago: +6 % de daño mágico, +4 % de
  crítico mágico; al recibir un golpe, 3 s de hechizos a mitad de maná. Cae a cada jugador, solo
  de la forma Mago, sin receta. `CrownShard.cs`, `CrownShardPlayer.cs`, su icono en
  `gen_accessories.ps1` (el primero parecía un huevo y el segundo un fantasma; el tercero es una
  esquirla inclinada con una veta y una chispa).
- **Hecho y guardado en `a1cd44a` (compila y pasan las 211 pruebas; sin jugar): la forma TIRADOR**, "Prototype-01, Vessel of the
  Bow" (Alma de Tirador → `ai[0] = 3`). Un cazador de hueso con capucha violeta, capa larga, manto
  de plumas de hueso, carcaj de cuero a la espalda, bandolera de cadena y piernas en zancada. Los
  dos brazos, el arco de vértebras, la cuerda de luz y la flecha montada se dibujan en el código:
  la mano tensa la cuerda de verdad. Seis ataques con aviso: ráfaga, tiro marcado (una línea te
  sigue y se fija), lluvia de flechas en franjas marcadas, salto atrás con abanico, la descarga
  del núcleo y el barrido del cazador (fase 3). Código: `PrototypeRangerForm.cs` + 2 proyectiles
  (`PrototypeBoneArrow`, `PrototypePiercingShot`). Arte: `gen_bosses.ps1` (`Draw01Ranger`,
  `RangerArm`, `RangerBow`, `RangerHand`) y `gen_bolts.ps1`. Revisión (D-030): el carcaj
  parecía un tercer brazo y la capucha se salía del lienzo; arreglados. Pruebas ampliadas
  (`PrototypeForms` 3c —la regla de `OnSpawn` creció otra vez—, `BossSprite` con las puntas del
  arco, `ProjectileSprite`). Pasos de prueba: P1 en pendientes.
- **Hecho y guardado en `6514661` (compila y pasan las 211 pruebas; sin jugar): el botín del Tirador, el Chainstring** (el dueño:
  "si el chainstring, haz los commits y sigue con el invocador"). Accesorio de Tirador: +6 % de
  daño y +4 % de crítico a distancia; al recibir un golpe, el siguiente disparo en 3 s hace +50 % y,
  si es flecha o bala, atraviesa a todos (cohetes, llamas y energía solo el +50 %, para que sigan
  estallando). `Chainstring.cs`, `ChainstringPlayer.cs`, `ChainstringGlobalProjectile.cs`, su icono
  en `gen_accessories.ps1` (una espiral de cadena violeta con una cola larga y puntas de hueso).
- **Aviso de los commits:** el primer commit del Crown Shard puso dos líneas del botín fuera de su
  sitio (el script aplicaba trozos sin contexto) y no compilaba; se corrigió en el mismo commit antes
  de seguir (`1b643a5`). El script de commits ahora aplica los trozos con contexto.
- **Hecho y guardado en `5b1e8fd` (2026-12-19; compila y pasan las 211 pruebas; sin jugar): la forma INVOCADOR**, "Prototype-01,
  Vessel of the Whip" (Alma de Invocador → `ai[0] = 4`), la cuarta y última del 01. Un domador de
  hueso: abrigo largo, cuello de púas, una jaula de costillas por pecho con almas dentro, la otra
  mano alzada con una runa. El brazo, el látigo de cadena (eslabón a eslabón, con retraso) y el
  garfio de hueso se dibujan en el código. Pelea con criaturas que se esquivan, no se matan:
  sabuesos que trepan del suelo y corren (tope 6), alas que te rodean y se lanzan, tótems que
  disparan (tope 3). Seis ataques con aviso: jauría, enjambre, latigazo (desde la fase 2 azuza a
  los sabuesos), tótem, descarga del núcleo y la Legión. Código: `PrototypeSummonerForm.cs` + 3
  proyectiles (`PrototypeBoneHound`, `PrototypeBoneWing`, `PrototypeBoneTotem`). Arte:
  `gen_bosses.ps1` (`Draw01Summoner`, `SummonerArm`, `SummonerHook`, `BoneHound`, `BoneWing`,
  `BoneTotem`; la lista de piezas guarda las criaturas junto a sus clases). Revisión (D-030): alas
  que parecían aletas, un tótem que parecía copa, un garfio comido por el contorno; arreglados.
  Pruebas ampliadas (`PrototypeForms` 3d —la regla de `OnSpawn` creció otra vez—, `BossSprite`
  con el brazo, el garfio y las criaturas). Pasos de prueba: P1 en pendientes. **Su botín:** el
  dueño eligió el garfio del látigo ("el garfio del látigo", 2026-12-19) entre tres opciones.
- **Hecho y guardado en `8bdfa4b` (2026-12-19; compila y pasan las pruebas; sin jugar): el botín del Invocador,
  el Whipclaw** (el garfio del látigo; el dueño: "si haz los commits, el garfio del látigo").
  Accesorio de Invocador: +6 % de daño de invocación; al recibir un golpe, durante 3 s todo lo que
  hace daño de invocación (esbirros, centinelas, látigos) hace +50 %; no se gasta en el primer
  golpe. `Whipclaw.cs`, `WhipclawPlayer.cs`, su icono en `gen_accessories.ps1` (una garra curva
  de hueso con grieta violeta, saliendo de un aro de metal). Con él, las cuatro formas del 01
  tienen su pieza.
- **Hecho y guardado en `9caec96` (2026-12-19/20; compila y pasan las pruebas; sin jugar): la entrada de cada
  forma (D-071).** El dueño: "cuando ocupes el invocador del prototipo 1 tenga una animacion
  especial dependiendo la soul que tengas". 4 segundos en los que te mueves y el jefe ni pega ni
  recibe daño: el ritual (el núcleo sube de tu mano en el color de tu Alma y sale al cielo), la
  llegada de cada forma (la espada propia que cae del cielo al doble, rehecha el 2026-12-19, el círculo con las páginas, la flecha a tus pies
  y el salto, los sabuesos que aúllan y el círculo grande) y su nombre en grande. Detalle en
  `docs/prototype01-forms.md`, sección 7. Código: `PrototypeForm.cs`, `PrototypeBoss.cs`, las
  cuatro formas, `Content/UI/PrototypeTitleUI.cs` (nuevo), `CorruptedSoulCore.cs`. Prueba nueva:
  `PrototypeEntranceSourceSmokeTest`. Pasos de prueba: P1 en pendientes.
- **Hecho y guardado en `67f4ca5` (2026-12-19/20; compila y pasan las pruebas; sin jugar): el Crimson Trail es una gota de sangre.**
  El dueño: "que el crimsom trail no solo sea una barra... que sea una gota y cada vez se vea mas
  sangrienta"; eligió "la B pero agregarle gotas de diferentes tamaños alrededor" (muestras en el
  chat). La gota se llena desde abajo y se oscurece con coágulos; cada 20 cae a su lado una gota de
  otro tamaño; desde 35 escurre; con el costo pagable (muesca a la derecha, dorada) late y gotea;
  llena se derrama; al gastar revientan las gotas. Va **al lado izquierdo del personaje**, no
  encima: el Combo del Guerrero ocupa encima de la cabeza al pelear (la barra vieja quedaba debajo
  de él). Código: `Content/UI/CrimsonTrailUI.cs` (reescrito). Prueba: `CrimsonTrailSourceSmokeTest`
  (exigía la barra; ahora exige la gota). Guías del Espadachín (es y en) al día. Va al CHANGELOG
  de jugadores cuando se abra la siguiente versión. Primera prueba del dueño: salía ENCIMA del
  personaje (no tenía en cuenta el zoom ni la escala de interfaz); arreglado con
  `EterniaUI.WorldToUI`, falta volver a mirarlo. Otros 15 indicadores tenían el mismo fallo.
- **Hecho y guardado en un commit propio (2026-12-20; compila y pasan las pruebas; sin mirar en el juego): los otros
  15 indicadores** que siguen al personaje (el dueño: "si hazlos"). 19 sitios en 15 archivos de
  `Content/UI` (Combo del Guerrero, Bastión, Overflow, Corrupción, Sintonía, Gates, Limit Break,
  Foco, Pistolero, Berserker, Calor, Stunner, Virtuoso, Invocador Avanzado y la barra flotante de
  `EterniaUI`) se colocaban con `mundo - Main.screenPosition`. Ahora van por `WorldToUI` o por
  el ayudante nuevo `EterniaUI.OverPlayer` (el centro del personaje, con los mismos píxeles bajo
  la cabeza a cualquier zoom). `OverlayClampSourceSmokeTest` vigila que nadie vuelva a lo viejo.
- **2026-12-20, segunda mirada del dueño.** (1) La gota del Crimson Trail en MAX: "quítala o hazla
  más pequeña". **Achicada y guardada** (en el mismo commit que los indicadores; compila): gota de 9x13 (era
  15x21), gotas de alrededor de 3x4 a 5x8 con más aire; muestra antes/ahora enseñada. El dueño,
  con el mod rearmado (14:32): "ya se ve mejor", pero el número se veía pequeño: pasa a escala 0,7.
  Luego: "bien ya quedó": el aspecto de la gota, aprobado. (2) La entrada del Prototype "no se ve
  diferente, no se siente amenazadora": el juego corría el `.tmod` de ayer a las 18:41, sin la
  entrada rehecha del Guerrero. Falta que el dueño vuelva a armar el mod (Build + Reload) y la mire.
  **Lección:** cuando el dueño dice que algo no cambió, comparar la hora de `Mods\ETERNIA.tmod`
  con la del código antes de tocar nada.
- **2026-12-23, el reporte del Discord (gros oeuf): estandartes de casa vacíos o que desaparecen.** Causa:
  al Eterno le faltaba `[AutoloadHead]` y eso cortaba el dibujo de los estandartes de todos. Ya estaba
  arreglado en `0220ee0` (por el minimapa), pero **los jugadores siguen con la 0.11, que no lo lleva**.
  Hoy: la causa completa en el código y la prueba vigila a cualquier NPC de pueblo.
  Contestado en el reporte el 2026-12-23 (mensaje 1585478821489156117). Sale en la 0.11.1 (ver Versiones).
- **2026-12-20, el Eterno.** (1) No salía en el minimapa: le faltaba `[AutoloadHead]` (arreglado y
  guardado con los indicadores; compila; la prueba lo exige). (2) El dueño pidió rediseñar su sprite
  "ya que tienes mejores skills": dentro de D-050 (sin cuerpo, el vacío con dos luces, humo, flota,
  sus 14 colores). Fallos nombrados (D-030) y tres conceptos quietos enseñados (A el velo, B el
  manto vacío, C el espectro). **El dueño eligió B, el manto vacío** (el manto abierto sobre la
  nada, el vacío de la cara al borde). **Hecho el generador `tools/gen_eternal.js`** (codixel; los
  25 cuadros y el icono; pasa `EternalNPCSpriteSourceSmokeTest` contra una copia). Corregidos de
  paso dos fallos que también tenía el viejo: los puntitos bajo el humo (parecían tierra) y el icono
  en forma de caja. **Enseñado al dueño (antes/ahora).** **2026-12-21, EN EL JUEGO** (el dueño: "no he
  visto que cambie el sprite del eternal"): `node tools/gen_eternal.js` escribió los PNG de
  `Content/NPCs` (el icono pasa de 28x28 a 32x28); pasan sus pruebas; SIN COMMIT, sin mirar en el
  juego (hace falta "Build + Reload": el `.tmod` de las 03:48 es anterior). `tools/gen_eternal.ps1`
  (el viejo) se queda hasta que el dueño diga que se puede borrar; correrlo pondría el viejo.
- **2026-12-20, el aura del Guardián** (el dueño, con captura: "mejora la animación del aura que
  genera para hacer daño"). **Hecho, SIN COMMIT (compila; sin mirar en el juego).** Fallos
  nombrados: el anillo era una línea de 2 px fuera de la rejilla que se perdía contra el cielo con
  un escudo oscuro (el de madera), el polvo blanco de diamante parecía estática, y el pulso que
  HACE el daño era un brillo de 8 ticks: nada decía "esto pegó". Ahora, en la rejilla 2x2: una
  **barrera de hexágonos** (más clara junto al borde, como una burbuja) con un borde nítido; al
  armarse se cierra desde arriba por los dos lados; **cada pulso es una onda** que sale del escudo
  hasta el borde e ilumina los hexágonos a su paso; si pegó, va a pleno brillo, el borde "suena" al
  llegar (suave, y menos en escudos rápidos: regla de 3 destellos por segundo) y saltan chispas de
  cada enemigo golpeado; plantado (Bastión), dorado con almenas y el anillo de dentro; motas del
  color del escudo en vez del polvo. Maqueta antes/ahora enseñada. `ShieldAuraSourceSmokeTest`
  fijaba el dibujo viejo (el círculo de segmentos): **cambiada** para fijar el nuevo (la regla de
  fondo no cambió). `DefensiveAuraProjectile.cs` lleva además 3 cambios de D-069 sin guardar (el
  escudo en la mano): al hacer commit, separarlos.
- **2026-12-20, las interfaces del menú (P)** (el dueño, con captura de la pestaña Soul: "quiero que
  nos enfoquemos en todas estas interfaces si puedes mejorarlas dimelas te puedes apoyar con pixel
  art tambien para la ui"). Le enseñé un boceto de Soul y la lista de mejoras; dijo "si hazlo" a
  empezar por Soul + las pestañas. **Hecho (compila; sin mirar en el juego), D-072:**
  (1) **42 iconos en pixel art** en una hoja, `Content/UI/EterniaIcons.png`, de
  `tools/gen_ui_icons.js` (codixel) y leída por `Content/UI/EterniaIcons.cs`; prueba nueva
  `UIIconSheetSourceSmokeTest` (mismo orden en el .js y en el C#). (2) **Todas las páginas del
  menú miden 960 x 628** (`EterniaUI.HubPageWidth`; antes Soul 760, Stats 560, Passives 1120,
  Codex 896, Establo 840): Stats se ensancha, Passives se estrecha un poco. (3) **Las pestañas se
  apoyan en el marco** con el icono de su página, la abierta más alta, y un **globito** con los
  puntos sin gastar en STATS y PASSIVES; las páginas del menú ya no llevan el cristal de arriba
  (ahí van las pestañas). (4) **La pestaña Soul, rehecha:** el emblema del Alma y una línea clara
  ("Level 2 · not promoted yet") en vez del subtítulo de programador; **el camino** con tres
  engastes (tu clase → Muro de Carne + nivel 20 → la subclase a la que vas; tras la promoción, tu
  subclase → Plantera → Moon Lord), en vez de "AWAKENS: WALL + LV 20"; Mechanic en una línea antes
  de la promoción y sin colores al azar; **cada afinidad con su icono y la subclase a la que lleva**,
  las cerradas con candado y "sealed" (D-061) y al final; las estadísticas con icono, **las que
  están en cero, apagadas y sin barra**; **los puntos sin gastar en un botón dorado** que abre
  Stats (o Passives); sin puntos, dos líneas legibles ("Vitality 0 · Power 0…", "1 node · 0
  milestones"). Pruebas cambiadas porque la regla cambió (anchos y textos): CharacterSheet,
  EterniaHub, StatsPanelClarity, BeastTaming, LevelCaps (el "AWAKENS" pasa a la etiqueta del Muro)
  y UIRework (EterniaIcons.cs en la lista de ayudantes). **Segundo paso (2026-12-20/21; el dueño
  eligió "Seguir con las otras", sin esperar capturas, sin commit): Stats, Passives, Codex y
  Establo, rehechos igual.** Un título común, `EterniaUI.DrawPageTitle` (icono a 2x, nombre en el
  color de la página, una línea de dónde estás: "3 points to spend…"), en las cinco páginas;
  `EterniaUI.DrawIconPill` (chip con icono). **Stats:** cada estadística con su icono (Vitality
  corazón, Power estrella, Precision mira, Agility velocidad, Focus estrella de maná), apagado si no
  te sirve, y con puntos para gastar la tarjeta dice "with the next one: …". **Passives:** cada nodo
  con el icono de su rama (el mismo que en Soul), apagado si está cerrado y solo con zoom ≥ 0,75;
  placas con esquinas cortadas; la barra lateral con iconos. **Codex:** sin "BOSS CODEX"/"ETERNIA";
  filtros con icono (libro, hoja, Muro, calavera), DROPS (bolsa) / BY RARITY (estrella), casillas de
  botín con esquinas cortadas, KILLS / BEST TIME / TOP RARITY con icono. **Establo:** chips con
  icono (pata, esbirro, corona) y la corona sobre el retrato del líder. 4 iconos nuevos (Bag, Leaf,
  Hourglass, Crown): 46. Prueba cambiada: CharacterSheet (el título 1.0 vive ahora en
  `DrawPageTitle`). **2026-12-21/23, el dueño (captura del título de Passives): "hay varios iconos
  q salen del margen" y el árbol "lo siento muy basico".** Los iconos, arreglados: el del título
  (48 px en una franja de 48) va ahora a 24 px dentro de una casilla dorada; los chips con icono
  miden 28-30 px (a 26 pisaba el borde); las filas de afinidad de Soul, 24 como mínimo. **El árbol,
  rehecho el 2026-12-23 (vio el boceto: "si hazlo asi"), D-073, sin mirar en el juego:**
  ramas en espiral sobre un cielo de estrellas; los nodos son engastes con el icono de lo que dan
  (círculo = coste 1-2, octágono = 3-5, octágono de oro = 6-7, rombo = keystone) en vez de tarjetas de
  198x40; caminos encendidos; el emblema del Alma en vez de "CORE"; tarjetas de rama en la barra
  lateral (clic = ir allí); zoom en pasos (0,5 / 1 / 1,5 / 2), con el árbol entero a la vista en el
  primero; un destello al aprender. Nada se dibuja fuera del marco. Nodos, costes y efectos, iguales.
  Un cambio al jugar: un nodo se compra **al soltar** el clic, para que arrastrar no compre.
  Archivos: `Content/Passives/PassiveTreeLayout.cs` (dónde va cada nodo), `Content/UI/PassiveTreeArt.cs`
  (cómo se ve), `PassiveUI.cs` (la página), `tools/gen_passive_tree.js` → `PassiveTree.png`, 2 iconos
  nuevos (Stone, Reach: 48). Pruebas nuevas: `PassiveTreeLayoutSmokeTest` (ejecuta la geometría con los
  nodos reales) y `PassiveTreeArtSourceSmokeTest`; cambiadas porque la regla cambió:
  `PassiveNodeTypes` (tarjetas → formas) y `ResponsiveUILayout` (botones de las tarjetas → teclas de la
  vista). 215/215. El título de las cinco páginas baja 3 píxeles (pisaba el borde de arriba).
  **Vista previa sin el juego:** un banco en el scratchpad (`uiharness`, `render.sh`) compila este mismo
  código con imitaciones de Terraria y lo pinta con su letra real; así se vio la página.
  El `.tmod` se armó el 2026-12-23 a las 18:27 con todo esto (juego cerrado); el juego lo cargó a las
  19:12 sin errores de Eternia en `client.log`. El dueño, al ver las imágenes del árbol: "se ve
  espectacular la vdd, ahora puedes mejorar el codex".
  **El Códice, rehecho el 2026-12-23, D-074, sin mirar en el juego:** a la izquierda, un
  camino con los 21 jefes a la vista (sin rueda ni filtros), encendidos en el color de su mejor
  rareza, el siguiente en oro y el Muro como puerta entre las dos épocas; una llave dorada con el
  tope de nivel y quién lo sube ahora. A la derecha, el jefe elegido vivo en su paisaje (sombra si no
  lo has vencido), cómo se invoca, qué abre, y KILLS / BEST TIME / TOP RARITY / LEVEL CAP. DROPS con
  rueda, solo lo que cae en la dificultad del mundo, y lo que trae la bolsa; BY RARITY como estaba.
  Archivos: `BossLogUI.cs` (la página), `BossRoad.cs` (el camino), `BossScene.cs` (el jefe en su
  sitio) en `Content/UI`; `BossGuide.cs` (cómo se invoca, qué abre) y `BossLoot.cs` (el botín) en
  `Content/Progression`. Prueba nueva: `BossCodexPageSourceSmokeTest`; cambiada porque la regla
  cambió: `BossLogSourceSmokeTest` (lista y filtros → camino). 216/216. Vista fuera del juego en
  1366x768, 960x540 y 800x600, con botín y cifras de ejemplo. El Devorador y el Cerebro cuentan como
  uno (el dueño: "cuentalos como uno"): 19 jefes.
  **Guardado en git el 2026-12-23** (el dueño: "si haz el commit"): las páginas del menú, los iconos, el
  árbol y el Códice en un commit, `e215dad`.
  **Soul y Stats, rehechas el 2026-12-23, D-075, sin mirar en el juego; guardadas el mismo día** (el dueño: "tambien
  mejora el indice de soul y stats para que se vean igual"): el mismo cielo, piedras y caminos. Soul: tu
  personaje vivo en el centro, las afinidades alrededor, el camino a la subclase abajo. Stats: una
  estrella con la figura de tu reparto; sus piedras también gastan. Archivos nuevos en `Content/UI`:
  `SoulConstellation.cs`, `PlayerPortrait.cs` (dibuja al personaje con el motor del juego),
  `StatStar.cs`; `PassiveTreeArt` gana `DrawVein`, `DrawHeart` y `DrawGlow`; `HeldItemOnBackLayer`
  pinta el arma a plena luz en el retrato. Prueba nueva: `SoulConstellationSourceSmokeTest`; cambiadas
  porque la regla cambió: `CharacterSheet` (ancho 400 → 508, filas de 21 a 36 px, sin la palabra
  MECHANIC), `ResponsiveUILayout` (chips de Stats → tamaño de la estrella) y `UIRework` (PlayerPortrait
  en la lista de ayudantes). 217/217. Vistas fuera del juego en tres tamaños, con ejemplos.
  Siguen SIN COMMIT también: las armas (D-069), el Eterno y el aura.
  El dueño armó el mod dentro del juego (Build + Reload) el 2026-12-23 a las 19:37 (árbol y Códice) y otra vez a
  las 20:03: ese `.tmod` ya trae Soul y Stats, y cargó sin errores de Eternia en `client.log`. **Falta:** que
  el dueño las mire (lo primero, el personaje de la página Soul) y diga qué tal el Códice.
- **La entrada del Prototype-01 (2026-12-19).** Primero el dueño dijo que no le salía (sin error
  en el registro); por si acaso, sin invocador (HEROsMod, un comando) el jugador más cercano hace
  de invocador, y dos líneas en `client.log` dicen qué forma eligió y si empezó la entrada. Luego
  la vio y pidió que la espada que cae sea **la de la mano** y que asuste más y sea más exagerada:
  **la del Guerrero, rehecha** (en el mismo commit que la entrada; compila, sin jugar): oscuridad y latidos, su espada al
  doble baja del cielo, cuelga, se entierra; el 01 cae sobre la empuñadura, la arranca, la alza
  sobre ti y ruge; la hoja se encoge ardiendo. `PrototypeWarriorForm.cs` (sección de la entrada) y
  la sección 4 nueva de `PrototypeEntranceSourceSmokeTest`.
- **Lo siguiente:** que el dueño juegue las cuatro formas, sus entradas y sus piezas (pasos P1 en
  pendientes).
  El 02 con cuatro pares de brazos queda para después (idea del dueño en
  `docs/prototype02-design.md`).

**Antes (2026-12-11):** el punto 1 de los Prototipos está terminado y guardado (ataques
`a40a922`, fase 3 `70a7925`, muertes `0d3e236`, zona de golpe `c31e2c6`; sin push). El punto 2,
el botín de jefe (D-059), está hecho y guardado (`0e9ea6c`). Ninguno de los dos jefes nuevos se ha jugado.
Lo siguiente es, por este orden:

1. que el dueño los pruebe en el juego (pasos en `PENDIENTES_Y_RIESGOS.md`, P1);
2. que el dueño decida la música de los jefes y si cada bolsa trae un objeto exclusivo de Experto;
3. abrir la 0.11 para el CHANGELOG: **aprobado** por el dueño el 2026-12-11 (con los jefes y las
   armas nuevas). Falta hacerlo: subir `build.txt` y escribir el CHANGELOG en las dos
   descripciones (el Workshop está en 7846 de 7900: hay que compactar) y en `changelog.txt`.

**Las armas, una por una (2026-12-11, D-060).** El dueño pidió revisar todos los sprites de
armas y sus animaciones: "que se sientan diferente al terraria normal y al calamity", cada una
con identidad propia y sin "grupos". Aprobó una muestra de 4 espadas ("si me gusta, sigue con
todas las armas").
- **Hecho y guardado, sin jugar:** las **21 espadas** (`fb618cd`; `tools/gen_swords.ps1`
  reescrito con `tools/weapon-kit.ps1`), cada una con su diseño y una animación de 4 fotogramas
  (una gota de sangre que cae, un brillo que sube hasta la punta, el frasco que se llena...). El
  código: `Content/Systems/WeaponAnimationSystem.cs` (la tabla de armas animadas).
- **Hecho y guardado, sin jugar (2026-12-12):** las **46 armas de fuego** (`tools/gen_guns.ps1`,
  nuevo): las 15 del Pistolero y su Training Pistol, los 9 prototipos del Ranger y las 21 del Energy
  Gunner. Antes 30 eran 4 plantillas recoloreadas (los rifles Laser, Ion y Quantum eran el mismo
  dibujo). Ahora cada una tiene su diseño y se mueve: el cascabel de la Rattler suena, la mandíbula
  de la Chatterbox castañetea, el tambor de la Autoloader gira, un agujero negro gira en la
  Singularity Barrage, la carga avanza entre los rieles abiertos del Railgun Prototype, una
  estrella cae en el halo de la Celestial Beam... El kit ganó `WB/WL/WC` (dibujo de perfil por
  materiales), `WShade`, `WTones` y `WMerge` (une colores casi gemelos: de ~35 a 7-26 colores,
  como vanilla). `gen_items.ps1` se salta lo que dibuja un generador con kit, y
  `WeaponAnimationSourceSmokeTest` exige que generador y tabla nombren las mismas armas con los
  mismos ticks. Arreglado de paso: `WRender` confundía `pL` con `pl` (las mayúsculas). Revisor:
  sin avisos de color; el contraste entra en el rango de vanilla (0,42-0,86). Compila; 202/202.
- **Hecho y guardado, sin jugar (2026-12-12):** los **21 arcos y ballestas** (`tools/gen_bows.ps1`,
  nuevo): los 16 del Archer, el Training Bow, el Revenite Longbow, la Nullsteel Repeater, el
  Longbow y la Resonant Crossbow. Antes eran un mismo dibujo pequeño recoloreado con cuerda blanca.
  Ahora: cuerda del color del material a la izquierda, palas en D (como vanilla) y algo que se
  mueve en cada uno (el corazón del Crimson Hunter late, la luna cruza el sol del Eclipse Recurve,
  un carámbano crece y se rompe en el Frostpiercer...). También la **Energy Sidearm** pasó a
  `gen_guns` (47 armas de fuego). Tabla: 89 armas animadas. Compila; 202/202. Revisor: sin
  avisos de color; tamaños entre 104 % y 133 % de su par de vanilla.
- **Hecho y guardado, sin jugar (2026-12-12):** las **40 armas mágicas** (`tools/gen_magic.ps1`,
  nuevo): las 13 del Cursed Mage, las 8 del Infinity Mage y la Apprentice Wand, las 16 del
  Elementalist y los cetros de Revenite y Nullsteel. Antes eran 5 plantillas (un palo de 1 píxel
  con un punto, un libro de pie con un símbolo). Ahora los bastones, cetros y varitas van en
  diagonal como los de vanilla; los tomos son un rombo con tapa, páginas y contratapa; y cada uno
  se mueve (una araña baja del Initiate's Grimoire, la corona del sol negro gira en el Eclipse
  Staff, el ojo del Doom Orb mira alrededor, la arena cae en el reloj del Sceptre of the End, el
  fénix bate las alas, el mundo gira dentro del Heart of Gaia...). Tabla: 129 armas animadas.
  Compila; 202/202. Revisor (primer fotograma): sin avisos de tamaño ni color; los únicos avisos
  son brillos sin contorno y chispas sueltas (estilo conocido).
- **Hecho y guardado (`ceb4866`), sin jugar (2026-12-12):** los **9 tomos** del Cursed Mage y del
  Elementalist ya no se empuñan como bastón (el dueño: "arregla los libros"): `CurseWeapon` y
  `ElementalStaff` tienen `HeldAsStaff` (true por defecto) y cada tomo lo pone en false, así el
  juego no gira 45° su rombo en la mano (como el Water Bolt). Los bastones siguen igual.
- **Hecho y guardado (`ceb4866`), sin jugar (2026-12-12):** las **49 armas del Invocador**
  (`tools/gen_summon_items.ps1`, nuevo; los ayudantes `MShaft`, `MBook`, `MDia`... pasaron de
  `gen_magic.ps1` a `weapon-kit.ps1`, con los mismos PNG de magia). Antes eran 5 plantillas (un
  mismo látigo con gancho recoloreado 16 veces, un libro de pie con cara, una caja gris). Ahora:
  - **16 látigos** en diagonal como los de vanilla, cada uno con SU forma (8 curvas y sus 8
    espejos) y el aspecto de su proyectil; una onda recorre la tralla y la punta hace algo (cae una
    gota del colmillo del Bloodfang, la mandíbula del Savage se cierra, la flor del Wildmend se abre).
  - **12 grimorios** ABIERTOS (se usan en alto): algo sale de las páginas (un alma, una calavera
    pequeña, un círculo de runas, la corona del Rey Muerto, gotas de vida hacia la filacteria,
    moscas, sangre del corazón apuñalado, murciélagos, el ojo del Vacío, dos espadas cruzadas).
  - **7 kits de dron** vistos desde arriba (cuatro rotores que giran; de lado parecían mesas), cada
    uno con su cuerpo y su arma.
  - **7 estandartes de la legión** de pie (farol con fuego fatuo, estandarte fantasma, cubo de
    piedra que flota, rombo con dos núcleos, faro con chispas, relicario con lanza, sol negro).
  - **6 recuerdos de la manada** (cabezas talladas y la garra del raptor) y el **silbato**.
  Tabla: 178 armas animadas. Compila; 202/202. Revisor (primer fotograma): sin avisos de tamaño ni
  color; quedan "contorno claro" en lo que brilla (Legion Lash, Void Grimoire) y un murciélago
  suelto del Swarm Grimoire (partícula), estilo conocido.
- **Hecho y guardado (`94da274`), sin jugar (2026-12-12):** los **13 puños del Fighter**
  (`tools/gen_fists.ps1`, nuevo). Antes eran un mismo guante de pie, dedos arriba, recoloreado 13
  veces. Ahora cada uno es un PUÑO que golpea a la derecha, de lado (como el emoji): el puño de la
  izquierda, el dorso, y delante los cuatro dedos doblados uno sobre otro, el pulgar arriba. Se usa
  como una pistola (`useStyle` Shoot), así que el juego lo sostiene recto y lo gira hacia el
  cursor: los nudillos van delante. Cada uno con su forma y algo que se mueve: vendas con la punta
  suelta al viento, una manopla de hierro con un brillo que baja, un guante de minero con hebilla de
  oro y una moneda que gira, enredaderas con espinas y esporas, roca con lava que late y llamas, tres
  garras de hueso con una vena y sangre, un guante de boxeo con un ala que aletea, placas de mitrilo
  con un fragmento de hielo que crece, un halo con una luz que lo recorre, una media luna de oro con
  icor, el caparazón y el cuerno de un escarabajo con veneno, cristal lunar con motas que caen hacia
  él, y los cuatro fragmentos que despiertan por turnos entre llamas de sombra. Un primer borrador en
  diagonal (como las garras de vanilla) parecía 13 botellas: no se veía ningún dedo. Los puñetazos
  (`_Punch`) no se tocaron (proyectiles, después). Tabla: 191 armas animadas. Compila; 202/202.
  Revisor (primer fotograma, contra Bladed Glove, Fetid Baghnakhs y Power Glove): sin avisos de
  tamaño, color ni contraste; solo partículas sueltas (esporas, motas), estilo conocido.
- **Hecho y guardado (`c1250aa`), sin jugar (2026-12-12):** los **13 escudos del Guardian**
  (`tools/gen_shields.ps1`, nuevo). Ya tenían 13 siluetas desde septiembre, pero medían 8x11 píxeles
  de arte (los de vanilla, 14-15 x 14-19), con sombreado de almohada y quietos. Ahora, las mismas
  13 formas al tamaño de vanilla y dibujadas como vanilla dibuja un escudo de frente (borde de
  metal con luz arriba a la izquierda, bisel, cara y emblema), y cada uno se mueve con su firma:
  sale una astilla de la rodela, el remache del de hierro pasa por los colores del templado, brilla
  la escarcha en la cresta de hielo, el ojo del Corrupto mira y parpadea, llamas en la cresta del
  Ember, giran los rayos del sol del Holy, se encienden uno a uno los galones del de entrenamiento,
  salen anillos del Mythril, titila la estrella del alado, corre el anillo de diamante por la media
  luna del Nightfall, sube veneno por el lomo del escarabajo, respira el cristal lunar y el corazón
  del Aegis pasa por los cuatro fragmentos. Tabla: 204 armas animadas. Compila; 202/202. Revisor
  (primer fotograma, contra Cobalt, Paladin's y Ankh Shield): sin avisos de tamaño, color ni
  contraste; queda "contorno claro" en el Ember (sus llamas brillan: estilo conocido).
- **Siguiente familia:** lo que queda de promoción. Cuatro de los cinco (ArcaneFocus, ImpactMace,
  PracticeYoyo, RageCleaver) son de subclases cerradas (D-061) y se saltan (el dueño, 2026-12-13:
  "Sí, sáltalos"); queda el InfinityTome. Los proyectiles y los impactos (también los puñetazos del
  Fighter), después.
- **Hecho y guardado, sin jugar (2026-12-12): la interfaz es un relicario de almas (D-062).**
  De tres bocetos el dueño eligió el B. Cambió en los ayudantes de `EterniaUI`, así que cambia
  toda la interfaz:
  - marco de piedra nocturna con vetas y una moldura dorada;
  - el cristal de alma del icono, engastado en oro, arriba de cada ventana grande, y uno chico en
    cada esquina;
  - regla dorada bajo el título, con una piedra del color del panel; título en crema;
  - barras y etiquetas con borde dorado; botones con borde dorado bajo el ratón;
  - pestañas del menú (`DrawTab`) de piedra, con la abierta en oro;
  - el Códice deja su marco propio y usa el mismo que las demás páginas.

  Los tooltips, el medidor de daño del jefe, la tarjeta de primeros pasos y las barras del HUD
  llevan un marco más delgado, con rombos de oro y sin cristales. Compila y pasan las pruebas. Una vista previa fiel
  (copia del dibujo en `scratchpad\ui_preview.ps1`, fuera del repo) se vio bien, pero NO se ha
  visto dentro del juego.
- **A medias (2026-12-13): accesorios y armaduras con diseño propio (D-063).** El dueño: "tambien
  mejora los sprites de armaduras y de los accesorios". Tras ver una muestra de cuatro accesorios
  dijo que siguiera así con los 73, por familias y un commit cada una; las armaduras, con casco,
  peto y grebas propios por set, un commit por clase; las piezas de las subclases cerradas se
  saltan.
  - **Hecho y guardado (`a0cfe01`), sin jugar: la familia Guerrero (17).** `tools/gen_accessories.ps1` (nuevo,
    con `weapon-kit.ps1`) dibuja cada una con su forma y 4 fotogramas: el Hemophage Sigil (fauces
    con colmillos y una gota que cae), el Bloodletter Band (brazalete con lanceta y sangre que
    baja), el Crimson Chalice (cáliz donde cae una gota), el Crimson Reliquary (custodia con el
    Sigil tras el cristal), el Sanguine Covenant (anillo con un rubí que late), el Brawler's Wraps
    (rollo de venda que ondea), el Chain Breaker (eslabón roto con chispas), el Endless Rhythm
    (metrónomo), el Unbroken Wraps (puño vendado con cadena), el Iron Covenant (guantelete de
    hierro, los dedos se encienden en orden), el Bulwark Charm (torre con aura), el Aegis Core
    (núcleo en una armila que gira), el Resonating Ward (diapasón que vibra), el Wardstone (menhir
    con anillos que se encienden), el Adamant Covenant (sello que estampa aura), el Eternal Bulwark
    (escudo con tres gemas) y el Soul of Steel (corazón de acero con el alma en la grieta).
    Registrados en `WeaponAnimationSystem` (221 en la tabla); la prueba de animación mira también
    `Content\Items\Accessories`. Revisor (fotograma 0 contra Shark Tooth Necklace): tamaño bien
    en los 17; contraste 0,59-0,66, en el medio de los accesorios de vanilla (0,35-0,84).
  - **Siguiente:** Tirador (17), Mago (19, sin los tres del Necromancer) e Invocador (17), y luego
    las armaduras (47 sets, sin LichRegalia), empezando por los gemelos y los cascos sin cara.
    (2026-12-16: las armaduras se hicieron antes, con Codixel, D-067; los 53 accesorios que
    faltaban, dibujados el mismo día: ver "Siguiente paso concreto".)
- **Pendiente de preguntar:** en `gen_items.ps1` quedan sin uso `Shp-GunslingerGun`,
  `$GunslingerGunSizes`, `Shp-Gun` y `Shp-Bow` (ningún objeto los usa ya: solo dibujarían un arma
  NUEVA sin generador propio). ¿Se borran?
- Instalada la skill pública **codixel** (`%USERPROFILE%\.claude\skills\codixel`, MIT): solo se
  usan sus principios de estilo; su flujo de "pedir una imagen de referencia" choca con D-028
  y manda la `eternia-sprites` (D-049).

Lo de abajo es de la 0.9 y se queda como historia.

**La 0.9 está publicada y anunciada (2026-12-05).** Se subió sin la lista de prueba completa:
solo se vio que carga sin errores (el `client.log` de la subida).

1. **El dueño pega la descripción del Workshop:** la página aún muestra la de septiembre (el
   Gunner y su Momentum, sin el Discord). En Steam: la página del mod → "Editar título y
   descripción" → pegar el texto de la 0.9, que se copia con
   `git show 4647150:description_workshop.txt | Set-Clipboard` (el archivo actual ya dice 0.10).
2. ~~Guardar en git la preparación de la 0.9~~ **HECHO (2026-12-05):** commit `4647150` y push.
3. **Jugar la 0.9** con `docs/PRUEBA_0.9.md` (pruebas 2 a 7) y vigilar #bug-reports
   (`.\tools\discord.ps1 reports`). Lo que salga se arregla en la siguiente versión.
4. **El Energy Gunner, TERMINADO en el código** (D-051, `docs/energy-gunner-discharge.md`): los
   7 pasos programados y guardados en git (1 `a3fde47`, 2 `0796e3b`, 3 `fde1d1f`, 4 a 7 `e7723d2`; sin push).
   **Nada se ha jugado.** Siguiente:
   - que el dueño diga si acepta el **ajuste del paso 6** (las armas disparan durante el rayo,
     todas se llenan en 5 s, la Descarga paga el 20 %; D-051 y `PENDIENTES_Y_RIESGOS.md`);
   - que lo juegue con los pasos que se le dieron en la conversación (la Descarga, la barra, las
     firmas, los accesorios, la Sidearm, la Sobrecarga tras Plantera);
   - publicar la guía en #guides solo cuando él lo diga (`.\tools\discord.ps1 guides -Yes`; el
     ensayo ya se hizo).
5. **El Advanced Summoner, TERMINADO en el código** (D-052, `docs/advanced-summoner-ascension.md`):
   los 7 pasos programados y guardados en git: 1 `b50910b`, 2 `3bf79d3`, 3 `036ac24`, 4 `70c763f`,
   5 a 7 `2c98078` (los 16 efectos, aparte: `93e26bb`; sin push). **Nada se ha jugado.** Siguiente:
   - que el dueño acepte o cambie el **ajuste del paso 6** (barra de 20 s, la Ascensión multiplica,
     eco del 20 %/40 %, descanso 15/12/10 s) y las dos decisiones abiertas en
     `PENDIENTES_Y_RIESGOS.md` (el +44 % tras los mecánicos; el Flinx, la rana y la araña de
     vanilla, que comparten un reloj de golpe);
   - jugarlo (los pasos para probar se dieron en la conversación);
   - publicar su guía en #guides con la del Energy Gunner, solo cuando él lo diga.
6. **Publicar la 0.10: EN MARCHA (2026-12-10; el dueño: "ya lo pruebo luego, sube todo al discord para
   ya lanzarlo").** Hecho: la 0.10 fechada el 2026-12-10; `changelog.txt` condensado a 5238
   caracteres (tenía 14 313; las notas de la 0.8 y la 0.9 no pasaron de 8000); el `.tmod`
   armado (`ETERNIA 0.10`, 888 archivos, SHA-256 `3A263215…6911A7`); 200/200 pruebas; los cuatro
   pósters (`tools/gen_poster.ps1`: energy, advanced, beast, tech), el anuncio
   (`docs/discord-posts/2026-12-10-0.10-announcement.md`) y el post de #mod-news
   (`2026-12-10-four-subclasses-finished.md`). **Discord PUBLICADO el 2026-12-10** por orden
   del dueño ("Todo ahora"), aunque Steam seguía con la 0.9 (última subida: 0.9, 5 dic; el
   registro de tML no mostraba ninguna publicación): anuncio (mensaje 1580514982716645396),
   guías (cuatro nuevas, nueve editadas) y #mod-news con los cuatro pósters (1580515402646294578).
   **0.10 PUBLICADA Y COMPROBADA (2026-12-10, 03:26 hora local):** las notas de Steam dicen
   "0.10 -- four subclasses finished…"; la copia del Workshop (`2026.10\ETERNIA.tmod`) es
   `ETERNIA 0.10`, 888 archivos, 1 125 183 bytes, SHA-256 `FBE8626B…8250D822`, IGUAL a
   `Mods\ETERNIA.tmod`: tModLoader volvió a armar el mod al publicar (por eso no coincide con el
   `3A263215…` que armé antes; mismos 888 archivos). **Falta solo** pegar a mano
   `description_workshop.txt` en la página de Steam (sigue la de septiembre). La siguiente
   versión no tiene número: anunciarla antes de subir `build.txt`. Pasos de siempre: armar el `.tmod` con el juego cerrado, revisarlo
   con `tools\tmod-inspect.ps1`, volver a fechar el CHANGELOG, subirlo y anunciarlo. Una versión
   se cierra con el `.tmod` subido. Ya lleva cuatro subclases nuevas sin jugar: conviene jugarlas antes.
7. **El Beast Tamer, TERMINADO en el código** (el dueño lo eligió el 2026-12-07; D-053,
   `docs/beast-tamer-taming.md`): consigue todas sus invocaciones **domándolas** (la idea del
   dueño, "tipo ARK"), tienen vida y se desmayan, se curan solo con los látigos de domador o con
   comida, y la Q es **PRIMAL FORM** (la líder se transforma).
   - **Paso 1 (domar y llamar) PROGRAMADO el 2026-12-07, en el commit `60cc684`, sin jugar:** las 15 especies
     de antes del Muro, rendir con el látigo, la barra y la comida, la calidad, la criatura con su
     dibujo real, el Silbato del Domador y las partidas viejas. Compila, 194/194 pruebas, `.tmod`
     armado. Detalle: sección 12 del documento de diseño.
   - La regla de "llevar su comida" quedó aprobada y los archivos viejos se borraron (el dueño,
     2026-12-07).
   - **Paso 2 (el Establo) PROGRAMADO el 2026-12-07, con commit, sin jugar:** la pestaña STABLE
     del menú (nombres, grupo, líder, nivel y experiencia, calidad, soltar), el silbato llama al
     grupo con el líder primero, y los niveles solo al lado de un Beast Tamer. Arregla el veneno
     del avispón, que nunca llegaba. Compila, 194/194. Detalle: sección 12 del diseño.
   - El botón RELEASE se queda y el paso 2 se guardó en un commit (`16853cd`; el dueño: "haz lo más
     conveniente").
   - **Paso 3 (vida, desmayo y curación) PROGRAMADO el 2026-12-07, guardado en git (el dueño: "si a
     todo", 2026-12-08), sin jugar:** el
     dueño eligió seguir con el Beast Tamer antes que otra subclase y aprobó la propuesta entera
     ("si a todo"). La vida sale de tu vida máxima por tamaño; los enemigos la hieren; a 0 se
     desmaya; los látigos de domador curan (Beast Whip 6 %, Beastcaller 8 %, la nueva **Wildmend
     Lash** tras Plantera 10 %) y FEED en el Establo la levanta. Compila, 194/194.
   - **Paso 4 (la Ferocidad y PRIMAL FORM) PROGRAMADO el 2026-12-08, sin jugar, guardado en git
     (`18b206b`, el dueño: "si hazlo"; sin push):** la Ferocidad se llena con la sangre de la herida de bestia que abren
     las mordidas y con cada presa que muere sangrando; llena, la Q transforma a la líder (dos tras
     Plantera, todas tras Moon Lord): más grande, más fuerte, más rápida, más dura, con el ataque
     de su familia (POUNCE, SWOOP, VOLLEY, FRENZY) y **un aspecto nuevo** (contorno que brilla en su
     color, tinte, estela, aura; lo pidió el dueño). Una sola barra sobre la cabeza. Compila,
     194/194. Detalle: sección 12 del diseño.
   - **Paso 5 (las criaturas de hardmode) PROGRAMADO el 2026-12-08, sin jugar, con commit** (el
     dueño: "haz todo el beast tamer ya luego lo pruebo", un commit por paso, sin push): solo el
     Beast Tamer doma el Unicornio, el Pigron y el Basilisco y las cinco nuevas (Grifo, Mantícora,
     Fénix, Hidra, Dragón estelar), cada una con su IA salvaje, su material, su manjar y su forma
     primal propia (otro dibujo y otro ataque). La Wyvern, a la fase 2. Compila, 194/194.
   - **Paso 6 (la rama Beast) PROGRAMADO el 2026-12-08, sin jugar, con commit:** 19 nodos (cada uno
     un bono para cualquier Invocador y un giro del domado, la vida, la curación, la Ferocidad o la
     forma para el Beast Tamer; cuatro huecos suyos) y la keystone **WILD HUNT** (las presas de la
     forma llenan la barra; llena al acabar, la forma vuelve a empezar). Los 8 nodos viejos y Apex
     Alpha devuelven sus puntos. Compila, 195/195. Diseño (lo decidió Claude): sección 12.
   - **Paso 7 (el equipo) PROGRAMADO el 2026-12-08, sin jugar, con commit:** tres sets, uno por
     parte del oficio (Wildstalker la sangre, Alphahide rehecho la manada, Primeval la forma; bono
     solo para el Beast Tamer) y la familia que se funde (Fang → Collar/Totem → Wildheart Mantle →
     con la Corona, Covenant of the Wild). Arte nuevo: orejas de lobo y cornamenta. Compila,
     196/196. Diseño (lo decidió Claude): sección 12.
   - **Paso 8 (el balance) PROGRAMADO el 2026-12-08, sin jugar, con commit:** cada especie pega por
     hueco 0,85-1x la invocación vanilla de su etapa (prueba nueva `BeastDpsSourceSmokeTest`); la
     calidad y el nivel suman +15 % cada uno como tope; los látigos del Beast Tamer en su ventana (el
     Savage y el Wildmend piden ectoplasma). Los látigos de antes del Muro pegan de más: lo decide
     el dueño (P2). Compila, 197/197.
   - **Paso 9 (la simulación) PROGRAMADO el 2026-12-09, sin jugar, con commit:**
     `tools/sim_beast_primal.ps1`. La Q contra un jefe vale +20/+16/+51/+49/+111 % (era
     +9/+13/+67/+67/+291 %): la forma pega x2,5 / x1,8 / x1,1 según cuántas se transforman, el abanico
     primal dispara tiros normales, la WILD HUNT se repite una sola vez y una criatura no recibe otro
     golpe durante 1 s. Compila, 197/197.
   - **Paso 10 (la guía y terminada) PROGRAMADO el 2026-12-09, sin jugar, con commit:** la guía
     `docs/beast-tamer-guide.md` y su traducción en `docs/en/`, el Beast Tamer en
     `ReleaseState` (once subclases), READY en las dos descripciones. Al escribirla salieron dos
     arreglos: el Alpha's Lash no abría la herida de bestia (ahora sí, 8 s) y el Despertar decía
     que la abren los látigos de domador (son los de combate). Compila, 197/197.
   - **Siguiente:** que el dueño lo juegue entero (los pasos se dieron en la conversación del
     2026-12-09); que diga si acepta los ajustes de los pasos 6 a 9 (los decidió Claude) y el P2 de
     los látigos de antes del Muro; publicar la guía en #guides solo cuando él lo diga.

8. **El Tech Summoner, TERMINADO en el código** (el dueño, 2026-12-09: "falta la otra subclase de invocador";
   entra en la 0.10; D-054, `docs/tech-summoner-assemble.md`): la Q **ASSEMBLE** te pega los drones
   al cuerpo y te da una armadura (placas) y un arma que disparas tú, distintas según el dron; la
   barra es de chatarra que recoges. 10 pasos, un commit por paso sin preguntar (sin push).
   - **Paso 1 hecho (2026-12-09, sin jugar):** la chatarra (solo la ve y la recoge su dueño), la Q
     que pega los drones, las placas, el clic que dispara, soltar, el descanso y el reinicio de 5 s.
     Se fueron el Power Core y el Overdrive; su equipo, el tónico y los nodos viejos ya alimentan
     la chatarra y el traje.
   - **Paso 2 hecho (2026-12-09, sin jugar):** seis trajes con su arma y su armadura (Scout,
     Repeater, Tesla, Plasma, Rail, Omega); el arma lleva la fuerza de toda la flota pegada.
   - **Paso 3 hecho (2026-12-09, sin jugar):** el Missile Drone (tras Plantera) y su traje, el
     lanzamisiles de hombro; sus explosiones empujan. **Siguiente: el paso 4**, los escalones (la
     torreta del hombro tras Plantera, todos los tipos tras el Moon Lord) y los textos del Despertar.
   - **Paso 4 hecho (2026-12-09, sin jugar):** tras Plantera, tu segundo tipo de dron es una torreta
     que dispara sola; tras el Moon Lord, todos los tipos, cada uno con su armadura. **Siguiente:
     el paso 5**, la rama Tech (19 nodos y la keystone; devolver los 11 viejos; quitar el falso
     crítico de invocación, también en `MilestonePlayer`).
   - **Paso 5 hecho (2026-12-10, sin jugar):** la rama Tech, 19 nodos y ENDLESS ASSEMBLY; los nodos
     viejos devuelven sus puntos; la afinidad y los milestones dan penetración de armadura, no
     crítico.
   - **Paso 6 hecho (2026-12-10, sin jugar):** tres armaduras con su bono solo para el Tech
     Summoner: Salvager (chatarra), Exoframe rehecho (el traje) y Dreadnought (el arsenal).
   - **Paso 7 hecho (2026-12-10, sin jugar):** la familia de accesorios que se funde (Capacitor Bank
     → Fusion Capacitor y Reactive Plating → Assembly Core → Covenant of the Machine); los tres pactos
     de Invocador no se ponen juntos.
   - **Paso 8 hecho (2026-12-10, sin jugar):** cada dron, a 0,90-0,96x la invocación vanilla de su
     etapa (antes 0,19-0,63x); los látigos tech, a 0,89-0,95x; arreglado el doble bono de invocación
     de los drones **y de la legión del Advanced Summoner**; el láser de los drones recibe la marca de
     los látigos vanilla.
   - **Paso 9 hecho (2026-12-10, sin jugar):** la simulación (`tools/sim_tech_assemble.ps1`): la Q
     valía +41/+57/+70/+95/+174 % y ahora +17/+25/+46/+53/+112 %, junto a sus hermanas. El traje dura
     10 s y descansa 15 s siempre; el arma, x1,1 la flota antes de Plantera y x1,3 desde Plantera;
     la chatarra, por dron y segundo.
   - **Paso 10 hecho (2026-12-10, sin jugar):** la guía `docs/tech-summoner-guide.md` y su
     traducción en `docs/en/`, el Tech Summoner en `ReleaseState` (**doce subclases**), READY en las
     dos descripciones; las guías del Beast Tamer y del Tech Summoner, en la lista de #guides.
   - **Siguiente:** que el dueño lo juegue (los pasos se dieron en la conversación del 2026-12-10);
     que diga si acepta lo que decidió Claude (sobre todo las reglas del paso 9 y que el arreglo del
     doble bono también baja la legión del Advanced Summoner con equipo); publicar las guías en
     #guides solo cuando él lo diga.
9. **Los jefes rediseñados (2026-12-10 y 11): SIN commit y sin jugar.** El pulido de las 4
   subclases nuevas quedó en pausa (sus hallazgos, en `PENDIENTES_Y_RIESGOS.md`, "Pulido de las 4
   nuevas") porque el dueño pidió primero mejorar los jefes ("siento que el sprite fue hecho por
   un niño").
   - **Prototype 01 = The Failed Vessel** (D-056, `docs/prototype01-design.md`): sale del
     documento de diseño del dueño y de **su imagen de referencia**. Al ver una primera versión
     dijo "quiero que se parezca a la de la foto", y se rehízo así.
     - Cómo es: un prisionero alto de armadura negra y esquirlas de hueso, con un casco roto y un
       solo ojo en forma de estrella violeta, el núcleo en lo alto del pecho, cuatro cadenas en X
       hasta estrellas de contención, cadena enrollada, tela violeta, pies en punta y llamas por
       todo el cuerpo.
     - Arte: frames de 344 px, un icono nuevo (el casco con la estrella) y una hoja `_Glow`.
     - Código: `CoreLift` en `PrototypeBoss` (el dibujo sube 64 px para que el núcleo caiga donde
       lo espera el código), color violeta, chispas que salen de las llamas del sprite, esquirlas
       de hueso y hierro y humo violeta al morir.
   - **Prototype 02 = The Vessel Repaired** (D-057, `docs/prototype02-design.md`). El dueño:
     "rediseña el 02 reparado y que se vea más majestuoso".
     - Cómo es: el mismo cuerpo del 01, reconstruido. Las grietas están reparadas con oro, lleva
       una corona de oro bajo un halo entero con rayos que giran, y el ojo es una estrella
       dorada. El núcleo está sellado en oro y las cadenas son ahora alas de hojas. Lleva una
       capa carmesí, un orbe de luz en la mano alzada y una espada grande. Su energía es dorada.
     - Arte: frames de 400 px (escala 1,15, más grande que el 01), un icono nuevo (casco, corona
       y halo) y una hoja `_Glow`.
     - Código: `CoreLift` 64, `ArtScale` 1,15, núcleo dorado, polvo de oro que cae de las alas,
       el halo y el orbe; roto, se oscurece hacia bronce. `EmberSpot` es ahora abstracto: cada
       Prototipo pone sus propias chispas.
     - Se quitaron del generador las funciones de la urna que ya nadie usaba (las imágenes salen
       idénticas).
   - **Efectos de los dos** (sesión del 2026-12-10): luces que brillan aparte (aditivo y con
     destello), estela al embestir, chispas del alma, estallidos al cambiar de fase, en cada golpe
     y al morir.
   - Compila, 200/200 pruebas, y `BossSpriteSourceSmokeTest` revisa ahora las hojas `_Glow` y los
     efectos. **No se ha visto dentro del juego.**
   - **Los ataques encajan con cada jefe** (2026-12-11, punto 1 de las mejoras; sin commit y sin
     jugar). El 01 ataca en violeta: zarpazo de tres garras al embestir, fuegos del alma que te
     persiguen y un ataque nuevo, el **latigazo de cadena** (línea de aviso y luego la cadena;
     una, dos o tres según la fase). El 02 ataca en dorado: tajo de espada y hojas de sus alas
     que te persiguen. Los drones de máquina ya no salen. Clases nuevas en
     `Content/Projectiles/Bosses`: `PrototypeShotColors`, `PrototypeClawSlash`,
     `PrototypeSeeker`, `PrototypeSoulWisp` y `PrototypeChainLash`.
   - **La fase 3 tiene su propio dibujo** (2026-12-11; sin commit y sin jugar). Bajo el 35 % de
     vida, cada jefe usa su hoja `_Phase3` (con su `_Glow`):
     - el 01, **desencadenado**: cadenas rotas colgando de los grilletes, más grietas y más fuego;
     - el 02, con **el oro agrietado**: grietas de luz, el halo roto, una punta de la corona
       partida, la capa rasgada, una hoja menos por ala y el orbe descontrolado.

     Al romperse, cada uno suelta su estallido (`BreakApart`). `BossSpriteSourceSmokeTest`
     revisa las hojas nuevas (commit `70a7925`).
   - **Cada uno muere a su manera** (2026-12-11; sin jugar). El golpe mortal lo
     deja con 1 de vida y empieza un reloj de muerte (`NPC.ai[1]`). El servidor da después el
     golpe final, que suelta el botín.
     - El 01 convulsiona, suelta las cadenas, **arde de los pies a la cabeza** y su núcleo
       estalla.
     - El 02 sube entre **rayos de luz**, se llena de oro hasta quedar blanco y **se hace
       añicos**.

     Es la primera vez que el mod lee los píxeles de una textura (`GetData`): si algo falla al
     matarlos, mirar `client.log`. Commit `0d3e236`.
   - **Se le puede pegar en todo el cuerpo** (2026-12-11, D-058; commit `c31e2c6`, sin jugar).
     - La zona de golpe cubre de la cabeza a los pies: 120x300 el 01 y 150x350 el 02.
     - Hace daño al tocarlo solo en la caja de siempre, 92x112 alrededor del núcleo
       (`ModifyCollisionData`).
     - Para eso, `NPC.Center` es ahora el centro del cuerpo. Toda la pelea (moverse, apuntar,
       disparar, luces, el alma, los puntos débiles, las cadenas) sale de `Core`, 64 px más
       arriba.
     - **El punto 1 está terminado.** Al probarlo, vigilar si la pelea dura menos ahora que se le
       acierta más.
   - **Sueltan lo mismo que un jefe de vanilla** (2026-12-11, D-059; commit `0e9ea6c`, sin jugar).
     - Un trofeo, 1 de 10, en todos los modos.
     - Fuera de Experto, el botín suelto y una máscara (1 de 7).
     - En Experto y Maestro, una bolsa del tesoro por jugador, con el mismo botín.
     - En Maestro, la reliquia de oro.

     Código en `Content/Items/Bosses/Loot/` y `Content/Tiles/Furniture/`. Dibujos de
     `tools/gen_bossloot.ps1`. Prueba nueva: `BossLootSourceSmokeTest` (201 pruebas). **El punto 2
     está terminado**, salvo la música y el objeto exclusivo de Experto, que decide el dueño.
   - **Falta que decida el dueño:** (1) la propuesta de cadenas o alas que reaccionan; (2) el
     número de la próxima versión. El CHANGELOG para jugadores espera ese número, porque la prueba ModMetadata exige que
     vaya con la versión de `build.txt` (hoy 0.10, ya publicada). Además, `description_workshop.txt`
     está en 7846 de 7900 caracteres. Falta probarlo en el juego y preguntar por el commit.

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
  - Guardado en git el 2026-12-05, junto con los sprites (`9ae3e20`).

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
- **Guardado en el commit `9ae3e20`** con el sí del dueño ("si haz el commit"): 62 PNG, 7
  scripts de `tools/`, el arreglo de la funda y los documentos (de ayer y de hoy). Sin push.
  `en-US.hjson` aparece cambiado, pero eso lo hizo tModLoader: se quedó fuera.

## Esta sesión (2026-12-05, tarde): los proyectiles animados y el Eterno sin forma

Solo visual y local: nada se sincroniza ni decide nada. El arte se regeneró desde `tools/`, se
midió con `sprite_check.ps1` y se comprobó con huellas SHA1 (solo cambiaron los PNG buscados).
Detalle en `change-log.md`.

- **Ayudante nuevo** `Content/Projectiles/ProjectileFx.cs`:
  - frames apilados (`Animate`);
  - estela de copias que se desvanecen (`KeepTrail`, `Draw`);
  - `grow` (tamaño solo del dibujo);
  - `headFirst` (la caja de golpe en la cabeza de los dardos).
  - `gen_bolts.ps1` acepta `frames=N`.
- **20 proyectiles con 4 frames:**
  - las bolas del aprendiz;
  - las 4 de energía, la flecha de constelación, la estrella y el dragón del Arquero;
  - el dron y el plasma de Prototype-01;
  - el láser de los drones invocados;
  - Bone Spike (sale del suelo y se desmorona), Thorn Seed (respira; contraste 0,28 → 0,77) y
    Ember Patch;
  - el orbe de la Perdición y las gotas del Overload.
- **Sin dibujo nuevo:** la singularidad se hincha antes de estallar; Soul Slash y el tajo del
  jefe dejan estela y se ven centrados.
- **Arreglo de paso:** el brote de Thorn Seed nunca salía (esperaba un tiempo que la semilla no
  llega a tener).
- **No tocados:**
  - el yoyo, los minions, los látigos y los tajos (ya animados);
  - las 3 familias por arma, con 46 dibujos. Queda como decisión del dueño
    (`PENDIENTES_Y_RIESGOS.md`).
- **Documentos:**
  - CHANGELOG 0.9 en los tres textos (Workshop: 7864 de 7900);
  - `PRUEBA_0.9.md` (prueba 7), `PENDIENTES_Y_RIESGOS.md` y `REFERENCIA_TMODLOADER.md`;
  - las skills `eternia-sprites` y `eternia-vfx`.
- **Estado:** compila sin avisos; 184/184 pruebas; `.tmod` rearmado. **Nada de esto se ha visto
  en el juego.**
- **Después, "mejora la apariencia del eternalNPC":** primero lo hice humano (capucha dorada,
  capa, botas, guante). El dueño lo rechazó: "el eternal tiene que ser un ser que no tiene forma
  y tiene que generar misterio con la misma paleta de colores". Queda como regla **D-050**.
  - `tools/gen_eternal.ps1` reescrito otra vez: capucha con un vacío y dos luces, sin cuerpo,
    humo que acaba en una cola y flota, bordes que ondulan al caminar, motas de alma, y un
    zarcillo de sombra que sostiene el farol (lo único que lo ilumina).
  - Solo los 14 colores de siempre (usa 13). Contraste 0,73 (Mago 0,69).
  - Mismas 25 poses; el icono es la capucha con el vacío. Solo cambiaron sus 2 PNG.
  - CHANGELOG en los tres textos (Workshop: 7868 de 7900), `PRUEBA_0.9.md` (prueba 7, paso 4),
    `PENDIENTES_Y_RIESGOS.md`, `DECISIONES.md` y las skills `eternia-design` y `eternia-sprites`.
  - 184/184 pruebas. Sin ver en el juego.
- **Commit:** `4d02c49` (proyectiles y Eterno juntos), con el sí del dueño.

## Esta sesión (2026-12-05, noche): la 0.9 sale, y arreglos pequeños

- La 0.9 se publicó, se anunció y se guardó en git (`4647150`, con push).
- **Arreglos para la siguiente versión** (aún sin número; detalle en `change-log.md`):
  - el nodo "Weakpoint Detection" del Yoyo Master ahora es **Taut String** (las partidas
    guardadas lo conservan);
  - prueba nueva `EnergyDpsSourceSmokeTest`: el **Hyper Beam** baja de 70 a 60 de daño;
  - la **Training Pistol** redibujada;
  - **ocho armas de promoción** ya muestran su propio dibujo (antes salían el Alma del Ranger,
    un escudo, un guantelete o un bastón).
- **Estado:** compila; 185/185 pruebas. **Sin ver en el juego.** Se abrió la 0.10 con ellos y
  se guardó en un commit (el dueño: "si a todo").
- **El Energy Gunner, diseñado** con el dueño en cuatro rondas de `/grill-me` ("si a todo" tres
  veces y "siii esta bien"): **D-051** y `docs/energy-gunner-discharge.md`. El calor se GASTA:
  cada disparo guarda su daño en el calor y la Q (la **Descarga**) lo suelta todo como un rayo.
  Siete pasos, un commit por paso.
- **Paso 1 (la mecánica) programado:** la Descarga, el calor que guarda daño, la cadencia como
  único premio por mantenerlo, la línea roja y la Sobrecarga (Plantera), el rayo que sigue al
  cursor y el sobrecalentamiento sin bloqueo (Moon Lord), la barra con su lectura, el cuerpo
  (vapor, chispas) y los textos del Despertar y del panel. Detalle en la sección 9 del diseño.
  **Compila y pasan las pruebas, pero no se ha jugado.**
- **Quedan con textos del calor viejo** hasta su paso: el Reactor Suit (paso 3), los accesorios
  y el tónico Coolant Draught (paso 4) y los tooltips de las armas (paso 5).
- Paso 1 guardado en git: `a3fde47` (sin push).
- **Paso 2 (el árbol) programado:** la rama Energy son 19 nodos y **MELTDOWN**; los 8 nodos
  viejos y Overcharged Core se retiran y devuelven sus puntos. Cada nodo da algo a cualquier
  Ranger y cambia la Descarga del Energy Gunner (tabla en la sección 4 del diseño). El nodo 16 se
  llama **Lingering Charge** (Residual Charge ya era de Infinity). La barra mueve sus marcas con
  los nodos. Prueba nueva `EnergyBranchSourceSmokeTest`; cuatro pruebas al día.
  **Compila y pasan las 187 pruebas, pero no se ha jugado.**
- Paso 2 guardado en git: `0796e3b` (sin push).
- **Paso 3 (las armaduras) programado:** **Coilwright** (nuevo, inicio de hardmode: el ciclo),
  el **Reactor Suit** con bono nuevo (la Descarga) y el **Fusion Exo** (nuevo, tras Golem: la
  línea roja). Bonos y recetas en la sección 5 del diseño. Dibujos nuevos desde
  `tools/gen_armor.ps1` (42 sets). **Compila y pasan las 187 pruebas, pero no se ha jugado.**
- Paso 3 guardado en git: `fde1d1f` (sin push).

## Esta sesión (2026-12-05 y 06): "haz todo el energy gynner" -- pasos 4 a 7

Detalle en `change-log.md` y en la lista de pasos del diseño.

- **Paso 4, los accesorios:** la familia del reactor se funde hasta el **Reactor Covenant**
  (con el Eternal Sight); **Arc Condenser** y **Reactor Covenant** nuevos. Nada cancela ya un
  sobrecalentamiento: la Plating y el tónico dividen su quemadura a la mitad.
- **Paso 5, las firmas:** cada una de las 21 armas tiene la suya, y la **Energy Sidearm** es ya un
  arma de energía que suena "READY". Daños a 0,92x-1x de vanilla (cambios grandes: Hyper Beam
  70 → 34, Stellar Railgun 260 → 443). Dos debuffs y un proyectil nuevos.
- **Paso 6, la simulación** (`tools/sim_energy_discharge.ps1`): con los números de antes,
  descargar rendía MENOS que el arma sola. Se cambiaron cinco reglas (ver D-051, "Ajuste del
  paso 6"); ahora la Descarga da de +14-22 % en el Muro a +77-121 % tras el Moon Lord.
  **Espera el visto bueno del dueño.**
- **Paso 7:** la guía en español y en inglés, el README, `ReleaseState` (9 terminadas), STATE OF
  THE MOD y CHANGELOG 0.10 en los tres textos. Ensayo de Discord `guides` hecho; **no se publicó
  nada.**
- **Estado:** compila; **189/189 pruebas. Nada se ha visto en el juego.** Guardado en git con el
  sí del dueño ("si haz el commit"): `e7723d2`, un solo commit para los pasos 4 a 7 (comparten
  archivos); `en-US.hjson` solo con nuestras líneas. Sin push.

## Esta sesión (2026-12-06): el Advanced Summoner, diseño y pasos 1 a 4

- El dueño eligió seguir con las subclases del Invocador, empezando por el **Advanced Summoner**:
  "la version mejorada de la clase invocador", con más huecos en su árbol y una habilidad que
  mejore sus invocaciones. Diseñado en tres rondas ("si a todo" cada vez): **D-052** y
  `docs/advanced-summoner-ascension.md`.
- **Paso 1 (la mecánica) programado** (detalle en la sección 9 del diseño):
  - la barra **Command** se llena mientras las invocaciones golpean (por huecos llenos; x2 sobre
    el enemigo marcado) y baja despacio al parar;
  - la Q es la **Ascensión**: 6 s de brillo, +20 % de daño y un **eco** del 30 % de cada golpe
    a otro enemigo; luego descansa 10 s;
  - Plantera: 7 s y el eco salta a 2; Moon Lord: 8 s y una ráfaga de cada invocación al acabar;
  - +1 hueco al ascender (antes +2); se van el Overclock y el bono Legión;
  - funciona con TODAS las invocaciones, también las de vanilla; viaja por red (brillo).
- **Quedan con textos viejos** hasta su paso: los nodos de la rama (paso 2), las armaduras
  (paso 3) y los accesorios (paso 4). En `PENDIENTES_Y_RIESGOS.md`.
- **Estado:** compila; **190/190 pruebas. Nada se ha visto en el juego.** Guardado en git con el sí del
  dueño ("si haz el commit"): `b50910b`; `en-US.hjson` solo con nuestra línea. Sin push.
- **Paso 2 (la rama) programado**, con la lista aprobada por el dueño ("si a todo"): la rama
  Fusion son 19 nodos y **ETERNAL HOST** (tabla en la sección 3 del diseño). Cada nodo da algo a
  cualquier Invocador y cambia la barra o la Ascensión del Advanced Summoner; sus 4 huecos (nodos
  3, 8, 13 y 18) son solo suyos. Los 8 nodos viejos y Living Swarm devuelven sus puntos. Prueba
  nueva `FusionBranchSourceSmokeTest`; cuatro al día. **Compila; 191/191. Sin jugar.**
- Paso 2 guardado en git con el sí del dueño ("si haz el commit y continua"): `3bf79d3` (sin push).
- **Paso 3 (las armaduras) programado** (tabla en la sección 9 del diseño): **Herald** (nuevo, al
  empezar el hardmode: la barra un 25 % más rápida y el marcado x3), **Legion Regalia** (rehecho:
  la Ascensión 1 s más y el eco un 10 % más; ya no da +2 huecos a cualquiera) y **Ascendant**
  (nuevo, tras Golem: +2 huecos y 10 de defensa ignorada en la Ascensión). Las piezas sirven a
  cualquier Invocador; el bono de set, solo al Advanced Summoner. Arte nuevo desde
  `tools/gen_armor.ps1` (dos cascos nuevos: el gorro del heraldo y la corona de rayos). Cuatro
  pruebas al día. **Compila; 191/191. Sin jugar.**
- Paso 3 guardado en git con el sí del dueño ("si haz elk commit y continua"): `036ac24` (sin push).
- **Paso 4 (los accesorios) programado** (tabla en la sección 9 del diseño): una sola familia,
  **Commander's Sigil -> Legion Standard + Herald's Horn -> Warlord's Banner -> Covenant of the
  Host** (con la Eternal Crown). Cada pieza combinada da lo de sus partes en un hueco y no se pone
  junto a ellas. Nuevos: el **Warlord's Banner** (la Q descansa 2 s menos) y el **Covenant of the
  Host** (la Ascensión pega un 10 % más). El Overclock Governor se llama ahora **Herald's Horn**
  (misma clase: las partidas lo conservan). El Legion Standard ya no pide el Summoner Emblem.
  Tres dibujos nuevos (cuerno, estandarte, sello). Prueba nueva `HostFamilySourceSmokeTest`.
  **Compila; 192/192. Sin jugar.** Ya no quedan textos viejos del Advanced Summoner.
- Paso 4 guardado en git: `70c763f` (sin push).

## Esta sesión (2026-12-06, tarde): el Glacial Shield, 16 efectos y los pasos 5 a 7

Detalle en `change-log.md` y en la sección 9 del diseño.

- **El Glacial Shield frena de verdad** y una prueba nueva (`NpcDebuffSourceSmokeTest`) falla si
  un efecto solo de jugador se pone a un enemigo. Guardado: `1ed7f0a` (sin push).
- **Los otros 16 efectos** que no hacían nada a los enemigos ya funcionan (el dueño dijo que sí):
  frenos, congelación, la herida de las bestias, el electrificado. Guardado: `93e26bb` (sin push).
- **Paso 5, los bastones** (propuesta aceptada: "si continua"): las criaturas de la legión rodean y
  **embisten** (solo pegan en la embestida), +5 % por cada otra viva hasta +30 %, a 0,90-0,95x por
  hueco de la invocación vanilla de su etapa (antes 2,3x-4x). Siete firmas; el 7.º bastón, el
  **Phantom Reliquary** (tras Plantera), y el Singularity Core se funde de él. El Fusion Whip
  suena y dice "ASCEND". Prueba nueva `SummonDpsSourceSmokeTest`.
- **Paso 6, la simulación** (`tools/sim_advanced_ascension.ps1`): la barra se llenaba en 1-2 s y
  la Ascensión se diluía. Ahora: barra de 20 s, la Ascensión multiplica (x1,2; x1,3 tras el Moon
  Lord), eco del 20 % (40 %), descanso 15/12/10 s. Resultado: +17 % al inicio de hardmode, +44 %
  tras los mecánicos, +52 % tras Plantera, +98 % tras el Moon Lord.
- **Paso 7:** la guía en español y en inglés, `ReleaseState` (10 terminadas), README, la lista de
  guías del bot (sin publicar), STATE OF THE MOD y CHANGELOG 0.10 en los tres textos.
- **Estado:** compila; **194/194 pruebas. Nada se ha visto en el juego.** Guardado en git con el
  sí del dueño ("si haz los commits y continua"): `93e26bb` (los 16 efectos) y `2c98078` (pasos 5
  a 7); cada uno se compiló y probó por separado antes de guardarlo. `en-US.hjson` solo con
  nuestras líneas. Sin push.

## Esta sesión (2026-12-07): el Beast Tamer, diseñado

- Commits de lo anterior con el sí del dueño: `93e26bb` y `2c98078` (ver arriba).
- Se revisó cómo estaban el Beast Tamer y el Tech Summoner (Q de "más daño", críticos de
  invocación que no existen, 8 nodos, un set, sin guía). El dueño eligió el Beast Tamer y su
  idea: domar como en ARK. Cuatro rondas de `/grill-me`: **D-053** y `docs/beast-tamer-taming.md`.
  Las tres bestias imponentes las inventé yo (el dueño: "tú invéntalas"); la Q se llama PRIMAL
  FORM (eligió él). Nada programado todavía.

### El paso 1 del Beast Tamer: domar y llamar (2026-12-07)

El dueño: "empieza el paso 1". Programado en pasos pequeños, compilando cada uno:

- **Datos** (`Content/Taming/`): las 15 especies (`TameSpeciesRegistry`), sus 4 dietas
  (`TameFood`: carne, fruta o setas, insectos, pescado; los bichos dorados, el Golden Delight y la
  Golden Carp son comida perfecta), las reglas (`TamingRules`) y el registro de cada criatura
  (`TamedCreature`). Los cuadros de animación se leyeron de los dibujos de vanilla.
- **Rendir** (`TamingGlobalNPC`): el latigazo de un Invocador que lleva su comida deja a la
  criatura RENDIDA por debajo del 20 % (el golpe nunca la mata). Cae, no pelea, no muere, ninguna
  invocación la ataca, y sale la barra; cada golpe le quita barra y calidad; a los 30 s se levanta.
  El servidor decide todo (paquetes `TameSubdue`, `TameFeed`, `TameResult`; `TameDespawn` se fue).
- **Dar de comer** (`BeastTamingPlayer`): con su comida en la mano, clic sobre ella; la comida no se
  come ni se suelta (`TamingFoodGlobalItem`).
- **La invocación** (`TamedCreatureMinion`): se dibuja con el sprite de vanilla de la criatura que
  domaste (un slime verde sigue verde) y se mueve según su familia: camina y salta, vuela, dispara
  (el avispón) o nada (el tiburón, más fuerte en el agua). Ocupa ½, 1 o 2 huecos.
- **El Silbato del Domador** (`TamerWhistle`, sprite de `gen_items.ps1`): llega con la primera
  doma; llama a las más nuevas que quepan en tus huecos. Se fabrica con 8 de madera.
- **Lo viejo:** los 6 bastones son recuerdos (no invocan, se venden); la lista vieja no se carga y
  el jugador recibe un aviso una vez. Con el sí del dueño se **borraron** las 6 bestias viejas
  (sus minions, su base `BeastMinion`, sus PNG y su parte de `gen_summons.ps1`) y el registro
  viejo `BeastTameRegistry`; los tótems ya no apuntan a nada. La regla de llevar su comida, aprobada.
- Pruebas: `BeastTamingSourceSmokeTest` reescrita para el sistema nuevo; `BeastTamerSourceSmokeTest`,
  `SummonSpriteSourceSmokeTest`, `DefaultAssetCoverageSourceSmokeTest` y
  `MultiplayerBleedSourceSmokeTest` al día (y vigilan que las bestias viejas no vuelvan). Compila sin avisos, 194/194, `.tmod` 0.10 armado. **Nada se ha jugado.**
- CHANGELOG de 0.10 (las dos descripciones y `changelog.txt`): entrada del domado; la línea de
  los efectos que no hacían nada pasa de 17 a 12 (las cinco bestias viejas ya no se invocan).
  El Workshop queda en 7892 de 7900 caracteres (se acortaron líneas de 0.2, 0.5, 0.6 y 0.8).
- Commit `60cc684` con el sí del dueño ("si continua"); sin push.

### El paso 2 del Beast Tamer: el Establo (2026-12-07)

El dueño: "si continua". Programado en cuatro partes, compilando cada una:

- **Datos:** cada criatura guarda si está en el grupo (`InPack`); el jugador guarda su líder
  (`StableLeader`). Reglas en `TamingRules`: +3 % de daño por nivel, 100 x L x L de experiencia
  para pasar del nivel L, techo 10 para las de antes del Muro (`TameSpecies.MaxLevel`).
- **Experiencia:** cada golpe de una criatura (con el cuerpo o con un disparo) suma su daño, solo
  en el cliente de su dueño y solo si es Beast Tamer; ni muñecos, ni bichos, ni estatuas. Al subir:
  texto, sonido y su daño sube al momento.
- **El avispón:** sus aguijones ahora recuerdan quién los disparó
  (`TamedShotGlobalProjectile`): envenenan (en el paso 1 no lo hacían) y dan experiencia.
- **La página** (`StableUI`): pestaña STABLE (solo para un Invocador o quien guarda criaturas) y
  clic derecho en el silbato. Filas con retrato, nombre que se escribe, calidad, nivel con barra,
  daño, IN PACK / RESTING, LEAD y RELEASE (dos clics). El marco usa el violeta del mod (lo exige
  `UIIdentityPaletteSourceSmokeTest`).
- **El silbato** llama al grupo: el líder primero; las que descansan no salen.
- Pruebas: `BeastTamingSourceSmokeTest`, sección "Step 2: the Stable". Compila sin avisos, 194/194.
  **Nada se ha jugado.** El botón RELEASE (añadido por Claude) se queda: el dueño dejó la decisión
  a Claude ("haz lo más conveniente"), y el paso 2 se guardó en un commit, sin push.

### El paso 3 del Beast Tamer: vida, desmayo y curación (2026-12-07)

El dueño: "sigamos con la siguiente subclase". Claude corrigió un error suyo (había dicho que
quedaban "tres pasos"; son 10 y van 2) y el dueño eligió **terminar el Beast Tamer primero**. Luego
aprobó la propuesta del paso 3 entera ("si a todo"). Detalle: sección 12 del diseño.

- **Vida:** tu vida máxima por tamaño (40/70/120 %, +3 % por nivel), guardada como fracción.
- **Golpes:** cuerpos de enemigos y disparos hostiles (estos al doble, como al jugador), con la
  defensa de la criatura original y 40 ticks de gracia; los decide el cliente del dueño.
- **Desmayo:** humo, "Name fainted!", una línea en el chat; el silbato no la llama hasta que coma.
- **Látigos de domador:** Beast Whip 6 %, Beastcaller Whip 8 % y la **Wildmend Lash** nueva (tras
  Plantera, clorofita y 2 Life Fruit, 66 de daño), 10 %; una vez por latigazo. Dibujos nuevos de
  `gen_whips.ps1` y `gen_items.ps1` (solo cambiaron los dos PNG nuevos).
- **FEED** en el Establo (ahora de 840 de ancho, con la columna LIFE): una comida la deja entera y
  la levanta si estaba desmayada; gasta primero la comida normal.
- Textos: tooltips de los tres látigos (el % sale de `TamingRules`), el silbato, los CHANGELOG
  (Workshop 7892 de 7900).
- Pruebas: `BeastTamingSourceSmokeTest` sección "Step 3"; compila sin avisos, 194/194. **Nada se ha
  jugado, ni en un jugador ni en multijugador.** Guardado en git con el sí del dueño ("si a todo",
  2026-12-08), sin push.

### El paso 4 del Beast Tamer: la Ferocidad y PRIMAL FORM (2026-12-08)

El dueño aprobó las seis preguntas ("me gusta que la primal form tambien cambie el aspecto y si a
todo") y el commit del paso 3 (`98aa2f5`). Detalle: sección 12 del diseño.

- **La sangre:** cada golpe de una criatura de un Beast Tamer abre la herida de bestia (3 s, +1,5 s
  por mordida, hasta 8 s). La Ferocidad sube 4 por segundo por enemigo que sangra por ti (hasta 3)
  y 10 por presa que muere sangrando (paquete nuevo `BeastPrey`, del servidor al domador). Sin
  sangre, a los 5 s se vacía en 30 s. Se quitaron el daño pasivo, el suelo de PERFECTED y los +25
  por especie nueva.
- **La Q:** transforma a la líder (o a la de más nivel fuera); dos tras Plantera, todas tras Moon
  Lord. 12/14/16 s y descanso 15/12/10 s. Sin criaturas fuera no se gasta. Acaba si se desmaya.
- **La forma:** x1,5 de tamaño, x1,6 de daño, x1,4 de velocidad, x1,5 de aguante. POUNCE con onda
  al caer (proyectil nuevo `PrimalPounceWave`), SWOOP en línea recta, VOLLEY de 5 aguijones, FRENZY
  del tiburón (muerde el doble de seguido, heridas el doble de largas).
- **El aspecto:** contorno que late en el color de su especie (`TameSpecies.AuraColor`, nuevo), tinte,
  estela de imágenes, motas, luz; al transformarse rugido, destello y "PRIMAL FORM!".
- **La barra:** una sola, sobre la cabeza (`BeastTamerUI`); antes salían dos encimadas. No escribe la
  tecla (la regla de las barras lo prohíbe), aunque la propuesta decía "PRIMAL FORM [Q]".
- **Lo viejo:** los nodos de la rama, la keystone, la armadura Alphahide, los accesorios, el tónico y
  los escalones siguen sirviendo (llenar, vaciar, "la forma pega más", que ahora multiplica). Sus
  textos dicen lo nuevo; sus números se revisan en el paso 7.
- Textos: ceremonia, página del Alma, rama, keystone, tooltips y CHANGELOG (Workshop 7887 de 7900:
  se acortaron tres líneas viejas).
- Pruebas: `BeastTamingSourceSmokeTest` sección "Step 4"; tres pruebas viejas ya no fijan el Rugido
  Primal. Compila sin avisos, 194/194. **Nada se ha jugado, ni en un jugador ni en multijugador.**
  Guardado en git con el sí del dueño ("si hazlo"): `18b206b`, sin push.

### El paso 5 del Beast Tamer: las criaturas de hardmode (2026-12-08)

El dueño: "haz todo el beast tamer ya luego lo pruebo"; un commit por paso sin preguntar, sin
push; la rama y el equipo los decide Claude; la Wyvern de vanilla a la fase 2. Detalle: sección 12
del diseño.

- **Solo el Beast Tamer** doma en hardmode: Unicornio, Pigron y Basilisco (vanilla) y cinco
  criaturas nuevas que aparecen para todos: **Grifo** (Hallow), **Mantícora** (desierto tras un
  mecánico), **Fénix** (Inframundo tras un mecánico; renace una vez), **Hidra** (jungla tras
  Plantera; mini-jefe) y **Dragón estelar** (espacio tras Moon Lord). Cada una suelta su material
  y come solo su **manjar** (olla). Techo de nivel por etapa: 15, 20, 25, 30.
- **Domadas** disparan (púas, llamas, veneno, estrellas), cambian de dibujo en PRIMAL FORM y atacan
  a su manera (SKYFALL, abanicos, anillo, cono); el Fénix renace una vez por llamada.
- Arte nuevo con `tools/gen_mythics.ps1` (5 hojas, 4 disparos, 10 objetos). Textos y CHANGELOG
  (Workshop 7875 de 7900: se juntaron dos líneas y se quitaron otras dos).
- Pruebas: `BeastTamingSourceSmokeTest` sección "Step 5". Compila sin avisos, 194/194, `.tmod`
  armado (852 archivos). **Nada se ha jugado.**

### El paso 6 del Beast Tamer: la rama Beast (2026-12-08)

El diseño lo decidió Claude (el dueño: "Decide tú"); tabla completa en la sección 12 del diseño
(`docs/beast-tamer-taming.md`) y en D-053.

- **19 nodos** en una cadena (costes 1-7, niveles 3-15), como Fusion: cada uno da un bono simple a
  cualquier Invocador (los mismos totales que Fusion) y un giro al Beast Tamer: domar (Gentle Hand,
  Patient Hunter), vida (Thick Hide, Will to Live), curar (Mending Lash), experiencia (Seasoned
  Pack), Ferocidad (Scent of Blood, Lingering Rage, Feast of Prey, Deep Wounds) y la forma (Primal
  Might, Long Hunt, Ironhide Form, Swift Return, Alpha's Call). Cuatro huecos, solo del Beast Tamer.
- **WILD HUNT** (keystone): durante la forma las presas siguen llenando la Ferocidad; si está llena
  al acabar, la forma empieza otra vez sin descanso ("THE HUNT GOES ON!"; la barra dice "hunt N%").
- Retirados con reembolso: los 8 nodos viejos y Apex Alpha. El servidor recibe Gentle Hand y Patient
  Hunter en el paquete del latigazo (no conoce las pasivas).
- Pruebas: nueva `BeastBranchSourceSmokeTest`; cuatro ajustadas. Compila sin avisos, 195/195.
  **Nada se ha jugado.**
