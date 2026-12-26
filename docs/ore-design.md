# Minerales de Eternia — diseño visual

Los seis minerales soul-metal tienen arte propio en los **tres** niveles en que el jugador los
ve. Antes los tres eran préstamos de vanilla, así que Soulstone se veía exactamente igual que
el Cobalto.

| Nivel | Qué es | Dónde | Formato |
|---|---|---|---|
| **Bloque** | La veta en el mundo | `Content/Tiles/Ores/<N>OreTile.png` | **288×270** |
| **Mena** | Lo que cae al picar | `Content/Items/Placeable/<N>Ore.png` | según su forma (24-26 px) |
| **Lingote** | Lo que sale del horno | `Content/Items/Materials/<N>Bar.png` | 36×26 |

---

Los dibuja `node tools/gen_ores.js` (con `--out <carpeta>` para verlos antes). Segunda vuelta: 2026-12-25, D-082.

---

## 1. La regla que lo ordena todo

**Cada mineral comparte paleta con el set de armadura de su mismo nombre**, y **crece a su manera**: se reconoce por la forma antes
que por el color.

| Mineral | Metal | Seña | Cómo crece |
|---|---|---|---|
| **Soulstone** | plata azulada | oro | Cantos redondos y pálidos con hilos de oro entre ellos |
| **Animite** | latón | brillo crema | Cubos de tres tamaños, como la pirita |
| **Revenite** | verde | rojo | Anillos dentro de anillos, como la malaquita, con costuras rojas |
| **Wraithite** | carmesí | rosa | Cintas que ondulan lado a lado, con un nudo claro |
| **Aetherium** | celeste | blanco | Cristales largos inclinados, con cara de luz y cara de sombra |
| **Nullsteel** | violeta casi negro | violeta encendido | Placas planas; algunas grietas brillan |

## 2. El bloque

**288×270 = 16 columnas × 15 filas de celdas de 18 px.** Cada celda es para unos vecinos concretos. Cuáles son está en
`tools/ore-frames.js`, sacado del juego: se ejecutó el `WorldGen.TileFrame` del tModLoader instalado sobre 400 000 entornos al azar
y se apuntaron los vecinos de cada celda que eligió. (La primera versión de este documento decía que ese patrón no era deducible,
porque dos mods lo dibujan distinto. Lo que varía entre mods es el dibujo, no el significado.)

- **Lado que toca su misma mena:** macizo hasta el borde. Un hueco ahí dejaría ver la pared en medio de la veta.
- **Lado abierto** (aire, piedra, otro bloque): línea oscura de un píxel de arte con mordiscos pequeños, esquinas cortadas, luz bajo
  el borde de arriba y sombra sobre el de abajo.
- **Lado de tierra:** uno o dos píxeles de tierra que entran, con borde irregular, en los tonos de la tierra de vanilla.
- **Tres variantes** por caso. Lo que está cerca del borde es igual en las tres, para que el dibujo siga en el bloque de al lado.

## 3. La mena y el lingote

- **Mena:** un trozo de la veta, con la silueta de su formación (canto, cubos sueltos, racimo, anillo, cristales, placa).
- **Lingote:** los seis comparten el molde (cara de arriba, lado en sombra, extremo a la luz y la arista brillante entre ellos) y
  cada uno guarda la seña de su veta: hilos de oro, sello, anillos y costura, dos bandas, facetas, grieta encendida.

## 4. Polvo y mapa

El polvo al picar y el color en el mapa son los del metal. Hasta la 0.11 eran los de la mena de vanilla que se tomó prestada al
principio: Animite soltaba polvo verde.

## 5. Qué lo vigila y qué no está verificado

`tests/OreSpriteSourceSmokeTest.ps1`: tamaños, 2x2, que las seis menas y los seis lingotes se distingan, borde macizo donde la celda
toca su mena o tierra, y contorno oscuro donde no. Falta verlo en el juego.
