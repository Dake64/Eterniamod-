# Tech Summoner: ASSEMBLE (diseño, 2026-12-09)

Diseñado con el dueño en tres rondas de `/grill-me` ("si a todo" en la segunda y la tercera; la Q
es idea suya). Decisión: **D-054**. Entra en la 0.10 (sin publicar): con él, el Invocador sale
completo.

## 0. Por qué se rehace

- **Antes:** el **Power Core** se cargaba solo con el tiempo (más rápido con drones fuera) y,
  cargado, ya daba daño y defensa sin hacer nada. La Q era el **OVERDRIVE PROTOCOL**: 5 s de +25 %
  de daño de invocación y +15 de defensa. Es "un rato de más daño" (D-010, D-016) y se pisa con la
  Ascensión del Advanced Summoner, que también hace pegar más a las invocaciones.
- Cuatro nodos de su rama daban "crítico de invocación", que las invocaciones no usan: no hacían
  nada (D-012). Tenía 11 nodos, un set (Exoframe) y dos accesorios; su arsenal no se midió contra
  vanilla.
- **La idea del dueño:** "me gustaría que la Q hiciera que tus robots se peguen a tu cuerpo y te
  den una armadura y un arma especial, pero me gustaría que sea diferente para cada invocación".

## 1. Las reglas

1. **Los drones se FABRICAN** (D-014, se queda): forjas las piezas (Drone Chassis, Servo Core,
   Command Chip) con la chatarra tech del mundo y montas cada dron. Siete kits: los seis de hoy y
   uno nuevo tras Plantera (regla 9). Ninguno se encuentra.
2. **La barra es de CHATARRA (SCRAP).** Cuando tus drones dañan o destruyen enemigos, les arrancan
   **piezas** que caen al suelo. Las recoges **pasando por encima** y cada una llena la barra. Una
   presa que muere suelta más. Las piezas son **solo tuyas** (en multijugador cada uno ve y recoge
   las suyas) y desaparecen a los pocos segundos. Sin combate, la barra no baja: la chatarra es
   tuya, pero no se llena sola.
3. **La Q es ASSEMBLE** (con la barra llena y al menos un dron fuera): tus drones **vuelan hasta ti
   y se te pegan al cuerpo** (hombros, espalda, brazo). Mientras dura el traje, no pelean solos:
   **eres tú** el que pelea.
4. **El traje es el del tipo de dron que más tienes fuera** (empate: el más avanzado). Cada tipo da
   **su arma** y **lo propio de su armadura** (sección 2).
5. **El arma la disparas tú:** con el traje puesto, tu clic dispara el arma del traje hacia el
   cursor; lo que tenías en la mano queda guardado hasta que el traje se suelta. Es daño de
   invocación.
6. **Las placas:** el traje tiene una **barra de placas** que recibe los golpes antes que tú.
   Cuantos más drones lleves pegados, más gruesa. Si se rompe, los drones **caen al suelo echando
   chispas** y tardan **5 s en reiniciarse** antes de volver a pelear (el castigo, como el desmayo
   del Beast Tamer).
7. **Soltarlo:** el traje acaba al acabarse su tiempo, al romperse las placas o **pulsando la Q otra
   vez** (los drones se sueltan y vuelven a pelear). Después, la Q **descansa** y la barra empieza
   en 0.
8. **El dibujo:** los propios drones se ven pegados a tu cuerpo, con un brillo de su color, y el
   arma en tu brazo. Cada tipo se ve distinto porque son sus drones.
9. **Un dron nuevo:** el **Missile Drone**, tras Plantera (entre el Rail y el Omega): misiles que
   persiguen al enemigo.

## 2. Los siete trajes

| Dron | Etapa | Arma del traje | Lo propio de su armadura |
|---|---|---|---|
| **Scout** | inicio | **bláster de brazo**: tiros firmes que buscan un poco | ligera: corres y saltas más |
| **Repeater** | antes del Muro | **minigun de brazo**: una lluvia de balas que acelera | se recarga rápido: más chatarra por pieza |
| **Tesla** | lo mejor antes del Muro | **guantelete Tesla**: un rayo que salta entre 4 enemigos y los electrocuta | quien te golpea recibe una descarga |
| **Plasma** | inicio de hardmode | **cañón de plasma**: bolas lentas que explotan y queman | placas al rojo: queman al que te toca |
| **Rail** | tras los mecánicos | **brazo railgun**: cargas y disparas un rayo que atraviesa toda la fila | la más pesada: placas más gruesas, vas más lento |
| **Missile** (nuevo) | tras Plantera | **lanzamisiles de hombro**: una salva de misiles que buscan | sus explosiones empujan a los que te rodean |
| **Omega** | tras Moon Lord | **matriz Omega**: hombreras y brazo, una ráfaga que atraviesa y electrocuta | la completa: placas gruesas y más velocidad |

## 3. Los escalones (crecen con el mundo)

| Escalón | Cuándo | Qué cambia |
|---|---|---|
| **I** | Al despertar (el Muro) | El traje del tipo que más tienes |
| **II** | Muere **Plantera** | El **segundo** tipo que más tienes se suma como **torreta en el hombro** que dispara sola; el traje dura más y la Q descansa menos |
| **III** | Muere el **Moon Lord** | **Todos** los tipos que tienes fuera se suman, cada uno con su torreta y lo propio de su armadura |

## 4. Lo demás (decidido por Claude, el dueño: "si a todo")

- La Q no hace nada sin drones fuera (la barra no se gasta; un aviso dice que despliegues uno).
- Tu látigo sigue igual fuera del traje (marca y da su bono a los drones).
- **Se van** el Power Core, su daño y defensa por estar cargado, y el OVERDRIVE PROTOCOL. Lo que
  colgaba de ellos (el tónico Overdrive Draught, la Eternal Crown, los pactos, los escalones) pasa
  a la chatarra y al traje.
- Duración, descanso, grosor de las placas, chatarra por pieza y daño de las armas: los fija la
  simulación (paso 9). **Cifras de partida:** el traje dura 10 / 12 / 14 s según el escalón y la
  Q descansa 15 / 12 / 10 s; las placas, un 10 % de tu vida máxima por hueco de dron pegado; la barra se
  llena con unas 20 piezas.

## 5. Multijugador

- La barra y las piezas viven en el cliente de su dueño (nada viaja: son solo suyas).
- **El traje lo ven todos:** el estado (tipo, tiempo) viaja con cada dron, como la forma del Beast
  Tamer viaja con la criatura; las balas del arma son proyectiles normales (el juego las envía).
- Las placas las decide el cliente del dueño, que es el que recibe los golpes (D-038).

## 6. Equipo y rama (se proponen en su paso)

- **La rama Tech:** 19 nodos y su keystone, como las demás; un bono simple para cualquier
  Invocador (nada de crítico) y un giro de la chatarra, las placas o el traje para el Tech
  Summoner; cuatro huecos solo suyos (nodos 3, 8, 13 y 18). Los 11 nodos viejos devuelven sus
  puntos.
- **Tres armaduras**, una por parte del oficio, con el bono de set solo para el Tech Summoner (el
  Exoframe se rehace).
- **Una familia de accesorios que se funde** (D-032), que con la Eternal Crown acaba en un pacto
  propio (no se lleva con los otros dos).

## 7. Los pasos

1. **La chatarra y ASSEMBLE:** la barra SCRAP y las piezas, la Q que te pega los drones, las
   placas, el arma que disparas (al principio, el disparo de su dron), soltarlo, el descanso y el
   castigo de reinicio. Se van el Power Core y el Overdrive.
2. **Los siete trajes:** las siete armas, lo propio de cada armadura y el dibujo de los drones
   pegados a tu cuerpo.
3. **El Missile Drone:** el kit, el dron y su arte.
4. **Los escalones:** la torreta del hombro (Plantera), todos los tipos (Moon Lord) y la ceremonia
   del Despertar.
5. **La rama Tech:** 19 nodos y la keystone.
6. **Las armaduras.**
7. **Los accesorios.**
8. **El balance contra vanilla:** los drones por hueco, las armas del traje y los látigos.
9. **La simulación** (`tools/sim_tech_assemble.ps1`).
10. **La guía** (español e inglés), los textos, y marcarla terminada (`ReleaseState`).

El dueño: un commit por paso sin preguntar cada vez; nunca push. Al final, Claude explica lo que
decidió y da los pasos para probarlo.

## 8. Riesgos técnicos

- **Bloquear lo que tienes en la mano** mientras llevas el traje y disparar con tu clic: hay que
  confirmar en el `tModLoader.dll` los ganchos (`ModPlayer.CanUseItem` y la entrada del ratón).
- **Las placas** absorben el golpe antes que la vida: confirmar cómo se modifica el golpe en
  1.4.4.9 (`ModifyHurt` y `HurtModifiers`).
- **Los drones pegados** se dibujan sobre el jugador en los demás clientes: su estado tiene que
  viajar con el dron.

## 9. Lo que se programó

(Se va llenando paso a paso.)

### Paso 1 — La chatarra y ASSEMBLE (2026-12-09)

- **Las cifras, en un solo sitio:** `Content/Tech/AssembleRules.cs` (D-040). Barra de 100; cada
  pieza da 5 (20 piezas la llenan). Un disparo de dron suelta una pieza el 30 % de las veces y 3
  si el enemigo muere (no los muñecos, los bichos ni los de estatua). Una pieza dura 8 s en el
  suelo (parpadea el último segundo y medio); a menos de 120 px vuela hacia ti, como los objetos;
  hay 60 como mucho (se va la más vieja).
- **La chatarra es tuya:** `Content/Tech/ScrapSystem.cs` la guarda, la mueve (cae, rebota y se
  para en el suelo) y la dibuja solo en tu cliente; nada viaja por red. Su dibujo:
  `Content/Tech/ScrapPiece.png` (3 piezas: un tornillo, un engranaje, una placa doblada; de
  `tools/gen_summons.ps1`). Dentro del traje no sale chatarra ni se recoge.
- **La Q (ASSEMBLE)** con la barra llena y al menos un dron fuera (si no, avisa "No drone is
  out: deploy one first" y no gasta nada): cada dron vuela a su sitio del cuerpo (hombros,
  caderas, pecho, piernas, encima de la cabeza; 8 sitios) y se queda pegado, a 0,7 de tamaño. El
  traje es el del dron del que tienes más (empate: el más avanzado, `SuitRank`: Scout 1,
  Repeater 2, Tesla 3, Plasma 4, Rail 5, Omega 7; el 6 queda para el Missile del paso 3). Hoy el
  traje solo se elige: su arma y su armadura propias llegan en el paso 2.
- **El traje:** dura 10 s en todos los escalones (paso 9; antes 10 / 12 / 14). Con tu clic, cada dron pegado
  dispara SU disparo al cursor, 1,5 veces más rápido que suelto, y la mano espera (no se usa
  ningún arma, ni pico, ni bloque; las pociones sí). Te giras hacia el cursor al disparar.
- **Las placas:** 10 % de tu vida máxima por cada hueco de dron pegado (por dron hasta la D-091). Un golpe que cabe entero en las
  placas se esquiva (`ConsumableDodge`: no pierdes vida, te da los frames de inmunidad de
  siempre y suena a metal); uno más grande pasa con menos fuerza (`ModifyHurtInfo`) y las rompe
  cuando de verdad te pega (`OnHurt`: si un Cinturón Negro te salva, siguen ahí). Rotas: "PLATES
  BROKEN!", los drones caen echando chispas y se reinician 5 s (no disparan ni se cuentan para otra Q).
- **Soltar y descansar:** la Q otra vez te quita el traje. Al acabar (por tiempo, por la Q, por
  placas o al morir), la Q descansa 15 s en todos los escalones (paso 9; antes 15 / 12 / 10); nunca
  menos de 5.
- **La barra** (`TechSummonerUI`, la única: se quitó la de `SubclassResourceUI`, que salía encima):
  SCRAP; llena, ASSEMBLE READY o el descanso que queda; en el traje, PLATES y los segundos.
- **Multijugador:** cada dron lleva su estado (pegado, su sitio y el reinicio) en `SendExtraAI`, así
  que todos ven el traje; la barra, la chatarra, el reloj del traje y las placas viven en el cliente
  del dueño. Sin probar con dos clientes.
- **Lo que dependía del Power Core**, ya en la chatarra y el traje (hasta que lleguen sus pasos):
  Capacitor Bank (chatarra +30 %), Fusion Capacitor (+60 % y el traje 4 s más), Reactive Plating
  (+10 defensa y placas +20 %), el set Exoframe (+60 % y placas +20 %), la Corona y los dos pactos
  (+30 % y placas +10 %), el tónico Overdrive Draught (+50 % y 3 s más; el nombre se queda para no
  romper las partidas guardadas), los escalones de cada jefe (chatarra +20 % por escalón, placas y
  arma +10 %), y los nodos viejos: Tech Protocol (+50 % por pieza), War Machine (arma +20 %),
  Overclocked Core (traje 3 s más) y Nanoswarm (arma +25 %). Combat Protocol ya no endurece nada:
  hace lo que dice su carta. Sus textos, el Despertar y el panel del Alma dicen todo esto.
- **Pruebas:** `TechSummonerSourceSmokeTest` reescrita (las reglas, la chatarra local, la Q, las
  placas, soltar, el clic, los drones pegados) y las que vigilaban el Power Core apuntan a los
  ganchos nuevos. 197/197.

### Paso 2 — Los siete trajes (2026-12-09)

Seis programados (el Missile llega con su dron en el paso 3; `SuitKind` ya lo tiene, rango 6).

- **El arma, en un solo sitio:** `Content/Tech/SuitWeapon.cs`. Dispara desde el brazo (el dron
  del sitio 0, que es siempre uno del tipo del traje) hacia el cursor. **Su fuerza es la de toda
  la flota:** el daño por segundo de cada dron pegado (lo que haría solo), por `SuitPower` (x1,1 antes de Plantera y x1,3 desde Plantera; x1,5 hasta el paso 9) y
  por los bonos del traje; cada disparo lleva la parte de segundo que le toca (`ShotSeconds`). Así
  cuentan todos los drones, sean del tipo que sean. Los drones pegados ya no disparan solos.
- **Las armas** (cadencia en ticks, de `AssembleRules`):

  | Traje | Arma | Cómo |
  |---|---|---|
  | Scout | bláster (`SuitBolt`) | cada 12; tuerce un poco hacia el enemigo más cercano por delante |
  | Repeater | minigun (`SuitBolt`) | gira mientras mantienes: de cada 12 a cada 4 en 1,5 s; se paga como si fuera cada 5 |
  | Tesla | guantelete (`TeslaArc`) | cada 24; salta a 4 enemigos (a 320 px del último) y electrifica (-8 defensa) |
  | Plasma | cañón (`PlasmaOrb`) | cada 36; bola lenta que estalla (120 px) al tocar, en pared o al segundo; quema 3 s |
  | Rail | brazo railgun (`RailBeam`) | mantienes 50 ticks y dispara solo; atraviesa toda la fila; paga +15 % |
  | Omega | matriz (`SuitBolt`) | ráfagas de 3 cada 30 (4 ticks entre tiros); cada tiro atraviesa 3 y electrifica |

- **La armadura de cada traje:** Scout ligera (placas -20 %, +25 % de velocidad, salto +1,5);
  Repeater recoge chatarra dentro del traje (solo de sus balas) y cada pieza da 1,5 veces; Tesla
  descarga y Plasma quema **al que te golpea con su cuerpo** (`ModifyHitByNPC` guarda quién; el
  arco o un estallido con el 75 % de un disparo, como mucho cada 30 ticks, tanto si el golpe lo
  paran las placas como si pasa); Rail placas +50 % y -15 % de velocidad; Omega placas +30 % y
  +15 % de velocidad. Las placas nunca bajan del 20 % de lo normal.
- **El dibujo:** cada dron pegado lleva detrás un brillo de su color (`AssembleRules.SuitColor`);
  el del brazo apunta al cursor mientras disparas (solo lo ve su dueño; los demás lo ven de
  frente). La barra dice el traje y los segundos, y con el Rail lo que lleva de carga. Al
  ponértelo sale "ASSEMBLE: TESLA!" (o el que sea).
- **Arte:** cuatro hojas nuevas de 4 cuadros en `tools/gen_summons.ps1` (`SuitBolt`, `TeslaArc`,
  `PlasmaOrb`, `RailBeam`), casi blancas donde el código las tiñe; entran en
  `ProjectileSpriteSourceSmokeTest` (los dardos, en su lista de dardos).
- **Pruebas:** `TechSummonerSourceSmokeTest` vigila los tipos, las armas, los proyectiles (daño de
  invocación y `MinionShot`) y los regalos de cada armadura. 197/197.

### Paso 3 — El Missile Drone (2026-12-09)

- **El kit:** `MissileDroneKit` (54 de daño, rareza Lime, 15 de maná). Receta: 5 chasis, 4 servos,
  4 chips, 10 baterías, 8 lingotes de clorofita y **6 de ectoplasma** (lo que lo deja tras
  Plantera), en el yunque de mithril.
- **El dron:** `MissileDrone`, un misil cada 52 ticks (unos 62 de daño por segundo a un solo
  enemigo, más la explosión: entre el Rail, 46, y el Omega, 160; lo ajusta el paso 8).
- **El misil:** `DroneMissile`. Sale lento y acelera hasta 15; busca al enemigo más cercano a 480 px
  (`CanBeChasedBy`), girando un 12 % por tick. Explota al tocar a un enemigo o una pared, o al
  acabar su vuelo: 64 px el del dron, 96 el del traje. **Toda explosión empuja hacia fuera**
  (`HitDirectionOverride`: lejos del centro, venga de donde venga el misil). Sus misiles sueltan
  chatarra como los rayos de los drones (los del traje no).
- **El traje:** lanzamisiles de **hombro** (sale del sitio 2 del cuerpo,
  `AssembleRules.ShoulderOffset`): un abanico de 3 misiles cada 45 ticks que buscan cada uno su
  enemigo. **Su armadura:** cuando algo te golpea con su cuerpo, las placas estallan a tu
  alrededor (220 px) con el 75 % de un misil y **empujan lejos** a todo lo que te rodea (empuje 11);
  como las demás respuestas, como mucho cada 30 ticks.
- **Multijugador:** la explosión de un misil (y la de la bola de plasma) se ve también en la
  pantalla de los demás: el que no la causó la descubre por `ai[1]` y la dibuja con su tamaño.
- **Arte:** `gen_summons.ps1` dibuja el dron (casco oliva, un portamisiles con dos misiles de punta
  naranja) y el cohete (nariz naranja, cuerpo con banda, aletas y llama de 4 cuadros);
  `gen_items.ps1`, el icono del kit (paleta "Missile"). El revisor no da avisos.
- **Textos:** el kit, el dron y el misil en `en-US.hjson`.

### Paso 4 — Los escalones (2026-12-09)

- **Qué tipos se suman:** al pulsar la Q se ordenan los tipos de dron que tienes fuera (el que más,
  primero; empate, el más avanzado). El primero es el traje. **Tras Plantera** el segundo se suma
  como **torreta**; **tras el Moon Lord**, todos los demás (`AssembleRules.TurretKinds`). En el
  cuerpo van primero los drones del traje (el brazo), luego los de las torretas (los hombros),
  luego el resto.
- **La torreta:** dispara sola el arma de su tipo (bláster, minigun, arco Tesla, bola de plasma,
  rayo Rail, misil u Omega) desde su propio dron, al enemigo más cercano a 640 px **que pueda ver**
  (`Collision.CanHitLine`); si no hay ninguno, vuelve a mirar en 10 ticks. Su fuerza: la **mitad**
  (`TurretShare`) del daño por segundo de los drones de su tipo, **encima** del arma del traje (que
  ya lleva a toda la flota). Cadencia propia (`TurretCadence`): Scout 20, Repeater 8, Tesla 30,
  Plasma 40, Rail 60, Missile 30, Omega 15 ticks.
- **Tras el Moon Lord, también su armadura** (`Wears`): las placas suman lo de cada tipo (nunca
  bajan del 20 %), la velocidad también, el salto del Scout, la chatarra del Repeater, y al
  golpearte con el cuerpo responden **todas** (Tesla, Plasma y Missile a la vez, con una sola
  espera de 30 ticks).
- **Lo que ya había:** el traje dura 10 / 12 / 14 s y la Q descansa 15 / 12 / 10 s; la chatarra
  llena un 20 / 40 % más rápido, las placas y el arma un 10 / 20 % más (`MechanicTierPlayer`).
- **Lo que ves:** "ASSEMBLE: TESLA +2!" dice cuántas torretas llevas; la barra también ("Tesla +2
  12s"); cada torreta destella con su color al disparar.
- **El Despertar:** el texto dice que el traje es el de tu dron más numeroso, con arma y armadura
  de cada tipo; Plantera anuncia "THE SHOULDER TURRET" y el Moon Lord "THE FULL ARSENAL" (antes,
  "THE SUIT HARDENS / PERFECTED").

### Paso 5 — La rama Tech (2026-12-10)

- **Diecinueve nodos y la keystone**, en una cadena, con los costes de las ramas Beast y Fusion
  (1, 1, 2, 2, 3, 3, 3, 4, 4, 4, 5, 5, 5, 6, 6, 6, 7, 7, 7). Cada uno da un bono simple a cualquier
  Invocador (el mismo molde que las otras dos: daño, velocidad de látigo, alcance, empuje, torreta,
  vida, penetración, defensa; **nunca crítico ni huecos**) y una vuelta al Tech Summoner. Las
  cifras, en `AssembleRules` (sección "Tech branch"); los lee `TechSummonerPlayer.ApplyBranch`.

  | # | Nodo | Para el Tech Summoner |
  |---|---|---|
  | 1 | Salvage Protocol | cada pieza de chatarra llena un 25 % más |
  | 2 | Targeting Uplink | los drones ven un 40 % más lejos y la chatarra vuela desde el doble |
  | 3 | Spare Chassis | +1 hueco de esbirro |
  | 4 | Reinforced Plating | placas un 15 % más gruesas |
  | 5 | Calibrated Arms | el arma del traje, un 10 % más fuerte |
  | 6 | Extended Frame | el traje dura 2 s más |
  | 7 | Field Repairs | rotas las placas, los drones reinician en 3 s, no 5 |
  | 8 | Hangar Bay | +1 hueco |
  | 9 | Quick Release | la Q descansa 3 s menos |
  | 10 | Turret Servos | las torretas disparan un 25 % más rápido (desde Plantera) |
  | 11 | Rapid Cycling | los drones disparan un 15 % más rápido (y el arma del traje lo lleva) |
  | 12 | Reactive Armor | la respuesta de las placas a un golpe, un 50 % más fuerte |
  | 13 | Assembly Line | +1 hueco |
  | 14 | Self-Repair | las placas se reparan un 1 % por segundo |
  | 15 | Full Load | ASSEMBLE deja un quinto de la barra |
  | 16 | Steady Arms | con las placas por encima de la mitad, el arma un 15 % más fuerte |
  | 17 | Scrap Furnace | cada enemigo que mata el arma del traje lo alarga 1 s (6 como mucho) |
  | 18 | Grand Hangar | +1 hueco |
  | 19 | Final Plate | una vez por traje, el golpe que rompería las placas las deja en 1 |
  | ★ | **ENDLESS ASSEMBLY** | dentro del traje la chatarra sigue cayendo (también de sus disparos); si la barra está llena cuando el traje se acaba por tiempo, los drones se vuelven a pegar al momento, sin descanso (una vez; el segundo acaba con el descanso) |

- **Los huecos** (nodos 3, 8, 13 y 18) son solo del Tech Summoner, como los de las otras dos ramas.
- **Lo viejo devuelve sus puntos:** los 8 nodos (Tech Protocol 1, Combat AI 1, War Machine 2,
  Overclocked Core 2, Autonomous Legion 3, Targeting Array 3, Nanoswarm 3, Drone Fleet 4) y COMBAT
  PROTOCOL (5) van a `RetiredPassives`; los 11 nodos de relleno ("Tech Adept"…) se devuelven solos
  (ya no existen). Lo que hacían en el código (Combat AI, Targeting Array en los drones; War Machine,
  Nanoswarm, Overclocked Core, Tech Protocol en el traje) lo hacen ahora Rapid Cycling, Targeting
  Uplink, Calibrated Arms, Extended Frame y Salvage Protocol, solo para el Tech Summoner.
- **El crítico falso:** los esbirros no hacen críticos, así que la afinidad Tech, los milestones del
  Tech Summoner y COMBAT PROTOCOL daban un número que no hacía nada. Ahora la afinidad da
  **penetración de armadura** a las invocaciones (hasta 10) y cada milestone +2 (más el 2 % de daño
  que ya daba). La hoja del Alma lo muestra; también muestra ahora el daño y la velocidad de los
  milestones de los tres Invocadores (no salían).
- **Pruebas:** `tests/TechBranchSourceSmokeTest.ps1` (nueva) comprueba cada carta contra el código y
  sus cifras contra `AssembleRules`, la keystone, la devolución y que no quede crítico; las del
  árbol cuentan 57 nodos de Invocador.

### Paso 6 — Las tres armaduras (2026-12-10)

- **Una por parte del oficio**, con el bono de set solo para el Tech Summoner (`IsActiveTechSummoner`);
  las piezas dan poder de Invocador a cualquiera (huecos, daño, velocidad de látigo), con las cifras
  de los otros dos Invocadores en cada peldaño.

  | Set | Etapa | Materiales | Bono de set | Piezas (defensa) |
  |---|---|---|---|---|
  | **Salvager** | inicio de hardmode (Pink) | Adamantita/Titanio, Damaged Circuit, Almas de la Noche | la barra se llena un 25 % más rápido y la chatarra vuela hacia ti desde un 50 % más lejos | 6 / 9 / 7 |
  | **Exoframe** (rehecho) | tras los mecánicos (Yellow) | Clorofita y piezas de dron | placas un 20 % más gruesas y el traje dura 2 s más | 10 / 14 / 10 |
  | **Dreadnought** | tras Golem (Cyan) | Caparazón de escarabajo, Nullsteel, Almas del Miedo | +2 huecos; el arma del traje y sus torretas, un 10 % más fuertes (15 % hasta el paso 9) | 11 / 15 / 11 |

- **El Exoframe** era el único set: chatarra +60 % y placas +20 % para cualquier Invocador, con
  12/16/12 de defensa. La chatarra pasa al Salvager; sus piezas bajan a las del peldaño del medio
  (Alphahide, Legion Regalia) y el casco da daño en vez de defensa.
- **Gancho nuevo:** `AccMagnetMult` (el imán de la chatarra; se multiplica con Targeting Uplink).
- **Arte** (`tools/gen_armor.ps1`, dos cabezas nuevas): la máscara de soldador (`weldmask`) y la
  cabeza de máquina (`mechhead`). El Exoframe conserva su dibujo.
- **Pruebas:** la escalera Tech en `SubclassArmorSourceSmokeTest` (bonos, puerta, recetas, cabezas)
  y los recuentos de `ArmorSpriteQualitySourceSmokeTest` (48 sets, 144 iconos).

### Paso 7 — La familia de accesorios (2026-12-10)

- **Una familia que se funde** (D-032, `Content/Items/TechFamily.cs`), el espejo de la del Host y la
  del Pack:

  ```
  Capacitor Bank ─┬─ Fusion Capacitor ──┐
                  └─ Reactive Plating ──┴─ Assembly Core ─┐
  Eternal Crown ──────────────────────────────────────────┴─ Covenant of the Machine
  ```

  | Pieza | Etapa | Para cualquier Invocador | Para el Tech Summoner |
  |---|---|---|---|
  | Capacitor Bank | antes del Muro | +5 % daño de invocación | chatarra +30 % |
  | Fusion Capacitor | hardmode (Bank + Emblema de Invocador) | lo del Bank y +1 hueco | lo del Bank y el traje 2 s más |
  | Reactive Plating | hardmode (Bank + Plasma Core) | lo del Bank y +1 hueco | lo del Bank y placas +10 % |
  | **Assembly Core** (nuevo) | tras Plantera (los dos + ectoplasma) | +5 % y +2 huecos | todo lo anterior y la Q descansa 2 s menos |
  | **Covenant of the Machine** (nuevo) | tras Moon Lord (Core + Corona) | +19 % y +4 huecos | chatarra +69 %, traje 2 s más, placas +20 %, Q 2 s menos, y lo propio: arma y torretas +10 % |

- **Lo que cambió:** el Bank perdió su +3 de defensa (ahora +5 % de daño, como la raíz de las otras
  familias); el Fusion Capacitor daba chatarra +60 % y 4 s más, suelto; la Reactive Plating daba +10
  de defensa, un 4 % menos de daño recibido y placas +20 %, y se hacía con un Obsidian Shield cuyo
  efecto no daba (ahora lleva Plasma Cores y Almas de Luz, y baja de Yellow a Pink).
- **No se llevan juntas** una pieza y lo que contiene (en las dos direcciones), y los **tres pactos
  de Invocador** (Host, Wild y Machine) comparten la Eternal Crown: ninguno se pone con otro ni con
  la Corona.
- **Arte** (`tools/gen_items.ps1`): el Core, un núcleo verde con cuatro brazos de dron y sus rotores
  (`dronecore`); el pacto, un sello de oro con forma de engranaje y el núcleo en el centro
  (`machineseal`).
- **Pruebas:** `tests/TechFamilySourceSmokeTest.ps1` (nueva): las sumas, las recetas, quién rechaza
  a quién, los textos.

### Paso 8 — El balance contra vanilla (2026-12-10)

- **Los drones, por hueco y contra un solo enemigo**, frente a la invocación vanilla de su etapa
  (las parejas de la legión y de las criaturas; su etapa es la de su receta). Cada dron conserva su
  ritmo de disparo; solo cambia el daño del kit:

  | Dron | Etapa (pareja) | Cada | Daño antes → ahora | Antes | Ahora |
  |---|---|---|---|---|---|
  | Scout | Mazmorra (Flinx Staff) | 48 ticks | 10 → 35 | 0,26x | 0,91x |
  | Repeater | Mazmorra (Flinx Staff) | 26 | 13 → 20 | 0,63x | 0,96x |
  | Tesla | fin de pre-hardmode (Vampire Frog) | 38 | 19 → 39 | 0,45x | 0,93x |
  | Plasma | inicio de hardmode (Spider Staff) | 40 | 30 → 63 | 0,43x | 0,91x |
  | Rail | mecánicos (Pirate Staff) | 62 | 48 → 125 | 0,35x | 0,91x |
  | Missile | tras Plantera (Raven Staff) | 52 | 54 → 258 | 0,19x | 0,90x |
  | Omega | tras Moon Lord (1,2 x Raven) | 24 | 64 → 143 | 0,40x | 0,90x |

  Los lentos pegan mucho por disparo (el Rail, francotirador; el Missile, con su explosión): es su
  forma. No cuentan, como en las otras dos subclases: el Electrified, la quemadura, atravesar a OTROS
  enemigos, la explosión sobre otros y el nodo Rapid Cycling.
- **Los látigos tech** (látigos de combate, 0,85-1x del vanilla de su etapa, sin contar su marca
  plana, que va encima y aun así queda bajo el 1,7x de D-025): Tech Whip 29 → 32 (0,89x el Cool Whip),
  Circuit Lash 52 → 37 (estaba a 1,33x; ahora 0,95x), Omega Lash 100 → 108 (0,90x el Kaleidoscope).
- **Dos arreglos que salieron al medir:**
  - **El doble bono.** El kit de dron (y el bastón de la legión del Advanced Summoner) daba a su
    esbirro el daño que ya traía los bonos de invocación (`originalDamage = damage`), y el esbirro
    los suma otra vez cada tick: con +50 % de daño de invocación, un dron pegaba x2,25. Ahora es
    `Item.damage`, como en ExampleMod y como dice la documentación de tModLoader.
  - **`MinionShot`.** El láser de los drones (`DroneLaser`) no era "disparo de esbirro", así que la
    marca de un látigo vanilla no le sumaba. Ahora sí, como los misiles y los disparos del traje.
- **El traje** sigue sacando su arma del daño por segundo de los drones pegados (x1,5): con los drones
  más fuertes, el traje también. Cuánto vale la Q sobre una pelea lo mide el paso 9.
- **Pruebas:** `tests/TechDpsSourceSmokeTest.ps1` (nueva): los siete drones y los tres látigos en su
  ventana, el daño del ítem en los esbirros (sin el doble bono) y el `MinionShot`.

### Paso 9 — La simulación (2026-12-10)

- **`tools/sim_tech_assemble.ps1`**, tick a tick contra un jefe solo, con las mismas cinco etapas,
  huecos, daño de invocación y defensa del jefe que las de las otras dos subclases de Invocador, y
  los bonos de escalón (`MechanicTierPlayer`: chatarra +0,2 y arma +10 % por escalón). Mide cuánto
  vale la Q: la misma flota pulsándola en cuanto puede contra nunca pulsarla.
- **Lo que salió con las reglas de los pasos 1 a 8:** +41 / +57 / +70 / +95 / +174 %, el doble que
  sus hermanas (Advanced +17 / +44 / +52 / +51 / +98 %, Beast +20 / +16 / +51 / +49 / +111 %). Dos
  fallos: el traje estaba puesto el 71-88 % de la pelea desde Plantera (el equipo alargaba el traje y
  recortaba el descanso), y **la barra se llenaba en 1-5 s**: el descanso era el reloj y el equipo de
  chatarra no servía de nada contra un jefe.
- **Lo que cambió:**

  | Qué | Antes | Ahora |
  |---|---|---|
  | El traje dura | 10 / 12 / 14 s | 10 s siempre |
  | La Q descansa | 15 / 12 / 10 s | 15 s siempre |
  | El arma del traje | x1,5 la flota | x1,1 antes de Plantera, x1,3 desde Plantera |
  | Las torretas | 0,5 de su tipo | 0,4 de su tipo |
  | La chatarra | un 30 % de cada disparo | 0,14 piezas por dron y segundo (el Rail lento junta lo mismo que el Omega rápido) |
  | Set Dreadnought | arma y torretas +15 % | +10 % |

  Lo que crece con los escalones es la potencia del arma y las torretas, no el tiempo. Con el equipo
  de su etapa, la barra tarda 4-11 s, más o menos lo que descansa la tecla: ahora el equipo de
  chatarra cuenta. Los disparos del traje (las balas del Repeater, ENDLESS ASSEMBLY) siguen con un
  30 % por disparo.
- **Resultado:** +17 / +25 / +46 / +53 / +112 %, al lado de sus hermanas.
- **Fuera de la cuenta** (igual en las dos columnas): tu látigo, el empuje, las quemaduras y el
  Electrified, lo que da a otros enemigos. Y **las placas**: se cuenta que el traje dura su reloj
  entero; si un jefe las rompe antes, el traje acaba y los drones se reinician 5 s. Cuánto recoges de
  la chatarra es una estimación (35 % sin imán; el Targeting Uplink y el set Salvager lo suben).
- **Pruebas:** `TechSummonerSourceSmokeTest` fija las cifras de la simulación; `SubclassArmor`, el
  10 % del Dreadnought.

### Paso 10 — La guía y terminado (2026-12-10)

- **La guía:** `docs/tech-summoner-guide.md` y su traducción `docs/en/tech-summoner-guide.md`, con
  la forma de las otras dos del Invocador (qué eres, la barra, la Q, los siete trajes, los niveles,
  la rama, stats, equipo, drones, el bucle, errores y jefe a jefe). Entra en el README y en la lista
  de `tools/discord.ps1 guides` (con la del Beast Tamer, que faltaba); publicarla en #guides
  espera el sí del dueño.
- **Terminado:** "Tech Summoner" en `ReleaseState.FinishedSubclasses`: **doce subclases**, el
  Invocador completo. Las dos descripciones lo pasan a READY (y lo sacan de IN PROGRESS); el
  CHANGELOG lo dice. En el Workshop, para caber en 7900 caracteres, las versiones 0.1-0.4 y 0.5-0.6
  van en una línea cada una (7846).
- **Los textos de la 0.10** que contaban reglas de pasos anteriores (el traje 12/14 s, el clic que
  dispara los rayos de los drones, el arma x1,5) dicen las de ahora.
