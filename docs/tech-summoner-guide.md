# Guía del Invocador Tecnológico (Tech Summoner)

Guía completa para jugar al Tech Summoner de cero, como si vieras un vídeo de cómo se juega.
Todos los números salen del código a fecha de esta guía; si el balance se ajusta, revísalos.

> Estado al 10-12-2026: **TERMINADO (sale en la 0.10)**, rehecho entero sobre la idea del dueño
> —**que tus robots se peguen a tu cuerpo y te den una armadura y un arma especial, distinta para
> cada invocación**— y equilibrado en peleas simuladas (`tools/sim_tech_assemble.ps1`). Nadie lo ha
> jugado todavía: lo que haya que arreglar lo dirán quienes lo jueguen. Hasta la 0.9 tenía un
> Power Core que se cargaba solo y una Q de 5 s de más daño (el Overdrive).

---

## 1. Qué eres

El Tech Summoner **fabrica sus drones** y, cuando junta bastante chatarra, **se los pone encima**:
los drones vuelan hasta ti, se te pegan al cuerpo y te dan **un traje con placas y un arma que
disparas tú**. Tu identidad es: **desplegar la flota → recoger la chatarra → ASSEMBLE.**

- **La barra SCRAP** (§4): tus drones les arrancan **piezas** a los enemigos; las recoges pasando
  por encima y llenan la barra.
- **ASSEMBLE** (§5): la Q con la barra llena. Durante **10 s** llevas a tus drones puestos: sus
  **placas** reciben los golpes y tu clic dispara **el arma del traje**, que lleva la fuerza de
  **toda la flota**. Luego la Q **descansa**.
- **Siete trajes** (§6): el traje es el del dron que más tienes fuera. Cada uno trae **su arma y
  lo propio de su armadura**: el Tesla electrocuta, el Rail atraviesa la fila, el Missile lanza
  misiles que buscan…
- **Tres niveles** (§7): el traje; tras Plantera tu segundo tipo de dron se suma como **torreta en
  el hombro**; tras Moon Lord, **todos** tus tipos de dron.
- **Los drones** (§11): siete kits que se fabrican con piezas tech (nunca se encuentran hechos).
- Al promover ganas **+12 % de daño de invocación** y **+5 de defensa**; tu rama del árbol te da
  **4 huecos de invocación más** (solo a ti).
- Lo verás todo: sobre tu cabeza, **SCRAP** con su barra; llena, **ASSEMBLE - READY**; mientras
  la Q descansa, **rest 12s**; con el traje puesto, **PLATES** con el traje y los segundos (por
  ejemplo **Tesla +2 8s**: un traje Tesla con dos torretas al que le quedan 8 s).

## 2. Cómo te conviertes en Tech Summoner

**Antes de hardmode NO eres Tech Summoner** — eres un Invocador base. Te conviertes al **matar el
Muro de Carne con nivel 20**, y la subclase la decide tu **afinidad más alta** entre las del
Invocador (**Beast**, **Fusion**, **Tech**).

- Para salir Tech Summoner, tu **afinidad Tech** debe ser la mayor: súbela con la **rama Tech**
  del árbol.
- Antes del Muro, habla con el **Eternal → "Read my soul"**: te dice hacia qué subclase vas.
- Al promover recibes el **Tech Whip** (32 de daño, 24 ticks; tus invocaciones pegan **+12** a su
  blanco).
- Los kits de dron los puede usar cualquiera desde el principio; la barra, la chatarra y ASSEMBLE
  llegan al promover.

## 3. ⚙️ Configuración obligatoria (no te la saltes)

tModLoader **no asigna las teclas automáticamente**. Ve a `Esc → Controles` y revisa:

- **"Class Skill"** — ASSEMBLE. Si está en blanco, asígnale una tecla (la Q, por ejemplo).
  *(Es el error #1 de todo el mundo.)*

La tecla **P** abre tu menú (Soul / Stats / Passives / Codex en pestañas).

## 4. La barra SCRAP (la chatarra)

**Las cinco reglas:**

1. **Solo tus drones arrancan piezas** (sus rayos y sus misiles). Ni el látigo ni las invocaciones
   de vanilla.
2. Cada dron arranca **una pieza cada 7 s de disparo, más o menos** (0,14 por segundo), sea rápido
   o lento: un Rail lento junta lo mismo que un Omega rápido. Un enemigo que muere a manos de tus
   drones suelta **3**.
3. **Las piezas caen al suelo y tienes que pasar por encima.** Cerca (unas 7 casillas) vuelan hacia
   ti, como los objetos. Duran **8 s** y parpadean antes de irse. Son **solo tuyas**: en
   multijugador cada uno ve y recoge las suyas.
4. **Cada pieza llena un 5 %** (20 piezas, la barra entera).
5. **La barra no baja** fuera de combate (la chatarra es tuya), pero tampoco se llena sola. Dentro
   del traje no cae chatarra ni se recoge (salvo con el traje Repeater o ENDLESS ASSEMBLY).

> El equipo y la rama la llenan más rápido: el Capacitor Bank un 30 %, Salvage Protocol un 25 %,
> el set Salvager un 25 % (y la chatarra vuela hacia ti desde más lejos). Con el equipo de cada
> etapa, contra un jefe la barra tarda unos **4-11 s**, más o menos lo que descansa la Q.

## 5. La Q — ASSEMBLE

Con la barra llena y **al menos un dron fuera**, pulsa la Q (sin drones avisa "No drone is out:
deploy one first" y no gasta nada):

- **Tus drones vuelan hasta ti y se te pegan** (brazo, hombros, espalda, piernas…). Sale
  **"ASSEMBLE: TESLA!"** (o el traje que sea). La barra vuelve a 0.
- **El traje dura 10 s.** Mientras, tus drones no pelean solos: **peleas tú.**
- **El arma del traje:** tu clic la dispara hacia el cursor. Lo que tenías en la mano espera (ni
  armas, ni pico, ni bloques; **las pociones sí**). Su fuerza es la de **toda la flota**: lo que
  harían por segundo todos los drones pegados, **x1,1** (x1,3 desde Plantera), más los bonos del
  equipo. Así cuentan todos tus drones, sean del tipo que sean.
- **Las placas:** **un 10 % de tu vida máxima por cada dron pegado**, y reciben los golpes antes
  que tú. Un golpe que cabe entero en las placas **no te quita vida** (suena a metal); uno más
  grande pasa más flojo y las rompe. Rotas: **"PLATES BROKEN!"**, los drones caen echando chispas
  y **tardan 5 s en reiniciarse** (no pelean ni cuentan para otra Q).
- **Soltarlo:** el traje acaba al acabarse su tiempo, al romperse las placas, al morir o
  **pulsando la Q otra vez** (los drones se sueltan y vuelven a pelear). Después, **la Q descansa
  15 s** (con equipo, menos; nunca menos de 5).

## 6. Los siete trajes

El traje es el del **tipo de dron que más tienes fuera** (empate: el más avanzado). Su arma y lo
propio de su armadura:

| Traje | El arma (la disparas tú) | Lo propio de su armadura |
|---|---|---|
| **Scout** | **bláster de brazo:** un tiro cada 12 ticks que tuerce un poco hacia el enemigo | ligera: placas un 20 % más finas, +25 % de velocidad y saltas más |
| **Repeater** | **minigun:** mientras mantienes, gira de un tiro cada 12 ticks a uno cada 4 en 1,5 s | sus balas siguen arrancando chatarra dentro del traje, y cada pieza llena 1,5 veces |
| **Tesla** | **guantelete Tesla:** un rayo cada 24 ticks que salta entre 4 enemigos y los electrifica (-8 de defensa) | quien te golpea con su cuerpo recibe una descarga |
| **Plasma** | **cañón de plasma:** una bola lenta cada 36 ticks que estalla al tocar y quema 3 s | placas al rojo: queman al que te golpea con su cuerpo |
| **Rail** | **brazo railgun:** mantienes el clic y dispara solo al cargarse; atraviesa toda la fila | la más pesada: placas un 50 % más gruesas, un 15 % más lento |
| **Missile** | **lanzamisiles de hombro:** un abanico de 3 misiles cada 45 ticks, cada uno busca su enemigo | si algo te golpea con su cuerpo, las placas estallan y **empujan lejos** a todo lo que te rodea |
| **Omega** | **matriz Omega:** ráfagas de 3 tiros cada 30 ticks; cada tiro atraviesa 3 enemigos y electrifica | la completa: placas un 30 % más gruesas y +15 % de velocidad |

> Las respuestas de las placas (Tesla, Plasma, Missile) salen tanto si las placas paran el golpe
> como si pasa, como mucho una vez cada medio segundo.

## 7. Los 3 niveles de tu mecánica (crecen con el mundo)

| Nivel | Cuándo | Qué cambia |
|---|---|---|
| **AWAKENED** | Al despertar (el Muro) | El traje del tipo que más tienes. El arma lleva **x1,1** la flota. |
| **DEEPENED** | Al morir **Plantera** | **THE SHOULDER TURRET:** tu **segundo** tipo de dron se suma como **torreta en el hombro** que dispara sola su arma al enemigo más cercano que vea. El arma del traje lleva **x1,3** la flota. |
| **PERFECTED** | Al morir **Moon Lord** | **THE FULL ARSENAL:** **todos** los demás tipos que tienes fuera se suman, cada uno con su torreta **y lo propio de su armadura** (las placas y la velocidad se suman; responden todas a la vez). |

- Desde Plantera, además, la chatarra llena un 20 % más rápido y las placas y el arma son un 10 %
  más fuertes (tras Moon Lord, un 40 % y un 20 %).
- **El traje siempre dura 10 s y la Q descansa 15 s**: lo que crece es su fuerza y sus torretas.
- Una torreta pega **el 40 %** de lo que harían los drones de su tipo, **encima** del arma del traje.
- "ASSEMBLE: TESLA +2!" te dice cuántas torretas llevas.

> 🔔 Al morir Plantera (y luego Moon Lord), unos dos segundos después se repite la ceremonia del
> Despertar con **YOUR MECHANIC DEEPENS** y lo que ganaste.

## 8. El árbol de pasivas (rama Tech)

Diecinueve nodos en cadena y la keystone. Cada uno da **un bono para cualquier Invocador** y **un
giro de la chatarra, las placas o el traje para el Tech Summoner**. Los **huecos** de los nodos 3,
8, 13 y 18 son solo para el Tech Summoner:

| Nodo | Coste | Cualquier Invocador | El Tech Summoner |
|---|---|---|---|
| **Salvage Protocol** | 1 | +4 % de daño de invocación | cada pieza de chatarra llena un 25 % más |
| **Targeting Uplink** | 1 | +6 % de velocidad de látigo | tus drones ven un 40 % más lejos y la chatarra vuela hacia ti desde el doble |
| **Spare Chassis** | 2 | +4 % de daño de invocación | **+1 hueco** |
| **Reinforced Plating** | 2 | +10 % de alcance de látigo | placas un 15 % más gruesas |
| **Calibrated Arms** | 3 | +5 % de daño de invocación | el arma del traje, un 10 % más fuerte |
| **Extended Frame** | 3 | +25 % de empuje de invocación | el traje dura 2 s más |
| **Field Repairs** | 3 | +1 hueco de centinela | rotas las placas, los drones se reinician en 3 s, no 5 |
| **Hangar Bay** | 4 | +4 % de daño de invocación | **+1 hueco** |
| **Quick Release** | 4 | +20 de vida | la Q descansa 3 s menos |
| **Turret Servos** | 4 | +5 % de daño de invocación | las torretas disparan un 25 % más rápido (desde Plantera) |
| **Rapid Cycling** | 5 | +6 % de velocidad de látigo | tus drones disparan un 15 % más rápido, y el arma del traje lo lleva |
| **Reactive Armor** | 5 | +5 de penetración de invocación | la respuesta de las placas a un golpe, un 50 % más fuerte |
| **Assembly Line** | 5 | +4 % de daño de invocación | **+1 hueco** |
| **Self-Repair** | 6 | +6 de defensa | las placas se reparan un 1 % por segundo |
| **Full Load** | 6 | +5 % de daño de invocación | ASSEMBLE deja un quinto de la chatarra en la barra |
| **Steady Arms** | 6 | +20 de vida | con las placas por encima de la mitad, el arma un 15 % más fuerte |
| **Scrap Furnace** | 7 | +5 % de daño de invocación | cada enemigo que mata el arma del traje lo alarga 1 s (6 como mucho) |
| **Grand Hangar** | 7 | +4 % de daño de invocación | **+1 hueco** |
| **Final Plate** | 7 | +20 de vida | una vez por traje, el golpe que rompería las placas las deja en 1 |
| **ENDLESS ASSEMBLY** (keystone) | 8 | — | dentro del traje la chatarra sigue cayendo de lo que golpea su arma; si la barra está llena cuando el traje se acaba por tiempo, tus drones **se vuelven a pegar al momento**, sin descanso (una vez; el segundo traje acaba con el descanso) |

(Los 8 nodos de antes —Tech Protocol, War Machine, Nanoswarm…— y la keystone COMBAT PROTOCOL se
retiraron en la 0.10: quien los tenía recupera sus puntos. Daban crítico a las invocaciones, que
nunca hacen crítico.)

## 9. Stats — qué subir

**Afinidad Tech primero** (define la subclase; además da a tus invocaciones **penetración de
armadura**, hasta 10). Después **Power** (+% a todo el daño: tus drones y el arma del traje
también), **Vitality** (vida, y con ella **placas más gruesas**: son un 10 % de tu vida máxima por
dron) y **Agility** (dentro del traje te mueves y apuntas a la vez). **Precision no sirve: las
invocaciones nunca hacen crítico.** **Focus casi no sirve**: solo pagas el maná de invocar.

Cada milestone del Tech Summoner da **+2 de penetración de invocación** y **+2 % de daño de
invocación**.

## 10. Armadura y accesorios

**Armaduras:** una escalera, cada peldaño una parte del oficio (el bono de set solo funciona siendo
Tech Summoner; las piezas dan huecos y daño a cualquier Invocador):

| Set | Etapa | Piezas | Bono de set |
|---|---|---|---|
| **Salvager** (máscara de soldador) | Adamantita / titanio + Damaged Circuit + almas de la noche | +2 huecos, +14 % de daño, +6 % de velocidad de látigo | **LA CHATARRA:** la barra se llena un 25 % más rápido y la chatarra vuela hacia ti desde un 50 % más lejos |
| **Exoframe** | Clorofita + piezas de dron | +2 huecos, +22 % de daño, +10 % de velocidad de látigo | **EL TRAJE:** placas un 20 % más gruesas y el traje dura 2 s más |
| **Dreadnought** (cabeza de máquina) | Caparazón de escarabajo + Nullsteel + almas del miedo (tras Golem) | +2 huecos, +34 % de daño | **EL ARSENAL:** +2 huecos, y el arma del traje y sus torretas pegan un 10 % más |

**Accesorios — la familia de la Máquina:** se funden, y la pieza fundida da lo de sus partes en
**un solo hueco** más su propio regalo (y no se lleva junto a lo que absorbió):

```
Capacitor Bank ─┬─ Fusion Capacitor ──┐
                └─ Reactive Plating ──┴─ Assembly Core ─┐
Eternal Crown ──────────────────────────────────────────┴─ Covenant of the Machine
```

| Accesorio | Receta | Cualquier Invocador | El Tech Summoner |
|---|---|---|---|
| **Capacitor Bank** | 8 Energy Crystal + 10 Damaged Circuit, yunque (antes del Muro) | +5 % de daño | la chatarra llena un 30 % más |
| **Fusion Capacitor** | Bank + Emblema de Invocador + 10 Ancient Battery, yunque de mitrilo | +1 hueco, +5 % | lo del Bank y el traje 2 s más |
| **Reactive Plating** | Bank + 6 Plasma Core + 8 almas de luz, yunque de mitrilo | +1 hueco, +5 % | lo del Bank y placas un 10 % más gruesas |
| **Assembly Core** | Fusion Capacitor + Reactive Plating + 10 de ectoplasma (tras Plantera) | +2 huecos, +5 % | todo lo anterior y la Q descansa 2 s menos |
| **Eternal Crown** | Alma de la Manada + Emblema del Vengador + 12 de luminita | +2 huecos, +14 % | la chatarra un 30 % más y placas un 10 % más (y lo suyo para los otros dos Invocadores) |
| **Covenant of the Machine** | Assembly Core + Eternal Crown + 8 de luminita | +4 huecos, +19 % | todo lo anterior (chatarra un 69 % más, traje 2 s más, placas un 20 % más, Q 2 s menos) y el arma y sus torretas pegan un 10 % más |

> Los tres pactos de Invocador (el del Host, el de lo Salvaje y el de la Máquina) comparten la
> Eternal Crown: ninguno se lleva con otro ni con la Corona.

## 11. Armas por etapa — los drones

**Los drones se fabrican, nunca se encuentran.** Primero las tres piezas, en un yunque:

| Pieza | Receta |
|---|---|
| **Drone Chassis** | 10 Energetic Fragment + 5 Damaged Circuit |
| **Servo Core** | 5 Energy Crystal + 4 Damaged Circuit |
| **Command Chip** | 8 Damaged Circuit + 3 Energy Crystal |

**De dónde sale la chatarra tech del mundo:** los **Meteor Heads** sueltan Energetic Fragment
(siempre), Energy Crystal y a veces un Plasma Core; los enemigos de la **Mazmorra** (Angry Bones,
Dark Caster, Cursed Skull), Damaged Circuit y a veces una Ancient Battery; la **invasión marciana**,
Energy Crystal, Plasma Core y Ancient Battery. También hay baterías en cofres.

**Los kits.** Cada dron ocupa **un hueco**. Por hueco, cada dron pega entre **0,90x y 0,96x** la
invocación de vanilla de su etapa. Cada uno dispara a su manera (el Tesla electrifica, el Plasma
quema, el Rail atraviesa, el Missile persigue y explota):

| Kit (dron) | Daño / disparo cada | Receta (además de las piezas) | Etapa |
|---|---|---|---|
| **Scout** | 35 / 48 ticks | 1 chasis, 1 servo, 1 chip; yunque | la Mazmorra |
| **Repeater** | 20 / 26 | 2, 2, 1 + 15 Energetic Fragment | la Mazmorra |
| **Tesla** | 39 / 38 | 2, 2, 2 + 4 Plasma Core | el fin de pre-hardmode |
| **Plasma** | 63 / 40 | 3, 3, 2 + 8 Plasma Core + 8 de mitrilo/oricalco; yunque de mitrilo | inicio de hardmode |
| **Rail** | 125 / 62 | 4, 3, 3 + 6 Ancient Battery + 10 barras sagradas | tras los mecánicos |
| **Missile** | 258 / 52 | 5, 4, 4 + 10 Ancient Battery + 8 de clorofita + 6 de ectoplasma | tras Plantera |
| **Omega** | 143 / 24 | 6, 5, 5 + 15 Ancient Battery + 10 de luminita; Manipulador Antiguo | tras Moon Lord |

**Los látigos** (solo para el Tech Summoner): el **Tech Whip** (al promover; 32 / 24 ticks, +12 al
blanco), el **Circuit Lash** (37 / 26; 8 de mitrilo/oricalco + 10 Damaged Circuit; +12) y el
**Omega Lash** (108 / 20; 12 de luminita + 8 Ancient Battery; +24). Fuera del traje sirven para
**marcar**: tus drones atacan al marcado y le pegan más.

**Las invocaciones de vanilla también pelean**, pero **no sueltan chatarra ni se pegan al traje**:
el traje es de drones. Llena tus huecos con drones.

## 12. 🔁 El bucle de combate

**El ritmo:** despliega tus drones → **marca al jefe** con el látigo → tus drones le arrancan
piezas → **pasa por encima de ellas** → **ASSEMBLE - READY** → **Q** → 10 s disparando el arma
del traje (apunta: ahora el daño es tuyo) → la Q descansa 15 s mientras vuelves a juntar
chatarra → otra vez.

**Qué drones llevar:**
- **Antes de Plantera** solo cuenta el traje: lleva **un solo tipo**, el mejor que tengas.
- **Desde Plantera** lleva **dos tipos**: el que más tengas es el traje y el otro, la torreta.
- **Desde Moon Lord** cada tipo que lleves es una torreta más y suma lo de su armadura: el Omega
  como traje y unos pocos de los otros.

**Contra un jefe:** quédate cerca de él para recoger las piezas que le arrancan tus drones. Con
las placas llenas aguanta los golpes (Steady Arms premia no perderlas) y no gastes la Q si el jefe
está a punto de cambiar de fase lejos de ti.

**Contra hordas:** los enemigos que mueren sueltan 3 piezas: la barra se llena muy rápido. El
Tesla, el Plasma y el Omega pegan a varios a la vez, y Scrap Furnace alarga el traje con cada
muerte.

## 13. Errores comunes

- ❌ **La Q no hace nada** → mira `Esc → Controles → Class Skill`. Si la barra no dice **READY**,
  aún no está llena; si dice **rest**, la Q está descansando; si sale "No drone is out", despliega
  un dron.
- ❌ **La barra no sube** → solo tus **drones** arrancan piezas (no el látigo ni las invocaciones
  de vanilla), y **tienes que pasar por encima** de ellas: duran 8 s en el suelo.
- ❌ **El traje se acabó antes de tiempo** → se rompieron las placas (**PLATES BROKEN!**): tus
  drones tardan 5 s en volver. Más vida, Reinforced Plating y el Exoframe las engordan.
- ❌ **No puedo usar mi arma dentro del traje** → es así: dentro del traje disparas el arma del
  traje. Las pociones sí funcionan.
- ❌ **Mi traje no es el que quería** → es el del tipo de dron que más tienes fuera. Llévate más de
  ese.
- ❌ **Busco el Power Core o el Overdrive** → ya no existen desde la 0.10: la chatarra y ASSEMBLE
  los sustituyen. Los nodos viejos devolvieron sus puntos.

---

## 14. Progresión por jefe — PRE-HARDMODE

> ⚠️ **Antes del Muro NO eres Tech Summoner** — eres un Invocador base, sin barra ni ASSEMBLE.
> Tu objetivo pre-HM: **subir afinidad Tech** (rama Tech del árbol) y montar tus primeros drones.

| Etapa | Qué hacer |
|---|---|
| **Los meteoritos** | Mata Meteor Heads: Energetic Fragment, Energy Crystal y algún Plasma Core |
| **Skeletron** (la Mazmorra) | Damaged Circuit de sus enemigos → las tres piezas → **Scout** y **Repeater**, y el **Capacitor Bank** |
| **Antes del Muro** | **Tesla** (4 Plasma Core) |
| **Wall of Flesh** | Con nivel 20 y la afinidad Tech por delante |

> ✨ **Al matar el Muro con nivel 20 te conviertes en Tech Summoner** y recibes el **Tech Whip**.
> Aquí empiezan la chatarra y ASSEMBLE.

## 15. Progresión por jefe — HARDMODE

> Ahora SÍ eres Tech Summoner. Los desbloqueos de tu mecánica: **la torreta del hombro al matar
> Plantera** y **todo el arsenal al matar Moon Lord**. **Regla de oro:** todos los huecos llenos
> de drones y pasar por encima de la chatarra.

| Jefe | Drones | Armadura | Accesorios |
|---|---|---|---|
| **Queen Slime / Los Gemelos** | **Plasma** + Circuit Lash | **Salvager** | Bank → **Fusion Capacitor** o **Reactive Plating** |
| **The Destroyer / Skeletron Prime** | Plasma → **Rail** | Salvager | Fusion Capacitor + Reactive Plating |
| **Prototype-02** (jefe del mod) | Rail | **Exoframe** | Fusion Capacitor + Reactive Plating |
| **Plantera** 🔓 la torreta | Rail → **Missile** (y unos Rail como torreta) | Exoframe | **Assembly Core** |
| **Golem** | Missile + Rail | Exoframe → **Dreadnought** | Assembly Core |
| **Duke Fishron / Empress of Light / Lunatic Cultist** | Missile + Rail | Dreadnought | Assembly Core |
| **Moon Lord** 🔓 todo el arsenal | **Omega** + Omega Lash, y unos Missile y Rail | Dreadnought | Assembly Core + **Eternal Crown** → **Covenant of the Machine** |

**Cómo invocar a Prototype-02:** el **Awakened Soul Core** — 6 Prototype Core (de Prototype-01) +
3 Almas de Poder + 3 de Vista + 3 de Miedo, en un yunque de Mithril/Oricalco.
