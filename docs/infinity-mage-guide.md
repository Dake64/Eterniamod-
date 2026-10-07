# Guía del Mago del Infinito (Infinity Mage)

Guía completa para jugar al Mago del Infinito de cero, como si vieras un vídeo de cómo se juega.
Todos los números salen del código a fecha de esta guía; si el balance se ajusta, revísalos.

> Estado al 26-09-2026: **subclase terminada** (la cuarta, y la primera del Mago), jugada y rehecha
> en vivo por el dueño. El pozo y la
> Sobrecarga con su eco, la rama Infinity escrita hasta su keystone nueva (PERPETUUM), la
> escalera de tres sets, la familia de accesorios que se funde y las ocho armas del arsenal con
> sus firmas están en la 0.5. En la 0.6: **el pozo es de tus armas** (las del Infinito y las
> vanilla lo llenan; las de otras subclases no), **las del Infinito cuestan el doble de maná**,
> **tu maná máximo propio es la mitad**, el pozo sobre tu cabeza es **una gota de maná**, y la
> **Sobrecarga es nueva**: la gota revienta en gotas que te orbitan, disparan con tus hechizos, te
> protegen con tu maná y caen sobre los enemigos al final.

---

## 1. Qué eres

El Mago del Infinito es **el Mago de siempre, mejorado** — no un mago con truco. No cambias de
elemento, no te maldices, no levantas muertos: lanzas hechizos, y lanzar te hace lanzar más y
mejor. Tu identidad es:
**lanzar tus armas → llenar el pozo → que el pozo lleno las haga pegar más → abrir la
Sobrecarga Arcana → lanzar gratis, más fuerte y DOS VECES.**

- **Tu pozo es de tus armas** (tu **arsenal**): las **del Infinito** (§9: las ocho y el Infinity
  Tome), **las vanilla** y cualquier arma mágica que no sea de otra subclase. Solo ellas lo
  llenan y reciben su fuerza y la de la Sobrecarga. Las armas de **otras subclases** (los bastones
  del Elementalista, las armas malditas, los libros del Nigromante) las puedes usar, pero no
  llenan el pozo y mientras las usas se va vaciando. Tu tooltip te lo dice en cada arma mágica.
- **El pozo (OVERFLOW)** va de 0 a 100: cada lanzamiento de tu arsenal lo llena (§4). **Cuanto
  más lleno, más pega tu arsenal**: hasta **+15 %** con el pozo al tope.
- **La Q con el pozo lleno abre la SOBRECARGA ARCANA** (§5): 5 s en los que tu arsenal lanza
  **gratis** y pega un **cuarto más**, la gota revienta en **gotas que te orbitan** (más con cada
  hechizo) y **disparan con cada hechizo**, tu maná te sirve de **escudo**, y al cerrarse las
  gotas **caen sobre los enemigos**.
- **El maná cuenta:** las armas del Infinito cuestan mucho maná (el doble desde la 0.6). La
  eficiencia (−15 % de la subclase, la familia, el árbol) y las devoluciones (Star Tithe, Siphon,
  Loop) son lo que las hace sostenibles.
- Al promover ganas además **−15 % de coste de maná y +20 de maná máximo** fijos.
- Lo verás todo: sobre tu cabeza hay **una gota de maná que se llena** (el pozo) con lo que vale
  ahora (`+12% MAGIC DMG`), la etiqueta **BRIMMING** al 90 % y **OVERLOAD READY** al 100 %; en la
  Sobrecarga la gota se vuelve blanco-azul y se vacía con el tiempo, con los segundos, `FREE
  CASTS`, el daño, las gotas (`DROPS 3/5`) y el `MANA SHIELD`. En el cuerpo: una sombra tenue con
  el pozo rebosando, estelas y contorno en la Sobrecarga, y a tu alrededor: las gotas. En
  multijugador los demás ven tu Sobrecarga y tus gotas.

## 2. Cómo te conviertes en Mago del Infinito

**Antes de hardmode NO eres Mago del Infinito** — eres un Mago base. Te conviertes al **matar
el Muro de Carne con nivel 20**, y la subclase la decide tu **afinidad más alta** entre las del Mago
(Elemental, Curse, **Infinity**, Shadow, Arcane).

- Para salir Mago del Infinito, tu **afinidad de Infinity** debe ser la mayor.
- La subes gastando puntos de pasiva en la **rama Infinity** del árbol del Mago.
- Antes del Muro, habla con el **Eternal → "Read my soul"**: te dice hacia qué subclase vas.

> **Durante todo pre-hardmode: sube la rama Infinity.** Es lo que garantiza salir Mago del
> Infinito — y **ya trabaja antes de la promoción**: cada nodo da maná, eficiencia o daño mágico
> a cualquier Mago, y la afinidad da **+1 de maná máximo por cada 4 puntos** (hasta +25). Lo que
> la promoción añade es el pozo, la Sobrecarga y la otra mitad de cada nodo del fondo de la rama.

## 3. ⚙️ Configuración obligatoria (no te la saltes)

tModLoader **no asigna la tecla de skill automáticamente**. Ve a
`Esc → Controles → "Class Skill"`. Si está en blanco, asígnale una tecla. Sin esto, la
Sobrecarga no se abre nunca y parece rota. *(Es el error #1 de todo el mundo.)*

La tecla **P** abre tu menú (Soul / Stats / Passives / Codex en pestañas).

## 4. El pozo — cómo se llena el Overflow

Pozo de **0 a 100**. Regla de oro:

> **Se llena cuando PAGAS maná por un hechizo de tu arsenal** (las del Infinito, las vanilla, las
> que no son de otra subclase). Un hechizo que no pudiste pagar no cuenta; el de otra subclase tampoco.

| Qué | Cuánto |
|---|---|
| Cada lanzamiento de tu arsenal | **4 + 0,075 por punto de maná** que cueste (la Mana Spark de 4 → 4,3; el Wellspring Tome de 16 → 5,2; el Codex de 32 → 6,4) |
| Silencio | tras **1,5 s sin lanzar tu arsenal** empieza a bajar: de lleno a vacío en unos 14 s |
| Durante la Sobrecarga | **sellado**: lanzar no llena (la Sobrecarga ya es el pozo abierto) |

**Por ritmo y por peso:** un arma barata lo llena porque lanzas mucho; una cara porque cada
lanzamiento pesa. Lanzando sin parar, tus armas lo llenan en 6-8 s. Mientras sigas lanzando
**no baja**; si cambias a otra arma, cuenta como silencio.

Multiplicadores del llenado: Spellweaver ×1,15 y Wellspring ×1,15 (árbol), Manaweave ×1,2
(set), Siphon Ring / Infinity Loop / Boundless Covenant ×1,25. Lo que baja en silencio: Deep
Reservoir ×0,8 (árbol), Manaweave ×0,8, cualquier pieza de la familia ×0,85.

**Lo que vale:** el pozo pesa sobre **tu arsenal** (en la mano), en proporción: medio pozo = +7,5 %, lleno
= +15 % (el Eternal Grimoire y el Boundless Covenant suben el tope +5 %). Al **90 %** está
**rebosando** (BRIMMING): ahí leen los sets, varios nodos y varias firmas. Al llenarse suena una
campanada y la gota marca **OVERLOAD READY**.

## 5. La Q — la Sobrecarga Arcana

**SOBRECARGA ARCANA** (Q con el pozo al 100 %), **5 s**. La gota de tu cabeza **revienta**:

- **LAS GOTAS:** la gota se rompe en **gotas de maná que te orbitan**. Empieza con **1** y **cada
  hechizo de tu arsenal suma otra** (el *crescendo*): hasta **3**, **4 desde Plantera**, **5 desde
  Moon Lord**. Premia no dejar de lanzar.
- **EL ECO, AHORA VISIBLE:** con **cada hechizo** de tu arsenal, **cada gota lista dispara un rayo
  de maná que persigue** al enemigo más cercano (40 bloques de alcance). Cada rayo lleva el **40 %
  del eco** (el eco es el 35 % del hechizo: cada rayo ≈ 14 %; con 5 gotas, +70 % por hechizo).
  Cada gota descansa un tercio de segundo entre rayos. Twin Cast +15 % de eco, Overload Core /
  Infinity Loop / Covenant +10 %; con el **Codex of the Infinite** los rayos llevan el hechizo
  **entero** (no un tercio).
- **ESCUDO DE MANÁ:** como tus hechizos son gratis, tu maná te protege: **la mitad de cada golpe se
  paga con maná** en vez de vida (se ve `-X mana` y un destello). Sin maná, el golpe va a la vida.
- **EL FINAL:** cuando la Sobrecarga se cierra, **las gotas se lanzan** contra los enemigos cercanos
  (una a cada uno mientras haya) y **revientan**, cada una por el **60 %** de tu último hechizo.
- **Tu arsenal lanza gratis** (coste de maná 0) y pega **+25 %** (Overcharge +10 %, Boundless
  +10 %, Covenant +10 %); las armas de otras subclases pagan normal.
- **+20 de regeneración de maná**, lleves lo que lleves.
- El pozo se gasta al abrirla (lo que conserva depende del nivel, §6) y queda sellado mientras
  corre; la tecla descansa **10 s** (5 s desde Plantera).

Siempre te avisa qué pasa:
- `OVERFLOW 64/100` → te falta llenar
- `ON COOLDOWN` → la tecla está descansando
- `OVERLOAD 3.2 s` → ya estás en ella (pulsar no la reinicia)
- `ARCANE OVERLOAD` → ¡abierta! · `OVERLOAD ENDS` → se cerró

## 6. Los 3 niveles de tu mecánica (crecen con el mundo)

| Nivel | Se desbloquea | Al abrir la Sobrecarga | Duración | Descanso de la Q | Gotas máx. |
|---|---|---|---|---|---|
| **Despierta** | Muro de Carne | **Quema el pozo entero** | 5 s | 10 s | 3 |
| **Profunda** | Plantera | **Conserva la mitad** del pozo | 5 s | **5 s** | **4** |
| **Perfecta** | Moon Lord | **Conserva el pozo entero** | **7,5 s** | 5 s | **5** |

Residual Charge (+25 %), Boundless (+25 %) y la Infinity Loop / Covenant (+15 %) suman a lo que
se conserva. En Perfecta, con el pozo intacto y el descanso corto, **la Sobrecarga vuelve cada
pocos segundos**: el maná de verdad da la vuelta.

> 🔔 **Cómo te enteras:** al morir Plantera (y luego Moon Lord), unos dos segundos después se
> repite la ceremonia del Despertar con el rótulo **YOUR MECHANIC DEEPENS** y una línea con lo
> que cambió (`HALF THE WELL SURVIVES the Arcane Overload` / `The WELL NEVER EMPTIES`); el chat
> lo repite. Sale una sola vez por personaje y por nivel.

## 7. El árbol de pasivas (rama Infinity)

Diecinueve nodos escritos a mano y la keystone. Los ocho primeros son maná y poder de Mago; los
once nuevos dan **cada uno** su parte de Mago normal **y** una vuelta del bucle al Mago del
Infinito promovido.

| Nodo | Coste | Qué hace |
|---|---|---|
| Infinite Pages | 1 | +4 % eficiencia de maná |
| Endless Wisdom | 1 | +10 maná |
| Limit Break | 2 | +15 % daño mágico |
| Boundless Mana | 2 | +15 maná |
| Eternal Flow | 3 | +5 % eficiencia de maná |
| Mana Font | 3 | +15 maná |
| Overflow | 3 | +5 % eficiencia de maná |
| Infinite Well | 4 | +4 regeneración de maná |
| **Spellweaver** | 4 | +3 % daño mágico · el pozo se llena un 15 % más rápido |
| **Deep Reservoir** | 4 | +10 maná · el pozo baja un 20 % más lento |
| **Font of Power** | 5 | +8 % daño mágico |
| **Surging Well** | 5 | +3 regeneración · con medio pozo o más, +10 % daño mágico |
| **Arcane Momentum** | 5 | +4 % eficiencia · rebosando, +5 regeneración de maná |
| **Long Burn** | 6 | +10 maná · la Sobrecarga dura un 25 % más (+1,25 s) |
| **Overcharge** | 6 | +5 % daño mágico · la Sobrecarga pega un 10 % más |
| **Twin Cast** | 6 | +4 % crítico mágico · el eco (los rayos de las gotas) lleva un 15 % más |
| **Wellspring** | 7 | +15 maná · el pozo se llena un 15 % más rápido |
| **Residual Charge** | 7 | +5 % eficiencia · un cuarto más del pozo sobrevive a la Sobrecarga |
| **Second Wind** | 7 | +4 regeneración · al cerrarse la Sobrecarga te devuelve 100 de maná |
| **Perpetuum** (keystone) | 8 | Cada hechizo lanzado en la Sobrecarga la alarga 0,15 s (tope +3 s); al cerrarse, el pozo vuelve **a la mitad** |

Los ocho primeros cuestan 19 puntos; los once nuevos 62 y la keystone 8: **89 en total**.

**Orden sugerido:** los ocho primeros antes del Muro (maná y daño para cualquier Mago), luego
**Spellweaver** y **Deep Reservoir** en cuanto promuevas (el pozo es tu vida los primeros días),
**Surging Well** (con medio pozo ya pagas), **Long Burn** y **Overcharge** cuando la Sobrecarga
empiece a volver seguido (Plantera), **Residual Charge** y **Second Wind** para encadenarla, y
la keystone al final. **Esta keystone no tiene precio** (la vieja, Endless Well, era "−30 %
coste, −14 % daño": quitaba daño a la subclase cuyo bucle entero es pegar más; si la tenías, sus
puntos vuelven al cargar).

## 8. Stats — qué subir

**Afinidad de Infinity primero** (define la subclase y da +1 de maná por cada 4 puntos). Después
**Power** (+0,25 % de daño de todo por punto: multiplica todo lo que el pozo y la Sobrecarga
suman) y **Focus** (+3 de maná máximo por punto y +1 de regeneración cada 2): el maná sigue
importando fuera de la Sobrecarga. **Precision** sí sirve (+0,1 % de crítico por punto: los
hechizos críticos cuentan, a diferencia del aura del Escudero). **Vitality** para no morir: al
morir el pozo se vacía y la Sobrecarga se cierra.

## 9. Armas por etapa — el arsenal del Infinito

Estas ocho (y el Infinity Tome de la promoción) son **el corazón de tu arsenal** (también lo
llenan las vanilla): armas de **maná puro**, una por etapa, que cualquiera puede usar,
con la línea **INFINITY** y una **FIRMA** en su tooltip que rinde más dentro del pozo. Todas
se craftean.

| Etapa | Arma (receta) | Daño · maná · ritmo | Firma |
|---|---|---|---|
| Inicio | **Mana Spark** (10 madera + 3 estrellas caídas, mesa de trabajo) | 10 · 4 · 20 t | **KINDLE:** cada quinto lanzamiento es gratis |
| Tras el primer jefe | **Starlit Wand** (8 estrellas caídas + 6 zafiros, yunque) | 16 · 8 · 22 t | **STAR TITHE:** cada muerte te devuelve 16 de maná (y 4 de Overflow al Mago del Infinito) |
| Infierno | **Wellspring Tome** (12 infernal + 8 obsidiana + 10 estrellas, yunque) | 35 · 16 · 24 t | **OVERFILL:** lanzado con el maná lleno (o con el pozo rebosando), atraviesa dos enemigos más |
| Promoción | **Infinity Tome** (recompensa del Muro al promover) | 26 · 8 · 18 t | — (páginas de maná: el tomo que enseña el pozo, barato y rápido) |
| Primeras almas | **Arcane Siphon** (8 almas de luz + 8 de noche + 12 cristal, yunque de mitrilo) | 49 · 16 · 20 t | **SIPHON:** cada golpe devuelve 4 de maná (y 1 de Overflow); golpea a dos |
| Mecánicos | **Recursion Scepter** (12 Hallowed + 8 almas de vista) | 56 · 20 · 22 t | **RECURSION:** el rayo que mata se parte en dos esquirlas que buscan (tres con el pozo rebosando) |
| Plantera | **Loopstaff** (14 clorofita + 6 ectoplasma) | 64 · 24 · 24 t | **LOOP:** el rayo va y **vuelve** a tu mano atravesando a los enemigos (golpea en los dos pasos); atrapado, te devuelve la mitad de su maná |
| Golem | **Boundless Orb** (12 espectral + 8 Nullsteel) | 81 · 28 · 26 t | **SINGULARITY:** cada sexto lanzamiento suelta además una singularidad que arrastra a los enemigos (no a los jefes) y revienta por el **triple** (cada tercero en la Sobrecarga) |
| Moon Lord | **Codex of the Infinite** (12 luminita + 10 nebulosa, Manipulador Antiguo) | 71 ×3 · 32 · 22 t | **PERPETUAL:** tres rayos en abanico; en la Sobrecarga los rayos de sus gotas llevan el hechizo **entero** |

Los tiempos son ticks por lanzamiento (60 = 1 s). Los **rayos de las gotas nunca pagan**: el
diezmo, el sifón y el reembolso del Loop solo cuentan en tus hechizos.

**Cada arma dispara su propio proyectil**, para que al verla disparar sepas cuál es: la Mana Spark
una chispa que crepita (el quinto disparo, el gratis, sale más grande), la Starlit Wand una
estrella dorada que gira (al matar, sus chispas vuelan hacia ti), el Wellspring Tome una gota de
maná que tiembla (más grande con el maná lleno, y salpica), el Arcane Siphon una garra violeta (al
golpear, un hilo de luz vuelve a tu mano), el Recursion Scepter un cristal que se rompe en
esquirlas, el Loopstaff un anillo que va y vuelve, el Boundless Orb un orbe que gira, el Codex tres
runas distintas y el Infinity Tome una página de maná. En la Sobrecarga, **las gotas que te
orbitan disparan** con cada uno.

**Las vanilla también son tu arsenal:** llenan el pozo, reciben su bono, en la Sobrecarga lanzan
gratis y las gotas disparan con ellas (Water Bolt, Demon Scythe, Crystal Storm, Golden Shower,
Razorblade Typhoon, Nebula Blaze... y hasta el Last Prism mientras lo sostienes). Llenan un
poco menos por lanzamiento que las del Infinito, que pesan más. **Las de otras subclases no**
(bastones del Elementalista, armas malditas, libros del Nigromante): para ti son solo hechizos
—**no llenan el pozo**, no reciben su bono, en la Sobrecarga pagan maná y las gotas no disparan— y
mientras las uses el pozo baja.

> **Contra qué jefe rinde cada arma lo dice el Códice:** en la pestaña **BY RARITY** de cada
> jefe, la columna **TIME** es cuánto tardaría el arma que llevas en la mano en matarlo.

## 10. Armadura y accesorios

- **Pre-HM:** el set de Mago del mod es **Emberweave** (esporas de la jungla + aguijones, yunque;
  −14 % coste de maná y mucha regeneración con el set), o vanilla de mago (Jungle, Meteor).
- **Hardmode — la escalera del Mago del Infinito (tres sets):** cada uno toca **una mitad
  distinta del bucle**, y el bonus de set solo funciona si eres Mago del Infinito (las piezas dan
  poder de Mago a cualquiera).
  1. **Manaweave** (10/16/12 Adamantita o Titanio + 6/8/6 Almas de Noche; 27 def, rareza rosa)
     — *el pozo*: se llena un **20 % más rápido** y baja un **20 % más lento**. El **sombrero de
     mago** morado con su runa dorada: la silueta del Mago de siempre. Desde que entras a
     Hardmode.
  2. **Everflow** (12/18/14 Hallowed + 8/10/8 Almas de Luz; 33 def, rareza violeta) — *el
     borde*: con el pozo **rebosando**, −20 % coste y **+12 % daño**. Desde los mecánicos.
  3. **Boundless** (8/12/8 barras espectrales + 8/12/10 Nullsteel + 6/8/6 Almas de Poder; 43 def,
     rareza cian) — *la Sobrecarga*: dura un **25 % más**, pega un **10 % más** y conserva **un
     cuarto más** del pozo (a nivel Plantera sales de ella con tres cuartos de pozo). La diadema
     bajo un **halo**, azul-blanco luminoso, con capa. Desde Golem: la definitiva pre-Moon Lord.
- **Accesorios — la familia del pozo (se funde en uno):**

  ```
  Starwell Charm ─┬─ Siphon Ring ────┐
                  └─ Overload Core ──┴─ Infinity Loop ─┐
  Eternal Grimoire ─────────────────────────────────────┴─ Boundless Covenant
  ```

  - **Starwell Charm** (Cristal de Maná + 10 estrellas caídas, yunque): +10 maná, −5 % coste; el
    pozo baja un 15 % más lento. **Funciona pre-HM** (el maná es de cualquier Mago).
  - **Siphon Ring** (Charm + 10 Almas de Luz + 8 cristal): lo del Charm, +10 maná más, y **el
    pozo se llena un 25 % más rápido**.
  - **Overload Core** (Charm + Emblema de Hechicero + 10 Almas de Noche): lo del Charm, +6 % daño
    mágico, **la Sobrecarga dura un 20 % más y su eco lleva un 10 % más**.
  - **Infinity Loop** (Ring + Core + 10 ectoplasma; post-Plantera): **los dos en un hueco** (el
    Charm contado una vez) y lo suyo: **un 15 % más del pozo sobrevive a la Sobrecarga**.
  - **Eternal Grimoire** (capstone del Mago, post-Moon Lord): +14 % magia, +60 maná, y sirve a
    las cuatro mecánicas del Mago — a ti, el pozo pesa **un 5 % más** sobre cada hechizo.
  - **Boundless Covenant** (Loop + Eternal Grimoire + 8 barras lunares, Manipulador Antiguo):
    **toda la familia y el capstone en un dedo** — +20 % magia, +80 maná, todo lo anterior, los
    regalos del Grimorio a los otros Magos, y lo suyo: **la Sobrecarga pega un 10 % más**.
  - **Regla:** una pieza combinada **no se puede equipar junto a las piezas que absorbió**.
- **Vanilla que cuenta:** todo el daño mágico y de "todo" (Sorcerer / Celestial Emblem, Avenger /
  Destroyer Emblem, Magic Cuffs / Celestial Cuffs, pociones de Magic Power y Mana Regeneration),
  el crítico mágico y el maná. **Mana Flower / Celestial Cuffs** encajan especialmente: fuera de
  la Sobrecarga el maná sigue siendo tu límite.

## 11. 🔁 El bucle de combate

**El ritmo:** lanza sin parar → el pozo sube (y no baja mientras lances) → cada hechizo pega más
cuanto más lleno → **al 100 %, Q** → 5 s de hechizos gratis y un cuarto más fuertes, con
las gotas creciendo y disparando con cada uno → al cerrarse las gotas caen sobre los enemigos y
sales con el maná lleno (la regeneración de la Sobrecarga) → vuelve a llenar.

**Contra un jefe:** abre la Sobrecarga en su fase vulnerable o cuando se queda quieto, y **no
dejes de lanzar**: cada hechizo suma una gota, y con todas las gotas cada hechizo pega mucho más.
El escudo de maná te deja aguantar golpes mientras tanto (guarda maná para él). **Desde Plantera** conservas medio pozo y la Q descansa 5 s: la Sobrecarga vuelve
en cuanto rellenas la otra mitad. **Desde Moon Lord** el pozo no se vacía: Sobrecarga, 5 s de
descanso, y otra vez. Con **Perpetuum** cada hechizo la alarga y al cerrarse el pozo queda a la
mitad.

**Contra hordas:** el Boundless Orb (singularidad cada tercer lanzamiento en la Sobrecarga), el
Recursion Scepter (las muertes se parten en esquirlas que buscan) y el Codex (tres rayos, y los rayos de
sus gotas con el hechizo entero) son tus limpiadores; el final de las gotas remata a los heridos.

**Cuándo NO abrirla:** con el jefe invulnerable o fuera de pantalla (la Sobrecarga tiene tiempo:
no la gastes esperando). Y recuerda: **abrirla gasta el pozo** (entero al principio) y pierdes su
+15 % mientras la rellenas.

> 📋 **Al morir el jefe**, el medidor de daño crece con la tarjeta **YOUR FIGHT**: golpes
> recibidos, daño recibido y muertes. Si mueres mucho, el pozo se vacía con cada muerte.

## 12. Errores comunes

- ❌ **La Q no hace nada** → la tecla está sin asignar (§3).
- ❌ **El pozo no sube** → solo sube con **tu arsenal** (y cuando **pagaste** el maná). Un bastón
  del Elementalista, un arma maldita o un libro del Nigromante no llenan (ni un hechizo fallido
  por falta de maná); el tooltip de cada arma te lo dice.
- ❌ **El pozo baja solo** → llevas más de 1,5 s sin lanzar. Sigue lanzando, o Deep Reservoir /
  Manaweave / la familia lo frenan.
- ❌ **Sale `OVERFLOW 87/100`** → casi: la Sobrecarga pide el pozo **lleno**.
- ❌ **Lancé en la Sobrecarga y el pozo no subió** → está sellado a propósito: la Sobrecarga es
  el pozo abierto. Con Perpetuum, lanzar la **alarga**.
- ❌ **Las gotas no disparan** → solo responden a **tu arsenal** (no a las armas de otras
  subclases), y cada gota descansa un tercio de segundo entre rayo y rayo: con un arma muy rápida
  no disparan con cada hechizo.
- ❌ **Los rayos de las gotas no me devolvieron maná** → nunca pagan: el diezmo, el sifón y el
  Loop cuentan en tus hechizos.
- ❌ **El escudo no me protegió** → paga con maná: si te quedaste sin maná, el golpe va a la vida.
- ❌ **Subes stats que no sean Infinity / Power** → la afinidad decide la subclase y da maná;
  Power multiplica todo lo demás.
- ❌ **Morí con el pozo lleno** → al morir el pozo se vacía y la Sobrecarga se cierra. Se vuelve a
  llenar.

---

## 13. Progresión por jefe — PRE-HARDMODE

> ⚠️ **Antes del Muro NO eres Mago del Infinito todavía** — eres un Mago base. No tienes pozo ni
> Sobrecarga. Pero **la rama Infinity ya es tuya**: sus ocho primeros nodos son maná, eficiencia
> y daño mágico para cualquier Mago, y la afinidad te da maná. Tu único objetivo pre-HM: **subir
> afinidad de Infinity** para salir Mago del Infinito, y **maná + daño mágico** en el cuerpo.

| Jefe | Arma | Armadura | Accesorios |
|---|---|---|---|
| **King Slime** | **Mana Spark** (madera + 3 estrellas) o el Apprentice Wand del Eternal | Vanilla / mineral del mod | Hermes Boots, Cloud in a Bottle, **Starwell Charm** en cuanto tengas un Cristal de Maná |
| **Eye of Cthulhu** | Mana Spark → **Starlit Wand** tras él (estrellas + zafiros) | Vanilla | Starwell Charm, Band of Starpower / Panic Necklace |
| **Eater / Brain** | Starlit Wand, Vilethorn / Crimson Rod | Vanilla / Jungle | Starwell Charm, Band of Regeneration |
| **Queen Bee** | Starlit Wand → **Wellspring Tome** en cuanto piques infernal (12 infernal + 8 obsidiana + 10 estrellas) | **Emberweave** (esporas + aguijones: −14 % coste) | Starwell Charm, Mana Flower |
| **Skeletron** | Wellspring Tome | Emberweave | Mana Flower, Obsidian Skull |
| **Deerclops** | Wellspring Tome, **Water Bolt** (la mazmorra ya está abierta) | Emberweave | Mana Flower |
| **Prototype-01** (jefe del mod) | Wellspring Tome / Demon Scythe | Emberweave | Starwell Charm, Mana Flower, botas + globo |
| **Wall of Flesh** | Wellspring Tome (con el maná lleno atraviesa a tres: ideal contra la pared) / Demon Scythe | Emberweave | Starwell Charm, Mana Flower, pociones de Magic Power y Mana Regeneration |

**Cómo invocar a Prototype-01:** el **Corrupted Soul Core** — se lo compras al Eternal por 3 de oro
en cuanto llevas un Soul de clase, o lo crafteas en un yunque con 2 Ancient Battery + 6 Energy
Crystal + 10 Damaged Circuit. Es el cierre de pre-hardmode.

> ✨ **Al matar el Muro con nivel 20 te conviertes en Mago del Infinito** y recibes el **Infinity Tome (26 /
> 18 t, 8 de maná)**: barato y rápido, llena el pozo por ritmo. Aquí empiezan el pozo, la Q y la
> otra mitad de los nodos del fondo de la rama.

---

## 14. Progresión por jefe — HARDMODE

> Ahora SÍ eres Mago del Infinito: tienes el pozo y la Sobrecarga. Los desbloqueos de tu
> mecánica: **Profunda al matar Plantera** (conservas medio pozo, la Q descansa 5 s), **Perfecta
> al matar Moon Lord** (conservas el pozo entero, 7,5 s de Sobrecarga). **Regla de oro:** llena
> el pozo lanzando sin parar, ábrela cuando el jefe esté a tiro, y no dejes que el pozo se
> enfríe entre Sobrecargas.

| Jefe | Arma | Armadura | Accesorios clave |
|---|---|---|---|
| **Queen Slime** | Infinity Tome / **Arcane Siphon** (almas + cristal) | **Manaweave** (Adamantita/Titanio + Almas de Noche): el pozo se llena más rápido y baja más lento | Starwell Charm → **Siphon Ring** (Charm + almas de luz + cristal) |
| **Los Gemelos** | Arcane Siphon (el sifón te mantiene el maná) | Manaweave | Siphon Ring, **Overload Core** (Charm + Emblema de Hechicero + almas de noche) |
| **The Destroyer** | Arcane Siphon — cada segmento que atraviesa bebe maná y Overflow | Manaweave | Siphon Ring + Overload Core |
| **Skeletron Prime** | **Recursion Scepter** (Hallowed + almas de vista) con los tres mecánicos | Manaweave → **Everflow** (Hallowed + almas de luz): con el pozo rebosando, −20 % coste y +12 % daño | Siphon Ring, Overload Core, Celestial Cuffs |
| **Prototype-02** (jefe del mod) | Recursion Scepter | Everflow | Siphon Ring, Overload Core |
| **Plantera** 🔓 Profunda | Recursion Scepter → **Loopstaff** tras ella (clorofita + ectoplasma) | Everflow | Con ectoplasma, **Infinity Loop** (Ring + Core): los dos en un hueco y +15 % del pozo conservado |
| **Golem** | Loopstaff (el Loop atraviesa sus puños a la ida y a la vuelta) | Everflow → **Boundless** (espectral + Nullsteel + almas de poder): la Sobrecarga más larga, más fuerte, y más pozo conservado | Infinity Loop, Celestial Emblem |
| **Duke Fishron** | **Boundless Orb** (espectral + Nullsteel) | Boundless | Infinity Loop. Sus embestidas no dejan quieto a nadie: la singularidad para sus Sharkrons |
| **Empress of Light** | Boundless Orb / Loopstaff | Boundless | Infinity Loop, Celestial Cuffs |
| **Lunatic Cultist** | Boundless Orb | Boundless | Infinity Loop |
| **Pilares** | Boundless Orb — en la Sobrecarga, una singularidad cada tercer lanzamiento limpia las hordas | Boundless | Infinity Loop |
| **Moon Lord** 🔓 Perfecta | Boundless Orb → tras él, **Codex of the Infinite** (luminita + nebulosa): tres rayos y, en la Sobrecarga, cinco gotas que disparan el hechizo entero | Boundless | **Eternal Grimoire** → con la Infinity Loop y 8 barras lunares, **Boundless Covenant**: toda la familia en un hueco |

**Cómo invocar a Prototype-02:** el **Awakened Soul Core** — 6 Prototype Core (de Prototype-01) +
3 Almas de Poder + 3 de Vista + 3 de Miedo, en un yunque de Mithril/Oricalco. Después de los tres
mecánicos.

> ✨ **Contra jefes multi-parte (Gemelos, Destructor, Moon Lord):** el Arcane Siphon bebe de cada
> parte que atraviesa, y el Recursion Scepter parte cada muerte en esquirlas que buscan la
> siguiente: el pozo se llena solo.
