# Prototype 01: cuatro jefes en uno (D-070)

Idea del dueño (2026-12-18): "que dependa de la persona que lo activa cambien su forma de patron y
sus ataques tambien y que tambien cambie visualmente como sus animaciones que se sienta que son 4
bosses en 1". Aceptó las siete propuestas con "sí a todo, empieza con el guerrero".

Marcas: **[hecho]** ya está en el código o el sprite; **[propuesta]** falta el sí del dueño.

> **Desde el 2026-12-25 manda la sección 8 (D-079):** otro dibujo, otro cuerpo, ataques nuevos y series
> fijas. Donde las secciones 3 a 6 hablen de arte (`gen_bosses.ps1`, brazos en hojas sueltas), de cómo se
> elige el ataque o de cuánto espera entre ataques, son historia. Los ataques, el daño, el botín y las
> entradas que describen siguen en el juego.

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

## 6. La forma INVOCADOR: el Recipiente del Látigo

**[hecho] 2026-12-18/19, sin jugar.** El dueño: "si el chainstring, haz los commits y sigue con el invocador";
la propuesta que aceptó: "llena la pantalla de criaturas y azota con látigos de cadena". Alma de
Invocador → `ai[0] = 4`. Nombre: "Prototype-01, Vessel of the Whip".
Código: `PrototypeSummonerForm.cs` (ataques, el brazo, la cadena del látigo eslabón a eslabón y el
garfio, que se dibujan en el código, y quién crea las criaturas) y tres proyectiles nuevos en
`Content/Projectiles/Bosses`: `PrototypeBoneHound` (el sabueso), `PrototypeBoneWing` (el ala) y
`PrototypeBoneTotem` (el tótem; dispara el `PrototypePlasmaBolt` de siempre). El chasquido usa el
`PrototypeBladeStrike` del Guerrero: hace daño a lo largo de la mitad exterior del látigo solo
mientras restalla. Arte: `tools/gen_bosses.ps1` (`Draw01Summoner`, `SummonerArm`, `SummonerHook`,
`BoneHound`, `BoneWing`, `BoneTotem`) → `Prototype01_Summoner.png` (+ `_Glow`, `_Phase3`,
`_Phase3_Glow`), `Prototype01_SummonerArm.png` (el brazo con el mango; la cadena se ata a 92 px del
hombro), `Prototype01_SummonerHook.png` (el garfio), cada uno con dos cuadros (normal y fase 3) y
su `_Glow`; las criaturas, con 8 cuadros (4 y los mismos 4 ardiendo) y su `_Glow`, se guardan junto
a sus clases. Para dibujar solo esta forma: `$env:ETERNIA_ONLY='Prototype01_Summoner'`. Pruebas:
`PrototypeFormsSourceSmokeTest.ps1` (sección 3d) y `BossSpriteSourceSmokeTest.ps1`.

Revisión del arte (D-030), 2026-12-19: las alas del ala de hueso eran de tela oscura y se leían
como aletas de pez; ahora la membrana cercana es de luz violeta y la lejana oscura. La llama del
tótem tapaba la cara del cráneo y parecía una copa; ahora el cráneo tiene cuencas, nariz y boca, y
la llama sale de la boca (20 px bajo la punta: de ahí salen sus disparos). El mango del garfio era
tan fino que el contorno se lo comía (una barra negra); se engrosó. El chasquido no lleva destello
blanco (solo chispas): tres latigazos seguidos en la fase 3 daban 4 destellos en un segundo, y la
regla es 3 como mucho; el destello lo da el aviso del garfio.

### Cómo se ve

Un domador de hueso, el que manda sobre la jauría:

- **El pecho es una jaula.** Las costillas son barrotes de hueso alrededor del núcleo, y entre
  ellos brillan las almas de las criaturas que aún no ha soltado. De ahí salen sus invocaciones.
- **El látigo:** un mango de hueso y un látigo de su propia cadena (D-056: nunca pierde las
  cadenas) que acaba en un garfio de hueso con una grieta violeta. El brazo y el látigo se dibujan
  en el código: el brazo gira desde el hombro y la cadena lo sigue con retraso, eslabón a eslabón,
  así que el látigo se echa atrás, restalla y cuelga de verdad.
- **El cuerpo:** un abrigo largo y pesado abierto por delante, con un cuello alto de púas de hueso
  detrás del cráneo; un cinto de cadena del que cuelgan tres amuletos de hueso; piernas abiertas,
  plantado; la otra mano alzada junto a la cabeza, abierta, con una runa encendida en la palma:
  el gesto de llamar.
- **Fase 3:** la jaula revienta (los barrotes rotos hacia fuera, encendidos), el abrigo queda
  corto y quemado, las púas del cuello arden y el fuego crece.

### Sus criaturas

Son de hueso, con un alma violeta dentro. No se matan: se esquivan, como los disparos de las otras
formas (si el dueño las quiere matables, es otro paso).

- **Sabueso de hueso:** sale del suelo en un círculo de runas (mientras sale no hace daño: es el
  aviso), corre por el suelo hacia ti, salta paredes y escalones, y cuando estás cerca se lanza
  contra ti. Dura 5 segundos y se deshace en huesos.
- **Ala de hueso:** un cráneo con alas. Sale de la jaula, te rodea girando (sin hacer daño), se
  pone blanca poco a poco (el aviso: un brillo que crece, no un parpadeo) y se lanza a través de ti.
- **Tótem:** una columna de vértebras con un cráneo en lo alto. Sale del suelo en una grieta de
  luz y te dispara durante 5 segundos (antes de cada disparo, la llama del cráneo crece). Luego se
  derrumba.

### Cómo pelea

Espera a media distancia y deja que pelee su jauría; se acerca solo para azotar.

| Ataque | Fases | Qué hace |
|---|---|---|
| **Jauría** | 1-3 | Alza la mano y la jaula brilla; 2 / 3 / 4 círculos marcan el suelo a tus lados y de cada uno sale un sabueso. Nunca más de 6 a la vez. |
| **Enjambre** | 1-3 | Abre la jaula y salen 4 / 6 / 8 alas que te rodean; una a una parpadean y se lanzan a través de ti. |
| **Latigazo** | 1-3 | Se acerca, echa el látigo atrás por encima de la cabeza (brilla el garfio) y lo restalla por delante. 1 / 2 / 3 latigazos. Desde la fase 2, cada chasquido **azuza a sus sabuesos**: los que estén vivos saltan hacia ti (el espejo de los látigos de Terraria, que mandan a tus invocaciones). |
| **Tótem** | 2-3 | Azota el suelo y un tótem (dos en la fase 3) sale del suelo cerca de ti. Nunca más de 3 a la vez. |
| **Descarga del núcleo** | 3 | La de siempre (la ventana del Pistolero), el látigo colgando. |
| **La Legión** | 3 | Se eleva y la jaula se abre del todo: tres oleadas, cada una con un sabueso por cada lado de la pantalla y dos alas. Acaba con un chasquido. |

Daño (antes del 0,75 del 01 y del extra de Experto): látigo 26, sabueso 18, ala 18, disparo del
tótem 16.

Tiempos (60 tics = 1 segundo), por fase 1 / 2 / 3: echar el látigo atrás 28 / 22 / 16 (el garfio
brilla 8 tics antes), y 14 para los latigazos siguientes; el garfio restalla 15 tics después. Los
sabuesos salen del suelo en 36 tics y viven 300; las alas salen una cada 4 tics y la primera se
lanza a los 80, las demás cada 14 / 12 / 10, cada una avisando 18 tics antes. El tótem tarda 40 en
salir y dispara 6 veces, una cada 54 tics (44 si arde). La Legión: tres oleadas cada 40 tics. Entre
ataques espera a 330 px a un lado y 130 arriba.

**Multijugador:** el servidor crea todas las criaturas y elige a quién persiguen; el látigo se
calcula en cada máquina con la acción, el paso y el reloj del jefe; la orden de azuzar viaja en
el propio sabueso; los disparos del tótem los crea solo la copia del servidor.

### Botín propio [hecho 2026-12-19, sin jugar]

El dueño eligió el garfio ("el garfio del látigo", 2026-12-19) entre tres opciones (las otras
tres formas dan una pieza de su propio cuerpo, para cualquier subclase de su clase, con una
respuesta al recibir un golpe). Es el **Whipclaw** (en inglés "garra de látigo"; "hook" en
Terraria se confunde con los ganchos de escalar): accesorio para cualquier Invocador (Necromancer,
Advanced Summoner, Beast Tamer y Tech Summoner), +6 % de daño de invocación (las invocaciones no
tienen crítico que sumar); al recibir un golpe, durante 3 segundos todo lo que hace daño de
invocación (esbirros, centinelas y látigos) hace +50 %. A diferencia de la hombrera y el
Chainstring, no se gasta en el primer golpe: dura los 3 segundos enteros (las invocaciones pegan
muchas veces y poco cada vez). Otro golpe mientras dura solo vuelve a poner los 3 segundos; no se
suma. Mientras dura, de cada invocación tuya suben motas violetas. Cae como las otras piezas: a
cada jugador, en todos los modos, solo si peleó como Invocador.

- Archivos: `Content/Items/Accessories/Whipclaw.cs` (los números),
  `Content/Players/WhipclawPlayer.cs` (la respuesta: la decide el cliente del propio jugador, que
  es quien calcula los golpes de sus invocaciones) y su icono en `tools/gen_accessories.ps1`
  (4 cuadros: una luz sube por la grieta, la punta brilla). El primer dibujo tapaba el aro con el
  pie de la garra (se leía como un pie oscuro) y un eslabón colgando se veía como una mancha; ahora
  la garra empieza más arriba y el aro enseña su hueco.
- Prueba: `PrototypeFormsSourceSmokeTest` (sección 5) y `AccessorySourceSmokeTest` (pieza de jefe,
  sin receta).

Las tres opciones que se propusieron:

1. **El garfio del látigo (el elegido):** +6 % de daño de invocación; al recibir un golpe, tus invocaciones
   hacen +50 % durante 3 segundos (el jefe azuza a su jauría con el látigo; tú, con tu dolor).
2. **El relicario-jaula** (una jaula de costillas pequeña con un alma dentro): +6 % de daño de
   invocación; al recibir un golpe, sale de ti un ala de hueso que se lanza contra el enemigo más
   cercano (una por golpe, como mucho una cada 3 segundos).
3. **El collar de púas:** +4 % de daño de invocación y +1 de defensa por cada invocación activa
   (hasta +5); al recibir un golpe, tus invocaciones vuelven a ti y se lanzan juntas contra quien
   te golpeó.

## 7. La entrada de cada forma (D-071) [hecho 2026-12-19, sin jugar]

Idea del dueño (2026-12-19): "cuando ocupes el invocador del prototipo 1 tenga una animacion
especial dependiendo la soul que tengas para que se sienta unico". Eligió "las dos partes", el
nombre "en grande" y "unos 4 s, te mueves".

Dura **4 segundos** (240 ticks). Te puedes mover; el jefe no pega (sin daño por contacto) y no
recibe daño. Su objetivo es quien lo invocó hasta que termina. Sin Alma de clase, la entrada de
siempre (sube sobre ti y ruge).

**1. El ritual (1 s, igual en las cuatro, en el color de tu Alma).** Levantas la mano vacía; el
Corrupted Soul Core sube de ella y se queda flotando sobre tu cabeza; tu Alma sale de ti en
partículas y entra en él; se llena, brilla (un destello y un anillo) y sale disparado al cielo
dejando una estela. El objeto ya no ruge al usarlo: el ritual tiene sus sonidos y el jefe ruge al
final. Mientras dura, el jefe está escondido (no se dibuja, no da luz).

**2. La llegada (cada forma la suya; "delante" = hacia donde mirabas).**

- **Guerrero** (rehecha el 2026-12-19; el dueño, tras verla: "la espada que cae del cielo has que
  sea la misma que tiene la mano y has que su animacion sea mas amenazante algo que infunda temor y
  haz su animacion mas exagerada"): el mundo se oscurece (tú sigues iluminado) y late un corazón,
  cada vez más rápido. **Su propia espada** (la misma textura de la mano, al doble de tamaño) baja
  del cielo hacia una marca en el suelo (un hilo de luz y anillos que se cierran), se queda colgada
  temblando con rayos hacia el suelo, retrocede y se lanza: se entierra con el único destello de la
  entrada, un golpe de cámara fuerte, rocas y grietas brillantes. El 01 cae sobre la empuñadura, la
  agarra (desde ahí la mano sostiene esa misma espada), la arranca del suelo, la pasa por encima de
  tu cabeza y ruge con su nombre; la hoja arde hasta volver a su tamaño y la oscuridad se levanta.
  Lo que queda bajo tierra no se dibuja.
- **Mago:** se abre un círculo de runas azul en el aire delante de ti (dos anillos que giran, una
  estrella de seis puntas y ocho runas). Doce páginas entran girando en remolino; el 01 se forma
  dentro; su corona se enciende (un destello) y el círculo se cierra.
- **Tirador:** una flecha de luz verde baja en diagonal y se clava a tus pies (es un aviso: no
  hace daño). Lejos y en lo alto se ve al 01 con el arco levantado; llega de un salto en arco y
  aterriza con un anillo.
- **Invocador:** se abren tres círculos de runas morados en el suelo, a tu alrededor; de cada uno
  sale un sabueso de hueso (solo se ve la parte que ya salió del suelo). Levantan la cabeza y
  aúllan, y se deshacen en humo y huesos. Más allá se abre un círculo grande; el 01 sube de él y
  da un chasquido de látigo (el movimiento de su latigazo, sin daño). Los sabuesos solo se
  dibujan: no son criaturas, no pegan ni se pueden golpear.

**3. Su nombre en grande (2,5 s).** "PROTOTYPE-01" en letras grandes en el centro de la pantalla,
una línea del color de tu Alma y debajo lo que es: "VESSEL OF THE BLADE / TOME / BOW / WHIP".
Lo ve cada jugador que esté cerca de la entrada.

**Multijugador.** Todo sale del reloj del jefe y del sitio donde estaba quien lo invocó al
empezar; los dos viajan con el estado de la pelea (`SendExtraAI`), así que todos ven la misma
entrada. Lo visual (partículas, el nombre) solo en los clientes. Riesgo conocido: los otros
jugadores pueden ver el núcleo en la mano de quien lo invoca y oír su rugido (el objeto se
esconde y calla solo en el cliente de quien lo usa).

**Reglas:** solo sonidos de vanilla; como mucho un destello propio por forma, más el del ritual
(máximo 3 por segundo).

- Archivos: `PrototypeForm.cs` (el ritual, `Arrive`, `DrawEntrance` y los ganchos de cada forma:
  `ArrivalCenter`, `ArrivalAlpha`, `ArrivalEffects`, `DrawArrival`, `SoulColour`),
  `PrototypeBoss.cs` (`DoArrival`, `Arriving`, el sitio sincronizado y el dibujo), la sección
  "The entrance (D-071)" de cada forma, `Content/UI/PrototypeTitleUI.cs` (el nombre) y
  `CorruptedSoulCore.cs` (mano vacía y sin rugido con un Alma de clase).
- Prueba: `tests/PrototypeEntranceSourceSmokeTest.ps1`.

## 8. La segunda vuelta: cuerpo, series y ataques nuevos (D-079) [hecho 2026-12-25, sin jugar]

El dueño: "primero que todo mejora el boss prototipo 1, en cuestion de patron de ataques y diseño y todo".

**Lo que fallaba (D-030):** era un muñeco de papel (un dibujo de frente que se deslizaba); las cuatro formas
eran el mismo cuerpo morado con otra ropa; el ataque salía al azar, sin ritmo ni momento para pegar; y la
fase 3 era lo mismo más rápido.

### El cuerpo

- **Un esqueleto de piezas** (`PrototypeRig.cs`): cabeza, pecho, cadera, brazos, antebrazos, muslos,
  espinillas y tela. Cada golpe tiene su postura (se encoge, se lanza, se arrodilla, da la vuelta), el
  peso se nota al frenar y la tela y las cadenas llegan tarde. Se calcula igual en todas las pantallas.
- **Mira hacia ti**, girado tres cuartos, y mide 344x384 por fotograma. La zona de golpe no cambia (D-058).
- **Dibujos:** `node tools/gen_prototype.js [forma]`; una forma por archivo en `tools/prototype/`
  (`warrior`, `mage`, `ranger`, `summoner`, `chained`), las piezas comunes en `kit.js` y las cabezas en
  `icons.js`. `--out <carpeta>` lo escribe fuera del mod, para verlo antes. Salen: el cuerpo armado
  (`Prototype01_<Forma>.png`, para el Códice, la muerte y la estela), sus piezas (`…Parts.png`), el
  arma, los disparos con dibujo propio y la cabeza de cada una. `gen_bosses.ps1` ya no toca al 01.

| Forma | Silueta | Tela | Cabeza |
|---|---|---|---|
| Encadenado (sin Alma) | flaco, manos con garras, cadenas al cielo | morada, hecha jirones | corona rota |
| La Espada | ancho, hombrera enorme, mandoble | roja | casco con cuernos |
| El Tomo | sin piernas, túnica que se deshace en letras | azul con oro | mitra alta y cuello de plumas |
| El Arco | delgado, carcaj, piernas largas | verde con cuero | capucha |
| El Látigo | encorvado, costillas como jaula, hombro de calavera | pieles y morado | cráneo con astas |

### El ritmo: series y descansos

Cada fase es una **partitura**: tres series de ataques que se tocan siempre en el mismo orden. Al acabar cada
serie viene **el descanso**, el momento de pegar: defensa 0 y el núcleo al aire. En las fases 1 y 2 sus
cadenas bajan del cielo y lo cuelgan (112 y 92 tics); en la 3 ya no tiene cadenas y se dobla, agotado
(88 tics). En **negrita**, los ataques nuevos.

| Forma | Fase 1 | Fase 2 | Fase 3 |
|---|---|---|---|
| Encadenado | Latigazo, Ráfaga · Embestida, Latigazo · **Péndulo**, Ráfaga | **Péndulo**, Fuego del alma · Latigazo, Embestida, Ráfaga · Lanza, **Péndulo**, Latigazo | **Caída libre**, Latigazo · Embestida, Ráfaga, **Caída libre** · Fuego del alma, Lanza, Descarga |
| La Espada | Tajo, Estocada · Meteoro, Tajo · Estocada, Meteoro | Tajo, **Espada lanzada**, Estocada · Meteoro, Torbellino · Estocada, Tajo, **Espada lanzada** | **La corte**, Estocada, Tajo · Meteoro, Torbellino, **Espada lanzada** · Ejecución, Descarga |
| El Tomo | Runas, Orbes · Parpadeo, Runas · Orbes, Parpadeo | Rayo, Parpadeo, Runas · **El espejo**, Orbes · Runas, Orbes, Rayo | **La esfera**, Orbes · Rayo, **El espejo**, Runas · Parpadeo, Lluvia de estrellas, Descarga |
| El Arco | Ráfaga, Tiro marcado · Lluvia, Ráfaga · Salto atrás, Tiro marcado | **La voltereta**, Ráfaga · Tiro marcado, Salto atrás, Lluvia · Ráfaga, **La voltereta**, Tiro marcado | **La larga noche**, Ráfaga · **La voltereta**, Salto atrás, Tiro marcado · Lluvia, Barrido, Descarga |
| El Látigo | Jauría, Latigazo · Enjambre, Latigazo · Jauría, Enjambre | Tótem, **El garfio** · Jauría, Latigazo, Enjambre · **El garfio**, Tótem, Latigazo | **La jaula**, Latigazo · Jauría, **El garfio**, Enjambre · Legión, **El garfio**, Descarga |

### Los ataques nuevos

| Ataque | Qué hace | Cómo se esquiva |
|---|---|---|
| **Péndulo** | Las cadenas lo suben a un lado, el arco se marca en el aire y se columpia a través de ti. | En las puntas está alto: pasa por debajo. |
| **Caída libre** | Salta, marca la línea y cae con una onda; tres veces. | Sal de la línea y salta la onda. |
| **Espada lanzada** | Lanza el mandoble girando por una línea, atado a su cadena; se queda cortando y vuelve. | Apártate de la línea, también a la vuelta. |
| **La corte** | Seis espadas más en círculo a tu alrededor (`PrototypeCourtSword`) cruzan una por una mientras él sigue peleando. | Cada una marca su línea y brilla antes de salir. |
| **El espejo** | Vuelve siendo tres; cada uno marca una línea y lanza tres orbes. | Solo el de verdad recibe daño. |
| **La esfera** | Un reloj de magia en el cielo; con cada latido suben columnas, y al siguiente, en los huecos. | Paso, espera, paso. |
| **La voltereta** | Salta por encima de ti plantando flechas (`PrototypePlantedArrow`); luego saltan hacia ti en ese orden. | Aléjate de la fila y muévete a su ritmo. |
| **La larga noche** | Oscurece y desaparece; sus tiros salen de la oscuridad por líneas, y al final cae del cielo. | Cada línea se fija antes del tiro. |
| **El garfio** | El látigo vuela recto, se clava detrás de ti y él se jala por su cadena; al caer, sus sabuesos saltan. | Sal de la línea marcada. |
| **La jaula** | Un anillo de costillas (`PrototypeCageRib`) se cierra; tres veces, con la salida al otro lado. | Sal por las dos costillas blancas. |

Daño de lo nuevo (antes del 0,75 y del extra de Experto): espada de la corte 22, costilla 24; el resto usa
el del arma o disparo de su forma. La vida, las fases (70 % y 35 %), el botín y las entradas no cambian.

**Multijugador:** el servidor lleva la partitura y crea los disparos; la acción, su paso, el reloj y el
lugar de la serie viajan con el jefe. **Sin comprobar con dos jugadores.**

**Pruebas:** `PrototypeRigSourceSmokeTest` (nueva: el esqueleto del código y el del dibujo son el mismo,
las cinco formas con todas sus piezas, partitura y descanso), `PrototypeFormsSourceSmokeTest` (partituras,
servidor, daños) y `BossSpriteSourceSmokeTest` (tamaños, piezas, cinco cabezas distintas).

**Detalles que quedan:** el paño de delante del Tomo se va hacia delante al frenar; en los Orbes su mano libre
le tapa un poco la cara; la espada lanzada atraviesa el suelo; la entrada del Arco queda algo quieta tras
el salto.
