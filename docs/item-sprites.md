# Sprites de items — armas, accesorios y consumibles

Antes de esto, **303 items del mod compartían un puñado de iconos placeholder**. En concreto:

- Los 44 accesorios eran uno de cuatro iconos de Alma de clase. Todos los accesorios de
  guerrero **eran** el Alma del Guerrero.
- Los 50 petos y grebas eran ese mismo icono.
- Las 21 armas de energía eran el Alma del Ranger; los 12 guanteletes eran el Guantelete de
  Entrenamiento; los 12 escudos, el Escudo de Entrenamiento.
- Y los 5 iconos de Alma de clase resultaron ser **la imagen «MOD» que trae tModLoader por
  defecto**: nunca fueron arte. Ese era el icono que veía la mitad del mod.

Eso no es un problema estético: en el inventario no se distinguía un item de otro.

---

## 0. 2026-09-12 — regenerados a la escala de Terraria

Todo lo de abajo sigue siendo la regla (forma por clase y nombre, paleta por material, ningún
par igual), pero el conjunto entero se **regeneró a 2×2** con `tools/gen_items.ps1` (los
generadores originales a 1× nunca entraron al repo). Tamaños vanilla medidos en `Item_*.xnb`:
arco de madera 16×32, poción 20×26, lingote 30×24, misil mágico 26×26, pico 32×32. Los iconos
van ahora de 18×18 a 48×24 en textura (9–24 px de arte), no 48×48 a 1×. Las palabras de
material se consultan antes que los sustantivos (un `VoidGrimoire` es vacío, no "grimorio").
`tests/PixelScaleSourceSmokeTest.ps1` exige 2×2 en todo PNG bajo `Content`.

## 1. De dónde sale cada sprite

Nada se elige a mano ítem por ítem. Dos reglas, y las dos leen el propio item:

**La FORMA sale de su clase base y de su nombre.** `ArcherBow` es un arco. `GunnerGun` se
reparte en pistola / subfusil / escopeta / minigun / rifle según lo que diga el nombre.
`SummonerWhip` es un látigo, `SpecializedGrimoire` un tomo, `BeastStaff` un tótem,
`LegionStaff` un estandarte, `DroneKit` un dron.

**La PALETA sale del MATERIAL que nombra.** `MoltenLongbow` es hierro fundido, `MythrilRipper`
es mithril, `PlasmaShotgun` es plasma, `NullsteelRepeater` es acero del vacío. Es la misma
regla que acabaron siguiendo las katanas, y significa que un arma se parece a aquello de lo
que está hecha sin mantener una tabla de 169 filas de colores.

Accesorios y consumibles llevan tablas explícitas porque su identidad no está en un material:
un accesorio es **forma + montura + marca** (16 × 5 × 8 combinaciones para 44 items), y una
poción es una sola botella donde lo que identifica es **el líquido**.

## 2. Cómo se garantiza que no haya dos iguales

Reclamar una *firma* (forma + material + variante) no basta: un giro de 7° de matiz sobre un
acento desaturado redondea al mismo RGB, y dos armas con firmas distintas salían idénticas
byte a byte. Lo que se reclama son **los píxeles renderizados**: se dibuja, se firma la imagen,
y si esa imagen exacta ya existe se gira más el acento y se vuelve a dibujar. El orden de
recorrido es fijo, así que el resultado es el mismo en cada ejecución.

Encima de eso, cada arma recibe **dos pasadas de detalle** (bandas grabadas, una piedra
engastada, tachuelas, una muesca) elegidas por un hash de su nombre y colocadas **relativas a
lo que se haya dibujado**, no en coordenadas fijas, para que caigan sobre el objeto.

## 3. Lo que vigila el test

`tests/ItemSpriteSourceSmokeTest.ps1` comprueba tres cosas sobre las 371 clases de item:

1. **Toda clase resuelve una textura.** Al quitar los placeholders ya no hay red: una clase sin
   PNG al lado y sin `Texture` propio es un **fallo duro de carga**.
2. **No queda arte placeholder.** Ningún arma ni accesorio apunta ya a un Alma de clase.
   (`Promotion` sí lo hace a propósito: reutiliza el arte de otra arma.)
3. **Ningún par de items envía la misma imagen.** No es un fallo de carga, y en cierto modo es
   peor: dos items distintos vuelven a ser indistinguibles, que es justo lo que esto arreglaba.

Los tres se comprobaron rompiéndolos.

## 4. Dónde vive cada cosa

| Carpeta | Items | Forma |
|---|---|---|
| `Weapons/Ranger` | 64 | arco, ballesta, pistola, subfusil, escopeta, rifle, minigun, cañón, railgun, arma de energía |
| `Weapons/Summoner` | 44 | látigo, tomo, tótem, estandarte, dron |
| `Weapons/Magic` | 32 | bastón, cetro, vara, tomo, orbe |
| `Weapons/Fighter` | 13 | guantelete |
| `Weapons/Guardian` | 13 | trece siluetas (18-09-2026): broquel, escudo de calor, cometa, placa dentada, placa con cresta de llamas, disco solar, torre, escudo de calor con umbo, placa alada, eclipse, pavés, cristal hexagonal, disco con gema y cuatro puntas |
| `Weapons/Boss` | 2 | guantelete |
| `Accessories` | 50 | 16 formas × montura × marca |
| `Armor` | 75 | casco, peto, grebas (§ `armor-design.md`) |
| `Consumables` | 14 | frasco, bandeja |
| `Materials` | 11 | núcleo, cristal, chip, batería, chasis, lingote |
| `Souls` | 11 | gema de alma (clase), fuego fatuo (monstruo) |

## 5. Qué no está verificado

Cómo se ve todo esto **en el juego**: sostenido en la mano, girando durante el ataque, y a
escala real en la barra rápida. Ni el compilador ni los tests ven el juego. Y con 303 sprites
generados, es seguro que hay varios que a ojo pedirán una segunda pasada.
