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
- **La legión** (§10): siete bastones propios. Cada criatura ocupa **medio hueco** y tiene su
  **firma**; los bastones fuertes **se funden** de los que ya tienes.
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

**Armaduras:** una escalera, cada peldaño una parte del oficio (el bono de set solo funciona siendo
Advanced Summoner; las piezas dan huecos y daño a cualquier Invocador):

| Set | Etapa | Piezas | Bono de set |
|---|---|---|---|
| **Herald** (gorro de heraldo) | Adamantita / titanio + seda + almas de luz | +2 huecos, +14 % de daño, +6 % de velocidad de látigo | **LA BARRA:** se llena un 25 % más rápido y el enemigo marcado la llena ×3 (×3,5 con Herald's Mark) |
| **Legion Regalia** | Clorofita + almas de luz | +2 huecos, +22 % de daño, +10 % de velocidad de látigo | **LA ASCENSIÓN:** dura 1 s más y sus ecos llevan un 10 % más del golpe |
| **Ascendant** (corona de luz) | Caparazón de escarabajo + Nullsteel + almas de la vista (tras Golem) | +2 huecos, +34 % de daño | **EL EJÉRCITO:** +2 huecos, y en la Ascensión tus invocaciones ignoran 10 de defensa más |

**Accesorios — la familia del Host:** se funden, y la pieza fundida da lo de sus partes en **un solo
hueco** más su propio regalo (y no se lleva junto a lo que absorbió):

```
Commander's Sigil ─┬─ Legion Standard ──┐
                   └─ Herald's Horn ────┴─ Warlord's Banner ─┐
Eternal Crown ───────────────────────────────────────────────┴─ Covenant of the Host
```

| Accesorio | Receta | Cualquier Invocador | El Advanced Summoner |
|---|---|---|---|
| **Commander's Sigil** | Grillete + 25 huesos + 8 de plata/tungsteno, yunque (antes del Muro) | +5 % de daño | la barra un 30 % más rápida |
| **Legion Standard** | Sigil + Necromantic Scroll + 8 almas de la noche | +1 hueco, +5 % | lo del Sigil y el eco un 10 % más |
| **Herald's Horn** | Sigil + Papyrus Scarab + 10 almas de la vista | +1 hueco, +5 % | lo del Sigil y la Ascensión 1 s más |
| **Warlord's Banner** | Standard + Horn + 10 de ectoplasma (tras Plantera) | +2 huecos, +5 % | todo lo anterior y la Q descansa 2 s menos (nunca menos de 3 s) |
| **Eternal Crown** | Alma de la Manada + Emblema del Vengador + 12 de luminita | +2 huecos, +14 % | la barra un 30 % más rápida y el eco un 5 % más (y lo suyo para el Beast Tamer y el Tech Summoner) |
| **Covenant of the Host** | Banner + Eternal Crown + 8 de luminita | +4 huecos, +19 % | todo lo anterior (la barra un 69 % más rápida, el eco un 15 % más) y la Ascensión pega un 10 % más |

> El Legion Standard y el Herald's Horn se pueden llevar a la vez (dos huecos); el Warlord's Banner
> los junta en uno. El Herald's Horn se llamaba Overclock Governor: si lo tenías, lo conservas con
> el nombre nuevo.

## 10. Armas por etapa — la legión

**Los bastones.** Cada criatura ocupa **medio hueco** (dos por hueco) y **pega más cuantas más haya
vivas**: un **5 % por cada otra**, hasta **+30 %** (siete criaturas). **Ataca embistiendo:** da
vueltas alrededor de su enemigo y se lanza contra él cada cierto tiempo; **solo hace daño en la
embestida**. Por hueco, cada bastón pega entre **0,90× y 0,95×** la invocación de vanilla de su
etapa (con la sinergia al máximo). Los fuertes **se funden** de los que ya tienes, que se gastan:

| Bastón (criatura) | Daño / embestida cada | Receta (etapa) | Firma |
|---|---|---|---|
| **Wisp Lantern** (Wisp) | 5 / 30 ticks | 12 de madera + 6 antorchas, mesa de trabajo (el inicio) | **SPARK:** prende fuego 2 s |
| **Spirit Banner** (Spirit Soldier) | 10 / 36 | 2 Wisp Lantern + 15 huesos, yunque (tras Skeletron) | **VANGUARD:** su primer golpe a un enemigo que no ha golpeado hace poco pega el doble |
| **Construct Core** (Arcane Construct) | 14 / 36 | Spirit Banner + Wisp Lantern + 10 barras infernales, yunque | **BALLAST:** frena de verdad 2 s (40 % menos de movimiento; 15 % a un jefe) |
| **Fusion Matrix** (Fusion Golem) | 26 / 42 | Construct + Spirit + 10 de mitrilo/oricalco + 6 almas de luz | **ARMORBREAKER:** ignora el 25 % de la defensa |
| **Sentinel Beacon** (Arc Sentinel) | 28 / 36 | Matrix + Construct + 12 sagradas + 8 almas de la vista | **DISCHARGE:** electrifica: -8 de defensa en cada golpe, 4 s |
| **Phantom Reliquary** (Phantom Lancer) | 60 / 30 | Beacon + Matrix + 10 espectrales (tras Plantera) | **LANCE:** espera más lejos y su embestida es larga: atraviesa una fila entera |
| **Singularity Core** (Singularity Wraith) | 72 / 30 | Reliquary + Beacon + 12 de luminita + 8 de nebulosa | **VOID:** ignora el 50 % de la defensa y quema con Shadowflame 3 s |

Todos se funden en un yunque de mitrilo/oricalco desde la Fusion Matrix (el Singularity Core, en
el Manipulador Antiguo).

**Los látigos** (solo para el Advanced Summoner): el **Fusion Whip** (al promover; 26 / 20 ticks,
+12 al blanco), el **Fusion Lash** (52 / 26; 8 de mitrilo/oricalco + 6 almas de luz; +12) y el
**Legion Lash** (100 / 20; 12 de luminita + 6 de nebulosa; +24). Sirven para **marcar**: tus
invocaciones atacan al marcado y la barra se llena el doble sobre él.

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

| Etapa | Qué hacer |
|---|---|
| **El inicio** | Fabrica el **Wisp Lantern** (madera y antorchas) |
| **Skeletron** (huesos) | **Spirit Banner** (2 Wisp Lantern + huesos) y el **Commander's Sigil** (Grillete + huesos + plata) |
| **El Inframundo** | **Construct Core** (barras infernales) |
| **Wall of Flesh** | Con nivel 20 y la afinidad Fusion por delante |

> ✨ **Al matar el Muro con nivel 20 te conviertes en Advanced Summoner** y recibes el **Fusion
> Whip**. Aquí empiezan la barra y la Ascensión.

## 14. Progresión por jefe — HARDMODE

> Ahora SÍ eres Advanced Summoner. Los desbloqueos de tu mecánica: **el eco que salta a dos al matar
> Plantera**, **la Última Luz al matar Moon Lord**. **Regla de oro:** todos los huecos llenos y el
> jefe marcado.

| Jefe | Bastón | Armadura | Accesorios |
|---|---|---|---|
| **Queen Slime / Los Gemelos** | **Fusion Matrix** + Fusion Lash | **Herald** | Sigil → **Legion Standard** |
| **The Destroyer / Skeletron Prime** | **Sentinel Beacon** | Herald | Standard + **Herald's Horn** |
| **Prototype-02** (jefe del mod) | Sentinel Beacon | **Legion Regalia** | Standard + Horn |
| **Plantera** 🔓 el eco salta a dos | Sentinel → **Phantom Reliquary** | Legion Regalia | **Warlord's Banner** |
| **Golem** | Phantom Reliquary | Legion Regalia → **Ascendant** | Warlord's Banner |
| **Duke Fishron / Empress of Light / Lunatic Cultist** | Phantom Reliquary | Ascendant | Warlord's Banner |
| **Moon Lord** 🔓 la Última Luz | Phantom Reliquary → **Singularity Core** + **Legion Lash** | Ascendant | Banner + **Eternal Crown** → **Covenant of the Host** |

**Cómo invocar a Prototype-02:** el **Awakened Soul Core** — 6 Prototype Core (de Prototype-01) +
3 Almas de Poder + 3 de Vista + 3 de Miedo, en un yunque de Mithril/Oricalco.
