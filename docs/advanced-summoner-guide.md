# Guía del Invocador Avanzado (Advanced Summoner)

Guía completa para jugar al Advanced Summoner de cero, como si vieras un vídeo de cómo se juega.
Todos los números salen del código a fecha de esta guía; si el balance se ajusta, revísalos.

> Estado al 06-12-2026: **TERMINADO (sale en la 0.10)**, rehecho entero sobre el diseño del dueño
> —**el Invocador mejorado**— y equilibrado en peleas simuladas (`tools/sim_advanced_ascension.ps1`).
> Nadie lo ha jugado todavía: lo que haya que arreglar lo dirán quienes lo jueguen. Hasta la 0.9
> tenía un Overclock (+2 huecos 5 s) y un bono por ejército lleno, y sus bastones pegaban entre 2 y
> 4 veces más que los de vanilla.

---

## 1. Qué eres

El Advanced Summoner es **el Invocador mejorado**: tiene **más huecos de invocación** que nadie y
una Q que **mejora a sus invocaciones**. Sirve con **todas** las invocaciones, las de vanilla
también. Tu identidad es: **llenar el ejército → marcar al enemigo → ASCENDER.**

- **La barra COMMAND** (§4): se llena mientras tus invocaciones golpean; el doble de rápido sobre
  el enemigo que marcaste.
- **La ASCENSIÓN** (§5): la Q con la barra llena. Durante **6 s** tus invocaciones crecen, brillan,
  pegan **un 20 % más** y cada golpe lanza un **ECO** a otro enemigo. Luego la Q **descansa**.
- **Tres niveles** (§6): la Ascensión; tras Plantera el eco **salta a dos enemigos**; tras Moon Lord
  pega más, el eco lleva el doble y al terminar **cada invocación estalla** contra un enemigo.
- **La legión** (§10): siete bastones propios. Las criaturas pequeñas ocupan **medio hueco** y las
  demás **uno**, y cada una tiene su **firma**; los bastones fuertes **se funden** de los que ya tienes.
- Al promover ganas **+1 hueco de invocación** y **+10 % de velocidad de látigo**; tu rama del
  árbol te da **4 huecos más** (solo a ti).
- Lo verás todo: sobre tu cabeza, **la barra COMMAND** con su porcentaje (y **x2** cuando golpean
  al marcado), **COMMAND - READY** cuando está llena, **ASCENSION 4.2s** mientras dura, **REST 8.0s**
  mientras descansa, y **ARMY 6.5/9**: los huecos que ocupas de los que tienes.

## 2. Cómo te conviertes en Advanced Summoner

**Antes de hardmode NO eres Advanced Summoner** — eres un Invocador base. Te conviertes al **matar el
Muro de Carne con nivel 20**, y la subclase la decide tu **afinidad más alta** entre las del
Invocador (**Beast**, **Fusion**, **Tech**).

- Para salir Advanced Summoner, tu **afinidad Fusion** debe ser la mayor: súbela con la **rama
  Fusion** del árbol.
- Antes del Muro, habla con el **Eternal → "Read my soul"**: te dice hacia qué subclase vas.
- Al promover recibes el **Fusion Whip** (26 de daño, 20 ticks; tus invocaciones pegan **+12** a su
  blanco). Con él en la mano, **suena y dice "ASCEND"** en cuanto la barra se llena: te enseña la
  tecla.
- Los bastones de la legión los puede usar cualquiera desde el principio (el primero es de madera y
  antorchas); la barra y la Ascensión llegan al promover.

## 3. ⚙️ Configuración obligatoria (no te la saltes)

tModLoader **no asigna las teclas automáticamente**. Ve a `Esc → Controles` y revisa:

- **"Class Skill"** — la Ascensión. Si está en blanco, asígnale una tecla (la Q, por ejemplo). Si la
  barra dice **COMMAND - READY (SET KEY)**, te falta asignarla. *(Es el error #1 de todo el mundo.)*

La tecla **P** abre tu menú (Soul / Stats / Passives / Codex en pestañas).

## 4. La barra COMMAND

**Las cinco reglas:**

1. **Se llena mientras tus invocaciones golpean** (cualquier invocación: súbditos, centinelas y sus
   disparos). **El látigo no la llena**: el látigo marca.
2. Con **el ejército completo** (todos tus huecos ocupados) tarda **20 s** de pelea. Con la mitad de
   los huecos, el doble: **llena tus huecos**.
3. **Sobre el enemigo marcado, el doble de rápido** (10 s). Se marca con **el látigo** o con **el clic
   derecho del bastón** sobre el enemigo.
4. Tras **3 s sin golpes** empieza a vaciarse, despacio (20 s de llena a vacía).
5. **No se llena** durante la Ascensión ni mientras la Q descansa.

> El equipo y la rama la llenan más rápido: el Commander's Sigil un 30 %, Rallying Cry un 15 %, el
> set Herald un 25 % (y el marcado ×3). Con todo puesto y el jefe marcado se llena en 3-5 s.

## 5. La Q — la ASCENSIÓN

Con la barra llena, pulsa la Q:

- Durante **6 s** tus invocaciones **brillan** (todas, también las de vanilla) y las del mod **crecen
  un 25 %**.
- Pegan **un 20 % más**. Es un **multiplicador**: no se diluye aunque ya lleves mucho daño de
  invocación.
- **Cada golpe lanza un ECO**: una copia fantasma con el **20 %** del golpe, que salta al enemigo más
  cercano que no sea el golpeado (a 25 casillas como mucho). **Si está solo, golpea al mismo.** Cada
  invocación lanza como mucho un eco cada 10 ticks.
- Al usarla, la barra vuelve a 0. Al terminar, **la Q descansa 15 s** y la barra no se llena
  mientras.

## 6. Los 3 niveles de tu mecánica (crecen con el mundo)

| Nivel | Cuándo | Qué cambia |
|---|---|---|
| **AWAKENED** | Al despertar (el Muro) | La Ascensión: 6 s, +20 %, eco del 20 %. Descanso de 15 s. |
| **DEEPENED** | Al morir **Plantera** | Dura **7 s** y el eco **salta a 2 enemigos** (a un enemigo solo, uno). Descanso de **12 s**. |
| **PERFECTED** | Al morir **Moon Lord** | Dura **8 s**, pega **un 30 % más**, el eco lleva **el 40 %** y descansa **10 s**. **LA ÚLTIMA LUZ:** al terminar, cada invocación (12 como mucho) estalla contra el enemigo más cercano con un golpe entero suyo. |

> 🔔 Al morir Plantera (y luego Moon Lord), unos dos segundos después se repite la ceremonia del
> Despertar con **YOUR MECHANIC DEEPENS** y lo que ganaste.

## 7. El árbol de pasivas (rama Fusion)

Diecinueve nodos en cadena y la keystone. Cada uno da **un bono para cualquier Invocador** y **un
giro de la barra o de la Ascensión para el Advanced Summoner**. Los **huecos** de los nodos 3, 8, 13
y 18 son solo para el Advanced Summoner:

| Nodo | Coste | Cualquier Invocador | El Advanced Summoner |
|---|---|---|---|
| **Rallying Cry** | 1 | +4 % de daño de invocación | la barra se llena un 15 % más rápido |
| **Herald's Mark** | 1 | +6 % de velocidad de látigo | el enemigo marcado la llena ×2,5 (no ×2) |
| **Swelling Ranks** | 2 | +4 % de daño de invocación | **+1 hueco** |
| **Judgment** | 2 | +10 % de alcance de látigo | en la Ascensión, tus invocaciones pegan un 10 % más al marcado |
| **Bright Halo** | 3 | +5 % de daño de invocación | la Ascensión dura 1 s más |
| **Deep Echo** | 3 | +25 % de empuje de invocación | el eco lleva un 10 % más del golpe |
| **Far Echo** | 3 | +1 hueco de centinela | el eco salta hasta 40 casillas (no 25) |
| **Gathering Host** | 4 | +4 % de daño de invocación | **+1 hueco** |
| **Short Vigil** | 4 | +20 de vida | la Q descansa 3 s menos |
| **Exaltation** | 4 | +5 % de daño de invocación | en la Ascensión tus invocaciones pegan un 10 % más todavía |
| **Fading Glory** | 5 | +6 % de velocidad de látigo | 3 s después de la Ascensión, aún pegan un 10 % más (**GLORY**) |
| **Rippling Echo** | 5 | +5 de penetración de invocación | un eco que mata salta otra vez |
| **Rising Host** | 5 | +4 % de daño de invocación | **+1 hueco** |
| **Echoing Lash** | 6 | +6 de defensa | en la Ascensión, tu látigo también lanza ecos |
| **Unbroken Command** | 6 | +5 % de daño de invocación | la barra ya no baja fuera de combate |
| **Choir of Echoes** | 6 | +20 de vida | el eco salta a uno más (2 desde el Despertar, 3 tras Plantera) |
| **Endless Chorus** | 7 | +5 % de daño de invocación | cada invocación lanza ecos el doble de seguido |
| **Countless Host** | 7 | +4 % de daño de invocación | **+1 hueco** |
| **First Light** | 7 | +20 de vida | la Última Luz en todos los niveles; antes de Moon Lord, a media fuerza |
| **ETERNAL HOST** (keystone) | 8 | — | cada enemigo que matan tus invocaciones durante la Ascensión la alarga medio segundo (3 s más como mucho); al terminar, la barra se queda al 25 % |

(Los 8 nodos de antes —Fusion Mind, Perfect Fusion, Ultimate Fusion...— y la keystone Living Swarm
se retiraron en la 0.10: quien los tenía recupera sus puntos.)

## 8. Stats — qué subir

**Afinidad Fusion primero** (define la subclase). Después **Power** (+% a todo el daño: tus
invocaciones también), **Vitality** (vida y reducción de daño: un Invocador está en medio de la
pelea) y **Agility** (moverte mientras tu ejército pelea). **Precision no sirve: las invocaciones
nunca hacen crítico.** **Focus casi no sirve**: solo pagas el maná de invocar.

## 9. Armadura y accesorios

**Armaduras:** una escalera: cada set tuyo **se hace con el anterior**. Las piezas sirven a
cualquier Invocador; el bono de las tres, desde el segundo set, solo funciona siendo Advanced
Summoner. Los seis de los metales del mod (Soulstone, Animite, Revenite, Wraithite, Aetherium y
Nullsteel) sirven a **cualquier clase**:

| Cuándo | Set | Defensa | Las piezas | Con las tres | De qué se hace |
|---|---|---|---|---|---|
| Desde el principio | **Soulstone** | 10 | +2% de crítico / +2% de daño / +5% de velocidad al moverte | +6% de daño para la clase de tu Alma | 33 Soulstone Bar |
| Desde el principio | **Animite** | 16 | +4% de crítico / +4% de daño / +8% de velocidad al moverte | +10% de daño para la clase de tu Alma y +2 de defensa | el set Soulstone + 27 Animite Bar |
| Bioma maligno, jungla e Inframundo | **Revenite** | 22 | +6% de crítico / +6% de daño / +10% de velocidad al moverte | +14% de daño y +5% de crítico para la clase de tu Alma, y +4 de defensa | el set Animite + 33 Revenite Bar |
| Bioma maligno, jungla e Inframundo | **Packmaster's** | 14 | +1 invocación / +10% de daño de invocación / +5% de daño de invocación y +8% de velocidad al moverte | +1 invocación, y las marcas de tu látigo muerden más | 36 Bee Wax + 20 Leather |
| Inicio del hardmode | **Herald** | 22 | +1 invocación y +6% de daño de invocación / +1 invocación y +8% de daño de invocación / +6% de velocidad de invocación y +8% de velocidad al moverte | El Mando sube un 25% más rápido, y el enemigo que marcas lo llena una vez más (x3 en vez de x2) | el set Packmaster's + 25 Adamantite/Titanium Bar + 30 Silk + 20 Soul of Light |
| Inicio del hardmode | **Wraithite** | 36 | +6% de crítico / +7% de daño / +3% de crítico y +10% de velocidad al moverte | +16% de daño para la clase de tu Alma y +4 de defensa | 48 Wraithite Bar |
| Inicio del hardmode | **Aetherium** | 46 | +8% de crítico / +9% de daño / +4% de daño y +12% de velocidad al moverte | +22% de daño y +6% de crítico para la clase de tu Alma, y +6 de defensa | el set Wraithite + 33 Aetherium Bar |
| Tras los jefes mecánicos | **Legion** | 34 | +1 invocación y +8% de daño de invocación / +1 invocación y +14% de daño de invocación / +10% de velocidad de invocación y +8% de velocidad al moverte | Tu Ascensión dura 1 s más, y sus ecos llevan un 10% más del golpe | el set Herald + 26 Chlorophyte Bar + 30 Soul of Light |
| Tras los jefes mecánicos | **Nullsteel** | 58 | +10% de crítico / +12% de daño / +5% de daño y +14% de velocidad al moverte | +30% de daño y +10% de crítico para la clase de tu Alma, y +8 de defensa | el set Aetherium + 40 Nullsteel Bar |
| Tras Golem | **Ascendant** | 37 | +1 invocación y +12% de daño de invocación / +1 invocación y +14% de daño de invocación / +8% de daño de invocación y +10% de velocidad al moverte | +2 huecos de invocación, y en la Ascensión tus invocaciones ignoran 10 de defensa más | el set Legion + 14 Beetle Husk + 21 Nullsteel Bar + 20 Soul of Sight |

**Accesorios — la familia del Host:** se funden, y la pieza fundida da lo de sus partes en **un solo
hueco** más su propio regalo (y no se lleva junto a lo que absorbió). La tabla acaba con los que
sirven a toda tu clase:

```
Commander's Sigil ─┬─ Legion Standard ──┐
                   └─ Herald's Horn ────┴─ Warlord's Banner ─┐
Eternal Crown ───────────────────────────────────────────────┴─ Covenant of the Host
```

| Accesorio | Qué hace | De qué se hace |
|---|---|---|
| **Commander's Sigil** | +5% de daño de invocación. Advanced Summoner: el Mando sube un 30% más rápido | 1 Shackle + 25 Bone + 8 Silver/Tungsten Bar |
| **Legion Standard** | +1 invocación y +5% de daño de invocación. Advanced Summoner: el Mando sube un 30% más rápido, y los ecos de la Ascensión llevan un 10% más del golpe | **Commander's Sigil** + 1 Summoner Emblem + 8 Soul of Night |
| **Herald's Horn** | +1 invocación y +5% de daño de invocación. Advanced Summoner: el Mando sube un 30% más rápido, y la Ascensión dura 1 s más | **Commander's Sigil** + 8 Hallowed Bar + 10 Soul of Sight |
| **Warlord's Banner** | +2 invocaciones y +5% de daño de invocación. Advanced Summoner: el Mando sube un 30% más rápido; la Ascensión dura 1 s más y sus ecos llevan un 10% más del golpe. Tras la Ascensión, la tecla descansa 2 s menos | **Legion Standard** + **Herald's Horn** + 10 Ectoplasm |
| **Covenant of the Host** | +19% de daño de invocación y +4 invocaciones. Advanced Summoner: el Mando sube un 69% más rápido; la Ascensión dura 1 s más, sus invocaciones pegan un 10% más y sus ecos llevan un 15% más del golpe; después, la tecla descansa 2 s menos | **Warlord's Banner** + **Eternal Crown** + 8 Luminite Bar |
| **Soul of the Pack** | Para cualquier Invocador. +6% de daño de invocación, +1 invocación | 8 Leather + 20 Bone + 2 Vine, o lo vende el Eterno |
| **Whipclaw** | Para cualquier Invocador. +6% de daño de invocación. Cuando te golpean, espolea a tu manada: durante 3 s tus invocaciones, centinelas y látigos hacen un 50% más de daño | Cae de Prototype-01 (siempre) |
| **Eternal Crown** | La pieza final del Invocador: +14% de daño de invocación y +2 invocaciones. Beast Tamer: la Ferocidad sube un 30% más rápido y la PRIMAL FORM pega un 12% más. Tech Summoner: la chatarra llena la barra un 30% más rápido y las placas del traje son un 10% más gruesas. Advanced Summoner: el Mando sube un 30% más rápido y los ecos de la Ascensión llevan un 5% más del golpe | **Soul of the Pack** + 1 Avenger Emblem + 12 Luminite Bar |
| **Shepherd's Bell** | Para cualquier Invocador. +5% de daño de invocación. Un enemigo tocado por tu látigo recibe un 5% más de tus invocaciones durante 4 s | 6 Gold/Platinum Bar + 4 Leather + 6 Revenite Bar |
| **Menagerie Ring** | Para cualquier Invocador. +8% de daño de invocación. Lo mismo que la Bell, y +2% por cada clase distinta de invocación que tengas fuera, hasta un 8% | **Shepherd's Bell** + 1 Summoner Emblem + 10 Spider Fang + 8 Soul of Light |
| **Choirstone** | Para cualquier Invocador. +10% de daño de invocación. Lo mismo que el Ring, y cada 25 golpes de tus invocaciones suenan a la vez: el 6% de lo que hicieron, a todo enemigo a 10 casillas del último | **Menagerie Ring** + 6 Beetle Husk + 8 Ectoplasm |
| **Broodmoth Wings** | Para cualquier Invocador. Vuelo y caída lenta. Tu ejército te lleva: cada hueco de invocación usado es más vuelo, hasta 0,75 s | 20 Soul of Flight + 12 Spider Fang + 10 Soul of Night |
| **Swarmqueen Wings** | Para cualquier Invocador. Vuelo y caída lenta. Tu ejército te lleva: cada hueco de invocación usado es más vuelo, hasta 1,25 s | **Broodmoth Wings** + 12 Bee Wax + 8 Ectoplasm |
| **Winged Terraspark Boots** | Las Terraspark Boots y el par de alas que quieras (de Terraria, de Eternia o de otro mod) en un solo hueco: hacen todo lo de las dos y se ven tus alas. Júntalas con otro par para cambiarlas: te devuelven las que tenían | 1 Terraspark Boots + 1 any wings + 5 Soul of Might + 5 Soul of Sight + 5 Soul of Fright |
| **Fourfold Wings** | Cuatro alas, una de cada Alma. Hacen lo de las cuatro: el picado (170 de daño en 11 casillas), 2 s más de vuelo con maná, quedarte quieto en el aire, +10% de crítico a distancia en el aire y más vuelo por cada hueco de invocación | **Meteorfall Wings** + 8 Refined Prototype Core + 10 Luminite Bar + 20 Soul of Flight |

> El Legion Standard y el Herald's Horn se pueden llevar a la vez (dos huecos); el Warlord's Banner
> los junta en uno. El Herald's Horn se llamaba Overclock Governor: si lo tenías, lo conservas con
> el nombre nuevo.

> **Cuántas invocaciones caben:** los accesorios de esta familia que dan invocaciones, y la Eternal
> Crown, se llevan con el Pygmy Necklace, pero no con el Soul of the Pack, el Necromantic Scroll ni
> el Papyrus Scarab: con clic derecho se cambia uno por el otro.

## 10. Armas por etapa — la legión

**Los bastones.** El Wisp y el Spirit Soldier ocupan **medio hueco** (dos por hueco); las demás,
que son de tu tamaño, **uno**. Todas **pegan más cuantas más haya vivas**: un **5 % por cada otra**, hasta **+30 %** (siete criaturas). Desde la 0.12 **cada una pelea
a su manera**: los wisps llegan de todos lados, los soldados hacen un muro, el golem sujeta, el
centinela tiende hilos. Sin enemigos cerca **te siguen** en fila, detrás de ti (las que tienen patas, por el suelo); si te paras, **cada una hace su vida** a tu alrededor. Por hueco, cada bastón pega entre **0,86× y 0,93×** la invocación de vanilla
de su etapa (con la sinergia al máximo). Los fuertes **se funden** de los que ya tienes, que se
gastan.

**Los látigos** son solo del Advanced Summoner y sirven para **marcar**: tus invocaciones atacan al
marcado y la barra se llena el doble sobre él.

(Los números, las recetas y lo que hace cada una salen del juego, de la 0.12. **Izquierdo** y
**derecho** son los clics; **mantén**, dejar el clic apretado.)

| Cuándo | Arma | Daño | Qué hace | Cómo se consigue |
|---|---|---|---|---|
| Desde el principio | **Wisp Lantern** | 5 · 10 de maná | **Izquierdo:** WISP: un enjambre que muerde por todos lados. **Derecho:** Una gran llama lanzada al cursor | 12 Wood + 6 Torch |
| Desde el principio | **Training Whip** | 8 | Solo la punta restalla: 160% ahí | 10 Wood |
| Desde el principio | **Leather Lash** | 15 | **Izquierdo:** Marca enemigos y debilita a las bestias por domar. **Derecho:** El lazo: arrastra a un enemigo pequeño hasta tus pies | **Training Whip** + 6 Leather + 6 Iron/Lead Bar |
| Bioma maligno, jungla e Inframundo | **Thorn Lash** | 23 | **Izquierdo:** Veneno; las púas que fallan echan raíz. **Derecho:** Una ráfaga de 5 púas venenosas | 1 Snapthorn + 4 Vine |
| Bioma maligno, jungla e Inframundo | **Revenite Lash** | 16 | Una cuerda a tu criatura más cercana, que vuela contra el enemigo | 13 Revenite Bar |
| Bioma maligno, jungla e Inframundo | **Bloodfang Whip** | 25 | Muerde al ir y desgarra al volver; los marcados sangran | **Leather Lash** + 8 Demonite/Crimtane Bar + 6 Shadow Scale/Tissue Sample |
| Bioma maligno, jungla e Inframundo | **Molten Lash** | 40 | **Izquierdo:** Prende a los marcados. **Mantén el izquierdo:** Un anillo de fuego que crece; suelta y azota | **Leather Lash** + 10 Hellstone Bar |
| Tras Skeletron | **Spirit Banner** | 10 · 10 de maná | SOLDIER: un muro de escudos que para disparos | **Wisp Lantern** + 15 Bone |
| Tras Skeletron | **Construct Core** | 27 · 12 de maná | CONSTRUCT: sube sobre el enemigo y le cae encima | **Spirit Banner** + **Wisp Lantern** + 1 Imp Staff |
| Inicio del hardmode | **Fusion Whip** | 26 | Dos invocaciones golpean juntas un momento | Tu regalo al despertar |
| Inicio del hardmode | **Fusion Lash** | 38 | **Izquierdo:** Cada latigazo junta un alma, hasta 5. **Derecho:** Deja caer la bola de almas | **Molten Lash** + 6 Mythril/Orichalcum Bar + 6 Soul of Light |
| Inicio del hardmode | **Fusion Matrix** | 48 · 12 de maná | GOLEM: sujeta al enemigo y aprieta, sin contar su armadura | **Construct Core** + **Spirit Banner** + 1 Spider Staff + 6 Mythril/Orichalcum Bar + 6 Soul of Light |
| Tras los jefes mecánicos | **Sentinel Beacon** | 53 · 14 de maná | SENTINEL: un anillo de hilos que electrocuta lo que queda dentro | **Fusion Matrix** + **Construct Core** + 1 Optic Staff |
| Tras los jefes mecánicos | **Nullsteel Lash** | 40 | Su punta sale detrás del enemigo, hasta a 24 casillas, a través de los muros | **Revenite Lash** + 10 Nullsteel Bar |
| Tras Plantera | **Phantom Reliquary** | 114 · 14 de maná | **Izquierdo:** LANCER: dos filas que se cruzan en el enemigo. **Derecho:** Marca a uno: cargan todos al 200% | **Sentinel Beacon** + **Fusion Matrix** + 10 Spectre Bar |
| Tras el Moon Lord | **Legion Lash** | 100 | Un jinete fantasma con cada latigazo; cada 4.º, una fila de 5 | **Fusion Lash** + 10 Luminite Bar + 6 Nebula Fragment |
| Tras el Moon Lord | **Singularity Core** | 138 · 16 de maná | WRAITH: sale de la propia sombra del enemigo | **Phantom Reliquary** + **Sentinel Beacon** + 1 Stardust Cell Staff + 12 Luminite Bar |

**Las invocaciones de vanilla también sirven:** la barra se llena con sus golpes y la Ascensión
las hace brillar, pegar más y lanzar ecos. Mezcla lo que quieras: lo que cuenta es tener **todos
los huecos llenos**.

## 11. 🔁 El bucle de combate

**El ritmo:** llena tus huecos → **marca al jefe** (látigo o clic derecho del bastón) → tus
invocaciones golpean y la barra sube (×2 sobre el marcado) → el Fusion Whip suena **"ASCEND"** →
**Q** → 6 s de Ascensión (sigue con el látigo: su marca suma) → descanso → otra vez.

**Contra un jefe:** el eco le pega a él mismo, una vez por golpe. Mantenlo marcado todo el rato. Con
Judgment, la Ascensión le pega un 10 % más; con Fading Glory, aún 3 s más después.

**Contra hordas:** aquí la Ascensión vale más: el eco salta a otro enemigo (a 2 tras Plantera, a 3
con Choir of Echoes), Rippling Echo encadena las muertes y **ETERNAL HOST** alarga la Ascensión con
cada enemigo que matas.

## 12. Errores comunes

- ❌ **La Q no hace nada** → mira `Esc → Controles → Class Skill`. Si la barra no dice **READY**,
  aún no está llena; si dice **REST**, la Q está descansando.
- ❌ **La barra no sube** → tus invocaciones no están golpeando (el látigo no la llena), o está
  descansando tras una Ascensión.
- ❌ **La barra sube muy despacio** → tienes huecos vacíos (va en proporción: mira **ARMY** sobre tu
  cabeza) o no marcaste al enemigo.
- ❌ **Mis criaturas dan vueltas sin pegar** → es su forma de atacar: rodean y embisten cada medio
  segundo largo. Solo pegan en la embestida.
- ❌ **Busco el Overclock o el bono Legión** → ya no existen desde la 0.10: los huecos y la Ascensión
  los sustituyen. Los nodos viejos devolvieron sus puntos.

---

## 13. Progresión por jefe — PRE-HARDMODE

> ⚠️ **Antes del Muro NO eres Advanced Summoner** — eres un Invocador base, sin barra ni Ascensión.
> Tu objetivo pre-HM: **subir afinidad Fusion** (rama Fusion del árbol) y empezar la legión.

| Jefe | Armas | Armadura | Accesorios | Cómo |
|---|---|---|---|---|
| **King Slime** | Wisp Lantern (5), Leather Lash (15) | Soulstone (10) | Soul of the Pack, Hermes Boots, Cloud in a Bottle | Quédate en una plataforma y no le quites el látigo al Rey |
| **Eye of Cthulhu** | Wisp Lantern (5), Leather Lash (15) | Animite (16) | Soul of the Pack, Band of Regeneration | Corre de lado por una plataforma larga y no le quites el látigo |
| **Eater / Brain** | Wisp Lantern (5), Thorn Lash (23) | Animite (16) | Soul of the Pack, Band of Regeneration, Feral Claws (your whip) | Devorador: dale a cualquier segmento. Cerebro: primero los Creepers |
| **Queen Bee** | Wisp Lantern (5), Bloodfang Whip (25) | Revenite (22) | Soul of the Pack, Feral Claws (your whip) | Pelea a cielo abierto: limpia su colmena antes de despertarla |
| **Skeletron** | Wisp Lantern (5), Molten Lash (40) | Packmaster's (14) | Soul of the Pack, Pygmy Necklace (Witch Doctor) | Marca una mano, luego la otra, luego la cabeza. Acaba antes del amanecer |
| **Deerclops** | Spirit Banner (10), Molten Lash (40) | Packmaster's (14) | Commander's Sigil, Soul of the Pack, Pygmy Necklace, Bewitching Table | No corras lejos: lejos de todos no se le puede hacer daño |
| **Prototype-01** | Construct Core (27), Molten Lash (40) | Packmaster's (14) | Commander's Sigil, Soul of the Pack, Pygmy Necklace, Lightning Boots | Copia TU clase. Sus ataques van en orden y luego descansa con el núcleo al aire: azótalo ahí |
| **Wall of Flesh** | Construct Core (27), Molten Lash (40) | Packmaster's (14) | Commander's Sigil, Whipclaw, Summoning Potion, Bewitching Table | Un puente largo por el Inframundo; no le quites el látigo a la boca |

**Cómo llamar a Prototype-01:** con el **Corrupted Soul Core**. Lo vende el Eterno por 3 de oro en
cuanto llevas un Alma de clase, o se fabrica en un yunque (2 Ancient Battery + 6 Energy Crystal + 10
Damaged Circuit). Es **cuatro jefes en uno**: toma la forma de TU Alma, así que a ti te sale con un
látigo y sus criaturas, como un Invocador. Sus ataques van siempre **en el mismo orden** y al final
descansa **con el núcleo al aire**: ese es tu momento.

**Lo que suelta:** Prototype Core, Soul Alloy, el Soulforged Sabre, el accesorio de su forma (para
ti, **Whipclaw**) y el **Prototype Learning Module**, que da **+5 % de experiencia para siempre**
(uno por personaje).

> ✨ **Al matar el Muro con nivel 20 te conviertes en Advanced Summoner** y recibes el **Fusion
> Whip**. Aquí empiezan la barra y la Ascensión.

## 14. Progresión por jefe — HARDMODE

> Ahora SÍ eres Advanced Summoner. Los desbloqueos de tu mecánica: **el eco que salta a dos al matar
> Plantera**, **la Última Luz al matar Moon Lord**. **Regla de oro:** todos los huecos llenos y el
> jefe marcado.

| Jefe | Armas | Armadura | Accesorios | Cómo |
|---|---|---|---|---|
| **Queen Slime** | Fusion Matrix (48), Fusion Whip (26) | Herald (22) | Commander's Sigil, Wings, Summoner Emblem | Márcala a ella, no a sus slimes. A media vida vuela |
| **The Twins** | Fusion Matrix (48), Fusion Lash (38) | Herald (22) | Commander's Sigil, Wings, Summoner Emblem | Marca a uno hasta que caiga, luego al otro |
| **The Destroyer** | Sentinel Beacon (53), Fusion Lash (38) | Herald (22) | Commander's Sigil, Wings, Pygmy Necklace | Marca cualquier segmento y quédate arriba. Sus sondas sueltan corazones |
| **Skeletron Prime** | Sentinel Beacon (53), Fusion Lash (38) | Herald (22) | Commander's Sigil, Wings, Summoner Emblem | Marca la cabeza, no los brazos. Solo de noche |
| **Prototype-02** | Sentinel Beacon (53), Nullsteel Lash (40) | Legion (34) | Commander's Sigil, Avenger Emblem | Se despierta con el Awakened Soul Core, cuando han caído los 3 jefes mecánicos |
| **Plantera** | Sentinel Beacon (53), Nullsteel Lash (40) | Legion (34) | Commander's Sigil, Avenger Emblem, Charm of Myths | Cava una arena ancha en la jungla subterránea antes de romper el bulbo |
| **Golem** | Phantom Reliquary (114), Nullsteel Lash (40) | Legion (34) | Warlord's Banner, Hercules Beetle, Pygmy Necklace | Casi no se mueve: tu manada trabaja y tú saltas sus puños |
| **Duke Fishron / Empress of Light** | Phantom Reliquary (114), Nullsteel Lash (40) | Ascendant (37) | Warlord's Banner, Pygmy Necklace, Master Ninja Gear | Duque: en la playa, corre en círculos. Emperatriz: solo de noche |
| **Lunatic Cultist + Pillars** | Phantom Reliquary (114), Nullsteel Lash (40) | Ascendant (37) | Warlord's Banner, Pygmy Necklace, Celestial Shell | Nunca marques a sus copias. Luego los 4 Pilares: mata a sus ejércitos para bajar los escudos |
| **Moon Lord** | Phantom Reliquary (114), Nullsteel Lash (40) | Ascendant (37) | Warlord's Banner, Pygmy Necklace, Ankh Shield | Marca cada ojo mientras está abierto: las manos, la cabeza y luego el núcleo |
| **After the Moon Lord** | Singularity Core (138), Legion Lash (100) | Ascendant (37) | Eternal Crown, Covenant of the Host | La Luminite y los fragmentos de los Pilares hacen tus últimas piezas |

**Cómo llamar a Prototype-02:** con el **Awakened Soul Core**. En hardmode lo vende el Eterno por 12
de oro, o se fabrica con 6 Prototype Core + 3 Soul of Might + 3 Soul of Sight + 3 Soul of Fright.
Suelta el Refined Prototype Core y el Soulforged Greatsaber.
