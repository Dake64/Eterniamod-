# Guía del Elementalista (Elementalist)

Guía completa para jugar al Elementalista de cero, como si vieras un vídeo de cómo se juega.
Todos los números salen del código a fecha de esta guía; si el balance se ajusta, revísalos.

> Estado al 01-10-2026: **rehecho (llega en la 0.8), EN PROGRESO hasta que se juegue.** El
> Elementalista tiene **UN solo elemento** ahora, de cuatro —Fuego, Agua, Viento o Tierra— y **lo
> elige el árbol**: la cadena de la rama Elemental en la que más inviertes es tu elemento. Ya no hay
> cambio de elemento. El Hielo pasó a ser Agua y el Rayo se fue; cada cadena tiene cuatro nodos; tu
> Ultimate es el de tu elemento (la nueva **MAREJADA**, TIDAL WAVE, te cura a ti y a tus aliados);
> tu maestría crece en horas; y la keystone es **AVATAR**. (Hasta la 0.7 recorría cinco elementos
> con una tecla, y su keystone era CATACLYSM.)

---

## 1. Qué eres

El Elementalista es el Mago de **un solo elemento, dominado por completo**: Fuego, Agua, Viento o
Tierra. Tu elemento cambia **todas** tus armas mágicas, y cada hechizo carga su golpe grande. Tu
identidad es:
**alimentar la cadena de tu elemento → lanzarlo con cualquier arma mágica → la carga se llena →
desatar su ULTIMATE con la Q → aprovechar lo que deja.**

- **Tu elemento** (§4) es la cadena de la rama Elemental que más alimentaste. Cambia cada arma
  mágica, vanilla o del mod: el **Fuego** pega más y quema (el elemento contra jefes), el **Agua**
  empapa, ralentiza y congela y te mantiene con vida, el **Viento** es más barato, más rápido y
  atraviesa, la **Tierra** te acoraza y revienta roca sobre los enemigos más cercanos a cada golpe.
- **La carga** (0 a 100, §5): cada hechizo que cuesta maná la llena, con cualquier arma mágica, y
  sube la **maestría** de tu elemento.
- **La Q, con la carga llena, desata el ULTIMATE** de tu elemento (§5): daño de verdad a todo lo que
  te rodea, más el efecto de su elemento.
- Al promover ganas además **+15 % de daño mágico** y **+20 de maná máximo** fijos.
- Lo verás todo: sobre tu cabeza está **la gema de tu elemento**; arriba el elemento y su maestría
  (`FIRE  Lv.3`), abajo **la carga** en su color y lo que el elemento le hace a tus hechizos
  (`+12% MAGIC  BURNS`), y encima **ULTIMATE READY**, o el **AVATAR** o el **SURGE** con su tiempo.
  Al desatar el Ultimate, la pantalla se tiñe de su color, la cámara tiembla y sale su nombre con la
  maestría. En multijugador los demás ven tus Ultimates.

## 2. Cómo te conviertes en Elementalista

**Antes de hardmode NO eres Elementalista** — eres un Mago base. Te conviertes al **matar el Muro
de Carne**, y la subclase la decide tu **afinidad más alta** entre las del Mago (**Elemental**,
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
> punto** (hasta +18 %). Lo que la promoción añade es tu elemento, la carga, el Ultimate y la otra
> mitad de cada nodo.

## 3. ⚙️ Configuración obligatoria (no te la saltes)

tModLoader **no asigna las teclas automáticamente**. Ve a `Esc → Controles` y revisa:

- **"Class Skill"** — el Ultimate. Si está en blanco, asígnale una tecla (la Q, por ejemplo). Sin
  esto, el Ultimate no sale nunca y parece roto. *(Es el error #1 de todo el mundo.)*
- **"Change Note / Element"** cambiaba de elemento hasta la 0.7: el Elementalista ya no la usa (es
  la tecla de nota del Virtuoso).

El Ultimate tenía una tecla propia (**Z**, "Elemental Ultimate") hasta el 24-09-2026: ya no existe.
**Es tu Class Skill**, la misma tecla que usa toda subclase.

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

**El SURGE** (con el nodo **Elemental Surge**): tu Ultimate deja **+20 % de daño mágico durante
5 s**. El equipo y los niveles lo alargan (§6, §10).

## 5. La Q — la carga, la maestría y el ULTIMATE

**La carga** (0 a 100):

| Qué | Cuánto |
|---|---|
| Cada hechizo que cuesta maná (cualquier arma mágica) | **2 + 0,1 por punto de maná**: 2,6 con la Ember Spark (6 de maná), 3 con un rayo de 10, 3,6 con el Heart of Gaia (16) |
| Primordial Tide / set Attuner / la familia de accesorios | cada hechizo carga un **25 % / 25 % / 10 %** más |
| Set Attuner | además, **+1 por segundo** sola |
| Tras un Ultimate | vuelve a 0 (el set Quintessence deja 20) |
| Al morir | se vacía |

Lanzando sin parar, de 8 a 15 segundos según el bastón la llenan. Las armas que no gastan maná
(las de maldición gastan Energía) **no cargan**.

**La maestría:** cada hechizo que lanzas cuenta para tu elemento. El nivel L pide **50 × L × (L − 1)**
lanzamientos: 100 para el nivel 2, 300 para el 3, 1.000 para el 5, **4.500 para el 10** — horas de
juego, no minutos (hasta la 0.7 eran 50 lanzamientos por nivel). Elemental Flux la hace crecer un
50 % más rápido, y el equipo más (§10). Cada nivel pasado el primero da **+10 %** a tu Ultimate.

**El ULTIMATE** (Q con la carga llena) golpea a **todo enemigo a tu alrededor** por
**200 × maestría × nivel** (nivel 1: 200; maestría 10: 380; ×1,5 desde Plantera y ×2 desde Moon
Lord: §6), en un anillo de **20 casillas** (26 y 32 con los niveles). El anillo llega justo al borde:
**ves el alcance**. La tecla **descansa 2 s** y la carga se gasta. Además, cada elemento hace lo suyo:

| Elemento | Ultimate | Qué hace además | Sus nodos |
|---|---|---|---|
| Fuego | **INFERNO** | todo lo alcanzado arde con **Hellfire 10 s**; **los jefes reciben un 50 % más** — el Ultimate contra jefes | Pyromancer: pega un 30 % más |
| Agua | **MAREJADA** (TIDAL WAVE) | empapa y **Frostbite 8 s**; los menores quedan **congelados 2 s**, los jefes con frío profundo 5 s; **te cura a ti y a cada aliado que alcanza un 10 % de su vida** | Frozen Tide: el doble de tiempo; Tidecaller: cura el doble |
| Viento | **CYCLONE** | al 80 %; los menores **salen despedidos** y quedan confusos 4 s; tú ganas Swiftness 5 s | Tempest Winds: llega un 25 % más lejos; Eye of the Storm: pega la mitad más |
| Tierra | **EARTHQUAKE** | al **120 %**, y **Ichor 10 s** (les rompe la armadura) | Tectonic: pega un 30 % más |

Siempre te avisa qué pasa:
- `CHARGE 64/100` → te falta carga
- `ON COOLDOWN` → la tecla está descansando
- `INFERNO` (o el que sea) → ¡desatado!

Su daño es **fijo**: no lo suben tus bonos de daño mágico ni Power, sino la maestría, el nivel, los
nodos y el equipo (el set Quintessence +25 %, el Primordial Covenant +25 %). La cura de la Marejada
llega a tus aliados en multijugador: cada uno se cura en su propia pantalla.

**AVATAR** (la keystone, §7): tu Ultimate **te convierte en tu elemento durante 6 s**, y se nota en
el cuerpo:
- **Fuego**: cada golpe estalla en llamas —**un tercio del golpe a los enemigos a 5 casillas**— y
  quema con Hellfire.
- **Agua**: cada golpe **te cura un 1 % de tu vida** (tres veces por segundo como mucho) y congela a
  un enemigo menor **una de cada tres**.
- **Viento**: **+25 % de velocidad de lanzamiento y de carrera**, y **dos enemigos más
  atravesados**.
- **Tierra**: **+20 de defensa**, y la ráfaga de roca llega a **seis** enemigos.

## 6. Los 3 niveles de tu mecánica (crecen con el mundo)

| Nivel | Se desbloquea | Daño del Ultimate | Alcance | Carga | Surge |
|---|---|---|---|---|---|
| **Despierta** | Muro de Carne | ×1 | ×1 (20 casillas) | — | — |
| **Profunda** | Plantera | **×1,5** | **×1,3** | **+20 %** por hechizo | **+1 s** |
| **Perfecta** | Moon Lord | **×2** | **×1,6** | **+40 %** por hechizo | **+2 s** |

> 🔔 **Cómo te enteras:** al morir Plantera (y luego Moon Lord), unos dos segundos después se
> repite la ceremonia del Despertar con el rótulo **YOUR MECHANIC DEEPENS** y la línea de lo que
> ganó el Ultimate; el chat lo repite. Sale una sola vez por personaje y por nivel.

## 7. El árbol de pasivas (rama Elemental)

La rama es un **abanico**: Elemental Flux la abre, y de ahí salen **cuatro cadenas de cuatro**, una
por elemento, lado a lado (cada nodo solo necesita el de abajo en **su** elemento). **La cadena que
más alimentas es tu elemento.** **Elemental Surge** las une pidiendo **una sola corona cualquiera**
(el cuarto nodo de una cadena): termina tu elemento y sigue. Todos los nodos dan su parte de Mago
normal; lo del elemento y el Ultimate es del Elementalista promovido.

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
| **Pyromancer** | 3 | +10 % daño mágico · +30 % a lo que arde · **el INFERNO pega un 30 % más** |
| **Frozen Tide** | 3 | +8 % daño mágico · el Agua congela uno de cada 4 golpes · **la MAREJADA congela el doble** |
| **Tempest Winds** | 3 | +12 % daño mágico · proyectiles un 40 % más rápidos · **el CYCLONE llega un 25 % más lejos** |
| **Tectonic** | 3 | +8 defensa, +10 % daño mágico · la ráfaga a casi 9 casillas · **el EARTHQUAKE pega un 30 % más** |
| **Wildfire** | 4 | +8 % daño mágico · **un enemigo que muere ardiendo prende a todos los que estén a 8 casillas** |
| **Tidecaller** | 4 | +8 % daño mágico · +2 de vida por segundo · **la MAREJADA cura el doble** |
| **Eye of the Storm** | 4 | +8 % crítico mágico · +10 % de lanzamiento · **el CYCLONE pega la mitad más** |
| **Mountain Heart** | 4 | +6 defensa · **10 % menos daño recibido** con un arma mágica en la mano · la ráfaga llega a 5 enemigos |
| Elemental Surge | 4 | +6 % daño mágico · tu Ultimate deja el SURGE: +20 % daño mágico 5 s |
| **Primordial Tide** | 5 | +8 % daño mágico · **cada hechizo carga el Ultimate un 25 % más** |
| **Avatar** (keystone) | 6 | tu Ultimate **te convierte en tu elemento durante 6 s** (§5) |

Toda la rama cuesta **57 puntos**; el camino más corto a AVATAR (Flux, tu cadena, Elemental Surge,
Primordial Tide y la keystone) cuesta **27**.

**Orden sugerido:** antes del Muro, Flux y **los primeros nodos de tu elemento** (deciden tu
elemento, y son daño o defensa para cualquier Mago); luego tu cadena hasta su corona (su Ultimate
crece con ella), **Elemental Surge**, **Primordial Tide** (más Ultimates) y la keystone al final. Las
otras cadenas solo dan su parte de Mago normal — y si una supera a la tuya, pasa a ser tu elemento.
(Si tenías compradas las cadenas del Rayo o del Hielo, Momentum Shift, Grand Attunement o
Cataclysm, al cargar la partida se te devuelven sus puntos.)

## 8. Stats — qué subir

**Afinidad Elemental primero** (define la subclase y da daño mágico). Después **Power** (+0,25 % de
daño de todo por punto: multiplica tus hechizos, aunque **no el Ultimate**, que tiene daño fijo),
**Focus** (+3 de maná por punto y +1 de regeneración cada dos: más maná es más hechizos seguidos, y
cada hechizo es carga), **Precision** (+0,1 % de crítico por punto) y **Vitality** (+3 de vida y
+0,05 % de reducción de daño por punto).

## 9. Armas por etapa — el arsenal elemental

Quince bastones, uno por etapa, más la recompensa de promoción. **Cualquier Mago** puede usarlos.
Cada uno imprime en su tooltip **su ELEMENTO** — lo que hace cada golpe, para cualquiera: el Fuego
quema, el Agua empapa con Frostburn y un frío que ralentiza, el Viento atraviesa uno más, la Tierra
revienta un cuarto del golpe a 3 casillas — y, los de hardmode, **su FIRMA**. Si eres
Elementalista, tu elemento se suma encima.

| Etapa | Bastón (cómo se consigue) | Daño · maná · ritmo | Elemento | Firma |
|---|---|---|---|---|
| Inicio | **Ember Spark** (15 antorchas + 10 madera, mesa) | 12 · 6 · 24 t | Fuego | — |
| Hielo | **Boreal Staff** (en la mitad de los cofres de hielo) | 21 · 6 · 26 t | Agua | — |
| King Slime | **Spark Rod** (1 de cada 2 King Slime) | 15 · 7 · 18 t | Fuego | — (una chispa muy rápida) |
| Nubes | **Gale Scepter** (25 nubes + 10 madera, yunque) | 19 · 7 · 22 t | Viento | — |
| Granito | **Granite Core** (1 de cada 12 elementales / golems de granito) | 26 · 8 · 30 t | Tierra | — |
| Infierno | **Magma Tome** (15 infernal + 10 obsidiana, yunque) | 39 · 9 · 28 t | Fuego | **Hellfire**: su fuego es Hellfire |
| Skeletron | **Elemental Sage Scepter** (1 de cada 2 Skeletron) | 38 · 10 · 24 t | los cuatro, por turno | — |
| Promoción | **Elemental Apprentice Staff** (recompensa del Muro) | 28 · 5 · 20 t | tu elemento | — (su fuego y su agua crecen con tu maestría) |
| Primeras barras | **Phoenix Staff** (12 mitrilo / oricalco + 10 infernal) | 61 · 10 · 22 t | Fuego | **Phoenix**: estalla en llamas, un tercio del golpe a todo lo que hay a 5 casillas |
| Adamantita | **Glacial Scepter** (12 adamantita / titanio + 25 bloques de hielo) | 68 · 11 · 24 t | Agua | **Glacier**: un gran cristal; uno de cada 5 golpes congela a un menor 1,5 s |
| Adamantita | **Storm Orb** (12 adamantita / titanio + 8 almas de luz) | 58 · 11 · 16 t | Viento | **Ricochet**: salta al siguiente enemigo, dos veces |
| Piratas | **Hurricane Staff** (1 de cada 3 Capitanes Pirata / Holandés Errante) | 73 · 12 · 20 t | Viento | **Squall**: atraviesa cinco enemigos y los lanza lejos |
| Golem | **Seismic Scepter** (1 de cada 2 Golem) | 88 · 12 · 28 t | Tierra | **Aftershock**: la ráfaga de roca el doble de ancha (6 casillas) y por la mitad del golpe |
| Los cinco bastones | **Grimoire of the Four Elements** (los cinco bastones de hardmode, yunque de mitrilo) | 95 · 14 · 22 t | los cuatro | **Fourfold**: cada cuarto hechizo suelta los cuatro elementos a la vez, al 40 % |
| Pilar Nebulosa | **Cataclysm Staff** (1 de cada 2 Pilar Nebulosa) | 114 · 14 · 20 t | los cuatro | **Attuned**: cada rayo lleva la firma del bastón de hardmode de su elemento |
| Moon Lord | **Heart of Gaia** (el Grimorio + 15 luminita + 8 fragmentos de nebulosa, Manipulador Antiguo) | 131 · 16 · 18 t | los cuatro | **Worldheart**: attuned, y fourfold con la firma de cada uno |

Los tiempos son ticks por lanzamiento (60 = 1 s). **Los bastones de varios elementos** disparan tu
elemento si eres Elementalista, y cada uno de los cuatro por turno para cualquier otro. (Hasta la
0.7 el Spark Rod y el Storm Orb eran del Rayo, el Boreal Staff y el Glacial Scepter del Hielo, y el
Grimorio era "of the Five Elements".)

> **Contra qué jefe rinde cada arma lo dice el Códice:** en la pestaña **BY RARITY** de cada
> jefe, la columna **TIME** es cuánto tardaría el arma que llevas en la mano en matarlo.

## 10. Armadura y accesorios

- **Pre-HM:** el set de Mago del mod es **Emberweave** (−14 % coste de maná y mucha regeneración),
  o vanilla de mago (Jungle, Meteor).
- **Hardmode — la escalera del Elementalista (tres sets):** cada uno toca **una parte distinta del
  bucle**, y el bonus de set solo funciona si eres Elementalista (las piezas dan poder de Mago a
  cualquiera).
  1. **Attuner** (10/14/12 Adamantita o Titanio + 6/8/6 Almas de Luz; 27 def, rareza rosa) — *la
     carga*: cada hechizo carga el Ultimate un **25 % más** y la carga sube **1 por segundo** sola.
     Un **turbante** marfil con una piedra celeste en la frente y una pluma, sobre una túnica ocre.
     Desde que entras a Hardmode.
  2. **Prismatic** (12/18/14 barras sagradas + 8/10/8 Almas de Luz; 33 def, rareza morada clara) —
     *la maestría*: la maestría de tu elemento crece **el doble de rápido** y el Surge tras tu
     Ultimate dura **3 s más**. La capucha ancha y pálida. Tras un mecánico.
  3. **Quintessence** (8/12/10 barras espectrales + 8/12/10 Nullsteel + 6/8/6 Almas de Vista; 43 def,
     rareza cian) — *el Ultimate*: pega un **25 % más**, llega un **15 % más lejos** y **deja 20 de
     carga**. Una **corona de oro con cuatro cristales**, uno por elemento, sobre una túnica zafiro y
     una capa de oro. La definitiva pre-Moon Lord.
- **Accesorios — la familia de los elementos (se funde en uno):**

  ```
  Attunement Charm ─┬─ Elemental Prism ──────┐
                    └─ Primal Convergence ───┴─ Elemental Nexus ─┐
  Eternal Grimoire ──────────────────────────────────────────────┴─ Primordial Covenant
  ```

  - **Attunement Charm** (Band of Starpower —o Panic Necklace en un mundo carmesí— + 10 estrellas
    caídas, yunque): **+5 % daño mágico** a cualquier Mago; ya promovido, cada hechizo carga un 10 %
    más. **Funciona pre-HM.**
  - **Elemental Prism** (Charm + Emblema de Hechicero + 10 Almas de Luz) — *la maestría*: lo del
    Charm, +9 % magia en total, y tu maestría crece **un 50 % más rápido**.
  - **Primal Convergence** (Charm + Mana Flower + 10 Almas de Vista) — *el Surge*: lo del Charm, +12 %
    magia en total, +40 maná y **el Surge 4 s más**.
  - **Elemental Nexus** (Prism + Convergence + 10 ectoplasma; post-Plantera): **los dos en un hueco**
    (el Charm contado una vez) y lo suyo: **el Ultimate llega un 20 % más lejos**.
  - **Eternal Grimoire** (capstone del Mago, post-Moon Lord): +14 % magia, +60 maná, y sirve a las
    cuatro mecánicas del Mago — a ti, una maestría un 25 % más rápida y 2 s más de Surge.
  - **Primordial Covenant** (Nexus + Eternal Grimoire + 8 barras lunares, Manipulador Antiguo):
    **toda la familia y el capstone en un dedo** — +30 % magia, +100 maná, todo lo anterior (la
    maestría un 75 % más rápida), los regalos del Grimorio a los otros Magos, y lo suyo: **el
    Ultimate pega un 25 % más**. No se pone junto a los otros dos pactos (Boundless Covenant,
    Covenant of Ruin): los tres llevan el Grimorio.
  - **Regla:** una pieza combinada **no se puede equipar junto a las piezas que absorbió**.
- **Vanilla que cuenta:** todo el daño mágico y de "todo" (Sorcerer / Celestial Emblem, Avenger /
  Destroyer Emblem, pociones de Magic Power), el crítico mágico, y **el maná** (Mana Flower, Magic /
  Celestial Cuffs, pociones de Mana Regeneration): más maná es más hechizos, y cada hechizo es carga.

## 11. 🔁 El bucle de combate

**El ritmo:** lanza en tu elemento → la carga se llena → **Q cuando haya a quién** → aprovecha lo
que deja el Ultimate (el Surge, y con AVATAR, seis segundos siendo tu elemento) → vuelve a cargar.

**Qué elemento, para qué jugador:**
- **Fuego** para los jefes: +12 % y +15 % a lo que arde en cada hechizo, y su INFERNO pega a los
  jefes la mitad más. Con Wildfire, una manada en llamas se vuelve una cadena de incendios.
- **Agua** para controlar y aguantar: ralentiza todo lo que golpeas y congela a los menores, te
  regeneras, y su MAREJADA congela una sala **y cura a todo tu grupo** — el elemento del co-op.
- **Viento** para la economía y las filas: maná barato, lanzar rápido, correr más, y hechizos que
  atraviesan; su CYCLONE es tu **escape**: los aparta, los confunde y te da velocidad.
- **Tierra** para aguantar y contra manadas: +12 defensa, sin retroceso, 10 % menos daño con
  Mountain Heart, y la ráfaga sobre los más cercanos; su EARTHQUAKE les rompe la armadura (Ichor)
  antes de la ventana de daño.

**Contra un jefe:** el Fuego está hecho para eso — el INFERNO al 150 % sobre el jefe, cada hechizo
quemando. El EARTHQUAKE de la Tierra abre la ventana (Ichor); la MAREJADA del Agua mantiene de pie
al grupo. **Desde Plantera** el Ultimate pega ×1,5 y cada hechizo lo carga un 20 % más; **desde
Moon Lord** ×2 y un 40 % más.

**Contra hordas:** el Ultimate a 20-32 casillas limpia la sala; el Agua la congela, la Tierra la
revienta, el Viento la atraviesa.

**Cuándo NO desatarlo:** con el jefe invulnerable o fuera del anillo (la carga se gasta igual).

> 📋 **Al morir el jefe**, el medidor de daño crece con la tarjeta **YOUR FIGHT**: golpes
> recibidos, daño recibido y muertes.

## 12. Errores comunes

- ❌ **La Q no hace nada** → la tecla está sin asignar (§3), o te falta carga (`CHARGE 64/100`), o
  descansa (`ON COOLDOWN`).
- ❌ **Busco la Z** → ya no existe: el Ultimate es tu Class Skill.
- ❌ **No puedo cambiar de elemento** → desde la 0.8 no hay cambio: tu elemento es la cadena que más
  alimentaste. El Soul Reforge te devuelve los puntos para elegir otra.
- ❌ **La carga no sube** → solo la llenan los hechizos que **cuestan maná**; las armas de maldición
  gastan Energía y no cargan.
- ❌ **Mi maestría sube lento** → es a propósito: el nivel 10 pide 4.500 lanzamientos. Elemental
  Flux, el Prism y el set Prismatic la aceleran.
- ❌ **Subo Power para el Ultimate** → su daño es fijo: Power sube tus hechizos, no el Ultimate.
- ❌ **El Agua no congela al jefe** → los jefes nunca se congelan: se enfrían (15 %, 20 % con
  Undertow).
- ❌ **Morí con la carga llena** → al morir, la carga se vacía. Desátala antes.

---

## 13. Progresión por jefe — PRE-HARDMODE

> ⚠️ **Antes del Muro NO eres Elementalista todavía** — eres un Mago base. No tienes elemento,
> carga ni Ultimate. Pero **los bastones elementales ya son tuyos** (cada uno con su elemento) y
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

> ✨ **Al matar el Muro te conviertes en Elementalista** y recibes el **Elemental Apprentice Staff
> (28 / 20 t, 5 de maná)**, que dispara tu elemento. Aquí empiezan tu elemento, la carga, el
> Ultimate y la otra mitad de los nodos.

---

## 14. Progresión por jefe — HARDMODE

> Ahora SÍ eres Elementalista: tienes tu elemento, la carga y el Ultimate. Los desbloqueos de tu
> mecánica: **Profunda al matar Plantera** (Ultimate ×1,5, más alcance, una carga más rápida),
> **Perfecta al matar Moon Lord** (×2, más rápida aún). **Regla de oro:** lanza en tu elemento, y
> desata su Ultimate donde cuente.

| Jefe | Arma | Armadura | Accesorios clave |
|---|---|---|---|
| **Queen Slime** | Elemental Apprentice Staff → **Phoenix Staff** (mitrilo + infernal) | **Attuner** (Adamantita / Titanio + almas de luz): el Ultimate llega antes | Attunement Charm → **Elemental Prism** (Charm + Emblema de Hechicero) |
| **Los Gemelos** | Phoenix Staff: estalla entre los dos | Attuner | Elemental Prism |
| **The Destroyer** | **Storm Orb** (adamantita + almas de luz): salta entre sus segmentos; el Ultimate los alcanza a todos | Attuner | Elemental Prism |
| **Skeletron Prime** | **Glacial Scepter** (adamantita + hielo): congela lo que suelta | Attuner → **Prismatic** (sagradas + almas de luz) | Prism, **Primal Convergence** (Charm + Mana Flower) |
| **Prototype-02** (jefe del mod) | Storm Orb / Glacial Scepter | Prismatic | Prism / Convergence |
| **Plantera** 🔓 Profunda | Storm Orb / Phoenix Staff: sus garfios y sus tentáculos | Prismatic | Con ectoplasma, **Elemental Nexus** (Prism + Convergence): los dos en un hueco y el Ultimate más lejos |
| **Golem** | Glacial / Storm → tras él, **Seismic Scepter** (1 de cada 2) | Prismatic → **Quintessence** (espectral + Nullsteel + almas de vista): el Ultimate más fuerte | Elemental Nexus |
| **Duke Fishron** | Seismic Scepter / **Hurricane Staff** (piratas) | Quintessence | Nexus. El INFERNO contra él; el CYCLONE para sus Sharkrons |
| **Empress of Light** | **Grimoire of the Four Elements** (los cinco bastones de hardmode) | Quintessence | Nexus, Celestial Emblem |
| **Lunatic Cultist** | Grimoire of the Four Elements | Quintessence | Nexus |
| **Pilares** | Grimoire → **Cataclysm Staff** (Pilar Nebulosa, 1 de cada 2) | Quintessence | Nexus |
| **Moon Lord** 🔓 Perfecta | Cataclysm Staff → tras él, **Heart of Gaia** | Quintessence | **Eternal Grimoire** → con el Nexus y 8 barras lunares, **Primordial Covenant**: toda la familia en un hueco |

**Cómo invocar a Prototype-02:** el **Awakened Soul Core** — 6 Prototype Core (de Prototype-01) +
3 Almas de Poder + 3 de Vista + 3 de Miedo, en un yunque de Mithril/Oricalco. Después de los tres
mecánicos.

> ✨ **Contra jefes multi-parte (Gemelos, Destructor, Moon Lord):** el Ultimate golpea a cada parte
> dentro del anillo a la vez.
