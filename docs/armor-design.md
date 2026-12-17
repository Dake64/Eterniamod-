# Armaduras de Eternia — diseño visual

Referencia para construir los archivos de armadura. Los PNG de `docs/armor-reference/` son un
**espejo de los iconos que se envían** (75 piezas: `<Set>_Head.png`, `_Body.png`, `_Legs.png`),
regenerado por `tools/gen_armor.ps1` en cada corrida.

---

## 0.0. (2026-09-11) La escala de píxel, y por qué todo lo anterior estaba al doble

Decodificando las texturas del propio juego (`Content/Images/*.xnb`, con `tools/xnbdump`):
**todo** sprite vanilla es 100 % bloques uniformes de 2×2 — las hojas del jugador, los cascos,
los items, los proyectiles, hasta los bloques de tierra. Un píxel de arte de Terraria son
2×2 píxeles de textura. Los §0.5 y §0.6 de abajo midieron una copia de Calamity y concluyeron
que "la copia estaba codificada a 2×2"; no lo estaba: así se dibuja el juego. Todo el arte de
las secciones siguientes se dibujó a 1×, el doble de densidad, y sobre el personaje se veía
como un sombrero de alta resolución sobre un muñeco de baja.

Además, la hoja `_Head` de cada casco era el **icono de 40×40 pegado en cada fotograma**:
el doble de tamaño que la cabeza, y sin peto ni piernas propios (pedían ranuras vanilla).

### Lo que hay ahora

- **Un píxel de arte = 2×2 de textura.** Todo se autora en una rejilla de 20×28 por
  fotograma y se escribe a 2×. Los tests exigen pureza 2×2 en cada hoja e icono.
- **Las poses son del juego.** Las máscaras de cobertura (siluetas) salen de las hojas del
  propio jugador (`Player_0_0/3/7/9/10`) y del set de cobre, decodificadas a `%TEMP%` desde
  la instalación de Terraria por `tools/vanilla-masks.ps1`. Los XNB de Re-Logic no entran al
  repo. Lo pintado encima y lo que sobresale (crestas, cuernos, alas, capas) es nuestro.
- **Cada set tiene `_Head` (40×1120), `_Body` (360×224 compuesto: torso, hombrera, 28
  celdas de brazo) y `_Legs` (40×1120)**; cuatro sets llevan `_Back` (capa). Ya no se pide
  ninguna ranura vanilla; `EterniaArmor` oculta la piel que las hojas reemplazan y engancha
  la capa si existe.
- **Los iconos son la pieza tal como se lleva**, recortados del fotograma 0 (así son los de
  vanilla). Medidos 60 iconos de armadura vanilla: 4–20 tonos (mediana 9), 1–5 familias de
  matiz (mediana 2), saturación mediana 60 %. Los nuestros: mediana 7 tonos, 3 familias.
  El test de calidad se calibra con esos números, no con Calamity.

### Familias (la silueta es la identidad; la paleta sigue siendo la de §4)

| Pieza | Familias |
| --- | --- |
| Casco | `greathelm` (crest / tall / fin / rivets / plume / cross), `crownhelm`, `wingedhelm`, `demonhorn`, `coif`, `deephood` (peak / wide / tail / tatty / crownpeak / feather / lens), `diadem` (band), `flamecrest`, `optic` (antenna / visor), `brimhat`, `beastskull` (horn / tusks), `ritualmask` |
| Peto | `pauldronplate`, `bracedplate`, `chitin`, `corearmor`, `chainmail`, `aegis`, `robeflow`, `mantle`, `tatters`, `cape` (+`_Back`), `rig`, `duster` |
| Piernas | `tassets`, `spurred`, `wraps`, `techgreaves`, `robehem` |

Dos sets no pueden compartir silueta de casco **y** de peto a la vez (test). Los siete
`deephood` se distinguen por el corte de la tela, no por el color.

**Regenerar:** `powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_armor.ps1`
(necesita el juego en disco). Cambiar una paleta o una familia es editar la tabla del
generador y correrlo.

---

## 0. Lo que hace falta saber antes de empezar

Una armadura de Terraria son **dos** conjuntos de sprites, no uno:

| | Qué es | Formato |
|---|---|---|
| **Icono de inventario** | Lo que se ve en la mochila y el crafteo | ~32×32, uno por pieza |
| **Textura equipada** | Lo que se dibuja **sobre el jugador** | Hoja **40×1120 = 20 fotogramas** |

Por set completo: 3 iconos + hojas de `_Head`, `_Body`, **`_Arms`** y `_Legs` → unos **80 fotogramas
de animación**. Por los 29 sets, ~2.400 fotogramas.

Estado actual del mod:

| | Icono propio | Hoja equipada propia | Slot |
|---|---|---|---|
| **Cascos** (25) | Sí, en `Content/Items/Armor/` | Sí, `_Head.png` 40×1120 | `EquipLoader.GetEquipSlot` |
| **Petos** (25) | Referencia en `docs/armor-reference/` | No | Sigue prestado de vanilla |
| **Piernas** (25) | Referencia en `docs/armor-reference/` | No | Sigue prestado de vanilla |

Los 75 sprites de `docs/armor-reference/` son la referencia de diseño; los cascos ya están
además dentro del juego. Lo que falta para petos y piernas está en §5.

---

## 0.5. El estudio: qué mide un sprite de armadura de verdad

La primera versión se veía «hecha por un niño» y no bastaba con retocarla a ojo. Se midieron
**189 iconos de armadura de Calamity** píxel a píxel y se compararon con los de aquí:

| | Calamity | Eternia v1 (5 colores planos) | Eternia actual |
|---|---|---|---|
| Tonos por sprite | **10** (máx 28) | 6 (máx 7) | **12** (mín 10, máx 14) |
| Familias de matiz | **5** | 2 | **4** |
| Saturación media | 44 % (p90 58, máx 81) | 53 % | 48 % |
| Cambios de color por 100 px | 29 | 26 | 28 |

La densidad de detalle ya era correcta. Lo que faltaba era **información tonal**: con cinco
colores planos cada placa es un bloque macizo, y eso es exactamente lo que se lee como dibujo
infantil. Tres conclusiones accionables:

1. **Rampas, no colores.** Tres semillas por set generan 15 tonos: principal (6 pasos),
   secundario (4), acento (3), contorno + hueco (2).
2. **Desplazamiento de matiz.** Las sombras tiran hacia el frío (265°) y los brillos hacia el
   cálido (48°). Es la técnica estándar de pixel art y además es lo que produce las 5 familias
   de matiz que se miden en Calamity partiendo de un diseño de dos colores.
3. **El secundario tiene que ser otro MATERIAL.** En v1 el «secundario» era el principal
   oscurecido — mismo matiz — así que no contaba como familia. Ahora cada set lleva cuero,
   hueso, latón o lino de verdad junto al metal.

Y una corrección importante sobre la referencia: **la copia del repositorio de Calamity que hay
en este equipo está guardada en bloques de 2×2** (188 de 189 iconos, 96 de 97 hojas equipadas,
y también los tiles, que en Terraria no pueden serlo). Es decir, el empaquetado perdió la mitad
de la resolución. Sirve para siluetas, proporciones y paletas; **no** para juzgar densidad de
detalle fina. Esto también explica de dónde salía la idea previa de que Murasama estaba dibujada
a 2×: era el empaquetado, no el arte.

> Calamity se usó **sólo para medir**. No se copió ni un sprite, silueta, patrón, casco,
> hombrera, cristal ni color característico suyo.

### 0.6. Segunda ronda: por qué parecían robots

Con los tonos ya corregidos, el veredicto siguiente fue *«parecen robots, no armaduras»*. Tenía
razón, y las causas eran tres cosas concretas, no una sensación:

| Señal de robot | Por qué pasaba | Corrección |
|---|---|---|
| Un **cono pálido** encima de cada casco | La cimera estaba pintada en el material *acento*, así que salía más clara que el yelmo. Y estaba dibujada **como si se viera de lado** en un casco de frente | De frente una cimera es una **aleta estrecha** de 3–4 px, del mismo metal que el yelmo |
| **Visor con LEDs** | Banda de ceja clara a todo lo ancho + dos puntos que brillan | Los ojos son **huecos oscuros**. Sólo brillan tres cascos y cada uno tiene motivo: la capucha del espectro, el visor sellado y la máscara ritual |
| **Piernas de mecha** | Dos tubos rectos con un bloque rectangular en la rodilla | Faldar que se abre, muslo que estrecha, **rodillera redonda** que sobresale, espinilla que afina y **escarpe con punta** |

Y dos señales de armadura que faltaban por completo:

- **Acanaladuras**: surcos que salen del cuello y se abren por el peto. Es la señal más clara de
  «esto es una coraza y no un panel». Van en el material `f` — el mismo metal en su tono más
  oscuro — para que un surco se lea como surco y no como una franja de otra sustancia.
- **La capa de acolchado**: una armadura nunca es placa desnuda. Asoma tela o malla en el cuello,
  bajo los brazos y bajo el faldón.

También se corrigió la proporción del casco: el yelmo es **casi todo cráneo** con una abertura
pequeña. Cuando la cara ocupaba casi tanto como la bóveda y estaba igual de iluminada, el
conjunto se leía como una carátula con ranuras. Ahora la bóveda ocupa doce filas y la cara seis,
y la cara va **hundida** detrás de la ceja.

---

## 1. Reglas de la familia

Lo que comparten TODAS las armaduras de Eternia:

- **32×32**, pixel art 1×, bordes duros, **sin** anti-aliasing ni degradados suaves.
- **Quince tonos por set**, derivados de tres semillas (principal · secundario · acento) más
  contorno y hueco. Nunca pintados a mano uno a uno: se generan por rampa, así la progresión
  tonal es coherente en las 75 piezas.
- **Anatomía antes que adorno.** Cada pieza se construye sobre un esqueleto y sólo después se
  decora:
  - casco → bóveda (12 filas) · **ceja que sobresale** · huecos de ojos oscuros · cara
    **hundida** (6 filas) · mentón · gola de malla
  - peto → hombros (lo más ancho) · abertura de cuello en tela · hombreras de lamas ·
    coraza que estrecha hasta la cintura · lamas abdominales · cinturón · faldón de acolchado
  - piernas → faldar · muslo · **rodillera redonda** · espinilla · escarpe con punta
- **Nada brilla salvo con motivo.** Un punto de luz en cada casco convierte la línea entera en
  un escuadrón de androides. Brillan tres, y cada uno lo justifica.
- **La forma manda sobre la región.** Cada placa se ilumina por su borde superior y se oscurece
  por debajo; lo que tenga algo encima recibe su sombra. Es la diferencia entre «una región
  rellena de un color» y «una placa con volumen».
- **La silueta identifica, la paleta ambienta.** A 32 px el color se pierde antes que la forma,
  así que ningún set repite la silueta completa, y dentro de una clase no se repite tampoco la
  pareja casco + peto.
- **Contorno oscuro de 1 px** propio del set (no negro puro: una versión muy oscura del principal).
- Más alto que ancho. Un peto más ancho que alto se lee como un banco, no como una coraza.

Todo esto lo vigila `tests/ArmorSpriteQualitySourceSmokeTest.ps1`, que mide los 75 sprites y
falla si alguno baja de 10 tonos, si la mediana de familias de matiz cae por debajo de 4, o si
la saturación de alguno se dispara. También comprueba que ningún set repita silueta de casco
**y** de peto.

## 2. Lenguaje por clase

Los nombres son los tipos reales que dibuja el generador, no etiquetas sueltas.

| Clase | Casco | Torso | Piernas | Lectura |
|---|---|---|---|---|
| **Guerrero** | `greathelm`, `demonhorn`, `wingedhelm` | `bracedplate`, `pauldronplate`, `chainmail`, `chitin`, `corearmor`, `aegis` | `tassets`, `spurred` | Macizo, hombreras de lamas, ranura de visión estrecha |
| **Mago** | `deephood`, `diadem` | `robeflow`, `mantle`, `tatters`, `cape` | `robehem` | Tela que cae, silueta ensanchada abajo |
| **Ranger** | `optic`, `deephood` | `rig`, `duster`, `corearmor` | `wraps`, `spurred`, `techgreaves` | Ligero, correas, bandolera, botas altas |
| **Invocador** | `beastskull`, `ritualmask` | `cape`, `chitin` | `wraps`, `robehem`, `techgreaves` | Orgánico, ritual, hueso y marcas |
| **Soul-metal** | Varía por tier | Varía por tier | Varía por tier | Sin clase: el metal responde al Alma que lleves |

Los seis petos nuevos (`bracedplate`, `chainmail`, `mantle`, `duster`, `aegis`, `tatters`)
existen porque dos sets llegaron a compartir la silueta completa. La respuesta fue darle a uno
un peto que dijera su concepto — correas remachadas, malla, esclavina, gabán, broquel, harapos —
en vez de reasignarle uno ajeno.

**La escalera de una subclase se ve como escalera (17-09-2026).** Dueño: "las armaduras del
hardmode del peleador no podrías hacerlas diferente el sprite? la del espadachín se ven todas
diferentes... que no se parecieran a las de pre-hardmode". Los tres sets hardmode del Peleador
eran tres trajes grises, dos de ellos con la silueta exacta del Steelbound (yelmo cerrado, placa,
faldones): familias distintas no bastaron porque **la paleta pesa más que la silueta** en una
lectura rápida, y tres grises son un solo set. Regla, pineada en
`tests/SubclassArmorSourceSmokeTest.ps1` leyendo la tabla del generador: dentro de la escalera
de una subclase (incluido el set pre-hardmode que lleva), dos sets cualesquiera difieren en **al
menos dos de las tres familias** y están **pintados aparte** (otro matiz cuando los dos lo tienen,
otra saturación o luminosidad, o acentos de otro matiz). El Peleador quedó: Steelbound bronce
(yelmo/placa/faldones) → Ironknuckle azul acero con cinta naranja (cabeza descubierta/acanalado/
vendas) → Ironchain hierro oscuro con óxido y carmesí (cofia/malla/espuelas) → Titanfist acero
violeta con oro (cresta de llamas/hombreras/grebas). Los acentos siguen a las Puertas: Aliento
naranja, Sangre carmesí, Ocaso oro. Y una segunda regla del mismo día, al dueño le pareció que
el primer Titanfist (cuernos) "se parece al Hemocarnage": **ningún par de sets de Guerrero
comparte casco** (familia + opción), porque la cabeza es lo primero que se lee; de ahí la
familia nueva `flamecrest`.

## 3. Progresión


El nivel se lee por **cantidad de piezas en la silueta**, no por saturación:

| Etapa | Casco | Torso | Piernas | Energía |
|---|---|---|---|---|
| Temprana | Liso, sin apéndices | Peto simple, sin hombreras marcadas | Grebas planas | Ninguna |
| Media | Cresta o cuernos cortos | Hombreras, cinturón, emblema | Placas segmentadas | Un acento |
| Avanzada | Corona / cuernos largos / máscara | Capa, núcleo, runas | Placas + botas marcadas | Brillo puntual visible |

## 4. Los 29 sets

> **Desde el 2026-12-16 (D-067) los 48 sets son su propio dibujo** (`node tools/gen_armor_sets.js`).
> En las tablas de abajo, salvo Soulstone y Animite, la columna "Piezas" y las semillas de color
> describen las familias VIEJAS de `gen_armor.ps1` (hoy sin sets). La idea de cada set redibujado
> está en la cabecera de `tools/armor-sets/<set>.js`.

Cada set parte de **tres semillas** y de ahí se generan sus 15 tonos: principal (6 pasos),
material secundario (4), acento (3), más contorno y hueco (2). El **material 2** es lo que
cambió en esta versión: antes era el principal oscurecido — mismo matiz, así que no aportaba
nada — y ahora es cuero, hueso, latón o lino de verdad.

Ningún set repite la silueta completa (casco + peto + piernas), y dentro de una misma clase
no se repite tampoco la pareja casco + peto. Cuando dos sets chocaban, la solución fue darle
a uno un peto propio de su concepto en vez de barajar los existentes: de ahí salieron
`bracedplate`, `chainmail`, `mantle`, `duster`, `aegis` y `tatters`.

### Soul-metal (sin clase — progresión mineral)

| Set | Piezas (casco · peto · piernas) | Principal | Material 2 | Acento | Idea |
|---|---|---|---|---|---|
| **Soulstone** | propio (D-067, `tools/armor-sets/soulstone.js`) | acero oscuro frío | tela azul, oro | luz de alma cian | "El metal responde a tu Alma": casco cerrado con visera en T que brilla, el cristal de cuatro colores en la frente y una cresta de hoja hacia atrás; una V de luz en el pecho, cinturón de oro con un cristal blanco, tabardo; una hombrera con borde de oro; brazal con banda de luz; rodilleras que brillan. Rediseñado el 2026-12-16 (antes: piedra y hierro basto, nada brillaba) |
| **Animite** | propio (D-067, `tools/armor-sets/animite.js`) | latón `C0902E` | cuero | marfil `E8E0C0` | Un legionario del Alma, "el primer metal con brillo": gálea de latón abierta con un penacho de marfil a rayas que cae por la espalda como una coleta y una banda de marfil con una runa en la frente; coraza con una runa de marfil, cinturón y pteruges (tiras de cuero) sobre los muslos; hombrera de láminas; mangas de cuero y brazales de latón con banda de marfil; grebas de latón con la rodilla pulida y botas de cuero. Rediseñado el 2026-12-16 (antes: casco alado y cuero curtido) |
| **Revenite** | greathelm · chitin · tassets | `2E6A44` | `A89878` | `C43838` | Mineral que se cierra sobre el cuerpo como caparazón, con fijaciones de hueso |
| **Wraithite** | deephood · cape · wraps | `7A2030` | `B8AC90` | `F0A0AC` | Capucha y capa: el metal ya no protege, envuelve. Herrajes de hueso pálido |
| **Nullsteel** | wingedhelm · corearmor · techgreaves | `3A2A58` | `9A7A3A` | `B060FF` | Acero del vacío con latón envejecido; la grieta violeta es lo único vivo |
| **Aetherium** | diadem · corearmor · techgreaves | `4A8AC8` | `C8B268` | `F0F4FF` | Corona y caparazón celeste sobre oro blanco. Cima del mineral |

### Guerrero

| Set | Piezas (casco · peto · piernas) | Principal | Material 2 | Acento | Idea |
|---|---|---|---|---|---|
| **Steelbound** | greathelm · bracedplate · tassets | `8A5030` | `4A3524` | `D8A030` | Hierro remachado, correas de cuero |
| **Ironknuckle** | diadem (band) · chitin · wraps | `4E5A70` | `9A6A3C` | `FF9A30` | El púgil: cabeza descubierta con cinta naranja de dos colas, peto acanalado azul acero con guanteletes de hierro, piernas vendadas de cuero. Peleador, primer peldaño (Adamantita). Desde el 17-09-2026 (era un yelmo cornudo gris con placa y faldones, la silueta del Steelbound) |
| **Wardplate** | greathelm · corearmor · spurred | `4A6E9A` | `8A6A2E` | `E8D070` | Guardia: escudo hecho armadura, con roble y latón |
| **Ironchain** | coif · chainmail · spurred | `5A4E48` | `8A3A2A` | `E03848` | Cota y capucha de malla en hierro oscuro y cálido, banda y juntas de óxido, espuela carmesí. Peleador, segundo peldaño (Hallowed) desde el 13-09-2026; repintado el 17-09-2026 (era gris, como sus vecinos) |
| **Titanfist** | flamecrest · pauldronplate · techgreaves | `4A4060` | `D0A848` | `FFD060` | El titán: casco de acero violeta del Nullsteel con los ojos al aire, guarda de oro sobre la mandíbula y una cresta de tres llamas de oro (las Puertas ardiendo en quien las abrió todas); hombreras, cinturón de campeón en oro y grebas con franja de oro. Peleador, peldaño definitivo pre-Moon Lord (Beetle Husk + Nullsteel). Desde el 17-09-2026 (era corona, placa y faldones negros, la silueta del Steelbound; un primer intento con cuernos "se parecía al Hemocarnage") |
| **Hemocarnage** | demonhorn · chitin · spurred | `8A1420` | `B0A488` | `FF6070` | Armadura que sangra: placas como costillar sobre hueso. Espadachín, primer peldaño (Adamantita) |
| **Gorewrought** | greathelm (plume) · bracedplate · tassets | `6E1A34` | `D8C4A0` | `F0C050` | Placa color vino con correas de hueso y un penacho dorado que barre hacia atrás. Espadachín, segundo peldaño (Hallowed) |
| **Carnifex** | deephood (ironmask) · cape (plate) · tassets | `2E262E` | `7A0C18` | `FF2038` | El verdugo: capucha negra sobre máscara de hierro con una sola ranura encendida, placa negra, capa de sangre. Espadachín, peldaño definitivo pre-Moon Lord (Beetle Husk + Nullsteel) |
| **Aegis Bulwark** | wingedhelm · aegis · tassets | `C8A24A` | `24406A` | `6ED0F0` | Oro ceremonial sobre acero azul profundo. Escudero, segundo peldaño (Sagrado) |
| **Rampart** | greathelm (cross) · pauldronplate · spurred | `3A3F4A` | `8A9AB0` | `96C8FF` | La muralla: yelmo de cubo en hierro oscuro con el visor en cruz encendido de azul, aro plano más ancho que la corona y carrilleras fuera de la calota; la espuela lleva la luz de la Guardia. Escudero, tercer peldaño (Beetle + Nullsteel), a la altura de Titanfist y Carnifex |

### Mago

| Set | Piezas (casco · peto · piernas) | Principal | Material 2 | Acento | Idea |
|---|---|---|---|---|---|
| **Emberweave** | deephood · robeflow · robehem | `A03412` | `3A3038` | `FFD060` | Túnica que arde por dentro, tela carbonizada |
| **Everflow** | deephood · mantle · robehem | `2E7A8A` | `B8C0B0` | `A8F0FF` | Corriente perpetua; tela que fluye sobre lino pálido |
| **Prismatic** | diadem · robeflow · robehem | `C8C0E8` | `6A4A9A` | `E060C0` | Corona y luz refractada sobre seda violeta |
| **Blightweave** | deephood · tatters · robehem | `4A6A28` | `8A8460` | `C8FF60` | Tela enferma y lino podrido, esporas |
| **Lich Regalia** | diadem · cape · robehem | `2A2440` | `BCB49C` | `60E8D0` | Corona de hueso y fuego frío. Cima de mago |

### Ranger

| Set | Piezas (casco · peto · piernas) | Principal | Material 2 | Acento | Idea |
|---|---|---|---|---|---|
| **Hunter's Garb** | deephood (feather) · rig · wraps | `6A5432` | `6A6A3A` | `8A9A48` | Abrigo de caza y lona verde oliva, sin metal. El Ranger antes del Muro |
| **Stalker** | huntercap · chitin · spurred | `4A4A52` | `6A4A30` | `D83A3A` | El acechador: gorra de cazador ladeada hacia delante con una pluma roja larga (la marca), cuero carbón tachonado y botas altas. Arquero, primer peldaño (Adamantita): la PRESA. Desde el 02-10-2026 |
| **Hawkeye Garb** | deephood (lens) · cape (rig) · wraps | `3A6A4A` | `8A6A44` | `E8C040` | Capucha verde con monóculo dorado y bandolera de cuero curtido; desde el 02-10-2026, bajo una capa corta (compartía todo el corte con el Hunter's Garb). Arquero, segundo peldaño (Clorofita): el RITMO |
| **Sunhawk** | hawkhelm · cape (plate) · tassets | `A86A2E` | `E8DCC0` | `FFB040` | El halcón: yelmo de bronce con un pico de oro ganchudo sobre la cara, un ojo encendido y tres filas de plumas crema echadas hacia atrás; peto bajo una capa crema. Arquero, peldaño definitivo pre-Moon Lord (Shroomite + Nullsteel): el OJO. Desde el 02-10-2026 |
| **Gunslinger Rig** | brimhat · duster · spurred | `4A4038` | `A07A30` | `FF9030` | Arnés de pólvora con herrajes de latón, correas y cartuchos |
| **Reactor Suit** | optic (antenna) · corearmor · techgreaves | `2A4A5A` | `7A8A94` | `50FFC8` | Traje presurizado con acero gris, energía verde. Cima de ranger |

### Invocador

| Set | Piezas (casco · peto · piernas) | Principal | Material 2 | Acento | Idea |
|---|---|---|---|---|---|
| **Packmaster** | beastskull · cape · wraps | `7A6A4A` | `C0B492` | `C05030` | Cráneo de bestia, pieles y hueso |
| **Alphahide** | beastskull · chitin · wraps | `6A4030` | `BCAC88` | `E8B040` | Piel del alfa sobre costillar de hueso |
| **Legion Regalia** | ritualmask · cape · robehem | `4A2A6A` | `A88C40` | `F0C040` | Máscara ritual y capa de mando con oro viejo |
| **Salvager** | weldmask · rig · wraps | `C89A28` | `5A4636` | `58D0FF` | Máscara de soldador bajada sobre la cara, amarillo de peligro chamuscado, el azul del arco en su visor, sobre un gorro de cuero; arnés de cuero tiznado. Tech Summoner, primer peldaño (Adamantita): la CHATARRA. Desde el 10-12-2026 |
| **Exoframe** | optic (visor) · chitin · techgreaves | `2A5A54` | `A8B49C` | `A0FF60` | Armazón del ingeniero: óptica con visor verde, placas de quitina. Tech Summoner, segundo peldaño (Clorofita): el TRAJE (rehecho el 10-12-2026; era el único set y daba chatarra y placas a cualquier Invocador) |
| **Dreadnought** | mechhead · pauldronplate · tassets | `3C4458` | `A8B0BC` | `FF4A3A` | La máquina de guerra: cabeza de caja más ancha que el cráneo, un ojo rojo en una ranura oscura, rejilla de acero por mandíbula, aleta y tubo de escape; hombreras de metal de cañón. Tech Summoner, peldaño definitivo (escarabajo + Nullsteel): el ARSENAL. Desde el 10-12-2026 |

---

## 5. Qué falta (honesto)

1. **Verlo en el juego en movimiento.** Brazos compuestos, capas detrás, pelo bajo la diadema
   y el sombrero (`DrawFullHair` / `DrawHatHair`). Los tests prueban lo que el juego necesita
   para vestirlo; nadie ha visto aún cómo camina.
2. **El resto del arte del mod sigue a 1×** (minerales, items, jefes, el Eternal, los tajos).
   Decisión pendiente del dueño; ver `docs/decision-log.md` (2026-09-11).
3. Las hojas son un fotograma por pose: la capa se mece, pero nada más se anima.

**Sobre Calamity:** se midieron 189 de sus iconos para extraer *números* y su filosofía de
tiers y diferenciación de clase; no se copió ni un sprite, silueta, patrón, casco, hombrera,
cristal ni color característico suyo. Desde 2026-09-11 la referencia de escala y de formato
es el propio juego, decodificado de la instalación del dueño.
