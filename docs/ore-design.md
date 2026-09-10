# Minerales de Eternia — diseño visual

Los seis minerales soul-metal tienen arte propio en los **tres** niveles en que el jugador los
ve. Antes los tres eran préstamos de vanilla, así que Soulstone se veía exactamente igual que
el Cobalto.

| Nivel | Qué es | Dónde | Formato |
|---|---|---|---|
| **Bloque** | La veta en el mundo | `Content/Tiles/Ores/<N>OreTile.png` | **288×270** |
| **Mena** | Lo que cae al picar | `Content/Items/Placeable/<N>Ore.png` | 20×20 |
| **Lingote** | Lo que sale del horno | `Content/Items/Materials/<N>Bar.png` | 20×20 |

---

## 1. La regla que lo ordena todo

**Cada mineral comparte paleta con el set de armadura de su mismo nombre.** La roca que picas se
parece al metal del que está hecha la armadura que vas a llevar. Se usa el mismo motor de rampas
que las armaduras: tres semillas → quince tonos con desplazamiento de matiz.

**La roca es la misma para los seis**, y es deliberadamente desaturada. Lo único que distingue a
dos minerales es siempre el metal que llevan dentro, nunca la piedra que los rodea.

| Mineral | Principal | Acento | Idea |
|---|---|---|---|
| **Soulstone** | `9AA0AA` | `B8A24A` | Residuo de alma en roca común. Gris con vetas de oro |
| **Animite** | `C0902E` | `E8E0C0` | Latón. El primer metal con brillo del mod |
| **Revenite** | `2E6A44` | `C43838` | Mineral verde con costuras rojas |
| **Wraithite** | `7A2030` | `F0A0AC` | Carmesí; el metal que envuelve en vez de proteger |
| **Nullsteel** | `3A2A58` | `B060FF` | Acero del vacío, grieta violeta |
| **Aetherium** | `4A8AC8` | `F0F4FF` | Celeste. Cima del mineral |

## 2. El bloque

**288×270 = 16 columnas × 15 filas de celdas de 18 px**, la rejilla estándar completa de un
bloque sólido, para que exista **todo** fotograma que el motor pueda pedir.

Cada fotograma es un bloque **entero de 16×16**. Las menas reales le muerden unos píxeles a
algunas esquinas según qué vecinos tenga el bloque; ese patrón resultó **no ser una regla
derivable** — se midieron dos menas distintas de Calamity y sólo coinciden en 46 de 60
fotogramas, así que en parte es decisión artística. Adivinar un mapeo y equivocarse abre agujeros
**en medio** de una veta, que es mucho peor que el coste real de no hacerlo: esquinas algo más
cuadradas en el borde de la veta. Nada se dibuja mal.

Dentro del fotograma:

- **La piedra primero**, con una sola fila de sombreado en los bordes y un solo paso de
  contraste. Dos filas a contraste completo dibujaban una **rejilla** sobre toda la veta: se
  podían contar los bloques.
- **Después el metal**: tres o cuatro manchas, cada una con su luz arriba-izquierda, su sombra
  debajo, y una de ellas con el destello que recoge el Espeleólogo.
- **El metal siempre en la mitad clara de su rampa**, la piedra en la oscura. La separación no
  puede depender del matiz, porque dos de los seis son casi neutros.
- Las manchas varían fotograma a fotograma con un generador **determinista**: una veta son
  decenas de bloques y si todos son el mismo sello se nota — pero tiene que ser reproducible, o
  cada regeneración mete 4.000 fotogramas en el diff.

## 3. La mena y el lingote

- **Mena**: tres trozos de tamaños distintos. Cada uno es metal con una media luna de roca abajo
  a la derecha — metal **incrustado** en piedra, no una pepita maciza. Encima, una **veta del
  color de acento** cruzando el trozo.
- **Lingote**: en tres cuartos, con cara superior, cara frontal y un lado en sombra. Un
  rectángulo plano se lee como un ladrillo.

## 4. Dos correcciones que costaron encontrar

1. **La rampa de armadura no sirve tal cual para minerales.** Desatura mucho al aclarar, que es
   lo correcto para un brillo sobre una placa, pero aquí el metal *es* el tema: en la punta de la
   rampa los seis minerales se lavaban hacia el mismo casi-blanco. Revenite y Soulstone acabaron
   a 31 de distancia. La rampa de mineral conserva mucha más saturación arriba.
2. **La primera mena era roca gris con un destello de dos píxeles**, así que las seis parecían el
   mismo guijarro en la barra rápida. Una mena caída tiene que reconocerse **por su color**.

Ambas las cazó `tests/OreSpriteSourceSmokeTest.ps1`, que además comprueba que toda ruta de
textura declarada tiene archivo — una ruta sin archivo hace que **el mod no cargue**.

El test descuenta primero los tonos que aparecen en las seis menas (eso es la roca compartida) y
sólo después compara. Sin ese paso, seis guijarros grises idénticos pasaban el test.

## 5. Qué no está verificado

Cómo se ve una veta real generada en el mundo, con la mezcla con tierra y piedra alrededor. Ni el
compilador ni los tests ven el juego.
