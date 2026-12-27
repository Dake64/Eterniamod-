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
- Al promover ganas **+1 hueco de invocación**, **+12 % de daño de invocación** y **+5 de
  defensa**; tu rama del árbol te da **4 huecos más** (solo a ti).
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
- **Las placas:** **un 10 % de tu vida máxima por cada hueco de dron pegado**, y reciben los golpes antes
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

**Armaduras:** una escalera: cada set tuyo **se hace con el anterior**. Las piezas sirven a
cualquier Invocador; el bono de las tres, desde el segundo set, solo funciona siendo Tech Summoner.
Los seis de los metales del mod (Soulstone, Animite, Revenite, Wraithite, Aetherium y Nullsteel)
sirven a **cualquier clase**:

| Cuándo | Set | Defensa | Las piezas | Con las tres | De qué se hace |
|---|---|---|---|---|---|
| Desde el principio | **Soulstone** | 10 | +2% de crítico / +2% de daño / +5% de velocidad al moverte | +6% de daño para la clase de tu Alma | 33 Soulstone Bar |
| Desde el principio | **Animite** | 16 | +4% de crítico / +4% de daño / +8% de velocidad al moverte | +10% de daño para la clase de tu Alma y +2 de defensa | el set Soulstone + 27 Animite Bar |
| Bioma maligno, jungla e Inframundo | **Revenite** | 22 | +6% de crítico / +6% de daño / +10% de velocidad al moverte | +14% de daño y +5% de crítico para la clase de tu Alma, y +4 de defensa | el set Animite + 33 Revenite Bar |
| Bioma maligno, jungla e Inframundo | **Packmaster's** | 14 | +1 invocación / +10% de daño de invocación / +5% de daño de invocación y +8% de velocidad al moverte | +1 invocación, y las marcas de tu látigo muerden más | 36 Bee Wax + 20 Leather |
| Inicio del hardmode | **Salvager's** | 22 | +1 invocación y +6% de daño de invocación / +1 invocación y +8% de daño de invocación / +6% de velocidad de látigo y +8% de velocidad al moverte | La chatarra llena la barra un 25% más rápido, y vuela hacia ti desde un 50% más lejos | el set Packmaster's + 25 Adamantite/Titanium Bar + 30 Damaged Circuit + 20 Soul of Night |
| Inicio del hardmode | **Wraithite** | 36 | +6% de crítico / +7% de daño / +3% de crítico y +10% de velocidad al moverte | +16% de daño para la clase de tu Alma y +4 de defensa | 48 Wraithite Bar |
| Inicio del hardmode | **Aetherium** | 46 | +8% de crítico / +9% de daño / +4% de daño y +12% de velocidad al moverte | +22% de daño y +6% de crítico para la clase de tu Alma, y +6 de defensa | el set Wraithite + 33 Aetherium Bar |
| Tras los jefes mecánicos | **Exoframe** | 34 | +1 invocación y +8% de daño de invocación / +1 invocación y +14% de daño de invocación / +10% de velocidad de látigo y +8% de velocidad al moverte | Las placas del traje son un 20% más gruesas, y dura 2 s más | el set Salvager's + 26 Chlorophyte Bar + 8 Drone Chassis + 7 Command Chip + 9 Servo Core |
| Tras los jefes mecánicos | **Nullsteel** | 58 | +10% de crítico / +12% de daño / +5% de daño y +14% de velocidad al moverte | +30% de daño y +10% de crítico para la clase de tu Alma, y +8 de defensa | el set Aetherium + 40 Nullsteel Bar |
| Tras Golem | **Dreadnought** | 37 | +1 invocación y +12% de daño de invocación / +1 invocación y +14% de daño de invocación / +8% de daño de invocación y +10% de velocidad al moverte | +2 huecos de invocación, y el arma y las torretas del traje pegan un 10% más | el set Exoframe + 14 Beetle Husk + 20 Nullsteel Bar + 20 Soul of Fright |

**Accesorios — la familia de la Máquina:** se funden, y la pieza fundida da lo de sus partes en **un
solo hueco** más su propio regalo (y no se lleva junto a lo que absorbió). La tabla acaba con los
que sirven a toda tu clase:

```
Capacitor Bank ─┬─ Fusion Capacitor ──┐
                └─ Reactive Plating ──┴─ Assembly Core ─┐
Eternal Crown ──────────────────────────────────────────┴─ Covenant of the Machine
```

| Accesorio | Qué hace | De qué se hace |
|---|---|---|
| **Capacitor Bank** | +5% de daño de invocación. Tech Summoner: la chatarra llena la barra un 30% más rápido | 8 Energy Crystal + 10 Damaged Circuit |
| **Fusion Capacitor** | +5% de daño de invocación y +1 invocación. Tech Summoner: la chatarra llena la barra un 30% más rápido, y el traje dura 2 s más | **Capacitor Bank** + 1 Summoner Emblem + 10 Ancient Battery |
| **Reactive Plating** | +5% de daño de invocación y +1 invocación. Tech Summoner: la chatarra llena la barra un 30% más rápido, y las placas del traje son un 10% más gruesas | **Capacitor Bank** + 6 Plasma Core + 8 Soul of Light |
| **Assembly Core** | +5% de daño de invocación y +2 invocaciones. Tech Summoner: la chatarra llena la barra un 30% más rápido; el traje dura 2 s más y sus placas son un 10% más gruesas, y después la tecla descansa 2 s menos | **Fusion Capacitor** + **Reactive Plating** + 10 Ectoplasm |
| **Covenant of the Machine** | +19% de daño de invocación y +4 invocaciones. Tech Summoner: la chatarra llena la barra un 69% más rápido; el traje dura 2 s más, sus placas son un 20% más gruesas y su arma y sus torretas pegan un 10% más; después, la tecla descansa 2 s menos | **Assembly Core** + **Eternal Crown** + 8 Luminite Bar |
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

> Los tres pactos de Invocador (el del Host, el de lo Salvaje y el de la Máquina) comparten la
> Eternal Crown: ninguno se lleva con otro ni con la Corona.

> **Cuántas invocaciones caben:** los accesorios de esta familia que dan invocaciones, y la Eternal
> Crown, se llevan con el Pygmy Necklace, pero no con el Soul of the Pack, el Necromantic Scroll ni
> el Papyrus Scarab: con clic derecho se cambia uno por el otro.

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

**Los kits.** El Scout ocupa **medio hueco**; el Missile y el Omega, que son máquinas de guerra,
**dos**; los demás, **uno**. Por hueco, cada dron pega entre **0,89x y 0,96x** la invocación de vanilla de su etapa. Desde la 0.12 **cada modelo vuela y pelea a su manera**.

**Los látigos** son solo del Tech Summoner. Fuera del traje **marcan**: tus drones atacan al marcado
y le pegan más.

(Los números, las recetas y lo que hace cada una salen del juego, de la 0.12. **Izquierdo** y
**derecho** son los clics; **mantén**, dejar el clic apretado.)

| Cuándo | Arma | Daño | Qué hace | Cómo se consigue |
|---|---|---|---|---|
| Desde el principio | **Training Whip** | 8 | Solo la punta restalla: 160% ahí | 10 Wood |
| Desde el principio | **Leather Lash** | 15 | **Izquierdo:** Marca enemigos y debilita a las bestias por domar. **Derecho:** El lazo: arrastra a un enemigo pequeño hasta tus pies | **Training Whip** + 6 Leather + 6 Iron/Lead Bar |
| Bioma maligno, jungla e Inframundo | **Thorn Lash** | 23 | **Izquierdo:** Veneno; las púas que fallan echan raíz. **Derecho:** Una ráfaga de 5 púas venenosas | 1 Snapthorn + 4 Vine |
| Bioma maligno, jungla e Inframundo | **Revenite Lash** | 16 | Una cuerda a tu criatura más cercana, que vuela contra el enemigo | 13 Revenite Bar |
| Bioma maligno, jungla e Inframundo | **Bloodfang Whip** | 25 | Muerde al ir y desgarra al volver; los marcados sangran | **Leather Lash** + 8 Demonite/Crimtane Bar + 6 Shadow Scale/Tissue Sample |
| Bioma maligno, jungla e Inframundo | **Molten Lash** | 40 | **Izquierdo:** Prende a los marcados. **Mantén el izquierdo:** Un anillo de fuego que crece; suelta y azota | **Leather Lash** + 10 Hellstone Bar |
| Tras Skeletron | **Scout Drone Kit** | 18 · 10 de maná | SCOUT: ilumina al enemigo y los tiros de todos los drones se curvan hacia él | 1 Drone Chassis + 1 Servo Core + 1 Command Chip |
| Tras Skeletron | **Repeater Drone Kit** | 20 · 10 de maná | REPEATER: pasa sobre el enemigo disparando 5 tiros | **Scout Drone Kit** + 1 Minishark + 1 Drone Chassis + 1 Servo Core + 1 Command Chip |
| Tras Skeletron | **Tesla Drone Kit** | 39 · 12 de maná | TESLA: una valla de rayos entre dos de ellos | **Scout Drone Kit** + 1 Drone Chassis + 1 Servo Core + 1 Command Chip + 4 Plasma Core |
| Inicio del hardmode | **Tech Whip** | 32 | Una garra: recoge chatarra y la lanza con el siguiente latigazo | Tu regalo al despertar |
| Inicio del hardmode | **Circuit Lash** | 37 | Se queda enchufado: la corriente va del enemigo a tus drones | 8 Mythril/Orichalcum Bar + 10 Damaged Circuit |
| Inicio del hardmode | **Plasma Drone Kit** | 63 · 12 de maná | PLASMA: un bombardero, dos bombas por pasada | **Tesla Drone Kit** + 1 Drone Chassis + 1 Servo Core + 1 Command Chip + 4 Plasma Core + 8 Mythril/Orichalcum Bar |
| Tras los jefes mecánicos | **Rail Drone Kit** | 125 · 14 de maná | RAIL: un francotirador cuyo tiro atraviesa a 3 enemigos | **Repeater Drone Kit** + 2 Drone Chassis + 1 Servo Core + 1 Command Chip + 6 Ancient Battery + 8 Hallowed Bar |
| Tras los jefes mecánicos | **Nullsteel Lash** | 40 | Su punta sale detrás del enemigo, hasta a 24 casillas, a través de los muros | **Revenite Lash** + 10 Nullsteel Bar |
| Tras Plantera | **Missile Drone Kit** | 510 · 15 de maná | MISSILE: tres misiles que buscan y estallan | **Plasma Drone Kit** + 2 Drone Chassis + 1 Servo Core + 2 Command Chip + 10 Ancient Battery + 8 Chlorophyte Bar + 6 Ectoplasm |
| Tras el Moon Lord | **Omega Lash** | 108 | **Izquierdo:** Marca al enemigo para toda la flota. **Mantén el derecho:** Dibuja una ruta y 5 drones la vuelan disparando | **Circuit Lash** + 10 Luminite Bar + 8 Ancient Battery |
| Tras el Moon Lord | **Omega Drone Kit** | 282 · 16 de maná | **Izquierdo:** OMEGA: una cuña que nunca deja de disparar. **Derecho:** 3 o más se unen en una NAVE DE GUERRA durante 6 s | **Missile Drone Kit** + 1 Drone Chassis + 1 Servo Core + 1 Command Chip + 8 Ancient Battery + 10 Luminite Bar |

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

| Jefe | Armas | Armadura | Accesorios | Cómo |
|---|---|---|---|---|
| **King Slime** | Training Whip (8), Leather Lash (15) | Soulstone (10) | Soul of the Pack, Hermes Boots, Cloud in a Bottle | Quédate en una plataforma y no le quites el látigo al Rey |
| **Eye of Cthulhu** | Leather Lash (15) | Animite (16) | Soul of the Pack, Band of Regeneration | Corre de lado por una plataforma larga y no le quites el látigo |
| **Eater / Brain** | Thorn Lash (23), Leather Lash (15) | Animite (16) | Soul of the Pack, Band of Regeneration, Feral Claws (your whip) | Devorador: dale a cualquier segmento. Cerebro: primero los Creepers |
| **Queen Bee** | Bloodfang Whip (25), Thorn Lash (23) | Revenite (22) | Soul of the Pack, Feral Claws (your whip) | Pelea a cielo abierto: limpia su colmena antes de despertarla |
| **Skeletron** | Molten Lash (40), Bloodfang Whip (25) | Packmaster's (14) | Soul of the Pack, Pygmy Necklace (Witch Doctor) | Marca una mano, luego la otra, luego la cabeza. Acaba antes del amanecer |
| **Deerclops** | Repeater Drone Kit (20), Scout Drone Kit (18) | Packmaster's (14) | Capacitor Bank, Soul of the Pack, Pygmy Necklace, Bewitching Table | No corras lejos: lejos de todos no se le puede hacer daño |
| **Prototype-01** | Tesla Drone Kit (39), Scout Drone Kit (18) | Packmaster's (14) | Capacitor Bank, Soul of the Pack, Pygmy Necklace, Lightning Boots | Copia TU clase. Sus ataques van en orden y luego descansa con el núcleo al aire: azótalo ahí |
| **Wall of Flesh** | Tesla Drone Kit (39), Molten Lash (40) | Packmaster's (14) | Capacitor Bank, Whipclaw, Summoning Potion, Bewitching Table | Un puente largo por el Inframundo; no le quites el látigo a la boca |

**Cómo llamar a Prototype-01:** con el **Corrupted Soul Core**. Lo vende el Eterno por 3 de oro en
cuanto llevas un Alma de clase, o se fabrica en un yunque (2 Ancient Battery + 6 Energy Crystal + 10
Damaged Circuit). Es **cuatro jefes en uno**: toma la forma de TU Alma, así que a ti te sale con un
látigo y sus criaturas, como un Invocador. Sus ataques van siempre **en el mismo orden** y al final
descansa **con el núcleo al aire**: ese es tu momento.

**Lo que suelta:** Prototype Core, Soul Alloy, el Soulforged Sabre, el accesorio de su forma (para
ti, **Whipclaw**) y el **Prototype Learning Module**, que da **+5 % de experiencia para siempre**
(uno por personaje).

> ✨ **Al matar el Muro con nivel 20 te conviertes en Tech Summoner** y recibes el **Tech Whip**.
> Aquí empiezan la chatarra y ASSEMBLE.

## 15. Progresión por jefe — HARDMODE

> Ahora SÍ eres Tech Summoner. Los desbloqueos de tu mecánica: **la torreta del hombro al matar
> Plantera** y **todo el arsenal al matar Moon Lord**. **Regla de oro:** todos los huecos llenos
> de drones y pasar por encima de la chatarra.

| Jefe | Armas | Armadura | Accesorios | Cómo |
|---|---|---|---|---|
| **Queen Slime** | Tech Whip (32), Plasma Drone Kit (63) | Salvager's (22) | Capacitor Bank, Wings, Summoner Emblem | Márcala a ella, no a sus slimes. A media vida vuela |
| **The Twins** | Plasma Drone Kit (63), Circuit Lash (37) | Salvager's (22) | Fusion Capacitor, Reactive Plating, Wings, Summoner Emblem | Marca a uno hasta que caiga, luego al otro |
| **The Destroyer** | Rail Drone Kit (125), Circuit Lash (37) | Salvager's (22) | Fusion Capacitor, Reactive Plating, Wings, Pygmy Necklace | Marca cualquier segmento y quédate arriba. Sus sondas sueltan corazones |
| **Skeletron Prime** | Rail Drone Kit (125), Circuit Lash (37) | Salvager's (22) | Fusion Capacitor, Reactive Plating, Wings, Summoner Emblem | Marca la cabeza, no los brazos. Solo de noche |
| **Prototype-02** | Rail Drone Kit (125), Nullsteel Lash (40) | Exoframe (34) | Fusion Capacitor, Reactive Plating, Avenger Emblem | Se despierta con el Awakened Soul Core, cuando han caído los 3 jefes mecánicos |
| **Plantera** | Rail Drone Kit (125), Nullsteel Lash (40) | Exoframe (34) | Fusion Capacitor, Reactive Plating, Avenger Emblem, Charm of Myths | Cava una arena ancha en la jungla subterránea antes de romper el bulbo |
| **Golem** | Missile Drone Kit (510), Rail Drone Kit (125) | Exoframe (34) | Assembly Core, Hercules Beetle, Pygmy Necklace | Casi no se mueve: tu manada trabaja y tú saltas sus puños |
| **Duke Fishron / Empress of Light** | Missile Drone Kit (510), Rail Drone Kit (125) | Dreadnought (37) | Assembly Core, Pygmy Necklace, Master Ninja Gear | Duque: en la playa, corre en círculos. Emperatriz: solo de noche |
| **Lunatic Cultist + Pillars** | Missile Drone Kit (510), Rail Drone Kit (125) | Dreadnought (37) | Assembly Core, Pygmy Necklace, Celestial Shell | Nunca marques a sus copias. Luego los 4 Pilares: mata a sus ejércitos para bajar los escudos |
| **Moon Lord** | Missile Drone Kit (510), Rail Drone Kit (125) | Dreadnought (37) | Assembly Core, Pygmy Necklace, Ankh Shield | Marca cada ojo mientras está abierto: las manos, la cabeza y luego el núcleo |
| **After the Moon Lord** | Omega Drone Kit (282), Omega Lash (108) | Dreadnought (37) | Eternal Crown, Covenant of the Machine | La Luminite y los fragmentos de los Pilares hacen tus últimas piezas |

**Cómo llamar a Prototype-02:** con el **Awakened Soul Core**. En hardmode lo vende el Eterno por 12
de oro, o se fabrica con 6 Prototype Core + 3 Soul of Might + 3 Soul of Sight + 3 Soul of Fright.
Suelta el Refined Prototype Core y el Soulforged Greatsaber.
