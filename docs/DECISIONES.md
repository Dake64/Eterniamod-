# Decisiones vigentes

Lista corta: una línea por decisión que **sigue en pie**. La explicación larga (contexto,
consecuencias, archivos) está en `decision-log.md`, bajo la misma fecha. Las decisiones nuevas se
añaden al final con el siguiente número; una decisión reemplazada se mueve abajo, a
"Reemplazadas", sin borrarla.

Formato: **D-número** · fecha · decisión. *Por qué:* una línea.

## Reglas del Alma y de las clases

- **D-001** · 2026-07-03 · Las penalizaciones del Alma son parte central: usar un arma de otra
  clase con un Alma de clase puesta mata al jugador. *Por qué:* sin castigo, la clase sería
  opcional y el mod perdería su identidad.
- **D-002** · 2026-07-03 · Las Almas se activan como accesorios; el Alma Vacía no da clase.
  *Por qué:* la clase se lleva puesta y se ve en el equipo.
- **D-003** · 2026-07-03 · El Cartomante queda descartado; no se reintroduce nada de él.
  *Por qué:* decisión del dueño.
- **D-004** · 2026-07-06 · Sin ningún Alma equipada, el jugador queda debilitado (incluido un
  personaje nuevo). *Por qué:* "un cuerpo siempre ocupa un Alma": empuja a elegir clase desde el
  inicio.
- **D-005** · 2026-07-06 · Activar un Alma no regala arma; las armas de práctica se fabrican con
  10 de madera. *Por qué:* el Alma solo define la clase, y cualquier clase puede armarse desde el
  minuto 1.
- **D-006** · 2026-07-06 · El Eterno es un NPC del pueblo permanente. *Por qué:* entrega el Alma
  Vacía y tiene la tienda; tiene que estar siempre.
- **D-007** · 2026-07-13 · El Nigromante es subclase del Mago (desde 2026-09-19, dueño de la
  ruta Sombra); el Invocador queda con 3 rutas. *Por qué:* sus muertos hacen daño mágico.

## Subclases y mecánicas

- **D-008** · 2026-07-08 · El sangrado es del Guerrero, solo con espadas elegibles y con la
  probabilidad visible. *Por qué:* que no toda espada sangre y que el jugador vea su chance.
- **D-009** · 2026-07-08 · El Rastro Carmesí es solo del Espadachín. *Por qué:* separado del
  sangrado, otras subclases del Guerrero pueden usar el sangrado.
- **D-010** · 2026-07-09 · Cada subclase tiene una mecánica propia, no solo "+stats".
  *Por qué:* es lo que hace que cada subclase se sienta distinta.
- **D-011** · 2026-07-09 · Las barras de recurso son de la SUBCLASE; las clases base no tienen.
  *Por qué:* el recurso es lo que ganas al promoverte.
- **D-012** · 2026-07-09 · La descripción de cada nodo del árbol dice su efecto real.
  *Por qué:* el jugador decide con lo que lee.
- **D-013** · 2026-07-10 · Los escudos son una categoría de arma con Aura Defensiva; su daño
  crece con la defensa. *Por qué:* el Guardián pelea con su aguante.
- **D-014** · 2026-07-14 · Cada subclase del Invocador consigue sus invocaciones de forma
  distinta (el Domador las DOMA). *Por qué:* que las rutas no se repitan.
- **D-015** · 2026-07-16 · La Ejecución Carmesí es un remate que escala en 3 escalones dentro
  de hardmode; los jefes no mueren de golpe. *Por qué:* "quiero que se sienta ese poder".
- **D-016** · 2026-09-16 · Cada subclase tiene su propio VERBO de habilidad (distinto en forma,
  no solo en cifras), siempre en la Class Skill (Q). *Por qué:* cambiar números no separa dos
  habilidades con la misma forma.
- **D-017** · 2026-09-16 · Una rama de pasivas paga desde el primer punto, antes de la
  promoción. *Por qué:* invertir antes del Muro tiene que notarse.
- **D-018** · 2026-09-16 · Gastar el recurso de una subclase da más que sostenerlo.
  *Por qué:* un remate que quita tanto como da no se usa.
- **D-019** · 2026-09-17 · Lo que da un estado de subclase no repite lo que da su árbol; una
  rama no crece: lo nuevo sustituye nodos flojos. *Por qué:* evitar bonos duplicados y árboles
  inflados.
- **D-020** · 2026-10-01 · El Elementalista se queda con UN elemento de cuatro, elegido en el
  árbol. *Por qué:* una identidad clara en vez de cambiar de elemento a cada rato.
- **D-021** · 2026-10-07 · El Gunner se rehízo como Gunslinger: puntos débiles que solo él ve y
  Dead Eye en la Q. Los 3 Ranger no se solapan. *Por qué:* diseño del dueño; el Momentum y un
  Dead Eye que se disparaba solo no convencían.
- **D-051** · 2026-12-05 · El Energy Gunner: la **Temperatura se gasta**. Disparar armas de
  energía calienta; la Q es la **Descarga**, un rayo que atraviesa en línea, más fuerte cuanto
  más calor tenías, y deja el calor en 0 (mínimo 30 %, sin enfriamiento fijo). Mantener el calor
  da poco (solo cadencia); sobrecalentarse sigue doliendo y bloquea. Escalones: Muro = la
  Descarga; Plantera = la **línea roja** (Descarga al 90 %+ = Sobrecarga, x1,5 y fuego en el
  suelo); Moon Lord = sin bloqueo y el rayo se barre con el cursor. Keystone **MELTDOWN**. Solo
  las armas de energía calientan, sin candado. Diseño completo: `docs/energy-gunner-discharge.md`.
  *Por qué:* el calor de antes era un termostato (quedarse en 70-99 % siempre); ahora cada ciclo
  es una decisión: descargar ya o arriesgarse a llegar a la línea roja. Elegido por el dueño en
  cuatro rondas de `/grill-me` ("si a todo", "siii esta bien").
  **Ajuste del paso 6 (2026-12-05, por simulación, `tools/sim_energy_discharge.ps1`; sin jugar,
  pendiente del visto bueno del dueño):** tal como quedó en los pasos 1 a 5, descargar bien rendía
  MENOS que el arma sola (de -5 % a -58 %). Cambios: (1) las armas **siguen disparando mientras
  sale el rayo** (el coste de la Descarga es el calor, la regla 3; esperar castigaba dos veces a las
  armas rápidas); (2) **todas las armas se llenan en 5 s de fuego** (su calor por disparo sale de su
  velocidad; la Railgun Mk II y la Fusion Rifle, un 30 % más); (3) el calor **espera medio segundo**
  antes de enfriarse (antes 8 ticks: las armas lentas se enfriaban entre disparo y disparo);
  (4) **un rayo más largo golpea más veces** (el del Moon Lord paga +50 %; Long Exposure y la Laser
  Rifle, +33 %); (5) la Descarga paga **un 20 %** de lo guardado (antes 30 %); los dos rayos del
  Reactor Cannon, la mitad cada uno. Resultado: +14-22 % en el Muro, +38 % tras Plantera, +57 % en
  la pelea del Moon Lord y +77-121 % después, como el Gunslinger y el Archer.
- **D-052** · 2026-12-06 · El Advanced Summoner es **el Invocador mejorado**: más huecos de
  invocación y una Q que **mejora sus invocaciones**. Sirve con todas las invocaciones (vanilla y
  del mod); sus 6 bastones (que se funden unos de otros, medio hueco cada criatura) son su
  arsenal propio. **+1 hueco** al ascender y **+4** en su rama (nodos 3, 8, 13 y 18), solo para
  él. La Q es la **ASCENSIÓN**: 6 s en que tus invocaciones se ven más grandes y brillan, pegan un
  20 % más y cada golpe lanza un **eco** (30 % del golpe) que salta a otro enemigo, o al mismo si
  está solo. Escalones: Plantera = 7 s y el eco salta a 2 enemigos; Moon Lord = 8 s y al terminar
  cada invocación lanza una explosión final. La barra **Command** se llena con los golpes de tus
  invocaciones (unos 10 s con el ejército completo; más lento con menos), el doble sobre el
  enemigo marcado; se vacía despacio fuera de combate; tras la Ascensión, 10 s de descanso sin
  llenarse. Se van el Overclock y el bono Legión (repetía lo de los huecos, D-019); se queda la
  Sinergia de enjambre en sus bastones. Keystone **ETERNAL HOST**. Equipo: Herald / Legion
  Regalia / Ascendant; Commander's Sigil → Legion Standard + Herald's Horn → Warlord's Banner →
  Covenant of the Host (con el Eternal Crown); un 7.º bastón tras Plantera; el Fusion Whip dice
  "ASCEND". Se queda el nombre. Diseño completo: `docs/advanced-summoner-ascension.md`.
  **Ajustes de los pasos 5 y 6 (2026-12-06):** los bastones son 7 (el Phantom Reliquary tras
  Plantera) y golpean como la invocación vanilla de su etapa (0,85-1x por hueco, Sinergia +5 % hasta
  +30 %); tras la simulación (`tools/sim_advanced_ascension.ps1`), la barra tarda **20 s** con el
  ejército completo (10 s sobre el marcado), la Ascensión **multiplica** el daño de invocación (x1,2;
  x1,3 tras el Moon Lord), el eco lleva el **20 %** (40 % tras el Moon Lord) y el descanso es de
  **15 / 12 / 10 s** por escalón.
  *Por qué:* el dueño lo quiere como "la versión mejorada de la clase invocador, que en su árbol
  te dé más slots de invocación, y que su habilidad tenga que ver con que mejore sus
  invocaciones"; la Q de antes (Overclock) era, como las de las otras dos subclases del
  Invocador, solo "un rato de más daño" (D-016). Elegido en tres rondas de `/grill-me` ("si a
  todo" las tres veces).
- **D-053** · 2026-12-07 · El Beast Tamer **consigue todas sus invocaciones domándolas**, con la
  idea del dueño ("tipo ARK"): lo que domas es lo que obtienes (la criatura real, con el dibujo
  del juego). Antes del Muro se doman animales y enemigos (unas 15 especies; cualquier
  Invocador); en hardmode, criaturas mitológicas (4 de vanilla y 5 nuevas: Grifo, Mantícora,
  Fénix, Hidra, Dragón estelar; solo el Beast Tamer). Se doma debilitando (menos del 20 %) y con
  el látigo: queda **RENDIDA**, y su **comida** llena una barra; los golpes la bajan y empeoran la
  doma. Calidad (rareza del mod + doma limpia) y niveles, con techo por etapa. El **Establo**
  (pestaña del menú) y un silbato para llamarlas. **Tienen vida:** a 0 se **desmayan** y no se
  pueden llamar hasta curarlas, solo con los **látigos de domador** (una familia propia) o con su
  comida. La Ferocidad se llena con **la sangre** (la herida de bestia) y las presas; la Q es
  **PRIMAL FORM**: la líder se transforma (más grande, aura, más vida, daño y velocidad, un ataque
  propio); tras Plantera, dos; tras Moon Lord, toda la manada. Fase 2: tres **bestias
  imponentes** (Ashfang Wyvern, Rimeback Behemoth, Stormhorn Tyrant) que huyen a dormir y se
  doman dormidas. Todo con nombres y diseños propios. Diseño: `docs/beast-tamer-taming.md`.
  **Para rendirla hay que LLEVAR su comida** (sin nada que coma en la bolsa, el latigazo es un
  golpe normal y avisa de qué come): el latigazo es a propósito y nadie rinde murciélagos sin
  querer. **El sistema viejo se borró** (las 6 bestias, su base `BeastMinion`, sus dibujos y el
  registro viejo); los 6 bastones quedan como recuerdo porque una partida vieja los lleva.
  **El Establo** (paso 2) deja elegir el grupo y su líder, poner nombres y **soltar** una criatura
  (dos clics; el Establo tiene tope de 60). Los niveles solo crecen al lado de un Beast Tamer (desde D-100, de cualquier Invocador).
  **La vida** (paso 3, aprobado "si a todo") sale de la vida máxima del jugador por tamaño (40/70/120
  %, +3 % por nivel); los **látigos de domador** son tres: el Beast Whip (promover), el Beastcaller
  Whip (primero de hardmode) y la **Wildmend Lash** nueva (tras Plantera); curan al pasar por encima
  y solo son del Beast Tamer; **FEED** en el Establo gasta una comida, la deja entera y la levanta.
  La vida y el desmayo valen para cualquier Invocador.
  **La Ferocidad y PRIMAL FORM** (paso 4, 2026-12-08, aprobado "si a todo"; el dueño pidió además
  que la forma **cambie el aspecto**): las mordidas de un Beast Tamer abren la herida de bestia; la
  barra sube 4/s por enemigo que sangra por ti (hasta 3) y 10 por presa que muere sangrando, y se
  vacía sin sangre. La Q transforma a la líder (o la de más nivel fuera) 12/14/16 s: x1,5 tamaño,
  x1,6 daño, x1,4 velocidad, x1,5 aguante y el ataque de su familia (POUNCE, SWOOP, VOLLEY, FRENZY);
  brilla en el color de su especie. Se quitaron el Rugido Primal, el daño por tener Ferocidad y los
  +25 por especie nueva. Cifras en `PrimalFormRules`, provisionales.
  **Hardmode** (paso 5, 2026-12-08; el dueño: "haz todo el beast tamer ya luego lo pruebo" y la
  Wyvern de vanilla a la fase 2): solo el Beast Tamer doma el **Unicornio, el Pigron y el
  Basilisco** (vanilla; comen lo de su dieta: fruta, carne, carne, cuatro comidas) y las **cinco
  criaturas nuevas**, que aparecen para todos y sueltan un material (pluma, espina, ascua, dos
  escamas; servirán al equipo del paso 7): **Grifo** (cielo del Hallow, al empezar hardmode; cae en
  picado), **Mantícora** (desierto, tras un mecánico; carga como el Unicornio y dispara púas
  envenenadas), **Fénix** (Inframundo, tras un mecánico; llamas, y renace una vez con la mitad de
  la vida), **Hidra** (jungla, tras Plantera; mini-jefe de 7000 de vida, una a la vez, tres cabezas
  que escupen veneno; la doma más difícil: seis manjares) y **Dragón estelar** (el espacio, tras
  Moon Lord; una a la vez; aliento de estrellas). Cada una come solo **su manjar**, que se cocina
  en la olla con materiales de su etapa (cualquiera lo cocina; solo el Beast Tamer doma con él).
  Domadas: disparan mientras pelean (`TameSpecies.Shot`; el Fénix solo en la forma), en PRIMAL
  FORM **cambian de dibujo** (la hoja trae 4 cuadros más, encendidos) y atacan a su manera: el
  picado del Grifo acaba en **SKYFALL** (una onda), la Mantícora y la Hidra disparan un abanico
  (5 púas, 3 cabezas), el Fénix un anillo de 8 llamas y **renace una vez por llamada**, el Dragón
  estelar un cono de 7 estrellas. **Techo de nivel por etapa:** 10 antes del Muro, 15 al empezar
  hardmode, 20 tras los mecánicos, 25 tras Plantera, 30 tras Moon Lord. Daños y vidas,
  provisionales (pasos 8 y 9). Arte: `tools/gen_mythics.ps1`.
  **La rama Beast** (paso 6, 2026-12-08; el dueño: "Decide tú"): se escribe entera, como la de
  Fusion (D-052): **19 nodos** en una cadena (costes 1-7, niveles 3-15) y la keystone **WILD HUNT**.
  Cada nodo da un bono simple a **cualquier Invocador** y un giro al **Beast Tamer** en el domado
  (Gentle Hand: rendir al 30 %; Patient Hunter: 45 s rendida y come el doble de rápido), la vida
  (Thick Hide +15 %; Will to Live: una vez por llamada aguanta a 1 de vida), la curación (Mending
  Lash: los látigos de domador curan x1,5), la experiencia (Seasoned Pack x1,5), la Ferocidad (Scent
  of Blood, Lingering Rage, Feast of Prey, Deep Wounds) o PRIMAL FORM (Primal Might, Long Hunt,
  Ironhide Form, Swift Return, Alpha's Call: una criatura más se transforma). Sus **cuatro huecos
  de invocación** (nodos 3, 8, 13 y 18) son solo del Beast Tamer, como los de Fusion son del
  Advanced Summoner; los bonos simples suman lo mismo que los de Fusion. **WILD HUNT:** durante la
  forma las presas que mueren sangrando siguen llenando la Ferocidad y, si la barra está llena
  cuando acaba, la forma **empieza otra vez** sin descanso. Se retiran con reembolso los 8 nodos
  viejos y APEX ALPHA (+30 % de daño, -1 invocación: un trueque plano). Ninguna cura nueva: la
  regla 8 (solo látigos y comida) sigue. Cifras en `PrimalFormRules` y `TamingRules`.
  **El equipo** (paso 7, 2026-12-08; "Decide tú"): una **escalera de tres sets**, cada uno sobre una
  parte distinta del oficio y con su bono cortado si no eres Beast Tamer: **Wildstalker** (inicio de
  hardmode, la sangre: Ferocidad +25 % y +5 por presa que muere sangrando), **Alphahide** (rehecho,
  tras los mecánicos y de clorofita, la manada: +20 % de vida a las criaturas y +30 % de curación de
  los látigos de domador) y **Primeval** (tras Golem, la forma: +2 huecos, la forma +20 % y 2 s
  más). Y una **familia de accesorios que se funde** (D-032, `PackFamily`): Alpha's Fang (la
  Ferocidad) se funde en el Beastlord's Collar (la vida) y el Primal Totem (la forma); los dos, en el
  Wildheart Mantle (la Q descansa 2 s menos); el Manto y la Eternal Crown, en el **Covenant of the
  Wild** (la forma 2 s más). Los dos pactos comparten la Corona y no se ponen juntos. La Q nunca
  descansa menos de 5 s tras la forma, por mucho equipo que se lleve.
  **El balance** (paso 8, 2026-12-08): cada especie recién domada pega **por hueco entre 0,85 y 1
  vez** la invocación vanilla de su etapa, con las mismas parejas que las legiones del Advanced
  Summoner (Finch, Flinx, Vampire Frog, Spider, Pirate, Raven; tras Moon Lord, 1,2 x Raven,
  provisional); la calidad y el **nivel** suman **+15 % cada uno** como tope (el nivel lo reparte
  hasta el techo de su especie; antes, +3 % por nivel sin tope). Los látigos de combate del Beast
  Tamer van a 0,85-1x del látigo vanilla de su etapa y los de domador a 0,70-0,85x; el Savage y el
  Wildmend piden ectoplasma para ser de verdad de tras Plantera. `tests/BeastDpsSourceSmokeTest.ps1`.
  **La simulación** (paso 9, 2026-12-09, `tools/sim_beast_primal.ps1`): la Q vale contra un jefe
  +20/+16/+51/+49/+111 % (antes +9/+13/+67/+67/+291 %), a la par de las demás subclases. Para eso,
  **cuantas menos criaturas se transforman, más fuerte cada una** (la líder x2,5; dos, x1,8; toda la
  manada, x1,1); el abanico primal dispara tiros normales; la **WILD HUNT sigue una sola vez**; y una
  criatura no recibe otro golpe durante **1 s** tras uno (aguanta 12-22 s pegada al jefe de su etapa).
  **Terminado** (paso 10, 2026-12-09): la guía en español e inglés, y el Beast Tamer en
  `ReleaseState` (once subclases). Los látigos de combate (Bloodfang, Feral, Savage y Alpha's) abren
  la herida de bestia, 5 a 8 s; los de domador curan y no la abren.
  *Por qué:* el dueño: "que el beast tamer tenga que tamear sus invocaciones ... tipo ARK";
  "que las invocaciones también recibieran daño ... para que se sienta un castigo usarlas"; "una
  mecánica como de megaevolución ... que mejore su aspecto y estadísticas y tengan ataques
  diferentes"; "bestias que imponen respeto". Las bestias las inventa Claude ("tú invéntalas");
  el nombre PRIMAL FORM lo eligió él. Cuatro rondas de `/grill-me`. La regla de la comida y el
  borrado, aprobados por el dueño el 2026-12-07 ("si haz el 2 y el 3").
- **D-054** · 2026-12-09 · El Tech Summoner **se pone sus drones**: la Q es **ASSEMBLE**, que
  pega tus drones a tu cuerpo y te da **una armadura y un arma especial, distintas según el
  dron** (el traje es el del tipo que más tienes fuera). El arma la disparas tú con el clic;
  la armadura son **placas** que reciben los golpes antes que tú (más gruesas con más drones); si
  se rompen, los drones caen y tardan 5 s en reiniciarse. La Q otra vez suelta el traje. La barra
  es de **CHATARRA**: los golpes de tus drones arrancan piezas a los enemigos y las recoges
  pasando por encima (solo tuyas). Escalones: tras Plantera el segundo tipo se suma como torreta
  en el hombro; tras Moon Lord, todos los tipos. Los drones se siguen fabricando (D-014) y entra
  uno nuevo tras Plantera, el **Missile Drone**. Se van el Power Core y el Overdrive Protocol. Rama
  de 19 nodos con keystone, tres armaduras y una familia de accesorios, como las demás. Entra en
  la 0.10. Detalle: `docs/tech-summoner-assemble.md`.
  **La rama** (paso 5, 2026-12-10): 19 nodos con un bono simple para cualquier Invocador y un giro
  del traje para el Tech Summoner (cuatro huecos solo suyos) y la keystone **ENDLESS ASSEMBLY** (con
  la barra llena al acabarse el traje, se vuelve a poner una vez). **Nada de crítico de invocación**
  (los esbirros no hacen críticos): la afinidad Tech y los milestones dan penetración de armadura.
  **El equipo** (pasos 6 y 7): tres sets con el bono solo para el Tech Summoner (**Salvager** la
  chatarra, **Exoframe** rehecho el traje, **Dreadnought** el arsenal) y una familia que se funde
  (`TechFamily`): Capacitor Bank → Fusion Capacitor y Reactive Plating → Assembly Core → con la
  Eternal Crown, el **Covenant of the Machine**. **Los tres pactos de Invocador comparten la Corona y
  ninguno se pone con otro.**
  **El balance** (paso 8, 2026-12-10): cada dron pega **por hueco entre 0,85 y 1 vez** la invocación
  vanilla de su etapa (las mismas parejas que la legión y las criaturas; el Scout y el Repeater, de
  la Mazmorra como el Spirit Banner, porque sus piezas piden Damaged Circuit). Cada dron conserva su
  ritmo; solo se movió el daño. Los látigos tech, a 0,85-1x del látigo vanilla de su etapa. Los
  disparos de los drones son **disparos de esbirro** (`MinionShot`): la marca de un látigo vanilla
  les suma. `tests/TechDpsSourceSmokeTest.ps1`.
  **La simulación** (paso 9, 2026-12-10, `tools/sim_tech_assemble.ps1`): la Q vale contra un jefe
  +17/+25/+46/+53/+112 % (antes +41/+57/+70/+95/+174 %), a la par de las otras dos. Para eso, **el
  traje dura 10 s y la tecla descansa 15 s en todos los escalones**; lo que crece es la potencia del
  arma (**x1,1 la flota antes de Plantera, x1,3 desde Plantera**) y las torretas (0,4 de su tipo). La
  chatarra llega **por dron y segundo** (0,14 piezas), no por disparo: un dron lento junta lo mismo
  que uno rápido, y con el equipo de su etapa la barra tarda lo que el descanso. El set Dreadnought
  da +10 % al arma (era +15 %).
  **Terminado** (paso 10, 2026-12-10): la guía (`docs/tech-summoner-guide.md` y `docs/en/`), el
  Tech Summoner en `ReleaseState` (doce subclases) y READY en las dos descripciones. Sin jugar.
  *Por qué:* el dueño: "me gustaría que la Q hiciera que tus robots se peguen a tu cuerpo y te
  den una armadura y un arma especial, pero me gustaría que sea diferente para cada invocación";
  el resto de su propuesta, "si a todo" (tres rondas de `/grill-me`). La Q de antes era "un rato
  de más daño" (D-010, D-016) y se pisaba con la Ascensión (D-052).

## Progresión y balance

- **D-022** · 2026-07-15 · La vida extra de los jefes por rareza se QUEDA. *Por qué:* al dueño le
  gustan los jefes-élite de dificultad variable. No volver a proponer quitarla.
- **D-023** · 2026-07-15 · Mejorar el Alma = Ascensión (nivel permanente por jugador), no ítems
  de Alma mejorados. *Por qué:* casi todos juegan una sola clase.
- **D-024** · 2026-09-13 · El nivel de un enemigo normal parte del progreso del mundo.
  *Por qué:* en hardmode un zombi seguía en nivel 1-4 y la etiqueta de nivel no decía nada.
- **D-025** · 2026-09-24 · Un arma no pasa de 1,7 veces el DPS de la vanilla de su etapa.
  *Por qué:* el crecimiento RPG (niveles, árbol, subclase) va encima; el arma sola no lo carga.
- **D-087** · 2026-12-26 · **Los huecos de invocación tienen tope por etapa: 6 / 8 / 9 / 11 / 13 / 15** (antes del Muro, principio de
  hardmode, tras los mecánicos, tras Plantera, tras Golem, tras Moon Lord), sin pociones. Vanilla: 4 / 5 / 5 / 8 / 8 / 9. Son los que
  usan las simulaciones de las tres subclases; el juego dejaba llegar a 18. Los accesorios de familia que dan huecos y la Eternal Crown no
  se llevan con el Soul of the Pack, el Necromantic Scroll ni el Papyrus Scarab (sí con el Pygmy Necklace): `MinionSlotGlobalItem`. Una
  armadura nueva nunca da menos huecos que la anterior, y ascender nunca quita uno. El +1 al ascender y el +4 de la rama (D-052) no se tocan.
  Suma y vigila `MinionSlotsSourceSmokeTest`. *Por qué:* el dueño: "balancea los espacios de minions"; la Corona se sumaba con el Soul of
  the Pack del que está hecha (contra D-032).
- **D-026** · 2026-10-06 · Topes de nivel: cada jefe del Códice sube el tope (del 10 al 100), y
  el Despertar llega a nivel 20. *Por qué:* sugerencia de un jugador (goober); ver
  `change-log.md`.
- **D-058** · 2026-12-11 · A un jefe de Eternia **se le puede pegar en todo el cuerpo**, pero
  **solo hace daño al tocarlo en su torso**.
  - La zona de golpe cubre el cuerpo de la cabeza a los pies. No cubre lo fino ni lo suelto
    (cadenas, manos, hojas de las alas, el orbe). Medidas: Prototype 01, 120x300; Prototype 02,
    150x350.
  - El daño por contacto sigue en la caja de antes: 92x112 alrededor del núcleo.

  *Por qué:* con 92x112 alrededor del núcleo, los disparos atravesaban las piernas y la cabeza.
  El dueño: "sigue con la zona de golpe". El contacto se queda igual para no cambiar la pelea con
  la que se ajustó el daño. Consecuencia: ahora se le acierta más, así que sus peleas pueden
  durar menos (vigilarlo al probarlas).

## Equipo y arte

- **D-027** · 2026-07-16 · Armadura: antes de hardmode, una por clase base; en hardmode, una
  ESCALERA por subclase (2026-09-12). *Por qué:* "quiero que el crecimiento del jugador sea
  único".
- **D-028** · 2026-09-11 · Todo el arte va a escala 2x2 y sale de los scripts de `tools/`.
  *Por qué:* es la escala de vanilla; a 1x se ve fuera de lugar.
- **D-029** · 2026-09-10 · La forma de un ítem sale de su clase y su nombre; la paleta, de su
  material. *Por qué:* no mantener tablas a mano por cada ítem.
  **Para las armas la reemplaza D-060 (2026-12-11).** Sigue valiendo para el resto (accesorios,
  consumibles, materiales).
- **D-030** · 2026-09-09 · Un sprite se mide contra arte real y el fallo se nombra antes de
  retocar. *Por qué:* los retoques a ojo no arreglaban nada.
- **D-031** · 2026-09-17 · Dentro de una escalera de sets, cada set se distingue por su paleta.
  *Por qué:* "que no se parecieran".
- **D-032** · 2026-09-13 · Los accesorios combinados dan lo mismo que sus partes en un solo
  hueco y no se apilan con ellas. *Por qué:* ahorrar huecos sin regalar poder.
- **D-033** · 2026-09-11 · El set de desarrollador cae de las bolsas de jefe (1/20); no se
  fabrica. *Por qué:* igual que los de vanilla.
- **D-034** · 2026-09-11 · El ítem en la mano se dibuja en la espalda mientras no se usa.
  *Por qué:* el dueño lo quería dentro del mod y por defecto; el mod no tiene ModConfig, así
  que no hay interruptor.
- **D-050** · 2026-12-05 · El Eterno es un ser **sin forma** que genera misterio, con **su
  paleta de siempre** (los 14 colores de `tools/gen_eternal.ps1`, sin añadir ninguno): sin
  cuerpo bajo la capucha (ni hombros, brazos, manos, cintura, piernas ni pies), un vacío con dos
  luces por cara, humo en vez de piernas y flota. Lo único brillante es el alma de su farol.
  *Por qué:* el dueño rechazó el mismo día un rediseño humano (capucha dorada, capa, botas,
  guante): "el eternal tiene que ser un ser que no tiene forma y tiene que generar misterio con
  la misma paleta de colores".
- **D-055** · 2026-12-10 · Los Prototipos son **recipientes de fantasía, no robots**: una urna
  de bronce con una ventana enrejada donde arde el Alma, una máscara de porcelana con un halo
  detrás, una capa, y abajo una llama de alma en vez de piernas. Las hombreras (cristales) y las
  manos **flotan sueltas**, unidas solo por chispas de luz. El **02 es el 01 reconstruido**: el
  01 está roto (porcelana agrietada, pátina, cadena sobre la ventana, halo partido, un solo
  ojo, el brazo perdido, luz cian) y el 02 está sellado y reparado con oro en las mismas
  grietas (corona, tres ojos, halo entero con rayos, espada grande, mano con orbe de plasma,
  dos ojos centinela, luz violeta) y es más grande (1,15x frente a 1,35x). El cuerpo se dibuja
  con sus colores, sin tinte encima. *Por qué:* el dueño: "siento que el sprite fue hecho por un
  niño"; rechazó la versión de máquina antigua del mismo día: "quiero que se vea más fantasioso,
  así como se ven los del Calamity... que no parezca solo un robot, sino un recipiente".
  **Reemplazada (2026-12-11):** el 01 lo sustituye D-056 y el 02, D-057. Queda la idea de
  fondo: el 02 es el 01 reconstruido.
- **D-056** · 2026-12-11 · El Prototype 01 es **The Failed Vessel**: un recipiente artificial
  hecho para contener **el alma del Eterno**, que no la soportó (el cuerpo se fracturó, el
  núcleo quedó inestable y hubo que encadenarlo). **Su aspecto sigue la imagen de referencia del
  dueño:**
  - un prisionero alto y delgado de armadura negra con esquirlas de hueso;
  - un casco alto de hueso con la corona **rota desde dentro** y dos cuernos;
  - una cara negra con **un solo ojo, una estrella violeta**;
  - el **núcleo violeta** en lo alto del pecho;
  - tela violeta rota;
  - piernas largas con pies en punta;
  - grilletes en las muñecas, cada uno con **dos cadenas** (una arriba y otra abajo) hasta
    estrellas de contención;
  - cadena enrollada en la cadera y en las espinillas;
  - llamas violetas por todo el cuerpo.

  Paleta del dueño, 8 colores: 171321, 302442, 665477, A99AB8, 9B43EF, D77BFF, 4D174F y E8D9F4.
  La tela es violeta, como en la foto. **Nunca se quitan las cadenas, el cráneo roto ni el núcleo
  violeta.** El diseño completo está en `docs/prototype01-design.md`. *Por qué:* el documento de
  diseño del dueño ("No cambies el concepto principal ni elimines las cadenas, el cráneo roto o
  el núcleo violeta") y, ante una primera versión, "quiero que se parezca a la de la foto". La
  historia (el alma del Eterno) es suya.
  **Fase 3 (2026-12-11):** bajo el 35 % de vida, las cadenas **se rompen pero no desaparecen**.
  Cuelgan rotas de los grilletes y ya no tiene las estrellas de anclaje. El cráneo roto y el
  núcleo siguen igual.
- **D-057** · 2026-12-11 · *(Reemplazada por D-097 el 2026-12-27.)* El Prototype 02 es **The Vessel Repaired**: el mismo cuerpo del 01
  (D-056), **reconstruido y coronado**. Cambia así:
  - las grietas del 01 están **reparadas con oro**, en los mismos sitios;
  - una **corona de oro** donde se rompió la del 01, bajo un **halo entero** con rayos que giran;
  - el ojo es una estrella **dorada**;
  - el núcleo está **sellado** en una roseta de oro, con una cadena de oro colgada debajo;
  - los grilletes son **brazaletes de oro** y las cuatro cadenas que sujetaban al 01 son ahora
    **alas**: cuatro hojas por lado, de acero oscuro con lomo y punta de oro;
  - una **capa carmesí** con borde de oro y un tabardo con la estrella;
  - está erguido, con un **orbe de luz** en la mano alzada y una **espada grande** con la punta
    hacia abajo en la otra.

  Colores: marfil, oro, carmesí y acero oscuro. Su energía es **dorada**, nunca el violeta del
  01. Es más grande que el 01 (1,15x). El diseño completo está en `docs/prototype02-design.md`.
  *Por qué:* el dueño: "rediseña el 02 reparado y que se vea más majestuoso", tras aceptar que el
  02 fuera el Failed Vessel ya reconstruido y sellado.
  **Fase 3 (2026-12-11):** bajo el 35 % de vida, **el oro se agrieta**. Las reparaciones se abren
  en grietas de luz, el halo se rompe y la corona pierde una punta. Su energía sigue dorada.
- **D-059** · 2026-12-11 · Cada Prototipo suelta **lo mismo que un jefe de vanilla**, en el mismo
  orden:
  - **trofeo**, 1 de cada 10, en todos los modos;
  - fuera de Experto, el botín de siempre suelto y la **máscara**, 1 de cada 7;
  - en Experto y Maestro, una **bolsa del tesoro** por jugador. Trae el mismo botín (la bolsa se
    lo pide al jefe, así que nunca se separan), la máscara 1 de 7 y las monedas;
  - en Maestro, la **reliquia**: el jefe en oro, flotando sobre un pedestal.

  Consecuencias:
  - en Experto, cada jugador recibe su propio módulo de aprendizaje del 01 (va en su bolsa);
  - el set de desarrollador también puede salir de estas bolsas (1 de 20, como en cualquier
    bolsa de jefe).

  Lo que **no** entra hasta que lo decida el dueño:
  - el objeto exclusivo de Experto que trae cada bolsa de vanilla, porque es contenido nuevo;
  - la música propia, porque hace falta un archivo de audio. Sigue la de jefe de vanilla.

  Los dibujos son de `tools/gen_bossloot.ps1`, a las medidas de vanilla. *Por qué:* el dueño:
  "haz el punto 2".
- **D-060** · 2026-12-11 · **Cada arma tiene su propio diseño**, sacado de su nombre y de lo que
  hace su mecánica, y **se mueve**:
  - nada de "familias": ningún grupo de armas comparte forma ni motivo, ni siquiera uno de
    Eternia. Antes, cada familia era una sola plantilla recoloreada (D-029);
  - cada arma tiene una **animación** de unos 4 fotogramas, apilados en vertical en su PNG:
    brilla o late en la mano, en el inventario y en el suelo (una gota que cae, un brillo que
    sube, una runa que arde). La registra `Content/Systems/WeaponAnimationSystem.cs`, igual que
    el alma de ExampleMod (`Main.RegisterItemAnimation` e `ItemID.Sets.AnimatesAsSoul`);
  - el tamaño sigue cerca del de vanilla;
  - se dibujan a mano en su script, con `tools/weapon-kit.ps1`: una rejilla en diagonal (a lo
    largo y a lo ancho del arma), un contorno por fuera que toma el color del material que toca,
    sombras frías y luces cálidas;
  - se hace por familias: primero las espadas (`gen_swords.ps1`, 21); después armas de fuego y
    arcos, bastones y libros, látigos e invocaciones, guanteletes, Guardian y promoción. Los
    proyectiles y los impactos vienen después.

  `WeaponAnimationSourceSmokeTest` mantiene de acuerdo la tabla y los PNG. *Por qué:* el dueño:
  "quiero que sea muy visuales, que se sientan diferente al terraria normal y al calamity y que
  su diseño se sienta unico"; "Quiero q todas las armas se sientan diferentes y tengan una
  identidad propia y no se sienta como si fuera un grupo de armas". Aprobó la muestra de cuatro
  espadas: "si me gusta, sigue con todas las armas".
- **D-061** · 2026-12-12 · **Los textos para jugadores solo nombran las subclases terminadas**
  (las de `ReleaseState.FinishedSubclasses`, D-039). Las demás (hoy Berserker, Stunner, Yoyo
  Master, Necromancer, Arcane Bard y Virtuoso) son para versiones futuras: ni la descripción del
  mod, ni la del Workshop, ni `changelog.txt` las nombran ni las cuentan ("Twelve subclasses");
  IN PROGRESS solo dice que vienen más. **Y dentro del juego están cerradas:** nadie asciende a
  ellas, un alma guardada en una vuelve a elegir entre las terminadas, sus ramas del árbol de
  pasivas no se ven ni se compran, y los puntos que una partida vieja tenía en ellas se devuelven
  (`ClassPromotionRules.IsPromotionOpen` / `IsAffinityOpen`, que leen `ReleaseState`). Cuando
  una se termina, entra en la lista y se abre sola: ascenso, rama y textos.
  `ReleaseStateSourceSmokeTest` y `PromotionRulesSmokeTest` lo vigilan. *Por qué:* el dueño:
  "quiero que quites las subclases que no están en el juego… no quiero que las muestres porque
  esas subclases son pa futuro"; y después: "bloquéalas en el juego".
- **D-062** · 2026-12-12 · **La interfaz es un relicario de almas.** Toda ventana tiene un marco de
  piedra nocturna (violeta, con luz arriba a la izquierda y vetas) y una moldura dorada por dentro.
  Las ventanas grandes (Soul, Stats, Passives, Stable) llevan arriba **el cristal de alma del
  icono del mod** (los cuatro colores de clase y el centro blanco) engastado en oro, que sobresale
  7 píxeles como mucho (las pestañas del menú quedan 8 más arriba; desde D-072 las páginas del
  menú no lo llevan: sus pestañas se apoyan ahí), y un cristal chico en cada
  esquina; los paneles compactos (tooltips, medidor del jefe, tiras del HUD) llevan un marco más
  delgado y sin cristales. También: una regla dorada bajo el título, con una piedra del color del panel; el título
  en crema; barras y etiquetas con borde dorado; botones que se iluminan en oro bajo el ratón;
  pestañas de piedra, con la abierta en oro. Todo sale de los ayudantes de `EterniaUI` (D-035),
  así que se cambió en un solo sitio. Los colores con significado (rareza, almas, ramas) no se
  tocan. `UIPixelArtChromeSourceSmokeTest` lo vigila. *Por qué:* el dueño: "que se vea que la UI
  es del mod, que se vea característica"; de tres bocetos eligió este: "usa la B".
- **D-063** · 2026-12-13 · **Cada accesorio y cada set de armadura tiene su propio diseño; los
  accesorios se mueven.** Antes, `gen_items.ps1` dibujaba los accesorios por una palabra del nombre
  (todo "Charm", "Sigil" o "Seal" era el mismo colgante; todo "Plating" o "Ward", la misma placa),
  recoloreados. Ahora `tools/gen_accessories.ps1` dibuja cada uno a partir de su nombre y de lo que
  hace (el Crimson Chalice es un cáliz donde cae una gota; el Endless Rhythm, un metrónomo que
  oscila), al tamaño de vanilla (Shark Tooth Necklace, 14x15 de arte), con 4 fotogramas
  registrados en `WeaponAnimationSystem` como las armas (D-060). Un combinado muestra sus partes
  (el Crimson Reliquary lleva el Hemophage Sigil sobre el pie del Chalice). Se hace por familias
  (Guerrero, Tirador, Mago, Invocador), un commit cada una. Las piezas de las seis subclases
  cerradas (D-061; hoy BonePhylactery, LichsSigil, SoulConduit y la armadura LichRegalia) y los
  cuatro objetos de promoción cerrados se quedan como están hasta que se abran. Las armaduras
  siguen después: casco, peto y grebas propios por set, un commit por clase, empezando por los
  gemelos (Aegis Bulwark y Animite) y los cascos sin cara. `WeaponAnimationSourceSmokeTest` vigila
  también la carpeta de accesorios. *Por qué:* el dueño: "tambien mejora los sprites de armaduras
  y de los accesorios"; eligió "diseño propio por set", seguir "así" con los 73 accesorios tras
  ver la muestra de cuatro, y saltarse las subclases cerradas.
- **D-064** · 2026-12-13 · **El logo del mod es la E de Eternia, de hierro agrietado.** Una E gruesa
  de hierro negro (remates en punta, el brazo del medio acaba en filo), con el Alma ardiendo por
  sus grietas, un aura violeta alrededor y humo de alma arriba; el cristal de alma de cuatro
  colores (el mismo del relicario de la interfaz, D-062) va engastado donde el brazo del medio sale
  del lomo. Lo dibuja `tools/gen_icon.ps1` (80x80 y 30x30). **Reemplazada por D-105 (2026-12-30).** Reemplaza al
  cristal plano de cuatro colores (2026-09-17). *Por qué:* el dueño: "haz que el logo se vea
  interesante al verlo y lleve una E de eternia"; de tres bocetos (E de oro, E de las cuatro
  clases, E de hierro) eligió la de hierro agrietado.
- **D-065** · 2026-12-13 · **Cada arma dispara su propio proyectil.** Una clase propia por arma, en
  la carpeta de su familia, con su propio dibujo animado (4 fotogramas), sus motas en vuelo, su
  estela, su halo y su impacto; dos armas nunca comparten proyectil. Es el estilo de Calamity, pero
  en la rejilla de 2x2: una estela es una cinta de píxeles de arte, no una mancha suave (el kit es
  `Content/Projectiles/ShotFx.cs`, más `FlareParticle` y `ArcParticle`).
  - **La fuerza no cambia:** el proyectil propio hereda la mecánica del que disparaba el arma
    (vuelo, perforación, firma, salto, explosión) y solo cambia el aspecto. Si algún día uno gana
    algo nuevo (rebota, se divide), se paga con los números y el arma sigue en su margen.
  - **Armas de fuego y arcos: unas convierten la munición y otras conservan su efecto** (el dueño:
    "deja algunas q se conviertan y otras q conserven su efecto"). La regla:
    - **Convierte** el arma cuya firma ES su bala (fuego, hielo, veneno, trueno, el colapso, un
      fantasma, un vórtice) y los prototipos tecnológicos: toda munición se vuelve su proyectil y
      solo suma su daño, su empuje y su velocidad (como en Calamity).
    - **Conserva** el arma cuya firma es cómo dispara (su ritmo, sus perdigones, su mira, los
      puntos débiles): la bala de la munición vuela como en vanilla (la Chlorophyte persigue, la
      Explosive explota) pero vestida con el aspecto del arma y un acento del color de la munición
      (`GunRoundLook`, sincronizado para que todos lo vean).
    - Las pruebas de DPS cuentan la munición normal, que suma lo mismo en los dos casos.
  - Se hace por familias, de lo más aburrido a lo menos, un commit cada una: primero el arsenal de
    energía (21 armas, la Energy Sidearm y la estrella del Celestial Beam: `gen_energy_shots.ps1`,
    `EnergyShotsSourceSmokeTest`); después las armas de fuego (25: 17 convierten, 8 conservan;
    `gen_gun_rounds.ps1`, `GunRoundsSourceSmokeTest`), los arcos (20: 10 convierten, 10 conservan; siguen
    siendo flechas para las mecánicas del Archer, y el Disparo Perfecto se dibuja más grande;
    `gen_bow_arrows.ps1`, `BowArrowsSourceSmokeTest`; la Resonant Crossbow del Virtuoso espera a su
    subclase, D-061), la magia (`MagicLooksSourceSmokeTest`), y al final látigos, puños, tajos e
    invocaciones (`WhipPunchLooksSourceSmokeTest`).
  - **La magia, con un matiz:** el Nullsteel Scepter compartía el rayo del Revenite y ahora tiene el
    suyo (`NullsteelSurge`). Los tres arsenales (Infinity, Cursed, Elementalist) **siguen con un
    proyectil por arsenal**: allí la firma de cada arma, lo que deja atrás (charcos, llamas,
    esquirlas, brasas) y su economía (maná, Energía Maldita) viven juntos, y partirlos en 35 clases
    arriesgaba esa economía sin que el jugador viera nada distinto. Cada arma ya tenía su firma y su
    dibujo; ahora cada firma tiene además sus motas, su estela y su muerte propias (`ManaBoltLook`,
    `CurseBoltLook`, `ElementalBoltLook`), así que en pantalla ninguna se parece a otra.
  - **La última familia:** cinco látigos usaban el de otro (Revenite y Nullsteel Lash el de
    entrenamiento; Beastcaller Whip, Fusion Lash y Circuit Lash el de su promoción) y ahora tienen
    el suyo, dibujado en `gen_whips.ps1`, con **exactamente los mismos números** (segmentos, alcance,
    marca de daño, subclase). Los 19 látigos dejan su propia estela en la punta y chasquean a su
    manera donde vanilla suena el chasquido (`TipTrail`/`Crack` en la base). El Soulforged
    Greatsaber lanza su propio arco dorado (`SoulGreatSlash`, hereda el golpe del arco del Sabre, que
    pasa a violeta). Los 13 puños ya tenían su mano; ahora cada uno deja su estela y golpea a su manera
    (`PunchLook`), en vez del mismo polvo de antorcha. Las espadas del Espadachín ya eran únicas (19
    estilos con su dibujo, su vuelo y su polvo) y las invocaciones ya tenían cada una el suyo: no se
    tocaron.
  - **Todo entra en la 0.11:** no se sube hasta que estén.

  *Por qué:* el dueño: "estaba viendo q los proyectiles estan muy aburridos puedes mejorarlos en
  todos los ambitos que cada arma se sienta diferente y que no tengan el mismo proyectil"; "quiero
  q cada proyectil se sienta unico como en calamity, que se sienta fantaseoso y asi"; eligió "misma
  fuerza", "esperar y meterlo en la 0.11" y "lo más aburrido primero".
- **D-067** · 2026-12-16 · **Cada armadura es su propio dibujo, hecho con Codixel desde `tools/`.**
  Se acaban los moldes (un casco, una pechera y unas grebas de familia recoloreados): cada set
  tiene su silueta, su motivo y su acento (lo que brilla), al estilo de Calamity, con lenguaje de
  anime y manhwa (visera que brilla, hombreras, tabardos, líneas de luz). Va dentro del cuerpo de
  vanilla (comparado con el cobre), a 2x2 y con la luz arriba a la izquierda.
  - **Cómo:** `node tools/gen_armor_sets.js` (necesita Node.js). Codixel está copiado en
    `tools/codixel/` (MIT, con su licencia) para que salga igual en cualquier PC. `tools/armor-kit.js`
    pone las poses del juego (las 20 de piernas, las 28 de brazos, el torso), las hojas y los
    iconos; cada set se dibuja en `tools/armor-sets/<set>.js`. El icono de las grebas es un par de
    grebas de pie, no una tira. `--preview` dibuja una hoja de poses y un GIF caminando.
  - **Un set vive en un solo script:** el que pasa al nuevo sale de la tabla de `gen_armor.ps1`
    (lo vigila `ArmorEquipTextureSourceSmokeTest`). Se hace set por set y cada uno se enseña al
    dueño antes de entrar al juego. Los primeros, el Soulstone y el Animite (2026-12-16); los 46
    restantes, el mismo día y de una vez, porque el dueño lo pidió así ("hazlo con todas las
    armaduras no me preguntes, ya cuando la subas todas me muestras"). La tabla de `gen_armor.ps1`
    quedó vacía; el script se queda como registro de las familias viejas. La idea de cada set está
    en la cabecera de su `tools/armor-sets/<set>.js`. Falta: los accesorios de Mago, Ranger e
    Invocador. Amplía el punto de las armaduras de D-063.

  *Por qué:* el dueño: "quiero que se sientan que los sprites son de fantasia porque el mod es rpg
  asi como las armaduras que se sientan unicas y no solo un molde que cambia pocas cosas",
  "tambien inspirate con cosas de anime y manwhas"; eligió Codixel "dentro de tools/".
- **D-068** · 2026-12-16 · **Las armaduras brillan y cada set completo tiene su toque visual.**
  - **El brillo:** lo que el dibujo de un set llama luz (visores, ojos, grietas, runas, cristales;
    nunca el oro ni el metal pulido) se marca en su `.js` (`glow: "RQ"`) y sale sola en hojas
    `_Glow`; `EterniaArmor` las dibuja encima a plena luz, así que siguen viéndose en una cueva.
    35 sets brillan; 13 no tienen nada de luz en su dibujo (Duelist, Marshal, Steelbound...).
  - **El set completo:** cada set tiene un efecto propio y pequeño (motas, brasas, gotas, humo,
    destellos, hojas, esporas, chispas, un arco eléctrico, nieve, burbujas, un halo, rayos...) en
    sus colores, y algo de luz si brilla. Una sola tabla: `Content/Systems/ArmorSetLooks.cs`.
    Sigue el ASPECTO, como vanilla: cuenta lo que se ve, ranuras de vanidad incluidas.
  - **La cima de cada escalera** (14 sets) lanza además un anillo de aura cada 2,5 s, en vez de la
    estela o el contorno de vanilla que se había propuesto: esos ya son la señal de poder de las
    subclases (Puertas, Burst, Overload, Bastión) y con la mejor armadura dejarían de notarse. Si
    el dueño prefiere la estela, se cambia en la tabla. Lo vigila `ArmorSetLooksSourceSmokeTest`.

  *Por qué:* el dueño preguntó "las armaduras tiene efectos visuales cuando tiene el set
  completo?" (no tenían ninguno) y dijo "si ... haz los efectos" a: partes que brillan, un toque
  por set y algo más para los sets de final. Un power-up se nota en los números, el cuerpo y el
  golpe (`PROYECTO.md`); las armaduras solo cumplían lo de los números.
- **D-069** · 2026-12-16 · **Las armas se mejoran en todo, con un ataque propio cada una.** Cada
  arma, al terminar, cumple la barra de calidad de `docs/estudio-armas.md`:
  - un dibujo nuevo con Codixel desde `tools/` (como las armaduras, D-067), con más detalle y
    hasta 1,3 veces el tamaño de su par de vanilla, y su hoja de brillo;
  - su propio movimiento en la mano (tajos con ritmo y combo, retroceso, cuerda que se tensa,
    báculo que se alza), en vez del de vanilla;
  - un **ataque propio**: clic derecho, carga o remate, con su forma (no solo otra cifra). Se paga
    con los números: el arma sigue bajo 1,7x vanilla (D-025) y su prueba de DPS lo cuenta;
  - su sonido (tono y capas de los de vanilla; archivos propios solo si el dueño lo decide);
  - su golpe por niveles (normal, crítico, remate), con destello y temblor solo en lo grande.

  Se empieza por **una muestra de cuatro** (una arma por clase), terminada del todo; si al dueño le
  gusta en el juego, sigue el resto por familias sin preguntar, un commit cada una. Reemplaza el
  "solo cambia el aspecto" de D-065 para las armas que se rehagan. *Por qué:* el dueño: "mejora las
  armas, ponte a estudiar las armas del calamity y sus proyectiles y tambien date una idea con
  armas de anime y quiero q las mejores en todos los aspectos"; eligió "todo + ataque propio",
  "redibujar con Codixel" y "muestra de 4".
- **D-070** · 2026-12-18 · **El Prototype 01 son cuatro jefes en uno: toma la forma de la clase de
  quien lo invoca.** El Alma de quien usa el Corrupted Soul Core decide la forma (Guerrero, Mago,
  Tirador o Invocador), que queda fija toda la pelea; en multijugador manda quien lo invocó. Sin
  Alma (o con el Alma vacía) sale el 01 de siempre, el prisionero encadenado (D-056).
  - Historia: **te copia**. El núcleo se alimenta del Alma que lo despierta y pelea como ella, un
    espejo oscuro.
  - **Igual en las cuatro:** la vida, la defensa y la dificultad, las fases (70 % y 35 %), el núcleo
    como punto débil (con la ventana del Pistolero), el cráneo roto con su ojo de estrella, las
    cadenas (D-056), la muerte y el botín.
  - **Distinto en cada una:** el cuerpo y su fase 3, sus ataques, su patrón y su manera de moverse.
  - **Botín:** el de siempre más un objeto de la clase de esa forma, que cae a cada jugador en
    todos los modos (fuera de la bolsa, que no sabe la forma). El del Guerrero, elegido por el
    dueño el 2026-12-18: el **Chainbound Pauldron**, una hombrera para cualquier Guerrero. El del
    Mago, elegido el mismo día ("el crown shard"): el **Crown Shard**, una esquirla de su corona
    para cualquier Mago. El del Tirador ("si el chainstring"): el **Chainstring**, un tramo de la
    cuerda de luz de su arco para cualquier Tirador. El del Invocador ("el garfio del látigo",
    2026-12-19): el **Whipclaw**, el garfio de hueso de su látigo para cualquier Invocador; su
    respuesta dura los 3 segundos enteros (no se gasta en el primer golpe, porque las invocaciones
    pegan muchas veces y poco).
  - Las **criaturas del Invocador** (sabuesos, alas, tótems; 2026-12-19) son disparos del jefe:
    se esquivan, no se matan. Un enemigo matable daría EXP y botín como cualquier otro (el mod da
    EXP por cada NPC que muere) y se podría usar para subir de nivel. Si el dueño las quiere
    matables, es otro paso, con su propia regla de EXP.
  - Se hace una forma a la vez, empezando por el **Guerrero**, y se le enseña al dueño antes de
    seguir. El diseño vive en `docs/prototype01-forms.md`.
  - El **Prototype 02** (después): tendrá las cuatro clases a la vez, con un par de brazos por
    clase (`docs/prototype02-design.md`). Hasta entonces no se toca.

  *Por qué:* el dueño: "que dependa de la persona que lo activa cambien su forma de patron y sus
  ataques tambien y que tambien cambie visualmente como sus animaciones que se sienta que son 4
  bosses en 1"; aceptó las siete propuestas con "sí a todo, empieza con el guerrero".
- **D-071** · 2026-12-19 · **Cada forma del Prototype 01 tiene su propia entrada.** Al usar el
  Corrupted Soul Core con un Alma de clase: (1) el **ritual**, igual para las cuatro, en el color
  de tu Alma: el núcleo sube de tu mano, tu Alma entra en él, brilla y sale disparado al cielo; (2)
  la **llegada** de la forma: el Guerrero oscurece el mundo y deja caer del cielo SU espada (la de la
  mano, al doble) delante de ti, cae sobre ella, la arranca del suelo y la alza (el dueño, tras
  verla el 2026-12-19: "la misma que tiene la mano... que infunda temor... mas exagerada"); el Mago se forma dentro de un círculo de runas con las páginas de su tomo; el Tirador clava
  una flecha de luz a tus pies (aviso, sin daño) y llega de un salto desde lo alto; el Invocador
  saca a sus sabuesos de círculos en el suelo, aúllan y se deshacen, y él sube del círculo grande
  con un chasquido; (3) su **nombre en grande** en el centro de la pantalla, con una línea del color
  de tu Alma (2,5 s). Dura unos **4 segundos**; te puedes mover, y el jefe ni pega ni recibe daño.
  Sin Alma de clase, la entrada de siempre.
  *Por qué:* el dueño: "cuando ocupes el invocador del prototipo 1 tenga una animacion especial
  dependiendo la soul que tengas para que se sienta unico"; eligió "las dos partes", el nombre
  "en grande" y "unos 4 s, te mueves".
- **D-072** · 2026-12-20 · **Las páginas del menú (P) miden lo mismo y llevan iconos.** Todas son
  de 960 x 628 (`EterniaUI.HubPageWidth` y `HubPageHeight`; antes 760, 560, 1120, 896 y 840) y
  las pestañas se apoyan en el marco, cada una con el icono de su página; la abierta, más alta. Un
  globito en STATS y PASSIVES cuenta los puntos sin gastar. Las páginas del menú no llevan el
  cristal de arriba (D-062): ahí van las pestañas, y la de SOUL lleva el cristal. Los iconos salen
  de una hoja, `Content/UI/EterniaIcons.png`, que dibuja `tools/gen_ui_icons.js` (celdas de 12x12
  píxeles de arte, a 2x), en el mismo orden que `EterniaIcons.Icon` (lo vigila
  `UIIconSheetSourceSmokeTest`). Lo que se espera dentro de una página: una fila en cero se apaga,
  una rama cerrada lo dice ("sealed"), y lo que la página quiere que hagas (gastar puntos) es un
  botón dorado (`EterniaUI.DrawGoldButton`), no texto gris. Cada página empieza con el mismo título
  (`EterniaUI.DrawPageTitle`: su icono, su nombre, una línea de dónde estás). La pestaña Soul fue la
  primera rehecha; Stats, Passives, Codex y Establo, el mismo día (iconos por estadística, por rama
  y por filtro).
  *Por qué:* el dueño, con captura de Soul: "quiero que nos enfoquemos en todas estas interfaces si
  puedes mejorarlas dimelas te puedes apoyar con pixel art tambien para la ui"; vio el boceto y
  dijo "si hazlo".
- **D-073** · 2026-12-23 · **El árbol de pasivas es una espiral de engastes sobre un cielo.** La
  forma de un nodo dice su fuerza (círculo: coste 1-2 y los de camino; octágono: 3-5; octágono de oro:
  6-7; rombo: keystone), su icono dice lo que da (`PassiveTreeArt.IconOf`: primero lo propio de la
  subclase, luego la estadística) y su luz dice de quién es (tuyo, a tu alcance en oro, sin puntos en
  ámbar, cerrado). Los caminos igual: encendido con una chispa, rayas de oro, puntos. El zoom va por
  pasos y el más lejano enseña el árbol entero del Alma. Nada se dibuja fuera del marco
  (`EterniaUI.DrawClipped`). Un nodo se compra al soltar el clic sin haber arrastrado. Dónde va cada
  nodo lo calcula `PassiveTreeLayout` (sin Terraria), y una prueba lo ejecuta con los nodos reales:
  un nodo nuevo o un nombre más largo que se encime o no quepa hace fallar la prueba. Solo cambió el
  dibujo: nodos, costes y efectos son los de antes.
  *Por qué:* el dueño: "podemos mejorar el arbol de habilidades ? lo seinto muy basico y hay varios
  iconos q salen del margen"; vio el boceto y dijo "si hazlo asi".
- **D-074** · 2026-12-23 · **El Códice es un camino con todos los jefes a la vista y, al lado, el jefe
  vivo en su sitio.** Responde a lo que un jugador busca: cuál es el siguiente, cómo se invoca y cuánto
  sube el tope. Se abre en el siguiente jefe de TU mundo (Devorador o Cerebro, el que tenga). Un jefe
  sin vencer es una sombra. Los paisajes, los jefes y los retratos son los del propio Terraria, tomados
  del juego abierto: nunca se copian al mod. Los topes salen de `LevelCapRules` y las invocaciones, del
  código de la 1.4.4.9. El botín es solo el que puede caer en ese mundo, con la bolsa abierta. Un jefe
  nuevo en el Códice necesita su invocación (`BossGuide`), su escena (`BossScene`) y su tope: una
  prueba lo exige. Ya no hay lista ni filtros (All / Pre-HM / Hardmode / Defeated). El Devorador y el
  Cerebro cuentan como UN jefe (el dueño: "cuentalos como uno"): son 19, no 20.
  *Por qué:* el dueño: "se ve espectacular la vdd, ahora puedes mejorar el codex". La página era una
  lista larga con la carita del mapa ampliada, y no decía cómo invocar a nadie ni cuánto vale.
- **D-075** · 2026-12-23 · **Soul y Stats van sobre el mismo cielo que el árbol y el Códice.** Soul: tu
  personaje vivo en el centro (con su armadura, sus tintes y el arma a la espalda), sus afinidades
  alrededor con el camino encendido según cuánta tienes, y abajo el camino a la subclase o a su forma
  final. Stats: una estrella de cinco puntas cuya figura es tu reparto de puntos, medida contra tu
  estadística más alta (los puntos no tienen tope); las piedras de la estrella gastan igual que la tecla
  "+" de su tarjeta, menos en una estadística que no sirve a tu clase, porque los puntos son para
  siempre. Las barras de las dos páginas son los caminos del árbol (`PassiveTreeArt.DrawVein`). Ningún
  número cambia.
  *Por qué:* el dueño: "ahora con esas mejoras tambien mejora el indice de soul y stats para que se vean
  igual que lo que mejoraste de passive y codex".
- **D-076** · 2026-12-23 · **Un arreglo urgente sale como versión pequeña (0.11.1), hecha desde la versión
  publicada y no desde el código en curso.** Lleva solo el arreglo; se arma en una carpeta aparte y el
  código en curso sube al mismo número. *Por qué:* los jugadores reciben el arreglo sin lo que aún no se
  ha probado (el dueño: "si a todo").
- **D-077** · 2026-12-23 · **Cada arma pelea a su manera: un gesto, una decisión y una imagen que ninguna
  otra tiene.** Ya no basta con un dibujo y un efecto al acertar. La forma sale de su propio sprite, el
  daño sigue dentro de los topes (D-025) y un ataque nuevo se paga con tiempo. Se hace por muestra y
  familias; la muestra son siete (`docs/identidad-armas.md`). Las espadas con movimientos propios son
  `IHeldMoves` + `HeldMove` y dejan el combo común. Cambia dos reglas viejas: la bala del Vortex Ripper
  puede detenerse (D-065 decía que una bala es solo dibujo), y lo que cambia de forma al moverse se
  dibuja por celdas (`ArtCells`), sin sprite. *Por qué:* el dueño: "quiero que cada arma no se sienta
  otra arma de la subclase si no que se sienta una identidad por arma"; sí a la muestra: "si, guarda el
  commit y empieza con las 7". 2026-12-24: "sigue con las demas armas"; las 21 espadas ya no comparten
  combo. La prueba de DPS cuenta la mejor forma de usar cada una (repetir el clic, cargar, gastar), y lo
  que se carga o se siembra debe rendir más que solo pulsar (D-018).
- **D-078** · 2026-12-24 · **El dibujo de un arma cuenta cómo pelea.** Al darle su identidad (D-077), cada
  familia se redibuja también: silueta propia (nada de un molde común), piezas con volumen y luz desde el
  lomo, y a la vista lo que hace (la bisagra de la que se pliega, el corazón de la que late). Si el arma
  guarda algo (carga, sangre, celdas), sus 4 fotogramas son esos pasos y el código elige cuál se ve;
  nada se pinta encima del sprite. Si la hoja se separa, la empuñadura es su propia imagen
  (`<Arma>_Hilt.png`). Se dibujan con `tools/weapon-forge.js`; el tamaño no cambia. *Por qué:* el dueño:
  "osea si esta bien pero te falta mejorar los sprites tmb".
- **D-079** · 2026-12-25 · **El Prototype-01 es un cuerpo que se mueve y una pelea que se aprende.** (1) Su
  cuerpo son piezas con articulaciones (`PrototypeRig`): se inclina, coge impulso, se arrodilla y corre la
  tela; ya no es un dibujo quieto que se desliza. (2) Cada forma tiene su silueta y su color de tela (rojo,
  azul, verde, morado de animal, y el encadenado) y su cabeza en el mapa; el cráneo roto, las cadenas y el
  núcleo violeta siguen en todas (D-056). (3) Los ataques ya no salen al azar: cada fase es una **partitura**
  de series fijas, y cada serie acaba en un **descanso** con el núcleo al aire y defensa 0. (4) Cada fase
  estrena ataques; la 3 no es "lo mismo más rápido". Cambia la regla de D-070 de elegir ataque al azar sin
  repetir. *Por qué:* el dueño: "primero que todo mejora el boss prototipo 1, en cuestion de patron de
  ataques y diseño y todo".
- **D-080** · 2026-12-25 · **Una armadura es una silueta, también por la espalda.** Las 48 se dibujan otra vez, cada
  una con (1) un casco que se reconoce solo por su contorno (lobo, seta, torre, halcón, almenas), (2) algo propio a la
  espalda que se mueve al andar (carcaj, tanques, estandarte, libro, alas, cañones) en su hoja `_Back`, y (3) tres
  materiales con su propia luz, para que no quede en un color. Todas salen de `tools/armor-forge.js` (piezas con volumen,
  como las armas) y siguen a un archivo por set (D-067) con sus luces (D-068). El tope de tamaño lo pone la hoja del
  jugador (20x28). *Por qué:* el dueño: "quuiero que mejores los sprites de las armaduras"; las de antes compartían
  bulto y se distinguían sobre todo por el color.
- **D-081** · 2026-12-25 · **Una rareza se reconoce por su forma, no solo por su color.** Cada una tiene un motivo
  propio (destello, luces, estrellas, fuego, círculo y cristales, piedra con runas, ojos en la oscuridad) que se repite en
  el aura del enemigo, en su placa, en las letras de su nombre, en el arma tirada en el suelo y en la pantalla que anuncia
  a un jefe raro (seis escenas distintas). El aura sale del contorno del sprite, siempre de un píxel de arte, no de copias
  teñidas. La pantalla deja ver la pelea: la oscuridad se va con el nombre. Si llegan varios jefes, manda el más raro. Los
  colores no cambian. *Por qué:* el dueño: "quiero que mejores la animacion de rarezas y la animacion de pantalla cuando
  sale un boss de cierta rareza"; antes eran el mismo anillo y el mismo cartel en siete colores.
- **D-082** · 2026-12-25 · **Un mineral se reconoce por cómo crece, y una veta tiene contorno.** Cada uno tiene su formación
  (cantos con oro, cubos de latón, anillos verdes con costura roja, cintas carmesí, cristales, placas agrietadas) en el bloque,
  en la mena, y el lingote conserva una seña suya. El bloque muerde el borde y se mezcla con la tierra según sus vecinos, con
  la tabla sacada del propio juego (`tools/ore-frames.js`); **reemplaza** la regla de `ore-design.md` de "cada fotograma es
  un bloque entero". El polvo y el color del mapa son los del metal. La paleta sigue siendo la de la armadura del mismo nombre.
  *Por qué:* el dueño: "tambien sprites ed los minerales"; antes las vetas parecían baldosas y las seis menas eran el mismo
  dibujo en seis colores.
- **D-083** · 2026-12-26 · **Un arma nueva se hace con la que ya llevas.** Cada familia son unas pocas líneas: la anterior se gasta
  y ocupa el lugar de la madera o de un tercio de los lingotes. La anterior siempre se puede volver a hacer (nunca un premio de
  promoción ni un recuerdo), es de una etapa igual o más temprana y nada da la vuelta. En las armaduras, cada pieza sale de la misma
  pieza del conjunto anterior. La última arma de una familia junta sus dos líneas; por eso Eternal Fury y Eternal Aegis piden ahora la
  de Luminita (eran más fuertes que ella y se podían hacer antes). El Battle Tonic son los cuatro brebajes de clase. La tabla:
  `recetas-linajes.md` (se genera). *Por qué:* el dueño: "mete crafteos, que no todo sea puro item nuevo si no que dependan de otro".
- **D-084** · 2026-12-26 · **Un arma que no puedes usar lo dice.** Un látigo de otra subclase ya no se agita para desaparecer en el
  aire: no se usa, su descripción dice de quién es y sale "Needs the ..." sobre el personaje. También las armas de promoción. *Por
  qué:* el dueño: "los latigos deplano no funcionan bien"; llevaba el Omega Lash (Tech Summoner) sin subclase. De quién es cada
  látigo no cambia.

## Técnica

- **D-035** · 2026-07-03 · Toda la interfaz usa `EterniaUI`. *Por qué:* un solo estilo y paneles
  que no se tapan entre sí.
- **D-036** · 2026-07-06 · El archivo de textos vivo es `en-US.hjson` de la raíz, bloque
  `ETERNIA` (desde la 0.5). *Por qué:* es el que tModLoader lee; las claves distinguen mayúsculas.
- **D-037** · 2026-09-13 · Red: el estado de un NPC lo escribe el servidor; lo que necesita viaja
  en un `ModPacket`. *Por qué:* antes el sangrado no hacía daño en multijugador.
- **D-038** · 2026-09-18 · Red: el dueño de un jugador decide; su copia remota solo muestra.
  *Por qué:* evitar golpes y efectos dobles.
- **D-039** · 2026-09-16 · `ReleaseState.FinishedSubclasses` es la única lista de subclases
  terminadas, y el juego avisa en las demás. *Por qué:* un solo sitio que leen el juego y los
  textos.
- **D-040** · 2026-09-17 · Un número que lee el jugador vive en un solo sitio (`StatCatalog`) y
  dice de dónde sale. *Por qué:* que el panel y los tooltips nunca se contradigan.
- **D-041** · 2026-09-24 · Partículas y colores de daño propios, sin depender de otros mods.
  *Por qué:* no obligar al jugador a instalar nada más.
- **D-042** · 2026-09-24 · Un castigo periódico al propio jugador es un drenaje de vida, no un
  golpe. *Por qué:* cada "golpe" daba invencibilidad y volvía casi intocable al jugador.
- **D-043** · 2026-09-25 · Un efecto sobre un NPC es un buff de NPC; lo que un arma promete, lo
  hace. *Por qué:* que el efecto se vea y que el tooltip no mienta.

## Publicación y comunidad

- **D-044** · 2026-09-17 · Una versión se cierra con el `.tmod` subido, no con el commit.
  *Por qué:* el CHANGELOG debe describir lo que de verdad tienen los jugadores.
- **D-045** · 2026-09-23 · En el Discord todo es simulación hasta que el dueño dice que sí.
  *Por qué:* lo publicado no se puede retirar del todo.
- **D-046** · 2026-10-06 · Nada de enlaces a GitHub para los jugadores; la puerta es el Discord.
  *Por qué:* pedido del dueño, para que los jugadores entren a la comunidad.
- **D-100** · 2026-12-27 · **Las criaturas domadas suben de nivel con cualquier Invocador**, también antes de tener subclase. Mismo ritmo y mismo
  techo por especie. Lo del Beast Tamer sigue siendo suyo: domar las de hardmode, la Ferocidad, PRIMAL FORM, los látigos que curan y el nodo
  Seasoned Pack (+50 % de experiencia). Cambia la regla 4 de D-053. Lo vigila `BeastTamingSourceSmokeTest`. *Por qué:* el dueño, con el Establo
  delante y sin subclase aún: "veo que matan pero no veo que suban de nivel ni ganen experiencia"; y "haz todo" a la propuesta.
- **D-101** · 2026-12-27 · **Un comando de prueba solo para el dueño:** `/eternia kit <subclase> <jefe>` deja el personaje listo para ese jefe con lo que
  dicen las rutas de las guías. Dos seguros: solo se carga si existe `tools/kits.txt`, que nunca entra en el `.tmod` (ningún jugador lo tiene), y solo
  actúa en un jugador con un personaje Y un mundo cuyos nombres empiecen por "Kit". Lo vigila `TestKitSourceSmokeTest`; uso en `comando-de-prueba.md`.
  *Por qué:* hay unas 40 cosas sin jugar y llegar a cada una costaba horas; el dueño: "si hazlo".
- **D-102** · 2026-12-28 · **El medidor de daño del jefe, rehecho:** la cara del jefe en un hueco de oro, su nombre y su título, el reloj, y todo del color de su
  rareza; una fila por jugador con su cabeza, el total y el daño por segundo (el porcentaje, la barra y la corona solo si hay con quién comparar); una
  gráfica de TU daño por segundo; y al terminar, tus datos en casillas con icono. Los números van siempre con punto ("2.45k"). Los datos son los de antes.
  Lo vigila `BossDamageMeterSourceSmokeTest`. *Por qué:* el dueño: "me gustaria que mejoraras esto visualmente"; jugando solo, la barra siempre
  estaba llena y no decía nada.
- **D-105** · 2026-12-30 · **El logo es el cristal del Alma con sus cuatro fuegos, y la página de Steam lleva fotos.** El cristal de cuatro caras (rojo
  Guerrero, azul Mago, verde Ranger, dorado Invocador) con un fuego del color de cada clase hacia cada esquina, marco de hierro con broches de oro y
  ETERNIA en una placa. Elegido por el dueño entre tres bocetos (el Eterno con el Alma; una E dorada al rojo blanco; este). Lo dibuja
  `node tools/gen_icon.js`: `icon.png`, `icon_small.png` (sin nombre: no cabe) e `icon_workshop.png`, el mismo dibujo en grande para Steam, que
  no entra en el `.tmod`. Reemplaza a la E de hierro (D-064). Las fotos (`node tools/gen_gallery.js`, en `docs/steam`) son ocho carteles hechos con los
  sprites de verdad; **una foto solo se sube cuando lo que enseña ya está en la versión pública**. Las sube el dueño a mano. *Por qué:* el dueño: "me gustaria
  que cambiaras el logo de eternia del mod, inspirate en esos y haz algo asi pero para eternia, tambien me gustaria que agregaras fotos para cuando vean el mod
  en steam no solo vean el logo si no vean q mas hay".
- **D-104** · 2026-12-30 · **Para domar una criatura hay que aprenderla: cazas unas pocas y le llevas lo que sueltan al Beastkeeper.** Una vez por especie, en su página
  del Field Guide; se guarda con el personaje. Pide poco (de 2 a 5 piezas; de una a seis cacerías, medido con el botín real), porque son 23. **El Slime es
  gratis** (si no, sin casa para el NPC no se podría domar nada) y **lo que ya estaba en el Establo cuenta como aprendido**. 15 criaturas ya soltaban algo que
  sirve; las otras 8 tienen una pieza propia (Cave Bat Wing, Ice Bat Fang, Jungle Bat Ear, Hellbat Claw, Wall Creeper Leg, Vulture Feather, Crab Claw, Pigron Snout;
  dibujos aprobados antes de entrar) que solo cae a un Invocador al que le falte esa lección. **Hasta aprenderla nada la rinde**, ni el látigo ni las
  invocaciones: limita D-089 y D-093 a lo aprendido. La guía sigue diciendo siempre dónde vive y qué come (D-103). Lo vigila `BeastLessonSourceSmokeTest`.
  *Por qué:* el dueño: "me gustaria que tengas q matar a los animales y llevarle al npc cierto material para que te lo desbloquie para tamear"; y "si hazlo".
- **D-103** · 2026-12-30 · **Un cocinero de bestias, el Beastkeeper, que te presta su Field Guide.** NPC del pueblo: un viajero con pieles y una olla enorme a
  la espalda. Llega a una casa libre cuando alguien del mundo lleva el Alma de Invocador. Decidido por el dueño: **(1)** en la guía se dice SIEMPRE dónde
  vive cada criatura y qué come, pero su dibujo es una sombra negra hasta que la has visto (se guarda con el personaje), y las ocho de hardmode no salen
  hasta que cae el Muro; **(2)** vende una red y UNA comida sencilla de cada tipo (Apple a 50 de plata, Worm, Bass y Bunny a 25), nunca las doradas ni los
  manjares; **(3)** su dibujo, visto y aprobado antes de entrar. Lo que come y los ingredientes se leen de las reglas y recetas de verdad; dónde vive, del
  Bestiario del juego. Lo vigila `BeastkeeperSourceSmokeTest`. *Por qué:* el dueño: "estaria bueno meter un npc que te ayude a descubrir con que puedes
  tamear a los animales"; hasta ahora el juego solo lo decía debajo de una criatura ya rendida.
- **D-099** · 2026-12-27 · **Las Terraspark Boots y cualquier par de alas, en un solo accesorio: las Winged Terraspark Boots.** Una sola pieza
  para todas las alas (de Terraria, de Eternia o de otro mod): guarda dentro el par con que se hizo y es el propio juego quien se pone las
  dos cosas desde ella, así que da lo mismo que por separado, ni más ni menos, y se ven tus alas (D-032). No se lleva junto a las Terraspark
  ni junto a otras alas. Unirla a otro par lo cambia gratis y devuelve el anterior. Receta: Terraspark, las alas y 5 Souls of Might, Sight y
  Fright (lo del Avenger Emblem: un hueco libre vale tanto), en el Tinkerer's Workshop; no se deshace en el Shimmer, porque daría unas alas que
  no eran tuyas. Lo vigila `WingedTerrasparkBootsSourceSmokeTest`. *Por qué:* el dueño: "despues de las terraspark las puedas juntar con alas
  y crear un accesorio junto".
- **D-098** · 2026-12-27 · **Lo que tiene patas va por el suelo.** Jinetes, soldados, constructos y gólems te siguen en una sola fila por el
  suelo, más apretada cuantos más son, nunca en filas unas sobre otras; suben cuestas y escalones por donde pasaste tú y solo vuelan si te vas
  muy arriba (26 casillas). Parado, pasean por el suelo a los dos lados y se hacen sitio entre ellos. Los que flotan siguen por el aire.
  Quita la falange en bloque al caminar (el muro de escudos solo se forma peleando). Cambia D-091 y D-092 para ellos; lo vigila
  `SummonCampSourceSmokeTest`. *Por qué:* el dueño: "me gustaria que esos se movieran en el piso no uno encima de otro se ve raro".
- **D-097** · 2026-12-27 · **El Prototype 02 es el ser completo: las cuatro Almas en un cuerpo, con un par de brazos y un arma para cada una.**
  Fase 1, un Alma a la vez; fase 2, dos; fase 3, tres, y la Concordia, las cuatro. Pelea con los ataques de las cuatro formas del 01, cada uno
  en el color de su Alma, en series que cierran con un descanso sin defensa (D-079). Vida, defensa, daño por golpe y botín no cambian.
  Reemplaza el aspecto y los ataques de D-057, y su "nunca violeta en el 02": el púrpura entra solo en lo del Invocador. Detalle en
  `prototype02-design.md`; lo vigila `PrototypeWholeSourceSmokeTest`. *Por qué:* el dueño: "que el prototipo 2 tenga todas las variantes del
  prototipo 1 [...] y le metieras mas brazos y se vea prestigioso como un ser completo".
- **D-096** · 2026-12-27 · **Alas de clase: nueve pares, dos por clase y uno que son las cuatro.** Vuelan como las de vanilla de su etapa
  (100, 170 y 180 ticks; nunca más); lo propio es lo que hacen (`ClassWingPlayer`): el Guerrero cae en picado con Abajo y rompe el suelo; el
  Mago, sin vuelo, sigue volando con su maná; el Ranger se queda quieto en el aire y apunta mejor; al Invocador lo sube su ejército. Las
  primeras, con Almas de Vuelo; las segundas, tras Plantera, de las primeras; las Fourfold, tras Moon Lord, de cualquiera de las segundas y
  los núcleos del Prototype-02. Lo vigila `ClassWingsSourceSmokeTest`. *Por qué:* el dueño: "mete tambien alas de accesorios".
- **D-095** · 2026-12-27 · **Una línea de tres accesorios por clase, para cualquiera de sus subclases.** Cada paso se hace del anterior, da todo
  lo que daba y no se lleva a la vez que él (D-032): antes del Muro, principio del hardmode y tras Golem. Guerrero: cómo abre, remata y
  derriba; Mago: lo que devuelve el maná; Ranger: el disparo, la distancia y el último enemigo; Invocador: a quién señala el látigo y una
  manada variada. Ninguno toca la mecánica de una subclase: eso es de su familia. Los golpes que añaden no cuentan como golpes de arma, así
  que no se alimentan solos. Lo vigila `ClassLinesSourceSmokeTest`. *Por qué:* el dueño: "si puedes meta mas accesorios"; entre el Alma y la
  pieza Eterna no había nada para quien aún no tiene subclase o cambia de ella.
- **D-094** · 2026-12-27 · **59 armas de subclase piden un arma de Terraria,** antes del Muro y después. Una por receta como mucho, del mismo
  oficio (un arco en un arco, un libro en un libro, una lanza en el escudo), nunca más tardía que el arma que hace, y solo de las que se
  consiguen siempre (hechas, compradas, de cofres comunes o de un jefe que la da segura). Cuando los dos males o los dos metales tienen la
  suya, vale cualquiera de las dos (`EterniaRecipeGroups`). Amplía D-083. La lista está en `tests/data/VanillaWeapons.ps1`; lo vigilan
  `VanillaWeaponRecipesSourceSmokeTest` y `RecipeLinesSourceSmokeTest`. *Por qué:* el dueño: "las armas vanilla que sean receta para armas de
  subclases de prehardmode y hardmode".
- **D-093** · 2026-12-27 · **Tus invocaciones no matan lo que podrías domar: lo rinden.** Cuando un golpe suyo la dejaría por debajo del 20 %
  (o la mataría), la criatura cae RENDIDA, lleves lo que lleves en la mano y sin marcarla, si llevas su comida **o** si aún no tienes una de
  su especie. En el suelo ninguna invocación la toca, y deja de sangrar y de arder. También cae si la iba a rematar la herida que abrieron.
  Para que se pueda seguir cazando: sin su comida, solo una de cada especie a la vez, y la que se levanta sin haber comido ya puede morir; si
  ya tienes una de su especie y no llevas comida, muere como siempre. El látigo sigue la misma regla para no matarla de un golpe. Amplía D-089,
  que pedía látigo en la mano, marcada y comida, las tres. Lo vigila `BeastTamingSourceSmokeTest`. *Por qué:* el dueño: "si mis invocaciones
  atacan a una bestia que puedo domar la matan y no me da la opcion de tamearla".
- **D-092** · 2026-12-27 · **Sin enemigos y contigo parado, cada invocación hace su vida alrededor de ti.** A medio segundo de pararte dejan
  la fila de D-091 y cada una va a un sitio libre, se queda un rato, mira, a veces hace un gesto suyo y se va a otro. Nunca encima de tu
  cuerpo ni donde no la ves; se apartan si te acercas y cruzan por encima de tu cabeza. Si te alejas unos 150 píxeles, vuelven a la fila.
  Cada clase de invocación tiene su costumbre (`SummonHabit`: rango, altura, paso, descansos) y ninguna la repite; la cuña de Omega da su propia
  ronda. Es solo visual y sin red: cada pantalla la calcula. Lo vigila `SummonCampSourceSmokeTest`. *Por qué:* el dueño: "no me gustan que las
  invocaciones se queden asi de estaticas [...] que se sintieran que tuviera vida como las invocaciones de terraria vanilla".
- **D-091** · 2026-12-27 · **Las invocaciones te siguen, y cada una ocupa según su tamaño.**
  *Seguir:* legión, drones, falange y bestias van en una sola fila detrás de ti (`SummonCampPlayer`), nunca a menos de 58 píxeles, y no
  arrancan hasta que te alejas 84 más; si te das la vuelta te dejan pasar y vuelven a ponerse detrás. Sustituye al campamento a los dos lados.
  *Huecos* (`SummonSize`): pequeña ½ (Wisp, Spirit Soldier, Scout y las criaturas pequeñas), de tu tamaño 1, grande 2 (Missile, Omega,
  Griffin, Manticore, Phoenix), de leyenda 3 (Hydra, Star Dragon). El daño va con el hueco: lo que pega un hueco lleno casi no cambia. Las
  placas del traje y la chatarra cuentan huecos, no drones. PRIMAL FORM: la líder x1,8 (era x2,5), dos x1,4 (era x1,8), toda la manada x1,1.
  Cambia el "medio hueco cada criatura" de D-052 y los tamaños de D-053 y D-054. Lo vigilan `SummonSizeSourceSmokeTest` y
  `SummonCampSourceSmokeTest`. *Por qué:* el dueño: "el espacio que ocupan los minions balancealos y haz que te sigan no que se queden a tu lado".
- **D-090** · 2026-12-26 · **Las bestias del mod se cazan: son enormes, avisan antes de cada ataque y descansan después.** Las cinco
  (Griffin, Manticore, Phoenix, Hydra, Star Dragon) tienen dos hojas de los mismos diez cuadros: la salvaje, que es también su PRIMAL FORM,
  y una pequeña, la que te sigue. Todas salen de `node tools/gen_beasts.js`; el cuerpo que golpea y el punto de donde sale cada disparo,
  también. Una salvaje ronda, se recoge (la señal: se para, ruge y le brilla el sitio de donde viene el golpe), ataca y descansa; tocarla
  fuera del ataque duele menos (0,6). Con poca vida se cansa: babea, va más lenta y avisa más tiempo. Solo hay una de cada a la vez.
  Lo vigila `BeastTamingSourceSmokeTest`. *Por qué:* el dueño: "te inspires en monster hunter [...] que se sientan que si es un domador de
  bestias" y "que te de miedo". Pendiente de su sí: partes que se rompen, pocas y grandes (huecos), las tres de la fase 2, las cuatro de
  antes del Muro y montar a la líder.
- **D-089** · 2026-12-26 · **Toda criatura domable cae cuando el látigo la deja al 20 % de vida, lleves o no su comida.** Se queda quieta en
  el suelo, sin animación, con su barra y, debajo, lo que come ("feed" si lo llevas, "bring" si te falta). Lo que decide la comida es si
  puede morir: con ella en la bolsa, ni tu látigo ni tus invocaciones la matan; sin ella, solo está a salvo el primer segundo y medio, y
  quien caza murciélagos sigue cazándolos. Con el látigo en la mano y su comida, tus invocaciones también la rinden si es la marcada.
  Cambia la regla 3 de D-053. *Por qué:* el dueño: "cuando llegue a esa barra todo mounstro ya no se mueva y caiga al piso".
- **D-088** · 2026-12-26 · **Un látigo es una cuerda fina, y llega como uno de vanilla.** De 5 píxeles de arte junto al mango a 3 en la punta,
  con mango y remate más pequeños; el alcance, entre 0,7 y 1,05 veces el del látigo de vanilla de su etapa (antes, en hardmode, la mitad).
  Los que copian el efecto de otro látigo ya no copian su largo. Lo vigila `WhipReachSourceSmokeTest`. *Por qué:* el dueño: "un poco mas
  delgados como los de terraria vanilla [...] y tmb metele mas rango de ataque algunos".
- **D-086** · 2026-12-26 · **Cada subclase tiene su medidor y su apertura, y ninguno se repite.** El medidor es el objeto del que está hecha
  su Q (ojo, tambor, celda, corona, zarpa, engranaje, puño, elemento, escudo, gota de maná y frasco; la gota de sangre ya lo era), dibujado
  con `node tools/gen_gauges.js` y puesto al lado del personaje, no sobre él; ninguna vuelve a la barra plana. La Q se abre con una imagen
  propia detrás del personaje (`SkillRite`): no hace daño, la ven todos y dura menos de un segundo; los efectos de pantalla, solo quien la
  usa. *Por qué:* el dueño: "me gustaria que fueran unicas pero que se vean bien".
- **D-085** · 2026-12-26 · **Una guía en #guides enseña TODO lo de su subclase, en imágenes, una por mensaje**: (1) el texto corto con
  CÓMO SE JUEGA (la mecánica, como en D-066); (2) y (3) el camino jefe por jefe, antes del Muro y en hardmode; (4) y (5) todas las
  armas, con su daño, qué hace cada clic y cómo se consiguen; (6) todas las armaduras, puestas; (7) todos los accesorios; (8) la guía
  completa como archivo. "Start here" lleva su propio camino (cómo se llama a cada jefe y cuánto sube el tope). Van de una en una porque
  Discord recorta dos imágenes juntas. Los números, las recetas y los textos salen del juego (`tools/guides/items.json`, con
  `engine-bench.ps1 -Dump`): las imágenes con `node tools/gen_guides.js` y las tablas de las 24 guías con `node
  tools/gen_guide_tables.js`; `DiscordGuideCardsSourceSmokeTest` falla si la guía y el juego no dicen lo mismo. Sin texturas de vanilla
  (sus objetos van con palabras). *Por qué:* el dueño: "muestra todas las armas, accesorios, armaduras de cada subclase y sigue
  manteniendo la explicacion de la mecanica [...] que todo se vea visual".
- **D-066** · 2026-12-13 · (los dos mensajes, sustituidos por D-085; el texto corto y su imagen siguen) **Una guía en #guides son dos mensajes con imágenes**, no un muro de
  texto: (1) un texto corto (`docs/discord-guides/<carta>.md`, máximo 1500 caracteres) con la
  imagen CÓMO SE JUEGA (cómo se consigue, sus tres pasos, cómo crece); (2) la imagen TU EQUIPO
  (arma por etapa, los tres sets puestos, la familia de accesorios) con la guía completa
  (`docs/en/*-guide.md`) adjunta como archivo. Las imágenes salen de
  `tools/gen_guide_cards.ps1` (una por subclase y "Start here", con el mapa de las doce), se
  regeneran y no se retocan. El bot edita los posts en su sitio; los mensajes viejos que sobran se
  vacían, no se borran. Vigila `DiscordGuideCardsSourceSmokeTest`. *Por qué:* el dueño: "que no
  sea tanto texto porque abruma leer tanto"; antes cada guía eran 10-25 mensajes.

## Forma de trabajar

- **D-047** · 2026-12-04 · `CLAUDE.md` + estos documentos son el punto de entrada de cada sesión;
  los relevos de julio quedan como OBSOLETOS. Commit solo con el sí del dueño. *Por qué:* que
  cada sesión arranque con el estado real y el dueño controle cada punto de guardado.

- **D-048** · 2026-12-04 · Los sprites siguen la skill propia `eternia-sprites` y se miden con
  `tools/sprite_check.ps1` junto a su par de vanilla; no se instalan skills públicas de arte.
  *Por qué:* las que hay usan IA de pago o Python y no conocen la escala 2x2; se tomaron sus reglas.

- **D-049** · 2026-12-04 · Skills: una pública se instala solo si es texto (sin servicios de pago,
  instaladores, servidores ni hooks), **sin cambios** y en `%USERPROFILE%\.claude\skills` con su
  licencia y su origen (`SOURCE.md`); lo propio del mod va en `.claude/skills/eternia-*`, y si
  chocan, manda la de Eternia. *Por qué:* el dueño pidió 27 skills; de los 6 repositorios solo 3
  encajaban así (`game-feel`, `game-ai`, `game-research-websearch`); el resto se escribió para
  Eternia sin repetir lo que ya está en `docs/`.

## Reemplazadas (no aplicar)

- 2026-07-06 "Localización: fuente canónica única": tenía los archivos al revés; la reemplaza
  D-036.
- 2026-07-06 "Summoner conserva sus 4 rutas": el Nigromante pasó al Mago (D-007).
- 2026-07-09 "Recursos como buff": descartada el mismo día (D-011).
- 2026-07-14 "El Gunner es fuego rápido (Momentum)": lo reemplaza D-021.
- D-055 (2026-12-10) "Los Prototipos son una urna": la reemplazan D-056 (el 01) y D-057 (el 02).
- D-029 (2026-09-10), solo para las armas: "forma por clase y nombre, paleta por material" hacía
  de cada familia una plantilla recoloreada; la reemplaza D-060.
