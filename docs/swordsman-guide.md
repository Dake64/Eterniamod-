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

Cualquier **arma de filo de sangrado**. Como Espadachín tus golpes **siempre** hacen sangrar (te
saltas la tirada que hacen los otros Guerreros), y desde la 0.12 **cada espada pelea a su manera**:
una pone trampas, otra es un látigo de hueso, otra late como un corazón. Elige por daño **y por cómo
te gusta pelear**.

(Los números, las recetas y lo que hace cada una salen del juego, de la 0.12. **Izquierdo** y
**derecho** son los clics; **mantén**, dejar el clic apretado.)

| Cuándo | Arma | Daño | Qué hace | Cómo se consigue |
|---|---|---|---|---|
| Desde el principio | **Training Blade** | 8 | Dos cortes y un tercero que va a donde apuntas: arriba levanta, abajo clava | 10 Wood |
| Desde el principio | **Serrated Iron Blade** | 9 | **Mantén el izquierdo** para serrar dentro del enemigo y suelta para desgarrar la herida | **Training Blade** + 8 Iron/Lead Bar |
| Desde el principio | **Silverlight Rapier** | 10 | **Izquierdo:** Puntadas rápidas y una estocada larga cada tres. **Derecho:** Atraviesas al enemigo sin que te toque | **Training Blade** + 8 Silver/Tungsten Bar |
| Desde el principio | **Hunter's Warblade** | 15 | **Izquierdo:** Hoja plegable: corta y rápida, o larga y pesada. **Derecho:** La cambias; el cambio también golpea | **Serrated Iron Blade** + 10 Gold/Platinum Bar |
| Bioma maligno, jungla e Inframundo | **Dread Reaver** | 19 | Cada corte arrastra enemigos; el tercero es la siega, doble a los que agonizan | Cae de Eye of Cthulhu (50%) |
| Bioma maligno, jungla e Inframundo | **Corruptor's Ripper** | 16 | **Izquierdo:** Reveses bajos y una estocada que escupe llama maldita. **Derecho:** Deja sus fauces en el suelo como trampa | **Serrated Iron Blade** + 1 Light's Bane/Blood Butcherer + 5 Shadow Scale/Tissue Sample |
| Bioma maligno, jungla e Inframundo | **Revenite Cleaver** | 22 | Late un corazón en ella: corta con el latido y pega mucho más | 14 Revenite Bar |
| Bioma maligno, jungla e Inframundo | **Molten Gutripper** | 25 | **Mantén el izquierdo** para calentarla; suéltala al rojo blanco y parte el suelo | **Hunter's Warblade** + 1 Volcano |
| Bioma maligno, jungla e Inframundo | **Thornrender** | 24 | **Izquierdo:** Cada corte planta una espina, hasta 6. **Derecho:** Florecen todas a la vez | 1 Blade of Grass + 12 Bee Wax, o cae de Queen Bee (33.3%) |
| Tras Skeletron | **Bonewarden Sabre** | 19 | **Izquierdo:** Su espinazo llega a 15 casillas y dobla las esquinas. **Mantén el izquierdo** para dejarla estirada | Cofres de la Mazmorra, o cae de enemigos de la Mazmorra (1.7%) |
| Tras Skeletron | **Soulforged Sabre** | 30 | **Izquierdo:** Devuelve los disparos enemigos; cada uno carga una cadena de alma. **Derecho:** Una guardia que desvía todo disparo | 10 Prototype Core, o cae de Prototype-01 (siempre) |
| Inicio del hardmode | **Bloodletter Blade** | 30 | **Izquierdo:** Dos cortes y una embestida a través del enemigo. **Derecho:** Dale el 5% de tu vida: crece durante 8 s | Tu regalo al despertar |
| Inicio del hardmode | **Quicksilver Fang** | 32 | Daga, espada o lanza: toma la forma que pide la distancia | **Silverlight Rapier** + 10 Mythril/Orichalcum Bar |
| Inicio del hardmode | **Sanguine Cleaver** | 48 | **Izquierdo:** Cortes anchos y pesados. **Mantén el derecho** en tres pasos: el último lanza la guillotina | **Molten Gutripper** + 10 Adamantite/Titanium Bar |
| Tras los jefes mecánicos | **Hallowed Bloodletter** | 62 | **Izquierdo:** Tres almas: cortes anchos, estocadas largas o dos hojas que giran. **Derecho:** Pasas a la siguiente alma | **Quicksilver Fang** + 1 Excalibur + 5 Soul of Might + 5 Soul of Sight + 5 Soul of Fright |
| Tras los jefes mecánicos | **Nullsteel Reaver** | 62 | De cerca es una espada; de lejos corta por una grieta donde apuntas | **Revenite Cleaver** + 10 Nullsteel Bar |
| Tras los jefes mecánicos | **Chlorophyte Hemoblade** | 64 | **Mantén el izquierdo:** Lanzada, sierra donde está el cursor y suelta pétalos que persiguen | **Thornrender** + 1 Chlorophyte Saber |
| Tras los jefes mecánicos | **Soulforged Greatsaber** | 70 | **Izquierdo:** Cortes pesados; cuatro que acierten cargan una celda de alma, 3 como máximo. **Derecho:** Aprieta el gatillo cuando muerde | **Soulforged Sabre** + 8 Refined Prototype Core, o cae de Prototype-02 (siempre) |
| Tras Plantera | **Crimson Requiem** | 92 | **Izquierdo:** Dos cortes y una campanada; la quinta marca del enemigo estalla. **Mantén el derecho:** Pétalos de sangre siguen tu cursor | **Hallowed Bloodletter** + 1 Night's Edge + 1 Broken Hero Sword + 8 Chlorophyte Bar, o cae de Mothron (25%) |
| Tras Golem | **Titan's Gutcleaver** | 84 | **Izquierdo:** Un tajo que rompe el suelo y otro que lanza enemigos al aire. **Derecho:** Salta y cae con la hoja por delante | **Sanguine Cleaver** + 8 Beetle Husk + 8 Chlorophyte Bar |
| Tras el Moon Lord | **Exsanguinator** | 112 | **Izquierdo:** Cada estocada llena el tanque de sangre. **Derecho:** La inyectas entera: el enemigo revienta por dentro | **Crimson Requiem** + 1 Solar Eruption + 12 Luminite Bar |

**El tajo a distancia:** casi todas tus espadas lanzan además un **tajo de sangrado** que vuela,
hace sangrar y carga la gota. Úsalo contra jefes voladores. Antes del Muro hace el 70 % del daño de
la espada; en hardmode, el 100 %. Sale como mucho una vez cada medio segundo. No lo tienen las que
ya llegan lejos por su cuenta (el Bonewarden Sabre y el Chlorophyte Hemoblade), y las que cambian de
forma solo en una de ellas (Hunter's Warblade, Quicksilver Fang, Hallowed Bloodletter y Nullsteel
Reaver).

## 10. Armadura y accesorios

**Armaduras:** una escalera: cada set tuyo **se hace con el anterior**. Las piezas sirven a
cualquier Guerrero; el bono de las tres, desde el segundo set, solo funciona siendo Espadachín. Los
seis de los metales del mod (Soulstone, Animite, Revenite, Wraithite, Aetherium y Nullsteel) sirven
a **cualquier clase**:

| Cuándo | Set | Defensa | Las piezas | Con las tres | De qué se hace |
|---|---|---|---|---|---|
| Desde el principio | **Soulstone** | 10 | +2% de crítico / +2% de daño / +5% de velocidad al moverte | +6% de daño para la clase de tu Alma | 33 Soulstone Bar |
| Desde el principio | **Animite** | 16 | +4% de crítico / +4% de daño / +8% de velocidad al moverte | +10% de daño para la clase de tu Alma y +2 de defensa | el set Soulstone + 27 Animite Bar |
| Bioma maligno, jungla e Inframundo | **Steelbound** | 23 | +5% de crítico cuerpo a cuerpo / +7% de daño cuerpo a cuerpo / +6% de velocidad cuerpo a cuerpo y al moverte | +3 de Combo máximo, y la ventana del Combo dura 1 s más | 50 Hellstone Bar + 20 Leather |
| Bioma maligno, jungla e Inframundo | **Revenite** | 22 | +6% de crítico / +6% de daño / +10% de velocidad al moverte | +14% de daño y +5% de crítico para la clase de tu Alma, y +4 de defensa | el set Animite + 33 Revenite Bar |
| Inicio del hardmode | **Hemocarnage** | 43 | +10% de crítico cuerpo a cuerpo / +12% de daño cuerpo a cuerpo y un poco de robo de vida / +6% de crítico cuerpo a cuerpo y +8% de velocidad al moverte | El Crimson Trail sube un 60% más rápido | el set Steelbound + 31 Adamantite/Titanium Bar + 20 Soul of Night |
| Inicio del hardmode | **Wraithite** | 36 | +6% de crítico / +7% de daño / +3% de crítico y +10% de velocidad al moverte | +16% de daño para la clase de tu Alma y +4 de defensa | 48 Wraithite Bar |
| Inicio del hardmode | **Aetherium** | 46 | +8% de crítico / +9% de daño / +4% de daño y +12% de velocidad al moverte | +22% de daño y +6% de crítico para la clase de tu Alma, y +6 de defensa | el set Wraithite + 33 Aetherium Bar |
| Tras los jefes mecánicos | **Gorewrought** | 53 | +10% de crítico cuerpo a cuerpo / +14% de daño cuerpo a cuerpo y +6% de velocidad cuerpo a cuerpo / +8% de crítico cuerpo a cuerpo y +10% de velocidad al moverte | +20% de daño a los que sangran, tus heridas duran 3 s más y Crimson Execution pega el doble | el set Hemocarnage + 31 Hallowed Bar + 26 Soul of Fright |
| Tras los jefes mecánicos | **Nullsteel** | 58 | +10% de crítico / +12% de daño / +5% de daño y +14% de velocidad al moverte | +30% de daño y +10% de crítico para la clase de tu Alma, y +8 de defensa | el set Aetherium + 40 Nullsteel Bar |
| Tras Golem | **Carnifex** | 72 | +12% de crítico cuerpo a cuerpo y +6% de daño cuerpo a cuerpo / +18% de daño cuerpo a cuerpo y +10% de velocidad cuerpo a cuerpo / +8% de crítico cuerpo a cuerpo y +12% de velocidad al moverte | El Crimson Trail sube un 30% más rápido y haces +25% de daño a los que sangran. Crimson Execution pega un 150% más y cada enemigo que mata devuelve 15 | el set Gorewrought + 14 Beetle Husk + 21 Nullsteel Bar + 20 Soul of Fright |

El bono del Steelbound es para el Combo, no para el sangrado; pero tu primer set de hardmode se hace
con él, así que no lo tires.

**Accesorios — la familia del Rastro:** se funden, y la pieza fundida da lo de sus partes en **un
solo hueco** más su propio regalo (y no se lleva junto a lo que absorbió). La tabla acaba con los
que sirven a toda tu clase:

```
Bloodletter Band ─┬─ Hemophage Sigil ──┐
                  └─ Crimson Chalice ──┴─ Crimson Reliquary ─┐
Eternal Bulwark ─────────────────────────────────────────────┴─ Sanguine Covenant
```

| Accesorio | Qué hace | De qué se hace |
|---|---|---|
| **Bloodletter's Band** | El Crimson Trail sube un 30% más rápido con cada herida | 1 Shackle + 8 Demonite/Crimtane Bar + 6 Shadow Scale/Tissue Sample |
| **Hemophage Sigil** | El Crimson Trail sube un 35% más rápido; +5% de daño cuerpo a cuerpo | **Bloodletter's Band** + 1 Warrior Emblem + 10 Soul of Night |
| **Crimson Chalice** | El Crimson Trail sube más rápido, y tus críticos te devuelven vida | **Bloodletter's Band** + 1 Cross Necklace + 8 Soul of Fright |
| **Crimson Reliquary** | El Crimson Trail sube un 80% más rápido, +5% de daño y +12% de crítico cuerpo a cuerpo. Regenera vida despacio y roba un poco de vida | **Hemophage Sigil** + **Crimson Chalice** + 8 Soul of Sight |
| **Sanguine Covenant** | El Crimson Trail sube un 130% más rápido, +17% de daño y +12% de crítico cuerpo a cuerpo, +12 de defensa. Regenera vida despacio y roba un poco de vida. +5 de Combo máximo y 1,5 s más; tu aura pega un 20% más y llega un 15% más lejos | **Crimson Reliquary** + **Eternal Bulwark** + 8 Luminite Bar |
| **Soul of Steel** | Para cualquier Guerrero. +6% de daño cuerpo a cuerpo, +3% de crítico, +4 de defensa | 12 Iron/Lead Bar + 6 Leather, o lo vende el Eterno |
| **Chainbound Pauldron** | Para cualquier Guerrero. +6% de daño cuerpo a cuerpo, +5 de defensa. Cuando te golpean, sus cadenas responden: tu siguiente golpe o pulso de escudo en 3 s hace un 50% más de daño | Cae de Prototype-01 (siempre) |
| **Eternal Bulwark** | La pieza final del Guerrero: sirve a TODAS sus mecánicas a la vez (Combo, Crimson Trail y aura), así que encaja con cualquier subclase | **Soul of Steel** + 1 Avenger Emblem + 12 Luminite Bar |
| **First Blood Spur** | Para cualquier Guerrero. +4% de crítico cuerpo a cuerpo. El primer golpe a un enemigo con toda su vida hace un 40% más | 1 Shackle + 8 Revenite Bar + 6 Shadow Scale/Tissue Sample |
| **Headsman's Buckle** | Para cualquier Guerrero. +10% de daño y +4% de crítico cuerpo a cuerpo. El primer golpe a un enemigo entero hace un 40% más; a los que tienen menos de un cuarto de vida, un 20% más | **First Blood Spur** + 1 Warrior Emblem + 8 Wraithite Bar + 8 Soul of Night |
| **Giantfall Gorget** | Para cualquier Guerrero. +10% de daño y +6% de crítico cuerpo a cuerpo, +6 de defensa. Lo mismo que la Buckle, y cada quinto golpe seguido al mismo enemigo pega dos veces, la segunda por el 35% | **Headsman's Buckle** + 6 Beetle Husk + 8 Nullsteel Bar |
| **Ironfeather Wings** | Para cualquier Guerrero. Vuelo y caída lenta. Mantén Abajo en el aire para caer en picado: el suelo se rompe donde aterrizas, 45 de daño en 7 casillas | 20 Soul of Flight + 10 Feather + 10 Wraithite Bar |
| **Meteorfall Wings** | Para cualquier Guerrero. Vuelo y caída lenta. El mismo picado: 95 de daño en 9 casillas | **Ironfeather Wings** + 8 Nullsteel Bar + 8 Ectoplasm |
| **Winged Terraspark Boots** | Las Terraspark Boots y el par de alas que quieras (de Terraria, de Eternia o de otro mod) en un solo hueco: hacen todo lo de las dos y se ven tus alas. Júntalas con otro par para cambiarlas: te devuelven las que tenían | 1 Terraspark Boots + 1 any wings + 5 Soul of Might + 5 Soul of Sight + 5 Soul of Fright |
| **Fourfold Wings** | Cuatro alas, una de cada Alma. Hacen lo de las cuatro: el picado (170 de daño en 11 casillas), 2 s más de vuelo con maná, quedarte quieto en el aire, +10% de crítico a distancia en el aire y más vuelo por cada hueco de invocación | **Meteorfall Wings** + 8 Refined Prototype Core + 10 Luminite Bar + 20 Soul of Flight |

> Los accesorios del Rastro **no hacen nada antes del Muro**: ahí todavía no tienes la gota.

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

| Jefe | Armas | Armadura | Accesorios | Cómo |
|---|---|---|---|---|
| **King Slime** | Serrated Iron Blade (9), Silverlight Rapier (10) | Soulstone (10) | Soul of Steel, Hermes Boots, Cloud in a Bottle | Se queda quieto entre salto y salto: pégale ahí, y limpia los slimes pequeños |
| **Eye of Cthulhu** | Hunter's Warblade (15), Silverlight Rapier (10) | Animite (16) | Soul of Steel, Band of Regeneration, Shackle | Viene hacia ti: pégale en el giro tras cada embestida |
| **Eater / Brain** | Dread Reaver (19), Hunter's Warblade (15) | Animite (16) | Soul of Steel, Feral Claws | Devorador: ponte por donde pasa su cuerpo. Cerebro: primero los Creepers |
| **Queen Bee** | Revenite Cleaver (22), Corruptor's Ripper (16) | Revenite (22) | Soul of Steel, Feral Claws, Shark Tooth Necklace | Embiste en línea recta: salta y pégale cuando pasa |
| **Skeletron** | Thornrender (24), Revenite Cleaver (22) | Revenite (22) | Soul of Steel, Feral Claws, Obsidian Skull | Primero las manos, luego la cabeza. Acaba antes del amanecer |
| **Deerclops** | Bonewarden Sabre (19), Thornrender (24) | Revenite (22) | Soul of Steel, Obsidian Shield | Quédate cerca: lejos de todos no se le puede hacer daño. Sal de las púas de hielo |
| **Prototype-01** | Molten Gutripper (25), Thornrender (24) | Steelbound (23) | Soul of Steel, Obsidian Shield, Lightning Boots | Copia TU clase. Sus ataques van en orden y luego descansa con el núcleo al aire: pégale ahí |
| **Wall of Flesh** | Soulforged Sabre (30), Molten Gutripper (25) | Steelbound (23) | Soul of Steel, Chainbound Pauldron, Rage and Ironskin Potions | Un puente largo por el Inframundo, y nunca dejes de caminar |

**Cómo llamar a Prototype-01:** con el **Corrupted Soul Core**. Lo vende el Eterno por 3 de oro en
cuanto llevas un Alma de clase, o se fabrica en un yunque (2 Ancient Battery + 6 Energy Crystal + 10
Damaged Circuit). Es **cuatro jefes en uno**: toma la forma de TU Alma, así que a ti te sale con una
espada en la mano, como un Guerrero. Sus ataques van siempre **en el mismo orden** y al final
descansa **con el núcleo al aire**: ese es tu momento.

**Lo que suelta:** Prototype Core, Soul Alloy, el Soulforged Sabre, el accesorio de su forma (para
ti, **Chainbound Pauldron**) y el **Prototype Learning Module**, que da **+5 % de experiencia para
siempre** (uno por personaje).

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

| Jefe | Armas | Armadura | Accesorios | Cómo |
|---|---|---|---|---|
| **Queen Slime** | Bloodletter Blade (30), Quicksilver Fang (32) | Hemocarnage (43) | Hemophage Sigil, Wings, Warrior Emblem | Aterriza entre salto y salto: ese es tu momento. A media vida vuela |
| **The Twins** | Sanguine Cleaver (48), Quicksilver Fang (32) | Hemocarnage (43) | Hemophage Sigil, Wings, Cross Necklace | De uno en uno: Spazmatism se acerca solo |
| **The Destroyer** | Sanguine Cleaver (48) | Hemocarnage (43) | Hemophage Sigil, Wings, Power Glove | Cada segmento que pasa es un golpe. Sus sondas sueltan corazones |
| **Skeletron Prime** | Sanguine Cleaver (48) | Hemocarnage (43) | Hemophage Sigil, Wings, Warrior Emblem | Ve a la cabeza, los brazos pueden esperar. Solo de noche |
| **Prototype-02** | Hallowed Bloodletter (62), Nullsteel Reaver (62) | Gorewrought (53) | Crimson Reliquary, Avenger Emblem, Mechanical Glove | Se despierta con el Awakened Soul Core, cuando han caído los 3 jefes mecánicos |
| **Plantera** | Chlorophyte Hemoblade (64), Hallowed Bloodletter (62) | Gorewrought (53) | Crimson Reliquary, Mechanical Glove, Charm of Myths | Cava una arena ancha en la jungla subterránea antes de romper el bulbo |
| **Golem** | Crimson Requiem (92), Chlorophyte Hemoblade (64) | Gorewrought (53) | Crimson Reliquary, Fire Gauntlet, Ankh Shield | Casi no se mueve: quédate encima y salta sus puños |
| **Duke Fishron / Empress of Light** | Titan's Gutcleaver (84), Crimson Requiem (92) | Carnifex (72) | Crimson Reliquary, Celestial Stone, Master Ninja Gear | Duque: en la playa, pégale cuando embiste. Emperatriz: solo de noche |
| **Lunatic Cultist + Pillars** | Crimson Requiem (92), Titan's Gutcleaver (84) | Carnifex (72) | Crimson Reliquary, Celestial Shell, Ankh Shield | Nunca golpees a sus copias. Luego los 4 Pilares: mata a sus ejércitos para bajar los escudos |
| **Moon Lord** | Crimson Requiem (92), Titan's Gutcleaver (84) | Carnifex (72) | Crimson Reliquary, Celestial Shell, Ankh Shield | Pega a cada ojo mientras está abierto: las manos, la cabeza y luego el núcleo |
| **After the Moon Lord** | Exsanguinator (112) | Carnifex (72) | Eternal Bulwark, Sanguine Covenant | La Luminite y los fragmentos de los Pilares hacen tus últimas piezas |

**Cómo llamar a Prototype-02:** con el **Awakened Soul Core**. En hardmode lo vende el Eterno por 12
de oro, o se fabrica con 6 Prototype Core + 3 Soul of Might + 3 Soul of Sight + 3 Soul of Fright.
Suelta el Refined Prototype Core y el Soulforged Greatsaber.

> 🩸 **Contra jefes multi-parte (Gemelos, Destructor, Moon Lord):** desde Plantera, una sola Q
> hace sangrar TODAS las partes a la vez y cada una te paga ingreso pasivo. Es el mejor
> escenario de tu mecánica.
