# Prototype 02: el ser completo

Decisión: **D-097** (2026-12-27; reemplaza el aspecto y la pelea de D-057, que siguen abajo como historia). El dueño: "me gustaria que el
prototipo 2 tenga todas las variantes del prototipo 1 de que sea un guerrerro mago invocador y rango [...] contiene todas las souls entonces
me gustaria que cambiaras el diseño y le metieras mas brazos y se vea prestigioso como un ser completo". Hecho y visto en el banco de
pruebas; **sin jugar**.

## 1. Concepto

El 01 toma la forma de UNA clase: la de quien lo despierta. El 02 es ese recipiente reparado y **con las cuatro Almas dentro a la vez**. Un
cuerpo coronado de frente, con **ocho brazos: un par y un arma por Alma**, y un halo con sus cuatro fuegos.

| Par de brazos | Dónde | Lleva | Color |
|---|---|---|---|
| Mago | arriba, detrás | bastón y tomo | azul |
| Tirador | a la altura del hombro | arco y tres flechas | verde |
| Guerrero | bajo las hombreras | dos espadas | brasa |
| Invocador | abajo, delante | látigo de costillas con garra | rosa y púrpura |

Cuatro estandartes a la espalda, uno por Alma. Su núcleo y su oro siguen siendo dorados. **Cambia una regla de D-057:** el púrpura ya entra en
el 02, pero solo en lo del Invocador; el violeta del 01 (núcleo y llamas), no.

## 2. La pelea

- **Fase 1: un Alma a la vez**, con el ataque por el que la conoces: las dos espadas y la caída (Guerrero), los orbes y las runas (Mago), el
  abanico y la lluvia (Tirador), el latigazo y la caza (Invocador).
- **Fase 2 (70 % de vida): dos a la vez.** Acero y estrellas, caza y granizo, corte de luz, espina y runa, alas bajo la lluvia, y el juicio.
- **Fase 3 (35 %): tres**, y **la Concordia**: las cuatro, una encima de otra, hasta un solo golpe en cruz de las dos espadas.
- **Un ataque es un acorde de voces:** cada voz es el ataque de un Alma con su propio reloj y mueve solo su par de brazos. Todo lo suyo lleva
  el color de su Alma, y el fuego del Alma que manda sube a lo alto del halo.
- **Series y descanso (D-079):** al cerrar cada serie las Almas se callan, el halo se apaga, los brazos caen y se acerca a ti con el núcleo al
  aire y sin defensa: 116 / 100 / 96 ticks más 16 al despertar.
- El daño de cada golpe es el de la forma del 01 de la que viene, por la escala del 02 (1,7). Vida, defensa y botín no cambian.

## 3. Entrada, cambio de fase y muerte

- **Entrada (4 s, sin daño):** caen los cuatro fuegos, giran, encienden el halo, y el cuerpo se abre par por par.
- **Cambio de fase:** abre los ocho brazos con las cuatro Almas ardiendo; en la fase 3 se le rompen la armadura y la corona.
- **Muerte:** los cuatro fuegos lo abandonan uno a uno, el cuerpo se llena de luz y se rompe.

## 4. Cómo está hecho

- **Dibujo:** `node tools/gen_prototype02.js` (piezas en `tools/prototype/whole.js`, cabeza en `icons.js`). Hojas `Prototype02Parts` (41 piezas,
  más su brillo y las de la fase 3) y `Prototype02` (el cuerpo en reposo, 4 cuadros de 560x648: Códice y muerte). `gen_bosses.ps1` ya no lo dibuja.
- **Código:** `PrototypeWholeRig` (esqueleto), `PrototypeWholeForm` (pelea), `PrototypeRope` (telas y látigo), `PrototypeBody` (lo común con el 01).
- **Se le pega** en 280x480, de la corona a las espinillas y hasta los codos; hace daño al tocarlo solo en 92x112 alrededor del núcleo (D-058).
- **Botín** (`gen_bossloot.ps1`): bolsa, máscara, trofeo y reliquia con su cara nueva y las cuatro gemas.
- **Lo vigila** `PrototypeWholeSourceSmokeTest`. **Verlo sin el juego:** el banco de jefes (fuera del repo).

---

# Historia: The Vessel Repaired (D-057, 2026-12-11 a 2026-12-27)

Decisión: **D-057** (2026-12-11). Lo pidió el dueño: "rediseña el 02 reparado y que se vea más
majestuoso". Es el mismo cuerpo del Prototype 01 (`docs/prototype01-design.md`, D-056), ya
**reconstruido y coronado**. Lo dibuja `tools/gen_bosses.ps1` (función `Draw02`); el PNG nunca se
retoca a mano.

## 1. Concepto

El 01 es el recipiente que falló: roto, encadenado, con el alma del Eterno escapándose en llamas
violetas. El 02 es ese mismo recipiente **después de repararlo**: cada grieta cerrada con oro,
las cadenas convertidas en alas y la energía sellada y dorada. Ya no es un prisionero: está de
pie, como un rey o un guardián, con una espada y un orbe de luz.

## 2. Qué cambia respecto al 01 (pieza por pieza)

| Pieza del 01 | En el 02 |
|---|---|
| Grietas en el hueso | Las mismas grietas, **rellenas de oro** |
| Corona rota | **Corona de oro** de cinco puntas con una gema, bajo un **halo entero** con 12 rayos que giran |
| Ojo: estrella violeta | Ojo: estrella **dorada** |
| Núcleo violeta al aire | Núcleo **sellado** en una roseta de oro con cuatro garras, y una **cadena de oro** colgada debajo, como un collar de orden |
| Cuatro cadenas en X hasta estrellas | **Alas**: cuatro hojas por lado, de acero oscuro, con lomo y punta de oro; se mueven un poco en cada frame |
| Grilletes | **Brazaletes de oro**; del brazo alzado cuelgan un par de eslabones |
| Cadenas en la cadera y las espinillas | Un cinturón de cadena de oro y **bandas de oro** en las espinillas |
| Tela violeta rota | **Capa carmesí** con borde de oro, y un **tabardo** limpio con la estrella |
| Brazos colgando, garras | Un brazo **alzado con un orbe de luz** (dispara plasma); el otro sujeta una **espada grande** con la punta hacia abajo |
| Llamas violetas | **Polvo de oro** que cae despacio de las alas, del halo y del orbe |
| Rodillas y pies de hueso | **Rodilleras y puntas de los pies de oro** |

## 3. Paleta

- Marfil (el hueso pulido): `CBC1B0`.
- Acero oscuro real (la armadura): `28223E`. Alas: `3A3556`. Hoja de la espada: `8C8FA6`.
- Oro de las piezas: `C39433`. Líneas de oro: `EBC152`.
- Capa y tabardo carmesí: `7A1F2F` (luz `A0343F`, pliegues `4A101C`).
- Energía dorada (lo que brilla): `FFF7DC`, `FFE27E`, `FFC640`, `C8892C`; halo `E9B23E` y rayos
  `FFD86A`.
- Sombra: `15111E`. Contorno: `120E14`.

**Nunca violeta en el 02**: el violeta es del 01. El cuerpo sigue siendo una masa oscura con
luces (la prueba pide brillo medio menor de 90 y pico mayor de 180).

## 4. Tamaño y colocación

- Hoja: 4 frames de 400x400 px (lienzo de arte 200, escala 1,15). Es más grande que el 01.
- El núcleo está alto en el pecho: el dibujo sube 32 píxeles de arte y el código lo sabe por
  `Prototype02.CoreLift = 64`. Así el resplandor del núcleo, los puntos débiles y las explosiones
  caen sobre la roseta.
- `ArtScale = 1.15`: las chispas de oro (`EmberSpot`) salen de las puntas de las alas, del halo y
  del orbe, y cambian de lado cuando el jefe se da la vuelta.

## 5. Animación de reposo (4 frames) [hecho]

- Todo el cuerpo sube y baja un píxel.
- Las alas se abren y cierran un poco, cada hoja a su ritmo.
- Los rayos del halo giran.
- La capa y el tabardo se mecen.
- El orbe flota sobre la palma.
- Las luces laten (las gemas alternan).
- El polvo de oro cae.

## 6. Efectos en el juego [hecho, con el código común de los Prototipos]

Hoja de brillo (`Prototype02_Glow.png`) con resplandor, estelas al moverse, núcleo dorado
(`CoreColor` 255,205,95), polvo de oro y, al romperse, el oro se apaga hacia bronce
(`TintBroken` 190,140,110). Golpes y muerte usan el polvo de oro y hueso de siempre.

### Sus ataques (2026-12-11) [hecho, sin jugar]

- **Todo es dorado**: el plasma, la onda del núcleo, sus luces y su polvo
  (`PrototypeShotColors`).
- **Tajo de espada dorado** al embestir (`PrototypeEnergySlash`, antes azul hielo).
- **Hojas de sus alas** en vez de drones: hojas de acero con punta de oro que giran un momento y
  luego te persiguen (la clase sigue llamándose `PrototypeDrone`; conducta en `PrototypeSeeker`).
- No tiene el latigazo de cadena: el 02 ya no está encadenado.

### Fase 3: EL ORO SE AGRIETA (2026-12-11) [hecho, sin jugar]

Bajo el 35 % de vida se dibuja con su hoja `Prototype02_Phase3.png` (y su `_Glow`):

- las reparaciones de oro se abren de nuevo y dejan salir luz casi blanca, y hay grietas nuevas
  en el pecho, las hombreras, las piernas y el casco;
- el halo se rompe por arriba a la izquierda, dos trozos flotan sueltos y pierde la mitad de sus
  rayos;
- a la corona se le parte una punta;
- a la roseta del núcleo le faltan dos garras;
- le falta una hoja en cada ala (las ha ido lanzando);
- la capa tiene el borde rasgado y dos desgarros;
- el orbe se descontrola: es más grande y lo rodean dos anillos.

Al empezar la fase 3, del halo saltan esquirlas y polvo de oro con un anillo de luz, del pecho
salen chispas y suena un cristal al romperse (`Prototype02.BreakApart`).

### Su muerte: LA LUZ LO DESBORDA (2026-12-11) [hecho, sin jugar]

El 01 se quema; el 02, en cambio, **se llena de luz hasta romperse**. El golpe mortal lo deja
con 1 de vida, sin atacar ni hacer daño, durante 140 ticks (unos 2,3 segundos):

1. Sube despacio y de su núcleo salen **rayos de luz dorada**, uno a uno: de 3 a 12, cada vez
   más largos, girando despacio. Sus grietas arden más y le saltan chispas.
2. Un **carillón** suena cada medio segundo, cada vez más agudo.
3. A los 70 ticks **se le cae el halo**, con esquirlas y un cristal que suena.
4. Su cuerpo **se llena de oro**: sus colores se apagan bajo una silueta dorada que acaba blanca.
   La luz se recoge hacia el núcleo.
5. **Se hace añicos:** el destello de siempre más 70 esquirlas de marfil, oro, carmesí y acero
   que salen volando y caen, y polvo de oro.

La silueta se crea en el momento a partir de su propio dibujo y se libera al estallar
(`Prototype02.Silhouette`). Sin ella, la luz sumada sobre la capa carmesí la volvía rosa.

## 7. Comprobado

- `tools\sprite_check.ps1`: 46 colores, contraste 0,74, contorno oscuro 89 %, luz +0,17. Los
  13 "sueltos" son el polvo de oro (partículas, como las chispas del 01).
- `BossSpriteSourceSmokeTest`, las 200 pruebas y la compilación pasan.
- **Sin probar dentro del juego.**

## Pendiente de decidir (dueño)

- ~~La caja de golpe cubre solo el torso.~~ **HECHO (2026-12-11, D-058):**
  - se le puede pegar en 150x350, de la corona al borde de la capa;
  - las hojas de las alas y el orbe quedan fuera;
  - hace daño al tocarlo solo en 92x112 alrededor del núcleo, como antes.
- ~~El botín de jefe.~~ **HECHO (2026-12-11, D-059):** bolsa del tesoro (saco carmesí atado con
  un cordón de oro), máscara (su cráneo bajo la corona), trofeo (su cabeza con el halo en una
  placa de madera) y reliquia (su cabeza y su halo en oro). Dibujos de `tools/gen_bossloot.ps1`.
- Idea que sigue abierta para los dos: cadenas o alas que reaccionen a los ataques.
- **Idea del dueño para después (2026-12-18), sin empezar:** el 02 tendrá **las cuatro clases a
  la vez**, con **un par de brazos por clase**: un par con espadas, otro con un tomo y un bastón,
  otro con un arco y otro con el látigo. Palabras del dueño: "que tuviera las 4 y tenga un par de
  brazos para cada clase ... pero eso ya después". Va DESPUÉS del 01 de cuatro formas (el 01 se
  vuelve la clase de quien lo invoca; el 02 las tiene todas). Hasta entonces, el 02 no se toca.
