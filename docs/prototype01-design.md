# Prototype 01: The Failed Vessel

Diseño definitivo del primer jefe de Eternia. Se hizo a partir del documento de diseño del
dueño y de su **imagen de referencia** (los dos del 2026-12-11). El dueño, al ver una primera
versión: "pero quiero que se parezca a la de la foto". Manda la foto. Decisión: D-056.

- **Desde el 2026-12-25 manda D-079:** el cuerpo es un esqueleto de piezas y la pelea tiene series y
  descansos. Lo actual está en `prototype01-forms.md`, sección 8. De este documento siguen vigentes el
  concepto, los materiales, el núcleo, el daño y la muerte; las medidas, las cuatro cadenas en X, los
  sellos y los ataques de la sección 9 son historia.
- Arte: `node tools/gen_prototype.js` (antes `tools/gen_bosses.ps1`, función `Draw01`).
- Código: `Content/NPCs/Bosses/Prototype01.cs`, `PrototypeBoss.cs`, `PrototypeRig.cs` y `PrototypeChainedForm.cs`.

**Lo que nunca se quita:** las cadenas, el cráneo roto y el núcleo violeta.

Marcas: **[hecho]** ya está en el sprite o en el código; **[propuesta]** falta el sí del dueño.

---

## 1. Concepto

Un recipiente artificial construido para contener **el alma del Eterno**. No la soportó: el
cuerpo se fracturó, el núcleo quedó inestable y hubo que encadenarlo. No es un esqueleto ni un
caballero oscuro: es un **prisionero alto y roto**, colgado de cuatro cadenas, al que se le escapa
fuego violeta por todas las grietas.

Tiene que transmitir **terror y tristeza** sin decir nada: da miedo por su tamaño y por su único
ojo, y da pena por las cadenas y por los brazos que le cuelgan.

## 2. Anatomía

| Parte | Cómo es |
|---|---|
| Cabeza | Un **casco alto de hueso** que envuelve una **cara negra, sin rasgos**. Arriba, la corona está **rota desde dentro** y por ahí sale fuego violeta. A los lados tiene **dos cuernos** echados hacia arriba y hacia fuera, y grietas. |
| Ojo | Uno solo: una **estrella violeta de cuatro puntas** en mitad de la cara. Parpadea. |
| Cuello | Fino y oscuro. Por él sube una grieta de luz desde el núcleo. |
| Hombros | Dos hombreras de hueso **dentadas**, con púas hacia arriba, hacia fuera y hacia abajo. |
| Pecho | Armadura negra bajo **esquirlas grandes de hueso** (pectorales y costillas). Está abierta en el centro sobre el núcleo. |
| Vientre | Placas de hueso en punta, **apiladas** como vértebras. |
| Caderas | Placas de hueso con púa a los lados y **dos vueltas de cadena** encima. |
| Brazos | **Largos**, de armadura negra con esquirlas de hueso y una **púa en cada codo**. |
| Manos | Palma de hueso con **cuatro dedos largos** que se abren y curvan las garras hacia dentro, más un pulgar. |
| Tela | Violeta y **rota**: un faldón por delante, tiras a los lados de las piernas y tiras detrás de los brazos. |
| Piernas | **Largas y abiertas**. Muslos con placa, rodillas con **púa hacia fuera**, espinillas con dos esquirlas cada una, **cadena enrollada** en cada espinilla y **pies en punta**. |
| Fuego | **Llamas violetas** pequeñas que brotan de todo el cuerpo (21 sitios) y chispas que suben. |

## 3. Vistas

- **Frente [hecho]:** el sprite del juego (`Prototype01.png`, 4 frames).
- **Lado:** Terraria no usa vista lateral en los jefes. El sprite **se voltea** para mirar al
  jugador, igual que en vanilla.
- **Si algún día hace falta un perfil**, sería así:
  - el casco se ve como una cuña alta con un cuerno hacia atrás;
  - las hombreras sobresalen por delante y por detrás;
  - las cadenas salen hacia la cámara y hacia el fondo;
  - la tela cuelga por detrás de las piernas.

## 4. Proporciones y silueta

- Alto y delgado: unas **8 cabezas**, con brazos que pasan de la cadera y piernas que son casi
  la mitad del cuerpo.
- La silueta es una **X**: el cuerpo vertical y cuatro cadenas hacia las cuatro esquinas. Ningún
  otro jefe del mod tiene esa forma.
- **Tamaño en el juego:**
  - frame de 344x344 px;
  - lo dibujado ocupa 328x314 px con las cadenas, unas 7 veces la altura del jugador;
  - el núcleo está alto en el pecho, así que el dibujo se sube 64 px para centrar el cuerpo
    (`CoreLift`), y el núcleo cae donde el código lo espera.

## 5. Materiales y paleta

Los 8 colores del dueño, más el contorno (`#120E1A`):

| Uso | Color | Dónde |
|---|---|---|
| Sombras profundas | `#171321` | cara, hueco del pecho, grietas |
| Armadura oscura | `#302442` | cuerpo, brazos y piernas debajo del hueso |
| Metal gastado | `#665477` | grilletes |
| Hueso agrietado | `#A99AB8` | casco, hombreras, esquirlas, manos |
| Energía | `#9B43EF` | llamas, grietas, banda de los grilletes, sellos de las cadenas |
| Núcleo brillante | `#D77BFF` | la estrella del pecho, el ojo |
| Corrupción | `#4D174F` | los pliegues de la tela |
| Luces | `#E8D9F4` | el centro del núcleo y del ojo |

- **Cadenas:** un metal gris violáceo (`#665A7E`), un poco más claro que el metal de los
  grilletes, para que se vean también en cuevas.
- **Tela:** es violeta (`#4A2270`), como en la foto, con los pliegues en el color de corrupción.
- Medido: contraste 0,69, y la luz viene de arriba a la izquierda (+0,23).

## 6. Cadenas y grilletes

- **Grilletes [hecho]:** un cilindro grueso de metal en cada muñeca, con dos ranuras oscuras y
  una **banda violeta encendida** en medio, que late.
- **Cuatro cadenas [hecho]:** de cada grillete salen **dos**: una sube hacia fuera y la otra
  baja hacia fuera. Llegan casi al borde del dibujo.
  - Los eslabones son **óvalos de verdad**, con el hueco calado, y alternan con eslabones de
    canto.
  - Cuelgan con peso y se mecen.
- **Sellos [hecho]:** en la foto las cadenas se salen del cuadro. En el juego el cuadro no se
  ve, así que cada cadena acaba en una **estrella de contención** violeta que titila. Esa es la
  estructura que las sujeta.
  - Están pintadas planas y no van en la capa que brilla, para que no dejen rastro en la estela.
- **Cadena enrollada [hecho]:** dos vueltas en la cadera y una en cada espinilla.
- **[propuesta] Cadenas que reaccionan:** dibujar las cuatro cadenas grandes en el código, como
  cuerdas con peso. Así se tensarían al embestir, se arrastrarían detrás y vibrarían con los
  golpes. Es el cambio que más vida le daría.

## 7. Núcleo

- **[hecho]** Una **estrella violeta** de cuatro puntas, con el centro casi blanco, dentro de un
  hueco oscuro en lo alto del pecho. Es un contenedor de alma, no un corazón.
- **Grietas de luz** salen de él: una sube por el cuello hasta la cabeza (la estrella del pecho
  y la del ojo quedan unidas a la vista) y otras dos van hacia los lados.
- El código le pone encima su resplandor (`DrawCore`), una luz real y un pulso, y todo crece
  con el daño.
- Es el **punto débil** de la pelea, así que es lo más brillante del cuerpo.

## 8. Animaciones de reposo [hecho]

4 frames en bucle (en la fase 3 van más rápido):

- la cabeza **se ladea** un poco;
- las manos y los grilletes cuelgan **un tiempo después** que el cuerpo;
- las cadenas **se comban** y la tela **se mece**;
- las 21 llamas **parpadean y se inclinan**, cada una a su ritmo;
- las chispas **suben**;
- el ojo y los sellos **titilan**;
- las grietas y las bandas de los grilletes **laten**, alternadas;
- todo el cuerpo **sube y baja**.

## 9. Animaciones de combate

- **[hecho]** El núcleo late con un destello alrededor, y su luz sube con el daño.
- **[hecho]** Al embestir deja **estela**: copias del cuerpo cada dos pasos, más la luz de sus
  llamas y grietas.
- **[hecho]** Del cuerpo suben **chispas violetas** desde los mismos sitios donde el sprite
  tiene llamas (`FlameSpots` en `Prototype01.cs`); al girarse, giran con él. Del pecho salen
  motas.
- **[hecho]** Al cambiar de fase hay destello, anillo, chispas y motas desde el núcleo, temblor
  y onda.
- **[propuesta]** Las cadenas que reaccionan (punto 6).

### Sus ataques (2026-12-11) [hecho, sin jugar]

Antes compartía los ataques del 02, que eran de una máquina: espada, drones y todo en azul. Ahora
encajan con el dibujo:

- **Todo es violeta**: el plasma, la onda del núcleo, sus luces y su polvo
  (`PrototypeShotColors`, el color viaja en el `ai[2]` del disparo).
- **Zarpazo** en vez de tajo de espada: al embestir deja tres marcas de garra violetas
  (`PrototypeClawSlash`).
- **Fuego del alma** en vez de drones: llamas violetas que se quedan quietas un momento y luego
  te persiguen (`PrototypeSoulWisp`, misma conducta que antes, `PrototypeSeeker`).
- **Latigazo de cadena** (nuevo, `PrototypeChainLash`): se aparta unos 300 px y lanza sus
  cadenas desde el grillete del lado que mira, en línea recta, hasta unos 39 bloques. Primero
  parpadea una **línea de aviso** (algo más de medio segundo, no hace daño); luego la cadena sale,
  se queda un momento y solo entonces golpea; al recogerse ya no hace daño. Lanza una cadena en la
  fase 1, dos en la fase 2 y tres en la fase 3, en abanico. Ocupa en la fase 1 el hueco de la
  segunda ráfaga, así que sigue siendo un ataque a distancia (el dueño pidió que no se acercara
  tanto).

## 10. Daño y muerte

- **[hecho] Cada golpe:** chispas violetas y esquirlas de hueso y hierro.
- **[hecho] Al romperse:** el cuerpo se oscurece hacia un violeta amoratado, y el núcleo brilla
  y suelta energía cada vez más.
- **[hecho, sin jugar] Fase 3, DESENCADENADO (2026-12-11):** bajo el 35 % de vida se dibuja con
  su hoja `Prototype01_Phase3.png` (y su `_Glow`):
  - las cuatro cadenas se han **roto**: ya no hay estrellas de anclaje y de cada grillete cuelgan
    dos trozos (uno hacia arriba y otro hacia abajo) que se balancean, con la punta rota
    encendida;
  - se sueltan también las cadenas de las espinillas y una vuelta de la cadera;
  - hay grietas nuevas encendidas en el pecho, las hombreras, las piernas y el casco;
  - el fuego es un 30 % más alto, el ojo crece y la cabeza deja de colgar.

  Al empezar la fase 3, de cada grillete salen eslabones y chispas violetas con un anillo de luz,
  y suena el hierro al romperse (`Prototype01.BreakApart`).
- **[hecho, sin jugar] Muerte: EL ALMA SALE QUEMÁNDOLO (2026-12-11).** El golpe mortal no lo
  mata en el acto: se queda con 1 de vida, sin moverse ni hacer daño, durante 150 ticks
  (2,5 segundos):
  1. **Convulsiona** (ticks 0-40): tiembla, se oscurece, sus luces tartamudean y le salen
     chorros de fuego violeta. Ruge (Roar grave).
  2. **Se le caen las cadenas** (tick 28): eslabones y polvo de hierro de los grilletes y el
     sonido del cerrojo.
  3. **Arde de los pies a la cabeza** (ticks 40-128): un borde de fuego ondulado sube por el
     cuerpo y lo borra. El borde brilla y suelta brasas y ceniza.
  4. **Solo queda el núcleo** (ticks 128-150): parpadea cada vez más rápido mientras su luz se
     recoge hacia él.
  5. **Estalla:** el destello y los anillos de siempre, más una columna de luz violeta que sube
     (el alma libre) y ceniza que cae.

  La muerte real (botín, Códice, mensaje de jefe vencido) llega al final, desde el servidor
  (`PrototypeBoss.CheckDead` y `DoDeath`; el borde: `Prototype01.CutRow`).

## 11. Recomendaciones para sprites de Terraria

- **Escala 2x2** (D-028). No se retoca el PNG: se cambia `tools/prototype/<forma>.js` y se regenera.
- **Sin suavizado:** colores planos, contorno de 1 píxel y la luz de arriba a la izquierda.
- **Grosor mínimo:** una pieza de 1 o 2 píxeles queda toda del color del contorno.
  - Las garras, las llamas y la energía van sin contorno.
  - Las placas tienen al menos 4 píxeles de ancho.
- **Eslabones:** el hueco se cala (se deja transparente), no se pinta. Si se pinta, las cadenas
  parecen palos o escaleras.
- **Lo que brilla va en `Prototype01_Glow.png`** y se dibuja aditivo. Lo que no debe dejar
  rastro (los sellos) no va ahí.
- **Frames:** 4, cambiados con tablas cortas, para que el contorno no parpadee.
- **Que se lea a lo lejos:** casco claro con la estrella, estrella del pecho y cadenas en X.
- **Revisar** con `tools\sprite_check.ps1` y `tests\BossSpriteSourceSmokeTest.ps1`. Los píxeles
  sueltos que marca son chispas.
- **Trampa de PowerShell:** `$Y` y `$y` son la misma variable. Un bucle que usó las dos dejó el
  generador colgado (2026-12-11).

## Pendiente de decidir (dueño)

1. **El Prototype 02.** Sigue siendo la urna de D-055 y también es violeta. Recomendación:
   rediseñarlo como este mismo cuerpo **reconstruido y sellado**:
   - las grietas reparadas con oro;
   - las cadenas convertidas en armadura;
   - otra energía (por ejemplo, dorada).
2. ~~**La zona de golpe.**~~ **HECHO (2026-12-11, D-058):**
   - se le puede pegar en 120x300, de la cabeza a los pies;
   - hace daño al tocarlo solo en la caja de siempre, 92x112 alrededor del núcleo.
3. **Las propuestas** de los puntos 6, 9 y 10.
4. ~~**El botín de jefe.**~~ **HECHO (2026-12-11, D-059):** bolsa del tesoro (saco violeta atado
   con su cadena), máscara (su cráneo con la corona rota), trofeo (su cabeza en una placa de
   madera) y reliquia (su cabeza en oro). Dibujos de `tools/gen_bossloot.ps1`.
