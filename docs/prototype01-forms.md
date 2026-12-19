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
  `Prototype01.OnSpawn` (Alma de Guerrero → `ai[0] = 1`; el resto, el 01 de siempre hasta que
  existan sus formas). El nombre del jefe cambia con la forma (`Prototype01.FormWarrior` en
  `en-US.hjson`).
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

## 4. Las otras tres formas [propuesta]

- **Mago:** flota, pone trampas de runas y lanza hechizos.
- **Tirador:** guarda distancia, dispara ráfagas y tiros marcados con una línea.
- **Invocador:** llena la pantalla de criaturas y azota con látigos de cadena.

Se diseñan después del Guerrero, cuando el dueño lo haya visto.
