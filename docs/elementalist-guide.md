# Guía del Elementalista (Elementalist)

Guía completa para jugar al Elementalista de cero, como si vieras un vídeo de cómo se juega.
Todos los números salen del código a fecha de esta guía; si el balance se ajusta, revísalos.

> Estado al 25-09-2026: **pase completo hecho, EN PROGRESO hasta que se juegue.** El Ultimate en
> la tecla de habilidad con una carga que llena cualquier hechizo, elementos que hacen algo de
> verdad, la rama Elemental escrita hasta su keystone (CATACLYSM), la escalera de tres sets, la
> familia de accesorios que se funde y el arsenal con sus firmas están en la 0.6. Los números son la
> primera propuesta: nadie los ha jugado todavía. **Lo primero a mirar:** cuánto pesa CATACLYSM.

---

## 1. Qué eres

El Elementalista es el Mago de **los cinco elementos, uno a la vez**: Fuego, Hielo, Rayo, Viento y
Tierra. El elemento activo cambia **todas** tus armas mágicas, y cada hechizo carga el golpe grande
de ese elemento. Tu identidad es:
**elegir el elemento → lanzarlo con cualquier arma mágica → la carga se llena → desatar su ULTIMATE
con la Q → cambiar de elemento para lo que venga.**

- **El elemento activo** (§4) cambia cada arma mágica, vanilla o del mod: el Fuego pega más y
  quema, el Hielo ralentiza y congela de verdad, el Rayo arquea al siguiente enemigo, el Viento es
  más barato, más rápido y atraviesa, la Tierra te acoraza y revienta roca alrededor de cada golpe.
- **La tecla de nota** (N por defecto, "Change Note / Element") recorre los cinco, con un
  descanso corto.
- **La carga** (0 a 100, §5): cada hechizo que cuesta maná la llena, con cualquier arma mágica, y
  sube la **maestría** de ese elemento.
- **La Q, con la carga llena, desata el ULTIMATE** del elemento activo (§5): daño de verdad a todo
  lo que te rodea, más el efecto de su elemento.
- Al promover ganas además **+15 % de daño mágico** y **+20 de maná máximo** fijos.
- Lo verás todo: sobre tu cabeza hay **cinco gemas** (la activa, grande y encendida); arriba el
  elemento y su maestría (`FIRE  Lv.3`), abajo **la carga** en su color y lo que el elemento le hace
  a tus hechizos (`+12% MAGIC  BURNS`), y encima **ULTIMATE READY** o el **SURGE** con su tiempo.
  Al desatar el Ultimate, la pantalla se tiñe de su color, la cámara tiembla y sale su nombre con la
  maestría. En multijugador los demás ven tus Ultimates.

## 2. Cómo te conviertes en Elementalista

**Antes de hardmode NO eres Elementalista** — eres un Mago base. Te conviertes al **matar el Muro
de Carne**, y la subclase la decide tu **afinidad más alta** entre las del Mago (**Elemental**,
Curse, Infinity, Shadow, Arcane).

- Para salir Elementalista, tu **afinidad Elemental** debe ser la mayor.
- La subes gastando puntos de pasiva en la **rama Elemental** del árbol del Mago.
- Antes del Muro, habla con el **Eternal → "Read my soul"**: te dice hacia qué subclase vas.

> **Durante todo pre-hardmode: sube la rama Elemental.** Es lo que garantiza salir Elementalista —
> y **ya trabaja antes de la promoción**: los cinco primeros nodos de elemento dan daño mágico (o
> defensa) a cualquier Mago, y la afinidad da **+0,18 % de daño mágico por punto** (hasta +18 %). Lo
> que la promoción añade es el elemento activo, la carga, el Ultimate y la otra mitad de cada nodo.

## 3. ⚙️ Configuración obligatoria (no te la saltes)

tModLoader **no asigna las teclas automáticamente**. Ve a `Esc → Controles` y revisa dos:

- **"Class Skill"** — el Ultimate. Si está en blanco, asígnale una tecla (la Q, por ejemplo). Sin
  esto, el Ultimate no sale nunca y parece roto. *(Es el error #1 de todo el mundo.)*
- **"Change Note / Element"** — cambia de elemento (N por defecto). Es la misma tecla que usa el
  Virtuoso para su nota.

El Ultimate tenía una tecla propia (**Z**, "Elemental Ultimate") hasta el 24-09-2026: ya no existe.
**Es tu Class Skill**, la misma tecla que usa toda subclase.

La tecla **P** abre tu menú (Soul / Stats / Passives / Codex en pestañas).

## 4. Los cinco elementos — qué hace el activo (y el cambio)

Ya promovido, el elemento activo se aplica a **todo** lo que lances con un arma mágica:

| Elemento | En ti | En cada golpe | Sus nodos |
|---|---|---|---|
| **Fuego** | +12 % daño mágico | quema **4 s**; +15 % de daño a lo que ya arde | Ember Fury (quema 6 s), Pyromancer (+30 % a lo que arde) |
| **Hielo** | — | Frostburn 3 s y **un frío que ralentiza de verdad** 2 s (los enemigos menores se mueven un 40 % menos, los jefes un 15 %); uno de cada 8 golpes **congela** a un enemigo menor 0,75 s | Deep Freeze (55 % / 20 %), Absolute Zero (congela uno de cada 4) |
| **Rayo** | proyectiles un 25 % más rápidos | la mitad de los golpes **arquea** la mitad del daño al enemigo más cercano (16 casillas) | Chain Master (cada golpe), Tempest (dos arcos) |
| **Viento** | −15 % coste de maná, +15 % velocidad de lanzamiento, proyectiles un 25 % más rápidos | **+1 de penetración** | Gale Force (+2), Tempest Winds (proyectiles un 40 % más rápidos) |
| **Tierra** | +12 defensa y sin retroceso con un arma mágica en la mano | una **ráfaga de roca**: la mitad del golpe a los enemigos a 6 casillas | Tremor (7,5 casillas), Tectonic (casi 9) |

Los jefes **nunca se congelan**: un congelamiento en un jefe es un frío profundo.

**El cambio de elemento:** descansa **0,75 s** (Elemental Flux −20 ticks, Grand Attunement −15, y el
equipo: §10), nunca menos de 8 ticks. **Desde Plantera** el descanso se reduce a la mitad; **desde
Moon Lord** no hay descanso: fluyes entre los cinco.

**El SURGE** (con el nodo **Momentum Shift**): cada cambio de elemento te da **+15 % de daño mágico
durante 3 s** (con Grand Attunement: +25 % durante 5 s). El equipo y los niveles lo alargan (§6, §10).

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

**La maestría:** cada hechizo lanzado en un elemento cuenta para **ese** elemento: un nivel cada 50
lanzamientos, hasta el **10**. Cada nivel pasado el primero da **+10 %** al Ultimate de ese elemento.

**El ULTIMATE** (Q con la carga llena) golpea a **todo enemigo a tu alrededor** por
**200 × maestría × nivel** (nivel 1: 200; maestría 10: 380; ×1,5 desde Plantera y ×2 desde Moon
Lord: §6), en un anillo de **20 casillas** (26 y 32 con los niveles). El anillo llega justo al borde:
**ves el alcance**. La tecla **descansa 2 s** y la carga se gasta. Además, cada elemento hace lo suyo:

| Elemento | Ultimate | Qué hace además | Su maestría (anillo 3) |
|---|---|---|---|
| Fuego | **INFERNO** | todo lo alcanzado arde con **Hellfire 10 s** | Pyromancer: pega un 30 % más |
| Hielo | **BLIZZARD** | **Frostbite 8 s**; los menores quedan **congelados 2 s**, los jefes con frío profundo 5 s | Absolute Zero: el doble de tiempo |
| Rayo | **THUNDERSTORM** | solo los **5 más cercanos**, al **160 %**: el de un solo objetivo | Tempest: golpea a 3 más (8) |
| Viento | **CYCLONE** | al 80 %; los menores **salen despedidos** y quedan confusos 4 s; tú ganas Swiftness 5 s | Tempest Winds: llega un 25 % más lejos |
| Tierra | **EARTHQUAKE** | al **120 %**, y **Ichor 10 s** (les rompe la armadura) | Tectonic: pega un 30 % más |

Siempre te avisa qué pasa:
- `CHARGE 64/100` → te falta carga
- `ON COOLDOWN` → la tecla está descansando
- `INFERNO` (o el que sea) → ¡desatado!

Su daño es **fijo**: no lo suben tus bonos de daño mágico ni Power, sino la maestría, el nivel, los
nodos y el equipo (el set Quintessence +25 %, el Primordial Covenant +25 %).

**CATACLYSM** (la keystone, §7): tu Ultimate **desata los cinco a la vez**, cada uno con **su propia
maestría** y al **40 %** de su peso — cada quemadura, congelación, rayo, vendaval y terremoto. Salen
los cinco anillos, uno tras otro, y la palabra CATACLYSM.

## 6. Los 3 niveles de tu mecánica (crecen con el mundo)

| Nivel | Se desbloquea | Daño del Ultimate | Alcance | Cambio de elemento | Surge |
|---|---|---|---|---|---|
| **Despierta** | Muro de Carne | ×1 | ×1 (20 casillas) | 0,75 s | — |
| **Profunda** | Plantera | **×1,5** | **×1,3** | **la mitad** (y 15 ticks menos) | **+1 s** |
| **Perfecta** | Moon Lord | **×2** | **×1,6** | **sin descanso** | **+2 s** |

> 🔔 **Cómo te enteras:** al morir Plantera (y luego Moon Lord), unos dos segundos después se
> repite la ceremonia del Despertar con el rótulo **YOUR MECHANIC DEEPENS** y la línea de lo que
> ganó el Ultimate; el chat lo repite. Sale una sola vez por personaje y por nivel.

## 7. El árbol de pasivas (rama Elemental)

La rama es un **abanico**: Elemental Flux la abre, y de ahí salen **cinco cadenas de tres**, una por
elemento, lado a lado (cada nodo solo necesita el de abajo en **su** elemento). **Momentum Shift**
las une pidiendo **una sola maestría cualquiera**: termina un elemento y sigue. Todos los nodos dan
su parte de Mago normal; lo del elemento y el Ultimate es del Elementalista promovido.

| Nodo | Coste | Qué hace |
|---|---|---|
| Elemental Flux | 2 | hardmode: cambias de elemento 20 ticks más rápido |
| Kindling (Fuego) | 1 | +6 % daño mágico |
| Frost Touch (Hielo) | 1 | +6 % daño mágico |
| Static Charge (Rayo) | 1 | +6 % daño mágico |
| Zephyr (Viento) | 1 | +5 % daño mágico · −5 % coste de maná |
| Stone Skin (Tierra) | 1 | +5 defensa |
| Ember Fury | 2 | +8 % daño mágico · el Fuego quema 6 s, no 4 |
| Deep Freeze | 2 | +10 % crítico mágico · el frío del Hielo ralentiza más (55 % / 20 %) |
| Chain Master | 2 | +8 % daño mágico · el Rayo arquea en cada golpe |
| Gale Force | 2 | −10 % coste de maná · el Viento da +2 de penetración |
| Tremor | 2 | +8 % daño mágico · la ráfaga de la Tierra llega a 7,5 casillas |
| **Pyromancer** | 3 | +10 % daño mágico · +30 % a lo que arde · **el INFERNO pega un 30 % más** |
| **Absolute Zero** | 3 | +8 % daño mágico · el Hielo congela uno de cada 4 golpes · **el BLIZZARD congela el doble** |
| **Tempest** | 3 | +8 % daño mágico, +8 % crítico · dos arcos · **el THUNDERSTORM golpea a 3 más** |
| **Tempest Winds** | 3 | +12 % daño mágico · proyectiles un 40 % más rápidos · **el CYCLONE llega un 25 % más lejos** |
| **Tectonic** | 3 | +8 defensa, +10 % daño mágico · la ráfaga a casi 9 casillas · **el EARTHQUAKE pega un 30 % más** |
| Momentum Shift | 3 | cada cambio de elemento da el SURGE: +15 % daño mágico 3 s |
| Grand Attunement | 4 | cambias 15 ticks más rápido; el Surge da +25 % durante 5 s |
| **Primordial Tide** | 5 | +8 % daño mágico · **cada hechizo carga el Ultimate un 25 % más** |
| **Cataclysm** (keystone) | 6 | tu Ultimate desata **los cinco elementos a la vez**, cada uno con su maestría y al 40 % |

Toda la rama cuesta **50 puntos**; el camino más corto a CATACLYSM (Flux, una cadena, Momentum,
Grand, Primordial y la keystone) cuesta **26**.

**Orden sugerido:** Flux y los cinco primeros de elemento antes del Muro (daño y defensa para
cualquier Mago), luego **la cadena del elemento que más uses** hasta su maestría (su Ultimate crece
con ella), **Momentum Shift** y **Grand Attunement** (el Surge), **Primordial Tide** (más Ultimates) y
la keystone al final; después, las otras cadenas. (La keystone vieja era "+25 % daño mágico, +25 %
coste de maná" para cualquier Mago; si la tenías comprada en el árbol viejo, al cargar la partida se
te devuelven sus 5 puntos —y el del nodo de relleno "Elemental Adept"— y se vuelve a comprar en la
cima.)

## 8. Stats — qué subir

**Afinidad Elemental primero** (define la subclase y da daño mágico). Después **Power** (+0,25 % de
daño de todo por punto: multiplica tus hechizos, aunque **no el Ultimate**, que tiene daño fijo),
**Focus** (+3 de maná por punto y +1 de regeneración cada dos: más maná es más hechizos seguidos, y
cada hechizo es carga), **Precision** (+0,1 % de crítico por punto) y **Vitality** (+3 de vida y
+0,05 % de reducción de daño por punto).

## 9. Armas por etapa — el arsenal elemental

Quince bastones, uno por etapa, más la recompensa de promoción. **Cualquier Mago** puede usarlos.
Cada uno imprime en su tooltip **su ELEMENTO** — lo que hace cada golpe, para cualquiera: el Fuego
quema, el Hielo pone Frostburn 2 s y enfría, el Rayo arquea un tercio del golpe, el Viento atraviesa uno
más, la Tierra revienta un cuarto del golpe a 3 casillas — y, los de hardmode, **su FIRMA**. Si
eres Elementalista, tu elemento activo se suma encima.

| Etapa | Bastón (cómo se consigue) | Daño · maná · ritmo | Elemento | Firma |
|---|---|---|---|---|
| Inicio | **Ember Spark** (15 antorchas + 10 madera, mesa) | 18 · 6 · 24 t | Fuego | — |
| Hielo | **Boreal Staff** (en la mitad de los cofres de hielo) | 25 · 6 · 26 t | Hielo | — |
| King Slime | **Spark Rod** (1 de cada 2 King Slime) | 29 · 7 · 18 t | Rayo | — (un rayo muy rápido) |
| Nubes | **Gale Scepter** (25 nubes + 10 madera, yunque) | 34 · 7 · 22 t | Viento | — |
| Granito | **Granite Core** (1 de cada 12 elementales / golems de granito) | 40 · 8 · 30 t | Tierra | — |
| Infierno | **Magma Tome** (15 infernal + 10 obsidiana, yunque) | 47 · 9 · 28 t | Fuego | **Hellfire**: su fuego es Hellfire |
| Skeletron | **Elemental Sage Scepter** (1 de cada 2 Skeletron) | 56 · 10 · 24 t | los cinco, por turno | — |
| Promoción | **Elemental Apprentice Staff** (recompensa del Muro) | 34 · 5 · 20 t | tu elemento activo | — (su fuego, hielo y rayo crecen con la maestría) |
| Primeras barras | **Phoenix Staff** (12 mitrilo / oricalco + 10 infernal) | 72 · 10 · 22 t | Fuego | **Phoenix**: estalla en llamas, un tercio del golpe a todo lo que hay a 5 casillas |
| Adamantita | **Glacial Scepter** (12 adamantita / titanio + 25 bloques de hielo) | 80 · 11 · 24 t | Hielo | **Glacier**: un gran cristal; uno de cada 5 golpes congela a un menor 1,5 s |
| Adamantita | **Storm Orb** (12 adamantita / titanio + 8 almas de luz) | 88 · 11 · 16 t | Rayo | **Ricochet**: salta al siguiente enemigo, dos veces |
| Piratas | **Hurricane Staff** (1 de cada 3 Capitanes Pirata / Holandés Errante) | 96 · 12 · 20 t | Viento | **Squall**: atraviesa cinco enemigos y los lanza lejos |
| Golem | **Seismic Scepter** (1 de cada 2 Golem) | 104 · 12 · 28 t | Tierra | **Aftershock**: la ráfaga de roca el doble de ancha (6 casillas) y por la mitad del golpe |
| Los cinco | **Grimoire of the Five Elements** (los cinco bastones de hardmode, yunque de mitrilo) | 118 · 14 · 22 t | los cinco | **Fivefold**: cada quinto hechizo suelta los cinco elementos a la vez, al 40 % |
| Pilar Nebulosa | **Cataclysm Staff** (1 de cada 2 Pilar Nebulosa) | 135 · 14 · 20 t | los cinco | **Attuned**: cada rayo lleva la firma del bastón de hardmode de su elemento |
| Moon Lord | **Heart of Gaia** (el Grimorio + 15 luminita + 8 fragmentos de nebulosa, Manipulador Antiguo) | 155 · 16 · 18 t | los cinco | **Worldheart**: attuned, y fivefold con la firma de cada uno |

Los tiempos son ticks por lanzamiento (60 = 1 s). **Los bastones de los cinco** disparan tu elemento
activo si eres Elementalista, y cada uno de los cinco por turno para cualquier otro.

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
     *el flujo*: cambias de elemento **20 ticks más rápido** y cada Surge dura **3 s más**. La capucha
     ancha y pálida. Tras un mecánico.
  3. **Quintessence** (8/12/10 barras espectrales + 8/12/10 Nullsteel + 6/8/6 Almas de Vista; 43 def,
     rareza cian) — *el Ultimate*: pega un **25 % más**, llega un **15 % más lejos** y **deja 20 de
     carga**. Una **corona de oro con cinco cristales**, uno por elemento, sobre una túnica zafiro y
     una capa de oro. La definitiva pre-Moon Lord.
- **Accesorios — la familia de los elementos (se funde en uno):**

  ```
  Attunement Charm ─┬─ Elemental Prism ──────┐
                    └─ Primal Convergence ───┴─ Elemental Nexus ─┐
  Eternal Grimoire ──────────────────────────────────────────────┴─ Primordial Covenant
  ```

  - **Attunement Charm** (Band of Starpower —o Panic Necklace en un mundo carmesí— + 10 estrellas
    caídas, yunque): **+5 % daño mágico** a
    cualquier Mago; ya promovido, cambias 10 ticks más rápido y cada hechizo carga un 10 % más.
    **Funciona pre-HM.**
  - **Elemental Prism** (Charm + Emblema de Hechicero + 10 Almas de Luz) — *el flujo*: lo del Charm,
    +9 % magia en total y el cambio **casi instantáneo** (25 ticks menos en total).
  - **Primal Convergence** (Charm + Mana Flower + 10 Almas de Vista) — *el Surge*: lo del Charm, +12 %
    magia en total, +40 maná y **cada Surge 4 s más**.
  - **Elemental Nexus** (Prism + Convergence + 10 ectoplasma; post-Plantera): **los dos en un hueco**
    (el Charm contado una vez) y lo suyo: **el Ultimate llega un 20 % más lejos**.
  - **Eternal Grimoire** (capstone del Mago, post-Moon Lord): +14 % magia, +60 maná, y sirve a las
    cuatro mecánicas del Mago — a ti, un cambio más rápido y 2 s más de Surge.
  - **Primordial Covenant** (Nexus + Eternal Grimoire + 8 barras lunares, Manipulador Antiguo):
    **toda la familia y el capstone en un dedo** — +30 % magia, +100 maná, todo lo anterior, los
    regalos del Grimorio a los otros Magos, y lo suyo: **el Ultimate pega un 25 % más**. No se pone
    junto a los otros dos pactos (Boundless Covenant, Covenant of Ruin): los tres llevan el Grimorio.
  - **Regla:** una pieza combinada **no se puede equipar junto a las piezas que absorbió**.
- **Vanilla que cuenta:** todo el daño mágico y de "todo" (Sorcerer / Celestial Emblem, Avenger /
  Destroyer Emblem, pociones de Magic Power), el crítico mágico, y **el maná** (Mana Flower, Magic /
  Celestial Cuffs, pociones de Mana Regeneration): más maná es más hechizos, y cada hechizo es carga.

## 11. 🔁 El bucle de combate

**El ritmo:** elige el elemento para lo que tienes delante → lanza → la carga se llena → **Q cuando
haya a quién** → cambia de elemento para lo siguiente (con Momentum Shift, cada cambio es un Surge).

**Qué elemento, cuándo:**
- **Fuego** para el daño a un solo blanco (+12 % y +15 % a lo que arde); su INFERNO quema a una
  multitud.
- **Hielo** para controlar: ralentiza a todo lo que golpeas y congela a los menores; su BLIZZARD
  congela una sala.
- **Rayo** contra grupos (los arcos) — y su THUNDERSTORM es **el Ultimate contra jefes**: los cinco
  más cercanos al 160 %.
- **Viento** para la economía (maná barato, lanzar rápido) y las filas (atraviesa); su CYCLONE es tu
  **escape**: los aparta, los confunde y te da velocidad.
- **Tierra** para aguantar (+12 defensa, sin retroceso) y contra hordas (la ráfaga); su EARTHQUAKE
  les rompe la armadura (Ichor) antes de la ventana de daño.

**Contra un jefe:** lanza en Fuego o Rayo; con la carga llena, cambia a **Rayo** y desata el
THUNDERSTORM (o a **Tierra** para el Ichor). **Desde Plantera** el Ultimate pega ×1,5 y el cambio
cuesta la mitad; **desde Moon Lord** ×2 y cambias sin descanso. Con **CATACLYSM** el elemento ya no
importa para el Ultimate: salen los cinco — cambia solo por lo que el elemento hace a tus hechizos.

**Contra hordas:** Hielo o Tierra para lanzar, y el Ultimate a 20-32 casillas limpia la sala.

**Cuándo NO desatarlo:** con el jefe invulnerable o fuera del anillo (la carga se gasta igual).

> 📋 **Al morir el jefe**, el medidor de daño crece con la tarjeta **YOUR FIGHT**: golpes
> recibidos, daño recibido y muertes.

## 12. Errores comunes

- ❌ **La Q no hace nada** → la tecla está sin asignar (§3), o te falta carga (`CHARGE 64/100`), o
  descansa (`ON COOLDOWN`).
- ❌ **Busco la Z** → ya no existe: el Ultimate es tu Class Skill.
- ❌ **El elemento no cambia** → la tecla "Change Note / Element" está sin asignar, o está
  descansando (suena un clic).
- ❌ **La carga no sube** → solo la llenan los hechizos que **cuestan maná**; las armas de maldición
  gastan Energía y no cargan.
- ❌ **Mi maestría no pasa de Lv.1** → cuenta los lanzamientos **en el elemento activo**: cambia de
  elemento para subir los otros.
- ❌ **Subo Power para el Ultimate** → su daño es fijo: Power sube tus hechizos, no el Ultimate.
- ❌ **El Hielo no congela al jefe** → los jefes nunca se congelan: se enfrían (15 %, 20 % con Deep
  Freeze).
- ❌ **Morí con la carga llena** → al morir, la carga se vacía. Desátala antes.

---

## 13. Progresión por jefe — PRE-HARDMODE

> ⚠️ **Antes del Muro NO eres Elementalista todavía** — eres un Mago base. No tienes elemento
> activo, carga ni Ultimate. Pero **los bastones elementales ya son tuyos** (cada uno con su
> elemento) y **la rama Elemental también**: sus primeros nodos son daño mágico y defensa para
> cualquier Mago. Tu único objetivo pre-HM: **subir afinidad Elemental** para salir Elementalista.

| Jefe | Arma | Armadura | Accesorios |
|---|---|---|---|
| **King Slime** | **Ember Spark** (antorchas + madera) o el Apprentice Wand del Eternal | Vanilla / mineral del mod | Hermes Boots, Cloud in a Bottle |
| **Eye of Cthulhu** | Ember Spark → **Spark Rod** (King Slime) o **Gale Scepter** (nubes) | Vanilla | Band of Starpower / Panic Necklace → **Attunement Charm** (+ 10 estrellas) |
| **Eater / Brain** | Spark Rod / Gale Scepter; **Boreal Staff** si abres cofres de hielo | Vanilla / Jungle | Attunement Charm |
| **Queen Bee** | Gale Scepter (atraviesa sus abejas); **Granite Core** si bajas al granito | **Emberweave** (para el maná) | Attunement Charm, Mana Flower |
| **Skeletron** | **Magma Tome** (infernal + obsidiana) | Emberweave | Attunement Charm, Obsidian Skull |
| **Deerclops** | Magma Tome / **Elemental Sage Scepter** (Skeletron, 1 de cada 2) | Emberweave | Attunement Charm |
| **Prototype-01** (jefe del mod) | Elemental Sage Scepter | Emberweave | Attunement Charm, Mana Flower, botas + globo |
| **Wall of Flesh** | Elemental Sage Scepter (los cinco por turno) o Magma Tome | Emberweave | Attunement Charm, pociones de Magic Power |

**Cómo invocar a Prototype-01:** el **Corrupted Soul Core** — se lo compras al Eternal por 3 de oro
en cuanto llevas un Soul de clase, o lo crafteas en un yunque con 2 Ancient Battery + 6 Energy
Crystal + 10 Damaged Circuit. Es el cierre de pre-hardmode.

> ✨ **Al matar el Muro te conviertes en Elementalista** y recibes el **Elemental Apprentice Staff
> (34 / 20 t, 5 de maná)**, que dispara tu elemento activo. Aquí empiezan el elemento activo, la
> carga, el Ultimate y la otra mitad de los nodos.

---

## 14. Progresión por jefe — HARDMODE

> Ahora SÍ eres Elementalista: tienes el elemento activo, la carga y el Ultimate. Los desbloqueos de
> tu mecánica: **Profunda al matar Plantera** (Ultimate ×1,5, más alcance, cambio a la mitad),
> **Perfecta al matar Moon Lord** (×2, sin descanso). **Regla de oro:** lanza en el elemento que la
> pelea pide, y desata el Ultimate del que la termina.

| Jefe | Arma | Armadura | Accesorios clave |
|---|---|---|---|
| **Queen Slime** | Elemental Apprentice Staff → **Phoenix Staff** (mitrilo + infernal) | **Attuner** (Adamantita / Titanio + almas de luz): el Ultimate llega antes | Attunement Charm → **Elemental Prism** (Charm + Emblema de Hechicero) |
| **Los Gemelos** | Phoenix Staff: estalla entre los dos | Attuner | Elemental Prism |
| **The Destroyer** | **Storm Orb** (adamantita + almas de luz): salta entre sus segmentos; el Ultimate los alcanza a todos | Attuner | Elemental Prism |
| **Skeletron Prime** | **Glacial Scepter** (adamantita + hielo): congela lo que suelta | Attuner → **Prismatic** (sagradas + almas de luz) | Prism, **Primal Convergence** (Charm + Mana Flower) |
| **Prototype-02** (jefe del mod) | Storm Orb / Glacial Scepter | Prismatic | Prism / Convergence |
| **Plantera** 🔓 Profunda | Storm Orb / Phoenix Staff: sus garfios y sus tentáculos | Prismatic | Con ectoplasma, **Elemental Nexus** (Prism + Convergence): los dos en un hueco y el Ultimate más lejos |
| **Golem** | Glacial / Storm → tras él, **Seismic Scepter** (1 de cada 2) | Prismatic → **Quintessence** (espectral + Nullsteel + almas de vista): el Ultimate más fuerte | Elemental Nexus |
| **Duke Fishron** | Seismic Scepter / **Hurricane Staff** (piratas) | Quintessence | Nexus. THUNDERSTORM contra él; CYCLONE para sus Sharkrons |
| **Empress of Light** | **Grimoire of the Five Elements** (los cinco bastones de hardmode) | Quintessence | Nexus, Celestial Emblem |
| **Lunatic Cultist** | Grimoire of the Five Elements | Quintessence | Nexus |
| **Pilares** | Grimoire → **Cataclysm Staff** (Pilar Nebulosa, 1 de cada 2) | Quintessence | Nexus |
| **Moon Lord** 🔓 Perfecta | Cataclysm Staff → tras él, **Heart of Gaia** | Quintessence | **Eternal Grimoire** → con el Nexus y 8 barras lunares, **Primordial Covenant**: toda la familia en un hueco |

**Cómo invocar a Prototype-02:** el **Awakened Soul Core** — 6 Prototype Core (de Prototype-01) +
3 Almas de Poder + 3 de Vista + 3 de Miedo, en un yunque de Mithril/Oricalco. Después de los tres
mecánicos.

> ✨ **Contra jefes multi-parte (Gemelos, Destructor, Moon Lord):** el Ultimate golpea a cada parte
> dentro del anillo a la vez; el THUNDERSTORM elige las cinco más cercanas.
