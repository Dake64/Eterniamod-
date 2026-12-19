# Prototype 01: cuatro jefes en uno (D-070)

Idea del dueño (2026-12-18): "que dependa de la persona que lo activa cambien su forma de patron y
sus ataques tambien y que tambien cambie visualmente como sus animaciones que se sienta que son 4
bosses en 1". Aceptó las siete propuestas con "sí a todo, empieza con el guerrero".

Marcas: **[hecho]** ya está en el código o el sprite; **[propuesta]** falta el sí del dueño.

## 1. Cómo elige la forma

- La decide **el Alma de quien usa el Corrupted Soul Core**, en ese momento. Queda fija toda la
  pelea, aunque ese jugador muera o cambie de Alma. En multijugador manda quien lo invocó.
- Sin Alma, o con el Alma vacía: el 01 de siempre, **el prisionero encadenado** (D-056).
- Código: `Prototype01.OnSpawn` lee el Alma (solo en el servidor o en un jugador) y la guarda en
  `NPC.ai[0]`, que Terraria manda sola a todos los clientes. La forma es un objeto
  (`PrototypeForm`): sus hojas de dibujo, sus ataques y lo que dibuja encima del cuerpo.
- Historia: **te copia**. El núcleo se alimenta del Alma que lo despierta y pelea como ella.
- **[hecho] 2026-12-18:** `Content/NPCs/Bosses/PrototypeForm.cs` (la base de una forma) y
  `Prototype01.OnSpawn` (Alma de Guerrero → `ai[0] = 1`; Alma de Mago → `ai[0] = 2`; el resto, el
  01 de siempre hasta que existan sus formas). El nombre del jefe cambia con la forma
  (`Prototype01.FormWarrior` y `Prototype01.FormMage` en `en-US.hjson`). La base también guarda lo
  que comparten las formas: la línea de aviso (`Warn`), buscar el suelo (`FindGround`), el filo
  (`Blade`, del Guerrero) y el rayo (`Beam`, del Mago).
- **[hecho] Multijugador:** solo el servidor elige el ataque, y la acción, su paso y su reloj
  viajan en `SendExtraAI` a todos los clientes. Antes cada cliente tiraba su propio dado y veía
  otro combate (sonidos y poses de otro ataque); esto arregla también el 01 de siempre y el 02.

## 2. Lo que comparten las cuatro

La vida (6000), la defensa, el daño por contacto, la velocidad (0,75), las fases (70 % y 35 %),
el núcleo violeta como punto débil (y la ventana del Pistolero en su Descarga del núcleo), el
cráneo roto con el ojo de estrella, las cadenas, la muerte que lo quema de los pies a la cabeza y
el botín. Cada forma suma un objeto de su clase al botín.

## 3. La forma GUERRERO: el Recipiente de la Espada

**[hecho] 2026-12-18, sin jugar.** Código: `PrototypeWarriorForm.cs` (ataques, postura del brazo,
dibujo del brazo y la espada) y cinco proyectiles nuevos en `Content/Projectiles/Bosses`:
`PrototypeBladeStrike` (el filo que hiere mientras corta y su estela), `PrototypeCleaveWave` (la
media luna; su dibujo sale de `tools/gen_slashes.ps1`), `PrototypeGroundRupture` (las grietas de
fuego), `PrototypeWarningLine` (las líneas de aviso, no hieren) y `PrototypeExecutionRift` (los
cortes en X); los cuatro últimos con dibujo propio en `tools/gen_bolts.ps1` (pálido, se tiñe del
color del Prototipo: flechas que marcan hacia dónde va el golpe, un desgarro, una franja de estela
y unas llamas de 4 cuadros). Arte del jefe: `tools/gen_bosses.ps1` (`Draw01Warrior`, `WarriorArm`, `WarriorBlade`) →
`Prototype01_Warrior.png` (+ `_Glow`, `_Phase3`, `_Phase3_Glow`), `Prototype01_WarriorArm.png` y
`Prototype01_WarriorBlade.png` (+ `_Glow`, dos cuadros: normal y fase 3). Pruebas:
`tests/PrototypeFormsSourceSmokeTest.ps1` y `BossSpriteSourceSmokeTest.ps1` (ahora revisa también
las hojas del Guerrero).

### Cómo se ve

El mismo prisionero alto, armado como un caballero de hueso:

- **La espada:** un mandoble enorme de hueso fundido, con una grieta violeta que le recorre el filo,
  dientes de hueso en el borde, una guarda de dos cuernos y la empuñadura envuelta en cadena. Lo
  lleva en la mano del lado que mira hacia ti.
- **El brazo de la espada** se dibuja aparte, en el código, y gira desde el hombro: por eso el
  tajo se ve de verdad (se alza, cae, gira) y no es un dibujo quieto con un disparo encima. La
  muñeca dobla la espada según el golpe.
- **El cuerpo:** peto de hueso cerrado sobre el pecho, con el núcleo en una ventana de hueso; una
  hombrera enorme por capas en el otro hombro (el escudo que no lleva); el antebrazo libre vendado
  con cadena, como un puño de luchador; faldón de placas de hueso sobre la tela violeta; piernas
  abiertas, plantado.
- **Las cadenas** cuelgan de los hombros por la espalda, como un manto, y se mecen.
- **Fase 3 (desencadenado):** el manto de cadenas se rompe y cuelga en trozos encendidos, la
  hombrera se agrieta, el fuego crece y la grieta de la espada se abre y arde.

### Cómo pelea

Se te pega: espera menos entre ataques y se queda más cerca que las demás formas. Todos sus golpes
avisan antes (la espada se alza y brilla, o una línea marca por dónde pasa).

| Ataque | Fases | Qué hace |
|---|---|---|
| **Tajo** | 1-3 | Se acerca, alza la espada (brilla la punta) y la deja caer en un arco. En la fase 2 encadena un tajo hacia arriba; en la 3, remata con una estocada. Desde la fase 2 cada tajo suelta una media luna que avanza. |
| **Estocada** | 1-3 | Se pone a tu altura a un lado, una línea marca el camino y cruza la pantalla con la espada por delante. Desde la fase 2 acaba con un tajo hacia arriba. |
| **Golpe de meteoro** | 1-3 | Sube sobre ti con la espada en alto; una columna marca dónde caerá; se desploma y, al tocar el suelo, dos grietas de fuego corren por el suelo a los dos lados. En la fase 3 lo hace tres veces seguidas. |
| **Torbellino** | 2-3 | Gira con la espada extendida y avanza despacio hacia ti. En la fase 3 suelta medias lunas al girar. Al acabar se queda mareado un momento: es tu ocasión. |
| **Descarga del núcleo** | 3 | La de siempre (la ventana del Pistolero). Clava la espada en el suelo mientras su núcleo se abre. |
| **Ejecución** | 3 | Se alza y la espada crece y arde. Dos líneas en X marcan dónde caerán los cortes; luego corta la pantalla en X. |

Daño (antes del 0,75 del 01 y del extra de Experto): espada 28, media luna 18, grietas del suelo
24, cortes de la Ejecución 36. Los demás ataques del 01 están entre 22 y 30.

Tiempos de aviso (60 tics = 1 segundo), por fase 1 / 2 / 3: el tajo se alza 30 / 22 / 16 tics; la
línea de la estocada y la columna del meteoro duran 30 / 24 / 18; las líneas en X de la Ejecución,
42 tics. Entre ataques espera 48 / 32 / 22 tics (el 01 de siempre, 64 en la fase 1). El Torbellino
gira 90 tics (110 en la fase 3) y luego queda mareado 40.

### Botín propio [hecho]

El dueño eligió la hombrera ("la hombrera, me gusta así el guerrero", 2026-12-18), entre tres
opciones (hombrera para todo Guerrero, guanteletes con cadenas para el Luchador, escudo de hueso
para el Guardián). Es el **Chainbound Pauldron** (`Content/Items/Accessories/ChainboundPauldron.cs`):

- Accesorio para **cualquier Guerrero**: +6 % de daño cuerpo a cuerpo y +5 de defensa (algo más
  que el Soul of Steel, que se fabrica antes).
- **La respuesta de las cadenas** (`Content/Players/ChainboundPauldronPlayer.cs`): cuando te golpean,
  tu siguiente golpe cuerpo a cuerpo o de escudo en 3 segundos hace +50 %. Es la lección del propio
  jefe: castigar el hueco que deja un golpe. No se acumula; otro golpe recibido solo reinicia los 3
  segundos. La decide el cliente del jugador (nunca su copia remota).
- **Cae a cada jugador que peleó, en todos los modos**, sobre el jugador, junto al botín de siempre
  (`DropPerPlayerOnThePlayer`). No va en la Bolsa del Tesoro porque la bolsa no sabe qué forma
  tenía el jefe. Solo si peleó como Guerrero: `Content/NPCs/Bosses/PrototypeFormDropCondition.cs` lee
  `ai[0]` (sirve también para las otras formas). El bestiario lo muestra con su condición.
- Sin receta. Dibujo en `tools/gen_accessories.ps1`: la misma hombrera que el jefe lleva en el
  hombro (sus polígonos de `gen_bosses.ps1`, girados 25° y a escala 0,44), con la grieta violeta
  que late y el cabo de la cadena que se mece (4 cuadros).

## 4. La forma MAGO: el Recipiente del Tomo

**[hecho] 2026-12-18, sin jugar.** El dueño: "si haz el commit y sigue con el
mago". Sigue la propuesta aceptada ("flota, pone trampas de runas y lanza hechizos"). Código:
`PrototypeMageForm.cs` (ataques, postura del brazo, el bastón, el tomo y su cadena, la
sincronización) y cinco proyectiles nuevos en `Content/Projectiles/Bosses`: `PrototypeRuneTrap`
(el círculo de runas en el suelo: es el aviso y no hiere), `PrototypeRunePillar` (la columna de
fuego en que estalla), `PrototypeArcaneOrb` (los orbes que giran alrededor del tomo, y las chispas
del parpadeo), `PrototypeArcaneBeam` (el rayo: sigue al bastón y solo hiere mientras barre) y
`PrototypeFallingStar` (las estrellas de la lluvia). Sus dibujos salen de `tools/gen_bolts.ps1`
(pálidos, se tiñen del color del Prototipo; la columna y el rayo se repiten sin costura). La
cadena del tomo reutiliza los eslabones de `PrototypeChainLash`. Arte del jefe:
`tools/gen_bosses.ps1` (`Draw01Mage`, `MageArm`, `MageStaff`, `MageTome`) →
`Prototype01_Mage.png` (+ `_Glow`, `_Phase3`, `_Phase3_Glow`), `Prototype01_MageArm.png`,
`Prototype01_MageStaff.png` (dos cuadros: normal y fase 3) y `Prototype01_MageTome.png` (ocho
cuadros: cuatro de páginas pasando, y los mismos quemados en la fase 3), cada uno con su `_Glow`.
`gen_bosses.ps1` acepta `ETERNIA_ONLY` (por ejemplo `Prototype01_Mage`) para dibujar solo esas hojas
(unos 30 s en vez de 2 min). Pruebas: `PrototypeFormsSourceSmokeTest.ps1`,
`BossSpriteSourceSmokeTest.ps1` y `ProjectileSpriteSourceSmokeTest.ps1` (ahora revisan también al
Mago).

### Cómo se ve

El mismo prisionero, vestido de hechicero:

- **Flota.** No tiene pies: una túnica larga de tela violeta cae hasta deshacerse en jirones donde
  estarían las piernas. Sube y baja despacio, como si no pesara.
- **El bastón:** largo, de hueso, rematado por tres garras de hueso que sujetan una esfera de
  luz violeta. Se dibuja aparte y gira desde el hombro, como la espada del Guerrero: se alza para
  lanzar, apunta para el rayo, golpea el aire para las runas.
- **El tomo:** un libro de hueso abierto que flota junto a la otra mano, **atado a la muñeca con
  una cadena** (sus cadenas, D-056). Sus páginas pasan solas y se ilumina cuando lanza.
- **El cuerpo:** el cráneo con cuernos y el ojo de estrella; un cuello alto de hueso; una estola
  de hueso con runas sobre el pecho, con el núcleo en medio; mangas anchas; la cadena como cinto,
  con dos tramos colgando; y una corona rota que flota: tres esquirlas de hueso con runas sobre
  la cabeza.
- **Fase 3:** la cadena del tomo se rompe y el libro flota suelto, ardiendo; la túnica se rasga
  más corta; las runas de la túnica y de la estola se encienden; el fuego crece.

### Cómo pelea

Guarda distancia: espera más lejos y más arriba que el Guerrero, y se mueve despacio. Todos sus
hechizos avisan antes (el círculo de runas se llena, una línea marca el rayo, el orbe parpadea).

| Ataque | Fases | Qué hace |
|---|---|---|
| **Trampas de runas** | 1-3 | Golpea el aire con el bastón y aparecen círculos de runas en el suelo, uno bajo ti y los demás a los lados (3 / 4). Cada uno se llena de luz y estalla en una columna de fuego violeta (320 px de alto). En la fase 3 golpea cinco veces y cada círculo aparece donde estás (un poco por delante si corres), siguiéndote. |
| **Orbes** | 1-3 | El tomo sube sobre su cabeza y se abre; aparecen orbes que giran a su alrededor (3 / 4 / 5). Uno a uno parpadean en blanco y salen disparados hacia ti. |
| **Rayo arcano** | 2-3 | Apunta con el bastón y **dos líneas marcan el abanico** (dónde empieza y dónde acaba); luego un rayo grueso sale del orbe y barre el abanico de arriba abajo. En la fase 3 barre de ida y vuelta. No se salta: se esquiva saliendo del abanico, por detrás de él o pegándose a él, bajo el bastón (el rayo empieza en el orbe). |
| **Parpadeo** | 2-3 | Se deshace en motas y reaparece al otro lado de ti; al aparecer suelta un anillo de chispas lentas (en la fase 3, dos anillos). |
| **Descarga del núcleo** | 3 | La de siempre (la ventana del Pistolero). Alza el bastón y el tomo se cierra mientras el núcleo se abre. |
| **Lluvia de estrellas** | 3 | Se eleva con el tomo abierto sobre la cabeza. Cinco columnas marcadas, una sobre ti, cubren tu zona dejando huecos, y por cada una caen tres estrellas; luego otra oleada de seis columnas justo en los huecos de antes. |

Daño (antes del 0,75 del 01 y del extra de Experto): orbe 20, columna de runas 26, rayo 30,
chispa del parpadeo 16, estrella 26.

Tiempos de aviso (60 tics = 1 segundo), por fase 1 / 2 / 3: las runas tardan en estallar
60 / 50 / 42 tics; cada orbe parpadea 18 tics antes de salir; las líneas del rayo duran
36 / 30 / 24 y el barrido 50 tics (44 en la fase 3, cada sentido); el parpadeo se deshace en 24
tics, no se le puede golpear mientras no está, y reaparece a 320 px al otro lado de ti; las
columnas de la lluvia avisan 48 tics. Entre ataques espera 56 / 40 / 28 tics, más lejos (380 px a
un lado y 200 arriba). Para el rayo se acerca más (360 px a un lado y 60 arriba), para que se
pueda llegar bajo el bastón a tiempo.

**Multijugador:** el servidor fija hacia dónde apunta el rayo y lo manda con el jefe; los
círculos, los orbes, las estrellas y las columnas los crea solo el servidor; el parpadeo lo mueve
solo el servidor; la transparencia del parpadeo la calcula cada cliente (no viaja por la red).

### Botín propio [hecho]

El dueño eligió la esquirla de la corona ("el crown shard", 2026-12-18) entre tres opciones (un
tomo que deja runas, la esquirla, un orbe que gira a tu alrededor). Es el **Crown Shard**:
accesorio para cualquier Mago, +6 % de daño mágico y +4 % de crítico mágico; al recibir un golpe,
durante 3 segundos tus hechizos cuestan la mitad de maná (la lección del jefe: responder al golpe,
como la hombrera del Guerrero). Cae como la hombrera: a cada jugador, en todos los modos, solo si
peleó como Mago.

- Archivos: `Content/Items/Accessories/CrownShard.cs` (los números),
  `Content/Players/CrownShardPlayer.cs` (la respuesta: la decide el cliente del propio jugador;
  divide el coste de maná en `PostUpdateEquips`, después de los demás accesorios) y su icono en
  `tools/gen_accessories.ps1` (4 cuadros: la chispa late, un brillo sube a la punta, caen motas).
- Prueba: `PrototypeFormsSourceSmokeTest` (sección 5) y `AccessorySourceSmokeTest` (pieza de jefe,
  sin receta).

## 5. La forma TIRADOR: el Recipiente del Arco

**[hecho] 2026-12-18, sin jugar.** El dueño: "si haz el commit, el crown shard y
sigue con el tirador"; la propuesta que aceptó: "guarda distancia, dispara ráfagas y tiros marcados
con una línea". Alma de Tirador → `ai[0] = 3`. Nombre: "Prototype-01, Vessel of the Bow".
Código: `PrototypeRangerForm.cs` (ataques, la postura de los dos brazos, la cuerda y la flecha
montada, que se dibujan en el código, y la sincronización) y dos proyectiles nuevos en
`Content/Projectiles/Bosses`: `PrototypeBoneArrow` (la flecha de la ráfaga, del salto, del barrido
y de la lluvia) y `PrototypePiercingShot` (el tiro marcado: mucho más rápido que una flecha, y deja estela).
Sus dibujos salen de `tools/gen_bolts.ps1` (pálidos, se tiñen del color del Prototipo). Arte del
jefe: `tools/gen_bosses.ps1` (`Draw01Ranger`, `Feather`, `RangerArm`, `RangerBow`, `RangerHand`) →
`Prototype01_Ranger.png` (+ `_Glow`, `_Phase3`, `_Phase3_Glow`), `Prototype01_RangerArm.png` (el
brazo del arco), `Prototype01_RangerBow.png` (el arco, cruzado al brazo; la cuerda se ata a sus
puntas, 25 px atrás y 100 px a cada lado de la empuñadura) y `Prototype01_RangerHand.png` (el brazo
que tensa), cada uno con dos cuadros (normal y fase 3) y su `_Glow`. Pruebas:
`PrototypeFormsSourceSmokeTest.ps1` (sección 3c), `BossSpriteSourceSmokeTest.ps1` (también que las
puntas del arco estén donde se ata la cuerda) y `ProjectileSpriteSourceSmokeTest.ps1`.

Revisión del arte (D-030), 2026-12-18: el carcaj de hueso blanco se leía como un tercer brazo
colgando del hombro; ahora es un tubo de cuero oscuro con bordes de hueso, más fino y cruzado a la
espalda. La punta de la capucha y tres llamas de la fase 3 se salían del lienzo por arriba (la
prueba lo vio): se bajaron. El arco era muy fino: palas más gruesas y vértebras más marcadas.

### Cómo se ve

Un cazador de hueso, delgado, en guardia de tiro:

- **El arco:** un arco largo de hueso hecho de vértebras, con puntas de cuerno, una grieta violeta
  por las palas y la empuñadura envuelta en cadena. La **cuerda es un tramo de su cadena, de luz**
  (D-056: nunca pierde las cadenas). Lo sostiene el brazo del lado que mira hacia ti.
- **Los dos brazos se dibujan en el código:** el del arco gira desde el hombro y apunta; el otro
  tensa la cuerda de verdad hasta la cara, con una flecha de hueso montada, y la suelta.
- **El cuerpo:** capucha violeta detrás del cráneo (los cuernos la atraviesan; la cara se ve),
  capa larga y rasgada, un manto de plumas de hueso en los hombros, un carcaj de cuero con bordes de hueso a la espalda
  con flechas de plumas violetas, una cadena cruzada al pecho como bandolera y piernas en zancada.
- **Fase 3:** la capucha arde, la capa queda corta, la bandolera se rompe, las flechas del carcaj
  se encienden, la grieta del arco arde y el fuego crece.

### Cómo pelea

Guarda distancia (te espera lejos y a tu altura) y se aleja si te acercas. Todo tiro avisa: el arco
se tensa y brilla la punta de la flecha, o una línea marca por dónde pasará.

| Ataque | Fases | Qué hace |
|---|---|---|
| **Ráfaga** | 1-3 | Tensa (brilla la punta) y suelta 3 / 4 / 5 flechas seguidas, cada una apuntada a ti. En la fase 3, dos ráfagas. |
| **Tiro marcado** | 1-3 | Tensa del todo; una línea tenue te sigue. Al fijarse, la línea brilla y deja de seguirte: apártate. Luego un tiro que atraviesa la pantalla. 1 / 2 / 3 tiros. |
| **Lluvia de flechas** | 1-3 | Dispara al cielo; dos líneas marcan una franja ancha bajo ti y en ella llueven flechas: sal de la franja. En la fase 3 marca una segunda franja donde estés cuando empieza la primera. |
| **Salto atrás** | 2-3 | Se agacha (brilla la punta), salta hacia atrás lejos de ti y en el aire suelta un abanico de 5 flechas (7 en la fase 3). |
| **Descarga del núcleo** | 3 | La de siempre (la ventana del Pistolero), con el arco bajado. |
| **Barrido del cazador** | 3 | Cruza el cielo en arco por encima de ti disparando sin parar, siempre a donde estabas hace un momento: si no te mueves, te da. |

Daño (antes del 0,75 del 01 y del extra de Experto): flecha 20, tiro marcado 32, flecha de la
lluvia 18.

Tiempos (60 tics = 1 segundo), por fase 1 / 2 / 3: tensar la ráfaga 30 / 24 / 18; la línea que te
sigue 40 / 34 / 28 y fija 22 / 18 / 15; la franja de la lluvia avisa 54 / 48 / 42 antes de la
primera flecha y llueve 42 tics; el barrido dura 110 tics, una flecha cada 6. Entre ataques espera
a 460 px a un lado y 60 arriba.

**Multijugador:** el servidor fija hacia dónde apunta el tiro marcado y de qué lado empieza el
barrido, y lo manda con el jefe; todas las flechas, las líneas y las franjas las crea solo el
servidor; el salto lo calcula cada máquina igual y el servidor lo corrige al mandar el jefe. La postura de los brazos,
la cuerda y la flecha montada las calcula cada cliente.

### Botín propio [hecho]

El dueño eligió el tramo de cuerda ("si el chainstring", 2026-12-18) entre tres opciones (el tramo
de cuerda, el carcaj, el manto de plumas). Es el **Chainstring**: accesorio para cualquier Tirador
(Archer, Pistolero y Energy Gunner), +6 % de daño a distancia y +4 % de crítico a distancia; al
recibir un golpe, tu siguiente disparo en 3 segundos es su tiro marcado: hace +50 % y, si es una
flecha o una bala, atraviesa a todos los enemigos (a cada uno una vez). Los cohetes, las llamas y
los disparos de energía solo se llevan el +50 %, para que sigan estallando donde chocan. Un
"disparo" es todo lo que suelta un uso en ese mismo momento (toda la ráfaga de una escopeta). Cae
como la hombrera y la esquirla: a cada jugador, en todos los modos, solo si peleó como Tirador.

- Archivos: `Content/Items/Accessories/Chainstring.cs` (los números),
  `Content/Players/ChainstringPlayer.cs` (la respuesta: la decide el cliente del propio jugador),
  `Content/Globals/ChainstringGlobalProjectile.cs` (marca el disparo al salir, le da el +50 % y la
  perforación, y manda la marca a los demás para que vean su estela violeta) y su icono en
  `tools/gen_accessories.ps1` (4 cuadros: una luz corre por la espiral, las puntas brillan). El
  icono se redibujó dos veces: un aro atravesado por un palo, luego un bichito con dos patas; ahora
  es una espiral de cadena con una cola larga.
- Prueba: `PrototypeFormsSourceSmokeTest` (sección 5) y `AccessorySourceSmokeTest` (pieza de jefe,
  sin receta).

## 6. La última forma [propuesta]

- **Invocador:** llena la pantalla de criaturas y azota con látigos de cadena. Se diseña después
  del Tirador.
