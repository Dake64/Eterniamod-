# Change log de desarrollo

Este archivo es para continuidad entre IAs. Registrar aqui cambios no triviales
que quedan en el worktree. Cada cambio VISIBLE para el jugador va ademas al CHANGELOG de
description_workshop.txt y description.txt, bajo la version actual de build.txt (el test
ModMetadata exige que version, STATE OF THE MOD y CHANGELOG vayan a la par).

Formato sugerido por entrada:

```md
## YYYY-MM-DD - Titulo corto

- Objetivo:
- Archivos principales:
- Cambios:
- Verificacion:
- Pendientes/riesgos:
```

## 2026-12-30 - Logo nuevo y fotos para la página de Steam (D-105, después de subir la 0.12)

- **Objetivo:** el dueño quería otro logo, inspirado en los de otros dos mods, y fotos en la página de Steam para que se vea qué trae el mod.
- **Archivos principales:** `tools/gen_icon.js` (nuevo) → `icon.png`, `icon_small.png` e `icon_workshop.png` (nuevo); `tools/gen_gallery.js` (nuevo) →
  `docs/steam/*.png` y `docs/steam/como-subirlas.md`; `build.txt` (el logo de Steam no entra en el `.tmod`), `ModMetadataSourceSmokeTest`.
- **Cambios:** el logo es el cristal del Alma con cuatro fuegos. Se comprobó en el `tModLoader.dll` que al publicar se manda `icon_workshop.png` si existe, así que
  Steam recibe el dibujo en 640x640 y no el de 80 estirado. Ocho fotos de 1920x1080: portada, las 12 subclases, el Prototype-01, las 189 armas, las 48 armaduras,
  el árbol y el Alma, las bestias y el Prototype-02. `gen_icon.ps1` se queda, marcado como viejo.
- **Verificación:** logo y fotos vistos y aprobados por el dueño antes de entrar; que cada uno de los 48 sets tiene un bono distinto, comprobado en los datos.
- **Pendientes/riesgos:** el logo llega a Steam con la próxima versión que se publique. Las fotos 7 y 8 enseñan cosas que la 0.12 pública no tiene.

## 2026-12-30 - Las lecciones del Beastkeeper: primero cazas, luego domas (D-104, después de subir la 0.12)

- **Objetivo:** el dueño: "me gustaria que tengas q matar a los animales y llevarle al npc cierto material para que te lo desbloquie para tamear".
- **Archivos principales:** `Content/Taming/BeastLesson.cs` y `BeastLessons.cs` (qué pide cada una), `LessonDropCondition.cs` y `Content/Globals/BeastLessonGlobalNPC.cs`
  (las ocho piezas nuevas), `BeastLessonGlobalItem.cs` (el aviso en el objeto), `Content/Items/Taming/BeastPart.cs` y sus ocho piezas (`node tools/gen_beast_parts.js`),
  `BeastTamingPlayer.cs` (lo aprendido, clave `LearnedBeasts`), `TamingGlobalNPC.cs` (sin lección, nada la rinde), `BeastGuideUI.cs`, `BeastkeeperNPC.cs` y un
  mensaje de red nuevo, `BeastLessons`, al final de la lista.
- **Cambios:** al pie de cada página de la guía, lo que cuesta la lección, cuánto llevas y el botón HAND OVER; al aprenderla, los tres pasos. En la rejilla, un
  candado (por aprender), una estrella (ya la puedes pagar) y la huella (domada); el contador de arriba pasa de MET a LEARNED. El NPC avisa si llevas el pago y
  hace encargos. Un Lens, un Stinger o cualquier pieza dice quién lo quiere mientras te falte esa lección. Quien da un latigazo a una sin aprender llevando su comida
  ve "ask the Beastkeeper how to tame it", una vez por especie. En el comando de prueba, `/eternia cocinero todo` te da lo que piden todas.
- **Verificación:** compila y 248/248 pruebas (una nueva). En el motor real (`engine-bench "BeastWhip|Beast Tamer|0|0|lesson"`), las 23: sin aprender muere, con una pieza de
  menos no se puede pagar, pagada en dos montones cobra lo justo, aprendida cae, y su pieza deja de salir; a un Guerrero no le cae ninguna; se guarda, una partida
  de antes conserva lo suyo y el mensaje de red se lee bien. Repasadas las reglas de antes (látigo e invocaciones: 23 de 23 caen). La página, pintada fuera del juego
  en tres tamaños. **Sin mirar dentro del juego ni en dos jugadores.**

## 2026-12-30 - El Beastkeeper y su guía de criaturas (D-103, después de subir la 0.12)

- **Objetivo:** el dueño: "estaria bueno meter un npc que te ayude a descubrir con que puedes tamear a los animales".
- **Archivos principales:** `Content/NPCs/BeastkeeperNPC.cs` y sus dos PNG (`node tools/gen_beastkeeper.js`), `Content/UI/BeastGuideUI.cs` (la página),
  `Content/Taming/BeastHabitat.cs` y `BeastHabitats.cs` (el paisaje de cada una), `TameFood.cs` (la lista pública de comidas), `BeastTamingPlayer.cs`
  (las que has visto, clave `MetBeasts`), `EterniaUI.cs` y `EterniaHubUI.cs` (una página más, sin pestaña). Textos en `en-US.hjson`: `NPCs.BeastkeeperNPC` y
  `BeastGuide`.
- **Cambios:** el NPC (llega con un Invocador en el mundo, vende red y cuatro comidas, lanza huesos, ocho frases y una que mira tu mochila: "The Demon Eye
  would come running for the Bass in your bag"). La guía: a la izquierda las 23 criaturas (borde verde si llevas su comida, huella si ya la tienes); a la
  derecha la elegida en su paisaje, dónde vive, cada comida con su icono, la comida perfecta, los manjares con su receta y los tres pasos para domarla. Se abre por
  la criatura que aún no tienes y puedes alimentar ya. En el comando de prueba, `/eternia cocinero` lo trae a tu lado.
- **De paso:** las guías decían que el Pigron vive en "cuevas de hielo"; según el Bestiario solo en las contagiadas. Corregido.
- **Verificación:** compila y 247/247 pruebas (una nueva). En el motor real (`engine-bench ... keeper`): solo llega con el Alma de Invocador, precios, frases, que
  cada comida de la guía la acepta la criatura y no falta ninguna (23 de 23), recetas y hogares, que se guarda a quién has visto, y que sus huesos dan. La
  página, pintada fuera del juego con el código real a 1366x768, 960x540 y 800x600. **Sin mirar dentro del juego.**

## 2026-12-28 - El medidor de daño del jefe, rehecho (D-102, después de subir la 0.12)

- **Objetivo:** el dueño, con una captura del medidor: "me gustaria que mejoraras esto visualmente".
- **Archivos principales:** `Content/UI/BossDamageMeterUI.cs` (el panel) y `Content/UI/DamagePulse.cs` (nuevo: la gráfica).
- **Cambios:** cabecera con la cara del jefe, el nombre y el título en dos líneas y el color de su rareza; filas con la cabeza de cada jugador; la gráfica
  del daño por segundo (los últimos segundos mientras peleas, la pelea entera al final, con tu media en puntos dorados); YOUR FIGHT en casillas; entra y
  sale por el lado. Ancho de 262 a 300. Con cinco jugadores o más las filas se acortan. Un ordenador en español escribía "2,45k": ahora "2.45k".
- **Verificación:** compila, 246/246 pruebas (la del medidor cambió dos comprobaciones de sitio y ganó siete) y visto pintado fuera del juego con el
  código real y la letra del juego: solo, en grupo de cuatro y de ocho, y al terminar. Sin mirar dentro del juego; las cabezas de los jugadores son
  lo único que ahí no se puede ver de verdad.

## 2026-12-27 - El comando de prueba del dueño: /eternia kit (D-101)

- **Objetivo:** probar en minutos cualquier subclase contra cualquier jefe. El dueño: "si hazlo".
- **Archivos principales:** `Content/Testing/KitCommand.cs` (el comando y sus seguros), `Content/Testing/Kit.cs` (lo que da), `tools/gen_kits.js` y
  `tools/kits.txt` (12 subclases por 19 jefes, desde las rutas de las guías), `docs/comando-de-prueba.md`.
- **Cambios:** los jefes anteriores marcados como vencidos, el nivel que permite ese mundo, los puntos repartidos y las pasivas de la rama con las
  reglas del propio mod (`ProgressionService`), el equipo, la vida, y el Establo del Beast Tamer. `BeastTamingPlayer.Enrol` sale de `ReceiveTame`
  (mismo comportamiento) para meter criaturas sin llenar el chat. No cambia nada para los jugadores: no va en sus CHANGELOG.
- **Verificación:** compila, 246/246 pruebas; en el motor real, los 228 kits dejan la subclase correcta, el nivel del mundo y todas las armas
  funcionando, y con `prueba mele`, `invocador` u otro mundo no toca nada. Sin probar escrito en el chat del juego.

## 2026-12-27 - Las criaturas suben de nivel con cualquier Invocador (D-100, después de subir la 0.12)

- **Objetivo:** el dueño: "veo que matan pero no veo que suban de nivel ni ganen experiencia"; dijo que sí a que valga para cualquier Invocador.
- **Cambios:** `BeastTamingPlayer.IsSummoner()`, la misma comprobación que ya usaban domar y el silbato (ahora los tres la llaman);
  `GainExperience` la usa en vez de pedir la subclase; el texto del Establo; las guías del Beast Tamer (ES y EN) y `beast-tamer-taming.md`.
- **Verificación:** compila y pasan las pruebas; en el motor, un Invocador sin subclase, un Beast Tamer, un Tech y un Advanced ven subir a las suyas;
  un Guerrero no. `BeastTaming` cambió porque cambió la regla. El banco dice ahora qué aprendieron (`STABLE:`)
  y el modo `tame` acepta subclase y distancia: con el Leather Whip y sin subclase, las 15 de antes del Muro caen al primer latigazo.
- **Pendientes:** verlo en el juego.

## 2026-12-27 - Los jinetes por el suelo y las Terraspark con alas (D-098 y D-099, después de subir la 0.12)

- **Objetivo:** el dueño, con una captura de diez Phantom Lancers en filas por el aire: "me gustaria que esos se movieran en el piso no uno
  encima de otro se ve raro"; y "despues de las terraspark las puedas juntar con alas y crear un accesorio junto".
- **Los de a pie (D-098):** `SummonCampPlayer` tiene dos filas: la de los que flotan, como estaba, y la de los que andan (`Place(..., walks: true)`),
  con un solo renglón de 620 píxeles que se aprieta. `March` los lleva y `Stand` les pone el suelo del camino que hiciste tú (cuestas y medios
  bloques), `InStep` los ordena por donde están para que no se atraviesen al darte la vuelta y `Elbow` los separa. `LegionMinion` manda ahí a
  todo el que tenga `OnFoot`. Medido con diez jinetes en el motor: pies a 6 píxeles del suelo (eran 56), nunca dentro de la tierra; parados,
  2 parejas montadas (en marcha quedan 5 o 6: diez caballos de 72 píxeles en 620).
- **Winged Terraspark Boots (D-099):** `Accessories/Wings/WingedTerrasparkBoots`, el grupo de recetas `EterniaAnyWings` (las 67 que hay y las de
  otros mods) y su icono en `tools/trinkets/wings.js`.
- **Verificación:** compila y 245/245 pruebas (nueva: `WingedTerrasparkBoots`; `SummonCamp` cambió porque cambió la regla). Banco: modos nuevos
  `join` y `walkfly`. Con los 67 pares de alas, todos los números y banderas del personaje son iguales con la pieza que con las dos por separado, de
  pie, corriendo y volando; y el par se conserva al guardar, al enviar por red, al reforjar y al cambiarlo por otro.
- **Guías:** las tablas de las 24 y las 12 imágenes de accesorios; en el Discord siguen las de la 0.12.
- **Pendientes:** verlo en el juego y en dos jugadores.

## 2026-12-27 - El Prototype-02 completo: las cuatro Almas en un cuerpo (D-097, después de subir la 0.12)

- **Objetivo:** el dueño: "que el prototipo 2 tenga todas las variantes del prototipo 1 [...] y le metieras mas brazos y se vea prestigioso
  como un ser completo", y "si hazlo" al boceto.
- **Archivos nuevos:** `PrototypeWholeForm`, `PrototypeWholeRig`, `PrototypeBody` y `PrototypeRope` (`Content/NPCs/Bosses`); `Prototype02Parts*.png`;
  `PrototypeCleaveWaveEmber.png`; `tools/gen_prototype02.js` y `tools/prototype/whole.js`; `tests/PrototypeWholeSourceSmokeTest.ps1`.
- **Cambios:** `Prototype02` pelea con una partitura (como el 01) y muere soltando los cuatro fuegos. `PrototypeForm.Skeleton` es ahora un
  `PrototypeBody` (el esqueleto del 01 o el del 02). `PrototypeShotColors` lleva los colores de las cuatro Almas y `PrototypeCleaveWave` cambia de
  dibujo con el del Guerrero (`ProjectileFx.Draw` acepta otra textura del mismo tamaño). Botín, cabeza del mapa, Códice y guías con la cara nueva.
- **Cuidado:** `gen_bosses.ps1` ya no dibuja el 02 (queda `Draw02` como registro). La lista vieja de ataques de `PrototypeBoss` ya no la usa nadie.
- **Visto en el banco de jefes** (el código real, dibujado): entrada, las 11 series de las tres fases, cambio de fase, descanso y muerte. Encontró y se
  corrigió: el látigo en reposo parecía un aro; el arco quedaba detrás de la hombrera; las telas se doblaban como cuerdas (`fold`); la caída no llegaba
  a su línea; la media luna salía violeta; en la fase 3 se veía demasiado oscuro; descansaba lejos de quien pelea cuerpo a cuerpo.
- **En el motor real** (`tools/engine-bench.ps1`, modo nuevo `boss`): la entrada, las tres fases, los descansos sin defensa y la muerte van sin errores, a
  0,5 ms por tick sin dibujar. Ahí salió un fallo que el banco no veía: sin jugador al que mirar (traído por un mod de trucos, no por su objeto) se
  iba antes de llegar. Buscar a quien lo despierta pasa a `PrototypeBoss.FindSummoner`, para los dos Prototipos, y dos pruebas del 01 lo
  buscan ahí. El Awakened Soul Core ya no se ve doble en la mano ni ruge encima del ritual, como el del 01.
- **Verificación:** compila, 244/244 pruebas; la nueva caza los seis errores puestos a propósito. **Sin probar en el juego ni en multijugador.**

## 2026-12-27 - Doce accesorios de clase, nueve alas y armas de Terraria en las recetas (D-094, D-095, D-096, después de subir la 0.12)

- **Objetivo:** el dueño: "si puedes meta mas accesorios y mete tambien alas de accesorios y tambien de las armas vanilla que sean receta para
  armas de subclases de prehardmode y hardmode"; y un Prototype-02 completo (abajo).
- **Recetas (D-094):** 59 armas de subclase piden una de Terraria (54 distintas). `EterniaRecipeGroups`, 15 grupos nuevos.
- **Accesorios (D-095):** `ClassLines`, `ClassLinePlayer`, 12 piezas en `Content/Items/Accessories`, `AstrolabeStar` y `RicochetSpark`. La Energía
  Maldita también alimenta el astrolabio (`CursedMagePlayer.ConsumeEnergy`).
- **Alas (D-096):** `EterniaWings` y `ClassWingPlayer`, 9 pares en `Accessories/Wings`.
- **Arte:** `node tools/gen_trinkets.js`, diseños en `tools/trinkets` (`lines.js`, `wings.js`): iconos de 4 cuadros, hoja puesta de 4 poses y su luz.
- **Medido en el motor:** modos nuevos `worn` (un arma sin nada y con cada pieza, contra un enemigo entero, a medias, casi muerto y uno que muere)
  y `fly` (cuánto y hasta dónde vuelan, suspenderse y caer). **Encontró tres fallos, arreglados:** el picado a veces no golpeaba (el suelo
  recorta el último tick de la caída); las alas del Ranger no se quedaban quietas (Terraria solo deja a seis suyas, por número); y las más
  fuertes seguían subiendo. Daño por segundo con la
  última pieza de cada línea, en pruebas cortas (10-15 s): Compass +15 %, Choirstone +20 %, Astrolabe +34 % quieto sobre la línea ley, y Gorget
  +12 % contra un enemigo a media vida (+67 % si está casi muerto).
- **Guías:** la lámina de accesorios de cada subclase lleva la línea de su clase y sus alas; tablas en español e inglés. Al rehacerlas se vio que
  el Wellspring Tome quedaba detrás de Skeletron por pedir un bastón de la Mazmorra: ahora pide Ruby o Diamond Staff.
- **Pruebas:** nuevas `ClassLines`, `ClassWings` y `VanillaWeaponRecipes`. Cambiadas porque cambió la regla: `BeastDps` (la Feral Lash se hace de
  Durendal, que son 12 Hallowed Bars) y `WeaponAnimation` (el generador nuevo y las hojas `_Wings`).
- **Prototype-02, el ser completo:** solo el boceto (`tools/prototype/whole.js`), enviado al dueño. No está en el juego.
- **Verificación:** compila, 243/243 pruebas, el mod carga en un servidor. **Sin ver en el juego ni en multijugador.**

## 2026-12-27 - Tus invocaciones ya no matan a la criatura que podrías domar (D-093, después de subir la 0.12)

- **Objetivo:** el dueño: "si mis invocaciones atacan a una bestia que puedo domar la matan y no me da la opcion de tamearla".
- **Causa:** solo la perdonaban con el látigo en la mano, la criatura marcada y su comida en la bolsa, las tres cosas a la vez.
- **Código:** `TamingGlobalNPC` (`Spares`, `Claim`, `LetGo`, `CanBeHitByProjectile`), `BeastTamingPlayer.Has`, `BleedGlobalNPC.Close`,
  `TamingRules.ClaimTicks` y el paquete `TameSubdue` (si aún no está débil, el servidor apunta quién la hirió). Sin paquetes nuevos.
- **Medido en el motor, con las 23 criaturas y sin látigo:** antes, con avispones de vanilla, 17 muertas y ninguna rendida. Ahora: avispones 0
  muertas (20 caen; a 3 no llegaron a debilitarlas en 70 s); Phantom Lancer y Wisp, caen las 23; Grifo y Mantícora domados, caen todas las que
  no tienes (al Dragón estelar no lo alcanzaron). Con una de su especie en el Establo y sin comida, mueren como siempre.
- **Arreglado de paso:** al rendirse con una herida abierta, el juego le daba hasta cuatro golpes más en el suelo y la doma salía peor.
- **Banco del motor:** modos `tamepack`, `tamepackowned` y `tamepackfed`.
- **Prueba cambiada porque cambió la regla:** `BeastTaming`.
- **Verificación:** compila y pasan 240/240 pruebas. **Sin ver en el juego ni en multijugador.**

## 2026-12-27 - Las invocaciones tienen vida cuando no hay enemigos (D-092, después de subir la 0.12)

- **Objetivo:** el dueño, con una captura de los centinelas en filas: "no me gustan que las invocaciones se queden asi de estaticas cuando no
  hay nadie a atacar, me gustaria que se movieran dentro de un rango y que se sintieran que tuviera vida como las de terraria vanilla".
- **Código:** `SummonHabit` y `SummonErrand` (nuevos); `SummonCampPlayer` (`Camped`, `Roam`, `Choose`, `Stroll`, `Apart`); lo usan `LegionMinion`,
  `DroneMinion`, `OmegaDrone`, `SpiritSoldierMinion` y `TamedCreatureMinion`. En la fila también se mecen un poco.
- **Gestos:** Wisp, un rizo; Spirit Soldier, rompe filas y practica con la lanza; Construct, un salto; Golem, levanta los brazos; Sentinel y
  Tesla, una chispa con el vecino; Lancer, trota y se encabrita; Wraith, se hunde en su sombra y sale en otro sitio; Scout, alumbra el suelo;
  Repeater, un giro completo; Rail, barre con su mira; Plasma, vueltas anchas; Missile, se hunde con el peso; Omega, ronda sobre ti; bestias,
  los murciélagos no paran, las grandes voladoras planean, las de a pie pasean, saltan o se estiran.
- **Medido en el motor (parado, 7 invocaciones; velocidad en píxeles por tick y tiempo sin moverse):** vanilla: Raven 3,2 y 1 %, Hornet 2,7 y 3 %,
  Deadly Sphere 1,1 y 3 %. Las nuestras antes: 0,1 y 100 %. Ahora: Wisp 2,7 y 1 %, Sentinel 1,3 y 3 %, Scout 2,8 y 3 %, Plasma 2,1 y 2 %; las de a pie,
  1,1 a 1,8 y del 24 al 49 % (caminan y se paran). Encima de ti, 0 %. Seguir y pelear no cambian.
- **Arreglado con el banco:** en una cueva baja se quedaban atrapadas encima del techo.
- **Banco del motor:** modos `idle` (también sirve con bastones de vanilla) e `idlecave` (túnel de seis bloques).
- **Prueba ampliada porque la regla creció:** `SummonCamp`.
- **Verificación:** compila y pasan 240/240 pruebas. **Sin ver en el juego ni en multijugador.**

## 2026-12-27 - Las invocaciones te siguen y ocupan según su tamaño (D-091, después de subir la 0.12)

- **Objetivo:** el dueño: "el espacio que ocupan los minions balancealos y haz que te sigan no que se queden a tu lado sabes".
- **Seguir:** `SummonCampPlayer` reescrito (una fila detrás de ti, con correa); `LegionMinion`, `DroneMinion`, `OmegaDrone` (cuña),
  `SpiritSoldierMinion` (la falange marcha detrás) y `TamedCreatureMinion` la usan. Buscan enemigo desde ti o desde ellas, lo más cerca. Sin red.
- **Huecos:** `SummonSize` (nuevo) y `Slots` en cada invocación; los bastones y los kits lo dicen en su descripción.
- **Daño (antes -> ahora):** Construct 14 -> 27, Fusion 26 -> 48, Sentinel 28 -> 53, Phantom 60 -> 114, Singularity 72 -> 138 (de ½ a 1 hueco);
  Scout 35 -> 18 (de 1 a ½); Missile 258 -> 510, Omega 143 -> 282 (de 1 a 2); Griffin 34 -> 63, Manticore 36 -> 68, Phoenix 40 -> 77 (de 1 a 2);
  Hydra 170 -> 245, Star Dragon 210 -> 300 (de 2 a 3). Vida de las de leyenda: 160 % de la tuya (era 120 %).
- **PRIMAL FORM:** x2,5 / x1,8 / x1,1 -> x1,8 / x1,4 / x1,1, porque la líder ya ocupa y pega por dos.
- **Simulado, con la Q bien usada (antes -> ahora), de inicio de hardmode a tras Moon Lord:** Advanced 965/2283/8437/11228/24638 ->
  1002/2340/8336/11454/24452; Tech 999/2208/7260/10759/24638 -> 999/2208/7211/10703/24384; Beast 1099/1986/9919/12841/28338 ->
  1160/2183/9633/13146/28833.
- **Banco del motor:** modos `walk`, `walkrun` y `walkhill`. Andando van entre 100 y 380 píxeles detrás; pasan por encima de ti del 2 al 6 % del
  tiempo (solo cuando te das la vuelta y las cruzas; la Mantícora con la Hidra, 13 %); la falange roza un escalón el 4 % del tiempo.
- **Pruebas cambiadas porque cambió la regla:** `SummonCamp`, `SummonDps`, `TechDps`, `AdvancedSummoner`, `TechSummoner`, `TechBranch`,
  `BeastTaming`. Nueva: `SummonSize`. Las tres simulaciones cuentan huecos.
- **Verificación:** compila, 240/240 pruebas, los 14 bastones y kits y las bestias en el motor real. **Sin ver en el juego ni en multijugador.**

## 2026-12-26 - Las cinco bestias grandes, en el juego (D-090, después de subir la 0.12)

- **Objetivo:** el dueño, a la propuesta: "si hazlo". Las cinco mitológicas que ya existían, con su dibujo nuevo y una pelea de caza.
- **Arte:** `tools/beasts/*.js` articulados (`draw(pose)`) y `tools/gen_beasts.js` (nuevo): diez cuadros, en dos tamaños. Las cinco hojas
  viejas se reemplazan (siguen en git); `gen_mythics.ps1` ya no las escribe.
- **Código:** `BeastSheet`, `BeastSheets` (generado), `MythicCreature` y las cinco bestias reescritas (ronda, avisa, ataca, descansa),
  `TamedCreatureMinion`, `TameSpecies` (`Small`, `Wild` en vez de `PrimalLook`), `TamingGlobalNPC`, `StableUI`.
- **Números:** vida 700/1800/1500/7000/14000 -> 1200/2800/1800/9000/18000. Daño, defensa, huecos y daño de las domadas, sin tocar.
- **Prueba cambiada porque cambió la regla:** `BeastTaming` (la PRIMAL FORM eran cuatro cuadros más de la misma hoja; ahora es la salvaje).
- **Generadores:** `gen_guides.js` enseña las cinco grandes; `gen_guide_cards.ps1` y `gen_poster.ps1` leen las hojas nuevas.
- **Banco del motor:** modo `hunt`. Arreglado con él: el Grifo y el Dragón seguían de largo bajo el suelo, y la Mantícora y la Hidra se
  quedaban pegadas a ti dando golpes sin parar.
- **Verificación:** compila; 239/239; en el motor real las cinco pelean, caen y se doman, y las domadas atacan. **No visto en el juego ni en
  multijugador.**

## 2026-12-26 - Toda bestia rendida cae (D-089, después de subir la 0.12)

- **Objetivo:** el dueño: "cuando quiero tamear un ojo [...] se sigue moviendo y no sale la barra [...] cuando llegue a esa barra todo
  mounstro ya no se mueva y caiga al piso".
- **Causa del ojo:** sin su comida en la bolsa el latigazo solo decía "bring meat to tame it" y no la rendía.
- **Domar (`TamingGlobalNPC`):** cae siempre; quieta de verdad (sin animación) y con golpe y polvo al tocar el suelo; `Kept` dice cuándo no
  puede morir; las invocaciones rinden a la marcada en vez de matarla; un Fénix rematado en el suelo renace y se levanta.
- **Prueba cambiada porque cambió la regla:** `BeastTaming` (la comida ya no hace falta para caer).
- **Banco del motor:** modos nuevos `tame` y `tamefed` (todas las especies, en el aire y débiles, bajo el látigo).
- **Verificación:** compila; 239/239. En el motor real, las 23 especies caen, tocan el suelo en medio segundo y no se mueven; con su comida
  ninguna muere. **No visto en el juego ni en multijugador.**

## 2026-12-26 - Látigos más finos y más largos (D-088, después de subir la 0.12)

- **Objetivo:** el dueño: "que los latigos los hicieras un poco mas delgados como los de terraria vanilla [...] y tmb metele mas rango de
  ataque algunos".
- **Látigos:** los 19, afinados en `tools/weapon-whip.js` y `tools/weapons/{SummonerWhips,ThornLash}.js`. Más alcance en 14 (en casillas):
  Thorn 17, Revenite 15,9, Beast 16,9, Beastcaller 19, Fusion Whip 16, Fusion Lash 19, Tech 18, Circuit 21,9, Feral 18,9, Savage 24,1,
  Wildmend 22,3, Alpha 26,2, Legion 27,5, Omega 30. Iguales: Training, Leather, Bloodfang, Molten y Nullsteel. El daño no cambia.
- **Pruebas:** nueva `WhipReachSourceSmokeTest`. `WhipPunchLooks`, cambiada porque cambió la regla: los látigos que copian a otro ya no
  copian su largo.
- **Verificación:** compila; 239/239; los 19 dan en el motor real, cerca y lejos. **No visto en el juego.**

## 2026-12-26 - Los huecos de invocación (D-087, después de subir la 0.12)

- **Objetivo:** el dueño: "balancea los espacios de minions y aparte" (el mensaje llegó cortado: falta saber qué era lo otro).
- **Causa:** lo que pega cada hueco estaba medido; cuántos huecos se juntan, no. Se podían llevar 7 / 10 / 11 / 14 / 15 / 18; vanilla, 4 / 5 / 5 / 8
  / 8 / 9; las simulaciones usaban de 7 a 15.
- **Cambios:** los accesorios de familia con huecos y la Eternal Crown no se llevan con el Soul of the Pack, el Necromantic Scroll ni el Papyrus
  Scarab (`MinionSlotGlobalItem`, y su descripción lo dice); Packmaster completo, 2 huecos en vez de 3 (pasar al set de hardmode quitaba uno); el
  Tech Summoner gana el +1 al ascender que ya tenían sus dos hermanas (ascender le quitaba el de la clase).
- **Recetas:** Legion Standard, con Summoner Emblem en vez del Necromantic Scroll; Herald's Horn, con 8 Hallowed Bar en vez del Papyrus Scarab.
  Esos dos objetos solo salen tras Plantera, y las otras dos familias tienen los suyos mucho antes.
- **Ahora:** 6 / 8 / 9 / 11 / 13 / 15 las tres (el Advanced Summoner, 7 al principio de hardmode: le falta el segundo accesorio).
- **Pruebas:** nueva `MinionSlotsSourceSmokeTest`; `HostFamily` cambiada porque cambiaron las dos recetas.
- **Guías:** las tres del Invocador, en español y en inglés, con sus tablas e imágenes. No publicadas en Discord.
- **Verificación:** compila; 238/238. **No visto en el juego.**

## 2026-12-26 - Un medidor y una apertura para cada subclase (D-086, después de subir la 0.12)

- **Objetivo:** el dueño: "puedes mejorar visualmente las habilidades de las subclases asi como su barra de cargar que tienen algunas, me
  gustaria que fueran unicas pero que se vean bien".
- **Medidores:** once dibujados (`tools/gen_gauges.js` → `Content/UI/Gauges`), al lado del personaje: ojo que se abre (Archer), tambor que se
  carga (Gunslinger), celda de plasma (Energy Gunner), corona (Advanced Summoner), zarpa (Beast Tamer), engranaje (Tech Summoner), puño con
  su anillo de tiempo (Fighter), llama, ola, ráfaga o roca (Elementalist) y, desde la captura del dueño ("te falto mejorar la barrita del
  escudero"), escudo que se esmalta (Guardian), gota de maná (Infinity Mage) y frasco con su tubo de energía (Cursed Mage), que seguían planos
  y sobre la cabeza. Lo común en `Gauge.cs` y `GaugeArt.cs`. La gota de sangre del Swordsman ya era un dibujo.
- **Aperturas:** doce, una por Q (`SkillRite`, `RiteKind`, `RiteArt`): un proyectil que no hace daño, creado por el dueño y dibujado detrás de
  él, así que lo ven todos. Efectos de pantalla (`RiteScreenUI`) solo para quien la usa, y sin parpadeos.
- **Fallo arreglado de paso:** el Advanced Summoner pintaba dos barras de COMMAND, una encima de otra (`SubclassResourceUI`).
- **Pruebas cambiadas porque cambió la regla:** `SubclassResourceUI` (pedía las barras planas), `OverlayClamp` (acepta `Gauge.Place`) y
  `UIRework` (`GaugeArt.cs` en su lista). `GuardianBastion` e `InfinityOverflow` pedían el dibujo plano. Nueva: `SubclassGaugeSourceSmokeTest`.
- **Verificación:** compila; 237/237; pintado con el código real fuera del juego; la apertura más pesada cuesta 1,8 ms por cuadro. **No visto en
  el juego ni en multijugador.**

## 2026-12-26 - Las invocaciones esperan a tus lados, no encima (después de subir la 0.12)

- **Objetivo:** el dueño, con una captura: "me gustaria que las invocaciones no se pongan tan cerca del personaje, se ve feo asi".
- **Causa:** la legión esperaba en un anillo de 60 píxeles con 8 sitios (uno bajo el suelo; el noveno, encima del primero), los drones en otro
  de 70 con 6, la falange a 58 con las filas de atrás sobre ti, y las bestias a 30.
- **Ahora:** `SummonCampPlayer`, un solo campamento a los dos lados: aire alrededor de ti, a cada una el sitio que mide su dibujo, filas hacia
  arriba, nunca bajo el suelo. Al girarte no se cruzan; la falange y las bestias esperan medio segundo antes de cambiar de lado. El slime domado
  ya no salta por encima de ti sin parar. Omega vuela en V más abierta y más alta.
- **Verificación:** medido en el motor real con las 14 invocaciones y 8 bestias (nadie encima, nadie en el suelo); daño igual que antes (±4 %);
  prueba nueva `SummonCampSourceSmokeTest`. **No visto en el juego.**

## 2026-12-26 - La cortina bajo los látigos (después de subir la 0.12)

- **Objetivo:** captura del dueño: "asi se ve los latigos, varios tienen ese efecto checalo".
- **Causa:** `TextureAssets.MagicPixel` mide 1x1000, no 1x1. El cordón del látigo (`DrawCord`) y la onda de choque de los Prototipos la
  pintaban entera: 3 píxeles de grosor eran 3000. En los látigos, desde julio.
- **Archivos principales:** `BaseEterniaWhipProjectile.cs`, `PrototypeShockwave.cs` y la prueba nueva `MagicPixelSourceSmokeTest` (mira los
  151 sitios que usan esa textura).
- **Verificación:** compila; 235/235 pruebas; la nueva falla con el código de antes. **No visto en el juego.**

## 2026-12-26 - La versión 0.12 y las guías en imágenes (D-085)

- **Objetivo:** el dueño: "metelo como 0.12 y prepara todo de discord con las nuevas cosas y tambien mejora las guias, muestra todas
  las armas, accesorios, armaduras de cada subclase [...] que todo se vea visual".
- **Versión:** `build.txt`, `changelog.txt`, `description.txt` y `description_workshop.txt` en 0.12.
- **Imágenes:** 74 nuevas en `docs/discord-guides` (6 por subclase y 2 de "Start here"), con `node tools/gen_guides.js`; el póster de
  #mod-news, con `node tools/gen_guides.js news`.
- **Guías completas:** las tablas de armas, armaduras, accesorios y jefes de las 24 las escribe `node tools/gen_guide_tables.js` con los
  datos del juego; los párrafos de esas secciones, a mano. `progression-guide.md` al día (Prototype-01, metales, menús, topes).
- **Discord:** `tools/discord.ps1 guides` manda una imagen por mensaje (8 por subclase, 4 "Start here"). Anuncio, noticia y póster en
  `docs/discord-posts/2026-12-26-0.12-*`. Las tres simulaciones pasan; **nada publicado**.
- **Prueba cambiada:** `DiscordGuideCardsSourceSmokeTest` pide las imágenes nuevas y comprueba las guías contra el juego (cambió la regla).
- **Textos del juego:** 27 palabras en español dentro de frases en inglés (Gancho, Escudero, Remate) pasan a Hook, Guardian y sacrifice.
  `FighterComboSourceSmokeTest` busca ahora "Hook" en la frase del Eterno.
- **`tools/mp-server-smoke.ps1` arreglado:** activaba "Eternia" y el mod se llama "ETERNIA" desde la 0.5, así que el servidor arrancaba sin él.
- **Verificación:** compila; 234/234 pruebas; el `.tmod` de la 0.12 carga en un servidor aislado. **No probado en el juego.**

## 2026-12-26 - Recetas que parten de lo que ya llevas (D-083)

- **Objetivo:** el dueño: "guarda el commit y sigue con las recetas".
- **Archivos principales:** los `AddRecipes()` de 115 armas y 40 sets (120 piezas), `BattleTonic.cs`, `EterniaRecipeGroups.cs` (grupo
  nuevo: Corrupt Hunter o Crimson Hunter), `tools/gen_recipe_lines.js` y `docs/recetas-linajes.md` (nuevos).
- **Cambios:** 244 de 313 armas y piezas con receta salen de una anterior; la línea más larga tiene 7 pasos. Cada receta pide menos
  lingotes que antes (el arma vieja ocupa su lugar).
- **Sin cambios:** estaciones, daño, precios, botines y premios de promoción.
- **Pruebas:** nueva `RecipeLinesSourceSmokeTest` (todo sale de algo anterior que se puede volver a hacer, sin vueltas ni saltos).
- **Verificación:** compila; 234/234 pruebas. **No probado en el juego.**

## 2026-12-26 - Las invocaciones no se quedaban, y otros fallos que ninguna prueba veía (D-084)

- **Objetivo:** el dueño: "checas las armas de invocador, porque me meti quise invocar las nuevas invocaciones pero no salian y los
  latigos deplano no funcionan bien".
- **Causa de las invocaciones:** legión, drones y criaturas domadas duraban UN tick. Su efecto pregunta "¿hay alguna fuera?" y la
  respuesta se borraba en `ResetEffects`; el motor revisa los efectos justo después, antes de que las invocaciones se muevan y digan
  que están. Ahora se guarda la respuesta del tick anterior. **El fallo es del 2026-07-14: también está en la 0.11 publicada y en la
  0.11.2 preparada** (comprobado ejecutando ese código).
- **Causa de los látigos:** el de otra subclase moría en el aire sin avisar (D-084).
- **Otros fallos encontrados con el banco y arreglados:** el Molten Lash, con el botón apretado, giraba su anillo de fuego sin nadie
  cerca (ahora solo con un enemigo cerca, y si se aleja sale detrás de él); el Slime domado saltaba por encima de un enemigo quieto sin
  darle nunca y el Unicornio se paraba a un paso; la bala del Vortex Ripper se saltaba al enemigo a ciertas distancias (las balas
  golpean ya la línea que recorren); lo que escupe el agujero del Singularity Rifle no daba a quien tenía encima.
- **Herramienta nueva:** `tools/engine-bench.ps1` usa un arma en el motor real, sin abrir el juego, y dice qué daño hace, a qué
  distancia y qué se queda fuera. No toca la carpeta Mods ni las partidas.
- **Comprobado con él:** 14 invocaciones, 19 látigos, 23 criaturas domadas y todas las armas de las otras nueve subclases terminadas, con
  los dos botones: ninguna da errores. Las armas de las seis subclases sin terminar no se
  pueden usar todavía (D-061), tampoco los grimorios: esas no se probaron.
- **Pruebas:** nueva `SummonStaysSourceSmokeTest`; `BeastTamer` pedía la forma antigua de avisar (la regla cambió).
- **Verificación:** compila; 234/234 pruebas. **No probado en el juego ni en multijugador.**

## 2026-12-25 - Los minerales dibujados otra vez (D-082)

- **Objetivo:** el dueño: "guarda el commit y sigue con los minerales".
- **Archivos principales:** `tools/gen_ores.js` y `tools/ore-frames.js` (nuevos); 21 PNG: seis bloques, seis menas, seis lingotes,
  Soul Alloy, Energy Crystal y Energetic Fragment; `Content/Tiles/Ores/*.cs` (polvo y color del mapa).
- **Cambios:** cada mineral tiene su formación y su silueta. La veta tiene contorno contra piedra y aire, y tierra que entra por los
  lados de tierra. `gen_ores.ps1` se para con un aviso (borraría el arte nuevo); `gen_items.ps1` ya no dibuja esos tres objetos.
- **Cómo se supo qué es cada celda:** ejecutando el `WorldGen.TileFrame` real del tModLoader instalado sobre 400 000 entornos al azar
  y apuntando los vecinos de cada celda elegida. `ore-design.md` decía que no era deducible: lo es.
- **Fallos corregidos de paso:** el polvo y el mapa seguían siendo los de las menas de vanilla prestadas (Animite, de latón, soltaba
  polvo verde y salía verde en el mapa; Revenite, verde, rojo; Wraithite, carmesí, naranja y violeta).
- **Sin cambios:** dónde salen, cuánto, qué pico piden, precios y recetas.
- **Pruebas cuya regla cambió:** `OreSprite` exigía que cada fotograma fuera un bloque entero; ahora exige borde macizo donde toca su
  mena o tierra, y contorno oscuro donde no.
- **Verificación:** compila; 232/232 pruebas; visto en un trozo de mundo pintado con las celdas que elige el juego. **No probado en
  el juego.**

## 2026-12-25 - Las rarezas y la llegada de un jefe raro (D-081)

- **Objetivo:** el dueño: "quiero que mejores la animacion de rarezas y la animacion de pantalla cuando sale un boss de cierta rareza".
- **Archivos principales:** `Content/Rarities/` (nuevo: `RarityAura`, `RarityBadge`, `RarityText`, `BossRarityScenes`,
  `Silhouette`…), `Content/UI/BossRarityBannerUI.cs` (rehecho), `Content/Globals/EterniaGlobalNPC.cs` y
  `EterniaAffixGlobalItem.cs`; arte en `tools/gen_rarity.js` (nuevo).
- **Cambios:** siete auras y seis escenas de jefe, cada una con su motivo; nombre animado letra a letra; bajo el nombre, el nivel y
  "1 boss in N", calculado de la misma tabla que tira la rareza. El primer enemigo Legendary o mejor que entra en pantalla
  saluda con un estallido. Si el Prototype-01 sale raro, su rareza cae en el mismo instante de su entrada y escribe el nombre.
- **Fallos corregidos de paso:** el aura salía descentrada, usaba el cuerpo equivocado en las formas del Prototype-01, aparecía en
  el bestiario y en cada trozo de los gusanos; los Gemelos y las partes del Señor de la Luna se pisaban el cartel.
- **Sin cambios:** probabilidades, vida, daño, experiencia y colores de cada rareza.
- **Pruebas cuya regla cambió:** `RarityVisuals` (el borde es el contorno del sprite, ya no copias que se atenúan) y `WeaponAffixes`
  (el estallido es `RarityAura.Burst`; se quitó `TierDust`). Nueva: `RarityLooksSourceSmokeTest`.
- **Verificación:** compila; 232/232 pruebas; visto en un banco que dibuja con el código real, de día y de noche. **No probado en el
  juego ni en multijugador.**

## 2026-12-25 - Las 48 armaduras dibujadas otra vez (D-080)

- **Objetivo:** el dueño: "quuiero que mejores los sprites de las armaduras"; "guarda el commit y sigue con las armaduras".
- **Archivos principales:** `tools/armor-forge.js` (nuevo: piezas con volumen, telas, brazos, piernas, falda y espalda), los 48
  de `tools/armor-sets/`, `tools/armor-kit.js` y `tools/gen_armor_sets.js`; sus PNG en `Content/Items/Armor` y la copia de
  iconos en `docs/armor-reference`.
- **Cambios:** cada set tiene un casco con contorno propio, tres materiales y algo en la espalda que se mueve al andar
  (hoja `_Back` en 47 de 48; antes 11). El icono de las faldas de mago ya parece una falda. Ningún número ni bono cambia.
- **Pruebas:** ninguna regla cambió. Las hojas `_Glow` viejas de 11 piezas habrían quedado encima del dibujo nuevo: esas piezas
  tienen ahora su propia luz, así que no hubo que borrar nada.
- **Verificación:** compila; 231/231 pruebas; vistas puestas (de pie, salto, golpe, andando, de noche) en la vista previa. **No
  probado en el juego.**
- **Pendientes:** `PENDIENTES_Y_RIESGOS.md` ("Las 48 armaduras, segunda vuelta"): sobre todo, con alas puestas.

## 2026-12-25 - Prototype-01, segunda vuelta: cuerpo con articulaciones, series y ataques nuevos (D-079)

- **Objetivo:** el dueño: "primero que todo mejora el boss prototipo 1, en cuestion de patron de ataques y diseño y todo".
- **Archivos principales:** `Content/NPCs/Bosses/PrototypeRig.cs` (nuevo: el esqueleto), `PrototypeChainedForm.cs` (nuevo: el 01
  sin Alma ya es una forma más), `PrototypeForm.cs` (partitura, descanso, oscuridad), `PrototypeBoss.cs`, `Prototype01.cs`
  (cinco cabezas), las cuatro formas; en `Content/Projectiles/Bosses`, `PrototypeCourtSword`, `PrototypePlantedArrow` y
  `PrototypeCageRib` (nuevos), `PrototypeChainLash`, `PrototypeBladeStrike`; `tools/gen_prototype.js` y `tools/prototype/` (nuevos).
- **Cambios:** cinco cuerpos redibujados con silueta y color propios; posturas por golpe; series fijas por fase con un
  descanso de defensa 0 al final de cada una; once ataques nuevos contando el descanso; cabeza propia en el mapa. La vida,
  los daños de antes, el botín y las entradas no cambian. En el Códice sale con el cuerpo nuevo.
- **Pruebas cuya regla cambió:** `BossPrototype` (el latigazo sale de la muñeca del esqueleto), `PrototypeEntrance` (las cadenas del
  encadenado son `DrawBonds`), `PrototypeForms` (partituras en vez de listas al azar) y `BossSprite` (344x384, piezas, cinco
  cabezas; además tarda 1 s en vez de 28). Nueva: `PrototypeRigSourceSmokeTest`.
- **Verificación:** compila; 231/231 pruebas; visto en un banco de pruebas que mueve el código real del jefe (entradas, ataques,
  descansos y muertes de las cinco formas) y en la vista previa del Códice. **No probado en el juego ni en multijugador.**
- **Pendientes:** `PENDIENTES_Y_RIESGOS.md` ("Prototype-01, segunda vuelta") y lo que ya nadie usa (preguntar antes de borrar): las
  hojas `Prototype01_<Forma>Arm.png` y `Prototype01_RangerHand.png`, y las funciones `Draw01*` de `gen_bosses.ps1`.

## 2026-12-25 - Estandartes, drones y silbato: la última familia de armas (D-077 y D-078)

Con el permiso del 2026-12-24 (terminar y guardar todas las armas sin preguntar). Con esta, todas las armas de
`identidad-armas.md` pelean a su manera y están redibujadas.

- **Formación:** las invocaciones de un jugador saben su puesto (`SummonRanks`), igual en todas las pantallas.
  `LegionMinionPlayer` y `DroneMinionPlayer` guardan lo que comparten (la llama, la carga, el enemigo iluminado, la nave).
- **Legión:** enjambre, falange que para disparos, piedra que cae, abrazo, anillo con hilos, caballería y sombra.
- **Drones:** foco, pasadas, cerca eléctrica, bombarderos, francotirador, salva y cuña. Tienen cargador: salen llenos y
  recargan sin enemigos cerca (guardan como mucho dos tandas).
- **Clic derecho nuevo:** la gran llama (Wisp Lantern), la carga (Phantom Reliquary) y la nave de guerra (Omega).
- **Silbato:** mantenido, la manada viene a tu lado y tres segundos nada la daña (una vez cada doce).
- **Dibujo** (`LegionStandards.js`, `DroneKits.js`, `TamerWhistle.js`): las 15 armas, las 14 criaturas y la nave, nuevas.
  `gen_summons.ps1` ya no pisa los que se dibujan ahí.
- **Balance:** ningún daño cambia. Con su clic derecho, sobre un enemigo: la llama 1,67 veces dejarlos solos, la carga 1,13 y
  la nave 1,5 mientras dura; el tope es 1,7 (D-025).
- **Pruebas:** nueva `SummonMoves`. Ninguna regla vieja cambió.
- Verificación: compila y pasan las 230 pruebas; vistos en el banco. **No vistos dentro del juego ni en multijugador.**

## 2026-12-25 - Los 19 látigos: cada uno pelea a su manera y se ve de verdad (D-077 y D-078)

Con el permiso del 2026-12-24 (terminar y guardar todas las armas sin preguntar).

- **Gestos:** 14 en `Projectiles/Summoner/WhipMoves`, sobre dos bases (`WhipSpell` y `HeldWhip`), más el salto de una
  criatura (`CreatureLeap`, cinco órdenes) y lo que se recuerda entre golpes (`WhipMovePlayer`). El látigo ya puede
  doblarse a su manera (`BaseEterniaWhipProjectile.Bend`). Lo que hace cada uno lo dice `WhipGestures`, con los números
  del código.
- **El chasquido, en la punta:** el efecto y el gesto salían a mitad del golpe, cuando el látigo aún está enrollado sobre la
  mano. Ahora salen con el látigo estirado (`CracksAt`). El sonido sigue siendo el de vanilla y suena antes.
- **Arreglo:** las púas del Thorn Lash salían hacia atrás desde el 2026-12-17 (sin publicar en la 0.11; van en la
  0.11.1 equivocada).
- **Lo que manda un látigo no es una invocación:** marca al enemigo como el látigo y no llena la barra de Command.
- **Dibujo** (`SummonerWhips.js`, `ThornLash.js` y el kit `weapon-whip.js`): los 19 redibujados, de 40x40 a 52x52, cada uno
  con su silueta, y los 19 látigos en uso.
- **Balance:** Bloodfang Whip 31 → 25 y Fusion Lash 52 → 38: con el gesto pasaban de 1,7. Los demás no cambian de daño. El gesto
  bien hecho sobre un enemigo va de 0,93 (Leather Lash) a 1,56 (Tech Whip) veces la vanilla de su etapa.
- **Pruebas:** nueva `WhipMoves`. Cambió la regla de dos: `SummonSprite` (iconos de promoción de 52x208, antes 40x160) y
  `WhipPunchLooks` (el chasquido va con el látigo estirado, no a la mitad).
- Verificación: compila y pasan las 229 pruebas; vistos en el banco. **No vistos dentro del juego ni en multijugador.**

## 2026-12-25 - Las 22 armas de energía: cada una pelea a su manera y se ve de verdad (D-077 y D-078)

Con el permiso del 2026-12-24 (terminar y guardar todas las armas sin preguntar).

- **Gestos:** 33 archivos en `Projectiles/Ranger/EnergyMoves` sobre dos bases (`EnergyMove`, un `GunSpell` que sabe dónde
  está el cañón, y `HeldEnergy`, un `HeldSpell` que paga calor mientras se mantiene). Lo que hace cada una lo dice
  `EnergyGestures`, con los números del código; el calor y su firma siguen siendo los de siempre.
- **Calor:** un clic derecho que vale por varios tiros paga el calor de todos, y uno que no dispara no paga nada
  (`EnergyShooterPlayer`: `HeatShots`, `PayUse`, `Vent`). El vapor de la Pulse SMG baja el calor y funciona con el arma
  bloqueada.
- **Dibujo** (`EnergyGuns.js`): las 22 redibujadas, más grandes, cada una con su silueta; sus cuadros son su estado.
- **Balance** (`EnergyDpsSourceSmokeTest`, ampliada): con el gatillo no cambió nada (0,92 a 1,00 veces la vanilla de su
  etapa). La prueba ahora mide también el gesto bien hecho sobre un enemigo: de 1,02 (Celestial Beam) a 1,60 (Singularity
  Rifle), tope 1,7.
- **Multijugador:** solo el servidor borra disparos enemigos, y nunca los de rayo o los grandes (`EnergyMove.Loose`).
- **Pruebas:** nueva `EnergyMoves`. No cambió ninguna regla vieja.
- Verificación: compila y pasan las 228 pruebas; vistas en el banco. **No vistas dentro del juego ni en multijugador.**

## 2026-12-24 - Los 9 prototipos del laboratorio: cada uno pelea a su manera y se ve de verdad (D-077 y D-078)

Con el mismo permiso. Las armas de fuego, en `76b8d58`; los prototipos, en `ed02b40` y el commit siguiente.

- **Base nueva:** `PrototypeGun` (un `GunnerGun` que siempre convierte su munición). Lo que cada uno deja en el mundo
  está en `Projectiles/Ranger/LabMoves` (13 archivos sobre `GunSpell`, `LabRay` y `HeldSpell`); lo que hace lo dice
  `LabSignatures` con los números del código.
- **Dibujo** (`LabGuns.js`): los 9 redibujados; sus cuadros son su estado.
- **Balance** (`LabDpsSourceSmokeTest`, nueva; nunca se habían medido e iban de 0,65 a 1,1 veces): con el gatillo, de 0,86
  a 0,96 veces la Minishark (los 3 primeros) o la Phoenix Blaster (los demás); jugados como piden, hasta 1,66 (tope 1,7).
  Daño: Coil 13 → 20, Spark 10 → 11, Electromagnetic 24 → 38, Tesla 14 → 15, Pulse 19 → 12 (más su explosión), Plasma
  Shotgun 10 → 9, Photon 26 → 28, Railgun 55 cada 42 → 78 cada 36, Cannon 34 → 68.
- **Pruebas:** nuevas `LabDps` y `LabMoves`. Cambió la regla y por eso la prueba en `GunRounds` (los prototipos son
  `PrototypeGun`; la luz del Photon rebota), `GunMoves` y `HeldWeapons` (conocen la base nueva).
- Verificación: compila y pasan las 227 pruebas; vistos en el banco. **No vistos dentro del juego ni en multijugador.**

## 2026-12-24 - Las 17 armas de fuego: cada una pelea a su manera y se ve de verdad (D-077 y D-078)

Con el mismo permiso ("si haz comit a todo y termina todas las armas, no me preguntes"). Los arcos, en `1c4a1ae`.

- **El gesto** (`GunnerGun.Gesture`, `SecondUse` para el clic derecho, `Ready` para el arma vacía o fuera de la mano):
  19 archivos nuevos en `Projectiles/Ranger/GunMoves` sobre `GunSpell`, y `GunMovePlayer` (la sombra, el ritmo, los
  saltos y el esquive de la kata). Nada de eso cuenta como disparo: los puntos débiles y Dead Eye no lo leen.
- **Dos en las manos:** `IHeldWeapon.HeldPair` dibuja la segunda arma (Twin Derringer, Twin Vortex).
- **Textos:** `GunSignatures` dice qué hace cada botón con los números del código.
- **Dibujo** (`GunslingerGuns.js`, `Chatterbox.js` y la Nullsteel en `RangerBows.js`): los cuadros son lo que el arma
  lleva dentro. La Scrap se deshace con cada par de balas, la bestia del Chatterbox tiene hambre o los carrillos
  llenos, el tambor del Mythril se abre y brilla, el farol del Spectral se queda a oscuras cuando sale el fantasma.
- **Balance** (`GunDpsSourceSmokeTest`, leído del código): con el gatillo, de 0,86 a 0,99 veces la vanilla de su etapa;
  jugada como pide, de 1,09 a 1,53 (tope 1,7). Daño: Scrap 7 → 9, Mythril 40 → 66 (ahora tiene seis balas y recarga),
  Training Pistol 30 → 38, Storm 24 → 25, Singularity 50 → 43 (los cañones ponen el resto).
- **Pruebas:** nueva `GunMovesSourceSmokeTest`. Cambió la regla y por eso la prueba en `GunDps` (mide también jugada),
  `GunRounds` (el colmillo del Rattler sigue a la víbora) y `HeldWeapons` (el clic derecho va por `GunnerGun`).
- Verificación: compila y pasan las 225 pruebas; vistas en el banco. **No vistas dentro del juego ni en
  multijugador.** Las guías del Gunslinger esperan a la 0.12.

## 2026-12-24 - Los 19 arcos: cada uno dispara a su manera y se tensa de verdad (D-077 y D-078)

Con el mismo permiso ("si haz comit a todo y termina todas las armas, no me preguntes"). Las malditas, en `de1874d`.

- **El gesto** (`ArcherBow.Gesture`, `SecondUse` para el clic derecho y `OnArrowGround` para la flecha que toca el
  suelo): 23 piezas nuevas en `Projectiles/Ranger/BowMoves` sobre `BowSpell`, `StuckSpell` (lo que se queda en el
  enemigo), `SkyShot` (lo que cae del cielo) y `BowDraw` (la cuerda que se mantiene). Todo sigue siendo flecha: la presa,
  la distancia y la Concentración lo leen.
- **Textos:** `BowSignatures` dice qué hace cada botón con los números del código; el `.hjson` guarda una línea corta.
- **Dibujo** (`tools/weapons/ArcherBows.js`, nuevo): cinco cuadros que son la cuerda (reposo, flecha puesta y tres de
  tensión); las palas se doblan, la cuerda hace su V y cada arco despierta lo suyo: el halcón pliega las alas, la lava
  sube, el corazón se hincha, el cráneo abre las fauces, sale el sol. `RangerBows.js` se queda con las dos ballestas.
- **Balance** (`BowDpsSourceSmokeTest`, leído del código): cuerda normal, de 0,86 a 0,98 veces la vanilla de su etapa;
  jugado como pide, de 1,08 a 1,49 (tope 1,7). Jungle Stinger 8 → 7 y Frostpiercer 32 → 26: su firma ya paga el resto.
- **Pruebas:** nueva `BowMovesSourceSmokeTest`. Cambió la regla y por eso la prueba en `BowDps`, `ArcherArsenal`,
  `ArcherConcentration` y `HeldWeapons`.
- Verificación: compila y pasan las 224 pruebas; vistos en el banco. **No vistos dentro del juego ni en
  multijugador.** Las guías del Archer esperan a la 0.12.

## 2026-12-24 - Las 13 armas malditas: cada una maldice a su manera y lo enseña (D-077 y D-078)

Con el mismo permiso ("si haz comit a todo y termina todas las armas, no me preguntes"). La magia infinita, en `67a93e1`.

- **El gesto** (`CurseWeapon.Gesture`, y `SecondUse` para el clic derecho, que gasta lo que ya está en el mundo, sin
  Energía): 19 maldiciones nuevas en `Projectiles/Curses` sobre `CurseSpell` y `HeldCurse`; `CurseArt` guarda sus colores.
- **Textos:** cada arma dice qué hace cada botón (`CurseSignatures.TextOf` y `SecondOf`), con los números del código.
- **Dibujo** (`tools/weapons/CurseArsenal.js`, rehecho): muñeco con clavos, libro con boca, ganchos con una boca, sol
  hueco, libro cocodrilo, esqueleto abrazado al códice, hueso con brasero, libro de siete lados, pozo con tentáculos,
  cabeza de sabueso, prensa, reloj con guadaña y cara cosida. En doce, los cuadros enseñan el estado.
- **Balance** (`MagicDpsSourceSmokeTest`, leído del código): sin jugarla, de 0,65 a 0,99 veces la vanilla de su etapa;
  jugada como pide, de 1,04 a 1,55 (tope 1,7). Cursed Apprentice Tome 28 → 40, Eclipse Staff 7 → 8.
- **Pruebas:** nueva `CurseMovesSourceSmokeTest` (gestos sin compartir, límites, red, dibujo y silueta únicos). Cambió la
  regla y por eso la prueba en `CurseSignatures`, `CurseArsenal` y `MagicDps`.
- Verificación: compila y pasan las 223 pruebas; vistas en el banco. **No vistas dentro del juego ni en
  multijugador.** Las guías del Cursed Mage esperan a la 0.12.

## 2026-12-24 - Las 9 armas de la magia infinita: cada una lanza a su manera y lo enseña (D-077 y D-078)

Con el mismo permiso ("si haz comit a todo y termina todas las armas, no me preguntes"). Los bastones, en `cfa6313`.

- **El gesto** (`InfinityWeapon.Gesture`, y `SecondUse` para el clic derecho, que gasta lo que ya está en el mundo, sin
  maná): 11 hechizos nuevos en `Projectiles/Infinity` sobre `InfinitySpell` y `HeldSpell`; `PureMana` guarda sus colores
  y el maná que devuelven.
- **Regla nueva:** un clic derecho gratis no llena el pozo (`InfinityMagePlayer.OnConsumeMana`).
- **Dibujo** (`tools/weapons/InfinityArsenal.js`, rehecho): candelabro, luna, cáliz sobre un libro, tres cuernos, cuadrado
  fractal, anillo trenzado, garra con agujero negro, códice y libro de talismanes. En las nueve, los cuadros son estado.
- **Balance** (`MagicDpsSourceSmokeTest`, leído del código): mantenida, de 0,58 a 1,00 veces la vanilla de su etapa;
  jugada como pide, de 0,90 a 1,67 (tope 1,7). Infinity Tome 26 → 38. El cristal del Recursion va más lento (12 → 8,5).
- **Pruebas:** nueva `InfinityMovesSourceSmokeTest` (gestos sin compartir, límites, red, dibujo y silueta únicos). Cambió la
  regla y por eso la prueba en `InfinityArsenal` y `MagicDps`.
- Verificación: compila y pasan las 222 pruebas; vistas en el banco. **No vistas dentro del juego ni en
  multijugador.** Las guías del Infinity Mage esperan a la 0.12.

## 2026-12-24 - Los 19 bastones: cada uno lanza a su manera y lo enseña (D-077 y D-078)

Con el permiso de "si haz comit a todo y termina todas las armas, no me preguntes". Los escudos, en `56c8ae6`.

- **El gesto** (`ElementalStaff.Gesture` y `StaffCast`): un bastón recibe el uso ya resuelto (elemento, infusión, daño) y
  hace lo suyo; el que no tiene gesto dispara el rayo de siempre. 33 hechizos en `Projectiles/Mage`, sobre tres
  bases: `StaffSpell` (golpe mágico con su elemento), `HeldSpell` (lo que dura mientras mantienes) y `WaitingBlast`
  (lo que espera a que lo enciendan). `Globals/ElementalReactionNPC.cs`: la marca de elemento y las seis reacciones.
- **Dibujo** (`tools/weapons/ElementalArsenal.js`, `ElementalSageScepter.js`, `MageScepters.js`): los 19 rehechos con la
  forja; en ocho de ellos los cuadros son estado (piedras o clavos que faltan, página, carga, estación). El Árbol
  del Mundo sale de `tools/gen_world_tree.js` (cuatro edades por cuatro estaciones).
- **Balance** (`MagicDpsSourceSmokeTest`, ahora con dos medidas leídas del código): mantenido sin pensar, de 0,87 a 1,00
  veces la vanilla de su etapa; jugado como pide, de 0,94 a 1,64 (tope 1,7). Cambian dos daños: Spark Rod 13 → 14 y
  Elemental Sage Scepter 38 → 31 (la reacción suma aparte).
- **Textos:** `ElementalSignature` dice cómo se juega cada uno, con los números sacados del código; tooltips nuevos para
  la varita, Revenite y Nullsteel en `en-US.hjson`.
- **Pruebas:** nueva `StaffMovesSourceSmokeTest` (gestos sin compartir, límites, red, dibujo y silueta únicos). Cambió la
  regla y por eso la prueba en `MagicDps`, `ElementalArsenal`, `ElementalAttunement`, `MagicLooks` y `HeldWeapons`.
- Verificación: compila y pasan las 221 pruebas; vistos en el banco. **No vistos dentro del juego ni en
  multijugador.** Las guías del Elementalist esperan a la 0.12.

## 2026-12-24 - Los 13 escudos: cada uno pelea a su manera y lo enseña (D-077 y D-078)

El dueño: "si, guarda el commit y sigue con los escudos", y luego "si haz comit a todo y termina todas las
armas, no me preguntes".

- **El gesto** (`Projectiles/Held/ShieldMove.cs`, base; `Projectiles/Guardian/Moves/`, once): con el clic derecho,
  con el aura levantada o sin ella. Si el escudo deja el brazo (lanzado, bajo los pies, clavado) no hay aura
  (`DefensiveAuraProjectile.Stands`), y se rearma al volver.
- **Lo que sueltan** (`Projectiles/Guardian/ShieldEcho.cs`, base): ParryCrescent, JawTrap, FrostPath, EmberRing,
  HolyDome, ResonanceWave, MirrorRay, RootWall, MoonWave y AegisWall. `ShotWard` para disparos pequeños.
- **Estado** (`Players/ShieldMovePlayer.cs`): golpes guardados, parada, cobertura, desaparición y descanso.
- **Dibujo** (`tools/weapons/<Nombre>.js`, los 13 rehechos con la forja; la forja gana `oval` y `bulge`): en la mano,
  los cuadros son estado (`HeldFrame`). El Eternal Aegis pasa de 4 a 5 cuadros. Tamaños de 36 a 48 píxeles.
- **Balance** (sobre un enemigo, contra el aura sola): los gestos libres, de 1,00 a 1,33 veces; los que viven de
  los golpes que recibes, de 1,33 a 2,00 en el mejor caso. El daño base no cambia.
- **Pruebas:** nueva `ShieldMovesSourceSmokeTest` (gestos sin compartir, balance, red, dibujo y silueta únicos);
  `WeaponMoves` conoce `ShieldMove`, y `ShieldAura` acepta la regla nueva (la protección pide el escudo en el brazo).
- Verificación: compila y pasan las 220 pruebas; vistos en el banco. **No vistos dentro del juego ni en
  multijugador.** Las guías del Guardian esperan a la 0.12.

## 2026-12-24 - Los 13 puños: cada uno pelea a su manera y lo enseña (D-077 y D-078)

El dueño: "si, guarda el commit y sigue con los puños". Las espadas redibujadas, en `a6fd52e`.

- **Movimientos** (`Projectiles/Held/FistMove.cs`, base; `Projectiles/Fighter/Moves/`, nueve): el arma es el
  cuerpo (dos manos, inclinación, piernas) y el golpe cae como un puñetazo: Combo, compuertas y la firma de
  cada puño. LimbStrike, BoxerStep, OnePunch, ThornClimb, EmberRush, BeastGrip, GroundPunch, ExactFlash y NerveTouch.
- **Fuera de la mano** (`Projectiles/Fighter/`): ThrownBody, IceRow, NightDouble, PressurePoints, HollowCrash y
  TitanArms. `NPCs/GrippedNPC.cs`: el enemigo agarrado no actúa ni hace daño. `Players/FistMovePlayer.cs`: la
  pose, la esquiva y a quién te subes.
- **Dibujo** (`tools/weapons/Fists.js`, rehecho): un solo diseño por puño visto en tres imágenes: icono (40×36), mano
  puesta (`_Worn`, 34×32, nueva; la dibuja `Systems/WornFist.cs`) y puñetazo (`_Punch`, 36×36). Los cuadros
  de la mano son estado: respiraciones, calor, racha, pares de brazos.
- **Balance:** cada gesto rinde de 0,98 a 1,28 veces los puñetazos normales del mismo tiempo; lo que pide
  acertar el momento, 1,51 (contragolpe) y 1,57 (destello exacto encadenado). El daño base no cambia.
- **Textos:** los 13 dicen su gesto en `en-US.hjson`; los porcentajes salen del código (D-040).
- **Pruebas:** nueva `FistMovesSourceSmokeTest`; ajustadas `WeaponMoves`, `HeldWeapons`, `FistPunchIdentity` y
  `WeaponAnimation` (conocen la hoja `_Worn` y los movimientos de los puños).
- Verificación: compila y pasan las 219 pruebas; vistos en el banco. **No vistos dentro del juego ni en
  multijugador.**

## 2026-12-24 - Las 21 espadas redibujadas: el dibujo cuenta cómo pelean (D-078)

El dueño: "osea si esta bien pero te falta mejorar los sprites tmb". Las 18 se guardaron en `3a70eb8`.

- Fallos del arte anterior: el mismo molde para todas, hojas planas, dientes borrosos de 1 píxel, puntos
  sueltos, y un dibujo que no decía qué hace el arma.
- `tools/weapon-forge.js` (nuevo): hojas, tubos, bolas y placas con volumen, luz desde el lomo y rampas por
  material. Los 21 diseños de `tools/weapons` rehechos sobre él; mismos tamaños, fotogramas y ritmos.
- `<Arma>_Hilt.png` en cinco espadas: `WeaponGlow.Hilt` la busca y `HeldMove.DrawSword(hilt: true)` la dibuja;
  antes se recortaba un cuadrado del sprite, que con las guardas nuevas cortaba por la mitad.
- Los fotogramas son estado: `ShoulderCleave` dibuja el de su carga y `TriggerCut` el de sus celdas (fuera los
  cartuchos pintados encima). `SawBite` ya no pinta dientes sobre los del sprite: solo un brillo al serrar.
- Pruebas: `HeldWeapons` vigila las empuñaduras sueltas; `SwordSprite` no las mide como espadas.
- Verificación: compila y pasan las 218 pruebas; medidas con `sprite_check` y vistas en el banco. **No vistas
  dentro del juego.**

## 2026-12-24 - Las 18 espadas que faltaban, cada una a su manera (D-077)

El dueño: "si, guarda el commit y sigue con las demas armas". La muestra se guardó en `0f96e66`.

- 18 movimientos nuevos en `Projectiles/Warrior/Moves` y cuatro cosas propias (`CorruptMaw`, `PlantedThorn`,
  `RevenantHeart`, `ReturnedShot`), `MoveCombo` (rondas de golpes) y `TitanDropPlayer` (la caída).
- La base (`HeldMove`) gana: el filo golpea también lo que barrió desde el tick anterior (una hoja rápida
  se saltaba enemigos), `Reaches` (el efecto de un golpe ya no se pierde cuando la hoja recupera el tiempo),
  botones mantenidos, lanzar enemigos (lo decide el servidor) y seguir el cursor por red.
- Daño: la mejor forma de usar cada una queda entre 1,33 y 1,68 veces su vanilla (tope 1,7). Chlorophyte
  Hemoblade, Titan's Gutcleaver y Crimson Requiem se miden por primera vez; la Hemoblade estaba en 1,78.
- Pruebas que cambian porque cambió la regla: `HeldWeapons` (ninguna espada con el combo común), `SwordDps`
  (cada forma de usarla, y que cargar rinda), `SwordChargeRequiem` (la guillotina sale de `ShoulderCleave`),
  `WeaponMoves` (lo que promete cada una). `LocalizationContent` acepta el tooltip en bloque.
- Verificación: compila y pasan las 218 pruebas; reproducidas tick a tick en el banco. **No probado dentro
  del juego ni en multijugador.**

## 2026-12-24 - Siete armas con identidad propia (D-077)

El dueño: "si, guarda el commit y empieza con las 7". Las de D-069 se guardaron en `95a276f`; la muestra
va en su propio commit.

- Base nueva: `IHeldMoves` (la espada elige SU movimiento en cada uso), `HeldMove` (mano, filo, golpe, peso)
  y `ArtCells` (formas dibujadas por celdas de 2x2). `HeldSwingPlayer` y `HeldWeaponGlobalItem` los conocen.
- Daño frente a la referencia de cada una: Quicksilver Fang 1,59 / 1,67 / 1,41 (daga, espada, lanza);
  Bonewarden Sabre 1,45 y 1,28 sostenido; Exsanguinator 0,89 de la Meowmere (primera vez que se mide);
  Vortex Ripper 0,99 de la Chain Gun; monedas 1,09 de los puños; ronda del Molten Lash 0,97 del latigazo.
  El Book of Collapse no cambia: un golpe por lanzamiento, el mismo coste.
- Fallos encontrados antes de llegar al juego: el círculo del Vortex Ripper no se habría dibujado (en C#, una
  clase cuya base implementa la interfaz debe volver a nombrarla), las páginas al aire golpeaban a través
  de paredes, el fuego del látigo nacía pegado al jugador, y el anillo leía el Alma con el valor que se
  borra a mitad de tick (lo cazó `SoulInputTimingSourceSmokeTest`).
- Pruebas: nueva `WeaponMovesSourceSmokeTest`. Cambian porque cambió la regla: `HeldWeapons` y `SwordDps`
  (espadas sin combo común; se cuenta el mejor movimiento de cada una), `GunDps` (suma el 5 % de la
  estasis), `GunRounds` (solo `VortexLance` puede detenerse) y `ResourceTexturePaths` (lo dibujado por celdas).
- Verificación: compila y pasan las 218 pruebas; reproducidas tick a tick en un banco fuera del juego.
  **No probado dentro del juego ni en multijugador.**

## 2026-12-23 - El reporte de los estandartes vacíos (gros oeuf, #bug-reports)

El dueño: "checa en el discord el bug que hay y arreglalo". El reporte (0.11): el Eterno no sale en la
pestaña de casas, su estandarte está vacío y los de otros NPC se vuelven invisibles.

- Causa: la clase no llevaba `[AutoloadHead]`. El juego pide la cabeza -1 y el bucle que dibuja los
  estandartes se corta en el Eterno. Explica las tres cosas del reporte.
- Ya estaba arreglado desde el 2026-12-20 (commit `0220ee0`, por el minimapa), sin saber que también
  borraba los estandartes ajenos. La 0.11 publicada es del 2026-12-16: no lo lleva.
- Cambios de hoy: el comentario de `EternalNPC.cs` y `EternalNPCSourceSmokeTest` (ahora vigila a
  cualquier NPC de pueblo del mod).
- **0.11.1 preparada (D-076):** la 0.11 publicada más ese atributo, en
  `%USERPROFILE%\.eternia\release-0.11.1`, con `Publicar-0.11.1.bat`. Aquí suben también `build.txt`, las
  dos descripciones y `changelog.txt`. `TmodInspectSourceSmokeTest` solo admitía versiones de dos
  números: la regla cambia para aceptar tres.
- Verificación: el atributo, leído dentro de los dos `.tmod` (publicado: no; instalado: sí). Sin mirar
  en el juego.

## 2026-12-23 - Soul y Stats sobre el cielo del árbol (D-075)

El dueño: "ahora con esas mejoras tambien mejora el indice de soul y stats para que se vean igual que lo
que mejoraste de passive y codex". Fallos nombrados: tres placas de texto a la izquierda de Soul, ni rastro
de tu personaje; Stats eran cinco filas iguales donde no se veía el reparto; el "+" de la letra del juego
es un punto a ese tamaño.

- `Content/UI/SoulConstellation.cs` (nuevo): personaje, afinidades y camino. Con poco sitio, las
  piedras se achican, los nombres pasan debajo o el texto queda en el tooltip.
- `Content/UI/PlayerPortrait.cs` (nuevo): el personaje, como la ventana del tocador de vanilla
  (`Main.DrawClothesWindow`): cerrar el lote, `Immediate`, dibujar, y volver a abrirlo como lo tenía
  la capa. Luz plena con `socialIgnoreLight`. Si falla, no se vuelve a intentar y sale el emblema.
- `Content/UI/StatStar.cs` (nuevo): la estrella. `StatsUI`: tarjetas al lado; un solo `Spend` para la
  piedra y la tecla; el "+" dibujado en píxeles; en ventanas bajas, dos líneas en vez de tres.
- `Content/UI/SoulUI.cs`: la mitad izquierda nueva, filas que se reparten el alto, el Alma vacía con las
  cuatro clases. Los datos de la hoja (`Sheet`) no se tocaron.
- Verificación: compila; 217/217 (nueva `SoulConstellation`; tres cambiadas porque su regla cambió). Pintadas
  fuera del juego con las cuatro clases y en tres tamaños; los clics comprobados: +1, +10, todo, mantener
  pulsado gasta una vez, la piedra apagada no gasta.
- Pendientes/riesgos: el retrato NO se pudo probar fuera del juego (ahí va una figura de ejemplo). No está en
  el `.tmod` de las 19:37 (el que armó el dueño desde el juego).

## 2026-12-23 - El Códice, un camino de jefes y cada jefe en su sitio (D-074)

El dueño, tras ver el árbol: "se ve espectacular la vdd, ahora puedes mejorar el codex". Fallos
nombrados: una lista de 21 filas que pedía rueda y filtros; el jefe era su carita del mapa (30 px)
ampliada; no decía cómo se invoca a nadie, ni cuánto sube el tope, ni cuál es el siguiente; en Experto
prometía el botín suelto de Normal y no abría la bolsa; el botín que no cabía salía como "+N more".

- `Content/UI/BossRoad.cs` (nuevo): el camino, con el cielo, las piedras y las luces del árbol
  (`PassiveTreeArt`). Ida y vuelta por filas de 4; el Muro, en medio, es la puerta a Hardmode.
- `Content/UI/BossScene.cs` (nuevo): el jefe animado delante del paisaje de su zona. Fondos de mapa,
  retratos del bestiario y hojas de NPC del juego abierto; fotogramas y sitio de coronas, alas y brazos,
  como en `Main.DrawNPCDirect` 1.4.4.9. La hoja de la Reina Slime necesita un sombreador: se usa el
  cuerpo del Rey con luz roja sumada.
- `Content/Progression/BossGuide.cs` (nuevo): invocación, qué abre y cuánto sube el tope (de
  `LevelCapRules`, por nombre). `Content/Progression/BossLoot.cs` (nuevo): botín posible en este mundo
  (`CanShowItemDropInUI`) y contenido de la bolsa.
- `Content/UI/BossLogUI.cs`: la página, reescrita sobre lo anterior. La tabla BY RARITY y el tiempo
  para matarlo no cambian de cifras. `EterniaUI`: `DrawClipped` sabe reflejar y `SplitInTwo` sale de
  `PassiveUI`. `PassiveTreeArt`: `DrawChosen` y `DrawGem`.
- Verificación: compila; 216/216 pruebas (nueva `BossCodexPage`, que falla con cinco errores metidos a
  propósito; `BossLog` cambiada porque su regla cambió). La página, pintada fuera del juego en tres
  tamaños, los 21 jefes vencidos y sin vencer, y los clics en las piedras y en la llave.
- El Devorador y el Cerebro cuentan como un jefe (`BossGuide.TwinOf`): 19 en total.
- Pendientes/riesgos: sin ver en el juego y sin armar el `.tmod` (el juego estaba abierto). El botín de
  la vista previa era de ejemplo.

## 2026-12-23 - El árbol de pasivas, una espiral sobre un cielo (D-073)

El dueño, con una captura del título de Passive Tree: "podemos mejorar el arbol de habilidades ? lo
seinto muy basico y hay varios iconos q salen del margen". Fallos nombrados: tres rectas de tarjetas
de texto todas iguales (198x40), tan anchas que ningún zoom enseñaba un árbol entero; el mismo
icono en los 20 nodos de una rama; "CORE" en una caja; los nodos aparecían y desaparecían de golpe en
el borde. Boceto enseñado; el dueño: "si hazlo asi".

- `Content/Passives/PassiveTreeLayout.cs` (nuevo): solo geometría, en C# 5 y sin Terraria, para que la
  prueba la compile y ejecute. Cada rama sale del centro y se curva; cada anillo avanza lo justo para
  que ni los nodos ni sus nombres se toquen. También busca sitio libre para los rótulos.
- `tools/gen_passive_tree.js` (nuevo, codixel) → `Content/UI/PassiveTree.png`: engastes en gris (halo,
  cara, aro) que el juego tiñe. `Content/UI/PassiveTreeArt.cs` (nuevo): cielo, caminos, engastes,
  coste, nombres, rótulos, destello y las teclas de la vista; y `IconOf`, qué icono lleva cada nodo.
- `PassiveUI.cs`: vista con deslizamiento y zoom por pasos, árbol calculado una vez (antes, en cada
  fotograma), barra lateral con los puntos en oro, tarjeta por rama, 5 hitos y la leyenda; en pantallas
  pequeñas, la barra es más baja (120 en vez de 206) con las mismas tarjetas. Se compra al soltar.
- `EterniaUI.DrawClipped` y `EterniaIcons.DrawClipped` (nuevos): recortan en el marco sin tocar el
  SpriteBatch. `DrawPageTitle`: título 3 px más abajo. Iconos nuevos: Stone y Reach (48).
- Verificación: compila; 215/215 pruebas (2 nuevas; `PassiveNodeTypes` y `ResponsiveUILayout`
  cambiadas porque su regla cambió); la página, ejecutada y pintada fuera del juego con las cuatro
  Almas y tres tamaños de pantalla: 0 nodos encimados con la letra real, un clic aprende, un
  arrastre no compra. **No probado dentro del juego.**

## 2026-12-20 - Las páginas del menú: un solo tamaño, pestañas con icono y la pestaña Soul rehecha (D-072)

El dueño, con una captura de la pestaña Soul: "quiero que nos enfoquemos en todas estas interfaces si
puedes mejorarlas dimelas te puedes apoyar con pixel art tambien para la ui". Fallos nombrados: la
ventana cambiaba de ancho en cada pestaña y las pestañas flotaban encima; ningún dibujo dentro de las
páginas; textos en clave o cortados ("AWAKENS: WALL + LV 20", "V 0 · P 0 · Pr 0", "1 nodes", la frase del
Muro cortada); barras vacías en cada fila a +0 %; los puntos sin gastar en letra gris; tres afinidades
del Guerrero que llevan a subclases cerradas sin decirlo. Boceto enseñado; el dueño: "si hazlo".

- `tools/gen_ui_icons.js` (nuevo, codixel): 42 iconos de 12x12 píxeles de arte en
  `Content/UI/EterniaIcons.png`; `Content/UI/EterniaIcons.cs` (nuevo) los dibuja.
- `EterniaUI.HubPageWidth = 960`: Soul, Stats, Passives, Codex y Establo, del mismo tamaño. Las páginas
  del menú ya no llevan el cristal de arriba. `DrawTab` con icono y globito, `DrawSocket` y
  `DrawGoldButton` (nuevos). Las pestañas se apoyan en el marco (`EterniaHubUI.TabStrip`).
- `SoulUI`: título con el emblema, el camino de tres engastes, Mechanic en una línea antes de la
  promoción, afinidades con icono y subclase (las cerradas al final, "sealed"), filas en cero apagadas,
  botón dorado para los puntos.
- Pruebas: `UIIconSheetSourceSmokeTest` (nueva); cambiadas por la regla nueva CharacterSheet,
  EterniaHub, StatsPanelClarity, BeastTaming, LevelCaps y UIRework.
- **Después (el dueño: "Seguir con las otras"), Stats, Passives, Codex y Establo:** `EterniaUI.DrawPageTitle`
  (el título de las cinco páginas; CharacterSheet fija ahí el 1.0) y `DrawIconPill`; Stats con icono por
  estadística y "with the next one"; Passives con el icono de la rama en cada nodo (`DrawNodeIcon`, zoom
  ≥ 0,75) y placas de esquinas cortadas; Codex con filtros, pestañas, casillas y fichas con icono (fuera
  `DrawTitleBand`); Establo con chips de icono y la corona del líder. 4 iconos más (46).
- Compila; sin mirar en el juego.

## 2026-12-21 - El Eterno nuevo, en el juego

El dueño: "no he visto que cambie el sprite del eternal". El dibujo del manto vacío (concepto B, que el
dueño eligió el 2026-12-20) estaba solo en `tools/gen_eternal.js`; `node tools/gen_eternal.js` lo
escribe ya en `Content/NPCs/EternalNPC.png` (40x1400, 25 frames) y `EternalNPC_Head.png` (32x28; antes
28x28). Sus 14 colores de siempre (usa 13), sin cuerpo (D-050). Pasan EternalNPCSprite, PixelScale y las
demás de arte. `tools/gen_eternal.ps1` (el dibujo viejo) sigue ahí hasta que el dueño diga; correrlo
volvería a poner el viejo. Sin mirar en el juego.

## 2026-12-20 - El aura del Guardián, una barrera; el Eterno, redibujado (sin meter al juego)

- **El aura de los escudos** (`Content/Projectiles/Guardian/DefensiveAuraProjectile.cs`; el dueño:
  "mejora la animación del aura que genera para hacer daño"). Antes: una línea de 2 px fuera de la
  rejilla, polvo blanco de diamante y un brillo de 8 ticks en el pulso. Ahora, celda a celda en la
  rejilla 2x2 con `MagicPixel` en luz sumada: una barrera de hexágonos (`OnHexEdge`, dos rejillas
  desplazadas) más clara junto al borde; el borde con el círculo del punto medio (sin celdas
  dobles, que la luz sumada pintaría como nudos); el armado se cierra desde arriba; cada pulso
  lanza una onda (`DrawWave`: 7 ticks del escudo al borde, con los hexágonos de su estela
  encendidos) en todas las pantallas (el temporizador corre en todas; la onda del dueño pega), a
  pleno brillo si pegó; el borde "suena" al llegar, atenuado con `pulseInterval / 15`; chispas y
  un brillo pequeño en cada enemigo golpeado (`StrikeFx`; en las otras pantallas, en los enemigos
  dentro, `StrikeFxInside`); plantado, dorado con almenas (`DrawBattlements`) y el anillo de
  dentro; motas del color del escudo en vez de `DustID.GemDiamond`. `ShieldAuraSourceSmokeTest`
  fija el dibujo nuevo y prohíbe el polvo de diamante.
- **El Eterno, concepto B "el manto vacío"**: `tools/gen_eternal.js` (codixel) dibuja los 25 cuadros
  y el icono: la capucha con la punta caída hacia atrás, el manto abierto de la cara al borde sobre
  el vacío, las dos luces, la solapa con luz, el borde roto en lenguas de humo, el farol colgado de
  un zarcillo de sombra, una mota de alma que sube del farol. Solo sus 14 colores (el script se
  niega a escribir otro). Con `--out` escribe en otra carpeta para enseñarlo: aún no está en
  `Content/NPCs`.

## 2026-12-20 - La gota del Crimson Trail, más pequeña; el Eterno, en el minimapa

- Objetivo: el dueño, con capturas: la gota en MAX "quítala o hazla más pequeña, siento que no queda
  bien"; luego "el porcentaje se ve pequeño"; luego "bien ya quedó". Y "el eternal no sale su cabeza
  en el mini mapa".
- Archivos: `Content/UI/CrimsonTrailUI.cs`, `tests/CrimsonTrailSourceSmokeTest.ps1`,
  `Content/NPCs/EternalNPC.cs`, `tests/EternalNPCSourceSmokeTest.ps1`.
- Cambios: la gota pasa de 15x21 a 9x13 píxeles de arte; las cinco de alrededor, de 5x7-9x13 a
  3x4-5x8, con 3 píxeles de aire y un borde a medio camino de la sangre; chorros, goteo y derrame
  medidos desde el centro de la gota (`Centre`, `RunColumn`...); el número a escala 0,7 (era 0,5;
  0,42 un rato). El Eterno lleva `[AutoloadHead]`: su `_Head.png` existía pero nunca se cargaba
  (sin icono en el mapa, el minimapa ni el menú de casas desde siempre).
- Verificación: compila; las dos pruebas lo exigen (con el código viejo fallan). El dueño vio la gota
  y la aprobó; el minimapa, sin mirar.
- Lección: el dueño dijo que la entrada del Prototype "no se ve diferente": su juego corría el
  `.tmod` del día anterior. Mirar la hora de `Mods\ETERNIA.tmod` antes de rediseñar nada.
## 2026-12-20 - Los indicadores sobre el personaje, en su sitio con zoom y escala de interfaz

- Objetivo: el dueño, "si hazlos" (a: "¿arreglo los otros 15 indicadores que se descolocan con el
  zoom?"). La gota del Crimson Trail ya se había arreglado con `EterniaUI.WorldToUI`.
- Archivos: `Content/UI/EterniaUI.cs` (nuevo `OverPlayer`; la barra flotante), AdvancedSummoner,
  ArcherFocus, Berserker, CursedCorruption, ElementalAttunement, EnergyHeat, FighterCombo,
  GateOpening, GuardianBastion, Gunslinger, InfinityOverflow, LimitBreak, StunnerCharge y Virtuoso
  (`Content/UI/*UI.cs`), `tests/OverlayClampSourceSmokeTest.ps1`.
- Cambios: 19 sitios dejaban de usar `mundo - Main.screenPosition` (acierta solo con zoom e
  interfaz al 100 %; con otra escala el indicador se iba lejos del personaje). Los anclados arriba
  usan `WorldToUI(player.Top)`; los anclados al centro, `OverPlayer(player)`: convierte lo alto de
  la cabeza (`MountedCenter` - 21, comprobado en `tModLoader.dll`) y suma 21 en píxeles de
  interfaz, para que con zoom el indicador no se meta en la cabeza. Al 100 % no se mueve nada.
- Verificación: compila; la prueba prohíbe `- Main.screenPosition` en `Content/UI` salvo en
  `WorldToUI` (con el código viejo fallaba). Sin mirar en el juego.
## 2026-12-19 - El Crimson Trail es una gota de sangre

- Objetivo: el dueño: "que el crimsom trail no solo sea una barra que tal si lo hacemos algo mas
  visual como si fueran varias gotas de sangre o que sea una gota y cada vez se vea mas
  sangrienta"; con dos muestras delante, "la B pero agregarle gotas de diferentes tamaños
  alrededor".
- Archivos principales: `Content/UI/CrimsonTrailUI.cs` (reescrito: la gota de 15x21 píxeles de
  arte a 2x2, cinco gotas de alrededor en 20/40/60/80/100, coágulos, superficie que ondula, nivel
  que sube suave, escurrido desde 35, latido y goteo con el costo pagable, derrame en 100,
  estallido al gastar; `GuardedDraw`, `ClampWorldAnchored`). `tests/CrimsonTrailSourceSmokeTest.ps1`
  (exigía la barra; ahora la gota), guías del Espadachín en español e inglés.
- Decisión de sitio: al lado izquierdo del personaje y no encima, porque el Combo del Guerrero
  (`FighterComboUI`) ocupa el espacio de encima de la cabeza al pelear.
- Pendiente: el tema `bloodTheme` de `EterniaUI.DrawFloatingResourceBar` queda sin uso (preguntar
  antes de quitarlo). Sin jugar (pasos P2 en `PENDIENTES_Y_RIESGOS.md`).
- Primera prueba del dueño (captura): la gota salía ENCIMA del personaje. Causa: se colocaba con
  `mundo - Main.screenPosition`, que solo acierta con el zoom y la escala de interfaz al 100 %.
  Nuevo `EterniaUI.WorldToUI` (pasa por `Main.GameViewMatrix.TransformationMatrix` y divide entre
  `Main.UIScale`); la gota se pone a 16 px del borde izquierdo real del personaje y, si no cabe,
  a la derecha. La prueba lo exige. Otros 15 indicadores tienen el mismo problema (P2 en
  pendientes, falta el sí del dueño).

## 2026-12-19 - La entrada de cada forma del Prototype-01 (D-071)

- Objetivo: el dueño: "cuando ocupes el invocador del prototipo 1 tenga una animacion especial
  dependiendo la soul que tengas para que se sienta unico". Eligió las dos partes (ritual +
  llegada de cada forma), el nombre en grande y unos 4 s en los que te mueves.
- Archivos principales: `Content/NPCs/Bosses/PrototypeForm.cs` (el ritual, `Arrive`,
  `DrawEntrance`, los ganchos `ArrivalCenter`/`ArrivalAlpha`/`ArrivalEffects`/`DrawArrival`/
  `SoulColour` y `LightRing`), `PrototypeBoss.cs` (`DoArrival`, `Arriving`, `introSpot`/`introSide`
  en `SendExtraAI`, el dibujo con `ArrivalOpacity`), la sección "The entrance (D-071)" de las
  cuatro formas, `Content/UI/PrototypeTitleUI.cs` (nuevo: el nombre grande con
  `Utils.DrawBorderStringBig`), `Prototype01.OnSpawn` (el primer objetivo es quien lo invoca) y
  `CorruptedSoulCore.cs` (mano vacía y sin rugido con un Alma de clase).
- Cómo: el jefe se coloca cada tick donde dice su entrada (`velocity = meta - centro`); todo sale
  de su reloj y del sitio de quien lo invocó, que viajan con la pelea. No pega ni recibe daño.
  Los sabuesos del Invocador solo se dibujan (con la textura de `PrototypeBoneHound`).
- Pruebas: `tests/PrototypeEntranceSourceSmokeTest.ps1` (nueva). `BossPrototypeSourceSmokeTest`
  exigía `NPC.TargetClosest();` justo después de la muerte; ahora acepta que vaya dentro de
  `if (!Arriving)` (la muerte sigue primero; durante la entrada el objetivo es quien lo invocó).
  Compila; 212/212 pruebas; sin jugar (pasos P1 en `PENDIENTES_Y_RIESGOS.md`).
- El mismo día, el dueño: la entrada del Prototype-01 "no me aparece". Sin error en `client.log`
  ni fallo visible en el código. `Prototype01.OnSpawn`: sin invocador (HEROsMod, un comando), el
  jugador más cercano hace de invocador; y dos líneas en el registro (forma elegida y comienzo de
  la entrada) para la siguiente prueba.
- Luego el dueño SÍ vio la entrada del Guerrero y pidió: "la espada que cae del cielo has que sea la
  misma que tiene la mano y has que su animacion sea mas amenazante algo que infunda temor y haz su
  animacion mas exagerada". Rehecha en `PrototypeWarriorForm.cs`: la espada que cae es la textura
  de la mano (`Prototype01_WarriorBlade` y su `_Glow`) a escala 2 (entera: píxeles nítidos); el
  mundo se oscurece (un rectángulo negro dibujado antes del cuerpo; el jugador, que se dibuja
  después, queda iluminado) y late un corazón (5 latidos cada vez más seguidos, con sonido y un
  temblor pequeño); la espada baja del cielo sobre una marca, cuelga temblando con rayos, retrocede,
  se entierra 150 px (lo enterrado se recorta de la hoja) con el único destello. El cuerpo se coloca
  por la mano (`HandDown`) para que la mano caiga en la empuñadura; desde ese momento la mano
  dibuja esa misma espada a escala 2 (`bladeGround` recorta lo enterrado), la arranca subiendo
  170 px, la pasa por encima del invocador (sin daño) y ruge con el nombre (t=110 = TitleTick); la
  hoja vuelve a escala 1 en 36 ticks. Nueva sección 4 en `PrototypeEntranceSourceSmokeTest`.

## 2026-12-19 - El remate de las espadas salía en el suelo (D-069)

- Objetivo: el dueño, con una captura: "la revenite aparte de lanzar el proyectil hace como un
  circulo y explota pero este siempre sale abajo y asi hay barias armas".
- Archivos principales: `Content/Projectiles/Held/HeldSwing.cs` (`StrikePoint`),
  `tests/HeldWeaponsSourceSmokeTest.ps1`.
- Cambios: el remate salía en la punta de la hoja al 62 % del tajo, cuando la hoja ya iba 60° por
  debajo de la puntería (el tajo de remate baja de detrás de la cabeza al suelo). Ahora sale en el
  instante en que la hoja cruza la puntería y en ese punto, delante del espadachín. Afecta a los
  20 remates y a la grieta de la Molten.
- Verificacion: compila; la prueba fija la regla. Sin jugar.
- Pendientes/riesgos: los remates que buscan el suelo lo buscan hasta 10-12 bloques bajo el punto;
  apuntando muy arriba pueden no encontrarlo y salen en el aire (como antes sobre un hoyo).

## 2026-12-19 - El botín del Invocador: el Whipclaw (D-070)

- Objetivo: el dueño, "si haz los commits, el garfio del látigo". La última de las cuatro piezas
  del 01.
- Archivos principales: `Content/Items/Accessories/Whipclaw.cs` y `Content/Players/WhipclawPlayer.cs`
  (nuevos), su icono en `tools/gen_accessories.ps1` (registrado en `WeaponAnimationSystem`),
  `Prototype01.cs` (la caída con `PrototypeFormDropCondition(FormSummoner, ...)`), `en-US.hjson`
  (nombre, tooltip y la condición).
- Cambios: accesorio de Invocador, +6 % de daño de invocación; al recibir un golpe, durante 3 s
  todo lo que hace daño de invocación (esbirros, centinelas, látigos) hace +50 %. No se gasta en el
  primer golpe (las invocaciones pegan muchas veces); otro golpe solo lo alarga. Lo decide el
  cliente del jugador, que calcula los golpes de sus invocaciones.
- Verificacion: compila; pruebas ampliadas (`PrototypeFormsSourceSmokeTest` sección 5,
  `AccessorySourceSmokeTest`). El icono se redibujó una vez (el aro tapado parecía un pie oscuro).
- Pendientes/riesgos: sin jugar (dentro del P1 del Invocador).

## 2026-12-19 - Prototype-01: la forma Invocador, el Recipiente del Látigo (D-070)

- Objetivo: el dueño, "si el chainstring, haz los commits y sigue con el invocador". La cuarta y
  última de las formas del 01.
- Archivos principales: `Content/NPCs/Bosses/PrototypeSummonerForm.cs` (nuevo), `Prototype01.cs`
  (`FormSummoner = 4`, OnSpawn, la forma, el nombre), `en-US.hjson` (`Prototype01.FormSummoner`),
  tres proyectiles nuevos en `Content/Projectiles/Bosses` (`PrototypeBoneHound`, `PrototypeBoneWing`,
  `PrototypeBoneTotem`, con sus dibujos y `_Glow` al lado), `tools/gen_bosses.ps1`
  (`Draw01Summoner`, `SummonerArm`, `SummonerHook`, `BoneHound`, `BoneWing`, `BoneTotem`; la lista
  de piezas aprendió a guardar una pieza en otra carpeta, `dir`, y a responder a ETERNIA_ONLY por
  el nombre de su forma, `tag`).
- Cambios: con Alma de Invocador el 01 es un domador de hueso con una jaula de costillas por pecho
  y un látigo de su cadena con un garfio; el brazo, la cadena (eslabón a eslabón, con retraso) y el
  garfio se dibujan en el código. Pelea con criaturas que no se matan, se esquivan: sabuesos que
  salen del suelo y corren, alas que te rodean y se lanzan, tótems que disparan (topes: 6 sabuesos,
  3 tótems). Seis ataques (jauría, enjambre, latigazo que azuza a los sabuesos desde la fase 2,
  tótem, descarga del núcleo, la Legión), todos con aviso; fase 3 propia (la jaula revienta). El
  servidor crea todas las criaturas y manda la orden de azuzar en cada sabueso.
- Verificacion: compila; pruebas ampliadas (`PrototypeFormsSourceSmokeTest` —sección 3d nueva y
  la línea de OnSpawn creció con el Invocador—, `BossSpriteSourceSmokeTest` —el cuerpo, el brazo y
  el garfio, y las hojas de las criaturas—). Vistas previas fuera del juego; la revisión (D-030)
  encontró alas que parecían aletas, un tótem que parecía una copa y un garfio comido por el
  contorno: arreglados. El chasquido perdió su destello blanco para no pasar de 3 por segundo.
- Pendientes/riesgos: sin jugar (P1 en pendientes). Su botín: el dueño eligió el garfio del
  látigo entre tres opciones; va en su propio paso.

## 2026-12-18 - El botín del Tirador: el Chainstring (D-070)

- Objetivo: el dueño, "si el chainstring, haz los commits y sigue con el invocador".
- Archivos principales: `Content/Items/Accessories/Chainstring.cs`,
  `Content/Players/ChainstringPlayer.cs` y `Content/Globals/ChainstringGlobalProjectile.cs` (nuevos),
  su icono en `tools/gen_accessories.ps1` (registrado en `WeaponAnimationSystem`), `Prototype01.cs`
  (la caída con `PrototypeFormDropCondition(FormRanger, ...)`), `en-US.hjson` (nombre, tooltip y la
  condición).
- Cambios: accesorio de Tirador, +6 % de daño y +4 % de crítico a distancia; al recibir un golpe,
  el siguiente disparo en 3 s hace +50 % y, si es flecha o bala, atraviesa a todos (a cada uno una
  vez). Lo deciden el cliente del jugador y el disparo al salir; la marca viaja a los demás.
- Verificacion: compila; pruebas ampliadas (`PrototypeFormsSourceSmokeTest` sección 5,
  `AccessorySourceSmokeTest`). El icono se redibujó dos veces (un aro con un palo, un bichito).
- Pendientes/riesgos: sin jugar (dentro del P1 del Tirador). Ver que un cohete siga estallando.

## 2026-12-18 - Prototype-01: la forma Tirador, el Recipiente del Arco (D-070)

- Objetivo: el dueño, "si haz el commit, el crown shard y sigue con el tirador". La tercera de
  las cuatro formas.
- Archivos principales: `Content/NPCs/Bosses/PrototypeRangerForm.cs` (nuevo), `Prototype01.cs`
  (`FormRanger = 3`, OnSpawn, la forma, el nombre), `en-US.hjson` (`Prototype01.FormRanger`), dos
  proyectiles nuevos en `Content/Projectiles/Bosses` (`PrototypeBoneArrow`,
  `PrototypePiercingShot`), `tools/gen_bosses.ps1` (`Draw01Ranger`, `Feather`, `RangerArm`,
  `RangerBow`, `RangerHand`), `tools/gen_bolts.ps1` (los dos dibujos).
- Cambios: con Alma de Tirador el 01 es un cazador de capucha con un arco de vértebras; los dos
  brazos, la cuerda de luz y la flecha montada se dibujan en el código (la mano tensa la cuerda de
  verdad). Seis ataques (ráfaga, tiro marcado, lluvia de flechas en franjas, salto atrás con
  abanico, descarga del núcleo, barrido del cazador), todos con aviso; fase 3 propia (la capucha
  arde, la bandolera se rompe). El servidor fija el tiro marcado y el lado del barrido y crea
  todos los disparos, líneas y franjas.
- Verificacion: compila; pruebas ampliadas (`PrototypeFormsSourceSmokeTest` —la línea de OnSpawn
  creció otra vez, ahora con el Tirador—, `BossSpriteSourceSmokeTest` —también que las puntas del
  arco estén donde se ata la cuerda— y `ProjectileSpriteSourceSmokeTest`). Vistas previas fuera
  del juego; la prueba encontró la capucha saliéndose del lienzo y la revisión (D-030) un carcaj
  que se leía como un tercer brazo: arreglados.
- Pendientes/riesgos: sin jugar (P1 en pendientes). Su botín: lo elige el dueño.

## 2026-12-18 - El botín del Mago: el Crown Shard (D-070)

- Objetivo: el dueño eligió "el crown shard" entre tres opciones para la forma Mago.
- Archivos principales: `Content/Items/Accessories/CrownShard.cs` y
  `Content/Players/CrownShardPlayer.cs` (nuevos), su icono en `tools/gen_accessories.ps1` (4
  cuadros, registrado en `WeaponAnimationSystem`), `Prototype01.cs` (la caída con
  `PrototypeFormDropCondition(FormMage, ...)`), `en-US.hjson` (nombre, tooltip y la condición).
- Cambios: accesorio de Mago, +6 % de daño mágico y +4 % de crítico mágico; al recibir un golpe,
  3 segundos de hechizos a mitad de maná. Cae a cada jugador, solo de la forma Mago, sin receta.
- Verificacion: compila; pasan las 211 pruebas (`AccessorySourceSmokeTest` y
  `PrototypeFormsSourceSmokeTest`, sección 5). El icono se redibujó dos veces (se leía como un
  huevo y luego como un fantasma).
- Pendientes/riesgos: sin jugar (dentro del P1 del Mago).

## 2026-12-18 - Prototype-01: la forma Mago, el Recipiente del Tomo (D-070)

- Objetivo: el dueño, "si haz el commit y sigue con el mago". La segunda de las cuatro formas.
- Archivos principales: `Content/NPCs/Bosses/PrototypeMageForm.cs` (nuevo), `PrototypeForm.cs`
  (`Beam`, y `Warn`/`FindGround` traídos del Guerrero), `PrototypeWarriorForm.cs` (sin esos dos),
  `Prototype01.cs` (`FormMage = 2`, OnSpawn, la forma, el nombre), `en-US.hjson`
  (`Prototype01.FormMage`), cinco proyectiles nuevos en `Content/Projectiles/Bosses`
  (`PrototypeRuneTrap`, `PrototypeRunePillar`, `PrototypeArcaneOrb`, `PrototypeArcaneBeam`,
  `PrototypeFallingStar`), `tools/gen_bosses.ps1` (`Draw01Mage`, `MageArm`, `MageStaff`,
  `MageTome`, piezas con N cuadros por fase, `ETERNIA_ONLY`), `tools/gen_bolts.ps1` (los cinco
  dibujos).
- Cambios: con Alma de Mago el 01 es un hechicero flotante con bastón y tomo encadenado; seis
  ataques (runas, orbes, rayo, parpadeo, descarga del núcleo, lluvia de estrellas), todos con
  aviso; fase 3 propia (la cadena del tomo se rompe). El servidor fija el rayo, mueve el
  parpadeo y crea todos los disparos; la transparencia del parpadeo se calcula en cada cliente.
- Verificacion: compila; pasan las 211 pruebas (se ampliaron `PrototypeFormsSourceSmokeTest`
  —la línea de OnSpawn creció con el Mago—, `BossSpriteSourceSmokeTest` y
  `ProjectileSpriteSourceSmokeTest`). Vistas previas fuera del juego.
- Pendientes/riesgos: sin jugar (P1 en pendientes). Su objeto de botín: el dueño eligió el
  Crown Shard (se hace después del commit del Mago).

## 2026-12-18 - Prototype-01, cuatro jefes en uno: la forma Guerrero (D-070)

- Pedido del dueño: "ahora mejoremos los bosses"; el 01 cambia según la clase de quien lo invoca,
  "que se sienta que son 4 bosses en 1". Siete propuestas aceptadas ("sí a todo, empieza con el
  guerrero"). Diseño en `docs/prototype01-forms.md`; el 02 con cuatro pares de brazos, para después.
- Código: `PrototypeForm` (base de una forma), `PrototypeWarriorForm` (seis ataques con aviso, la
  postura del brazo y la espada, su fase 3), `Prototype01.OnSpawn` (el Alma del que lo invoca → `ai[0]`)
  y `ModifyTypeName` ("Prototype-01, Vessel of the Blade"). Proyectiles nuevos: `PrototypeBladeStrike`,
  `PrototypeCleaveWave`, `PrototypeGroundRupture`, `PrototypeWarningLine`, `PrototypeExecutionRift`.
- `PrototypeBoss`: los ganchos de las formas, las hojas por `SheetName`, y el arreglo de
  multijugador (solo el servidor elige el ataque; acción, paso, reloj y repeticiones viajan en
  `SendExtraAI`). Vale para el 01 y el 02.
- Arte: `tools/gen_bosses.ps1` (`Draw01Warrior`, `WarriorArm`, `WarriorBlade`), la media luna en
  `tools/gen_slashes.ps1` y los otros cuatro proyectiles en `tools/gen_bolts.ps1` (la regla de
  `ResourceTexturePathsSourceSmokeTest`: ningún proyectil de jefe toma prestado otro dibujo).
  Pruebas: `PrototypeFormsSourceSmokeTest.ps1` (nueva), `BossSpriteSourceSmokeTest.ps1` (ahora
  con las hojas del Guerrero, el brazo y la espada) y `ProjectileSpriteSourceSmokeTest.ps1` (los
  cuatro proyectiles nuevos).
- Compila y pasan las 211 pruebas; sin jugar. Guardado en un commit propio, sin las armas D-069.
- **El botín de la forma** (el dueño eligió la hombrera): `ChainboundPauldron` (accesorio de
  Guerrero: +6 % cuerpo a cuerpo, +5 defensa; tras recibir un golpe, el siguiente golpe cuerpo a
  cuerpo o de escudo en 3 s hace +50 %, `ChainboundPauldronPlayer`). Cae a cada jugador en todos
  los modos (`DropPerPlayerOnThePlayer`, en `Prototype01.ModifyNPCLoot` sobre el botín de siempre),
  solo si peleó como Guerrero (`PrototypeFormDropCondition`, lee `ai[0]`). Dibujo en
  `tools/gen_accessories.ps1` (ahora crea el PNG de una pieza nueva junto a su clase) con los
  polígonos de la hombrera del jefe; animación en `WeaponAnimationSystem`. La prueba de las formas
  revisa el botín, la condición, la respuesta y el tooltip. La regla de `AccessorySourceSmokeTest`
  creció: un accesorio que suelta un jefe (lista `$bossDrops`) no necesita receta, pero ese jefe
  tiene que soltarlo de verdad.

## 2026-12-17/18 - Todas las armas mejoradas, familia por familia (D-069)

- Objetivo: el dueño, tras la muestra (`963ae52`): "si haz el commit y sigue con todas" y "continua
  con todas las armas ya cuando regrese y acabes me muestras todas".
- Archivos principales: los diseños de `tools/weapons/` (uno por espada; `Fists.js`; los escudos;
  `ElementalArsenal.js`, `CurseArsenal.js`, `InfinityArsenal.js`, `MageScepters.js`, `Promotion.js`,
  `RangerBows.js`, `GunslingerGuns.js`, `EnergyGuns.js`, `LabGuns.js`, `SummonerWhips.js`,
  `NecroGrimoires.js`, `LegionStandards.js`, `DroneKits.js`, `TamerWhistle.js`), las piezas
  comunes `tools/weapon-magic.js` y `tools/weapon-ranged.js`, la opción `bare` de
  `tools/weapon-kit.js` (líneas de 1 px sin contorno que no brillan: cuerdas, cables),
  `Content/Items/HeldStaff.cs`, las bases `ElementalStaff`, `CurseWeapon`, `InfinityWeapon`,
  `ArcherBow`, `GunnerGun`, `EnergyWeapon`, `SpecializedGrimoire`, `LegionStaff`, `DroneKit`
  (ahora `IHeldWeapon`), `WeaponAnimationSystem.cs` (Promotion.js y los 3 látigos de promoción).
- Cambios: cada arma con dibujo propio, hoja `_Glow` donde algo brilla y la animación de siempre;
  sostenida por su propio aspecto (agarre, boca, retroceso, dos manos, círculo rúnico); su marco =
  el tamaño de su dibujo. Los generadores viejos (`gen_bows`, `gen_guns`, `gen_magic`,
  `gen_summon_items`, `gen_whips`) se saltan lo que dibuja un diseño. Los diseños ponen `frames` y
  `ticks` junto a su `path`, así `WeaponAnimationSourceSmokeTest` los compara con la tabla.
- Verificacion: compila; `HeldWeaponsSourceSmokeTest` (una sección por familia),
  `WeaponAnimationSourceSmokeTest` y la suite completa; revisor de sprites contra vanilla
  (Flintlock, Megashark; paletas aclaradas donde faltaba contraste). Nada probado en el juego.
- Pendientes/riesgos: P1 "todas las familias" y P2 "dudas de alcance" en `PENDIENTES_Y_RIESGOS.md`.
  Reglas cambiadas: `SummonSpriteSourceSmokeTest` (los látigos de promoción ahora tienen 4 cuadros).
  Sin guardar: el dueño decide los commits.

## 2026-12-16 - Los textos de la 0.11, con los proyectiles nuevos (D-065)

- Objetivo: el dueño: "si sigue con el changelog de la 0.11". Terminado D-065, lo que se publica
  con la 0.11 tenía que nombrar los disparos nuevos.
- Archivos principales: `tools/gen_poster_release.ps1`, `docs/discord-posts/2026-12-13-0.11-poster.png`,
  `docs/discord-posts/2026-12-13-0.11-announcement.md`, `docs/discord-posts/2026-12-13-0.11-mod-news.md`.
- Cambios:
  - Los tres CHANGELOG (`changelog.txt`, `description.txt`, `description_workshop.txt`) ya nombraban
    cada familia: se escribieron con ella. No se tocaron (Workshop: 7688 de 7900).
  - El póster ganó "EVERY WEAPON ITS OWN SHOT": los 68 disparos de energía, balas y flechas (los PNG
    de `Content/Projectiles/Ranger/Energy`, `Guns` y `Bows`), cada uno girado para volar a la
    derecha, al doble de tamaño, con una estela de su propio color (sus píxeles más claros).
  - El anuncio y el post de #mod-news nombran los disparos; el anuncio, también las guías nuevas.
- Verificacion: las simulaciones de `announce` y de `post -To mod-news` salen bien; el póster se
  revisó a ojo. Nada publicado.
- Pendientes/riesgos: si la 0.11 se sube otro día, cambiar la fecha (2026-12-13) en las dos
  descripciones y en los nombres de los posts.

## 2026-12-13 - Las guías de #guides, con imágenes y poco texto (D-066)

- Objetivo: el dueño: "que no sea tanto texto porque abruma leer tanto"; eligió texto corto +
  imágenes + la guía completa como archivo, y una tarjeta por subclase. Aprobó la muestra del
  Swordsman ("si me gusta asi") y pidió las demás igual, con el bot listo.
- Archivos principales: `tools/gen_guide_cards.ps1` (nuevo), `docs/discord-guides/` (13 textos
  cortos y 26 imágenes), `tools/discord.ps1` (comando `guides`), `docs/progression-guide.md`,
  `tests/DiscordGuideCardsSourceSmokeTest.ps1` (nueva).
- Cambios:
  - Cada subclase tiene dos imágenes de 1280 px: CÓMO SE JUEGA (cómo se consigue en cuatro
    pasos, sus tres pasos de juego con icono o barra, los tres escalones por jefe y un consejo) y
    TU EQUIPO (seis armas en una línea de etapas, los tres sets de hardmode puestos sobre el cuerpo
    de vanilla, la familia de accesorios). Colores por subclase; paneles neutros con borde del color.
  - "Start here" tiene las suyas: los primeros pasos (el Eterno, el alma, ponérsela, la P), las dos
    reglas del Alma en rojo, cómo se crece, y el mapa de las doce subclases (sale de los datos de
    las demás tarjetas: su color, su regalo de ascenso, su rama y su Q).
  - El generador busca cada dibujo por su nombre en `Content\`, toma el primer fotograma de las
    hojas animadas (armas de D-060, criaturas míticas, el Eterno) y lee los números de fotogramas
    del código, no los copia.
  - El bot publica cada guía en dos mensajes (texto + imagen; imagen + guía completa), solo sube
    una imagen si cambió (mismo nombre y tamaño = la misma) y vacía los mensajes viejos que sobran.
    "Start here" enlaza el post de cada subclase, clase por clase.
  - `progression-guide.md`: las teclas viejas (L/J/K, N), "dieciocho subclases", el Prototipo-01
    de antes y un "Still to come" que nombraba subclases y jefes que no están.
- Verificacion: 208/208 pruebas; compila; la simulación de `guides` lista las 13 guías editadas en
  su sitio. La prueba nueva se comprobó con un error a propósito (un nombre cerrado, una imagen que
  falta). Las imágenes se revisaron a ojo una por una.
- Pendientes/riesgos: no se ha publicado (falta el sí del dueño). La edición con archivos
  (`attachments` en PATCH, API v10) no se ha probado contra Discord: si falla, el error sale en la
  primera guía y el resto queda como estaba. Los mensajes viejos vaciados siguen en cada post
  (borrar está prohibido por la prueba del bot; cambiarlo es decisión del dueño).

## 2026-12-13 - Látigos, puños y tajos: la última familia (D-065)

- Objetivo: la quinta y última familia de D-065.
- Archivos principales: `Content/Projectiles/Summoner/BaseEterniaWhipProjectile.cs`, cinco látigos
  nuevos (`ReveniteLashProjectile`, `NullsteelLashProjectile`, `BeastcallerWhipProjectile`,
  `FusionLashProjectile`, `CircuitLashProjectile`, con su `.png`), los 14 látigos que ya existían, las
  cinco armas que los usan, `tools/gen_whips.ps1`; `Content/Projectiles/Bosses/SoulSlash.cs`,
  `SoulGreatSlash.cs` (nuevo), `SoulforgedGreatsaber.cs`, `tools/gen_slashes.ps1`
  (`SoulSlash.png` violeta, `SoulGreatSlash.png` nuevo); `Content/Projectiles/PunchLook.cs` (nuevo),
  `FighterPunchProjectile.cs`; `en-US.hjson` (6 nombres); `tests/WhipPunchLooksSourceSmokeTest.ps1`
  (nuevo) y cuatro pruebas de subclase.
- Cambios:
  - Látigos: cinco armas usaban el látigo de otra (Revenite y Nullsteel Lash el de entrenamiento;
    Beastcaller Whip, Fusion Lash y Circuit Lash el de su promoción). Cada una tiene el suyo, con los
    mismos segmentos, alcance, marca de daño y subclase. La base calcula la punta del látigo cada
    tick (`FillWhipControlPoints`) y llama a `TipTrail` mientras vuela y a `Crack` a mitad del golpe,
    cuando vanilla suena el chasquido (`GetWhipSettings`); cada uno de los 19 los cambia (brasas,
    sangre, hojas, pétalos, un zarpazo, un anillo de arcos...). Solo en los clientes, nunca en el
    servidor.
  - Las pruebas `AdvancedSummoner`, `BeastTamer`, `TechSummoner` y `TechDps` fijaban el látigo
    compartido; ahora fijan el propio (la regla cambió con D-065; la marca de daño que lee `TechDps`
    es la misma).
  - Sables del jefe: el Soulforged Greatsaber lanzaba el arco del Sabre. Ahora lanza el suyo
    (`SoulGreatSlash`: dorado, como el Prototipo-02, con un arco pequeño dentro del grande); hereda
    el vuelo y el golpe. El arco del Sabre pasa de azul hielo a violeta (el núcleo del Prototipo-01) y
    los dos sueltan chispas por las puntas en vez del polvo de hielo.
  - Puños: los 13 ya lanzaban su propia mano, pero al golpear todos soltaban el mismo polvo de
    antorcha. `PunchLook` da a cada uno el color de su nudillo (una cinta detrás del puño) y su
    propio impacto (monedas, espinas, sangre, brasas, hielo, un anillo que se cierra...). Dentro de
    las Puertas, el color de la Puerta sigue saliendo encima.
  - Las espadas del Espadachín (19 estilos con su dibujo, su vuelo y su polvo) y las invocaciones
    (cada una con su proyectil) ya eran únicas: no se tocaron.
- Verificacion: compila; `WhipPunchLooksSourceSmokeTest` (los cinco látigos con los números del que
  compartían, ningún látigo en dos armas, 19 chasquidos distintos, los 13 puños con color e impacto
  propios; comprobado que falla si cambia una marca de daño o falta un impacto);
  `SwordSlashSpriteSourceSmokeTest` vigila el arco nuevo. **Sin jugar.**
- Pendientes/riesgos: en el juego, que el chasquido caiga en la punta y en el momento justo con todos
  los látigos (la velocidad de ataque acorta el golpe), y que no haya demasiadas partículas con
  muchos látigos o puños a la vez.

## 2026-12-13 - La magia: cada arma, su estela y su muerte (D-065)

- Objetivo: la cuarta familia de D-065.
- Archivos principales: `Content/Projectiles/NullsteelSurge.cs` y `.png` (nuevos),
  `LightningBoltProjectile.cs`, `NullsteelScepter.cs`, `ManaBoltLook.cs`, `CurseBoltLook.cs` y
  `ElementalBoltLook.cs` (nuevos), `ManaBolt.cs`, `CurseBolt.cs`, `ElementalArsenalBolt.cs`,
  `FireBoltProjectile.cs`, `IceBoltProjectile.cs`, `CursedBoltProjectile.cs`, `CurseOrb.cs`,
  `tools/gen_bolts.ps1`, `en-US.hjson` (1 nombre), `tests/MagicLooksSourceSmokeTest.ps1` (nuevo).
- Cambios:
  - El Nullsteel Scepter disparaba el rayo amarillo del Revenite Scepter. Ahora dispara el suyo,
    `NullsteelSurge`: un rayo violeta más grueso con una costura negra en su estela y un anillo de
    vacío al morir. Hereda de `LightningBoltProjectile` el vuelo, el golpe y el arco del Elementalist.
    El rayo amarillo gana una estela quebrada y arcos pequeños.
  - Los tres arsenales siguen con un proyectil cada uno (la firma, lo que deja atrás y la economía
    viven juntos; ver el matiz en D-065). Cada firma tiene ahora sus motas en vuelo, su estela y su
    muerte, en una hoja por arsenal (`Fly`, `Paint`, `Burst`), en vez de la misma estela de copias y el
    polvo de vanilla. Las copias se quedan solo en los que giran. El proyectil del Elementalist no tenía
    muerte: ya la tiene.
  - Los proyectiles de inicio y el Doom Orb: estela propia, motas propias y una muerte mejor (el Doom
    Orb implota).
- Verificacion: compila; `MagicLooksSourceSmokeTest` (los dos cetros, un rayo cada uno; 35 armas de
  arsenal con firma distinta; cada firma con estela y muerte en su hoja; las hojas no tocan números;
  comprobado que falla si a una firma le falta su muerte). **Sin jugar.**
- Pendientes/riesgos: en el juego, que no haya demasiadas partículas con muchas armas a la vez (el
  sistema tiene tope de 2500) y que se lean bien los ecos del Infinity (usan la opacidad del rayo).
## 2026-12-13 - Cada arco dispara su propia flecha (D-065)

- Objetivo: la tercera familia de D-065, con la misma regla de munición que las armas de fuego.
- Archivos principales: `Content/Projectiles/Ranger/Bows/` (nuevo: `BowArrow` y 20 flechas con su
  PNG), `ArcherBow.cs`, los 16 arcos del Archer, `Longbow`, `NullsteelRepeater`, `ReveniteLongbow`,
  `TrainingBow`, `GunRound.cs`, `GunRoundLook.cs`, `tools/gen_bow_arrows.ps1` (nuevo), `en-US.hjson`
  (20 nombres), `tests/BowArrowsSourceSmokeTest.ps1` (nuevo).
- Cambios:
  - `BowArrow`: una `GunRound` con los números de la flecha de madera y su vuelo de vanilla (aiStyle 1
    + AIType: cae igual, le da el viento igual) y la marca `arrow`, así la Concentración, el Disparo
    Perfecto y la firma de cada arco la leen como antes. Sin fogonazo; suena como una flecha.
  - **Convierten (10):** Molten Longbow (flecha de piedra infernal con la punta al rojo y brasas),
    Frostpiercer (flecha de hielo), Jungle Stinger (aguijón con astil a rayas que gotea veneno),
    Corrupt Hunter (flecha de ébano que suelta gotas de icor), Crimson Hunter (flecha de carmesí con una
    vena que late), Dragonbone (flecha de hueso con el espíritu del dragón), Eclipse Recurve (flecha
    negra con una corona de fuego), Temple Judgement (punta de sol lihzahrd), Celestial Horizon (flecha
    de cielo nocturno con estrella) y Eternal Horizon (blanca y dorada, la punta es el cristal del Alma).
  - **Conservan la flecha (10):** Hunter's Branch, Woodland Longbow, Falcon Bow, Mythril Precision Bow,
    Wind Whisper, Chlorophyte Sniper Bow, Longbow, Nullsteel Repeater, Revenite Longbow y Training Bow:
    la flecha de la munición hace lo suyo, vestida con el aspecto del arco.
  - El Disparo Perfecto se dibuja más grande (`GunRoundLook.MarkHeavy`, que ahora sirve a cualquier bala
    o flecha y sincroniza ese dato siempre). `GunRound` guarda su edad en un campo propio (la IA de la
    flecha de vanilla podría usar `localAI`), tiene `Flash` y `KillSound`, y su bala pesada la lee
    también de `GunRoundLook`. `AmmoColor` conoce las flechas de vanilla.
  - La Resonant Crossbow del Virtuoso (subclase cerrada, D-061) se queda como está.
- Verificacion: compila; `BowArrowsSourceSmokeTest` (20 arcos, cada uno la suya; convierten o
  conservan; flecha de madera en números y vuelo; dibujos 2x2), `BowDpsSourceSmokeTest` igual que antes
  (0,85x-1x). **Sin jugar.**
- Pendientes/riesgos: en el juego, que la flecha caiga como antes, que el Disparo Perfecto se vea más
  grande, y que las firmas de los arcos (el dragón, la lluvia de estrellas, la onda) sigan saliendo.
## 2026-12-13 - Cada arma de fuego dispara su propia bala (D-065)

- Objetivo: la segunda familia de D-065. El dueño, sobre la munición: "deja algunas q se conviertan
  y otras q conserven su efecto".
- Archivos principales: `Content/Projectiles/Ranger/Guns/` (nuevo: `IOwnRound`, `GunRound` y 25
  balas con su PNG), `Content/Globals/GunRoundLook.cs` (nuevo), `GunnerGun.cs`, las 15 armas del
  Gunslinger, los 9 prototipos del Ranger y la Training Pistol, `tools/gen_gun_rounds.ps1` (nuevo),
  `en-US.hjson` (25 nombres), `tests/GunRoundsSourceSmokeTest.ps1` (nuevo).
- Cambios:
  - `GunRound`: una bala con los números de la Bullet de vanilla (4x4, un golpe, dos pasos por
    tick, diez segundos) y un aspecto (Fly, Paint, Burst) que se puede poner sobre cualquier
    proyectil.
  - **Convierten la munición (17):** Hellfire Repeater (bala envuelta en fuego, brasas que suben),
    Frost Sweeper (astilla de hielo), Rattler SMG (colmillo que gotea veneno), Storm Minigun (rayo
    amarillo; la bala de trueno es una bola de relámpagos que mueve la cámara), Singularity Barrage
    (cuenta violeta; el colapso es una bola negra que atrae motas y termina en un anillo del tamaño
    de su explosión), Spectral Shredder (fantasma con ojos y dos ecos), Twin Vortex SMG (dardo en
    doble hélice), Vortex Ripper (lanza con la estela más larga) y los 9 prototipos: Coil Slug,
    Field Dart, Photon Bead, Plasma Spatter, Pulse Charge, Prototype Slug, Carbine Spark, Tesla Bead
    y Unstable Orb. La munición suma su daño, su empuje y su velocidad.
  - **Conservan la munición (8):** Scrap Pistol (perno oxidado; su bala pesada, más grande), Twin
    Derringer (bola de latón con humo), Chatterbox (perdigón al rojo), Autoloader (posta con banda
    de latón), Mythril Ripper (aguja de mitrilo), Suppressor (bala negra mate, sin fogonazo),
    Chlorophyte Autogun (vaina que suelta esporas) y Training Pistol. La bala de la munición hace lo
    suyo y lleva puesto el aspecto del arma, con un acento del color de la munición.
  - `GunRoundLook` (GlobalProjectile, solo balas y flechas): guarda qué aspecto lleva una bala, le
    lleva la estela (vanilla no la guarda), la dibuja y lo sincroniza (SendExtraAI). Una copia de la
    bala (el rebote del Gunslinger) hereda el aspecto.
  - `GunnerGun`: cada arma dice su `Round` y si `ConvertsAmmo`; la bala pesada (la especial, o la que
    pega más) se marca para dibujarse más grande.
- Verificacion: compila; `GunRoundsSourceSmokeTest` (25 armas, cada una la suya; las que convierten
  y las que conservan; ninguna bala toca la mecánica; dibujos 2x2), `GunDpsSourceSmokeTest` y
  `GunnerArsenalSourceSmokeTest` igual que antes. **Sin jugar.**
- Pendientes/riesgos: en el juego, que la bala de munición vestida se vea bien con cada munición
  (Chlorophyte, Crystal, Explosive, Party) y que en multijugador el otro jugador la vea vestida.
## 2026-12-13 - Cada arma de energía dispara su propio proyectil (D-065)

- Objetivo: el dueño: "estaba viendo q los proyectiles estan muy aburridos puedes mejorarlos en
  todos los ambitos que cada arma se sienta diferente y que no tengan el mismo proyectil"; "quiero q
  cada proyectil se sienta unico como en calamity, que se sienta fantaseoso". Eligió la misma
  fuerza, esperar y meterlo en la 0.11, y empezar por lo más aburrido.
- Archivos principales: `Content/Projectiles/ShotFx.cs` (nuevo), `Content/Particles/FlareParticle.cs`
  y `ArcParticle.cs` (nuevos), los cuatro rayos de `Content/Projectiles/Ranger/Energy*Bolt.cs`, 23
  clases nuevas en `Content/Projectiles/Ranger/Energy/` con su PNG, `tools/gen_energy_shots.ps1`
  (nuevo), las 21 armas de energía y la Energy Sidearm, `EnergyBoltSignatures.cs` (la estrella),
  `en-US.hjson` (23 nombres), `tests/EnergyShotsSourceSmokeTest.ps1` (nuevo).
- Cambios:
  - Antes, las 21 armas de energía disparaban cuatro rayos pálidos entre todas, distintos solo por un
    tinte. Ahora cada una dispara el suyo: Laser Lance (lanza roja), Pulse Ring (anillo frío que deja
    ecos), Plasma Glob (gota verde que gotea; naranja si es bala caliente), Beam Spearhead, Rail Slug
    (bala de acero entre dos raíles que sueltan chispas), Plasma Pellet, Tesla Orb (bola de rayos con
    estela de relámpago), Arc Spark, Ion Seeker (ion con electrones y estela en doble hélice), Photon
    Flare, Hyper Ray, Accelerator Chevron (dos galones con estela en V), Quantum Phase (rombo que
    falla y lleva dos fantasmas), Fusion Slug (rojo pasada la línea roja), Neutron Star (estrella con
    anillo oscuro; implota al morir), Nova Core (sol pequeño; explota en una nova del tamaño de la
    explosión), Celestial Ray y su Celestial Star, Antimatter Orb (bola negra de borde rosa; su
    anillo marca el radio de la aniquilación), Reactor Core (el cristal del Alma del logo), Singularity
    Round, Stellar Comet (cometa con la estela más larga) y Sidearm Bolt.
  - Cada uno: dibujo animado de 4 fotogramas, fogonazo al salir del arma, motas en vuelo, estela en
    cinta de píxeles (recta, ondulada, en hélice o de relámpago), halo e impacto propio. Los pesados
    (Railgun, Nova, Antimatter, Stellar) hacen sonido y mueven un poco la cámara.
  - La mecánica no cambia: cada proyectil hereda de su rayo de siempre (recto, plasma, cadena o
    teledirigido) y solo cambia el aspecto. Los rayos base ganaron dos ganchos (`FlightFx`,
    `TicksPerFrame`); el plasma deja ver su radio a sus hijos.
  - `ShotFx`: estelas en cinta de píxeles de arte (cada píxel se enciende una vez, así una estela
    ancha no se quema en blanco), halo, destello en cruz, rayo quebrado, fogonazo, conos de chispas,
    esquirlas que caen y golpe de cámara. Partículas nuevas: `FlareParticle` y `ArcParticle`.
  - `EnergySignaturesSourceSmokeTest`: la Energy Sidearm dispara ahora su `SidearmBolt` (la regla
    cambió con D-065).
- Verificacion: compila; `EnergyShotsSourceSmokeTest` (23 proyectiles: cada arma el suyo, ninguno
  toca la mecánica, dibujos 2x2), `EnergyDpsSourceSmokeTest` igual que antes (0,92x-0,96x). Una
  simulación fuera del juego de los 23 en vuelo (estela, halo y sprite leídos de cada clase) se vio
  bien. **Sin jugar.**
- Pendientes/riesgos: verlos en el juego (que la estela no tape, que el fogonazo salga en la boca
  del arma, rendimiento con la Pulse SMG y el Hyper Beam disparando seguido); seguir con las demás
  familias.
## 2026-12-13 - La 0.11 preparada para subir, y el logo nuevo (D-064)

- Objetivo: el dueño: "ahora quiero que prepares todo eso para la siguiente version pa subirla" y
  "tambien cambia el logo del mod".
- Archivos principales: `build.txt` (0.11), `description.txt`, `description_workshop.txt`,
  `changelog.txt`, `tools/gen_icon.ps1`, `icon.png`, `icon_small.png`,
  `tools/gen_poster_release.ps1` (nuevo), `docs/discord-posts/2026-12-13-0.11-*`, y las guías del
  Elementalist y del Infinity Mage en los dos idiomas.
- Cambios:
  - La 0.11 lleva los Prototipos nuevos (D-056 a D-059), las 204 armas redibujadas y animadas
    (D-060), las subclases a medias cerradas (D-061), la interfaz de relicario (D-062), los 17
    accesorios del Guerrero (D-063) y el logo nuevo (D-064).
  - CHANGELOG 0.11 completo en `description.txt`. En el Workshop, la 0.11 resumida y la 0.10 en
    una línea (7248 de 7900 caracteres). STATE OF THE MOD dice ahora que los Prototipos se jugaron
    antes de redibujarlos y que sus ataques nuevos están sin jugar. La línea de los Prototipos de
    "More than progression" ya no habla de máquinas con módulos de armas.
  - `changelog.txt` (las notas de la subida) reescrito para la 0.11.
  - Las guías ya no nombran al Virtuoso ni al Necromancer (D-061): la del Elementalist y la del
    Infinity Mage, en español y en inglés. El Necromancer de la mazmorra (un enemigo) se queda en
    la del Cursed Mage.
  - El logo: la E de hierro agrietado (D-064). De tres bocetos, el dueño eligió la E3.
  - `gen_poster_release.ps1`: el póster de una versión que no es de una subclase. Muestra los dos
    Prototipos (fases 1-2 y 3), las 204 armas y los accesorios redibujados, con el estilo de
    `gen_poster.ps1`.
  - Discord, solo en simulación: el anuncio (`announce -File ...0.11-announcement.md`), el post de
    #mod-news con el póster y las guías editadas en su sitio (`guides`).
- Verificación: ver `ESTADO_ACTUAL.md` (compilación, pruebas, `.tmod`).
- Pendientes/riesgos: nada de la 0.11 se ha jugado. La fecha 2026-12-13 se cambia si se sube otro
  día.


- Objetivo: el dueño: "tambien mejora los sprites de armaduras y de los accesorios". Antes,
  `gen_items.ps1` dibujaba cada accesorio por una palabra de su nombre: todos los "Sigil", "Charm"
  o "Seal" eran el mismo colgante recoloreado. Tras ver una muestra de cuatro, el dueño dijo que
  siguiera así con los 73, por familias.
- Archivos principales: `tools/gen_accessories.ps1` (nuevo), los 17 PNG de la familia Guerrero en
  `Content/Items/Accessories`, `Content/Systems/WeaponAnimationSystem.cs`,
  `tests/WeaponAnimationSourceSmokeTest.ps1`, `tools/gen_items.ps1` (solo un comentario).
- Cambios:
  - `gen_accessories.ps1` usa `weapon-kit.ps1` como los escudos y las armas: cada accesorio tiene
    su forma, al tamaño de vanilla (14x15 de arte), y 4 fotogramas. Ayudantes propios: `AFill`
    (rellena una figura y sombrea por distancia al borde), `ASide`, `ARim`, `AStamp` y `AEllRing`.
  - Los 17 del Guerrero: Hemophage Sigil, Bloodletter Band, Crimson Chalice, Crimson Reliquary,
    Sanguine Covenant, Brawler's Wraps, Chain Breaker, Endless Rhythm, Unbroken Wraps, Iron
    Covenant, Bulwark Charm, Aegis Core, Resonating Ward, Wardstone, Adamant Covenant, Eternal
    Bulwark y Soul of Steel. Un combinado muestra sus partes.
  - La luz de los accesorios es más fuerte que la de las armas (`$lightK` 0,62 contra 0,50):
    son pequeños y vanilla los hace brillantes.
  - `WeaponAnimationSystem` registra los 17 (221 en total). La prueba de animación busca también
    en `Content\Items\Accessories`, exige `gen_accessories.ps1` y pide al menos 221.
  - `gen_items.ps1` salta solos los nombres que dibuja `gen_accessories.ps1` (como con las armas).
- Verificación: compila; la suite completa pasa (ver abajo). Revisor, fotograma 0 contra Shark Tooth
  Necklace y Band of Regeneration: tamaño bien en los 17; contraste 0,59-0,66 (los accesorios de
  vanilla van de 0,35 a 0,84 y casi todos caen entre 0,55 y 0,65); el píxel "suelto" del Crimson
  Chalice es la gota que cae.
- Pendientes/riesgos: no se ha visto dentro del juego (en el hueco del inventario, en la barra de
  accesorios y tirado en el suelo). Quedan las familias Tirador, Mago e Invocador y las armaduras.
  El CHANGELOG para jugadores espera a que se abra la 0.11.
## 2026-12-12 - La interfaz es un relicario de almas (D-062)

- Objetivo: el dueño: "que se vea que la UI es del mod, que se vea característica". De tres
  bocetos (vacío, relicario, cristal) eligió el B: "usa la B".
- Archivos principales: `Content/UI/EterniaUI.cs`, `Content/UI/EterniaHubUI.cs`,
  `tests/UIPixelArtChromeSourceSmokeTest.ps1`, `tests/TooltipZOrderSourceSmokeTest.ps1`.
- Cambios:
  - Paleta de piedra nocturna (fondo, superficie y borde más violetas), más `Gold`, `GoldLight`,
    `GoldDark` y `TitleText`.
  - `DrawPanel` ahora pinta un marco de piedra con vetas, una moldura dorada, una regla dorada
    bajo la banda y rombos de oro en las esquinas. Las ventanas grandes llevan además el cristal
    de alma del icono como joya y uno chico en cada esquina.
  - Los paneles que dicen la altura de su banda (tooltip, medidor de jefe, primeros pasos) son
    compactos y escriben a 6-10 píxeles del borde. Llevan un marco delgado, sin joya y sin
    cristales en las esquinas (`grand` en `DrawPanel`). Se quitó el parámetro `crest` para que la prueba del tooltip siga fijando su
    llamada.
  - Título en crema. `DrawButton` es una tecla de piedra teñida, con borde dorado bajo el
    ratón. `DrawPill` y `DrawProgressBar` llevan borde dorado.
  - Ayudante nuevo `DrawTab`: las pestañas del menú P y los filtros del Códice dejan de ser
    rectángulos planos.
  - El Códice (`BossLogUI`) deja su marco propio (degradado, escuadras, brillo) y usa
    `DrawPanel`. La barra de progreso baja de +62 a +68 y los filtros de +90 a +94, para no
    pisar la regla dorada. La etiqueta ETERNIA pasa a Right-150, porque el botón X la tapaba.
- Verificación: compila. Se miró una vista previa que copia el dibujo píxel a píxel; el script
  está en el scratchpad y no entra al repo.
- Pendientes y riesgos: no se ha visto dentro del juego. Falta revisar cada panel, las tiras
  del HUD, los tooltips y otras escalas de interfaz. No se toca el CHANGELOG para jugadores
  hasta abrir la 0.11.

## 2026-12-12 - Las 6 subclases sin terminar, fuera de los textos y cerradas en el juego (D-061)

- Objetivo: el dueño: "quiero que quites las subclases que no están en el juego… esas subclases
  son pa futuro" y "bloquéalas en el juego".
- Textos (commit `21de9a5`): las dos descripciones y `changelog.txt` dicen "twelve subclasses" y
  solo nombran las 12 terminadas; IN PROGRESS dice que vienen más, sin nombres. Se quitaron sus
  menciones de las notas de cambios viejas. `ReleaseStateSourceSmokeTest` falla si un texto para
  jugadores nombra una sin terminar.
- Juego:
  - `ClassPromotionRules`: `PromotionAffinity` (cada subclase y su rama), `IsPromotionOpen`,
    `IsAffinityOpen` y `OpenOnly` (leen `ReleaseState`). El ascenso, la subclase guardada
    (`SanitizeLockedPromotion`) y la afinidad dominante solo cuentan subclases terminadas.
  - `PassiveRegistry`: un nodo de rama cerrada no se puede comprar; `DropClosed` lo quita de una
    partida vieja y devuelve su coste. `EterniaStatsPlayer` lo hace al cargar y pone a 0 las
    afinidades cerradas.
  - `PassiveUI`: una rama se dibuja solo si además está abierta; Shadow (Necromancer) sale de la
    lista visible. Las otras cinco ya estaban ocultas desde la v1, pero una partida vieja podía
    tenerlas.
  - `SubclassPlayer`: un personaje guardado en una subclase cerrada recibe un aviso al entrar al
    mundo y vuelve a elegir entre las terminadas.
  - Los textos dicen ahora que sus caminos "stay closed until they are ready" (ya no que el
    Eterno avisa).
- Pruebas: `PromotionRulesSmokeTest` compila también `ReleaseState` y comprueba, para cada
  subclase, que se abre o se cierra con la lista; `PassiveTreeV1VisibilitySourceSmokeTest` pone
  Shadow entre las ocultas y exige que la visibilidad pregunte por `IsAffinityOpen`.
- Pendientes/riesgos: sin probar en el juego (sobre todo una partida vieja con puntos en Shadow o
  guardada como Necromancer). Las guías en inglés del Discord (Elementalist, Infinity Mage) aún
  nombran al Virtuoso y al Necromancer.

## 2026-12-12 - Cada escudo del Guardian, al tamaño de vanilla y con su animación (D-060)

- Objetivo: la séptima familia de D-060 (el dueño: "sigue con el guardian").
- Archivos principales:
  - `tools/gen_shields.ps1` (nuevo): los 13 escudos. Ayudantes propios: `HFill` (rellena una forma
    y dice a cada píxel cuán lejos está del borde y de qué lado: arriba-izquierda o abajo-derecha),
    `HRim` (borde con luz y sombra, bisel y cara) y `HHeater` (el ancho de un escudo de punta).
  - `Content/Systems/WeaponAnimationSystem.cs`: 13 líneas nuevas (204 armas animadas).
  - `tests/WeaponAnimationSourceSmokeTest.ps1`: exige `gen_shields.ps1` y al menos 204 armas.
  - `tools/gen_items.ps1`: comentario (los escudos ya no son suyos; 117 iconos).
- Cambios: las 13 siluetas del 2026-09-18 se quedan (rodela, escudo de punta, cometa, placa
  dentada, cresta de llamas, disco solar, pavés de tablas, baluarte con barra, escudo alado, eclipse,
  muro de escarabajo, hexágono de cristal, disco con cuatro puntas), pero al tamaño de vanilla (antes
  8x11 de arte; ahora 14-20) y dibujadas de frente como las de vanilla: borde de metal con luz
  arriba a la izquierda, bisel, cara y emblema. Cada uno se mueve con su firma (SPLINTERS: sale una
  astilla; TEMPER: el remache pasa por los colores del templado, paja, bronce, morado y azul; FROST:
  brilla la escarcha; ROT: el ojo mira y parpadea; ERUPTION: llamas y una brasa; SANCTUARY: giran los
  rayos; DISCIPLINE: se encienden los galones; RESONANCE: anillos desde el remache; RADIANCE: titila
  la estrella; ECLIPSE: el anillo de diamante corre por la media luna; PLAGUE: sube veneno por el
  lomo; LUNAR TIDE: respira el cristal; AEGIS: el corazón pasa por los cuatro fragmentos).
- Fallos encontrados y arreglados (D-030):
  - La cometa del Glacial salía rectángulo: ``[Math]::Max(0, x)`` en PowerShell usa la versión
    entera y redondea x → ``[Math]::Max(0.0, x)`` (apuntado en el script y en la skill de sprites).
  - Iron: los cuatro cuartos oscuros entre las bandas, con remaches, eran ventanas o los ojos de una
    máscara → borde de 1 píxel, sin remaches en los cuartos.
  - Training: los galones se tocaban y hacían una escalera → separados.
  - Mythril: la barra de arriba mucho más ancha que el cuerpo, una copa de trofeo → un píxel más
    ancha y la punta más abajo.
  - Hallowed: alas hacia arriba sobre un triángulo, una calavera de vaca con cuernos → lados rectos
    más largos y alas abiertas a los lados.
  - Plaguebringer: dos rayas verticales y el lomo, una puerta doble → óvalo de caparazón con un
    brillo en cada mitad.
  - Revisor: "contorno claro" en el Corrupt (espinas y borde claros) → contorno más oscuro.
- Verificación: generador determinista (0 diferencias); `gen_items` no cambió ningún otro PNG;
  compila; 202/202. Revisor (primer fotograma contra Cobalt, Paladin's y Ankh Shield): sin avisos de
  tamaño (los mayores, 133 %), color ni contraste; queda "contorno claro" en el Ember (sus llamas
  brillan sin contorno: estilo conocido).
- Pendientes/riesgos: sin probar en el juego (en la mano al levantar el escudo, en la barra a 1x,
  tirado en el suelo).

## 2026-12-12 - Cada puño del Fighter con su propio diseño y su animación (D-060)

- Objetivo: la sexta familia de D-060 (el dueño: "sigue con el fighter").
- Archivos principales:
  - `tools/gen_fists.ps1` (nuevo): los 13 puños. Ayudantes propios: `FFist` (el puño a partir de
    unos pocos números: ancho y vuelo del puño, muñeca, dorso, el largo de cada dedo, el pulgar) que
    pide el color de cada píxel a la "piel" de cada arma; `FDef` (la piel lisa de un material).
  - `Content/Systems/WeaponAnimationSystem.cs`: 13 líneas nuevas (191 armas animadas).
  - `tests/WeaponAnimationSourceSmokeTest.ps1`: exige `gen_fists.ps1` y al menos 191 armas.
  - `tools/gen_items.ps1`: comentario (los puños ya no son suyos; 130 iconos).
- Cambios: antes, un mismo guante de pie (dedos arriba) recoloreado 13 veces. Ahora cada uno es un
  puño que golpea a la derecha, de lado: el puño de la ropa a la izquierda, el dorso, y delante los
  cuatro dedos doblados uno sobre otro (cada dedo, un rollo con su pliegue oscuro y el nudillo con
  luz), el pulgar encima. Se usan con `useStyle` Shoot: el juego lo sostiene recto hacia el cursor.
  Cada uno con su silueta y su movimiento: Padded (vendas, la punta suelta ondea), Iron (manopla de
  hierro con anillos, un brillo baja), Prospector's (puño ancho, correa con hebilla de oro, una
  moneda gira), Thornfist (enredadera con espinas, esporas), Molten (roca, lava que late en los
  nudillos y en una grieta, llamas), Bloodfeast (mano abierta con tres garras de hueso abiertas en
  abanico, una vena que late, sangre), Training (guante de boxeo, un ala que aletea), Mythril
  (placas, un fragmento de hielo que crece), Hallowed (nudillos de oro, un halo con una luz que lo
  recorre), Nightfall (media luna de oro delante del puño, un brillo y una gota de icor),
  Plaguebringer (caparazón y cuerno de escarabajo, veneno), Luminite (cristales en el dorso, motas
  que caen hacia el puño), Eternal Fury (oro, los cuatro fragmentos en cruz que despiertan por turnos,
  llamas de sombra). Los colores siguen la tabla de `gen_punches.ps1`, así puño y puñetazo casan.
- Fallos encontrados y arreglados (D-030):
  - Primer borrador en diagonal (como las garras de vanilla): 13 botellas, sin dedos ni nudillos →
    de lado, dedos apilados.
  - Siete con la misma silueta → cada uno con algo que sobresale (barra, moneda, espinas, llamas,
    garras, ala, hielo, halo, media luna, cuerno, cristales, puño en trompeta).
  - Las vendas del Padded en diagonal cada 3 píxeles hacían un tablero de ajedrez (parecía un saco
    de punto) → anillos en la muñeca y una sola vuelta en diagonal.
  - La placa de oro del Prospector's parecía la ventana de un farol → correa con hebilla cerrada.
  - La lava en todos los pliegues del Molten lo volvía un barril a rayas → solo junto a los nudillos.
  - Las garras rectas y paralelas del Bloodfeast parecían papas fritas, la vena recta una raya →
    garras en abanico y una vena que se ramifica.
  - Las juntas en los dedos del Mythril dibujaban letras "E" → sin juntas en los dedos.
  - Las facetas en zigzag del Luminite eran ruido → una faceta y cristales que salen del dorso.
  - Las gemas del Eternal Fury en columna eran una escalera de colores → en cruz.
  - El cuerno del Plaguebringer era un lápiz clavado en una caja y el caparazón se perdía en el puño
    oscuro → cuerno curvo y grueso en la raíz; el puño verde, el caparazón oscuro.
  - Revisor: poco contraste en Molten, Plaguebringer, Prospector's y Padded (los brillos eran
    pocos píxeles) → tonos de luz más claros y contorno más oscuro; "contorno claro" en Nightfall
    (el cuerpo tan oscuro como el contorno del oro) → violeta un poco más claro.
- Verificación: generador determinista (2 pasadas, 0 diferencias); `gen_items` no cambió ningún
  otro PNG; los `_Punch` intactos; compila; 202/202. Revisor (primer fotograma contra Bladed Glove,
  Fetid Baghnakhs y Power Glove): sin avisos de tamaño, color ni contraste; quedan 1-2 píxeles
  sueltos en Luminite y Thornfist (motas y esporas: partículas, estilo conocido).
- Pendientes/riesgos: sin probar en el juego (en la mano al golpear, en la barra a 1x, tirado en el
  suelo). Los puñetazos (`_Punch`) quedan para la pasada de proyectiles.

## 2026-12-12 - Cada arma del Invocador con su propio diseño y su animación (D-060); los tomos, en la mano como libro

- Objetivo: la quinta familia de D-060 (el dueño: "arregla los libros y sigue con el summoner").
- Archivos principales:
  - `tools/gen_summon_items.ps1` (nuevo): 49 armas: 16 látigos (los 14 de las subclases, Revenite
    y Nullsteel, y el Training Whip), 12 grimorios (los 11 del Necromancer y el Beginner
    Necromancy Book), 7 kits de dron, 7 estandartes de la legión, los 6 recuerdos de la manada
    (D-053) y el Tamer's Whistle. Ayudantes propios: `SPath`/`SDraw`/`SGrip` (la tralla como curva
    con su onda), `SMir` (la misma curva en espejo), `GOpen` (libro abierto de frente), `DQuad`
    (dron visto desde arriba) y `LPole`.
  - `tools/weapon-kit.ps1`: recibe los ayudantes `MShaft`, `MStaff`, `MDia`, `MBook`, `MShard`,
    `MClaws`, `MGem`, `MStamp`, `MAt`, `MPol` y `MArc` (antes en `gen_magic.ps1`; la magia sale
    con los mismos PNG).
  - `Content/Systems/WeaponAnimationSystem.cs`: 49 líneas nuevas (178 armas animadas).
  - `tests/WeaponAnimationSourceSmokeTest.ps1`: exige `gen_summon_items.ps1` y al menos 178 armas;
    los tótems ya no son la excepción "quieta".
  - `tools/gen_items.ps1`: comentario (el Invocador ya no es suyo; 143 iconos).
  - `Content/Items/Weapons/Magic/CurseWeapon.cs` y `ElementalStaff.cs`: `HeldAsStaff`; los 9 tomos
    (Initiate's Grimoire, Forbidden Tome, Abyssal Codex, Grimoire of Sin, Tome of the Abyss, Book
    of Collapse, Necronomicon, Magma Tome, Grimoire of the Four Elements) lo ponen en false.
- Cambios:
  - Látigos: antes uno con gancho recoloreado 16 veces. Ahora van en diagonal como los de vanilla,
    cada uno con su forma (ninguna repetida: 8 curvas y sus espejos) y con el aspecto de su
    proyectil (cuerda, cuero trenzado, enredadera, tendón, cadena, piel, placas, energía, cable).
  - Grimorios: se usan en alto, así que van abiertos y de frente, y algo sale de las páginas.
  - Drones: vistos desde arriba, cuatro rotores en X que giran (las dos diagonales al revés).
  - Tomos de magia: ya no son bastón; el juego no gira su rombo 45° en la mano.
- Fallos encontrados y arreglados (D-030):
  - Látigos con la misma curva (cuatro con la S, tres con el arco) → una forma cada uno.
  - El Leather Lash enrollado sobre sí mismo era un nudo; el Molten y el Omega con lazo, una maraña;
    el Feral con la punta en espiral, una cuchara → solo el primer tercio va grueso y el lazo es ancho.
  - Rayas de un píxel en la cuerda, la trenza, las placas y el cable (ruido 52-68 %, vanilla
    17-24 %) → tramos de dos píxeles (13-32 %).
  - Mano esquelética del Beginner = un tenedor → una calavera pequeña que asoma.
  - Las gotas del Lich, simétricas sobre las páginas, eran ojos → suben desfasadas.
  - Moscas y murciélagos de un píxel con contorno eran cruces → sin contorno y con alas claras.
  - Corazón del Sacrifice partido en "Y" por el cuchillo en diagonal → daga vertical en la muesca.
  - Puntos del Swarm = dados; espadas planas del War = libro tachado; losa del Titan = banco.
  - Pupila de rendija del Void = pajarita → ojo pálido, iris y pupila.
  - Drones de lado (dos mástiles y una pala) = mesas → desde arriba.
  - Construct Core: raqueta, luego un búho (los puntos de runa eran ojos) → cubo con una veta.
  - Fusion Matrix: aro en un palo = lupa (el mismo fallo de los orbes) → rombo de piedra.
  - Sentinel Beacon: portería → farol con jaula. Phantom Reliquary: visera → capilla alta.
  - Singularity Core: sombrero, luego diana cuadrada → disco grande con borde y rayos.
  - Raptor Talon: brócoli, luego girasol → la garra en hoz del raptor.
  - Silbato: con cordón era un ratón; con anilla, una nariz → el silbato solo.
  - Wisp Lantern con poco contraste (0,31 contra 0,60) → el cristal iluminado (0,70).
- Verificación: dos pasadas del generador dan los mismos PNG; `gen_items` no cambió ningún otro
  PNG; compila; 202/202. `sprite_check` sobre el primer fotograma contra Leather Whip y
  Firecracker (látigos), Spell Tome (grimorios), Optic Staff (drones), Imp Staff (estandartes) y
  Slime Staff (tótems): sin avisos de tamaño ni de color; quedan "contorno claro" en lo que brilla
  (Legion Lash, Void Grimoire) y un murciélago suelto del Swarm (partícula).
- Pendientes/riesgos: nada probado en el juego. Los látigos se ven en el inventario y en la mano
  solo un instante (`noUseGraphic`: al usarlos se ve el proyectil de `gen_whips.ps1`).
## 2026-12-12 - Cada arma mágica con su propio diseño y su animación (D-060)

- Objetivo: la cuarta familia de D-060, después de las espadas, las armas de fuego y los arcos.
- Archivos principales:
  - `tools/gen_magic.ps1` (nuevo): 40 armas mágicas: las 13 del Cursed Mage (con su tomo de
    promoción), las 8 del Infinity Mage y la Apprentice Wand, las 16 del Elementalist (con su bastón
    de promoción) y los cetros de Revenite y Nullsteel. Dibuja con `weapon-kit.ps1` y añade `MShaft`
    y `MStaff` (asta diagonal de 2 píxeles), `MDia` (rombos sobre la diagonal), `MBook` (el tomo de
    vanilla: tapa en rombo, páginas y contratapa), `MShard` (esquirla en punta), `MGem`, `MArc`,
    `MClaws` y `MStamp`.
  - `Content/Systems/WeaponAnimationSystem.cs`: 40 líneas nuevas (129 armas animadas).
  - `tests/WeaponAnimationSourceSmokeTest.ps1`: exige `gen_magic.ps1` y al menos 129 armas.
  - `tools/gen_items.ps1`: comentario (la magia ya no es suya; la salta sola: 192 iconos).
  - `.claude/skills/eternia-sprites/SKILL.md`: reglas de la magia y fila en la tabla.
- Cambios:
  - Antes eran 5 plantillas recoloreadas: un palo de 1 píxel con una gema diminuta, un libro de pie
    con un símbolo, un orbe sobre una peana. Ahora, como en vanilla, bastones, cetros y varitas van
    en diagonal (el juego los gira al apuntar), los tomos son un rombo y los dos cetros que se
    empuñan como pistola (Revenite, Nullsteel) van tumbados, como el Aqua Scepter. Lo que se mueve,
    entre otros: una araña que baja del Initiate's Grimoire, la llama de sombra del Cursed Apprentice
    Tome, la corona del sol negro del Eclipse Staff, el limo que gotea del Forbidden Tome encadenado,
    la cadena del Grimoire of Sin, la grieta que se abre en el Tome of the Abyss, el ojo del Doom
    Orb, anillos que se cierran en el Book of Collapse, la arena del reloj del Sceptre of the End,
    un espectro que sale del Necronomicon, la taza que rebosa en el Wellspring Tome, la luz que
    recorre el infinito del Codex of the Infinite, una chispa que salta en el Spark Rod, el núcleo
    que flota en el Granite Core, la nube del Gale Scepter, el fénix que bate las alas, el tornado
    del Hurricane Staff, cuatro cometas alrededor del Cataclysm Staff y el mundo que gira en el
    Heart of Gaia.
- Fallos encontrados y arreglados (D-030):
  - Los tomos llevaban dos líneas de borde: la tapa era un rombo pequeño dentro de un marco → una.
  - El remolino de tres brazos del Book of Collapse parecía una esvástica → anillos que se cierran.
  - El aro de garra seguido hacía que el Doom Orb pareciera una sartén y el Storm Orb una lupa →
    tres garras sueltas.
  - El reloj de arena era un rectángulo (una pila) → tapas, postes y cintura de 1 píxel.
  - Rombos de 1 píxel separados por 1 se leían como tablero de ajedrez (Recursion Scepter y los
    anillos del Book of Collapse) → rombos rellenos y un solo anillo por fotograma.
  - El Glacial Scepter parecía un martillo; el Seismic Scepter un hueso → esquirlas en punta.
  - Las tres plumas del Gale Scepter parecían un tridente → una nube.
  - El fénix y el tornado flotaban separados del bastón → percha y punta apoyadas en el asta.
  - El Nullsteel Scepter parecía una linterna → dos dientes pesados que sujetan el vacío.
  - El destello del aro exterior del Recursion Scepter quitaba el contorno en un fotograma (el
    contorno parpadeaba) → el destello va por la paleta del fotograma.
  - Poco contraste en Heart of Gaia, Revenite y Nullsteel → nubes, brillos y luces reales.
- Verificación: dos pasadas del generador dan los mismos PNG; `gen_items` no cambió ningún otro
  PNG; compila; 202/202. `sprite_check` sobre el primer fotograma, contra Water Bolt (tomos), Wand
  of Sparking (varitas), Amethyst y Spectre Staff (bastones), Bat Scepter (cetros), Magic Missile
  (orbes con asta), Nebula Arcanum (Boundless Orb) y Aqua Scepter (los tumbados): sin avisos de
  tamaño ni de color; solo "contorno claro" en lo que brilla y chispas sueltas (estilo conocido).
- Pendientes/riesgos: nada probado en el juego. El Cursed Mage y el Elementalist marcan todas sus
  armas como bastón, también los tomos: en la mano el rombo sale girado 45°. Preguntar al dueño si
  sus 9 tomos pasan a `Item.staff = false` (como los de vanilla).

## 2026-12-12 - Cada arco con su propio diseño y su animación (D-060)

- Objetivo: la tercera familia de D-060, después de las espadas y las armas de fuego.
- Archivos principales:
  - `tools/gen_bows.ps1` (nuevo): 21 arcos y ballestas: los 16 del Archer, el Training Bow, el
    Revenite Longbow y la Nullsteel Repeater del Ranger, y el Longbow y la Resonant Crossbow de
    promoción. Dibuja con `weapon-kit.ps1` y añade `DCurve`, `BowSpan`, `BowTone` y `BowCurve`.
  - `tools/gen_guns.ps1`: + la Energy Sidearm (la pistola de promoción del Energy Gunner, que se
    había quedado en la plantilla de `gen_items`). Ya son 47.
  - `Content/Systems/WeaponAnimationSystem.cs`: 22 líneas nuevas (89 armas animadas).
  - `tests/WeaponAnimationSourceSmokeTest.ps1`: exige `gen_bows.ps1` y al menos 89 armas.
  - `tools/gen_items.ps1`: comentario (los arcos ya no son suyos; los salta solo).
- Cambios:
  - Antes los 18 arcos eran un mismo dibujo de 7x16 recoloreado, más pequeño que los de vanilla, con
    una cuerda blanca gruesa. Ahora cada uno se dibuja desde su nombre y lo que hace, a la manera de
    vanilla: la cuerda recta a la izquierda, del color del material, y las palas en D hacia la
    derecha. Lo que se mueve: el lazo del Training Bow, las hojas del Hunter's Branch, una luciérnaga
    en el Woodland Longbow, tres puntos que cuentan hasta el tercer tiro en el Falcon Bow, el viento
    en el Wind Whisper, un avispón en el Jungle Stinger, un gusano que se asoma en el Corrupt Hunter,
    el corazón que late en el Crimson Hunter, la lava que baja por el Molten Longbow, las gemas del
    Revenite que despiertan, las poleas que giran en el Mythril Precision Bow, un carámbano que crece
    y se rompe en el Frostpiercer, un zarcillo en el Chlorophyte Sniper Bow, la luna que cruza el sol
    en el Eclipse Recurve, los glifos del Temple Judgement, el ojo y la niebla del Dragonbone Bow,
    los cuatro fragmentos del Celestial Horizon, el amanecer que sube por el Eternal Horizon, un
    virote que entra en la Nullsteel Repeater, la cuerda que vibra en el Longbow y el diapasón que
    suena en la Resonant Crossbow.
  - Fallos nombrados y corregidos en la revisión (D-030): con 2 píxeles por fila las palas
    inclinadas salían en escalera (ahora `BowSpan` ensancha la fila según la pendiente); la curva en
    seno dejaba una V (ahora media elipse); cuerdas blancas iguales en todos; plumas del Falcon en
    damero; el vacío del Eternal Horizon era una bola negra pegada por fuera (ahora engastado en oro).
- Verificación:
  - compila y pasan las 202 pruebas; `gen_bows` dos veces da los mismos PNG; `gen_items` no cambia
    ningún otro PNG;
  - `sprite_check` sobre el frame 0 contra su par de vanilla (Wooden, Demon, Molten Fury, Hellwing,
    Ice, Pulse, Tsunami, Phantasm, Hallowed Repeater): sin avisos de color; el Longbow se acortó
    (144 % → 133 % del Molten Fury); el Molten Longbow subió de contraste. Queda "contorno claro"
    en el Molten Longbow: es la lava, que brilla (estilo conocido);
  - no se probó dentro del juego.
- Pendientes/riesgos:
  - `Shp-Bow` y `Shp-Gun` de `gen_items.ps1` quedan sin uso (como `Shp-GunslingerGun`): preguntar
    al dueño antes de borrarlos;
  - faltan la magia, el Invocador, el Fighter, el Guardian y el resto de la promoción.

## 2026-12-12 - Cada arma con su propio diseño y su animación: espadas y armas de fuego (D-060)

- Objetivo: el dueño pidió que todas las armas "se sientan diferente al terraria normal y al
  calamity", cada una con identidad propia y sin "grupos". Se hace familia por familia.
- Archivos principales:
  - `tools/weapon-kit.ps1` (nuevo): el kit de dibujo de las armas. Tiene la rejilla en diagonal de
    las espadas y el dibujo de perfil por materiales (`WB`, `WL`, `WC`, `WShade`, `WTones`). Lleva
    contorno selectivo por fuera, `WMerge` (une colores casi gemelos) y `WStack`/`WPreview`.
  - `tools/gen_swords.ps1` (reescrito, commit `fb618cd`): 21 espadas.
  - `tools/gen_guns.ps1` (nuevo): 46 armas de fuego (Pistolero + Training Pistol, 9 prototipos del
    Ranger, 21 del Energy Gunner).
  - `Content/Systems/WeaponAnimationSystem.cs` (nuevo): la tabla de armas animadas;
    `Main.RegisterItemAnimation` + `ItemID.Sets.AnimatesAsSoul`, como el alma de ExampleMod.
  - `tools/gen_items.ps1`: se salta los nombres que dibuja un generador con el kit.
  - `tools/gen_poster.ps1`: toma de la tabla cuántos frames tiene cada arma.
  - `tests/WeaponAnimationSourceSmokeTest.ps1` (nuevo): tabla, PNG y generadores de acuerdo, con
    los mismos ticks. `SwordSpriteSourceSmokeTest` mide el frame 0.
- Cambios:
  - Cada arma tiene 4 frames y algo se mueve en la mano, en el inventario y en el suelo.
  - Antes, 30 de las 46 armas de fuego eran 4 plantillas recoloreadas.
  - De paso: `WRender` y `WOutline` confundían mayúsculas (`pL` con `pl`).
- Verificación:
  - compila y pasan las 202 pruebas; los generadores son deterministas (dos pasadas, mismos PNG);
  - `sprite_check` sobre el frame 0 contra su par de vanilla: sin avisos de color; el contraste
    entra en el rango de vanilla (0,42-0,86);
  - no se probó dentro del juego.
- Pendientes/riesgos:
  - faltan los arcos, la magia, el Invocador, el Fighter, el Guardian y la promoción;
  - después, los proyectiles y los impactos;
  - el CHANGELOG para jugadores irá al abrir la 0.11.

## 2026-12-11 - Los Prototipos sueltan bolsa, máscara, trofeo y reliquia (D-059)

- Objetivo: que los dos jefes suelten lo que suelta un jefe de vanilla (punto 2).
- Archivos principales:
  - `Content/NPCs/Bosses/PrototypeBoss.cs`: `ModifyNPCLoot` en el orden de vanilla, `Spoils()` y
    los cuatro tipos de objeto de cada jefe (`Prototype01.cs` y `Prototype02.cs`);
  - `Content/Items/Bosses/Loot/`: las bolsas (`PrototypeBag<TBoss>`), las máscaras, los
    trofeos y las reliquias;
  - `Content/Tiles/Furniture/`: el trofeo en la pared (3x3, un estilo por jefe) y la reliquia
    (pedestal 3x4 con la estatua flotando, copiado de la reliquia de ExampleMod);
  - `tools/gen_bossloot.ps1`: todos los dibujos, a las medidas de vanilla;
  - `tests/BossLootSourceSmokeTest.ps1` y `en-US.hjson`, con 8 nombres nuevos;
  - `tools/gen_content_table.ps1`: reconoce una clase base genérica (`PrototypeBag<TBoss>`), para
    que las bolsas salgan en `docs/CONTENIDO.md`.
- Cambios:
  - Antes el botín caía suelto en todos los modos y no había ninguna de las cuatro piezas.
  - Ahora sale un trofeo (1 de 10) en todos los modos.
  - Fuera de Experto, el botín cae suelto con la máscara (1 de 7).
  - En Experto y Maestro sale una bolsa por jugador, con el mismo botín, la máscara y las
    monedas.
  - En Maestro sale también la reliquia.
- Verificación:
  - compila y pasan las 201 pruebas;
  - `sprite_check` sin avisos contra la bolsa, la máscara, el trofeo y la reliquia de Skeletron;
  - no se probó dentro del juego.

## 2026-12-11 - A los Prototipos se les puede pegar en todo el cuerpo (D-058)

- Objetivo: que los disparos no atraviesen las piernas ni la cabeza (último paso del punto 1).
- Archivos principales:
  - `Content/NPCs/Bosses/PrototypeBoss.cs`: `Core`, `HitboxWidth` y `HitboxHeight`,
    `ModifyCollisionData`, el dibujo centrado y los puntos débiles calculados con `SocketY`;
  - `Prototype01.cs` y `Prototype02.cs`;
  - `PrototypeChainLash.cs` (`AnchorOf` desde el núcleo);
  - `tests/BossPrototypeSourceSmokeTest.ps1` y `tests/BossSpriteSourceSmokeTest.ps1`.
- Cambios:
  - Antes la zona de golpe era 92x112 alrededor del núcleo, alto en el pecho.
  - Ahora `NPC.Center` es el centro del cuerpo y la zona lo cubre de la cabeza a los pies: 120x300
    el 01 y 150x350 el 02.
  - Lo que usaba el centro como núcleo pasa a `Core`, así que la pelea se mueve, apunta y dispara
    igual que antes.
  - El daño por contacto sigue en 92x112 alrededor del núcleo.
- Verificacion:
  - compila y pasan las 200 pruebas;
  - la zona nueva contiene el 78-94 % del dibujo, y el cuerpo llena el 52-82 % de la zona;
  - imagen con las tres zonas dibujadas sobre cada jefe;
  - no se probó dentro del juego.

## 2026-12-11 - Cada Prototipo muere a su manera

- Objetivo: una muerte propia para cada jefe (el punto 1 de las mejoras).
- Archivos principales: `Content/NPCs/Bosses/PrototypeBoss.cs` (`CheckDead`, el reloj de muerte
  en `NPC.ai[1]`, `DoDeath`, `FinalBurst`, los ganchos `DeathFx`, `DrawDeath` y `DeathBurst`),
  `Prototype01.cs`, `Prototype02.cs`, `PrototypeChainLash.cs` y
  `tests/BossPrototypeSourceSmokeTest.ps1`.
- Cambios:
  - El golpe mortal deja al jefe con 1 de vida mientras muere: no ataca, no hace daño, no sangra
    por los debuffs y sus cadenas desaparecen.
  - El servidor (o la partida de un jugador) da después el golpe final, enviado a todos.
  - El 01 arde de los pies a la cabeza (columnas de píxeles cortadas por un borde de fuego) y su
    núcleo estalla.
  - El 02 se llena de luz entre rayos dorados y se hace añicos (una silueta blanca hecha de su
    dibujo, teñida de oro).
- Verificacion: compila; 200/200 pruebas; vista previa de las dos muertes. No se probó dentro del
  juego (ni en multijugador).

## 2026-12-11 - La fase 3 de los Prototipos tiene su propio dibujo

- Objetivo: que el jefe se vea roto al entrar en la fase 3 (el punto 1 de las mejoras).
- Archivos principales: `tools/gen_bosses.ps1` (bandera `$script:P3`; cada jefe se dibuja dos
  veces), `Content/NPCs/Bosses/PrototypeBoss.cs` (cambia de hoja con `phase == 3`, abstracto
  `BreakApart`), `Prototype01.cs`, `Prototype02.cs`, cuatro PNG nuevos (`_Phase3` y
  `_Phase3_Glow` de cada uno) y `tests/BossSpriteSourceSmokeTest.ps1`.
- Cambios: al 01 se le rompen las cadenas (trozos colgando de los grilletes, sin anclas), más
  grietas, más fuego y la cabeza alta. Al 02 se le abre el oro en grietas de luz, se le rompe el
  halo, se le parte una punta de la corona, se le rasga la capa, pierde una hoja por ala y el orbe
  crece. Cada uno tiene su estallido al romperse. Las hojas normales salen idénticas.
- Verificacion: compila; 200/200 pruebas; `sprite_check` (01 fase 3: 36 colores, contorno 81 %;
  02 fase 3: 46 colores, contorno 87 %). No se probó dentro del juego.

## 2026-12-11 - Los ataques de los Prototipos encajan con sus dibujos

- Objetivo: el punto 1 de las mejoras de los jefes. Los dos usaban los ataques azules de la
  máquina vieja (espada y drones), aunque el 01 ya no tiene espada.
- Archivos principales: `Content/NPCs/Bosses/PrototypeBoss.cs`, `Prototype01.cs`,
  `Prototype02.cs`; en `Content/Projectiles/Bosses`: `PrototypeShotColors.cs`,
  `PrototypeClawSlash.cs`, `PrototypeSeeker.cs`, `PrototypeSoulWisp.cs` y
  `PrototypeChainLash.cs` (nuevos); `PrototypeDrone.cs`, `PrototypePlasmaBolt.cs`,
  `PrototypeShockwave.cs` y `PrototypeEnergySlash.cs`; `tools/gen_bolts.ps1` y
  `tools/gen_slashes.ps1`; tres pruebas.
- Cambios: cada disparo lleva en `ai[2]` qué jefe lo lanzó (01 violeta, 02 dorado). El 01 deja
  zarpazos, lanza fuegos del alma y tiene el latigazo de cadena (aviso de 36 ticks y luego daño en
  línea). El 02 deja un tajo dorado y lanza hojas de sus alas. Los dibujos del plasma y de la onda
  pasan a gris claro para teñirse.
- Verificacion: compila; 200/200 pruebas. No se probó dentro del juego.
- Pendientes/riesgos: la longitud de la cadena (620 px) y el aviso (36 ticks) están puestos a
  ojo; mirar en el juego si se esquiva bien.

## 2026-12-11 - Los Prototipos rediseñados: The Failed Vessel y The Vessel Repaired (D-056, D-057)

- Objetivo: el dueño dijo que los jefes parecían "hechos por un niño". El 01 sigue su documento
  de diseño y su foto; el 02 es "el 01 reparado y más majestuoso".
- Archivos principales: `tools/gen_bosses.ps1`, `Content/NPCs/Bosses/PrototypeBoss.cs`,
  `Prototype01.cs`, `Prototype02.cs`, sus PNG (cuerpo, `_Glow` y `_Head_Boss`),
  `tests/BossSpriteSourceSmokeTest.ps1`, `docs/prototype01-design.md` y `docs/prototype02-design.md`.
- Cambios: el 01 es un prisionero encadenado de hueso y armadura negra con núcleo violeta y
  llamas; el 02 es ese cuerpo reparado con oro, con corona, halo, alas de hojas, capa carmesí,
  orbe y espada, y energía dorada. Hojas `_Glow`, estelas, chispas propias de cada uno
  (`EmberSpot` abstracto) y `CoreLift`, que sube el dibujo para que el núcleo caiga donde lo
  espera el código. Se quitaron las funciones de la urna (D-055, reemplazada).
- Verificacion: compila; 200/200 pruebas; `sprite_check` (02: 46 colores, contraste 0,74,
  contorno oscuro 89 %). No se probó dentro del juego.
- Pendientes/riesgos: la zona de golpe (92x112) no cubre todo el dibujo; el CHANGELOG para
  jugadores espera el número de la próxima versión.

## 2026-12-10 - Tech Summoner, paso 10: la guía y terminado (D-054)

- Objetivo: cerrar el Tech Summoner: guía, lista de terminadas y textos para jugadores.
- Archivos principales: `docs/tech-summoner-guide.md` y `docs/en/tech-summoner-guide.md` (nuevas),
  `Content/Progression/ReleaseState.cs`, `description.txt`, `description_workshop.txt`,
  `changelog.txt`, `README.md`, `tools/discord.ps1`.
- Cambios: doce subclases terminadas (el Invocador completo); READY en las dos descripciones; el
  Workshop junta 0.1-0.4 y 0.5-0.6 para caber (7846 de 7900); los textos de la 0.10 ya no citan
  las reglas viejas del traje; las guías del Beast Tamer y del Tech Summoner, en la lista de
  #guides (sin publicar).
- Verificacion: compila; 200/200 pruebas. No se probó dentro del juego.
- Pendientes/riesgos: jugarlo entero; publicar las guías en #guides con el sí del dueño.

## 2026-12-10 - Tech Summoner, paso 9: la simulación (D-054)

- Objetivo: que la Q del Tech Summoner valga contra un jefe lo que las de sus dos hermanas.
- Archivos principales: `tools/sim_tech_assemble.ps1` (nueva), `Content/Tech/AssembleRules.cs`,
  `TechSummonerPlayer.cs`, `SuitWeapon.cs`, `DroneMinion.cs`, `DroneLaser.cs`, `DroneMissile.cs`,
  `DreadnoughtSet.cs`, `AwakeningCeremony.cs` y dos pruebas.
- Cambios: el traje dura 10 s y descansa 15 s en todos los escalones; el arma, x1,1 la flota antes
  de Plantera y x1,3 desde Plantera; torretas 0,4; la chatarra, 0,14 piezas por dron y segundo; el
  Dreadnought +10 %. La Q pasa de +41/+57/+70/+95/+174 % a +17/+25/+46/+53/+112 %. Detalle:
  `docs/tech-summoner-assemble.md`, paso 9.
- Verificacion: compila sin avisos nuevos; 200/200 pruebas. No se probó dentro del juego.
- Pendientes/riesgos: la simulación no cuenta las placas rotas; cuánto recoges es una estimación.

## 2026-12-10 - Tech Summoner, paso 8: el balance contra vanilla (D-054)

- Objetivo: los drones, las armas del traje y los látigos tech contra vanilla 1.4.4.9.
- Archivos principales: los siete `*DroneKit.cs`, `DroneKit.cs`, `LegionStaff.cs`, `DroneLaser.cs`,
  `TechWhip.cs`, `CircuitLash.cs`, `OmegaLash.cs` y `tests/TechDpsSourceSmokeTest.ps1` (nueva).
- Cambios: cada dron a 0,90-0,96x la invocación vanilla de su etapa por hueco (antes 0,19-0,63x),
  solo moviendo el daño; los látigos tech a 0,89-0,95x; arreglado el doble bono de invocación en
  los drones y en la legión (`originalDamage = Item.damage`); `DroneLaser` es `MinionShot`. Detalle:
  `docs/tech-summoner-assemble.md`, paso 8.
- Verificacion: compila sin avisos nuevos; 200/200 pruebas. No se probó dentro del juego.
- Pendientes/riesgos: el Advanced Summoner pega menos con equipo que antes (era el bug); los drones
  a distancia pueden quedar algo por encima de sus parejas en el juego (DPS Meter).

## 2026-12-10 - Tech Summoner, paso 7: la familia de accesorios (D-054)

- Objetivo: los accesorios del Tech Summoner, una sola familia que se funde, con su pacto.
- Archivos principales: `Content/Items/TechFamily.cs`, `Content/Items/Accessories/AssemblyCore.cs` y
  `MachineCovenant.cs` (nuevos), `CapacitorBank.cs`, `FusionCapacitor.cs`, `ReactivePlating.cs`,
  `EternalCrown.cs`, `HostCovenant.cs`, `WildCovenant.cs`, `Content/Tech/AssembleRules.cs`,
  `tools/gen_items.ps1`, `en-US.hjson`, `tests/TechFamilySourceSmokeTest.ps1` (nueva) y dos pruebas.
- Cambios: Capacitor Bank → Fusion Capacitor y Reactive Plating → Assembly Core → Covenant of the
  Machine; los tres pactos de Invocador se rechazan entre sí. Detalle:
  `docs/tech-summoner-assemble.md` §9, paso 7.
- Verificacion: compila sin avisos nuevos; 199/199 pruebas. No se probó dentro del juego.
- Pendientes/riesgos: que el rechazo entre pactos funcione en el inventario real.

## 2026-12-10 - Tech Summoner, paso 6: las tres armaduras (D-054)

- Objetivo: una armadura por parte del oficio, con el bono solo para el Tech Summoner.
- Archivos principales: `Content/Items/Armor/SalvagerSet.cs` y `DreadnoughtSet.cs` (nuevos),
  `ExoframeSet.cs`, `Content/Players/TechSummonerPlayer.cs` (`AccMagnetMult`), `tools/gen_armor.ps1`
  (cabezas `weldmask` y `mechhead`), sus PNG, `en-US.hjson` y tres pruebas de armaduras.
- Cambios: Salvager (inicio de hardmode: chatarra +25 % y el imán +50 %), Exoframe rehecho (tras
  los mecánicos: placas +20 % y el traje 2 s más; piezas del peldaño del medio) y Dreadnought (tras
  Golem: +2 huecos, arma y torretas +15 %). Detalle: `docs/tech-summoner-assemble.md` §9, paso 6.
- Verificacion: compila sin avisos nuevos; 198/198 pruebas. No se probó dentro del juego.
- Pendientes/riesgos: ver las dos cabezas nuevas en movimiento.

## 2026-12-10 - Tech Summoner, paso 5: la rama Tech (D-054)

- Objetivo: la rama del árbol escrita hasta la keystone, alrededor de la chatarra y el traje.
- Archivos principales: `Content/Passives/PassiveRegistry.cs`, `Content/Players/TechSummonerPlayer.cs`,
  `EterniaStatsPlayer.cs`, `KeystonePlayer.cs`, `MilestonePlayer.cs`, `Content/Tech/AssembleRules.cs`,
  `SuitWeapon.cs`, `ScrapSystem.cs`, `Content/Projectiles/Summoner/DroneMinion.cs`, `Content/UI/SoulUI.cs`,
  `tests/TechBranchSourceSmokeTest.ps1` (nueva) y tres pruebas del árbol.
- Cambios: 19 nodos (bono simple + vuelta al Tech Summoner; cuatro huecos solo suyos) y ENDLESS
  ASSEMBLY; los 8 nodos viejos y COMBAT PROTOCOL devuelven sus puntos; la afinidad Tech y los
  milestones del Tech Summoner dan penetración de armadura en vez de un crítico que los esbirros no
  hacen; la hoja del Alma muestra los milestones de los Invocadores. Detalle:
  `docs/tech-summoner-assemble.md` §9, paso 5.
- Verificacion: compila sin avisos nuevos; 198/198 pruebas. No se probó dentro del juego.
- Pendientes/riesgos: el crítico falso de "Wraith Form" (rama Shadow, P3); las cifras, en la
  simulación (paso 9).

## 2026-12-09 - Tech Summoner, paso 4: los escalones (D-054)

- Objetivo: que el traje crezca con el mundo (Plantera y el Moon Lord).
- Archivos principales: `Content/Tech/AssembleRules.cs`, `SuitWeapon.cs`,
  `Content/Players/TechSummonerPlayer.cs`, `Content/UI/TechSummonerUI.cs`,
  `Content/Systems/AwakeningCeremony.cs` y `tests/TechSummonerSourceSmokeTest.ps1`.
- Cambios: tras Plantera, el segundo tipo de dron se suma como torreta que dispara sola (la mitad
  del daño por segundo de sus drones, a lo que ve a 640 px); tras el Moon Lord, todos los tipos, y
  sus armaduras cuentan (placas, velocidad, salto, chatarra, respuestas a un golpe); el texto
  flotante y la barra dicen cuántas torretas; el Despertar anuncia "THE SHOULDER TURRET" y "THE
  FULL ARSENAL". Detalle: `docs/tech-summoner-assemble.md` §9, paso 4.
- Verificacion: compila sin avisos nuevos; 197/197 pruebas. No se probó dentro del juego.
- Pendientes/riesgos: el daño de las torretas lo fija la simulación (paso 9).

## 2026-12-09 - Tech Summoner, paso 3: el Missile Drone (D-054)

- Objetivo: el séptimo dron, tras Plantera, y su traje.
- Archivos principales: `Content/Items/Weapons/Summoner/MissileDroneKit.cs`,
  `Content/Projectiles/Summoner/MissileDrone.cs` y `DroneMissile.cs` (nuevos, con su `.png`),
  `AssembleRules.cs`, `SuitWeapon.cs`, `TechSummonerPlayer.cs`, `DroneMinion.cs`, `PlasmaOrb.cs`,
  `tools/gen_summons.ps1`, `tools/gen_items.ps1`, `en-US.hjson` y tres pruebas.
- Cambios: el kit (clorofita y ectoplasma); misiles que buscan, aceleran y explotan empujando hacia
  fuera; el traje lanza un abanico de tres desde el hombro y sus placas estallan al recibir un golpe
  de cuerpo; las explosiones del misil y de la bola de plasma se ven en todos los clientes.
  Detalle: `docs/tech-summoner-assemble.md` §9, paso 3.
- Verificacion: compila sin avisos nuevos; 197/197 pruebas; el revisor de sprites sin avisos. No se
  probó dentro del juego.
- Pendientes/riesgos: el daño exacto (paso 8 y la simulación del paso 9); multijugador sin probar.

## 2026-12-09 - Tech Summoner, paso 2: los siete trajes (D-054)

- Objetivo: que cada tipo de dron dé su traje, con su arma y su armadura (seis ya; el Missile, en
  el paso 3).
- Archivos principales: `Content/Tech/SuitKind.cs` y `SuitWeapon.cs` (nuevos), `AssembleRules.cs`,
  `Content/Projectiles/Summoner/SuitBolt.cs`, `TeslaArc.cs`, `PlasmaOrb.cs` y `RailBeam.cs` (nuevos,
  con su `.png`), `DroneMinion.cs` y los seis drones, `TechSummonerPlayer.cs`, `TechSummonerUI.cs`,
  `tools/gen_summons.ps1` y dos pruebas.
- Cambios: el arma del traje se dispara desde el brazo con la fuerza de toda la flota pegada
  (×1,5); seis armas distintas; la armadura de cada traje (velocidad, salto, grosor de placas,
  chatarra dentro del traje, descarga o quemadura al que te golpea); un brillo del color de cada
  dron; el dron del brazo apunta. Detalle: `docs/tech-summoner-assemble.md` §9, paso 2.
- Verificacion: compila sin avisos nuevos; 197/197 pruebas. No se probó dentro del juego.
- Pendientes/riesgos: el daño exacto lo fija la simulación (paso 9); `DroneLaser` sin `MinionShot`
  (P3, paso 8); multijugador sin probar.

## 2026-12-09 - Tech Summoner, paso 1: la chatarra y ASSEMBLE (D-054)

- Objetivo: el primer paso del Tech Summoner nuevo (el dueño: "me gustaria que la Q hiciera que
  tus robots se peguen a tu cuerpo y te den una armadura y un arma especial"; "si a todo").
- Archivos principales: `Content/Tech/AssembleRules.cs`, `ScrapPiece.cs` (+ `.png`) y
  `ScrapSystem.cs` (nuevos), `Content/Players/TechSummonerPlayer.cs` (reescrito),
  `Content/Projectiles/Summoner/DroneMinion.cs` y los seis drones, `Content/UI/TechSummonerUI.cs`,
  `SubclassResourceUI.cs`, `SoulUI.cs`, `AwakeningCeremony.cs`, `MechanicTierPlayer.cs`,
  `MechanicTonicPlayer.cs`, el equipo que alimentaba el Power Core, `PassiveRegistry.cs`,
  `en-US.hjson`, `tools/gen_summons.ps1` y 9 pruebas.
- Cambios:
  - Se van el Power Core (se cargaba solo y, lleno, daba daño y defensa) y el Overdrive Protocol
    (5 s de +25 % de daño y +15 de defensa).
  - Los disparos de los drones sueltan CHATARRA local (no viaja por red); la barra se llena al
    recogerla. Llena, la Q ASSEMBLE pega los drones al cuerpo (8 sitios), con PLACAS (10 % de la
    vida máxima por dron; esquivan el golpe que cabe, frenan el que no), y el clic dispara los
    disparos de los drones al cursor 1,5 veces más rápido. Rotas las placas, los drones caen y se
    reinician 5 s. La Q otra vez lo suelta. Descanso 15/12/10 s y traje 10/12/14 s por escalón.
  - Detalle completo: `docs/tech-summoner-assemble.md` §9, paso 1.
- Verificacion: compila sin avisos nuevos; 197/197 pruebas. No se probó dentro del juego.
- Pendientes/riesgos: los siete trajes (paso 2); el Missile Drone (3); los escalones (4); la rama
  (5); multijugador sin probar.

## 2026-12-09 - Beast Tamer, paso 10: la guía y terminada (D-053)

- Objetivo: cerrar el Beast Tamer (el dueño: "haz todo el beast tamer ya luego lo pruebo").
- Archivos principales: `docs/beast-tamer-guide.md` y `docs/en/beast-tamer-guide.md` (nuevos),
  `Content/Progression/ReleaseState.cs`, `Content/Projectiles/Summoner/AlphaWhipProjectile.cs`,
  `Content/Systems/AwakeningCeremony.cs`, `README.md`, las dos descripciones y `changelog.txt`.
- Cambios:
  - La guía en español y en inglés (18 secciones y 98 filas de tabla cada una), con cada cifra
    comprobada en el código. Enlazadas en el README y en `ModMetadataSourceSmokeTest`.
  - "Beast Tamer" en `ReleaseState.FinishedSubclasses`: once subclases terminadas. READY en las
    dos descripciones (y fuera de IN PROGRESS); `ReleaseStateSourceSmokeTest` cuenta hasta TWELVE.
  - El Alpha's Lash abre la herida de bestia (8 s, `PrimalFormRules.WoundMaxTicks`): era el único
    látigo de combate que no la abría. Su tooltip lo dice.
  - El Despertar decía "your tamer whips make foes bleed": son los de combate. Corregido, y dos
    comentarios (`BeastTamerPlayer`, `PrimalFormRules`).
- Verificacion: compila; 197/197 pruebas. Workshop: 7897 de 7900 caracteres. Nada jugado.
- Pendientes/riesgos: P1 "El Beast Tamer terminado (paso 10)"; la guía inglesa espera el sí del
  dueño para #guides.

## 2026-12-09 - Beast Tamer, paso 9: la simulación (D-053)

- Objetivo: el paso 9 del Beast Tamer (el dueño: "haz todo el beast tamer ya luego lo pruebo").
  Tablas en `docs/beast-tamer-taming.md`, sección 12.
- Archivos principales: `tools/sim_beast_primal.ps1` (nuevo), `tools/xnbdump/Program.cs` (opción
  `--npcstats`), `PrimalFormRules.cs` (fuerza por escalón, `WildHuntChains`), `TamingRules.cs`
  (`HurtImmuneTicks` 60), `BeastTamerPlayer.cs`, `TamedCreatureMinion.cs` (los abanicos),
  `BeastTamerUI.cs`, `PassiveRegistry.cs` (la tarjeta de la WILD HUNT), `AwakeningCeremony.cs`.
- Cambios: la forma x2,5 / x1,8 / x1,1 según el escalón (era x1,6 siempre); el abanico primal dispara
  tiros normales; la WILD HUNT se repite una sola vez; una criatura no recibe otro golpe durante 1 s.
  La Q contra un jefe: +20/+16/+51/+49/+111 % (antes +9/+13/+67/+67/+291 %).
- Verificacion: compila sin errores; ajustadas `BeastTamingSourceSmokeTest` y
  `BeastBranchSourceSmokeTest`. Sin jugar.
- Pendientes/riesgos: P1 nuevo (jugar la simulación), P3 nuevo (la WILD HUNT no hace nada contra un
  jefe solo).

## 2026-12-08 - Beast Tamer, paso 8: el balance contra vanilla (D-053)

- Objetivo: el paso 8 del Beast Tamer (el dueño: "haz todo el beast tamer ya luego lo pruebo").
  Tablas de antes y después en `docs/beast-tamer-taming.md`, sección 12.
- Archivos principales: `TameSpeciesRegistry.cs` (el daño de las 23 especies), `TamingRules.cs`
  (`LevelDamageCap` y `LevelShare` en vez de +3 % por nivel; `ContactHitCooldown` y `StingTicks`),
  `TamedCreatureMinion.cs` (lee esos relojes), `StableUI.cs` (el tooltip del nivel),
  `BeastcallerWhip.cs`, `FeralLash.cs`, `SavageLash.cs` y `WildmendLash.cs`.
- Cambios: cada especie recién domada, por hueco, a 0,85-1x la invocación vanilla de su etapa
  (las parejas de las legiones del Advanced Summoner); el nivel suma hasta +15 % en el techo de su
  especie; el Avispón pica cada 30 ticks; los látigos del Beast Tamer en su ventana (combate 0,85-1x,
  domador 0,70-0,85x); el Savage y el Wildmend piden ectoplasma.
- Verificacion: compila sin errores; prueba nueva `BeastDpsSourceSmokeTest` (23 especies y 6
  látigos); ajustada `BeastTamingSourceSmokeTest`. Sin jugar.
- Pendientes/riesgos: P1 nuevo (jugar el balance) y P2 nuevo (los látigos de antes del Muro, de
  cualquier Invocador, a 1,15-1,47x: decide el dueño).

## 2026-12-08 - Beast Tamer, paso 7: armaduras y accesorios (D-053)

- Objetivo: el paso 7 del Beast Tamer (el dueño: "haz todo el beast tamer ya luego lo pruebo"; el
  diseño, "Decide tú"). Detalle y tablas en `docs/beast-tamer-taming.md`, sección 12.
- Archivos principales: `WildstalkerSet.cs` y `PrimevalSet.cs` (nuevos), `AlphahideSet.cs`
  (rehecho: clorofita y púas de mantícora; bono solo del Beast Tamer), `PackFamily.cs` (nuevo: quién
  absorbe a quién), `AlphasFang.cs`, `BeastlordsCollar.cs`, `PrimalTotem.cs` (rehechos),
  `WildheartMantle.cs` y `WildCovenant.cs` (nuevos), `EternalCrown.cs` y `HostCovenant.cs` (también
  consultan `PackFamily`), `BeastTamerPlayer.cs` (ganchos `AccPreyFill`, `AccCreatureLife`,
  `AccWhipHeal`, `AccFormBonusTicks`, `AccRestCutTicks`), `PrimalFormRules.cs` (`MantleRestCutTicks`,
  `MinRestTicks`), `tools/gen_armor.ps1` (dos sets; opciones `ears` y `antlers`),
  `tools/gen_items.ps1` (formas `pelt` y `wildseal`), `en-US.hjson`.
- Cambios: tres sets, uno por parte del oficio (Wildstalker la sangre, Alphahide la manada,
  Primeval la forma); la familia se funde (Fang -> Collar/Totem -> Wildheart Mantle -> con la
  Corona, Covenant of the Wild). Los dos pactos no se ponen juntos. La Q descansa al menos 5 s.
- Verificacion: compila sin errores; prueba nueva `PackFamilySourceSmokeTest`; ajustadas
  `ArmorSourceSmokeTest`, `SubclassArmorSourceSmokeTest`, `AccessorySourceSmokeTest` y
  `ArmorSpriteQualitySourceSmokeTest` (46 sets, 138 iconos). Iconos nuevos sin avisos del revisor.
  Sin jugar.
- Pendientes/riesgos: P1 nuevo en `PENDIENTES_Y_RIESGOS.md` (el Primeval y el Covenant alargan la
  forma 4 s; con WILD HUNT lo mide la simulación, paso 9).

## 2026-12-08 - Beast Tamer, paso 6: la rama Beast (D-053)

- Objetivo: el paso 6 del Beast Tamer (el dueño: "haz todo el beast tamer ya luego lo pruebo";
  el diseño, "Decide tú"). Detalle y tabla de nodos en `docs/beast-tamer-taming.md`, sección 12.
- Archivos principales: `PassiveRegistry.cs` (19 nodos Beast nuevos; la keystone WILD HUNT; 9
  nombres a `RetiredPassives`), `EterniaStatsPlayer.cs` (el bono simple de cada nodo; fuera los 8
  viejos), `KeystonePlayer.cs` (el caso "Beast" ya no da nada plano), `BeastTamerPlayer.cs`
  (`ApplyBranch` en `PostUpdateEquips`, los cuatro huecos, `BeginForm` y `HuntGoesOn`),
  `PrimalFormRules.cs` y `TamingRules.cs` (las cifras de la rama), `TamingGlobalNPC.cs`,
  `TameableGlobalNPC.cs` y `ETERNIA.cs` (la línea de rendir y `Patient`, con dos bits en el
  paquete `TameSubdue`), `TamedCreature.cs` (vida x Thick Hide), `TamedCreatureMinion.cs`
  (Ironhide Form, Will to Live), `BaseEterniaWhipProjectile.cs` (Mending Lash),
  `BeastTamingPlayer.cs` (Seasoned Pack), `BeastTamerUI.cs` ("hunt N%" durante la forma).
- Cambios: cada nodo da un bono simple a cualquier Invocador (los mismos totales que Fusion) y un
  giro al Beast Tamer en el domado, la vida, la curación, la Ferocidad o la forma; los cuatro
  huecos son solo suyos. WILD HUNT: las presas de la forma llenan la barra y, llena al acabar, la
  forma empieza otra vez sin descanso. Se retiran con reembolso Wild Bond, Alpha Beast, Primal
  Instinct, Pack Leader, Savage Alpha, Feral Roar, Bloodhound, Apex Predator y Apex Alpha.
- Verificacion: compila sin errores; prueba nueva `BeastBranchSourceSmokeTest` (cada tarjeta
  contra su código, cifras, keystone, reembolsos); ajustadas `BeastTamerSourceSmokeTest`,
  `BeastTamingSourceSmokeTest`, `PassiveRuntimeEffectsSourceSmokeTest` y
  `PassiveTreeDepthSourceSmokeTest` (Summoner 35 -> 46 nodos). Sin jugar.
- Pendientes/riesgos: P1 nuevo en `PENDIENTES_Y_RIESGOS.md`; WILD HUNT puede encadenar formas en
  eventos (lo mide la simulación, paso 9). Resuelto el P3 de "Alpha Beast".

## 2026-12-08 - Beast Tamer, paso 5: las criaturas de hardmode (D-053)

- Objetivo: el paso 5 del Beast Tamer (el dueño: "haz todo el beast tamer ya luego lo pruebo";
  la Wyvern a la fase 2). Detalle en `docs/beast-tamer-taming.md`, sección 12.
- Archivos principales: nuevos `Content/NPCs/Mythic/` (base `MythicCreature` y Griffin, Manticore,
  Phoenix, Hydra, StarDragon), `Content/Projectiles/Mythic/` (base `MythicShot` y ManticoreSpike,
  PhoenixFlame, HydraVenom, StarBreath), `Content/Items/Taming/` (bases `MythicMaterial` y
  `MythicDelicacy`, cinco materiales y cinco manjares) y `tools/gen_mythics.ps1` (todo su arte).
  Tocados: `TameSpeciesRegistry.cs` (perezoso; ocho especies nuevas), `TameSpecies.cs` (disparos,
  SKYFALL, renacer, aspecto primal), `TameDiet.cs` y `TameFood.cs` (los manjares),
  `TamingRules.cs` (`RebornLife`), `PrimalFormRules.cs` (`SkyfallRadius`),
  `TamedCreatureMinion.cs` (disparos, SKYFALL, renacer, cuadros primales, `LoadNPC` solo para
  vanilla), `tools/gen_content_table.ps1`, `en-US.hjson`.
- Verificacion: compila sin avisos; 194/194 pruebas; `.tmod` armado (852 archivos). Nada jugado.
- Pendientes/riesgos: ver `PENDIENTES_Y_RIESGOS.md` (P1 paso 5): arte de primera pasada, la IA de
  vanilla con hojas propias, cifras provisionales.

## 2026-12-08 - Beast Tamer, paso 4: la Ferocidad y PRIMAL FORM (D-053)

- Objetivo: el paso 4 del Beast Tamer: la Ferocidad se llena con sangre y la Q (PRIMAL FORM)
  transforma a sus criaturas. El dueño aprobó las seis preguntas ("si a todo") y pidió que la forma
  cambie el aspecto. Detalle en `docs/beast-tamer-taming.md`, sección 12.
- Archivos principales: nuevos `Content/Taming/PrimalFormRules.cs` (las cifras) y
  `Content/Projectiles/Summoner/PrimalPounceWave.cs` (la onda del POUNCE). Reescrito
  `Content/Players/BeastTamerPlayer.cs`. Tocados: `TamedCreatureMinion.cs`, `BleedGlobalNPC.cs`
  (`OnKill`: la presa), `ETERNIA.cs` (paquete `BeastPrey`), `TameSpecies.cs` y
  `TameSpeciesRegistry.cs` (`AuraColor`), `BeastTamingPlayer.cs` (sin los +25),
  `Content/UI/BeastTamerUI.cs` (la barra única) y `SubclassResourceUI.cs` (ya no dibuja al Beast
  Tamer), `AwakeningCeremony.cs`, `SoulUI.cs`, `PassiveRegistry.cs`, `AlphahideSet.cs`, los
  comentarios de `PrimalTotem.cs` y `BeastlordsCollar.cs`, `en-US.hjson`, los tres CHANGELOG y cuatro
  pruebas.
- Cambios: la herida de bestia en cada mordida (3 s, +1,5 s, hasta 8 s); la barra +4/s por enemigo
  que sangra (hasta 3) y +10 por presa; sin sangre, a los 5 s se vacía en 30 s. La Q: la líder o la
  de más nivel fuera (dos tras Plantera, todas tras Moon Lord), 12/14/16 s, descanso 15/12/10 s.
  La forma: x1,5 tamaño, x1,6 daño, x1,4 velocidad, x1,5 aguante; POUNCE, SWOOP, VOLLEY, FRENZY;
  contorno que late, tinte, estela, aura y el estallido al transformarse; viaja en `SendExtraAI`.
  Los ganchos del equipo y la rama se conservan con sus nombres; "la forma pega más" multiplica.
- Verificacion: compila sin avisos; 194/194 pruebas. Sin jugar.
- Pendientes/riesgos: P1 en `PENDIENTES_Y_RIESGOS.md` (qué mirar, multijugador, caminante que crece
  junto a una pared, SWOOP/POUNCE a saltos en otra pantalla). Workshop 7887 de 7900.

## 2026-12-07 - Beast Tamer, paso 3: vida, desmayo y curación (D-053)

- Objetivo: el paso 3 del Beast Tamer: sus criaturas reciben golpes, se desmayan a 0 y solo se curan
  con los látigos de domador o con su comida. El dueño eligió terminar el Beast Tamer antes de otra
  subclase y aprobó la propuesta ("si a todo"). Detalle en `docs/beast-tamer-taming.md`, sección 12.
- Archivos principales: nuevos `Content/Items/Weapons/Summoner/WildmendLash.cs` (+ `.png`) y
  `Content/Projectiles/Summoner/WildmendWhipProjectile.cs` (+ `.png`). Tocados:
  `Content/Taming/TamingRules.cs`, `TamedCreature.cs`, `Content/Players/BeastTamingPlayer.cs`,
  `Content/Projectiles/Summoner/TamedCreatureMinion.cs`, `BaseEterniaWhipProjectile.cs`,
  `Content/Items/Weapons/Promotion/BeastWhip.cs`, `Content/Items/Weapons/Summoner/BeastcallerWhip.cs`,
  `Content/UI/StableUI.cs`, `en-US.hjson`, `tools/gen_whips.ps1`, `tools/gen_items.ps1`, los dos
  tests del Beast Tamer, los CHANGELOG.
- Cambios:
  - Vida = vida máxima del dueño x 40/70/120 % por tamaño, +3 % por nivel; guardada como fracción
    (`Health`, `Fainted`; las partidas viejas cargan enteras).
  - Golpes en el cliente del dueño: cuerpos de enemigos (su daño) y disparos hostiles (el doble, como
    `Projectile.Damage` con un jugador), menos la mitad de la defensa de la criatura original; 40
    ticks de gracia; nunca una criatura rendida. La vida viaja en `SendExtraAI` y todos dibujan la
    barra de vanilla (`Main.DrawHealthBar`).
  - Desmayo: humo, "Name fainted!", línea de chat, el minion se va; el silbato la deja y avisa.
  - Látigos de domador: el látigo lee cuánto cura del objeto que lo lanzó (`OnSpawn`,
    `EntitySource_ItemUse` -> `TamingRules.WhipHeal`) y en `PostAI` cura a cada criatura propia que
    cruza, una vez por latigazo. Beast Whip 6 %, Beastcaller 8 %, Wildmend Lash 10 % (nueva: tras
    Plantera, 14 de clorofita + 2 Life Fruit, 66 de daño). Tooltips con `WithFormatArgs` (D-040).
  - Establo: 840 de ancho, columna LIFE (barra o FAINTED) y FEED (una comida, la normal antes que la
    perfecta; levanta a la desmayada), retrato apagado, aviso arriba.
- Verificación: compila sin avisos nuevos; 194/194 pruebas; solo cambiaron los dos PNG nuevos al
  regenerar; `sprite_check` sin avisos en el icono y la hoja. No se jugó.
- Pendientes/riesgos: probar en un jugador y en multijugador (lista P1 en `PENDIENTES_Y_RIESGOS.md`);
  cifras provisionales (paso 9); rayos largos de jefe sin probar; FPS con muchos disparos hostiles.

## 2026-12-07 - Beast Tamer, paso 2: el Establo (D-053)

- Objetivo: el paso 2 del Beast Tamer rehecho: el Establo (nombres, grupo, líder, nivel y
  experiencia, calidad). El dueño: "si continua". Detalle en `docs/beast-tamer-taming.md`, sección 12.
- Archivos principales: nuevos `Content/UI/StableUI.cs` y `Content/Globals/TamedShotGlobalProjectile.cs`.
  Tocados: `Content/Taming/TamedCreature.cs`, `TameSpecies.cs`, `TamingRules.cs`,
  `Content/Players/BeastTamingPlayer.cs`, `Content/Projectiles/Summoner/TamedCreatureMinion.cs`,
  `Content/Items/Weapons/Summoner/TamerWhistle.cs`, `Content/UI/EterniaUI.cs`,
  `Content/UI/EterniaHubUI.cs`, `en-US.hjson` (el texto del silbato),
  `tests/BeastTamingSourceSmokeTest.ps1`.
- Cambios:
  - La pestaña STABLE del menú (P), solo para un Invocador o quien guarda criaturas, y el clic
    derecho del silbato: una fila por criatura con retrato, nombre que se escribe (16 letras),
    calidad y nota, nivel con barra de experiencia, daño, IN PACK / RESTING, LEAD y RELEASE (dos
    clics). Escribir copia el buscador de vanilla (`PlayerInput.WritingText`,
    `Main.CurrentInputTextTakerOverride`, que `StopTyping` limpia siempre).
  - El silbato llama al grupo: el líder primero; las que descansan no salen. Una criatura nueva
    entra al grupo si cabe; la primera es el líder.
  - Niveles: cada punto de daño es un punto de experiencia, solo al lado de un Beast Tamer y en el
    cliente de su dueño (ni muñecos, ni bichos, ni estatuas). 100 x L x L por nivel, techo 10 antes
    del Muro, +3 % de daño por nivel. Provisional (paso 9).
  - Arreglo del paso 1: los aguijones del avispón recuerdan quién los disparó: envenenan (antes no)
    y dan experiencia.
- Verificacion: compila sin avisos; 194/194 pruebas. **Nada se ha jugado.**
- Pendientes/riesgos: el botón RELEASE (añadido por Claude) se queda: el dueño, "haz lo más
  conveniente". Escribir un nombre sin mover al personaje ni abrir el chat se prueba en el juego. Siguiente: el paso 3 (vida,
  desmayo y curación).


## 2026-12-07 - Beast Tamer, paso 1: domar y llamar (D-053)

- Objetivo: el primer paso del Beast Tamer rehecho: conseguir las invocaciones DOMÁNDOLAS (la idea
  del dueño, "tipo ARK"). Diseño en `docs/beast-tamer-taming.md`; detalle en su sección 12.
- Archivos principales: nuevos `Content/Taming/` (`TameFamily`, `TameDiet`, `TameRotation`,
  `TameSpecies`, `TameSpeciesRegistry`, `TameFood`, `TamingRules`, `TamedCreature`),
  `Content/Globals/TamingGlobalNPC.cs`, `Content/Globals/TamingFoodGlobalItem.cs`,
  `Content/Projectiles/Summoner/TamedCreatureMinion.cs`,
  `Content/Items/Weapons/Summoner/TamerWhistle.cs` (+ PNG de `tools/gen_items.ps1`). Reescritos:
  `Content/Players/BeastTamingPlayer.cs`, `Content/Globals/TameableGlobalNPC.cs`,
  `Content/Items/Weapons/Summoner/BeastStaff.cs`. Tocados: `ETERNIA.cs` (paquetes),
  `Content/UI/BeastTamerUI.cs`, `Content/Globals/AscensionGlobalProjectile.cs`, `en-US.hjson`,
  `tests/BeastTamingSourceSmokeTest.ps1`, `tests/BeastTamerSourceSmokeTest.ps1`,
  `tests/SummonSpriteSourceSmokeTest.ps1`, `tests/DefaultAssetCoverageSourceSmokeTest.ps1`,
  `tests/MultiplayerBleedSourceSmokeTest.ps1`, los 6 tótems.
- Cambios:
  - 15 especies de antes del Muro, cualquier Invocador. El latigazo de un Invocador que lleva su
    comida la RINDE en el 20 % o menos sin matarla: cae, no pelea, no muere, ninguna invocación la
    ataca, barra de domado y 30 s. Con su comida en la mano, clic sobre ella: la barra sube. Cada
    golpe quita barra y calidad. Calidad = limpieza + comida perfecta + rareza del mod.
  - La criatura domada se dibuja con el sprite de vanilla de la que domaste y se mueve por familia
    (camina, vuela, dispara, nada); ½, 1 o 2 huecos. El Silbato del Domador llama a las más nuevas.
  - Red: `TameSubdue`, `TameFeed` (cliente -> servidor) y `TameResult` (servidor -> domador);
    `TameDespawn` se quitó. El estado de la criatura viaja en `SendExtraAI`.
  - Lo viejo: la lista de 6 bestias no se carga (aviso único); los 6 bastones son recuerdos.
  - Con el sí del dueño ("si haz el 2 y el 3"): la regla de LLEVAR su comida se queda, y se
    BORRARON las 6 bestias viejas (`WolfMinion`, `BoarMinion`, `RaptorMinion`, `BearMinion`,
    `SabertoothMinion`, `WyvernMinion`, con sus PNG), su base `BeastMinion.cs`, el registro viejo
    `Content/Taming/BeastTameRegistry.cs`, sus 6 nombres en `en-US.hjson` y su parte de
    `tools/gen_summons.ps1` (el dibujo de cuatro patas y sus tablas; las otras 18 fichas salen
    idénticas). Los 6 tótems ya no apuntan a ninguna invocación (`MinionType` fuera).
  - CHANGELOG de 0.10 (`description.txt`, `description_workshop.txt`, `changelog.txt`): entrada
    del domado; la línea de los efectos arreglados pasa de 17 a 12 (las cinco bestias ya no
    existen). Workshop: 7892 de 7900 caracteres.
- Verificacion: compila sin avisos; 194/194 pruebas; `.tmod` 0.10 armado con el juego cerrado.
  **Nada se ha jugado** (ni en un jugador ni en multijugador).
- Pendientes/riesgos: los cuadros de animación de algunas especies se ven en el juego; el
  multijugador nunca se probó. Siguiente: el paso 2 (el Establo).


## 2026-12-06 - Advanced Summoner, paso 7: la guía, TERMINADO (D-052)

- Objetivo: cerrar el Advanced Summoner como subclase terminada (la décima, la primera del
  Invocador): guía, lista de terminadas, textos para jugadores.
- Archivos principales: nuevas `docs/advanced-summoner-guide.md` y `docs/en/advanced-summoner-guide.md`;
  `Content/Progression/ReleaseState.cs`, `description.txt`, `description_workshop.txt`,
  `changelog.txt`, `README.md`, `tools/discord.ps1` (solo la lista de guías),
  `tests/ModMetadataSourceSmokeTest.ps1`, `.claude/skills/eternia-design/SKILL.md`.
- Cambios:
  - La guía, en español y en inglés, con las 14 secciones de las demás (la barra COMMAND, la
    Ascensión, los 3 niveles, los 19 nodos y ETERNAL HOST, armaduras, la familia del Host, los 7
    bastones y los látigos, el bucle, errores y jefe a jefe). Todas las cifras, del código tras el
    paso 6.
  - `ReleaseState.FinishedSubclasses` suma "Advanced Summoner": diez terminadas; el Eterno ya no
    avisa a quien va hacia él.
  - STATE OF THE MOD (TEN, READY e IN PROGRESS) y el CHANGELOG de la 0.10 en las dos descripciones y
    en `changelog.txt`. Para no pasar de 7900 caracteres en el Workshop (quedó en 7855), las
    versiones viejas pierden su "Full notes in the mod's in-game page." (una sola línea al final lo
    dice para todas) y las líneas del Energy Gunner y del Guardián (0.4) se acortan.
  - La guía entra en la lista de `#guides` del bot. **Nada publicado** (simulación hasta que el
    dueño diga que sí).
- Verificacion: compila; 194/194. **Sin jugar.**
- Pendientes/riesgos: publicar la guía en `#guides` (con la del Energy Gunner) cuando salga la 0.10;
  todo el Advanced Summoner sin jugar (P1 en `PENDIENTES_Y_RIESGOS.md`).

## 2026-12-06 - Advanced Summoner, paso 6: la simulación y el ajuste de la Ascensión (D-052)

- Objetivo: medir lo que vale la Q (la Ascensión) contra el mismo ejército sin pulsarla y dejarla a
  la par de las hermanas (+15-20 % al inicio de hardmode, cerca de +100 % tras el Moon Lord).
- Archivos principales: nuevo `tools/sim_advanced_ascension.ps1`; `Content/Progression/AscensionRules.cs`,
  `Content/Players/AdvancedSummonerPlayer.cs`, `Content/Passives/PassiveRegistry.cs` (3 textos),
  `Content/Systems/AwakeningCeremony.cs`; pruebas `AscensionRulesSmokeTest`,
  `AdvancedSummonerSourceSmokeTest`, `FusionBranchSourceSmokeTest`, `HostFamilySourceSmokeTest`;
  `docs/DECISIONES.md` (D-052), `.claude/skills/eternia-balance/SKILL.md`.
- Cambios:
  - El fallo medido: con el equipo y la marca la barra se llenaba en 1-2 s y la Ascensión estaba
    activa el 41-60 % de cada pelea; su +20 % sumado se diluía (+17 % real al final).
    +24/+56/+61/+56/+59 % del Muro a tras el Moon Lord.
  - Ahora: barra de 20 s (10 sobre el marcado); la Ascensión MULTIPLICA el daño de invocación
    (x1,2; x1,3 tras el Moon Lord); eco del 20 % (40 % tras el Moon Lord); descanso 15/12/10 s.
    Resultado: +17/+44/+52/+51/+98 %. Sin marcar: +9/+28/+32/+31/+62 %.
  - Deep Echo, Short Vigil y Exaltation dicen cuánto suman (+10 % del golpe, 3 s menos, un 10 %
    más) en lugar de una cifra absoluta. La ceremonia de los escalones dice el descanso nuevo.
  - La prueba de las reglas comprueba que la línea "now" de la simulación coincide con el código.
- Verificacion: compila; 194/194. **Sin jugar.**
- Pendientes/riesgos: tras los mecánicos queda en +44 % (hermanas +16-30 %) por los nodos del
  medio de la rama y tres piezas de Ascensión juntas: decisión del dueño en `PENDIENTES_Y_RIESGOS.md`.

## 2026-12-06 - Advanced Summoner, paso 5: siete bastones con embestida y firma (D-052)

- Objetivo: que los bastones de la legión peguen como la invocación vanilla de su etapa (0,85-1x
  por hueco) y que cada criatura se distinga por una firma, no por un número mayor; un 7.º bastón
  tras Plantera; el "ASCEND" del Fusion Whip. Propuesta P1-P5 aceptada por el dueño ("si continua").
- Archivos principales: `Content/Projectiles/Summoner/LegionMinion.cs` (reescrito) y sus seis
  criaturas; nuevos `PhantomLancerMinion.cs` y `Content/Items/Weapons/Summoner/PhantomReliquary.cs`
  (con sus `.png`, de `tools/gen_summons.ps1` y `tools/gen_items.ps1`); los seis bastones;
  `AdvancedSummonerPlayer.cs` (`CallAscend`); `en-US.hjson`; prueba nueva
  `SummonDpsSourceSmokeTest`; `AdvancedSummonerSourceSmokeTest` al día.
- Cambios:
  - El fallo medido: contacto cada 15 ticks con todo el daño = 2,3x-2,6x vanilla por hueco
    (3,7x-4,1x con la Sinergia de entonces, +6 % hasta +60 %).
  - La EMBESTIDA: cada criatura rodea a su enemigo y se lanza contra el punto donde va a estar,
    con su propio reloj (`AttackInterval`, escalonado por `identity`); solo daña durante la
    embestida (`CanDamage`). Sinergia: +5 % por cada otra criatura viva, hasta +30 %.
  - Daños: Wisp 8→5, Spirit 14→10, Construct 21→14, Fusion 32→26, Sentinel 42→28,
    Singularity 58→72; Phantom Reliquary 60. Todos entre 0,90x y 0,95x (tabla en
    `docs/advanced-summoner-ascension.md`, sección 9).
  - Firmas: SPARK (On Fire!), VANGUARD (primer golpe a un enemigo nuevo x2), BALLAST (el frío del
    mod), ARMORBREAKER (25 % de la defensa), DISCHARGE (Electrified, -8 de defensa), LANCE (carga
    larga desde más lejos, atraviesa una fila), VOID (50 % de la defensa y Shadowflame).
  - Recetas: Phantom Reliquary = Sentinel Beacon + Fusion Matrix + 10 Spectre Bar (Yunque de
    Mythril); Singularity Core = Phantom Reliquary + Sentinel Beacon + 12 barras lunares + 8
    fragmentos de Nebulosa.
  - Fusion Whip: suena y dice "ASCEND" una vez por barra llena con él en la mano; su texto vacío,
    escrito. Textos de los siete bastones con su firma.
- Verificacion: compila; 194/194 pruebas. `sprite_check`: el icono, limpio; el lancero, los mismos
  avisos que Arc Sentinel (estilo de las invocaciones del mod). **Sin jugar.**
- Pendientes/riesgos: el par del Singularity Core es provisional (1,2x Raven Staff); el Flinx, la
  Vampire Frog y la Spider de vanilla comparten un reloj de golpe por tipo, así que con el ejército
  completo contra un jefe la legión les saca ventaja (P2 en `PENDIENTES_Y_RIESGOS.md`).

## 2026-12-06 - Los 16 efectos de jugador puestos a enemigos, arreglados

- Objetivo: que cada efecto que un arma promete sobre un enemigo funcione (D-043); el dueño dijo
  que sí a arreglar los 16 que encontró `NpcDebuffSourceSmokeTest`.
- Archivos principales: `Frostpiercer.cs`, `VirtuosoPlayer.cs`; en `Content/Projectiles/Summoner`:
  `BearMinion`, `BoarMinion`, `ArcaneConstructMinion`, `ArcSentinelMinion`, `TeslaDrone`,
  `OmegaDrone`, `OmegaWhipProjectile`, `RaptorMinion`, `SabertoothMinion`, `WyvernMinion`,
  `BloodfangWhipProjectile`, `FeralWhipProjectile`, `SavageWhipProjectile`;
  `Content/NPCs/BleedGlobalNPC.cs` y `ETERNIA.cs` (la herida de bestia); pruebas
  `NpcDebuffSourceSmokeTest` (lista de pendientes vacía), `MultiplayerBleedSourceSmokeTest`
  (sección 3b) y `ArcherArsenalSourceSmokeTest` (la congelación del Frostpiercer).
- Cambios:
  - Frenados (Slow) → el frío del mod (`ElementalStatusGlobalNPC.Chill`); el Frostpiercer
    (Chilled, Frozen) → `Chill` y `Freeze`.
  - Electrified de vanilla → el `Electrified` del mod (-8 de defensa, el del Energy Gunner).
  - Bleeding de vanilla → **herida de bestia**: el sangrado del mod solo corría si su dueño era un
    Guerrero activo, así que se añadió `BeastWound` a `BleedGlobalNPC`: corre sea cual sea la
    clase del dueño, a un daño fijo (`BeastBleedDamage` = la herida del Guerrero sin afinidad, 6
    por segundo), viaja en el paquete `ApplyBleed` (un `bool` más; el servidor pone el daño él
    mismo) y nunca sustituye la herida abierta de un Guerrero. Cada bestia la abre solo desde el
    cliente de su dueño (`OpenBeastWound`), también en el segmento que lleva la vida de un gusano.
- Verificacion: compila sin errores; 193/193 pruebas. **Sin jugar**, ni en uno ni en dos jugadores.
- Pendientes/riesgos: P1 en `PENDIENTES_Y_RIESGOS.md`. Las bestias pegan más que antes (antes su
  sangrado no hacía nada): el balance del Beast Tamer no se ha medido contra vanilla.

## 2026-12-06 - Glacial Shield: su frenado no hacía nada; prueba de efectos en enemigos

- Objetivo: que el Glacial Shield frene de verdad (D-043) y que una prueba vigile el fallo en
  todo el mod.
- Archivos principales: `Content/Items/Weapons/Guardian/GlacialShield.cs`, prueba nueva
  `tests/NpcDebuffSourceSmokeTest.ps1`, `tools/xnbdump` (`IlStats.cs` nuevo; `Program.cs` con
  `--itemstats`, `--projstats` e `--il`), CHANGELOG de `description.txt`,
  `description_workshop.txt` y `changelog.txt`.
- Cambios:
  - El aura del Glacial Shield ponía `BuffID.Slow`, un efecto de JUGADOR: un enemigo no tiene
    frenado propio, así que solo salía el icono. Ahora usa el frío del Elementalist
    (`ElementalStatusGlobalNPC.Chill`: 40 % menos de movimiento, 15 % a los jefes, 2 s).
  - Del `tModLoader.dll` (1.4.4.9) salen los 28 efectos de vanilla a los que reacciona un enemigo
    (`NPC.UpdateNPC_BuffSetFlags`). La prueba nueva busca cada efecto de vanilla que el mod pone
    a un enemigo y falla si no está en esa lista. Quedan 16 casos (Archer, Virtuoso, Beast Tamer,
    Tech Summoner y dos del Advanced Summoner) en su lista de pendientes, a la espera del dueño.
  - El lector de números de vanilla, rehecho (se había perdido): `--itemstats` y `--projstats`
    dan lo que escribe el `SetDefaults` de vanilla; `--il` muestra el código de un método.
- Verificacion: compila sin errores; 193/193 pruebas. La prueba nueva falla si se vuelve a poner
  `BuffID.Slow` en el escudo (comprobado). **Sin jugar.**
- Pendientes/riesgos: los 16 casos (P1 en `PENDIENTES_Y_RIESGOS.md`).

## 2026-12-06 - Advanced Summoner, paso 4: la familia del Host, seis accesorios (D-052)

- Objetivo: los accesorios del Advanced Summoner como una sola familia (sección 5 del diseño):
  Commander's Sigil -> Legion Standard + Herald's Horn -> Warlord's Banner -> Covenant of the Host.
- Archivos principales: `Content/Items/HostFamily.cs` (nuevo), `CommandersSigil.cs`,
  `LegionStandard.cs`, `OverclockGovernor.cs` (Herald's Horn), `EternalCrown.cs`,
  `WarlordsBanner.cs` y `HostCovenant.cs` (nuevos), `AdvancedSummonerPlayer.cs` (ganchos
  `AccRestCutTicks` y `AccAscensionDamage`), `AscensionRules.cs` (`BannerRestCutTicks`,
  `MinRestTicks`, `RestFor(shortVigil, cut)`), `tools/gen_items.ps1` (formas `horn`, `warbanner`,
  `hostseal`), `en-US.hjson` (6 textos); prueba nueva `HostFamilySourceSmokeTest.ps1`.
- Cambios:
  - Cada pieza combinada da lo de sus partes en un hueco (el Sigil una vez), añade lo suyo y no
    se pone junto a lo que absorbió, en los dos sentidos.
  - **Legion Standard:** lo del Sigil, +1 hueco y el eco +10 % (antes la barra +40 %); su receta
    cambia el Summoner Emblem por 8 Almas de Noche.
  - **Herald's Horn** (el Overclock Governor con otro nombre; misma clase): lo del Sigil, +1 hueco
    y la Ascensión +1 s (antes +1 s y +8 % de látigo).
  - **Warlord's Banner** (nuevo, tras Plantera): los dos en un hueco, y la Q descansa 2 s menos
    (nunca menos de 3 s).
  - **Covenant of the Host** (nuevo, tras el Señor de la Luna): el Banner y la Eternal Crown en un
    hueco, y la Ascensión pega un 10 % más. La Crown dice ya lo que da a cada subclase.
- Verificacion: compila sin errores; 192/192 pruebas (una nueva; cuatro al día). `sprite_check`:
  solo "contorno claro" (los rayos del sello brillan; la tela del estandarte, 74 %). **Sin jugar.**
- Pendientes/riesgos: P1 de los accesorios sin jugar; con todo puesto la barra se llena un 69 %
  más rápido y la Q descansa menos: el paso 6 (la simulación) dirá si la Ascensión dura demasiado.

## 2026-12-06 - Advanced Summoner, paso 3: las armaduras Herald, Legion Regalia y Ascendant (D-052)

- Objetivo: la escalera de armaduras del Advanced Summoner (sección 4 del diseño): una por cada
  parte de su mecánica, la barra, la Ascensión y el ejército.
- Archivos principales: `HeraldSet.cs` y `AscendantSet.cs` (nuevos), `LegionRegaliaSet.cs`,
  `AdvancedSummonerPlayer.cs` (ganchos `AccMarkedBonus` y `AccAscensionArmorPen`),
  `tools/gen_armor.ps1` (2 filas y 2 cascos nuevos, `heraldcap` y `sunburst`), 12 PNG en
  `Content/Items/Armor` y 6 en `docs/armor-reference`, `en-US.hjson` (6 piezas).
- Cambios:
  - **Herald** (inicio de hardmode; adamantita/titanio, seda, Almas de Luz; 6/9/7 de defensa):
    piezas +2 huecos, +14 % de daño de invocación, +6 % de látigo; bono: la barra un 25 % más
    rápida y el enemigo marcado la llena una vez más (x3; x3,5 con Herald's Mark).
  - **Legion Regalia** (rehecho): las piezas igual; el bono ahora es la Ascensión 1 s más y el eco
    un 10 % más. Antes daba +2 huecos a cualquier Invocador y la barra +50 %.
  - **Ascendant** (tras Golem; Caparazón de escarabajo, Nullsteel, Almas de Vista; 11/15/11):
    piezas +2 huecos y +34 % de daño; bono: +2 huecos y 10 de defensa ignorada en la Ascensión.
  - Los tres bonos de set solo funcionan siendo Advanced Summoner.
- Verificacion: compila sin errores; 191/191 pruebas (cuatro al día: armaduras, escaleras,
  calidad de sprites a 44 sets y la del Advanced Summoner). `sprite_check`: solo avisos conocidos.
  **Sin jugar.**
- Pendientes/riesgos: P1 de las armaduras sin jugar; quedan los textos viejos de los accesorios
  (paso 4).

## 2026-12-06 - Advanced Summoner, paso 2: la rama Fusion, 19 nodos y ETERNAL HOST (D-052)

- Objetivo: la rama del Advanced Summoner escrita hasta el keystone, con la lista que aprobó el
  dueño ("si a todo"): `docs/advanced-summoner-ascension.md`, sección 3.
- Archivos principales: `PassiveRegistry.cs` (19 nodos, keystone, retirados),
  `EterniaStatsPlayer.cs` (lo de cualquier Invocador), `AdvancedSummonerPlayer.cs` (ApplyBranch,
  ETERNAL HOST, eco a 3, Judgment), `AscensionEcho.cs` (banderas y muertes), `AscensionRules.cs`,
  `KeystonePlayer.cs`, `AdvancedSummonerUI.cs`; prueba nueva `FusionBranchSourceSmokeTest.ps1`.
- Cambios:
  - **Los 19 nodos:** cada uno da a cualquier Invocador daño de invocación, velocidad o alcance de
    látigo, un hueco de centinela, vida, defensa, penetración o empuje (nada de crítico), y al
    Advanced Summoner un giro de la barra o de la Ascensión. Sus 4 huecos (nodos 3, 8, 13 y 18)
    son solo suyos: antes, dos nodos daban un hueco a cualquier Invocador.
  - **ETERNAL HOST** (8 puntos): cada enemigo que las invocaciones o sus ecos matan en la
    Ascensión la alarga 0,5 s (hasta +3 s); el descanso sigue entero después; al acabar, la barra
    queda al 25 %. Sustituye a Living Swarm (+2 huecos, -15 % de daño).
  - **Retirados con reembolso:** Fusion Mind, Perfect Fusion, Ultimate Fusion, Synchronized
    Assault, Transcendent Fusion, Hive Mind, Overdrive, Singularity, Living Swarm y los nodos de
    relleno "Fusion …".
  - La barra muestra el multiplicador real del marcado, "GLORY" y el 25 % durante el descanso.
- Verificacion: compila sin errores; 191/191 pruebas (una nueva; cuatro al día). **Sin jugar.**
- Pendientes/riesgos: P1 de la rama sin jugar; se vio que "Alpha Beast" (rama Beast) promete
  +10 % de empuje y da +100 % (P3, para cuando se rehaga el Beast Tamer).

## 2026-12-06 - Advanced Summoner, paso 1: la Ascensión (D-052)

- Objetivo: el Advanced Summoner como "la version mejorada de la clase invocador" (el dueño):
  más huecos y una Q que mejora sus invocaciones. Diseño en `docs/advanced-summoner-ascension.md`
  (D-052); este es el paso 1 de 7, la mecánica.
- Archivos principales:
  - Nuevos: `Content/Progression/AscensionRules.cs`, `Content/Projectiles/Summoner/AscensionEcho.cs`
    (+ PNG desde `tools/gen_bolts.ps1`), `Content/Globals/AscensionGlobalProjectile.cs`,
    `tests/AscensionRulesSmokeTest.ps1`, `docs/advanced-summoner-ascension.md`.
  - Reescritos: `Content/Players/AdvancedSummonerPlayer.cs`, `Content/UI/AdvancedSummonerUI.cs`.
  - Tocados: `ETERNIA.cs` (mensaje `Ascension`), `SubclassEffectsPlayer.cs` (+1 hueco),
    `MechanicTierPlayer.cs`, `AwakeningCeremony.cs`, `SoulUI.cs`, el set Legion Regalia y cinco
    accesorios (los ganchos nuevos), `en-US.hjson` (solo el nombre del eco).
- Cambios:
  - **Command** se llena mientras las invocaciones golpean: 10 s con todos los huecos llenos, en
    proporción con menos, x2 sobre el enemigo marcado; nunca con el látigo; baja en 20 s tras 3 s
    sin golpes; no sube durante el descanso.
  - **La Ascensión** (Q con la barra llena): 6 s; las invocaciones brillan (todas, también las de
    vanilla) y las del mod crecen un 25 %; +20 % de daño de invocación; cada golpe lanza un **eco**
    del 30 % al enemigo más cercano (o al mismo si está solo), uno por invocación cada 10 ticks.
    Luego la Q descansa 10 s.
  - **Escalones:** Plantera, 7 s y el eco salta a 2 enemigos; Moon Lord, 8 s y al acabar cada
    invocación (máximo 12) suelta una ráfaga con su daño completo.
  - +1 hueco al ascender (antes +2). Se quitaron el Overclock y el bono Legión.
  - Multijugador: el inicio viaja a los demás (el servidor lo reenvía) para que vean el brillo; los
    golpes y los ecos los decide el dueño.
- Verificacion: compila sin errores; 190/190 pruebas (una nueva; cuatro al día). Revisor de
  sprites: el eco solo avisa de tamaño porque mide la hoja de 4 fotogramas entera. **Sin jugar.**
- Pendientes/riesgos: los textos de la rama, las armaduras y los accesorios siguen viejos hasta
  los pasos 2 a 4; ver `PENDIENTES_Y_RIESGOS.md` (P1 de la Ascensión sin jugar).

## 2026-12-05 - Energy Gunner, pasos 4 a 7: accesorios, firmas, simulación y TERMINADO

- Objetivo: terminar el Energy Gunner ("haz todo el energy gynner"): los pasos 4 a 7 del diseño
  (`docs/energy-gunner-discharge.md`, secciones 6 a 8 y la lista de pasos).
- Archivos principales:
  - Paso 4: `Content/Items/ReactorFamily.cs`, `ArcCondenser.cs` y `ReactorCovenant.cs` (nuevos,
    con sus PNG); `CoolantRig`, `HeatSinkArray`, `RefractoryPlating`, `EternalSight`,
    `HuntCovenant`, `DuelCovenant` y `MechanicTonicPlayer` (el tónico); `tools/gen_items.ps1`.
  - Paso 5: `EnergySignatureRules.cs`, `EnergyBoltSignatures.cs`, `EnergySignatureGlobalNPC.cs`,
    los buffs `Electrified` e `IonCharge` y el proyectil `SingularityWell` (nuevos, con sus PNG);
    `IEnergyWeapon`, `EnergyWeapon`, las 21 armas, la Energy Sidearm y los 4 disparos de energía;
    `tools/gen_bolts.ps1` y `gen_buffs.ps1`.
  - Paso 6: `tools/sim_energy_discharge.ps1` (nuevo), `EnergyDischargeRules.cs`,
    `EnergyShooterPlayer.cs`, el calor de las 22 armas, `PassiveRegistry.cs` (Long Exposure) y
    `AwakeningCeremony.cs` (el anuncio del Moon Lord).
  - Paso 7: `docs/energy-gunner-guide.md` y `docs/en/energy-gunner-guide.md` (nuevas),
    `ReleaseState.cs`, `README.md`, las dos descripciones, `changelog.txt`, `tools/discord.ps1`.
  - Textos: `en-US.hjson` (solo nuestras líneas; tModLoader añade otras que no van al commit).
- Cambios:
  - **Accesorios:** la familia del reactor se funde (Coolant Rig → Heat Sink Array y Refractory
    Plating → Arc Condenser → Reactor Covenant con el Eternal Sight). Nada cancela ya un
    sobrecalentamiento: la Plating y el tónico Coolant Draught dividen su quemadura a la mitad.
  - **Firmas:** cada una de las 21 armas hace algo suyo (tabla en la guía, sección 10); la Energy
    Sidearm es un arma de energía que suena "READY". Daños a la ventana 0,92x-1x de vanilla (lista
    vieja → nueva en el diseño, paso 5).
  - **Simulación (D-051, ajuste del paso 6):** tal como estaba, descargar bien rendía menos que el
    arma sola. Ahora: las armas siguen disparando durante el rayo, todas se llenan en 5 s, el calor
    espera medio segundo antes de enfriarse, un rayo más largo golpea más veces y la Descarga paga
    el 20 %. Resultado: de +14-22 % en el Muro a +77-121 % tras el Moon Lord (Gunslinger y Archer,
    en el mismo rango). No descargar nunca cuesta cerca de la mitad del daño antes del Moon Lord.
  - **Terminado:** guía en los dos idiomas, `ReleaseState` (9 subclases terminadas), STATE OF THE
    MOD y CHANGELOG 0.10 en los tres textos; la línea vieja del Hyper Beam (70 → 60) se fundió en
    la del Energy Gunner (70 → 34).
- Verificacion: compila; 189/189 pruebas (nuevas `ReactorFamilySourceSmokeTest` y
  `EnergySignaturesSourceSmokeTest`; al día otras nueve). Ensayo de Discord `guides` sin `-Yes`: la
  guía nueva saldría como un post de 19 mensajes; no se publicó nada. **No se ha jugado.**
- Pendientes/riesgos: `PENDIENTES_Y_RIESGOS.md` (los P1 de la Descarga, los accesorios, las
  firmas y el ajuste del paso 6, que espera el visto bueno del dueño).

## 2026-12-05 - Energy Gunner, paso 3: la escalera de armaduras

- Objetivo: el paso 3 del diseño (`docs/energy-gunner-discharge.md`, sección 5).
- Archivos principales: `Content/Items/Armor/CoilwrightSet.cs` y `FusionExoSet.cs` (nuevos) con
  sus 12 PNG, `ReactorSuitSet.cs`, `tools/gen_armor.ps1` (cascos `goggles` y `fusionhelm`, peto
  `coilrig`; 42 sets), `EnergyShooterPlayer.cs`, `EnergyDischargeRules.cs`, `en-US.hjson` (los
  textos de las 6 piezas y el de las grebas del Reactor), `docs/CONTENIDO.md`, `docs/armor-reference`.
- Cambios:
  - **Coilwright** (inicio de hardmode, el ciclo): la Descarga lista con 10 % menos de calor, y lo
    guardado se enfría la mitad de rápido al enfriarse el calor.
  - **Reactor Suit** (tras los mecánicos, la Descarga): disparos un 15 % más fríos y la Descarga
    paga un 20 % más (antes: 25 % más fríos y ventilar un 60 % más rápido, para "vivir en la zona
    crítica"). Ahora el bono va solo para el Energy Gunner. Baja de Yellow a Lime (peto 16 → 15,
    grebas +10 % → +6 % de velocidad), como sus pares.
  - **Fusion Exo** (tras Golem, la línea roja): empieza 10 % más abajo y la Sobrecarga multiplica
    0,25 más.
  - Ganchos nuevos `AccReadyDrop`, `AccStoreKeep`, `AccRedLineDrop`, `AccOverloadBonus`; los
    umbrales del jugador (`ReadyPercent`, `RedLine`) se calculan con los pisos de las reglas
    (`ReadyFor`, `RedLineFor`: nunca por debajo del 10 % ni de la zona crítica).
- Verificacion: compila; 187/187 pruebas (al día `ArmorSourceSmokeTest`,
  `SubclassArmorSourceSmokeTest` con la escalera del Energy Gunner, `ArmorSpriteQualitySourceSmokeTest`
  con 126 iconos, `EnergyGunnerTemperatureSourceSmokeTest` con la escalera carta por carta,
  `EnergyDischargeRulesSmokeTest` con los pisos). `tools/sprite_check.ps1`: los 6 iconos sin avisos
  contra Adamantita y Shroomite. No se ha jugado.
- Pendientes/riesgos: `PENDIENTES_Y_RIESGOS.md` (las armaduras sin jugar; los Plasma Cores del
  Reactor Suit, difíciles antes de los marcianos).

## 2026-12-05 - Energy Gunner, paso 2: la rama Energy (19 nodos + MELTDOWN)

- Objetivo: el paso 2 del diseño (`docs/energy-gunner-discharge.md`, sección 4).
- Archivos principales: `Content/Passives/PassiveRegistry.cs`, `Content/Players/EterniaStatsPlayer.cs`,
  `Content/Players/EnergyShooterPlayer.cs` (`ApplyBranch`), `Content/Progression/EnergyDischargeRules.cs`
  (cifras de la rama, `ReleaseFor`, `BurnFor`, `Total` con la Sobrecarga ya decidida),
  `Content/Projectiles/Ranger/EnergyDischarge.cs` (banderas), `Content/Globals/EnergyGunnerGlobalProjectile.cs`,
  `Content/UI/EnergyHeatUI.cs`, `Content/Players/KeystonePlayer.cs` (solo un comentario).
- Cambios:
  - La rama Energy son 19 nodos escritos hasta la keystone, cada uno con un bono para cualquier
    Ranger y un cambio de la Descarga para el Energy Gunner; la keystone es **MELTDOWN** (al 100 %
    el arma no se bloquea: sale sola una Descarga gratis que siempre es Sobrecarga; sigue quemando).
  - Se retiran con reembolso Energy Core, Plasma Reactor, Ion Surge, Fusion Cannon, Overload,
    Particle Beam, Reactor Core y Overcharged Core (`RetiredPassives`); Overcharge, que comparte
    nombre con un nodo de Infinity, se quita solo si no tienes Long Burn (`RewrittenKeystones`).
  - El nodo 16 del diseño (Residual Charge) se llama **Lingering Charge**: el otro nombre ya era
    de Infinity.
  - `EnergyGunnerGlobalProjectile` deja los "Plasma Conductors" viejos (atravesar y quemar en la
    zona crítica) y agranda un cuarto los disparos de Lingering Charge.
  - La barra pone sus marcas justo en el porcentaje del jugador (25 % con Capacitor, 85 % con Red Zone).
- Verificacion: compila; 187/187 pruebas (nueva `EnergyBranchSourceSmokeTest`, que compara carta y
  código nodo por nodo; al día `EnergyDischargeRulesSmokeTest`, `EnergyGunnerTemperatureSourceSmokeTest`,
  `PassiveRuntimeEffectsSourceSmokeTest`, `PassiveTreeDepthSourceSmokeTest`). No se ha jugado.
- Pendientes/riesgos: `PENDIENTES_Y_RIESGOS.md` (la rama sin jugar, Pressure Valve en
  multijugador, Overcharge con Long Burn).

## 2026-12-05 - Energy Gunner, paso 1: la Descarga (D-051)

- Objetivo: el primer paso del Energy Gunner que el dueño diseñó en cuatro rondas de `/grill-me`
  (`docs/energy-gunner-discharge.md`): el calor deja de ser un termostato y se GASTA.
- Archivos principales: `Content/Progression/EnergyDischargeRules.cs` (nuevo, sin Terraria),
  `Content/Projectiles/Ranger/EnergyDischarge.cs` (nuevo, el rayo) y su PNG (`tools/gen_bolts.ps1`),
  `Content/Players/EnergyShooterPlayer.cs`, `Content/UI/EnergyHeatUI.cs`, `IEnergyWeapon.cs`
  (+`BoltsPerShot`), `EnergyWeapon.cs`, `MechanicTierPlayer.cs`, `AwakeningCeremony.cs`,
  `SoulUI.cs`, el tooltip del Laser Rifle y el nombre del rayo en `en-US.hjson`.
- Cambios:
  - Cada disparo de un arma de energía guarda su daño (`Player.GetWeaponDamage` x proyectiles) en
    el calor; al enfriarse, lo guardado baja en la misma proporción.
  - La Q (desde el 30 %) suelta un rayo de 50 casillas que dura 1 s (1,5 s tras el Moon Lord) y
    paga el 30 % de lo guardado en 6 golpes; el calor queda en 0. Sin crítico, para que la cifra
    de la barra sea exacta. Mientras dura, las armas no disparan.
  - Mantener el calor ya no da daño ni crítico: solo cadencia (+5 % desde 40 %, +10 % desde 70 %).
  - Escalones: Plantera abre la línea roja (al 90 %+ la Descarga es una Sobrecarga, x1,5, y su
    línea arde 3 s) y libera el arma al 60 %; el Moon Lord: el rayo sigue al cursor y el
    sobrecalentamiento ventila al 40 % sin bloquear. `MechanicTierPlayer` ya no enfría más rápido
    ni calienta menos: la Descarga paga +10 % / +20 %.
  - La barra marca el 30 % y la línea roja (90 %) y dice cuánto pagará la próxima Descarga.
  - El cuerpo: vapor, chispas, chispas rojas y luz en la línea roja; solo en el cliente del dueño.
  - Los 8 nodos viejos siguen haciendo lo suyo hasta el paso 2.
- Verificacion: compila; 186/186 pruebas (nueva `EnergyDischargeRulesSmokeTest`, reescrita
  `EnergyGunnerTemperatureSourceSmokeTest`). No se ha jugado.
- Pendientes/riesgos: `PENDIENTES_Y_RIESGOS.md` (la Descarga sin jugar, los textos del calor viejo
  en armadura, accesorios, tónico y armas, el cuerpo invisible para otros jugadores).

## 2026-12-05 - Arreglos pequeños tras la 0.9; se abre la 0.10

- Objetivo: el punto 3 de "qué sigue" ("si haz los arreglos del punto 3"): cuatro pendientes que
  no necesitaban decisiones del dueño.
- Cambios:
  - **Yoyo Master:** su nodo "Weakpoint Detection" pasa a llamarse **Taut String** ("weak point"
    es del Gunslinger). `PassiveRegistry.RenamedPassives` + `ApplyRenames`, que
    `EterniaStatsPlayer.LoadData` llama antes de `DropRetired`: la partida conserva el nodo con
    el nombre nuevo. Primera vez que se renombra un nodo (antes solo se retiraban, con reembolso).
  - **Prueba de DPS de las 21 armas de energía:** `tests/EnergyDpsSourceSmokeTest.ps1`, tope D-025
    (1,7x la vanilla de su etapa; la etapa la da la receta). Los números de vanilla son los de
    `GunDpsSourceSmokeTest` (Uzi, Megashark, Venus Magnum, S.D.M.G., con su bala). **Hyper Beam
    70 → 60** (era 1,89x el Megashark; ahora 1,62x).
  - **Training Pistol redibujada** en `gen_items.ps1` con la familia del Gunslinger (revólver de
    servicio, 20x12 de lienzo, 18x11 dibujado como la Flintlock; acero pavonado, latón, nogal).
    Se nombraron dos fallos antes de retocar (D-030): la culata en `g` salía negra y la mira de
    latón se la comía el contorno.
  - **Ocho armas de promoción mostraban una textura prestada** aunque tenían PNG propio (desde
    julio): la Training Pistol, el Longbow, la Resonant Crossbow y la Energy Sidearm mostraban el
    Alma del Ranger; la Impact Mace, el Training Shield; la Rage Cleaver y la Practice Yoyo, el
    Training Gauntlet; el Arcane Focus, el Elemental Apprentice Staff. Ahora `TexturePath` apunta
    a su propio PNG y `ResourceTexturePathsSourceSmokeTest` lo exige.
  - `WeakPointBurst`: no se tocó. Es invisible; la textura prestada no se ve.
- Verificación: compila; 185 pruebas pasan; `sprite_check` de la Training Pistol sin avisos.
  `CONTENIDO.md` regenerado (solo cambia el daño del Hyper Beam). Nada probado dentro del juego.
- Versión: el dueño dijo "si a todo" (commit + abrir la 0.10). `build.txt` 0.10; CHANGELOG 0.10
  en las dos descripciones (la 0.9 del Workshop quedó en dos líneas: 7306 de 7900) y
  `changelog.txt` con las notas de la 0.10 (las de la 0.9 siguen en git y en Steam).

## 2026-12-05 - 0.9 PUBLICADA y anunciada

- El dueño pidió subirla y anunciarla ("haz el 1 para subir la nueva actualizacion y tambien
  anunciala discord"), sin la lista de prueba completa.
- Preparación:
  - commit `4d02c49` (los proyectiles y el Eterno);
  - la 0.9 fechada el 2026-12-05 en las dos descripciones ("the Eternal and its shop");
  - la línea de estado de la guía del Gunslinger: "salió en la 0.9" / "out in 0.9";
  - `tools/gen_poster.ps1` nuevo: el póster de #mod-news de una subclase terminada (el de la
    0.8 vivía en una carpeta temporal y se perdió). El del Gunslinger está en
    `docs/discord-posts/2026-12-05-gunslinger-finished.png`.
- Subida por el dueño a las 13:53. Verificado:
  - la copia del Workshop (`2026.10\ETERNIA.tmod`: ETERNIA 0.9, tModLoader 2026.10.3.1, 801
    archivos, 950 910 bytes) tiene el mismo SHA-256 que el build local que tModLoader hizo al
    publicar (`BF0488DF…041483`);
  - las notas de Steam dicen "Actualización: 5 DIC" con las de la 0.9;
  - el `client.log`: la 0.9 cargó sin errores (el único ERROR es "el elemento ya está
    instalado", normal).
- La **descripción de la página del Workshop es la de septiembre** (habla del Gunner y su
  Momentum y no trae la invitación al Discord): tModLoader no la cambia al actualizar. Hay que
  pegar `description_workshop.txt` a mano en Steam; queda en `PENDIENTES_Y_RIESGOS.md`.
- Discord, con el sí del dueño ("ya lo subi ahora publicalo en el discord"):
  - #guides: 8 guías editadas en su sitio (la de progresión, 9 de 11 mensajes) y la del
    Gunslinger nueva (21 mensajes);
  - el anuncio de la 0.9 (mensaje 1578862355922559108, con @Release Pings);
  - #mod-news, el Gunslinger con su póster (1578862362994155590);
  - la respuesta en el hilo "Level caps" de goober (1578862383672201454), etiquetado Added.
## 2026-12-05 - El Eterno, un ser sin forma (D-050)

- Objetivo: el dueño pidió "mejora la apariencia del eternalNPC". Se midió primero contra el
  Mago (NPC_108), el Recaudador (NPC_441), el Guía, el Sectario Lunático, el Espectro (NPC_82)
  y el Fantasma (NPC_316), decodificados a `%TEMP%` (nada de Re-Logic entra al repo).
- Primer intento, RECHAZADO: un hombre con túnica (capucha con borde dorado, capelina y capa de
  cuero, cinturón, botas, guante y farol de latón; 46 colores). El dueño: "el eternal tiene que
  ser un ser que no tiene forma y tiene que generar misterio con la misma paleta de colores".
  No llegó a ningún commit; la regla quedó en D-050 y en la cabecera del script.
- Fallos del dibujo viejo que se corrigieron sin darle cuerpo (D-030): un cono de un solo tono
  pegado a su contorno; un "brazo" de 1 píxel que parecía cuerda; una franja marrón en el cuello
  que parecía cinturón; el farol de 3x4 a la altura de la rodilla.
- Cambios (`tools/gen_eternal.ps1`, reescrito sobre `sprite-kit.ps1`; solo los 14 colores de
  siempre, elegidos por regla en `Shade`, y `Finish` solo escala a 2x):
  - capucha honda cuya ala cubre un vacío con dos luces quietas;
  - sin cuello ni hombros: la capucha cae en humo que se va hacia atrás y acaba en UNA cola
    (cuatro jirones lado a lado parecían piernas) y dos hilos; las puntas se deshacen en motas
    y nada llega al suelo: flota;
  - al caminar los bordes ondulan, la cola da latigazos y suben motas de alma que se apagan;
  - sin brazo: un zarcillo de sombra sostiene el farol por su correa de cuero (en la carga
    del lanzamiento sale de la espalda);
  - oscuro por dentro; solo se ilumina la copa de la capucha, el borde del vacío y lo que
    alcanza la luz del farol (más claro cuanto más cerca);
  - farol de 5x6: correa de cuero, jaula oscura, el alma blanca en el centro.
  - Mismas 25 poses y mismo formato (40x1400, mira a la izquierda). El icono (28x28) es la
    capucha con el vacío y las dos luces.
- Medidas (`sprite_check`): contraste de la hoja 0,73 (Mago 0,69); 13 colores, todos de la
  paleta; 44 "sueltos", que son las motas y las chispas de humo (partículas, a propósito).
  Icono: contraste 0,38, igual que el viejo. Huellas SHA1: solo cambiaron `EternalNPC.png` y
  `EternalNPC_Head.png`.
- Verificación: 184/184 pruebas. NO visto en el juego.
- Pendiente: en el juego, que flotar se vea bien, que el gorro de fiesta (`HatOffsetY` 4) caiga
  sobre la capucha, que sentado encaje en la silla y que de noche se distinga.
## 2026-12-05 - Los proyectiles animados: ProjectileFx, frames y estelas

- Objetivo: el dueño pidió "mejorar todos los proyectiles del juego y darles mejor animacion".
  Solo visual y local (skill `eternia-vfx`): nada se sincroniza, nada decide. El arte, desde
  `tools/` (skill `eternia-sprites`), medido con `sprite_check.ps1` y con huellas SHA1 en cada
  paso: solo cambiaron los PNG buscados.
- Ayudante nuevo `Content/Projectiles/ProjectileFx.cs`:
  - `KeepTrail(type, n)`: guarda las últimas n posiciones y giros (`TrailingMode` 2: posición,
    giro y dirección, comprobado en `tModLoader.xml`).
  - `Animate(projectile, ticks)`: avanza los frames en `AI` (en todos los clientes, como vanilla).
    Con `extraUpdates = 1` la IA corre dos veces por tick: 6 = unos 3 ticks por frame.
  - `Draw(projectile, color, trail, trailColor, grow, headFirst)`: copias que se desvanecen y
    encogen a lo largo del camino, y encima el frame actual. `grow` escala solo el dibujo (sin
    pisar el `scale` que ponen el Elementalista, el Arquero o el Artillero). `headFirst` deja la
    caja de golpe sobre la cabeza de los dardos (como los ponía el dibujo de vanilla); centrados,
    la punta pasaba hasta 11 px la caja y se metía en las paredes.
- `tools/gen_bolts.ps1` acepta `frames=N`: el bloque `draw` recibe el frame y `Stack` los apila.
  `gen_summons.ps1` hace lo mismo para el láser de los drones.
- Animados con 4 frames (20): las 4 bolas del aprendiz (fuego, hielo, rayo, maldita), las 4 de
  energía del Ranger, Constellation Arrow, Star Shard, Spectral Dragon, el dron y el plasma de
  Prototype-01 (el dron late más rápido mientras se prepara), Drone Laser, Bone Spike (sale del
  suelo, se queda y se desmorona: el frame va por edad, no en bucle), Thorn Seed (las espinas
  respiran; brota creciendo y se marchita), Ember Patch (parpadea y se apaga), Curse Orb (late),
  Overload Drop (tiembla como agua; estela solo en picada) y Overload Drop Bolt. Casi todos con
  estela y un estallido de `ParticleBursts` al morir.
- Sin dibujo nuevo: Mana Singularity se hincha y se aclara mientras carga (aviso del estallido,
  sin parpadeo rápido: regla de fotosensibilidad); Soul Slash y Prototype Energy Slash dejan
  estela y se dibujan centrados en su caja de golpe.
- Thorn Seed: contraste 0,28 → 0,77. `Finish` pinta el contorno DENTRO de la figura, así que sus
  espinas de 1 píxel eran todo contorno; ahora 11x11, espinas anchas en la base y puntas claras
  sin contorno (`noRim`). Su brote de hojas no salía nunca (esperaba `timeLeft > 142` en una
  semilla de 110 ticks): arreglado con constantes.
- No tocados: el yoyo (lo gira la IA de vanilla), los minions y látigos (ya animados), los tajos
  con dibujo propio, y las tres familias con un dibujo por arma (`ManaBolt`, `CurseBolt`,
  `ElementalArsenalBolt`: 46 dibujos que ya giran, tiemblan y dejan estela por código).
- Pruebas: `ProjectileSpriteSourceSmokeTest` mide cada frame (alto divisible, 4-48 px, ninguno
  vacío, 2x2), exige `Animate` o `Projectile.frame` si hay frames, `headFirst: true` en los
  dardos dibujados con `ProjectileFx`, y ahora incluye los 4 nuevos (permite el `Texture` que
  nombra su propio PNG). Comprobado que falla al quitar `Animate` o `headFirst`.
- Verificación: compila sin avisos; 184/184 pruebas. NO visto en el juego.
- Pendientes/riesgos: ver en el juego la alineación de dardos y tajos, y el ritmo de cada
  animación; las 3 familias por arma, si el dueño las quiere con frames.

## 2026-12-05 - Los 18 látigos redibujados y la pasada de sprites y animaciones

- Objetivo: el dueño pidió "mejora todos los sprites y las animaciones con tus nuevas skills"
  (y luego "continua"). Todo regenerado desde `tools/`, medido antes y después con
  `tools/sprite_check.ps1` contra su par de vanilla, y comprobado con huellas SHA1 que solo
  cambiaron los PNG buscados.
- Látigos (`tools/sprite-kit.ps1`: `WhipCoilPath` y `PathMarks`, nuevos):
  - Los 15 iconos de `gen_items` (`Shp-WhipCoil`) y los 3 de promoción (`gen_whips`) tienen la
    silueta de vanilla: mango, virola y un cordón en S, en vez de la "lupa" que compartían.
    Cada familia con su marca: espinas (Thorn, Revenite), placas de acero (Circuit, Fusion,
    Legion, Omega, Tech), colmillo de hueso (Beast, Feral, Savage, Alpha, Bloodfang), llama
    (Molten), muescas (los demás). La virola va después del cordón para que Beastcaller y
    Alpha's Lash no salgan iguales.
  - Hojas animadas (`gen_whips`): cuero trenzado y más claro (contraste 0,24 → 0,44; vanilla
    `Projectile_841` 0,55), cuerda de entrenamiento con hebras (0,36 → 0,55), punta tecnológica
    sin chispas sueltas. El orden de los cuadros no cambió.
- Iconos (`gen_items`): varitas (Apprentice, Starlit) con la gema pegada a la vara, tótems con
  bandas, Damaged Circuit con pistas visibles, estandartes de Construct Core, Fusion Matrix,
  Sentinel Beacon y Singularity Core con su barra, la chispa de Gale Scepter, Hurricane Staff,
  Phoenix Staff y Storm Orb unida a la pieza, destellos de Soul Ascension dentro.
- Los dos que seguían apagados (`gen_items`):
  - Cetros: un brillo blanco en la gema (menos el de los elementos, que ya lleva su corazón
    blanco). Revenite Scepter 0,31 → 0,56, Scepter of the End 0,39 → 0,65; cambian 5 cetros
    (Gale y Glacial, de gema blanca, quedan igual).
  - Resonant Crossbow (del Virtuoso): era una cruz gris (su nombre no coincidía con ningún
    material y caía al hierro) y medía 62 % de una ballesta de vanilla. Ahora: culata de madera,
    cuerpo de acero, pala curva de latón con la cuerda detrás, virote y tres luces cian. Lienzo
    de 18 a 22 de ancho (nada depende de su tamaño). Contraste 0,33 → 0,45. Paleta nueva
    `'Resonant'` entre los sustantivos. Se probaron 7 variantes en la carpeta temporal.
  - Nightfall Barrier: el disco de sombra del eclipse era del mismo color que el contorno y se
    leía como un huevo negro (contorno oscuro 0 %). Ahora la sombra va en otro tono con una
    corona violeta: 81 %, contraste 0,52 → 0,55. La paleta no cambió (Nightfall Gauntlets la
    comparte y queda igual).
- Animaciones: el oso invocado (`gen_summons`) solo saca garras bajo la pata que pisa (antes
  flotaban bajo la pata levantada).
- Armaduras (`gen_armor`): Carnifex con el cuerpo separado del contorno (contraste 0,32 → 0,48;
  Molten Helmet 0,57); el halo de Legion Regalia es un arco entero (5 píxeles sueltos → 0).
  Cambiaron sus 9 PNG y 4 de `docs/armor-reference`.
- Revisado y dejado como está (vanilla hace lo mismo; anotado en la skill `eternia-sprites`):
  la luz y la almohada de las katanas, el contorno claro de lo que brilla, las chispas de los
  efectos animados, el poco contraste de los proyectiles de energía, los cascos con cresta.
- `tools/sprite_check.ps1 -Vanilla` acepta texturas por nombre (`Projectile_841`).
- Total del día y del anterior, sin commit: 62 PNG (58 del mod y 4 de referencia).
- CHANGELOG 0.9 para jugadores (los tres textos; Workshop: 7769 caracteres).
- Verificación: compila sin avisos; 184/184 pruebas. NO probado dentro del juego.
- Pendiente: ver en el juego los látigos en la mano y al azotar, el oso corriendo y Carnifex
  puesto. De la auditoría ya no queda ningún icono con poco contraste.

## 2026-12-04 - La funda en la espalda por fin se ve, y cuatro sprites arreglados

- Objetivo: el dueño pidió "con las skills que tienes aprendidas, mejora todo lo que puedas".
- La funda (D-034, `Content/Players/HeldItemOnBackLayer.cs`), sin verse desde el 2026-09-11:
  - Causa encontrada en los registros del propio diagnóstico (los `client.log` viejos, en
    `tModLoader-Logs\Old`): SÍ se dibujaba, pero transparente. El color salía de
    `drawInfo.itemColor`, que vale (0,0,0,0) mientras el ítem no se usa: 3714 de 3719 dibujos
    con alfa 0. El único que se veía era la Rainbow Gun, cuyo `GetAlpha` ignora la luz.
  - Arreglo: el color es la luz donde está el jugador (`Lighting.GetColor`) pasada por el
    `GetAlpha` del ítem, como las partículas. Fuera el diagnóstico (`DiagFrame` y los
    `[sheath]` del log: de 600 a 14.000 líneas por sesión). `createTile > -1` en vez de
    `>= 0`: se fue el único aviso de compilación.
  - `tests/HeldItemOnBackSourceSmokeTest.ps1` EXIGÍA `GetAlpha(drawInfo.itemColor)`, es decir,
    el fallo. Ahora exige la luz, prohíbe `drawInfo.itemColor` y el registro por cuadro. Se
    comprobó que falla con el código viejo.
- Sprites (skill `eternia-sprites`; medido antes y después con `tools/sprite_check.ps1`;
  regenerados desde el script, sin retocar a mano):
  - `tools/gen_items.ps1`: las bobinas de los tres railguns (Prototype, Mk II, Stellar) abrazan
    el cañón (las de abajo quedaban a un píxel); las patas de Command Chip y Prototype Learning
    Module tocan el cuerpo, en los mismos sitios en los cuatro lados (flotaban por dos lados).
    Sueltos: de 3 y 8 a 0. Se probaron tres colocaciones de patas; la elegida no rompe el borde.
  - `tools/gen_swords.ps1`: Nullsteel Reaver con paleta de acero del vacío legible (el cuerpo
    era 1A1420, el mismo color que el contorno): contraste de 0,17 a 0,40 (Night's Edge: 0,37).
  - Se regeneraron los 288 iconos de `gen_items` y las 21 espadas: cambiaron exactamente esos 6
    PNG (comparado con huellas SHA1 de antes).
- CHANGELOG 0.9 para jugadores (`changelog.txt`, `description.txt`, `description_workshop.txt`,
  7727 caracteres): la funda y los sprites. `docs/PRUEBA_0.9.md`: prueba 2, paso 5 (la funda) y
  prueba 5, paso 8 (los iconos).
- Verificación: compila sin avisos; 184/184 pruebas. NO probado dentro del juego.
- Pendiente: los 18 látigos comparten la misma silueta de lupa (Thorn y Revenite Lash, además,
  con contraste 0,25); rediseñar `Shp-WhipCoil` cambiaría los 18, así que es decisión del dueño.

## 2026-12-04 - Skills: 3 públicas instaladas y 11 propias de Eternia

- Objetivo: el dueño pidió revisar e instalar 27 skills de 6 repositorios ("no inventes skills
  ni comandos", "evita duplicados", "crea las que falten para Eternia", "no modifiques el código").
- Revisión (se leyó cada SKILL.md entero antes de instalar):
  - `OpenScaleOrg/Aseprite-Plugin` (MIT): pixel-art, pixel-animation, pixel-dithering,
    sprite-export y aseprite-live existen, pero son un plugin con servidor MCP en Python (`uv`, no
    instalado) que dibuja en Aseprite. Sin instalar: decisión del dueño en `PENDIENTES_Y_RIESGOS.md`.
  - `aldegad/sprite-gen` (Apache-2.0): IA de imagen (codex, Grok, Higgsfield, OpenAI; varias de
    pago), Python 3.11, ffmpeg, node y un modelo de 830 MB. Sin instalar.
  - `emreozogul/skills` (MIT): pixel-pipeline depende de un CLI en Rust, otro MCP de Aseprite y
    ComfyUI (6,5 GB), y es para Godot. Sin instalar.
  - `Aaronontheweb/dotnet-skills` (MIT): no hay "csharp-best-practices" ni "dotnet-architecture"
    con ese nombre; las parecidas (coding-standards, project-structure) son C# de empresa y
    chocan con tModLoader (que se basa en heredar y corre cada tick). Sin instalar.
  - `Coldblackice/universal-modder-Claude-AI` es una COPIA de `rehan-remade/universal-modder`
    (MIT); se usó el original. mod-any-game, game-recon y reverse-engineering dependen de su
    programa `um` y de fal (pago). Se instaló `game-research-websearch`.
  - `gamedev-org/awesome-gamedev-agent-skills` no existe (404); el real es
    `gamedev-skills/awesome-gamedev-agent-skills` (Apache-2.0). Se instalaron `game-feel` y
    `game-ai`; performance-optimization es de Godot/Unity/Unreal/Roblox; game-ui-ux y
    audio-design no encajan con Terraria; game-docs choca con nuestros documentos.
  - No existen con ese nombre en ningún repositorio: game-design, game-balance, game-testing,
    debugging, vfx-design, ui-ux-design, sound-design, game-lore, localization, documentation.
    `code-review` ya viene en Claude Code.
- Archivos:
  - Públicas, sin cambios, en `%USERPROFILE%\.claude\skills\` (fuera del repo): `game-feel`,
    `game-ai`, `game-research-websearch`, cada una con LICENSE (y NOTICE) y `SOURCE.md` (repo y
    commit de origen).
  - Propias en `.claude/skills/`: `eternia-balance`, `eternia-design` (incluye tono y lore),
    `eternia-testing`, `eternia-debugging`, `eternia-csharp` (estructura, red y rendimiento),
    `eternia-vfx` (traduce game-feel a Terraria), `eternia-ui`, `eternia-sound`,
    `eternia-localization`, `eternia-docs`, `eternia-vanilla-research`.
  - Docs: `DECISIONES.md` (D-049), `PENDIENTES_Y_RIESGOS.md`, `ESTADO_ACTUAL.md`, `CLAUDE.md`
    (sección Skills).
- Cada método de tModLoader que citan las skills se buscó en `tModLoader.xml` o en un uso del mod
  que ya compila. Ningún archivo de código, prueba ni herramienta cambió.
- Verificación: suite 184/184; las 12 skills con encabezado válido (nombre = carpeta).

## 2026-12-04 - La skill de sprites y el revisor que compara con vanilla

- Objetivo: "busques skills para el proyecto, para una mejora de todo en cuestion de sprites". Se
  leyeron 12 skills públicas de sprites y 5 de desarrollo de juegos; ninguna sirve tal cual
  (SpriteCook y creating-sprites dibujan con IA de pago; sprite-forge, además, falló una auditoría
  de seguridad; pixel-art-studio es Python y no conoce el 2x2). El dueño eligió "Sprites".
- Archivos: `.claude/skills/eternia-sprites/SKILL.md` (reglas de pixel art al estilo Terraria, qué
  script dibuja qué, el flujo y las excepciones conocidas), `tools/sprite_check.ps1` (nuevo),
  `tools/xnbdump/Program.cs` (modo `--itemid`: nombre de ítem de vanilla -> número, desde el
  `tModLoader.dll` instalado), y en docs: `DECISIONES.md` (D-048), `PENDIENTES_Y_RIESGOS.md`,
  `REFERENCIA_TMODLOADER.md`, `ESTADO_ACTUAL.md`, `CLAUDE.md` (una línea).
- El revisor mide en la rejilla de arte: 2x2, píxeles sueltos, ruido, contorno, contraste, luz,
  almohada, tono, tamaño y colores; decodifica el par de vanilla en `%TEMP%` (nunca al repo) y
  dibuja una hoja a 1x y ampliada. Límites calibrados con 20 ítems de vanilla; dos falsos avisos
  corregidos al calibrar (la cuerda de los arcos contaba como contorno; el ruido de los bastones
  finos).
- Auditoría: 337 iconos sin armaduras, 48 con avisos (lista en `PENDIENTES_Y_RIESGOS.md`). Ningún
  sprite cambió todavía.
- Verificación: el revisor corre en 27 s sobre los 337; suite 184/184; `xnbdump --itemid` probado
  (FlintlockPistol 95, Revolver 2269, Megashark 533, WoodenBow 39, un nombre falso da "?").

## 2026-12-04 - CLAUDE.md y los documentos de arranque de cada sesión

- Objetivo: el plan del dueño para que cada sesión arranque bien ("Paso 1" a "Paso 4"), con sus 8
  respuestas ("si a todo").
- Archivos nuevos: `CLAUDE.md` (reglas y orden de lectura, 83 líneas), `docs/PROYECTO.md`,
  `docs/ESTADO_ACTUAL.md`, `docs/DECISIONES.md` (D-001 a D-047), `docs/PENDIENTES_Y_RIESGOS.md`,
  `docs/REFERENCIA_TMODLOADER.md`, `docs/CONTENIDO.md` (447 objetos y 3 NPC/jefes) y su
  generador `tools/gen_content_table.ps1` (lee `Content/` y `en-US.hjson`; conserva la columna
  Estado al regenerar).
- Cambios: `ai-handoff.md`, `current-state.md` y `claude-code-workflow.md` llevan arriba
  "OBSOLETO, ver CLAUDE.md" (no se borraron); `docs/README.md` apunta a `CLAUDE.md`. Ningún
  archivo del mod cambió.
- Verificación: compila con tModLoader 2026.10.3.1 (actualizado solo por Steam; un aviso en
  `HeldItemOnBackLayer.cs:80`); suite 184/184.
- Pendientes/riesgos: el juego no se ha abierto con la 2026.10.3.1; las herramientas
  `ilitems`/`ilstore` se perdieron; 240 commits sin subir.

## 2026-10-07 - Las 15 armas del Gunslinger, dibujadas una por una

- Objetivo: "puedes mejorar los sprites de las armas". Eran las formas de familia de
  `tools/gen_items.ps1` (`Shp-Gun`: cada pistola las mismas tres cajas en otro color, a unos dos
  tercios del tamaño de vanilla).
- Cambios: `Shp-GunslingerGun` dibuja cada arma por su nombre, al tamaño de su par vanilla
  (Flintlock 18x11 px de arte, Revolver 26x13, Sniper 31x12, Megashark 35x14, medidos de los
  Item_*.xnb), con su firma: el remiendo y la empuñadura atada de la Scrap Pistol, los dos cañones
  y la empuñadura de nácar del Derringer, el tambor del Ripper, el silenciador del Suppressor, la
  palanca y las llamas del Hellfire, la culata de hoja y la mira del Chlorophyte, las ranuras
  espectrales del Shredder, el remolino del Vortex, los cañones recortados del Chatterbox, los
  cartuchos del Autoloader, el hielo del Sweeper, la culata de alambre del Rattler, las dos SMG, el
  rayo del Storm y el vacío de la Singularity. Un arma nueva que no esté en la tabla cae a su
  familia, como antes. Paleta nueva `Derringer` (níquel y oro; caía al oliva del Ranger) y la
  clave `shine` (el brillo del acero: `light` es el tono del material, rosa en el hellstone).
- Verificación: el generador solo cambió los 15 PNG; suite 184/184.

## 2026-10-07 - El GUNSLINGER (era el Gunner): los puntos débiles, terminado para la 0.9

- Objetivo: la subclase de rango siguiente ("Gunner (Recomendado)"); el dueño pidió "una mecanica
  unica", escribió él mismo el diseño ("Mecánica principal: Weak Points": "No tengo que dispararle
  al enemigo; tengo que encontrar dónde dispararle", "No quiero ... Weak Point = +50% damage"),
  aceptó las cuatro recomendaciones con "bueno hazlo" (fuera el Impulso, arsenal de pistolas /
  rifles / escopetas, el nombre GUNSLINGER, Dead Eye en la Q como disparo llamado) y luego "haz
  todo lo necesario para tener la subclase lista". Diseño: `docs/gunslinger-weak-points.md`.
- Commits: 944a25d la mecánica (WeakPointRules puro, WeakPointProfiles ~150 enemigos y jefes por
  familias, WeakPointGlobalNPC: los verbos como temporizadores en todas las máquinas y la mira solo
  para el Gunslinger, WeakPointGlobalProjectile: la LÍNEA de la bala, el disparo llamado, los
  disparos cortados; la ventana del Core Vent de los Prototipos; paquete WeakPoint;
  LegacyPromotions "Gunner" -> "Gunslinger"); 11f5653 la rama Gun (19 nodos + NO BLIND SPOT,
  TRIGGER DISCIPLINE retirada a 5); 1c57131 la escalera (Duelist, Gunslinger Rig, Marshal; gen_armor
  con dos sombreros propios); 069e404 la familia del duelo (Damper, Hot Streak Rig, Dead Eye
  Regulator, Quickdraw Holster, Covenant of the Duel; los dos pactos se rechazan); e3dd3cd el arsenal
  (familia y firma por arma, 0.92-0.96x vanilla, GunDps; iconos por familia); f5f5af1 el balance.
- Balance (`tools/sim_gunslinger_weakpoints.ps1`): tal como se escribieron, los puntos daban
  +4/+2/+9/+10/+18 % contra un jefe (los verbos son control). La recompensa pasó a ser el DISPARO DEL
  DEAD EYE (×5, ×6 tras Moon Lord; descanso nunca menos de 4 s), menos recortes de descanso en el
  equipo y el Marshal +50 %: +11/+16/+44/+50/+94 % con rifle, +33 % con manguera tras Moon Lord.
  Los topes del jefe no se movieron. Volver a correr la simulación si se mueven sus números.
- Terminado como los demás, sin jugar: ReleaseState (ocho), las dos descripciones (ocho READY), las
  notas de la 0.9, las guías ES/EN (`docs/gunslinger-guide.md`, `docs/en/gunslinger-guide.md`),
  README y la lista de guías de `tools/discord.ps1` (publicar sigue siendo una prueba en seco hasta
  el sí del dueño).
- Efectos colaterales: el icono del Singularity Rifle (Energy Gunner) recupera su color (el Barrage
  ya no se dibuja como arma de energía); el Core Vent de los Prototipos avisa 24 ticks más para
  todas las clases.
- Pendientes/riesgos: sin jugar; el multijugador de los puntos (el paquete WeakPoint) sin probar con
  dos clientes; las ventanas de los jefes de vanilla se abren por los proyectiles (los que no
  disparan proyectiles, como las burbujas de Duke Fishron, casi no abren ventana).

## 2026-10-07 - 0.8 PUBLICADA y anunciada; `level-caps` fusionada (abre la 0.9)

- La 0.8 publicada = 9ffba42. El dueño la subió el 07-10 (notas de Steam: "Actualización: 7 OCT a
  las 6:40 a. m.", con las notas de la 0.8). Verificado: la copia del Workshop
  (`2026.8\ETERNIA.tmod`, ETERNIA 0.8, 786 archivos, 900 516 bytes) tiene el mismo SHA-256 que su
  build local de las 07:40; su description.txt es la de 9ffba42; la página del mod abre el
  Discord; ni una mención a GitHub.
- Discord, con su sí ("listo ahora publica todo en el discord"):
  - #guides: las 7 guías editadas en su sitio (el Peleador 20 de 21 mensajes, el Elementalista 27
    de 27, las demás solo el pie, que ya no dice GitHub), la del Arquero nueva (21 mensajes) y el
    READ FIRST de #bug-reports sin GitHub.
  - El anuncio de la 0.8 (mensaje 1557388665338990623, con @Release Pings).
  - #mod-news con sus pósters (`poster_08.ps1` en el scratchpad, el diseño del Mago Maldito): el
    Elementalista (1557388692468006974) y el Arquero (1557388699279429773).
- Luego se fusiona `level-caps` (los topes de nivel, el Despertar a nivel 20, la animación LIMIT
  BROKEN): build.txt 0.9, las dos descripciones abren la 0.9, changelog.txt son las notas de la
  0.9. Conflictos solo en las entradas del changelog de las descripciones (la de la rama).
- Pendiente: al publicar la 0.9, volver a fecharla y responder en el hilo "Level caps" (borrador
  en `docs/discord-posts/2026-10-06-level-caps.md`) y etiquetarlo Added; el webhook "GitHub" de
  #dev-log (preguntado al dueño).

## 2026-10-06 - Sin enlaces a GitHub: la puerta de los jugadores es el Discord

- Objetivo: el dueño: "puedes quitar el link de github de todas partes para que no salga y se metan
  mejor al discord para ya subir la siguiente version". Antes de publicar la 0.8.
- Cambios:
  - `build.txt`: `homepage` = la invitación de Discord (el botón "Visit the Mod's Homepage" de la
    página del mod en el juego abre el Discord).
  - Las dos descripciones: la sección GUIDES manda a #guides con la invitación; los "Full notes on
    GitHub" del changelog del Workshop dicen "in the mod's in-game page" (description.txt trae la
    historia completa). Una línea en las notas de la 0.8.
  - `tools/discord.ps1`: las guías de #guides se firman solo con la fecha (era "Source: <GitHub>");
    un enlace a otra guía va a su post en #guides o queda como texto; el mensaje READ FIRST de
    #bug-reports ya no menciona GitHub. Simulacro limpio: ninguna vista previa contiene "github".
  - Tests: `ModMetadataSourceSmokeTest` exige la invitación como homepage y en GUIDES y prohíbe
    "github" en build.txt, las descripciones, changelog.txt, en-US.hjson y los textos de Content;
    `DiscordToolSourceSmokeTest` prohíbe el pie y los enlaces a GitHub en lo que la herramienta
    publica.
- Pendientes: en Discord, las guías y el READ FIRST publicados aún llevan GitHub hasta correr
  `guides -Yes` (con el sí del dueño, en el lanzamiento de la 0.8). #dev-log tiene un webhook
  "GitHub" para los push: si el dueño lo conectó en GitHub, cada push publica enlaces al repo ahí.
  El repo sigue siendo público (nada enlaza a él). Hay que volver a compilar el mod antes de
  publicar (build.txt y description.txt van dentro del .tmod) y pegar la nueva descripción del
  Workshop.
## 2026-10-06 - Topes de nivel y el Despertar a nivel 20 (la sugerencia de goober), rama level-caps

- Objetivo: goober en #suggestions ("level caps for different progression stages or for killing
  bosses for the first time"); el dueño: "Planearlo, sin ajustes" (topes fijos, sin opción de
  configuración), "me gustaría que a tal nivel y después de derrotar el muro de carne desbloquees la
  subclase", sobre la propuesta "haz lo más recomendado" y luego la forma: "cada vez que mates a
  un boss de la lista o sea solo el primero del mundo te quite tu level cap ... pero quiero que sea
  balanceado" (su ejemplo: 10 al empezar, 20 tras el Rey Slime). En la rama `level-caps` (worktree
  aparte) porque la 0.8 aún no se publica y en Discord se dijo que esto no entra en ella: abre la
  0.9 (build.txt, las dos descripciones, changelog.txt). Se fusiona después de publicar y anunciar
  la 0.8.
- Archivos principales: `LevelCapRules` (nuevo, sin tipos de Terraria: la tabla y el nivel del
  Despertar), `LevelCaps` (nuevo: lee las banderas del mundo), `EterniaLevelPlayer` (el tope, la
  EXP guardada, LIMIT BROKEN), `LevelUpBannerUI`, `ExpBarUI`, `SubclassPlayer` (el Despertar a
  nivel 20), `EternalNPC`, `SoulUI`, `BossLogPlayer` y `BossLogUI` (el nivel del primer triunfo),
  `tests/LevelCapsSourceSmokeTest.ps1` (nuevo: compila las reglas y las corre), las guías ES + EN,
  la guía de progresión, README y las notas de la 0.9.
- Cambios:
  - Topes por mundo (las banderas de vanilla y las de los Prototype): 10 al empezar y cada jefe
    de la lista del Códice suma la primera vez que cae en el mundo, en cualquier orden: Rey Slime
    +2, Ojo +3, Devorador/Cerebro +3, Abeja Reina +2, Skeletron +4, Deerclops +2, Prototype-01 +2,
    Muro +10, Reina Slime +3, Prototype-02 +3, cada mecánico +5, Plantera +10, Golem +5, Fishron
    +4, Emperatriz +4, Sectario +5, Moon Lord +13. Balanceado así: el camino principal conserva
    las bandas (20 antes del Muro, 65 antes de Moon Lord, 78 después); los opcionales suman un
    extra (+2 antes del Muro, +3/+4 después: nunca una etapa); toda la lista da 100 exacto. Pasos
    chicos al principio, donde un nivel es barato: +10 por el Rey Slime dejaría a quien farmea
    llegar al Despertar tras el primer jefe. (La primera versión de la rama, d267486, solo contaba
    el camino principal.)
  - En el tope la EXP se guarda (no se pierde; tope de int a mil millones): la barra dice LEVEL CAP,
    qué jefe lo sube y cuánta EXP espera; al caer el jefe, LIMIT BROKEN y subes de golpe (un solo
    aviso que junta los niveles). Nadie pierde niveles.
  - El Despertar pide el Muro y nivel 20: 19 puntos = los primeros ocho nodos de cualquier rama
    (todas cuestan 19 salvo la Elemental, en abanico; el test lo comprueba). Una promoción ya fijada
    se queda; las copias remotas siguen tomando la promoción del paquete del dueño (el nivel no se
    sincroniza). Arregla que un personaje nuevo en un mundo hardmode ascendiera con su primer punto.
  - LA ANIMACIÓN (el dueño: "agrégale animación para dar a entender que ya puedes subir más";
    `LimitBreakUI`, nuevo): sobre el jugador, un candado dorado con el tope viejo tiembla y se rompe
    (el arco sale volando, el cuerpo se parte, esquirlas, un anillo de luz) y de él sale el tope
    nuevo contando hacia arriba ("LEVEL CAP"); destello de pantalla y golpe de cámara; la barra de
    EXP brilla y la barre una luz dos veces; en el mundo, polvo dorado en anillo, chispas y el sonido
    de una cerradura y de cristal. Escala con el salto (`PowerFor`: +2 poco, +10 o más todo). Los
    niveles, el aviso y el polvo llegan AL romperse el candado (`breakIn`), no antes.
  - El Eternal dice hasta dónde crece tu alma y qué lo sube, y que despiertas a nivel 20; la hoja de
    personaje lo muestra; el Códice guarda tu nivel en cada primer triunfo (para afinar los topes con
    datos reales).
- Verificación: compila (solo el aviso de siempre); 181/181 tests; mutaciones atrapadas 16/16, y
  17/17 con la lista completa (la tabla se compila, se corre y se cruza con el Códice).
- Pendientes/riesgos: sin jugar. Los números de los topes son una primera propuesta: con el Códice
  se verá a qué nivel llega la gente a cada jefe. Con 1 punto por nivel y estos topes, en la pelea
  con Moon Lord hay como mucho 64 puntos de pasiva: las simulaciones de balance suponían más nodos
  ahí (p. ej. el Peleador con su keystone) -- volver a correrlas con árboles topados o decidir 2
  puntos por nivel en hardmode. Al publicar la 0.9: responder en el hilo "Level caps" (borrador en
  docs/discord-posts/2026-10-06-level-caps.md).

## 2026-10-03 - El Peleador: las Puertas balanceadas en peleas simuladas (el reporte de #suggestions)

- Objetivo: el dueño: "ahora puedes atender en el discord lo suggestions y ver cuales ya se
  checaron?". En el hilo "Feedback for item balance", Solar Knight: "the melee class weapons are
  a bit too OP ... I beat Skeletron Prime with the hallowed gauntlets in roughly 30 seconds"
  (Modo Maestro). El dueño eligió "Simular al Peleador (Recomendado)": si sale fuera de rango se
  ajusta en la 0.8 y se le responde con lo que se hizo.
- Archivos principales: `FighterGates`, `FighterSkillPlayer`, `TitanfistSet`, `HallowedKnuckles`,
  `FighterComboUI`, `PassiveRegistry` (Ring General), `AwakeningCeremony`,
  `tools/sim_fighter_gates.ps1` (nuevo), los tests `FighterComboSourceSmokeTest`,
  `FighterPassSourceSmokeTest` y `FistSignatureSourceSmokeTest`, las guías ES + EN, las notas de
  la 0.8 y el borrador del anuncio.
- Lo que encontró la simulación (como las del Maldito, el Elementalista y el Arquero; cinco
  etapas: HM temprano con Mythril Brawlers, post-mecánicos con Hallowed Knuckles, tras Plantera
  con Nightfall, la pelea con Moon Lord con Plaguebringer y Titanfist, tras Moon Lord con Eternal
  Fury): Puertas abiertas el 94-99 % de la pelea y +103 % / +92 % / +136 % / +96 % / +83 % de daño
  con la tecla. Tres causas: cada sacrificio volvía a fijar el reloj (también avivar la última
  Puerta), el Aliento rellena la cadena en dos segundos (y el Ironchain devuelve un cuarto), y el
  descanso era 1,5 s. La referencia, los hermanos: +12-37 % al empezar el hardmode, +26-40 % tras
  Plantera, +53-79 % en la pelea con Moon Lord, +88-125 % después.
- Cambios:
  - El reloj lo fija el PRIMER sacrificio (3 s + 0,1 s por punto); cada Puerta que se abre encima
    suma 1 s (`ClimbTicks`, por los mismos ganchos de duración); avivar la última suma fuerza,
    no tiempo.
  - El descanso: 10 s (Ring General 8; antes 1,5 y 1). El lector lo cuenta (`REST 7s`) en vez de
    prometer `GATE READY`.
  - La fuerza: +1 % daño, +0,5 % velocidad de ataque y +0,5 % movimiento por punto sacrificado
    (antes +1,5 / +1 / +1), +5 / +5 / +5 por Puerta (antes +10 / +8 / +8).
  - Crece con el mundo (`FighterGates.TierPower`): daño y velocidad de ataque de las Puertas
    x1,25 tras Plantera y x1,75 tras Moon Lord (el movimiento no); el Titanfist tira por fin del
    gancho de fuerza (x1,25). Las ceremonias DEEPENED / PERFECTED lo dicen.
  - Los Hallowed Knuckles: el estallido del crítico ya no golpea al enemigo del puñetazo (le
    pegaba dos veces: en un solo enemigo superaba a los Nightfall Gauntlets, el puño siguiente).
- Resultado (antes -> ahora): +103 -> +24 %, +92 -> +28 %, +136 -> +47 %, +96 -> +57 %,
  +83 -> +96 %; Puertas abiertas el 45-72 %. Post-mecánicos con los Hallowed: 2685 -> 1576 de DPS
  con la tecla (1400 -> 1233 sin ella).
- Verificación: compila (solo el aviso de siempre de HeldItemOnBackLayer); 180/180 tests;
  mutaciones atrapadas 15/15; la simulación reproduce el antes y el ahora.
- Pendientes/riesgos: sin jugar. Tras Plantera queda algo alto (+47 %) y la pelea con Moon Lord
  algo baja (+57 %) frente a los hermanos: las dos etapas comparten nivel del mundo. Los puños de
  en medio (Nightfall 64, Plaguebringer 78) dan bastante menos DPS que los arcos de su etapa, y
  la Eternal Fury más: un pase de puños contra vanilla, como el de los arcos, queda abierto. Las
  respuestas en Discord (Solar Knight, el hilo de balance, "Level caps"), en simulacro primero.

## 2026-10-03 - El Arquero, TERMINADO: la caza (la presa y el Ojo de Halcón), su rama, su equipo y sus arcos

- Objetivo: el dueño: "continuemos con la clase rango" → el Arquero, en la misma 0.8 que el
  Elementalista ("Juntarla con el Ranger"). La auditoría encontró un Arquero sin habilidad (el
  Disparo Perfecto salía solo con la barra llena, y la barra solo se llenaba sin disparar), la rama
  de 8 nodos con textos viejos y una keystone plana, una sola armadura de hardmode sin condición,
  cuatro accesorios sueltos dibujados como la misma lupa, y los arcos entre 0,5x y 2,4x su etapa.
  El dueño: "quiero una mecanica diferente a la lluvia de flechas ... me gusta la idea de marca de
  presa y ojo de halcon", "Sí, todo" y "Las dos en la Q".
- Archivos principales: `ArcherHunt` (nuevo: todos los números), `ArcherPlayer`,
  `ArcherGlobalProjectile`, `ArcherPreyGlobalNPC` (nuevo: la retícula), `ArcherFocusUI`,
  `ArcherBowGlobalProjectile`, `PassiveRegistry` (la rama Bow), `EterniaStatsPlayer`,
  `KeystonePlayer`, `StalkerSet` y `SunhawkSet` (nuevos), `HawkeyeGarbSet`, `HuntFamily`,
  `HuntmastersScope` y `HuntCovenant` (nuevos), los 16 arcos, `SpectralDragon`,
  `ConstellationArrow`, `tools/gen_armor.ps1`, `tools/gen_items.ps1`, `tools/sim_archer_hunt.ps1`
  (nuevo), `ReleaseState`, las dos descripciones, `changelog.txt`, README, `docs/archer-guide.md` y
  `docs/en/archer-guide.md` (nuevas), `tools/discord.ps1` (la guía en #guides).
- Cambios, commit a commit:
  - `7d3e63b` LA CAZA: la Q marca la presa (el enemigo más cercano al cursor; +10 % de daño, cada
    flecha que la alcanza llena 5, la marca salta al caer) y, con la barra llena, abre el OJO DE
    HALCÓN (5 s, 6 y 7 con los niveles; cada flecha es un Disparo Perfecto que se tuerce hacia la
    presa; la tecla descansa 10 s). La paciencia sigue llenando la barra, y los bichos y aldeanos
    ya no la cortan. La presa y el Ojo viajan por red; el Disparo Perfecto viaja con la flecha.
  - `2f50841` LA RAMA: 19 nodos (los 8 de siempre con textos que dicen lo que hacen, y 11 nuevos
    de la presa, la barra y el Ojo) y la keystone LEGEND OF THE HUNT (el Legendario cada 8.º
    Disparo Perfecto, y una presa que cae dentro del Ojo lo alarga 1 s, 3 como mucho). HAWKEYE se
    retira y devuelve sus 5 puntos. "Relentless" y "Apex Predator" ya eran nombres del Peleador y
    del Invocador: Tireless Pursuit y Legend of the Hunt.
  - `14be4d9` LAS ARMADURAS: Stalker (la presa), el Hawkeye Garb rehecho (el ritmo; con capa: era el
    mismo corte que el Hunter's Garb) y Sunhawk (el Ojo); dos familias de casco nuevas (huntercap,
    hawkhelm); 38 sets, 114 iconos.
  - `0b1b420` LOS ACCESORIOS: la familia de la caza se funde (Lens → Falcon Eye / Steady Nerve →
    Huntmaster's Scope → con la Eternal Sight, Covenant of the Hunt), cada uno con su forma.
  - `825dcd9` LOS ARCOS: 0,85x a 1x el arco vanilla de su etapa (test BowDps), leyendo el código de
    1.4.4.9: las cinco flechas paralelas del Tsunami, las 7/3 del Chlorophyte Shotbow, las cuatro
    cada 18 ticks del Phantasm. Los primeros bajan (Falcon Bow 22 → 10), los tardíos suben (Temple
    93 → 174). Las firmas del Disparo Perfecto (que ahora es cada flecha del Ojo) cuentan los suyos;
    el dragón y la Constellation Arrow golpean una vez a cada enemigo; el contador del Falcon Bow
    vivía en ModifyWeaponDamage (que pide cada tooltip); la flecha sabe su arco en OnSpawn, antes de
    enviarse, y lo lleva a todos los clientes.
  - `50d2c66` El Ojo alcanza a los arcos tensados (el Phantasm suelta sus flechas después del uso:
    eran flechas normales), y un arco más lento que 18 ticks ya no llena la paciencia entre sus
    propios disparos.
  - `fc5b6a3` EL BALANCE (tools/sim_archer_hunt.ps1, como el del Elementalista): +146 % en la pelea
    con Moon Lord y +170 % después, el doble que el Burst y la infusión. Flurry sale del Ojo (va
    después), Storm of Arrows 45 %, el crítico del Disparo Perfecto 20, Sky Sovereign 10 %,
    Unblinking 8 s, Sunhawk 1 s y 15 %, la lluvia del Celestial Horizon cada 8.º. Ahora: +16 % /
    +30 % / +33 % / +79 % / +114 %.
  - Este commit: TERMINADO (ReleaseState: siete subclases), las notas de la 0.8 (la página del
    Workshop a 7371 de 7900), las guías ES + EN, el README y la guía en la lista de #guides.
- Verificación: compila (solo el aviso de siempre de HeldItemOnBackLayer); 180/180 tests;
  mutaciones atrapadas 16/16 (rama), 10/10 (armaduras), 10/10 (accesorios), 11/11 (arcos); la
  simulación reproduce el antes y el después.
- Pendientes/riesgos: sin jugar (lo dirán los jugadores); multijugador sin probar con dos clientes;
  el Phantasm cuenta un solo Disparo Perfecto hacia el Legendario por cada vez que se tensa; la 0.8
  está lista para publicar (anunciar antes de cualquier bump; tras publicarla: #guides, el anuncio
  y #mod-news, siempre en simulacro primero).

## 2026-10-01 - El Elementalista, TERMINADO: la infusión balanceada en peleas simuladas

- Objetivo: el dueño preguntó "cual seria la siguiente actualizacion entonces?" y eligió "Simular y
  terminar (Recomendado)" para la 0.8 ("todavia no" para la 0.9): simular la infusión, arreglar lo
  roto y dar el Elementalista por terminado, como el Mago Maldito.
- Archivos principales: `tools/sim_elemental_infusion.ps1` (nuevo), `ElementalAttunement`,
  `ElementalistPlayer`, `MechanicTierPlayer`, `AwakeningCeremony`, `PassiveRegistry` (AVATAR),
  `ElementalSignature`, `ReleaseState`, las dos descripciones, `changelog.txt`, README, guías ES + EN,
  `tools/discord.ps1` (el título de la guía), los borradores de Discord de la 0.8.
- La simulación (tick a tick, un jefe, dos minutos, con y sin la tecla; referencia: el Burst tras su
  balance, +18-31 % / +30-40 % / +71 % / +109 %) encontró la infusión bien al principio del
  hardmode (+10-25 %) y rota al final: encendida el 83-87 % de la pelea y hasta +208 % (el Viento con
  AVATAR lanzaba un 70 % más rápido). El Enlace se llenaba en 4 s con los bastones tardíos (rápidos y
  caros) y los niveles lo llenaban un 20/40 % más rápido mientras la infusión duraba 20-24 s. El
  bastón de promoción daba +45-70 % (despierto x1,5 y Enlace por golpe).
- Cambios: el Enlace se llena por el tiempo lanzando (`LinkPerSecond` 10: diez segundos, con
  cualquier bastón; era 2 + 0,1 por punto de maná); los niveles ya no lo llenan más rápido (alargan y
  refuerzan la infusión); el Viento suma un 10 % (era 20 %; ya tiene la prisa del Ciclón) y la Tierra
  un 30 % (era 40 %, superaba al Fuego, el elemento contra jefes); AVATAR alarga la infusión un cuarto
  (era la mitad) y ya no duplica la prisa del Ciclón; los dos rayos del bastón de promoción y del
  Sage despiertos van al 60 % (era 75 %). Ahora: +12-20 % al principio del hardmode (+26-37 % con el
  bastón de promoción), +26-38 % tras Plantera, +53-74 % en Moon Lord, +88-125 % después; la
  infusión, encendida la mitad de la pelea al principio y unos dos tercios al final.
- TERMINADO: `ReleaseState.FinishedSubclasses` suma "Elementalist" (seis listas: tres de Guerrero y
  tres de Mago); las descripciones lo pasan a READY, el CHANGELOG de la 0.8 lo dice, la 0.7 del
  Workshop queda en una línea (7192 de 7900); README "Estado (0.8)"; las guías dicen TERMINADO; el
  post de #guides ya no dirá "(in progress)" cuando se publique.
- Verificación: compila (solo el aviso viejo); la suite pasa.
- Pendiente: el dueño hace Build + Reload, publica la 0.8 y hace el `git push` (211 commits de
  atraso); yo verifico la subida (tmod-inspect y las notas de Steam), actualizo #guides, anuncio la
  0.8 (`docs/discord-posts/2026-10-01-0.8-announcement.md`) y hago el post de #mod-news con su póster
  (`2026-10-01-elementalist-finished.md`) -- cada uno en seco primero y con su sí.

## 2026-10-01 - Cada bastón elemental, único y balanceado contra el vanilla

- Objetivo: el dueño pidió "las armas hazlas unicas tambien para cada elemento y asi y
  balancealas teniendo encuenta el daño del vanilla" y eligió "Cada bastón único (Recomendado)":
  cada bastón con su propio proyectil y su propia firma, los de varios elementos con la forma de tu
  elemento, y todos entre 0,85x y 1x del arma vanilla de su etapa.
- Archivos principales: `ElementalSignature` (reescrito), `ElementalStaff`, los quince bastones,
  `ElementalApprenticeStaff`, `ElementalArsenalBolt` (reescrito), `ElementalistPlayer`
  (`FlashpointHits`), `tools/gen_bolts.ps1` (33 sprites nuevos), `en-US.hjson` (el bastón de
  promoción).
- Cambios:
  - Firmas nuevas: Ember Spark CINDERS (suelta brasas al volar, 20 % cada una), Spark Rod
    FLASHPOINT (cada tercera chispa que golpea, +60 %; despierta, salta), Boreal Staff SHARDS (2
    esquirlas al 25 %; despierto, 4 carámbanos al 30 %), Gale Scepter CAROM (rebota dos veces en
    paredes y suelos), Granite Core BOULDER (cae en arco y rueda por el suelo atravesando 3; despierto
    el doble de grande y 6), Sage LORE (la firma del primer bastón de tu elemento), bastón de
    promoción APPRENTICE (cada golpe llena 1 de Enlace, no durante la infusión). Los de varios
    elementos tienen firma propia: FOURFOLD (Grimorio), ATTUNED (Cataclysm), WORLDHEART (Heart);
    `ElementalSignature.Behaviour` dice qué hace cada una por elemento. `AwakenedSignature` y
    `SignatureFor` se fueron: despierto es ai[2] y cada firma tiene su versión despierta.
  - Proyectil propio: `ElementalArsenalBolt.PreDraw` dibuja cada firma (brasa, chispa, magma, ave de
    fuego, cristal, glaciar, cuchilla de aire, orbe de tormenta, remolino, roca, lanza de piedra,
    brasa suelta, carámbano) y los de varios elementos uno por elemento (dardos, orbes, glifos
    alquímicos, cometas, corazones del mundo); despierto, un halo de su elemento. Rastro de copias
    en los rápidos.
  - Balance (MagicDps, con piso nuevo de 0,85x para el arsenal elemental): bastón de promoción
    28 → 66 (maná 5 → 8), Magma Tome 39 → 46, Phoenix 61 → 75, Glacial 68 → 82, Seismic 88 → 136,
    Cataclysm 114 → 190, Heart of Gaia 131 → 156, Spark Rod 15 → 13 (Flashpoint cuenta +20 %).
  - Las ráfagas del Phoenix y del Aftershock (y la ráfaga de roca de cada rayo de Tierra) golpean a
    los más cercanos (5/8 y 3), no a todo lo que hay alrededor: en un gusano o una manada valían
    varias veces el bastón. Así queda resuelto lo de la réplica despierta que golpeaba a todo a 9
    casillas.
  - Notas de la 0.8, guías ES + EN (§9 con firmas, proyectiles y el balance; §13), textos viejos de
    las pruebas.
- Verificación: compila (solo el aviso viejo); la suite pasa; los sprites se revisaron en una
  vista previa.
- Pendientes/riesgos: sin jugar. El Granite Core rueda con física propia (rebote, fricción); si
  se atora en escalones o en pendientes, ajustar `Roll`. Las brasas del Ember Spark son muchos
  proyectiles pequeños (unos 18 vivos como mucho, despierto).

## 2026-10-01 - La habilidad del Elementalista: el Enlace Elemental y la INFUSIÓN

- Objetivo: el dueño pidió que la habilidad "mejore los proyectiles de cada arma ... que se
  necesita cargar y que eso dure solo un tiempo, que se sienta como una mejora para el arma
  significativa y asi con todos", y lo precisó: "entre mas tire un elemento ... cargue algo llamado
  enlace elemental ... cuando llegue al enlace elemental al 100 puedas mejorar los misiles de
  manera visual y de daño, y esta habilidad afecta de diferente maneras a todas las armas
  elementales". Eligió "8 s y crece" y aprobó ("Sí, hazlo").
- Archivos principales: `ElementalAttunement`, `ElementalistPlayer`,
  `ElementalAffinityGlobalProjectile`, `ElementalSignature`, `ElementalStaff` y los bastones,
  `ElementalArsenalBolt`, `ElementalApprenticeStaff`, `ElementalAttunementUI`, `ETERNIA.cs` (el
  paquete), `PassiveRegistry`, `AwakeningCeremony`, los sets y la familia de accesorios,
  `en-US.hjson`.
- Cambios:
  - El Ultimate (un golpe en área por maestría y nivel) se va. Cada hechizo que cuesta maná llena
    el ENLACE ELEMENTAL (2 + 0,1 por punto de maná); lleno, la Class Skill INFUNDE los misiles 8 s
    (10 tras Plantera, 12 tras Moon Lord); el Enlace no se llena mientras corre; la tecla descansa
    1 s.
  - Cada misil mágico que hace daño, lanzado durante la infusión, queda marcado (GlobalProjectile
    por entidad, sincronizado con Send/ReceiveExtraAI) y pega más: Fuego 30 %, Agua 20 %, Viento
    20 %, Tierra 40 %, x(1 + 5 % por nivel de maestría) x1,5 / x2 por nivel de mundo x(1 + equipo).
    INFERNO: más grande, explota (la mitad del golpe a 4 casillas; Pyromancer 65 %) y Hellfire.
    MAREJADA: más grande, +2 de penetración, congela 1 de cada 3 (Frozen Tide 1 de 2) y cura un 1 %
    por golpe (tres veces por segundo; Tidecaller el doble). CYCLONE: un 60 % más rápido, persigue
    (25 casillas, Tempest Winds 35; no tuerce misiles guiados ni sostenidos), +3 de penetración y
    +25 % de lanzamiento (Eye of the Storm +10 %). EARTHQUAKE: más grande, el doble de empuje,
    Ichor y astillas (un tercio del golpe a los 3 más cercanos; Tectonic 5) y +10 de defensa
    (Mountain Heart +5).
  - Los bastones elementales DESPIERTAN durante la infusión: Ember Spark 3 rayos, Gale Scepter 2,
    Spark Rod salta, Boreal Staff estalla en 4 carámbanos, Granite Core réplica, Magma Tome Hellfire
    que se extiende, Phoenix el doble de ancho, Glacial congela siempre, Storm Orb 5 saltos,
    Hurricane 10 de penetración, Seismic réplica a 9 casillas, Grimorio y Heart of Gaia los cuatro
    cada 2 lanzamientos, Cataclysm y Heart las firmas despiertas, Sage dos elementos, Apprentice
    dos rayos. Cada tooltip dice qué hace despierto.
  - AVATAR: la infusión dura la mitad más y el efecto de su elemento se duplica. Elemental Surge: la
    infusión deja el Surge al apagarse. Las cartas, los sets (Attuner el Enlace, Prismatic el Surge,
    Quintessence la infusión: +25 %, +15 % de duración, deja 20), la familia (Nexus +20 % de
    duración, Covenant +25 % de poder) y la ceremonia hablan del Enlace y la infusión.
    Multijugador: el dueño manda elemento, AVATAR, duración y poder; los demás ven el aura y los
    misiles; los golpes son del dueño.
  - Textos que aún decían "Ultimate" o "switch": la línea del Elementalista en la ficha del alma
    (SoulUI), y comentarios de KeystonePlayer, EterniaStatsPlayer, PassiveRegistry y los pactos.
  - Notas de la 0.8 (changelog.txt y las dos descripciones) y STATE OF THE MOD; la 0.6 del Workshop
    queda en una línea (7441 de 7900 caracteres). Guías ES + EN reescritas, con una columna
    "Despierto" en el arsenal; README.
- Verificación: compila (solo el aviso viejo de HeldItemOnBackLayer); 178/178 pruebas; la de
  ElementalAttunement reescrita para fijar la infusión (la tecla, el Enlace, las fórmulas, el
  paquete, la marca de los misiles, las cartas contra las constantes, AVATAR, la UI, la ceremonia).
- Pendientes/riesgos: sin jugar. Falta simular los números, como el Burst del Mago Maldito: sobre
  todo el +40 % de la Tierra con sus astillas, y la réplica despierta (el 75 % del golpe a todo lo
  que haya a 9 casillas, como la firma Aftershock). #guides se actualiza al publicar la 0.8.

## 2026-10-01 - La guía del Elementalista, rehecha (ES + EN)

- `docs/elementalist-guide.md` y `docs/en/elementalist-guide.md` reescritas para el Elementalista
  de un solo elemento, con el estado "rehecho (llega en la 0.8), EN PROGRESO hasta que se juegue".
- Cuentan cómo el árbol elige tu elemento (y cómo cambiarlo con el Soul Reforge), qué hace cada uno
  de los cuatro, la maestría lenta, los Ultimates (el INFERNO contra jefes, la MAREJADA que cura),
  AVATAR, los niveles (la carga +20 % y +40 %), el árbol nodo por nodo (57 puntos, 27 hasta AVATAR),
  el arsenal con sus elementos nuevos, el equipo, el bucle y los errores comunes.
- De paso corregí el daño del bastón de promoción en §13: decía 34 y es 28.
- Paridad: 14 secciones y 88 filas de tabla en cada idioma. README: la línea del Elementalista y su
  fila de la tabla.
- #guides sigue con la guía de la 0.7 hasta que se publique la 0.8.

## 2026-10-01 - El Elementalista, un solo elemento (se abre la 0.8)

- El dueño eligió el Elementalista como siguiente ("Elementalista (Recomendado)"). El repaso
  encontró: la Tierra rota en grupos (la mitad del golpe a TODO enemigo a 6 casillas, con cualquier
  arma mágica: en una manada o en los segmentos de un gusano, varias veces cualquier otro
  elemento); el THUNDERSTORM apuntaba a los 5 más cercanos y no al jefe; la carga sin arsenal
  propio; la maestría llena en minutos; CATACLYSM, que dejaba sin sentido elegir elemento; y los
  saltos y ráfagas que golpeaban bichos.
- Tenía dos ideas, todos los elementos con una tecla o uno solo, y eligió "Un solo elemento" con
  "fuego agua viento y tierra" (el Hielo pasa a Agua y el Rayo se va). Para elegirlo escogió "Con
  el árbol": tu elemento es la cadena de la rama Elemental en la que más inviertes (un empate se
  lo lleva la que compraste primero; sin ninguna, Fuego). Aprobó la propuesta ("Sí, hazlo").
- Mecánica (`ElementalAttunement`, `ElementalistPlayer`): Fire 0, Water 1, Wind 2, Earth 3;
  `ElementFromTree()` cada tick; sin cambio de elemento (la tecla N ya no hace nada para él).
  - Fuego: +12 % de daño mágico, quema y +15 % a lo que arde (Pyromancer +30 %).
  - Agua: empapa (Wet), Frostburn, el frío que ralentiza (Undertow más), congela a un menor 1 de
    cada 8 (Frozen Tide 1 de 4) y da 1 de vida por segundo con magia en la mano.
  - Viento: -15 % de maná, +15 % de lanzamiento, +10 % de movimiento, proyectiles más rápidos y
    +1 de penetración.
  - Tierra: +12 de defensa, sin retroceso, y la ráfaga a los 3 más cercanos (era a todos).
  - La maestría: el nivel L pide 50 x L x (L - 1) lanzamientos (4,500 para el 10).
- Ultimates: INFERNO (los jefes reciben un 50 % más), TIDAL WAVE (nuevo: congela a los menores,
  enfría a los jefes y cura un 10 % de la vida a ti y a cada aliado que alcanza; en multijugador
  cada cliente cura a su jugador), CYCLONE y EARTHQUAKE. El THUNDERSTORM se va con el Rayo.
- Árbol: Elemental Flux (la maestría crece un 50 % más rápido), cuatro cadenas de cuatro
  (Kindling/Ember Fury/Pyromancer/Wildfire, Ripple/Undertow/Frozen Tide/Tidecaller,
  Zephyr/Gale Force/Tempest Winds/Eye of the Storm, Stone Skin/Tremor/Tectonic/Mountain Heart),
  Elemental Surge (el Ultimate deja +20 % de daño mágico 5 s), Primordial Tide y la keystone
  AVATAR: 6 s siendo tu elemento. Fuego: cada golpe estalla (un tercio alrededor) y Hellfire.
  Agua: cura un 1 % (tres veces por segundo como máximo) y congela 1 de cada 3. Viento: +25 % de
  lanzamiento y de carrera y +2 de penetración. Tierra: +20 de defensa y la ráfaga a 6.
  RetiredPassives devuelve los puntos de las cadenas del Rayo y del Hielo, de Momentum Shift, de
  Grand Attunement y de Cataclysm (6).
- Equipo: lo que aceleraba el cambio ahora acelera la maestría (AccMasteryGain): el Prism y el
  Nexus +50 %, el Primordial Covenant +75 %, el Eternal Grimoire y los otros dos pactos +25 %, y el
  set Prismatic el doble. Con los niveles (Plantera, Moon Lord), la carga es un 20 % y un 40 % más
  rápida.
- Bastones: el Spark Rod pasa a Fuego, el Storm Orb a Viento y el Boreal y el Glacial a Agua. Los
  bastones de varios elementos disparan tu elemento o recorren los cuatro. FIVEFOLD pasa a
  FOURFOLD (cada cuarto lanzamiento, los cuatro al 40 %; MagicDps lo cuenta como +15 %). El
  Grimoire of the Five Elements pasa a "of the Four Elements" (la clase conserva el nombre, así que
  los saves conservan el libro).
- Arte: gen_items con cuatro tonos (el Grimorio, las cabezas del Sage, del Cataclysm y del Heart of
  Gaia, el Prism, el Nexus, y el pentáculo del Covenant, con el espíritu en blanco arriba) y
  gen_armor con la corona de Quintessence de cuatro cristales. Solo cambiaron esos 8 sprites.
- El Eternal te dice tu elemento cuando lee tu alma, y la ceremonia del Despertar lo explica.
  Textos en el hjson con el procedimiento de la copia de HEAD.
- Se abre la 0.8 (la 0.7 está publicada): build.txt, STATE OF THE MOD (0.8), una entrada 0.8 en los
  dos CHANGELOG y las notas en changelog.txt. Workshop: 7639/7900.
- Pruebas reescritas: ElementalAttunement, ElementalAffinity, ElementalBranches,
  ElementalistPersistence y ElementalArsenal; además ElementFamily, Hex/WellFamily,
  SubclassArmor, Accessory, Armor, MagicDps, PassiveRuntimeEffects y SubclassRuntimeGating.
  178/178. Pendiente: la guía (ES + EN) y jugarlo.

## 2026-10-01 - #mod-news: el Mago Maldito terminado, con su póster

- El dueño: "en mod news no pondras lo nuevo?". Con su sí, un post nuevo en #mod-news (mensaje
  1555220801379115080): `docs/discord-posts/2026-10-01-cursed-mage-finished.md` y su póster `.png`
  (1280x1110), como el adelanto del Mago del Infinito del 23-09. Sin menciones.
- El póster muestra los cuatro sets puestos (Ritualista, Hexbinder, Blightweave, Ruinsworn), las doce
  armas malditas con lo que hace cada una y la familia de accesorios. Los sets van sobre la piel, los
  ojos y el pelo del juego: Player_0_0/1/2/3/7/9/10 y Player_Hair(Alt)_1, decodificados con
  tools/xnbdump en %TEMP%\eternia_vanilla. Piel 255,125,90 y ojos 105,90,75; Hexbinder con el pelo
  de sombrero (DrawHatHair). Las capas van en el orden de la vista previa de gen_armor, y los sprites
  a píxel de arte entero (escala en múltiplos de 0,5). Lo generó un script de System.Drawing que no
  está en el repo.
- El texto cuenta Dark Ritual, la Corrupción que llevas puesta con sus maldiciones, el Collapse, el
  Burst y lo que trae (sets, armas, familia, Pact of Ruin). Dice "balanced in simulated fights", no
  que se jugó.

## 2026-10-01 - La 0.7 está publicada (955ee47) y anunciada

- El dueño: "ya la publique en la whorkshop". Revisado con `tools/tmod-inspect.ps1`: la copia del
  Workshop (3801748753\2026.7\Eternia.tmod, 07:39) es ETERNIA 0.7, 737 archivos, idéntica a la
  build local (mismo SHA-256), y su description.txt es la de **955ee47** (07:37). Las notas de
  cambio de Steam muestran la 0.7 (1 OCT).
- La descripción de la PÁGINA sigue siendo la de la 0.1 ("Twelve subclasses", sin STATE ni
  CHANGELOG): hay que pegar description_workshop.txt a mano. GitHub sigue en 39e8534 (09-09): falta
  el git push (205 commits), y hasta entonces allí no hay README ni guías de subclase (solo la de
  progresión).
- Con su sí ("Ambos"): primero #guides, editado en su lugar (el Mago Maldito, 26 de 26 mensajes, ya
  sin "(in progress)" ni su etiqueta; las otras seis, solo la fecha), y después el anuncio de la
  0.7 en #announcements (mensaje 1555216205835542631, avisa a @Release Pings).
- `build.txt` se queda en 0.7 hasta el próximo cambio, porque la descripción que hay que pegar es
  la de la 0.7. El primer cambio que llegue abre la 0.8: build.txt, STATE OF THE MOD y una entrada
  nueva en los dos CHANGELOG y en changelog.txt.

## 2026-10-01 - El Mago Maldito, terminado (0.7)

- El dueño: "deja que el cursed mage este listo y ya luego me digan si tenemos que arreglarlo".
  Se marca terminado como el Mago del Infinito en 599a5c1, pero sin haberlo jugado: lo rehízo idea
  por idea y el Burst se equilibró en peleas simuladas; lo que haya que arreglar lo dirán los
  jugadores (#bug-reports).
- `ReleaseState.FinishedSubclasses` suma "Cursed Mage" (cinco terminadas): el Eternal ya no avisa
  de que está en construcción. Descripciones: READY es FIVE (tres Guerrero, dos Mago) y lo nombra;
  IN PROGRESS ya no, y el Elementalista queda como la más avanzada. Las notas de la 0.7
  (`changelog.txt`, las dos entradas 0.7 y el anuncio) dicen que está terminado; la línea 0.6 de
  description.txt sigue idéntica a 599a5c1. README en Estado (0.7), con la fila del Mago del
  Infinito corregida (aún decía "En proceso"). Guías ES + EN: estado nuevo, y lo que trajo cada
  versión. #guides: "Cursed Mage guide" sin "(in progress)" ni su etiqueta, al publicar las guías
  tras subir la 0.7. Workshop: 7127/7900.
- Le toca al dueño: Build + Reload, publicar la 0.7, pegar description_workshop.txt y git push.
  Después: comprobar la subida, anunciar la 0.7 y actualizar #guides.

## 2026-10-01 - La 0.6 está publicada (599a5c1) y anunciada; se abre la 0.7

- El dueño: "bien ahora haz todo lo demas para publicarla tambien en el discord". Revisado con
  `tools/tmod-inspect.ps1`: la copia del Workshop (3801748753\2026.7\Eternia.tmod, bajada el 30 a
  las 12:49) es ETERNIA 0.6, 706 archivos, y su description.txt es la de **599a5c1** (30-09 07:51,
  "el Mago Infinito está terminado"), la build local de las 07:54. No lleva nada del Mago Maldito
  posterior (aca9e01..1615109). #announcements estaba vacío: nunca se anunció ninguna versión.
- Eligió "Anunciar la 0.6 ya": anuncio publicado (mensaje 1555153322984345722) con el texto de
  599a5c1, devuelto a lo que de verdad salió. La guía del Mago Maldito en #guides se queda como está
  hasta la 0.7, porque coincide con la 0.6.
- 0.7 abierta: `build.txt` 0.7; las descripciones con STATE OF THE MOD (0.7) y el CHANGELOG 0.6
  devuelto a lo que salió (la línea de description.txt idéntica a 599a5c1); la 0.7 lleva el Mago
  Maldito rehecho. `changelog.txt` son las notas de la 0.7, y el anuncio de la 0.7 queda en
  `docs/discord-posts/2026-10-01-0.7-announcement.md`. Workshop: 6838/7900.
- Le toca al dueño: Build + Reload, publicar la 0.7, pegar description_workshop.txt y git push.
  Después: comprobar la subida, anunciar la 0.7 y actualizar la guía en #guides.

## 2026-10-01 - El Burst equilibrado para jugar (simulado)

- El dueño: "hazlo equilibrado en cuestion jugabilidad y checalo". Sin poder jugarlo, simulé
  peleas tick a tick (`tools/sim_cursed_burst.ps1`, que replica CursedMagePlayer y corre "before" y
  "now"): seis builds del Muro al post-Moon Lord, el Burst usado cada vez que estaba listo con la
  carga llena, dos minutos, una poción de 150 por minuto y 2 de regeneración cuando nada drena.
- Lo que rompía la versión anterior: con 1 de vida por segundo cada 10 puntos, toda build desde 130
  de Corrupción acababa en 1 de vida; un equipo pasado de la línea moría en el Collapse mientras la
  tecla descansaba (sin salida que abrir); y el poder venía sin Energía (la Corrupción gastada no
  regenera), así que valía +6 % en el Muro.
- Cambios: drenaje 1 por cada 20 puntos (`DrainPointsPerLife` 20), que Profane Ward reduce a la
  mitad; el Collapse solo drena con la tecla lista (`Collapsing` pide `CanUseSkill()`); mientras
  dura el poder la Energía regenera como si aún tuvieras lo gastado (`HandleEnergyRegen`). Bonos
  tardíos: Cataclysmic Pact +10 % (era 20), Ruinsworn +15 % (25), Necronomicon +15 % (25) y Pact
  +15 % (25). Blight sigue en +25 %.
- Resultado simulado (ganancia de daño con el Burst / vida mínima en 2 min): Muro 90 +18 % / 240
  de 400; Muro 130 +31 % / 160 de 400; Plantera 155 +30 % / 164 de 500; Plantera 170 +40 % / 90
  de 500; pelea con Moon Lord 200+Pact +71 % / 212 de 500; post-Moon Lord 200+Pact+Necronomicon
  +109 % / 264 de 600. Antes: +6 % / 48 en el Muro, 1 de vida desde 130 de Corrupción, y muerte con
  200. Lo alto del final es sobre todo Energía: sin Burst esas armas pasan el 52-67 % del tiempo sin
  poder lanzar.
- Pruebas: CursedCorruption, CursedEnergyUnlock y SubclassArmor; 9 mutaciones, todas detectadas.
  Guías ES+EN y notas 0.6. Pendiente: jugarlo; la simulación no sabe esquivar.

## 2026-10-01 - El Cursed Burst es poder, no una explosión

- El dueño: "lo del anillo suena como lo del escudero, yo solo quiero que la habilidad cuando se
  gaste te de mucho daño pero recibas una penalizacion por manejar ese poder". Eligió "Daño según
  lo gastado", "Te consume la vida" y "Más poder" por etapa.
- `CursedCorruption`: se fueron el daño y el radio de la explosión (40 + 4 por punto, 220 + 1 px) y
  el ×2 de Pact of Ruin. Ahora: `PowerPerPoint` 0,005 (+0,5 % de daño mágico por punto gastado),
  `PowerTicks` 480 (8 s), `DrainPointsPerLife` 10 (1 de vida por segundo cada 10 puntos) y
  `PowerMult` 1 / 1,5 / 2 (Muro / Plantera / Moon Lord). El descanso (10/7/5 s) cuenta cuando el
  poder se acaba: `SetCooldown(ticks + BurstRest(tier))`.
- `CursedMagePlayer`: `BurstPower`, `BurstTicks` y `BurstPoints`. El poder se aplica en
  `PostUpdateEquips` (daño mágico, más las estelas y el contorno de vanilla) y el drenaje en
  `UpdateBadLifeRegen` (nunca baja de 1). Mientras dura no hay Collapse, y termina por tiempo, al
  morir o si dejas de ser Mago Maldito. En multijugador el paquete lleva puntos, poder y ticks: la
  copia remota lo dibuja, no pega ni drena. Sin anillo: la ceremonia mete la maldición hacia ti, y
  el marcador muestra `UNLEASHED 6.0 s` y `+X% MAGIC -N LIFE A SECOND`.
- Árbol y equipo, sumados y no multiplicados (la explosión vieja llegaba a ×12): Blight +25 %,
  Cataclysmic Pact +20 %, Ruinsworn +25 % (y +15 % de duración), Necronomicon en la mano +25 % y
  Pact of Ruin +25 % si lo desatas desde encima de la línea. Widening Doom alarga 2 s. Sovereign of
  Ruin pone Cursed Inferno con tu magia mientras dura, y sigue devolviendo +20 de Energía.
- Textos (ceremonias, la hoja, las tarjetas, Ruinsworn, el Necronomicon), guías ES+EN (§1, §5, §6,
  §7, §8, §9, §10, §11, §12, §14) y notas 0.6 (Workshop 7881/7900). Pruebas: siete actualizadas; 21
  mutaciones, todas detectadas; 178/178.
- Números de ejemplo: con 200 de Corrupción, +100 % de daño mágico durante 8 s (×2 tras el Moon
  Lord: +200 %), y 20 de vida por segundo (160 en total). Pendiente: jugarlo.

## 2026-09-30 - El arsenal maldito: una firma por arma, y los números revisados

- El dueño: "hiciste que cada arma sea unica?" -- 11 de las 12 armas malditas disparaban la misma
  bola morada (`CurseBolt`) y solo sus números las distinguían; el Doom Orb tenía su orbe. Propuse
  una firma por arma y contestó "bien ahora checa todo en cuestion de numero y que no este muy roto
  comparado a las demas armas y que el arbol de pasivas si le sirva".
- `CurseSignatures` (Progression): los ids, los números y los textos. `CurseBolt` reescrito: la
  firma en ai[0], el reembolso en ai[1] y el número de la firma en ai[2]; la forma se fija en el
  primer tick de cada cliente, la economía y los hijos van en el del dueño, y cada firma tiene su
  look (`CurseBolt_<Look>.png`, 16 en `gen_bolts.ps1`). Los hijos (charco, llama, esquirla, espectro)
  salen con `GetSource_FromThis`, así que son hechizos malditos: les llegan la Corrupción, el árbol,
  el Maleficio y la Llama Sombría del Ritualista. El proyectil ya no pone Llama Sombría por su
  cuenta: ahora es del Ritualista.
- `CurseMarkGlobalNPC`: el Maleficio (hasta 5 marcas, 5 s, +3 % por marca a los hechizos malditos
  de quien marcó, en `CurseSpellGlobalProjectile.ModifyHitNPC`) y la Sentencia (3 s: guarda el 30 %
  y golpea desde el cliente del dueño).
- Números (MagicDps cuenta lo que la firma añade contra UN enemigo): Initiate 11 -> 10, Void Rod
  17 -> 20, Eclipse 8/8 t -> 7/9 t, Forbidden 20 -> 16, Abyssal Codex 34/26 t -> 41/34 t (y más
  lento), Tome of the Abyss 66 -> 64, Scepter 97 -> 105, Necronomicon 119 -> 130, y el Doom Orb
  42 -> 32 con 3 golpes. El orbe golpeaba cada medio segundo durante 5 s, unos 10 golpes: más del
  doble de un Magical Harp, y MagicDps contaba uno. Además es de clorofita, o sea de la etapa
  post-mecánicos, no de la post-Plantera (el Book of Collapse también). Todas quedan entre 0,62x y
  0,97x del arma vanilla de su etapa.
- Árbol: los 19 nodos y Pact of Ruin funcionan con el diseño nuevo. El daño, el crítico, la
  penetración, la velocidad (Doom Bringer) y la Energía (Dark Ritual, Unholy Vigor, Grave Tithe,
  los reembolsos del Burst) llegan a todas las armas y a lo que dejan. Arreglado: Grave Tithe no
  contaba lo que matan las explosiones y la Sentencia (SimpleStrikeNPC no llama ganchos), ahora con
  `TitheFor`.
- Pruebas: CurseSignaturesSourceSmokeTest (nuevo), MagicDps (los golpes de las firmas; el Doom Orb y
  el Book of Collapse, a la etapa del Magical Harp) y CurseArsenal (los daños). 27 mutaciones, todas
  detectadas.
- Observación, sin tocar: con Blight (×1,5), Cataclysmic Pact (+20 %) y Ruinsworn (+25 %), el
  Burst pega 2-3 veces la Ultimate del Elementalista de la misma etapa, y con Pact of Ruin (×2) entre
  4 y 6 veces. Queda pendiente de lo que diga el dueño.
- Pendiente: jugarlo.

## 2026-09-30 - El set Ritualista: la armadura prehardmode del Mago Maldito

- El dueño preguntó si la clase tenía armas y armaduras de prehardmode (armadura solo había
  Emberweave, la del Mago base) y aprobó la propuesta: "Llama Sombría", "Sin precio", y que las
  vanilla malditas sigan llenando el pozo del Infinito ("Sí, que sigan": el Mago Infinito no cambia).
- `RitualistSet.cs`: capucha, túnica y perneras con el presupuesto de Emberweave (4/6/4 def, +6 %
  crítico, +8 % daño, +8 % velocidad, +40 de maná cada pieza), de barras y escamas del mal
  (`EterniaEvilBar` 10/14/12 + `EterniaEvilScale` 6/10/8, yunque), rareza azul. El bonus pide
  `EnergyUnlocked` (Dark Ritual; antes del Muro nadie es Mago Maldito todavía): `AccEnergyRegen += 2`
  (5/s antes del Muro; ya promovido solo corre con Corrupción) y `RitualShadowflame`.
- `CurseSpellGlobalProjectile`: marca lo que dispara un hechizo maldito (`EntitySource_ItemUse` +
  `CurseArsenal.IsCurseSpell`) y sus hijos (`EntitySource_Parent`: vanilla los crea con
  `GetSource_FromThis`, visto en el IL de tModLoader.dll: las espinas de la Vilethorn, la lluvia de
  la Crimson Rod); con el set, `OnHitNPC` pone Shadowflame 3 s (`RitualShadowflameTicks`).
- Arte: `gen_armor.ps1` con la opción `deephood/veil` (un velo hasta el mentón con cuentas de hueso
  y los ojos encendidos; cambia la silueta) y la fila Ritualist, carbón, hueso y violeta. Quedan 108
  iconos y 36 sets.
- Pruebas: Armor, SubclassArmor (la escalera del Mago Maldito es de cuatro, ningún casco repetido,
  la puerta es la Energía, sin precio, las tres recetas), ArmorSpriteQuality (108/36) y CurseSpells
  (la Llama Sombría). 14 mutaciones, todas detectadas; 177/177.
- Guías ES+EN (§10 el set, §13 la columna de armadura) y notas 0.6. Para que cupiera, el Workshop
  (7889/7900) perdió en la 0.5 la cita del ratón y acortó la línea de las guías.
- Pendiente: jugarlo. Por ver si 3 s de Llama Sombría es poco o mucho.

## 2026-09-30 - El Mago Maldito: la Corrupción es lo que llevas puesto, y solo lanza maldiciones

- El dueño, idea por idea: "las armas consumiran energia maldita y los accesorios te daran
  corrupcion, solo que aparte de corrupcion te daran efectos negativos" -- eligió "las armas solo
  gastan Energía" y "solo Corrupción y negativo", y para el Burst "la gasta y regresa"; luego
  "haz que algunas del vanilla sean de energia maldita solo las que tengan el aspecto de eso" --
  eligió "solo las malditas" para todas las demás armas mágicas.
- 9467a4b: la Corrupción viene solo de lo puesto, hasta 200 (se fueron la Corrupción lanzada, su
  decaimiento y el tope de 100). El Burst la gasta toda (`spentCorruption`; Residual Malice guarda un
  cuarto) y vuelve a lo puesto en `RegrowSeconds` = 10 (Hexbinder +20 %, Hex Weaver +25 %,
  Lingering Hex +50 %), nunca muerto; al morir o entrar al mundo empieza en 0. Accesorios: solo
  Corrupción y maldición (`CurseSpeed/Healing/Life/Defense`, solo para el Mago Maldito, en
  `ApplyCurses` y `GetHealLife`): Talismán 25 (-10 % velocidad), Seal 60 (pociones -25 %), Heart 60
  (-30 vida), Ruinstone 95, Covenant 130, Weak 20 (-2 def), Blood 45 (-20 vida). Las armas, el tomo
  y el orbe no construyen Corrupción. El frasco: lo actual y, tenue, lo que falta por volver.
- Luego: `CurseArsenal` -- con la Energía desbloqueada solo se lanzan los hechizos malditos: los del
  mod (`ICurseWeapon`; el Cursed Apprentice Tome lo implementa ahora) y 14 vanilla (Vilethorn, Crimson
  Rod, Demon Scythe, Book of Skulls, Cursed Flames, Clinger Staff, Golden Shower, Soul Drain, Unholy
  Trident, Shadowflame Hex Doll, Shadowbeam Staff, Spectre Staff, Bat Scepter, Inferno Fork).
  `CurseArsenalGlobalItem` bloquea las demás mágicas (`CanUseItem`) y lo dice en el tooltip; las
  vanilla malditas dicen `CURSE` y su costo en Energía.
- Guías ES+EN (la inglesa, pendiente desde 9467a4b, reescrita entera), notas 0.6. Pruebas: 17 + 10
  mutaciones, todas detectadas.
- Por decidir con el dueño: el set de prehardmode del Mago Maldito (propuesto); si las vanilla
  malditas siguen llenando el pozo del Infinito (hoy sí).

## 2026-09-30 - La Energía Maldita: Dark Ritual convierte el maná en gotas moradas

- El dueño: "me gustaria que el primer nodo del arbol de pasivas te desbloquie la energia maldita
  (tu mana cambia de color a un color morado de corrupcion, y en vez de estrellas con gotas)".
- Antes: la Energía Maldita era un depósito de 100 aparte del maná que todo Mago tenía desde el
  principio, con una barra flotante sobre la cabeza antes de promover.
- `CursedMagePlayer`: `UnlockNode = "Dark Ritual"`; `EnergyUnlocked` = Mago activo, con el camino
  de la maldición abierto (sin promover, o Mago Maldito) y Dark Ritual (o ya Mago Maldito). La
  Energía ES el maná: `CursedEnergy` lee `statMana` (0 sin desbloquear), su máximo es
  `statManaMax2`, `GainEnergy`/`ConsumeEnergy` escriben el maná. La regeneración vanilla se
  aguanta (`PostUpdateMiscEffects` mantiene `manaRegenDelay` en 60, el último hook antes de
  `UpdateManaRegen`) y la paga el ritmo de la maldición (3/s antes de promover, por Corrupción
  después), solo en el cliente dueño. Las pociones de maná sí la llenan. Al tomar el nodo sale
  "CURSED ENERGY" sobre el jugador, una vez (al cargar la partida no).
- Sin Energía no se lanza ninguna maldición (`CurseWeapon.CanUseItem`) y el tooltip dice por qué
  (`EnergyLockText`). Un Mago promovido a otra subclase conserva su maná y ya no las usa (antes
  cualquier Mago podía).
- El HUD (`CursedEnergyOverlay`, un `ModResourceOverlay`): en Classic, Fancy y Bars las texturas
  del maná se cambian por las de `Content/UI/CursedEnergy` (`tools/gen_energy_hud.ps1`): gotas
  moradas, paneles dorados con ventana de gota, una barra morada que termina en una gota dorada.
  Mismo tamaño que las vanilla (medidas en el XNB: 22x24, 30x26/22/28/32, 12x12, 12x24, 46x40):
  el juego las coloca igual. La vida no se toca. Se quitó la barra flotante de antes de promover.
- Dark Ritual dice primero lo que desbloquea. Guías ES+EN: ya no hay "dos reservas", la
  Energía máxima sube con el maná máximo, las pociones la llenan. Notas 0.6: las dos
  descripciones, `changelog.txt` y el anuncio.
- Verificación: compila; `CursedEnergyUnlockSourceSmokeTest` (nueva; 16 mutaciones, todas
  detectadas); `CursedMageBootstrapSourceSmokeTest` pide la regla nueva.
- Por confirmar con el dueño al jugarlo: una sola barra (la Energía es el maná, con su máximo),
  la regeneración de maná no la toca, las pociones sí.
- Después, el dueño: "depende que tanta corrupcion tengas es que tanto energia maldita te va
  generando, no te genera por si sola la energia maldita"; entre tres opciones eligió "Solo con
  Corrupción". Ya promovido, con 0 de Corrupción `HandleEnergyRegen` sale antes de la tabla y de
  todo bono (tenía un mínimo de 1/s más los bonos fijos). Antes de promover siguen los 3/s: ahí no
  existe la Corrupción. La salida del cero: la Corrupción puesta (nunca baja), una poción de maná
  o un golpe. El frasco dice `NO CORRUPTION, NO ENERGY` y en reposo con 0 se esconde (esperaba el
  vial lleno, que ahí ya nunca llega). La prueba lo fija (4 mutaciones, todas detectadas).

## 2026-09-30 - El Mago del Infinito, terminado: cuatro subclases listas

- El dueño (26-09): "ahora el mago infinito esta por completo y jugable" -- después de jugarlo y de
  rehacerlo en vivo ese día (el daño de las armas de mago, el pozo que es de su arsenal, el maná
  que cuesta y que tiene, la gota sobre la cabeza, la Sobrecarga con gotas de maná).
- `ReleaseState.FinishedSubclasses` + "Infinity Mage" (la cuarta y la primera del Mago): el Eternal
  deja de avisar que está en proceso. Las dos descripciones: READY dice FOUR (tres Guerreros y un
  Mago) y nombra al Mago del Infinito; IN PROGRESS ya no lo nombra; los más avanzados son el Mago
  Maldito y el Elementalista. Changelogs 0.6: "The INFINITY MAGE is FINISHED" (y el título de
  `changelog.txt`: "0.6 -- the Infinity Mage finished, the Cursed Mage and the Elementalist"), el
  anuncio igual. README: terminadas, con el Mago del Infinito. Guía ES+EN: "subclase terminada".
- `discord.ps1`: la guía del Infinito se llama "Infinity Mage guide" y lleva solo la etiqueta Mage
  (sin "In progress"); subida el 30-09 con el sí del dueño ("si actualizlo"):
  2 de 22 mensajes (el estado) y el título y la etiqueta del post; las otras seis, 1 (la fecha).
- Workshop: 7988 caracteres al añadirlo; se comprimió la 0.3 a una línea -> 7870. La fecha de la
  0.6 es el 30-09 (la de la publicación; la copia del Workshop sigue siendo la 0.5, 657
  archivos, y el build local del dueño es la 0.6 del 26-09 12:47, sin este cambio).
- Compila; 175/175 (`ReleaseState`: 4 de 18 terminadas).
- Para publicar: Build + Reload de nuevo (el build del 26-09 no trae esto), publicar, pegar
  `description_workshop.txt`, `git push`.

## 2026-09-26 - La 0.6, lista para publicar

- El dueño: "ahora ya que esta preparalo para publicarlo".
- Textos: los dos proyectiles nuevos de la Sobrecarga (`OverloadDrop`, `OverloadDropBolt`) tienen
  nombre en `en-US.hjson` ("Mana Drop", "Mana Drop Bolt"): así tML no escribe nada en
  `Localization/` al cargar (`LocalizationIntegrity` lo exige vacío). Eran lo único nuevo desde la
  última carga del dueño (09-25 11:25).
- Changelogs 0.6: la fecha es el 26-09; el título de `changelog.txt` es "0.6 -- the Cursed Mage, the
  Elementalist and a new Arcane Overload"; se quitó "el eco se dibuja como un fantasma" (el eco
  fantasma se retiró con las gotas); una línea rota de las guías. README: la Sobrecarga "y sus
  gotas de maná". Workshop: 7747 caracteres.
- El anuncio: `changelog.txt` pasa del límite de 4000 del anuncio de `discord.ps1 announce`, así
  que hay uno corto en `docs/discord-posts/2026-09-26-0.6-announcement.md` (probado en seco: cabe y
  menciona solo a @Release Pings). Se publica con el sí del dueño, después de subir la 0.6.
- Compila; 175/175.
- Lo que hace el dueño: Build + Reload; probar un momento; publicar desde tModLoader (las notas
  son `changelog.txt`); pegar `description_workshop.txt` en la página a mano; `git push`. Después:
  verificar la subida con `tools/tmod-inspect.ps1` y las notas de Steam, anunciar (con su sí), y
  subir build.txt a 0.7.

## 2026-09-26 - La Sobrecarga Arcana, nueva: gotas que orbitan, responden, protegen y caen

- El dueño: "yo creo q deberiamos de mejorar la habilidad del mago del infinito, porque siento que
  esta muy normal que solo solo no te haga consumir mana y te de daño" -> propuesta (gotas en
  órbita, crescendo, escudo de maná, final) -> "sii me parece bien".
- Antes: lanzar gratis, +25 % de daño, +20 de regeneración y el eco (una copia pálida del hechizo
  al 35 %, casi invisible).
- Ahora (`InfinityOverflow`: `DropCapFor`, `DropShare` 0,4, `DropFireCooldown` 20, `DropReach`
  640, `FinaleShare` 0,6, `ManaShieldShare` 0,5):
  - **Las gotas** (`OverloadDrop`): al abrirla, la gota de la cabeza revienta; la primera gota
    orbita, y cada hechizo del arsenal suma otra (el **crescendo**) hasta 3 / 4 (Plantera) / 5
    (Moon Lord). Cada cliente pone la órbita por el slot (ai[0]); solo el dueño decide su vida.
  - **El eco, visible** (`OverloadDropBolt`): con cada hechizo del arsenal, cada gota lista
    dispara un rayo de maná que persigue al más cercano, con `DropShare` de la parte del eco
    (`EchoFraction` o `EchoFractionFor`: el Codex, entera); cada gota descansa 20 ticks. Se
    dispara desde `OnConsumeMana` (que sigue llegando con coste 0: comprobado en el IL de
    `Player.CheckMana`), así hasta el Last Prism las despierta.
  - **Escudo de maná**: `ModifyHurt` → `ModifyHurtInfo`: la mitad de cada golpe se paga con maná
    mientras haya (`-X mana` en azul y un anillo).
  - **El final**: `EndOverload` → `StartFinale`: las gotas se lanzan contra los enemigos más
    cercanos (uno distinto cada una mientras alcance) y revientan por el 60 % del último hechizo.
- Se retiró `ArcaneEchoGlobalProjectile` (la copia fantasma) y el `IsEcho` de `ManaBolt`: los rayos
  de las gotas no son ManaBolts, así que nada paga dos veces.
- Sprites nuevos en `tools/gen_bolts.ps1` (`OverloadDrop`, `OverloadDropBolt`: gotas a 2x, la
  que orbita con la punta arriba y la que vuela con la cabeza redonda adelante). Textos: el
  readout (`DROPS n/cap  MANA SHIELD`), la hoja, el Eternal, la ceremonia, el Codex, Twin Cast.
- Tests: `InfinityOverflow` sección 6 (sin la copia fantasma; las constantes; el tope por nivel;
  la primera gota del dueño; disparar y sumar en cada hechizo; el descanso por gota; el final
  sincronizado; el escudo; la vida de la gota y su órbita; el rayo que no paga); `InfinityArsenal`
  (el Codex pregunta desde `FireDrops`; sin `IsEcho`). Mutaciones (sin crescendo, sin tope, sin
  escudo, cualquier cliente matando gotas) muerden. Compila. 175/175.
- Guías ES+EN (§1, §5 reescrita, la tabla de niveles con "Gotas máx.", §9, §11, §12), changelogs
  0.6 (en la del Workshop se comprimió la 0.4 para caber: 7773 caracteres).
- #guides: actualizado con el sí del dueño ("actualizalo"), editado en su lugar: Infinito 22 de 22
  mensajes (tenía 20); las otras seis guías, 1 cada una (la línea de fecha).
- Pendiente: jugarlo (el daño de las gotas, 0,4 del eco por gota, y el final, 0,6 del hechizo por
  gota, son la primera propuesta).

## 2026-09-26 - El arsenal del Infinito incluye las vanilla; el pozo es una gota de maná

- El dueño: "haz que tambien las armas que ya existen del vanilla sean parte del mago infinito y lo
  visual de la pasiva de la subclase sea una gota de mana y no sea un circulo".
- `InfinityOverflow.IsArsenal` ya no es "las del Infinito": es **toda arma mágica que no sea de
  otra subclase** (`IsOtherSubclassWeapon`: los bastones y el bastón de promoción del
  Elementalista, las armas malditas y su tomo, los libros y grimorios del Nigromante, el foco del
  Bardo). Entran las vanilla (lo pedido), las neutrales del mod (Apprentice Wand, Revenite,
  Nullsteel) y las de otros mods. Todo lo demás (llenar, peso, Sobrecarga, eco) sigue la misma
  regla, sin tocar más código.
- `InfinityArsenalGlobalItem`: a un Mago del Infinito (y solo a él), cada arma mágica que no es
  del Infinito le dice en el tooltip si llena su pozo ("INFINITY - its casts fill your well...")
  o si es de otra subclase ("... it does not fill your well"). La línea de las del Infinito ahora
  dice "fill the Infinity Mage's well and carry its power".
- El indicador sobre la cabeza era un orbe (círculo): ahora es **una gota** (`DrawDrop`, 17 × 25
  art pixels: una panza redonda apoyada abajo y el cono de la punta tangente a ella, anchos
  1 1 3 5 5 7 7 9 11 11 13 13 15 15 17 … 9 5), que se llena desde abajo con su superficie clara y
  un brillo arriba a la izquierda; el readout sube 12 px para seguir sin tapar la cabeza. Vista
  previa dibujada con el mismo algoritmo (scratchpad `drop_preview.png`).
- Tests: `InfinityOverflow` fija la regla (magia y no de otra subclase), la lista de subclases
  ajenas (y que las del Infinito no estén), el GlobalItem, la gota (`DropWidth`/`DropHeight`,
  `DrawDrop`, la geometría de la punta) y que el orbe ya no exista; mutaciones (un bastón que
  llena, sin vanilla, sin punta) muerden. Compila; guías ES+EN y changelogs 0.6.
- Descripción del Workshop: 7888 de 7900 caracteres (la próxima entrada tiene que comprimir otra).

## 2026-09-26 - El Mago del Infinito: el pozo es de sus armas, el maná vuelve a contar

- El dueno: "el mago del infinito siento que puede a llegar tener mucho mana", "deberiamos
  aumentar el costo de mana de ellas para q la eficiencia valga la pena", "podria ocupar armas de
  otras subclases y no estaria chido" -> (propuesta) -> "deberias hacer q las armas del mago
  infinito si llenen el pozo, que tengan esa caracteristica sabes y si reduce el mana".
- Medido: sin tope de maná en el juego (ningún `statManaMax2 = 400` en tModLoader.dll; herramienta
  `ilstore` del scratchpad), el Infinito llegaba a ~750 (rama +150, afinidad +50, subclase +40,
  familia +100, casco +60, hitos +15 cada uno sin límite); con ~60 % de descuento, reembolsos y
  lanzamientos gratis, el Codex le costaba 6 de maná.
- 6596c37 el pozo es del ARSENAL (`InfinityOverflow.IsArsenal`: las ocho armas y el Infinity Tome):
  solo sus lanzamientos lo llenan y alargan la Sobrecarga (Perpetuum); solo con una en la mano
  (`WieldingArsenal`) pesa el pozo, Surging Well, y la Sobrecarga da lanzamientos gratis y daño;
  solo sus hechizos tienen eco. La regeneración de la Sobrecarga es para lo que sea. Tooltip
  `INFINITY` en cada arma; la hoja, el readout, el Eternal, la ceremonia y la carta de Perpetuum lo
  dicen. No es un candado: cualquiera puede usar cualquier arma; al Infinito las demás no le
  llenan el pozo.
- eeea106 el precio: el maná de cada arma al doble (Spark 3 -> 4, Starlit 5 -> 8, Wellspring 9 ->
  16, Tome 4 -> 8, Siphon 8 -> 16, Recursion 10 -> 20, Loop 12 -> 24, Boundless 14 -> 28, Codex
  16 -> 32; el test pide que solo suba por la escalera); Star Tithe 10 -> 16 y Siphon 2 -> 4 (la
  misma parte del precio); el peso del pozo `GainPerMana` 0,15 -> 0,075 (llena al mismo ritmo).
- 1a2d699 el maná máximo propio a la mitad (~500 al final): los seis nodos de maná de la rama,
  la afinidad (/4), la subclase (+20), los hitos (+8), la familia (Charm +10, Ring y Loop +20,
  Core +10, Covenant +80 con el +60 del Grimorio intacto) y los sets (Manaweave +20/+10, Everflow
  +20, Boundless +30); cartas, tooltips y el espejo de la hoja igual. De paso: nueve piezas de
  armadura (Everflow, Ironknuckle, Wardplate) tenían el tooltip vacío (el juego solo muestra la
  defensa): ya dicen lo que dan, y `LocalizationIntegrity` rechaza una pieza sin tooltip.
- Compila (`dotnet msbuild ETERNIA.csproj -restore -t:Compile`, sin empaquetar el .tmod). Suite
  175/175. Mutaciones del pozo: cualquier hechizo llenando, eco de todo, peso para todo, gratis
  para todo -- todas muerden; la regla de las armaduras muerde.
- Guías ES+EN (el pozo, la Sobrecarga, los costos, el maná de nodos, afinidad, accesorios; el
  Infinity Tome decía 31 / 4 de maná: 26 / 8). Descripción del Workshop: 7855 caracteres (la
  próxima entrada tendrá que comprimir otra).
- Pendiente: #guides (solo con el sí del dueño); jugarlo: si 32 de maná por Codex pesa demasiado
  temprano, se ajusta el precio por etapa. Posible después: la misma regla para el Elementalista
  (su carga viene de cualquier arma mágica desde la 0.6).

## 2026-09-25 - Las armas de mago bajan: ninguna pasa al arma vanilla de su etapa

- El dueno: "todas las armas que creaste de mago reduceles el dano y mas la spark rod hace mucho
  dano como para que lo dropie el primer boss que es el rey slime".
- Medido contra el juego que corre tModLoader (Terraria 1.4.4.9): los valores vanilla (dano y
  use time) se leyeron del IL de `Item.SetDefaults1..5` en tModLoader.dll con una herramienta del
  scratchpad (`ilitems`, que salta los bloques `Variant == StrongerVariant` de las semillas). La
  wiki ya muestra los numeros de la 1.4.5.
- Antes: la Spark Rod hacia 97 de dano por segundo, 1.8x el Diamond Staff (el mejor baston de
  gema); Gale Scepter 1.75x, Granite Core 1.5x, Elemental Sage Scepter 1.47x el Magic Missile,
  Ember Spark 1.4x la Wand of Sparking, Starlit Wand 1.33x el Ruby Staff, Storm Orb 1.5x y
  Hurricane Staff 1.31x el Cursed Flames, Loopstaff 1.28x el Shadowbeam Staff, Grimoire of the
  Five Elements 1.24x el Staff of Earth, Codex 1.15x el Lunar Flare.
- La regla (test nuevo `MagicDps`, como `SwordDps` pero a 1.0x): el dano por segundo de un arma de
  mago (dano x golpes por lanzamiento x lanzamientos por segundo) no pasa del arma magica vanilla
  de su etapa. La clase (el pozo y la Sobrecarga, la Ultimate, la Corrupcion), el arbol, las
  stats y las firmas van encima. Golpes: el Codex tira 3 rayos, el rayo del Loopstaff vuelve (2),
  la singularidad del Boundless Orb (+50 %), el quinto lanzamiento Fivefold (+20 %). Una arma de
  mago nueva sin etapa en la lista rompe el test.
- Ademas, como pidio "todas", cada arma perdio al menos un 15 %. Las 42: Spark Rod 29 -> 15,
  Gale Scepter 34 -> 19, Granite Core 40 -> 26, Ember Spark 18 -> 12, Starlit Wand 22 -> 16,
  Elemental Sage Scepter 56 -> 38, Storm Orb 88 -> 58, Hurricane Staff 96 -> 73, Loopstaff
  82 -> 64, Grimoire of the Five Elements 118 -> 95, y el resto un 15-20 % (tabla en las guias).
  Los tomos de promocion tambien (28/28/26/30; el test `WeaponBalance` sigue: >= 24).
- `ElementalArsenal`: el dano ya no sube baston a baston (con velocidades distintas eso no mide
  nada: la Spark Rod es rapida, el Boreal lento) sino ETAPA a etapa: cada baston de una etapa pega
  mas que todos los de la anterior.
- Fuera: los grimorios del Nigromante (levantan un ejercito; su dano es el de las criaturas):
  van con el pase del Nigromante.
- Guias ES+EN (Infinito, Elementalista, Maldito): las 38 filas con el dano nuevo. Changelogs 0.6.
- Mutaciones: la Spark Rod vieja, el Loopstaff +1, el Codex con 4 rayos, un arma sin etapa y un
  baston fuera de su etapa: todas muerden.
- #guides: actualizado el 2026-09-25 con el si del dueno ("si actualizala"), editado en su lugar:
  Infinito 2 de 20 mensajes, Maldito 2 de 20, Elementalista 3 de 22; las otras cuatro guias, 0.

## 2026-09-25 - Los textos del mod volvieron: el bloque es Mods.ETERNIA

- El dueno: "el starwell charm no te dice que hace" (captura: solo "Equipable / Material").
- Causa: tModLoader nombra el mod por su CARPETA, escrita exacta. Hasta la 0.4 la carpeta era
  "Eternia" (log del 09-17: "Construyendo: Eternia"); desde la 0.5 (09-23) es "ETERNIA"
  ("Construyendo: ETERNIA", "Cargando mod: ETERNIA (Eternia)"), y el mod se llama ETERNIA. Los
  textos se buscan por su clave EXACTA (el diccionario de `LanguageManager` distingue mayusculas;
  el de los mods, `ModLoader`, no), asi que `en-US.hjson`, con todo bajo `Mods: { Eternia:`, dejo
  de leerse: la 0.5 publicada salio sin tooltips, con los objetos nombrados por su clase y los
  buffs en blanco. tML escribia las claves "que faltaban" (todas) en
  `Localization/en-US_Mods.ETERNIA.hjson`, en blanco.
- Arreglo: el bloque es `ETERNIA:`. Los tags `[i:Eternia/...]` del Boss Checklist (en el hjson y
  en el texto de respaldo de `BossChecklistSupport.cs`) son `[i:ETERNIA/...]`: el tag busca el
  objeto por su nombre completo exacto (`ItemID.Search`). Los tres buffs del hielo del
  Elementalista (Elemental Chill, Deep Chill, Frozen Solid) tienen nombre y descripcion: eran las
  unicas claves que le faltaban al archivo. `Localization/en-US_Mods.ETERNIA.hjson` vuelve a estar
  vacio (lo que tML escribio eran solo valores por defecto).
- El mod NO se renombra: la 0.5 publicada ya es ETERNIA, y buscar un MOD por nombre ignora
  mayusculas (las partidas de la 0.4 cargan igual, y las rutas "ETERNIA/..." tambien).
- Tests: `LocalizationIntegrity` -- el archivo abre con `Mods: { ETERNIA: {` y no hay otro bloque;
  la carpeta, si se llama "eternia" en cualquier forma, se escribe ETERNIA; ningun tag
  `[i:Eternia/` ni clave `"Mods.Eternia.` en el hjson o el codigo; el archivo de tML queda vacio
  (si tML escribe ahi, al root le falta ese texto). Seis roturas, todas muerden.
- Pendiente: la 0.5 publicada sigue sin textos hasta que se suba la 0.6.

## 2026-09-25 - El arsenal del Infinito: cada arma con su propio proyectil

- El dueno: "trataste de hacer que cada arma sea unica y especial en cuestion de proyectil?" -> "si
  hazlo". Las ocho armas disparaban UN dardo casi blanco tenido de siete colores: en vuelo, la Mana
  Spark y el Arcane Siphon eran el mismo disparo en dos colores, y el Boundless Orb disparaba el del
  Codex (las dos con la firma `Infinite`).
- Ahora `ManaBolt` sigue siendo un solo proyectil (las firmas, el eco y la economia no cambian ni
  una linea), pero cada firma tiene su LOOK, dibujado a color por `tools/gen_bolts.ps1`
  (`ManaBolt_<Look>.png`) y elegido en `PreDraw`, con su movimiento, su estela y su final:
  - Mana Spark: una chispa de cuatro puntas que gira y parpadea; el quinto disparo (el gratis) sale
    ENCENDIDO (`ai[1] = 1`: mas grande, con halo).
  - Starlit Wand: una estrella dorada que gira, con estela; al matar, sus chispas vuelan hacia ti.
  - Wellspring Tome: una gota de mana que tiembla (se estira y se encoge); llena de mana, mas
    grande; salpica en cada enemigo que atraviesa.
  - Arcane Siphon: una garra violeta; cada golpe deja un hilo de luz que vuelve a tu mano.
  - Recursion Scepter: un cristal que da vueltas y, al matar, se rompe (esquirlas: un cristal chico).
  - Loopstaff: un anillo que gira, con estela (se ve la curva de ida y vuelta).
  - Boundless Orb: un orbe que gira y late; tiene firma propia (`Orb`), ya no la del Codex.
  - Codex of the Infinite: tres runas distintas (`ai[1]` = la runa), derechas, flotando.
  - Infinity Tome: una pagina de mana que aletea.
  - El ECO se dibuja como un fantasma del disparo (mezclado con el color de la Sobrecarga, al 55 %).
- Arreglos de paso: el **Infinity Tome** disparaba la bola de fuego del Elementalista (que solo
  quema a un Elementalista: en las manos del Mago del Infinito era una bola de fuego que no hacia lo
  que hace el fuego); ahora dispara paginas de mana con el sonido del arsenal. Su tooltip estaba
  vacio ("").
- Las rutas de las texturas van enteras (no concatenadas), asi `ResourceTexturePaths` comprueba que
  cada archivo existe.
- Guia del Infinito (ES+EN, 14 secciones y 67 filas en los dos), las dos descripciones y
  `changelog.txt` (0.6).
- Tests: `InfinityArsenal` seccion 6 (cada arma con su firma y su look, ninguna repetida; la tabla
  de looks sigue a los numeros de firma; cada PNG existe y es chico; el eco fantasma; la chispa
  encendida; la runa por rayo; el Tome con su pagina y su texto). 16 roturas, todas muerden -- una no
  mordia porque `-notmatch` de PowerShell ignora mayusculas ("Eternia/" = "ETERNIA/"): ahora
  `-cnotmatch`. Suite 174/174.
- Pendiente: verlo en el juego (desde aqui solo se ven los sprites quietos). Si algun disparo no se
  lee en movimiento, se ajusta en `gen_bolts.ps1`. La guia del Infinito se actualizo en #guides el
  25-09 (el dueno: "sigue"): 2 de 20 mensajes cambiaron; las otras seis guias, ninguno.

## 2026-09-25 - La 0.5 ya estaba publicada (b0851a7): todo lo de despues es la 0.6

- Al preguntar el dueno "ahora que falta", revise la copia del taller: ya no es la 0.4.
  `tools/tmod-inspect.ps1` sobre `3801748753\2026.7\Eternia.tmod` (bajada por Steam el 23-09 a las
  14:08, 657 archivos) dice **ETERNIA 0.5**; su `description.txt` es la de **b0851a7** (23-09 11:41,
  "el Mago del Infinito jugable"), letra por letra salvo la cabecera de la herramienta, y su DLL
  tiene `PathNodeName`, `GuardedDraw`, `InfinityOverflow`, `ArcaneEchoGlobalProjectile` y `ManaBolt`
  pero **no** `ParticleBursts`, `CursedCorruption`, `RuinCovenant`, `ElementalAttunement` ni
  `ElementalSignature`. Entre b0851a7 y la bajada solo hay d46ff08 (herramientas de Discord). O sea:
  **la 0.5 publicada tiene el arreglo del arbol del Mago (el "the mouse disappears") y el Mago del
  Infinito, y nada del 24-09.**
- Por la regla de siempre (una version la cierra el .tmod SUBIDO, no los commits) y porque tML no
  publica una actualizacion sin subir la version: `build.txt` pasa a **0.6**. Las dos descripciones
  dicen STATE OF THE MOD (0.6); su CHANGELOG abre con la 0.6 (el Mago Maldito, el Elementalista, las
  guias en ingles, los colores de dano, las particulas y Census, el balance de espadas) y la 0.5
  vuelve a ser lo que se subio: en el juego, la linea de b0851a7 byte a byte; en el taller, en un
  solo punto (7054 caracteres). `changelog.txt` es la nota de la 0.6. El README dice Estado (0.6), y
  las guias del Maldito y del Elementalista dicen "en la 0.6" (la del Infinito sigue en la 0.5: se
  subio).
- Verificacion: suite 174/174 (una corrida marco AdvancedSummoner como fallo con su salida "passed":
  el mismo tropiezo del runner que ya habia pasado; paso 3 de 3 solo y la suite entera paso limpia).
- Pendiente del dueno: la respuesta a elitehunter912 ya puede decir "arreglado en la 0.5" (ya esta
  publicada); pegar la descripcion del taller a mano si no se hizo; anunciar la 0.5 en Discord si no
  se anuncio (en seco primero) y pasar la etiqueta de goober de Planned a Added.

## 2026-09-25 - Elementalista (6/6): la guia (espanol e ingles) y las descripciones

- `docs/elementalist-guide.md` y su traduccion `docs/en/elementalist-guide.md`, con las catorce
  secciones de las otras guias (que eres, como llegas, las dos teclas, los cinco elementos y el
  cambio, la carga / la maestria / el Ultimate, los tres niveles, el arbol con sus 19 nodos y
  CATACLYSM, stats, los 16 bastones con sus firmas, la escalera y la familia, el bucle, errores,
  jefe a jefe). Mismas secciones y filas en los dos idiomas (14 y 90): `ModMetadata` las compara.
- Revisando la guia contra el codigo salio un fallo de obtencion: el **Attunement Charm** se hacia
  con una Band of Starpower, que solo sueltan los Orbes Sombrios -- un mundo carmesi no podia hacer
  la primera pieza de la familia. Ahora tambien con un Panic Necklace (la del Corazon Carmesi); pin en
  `ElementFamily`. La misma regla que las maldiciones del Mago Maldito: cualquier mundo la hace.
- README (el enlace en ingles, el estado, la fila de la tabla), `tools/discord.ps1` (la entrada de
  #guides: "Elementalist guide (in progress)", ASCII), las dos descripciones (el estado y la entrada
  de la 0.5; las del Infinito y el Maldito, mas cortas para caber: el taller queda en 7677 de 7900) y
  `changelog.txt` (la nota NEW del Elementalista).
- decision-log: un efecto sobre un NPC es un buff de NPC, y lo que un arma promete lo hace el codigo
  (una firma) o se borra.
- Verificacion: build OK; suite 174/174; pines nuevos verificados rompiendolos (la paridad de la
  guia, el enlace del README, la receta carmesi, la entrada de #guides).
- Publicada en #guides el 25-09 con el si del dueno ("agrega la guia del nuevo mago al discord"):
  un post nuevo de 22 mensajes; en los otros seis solo cambio la linea de la fecha (y en la del
  Maldito, su estado: 0.5 -> 0.6). Falta jugarlo: lo primero, cuanto pesa CATACLYSM.

## 2026-09-24 - Elementalista (5/6): el arsenal -- lo que prometia cada baston, de verdad

- Lo que encontro la auditoria: los 15 bastones disparaban EL MISMO proyectil y solo cambiaban sus
  numeros, y cinco tooltips prometian lo que ese proyectil nunca hizo: el Phoenix "explosiones de
  fuego", el Glacial "cristales gigantes con probabilidad de congelar", el Storm Orb "rebotan entre
  enemigos", el Seismic "pilares de roca", el Heart of Gaia "cambia todo su estilo de juego". El
  Cetro del Sabio decia "recorre los cinco elementos" y tiraba uno al azar. El Grimorio de los Cinco
  Elementos llevaba la calavera (la regla del generador para "Grimoire" iba antes que la de los cinco
  elementos). El baston de promocion tenia el tooltip vacio ("").
- Ahora (`ElementalSignature`, la fuente de los numeros; el proyectil lleva la firma en `ai[1]`):
  - Cada baston imprime su ELEMENTO (lo que hace cada golpe, para cualquiera) y su FIRMA, como el
    arsenal del Mago Infinito: Magma Tome HELLFIRE (su fuego es Hellfire), Phoenix PHOENIX (estalla
    en llamas: un tercio del golpe alrededor), Glacial GLACIER (un gran cristal; uno de cada cinco
    golpes congela a un enemigo menor), Storm Orb RICOCHET (salta al siguiente enemigo, dos veces),
    Hurricane SQUALL (atraviesa cinco y los lanza), Seismic AFTERSHOCK (la rafaga de tierra el doble
    de ancha y por la mitad del golpe, con pilares de polvo).
  - El Grimorio: FIVEFOLD (cada quinto hechizo suelta los cinco elementos, al 40 % cada uno). El
    Cataclysm Staff: ATTUNED (cada rayo lleva la firma del baston de hardmode de su elemento: su
    ataque SI cambia con el elemento). El Heart of Gaia, hecho del Grimorio: las dos cosas.
  - Los bastones de los cinco elementos (Sabio, Grimorio, Cataclysm, Heart) disparan el elemento
    activo del Elementalista y, para cualquier otro, cada uno de los cinco por turno.
  - La forma del proyectil (perforacion, tamano, rebote) se pone en el primer tick de TODOS los
    clientes (`OnSpawn` solo corre donde se lanzo), y la perforacion se SUMA: la del Viento del
    Elementalista, que se da al nacer, se conserva. El salto del rebote se sincroniza.
  - Textos: el hjson se queda con el sabor y donde se encuentra; lo que hace lo dice el codigo. El
    baston de promocion dice que es: tu elemento activo, y su fuego, hielo y rayo crecen con la
    maestria.
  - Arte: el Grimorio lleva los cinco elementos alrededor de un corazon blanco; el Sabio, el
    Cataclysm y el Heart los llevan en la cabeza. Solo cambiaron esos cuatro iconos de los 284.
- Tests: `ElementalArsenalSourceSmokeTest` nueva seccion (cada firma declarada y hecha por el
  proyectil, el elemento Y la firma enviados, el ciclo sin azar, la forma en el primer tick, la
  perforacion sumada, cada texto con su numero, ninguna promesa vieja, el tooltip del baston de
  promocion, el arte): 30 roturas, todas muerden. Suite 174/174.
- Sigue: fase 6 (la guia en espanol e ingles, las descripciones y el post en #guides).

## 2026-09-24 - Elementalista (4/6): la familia de accesorios -- el Nexo y el Pacto Primordial

- Lo que habia: tres piezas sueltas que solo sabian del cambio de elemento. El Amuleto de Sintonia
  no hacia nada antes del Muro (nadie cambia de elemento todavia), el Prisma y la Convergencia no
  se combinaban, y nada en la familia tocaba el Ultimate, la habilidad de la subclase.
- Ahora es UNA familia con dos niveles combinados, como el Pozo y el Maleficio (`ElementFamily`):
  - **Amuleto de Sintonia** (pre-Muro): +5 % de dano magico para cualquier Mago; Elementalista:
    cambio 10 ticks mas rapido y cada hechizo carga el Ultimate un 10 % mas.
  - **Prisma Elemental** (EL FLUJO) y **Convergencia Primal** (EL SURGE, 4 s mas): cada uno lleva lo
    del Amuleto y lo rechaza.
  - **Nexo Elemental** (nuevo, tras Plantera, Ectoplasma): lo de los dos en un espacio (el Amuleto
    una vez) y lo suyo: el Ultimate llega un 20 % mas lejos -- la primera pieza con ese gancho.
  - **Pacto Primordial** (nuevo, tras el Moon Lord, con el Grimorio): toda la familia y el Grimorio
    en un espacio (+30 % de dano, +100 de mana, los regalos del Grimorio a los otros Magos) y lo suyo:
    el Ultimate golpea un 25 % mas. Rechaza lo que absorbe y los otros dos pactos (los tres llevan el
    Grimorio). Verificado en tModLoader.dll: `CanAccessoryBeEquippedWith` pregunta a LOS DOS
    accesorios, asi que basta con que la familia nueva conozca a los pactos viejos; el Grimorio ya
    pasa tambien por `ElementFamily`.
- Los iconos, de `gen_items` y en los cinco colores de `ElementalAttunement.ColorOf` (tonos planos,
  sin contorno): el Prisma parte un rayo blanco en los cinco elementos (era un prisma gris; los
  rayos de un pixel parecian confeti, ahora es una banda que se abre), el Nexo es un cristal
  hexagonal con los cinco en franjas, el Pacto un pentaculo de oro sobre zafiro con las cinco
  gemas en las puntas. Solo cambiaron esos tres iconos de los 284.
- Textos: los tres viejos reescritos, los dos nuevos, y el Pacto de Ruina, el Pacto Sin Limites y el
  Grimorio dicen ahora que hay tres pactos.
- Tests: nuevo `ElementFamilySourceSmokeTest` (las sumas, las recetas, la absorcion en los dos
  sentidos, que la mecanica lea cada gancho, los iconos y sus colores, los textos: 24 roturas,
  todas muerden); `Accessory` (los dos nuevos y los ganchos del Elementalista que se reinician: 2).
  Suite 174/174.
- Sigue: fase 5 (el arsenal).

## 2026-09-24 - Elementalista (3/6): la escalera de armaduras -- Attuner, Prismatic, Quintessence

- Lo que habia: una sola armadura (Prismatic, Hallowed: cambio de elemento mas rapido y Surge mas
  largo), sin la puerta de la subclase. El Mago Infinito y el Maldito ya tenian escalera de tres.
- Ahora, como las otras escaleras, cada peldano toca una parte DISTINTA del ciclo por los ganchos de
  la mecanica, siempre detras de `IsActiveElementalist()` (las piezas son poder de Mago para
  cualquiera; solo el bono de set es de la subclase):
  - **Attuner** (Adamantita/Titanio + Almas de Luz, desde el Muro) -- LA CARGA: cada hechizo carga
    el Ultimate un 25 % mas, y la carga sube sola 1 por segundo. Gancho nuevo `AccChargeRegen`.
  - **Prismatic** (Hallowed) -- EL FLUJO: igual que antes, ahora con la puerta.
  - **Quintessence** (Espectro + Nullsteel + Almas de Vista, tras Golem, el peldano de Boundless y
    Ruinsworn) -- EL ULTIMATE: 25 % mas fuerte, 15 % mas lejos, y deja 20 de carga. Gancho nuevo
    `AccChargeKeep` (nunca mas de la mitad: el siguiente se gana lanzando).
- Verificado en tModLoader.dll: las teclas (`ProcessTriggers`, llamado desde `TriggersSet.CopyInto`)
  se leen ANTES del `ResetEffects` del tick, asi que el Ultimate ve los ganchos que la armadura puso
  el tick anterior. Queda escrito junto a los ganchos.
- El aspecto, con la regla "una escalera parece escalera": Attuner lleva un TURBANTE (familia nueva
  en `gen_armor`: tela enrollada en pliegues que suben al frente, una piedra celeste en la frente, una
  pluma de dos pixeles inclinada atras -- la de uno parecia antena, como los cuernos de Ruinsworn -- y
  una cola de tela en la nuca), ocre bajo un manto marfil. Quintessence lleva una CORONA de cinco
  cristales, uno por elemento, en el orden de las gemas sobre tu cabeza, el trueno el mas alto, sobre
  una tunica zafiro y una capa de oro. La paleta del generador lleva los cinco tonos de
  `ElementalAttunement.ColorOf`. El generador redibujo los 35 sets y los 33 viejos salieron byte a
  byte: solo archivos nuevos. Ninguna cabeza repetida en los once sets del Mago.
- Nombres y tooltips en el hjson (nuestras 30 lineas; las de tML sin tocar).
- Tests: `SubclassArmor` (la escalera del Elementalista, la regla de cabezas del Mago, cada peldano
  con su puerta, ganchos, cabello y receta, el turbante y la corona en el generador, y que los
  cristales sean los colores de `ColorOf`: 17 roturas, todas muerden), `ArmorSource` (los dos sets y
  sus ganchos, 2), `ElementalAttunement` (los ganchos nuevos se reinician, la carga sola es del dueno,
  lo que deja un Ultimate: 3), `ArmorSpriteQuality` (105 iconos, 35 sets: verificado quitando un
  icono). Suite 173/173.
- Sigue: fase 4 (la familia de accesorios).

## 2026-09-24 - Elementalista (2/6): la rama domina el Ultimate, y CATACLYSM

- Lo que encontro la auditoria: la rama Elemental nunca tocaba el Ultimate, la habilidad de la
  subclase. Su cima era un nodo de relleno generado ("Elemental Adept", +poder magico) y un keystone
  de +25 % de dano magico por +25 % de coste de mana, que cualquier Mago aplicaba: nada en el tocaba
  los elementos.
- Ahora:
  - **Cada maestria (anillo 3) domina tambien el Ultimate de su elemento**: Pyromancer (el Inferno
    golpea un 30 % mas), Absolute Zero (el Blizzard congela -- y a los jefes los enfria -- el doble
    de tiempo), Tempest (el Thunderstorm golpea a 3 enemigos mas: 8), Tempest Winds (el Cyclone
    llega un 25 % mas lejos: el golpe, el anillo y el paquete), Tectonic (el Earthquake golpea un
    30 % mas). Las cartas lo dicen.
  - **Primordial Tide**, nodo nuevo (anillo 6, 5 puntos, tras Grand Attunement): +8 % de dano
    magico y cada hechizo carga el Ultimate un 25 % mas rapido. Ocupa el lugar del relleno
    "Elemental Adept" (que se reembolsa solo: `IsOrphanedPathNode`).
  - **CATACLYSM** (el keystone, ahora cuesta 6): tu Ultimate desata los cinco elementos a la vez,
    cada uno con su propia maestria y al 40 % de su peso -- cada quemadura, congelacion, rayo,
    vendaval y terremoto. En el mundo: los cinco anillos uno tras otro y la palabra CATACLYSM; en
    la pantalla del dueno el lavado recorre los cinco colores (suave, nunca un parpadeo), el nombre
    rodeado de los cinco y la camara mas fuerte. `KeystonePlayer` ya no le da un stat plano.
  - Migracion: `RewrittenKeystones["Cataclysm"] = ("Primordial Tide", 5)`: una partida que lo
    compro en el arbol viejo lo suelta y recupera sus 5 puntos (la cima se compra otra vez, al
    precio de la cima).
  - El paquete `ElementalUltimate` lleva ahora si fue un CATACLYSM y el alcance del Cyclone aparte;
    los numeros nuevos viven en `ElementalAttunement`.
- Verificacion: build OK; suite 173/173. `ElementalAttunementSourceSmokeTest` seccion 9 (cada carta
  con el numero que lee del codigo, CATACLYSM, ningun stat plano, la migracion) y los pines del
  paquete (se lee campo por campo como se escribe): 36 roturas, todas muerden. `ElementalBranches`
  (19 nodos, la forma de Primordial Tide) y `PassiveTreeDepth` (Mago 73), verificados igual.
- Para probar: CATACLYSM suma ~1,6x el dano de area de un Ultimate (mas el trueno en los mas
  cercanos) y todos los efectos. Si pesa demasiado, se baja `CataclysmShare`.
- Sigue: fase 3 (la escalera de armaduras).

## 2026-09-24 - Elementalista (1/6): el Ultimate en la tecla de habilidad, elementos que de verdad hacen algo

- El dueno: "continua con el otro mago" -> eligio el Elementalista. Primer paso del pase (el orden
  de los otros magos: mecanica, rama, armaduras, accesorios, armas, guia).
- Lo que encontro la auditoria, todo arreglado aqui:
  - Las dos teclas (N para cambiar de elemento, Z para el Ultimate, tecla propia) se leian en
    `PostUpdate`: para CADA copia de cada Elementalista del cliente. En multijugador tu Z lanzaba los
    Ultimates de los demas en tu pantalla, y el Terremoto golpeaba desde ahi (dano duplicado).
  - La carga del Ultimate SOLO subia con los proyectiles de los bastones del mod (+5 por golpe): con un
    bastón vanilla nunca habia Ultimate. La maestria de cada elemento, igual.
  - Los Ultimates casi no hacian nada: fuego y hielo solo ponian debuffs, el viento empujaba, la
    tierra 120 fijos, y el TRUENO solo ponia "Electrified"...
  - ...que es un debuff de JUGADOR: los NPC no tienen "electrificado", ni "Chilled", ni "Frozen"
    (verificado en tModLoader.dll: los NPC solo tienen onFire/onFire2/onFire3, onFrostBurn(2),
    poisoned, venom, shadowFlame, ichor, confused, daybreak, oiled). El hielo "ralentizaba" y
    "congelaba" con esos: nada. El rayo antes del Muro: nada. El bastón de promocion lanzaba FUEGO
    con viento o tierra activos.
  - Un panel de 238 px arriba de la pantalla.
- Ahora (`Content/Progression/ElementalAttunement.cs`, la fuente unica de los numeros):
  - El Ultimate es la **Class Skill (Q)**; la tecla de nota (N, ahora "Change Note / Element") cambia
    de elemento; las dos en `ProcessTriggers`. La tecla Z y su linea del hjson se retiraron. Un
    intento fallido dice por que (ON COOLDOWN, "CHARGE n/100").
  - **La carga** sube con CADA hechizo que cuesta mana, de cualquier arma magica (2 + 0,1 por punto de
    mana), y cada lanzamiento sube la **maestria** del elemento activo (un nivel cada 50, hasta 10).
  - **Los Ultimates hacen dano de verdad**: 200 (+10 % por nivel de maestria) x1 / x1,5 (Plantera) /
    x2 (Moon Lord), en 20 casillas (x1,3 / x1,6): INFERNO (Hellfire), BLIZZARD (Frostbite y congela a
    los enemigos menores; a los jefes los enfria), THUNDERSTORM (los 5 mas cercanos al 160 %: el de un
    solo objetivo), CYCLONE (80 %, lanza y confunde a los menores, te da Swiftness), EARTHQUAKE (120 %
    e Ichor). La tecla descansa 2 s. El dueno golpea; el paquete `ElementalUltimate` lleva la ceremonia
    a los demas. Morir vacia la carga.
  - **El hielo enfria y congela de verdad**: debuffs propios para NPC (`ElementalChill`,
    `ElementalDeepChill` con Deep Freeze -- su carta prometia "slows harder" y nada lo leia --,
    `ElementalFrozen` con Absolute Zero) -- cada uno con su propio icono de `tools/gen_buffs.ps1` (un copo, un copo mas hondo con su anillo, un bloque de hielo): la regla del proyecto es que todo buff dibuja el suyo --, que `ElementalStatusGlobalNPC` aplica quitando parte del
    movimiento de cada tick DESPUES de la IA (posicion, no velocidad: recortar la velocidad se acumula
    en los que aceleran y los para en seco). Los jefes nunca se congelan (se enfrian). El rayo ARCO
    de verdad (un tercio al enemigo mas cercano, para cualquiera). La tierra de los bastones golpea
    un cuarto alrededor. El baston de promocion lanza viento y tierra de verdad.
  - **La lectura** (`ElementalAttunementUI`, reemplaza a `ElementalistUI`): cinco gemas sobre la
    cabeza, la activa grande y encendida; arriba el elemento y su nivel; abajo la carga en su color y
    lo que el elemento le hace a tus hechizos; ULTIMATE READY / SURGE. En la pantalla del dueno: el
    lavado del color, la camara y el nombre del Ultimate.
  - Ganchos `Acc*` (carga, dano y alcance del Ultimate) para la rama, los sets y los accesorios.
  - Hoja del personaje y textos del Despertar (con lo que gana el Ultimate en Plantera y Moon Lord).
- De paso, la misma familia de fallo: el **Virtuoso** leia su nota y su melodia en `PostUpdate`;
  ahora en `ProcessTriggers`. Y un pin general en `KeybindDefaults`: ningun `JustPressed` fuera de
  `ProcessTriggers` en `Content/Players` (verificado rompiendolo). El decision-log lo recoge.
- Tests: nuevo `ElementalAttunementSourceSmokeTest` (26 pines, cada uno verificado rompiendolo;
  uno no mordia porque `-match` de PowerShell ignora mayusculas: se rompio de verdad y mordio);
  `ElementalAffinity` / `ElementalArsenal` exigen efectos reales y prohiben los debuffs de jugador
  (verificados), `KeybindDefaults` (3 teclas, ninguna del Ultimate), listas de la UI.

## 2026-09-24 - Mago Maldito (6/6): la guia (espanol e ingles) y las descripciones

- `docs/cursed-mage-guide.md` y su traduccion `docs/en/cursed-mage-guide.md`, con las catorce
  secciones de las otras guias (que eres, como llegas, la tecla, la Corrupcion, el Burst y el
  Collapse, los tres niveles, el arbol con sus 19 nodos y PACT OF RUIN, stats, las 13 armas con
  receta / dano / Energia / Corrupcion / firma, la escalera y la familia, el bucle, errores
  comunes, y jefe a jefe antes y despues del Muro). Todos los numeros salen del codigo; las dos
  tienen la misma forma (14 secciones, 75 filas de tabla: `ModMetadata` las compara). Estado: EN
  PROGRESO hasta que se juegue; lo primero a mirar, la economia de Energia de las armas grandes.
- README (la guia en los dos idiomas, el estado: el Mago del Infinito y el Mago Maldito son las
  mas avanzadas), la tabla de guias de `tools/discord.ps1` (un post nuevo en #guides: **no
  publicado**, espera el si del dueno) y la lista de `ModMetadata` (3 pines, verificados
  rompiendolos).
- La 0.5 en las dos descripciones y en `changelog.txt`: el pase del Mago Maldito entero, y el
  estado ("IN PROGRESS", con el Mago del Infinito: jugables, en balance). Para que entrara en el
  limite de Workshop se apretaron las lineas del Mago del Infinito, los colores de dano y el
  balance de espadas: 7548 caracteres (tope 7900). El Mago Maldito sigue EN PROGRESO
  (`ReleaseState` no cambia): se termina cuando el dueno lo juegue.

## 2026-09-24 - Mago Maldito (5/6): el arsenal que se lee, y cinco portadas propias

- Revisado el arsenal de maldicion (13 armas: 5 antes del Muro, la recompensa de promocion, 7 de
  hardmode). Lo que faltaba no era un arma mas sino LEERLAS:
  - Los hechizos de maldicion gastan Energia (Item.mana es 0), asi que el tooltip no mostraba
    ningun costo: se aprendia el precio quedandose seco. `CurseWeapon.ModifyTooltips` imprime,
    donde vanilla pone el mana, lo que el lanzamiento te cuesta A TI (con el descuento de la Weak
    Curse), lo que devuelve un golpe y, para el Mago Maldito, la Corrupcion que construye. El
    Cursed Apprentice Tome (la recompensa de promocion) hace lo mismo y ya gasta el costo con
    descuento; su tooltip estaba VACIO (""). El del Eclipse Staff decia que drena "mientras lo
    sostienes": cada proyectil paga su Energia.
  - La economia de Energia no se toca: el costo alto de las armas grandes es la correa del ciclo
    (con poca Corrupcion casi no se lanza; arriba, con los nodos, el equipo y el reembolso del
    Burst, se lanza la mayor parte del tiempo), y sus danos altos estan pensados para ese ritmo.
    Queda como lo primero a mirar en la prueba de juego (anotado en la guia).
- Arte: ocho de las trece armas son libros y llevaban dos portadas entre todos (una calavera o
  una cruz): el Abyssal Codex y el Tome of the Abyss eran gemelos. Cinco llevan portada propia en
  `tools/gen_items.ps1`, antes de la regla generica de la calavera: el Forbidden Tome encadenado
  con un candado, el Tome of the Abyss con un ojo, el Book of Collapse agrietado de arriba abajo,
  el Grimoire of Sin con un anillo con cuernos y el Cursed Apprentice Tome con una runa. El
  generador rehizo los 282 iconos y solo esos cinco cambiaron.
- El Despertar: el Mago Maldito no tenia linea de "YOUR MECHANIC DEEPENS" (no salia rotulo al
  matar a Plantera ni al Moon Lord) aunque su Burst crece en los dos. Ahora: Plantera, "The CURSED
  BURST detonates half again as hard over a wider ring, and the key rests seven seconds"; Moon Lord,
  "doubles over a far wider ring and the key rests only five seconds".
- Tests: `CursedCorruptionSourceSmokeTest` seccion 8 (el costo impreso y gastado igual, el tomo,
  los dos textos, las cinco portadas antes de la calavera; 6 pines, cada uno verificado
  rompiendolo). ItemSprite: ninguna imagen repetida. El pin de las lineas del Despertar, verificado
  rompiendolo.

## 2026-09-24 - Mago Maldito (4/6): la familia de la maldicion, Ruinstone y Covenant of Ruin

- El Mago Maldito tenia cinco accesorios sueltos, y antes de la promocion -- cuando la Corrupcion
  todavia no existe -- el Cursed Talisman no hacia nada, la Weak Curse era -2 de defensa por nada y
  la Blood Curse -20 de vida por nada; la Weak Curse solo se hacia con Rotten Chunks y la Blood
  Curse solo con Vertebrae (cada mundo podia hacer solo una). El Blighted Heart (+70 de Corrupcion
  puesta) llegaba casi solo a la linea del Collapse. Ahora es UNA familia que se fusiona, el
  espejo de la del pozo (`HexFamily`, la regla de "un todo no se pone junto a sus partes"):

      Cursed Talisman -+- Pact Seal -------+
                       +- Blighted Heart --+- Ruinstone -+
      Eternal Grimoire ----------------------------------+- Covenant of Ruin

  - **Cursed Talisman** (antes del hardmode): +1 de Energia por segundo para CUALQUIER Mago; con
    la promocion, 15 de Corrupcion puesta.
  - **Pact Seal** -- LA CARGA: +6 % magia (era 10), 40 de Corrupcion puesta en total, cada
    lanzamiento da 10 % mas.
  - **Blighted Heart** -- EL BURST, pagado en vida: +8 % magia por -30 de vida (era +15 % por -40
    y +70 puesta), el Burst 25 % mas fuerte y 20 de Energia mas de vuelta.
  - **Ruinstone** (nueva, tras Plantera: Seal + Heart + Ectoplasma): las dos en una ranura (el
    Talisman cuenta una vez) y lo suyo: la linea del Collapse 10 puntos mas arriba.
  - **Covenant of Ruin** (nueva, tras el Moon Lord: Ruinstone + Eternal Grimoire + Luminita): toda
    la familia, todo lo que da el Grimoire (tambien sus regalos a los otros Magos, asi que sigue
    siendo un remate para cualquier subclase) y lo suyo: el Collapse drena a la mitad. Se niega a
    ponerse junto al Boundless Covenant: los dos llevan el Grimoire.
  - El dano plano de la familia es bajo a proposito: el poder del Mago Maldito es la Corrupcion
    misma (cada punto es un cuarto de % de dano magico).
- **Weak Curse**: los hechizos de maldicion cuestan 1 de Energia menos (nunca menos de 1) para
  cualquier Mago. **Blood Curse**: pegan 10 % mas para cualquier Mago. Las dos se hacen con los
  trozos de cualquiera de los dos males, y son accesorios de Mago.
- Ganchos nuevos en `CursedMagePlayer` (se reinician cada frame): `AccEnergyDiscount`
  (`EnergyCostOf`, que usan las armas de maldicion), `AccCurseDamage`, `AccCollapseDrainMult`; y
  `AccEnergyRegen` llega ahora a cualquier Mago (el Talisman es de antes del hardmode). La lectura
  y la hoja muestran el drenaje real del Collapse.
- Iconos del generador: el Ruinstone es una piedra tallada (la regla del Wardstone y del Infinity
  Loop) y el Covenant of Ruin un sol negro; la Weak Curse, ya accesorio de Mago, toma la paleta
  del Mago (antes gris). Nombres y tooltips en el hjson (solo nuestras 59 lineas).
- Tests: nuevo `HexFamilySourceSmokeTest` (las sumas, las recetas, la absorcion en los dos
  sentidos, los dos covenants, cada gancho leido por la mecanica, las dos maldiciones, iconos y
  textos; 16 pines, cada uno verificado rompiendolo); `AccessorySource` (los ganchos del Mago
  Maldito se reinician), `CurseAccessories` y `CurseArsenal` aceptan la forma nueva.

## 2026-09-24 - Mago Maldito (3/6): la escalera de armaduras, Hexbinder, Blightweave, Ruinsworn

- El Mago Maldito tenia UN set (Blightweave: +55 de Corrupcion puesta para cualquiera, sin puerta
  de subclase, y nada mas). Ahora es una escalera de tres, como la del Guardian y la del Mago del
  Infinito, y cada peldano toca una parte DISTINTA del ciclo por los ganchos de la mecanica,
  siempre detras de `IsActiveCursedMage()` (las piezas son poder de Mago para cualquiera; solo el
  bonus de set es de la subclase):
  - **Hexbinder** (Adamantita/Titanio + Almas de la Noche, al salir del Muro; Pink) -- LA SUBIDA:
    cada lanzamiento da 20 % mas de Corrupcion y +1 de Energia por segundo. El Mago Maldito recien
    promovido vive en la subida (el Burst pide 25 y descansa 10 s).
  - **Blightweave** (Spectre + Almas de la Noche, tras Plantera; Yellow) -- EL BORDE: +40 de
    Corrupcion puesta (antes 55, sin puerta) y la linea del Collapse 10 puntos mas arriba.
  - **Ruinsworn** (Spectre + Nullsteel + Almas del Terror, tras Golem; Cyan, el peldano de
    Boundless y Rampart) -- EL BURST: 25 % mas fuerte, 15 % mas lejos y 20 de Energia mas de vuelta.
- El aspecto, por la regla "una escalera se ve como escalera" (dos de tres familias distintas y
  pintadas aparte, par a par): Hexbinder lleva un SOMBRERO DE BRUJA torcido -- una familia nueva
  `witchhat` en `tools/gen_armor.ps1`: la punta doblada hacia delante sobre la cara, el ala ancha
  caida al frente, una banda con una hebilla encendida -- en violeta profundo con runas magenta (el
  sombrero del Mago es el de Manaweave; este es el del hechicero de maleficios). Blightweave
  conserva su capucha verde rasgada. Ruinsworn es una capucha negro-carmesi por la que le han
  crecido dos CUERNOS de hueso (la opcion nueva `horns` de `deephood`; no el yelmo con cuernos del
  Guerrero, Hemocarnage) sobre tunica y capa, con los ojos en fuego violeta: el pacto, pagado.
  Violeta, plaga, ruina. La primera pasada de los cuernos parecian antenas (un pixel, rectos); van
  en V, gruesos en la raiz. El generador rehizo los 33 sets y los 31 viejos salieron identicos byte
  a byte; solo hay archivos nuevos.
- Nombres y tooltips en el hjson (solo nuestras 29 lineas; las de tModLoader se quedan fuera).
- Tests: `SubclassArmor` (la escalera del Mago Maldito en la regla de escaleras, los dos sets en la
  regla de cabezas del Mago, cada peldano con su puerta, sus ganchos y sus recetas, el sombrero de
  bruja y la capucha con cuernos en el generador; 9 pines, cada uno verificado rompiendolo),
  `ArmorSource` (los dos sets y sus ganchos; 2 pines verificados), `ArmorSpriteQuality` (99
  iconos, 33 sets). PixelScale: 661 PNG, todos a 2x2.

## 2026-09-24 - Mago Maldito (2/6): la rama de Maldicion hasta su keystone, PACT OF RUIN

- La rama tenia 8 nodos escritos y 11 nodos de relleno generados ("Curse Adept"...), y un keystone
  que era un canje plano (+30 % de dano magico, -40 de vida maxima) que cualquier Mago podia comprar:
  nada despues de Malediction tocaba la Corrupcion. Ahora son 19 nodos escritos + el keystone, como
  Bleed, Combo, Defense e Infinity. Cada nodo nuevo da su parte al Mago normal
  (`EterniaStatsPlayer`) Y una vuelta del ciclo al Mago Maldito (`CursedMagePlayer` los lee por
  nombre); la escalera de costos solo sube (4,4,5,5,5,6,6,6,7,7,7) y el keystone cuesta 8:
  - Hex Weaver (+3 % magia | cada lanzamiento da 15 % mas de Corrupcion), Lingering Hex (+4 pen. |
    la Corrupcion lanzada se va la mitad de rapido), Unholy Vigor (+20 vida | +2 de Energia por
    segundo), Black Sacrament (+8 % magia | desde 100 de Corrupcion, +10 % magia), Grave Tithe (+4 %
    crit | una muerte magica devuelve 6 de Energia), Cataclysmic Pact (+5 pen. | el Burst pega 20 %
    mas), Widening Doom (+5 % magia | el Burst llega 20 % mas lejos), Profane Ward (+4 defensa | el
    dano extra que recibes por la Corrupcion se reduce a la mitad), Dark Reprieve (+20 vida | el
    Burst descansa 2 s menos), Residual Malice (+5 % magia | un cuarto de lo lanzado sobrevive al
    Burst), Sovereign of Ruin (+4 % crit | el Burst tambien pone Cursed Inferno y devuelve 20 de
    Energia mas).
  - **PACT OF RUIN** (el keystone conserva su nombre): encima de la linea del Collapse tus hechizos
    pegan 30 % mas, y un Burst detonado desde ahi pega el doble. El precio es el propio drenaje del
    Collapse -- "tu poder y tu veneno son lo mismo". Lo sostiene `CursedMagePlayer`;
    `KeystonePlayer` ya no da nada plano. La leccion de Immovable Object, FRENZY y PERPETUUM: un
    keystone que no toca la mecanica sobre la que esta no es un keystone de esa subclase.
- Las cartas viejas decian otra cosa que el codigo: Forbidden Hex prometia "+10 % debuff duration"
  y daba +4 de penetracion (ahora la carta dice eso); "curse power" y "cursed damage" eran dano
  magico; las de Cursed Blood, Doom Bringer, Soul Rot, Blight y Malediction dicen ahora sus numeros
  exactos.
- Partidas guardadas: los 11 nodos de relleno que ya no existen se devuelven solos (a 1 punto, el
  mecanismo de la rama Infinity). El Pact subio de 5 a 8 con el mismo nombre: una partida que lo
  compro en el arbol viejo lo tiene sin Sovereign of Ruin, y un respec le daria 8 por 5.
  `PassiveRegistry.RewrittenKeystones` lo quita al cargar y devuelve sus 5 (se compra de nuevo en
  la cima).
- Tests: `CursedCorruptionSourceSmokeTest` seccion 7 (la forma y el orden de la rama, la escalera,
  cada nodo con su parte normal y su vuelta del ciclo, 16 pares carta = codigo, las constantes que
  una carta promete, PACT OF RUIN y la migracion; 14 pines nuevos, cada uno verificado
  rompiendolo); `PassiveTreeDepth`: el Mago pasa de 61 a 72 nodos; `CursedMageMechanic` acepta el
  cuarto que deja Residual Malice.

## 2026-09-24 - Mago Maldito (1/6): la Corrupcion, el Burst en la tecla de habilidad, el Collapse que si mata

- El dueño: "sigamos con la siguiente subclase de mago" -> eligio el Mago Maldito. Primer paso del
  pase (el mismo orden que el del Mago del Infinito: mecanica, rama, armaduras, accesorios, armas,
  guia).
- Lo que encontro la auditoria, todo arreglado aqui:
  - El **Cursed Burst** tenia tecla propia (V), leida en `PostUpdate` -- para CADA copia de cada
    Mago Maldito en tu cliente (en multijugador, tu V detonaba el efecto de los demas) -- y SIN
    enfriamiento; ademas contaba la Corrupcion base: con ropa de maldicion (>= 25 de base) cada
    pulsacion era otra explosion (~460 de dano en area por pulsacion con 105 de base).
  - El **Collapse** era un `Player.Hurt` cada medio segundo: 12 de dano que la defensa bajaba a 1, y
    cada golpe daba los frames de invencibilidad de un golpe de verdad: arriba de 175 el Mago Maldito
    era casi intocable en vez de morir.
  - La Corrupcion base del equipo sumaba hasta 210 (Blighted Heart 70 + Blightweave 55 + Pact Seal 40
    + Blood Curse 35 + Weak Curse 10): encima de la linea del Collapse, donde el Burst (que solo
    limpia lo lanzado) nunca podia bajarte.
  - El Burst solo se veia en la pantalla del dueño; el panel de arriba decia "Press V".
- Ahora (`Content/Progression/CursedCorruption.cs`, la fuente unica de los numeros):
  - El Burst es la **Class Skill (Q)**, en `ProcessTriggers`; un intento fallido dice por que
    (ON COOLDOWN, "CORRUPTION n/25"). Descansa 10 s (7 s tras Plantera, 5 s tras el Moon Lord). La
    tecla V se retiro (y su linea del hjson); todas las subclases usan la misma tecla.
  - La Corrupcion que LLEVAS PUESTA cuenta hasta 100 (la mitad): la mitad de arriba solo se alcanza
    lanzando, asi que ningun equipo te deja pasado el Collapse.
  - El Collapse es un **drenaje** (`UpdateBadLifeRegen`): 24 de vida por segundo, atraviesa la
    defensa, sin frames de invencibilidad; solo en la copia del dueño; una muerte por el lee
    "was consumed by corruption". Morir vacia la Corrupcion lanzada.
  - **Multijugador**: el dueño golpea (los golpes se sincronizan solos) y manda la carga y el alcance
    (`EterniaMessageType.CursedBurst`); el servidor lo reenvia; las demas copias hacen la ceremonia.
  - **La ceremonia** con la libreria de particulas: destello, un anillo que llega exactamente al
    borde de la explosion (se VE el alcance), otro rojo, chispas, humo, llama sombria y la palabra;
    en la pantalla del dueño, un destello oscuro, un lavado morado, la camara que se sacude con la
    carga y "CURSED BURST -- n Corruption detonated".
  - **La lectura sobre el jugador** (`CursedCorruptionUI`, reemplaza a `CursedMageUI`): un frasco con
    corcho, de pixeles de arte, que se llena desde abajo -- lo que llevas puesto en morado oscuro
    (no se vacia), lo lanzado en morado vivo, la linea del Collapse marcada en el vidrio; pasado de
    la linea todo se pone rojo y late. A su lado la Energia en un frasquito; arriba BURST READY /
    "BURST IN n s" / COLLAPSE; abajo lo que te esta haciendo (+% magia, -defensa, -vida). No imprime
    ninguna tecla. Antes de la promocion, un Mago con un arma de maldicion ve solo su Energia.
  - Ganchos `Acc*` (ganancia de Corrupcion, regen de Energia, dano/alcance/reembolso del Burst,
    margen del Collapse) para la rama, los sets y los accesorios de los pasos siguientes.
  - Hoja del personaje (Specialty, recurso, detalle del skill por etapa) y el texto del Despertar con
    `{KEY}`.
- Tests: nuevo `CursedCorruptionSourceSmokeTest` (19 pines, cada uno verificado rompiendolo);
  `CursedMageMechanic` (el Collapse es drenaje, el dano del Burst via `CursedCorruption`),
  `KeybindDefaults` (4 teclas; nunca una tecla del Burst aparte -- verificado rompiendolo), y las
  listas de `ExpBarPlacement`, `OverlayPlayerState` y `UILifecycle` apuntan al frasco.
- Pendiente (siguientes pasos): la rama de Maldicion a 19 nodos + keystone, la escalera de tres
  armaduras, la familia de accesorios que se fusiona, la revision del arsenal y la guia (ES + EN).

## 2026-09-24 - Balance de armas: el tajo cada medio segundo y las espadas a su etapa

- Primer feedback de un jugador (goober, en `#suggestions`, tras jugar con un amigo hasta el inicio
  de hardmode): "the weapons are overtuned. They have much higher dps than similar weapons of their
  tier/progression and many of the early-game swords have large and/or rapid-fire projectiles".
  El dueño: "haz lo primero del feedback y cuando ya este checado y arreglado avisalo".
- Medido: cada espada de sangrado lanzaba su tajo en CADA golpe (70 % antes del Muro, 100 % despues),
  las rapidas pegaban cuatro veces por segundo, la Quicksilver Fang lanzaba dos tajos completos por
  golpe y las Soulforged una media luna a dano completo en cada golpe: de 1,6x a 5,1x el DPS de una
  espada de vanilla de su etapa (la Quicksilver, 5,1x). Los topes por golpe de
  `SwordsmanHardmodeArsenal` no lo veian: el exceso era la velocidad. Los enemigos de Eternia tienen
  algo mas de vida (+10-30 % los comunes), no tanto.
- Arreglo: `SlashCadencePlayer` -- el tajo de cualquier espada (y la media luna de las Soulforged)
  sale como mucho una vez cada 30 ticks; una espada lenta no cambia. Los dos colmillos de la
  Quicksilver, 60 % cada uno. Danos: Serrated Iron Blade 11/17 -> 9/19, Silverlight Rapier 16/14 ->
  10/16, Hunter's Warblade 20 -> 15, Dread Reaver 22 -> 19, Corruptor's Ripper 22/15 -> 16/18,
  Bonewarden Sabre 24 -> 19, Revenite Cleaver 25 -> 22, Molten Gutripper 27 -> 25, Soulforged Sabre
  46/18 -> 30/20, Bloodletter Blade 42/21 -> 30/24, Quicksilver Fang 44/14 -> 32/18, Sanguine Cleaver
  56 -> 48, Soulforged Greatsaber 92/16 -> 70/20. Todas quedan entre 1,5x y 1,7x su etapa de vanilla,
  tajo incluido; el crecimiento RPG va encima. Puños, escudos y armas de otras clases, sin tocar
  (el feedback habla de espadas y el dueño las ajusto en vivo); quedan medidas para revisar.
- Test nuevo `SwordDpsSourceSmokeTest`: 17 espadas, DPS con el tajo a su cadencia <= 1,7x la
  referencia de vanilla de su etapa; la cadencia y los 60 % fijados (6 pines, cada uno verificado
  rompiendolo; con los numeros viejos la Silverlight saldria 2,76x). `SwordsmanHardmodeArsenal`: la
  linea sube desde los 30 de la Bloodletter. Guias (espanol e ingles) con los numeros nuevos y la
  regla del tajo; la Greatsaber ya no es "la mayor DPS hasta el Exsanguinator".
- Una linea en la 0.5 de las dos descripciones y de `changelog.txt`.
- AVISADO en el Discord (el dueño: "cuando ya este checado y arreglado avisalo"): respuesta a goober
  en su post de `#suggestions` con los cambios y etiqueta Planned (`tag` usa ahora las etiquetas del
  foro del propio post). Las guias del Discord se sincronizaron con los numeros nuevos; la primera
  pasada choco con el limite de ediciones de Discord (reeditaba los 93 mensajes), asi que `guides`
  lee cada post de una vez y solo edita lo que cambio (12 ediciones) y `Invoke-Discord` reintenta
  hasta 8 veces. Un tropiezo propio: el test nuevo se escribio sobre `WeaponBalanceSourceSmokeTest`
  (ya existia, con las recompensas de promocion); se restauro y el nuevo es `SwordDpsSourceSmokeTest`.

## 2026-09-24 - Discord: las clases y los niveles de Patreon, por separado en la lista de miembros

- El dueño: "podriamos irnos ahora al discord los roles que tengo los puedes hacer q se dividan".
  En Discord eso es "mostrar a los miembros del rol por separado" (hoist). Antes solo Admin, el bot
  y Patron. Ahora tambien Warrior, Mage, Ranger, Summoner y Awakened/Ascended/Eternal Soul: la lista
  de miembros enseña quien juega que; un miembro sale bajo el mas alto de sus roles. Los avisos
  (Release Pings, Playtester) no, que no son identidad.
- `community` mantiene al dia eso, y solo eso, de un rol que ya existe (su nombre y su color son
  del dueño): el ensayo dice "will be listed apart" y el `-Yes` hace un PATCH de `hoist`. Pines
  nuevos: un rol existente solo cambia en `hoist`; nunca permisos, color ni nombre (verificados
  rompiendolos). Aplicado y comprobado con `status -All`.

## 2026-09-24 - Libreria de particulas propia y Census: el Eternal en la lista de NPC

- El dueño: "si el census y alguna forma de generar nuestra libreria de particulas?".
- **Census** (Town NPC Checklist, 2,6 millones de jugadores): lee `<NPC>.Census.SpawnCondition`.
  El Eternal lleva la suya en `en-US.hjson` ("Always -- and arrives beside anyone who has no Soul
  yet": `CanTownNPCSpawn` siempre, y `EternalNPCSystem` lo trae junto a quien no tiene Alma). Solo
  esa linea entro al commit; las que tModLoader anadio solo a la copia de trabajo se quedan fuera.
  Sin dependencia. Test `CensusSupportSourceSmokeTest` (acepta la forma en bloque y la plana).
- **Libreria de particulas** (`Content/Particles/`, ver `docs/particles.md`): `Particle` (base;
  `Snap` a la rejilla de 2x2), `ParticleSystem` (tope de 2 500; nada en servidor dedicado ni
  paquetes; se mueven en `PostUpdateDusts` y se dibujan tras `Main.DrawDust` -- que cierra su
  propio lote, comprobado leyendo el IL de tModLoader con un programa .NET -- con el zoom del
  juego, primero la pintura y luego la luz aditiva, muestreo `PointClamp`; se limpian al cerrar el
  mundo), `CoreParticles` (pixel, chispa, brillo, anillo, humo; sprites escalados solo por pasos
  enteros), `ParticleBursts` (Flash, Ring, Sparks, Motes, Puff). Sprites `Glow` y `Smoke` generados
  por `tools/gen_particles.ps1` a 2x2 (el test de escala de pixel los cuenta: 648 PNG).
- Primer uso: la apertura de la Sobrecarga Arcana. El anillo de 36 dust paso a un anillo de pixeles
  de luz (12 a 190 px en 28 ticks, dos filas), con un destello y 30 chispas; al cerrarse, motas que
  suben. Una simulacion cuadro a cuadro (misma logica, en la carpeta temporal) mostro chispas cortas:
  arrastre 0,9 -> 0,92 y velocidad 10 -> 13.
- Compilado aqui con `dotnet build` (0 errores). Test `ParticleSystemSourceSmokeTest` (14 pines) y
  el de Census (2), cada pin verificado rompiendolo. Una linea en la 0.5 de las dos descripciones y
  de `changelog.txt`.

## 2026-09-24 - Colores de dano propios: cada clase con el color de su Alma, sin depender de otro mod

- Tras buscar librerias del Workshop, el dueño: "mejor creamos un colored damage types nosotros para
  el mod sin tener dependencia". Eternia pinta sola el numero de cada golpe y la linea de dano del
  tooltip con el color del Alma de su clase: Guerrero rojo-naranja, Ranger verde, Mago azul,
  Invocador morado (la familia de `SoulUI.GetSoulColor`) y los escudos en el dorado del Guardian; un
  critico, en el tono mas hondo (como `DamagedHostileCrit` en vanilla). Una clase que no es de
  ninguna Alma (Generic, Throwing, el Rogue de Calamity, Bardo, Clicker) conserva los colores de
  vanilla. Los latigos son de Invocador: su clase propia se mira antes que "cuenta como melee".
- Como: `DamageColors` (la paleta y a que Alma pertenece una clase), `DamageColorSystem` (dos hooks:
  `On_NPC.StrikeNPC` recuerda la clase del golpe mientras dura -- con `finally`, aunque lance -- y
  `On_CombatText.NewText` cambia el color solo del numero de ese golpe; nunca un tick de dano en el
  tiempo, una cura ni el dano del jugador) y `DamageColorGlobalItem` (la linea "Damage" del
  tooltip). La documentacion de tModLoader confirma que `StrikeNPC(HitInfo)` crea el numero el
  mismo. Cada cliente pinta cada golpe que muestra, asi que en multijugador los golpes de los demas
  tambien salen de color. Nada en un servidor dedicado. Si el jugador carga Colored Damage Types,
  Eternia no pinta nada (manda ese mod); build.txt no lo nombra.
- Compilado aqui con `dotnet build` (0 errores): los hooks existen con esos nombres.
- Test nuevo `DamageColorsSourceSmokeTest` (11 pines, cada uno verificado rompiendolo). Una linea en
  la 0.5 de las dos descripciones y de `changelog.txt`.

## 2026-09-23 - Noticias en el Discord: el comando `post` y el adelanto del Mago del Infinito

- El dueño pidio un primer post para `#mod-news` (donde cae la invitacion publica y estaba vacio):
  un adelanto del Mago del Infinito con imagenes. `tools/discord.ps1` gana `post -To <canal>
  -File <texto> [-Attach imagenes] [-Yes]`: un mensaje (texto UTF-8; "{#nombre}" enlaza un canal)
  con imagenes a cualquier canal, en seco primero; en un canal de anuncios tambien sale a los
  servidores que lo siguen. `Invoke-Discord` sube archivos como multipart (payload_json y
  files[n], armado a mano: Windows PowerShell 5.1 no tiene -Form) con la misma cabecera, asi que el
  token sigue usandose en un solo sitio. `Expand-ChannelMentions` pasa a ser comun (community lo
  usa). Parametros nuevos `-To` y `-Attach` (el test prohibe variables con su nombre; el pin cazo
  un `$text =` dentro de una funcion, renombrado).
- La imagen (`docs/discord-posts/2026-09-23-infinity-mage-preview.png`, 1280x1000): los tres sets
  PUESTOS -- las texturas del repo sobre la piel, los ojos y el pelo del juego (frame 0, en el
  orden del juego; pelo de sombrero bajo el Manaweave, pelo entero bajo las coronas), a 6x -- mas
  las ocho armas con su firma y la familia de accesorios, cada sprite tal cual sale de `Content\`.
  El texto, en `docs/discord-posts/2026-09-23-infinity-mage-preview.md`.
- `docs/discord.md`: el flujo de una version (verificar el `.tmod`, anunciar con aviso solo a
  Release Pings) y el de las noticias.
- PUBLICADO con el "lo que ya tenemos lo puedes subir?" del dueño. El primer intento dio 403:
  `#mod-news` niega escribir a @everyone, el bot incluido (lo mismo que `#announcements` en
  `setup`). `post` ahora lo ve en el ensayo y, tras el `-Yes`, le da al bot un permiso propio en ese
  canal (enviar, enlaces, adjuntos) antes de publicar; nada mas cambia. El post quedo con su imagen
  (mensaje 1552435257700122654).

## 2026-09-23 - La comunidad del Discord: canales, roles (clases, avisos, Patreon) y bienvenida

- El dueño: "en community agregale cosas para que el server se sienta mas vivo y tambien agrega
  roles para luego en un futuro meter patreon". `status -All` (nuevo, solo lectura) enseño el
  servidor: 2 miembros, la categoria **💬 COMMUNITY** vacia, ningun canal para charlar, solo el rol
  Admin, sin bienvenida, sin selector de roles, sin emojis, y `#rules` (las reglas del dueño) con
  escritura abierta a todos.
- Comando nuevo `community` (en seco; `-Yes` lo hace, y se puede repetir): en COMMUNITY,
  `#general` (bienvenida fijada; los "X se unio"), `#showcase`, `#builds` (foro: etiquetas de clase
  y etapa, plantilla fijada), `#suggestions` (foro con 👍 por defecto; Planned/Added solo
  moderadores), `#multiplayer` y `#patron-lounge` oculto. Roles sin ningun permiso: Warrior, Mage,
  Ranger, Summoner con los colores del juego (`SoulUI.GetSoulColor`), Release Pings y Playtester
  (avisos opcionales) y los de Patreon (Awakened/Ascended/Eternal Soul en bronce, plata y oro, y
  Patron, listado aparte), ordenados bajo el rol del bot. `#rules` a solo lectura sin tocar su
  texto; `#bug-reports` manda las ideas a `#suggestions` (descripcion y READ FIRST en su sitio).
- Lo que son ajustes del servidor -- Channels & Roles (dos preguntas opcionales que reparten los
  roles), la pantalla de bienvenida y los mensajes de entrada -- pide **Manage Server**; los
  emojis (las almas de clase, el alma vacia, el Eternal y Prototype-01, ampliados sin suavizar a
  128x128) piden **Create Expressions**. La tabla de permisos suma esos dos, **Mention Everyone**
  (solo para mencionar @Release Pings en `announce`: `allowed_mentions` nombra ese rol y nada mas)
  y **Pin Messages** (fijar la bienvenida). El dueño reautoriza con el enlace de `invite`; sin eso,
  `community` hace el resto y lo dice.
- `reports` lee tambien `#suggestions` y salta los posts fijados; `announce` menciona
  @Release Pings si existe.
- Test (`DiscordToolSourceSmokeTest`): `community` va detras del ensayo; la herramienta no borra
  nada (ningun `DELETE`); cada rol se crea con permisos "0"; `#patron-lounge` niega la vista a
  @everyone; un anuncio solo menciona el rol opcional; nunca se parsean everyone/here.
- APLICADO el mismo dia. El dueño reautorizo el bot y dijo "haz todo lo necesario para que el
  servidor este completo para mi comunidad": `community -Yes` creo los seis canales, los diez
  roles (en orden bajo el del bot), los siete emojis, encendio Channels & Roles (2 preguntas, 11
  canales por defecto), los mensajes de entrada, la descripcion y AutoMod ("Block suspected spam"
  y "Block slurs and sexual content"; se quedo el "Block Mention Spam" de Community -- solo
  bloquean el mensaje, pin nuevo), dejo `#rules` de solo lectura y fijo la bienvenida y la
  plantilla de builds. Para "completo" tambien: las categorias en ingles con emoji como las del
  dueño ("Canales de voz" -> 🔊 VOICE, al final; ETERNIA -> ⚔️ ETERNIA, y `setup` la busca por su
  id guardado) y los canales de COMMUNITY en orden, `#general` arriba. Un fallo y su arreglo: la
  pantalla de bienvenida no admite foros ("Invalid channel for welcome channel"): ahora lleva
  `#rules`, `#general`, `#showcase`, `#multiplayer` y `#announcements`. La segunda pasada no
  duplico nada. La invitacion publica no caduca (cae en `#mod-news`, vacio).

## 2026-09-23 - Las guias del Discord, en ingles

- El dueño: "mejor haz que las guias sean en ingles". Las cuatro guias de subclase (Espadachin,
  Peleador, Guardian, Mago del Infinito) estan traducidas en `docs/en/`, enteras: las mismas
  secciones, tablas y numeros. Los originales en español siguen en `docs/`; la de progresion ya era
  inglesa.
- `tools/discord.ps1`: `$Guides` publica las de `docs/en/`, con titulos sin "(Spanish)". Un post se
  reconoce por el nombre del archivo, asi que `guides -Yes` EDITO los cinco posts en su sitio (10,
  19, 20, 24 y 20 mensajes; el ultimo del Espadachin y del Peleador quedo "(end of the guide)", y
  Discord deja su aviso de "cambio el titulo" en cada post renombrado). Los enlaces y el pie
  "Source" apuntan a la carpeta de cada guia. `guides` tambien pone al dia la descripcion de
  `#guides` y la linea de guias del READ FIRST (decian que las guias eran en español): solo si
  cambian, y el ensayo lo enseña antes.
- Las guias inglesas dan la ruta real de las teclas (`Settings → Controls → Keybindings → Mod
  Controls`, la de `FirstSteps.KeybindsPath`); las españolas dicen "Esc → Controles". Y los avisos
  del Espadachin, como los escribe el juego: `CRIMSON EXECUTION!` (sin "¡") y `NOTHING IN RANGE`
  desde Plantera.
- Tablas a Discord: una primera celda con negrita dentro va en negrita entera ("**a **b****"
  enseñaba los asteriscos; pasaba en la Guardia y en el Rastro).
- Descripciones, `changelog.txt` y README: las guias estan en ingles, en `#guides` y en GitHub
  (`docs/en/`), con una linea en el CHANGELOG de la 0.5.
- Tests: `DiscordToolSourceSmokeTest` (las guias publicadas existen, ninguna es un original en
  español, ningun titulo ni texto dice Spanish, y `guides` mantiene la descripcion y el READ FIRST)
  y `ModMetadataSourceSmokeTest` (cada guia de subclase tiene su traduccion, con las mismas
  secciones `##` y las mismas filas de tabla -- una guia cambiada en un idioma y no en el otro
  salta --, y el README las enlaza). Cada pin, verificado rompiendolo.
- `tools/discord.ps1` necesita red: en la sesion de Claude Code se corre fuera del sandbox.

## 2026-09-23 - El Discord montado: canales, foro de reportes y las guias publicadas en #guides

- El dueño creo el bot (**Eternalbot**), guardo el token en `%USERPROFILE%\.eternia\` (nunca en el
  chat), lo autorizo en **Eternia Mod Discord** y activo Comunidad. Con su "agrega todo lo
  necesario tambien agrega las guias que llevamos en el discord", `setup -Yes` creo la categoria
  ETERNIA con `#bug-reports` (foro, etiquetas, READ FIRST fijado, etiqueta obligatoria), `#guides`
  y `#dev-log` (webhook de GitHub; su URL al portapapeles). El `#announcements` que ya habia (del
  asistente de Comunidad) se dejo donde estaba; `setup` solo le da al bot permiso para publicar
  (un canal de solo lectura niega a todos, el bot incluido).
- `#guides`: foro de solo lectura (nadie mas abre posts ni responde), etiquetas Getting started,
  Warrior, Mage, In progress. Comando nuevo `guides`: convierte cada `docs/*-guide.md` al formato de
  Discord y lo publica, un post por guia -- une los parrafos (las guias estan cortadas a unas 100
  columnas y Discord respeta cada salto de linea), las tablas pasan a viñetas (Discord no dibuja
  tablas: primera celda en negrita, el resto tras una raya, columnas separadas por " | " y
  nombradas si la tabla tiene tres o mas), cada seccion "##" es un mensaje (max. 1 900 de 2 000
  caracteres), los h4 a negrita, los enlaces a otras guias a GitHub y un pie "-# Source". Una guia
  ya publicada se EDITA en su sitio (mensajes reutilizados, nunca borrados; si encoge, los
  sobrantes quedan "(end of the guide)"); el ensayo deja cada post en
  `%USERPROFILE%\.eternia\guides-preview\`. Publicadas: progresion (fijada; 10 mensajes),
  Espadachin 20, Peleador 21, Guardian 24, Mago del Infinito 20.
- Dos fallos encontrados al publicar: (1) `$thread = <el post nuevo>` escribia en el parametro
  `-Thread` (los nombres de PowerShell no distinguen mayusculas y el parametro es [string]): el
  post se volvia texto, perdia su id y la primera guia quedo a medias; renombrado a `$newPost`, el
  post a medias se ADOPTO en el estado y se completo editandolo (sin duplicado), y el test prohibe
  variables con nombre de parametro. (2) Un `-match` dentro de otro pisaba `$Matches` al unir las
  citas; se guarda el texto antes. Y el test normaliza CRLF (un checkout de git lo trae).
- Tambien: `reply` y las guias no mencionan a nadie (`allowed_mentions` vacio). `reports` funciona
  (0 reportes todavia).

## 2026-09-23 - El Discord manejado desde el repo: tools/discord.ps1 y el bot del dueño

- Dueño: "hay alguna forma de que puedas meterte al discord y configurarlo? asi cuando haya un
  cambio o algo asi avises o haya tickets de reportes los pueda ver mas facil" y "quiero que tu
  puedas manejarlo y me lo dejes mas facil a mi". No hay conector de Discord (buscado en el
  registro de conectores), asi que: un BOT que el dueño crea una vez + `tools/discord.ps1`, que
  habla con la API REST de Discord (v10) desde PowerShell 5.1 sin dependencias.
- Comandos: `status`, `invite` (el enlace para añadir el bot: pide gestionar canales, hilos,
  mensajes, webhooks y roles, leer y escribir -- permisos 292863208528, NUNCA Administrador),
  `setup` (categoria ETERNIA: #announcements de solo lectura, #bug-reports como FORO con
  etiquetas Bug/Crash/Balance/Suggestion/Fixed -- Fixed solo la ponen moderadores --, etiqueta
  obligatoria, reglas y un post fijado READ FIRST en ingles, y #dev-log de solo lectura con un
  webhook de GitHub cuya URL va al portapapeles), `reports` (el foro, lo nuevo marcado [NEW]
  desde la ultima revision), `read` (un reporte con sus respuestas), `announce` (changelog.txt a
  #announcements, con el enlace del Workshop, y crosspost), `reply` y `tag`.
- Reglas: todo lo que CAMBIA el servidor es EN SECO sin `-Yes` (imprime lo que haria); Claude lo
  enseña y solo pasa -Yes con el "si" del dueño. El token se lee de
  `%USERPROFILE%\.eternia\discord-token.txt` o de ETERNIA_DISCORD_TOKEN, nunca del repo, y solo
  va a la cabecera Authorization; el estado (ids y la ultima revision) en
  `%USERPROFILE%\.eternia\discord.json`. Respuestas decodificadas como UTF-8 a mano (PS 5.1
  adivina Latin-1 sin charset), 429 respetado. El script es ASCII (PS 5.1 lee sin BOM como ANSI;
  los emoji salen de ConvertFromUtf32). Vive en tools\ (buildIgnore: nunca entra al .tmod).
- `docs/discord.md`: los pasos del dueño (crear la aplicacion y el bot, activar Message Content
  Intent, guardar el token en el archivo, autorizar el enlace, activar Comunidad), el dia a dia
  ("revisa el Discord", "publique la 0.X") y las reglas.
- Test nuevo: DiscordToolSourceSmokeTest (parsea y es ASCII; el token solo se lee y solo va a la
  cabecera; setup/announce/reply/tag paran en seco antes de escribir; status/invite/reports/read
  no escriben; sin Administrador; la URL del webhook solo al portapapeles; tools\ fuera del
  .tmod). Rotos: announce sin la puerta, el token impreso, Administrador en la tabla, la URL del
  webhook en pantalla y reports escribiendo: los cinco atrapados.
- Sin probar contra Discord todavia: falta el token del dueño.

## 2026-09-23 - El Discord en las descripciones; el Mago del Infinito "jugable, aun en balance"; changelog.txt como notas de la subida

- Dueño: "en la descripcion puedes agregar este link que es el del grupo del discord
  https://discord.gg/FSdekkxq6Y y tambien para subir la 0.4 diciendo que el mago del infinito
  todavia esta en balance pero ya pueden jugarlo, todo en ingles obvio".
- DISCORD: una seccion propia en la pagina del Workshop (tras GUIDES), una linea en la
  descripcion del juego, y en el README (donde se dice como reportar).
- El MAGO DEL INFINITO sigue EN PROGRESO en ReleaseState (no esta terminado: falta jugarlo),
  pero las dos descripciones lo dicen claro dentro de IN PROGRESS: es el mas avanzado, su pase
  esta entero, se puede jugar ya y sus numeros todavia se estan balanceando. El bullet 0.5 dice
  "playable now, still being balanced" (decia "in progress until played"). La regla del test de
  ReleaseState se respeta: todo lo no terminado sigue nombrado en la linea IN PROGRESS.
- La subida es la **0.5**, no la 0.4: la 0.4 ya esta en Steam con otro build (bb837f0), y dos
  builds con el mismo numero no se pueden distinguir.
- `changelog.txt` (nuevo, en la raiz): tModLoader lo lee al publicar -- el literal esta en su
  DLL entre las propiedades de publicacion (displayname, author, homepage, description,
  changelog) -- y lo sube como NOTAS DE CAMBIO del Workshop. Lleva la 0.5 en ingles: el arreglo
  del arbol del Mago primero, el Guardian terminado, las rutas del Mago, el Mago del Infinito
  "you can play it now, but it is still being balanced", el reembolso de nodos, y el Discord.
- Test: ModMetadata exige la invitacion en las dos descripciones y que changelog.txt exista,
  abra con la version actual y cierre con el Discord. Rotos: las notas con la version vieja y
  la descripcion sin la invitacion: atrapados.

## 2026-09-23 - La 0.4 subida es bb837f0 (sin el arreglo del arbol del Mago): se abre la 0.5; la guia del Mago del Infinito; el pozo solo baja en silencio

- VERIFICADO al preparar los textos: la copia del Workshop (D:\Steam\...\3801748753\2026.7\
  Eternia.tmod, 628 archivos, bajada el 19-09 a las 16:13) es "Eternia 0.4" y su description.txt
  empaquetado es IDENTICO al de **bb837f0** (09-19 10:54, "The menu key was M"). En la DLL subida
  estan FightReportPlayer y BossChecklistSupport (la lista de seis puntos) pero NO
  `PathNodeName`, `GuardedDraw` ni el literal "Grandmaster": **el arreglo del crash del arbol del
  Mago (bd09805) NO se subio**. La 0.4 publicada sigue teniendo el error que reporto elitehunter912
  ("i cannot spend passive points, the mouse disappears") para CUALQUIER Mago. Tampoco llevo el
  Guardian terminado (513be96), el arbol del Mago en rutas ni nada del Mago del Infinito.
- Regla (docs/decision-log.md, 17-09): una version la cierra el .tmod SUBIDO, no los commits. Asi
  que la 0.4 esta CERRADA en bb837f0 y:
  - build.txt -> **0.5**; ambas descripciones "STATE OF THE MOD (0.5)".
  - description.txt: la linea 0.4 es otra vez EXACTAMENTE la que se subio (sacada de
    `git show bb837f0:description.txt`); una linea 0.5 nueva lleva lo demas.
  - description_workshop.txt: bloque 0.5 (el crash del arbol del Mago -- primero, porque es lo
    que la gente tiene roto --, el Guardian terminado, las cuatro rutas del Mago y las dieciocho
    subclases, el Mago del Infinito, el reembolso de nodos de camino) y la 0.4 colapsada a un
    resumen "Full notes on GitHub" como la 0.3. El texto baja a 6 344 caracteres.
  - GUIDES en ambas y el README: la guia del Mago del Infinito.
- **El pozo solo baja en silencio** (arreglo al escribir la guia): bajaba 0,12 por tick SIEMPRE,
  lanzando o no, y un arma lenta y pesada perdia casi todo lo que echaba (un Razorblade Typhoon:
  ~36 s para llenarlo). Ahora un hechizo pagado reinicia `ticksSinceCast` y el pozo solo baja tras
  `InfinityOverflow.DecayGraceTicks` = 90 ticks (1,5 s) sin lanzar; mientras lanzas, no baja.
  Water Bolt ~5 s, Razorblade Typhoon ~10 s. Test ampliado; roto (el hechizo sin reiniciar el
  contador): atrapado.
- El WELLSPRING TOME pedia un Libro, que solo esta en las estanterias de la Mazmorra (despues de
  Skeletron): no encajaba en su etapa. Ahora 12 infernal + 8 obsidiana + 10 estrellas.
- `docs/infinity-mage-guide.md`: las 14 secciones de las otras guias (que eres, como te
  conviertes, la tecla, el pozo, la Sobrecarga y el eco, los tres niveles, el arbol con sus 20
  nodos y costes -- 89 en total --, stats, el arsenal por etapa, la escalera de armaduras y la
  familia de accesorios, el bucle de combate, errores comunes, y jefe a jefe en pre-HM y HM).
  Estado: pase hecho, EN PROGRESO hasta que se juegue.
- Corregido en esta misma bitacora: "86 puntos" hasta Perpetuum eran 89 (19 + 62 + 8).

## 2026-09-23 - El arsenal del Infinito: ocho armas de mana puro, cada una con su firma

- El Elementalista tiene 14 bastones y el Mago Maldito 11; el Mago del Infinito -- el Mago de
  siempre, mejorado -- no tenia ninguna: su escalera era "cualquier baston vanilla". Lo sigue
  siendo (el pozo y el eco funcionan con todo), pero ahora tiene OCHO armas de mana puro, una por
  etapa, cada una arma magica normal para cualquiera (sin candado de subclase) con una FIRMA en
  su tooltip (el patron de los escudos) que rinde mas dentro del pozo:
    1. MANA SPARK (12, blanca; madera + 3 estrellas) -- KINDLE: cada quinto lanzamiento gratis.
    2. STARLIT WAND (22, azul; estrellas + zafiros) -- STAR TITHE: cada muerte devuelve 10 de
       mana (Mago del Infinito: y 4 de Overflow).
    3. WELLSPRING TOME (42, naranja; libro + infernal + estrellas) -- OVERFILL: lanzado con el
       mana lleno (o con el pozo rebosando) atraviesa dos enemigos mas.
    4. ARCANE SIPHON (58, rojo claro; almas de luz y noche + cristal) -- SIPHON: cada golpe
       devuelve 2 de mana (y 1 de Overflow); golpea a dos.
    5. RECURSION SCEPTER (66, rosa; Hallowed + almas de vista) -- RECURSION: el rayo que mata se
       parte en dos esquirlas que buscan (tres con el pozo rebosando); no se vuelven a partir.
    6. LOOPSTAFF (82, lima; clorofita + ectoplasma) -- LOOP: el rayo va y VUELVE atravesando a
       los enemigos (golpea en los dos pasos); atrapado, devuelve la mitad de su mana.
    7. BOUNDLESS ORB (96, amarillo; espectral + Nullsteel) -- SINGULARITY: cada sexto
       lanzamiento suelta una singularidad que arrastra y revienta por el triple (cada tercero
       durante la Sobrecarga).
    8. CODEX OF THE INFINITE (84 x3, rojo; luminita + nebulosa) -- PERPETUAL: tres rayos en
       abanico; durante la Sobrecarga su eco lleva el hechizo ENTERO, no un tercio.
- Un proyectil para todo el arsenal (ManaBolt, etiquetado por firma en ai[0], un dardo casi
  blanco teñido por firma) y la singularidad (ManaSingularity). Reglas: la forma de cada firma
  se fija en el PRIMER TICK de cada cliente (OnSpawn solo corre donde se lanzo); un ECO golpea
  pero NUNCA PAGA (ni diezmo, ni sifon, ni reembolso: la economia se duplicaria); el mana y el
  Overflow se mueven solo en el cliente del dueño; la singularidad arrastra NPCs solo donde se
  simulan (servidor o un jugador), nunca a jefes, nunca golpea por contacto y revienta desde el
  dueño. El pozo se alimenta por `FeedOverflow` (sellado bajo la Sobrecarga, con los
  multiplicadores del arbol). El eco pregunta al arma cuanto lleva (`EchoFractionFor`).
- Sprites: iconos por gen_items (una vara, una varita con estrella, dos libros, dos bastones,
  un cetro, un orbe); los libros del Infinito llevan una lemniscata en vez de la calavera que el
  generador daba a todo "Codex". El INFINITY TOME (la recompensa de promocion) por fin tiene arte
  propio (usaba el del Cursed Apprentice Tome). Proyectiles por gen_bolts. Nombres en el hjson,
  proyectiles incluidos (para que tML no los añada solo).
- Trampa encontrada: las claves de paleta del generador estan en dos tablas (materiales, que se
  miran primero, y sustantivos); puesta entre los sustantivos, "ManaSpark" perdia contra el
  material "Spark" y salia gemela del Spark Rod -- que a su vez cambiaba de tono por la regla
  anti-duplicados. Las claves del arsenal van en MATERIALES (el test lo exige).
- Test nuevo: InfinityArsenalSourceSmokeTest (escalera de daño y rareza que solo sube, estacion
  por etapa, cada firma nombrada, descrita Y hecha, el pozo alimentado por la mecanica, el eco
  que no paga, la forma en el primer tick, la singularidad, sprites, nombres, el tomo con arte
  propio, las claves en materiales). Rotos: el eco pagando el diezmo, el overfill leyendo el
  mana despues de pagar, la singularidad arrastrando en un cliente, el Loopstaff por debajo del
  Siphon y la clave de nuevo entre los sustantivos: los cinco atrapados. Suite 165/165.

## 2026-09-23 - La familia del pozo: Starwell Charm, Siphon Ring, Overload Core, Infinity Loop, Boundless Covenant

- El Mago del Infinito no tenia ni un accesorio propio. Ahora tiene una FAMILIA que se funde,
  el espejo de la del escudo, la del Rastro Carmesi y la del Combo:

      Starwell Charm ─┬─ Siphon Ring ────┐
                      └─ Overload Core ──┴─ Infinity Loop ─┐
      Eternal Grimoire ─────────────────────────────────────┴─ Boundless Covenant

  - STARWELL CHARM (Cristal de Mana + 10 Estrellas Caidas, yunque; pre-HM): +20 mana, 5%
    menos coste -- poder de Mago normal que funciona antes de que existan las subclases -- y,
    ya Mago del Infinito, el pozo baja 15% mas lento.
  - SIPHON RING (Charm + 10 Almas de Luz + 8 Fragmentos de Cristal): la mitad del POZO -- lo
    del Charm y el pozo se llena 25% mas rapido; +20 mana mas.
  - OVERLOAD CORE (Charm + Emblema de Hechicero + 10 Almas de Noche): la mitad de la
    SOBRECARGA -- lo del Charm, +6% daño magico, la Sobrecarga dura 20% mas y el eco lleva 10%
    mas.
  - INFINITY LOOP (Ring + Core + 10 Ectoplasma; post-Plantera): los dos en un hueco (el Charm
    contado UNA vez) y lo que ninguno tenia: sobrevive un 15% mas del pozo a la Sobrecarga (el
    primer objeto que tira de AccOverloadKeep).
  - BOUNDLESS COVENANT (Loop + Eternal Grimoire + 8 barras lunares, Manipulador Antiguo;
    post-Moon Lord): toda la familia Y el capstone del Mago en un dedo -- +20% magia, +100
    mana, todos los ganchos del pozo y la Sobrecarga, los regalos del Grimorio a los otros
    Magos (cambio de elemento y Surge, Corrupcion base, el peaje de los no muertos) para que
    siga siendo EL capstone sea cual sea tu subclase -- y lo suyo: la Sobrecarga pega 10% mas.
  - El ETERNAL GRIMOIRE (capstone del Mago) servia a tres mecanicas; ahora a las cuatro: el
    pozo pesa 5% mas sobre cada hechizo. Y entra en la familia (lo absorbe el Covenant).
  - Regla de la familia (WellFamily): una pieza combinada no se equipa junto a lo que absorbio,
    en las dos direcciones.
- Iconos (gen_items): colgante morado con estrella dorada, anillo que bebe, nucleo azul, el
  Loop como piedra tallada (la regla del Wardstone) y el Covenant como el pozo sellado en un
  frasco (la corona del generador es de oro fijo y ya es del Invocador). Nombres y tooltips en
  el hjson (solo lo nuestro en stage; las lineas de tML fuera).
- Test nuevo: WellFamilySourceSmokeTest (las partes, las sumas con el Charm contado una vez, lo
  propio de cada combinado, la copia del Grimorio en el Covenant, recetas por etapa, absorcion
  en las dos direcciones y los seis miembros enrutados, sprites, paletas, formas y nombres).
  Rotos: el Loop contando el Charm dos veces, el Covenant sin rechazar el Grimorio, el Grimorio
  fuera de la familia y el Covenant sin su regalo: los cuatro atrapados. Suite 164/164.

## 2026-09-23 - La escalera de armaduras del Mago del Infinito: Manaweave, Everflow, Boundless

- El Mago del Infinito tenia un solo set (Everflow, Hallowed). Ahora es una escalera de tres,
  como la del Escudero, y cada peldaño toca una MITAD DISTINTA del bucle por los ganchos de la
  mecanica, siempre detras de `IsActiveInfinityMage()` (las piezas dan poder de Mago normal a
  cualquiera; solo el bonus de set es de la subclase):
    1. MANAWEAVE (Adamantita/Titanio + Almas de Noche; rosa; desde que entras a Hardmode) --
       EL POZO: Overflow sube 20% mas rapido y baja 20% mas lento. No toca la Sobrecarga: un
       Mago del Infinito recien promovido vive en el pozo (la Sobrecarga quema todo y bloquea
       10 s). Piezas: +6% magia +40 mana / +9% magia +regen / +20 mana +6% velocidad.
    2. EVERFLOW (sin cambios, Hallowed) -- EL BORDE: con el pozo rebosando, -20% coste y +12%
       daño. Ahora lee `mage.Brimming` (la definicion unica del 90%).
    3. BOUNDLESS (Spectre + Nullsteel + Almas de Poder; cian; desde Golem, el peldaño de
       Rampart y Carnifex) -- LA SOBRECARGA: dura 25% mas, pega 10% mas y conserva un cuarto
       mas del pozo (a nivel Plantera: sales de una Sobrecarga con tres cuartos de pozo).
       Piezas: +12% magia +60 mana / +16% magia +regen alta / +8% crit +10% velocidad.
- El aspecto (la regla del Peleador "una escalera se ve como escalera"): MANAWEAVE lleva el
  SOMBRERO DE MAGO -- la silueta del Wizard Hat vanilla, porque esta subclase ES el Mago de
  siempre, mejorado -- morado con una runa dorada en la cinta (familia nueva `wizardhat` en
  gen_armor; el objeto es ManaweaveHat con DrawHatHair, como dibuja vanilla sus sombreros).
  EVERFLOW la diadema teal. BOUNDLESS la diadema bajo un HALO (opcion nueva `halo`: el pozo
  llevado como aureola), azul-blanco luminoso, con capa. De oscuro a luminoso.
- Tests: SubclassArmor mete la escalera del Mago del Infinito en la regla de escaleras (dos de
  tres familias distintas y pintadas aparte, par a par), "ningun set de Mago comparte casco",
  y los bonus de set con su puerta; ArmorSpriteQuality pasa a 93 iconos / 31 sets. Rotos:
  Boundless sin la puerta, Manaweave pintado como Everflow, Boundless con la diadema y el manto
  de Everflow, el sombrero dibujado como diadema: los cuatro atrapados. (Un primer intento con
  acento blanco puro dejo la corona en 3 tonos -- la rampa A0/A/A1 colapsa en blanco -- y el
  test de calidad lo cazo.)

## 2026-09-23 - La rama Infinity llega hasta la keystone, y PERPETUUM sustituye a Endless Well

- La rama Infinity eran 8 nodos escritos y 11 nodos de camino generados: NADA de la mitad de
  atras tocaba el pozo sobre el que vive la subclase. Ahora son 19 escritos + keystone, como
  Bleed, Combo y Defensa. Cada nodo nuevo da su parte de Mago normal (EterniaStatsPlayer) Y una
  vuelta del bucle al Mago del Infinito promovido (InfinityMagePlayer los lee por nombre, como
  GuardianPlayer lee los de Defensa):
    Spellweaver (4)     +3% daño magico    - el pozo se llena 15% mas rapido
    Deep Reservoir (4)  +20 mana           - el pozo baja 20% mas lento
    Font of Power (5)   +8% daño magico
    Surging Well (5)    +3 regen de mana   - con medio pozo o mas, +10% daño magico
    Arcane Momentum (5) +4% eficiencia     - al borde, +5 regen de mana
    Long Burn (6)       +20 mana           - la Sobrecarga dura 25% mas
    Overcharge (6)      +5% daño magico    - la Sobrecarga pega 10% mas
    Twin Cast (6)       +4% crit magico    - el eco de la Sobrecarga lleva 15% mas
    Wellspring (7)      +30 mana           - el pozo se llena 15% mas rapido
    Residual Charge (7) +5% eficiencia     - sobrevive un cuarto mas del pozo a la Sobrecarga
    Second Wind (7)     +4 regen de mana   - al cerrarse la Sobrecarga devuelve 100 de mana
  La escalera de coste solo sube (1 1 2 2 3 3 3 4 | 4 4 5 5 5 6 6 6 7 7 7) y la keystone cuesta
  8. Un especialista llega a PERPETUUM con 89 puntos (19 + 62 + 8).
- Keystone: "Endless Well: -30% coste de mana, pero -14% de daño magico" se retira (a
  RetiredPassives con su coste 5, asi que un save la suelta y devuelve los puntos). La nueva es
  PERPETUUM y la lleva la mecanica: cada hechizo lanzado durante la Sobrecarga la alarga 9
  ticks (tope 3 s) y al cerrarse el pozo vuelve a la mitad. Razon: una keystone que QUITA daño
  a la subclase cuyo bucle entero es "gasta el pozo y pega mas" peleaba con su propia mecanica
  (la misma leccion que Immovable Object y FRENZY).
- BUG VIEJO, arreglado de paso: escribir una rama hasta el final BORRA los nodos de camino
  generados con los que terminaba ("Infinity Adept", "Bleed Veteran"...), y un save que habia
  gastado puntos en uno se quedaba con el nombre Y con los puntos -- el nombre ya no esta en
  ninguna lista, asi que nada lo devolvia y nada le daba efecto. Paso con Bleed y Combo el
  17-09, con Defensa el 18-09 y con Infinity hoy. DropRetired ahora tambien devuelve 1 punto
  por cada nombre que PadBranchesTo PUDO generar y que el registro ya no tiene
  (IsOrphanedPathNode contra KnownPassiveNames/AllAffinities, indexados una vez despues del
  padding). Nunca adivina nombres escritos a mano.
- Tests: InfinityOverflow amplia con la forma de la rama (19 nodos, orden, escalera de costes),
  "cada nodo nuevo da algo al Mago Y algo al bucle", "lo que promete la tarjeta es lo que hace
  la mecanica" (7 pares), la keystone retirada con su reembolso y el reembolso de huerfanos;
  PassiveTreeDepth pasa a 61 nodos de Mago. Rotos a proposito: Long Burn prometiendo sin hacer,
  la escalera bajando, Endless Well sin reembolso, el reembolso de huerfanos apagado y un nodo
  sin su parte de Mago: los cinco atrapados.

## 2026-09-23 - El Mago del Infinito: el pozo, la Sobrecarga y el eco

- Dueno: "empecemos con el mago del infinito" y, sobre el pase, "lo que quiero dar a entender
  es que esta subclase sea una version mejorada del mago que ya existe". Asi que NO es un mago
  con truco: es el Mago perfeccionado. Cualquier arma magica -- vanilla o del mod, sin elemento,
  sin maldicion, sin no muertos -- en manos que nunca se quedan secas.
- OVERFLOW (InfinityOverflow.cs, fuente unica de numeros): cada hechizo que cuesta mana llena
  el pozo por ritmo y por peso (4 + 0,15 por punto de mana: 4,6 una varita de 4, 7 un tomo de
  20, 10 un baculo de 40 -- todas llegan al borde). En silencio baja 0,12/tick (lleno a vacio
  en 14 s). Cuanto mas lleno, mas pega TODO hechizo (hasta +15% al borde). El pozo se llena en
  **OnConsumeMana** (cuando el mana se paga de verdad), no en CanUseItem: un lanzamiento
  rechazado por falta de mana ya no alimentaba nada.
- ARCANE OVERLOAD (Q con el pozo lleno): 5 s en los que cada hechizo es GRATIS, pega un cuarto
  mas y se lanza DOS VECES -- el eco, una copia del mismo proyectil al 35%, con el ai del
  original (un rayo de fuego eco-a como fuego), uno por hechizo (no uno por proyectil de un
  abanico), nunca eco de un eco, nunca un rayo sostenido (aiStyle 75). Mientras corre, el pozo
  esta sellado. Niveles: Despertado quema el pozo entero y bloquea 10 s; Plantera conserva la
  mitad y bloquea 5; Moon Lord lo conserva entero y dura 7,5 s.
- La regla del Peleador ("un estado de poder debe verse en numeros, en el cuerpo Y en el
  ataque"): numeros en el pozo dibujado sobre el jugador (un orbe que se llena, como el escudo
  del Escudero: +X% MAGIC DMG debajo, chapa BRIMMING al 90%, OVERLOAD READY al 100%, y durante
  la Sobrecarga los segundos, FREE CASTS, el daño y el eco); cuerpo: sombra tenue al borde,
  estelas y contorno en Sobrecarga, fantasmas de dash al nivel final; ataque: el eco.
  InfinityOverflowUI tambien hace la ceremonia de apertura (lavado azul-blanco, golpe de camara
  que crece con el nivel, la palabra y lo que cuesta el pozo a este nivel).
- Ganchos Acc* (el patron del Escudero, reseteados cada frame y leidos por la mecanica), para
  que el arbol, los sets y los accesorios alcancen el bucle: AccOverflowGainMult,
  AccOverflowDecayMult, AccBrimDamage, AccOverloadDurationMult, AccOverloadPower,
  AccOverloadKeep, AccEchoDamage. Los stats se escriben en PostUpdateEquips, nunca en
  PostUpdate. La muerte vacia el pozo y cierra la Sobrecarga.
- Multijugador: paquete Overload (cliente -> servidor -> los demas) con la duracion; el servidor
  no se fia del indice que dice el cliente (who = whoAmI) y reenvia a todos menos al emisor;
  una copia remota nunca decide -- corre el reloj para el look, aguanta 2 s de gracia al final y
  no lanza ecos (los proyectiles que ve son del dueño, ya sincronizados). El eco lleva su marca
  en SendExtraAI/ReceiveExtraAI para que todas las pantallas lo tinten.
- La keystone de Infinity era "Endless Well: -30% coste de mana, pero -14% de daño magico": una
  keystone que QUITA daño a una subclase cuyo bucle entero es "gasta el pozo y pega mas" peleaba
  con su propia mecanica. Ahora es PERPETUUM y la lleva la mecanica: cada hechizo lanzado
  durante la Sobrecarga la alarga 9 ticks (tope 3 s) y al cerrarse el pozo vuelve a la mitad.
- Mas: SubclassResourceUI deja de dibujar al Mago del Infinito (dos lecturas del mismo recurso
  encimadas); el set Everflow lee `mage.Brimming` en vez de repetir el 0,9; la hoja del Alma
  muestra el peso del pozo y la Sobrecarga en la fila de daño, el -100% de coste mientras corre,
  y el mana/coste de la subclase y los hitos; la ceremonia de promocion y las dos de
  profundizacion, y la lectura del Eterno, cuentan el pozo; KeystonePlayer aplica Shadow al
  MAGO (la ruta del Nigromante desde el 19-09) y ya no al Invocador.
- Test nuevo: InfinityOverflowSourceSmokeTest (numeros en un solo sitio, el pozo se llena al
  pagar mana y sellado bajo la Sobrecarga, los siete ganchos reseteados Y leidos, stats fuera de
  PostUpdate, el porque de cada pulsacion fallida, la muerte, el eco uno-por-hechizo, el
  paquete y la copia remota, el orbe y la chapa, los espejos de la hoja y la keystone).
  Rotos a proposito: la copia remota gastando el pozo, un stat en PostUpdate, el eco sin su
  tick, la mecanica escribiendo el 0,12 y el pozo llenandose otra vez en CanUseItem: los cinco
  atrapados. Suite completa 163/163.

## 2026-09-19 - El Mago del Infinito vuelve (Overflow) y el Nigromante tiene su propia ruta: Sombra

- Dueno: "hagamos que el mago del infinito de mana sea el de overflow y el nigromante aparte".
  Desde el 10-07 la ruta Infinity promovia al Nigromante y "Infinity Mage" era un nombre
  legado plegado en el. Ahora son dos subclases: la ruta INFINITY promueve al MAGO DEL
  INFINITO (Overflow / Arcane Overload, su codigo -- InfinityMagePlayer, InfinityTome, el
  bloque de SubclassEffectsPlayer, la ceremonia y los hitos -- seguia entero), y el NIGROMANTE
  tiene la ruta SOMBRA, la afinidad que su codigo siempre leyo (NecromancerPlayer lee
  ShadowAffinity y "Bone Conduit").
- ClassPromotionRules: MagePromotions son cinco (Elementalist, Cursed Mage, Infinity Mage,
  Necromancer, Arcane Bard); ResolveMagePromotion mira Elemental/Curse/Infinity/Shadow/Arcane;
  el Invocador ya no cuenta Shadow (ni en nombre ni en valor dominante); LegacyPromotions
  queda vacio -- un bloqueo reescrito a Necromancer entre el 10-07 y hoy sigue Nigromante (ahora
  por Sombra) y un "Infinity Mage" guardado vuelve a ser un bloqueo valido. La lista de
  recompensas otorgadas nunca solto "Infinity Mage" (el tomo tenia recompensa), asi que quien
  lo recibio no lo cobra dos veces.
- Arbol del Mago: los 8 nodos de Sombra (Necrotic Pact ... Undying Horde) pasan de
  SummonerPassives a MagePassives; el Mago ve CUATRO rutas (Elemental, Curse, Infinity, Shadow;
  Arcane sigue oculta) y el Invocador tres (Beast, Fusion, Tech). Con cuatro radios a 90 grados
  el abanico Elemental (+-531 px de ancho en los anillos 1-3) queda a mas de 250 px de los
  carriles vecinos. Los nodos de Sombra siguen escritos para el Invocador (dano de invocacion,
  capacidad de minions) hasta el pase propio del Nigromante, que los reescribira para magia
  de no muertos.
- Textos: Workshop y description.txt cuentan DIECIOCHO subclases (el Mago lista Infinity Mage
  (Overflow)); EN PROGRESO suma al Mago del Infinito; el CHANGELOG 0.4 nombra las cuatro rutas.
  Comentarios que aun decian "la ruta Infinity es del Nigromante" (PassiveUI, SubclassPlayer,
  PromotionRewardPlayer, roadmap-known-issues) reescritos.
- Tests: PromotionRules (Infinity -> Infinity Mage, Shadow -> Necromancer, el Invocador ignora
  Shadow en ruta, nombre y valor), SaveMigration (LegacyPromotions NO debe plegar "Infinity
  Mage"), ReleaseState (dieciocho), V1Visibility (Shadow visible para el Mago), TreeDepth (Mago
  50, Invocador 24), ElementalBranches (Shadow entre las rutas del Mago). Suite completa:
  162/162 en verde.

## 2026-09-19 - La rama Elemental es un abanico: Flux, y despues una cadena por elemento

- Dueno: "me gustaria que dentro del elementalista, despues del Elemental Flux, esa se divida
  en 4, 1 para cada elemento". (Son cinco elementos -- Fuego, Hielo, Rayo, Viento, Tierra -- y
  el abanico tiene cinco cadenas; si sobra uno, se dice cual.) La celosia normal (BuildTiers:
  orden de lista, escalones 1-2-1 donde cada nodo exige TODO el escalon anterior) no puede
  expresar "una cadena por elemento", asi que la rama declara su propia forma.
- PassiveNode gana `Tier` (anillo, -1 = celosia), `Requires` (prerrequisitos explicitos) y
  `RequiresAny` (basta uno). PassiveRegistry: BuildTiers agrupa por Tier cuando el primer nodo
  de la rama lo declara; GetPrerequisites devuelve Requires si existe; **PrerequisitesMet**
  (soul, node, unlocked) es LA regla unica de "puedo cogerlo" (todos, o cualquiera si
  RequiresAny) y la usan TryUnlockPassive, el estado de la tarjeta y el color de los
  conectores; PadBranchesTo continua la forma anillo a anillo (nodo de camino y keystone con
  Requires = el anterior). El tooltip dice "Requires ANY ONE of:" en el merge.
- La forma de Elemental (20 nodos):
    anillo 0  Elemental Flux
    anillo 1  Kindling  Frost Touch  Static Charge  Zephyr  Stone Skin   (cada uno pide Flux)
    anillo 2  Ember Fury  Deep Freeze  Chain Master  Gale Force  Tremor  (cada uno pide SU 1.o)
    anillo 3  Pyromancer  Absolute Zero  Tempest  Tempest Winds  Tectonic (cada uno pide SU 2.o)
    anillo 4  Momentum Shift -- pide CUALQUIER dominio: terminas un elemento y sigues
    anillo 5  Grand Attunement;  anillo 6  Elemental Adept;  anillo 7  Cataclysm
  Un especialista llega a la keystone con 2 + 6 (una cadena) + 3 + 4 + 1 + 5 = 21 puntos;
  cada cadena extra son 6 mas. Los nombres no cambian (el Elementalista los lee por nombre);
  cada nodo sigue sumando Elemental.
- Dibujo: BuildLayouts coloca cada anillo en su carril perpendicular (5 carriles de 216 px:
  las cadenas quedan como cinco columnas paralelas con sus conectores rectos, y las cinco
  lineas convergen en Momentum Shift). Los radios vecinos (Curse a 120 grados) quedan a mas de
  700 px del borde del abanico.
- Aviso: el Guerrero tiene un "Tremor" (nodo de Defensa, 18-09) y el Mago otro ("Tremor" de
  Tierra, desde el 12-07); los nombres son unicos POR ALMA, pero UnlockedPassives es una lista
  plana de nombres, asi que un personaje que cambie de Alma con uno desbloqueado veria el otro
  como suyo. Sin efecto hoy (HasDefensePassive exige Guerrero activo; el Elementalista lee
  Tectonic/Tremor por nombre solo promovido); pendiente renombrar uno si molesta.
- Tests: ElementalBranches ampliado (orden de los 18, la forma nodo a nodo con anillo y
  prerrequisitos, el merge con RequiresAny y los cinco dominios, la maquinaria: campos,
  BuildTiers, GetPrerequisites, PrerequisitesMet en los tres consumidores, PadBranchesTo, el
  tooltip). Rotos Deep Freeze apuntando a Kindling, el merge sin RequiresAny y TryUnlockPassive
  sin la regla: atrapados. PassiveTreeNames, Depth, V1Visibility y RuntimeEffects en verde.

## 2026-09-19 - El arbol del Mago: tres rutas, y los elementos dentro de la Elemental

- Dueno: "el arbol de pasivas tiene que haber 3 rutas: el infinity, el elemental y el curse; en
  el elemental ahi poner las afinidades de elementos juntos". Hasta hoy el Mago tenia NUEVE
  ramas: Elemental, Curse, Infinity, Arcane (oculta en v1) y cinco radios de elemento (Fire,
  Ice, Lightning, Wind, Earth, desde e890ff9 del 12-07) con tres nodos reales cada uno que
  PadBranchesTo estiraba a veinte: 16 de relleno y una keystone sin nombre ("Fire Keystone")
  por elemento -- 160 nodos, 85 de relleno, y la colision de nombres que estrellaba el arbol.
  Las otras clases tienen una rama por subclase (Guerrero 6/6, Ranger 4/4, Summoner 4/4).
- Ahora los quince nodos de elemento son nodos A MANO de la afinidad Elemental, en un orden
  fijo para que la celosia (BuildTiers: orden de lista, tamanos 1-1-2-1-3-1-1-1-2-1-3-1 para
  esta rama por su estilo) se lea como una subida: Elemental Flux abre; Kindling; Frost Touch +
  Static Charge; Zephyr; Stone Skin + Ember Fury + Deep Freeze (la puerta ancha); Momentum
  Shift; Chain Master; Gale Force; Tremor + Pyromancer; Absolute Zero; Tempest + Tempest Winds
  + Tectonic (la segunda puerta); Grand Attunement; un nodo de camino ("Elemental Adept") y
  la keystone Cataclysm: veinte. Los tres nodos de cada elemento suben en orden dentro de la
  rama. El Elementalista y ElementalAffinityGlobalProjectile/Item los leen POR NOMBRE
  (HasElementNode): ningun efecto cambia; cada punto sigue sumando a la afinidad Elemental (los
  amounts 3/5/7 de cada nodo son los mismos).
- ProgressionService.AddAffinity pierde los cinco `case` de elemento (muertos). PassiveUI:
  V1VisibleAffinities del Mago = Elemental, Curse, Infinity (Arcane sigue oculta hasta el pase
  del Bardo). Sin migracion de saves: los nombres de los nodos reales no cambian, y los
  generados de los radios nunca pudieron desbloquearse (el arbol no abria desde el 12-07).
- Resultado: el arbol del Mago pasa de 160 a 80 nodos (60 visibles), como el del Ranger.
- Tests: ElementalBranches reescrito (sin radios de elemento; el orden exacto de los 18 nodos
  de Elemental y la subida de cada elemento; el credito Elemental sin `case` de elemento; el
  allowlist con las tres rutas; los efectos por nombre); PassiveTreeV1Visibility (los cinco
  elementos pasan a "ocultos"); PassiveTreeDepth (mismo total 42, comentario); PassiveTreeNames
  reproduce el relleno y sigue en verde. Roto Frost Touch devuelto a "Fire": atrapado. CHANGELOG
  0.4 en las dos descripciones (Codice y el parrafo de escudos comprimidos para caber).

## 2026-09-19 - El arbol del Mago no se dibujaba y se llevaba el cursor (la causa real del reporte)

- El dueno reprodujo el reporte de elitehunter912 con un personaje nuevo: Soul de Mago
  equipado, PASSIVES abierto -> el lienzo vacio y el raton desaparecido. En client.log, a las
  11:53:50: `[tML]: Excepcion silenciosa: System.ArgumentException: An item with the same key
  has already been added. Key: Fire Adept` en `PassiveUI.DrawTree` (el `ToDictionary` por
  nombre, linea 562). Causa: PassiveRegistry.PadBranchesTo rellena cada rama hasta
  BranchTarget (20) con nodos de camino "<afinidad> <titulo>" tomando el titulo de
  MasteryTitles[step % 14]. Las cinco ramas elementales del Mago (Fire, Ice, Lightning, Wind...)
  tienen TRES nodos a mano cada una -> dieciseis de camino -> el indice daba la vuelta:
  "Fire Adept" y "Fire Focus" dos veces por rama. Ningun Mago pudo abrir el arbol nunca (y
  ninguna otra clase con una rama de menos de seis nodos a mano). Y como una excepcion en una
  capa de interfaz aborta el resto de la interfaz DEL FRAME (tML la registra y sale), el cursor
  -- que se dibuja despues de nuestras capas -- desaparecia: "the mouse disappears when i try".
  La tecla M (entrada anterior) era un conflicto real, pero no lo que vio el jugador.
- Arreglo en tres capas:
  1. Raiz: MasteryTitles pasa a 18 titulos (+Master, Grandmaster, Legend, Myth: una rama con un
     solo nodo a mano necesita 18) y `PathNodeName(affinity, step)` anade un numeral romano si
     los titulos se acaban ("Fire Adept II"): un nombre generado no puede colisionar nunca.
     Los saves guardan nombres: los nodos que existian conservan el suyo (los titulos nuevos van
     detras); los nombres repetidos nunca se pudieron desbloquear (el arbol no abria).
  2. PassiveUI.DrawTree construye el diccionario con TryAdd (gana el primero): un fallo de datos
     ya no tira el dibujo.
  3. EterniaUI.GuardedDraw(capa, dibujo): las cuatro paginas del hub (Passive, Stats, Codex,
     Soul) dibujan a traves de un try/catch que registra la excepcion UNA vez con su pila en
     client.log, lo dice una vez en el chat ("Eternia: the Passive UI could not be drawn
     (details in client.log)") y devuelve true: el resto de la interfaz -- el cursor -- sigue.
- Test PassiveTreeNames (nuevo): REPRODUCE el relleno desde el fuente (BranchTarget, los
  titulos, los nodos a mano por afinidad en orden de aparicion, la regla del numeral, los
  keystones con su fallback "<afinidad> Keystone") y exige nombres unicos por Alma; ademas 18
  titulos, PathNodeName con numeral, TryAdd en PassiveUI y GuardedDraw en las cuatro paginas.
  Con la lista de 14 titulos de la 0.3: "MasteryTitles needs at least 18 titles"; con un nodo a
  mano duplicado: "Mage: the hand-authored node 'Kindling' is defined twice". Atrapados.
- LECCION: el reporte de un jugador con la configuracion por defecto y una clase que el dueno no
  juega (Mago) vale una reproduccion antes que una hipotesis; y client.log tenia la pila desde
  el primer momento. Regla: ante "desaparece el raton" / "panel vacio", buscar "Excepcion
  silenciosa" en client.log.
- Textos: CHANGELOG 0.4 en las dos descripciones. Sin cambio de guias (el Mago sigue en proceso).

## 2026-09-19 - 0.4 lista para publicar: el Guardian es la tercera subclase terminada

- Dueno: "ya el escudero esta balanceado, ahora si prepara todo para publicar la 0.4". El
  Guardian pasa a TERMINADO en los tres sitios que deben coincidir (test ReleaseState):
  `ReleaseState.FinishedSubclasses` (Swordsman, Fighter, Guardian: el Eternal ya no avisa de
  que la rama de Defensa lleva a una subclase en construccion), el STATE OF THE MOD de
  description_workshop.txt (READY: THREE subclasses, all Warrior; IN PROGRESS sin el Guardian;
  "feed the Bleed, the Combo or the Defense branch") y el de description.txt. README (Estado y
  la tabla de guias), la guia del Guardian (nota de estado: terminada, jugada y balanceada en
  vivo el 18-09) y su pagina web (lede y pie, v5).
- El texto del Workshop queda en 7 814 caracteres (tope 7 900 del test; Steam corta a 8 000).
  build.txt ya decia 0.4 desde b7e4f37; el CHANGELOG 0.4 lleva todo lo de 0.3 -> 0.4.
- Lo que va en la 0.4 (desde la 0.3 publicada el 17-09 = 1be5e84): el pase del Guardian
  (Guardia/Bastion/Represalia, aura dibujada, 13 firmas y siluetas, Rampart, Wardstone y Adamant
  Covenant, 19 nodos de Defensa + keystone, shield damage como stat, radios), el Codice BY
  RARITY + TIME, la barra de EXP fuera de la barra rapida, YOUR FIGHT, la sincronizacion MP
  (promocion, puertas, Bastion, anillo del aura), Berserker/Cursed Mage en PostUpdateEquips,
  Boss Checklist, el escudo que se llena, la auditoria (muerte, defensa final, reporte muerto)
  y la tecla del menu en P.
- PROCEDIMIENTO DE PUBLICACION (el dueno, en este orden):
  1. `git status` limpio salvo en-US.hjson (lineas de tML): no stagearlas.
  2. En el juego: Build + Reload; abrir un personaje, comprobar que el menu abre con P, que el
     escudo de la Guardia se dibuja sobre el Guardian y que el Eternal ya no avisa "still being
     built" para la rama de Defensa.
  3. Workshop > Publish Mod (version 0.4 en build.txt). Change notes: pegar el bloque "0.4
     (2026-09-18)" de description_workshop.txt.
  4. Pegar description_workshop.txt entero en la descripcion de la pagina (Editar >
     Descripcion): tML NO la refresca al actualizar (la pagina sigue con el texto de la 0.1).
  5. Verificar la subida con `tools/tmod-inspect.ps1 <Workshop>\Eternia.tmod -Extract
     description.txt` (debe decir "0.4" y "THREE subclasses") y las notas de cambios de Steam.
     La version se cierra con el .tmod subido, no con los commits.
  6. `git push` (la rama va ~140 commits por delante de origin) y, si se quiere, `git tag v0.4`.
  7. Contestar a elitehunter912 en la pagina (texto en la entrada del 19-09 sobre la tecla).
- Al cerrar la 0.4: build.txt -> 0.5, nueva entrada CHANGELOG en las dos descripciones (el
  test ModMetadata exige version/STATE/CHANGELOG a la par) y memoria actualizada.

## 2026-09-19 - La tecla del menu era la M del mapa (reporte: "the mouse disappears")

- elitehunter912 en la pagina del Workshop (18-09): "i cannot spend passive points, the mouse
  disappears when i try". Causa: la tecla del menu era **M por defecto, la misma que el mapa
  completo de vanilla** ("Toggle Full Map", M). Un keybind de mod no le quita la tecla al juego:
  con una pulsacion se abrian el mapa a pantalla completa Y el menu de Eternia encima. El mapa
  dibuja su propio cursor dentro de su capa (antes que las nuestras), asi que sobre nuestro
  panel el cursor quedaba tapado: "el raton desaparece" justo al intentar pinchar un nodo. Al
  dueno no le pasaba porque no juega con las teclas por defecto (o con el mapa activo), y a
  los amigos del playtest tampoco lo reportaron. "Change Note" (Virtuoso) estaba en R, la
  Quick Mount de vanilla.
- Arreglo en tres capas:
  1. Defaults que vanilla deja libres (terraria.wiki.gg, Game controls): **menu en P** (libre;
     la tecla que usa el propio ExampleMod) y **Change Note en N**. Q (Class Skill) se queda:
     Throw esta sin asignar en 1.4. Z y V ya eran libres. Nota: quien ya tenga el perfil
     guardado con M la conserva (tML guarda la asignacion en el perfil); por eso las otras dos.
  2. EterniaHubUI.UpdateUI: mientras el menu esta abierto, `Main.mapFullscreen = false` cada
     frame (gane quien gane el orden de proceso de la tecla): el menu gana, el mapa se cierra.
  3. EterniaUI.ShouldDrawPlayerUI excluye `Main.mapFullscreen`: nada del mod se dibuja sobre el
     mapa completo (tampoco los lectores sobre el jugador ni el medidor de dano, que antes
     flotaban sobre el mapa).
- Tests: KeybindDefaults (ampliado; conserva sus comprobaciones de localizacion): cada RegisterKeybind contra la tabla de defaults de vanilla,
  sin duplicados, P/N/Q pinneados, el cierre del mapa en el hub y el gate del mapa en
  ShouldDrawPlayerUI (rotos M y el guard: atrapados). Hub, BossLog, FirstSteps,
  ExpBarPlacement y OverlayClamp siguen en verde.
- Textos: README, las dos descripciones (FIRST STEPS y CHANGELOG 0.4), las guias del Espadachin
  y del Guardian (md) y la pagina del Guardian (v4). Las paginas del Espadachin y del Peleador
  (artefactos anteriores) siguen diciendo M: se actualizan aparte.
- Para responder al jugador: en 0.3 la solucion es reasignar "Open Eternia Menu" a otra tecla
  (Settings > Controls > Keybindings > Mod Controls) o cerrar el mapa con Esc antes de usar el
  menu; en 0.4 sale arreglado.

## 2026-09-18 - Auditoria de errores futuros (muerte, defensa final, el reporte mientras estas muerto)

- Dueno: "no has detectado mas errores futuros o que podrian pasar para arreglarlos?". Barrido
  de lo tocado hoy (sync MP, reporte de combate, escudo, Boss Checklist, stats en
  PostUpdateEquips, aura sincronizada) buscando lo que fallaria en juego. Cuatro reales:
  1. **Morir clavado disparaba la Represalia al reaparecer.** PostUpdate no corre mientras
     estas muerto, asi que el Bastion quedaba pausado con lo absorbido (el golpe que te mato
     incluido) y al reaparecer `!AuraUp` disparaba `Retaliate("SHIELD DOWN")` en el punto de
     aparicion. GuardianSkillPlayer.Kill: temporizador, cuenta, aftershock y gracia a cero, sin
     Represalia. GuardianPlayer.Kill: la Guardia a cero (el muro cayo). Kill corre en todos los
     clientes: las copias remotas se limpian solas.
  2. **Las Puertas sobrevivian a la muerte** (mismo motivo: el temporizador pausado volvia con
     la llama al reaparecer). FighterSkillPlayer.Kill cierra tier, temporizador, gasto y
     apertura sin ceremonia ni Gancho de cierre ni cooldown.
  3. **El dano base del aura leia una defensa a medio construir.** statDefense es un
     DefenseStat que se arma a lo largo de Player.Update; en PostUpdateEquips de
     GuardianPlayer faltaban Temper (ShieldPlayer), el +8 de la promocion
     (SubclassEffectsPlayer) y cualquier otro ModPlayer que corra despues (orden de carga:
     Guardian < Shield < SubclassEffects). tML: "if the final value is needed, PostUpdate or
     later". Ahora PostUpdate guarda `finalDefense` (el valor final del frame) y
     ShieldBaseDamageFromDefense lo usa al frame siguiente: un frame de retraso invisible,
     hasta 16 puntos de defensa (casi 3 de dano base) que antes faltaban.
  4. **El reporte YOUR FIGHT no se congelaba si el jefe moria mientras reaparecias**
     (PostUpdate no corre muerto): FightReportPlayer.Track() se llama desde PostUpdate y desde
     UpdateDead. Si no, la tarjeta no salia (o salia con los ceros del siguiente combate).
- Revisado y descartado (sin cambio): la atribucion del dano del aura (SimpleStrikeNPC marca
  lastInteraction = Main.myPlayer en local y el handler DamageNPC marca al emisor en el
  servidor: el medidor y el reparto de EXP ya lo cuentan); OnHurt es solo del cliente golpeado
  (sin reflejo duplicado al sincronizar la promocion); los paquetes nuevos validan indice y
  `active`; las copias remotas nunca golpean; el AdvancedSummoner "FAIL" de la suite completa
  es powershell colgado al salir bajo carga (imprime "passed" y timeout lo mata a los 600 s),
  no el test.
- Pendiente (decision del dueno): los mundos de antes de la 0.4 no tienen la bandera de
  Prototype vencido (Boss Checklist los mostrara como no derrotados aunque el Codice del
  personaje si lo tenga); el Battle Tonic y el Warrior's Brew suman por clase y no tocan el
  aura del escudo (se podria hacer que el Battle Tonic incluya ShieldDamage).
- Tests: GuardianBastion (Kill de la postura sin Retaliate, Guard = 0), ShieldAura
  (finalDefense en PostUpdate), FighterCombo (Kill cierra las Puertas sin CloseGate),
  BossDamageMeter (PostUpdate y UpdateDead -> Track). Los cuatro rotos y atrapados. CHANGELOG
  0.4 en las dos descripciones (Codice y el parrafo del Guardian comprimidos para caber);
  errores comunes de las dos guias.

## 2026-09-18 - La Guardia es un escudo que se llena (no una barra)

- Dueno: "que tal si en vez de una barra sea un escudo la barra de guardia, que sea un escudo
  que se llene en vez de una barra". GuardianBastionUI: el medidor de 13 segmentos se va; la
  Guardia es ahora UN ESCUDO HEATER dibujado por filas de MagicPixel a la escala 2x2 del mod
  (17 pixeles de arte de ancho, impar para que la punta caiga en el centro; 19 de alto; ocho
  filas de lados rectos y luego una parabola hasta la punta), que se LLENA DESDE LA PUNTA hacia
  arriba con la fraccion de Guardia (ceil, como la barra: cualquier Guardia enciende la primera
  fila; la fila superior del relleno mas clara, como el borde de los segmentos). Trazo oscuro
  alrededor (la silueta desplazada un pixel de arte en cada direccion, en PanelOutline) para que
  se lea sobre cualquier fondo; el borde en el color del medidor; la cara interior un pixel de
  arte por dentro del borde en todos los lados, escalones incluidos (InnerHalfWidth = min de las
  tres filas vecinas - 1). Lleno, pulsa a oro como antes; clavado, el mismo escudo en oro se
  VACIA con el temporizador del Bastion, y debajo ABSORBED -> RETURNS.
- Colocacion: el readout sube de -74 a -96 px sobre el centro del jugador para que el escudo
  (38 px) y la linea de debajo (reflejo / absorbido) no pisen la cabeza; la caja del clamp
  (-110, -30, 220, 110) sigue cubriendolo.
- Guias: docs/guardian-guide.md y la pagina (artefacto "Guardian de Eternia", version 2, con el
  escudo en SVG que se llena en vez de la barra animada). CHANGELOG 0.4 en las dos descripciones
  (workshop: "a readout shows Guard (a shield that fills)"; el texto del Workshop comprimido en
  la linea del HUD para caber).
- Tests: GuardianBastion (17x19 a 2x2, sin Segments/DrawMeter, DrawShield con "lit = fromPoint
  <= filled", ceil, las dos llamadas azul/oro, InnerHalfWidth; roto el sentido del relleno:
  atrapado).

## 2026-09-18 - La guia del Guardian, con la forma de la del Espadachin

- Dueno: "dame la guia del escudero como la del espadachin". docs/guardian-guide.md se reescribe
  con las catorce secciones de docs/swordsman-guide.md, en el mismo orden y con el mismo tono
  ("como si vieras un video"): que eres; como te conviertes (afinidad de Defensa la mayor, el
  Eternal "Read my soul"; la rama ya moldea el aura antes de la promocion); la configuracion
  obligatoria (la tecla Class Skill, la M); la barra (como se carga la Guardia, con los
  multiplicadores); la Q (Bastion y Represalia, con los textos que avisan); los 3 niveles; el
  arbol (tabla de 19 nodos + keystone, 88 puntos: 19 + 61 + 8); stats; escudos por etapa (con
  como se consigue cada uno y la pista de la columna TIME del Codice); armadura y accesorios (la
  escalera con recetas y defensa, la familia con el diagrama, y la lista de que accesorios
  vanilla cuentan: "todo el dano" si, melee y crit no); el bucle de combate (grupos, jefe, desde
  Plantera, desde Moon Lord, cuando NO clavar, la tarjeta YOUR FIGHT como hoja de balance);
  errores comunes; y la progresion jefe a jefe pre-HM y HM con la columna de accesorios vanilla
  (los de un tanque: Obsidian/Ankh Shield, Frozen Turtle Shell, Paladin's Shield, Charm of Myths,
  Celestial Stone/Shell, Destroyer Emblem), las invocaciones de los dos Prototype y lo que
  sueltan, y el aviso del Muro (Training Shield, 2 de oro en el Eternal).
- Correcciones al pasar todo por el codigo: la rama cuesta 88 (la guia vieja decia "orden
  sugerido" sin total); se quita la linea "el aura pega +10/+20 % y llega +12/+24 % mas lejos
  por nivel" (no existe en GuardianPlayer: los niveles solo cambian el reflejo y la Represalia);
  Last Bastion cura 2 de vida la mitad de los pulsos; el radio de la Represalia no crece con el
  nivel (usa ReflectRadius fijo x1.5 = 17 bloques; x2 con el Aegis, x1.25 con Rampart); el
  Training Shield cuesta 2 de oro y solo lo usa un Guardian; los sets suman +4/+6/+4 de defensa
  por pieza (Wardplate 64, Aegis Bulwark 74, Rampart 93).
- Sin cambios de codigo ni de descripciones (docs no van en el .tmod). El test ModMetadata sigue
  exigiendo el enlace del README a la guia.

## 2026-09-18 - Boss Checklist, integracion suave (los dos Prototype en su registro)

- Dueno, punto 6 y ultimo de "haz todo en ese orden": registrar Prototype-01 y -02 en Boss
  Checklist por Mod.Call, sin dependencia dura. Content/Systems/BossChecklistSupport.cs
  (nuevo): en PostSetupContent, ModLoader.TryGetMod("BossChecklist") -- si no esta, vuelve en
  silencio; si esta, dos llamadas "LogBoss" (Mod, nombre interno, progresion, Func<bool> downed,
  tipo de NPC, y un diccionario con spawnItems y spawnInfo). Todo dentro de un try/catch que
  registra en el log y sigue: un fallo del otro lado nunca rompe la carga. Sin using ni
  referencia en build.txt: cada argumento es un tipo plano o un delegado.
- Progresion (los valores de su BossTracker: Deerclops 6, Muro 7, Queen Slime 8, Twins 9):
  Prototype-01 = 6.5 (entre Skeletron y el Muro, como en el Codice), Prototype-02 = 8.5 (tras
  Queen Slime). Objetos de invocacion: Corrupted Soul Core y Awakened Soul Core.
- La bandera "downed" tiene que ser DEL MUNDO (el Codice guarda muertes por personaje):
  Content/Systems/EterniaDownedBosses.cs (nuevo) con DownedPrototype01/02, reseteo en
  OnWorldLoad/Unload, SaveWorldData/LoadWorldData, NetSend/NetReceive (viajan con
  MessageID.WorldData) y MarkBeaten(npcType), que PrototypeBoss.OnKill llama (OnKill corre solo
  en la autoridad) y que en el servidor manda SendData(WorldData) para que todo cliente lo oiga.
- El texto de invocacion es un LocalizedText (Boss Checklist ya no acepta strings):
  Language.GetOrRegister($"Mods.{Mod.Name}.BossChecklist.{name}.SpawnInfo", () => literal), con
  las dos claves anadidas a en-US.hjson en un bloque BossChecklist al final de Mods.Eternia
  (staged sobre HEAD con el patron de siempre; el working copy conserva las lineas de tML sin
  stagear). Nota: Mod.Name en runtime es "Eternia" (el log de tML: "Cargando mod: Eternia"),
  aunque la carpeta y la clase sean ETERNIA; por eso el prefijo del hjson es Mods.Eternia y los
  tags de objeto son [i:Eternia/CorruptedSoulCore].
- Tests: BossChecklistSupport (nuevo: sin referencia ni using, TryGetMod con retorno silencioso,
  try/catch con Warn, las dos llamadas con progresion/bandera/NPC/objeto, LogBoss posicional,
  spawnItems y spawnInfo, GetOrRegister; la memoria del mundo entera; OnKill; las dos claves del
  hjson en forma bloque o plana). Rotos la progresion, OnKill y una clave del hjson: atrapados.
  CHANGELOG 0.4 y STATE en las dos descripciones; README (Estado).
- Pendientes: probarlo con Boss Checklist instalado (el dueno). Si su API cambiara, el
  try/catch lo deja en el log sin tocar la carga.

## 2026-09-18 - Berserker y Cursed Mage: sus stats en PostUpdateEquips, no en PostUpdate

- Dueno, punto 5 de "haz todo en ese orden": el mismo fallo que tuvo el Combo del Peleador
  hasta el 16-09. BerserkerPlayer escribia el dano y la velocidad por punto de Rabia, el coste
  de defensa, el bono a vida baja y los tres bonos de Overrage en PostUpdate; CursedMagePlayer,
  el dano y la velocidad de lanzamiento por Corrupcion y sus costes (defensa, vida maxima,
  endurance) tambien en PostUpdate. PostUpdate corre DESPUES del uso de objeto del frame y
  ResetEffects limpia cada stat antes del siguiente: los bonos llegaban al tooltip del arma y
  nunca a un golpe o un rayo, y los costes se cobraban un frame tarde.
- BerserkerPlayer.PostUpdateEquips (nuevo, cerrado con IsActiveBerserker): dano +0.4%/Rabia,
  velocidad +0.3%/Rabia, defensa -Rabia/10, +20% de dano a <=35% de vida, y Overrage (+35%
  dano, +20% velocidad, +25% movimiento) calculado desde la Rabia misma (Rage >= MaxRage), no
  desde la bandera del frame anterior, para que el bono caiga en el golpe que llega al tope.
  PostUpdate conserva el ritmo: decaimiento, bandera Overrage, drenaje de vida, fuego.
- CursedMagePlayer.PostUpdateEquips (nuevo, cerrado con IsActiveCursedMage) llama a
  HandleCorruptionEffects (solo stats ya); el Colapso Maldito (Player.Hurt cada 30 ticks desde
  175/190 de Corrupcion) se separa en HandleCorruptionCollapse, que sigue en PostUpdate porque es
  un tick, no un stat.
- Tests: BerserkerRage (nuevo: cada stat dentro de PostUpdateEquips, ninguno en PostUpdate, el
  ritmo en PostUpdate; roto con moveSpeed en PostUpdate: atrapado). CursedMageMechanic (stats
  en PostUpdateEquips, nunca en PostUpdate, el Colapso desde PostUpdate; roto: atrapado).
  SubclassRuntimeGating exige el cierre tambien en PostUpdateEquips del Berserker. CHANGELOG 0.4
  en las dos descripciones (el texto del Workshop, comprimido para caber en 7900: Codice y HUD).
- Verificado con un barrido de Content/Players: ningun otro ModPlayer escribe un stat
  (GetDamage, GetAttackSpeed, statDefense, moveSpeed, endurance, statLifeMax2) dentro de
  PostUpdate. El fallo queda cerrado en todo el mod.

## 2026-09-18 - Multiplayer: lo que los otros clientes VEN (promocion, puertas, Bastion, aura)

- Dueno, punto 4 de "haz todo en ese orden": sincronizar el estado visual del Guardian y del
  Peleador para que los otros clientes lo vean. La raiz era mas honda que las posturas:
  SubclassPlayer.CurrentSubclass se deriva cada frame del Alma (el accesorio, que vanilla
  sincroniza), del hardmode y de las afinidades (que nadie sincroniza) -- y de la PROMOCION
  BLOQUEADA, que decide sola una vez promovido y que solo vivia en el save del jugador. La
  copia remota de un Guardian resolvia a Warrior a secas: IsActiveGuardian() / IsActiveFighter()
  decian que no, y nada del Bastion ni de las puertas podia mostrarse jamas para otro.
- Tres mensajes nuevos en EterniaMessageType (ETERNIA.HandlePacket; el servidor nunca se fia del
  indice que dice el cliente, who = whoAmI, y reenvia a todos menos al emisor):
  - SubclassSync: los cuatro bloqueos (Warrior/Mage/Ranger/Summoner) por el patron de tML
    (SyncPlayer al entrar en ambas direcciones, CopyClientState + SendClientChanges cuando
    cambia uno, ReceiveLocks pasa cada nombre por SanitizeLockedPromotion).
  - GateOpened: FighterSkillPlayer.OpenGate se parte en estado + Ceremony(gate) (sonidos y
    anillos, en todos los clientes); el dueno dispara GateOpeningUI y envia (tier, Combo
    gastado, temporizador como quedo); ReceiveGate pone el mismo estado y corre la ceremonia
    en la copia remota, que despues cuenta su propio temporizador (el Gancho del Ocaso sigue
    siendo del dueno: guardado por whoAmI).
  - Bastion (modos BastionPlanted / BastionReturned): Plant se parte en PlantState(duration) +
    PlantCeremony(); Retaliate comparte RetaliationCeremony(damage, radius). El dueno envia el
    plantado (con su duracion) y CADA Represalia (dano y alcance, la termine lo que la termine).
    Regla: una copia remota NUNCA decide ni golpea -- PostUpdate en copia remota solo corre
    RemoteTick (luz, chispas, temporizador hasta su ultimo tick y una gracia de 120 ticks; si
    la palabra del dueno no llega, termina en silencio). Sin esa regla, el temporizador de la
    copia remota y el paquete del dueno disparaban DOS ceremonias.
- DefensiveAuraProjectile: la parte del radio que es del dueno (arbol, accesorios, Bastion) va
  en ai[1] (netUpdate cuando se mueve mas de 8 px; la marea de Luminite y la noche de
  Nightfall leen el reloj del mundo y cada cliente las multiplica solo); los pulsos que
  aterrizan cuentan en ai[2] y la copia remota, al ver moverse la cuenta (localAI[2]), hace el
  flash y el tic igual que el dueno. Antes la copia remota dibujaba el anillo pequeno y sin
  flash nunca.
- OnHurt es solo del cliente golpeado (doc de tML), asi que sincronizar la promocion no
  duplica el reflejo. Kill corre en todos los clientes: FightReportPlayer.Kill cuenta solo con
  whoAmI == myPlayer.
- Tests: MultiplayerVisualSync (nuevo, 5 secciones: mensajes, bloqueos, puerta, Bastion y la
  regla de la copia remota, anillo del aura); rotos el relay del servidor, RemoteTick con una
  Represalia y el netUpdate del flash: atrapados. GuardianBastion ajustado al refactor
  (PlantState, RetaliationCeremony, Held Ground sobre `duration`). CHANGELOG 0.4 y STATE en las
  dos descripciones.
- Pendientes: sigue sin la prueba real con dos clientes (el dueno). Las afinidades y el arbol
  no viajan (no hacen falta para lo visible: el radio viaja ya resuelto).

## 2026-09-18 - YOUR FIGHT: la tarjeta de tu combate bajo el medidor de dano

- Dueno, para la 0.4, punto 3 de "haz todo en ese orden": al morir el jefe, una tarjeta con
  tiempo, dano, golpes recibidos y lo devuelto. El medidor de dano ya dice cuanto hizo cada
  quien; lo que faltaba era lo que te paso A TI. Content/Players/FightReportPlayer.cs (nuevo)
  cuenta en el cliente local, con la misma regla de combate que el medidor
  (BossDamageMeter.IsFightNpc: un jefe o una pieza de uno): empieza el tick en que hay un NPC
  de combate vivo y se congela el tick en que no queda ninguno. Cuenta golpes recibidos y su
  dano (OnHurt), muertes (Kill), el Combo maximo del Peleador (cada tick), y lo que reportan
  las subclases: GuardianSkillPlayer.Retaliate -> RecordRetaliation(absorbido, infligido) y su
  aftershock -> RecordReturned(infligido); FighterSkillPlayer.OpenGate -> RecordGate(). El
  nombre y la rareza del jefe se toman del primer NPC vivo y se sobreescriben con el jefe real
  si aparece despues (el segmento de un gusano no es "el jefe").
- BossDamageMeterUI: solo con SnapshotFinal (el jefe murio) y el reporte congelado, el panel
  crece una tarjeta YOUR FIGHT bajo las filas: una regla, el titulo, la rareza del jefe en su
  color a la derecha, y una linea por dato (etiqueta apagada a la izquierda, valor a la
  derecha): HITS TAKEN (NONE en dorado si no te tocaron), DAMAGE TAKEN, DEATHS (solo si > 0),
  RETALIATIONS y ABSORBED > RETURNED (Escudero activo, o quien haya represaliado), GATES OPENED
  y PEAK COMBO (Peleador activo, o quien haya abierto una). Se desvanece con el medidor (600
  ticks). Sin sincronizacion: es tu propio combate, en tu cliente.
- Tests: BossDamageMeter seccion 5 (regla del combate, solo local, congelado, OnHurt/Kill,
  Combo maximo, los tres hooks de las subclases, tarjeta solo final, titulo, rareza, las siete
  lineas, las condiciones de subclase, el alto del panel). Rotos el hook de Retaliate, la regla
  local y el alto: atrapados. CHANGELOG 0.4 en las dos descripciones.
- Pendientes: la lente de balance del Escudero ahora se lee al final de cada jefe (cuanto
  absorbio, cuanto devolvio, cuanto le costo) -- el dueno puede juzgar con numeros.

## 2026-09-18 - Codice: columna TIME, la lente de balance

- Dueno, para la 0.4: "solo necesito verificar bien el balanceado del escudero". En la tabla BY
  RARITY del Codice, una columna TIME: los segundos que el arma que llevas en la mano tardaria
  en matar al jefe en esa rareza (vida media de la banda contra defensa media), y bajo la tabla
  "TIME: to kill it with <arma> (an estimate: every hit lands, nothing else hits it)"; sin arma
  en mano, "--" y la pista de sostener una.
- BossLogUI.EstimateDps(player, item, defense) es publico para reutilizarlo: dano del tooltip
  (GetWeaponDamage) menos la mitad de la defensa (como reciben los NPC), minimo 1; un escudo pulsa
  a 60 / (intervalo x AuraPulseMultiplier del Guardian); cualquier otra arma 60 / (useAnimation /
  velocidad de ataque total) x (1 + crit). No tiene en cuenta esquivas, inmunidad ni firmas: es
  para comparar un arma contra una rareza, no una promesa.
- Tests: BossLog ampliado (columna, formula del DPS con sus tres ramas, la llamada con la
  banda media; roto por la mitad de defensa: atrapado). CHANGELOG 0.4 en las dos descripciones.

## 2026-09-18 - La barra de EXP nunca sobre la barra rapida (reporte de un jugador)

- austinblacka1216 en la pagina del Workshop: "the xp bar is covering some of the items on the
  hotbar". La fila superior (EXP + panel de clase, 750 px) se centraba en pantalla, y en una
  pantalla estrecha o con la UI grande el centro ES la barra rapida: a 1366 px de ancho la fila
  empezaba en x=308, sobre las ranuras 6-10.
- EterniaUI.TryGetTopRowPanel: con el inventario cerrado la fila nunca empieza a la izquierda
  del borde derecho de la hotbar (HotbarRightEdge = 560 en espacio de UI: 20 + 10 x 52 y un
  hueco), y cada panel de la fila pide su propio sitio antes de los corazones
  (TopRightReserveHearts = 380) en vez de esconderse la fila entera: la barra de EXP, primera,
  se queda mientras quepa, y el panel de clase es el que se aparta en pantallas justas. Se fue
  el Clamp de X que podia devolver un panel sobre la hotbar.
- Tests: ExpBarPlacement ampliado (constantes, la regla del borde, el sitio por panel; roto
  quitando la regla: atrapado). CHANGELOG 0.4 en las dos descripciones.

## 2026-09-18 - 0.3 publicada (17-09 por la tarde); se abre la 0.4

- Verificado como manda la regla: la copia del Workshop es un .tmod 0.3 de 620 archivos cuyo
  description.txt es el de 1be5e84 (tools/tmod-inspect.ps1), y las notas de cambios de Steam
  registran la subida el 17-09. La 0.3 publicada = el Peleador terminado y todo lo de la 0.3
  hasta 1be5e84; NADA del pase del Guardian ni el Codice por rareza (todo del 18-09) esta
  publicado. El dueno lo confirmo ("digo seria la 0.4").
- build.txt 0.4; STATE OF THE MOD (0.4) en las dos descripciones; CHANGELOG: entrada 0.4
  (Guardian: Bastion, arbol, Rampart, familia, firmas, stat de dano, radio; Codice por rareza)
  y la 0.3 colapsada a lo que salio (Workshop 7 033 caracteres); README "Estado (0.4)".
- La pagina del Workshop sigue con la descripcion de la 0.1 tras la subida de la 0.3:
  confirmado que tML no la refresca al actualizar; hay que pegarla a mano.
- Comentarios nuevos en la pagina (austinblacka1216, 18-09): "the xp bar is covering some of
  the items on the hotbar" (bug a mirar en 0.4) y "needs passives with other classes besides
  warrior so you can play with friends" (la hoja de ruta ya va por ahi: primero los Guerreros).

## 2026-09-18 - El dano de los escudos baja: bases al ~55 % y un punto por cada 6 de defensa

- Dueno, con Soulstone e Iron Shield y la rama hasta Unbreakable: "siento que el dano de los
  escudos esta muy alto... tiene mas de 30 de dano para ser un arma inicial". La cuenta: 21 de
  base + 44/3 = 15 por la defensa, x1.3 de nodos y bonos = 46. Dos culpables: las bases (los
  escudos nacieron al doble del DPS de una espada de su nivel, cuando el aura obligaba a
  abrazar; ya no obliga) y la conversion de defensa (un punto por cada 3 favorece demasiado el
  principio).
- Bases x0.55: Wooden 16 -> 9, Iron 21 -> 12, Corrupt 27 -> 15, Glacial 31 -> 17, Ember 36 -> 20,
  Holy 44 -> 24, Training 55 -> 30, Mythril 60 -> 33, Hallowed 74 -> 41, Nightfall 88 -> 48,
  Plaguebringer 104 -> 57, Luminite 128 -> 70, Eternal Aegis 156 -> 86. Conversion: un punto de
  dano base por cada 6 de defensa (DefenseToBaseDamage = 1f / 6f). El mismo Iron Shield con
  el mismo kit: (12 + 7) x 1.3 = ~25. Final (Aegis, 93 def, todo): ~100 x 2.6 = 264 por pulso,
  ~1 100 DPS en area a 50 bloques, por debajo del Peleador con las cinco puertas.
- Tests: ShieldArsenal (progresion y topes se cumplen), WeaponBalance (el Training Shield 30
  sigue por encima del mejor cuerpo a cuerpo pre-hardmode, 27), ShieldAura (1f / 6f). Guia
  (§1, tabla, Wall of Flesh), CHANGELOG 0.3 en las dos descripciones.

## 2026-09-18 - El dano de los escudos baja: bases al ~55 % y un punto por cada 6 de defensa

- Dueno, con Soulstone e Iron Shield y la rama hasta Unbreakable: "siento que el dano de los
  escudos esta muy alto... tiene mas de 30 de dano para ser un arma inicial". La cuenta: 21 de
  base + 44/3 = 15 por la defensa, x1.3 de nodos y bonos = 46. Dos culpables: las bases (los
  escudos nacieron al doble del DPS de una espada de su nivel, cuando el aura obligaba a
  abrazar; ya no obliga) y la conversion de defensa (un punto por cada 3 favorece demasiado el
  principio).
- Bases x0.55: Wooden 16 -> 9, Iron 21 -> 12, Corrupt 27 -> 15, Glacial 31 -> 17, Ember 36 -> 20,
  Holy 44 -> 24, Training 55 -> 30, Mythril 60 -> 33, Hallowed 74 -> 41, Nightfall 88 -> 48,
  Plaguebringer 104 -> 57, Luminite 128 -> 70, Eternal Aegis 156 -> 86. Conversion: un punto de
  dano base por cada 6 de defensa (DefenseToBaseDamage = 1f / 6f). El mismo Iron Shield con
  el mismo kit: (12 + 7) x 1.3 = ~25. Final (Aegis, 93 def, todo): ~100 x 2.6 = 264 por pulso,
  ~1 100 DPS en area a 50 bloques, por debajo del Peleador con las cinco puertas.
- Tests: ShieldArsenal (progresion y topes se cumplen), WeaponBalance (el Training Shield 30
  sigue por encima del mejor cuerpo a cuerpo pre-hardmode, 27), ShieldAura (1f / 6f). Guia
  (§1, tabla, Wall of Flesh), CHANGELOG 0.3 en las dos descripciones.

## 2026-09-18 - El dano de los escudos baja: bases al ~55 % y un punto por cada 6 de defensa

- Dueno, con Soulstone e Iron Shield y la rama hasta Unbreakable: "siento que el dano de los
  escudos esta muy alto... tiene mas de 30 de dano para ser un arma inicial". La cuenta: 21 de
  base + 44/3 = 15 por la defensa, x1.3 de nodos y bonos = 46. Dos culpables: las bases (los
  escudos nacieron al doble del DPS de una espada de su nivel, cuando el aura obligaba a
  abrazar; ya no obliga) y la conversion de defensa (un punto por cada 3 favorece demasiado el
  principio).
- Bases x0.55: Wooden 16 -> 9, Iron 21 -> 12, Corrupt 27 -> 15, Glacial 31 -> 17, Ember 36 -> 20,
  Holy 44 -> 24, Training 55 -> 30, Mythril 60 -> 33, Hallowed 74 -> 41, Nightfall 88 -> 48,
  Plaguebringer 104 -> 57, Luminite 128 -> 70, Eternal Aegis 156 -> 86. Conversion: un punto de
  dano base por cada 6 de defensa (DefenseToBaseDamage = 1f / 6f). El mismo Iron Shield con
  el mismo kit: (12 + 7) x 1.3 = ~25. Final (Aegis, 93 def, todo): ~100 x 2.6 = 264 por pulso,
  ~1 100 DPS en area a 50 bloques, por debajo del Peleador con las cinco puertas.
- Tests: ShieldArsenal (progresion y topes se cumplen), WeaponBalance (el Training Shield 30
  sigue por encima del mejor cuerpo a cuerpo pre-hardmode, 27), ShieldAura (1f / 6f). Guia
  (§1, tabla, Wall of Flesh), CHANGELOG 0.3 en las dos descripciones.

## 2026-09-18 - Todos los nodos de Defensa ensanchan el aura; sin tope en el final

- Dueno: "ya no importa que el limite sea 40; solo me gustaria que en el arbol la mayoria de
  nodos te den aumento de porcentaje de tamano del radio del aura". Los diecinueve nodos llevan
  radio: Shield Training 20, Iron Wall 30 y Bulwark 10 (el dueno pidio ese cambio de sitio:
  "en Iron Wall haz que sea de 30 % y que el Bulwark sea de 10 %"), Aegis 15, Anvil 15, y +10 %
  cada uno de los otros catorce -> +230 % con la rama entera (GuardianPlayer.AuraRadiusMultiplier,
  una linea por nodo para que los tests de cobertura lo sigan viendo; textos en PassiveRegistry
  y tabla de la guia). Las bases de los escudos no cambian (Eternal Aegis 210 px): el final con
  todo pasa de 50 bloques (110 clavado); el arbol es la mayor fuente de alcance del Guardian.
- CHANGELOG 0.3 en las dos descripciones.

## 2026-09-18 - El radio crece a lo largo de toda la rama de Defensa

- Dueno: "en los nodos que ya existen del arbol agregales tambien mas rango de aura, porque
  solo al principio tienes y ya despues no". Antes solo Shield Training (+20 %) y Bulwark
  (+30 %). Ahora ademas: Iron Wall +10 %, Fortress Body +10 %, Aegis +15 %, Stonewall +10 %,
  Last Bastion +10 %, Riposte +10 %, Phalanx +10 % -> +125 % con toda la rama
  (GuardianPlayer.AuraRadiusMultiplier; textos en PassiveRegistry; tabla de la guia).
- Para que el final siga siendo 40 bloques con el equipo completo, las bases de los escudos
  post-Moon Lord vuelven a 210 px (Eternal Aegis, 13 bloques; x3.04 = 39.9) y 180 px (Luminite,
  11.25; 34 con la marea). Curva resultante sin Bastion: Wooden con los cuatro primeros nodos
  ~14 bloques; Hallowed + Wardplate + nodos hasta Stonewall de Guardian ~23; final 40.
- CHANGELOG 0.3 en las dos descripciones.

## 2026-09-18 - El aura del final: 40 bloques tras Moon Lord

- Dueno: "quiero que al final el tamano del radio, ya cuando venzas a Moon Lord, sea de 40
  bloques de radio". Con todo el equipo final (Eternal Aegis 194 px, Rampart, Adamant Covenant
  +40 %, Shield Training +20 %, Bulwark +30 %, el +15 % del Guardian y el +24 % del nivel
  Perfecto) llegaba a 28. Suben las bases de los dos escudos post-Moon Lord, que son los que
  se ganan al vencerlo: Eternal Aegis 194 -> 280 px (17.5 bloques; x2.29 = 40.1) y Luminite
  Barrier 180 -> 240 px (15; 34 con la marea entre 29 y 46). El resto de la escalera queda
  igual; el Bastion sigue doblando (80 bloques clavado, la pantalla entera).
- Guia (intro y tabla), comentario de la interfaz, CHANGELOG 0.3 en las dos descripciones.

## 2026-09-18 - Los nodos de radio del arbol, al doble

- Dueno, tras el x1.2: "ya esta mejor; ahora incrementa el porcentaje que te da del rango de
  aura en el arbol de pasivas". Shield Training +10 -> +20 % de radio, Bulwark +15 -> +30 %
  (GuardianPlayer.AuraRadiusMultiplier, textos en PassiveRegistry, tabla de la guia). Con los
  dos, el aura de cualquier Guerrero llega 1.5x su base (Wooden 8.1 -> 12 bloques); el
  Guardian suma su +15 % y el Bastion dobla.
- CHANGELOG 0.3 en las dos descripciones.

## 2026-09-18 - El radio del aura, otro x1.2 ("como para empezar con el rey slime")

- Dueno, tras el x1.5: "haz el radio un poco mas grande, siento que le falta poquito mas como
  para empezar con el rey slime". Los trece escudos x1.2 mas (Wooden 108 -> 130 px = 8.1
  bloques; Glacial 162 = 10; Holy 187 = 11.7; Eternal Aegis 194 = 12.1; default de la interfaz
  80). En total x1.8 sobre el diseno original; el Bastion (x2) con arbol y accesorios llega a
  los 30-40 bloques en el final, del orden de la Aniquilacion del Espadachin (50).
- Guia (intro y tabla), CHANGELOG 0.3 en las dos descripciones. Perilla siguiente si aun falta:
  un nodo de radio en el arbol, no otro global.

## 2026-09-18 - Menos defensa plana en la rama de Defensa; el aura llega 1.5x mas lejos

- Dueno, jugando un Guerrero de nivel 11 con Shield Training, Iron Wall, Fortress Body, Bulwark y
  Unbreakable: "me gustaria que le bajaras un poco la defensa que te da el arbol de pasivas y
  siento yo que el rango del aura es muy poco para enfrentarse a un boss".
- Rama de Defensa (EterniaStatsPlayer + textos en PassiveRegistry): Shield Training +3 -> +2 def,
  Iron Wall +6 -> +4, Bulwark +8 -> +5, Aegis +8 -> +5 (los ocho nodos daban +25 de defensa
  plana, ahora +16); Fortress Body 10 -> 6 % de reduccion, Unbreakable 8 -> 5 %, Stonewall
  6 -> 4 % (24 % -> 15 %). Con la defensa entrando ahora como dano base del escudo, la rama
  pagaba doble; su parte de aura (dano, radio, ritmo) no se toca.
- Radio del aura x1.5 en los trece escudos (Wooden 72 -> 108 px = 6.75 bloques ... Eternal Aegis
  108 -> 162 px = 10 bloques; el default de la interfaz 44 -> 66). Sigue habiendo razon para
  pegarse: el 10 % de guardia y la Guardia por golpes recibidos son del abrazo. Las firmas que
  usan "2x el radio" (astillas, estrella) crecen con el.
- Guia (intro, tabla de escudos, tabla de nodos), CHANGELOG 0.3 en las dos descripciones.

## 2026-09-18 - La defensa entra como dano BASE del escudo (+1 por cada 3), no como porcentaje

- Dueno, con captura: Guerrero base, 25 de defensa, Wooden Shield "20 shield damage": "mira
  sigue estando igual". A +1 % por cada 4 de defensa, 25 de defensa eran +6 % sobre 16 = un
  punto, y una pieza nueva (4-5 de defensa) no movia el numero. El escalado existia y era
  invisible.
- GuardianPlayer: la defensa entra como Base del stat ShieldDamage (Player.GetDamage<Shield
  Damage>().Base += defensa / 3; DefenseToBaseDamage = 1f / 3f) para cualquier Guerrero activo;
  los porcentajes (accesorios, arbol, el cuarto del Guardian) siguen en ShieldDamageBonus.
  ApplyTo = (base + defensa/3) x porcentajes: 25 de defensa -> 16 pasa a 24 (30 de Guardian);
  93 -> 156 pasa a 187; cada pieza mueve el numero 1-2 puntos a cualquier nivel.
- AuraDamageMultiplier() pasa a ser la parte porcentual del stat (Additive x Multiplicative),
  sin la base: la Represalia y el Tremor ya llevan su propio termino de defensa (x3) y no debian
  cobrarla dos veces.
- Tests: ShieldAura repinado (Base, porcentajes, multiplicador; roto por la base: atrapado).
  Guia (§1), CHANGELOG 0.3 en las dos descripciones.

## 2026-09-18 - El escudo de cualquier Guerrero escala con su defensa

- Dueno, con el build de las 09:45 (que ya llevaba la clase ShieldDamage; comprobado sacando la
  DLL del .tmod con tools/tmod-inspect.ps1): "cuando me pongo armadura el dano del escudo no
  cambia". El escalado con la defensa era SOLO del Guardian promovido con el Alma puesta; un
  Peleador, un Guerrero sin promocion o sin Alma veia el numero quieto.
- GuardianPlayer.ShieldDamageBonus: cualquier Guerrero activo con escudo suma +1 % por cada 4 de
  defensa (DefenseToAuraDamage = 0.01f / 4f, una constante); la promocion suma el cuarto plano.
  Es coherente con "las ramas funcionan antes de la promocion": un escudo escala con la armadura
  que lleva detras desde el primer dia.
- Tests: ShieldAura repinado. Guia (§1), CHANGELOG 0.3 en las dos descripciones.

## 2026-09-18 - El dano del escudo es un stat del arma (clase ShieldDamage)

- Dueno: "me pongo armadura pero no veo que el numero del dano cambie". El escalado del aura
  con la defensa (x1.25 + 1 % por cada 4 de defensa, mas arbol, accesorios y sets) se aplicaba
  DENTRO del aura al pulsar, asi que el tooltip del escudo no se movia. Misma solucion que con
  el Combo en los punos (3be25c1): convertirlo en un stat del arma.
- Content/DamageClasses/ShieldDamage.cs (nuevo): clase de dano propia de los escudos; hereda
  todos los modificadores Generic (Power, "all damage") y ningun efecto de clase; sin criticos
  ni linea de velocidad en el tooltip. Localizacion: DamageClasses.ShieldDamage.DisplayName =
  "shield damage" (hunk propio en en-US.hjson; las lineas de tML siguen sin stagear).
- GuardianPlayer: AuraDamageMultiplier() se parte en ShieldDamageBonus() (el bono: accesorios +
  arbol para cualquier Guerrero; el cuarto y la defensa para el promovido) aplicado cada frame
  como Player.GetDamage<ShieldDamage>() en PostUpdateEquips, y AuraDamageMultiplier() que ahora
  LEE ese stat (GetTotalDamage<ShieldDamage>().ApplyTo(1f)) para la Represalia, el Tremor y el
  readout. El aura pega con owner.GetWeaponDamage(HeldItem) en cada pulso (vivo: el Temper del
  Iron Shield y una pieza que te pongas a mitad de canal cuentan), no con Projectile.damage
  fijado al levantar el escudo. ShieldWeapon: Item.DamageType = ShieldDamage; los proyectiles
  de las firmas y los golpes del aura/Represalia van en esa clase; PulseDamage() es el numero
  del arma.
- SoulRules: la clase se trata como neutral POR NOMBRE (NeutralClassNames = { "ShieldDamage" })
  porque tests/SoulRulesBehaviorSmokeTest.ps1 compila SoulRules.cs a solas, sin los tipos del
  mod; CountsAsClass(Melee) sigue siendo falso (no hereda efectos).
- ShieldDamage.cs vivio un momento en Content/Items y ItemSprite lo tomo por un item sin
  textura: Content/DamageClasses/ es su sitio.
- Tests: ShieldAura repinado (stat aplicado, multiplicador que lee el stat, aura con
  GetWeaponDamage; roto por el stat y por la lectura viva: los dos atrapados), ShieldArsenal
  (clase en la base). 158/158. Guia (§1), CHANGELOG 0.3 en las dos descripciones (Workshop
  7 657 caracteres).

## 2026-09-18 - Guia del Guardian y enlaces

- docs/guardian-guide.md (nueva, en espanol como las otras dos): que eres, la Q (Guardia,
  Bastion, Represalia con la formula), los tres niveles, los 19 nodos + keystone con costes, los
  13 escudos con dano/ritmo/radio/firma/obtencion, la escalera de armadura, la familia de
  accesorios con recetas, stats, jefe a jefe pre-HM y HM, errores comunes. Nota de estado: pase
  completo, sin jugar en vivo; el Eternal sigue avisando de que esta en construccion.
- README (Estado 0.3, fila de la guia, nota del Guardian en "En proceso"), description.txt y
  description_workshop.txt (GUIDES nombra la guia del Guardian; Workshop 7 437 caracteres);
  ModMetadata exige el enlace a docs/guardian-guide.md en el README.

## 2026-09-18 - Trece escudos, trece firmas, trece siluetas

- Cuarto tramo del pase del Guardian, el espejo de "cada puno una mano y una firma" (9319321):
  la linea de escudos era una silueta recoloreada trece veces con debuffs vanilla por
  personalidad. Ahora cada escudo tiene una FIRMA con nombre (en el tooltip, en azul de
  Guardia) y su propia forma.
- Base comun nueva: Content/Items/Weapons/Guardian/ShieldWeapon.cs (ModItem + IShieldWeapon:
  SetShieldDefaults, el Shoot que no apila auras, ModifyTooltips con la linea "SIGNATURE -
  NOMBRE: texto", y los ayudantes FoesInReach / Throw / PulseDamage para las firmas que lanzan
  cosas). Item.damage se escribe en cada escudo a la vista (los tests de arsenal y balance lo
  leen del archivo). IShieldWeapon gana AuraRadiusMult(owner), PulseDamageMult(owner) y
  OnAuraPulseResolved(owner, landed); el aura los aplica y cuenta el pulso acertado
  (ShieldPlayer.PulsesLanded) ANTES de avisar a la firma.
- Estado: ShieldPlayer (PulsesLanded, Temper, Resonance; se borra al bajar el escudo; Temper
  se aplica como defensa) y Content/NPCs/ShieldMarksNPC.cs (Chill x3 -> congela 40 ticks,
  jefes 15; Rot 4 de penetracion por pila para TODOS los golpes, 5 pilas; Plague +4 % de dano
  recibido por pila, 5 pilas; cada marca dura 6 s desde el ultimo pulso).
- Las firmas: Madera SPLINTERS (cada tercer pulso acertado lanza 3 flechas de madera vanilla a
  2x el radio, mitad de un pulso) - Hierro TEMPER (+1 def por pulso acertado, tope 8) - Glacial
  FROST (ralentiza + frostburn; 3 pulsos seguidos congelan) - Corrupto ROT (ya no da Ichor:
  quita armadura para todos) - Ascua ERUPTION (On Fire; cada cuarto pulso 5 BallofFire en
  abanico) - Sagrado SANCTUARY (Ironskin 2 s + cura a aliados dentro del aura) - Entrenamiento
  DISCIPLINE (Guardia +25 % en HoldItem) - Mitrilo RESONANCE (+5 % por pulso acertado seguido,
  tope 8; uno fallido rompe la racha) - Hallowed RADIANCE (una HallowStar al enemigo MAS lejano
  a 2x el radio por pulso acertado) - Nightfall ECLIPSE (de noche +25 % radio, +20 % dano) -
  Plaguebringer PLAGUE (pilas) - Luminite LUNAR TIDE (el radio respira 0.85-1.35 en 4 s con el
  reloj del mundo; en la cresta >=1.2 +20 % dano) - Eternal Aegis AEGIS (la Represalia devuelve
  una vez mas: AccReturnMultBonus +1, y llega 2x). Los proyectiles vanilla se marcan Generic al
  nacer para no tocar las reglas del Alma.
- GuardianPlayer.ReturnMult() es la unica fuente del multiplicador de retorno (x2, x3 con la
  keystone, +bonus del Aegis); la Represalia y el readout lo leen.
- Formas (tools/gen_items.ps1, Shp-Shield con switch -regex por nombre): broquel, escudo de
  calor, cometa, placa dentada con ojo, cresta de llamas, disco solar con ocho rayos, torre,
  umbo con riel superior, placa alada, eclipse (disco mordido por su sombra), paves con espina,
  cristal hexagonal, disco con gema y cuatro puntas (el Eternal se parecia al Sagrado hasta las
  puntas). Solo cambiaron los 12 PNG de escudos (+ Wooden por los clavos).
- Tests: ShieldArsenal reescrito (base comun, ganchos de la interfaz, orden en el aura, estado
  y marcas, firma + gancho por escudo, silueta por nombre en el generador; roto por un gancho y
  por una forma: los dos atrapados); GuardianBastion apunta a ReturnMult(). 158/158.
- docs/item-sprites.md (fila de escudos, 50 accesorios); CHANGELOG 0.3 en las dos descripciones
  (Workshop 7 401 caracteres).

## 2026-09-18 - Rampart (tercer set del Escudero) y la familia de accesorios del escudo

- Tercer tramo del pase del Guardian: la escalera de armadura y la familia de accesorios, al
  nivel de las del Peleador y el Espadachin.
- **Rampart** (Content/Items/Armor/RampartSet.cs; Beetle Husk + Nullsteel + Alma de Poder tras
  Golem, como Titanfist y Carnifex): 24/32/23 de defensa base + 4/6/4 por pieza, +10 % de dano
  de aura (casco), +6 % de reduccion (peto), +4 regen y +6 % velocidad (grebas). Bonus de set:
  el Bastion dura un 25 % mas, la Represalia llega un 25 % mas lejos y la Guardia sube un 20 %
  mas rapido (los primeros equipos que tiran de AccBastionDurationMult / AccRetaliationRadiusMult
  / AccGuardGainMult). El aura y la Represalia escalan con la defensa, asi que cada punto es dano.
- Aspecto: nueva opcion `cross` del `greathelm` en tools/gen_armor.ps1 -- yelmo de cubo: aro
  plano mas ancho que la corona (y=4, x6-14), carrilleras fuera de la calota (x=4 y x=16) y
  visor en cruz encendido (acento 96C8FF, la luz de la Guardia); hierro oscuro 3A3F4A. La
  primera version pintaba solo dentro de la calota y ArmorSpriteQuality la rechazo: misma
  silueta casco+peto que Steelbound ("one set in two palettes"); el aro y las carrilleras le
  dan la suya. El generador es determinista: regenerar los 29 sets solo anadio los 6 PNG de
  Rampart (+3 en docs/armor-reference).
- **Familia de escudo** (Content/Items/ShieldFamily.cs, espejo de ComboFamily y CrimsonTrailFamily):
  Bulwark Charm -> Aegis Core / Resonating Ward -> **Wardstone** (Core + Ward + 10 clorofita
  en yunque de mitrilo: +30 % dano de aura, pulsos x0.7, +25 % radio, +13 def, y lo suyo: la
  Guardia sube un 15 % mas rapido) -> **Adamant Covenant** (Wardstone + Eternal Bulwark + 8
  lunar en el Manipulador: +50 % aura, x0.7 pulsos, +40 % radio, Guardia +15 %, +12 % cuerpo a
  cuerpo, +25 def, los regalos del Bulwark al Peleador y al Espadachin, y lo suyo: la Represalia
  pega un 25 % mas). Cada pieza rechaza lo que absorbe en las dos direcciones; los tres
  covenants se rechazan entre si (ComboFamily y CrimsonTrailFamily actualizadas; el Bulwark
  hace AND de las tres familias).
- Sprites (tools/gen_items.ps1): paletas `Wardstone` (4A5A7A / 96C8FF) y `Adamant` (3A3F4A /
  96C8FF); la Wardstone es un `prism` (piedra tallada) y el Adamant Covenant una `medal`,
  porque la familia entera son placas y una tercera placa azul no se distinguia del Ward.
- Tests: SubclassArmor (escalera del Guardian Steelbound/Wardplate/AegisBulwark/Rampart con las
  reglas de familias y pintura; Rampart en la lista de cascos unicos; pins del set y de la
  opcion `cross`); nuevo tests/ShieldFamilySourceSmokeTest.ps1 (sumas de las partes, recetas,
  absorcion en las tres familias, sprites y formas); Accessory (Wardstone -> AccGuardGainMult,
  AdamantCovenant -> AccRetaliationMult; los cuatro ganchos nuevos de GuardianPlayer);
  ArmorSpriteQuality y SpriteLight a 29 sets / 87 iconos. 158/158.
- docs/armor-design.md: fila de Rampart, opcion `cross`, 29 sets. CHANGELOG 0.3 en las dos
  descripciones; el del Workshop reescrito mas compacto (7 164 caracteres).

## 2026-09-18 - La rama de Defensa escrita hasta la keystone: once nodos del Escudero

- Segundo tramo del pase del Guardian. La rama tenia 8 nodos reales y 12 de relleno generado;
  ahora son 19 escritos + keystone (BranchTarget 20), como Combo y Sangrado. Cada nodo nuevo
  cambia COMO funciona el muro y no repite lo que dan armadura y accesorios (dano/radio/ritmo
  del aura, duracion por porcentaje):
  Shield Wall (4) Guardia +25 % mas rapida - Held Ground (4) Bastion +1 s - Riposte (5) el
  reflejo llega 1.5x - Steadfast (5) la Guardia no se desangra con el escudo abajo -
  Counterweight (5) Represalia +25 % de alcance y doble empuje - Iron Resolve (6) clavado, -10 %
  de dano recibido - Unyielding (6) Represalia +20 % - Aftershock (6) segunda explosion a la
  mitad un segundo despues - Phalanx (6) con el escudo en alto, -10 % de dano recibido - Tremor
  (7) clavar el escudo golpea a todo en el radio del reflejo por 3x la defensa - Anvil (7) cada
  golpe contado clavado pesa 1.5x.
- Keystone Immovable Object rehecha: era +15 % de reduccion por -25 % de velocidad (un precio
  que pagaba una clase que tiene que pegarse al enemigo). Ahora es condicional como FRENZY: con
  el escudo en alto, +15 % de reduccion y sin knockback (cualquier Guerrero con escudo), y la
  Represalia devuelve TRIPLICADO (el promovido). KeystonePlayer ya no la aplica plana.
- Archivos: PassiveRegistry.cs (nodos y texto de la keystone), GuardianPlayer.cs (Shield Wall,
  Steadfast, Riposte, Phalanx, keystone en PostUpdateEquips), GuardianSkillPlayer.cs (Held
  Ground, Tremor, Anvil, Iron Resolve, Counterweight, Unyielding, Aftershock, keystone; el golpe
  refactorizado en Burst(), que comparten Represalia, Aftershock y Tremor; Shockwave()),
  GuardianBastion.cs (KeystoneReturnMult 3, AftershockDelay 60 / Fraction 0.5,
  TremorDefenseToDamage 3 / Knockback 6; RetaliationDamage acepta el multiplicador de retorno),
  KeystonePlayer.cs.
- Tests: GuardianBastion ampliado (los once ganchos, la keystone en sus tres sitios, el texto,
  19 nodos en la rama; roto por Anvil y por la keystone plana: los dos atrapados);
  PassiveRuntimeCoverage acepta HasDefensePassive como envoltorio con nombre;
  PassiveTreeDepth: WarriorPassives 70 -> 81. 157/157. CHANGELOG 0.3 en las dos descripciones
  (Workshop 7 647 caracteres: el siguiente tramo tendra que compactar).

## 2026-09-18 - El Guardian tiene Q: Guardia, Bastion y Represalia

- Dueno, tras la revision del Escudero ("checa la siguiente subclase del escudo"): "si hazlo".
  El Guardian no tenia habilidad (la ficha decia "Skill: READY" sobre nada) y su reflejo --cada
  golpe recibido devuelto a todo alrededor-- era invisible y automatico.
- Archivos: Content/Progression/GuardianBastion.cs (nuevo; numeros y textos, unica fuente),
  Content/Players/GuardianPlayer.cs (Guardia, ganchos Acc*, aura para cualquier Guerrero),
  Content/Players/GuardianSkillPlayer.cs (nuevo; el Bastion y la Represalia),
  Content/UI/GuardianBastionUI.cs (nuevo; readout + pantalla), DefensiveAuraProjectile.cs (el
  anillo dibujado, campanada al armarse, tic al acertar, cuenta de aciertos), SoulUI.cs,
  AwakeningCeremony.cs, EternalNPC.cs, SubclassEffectsPlayer.cs.
- Mecanica: GUARDIA (0-100) sube solo con el escudo en alto: +4 por pulso que acierta (+1 por
  enemigo extra, tope 8) y +12 por golpe recibido; abajo, 2 s de gracia y luego -1 cada 4 ticks.
  Con Guardia llena y escudo en alto, Q CLAVA el escudo (BASTION, 240 ticks): velocidad X a
  cero y controles de movimiento tragados en PreUpdateMovement, noKnockback, +20 % resistencia,
  aura x2 de radio y x0.5 de intervalo (via los multiplicadores de GuardianPlayer), y cada golpe
  recibido se cuenta por su SourceDamage (antes de la defensa). Termina por tiempo, por bajar el
  escudo o por pulsar Q otra vez, y termina con la REPRESALIA: (absorbido x2 + defensa x3) x
  multiplicador del aura, a todo en 1.5x el radio del reflejo (270 px), knockback 8; Plantera:
  aturde 90 ticks (jefes 30); Moon Lord: cura el 10 % de lo devuelto (tope 25 % de la vida).
  Cooldown 180 ticks; la Guardia se gasta al clavar.
- El aura se dibuja (segmentos de MagicPixel: nitido a cualquier radio, sin textura): tenue al
  armarse, encendido despues, destello + segundo anillo hacia fuera en cada pulso que acierta,
  dorado con anillo interior clavado. Sonidos: DD2_DefenseTowerSpawn al armarse, un tic
  DD2_WitherBeastAuraPulse al acertar, thud al clavar, DD2_ExplosiveTrapExplode en la Represalia.
- Readout sobre el jugador (GuardianBastionUI): barra de Guardia de 13 segmentos, pill BASTION
  READY / RAISE A SHIELD, en el Bastion su propia barra y "ABSORBED n -> RETURNS m" con la misma
  formula, y la linea del reflejo por nivel (HALF / FULL + STAGGER / x1.5, 18 TILES). Pantalla:
  lavado dorado + golpe de camara al clavar; flash blanco-dorado + golpe segun el dano y el
  numero en la Represalia.
- La rama de Defensa y los accesorios de escudo moldean el aura de CUALQUIER Guerrero antes de
  la promocion (como Combo y Sangrado); el cuarto plano y el escalado con defensa siguen siendo
  del promovido. El +8 de defensa duplicado (ResetEffects + SubclassEffectsPlayer) queda en uno,
  con el +5 de regen al lado, y la ficha ya cuadra. El aturdimiento del reflejo a jefes baja a un
  tercio (un jefe pega cada segundo; un aturdimiento entero por golpe lo dejaba quieto).
- Textos: Despertar (como sube la Guardia y que hace Q), lecciones de Plantera y Moon Lord
  (STUNS / HEALS), linea de crecimiento del Eterno para el Guardian, ficha (gauge = Guardia,
  detalle de la habilidad, fuentes de reduccion "Shield up (guard)" y "Bastion (planted)").
- Tests: nuevo tests/GuardianBastionSourceSmokeTest.ps1 (numeros, flujo, gating, readout,
  ficha, ceremonias; roto por la formula, por el owner-only y por el stun de jefes: los tres
  atrapados); ShieldAura repinado (PreDraw dibuja el anillo y nunca la textura; el cuarto tras la
  promocion); OverlayClamp con GuardianBastionUI. 157/157. CHANGELOG 0.3 en las dos
  descripciones (el del Workshop reescrito mas compacto: 7 311 caracteres).
- Pendiente del pase: firmas y formas por escudo, tercer set y fusion final, 20 nodos reales y
  keystone sin coste que pelee con la clase, capas de profundizacion, guia, balance en vivo.

## 2026-09-17 - Verificacion de la 0.3: lo publicado como 0.2 es eeb8876, y el CHANGELOG lo decia mal

- Dueno: "verifica todo de la 0.3". Compilacion limpia (0 avisos), 155/155 tests, build.txt 0.3,
  las dos descripciones con STATE (0.3) y la entrada 0.3, docs y memoria al dia. Lo que NO
  cuadraba estaba fuera del repo:
  - Las notas de cambios de Steam (id 3801748753) tienen dos subidas: 0.1 el 14-09 y 0.2 el
    **16-09 a las 12:00**. La copia del Workshop en `steamapps/workshop/content/1281930/` es un
    .tmod 0.2 cuyo description.txt es byte a byte el de eeb8876 (16-09 11:58). Es decir: la 0.2
    publicada = First Steps, firmas de los punos, barra de EXP y aviso del Eterno. NADA de lo
    hecho desde las 12:31 del 16-09 (Combo pre-hardmode, alcance, Gancho, puertas, ceremonia,
    nodos, armaduras, panel de stats, ficha, Peleador terminado, relumbrado, Sangre 1.5%) esta
    publicado, aunque el CHANGELOG lo atribuia a la 0.2 (se escribio conforme se hacia, dando
    por hecho que la 0.2 se subiria al final). "Ya publique la 0.2, me pase" era eso: la habia
    subido antes de todo el dia de trabajo.
  - Movido al bloque 0.3 en description_workshop.txt (7 061 caracteres, 839 de margen) y en
    description.txt; la 0.2 queda con sus cuatro puntos reales.
  - La pagina del Workshop sigue mostrando la descripcion de la 0.1 (commit 37a603c: "Twelve
    subclasses", sin FIRST STEPS, sin GUIDES, sin STATE ni CHANGELOG): la subida de la 0.2 no
    la cambio. Hasta que se pegue a mano en Steam (Editar > Descripcion, el contenido de
    description_workshop.txt), la pagina no dice nada de lo que se escribio para ella. Al
    publicar la 0.3, comprobar si tML la refresca; si no, pegarla a mano en cada version.
  - Mods/ETERNIA.tmod es un build 0.2 de las 16:00 de hoy: sin relumbrado de 538 sprites,
    sin Sangre 1.5% y sin el Peleador terminado. Hace falta Build + Reload para ver la 0.3.
- Regla (decision-log): una version se cierra con lo que hay en el .tmod subido, no con lo
  commiteado; cuando el dueno diga "ya publique", mirar las notas de cambios de Steam y la copia
  del Workshop antes de mover el CHANGELOG.
- Nuevo `tools/tmod-inspect.ps1` (cabecera, lista de archivos y extraccion de un archivo
  empaquetado de un .tmod, sin abrir el juego) con `tests/TmodInspectSourceSmokeTest.ps1`, que
  lo ejecuta contra Mods\ETERNIA.tmod cuando existe (roto dos veces para comprobarlo: sin inflar
  y sin leer el nombre).
- Verificacion: ModMetadata y ReleaseState en verde; la bateria completa 156/156.

## 2026-09-17 - 0.2 publicada; se abre la 0.3

- Dueno: "ya publique la 0.2". build.txt pasa a 0.3; las dos descripciones abren la entrada
  "0.3 (2026-09-17)" y, siguiendo la regla del tope de Steam, el bloque de 0.2 del Workshop se
  colapsa a un resumen (de ~5 400 a ~1 000 caracteres; la historia completa sigue aqui). El
  Workshop queda en 4 878 caracteres: hay sitio para toda la 0.3.
- Recordatorio para el dueno: la rama va muy por delante de origin; hasta el `git push` los
  enlaces de GUIDES de la pagina publicada dan 404.

## 2026-09-17 - El Peleador es la segunda subclase terminada

- Dueno, tras un dia jugandolo y afinandolo en vivo: "yo creo que asi esta bien ya, el peleador
  ya es clase jugable".
- ReleaseState.FinishedSubclasses = { Swordsman, Fighter }; InProgressNote ya no lleva el nombre
  escrito a mano: FinishedList() lo construye del conjunto ("only the Swordsman and the Fighter
  are finished today"), asi la nota del Eternal nunca se queda vieja. Descripciones: READY con
  las dos (TWO subclasses), IN PROGRESS sin el Peleador, y una vineta en el CHANGELOG; README
  ("Terminadas: ... y la del Peleador"); la guia del Peleador cambia su nota de estado ("Nada de
  esto esta jugado" -> "subclase terminada, la segunda del mod").
- Test ReleaseState generalizado: la palabra de cuenta (ONE/TWO/THREE...) sale del tamano del
  conjunto y se exige en las dos descripciones; la nota se comprueba por FinishedList. Roto
  quitando "Fighter" del conjunto (las descripciones lo daban por listo) y cazado.
- Lo que sigue abierto del Peleador, para el playtest largo: el balance jefe a jefe, el
  rendimiento decreciente de las stats (decision pendiente) y la sincronizacion de las Puertas
  en multijugador.

## 2026-09-17 - La Puerta de la Sangre cura la mitad: 1,5 % por punetazo

- Dueno: "puedes hacer que la tercera puerta el porcentaje de curarse sea menor".
- FighterGates.BloodLifesteal 0,03 -> 0,015 (el suelo de 1 de vida por punetazo de OnPunchLanded
  se queda). A la 3.a Puerta el Peleador pega rapido y fuerte (+90 % con 40 acumulados): el 3 %
  eran ~30 de vida por segundo, un Vampire Knives; el 1,5 % son ~15, una regeneracion fuerte.
  EffectOf(3), guia (md y artefacto), descripcion del Workshop; pin nuevo en FighterCombo.

## 2026-09-17 - La luz en todos los sprites: gradiente real en los dos renderizadores; el punetazo vuela de nudillos

- Dueno: "no podemos hacer algo para mejorar los sprites y las animaciones?".
- Diagnostico: los dos renderizadores (sprite-kit Finish para punos, jefes, objetos, esbirros,
  latigos, menas, buffs, icono; vanilla-masks PaintPlate para los 28 sets sobre las mascaras del
  jugador) decidian el tono por TOCAR un borde: lit junto al borde arriba/izquierda, sombra junto
  al borde abajo/derecha, medio plano en todo lo demas. Cada interior era un color y cada sprite
  una pegatina.
- tools\sprite-kit.ps1 Finish: el tono de un pixel es DONDE esta entre el borde iluminado y el
  borde oscuro de su forma, medido en la diagonal de la luz (arriba-izquierda): Reach (hasta 12
  pasos) por los cuatro lados, aLit = (arriba + izquierda)/2, aShd = (abajo + derecha)/2, t =
  aLit/(aLit+aShd): 'h' (highlight, lit mezclado 30 % hacia FFF2C8 calido) a un paso de la luz,
  'd' (deep, sombra mezclada 35 % hacia 181028 frio) a un paso de la oscuridad, 'l' si t < 0,38,
  's' si t > 0,66, 'm' en medio; formas de <= 4 de grosor se quedan en 'm' (tres tonos). Sombra de
  contacto: un pixel con otra clave tonal encima o a la izquierda baja un tono ($darker). El
  borde del lado iluminado es 28 % mas claro que el del lado en sombra. Parametros tipados en
  Reach ([int]) porque PowerShell pasaba "-1" como texto.
- tools\vanilla-masks.ps1 PaintPlate: misma idea sobre la mascara (ReachM): contorno en el borde,
  lit (y el destello) a 2 del borde iluminado, deep/sombra a 2-3 del oscuro, y en formas de mas
  de 12 de suma de alcances, ML (medio-claro) si t < 0,4, MS (medio-oscuro) si t > 0,62; gen_armor
  BuildPalette anade ML/MS (M hacia H 0,45 / hacia K 0,5) y BL/BS para el cuerpo B.
- Regenerado todo: 621 PNG (610 de Content, 2x2 puros, mas docs\armor-reference). En el jefe la
  diferencia es clara (volumen, plancha sobre plancha); en objetos y punos es sutil; en armaduras
  minima (las piezas son finas). Montajes antes/despues en el scratchpad de la sesion.
- FighterPunchProjectile: el puno volaba girando como un plato (rotation += 0,4); ahora vuela de
  nudillos (rotation = velocity.ToRotation() + PiOver2, como el Gancho), con empuje (un cuarto
  mas grande al salir, seis ticks) y cuatro estelas (TrailCacheLength 5, TrailingMode 2,
  copias al 30 % x fade), el lenguaje del Gancho.
- Test nuevo tests\SpriteLightSourceSmokeTest.ps1: pinea el modelo entero en Finish y en
  PaintPlate (tintes, Reach tipado, la diagonal, los umbrales, la sombra de contacto, el borde
  claro, ML/MS/BL/BS) y la animacion del puno (cache, orientacion, empuje, estelas). Roto y
  cazado (quitar la sombra de contacto). Descripciones (Workshop comprimido bajo el tope).

## 2026-09-17 - La pagina del Alma es una hoja de personaje: quien eres, que eres, y de donde sale cada numero

- Dueno, con captura: "ahora mejoremos esta parte que siento que si esta bien pero le falta algo
  para que sea mas notable porque asi como esta esta como mas de relleno, y se supone que ahi te
  dice tus stats como si fuera un personaje de MMORPG".
- Content\UI\SoulUI.cs reescrito (760 x HubPageHeight, dos columnas; sigue centrado, sin arrastre,
  con ShouldDrawPlayerUI, CloseSoulPanel y DrawWrappedText para el Alma vacia):
  * IZQUIERDA, quien eres: placa de identidad (clase en grande, subclase o "Not promoted yet",
    pildoras de nivel y de tier AWAKENED/DEEPENED/PERFECTED, barra de EXP, "Next: Plantera
    deepens your mechanic" / "the Moon Lord perfects" / "final form"); placa MECHANIC (el
    recurso como barra cuando tiene escala -- SubclassResourceFraction: Combo x/tope, Trail
    x/100, Focus, Heat, Notes/3, cargas, vida reservada... -- o en texto, la especialidad, "Skill:
    READY / ready in x.x s" y un detalle: para el Peleador la Puerta abierta con su tiempo y su
    +dano, o "At max Combo: sacrifice it" / "Reach max Combo (N)"); placa AFFINITY con las ramas
    del Alma como barras sobre 100, la dominante en blanco y apuntando a la promocion que compra
    (PredictedSubclass, "Combo -> Fighter"); y dos lineas de puntos (V/P/Pr/A/F gastados y sin
    gastar; nodos, hitos y pasivas sin gastar).
  * DERECHA, que eres: OFFENSE (dano de tu clase, dano total, critico, velocidad de ataque o de
    casteo, penetracion; huecos de esbirro y velocidad de latigo para Invocador; coste de mana
    para Mago), DEFENSE (vida, defensa, reduccion, regeneracion; mana y regen para Mago e
    Invocador), MOBILITY (movimiento, carrera). Cada fila es el TOTAL que usa el juego
    (GetTotalDamage / GetTotalCritChance / GetTotalAttackSpeed / GetTotalArmorPenetration,
    endurance, statLifeMax2, statDefense, moveSpeed, maxRunSpeed sobre 3), con una barra hacia
    el 100 % en los porcentajes y el valor alineado a la derecha; al pasar el raton, el tooltip
    dice DE DONDE SALE: puntos de stat (StatCatalog), maestria de afinidad, subclase, hitos,
    Combo sostenido y Puertas abiertas para el Peleador, Flow State / Perfect Rhythm, y "The rest
    (gear, buffs & other passives)" con el remanente exacto (clase Parts: total menos lo conocido).
  * Las fuentes ESPEJAN EterniaStatsPlayer.ApplyAffinityMastery, SubclassEffectsPlayer y
    MilestonePlayer (tablas por subclase dentro de Sheet). No tocan el balance: leen.
- Test nuevo tests\CharacterSheetSourceSmokeTest.ps1: forma (760, dos columnas, grupos, MECHANIC,
  AFFINITY, la ayuda), totales reales y no modificadores parciales, Parts con "The rest", las
  fuentes de StatCatalog, las del Peleador (Combo, Puertas, Flow State, Perfect Rhythm), y los
  espejos por los DOS lados (maestria de afinidad x6, bonos de Espadachin y Peleador, hitos de
  ambos), mas la columna izquierda (tier, siguientes, prediccion, fraccion del recurso, cooldown,
  orden de afinidades, lineas de puntos, la Puerta abierta). 9 pines rotos y cazados (incluidos
  los espejos rotos por el lado del jugador y por el de la hoja).
- Guia de progresion y descripciones (Workshop comprimido bajo el tope).
- Segunda pasada (dueno: "podrias hacer la fuente un poco mas grande"): filas de 26 px (eran
  22), etiquetas 0,56 -> 0,64, valores 0,6 -> 0,68, clase 0,92 -> 1,0, subclase 0,72 -> 0,8,
  pildoras 0,56/0,5, textos de la mecanica y afinidades +0,06, cabeceras de seccion 0,56;
  las placas de identidad y mecanica crecen 4 px. Pineado en CharacterSheet.
- Tercera pasada (dueno: "ya se ve mejor, solo falta acomodar lo del EXP porque se ve encimado
  de la barra"): la barra de EXP de la placa de identidad tenia 14 px y su etiqueta (0,56, ~12
  px) caia sobre las muescas; ahora 22 px, la placa 138, la linea de "Next:" a +116. Pineado.

## 2026-09-17 - El panel de stats: gasto en bloque, relevancia por clase, una sola fuente de numeros

- Dueno, con una captura de 66 puntos en Precision: "crees que esto se puede mejorar o
  implementar de mejor forma?" -> "haz lo que sea mas conveniente".
- Content\Progression\StatCatalog.cs (nuevo): las cinco stats escritas UNA vez. StatDefinition
  = Id, Name, Color, PerPoint (texto por punto), Describe(n) (texto de lo que dan n puntos),
  Apply(player, n) (la matematica) e IdleFor(soul) (por que no sirve a esa clase, o null).
  Constantes: Vitality 3 HP + 0,05 % RD; Power 0,25 % dano; Precision 0,1 % crit; Agility 0,5 %
  movimiento + 1 % carrera; Focus 3 mana + 1 regen cada 2 puntos. Antes cada numero vivia tres
  veces (EterniaStatsPlayer, la fila del panel y CurrentEffect) con un test que solo vigilaba
  la deriva. EterniaStatsPlayer.PostUpdateEquips recorre StatCatalog.All y aplica; su
  PowerDamagePerPoint queda como alias (PowerTooltipGlobalItem lo lee). Advice(soul, subclass)
  dice que subir (Fighter: Power, Agility, Vitality; Swordsman: Power, Vitality, Precision, con
  la nota de que el sangrado escala con afinidad, no con stats; Guardian; y las cuatro clases).
- ProgressionService.TrySpendStatPoints(player, stat, count): gasta hasta count puntos.
- StatsUI reescrito: filas desde StatCatalog.All; clic +1, clic derecho +10 (Main.mouseRight +
  mouseRightRelease, consumido), Shift+clic todo (Main.keyState, Keys.LeftShift/RightShift);
  linea de ayuda al pie y linea de permanencia ("Stat points are permanent: the Soul Reforge
  refunds passives, not stats" -- el Soul Reforge solo devuelve pasivas); una stat ociosa para
  tu clase se atenua y dice por que en la tarjeta ("does nothing for you: minions never crit");
  linea de consejo bajo la barra de EXP (StatCatalog.Advice con SubclassPlayer.CurrentSubclass);
  pildora "N points to spend"; barrita con la cuota de puntos de cada stat; tooltip con Now /
  Per point / Next point / +10 points / relevancia / controles.
- Segunda pasada el mismo dia (dueno, con captura: "se ve muy amontonado, me gustaria que se
  viera mejor y toda la letra un poquito mas grande"): el panel pasa de 486x548 a 560x660 (se
  adapta si la pantalla no da), la barra superior a 86 px, las tarjetas hasta 84 px (~74 con
  cinco), separacion 12; titulo 0,68 -> 0,78, efecto 0,58 -> 0,64, por punto 0,48 -> 0,52,
  consejo 0,56, pildoras 0,6, valor 0,72, boton 28 px, pie de 44 px con las ayudas a 0,58 y
  0,52. La stat ociosa lleva una etiqueta "NO EFFECT FOR YOU" junto al nombre y el motivo en su
  propia linea ("Does nothing for you: ..."), en vez de colgarlo al final de la linea por punto,
  que se cortaba. Pines de layout en StatsPanelClarity (tres rotos y cazados).
- Tercera pasada (dueno, captura: "ahora tapa con lo de arriba"): a 660 px el panel subia por
  debajo de la tira de pestanas del hub (SOUL / STATS / PASSIVES / CODEX), que se ancla justo
  encima de la pagina mas alta (1120x628). El alto del panel es ahora EterniaHubUI.PageHeight
  (628, constante nueva en EterniaUI -- no en el hub: las paginas no deben conocer al hub -- que
  la tira de pestanas tambien usa): barra superior 84, filas desde +176, pie 40,
  tarjetas de ~69 px (antes de todo esto eran 59). Pin: ninguna pagina del hub (Passives,
  Codex, Stats) mide mas de PageHeight; roto subiendo PassiveUI a 700 y cazado.
- Tests: StatsPanelClarity reescrito -- constantes en el catalogo, StatDefinition completo,
  PostUpdateEquips solo via catalogo y sin aritmetica propia, alias de PowerDamagePerPoint,
  StatsUI sin copias de tasas ni CurrentEffect, TrySpendStatPoints, los tres modos de gasto y
  el consumo del clic derecho, la linea de ayuda, Precision ociosa para Invocador, Focus para
  Guerrero y Ranger, la tarjeta que lo dice, Advice y la linea de permanencia. 10 pines rotos
  y cazados; ResponsiveUILayout y los demas tests de UI siguen en verde.
- Fuera de alcance, decision del dueno pendiente: rendimiento decreciente o tope por stat
  (hoy meter todo en una es lo optimo). Guia de progresion y descripciones actualizadas; la
  vineta de Puertas del Workshop se comprimio para caber bajo el tope.

## 2026-09-17 - Titanfist sin cuernos: la cresta de llamas, y ningun casco de Guerrero se repite

- Dueno, sobre el Titanfist de fe5da26 (demonhorn): "pero la de titanfist se parece a la de
  hemocarnage". Mismos cuernos, distinto color: la cabeza es lo primero que se lee.
- Familia nueva de casco en tools\gen_armor.ps1: `flamecrest` -- casco de acero con los ojos al
  aire (ClearBox 11..15 x 8..10), guarda de oro sobre la mandibula (11..15 x 11..13, dos
  ranuras K) y una cresta de tres llamas de oro que suben del craneo (la central mas alta, la
  de atras y la de delante inclinadas, raices A0 y puntas A1; sin barra de base, que se leia
  como corona). Titanfist = flamecrest / pauldronplate (cinturon de campeon en oro, B) /
  techgreaves; paleta igual (4A4060 / D0A848 / FFD060). Regenerados sus 6 PNG (+ referencia);
  los demas sets, identicos.
- Test (SubclassArmor): ningun par de sets de Guerrero comparte casco (familia + opcion), leido
  de la tabla del generador; roto devolviendole demonhorn a Titanfist y cazado ("Titanfist and
  Hemocarnage share the helm").
- Docs: armor-design (fila, familia, regla), guia (md y artefacto v16), descripciones.

## 2026-09-17 - La escalera del Peleador se ve como escalera: tres sets hardmode con tres aspectos

- Dueno: "las armaduras del hardmode del peleador no podrias hacerlas diferente el sprite? por
  ejemplo la del espadachin se ven todas diferentes y me gustaria que hicieras lo mismo, que no
  se parecieran a las de prehardmode".
- Diagnostico (tabla de tools\gen_armor.ps1): Ironknuckle demonhorn/pauldronplate/tassets gris
  6E7480, Ironchain coif/chainmail/spurred gris 5A5E68, Titanfist crownhelm/bracedplate/tassets
  gris 4A4A52 -- tres grises, y Titanfist con el peto y las piernas del Steelbound (greathelm/
  bracedplate/tassets bronce). Las familias distintas no bastaban: la paleta pesa mas.
- Nuevas filas (solo cambia la tabla; el generador es la unica fuente, 2x2 puro):
  * Ironknuckle = diadem (band, opcion nueva: cinta sin pico con dos colas atras) / chitin /
    wraps; m 4E5A70 azul acero, b 9A6A3C cuero, a FF9A30 naranja (Aliento). El pugil: cabeza
    descubierta, peto acanalado, guanteletes de hierro, piernas vendadas.
  * Ironchain = coif / chainmail / spurred (familias iguales); m 5A4E48 hierro oscuro calido, b
    8A3A2A oxido, a E03848 carmesi (Sangre).
  * Titanfist = demonhorn / corearmor / techgreaves; m 4A4060 acero violeta (Nullsteel), b
    D0A848 oro (cuernos), a FFD060 oro (Ocaso): el nucleo de corearmor es la Puerta que arde.
  Regenerados los 18 PNG de los tres sets (+ docs\armor-reference); ninguno de los otros 25
  sets cambio (el generador es determinista: se verifico regenerando antes de tocar la tabla).
- Test (SubclassArmor): "una escalera se ve como escalera": leyendo la tabla del generador,
  en la escalera del Peleador (Steelbound incluido) y en la del Espadachin, dos sets difieren
  en al menos dos familias Y estan pintados aparte (matiz a >= 30 grados si ambos tienen
  saturacion >= 0,10; o saturacion >= 0,18 aparte; o luminosidad >= 0,20; o acentos a >= 40
  grados). Roto de tres formas (Titanfist con la silueta del Steelbound, Ironknuckle pintado
  como Ironchain, Ironchain gris) y cazado.
- Docs: armor-design (filas, regla, opcion band), guia (md y artefacto v15), descripciones.

## 2026-09-17 - Las Puertas son un power-up DE VERDAD: escalon por Puerta, transformacion, punetazo que crece

- Dueno: "yo siento que las puertas estan bien lo que te dan pero no siento que sea un verdadero
  powerup". Con tope 20, la primera Puerta daba +30 % dano / +20 % velocidad y se veia como
  un mote de polvo cada pocos frames: numeros de accesorio y aspecto de vela.
- Numeros (FighterGates): a lo de por punto sacrificado (1,5 / 1 / 1 %, tope 40) se suma un
  ESCALON por Puerta abierta: DamagePerGate 0,10, AttackSpeedPerGate 0,08, MoveSpeedPerGate
  0,08. DamageBonus / AttackSpeedBonus / MoveSpeedBonus(gate, spent, powerMult) = (por punto
  x sacrificado + por Puerta x Puertas) x gancho de potencia (Inner Gate multiplica todo:
  "Your gates are 25% stronger"). Con tope 20: 1.a Puerta +40 / +28 / +28 %; 3.a con 40
  acumulados +90 / +64 / +64; 5.a +110 / +80 / +80. FighterSkillPlayer guarda GateDamageBonus
  / GateAttackSpeedBonus / GateMoveSpeedBonus (reset cada frame) para el lector.
- Transformacion (FighterSkillPlayer.PostUpdateEquips, capas de armadura de vanilla, reset
  cada frame): armorEffectDrawShadowSubtle con cualquier Puerta, + armorEffectDrawShadow
  (estelas al moverte) desde la 2.a, + armorEffectDrawOutlines (contorno pulsante) desde la
  3.a, + armorEffectDrawShadowEOCShield (fantasmas del dash) desde la 4.a, +
  armorEffectDrawOutlinesForbidden en la 5.a. Aura: una lengua de llama por Puerta cada frame
  (antes un mote cada 2-4 frames), luz 0,5 + 0,25 x Puerta.
- El punetazo (FighterPunchProjectile, en LookAtFist): lanzado con Puertas abiertas crece un
  12 % por Puerta (sprite Y caja: width/height con el centro fijo), vuela un 6 % mas rapido por
  Puerta (mas alcance; las bandas de distancia siguen), deja estela GoldFlame del color de la
  Puerta ((gate+1)/2 por tick), mas polvo al pegar (8 + 4 x Puerta), y desde la 3.a Puerta
  (PunchShakeFromGate) cada golpe suena grave (DD2_MonkStaffGroundImpact) y sacude la camara
  (PunchCameraModifier 1 + 0,5 x Puerta, 6 frames) en la pantalla del dueno.
- Lector (FighterComboUI.DrawGate): bajo el reloj de la Puerta, "+40% DMG  +28% SPD" con los
  bonos reales; la caja del clamp del lector pasa de 70 a 110 px de alto para incluirlo.
- Tests: FighterCombo pinea los tres pasos, la formula de FighterGates.*Bonus, los stats desde
  los bonos guardados y su reset, las cinco capas por Puerta, la llama y la luz, las constantes
  del punetazo, el crecimiento (sprite y caja) y la velocidad, la estela, la sacudida desde la
  3.a en la pantalla del dueno, y los numeros del lector. 12 pines rotos y cazados. Guia (md y
  artefacto v14) y descripciones (el Workshop comprimido bajo el tope).

## 2026-09-17 - Ninguna Puerta repite el arbol: el Pulso pulsa en area, el Hueso rechaza los debuffs

- Dueno: "checa que los buffos que dan las puertas no tengan en comun que el arbol de pasivas
  porque creo que ya hay uno en el arbol que recibir un golpe no parte el combo".
- Auditoria Puerta por Puerta contra la rama de Combo:
  * Aliento (+1 Combo por punetazo): misma clase que Rapid Blows / Bare-Knuckle / One-Two /
    Counterpunch, pero todos esos son condicionales y se SUMAN; el Aliento es el combustible de
    la escalera (sin el no se vuelve al tope a tiempo). Se queda, y se explica en la guia.
  * Pulso ("recibir un golpe no parte la cadena"): DUPLICADO de Thousand Cuts (nodo 8, requisito
    de toda la cadena profunda) y solapado con Ironchain. Ahora: cada punetazo PULSA -- un
    FistBurst de la mitad del golpe (hit.SourceDamage x 0,5) a 3 bloques (48 px) del enemigo
    golpeado, que salta al propio enemigo (FistEffects.Burst gana `exclude` -> localAI[1]).
    OnPunchLanded(target, hit, damageDone) hace Pulso y Sangre; OnHurt ya no lee las Puertas.
  * Sangre (robo de vida 3 %): el arbol solo tiene Second Wind (cura al abrir). Distinto.
  * Hueso ("15 % de reduccion de dano y sin retroceso"): la reduccion es lo de Rope-a-Dope y la
    keystone. Ahora: sin retroceso y NINGUN DEBUFF TE TOCA (buffImmune cada frame en
    PostUpdateEquips, FighterGates.BoneImmunity) y al abrirla se sacuden los que tenias
    (BoneShakeOff). BoneCanRefuse excluye lo que no es del cuerpo rechazar: las penalizaciones
    del Alma (SoulLess, SoulViolation: regla), PotionSickness, ManaSickness, ChaosState,
    Horrified, TheTongue, MoonLeech, NoBuilding.
  * Ocaso (Gancho de cierre): Follow-Through modifica el Gancho, no lo regala. Distinto.
  * La fuerza base (dano/velocidad/movimiento por Combo SACRIFICADO) es el espejo buscado de
    Combo Instinct / Flow State / Perfect Rhythm (por Combo SOSTENIDO): la idea del dueno.
- Textos: EffectOf(2) y (4), la ceremonia de Plantera, guia (md y artefacto v13), descripciones.
- Tests: FighterCombo pinea que OnHurt no lee las Puertas, PulseRadius / PulseFraction, el
  Burst con exclude desde OnPunchLanded, la firma nueva y la llamada del punetazo, Bone =
  noKnockback + BoneImmunity sin endurance ni BoneDamageReduction, BoneShakeOff al abrir,
  BoneCanRefuse solo debuffs y con las nueve exclusiones. 10 pines rotos y cazados.

## 2026-09-17 - Las Puertas se abren UNA TRAS OTRA: un sacrificio al tope por Puerta (Rock Lee de verdad)

- Dueno: "creo que no entendiste la habilidad: lo que queria hacer es que cuando llegaras a tope
  de tu combo lo sacrifiques no importa cuanto sea y te de un buffo, entonces cuando sea la
  segunda vez el primer buffo se te conserva y se te agrega otro".
- Lo que habia: la Puerta se elegia por el tamano de UN gasto (8/16/24/32/40 de Combo), una sola
  Puerta abierta a la vez, y llegar a la 4.a o 5.a exigia topes de 32-40. Lo que hay ahora:
  * La tecla solo actua AL TOPE (AtMaxCombo), sea el tope que sea; con menos dice COMBO x/max.
  * Primer sacrificio: Puerta 1. Con Puertas abiertas, otro sacrificio al tope abre la
    SIGUIENTE encima (GateTier + 1); las anteriores se conservan (los efectos ya eran
    acumulativos por tier). En la ultima Puerta del mundo (HighestFor) un sacrificio la AVIVA:
    reinicia el reloj y suma fuerza, sin Puerta nueva ("... BURNS ON - x20!").
  * Fuerza: GateSpent ACUMULA lo sacrificado en la cadena de Puertas (tope 40): con tope 20 la
    segunda Puerta ya da el maximo (+60/+40/+40 %).
  * Reloj: cada sacrificio fija DurationTicks(spent) (3 s + 0,1 s por punto), nunca menos de lo
    que quedaba (Math.Max); todas cierran juntas al agotarse.
  * Descanso: SetCooldown se movio de la pulsacion a CloseGate (90 ticks, 60 con Ring General);
    con Puertas abiertas la tecla nunca esta en descanso. Sin IS OPEN ni MinCombo.
  * El Gancho vuela con cada sacrificio; Second Wind cura en cada uno.
- FighterGates: fuera Threshold y GateFor; cabecera reescrita. Lector (FighterComboUI): al tope
  la etiqueta dice GATE READY, NEXT GATE o BURN ON (color de la Puerta abierta). Ceremonia del
  Despertar y del Profundizar, y las lineas del Eternal, hablan de sacrificios (4.o, 5.o), no de
  umbrales. La ceremonia de apertura sube sola al abrirse una tras otra.
- Tests: FighterCombo (sin Threshold/GateFor, AtMaxCombo antes de gastar, cooldown solo con todo
  cerrado, la escalera 1 / +1 / BURNS ON, sin IS OPEN, cooldown en CloseGate y no al abrir,
  GateSpent acumula, reloj nunca mas corto, GateSpent = 0 al cerrar, sin MinCombo, etiquetas del
  lector, leccion y Eternal), FighterPass (anuncios nuevos; el pin de orden ahora exige que la
  comprobacion exista). 14 pines rotos y cazados. Guia (md y artefacto v12) y las descripciones
  (la vineta de Puertas de 0.2 reescrita: 0.2 no se ha publicado).

## 2026-09-17 - El arbol y la armadura extienden las Puertas: Open Stance, Inner Gate, Sure Footing, Titanfist

- Dueno: "que mas le agregarias? ya tiene su propia armadura?" -> propuesta de nodos de Puerta
  (su propia peticion del 16-09: "que en el arbol de la pasiva se puedan extender esos buffos",
  con los ganchos AccGateDurationMult / AccGatePowerMult / ComboDrainMult sin que nada los
  tirara) y que la armadura definitiva toque la Puerta -> "si hazle commit".
- La rama de Combo se queda en once nodos profundos (veinte por rama es la forma del arbol;
  BranchTarget 20, y el FighterPass pinea la lista), asi que los nodos de Puerta ocupan los
  sitios que las Puertas habian dejado flojos:
  * Knockout se funde en Follow-Through (4): "el Gancho vuela un 50 % mas lejos y confunde
    2 s al que lanza" (el Gancho es el golpe de apertura, no el premio; dos nodos de Gancho
    eran uno de mas). Throw lee Follow-Through para ai[1].
  * Haymaker (5, +15 % al tope) se retira: premiaba SOSTENER la cadena al tope con el mismo
    disparador y numero de la keystone (Perpetual Motion), contra el bucle de gastarla.
    PunchDamageBonus y su lectura en el punetazo se van con el.
  * Sure Footing (5): su mitad "un golpe cuesta un tercio" era codigo muerto (requiere
    Thousand Cuts, que conserva toda la cadena antes de llegar ahi). Ahora: +1 s de ventana
    y ComboDrainMult *= 0,7 en PostUpdateEquips (la ventana se desangra un 30 % mas
    despacio), el nodo que el lector prometio al acelerar el drenaje.
  * Open Stance (5, nuevo, tras Sure Footing): las Puertas duran +25 % (OpenGate:
    durationMult = AccGateDurationMult x 1,25 con el nodo).
  * Inner Gate (6, nuevo, tras One-Two): cada Combo gastado cuenta un cuarto mas
    (PostUpdateEquips: powerMult = AccGatePowerMult x 1,25 con el nodo).
  Orden final: Counterpunch, Follow-Through, Second Wind, Sure Footing, Open Stance,
  Relentless, Rope-a-Dope, One-Two, Inner Gate, Bare-Knuckle, Ring General; costes
  4-4-5-5-5-6-6-6-6-7-7 sin cambio (88 puntos la rama). Descripciones reescritas en
  terminos de Puerta (Second Wind, Relentless, Ring General).
- Migracion de guardados: el arbol guarda nombres (UnlockedPassives), y un jugador de 0.1 con
  Haymaker o Knockout tendria nombres huerfanos que ni hacen nada ni un respec devolveria (busca
  el nodo por nombre). PassiveRegistry.RetiredPassives (Haymaker 5, Knockout 6) +
  DropRetired(); EterniaStatsPlayer.LoadData los quita y OnEnterWorld paga el reembolso a
  EterniaLevelPlayer.passivePoints (cargan por separado) con un aviso en el chat.
- Titanfist: skill.AccGateDurationMult *= 1,25 ("Your gates stay open 25% longer; the Gancho
  hits 50% harder and reaches 4 tiles further"): la definitiva toca el premio, no solo el golpe
  de apertura. Con Open Stance se multiplica (x1,56: 40 de Combo = ~11 s).
- Tests: FighterPass (lista y orden nuevos, lecturas de Open Stance / Inner Gate / Sure Footing
  drenaje / Follow-Through daze, Titanfist x1,25, y pines de retiro: sin Haymaker, sin
  PunchDamageBonus, sin Knockout, sin clausula muerta), FighterCombo (durationMult / powerMult),
  PassiveRuntimeCoverage cubre los nodos nuevos; la migracion pineada (tabla, DropRetired,
  LoadData/OnEnterWorld, y ningun retirado sigue siendo nodo). 14 pines rotos y cazados. Guia (md y artefacto
  v11) y changelog de las descripciones.

## 2026-09-17 - La apertura de la Puerta es una ceremonia que crece con la Puerta

- Dueno: "cada vez que abras una puerta tenga animacion y que exagere la animacion depende que
  puerta estas abriendo de menor a mayor".
- Content\UI\GateOpeningUI.cs (nuevo, ModSystem; capa "Eternia: Gate Opening" antes de Vanilla:
  Mouse Text, solo la pantalla del que abre): Fire(gate, spent, at) desde OpenGate. Dura
  TicksFor = 22 + 10 x puerta ticks (medio segundo la 1.a, 1,2 s la 5.a). Lavado del color de
  la puerta en toda la pantalla, WashFor = 0,05 + 0,06 x puerta de opacidad (se apaga hacia el
  final); golpe de camara PunchCameraModifier con fuerza 1,5 + 2,5 x puerta, 5 + puerta ciclos
  por segundo, 6 + 5 x puerta frames (no en dedServ); sobre el jugador el numeral (I-V) y el
  nombre de la puerta en mayusculas, subiendo 24 px y con 4 + 2 x puerta copias de brillo a
  2 + puerta px, escala 0,9 + 0,15 x puerta, y "x{gastado}" debajo; la 5.a abre con un destello
  blanco (45 %) en el primer 20 % de la animacion. Solo con ShouldDrawWorldOverlay (un panel
  abierto lo oculta) y el nombre pasa por ClampWorldAnchored (OverlayClamp lo pinea).
- FighterSkillPlayer.OpenGate: un anillo de polvo por puerta (12 + 6 x puerta particulas cada
  uno, a 10 px x anillo, velocidad 2 + puerta + anillo, escala 1,2 + 0,2 x puerta) en vez de
  40 particulas iguales; Item74 con volumen 0,6 + 0,1 x puerta y tono 0,2 - 0,12 x puerta (mas
  grave por puerta), Item29 desde la 2.a, Roar desde la 4.a. openingTicks = TicksFor(puerta);
  UpdateOpening() (primero en PostUpdate) sube un pilar de chispas desde la 3.a puerta:
  puerta - 1 particulas por tick a -4 - 1,5 x puerta de velocidad vertical. Nada de esto toca
  stats (la regla de PostUpdateEquips sigue).
- Tests: FighterCombo pinea TicksFor/WashFor, el golpe de camara, escala y brillo del nombre,
  numeral + nombre + x{spent}, el destello de la 5.a, ShouldDrawWorldOverlay + capa + clamp, dedServ, Fire
  solo para el dueno, anillos por puerta, sonido por puerta + Roar desde la 4.a, el pilar desde
  la 3.a, sin stats en UpdateOpening, y que PostUpdate lo llame (13 pines, cada uno roto y
  cazado). Guia (md y artefacto v10) y changelog de las descripciones.

## 2026-09-16 - El Remate abre una PUERTA (Rock Lee): cinco puertas con nombre, crecen en Plantera y Moon Lord

- Dueno: "que tan viable seria gastar tu combo por una habilidad? ... que dependa de cuanto combo
  gastes te den beneficios momentaneos y que en el arbol se puedan extender esos buffos, algo
  tipo Rock Lee" -> "me parece muy buena, que cada puerta tenga su nombre caracteristico y
  checa que evolucion tendria despues de Plantera y Moon Lord".
- El diagnostico: la cadena ES el dano del Peleador (Combo Instinct + Limit Breaker, +60 % a 30),
  asi que un finisher que la vacia daba ~330 y quitaba ~300-400 durante la reconstruccion: un
  empate. Un estado que da mas que sostener la cadena, y dentro del cual la cadena se rellena,
  cierra el bucle: subir -> abrir -> pegar -> cerrar cargado -> repetir. Y es un verbo distinto
  del Espadachin (transformacion, no ejecucion).
- Content\Progression\FighterGates.cs (fuente unica): umbrales 8, 16, 24, 32, 40 de Combo
  gastado; nombres Gate of Breath, Pulse, Blood, Bone, Dusk; colores; duracion 180 + 6 ticks
  por punto (tope 40 gastados); +1,5 % dano, +1 % velocidad de ataque, +1 % movimiento por
  punto; HighestFor(tier): 3 puertas al Despertar, la 4.a en Plantera (Deepened), la 5.a en
  Moon Lord (Perfected); GateFor(spent, tier) capa por el mundo.
- FighterSkillPlayer: Q con Combo >= 8 gasta la cadena (Relentless deja 10, Ironchain devuelve
  un cuarto), abre la puerta que compra lo gastado y lanza el Gancho al cursor como golpe de
  apertura (sin chequeo de objetivo ni reembolso: el estado es el premio). Stats de la puerta
  en PostUpdateEquips (nunca en PostUpdate); Bone anade endurance 0,15 y noKnockback. Descanso
  = duracion de la puerta + 90 ticks (60 con Ring General). Ganchos para el arbol:
  AccGateDurationMult y AccGatePowerMult (reset cada frame; nadie los tira aun). Second Wind
  cura al abrir. Dusk: al cerrarse lanza otro Gancho al enemigo mas cercano con la cadena
  reconstruida, sin gastarla (DUSK FALLS). Aura de polvo del color de la puerta.
- FighterPlayer: Breath (+1 Combo por golpe con puerta abierta, en ComboGainForHit), Pulse
  (OnHurt no parte la cadena con puerta >= 2), Blood (OnPunchLanded: cura 3 % del dano con
  puerta >= 3; el punetazo lo llama). FighterRemateProjectile pierde el reembolso.
- Lector (FighterComboUI): con puerta abierta todo se pinta del color de la puerta, etiqueta
  con su nombre y un segundo medidor de 13 segmentos con el tiempo que le queda; la etiqueta
  REMATE pasa a GATE READY. Textos: la leccion del Despertar ensena la puerta; Plantera y Moon
  Lord nombran la puerta que abren (AwakeningCeremony); el Eternal dice cual es la siguiente.
- Tests: FighterCombo pinea umbrales, nombres, HighestFor por tier, GateFor capado, duracion y
  poder, la pulsacion (sin NOTHING IN REACH, IS OPEN, cooldown = duracion + descanso, hooks),
  stats en PostUpdateEquips y nunca en PostUpdate, Breath, Pulse, Blood, Dusk (Throw sin
  gastar), el Gancho, y que ceremonia, Eternal y lector lo cuenten (roto 5 veces: caza).
  FighterPass: anuncios nuevos. Guia (md y artefacto v9) y changelog de las descripciones.
- Balance esperado: abrir con 20 = 5 s a +30 % dano, +20 % velocidad, +20 % movimiento y la
  cadena rellenandose al doble; con 40 = 7 s a +60, +40 y +40 %. Se prueba jugando.

## 2026-09-16 - El Remate es el Gancho: un puno lanzado al cursor, no una onda alrededor

- Dueno: "eso no seria similar al espadachin" (y despues "hazlo"). Cierto: construir un recurso
  pegando, pulsar Q y golpear todo alrededor era el mismo verbo que la Ejecucion Carmesi.
- FighterSkillPlayer: al pulsar Q (Combo >= 8, sin cooldown) lanza FighterRemateProjectile
  (nuevo) hacia el cursor (SafeNormalize con el facing de respaldo), hasta el alcance (220 px,
  + Titanfist, x1,5 con Follow-Through). NOTHING IN REACH ahora significa "nadie en la
  TRAYECTORIA": AnyTargetInPath mide la distancia al eje del vuelo (medio ancho del puno + medio
  tamano del enemigo), antes de gastar. Dano 30 + 10 x Combo x AccRemateDamageMult; empuje 12
  (un lanzador: vanilla eleva tres cuartos del empuje y empuja el resto, escalado por
  knockBackResist, asi que los jefes no se mueven). ai[0] Combo gastado, ai[1] Knockout, ai[2]
  alcance.
- FighterRemateProjectile: 48x48, penetrate 1 con inmunidad local (el PRIMER enemigo, una
  vez), tileCollide, timeLeft = alcance entre velocidad (24 px por tick) recortado en el primer
  AI en todos los clientes (ai[2] viaja; timeLeft no), rotacion knuckles-first, estela de 6
  afterimages y polvo dorado. Al impactar: FINISHER!, Knockout via FistEffects.Inflict (no
  jefes) y un FistBurst de 4 bloques con la mitad del dano que salta al lanzado (indice en
  localAI[1]; FistBurst.CanHitNPC lo respeta -- los golpes se deciden en el cliente dueno). Si
  muere sin tocar a nadie devuelve la mitad del Combo (AddCombo, solo dueno).
- Sprite: tools\gen_punches.ps1 escribe Content\Projectiles\FighterRemateProjectile.png (48 px,
  el puno grande naranja con nudillos de oro y chispas).
- Textos: nodos Follow-Through y Knockout reescritos, la leccion del Despertar del Peleador
  dice "throw the Gancho at your cursor". Guia (md y artefacto v8) y changelog de las
  descripciones al dia.
- Tests: FighterCombo pinea el gancho (sin SimpleStrikeNPC, direccion al cursor, AnyTargetInPath
  antes de gastar, formula, empuje 12 y ai[0..2], penetrate 1, timeLeft por alcance, salpicadura
  con exclusion, CanHitNPC de FistBurst, reembolso, rotacion, sprite; roto 4 veces: caza).
  FighterPass: Knockout se lee en el proyectil, el chequeo de objetivo es AnyTargetInPath.
  Suite completa verde.

## 2026-09-16 - Las guias llegan a los jugadores: README raiz, homepage del mod y enlaces

- Pregunta del dueno: "como podriamos mostrar las guias que has hecho a los jugadores porque no
  tengo wiki del mod". Los artefactos de claude.ai son privados de su cuenta; el repo de GitHub
  (github.com/Dake64/Eterniamod-) es publico y GitHub renderiza Markdown con tablas.
- README.md en la raiz (nuevo; *.md sigue fuera del .tmod por buildIgnore): la pagina de
  entrada para jugadores -- que es el mod, estado 0.2, tabla con las tres guias
  (docs/progression-guide.md, docs/swordsman-guide.md, docs/fighter-guide.md), los primeros
  pasos, como reportar. Enlaza a docs/README.md para quien continue el desarrollo.
- build.txt: homepage = la rama en GitHub. tModLoader pone con eso el boton "Visit the Mod's
  Homepage" en la pagina del mod dentro del juego: el jugador llega a las guias sin salir.
- description_workshop.txt y description.txt: seccion GUIDES con los enlaces (la pagina del
  Workshop los vuelve clicables).
- Los enlaces apuntan a la rama soul-penalty-english-townnpc porque master esta atrasado; si
  algun dia se fusiona, cambiar la URL en build.txt, las dos descripciones y el test.
- Test: ModMetadata pinea homepage, la seccion GUIDES en las dos descripciones, que el README
  enlace las tres guias y que existan, y que *.md siga en buildIgnore (roto 2 veces: caza).
- Pendiente del dueno: git push de la rama (los enlaces dan 404 hasta entonces) y Build +
  Reload + republicar para que el boton y la descripcion salgan.
- Siguiente paso posible: una pestana Guia dentro del hub del mod (en ingles, resumida), para
  no depender de un navegador. Es trabajo de una sesion; no se hizo aqui.

## 2026-09-16 - La ventana del Combo se vacia acelerando, y un lector de Combo nuevo

- Pedido del dueno: "mejorar lo visual de cuando sale el combo y la barra, siento que esta muy
  simple, y que si no pegas la barra se baje mas rapido para que sientan un castigo de no
  pegar; en un futuro la velocidad de bajada se mejorara con el arbol de pasivas".
- Drenado (FighterPlayer): la ventana ya no baja 1 tick por tick. Medio segundo de gracia
  (ComboDrainGraceTicks 30) y despues la tasa sube 1x cada 24 ticks (ComboDrainRampTicks):
  rate = 1 + max(0, sinceHit - 30) entre 24, por ComboDrainMult. Las fracciones se acumulan
  (drainCarry). Una ventana de 150 ticks se va en ~86 (1,4 s); con Adrenaline Rush (240) en
  ~109 (1,8 s); con todo (400) en ~141 (2,35 s): las pasivas de ventana siguen valiendo, con
  rendimiento decreciente. ComboDrainMult (reset cada frame, nadie lo baja aun) es el gancho
  que el arbol tirara despues. Un golpe, el Remate (RestartWindow) y el desgaste por niveles
  reinician el drenado. HoldingPeak (Perfecta al tope) sigue congelando la ventana.
- Lector (FighterComboUI, reescrito): el numero grande con brillo del color de la cadena que
  SALTA con cada golpe (pop de 12 ticks, escala hasta +45 %, destello blanco) y sube de color
  (hueso, naranja, rojo-naranja, oro pulsante al tope); etiqueta MAX al tope y etiqueta REMATE
  (Fighter promocionado, Combo >= MinCombo; nunca la tecla); debajo, la ventana como medidor
  de 13 segmentos en placa achaflanada que lee ComboTimer entre ComboWindowNow (antes dividia
  por un 120 fijo) y que se enrojece y parpadea con ComboDrainRate; pico sostenido en oro.
- Tests: FighterCombo pinea constantes, gancho reseteado, formula, drenado con acarreo, sin
  ComboTimer--, reinicio en AddCombo y RestartWindow, el Remate sin escribir ComboTimer, y del
  lector: ventana real, ComboDrainRate, pop, HoldingPeak, REMATE, sin tecla, 13 segmentos (roto
  4 veces: caza). Guia (md y artefacto v7) y changelog de las descripciones al dia.

## 2026-09-16 - El dano del Combo es un stat (se ve en el arma) y los stats del Combo por fin aplican

- Reporte del dueno: "el limit breaker te da un porcentaje por combo pero no se ve que cambie el
  dano del arma". Cierto: Combo Instinct y Limit Breaker se aplicaban como multiplicador dentro
  del golpe del punetazo (ModifyHitNPC), no como stat, asi que el tooltip del arma nunca lo
  reflejaba.
- Al mirarlo salio algo peor: el bloque de stats del Combo (Flow State, Perfect Rhythm,
  Rope-a-Dope, Perpetual Motion) se escribia en PostUpdate. PostUpdate corre al FINAL de
  Player.Update, despues del uso del arma, y ResetEffects borra los stats al inicio del frame
  siguiente: esos bonos llegaban al tooltip (que se dibuja despues) y nunca a un golpe. Estaban
  muertos en juego.
- Cambio (FighterPlayer): nuevo PostUpdateEquips con todos los stats del Combo -- y el dano por
  punto entra ahi como stat de dano melee (GetDamage(Melee) += GetComboMultiplier() - 1), que es
  lo que el tooltip del arma muestra subir con la cadena. El punetazo ya no multiplica el Combo
  por su cuenta (Haymaker sigue ahi: es del punetazo). PostUpdate conserva el contador y las
  luces. Suma aditiva con otros bonos de dano en vez de multiplicativa: es lo que dice el arbol.
- Misma falla en CursedMagePlayer (dano y velocidad de lanzamiento de la Corrupcion) y
  BerserkerPlayer (velocidad): fuera de alcance aqui (subclases en proceso); tarea sugerida al
  dueno con un test repo-wide.
- Tests: FighterCombo pinea el bloque en PostUpdateEquips con su gate, el stat de dano desde
  GetComboMultiplier, los cuatro nodos de stat dentro, ningun stat en PostUpdate y ningun
  multiplicador de Combo en el punetazo (roto 3 veces: caza). Guia (md y artefacto v6) y
  changelog de las descripciones al dia.

## 2026-09-16 - El punetazo hace el 100 % hasta 10 bloques (antes 60 px)

- Pedido del dueno: "cambiar esto de la distancia y dejar el a bocajarro a 10 bloques aproximado
  y ya cambias los demas en base a eso". A bocajarro eran 60 px (menos de 4 bloques): el 100 %
  solo caia con el enemigo encima.
- FighterPunchProjectile: constantes con nombre PointBlankRange 160 px (10 bloques), CloseRange
  320 (20), MidRange 560 (35); 100, 80, 65 y 50 por ciento. La generacion de Combo a bocajarro
  (Rapid Blows, Bare-Knuckle) lee el mismo PointBlankRange. La Gravedad del Luminite conserva su
  "ya pegado" a 48 px: es otra cosa (el enemigo encima de ti).
- Tests: FighterCombo pinea las tres bandas, los cuatro porcentajes, la generacion sobre
  PointBlankRange y que no quede ningun 60f (roto 2 veces: caza). Guia (md y artefacto v5) y
  changelog de las descripciones al dia.

## 2026-09-16 - La rama de Combo funciona pre-hardmode (como la de Sangrado)

- Reporte del dueno: "todas las pasivas ayudan al combo pero no te sirve si es prehardmode hay
  que cambiar eso". Cierto: un Guerrero tenia que meter ~20 puntos en la rama de Combo para
  salir Peleador y hasta el Muro de Carne ninguno hacia nada (el Combo era "solo un contador"),
  mientras que la rama de Sangrado siempre funciono para cualquier Guerrero.
- Cambio (FighterPlayer): todos los nodos del Combo leen para cualquier Guerrero activo --
  Combo Instinct, Limit Breaker (dano por punto), Flow State (velocidad), Perfect Rhythm
  (movimiento), Adrenaline Rush y Sure Footing (ventana), Unbroken Chain (tope), Rapid Blows,
  Bare-Knuckle, One-Two, Counterpunch (generacion), Thousand Cuts (conservacion), Haymaker,
  Rope-a-Dope, Perpetual Motion. GetComboMultiplier y OnHurt pasan de IsActiveFighter a
  IsActiveWarrior (recibir un golpe parte la cadena de cualquier Guerrero: Thousand Cuts y Sure
  Footing importan desde ya). El HUD del Combo (FighterComboUI) se ve para cualquier Guerrero.
- Lo que sigue siendo del Peleador promocionado: el Remate (FighterSkillPlayer y sus cinco
  nodos, que pre-HM no hacen nada pero estan al fondo de la rama) y los niveles de la mecanica
  (la cadena que se parte a la mitad en vez de perderse, Plantera y Moon Lord).
- Balance esperado pre-HM: con los 8 primeros nodos (19 puntos) y la cadena al tope (30),
  +60 % dano, +18 % velocidad, +15 % movimiento -- con punos de 8-24 de dano; un Bloodfeast al
  tope pega como el Soulforged Sabre. Se prueba jugando.
- Tests: FighterCombo (bloque nuevo: ningun nodo de Combo gateado por IsActiveFighter, el bloque
  de stats corre con Combo > 0, OnHurt para cualquier Guerrero, HUD para cualquier Guerrero; y lo
  que se queda: niveles y Remate solo del Fighter) -- roto 4 veces: caza. SubclassRuntimeGating
  y FighterPass (Bare-Knuckle) y OverlayPlayerState (HUD) actualizados. Suite completa verde.
- Guia del Peleador (md y artefacto v4) y changelog de las dos descripciones al dia.

## 2026-09-16 - Listo para publicar 0.2: solo el Espadachin esta terminado, el resto en proceso

- Pedido del dueno: "acomodar todo para publicarlo, diciendo que la unica subclase que sirve es
  la del espadachin de sangrado y las demas siguen en proceso".
- Un solo hecho en tres sitios que deben coincidir: `Content/Progression/ReleaseState.cs`
  (`FinishedSubclasses = { "Swordsman" }`, `InProgressNote`), las dos descripciones (STATE OF
  THE MOD: READY = el Espadachin, IN PROGRESS = las otras dieciseis, EXPERIMENTAL = multijugador)
  y el Eternal: al leer tu alma, si el camino previsto no esta terminado, lo dice ANTES de que
  el Muro lo selle ("Know this: X is still being built in this version -- only the Swordsman is
  finished today. It plays, but it will change."). La pagina del Workshop no se relee a mitad
  de partida; el Eternal si.
- Descubierto al escribirlo: las descripciones decian "doce subclases" y listaban doce; el roster
  real (ClassPromotionRules) tiene DIECISIETE (ademas: Berserker, Stunner, Yoyo Master, Arcane
  Bard, Virtuoso, todos alcanzables por afinidad). Corregido en las dos descripciones y en
  docs/progression-guide.md; el pitch del Workshop lista las 17 con su mecanica.
- Tests: ReleaseStateSourceSmokeTest (nuevo; roto 3 veces: caza): lee el roster de
  ClassPromotionRules y los terminados de ReleaseState, y exige que la linea READY nombre a los
  terminados y la IN PROGRESS a todos los demas (en las dos descripciones), que el numero
  "seventeen" sea el del roster, y que el Eternal use InProgressNote. Suite completa verde.
- Para publicar (el dueno, en juego): Build + Reload, Workshop > Publish, version 0.2 (ya en
  build.txt), change notes = la entrada 0.2 del CHANGELOG. Al terminar otra subclase: anadirla a
  FinishedSubclasses, moverla a READY en las dos descripciones, subir version y entrada.

## 2026-09-16 - La descripcion del mod dice que funciona y lleva changelog; version 0.2

- Pedido del dueno (el mod ya esta en el Workshop como 0.1): "en la descripcion del mod puedes
  agregar los cambios que hacemos y decir que si funciona y asi".
- description_workshop.txt (pagina del Workshop) y description.txt (menu de mods) ganan tres
  secciones: FIRST STEPS (el Eternal, craftear y EQUIPAR el Alma, las teclas y donde asignarlas),
  STATE OF THE MOD (0.2) -- lo que funciona, con honestidad: probado (nucleo, Eternal, Codice,
  Prototypes, Espadachin), en prueba (Peleador), jugable sin balance (las otras 10 subclases),
  experimental (multijugador) -- y CHANGELOG (0.2 arriba, 0.1 "first public build" abajo).
- build.txt: version 0.2 (el Workshop exige subir la version para actualizar).
- REGLA NUEVA: cada cambio visible para el jugador se anota tambien en el CHANGELOG de las DOS
  descripciones, bajo la version actual; al publicar, se sube la version y se abre una entrada
  nueva. Al publicar, tModLoader pide "change notes": pegar la entrada de la version.
- Test: ModMetadataSourceSmokeTest ya no pinea "0.1": lee la version de build.txt y exige que
  las dos descripciones tengan STATE OF THE MOD (esa version) con playtested / not
  balance-tested / multiplayer / experimental, un CHANGELOG que empiece por esa version con
  fecha y conserve 0.1, y FIRST STEPS. Roto 3 veces: caza. Suite completa verde.
- Nota: la entrada 0.2 lista lo hecho desde la publicacion segun el historial (primeros pasos,
  firmas y punetazos de los punos, veneno del Thornfist); si el dueno publico con alguno de esos
  ya dentro, se quita de la lista.

## 2026-09-16 - Primeros pasos: el juego dice que hables con el Eternal y que asignes las teclas

- Reporte del dueno (el mod ya esta publicado): "cuando los jugadores inician su mundo con el
  mod no hay algo que les diga que tiene q hablar con el npc y les avise de la tecla que tiene q
  asignar". El Eternal aparecia al lado del jugador sin alma (EternalNPCSystem), pero un
  desconocido con tunica no es una instruccion; y con "Open Eternia Menu" sin tecla no hay menu
  y nada en pantalla dice por que.
- **FirstSteps** (Content/Systems/FirstSteps.cs): los pasos en orden -- hablar con el Eternal y
  tomar el Alma Vacia -> craftearla en el Alma de clase (en el inventario) -> EQUIPARLA (es un
  accesorio; sin equipar no hace nada) -> teclas asignadas (menu desde nivel 1, habilidad desde
  la promocion). Lee las teclas REALES (`GetAssignedKeys`) y dice UNBOUND cuando no hay; la
  fase dura hasta que un Alma de clase esta activa (`HasClassSoulNow`): un veterano nunca lo ve.
- **En pantalla** (Content/UI/FirstStepsUI.cs): checklist bajo la barra de EXP (top-center, 104
  px), paso actual iluminado, hechos tachados, con la ruta `Settings > Controls > Keybindings >
  Mod Controls` si falta una tecla; se oculta con un panel grande abierto. Mientras el paso 1
  esta pendiente, una etiqueta "THE ETERNAL - TALK TO ME" flota sobre el Eternal y se pega al
  borde de la pantalla cuando esta fuera (ClampWorldAnchored): tambien senala hacia donde.
- **En el chat** (Content/Players/FirstStepsPlayer.cs): al entrar al mundo (un segundo despues,
  en PostUpdate: en OnEnterWorld el accesorio aun no aplico y TODOS parecen sin alma) dice lo del
  Eternal si no hay Alma de clase activa, y cada tecla sin asignar, con la ruta -- a cualquiera,
  siempre, porque "la Q no hace nada" es el reporte que esto evita. Con todo asignado, nombra
  las teclas.
- Ademas: el regalo del Eternal ahora dice "then EQUIP it in an accessory slot"; la barra de EXP
  anade "- press M" (la tecla real) o "- bind 'Open Eternia Menu' in ..." al aviso de puntos.
- Tests: FirstStepsSourceSmokeTest (nuevo; roto 4 veces: caza): orden de pasos, teclas reales y
  UNBOUND, lineas de chat, chat diferido, capa y gates del UI, etiqueta con FindFirstNPC +
  ClampWorldAnchored, regalo con EQUIP, barra de EXP con tecla. FirstStepsUI anadido a las listas
  de OverlayClamp y OverlayPlayerState. Suite completa verde.
- Mismo dia, tras verlo el dueno ("mas grande la fuente de todo first steps"): pasos a escala 0,8
  (la UI usa 0,55-0,62), titulo y ruta a 0,72, panel de 600 px y lineas de 28; la etiqueta
  sobre el Eternal a 0,7 en una pildora de 300 px. Pineado en el test.
- Y despues, con captura ("borra lo de la etiqueta de the eternal talk to me... no esta bien la
  interfaz del first steps acomodalo"): la etiqueta sobre el Eternal se quita (y sale de la
  lista de OverlayClamp). El panel estaba mal armado: DrawPanel dibuja una banda de titulo de
  56 px con una regla debajo, y la lista empezaba DENTRO de la banda, con la regla tachando el
  primer paso. Ahora la altura de banda se pasa explicita, el titulo va en la banda y la lista
  empieza bajo la regla (ListTop = 56 + 14); alto = banda + lineas. Pineado en el test.
- Y despues ("no me deja hablar el first steps con el npc porque tapa el recuadro de
  conversacion"): el panel esta justo donde se abre el dialogo del NPC. Se oculta mientras el
  jugador ESTA haciendo un paso: hablando (player.talkNPC >= 0), con el inventario abierto
  (craftear, equipar), en los ajustes (asignar teclas) o en el mapa. Pineado en el test.
- Y la barra de EXP (captura: "acomodar la barra de exp sin que tape el cuadro"): la fila de
  arriba (EXP + panel de clase) tapaba las columnas de monedas y municiones del inventario
  vanilla. Nuevo gate EterniaUI.ShouldDrawHudStrip: las tiras de arriba se apartan con el
  inventario, los ajustes, los keybinds o el mapa abiertos (no con los paneles del mod: la
  barra es la puerta a ellos). Nada de offsets por resolucion/escala. FirstSteps lo usa tambien.
  Test ExpBarPlacement pinea el gate y su uso (roto 2 veces: caza); OverlayPlayerState acepta
  ShouldDrawHudStrip como gate valido.
- Y despues ("que tal si en vez de quitarlo solo lo reduces del tamano"): esconder era la
  primera respuesta; el dueno prefiere que se ACHIQUE. Con el inventario abierto la fila de
  arriba se dibuja compacta (paneles de 272 en vez de 368, fila de 558 en vez de 750, EXP 44 o 64
  de alto, clase 56, textos mas chicos) y, si aun asi tocaria el inventario, se desliza a la
  derecha como UNA fila (EterniaUI.TryGetTopRowPanel y TryPlaceClearOfInventory: borde derecho
  del inventario a 660 px de UI, reserva arriba-derecha de 500 px para corazones y loadouts).
  Solo cuando ni asi cabe (pantallas chicas, UI grande) se esconde. First Steps hace lo mismo
  con reserva de 340 (el minimapa) y ya no se oculta con el inventario: los pasos ocurren
  ahi. ShouldDrawHudStrip se queda solo con ajustes, keybinds y mapa. Tests ExpBarPlacement
  (4 pines, rotos y cazados) y FirstSteps actualizados; changelog de las descripciones al dia.
- Pendiente: verlo en juego con un personaje nuevo (checklist P1 "Prueba in-game").

## 2026-09-16 - Cada puno con SU mano y SU firma (13 formas, 13 mecanicas unicas)

- Pedido del dueno tras ver los 13 punetazos: "haz que cada uno tenga un sprite diferente y que
  hagan cosas unicas". Hasta ahora los punetazos eran el mismo puno recoloreado y las armas eran
  "un debuff N segundos" (Nightfall y Luminite el MISMO, Ichor; Hallowed con Cursed Inferno).
- **Arte** (tools/gen_punches.ps1, 2x2): 13 MANOS distintas, no recolores: vendas (Padded), barra
  de nudillos remachada (Iron), guantelete con placa de oro y punos de cuero (Prospector), espinas
  y enredadera (Thornfist), roca agrietada de lava con llamas (Molten), GARRA abierta con garras de
  hueso (Bloodfeast), guante de boxeo con cordones (Training), cristales de hielo en los nudillos
  (Mythril), halo (Hallowed), media luna de eclipse detras (Nightfall), goteos y manchas
  (Plaguebringer), mano de cristal facetado (Luminite), aura de puas (Eternal Fury). 26-36 px.
- **Firmas** (IFistWeapon gana `ConfigurePunch`, `ModifyPunchHit` y `OnPunchHit(owner, target,
  punch, hit)`; ninguna toca el Combo): Padded RAFAGA (cada 3.er acierto lanza un jab gratis a
  1/2), Iron ATRAVIESA (penetrate 2), Prospector FIEBRE DEL ORO (Midas 5 s), Thornfist ZARZA
  (Poisoned 6 s; 4.o golpe a envenenado = estallido de esporas 70 px 1/2 dano), Molten CALOR (On
  Fire; +5 %/carga hasta 5 por golpes a enemigos ardiendo, se enfria a los 2 s), Bloodfeast
  FESTIN (2 de vida 1/3, siempre bajo media vida, matar cura 10), Training JUEGO DE PIES
  (Swiftness 1,5 s), Mythril CARAMBANOS (Frostburn; 1/2 de bajar un FrostBoltSword vanilla sobre
  un enemigo con Frostburn, 60 %), Hallowed RADIANCIA (crit +12; el critico estalla en luz 100 px
  60 %), Nightfall ECLIPSE (Ichor; la sombra del punetazo salta al enemigo mas cercano a 240 px,
  60 %), Plaguebringer CONTAGIO (Venom; un envenenado que muere contagia a 120 px, 40 %), Luminite
  GRAVEDAD (HitDirectionOverride hacia el dueno, x1,5; a <= 48 px el empuje se reduce a 1/4),
  Eternal Fury FURIA (Shadowflame; +3 % velocidad de ataque por carga hasta 10 via
  UseSpeedMultiplier, se va a los 1,5 s). Ichor y robo de vida salen de Luminite/Eternal Fury.
- **Infra**: FistEffects.Burst (proyectil FistBurst invisible: hitbox de radio ai[0] tres frames,
  golpea a cada uno una vez, anillo de polvo ai[2], debuff ai[1] via Inflict; se dimensiona en el
  primer AI para los clientes remotos), FistEffects.Echo (un FighterPunchProjectile con su clase
  en ai[1]: KindHand 0 / KindJab 1 / KindShadow 2; un eco nunca lanza otro eco),
  FistEffects.NearestOtherEnemy. El punetazo pasa a inmunidad local (usesLocalNPCImmunity,
  cooldown -1): sin eso el jab o la sombra rebotaban en los 10 frames de inmunidad vanilla del
  dueno. La sombra se dibuja oscura y violeta (PreDraw por clase). Todo se genera en el cliente
  dueno (Burst/Echo comprueban Main.myPlayer).
- Tooltips de los 13 en en-US.hjson nombran la firma (el Training Gauntlet no tenia). Guia del
  Peleador: tabla §5 rehecha con la columna "Firma" y nota en §1.
- Tests: FistSignatureSourceSmokeTest (nuevo; roto 5 veces: caza): las 13 firmas pin a pin, ningun
  debuff es firma de dos punos, todos tienen un gancho, la infraestructura (kinds, inmunidad
  local, Burst/Echo/NearestOtherEnemy, FistBurst) y los tooltips. FistPunchIdentity: tabla de
  polvos nueva y SILUETAS distintas por pares (cazo Padded vs Prospector iguales: cola de venda y
  puno acampanado). FistArsenal: la regla de efecto pasa a "todo puno tiene firma";
  FistEffects: 7 punos inflingen. Suite completa verde.
- Pendiente: Build + Reload; sentir los numeros jugando (jab 1/2, calor +25 %, furia +30 %).

## 2026-09-14 - Cada puno lanza SU punetazo (13 sprites, rastro del efecto)

- Pregunta del dueno: "el sprite del misil es el mismo vdd?". Si: los 13 punos lanzaban el mismo
  FighterPunchProjectile con la misma mano bronceada, mientras cada espada del Espadachin tiene su
  tajo propio.
- Arte: tools/gen_punches.ps1 (nuevo, 2x2) dibuja un `<Puno>_Punch.png` junto al icono de cada
  arma: sigue siendo un puno (la forma es lo que lo hace leer como punetazo), pero pintado en SU
  material (las mismas semillas del icono, para que mano y punetazo casen), con los nudillos del
  color de su efecto (veneno verde, fuego naranja, sangre, escarcha, llama maldita, icor, veneno
  de plaga, llama sombria) y los tiers altos un pixel mas grandes (26 -> 34 px). 13 sprites, los
  13 distintos.
- Codigo: IFistWeapon gana `PunchTexture` (por defecto la textura del item + "_Punch") y
  `PunchDust` (por defecto humo). FighterPunchProjectile lee ambos del puno en mano UNA vez
  (LookAtFist: en OnSpawn y, para los clientes remotos que nunca ven OnSpawn, en el primer AI),
  dibuja el sprite del puno en PreDraw girando como antes (si el puno no tiene sprite, cae al
  compartido) y deja el rastro con el polvo del puno. Los 9 punos con efecto declaran su polvo
  (Thornfist Poisoned, Molten Torch, Bloodfeast Blood, Mythril IceTorch, Hallowed CursedTorch,
  Nightfall/Luminite Ichor, Plaguebringer Venom, Eternal Fury Shadowflame); los 4 sin efecto
  (Padded, Iron, Prospectors, Training) ahora implementan IFistWeapon (antes no, y sin la interfaz
  el punetazo no encontraba su sprite) y dejan humo. Ningun numero cambia.
- Tests: FistPunchIdentitySourceSmokeTest (nuevo; roto 5 veces: caza): cada puno es IFistWeapon
  con su PNG (cuadrado, 24..36 px, >= 40 pixeles de arte), 13 sprites distintos entre si, la tabla
  puno -> polvo, el proyectil lee PunchDust/PunchTexture, mira en OnSpawn y AI, PreDraw con
  fallback, rastro sin DustID.Smoke a mano, y el generador conoce los 13. PixelScale ya cubre la
  pureza 2x2 de los PNG nuevos. Suite completa verde.
- Pendiente: el dueno debe hacer Build + Reload para ver los punetazos nuevos.

## 2026-09-13 - Playtest: los Thornfist Gauntlets no envenenaban

- Reporte del dueno: "no veo que envenene el Thornfist Gauntlets".
- Causa: el punetazo si llamaba a `target.AddBuff(Poisoned)`, pero vanilla marca inmunes al veneno
  a las criaturas de la jungla (avispones, devorahombres, la Abeja Reina): los punos de la jungla
  no envenenaban justo donde se fabrican. Lo mismo le pasaria a cualquier puno con efecto contra
  un enemigo inmune a su debuff.
- Cambio: FistEffects.Inflict (Content/Items/Weapons/Fighter/FistEffects.cs) levanta la inmunidad
  antes de aplicar -- la misma regla del sangrado: nada se sacude un puno de Guerrero -- y en linea
  aplica en silencio y manda el paquete `InflictDebuff` para que el servidor (cuya tabla de
  inmunidad es la que cuenta) haga lo mismo y sincronice. Los 8 punos con efecto pasan por ahi
  (Thornfist, Molten, Mythril, Hallowed, Nightfall, Plaguebringer, Luminite, Eternal Fury).
- Tests: FistEffectsSourceSmokeTest (nuevo; roto 2 veces: caza): ningun puno usa AddBuff a mano,
  inmunidad levantada ANTES de aplicar, quiet + paquete en cliente, el servidor levanta y acota, el
  manejador enruta. Suite 149/149.

## 2026-09-13 - El pase del Peleador (Fighter, Combo): Remate, escalera, familia, arbol, guia

- Pedido del dueno: "sigamos con la siguiente subclase de guerrero que es el de combo". Mismo
  tratamiento que el Espadachin, en un solo pase (nada jugado todavia).
- **Remate** (FighterSkillPlayer): una pulsacion fallida ahora lo DICE ("ON COOLDOWN", "COMBO
  x/8", "NOTHING IN REACH"; exito: "REMATE xN!"); comprueba objetivos antes de gastar. Ganchos
  Acc* (reset cada frame): AccRemateDamageMult, AccRemateRefundFraction (parte de lo gastado que
  vuelve), AccRemateRadiusBonus. FighterPlayer gana AccHurtComboKeep (fraccion que sobrevive a un
  golpe, base 0,5; el equipo la SUBE con Math.Max, nunca suma), Counterpunch/One-Two/Haymaker.
- **Escalera de armadura**: Ironknuckle e Ironchain eran dos sets de Adamantita casi iguales.
  Ironchain sube a Hallowed + Almas de Poder (16/21/16 = 53, Lime) con identidad propia ("la
  cadena aguanta": +6 tope, un golpe cuesta un cuarto en vez de la mitad, el Remate devuelve un
  cuarto). Nuevo **Titanfist** (Beetle Husk + Nullsteel + Almas de Poder; 22/29/21 = 72, Cyan):
  +10 tope, +2 s, Remate x1,5 y +64 px. Arte: crownhelm + bracedplate + tassets, acero negro y
  oro (la primera pareja wingedhelm+bracedplate coincidia en silueta con Animite: el test lo cazo).
- **Familia del Combo** (Content/Items/ComboFamily.cs): **Unbroken Wraps** (Chain Breaker +
  Endless Rhythm + 8 Almas de Vista) = +11 tope, +3 s, +8 % velocidad, +8 % dano; **Iron
  Covenant** (Unbroken Wraps + Eternal Bulwark + 8 Luminita) = +16 tope, +4,5 s, +8 % velocidad,
  +20 % dano, +12 def y la parte del Bulwark para Espadachin y Escudero. Mismas reglas que la
  familia del Rastro; ademas los dos Covenant se rechazan entre si (los dos contienen el Bulwark)
  y el Bulwark consulta a las dos familias. Iconos: wraps y placa de hierro (el pendant se
  confundia con el Weak Curse: regla `IronCovenant -> plate`).
- **Arbol**: la rama de Combo tenia 8 nodos a mano (1 1 2 2 3 3 3 4) + 11 de relleno a 1 punto.
  Ahora 19 a mano: Follow-Through (4, Remate +50 % alcance), Counterpunch (4, +3 Combo en el primer
  punetazo tras recibir dano), Haymaker (5, +15 % al tope), Second Wind (5, el Remate cura 1 % por
  10 gastados, max 5 %), Sure Footing (5, +1 s y un golpe cuesta un tercio), Knockout (6, Confused
  2 s, jefes exentos), Relentless (6, el Remate se queda 10), Rope-a-Dope (6, +8 % reduccion sobre
  medio Combo), One-Two (6, cada tercer punetazo seguido al mismo enemigo +1), Bare-Knuckle (7,
  bocajarro +1 mas), Ring General (7, cooldown -0,5 s). Keystone Perpetual Motion pasa a 8. Rama
  completa: 88 puntos.
- Docs: docs/fighter-guide.md (nuevo) y guia publicada del Peleador; armor-design (28 sets).
- Tests: FighterPassSourceSmokeTest (nuevo; roto 3 veces: caza): Remate, ganchos, escalera
  (defensa creciente, materiales, identidades), familia (sumas exactas, recetas, absorcion en ambas
  direcciones, Bulwark en las dos), 19 nodos con costes que no bajan y cada uno leido, hjson y PNG.
  Pins actualizados: Armor (Titanfist, Ironchain -> AccHurtComboKeep), ArmorSpriteQuality (28/84),
  Accessory (ganchos nuevos), CrimsonTrailFamily (Bulwark con dos familias), FighterCombo, PassiveTreeDepth
  (70 nodos de Guerrero), SubclassRuntimeGating. Suite 148/148.

## 2026-09-13 - Arbol del Espadachin: siete nodos reales tras Merciless, costes que no bajan

- Pedido del dueno (con captura de "Bleed Adept"): "antes de ese estaba normal, costaba de menos a
  mas, y todos los que le siguen cuestan solo 1... balancea bien los costos... y si tienes alguna
  idea para el arbol del espadachin, con tal que se sienta mas lleno".
- Causa: la rama de Sangrado tenia 12 nodos a mano (1 1 2 2 3 3 3 4 4 4 4 5) y PadBranchesTo la
  rellenaba hasta 19 con cinco nodos "de camino" (Bleed Adept, Focus, Discipline, Insight,
  Resolve) a 1 punto por +2 afinidad y sin comportamiento; luego la keystone a 5.
- Cambio (PassiveRegistry): siete nodos de Espadachin escritos a mano despues de Merciless, todos
  leidos por codigo, con costes 5 5 5 6 6 6 7 (la rama ya no recibe relleno: 19 nodos + keystone):
  - Arterial Strike (5): la Ejecucion pega +30 % (SwordsmanSkillPlayer, executeDamage x1,3).
  - Clean Cut (5): el tajo de sangrado vuela +25 % (CrimsonSlash, timeLeft x1,25 solo en el tajo
    real, no en esquirlas ni ecos).
  - Executioner's Eye (5): criticos contra sangrando +20 % (WarriorBleedPlayer, CritDamage, en el
    golpe directo y en el tajo).
  - Bloodrush (6): +10 % movimiento y +5 % velocidad melee mientras alguien sangre por tu herida
    (SwordsmanPlayer publica BleedingFromMyWounds desde el escaneo de ingreso; PostUpdateEquips).
  - Blood Debt (6): la Ejecucion devuelve 10 de Rastro si mata (una vez por pulsacion, por Refund).
  - Wide Cut (6): la Ejecucion alcanza 64 px (4 bloques) mas en los tres niveles.
  - Deathmark (7): lo que sobrevive a tu Ejecucion recibe +15 % de tu dano 5 s
    (BleedGlobalNPC.DeathmarkTimer, local al cliente como las marcas del Requiem; se lee antes de
    la puerta de "sangrando" porque la marca dura mas que una herida corta).
- Keystone: cuesta max(5, coste del nodo anterior + 1) -> Hemorrhagic Frenzy pasa a 8; las ramas
  rellenas con nodos de 1 conservan su 5.
- Presupuesto: la rama completa cuesta 84 puntos (era 46). Con 1 punto por nivel y una partida que
  llega a Moon Lord por el nivel 45-55, un Espadachin puro toca la keystone farmeando post-ML. Es a
  proposito: el arbol debe sobrar para que elegir importe. Si el dueno lo quiere alcanzable antes,
  la palanca es puntos por nivel, no rebajar nodos.
- Tests: SwordsmanPassiveLadderSourceSmokeTest (nuevo; roto 2 veces: caza): los 19 nodos en orden,
  costes que nunca bajan, cola 5 5 5 6 6 6 7, regla de la keystone, cada nodo nuevo leido por
  codigo (ambas rutas para Eye/Deathmark, timer en el NPC, contador de Bloodrush publicado y
  limpiado). PassiveTreeDepth pasa a 59 nodos de Guerrero; SwordsmanArmorLadder fija el reembolso
  con la nueva forma (`bool killed`). Suite 147/147.
- Docs: guia §7 (tabla de los siete y el presupuesto) y guia publicada.

## 2026-09-13 - La familia del Rastro se funde: Crimson Reliquary y Sanguine Covenant

- Pedido del dueno: "que tal si todos los accesorios los juntamos en uno". Decision en
  decision-log (combinar = mismos numeros en un hueco; nunca apilar con las partes).
- Dos piezas combinadas (Content/Items/Accessories/):
  - **Crimson Reliquary** (Sigil + Chalice + 8 Soul of Sight, yunque de Mithril; rareza Yellow):
    Rastro x1,8 (las dos daban x1,35 x 1,35 = x1,82), +5 % melee, +12 % crit, +2 regen, 0,5 de
    lifeSteal. Dos huecos -> uno.
  - **Sanguine Covenant** (Reliquary + Eternal Bulwark + 8 Luminite Bar, Manipulador Antiguo;
    rareza Purple): Rastro x2,3 (x1,8 x 1,3 = x2,34), +17 % melee, +12 % crit, +12 def, regen y
    robo de vida, y la parte del Bulwark para Peleador (+5 combo, +90 ticks) y Escudero (+20 %
    aura, +15 % radio), para que siga siendo la capstone de cualquier Guerrero. Tres huecos -> uno.
- Regla de familia (Content/Items/CrimsonTrailFamily.cs, fuera de Accessories/ porque el test de
  accesorios exige que todo .cs de esa carpeta sea un accesorio): una pieza combinada no se equipa junto a ninguna que
  absorba (Reliquary: Band, Sigil, Chalice; Covenant: esas, el Reliquary y el Bulwark), en ambas
  direcciones, via `CanAccessoryBeEquippedWith` en las seis piezas. Sin esto un Sigil junto al
  Reliquary contaria dos veces (los multiplicadores de Rastro se multiplican). El tooltip lo dice.
- Arte: tools/gen_items.ps1 gana `Reliquary` -> jar y `Covenant` -> pendant, y la paleta
  `Sanguine` (sangre oscura + oro). Al anadirla salieron a la luz 3 iconos ajenos cambiados: el
  Sort-Object de Windows PowerShell NO es estable y el orden de empate entre claves de la misma
  longitud cambiaba al anadir una clave. Ahora MatchKey recorre las tablas [ordered] a mano: la
  clave mas larga y, en empate, la PRIMERA DECLARADA; se reordenaron Reactor antes que Eternia y
  Drone antes que Omega/Scout para que los 261 iconos existentes salgan byte-identicos.
- Tests: CrimsonTrailFamilySourceSmokeTest (nuevo; roto 3 veces: caza): multiplicador combinado
  <= producto de las partes y ~igual, stats heredados, recetas y bancos, absorcion en ambas
  direcciones en las seis piezas, hjson y PNG, y que el generador no use Sort-Object para las
  claves. Suite 146/146.
- Docs: guia §10 (familia completa y regla) y tabla §14 (Prototype-02, Plantera, Moon Lord), guia
  publicada.

## 2026-09-13 - Medidor de dano en jefes (estilo WoW)

- Pedido del dueno: "cuando hay un boss muestre un grafico de dano como en WoW para ver quien
  hace mas dano".
- Autoridad (Content/Systems/BossDamageMeter.cs, ModSystem): en servidor o individual, cada
  golpe que EterniaGlobalNPC apunta contra un NPC de pelea (jefe, o pieza de uno segun
  BossCodex.IsFightMember: segmentos de gusano, mitades de los Gemelos) se suma a los totales
  de la PELEA actual por jugador. La pelea empieza el tick en que hay un NPC de pelea vivo (o
  con el primer golpe, para no perderlo) y termina el tick en que no queda ninguno. Los totales
  salen por paquete `DamageMeter` a todos los clientes cada 20 ticks (3 veces por segundo) y una
  vez mas, marcados FINAL, al terminar. En individual se escribe el snapshot directo. Incluye el
  sangrado (a su dueno) y descuenta el exceso, igual que el reparto de EXP: medidor y EXP
  coinciden.
- Panel (Content/UI/BossDamageMeterUI.cs): abajo a la derecha (nada del HUD del mod vive ahi),
  cabecera "DAMAGE / DAMAGE DONE" + nombre del jefe + tiempo de pelea; una fila por jugador con
  dano, ordenadas de mayor a menor (max. 8): barra en el color del Soul del jugador escalada
  contra el lider (la del lider llena, convencion WoW), "1. nombre", dano compacto (12.3k),
  % del total y DPS. Tu fila lleva borde blanco. Tras la muerte se queda 10 s y se desvanece.
- ETERNIA.cs: paquete `DamageMeter` (cliente lee). BossCodex gana `IsFightMember(type)`.
  EterniaUI.FitText pasa a public.
- Tests: BossDamageMeterSourceSmokeTest (nuevo; roto 3 veces: caza). Suite 145/145.
- Prueba a mano pendiente: dos clientes viendo el mismo medidor (ya en la checklist del roadmap).

## 2026-09-13 - Multijugador: la EXP se reparte por cuota de dano

- Pedido del dueno: "la exp se reparte en base a quien hizo mas dano". Antes, en linea, toda la
  EXP iba al ultimo que toco al enemigo (lastInteraction).
- Cuenta (EterniaGlobalNPC): vanilla solo recuerda QUIEN toco a un NPC, no cuanto. Ahora cada
  golpe se apunta donde lo aplica la autoridad: `HitEffect` corre dentro de StrikeNPC en el
  servidor (el manejador de DamageNPC ya marco al remitente como lastInteraction) y en
  individual; un cliente de multijugador tambien corre HitEffect (prediccion y golpes
  retransmitidos) y no cuenta nada. Se descuenta el exceso sobre la vida restante (la vida ya
  esta reducida cuando corre HitEffect). El dano por tiempo del sangrado se apunta a su dueno
  (una sesentava por tick). La tabla se asigna al primer golpe: los slots que nunca reciben
  dano no cuestan memoria.
- Reparto (`SplitExperience`): cuota = EXP x (dano del jugador / dano total de los jugadores
  activos), redondeada, minimo 1. Un jugador desconectado no cuenta y su parte vuelve al bote.
  Sin cuenta (muerte por el mundo, o nada apuntado): al ultimo que toco, como antes. El servidor
  manda a cada participante su paquete AddExperience; en individual se aplica directo (con un
  jugador la cuota es el 100 %, nada cambia en solitario).
- Tests: ExperienceShareSourceSmokeTest (nuevo; roto 3 veces: caza). EnemyRaritySourceSmokeTest
  actualizado (AddExperience(share), lastInteraction como fallback). Suite 144/144.

## 2026-09-13 - Multijugador: el sangrado es autoritativo en el servidor; Codice y Grimorio viajan

- Pedido del dueno ("asi como esta se puede jugar ya multijugador?" -> "hazlo ahora"). Auditoria:
  rareza/nivel, EXP, IA del Prototype, cargas y efectos al golpear ya estaban guardados para red;
  el estado del jugador (Rastro, nivel, pasivas, armaduras, mejoras permanentes) vive en su cliente
  y no necesita sincronia. Lo roto: el sangrado, el Codice de jefes y las muertes de Grimorio.
- Sangrado (BleedGlobalNPC + WarriorBleedPlayer + ETERNIA.cs):
  - Antes: timer y dueno de la herida eran campos del NPC escritos SOLO en el cliente que golpeo
    (los hooks OnHitNPC* corren en el cliente). El servidor, unico que aplica el dano por tiempo,
    nunca veia el timer: en linea el sangrado mostraba el icono y no hacia dano; sin herida no hay
    ingreso de Rastro, ni bonos contra sangrando, ni Hemorragia. Ademas `buffImmune = false` solo
    se aplicaba en el cliente y el AddBuff de vanilla lo rechazaria el servidor para gusanos/jefes.
  - Ahora: UNA entrada, `BleedGlobalNPC.Apply(npc, dueno, ticks, danoPorTick)`: levanta la
    inmunidad, AddBuff (quiet en cliente de multijugador; normal en servidor e individual, y el
    servidor lo sincroniza solo) y fija timer/dueno/dano. El cliente que golpea la llama en local
    (respuesta inmediata) y en linea manda el paquete `ApplyBleed`; el servidor toma como dueno
    al REMITENTE (nunca lo que diga el paquete), acota duracion y dano, aplica y lo repite a los
    demas clientes (ignoreClient: remitente) para que "solo TUS heridas te pagan" coincida.
  - El dano por tick viaja con la herida (`BleedDamagePerTick`: curva de afinidad + Rupture,
    calculado en el cliente que golpea) y se guarda en `BleedDamage`: el servidor no conoce el
    arbol de pasivas de un jugador remoto y no debe necesitarlo. En el servidor el dueno solo tiene
    que estar activo (no se re-comprueba el Soul: la puerta que abrio la herida ya lo hizo y un
    falso negativo ahi seria el mismo bug).
- Codice de jefes (BossLogGlobalNPC): OnKill corre en el servidor en linea; antes salia por
  `Main.dedServ` y nadie quedaba acreditado. Ahora manda `BossLogRecord` a cada jugador con
  `npc.playerInteraction[i]` (los mismos flags del boton), o al ultimo que lo toco si no hay
  ninguno; el cliente escribe su propio Codice.
- Grimorio (NecromancerKillGlobalNPC): en servidor manda `GrimoireKill` al que mato
  (lastInteraction); antes leia Main.LocalPlayer, que en servidor no existe.
- Herramienta: `tools\mp-server-smoke.ps1` levanta un servidor dedicado con SOLO Eternia en un
  directorio de guardado aislado (no toca enabled.json ni mundos), mundo pequeno autocreado, y
  comprueba "Finalizing Content: Eternia" + "Mod Load Completed" + "Server started" sin errores
  (descarta el IOException de Console.Clear con stdout redirigido). Pasa con el .tmod construido
  en el juego el 12-09; hay que reconstruir en el juego para que pruebe el netcode nuevo.
- Tests: MultiplayerBleedSourceSmokeTest (nuevo; roto 5 veces: caza). BleedPassiveTree, BossLog
  y SwordsmanBleed actualizados a la nueva arquitectura (Rupture en BleedDamagePerTick, inmunidad
  en Apply, Codice por paquete). Suite 143/143.
- Pendiente a mano: dos clientes contra el servidor (checklist en roadmap). Decision abierta:
  repartir la EXP a todos los que pegaron, no solo al que mata.

## 2026-09-13 - Prototype-01 suelta el Prototype Learning Module (+5 % EXP, una vez por personaje)

- Pedido del dueno: "que el Prototype-01 soltara un item consumible que te haga ganar un 5 % mas
  de exp y solo se pueda consumir una vez".
- Item nuevo: Content/Items/Consumables/PrototypeLearningModule.cs. Consumible que se alza
  sobre la cabeza (HoldUp, sonido de Cristal de Vida), rareza naranja, se vende por 1 oro.
  `CanUseItem` devuelve false si el personaje ya lo absorbio; `UseItem` (solo el cliente dueno)
  lo registra con TryTakePermanentUpgrade, muestra "+5% EXP" y chispas; el tooltip de una
  segunda copia dice "Already absorbed: one per character". Prototype-01 lo suelta en cada
  muerte (ItemDropRule.Common): las copias extra son para otro jugador o para vender.
- EterniaLevelPlayer: libro de mejoras permanentes (`permanentUpgrades`, claves guardadas) +
  `PermanentExpBonusPercent` (guardado). AddExperience multiplica la cantidad ENTRANTE por
  (1 + bono/100) antes de sumarla: cubre el juego individual y el paquete de EXP que el servidor
  manda al que mata. Redondeo normal.
- Arte: tools/gen_items.ps1 gana la regla `Module` -> forma `chip` (14x14) con la paleta
  Prototype (gris acero + cian); el resto de los 260 iconos salio identico. Localizacion: bloque
  con DisplayName y tooltip de tres lineas.
- Tests: PermanentExpUpgradeSourceSmokeTest (nuevo): +5, consumible HoldUp, CanUseItem gateado,
  TryTake refuse-repeat, guardia de cliente dueno, tooltip, save/load de claves y bono,
  multiplicar ANTES de sumar, drop en Prototype01, hjson y PNG. Roto 3 veces: caza.
  Suite 142/142.
- Docs: guia (parrafo "Lo que suelta Prototype-01") y guia publicada (linea Botin).

## 2026-09-13 - Los mobs normales suben de nivel con el mundo (suelo por progresion)

- Pedido del dueno: "cuando se pase a hardmode todos los mobs enemigos tambien suban de nivel y
  ya no salgan de niveles bajos". Hasta ahora el nivel de un mob normal salia SOLO de su rareza
  (Common 1-4 ... Nightmare 40-60): un zombi de hardmode seguia siendo Lv.1-4 y la etiqueta
  no decia nada del mundo.
- Cambio (EterniaGlobalNPC): `WorldLevelOffset()` se SUMA a la tirada de rareza de los
  enemigos no-jefe: pre-HM +0 (ese balance se ajusto a mano y nadie pidio moverlo), hardmode
  +20, los tres mecanicos +30, Plantera +40, Golem +50, Moon Lord +60. Un Common de hardmode
  queda Lv.21-24; un Nightmare post-Moon Lord, Lv.100-120. Los jefes no cambian (siguen con
  BossLevelProgressionScale x0,2 / x0,6 / x1).
- Que hace el nivel: +5 vida, +0,5 dano y +0,33 defensa por nivel, y la EXP sube con el
  (vida/10 + nivel x 2). En hardmode temprano son +100 vida, +10 dano y +6 defensa sobre un
  mob de 150-400 de vida; post-Moon Lord +300 / +30 / +20.
- Multijugador: la tirada la hace el servidor y el nivel ya viajaba en SendExtraAI; nada nuevo
  que sincronizar.
- Tests: EnemyRaritySourceSmokeTest fija la escalera 60/50/40/30 y `hardMode ? 20 : 0`, las
  puertas (downedMoonlord, downedGolemBoss, downedPlantBoss, los tres mechs), que se aplique
  solo en la rama no-jefe y ANTES de alimentar vida/dano/defensa. Roto 3 veces: caza.
  Suite 141/141.

## 2026-09-12 - Playtest: radios de Hemorragia 28 -> 32 y Aniquilacion 40 -> 50 bloques

- Pedido del dueno: "hemorragia subela a 32 y aniquilacion a 50 bloques". Finisher se queda en 20.
- Cambio: SwordsmanSkillPlayer `RadiusHemorrhage` 448 -> 512 px, `RadiusAnnihilation` 640 ->
  800 px. Tiene sentido con la regla nueva de Hemorragia (abre, no corta): una zona mas ancha
  son mas objetivos para la SIGUIENTE Q, no mas dano ahora; y 800 px sobrepasa el alto de una
  pantalla 1080p, asi que Aniquilacion limpia lo que ves.
- Leccion del banner (AwakeningCeremony.TryDeepening) y comentario de SwordsmanPlayer
  actualizados a 32 / 50; MechanicDeepeningSourceSmokeTest los lee del codigo y exige que el
  texto los cite. CrimsonTrailSourceSmokeTest fija 20 / 32 / 50 tiles (roto con 448: cazan
  los dos tests). Suite 141/141.
- Docs: guia §6 y §11 (repo) y guia publicada (tabla de niveles y Plantera).

## 2026-09-12 - Playtest: en Hemorragia la Q mataba a enemigos que no sangraban

- Reporte del dueno: "tengo la barra cargada y alguien sin sangrado lo mata, y eso deberia
  hacerlo en aniquilacion, no en hemorragia".
- Causa: desde Hemorragia la ejecucion aplicaba SU sangrado a todo lo que tenia en rango y
  en el mismo pulso golpeaba a todo lo que acababa de abrir. El burst (50 + 5 x afinidad, x2 /
  x2,5 con Gorewrought / Carnifex) son cientos de puntos: un enemigo sano moria a la Q sin
  haber sangrado nunca, que es la promesa de Aniquilacion, no la de Hemorragia.
- Cambio (SwordsmanSkillPlayer.PerformCrimsonExecution): se lee `wasBleeding` ANTES de abrir;
  Hemorragia abre a todo lo que hay en rango, pero el burst solo lo recibe lo que YA sangraba.
  Lo recien abierto muestra `OPENED` (texto pequeno, poco polvo) y queda para la siguiente Q.
  El wipe de Aniquilacion sigue sin depender de si la herida era vieja o nueva: bajo el umbral,
  muere -- es la UNICA forma en que la ejecucion mata algo que no sangro antes. El peaje de
  Carnifex sigue contando muertes por burst o por wipe. Tier 1 (Finisher) no cambia.
- Ritmo resultante: abrir con una Q (o con la espada) y ejecutar con la siguiente. La leccion
  del banner HEMORRHAGE ahora lo dice: "what already bled takes the cut, the rest is OPENED for
  your next press".
- Tests: CrimsonTrailSourceSmokeTest fija el orden (leer antes de abrir), el golpe gateado por
  `wasBleeding`, el wipe sin ese gate y el texto OPENED; roto 2 veces: caza. Suite 141/141.
- Docs: guia §6 y §11 (repo) y guia publicada (tabla de niveles, Plantera).

## 2026-09-12 - Playtest: matar a Plantera no anunciaba la Hemorragia

- Reporte del dueno: "cuando derroto a Plantera no me dice nada de la hemorragia que
  desbloquie". MechanicTier lee el mundo (downedPlantBoss / downedMoonlord) y todas las
  mecanicas crecian en silencio; la del Espadachin cambia de COMPORTAMIENTO (la Q sangra la
  zona sola) y nadie lo decia. Solo el Eternal lo insinuaba si le preguntabas.
- Cambio: la CEREMONIA del Despertar se reutiliza para el ahondamiento.
  - PromotionBannerUI: parametro `eyebrow` (por defecto THE SOUL HAS CHOSEN; aqui YOUR MECHANIC
    DEEPENS) y `IsShowing`.
  - AwakeningCeremony.BeginDeepening(subclase, tier): misma luz que se recoge, flash, rugido,
    sacudida y banner; texto por subclase y tier en TryDeepening. Espadachin: HEMORRHAGE
    ("bleeds everything within 28 tiles BY ITSELF") y ANNIHILATION ("reaches 40 tiles and
    outright KILLS anything under 25% life"). Las demas subclases citan los numeros de
    MechanicTierPlayer para SU mecanica (Fighter: +3 combo y +1 s; Guardian: +10 % aura y
    +12 % radio; Archer: +20 % carga, -15 % perdida, +10 % Perfect Shot...). Cursed Mage e
    Infinity Mage no reciben banner porque el tier no les hace nada (mejor silencio que una
    promesa falsa; queda como hueco conocido). Se repite en chat.
  - MechanicDeepeningPlayer (nuevo): guarda `AnnouncedMechanicTier` por personaje (default
    Awakened para saves viejos: al entrar a un mundo ya post-Plantera lo ves una vez); dispara
    2 s despues del cambio de tier, solo jugador local, solo con subclase promovida real (mismo
    test que PromotionRewardPlayer) y nunca encima del Despertar (IsRunning / IsShowing).
- Tests: MechanicDeepeningSourceSmokeTest (nuevo): guardado, gates, eyebrow, chat, radios y
  umbral del Espadachin leidos de SwordsmanSkillPlayer (448/640 px -> 28/40 tiles, 0.25),
  cada GetModPlayer<X> de MechanicTierPlayer tiene leccion, numeros 20/15/10 espejados, `_ =>
  null`. Roto 3 veces a proposito: caza. Suite 141/141.
- Docs: guia §6 (repo) y guia publicada (callout bajo la tabla de niveles y nota en Plantera).

## 2026-09-12 - Playtest: el tajo del Sanguine Cleaver no alcanzaba a los Gemelos

- Reporte del dueno: "cuando me enfrento a los The Twins no alcanzo a pegarles". El estilo Wide
  volaba a 0,45 x 15 = 6,75 px/tick durante 28 ticks: 189 px, 12 tiles. Retinazer flota a
  20-25 tiles. La guillotina cargada (click derecho) era peor: 5-7 px/tick con un freno del 5 %
  por tick y 46 ticks, unos 8 tiles a carga completa.
- Cambios:
  - CrimsonSlash, Wide: velocidad x0,7 y 42 ticks -> 441 px (~28 tiles), el mismo alcance que
    el estilo Clean de referencia. El peso se queda en el tamano de la media luna (1,6) y en
    que atraviesa todo, no en un tajo que muere antes de llegar.
  - SanguineCharge / SanguineGuillotine: lanzamiento 8 + 4 x carga px/tick (era 5 + 2), freno
    2,5 %/tick (era 5 %) y 60 ticks (era 46) -> 16 tiles con un toque, 23 a carga completa.
    Sigue frenando al morder, solo que no hasta pararse.
- Tests: SwordSlashStyleSourceSmokeTest calcula el alcance del Wide (15 x factor x vida) y exige
  >= 400 px; SwordChargeRequiemSourceSmokeTest calcula el de la guillotina a carga completa
  (v0 x (1 - freno^vida) / (1 - freno)) y exige >= 320 px, con freno < 1. Ambos rotos a
  proposito con los valores viejos: cazan (189 px / 229 px). Suite 140/140.
- Docs: swordsman-weapons (entrada del Cleaver), guia §14 (fila Gemelos) y guia publicada.

## 2026-09-12 - Escalera de armadura del Espadachin: Gorewrought y Carnifex

- Pedido del dueno: "en hardmode se ocupa la misma armadura, la Hemocarnage; me gustaria que
  agregaras mas que igual te beneficie para tu subclase de espadachin y agregar una armadura
  definitiva pre-Moon Lord". Decision de diseno en decision-log (escalera por subclase).
- Dos sets nuevos, cada uno un peldano mas tarde y con identidad propia sobre la misma mecanica:
  - **Gorewrought** (tras los mecanicos): 12/18/14 Hallowed Bar + 8/10/8 Soul of Fright, yunque
    de Mithril. Def 16/21/16 = 53, rareza Lime. Piezas: +10 % crit / +14 % melee +6 % velocidad
    / +8 % crit +10 % movimiento. Set: +20 % contra sangrando, +180 ticks (3 s) de sangrado,
    Ejecucion Carmesi x2. SIN Rastro extra a proposito (es la respuesta "pego mas" al "ejecuto
    mas" de Hemocarnage).
  - **Carnifex** (tras Golem, la definitiva pre-Moon Lord): 6/8/6 Beetle Husk + 8/12/10
    Nullsteel Bar + 6/8/6 Soul of Fright. Def 22/29/21 = 72 (Beetle vanilla 68-73), rareza Cyan.
    Piezas: +12 % crit +6 % melee / +18 % melee +10 % velocidad / +8 % crit +12 % movimiento.
    Set: Rastro x1,3 (por DEBAJO del x1,6 de Hemocarnage, para no deshacer el playtest de la
    barra), +25 % contra sangrando, Ejecucion x2,5 y **15 de Rastro por enemigo que la
    ejecucion mata** (el peaje: solo muertes, un jefe nunca devuelve nada).
- Ganchos nuevos (patron Acc*, reset cada frame): WarriorBleedPlayer.AccBleedingTargetDamage
  (se suma al mismo pote que Execution/Exsanguinate, en golpe directo Y en el tajo) y
  AccBleedDurationBonus (GetBleedDuration); SwordsmanSkillPlayer.AccExecutionDamageMult (el
  burst) y AccExecutionKillRefund (PerformCrimsonExecution cuenta `!npc.active || life <= 0`
  tras el golpe o el wipe). CrimsonTrailPlayer.Refund(int): suma fija, FUERA de
  AccTrailGainMult, con tope 100. Texto "TOLL +N" sobre el jugador al cobrar.
- Arte: tools/gen_armor.ps1 gana dos filas y dos opciones de casco: 'plume' (greathelm, penacho
  dorado que barre hacia atras; Gorewrought, paleta vino + hueso + oro) e 'ironmask' (deephood
  con mascara de hierro y una ranura roja; Carnifex, paleta hierro negro + capa de sangre +
  rojo arterial, capa `cape`+`plate` como Wraithite). Los 25 sets anteriores salieron
  byte-identicos (el generador es determinista). 14 PNG nuevos, todos 2x2.
- Localizacion: 6 bloques nuevos en en-US.hjson junto a Hemocarnage (tML anadira los suyos si
  faltan; los 5 DisplayName de proyectiles de tML siguen fuera del commit).
- Tests: SwordsmanArmorLadderSourceSmokeTest (nuevo: defensa creciente 43 < 53 < 72, Carnifex
  66-75 y sin Luminita/fragmentos, materiales por peldano, identidades numericas, Rastro de
  Carnifex < 1,60, cada gancho CONSUMIDO donde importa, Refund y no Add, nombre+tooltip por
  pieza; verificado que muerde con 4 roturas). ArmorSourceSmokeTest y
  AccessorySourceSmokeTest registran sets y ganchos; ArmorSpriteQuality pasa a 27 sets / 81
  iconos. Suite completa 140/140.
- Docs: armor-design (27 sets, filas nuevas, Aegis ya no es "cima de guerrero"), guia §10 y
  tabla §14 (repo) y guia publicada (tabla de escalera + columna Armadura por jefe).

## 2026-09-12 - Playtest: Hemophage Sigil x1,60 -> x1,35 y +8 % -> +5 % melee

- Pedido del dueno: "Hemophage Sigil NERFealo" (tras el reporte de que la barra carmesi se
  llena demasiado rapido).
- Por que era el mas fuerte: los multiplicadores de Rastro se MULTIPLICAN entre si (todos
  hacen `AccTrailGainMult *=`). Hemocarnage x1,6 · Sigil x1,6 · Chalice x1,35 · Bulwark x1,3 ·
  Band x1,3 = x5,8; con el Sigil a x1,35 la misma pila queda en x4,9. Sigil + Chalice pasan
  de x2,16 a x1,82; con Hemocarnage, de x3,5 a x2,9. Ademas era el unico accesorio de Rastro
  que sumaba dano melee (+8 %): ahora +5 %, como referencia el Warrior Emblem da +15 % y
  cuesta la mitad.
- Cambio: HemophageSigil.cs `AccTrailGainMult *= 1.35f` (era 1.60f) y `GetDamage(Melee) +=
  0.05f` (era 0.08f). Receta intacta (Bloodletter Band + Warrior Emblem + 10 Soul of Night
  en yunque de Mithril). Tooltip en en-US.hjson: "floods in 35% faster, +5% melee damage".
- Tests: AccessorySourceSmokeTest fija 1.35f y 0.05f (roto volviendo a 1.60f: caza).
  Suite completa 139/139.
- Docs: guia §5 y tabla §11 (repo) y la guia publicada: x1,35; Sigil + Chalice x1,82.
- Siguiente palanca si la barra sigue rapida: las ganancias base (+3 por golpe a sangrando ->
  +2), no mas nerfs a accesorios.

## 2026-09-12 - Playtest: Ejecucion Carmesi cuesta 70, no 50

- Reporte del dueno: "la barra del crimson se carga muy rapido y para gastarla deberia ser
  el 70 %, no el 50 %".
- Cambio: SwordsmanSkillPlayer `TechniqueCost` 50 -> 70. Merciless sigue restando 10 (60); la
  keystone Hemorrhagic Frenzy sigue sumando 25 (95, dentro del tope de 100). La linea de fuego
  de la barra la dibuja CrimsonTrailUI desde EffectiveCost(), asi que se mueve sola al 70 %.
  No se tocaron las ganancias (+3 por golpe a sangrando, +1/s por enemigo, tope 3): subir el
  coste ya alarga el ciclo un 40 %; si sigue rapido, la siguiente palanca son las ganancias.
- Tests: CrimsonTrailSourceSmokeTest fija 70 (roto volviendo a 50: caza). Suite 139/139.
- Docs: guia §5 y §11 (repo) y la guia publicada (barra, "70 · Q", mensajes) actualizadas.

## 2026-09-12 - Playtest: Prototype-01 "se acerca demasiado al personaje muchas veces"

- Reporte del dueno. Causas en la fase 1: (a) dos de sus tres ataques son cargas A TRAVES del
  jugador (dash de espada, lanza), asi que dos tercios de la pelea era el jefe encima; (b) el
  dash se preparaba con MoveToward(player.Center): la maquina se te echaba encima ANTES de
  embestir; (c) entre ataques flotaba a 300 px durante 48 ticks (0,8 s).
- Cambios (PrototypeBoss, solo fase 1; las fases 2 y 3 mantienen su presion):
  - Pool de ataques con una entrada extra de PlasmaVolley: la mitad de los ataques a distancia
    (antes 1/3).
  - Anclaje de reposicion a 360 px (antes 300) y 64 ticks de espera (antes 48).
  - El dash se prepara desde un punto a 200 px al lado del jugador y 70 por encima, en el
    lado en que ya esta, en vez de derivar hacia su centro. La embestida sigue atravesando.
- Tests: BossPrototypeSourceSmokeTest ancla las tres cosas y prohibe el MoveToward al centro
  del jugador (roto: caza). Suite 139/139.
- No visto en juego. Si sigue pegado: dashCount de fase 1 de 2 a 1, o anclaje 400.

## 2026-09-12 - Prototype-01 (y 02) sin barra de vida ni marcador de mapa: faltaba [AutoloadBossHead]

- Reporte del dueno: "el Prototype-01 no muestra barra de vida como los demas bosses".
- Causa: la barra de jefe vanilla (CommonBossBigProgressBar) exige que el NPC tenga un icono de
  cabeza de jefe REGISTRADO (GetBossHeadTextureIndex != -1). BossHeadTexture de tModLoader
  defaulta a "<Texture>_Head_Boss" -- el PNG existia desde el 2026-09-11 -- pero tML solo lo
  carga y registra en las clases marcadas con `[AutoloadBossHead]`. Ni Prototype01 ni
  Prototype02 la llevaban: sin indice, sin barra y sin icono en el mapa. El comentario de
  PrototypeBoss daba por hecho que el nombre por defecto bastaba; corregido.
- Cambio: `[AutoloadBossHead]` en las dos clases concretas (el atributo va en la clase
  concreta, no en la base abstracta).
- Tests: BossPrototypeSourceSmokeTest exige el atributo justo encima de cada `public class
  PrototypeNN : PrototypeBoss` (roto quitandolo del 02: caza). Suite 139/139.
- No visto en juego: tras Build + Reload, invocar el 01 y comprobar barra + icono en el mapa.

## 2026-09-12 - El Eternal no vendia NADA pre-hardmode (nombre de tienda), y el Corrupted Soul Core parecia de hardmode

- Reporte del dueno: "no me sale que el Eternal venda el Corrupted Soul Core" y "para el
  crafteo se necesitan cosas de hardmode".
- Bug 1 (real, y gordo): EternalNPC.ModifyActiveShop comparaba `shopName != "Shop"`, pero
  tModLoader pasa el nombre COMPLETO ("ETERNIA/EternalNPC/Shop", NPCShopDatabase.GetShopName).
  La comparacion fallaba siempre y el metodo volvia sin poner nada: la tienda estaba vacia
  antes de hardmode (ni equipo inicial por Soul, ni Corrupted Soul Core) y solo tenia el Empty
  Soul despues (el unico item registrado con NPCShop). Arreglo: comparar contra
  `NPCShopDatabase.GetShopName(Type, ShopName)`.
- Bug 2 (de comunicacion): la receta (2 Ancient Battery + 6 Energy Crystal + 10 Damaged
  Circuit, yunque) es alcanzable pre-HM -- baterias 1/20 y circuitos 1/2 de los enemigos de la
  Mazmorra, cristales 1/4 de las Cabezas de Meteorito -- pero los tooltips solo decian "rarer /
  rarest tech material", y Recipe Browser ensena tambien a los marcianos, asi que leia como
  hardmode. Tooltips reescritos con la fuente pre-HM y el propio Core dice que el Eternal lo
  vende (3 de oro) en cuanto llevas un Soul de clase. Solo se commitean esas tres lineas de
  en-US.hjson (las 5 DisplayName que anade tML siguen fuera).
- Tests: EternalNPCSourceSmokeTest exige la comparacion con GetShopName y prohibe la corta
  (roto volviendo a "Shop": caza). Suite 139/139.

## 2026-09-12 - Playtest: Prototype-01 "tiene mucho dano a comparacion de los demas"

- Reporte del dueno. Cierto: los numeros compartidos de PrototypeBoss son de Muro de Carne
  o mas: contacto 42 (64 en fase 3), tajo 22, plasma 20, bolts de la lanza 18, drones 24,
  onda 28 (ademas x1,2 en Expert, x1,5 en Master). Los jefes vanilla pre-HM pegan 15-40 de
  contacto (KS 40, EoC 15/23, Skeletron 32, Deerclops 30, WoF 50) y sus proyectiles 12-22.
  El 01 se pelea entre Skeletron y el Muro.
- Cambios:
  - Prototype01: BaseContactDamage 42 -> 34, Phase3ContactDamage 64 -> 48,
    ProjectileDamageScale 1 -> 0,75 (tajo 16, plasma 15, lanza 13, dron 18, onda 21). Vida y
    defensa sin tocar: que sea una pelea larga, no letal.
  - PrototypeBoss: la onda del CoreVent no pasaba por ProjectileDamageScale (28 fijo); ahora si
    (el 02, con 1,7, sube a 47: coherente con sus otros bolts de 31-41).
- Tests: BossPrototypeSourceSmokeTest ancla los tres overrides del 01 y que la onda vaya por la
  escala (roto dejandola fija: caza). Suite 139/139.
- No visto en juego. Junto con el cambio de velocidad de hoy, el 01 deberia sentirse como un
  Skeletron mecanico: legible y largo. Si ahora es blando, contacto 38 / 54.

## 2026-09-12 - Playtest: Prototype-01 "se mueve demasiado para ser pre-hardmode"

- Reporte del dueno. Tenia razon: la pelea compartida (PrototypeBoss) estaba afinada a
  numeros de hardmode y el 01 la heredaba sin tocar (SpeedScale 1): reposicion a 9/11/13
  px/tick, dash de espada a 21 (26 en fase 3) con 16 ticks de aviso, carga de lanza a 27 (33).
  Un jugador con Hermes corre a ~6,75 px/tick; el Eye of Cthulhu embiste a ~9-10, Duke
  Fishron a ~16-20.
- Cambios:
  - PrototypeBoss: la fase 1 es la fase de aprender la pelea: aviso del dash 22 ticks (16 en
    fase 2, 10 en fase 3), dash 18 (21, 26), lanza 22 (27, 33). Fases 2 y 3 iguales que antes.
  - Prototype01: `SpeedScale => 0.75f`. Con la escala: hover 6,8 / 8,3 / 9,8, dash 13,5 / 15,8 /
    19,5, lanza 16,5 / 20 / 25 por fase. Vida (6000), defensa (20) y danos sin tocar.
  - Prototype02 conserva su 1,15 (es la version de hardmode); su fase 1 baja de 24 a 20,7 de
    dash y de 31 a 25 de lanza por el cambio compartido; fases 2 y 3 igual.
- Tests: BossPrototypeSourceSmokeTest ancla el 0,75 del 01, los valores de fase 1 en la base y
  que el 02 no baje de 1 (roto poniendo el 01 a 1: caza). Suite 139/139.
- No visto en juego: si sigue rapido, 0,65; si ahora es un saco, 0,85.

## 2026-09-12 - Playtest: el aura de rareza pintaba entero a un jefe (Deerclops Legendario naranja)

- Reporte del dueno (captura): un Deerclops Legendary Lv.12 aparecia entero naranja-rojo con
  una capa de color alrededor, "eso es un error no?". No era un fallo de logica: eran dos
  efectos de rareza tuneados para enemigos de 30-40 px aplicados a un sprite de jefe.
  1. La LUZ del aura: `Lighting.AddLight` con el color de la rareza a intensidad
     (0,4 + 0,7 x 1,15) x pulso ~ 1,2 -- mas brillante que una antorcha y naranja puro -- tenia
     al jefe (y los arboles) iluminados en naranja de la cornamenta a las pezunas.
  2. Los ECOS del aura: 10 copias del sprite a 7-9 px con ~35 % de alfa cada una; en un
     enemigo pequeno hacen un halo fino, en un jefe se apilan en una capa solida.
- Cambios (EterniaGlobalNPC):
  - DrawEffects: para `npc.boss`, lightScale tope 0,6 y color mezclado al 50 % con blanco: sigue
    marcando la rareza en el suelo alrededor, pero no tine al jefe.
  - PreDraw: `bulk` = lado mayor del frame x escala / 48 (1..5) y los ecos (anillo interior y
    exterior) se atenuan por 1/sqrt(bulk): en el Deerclops (~3,75) el alfa por copia baja a
    la mitad y el aura queda como un borde, no como una capa. Los enemigos normales no cambian.
- Tests: RarityVisualsSourceSmokeTest ancla el tope de luz + mezcla a blanco y el fade por
  bulk en los dos anillos (roto quitando el fade del anillo exterior: caza). Suite 139/139.
- No visto en juego: si sigue demasiado fuerte en jefes, siguiente palanca: tope de luz 0,4.

## 2026-09-12 - Playtest: Power a 0,25 %/punto y visible en el tooltip del arma

- Reporte del dueno (nivel 15, 42 Power, Serrated Iron Blade a 15 en el tooltip): "no veo que
  mis puntos en Power me den mas dano en el arma; la sensacion es que el extra viene del arbol".
- Diagnostico: Power SI se aplica (`GetDamage(Generic) += Power * rate`, entra en el tooltip
  igual que el melee). El 15 se compone de +4 % Guerrero base, +4 % por 1 milestone, +4,5 %
  afinidad de Sangrado 25, +5 % Sword Mastery, +8 % Hemorrhage y +6,3 % de Power: 11 x 1,318 =
  14,5 -> 15; sin Power 11 x 1,255 = 13,8 -> 14. Sus 42 puntos valen UN punto de tooltip; el
  arbol vale tres. El 16-07 el mismo dueno pidio bajarlo de 0,3 % a 0,15 % (38 pts = +11,4 %
  le parecio mucho); ahora choca con el otro lado.
- Cambios (opciones 2 + 3 elegidas por el dueno):
  - EterniaStatsPlayer: `PowerDamagePerPoint = 0.0025f` (0,25 %/pt; 42 pts = +10,5 %, el
    Serrated marca 16; ~150 pts a nivel 50 = +37 %). Una sola constante; el panel (fila y
    CurrentEffect) dice 0,25.
  - PowerTooltipGlobalItem (nuevo): en todo item con dano (no accesorios), justo bajo la
    linea de dano, "+10.5% damage from Power (42 pts)" en naranja; nada si Power = 0. Asi el
    stat se ve aunque el redondeo del numero de dano se lo coma.
- Tests: StatsPanelClaritySourceSmokeTest ancla la constante, las dos cadenas del panel y el
  GlobalItem (linea EterniaPower desde la constante, sin linea a Power 0). Roto de dos formas
  (panel a 0,15; linea a Power 0): caza.
- Verificacion: compila 0 errores; suite 139/139.

## 2026-09-12 - Playtest: el King Slime caia en ~11 s; tajo al 70 % pre-HM y rafaga de la Serrated al 100/35/35

- Objetivo: el dueno, nivel 6, Serrated Iron Blade + Soulstone + Hermes/Cloud/Shackle (la
  build de la guia), contra un King Slime COMUN: "siento que le baje demasiado rapido".
- Cuentas (Warrior Soul +17 % melee +3 % todo, Power 12 = +1,8 %, Sword Mastery, Blood Flow
  +3 pen, Execution +15 % vs sangrando, 112 % velocidad; King Slime 2000 HP, def 10):
  - golpe de espada: 11 x 1,37 = 15 -> -3,5 de defensa = 11,5; 3,95 golpes/s = 45 DPS.
  - tajo: la rafaga Ripping eran TRES tajos a dano completo, y un jefe es tan grande que se
    come los tres: 3 x 11,5 = 34,6 por golpe = 137 DPS. Mas 6/s de sangrado. Total ~188 DPS
    -> 2000 HP en ~11 s. Un Iron Broadsword vanilla hace ~15 DPS (mas de 2 min).
- Cambios (EterniaGlobalItem):
  - PreHardmodeBeamDamageFactor = 0,7 (BeamDamageFactor sigue en 1,0): el tajo hace el 70 %
    del dano antes del Muro y el 100 % en hardmode (Main.hardMode). Un Guerrero base no tiene
    Rastro que alimentar; el tajo no tiene que cargar con el todavia.
  - Rafaga Ripping: el primer tajo entero, los dos de detras al 35 % (Math.Max(1, ...)). Contra
    un enemigo pequeno (solo le da uno) no cambia; contra un jefe pasa de 300 % a 170 %.
- Resultado estimado en la misma pelea: 45 (espada) + ~36 (tajo: 7 + 1 + 1 por golpe, la
  defensa hunde los dos flecos) + 6 = ~87 DPS -> ~23 s. El doble que antes. Siguientes
  palancas si sigue rapido: 0,5 pre-HM, o Serrated a 10.
- Tests: SwordBeamSourceSmokeTest fija el 0,7 conmutado por hardMode y el 100/35/35 de la
  rafaga; roto de las dos formas: caza. Suite 139/139.
- Docs: guia Â§9 y ficha de la Serrated en swordsman-weapons.md; guia publicada actualizada.

## 2026-09-12 - Playtest: Ejecucion Carmesi, cooldown 1,5 s -> 1 s

- Objetivo: peticion del dueno ("bajale el cooldown de ejecucion carmesi a 1 seg").
- Cambio: SwordsmanSkillPlayer `TechniqueCooldown` 90 -> 60 ticks. El limitador real es el
  coste de 50 de Rastro; el temporizador solo evita que una doble pulsacion coma dos cargas.
- Tests: CrimsonTrailSourceSmokeTest fija 60 (roto volviendo a 90: caza).
- Docs: docs/swordsman-guide.md Â§5 y la guia publicada (artefacto) actualizadas.
- Verificacion: compila 0 errores.

## 2026-09-12 - Prototype-01 y 02: idle de 4 frames

- Objetivo: "haz lo que puedas mejorar". Los jefes tenian un solo frame; recien puestos a 2x2
  era el momento de que respiraran.
- Arte: tools/gen_bosses.ps1 dibuja ahora 4 frames por cuerpo (hoja 160x640). El conjunto
  flota +-1 px de arte (desplazamiento de fila al apilar, para no tocar cada coordenada); las
  lamparas del zocalo van rotando; en 01 la luz del visor barre de lado a lado y los cables
  arrancados se balancean y chispean alternando; en 02 las ranuras de ventilacion y las toberas
  pulsan, las lamparas de las antenas alternan y los rayos del zocalo giran 15 grados por frame.
  Iconos de barra y nucleo sin cambios.
- Codigo: PrototypeBoss `Frames = 4`, `Main.npcFrameCount[Type] = Frames`, `FindFrame` cicla
  NPC.frame.Y cada 8 ticks (5 en fase 3), y PreDraw dibuja `NPC.frame.Y` en vez de siempre el
  frame 0.
- Tests: BossSpriteSourceSmokeTest exige hoja de 4 frames de 160x160, frames distintos entre si
  (al menos 3 firmas), la declaracion, el FindFrame y el PreDraw con NPC.frame.Y (roto: caza);
  las comprobaciones previas (oscuro, nucleo caliente, siluetas distintas, 2x2) siguen.
- Verificacion: compila 0 errores; suite 139/139. No visto en juego.

## 2026-09-12 - Migracion de saves (roadmap P1): version, una sola lista de promociones, saneado al cargar

- Objetivo: "haz lo que puedas mejorar". El P1 abierto mas antiguo: SubclassPlayer y
  PromotionRewardPlayer guardan NOMBRES crudos de promocion; renombrar o fusionar una
  promocion dejaba un save con un estado imposible. Caso real ya presente: "Infinity Mage"
  (la ruta Infinity ahora lleva al Necromancer) sigue en el roster de recompensas, el UI e
  InfinityMagePlayer, pero IsPromotionForSoul no la reconoce: un bloqueo guardado con ese
  nombre caia en silencio al calculo por afinidad.
- Cambios:
  - ClassPromotionRules: `WarriorPromotions/MagePromotions/RangerPromotions/SummonerPromotions`
    (unica enumeracion de nombres), `PromotionsFor`, `IsPromotionForSoul` lee de ahi,
    `LegacyPromotions` { "Infinity Mage" -> "Necromancer" }, `SanitizeLockedPromotion(soul,
    saved)`: legado -> sucesor; lo que no es promocion de ese Soul -> None.
  - SubclassPlayer: `SaveVersion = 1` escrito; al cargar, version ausente = 0; cada bloqueo
    pasa por SanitizeLockedPromotion y se loguea `[save] <jugador>: <clave> 'x' (save vN) -> 'y'`.
  - PromotionRewardPlayer: `SaveVersion = 1`; al cargar filtra nombres sin recompensa en el
    roster, deduplica, y NO mapea nombres legados al sucesor (quien recibio el Infinity Tome
    nunca recibio la recompensa del Necromancer; debe poder ganarla).
- Tests: SaveMigrationSourceSmokeTest (nuevo): arrays como fuente unica y sin cadenas de
  `==` inline, todo nombre bloqueable tiene recompensa, mapa legado presente, saneado y log
  en SubclassPlayer, filtro/dedupe/no-mapeo en PromotionRewardPlayer. Roto de tres formas
  (sin sanear, promocion sin recompensa, sin mapa legado): caza.
- Verificacion: compila 0 errores; suite 139/139. docs/roadmap-known-issues.md: P1 resuelto.

## 2026-09-12 - Icono propio del mod y .tmod sin docs ni tests

- Objetivo: "haz lo que puedas mejorar". Dos cosas visibles y cortas.
- icon.png (80x80) e icon_small.png (30x30) eran el logo "MOD" de tModLoader y su "M": lo
  primero que ve quien instala el mod. tools/gen_icon.ps1 (nuevo): el Empty Soul, una gema
  facetada con las cuatro caras en los colores de clase (Warrior rojo, Mage azul, Ranger
  verde, Summoner ambar) alrededor de un nucleo blanco, sobre fondo oscuro con halo y
  chispas; 40x40 y 15x15 de arte escritos a 2x2 para que parezca arte del mod.
- build.txt: `buildIgnore = tools\*, docs\*, tests\*, *.md`. docs\ (650 KB) y tests\ (830 KB) se
  empaquetaban dentro del .tmod (1,06 MB) sin servir de nada en juego.
- Tests: ModMetadataSourceSmokeTest exige que buildIgnore excluya tools, docs y tests, y que
  los dos iconos existan, midan 80/30 y NO sean el placeholder (por MD5). Roto de las dos
  formas (icono placeholder, buildIgnore sin docs): caza.
- Pendiente: el .tmod nuevo lo genera el dueno con Build + Reload; el tamano deberia bajar.

## 2026-09-12 - Los 260 iconos de item restantes a 2x2, y una regla global de escala de pixel

- Objetivo: ultimo bloque de "dale con todo": todo lo que seguia a 1x (263 iconos de item),
  mas los 11 items que aun tomaban prestado un icono (9 armas de promocion, y las bases
  TechMaterial/DroneComponent que tapaban 11 materiales; ver el commit anterior).
- Arte: tools/gen_items.ps1 (nuevo, sobre sprite-kit), las dos reglas de docs/item-sprites.md
  a resolucion de arte y a tamanos vanilla (medidos en Item_*.xnb: arco de madera 16x32,
  pocion 20x26, lingote 30x24, misil magico 26x26, pico 32x32):
  - FORMA por clase base y nombre: arco (limbos en D con cuerda, recurvo/mira/hueso por
    nombre), ballesta, pistola/subfusil/escopeta/rifle/minigun/canon/railgun/arma de energia,
    latigo enrollado, tomo con emblema (calavera/pentagono/llama/cruz por nombre), totem,
    estandarte/linterna/nucleo, kit de dron plegado, baston/cetro/varita/vara/orbe,
    guantelete, escudo (redondo de madera o de calentar), maza, cuchilla, yoyo, 20 formas de
    accesorio por sustantivo (colgante, anillo, banda, lente, placa, aparato, totem, corona,
    caliz, corazon, prisma, frasco, colmillo, medalla, collar, estandarte, vendas, nucleo),
    frasco redondo/botella/vial/asado para las pociones, 10 formas de material, gema de alma
    facetada (con flecha para Ascension, martillo para Reforge, X para Empty), fuego fatuo por
    enemigo, nucleo de alma en anillo para los dos objetos de jefe.
  - PALETA por el material que nombra (tabla de ~120 palabras: Nullsteel, Mythril, Molten,
    Frost, Nightfall, Cursed, Crimson, Jungle, Plasma, Tesla, Photon, Singularity, Alpha,
    Wolf...) con una segunda tabla de SUSTANTIVOS consultada solo si ninguna palabra de
    material coincide (un VoidGrimoire es vacio, no "grimorio"), y un fallback por clase.
    Liquidos de pocion = los mismos colores que sus iconos de buff; almas = colores de clase.
  - Dos iconos nunca son la misma imagen: firma de pixeles tras renderizar; si repite, gira
    el acento y vuelve a dibujar (ItemSpriteSourceSmokeTest sigue vigilando duplicados).
- Regla global: tests/PixelScaleSourceSmokeTest.ps1 (nuevo): TODO PNG bajo Content es 2x2
  puro (572 archivos, via LockBits, 7 s). Roto con un pixel 1x: caza. Con esto, el arte del
  mod esta entero a la escala del juego.
- Verificacion: compila 0 errores; suite 138/138. Vista previa: %TEMP%\eternia_items_preview.png.
- Pendientes/riesgos: no visto en juego. Con 260 iconos generados habra varios que a ojo
  pidan una segunda pasada (los mas finos: totems, bastones, colgantes). Los generadores
  anteriores a 1x no existian en el repo; ahora todo el arte se regenera desde tools/.

## 2026-09-12 - Los seis minerales a 2x2: bloques, menas y lingotes

- Objetivo: quinto bloque de "dale con todo". Los tiles de mineral y sus menas/lingotes seguian
  a 1x y su generador no estaba en el repo.
- Arte: tools/gen_ores.ps1 (nuevo), las mismas reglas de docs/ore-design.md a resolucion de
  arte: roca gris compartida por los seis (solo el metal los distingue), paleta = la del set de
  armadura del mismo nombre. Bloque: hoja completa 288x270 (16x15 celdas de 18, frames 16x16),
  cada frame un bloque entero de 8x8 de arte: piedra con moteado, UNA fila de borde a bajo
  contraste, tres manchas de metal (luz arriba-izquierda, sombra abajo-derecha, una con el
  destello del Espeleologo) colocadas por un hash determinista del indice del frame. Mena:
  tres trozos con media luna de roca debajo y una veta de acento, 12x12 de arte -> 24x24 (antes
  20x20; a 10x10 tocaba el borde). Lingote: en tres cuartos, 15x12 -> 30x24, el tamano de los
  lingotes vanilla (Item_20 medido 30x24).
- Los metales oscuros (Revenite, Nullsteel) no llegaban a luminancia 100 en su tono medio y el
  test de "el metal se ve" fallaba: tono iluminado mas fuerte (0,5 hacia blanco), veta de acento
  aclarada y un pixel de brillo por trozo.
- Tests: OreSpriteSourceSmokeTest exige pureza 2x2 en menas, lingotes y en cada frame de las
  hojas (y que ningun frame tenga huecos); roto con un pixel 1x en un frame: caza.
- Verificacion: suite 137/137.

## 2026-09-12 - Prototype-01 y 02 a 2x2 (cuerpos, iconos de barra, nucleo)

- Objetivo: cuarto bloque de "dale con todo". Los jefes eran el ultimo arte grande a 1x
  (160x160 con 160 px de arte por lado): un render de alta resolucion pegado sobre un juego de
  baja. Sus generadores no estaban en el repo.
- Arte: tools/gen_bosses.ps1 (nuevo, sobre sprite-kit), mismos disenos redibujados a 80x80 de
  arte -> 160x160. Prototype-01: torso-losa asimetrico remachado, cabeza cuadrada con un visor
  cian, un brazo entero con garra y el otro ARRANCADO por el codo con cables colgando, patas
  de piston con pies desparejos, zocalo redondo en el pecho (DrawCore quema el Soul en
  centro + (0,-6)). Prototype-02: simetrico, cabeza fina con dos antenas y visor morado, dos
  chimeneas de ventilacion con ranuras encendidas, una vaina de dron por flanco, brazos de
  pinza, patas articuladas sobre toberas, zocalo hexagonal con rayos. Iconos de barra = solo
  las cabezas (18x18 de arte -> 36x36). PrototypeCore: bola blanca con alfa en anillos, cada
  anillo en bloques 2x2 (DrawCore la escala y tine).
- Conservado del test viejo: masa OSCURA (luminancia media < 90) con luces calientes (pico
  > 180), siluetas distintas, sin tocar el borde del lienzo, >= 80x100 de caja.
- Tests: BossSpriteSourceSmokeTest exige pureza 2x2 en los 5 archivos (roto con un pixel 1x:
  caza); todo lo anterior sigue pasando.
- Verificacion: suite 137/137.

## 2026-09-12 - Los 22 tajos de las katanas, a 2x2

- Objetivo: tercer bloque de "dale con todo". Los tajos eran el ultimo arte de proyectil a 1x.
- Cambio: tools/gen_slashes.ps1 muestrea cada forma a resolucion de arte (la mitad del lienzo)
  y escribe cada pixel de arte como bloque 2x2. Las especificaciones de forma siguen en
  coordenadas de hoja, asi que los archivos conservan su tamano y CrimsonSlash no cambia
  (reach/scale intactos). Umbrales de nucleo divididos entre 2; estrias en coordenadas de hoja.
- Tres formas eran demasiado finas para tener cuerpo a resolucion de arte (cuatro tonos, solo
  borde) y se engordaron: Quick (lente 3,6 -> 5,2), Homing (dos venas en vez de cuatro, lente
  8 -> 8,5, Core 6 -> 4), Phantom (arco 3,0 -> 3,8).
- Tests: SwordSlashSpriteSourceSmokeTest exige ahora pureza 2x2 en los 22 (roto con un pixel
  1x: caza); el resto de sus comprobaciones (5+ tonos, punta caliente, orientacion, distintos,
  matiz = SlashColor del arma) siguen pasando con el arte nuevo.
- Verificacion: suite 137/137.

## 2026-09-12 - Sprites para 22 proyectiles: los cinco bolts base eran el logo "MOD" de tModLoader

- Objetivo: segundo bloque de "dale con todo" (sprites que faltan).
- Hallazgo: LightningBolt/FireBolt/IceBolt/CursedBolt/FighterPunch "tenian" PNG, pero era la
  imagen placeholder de tModLoader: un logo "MOD" de 80x80 y tres "M" de 16x16. La varita de
  aprendiz disparaba literalmente el logo, y 14 proyectiles mas lo tomaban prestado con un
  override de Texture confiando en el tinte de GetAlpha: los 7 del Ranger (EnergyBolt/Chain/
  Homing/Plasma, ConstellationArrow, StarShard, SpectralDragon), 3 del jefe (PrototypeDrone,
  PrototypePlasmaBolt, PrototypeShockwave -> el EmptySoul), CurseBolt, CurseOrb,
  ElementalArsenalBolt y el yoyo de practica. BoneSpike, ThornSeed y EmberPatch tomaban el tajo
  Clean y no dibujaban nada (PreDraw => false).
- Arte: tools/gen_bolts.ps1 (nuevo, sobre sprite-kit), 22 sprites a 2x2, 8-44 px. Convencion:
  un DARDO apunta ARRIBA en la hoja y su AI lo gira con velocity.ToRotation() + PiOver2; los
  orbes y lo que gira son simetricos; lo que GetAlpha tine se dibuja casi blanco para que el
  tinte de el color; el resto a todo color. Bola de fuego, esquirla de hielo, rayo en zigzag,
  llama maldita, puno de ki, dardos de energia (con horquillas / aletas / orbe de plasma),
  flecha-estrella, estrella de 5 puntas, cabeza de dragon espectral, dron-orbe y dardo del
  jefe, anillo minimo para la onda (no se dibuja: su PreDraw pinta el anillo con MagicPixel),
  orbe maldito con puas y vacio central, bola elemental neutra, disco de yoyo de madera, pua
  de hueso, semilla con espinas, placa de escoria incandescente.
- Codigo: fuera los 17 overrides de Texture; los 4 bolts de aprendiz ahora giran con el vuelo
  (nunca rotaban: el logo iba de lado); BoneSpike/ThornSeed/EmberPatch dibujan su sprite (fuera
  el PreDraw => false; el polvo se queda encima).
- Tests: ProjectileSpriteSourceSmokeTest (nuevo): los 22 con PNG propio, 2x2, 4-48 px, ninguno
  de 80x80 (el tamano del logo), sin override, los dardos giran, los plantados dibujan. Roto de
  dos formas (dardo sin rotacion, logo 80x80): caza. ResourceTexturePaths: en Projectiles/
  Ranger, Bosses y Promotion tampoco se puede tomar prestada otra textura (los tajos del jefe
  siguen en Warrior/Slashes con su propio nombre); roto con StarShard: caza.
  SwordBespokeProjectile: BoneSpike ya no suprime PreDraw; TitanShockwave sigue siendo polvo.
- Verificacion: compila 0 errores; suite 137/137.

## 2026-09-11 - Iconos de buff (20) y 11 items cuyo arte real estaba tapado por un placeholder

- Objetivo: "que mas le falta sprite?" -> "dale con todo". Primer bloque: lo que se ve en
  pantalla todo el rato (la barra de buffs) y los bugs baratos.
- Bug: 11 items TENIAN su PNG al lado pero un `Texture =>` a un Soul de clase lo tapaba:
  las 4 almas de enemigo (la base abstracta EnemySoul forzaba EmptySoul), Awakened/Corrupted
  Soul Core, Prototype Core, Refined Prototype Core, Soul Alloy, Soul Ascension, Soul Reforge.
  Fuera los overrides; el arte que ya existia por fin se ve.
- Buffs: 18 de 22 no tenian icono (14 pociones -> EmptySoul, 3 de minion -> SummonerSoul,
  SoulViolation -> SoulLess) y el test nuevo descubrio que los 2 "propios" (Bleed y SoulLess)
  eran la MISMA imagen. tools/gen_buffs.ps1 (nuevo, sobre sprite-kit): 32x32 a 2x2 (formato
  vanilla, Buff_1..25 decodificados). Pocion = frasco con su liquido y un glifo blanco de lo
  que hace (espada, chispa, flecha, garra, chevron, doble chevron, escudo, copo, rayo, ojo,
  puno, colmillo, engranaje); Eternal Feast = asado con humo; Beast = garra; Legion = tres
  fuegos fatuos; Drone = cuadricoptero; SoulViolation = gema partida con brasas; Bleed = gota
  sobre un corte; SoulLess = gema apagada con una X. Fuera los 6 overrides de Texture en Buffs.
- Tests: BuffIconSourceSmokeTest (nuevo): todo buff concreto con PNG propio, sin override, los
  20 generados 32x32 y 2x2 puros, y ninguna pareja de buffs con la misma imagen (roto con un
  duplicado: lo caza). ResourceTexturePathsSourceSmokeTest: prohibe overrides en Buffs y en los
  11 items destapados (roto: caza). DefaultAssetCoverage: EterniaPotionBuff y MechanicTonicBuff
  son bases con asset (roto quitando un PNG: caza).
- Verificacion: compila 0 errores; suite 136/136.

## 2026-09-11 - Sprites para todas las invocaciones: 23 minions, 13 latigos, 3 iconos, el bolt del dron

- Objetivo: el dueno pregunto si las invocaciones ya tenian sprites. No: los 18 minions del
  Summoner dibujaban el icono del Summoner Soul, los 5 no-muertos compartian un esqueleto,
  los latigos eran una linea de MagicPixel, BeastWhip/FusionWhip/TechWhip llevaban el icono
  del Soul y DroneLaser el rayo. "Dale con todo".
- Arte (tools/, todo a 2x2, ver docs/decision-log.md del mismo dia):
  - tools/sprite-kit.ps1 (nuevo): kit compartido. Rejilla de claves de paleta a resolucion de
    arte; Ellipse/Poly/Seg/Box; Finish = rim de 1 px donde una forma toca el vacio, tono
    iluminado si el vecino de arriba/izquierda es rim, sombreado si el de abajo/derecha,
    claves sin rim para brillos; 2x2; Stack de frames; Montage de vista previa.
  - tools/gen_summons.ps1 (nuevo): 23 hojas de 4 frames, mirando a la derecha. Manada
    (Wolf 44x32, Boar 48x34, Bear 52x46, Sabertooth 50x34, Raptor 48x38, Wyvern 56x44):
    cuadrupedo generico con ciclo de carrera (patas lejanas oscuras detras, cuerpo, patas
    cercanas, cabeza, orejas, cola con vaiven), raptor bipedo con rodilla, wyvern con alas
    de 4 posiciones. Legion (Wisp 22x24, SpiritSoldier 30x38, ArcaneConstruct 34x34,
    FusionGolem 40x40, ArcSentinel 30x30, SingularityWraith 38x38): flotan; cola espectral,
    runa, nucleo y arcos pulsan por frame. Flota (Scout 30x24, Repeater 32x28, Tesla 30x30,
    Rail 38x24, Plasma 34x30, Omega 40x36): rotor borroso de anchura cambiante, luces que
    parpadean, fogonazo en los canones un frame si y otro no. No-muertos (Skeleton 32x46,
    Zombie 34x48, DemonEye 36x28, EyeSpirit 40x40, GuardianSlime 44x36): piernas que
    arrastran, brazos que oscilan, nervio optico que se mueve, pupila que late, slime que se
    aplasta. Mas DroneLaser 10x24 (dardo apuntando arriba, casi blanco: GetAlpha lo tine).
  - tools/gen_whips.ps1 (nuevo): 13 hojas 22x140 (5 frames de 22x28: mango, latigo grueso/
    medio/fino, punta; el latigo corre hacia abajo, disposicion medida en Projectile_847/848/
    912-914 decodificados) con mango (madera/cuero/hueso/metal/runa/tech/calavera), latigo
    (cuerda/trenza/liana/tendon/cadena/piel/placas/energia/cable) y punta (nudo/chasqueador/
    espina/colmillo/pincho/garra/diente/mandibula/cristal/hoja/nodo/emisor) por latigo. Tres
    iconos 40x40 (latigo enrollado, mango abajo-izquierda) para los latigos de promocion.
- Codigo:
  - BeastMinion / LegionMinion / DroneMinion / BaseNecroMinion: fuera el override de Texture;
    `public const int Frames = 4`, `Main.projFrames[Type] = Frames` en SetStaticDefaults y
    avance de Projectile.frame en AI (manada 4 u 8 ticks segun velocidad, legion 7, flota 5,
    no-muertos 8). BaseNecroMinion ademas fija spriteDirection por velocidad.
  - DroneMinion: adios `rotation += 0.08f` (el dron giraba entero); ahora `rotation =
    velocity.X * 0.03f` y spriteDirection hacia el objetivo mientras dispara.
  - Los 5 no-muertos: fuera el Texture al esqueleto y el `projFrames = 1`.
  - BaseEterniaWhipProjectile: PreDraw dibuja la hoja frame a frame a lo largo de los puntos
    de control (mango en el punto 0, punta en el ultimo, tramos por tercios), origen (11,8),
    rotacion `diff.ToRotation() - PiOver2`, luz por tile; debajo, DrawCord: el cordon fino de
    color del latigo (3 -> 1,5 px) para tapar huecos al estirar.
  - BeastWhip/FusionWhip/TechWhip: TexturePath a su propio icono. DroneLaser: fuera el
    override al rayo. Borrado BaseNecroMinion.png (placeholder de una clase abstracta).
- Tests:
  - tests/SummonSpriteSourceSmokeTest.ps1 (nuevo): cada minion con hoja propia, sin override
    de Texture ni projFrames = 1, 4 frames de 20-64 px de lado, 100 % 2x2, ningun frame
    vacio y al menos dos frames distintos (anima); las 4 bases declaran Frames = 4, avanzan
    frame y fijan spriteDirection; DroneMinion no gira y mira al objetivo; 13 hojas de latigo
    22x140 con 5 frames no vacios; PreDraw usa Frame(1, SheetFrames), origen (11,8), tip en
    frameHeight*4; iconos 40x40 y TexturePath propio; DroneLaser sin el rayo. Roto a
    proposito de 7 formas (hoja borrada, hoja estatica, pixel 1x, dron girando, PreDraw sin
    hoja, TexturePath al Soul, projFrames = 1): las 7 fallan con su mensaje.
  - ResourceTexturePathsSourceSmokeTest: ya no exige que el latigo base apunte al Soul; ahora
    prohibe cualquier override de Texture en Projectiles/Summoner y Necromancer.
  - DefaultAssetCoverageSourceSmokeTest: BeastMinion, LegionMinion, DroneMinion y
    BaseEterniaWhipProjectile son bases con asset; el latigo base deja de ser excepcion.
- Verificacion: compila 0 errores; suite 135/135. Vistas previas en %TEMP%\eternia_summons_preview.png
  y %TEMP%\eternia_whips_preview.png.
- Pendientes/riesgos: no visto en juego todavia (el dueno debe rebuild + reload). Posibles
  ajustes: DrawOffsetY si alguna hoja queda alta/baja respecto a la hitbox, ritmo de frames,
  y el tamano relativo de los iconos de latigo (2x2) frente a los iconos viejos a 1x.

## 2026-09-11 - Playtest: los tajos de las tres katanas iniciales, mucho mas lentos

- Objetivo: peticion del dueno: "a la Training Blade, la Serrated Iron Blade y la Silverlight
  Rapier bajales considerablemente la velocidad de los misiles".
- Antes: EterniaGlobalItem.SetDefaults ponia `item.shootSpeed = 15f` a TODA IBleedWeapon (subido
  de 11 en un playtest contra los Gemelos). La Rapier ademas lleva `Lance`, que multiplica x1,7 al
  nacer (CrimsonSlash.ConfigureForStyle): 25,5 px/tick, lo mas rapido del early game.
- Cambios:
  - IBleedWeapon: nueva propiedad `float SlashSpeed => 15f` (por defecto lo mismo que habia).
  - EterniaGlobalItem.SetDefaults: `item.shootSpeed = bleed.SlashSpeed` en vez del literal;
    ModifyShootStats ya usaba item.shootSpeed, asi que fluye solo.
  - TrainingBlade 7, SerratedIronBlade 8 (la rafaga de tres sale a 8 / 6,1 / 4,2),
    SilverlightRapier 7 (x1,7 de Lance = 11,9). Aprox. la mitad de lo que iban.
  - Las otras 17 espadas no cambian (siguen en el 15 por defecto).
- Efecto colateral aceptado: timeLeft no cambia, asi que el alcance baja con la velocidad
  (Training 30 ticks: ~14 tiles; Serrated 24: ~12 / 9 / 6; Rapier 26: ~19). Para espadas
  pre-jefe es un alcance razonable; si el dueno lo quiere mas largo, sube timeLeft por estilo.
- Tests: SwordBeamSourceSmokeTest exige el default 15 en la interfaz, que EterniaGlobalItem lea
  bleed.SlashSpeed (y no un literal) y que las tres iniciales declaren <= 8. Roto a proposito de
  las tres formas (9f, sin override, literal 15f): las tres fallan con el mensaje esperado.
- Docs: docs/swordsman-weapons.md, linea "Tajo" en las tres fichas.
- Verificacion: compila 0 errores; suite 134/134.

## 2026-09-11 - Playtest: -2 de dano a Training Blade y Serrated Iron Blade

- Objetivo: peticion del dueno tras jugar: las dos primeras katanas pegaban de mas.
- Cambios: TrainingBlade 11 -> 8 (primero 9, el dueno lo bajo otro punto), SerratedIronBlade 13 -> 11 (Content/Items/Weapons/Warrior).
  Guia y doc de armas actualizadas con los numeros nuevos.
- Contexto: encaja con el analisis del mismo dia (docs/change-log.md, "esta balanceado?"):
  las katanas tempranas iban a 2-2,5x su equivalente vanilla mas el tajo a dano completo.
  Con 8/11 quedan cerca de 10/25 (Iron Broadsword vanilla) x velocidad; el tajo sigue al 100 %.
- Verificacion: suite 134/134, compila 0 errores.

## 2026-09-11 - Las espadas a tamano Terraria, y el arma en la espalda que no salia

- Objetivo: captura del dueno: la katana del mod era un pelo al lado de una espada vanilla,
  tambien en la mano; y "lo de la espalda no sale".
- LAS ESPADAS:
  - Causa: lienzos de 46-69 px (mas grandes que los de vanilla) con la hoja dibujada a 1x y
    3,5 px de ancho. El lienzo era grande; la hoja, un tercio de gruesa.
  - Medido en 20 espadas vanilla decodificadas (Item_*.xnb): 32-80 px de lado, hojas de 6-10
    px de textura con una linea de filo clara, 9-27 tonos, 100 % bloques 2x2. La Katana
    vanilla (Item 2330) ocupa el 47 % de su lienzo.
  - tools/gen_swords.ps1 (nuevo): 22/27/32 px de arte por talla (44/54/64 de textura), hoja de
    3-6 px de arte segun perfil (katana, chokuto, aguja, wakizashi, ancha, pesada, nodachi,
    odachi), filo, lomo en sombra, hamon en las curvas, empunadura vendada, tsuba, y la senal
    de cada hoja (dientes, espinas, acanaladura, grieta, punta rota, remaches, punta de
    energia, gancho). Las 19 katanas + Bloodletter + los dos Soulforged, a 2x.
- LA ESPALDA:
  - Causa: la capa era hija de BackAcc (AfterParent), y una capa hija HEREDA la visibilidad
    del padre; BackAcc esta oculta cuando no llevas accesorio de espalda. Sin capa ni alas,
    nunca se dibujaba. Mi test fijaba justo ese bug.
  - Arreglo: Between(BackAcc, HeadBack): misma posicion de dibujo, visibilidad propia. El test
    ahora exige Between y prohibe AfterParent/BeforeParent en esa capa.
- Verificacion: suite 134/134, compila 0 errores. tests/SwordSpriteSourceSmokeTest.ps1 exige
  40-70 px, pureza 2x2 y >= 8 px de hoja por linea de barrido (las viejas daban 2-4);
  verificado poniendo la espada vieja en su sitio.
- Pendientes/riesgos:
  - El resto de items (accesorios, otras armas, Souls, minerales) sigue a 1x.
  - La espalda sigue sin verse en el juego por mi; esta vez la causa era de visibilidad, no
    de posicion, asi que el offset aun puede necesitar ajuste.

## 2026-09-11 - Los tajos pesados morian contra el suelo (Sanguine Cleaver, Titan's Gutcleaver)

- Objetivo: el dueno vio que el proyectil de esas dos espadas "no sale porque se choca con
  el piso".
- Causa: los estilos Wide y Quake (y Growing al crecer) agrandaban el proyectil con
  Projectile.Resize, que agranda TAMBIEN la caja con la que el juego choca contra bloques:
  117 px la del Sanguine, 168 px la del Titan, centradas en el jugador. La mitad de abajo
  quedaba dentro del suelo y, con tileCollide activo, el tajo moria en su primera
  comprobacion de bloques. El sprite nuevo de ayer no tuvo nada que ver: el calculo ya era
  ese.
- Arreglo: Content/Projectiles/Warrior/CrimsonSlash.cs guarda el alcance en `reach` y lo
  aplica solo en ModifyDamageHitbox (la caja que golpea enemigos); la caja de colision con
  bloques se queda en 30x30. Growing y Quake crecen igual que antes, pero en el golpe.
- Verificacion: suite 134/134, compila 0 errores. tests/SwordSlashStyleSourceSmokeTest.ps1
  prohibe Projectile.Resize en CrimsonSlash, exige ModifyDamageHitbox y que Wide/Quake/Growing
  fijen su alcance; los dos asertos verificados rompiendolos.
- Pendientes/riesgos: no visto en el juego; si el Titan sigue sin salir, lo siguiente a
  mirar es la posicion de spawn (ModifyShootStats en EterniaGlobalItem).

## 2026-09-11 - El Eternal a 2x2 mirando a la izquierda, y el arma en la espalda

- Objetivo: el dueno pidio seguir con el Eternal a la escala real y que el mod traiga de serie
  "lo que tienes en la mano te sale en la espalda".
- Archivos principales:
  - tools/gen_eternal.ps1 (nuevo), Content/NPCs/EternalNPC.png (40x1400, 25 fotogramas a 2x),
    Content/NPCs/EternalNPC_Head.png (28x28)
  - Content/NPCs/EternalNPC.cs (ExtraFramesCount 9 y AttackFrameCount 4 literales; hooks del
    lanzamiento: TownNPCAttackProj/Speed/Strength/Cooldown)
  - Content/Players/HeldItemOnBackLayer.cs (nuevo PlayerDrawLayer)
  - tests/EternalNPCSpriteSourceSmokeTest.ps1 (ampliado), tests/HeldItemOnBackSourceSmokeTest.ps1 (nuevo)
- El Eternal:
  - Estaba a 1x (el doble de densidad que cualquier NPC vanilla), MIRABA A LA DERECHA (las
    hojas de NPC vanilla miran a la izquierda: el brazo del Guia al lanzar llega a x=0) y los
    24 fotogramas no-idle eran todos de andar, asi que sentarse o atacar mostraba un paso.
  - Ahora: 20x28 de arte por fotograma escrito a 2x, mirando a la izquierda con el farol
    delante; roles del formato 1.4 de 25 fotogramas: 0 de pie, 1 cayendo, 2-15 andando (el
    farol se mece con retraso, el bajo se balancea, un pie asoma), 16 sentado (el regazo
    hacia delante; el juego lo coloca en el asiento), 17-20 hablando, 21-24 el lanzamiento.
  - AttackType 0 estaba puesto sin proyectil: los fotogramas de lanzar no lanzaban nada.
    Ahora lanza un SapphireBolt (la luz palida que lleva), con dano 18 y enfriamiento 30+30.
- El arma en la espalda:
  - PlayerDrawLayer despues de los accesorios de espalda (sobre una capa, detras del cuerpo):
    el item seleccionado va envainado en diagonal, empunadura sobre el hombro lejano y hoja
    hacia la cadera cercana; desaparece de la espalda en cuanto se usa (el juego lo dibuja en
    la mano). Sigue la direccion, la gravedad invertida y el balanceo del torso al andar.
  - Solo armas y herramientas con animacion de uso; nunca lo que se sostiene siempre
    (antorchas, holdStyle), consumibles, bloques, ni yoyos (noUseGraphic). Sprites grandes se
    limitan a 56 px. Sin ModConfig, por la regla de siempre: va de serie.
- Verificacion: suite 134/134, compila 0 errores. Cinco asertos verificados rompiendolos
  (sheet volteado, sentado = de pie, ExtraFramesCount heredado, capa dibujada durante el uso,
  antorchas en la espalda).
- Trampa nueva de PowerShell: `@(@(a,b,c))` se aplana a `a,b,c`; hace falta `,@(...)` (la
  tunica del Eternal salio como una columna en x=0 hasta verlo).
- Pendientes/riesgos:
  - NO VISTO EN EL JUEGO: la posicion exacta del arma en la espalda (offset -6 px, giro de 90
    grados) es un calculo, no una captura. Es lo primero a mirar.
  - El resto del arte a 1x: minerales, items, jefes, tajos.

## 2026-09-11 - Las 25 armaduras sobre el jugador, a la escala real del juego

- Objetivo: el dueno dijo "ve con eso": rehacer las armaduras a 2x2 y darles cuerpo y
  piernas propios.
- Lo que habia:
  - Cada _Head era el ICONO de 40x40 pegado en cada fotograma, a 1x: el doble de densidad
    y casi el doble de tamano que la cabeza (el "domo" de la comparativa).
  - Ningun _Body ni _Legs: los 50 petos y grebas pedian ranuras vanilla (Turtle, Orichalcum,
    Molten...). Casco nuestro sobre cuerpo ajeno.
- Archivos principales:
  - Content/Items/Armor/*_Head.png (25, regenerados), *_Body.png (25, nuevos, 360x224),
    *_Legs.png (25, nuevos), *_Back.png (4: Wraithite, LichRegalia, Packmaster, LegionRegalia),
    75 iconos regenerados (la pieza tal como se lleva, recortada del fotograma 0)
  - Content/Items/Armor/EterniaArmor.cs (base: oculta piel bajo peto/grebas, engancha _Back
    si existe), *Set.cs (50 clases con AutoloadEquip(Body/Legs) y GetEquipSlot; comentarios
    "Borrows the X look" retirados), Everflow/Gunslinger (DrawFullHair / DrawHatHair)
  - tools/gen_armor.ps1 (nuevo), tools/vanilla-masks.ps1 (compartido con gen_devset;
    PaintPlate gana tonos opcionales $deep/$spec sin cambiar el set de desarrollador: 0 bytes
    de diferencia al regenerarlo)
  - docs/armor-design.md (seccion 0.0 y "que falta" reescrita), docs/armor-reference/ (ahora
    un espejo de los iconos enviados)
  - tests/ArmorEquipTextureSourceSmokeTest.ps1 (reescrito para todo el equipo),
    tests/ArmorSpriteQualitySourceSmokeTest.ps1 (reescrito: mide los iconos ENVIADOS contra
    60 iconos de armadura vanilla decodificados), tests/ItemSpriteSourceSmokeTest.ps1
- Cambios:
  - Generador por familias sobre las mascaras del juego: 11 familias de casco (con opciones
    de silueta), 12 de peto, 5 de piernas; paletas identicas a las de antes.
  - Los siete deephood se diferencian por el corte (peak/wide/tail/tatty/crownpeak/feather/
    lens) porque el test de siluetas cazo a LichRegalia y HawkeyeGarb como el mismo set en
    dos pinturas -- el test tenia razon y el arte cambio, no el test.
  - Calibracion contra vanilla: 60 iconos Item_*.xnb: tonos 4-20 (mediana 9), familias 1-5
    (mediana 2), saturacion mediana 60 %, 100 % bloques 2x2. Nuestros: mediana 7 tonos, 3
    familias, 2x2 puro. El umbral viejo (10 tonos, mediana 4 familias, medido en Calamity a
    1x) pedia mas que el propio juego.
- Verificacion: suite 133/133, compila 0 errores. Seis asertos del test de equipo verificados
  rompiendolos (ranura vanilla, sin atributo, base sin HidesArms, celda de torso vacia, pixel
  a 1x, capa que no se mece). Set de desarrollador byte-identico tras el refactor.
- Trampas nuevas de PowerShell: `Clear` es alias de Clear-Host y un alias gana a una funcion
  (la cara de los cascos abiertos nunca se abria); claves de hashtable insensibles a
  mayusculas (H clase / h highlight).
- Pendientes/riesgos:
  - NO VISTO EN EL JUEGO. Brazos compuestos, capas, pelo bajo diadema/sombrero.
  - El resto del arte (minerales, items, jefes, Eternal, tajos) sigue a 1x.

## 2026-09-11 - Set de desarrollador (Dake's Sovereign) y el hallazgo de la escala de pixel

- Objetivo: el dueno pidio un cosmetico de armadura propio, "que genere miedo y temor... el
  senor de todo... imponente". Un set de desarrollador, como los de vanilla.
- Archivos principales:
  - Content/Items/Armor/Developer/DakesSovereignSet.cs (Crown / Mantle / Greaves, vanity)
  - Content/Items/Armor/Developer/*.png (3 iconos, _Head, _Head_Glow, _Body 360x224, _Back, _Legs)
  - Content/Globals/DeveloperSetDropGlobalItem.cs (cae de cualquier Treasure Bag, 1/20, set entero)
  - tools/gen_devset.ps1 (generador) y tools/xnbdump/ (decodificador XNB sobre el LZX de FNA)
  - ETERNIA.csproj (Compile Remove tools/**), build.txt (buildIgnore tools\*)
  - en-US.hjson (nombres y tooltips de las tres piezas)
  - tests/DeveloperVanitySetSourceSmokeTest.ps1 (nuevo), tests/DefaultAssetCoverageSourceSmokeTest.ps1
- EL HALLAZGO, ANTES DEL SET: la escala de pixel de Terraria es 2x2. Decodifique los XNB del
  propio juego (Player_0_0/3/7/9/10, Armor_Head_1, Armor_Legs_1, Armor/Armor_1, Item_4,
  Item_757, Projectile_132, NPC_22 y hasta Tiles_0): el 100% de los bloques 2x2 rellenos son
  uniformes en TODOS. Un pixel de arte de Terraria son 2x2 pixeles de textura. La "copia de
  Calamity codificada a 2x2" de sesiones anteriores no estaba codificada: asi es el juego.
  Consecuencia: todo el arte que genere antes (armaduras, minerales, 303 items, jefes, el
  Eternal, los tajos) esta a 1x, el doble de densidad que cualquier sprite vanilla. En el
  personaje se nota: un casco a 1x sobre un cuerpo a 2x (comparativa renderizada). NO lo
  re-hice: es decision del dueno, y es grande.
- El set:
  - Corona-yelmo cerrado (DrawHead=false: no se ve nada del portador), cinco puas con punta
    de hueso, dos cuernos hacia atras, una rendija de brasa por ojos y una gema en la frente;
    las brasas van en _Head_Glow y se anaden como DrawData fullbright en ModifyEquipTextureDraw.
  - Manto: coraza de hierro violeta-negro con gema de alma, hombrera con puas, guanteletes de
    sangre vieja con garras de hueso (celdas de brazo re-pintadas sobre las mascaras del
    juego), capa rasgada como equip Back (IncludedCapeBack) que se mece al andar.
  - Grebas con rodilleras de sangre, botas oscuras y garras en la punta.
  - Efectos con el set: estela de sombra (armorEffectDrawShadow), llama oscura subiendo
    (Shadowflame), luz roja tenue.
  - Drop como vanilla: cualquier bolsa de jefe, 1/20, las tres piezas de golpe (OnSuccess).
    No se craftea. Rareza Expert.
- Las poses son del juego: las mascaras de cobertura (siluetas) salen de las hojas del propio
  jugador y del set de cobre, decodificadas a %TEMP% desde la instalacion de Terraria; los
  XNB de Re-Logic NO entran al repo. Lo pintado y lo que sobresale (corona, puas, garras,
  capa) es nuestro.
- Verificacion:
  - Suite 133/133, compila 0 errores. Test nuevo: AutoloadEquip por pieza, vanity sin defensa,
    DrawHead/HidesArms/HidesTopSkin/HidesBottomSkin/IncludedCapeBack, glow subconjunto del
    casco, 5 hojas del tamano exacto, 20 fotogramas/celdas dibujadas, la marcha varia,
    PUREZA 2x2 en cada hoja, drop 1/20 encadenado, nombres en el hjson, generador presente.
    Seis asertos verificados rompiendolos.
  - DefaultAssetCoverage suponia "un PNG por archivo .cs"; tML usa <carpeta>/<Clase>.png.
    Corregido: ahora pide un PNG por CLASE, que es lo que el juego pide.
- Pendientes/riesgos:
  - Sin probar en el juego en movimiento (brazos compuestos, capa detras, glow).
  - Decidir si se re-renderiza el arte anterior a 2x2. Los generadores viejos viven fuera del
    repo (scratchpad de sesion); habria que rehacerlos como tools/.

## 2026-09-11 - Deshecha la animacion de subir de nivel (vuelve el banner simple)

- Objetivo: el dueno pidio volver a como estaba antes de "haz algo que sea vistoso".
- Archivos principales: los cuatro que toco e14f11e --
  - Content/UI/LevelUpBannerUI.cs (de vuelta al fundido de 12 ticks con subida de 12px,
    rectangulo plano, acento fijo)
  - Content/Players/EterniaLevelPlayer.cs (sin anillo de particulas, columna, chispas,
    segundo sonido ni sacudida de camara; queda el banner + SoundID.Item4)
  - Content/UI/EterniaUI.cs (sale EterniaUI.SoulColor; solo lo usaban esos dos archivos)
  - tests/UIPixelArtChromeSourceSmokeTest.ps1 (sin los asertos del banner animado)
- Cambios: `git revert e14f11e` limpio en los cuatro; el change-log NO se revierte, la
  entrada del 2026-09-10 se queda como historia y esta la anula.
- Verificacion: los cuatro archivos identicos byte a byte a 070b81e (el commit previo a la
  animacion); suite 132/132; compila 0 errores.
- Pendientes/riesgos:
  - Si se quiere recuperar la animacion, esta entera en e14f11e (`git revert` de este
    commit la trae de vuelta).
  - Vuelve a ser el ultimo rectangulo plano de la UI; ya estaba anotado antes de e14f11e.

## 2026-09-11 - Un sprite por estilo de tajo: las espadas dejan de lanzar la misma medialuna

- Objetivo: el dueno vio que "los proyectiles de las espadas tienen el mismo sprite". Era
  literal: 19 estilos repartidos entre CUATRO medialunas blancas (base/_Heavy/_Pierce/_Return),
  cada una de UN solo valor plano y sin borde, tenidas por el color del arma al dibujar. Trece
  espadas lanzaban la forma identica en un rojo un poco distinto.
- Archivos principales:
  - Content/Projectiles/Warrior/Slashes/*.png (22 nuevos: 19 estilos + Guillotine + SoulSlash
    + PrototypeEnergySlash); los cuatro PNG viejos borrados
  - Content/Projectiles/Warrior/CrimsonSlash.cs (carga por estilo, dibuja sin tinte, a
    Projectile.scale)
  - Content/Projectiles/Warrior/SanguineGuillotine.cs, Content/Projectiles/Bosses/SoulSlash.cs,
    Content/Projectiles/Bosses/PrototypeEnergySlash.cs (sprite propio, GetAlpha ya no tine)
  - siete proyectiles solo-polvo: su ruta placeholder ahora apunta a Slashes/Clean
  - tools/gen_slashes.ps1 (generador, en el repo por primera vez)
  - tests/SwordSlashSpriteSourceSmokeTest.ps1 (nuevo), tests/SwordSpriteSourceSmokeTest.ps1 y
    tests/ResourceTexturePathsSourceSmokeTest.ps1 (ajustados)
  - docs/swordsman-weapons.md (tabla estilo -> silueta), docs/decision-log.md
- Medido antes de dibujar (36 beams de espada de Calamity, pixeles reales = archivo/2):
  alpha duro en 35 de 36; 4-8 colores por sprite cubriendo todo el rango de valor (borde
  oscuro, cuerpo, nucleo, punta casi blanca); color HORNEADO en el archivo en 30 de 36 -- los
  pocos que son mascaras blancas tenidas en codigo son justo los que se ven planos, que era
  nuestro caso. Un fotograma, 16-45px.
- Cambios:
  - Cada SlashStyle tiene silueta propia (garra, aguja, S, cuna, X, bumeran, hoja, losa,
    sigilo...) y una rampa de 7 tonos generada del SlashColor de SU arma, leido del .cs.
    Borde oscuro de 1px que el frente atraviesa (la punta arde), nucleo que se concentra
    hacia delante, vetas, y escombro por estilo (astillas, ascuas, esquirlas, jirones).
  - CrimsonSlash carga las 19 texturas una vez en SetStaticDefaults recorriendo el enum: un
    estilo sin archivo revienta al cargar el mod, no al blandir esa espada. PreDraw dibuja con
    Color.White: el color esta en el pixel y un tinte lo aplastaria de vuelta a un rojo plano.
  - ARREGLO DE PASO: PreDraw dibujaba con baseScale, pero Growing/Quake/Return escriben su
    crecimiento en Projectile.scale. "Se hincha al avanzar" agrandaba la hitbox y el dibujo
    seguia igual. Ahora se dibuja a Projectile.scale y todo sitio que encoge baseScale lo
    sincroniza.
  - Los arcos Soul se dibujan apuntando ARRIBA porque su codigo suma PiOver2; el test lo ata.
- Verificacion:
  - Suite 132/132 (nuevo test incluido), compila 0 errores 0 advertencias.
  - El test nuevo ata archivo y codigo: un PNG por valor del enum, carga por estilo, sin
    tinte, alpha duro, 5+ tonos, NINGUN PAR IDENTICO (la queja literal), tono del sprite =
    tono del SlashColor del arma (media circular: 357 y 5 promedian 1, no 181 -- el primer
    intento fallaba por eso), orientacion coherente con la rotacion del codigo.
  - Seis asertos verificados rompiendolos: PNG borrado, PNG duplicado, tinte en PreDraw,
    sprite volteado, PiOver2 quitado, color cambiado. Los seis saltan.
  - tools/gen_slashes.ps1 regenera los 22 byte a byte (0 cambios al re-ejecutarlo).
- Trampas de PowerShell que volvieron a picar (van cinco): $S/$s (rompio un Save de GDI+),
  [int]($i/6) redondea a par (desordeno el montaje), [$x-1,$y] es $x - (1,$y).
- Pendientes/riesgos:
  - Los seis proyectiles solo-polvo (ThornSeed, EmberPatch, BoneSpike, TitanShockwave,
    RequiemDetonation, SanguineCharge) siguen sin sprite: se dibujan con particulas. No era
    lo que el dueno vio, pero es la siguiente pregunta obvia.
  - Los tajos siguen siendo de un fotograma; Calamity anima unos pocos (4-14 frames).

## 2026-09-10 - Dos fallos de juego: cascos no equipables y el Eternal partido

- Objetivo: el dueno probo el mod y encontro dos cosas rotas. Las dos pasaban mis tests.
- Archivos principales:
  - Content/Items/Armor/*Set.cs (los 25 cascos)
  - Content/NPCs/EternalNPC.cs
  - tests/ArmorEquipTextureSourceSmokeTest.ps1, tests/EternalNPCSpriteSourceSmokeTest.ps1
- FALLO 1 -- LOS CASCOS NO SE PODIAN EQUIPAR.
  - Causa: no habia NI UN [AutoloadEquip] en todo el mod. Sin ese atributo nadie registra la
    hoja _Head.png como textura de equipo, asi que EquipLoader.GetEquipSlot devuelve -1,
    Item.headSlot queda en -1 y el juego no acepta la pieza como casco.
  - Arreglo: [AutoloadEquip(EquipType.Head)] en las 25 clases de casco.
- FALLO 2 -- EL ETERNAL SE PARTIA AL ANDAR.
  - Causa: ponia Main.npcFrameCount = el del Guia. El juego corta la tira por ese numero, y la
    hoja son 25 fotogramas de 56px. Si el Guia no es 25, cada fotograma se corta a otra altura
    y se ve la mitad de abajo de un dibujo encima de la mitad de arriba del siguiente -- que es
    exactamente lo que se ve en la captura.
  - Se comprobo que NINGUN NPC de pueblo de Calamity hereda ese numero: los siete lo declaran
    explicito (9, 10, 13, 23, 25, 27...). Yo habia dado por hecho que el Guia era 25 porque el
    Archmage lo es, y eso no lo demostraba.
  - Arreglo: Main.npcFrameCount[NPC.type] = 25 literal.
- LO IMPORTANTE, Y ES SOBRE MIS TESTS:
  - La suite pasaba 131/131 con los dos fallos dentro. Mis tests comprobaban que los archivos
    EXISTIERAN y MIDIERAN bien; ninguno comprobaba que el juego pudiera USARLOS. Existir no es
    funcionar, y ese hueco es justo lo que llego al jugador.
  - Ahora el test de armadura exige el atributo en cada casco, y el del Eternal exige que el
    numero de fotogramas sea un literal EN EL CODIGO y que cuadre con la altura del PNG.
  - Los dos asertos comprobados revirtiendo cada fallo: los cazan.
- Verificacion: suite 131/131, compila 0 errores 0 advertencias.
- Pendientes/riesgos:
  - Merece una repasada al resto de sprites nuevos con la misma pregunta: no "existe el
    archivo" sino "lo puede usar el juego".

## 2026-09-10 - El Eternal tiene cara

- Objetivo: el dueno pidio sprite para el NPC Eternal.
- Que habia: su hoja Y su icono de mapa eran cuadrados de 80x80 de color solido, o sea el
  placeholder "MOD" de tModLoader. El unico personaje del mod, el guardian que reparte Almas,
  no tenia cara.
- Archivos principales:
  - Content/NPCs/EternalNPC.png (hoja 40x1400), EternalNPC_Head.png (icono 28x28)
  - tests/EternalNPCSpriteSourceSmokeTest.ps1 (nuevo)
- Cambios:
  - EL FORMATO NO ES UNA ELECCION. EternalNPC.cs pone npcFrameCount = el del Guia y
    AnimationType = NPCID.Guide, asi que la hoja tiene que ser la del Guia: 25 fotogramas de
    40x56 = 40x1400. Medido, no supuesto: el Archmage de Calamity declara npcFrameCount = 25
    con AnimationType = Guide y su PNG mide exactamente 40x1400.
  - EL DISENO DICE LO QUE HACE. Va encapuchado porque su cara no es el asunto; lleva una
    LINTERNA DE ALMAS enjaulada porque repartir Almas y leer hacia donde se inclina la tuya es
    lo unico en el juego que te dice hacia donde vas. La tunica le tapa las piernas, que es lo
    propio de un guardian y ademas es lo que permite que una figura de 40px de ancho tenga un
    caminado que se lea.
  - ANIMACION REAL. El fotograma 0 esta quieto; del 1 al 24 camina: el cuerpo sube y baja un
    pixel, el dobladillo se balancea, asoma un pie en pasos alternos, y la linterna se balancea
    UN QUINTO DE ZANCADA POR DETRAS del cuerpo. Ese retraso es lo que hace que parezca
    llevada y no soldada.
  - La linterna es lo unico brillante que lleva encima: misma regla de valor que los jefes.
- Verificacion:
  - Suite 131/131. Compila 0 errores 0 advertencias.
  - El render mostro que la primera version era demasiado ancha (dobladillo de 34px con un
    hitbox de 18); se estrecho a 19.
  - Los dos asertos comprobados disparando: una hoja de 40x1344 y 25 copias del mismo
    fotograma. El primero es el importante -- con el formato mal NADA falla, el juego corta la
    tira a la altura equivocada y dibuja cada fotograma partido por la mitad.
- Pendientes/riesgos:
  - Los fotogramas 14-24 los usa el Guia para su ataque; aqui todos llevan el ciclo de
    caminado, asi que cualquier fotograma que el juego elija se ve vivo, pero no hay pose de
    ataque propia.
  - Como se ve andando por la casa no lo ve ningun test.

## 2026-09-10 - La subida de nivel se nota

- Objetivo: el dueno pregunto si subir de nivel tenia animacion y luego pidio "algo vistoso".
- Que habia: un rectangulo plano con borde de 1px que aparecia con un fundido de 12 ticks y
  subia 12 px. Sonido Item4, curacion completa y un CombatText dorado. Animacion tecnicamente
  si, pero pasaba mas desapercibida que abrir un cofre.
- Archivos principales:
  - Content/UI/LevelUpBannerUI.cs (reescrito)
  - Content/Players/EterniaLevelPlayer.cs (efecto en el jugador)
  - Content/UI/EterniaUI.cs (SoulColor compartido)
  - tests/UIPixelArtChromeSourceSmokeTest.ps1
- Cambios:
  - LINEA DE TIEMPO de 150 ticks en vez de un fundido:
      0-14    ENTRADA. El panel sobrepasa hasta el 111% y asienta, asi llega con peso en vez
              de materializarse. Un estallido de 12 rayos sale por detras.
      14-110  SOSTENIDO. Un barrido especular cruza la placa una vez, como la luz sobre metal
              golpeado, y el titulo respira.
      110-150 SALIDA. Se desvanece y sube, que se lee como terminado y no como cortado.
  - EL BANNER ERA EL ULTIMO RECTANGULO PLANO del mod. Ahora pasa por DrawPanel, asi que tiene
    las mismas esquinas cortadas, gemas y filigrana que el resto.
  - SU ACENTO ES EL COLOR DEL ALMA del jugador, no un dorado fijo. Se subio GetSoulColor a
    EterniaUI; SoulUI, PassiveUI y ClassProgressionUI siguen con su copia privada y deberian
    pasar a la compartida cuando se toquen.
  - EN EL JUGADOR, que es donde de verdad estas mirando: un anillo de 44 particulas lanzado
    hacia fuera y achatado (se lee como onda bajo los pies, no como esfera), una columna de 34
    que sube mas rapido por el centro, 10 chispas brillantes que SI caen para que no todo flote
    igual, un segundo sonido con el tono subido y una sacudida corta de camara.
- Un fallo mio que el render caz  antes de que llegara al juego:
  - Mi primera curva de entrada devolvia 0.82 justo antes de t=1 y luego un 1.0 duro: el
    aterrizaje acababa en un tiron, lo contrario del peso que el sobrepaso busca. Se cambio a
    back-easing, que asienta de verdad en 1.0.
  - Y en el propio render (no en el C#) escribi $fade para los rayos teniendo $FADE para los
    ticks de salida: misma variable en PowerShell, asi que el fundido final no aparecia y el
    render mentia. Cuarta vez que este escollo aparece en el proyecto.
- Verificacion:
  - Suite 130/130. Compila 0 errores 0 advertencias.
  - Se renderizaron 8 fotogramas de la linea de tiempo real con los mismos numeros del C#.
  - Aserto comprobado disparando (quitar los rayos).
- Pendientes/riesgos:
  - Como se siente en juego con el sonido y la sacudida no lo ve ningun test.

## 2026-09-10 - Los Prototipos dan miedo: valor oscuro, encorvados y con puas

- Objetivo: el dueno dijo que los jefes no intimidaban.
- Archivos principales: Content/NPCs/Bosses/*.png, tests/BossSpriteSourceSmokeTest.ps1
- Cambios: "que de miedo" no es un ambiente, son cinco cosas concretas y cada una tiene su
  opuesto medible:
  1. EL VALOR ESTABA INVERTIDO. El cuerpo era gris medio -- MAS CLARO que el cielo contra el
     que flota -- y lo unico oscuro en pantalla era el hueco del nucleo. Eso es la estructura
     de valor de algo inofensivo. Ahora el metal baja y el Alma se queda donde estaba:
     luminancia media del cuerpo de 112 a 61 (01) y de 98 a 54 (02), con pico en 234 y 218.
  2. ESTABAN ERGUIDOS con la cabeza arriba. Un depredador se encorva: los hombros suben POR
     ENCIMA de la cabeza y la cabeza se hunde entre ellos.
  3. LOS OJOS ERAN RECTOS. Una ranura horizontal es neutra; ranuras que caen hacia el centro
     son un ceno fruncido. Son dos pixeles y cambian la cara entera.
  4. LA SILUETA ERA REDONDEADA. Nada apuntaba hacia fuera. Ahora: puas en los hombros, garras
     en gancho en vez de punos romos, espinas colgando bajo la quilla, aletas con barbas.
  5. ERAN PEQUENOS en su propio lienzo. De 99x121 a 121x127 y 109x137.
- Un fallo mio que costo encontrar:
  - Oscurecer los hex NO OSCURECE NADA. Ramp toma solo el matiz y la saturacion de la semilla;
    la luminosidad va en una escalera fija 0.13..0.80. El primer intento cambio los hex y el
    render volvio identico. Hay que bajar la escalera, no el color.
  - Y al arreglarlo escribi "$B=Ramp ..." dentro de "foreach($b in $bosses)". En PowerShell las
    variables son insensibles a mayusculas, asi que $B DESTRUYO la variable del bucle: la
    segunda mitad del cuerpo se dibujo con un jefe nulo y la ejecucion escribio en silencio dos
    archivos basura, "_Head_Boss.png" y ".png". Tercera vez que este escollo muerde en el
    proyecto; ya esta anotado en el generador.
- Verificacion:
  - Suite 130/130. Compila 0 errores 0 advertencias.
  - El test fija ahora la estructura de valor: media <= 90 (el cielo diurno ronda 120-150) y
    pico >= 180. Comprobado disparando -- aclarar el cuerpo 90 puntos lo hace fallar.
- Pendientes/riesgos:
  - Sigue habiendo un solo fotograma por jefe.
  - Como se ven en combate no lo ve ni el compilador ni los tests.

## 2026-09-10 - Los dos jefes dejan de ser el Golem tintado

- Objetivo: el dueno pidio mejorar los sprites de los jefes y hacerlos unicos.
- Archivos principales:
  - Content/NPCs/Bosses/Prototype01.png, Prototype02.png (cuerpos 160x160)
  - Content/NPCs/Bosses/*_Head_Boss.png (iconos de barra/mapa 36x36)
  - Content/NPCs/Bosses/PrototypeCore.png (el nucleo, 32x32)
  - Content/NPCs/Bosses/PrototypeBoss.cs
  - tests/BossSpriteSourceSmokeTest.ps1 (nuevo)
- Cambios:
  - LO QUE HABIA. PreDraw cargaba NPCID.Golem y dibujaba SU sprite escalado y tintado, con la
    gema del Alma pegada sobre el pecho. Texture y BossHeadTexture apuntaban los dos al icono
    de EmptySoul, asi que el marcador del mapa y la barra de jefe tambien eran una gema.
  - LOS DISENOS SALEN DE SU PROPIO CODIGO, no de invenciones al lado:
      01 -- nucleo cian, ExtraDrones 0, VentsInPhase2 false. Es el primer intento: tosco,
            remachado, ASIMETRICO, con un brazo sobredimensionado y el otro cortado dejando
            las varillas al aire, y una cabeza roma con una sola ranura de ojo.
      02 -- nucleo violeta, suelta drones y VENTILA en fase 2. Es el refinado: simetrico,
            de carapacho segmentado, con torres de ventilacion reales en los hombros, vainas
            de dron, cabeza con cresta y dos ojos, y hojas en los antebrazos.
  - Los dos FLOTAN (noGravity, noTileCollide), asi que ninguno tiene piernas: terminan en
    quilla con propulsor.
  - EL HUECO DEL NUCLEO NO ES ADORNO. DrawCore pinta el Alma en el centro del sprite +(0,-6),
    asi que los dos cuerpos abren un socket exactamente en (80,74). Si ahi hubiera placa, el
    nucleo brillaria SOBRE metal macizo en vez de dentro del pecho.
  - Se quitaron los overrides de Texture y BossHeadTexture: cada Prototype autocarga su cuerpo
    y tModLoader deriva el icono como "<Texture>_Head_Boss", que es justo lo que escribe el
    generador.
  - DrawCore carga ahora PrototypeCore. Antes usaba TextureAssets.Npc[Type], que valia cuando
    eso era una gema y ahora habria estampado un segundo jefe encima del primero.
- Verificacion:
  - Suite 130/130. Compila 0 errores 0 advertencias.
  - El render delato que los brazos flotaban: el torso tiene 30 de medio ancho y las
    extremidades arrancaban en 40, o sea 2 a 5 px de hueco por todo el costado. Se metieron
    hacia dentro para que solapen.
  - Tambien delato que la cabeza del 01 parecia un sombrero sobre una caja: se agrando.
  - Los asertos del test comprobados disparando (dos jefes con la misma silueta, y borrar el
    PNG del nucleo).
- Pendientes/riesgos:
  - Un solo fotograma por jefe (Main.npcFrameCount = 1). No hay animacion de idle; el
    movimiento visual sale del brillo del nucleo, del temblor de fase 3 y de la rotacion.
  - El centro del arte del 01 queda 6px a la izquierda del centro del hitbox por su asimetria.
    Es intencionado, pero conviene mirarlo en juego.
  - Como se ven en combate no lo ve ni el compilador ni los tests.

## 2026-09-10 - La interfaz pasa de "juego" a "RPG"

- Objetivo: el dueno pidio que todas las interfaces tuvieran mas aspecto de RPG.
- Archivos principales: Content/UI/EterniaUI.cs, Content/UI/StatsUI.cs,
  tests/UIPixelArtChromeSourceSmokeTest.ps1
- Cambios:
  - GEMAS EN VEZ DE REMACHES. Un roblon dice "esto se atornillo"; un rombo engastado dice
    "alguien construyo esta ventana". Las cuatro esquinas de cada panel llevan ahora una
    piedra con su cara iluminada arriba-izquierda, misma luz que el resto del cromo.
  - DOBLE MARCO. Una linea es un borde; dos lineas con hueco entre ellas es una ventana. Se
    lee a cualquier tamano, asi que las tiras del HUD tambien lo llevan.
  - FILIGRANA bajo el titulo: una regla que se estrecha en los extremos y lleva una piedra en
    el centro, en vez de una barra lisa de 2px.
  - BARRAS SEGMENTADAS. Un relleno liso es una barra de carga; los pips son una barra de RPG,
    y ademas dejan leer cuanto llevas sin hacer cuentas con la etiqueta.
  - DrawInsetPlate: las filas de lista como placas HUNDIDAS (bisel invertido), con el acento
    en el canto izquierdo y una gema de vineta. Se hizo helper NUEVO en vez de cambiar
    DrawBorder, porque DrawBorder tiene 31 llamadas y casi todas rodean un relleno cuadrado
    que dibujo otro: darle esquinas cortadas dejaria esos rellenos asomando fuera del borde.
- Colisiones que hubo que resolver, las dos leyendo el codigo y no suponiendo:
  - La banda de titulo subio de 52 a 56px: DrawHeader pone el subtitulo en Y+36 y el texto
    pequeno llega hasta ~Y+52, asi que la regla en Y+54 caia sobre los trazos descendentes.
  - El boton de cerrar estaba en Y+44 alto 22, o sea a caballo del borde de la banda: la
    regla le pasaba por debajo y salia por el otro lado. Se movio a la esquina superior
    derecha de la banda, que es donde va, y la pildora ETERNIA se corrio 32px a la izquierda
    para dejarle sitio.
- Verificacion:
  - Suite 129/129. Compila 0 errores 0 advertencias.
  - El render de prueba delato un error mio: yo habia dibujado una gema de vineta en cada fila
    de stats que el codigo NO tenia. En vez de quitarla del render se implemento de verdad
    (DrawInsetPlate) -- pero la leccion es que el render tiene que reflejar el codigo, no lo
    que a uno le gustaria que hiciera.
  - Los asertos nuevos comprobados disparando (quitar las muescas de la barra).
- Pendientes/riesgos:
  - Solo StatsUI usa DrawInsetPlate. PassiveUI, BossLogUI y las demas siguen dibujando sus
    filas con rectangulos planos + DrawBorder; pasarlas al helper es trabajo pendiente.
  - Como se ve en el juego de verdad sigue sin verificarse.

## 2026-09-10 - Arreglo: la banda de titulo tachaba el contenido del HUD

- Objetivo: el dueno vio dos fallos en la captura -- el texto "3 Stat points to spend"
  aparecia TACHADO por una linea cian, y los chips de la caja derecha se veian mal.
- Archivos principales: Content/UI/EterniaUI.cs
- Cambios:
  - LOS DOS FALLOS ERAN LA MISMA LINEA. DrawPanel dibujaba el subrayado de la banda de
    titulo en una posicion FIJA (y+54). Ese mismo helper dibuja tambien las tiras del HUD,
    que miden 56, 72 y 82 px y ponen su contenido justo ahi: ExpBarUI escribe su texto en
    y+48 y ClassProgressionUI coloca sus chips en y+38. La linea cruzaba ambos.
  - Una banda de titulo solo pertenece a un panel lo bastante alto para tener titulo. Ahora
    el subrayado, la linea de sombra y el recuadro del pozo de contenido solo se dibujan si
    el panel mide 140px o mas. Por debajo de eso: marco y relleno, nada mas.
  - LA FRANJA DE ACENTO DE LOS CHIPS sobresalia. Estaba posicionada contra el rectangulo
    EXTERIOR, asi que corria un pixel por encima y por debajo del relleno y se leia como una
    barra pegada AL LADO del chip en vez de como un borde suyo. Ahora vive dentro de la cara,
    respetando su mismo chaflan.
- Verificacion:
  - Suite 129/129. Compila 0 errores 0 advertencias.
  - El render de prueba anterior NO reprodujo el fallo porque yo habia inventado cajas de
    92px. Se rehizo con las medidas REALES (368x82 y 368x72) y las posiciones reales de
    ExpBarUI y ClassProgressionUI; con eso el fallo aparecio y luego se vio desaparecer.
- Pendientes/riesgos:
  - Leccion: un render de prueba con medidas inventadas no verifica nada. Si se replica una
    pantalla, hay que replicar sus numeros reales.

## 2026-09-10 - La interfaz deja de ser rectangulos planos

- Objetivo: el dueno pidio que las interfaces se vieran "mas terraria, mas pixel art", porque
  se veian muy simples. Senalo los dos cuadros de arriba, la fila de pestanas y la ventana de
  estadisticas.
- Archivos principales:
  - Content/UI/EterniaUI.cs (los cinco helpers compartidos)
  - tests/UIPixelArtChromeSourceSmokeTest.ps1 (nuevo)
- Cambios:
  - LA CAUSA. Todo el mod dibujaba con TextureAssets.MagicPixel: un pixel blanco estirado a
    rectangulos. Rellenos solidos y bordes de 1px, sin pixel art en ninguna parte. Eso es lo
    que hacia que la interfaz pareciera una pagina web metida en Terraria.
  - EL PUNTO DE APOYO. Los ~70 sitios que dibujan panel, boton, chip o barra pasan por cinco
    helpers de EterniaUI. Reescribirlos cambia la interfaz entera sin tocar ni una llamada.
  - CUATRO SENALES, que son las que tiene la propia interfaz de Terraria:
      1. GROSOR. Bordes de 2px, no de 1. Una linea de 1px se lee como arte vectorial.
      2. ESQUINAS CORTADAS. El chaflan es la senal de pixel art mas clara que hay. A 6px en
         los paneles: a 2px es invisible y la esquina se lee como cuadrada.
      3. BISEL. Luz arriba e izquierda, sombra abajo y derecha, para que el panel este SOBRE
         la pantalla y no pintado en ella. Invertido en las barras y en las filas de stats,
         que tienen que leerse como huecos.
      4. REMACHES. Un roblon en cada esquina, asentado SOBRE el marco. Metido mas adentro
         deja de leerse como fijacion y parece un punto suelto.
  - BANDEADO. Un rectangulo oscuro grande y plano es lo menos "juego" que puede hacer un
    panel; una banda cada tres filas le da rejilla de pixel visible.
  - LOS BOTONES SE HUNDEN al pulsarlos: el bisel se invierte y la etiqueta baja un pixel.
  - LAS BARRAS son un canal con algo dentro: marco hundido, relleno con su propio borde
    iluminado arriba y oscuro abajo, y una cara clara en el frente de avance.
- Verificacion:
  - Suite 129/129. Compila 0 errores 0 advertencias.
  - Se hizo un render de prueba en PowerShell que replica los mismos primitivos con los mismos
    numeros, para poder MIRAR la interfaz sin arrancar el juego.
  - El aserto del test se comprobo disparando. La primera version NO disparaba: solo buscaba un
    Draw cuyo rectangulo se llamara literalmente "rect", y un relleno plano de cualquier otra
    variable pasaba de largo. Ahora exige que estos helpers no dibujen NADA en crudo.
- Pendientes/riesgos:
  - Como se ve en el juego de verdad. El render de prueba replica los primitivos, no el
    SpriteBatch de Terraria ni la disposicion real de cada pantalla.
  - Los paneles dibujan mas rectangulos que antes (el bandeado). Todos usan la misma textura,
    asi que es un solo batch, pero conviene mirarlo si alguna vez hay caida de FPS con varias
    ventanas abiertas.

## 2026-09-10 - 303 items dejan de compartir cuatro iconos placeholder

- Objetivo: el dueno pidio sprites para "los demas items, como los accesorios y las demas
  armas". Practicamente nada del mod tenia arte propio fuera de las katanas, los cascos y los
  minerales.
- Archivos principales:
  - docs/item-sprites.md (nuevo)
  - Content/Items/{Accessories,Weapons,Armor,Consumables,Materials,Souls,Bosses}/*.png
  - los .cs correspondientes: se quitaron los Texture placeholder
  - tests/ItemSpriteSourceSmokeTest.ps1 (nuevo)
- Cambios:
  - LO QUE HABIA. Los 44 accesorios eran uno de cuatro iconos de Alma de clase: todos los
    accesorios de guerrero ERAN el Alma del Guerrero. Los 50 petos y grebas, igual. Las 21
    armas de energia eran el Alma del Ranger, los 12 guanteletes el Guantelete de
    Entrenamiento, los 12 escudos el Escudo de Entrenamiento. Y los 5 iconos de Alma de clase
    resultaron ser LA IMAGEN "MOD" QUE TRAE TMODLOADER POR DEFECTO -- nunca fueron arte.
  - 50 iconos de peto y grebas: el arte ya existia en docs/armor-reference, solo habia que
    conectarlo.
  - 44 accesorios: forma + montura + marca (16 x 5 x 8), asi que ninguno repite combinacion.
  - 169 armas: la FORMA sale de la clase base y del nombre, la PALETA del material que el
    nombre nombra. Sin tabla de 169 filas que mantener.
  - 40 consumibles, materiales, almas y maldiciones.
  - Se quitaron 28 overrides de Texture placeholder y las 9 lineas de las bases de clase.
    Ahora cada item autocarga el PNG que tiene al lado, como ya hacian las katanas.
  - EL "YA TENIA ARTE" ERA BASURA. La primera version del generador se saltaba los PNG
    existentes para proteger trabajo manual; lo que protegia eran los restos de mis propias
    ejecuciones fallidas, y 76 armas se quedaron con arte viejo. Ahora se regenera todo.
  - RECLAMAR LA FIRMA NO BASTA. Un giro de 7 grados de matiz sobre un acento desaturado
    redondea al mismo RGB: dos armas con firmas distintas salian identicas byte a byte. Lo que
    se reclama son los PIXELES RENDERIZADOS.
  - UN AREA GRANDE DE ACENTO SALIA COMO BORRON. La regla de esculpido ponia todo pixel interior
    de material C en la punta de la rampa, lo cual vale para una gema de 2px y arruina un orbe,
    un umbo de escudo o un emblema de tomo. Ahora cuenta los OCHO vecinos, asi el nucleo
    caliente es pequeno y el borde tiene gradiente.
- Verificacion:
  - Suite 128/128. Compila 0 errores 0 advertencias.
  - 371 clases de item: todas resuelven textura, ningun par envia la misma imagen.
  - Los tres asertos del test nuevo comprobados disparando: borrar un PNG, copiar el icono de
    un accesorio en otro, y dejar un placeholder de Alma.
  - La asercion de recorte del generador cazo cuatro casos en el primer intento (el latigo, el
    estandarte, la mena y el nucleo saliendose del lienzo).
- Pendientes/riesgos:
  - Como se ve todo en el JUEGO: en la mano, girando al atacar, a escala real. Ni el compilador
    ni los tests ven el juego. Con 303 sprites generados es seguro que varios pediran una
    segunda pasada a ojo.
  - Promotion sigue apuntando al arte de otras armas, que es lo correcto para esos items.

## 2026-09-10 - Los seis minerales dejan de ser prestamos de vanilla

- Objetivo: el dueno pidio cambiar tambien los sprites de los minerales. No tenian arte propio
  en NINGUN nivel: bloque, mena y lingote apuntaban los tres a texturas vanilla, asi que
  Soulstone se veia exactamente igual que el Cobalto.
- Archivos principales:
  - docs/ore-design.md (nuevo)
  - Content/Tiles/Ores/*.png (6 hojas de bloque 288x270)
  - Content/Items/Placeable/*Ore.png (6 menas), Content/Items/Materials/*Bar.png (6 lingotes)
  - los 18 .cs correspondientes: Texture apunta ahora a arte propio
  - tests/OreSpriteSourceSmokeTest.ps1 (nuevo)
- Cambios:
  - PALETA COMPARTIDA CON LA ARMADURA. Cada mineral usa la paleta del set soul-metal de su mismo
    nombre, con el mismo motor de rampas. La roca que picas se parece al metal de su armadura.
  - LA ROCA ES LA MISMA PARA LOS SEIS y esta desaturada a proposito: lo unico que distingue dos
    minerales es el metal, nunca la piedra.
  - HOJA DE BLOQUE 288x270 (16x15 celdas de 18px), la rejilla estandar completa, para que exista
    todo fotograma que el motor pueda pedir. Cada fotograma es un bloque entero de 16x16: el
    patron de esquinas mordidas de las menas reales NO es derivable (dos menas de Calamity solo
    coinciden en 46 de 60 fotogramas), y adivinar el mapeo abre agujeros en medio de una veta.
    El coste real es esquinas mas cuadradas en el borde. Documentado en docs/ore-design.md.
  - REJILLA EN LA VETA. Dos filas de sombreado de borde a contraste completo dibujaban una
    cuadricula sobre la veta entera: se podian contar los bloques. Ahora una fila, un paso.
  - EL METAL SIEMPRE EN LA MITAD CLARA de su rampa y la piedra en la oscura. La separacion no
    puede depender del matiz porque dos de los seis son casi neutros.
  - RAMPA PROPIA PARA MINERAL. La de armadura desatura mucho al aclarar -- correcto para un
    brillo sobre una placa, incorrecto cuando el metal ES el tema: en la punta de la rampa los
    seis se lavaban hacia el mismo casi-blanco y Revenite y Soulstone quedaban a 31.
  - LA MENA SE RECONOCE POR SU COLOR. La primera version era roca gris con un destello de dos
    pixeles y las seis parecian el mismo guijarro en la barra rapida. Ahora cada trozo es metal
    con una media luna de roca y una veta del color de acento.
- Verificacion:
  - Suite 127/127. Compila 0 errores 0 advertencias.
  - Los tres asertos del test nuevo comprobados disparando: borrar un PNG declarado, copiar el
    color de una mena en otra, y poner una hoja de bloque con tamano incorrecto.
  - Aserto de recorte en el generador; cazo el lingote saliendose del lienzo por la derecha y la
    mena por la izquierda, las dos en el primer intento.
- Pendientes/riesgos:
  - Como se ve una veta real generada en el mundo, con la mezcla con tierra y piedra alrededor.
    Ni el compilador ni los tests ven el juego.

## 2026-09-10 - Armaduras: dejar de parecer robots

- Objetivo: con los tonos ya corregidos, el veredicto del dueno paso a "parecen mas como si
  fueran robots y no como armaduras". Se localizaron las causas concretas en vez de retocar.
- Archivos principales:
  - docs/armor-design.md (nueva §0.6)
  - docs/armor-reference/*.png (75 piezas regeneradas)
  - Content/Items/Armor/*Helm.png y *_Head.png (25 iconos + 25 hojas regenerados)
  - tests/ArmorSpriteQualitySourceSmokeTest.ps1
- Cambios:
  - CONO EN LA CABEZA. La cimera estaba pintada en material ACENTO, asi que salia mas clara que
    el yelmo, y estaba dibujada como si se viera de LADO en un casco visto de frente. De frente
    una cimera es una aleta de 3-4 px del mismo metal.
  - VISOR CON LEDS. Banda de ceja clara a todo lo ancho mas dos puntos brillantes. Ahora los ojos
    son huecos oscuros; solo brillan tres cascos (capucha de espectro, visor sellado, mascara
    ritual) y cada uno lo justifica.
  - PIERNAS DE MECHA. Dos tubos rectos con un bloque en la rodilla. Ahora: faldar que se abre,
    muslo que estrecha, rodillera REDONDA que sobresale, espinilla que afina, escarpe con punta.
  - PROPORCION DEL CASCO. La cara ocupaba casi tanto como la boveda y estaba igual de iluminada,
    lo que se leia como una caratula con ranuras. Boveda 12 filas, cara 6 y HUNDIDA tras la ceja.
  - ACANALADURAS. Surcos que salen del cuello y se abren por el peto, en material 'f' (el mismo
    metal en su tono mas oscuro) para que un surco se lea como surco. Se apagan en los petos que
    ya dibujan su propio detalle -- correas, malla, costillas -- porque acanaladuras mas eso a
    18 px de ancho no es detalle, es ruido.
  - CAPA DE ACOLCHADO. Tela o malla asomando en cuello, bajo los brazos y bajo el faldon.
  - HOMBROS. El peto empieza por su parte mas ancha; antes el cuello era una barra estrecha
    encima de una coraza de lados rectos y los hombros no se leian.
- Verificacion:
  - Suite 126/126. Compila 0 errores 0 advertencias.
  - Medido: 12 tonos (Calamity 10), mediana 4 familias (5), saturacion 48% (44%).
  - El test de calidad se reformulo con datos: el suelo por sprite baja a 2 familias porque el
    reparto real de Calamity tiene 1 sprite con 1 familia y 19 con 2 -- un set carmesi+hueso
    genuinamente abarca pocas, ya que el extremo calido del rojo cae sobre el hueso. Lo que se
    exige ahora es la MEDIANA del conjunto >= 4. Comprobado que ese aserto dispara.
- Pendientes/riesgos:
  - Siguen sin hacerse las hojas equipadas de peto y piernas.
  - Como se ven sobre el jugador en movimiento no lo ve ni el compilador ni los tests.

## 2026-09-09 - Armaduras v3: rampas con desplazamiento de matiz y anatomia real

- Objetivo: el dueno rechazo los sprites de armadura ("se ven muy simples, como si los hizo un
  nino") y pidio estudiar Terraria/Calamity para rehacerlos. Se midio en vez de retocar a ojo.
- Archivos principales:
  - docs/armor-design.md (nueva §0.5 con el estudio; §1 §2 §4 reescritas)
  - docs/armor-reference/*.png (75 piezas regeneradas)
  - Content/Items/Armor/*Helm.png y *_Head.png (25 iconos + 25 hojas equipadas regenerados)
  - tests/ArmorSpriteQualitySourceSmokeTest.ps1 (nuevo)
- Cambios:
  - ESTUDIO. Se midieron 189 iconos de armadura de Calamity pixel a pixel. La densidad de
    detalle de Eternia ya era correcta (26 cambios de color por 100px vs 29). Lo que faltaba era
    informacion tonal: 6 tonos y 2 familias de matiz frente a 10 y 5.
  - HALLAZGO SOBRE LA REFERENCIA. La copia local del repo de Calamity esta guardada en bloques
    de 2x2 (188/189 iconos, 96/97 hojas equipadas, y tambien los tiles, que en Terraria no
    pueden serlo). El empaquetado perdio la mitad de la resolucion: sirve para siluetas,
    proporciones y paletas, no para juzgar densidad fina. Esto corrige la conclusion previa de
    que Murasama estaba dibujada a 2x -- era el empaquetado.
  - RAMPAS. Tres semillas por set generan 15 tonos (principal 6, secundario 4, acento 3,
    contorno+hueco 2) con desplazamiento de matiz: sombras hacia 265 grados, brillos hacia 48.
  - MATERIAL 2 DE VERDAD. El "secundario" era el principal oscurecido, mismo matiz, y por eso
    no contaba como familia. Ahora cada set lleva cuero, hueso, laton o lino.
  - SCULPT. Cada pixel toma su nivel de su posicion dentro de SU placa: borde superior ilumina,
    inferior oscurece, y lo que tenga otro material encima recibe su sombra (sin acumularse con
    la luz de borde, que ponia una linea casi negra en cada junta interna).
  - ANATOMIA. Casco = corona/craneo/ceja que sobresale/banda de ojos en su sombra/mejillas/
    menton/gorjal. Peto = cuello/hombreras de lamas/costillar/abdomen/cinturon/caderas.
    Piernas = cadera/muslo/rodillera/espinilla/bota. Antes eran primitivas apiladas.
  - SEIS PETOS NUEVOS (bracedplate, chainmail, mantle, duster, aegis, tatters) porque el test de
    siluetas encontro sets que compartian casco Y peto.
- Verificacion:
  - Suite 126/126. Compila 0 errores 0 advertencias.
  - Medido tras el cambio: 13 tonos (Calamity 10), 4 familias (5), saturacion 45% (44%).
  - Los dos asertos nuevos se comprobaron load-bearing: aplanar un sprite a 5 tonos lo hace
    fallar nombrandolo, y copiar la silueta de un set en otro tambien.
  - Aserto de recorte: ninguna pieza toca el borde del lienzo.
- Pendientes/riesgos:
  - Solo los CASCOS tienen hoja equipada. _Body (360x224), _Arms y _Legs (40x1120) siguen sin
    hacerse; peto y piernas siguen tomando prestado su slot vanilla.
  - Como se ven sobre el jugador en movimiento no lo ve ni el compilador ni los tests.


## 2026-07-16 - Rediseno de armas del Espadachin (tanda 4: SPRITES reales, por nombre)

- El pedido que faltaba de verdad: el diseno del doc estaba, pero las ARMAS seguian con textura
  placeholder ("MOD"/TrainingGauntlet) y el PROYECTIL era el mismo sprite (casi en blanco) para
  todas. Ahora hay arte real generado por su NOMBRE.
- ARMAS (19 sprites nuevos): pixel-art propio por hoja, dibujado con System.Drawing a 56-72px
  segun la forma + paleta del doc: Serrated con dientes de sierra, Silverlight/Quicksilver
  estoques finos, los cleavers (Sanguine/Titan/Revenite/Dread) anchos, los sables
  (Bonewarden/Quicksilver) curvos, Thornrender/Corruptor con espinas, las hojas magicas
  (Molten/Nullsteel/Chlorophyte/Hallowed/Exsanguinator/Requiem) con halo de brillo, las de canal
  (Bloodletter/Hallowed/Exsanguinator) con canal de sangre. Se quito el override de Texture
  placeholder (y el comentario "placeholder texture" obsoleto) de las 18 hojas de Warrior para que
  cada una resuelva su ClassName.png; BloodletterBlade apunta su TexturePath a su propio sprite.
- PROYECTIL: el tajo ya no es el mismo sprite para todas. Se crearon 4 FORMAS de tajo
  (CrimsonSlash arco, _Heavy media luna gorda, _Pierce estocada/lente, _Return media luna que
  gira) en blanco para teñirse con el color de cada hoja. `CrimsonSlash.PreDraw` elige la forma
  segun el `SlashStyle` del arma, la tiñe con su SlashColor, gira el bumerán y hace un "pop" de
  escala al aparecer (animacion). La guillotina del Sanguine usa la textura _Heavy.
- Archivos: 19 `*.png` de arma (Warrior/ y Promotion/), 4 `CrimsonSlash*.png`,
  `Content/Projectiles/Warrior/CrimsonSlash.cs`, `SanguineGuillotine.cs`, las 18 `*.cs` de
  Warrior + `BloodletterBlade.cs`, `tests/SwordSpriteSourceSmokeTest.ps1`.
- Verificacion: compila 0/0; suite 124/124. Sprites son procedurales (buen placeholder de calidad),
  un/a artista puede refinarlos luego -- las formas, tamanos y paletas ya estan.

## 2026-07-16 - Rediseno de armas del Espadachin (tanda 3b: carga del Sanguine + marca/detona del Requiem)

- Cierra las dos mecanicas que faltaban de la tanda 3, las que tocan el bucle de uso / estado
  por-enemigo (por eso iban aparte).
- SANGUINE CLEAVER -> carga mantenida (alt-fire). Click izq. sigue siendo el mismo espadazo Wide
  (CrimsonSlash intacto). Click DER. canaliza:
  - `SanguineCharge` (NUEVO, held projectile): se ancla a la mano, carga mientras se mantiene el
    boton (`player.channel`), acumula sangre. Autoritativo del dueno (solo el dueno lee su channel
    y suelta el pago); las copias remotas se autolimpian por el `timeLeft` de seguridad. Al soltar
    dispara `SanguineGuillotine`.
  - `SanguineGuillotine` (NUEVO): el corte cargado. Tamano y dano escalan con la carga -- ~1.3x un
    espadazo al minimo util, ~3.4x a full, usando el dano real (con bonus de clase) del arma como
    base. Lento, penetra la fila, aguanta. Melee -> hereda bleed/Trail.
  - Enganche en el arma: `AltFunctionUse`, `CanUseItem` (marca channel + pose Shoot en alt),
    `Shoot` (genera la carga una vez por canalizacion, suprime el slash normal; izq. return true).
- CRIMSON REQUIEM -> marca + detonacion. Cada golpe pone una MARCA en el enemigo; a las 5 marcas
  el requiem DETONA: `RequiemDetonation` (NUEVO), un estallido carmesi que golpea una vez a todo
  en el radio (ejecucion de grupo). Marcas guardadas en `BleedGlobalNPC` (RequiemMarks +
  RequiemMarkTimer) con decaimiento -- si dejas de golpear, se desvanecen (hay que "cantar" el
  requiem). Un dust de sigilo sobre el marcado avisa. Detonacion owner-only (multiplayer).
- Archivos: `Content/Projectiles/Warrior/SanguineCharge.cs`, `SanguineGuillotine.cs`,
  `RequiemDetonation.cs`, `Content/Items/Weapons/Warrior/SanguineCleaver.cs`,
  `Content/NPCs/BleedGlobalNPC.cs`, `Content/Globals/SwordIdentityGlobalItem.cs`,
  `docs/swordsman-weapons.md`, `tests/SwordChargeRequiemSourceSmokeTest.ps1`.
- Verificacion: compila 0/0, 0 avisos; suite 123/123. Sin probar en juego.
- Con esto TODAS las armas del arsenal del Espadachin juegan distinto: 7 estilos de tajo + 7
  identidades on-hit + 4 mecanicas a medida (onda del Titan, bone-spikes del Bonewarden, carga del
  Sanguine, marca/detona del Requiem). Unico 🔜 restante: el rastro de lava del Molten Gutripper
  (ahora solo aplica En Llamas) -- mejora futura opcional, no bloquea.

## 2026-07-16 - Rediseno de armas del Espadachin (tanda 3: proyectiles a medida + doc de diseno)

- DOC DE DISENO (`docs/swordsman-weapons.md`, NUEVO): la especificacion §13 del brief para las 18
  hojas -- por arma: concepto, inspiracion del NOMBRE, mecanica, particulas, sonido, diseno de
  sprite PNG con PALETA hex, y balance (fortaleza/debilidad). Marca que mecanicas ya estan
  codeadas (tandas 1-2) y cuales son solo diseno. Doble uso: es tambien el brief de arte, porque
  todas las espadas siguen con textura placeholder.
- PROYECTILES A MEDIDA (los dos mas autocontenidos de la tanda 3):
  - `TitanShockwave` (NUEVO): la mecanica propia del Titan's Gutcleaver. Al golpear, una onda baja
    rueda por el suelo desde el jugador (par izq/der), penetra todo, crece al avanzar. Se genera
    UNA por espadazo (no una por enemigo clipeado): el on-hit escanea si ya hay una onda joven
    (timeLeft>24) de este dueno antes de crear otra. Solo el dueno la genera (multijugador).
  - `BoneSpike` (NUEVO): la mecanica del Bonewarden Sabre. Al golpear, una pua de hueso erupciona
    en el enemigo y aguanta ~42t mordiendo un par de veces mas. Fija en su sitio, zona de negacion.
  - Ambos son proyectiles MELEE del jugador, asi que heredan gratis el sangrado + Rastro Carmesi
    por el pipeline (`WarriorBleedPlayer` / `SwordsmanPlayer.OnHitNPCWithProj`). Dibujados solo con
    dust (PreDraw=>false) hasta que exista el PNG real.
  - Conectados desde `SwordIdentityGlobalItem.OnHitNPC` (casos TitansGutcleaver / BonewardenSabre).
- Archivos: `Content/Projectiles/Warrior/TitanShockwave.cs`, `BoneSpike.cs`,
  `Content/Globals/SwordIdentityGlobalItem.cs`, `docs/swordsman-weapons.md`,
  `tests/SwordBespokeProjectileSourceSmokeTest.ps1`.
- Verificacion: compila 0/0, 0 avisos; suite 122/122. Sin probar en juego.
- PENDIENTE (resto de tanda 3): la CARGA del Sanguine Cleaver (mantener para liberar un corte) y
  la MARCA+DETONA del Crimson Requiem tocan el bucle de uso / estado por-enemigo; quedan para el
  siguiente pase. El resto del arsenal ya juega distinto (7 estilos + 7 on-hit + 2 a medida).

## 2026-07-16 - Los 4 paneles pasan a ser paginas de un solo menu (tecla M)

- Pedido: combinar Stats / Arbol de pasivas / Codice / Souls en una sola UI por paginas, para
  no tener que recordar cuatro teclas.
- DECISION DE ENFOQUE: se hizo como una CAPA por encima, no como una reescritura. Los cuatro
  paneles conservan intacto su dibujado, scroll y manejo de clics; el hub solo anade la tira de
  pestanas y la navegacion. Fusionarlos de verdad habria significado reescribir cuatro UIs
  grandes que no puedo probar -- justo donde romperia cosas.
- `EterniaHubUI` (NUEVO): tira de pestanas SOUL / STATS / PASSIVES / CODEX sobre el panel
  abierto. Clic cambia de pagina. Copia el patron de interaccion que ya usaba el Codice para
  sus filtros internos (hover -> mouseInterface, click -> mouseLeftRelease).
- Tecla nueva "Open Eternia Menu" (M por defecto): abre el hub en la ULTIMA pagina que usaste
  y lo cierra si ya estaba abierto. Las cuatro teclas viejas SIGUEN funcionando como atajo
  directo -- el hub es para no NECESITAR cuatro teclas, no para prohibirlas.
- La tira se ancla a la pagina MAS ALTA (1120x628) en vez de al panel abierto, para que no
  salte al cambiar de pestana. Una barra de navegacion que se mueve es peor que ninguna.
- `SoulUISystem.OpenSoulPanel()` (NUEVO): abrir el panel de Souls no es solo `Visible = true`,
  tambien hay que empujar su UIState o sale vacio. El hub enruta por ahi para no equivocarse.
- `EterniaUI.CloseAllMajorPanels()` (NUEVO) para que la tecla cierre el libro entero.
- LIMPIEZA: se quitaron 9 keybinds fantasma del perfil del owner, restos de sistemas ya
  borrados (Draw Cards, Card Slot 1-3, Open Soul UI, Open Stats UI, Toggle Stats Panel,
  Toggle Passive Tree, Open Passives UI). Con backup y validacion del JSON.
- Test nuevo `EterniaHubSourceSmokeTest`, incluida una asercion de que los paneles NO conozcan
  al hub: en cuanto el hub empiece a dibujar contenido de un panel, se pierde la seguridad de
  todo este enfoque.
- Verificacion: compila 0/0; suite 118/118.

## 2026-07-16 - Rediseno de armas del Espadachin (tanda 2: identidades ON-HIT)

- Encima de los estilos de proyectil (tanda 1), cada hoja gana lo que hace al GOLPEAR, en un
  `SwordIdentityGlobalItem` centralizado (ramifica por tipo de arma; AppliesToEntity solo a
  IBleedWeapon). Toda la tabla de identidades on-hit en un sitio, sin tocar archivos de arma.
- Identidades:
  - Hunter's Warblade: +20% dano a enemigos SANGRANDO (caza presa herida; base bajo a proposito).
  - Serrated Iron Blade: refresca el sangrado a 480t en cada mordida (la sierra no deja cerrar
    la herida) -> presion sostenida, corto alcance.
  - Corruptor's Ripper: Cursed Inferno junto al sangrado (la herida arde).
  - Molten Gutripper: En Llamas (acero al rojo).
  - Nullsteel Reaver: Ichor -baja defensa- (el vacio corroe la armadura).
  - Bloodletter Blade (SIGNATURE): +4 Rastro Carmesi por mordida (gateado: nada hasta ser Espadachin).
  - Exsanguinator (endgame): contra enemigo sangrando, drena +3 Rastro y +4 vida.
- Aplica al espadazo directo; el tajo conserva su bleed/Trail via SwordsmanPlayer.
- Verificacion: compila 0/0, 0 avisos; suite 121/121. Sin probar en juego.
- PENDIENTE (tanda 3): proyectiles a medida (onda del Titan, carga del Sanguine, bone-spikes del
  Bonewarden, marca+detona del Requiem) y el doc de sprites/paletas por arma.

## 2026-07-16 - Rediseno de armas del Espadachin (tanda 1: comportamiento del proyectil)

- Pedido: cada espada de sangrado con identidad propia; matar la sensacion de "mismo misil,
  otro color". Analisis: las 18 espadas NO tenian ni un hook propio -- todas lanzaban el mismo
  CrimsonSlash, cambiando solo SlashColor/SlashScale.
- Enfoque: en vez de 18 proyectiles clonados, UN proyectil inteligente que se comporta distinto
  segun el arma. `IBleedWeapon` gana un enum `SlashStyle` y una propiedad `Style`; `CrimsonSlash`
  ramifica en el estilo (captura estilo/color/escala UNA vez del arma que dispara).
- 7 comportamientos donde antes habia 1:
  - Straight  (referencia): recto, un par de enemigos.
  - Pierce    (Silverlight Rapier, Revenite Cleaver): atraviesa toda la linea.
  - Wide      (Dread Reaver, Sanguine Cleaver, Titan's Gutcleaver): media luna enorme y lenta
    que casi no viaja pero barre todo.
  - Homing    (Quicksilver Fang): curva suave hacia el enemigo sangrando mas cercano.
  - HomingAggressive (Chlorophyte Hemoblade, Exsanguinator): persigue fuerte a la presa herida.
  - Return    (Nullsteel Reaver): bumeran que atraviesa y vuelve.
  - Split     (Thornrender, Hallowed Bloodletter): estalla en 3 fragmentos al terminar
    (fragmentos marcados con ai[1]=1 para no dividirse infinitamente).
- Particulas por estilo (no genericas): niebla de sangre en la estela, spray grueso en los
  Wide, motes oscuros de vacio en el Return; estallido de sangre del color de la hoja al golpear.
- Multiplayer-safe: los fragmentos Split solo los crea el owner (Main.myPlayer); busqueda de
  objetivo con guardas contra criaturas/inmunes/NRE.
- Se CONSERVA todo: dano, useTime, rareza, recetas, nombres. Solo cambia el comportamiento.
- Test nuevo `SwordSlashStyleSourceSmokeTest`: fija que el sistema existe, que el proyectil
  ACTUA sobre cada estilo (no solo etiqueta), y que >=8 espadas divergen del tajo recto.
- Verificacion: compila 0/0, 0 avisos; suite 121/121. Sin probar en juego.
- PENDIENTE (tanda 2): identidades ON-HIT (Serrated re-sangra, Hunter +crit vs sangrando,
  Corruptor desgarra, Bloodletter banca Rastro, Molten deja lava, Nullsteel anula regen,
  Requiem marca+detona, Exsanguinator drena) y proyectiles a medida (onda del Titan, carga del
  Sanguine, bone-spikes del Bonewarden). Mas los sprites/paletas por arma.

## 2026-07-16 - Auditoria adversarial: 4 bugs confirmados, arreglados

- Se lanzo una revision multi-agente (6 dimensiones, cada hallazgo refutado adversarialmente)
  sobre los 69 archivos que cambiaron esta sesion. Confirmo 4 bugs que los 120 tests NO
  atrapaban (verifican estructura, no comportamiento). 3 los introduje yo esta sesion.
- BUG 4 [alto] Keystone de Sangrado DUPLICADO. `KeystonePlayer` ya aplicaba el keystone
  "Hemorrhagic Frenzy" (+20% melee, -10% velocidad). Al "reescribirlo" esta sesion anadi OTRO
  +20% en SwordsmanPlayer y cambie texto/costo, sin tocar KeystonePlayer -> daba +40% melee,
  -10% velocidad (que el texto ya no menciona) Y +25 de coste. Arreglo: quitado mi +20% de
  SwordsmanPlayer, quitada la penalizacion de velocidad de KeystonePlayer. Queda +20% melee
  (central) + 25 de coste (EffectiveCost), como dice el texto.
- BUG 3 [medio] Set Everflow MUERTO. El bonus se activaba con Overflow == 100 exacto, pero
  Overflow se pone a 100 en ItemCheck (despues de UpdateArmorSet) y decae 0.12/frame, asi que
  nunca vale 100 cuando el set lo lee -> el bonus nunca se aplicaba. Umbral bajado a 90%.
- BUG 2 [medio] 6 HUD de subclase sobre paneles. Mi split ShouldDrawPlayerUI ->
  ShouldDrawWorldOverlay se dejo GunnerUI, ArcherFocusUI, VirtuosoUI, EnergyHeatUI,
  StunnerChargeUI y FighterComboUI sin migrar -> se dibujaban encima del Codice/arbol.
  Migrados los 6.
- BUG 1 [alto, PRE-EXISTENTE] Rareza sin sincronizar en multijugador. El daño/defensa de
  elite se aplicaba en el servidor pero SendExtraAI/ReceiveExtraAI no lo mandaban, y el mod se
  salta SetDefaults en clientes -> online los enemigos de elite pegaban dano BASE y tenian
  defensa BASE (toda la mitad dano/defensa del sistema de rareza era inerte online). Arreglo:
  se envian damageMultiplier/defenseMultiplier y el cliente reaplica npc.damage/npc.defense con
  la misma formula que el servidor.
- Verificacion: compila 0/0, 0 avisos; suite 120/120. Los arreglos NO estan probados en juego
  (el de multijugador requiere una partida MP real).

## 2026-07-16 - El tajo de sangrado sale del CENTRO del jugador, no de los pies

- Sintoma (playtest): "el proyectil sale muy abajo".
- Causa: `ModifyShootStats` solo tocaba el dano, nunca la posicion, asi que el tajo salia de
  la posicion por defecto de Terraria para un espadazo -- baja en el cuerpo, cerca de los pies.
  Y CrimsonSlash vuela recto (sin gravedad), asi que si sale bajo va bajo todo el trayecto.
- Arreglo: se lanza desde `RotatedRelativePoint(MountedCenter)` (centro real del jugador,
  respeta gravedad invertida y monturas), empujado 24px hacia el apuntado para que emerja del
  filo. Se CONSERVA la direccion del velocity que Terraria ya calculo -> raton, gamepad y
  autoaim siguen apuntando bien; solo se movio el origen. `- (15,15)` centra el hitbox 30x30.
- Verificacion: compila 0/0, 0 avisos; suite 120/120. Matematica de coordenadas verificada a
  mano (no probado en juego).

## 2026-07-16 - Armadura de subclase: cobertura COMPLETA de las 12 jugables en HM

- Pedido: armaduras por subclase para que el crecimiento sea unico.
- ERROR MIO Y CORRECCION: primero hice 5 sets de Guerrero, sin acordarme de que en v1 solo hay
  3 subclases JUGABLES por clase (allowlist `V1VisibleAffinities`). Berserker, Stunner y Yoyo
  Master estan OCULTAS (afinidades Rage/Control/Precision no visibles), asi que su armadura
  seria craftable pero su bonus (gateado por subclase) nunca se activaria -> contenido muerto,
  una trampa. El usuario me lo recordo. Borre Warpath/Concussor/Whipcord.
- Al revisar cobertura descubri que las armaduras de las OTRAS clases YA existian y yo las habia
  clasificado mal: Prismatic ES Elementalista, Blightweave ES Cursed Mage. Asi que de las 12
  jugables solo faltaba UNA de verdad.
- Sets que quedan de esta sesion (2 nuevos utiles + 1 de Mago):
  - Ironknuckle (Peleador): +8 al tope de Combo y +2s de ventana (via Acc*).
  - Wardplate  (Guardian):  el Aura pega 25% mas fuerte y llega mas lejos (via Acc*).
  - Everflow   (Infinity Mage): con Overflow lleno, los hechizos cuestan 20% menos mana y
    pegan 12% mas (lee estado, gateado por IsActiveInfinityMage).
- RESULTADO: las 12 subclases jugables de v1 tienen ahora armadura de hardmode que potencia SU
  mecanica. Cobertura completa.
- Test nuevo `SubclassArmorSourceSmokeTest`: fija que las 12 JUGABLES (no las ocultas) tengan
  set, y que los sets que leen estado gateen por subclase.
- OJO (no tocado): `LichRegalia` es armadura de Nigromante, subclase OCULTA -> tambien es
  contenido muerto en v1, igual que lo eran mis 3 sets. Es contenido del owner, no lo borre;
  queda señalado por si quiere quitarlo o dejarlo pre-montado para cuando abra el Nigromante.
- Verificacion: compila 0/0; suite 120/120. Sin probar en juego.
- PENDIENTE: pre-HM por clase base (4 sets).

## 2026-07-16 - El arbol de Sangrado por fin alimenta al Rastro Carmesi

- Pedido: "crees que puedas mejorarlo? o variarlo mas?" sobre el arbol del Espadachin.
- CORRECCION DE UN DIAGNOSTICO MIO ERRONEO: primero dije que los 132 nodos del mod eran
  cadenas lineales sin bifurcaciones. Falso. El campo `RequiredPassive` de PassiveNode esta
  MUERTO (nadie lo lee); los prerequisitos se generan proceduralmente en `BuildTiers` /
  `TierSize`, y la rama Bleed sale con forma 1-2-1-1-3-1, o sea CON rombos. Yo grepee el
  campo equivocado.
- Lo que si era cierto: los rombos no son una decision, porque `GetPrerequisites` exige TODOS
  los nodos del nivel anterior. Se compran los 9 igual.
- PROBLEMA REAL Y MAS GRAVE: ninguno de los 9 nodos tocaba el Rastro Carmesi. El arbol se
  escribio antes que la mecanica y nunca se conectaron: todo era dano melee / critico / sangrado
  generico. La mecanica insignia de la subclase no tenia soporte en su propio arbol.
- Nodos nuevos al final de la rama (Bleed pasa de 9 a 12 nodos):
  - Blood Tithe   (coste 4, +12 afinidad): +2 Rastro por golpe sangrante.
  - Open Veins    (coste 4, +13 afinidad): el ingreso pasivo cuenta 2 enemigos mas.
  - Merciless     (coste 5, +14 afinidad): la Ejecucion Carmesi cuesta 10 menos.
- KEYSTONE "Hemorrhagic Frenzy": estaba MUERTO -- solo existia el texto que prometia
  "+20% dano melee, -10% velocidad de ataque", sin una sola linea que lo implementara.
  Ahora existe de verdad, y su precio cambio: -10% de velocidad de ataque significaba MENOS
  golpes y por tanto MENOS Rastro, o sea que el keystone saboteaba el recurso sobre el que se
  monta. El precio ahora lo paga el rematador: +25 al coste de la ejecucion.
- `SwordsmanSkillPlayer.EffectiveCost()` (nuevo): el coste deja de ser una constante. Merciless
  lo baja, el keystone lo sube, y la BARRA lo lee tambien, asi que la linea de disparo grabada
  en el medidor siempre marca el coste real en vez de un 50 fijo que ya no aplica.
- Verificacion: compila 0/0; suite 117/117.
- PENDIENTE (no hecho, decision del owner): que los rombos sean una ELECCION real exigiria
  cambiar `GetPrerequisites` a "cualquiera del nivel anterior", y eso reequilibra los 18
  arboles del mod a la vez, no solo el del Espadachin.

## 2026-07-16 - El Rastro Carmesi se carga con la SANGRE, no con los golpes

- Dos cambios pedidos en playtest, en este orden:
  1. "que solo gane cuando ya este sangrando el enemigo"
  2. "quiero q cada tick del sangrado cargue la barra"
- ANTES: 12 por primera sangre / 6 por mantener. Contradecia el credo del Espadachin
  ("open the wound, then bank the blood") y ademas castigaba la pelea para la que existe la
  tecnica: un jefe solo, siempre ya sangrando, siempre en la tarifa BAJA. Lo mas rentable era
  barrer enemigos nuevos y seguir de largo.
- AHORA hay dos fuentes:
  - Golpe a enemigo QUE YA SANGRA: +6 (+Milestones, x multiplicadores). El golpe que abre la
    herida no banca nada. Aplica igual al golpe directo y al proyectil.
  - INGRESO PASIVO: cada segundo, +1 por cada enemigo que siga sangrando POR TU herida
    (se usa el `BleedOwner` que ya existia, asi que en multijugador la sangre de otro Guerrero
    es su ingreso). La barra por fin se mueve mientras esquivas sin poder pegar.
- TOPE de 8 enemigos contados en el ingreso pasivo. No es paranoia: en el escalon HEMORRAGIA
  una sola pulsacion hace sangrar 28 bloques, asi que en un evento con 30+ enemigos serian
  +30/s -- la barra se llenaria mas rapido que el propio cooldown de la tecnica y quedaria
  reducida a un boton mantenido.
- Efecto neto: contra grupos carga MAS LENTO que antes (era ~5 golpes, ahora ~9); contra jefe
  carga alrededor del doble de rapido gracias al ingreso pasivo. Esa inversion era el objetivo.
- Tests: fijan que ambos hooks salgan antes de conceder si el objetivo no sangraba, que el
  bonus de primera sangre siga eliminado, que solo paguen tus propias heridas, y que el
  ingreso pasivo tenga tope.
- Verificacion: compila 0/0; suite 117/117.

## 2026-07-16 - Las 17 subclases tienen MEJORAS REALES por hito, no solo numeros

- Pedido: "hazlo con todos". La escalera anterior solo movia numeros; el Espadachin era el
  unico con una transformacion de verdad. Ahora todas cambian de COMPORTAMIENTO.
- GUERRERO
  - Peleador: la cadena deja de romperse entera. Plantera -> un fallo solo la parte a la mitad;
    Moon Lord -> pierde un tercio y al maximo la ventana deja de correr.
  - Guardian: Plantera -> devuelve el golpe COMPLETO (antes la mitad) y aturde; Moon Lord ->
    el contragolpe supera la herida (x1.5) y alcanza 60% mas lejos.
  - Berserker: el drenaje de vida del Overrage se reduce a la mitad (Plantera) y DESAPARECE
    (Moon Lord). Deja de ser una cuenta atras hacia tu propia muerte.
  - Stunner: el aturdimiento se CONTAGIA a los enemigos que rodean al objetivo, y dura mas.
- MAGO
  - Elementalista: cambiar de elemento cuesta la mitad (Plantera) y luego NADA (Moon Lord).
  - Cursed Mage: la explosion del Burst x1.5 y luego x2, con radio mucho mayor.
  - Nigromante: los muertos reclaman un tercio menos de vida, y luego casi la mitad.
  - Infinity Mage: la mitad del Overflow sobrevive al Overload y el bloqueo se parte por dos;
    en Moon Lord el deposito queda INTACTO y el Overload dura 50% mas.
  - Arcane Bard: la cancion se desvanece a la mitad de velocidad, y en el pico ya no baja.
- RANGER
  - Energy Gunner: el sobrecalentamiento libera al 60% (antes 30%) y en Moon Lord ya no
    bloquea: ventila solo y sigues disparando.
  - Arquero: un Perfect Shot deja media barra en pie (antes ~10), asi que los perfectos
    ENCADENAN; en Moon Lord un Legendary no cuesta nada.
  - Gunner: el doble de gracia antes de perder Momentum, y en Moon Lord la mitad superior
    nunca baja.
  - Virtuoso: las melodias duran 15s y luego 20s, y en Moon Lord una sola melodia da AMBOS
    refranes a la vez.
- SUMMONER
  - Domador: la Ferocidad se enfria a la mitad, y en Moon Lord nunca baja del 50%.
  - Advanced Summoner: la mitad del Command sobrevive a la orden y luego no cuesta nada.
  - Tech Summoner: los drones atacan mas rapido en Overdrive, y el pico de dano casi se dobla.
- El tier 1 queda INTACTO en todos los casos: el balance que se juega hoy no cambia hasta
  Plantera. Se verifico en los tres tests que fijaban el comportamiento base.
- Tres tests quedaron obsoletos porque fijaban el codigo literal (Focus = 10f, el 0.3f del
  overheat, el `ticksSinceHit > 30`). Se actualizaron para exigir el MISMO comportamiento base
  dentro de la expresion por tier, no para relajarlos.
- Verificacion: compila 0/0; suite 117/117.

## 2026-07-16 - TODAS las subclases escalan con los hitos, no solo el Espadachin

- Pedido: "puedes hacer lo mismo para las demas subclases que su mecanica igual mejore".
- Se evito el camino obvio (tocar 16 archivos de subclase, uno por uno, sin poder probarlos).
  En su lugar se aprovecho un canal que YA existia: cada subclase expone campos publicos `Acc*`
  que accesorios, armaduras y tonicos alimentan. Un solo sistema central puede alimentarlos
  igual, sin tocar la logica de ninguna subclase.
- `Content/Progression/MechanicTier.cs` (NUEVO): unica fuente de verdad de la escalera.
  Awakened (Muro) -> Deepened (Plantera) -> Perfected (Moon Lord). `Steps()` devuelve 0/1/2.
- `Content/Players/MechanicTierPlayer.cs` (NUEVO): en PostUpdateEquips (antes de que las
  subclases lean sus hooks en PostUpdate, igual que MechanicTonicPlayer) aplica curvas
  COMPARTIDAS para que ninguna subclase escale mas rapido que otra por accidente:
  recursos +20%/+40%, decaimiento a 85%/70%, dano de pago +10%/+20%, ventanas +1s/+2s.
  Con steps=0 hace `return` inmediato: el balance del tier 1 queda EXACTAMENTE igual que antes.
- Cubre 11 subclases (Espadachin, Peleador, Guardian, Elementalista, Nigromante, Energy Gunner,
  Arquero, Gunner, Domador, Advanced Summoner, Tech Summoner).
- PENDIENTE, y hay que decirlo claro: Berserker, Stunner, Yoyo Master, Cursed Mage,
  Infinity Mage, Arcane Bard y Virtuoso NO tienen campos `Acc*`, asi que todavia no escalan.
  Necesitan que se les anada el gancho primero.
- `SwordsmanSkillPlayer.CurrentTier()` ahora delega en `MechanicTier.Current()`: se elimina la
  segunda definicion de "nivel" que podia desincronizarse.
- El Eternal ahora da consejo de crecimiento a TODAS las subclases (antes solo al Espadachin),
  diciendo en que escalon estas y que trae el siguiente hito.
- Tests actualizados: dos aserciones quedaron obsoletas POR DISENO (ya no se exige
  `Array.Empty`, porque ahora todas crecen de verdad). La nueva verificacion es mas fuerte:
  exige que la promesa del Eternal este respaldada por al menos 20 boosts `Acc*` reales.
- Verificacion: compila 0/0; suite 117/117.

## 2026-07-16 - El Eternal ahora explica que tu mecanica SIGUE CRECIENDO

- Pedido: "me gustaria que el eternal el npc te diga como mejorar tu mecanica de subclase para
  que tengas la idea que tambien sube de nivel y mejora".
- Estado previo: "Read my soul" con el jugador ya promovido decia que subclase eres, que
  afinidad la sello, y acto seguido "A Soul Reforge would undo it". Un callejon sin salida: se
  lee como "esto ya esta terminado". Nada en el juego dice que la mecanica siga escalando.
- Ahora, al leer un alma promovida, el Eternal anade:
  1. "But {MECANICA} is not finished. Every point you feed {afinidad} deepens it, and what you
     wear can feed it further." -- usa la afinidad REAL que sello tu subclase y su valor actual.
  2. Pistas de los hitos del mundo que mejoran la mecanica, segun lo ya derrotado.
- `AwakeningCeremony.MechanicOf(subclase)` expuesto para nombrar la mecanica SIN duplicar la
  tabla de la ceremonia (una sola fuente de verdad).
- HONESTIDAD: `MechanicGrowthHints` solo devuelve pistas para el Espadachin, que es la unica
  subclase con mejoras por hito realmente implementadas (Plantera -> Hemorragia,
  Moon Lord -> Aniquilacion). Las demas devuelven vacio: prometer crecimiento no implementado
  seria peor que callar. El test verifica justo eso (exige `Array.Empty`).
- Verificacion: compila 0/0; suite 117/117.

## 2026-07-16 - La ceremonia del Muro ahora ENSENA la mecanica, no solo la nombra

- Pedido: "como el jugador se dara cuenta de la mecanica de la subclase... algo te diga su
  mecanica" al recibirla tras el Muro de Carne.
- Estado previo: la ceremonia YA nombraba la mecanica y daba una frase de sabor (Espadachin:
  "CRIMSON TRAIL" / "Open the wound, then bank the blood."). Evocador, pero no ensenaba NADA
  practico: ni que se llena con armas de filo, ni que se gasta con la tecla de skill.
- Ahora `Identity` devuelve una 4a pieza, `how`: una instruccion concreta por subclase (que la
  llena y que la gasta) para las 17. Ej. Espadachin: "Bleed foes with edge weapons to bank
  Crimson Trail, then press Q to execute everything bleeding nearby."
- `{KEY}` se sustituye por la tecla REALMENTE asignada en ese momento. Si esta sin bindear la
  linea lo dice: "the Class Skill key (UNBOUND - set it in Controls)" -- justo cuando importa,
  porque una tecla sin asignar hace que toda la mecanica parezca rota.
- El banner crecio de 152 a 200px de alto y de 260 a 420 ticks (7s) para que de tiempo a LEER,
  con la instruccion envuelta y centrada bajo el credo.
- Ademas se repite en el CHAT (`Main.NewText`): el banner se desvanece y el Muro muere en pleno
  caos, asi que es facilisimo perderse la unica explicacion del juego. En el chat se puede
  volver a leer cuando sea.
- Test: verifica que las 17 subclases tengan las 3 cadenas (mecanica + credo + instruccion),
  que se use la tecla real y no una letra fija, y que la leccion llegue al chat.
- Verificacion: compila 0/0; suite 117/117.

## 2026-07-16 - Los avisos de la tecnica pasan a INGLES

- Pedido: "el texto que sale de nadie sangra cambialo al ingles".
- Yo habia metido esos CombatText en espanol por inercia de como conversamos, pero el mod
  entero va en ingles (CRIMSON, EXECUTE!, SET KEY, MAX, PATH LOCKED). Se tradujeron TODOS, no
  solo el mencionado:
  EN ENFRIAMIENTO -> ON COOLDOWN; RASTRO x/50 -> CRIMSON x/50; NADIE SANGRA -> NOTHING BLEEDING;
  NADIE CERCA -> NOTHING IN RANGE; !EJECUCION CARMESI! -> CRIMSON EXECUTION!;
  !ANIQUILACION! xN -> ANNIHILATION xN; ANIQUILADO -> ANNIHILATED.
- Beneficio extra: desaparecen los acentos, que dependian de que la fuente los soportara.
- Test: el smoke test del Crimson Trail ahora rechaza cualquier caracter no-ASCII en
  SwordsmanSkillPlayer, para que no vuelva a colarse texto en espanol.
  NOTA: la primera version listaba las vocales acentuadas literalmente y el propio .ps1 se
  corrompio (se guarda UTF-8 pero Windows PowerShell 5.1 lo lee como ANSI) rompiendo el parser.
  Por eso la regla se expresa como rango ASCII y los tests se mantienen en ASCII puro.

## 2026-07-16 - Las barras de recurso ya no imprimen la tecla

- Pedido: "quitale la q porque alguien mas le puede cambiar la tecla a otra y ya no ser la
  misma".
- La barra del Espadachin ya leia la tecla REAL (`GetAssignedKeys()`), asi que no mentia. Pero
  el pedido destapo algo peor: `SubclassResourceUI` SI tenia la Q hardcodeada para las otras
  subclases ("Q: ROAR", "Q: OVERDRIVE", "Q: OVERCLOCK", "Q: OVERLOAD"). Esas si se quedaban
  desactualizadas al rebindear.
- Decision: NINGUNA barra imprime teclas. El lado derecho muestra siempre TU numero de recurso,
  que ademas es mas util. El estado "listo" ya se comunica de sobra con la linea de disparo
  pulsando, el glow y el color caliente.
- `readyPrompt` (string) se reemplazo por `warning` (string, normalmente null) en
  `DrawFloatingResourceBar`; en `SubclassResourceUI` el out-param paso de `string readyPrompt`
  a `bool hasTechnique` (solo servia como bandera de "tiene tecnica activable"; el nombre de la
  habilidad NUNCA se llegaba a mostrar porque el codigo hacia Split(':')[0]).
- Se conserva un unico caso: si la tecla de skill esta SIN ASIGNAR, la barra dice "SET KEY",
  porque eso es un estado roto de verdad y si no el jugador no tiene forma de enterarse.
- Test nuevo en `SubclassResourceUISourceSmokeTest`: barre Content/UI y prohibe teclas
  hardcodeadas. Cazo una tercera que se me habia pasado. Nota: la primera version de la regex
  daba falso positivo con `"RAGE: {valor}"`; se apreto a 1-2 caracteres, que es lo que
  distingue un nombre de tecla de una etiqueta.
- Verificacion: compila 0/0; suite 117/117.

## 2026-07-16 - El sangrado ahora prende en TODO, gusanos mecanicos incluidos

- Pedido: "quiero que el sangrado del Espadachin se le pueda aplicar a todos y tambien al
  gusano mecanico" (The Destroyer).
- Eran DOS causas distintas, y los jefes-gusano caian en las dos a la vez:
  1. INMUNIDAD A BUFFS: vanilla marca bastantes NPCs como inmunes, y `NPC.AddBuff` respeta
     `buffImmune`, asi que el AddBuff se descartaba en silencio.
  2. VIDA COMPARTIDA (realLife): los segmentos de un gusano comparten una sola reserva de vida
     a traves de `npc.realLife`. Al sangrar solo el segmento que golpeabas, el DoT corria contra
     la vida de bookkeeping del segmento y la reserva REAL no se tocaba -> The Destroyer parecia
     totalmente inmune aunque el debuff si estuviera puesto.
- `WarriorBleedPlayer.ApplyBleed` ahora: limpia `buffImmune` del debuff antes de aplicarlo
  (nada resiste la herida de un Guerrero) y ademas hiere al segmento duenno de la vida
  (`Main.npc[target.realLife]`), asi que los gusanos sangran de verdad.
- Tests: fijan las dos causas por separado (realLife + buffImmune) y ademas vigilan que nadie
  reintroduzca una exclusion de jefes dentro del DoT.
- OJO en playtest: contra gusanos ahora pueden sangrar varios segmentos A LA VEZ mas la cabeza;
  si el DoT se siente excesivo contra The Destroyer, ahi esta la razon.
- Verificacion: compila 0/0; suite 117/117.

## 2026-07-16 - Radios de la Ejecucion Carmesi subidos (playtest, 3 pasadas, todas al alza)

- Playtest: 8 bloques se sentia apretado, 12 y 14 seguian quedandose cortos. Tres peticiones
  seguidas de mas radio.
- LECCION DE DISENO: mi premisa inicial estaba mal. Baje el radio de 16 a 8 buscando "identidad
  melee" (obligar a meterse), pero el owner NO juega esta tecnica asi: la usa como herramienta
  de control de grupos. El escalon base quedo POR ENCIMA del 16 original.
- Valores finales: FINISHER 20 bloques (320px), HEMORRAGIA 28 (448px), ANIQUILACION 40 (640px).
  Paso parejo de ~x1.4.
- 40 bloques es el techo practico: mas alla los objetivos ya estan fuera de pantalla.
- Verificacion: compila 0/0; suite 117/117.

## 2026-07-16 - La Ejecucion Carmesi ahora ESCALA hasta el poder de late game

- Pedido: "quiero que en un futuro ya en late game aplique sangrado a todos y con el ejecutar
  mate a todos dentro de una zona, quiero que se sienta ese poder".
- Correccion del owner: el Espadachin solo existe DESPUES del Muro de Carne, asi que la escalera
  va entera dentro de hardmode (ver decision-log).
- `SwordsmanSkillPlayer` reescrito con 3 escalones:
  1. FINISHER (Muro)     radio 8 bloques. Solo remata lo que tu hiciste sangrar.
  2. HEMORRAGIA (Plantera) radio 12. La ejecucion aplica sangrado a TODA la zona ella misma.
  3. ANIQUILACION (Moon Lord) radio 20. Lo que quede bajo 25%+3%/SoulTier de vida MUERE al
     instante (hasta 40% ascendido al maximo).
- Jefes EXENTOS del instant-kill (`IsBossLike`): reciben la rafaga pero la pelea sigue siendo
  pelea. Sin esto la tecla borraba a Prototype-01 y a todos los jefes vanilla.
- El instant-kill pasa por `SimpleStrikeNPC` con dano suficiente en vez de poner life=0, para
  que loot, credito de kill y sincronizacion multijugador se comporten.
- Feedback por escalon: el golpe de camara crece con el tier, la rafaga de sangre pasa de 32 a
  48 dust al aniquilar, texto "ANIQUILADO" por enemigo y "!ANIQUILACION! xN" sobre el jugador.
  El aviso de fallo tambien cambia: "NADIE SANGRA" en tier 1, "NADIE CERCA" de tier 2 en
  adelante (porque ya no necesitas haberlos hecho sangrar).
- Tests: la escalera, que el radio CREZCA por escalon, que la hemorragia aplique sangrado, y
  sobre todo que el instant-kill exente jefes.
- Verificacion: compila 0/0; suite 117/117.

## 2026-07-16 - BUG GRAVE: la tecla de skill NUNCA funciono en NINGUNA subclase

- Sintoma: "le pico a la q y no hace nada" con la barra al 100. Ni sonido ni texto: NADA.
- Se descartaron una por una: keybind (confirmado "Eternia/Class Skill": ["Q"] en el perfil
  Custom activo), build stale (se extrajo el Eternia.dll de dentro del .tmod y SI tenia el
  codigo nuevo), mod duplicado (Eternia2 esta activo pero no contiene nada del Espadachin),
  volumen y ShowItemText (ok).
- CAUSA RAIZ: `EterniaPlayer.PreUpdate()` pone `ActiveSoul = SoulId.None` cada frame, y el
  accesorio de Soul lo re-activa en `UpdateEquips`. Terraria corre `ProcessTriggers` (el input
  de teclas) ENTRE esos dos. Asi que al picar la tecla, `ActiveSoul` valia None, todos los
  `IsActive<Subclase>()` devolvian false y el skill hacia `return` en su PRIMERA linea, antes
  de poder emitir ningun aviso. La barra en cambio se dibuja en la fase de draw, ya con el Soul
  activo -> se veia perfecta al 100. Es el MISMO bug de fase que el de ResetEffects (2026-07-16),
  pero en otro hook, y afectaba a las 12 subclases, no solo al Espadachin.
- Arreglo (central, no parche por subclase): `EterniaPlayer` toma una INSTANTANEA del Soul ya
  confirmado en `PostUpdateEquips` (`InputSoul`, capturada antes de cualquier early return y
  para todos los jugadores) y expone versiones a prueba de fase:
  `EffectiveSoul` (valor vivo si existe, si no el ultimo confirmado), `HasClassSoulNow` y
  `HasAnySoulNow`. Los 42 sitios de gating pasaron a usarlas. Solo difieren del valor crudo
  dentro de la ventana pre-equips donde el crudo esta espuriamente en None, asi que son
  estrictamente mas correctas en todas partes.
- Test nuevo `SoulInputTimingSourceSmokeTest`: exige la instantanea, que se tome en
  PostUpdateEquips antes de cualquier return, y BARRE todo Content/ para que ningun archivo
  vuelva a gatear con el `soul.HasClassSoul` / `soul.ActiveSoul ==` crudo.
- Verificacion: compila 0/0; suite 117/117.

## 2026-07-16 - La Q del Espadachin ya nunca se siente muerta (playtest)

- Sintoma: "le pico a la q y no hace nadaaa". La captura mostraba la tecla SI bindeada y la
  barra con relleno -> el keybind no era el problema.
- Causa real: la tecnica tenia requisitos INVISIBLES (>=50 Rastro Y enemigos ya sangrando en
  rango de 260) y el unico aviso al fallar era un CombatText diminuto, invisible en combate.
  El jugador leia "la tecla no hace nada".
- Decision del owner: MANTENER la tecnica como finisher (solo remata enemigos sangrando), pero
  con aviso grande + sonido. No se convierte en AoE ni en dash.
- `SwordsmanSkillPlayer` reescrito:
  - Cada rama fallida ANUNCIA el motivo con CombatText dramatic (grande) + sonido:
    "EN ENFRIAMIENTO" (MenuTick), "RASTRO x/50" (MenuClose), "NADIE SANGRA" (MenuClose).
  - BUGFIX: antes hacia `TrySpend(50)` ANTES de saber si habia objetivo, asi que un press
    a destiempo QUEMABA 50 de Rastro sin efecto. Ahora `CountBleedingInRange()` valida primero
    y solo gasta si de verdad va a ejecutar.
  - Al ejecutar: "!EJECUCION CARMESI!" + PunchCameraModifier (golpe de camara, 14 frames) +
    estallido de sangre subido de 18 a 32 dust con velocidad y escala mayores, y el "EXECUTE!"
    por enemigo ahora es dramatic.
- `EterniaUI.DrawFloatingResourceBar` acepta `thresholdPercent`: dibuja la LINEA DE DISPARO
  grabada en el recipiente (el 50% = el costo). Tenue mientras no llegas, pulso brillante en
  cuanto la sangre la pasa -> el costo es legible de un vistazo en vez de un numero oculto.
- Tests: `CrimsonTrailSourceSmokeTest` fija las 3 ramas de aviso, el sonido, el texto dramatic
  y (por indice) que la validacion de objetivo ocurra ANTES del TrySpend.
- Verificacion: compila 0/0; suite 116/116. Falta confirmacion en juego.

## 2026-07-16 - Barra del Espadachin -> tema de SANGRE + tecla real en el prompt

- Pedido: darle "mas interfaz como de sangre haciendo alusion" al fantasy de sangrado del
  Espadachin (el medidor segmentado generico no evocaba nada).
- `EterniaUI.DrawFloatingResourceBar` ahora acepta `bloodTheme` (opt-in). Con el, dibuja
  `DrawBloodGauge`: recipiente coagulado, sangre arterial con gradiente vertical (coagulo abajo,
  cuerpo, banda brillante bajo la superficie), superficie humeda que ONDEA (meniscus por columnas),
  borde de nivel que TIEMBLA, y GOTAS que gotean del nivel (cada una con su fase, mas cuando esta
  ready). Todo animado por `Main.GlobalTimeWrappedHourly` (sin RNG por frame -> suave y net-safe).
  Las otras 11 subclases siguen con el medidor segmentado (no pasan `bloodTheme`).
- `CrimsonTrailUI` pasa `bloodTheme: true` y ademas muestra la TECLA REAL asignada
  (`SkillKey.GetAssignedKeys()`) en vez de un "Q" hardcodeado; si esta sin bindear muestra
  "SET KEY". Esto ataca la queja de "pico Q y no hace nada": tModLoader NO fuerza el default de
  una tecla de mod sobre un perfil de controles existente, asi que suele quedar sin asignar, y
  ahora la barra lo dice en pantalla.
- Verificacion: compila 0/0; suite 116/116. Falta feedback visual en juego (captura).

## 2026-07-16 - Barra de recurso -> MEDIDOR segmentado compacto (una sola fila)

- Pedido: que la barra no se vea como "una simple barra que se llena" y que ocupe poco para no
  molestar visualmente.
- `EterniaUI.DrawFloatingResourceBar` rediseñado: de barra plana 118x12 con label arriba + pill
  abajo (3 filas) -> un MEDIDOR SEGMENTADO (13 celdas con separacion) de 78x6 en UNA sola fila:
  `LABEL  [gauge]  valor/Q`. Lee como medidor de energia de un juego de accion, no como progreso.
  Relleno parcial suave entre celdas, borde de fuga brillante, gloss superior, y glow + pulso
  cuando esta ready/full. El label va a la izquierda en gris tenue (no grita); a la derecha el
  valor, o la tecla de accion (ej "Q") pulsando cuando esta listo.
- Mucho mas compacto verticalmente (una fila ~10px vs tres filas ~44px). Sirve a TODAS las
  subclases (comparten el helper).
- Verificacion: compila 0/0; suite 116/116.

## 2026-07-16 - BUG GRAVE (playtest): el recurso de subclase se borraba cada frame

- Reporte (Espadachin): "el Crimson Trail se mantiene en 0, sube poquito al pegar y se resetea".
- CAUSA RAIZ (afectaba a 12 subclases): cada player de recurso hacia `Resource = 0` dentro de
  `ResetEffects` si `!IsActive<Subclass>()`. Pero `ResetEffects` corre AL PRINCIPIO del frame,
  ANTES de que el accesorio de la Soul de clase re-active la Soul (eso pasa en UpdateEquips). Asi
  que `IsActive...()` leia false un instante CADA frame -> borraba el recurso justo despues de
  ganarlo. El recurso ganado a mitad de frame (on-hit) se perdia al frame siguiente.
- Por que no se habia visto: el usuario es el PRIMER playtester que usa a fondo un recurso de
  subclase. El Crimson Trail es el mas obvio porque es puramente acumulativo (no regenera ni
  decae), asi que el borrado era flagrante. Los demas (Momentum, Heat, Focus, Ferocidad, Combo,
  PowerCore, Command, Rage, Charge, Crescendo, Overflow, precisionStacks) tenian el mismo bug pero
  mas disimulado.
- FIX (12 players): mover el borrado "si no es la subclase" de ResetEffects a PostUpdate (hook
  tardio, cuando la Soul ya esta activa y IsActive es fiable). Los resets de campos Acc* se quedan
  en ResetEffects (esos SI deben correr siempre). Players: Crimson(Swordsman), Gunner,
  EnergyShooter, Archer, TechSummoner, AdvancedSummoner, Fighter, BeastTamer, ArcaneBard, Berserker,
  InfinityMage, Stunner, YoyoMaster. Guardian no aplica (no tiene recurso acumulable).
- Tests actualizados (anclaban la estructura buggy): CrimsonTrail (permite PostUpdate que limpia,
  no que regenere) y SubclassRuntimeGating (el gate del recurso se comprueba en PostUpdate, no en
  ResetEffects).
- Verificacion: compila 0/0; suite 116/116.

## 2026-07-16 - PLAYTEST: la barra de recurso de subclase no se veia + Q sin feedback

- Reporte (Espadachin, ya promovido): "no veo ninguna barra ni que la Q haga algo".
- Diagnostico: (1) `DrawFloatingResourceBar` se DESVANECIA a 0 recurso -> un Espadachin nuevo con 0
  Trail no veia NADA, asi que ni sabia que la mecanica existia. (2) La Q (SwordsmanSkillPlayer)
  hacia `return` silencioso si Trail<50 o si no habia enemigos sangrando -> "no hace nada".
  El sangrado y la ganancia de Trail SI funcionan (verificado); era puro problema de UX/descubrimiento.
- Fix 1 (universal): `DrawFloatingResourceBar` tiene un `alwaysShow`. CrimsonTrailUI y
  SubclassResourceUI lo pasan `true` -> la barra se ve SIEMPRE que esa subclase esta activa, aunque
  el recurso este a 0. Arregla la descubribilidad de TODAS las barras (Crimson Trail, Momentum,
  Temperatura, Concentracion, Ferocidad, Power Core...).
- Fix 2: la Q ahora da FEEDBACK: "Crimson Trail 12/50" si te falta recurso, y "No bleeding enemies"
  si disparas sin nada sangrando cerca. Ya no es una tecla muerta.
- Verificacion: compila 0/0; suite 116/116.
- Nota: si tras esto el usuario SIGUE sin ver la barra siendo Espadachin, entonces IsActiveSwordsman
  es false (Soul de Guerrero no equipada) -> siguiente cosa a revisar.

## 2026-07-16 - PLAYTEST: nerf a los stats (daban demasiado poder muy pronto)

- Reporte del usuario (Espadachin nivel 19, solo jefes): 38 Power = +11.4% daño, y se compone con
  armadura + substats -> demasiado poder para lo poco jugado. "Que las stats sean menores".
- Nerf a los valores POR PUNTO (enfocado al dano, dejando supervivencia casi igual):
  - Power: 0.003f -> 0.0015f  (+0.3% -> +0.15% dano por punto). 38 pts: +11.4% -> +5.7%.
  - Precision: 0.15f -> 0.1f  (+0.15% -> +0.1% crit por punto).
  - Vitality DR: 0.001f -> 0.0005f  (+0.1% -> +0.05% reduccion por punto). El +3 HP se mantiene.
  - Agility y Focus sin tocar.
- Se cambio en los TRES sitios que deben cuadrar: `EterniaStatsPlayer` (aplicacion), `StatsUI`
  (descripcion por-punto + `CurrentEffect` totales) y el test `StatsPanelClarity` (que ancla que el
  panel no mienta respecto al codigo). No se toco StatPointsPerLevel (3) ni la curva de XP -- el
  usuario pidio stats menores, no menos puntos; queda como opcion si sigue sintiendo que sube rapido.
- Verificacion: compila 0/0; suite 116/116.

## 2026-07-16 - Iconos de DEBUFF sobre los enemigos

- Pedido: mostrar visualmente cuando un enemigo tiene un debuff, "como el cuadrito de tus buffs".
- `EnemyDebuffDisplayGlobalNPC` (GlobalNPC.PostDraw): dibuja los DEBUFFS activos del enemigo como
  iconos pequeños en fila sobre su cabeza -- el icono real del buff (`TextureAssets.Buff[type]`),
  sobre un cuadrado oscuro con subrayado rojo (= "daño, sobre el enemigo"). Funciona con cualquier
  debuff, vanilla o del mod (bleed, veneno, on-fire...).
- Solo se muestran DEBUFFS (`Main.debuff[type]`), asi los buffs propios de un enemigo no ensucian.
  Se salta critters/friendly/townNPC/muertos. Capado a 6 iconos. Colocado por encima de la insignia
  de rareza que ya dibuja EterniaGlobalNPC, para que no se pisen.
- Verificacion: compila 0/0; suite 116/116 (test nuevo EnemyDebuffDisplay).
- Pendientes/riesgos: la posicion vertical (-30-cell sobre el sprite) es a ojo; en enemigos muy
  altos o con badge de rareza grande podria acercarse. Sin ModConfig para desactivarlo (el usuario
  declino ModConfig).

## 2026-07-16 - Minerales de HARDMODE (3) + su equipo completo

- Pedido: minerales para hardmode, y armas/armaduras/accesorios de subclase pre-HM y HM.
  IMPORTANTE (verificado antes de construir): los accesorios (45), sets de armadura (19 -> ahora 25)
  y armas (209) de subclase YA EXISTEN. No se duplico nada. Lo NUEVO son los minerales HM + su gear.
- 3 minerales de hardmode, continuando la escalera de alma:
  - **Wraithite** (pico Molten 100, look Palladium) -> caverna.
  - **Aetherium** (pico Mythril/Oricalco 150, look Orichalcum) -> caverna profunda.
  - **Nullsteel** (pico Pickaxe Axe 200, look Titanium) -> cerca del inframundo. Tope de la escalera.
  - Barras: 4-5 mena, se funden en `TileID.AdamantiteForge`.
- WORLDGEN CLAVE: los HM NO se generan al crear el mundo -> se siembran cuando cae el MURO DE CARNE
  (`HardmodeOreTriggerNPC.OnKill` -> `EterniaOreGeneration.SeedHardmodeOres`), igual que
  Cobalt/Mythril/Adamantite vanilla. Server/SP only. Guardado con un flag de mundo persistido
  (`HardmodeOresSeeded` en SaveWorldData) para que re-matar el Muro no re-siembre. En MP hace
  `SendData(WorldData)` para reenganchar clientes.
- EQUIPO (mismo lote):
  - 3 sets de armadura class-agnostic (SoulMetalArmor, bonus por tu Soul): Wraithite (39 def, +16%),
    Aetherium (46 def, +22%/+6crit), Nullsteel (58 def, +30%/+10crit). Recetas en Yunque Mithril.
  - 4 armas de Nullsteel (tope), una por clase: Reaver (melee 62, IBleedWeapon con bleed 30 -- el
    mas alto del mod), Repeater (ranged 46), Scepter (magic 52), Lash (summon 40). Ungated.
- Verificacion: compila 0/0; suite 115/115 (test EterniaOres ampliado con toda la parte HM).
  RECORDATORIO hjson: la forma inline `Key: { A: x, B: y }` es MALFORMADA en Hjson (rompio el parse
  una vez); las entradas deben ser multilinea.
- Pendientes/riesgos: balance a ojo; los HM solo aparecen tras romper el Muro en el mundo (los ya
  existentes en hardmode NO los tendran hasta... realmente no apareceran nunca si ya se rompio el
  Muro antes de este update -> son para mundos que entren a HM de ahora en adelante).

## 2026-07-16 - Armas de Revenite: el mineral top pasa a ser un peldaño COMPLETO

- Pedido: "haz una modificacion en la escalera de progresion y agrega armas de eso tambien".
- DECISION IMPORTANTE (y su porque): NO se cambiaron las recetas existentes para exigir minerales
  propios. Seria la "modificacion de escalera" mas obvia, pero ROMPERIA la partida en curso del
  usuario: su mundo NO tiene los minerales (el worldgen solo corre en mundos nuevos), asi que se
  quedaria sin poder craftear nada del mod. Se añaden como VIA PARALELA.
- La modificacion real de la escalera: el tier Revenite (el mineral mas profundo, pico de Demonita)
  pasa de dar solo armadura a ser un PELDAÑO COMPLETO -> armadura + 1 arma POR CLASE, en el rung
  pre-Molten. Asi el mineral top merece la pena para cualquier clase, no solo para los que usan
  armadura.
- 4 armas nuevas (ungated a proposito: son equipo PRE-Muro de Carne, tienen que funcionar antes de
  que exista una subclase):
  - **Revenite Cleaver** (Warrior, melee 25) -- `IBleedWeapon` con BleedChance 22, LA MAS ALTA de
    pre-hardmode (vanilla top es 18 en Death Sickle). Su identidad: pega algo menos que el Molten
    Gutripper (27) pero abre heridas como nada. Recibe el CrimsonSlash automaticamente.
  - **Revenite Longbow** (Ranger, ranged 19).
  - **Revenite Scepter** (Mage, magic 21).
  - **Revenite Lash** (Summoner, summon 16) -- reusa el whip projectile base (ungated).
- Se descarto hacer 12 armas (3 tiers x 4 clases): duplicaria la escalera que ya existe y el mod ya
  sufre de mucho contenido sin balancear. Soulstone/Animite ya tienen la armadura como sink.
- Verificacion: compila 0/0; suite 115/115 (test EterniaOres ampliado: 1 arma por clase, forjada en
  Revenite, y que la del Warrior lleve bleed).
- Pendientes/riesgos: daños a ojo (25/19/21/16) -- se colocaron por debajo del techo de hellstone,
  pero SIN probar. Si el usuario quiere, se pueden añadir tambien armas de Soulstone/Animite.

## 2026-07-16 - SISTEMA DE SUBSTATS (afijos) en armas -- RPG loot

- Pedido: "que las substats que salen al crear un arma haya mas y tenga un sistema". Se confirmo que
  NO habia nada propio (lo que se veia eran los PREFIJOS VANILLA). Se ofrecio A (mas prefijos
  vanilla) vs B (sistema de afijos RPG propio); el usuario eligio B.
- Diseño: cada arma que crafteas/compras/encuentras ROLEA UNA RAREZA, y la rareza decide CUANTAS
  substats trae (no cuan grandes) -> una Legendary es categoricamente mejor, no una Common con
  suerte. Misma escala Common->Nightmare que las rarezas de enemigos, con los MISMOS colores, para
  que la escala se lea igual en todo el mod.
  - Odds: Common 55% | Uncommon 22% | Rare 12% | SuperRare 6% | Legendary 3% | Mythic 1.4% |
    Ancient 0.5% | Nightmare 0.1%.
  - Nº de substats: Common 0 (queda como un arma vanilla normal, sin ruido en el tooltip),
    Uncommon 1, Rare/SuperRare 2, Legendary 3, Mythic 4, Ancient 5, Nightmare 6.
  - 6 afijos: dano %, crit %, penetracion de armadura, velocidad de ataque %, retroceso %,
    velocidad de movimiento % (al empuñar). Sin repetidos en la misma arma.
- Se aplica tambien a armas VANILLA (es un overhaul: una Terra Blade puede salir Legendary).
- Archivos: `Content/Affixes/AffixTable.cs` (enums, odds, rangos, roll, nombres/colores) y
  `Content/Globals/EterniaAffixGlobalItem.cs`.
- Detalles tecnicos que importan:
  - `AppliesToEntity` limita la instancia a ARMAS de verdad (no herramientas/accesorios/apilables)
    -> no paga memoria por cada item del mundo.
  - Rolea en `OnCreated` (craft/compra/bolsas) y `OnSpawn` (drops), con guarda de una sola vez.
  - `Clone` override OBLIGATORIO: la lista de afijos es un tipo referencia; sin el, las copias
    comparten o pierden su tirada.
  - `SaveData`/`LoadData` (persiste con el item) y `NetSend`/`NetReceive` (o un cliente MP veria
    un arma distinta).
  - Efectos por hooks propios del arma: ModifyWeaponDamage/Crit/Knockback, UseSpeedMultiplier, y
    HoldItem para penetracion + movimiento (solo con el arma en mano).
- Verificacion: compila 0/0; suite 115/115 (test nuevo WeaponAffixes).
- Pendientes/riesgos: SIN probar en juego. Rangos y odds a ojo. Los prefijos VANILLA siguen
  existiendo encima (se apilan) -- si se siente excesivo, es lo primero a mirar.

## 2026-07-16 - Primeros MINERALES propios (3, tier temprano) + worldgen

- Objetivo: el mod NO tenia ningun tile/mineral/bioma (cero worldgen; solo sembraba loot en cofres
  vanilla). Y el playtest destapo el hueco: la unica armadura de Guerrero pre-hardmode pide 14-20
  barras de HELLSTONE -> entre el inicio y el Infierno, Eternia no daba NADA propio.
- 3 minerales de alma (lore: la civilizacion antigua que construyo los Prototype), escalonados por
  PODER DE PICO para formar una escalera real:
  - **Soulstone** - subterraneo, comun. Pico 40 (Hierro+). 3 mena -> 1 barra.
  - **Animite** - caverna, medio. Pico 55 (Oro+). 4 mena -> 1 barra.
  - **Revenite** - caverna profunda, raro. Pico 65 (Demonita+). 5 mena -> 1 barra. Ultimo paso
    antes de Hellstone.
- Archivos: Content/Tiles/Ores/ (base `EterniaOreTile` + 3), Content/Items/Placeable/ (base
  `EterniaOreItem` + 3 menas), Content/Items/Materials/ (3 barras), Content/Systems/
  `EterniaOreGeneration.cs` (PassLegacy insertado tras "Shinies", TileRunner por capas, escalado
  por tamaño de mundo). Localizados items + MapEntry de los tiles.
- Arte PLACEHOLDER: cada tile/mena/barra toma prestado el sprite de un mineral HARDMODE vanilla
  (Cobalt/Mythril/Adamantite) A PROPOSITO -> el jugador no los confunde con nada que vea en
  pre-hardmode. Cuando haya arte, quitar el `Texture =>` y poner el .png al lado.
- EQUIPO (mismo lote): 3 sets de armadura, uno por mineral -> ESTO es lo que tapa el hueco.
  - Diseño clave: son CLASS-AGNOSTIC (`SoulMetalArmor`). El metal "responde a tu Soul": el set bonus
    potencia la DamageClass de tu alma activa (reusa `SoulAscensionPlayer.ClassOf`). Asi 3 sets
    cubren las 4 clases en vez de necesitar 12.
  - Soulstone (10 def, look Plata): +6% dano de tu clase.
  - Animite (16 def, look Oro): +10% dano de tu clase, +2 def.
  - Revenite (22 def, look Shadow): +14% dano y +5% crit de tu clase, +4 def. Ultimo antes de Molten.
  - Piezas sueltas dan crit / dano / velocidad genericos. Recetas en Yunque.
- Verificacion: compila 0/0; suite 114/114 (test EterniaOres cubre menas, barras, worldgen Y que
  cada barra tenga equipo -- para no repetir la trampa del SoulAlloy).
- PENDIENTES/RIESGOS:
  - **Solo aparecen en MUNDOS NUEVOS** (el worldgen corre al crear el mundo).
  - El override `Texture => "Terraria/Images/Tiles_X"` es el punto fragil: si el mod fallara al
    cargar, es lo primero a revisar.
  - Balance sin probar (defensas, % de los set bonus, densidad de vetas).

## 2026-07-16 - PRIMER FIX DE PLAYTEST: jefes tempranos imposibles + beam inutil

- Reporte del usuario (jugando de Guerrero contra el Rey Slime): "en rareza legendaria solo le
  quitaba 1 con el proyectil y no podia acercarme". Ademas: invoco 4 slimes -> 2 Legendary, 1
  SuperRare, 1 Mythic; NINGUNO comun ni raro.
- Diagnostico (reproducido con numeros): un Rey Slime Legendary salia nivel ~60 ->
  `defensa = 10*1.5 + 60/3 = 35` y `dano = 40*1.5 + 60/2 = 90`. Terraria resta defensa/2 a CADA
  golpe: el beam (9) -> clampeado a 1; la espada (20) -> 3. Y 90 de dano mata en 2 golpes a un
  personaje temprano. Era matematicamente imposible, no fallo del jugador.
- CAUSA RAIZ: el nivel del enemigo salia SOLO de la rareza (20-100 para jefes), sin ninguna
  relacion con el progreso del mundo. El PRIMER jefe del juego roleaba nivel 50-70.
- FIX 1 - `EterniaGlobalItem.BeamDamageFactor` 0.45f -> 1f: el beam de las espadas de sangrado hace
  el dano COMPLETO. Un beam a la mitad se clampea a 1 en cuanto el objetivo tiene defensa real, o
  sea, la opcion a distancia era inservible. Se mantiene la constante como unico knob de tuning.
- FIX 2 - `BossLevelProgressionScale()`: el nivel roleado de un JEFE se escala por progreso del
  mundo (x0.2 pre-Hardmode, x0.6 Hardmode, x1.0 post-Moon Lord). Un Legendary KS pasa de nivel ~60
  a ~12 -> defensa 19 en vez de 35. Sigue siendo elite (los multiplicadores intactos) pero jugable.
  Solo afecta a jefes; los enemigos normales quedan igual (sus niveles ya eran bajos).
- FIX 3 - distribucion de rareza de JEFES recalibrada. Estaba MAS generosa que la de enemigos
  normales (solo 32% Common; 45% de los jefes salian SuperRare+). Ahora:
  Common 58% | Rare 20% | SuperRare 11% | Legendary 6% | Mythic 3% | Ancient 1.5% | Nightmare 0.5%.
- NO tocado: los multiplicadores de rareza (vida x1-3.2, dano, defensa) siguen -- decision del
  usuario del 2026-07-15, que se mantiene. Ver enmienda en decision-log.
- Verificacion: compila 0/0; suite 113/113 (EnemyRarity test ampliado: escala por progreso +
  distribucion; SwordBeam test actualizado).

## 2026-07-15 - Auditoria de correctness + fixes de multijugador

- Objetivo: revisar el codigo de gameplay (que crecio rapido, validado solo por smoke tests de
  presencia) buscando bugs REALES, no solo presencia.
- Resultado (limpio): netcode del XP correcto; los 30+ campos Acc* TODOS se resetean cada frame
  (sin bug de acumulacion); los tonicos de mecanica se aplican en PostUpdateEquips antes de que las
  subclases lean sus Acc en PostUpdate (correcto y a prueba de orden de carga); IA del jefe sin
  crashes/softlocks; save/load sin perdida de datos (los 2 flags eran falsos positivos: un comentario
  y estado transitorio del Virtuoso); assets placeholder existen; grupos de receta registrados.
- FIX 1 (MP, correctness): la doma (`BeastTamingPlayer`) hacia `target.active = false` en el CLIENTE,
  que no es autoritativo -> la criatura se re-sincronizaba y se podia re-domar (exploit). Ahora en SP
  despawnea directo; en MP envia un paquete nuevo `TameDespawn` y el SERVIDOR la elimina + sincroniza
  (`ETERNIA.cs` HandlePacket). Sin loot (la bestia se une, no dropea).
- FIX 2 (MP, pulido): los jefes Prototype no marcaban `NPC.netUpdate` en cambios bruscos de velocidad
  -> tirones en clientes MP. Añadido en dash, embestida y cambio de fase (no cambia el single-player).
- NO tocado (necesita datos de juego / decision de diseño): la escala de vida por rareza en jefes
  (x1-3.2 aleatoria) y el nº de drones de Prototype-02 (hasta 7). Documentado para el playtest.
- Verificacion: compila 0/0; suite 113/113 (BeastTaming test ampliado con la ruta MP-safe).

## 2026-07-15 - Cuatro frentes: ascension visible + tonicos de mecanica + Prototype-02 + release

Cuatro cosas en un lote (pedido: "haz todo eso de los 4 puntos").

1) ASCENSION VISIBLE: el "Read my soul" del Eternal ahora reporta tu Soul tier (ademas del tooltip
   del Soul de clase que ya lo mostraba).

2) TONICOS DE MECANICA (6): Coolant (Energy Gunner), Adrenaline (Gunner), Focus (Archer), Warcry
   (Fighter), Bloodlust (Beast Tamer), Overdrive (Tech Summoner). Cada uno alimenta los hooks Acc*
   de su subclase. Se aplican en `MechanicTonicPlayer.PostUpdateEquips` (NO en el buff) porque los
   mecanismos leen sus Acc en PostUpdate, que corre despues -> a prueba de orden de carga. Verifique
   la DIRECCION de cada hook (mults de decay/heat/loss < 1, gains > 1) para que sean buff real.
   Buffs = marcadores (MechanicTonicBuff), sin logica. Craft en botella.

3) PROTOTYPE-02 (Hardmode): REFACTOR -> la logica del jefe se movio a `PrototypeBoss` (base abstracta
   con hooks virtuales: BaseLife/damage/defense, ProjectileDamageScale, SpeedScale, ExtraDrones,
   VentsInPhase2, tints, ConfigureLoot). Prototype01 y Prototype02 son subclases finas. 02: HM (24000
   vida base, x1.7 dano de proyectil, x1.15 velocidad, +2 drones, ventea el nucleo ya en fase 2,
   tinte rojizo/nucleo violeta). Nuevos items: RefinedPrototypeCore (mat HM), AwakenedSoulCore
   (invocacion HM, tambien en la tienda del Eternal en HM), SoulforgedGreatsaber (arma HM, mejora del
   Sabre). Añadido al Boss Codex (seccion Hardmode). El test BossPrototype se actualizo para leer la
   base + cubrir ambos jefes.

4) RELEASE POLISH: description.txt y description_workshop.txt reescritas al estado actual (12
   subclases, jefes, codex, pociones, ascension), manteniendo los terminos que exige el test de
   metadata. build.txt intacto (el test fija version = 0.1). Guia nueva: docs/progression-guide.md.

- Verificacion: compila 0/0; suite 113/113 (tests nuevos: MechanicTonics; BossPrototype ampliado).
- Pendientes/riesgos: SIN probar en juego -- todo el balance (tonicos, Prototype-02, ascension) es a
  ojo. Prototype-02 hereda la escala de vida por rareza (mismo tema que 01). Sin arte.

## 2026-07-15 - Prototype-01 fight-ready: el Eternal vende el Corrupted Soul Core

- Objetivo: poder invocar/probar a Prototype-01 sin farmear la chatarra tech de la receta.
- El Eternal (guardian de almas) ahora VENDE el Corrupted Soul Core a cualquiera con Soul de clase,
  por 3 oro (ModifyActiveShop). Tematico (el core es un vaso de alma corrupta) y habilita el
  playtest inmediato. La receta con chatarra tech sigue existiendo como via alternativa.
- Revision de robustez del AI de Prototype01: sin crashes ni softlocks (cada accion termina y
  vuelve a Reposition; las fases no pueden saltarse; TargetClosest + despawn seguros; los spawns de
  proyectil estan guardados por netMode). No se toco el sistema de rareza (regla: no cambiar
  sistemas existentes sin preguntar).
- RIESGO A VIGILAR EN LA PELEA (pendiente de decision del usuario): EterniaGlobalNPC escala la vida
  de TODOS los bosses por rareza (x1 a x3.2) -> Prototype-01 (6000 base) puede salir con ~6000 o
  ~19000 segun la tirada, y cambia en cada intento. Para un boss puede sentirse injusto/inconsistente.
  Opcion propuesta (si el playtest lo confirma): que la rareza en bosses sea SOLO cosmetica + codex,
  con vida/dano deterministas.
- Verificacion: compila 0/0; suite 112/112.

## 2026-07-15 - Sistema de Ascension de Soul (cierra el cabo del Soul Alloy)

- Objetivo: darle uso al Soul Alloy que dropeaba Prototype-01 y estaba "reservado". Cierra el cabo
  del sistema de mejora de Souls.
- Diseno: ASCENSION DE SOUL, perfectamente on-theme (tu poder VIENE de tu Soul, asi que fortalecer
  la Soul es el camino de poder permanente mas alla de niveles y pasivas).
  - `SoulAscensionPlayer`: `SoulTier` (0..MaxTier=5), persistido. Cada tier da a la CLASE ACTIVA
    (segun ActiveSoul -> DamageClass): +4% dano, +2% crit, +8 vida max, +2 defensa. Solo con
    class Soul equipada. SEPARADO del arbol de pasivas -> un Soul Reforge (respec) NO lo toca (el
    test lo verifica: ProgressionService no menciona SoulTier/SoulAscension).
  - `SoulAscension` (consumible): sube 1 tier por uso hasta el cap. CanUseItem exige class Soul y
    headroom. Feedback (CombatText + dust + sonido). Receta ritual en Altar del Demonio (como el
    Reforge): 3 Soul Alloy + 2 Prototype Core + 8 oro. El grind natural es farmear Prototype-01.
  - Visible: linea de tier en el tooltip del Soul de clase (ClassSoulItem) y en el propio item.
- Tooltip de Soul Alloy actualizado ("uses still to come" -> "Used to ascend your own Soul").
- Verificacion: compila 0/0; suite 112/112 (test nuevo SoulAscensionSourceSmokeTest).
- Pendientes/riesgos: SIN probar en juego -- numeros (per-tier, cap 5, coste) a ojo. No hay UI
  dedicada para ver el tier salvo los tooltips; se podria surfacear en el Stats/Soul UI o en el
  "Read my soul" del Eternal mas adelante.

## 2026-07-15 - Boss Codex: tratamiento visual "premium" + fuentes +1 (visto en juego)

- Feedback: subir un poco mas las fuentes pequenas y que el codex se vea "mucho mas visual, no una
  simple caja".
- Fondo/marco: se deja de usar EterniaUI.DrawPanel plano -> fondo con DEGRADADO vertical, BANDA DE
  TITULO con acento (gradiente dorado + linea/glow), ESQUINAS tipo HUD (corner brackets), borde con
  glow suave. Lista y detalle ahora son SUB-PANELES enmarcados (DrawInsetPanel: fondo inset + linea
  de acento + esquinas).
- Detalle: retrato con GLOW de rareza + corner brackets, banda de rareza tras la cabecera, fila
  seleccionada de la lista con DEGRADADO horizontal + barra de acento PULSANTE.
- Fuentes subidas otra vez: tier de lista (0.56->0.6), nombre detalle (1.05->1.12), estado, rate de
  slot (0.52->0.58 con badge de cantidad sobre fondo), header DROPS (0.6->0.66) con divisor.
- Helpers nuevos (locales, sin tocar EterniaUI): DrawVGradient/DrawHGradient/DrawCornerBrackets/
  DrawTitleBand/DrawCodexBackground/DrawInsetPanel. Panel 896x628.
- OJO paleta: el test UIRework prohibe `Color.Black *` crudo en UI -> usar EterniaUI.PanelBackground.
- Verificacion: compila 0/0; suite 111/111.

## 2026-07-15 - Boss Codex: fuentes mas grandes + drops en CUADRICULA de slots (visto en juego)

- Feedback con captura: fuentes pequenas se distinguen mal; los drops se ven "como lista".
- Fuentes subidas: filas de la lista (nombre 0.66->0.78, tier 0.46->0.56), nombre del detalle
  (0.92->1.05), pill de tier (0.46->0.56, mas grande), estado (0.56->0.64), tiles de stats
  (label 0.44->0.54, valor 0.66->0.84, tile 54->62 alto), pestanas (0.56->0.64), header DROPS
  (0.52->0.60).
- Drops REDISENADOS de lista -> CUADRICULA de slots estilo inventario: cada drop es un slot 54px
  con fondo + borde tenido por rareza (brilla al hover), icono del objeto centrado, badge de
  cantidad en la esquina (ej. "8-15") y el RATE debajo del slot coloreado. Rejilla responsive
  (columnas segun ancho); "+N more" si no cabe. Tooltip al hover con nombre + rate + cantidad.
- Verificacion: compila 0/0; suite 111/111.

## 2026-07-15 - Boss Codex: drops reales con rate + fix legibilidad de pestanas (visto en juego)

- Feedback con captura (ya renderiza y se ve bien): (1) el texto de la pestana ACTIVA era negro
  sobre dorado, ilegible; (2) que muestre los drops del boss y el rate de cada cosa.
- Fix pestanas: la pestana activa pasa a fondo oscuro (dorado tenue) + texto BLANCO + barras de
  acento arriba/abajo. Se lee claro y marca la seleccion.
- Drops REALES: en vez del texto curado, el detalle lee la BASE DE DATOS de drops del juego
  (`Main.ItemDropsDB.GetRulesForNPCID` + `ReportDroprates`) -> icono real de cada objeto + su
  probabilidad exacta, deduplicado por item (mejor rate) y ordenado por probabilidad. Funciona para
  TODOS los bosses vanilla Y para Prototype-01 (sus propios drops). Rate formateado (100% / 45% /
  1/9), coloreado por probabilidad; tooltip al hover con rate y cantidad. Cacheado por seleccion.
  Si un boss no reporta drops, cae al texto curado de la entrada.
- Verificacion: compila 0/0; suite 111/111 (test ampliado: ItemDropsDB/ReportDroprates + iconos+rate).
- Riesgos: sin ver la version con drops renderizada; los iconos animados usan GetFrame; la lista se
  corta con "+N more" si no cabe (sin scroll interno en el detalle).

## 2026-07-15 - Boss Codex: rediseno a maestro/detalle interactivo y visual

- Pedido: "haz la interfaz del codex mas interactiva y visual".
- De lista plana -> CODICE MAESTRO/DETALLE (`Content/UI/BossLogUI.cs` reescrito):
  - Barra de PROGRESO general arriba (X / N vencidos).
  - PESTANAS DE FILTRO clicables: All / Pre-HM / Hardmode / Defeated (resetean scroll).
  - Lista izquierda con RETRATOS (boss-head vanilla via NPCID.Sets.BossHeadTextures ->
    TextureAssets.NpcHeadBoss; fallback a icono de alma si no hay slot/no cargado), nombre, tier,
    barra de acento por rareza/tier, y una gema de color = rareza mas alta si vencido. Filas
    CLICABLES que seleccionan; resaltado al hover; scroll por filas.
  - Panel de DETALLE derecho: retrato grande enmarcado, nombre, pill de tier, estado (DEFEATED/
    Not defeated), 3 TILES de stats (Kills / Best Time / Top Rarity coloreada) y los drops.
  - Interaccion via el patron mouseLeftRelease (como EterniaUI.DrawButton); mouseInterface para no
    filtrar clics al mundo.
- Verificacion: compila 0/0; suite 111/111 (BossLogSourceSmokeTest ampliado: filtros, seleccion,
  retratos, detalle, progreso).
- Pendientes/riesgos: SIN ver renderizado (sin captura nueva). Los retratos dependen de que las
  texturas boss-head vanilla esten cargadas -- hay fallback a icono de alma si no. El glyph de
  "vencido" es una gema dibujada a mano (no depende de la fuente).

## 2026-07-15 - Fix: el Boss Codex se salia del panel + pulido (visto en juego)

- Sintoma (reportado con captura, el mod YA carga y corre): las filas del Boss Codex se dibujaban
  POR DEBAJO del panel, fuera de sus limites.
- Causa: el enfoque de "mascaras" (tapar el desborde con rectangulos opacos) no puede ocultar filas
  dibujadas FUERA del panel. Ademas dibujaba filas hasta viewBottom+RowHeight.
- Fix: `Content/UI/BossLogUI.cs` reescrito con scroll POR FILAS ENTERAS -- solo dibuja las filas que
  caben completas dentro del viewport (`VisibleRows`), asi NUNCA hay desborde. Sin scissor (fragil con
  la escala de UI) ni mascaras. La rueda mueve `scrollRow` de a 1.
- Pulido ("mejoralo"): resaltado de fila al pasar el raton, barra de acento por fila (color = rareza si
  vencido / tier si no / oro para el misterio), stats alineadas a la derecha, borde al hover, etiqueta
  "Pre-Hardmode"/"Hardmode" mas clara.
- HALLAZGO IMPORTANTE: tModLoader es DUENO de `en-US.hjson` y lo REESCRIBE al cargar el mod --
  aplano mi bloque `Prototype01: { DisplayName }` a la forma plana `Prototype01.DisplayName: ...`. El
  contenido queda intacto y valido. Los tests de localizacion deben aceptar AMBAS formas (bloque y
  plana); ajustado BossPrototypeSourceSmokeTest. Al editar el hjson a mano, asumir que tML puede
  reformatearlo (las entradas de un solo campo -> plano; multi-campo -> bloque).
- Verificacion: compila 0/0; suite 111/111.

## 2026-07-15 - Prototype-01: el PRIMER boss propio de Eternia (Pre-Hardmode)

- Objetivo: el usuario diseño el boss "Prototype-01" (recipiente fallido para una Soul artificial;
  inspiracion ULTRAKILL / NieR:Automata / MGR): rapido, agresivo, con CAMBIO DE MODULOS DE ARMA y
  3 fases que escalan al exponerse el nucleo. Se pidio una serie (01 pre-HM, 02 HM, Omega post-ML);
  aqui se construye 01 y se deja la arquitectura para los siguientes.

- Boss (`Content/NPCs/Bosses/Prototype01.cs`): ModNPC con maquina de estados server-authoritative.
  - Fases por fraccion de vida: 1 (>70%), 2 (35-70%), 3 (<35%). Al subir de fase: invuln breve,
    rugido, sacudida de camara, burst de dust; la fase 3 ademas ventea el nucleo. Menos defensa y
    mas dano de contacto conforme se rompe.
  - Modulos de arma (elegidos por peso segun fase, sin repetir): SwordDash (embestidas con crescents
    de energia), PlasmaVolley (abanicos de plasma), LanceCharge (telegrafo + embestida larga soltando
    plasma), DroneSpawn (misiles teledirigidos de energia, fase 2+), CoreVent (ondas expansivas +
    estallido radial de plasma, fase 3). Reposition entre ataques.
  - Draw PLACEHOLDER: cuerpo = sprite del Golem vanilla tintado (se enrojece al romperse) + nucleo de
    Soul brillante dibujado sobre el pecho que florece al bajar la vida. Sin crash (no depende de art
    propia). BossHeadTexture = icono de alma placeholder.
  - Integra GRATIS con lo que ya existe: EterniaGlobalNPC le da rareza + escala la vida y OnKill le da
    EXP de boss; BossLogGlobalNPC lo cronometra y lo registra; llena su entrada REAL en el Boss Codex.

- Proyectiles (`Content/Projectiles/Bosses/`): PrototypePlasmaBolt, PrototypeEnergySlash,
  PrototypeDrone (misil homing), PrototypeShockwave (anillo expansivo, solo el borde hace dano) --
  hostiles; + SoulSlash (amistoso, para el arma que dropea). Todos reusan PNGs existentes.

- Items:
  - `CorruptedSoulCore` (invocacion): craftea en yunque con la chatarra tech que YA existe
    (AncientBattery/EnergyCrystal/DamagedCircuit); no invoca dos a la vez.
  - `PrototypeCore` (material, dropea 8-15) y `SoulAlloy` (material de Soul, 2-4; reservado para
    recetas de mejora de Souls futuras).
  - `SoulforgedSabre` (arma unica, dropea 1): espada que lanza un crescent de energia (SoulSlash);
    tambien crafteable desde 10 PrototypeCore.

- BossCodex: refactor a init PEREZOSO (`EnsureBuilt`) para poder referenciar el tipo de NPC modded
  sin romper el static ctor; Prototype-01 insertado en orden pre-HM (antes del Muro de Carne).

- Verificacion: compila 0/0; suite 111/111 (test nuevo BossPrototypeSourceSmokeTest).
- Pendientes/riesgos: SIN probar en juego -- IA, patrones, tiempos, vida (6000 base, luego escalada
  por EterniaGlobalNPC), dano y drops son TODO a ojo. Sin arte (placeholder Golem + nucleo). Sin
  musica propia (usa ambiente). Sin treasure bag de expert (drops normales). Multijugador sin auditar
  (IA server-authoritative + proyectiles server-side, deberia funcionar, pero sin probar). Prototype-02
  (HM) y Omega (post-ML) quedan como extension futura.

## 2026-07-15 - Pociones de clase / consumibles (8) + Boss Codex (registro de bosses)

- Objetivo (pedido del usuario): "mete pociones de clase y consumibles y aparte una lista de
  bosses con toda la info: que dropea, la rareza mas alta que te ha salido, cuanto has tardado".

- POCIONES (8 consumibles):
  - 4 de clase base (pre-HM): Warrior's / Arcanist's / Hunter's / Packleader's Brew -> +10-12%
    dano + crit + velocidad de la clase correspondiente (melee/magia/ranged/invocacion). Sirven a
    las 3 subclases de cada alma porque tocan la DamageClass base.
  - 2 tonicos universales: Battle Tonic (pre-HM, +6% a las 4 clases) y Grand Battle Tonic (HM,
    +10% a las 4 + crit).
  - Eternal Feast (comida, 20 min: regen + un poco de todo) y Warding Tonic (+8 def, +5% DR, para
    peleas de boss).
  - Base `EterniaConsumable` (item) + `EterniaPotionBuff` (buff). Todo via hooks VANILLA seguros;
    `Item.potion` = false (sin Potion Sickness). Recetas en Botella/Cazuela con hierbas vanilla;
    el Grand Battle sube desde el Battle con almas de Might/Sight/Fright.
  - Archivos: Content/Items/Consumables/*.cs (9), Content/Buffs/*Buff.cs (9). Localizados los 8.

- BOSS CODEX (registro de bosses, tecla N):
  - Reutiliza el sistema de rareza que YA existe (`EterniaGlobalNPC.rarity`, Common->Nightmare):
    esa es "la rareza mas alta que te ha salido" por boss.
  - `BossCodex`: 18 bosses vanilla en orden de progresion + 1 teaser BLOQUEADO ("The Eternal, not
    yet risen") que ata el cabo suelto del jefe final que la gear endgame ya craftea. Cada entrada
    lista TODAS las piezas del combate; una kill solo cuenta cuando cae la ULTIMA pieza (gusanos,
    Gemelos, Moon Lord).
  - `BossLogPlayer`: por cada boss guarda kills, mejor tiempo (el mas rapido) y rareza mas alta.
    Persistido con el personaje.
  - `BossLogGlobalNPC`: cronometra spawn->muerte con `Main.GameUpdateCount`, lee la rareza del
    boss y lo registra en `Main.LocalPlayer`. Nunca en servidor dedicado.
  - `BossLogUI`: panel scrolleable (rueda del raton), fila por boss con tier, kills, mejor tiempo
    y etiqueta de rareza coloreada; tooltip al pasar el raton con los drops y el detalle. Integrado
    con `EterniaUI.MajorPanel.Bosses` (cierra los otros paneles al abrirse).
  - Keybind "Toggle Boss Codex" (N) en EterniaKeybinds + localizado.

- Verificacion: compila 0/0; suite 110/110 (2 tests nuevos: ClassPotions y BossLog).
- Pendientes/riesgos: SIN probar en juego -- todos los numeros (dano, recetas, duraciones) son a
  ojo. Multijugador es hueco conocido (el Boss Codex es por jugador y de alcance singleplayer;
  cada cliente registra lo que ve, sin netcode para repartir credito). Cronometraje puede quedar
  corto en bosses con piezas que aparecen a mitad de pelea (cabeza libre del Golem). Sin arte
  (items y buffs reusan iconos de alma placeholder).

## 2026-07-14 - La Ceremonia del Despertar (animacion al recibir la subclase)

- Objetivo (pedido del usuario): "me gustaria que hubiera una animacion de cuando derrotas al
  muro de carne y recibes la subclase".
- Correccion importante: la promocion NO era silenciosa como creia -- `PromotionRewardPlayer` ya
  mostraba un banner "PROMOTION!" + sonido + arma de regalo (via `PromotionBannerUI`). Lo que
  FALTABA era la animacion/build-up y, sobre todo, explicar la MECANICA que acabas de recibir
  (te entregan un sistema de juego entero y nada en el juego lo explica).
- Diseño: un unico momento ceremonial en 3 tiempos, sin duplicar banners:
  1. GATHER (~90 ticks): luz de alma (dust) converge hacia ti y la pantalla se oscurece.
  2. BURST (~12 ticks): flash blanco, rugido, onda de dust y sacudida de camara (PunchCameraModifier).
  3. BANNER: el burst levanta `PromotionBannerUI`, ahora enriquecido -- nombra tu subclase Y su
     mecanica insignia (COMBO, CONCENTRATION, MOMENTUM, FEROCITY, THE POWER CORE, ...) con una
     frase-lema, todo en el color de acento de esa subclase.
- Reconciliacion (evitar doble banner/sonido): antes `PromotionRewardPlayer` disparaba el banner
  y el sonido directamente. Ahora dispara `AwakeningCeremony.Begin(subclass)` (sigue regalando el
  arma). La ceremonia toca sus propios sonidos y levanta el banner en el burst -> un solo momento,
  disparado UNA vez por la lista guardada `awardedPromotions` (mismo frame, mismo ModPlayer -> sin
  carrera entre sistemas). `SubclassPlayer` queda puro (no conoce UI).
- `PromotionBannerUI`: `Show(sub)` -> `Prepare(sub, mecanica, lema, color)` + `Fire()`. La ceremonia
  hace Prepare en Begin y Fire en el burst. Banner mas alto, con linea de mecanica en blanco.
- Archivos: `Content/Systems/AwakeningCeremony.cs` (nuevo), `Content/UI/PromotionBannerUI.cs`,
  `Content/Players/PromotionRewardPlayer.cs`. La tabla Identity() cubre las 18 subclases (12 v1 +
  las 6 heredadas: Berserker, Stunner, Yoyo Master, Infinity Mage, Arcane Bard, Virtuoso).
- Verificacion: compila 0/0; suite 108/108 (test nuevo AwakeningCeremonySourceSmokeTest; actualizado
  PromotionBannerSourceSmokeTest para el nuevo flujo -- sigue garantizando "banner, no spam de chat").
- Pendientes/riesgos: SIN probar en juego (timing del build-up y la intensidad del flash/oscurecido
  son a ojo). Sin arte (dust vanilla + placeholder). En saves viejos ya promovidos sin
  `awardedPromotions`, la ceremonia se reproduce una vez al cargar (aceptable, no se repite).

## 2026-07-14 - El ETERNAL: tienda por alma + "leer tu alma" (revela tu promocion)

- Contexto: el Eternal era el UNICO NPC del mod, de las poquisimas cosas que YA tienen arte
  (EternalNPC.png)... y lo unico que hacia era regalarte un Alma Vacia. No vendia nada.
- LO MAS IMPORTANTE -- "Read my soul": la promocion se decide por "la afinidad mas alta gana",
  y NADA en el juego te decia hacia que subclase ibas. Era informacion OCULTA que solo
  descubrias al matar al Muro de Carne, con los puntos ya gastados y sin vuelta atras. Ahora
  el Eternal (que lee almas) te dice tu afinidad dominante, su valor, y en que subclase
  despertarias SI el Muro cayera hoy. Si ya estas promovido, te dice que afinidad lo sello.
- `SubclassPlayer` expone PredictedSubclass() / DominantAffinityName() / DominantAffinityValue(),
  reutilizando su PROPIA logica de promocion (el NPC no la re-deriva -> no puede desincronizarse).
  PredictedSubclass llama a ResolveSubclass con hardMode=true a proposito, para poder adivinar
  antes del Muro.
- TIENDA DINAMICA POR ALMA: el stock se reconstruye segun el Alma que llevas (AddShops +
  ModifyActiveShop). Warrior -> Training Gauntlet/Shield + Soul of Steel; Mage -> Apprentice
  Wand + Soul of Ember; Ranger -> Training Bow/Pistol + Soul of the Hunt; Summoner -> Training
  Whip + Soul of the Pack. En Hardmode ademas vende la SOUL REFORGE por 25 de oro (la salida
  cara de un build, ahora tambien comprable).
- Dialogo reactivo: cambia si no tienes alma / tienes Alma Vacia / no has gastado puntos / ya
  te promoviste.
- Verificacion: build 0/0; suite PASS=107 (nuevo `tests/EternalNPCSourceSmokeTest.ps1`).
  Ajustado `EternalNPCSystemSourceSmokeTest`: comprobaba la propiedad correcta (que el chat use
  la POSESION del objeto Alma, no el alma activa) pero por el NOMBRE EXACTO de una variable
  local; ahora lo comprueba por comportamiento dentro de GetChat/SetChatButtons, asi sobrevive
  a una reescritura sin perder la proteccion.
- Pendientes/riesgos: SIN probar en juego.

## 2026-07-14 - SOUL REFORGE: el respec (la unica salida de un build)

- Problema encontrado auditando el codigo: `UnlockedPassives` solo tenia UNA operacion en todo
  el mod -- `.Add()`. No habia Remove ni Clear. Una pasiva desbloqueada lo era PARA SIEMPRE.
  Y como la promocion es "la afinidad mas alta gana", un jugador que invertia en Bow y luego
  descubria que queria el Momentum del Gunner quedaba encerrado en Archer para toda la vida de
  ese personaje. En un mod cuya gracia son DOCE subclases, eso castiga justo lo que queremos
  premiar: experimentar.
- `ProgressionService.ResetPassives(player)` (nuevo, junto al TryUnlockPassive): borra las
  pasivas, pone a CERO las 18 afinidades, y devuelve EXACTAMENTE los puntos que costaron
  (lee node.Cost de cada una, incluidos los keystones -- que tambien son nodos del registro).
- Cero fontaneria extra para la re-promocion: `SubclassPlayer` ya recalcula CurrentSubclass
  cada frame desde el snapshot de afinidades, asi que al ponerlas a cero vuelves a tu clase
  base sola, y al re-gastar los puntos te vuelves a promover sola.
- `Content/Items/Souls/SoulReforge.cs`: consumible, y DELIBERADAMENTE CARO (decision del
  usuario: "que la decision pese"). Ritual en un ALTAR DEMONIACO: 1 Empty Soul + 30 Almas de
  Luz + 30 Almas de Noche + 20 barras de oro/platino. Se niega a usarse si no hay nada que
  devolver (no se desperdicia), y el tooltip avisa cuantas pasivas vas a borrar.
- Verificacion: build 0/0; suite PASS=106 (nuevo `tests/SoulReforgeSourceSmokeTest.ps1`, que
  fija que devuelva el coste REAL y que borre LAS 18 afinidades -- si quedase una sin limpiar,
  el reforge te dejaria atrapado en la subclase vieja).
- Pendientes/riesgos: SIN probar en juego.

## 2026-07-14 - ARMADURAS: 16 sets (48 piezas) cuyo BONUS DE SET dobla la mecanica

- Hueco detectado al auditar el mod: NO habia ni una sola armadura. El poder en Terraria es
  un triangulo (arma + armadura + accesorio) y el mod solo tenia dos lados: llegabas a
  Hardmode con tus armas y accesorios... y la armadura de vanilla.
- SOLUCION AL BLOQUEO DE ARTE (lo importante): una armadura en tModLoader necesita texturas
  de equipo que se dibujan SOBRE EL JUGADOR (<Name>_Head.png etc.) o el mod NI SIQUIERA
  CARGA. Como no hay arte, cada pieza TOMA PRESTADA la apariencia de una armadura vanilla
  apuntando head/body/legSlot a un `ArmorIDs.*` vanilla. El jugador se ve con ese set vanilla
  -- se lee como armadura de verdad, no como un sprite roto. Cuando haya arte, se cambian 3
  lineas por set y nada mas. (El test lo obliga: sin ArmorIDs, falla.)
- Estructura: UN ARCHIVO POR SET (3 piezas + el bonus juntos) en vez de 48 sueltos.
- 4 sets de CLASE BASE (pre-HM), utiles antes de la promocion:
  Steelbound (Warrior, look Molten) / Emberweave (Mage, Jungle) / Hunter's Garb (Ranger,
  Necro) / Packmaster (Summoner, Bee).
- 12 sets de SUBCLASE (HM). El BONUS DE SET reutiliza los MISMOS hooks Acc* que los
  accesorios, asi que armadura y accesorios COMPONEN en vez de pelearse:
  - Ironchain (Fighter, Titanium): +10 max Combo, ventana +2s
  - Hemocarnage (Swordsman, Adamantite): Rastro Carmesi +60%
  - Aegis Bulwark (Escudero, Turtle): aura +35% daño, +20% radio (y el aura escala con
    Defensa, asi que la defensa enorme del set se retroalimenta)
  - Prismatic (Elementalist, Hallowed): cambio de elemento -20 ticks Y Surge +3s (te da las
    DOS mitades que los accesorios te obligan a elegir)
  - Blightweave (Cursed Mage, Spectre): +55 Corrupcion base
  - Lich Regalia (Necromancer, Nebula): Vida Reservada -32% y drenaje de mana -32%
  - Reactor Suit (Energy Gunner, Vortex): -25% calor por disparo, +60% enfriamiento
  - Hawkeye Garb (Archer, Chlorophyte): Concentracion +55%, Disparo Perfecto +20%
  - Gunslinger Rig (Gunner, Shroomite): Momentum +50% gana / -50% decae
  - Alphahide (Beast Tamer, Spooky): Ferocidad +60%, Frenesi +20% daño
  - Exoframe (Tech Summoner, Stardust): Power Core +60%, escudo de Overdrive +20
  - Legion Regalia (Advanced Summoner, Tiki): +2 esbirros (y la legion cuesta MEDIO slot, o
    sea +4 cuerpos), roster lleno vale mas, Command +50%
- Detalle: el set pre-HM del Ranger ya toca la Concentracion, porque TODO Ranger la aprende
  antes del Muro de Carne (no hay que esperar a ser Archer).
- Verificacion: build 0/0; suite PASS=105 (nuevo `tests/ArmorSourceSmokeTest.ps1`, que fija
  las 3 piezas por set, el bonus, y que cada set doble su mecanica).
- Pendientes/riesgos: SIN probar en juego. Los sets se VEN como armadura vanilla hasta que
  haya arte propio (por diseño, ver arriba). Sin commit aun.

## 2026-07-14 - 44 ACCESORIOS que doblan la mecanica de cada subclase (pre-HM + HM)

- Peticion del usuario: accesorios pre-HM y HM para las subclases, con VARIEDAD, y mezclando
  accesorios vanilla existentes en las recetas.
- Principio de diseño: NO son "+10% daño". Cada accesorio mete la mano en la MECANICA FIRMA
  de su subclase (Temperatura, Concentracion, Momentum, Ferocidad, Power Core, Legion,
  Combo, Rastro Carmesi, Aura, Afinidad, Corrupcion, Vida Reservada) y la dobla -- igual que
  hacen los arboles de pasivas. Se craftean combinando un accesorio VANILLA con materiales
  de Eternia, asi que se leen como mejoras de gear que ya conoces.
- FONTANERIA (nuevo patron): cada ModPlayer de subclase expone campos `Acc*` publicos que se
  RESETEAN cada frame en ResetEffects; los accesorios los re-aplican en UpdateAccessory.
  (Si no se reseteasen, el efecto se acumularia infinito -- el test lo verifica.)
  El CursedMagePlayer ya tenia el patron (BaseCorruption "from equipped curse accessories").
- 44 accesorios (`Content/Items/Accessories/`, base `EterniaAccessory` + 4 bases de clase):
  - 4 de CLASE BASE (pre-HM): Soul of Steel / Ember / the Hunt / the Pack -- algo que ponerte
    antes de saber que subclase seras.
  - 36 de SUBCLASE (1 pre-HM + 2 HM por cada una de las 12). Las dos opciones de HM son
    DIVERGENTES a proposito, no un upgrade lineal. Ejemplos:
    - Energy Gunner: Heat Sink Array (vive en la zona critica) vs Refractory Plating (el
      sobrecalentamiento YA NO TE HACE DAÑO, pero enfrias mas lento).
    - Archer: Falcon Eye (mas Disparos Perfectos, mas fuertes) vs Steady Nerve (recibir un
      golpe casi no te quita Concentracion).
    - Gunner: Hot Streak Rig (llegas a Dead Eye volando) vs Dead Eye Regulator (te quedas
      dentro mucho mas tiempo).
    - Cursed Mage: Blighted Heart (+70 Corrupcion base... -40 de vida maxima).
  - 4 CAPSTONES post-Moon Lord (Eternal Bulwark/Grimoire/Sight/Crown): alimentan las TRES
    mecanicas de su clase a la vez, asi que sirven sea cual sea tu subclase.
- Recetas: usan accesorios vanilla (Shackle, Aglet, Feral Claws, Obsidian Shield, Cross
  Necklace, Magic Quiver, Sniper Scope, Power Glove, Papyrus Scarab, Necromantic Scroll,
  Mana Flower, Philosopher's Stone, los Emblemas de clase, Avenger Emblem) + materiales del
  mod. El accesorio pre-HM se CONSUME al craftear su version HM.
- Verificacion: build 0/0; suite PASS=104 (nuevo `tests/AccessorySourceSmokeTest.ps1`, que
  fija que cada accesorio doble su mecanica y que TODOS los hooks se reseteen cada frame).
- Pendientes/riesgos: SIN probar en juego (los numeros son mi criterio). Sin commit aun.

## 2026-07-14 - Advanced Summoner: rama Fusion + LEGION que se obtiene FUSIONANDO

- Cierra las 12 subclases v1. Obtencion elegida por el usuario: el Advanced Summoner no doma
  (Beast Tamer) ni ensambla piezas (Tech Summoner) -- FUSIONA SUS PROPIAS INVOCACIONES.
  (Nota: una version previa de esta subclase se construyo con recetas de materiales y luego
  con un sistema de componentes; ambas se revirtieron. Esta es la definitiva.)
- CADENA DE FUSION (la staff anterior SE CONSUME):
  - Wisp Lantern = la SEMILLA: la unica crafteada de materiales crudos (madera+antorchas),
    repetible. Todo lo demas sale de ella.
  - 2x Wisp            -> Spirit Banner (Spirit Soldier)
  - Soldier + Wisp     -> Construct Core (Arcane Construct)   [mejor pre-HM]
  - Construct + Soldier-> Fusion Matrix (Fusion Golem)        [primer HM, rompe armadura]
  - Golem + Construct  -> Sentinel Beacon (Arc Sentinel)      [post-mechs, electrifica]
  - Sentinel + Golem   -> Singularity Core (Singularity Wraith) [final, mitad de defensa]
  Tension de diseño: la mecanica LEGION quiere el roster LLENO, pero fusionar te come staves
  -> hay que volver a craftear semillas. El coste es real.
- Arsenal/mecanica de la legion: `LegionMinion` (base) -- cada legionario cuesta MEDIO slot
  (fieldas el doble) y tiene SINERGIA DE ENJAMBRE (+6% daño por cada otro legionario vivo,
  tope +60%). `LegionMinionPlayer` (conteo por frame) + `LegionMinionBuff` (buff compartido).
- Rama Fusion cableada en `AdvancedSummonerPlayer`: Perfect Fusion (Command +50% mas rapido),
  Ultimate Fusion (bonus de Legion 15%->24%), Synchronized Assault / Transcendent Fusion /
  Overdrive / Singularity (Overclock mas rapido, mas fuerte, mas largo, +4 al cap), keystone
  Living Swarm (el bonus de Legion paga hasta 130% de roster).
- 2 latigos HM (gated a Advanced Summoner): Fusion Lash (52) -> Legion Lash (100, endgame).
  Subido el tag del FusionWhipProjectile existente (3 -> 12).
- UI: `Content/UI/AdvancedSummonerUI.cs` (Command + OVERCLOCK + "LEGION n/cap").
- Verificacion: build 0/0; suite verde (nuevo `tests/AdvancedSummonerSourceSmokeTest.ps1`,
  que fija la cadena de fusion: la semilla NO se fusiona y cada escalon SI consume el anterior).
- Pendientes/riesgos: SIN probar en juego. Sin commit aun.

## 2026-07-14 - Tech Summoner (Summoner): rama Tech + flota de DRONES (se FABRICAN)

- Contexto: la mecanica POWER CORE/OVERDRIVE ya existia (bateria que se carga sola, mas
  rapido con drones desplegados; a tope, Overdrive = pico de daño + escudo). Faltaba moldear
  la rama Tech y darle arsenal. Decision del usuario: sus invocaciones se CRAFTEAN (esta era
  la instruccion que por error aplique al Advanced Summoner y luego revertí).
- Rama Tech cableada en `Content/Players/TechSummonerPlayer.cs`: Tech Protocol (el core carga
  +50% mas rapido), War Machine (un core cargado da 12%->20% de daño), Overclocked Core
  (Overdrive dura +3s), Nanoswarm (Overdrive da +40% en vez de +25%), keystone Combat
  Protocol (escudo de Overdrive 15->28 def). Combat AI y Targeting Array se leen en el DRON
  (cadencia -30%, alcance +40%). Descripciones de los nodos Tech reformadas.
- Identidad mecanica de los drones: son minions A DISTANCIA -- mantienen formacion alrededor
  del ingeniero y DISPARAN (MinionContactDamage=false), a diferencia de las bestias del Beast
  Tamer que embisten. `Content/Projectiles/Summoner/DroneMinion.cs` (base, con hook
  ConfigureShot para que cada dron moldee su disparo) + `DroneLaser.cs` (daño de invocacion,
  lleva el debuff de su dron) + `DroneMinionPlayer`/`DroneMinionBuff` (buff compartido).
- 6 drones: Scout, Repeater (cadencia alta), Tesla (electrifica), Plasma (quema), Rail
  (francotirador, perfora una linea), Omega (apex: cadencia brutal + perforacion).
- CRAFTEO EN 2 ETAPAS (la identidad de la subclase -- el ingeniero CONSTRUYE su flota):
  1) Forjas 3 componentes (`Content/Items/Materials/`, base `DroneComponent`): Drone Chassis
     (armazon), Servo Core (motor), Command Chip (cerebro) -- hechos de los materiales tech
     que YA dropean en el mundo (EnergeticFragment/DamagedCircuit/EnergyCrystal), reusando la
     economia de materiales del Energy Gunner.
  2) Ensamblas el dron: cada uno de los 6 kits exige Chassis + Servo + Chip (+ material de
     tier). Scout (1+1+1) -> ... -> Omega (6+5+5 + 15 Ancient Battery + Luminite).
- 2 latigos HM (gated a Tech Summoner): Circuit Lash (52) -> Omega Lash (100, endgame).
  Subido el tag del TechWhipProjectile existente (5 -> 12) + OmegaWhipProjectile nuevo.
- UI: `Content/UI/TechSummonerUI.cs` (barra de Power Core + OVERDRIVE + "FLEET n/cap").
- Verificacion: build 0/0; suite PASS=102 (nuevo `tests/TechSummonerSourceSmokeTest.ps1`).
- Pendientes/riesgos: SIN probar en juego (daños/recetas/IA sin tunear). CON ESTO SE CIERRAN
  LAS 12 SUBCLASES v1 salvo el Advanced Summoner, que quedo revertido y pendiente. Sin commit.

## 2026-07-14 - Beast Tamer: arsenal de LATIGOS (pre-HM + HM) + re-escalonado de bestias

- Hueco detectado por el usuario: el Beast Tamer solo tenia 2 latigos, AMBOS Hardmode. El
  latigo es EL arma del invocador (las bestias vienen de la doma), asi que faltaba toda la
  progresion de armas pre-Hardmode.
- Base `Content/Items/Weapons/Summoner/SummonerWhip.cs` (nueva, quita boilerplate; los 2
  latigos existentes se refactorizaron a ella).
- 8 latigos en progresion:
  - PRE-HM (abiertos a CUALQUIER Summoner -- el Beast Tamer aun no existe): Training Whip
    (ya existia) -> Leather Lash (15) -> Thorn Lash (23, veneno) -> Bloodfang Whip (31,
    sangrado) -> Molten Lash (40, quema; el mejor pre-HM, para el Muro de Carne).
  - HM (gated a Beast Tamer): Beastcaller Whip (52) -> Feral Lash (68, sangrado) ->
    Savage Lash (84, sangrado+veneno) -> Alpha's Lash (110, endgame).
  - 6 proyectiles de latigo nuevos + subido el tag de los 2 existentes (BeastWhip 4->12,
    AlphaWhip 12->26; eran demasiado bajos para su tier de HM).
- Re-escalonado de las 6 bestias: con la doma, cada bestia se obtiene cuando aparece SU
  criatura, no cuando la crafteas. Granite Golem y Giant Flying Fox son pre-HM -> Boar (12)
  y Raptor (18) son las bestias tempranas. Wolf/Unicorn/Werewolf/Wyvern son HM -> Wolf (28,
  ya no es la "starter"), Bear (38), Sabertooth (48), Wyvern (62).
- Localizacion: 6 latigos + 6 proyectiles en en-US.hjson.
- Verificacion: build 0/0; suite PASS=101 (BeastTamerSourceSmokeTest ahora fija la
  progresion de latigos y que los pre-HM NO esten gated a subclase).
- Pendientes/riesgos: SIN probar en juego (danos/recetas sin tunear). Sin commit aun.

## 2026-07-14 - Beast Tamer: obtencion por DOMA (reemplaza el craft de las staves)

- Decision (usuario): el Beast Tamer NO craftea sus bestias; las DOMA. Debilitar una
  criatura a poca vida y golpearla con el latigo tiene probabilidad de domarla, lo que
  desbloquea esa bestia (y te entrega su staff). Ver decision-log.
- `Content/Taming/BeastTameRegistry.cs` (nuevo): mapa criatura->bestia (fuente unica de
  verdad, editable). Cada una de mis 6 bestias se doma de una criatura vanilla:
  Wolf<-Wolf, Boar<-Granite Golem/Flyer, Raptor<-Giant Flying Fox, Bear<-Unicorn,
  Sabertooth<-Werewolf, Wyvern<-Wyvern. (Vanilla no tiene raptor/sabertooth literales; son
  el fit tematico mas cercano -- editar SourceNPCs libremente.)
- `Content/Players/BeastTamingPlayer.cs` (nuevo): coleccion TamedBeasts (guardada) + la
  mecanica en OnHitNPCWithProj: cualquier Summoner, golpe de latigo (IsAWhip), criatura
  VIVA a <=15% de vida -> 40% de doma. Exito: desbloquea + te da la staff (si no la tienes)
  + la criatura se une (desaparece sin loot) + "tamed!". Funciona pre-promocion (con el
  TrainingWhip) para coleccionar antes de ser Beast Tamer.
- Quitadas las recetas de craft de las 6 staves (ahora solo por doma). Los latigos siguen
  crafteables (son el instrumento de doma).
- Mejoras de la doma (segunda pasada, "mejoralo si quieres"):
  - Probabilidad ESCALADA: en vez de 40% fijo, va de 30% (justo bajo el umbral 15%) a 90%
    (casi muerta) via MathHelper.Lerp -> debilitarla mas premia la precision y frustra menos.
  - El arbol Beast tambien moldea la doma: Wild Bond da +15% de probabilidad.
  - Descubribilidad: golpear con el latigo a una criatura domable pero SANA muestra la pista
    "weaken it to tame!" (con cooldown, sin spam).
  - Feedback en el mundo: `Content/Globals/TameableGlobalNPC.cs` (nuevo) hace BRILLAR con
    chispas doradas a una criatura domable en cuanto entra en la ventana de doma (solo para
    un Summoner cercano) -> se ve de un vistazo "azota esto ya".
  - Recompensa: domar una bestia NUEVA da +25 de Ferocidad si ya eres Beast Tamer.
  - UI: la barra del Beast Tamer muestra el progreso "PACK N/6".
  - Tooltips de las 6 staves ahora dicen de que criatura se doma cada bestia.
- Verificacion: build 0/0; suite PASS=101 (nuevo `tests/BeastTamingSourceSmokeTest.ps1`).
- Pendientes/riesgos: SIN probar en juego. El mapa criatura->bestia es un placeholder
  tematico; el usuario puede reasignar SourceNPCs. La doma despawnea al bicho de forma
  simple (ok en un jugador; en multiplayer faltaria sync). Sin commit aun.

## 2026-07-14 - Beast Tamer (Summoner): pasivas de Ferocidad + arsenal de bestias

- Contexto: las 3 subclases del Summoner YA tenian mecanica (Beast Tamer=Ferocidad,
  Advanced=Legion, Tech=Power Core). El usuario eligio empezar por Beast Tamer y que yo
  diseÃ±ara pasivas + arsenal (mantiene la mecanica actual de Ferocidad).
- Ferocidad (ya existia, ahora moldeada por la rama Beast): los golpes de esbirros suben
  Ferocidad -> escala dano de invocacion; a tope, la tecla de habilidad lanza PRIMAL ROAR
  (frenesi ~6s). Cableado de la rama Beast en `Content/Players/BeastTamerPlayer.cs`:
  Wild Bond (sube mas rapido), Feral Roar (decae mas lento), Primal Instinct (mas dano por
  Ferocidad), Savage Alpha (frenesi mas largo), Alpha Beast (mas knockback en el roar),
  Bloodhound (+crit de invocacion en frenesi), keystone Apex Alpha (+dano en frenesi).
  Descripciones de los 8 nodos Beast reformadas; efecto base intacto en EterniaStatsPlayer.
- Arsenal de bestias (nuevo). Infra de minion estandar (slots), distinta del Nigromante
  (que usa Vida Reservada): `Content/Players/BeastMinionPlayer.cs` (flag) +
  `Content/Buffs/BeastMinionBuff.cs` (UN buff compartido para toda la manada mixta) +
  `Content/Projectiles/Summoner/BeastMinion.cs` (base: minion de invocacion, IA
  persecucion, dano por contacto, refresco mutuo con el buff).
  - 6 bestias: Wolf, Boar (slow), Raptor (bleed), Bear, Sabertooth (bleed+lifesteal),
    Wyvern (apex). 6 staves (`BeastStaff` base): WolfFangTotem -> BoarhideTotem ->
    RaptorTalon -> UrsineTotem -> SabertoothFang -> Wyrmcaller (pre-HM -> post-ML).
  - 2 latigos (tag): BeastcallerWhip (BeastWhipProjectile) + Alpha's Lash (nuevo
    `AlphaWhipProjectile`, tag 12, mas alcance). Usan el sistema de whips existente.
- UI: `Content/UI/BeastTamerUI.cs` (barra de Ferocidad + estado PRIMAL ROAR).
- Localizacion: 8 items + 6 minions + AlphaWhipProjectile + BeastMinionBuff en en-US.hjson.
- Verificacion: build 0/0; suite PASS=100 (nuevo `tests/BeastTamerSourceSmokeTest.ps1`).
- Pendientes/riesgos: SIN probar en juego (balance/recetas/IA de minion sin tunear). Faltan
  las otras 2 subclases del Summoner (Advanced Summoner, Tech Summoner). Sin commit aun.

## 2026-07-14 - Gunner (Ranger): mecanica de MOMENTUM (pistolero de fuego rapido)

- Decision de diseÃ±o (usuario): el Gunner NO cambia de postura y NO es el francotirador
  (esa fantasia se reserva para una futura clase de francotirador). Es el pistolero de
  FUEGO RAPIDO. RediseÃ±o del viejo Sweet Spot/Dead Eye (minijuego de timing de una barra
  oscilante) a una mecanica de racha de fuego sostenido. Ver decision-log.
- Mecanica (solo armas de balas, AmmoID.Bullet):
  - `Content/Players/GunnerPlayer.cs` (reescrito): barra Momentum 0-100 que SUBE al acertar
    balazos (+4, Quick Trigger +6) y BAJA rapido si dejas de acertar (ticksSinceHit>30 ->
    -1.5/tick, Rapid Chamber -1.0). Escalones 40-69 (+8% dano/cadencia) y 70-99 (+15% +5%
    crit). Al llegar a 100 se enciende DEAD EYE (sobremarcha ~5s: +30% dano, +20-28% crit,
    +25% cadencia; Momentum congelado; al terminar vuelve a 0). Metralletas la llenan por
    volumen; rifles lentos apenas la mueven (por diseÃ±o -> francotirador = clase futura).
  - `Content/Globals/GunnerGlobalProjectile.cs` (nuevo): durante Dead Eye las balas perforan
    (+1, Full Auto +2) e ignoran armadura (+8, Armor Piercing +20).
  - `Content/UI/GunnerUI.cs` + `SoulUI.cs`: barra de Momentum coloreada por escalon, marcas
    40/70, y estado DEAD EYE (reemplaza el marcador oscilante del Sweet Spot).
  - `Content/Passives/PassiveRegistry.cs`: los 8 nodos de la rama Gun re-describen su rol de
    Momentum (Quick Trigger=gana mas rapido, Rapid Chamber=decae mas lento, Deadshot=Dead
    Eye dura mas, Hair Trigger=mas cadencia, Bullet Storm=mas dano, Full Auto=perfora en
    Dead Eye, Armor Piercing=ignora armadura en Dead Eye, Executioner=mas crit en Dead Eye).
    Efecto base intacto en EterniaStatsPlayer.
- Keystone Trigger Discipline: matar durante Dead Eye lo extiende (+60 ticks) -> mantener
  la matanza. Leido via HasKeystone.
- Distinto del Energy Gunner (gestiona un TECHO: no sobrecalentar) y del Archer (paciencia):
  aqui la tension es MANTENER la racha viva (no parar, no fallar).
- Verificacion: build 0/0; suite PASS=98 (nuevo `tests/GunnerMomentumSourceSmokeTest.ps1`;
  el gating estricto !IsActiveGunner() ya cumplia SubclassRuntimeGating, sin cambios).
- Pendientes/riesgos: SIN probar en juego. Sin commit aun.

## 2026-07-14 - Gunner Pass 2: arsenal de 15 armas de balas (fuego rapido)

- Objetivo (usuario pidio que yo diseÃ±ara la progresion): 15 armas de balas de fuego rapido
  (pistolas, SMGs, metralletas, autoguns, minigun endgame), SIN francotiradores.
- Arquitectura: `Content/Items/Weapons/Ranger/GunnerGun.cs` (base : ModItem, munition Bullet
  -> Momentum aplica) con BulletsPerShot/SpreadDegrees (base Shoot dispara N balas con
  dispersion y las etiqueta) + virtual OnBulletHit. `Content/Globals/
  GunnerGunGlobalProjectile.cs` despacha OnBulletHit al arma que disparo.
- Pre-HM (5): Scrap Pistol (inicio), Rattler SMG (spray rapido), Twin Derringer (2 balas),
  Chatterbox (bullet hose), Hellfire Repeater (quema, mejor para el Muro de Carne).
- HM (10): Mythril Ripper, Autoloader (cadencia extrema), Twin Vortex SMG (2 balas),
  Suppressor (mas Momentum al golpear -> Dead Eye mas rapido), Frost Sweeper (Chilled+
  Frostburn), Chlorophyte Autogun, Spectral Shredder, Vortex Ripper, Storm Minigun (drop
  Martian Saucer), Singularity Barrage (minigun endgame, useTime 3).
- Obtencion: recetas + `Content/Globals/GunnerObtentionGlobalNPC.cs` (Storm Minigun del
  Martian Saucer). `GunnerPlayer.AddMomentum` para la sinergia del Suppressor.
- Localizacion: 15 armas en en-US.hjson (parsea con Hjson.dll).
- Verificacion: build 0/0; suite PASS=99 (nuevo `tests/GunnerArsenalSourceSmokeTest.ps1`).
- Pendientes/riesgos: SIN probar en juego (balance/recetas sin tunear). Sin commit aun.

## 2026-07-14 - Archer (Ranger): mecanica de CONCENTRACION + sniper

- Objetivo (spec): el Archer premia posicionamiento y paciencia. RediseÃ±o del viejo Focus
  (que se ganaba al golpear y decaia quieto -- al reves del spec) a una barra de
  Concentracion que se CARGA al no disparar (mas rapido quieto) y se GASTA al disparar.
- Archivos principales:
  - `Content/Players/ArcherPlayer.cs` (reescrito): Focus 0-100; regen por
    ticksSinceFire (quieto x2.5 vs moviendo; Eagle Vision +50%); un enemigo a <12 bloques
    bloquea la regen de un Archer promovido; recibir dano resta 30; tiers 31-60 (+5%
    dano/vel) y 61-100 (+10% +5% crit). Un Ranger base tambien "aprende" la mecanica
    (IsRangerLearning: solo tiers, sin Disparo Perfecto).
  - `Content/Globals/ArcherGlobalProjectile.cs` (nuevo): bono por distancia a la flecha
    (10 bloques 0% -> 50+ bloques +40%), Sniper (Marksman x1.5), Predator (Volley: +25% a
    enemigos con vida llena), y perforacion/ignora-defensa/FX dorado de Perfectos/Legendarios.
  - `Content/UI/ArcherFocusUI.cs` + `SoulUI.cs`: quitado "PRESS Q" (el Perfect es
    automatico al disparar con la barra llena); "PERFECT READY".
  - `Content/Passives/PassiveRegistry.cs`: los 8 nodos de la rama Bow re-describen su rol
    de Concentracion (Eagle Vision/Hunter Instinct/Piercing Arrow/Deadeye/Sniper/Weak
    Point/Predator/Strong Draw), leidos en ArcherPlayer/ArcherGlobalProjectile. Efecto base
    de cada nodo intacto en EterniaStatsPlayer (cobertura/tree-depth sin tocar).
- Disparo Perfecto (Archer promovido, barra llena): +35% dano (Deadeye -> +55%), +25% crit,
  +40% vel de proyectil, ignora defensa, mas knockback; la barra vuelve a ~10.
- Hawkeye (keystone): cada 8 Disparos Perfectos, el siguiente es Legendary (+80% dano,
  +50% crit, atraviesa todo, gran ignora-defensa, estela/explosion dorada).
- La mecanica potencia CUALQUIER arco (arrow ammo), asi que el Archer es jugable ya con
  arcos vanilla/mod -- no requiere arsenal propio como el Energy Gunner.
- Verificacion: build 0/0; suite PASS=96 (nuevo
  `tests/ArcherConcentrationSourceSmokeTest.ps1`; ajustada la lista de metodos del Archer
  en SubclassRuntimeGatingSourceSmokeTest a los hooks reales).
- Pendientes/riesgos: SIN probar en juego. Sin commit aun.

## 2026-07-14 - Archer Pass 2: arsenal de 16 arcos + obtencion

- Objetivo (spec): 16 arcos con identidad propia, muchos ligados al Disparo Perfecto, que
  acompaÃ±an la progresion. Potencian la precision, no la cadencia.
- Arquitectura: `Content/Items/Weapons/Ranger/ArcherBow.cs` (base : ModItem) dispara la
  flecha del jugador (munition Arrow, asi la Concentracion aplica) y la etiqueta con el arco
  + estado de Disparo Perfecto; virtuals OnArrowSpawn/ModifyArrowHit/OnArrowHit/UpdateArrow.
  `Content/Globals/ArcherBowGlobalProjectile.cs` (InstancePerEntity) despacha esos hooks al
  arco que disparo -> cada efecto vive en su propio archivo. Convive con
  ArcherGlobalProjectile (distancia/Perfecto) sin conflicto.
- Arcos pre-HM (8): Hunter's Branch (inicio), Woodland Longbow (Merchant tras EoC, +dano por
  distancia), Falcon Bow (cada 3er disparo), Wind Whisper (Sky Islands, perfora+acelera),
  Jungle Stinger (veneno), Crimson/Corrupt Hunter (lifesteal / Ichor), Molten Longbow
  (Perfecto explota + On Fire).
- Arcos HM (8): Mythril Precision (Perfecto ignora defensa), Frostpiercer (Ice Mimic,
  Perfecto congela), Chlorophyte Sniper (homing suave), Temple Judgement (Golem, Perfecto
  atraviesa todo + onda), Eclipse Recurve (Mothron, ramp por perforacion), Dragonbone (Duke
  Fishron, dragon espectral), Celestial Horizon (fragmentos, lluvia de estrellas), Eternal
  Horizon (ultimate: cada Perfecto -> Constellation Arrow).
- Proyectiles nuevos (`Content/Projectiles/Ranger/`): SpectralDragon, StarShard,
  ConstellationArrow (perfora infinito, ignora 50% defensa via DefenseEffectiveness, escala
  con distancia recorrida, explota). Reutilizan textura LightningBoltProjectile.
- Obtencion: `Content/Globals/ArcherObtentionGlobalNPC.cs` (drops Ice Mimic/Golem/Mothron/
  Duke Fishron + tienda del Merchant tras EoC) + `Content/Systems/ArcherChestLoot.cs`
  (Wind Whisper en cofres de Sky Island).
- Localizacion: 16 arcos + 3 proyectiles en en-US.hjson (parsea con Hjson.dll).
- Verificacion: build 0/0; suite PASS=97 (nuevo `tests/ArcherArsenalSourceSmokeTest.ps1`).
- Pendientes/riesgos: SIN probar en juego (balance/recetas sin tunear). Eternal Horizon es
  crafteable con Luminite como PLACEHOLDER hasta que exista el boss final de Eternia (el
  spec lo pide como drop de ese boss). Sin commit aun.

## 2026-07-13 - Energy Gunner (Ranger): mecanica de TEMPERATURA por zonas

- Objetivo (spec): el Energy Gunner premia mantener sus armas en la zona 70-99% de
  temperatura. RediseÃ±o del viejo Heat lineal + Overdrive a un sistema de zonas 0-100%.
- Archivos principales:
  - `Content/Players/EnergyShooterPlayer.cs` (reescrito): `Heat`, `Overheated`, `MaxHeat`
    (100 + 30 con Reactor Core), `HeatPercent`, `Zone` (0 stable / 1 hot / 2 critical).
  - `Content/Globals/EnergyGunnerGlobalProjectile.cs` (nuevo): Conductores de Plasma.
  - `Content/UI/EnergyHeatUI.cs`: barra por zonas (cyan/naranja/rojo), marcas 40%/70%,
    etiqueta STABLE/HOT/CRITICAL/OVERHEAT + %.
  - `Content/UI/SoulUI.cs`: specialty y linea de estado del Energy Gunner en % + zona.
  - `Content/Passives/PassiveRegistry.cs`: 8 nodos Energy re-describen su rol termico.
- Mecanica:
  - Disparar sube calor (`CanUseItem`). Zonas: 0-40 sin bonus; 40-70 +10% dano/cadencia;
    70-99 +20% dano/cadencia +10% crit; 100 = OVERHEAT.
  - Overheat: bloquea el arma, true damage al jugador (30, o 15 con Fusion Cannon),
    Burning, y sigue bloqueada hasta enfriar a <=30% de MaxHeat.
  - Passive shaping: Reactor Core (+techo), Energy Core (-calor/disparo), Ion Surge
    (enfria mas rapido), Fusion Cannon (menos true damage), Overload (explosion de
    emergencia al fundirse), Overcharge (dano escala con calor), Particle Beam (+crit en
    critico), Plasma Reactor (Conductores de Plasma: perfora+quema+crece en critico).
- Verificacion: build 0/0; suite PASS=95 (nuevo
  `tests/EnergyGunnerTemperatureSourceSmokeTest.ps1`).
- Pendientes/riesgos: SIN probar en juego. Sin commit aun.

## 2026-07-13 - Energy Gunner Pass 2: arsenal completo (spec ampliado) + obtencion

- Objetivo (spec ampliado del usuario): 9 prototipos pre-HM (SIN temperatura) + 21 armas de
  energia HM (CON temperatura) en 5 tramos de progresion, y el requisito clave de que "cada
  arma genere una cantidad distinta de calor" y se SIENTA diferente (cadena, guiado,
  perforacion, plasma/AoE, precision, haz).
- Marcador `Content/Items/Weapons/Ranger/IEnergyWeapon.cs` (ahora declara `HeatPerShot`):
  SOLO las armas que lo implementan generan calor. `EnergyShooterPlayer` exige
  `IsEnergyWeapon(item)` en sus 4 hooks de item y lee el `HeatPerShot` del arma equipada ->
  cada arma sube el calor distinto; prototipos y armas vanilla quedan FRIAS (honra el spec).
- Base `EnergyWeapon.cs` (: ModItem, IEnergyWeapon): sin municion (reactor integrado) +
  knobs virtuales (HeatPerShot, EnergyProjectile, Pierce, ShotCount, SpreadDegrees, ProjScale)
  con un `Shoot` compartido, para que cada arma se configure con pocas lineas.
- Proyectiles (`Content/Projectiles/Ranger/`, todos ranged, reusan textura
  LightningBoltProjectile con tintes): `EnergyBolt` (recto), `EnergyPlasmaBolt` (explota/AoE),
  `EnergyChainBolt` (cadena a enemigos cercanos), `EnergyHomingBolt` (guiado).
- Materiales (5, `Content/Items/Materials/`): EnergeticFragment, DamagedCircuit,
  EnergyCrystal, PlasmaCore, AncientBattery (base `TechMaterial`).
- Prototipos pre-HM (9, balas, NO IEnergyWeapon): Early = CoilPistol, SparkCarbine,
  ElectromagneticRifle; Mid = ExperimentalPlasmaShotgun, TeslaRepeater, PulseLauncher;
  Late = UnstablePlasmaCannon, ExperimentalPhotonRifle, RailgunPrototype.
- Arsenal energia HM (21, IEnergyWeapon, calor y rareza escalan por tramo):
  - Inicio HM (calor 3-5): LaserRifle, PlasmaCarbine, BeamPistol, PulseSMG.
  - Post-mechs (5-8): RailgunMkII, TeslaCannon(cadena), IonRifle(guiado), PlasmaShotgun(AoE x5).
  - Post-Plantera (6-9): PhotonBlaster, PulseAccelerator, ArcCannon(cadena), QuantumRifle(guiado).
  - Post-Golem (11-14): NovaCannon(AoE), FusionRifle(perfora), NeutronLauncher(guiado), HyperBeam(haz).
  - Post-Moon Lord (16-22): AntimatterCannon(AoE), SingularityRifle, StellarRailgun(precision),
    CelestialBeam(haz), EterniaReactorCannon (firma, doble plasma).
- Obtencion: `Content/Globals/EnergyDropsGlobalNPC.cs` (materiales de Meteor Heads / Dungeon /
  Martian Madness; PhotonBlaster de Martian Saucer; EterniaReactorCannon de Moon Lord) +
  `Content/Systems/EnergyChestLoot.cs` (AncientBattery en cofres del Dungeon). El resto se
  craftea (Anvil pre-HM, MythrilAnvil HM, LunarCraftingStation en el tramo Moon Lord).
- Localizacion: 35 items + EnergyBolt en en-US.hjson (multi-linea; parsea con Hjson.dll).
- Verificacion: build 0/0; suite PASS=95; hjson parsea OK. Test ampliado cubre calor
  por-arma (HeatPerShot), los 9 prototipos y que ninguno implemente IEnergyWeapon.
- Desbloqueo: NO se usa un item "Energy Soul" (el usuario confirmo que fue error del spec).
  La subclase se activa como todas: tras el Muro de Carne, el Ranger se promueve a la
  subclase con la afinidad de pasivas mas alta. Ya cubierto por ClassPromotionRules.
- Pendientes/riesgos: SIN probar en juego (balance de dano/calor/recetas sin tunear en vivo;
  "haz continuo" es EMULADO con bolts rapidos muy perforantes, no un rayo sostenido real).
  Sin commit aun.

## 2026-07-10 - Fix: en-US.hjson malformado (el mod no cargaba) + test de parseo

- Sintoma (usuario): "The localization file en-US.hjson is malformed and failed to load /
  Name is not closed" -> los mods se desactivan al arrancar.
- Causa: los 10 Grimorios se aÃ±adieron en formato inline de una linea
  (`WarGrimoire: { DisplayName: X, Tooltip: "" }`). Hjson lee los strings SIN comillas
  hasta el fin de linea, asi que la coma y el resto se tragaban en el valor y rompian el
  parseo (las llaves dejaban de cuadrar).
- Fix: reescritos los 10 en formato multilinea (DisplayName/Tooltip en lineas propias),
  como el resto del archivo.
- Regresion: nuevo `tests/LocalizationParsesSourceSmokeTest.ps1` que PARSEA en-US.hjson
  con la libreria Hjson real de tModLoader (no solo grep de claves) -> este tipo de error
  ahora falla en la suite, no al cargar el mod. (Skippea si no encuentra la instalacion.)
- Verificacion: hjson parsea OK; build 0/0; suite PASS=94.

## 2026-07-10 - Nigromante Fase 4: Grimorios Especializados (el "arma principal")

- Objetivo (spec): las criaturas dominadas deciden QUE invocas; el Grimorio equipado
  decide COMO se comporta TODO el ejercito. Misma coleccion, estilos totalmente distintos.
- Sistema: `Content/Necromancy/ISpecializedGrimoire.cs` (modificadores: SummonDamageMult,
  ReserveMult, ManaMult, MoveSpeedMult, SizeMult, DefenseDelta, Lifesteal, OnHitDebuff,
  BossEchoMult, CommonMult) + base `Content/Items/Weapons/Summoner/SpecializedGrimoire.cs`
  (logica de invocar/ciclar movida aqui desde GrimoireOfDeath + virtuals neutrales).
- Cableo: `NecromancerPlayer` rastrea el Grimorio activo (el sostenido, o el ultimo) y
  aplica ReserveMult (vida reservada), ManaMult (drenaje) y DefenseDelta. `BaseNecroMinion`
  lo lee: ModifyHitNPC escala el dano (con split BossEcho/Common para el Rey Muerto),
  OnHitNPC aplica lifesteal + debuff, y en AI aplica SizeMult (escala) y MoveSpeedMult.
  Ecos de jefe marcados con IsBossEcho.
- 10 GRIMORIOS (crafteables, uno equipado a la vez):
  Pre-HM: Basic (neutral), War (+25% dano, -8 def), Sacrifice (-40% vida reservada, +50%
  mana), Arcane (-40% mana, -15% dano), Commander (+40% velocidad, -10% dano).
  HM: Lich (lifesteal, +30% reserva), Plague (Venom on-hit, -10% dano), Swarm (-50%
  reserva, mas pequeÃ±os/debiles), Titan (+60% reserva/tamaÃ±o/dano), Void (+20% dano +
  Shadowflame, +50% mana), Dead King (ecos de jefe +100%, comunes -50%).
- Tests: `NecromancerGrimoireVariantsSourceSmokeTest` (contrato, base, 10 grimorios con su
  modificador firma + crafteo, player aplica reserva/mana/def, minion aplica dano/lifesteal/
  debuff/boss). Ajustados NecromancerGrimoire/Rank (logica ahora en la base). Suite PASS=93.
- Verificacion: build 0/0; suite PASS=93. SIN probar in-game.
- Con esto el Nigromante esta completo al 100% del spec (nucleo + coleccion + rangos/paginas
  + jefes + grimorios especializados). Pendiente: bestiario ampliado; arte real; balance.

## 2026-07-10 - El Nigromante pasa a ser subclase de MAGO (no Invocador)

- Correccion (usuario): la clase base del Nigromante es Mago. Reemplaza al Mago del
  Infinito en la v1 (via la afinidad Infinity). Encaja mejor: el drenaje de mana es una
  mecanica muy de Mago.
- Cambios:
  - `NecromancerPlayer.IsActiveNecromancer` -> gate en SoulId.Mage.
  - `ClassPromotionRules`: Necromancer pasa de Summoner a Mage. Afinidad Infinity ->
    "Necromancer" (antes Infinity Mage, que queda sin construir/oculto). Se quita
    Necromancer de las promociones de Summoner; la afinidad Shadow del Summoner queda
    sin subclase (cae al fallback).
  - Clase de dano MAGIC (para que un Mago no dispare la penalizacion de Soul con el
    Grimorio, y para que los no-muertos escalen con la magia): GrimoireOfDeath,
    BeginnerNecromancyBook y BaseNecroMinion pasan de Summon a Magic.
  - `SubclassEffectsPlayer`: Necromancer bajo Mago (+10% magia, +20 mana max para
    sostener el ejercito que drena mana).
  - Presentacion: SoulUI (especialidad/bono) y MilestonePlayer (milestone -> dano magico)
    actualizados; se quitan los bonos de invocador (minion slots/summon) obsoletos.
  - Visibilidad v1: Mago mantiene Elemental/Curse/Infinity (Infinity = ruta Necromancer);
    Summoner cambia Shadow -> Fusion (Beast/Fusion/Tech).
- Tests actualizados: PromotionRules (Infinity->Necromancer; Shadow ya no promueve),
  SubclassRuntimeGating (Necromancer requiere alma de Mago), v1 visibility (Shadow<->
  Fusion). Suite PASS=92.
- Verificacion: build 0/0; suite PASS=92. SIN probar in-game.

## 2026-07-10 - Nigromante: visibilidad de la coleccion en el HUD

- Objetivo: cerrar el bucle de coleccion con feedback -> el jugador ve cuanto lleva del
  Grimorio y a que alma apuntar.
- `NecromancerCollectionPlayer`: DominatedCount/TotalCount + NextTarget() (la criatura
  no-dominada elegible por rango mas cercana a desbloquearse, por ratio de muertes).
- `NecromancerUI`: panel mas alto + linea de coleccion -> "Dominated X/Y - Next: <Zombie>
  70/100 kills" (o "All in reach dominated"). Complementa la linea de rango/paginas/
  drenaje ya existente.
- Tests: sin nuevos (helpers cubiertos indirectamente). Suite PASS=92.
- Verificacion: build 0/0; suite PASS=92. SIN probar in-game.
- Con esto el Nigromante queda con feedback completo del bucle. Pendiente (contenido/
  polish): mas criaturas + almas de jefe (aÃ±adir al registro); panel interactivo del
  Grimorio para gestionar el loadout manualmente; balance in-game.

## 2026-07-10 - Nigromante Fase 3: Rangos del Grimorio + Paginas Activas + almas de jefe

- Objetivo (spec): el Grimorio evoluciona con la progresion. Su RANGO gatea que
  categorias de criaturas puedes dominar/invocar, y un limite de PAGINAS ACTIVAS obliga
  a preparar un loadout.
- Sistemas nuevos:
  - `Content/Necromancy/GrimoireRank.cs`: rango I..IV segun progreso (Pre-HM / post-WoF /
    post-Plantera / post-Moon Lord) y paginas activas 3/5/7/10. Nombres:
    Apprentice/Adept/Master/Supreme Lich.
  - `GrimoireEntry.RequiredRank` (1..4): las criaturas de categorias altas exigen mas
    rango. `EligibleEntries()` filtra por rango: solo puedes ciclar/invocar lo que tu
    rango permite.
  - PAGINAS ACTIVAS (`NecromancerCollectionPlayer.ActivePages`, persistente): invocar una
    criatura la vuelve pagina activa; si el loadout esta lleno se expulsa la mas antigua
    y sus no-muertos crumblean (EnsureActive + DespawnCreature). Asi no puedes tener
    todas las invocaciones a la vez -> estrategia.
  - ALMAS DE JEFE (categoria "Boss"): matar al jefe N veces -> su Boss Soul -> registrar
    -> version menor. Fase 3: King Slime -> Guardian Slime, Eye of Cthulhu -> Eye Spirit
    (almas KingSlimeSoul/EyeOfCthulhuSoul + minions GuardianSlimeMinion/EyeSpiritMinion).
- UI: NecromancerUI muestra el rango del Grimorio + paginas activas (X/Max) + drenaje.
- Tests: `NecromancerRankSourceSmokeTest` (rango por progreso, paginas 3/5/7/10,
  RequiredRank, boss echoes, ActivePages con eviction + persistencia + elegibilidad por
  rango; el Grimorio usa elegibles y activa al invocar). Suite PASS=92. +hjson.
- Verificacion: build 0/0; suite PASS=92. SIN probar in-game.
- Con esto el Nigromante tiene su bucle completo (nucleo + coleccion + rangos/paginas +
  jefes). Pendiente: mas criaturas/almas de jefe (contenido que se aÃ±ade al registro);
  UI del Grimorio (coleccion visible / gestion de loadout); balance in-game.

## 2026-07-10 - Nigromante Fase 2: Grimorio de la Muerte + sistema de Almas

- Objetivo (spec): el Nigromante progresa coleccionando almas, no armas. Dominar una
  criatura = matar N enemigos -> obtener su <Enemy> Soul -> registrarla en el Grimorio.
- Sistema (data-driven):
  - `Content/Necromancy/GrimoireRegistry.cs`: lista de criaturas (Id, enemigos fuente,
    umbral de muertes, alma, minion, categoria). Fase 2 comunes: Skeleton (default
    desbloqueado), Zombie (100 muertes), Demon Eye (75).
  - `Content/Players/NecromancerCollectionPlayer.cs`: Kills (dict NPC->muertes) +
    Unlocked (criaturas dominadas) + SelectedIndex, persistente (Save/Load).
  - `Content/Globals/NecromancerKillGlobalNPC.cs`: OnKill cuenta muertes; ModifyNPCLoot
    aÃ±ade el drop del alma via `SoulDropCondition` (1/5 una vez alcanzado el umbral y si
    no la has dominado aun).
  - Almas: `Content/Items/Souls/{EnemySoul(base),ZombieSoul,DemonEyeSoul}.cs`. Usar el
    alma como Nigromante desbloquea la criatura (consumible).
  - `Content/Items/Weapons/Summoner/GrimoireOfDeath.cs`: clic izq invoca la criatura
    seleccionada (si ReservedLifeFraction<0.9), clic der cicla la seleccion. Crafteable
    (Book + 15 Bone).
- Refactor: la IA de los no-muertos (follow/chase + validez + fade de mana) se movio a
  BaseNecroMinion (subclases solo definen stats). Nuevos minions ZombieMinion (reserva
  20%, lento) y DemonEyeMinion (reserva 10%, rapido).
- Tests: `NecromancerGrimoire` (registry, coleccion persistente, condicion de drop,
  GlobalNPC, alma desbloquea+consume, grimorio invoca/cicla). NecromancerMinionAI
  actualizado al refactor. Suite PASS=91. +hjson.
- Verificacion: build 0/0; suite PASS=91. SIN probar in-game.
- PENDIENTE (Fase 3): mas criaturas (Skeleton Archer/Mage, Spectral Knight, Abomination,
  corruptas, inframundo) + almas de JEFE (versiones menores: King Slime->Guardian Slime,
  etc.); UI del Grimorio (coleccion visible); balance.

## 2026-07-10 - Nigromante Fase 1: Vida Reservada + drenaje de mana (rediseÃ±o del nucleo)

- Objetivo (spec del usuario, reemplaza al Mago del Infinito en la v1): el Nigromante NO
  usa minion slots. Cada no-muerto reserva vida maxima y drena mana; sin mana crumblean
  los mas debiles primero.
- RediseÃ±o del nucleo (Fase 1):
  - `NecromancerPlayer`: quita MaxNecroSlots/UsedNecroSlots. Cuenta no-muertos ->
    ReservedLifeFraction (suma de ReservePercent, tope 90%) -> baja statLifeMax2. Suma
    ManaDrain; cada segundo drena mana y si llega a 0 despawnea el mas debil
    (DespawnWeakest por menor ReservePercent). ShadowAffinity/Bone Conduit/milestones
    alivian la reserva.
  - `BaseNecroMinion`: SlotCost -> ReservePercent; ya no se auto-mata sin mana (solo
    fade); el player gestiona los despawns.
  - SkeletonMinion: ReservePercent 15. BeginnerNecromancyBook: invoca mientras
    ReservedLifeFraction < 0.9 (sin slots). UI (Necromancer/SoulUI) muestran "Reserved
    life %" + nÂº de no-muertos.
- Tests: `NecromancerReservedLife` (nuevo: sin slots, reserva vida, despawn del mas
  debil, base no se auto-mata); NecromancerFlow y PassiveRuntimeEffects (Bone Conduit)
  actualizados al nuevo diseÃ±o. Suite PASS=89.
- Verificacion: build 0/0; suite PASS=89. SIN probar in-game.
- PENDIENTE (fases del spec): Fase 2 = Grimorio de la Muerte + sistema de Almas (matar N
  -> drop de <Enemy> Soul -> registrar en el Grimorio -> desbloquea la criatura);
  Fase 3 = mas criaturas + almas de jefe (versiones menores). Balance in-game.

## 2026-07-10 - Mago de Maldiciones: la rama Curse moldea la mecanica de Corrupcion

- Objetivo: que la rama de pasivas Curse moldee la mecanica (energia/corrupcion/burst),
  como Defensa->aura y Elemental->afinidad. Se mantuvieron los 8 nombres de nodo y sus
  stats magicos planos en EterniaStatsPlayer (lo exigen los tests) y se AÃ‘ADIO el
  moldeado en CursedMagePlayer (leido via nuevo helper HasCurse).
- Mapeo (efecto plano + rol de mecanica, gated a Cursed Mage promovido):
  - Dark Ritual: +3% curse power - +1 regen de Energia Maldita.
  - Cursed Blood: +15% cursed dmg - la Corrupcion da mas dano magico (+0.125%/pt).
  - Doom Bringer: +12% magic dmg - la Corrupcion da mas vel. lanzamiento (+0.05%/pt).
  - Withering Curse: +5 pen - reduce a la MITAD la perdida de defensa por Corrupcion.
  - Soul Rot: +5 pen - menos perdida de vida max por Corrupcion (c/8 en vez de c/5).
  - Blight: +8% magic dmg - +50% a la explosion del Cursed Burst.
  - Malediction: +8% crit - el Burst refunde mas Energia (70) y el Colapso empieza mas
    tarde (190 en vez de 175).
  - Forbidden Hex: +10% duracion de debuff (rol de maldicion, sin cambios).
- Consecuencia de diseÃ±o: invertir en Curse te deja empujar mas la Corrupcion (menos
  castigo) y sacarle mas provecho (mas dano/regen/burst) -> profundiza el riesgo/
  recompensa. Sin tocar el conteo de nodos ni EterniaStatsPlayer.
- Tests: CursedMageMechanic ampliado (HasCurse + los 7 nodos que moldean). Suite PASS=89.
- Verificacion: build 0/0; suite PASS=89. SIN probar in-game.
- Con esto el Mago de Maldiciones esta COMPLETO (mecanica 2 fases + arsenal 12 + rama
  Curse que la moldea). Pendiente global: balance in-game; arte real.

## 2026-07-10 - Mago de Maldiciones: arsenal de 12 armas (Energia + Corrupcion)

- Objetivo (spec): armas que giran en torno a administrar recursos, no solo dano.
  Pre-HM enseÃ±an a manejar Energia Maldita; HM aÃ±aden Corrupcion (riesgo/recompensa).
- Arquitectura: interfaz `Content/Items/ICurseWeapon.cs` (EnergyCost + BurstMultiplier),
  clase base `Content/Items/Weapons/Magic/CurseWeapon.cs` (CanUseItem gatea por energia;
  Shoot consume energia y en HM suma CorruptionPerCast; ModifyWeaponDamage escala con
  corrupcion), y 2 proyectiles compartidos: `CurseBolt` (refund de energia + AoE
  opcional, ai[0]=refund/ai[1]=AoE) y `CurseOrb` (orbe perseguidor que sube corrupcion
  al golpear y escala con ella). No subclass-locked (el Soul + el gate de energia ya los
  mantienen solo-Mago).
- PRE-HARDMODE (5, solo Energia): Initiate's Grimoire (14, refund) -> Void Rod (20,
  perfora+refund) -> Forbidden Tome (24, AoE+refund por grupo) -> Eclipse Staff (10,
  rapido/drena) -> Abyssal Codex (40, alto coste).
- HARDMODE (7, +Corrupcion): Grimoire of Sin (60, poca corrupcion+refund) -> Cursed
  Staff (68, x1.3 si corrupcion>50) -> Tome of the Abyss (78, AoE) -> Doom Orb (50, orbe
  perseguidor que sube corrupcion y escala con ella) -> Book of Collapse (95, x1.5 si
  corrupcion>150) -> Scepter of the End (115, mucha corrupcion, +0.3%/pt) -> Necronomicon
  of Eternia (140, +0.4%/pt, BurstMultiplier x1.5; se craftea desde el Scepter).
- Wire: `CursedMagePlayer.ActivateBurst` lee el BurstMultiplier del arma sostenida (el
  Necronomicon amplifica la explosion). `CursedMageUI` ahora muestra un mini-panel de
  Energia pre-HM cuando sostienes un ICurseWeapon (feedback del recurso en la fase de
  entrenamiento).
- Tests: `CurseArsenalSourceSmokeTest` (12 armas extienden CurseWeapon, EnergyCost,
  crafteo, no-lock, dano exacto, HM genera corrupcion; base consume energia + corrupcion
  gated a Cursed Mage + escala; escalados de Cursed Staff/Book of Collapse/Necronomicon).
  Suite PASS=89. +hjson.
- Verificacion: build 0/0; suite PASS=89. SIN probar in-game.
- Con esto el Mago de Maldiciones tiene mecanica + arsenal. Pendiente: rama de pasivas
  Curse que moldee la mecanica (reducir castigos, mas regen, potenciar el Burst); balance
  in-game.

## 2026-07-10 - Mago de Maldiciones: rediseÃ±o de la mecanica en dos fases (spec usuario)

- Objetivo (spec del usuario): dos fases claras. PRE-HARDMODE (cualquier Mago): solo
  Energia Maldita con regen FIJA; sin Corrupcion ni Burst (entrenamiento del recurso).
  HARDMODE (Cursed Mage promovido): se desbloquea todo.
- Cambio de mecanica (autorizado por el spec) en `CursedMagePlayer`:
  - Gate nuevo `IsActiveMage()` (energia existe para cualquier Mago) vs
    `IsActiveCursedMage()` (corrupcion/burst). `ConsumeEnergy` ahora permite gastar a
    cualquier Mago (armas de maldicion funcionan pre-HM).
  - `TotalCorruption` = 0 salvo Cursed Mage promovido -> pre-HM sin corrupcion aunque
    lleves accesorios de maldicion.
  - Regen de energia: FIJA pre-HM (PreHardmodeRegen=3); en HM escala con Corrupcion
    (1..12) + milestones.
  - Corrupcion = riesgo/recompensa continuo (antes casi todo era via Burst):
    RECOMPENSA +0.25%/pt dano magico y +0.1%/pt vel. lanzamiento; RIESGO -def (/20),
    -vida max (/5), +dano recibido (endurance -0.15%/pt); COLAPSO: DoT fuerte >=175.
  - Cursed Burst REDISEÃ‘ADO: de buff sostenido (+40% 10s + backlash) a EXPLOSION
    instantanea que gasta TODA la corrupcion: dano = 40 + corrupcion*4 en area
    (radio 220+corrupcion), resetea la corrupcion temporal a 0 y refunde 40 de energia.
    Escala con la corrupcion gastada.
- UI: CursedMageUI ajustada (se quito el estado de burst sostenido; muestra "Press V for
  Cursed Burst" a partir de BurstMinCorruption).
- Tests: `CursedMageBootstrap` actualizado (regen fija pre-HM + baseline HM; ConsumeEnergy
  para cualquier Mago); nuevo `CursedMageMechanicSourceSmokeTest` (2 gates, corrupcion
  gated, fase pre-HM sale temprano, recompensa+riesgo+colapso, burst-explosion escalado
  + reset + refund). Suite PASS=88.
- Verificacion: build 0/0; suite PASS=88. SIN probar in-game.
- Pendiente: rama de pasivas Curse que moldee la mecanica (reducir castigos, mas regen,
  potenciar el Burst, debuffs al golpear); arsenal de maldicion pre-HM (armas que gastan
  Energia, no subclass-locked) + HM; UI de energia pre-HM (marcador de arma de maldicion).

## 2026-07-10 - Mago Elemental: arsenal de 15 armas magicas elementales

- Objetivo (spec): armas asociadas a un elemento desde que se obtienen. Pre-HM funcionan
  como armas elementales normales; en HM la Afinidad Elemental las modifica. El mismo
  arsenal juega distinto por afinidad.
- Arquitectura: UN proyectil `Content/Projectiles/ElementalArsenalBolt.cs` parametrizado
  por elemento en ai[0] (aplica el efecto base -quemar/ralentizar/electrificar/pierce/
  burst- a cualquier lanzador, asi que sirve pre-HM). Clase base
  `Content/Items/Weapons/Magic/ElementalStaff.cs` que dispara ese bolt; las armas de
  "afinidad/ciclo" (Element = -1) disparan el elemento ACTIVO del Elementalist (o uno
  aleatorio si no esta promovido). La capa de Afinidad Elemental (globales previos)
  superpone el efecto de la afinidad activa en HM sobre CUALQUIER arma magica -> el
  mismo arma se juega distinto por elemento.
- PRE-HARDMODE (7): Ember Spark (18, Fuego, craft) -> Boreal Staff (25, Hielo, cofres de
  hielo) -> Spark Rod (29, Rayo, Rey Slime) -> Gale Scepter (34, Viento, craft) ->
  Granite Core (40, Tierra, bioma granito) -> Magma Tome (47, Fuego, craft hellstone) ->
  Elemental Sage Scepter (56, ciclo, Skeletron; mejor arma magica pre-HM).
- HARDMODE (8): Phoenix Staff (72, Fuego, craft) -> Glacial Scepter (80, Hielo, craft) ->
  Storm Orb (88, Rayo, craft) -> Hurricane Staff (96, Viento, Piratas) -> Seismic
  Scepter (104, Tierra, Golem) -> Grimoire of the Five Elements (118, ciclo, craft desde
  los 5 bastones HM) -> Cataclysm Staff (135, ciclo, Pilar Nebulosa) -> Heart of Gaia
  (155, ciclo, post Moon Lord, arma definitiva).
- Obtencion: `Content/Globals/ElementalDropsGlobalNPC.cs` (King Slime->Spark Rod,
  Skeletron->Sage Scepter, granito->Granite Core, Piratas->Hurricane, Golem->Seismic,
  Pilar Nebulosa->Cataclysm) y `Content/Systems/ElementalChestLoot.cs` (Boreal Staff en
  cofres del bioma de hielo, detectado muestreando bloques de nieve/hielo). Drop-only:
  Boreal, Spark Rod, Granite Core, Sage Scepter, Hurricane, Seismic, Cataclysm.
- No subclass-locked (son armas magicas; cualquier Mago las usa). Placeholder de textura:
  todas reusan ElementalApprenticeStaff; el bolt reusa FireBoltProjectile (tintado por
  elemento via GetAlpha/dust).
- Tests: `ElementalArsenalSourceSmokeTest` (15 armas: extienden ElementalStaff, elemento
  correcto, dano monotono exacto, crafteo vs drop-only; el bolt Magic keyed por ai[0]
  con efecto base; drops + cofre de hielo). +hjson. Suite PASS=87.
- Verificacion: build 0/0; suite PASS=87. SIN probar in-game.
- Con esto el Mago Elemental esta completo (mecanica + arbol 5 sub-ramas + Maestria HM +
  arsenal). Pendiente global: balance in-game; arte real.

## 2026-07-10 - Mago Elemental: nodos HM de Maestria (cambio rapido + surge al cambiar)

- Objetivo (spec/usuario): nodos exclusivos de Hardmode para cambiar de afinidad mas
  rapido y ganar bonos temporales al cambiar.
- Mecanica (ElementalistPlayer): el cambio de elemento ahora tiene un cooldown base de
  45 ticks (0.75s) -- `SwitchTimer`, ticked en PostUpdate, gatea ChangeNote. Al cambiar,
  si tienes Momentum Shift se enciende un `SurgeTimer` (surge) que da +dano magico
  temporal en PostUpdateEquips.
- Sub-rama nueva "Elemental Mastery" (AffinityType "Elemental", 3 nodos, transversal a
  los elementos; rutea a ElementalAffinity como el resto):
  - Elemental Flux: -20 ticks al cooldown de cambio.
  - Momentum Shift: al cambiar, surge de +15% dano magico por 3s.
  - Grand Attunement: -15 ticks mas (min 8), y el surge sube a +25% por 5s.
  Leidos via `ElementalistPlayer.HasElementNode(...)` (solo importan promovido = HM).
- Tests: ElementalBranches ampliado (3 nodos Mastery + SwitchTimer/SurgeTimer). Ajustes:
  PassiveTreeDepth (Mage 39->42), PassiveRuntimeCoverage (acepta HasElementNode como
  wrapper de HasActivePassive). Suite PASS=86.
- Verificacion: build 0/0; suite PASS=86. SIN probar in-game.
- Nota: el cambio de elemento paso de instantaneo a 0.75s de cooldown base (evita spam y
  da sentido a los nodos de velocidad). Pendiente: arsenal de armas magicas del
  Elementalist; balance in-game.

## 2026-07-10 - Mago Elemental: el ramo de pasivas en 5 sub-ramas elementales

- Objetivo (spec): la rama "Elemental" se especializa por elemento. Cada sub-rama mejora
  un elemento; en HM tambien potencian la afinidad activa.
- Estructura: se reemplazo la cadena unica de 8 nodos genericos (Elemental Control...
  Storm Caller) por 5 sub-ramas (AffinityType Fire/Ice/Lightning/Wind/Earth), cada una
  una cadena de 3 nodos (15 en total). Cada elemento es su propia espiga en el arbol
  radial (5 sub-ramas visibles).
- Promocion intacta: `ProgressionService.AddAffinity` rutea las 5 afinidades
  elementales a `ElementalAffinity`, asi que invertir en CUALQUIER elemento sigue
  promoviendo a Elementalist (no se toco ClassPromotionRules ni el snapshot).
- Nodos (efecto pre-HM en EterniaStatsPlayer + sinergia HM en los globales):
  - Fuego: Kindling (+6% mag), Ember Fury (+8%; HM quemadura mas larga 240->360),
    Pyromancer (+10%; HM bono vs quemados 1.15->1.30).
  - Hielo: Frost Touch (+6%), Deep Freeze (+10% crit), Absolute Zero (+8%; HM congela
    mas seguido 1/8 -> 1/4).
  - Rayo: Static Charge (+6%), Chain Master (+8%; HM arco en cada golpe), Tempest
    (+8% dmg/+8% crit; HM un arco extra).
  - Viento: Zephyr (+5% dmg, -5% mana), Gale Force (-10% mana; HM +2 pierce), Tempest
    Winds (+12%; HM proyectiles aun mas rapidos 1.25->1.4).
  - Tierra: Stone Skin (+5 def), Tremor (+8%; HM burst mayor), Tectonic (+8 def, +10%;
    HM explosiones aun mayores).
- UI: PassiveUI colorea las 5 afinidades (Fire/Ice/Lightning/Wind/Earth); la lista
  blanca v1 las incluye (mas "Elemental" para el medidor de la barra). El medidor
  lateral sigue siendo un unico "Elemental" (afinidad total hacia la promocion).
- Sinergias HM leidas via `ElementalistPlayer.HasElementNode(nodo)` en los globales.
- Tests: `ElementalBranchesSourceSmokeTest` (5 sub-ramas, ruteo a ElementalAffinity,
  sinergias HM). Ajustados PassiveTreeDepth (Mage 32->39; sin los 2 nodos viejos),
  PassiveRuntimeEffects (15 nodos nuevos), v1 visibility (+5 elementos). Suite PASS=86.
- Verificacion: build 0/0; suite PASS=86. SIN probar in-game.
- Pendiente: nodos exclusivos de HM adicionales (cambio de afinidad mas rapido, bonos
  al cambiar), arsenal de armas magicas del Elementalist, balance in-game.

## 2026-07-10 - Mago Elemental: Afinidad Elemental (5 elementos que remodelan la magia)

- Objetivo (spec del usuario): el Elementalist domina 5 elementos. En hardmode (ya
  promovido) puede cambiar libremente de afinidad; la afinidad activa modifica el
  comportamiento de PRACTICAMENTE TODAS las armas magicas. Pre-hardmode: sin afinidad,
  solo se especializa via arbol (pendiente el rediseÃ±o del ramo elemental).
- Base existente extendida: `ElementalistPlayer` pasa de 3 a **5 elementos** (se aÃ±aden
  Viento y Tierra): WindAffinity/EarthAffinity + niveles + Save/Load + colores +
  ultimates (CYCLONE empuja enemigos, EARTHQUAKE golpea en area). Se conserva toda la
  API previa (carga, GainAffinity, ultimates con teclas R/Z).
- Efectos de stat de la afinidad activa (`ElementalistPlayer.PostUpdateEquips`, gated a
  Elementalist): Fuego +12% dano magico; Viento -15% mana + 15% vel. de lanzamiento;
  Tierra +12 defensa y sin retroceso mientras empuÃ±a magia. (Hielo/Rayo son on-hit.)
- NUEVO nucleo (el spec): la afinidad remodela TODAS las armas magicas via globales:
  - `Content/Globals/ElementalAffinityGlobalProjectile.cs` (solo magia de un Elementalist
    activo): OnHit -> Fuego Quemadura; Hielo Escarcha+Chilled+chance Congelar; Rayo
    Electrified + arco a un enemigo cercano (ChainLightning); Tierra explosion en area
    (EarthBurst). ModifyHitNPC -> Fuego +15% vs enemigos quemados. OnSpawn -> Viento +1
    penetracion.
  - `Content/Globals/ElementalAffinityGlobalItem.cs`: Rayo/Viento -> proyectiles +25%
    mas rapidos (ModifyShootStats).
- UI: ElementalistUI muestra los 5 pills (Viento/Tierra aÃ±adidos, panel mas alto); el
  SoulUI ya mostraba elemento+carga; especialidad actualizada.
- Tests: `ElementalAffinitySourceSmokeTest` (5 elementos, Save, stats por afinidad,
  globales de magia con on-hit por elemento + fuego/viento + velocidad). Suite PASS=85.
- Verificacion: build 0/0; suite PASS=85. SIN probar in-game.
- Pendiente (proximas pasadas): rediseÃ±ar el ramo de pasivas "Elemental" en 5
  sub-ramas (Fuego/Hielo/Rayo/Viento/Tierra) + nodos exclusivos de hardmode; arsenal de
  armas magicas del Elementalist; balance in-game.

## 2026-07-10 - Alcance v1: ocultar en el arbol de pasivas las subclases no-v1

- Objetivo (usuario): para la v1, mostrar solo 3 subclases por clase base en el arbol
  de pasivas. Guerrero: Sangrado/Combo/Defensa (Espadachin/Peleador/Escudero). Mago,
  Rango e Invocador: 3 de cada, ocultar el resto. NO borrar codigo: solo esconder.
- Implementacion (`Content/UI/PassiveUI.cs`): lista blanca unica `V1VisibleAffinities`
  (12 afinidades) + helper `IsAffinityVisible`. Se filtra en:
  - `GroupPassivesByAffinity` -> las ramas radiales del arbol.
  - `GetAffinities` -> los medidores de afinidad de la barra lateral.
  Como las ramas ocultas no se dibujan, no se pueden invertir puntos en ellas -> no se
  gana su afinidad -> no se puede promover a esas subclases (el gating de la v1 sale
  gratis). Nada del registro/mecanicas/armas de las subclases ocultas se toca.
- Visibles v1: Guerrero {Bleed, Combo, Defense}; Mago {Elemental, Curse, Infinity};
  Rango {Energy, Bow, Gun}; Invocador {Beast, Tech, Shadow}.
- Ocultas: Precision (Yoyo), Rage (Berserker), Control (Stunner), Arcane (Arcane Bard),
  Music (Virtuoso), Fusion (Advanced Summoner). Re-activar una = aÃ±adir su afinidad a
  la lista blanca.
- Tests: `PassiveTreeV1VisibilitySourceSmokeTest` fija la lista blanca (12 visibles, 6
  ocultas) y que ambos draws filtran por IsAffinityVisible. Suite PASS=84.
- Verificacion: build 0/0; suite PASS=84. SIN probar in-game.

## 2026-07-10 - Escudos: linea de hardmode + obtencion + escudo de promocion al aura

- Objetivo (usuario): meter "todo lo demas" del Escudero salvo el recurso de
  Resistencia. Hecho: linea de escudos de hardmode, 2Âª pasada de obtencion, y convertir
  el TrainingShield (premio de promocion) a la mecanica de aura.
- LINEA HARDMODE (6, crafteables salvo lo indicado, Generic, NO subclass-locked):
  Mythril Bulwark (60, HM ore, Frostburn) -> Hallowed Bulwark (74, Hallow, Cursed
  Inferno) -> Nightfall Barrier (88, Eclipse/Broken Hero Sword, Ichor) ->
  Plaguebringer Wall (104, Chloro+Beetle Husk, Venom+Cursed Inferno) -> Luminite
  Barrier (128, Luminite, Ichor + regen aliados) -> Eternal Aegis (156, capstone
  Eternia, Shadowflame+Ichor+regen; se craftea desde Luminite Barrier + 4 fragmentos).
  DPS de aura ~225 (Mythril) a ~670 (Eternal), x1.8 con el Escudero.
- OBTENCION 2Âª pasada (`Content/Globals/ShieldDropsGlobalNPC.cs`,
  `Content/Systems/ShieldChestLoot.cs`, `tests/ShieldObtentionSourceSmokeTest.ps1`):
  - Drop-only (sin receta): Corrupt Shield <- Brain of Cthulhu (1/2) y Eater of Worlds
    (OnKill 1/2, con guarda de ultimo segmento).
  - Crafteable + drop bonus: Hallowed Bulwark <- jefes mecanicos (1/4); Nightfall
    Barrier <- Mothron (1/4); Plaguebringer Wall <- Plantera (1/3).
  - Cofre bonus: Glacial Shield sembrado en cofres subterraneos (no-Dungeon), sigue
    crafteable.
- TrainingShield (premio de promocion Guardian): convertido a IShieldWeapon/aura
  (Generic, dmg 55, pulse 15, radio 90), sigue LightRed, no-crafteable y locked a
  Guardian (CanUseItem + tooltip). Es el escudo insignia del Escudero, entra en
  hardmode. Se beneficia del moldeado del arbol de Defensa. Compatible con los tests
  de balance/promocion (no verifican DamageType).
- Tests: ShieldArsenal reescrito -> valida ambas lineas (dano monotono + tope por tier,
  channel, aura Generic, no-swing, una sola aura, no-lock, efecto de personalidad,
  drop-only sin receta) + que HM supera a pre-HM; ShieldObtention valida el mapeo
  jefe->escudo, el cofre y el no-crafteo. Suite PASS=83.
- Verificacion: build 0/0; suite PASS=83. SIN probar in-game.
- Pendiente unico pedido fuera: recurso de Resistencia.

## 2026-07-10 - El arbol de Defensa moldea el aura del Escudero

- Objetivo (usuario): mejorar la rama de pasivas de Defensa para el Escudero. Se
  mantuvo la identidad tanque (todos los nodos siguen dando def/DR/vida plana en
  EterniaStatsPlayer -- lo exige PassiveTreeDepth y es el fantasy del Guardian) y
  ADEMAS cada nodo ahora moldea el aura del escudo (gated a Guardian activo).
- Mapeo (leido en GuardianPlayer via HasDefensePassive, solo si IsActiveGuardian):
  - DaÃ±o de aura: Iron Wall +10%, Fortress Body +15%, Aegis +20% (sobre el +25% base
    del Escudero + escalado con Defensa).
  - Radio de aura: Shield Training +10%, Bulwark +15% (sobre el +15% base).
  - Velocidad de pulso: Unbreakable y Stonewall, cada uno *0.85 (con ambos ~28% mas
    rapido). Nuevo AuraPulseMultiplier(), usado por el proyectil.
  - Efecto por pulso: Last Bastion -> el aura tambien te cura un poco cada pulso
    (ApplyGuardianAuraPulse, solo en el cliente del owner).
- No se toco el conteo de nodos (WarriorPassives sigue en 49) ni el keystone
  (Immovable Object queda como tanque puro); solo se enriquecieron descripciones +
  logica de aura. Los efectos planos permanecen para cualquier Guerrero; el moldeado
  del aura es exclusivo del Escudero.
- Tests: ShieldAura verifica que GuardianPlayer lee los 8 nodos de Defensa para el
  aura y que el proyectil usa AuraPulseMultiplier + ApplyGuardianAuraPulse. Suite
  PASS=82.
- Verificacion: build 0/0; suite PASS=82. SIN probar in-game.

## 2026-07-10 - Balance de escudos: viables para matar jefes (DPS + Escudero + guardia)

- Objetivo (usuario): que los jugadores tambien puedan derrotar JEFES con escudos, no
  solo hacer control de grupos. El cuello de botella era el DPS a un solo objetivo.
- Radio: subido en dos pasos a peticion del usuario. Ahora Wooden 72 ... Holy 104 px
  (~4.5 a ~6.5 tiles); el Escudero suma +15% encima.
- Knockback: los pulsos ahora aplican knockback (Item.knockBack 0->3 por escudo, el
  pulso usa Projectile.knockBack en vez de 0f). Con el radio grande el empujon no saca
  al enemigo del aura: queda orbitando en el borde, recibiendo dano sin tocarte. Los
  jefes son resistentes al knockback (comportamiento vanilla).
- DPS a un objetivo (dano de aura = dano / intervalo de pulso). Se subio dano y se
  acelero el pulso, y luego se subio el dano otra vez (~+60%) a peticion del usuario:
  - Wooden 6->16 (/20t, ~48 DPS); Iron 9->21 (~63); Corrupt 11->27 (/18, ~90,
    +Ichor); Glacial 12->31 (~103, +Slow); Ember 14->36 (/16, ~135, +fuego); Holy
    16->44 (~165, +regen). Con el Escudero (arbol completo ~1.8x) el Holy ronda ~300
    DPS de aura en area. Caps del test subidos a 20/26/32/36/42/50.
- Payoff del Escudero (GuardianPlayer.AuraDamageMultiplier): ahora +25% PLANO de dano
  de aura (es su arma) + escalado con Defensa +1%/4 def. Un Escudero a 40 def -> +35%;
  el Holy Shield en su mano ~= 90*1.35 ~ 121 DPS de aura.
- Bonus de GUARDIA (nuevo `Content/Players/ShieldPlayer.cs`, cualquier clase): mientras
  el aura este activa (posee el DefensiveAuraProjectile) -> +10% endurance. Permite
  tanquear el "abrazo" al jefe. Se prefirio sobre knockback (que empujaria enemigos
  fuera del radio pequeÃ±o).
- Tests: caps de dano del ShieldArsenal subidos (12/15/18/20/24/28); ShieldAura verifica
  el +25% plano del Escudero y el guard DR de ShieldPlayer. Suite PASS=82.
- Verificacion: build 0/0; suite PASS=82. SIN probar in-game (numeros a validar).

## 2026-07-10 - Fix: los escudos (Generic) ya no disparan la penalizacion de Soul

- Sintoma (reportado por el usuario): al usar un escudo (p. ej. Corrupt Shield) el
  sistema de Soul lo trataba como "arma de otra clase" y aplicaba la penalizacion de
  muerte (SoulViolation), matando al jugador.
- Causa: `SoulRules.IsWeaponAllowed` mapea DamageClass -> clase. Un escudo es
  DamageClass.Generic, que no es Melee/Ranged/Magic/Summon, asi que TODA clase lo
  rechazaba (isMelee/isMagic/... = false) -> penalizacion. Contradecia el diseÃ±o
  ("cualquier clase puede usar escudos").
- Arreglo (sin quitar la penalizacion): un arma class-neutral (DamageClass.Generic)
  no pertenece a ninguna clase, por lo que nunca traiciona a un Soul -> se permite
  para todos. Se uso igualdad EXACTA (`item.DamageType == DamageClass.Generic`), no
  CountsAsClass, porque toda clase real deriva de Generic y CountsAsClass(Generic)
  haria pasar tambien a una espada melee.
- Nota de compatibilidad: el test de comportamiento compila SoulRules.cs en
  aislamiento (solo con SoulId.cs), por eso el fix NO referencia IShieldWeapon; usa
  solo DamageClass.Generic (disponible en esa compilacion).
- Tests: `SoulRulesBehaviorSmokeTest` amplia con aserciones runtime (Generic permitido
  por Warrior/Ranger/Mage/Summoner y es combat item). Suite PASS=82; el test de
  comportamiento compila+ejecuta la logica real y pasa.
- Archivos: Content/Souls/SoulRules.cs, tests/SoulRulesBehaviorSmokeTest.ps1.

## 2026-07-10 - Subclase Escudero: categoria de arma ESCUDO con Aura Defensiva

- Objetivo (spec del usuario): los Escudos son una categoria de arma distinta. Clic
  izquierdo mantenido levanta el escudo; tras ~0.5s proyecta un Aura Defensiva que hace
  dano continuo a enemigos en un radio pequeÃ±o mientras se sostenga; al soltar
  desaparece. No hay golpe melee tradicional. Cualquier clase puede usarlos; el
  Escudero (Guardian) saca el maximo.
- Infra nueva: `Content/Items/IShieldWeapon.cs` (interfaz: AuraPulseInterval,
  AuraRadius, AuraColor, OnAuraHit, OnAuraPulse) y
  `Content/Projectiles/Guardian/DefensiveAuraProjectile.cs` (proyectil canalizado:
  spin-up 30 ticks, se pega al owner, pulsos de dano manuales Generic por radio, aplica
  efecto del escudo, se mata al soltar el canal; solo el owner hace dano para MP).
- Payoff del Escudero: `GuardianPlayer.AuraDamageMultiplier()` (aura escala con Defensa,
  +1%/5 def) y `AuraRadiusMultiplier()` (+15% radio), solo si IsActiveGuardian.
- LINEA DE ESCUDOS pre-hardmode (6, crafteables, NO subclass-locked, Generic):
  Wooden Shield (6, aura fisica basica) -> Iron Shield (9, mas dano) -> Corrupt Shield
  (11, Ichor = debilita defensa enemiga) -> Glacial Shield (12, Slow+Frostburn) ->
  Ember Shield (14, En llamas) -> Holy Shield (16, daÃ±a + regen ligera a aliados via
  OnAuraPulse). DaÃ±o de aura monotono creciente.
- Cada escudo: Item.channel=true, noMelee, useStyle Shoot, dispara UNA aura persistente
  (guarda ownedProjectileCounts[type]==0), UseSound=null (evita sonido repetido).
- Tests: `ShieldAuraSourceSmokeTest` (canal, spin-up 30, Kill al soltar, pulsos Generic,
  lee IShieldWeapon, aplica efectos, payoff Guardian con Defensa) y
  `ShieldArsenalSourceSmokeTest` (6 escudos: IShieldWeapon, channel, aura Generic,
  no-swing, una sola aura, crafteo, no-lock, efecto de personalidad, dano monotono).
- Verificacion: build 0/0; suite PASS=82. SIN probar in-game.
- Pendientes (proximas pasadas): rediseÃ±ar la rama de pasivas de Defensa para que
  moldee el aura (dano/radio/efectos/duracion de guardia); recurso de Resistencia;
  linea de escudos de hardmode; 2Âª pasada de obtencion (drops/cofres); convertir el
  TrainingShield (premio de promocion) al aura; UI/HUD del aura; arte real.

## 2026-07-10 - Obtencion 2Âª pasada del arsenal de puÃ±os (drops de jefe/evento/cofre)

- Objetivo (spec del usuario): igual que el Espadachin, atar las armas de puÃ±os al
  jefe/zona/evento que les corresponde en vez de un simple gate de materiales.
- Archivos nuevos: `Content/Globals/FighterDropsGlobalNPC.cs` (drops via ModifyNPCLoot
  + OnKill), `Content/Systems/FighterChestLoot.cs` (semilla en cofres subterraneos),
  `tests/FighterObtentionSourceSmokeTest.ps1`. Sin receta ahora: ProspectorsGauntlets
  y BloodfeastGauntlets (se les quito AddRecipes).
- DROP-ONLY (sin receta):
  - Bloodfeast Gauntlets (final pre-WoF) -> jefe del mal: Brain of Cthulhu (1/2 via
    ModifyNPCLoot) y Eater of Worlds (1/2 via OnKill, con guarda de ultimo segmento
    para que un gusano no lo suelte por cada cabeza). Espeja a DreadReaver.
  - Prospector's Gauntlets (oro) -> cofres subterraneos (no-Dungeon, ~1/4 de hasta 3
    cofres en PostWorldGen) + goteo de Undead Miner (1/8, tematico minero). Espeja a
    BonewardenSabre (cofre + goteo).
- CRAFTEABLE + drop bonus (doble via):
  - Thornfist Gauntlets -> Queen Bee (1/3).
  - Nightfall Gauntlets -> Mothron / Eclipse Solar (1/4).
  - Plaguebringer Fists -> Plantera (1/3).
- Reserva de espacio: FighterChestLoot excluye el Dungeon (ese espacio es del
  Bonewarden Sabre del Espadachin).
- Tests: FistArsenal ahora marca DropOnly (Prospector's/Bloodfeast) y verifica que NO
  son crafteables; FighterObtention valida el mapeo jefe->arma, el cofre y el
  no-crafteo. Suite PASS=80.
- Verificacion: build 0/0; suite PASS=80. SIN probar in-game.

## 2026-07-10 - Arsenal completo de puÃ±os del Peleador (pre + hardmode) con efectos

- Objetivo (spec del usuario): las armas del Peleador representan presion constante a
  corto alcance, NO golpe unico devastador. Todas comparten mecanicas base; solo
  cambian stats, tier y un efecto secundario. Regla central: **un arma NUNCA toca el
  Combo** -- el Combo lo potencia solo la subclase; las armas evolucionan en
  dano/velocidad/efecto.
- Mecanicas base compartidas (todas): lanzan `FighterPunchProjectile` (+1 Combo por
  golpe, mecanica de distancia 100%->50%), Melee, useTime bajo (rapidas), knockback
  muy bajo (<=3), crafteables, NO subclass-locked.
- Infra nueva: `Content/Items/IFistWeapon.cs` (interfaz marcadora con
  `OnPunchHit(owner, target)` de cuerpo vacio por defecto). El puÃ±etazo, al golpear,
  lee el arma equipada (`HeldItem.ModItem is IFistWeapon`) y ejecuta su efecto
  secundario -- que jamas modifica el Combo.
- LINEA PRE-HARDMODE (6): Padded Fists (8, inicio, sin efecto) -> Iron Knuckles (11,
  mineral) -> Prospector's Gauntlets (15, oro) -> Thornfist Gauntlets (17, jungla,
  Envenenado) -> Molten Knuckles (20, inframundo, En llamas) -> Bloodfeast Gauntlets
  (24, final pre-WoF, robo de vida ligero).
- LINEA HARDMODE (6): Mythril Brawlers (42, mineral HM, Quemadura Helada) -> Hallowed
  Knuckles (54, bioma/Hallow, Fuego Maldito) -> Nightfall Gauntlets (64,
  evento/Eclipse via Broken Hero Sword, Icor) -> Plaguebringer Fists (78, jefe/Chloro
  +Beetle Husk, Veneno+Fuego Maldito) -> Luminite Knuckles (98, Luminite, Icor + robo
  de vida) -> Eternal Fury (116, capstone Eternia, Shadowflame+Icor+robo de vida;
  se craftea desde Luminite Knuckles + 4 fragmentos).
- Cableo: `FighterPunchProjectile.OnHitNPC` invoca `IFistWeapon.OnPunchHit` tras
  sumar Combo. Efectos por AddBuff (OnFire/Poisoned/Frostburn/CursedInferno/Ichor/
  Venom/ShadowFlame) o lifesteal (statLife+HealEffect con probabilidad).
- Tests: `FistArsenalSourceSmokeTest` reescrito -> valida ambas lineas (dano
  monotono + tope por tier, useTime<=15, kb<=3, crafteo, no subclass-lock, efecto via
  IFistWeapon.OnPunchHit, y que NINGUN arma manipula el Combo en codigo) + que el
  puÃ±etazo cablea OnPunchHit.
- Verificacion: build 0/0; suite PASS=79. SIN probar in-game.
- Pendientes: numeros/efectos a tunear; arte real de cada arma (todas reusan el
  placeholder TrainingGauntlet); drops de jefe/evento y cofres (2Âª pasada de
  obtencion, como se hizo con el Espadachin) aun no hechos -- por ahora todo es
  crafteo.

## 2026-07-10 - Peleador pre-hardmode: Combo como CONTADOR + armas de puÃ±os

- Objetivo (spec del usuario): en pre-hardmode el jugador ya usa armas de puÃ±os y
  aprende el Combo, pero el Combo NO da nada (solo contador). Al promover a Peleador
  (post Muro de Carne) el MISMO combo empieza a interactuar con las pasivas -> la
  progresion se siente natural, no un sistema nuevo en hardmode.
- Arquitectura (paralela al sangrado): el Combo es una mecanica de clase WARRIOR (lo
  construye cualquier Guerrero con puÃ±os), y el payoff es de SUBCLASE (Peleador).
- Archivos: `Content/Players/FighterPlayer.cs` (contador Warrior-wide, efectos
  Fighter-gated), `Content/Projectiles/FighterPunchProjectile.cs` (gate ->
  IsActiveWarrior; la distancia funciona pre-hardmode), armas nuevas
  `Weapons/Fighter/{PaddedFists,IronKnuckles,ProspectorsGauntlets,MoltenKnuckles}.cs`;
  `tests/FistArsenalSourceSmokeTest.ps1` (nuevo), `FighterComboSourceSmokeTest` y
  `SubclassRuntimeGatingSourceSmokeTest` ajustados. +hjson.
- Cambios:
  - `FighterPlayer`: el contador (build/decay, cap 20, ventana 2.5s) corre para
    cualquier Guerrero (IsActiveWarrior). TODO el payoff (dano/vel/move por combo,
    generacion, cap+/duracion+ por pasivas, Frenesi, perdida al recibir dano) esta
    gated a IsActiveFighter -> pre-hardmode el combo no modifica ningun stat.
  - `FighterPunchProjectile`: gate a IsActiveWarrior. La mecanica de distancia
    (100% pegado -> 50% al final del alcance) aplica desde pre-hardmode y no cambia
    en hardmode. El multiplicador de combo es 1 hasta promover.
  - LINEA DE PUÃ‘OS pre-hardmode (crafteable, NO subclass-locked): Padded Fists (8,
    inicio) -> Iron Knuckles (11) -> Prospector's Gauntlets (15) -> Molten Knuckles
    (20, inframundo). Todas lanzan el puÃ±etazo. El Training Gauntlet sigue siendo el
    premio de promocion Fighter-locked (hardmode).
- Verificacion: build 0/0; suite PASS=79. SIN probar in-game.
- Pendientes: numeros a tunear; FighterComboUI aun con valores viejos (cosmetico);
  arte real de puÃ±os.

## 2026-07-10 - Rediseno del Peleador (Fighter): Combo pasivo-driven + Frenesi + Remate

- Objetivo (spec del usuario): el Peleador es un brawler agresivo cuyo Combo NO da
  bonos por si solo; TODO el arbol de pasivas define que hace el Combo. Base 20
  acumulaciones / 2.5s (antes 50 / 2s).
- Archivos: `Content/Players/FighterPlayer.cs` (reescrito),
  `Content/Players/FighterSkillPlayer.cs` (nuevo, Remate),
  `Content/Projectiles/FighterPunchProjectile.cs`, `Content/Passives/PassiveRegistry.cs`
  (descripciones rama Combo + keystone), `Content/Players/EterniaStatsPlayer.cs`
  (se quitaron los efectos planos de los nodos Combo), `Content/Players/KeystonePlayer.cs`
  (caso Combo -> lo maneja FighterPlayer), `Content/UI/SoulUI.cs` (Combo x/max dinamico);
  `tests/FighterComboSourceSmokeTest.ps1` (nuevo) + PassiveTreeDepth ajustado.
- Cambios:
  - Combo pasivo-driven: por si solo no hace nada. Cada nodo de la rama Combo cambia
    su comportamiento (leidos en FighterPlayer): Combo Instinct / Limit Breaker =
    +1% dano melee por acumulacion c/u; Flow State = +0.6% vel ataque por acum.;
    Perfect Rhythm = +0.5% move por acum.; Adrenaline Rush = +1.5s ventana; Unbroken
    Chain = +10 al cap; Rapid Blows = crit/pegado dan +1 combo; Thousand Cuts =
    conservas el combo al recibir dano (baseline lo parte a la mitad).
  - Keystone Perpetual Motion -> FRENESI: mientras mantengas el combo maximo,
    +15% dano / +10% vel ataque / +8% reduccion de dano.
  - REMATE (nuevo FighterSkillPlayer): tecla Skill gasta TODO el combo en un golpe
    AoE a bocajarro escalado por el combo (30 + combo*10), con cooldown compartido.
  - Distancia recalibrada: bocajarro 100% (los bonos >100% vienen de pasivas),
    lejos 50% -> obliga a pelear pegado.
- Verificacion: build 0/0; suite PASS=78. SIN probar in-game.
- Pendientes/riesgos: (a) numeros a tunear in-game (por-combo, frenesi, remate,
  penalizacion al recibir dano). (b) FighterComboUI muestra el combo pero sus
  umbrales de color y la barra de timer usan valores viejos (50/120) -> cosmetico.
  (c) el Peleador sigue con UNA sola arma (Training Gauntlet); linea de guanteletes
  pendiente. (d) un Guerrero no-Peleador que compre el keystone Combo ya no recibe
  su viejo bono plano.

## 2026-07-09 - Tajo custom (CrimsonSlash) unico por espada

- Objetivo (peticion del usuario): personalizar el proyectil (era el EnchantedBeam
  AZUL de vanilla) y hacer cada espada unica.
- Solucion (data-driven, 1 proyectil para las 17 espadas):
  - `Content/Projectiles/Warrior/CrimsonSlash.cs(.png)` (nuevo): un tajo en media
    luna (textura generada por codigo, gris para tintar limpio). En AI lee la espada
    que lo disparo (`owner.HeldItem is IBleedWeapon`) y toma su `SlashColor`/
    `SlashScale` cada frame (MP-safe) -> cada espada tiene su propio color y tamano.
  - `IBleedWeapon` extendida con `SlashColor`/`SlashScale` (miembros por defecto);
    las 17 espadas los sobreescriben con valores unicos (script de inyeccion):
    rojos/rosas para rapidas chicas, rojo oscuro grande para pesadas, verde para
    Chlorophyte/Requiem, cian luminita para Exsanguinator, etc.
  - El BALANCE (alcance + pierce 2) se movio DENTRO de CrimsonSlash; se borro
    `SwordBeamGlobalProjectile`. Dano del tajo sigue al 45%. Alcance: a peticion del
    usuario se alargo de ~13 a ~29 tiles (timeLeft 20->42) -> ahora es una extension
    a distancia de verdad, no solo un poke corto.
  - `EterniaGlobalItem.SetDefaults` ahora pone `item.shoot = CrimsonSlash`.
- Verificacion: build 0/0; suite PASS=77. +hjson (DisplayName del proyectil).
- Pendientes: el tajo usa una textura generada (media luna gris tintada); si quieres
  arte de tajo real, se cambia el .png. Confirmar in-game que cada espada muestra su
  color/tamano.

## 2026-07-09 - Las espadas del Espadachin lanzan un TAJO a distancia (que sangra)

- Objetivo (peticion del usuario): que las espadas peguen desde lejos, como la
  mayoria de armas melee de Terraria (Terra Blade, Enchanted Sword, etc.).
- Decision: TODAS las 16 espadas del mod (IBleedWeapon) lanzan un tajo, de forma
  uniforme (identidad del Espadachin), centralizado -> no se toco ningun archivo de
  espada.
- Archivos: `Content/Globals/EterniaGlobalItem.cs` (set beam + reduce dano),
  `Content/Players/WarriorBleedPlayer.cs` (+OnHitNPCWithProj, +ModifyHitNPCWithProj),
  `Content/Players/SwordsmanPlayer.cs` (+OnHitNPCWithProj);
  `tests/SwordBeamSourceSmokeTest.ps1` (nuevo).
- Cablo:
  - `EterniaGlobalItem.SetDefaults`: si `ModItem is IBleedWeapon`, set
    `item.shoot = ProjectileID.EnchantedBeam`, `shootSpeed = 11`. Central para las 16.
  - `ModifyShootStats`: el tajo hace 55% del dano de la espada (`BeamDamageFactor`);
    el golpe cuerpo a cuerpo sigue al 100%, asi que melee de cerca sigue siendo mejor.
  - El SANGRADO ahora se aplica tambien en el impacto del tajo (proyectil), espejo del
    golpe directo: `WarriorBleedPlayer.OnHitNPCWithProj` tira la probabilidad;
    `SwordsmanPlayer.OnHitNPCWithProj` da sangrado GARANTIZADO + Rastro Carmesi.
    Gated a proyectil melee + `CanInflictBleed(Player.HeldItem)`, asi que otros
    proyectiles melee (yoyos, etc.) no sangran.
  - `ModifyHitNPCWithProj`: el tajo tambien recibe Execution/Exsanguinate vs sangrantes.
- BALANCE (peticion del usuario): (1) dano del tajo 55%->45%; (2) nuevo
  `SwordBeamGlobalProjectile` acorta el tajo de NUESTRAS espadas a ~13 tiles de
  alcance (timeLeft 20) y pierce 2, para que sea una EXTENSION melee de alcance
  corto, no un arma a distancia con spam a pantalla completa. Solo afecta beams
  disparados teniendo una espada de sangrado (la Enchanted Sword vanilla no se toca).
  Efecto: a bocajarro melee(<=vanilla) + 45% queda cerca/por debajo de vanilla del
  tier; a distancia media es un poke debil de alcance limitado.
- Verificacion: build 0/0; suite PASS=77. SIN probar in-game.
- Pendientes/riesgos: (a) el beam es EnchantedBeam (AZUL) -> off-theme; tajo rojo
  custom cuando haya arte. (b) los % y el alcance son tuneables; el tuning fino pide
  pruebas in-game (sobre todo las espadas rapidas). (c) confirmar in-game que el tajo
  dispara/sangra/se acorta.

## 2026-07-09 - [REVERTIDO] Arsenal pre-hardmode del Ranger

- Se creo un arsenal Ranger (4 arcos/armas) pero el usuario decidio quitarlo: las
  clases no-Warrior no necesitan armas del mod (usan vanilla), asi que era contenido
  tematico de baja prioridad. Borrado (archivos, test, hjson). Se retomo el pulido
  de subclases en su lugar.

## 2026-07-09 - Espadas del Espadachin: 2da pasada de obtencion (drops/cofres/evento)

- Objetivo (peticion del usuario): atar las espadas al jefe/zona en vez de soft-gate
  por material.
- Archivos (nuevos): `Content/Globals/SwordsmanDropsGlobalNPC.cs`,
  `Content/Systems/SwordsmanChestLoot.cs`; tests
  `SwordsmanObtentionSourceSmokeTest.ps1` (nuevo) + arsenal test ajustado.
  Modificados: `DreadReaver.cs`, `BonewardenSabre.cs` (sin receta).
- Cambios:
  - Dread Reaver: DROP del Ojo de Cthulhu (1/2), sin receta. Era el soft-gate mas
    flagrante (Oro+Lentes sin matar al jefe). Ahora gateado al jefe.
  - Bonewarden Sabre: LOOT de cofres del Dungeon (`SwordsmanChestLoot.PostWorldGen`
    inyecta en ~1/3 de cofres con pared de dungeon, hasta 3) + trickle de no-muertos
    del Dungeon (Angry Bones/Dark Caster/Cursed Skull, 1/60) para mundos existentes.
    Sin receta.
  - Thornrender: + drop de Reina Abeja (1/3), MANTIENE receta (Bee Wax).
  - Crimson Requiem: + drop de Mothron en el Eclipse (1/4), MANTIENE receta
    (Broken Hero Sword). Ejemplo de "drop de evento".
  - Las demas (Corruptor's via escama del mal, etc.) ya estaban gateadas por
    material -> sin cambio.
- Verificacion: build 0/0; suite PASS=76. SIN probar in-game.
- Pendientes: (a) el chest loot solo afecta mundos NUEVOS (como todo chest loot
  vanilla); mundos viejos usan el drop de no-muertos. (b) Arte real sigue pendiente.
  (c) Lineas de las otras 3 clases.

## 2026-07-09 - Linea de espadas del Espadachin: lote HARDMODE

- Objetivo: continuar la linea del Espadachin por todo hardmode (una espada
  crafteable por tier mayor). La Bloodletter Blade (premio de promo) cubre Cobalto.
- Archivos (nuevos, `Weapons/Warrior/`): QuicksilverFang (Mythril), SanguineCleaver
  (Adamantita), HallowedBloodletter (jefes mecanicos), ChlorophyteHemoblade
  (Clorofita), TitansGutcleaver (Golem), CrimsonRequiem (Eclipse), Exsanguinator
  (Endgame/Luminita). +2 recipe groups (Mythril/Oricalco, Adamantita/Titanio).
  +hjson. `tests/SwordsmanHardmodeArsenalSourceSmokeTest.ps1` (nuevo).
- Linea hardmode (dano/vel/sangrado): Cobalto Bloodletter (42/-/22% promo) - Mythril
  Quicksilver Fang (44/14/24% rapida) - Adamantita Sanguine Cleaver (56/30/10%
  pesada) - Mecanicos Hallowed Bloodletter (62/20/16% equilibrada) - Clorofita
  Chlorophyte Hemoblade (64/15/22% rapida) - Golem Titan's Gutcleaver (84/32/12%
  pesada) - Eclipse Crimson Requiem (92/22/18%, Broken Hero Sword) - Endgame
  Exsanguinator (112/14/24% rapida, Luminita).
- Balance: dano sube monotonicamente y CADA espada queda <= su referencia vanilla
  del mismo tier (Excalibur 66, Terra Blade 95, Terrarian 190...); el test lo verifica
  con un cap por tier.
- Verificacion: build 0/0; suite PASS=75.
- Pendientes: la linea del Espadachin esta COMPLETA (inicio -> endgame, 16 espadas +
  Bloodletter). Falta: (a) arte real (todas usan placeholder), (b) 2da pasada de
  obtencion (drops/cofres/eventos en vez de soft-gate por material), (c) las lineas
  de las OTRAS clases (Ranger/Mage/Summoner) siguen con solo el arma inicial.

## 2026-07-09 - Linea de espadas del Espadachin: lote PRE-HARDMODE completo

- Objetivo (spec del usuario): una linea de espadas propia del Espadachin a lo largo
  de toda la progresion, con identidad rapida/equilibrada/pesada (rapida = mas
  sangrado/menos dano; pesada = al reves), sin superar a las vanilla del mismo tier.
- Decisiones del usuario: tooltip del % de sangrado se MANTIENE visible (no se toco
  `ModifyTooltips`); obtencion = armas + recetas primero (drops/cofres reales en una
  2da pasada).
- Arquitectura: las espadas son `IBleedWeapon` usables por CUALQUIER Guerrero (el
  sangrado es mecanica de clase Warrior; la promocion a Espadachin es hardmode-only,
  asi que no pueden ser subclass-locked). El Rastro Carmesi se alimenta solo cuando
  ya eres Espadachin, via la mecanica de sangrado existente (sin codigo extra).
- Archivos (nuevos): `Content/Systems/EterniaRecipeGroups.cs` (grupos Silver/Gold/
  EvilBar/EvilScale para ambos tipos de mundo); espadas
  `Weapons/Warrior/{SilverlightRapier,DreadReaver,CorruptorsRipper,BonewardenSabre}.cs`.
  Retuneadas: `HuntersWarblade` (Oro), `Thornrender` (Reina Abeja). +hjson.
- Linea pre-hardmode (9 tiers): Inicio Training Blade (11/10%) - Hierro Serrated
  (13/16%, rapida) - Plata Silverlight Rapier (16/24%, rapida) - Oro Hunter's
  Warblade (20/14%, equilibrada) - Ojo Cthulhu Dread Reaver (22/8%, pesada) -
  EoW/BoC Corruptor's Ripper (22/22%, rapida) - Reina Abeja Thornrender (24/20%,
  especialista) - Dungeon Bonewarden Sabre (24/20%, rapida) - Inframundo Molten
  Gutripper (27/16%, pesada). Todas <= vanilla del mismo tier.
- Verificacion: build 0/0; suite PASS=74 (arsenal test extendido a las 8 espadas).
- Pendientes: (a) HARDMODE: faltan ~8 espadas (Cobalto->Endgame); Bloodletter Blade
  (premio de promo) cubre el tier cobalto. (b) 2da pasada de obtencion: drops de jefe
  reales, loot de cofres del Dungeon (Bonewarden), drops de evento. (c) ARTE: todas
  reutilizan el sprite placeholder del TrainingGauntlet; falta arte real de espada.
  (d) Dread Reaver (Ojo Cthulhu) y Bonewarden (Dungeon) estan soft-gated por material
  (Lens / Bone), no hard-gated al jefe/zona; candidatos a drop real.

## 2026-07-09 - Armas de promocion subidas a tier HARDMODE (promoverse ya no es un downgrade)

- Objetivo (peticion del usuario tras auditar las armas): las 18 recompensas de
  promocion tenian stats pre-hardmode pero se entregan EN hardmode.
- Diagnostico: `ClassPromotionRules.ResolveSubclass` devuelve la clase base si
  `!Main.hardMode` -> la promocion SOLO ocurre en hardmode. Pero las 18 armas
  tenian 8-20 de dano y rareza Blue. La del Espadachin (Bloodletter Blade, 16) era
  MAS DEBIL que el Molten Gutripper (27) crafteable pre-hardmode. El Necromancer
  recibia un libro de 8 de dano. Ademas, 2 de ellas eran crafteables con materiales
  de inicio (Book + Fallen Star / Book + 15 Bone).
- Archivos: las 18 armas de promocion; `tests/WeaponBalanceSourceSmokeTest.ps1`.
- Cambios:
  - Dano reescalado a tier de entrada de hardmode (cobalt/palladium), escalado por
    `useTime` de cada arma: Melee 34-58 (RageCleaver 20->58 por ser la mas lenta,
    BloodletterBlade 16->42), Ranged 30-36, Magic 31-36, Latigos/invocacion 26-30
    (bajos a proposito: en vanilla el latigo de hardmode Firecracker hace 30).
  - Rareza Blue -> LightRed (tier cobalt) en las 18. Valor -> 2 oro.
  - `CursedApprenticeTome` y `BeginnerNecromancyBook` PIERDEN su receta: eran armas
    de promocion crafteables con materiales de inicio, lo que ahora daria un arma
    de hardmode en los primeros minutos.
  - Test reescrito: verifica LightRed + sin receta + que cada arma supere a la mejor
    crafteable pre-hardmode DE SU PROPIA CLASE DE DANO (comparar un latigo contra un
    espadon era incorrecto; el primer intento del test lo cazo) + piso de hardmode.
- Verificacion: build 0/0; suite PASS=74. SIN probar in-game.
- Pendientes: (a) Ranger/Mage/Summoner siguen con UNA sola arma crafteable (la de
  madera); falta su escalera pre-hardmode como la del Warrior. (b) Siguen sin existir
  armas POST-hardmode. (c) "Training Gauntlet"/"Training Shield" conservan nombre de
  arma de entrenamiento pese a ser premios de hardmode (renombrar es churn: hjson,
  refs, tests).

## 2026-07-09 - Balance de progresion de la rama Bleed (Espadachin)

- Objetivo (peticion del usuario): auditar si la rama del Espadachin esta balanceada
  "en cuestion de desarrollo". Diagnostico: NO. Tres problemas.
- Diagnostico (numeros del codigo, `PassivePointsPerLevel = 1`):
  - La rama Bleed costaba 41 puntos (= nivel 42 para completarla).
  - P1 GRAVE: los 3 escalados del bleed (chance, duracion, dano DoT) se capeaban en
    afinidad Bleed 20, alcanzada en el 5o nodo (9 de 41 puntos, 22% del costo). De
    los 76 de afinidad de la rama, 56 (74%) no hacian NADA por el sangrado.
  - P2 GRAVE: los 10 nodos Minor costaban 13 pts (32% de la rama) y su aporte
    marginal real era +1.6% melee (cap de mastery ya alcanzado) = ~0.12%/pt, contra
    5.0%/pt de Sword Mastery. ~40x peores. 13 niveles sin sentir nada.
  - P3: Exsanguinate (costo 4) daba el MISMO +15% vs sangrantes que Execution (costo 2).
  - P4: la rama otorgaba 76 de afinidad con cap de mastery 75 -> 1 punto desperdiciado.
    `Blood Flow` hacia 2 cosas (armor pen + duracion) y describia solo una.
- Archivos: `Content/NPCs/BleedGlobalNPC.cs`, `Content/Players/WarriorBleedPlayer.cs`,
  `Content/Passives/PassiveRegistry.cs`, `Content/Players/EterniaStatsPlayer.cs`;
  `tests/BleedProgressionSourceSmokeTest.ps1` (nuevo).
- Cambios:
  - P1: dano y duracion del bleed ahora escalan por tramos (valor completo hasta
    afinidad 20; luego +1/3 de dano y +2 ticks por afinidad hasta 90). El tope 90
    esta por ENCIMA de los ~86 que da la rama completa -> el sangrado crece durante
    TODA la rama. `BleedGlobalNPC.GetBleedDamage(affinity)` centraliza el dano.
    La PROBABILIDAD se dejo intacta (capeada en +10) porque el usuario ya la habia
    pedido nivelar; ahora invertir profundo te hace mas letal, no mas frecuente.
  - P2: los nodos Minor cuestan 1 (antes hasta 2) y dan 2 de afinidad (antes 1). La
    rama baja de 41 a 38 puntos y su afinidad sube a ~86, que ahora SI alimenta el
    sangrado.
  - P3: Exsanguinate +15% -> +25% vs sangrantes.
  - P4: `AffinityCap` 75 -> 100 (ningun punto invertido se desperdicia). Descripcion
    de `Blood Flow` completada.
- Efecto neto (rama Bleed full, 38 pts): dano DoT 26 -> ~48/tick (53 con Rupture);
  duracion ~9s -> ~11s; melee de mastery +13.5% -> +15.5%.
- Verificacion: build 0/0; suite PASS=74. SIN probar in-game.
- Pendientes/riesgos: los numeros de P1 son un buff notable al DoT; tunear jugando.
  P2 se aplico a las 18 ramas (los Minor son genericos), no solo a Bleed: revisar
  que no infle otras clases.

## 2026-07-09 - Panel de Stats: mostrar el TOTAL actual + preview del siguiente punto

- Objetivo (peticion del usuario): mejorar el panel de Character Stats.
- Diagnostico: el panel decia el ritmo POR PUNTO ("+0.3% all damage") pero nunca
  cuanto te daban ya tus puntos invertidos (Power 42 -> +12.6%). Tampoco habia
  progreso de EXP ni senal de que tenias puntos sin gastar.
- Archivos: `Content/UI/StatsUI.cs`; `tests/StatsPanelClaritySourceSmokeTest.ps1` (nuevo).
- Cambios:
  - Nuevo `CurrentEffect(name, value)` que espeja la matematica de
    `EterniaStatsPlayer.PostUpdateEquips` -> cada fila muestra su TOTAL actual como
    linea principal (ej. Power 42 -> "+12.6% all damage"), y el ritmo por punto como
    linea secundaria atenuada. Sin puntos: "Not invested yet".
  - Tooltip mejorado: "Now: ..." / "Per point: ..." / "Next point: ..." (preview del
    total DESPUES de gastar el punto).
  - Barra de progreso de EXP dentro del panel ("EXP 1234 / 2000").
  - Las pildoras Stats/Passives PULSAN cuando tienes puntos sin gastar, y el boton
    "+" tiene glow pulsante cuando puedes gastar (ya se atenuaba sin puntos).
  - Descripciones por punto corregidas (Agility "+0.5% move, +1% run", Focus
    "+3 max mana, +0.5 mana regen") para que coincidan con el codigo real.
  - Panel 486x520 -> 486x548 para acomodar la barra de EXP.
- Riesgo/mantenimiento: `CurrentEffect` DUPLICA la matematica de
  `EterniaStatsPlayer`. El test nuevo verifica que los multiplicadores del player no
  cambien sin actualizar la UI (falla ruidosamente si hay drift).
- Verificacion: build 0/0; suite PASS=73. SIN probar in-game.

## 2026-07-09 - ELIMINADO el recurso de clase base (Momentum/Charge/Focus/Bond)

- Objetivo (decision del usuario): quitar por completo el recurso de las clases
  base. Un recurso pasa a ser estrictamente una mecanica de SUBCLASE.
- Archivos: `Content/Players/BaseClassPlayer.cs` (reescrito), `Content/UI/SoulUI.cs`,
  `docs/gameplay-systems.md`. BORRADOS: `Content/UI/BaseClassResourceUI.cs`,
  `tests/BaseClassResourceUISourceSmokeTest.ps1`. Tests ajustados:
  `OverlayClampSourceSmokeTest`, `OverlayPlayerStateSourceSmokeTest`.
- Cambios:
  - `BaseClassPlayer` pierde los 4 campos de recurso y toda su logica (acumulacion
    en OnHit, decay, escalado de dano en `ModifyWeaponDamage`, velocidad en
    `UseSpeedMultiplier`). CONSERVA los `+stat` fijos de clase base en
    `PostUpdateEquips` y `IsActiveBaseClass` (que el test de gating exige).
  - Se borro la barra flotante del recurso base y su test.
  - `SoulUI`: ya no depende de `BaseClassPlayer`; la fila Resource de una clase sin
    promover ahora dice "None - promote to gain one".
- Consecuencia de balance: una clase base pre-promocion pierde el escalado que daba
  el recurso (hasta ~+15% dano / +10% velocidad a full). Ahora solo tiene sus
  `+stat` fijos. Queda por validar in-game si la pre-promocion se siente sosa.
- Verificacion: build 0/0; suite PASS=72 (73 -> 72 al borrar el test de la UI).

## 2026-07-09 - Barra de recurso flotante COMPARTIDA (mismo look para las demas clases)

- Objetivo (peticion del usuario): aplicar la mejora visual de la barra base a las
  demas clases/subclases.
- Archivos: `Content/UI/EterniaUI.cs` (nuevo helper), `BaseClassResourceUI.cs`,
  `CrimsonTrailUI.cs`, `SubclassResourceUI.cs`; tests `CrimsonTrailSourceSmokeTest`,
  `SubclassResourceUISourceSmokeTest`, `OverlayClampSourceSmokeTest`.
- Cambios:
  - Nuevo `EterniaUI.DrawFloatingResourceBar(spriteBatch, player, label, value, max,
    color, ready, readyPrompt)`: fade in/out con el valor (nunca se queda en 0),
    track oscuro + relleno con borde brillante y gloss, glow pulsante cuando esta
    casi lleno o "ready", etiqueta compacta arriba ("X 45" / "X MAX"), pill
    "Q: ..." opcional debajo. Ancla y CLAMPEA la posicion internamente. Un solo
    `resourceBarAlpha` estatico compartido (solo una subclase activa a la vez).
  - `BaseClassResourceUI`, `CrimsonTrailUI` y `SubclassResourceUI` ahora solo
    resuelven (label, value, max, color, ready) y delegan el dibujo al helper ->
    se elimino el dibujo duplicado. Cubre: 4 clases base + Espadachin (Crimson
    Trail) + las 6 subclases de `SubclassResourceUI` = 11 recursos con el look nuevo.
  - Tests actualizados: Crimson/SubclassResourceUI ahora exigen
    `DrawFloatingResourceBar`; `OverlayClamp` acepta el clamp delegado al helper.
- Verificacion: build 0/0; suite PASS=73. SIN probar in-game.
- Pendientes: quedan 10 medidores BESPOKE con visual propio (FighterComboUI contador
  de combo, StunnerChargeUI, BerserkerUI, ArcherFocusUI, GunnerUI, EnergyHeatUI,
  VirtuosoUI notas, CursedMageUI, ElementalistUI, NecromancerUI). Decidir si se
  unifican al helper (consistencia) o conservan su estilo propio.

## 2026-07-09 - REVERT del Momentum-buff + mejora visual de la barra flotante

- Objetivo: el usuario decidio que lo del buff+nodo del Momentum fue mala idea;
  pidio "regresalo a como estaba y mejora lo visual".
- REVERTIDO (la entrada de abajo "Momentum -> buff + nodo" queda anulada): se
  quitaron los 4 nodos "Core", el gate en `BaseClassPlayer`, `TryGetResourceDisplay`
  y el AddBuff; se borro `Content/Buffs/ClassResourceBuff.cs(.png)` y su test; se
  reactivo `BaseClassResourceUI`; se limpio la entrada huerfana del buff en
  `en-US.hjson`; se revirtieron los conteos de `PassiveTreeDepthSourceSmokeTest`.
  El recurso de clase base vuelve a ser automatico (sin nodo).
- MEJORA VISUAL de la barra flotante (`Content/UI/BaseClassResourceUI.cs`):
  - Solo aparece cuando hay recurso (fade in/out suave via `barAlpha`) -> se acabo
    el feo "MOMENTUM 0/100" permanente sobre la cabeza.
  - Dibujo pulido a mano (paleta EterniaUI): track oscuro + relleno con borde
    brillante y gloss superior, glow pulsante cuando esta casi lleno, sombra suave.
  - Etiqueta compacta arriba de la barra ("MOMENTUM 45" / "MOMENTUM MAX"),
    posicionada un poco mas alto. Barra 118x12.
- Verificacion: build 0/0; suite PASS=73. SIN probar in-game.

## 2026-07-09 - [ANULADO] Momentum -> buff + desbloqueo por nodo (revertido arriba)

- Objetivo (peticion del usuario): la barra flotante del Momentum (recurso de clase
  base) sobre el personaje se ve mal; convertirla a buff y desbloquearla con un nodo
  del arbol. El usuario tambien pidio "todas a buff", pero eso toca 13 UIs (incl.
  paneles interactivos) + 6 tests y no se puede validar in-game -> se hace por etapas.
  ESTA etapa: solo el recurso de clase base.
- Archivos (nuevos): `Content/Buffs/ClassResourceBuff.cs` + `.png` (orbe generado),
  `tests/ClassResourceBuffSourceSmokeTest.ps1`. (mod) `PassiveRegistry.cs`,
  `BaseClassPlayer.cs`, `UI/PassiveUI.cs`, `UI/BaseClassResourceUI.cs`,
  `tests/PassiveTreeDepthSourceSmokeTest.ps1`.
- Cambios:
  - NODO de desbloqueo: se agrego 1 nodo "Core" por clase al inicio de cada lista
    (Warrior "Momentum", Mage "Arcane Charge", Ranger "Steady Focus", Summoner
    "Spirit Bond"), afinidad "Core" (ignorada por afinidad/mastery), costo 1,
    comprable de inmediato. `PadBranchesTo` excluye "Core" (no lo rellena ni le
    pone keystone); se renderiza como su propio spoke corto (color Goldenrod).
  - GATE: `BaseClassPlayer` solo acumula/da el recurso si el nodo Core esta
    desbloqueado (`HasActivePassive` con literal por clase). Los +stat base de clase
    NO se tocan (siguen siempre).
  - BUFF: un solo `ClassResourceBuff` dinamico (nombre + tooltip vivos via
    `BaseClassPlayer.TryGetResourceDisplay`), aplicado cada frame cuando el recurso
    esta desbloqueado y > 0. Icono = orbe generado por codigo (System.Drawing).
    Sin tinte por ahora (BuffDrawParams no resolvio; es solo estetico).
  - La barra flotante base (`BaseClassResourceUI`) se apago via flag
    `DrawFloatingBar=false` (se conservan los strings que verifican los tests).
- Verificacion: build 0/0; suite PASS=74. SIN probar in-game.
- Pendientes: ETAPA 2 = convertir las 18 barras de subclase a este mismo buff
  (extender `ClassResourceBuff`/aplicador con el mapeo de las 18) y apagar sus UIs.
  Falta: localizacion del buff (hjson) y opcional tinte del icono por color.

## 2026-07-09 - Panel de Soul: seccion de SUBCLASE (especialidad + bonus + recurso)

- Objetivo (peticion del usuario): el panel de Soul mostraba solo la identidad de
  la clase base y una fila "Base resource: Inactive after promotion" (fea al estar
  promovido). Pedido: que muestre tambien lo de la SUBCLASE.
- Archivos: `Content/UI/SoulUI.cs`.
- Cambios:
  - Panel dividido en dos: **CLASE** (Survival/Damage/Combat/Speed, ya reflejan el
    total con bonus de subclase) y una seccion **SUBCLASE - <nombre>** con divisor.
  - La seccion subclase tiene 3 filas: **Specialty** (one-liner de su mecanica),
    **Subclass bonus** (los +stat que da, espejo de `SubclassEffectsPlayer`) y
    **Resource** (el recurso EN VIVO de esa subclase: Crimson Trail, Rage, Overflow,
    Ferocity, Necro slots, etc. â€” mapeo de las 18 subclases + las 4 base).
  - Se elimino la fila "Base resource / Inactive after promotion"; ahora sin
    promover se muestra el recurso base (Momentum/Charge/Focus/Bond) en la fila
    Resource, y las clases base dicen "Not promoted - build affinity to promote".
  - Panel agrandado 368x402 -> 384x500 para las filas nuevas.
- Verificacion: build 0/0; suite PASS=73. SIN probar in-game.
- Pendientes/riesgos: los textos de bonus son estaticos (si se cambian los stats en
  `SubclassEffectsPlayer` hay que actualizarlos aqui). Confirmar in-game que el
  panel mas alto no se sale en resoluciones chicas (usa ClampToScreen).

## 2026-07-09 - HUD: barras de recurso para las 6 subclases que no tenian

- Objetivo (eleccion del usuario, rumbo v1): completar el HUD. 6 subclases tenian
  mecanica pero NINGUNA barra (solo texto/particulas): Infinity Mage (Overflow),
  Arcane Bard (Crescendo), Beast Tamer (Ferocity), Advanced Summoner (Command),
  Tech Summoner (Power Core) y Yoyo Master (Precision). Ahora las 18 subclases
  muestran su recurso.
- Archivos: `Content/UI/SubclassResourceUI.cs` (nuevo),
  `tests/SubclassResourceUISourceSmokeTest.ps1` (nuevo).
- Diseno: UN solo ModSystem consolidado (como `BaseClassResourceUI`) via
  `ModifyInterfaceLayers` -> barra `DrawProgressBar` anclada sobre el jugador +
  pill "Q: ..." cuando la tecnica esta lista (Overload/Roar/Overclock/Overdrive).
  Crescendo y Precision no tienen pill (uno es pasivo, el otro auto-dispara a 5).
  Solo una subclase activa a la vez; no colisiona con la barra de Crimson Trail
  (Espadachin) ni con la de clase base.
- Verificacion: build 0/0; suite PASS=73. SIN probar in-game.
- Pendientes/riesgos: colores/posicion tuneables. Confirmar in-game que la barra
  no tapa otra UI. Netcode: los recursos no estan sincronizados en multiplayer.

## 2026-07-09 - Fuente mas grande via wrap de 2 lineas (sin agrandar cards)

- Objetivo (peticion del usuario): "haz que la fuente crezca sin agrandar las
  tarjetas". Hasta ahora, subir la fuente obligaba a ensanchar la card (los
  nombres largos se recortaban con "...").
- Solucion: nuevo helper `DrawNodeLabel` en `PassiveUI` que ENVUELVE el nombre en
  hasta 2 lineas (`EterniaUI.WrapText`) y lo centra vertical/horizontalmente,
  usando el espacio vertical libre de la card. Un nombre corto = 1 linea grande;
  uno de 2 palabras = 2 lineas ("Adrenaline"/"Rush") en vez de encogerse/recortarse.
- Fuente base 0.85 -> 0.95 para los 3 tipos (Minor/Notable/Keystone). Cards SIN
  cambios (Minor/Notable 198x40, Keystone 238x58); el keystone dibuja el nombre en
  su region superior y el tag "KEYSTONE" (centrado) abajo, sin solaparse.
- Verificacion: build 0/0; suite PASS=72. SIN probar in-game.
- Pendientes/riesgos: si un nombre necesitara 3+ lineas se recorta a 2 (ninguno
  actual lo necesita). Las cards quedaron algo mas anchas de lo necesario ahora
  que el texto envuelve; se podrian estrechar a futuro para compactar el arbol.

## 2026-07-09 - Auditoria de balance del arbol + fuente 0.85

- Objetivo (peticion del usuario): fuente un poco mas grande + "verifica si cada
  nodo esta balanceado y se ve crecimiento en el desarrollo del jugador".
- Fuente: 0.8->0.85; cards 188->198 (keystone 224->238); `TierStep`/`LaneSpacing`
  -> no-keystone 220/216, keystone 263/259. Anti-solape reverificado.
- Auditoria (hallazgos):
  - OK: todo nodo tiene efecto runtime (test de coverage lo garantiza; cero nodos
    muertos). Costo sube con profundidad (1->4). Efectos escalan. Ramas simetricas.
  - FIX 1 - 6 descripciones no coincidian con el efecto real (la tarjeta "mentia",
    el jugador no veia bien su progreso). Corregidas en `PassiveRegistry`:
    Blood Flow "+10% bleed duration"->"+3 melee armor penetration";
    Precision Flow "+10% yoyo range"->"Infinite yoyo string";
    Blood Rage "+5% low HP damage"->"+12% melee below 35% HP";
    Musical Soul "+3% support power"->"+3% movement speed";
    Resonance "+5% buff duration"->"+2% damage reduction";
    Symphony Master "+10% ally buffs"->"+5% damage".
  - FIX 2 - crecimiento se aplanaba a mitad de rama: `AffinityCap` estaba en 40,
    pero los notables de una rama ya suman ~63, asi que los ~11 nodos Minor
    profundos daban CERO stat directo (via `ApplyAffinityMastery`). Subido a 75
    para que llenar la rama (incluidos los Minor) siga dando crecimiento.
- Verificacion: build 0/0; suite PASS=72. SIN probar in-game.
- Pendientes/riesgos: el cap 40->75 sube ~+5% el bonus de una rama full-invertida
  (endgame). Tunear con pruebas in-game. La fuente sigue creciendo el arbol; si se
  quiere mas grande sin agrandar cards, evaluar nombres en 2 lineas (wrap).

## 2026-07-09 - Fix: nodos del arbol se enimaban (tarjetas Minor 92px)

- Objetivo: bug reportado por screenshot -> los nodos se montaban unos sobre otros
  (Expert/Apex/Ascendant amontonados, keystone tapando el nodo previo).
- Causa: al pasar los Minor de "dots" (30px) a tarjetas con nombre (92px), el
  `TierStep(Minor)` seguia en 50px, pensado para dots. Ademas el paso radial usaba
  solo el tamano del tier ANTERIOR, asi que un Keystone ancho se enimaba con el
  Minor previo.
- Archivos: `Content/UI/PassiveUI.cs`.
- Cambios:
  - `TierStep` ahora es el footprint real (diagonal de la tarjeta + gap):
    Minor 50->116, Notable 122->138, Keystone 168->180.
  - El paso entre tiers t y t+1 usa `0.5*(TierStep[t]+TierStep[t+1])`: la mitad
    del footprint de cada uno -> garantiza cero solape en cualquier angulo del
    spoke (la diagonal es la distancia maxima centro-esquina).
  - `LaneSpacing` subido a 112/136/176 para separar hermanos del mismo tier.
  - Como el arbol quedo mas grande, `MinZoom` 0.5->0.4.
  - Legibilidad (2do screenshot del usuario: "las letras se ven chicas, tengo que
    hacer zoom"): el texto escala con el zoom, asi que el zoom inicial 0.7 lo hacia
    chico. Se dejo el zoom inicial/reset en 1.0 (la vista que el usuario confirmo
    legible) y se subio la letra de los Minor 0.44->0.5. Para el overview se aleja
    con la rueda (hasta 0.4).
  - Letra mas grande (3er screenshot: "haz la letra mas grande"): como los nombres
    largos se recortan si la fuente crece sin ensanchar la tarjeta, se agrandaron
    tarjeta+fuente JUNTAS: Minor 92x30->108x32 fuente 0.5->0.56; Notable
    112x40->152x40 fuente 0.5->0.6; Keystone 152x54->184x58 fuente 0.6->0.64. El
    espaciado (`TierStep`/`LaneSpacing`, derivado del footprint) se recalculo:
    Minor 116/112->131/128, Notable 138/136->176/172, Keystone 180/176->211/207.
    Verificado que ningun par (incluido Minor->Keystone) puede solaparse.
  - Tamano uniforme + fuente 0.7 (4to screenshot: "haz la fuente mas grande y los
    nuevos nodos no tienen el mismo tamano"): los Minor eran mas chicos que los
    Notable -> ahora Minor y Notable comparten UNA sola card (168x40); solo el
    Keystone es mayor (200x58, es el capstone dorado). La distincion es por estilo,
    no por tamano. Fuente unificada a 0.7 (Minor/Notable/Keystone). `TierStep`/
    `LaneSpacing` recalculados: no-keystone 191/187, keystone 226/222. Anti-solape
    reverificado. Nota: el arbol crece; se recorre con pan y se aleja con la rueda.
  - Fuente 0.8 (5to screenshot: "hazla mas grande"): fuente 0.7->0.8, cards
    168x40->188x40 (keystone 200->224) para que los nombres largos no se recorten.
    `TierStep`/`LaneSpacing` -> no-keystone 210/206, keystone 250/246. `MinZoom`
    0.4->0.3 para que el overview siga cabiendo con el arbol mas grande.
- Verificacion: build 0/0; suite PASS=72. SIN probar in-game (esperar screenshot).

## 2026-07-09 - Mecanicas signature para las 5 subclases "solo-stats"

- Objetivo (peticion del usuario, trabajo autonomo): mejorar la mecanica de cada
  subclase "como el Espadachin". Diagnostico: 13 de 18 subclases ya tienen mecanica
  propia; 5 eran SOLO `+stat` plano en `SubclassEffectsPlayer` (sin player propio):
  Infinity Mage, Arcane Bard, Beast Tamer, Advanced Summoner, Tech Summoner. Se le
  dio a cada una una mecanica signature distinta (recurso construido + payoff).
- Archivos (nuevos): `Content/Players/InfinityMagePlayer.cs`,
  `ArcaneBardPlayer.cs`, `BeastTamerPlayer.cs`, `AdvancedSummonerPlayer.cs`,
  `TechSummonerPlayer.cs`; `tests/SubclassMechanicsSourceSmokeTest.ps1` (nuevo).
- Cambios (5 mecanicas, todas gated a la subclase activa via `IsActiveX`,
  reusan `SkillKey`+`SkillPlayer` cooldown como el Espadachin):
  - **Infinity Mage â€” OVERFLOW**: castear rebosa un pozo (0-100); a tope empuja
    +15% magia pasivo; `SkillKey` a full = ARCANE OVERLOAD (~5s de `manaCost=0` +
    +25% magia). Fantasia "nunca te quedas sin mana".
  - **Arcane Bard â€” CRESCENDO**: golpes magicos suben momento (0-100) que escala
    magia/cast speed/move de forma CONTINUA y decae si dejas de pegar; a tope,
    pulso de cura. Sin gasto ni boton (identidad = mantener el ritmo).
  - **Beast Tamer â€” FEROCITY**: los golpes de tus minions suben furia (+15% invoc
    pasivo); `SkillKey` a full = PRIMAL ROAR (~6s, +30% invoc + knockback).
  - **Advanced Summoner â€” LEGION + OVERCLOCK**: +dano segun que tan llena esta la
    tropa (`slotsMinions/maxMinions`); la tropa carga COMMAND; `SkillKey` a full =
    OVERCLOCK (~5s, +2 al tope de minions + velocidad de invocacion).
  - **Tech Summoner â€” POWER CORE**: bateria que carga sola (mas rapido con drones)
    y da +defensa pasiva; `SkillKey` a full = OVERDRIVE PROTOCOL (~5s, +25% invoc +
    15 defensa/escudo).
- Nota: los `+stat` base en `SubclassEffectsPlayer` NO se tocaron (sirven de
  baseline; la mecanica STACKEA encima). Feedback via CombatText/Dust/Sonido como
  las demas subclases; sin barras de UI dedicadas todavia (opcional a futuro).
- Verificacion: `dotnet build -t:Compile` 0/0; suite completa PASS=72 FAIL=0.
- Pendientes/riesgos: SIN probar in-game. Numeros tuneables. Posible barra de UI
  por recurso (como Crimson Trail) si se quiere. Revisar balance del stack
  baseline+mecanica. Esperar feedback del usuario antes de tocar mas.

## 2026-07-08 - Tipos de nodo (Minor/Notable/Keystone) + 18 Keystones

- Objetivo (eleccion del usuario): la mejora #1 recomendada -> distinguir tipos de
  nodo (arbol legible) y agregar keystones (decisiones que definen build).
- Archivos: `Content/Passives/PassiveNode.cs` (`PassiveKind` + `Kind`),
  `Content/Passives/PassiveRegistry.cs` (Minor/Keystone + KeystoneName/Description),
  `Content/Players/KeystonePlayer.cs` (nuevo, efectos), `Content/UI/PassiveUI.cs`
  (render + layout por tipo), `tests/PassiveNodeTypesSourceSmokeTest.ps1` (nuevo).
- Cambios:
  - `PassiveKind` = Minor / Notable / Keystone. Hand-authored = Notable (default);
    generados = Minor; capstone de rama = Keystone.
  - RENDER por tipo: Minor = tarjeta CHICA con el nombre (se quita el prefijo de
    afinidad: "Bleed Adept" -> "Adept"), Notable = tarjeta con nombre,
    Keystone = tarjeta GRANDE dorada ("KEYSTONE" + glow/borde pulsante).
    (Correccion: los Minor empezaron como dots sin texto; el usuario pidio ver el
    nombre, asi que ahora son tarjetas chicas legibles.)
  - LAYOUT por tipo: espaciado/tamano segun el kind del tier (`CardWidth`,
    `TierStep`, `LaneSpacing`). Los dots se empacan densos cerca de las puntas,
    las tarjetas notables tienen aire cerca del hub -> arbol mucho mas legible.
  - 18 KEYSTONES (uno por rama) con efecto que define build + TRADE-OFF, aplicados
    en `KeystonePlayer` solo para la clase activa. Ej: Bleed "Hemorrhagic Frenzy"
    (+20% melee, -10% vel), Rage "Death Wish" (+25% melee, -40 vida), Beast
    "Apex Alpha" (+30% invoc, -1 minion), etc. El keystone cierra cada rama y pide
    haberla recorrido.
- Verificacion: `dotnet build -t:Compile` 0/0; suite 71/71.
- Pendientes/riesgos: SIN probar in-game. Numeros de keystone ajustables. Beast
  "-1 minion" puede quedar bajo si tienes pocos (keystone es profundo, post-promo).

## 2026-07-08 - Fix tooltip: mostrar TODOS los prerequisitos (no uno solo)

- Bug (reportado con screenshot): un nodo tras un gate de 3 mostraba "Requires: X"
  (uno solo) aunque el gating real pedia los 3. La linea del tooltip usaba el campo
  viejo `passive.RequiredPassive` en vez de `GetPrerequisites` (derivado de tiers).
- Fix: `GetTooltipLines` ahora usa `PassiveRegistry.GetPrerequisites` y lista TODOS
  los prerequisitos ("Requires ALL of:" + cada uno, marcando "(owned)"). El gating
  ya era correcto; era solo la visualizacion.
- Archivos: `Content/UI/PassiveUI.cs`, `tests/PassiveDiamondTreeSourceSmokeTest.ps1`.
- Verificacion: `dotnet build -t:Compile` 0/0; suite 70/70.

## 2026-07-08 - Passive Tree: zoom + tooltip grande + efectos de nodo + gates de 3

- Objetivo (pedido del usuario): zoom para el arbol grande; efectos/descripciones
  tematicas en los nodos generados; tooltip mas visible; y que algunos nodos
  requieran 1 o mas nodos.
- Archivos: `Content/UI/PassiveUI.cs` (zoom), `Content/UI/EterniaUI.cs` (tooltip),
  `Content/Passives/PassiveRegistry.cs` (TierSize gate + descripciones),
  `Content/Players/EterniaStatsPlayer.cs` (efecto generico de afinidad).
- Cambios:
  - ZOOM: rueda del mouse sobre el area (0.5x-1.35x). Se agrego un `ToScreen` que
    escala posicion Y tamano por zoom; conectores, hub y texto de nodo escalan con
    el. Reset al abrir. Hint: "Drag to pan - wheel to zoom".
  - TOOLTIP: mas grande y legible (ancho 408, fuente 0.7, titulo 0.84, mas alto de
    linea) en vez del 0.58 chico.
  - EFECTOS TEMATICOS: cada punto de afinidad da un bonus pequeno y TEMATICO
    (Bleed->melee, Defense->toughness, Elemental->magic, Shadow->summon, etc.;
    `ApplyAffinityMastery` en EterniaStatsPlayer, capado a 40/afinidad). Asi los
    nodos generados (que solo dan afinidad) SI hacen algo. Sus descripciones ahora
    dicen el efecto (`AffinityEffectText`).
  - GATES: `TierSize` ahora incluye un tier ancho de 3 nodos periodico (aislado,
    1->3->1), asi algunos nodos requieren TRES prerequisitos. Ya habia de 1 y 2.
- Verificacion: `dotnet build -t:Compile` 0/0; suite 70/70.
- Pendientes/riesgos: SIN probar in-game. El zoom escala texto de nodo (a zoom muy
  bajo el nombre queda chico, es overview). El efecto generico apila con milestones
  + nodos notables; capado, pero revisable en balance.

## 2026-07-08 - Arbol extenso (20 nodos/rama) + fix estilos + letra milestone

- Objetivo (feedback con screenshot): letra chica en Milestones; la rama Control
  salia recta; y llevar cada rama a 20 nodos para v1 mas extensa.
- Archivos: `Content/UI/PassiveUI.cs` (letra milestone),
  `Content/Passives/PassiveRegistry.cs` (TierSize + padding),
  `tests/PassiveDiamondTreeSourceSmokeTest.ps1`.
- Cambios:
  - Milestone: el subtexto del perk ahora es mas grande y legible (DrawTrimmedText
    0.62, color claro) en vez del 0.5 minusculo.
  - Estilos de rama: ninguno es ya una LINEA RECTA. Los 4 estilos ahora tienen
    diamantes en distintos "beats" (antes el estilo 1 era lineal -> Control salia
    derecho). Se mantiene la regla: un tier de 2 siempre lo sigue uno de 1.
  - Padding a 20 nodos/rama: cada arbol se autogenera hasta `BranchTarget = 20`
    nodos por rama con nodos "de camino" (`PadBranchesTo`, nombres unicos
    "{Afinidad} {Titulo}") que dan +1 afinidad. No se escriben a mano ~215 nodos;
    se generan en el ctor estatico. Los nodos menores alimentan la eleccion de
    subclase + los milestones (el sistema de milestones es su recompensa).
    Totales runtime: Warrior 120, Ranger/Mage/Summoner 80 c/u.
- Verificacion: `dotnet build -t:Compile` 0/0; suite 70/70 (los nodos generados no
  rompen los tests de conteo/cobertura porque usan nombres interpolados/variables).
- Pendientes/riesgos: SIN probar in-game. Con 20/rama los brazos quedan MUY largos
  -> mucho pan; aqui el ZOOM ayudaria bastante (siguiente paso natural). Balance de
  afinidad acumulada (p.ej. slots de Necromancer) revisable.

## 2026-07-08 - Milestones potencian la MECANICA de la subclase

- Objetivo (feedback del usuario): que el milestone ayude a la mecanica de la
  subclase, no solo a stats.
- Archivos: `Content/Players/NecromancerPlayer.cs`, `SwordsmanPlayer.cs`,
  `BerserkerPlayer.cs`, `CursedMagePlayer.cs`, `MilestonePlayer.cs` (PerkLabel),
  `tests/MilestoneRewardsSourceSmokeTest.ps1`.
- Cambios: cada subclase con RECURSO/sistema propio ahora escala su mecanica con la
  cantidad de milestones (leyendo `MilestonePlayer.Milestones`), encima del stat:
  - Necromancer: +1 slot de minion cada 2 milestones (`MaxNecroSlots`).
  - Swordsman: +Rastro Carmesi ganado por golpe (= n de milestones).
  - Berserker: +tope de Rage (`MaxRage` 100 -> 100 + milestones*10; mas Overrage y
    mas dano escalado por rage).
  - Cursed Mage: +regen de energia maldita (solo cuando ya regenera, para no
    romper el acople con la corrupcion).
  - `PerkLabel` actualizado en la UI para reflejar la mecanica.
- Verificacion: `dotnet build -t:Compile` 0/0; suite 70/70.
- Pendientes/riesgos: SIN probar in-game. Las subclases sin recurso propio siguen
  con el bonus tematico de stat. Se puede extender a Fighter (combo), Elementalist
  (carga) y las de Ranger si se quiere.

## 2026-07-08 - Milestones: cada 5 nodos, algo especial

- Objetivo (idea del usuario): cada 5 pasivas desbloqueadas, desbloquear algo
  especial.
- Archivos: `Content/Players/MilestonePlayer.cs` (nuevo),
  `Content/UI/MilestoneBannerUI.cs` (nuevo), `Content/Progression/ProgressionService.cs`,
  `Content/UI/PassiveUI.cs` (sidebar), `tests/MilestoneRewardsSourceSmokeTest.ps1`.
- Cambios:
  - Cada 5 pasivas desbloqueadas = 1 MILESTONE (`NodesPerMilestone = 5`).
  - Cada milestone da un bonus ESCALADO tematico segun la SUBCLASE activa (no la
    clase base): p.ej. Swordsman = melee + penetracion, Guardian = defensa,
    Berserker = dano melee, Elementalist = dano magico, Infinity Mage = mana +
    eficiencia, Necromancer = dano de invocacion, etc. (`MilestonePlayer`,
    switch por `SubclassPlayer.CurrentSubclass`). Antes de promocionar, cae a un
    bonus generico de la clase (por Soul). `PerkLabel` da la etiqueta para la UI.
  - Momento especial: al alcanzar un milestone, `ProgressionService` dispara un
    banner dorado (`MilestoneBannerUI`, "MILESTONE X") + sonido.
  - El sidebar del panel muestra "Milestones: X (n/5)" + el bonus acumulado.
- Verificacion: `dotnet build -t:Compile` 0/0; suite 70/70.
- Pendientes/riesgos: SIN probar in-game. Numeros ajustables (4%/2 crit por
  milestone). Idea futura: milestones con perks DISTINTOS/elegibles (keystones) en
  vez de solo escalado.

## 2026-07-08 - Passive Tree: conectores rectos + formas de rama variadas

- Objetivo (feedback con screenshot): los conectores diagonales se entrelazaban y
  todas las ramas se veian iguales.
- Causa del enredo: `DrawConnector` rutea en angulo recto por el punto medio (Z);
  en ramas diagonales sus tramos horizontales cruzaban los verticales de otros.
- Archivos: `Content/UI/EterniaUI.cs` (nuevo `DrawLine`), `Content/UI/PassiveUI.cs`
  (conectores rectos), `Content/Passives/PassiveRegistry.cs` (BranchStyle/TierSize),
  `tests/PassiveDiamondTreeSourceSmokeTest.ps1`.
- Cambios:
  - `EterniaUI.DrawLine` = linea recta (rotada) entre dos puntos. Los conectores del
    arbol ahora son ARISTAS RECTAS tipo telarana PoE: un diamante se ve como una V/â—‡
    limpia, sin escaleras que se cruzan. (Se conserva el glow de camino tomado y el
    pulso de disponible.)
  - Formas de rama VARIADAS: `BranchStyle` (deterministico por afinidad) elige entre
    4 patrones de `TierSize` -> diamante en escalera, linea recta, diamantes
    espaciados, o split temprano + linea. Asi las ramas no se ven todas iguales
    (y varian su largo). Un tier de 2 nodos siempre lo sigue uno de 1 (merge limpio).
- Verificacion: `dotnet build -t:Compile` 0/0; suite 69/69.
- BUGFIX (reportado con screenshot): la 1a version de `DrawLine` escalaba
  `MagicPixel` por `(length, thickness)`; como esa textura no es 1x1, dibujaba
  cuÃ±as gigantes que llenaban la pantalla. Corregido dividiendo la escala por las
  dimensiones reales de la textura (`length / pixel.Width`, `thickness / pixel.Height`).
- Pendientes/riesgos: SIN probar in-game. Ajustable: `laneSpacing`/`nodeSpacing`
  si un diamante queda muy junto/separado, grosor de linea, y el reparto de estilos.

## 2026-07-08 - Passive Tree: estructura de diamantes (requiere DOS para el siguiente)

- Objetivo (feedback del usuario): el arbol se veia lineal (cada nodo pedia solo al
  anterior); querer que a veces necesites desbloquear DOS juntos para el siguiente.
- Archivos: `Content/Passives/PassiveRegistry.cs` (BuildTiers/GetBranch/GetPrerequisites),
  `Content/Progression/ProgressionService.cs`, `Content/UI/PassiveUI.cs`,
  `tests/PassiveDiamondTreeSourceSmokeTest.ps1` (nuevo).
- Cambios:
  - Estructura de TIERS derivada del orden de la rama: tier par = 1 nodo, tier impar
    = 2 nodos, alternando. Los prerequisitos de un nodo son TODOS los nodos del tier
    anterior -> tras un tier de 2 nodos, el siguiente requiere AMBOS (merge/gate).
    Sin re-cablear a mano los 145 nodos: se deriva del orden (`BuildTiers`,
    `GetPrerequisites`).
  - `ProgressionService.TryUnlockPassive` y `GetPassiveState` (UI) ahora exigen TODOS
    los prerequisitos (ya no un solo `RequiredPassive`, que queda vestigial).
  - Layout radial: los 2 nodos de un tier se abren en perpendicular al brazo
    (`laneSpacing`) formando un DIAMANTE que el siguiente nodo vuelve a juntar.
  - Conectores: una linea por prerequisito -> un merge muestra DOS lineas
    convergiendo (con el mismo highlight de camino tomado / pulso de disponible).
  - Efecto secundario: las ramas quedan mas compactas (menos tiers que nodos).
- Verificacion: `dotnet build -t:Compile` 0/0; suite 69/69.
- Pendientes/riesgos: SIN probar in-game. `GetPrerequisites` aloca listas por
  frame en el panel abierto (menu, no gameplay; optimizable si se nota). Las ramas
  de 8 nodos dan 2 diamantes + cola; las de 9 (Bleed) dan 3 diamantes.

## 2026-07-08 - Passive Tree: juice RPG (camino iluminado + halos + hub)

- Objetivo (feedback del usuario): la web radial se veia bien pero le faltaba algo
  para sentirse mas RPG.
- Archivos: `Content/UI/PassiveUI.cs` (`DrawTree` + `DrawPassiveNode`).
- Cambios (solo visual, sin tocar mecanica):
  - Conectores por estado de asignacion: el CAMINO tomado se ilumina (glow + nucleo
    brillante), el siguiente nodo disponible PULSA para invitarlo, el resto queda
    tenue. Da el feel de "tu build se enciende" de PoE.
  - Nodos: halo suave detras de los tomados (glow fijo) y de los disponibles (pulso
    animado), marco exterior por estado (disponible pulsa, tomado brillante, resto
    tenue) + bisel interior blanco. Todo con `GlobalTimeWrappedHourly`.
  - Nucleo "CORE" con doble glow pulsante y borde en color de clase (se pasa
    `accent` a `DrawTree`).
- Verificacion: `dotnet build -t:Compile` 0/0; suite 68/68.
- Pendientes/riesgos: SIN probar in-game. Siguiente nivel de RPG (opcional):
  iconos por nodo (requiere texturas), fondo arcano/vignette, o zoom.

## 2026-07-08 - Passive Tree estilo Path of Exile (web radial paneable)

- Objetivo (pedido del usuario): que el arbol se sienta mas RPG, tipo PoE.
  Se eligio "web radial paneable" (reusa la logica; sin zoom en v1).
- Archivos: `Content/UI/PassiveUI.cs` (`BuildLayouts` + `DrawTree` + estado de pan
  + `DrawPassiveNode` con `allowClicks`),
  `tests/ResponsiveUILayoutSourceSmokeTest.ps1` (asserts hubRadius/nodeSpacing/panX).
- Cambios (estructura):
  - `BuildLayouts` ahora es PROCEDURAL y radial: cada rama de afinidad es un BRAZO
    que irradia desde un nucleo central (`hubRadius` 170, `nodeSpacing` 122); los
    nodos avanzan hacia afuera por tier. Posiciones en espacio de lienzo (hub 0,0).
    Sin colocar nodos a mano; escala solo al agregar nodos (brazo mas largo).
  - `DrawTree` = lienzo PANEABLE: se arrastra para moverse (`panX/panY`, con clamp a
    `reach`). Conectores nodo->prerequisito (o al hub) tipo telarana. Nucleo "CORE"
    al centro. Culling: solo se dibujan/clickean las tarjetas completamente dentro
    del area (sin tocar el SpriteBatch -> sin riesgo de scissor).
  - Distincion arrastre vs click: un drag (>6px) NO cuenta como click de nodo
    (`allowClicks = !dragMoved` pasado a `DrawPassiveNode`).
  - Tarjetas de nodo compactas (112x40, estilo solo-texto: nombre + click).
  - La mecanica no cambia (afinidad, promocion por afinidad dominante, requiredPassive).
- Verificacion: `dotnet build -t:Compile` 0/0; suite 68/68.
- Pendientes/riesgos: SIN probar in-game. Knobs a ajustar segun se sienta:
  `hubRadius`/`nodeSpacing`/`cardWidth`/`cardHeight`, velocidad de pan, umbral de
  drag (6px), y el culling "completo" deja zona muerta ~1 tarjeta en los bordes.
  Sin ZOOM (siguiente paso si se quiere). Hub dice "CORE" (placeholder).

## 2026-07-08 - Passive Tree scrollable (nodos de altura fija + scroll)

- Objetivo (pedido del usuario): que la interfaz del arbol escale a MUCHOS nodos a
  futuro sin verse mal (dejar de encoger nodos).
- Archivos: `Content/UI/PassiveUI.cs` (`BuildLayouts` + `DrawTree`),
  `tests/ResponsiveUILayoutSourceSmokeTest.ps1` (asercion `treeScroll`).
- Cambios (estructura):
  - Los nodos ahora usan una altura FIJA legible (clamp `NodeMinHeight..NodeMaxHeight`);
    `maxFittingNodeHeight` decide si caben sin scroll, pero nunca se encogen por
    debajo del minimo.
  - Las filas se dimensionan al CONTENIDO y se apilan; si el total supera el area,
    el arbol hace SCROLL vertical (rueda del mouse sobre el area), con barra
    indicadora. Cuando todo cabe, scroll = 0 y se ve igual que antes.
  - Dibujo con culling manual: solo se dibujan/clickean los nodos completamente
    dentro del area (sin tocar el estado del SpriteBatch -> sin riesgo de scissor).
    Fondos de grupo recortados via `Rectangle.Intersect`; se quitaron los bordes de
    caja (eran los que se desbordaban).
- Verificacion: `dotnet build -t:Compile` 0/0; suite 68/68.
- Pendientes/riesgos: SIN probar in-game (no puedo ejecutar el juego). Posibles
  ajustes: (a) direccion de la rueda (`treeScroll -=`), invertir si va al reves;
  (b) el culling "completamente dentro" deja una pequena zona muerta (~1 nodo) en
  los bordes al hacer scroll (efecto lista que encaja); si molesta, se puede pasar
  a clipping por scissor. La velocidad de scroll es `delta / 4`.

## 2026-07-08 - Arbol de pasivas extenso para v1 (todas las ramas a 8+)

- Objetivo (pedido del usuario): para v1 el arbol debe sentirse extenso, no corto.
  Se profundizaron las 17 ramas que seguian en 5 nodos (igual que Bleed).
- Archivos: `Content/Passives/PassiveRegistry.cs` (+51 nodos),
  `Content/Players/EterniaStatsPlayer.cs` (+51 efectos),
  `tests/PassiveTreeDepthSourceSmokeTest.ps1` (conteos).
- Cambios:
  - +3 nodos por rama (tiers 6-8, afinidad 8/9/10) a Combo, Defense, Precision,
    Rage, Control (Warrior); Energy, Bow, Gun, Music (Ranger); Elemental, Curse,
    Infinity, Arcane (Mage); Beast, Fusion, Tech, Shadow (Summoner).
  - Cada nodo con efecto real en `EterniaStatsPlayer` (dano/crit/velocidad/defensa/
    penetracion/mana/+minion/vida) segun el tema de la rama.
  - Totales: Warrior 49 (Bleed 9 + 5x8), Ranger/Mage/Summoner 32 c/u (4x8).
    145 nodos de pasiva en total. La rama Bleed sigue mas profunda (9) como
    vitrina del Espadachin; la promocion sigue siendo relativa, no se rompe.
  - El layout de filas proporcionales absorbe las ramas mas largas sin desbordar.
- Verificacion: `dotnet build -t:Compile` 0/0; suite 68/68
  (cobertura confirma que los 51 nodos tienen efecto en runtime).

## 2026-07-08 - Passive Tree: filas proporcionales (arreglo de desborde)

- Objetivo (bug reportado con screenshot): la rama Bleed (9 nodos) se desbordaba y
  pisaba la rama de abajo (Precision). Debia escalar para futuras ramas mas grandes.
- Causa: `BuildLayouts` usaba grilla de altura de fila FIJA (treeHeight/rows) +
  `maxFittingNodeHeight = Math.Max(24, fittedNodeHeight)` que forzaba 24px por nodo
  aunque cupieran menos, empujando los nodos fuera de la caja del grupo.
- Archivos: `Content/UI/PassiveUI.cs` (`BuildLayouts`),
  `tests/ResponsiveUILayoutSourceSmokeTest.ps1` (asercion `rowMaxNodes`).
- Cambios (cambio de estructura):
  - Cada FILA se dimensiona proporcional a su rama mas larga (`rowMaxNodes` -> peso),
    asi una rama densa reclama mas altura en vez de desbordar la fila de abajo.
  - La altura de nodo se ajusta a la rama mas larga de la fila (columnas alineadas);
    `maxFittingNodeHeight` ya no fuerza un piso de 24 (nunca rebasa la caja).
  - Se quito el bloque que forzaba `NodeMinHeight`. Piso legible bajado a 22, pero
    siempre acotado por lo que realmente cabe.
  - Resultado: sin solape; una rama de 9 nodos entra exacta en su fila y escala si
    crecen mas nodos (los nodos se encogen gradualmente, sin pisarse).
- Verificacion: `dotnet build -t:Compile` 0/0; suite 68/68.
- Pendientes/riesgos: con MUCHISimos nodos por rama a futuro, los nodos se harian
  pequenos; si llega ese caso, agregar scroll vertical al area del arbol.

## 2026-07-08 - Rama Bleed ampliada (4 nodos de potencia + caps de afinidad)

- Objetivo (pedido del usuario): agregar mas al arbol de pasivas del Bleed. Se hizo
  sin re-inflar el proc (que se acababa de nivelar): los nodos suben POTENCIA del
  sangrado, no probabilidad, y se acota el aporte de afinidad.
- Archivos: `Content/Passives/PassiveRegistry.cs` (rama Bleed 5 -> 9 nodos),
  `Content/Players/WarriorBleedPlayer.cs`, `Content/NPCs/BleedGlobalNPC.cs`,
  `tests/BleedPassiveTreeSourceSmokeTest.ps1` (nuevo),
  `tests/PassiveTreeDepthSourceSmokeTest.ps1` (Warrior 30 -> 34).
- Cambios:
  - 4 nodos nuevos en la rama Bleed (encadenados tras Crimson Reaper):
    - `Rupture` (+5 dano de sangrado, en `BleedGlobalNPC`).
    - `Hemoplague` (+2s de duracion).
    - `Exsanguinate` (+15% dano vs sangrantes, apila con `Execution`).
    - `Bloodthirst` (curas al golpear enemigos sangrantes; ~1/5 hits, +2 HP).
  - Caps de afinidad para que un arbol profundo no dispare los numeros:
    - chance: `Math.Min(affinity / 2, 10)`,
    - duracion: `Math.Min(affinity, 20) * 6`,
    - DoT: `Math.Min(affinity, 20)`.
  - La rama Bleed queda mas profunda que las demas (9 vs 5), tematico para el
    camino del Espadachin; la promocion sigue siendo relativa, no se rompe.
- Verificacion: `dotnet build -t:Compile` 0/0; suite 68/68.

## 2026-07-08 - Nivelacion del chance de sangrado (estaba muy alto)

- Objetivo (feedback del usuario): el % de aplicar sangrado se sentia muy alto,
  agravado porque la afinidad Bleed se sumaba 1:1 (una build full daba +25%).
- Archivos: `Content/Globals/EterniaGlobalItem.cs` (tabla vanilla),
  `Content/Players/WarriorBleedPlayer.cs` (aporte de afinidad),
  las 6 espadas insignia (`BleedChance`), `tests/SwordsmanBleedSourceSmokeTest.ps1`.
- Cambios:
  - Chances base reducidos ~a la mitad. Insignia: TrainingBlade 25->10,
    SerratedIronBlade 32->16, HuntersWarblade 28->12, Thornrender 36->20,
    MoltenGutripper 35->16, BloodletterBlade 45->22. Vanilla curadas tambien
    (p.ej. BloodButcherer 30->16, DeathSickle 35->18, Katana 18->10, ...).
  - La afinidad Bleed ahora aporta `affinity / 2` al chance (antes 1:1), asi una
    build maxeada suma +12 en vez de +25.
- Verificacion: `dotnet build -t:Compile` 0/0; suite 67/67 (test afirma `affinity / 2`).
- Pendientes/riesgos: ajustable; si aun se siente alto/bajo, tunear base o el divisor.

## 2026-07-08 - Arsenal pre-hardmode del Espadachin (4 espadas de sangrado)

- Objetivo (pedido del usuario): dar variedad de espadas pre-hardmode para el
  camino del Guerrero/Espadachin, con distintos nichos.
- Archivos: `Content/Items/Weapons/Warrior/SerratedIronBlade.cs`,
  `HuntersWarblade.cs`, `Thornrender.cs`, `MoltenGutripper.cs` (nuevos),
  `en-US.hjson` (nombres/tooltips), `tests/SwordsmanArsenalSourceSmokeTest.ps1`.
- Cambios: 4 espadas craftables `IBleedWeapon` (no subclass-locked, usables pre-HM),
  cada una con nicho y chance de sangrado insignia:
  - SerratedIronBlade: rapida-sangradora. dmg 13 / useTime 17 / White / bleed 32.
    Receta: IronBar 8 + Wood 5 (Anvil).
  - HuntersWarblade: equilibrada. dmg 16 / 21 / Blue / bleed 28. IronBar 12 + Wood 10.
  - Thornrender: especialista en sangrado (jungla). dmg 19 / 23 / Blue / bleed 36.
    Stinger 8 + JungleSpores 6 + Vine 3.
  - MoltenGutripper: pesada (infierno). dmg 27 / 25 / Orange / bleed 35.
    HellstoneBar 12 + Wood 5.
  - Todas usan `CanInflictBleed` (via IBleedWeapon) y muestran su % en el tooltip.
- Verificacion: `dotnet build -t:Compile` 0/0; suite 67/67.
- Pendientes/riesgos: texturas placeholder (override Texture al sprite del
  TrainingGauntlet, como TrainingBlade/BloodletterBlade). Recetas usan el grupo
  vanilla "IronBar" (hierro/plomo).

## 2026-07-08 - Pase de balance de armas del mod

- Objetivo: revisar y balancear las armas del mod (4 starters de clase + 18
  recompensas de promocion) buscando outliers e inconsistencias.
- Hallazgos: la distribucion de DPS estaba mayormente bien (gradiente ~22-46 con
  subclases de utilidad abajo y de dano arriba). Outliers/inconsistencias puntuales:
  - `InfinityTome` era el DPS mas alto del tier (15 dmg / 18 = 50), por encima del
    melee y con seguridad de rango.
  - `TrainingShield` con 9 de dano, muy bajo incluso para arma defensiva.
  - `CursedApprenticeTome` y `BeginnerNecromancyBook` eran rareza White pese a ser
    recompensas de promocion (el resto son Blue).
- Cambios:
  - `InfinityTome` dmg 15 -> 13 (50 -> ~43 DPS, en linea con Pistol/Bloodletter;
    mantiene su identidad rapida/eficiente por el mana bajo del Infinity Mage).
  - `TrainingShield` dmg 9 -> 11 (sube el piso; sigue siendo el melee mas bajo,
    coherente con el rol tanque del Guardian).
  - `CursedApprenticeTome` y `BeginnerNecromancyBook` White -> Blue (consistencia).
    El mana gratis del Cursed Tome es intencional (usa CursedEnergy), se dejo.
  - No se toco el resto: la variedad de DPS por rol/subclase es intencional.
- Archivos: `Content/Items/Weapons/Promotion/InfinityTome.cs`,
  `Content/Items/Weapons/Guardian/TrainingShield.cs`,
  `Content/Items/Weapons/Magic/CursedApprenticeTome.cs`,
  `Content/Items/Weapons/Summoner/BeginnerNecromancyBook.cs`,
  `tests/WeaponBalanceSourceSmokeTest.ps1` (nuevo, invariantes de rareza),
  `tests/PromotionRewardsSourceSmokeTest.ps1` (afloje del assert de dano fijo).
- Verificacion: `dotnet build -t:Compile` 0/0; suite 66/66.

## 2026-07-08 - Sangrado: lista curada de espadas (no todas) con chance base

- Objetivo (pedido del usuario): que no todas las espadas sangren, sino una
  seleccion tematica de espadas vanilla, y que algunas ya traigan un chance base.
- Archivos: `Content/Globals/EterniaGlobalItem.cs`,
  `Content/Players/WarriorBleedPlayer.cs`, `Content/Players/SwordsmanPlayer.cs`,
  `tests/SwordsmanBleedSourceSmokeTest.ps1`, `docs/gameplay-systems.md`.
- Cambios:
  - `EterniaGlobalItem.IsSword` (aceptaba cualquier espada) se reemplazo por una
    **tabla curada** `VanillaBleedSwords` (ItemID -> chance base) + `CanInflictBleed`.
  - Espadas elegidas (tematicas): IronBroadsword 8, LeadBroadsword 8, BladeofGrass
    15, FalconBlade 16, Katana 18, Muramasa 20, Cutlass 20, LightsBane 20,
    BloodButcherer 30, Bladetongue 30, NightsEdge 22, TrueNightsEdge 30, Seedler 25,
    DeathSickle 35. Mas las insignia del mod (IBleedWeapon: TrainingBlade 25,
    BloodletterBlade 45). El resto de espadas ya **no** sangran.
  - `WarriorBleedPlayer`/`SwordsmanPlayer` usan `CanInflictBleed` en vez de `IsSword`.
- Verificacion: `dotnet build -t:Compile` 0/0; suite 65/65 (test reescrito).
- Pendientes/riesgos: lista ajustable a gusto (agregar/quitar ItemID o tunear
  chances). El tooltip solo se muestra a Guerreros activos.

## 2026-07-08 - Sangrado: solo espadas + porcentaje visible

- Objetivo (pedido del usuario): el sangrado debe aplicarse **solo con espadas** y
  el **porcentaje** de aplicarlo debe ser **visible** (revierte el diseno previo de
  "arma de filo marcada" + "probabilidad oculta").
- Archivos: `Content/Globals/EterniaGlobalItem.cs` (antes vacio),
  `Content/Players/WarriorBleedPlayer.cs`, `Content/Players/SwordsmanPlayer.cs`,
  `Content/Items/IBleedWeapon.cs`, `tests/SwordsmanBleedSourceSmokeTest.ps1`,
  `docs/gameplay-systems.md`.
- Cambios:
  - `EterniaGlobalItem.IsSword` = deteccion de espada real (Swing/Rapier, melee,
    sin pick/axe/hammer; excluye lanzas/manguales/yoyos/latigos/herramientas).
    Ahora **cualquier espada** (vanilla o del mod) puede aplicar sangrado, no solo
    las 2 armas marcadas.
  - `IBleedWeapon` pasa de "chance oculto por arma" a **override de chance para
    espadas insignia**; `DefaultSwordBleedChance` (15) para el resto.
  - `EterniaGlobalItem.ModifyTooltips` muestra "`X% chance to inflict Bleed`" en el
    tooltip de las espadas cuando el jugador es Guerrero activo (chance efectivo =
    base + afinidad Bleed).
  - `WarriorBleedPlayer`/`SwordsmanPlayer` usan `IsSword` en vez del marcador.
- Verificacion: `dotnet build -t:Compile` 0/0; suite 65/65 (test reescrito,
  rojo->verde).
- Pendientes/riesgos: si el usuario queria SOLO las espadas del mod (no vanilla),
  restringir `IsSword` a `IBleedWeapon`. Heuristica de espada podria incluir/excluir
  algun caso borde (shortswords incluidas via estilo Rapier).

## 2026-07-08 - Espadachin Fase 2: Rastro Carmesi (recurso + tecnica + barra)

- Objetivo: dar identidad al Espadachin con su recurso exclusivo, cerrando el
  rediseno. El Sangrado (Fase 1) ya es del Guerrero; el Espadachin lo explota.
- Archivos principales:
  - `Content/Players/CrimsonTrailPlayer.cs` (nuevo, recurso + save/load).
  - `Content/Players/SwordsmanSkillPlayer.cs` (nuevo, tecnica con SkillKey).
  - `Content/UI/CrimsonTrailUI.cs` (nueva barra, clon de BerserkerUI).
  - `Content/Players/SwordsmanPlayer.cs` (gana recurso en golpes de filo).
  - `tests/CrimsonTrailSourceSmokeTest.ps1` (nuevo), `docs/gameplay-systems.md`.
- Cambios:
  - Rastro Carmesi = recurso **exclusivo del Espadachin** (cap 100). Solo acumula
    con `IsActiveSwordsman`; si no, `ResetEffects` lo pone en 0. **Sin auto-regen**:
    solo se gana al golpear con arma de filo (12 primera sangre / 6 sostener).
    `Add`/`TrySpend` + `SaveData`/`LoadData`. Logica separada del sangrado.
  - Tecnica **Crimson Execution** (`SwordsmanSkillPlayer`, tecla Q + cooldown
    compartido): gasta 50 y golpea a todos los sangrantes cercanos con un burst
    (el "EXECUTE!" renacido, `SimpleStrikeNPC` escalado por afinidad Bleed).
  - Barra `CrimsonTrailUI` solo-Espadachin; se enciende (`Q: EXECUTE`) al tener
    recurso suficiente.
- Verificacion: `dotnet build -t:Compile` 0/0; suite 65/65
  (nuevo `CrimsonTrailSourceSmokeTest`, rojo->verde por TDD).
- Pendientes/riesgos: el burst usa `SimpleStrikeNPC` (netcode propio de tML);
  la barra/tecnica no requieren sync extra (recurso local del jugador). Falta
  probar in-game el flujo completo (aplicar bleed -> cargar -> Q).

## 2026-07-08 - Espadachin Fase 1: Sangrado como mecanica del Guerrero

- Objetivo: rediseno del Espadachin (spec del usuario). Fase 1 = convertir el
  Sangrado en mecanica del Guerrero (class-wide), no exclusiva del Espadachin.
- Archivos principales:
  - `Content/Buffs/BleedDebuff.cs` (nuevo ModBuff) + `BleedDebuff.png` (placeholder).
  - `Content/Items/IBleedWeapon.cs` (nueva interfaz, `BleedChance` oculto).
  - `Content/Players/WarriorBleedPlayer.cs` (nuevo, aplicacion class-wide).
  - `Content/NPCs/BleedGlobalNPC.cs`, `Content/Players/SwordsmanPlayer.cs`,
    `Content/Players/SubclassEffectsPlayer.cs` (refactor).
  - `Content/Items/Weapons/Warrior/TrainingBlade.cs`,
    `Content/Items/Weapons/Promotion/BloodletterBlade.cs` (marcadas IBleedWeapon).
  - `en-US.hjson` (localizacion del debuff), `docs/gameplay-systems.md`,
    `tests/SwordsmanBleedSourceSmokeTest.ps1` (reescrito).
- Cambios:
  - El Sangrado ahora es un **debuff real** (`BleedDebuff`, visible en el enemigo),
    de **un solo nivel** y **dano fijo** (`BaseBleedDamage` 6 + afinidad Bleed).
  - Solo lo aplican **armas de filo compatibles** (`IBleedWeapon`) con una
    **probabilidad oculta por arma** (TrainingBlade 25, BloodletterBlade 45),
    rodada en `WarriorBleedPlayer` para cualquier Warrior Soul activa. La afinidad
    Bleed sube chance y duracion; `Blood Flow` alarga; `Execution` da dano vs
    sangrantes (todo Warrior-wide).
  - El **Espadachin** es la maestria: garantiza el sangrado en cada golpe de filo
    (`SwordsmanPlayer.OnHitNPCWithItem` gateado por `IsActiveSwordsman`).
  - Se retiro el sistema de 5 stacks + "EXECUTE!" de `SubclassEffectsPlayer`
    (se reconvertira en tecnica del Rastro Carmesi en la Fase 2).
- Verificacion: `dotnet build -t:Compile` 0/0; suite 64/64.
- Pendientes/riesgos: Fase 2 = recurso Rastro Carmesi + barra UI + tecnica(s).
  Sync MP del debuff/timer es best-effort (cliente-driven, como antes); revisar si
  se quiere autoridad de servidor. Textura del debuff es placeholder.

## 2026-07-08 - Arboles de pasivas ampliados (3 -> 5 por rama)

- Objetivo: cada rama de afinidad topaba en 3 nodos ("solo hay 3 mejoras por
  subclase"); dar profundidad y decisiones de build.
- Archivos principales: `Content/Passives/PassiveRegistry.cs`,
  `Content/Players/EterniaStatsPlayer.cs`,
  `tests/PassiveTreeDepthSourceSmokeTest.ps1` (nuevo).
- Cambios: se agregaron 2 nodos (tier 4 y 5) a las 18 ramas -> 36 pasivas nuevas,
  90 nodos en total. Escalado uniforme: tier 4 = coste 2 / afinidad 6, tier 5 =
  coste 3 / afinidad 7, encadenados por `requiredPassive`. Cada nodo nuevo aplica
  un efecto real en `EterniaStatsPlayer` (dano, crit, velocidad, defensa,
  penetracion, mana o +minion) que coincide con su descripcion.
- Verificacion: `dotnet build -t:Compile` 0/0; suite 64/64
  (nuevo `PassiveTreeDepthSourceSmokeTest`, rojo->verde por TDD).
- Pendientes/riesgos: balance sin probar in-game; varias ramas de Summoner dan
  +1 minion (stackeable). Revisar el scroll de `PassiveUI` con 5 filas por rama.

## 2026-07-06 - Banner de promocion (fuera del chat) + sonido

- Objetivo: la promocion a subclase salia como mensaje de chat; darle fanfarria.
- Archivos: `Content/UI/PromotionBannerUI.cs` (nuevo),
  `Content/Players/PromotionRewardPlayer.cs`,
  `tests/PromotionBannerSourceSmokeTest.ps1` (nuevo).
- Cambios: nuevo `PromotionBannerUI` -> banner dramatico ("PROMOTION!" + nombre de
  la subclase, con glow y borde pulsante, ~3.7s). Al promocionar dispara el banner
  + sonido (`SoundID.Item37`) en vez de `Main.NewText`. Se limpio
  `GivePromotionReward` (ya no manda chat).
- Verificacion: `dotnet build -t:Compile` 0/0; suite 63/63. Falta reload in-game.

## 2026-07-06 - Armas de clase crafteables desde el minuto 1

- Objetivo: tras quitar el arma inicial, asegurar que ninguna clase arranque rota.
- Contexto: las 4 armas de clase YA tenian receta (mi nota previa de "sin fuente"
  estaba equivocada). Se simplificaron las 2 con gate temprano (ApprenticeWand
  pedia Fallen Star = noche; TrainingWhip pedia Rope) a solo 10 madera, como las
  otras dos, para que cualquier clase se arme desde el minuto 1.
- Archivos: `Content/Items/Weapons/Magic/ApprenticeWand.cs`,
  `Content/Items/Weapons/Summoner/TrainingWhip.cs`,
  `tests/StarterWeaponRecipeSourceSmokeTest.ps1` (nuevo).
- Verificacion: `dotnet build -t:Compile` 0/0; suite 62/62.

## 2026-07-06 - Sin arma inicial al activar Class Soul

- Objetivo: activar una Class Soul ya NO regala un arma inicial (pedido del usuario).
- Archivos: `Content/Players/EterniaPlayer.cs`, `tests/StarterLoadoutSourceSmokeTest.ps1`,
  docs (`gameplay-systems`, `ai-handoff`, `decision-log`).
- Cambios: eliminado todo el sistema de arma inicial (`GiveStarterWeaponIfNeeded`,
  `GiveStarterWeapon`, `GiveStarterStack`, `HasItem`, flags `*StarterGiven` y su
  save/load). El test se repuso para verificar la ELIMINACION.
- Verificacion: `dotnet build -t:Compile` 0/0; suite 61/61.
- Pendientes/riesgos: las armas starter quedan sin fuente; un Mage/Ranger/Summoner
  nuevo no tiene arma de clase y el Copper Shortsword vanilla (melee) lo mataria.
  Decidir mitigacion (craftear armas de clase, o algo).

## 2026-07-06 - Aviso de puntos sin gastar en la barra de EXP

- Objetivo: recordar al jugador que tiene Stat/Passive points por gastar.
- Archivos: `Content/UI/ExpBarUI.cs`,
  `tests/UnspentPointsHintSourceSmokeTest.ps1` (nuevo).
- Cambios: cuando hay puntos sin gastar, la barra de EXP crece y muestra una linea
  PULSANTE ("N Stat & M Passive points to spend"); sin puntos, queda compacta.
- Verificacion: `dotnet build -t:Compile` 0/0; suite 61/61. Falta reload in-game.

## 2026-07-06 - Banner de level-up (fuera del chat) + sonido

- Objetivo: quitar el spam de 3 mensajes de chat al subir de nivel.
- Archivos: `Content/UI/LevelUpBannerUI.cs` (nuevo),
  `Content/Players/EterniaLevelPlayer.cs`,
  `tests/LevelUpBannerSourceSmokeTest.ps1` (nuevo).
- Cambios:
  - Nuevo `LevelUpBannerUI`: banner centrado que aparece, sube un poco y se
    desvanece (~2.5s) mostrando "LEVEL UP!", el nivel y las recompensas
    (+Stats / +Passives, acumuladas si subes varios niveles de golpe).
  - `LevelUp` ahora dispara el banner + un sonido (`SoundID.Item4`) en vez de 3
    `Main.NewText`. Se conserva el CombatText "LEVEL X" sobre el jugador.
- Verificacion: `dotnet build -t:Compile` 0/0; suite 60/60. Falta reload in-game.

## 2026-07-06 - HUD movido a arriba-centro (fuera del chat)

- Objetivo: los paneles en abajo-izquierda los tapaba el chat.
- Archivos: `Content/UI/EterniaUI.cs` (helper `GetTopCenterPanel`), `ExpBarUI.cs`,
  `ClassProgressionUI.cs`, `CursedMageUI.cs`, `ElementalistUI.cs`,
  `NecromancerUI.cs`, `tests/ExpBarPlacementSourceSmokeTest.ps1` (nuevo).
- Cambios: nuevos helpers `GetTopCenterPanel` y `GetTopRowPanel`. Se movieron
  TODOS los paneles de abajo-izquierda a un HUD arriba-centro (despejado del chat
  abajo-izq, minimapa arriba-der, y barra de vida de boss abajo-centro): la barra
  de EXP y la progresion de clase van LADO A LADO en una fila arriba (via
  `GetTopRowPanel`), y los medidores de subclase Cursed/Elementalist/Necromancer
  (mutuamente exclusivos) van centrados justo debajo de esa fila.
- Verificacion: `dotnet build -t:Compile` 0/0; suite 59/59. Falta reload in-game
  para confirmar el stack (y ajustar posiciones si algo se encima).

## 2026-07-06 - Badge de nivel en todos los enemigos + flair por tier

- Objetivo: el usuario reporto que los mobs (mayormente Common) no mostraban
  nivel/rareza, y pidio algo mas caracteristico por rareza.
- Archivos: `Content/Globals/EterniaGlobalNPC.cs`,
  `tests/BossRarityBadgeSourceSmokeTest.ps1`.
- Cambios:
  - `PostDraw` ahora muestra badge en TODO enemigo real (gate por `ShouldIgnore`,
    que excluye critters / town / friendly). Common no-boss recibe una etiqueta
    minima "Lv.X" (gris, pequena, sin placa) para no saturar; no-Common y bosses
    reciben el badge completo con placa/glow.
  - Flair por tier: Mythic/Ancient/Nightmare tienen un segundo anillo exterior
    contra-rotatorio; el aura de Nightmare TIEMBLA (se siente inestable/aterrador).
- Verificacion: `dotnet build -t:Compile` 0/0; suite 58/58. Falta reload in-game.

## 2026-07-06 - Escalera de rareza ampliada (Mythic/Ancient/Nightmare)

- Objetivo: mas emocion cuando cae un enemigo muy raro.
- Archivos: `Content/Globals/EterniaGlobalNPC.cs`, `tests/RarityVisualsSourceSmokeTest.ps1`.
- Cambios:
  - 3 tiers nuevos sobre Legendary: **Mythic** (~0.8%), **Ancient** (~0.3%),
    **Nightmare** (~0.1%) en enemigos normales; los bosses sesgan mucho mas raro.
    Ladder normal: Common 68 / Uncommon 17 / Rare 8 / SuperRare 4 / Legendary 1.8 /
    Mythic 0.8 / Ancient 0.3 / Nightmare 0.1 (%).
  - Cada tier con color propio (Mythic violeta, Ancient teal, Nightmare rojo
    sangre), particula (PurpleTorch / IceTorch / Shadowflame), intensidad de aura
    y stats. Tanques con dano moderado: se respeto el guard de no-8x vida / 4x
    dano-defensa en enemigos NORMALES; los bosses escalan un poco mas.
  - XP escala fuerte con la rareza (Mythic x9, Ancient x15, Nightmare x25).
  - Aura limitada a 18 copias por perf.
- Verificacion: `dotnet build -t:Compile` 0/0; suite 58/58. Falta reload in-game.

## 2026-07-06 - Juice visual de rareza (aura + badge dramatico)

- Objetivo: que las rarezas altas (SuperRare/Legendary) se sientan amenazantes.
- Archivos: `Content/Globals/EterniaGlobalNPC.cs`,
  `tests/RarityVisualsSourceSmokeTest.ps1` (nuevo).
- Cambios (todo escala con `GetRarityIntensity`):
  - `PreDraw`: aura de ecos tintados del color de rareza alrededor del enemigo,
    pulsante y giratoria. Legendary = halo grande y ominoso; Uncommon = sutil.
  - `DrawEffects`: luz que late + particulas mas densas/grandes segun rareza
    (`RedTorch` para Legendary, `GoldFlame` para SuperRare, `Enchanted_Gold` resto).
  - Badge (`DrawEnemyBadge`): placa de fondo semitransparente + subrayado de color
    + glow-halo detras del texto, con tamano y pulso segun rareza.
- Verificacion: `dotnet build -t:Compile` 0/0; suite 58/58. Falta reload in-game;
  los numeros (intensidad, radios, alfas) son faciles de ajustar al gusto.

## 2026-07-06 - Los bosses siempre muestran su badge de rareza/nivel

- Objetivo: los bosses casi nunca mostraban el badge "Rareza Lv.X" porque rolean
  Common ~65% (BossProfiles) y el badge se saltaba para Common (reportado).
- Archivos: `Content/Globals/EterniaGlobalNPC.cs`,
  `tests/BossRarityBadgeSourceSmokeTest.ps1` (nuevo).
- Cambios: `PostDraw` ahora solo salta el badge para enemigos Common NO-boss; los
  bosses siempre muestran su rareza + nivel (incluido Common). TDD.
- Verificacion: `dotnet build -t:Compile` 0/0; suite 57/57. Falta reload in-game.

## 2026-07-06 - Fix z-order de tooltips (Stats + Passive)

- Objetivo: los tooltips de hover salian DETRAS de las filas/paneles siguientes
  porque se dibujaban inline a mitad del loop (reportado por el usuario).
- Archivos principales:
  - `Content/UI/EterniaUI.cs` (`QueueTooltip` + `DrawQueuedTooltip`)
  - `Content/UI/StatsUI.cs`, `Content/UI/PassiveUI.cs`
  - `tests/TooltipZOrderSourceSmokeTest.ps1` (nuevo)
- Cambios:
  - Tooltip diferido en `EterniaUI`: `QueueTooltip` guarda el tooltip durante el
    pase y `DrawQueuedTooltip` lo pinta al FINAL (encima de todo).
  - `StatsUI` y `PassiveUI` encolan el tooltip de hover y lo pintan al final del
    panel -> ya no queda detras. Ninguna otra UI dibuja tooltips inline.
  - TDD: `TooltipZOrderSourceSmokeTest` (fallando primero). Ajustado
    `UIReworkSourceSmokeTest` al nuevo patron.
- Verificacion:
  - `dotnet build -t:Compile`: 0/0. Suite: 56/56. Falta reload in-game.

## 2026-07-06 - Multijugador: rareza, penalizacion y XP MP-safe

- Objetivo: hacer el mod jugable en multijugador real (pedido del usuario).
- Archivos principales:
  - `Content/Globals/EterniaGlobalNPC.cs` (rareza server-side + sync; XP en red)
  - `Content/Players/EterniaPlayer.cs` (guard de penalizacion al jugador local)
  - `ETERNIA.cs` (HandlePacket + enum `EterniaMessageType`)
  - `tests/{EnemyRarityMultiplayer,SoulPenaltyMultiplayer,ExperienceMultiplayer}SourceSmokeTest.ps1` (nuevos)
- Cambios:
  - Rareza: se rolea SOLO en el servidor (guard `MultiplayerClient`) y se
    sincroniza via `SendExtraAI`/`ReceiveExtraAI`; el cliente reaplica scale/lifeMax
    una vez (guard idempotente `applied`). Ya no desync entre clientes.
  - Penalizacion de Soul: `PostUpdateEquips` solo actua sobre el jugador local
    (`whoAmI == Main.myPlayer`); ya no intenta matar/penalizar remotos.
  - XP: `OnKill` es server-authoritative; en servidor envia `ModPacket`
    `AddExperience` al cliente que mato; ese cliente aplica el XP y muestra el
    level-up. En SP se aplica directo. Se quito el broadcast global de `Main.NewText`.
  - TDD: 3 tests MP nuevos, escritos fallando primero.
- Verificacion:
  - `dotnet build -t:Compile`: 0 warnings, 0 errores. Suite: 55/55.
  - PENDIENTE: prueba real MP (servidor + 2 clientes).
- Pendientes/riesgos (MP menor): `EterniaAmmoGlobalItem` rand por-cliente;
  verificar proyectiles/minions en MP; bonos de stat en remotos son cosmeticos.

## 2026-07-06 - Hardening: pasada de bugs + ultimo espanol + plan v1

- Objetivo: revisar sistemas sin cobertura de test buscando bugs, completar la
  traduccion a ingles, y aterrizar el plan de v1.
- Archivos principales:
  - `Content/Players/EterniaLevelPlayer.cs`
  - `Content/Globals/EterniaGlobalItem.cs`
  - `docs/v1-checklist.md` (nuevo)
- Hallazgos y cambios:
  - Single-player: SIN crashes. XP/rareza/ammo solidos en SP.
  - Ultimo espanol user-facing: mensajes de level-up ("Ahora eres nivel...",
    "Stat Points obtenidos", "Passive Point obtenido") -> ingles ("You are now
    level...", "gained"). Tambien el comentario de `EterniaGlobalItem`. Barrido
    final: `Content` ya no tiene NADA de espanol.
  - MULTIJUGADOR (documentado, NO arreglado, seria enganoso medio-hacerlo): XP,
    rareza y ammo no son MP-safe (`OnKill` server-side + `Main.NewText` broadcast,
    `Main.rand` por-cliente en rareza/ammo, ModPlayer sin sync). Ver v1-checklist.
  - Nuevo `docs/v1-checklist.md`: inventario de sprites compartidos (art TODO),
    lista tecnica, y notas de metadata (la descripcion de Workshop esta
    desactualizada re: la regla de penalizacion).
- Verificacion:
  - `dotnet build -t:Compile`: 0 warnings, 0 errores. Suite: 52/52.

## 2026-07-06 - Clamp de overlays UI + null-guard de save

- Objetivo: que los overlays anclados al jugador no se salgan de pantalla en los
  bordes (roadmap P1) y endurecer el LoadData de rewards.
- Archivos principales:
  - `Content/UI/EterniaUI.cs` (helper `ClampWorldAnchored`)
  - `Content/UI/{BaseClassResource,ArcherFocus,Berserker,EnergyHeat,Gunner,StunnerCharge,Virtuoso,FighterCombo}UI.cs`
  - `Content/Players/PromotionRewardPlayer.cs`
  - `tests/OverlayClampSourceSmokeTest.ps1` (nuevo)
- Cambios:
  - Nuevo helper `EterniaUI.ClampWorldAnchored(anchor, offsetLeft, offsetTop,
    width, height)` que corre el drawPos para mantener el bounding box del overlay
    dentro de la pantalla (reusa `ClampToScreen`).
  - Los 8 overlays anclados al jugador rutean su drawPos por el helper, con su
    bounding box (incluye las pills que van por encima de la barra).
  - null-guard en `PromotionRewardPlayer.LoadData` (evita NRE si el tag
    `AwardedPromotions` deserializa a null en un save malformado).
  - TDD: `OverlayClampSourceSmokeTest.ps1` escrito fallando primero.
- Verificacion:
  - `dotnet build -t:Compile`: 0 warnings, 0 errores. Suite: 52/52 PASSED.
  - Falta reload in-game: pegarse a un borde de pantalla con una subclase activa y
    confirmar que la barra ya no se corta.
- Pendientes/riesgos:
  - Los bounding boxes son aproximados (barra + pills). Si algun elemento aun
    asoma en un borde, ajustar los offsets de ese overlay.

## 2026-07-06 - Consolidacion de localizacion COMPLETADA (fuente: en-US.hjson)

- Objetivo: cerrar la localizacion con UNA fuente viva (`en-US.hjson`), portar
  contenido que estaba atrapado en el archivo muerto y re-apuntar los tests.
- Archivos principales:
  - `en-US.hjson` (fuente viva)
  - `Localization/en-US_Mods.ETERNIA.hjson` (vaciado / retirado)
  - `tests/{LocalizationContent,NPCLocalization,KeybindDefaults,SummonerWhip,PromotionLocalization,RemovedCartomancerResidue,LocalizationIntegrity}SourceSmokeTest.ps1`
- Cambios:
  - Limpiados los nombres de keybinds ("Toggle  Soul  U I" -> "Toggle Soul UI",
    etc.) en el archivo vivo.
  - Portados al archivo vivo los tooltips reales que solo vivian en el muerto:
    WeakCurse, BloodCurse, TrainingBlade (Momentum), ApprenticeWand (Charge),
    TrainingBow (Focus), TrainingWhip (Bond).
  - Eliminada la clave huerfana `NoSoulDebuff` del archivo vivo (clase ya borrada).
  - Re-apuntados los 7 tests de localizacion a `en-US.hjson` (antes validaban el
    archivo muerto = confianza falsa). `LocalizationIntegrity` reescrito para el
    archivo vivo (self-ref, labels con doble espacio, nombre del debuff).
  - Vaciado el `Localization/en-US_Mods.ETERNIA.hjson` (comentario + objeto vacio).
- Verificacion:
  - Suite: 51/51 PASSED. `git diff --check`: exit 0.
- Pendientes/riesgos:
  - Falta reload in-game para ver los tooltips y nombres de keybind ya bien.
  - El archivo muerto sigue en disco (vaciado) por OneDrive/tModLoader; para
    borrarlo de verdad, mover el repo fuera de OneDrive y `git rm`.

## 2026-07-06 - Eternal NPC convertido a Town NPC permanente

- Objetivo: que el Eternal NPC persista y este siempre disponible (desaparecia al
  recargar el mundo porque no era townNPC).
- Archivos principales:
  - `Content/NPCs/EternalNPC.cs`
  - `Content/NPCs/EternalNPC_Head.png` (nuevo, placeholder)
- Cambios:
  - `EternalNPC` -> `townNPC=true`, defaults de town NPC, `CanTownNPCSpawn=true`,
    `SetNPCNameList` ["Eternal"]. Ahora se guarda con el mundo y se muda a casas.
  - Se creo una textura `_Head` placeholder (copia del sprite del cuerpo).
  - Dialogo/boton sin cambios (ya en ingles); `EternalNPCSystem` intacto (fallback).
- Verificacion:
  - `dotnet build -t:Compile`: 0 warnings, 0 errores.
  - Suite: 51/51 PASSED.
  - Falta reload in-game: darle una casa vacante y confirmar que se muda y persiste.
- Pendientes/riesgos:
  - Reemplazar `EternalNPC_Head.png` por un head propio (hoy es el sprite del cuerpo,
    se vera grande en el icono del mapa/casa).

## 2026-07-06 - Todo el texto visible pasa a ingles

- Objetivo: el usuario quiere el mod parejo en ingles. Traducir todo el texto
  hardcodeado en espanol que ve el jugador.
- Archivos principales:
  - `Content/NPCs/EternalNPC.cs` (dialogos + boton + mensajes NewText)
  - `Content/Souls/SoulRules.cs` (GetWrongWeaponMessage, 5 mensajes por clase)
  - `Content/Players/CursedMagePlayer.cs` (mensajes de muerte por corrupcion)
  - `Content/Players/PromotionRewardPlayer.cs` (mensaje de promocion)
  - `en-US.hjson` (Buffs SoulLessDebuff + SoulViolationDebuff a ingles)
- Cambios:
  - Todo el dialogo del Eternal NPC, los mensajes de arma incorrecta, muerte por
    corrupcion y promocion desbloqueada ahora en ingles.
  - Debuffs: `Lost Soul` / "A body without a soul is worthless..." y
    `Soul Violation` / "Your soul rejects the weapon you tried to use.".
  - Unico espanol restante: 2 comentarios internos en `EterniaGlobalItem.cs`
    (no visibles para el jugador; se dejaron como notas de dev).
- Verificacion:
  - `dotnet build -t:Compile`: 0 warnings, 0 errores.
  - Suite: 51/51 PASSED. `git diff --check`: exit 0.
  - Falta reload in-game para confirmar los textos del NPC.

## 2026-07-06 - CORRECCION localizacion: el archivo vivo es en-US.hjson raiz

- Objetivo: corregir la direccion de la consolidacion previa (estaba invertida) y
  arreglar el debuff que in-game mostraba la clave cruda.
- Contexto: la imagen in-game mostro `Mods.Eternia.Buffs.SoulLessDebuff.Description`,
  probando que el mod resuelve `Mods.Eternia.*` -> `en-US.hjson` RAIZ (gestionado
  por tModLoader), NO el `Localization/...ETERNIA.hjson` (`Mods.ETERNIA.*`, muerto).
- Cambios:
  - `en-US.hjson`: `Buffs.SoulLessDebuff` -> DisplayName "Alma Perdida",
    Description "Un cuerpo sin alma no sirve...". Arregla el debuff visible.
- Verificacion:
  - Suite: 51/51 (sin cambios; OJO: los tests de localizacion aun validan el
    archivo MUERTO, pendiente re-apuntarlos a en-US.hjson).
  - Falta reload in-game para confirmar el texto del debuff.
- Pendientes/riesgos:
  - Re-consolidar de verdad sobre `en-US.hjson`: portar los tooltips reales
    (curses, starter weapons) que hoy solo viven en el archivo muerto, re-apuntar
    los ~6 tests de localizacion a `en-US.hjson`, y retirar el `Localization/`
    muerto. La entrada previa "Consolidacion de localizacion" quedo invertida.

## 2026-07-06 - Penalizacion por no tener Soul equipada + limpieza de debuffs

- Objetivo: implementar la regla "un cuerpo siempre ocupa una soul" y consolidar
  los debuffs de Soul.
- Archivos principales:
  - `Content/Players/EterniaPlayer.cs`
  - `Content/Buffs/NoSoulDebuff.cs` (ELIMINADO)
  - `Localization/en-US_Mods.ETERNIA.hjson`
  - `tests/NoSoulPenaltySourceSmokeTest.ps1` (nuevo)
  - `tests/SoulInventorySourceSmokeTest.ps1`, `tests/ResourceTexturePathsSourceSmokeTest.ps1`
- Contexto: el usuario probo con Empty Soul en inventario y no habia castigo. Se
  decidio penalizar SIEMPRE que no haya Soul equipada (invierte el invariante
  "fresh player sin penalizacion"). Ver `decision-log.md`.
- Cambios:
  - `PostUpdateEquips` ahora aplica `ApplyNoSoulPenalty` cuando `!HasAnySoul`
    (ninguna Soul equipada), incluido el jugador recien creado. Se quito el gate
    `HasClassSoulAvailable` (ya no escanea inventario -> cierra la fuga de banco).
  - `ApplyNoSoulPenalty` ahora aplica `SoulLessDebuff` ("Alma Perdida"), no
    `NoSoulDebuff`. Se elimino `NoSoulDebuff` (huerfano/redundante).
  - TDD: `NoSoulPenaltySourceSmokeTest.ps1` escrito fallando primero.
  - Docs actualizados: `ai-handoff.md`, `current-state.md`, `gameplay-systems.md`.
- Verificacion:
  - Suite completa: 51/51 PASSED.
  - `dotnet build -t:Compile`: 0 warnings, 0 errores.
  - Falta reload in-game para confirmar visualmente el debuff "Alma Perdida" y que
    equipar la Empty Soul quita la penalizacion.
- Pendientes/riesgos:
  - Penaliza desde el spawn: confirmar en juego que se siente bien (es lo pedido).

## 2026-07-06 - Consolidacion de localizacion + suite portable

- Objetivo: dejar UNA sola fuente de verdad de localizacion que resuelva in-game,
  arreglar los textos rotos de Souls, y hacer la suite de tests portable.
- Archivos principales:
  - `Localization/en-US_Mods.ETERNIA.hjson` (canonico)
  - `en-US.hjson` (vaciado; OneDrive impide su borrado real)
  - `tests/LocalizationIntegritySourceSmokeTest.ps1` (nuevo)
  - `tests/SoulRulesBehaviorSmokeTest.ps1`
  - `tests/{LocalizationContent,NPCLocalization,KeybindDefaults,SummonerWhip,RemovedCartomancerResidue}SourceSmokeTest.ps1`
- Contexto: el `en-US.hjson` raiz estaba 100% muerto (envuelto en `Mods.Eternia.*`;
  el nombre interno del mod es `ETERNIA`, asi que sus ~150 claves nunca resolvian).
  El archivo `Localization/` es el que si resuelve (auto-prefijo `Mods.ETERNIA.*`),
  pero tenia un bloque `Mods: {...}` anidado muerto y bugs en las claves vivas.
- Cambios:
  - Bug in-game corregido: `Buffs.SoulLessDebuff.Description` era auto-referencial
    (mostraba la clave cruda). Ahora DisplayName `Alma Perdida` / Description real.
  - `Items.EmptySoul.Tooltip` estaba vacio; se restauro el texto autor `Esta SOUL
    esta vacia...`. Ambos textos estaban atrapados en el bloque muerto anidado.
  - Eliminado el bloque `Mods: {...}` anidado muerto del archivo canonico.
  - `en-US.hjson` era un duplicado 100% muerto. Migrados los 5 tests que lo leian
    para apuntar solo al archivo canonico. NOTA: OneDrive restaura los borrados de
    archivos, asi que en vez de borrarlo se vacio (objeto hjson vacio + comentario).
    Para eliminarlo de verdad: mover el repo fuera de OneDrive y `git rm en-US.hjson`.
  - `SoulRulesBehaviorSmokeTest.ps1` ahora resuelve el install de tModLoader por
    `TML_INSTALL_DIR` -> el import de `..\tModLoader.targets` -> ubicaciones Steam
    comunes, y hace SKIP elegante si no encuentra tModLoader/dotnet. Ya no clava
    `C:\Program Files (x86)\Steam\...`.
  - TDD: `LocalizationIntegritySourceSmokeTest.ps1` codifica los invariantes (sin
    self-ref, sin bloque `Mods:` muerto, sin placeholders, tooltip presente). Se
    escribio primero fallando, luego se implemento el fix.
- Verificacion:
  - Suite completa: 50/50 PASSED (49 previos + el nuevo; ya sin el fallo de path).
  - `git diff --check`: exit 0.
  - `dotnet build`: compila a DLL con 0 warnings; el empaquetado `.tmod` sigue
    fallando con TML003 solo porque tModLoader esta abierto (lock), no por codigo.
    Falta un reload real in-game para confirmar visualmente los textos.
- Pendientes/riesgos:
  - Verificar in-game (reload) que las descripciones de debuff y el tooltip de
    EmptySoul se muestran bien.
  - Deuda menor abierta (del assessment): fuga de penalizacion de Soul si la Class
    Soul se guarda en Void Vault/Piggy Bank (SoulInventory solo escanea
    inventario+armadura); 8 overlays de UI sin clamp de pantalla; null-guard en
    `PromotionRewardPlayer.LoadData`.

## 2026-07-03 - Handoff docs para Claude Code

- Objetivo: crear documentacion para que Claude Code pueda continuar el mod con
  contexto tecnico y reglas operativas.
- Archivos principales:
  - `docs/README.md`
  - `docs/ai-handoff.md`
  - `docs/current-state.md`
  - `docs/gameplay-systems.md`
  - `docs/technical-architecture.md`
  - `docs/ui-rework.md`
  - `docs/testing-verification.md`
  - `docs/roadmap-known-issues.md`
  - `docs/claude-code-workflow.md`
  - `docs/change-log.md`
  - `docs/decision-log.md`
- Cambios:
  - Documentado estado actual del mod.
  - Documentado flujo de Souls, penalizaciones, UI, tests y roadmap.
  - Agregado protocolo para registrar cambios, decisiones y reorganizaciones.
- Verificacion:
  - ASCII check sobre `docs/*.md`.
  - `git diff --check -- .\docs`.
- Pendientes/riesgos:
  - Falta prueba manual in-game de reload/UI.
  - Falta resolver si Summoner queda solo con Necromancer o conserva varias
    promociones temporalmente.

## 2026-07-03 - Rework de UI y hardening de Soul gating

- Objetivo: mejorar UI y reforzar que subclases/proyectiles no funcionen sin
  Soul activa correcta.
- Archivos principales:
  - `Content/UI/EterniaUI.cs`
  - `Content/UI/PassiveUI.cs`
  - `Content/UI/StatsUI.cs`
  - `Content/UI/SoulUI.cs`
  - `Content/UI/SoulUISystem.cs`
  - `Content/NPCs/BleedGlobalNPC.cs`
  - `Content/Projectiles/Necromancer/BaseNecroMinion.cs`
  - `Content/Projectiles/Summoner/BaseEterniaWhipProjectile.cs`
  - `tests/*.ps1`
- Cambios:
  - Rework visual y layout de paneles principales.
  - Paneles `Soul`, `Stats` y `Passive` ahora son mutuamente exclusivos.
  - Bleed de Swordsman valida `IsActiveSwordsman`.
  - Minions de Necromancer validan `IsActiveNecromancer`.
  - Whip projectiles validan owner, Summoner Soul y required subclass.
- Verificacion:
  - `dotnet build .\ETERNIA.csproj`: 0 warnings, 0 errores.
  - Suite completa: `ALL 49 SMOKE TESTS PASSED`.
  - `git diff --check`: exit code 0, solo warnings LF/CRLF.
- Pendientes/riesgos:
  - Overlays anclados al jugador todavia necesitan helper de clamp/flip.
  - Decision Summoner/Necromancer pendiente.

