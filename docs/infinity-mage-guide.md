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
  del Elementalista, las armas malditas) las puedes usar, pero no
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

El Infinity Tome de la promoción y las otras diez son **el corazón de tu arsenal** (las de vanilla
también lo llenan): armas de **maná puro** que cualquiera puede usar, con la línea **INFINITY** en
su tooltip y una **FIRMA** que rinde más dentro del pozo.

(Los números, las recetas y lo que hace cada una salen del juego, de la 0.12. **Izquierdo** y
**derecho** son los clics; **mantén**, dejar el clic apretado.)

| Cuándo | Arma | Daño | Qué hace | Cómo se consigue |
|---|---|---|---|---|
| Desde el principio | **Mana Spark** | 10 · 4 de maná | **Izquierdo:** Cada hechizo deja una luz sobre tu cabeza, 4 como máximo. **Derecho:** Lánzalas gratis; las 4 vuelan como una estrella | 10 Wood + 3 Fallen Star |
| Desde el principio | **Starlit Wand** | 16 · 8 de maná | Las estrellas quedan donde apuntas, unidas por una línea que corta; la 5.ª estalla | **Mana Spark** + 1 Sapphire/Emerald Staff + 6 Fallen Star |
| Bioma maligno, jungla e Inframundo | **Revenite Scepter** | 17 · 6 de maná | **Izquierdo:** Clavos, 4 como máximo, con rayos entre ellos. **Derecho:** Arráncalos todos | 13 Revenite Bar |
| Bioma maligno, jungla e Inframundo | **Wellspring Tome** | 35 · 16 de maná | Su copa se llena mientras no lanzas; el siguiente hechizo la vacía entera | 1 Ruby/Diamond Staff + 8 Hellstone Bar + 10 Fallen Star |
| Inicio del hardmode | **Infinity Tome** | 38 · 8 de maná | **Izquierdo:** Los talismanes se pegan al enemigo, 6 como máximo. **Derecho:** Quémalos todos; con el 6.º se cierra un sello | Tu regalo al despertar |
| Inicio del hardmode | **Arcane Siphon** | 49 · 16 de maná | **Mantén el izquierdo:** Hasta 3 enemigos en hilos que beben maná para ti | **Wellspring Tome** + 1 Crystal Storm + 8 Soul of Night |
| Tras los jefes mecánicos | **Recursion Scepter** | 56 · 20 de maná | **Izquierdo:** Cristales que persiguen. **Derecho:** Parte en dos cada cristal que vuela, hasta 3 veces | **Starlit Wand** + 1 Rainbow Rod + 6 Hallowed Bar |
| Tras los jefes mecánicos | **Nullsteel Scepter** | 44 · 8 de maná | **Mantén el izquierdo:** Una bola de metal del alma se balancea desde tu cursor | **Revenite Scepter** + 10 Nullsteel Bar |
| Tras Plantera | **Loopstaff** | 64 · 24 de maná | Un anillo que golpea al ir y al volver; atrápalo y pega más | **Recursion Scepter** + 10 Chlorophyte Bar + 6 Ectoplasm |
| Tras Plantera | **Boundless Orb** | 81 · 28 de maná | **Mantén el izquierdo:** Un agujero que arrastra enemigos y crece; suelta y estalla | **Arcane Siphon** + 10 Spectre Bar + 8 Nullsteel Bar |
| Tras el Moon Lord | **Codex of the Infinite** | 71 · 32 de maná | **Mantén el izquierdo:** Se abren puertas detrás de ti, 9 como máximo; suelta y llueven | **Loopstaff** + **Boundless Orb** + 1 Nebula Blaze + 10 Luminite Bar |

En la Sobrecarga, **las gotas que te orbitan disparan** con cada una de tus armas. Lo que disparan
las gotas nunca paga: el sifón y el maná que devuelve una firma solo cuentan en tus propios
hechizos.

**Las vanilla también son tu arsenal:** llenan el pozo, reciben su bono, en la Sobrecarga lanzan
gratis y las gotas disparan con ellas (Water Bolt, Demon Scythe, Crystal Storm, Golden Shower,
Razorblade Typhoon, Nebula Blaze... y hasta el Last Prism mientras lo sostienes). Llenan un
poco menos por lanzamiento que las del Infinito, que pesan más. **Las de otras subclases no**
(bastones del Elementalista, armas malditas): para ti son solo hechizos
—**no llenan el pozo**, no reciben su bono, en la Sobrecarga pagan maná y las gotas no disparan— y
mientras las uses el pozo baja.

> **Contra qué jefe rinde cada arma lo dice el Códice:** en la pestaña **BY RARITY** de cada
> jefe, la columna **TIME** es cuánto tardaría el arma que llevas en la mano en matarlo.

## 10. Armadura y accesorios

**Armaduras:** una escalera: cada set tuyo **se hace con el anterior**. Las piezas sirven a
cualquier Mago; el bono de las tres, desde el segundo set, solo funciona siendo Mago del Infinito.
Los seis de los metales del mod (Soulstone, Animite, Revenite, Wraithite, Aetherium y Nullsteel)
sirven a **cualquier clase**:

| Cuándo | Set | Defensa | Las piezas | Con las tres | De qué se hace |
|---|---|---|---|---|---|
| Desde el principio | **Soulstone** | 10 | +2% de crítico / +2% de daño / +5% de velocidad al moverte | +6% de daño para la clase de tu Alma | 33 Soulstone Bar |
| Desde el principio | **Animite** | 16 | +4% de crítico / +4% de daño / +8% de velocidad al moverte | +10% de daño para la clase de tu Alma y +2 de defensa | el set Soulstone + 27 Animite Bar |
| Bioma maligno, jungla e Inframundo | **Emberweave** | 14 | +6% de crítico mágico y +40 de maná máximo / +8% de daño mágico y +40 de maná máximo / +40 de maná máximo y +8% de velocidad al moverte | -14% de coste de maná, y el maná vuelve mucho más rápido | 36 Jungle Spores + 10 Stinger + 4 Vine |
| Bioma maligno, jungla e Inframundo | **Revenite** | 22 | +6% de crítico / +6% de daño / +10% de velocidad al moverte | +14% de daño y +5% de crítico para la clase de tu Alma, y +4 de defensa | el set Animite + 33 Revenite Bar |
| Inicio del hardmode | **Manaweave** | 27 | +6% de daño mágico y +20 de maná máximo / +9% de daño mágico y el maná vuelve más rápido / +10 de maná máximo y +6% de velocidad al moverte | Tu pozo sube un 20% más rápido y baja un 20% más lento | el set Emberweave + 26 Adamantite/Titanium Bar + 20 Soul of Night |
| Inicio del hardmode | **Wraithite** | 36 | +6% de crítico / +7% de daño / +3% de crítico y +10% de velocidad al moverte | +16% de daño para la clase de tu Alma y +4 de defensa | 48 Wraithite Bar |
| Inicio del hardmode | **Aetherium** | 46 | +8% de crítico / +9% de daño / +4% de daño y +12% de velocidad al moverte | +22% de daño y +6% de crítico para la clase de tu Alma, y +6 de defensa | el set Wraithite + 33 Aetherium Bar |
| Tras los jefes mecánicos | **Everflow** | 33 | +8% de daño mágico y +20 de maná máximo / +12% de daño mágico y el maná vuelve más rápido / +6% de crítico mágico y +8% de velocidad al moverte | Con el pozo rebosando: los hechizos cuestan un 20% menos y pegan un 12% más | el set Manaweave + 31 Hallowed Bar + 26 Soul of Light |
| Tras los jefes mecánicos | **Nullsteel** | 58 | +10% de crítico / +12% de daño / +5% de daño y +14% de velocidad al moverte | +30% de daño y +10% de crítico para la clase de tu Alma, y +8 de defensa | el set Aetherium + 40 Nullsteel Bar |
| Tras Plantera | **Boundless** | 43 | +12% de daño mágico y +30 de maná máximo / +16% de daño mágico y el maná vuelve mucho más rápido / +8% de crítico mágico y +10% de velocidad al moverte | Tu Sobrecarga dura un 25% más, pega un 10% más y deja un cuarto más del pozo | el set Everflow + 20 Spectre Bar + 21 Nullsteel Bar + 20 Soul of Might |

**Accesorios — la familia del pozo:** se funden, y la pieza fundida da lo de sus partes en **un solo
hueco** más su propio regalo (y no se lleva junto a lo que absorbió). La tabla acaba con los que
sirven a toda tu clase:

```
Starwell Charm ─┬─ Siphon Ring ────┐
                └─ Overload Core ──┴─ Infinity Loop ─┐
Eternal Grimoire ─────────────────────────────────────┴─ Boundless Covenant
```

| Accesorio | Qué hace | De qué se hace |
|---|---|---|
| **Starwell Charm** | +10 de maná máximo; los hechizos cuestan un 5% menos. Infinity Mage: tu pozo baja un 15% más lento | 1 Mana Crystal + 10 Fallen Star |
| **Siphon Ring** | +20 de maná máximo; los hechizos cuestan un 5% menos. Infinity Mage: tu pozo sube un 25% más rápido y baja un 15% más lento | **Starwell Charm** + 10 Soul of Light + 8 Crystal Shard |
| **Overload Core** | +10 de maná máximo; +6% de daño mágico; los hechizos cuestan un 5% menos. Infinity Mage: la Sobrecarga dura un 20% más y su eco lleva un 10% más; tu pozo baja un 15% más lento | **Starwell Charm** + 1 Sorcerer Emblem + 10 Soul of Night |
| **Infinity Loop** | +20 de maná máximo; +6% de daño mágico; los hechizos cuestan un 5% menos. Infinity Mage: tu pozo sube un 25% más rápido y baja un 15% más lento; la Sobrecarga dura un 20% más y su eco lleva un 10% más. Un 15% más del pozo sobrevive a la Sobrecarga | **Siphon Ring** + **Overload Core** + 10 Ectoplasm |
| **Boundless Covenant** | +20% de daño mágico, +80 de maná máximo; los hechizos cuestan un 5% menos. Infinity Mage: el pozo sube un 25% más rápido, baja un 15% más lento y pesa un 5% más en cada hechizo; la Sobrecarga dura un 20% más, pega un 10% más, su eco lleva un 10% más y un 15% más del pozo le sobrevive | **Infinity Loop** + **Eternal Grimoire** + 8 Luminite Bar |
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

**Contra hordas:** el Boundless Orb (su agujero los junta y revienta; en la Sobrecarga crece el
doble de rápido), el Recursion Scepter (cada cristal se parte en dos que buscan, hasta 3 veces) y el
Codex (nueve puertas a la vez, y los rayos de sus gotas con el hechizo entero) son tus limpiadores; el final de las gotas remata a los heridos.

**Cuándo NO abrirla:** con el jefe invulnerable o fuera de pantalla (la Sobrecarga tiene tiempo:
no la gastes esperando). Y recuerda: **abrirla gasta el pozo** (entero al principio) y pierdes su
+15 % mientras la rellenas.

> 📋 **Al morir el jefe**, el medidor de daño crece con la tarjeta **YOUR FIGHT**: golpes
> recibidos, daño recibido y muertes. Si mueres mucho, el pozo se vacía con cada muerte.

## 12. Errores comunes

- ❌ **La Q no hace nada** → la tecla está sin asignar (§3).
- ❌ **El pozo no sube** → solo sube con **tu arsenal** (y cuando **pagaste** el maná). Un bastón
  del Elementalista o un arma maldita no llenan (ni un hechizo fallido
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

| Jefe | Armas | Armadura | Accesorios | Cómo |
|---|---|---|---|---|
| **King Slime** | Apprentice Wand (8), Mana Spark (10) | Soulstone (10) | Starwell Charm, Soul of Ember, Hermes Boots, Cloud in a Bottle | Súbete a una plataforma y dispárale hacia abajo |
| **Eye of Cthulhu** | Starlit Wand (16), Mana Spark (10) | Animite (16) | Starwell Charm, Soul of Ember, Band of Starpower | Dispara mientras flota y corre de lado cuando embiste |
| **Eater / Brain** | Starlit Wand (16) | Emberweave (14) | Starwell Charm, Soul of Ember, Band of Regeneration | Devorador: dispara a lo largo de su cuerpo. Cerebro: primero los Creepers |
| **Queen Bee** | Wellspring Tome (35), Revenite Scepter (17) | Emberweave (14) | Starwell Charm, Soul of Ember, Mana Flower | Esquiva sus embestidas arriba y abajo, y dispara mientras flota |
| **Skeletron** | Wellspring Tome (35), Revenite Scepter (17) | Emberweave (14) | Starwell Charm, Soul of Ember, Mana Flower, Obsidian Skull | Primero las manos, luego la cabeza. Acaba antes del amanecer |
| **Deerclops** | Wellspring Tome (35), Revenite Scepter (17) | Emberweave (14) | Starwell Charm, Soul of Ember, Mana Flower, Obsidian Shield | No corras lejos: lejos de todos no se le puede hacer daño |
| **Prototype-01** | Wellspring Tome (35), Revenite Scepter (17) | Emberweave (14) | Starwell Charm, Soul of Ember, Mana Flower, Lightning Boots | Copia TU clase. Sus ataques van en orden y luego descansa con el núcleo al aire: dispárale ahí |
| **Wall of Flesh** | Wellspring Tome (35), Revenite Scepter (17) | Emberweave (14) | Starwell Charm, Crown Shard, Magic Power and Mana Regeneration Potions | Un puente largo por el Inframundo; apunta a los ojos |

**Cómo llamar a Prototype-01:** con el **Corrupted Soul Core**. Lo vende el Eterno por 3 de oro en
cuanto llevas un Alma de clase, o se fabrica en un yunque (2 Ancient Battery + 6 Energy Crystal + 10
Damaged Circuit). Es **cuatro jefes en uno**: toma la forma de TU Alma, así que a ti te sale con una
corona y hechizos, como un Mago. Sus ataques van siempre **en el mismo orden** y al final descansa
**con el núcleo al aire**: ese es tu momento.

**Lo que suelta:** Prototype Core, Soul Alloy, el Soulforged Sabre, el accesorio de su forma (para
ti, **Crown Shard**) y el **Prototype Learning Module**, que da **+5 % de experiencia para siempre**
(uno por personaje).

> ✨ **Al matar el Muro con nivel 20 te conviertes en Mago del Infinito** y recibes el **Infinity Tome (38 /
> 18 t, 8 de maná)**: barato y rápido, llena el pozo por ritmo. Aquí empiezan el pozo, la Q y la
> otra mitad de los nodos del fondo de la rama.

---

## 14. Progresión por jefe — HARDMODE

> Ahora SÍ eres Mago del Infinito: tienes el pozo y la Sobrecarga. Los desbloqueos de tu
> mecánica: **Profunda al matar Plantera** (conservas medio pozo, la Q descansa 5 s), **Perfecta
> al matar Moon Lord** (conservas el pozo entero, 7,5 s de Sobrecarga). **Regla de oro:** llena
> el pozo lanzando sin parar, ábrela cuando el jefe esté a tiro, y no dejes que el pozo se
> enfríe entre Sobrecargas.

| Jefe | Armas | Armadura | Accesorios | Cómo |
|---|---|---|---|---|
| **Queen Slime** | Infinity Tome (38), Arcane Siphon (49) | Manaweave (27) | Siphon Ring, Wings, Sorcerer Emblem | Ten una plataforma por encima de ella; a media vida vuela |
| **The Twins** | Arcane Siphon (49), Infinity Tome (38) | Manaweave (27) | Siphon Ring, Overload Core, Wings, Sorcerer Emblem | De uno en uno: primero Retinazer, que nunca deja de disparar |
| **The Destroyer** | Arcane Siphon (49) | Manaweave (27) | Siphon Ring, Overload Core, Celestial Cuffs | Lo que atraviesa le da a muchos segmentos. Sus sondas sueltan corazones |
| **Skeletron Prime** | Recursion Scepter (56), Arcane Siphon (49) | Everflow (33) | Siphon Ring, Overload Core, Celestial Cuffs, Sorcerer Emblem | Ve a la cabeza, los brazos pueden esperar. Solo de noche |
| **Prototype-02** | Recursion Scepter (56), Nullsteel Scepter (44) | Everflow (33) | Siphon Ring, Overload Core, Celestial Emblem | Se despierta con el Awakened Soul Core, cuando han caído los 3 jefes mecánicos |
| **Plantera** | Recursion Scepter (56), Nullsteel Scepter (44) | Everflow (33) | Siphon Ring, Overload Core, Celestial Emblem, Charm of Myths | Cava una arena ancha en la jungla subterránea antes de romper el bulbo |
| **Golem** | Boundless Orb (81), Loopstaff (64) | Boundless (43) | Infinity Loop, Celestial Emblem, Ankh Shield | Casi no se mueve: aléjate de sus puños |
| **Duke Fishron / Empress of Light** | Boundless Orb (81), Loopstaff (64) | Boundless (43) | Infinity Loop, Celestial Stone, Master Ninja Gear | Duque: en la playa, corre en círculos. Emperatriz: solo de noche |
| **Lunatic Cultist + Pillars** | Boundless Orb (81), Loopstaff (64) | Boundless (43) | Infinity Loop, Celestial Shell, Celestial Emblem | Nunca les des a sus copias. Luego los 4 Pilares: mata a sus ejércitos para bajar los escudos |
| **Moon Lord** | Boundless Orb (81) | Boundless (43) | Infinity Loop, Celestial Shell, Ankh Shield | Dale a cada ojo mientras está abierto: las manos, la cabeza y luego el núcleo |
| **After the Moon Lord** | Codex of the Infinite (71) | Boundless (43) | Eternal Grimoire, Boundless Covenant | La Luminite y los fragmentos de los Pilares hacen tus últimas piezas |

**Cómo llamar a Prototype-02:** con el **Awakened Soul Core**. En hardmode lo vende el Eterno por 12
de oro, o se fabrica con 6 Prototype Core + 3 Soul of Might + 3 Soul of Sight + 3 Soul of Fright.
Suelta el Refined Prototype Core y el Soulforged Greatsaber.

> ✨ **Contra jefes multi-parte (Gemelos, Destructor, Moon Lord):** el Arcane Siphon engancha
> hasta tres partes y bebe de todas, y los cristales del Recursion Scepter buscan cada una la suya:
> el pozo se llena solo.
