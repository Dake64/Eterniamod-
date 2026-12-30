---
name: eternia-sprites
description: Reglas y flujo para crear, redibujar o revisar cualquier sprite de Eternia (iconos de ítems y armas, armaduras, proyectiles, tajos, invocaciones, látigos, jefes, NPC, buffs, menas, partículas, HUD). Úsala siempre que se toque arte del mod o el dueño pida mejorar o revisar sprites. Dice qué generador de tools/ dibuja cada cosa, las reglas de pixel art al estilo Terraria a escala 2x2, y cómo medir el resultado con tools/sprite_check.ps1 junto al ítem de vanilla equivalente.
---

# Sprites de Eternia

## 1. Lo que nunca cambia

- **Todo PNG sale de un script de `tools/`.** Se cambia el script y se regenera; el PNG no se
  retoca a mano (D-028). `tests/PixelScaleSourceSmokeTest.ps1` lo vigila.
- **Escala 2x2:** se dibuja en la rejilla de ARTE; `Finish()` (`tools/sprite-kit.ps1`) o `Blit`
  (`tools/vanilla-masks.ps1`) escriben cada píxel de arte como un bloque de 2x2.
- **Las texturas de Re-Logic nunca entran al repo.** Vanilla se decodifica en
  `%TEMP%\eternia_vanilla` con `tools/xnbdump`. La hoja del revisor también va a `%TEMP%`.
- Decisiones que mandan (`docs/DECISIONES.md`): D-028 escala, D-029 forma por clase y nombre +
  paleta por material (salvo armas), D-030 medir y nombrar el fallo antes de retocar, D-031
  escaleras por paleta, **D-060 cada arma con su propio diseño y su animación**.
- **Armas (D-060):** cada una se dibuja a mano desde su nombre y su mecánica, sin plantilla
  compartida, con `tools/weapon-kit.ps1` (rejilla en diagonal: `a` a lo largo del arma, `b` a lo
  ancho; `+b` es el filo, `-b` el lomo con la luz). Lleva 4 frames apilados y una línea en la
  tabla de `Content/Systems/WeaponAnimationSystem.cs`. Ojo: en PowerShell `'R'` y `'r'` son la
  misma clave de una tabla, y `$W` y `$w` la misma variable; `-contains` y `-eq` tampoco
  distinguen mayúsculas (usa `-ccontains`, `-ceq`, `-cne`).
- **Armas de perfil** (pistolas, rifles, cañones, arcos; luego bastones): `gen_guns.ps1` las
  dibuja por MATERIALES con cajas, líneas y discos (`WB`, `WL`, `WC`); `WShade` aclara la fila de
  arriba de cada pieza y oscurece la de abajo; `'!clave'` es un tono fijo (brillo, remache).
  `WTones` crea los tonos claro y oscuro de cada material; `WMerge` une los colores casi gemelos
  (10 o menos por canal) en los 4 frames a la vez: sin él, un arma de 8 materiales daba ~35
  colores contra los 9-17 de vanilla.
- **Arcos** (`gen_bows.ps1`): la cuerda es una columna recta a la izquierda y las palas una D
  hacia la derecha (`DCurve`: media elipse; `-hook` curva las puntas de un recurvo). `BowCurve`
  ensancha cada fila según la pendiente (`BowSpan`): con 2 píxeles fijos por fila, lo inclinado
  salía en escalera. `BowTone` pone el lado de la cuerda claro y el de fuera oscuro. La cuerda va
  del color del material, nunca blanca (todas iguales confundían los arcos entre sí).
- **Magia** (`gen_magic.ps1`): bastones, cetros y varitas en diagonal (empuñadura abajo a la
  izquierda, cabeza arriba a la derecha: el juego los gira al apuntar), con `MShaft` de 2 píxeles
  (el de arriba claro, el de abajo oscuro). Los tomos son un rombo como los de vanilla (`MBook`:
  tapa con borde de UNA línea, debajo las páginas y la contratapa). Orbes con garras SUELTAS
  (`MClaws`): un aro seguido parecía una sartén o una lupa. Los dos cetros que no son bastón
  (Revenite, Nullsteel) van tumbados, como el Aqua Scepter. Nada de molinetes de brazos en las
  tapas (el de Book of Collapse parecía una esvástica) y nada de rombos de 1 píxel separados por
  1 píxel (se leen como tablero de ajedrez). Sus ayudantes (`MShaft`, `MBook`, `MDia`, `MArc`...)
  viven en `weapon-kit.ps1`.
- **Invocador** (`gen_summon_items.ps1`): látigos en diagonal, cada uno con SU curva (`SPath`; 8
  curvas y sus espejos con `SMir`), gruesos solo en el primer tercio (un lazo grueso se rellena y
  parece un nudo) y con tramos de color de 2 píxeles, no de 1 (ruido). Los grimorios se usan en
  alto: abiertos y de frente (`GOpen`), algo saliendo de las páginas. Los drones, desde arriba
  (`DQuad`: de lado, dos mástiles con pala parecían mesas). Un aro en un palo se lee como lupa;
  un disco de 4 píxeles es un cuadrado: los discos que importan, de 6 o más.
- **Puños del Fighter** (`gen_fists.ps1`): de lado, golpeando a la derecha (se usan con Shoot):
  puño de la ropa, dorso y cuatro dedos apilados, cada uno un rollo sobre su pliegue oscuro, con el
  nudillo (2 píxeles) con luz; el pulgar encima (`FFist` + la piel de cada arma). En diagonal, como
  las garras de vanilla, no se ve ningún dedo: parecen botellas. La silueta la cambia lo que
  sobresale (barra, garras, ala, halo, cuerno...), no el color.
- **Escudos del Guardian** (`gen_shields.ps1`): de frente, como los de vanilla: borde de metal de
  1-2 píxeles (luz arriba a la izquierda), un bisel de la cara y el emblema (`HFill` + `HRim`). Cada
  uno conserva su silueta de septiembre. Trampa de PowerShell: `[Math]::Max(0.0, x)`, nunca
  `[Math]::Max(0, x)` (con un 0 entero redondea x: la cometa salió rectángulo).
- Un generador de armas con kit (`. weapon-kit.ps1` y entradas `@{ n='Nombre' ...}`) se adueña
  de esos nombres: `gen_items.ps1` se los salta y `WeaponAnimationSourceSmokeTest` exige su
  línea en la tabla, con los mismos ticks (`t=`).

## 2. Qué script dibuja qué

| Arte | Script |
|---|---|
| Iconos de ítems (armas sin generador propio, accesorios aún no redibujados, consumibles, materiales, almas) | `gen_items.ps1` |
| Espadas del Espadachín y sables (21, animadas; D-060) | `gen_swords.ps1` + `weapon-kit.ps1` |
| Armas de fuego: Pistolero, prototipos del Ranger, Energy Gunner, Training Pistol, Energy Sidearm (47, animadas) | `gen_guns.ps1` + `weapon-kit.ps1` |
| Arcos y ballestas: Archer, Ranger, Longbow y Resonant Crossbow de promoción (21, animados) | `gen_bows.ps1` + `weapon-kit.ps1` |
| Magia: Cursed Mage, Infinity Mage, Elementalist, Apprentice Wand y los cetros de mena (40, animadas) | `gen_magic.ps1` + `weapon-kit.ps1` |
| Invocador: látigos, grimorios, kits de dron, estandartes, recuerdos de la manada y el silbato (49, animadas) | `gen_summon_items.ps1` + `weapon-kit.ps1` |
| Puños del Fighter (13, animados; sus puñetazos son de `gen_punches.ps1`) | `gen_fists.ps1` + `weapon-kit.ps1` |
| Escudos del Guardian (13, animados) | `gen_shields.ps1` + `weapon-kit.ps1` |
| Accesorios, uno por uno y animados (D-063; por familias: hoy el Guerrero, 17; los demás siguen en `gen_items.ps1`). Para medirlos, recorta el fotograma 0: el revisor mide la tira entera. Contraste de vanilla en accesorios: 0,35-0,84, casi todos 0,55-0,65 (el Shark Tooth Necklace, 0,89, es de los extremos) | `gen_accessories.ps1` + `weapon-kit.ps1` |
| Accesorios de clase (D-095) y alas (D-096): iconos animados, la hoja puesta `<Nombre>_Wings` (4 poses de 62 px: plegadas, planeando, abiertas, bajando) y su luz `_Wings_Glow`; un ala es un brazo y lo que cuelga de él | `node tools/gen_trinkets.js` (diseños en `tools/trinkets`; `--only`, `--out`, `--sheet`) |
| Armas mejoradas en todo (D-069), una por una con Codixel: el ítem, su hoja `_Glow` y lo que lanza o dibuja en uso (la grieta de la Molten Gutripper, las púas del Thorn Lash, el látigo); el fogonazo y el círculo rúnico compartidos (`HeldFx.js`). El generador viejo que aún la lista se la salta (`$byJs`: lee `path: "..."` LITERAL en el `.js`; pon `frames` y `ticks` en la misma línea para que `WeaponAnimationSourceSmokeTest` los compare). Desde 2026-12-17/18 son TODAS las armas salvo los 6 bastones de bestia: una espada por archivo, los escudos, `Fists.js`, `ElementalArsenal`/`CurseArsenal`/`InfinityArsenal`/`MageScepters.js` (piezas en `tools/weapon-magic.js`), `Promotion.js`, `RangerBows.js`, `GunslingerGuns`/`EnergyGuns`/`LabGuns.js` (piezas en `tools/weapon-ranged.js`), `SummonerWhips`/`NecroGrimoires`/`LegionStandards`/`DroneKits`/`TamerWhistle.js`. Los `gen_*.ps1` de armas quedan solo para un arma NUEVA sin diseño | `node tools/gen_weapons.js` (un `.js` por arma o por familia en `tools/weapons`; `--only A,B`; `--file <x.js> --out <dir> --preview <dir>` para un concepto fuera del juego) |
| Las 21 espadas, segunda vuelta (D-078): se dibujan por piezas con volumen (`blade`, `tube`, `ball`, `plate`) en coordenadas (a lo largo, a lo ancho) desde la esquina de la empuñadura. Si la hoja se separa, el diseño añade `<Arma>_Hilt`; si el arma guarda algo, sus fotogramas son esos pasos. Las familias que siguen, igual | `node tools/gen_weapons.js --only <Arma>` + `tools/weapon-forge.js` |
| Tajos de espada (`Projectiles/Warrior/Slashes`) | `gen_slashes.ps1` |
| Armaduras puestas, iconos de piezas y sus hojas `_Glow` | `node tools/gen_armor_sets.js` (un `.js` por set en `tools/armor-sets`, D-067/D-068; piezas de `tools/armor-forge.js`, con silueta propia y algo en la espalda, D-080; `gen_armor.ps1` quedó vacío); set de desarrollador: `gen_devset.ps1` |
| Proyectiles propios (bolas, rayos, maldiciones) | `gen_bolts.ps1` |
| Disparos del arsenal de energía, uno por arma (D-065) | `gen_energy_shots.ps1` |
| Balas de las armas de fuego, una por arma (D-065) | `gen_gun_rounds.ps1` |
| Flechas de los arcos, una por arco (D-065) | `gen_bow_arrows.ps1` |
| Puños del Fighter: icono, mano puesta (`_Worn`) y puñetazo (`_Punch`), del mismo diseño | `tools/weapons/Fists.js` con `node tools/gen_weapons.js --only Fists` (`gen_punches.ps1` queda solo para el Remate) |
| Invocaciones | `gen_summons.ps1` |
| Látigos (proyectil e iconos de promoción) | `gen_whips.ps1` |
| Prototype-01 (cuerpos, piezas, armas, cabezas) | `node tools/gen_prototype.js` (una forma por archivo en `tools/prototype/`) |
| Prototype-02 (piezas, cuerpo, cabeza) | `node tools/gen_prototype02.js` (`tools/prototype/whole.js`) |
| Las criaturas de hueso y el núcleo de los Prototipos | `gen_bosses.ps1` |
| Su botín: bolsa, máscara (icono y puesta), trofeo y reliquia (iconos y bloques) | `gen_bossloot.ps1` |
| El Eterno (sin forma y con su paleta de siempre: D-050) | `node tools/gen_eternal.js` (el manto vacío, en el juego desde 2026-12-21; el `.ps1` es el dibujo viejo: no correrlo, lo sobrescribe) |
| Iconos de la interfaz (hoja `EterniaIcons.png`) | `node tools/gen_ui_icons.js` (un icono nuevo, al FINAL de las dos listas) |
| Engastes del árbol de pasivas (`PassiveTree.png`, en gris: el juego los tiñe) | `node tools/gen_passive_tree.js` |
| Iconos de buffs | `gen_buffs.ps1` |
| Rarezas (emblemas, sellos, runas, ojos, la piedra del jefe) | `node tools/gen_rarity.js` (D-081) |
| Menas, lingotes y sus bloques; Soul Alloy, Energy Crystal y Energetic Fragment | `node tools/gen_ores.js` (D-082; qué vecinos tiene cada celda del bloque: `tools/ore-frames.js`) |
| Partículas | `gen_particles.ps1` |
| Energía Maldita en el HUD | `gen_energy_hud.ps1` |
| Logo del mod (menú, listas y Steam) | `node tools/gen_icon.js` (no correr el viejo `gen_icon.ps1`) |
| Fotos de la página de Steam (`docs/steam`) | `node tools/gen_gallery.js` |

La cabecera de cada script explica sus propias reglas: léela antes de tocarlo.

## 3. Antes de dibujar

1. **Busca el par de vanilla:** el ítem que este sprite reemplaza en la progresión (misma etapa,
   mismo tipo). Pistola pre-hardmode → `FlintlockPistol`; arco inicial → `WoodenBow`.
2. **Mide los dos:** `tools\sprite_check.ps1 -Path <png> -Vanilla <par>`. El PRIMER vanilla de la
   lista es la referencia de tamaño y contraste; puedes añadir otros solo para verlos.
3. **Si el dueño rechaza algo visual, nombra el fallo antes de tocar nada** (D-030): mira la hoja
   ampliada, enumera las señales concretas ("la cuerda es una línea blanca recta", "tres cuadros
   flotan bajo el cañón") y la línea del script que causa cada una.

## 4. Reglas de pixel art al estilo Terraria

**Silueta**
- Se tiene que reconocer a 1x, en la barra rápida. Si no se lee, falta forma o sobra detalle.
- Un solo cuerpo: ninguna pieza flotando suelta (salvo partículas y efectos).
- Tamaño cercano al de su par de vanilla: entre 75 % y 135 % de su lado mayor.
- Dos objetos nunca comparten imagen (`tests/ItemSpriteSourceSmokeTest.ps1`).

**Contorno**
- De 1 píxel de arte, el tono más oscuro de la pieza; un poco más claro del lado de la luz
  (`Finish()` ya lo hace). Nada de contornos dobles.
- Las líneas de 1 píxel (cuerdas, cables) no llevan contorno.
- Sin suavizado (antialias) contra el fondo transparente.

**Luz y volumen**
- La luz viene de arriba a la izquierda, siempre. La pone `Finish()` con los tonos de la paleta
  `@{m; l; s}`; no se pinta a mano en cada sprite.
- Nada de sombreado de almohada (claro en el centro, oscuro en todo el borde, sin dirección).
- De 3 a 5 tonos por material. Los brillos tiran a cálido y las sombras a frío; no basta con
  aclarar y oscurecer.
- Brillos de verdad: si el sprite tiene mucho menos contraste que su par, se ve "de barro".

**Color**
- La paleta sale del material que nombra el ítem (D-029); un acento (gema, filo, energía) lo
  identifica.
- Cantidad de colores del orden de su par de vanilla (vanilla usa de 6 a 40).
- Pocos píxeles sueltos de color dentro de la figura: solo brillos y gemas.
- Lo que brilla (energía, gemas encendidas) va en `$noRim`: sin contorno ni sombreado.

**Animación**
- Frames apilados en vertical (`Main.projFrames`). Invocaciones: 4 frames mirando a la derecha.
  Látigos: la disposición de vanilla (decision-log, 2026-09-11).
- Cada frame cumple las mismas reglas; el contorno no debe parpadear entre frames.
- **Armas animadas (D-060):** la tira va en el PNG del ítem (fotogramas cuadrados) y su línea
  `(nombre, frames, ticks)` en `WeaponAnimationSystem.cs`. `WeaponAnimationSourceSmokeTest`
  falla si un PNG de arma es una tira y no está en la tabla, o al revés. Para medir con
  `sprite_check`, recorta antes el frame 0 a un PNG en `%TEMP%`.
- **Proyectiles con frames:** en `gen_bolts.ps1`, `frames=N` y `draw={ param($g,$s,$f) ... }`.
  Cambia de un frame a otro con tablas cortas (`@(0,1,0,-1)[$f]`), no con dibujos distintos; el
  frame 0 suele ser el de antes. El código usa `Content/Projectiles/ProjectileFx.cs` (skill
  `eternia-vfx`). `ProjectileSpriteSourceSmokeTest` mide cada frame.
- `Finish()` pinta el contorno **dentro** de la figura: una pieza de 1 píxel de ancho queda toda
  del color del contorno (las espinas de Thorn Seed, 2026-12-05). Para que se vea su color, dale
  2 píxeles de ancho o métela en `$noRim`.

## 5. Flujo de trabajo

1. Cambia el script (nunca el PNG).
2. Ejecútalo: `powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_<x>.ps1`. Con
   `git status`, comprueba que solo cambiaron los PNG que querías (los scripts son deterministas).
3. Revisa con `tools\sprite_check.ps1 -Path <png...> -Vanilla <par>`. Mira la hoja (es un PNG en
   `%TEMP%`) y, si cambió algo visible, enséñasela al dueño. Los avisos son pistas, no sentencias.
4. Pasa las pruebas de sprites (`tests/*Sprite*`, `PixelScale`, `ResourceTexturePaths`,
   `DefaultAssetCoverage`) y luego la suite completa.
5. Dile al dueño qué mirar en el juego: a 1x en la barra rápida, en la mano, al usarlo y tirado
   en el suelo. Ni las pruebas ni el revisor ven el juego.
6. Si el jugador lo ve: CHANGELOG de `description.txt` y `description_workshop.txt`,
   `changelog.txt` y `docs/change-log.md`. Pregunta antes del commit.

## 6. Qué mide el revisor (`tools/sprite_check.ps1`)

Todo sobre la rejilla de arte. Límites calibrados con 20 ítems de vanilla 1.4.4.9 (2026-12-04).

| Medida | Qué es | Avisa cuando |
|---|---|---|
| 2x2 | cada bloque de 2x2 de un solo color | no lo es |
| sueltos | píxel sin ningún vecino dibujado | hay alguno |
| ruido | píxeles interiores cuyo color no comparte ningún vecino | más de 45 % (vanilla: 6-62 %, casi todo bajo 34 %) |
| contorno oscuro | borde del cuerpo más oscuro que la mediana del interior | menos de 80 % (vanilla: libros y pociones bajan) |
| contraste | brillo del 95 % más claro menos el del 5 % más oscuro | menos de 3/4 del par, o menos de 0,35 sin par (vanilla: 0,37-0,86) |
| luz | +1 más claro arriba-izquierda, -1 al revés | menos de -0,20 (vanilla: -0,17 a +0,44) |
| almohada | +1 más claro cuanto más adentro, sin dirección | más de 0,45 con luz menor de 0,10 |
| tono | ¿los brillos son más cálidos que las sombras? | solo informa |
| tamaño | lado mayor contra el del primer vanilla | fuera de 75-135 % |
| colores | colores distintos | más del doble del par + 4, o más de 48 sin par |

Es una heurística: vanilla también dispara algún aviso, y la última palabra es el ojo en el
juego. Las hojas de armadura son grandes y lentas: revísalas de una en una.

**Avisos que ya se sabe que son estilo** (no "arreglarlos" sin que el dueño lo pida):
- "Luz desde abajo/derecha" en las katanas del Espadachín: es el filo templado (hamon), que va
  abajo y brilla (`docs/katana-redesign.md`).
- "Ruido" en la Scrap Pistol: está hecha de remiendos a propósito.
- El tamaño solo tiene sentido contra un par del mismo tipo: una espada medida contra un arco da
  un aviso falso.
- "Almohada" o "luz desde abajo" en espadas curvas: vanilla también (Muramasa almohada +0,95,
  Katana luz -0,40). Comprobado el 2026-12-05.
- "Contorno claro" en lo que brilla: la punta de energía de Soulforged Greatsaber y Crimson
  Requiem, el puño encendido de los puñetazos (`gen_punches`, 76-78 %), el halo de Legion
  Regalia. Lo que brilla no lleva contorno oscuro (`$noRim`). También el vidrio (Crimson
  Reliquary, como las pociones de vanilla) y las gemas puestas en el borde (Primordial Covenant).
- "Almohada" en Glacial Shield: el rombo de hielo del centro brilla a propósito.
- En cambio, "contorno 0 %" SÍ es un fallo: el cuerpo es más oscuro que su propio contorno y se
  pierde en fondos oscuros (Nightfall Barrier, 2026-12-05). No rellenes zonas grandes con la
  clave `dark`, que es el color del contorno; para detalles pequeños (un ojo, un hueco) sirve.
- "Sueltos" en efectos animados: las chispas del golpe, los arcos de Arc Sentinel, las chispas
  del brazo de Prototype-01. Son partículas, no piezas de la figura.
- "Poco contraste" en proyectiles de energía: vanilla igual (Projectile_27 Water Bolt 0,19,
  Projectile_114 0,23, láseres Projectile_20/_84 0,43). Los nuestros (0,16-0,32) entran.
  PrototypeCore es una textura de resplandor suave a propósito.
- "Poco contraste" en armas de fuego contra el Megashark (0,86): es el más brillante de vanilla.
  Vanilla va de 0,42 (Onyx Blaster, Minishark) a 0,86; Clockwork 0,62, Vortex Beater 0,57,
  Tactical Shotgun 0,52. Las nuestras (0,49 la Suppressor, negra mate; 0,52-0,80 el resto) entran.
  Medido el 2026-12-12. Sueltos en Nova Cannon y Celestial Beam: el destello y la estrella que cae.
  Contorno claro en Photon Blaster: la campana encendida.
- Las capas `_Glow` y `_Back` (DakesSovereign) son superposiciones: no se miden como un ítem.
- Cascos con cresta (Aetherium, Titanfist, Wardplate, Sunhawk, Duelist, Rampart): avisos
  marginales; tocar los contornos de `gen_armor` arriesga las 120 referencias. Se dejan.

Para medir contra un proyectil o una textura de vanilla, da su nombre de textura:
`-Vanilla Projectile_841` (el látigo de cuero).

La auditoría del 2026-12-04 (337 iconos, sin armaduras: 48 con avisos) y sus candidatos a mejorar
están en `docs/PENDIENTES_Y_RIESGOS.md`. Para repetirla:
`tools\sprite_check.ps1 -Path (Get-ChildItem Content\Items -Directory | ? Name -ne Armor).FullName`
