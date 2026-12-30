# Beast Tamer: el domado (diseño, 2026-12-07)

> **Desde el 2026-12-30 (D-104), antes de domar hay que aprender:** el Beastkeeper enseña cada especie a cambio de lo que suelta (`Content/Taming/BeastLessons.cs`);
> el Slime es gratis y lo que ya estaba en un Establo cuenta como aprendido. Hasta aprenderla, nada la rinde.

Diseñado con el dueño en cuatro rondas de `/grill-me` (2026-12-06 y 07). Decisión: **D-053**.
La idea es suya: "que el beast tamer tenga que tamear sus invocaciones ... y haya ciertos
animales o enemigos que se puedan tamear, tipo ARK". Se inspira en esa idea (domar criaturas
reales, con comida, calidad y niveles), en las bestias de los juegos de cazar monstruos y en las
transformaciones temporales de los juegos de criaturas, pero **todo es propio**: nombres, diseños
y dibujos del mod, nada copiado de esos juegos.

## 0. Por qué se rehace

- **Antes:** cualquier Invocador domaba 6 bestias dibujadas por el mod, de orígenes raros (del
  Unicornio salía un oso, del Golem de Granito un jabalí), con un látigo y entre un 30 y un 90 % de
  suerte; te daban un bastón genérico. La Ferocidad se llenaba al golpear (como la barra del
  Advanced Summoner) y daba daño pasivo; la Q, el **Rugido Primal**, era "+30 % de daño 6 s", lo
  mismo que la Q vieja de las otras dos subclases del Invocador (contra D-016).
- **Promesas que no hacían nada:** Bloodhound daba "+% de crítico de invocación" (las invocaciones
  nunca hacen crítico); Alpha Beast decía +10 % de empuje y daba +100 % (P3).
- **Ahora:** el Beast Tamer **consigue todas sus invocaciones domándolas**. Lo que domas es lo que
  obtienes, cada criatura tiene vida, calidad, nivel y nombre, y la Q las **transforma**.

## 1. Las reglas

1. **Lo que domas es lo que obtienes.** Al domar un murciélago te sigue **ese murciélago**, con el
   dibujo del juego (`TextureAssets.Npc`, como ya hace el brillo de las rarezas: nada de Re-Logic
   entra al repo) y la forma de moverse de su familia. Las criaturas nuevas del mod, con su dibujo
   de `tools/`.
2. **Antes del Muro** se doman animales y enemigos normales. **En hardmode**, criaturas
   **mitológicas**: las de vanilla que ya lo parecen y cinco nuevas del mod.
3. **Cómo se doma:** debilitas a la criatura (menos del 20 % de vida) y le das con el **látigo**:
   queda **RENDIDA** (cae, se queda quieta y le sale una **barra de domado**), lleves o no su comida
   (D-089); si la llevas, además no puede morir. Tus invocaciones también la rinden en vez de matarla, si llevas
   su comida o si aún no tienes una de su especie (D-093). Le das **su comida**
   (usarla cerca de ella) y la barra sube unos segundos; las fuertes piden más comida. Si alguien
   la golpea mientras (tú o un enemigo), la barra baja y la doma sale peor. Si tardas demasiado,
   se levanta y vuelve a pelear. **Sin suerte:** protegida hasta llenar la barra, es tuya.
4. **Quién doma:** cualquier Invocador doma las criaturas de antes del Muro (empieza la colección
   antes de promover) y las ve **subir de nivel** (D-100). Las de hardmode, las más difíciles, solo el Beast Tamer
   (D-014: cada subclase del Invocador consigue sus invocaciones a su manera).
5. **Calidad y niveles:** una criatura es mejor si era **rara** (las rarezas del mod: Rare,
   Legendary, Mythic…) y si la domaste **sin que la golpearan**. Después **sube de nivel peleando**
   contigo. Pero cada especie tiene un **techo según su etapa**: un murciélago nunca pegará como un
   grifo, así que se sigue domando lo nuevo cuando avanza el mundo (y se respeta D-025).
6. **El Establo:** una pestaña nueva del menú (P) con todas tus criaturas: nombre (el que elijas),
   nivel, calidad, vida y estado. Un solo objeto, el **silbato**, llama a las que elijas; cada una
   ocupa huecos según su tamaño (pequeña ½, normal 1, grande 2, de leyenda 3: D-091). Ahí eliges tu **líder**.
7. **Tienen vida.** Los enemigos (al tocarlas y con sus disparos) les quitan vida, con la defensa
   de la criatura original y un instante de invulnerabilidad tras cada golpe. A 0 quedan
   **DESMAYADAS**: se van del combate y **no se pueden llamar hasta curarlas**. Nunca se pierden
   para siempre. **Ese es el castigo:** usarlas cuesta.
8. **Solo dos curas** (el dueño: "que solo aplique el 2 y el 3"):
   - los **látigos de domador**, una familia propia: **curan a tus criaturas al pasar por encima**
     y golpean a los enemigos, pero menos. El primero es el de promover; dos más en hardmode. Los
     látigos de combate (Bloodfang, Feral, Savage, Alpha's) **no curan**: abren la herida de
     bestia. En plena pelea eliges qué látigo llevas;
   - **su comida**, dada desde el Establo: revive a una desmayada y cura a todas.
   - Nada más: una criatura herida sigue herida después de la pelea.
9. **La Ferocidad se llena con la sangre:** cada segundo que un enemigo sangra por tu manada (cada
   golpe de una criatura domada abre o ahonda la **herida de bestia**, `BleedGlobalNPC`) y cada
   presa que cae ante ella. Golpear no la llena: eso es la barra del Advanced Summoner. Guardarla
   no da nada; gastarla, sí (D-018).
10. **La Q es PRIMAL FORM** (el nombre lo eligió el dueño): con la Ferocidad llena, **tu líder se
    transforma** unos **12 s**: crece, se rodea de un **aura de su color**, ojos que brillan, estela
    y partículas; gana **vida, daño y velocidad** y un **ataque especial** propio. Transformarse
    **no cura**; si se desmaya, la forma acaba. Luego la Q descansa.

## 2. Los escalones (crecen con el mundo)

| Escalón | Cuándo | PRIMAL FORM |
|---|---|---|
| **AWAKENED** | al despertar (el Muro) | tu líder, 12 s |
| **DEEPENED** | al morir **Plantera** | **dos** criaturas (la líder y la de más nivel), más tiempo |
| **PERFECTED** | al morir **Moon Lord** | **toda la manada**, más tiempo |

Duraciones, cifras y descanso: los fija la simulación (paso 9).

## 3. Qué se doma

### Antes del Muro (cualquier Invocador)

| Etapa | Criatura | Familia | Come | Lo suyo |
|---|---|---|---|---|
| Superficie | Slime | camina (salta) | fruta | aplasta al caer |
| Superficie | Demon Eye | vuela | carne | embiste |
| Cuevas | Cave Bat | vuela | insectos | rapidísimo |
| Cuevas | Wall Creeper | camina | insectos | envenena |
| Desierto | Antlion Charger | camina | insectos | carga |
| Desierto | Vulture | vuela | carne | da vueltas y cae en picado |
| Nieve | Snow Flinx | camina | fruta o setas | rueda |
| Nieve | Ice Bat | vuela | insectos | enfría (el frío del mod) |
| Jungla | Hornet | dispara | fruta | aguijones que envenenan |
| Jungla | Jungle Bat | vuela | insectos | rápido |
| Océano | Shark | nada | pescado | más fuerte en el agua |
| Océano | Crab | camina | pescado | aguanta mucho |
| Corrupción | Eater of Souls | vuela | carne | |
| Carmesí | Crimera | vuela | carne | |
| Inframundo | Hellbat | vuela | insectos (Lavafly) | quema |

### Hardmode (solo el Beast Tamer)

| Etapa | Criatura | De dónde | Lo suyo |
|---|---|---|---|
| Inicio | Unicornio | vanilla, el Hallow | carga |
| Inicio | Pigron | vanilla, cuevas de hielo contagiadas | vuela, muerde |
| Inicio | Basilisco | vanilla, el desierto | carga |
| Inicio | **Grifo** | **nuevo**, el cielo del Hallow | cae en picado |
| Tras los mecánicos | **Mantícora** | **nueva**, el desierto | su cola dispara púas |
| Tras los mecánicos | **Fénix** | **nuevo**, el Inframundo | quema; renace una vez (se desmaya más tarde) |
| Tras Plantera | **Hidra** | **nueva**, la jungla; mini-jefe, la doma más difícil | tres cabezas que escupen |
| Tras Moon Lord | **Dragón estelar** | **nuevo**, el espacio | aliento de estrellas |

- **El Wyvern** (vanilla) es un gusano por segmentos: como invocación es mucho más trabajo (como el
  Stardust Dragon). Va al final de la fase 1 si da tiempo, o a la fase 2.
- **Los jefes, nunca.** Las criaturas nuevas aparecen para todos los jugadores; quien no doma las
  caza y suelta sus materiales.

### Lo que comen

| Dieta | Comida (todo existe en 1.4.4.9) |
|---|---|
| Carne | bichos atrapados con red (Bunny, Bird, Squirrel, Frog) o pescado (Bass…) |
| Fruta / setas | Apple, Banana… o Mushroom, Glowing Mushroom |
| Insectos | cebo: Worm, Firefly, Grasshopper, Enchanted Nightcrawler, Lavafly |
| Pescado | Bass y los demás peces |
| Mitológicas | un **manjar** propio de cada una, hecho con materiales de hardmode |

La mejor comida doma más rápido y con más calidad: un **bicho dorado** (Gold Bunny, Gold Worm…) da
una doma perfecta.

## 4. Las criaturas mitológicas nuevas (fase 1)

Cada una: un NPC salvaje que aparece en su bioma y etapa, su dibujo (con `tools/`, a 2x2), su
forma de pelear salvaje, su domado, su manjar, y como criatura domada **su propio dibujo y ataque
en PRIMAL FORM** (las demás especies comparten una transformación por familia, regla 10).

- **Grifo** — águila y león; el cielo del Hallow al empezar el hardmode. Cae en picado.
- **Mantícora** — león con cola de escorpión; el desierto tras los mecánicos. Dispara púas.
- **Fénix** — ave de fuego; el Inframundo tras los mecánicos. Quema y renace una vez.
- **Hidra** — serpiente de tres cabezas; la jungla tras Plantera. Mini-jefe: la doma más difícil.
- **Dragón estelar** — el espacio tras el Moon Lord. Aliento de estrellas.

## 5. Las bestias imponentes (fase 2)

Enormes, como mini-jefes: rugen, **avisan sus ataques** (un brillo, un gesto, un círculo en el
suelo) y tienen varios. Raras en su bioma, en hardmode, con su entrada en el **Códice**. Son las
domas más difíciles: al debilitarlas **huyen cojeando a su guarida y se duermen**; se doman
dormidas (si se despiertan, vuelven a pelear). Nombres y diseños propios (el dueño: "tú
invéntalas"):

| Bestia | Dónde y cuándo | Cómo es | Sus ataques |
|---|---|---|---|
| **Ashfang Wyvern** | el Inframundo, al empezar el hardmode | wyvern de escamas negras con grietas de brasa y alas de membrana encendida | aliento de fuego en línea (antes le brilla la garganta), picado con latigazo de cola, aterriza y gira, rugido que empuja |
| **Rimeback Behemoth** | la nieve, tras los mecánicos | bestia de cuatro patas, enorme, con placas de hielo en el lomo | carga, golpe al suelo que levanta una fila de picos de hielo, aliento helado; su coraza de hielo se rompe y entonces recibe más daño |
| **Stormhorn Tyrant** | la jungla, tras Plantera | reptil enorme con un cuerno que atrae los rayos | carga con el cuerno, rayos que caen donde antes marca un círculo, coletazo que barre, se carga (brilla) y suelta una onda eléctrica |

Domadas son las criaturas más fuertes de su etapa y ocupan más huecos. Cada una cuesta casi lo
mismo que un jefe: van **después** de terminar el Beast Tamer, una por paso.

## 6. Lo que se va

- La Ferocidad que se llena al golpear y su daño pasivo; el **Rugido Primal**.
- Las 6 bestias dibujadas por el mod (lobo, jabalí, raptor, oso, dientes de sable, wyvern) y sus
  bastones. Partidas viejas: se decide en el paso 1 (propuesta: los bastones quedan como trofeo
  vendible que dice que esa bestia se fue, y la lista vieja de domadas se vacía).
- Los nodos de la rama Beast y la keystone Apex Alpha, con reembolso (`RetiredPassives`), como en
  las otras ramas rehechas.
- En las dos subclases (también el Tech Summoner, cuando le toque): el crítico de invocación y la
  "velocidad de invocación" que solo acelera los látigos. El hito "summon crit" del Tech Summoner.

## 7. Equipo y rama (se proponen en su paso, antes de programarlos)

- **La rama:** 19 nodos y una keystone nueva; cada nodo da algo a cualquier Invocador y un giro
  del domado, la vida, la curación o PRIMAL FORM al Beast Tamer (D-017, D-019).
- **Armaduras:** tres, una por parte del oficio (Alphahide se rehace; dos nuevas).
- **Accesorios:** una familia que se funde (Alpha's Fang, Beastlord's Collar y Primal Totem se
  rehacen dentro de ella, con la Eternal Crown al final), D-032.
- **Látigos:** los de domador (curan) y los de combate (herida de bestia), cada uno en su etapa.

## 8. Balance

- Cada especie, con calidad y nivel normales, pega por hueco entre **0,85 y 1 vez** la invocación
  vanilla de su etapa (como los bastones del Advanced Summoner, `SummonDpsSourceSmokeTest`).
- La calidad y el nivel suman encima, con tope (cifras provisionales: hasta +15 % cada una); la
  simulación lo fija. Cada especie tiene su techo de etapa.
- La vida de las criaturas y lo que cuesta curarlas se mide en la simulación: que una pelea de jefe
  pida curar, pero que no se desmayen todas en diez segundos.

## 9. Multijugador

- El estado de un NPC lo escribe el servidor (D-037): **RENDIDA**, la barra de domado y la
  calidad viven en el NPC y las cambia el servidor; el cliente que da la comida manda un paquete.
- La criatura domada es del jugador: **su dueño decide** sus golpes, su vida y su desmayo (D-038);
  los demás ven el dibujo y la transformación (paquete como el de la Ascensión).
- El Establo se guarda con el jugador (`SaveData`), como hoy la lista de domadas.

## 10. Riesgos técnicos

- **Dibujar criaturas de vanilla como invocación:** cada hoja de vanilla tiene sus cuadros
  (`Main.npcFrameCount`, `Main.LoadNPC`); algunas se ordenan raro. Se prueba especie por especie
  en el paso 1 y se quita la que no se vea bien.
- **La vida de una invocación** no existe en Terraria: cada criatura comprueba cada tick si la toca
  un enemigo o un disparo hostil (primero lo barato: la caja), sin crear basura.
- **El agua:** el Shark fuera del agua nada por el aire, más lento; en el agua, más fuerte.
- **El tamaño del trabajo:** es la subclase más grande del mod. Por eso va en fases y pasos.

## 11. Los pasos

**Fase 1, el Beast Tamer terminado:**

1. **Domar y llamar:** el registro de especies (las 15 de antes del Muro), rendir, la barra, la
   comida y la calidad; la criatura domada como invocación con su dibujo real y la IA de su
   familia; el silbato; guardado y partidas viejas.
2. **El Establo:** la pestaña del menú, nombres, líder, nivel y experiencia, calidad.
3. **Vida, desmayo y curación:** los golpes de los enemigos, el desmayo, los látigos de domador
   (el de promover y dos más) y revivir con comida.
4. **La Ferocidad y PRIMAL FORM:** la sangre, la Q, los escalones, los ataques por familia, la
   barra sobre tu cabeza.
5. **Hardmode:** las 4 de vanilla y las 5 mitológicas nuevas (NPC salvaje, dibujo, domado, manjar
   y su forma primigenia propia).
6. **La rama** (la lista se enseña al dueño antes).
7. **Armaduras y accesorios** (propuesta antes).
8. **Balance** de especies contra vanilla (prueba nueva) y los látigos de combate.
9. **La simulación** y el ajuste de cifras.
10. **La guía** (español e inglés), los textos, y marcarla terminada (`ReleaseState`).

**Fase 2:** las tres bestias imponentes, una por paso.

## 12. Lo que se programó

### Paso 1: domar y llamar (2026-12-07, sin jugar)

- **Las especies** (`Content/Taming/TameSpeciesRegistry.cs`): las 15 de la tabla de la sección 3,
  cada una con su familia, dieta, huecos, daño base, comidas necesarias, velocidad y sus cuadros
  de animación, leídos de los dibujos de vanilla 1.4.4.9 (`tools/xnbdump`): los murciélagos
  aletean en los cuadros 0-3, el buitre vuela en 1-5, la araña camina en 0-4, el flinx en 0-11.
  El orden de la lista solo crece (el índice viaja en la invocación).

  | Especie | Familia | Come | Huecos | Daño | Comidas | Lo suyo (ya hecho) |
  |---|---|---|---|---|---|---|
  | Slime | camina (salta) | fruta o setas | ½ | 5 | 2 | conserva su color |
  | Demon Eye | vuela | carne | ½ | 6 | 2 | gira hacia donde va |
  | Cave Bat | vuela | insectos | ½ | 5 | 2 | rápido, revolotea |
  | Wall Creeper | camina | insectos | 1 | 10 | 3 | envenena 3 s |
  | Antlion Charger | camina | insectos | 1 | 11 | 3 | |
  | Vulture | vuela | carne | 1 | 10 | 3 | |
  | Snow Flinx | camina | fruta o setas | ½ | 5 | 2 | |
  | Ice Bat | vuela | insectos | ½ | 6 | 2 | enfría (el frío del mod) |
  | Hornet | dispara | fruta o setas | 1 | 9 | 3 | aguijones de vanilla |
  | Jungle Bat | vuela | insectos | ½ | 7 | 2 | |
  | Shark | nada | pescado | 2 | 22 | 4 | +25 % en el agua; fuera, más lento |
  | Crab | camina | pescado | 1 | 9 | 3 | |
  | Eater of Souls | vuela | carne | 1 | 12 | 3 | |
  | Crimera | vuela | carne | 1 | 12 | 3 | |
  | Hellbat | vuela | insectos | ½ | 9 | 2 | quema 3 s |

  Las cifras son provisionales (el paso 8 las mide contra vanilla). Los ataques propios de la
  tabla de la sección 3 que faltan (cargas, picados, aplastar al caer) llegan con PRIMAL FORM
  (paso 4) y el balance (paso 8).
- **La comida** (`TameFood.cs`): carne = bichos atrapados (Bunny, Bird, Blue Jay, Cardinal,
  Squirrel, Frog, Mouse, Penguin, Duck) o pescado; fruta o setas = las 15 frutas de antes del
  Muro, Mushroom y Glowing Mushroom; insectos = 14 cebos (Worm, Firefly, Grasshopper, Lavafly…);
  pescado = 21 peces. **Comida perfecta:** los bichos dorados, el Golden Delight y la Golden Carp
  (llenan la barra solos, en 1,5 s, y suman calidad).
- **Una regla nueva del paso 1 (aprobada por el dueño el 2026-12-07): hay que LLEVAR su comida.** Si el
  Invocador no lleva en la bolsa nada que la criatura coma, el latigazo es un golpe normal (puede
  matarla) y, si estaba débil, sale un aviso: "bring insects to tame it". Así quien solo quiere
  matar murciélagos no los rinde sin querer, y quien la rinde ya tiene con qué darle de comer.
- **Rendir** (`Content/Globals/TamingGlobalNPC.cs`): el latigazo que la deja en el 20 % o menos la
  RINDE y nunca la mata (deja al menos 1 de vida; un murciélago diminuto cae de un latigazo). Rendida:
  no tiene IA, cae al suelo, no hace daño, no puede morir (cada golpe la deja en 1 como mínimo),
  ninguna invocación la persigue (`chaseable`), brilla en dorado y tiene debajo la **barra** (verde;
  dorada si comió algo perfecto), la **línea del tiempo** (30 s) y, para su domador, "feed: insects"
  hasta la primera comida. Cada golpe le quita un 10 % de barra y 20 de limpieza. Se levanta si se
  acaba el tiempo o su domador se va o muere.
- **Dar de comer** (`BeastTamingPlayer.ProcessTriggers`): con su comida en la mano, clic sobre ella
  (a 15 bloques como mucho). Se gasta una; cada comida normal llena 1/N de la barra en 1,5 s.
  `TamingFoodGlobalItem` impide que la fruta se coma o el conejo se suelte en ese clic.
- **La calidad** (`TamingRules.cs`, 0-100): la mitad de la limpieza (100 si nadie la golpeó), +20
  si comió algo perfecto, y su rareza del mod (Uncommon +5, Rare +10, SuperRare +20, Legendary +30,
  Mythic +40, Ancient +45, Nightmare +50). Nota: Crude, Fair, Good, Fine o Perfect. Da hasta +15 %
  de daño (calidad 100). Cifras provisionales (paso 9).
- **Domada:** la criatura se va sin soltar nada, el servidor avisa solo a su domador
  (`TameResult`) y entra en su Establo (se guarda con el jugador, hasta 60). La primera vez llega el
  **Silbato del Domador**. Un Beast Tamer ganaba 25 de Ferocidad con cada especie nueva (lo de antes;
  se quitó en el paso 4: la Ferocidad es sangre).
- **La invocación** (`Content/Projectiles/Summoner/TamedCreatureMinion.cs`): se dibuja con el
  sprite de vanilla de la criatura exacta que domaste (`TextureAssets.Npc`, `Main.npcFrameCount`;
  un slime verde sigue verde, un ojo búho sigue búho). Su caja es la de esa criatura. Por familia:
  - **camina:** gravedad, sube escalones, salta paredes y a la presa que tiene encima; el slime
    solo se mueve saltando; si se queda atrás o atascada, **vuela hasta ti** y aterriza a tu lado;
  - **vuela:** como las bestias de antes (persigue con inercia); los murciélagos revolotean;
  - **dispara:** el avispón se queda a 150 px de su presa y le lanza aguijones de vanilla;
  - **nada:** el tiburón vuela por el aire más lento (60 %) y pega +25 % dentro del agua.
  - Comparte el buff de la manada (`BeastMinionBuff`) y crece con la Ascensión del Advanced Summoner.
- **El Silbato del Domador** (`TamerWhistle`, dibujo de `tools/gen_items.ps1`: un silbato de asta
  con banda dorada y borla): solo responde a un Invocador. Manda a casa a las que estén fuera y
  llama a las más nuevas que quepan en los huecos libres. Se fabrica con 8 de madera en la mesa
  de trabajo. Elegir quién sale llega con el Establo (paso 2).
- **Partidas viejas:** la lista de las 6 bestias no se carga; al entrar al mundo se avisa una vez
  ("Your old beasts went back to the wild…"). Los 6 bastones son **recuerdos**: no invocan, no hacen
  daño, se venden por lo mismo y su texto lo dice. Las 6 bestias viejas (sus minions, su base
  `BeastMinion.cs`, sus PNG y su parte de `gen_summons.ps1`) y el registro viejo
  `BeastTameRegistry.cs` se **borraron** el 2026-12-07 con el sí del dueño; los bastones quedan.
- **Red:** el servidor escribe el estado (`SendExtraAI`); `TameSubdue` y `TameFeed` van del cliente
  al servidor, que usa al remitente como domador; `TameResult` va solo al domador. `TameDespawn` se
  quitó.
- **Pruebas:** `BeastTamingSourceSmokeTest` reescrita (el sistema nuevo entero);
  `BeastTamerSourceSmokeTest`, los bastones como recuerdos.

### Paso 2: el Establo (2026-12-07, sin jugar)

El dueño: "si continua" (tras el commit del paso 1, `60cc684`).

- **La página** (`Content/UI/StableUI.cs`): una quinta pestaña del menú (P), **STABLE**, que solo
  sale para un Invocador o para quien aún guarda criaturas. También se abre con **clic derecho en
  el silbato**. Una fila por criatura, la más nueva arriba, con la rueda para bajar:
  - su **retrato** (el dibujo de vanilla de la criatura exacta, quieto);
  - su **nombre**: clic para escribir otro (hasta 16 letras; Enter guarda, Esc cancela, un clic
    fuera guarda), su especie y sus huecos;
  - su **calidad** y su nota (Crude, Fair, Good, Fine, Perfect), con lo que da al pasar el ratón;
  - su **nivel** (de su techo) y una barra de **experiencia**;
  - su **daño** (antes de los bonos de invocación del jugador);
  - **IN PACK / RESTING** (si el silbato la llama), **LEAD** (el líder) y **RELEASE** (soltarla
    para siempre; pide dos clics).
  - Arriba: CREATURES n/60, PACK (huecos del grupo contra los tuyos; en rojo si no caben) y LEADER.
- **El silbato** llama al **grupo**: primero el líder, luego las demás del grupo de la más nueva a
  la más vieja, las que quepan. Una criatura que descansa no sale. Sin nadie en el grupo, avisa
  "choose your pack in the Stable".
- **Una criatura nueva** entra al grupo si todavía cabe en tus huecos; si no, descansa (el chat lo
  dice). **La primera** que domas es el líder hasta que elijas otro. El líder siempre está en el
  grupo; sacarlo del grupo le quita el mando.
- **Niveles** (regla 5): cada punto de daño que hace una criatura es un punto de experiencia,
  **al lado de cualquier Invocador** (D-100; hasta el 2026-12-27, solo de un Beast Tamer). Los muñecos,
  los bichos y lo que sale de estatuas no cuentan. Del nivel L al L+1 hacen falta 100 x L x L; las
  15 de antes del Muro paran en el **10** (28.500 de daño). Cada nivel: **+3 % de daño** (sumado a
  la calidad: calidad 100 y nivel 10 = +42 %). Al subir: "Name: level N!", un sonido y su daño sube
  al momento. Cifras provisionales (paso 9).
- **Arreglo del paso 1:** el avispón dispara aguijones de vanilla y no golpea con el cuerpo, así que
  su **veneno nunca llegaba**. Ahora cada aguijón recuerda quién lo disparó
  (`Content/Globals/TamedShotGlobalProjectile.cs`) y hace lo mismo que el golpe de la criatura
  (`TamedCreatureMinion.CreatureStruck`): veneno y experiencia.
- **Escribir el nombre** copia el buscador de vanilla (`UISearchBar`, leído del `tModLoader.dll`):
  mientras escribes, `PlayerInput.WritingText` bloquea las teclas del juego (moverse, P, Q) y
  `Main.CurrentInputTextTakerOverride` impide que Enter abra el chat. El juego no limpia ese segundo
  valor solo: `StableUI.StopTyping` lo limpia siempre.
- **Guardado:** cada criatura guarda `InPack` (las del paso 1 entran al grupo) y el jugador guarda
  `StableLeader`. Nada viaja por la red: el Establo es solo de su dueño.
- **Añadido por Claude:** el botón **RELEASE**. El diseño no lo pedía, pero el Establo tiene tope
  (60) y sin soltar se llena. Se queda: el dueño dejó la decisión a Claude ("haz lo más
  conveniente").
- **Pruebas:** `BeastTamingSourceSmokeTest`, nueva sección "Step 2: the Stable".

### Paso 3: vida, desmayo y curación (2026-12-07, sin jugar)

El dueño aprobó la propuesta entera ("si a todo"): los tres látigos de domador, la vida según tu
vida máxima, FEED en el Establo, la vida para todos los Invocadores y la barrita bajo la criatura.

- **La vida** (regla 7): sale de **tu vida máxima** según su tamaño: pequeña **40 %**, normal
  **70 %**, grande **120 %**, de leyenda **160 %**, y **+3 % por nivel** pasado el primero (`TamingRules.MaxLife`). Crece
  contigo; lo que deja atrás a una criatura vieja es su techo de daño. Se guarda como una fracción
  (1 = entera), así que si tu vida máxima cambia, la herida guarda su proporción.
- **Los golpes:** el cuerpo de un enemigo la hiere con su daño, y un disparo hostil con el **doble**
  del suyo (así lo cuenta el juego con un jugador: `Projectile.Damage`, leído del `tModLoader.dll`).
  La **defensa** es la de la criatura original y quita la mitad de su valor. Tras cada golpe, 40
  ticks sin poder herirla (lo mismo que un jugador). Una criatura rendida (en plena doma) no hiere.
  Lo decide el cliente de su dueño (D-038), que guarda el Establo; la vida viaja en el propio minion
  (`SendExtraAI`) para que todos dibujen su barra.
- **El desmayo:** a 0 cae entre humo, un aviso "Name fainted!" y una línea en el chat que dice cómo
  traerla de vuelta. Se va del combate y **el silbato no la llama** hasta que coma (avisa "1 fainted:
  feed it in the Stable"). El líder desmayado sigue siendo el líder.
- **Los látigos de domador** (regla 8): curan a cada criatura tuya por la que pasa el latigazo,
  **una vez por latigazo**, una parte de su vida, y a los enemigos les pegan menos que el látigo de
  pelea de su etapa:
  - **Beast Whip** (el de promover, 30 de daño): **6 %**;
  - **Beastcaller Whip** (el primero de hardmode, mithril, 52): **8 %**. Era igual al Beast Whip
    con más daño; ahora es el segundo látigo de domador;
  - **Wildmend Lash** (**nuevo**, después de Plantera: 14 barras de clorofita y 2 Life Fruit en el
    yunque de mithril; 66 de daño, menos que los 84 de la Savage Lash): **10 %**. Una enredadera viva
    con una flor rosa en la punta (`gen_whips.ps1`, punta nueva `bloom`; su icono, `gen_items.ps1`).
  - Cada látigo sabe cuánto cura por el objeto que lo lanzó (`OnSpawn`, `EntitySource_ItemUse`). El
    tooltip lee el número de `TamingRules` (`WithFormatArgs`, D-040). Los látigos de pelea no curan.
  - Los de hardmode y el Beast Whip son del Beast Tamer: otro Invocador solo cura con comida.
- **FEED** (en el Establo, bajo la barra de vida): gasta **una comida** de su dieta de tu bolsa, la
  deja **entera** y, si estaba desmayada, la **levanta** (luego hay que tocar el silbato). Primero
  gasta la comida normal; un bicho dorado o una comida perfecta se guardan para domar. Sin su comida,
  el botón dice NO FOOD y el tooltip dice qué come.
- **El Establo** se ensancha de 720 a 840 (la página del Alma mide 760): una columna **LIFE** con su
  barra (verde, amarilla, roja) o **FAINTED** en rojo, el retrato apagado si está desmayada y un aviso
  arriba cuando alguna lo está.
- **Nada más cura:** ni descansar ni el tiempo. Una criatura herida sigue herida.
- Cifras provisionales: las fija la simulación (paso 9).
- **Pruebas:** `BeastTamingSourceSmokeTest`, nueva sección "Step 3: life, fainting and healing";
  `BeastTamerSourceSmokeTest`, la Wildmend Lash entre los látigos de hardmode.

### Paso 4: la Ferocidad y PRIMAL FORM (2026-12-08, sin jugar)

El dueño aprobó las seis preguntas ("si a todo") y pidió que **la forma primal también cambie el
aspecto** de la criatura. Las cifras viven en `Content/Taming/PrimalFormRules.cs` (D-040) y son
provisionales: las fija la simulación (paso 9).

- **La herida de bestia** (regla 9): cada golpe de una criatura de un **Beast Tamer** (su cuerpo, su
  aguijón o su onda) abre la herida (`BleedGlobalNPC`, 6 por segundo) por **3 s**, o la ahonda
  **+1,5 s** hasta **8 s** si ya sangra por ti. Los látigos de pelea del Beast Tamer ya abrían la
  misma herida. La de un Warrior no se pisa. Otros Invocadores con criaturas no abren herida.
- **La Ferocidad se llena con sangre:** **+4 por segundo por cada enemigo que sangra por TU herida**
  (hasta 3 a la vez: 12 por segundo) y **+10 por cada presa que muere sangrando** (la muerte pasa en
  el servidor, que avisa solo a su domador con el paquete nuevo `BeastPrey`). Sin sangre, espera
  **5 s** y luego se vacía: de llena a vacía en **30 s**. Golpear ya no la llena, y tenerla ya no da
  daño (se quitaron el daño pasivo, el suelo de la mitad en PERFECTED y los +25 por especie nueva).
  Durante la forma no se llena.
- **La Q (PRIMAL FORM):** con la barra llena, transforma a **tu líder** si está fuera, o si no a
  **la de más nivel** fuera. Con DEEPENED (Plantera), **dos**; con PERFECTED (Moon Lord), **todas las
  que tengas fuera**. Si no hay ninguna fuera, la Ferocidad **no se gasta** y un aviso dice que
  toques el silbato. Dura **12 / 14 / 16 s** según el escalón y luego la Q descansa **15 / 12 / 10 s**.
  Si la transformada se desmaya o vuelve al Establo, la forma acaba.
- **Lo que gana:** tamaño **x1,5** (su caja de golpe también, si cabe: pegada a una pared no crece
  hasta tener sitio), daño **x1,6**, velocidad **x1,4** y aguante **x1,5** (los golpes que recibe se
  dividen). Transformarse no cura.
- **Su ataque por familia** (todos abren la herida):
  - **POUNCE** (las que caminan: Slime, Wall Creeper, Antlion Charger, Snow Flinx, Crab): en el suelo
    cerca de su presa, cada 50 ticks salta hacia ella y **al caer suelta una onda** (proyectil nuevo
    `PrimalPounceWave`, 72 px de radio, golpea una vez a cada enemigo con el daño de la forma).
  - **SWOOP** (las que vuelan: Demon Eye, los murciélagos, Hellbat, Vulture, Eater of Souls, Crimera):
    cada 70 ticks, si su presa está a menos de 420 px, se lanza **en línea recta** a 2,2 veces su
    velocidad durante 18 ticks, atravesándola.
  - **VOLLEY** (el Hornet): cada disparo es un **abanico de 5 aguijones**, cada uno con el daño de la
    forma.
  - **FRENZY** (el Shark): muerde **el doble de seguido** y sus heridas duran **el doble**.
- **El aspecto** (lo pidió el dueño): crece, lleva un **contorno brillante que late** del color de su
  especie (el dibujo pintado cuatro veces, desplazado, sin luz), su color **se tiñe** hacia ese tono,
  deja una **estela de imágenes**, suelta **motas** de su color y da **luz**. Al transformarse: un
  rugido, un destello, un anillo, chispas y el texto **"PRIMAL FORM!"**; al acabar, una nube. Cada
  especie tiene su color (`TameSpecies.AuraColor`); el Slime brilla con el suyo propio. Todo lo ven
  todos: el tiempo de forma viaja con la criatura (`SendExtraAI`).
- **Lo viejo se reparte así:** Wild Bond → se llena un 50 % más rápido; Feral Roar → se vacía un 40 %
  más lento; Savage Alpha → la forma dura 3 s más; Primal Instinct y la keystone Apex Alpha → la
  forma pega un 20 % más cada uno; Alpha Beast → la forma empuja el doble (+3 en vez de +1,5);
  Bloodhound se queda solo con su crítico. Los accesorios, la armadura Alphahide, el tónico y los
  escalones siguen usando los mismos ganchos: llenar más rápido, vaciar más lento y "la forma pega
  X % más" (ahora se **multiplica** sobre el x1,6, así que "+25 %" es un 25 % del golpe de la forma).
  Los números de ese equipo se revisan en el paso 7.
- **La barra:** una sola barra sobre tu cabeza (`BeastTamerUI`): **FEROCITY** mientras se llena;
  **PRIMAL FORM** con **READY** latiendo cuando está llena; "rest Ns" si la Q aún descansa; y durante la
  forma, el tiempo que queda en segundos. **No escribe la tecla** (lo prohíbe la regla de las barras:
  los jugadores la cambian). Antes salían **dos** barras de Ferocidad encimadas (la vieja de
  `BeastTamerUI` con "STABLE n" y la genérica de `SubclassResourceUI`); ahora solo esta.
- **Textos:** la ceremonia del Despertar (la línea del Beast Tamer y sus dos lecciones de escalón),
  la página del Alma, los nodos de la rama Beast, la keystone, el bono de Alphahide y los tooltips de
  Beastlord's Collar, Primal Totem, Eternal Crown y Covenant of the Host.
- **Pruebas:** `BeastTamingSourceSmokeTest`, nueva sección "Step 4: Ferocity and the PRIMAL FORM";
  `BeastTamerSourceSmokeTest`, `SubclassMechanicsSourceSmokeTest` y `SubclassResourceUISourceSmokeTest`
  ya no fijan el Rugido Primal.

### Paso 5: las criaturas de hardmode (2026-12-08, sin jugar)

El dueño: "haz todo el beast tamer ya luego lo pruebo"; la Wyvern de vanilla, a la fase 2. Las
cifras son provisionales (pasos 8 y 9). **Las de hoy están en la guía** (`beast-tamer-guide.md`, §10): desde la D-091 (2026-12-27)
Griffin, Manticore y Phoenix ocupan 2 huecos, y Hydra y Star Dragon 3, con el daño en proporción.

- **Solo el Beast Tamer** doma en hardmode (`TamerOnly`). El registro se arma al primer uso (ya
  conoce los NPC y disparos del mod) y solo crece: las ocho van detrás del Hellbat.

  | Especie | De dónde | Familia | Come | Huecos | Daño | Comidas | Techo | Lo suyo |
  |---|---|---|---|---|---|---|---|---|
  | Unicornio | vanilla, Hallow | camina | fruta | 1 | 28 | 4 | 15 | galopa (cuadros 9-15) |
  | Pigron | vanilla, cuevas de hielo (3 colores) | vuela | carne | 1 | 26 | 4 | 15 | |
  | Basilisco | vanilla, desierto | camina | carne | 1 | 30 | 4 | 15 | |
  | **Grifo** | nuevo, cielo del Hallow, al empezar hardmode | vuela | su manjar | 1 | 30 | 4 | 15 | forma: SKYFALL |
  | **Mantícora** | nueva, desierto, tras un mecánico | camina | su manjar | 1 | 40 | 5 | 20 | púas; forma: 5 en abanico; envenena |
  | **Fénix** | nuevo, Inframundo, tras un mecánico | vuela | su manjar | 1 | 38 | 5 | 20 | quema (Hellfire); renace; forma: anillo de 8 llamas |
  | **Hidra** | nueva, jungla, tras Plantera; mini-jefe | camina | su manjar | 2 | 90 | 6 | 25 | veneno (Venom); escupe; forma: 3 cabezas |
  | **Dragón estelar** | nuevo, espacio, tras Moon Lord | vuela | su manjar | 2 | 150 | 6 | 30 | estrellas; forma: cono de 7 |

> **Cambiado el 2026-12-26 (D-090):** las cinco tienen dibujo, vida y pelea nuevos; ver "Las bestias grandes" al final. Lo de abajo es
> como nacieron.

- **Las criaturas salvajes** (`Content/NPCs/Mythic`, base `MythicCreature`): aparecen para todos
  (`SpawnChance` por bioma y etapa; la Hidra y el Dragón, una a la vez) y sueltan su material
  (`Content/Items/Taming`: Griffin Feather, Manticore Spine, Phoenix Ember, Hydra Scale, Star
  Dragon Scale; el paso 7 hará equipo con ellos). Ninguna es jefe.

  | Criatura | Vida | Defensa | Daño | Cómo pelea |
  |---|---|---|---|---|
  | Grifo | 700 | 20 | 55 | da vueltas en lo alto a un lado, se lanza en picado, sube por el otro |
  | Mantícora | 1800 | 32 | 75 | la IA del Unicornio (carga) y cada 2,5 s tres púas envenenadas |
  | Fénix | 1500 | 26 | 70 | flota a un lado, tres llamas cada 100 ticks; la primera muerte renace con la mitad ("REBORN!") |
  | Hidra | 7000 | 40 | 95 | camina (IA de vanilla) y cada 1,5 s sus tres cabezas escupen veneno en arco |
  | Dragón estelar | 14000 | 60 | 150 | da vueltas amplias; luego se para y echa un chorro de estrellas |

  El servidor decide (estados, disparos); `NPC.ai` viaja con el NPC. Un disparo hostil lleva la
  mitad de lo que quita (vanilla lo dobla contra un jugador: `GetAttackDamage_ForProjectiles`).
- **Los disparos** (`Content/Projectiles/Mythic`, base `MythicShot`): uno por criatura, el mismo
  para la salvaje (`ai[0] = 1`: hostil) y la domada (`ai[0] = 0`: amigo, daño de invocación, "minion
  shot"; recuerda qué criatura lo disparó y su golpe hace lo de su mordida: veneno o fuego,
  experiencia y la herida de bestia).
- **Los manjares** (`MythicDelicacy`, en la olla, `TileID.CookingPots`): Griffin's (pescado
  cocinado, 6 polvo de hada, 2 almas de vuelo), Manticore's (pescado, 4 mandíbulas de hormiga león,
  alma de poder), Phoenix's (3 Fireblossom, 2 barras de piedra infernal, alma de terror), Hydra's
  (2 pescados, 2 barras de clorofita, 5 esporas), Star Dragon's (pescado, 5 estrellas caídas, 2
  barras de luminita). Ninguno es comida perfecta. `TameDiet` tiene un valor por manjar.
- **La domada** (`TamedCreatureMinion`): dispara su `Shot` cada `ShotTicks` (el Fénix, solo en la
  forma) con la mitad de su daño; en PRIMAL FORM, un abanico (`PrimalShots`, `PrimalSpread`; una
  vuelta entera = anillo) con la fuerza de la forma; el picado del Grifo acaba en **SKYFALL** (onda
  de 96 px); el Fénix **renace una vez por llamada** (`TamingRules.RebornLife`, 50 %); las cinco
  nuevas **cambian de dibujo** en la forma (`PrimalLook = 4`: los cuadros 4-7 de su hoja). Las de
  vanilla solo brillan, como las de antes del Muro.
- **El arte** (`tools/gen_mythics.ps1`, nuevo): las cinco hojas mirando a la izquierda (4 cuadros
  de moverse y 4 de la forma, con ojos que brillan, melena en llamas, corazón blanco, crestas rojas,
  una luz cian por la espalda), los cuatro disparos y los diez objetos.
- **Pruebas:** `BeastTamingSourceSmokeTest`, nueva sección "Step 5: hardmode"; la regla vieja "nadie
  es TamerOnly" pasa a "exactamente las ocho de hardmode". La tabla de contenido ya cuenta las
  criaturas nuevas (`gen_content_table.ps1` conoce `MythicCreature` y la carpeta `Taming`).

### Paso 6: la rama Beast (2026-12-08, sin jugar)

El dueño dejó el diseño en mis manos ("Decide tú"). Se escribe entera, como la de Fusion (D-052):
**19 nodos** en una sola cadena (x=40; costes 1,1,2,2,3,3,3,4,4,4,5,5,5,6,6,6,7,7,7; niveles 3 a
15) y la keystone **WILD HUNT** (coste 8). Cada tarjeta dice "+bono simple - Beast Tamer: giro".
El bono simple es para **cualquier Invocador** (`EterniaStatsPlayer`) y suma lo mismo que el de
Fusion (+40 % de daño de invocación, +12 % de velocidad de látigo, +10 % de alcance, +25 % de
empuje, +1 torreta, +5 de penetración, +6 de defensa, +60 de vida). El giro es solo del **Beast
Tamer** (`BeastTamerPlayer.ApplyBranch`, cada frame):

| # | Nodo | Bono simple | Giro del Beast Tamer |
|---|---|---|---|
| 1 | Scent of Blood | +4 % daño | la Ferocidad se llena un 25 % más rápido |
| 2 | Gentle Hand | +6 % vel. látigo | se rinde al 30 % de vida, no al 20 % |
| 3 | Growing Pack | +4 % daño | +1 hueco |
| 4 | Mending Lash | +10 % alcance | los látigos de domador curan x1,5 |
| 5 | Thick Hide | +5 % daño | las criaturas tienen un 15 % más de vida |
| 6 | Primal Might | +25 % empuje | la forma pega un 15 % más y empuja el doble |
| 7 | Patient Hunter | +1 torreta | rendida 45 s, no 30, y come el doble de rápido |
| 8 | Den of Many | +4 % daño | +1 hueco |
| 9 | Lingering Rage | +20 vida | la Ferocidad espera 10 s antes de bajar, y baja un 40 % más lento |
| 10 | Feast of Prey | +5 % daño | una presa que muere sangrando da 15, no 10 |
| 11 | Long Hunt | +6 % vel. látigo | la forma dura 3 s más |
| 12 | Deep Wounds | +5 penetración | cuentan 4 enemigos sangrando a la vez, no 3 |
| 13 | Great Pack | +4 % daño | +1 hueco |
| 14 | Will to Live | +6 defensa | una vez por llamada, el golpe que la desmayaría la deja a 1 de vida |
| 15 | Ironhide Form | +5 % daño | la forma recibe la mitad de cada golpe, no dos tercios |
| 16 | Seasoned Pack | +20 vida | las criaturas ganan experiencia un 50 % más rápido |
| 17 | Swift Return | +5 % daño | la Q descansa 4 s menos tras la forma |
| 18 | Boundless Pack | +4 % daño | +1 hueco |
| 19 | Alpha's Call | +20 vida | se transforma una criatura más (dos antes de Plantera, tres antes de Moon Lord) |
| K | **WILD HUNT** | (nada plano) | durante la forma las presas siguen llenando la Ferocidad; si está llena al acabar, la forma empieza otra vez sin descanso |

- **Huecos:** los cuatro (nodos 3, 8, 13, 18) son solo del Beast Tamer, como los de Fusion son del
  Advanced Summoner; con el de promover, cinco. Ya ningún nodo da huecos a cualquier Invocador.
- **Sin curas nuevas:** la regla 8 sigue (solo los látigos de domador y la comida); Mending Lash
  mejora la primera, y Will to Live no cura: aguanta.
- **Multijugador:** el servidor no conoce las pasivas. El latigazo que rinde manda en su paquete
  dos bits (Gentle Hand y Patient Hunter); el servidor comprueba la línea que le dicen y guarda
  `Patient` en el NPC (viaja en `SendExtraAI`, así todos ven la raya de tiempo larga).
- **WILD HUNT:** si la forma acaba porque la transformada se desmayó o volvió al Establo, no se
  repite. La barra dice "hunt N%" durante la forma. Al empezar otra vez: "THE HUNT GOES ON!".
- **Retirados con reembolso** (`RetiredPassives`): Wild Bond 1, Alpha Beast 1, Primal Instinct 2,
  Pack Leader 2, Savage Alpha 3, Feral Roar 3, Bloodhound 3, Apex Predator 4 y Apex Alpha 5; los 11
  nodos generados viejos ("Beast ...") se devuelven solos (1 punto cada uno).
- **Pruebas:** `BeastBranchSourceSmokeTest` (nueva) comprueba cada tarjeta contra su código, las
  cifras de las reglas, la keystone y los reembolsos.

### Paso 7: armaduras y accesorios (2026-12-08, sin jugar)

También en mis manos ("Decide tú"). Como las demás escaleras: las **piezas** dan poder de
Invocador a cualquiera (huecos y daño); solo el **bono de set** es del Beast Tamer y se corta si no
lo eres (`if (!tamer.IsActiveBeastTamer()) return;`). Cada set toca **una parte distinta** del
oficio:

| Set | Etapa (material) | Piezas | Bono de set (solo Beast Tamer) |
|---|---|---|---|
| **Wildstalker** (nuevo) | inicio de hardmode (cuero, Almas de la Noche, plumas de grifo) | def 6/9/7; +1 hueco +6 %, +1 hueco +8 %, +6 % vel. látigo +8 % mov. | **la sangre:** la Ferocidad se llena un 25 % más rápido, y cada presa que muere sangrando da 5 más |
| **Alphahide** (rehecho) | tras los mecánicos (clorofita, púas de mantícora) | def 10/14/10; +1 +8 %, +1 +14 %, +10 % vel. látigo +8 % mov. | **la manada:** tus criaturas tienen un 20 % más de vida, y tus látigos de domador curan un 30 % más |
| **Primeval** (nuevo) | tras Golem (caparazón de escarabajo, escamas de hidra, Almas de Poder) | def 11/15/11; +1 +12 %, +1 +14 %, +8 % daño +10 % mov. | **la forma:** +2 huecos, y PRIMAL FORM pega un 20 % más y dura 2 s más |

- El Alphahide de antes daba Ferocidad y forma a **cualquier** Invocador y se hacía con Madera
  Tenebrosa (de la Luna Calabaza, después de Plantera) en el escalón de los mecánicos.
- **Arte** (`gen_armor.ps1`): el Wildstalker es una capucha de piel de lobo con las **orejas** aún
  puestas (opción nueva `ears` de `deephood`), oliva, ojos rojos; el Primeval es el cráneo de bestia
  con **cornamenta** y la cuenca encendida en verde (opción nueva `antlers` de `beastskull`), jade.

**La familia de accesorios** (D-032; `Content/Items/PackFamily.cs`), espejo de la del Host:

```
Alpha's Fang -+- Beastlord's Collar -+
              +- Primal Totem -------+- Wildheart Mantle -+
Eternal Crown ------------------------------------------+- Covenant of the Wild
```

| Pieza | Etapa | Lo suyo | Lleva |
|---|---|---|---|
| Alpha's Fang | antes del Muro | la Ferocidad un 30 % más rápido, +5 % daño | — |
| Beastlord's Collar | hardmode (Emblema de Invocador) | +1 hueco, las criaturas +10 % de vida | el Colmillo |
| Primal Totem | hardmode (plumas de grifo) | +1 hueco, la forma pega un 10 % más | el Colmillo |
| Wildheart Mantle | tras Plantera (ectoplasma) | la Q descansa 2 s menos tras la forma | Collar + Totem (el Colmillo una vez) |
| Covenant of the Wild | Manipulador Antiguo (escamas del Dragón Estelar) | la forma dura 2 s más | el Manto + la Eternal Crown |

- Cada combinada da lo de sus partes en un solo hueco y no se pone junto a ellas. Los dos
  pactos (Host y Wild) llevan la Corona, así que **no se ponen juntos**; la Corona tampoco con
  ninguno de los dos.
- **Suelo de descanso:** por mucho que se recorte (Swift Return, el Manto), la Q descansa al menos
  5 s tras la forma (`PrimalFormRules.MinRestTicks`).
- Antes eran tres piezas sueltas sobre la misma barra (Colmillo 30 %, Collar 55 % y la mitad de
  bajada, Totem 25 % más fuerte). La bajada lenta ya es de Lingering Rage (D-019).
- **Pruebas:** `PackFamilySourceSmokeTest` (nueva); `ArmorSourceSmokeTest`,
  `SubclassArmorSourceSmokeTest` (escalera, puertas, bonos y recetas), `AccessorySourceSmokeTest` y
  `ArmorSpriteQualitySourceSmokeTest` (46 sets, 138 iconos) puestas al día.

### Paso 8: el balance contra vanilla (2026-12-08, sin jugar)

Se midió todo contra **vanilla 1.4.4.9** (cifras del propio `tModLoader.dll` con `tools/xnbdump`),
con la prueba nueva `tests/BeastDpsSourceSmokeTest.ps1`.

**Las especies.** Una criatura recién domada (calidad 0, nivel 1), por **hueco** y contra **un**
enemigo, pega entre **0,85 y 1 vez** la invocación vanilla de su etapa; las mismas parejas que las
legiones del Advanced Summoner, para que dos Invocadores de la misma etapa pesen igual. Cuenta: su
daño cada vez que toca (cada 20 ticks, su propio reloj: las dos pequeñas de un hueco pegan las dos)
o, el Avispón, cada vez que pica; más su disparo normal. No cuentan quemaduras, venenos, frío, la
herida de bestia ni PRIMAL FORM.

| Etapa (pareja vanilla, DPS por hueco) | Especies: daño antes → ahora (veces la pareja ahora) |
|---|---|
| Superficie (Finch Staff, 28) | Slime 5→4, Demon Eye 6→4, Cave Bat 5→4 (0,86); Vulture 10→9, Crab 9 (0,96) |
| Cuevas y biomas (Flinx Staff, 48) | Wall Creeper 10→15, Antlion Charger 11→15, Eater of Souls y Crimera 12→15 (0,94); Snow Flinx 5→7, Ice Bat 6→7, Jungle Bat 7 (0,88); Hornet 9→21 y pica cada 30 ticks, no 45 (0,88); Shark 22→30 (0,94) |
| Inframundo (Vampire Frog Staff, 66) | Hellbat 9→10 (0,91) |
| Inicio de hardmode (Spider Staff, 104) | Unicorn 28→32 (0,92), Pigron 26→31 (0,89), Basilisk 30→33 (0,95), Griffin 30→34 (0,98) |
| Tras un mecánico (Pirate Staff, 133) | Manticore 40→36 (0,93), Phoenix 38→40 (0,90) |
| Tras Plantera (Raven Staff, 330) | Hydra 90→170 (0,93) |
| Tras Moon Lord (1,2 x Raven, 396; provisional) | Star Dragon 150→210 (0,93) |

Antes: la superficie iba a 1,07-1,29x, las de cuevas a 0,63-0,88x, el Avispón a 0,25x, la Hidra a
0,49x y el Dragón estelar a 0,66x.

**Calidad y nivel, con tope:** calidad 100 = +15 % (igual que antes); el **nivel** ahora reparte
+15 % entre el 1 y el techo de su especie (`TamingRules.LevelShare`): un murciélago lo alcanza a
nivel 10, el Dragón estelar a nivel 30. Antes era +3 % por nivel (el Dragón a nivel 30, +87 %). Una
criatura perfecta en su techo: 1,3 veces su pareja como mucho (bajo el 1,7 de D-025). El Establo lo
explica así en su tooltip.

**Los látigos del Beast Tamer**, daño x golpes por segundo contra el látigo vanilla de su etapa
(Cool Whip 90 al inicio de hardmode, Durendal 118 tras los mecánicos, Dark Harvest 222 tras Plantera,
Kaleidoscope 360 como pareja provisional tras Moon Lord). Los de **combate** (abren la herida),
0,85-1x; los de **domador** (curan), 0,70-0,85x:

| Látigo | Tipo | Antes | Ahora |
|---|---|---|---|
| Beast Whip (promover) | domador | 30 / 26 (0,77) | igual |
| Beastcaller Whip (mithril) | domador | 52 / 26 (1,33) | **32** / 26 (0,82) |
| Feral Lash (barras sagradas) | combate | 68 / 24 (1,44) | **45** / 24 (0,95) |
| Savage Lash | combate | 84 / 22, solo clorofita: 1,94x Durendal (pasaba el tope) | **80** / 22 y **6 de ectoplasma**: tras Plantera (0,98) |
| Wildmend Lash | domador | 66 / 24, sin Plantera: 1,40x Durendal | igual, y **4 de ectoplasma** (0,74) |
| Alpha's Lash (luminita) | combate | 110 / 20 (0,92) | igual |

- La clorofita y las Frutas de Vida salen tras los mecánicos, no tras Plantera: por eso el
  ectoplasma (Mazmorra tras Plantera) en los dos látigos que ya se decían "post-Plantera".
- **No se tocaron** los látigos de antes del Muro, que son de cualquier Invocador (Leather 1,15x,
  Thorn 1,47x, Bloodfang 1,38x, Molten 1,35x de su pareja): están bajo el 1,7 de D-025 pero por
  encima de la ventana; queda para el dueño (`PENDIENTES_Y_RIESGOS.md`).

### Paso 9: la simulación (2026-12-09, sin jugar)

`tools/sim_beast_primal.ps1` pone la manada contra un jefe, tick a tick (60 por segundo), con las
reglas leídas del código: los golpes de cada criatura con su reloj, la herida que llena la
Ferocidad, la Q en cuanto la barra está llena, la forma con su ataque de familia y el descanso. Mide
**cuánto vale la Q**: el mismo equipo pulsándola o sin pulsarla nunca, en cinco etapas, igual que
las simulaciones de las demás subclases (Advanced Summoner +17/+44/+52/+51/+98 %, Gunslinger
+11/+16/+44/+50/+94 %, Archer +16/+30/+33/+79/+114 %).

| Etapa (la manada) | Antes | Ahora |
|---|---|---|
| Inicio de hardmode (7 huecos, Grifo líder) | +9 % | **+20 %** |
| Tras los mecánicos (9, Mantícora líder) | +13 % | **+16 %** |
| Tras Plantera (5 Hidras, se transforman dos) | +67 % | **+51 %** |
| Contra Moon Lord (6 Hidras y una Mantícora) | +67 % | **+49 %** |
| Tras Moon Lord (7 Dragones estelares y una Mantícora, todos) | +291 % | **+111 %** |

**Qué fallaba:** la forma era x1,6 en todos los escalones. Con una sola criatura de siete o nueve,
apenas se notaba; con toda la manada y el equipo encima ("la forma pega X % más"), casi
cuadruplicaba. Y el abanico primal de las criaturas mitológicas disparaba cada tiro con la fuerza de
la forma: una Hidra primal valía cuatro Hidras, un Dragón estelar seis.

**Lo que cambió:**

- **Cuantas menos se transforman, más fuerte cada una:** la líder sola **x1,8**; las dos de Plantera
  **x1,4** cada una (x2,5 y x1,8 hasta la D-091, cuando las bestias grandes pasaron a ocupar y pegar por dos); toda la manada de Moon Lord **x1,1** cada una (`PrimalFormRules.DamageMult(tier)`).
  El equipo y los escalones siguen multiplicando encima.
- **El abanico primal dispara tiros normales** (la Mantícora, el Fénix, la Hidra, el Dragón estelar y
  la VOLLEY del Avispón): el abanico es el regalo de la forma; su cuerpo lleva la fuerza.
- **La WILD HUNT sigue una sola vez** (`WildHuntChains = 1`): la segunda forma acaba con su descanso.
  Sin tope, en una pelea con presas muriendo alrededor la manada quedaba primal el **98-99 %** del
  tiempo; ahora el **88-89 %** (sin la keystone, 78-79 %). Contra un jefe solo no hace nada: durante
  la forma no muere ninguna presa. Es la keystone de las multitudes y de los jefes con esbirros.
- **Primeval + Covenant + Long Hunt** (la pregunta del paso 7): la forma dura 23 s y la Q descansa 5;
  con un jefe solo, la manada está primal el 68 % de la pelea. Con el resto ajustado, entra (+111 %).
- **La vida:** pegada todo el rato al jefe de su etapa, la líder se desmayaba en **8-15 s** (3-6 s en
  Expert), y el látigo de domador apenas alcanzaba. Ahora, tras un golpe, una criatura no puede
  recibir otro durante **1 s** (era 40 ticks, como el jugador; pero el jugador esquiva y la criatura
  pelea pegada): aguanta **12-22 s** (5-9 s en Expert) y el látigo de domador cura más de lo que
  recibe en clásico (en Expert, en tres de las cuatro etapas medidas).

**Lo que la simulación supone** (lo ve mejor el juego): cuántos tiros de un abanico dan a un jefe
(3 de 5 de la Mantícora, 2 del anillo del Fénix, los 3 de la Hidra, 5 de 7 del Dragón); el salto del
POUNCE (48 ticks); que una criatura toca al jefe todo el rato (en el juego, menos: un jefe vuela y
embiste); la mitad de los latigazos pasan por encima de una criatura; tu vida, 500; Expert duplica el
golpe de un cuerpo (regla del modo de juego, no releída del DLL). El golpe de los jefes de vanilla
sale de `tools/xnbdump --npcstats` (opción nueva).

### Paso 10: la guía y terminada (2026-12-09, sin jugar)

- **La guía** `docs/beast-tamer-guide.md` y su traducción `docs/en/beast-tamer-guide.md` (18
  secciones, 98 filas de tabla cada una): domar, el Establo, la vida, la Ferocidad, PRIMAL FORM, los
  tres escalones, las 23 criaturas, la rama, las armaduras, la familia de la Manada, los látigos, el
  bucle, los errores comunes y la progresión jefe a jefe. Cada cifra se comprobó en el código al
  escribirla. Enlazadas en el `README.md` y en `ModMetadataSourceSmokeTest`.
- **Terminada:** "Beast Tamer" entra en `ReleaseState.FinishedSubclasses` (once subclases). Las
  descripciones lo pasan a READY (y lo sacan de IN PROGRESS) y su CHANGELOG dice "eleven subclasses
  ready"; `ReleaseStateSourceSmokeTest` ya cuenta hasta TWELVE.
- **Arreglos que salieron al escribir la guía:**
  - El **Alpha's Lash** (el último látigo de combate) no abría la herida de bestia, aunque el diseño
    dice que los látigos de combate la abren. Ahora la abre con su duración más larga (8 s,
    `PrimalFormRules.WoundMaxTicks`), como el Bloodfang (5 s), el Feral (6 s) y el Savage (7 s).
  - La ceremonia del Despertar decía "your tamer whips make foes bleed": son los **de combate**
    (los de domador curan y no abren herida). Corregido ahí y en dos comentarios.
- **Para el anuncio:** la guía inglesa espera el sí del dueño para publicarse en #guides
  (`tools/discord.ps1`).

## Las bestias grandes (D-090, 2026-12-26, sin jugar)

**El arte.** Cada bestia es un dibujo articulado en `tools/beasts/<bestia>.js` (`draw(pose)`: la misma pintura, repintada en cada
postura, nunca píxeles girados). `node tools/gen_beasts.js` escribe:

- `Content/NPCs/Mythic/<Bestia>.png`, la salvaje (también la PRIMAL FORM), y `<Bestia>_Tamed.png`, la que te sigue, de algo más de la
  mitad;
- `BeastSheets.cs` (no se toca a mano): de cada hoja, el alto del cuadro, la fila del suelo, el cuerpo que golpea y los puntos de donde
  salen los disparos (el pico, el aguijón, cada boca de la Hidra).

Diez cuadros mirando a la izquierda (`BeastSheet`): 0-5 se mueve, 6 se recoge (la señal), 7-8 ataca, 9 rendida. `gen_mythics.ps1` ya solo
dibuja los disparos, los materiales y los manjares.

**La salvaje** (`MythicCreature`): cuatro actos, `ai[0] = acto + 10 x ataque`, `ai[1] = reloj`. Los cambia solo el servidor (`Begin`).

| Bestia | Vida (antes) | Ronda / avisa / ataca / descansa (ticks) | Ataques |
|---|---|---|---|
| Griffin | 1200 (700) | 130 / 34 / 36 / 40 | picado; a media vida, dos |
| Manticore | 2800 (1800) | 100 / 40 / 24 o el salto / 34 | por turnos: 3 o 5 púas, salto |
| Phoenix | 1800 (1500) | 80 / 36 / 26 o 44 / 30 | abanico; cada tercera, cruza y llueve fuego |
| Hydra | 9000 (7000) | 90 / 44 / 35 / 44 | las cabezas, una tras otra; cada tercera, si estás cerca, embiste |
| Star Dragon | 18000 (14000) | 160 / 44 / 50 o 32 / 40 | por turnos: chorro, cometa; a media vida, dos cometas |

Con menos vida de la que rinde el látigo (`Tired`): x0,65 de velocidad y los tiempos de rondar, avisar y descansar, x1,5. Fuera del ataque,
tocarla quita 0,6. El daño y la defensa no cambian. La Mantícora y la Hidra andan con un cuerpo de pies de 52 x 60: suben escalones, saltan
y, si se atascan, atraviesan la pared.

**La domada** (`TamedCreatureMinion`): la hoja pequeña, y la salvaje en la PRIMAL FORM (ya no crece un 50 %: crece hasta su tamaño real).
Enseña la señal antes de disparar, los cuadros de ataque al golpear, y sus disparos salen de la boca o del aguijón. Los huecos y el daño, igual.

**Banco del motor:** `BeastWhip|Beast Tamer|0|900|hunt` suelta a las cinco sobre el jugador (enteras, al 40 % y al 15 %) y dice cada acto,
lo que dispararon y cuántas veces te dieron.
