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
- **"Change Note / Element"** cambiaba de elemento hasta la 0.7: el Elementalista ya no la usa (es
  la tecla de nota del Virtuoso).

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

Quince bastones, uno por etapa, más la recompensa de promoción. **Cualquier Mago** puede usarlos.
**Cada uno es único**: dispara **su propio proyectil** —una brasa, una chispa, un pegote de magma,
un ave de fuego, un cristal, un glaciar, una cuchilla de aire, un orbe de tormenta, un remolino,
una roca, una lanza de piedra— y tiene **su FIRMA**, lo que hace distinto. Los de varios elementos
toman **la forma de tu elemento**: el bastón de promoción dispara dardos, el Sage orbes, el Grimorio
los glifos alquímicos de los elementos, el Cataclysm cometas y el Heart of Gaia corazones del mundo.
Cada uno imprime en su tooltip **su ELEMENTO** —lo que hace cada golpe, para cualquiera: el Fuego
quema, el Agua empapa con Frostburn y un frío que ralentiza, el Viento atraviesa uno más, la Tierra
revienta un cuarto del golpe sobre los 3 enemigos más cercanos—, **su FIRMA** y **qué hace
DESPIERTO**: mientras corre la infusión de un Elementalista, cada bastón despierta a su manera y su
proyectil brilla con un halo de su elemento. Si eres Elementalista, tu elemento se suma encima.

**El balance (01-10-2026):** todos rinden entre **0,85x y 1x** el daño por segundo del arma vanilla
de su etapa, contando lo que su firma suma sobre un solo enemigo. Iban de 0,38x (el bastón de
promoción) a 1x: subieron el bastón de promoción (28 → 66), el Magma Tome (39 → 46), el Phoenix
(61 → 75), el Glacial (68 → 82), el Seismic (88 → 136), el Cataclysm (114 → 190) y el Heart of Gaia
(131 → 156); el Spark Rod bajó a 13, porque su destello suma un 20 %.

| Etapa | Bastón (cómo se consigue) | Daño · maná · ritmo | Elemento | Firma | Despierto |
|---|---|---|---|---|---|
| Inicio | **Ember Spark** (15 antorchas + 10 madera, mesa) | 12 · 6 · 24 t | Fuego | **Cinders**: una brasa que va soltando brasas encendidas al volar, un quinto del golpe cada una | **3 brasas** por lanzamiento, al 60 % cada una |
| Hielo | **Boreal Staff** (en la mitad de los cofres de hielo) | 21 · 6 · 26 t | Agua | **Shards**: el cristal se rompe en **2 esquirlas** que siguen volando, un cuarto del golpe cada una | se rompe en **4 carámbanos**, al 30 % cada uno |
| King Slime | **Spark Rod** (1 de cada 2 King Slime) | 13 · 7 · 18 t | Fuego | **Flashpoint**: una chispa muy rápida; **cada tercera** que golpea estalla por un 60 % más | la chispa además **salta a otro enemigo** |
| Nubes | **Gale Scepter** (25 nubes + 10 madera, yunque) | 19 · 7 · 22 t | Viento | **Carom**: una cuchilla de aire que **rebota** en paredes y suelos, dos veces | **2 cuchillas de aire**, al 60 % cada una |
| Granito | **Granite Core** (1 de cada 12 elementales / golems de granito) | 26 · 8 · 30 t | Tierra | **Boulder**: una roca de granito lanzada en arco que **rueda** por el suelo y atraviesa 3 enemigos | una roca **el doble de grande** que atraviesa **6** |
| Infierno | **Magma Tome** (15 infernal + 10 obsidiana, yunque) | 46 · 9 · 28 t | Fuego | **Hellfire**: un pegote de magma; su fuego es Hellfire | su Hellfire **se extiende** a todo enemigo a 5 casillas |
| Skeletron | **Elemental Sage Scepter** (1 de cada 2 Skeletron) | 38 · 10 · 24 t | los cuatro, por turno | **Lore**: un orbe de tu elemento con la firma del **primer bastón** de ese elemento (las brasas, las esquirlas, el rebote o la roca) | **dos elementos** a la vez, el tuyo y el siguiente, al 60 % |
| Promoción | **Elemental Apprentice Staff** (recompensa del Muro) | 66 · 8 · 20 t | tu elemento | **Apprentice**: un dardo de tu elemento; cada uno que golpea **llena tu Enlace en 1** (no durante la infusión) | **dos rayos** a la vez, al 60 % |
| Primeras barras | **Phoenix Staff** (12 mitrilo / oricalco + 10 infernal) | 75 · 10 · 22 t | Fuego | **Phoenix**: un ave de fuego que estalla en llamas, un tercio del golpe a los **5 enemigos más cercanos** a 5 casillas | el estallido **el doble de ancho** (10 casillas), por **dos tercios** del golpe, a 8 |
| Adamantita | **Glacial Scepter** (12 adamantita / titanio + 25 bloques de hielo) | 82 · 11 · 24 t | Agua | **Glacier**: un gran cristal; uno de cada 5 golpes congela a un menor 1,5 s | un cristal **el doble de grande**, y **cada golpe** congela a un menor |
| Adamantita | **Storm Orb** (12 adamantita / titanio + 8 almas de luz) | 58 · 11 · 16 t | Viento | **Ricochet**: un orbe de tormenta que salta al siguiente enemigo, dos veces | salta **cinco veces** |
| Piratas | **Hurricane Staff** (1 de cada 3 Capitanes Pirata / Holandés Errante) | 73 · 12 · 20 t | Viento | **Squall**: un remolino que atraviesa cinco enemigos y los lanza lejos | atraviesa **diez** y los lanza **el doble de lejos** |
| Golem | **Seismic Scepter** (1 de cada 2 Golem) | 136 · 12 · 28 t | Tierra | **Aftershock**: una lanza de roca; la ráfaga el doble de ancha (6 casillas) y por la mitad del golpe, sobre los **5 más cercanos** | la réplica a **9 casillas**, por **3/4** del golpe, sobre 8 |
| Los cinco bastones | **Grimoire of the Four Elements** (los cinco bastones de hardmode, yunque de mitrilo) | 95 · 14 · 22 t | los cuatro | **Fourfold**: el glifo de tu elemento; cada cuarto hechizo suelta los cuatro a la vez, al 40 % | los cuatro elementos **cada segundo hechizo** |
| Pilar Nebulosa | **Cataclysm Staff** (1 de cada 2 Pilar Nebulosa) | 190 · 14 · 20 t | los cuatro | **Attuned**: un cometa de tu elemento con la firma del **bastón de hardmode** de ese elemento | cada cometa lleva esa firma **despierta** |
| Moon Lord | **Heart of Gaia** (el Grimorio + 15 luminita + 8 fragmentos de nebulosa, Manipulador Antiguo) | 156 · 16 · 18 t | los cuatro | **Worldheart**: un corazón del mundo; attuned, y fourfold con la firma de cada uno | sus firmas despiertas, y los cuatro elementos **cada segundo hechizo** |

Los tiempos son ticks por lanzamiento (60 = 1 s). **Los bastones de varios elementos** disparan tu
elemento si eres Elementalista, y cada uno de los cuatro por turno para cualquier otro. (Hasta la
0.7 el Spark Rod y el Storm Orb eran del Rayo, el Boreal Staff y el Glacial Scepter del Hielo, y el
Grimorio era "of the Five Elements"; hasta el 01-10-2026 todos disparaban la misma bolita y siete
no tenían firma.)

> **Contra qué jefe rinde cada arma lo dice el Códice:** en la pestaña **BY RARITY** de cada
> jefe, la columna **TIME** es cuánto tardaría el arma que llevas en la mano en matarlo.

## 10. Armadura y accesorios

- **Pre-HM:** el set de Mago del mod es **Emberweave** (−14 % coste de maná y mucha regeneración),
  o vanilla de mago (Jungle, Meteor).
- **Hardmode — la escalera del Elementalista (tres sets):** cada uno toca **una parte distinta del
  bucle**, y el bonus de set solo funciona si eres Elementalista (las piezas dan poder de Mago a
  cualquiera).
  1. **Attuner** (10/14/12 Adamantita o Titanio + 6/8/6 Almas de Luz; 27 def, rareza rosa) — *el
     Enlace*: cada hechizo lo llena un **25 % más** y se llena **1 por segundo** solo. Un
     **turbante** marfil con una piedra celeste en la frente y una pluma, sobre una túnica ocre.
     Desde que entras a Hardmode.
  2. **Prismatic** (12/18/14 barras sagradas + 8/10/8 Almas de Luz; 33 def, rareza morada clara) —
     *la maestría*: la maestría de tu elemento crece **el doble de rápido** y el Surge que deja tu
     infusión dura **3 s más**. La capucha ancha y pálida. Tras un mecánico.
  3. **Quintessence** (8/12/10 barras espectrales + 8/12/10 Nullsteel + 6/8/6 Almas de Vista; 43 def,
     rareza cian) — *la infusión*: tus misiles infundidos pegan un **25 % más**, la infusión dura un
     **15 % más** y **deja 20 de Enlace**. Una **corona de oro con cuatro cristales**, uno por
     elemento, sobre una túnica zafiro y una capa de oro. La definitiva pre-Moon Lord.
- **Accesorios — la familia de los elementos (se funde en uno):**

  ```
  Attunement Charm ─┬─ Elemental Prism ──────┐
                    └─ Primal Convergence ───┴─ Elemental Nexus ─┐
  Eternal Grimoire ──────────────────────────────────────────────┴─ Primordial Covenant
  ```

  - **Attunement Charm** (Band of Starpower —o Panic Necklace en un mundo carmesí— + 10 estrellas
    caídas, yunque): **+5 % daño mágico** a cualquier Mago; ya promovido, cada hechizo llena el
    Enlace un 10 % más. **Funciona pre-HM.**
  - **Elemental Prism** (Charm + Emblema de Hechicero + 10 Almas de Luz) — *la maestría*: lo del
    Charm, +9 % magia en total, y tu maestría crece **un 50 % más rápido**.
  - **Primal Convergence** (Charm + Mana Flower + 10 Almas de Vista) — *el Surge*: lo del Charm, +12 %
    magia en total, +40 maná y **el Surge 4 s más**.
  - **Elemental Nexus** (Prism + Convergence + 10 ectoplasma; post-Plantera): **los dos en un hueco**
    (el Charm contado una vez) y lo suyo: **la infusión dura un 20 % más**.
  - **Eternal Grimoire** (capstone del Mago, post-Moon Lord): +14 % magia, +60 maná, y sirve a las
    cuatro mecánicas del Mago — a ti, una maestría un 25 % más rápida y 2 s más de Surge.
  - **Primordial Covenant** (Nexus + Eternal Grimoire + 8 barras lunares, Manipulador Antiguo):
    **toda la familia y el capstone en un dedo** — +30 % magia, +100 maná, todo lo anterior (la
    maestría un 75 % más rápida), los regalos del Grimorio a los otros Magos, y lo suyo: **tus
    misiles infundidos pegan un 25 % más**. No se pone junto a los otros dos pactos (Boundless
    Covenant, Covenant of Ruin): los tres llevan el Grimorio.
  - **Regla:** una pieza combinada **no se puede equipar junto a las piezas que absorbió**.
- **Vanilla que cuenta:** todo el daño mágico y de "todo" (Sorcerer / Celestial Emblem, Avenger /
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

| Jefe | Arma | Armadura | Accesorios |
|---|---|---|---|
| **King Slime** | **Ember Spark** (antorchas + madera) o el Apprentice Wand del Eternal | Vanilla / mineral del mod | Hermes Boots, Cloud in a Bottle |
| **Eye of Cthulhu** | Ember Spark → **Spark Rod** (King Slime) o **Gale Scepter** (nubes) | Vanilla | Band of Starpower / Panic Necklace → **Attunement Charm** (+ 10 estrellas) |
| **Eater / Brain** | Spark Rod / Gale Scepter; **Boreal Staff** si abres cofres de hielo | Vanilla / Jungle | Attunement Charm |
| **Queen Bee** | Gale Scepter (atraviesa sus abejas); **Granite Core** si bajas al granito | **Emberweave** (para el maná) | Attunement Charm, Mana Flower |
| **Skeletron** | **Magma Tome** (infernal + obsidiana) | Emberweave | Attunement Charm, Obsidian Skull |
| **Deerclops** | Magma Tome / **Elemental Sage Scepter** (Skeletron, 1 de cada 2) | Emberweave | Attunement Charm |
| **Prototype-01** (jefe del mod) | Elemental Sage Scepter | Emberweave | Attunement Charm, Mana Flower, botas + globo |
| **Wall of Flesh** | Elemental Sage Scepter (los cuatro por turno) o Magma Tome | Emberweave | Attunement Charm, pociones de Magic Power |

**Cómo invocar a Prototype-01:** el **Corrupted Soul Core** — se lo compras al Eternal por 3 de oro
en cuanto llevas un Soul de clase, o lo crafteas en un yunque con 2 Ancient Battery + 6 Energy
Crystal + 10 Damaged Circuit. Es el cierre de pre-hardmode.

> ✨ **Al matar el Muro con nivel 20 te conviertes en Elementalista** y recibes el **Elemental Apprentice Staff
> (66 / 20 t, 8 de maná)**, que dispara tu elemento. Aquí empiezan tu elemento, el Enlace, la
> infusión y la otra mitad de los nodos.

---

## 14. Progresión por jefe — HARDMODE

> Ahora SÍ eres Elementalista: tienes tu elemento, el Enlace y la infusión. Los desbloqueos de tu
> mecánica: **Profunda al matar Plantera** (la infusión ×1,5 y 10 s),
> **Perfecta al matar Moon Lord** (×2 y 12 s). **Regla de oro:** lanza en tu elemento, e infunde
> donde cuente.

| Jefe | Arma | Armadura | Accesorios clave |
|---|---|---|---|
| **Queen Slime** | Elemental Apprentice Staff → **Phoenix Staff** (mitrilo + infernal) | **Attuner** (Adamantita / Titanio + almas de luz): el Enlace se llena antes | Attunement Charm → **Elemental Prism** (Charm + Emblema de Hechicero) |
| **Los Gemelos** | Phoenix Staff: estalla entre los dos | Attuner | Elemental Prism |
| **The Destroyer** | **Storm Orb** (adamantita + almas de luz): salta entre sus segmentos, cinco veces infundido | Attuner | Elemental Prism |
| **Skeletron Prime** | **Glacial Scepter** (adamantita + hielo): congela lo que suelta | Attuner → **Prismatic** (sagradas + almas de luz) | Prism, **Primal Convergence** (Charm + Mana Flower) |
| **Prototype-02** (jefe del mod) | Storm Orb / Glacial Scepter | Prismatic | Prism / Convergence |
| **Plantera** 🔓 Profunda | Storm Orb / Phoenix Staff: sus garfios y sus tentáculos | Prismatic | Con ectoplasma, **Elemental Nexus** (Prism + Convergence): los dos en un hueco y la infusión más larga |
| **Golem** | Glacial / Storm → tras él, **Seismic Scepter** (1 de cada 2) | Prismatic → **Quintessence** (espectral + Nullsteel + almas de vista): la infusión más fuerte y más larga | Elemental Nexus |
| **Duke Fishron** | Seismic Scepter / **Hurricane Staff** (piratas) | Quintessence | Nexus. El INFERNO contra él; el CYCLONE persigue a sus Sharkrons |
| **Empress of Light** | **Grimoire of the Four Elements** (los cinco bastones de hardmode) | Quintessence | Nexus, Celestial Emblem |
| **Lunatic Cultist** | Grimoire of the Four Elements | Quintessence | Nexus |
| **Pilares** | Grimoire → **Cataclysm Staff** (Pilar Nebulosa, 1 de cada 2) | Quintessence | Nexus |
| **Moon Lord** 🔓 Perfecta | Cataclysm Staff → tras él, **Heart of Gaia** | Quintessence | **Eternal Grimoire** → con el Nexus y 8 barras lunares, **Primordial Covenant**: toda la familia en un hueco |

**Cómo invocar a Prototype-02:** el **Awakened Soul Core** — 6 Prototype Core (de Prototype-01) +
3 Almas de Poder + 3 de Vista + 3 de Miedo, en un yunque de Mithril/Oricalco. Después de los tres
mecánicos.

> ✨ **Contra jefes multi-parte (Gemelos, Destructor, Moon Lord):** la explosión del INFERNO y las
> astillas del EARTHQUAKE saltan a las partes de al lado, y los misiles del CYCLONE las persiguen.
