# Guía del Elementalista (Elementalist)

Guía completa para jugar al Elementalista de cero, como si vieras un vídeo de cómo se juega.
Todos los números salen del código a fecha de esta guía; si el balance se ajusta, revísalos.

> Estado al 01-10-2026: **TERMINADO (llega en la 0.8)**, rehecho idea por idea por el dueño y con la
> infusión equilibrada en peleas simuladas; lo que haya que arreglar lo dirán quienes lo jueguen. El
> Elementalista tiene **UN solo elemento** ahora, de cuatro —Fuego, Agua, Viento o Tierra— y **lo
> elige el árbol**: la cadena de la rama Elemental en la que más inviertes es tu elemento. Ya no hay
> cambio de elemento. Su habilidad ya no es un Ultimate: cada hechizo llena tu **ENLACE ELEMENTAL**,
> y lleno, la Q **INFUNDE tus misiles** durante 8 s —los de cualquier arma mágica pasan a ser de tu
> elemento, más grandes, más fuertes y cada uno a su manera— y **despierta tus bastones
> elementales**. Tu maestría crece en horas, y la keystone es **AVATAR**. (Hasta la 0.7 recorría
> cinco elementos con una tecla, su habilidad era un Ultimate en área y su keystone, CATACLYSM.)

---

## 1. Qué eres

El Elementalista es el Mago de **un solo elemento, dominado por completo**: Fuego, Agua, Viento o
Tierra. Tu elemento cambia **todas** tus armas mágicas, y cada hechizo llena el Enlace que las
infunde. Tu identidad es:
**alimentar la cadena de tu elemento → lanzarlo con cualquier arma mágica → el Enlace se llena →
INFUNDIR tus misiles con la Q → ocho segundos de misiles de tu elemento → aprovechar lo que deja.**

- **Tu elemento** (§4) es la cadena de la rama Elemental que más alimentaste. Cambia cada arma
  mágica, vanilla o del mod: el **Fuego** pega más y quema (el elemento contra jefes), el **Agua**
  empapa, ralentiza y congela y te mantiene con vida, el **Viento** es más barato, más rápido y
  atraviesa, la **Tierra** te acoraza y revienta roca sobre los enemigos más cercanos a cada golpe.
- **El Enlace Elemental** (0 a 100, §5): cada hechizo que cuesta maná lo llena, con cualquier arma
  mágica, y sube la **maestría** de tu elemento: cuanto más tiempo sostienes tu elemento, más fuerte
  es tu infusión.
- **La Q, con el Enlace lleno, INFUNDE tus misiles** (§5): durante 8 s cada misil que lanzas es de
  tu elemento —el **INFERNO** explota, la **MAREJADA** congela y te cura, el **CYCLONE** persigue,
  el **EARTHQUAKE** se astilla— y pega más fuerte. Tus **bastones elementales despiertan** (§9),
  cada uno a su manera.
- Al promover ganas además **+15 % de daño mágico** y **+20 de maná máximo** fijos.
- Lo verás todo: sobre tu cabeza está **la gema de tu elemento**; arriba el elemento y su maestría
  (`FIRE  Lv.3`), abajo **el Enlace** en su color —o, durante la infusión, el tiempo que le queda— y
  lo que el elemento le hace a tus hechizos (`+12% MAGIC  BURNS`; infundido, `+30%  MISSILES
  EXPLODE`), y encima **LINK READY**, la infusión con su tiempo o el **SURGE**. Al infundir, la
  pantalla se tiñe de su color y sale su nombre con tu maestría; tus misiles brillan y dejan una
  estela de su elemento. En multijugador los demás ven tu infusión y tus misiles infundidos.

## 2. Cómo te conviertes en Elementalista

**Antes de hardmode NO eres Elementalista** — eres un Mago base. Te conviertes al **matar el Muro
de Carne con nivel 20**, y la subclase la decide tu **afinidad más alta** entre las del Mago (**Elemental**,
Curse, Infinity, Shadow, Arcane).

- Para salir Elementalista, tu **afinidad Elemental** debe ser la mayor.
- La subes gastando puntos de pasiva en la **rama Elemental** del árbol del Mago.
- **Tu elemento es la cadena que más alimentas** (Kindling para el Fuego, Ripple para el Agua,
  Zephyr para el Viento, Stone Skin para la Tierra, y los nodos encima de cada uno). Un empate se
  lo lleva la cadena que compraste primero; sin ninguna, es Fuego.
- Antes del Muro, habla con el **Eternal → "Read my soul"**: te dice hacia qué subclase vas **y qué
  elemento te responde**.
- Para cambiar de elemento después: el **Soul Reforge** te devuelve los puntos; compra otra cadena.

> **Durante todo pre-hardmode: sube la rama Elemental, y primero la cadena de tu elemento.** Es lo
> que garantiza salir Elementalista, y ya trabaja antes de la promoción: los primeros nodos de cada
> cadena dan daño mágico (o defensa) a cualquier Mago, y la afinidad da **+0,18 % de daño mágico por
> punto** (hasta +18 %). Lo que la promoción añade es tu elemento, el Enlace, la infusión y la otra
> mitad de cada nodo.

## 3. ⚙️ Configuración obligatoria (no te la saltes)

tModLoader **no asigna las teclas automáticamente**. Ve a `Esc → Controles` y revisa:

- **"Class Skill"** — la infusión. Si está en blanco, asígnale una tecla (la Q, por ejemplo). Sin
  esto, la infusión no sale nunca y parece rota. *(Es el error #1 de todo el mundo.)*
- **"Change Note / Element"** cambiaba de elemento hasta la 0.7: el Elementalista ya no la usa.

El Ultimate tenía una tecla propia (**Z**, "Elemental Ultimate") hasta el 24-09-2026, y la infusión
ocupó su lugar el 01-10-2026: **es tu Class Skill**, la misma tecla que usa toda subclase.

La tecla **P** abre tu menú (Soul / Stats / Passives / Codex en pestañas).

## 4. Los cuatro elementos — qué hace el tuyo

Ya promovido, tu elemento se aplica a **todo** lo que lances con un arma mágica:

| Elemento | En ti | En cada golpe | Sus nodos |
|---|---|---|---|
| **Fuego** | +12 % daño mágico | quema **4 s**; +15 % de daño a lo que ya arde | Ember Fury (quema 6 s), Pyromancer (+30 % a lo que arde), Wildfire (un enemigo que muere ardiendo prende a todos los que estén a 8 casillas) |
| **Agua** | +1 de vida por segundo con un arma mágica en la mano | **empapa** (Wet 5 s), Frostburn 3 s y **un frío que ralentiza de verdad** 2 s (los enemigos menores se mueven un 40 % menos, los jefes un 15 %); uno de cada 8 golpes **congela** a un enemigo menor 0,75 s | Undertow (55 % / 20 %), Frozen Tide (congela uno de cada 4), Tidecaller (+2 de vida por segundo) |
| **Viento** | −15 % coste de maná, +15 % velocidad de lanzamiento, +10 % de movimiento, proyectiles un 25 % más rápidos | **+1 de penetración** | Gale Force (+2), Tempest Winds (proyectiles un 40 % más rápidos), Eye of the Storm (+10 % de lanzamiento) |
| **Tierra** | +12 defensa y sin retroceso con un arma mágica en la mano | una **ráfaga de roca**: la mitad del golpe a los **3 enemigos más cercanos** a 6 casillas | Tremor (7,5 casillas), Tectonic (casi 9), Mountain Heart (10 % menos daño recibido, 5 enemigos) |

Los jefes **nunca se congelan**: un congelamiento en un jefe es un frío profundo.

La ráfaga de la Tierra golpeaba a **todo** enemigo a su alcance hasta la 0.7: en una manada, o en
los segmentos de un gusano, valía varias veces cualquier otro elemento. Ahora golpea a los tres más
cercanos.

**El SURGE** (con el nodo **Elemental Surge**): al apagarse tu infusión deja **+20 % de daño mágico
durante 5 s**. El equipo y los niveles lo alargan (§6, §10).

## 5. La Q — el Enlace Elemental, la maestría y la INFUSIÓN

**El Enlace Elemental** (0 a 100):

| Qué | Cuánto |
|---|---|
| Cada hechizo que cuesta maná (cualquier arma mágica) | **lo que tarda en lanzarse**: 10 s lanzando lo llenan, sea cual sea el bastón (3,7 por hechizo con uno de 22 ticks, 3 con uno de 18) |
| Primordial Tide / set Attuner / la familia de accesorios | cada hechizo lo llena un **25 % / 25 % / 10 %** más |
| Set Attuner | además, **+1 por segundo** solo |
| Mientras corre la infusión | **no se llena**: la siguiente se gana después |
| Tras una infusión | vuelve a 0 (el set Quintessence deja 20) |
| Al morir | se vacía |

Lanzando sin parar, 10 segundos lo llenan (menos con el equipo y el árbol); lleno, tu elemento gira a tu
alrededor y suena una campanilla. Las armas que no gastan maná (las de maldición gastan Energía)
**no lo llenan**.

**La maestría:** cada hechizo que lanzas cuenta para tu elemento. El nivel L pide **50 × L × (L − 1)**
lanzamientos: 100 para el nivel 2, 300 para el 3, 1.000 para el 5, **4.500 para el 10** — horas de
juego, no minutos (hasta la 0.7 eran 50 lanzamientos por nivel). Elemental Flux la hace crecer un
50 % más rápido, y el equipo más (§10). Cada nivel pasado el primero hace tu infusión un **5 %** más
fuerte (×1,45 en el 10): cuanto más tiempo sostienes tu elemento, más pega.

**La INFUSIÓN** (Q con el Enlace lleno): durante **8 s** (10 desde Plantera, 12 desde Moon Lord:
§6), **cada misil que lanzas** —con cualquier arma mágica, vanilla o del mod— lleva tu elemento:
brilla, deja estela, cambia de forma y **pega más**: un **30 %** el Fuego y la Tierra, un **20 %** el
Agua, un **10 %** el Viento (que además te hace lanzar más rápido); un 5 % más de eso por cada nivel
de maestría, ×1,5 desde Plantera y ×2 desde Moon Lord. La tecla **descansa 1 s** y el Enlace se gasta. Y cada elemento lo hace a su
manera:

| Elemento | Infusión | Sus misiles | Además | Sus nodos |
|---|---|---|---|---|
| Fuego | **INFERNO** | +30 %, un 30 % más grandes, envueltos en fuego | cada golpe **explota**: **la mitad del golpe** a todo enemigo a **4 casillas** (que además arde), y el blanco arde con **Hellfire 3 s** | Pyromancer: la explosión se lleva el 65 % |
| Agua | **MAREJADA** (TIDAL WAVE) | +20 %, un 15 % más grandes, atraviesan **2 enemigos más** | uno de cada **3** golpes **congela** a un enemigo menor 1 s; cada golpe **te cura un 1 % de tu vida** (tres veces por segundo como mucho) | Frozen Tide: congela uno de cada 2; Tidecaller: cura el doble |
| Viento | **CYCLONE** | +10 %, un **60 % más rápidos**, **persiguen** al enemigo más cercano a 25 casillas, atraviesan **3 más** | tú lanzas un **25 % más rápido** | Tempest Winds: persiguen desde 35 casillas; Eye of the Storm: un 10 % más de lanzamiento |
| Tierra | **EARTHQUAKE** | +30 %, un **40 % más grandes**, empujan el doble | rompen la armadura (**Ichor 5 s**) y **se astillan**: **un tercio del golpe** a los **3 enemigos más cercanos** a 5 casillas; tú, **+10 de defensa** | Tectonic: 5 astillas; Mountain Heart: 5 de defensa más |

La penetración se suma a la que ya tiene el misil (los que atraviesan sin límite siguen igual). El
CYCLONE no tuerce los misiles que guías con el cursor ni los que sostienes (rayos, prismas).

Siempre te avisa qué pasa:
- `LINK 64/100` → te falta Enlace
- `ON COOLDOWN` → la tecla está descansando
- `INFERNO 5.2 s` (o la que sea) → ya corre una infusión, y eso le queda
- `INFERNO` (o la que sea) → ¡infundido! Al acabar sale `INFUSION FADES`.

El Ultimate tenía daño fijo; **la infusión multiplica lo que ya pegan tus misiles**, así que todo lo
que sube tus hechizos (Power, el daño mágico, el crítico) la sube también, y la explosión del
Inferno y las astillas del Terremoto son parte del golpe que diste. El set Quintessence y el
Primordial Covenant hacen que la infusión sume un **25 % más** cada uno (el +30 % del Fuego pasa a
+37,5 %, y a +45 % con los dos); el Nexus y el Covenant la alargan un 20 %.

**AVATAR** (la keystone, §7): tu infusión **dura un cuarto más** (10 s; 12,5 y 15 con los niveles) y
**el efecto de su elemento se duplica** —no el daño extra de los misiles, sino lo que hace su
elemento—:
- **Fuego**: la explosión se lleva **el golpe entero**.
- **Agua**: congela **dos de cada tres** (con Frozen Tide, todos), y cura **el doble**.
- **Viento**: **6 enemigos más** atravesados (la prisa del CYCLONE no se duplica).
- **Tierra**: **6 astillas** (10 con Tectonic) y **+20 de defensa**.

Se nota en el cuerpo: tu silueta se ilumina, y al infundir sale **AVATAR OF FIRE** (o el tuyo).

## 6. Los 3 niveles de tu mecánica (crecen con el mundo)

| Nivel | Se desbloquea | Daño de la infusión | Duración | Surge |
|---|---|---|---|---|
| **Despierta** | Muro de Carne | ×1 | 8 s | — |
| **Profunda** | Plantera | **×1,5** | **10 s** | **+1 s** |
| **Perfecta** | Moon Lord | **×2** | **12 s** | **+2 s** |

Los niveles **no llenan el Enlace más rápido**: alargan y refuerzan la infusión. (Hasta el balance
del 01-10-2026 lo llenaban un 20 % y un 40 % más rápido, y al final del juego la infusión estaba
encendida casi toda la pelea.)

> 🔔 **Cómo te enteras:** al morir Plantera (y luego Moon Lord), unos dos segundos después se
> repite la ceremonia del Despertar con el rótulo **YOUR MECHANIC DEEPENS** y la línea de lo que
> ganó la infusión; el chat lo repite. Sale una sola vez por personaje y por nivel.

## 7. El árbol de pasivas (rama Elemental)

La rama es un **abanico**: Elemental Flux la abre, y de ahí salen **cuatro cadenas de cuatro**, una
por elemento, lado a lado (cada nodo solo necesita el de abajo en **su** elemento). **La cadena que
más alimentas es tu elemento.** **Elemental Surge** las une pidiendo **una sola corona cualquiera**
(el cuarto nodo de una cadena): termina tu elemento y sigue. Todos los nodos dan su parte de Mago
normal; lo del elemento y la infusión es del Elementalista promovido.

| Nodo | Coste | Qué hace |
|---|---|---|
| Elemental Flux | 2 | +4 % daño mágico · la maestría de tu elemento crece un 50 % más rápido |
| Kindling (Fuego) | 1 | +6 % daño mágico · hace del Fuego tu elemento si es la cadena que más alimentas |
| Ripple (Agua) | 1 | +6 % daño mágico · lo mismo, para el Agua |
| Zephyr (Viento) | 1 | +5 % daño mágico · −5 % coste de maná · lo mismo, para el Viento |
| Stone Skin (Tierra) | 1 | +5 defensa · lo mismo, para la Tierra |
| Ember Fury | 2 | +8 % daño mágico · el Fuego quema 6 s, no 4 |
| Undertow | 2 | +10 % crítico mágico · el frío del Agua ralentiza más (55 % / 20 %) |
| Gale Force | 2 | −10 % coste de maná · el Viento da +2 de penetración |
| Tremor | 2 | +8 % daño mágico · la ráfaga de la Tierra llega a 7,5 casillas |
| **Pyromancer** | 3 | +10 % daño mágico · +30 % a lo que arde · **la explosión del INFERNO se lleva el 65 % del golpe**, no la mitad |
| **Frozen Tide** | 3 | +8 % daño mágico · el Agua congela uno de cada 4 golpes · **la MAREJADA, uno de cada 2** |
| **Tempest Winds** | 3 | +12 % daño mágico · proyectiles un 40 % más rápidos · **los misiles del CYCLONE persiguen desde 35 casillas**, no 25 |
| **Tectonic** | 3 | +8 defensa, +10 % daño mágico · la ráfaga a casi 9 casillas · **el EARTHQUAKE se astilla en 5**, no 3 |
| **Wildfire** | 4 | +8 % daño mágico · **un enemigo que muere ardiendo prende a todos los que estén a 8 casillas** |
| **Tidecaller** | 4 | +8 % daño mágico · +2 de vida por segundo · **la MAREJADA cura el doble** |
| **Eye of the Storm** | 4 | +8 % crítico mágico · +10 % de lanzamiento · **y un 10 % más durante el CYCLONE** |
| **Mountain Heart** | 4 | +6 defensa · **10 % menos daño recibido** con un arma mágica en la mano · la ráfaga llega a 5 enemigos · **el EARTHQUAKE da 5 de defensa más** |
| Elemental Surge | 4 | +6 % daño mágico · al apagarse tu infusión deja el SURGE: +20 % daño mágico 5 s |
| **Primordial Tide** | 5 | +8 % daño mágico · **cada hechizo llena el Enlace un 25 % más** |
| **Avatar** (keystone) | 6 | tu infusión **dura un cuarto más y el efecto de su elemento se duplica** (§5) |

Toda la rama cuesta **57 puntos**; el camino más corto a AVATAR (Flux, tu cadena, Elemental Surge,
Primordial Tide y la keystone) cuesta **27**.

**Orden sugerido:** antes del Muro, Flux y **los primeros nodos de tu elemento** (deciden tu
elemento, y son daño o defensa para cualquier Mago); luego tu cadena hasta su corona (su infusión
crece con ella), **Elemental Surge**, **Primordial Tide** (más infusiones) y la keystone al final.
Las otras cadenas solo dan su parte de Mago normal — y si una supera a la tuya, pasa a ser tu
elemento. (Si tenías compradas las cadenas del Rayo o del Hielo, Momentum Shift, Grand Attunement o
Cataclysm, al cargar la partida se te devuelven sus puntos.)

## 8. Stats — qué subir

**Afinidad Elemental primero** (define la subclase y da daño mágico). Después **Power** (+0,25 % de
daño de todo por punto: multiplica tus hechizos, **y con ellos la infusión**, que multiplica lo que
ya pegan), **Focus** (+3 de maná por punto y +1 de regeneración cada dos: más maná es más hechizos
seguidos —la infusión se aprovecha lanzando sin parar— y cada hechizo es Enlace), **Precision**
(+0,1 % de crítico por punto) y **Vitality** (+3 de vida y +0,05 % de reducción de daño por punto).

## 9. Armas por etapa — el arsenal elemental

Un bastón para cada etapa, más la recompensa de promoción. **Cualquier Mago** puede usarlos. Cada
uno dice en su tooltip **su ELEMENTO** —lo que hace cada golpe, para cualquiera: el Fuego quema, el
Agua empapa con Frostburn y ralentiza, el Viento atraviesa uno más, la Tierra revienta un cuarto del
golpe sobre los 3 enemigos más cercanos—, **su FIRMA** y **qué hace DESPIERTO**: mientras corre la
infusión de un Elementalista, cada bastón despierta a su manera. Si eres Elementalista, tu elemento
se suma encima.

(Los números, las recetas y lo que hace cada una salen del juego, de la 0.12. **Izquierdo** y
**derecho** son los clics; **mantén**, dejar el clic apretado.)

| Cuándo | Arma | Daño | Qué hace | Cómo se consigue |
|---|---|---|---|---|
| Desde el principio | **Apprentice Wand** | 8 · 4 de maná | **Mantén el izquierdo** y dibuja una línea en el aire: el hechizo la recorre | 10 Wood |
| Desde el principio | **Ember Spark** | 12 · 6 de maná | **Izquierdo:** Fuego: haz clic y el polvo que colgaste estalla. **Derecho:** Cuelga hasta 4 nubes de polvo de brasa | 15 Torch + 10 Wood |
| Desde el principio | **Gale Scepter** | 19 · 7 de maná | Viento: una hoja que rebota y te lanza a TI al otro lado | 25 Cloud + 10 Wood |
| Desde el principio | **Boreal Staff** | 21 · 6 de maná | **Mantén el izquierdo:** Hasta 6 lanzas de hielo detrás de ti; suelta y salen. Agua | Cofres de las cuevas de hielo |
| Desde el principio | **Granite Core** | 26 · 8 de maná | **Izquierdo:** Tierra: hasta 5 piedras giran a tu alrededor y paran disparos pequeños. **Derecho:** Lánzalas todas | Cae de enemigos de granito (8.3%) |
| Desde el principio | **Spark Rod** | 14 · 7 de maná | Fuego: petardos que rebotan y se encienden entre ellos | Cae de King Slime (50%) |
| Bioma maligno, jungla e Inframundo | **Magma Tome** | 46 · 9 de maná | Fuego: lava en arco que corre por el suelo | **Ember Spark** + 1 Wand of Sparking/Frosting + 12 Hellstone Bar |
| Tras Skeletron | **Elemental Sage Scepter** | 31 · 10 de maná | **Izquierdo:** Dos elementos distintos en un enemigo REACCIONAN. **Derecho:** Lanza los cuatro a la vez | Cae de Skeletron (50%) |
| Inicio del hardmode | **Storm Orb** | 58 · 11 de maná | **Izquierdo:** Viento: una nube lanza rayos y se carga. **Derecho:** Un gran rayo que salta | **Gale Scepter** + 1 Thunder Zapper/Nimbus Rod + 6 Adamantite/Titanium Bar + 8 Soul of Light |
| Inicio del hardmode | **Elemental Apprentice Staff** | 66 · 8 de maná | Tu elemento, como una bola que vuelve: batéala y la tercera estalla | Tu regalo al despertar |
| Inicio del hardmode | **Hurricane Staff** | 73 · 12 de maná | **Mantén el izquierdo:** Un tornado sigue tu cursor; suelta y estalla. Viento | Cae de Pirate Captain (33.3%) |
| Inicio del hardmode | **Phoenix Staff** | 75 · 10 de maná | **Mantén el izquierdo:** Guías un ave de fuego; deja un huevo y vuelve a nacer. Fuego | **Magma Tome** + 1 Flower of Fire/Flamelash + 6 Mythril/Orichalcum Bar |
| Inicio del hardmode | **Glacial Scepter** | 82 · 11 de maná | **Izquierdo:** Agua: un cristal de invierno. **Derecho:** Un muro de hielo; rómpelo y sale volando en pedazos | 1 Ice Rod + 8 Adamantite/Titanium Bar |
| Tras Golem | **Grimoire of the Four Elements** | 95 · 14 de maná | **Izquierdo:** Cuatro sellos sobre tu cabeza: su ORDEN decide el quinto hechizo. **Derecho:** Pasa la página | **Phoenix Staff** + **Glacial Scepter** + **Storm Orb** + **Hurricane Staff** + **Seismic Scepter** |
| Tras Golem | **Seismic Scepter** | 136 · 12 de maná | **Mantén el izquierdo:** Algo cava hasta tu cursor; suelta y sale una corona de roca. Tierra | Cae de Golem (50%) |
| Tras Golem | **Cataclysm Staff** | 190 · 14 de maná | **Mantén el izquierdo:** Se abre un círculo en el cielo; suelta y cae un cometa de tu elemento | Cae de Nebula Pillar (50%) |
| Tras el Moon Lord | **Heart of Gaia** | 156 · 16 de maná | **Izquierdo:** Tu elemento; cada hechizo hace crecer el árbol. **Derecho:** Planta el Árbol del Mundo | **Grimoire of the Four Elements** + 1 Nebula Arcanum + 15 Luminite Bar |

**Los bastones de varios elementos** (el de promoción, el Sage, el Cataclysm y el Heart of Gaia)
usan tu elemento si eres Elementalista, y los cuatro por turno para cualquier otro. Todos rinden
entre **0,85x y 1x** el daño por segundo del arma vanilla de su etapa.

> **Contra qué jefe rinde cada arma lo dice el Códice:** en la pestaña **BY RARITY** de cada
> jefe, la columna **TIME** es cuánto tardaría el arma que llevas en la mano en matarlo.

## 10. Armadura y accesorios

**Armaduras:** una escalera: cada set tuyo **se hace con el anterior**. Las piezas sirven a
cualquier Mago; el bono de las tres, desde el segundo set, solo funciona siendo Elementalista. Los
seis de los metales del mod (Soulstone, Animite, Revenite, Wraithite, Aetherium y Nullsteel) sirven
a **cualquier clase**:

| Cuándo | Set | Defensa | Las piezas | Con las tres | De qué se hace |
|---|---|---|---|---|---|
| Desde el principio | **Soulstone** | 10 | +2% de crítico / +2% de daño / +5% de velocidad al moverte | +6% de daño para la clase de tu Alma | 33 Soulstone Bar |
| Desde el principio | **Animite** | 16 | +4% de crítico / +4% de daño / +8% de velocidad al moverte | +10% de daño para la clase de tu Alma y +2 de defensa | el set Soulstone + 27 Animite Bar |
| Bioma maligno, jungla e Inframundo | **Emberweave** | 14 | +6% de crítico mágico y +40 de maná máximo / +8% de daño mágico y +40 de maná máximo / +40 de maná máximo y +8% de velocidad al moverte | -14% de coste de maná, y el maná vuelve mucho más rápido | 36 Jungle Spores + 10 Stinger + 4 Vine |
| Bioma maligno, jungla e Inframundo | **Revenite** | 22 | +6% de crítico / +6% de daño / +10% de velocidad al moverte | +14% de daño y +5% de crítico para la clase de tu Alma, y +4 de defensa | el set Animite + 33 Revenite Bar |
| Inicio del hardmode | **Attuner's** | 27 | +6% de daño mágico y +20 de maná máximo / +8% de daño mágico y -6% de coste de maná / +4% de crítico mágico y +6% de velocidad al moverte | Cada hechizo llena tu Enlace un 25% más, y el Enlace sube 1 por segundo solo | el set Emberweave + 25 Adamantite/Titanium Bar + 20 Soul of Light |
| Inicio del hardmode | **Wraithite** | 36 | +6% de crítico / +7% de daño / +3% de crítico y +10% de velocidad al moverte | +16% de daño para la clase de tu Alma y +4 de defensa | 48 Wraithite Bar |
| Inicio del hardmode | **Aetherium** | 46 | +8% de crítico / +9% de daño / +4% de daño y +12% de velocidad al moverte | +22% de daño y +6% de crítico para la clase de tu Alma, y +6 de defensa | el set Wraithite + 33 Aetherium Bar |
| Tras los jefes mecánicos | **Prismatic** | 33 | +8% de crítico mágico y +60 de maná máximo / +14% de daño mágico y +60 de maná máximo / -10% de coste de maná y +8% de velocidad al moverte | La maestría de tu elemento crece el doble de rápido, y el Surge que deja tu infusión dura 3 s más | el set Attuner's + 31 Hallowed Bar + 26 Soul of Light |
| Tras los jefes mecánicos | **Nullsteel** | 58 | +10% de crítico / +12% de daño / +5% de daño y +14% de velocidad al moverte | +30% de daño y +10% de crítico para la clase de tu Alma, y +8 de defensa | el set Aetherium + 40 Nullsteel Bar |
| Tras Plantera | **Quintessence** | 43 | +12% de daño mágico y +6% de crítico mágico / +14% de daño mágico y +40 de maná máximo / +8% de crítico mágico y +10% de velocidad al moverte | Tus proyectiles infundidos pegan un 25% más, la infusión dura un 15% más y deja 20 de Enlace | el set Prismatic + 21 Spectre Bar + 21 Nullsteel Bar + 20 Soul of Sight |

**Accesorios — la familia de los elementos:** se funden, y la pieza fundida da lo de sus partes en
**un solo hueco** más su propio regalo (y no se lleva junto a lo que absorbió). La tabla acaba con
los que sirven a toda tu clase:

```
Attunement Charm ─┬─ Elemental Prism ──────┐
                  └─ Primal Convergence ───┴─ Elemental Nexus ─┐
Eternal Grimoire ──────────────────────────────────────────────┴─ Primordial Covenant
```

| Accesorio | Qué hace | De qué se hace |
|---|---|---|
| **Attunement Charm** | +5% de daño mágico. Elementalist: cada hechizo llena tu Enlace un 10% más | 1 Band of Starpower + 10 Fallen Star |
| **Elemental Prism** | +9% de daño mágico. Elementalist: la maestría de tu elemento crece la mitad más rápido, y cada hechizo llena tu Enlace un 10% más | **Attunement Charm** + 1 Sorcerer Emblem + 10 Soul of Light |
| **Primal Convergence** | +12% de daño mágico y +40 de maná máximo. Elementalist: el Surge que deja tu infusión dura 4 s más, y cada hechizo llena tu Enlace un 10% más | **Attunement Charm** + 1 Mana Flower + 10 Soul of Sight |
| **Elemental Nexus** | +16% de daño mágico y +40 de maná máximo. Elementalist: la maestría de tu elemento crece la mitad más rápido y cada Surge dura 4 s más; cada hechizo llena tu Enlace un 10% más. Tu infusión dura un 20% más | **Elemental Prism** + **Primal Convergence** + 10 Ectoplasm |
| **Primordial Covenant** | +30% de daño mágico y +100 de maná máximo. Elementalist: la maestría de tu elemento crece un 75% más rápido y cada Surge dura 6 s más; cada hechizo llena tu Enlace un 10% más; tu infusión dura un 20% más y sus proyectiles pegan un 25% más | **Elemental Nexus** + **Eternal Grimoire** + 8 Luminite Bar |
| **Soul of Ember** | Para cualquier Mago. +6% de daño mágico, +40 de maná, y el maná vuelve más rápido | 12 Fallen Star + 8 Silver/Tungsten Bar, o lo vende el Eterno |
| **Crown Shard** | Para cualquier Mago. +6% de daño mágico, +4% de crítico mágico. Cuando te golpean, su runa despierta: durante 3 s tus hechizos cuestan la mitad | Cae de Prototype-01 (siempre) |
| **Eternal Grimoire** | La pieza final del Mago: sirve a todas sus mecánicas a la vez (elementos, Corrupción, el peaje de los no muertos y el pozo, que pesa un 5% más). Con el Infinity Loop, la Ruinstone o el Elemental Nexus forja un pacto | **Soul of Ember** + 1 Avenger Emblem + 12 Luminite Bar |
| **Inkwell of Stars** | Para cualquier Mago. +4% de crítico mágico, +20 de maná. Un enemigo que muere por tu magia devuelve 20 de maná, una vez por segundo como mucho | 1 Black Ink + 8 Fallen Star + 8 Revenite Bar |
| **Leyline Lantern** | Para cualquier Mago. +10% de daño y +4% de crítico mágico, +40 de maná. Lo mismo que el Inkwell; y si te quedas quieto un segundo encuentras la línea ley: +10% de daño mágico y el maná vuelve mucho más rápido hasta que te muevas | **Inkwell of Stars** + 1 Sorcerer Emblem + 12 Crystal Shard + 8 Soul of Light |
| **Starfall Astrolabe** | Para cualquier Mago. +10% de daño y +6% de crítico mágico, +60 de maná. Lo mismo que la Lantern, y cada 120 de maná o de Energía Maldita que gastas cae una estrella sobre el último enemigo que tocaste, con el 12% de los hechizos que la alimentaron | **Leyline Lantern** + 6 Beetle Husk + 8 Ectoplasm |
| **Vellum Wings** | Para cualquier Mago. Vuelo y caída lenta. Cuando se acaba el vuelo, sigue pulsando Saltar: beben tu maná 1 segundo más | 20 Soul of Flight + 1 Spell Tome + 10 Crystal Shard |
| **Starwritten Wings** | Para cualquier Mago. Vuelo y caída lenta. Cuando se acaba el vuelo, sigue pulsando Saltar: beben tu maná 2 segundos más | **Vellum Wings** + 15 Fallen Star + 8 Ectoplasm |
| **Winged Terraspark Boots** | Las Terraspark Boots y el par de alas que quieras (de Terraria, de Eternia o de otro mod) en un solo hueco: hacen todo lo de las dos y se ven tus alas. Júntalas con otro par para cambiarlas: te devuelven las que tenían | 1 Terraspark Boots + 1 any wings + 5 Soul of Might + 5 Soul of Sight + 5 Soul of Fright |
| **Fourfold Wings** | Cuatro alas, una de cada Alma. Hacen lo de las cuatro: el picado (170 de daño en 11 casillas), 2 s más de vuelo con maná, quedarte quieto en el aire, +10% de crítico a distancia en el aire y más vuelo por cada hueco de invocación | **Meteorfall Wings** + 8 Refined Prototype Core + 10 Luminite Bar + 20 Soul of Flight |

**Vanilla que cuenta:** todo el daño mágico y de "todo" (Sorcerer / Celestial Emblem, Avenger /
Destroyer Emblem, pociones de Magic Power), el crítico mágico, y **el maná** (Mana Flower, Magic /
Celestial Cuffs, pociones de Mana Regeneration): más maná es más hechizos, y cada hechizo es Enlace.

## 11. 🔁 El bucle de combate

**El ritmo:** lanza en tu elemento → el Enlace se llena → **Q cuando haya a quién** → ocho segundos
lanzando sin parar: cada misil es de tu elemento y tus bastones despiertan → al apagarse, el Surge
→ vuelve a llenarlo.

**Qué elemento, para qué jugador:**
- **Fuego** para los jefes: +12 % y +15 % a lo que arde en cada hechizo, y su INFERNO hace que cada
  misil explote sobre lo que hay alrededor. Con Wildfire, una manada en llamas se vuelve una cadena
  de incendios.
- **Agua** para controlar y aguantar: ralentiza todo lo que golpeas y congela a los menores, te
  regeneras, y su MAREJADA atraviesa filas, congela uno de cada tres y te cura con cada golpe.
- **Viento** para la economía y las filas: maná barato, lanzar rápido, correr más, y hechizos que
  atraviesan; su CYCLONE hace que tus misiles persigan solos y que lances un 25 % más rápido: el
  elemento del que menos apunta.
- **Tierra** para aguantar y contra manadas: +12 defensa, sin retroceso, 10 % menos daño con
  Mountain Heart, y la ráfaga sobre los más cercanos; su EARTHQUAKE pega un 30 % más, les rompe la
  armadura (Ichor) y se astilla sobre los de al lado.

**Contra un jefe:** el Fuego está hecho para eso — quema, pega más a lo que arde, y el INFERNO
revienta también a las partes y los esbirros de alrededor. El EARTHQUAKE de la Tierra pega lo
mismo que el INFERNO (+30 %) y abre la ventana con Ichor; la MAREJADA del Agua te mantiene de pie.
**Guarda la infusión para la ventana de daño**: son ocho segundos lanzando sin parar. **Desde
Plantera** pega ×1,5 y dura 10 s; **desde Moon Lord** ×2 y 12 s.

**Contra hordas:** el INFERNO estalla entre ellos, el EARTHQUAKE se astilla, el CYCLONE los
persigue, la MAREJADA los atraviesa y los congela.

**Cuándo NO infundir:** sin nadie delante, o con el jefe invulnerable: la infusión dura lo que dura,
lances o no, y el Enlace no se llena mientras corre.

> 📋 **Al morir el jefe**, el medidor de daño crece con la tarjeta **YOUR FIGHT**: golpes
> recibidos, daño recibido y muertes.

## 12. Errores comunes

- ❌ **La Q no hace nada** → la tecla está sin asignar (§3), o te falta Enlace (`LINK 64/100`), o
  descansa (`ON COOLDOWN`), o ya corre una infusión (te dice cuánto le queda).
- ❌ **Busco la Z** → ya no existe: la infusión es tu Class Skill.
- ❌ **No puedo cambiar de elemento** → desde la 0.8 no hay cambio: tu elemento es la cadena que más
  alimentaste. El Soul Reforge te devuelve los puntos para elegir otra.
- ❌ **El Enlace no sube** → solo lo llenan los hechizos que **cuestan maná** (las armas de maldición
  gastan Energía), y **no sube mientras corre la infusión**.
- ❌ **Mi maestría sube lento** → es a propósito: el nivel 10 pide 4.500 lanzamientos. Elemental
  Flux, el Prism y el set Prismatic la aceleran.
- ❌ **Mis misiles no persiguen** → el CYCLONE no tuerce los que guías con el cursor ni los que
  sostienes, y solo persigue a 25 casillas (35 con Tempest Winds).
- ❌ **El Agua no congela al jefe** → los jefes nunca se congelan: se enfrían (15 %, 20 % con
  Undertow).
- ❌ **Morí con el Enlace lleno** → al morir se vacía, y la infusión se apaga. Úsalo antes.

---

## 13. Progresión por jefe — PRE-HARDMODE

> ⚠️ **Antes del Muro NO eres Elementalista todavía** — eres un Mago base. No tienes elemento,
> Enlace ni infusión. Pero **los bastones elementales ya son tuyos** (cada uno con su elemento) y
> **la rama Elemental también**: sus primeros nodos son daño mágico y defensa para cualquier Mago, y
> la cadena que alimentes decide tu elemento. Tu objetivo pre-HM: **subir afinidad Elemental** para
> salir Elementalista, empezando por la cadena de tu elemento.

| Jefe | Armas | Armadura | Accesorios | Cómo |
|---|---|---|---|---|
| **King Slime** | Apprentice Wand (8), Ember Spark (12) | Soulstone (10) | Soul of Ember, Hermes Boots, Cloud in a Bottle | Súbete a una plataforma y dispárale hacia abajo |
| **Eye of Cthulhu** | Gale Scepter (19), Spark Rod (14) | Animite (16) | Soul of Ember, Band of Starpower | Dispara mientras flota y corre de lado cuando embiste |
| **Eater / Brain** | Boreal Staff (21), Granite Core (26) | Emberweave (14) | Attunement Charm, Band of Regeneration | Devorador: dispara a lo largo de su cuerpo. Cerebro: primero los Creepers |
| **Queen Bee** | Magma Tome (46), Granite Core (26) | Emberweave (14) | Attunement Charm, Mana Flower | Esquiva sus embestidas arriba y abajo, y dispara mientras flota |
| **Skeletron** | Magma Tome (46), Granite Core (26) | Emberweave (14) | Attunement Charm, Mana Flower, Obsidian Skull | Primero las manos, luego la cabeza. Acaba antes del amanecer |
| **Deerclops** | Elemental Sage Scepter (31), Magma Tome (46) | Emberweave (14) | Attunement Charm, Mana Flower, Obsidian Shield | No corras lejos: lejos de todos no se le puede hacer daño |
| **Prototype-01** | Elemental Sage Scepter (31), Magma Tome (46) | Emberweave (14) | Attunement Charm, Mana Flower, Lightning Boots | Copia TU clase. Sus ataques van en orden y luego descansa con el núcleo al aire: dispárale ahí |
| **Wall of Flesh** | Elemental Sage Scepter (31), Magma Tome (46) | Emberweave (14) | Attunement Charm, Crown Shard, Magic Power and Mana Regeneration Potions | Un puente largo por el Inframundo; apunta a los ojos |

**Cómo llamar a Prototype-01:** con el **Corrupted Soul Core**. Lo vende el Eterno por 3 de oro en
cuanto llevas un Alma de clase, o se fabrica en un yunque (2 Ancient Battery + 6 Energy Crystal + 10
Damaged Circuit). Es **cuatro jefes en uno**: toma la forma de TU Alma, así que a ti te sale con una
corona y hechizos, como un Mago. Sus ataques van siempre **en el mismo orden** y al final descansa
**con el núcleo al aire**: ese es tu momento.

**Lo que suelta:** Prototype Core, Soul Alloy, el Soulforged Sabre, el accesorio de su forma (para
ti, **Crown Shard**) y el **Prototype Learning Module**, que da **+5 % de experiencia para siempre**
(uno por personaje).

> ✨ **Al matar el Muro con nivel 20 te conviertes en Elementalista** y recibes el **Elemental Apprentice Staff
> (66 / 20 t, 8 de maná)**, que dispara tu elemento. Aquí empiezan tu elemento, el Enlace, la
> infusión y la otra mitad de los nodos.

---

## 14. Progresión por jefe — HARDMODE

> Ahora SÍ eres Elementalista: tienes tu elemento, el Enlace y la infusión. Los desbloqueos de tu
> mecánica: **Profunda al matar Plantera** (la infusión ×1,5 y 10 s),
> **Perfecta al matar Moon Lord** (×2 y 12 s). **Regla de oro:** lanza en tu elemento, e infunde
> donde cuente.

| Jefe | Armas | Armadura | Accesorios | Cómo |
|---|---|---|---|---|
| **Queen Slime** | Elemental Apprentice Staff (66), Storm Orb (58) | Attuner's (27) | Elemental Prism, Wings, Sorcerer Emblem | Ten una plataforma por encima de ella; a media vida vuela |
| **The Twins** | Phoenix Staff (75), Hurricane Staff (73) | Attuner's (27) | Elemental Prism, Wings, Sorcerer Emblem | De uno en uno: primero Retinazer, que nunca deja de disparar |
| **The Destroyer** | Glacial Scepter (82), Phoenix Staff (75) | Attuner's (27) | Elemental Prism, Celestial Cuffs | Lo que atraviesa le da a muchos segmentos. Sus sondas sueltan corazones |
| **Skeletron Prime** | Glacial Scepter (82), Phoenix Staff (75) | Prismatic (33) | Elemental Prism, Primal Convergence, Celestial Cuffs, Sorcerer Emblem | Ve a la cabeza, los brazos pueden esperar. Solo de noche |
| **Prototype-02** | Glacial Scepter (82), Hurricane Staff (73) | Prismatic (33) | Elemental Prism, Primal Convergence, Celestial Emblem | Se despierta con el Awakened Soul Core, cuando han caído los 3 jefes mecánicos |
| **Plantera** | Phoenix Staff (75), Glacial Scepter (82) | Prismatic (33) | Elemental Prism, Primal Convergence, Celestial Emblem, Charm of Myths | Cava una arena ancha en la jungla subterránea antes de romper el bulbo |
| **Golem** | Glacial Scepter (82), Phoenix Staff (75) | Quintessence (43) | Elemental Nexus, Celestial Emblem, Ankh Shield | Casi no se mueve: aléjate de sus puños |
| **Duke Fishron / Empress of Light** | Seismic Scepter (136), Grimoire of the Four Elements (95) | Quintessence (43) | Elemental Nexus, Celestial Stone, Master Ninja Gear | Duque: en la playa, corre en círculos. Emperatriz: solo de noche |
| **Lunatic Cultist + Pillars** | Grimoire of the Four Elements (95), Seismic Scepter (136) | Quintessence (43) | Elemental Nexus, Celestial Shell, Celestial Emblem | Nunca les des a sus copias. Luego los 4 Pilares: mata a sus ejércitos para bajar los escudos |
| **Moon Lord** | Cataclysm Staff (190), Grimoire of the Four Elements (95) | Quintessence (43) | Elemental Nexus, Celestial Shell, Ankh Shield | Dale a cada ojo mientras está abierto: las manos, la cabeza y luego el núcleo |
| **After the Moon Lord** | Heart of Gaia (156), Cataclysm Staff (190) | Quintessence (43) | Eternal Grimoire, Primordial Covenant | La Luminite y los fragmentos de los Pilares hacen tus últimas piezas |

**Cómo llamar a Prototype-02:** con el **Awakened Soul Core**. En hardmode lo vende el Eterno por 12
de oro, o se fabrica con 6 Prototype Core + 3 Soul of Might + 3 Soul of Sight + 3 Soul of Fright.
Suelta el Refined Prototype Core y el Soulforged Greatsaber.

> ✨ **Contra jefes multi-parte (Gemelos, Destructor, Moon Lord):** la explosión del INFERNO y las
> astillas del EARTHQUAKE saltan a las partes de al lado, y los misiles del CYCLONE las persiguen.
