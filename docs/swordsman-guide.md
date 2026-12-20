# Guía del Espadachín (Swordsman)

Guía completa para jugar al Espadachín de cero, como si vieras un vídeo de cómo se juega.
Todos los números salen del código a fecha de esta guía; si el balance se ajusta, revísalos.

---

## 1. Qué eres

El Espadachín es el **maestro del sangrado**. Tu identidad no es un golpe fuerte — es:
**hacer sangrar → acumular esa sangre en una gota (el Rastro Carmesí) → gastarla en una
Ejecución** que revienta a todo lo que sangra a tu alrededor.

## 2. Cómo te conviertes en Espadachín

**Antes de hardmode NO eres Espadachín** — eres un Guerrero base. Te conviertes al **matar el
Muro de Carne con nivel 20**, y la subclase la decide tu **afinidad más alta**.

- Para salir Espadachín, tu **afinidad de Sangrado** debe ser la mayor.
- La subes gastando puntos de pasiva en la **rama de Sangrado**.
- Antes del Muro, habla con el **Eternal → "Read my soul"**: te dice hacia qué subclase vas.

> **Durante todo pre-hardmode: sube la rama de Sangrado.** Es lo que garantiza salir Espadachín.

## 3. ⚙️ Configuración obligatoria (no te la saltes)

tModLoader **no asigna la tecla de skill automáticamente**. Ve a
`Esc → Controles → "Class Skill"`. Si está en blanco, asígnale una tecla. Sin esto, tu
habilidad no hace nada y parece rota. *(Es el error #1 de todo el mundo.)*

La tecla **P** abre tu menú (Soul / Stats / Passives / Codex en pestañas). (Era la M hasta el
19-09-2026: la M es el mapa completo del juego, y una sola pulsación abría los dos.)

## 4. La gota — cómo se carga el Rastro Carmesí

Va de **0 a 100** y se ve como una **gota de sangre** al lado de tu personaje, a la altura de la
cabeza (desde el 2026-12-19; antes era una barra). Se llena desde abajo y se pone más oscura y
espesa, con coágulos, cuanto más tienes; **cada 20 cae una gota más a su lado**, cada una de otro
tamaño (sola en 0, rodeada de sangre en 100). Desde 35 escurre por delante; debajo, el número.
Regla de oro:

> **Solo cobras de sangre que YA está corriendo.** El golpe que *abre* la herida no da nada.

| Fuente | Cuánto |
|---|---|
| Golpear a un enemigo **que ya sangra** | **+3** (máx. 2 cobros cada medio segundo) |
| Cada segundo, por enemigo sangrando por tu herida | **+1** (tope 3 enemigos) |

Más **+1 por Milestone**, y luego multiplicadores (accesorios, armadura, nivel de mecánica).

Enemigos que matas de un golpe **no dan nada** (nunca llegaron a sangrar). Es un recurso que
**construyes durante la pelea**, no algo que esté siempre lleno.

## 5. La Q — Ejecución Carmesí

- **Cuesta 70.** (Era 50; subido en el playtest del 12-09-2026: la barra se llenaba demasiado
  rápido.) La gota tiene una **muesca a la derecha, a la altura del 70 %**: cuando la sangre la
  pasa, la muesca se vuelve dorada y la gota **late y gotea**: ya puedes. Llena (100), se derrama.
- **Cooldown: 1 segundo.** (Era 1,5; bajado en el playtest del 12-09-2026.)
- Golpea a **TODOS los enemigos sangrando** cerca de ti, a la vez.
- **Daño por enemigo = 50 + (tu Afinidad de Sangrado × 5).** Con 80 de afinidad son **450 por
  enemigo**.

Siempre te avisa qué pasa:
- `CRIMSON 34/70` → te falta cargar
- `NOTHING BLEEDING` → no hay nada sangrando cerca (no gasta nada)
- `¡CRIMSON EXECUTION!` → ¡dispara!

## 6. Los 3 niveles de tu mecánica (crecen con el mundo)

| Nivel | Se desbloquea | Qué cambia |
|---|---|---|
| **Finisher** | Muro de Carne | Radio 20 bloques. Remata solo lo que TÚ hiciste sangrar |
| **Hemorragia** | Plantera | Radio 32. La ejecución **hace sangrar la zona ella sola**: lo que YA sangraba recibe el golpe; lo que no, queda **abierto** (`OPENED`) para la siguiente Q. Matar a uno sano es cosa de Aniquilación |
| **Aniquilación** | Moon Lord | Radio 50. Lo que quede bajo 25% de vida **muere al instante** (jefes exentos) |

> 🔔 **Cómo te enteras (desde el 12-09-2026):** al morir Plantera (y luego Moon Lord), unos dos
> segundos después se repite la ceremonia del Despertar con el rótulo **YOUR MECHANIC DEEPENS**:
> el banner dice **HEMORRHAGE** (o **ANNIHILATION**) y explica en una línea qué cambió; el chat lo
> repite por si lo pierdes entre el loot. Sale una sola vez por personaje y por nivel; si tu mundo
> ya iba por Plantera, lo verás al entrar la próxima vez.

## 7. El árbol de pasivas (rama de Sangrado)

Súbela en orden. Los más rentables:
- **Execution** (+15% vs sangrando) y **Exsanguinate** (+25% vs sangrando) — como todo lo que
  golpeas ya sangra, están activos siempre.
- **Blood Tithe** (+2 Rastro por golpe), **Open Veins** (ingreso pasivo cuenta 2 enemigos más),
  **Merciless** (la ejecución cuesta 10 menos) — alimentan tu recurso.
- **Rupture** y **Hemoplague** — sangrado más fuerte y más largo.

**Después de Merciless** (desde el 13-09-2026, siete nodos reales en vez de relleno de +2 afinidad a
1 punto; los costes siguen subiendo 5-5-5-6-6-6-7 y la keystone cuesta 8):

| Nodo | Coste | Qué hace |
|---|---|---|
| **Arterial Strike** | 5 | La Ejecución Carmesí pega un 30 % más |
| **Clean Cut** | 5 | Tu tajo de sangrado vuela un 25 % más lejos |
| **Executioner's Eye** | 5 | Tus críticos contra enemigos sangrando hacen un 20 % más |
| **Bloodrush** | 6 | +10 % velocidad de movimiento y +5 % de ataque mientras algo sangre por tu herida |
| **Blood Debt** | 6 | La Ejecución devuelve 10 de Rastro si mata |
| **Wide Cut** | 6 | La Ejecución alcanza 4 bloques más (en los tres niveles) |
| **Deathmark** | 7 | Lo que sobrevive a tu Ejecución recibe un 15 % más de daño tuyo durante 5 s |

La rama completa cuesta 84 puntos (36 hasta Merciless, 40 los siete nuevos, 8 la keystone): un
Espadachín puro llega a la keystone ya farmeando post-Moon Lord. Es a propósito: el árbol tiene que
sobrar para que elegir importe.

**Keystone (Hemorrhagic Frenzy):** +20% daño melee, pero la ejecución cuesta **+25**. Cógelo
solo si quieres pegar fuerte y ejecutar poco. Para "ejecutar mucho", **no lo cojas**.

## 8. Stats — qué subir

**Afinidad de Sangrado, sin dudar.** Es doblemente valiosa: define que seas Espadachín **Y**
escala el daño de tu sangrado y de tu ejecución (`50 + afinidad×5`). Cada punto ahí vale más
que en cualquier otra cosa.

## 9. Armas por etapa

Cualquier **arma de filo de sangrado**. Como Espadachín tus golpes **siempre** aplican
sangrado (te saltas la tirada que hacen los otros Guerreros), así que **elige por DAÑO puro**.

| Etapa | Arma | Daño |
|---|---|---|
| Pre-HM | Bloodletter Blade | 30 |
| Post-Muro | Sanguine Cleaver (14 barras Adamantita/Titanio) | 48 |
| Jefes mecánicos | Hallowed Bloodletter | 62 |
| Post-Plantera | Crimson Requiem | 92 |
| Endgame | Exsanguinator (barras lunares) | 112 |

**Bonus:** tus espadas lanzan un **tajo de sangrado a distancia** (25–40 bloques según la
espada; las tres iniciales, más corto) que también sangra y carga la barra. Úsalo contra jefes
voladores. **Antes del Muro el tajo hace el 70 % del daño de la espada; en hardmode, el 100 %. Sale como mucho una vez cada medio segundo** (desde el 24-09-2026: en cada golpe, una espada rápida lo lanzaba cuatro veces por segundo y pegaba el doble que una de vanilla de su etapa).

## 10. Armadura y accesorios

- **Pre-HM:** no hay set de Guerrero orientado a sangrado (Steelbound potencia Combo, otra
  rama). Usa mineral genérico (Revenite) o armadura vanilla mientras subes afinidad.
- **Hardmode — la escalera del Espadachín (tres sets, tres identidades):**
  1. **Hemocarnage** (Adamantita/Titanio + Almas de Noche; 43 def, rareza rosa-violeta) — *la
     economía*: Rastro ×1,6. La técnica siempre cargada. Desde que entras a Hardmode.
  2. **Gorewrought** (Hallowed + Almas de Miedo, 12/18/14 barras + 8/10/8 almas; 53 def, rareza
     lima) — *la herida*: **+20 % de daño contra enemigos sangrando, tus heridas sangran 3 s
     más y la Ejecución Carmesí pega ×2**. Piezas: +10 % crit / +14 % daño +6 % velocidad /
     +8 % crit +10 % movimiento. Renuncia a propósito al Rastro extra de Hemocarnage: es la
     respuesta "pego más fuerte" a su "ejecuto más veces"; tú eliges. Desde Skeletron Prime.
  3. **Carnifex** (6/8/6 Beetle Husk + 8/12/10 barras de Nullsteel + 6/8/6 Almas de Miedo;
     72 def, rareza cian) — *el verdugo*, **la definitiva pre-Moon Lord**: Rastro ×1,3, +25 %
     contra sangrando, la Ejecución pega ×2,5 **y cada enemigo que mata devuelve 15 de Rastro**
     (el "peaje": en una horda la Q se encadena sola; contra un jefe no devuelve nada, porque
     un jefe nunca muere a la ejecución). Piezas: +12 % crit +6 % daño / +18 % daño +10 %
     velocidad / +8 % crit +12 % movimiento. Desde Golem: te lleva por Fishron, la Emperatriz,
     el Cultista, los Pilares y es lo que llevas contra Moon Lord.
- **Accesorios — la familia del Rastro (desde el 13-09-2026 se funde en uno):**
  - **Bloodletter Band** (Shackle + 8 barras malignas + 6 escamas): ×1,3 y +4 % crit. Pre-HM no hace nada.
  - **Hemophage Sigil** (Band + Warrior Emblem + 10 Almas de Noche): ×1,35 y +5 % melee.
  - **Crimson Chalice** (Band + Cross Necklace + 8 Almas de Miedo): ×1,35, +8 % crit, regen y algo de robo de vida.
  - **Crimson Reliquary** (Sigil + Chalice + 8 Almas de Vista, yunque de Mithril): **los dos en un solo
    hueco** — ×1,8 al Rastro, +5 % melee, +12 % crit, regen y robo de vida. Da lo mismo que las dos
    piezas (×1,82); el premio es el hueco que libera.
  - **Sanguine Covenant** (Reliquary + Eternal Bulwark + 8 barras lunares, Manipulador Antiguo; post-Moon
    Lord): **toda la familia y la capstone del Guerrero en un dedo** — ×2,3 al Rastro, +17 % melee,
    +12 % crit, +12 de defensa, regen, y lo que el Bulwark daba a Peleador y Escudero. Tres huecos → uno.
  - **Regla:** una pieza combinada **no se puede equipar junto a las piezas que absorbió** (el juego lo
    impide al arrastrarla): los multiplicadores se multiplican y contarían dos veces.

## 11. 🔁 El bucle de combate

**Contra grupos:** pega para hacer sangrar a varios → la gota se llena → cuando su muesca se
vuelve dorada (70), **Q** → revientas a todos los que sangran.

**Contra un jefe:** pégale (ya sangra desde el primer golpe, cobras +1/s) → usa el tajo a
distancia cuando se aleje → guarda la Q para cuando tengas 70 y él siga sangrando cerca.

**Desde Plantera** todo cambia: una sola Q hace sangrar todo en 32 bloques, así que en jefes
multi-parte (Moon Lord) una pulsación los pone a sangrar todos a la vez. Ojo al orden: la Q
**corta lo que ya sangraba y abre lo que no** (verás `OPENED`); a un enemigo sano no lo mata —
eso es Aniquilación, desde Moon Lord. El ritmo es abrir con una Q (o con la espada) y ejecutar
con la siguiente.

## 12. Errores comunes

- ❌ **La Q no hace nada** → la tecla está sin asignar (§3).
- ❌ **La gota no se llena** → golpeas enemigos que aún no sangran, o los matas de un golpe.
- ❌ **Sale `NOTHING BLEEDING`** → el sangrado se acabó; pega y ejecuta más seguido.
- ❌ **Subes stats que no sean Afinidad de Sangrado** → dejas daño en la mesa.

---

## 13. Progresión por jefe — PRE-HARDMODE

> ⚠️ **Antes del Muro NO eres Espadachín todavía** — eres un Guerrero base. No tienes Rastro
> Carmesí ni la Q; tu sangrado es solo un daño-por-tiempo. Por eso los accesorios de Rastro
> (Bloodletter Band, Hemophage Sigil…) **no hacen nada aquí** — usa accesorios melee normales.
> Tu único objetivo pre-HM: **subir afinidad de Sangrado** en el árbol para salir Espadachín.

**Minerales del mod pre-HM** (aparecen desde el inicio, por profundidad): **Soulstone** (T1,
superficie/subsuelo) → **Animite** (T2) → **Revenite** (T3, cavernas profundas). Cada uno tiene
set de armadura y barra propios.

| Jefe | Espada de sangrado (cómo se consigue) | Armadura | Accesorios (vanilla) |
|---|---|---|---|
| **King Slime** | Serrated Iron Blade (9) — 8 barras de hierro/plomo + 5 madera | Soulstone (8/14 barras) o vanilla | Hermes Boots, Cloud in a Bottle, Shackle |
| **Eye of Cthulhu** | Silverlight Rapier (10, plata/tungsteno) → EoC dropea **Dread Reaver (19)** al 50 % | Soulstone / Animite | + Band of Regeneration |
| **Eater / Brain** | **Corruptor's Ripper (16)** — 10 barras demonita/crimtane + 5 escamas/tejido; o Hunter's Warblade (15, oro/platino) | Animite (10/16 barras) | + Feral Claws (velocidad melee) |
| **Queen Bee** | **Thornrender (24)** — lo dropea al 33 %, o 12 cera + 8 aguijón + 6 esporas | Animite / Revenite | + Shark Tooth Necklace |
| **Skeletron** | Thornrender / **Bonewarden Sabre (19)** — cofres de la mazmorra, o 1/60 de Angry Bones, Dark Caster y Cursed Skull | Revenite (12/20 barras) | + Obsidian Shield |
| **Deerclops** | Bonewarden Sabre (19) | Revenite | + Fledgling Wings si las tienes |
| **Prototype-01** (jefe del mod) | **Revenite Cleaver (22)** (14 barras Revenite) o **Molten Gutripper (25)** (12 hellstone + 5 madera) | **Revenite** (tope pre-HM del mod) o Steelbound (hellstone; su bonus es de Combo, no de sangrado) | Feral Claws, Cross Necklace, botas + globo |
| **Wall of Flesh** | **Soulforged Sabre (30)** — lo dropea Prototype-01; es melee y **no sangra**, pero es con diferencia la mayor DPS pre-HM (30/20 y su media luna). Alternativa que sangra: Molten Gutripper (25) | Revenite o Molten vanilla | Wings, Feral Claws, pociones de Rage/Lifeforce |

**Cómo invocar a Prototype-01:** el **Corrupted Soul Core** — se lo compras al Eternal por 3 de oro
en cuanto llevas un Soul de clase, o lo crafteas en un yunque con 2 Ancient Battery (1/20 de los
enemigos de la Mazmorra) + 6 Energy Crystal (1/4 de las Cabezas de Meteorito) + 10 Damaged Circuit
(1/2 de la Mazmorra). Todo pre-hardmode. Es el cierre de pre-hardmode: ve con el kit del Muro.

**Lo que suelta Prototype-01:** 8-15 Prototype Core, 2-4 Soul Alloy, el Soulforged Sabre y, desde el
13-09-2026, el **Prototype Learning Module**: un consumible que se alza sobre la cabeza como un
Cristal de Vida y te da **+5 % de experiencia para siempre**. Es **uno por personaje**: la segunda
copia no se puede usar (lo dice su tooltip) y solo sirve para otro jugador o para venderla.

> 🩸 **Al matar el Muro con nivel 20 te conviertes en Espadachín** y recibes la **Bloodletter Blade (30)** — tu
> arma insignia. Aquí empiezan el Rastro Carmesí y la Q. Desde aquí, una espada que **sangra**
> siempre vale más que una que pega un poco más y no sangra (el Sabre): el Rastro se paga con
> heridas abiertas.

---

## 14. Progresión por jefe — HARDMODE

> Ahora SÍ eres Espadachín: tienes barra, Q, y los accesorios de Rastro funcionan. Los
> desbloqueos de tu mecánica: **Hemorragia al matar Plantera**, **Aniquilación al matar Moon Lord**.

**Minerales del mod HM** (se siembran al entrar en Hardmode): **Wraithite** (cavernas) →
**Aetherium** (cavernas profundas) → **Nullsteel** (cerca del inframundo). Los tres tienen set y
barra; Nullsteel además hace el **Nullsteel Reaver (62)**.

| Jefe | Espada de sangrado | Armadura | Accesorios clave |
|---|---|---|---|
| **Queen Slime** | Bloodletter Blade (30) → **Quicksilver Fang (32)** (12 Mithril/Oricalco + 4 madera) | Wraithite → **Hemocarnage** en cuanto tengas Adamantita/Titanio (12/18 barras + Almas de Noche) | **Hemophage Sigil** (Bloodletter Band + Warrior Emblem + 10 Almas de Noche): ×1,35 al Rastro. Wings, botas |
| **Los Gemelos** | **Sanguine Cleaver (48)** (14 barras Adamantita/Titanio + 6 madera) — usa el **tajo a distancia** (llega a ~28 tiles; la guillotina cargada, 16-23), vuelan | Hemocarnage (+60 % Rastro) | Hemophage Sigil, Mechanical Glove, wings |
| **The Destroyer** | Sanguine Cleaver (48) — tu sangrado prende en **todos los segmentos** | Hemocarnage | Hemophage Sigil, Ankh Shield en progreso |
| **Skeletron Prime** | Sanguine Cleaver (48) → con los tres mecánicos muertos, **Hallowed Bloodletter (62)** (14 Hallowed + 5 Might + 5 Sight + 5 Fright) | Hemocarnage → al caer Prime, **Gorewrought** (12/18/14 Hallowed + 8/10/8 Almas de Miedo): +20 % vs sangrando, +3 s de herida, Q ×2 | + con Almas de Miedo, **Crimson Chalice** (Bloodletter Band + Cross Necklace + 8 Almas de Miedo): ×1,35; con el Sigil, ×1,82 |
| **Prototype-02** (jefe del mod) | Hallowed Bloodletter (62) / Nullsteel Reaver (62) | Gorewrought | Con los tres mecánicos muertos, **Crimson Reliquary** (Sigil + Chalice + 8 Almas de Vista): los dos en un hueco, ×1,8 |
| **Plantera** 🔓 | Hallowed Bloodletter / Nullsteel Reaver (62) / **Chlorophyte Hemoblade (64)** (16 barras) | Gorewrought | Crimson Reliquary |
| **Golem** | Chlorophyte Hemoblade (64) → sus Beetle Husk hacen la siguiente | Gorewrought → con sus Beetle Husk, **Carnifex** (6/8/6 Husk + 8/12/10 Nullsteel + 6/8/6 Almas de Miedo): la definitiva pre-Moon Lord | Fire Gauntlet, Celestial Stone |
| **Duke Fishron** | **Titan's Gutcleaver (84)** (8 Beetle Husk + 12 Chlorophyte) | Carnifex | Wings imprescindibles, Celestial Shell |
| **Empress of Light** | Titan's Gutcleaver (84) | Carnifex | Ankh Shield, Master Ninja Gear |
| **Lunatic Cultist** | **Crimson Requiem (92)** (Broken Hero Sword + 12 Hallowed + 8 Chlorophyte; Mothron lo dropea al 25 %) | Carnifex | kit completo |
| **Moon Lord** 🔓 | Crimson Requiem (92) → tras los Pilares, **Exsanguinator (112)** (16 barras lunares + 10 fragmentos solares) | Carnifex (Rastro ×1,3, +25 % vs sangrando, Q ×2,5 y 15 de Rastro por muerte) | **Eternal Bulwark** (Soul of Steel + Avenger Emblem + 12 barras lunares): ×1,3 Rastro + 12 % melee → con el Reliquary y 8 barras lunares, **Sanguine Covenant**: toda la familia en un hueco (×2,3, +17 % melee, +12 def) |

**Cómo invocar a Prototype-02:** el **Awakened Soul Core** — 6 Prototype Core (de Prototype-01) +
3 Almas de Poder + 3 de Vista + 3 de Miedo. Es decir, después de los tres mecánicos. Dropea el
**Soulforged Greatsaber (70, melee, no sangra)**: mucho daño crudo (como una Chlorophyte
Hemoblade), pero sin Rastro. Buena para Golem/Duke si te falta el Titan's; mala idea si dependes de la Q.

> 🩸 **Contra jefes multi-parte (Gemelos, Destructor, Moon Lord):** desde Plantera, una sola Q
> hace sangrar TODAS las partes a la vez y cada una te paga ingreso pasivo. Es el mejor
> escenario de tu mecánica.

> **Nota de armadura:** no hay set de Guerrero pre-HM orientado a sangrado (Steelbound potencia
> Combo). Hasta Hemocarnage, mineral del mod o vanilla — lo que importa pre-HM es la afinidad.
