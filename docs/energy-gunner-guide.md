# Guía del Artillero de Energía (Energy Gunner)

Guía completa para jugar al Energy Gunner de cero, como si vieras un vídeo de cómo se juega.
Todos los números salen del código a fecha de esta guía; si el balance se ajusta, revísalos.

> Estado al 05-12-2026: **TERMINADO (sale en la 0.10)**, rehecho entero sobre el diseño del dueño
> —**el calor se gasta**— y equilibrado en peleas simuladas (`tools/sim_energy_discharge.ps1`).
> Nadie lo ha jugado todavía: lo que haya que arreglar lo dirán quienes lo jueguen. Hasta la 0.9 su
> calor era un termostato (más daño entre el 70 y el 99 %) y no tenía habilidad en la Q.

---

## 1. Qué eres

El Energy Gunner **carga y descarga.** Sus armas de energía no gastan munición: cada disparo
**calienta** el arma y **guarda su daño** en ese calor. Con la Q sueltas todo de golpe como **la
DESCARGA**: un **rayo** que atraviesa en línea a todo lo que toca y paga lo que guardaste. Tu
identidad es: **disparar → ver subir el calor → descargar justo antes de quemarte.**

- **El calor** (§4): sube con cada disparo y guarda su daño; si paras, se enfría y lo guardado se
  enfría con él. Al 100 % **te sobrecalientas**: te quema y bloquea el arma.
- **La Descarga** (§5): la Q, desde el **30 %** de calor. Todo el calor sale como un rayo y vuelve
  a 0. **Sin enfriamiento fijo: el coste es el calor.**
- **Tres niveles** (§6): la Descarga; tras Plantera, **la línea roja** (descargar al 90 % o más es
  una **SOBRECARGA**); tras Moon Lord, el rayo dura más, **se barre con el cursor** y sobrecalentarse
  ya no bloquea.
- **Las firmas** (§10): cada una de tus 21 armas hace algo propio (y algunas cambian tu Descarga).
- Al promover ganas además **+12 % de daño a distancia** y **+5 % de crítico** fijos.
- Lo verás todo: sobre tu cabeza, **la barra de calor** con una **marca dorada** (lista, al 30 %) y
  **la línea roja** (al 90 %, tenue hasta Plantera), y una lectura con lo que pagará:
  **DISCHARGE 306** u **OVERLOAD 459**.

## 2. Cómo te conviertes en Energy Gunner

**Antes de hardmode NO eres Energy Gunner** — eres un Ranger base. Te conviertes al **matar el Muro
de Carne con nivel 20**, y la subclase la decide tu **afinidad más alta** entre las del Ranger
(**Energy**, Bow, Gun, Music).

- Para salir Energy Gunner, tu **afinidad Energy** debe ser la mayor: súbela con la **rama Energy**
  del árbol.
- Antes del Muro, habla con el **Eternal → "Read my soul"**: te dice hacia qué subclase vas.
- Al promover recibes la **Energy Sidearm** (32 / 20 t): tu primera arma de energía. **Suena y dice
  "READY"** en cuanto tu calor alcanza para descargar: te enseña la tecla.
- El calor y la Descarga llegan al promover. Las armas de energía del mod se pueden fabricar
  desde el inicio del hardmode.

## 3. ⚙️ Configuración obligatoria (no te la saltes)

tModLoader **no asigna las teclas automáticamente**. Ve a `Esc → Controles` y revisa:

- **"Class Skill"** — la Descarga. Si está en blanco, asígnale una tecla (la Q, por ejemplo). *(Es el
  error #1 de todo el mundo.)*

La tecla **P** abre tu menú (Soul / Stats / Passives / Codex en pestañas).

## 4. El calor

**Las seis reglas:**

1. **Solo las armas de energía calientan** (las 21 del mod y la Energy Sidearm). Las de vanilla y las
   del Gunslinger no. No hay candado: puedes llevar cualquier arma.
2. **Cada disparo guarda su daño** en el calor (el daño del arma con tus bonos, cada proyectil: la
   escopeta guarda sus cinco perdigones).
3. **Todas tus armas se llenan en unos 5 segundos de fuego seguido**, rápidas o lentas (las que
   "corren calientes", antes). Así descargas más o menos igual de seguido con cualquiera.
4. **Si dejas de disparar medio segundo, el calor se enfría** (de 100 a 0 en unos 3 segundos), y lo
   guardado se enfría en la misma proporción: la Descarga paga por el calor que todavía **tienes**.
5. **Mantener el calor da poco:** solo cadencia, **+5 %** desde el 40 % y **+10 %** desde el 70 %. El
   daño grande está en la Descarga.
6. **Al 100 % te sobrecalientas:** te hace **30 de daño**, te prende fuego 3 s y el arma queda
   **bloqueada** hasta enfriarse al 30 % (al 60 % tras Plantera; tras Moon Lord no se bloquea: ventila
   al 40 % y sigues, pero sigue quemando).

> Quien **nunca** pulsa la Q se sobrecalienta una y otra vez y pierde cerca de **la mitad** de su
> daño antes de Moon Lord. La Q no es un extra: es la subclase.

## 5. La Q — la DESCARGA

- Necesita **30 %** de calor (25 % con Capacitor; 20 % con el set Coilwright; nunca menos del 10 %).
  Si no llegas, dice **DISCHARGE AT 30%** y no gasta nada.
- **Todo el calor sale como un rayo** de 50 casillas, recto desde tu mano: atraviesa a todos los
  enemigos de la línea y **se para en las paredes**. Dura **1 segundo** y golpea **6 veces** (una cada
  10 ticks).
- **Paga el 20 % de lo que guardó el calor**, repartido en esos 6 golpes. No hace crítico, para que la
  cifra de la barra sea exacta (a un enemigo que se queda en el rayo, menos su defensa).
- **Un rayo más largo golpea más veces**, cada golpe igual de fuerte: el de Moon Lord (1,5 s, 9 golpes)
  paga la mitad más; Long Exposure y la Laser Rifle, un tercio más.
- **Tus armas siguen disparando mientras sale el rayo**, y lo que calientas es ya tu próxima Descarga.
- El calor queda en **0** (en 15 % con Afterglow) y lo guardado también.
- **El ritmo:** una Descarga cada 4-5 segundos de fuego seguido. El momento ideal es **justo antes del
  disparo que te sobrecalentaría**; tras Plantera, eso ya es **más allá de la línea roja**.

## 6. Los 3 niveles de tu mecánica (crecen con el mundo)

| Nivel | Cuándo | Qué cambia |
|---|---|---|
| **AWAKENED** | Al despertar (el Muro) | La Descarga. Sobrecalentado: bloqueado hasta el 30 %. |
| **DEEPENED** | Al morir **Plantera** | **La línea roja (90 %):** una Descarga ahí o más arriba es una **SOBRECARGA**: paga **×1,5** y su línea **se queda ardiendo 3 s** (un 10 % de un golpe cada medio segundo a lo que pise). Sobrecalentado: se libera al 60 %. La Descarga paga un 10 % más. |
| **PERFECTED** | Al morir **Moon Lord** | Sobrecalentarse **ya no bloquea** (ventila al 40 %; aún quema). El rayo dura **1,5 s** (9 golpes) y **sigue a tu cursor**. La Descarga paga un 20 % más. |

> 🔔 Al morir Plantera (y luego Moon Lord), unos dos segundos después se repite la ceremonia del
> Despertar con **YOUR MECHANIC DEEPENS** y lo que ganaste.

## 7. El árbol de pasivas (rama Energy)

Diecinueve nodos en cadena y la keystone. Cada uno da **un bono para cualquier Ranger** y **un giro
de la Descarga para el Energy Gunner**:

| Nodo | Coste | Cualquier Ranger | El Energy Gunner |
|---|---|---|---|
| **Heat Sink** | 1 | +4 % de daño a distancia | el calor espera 1 s más antes de enfriarse |
| **Capacitor** | 1 | +4 % de velocidad a distancia | la Descarga está lista desde el 25 % |
| **Focused Lens** | 2 | +10 % de crítico | el rayo es un tercio más ancho |
| **Thermal Feedback** | 2 | +6 % de daño a distancia | tus disparos calientan un 15 % más |
| **Overclock** | 3 | +8 % de velocidad a distancia | la cadencia de la zona caliente empieza en el 30 % |
| **Refractory Lining** | 3 | +6 de defensa | sobrecalentarte quema un tercio menos |
| **Expanded Core** | 3 | +5 % de daño a distancia | +20 de calor máximo (cabe más daño guardado) |
| **Scorch** | 4 | +10 % de crítico | la Descarga prende fuego 4 s |
| **Afterglow** | 4 | +5 % de daño a distancia | la Descarga te deja al 15 %, no en 0 |
| **Long Exposure** | 4 | +5 % de daño a distancia | el rayo dura un tercio más y golpea un tercio más |
| **Chain Reaction** | 5 | +20 de vida | cada enemigo que mata la Descarga te devuelve un 10 % de calor |
| **Red Zone** | 5 | +4 % de crítico | la línea roja empieza en el 85 % (desde Plantera) |
| **Plasma Conduits** | 5 | +5 de penetración | el rayo atraviesa bloques |
| **Emergency Vent** | 6 | +20 de vida | un sobrecalentamiento libera el arma un 25 % antes |
| **Overload Coil** | 6 | +5 % de daño a distancia | la Sobrecarga pega ×1,75, no ×1,5 |
| **Lingering Charge** | 6 | +4 % de crítico | 3 s tras el rayo, tus disparos de energía pegan un 15 % más (y salen más grandes) |
| **Burning Ground** | 7 | +5 % de daño a distancia | la línea ardiendo dura y quema el doble |
| **Pressure Valve** | 7 | +20 de vida | un sobrecalentamiento golpea a los enemigos a 14 casillas por un 10 % de lo guardado |
| **Twin Coils** | 7 | +5 % de daño a distancia | la Descarga lanza un segundo rayo fino al enemigo más cercano que esté a 10° o más del primero (40 % de cada golpe) |
| **MELTDOWN** (keystone) | 8 | — | al 100 %, en vez de bloquearse, sale sola una Descarga gratis que **siempre** es Sobrecarga (aunque aún no hayas matado a Plantera), con su línea ardiendo; la quemadura sigue doliendo |

(Los 8 nodos de antes —Energy Core, Overcharge, Plasma Reactor...— y la keystone Overcharged Core se
retiraron en la 0.10: quien los tenía recupera sus puntos.)

## 8. Stats — qué subir

**Afinidad Energy primero** (define la subclase). Después **Power** (más daño por disparo: más daño
guardado **y** una Descarga más grande), **Precision** (crítico: tus disparos sí hacen crítico,
aunque el rayo no) y **Vitality** (sobrecalentarte quema). **Focus no sirve**: es maná.

## 9. Armadura y accesorios

**Armaduras:** una escalera: cada set tuyo **se hace con el anterior**. Las piezas sirven a
cualquier Ranger; el bono de las tres, desde el segundo set, solo funciona siendo Energy Gunner. Los
seis de los metales del mod (Soulstone, Animite, Revenite, Wraithite, Aetherium y Nullsteel) sirven
a **cualquier clase**:

| Cuándo | Set | Defensa | Las piezas | Con las tres | De qué se hace |
|---|---|---|---|---|---|
| Desde el principio | **Soulstone** | 10 | +2% de crítico / +2% de daño / +5% de velocidad al moverte | +6% de daño para la clase de tu Alma | 33 Soulstone Bar |
| Desde el principio | **Animite** | 16 | +4% de crítico / +4% de daño / +8% de velocidad al moverte | +10% de daño para la clase de tu Alma y +2 de defensa | el set Soulstone + 27 Animite Bar |
| Bioma maligno, jungla e Inframundo | **Revenite** | 22 | +6% de crítico / +6% de daño / +10% de velocidad al moverte | +14% de daño y +5% de crítico para la clase de tu Alma, y +4 de defensa | el set Animite + 33 Revenite Bar |
| Tras Skeletron | **Hunter's** | 17 | +6% de crítico a distancia / +8% de daño a distancia / +6% de velocidad a distancia y +8% de velocidad al moverte | La Concentración sube un 30% más rápido | 105 Bone + 90 Cobweb |
| Inicio del hardmode | **Coilwright** | 27 | +6% de daño a distancia y +4% de crítico a distancia / +8% de daño a distancia y +4% de crítico a distancia / +4% de crítico a distancia y +8% de velocidad al moverte | La Descarga está lista con un 10% menos de calor, y al enfriarte lo guardado baja a la mitad de velocidad | el set Hunter's + 25 Adamantite/Titanium Bar + 15 Energy Crystal + 20 Soul of Light |
| Inicio del hardmode | **Wraithite** | 36 | +6% de crítico / +7% de daño / +3% de crítico y +10% de velocidad al moverte | +16% de daño para la clase de tu Alma y +4 de defensa | 48 Wraithite Bar |
| Inicio del hardmode | **Aetherium** | 46 | +8% de crítico / +9% de daño / +4% de daño y +12% de velocidad al moverte | +22% de daño y +6% de crítico para la clase de tu Alma, y +6 de defensa | el set Wraithite + 33 Aetherium Bar |
| Tras los jefes mecánicos | **Reactor** | 39 | +10% de crítico a distancia / +14% de daño a distancia / +6% de velocidad a distancia y +8% de velocidad al moverte | Tus disparos de energía calientan un 15% menos, así caben más, y la Descarga paga un 20% más | el set Coilwright + 26 Chlorophyte Bar + 30 Plasma Core + 19 Ancient Battery |
| Tras los jefes mecánicos | **Nullsteel** | 58 | +10% de crítico / +12% de daño / +5% de daño y +14% de velocidad al moverte | +30% de daño y +10% de crítico para la clase de tu Alma, y +8 de defensa | el set Aetherium + 40 Nullsteel Bar |
| Tras Plantera | **Fusion Exo** | 43 | +12% de daño a distancia y +6% de crítico a distancia / +14% de daño a distancia y +4% de crítico a distancia / +8% de crítico a distancia y +10% de velocidad al moverte | La línea roja empieza un 10% antes, y una SOBRECARGA multiplica por 0,25 más | el set Reactor + 21 Shroomite Bar + 21 Nullsteel Bar + 15 Plasma Core |

**Accesorios — la familia del reactor:** se funden, y la pieza fundida da lo de sus partes en **un
solo hueco** más su propio regalo (y no se lleva junto a lo que absorbió). La tabla acaba con los
que sirven a toda tu clase:

```
Coolant Rig ─┬─ Heat Sink Array ─────┐
             └─ Refractory Plating ──┴─ Arc Condenser ─┐
Eternal Sight ─────────────────────────────────────────┴─ Covenant of the Reactor
```

| Accesorio | Qué hace | De qué se hace |
|---|---|---|
| **Coolant Rig** | +4% de crítico a distancia. Energy Gunner: tus disparos de energía calientan un 10% menos, así caben más antes del rojo | 12 Energetic Fragment + 8 Damaged Circuit + 1 Shackle |
| **Heat Sink Array** | +10% de crítico a distancia. Energy Gunner: tus disparos calientan un 10% menos, y al enfriarte lo guardado baja un 25% más lento | **Coolant Rig** + 1 Ranger Emblem + 8 Ancient Battery |
| **Refractory Plating** | +4% de crítico a distancia y +6 de defensa. Energy Gunner: tus disparos calientan un 10% menos, y el sobrecalentamiento quema la mitad | **Coolant Rig** + 1 Obsidian Shield + 6 Hallowed Bar |
| **Arc Condenser** | +10% de crítico a distancia y +6 de defensa. Energy Gunner: tus disparos calientan un 10% menos; al enfriarte lo guardado baja un 25% más lento; el sobrecalentamiento quema la mitad. La Descarga paga un 15% más | **Heat Sink Array** + **Refractory Plating** + 10 Shroomite Bar |
| **Covenant of the Reactor** | +14% de daño, +18% de crítico a distancia y +6 de defensa. Energy Gunner: tus disparos calientan un 23,5% menos; al enfriarte lo guardado baja un 25% más lento; el sobrecalentamiento quema la mitad; la Descarga paga un 45% más | **Arc Condenser** + **Eternal Sight** + 8 Luminite Bar |
| **Soul of the Hunt** | Para cualquier Ranger. +6% de daño a distancia, +3% de crítico, +5% de velocidad al moverte | 8 Leather + 12 Feather + 8 Iron/Lead Bar, o lo vende el Eterno |
| **Chainstring** | Para cualquier Ranger. +6% de daño y +4% de crítico a distancia. Cuando te golpean, se tensa: tu siguiente disparo en 3 s hace un 50% más de daño, y una flecha o bala atraviesa a todos los enemigos | Cae de Prototype-01 (siempre) |
| **Eternal Sight** | La pieza final del Ranger. +14% de daño y +8% de crítico a distancia. Energy Gunner: tus disparos de energía calientan un 15% menos y la Descarga paga un 10% más. Archer: la Concentración sube un 30% más rápido y los Disparos Perfectos pegan un 15% más. Gunslinger: tus balas ven los puntos débiles un 15% más grandes y cada verbo dura un 10% más | **Soul of the Hunt** + 1 Avenger Emblem + 12 Luminite Bar |
| **Fletcher's Satchel** | Para cualquier Ranger. +4% de crítico a distancia. 15% de no gastar munición. Cada octavo disparo hace un 40% más | 8 Leather + 6 Feather + 6 Revenite Bar |
| **Longshot Monocle** | Para cualquier Ranger. +8% de daño y +4% de crítico a distancia. Lo mismo que la Satchel, y +1% de daño por cada 5 casillas que te separan del enemigo, hasta un 12% | **Fletcher's Satchel** + 1 Ranger Emblem + 4 Lens + 8 Soul of Light |
| **Ricochet Compass** | Para cualquier Ranger. +10% de daño y +8% de crítico a distancia. Lo mismo que el Monocle, y un disparo que mata salta al enemigo más cercano (hasta 20 casillas) con el 75% de su daño | **Longshot Monocle** + 6 Beetle Husk + 8 Shroomite Bar |
| **Kestrel Wings** | Para cualquier Ranger. Vuelo y caída lenta. Mantén Abajo mientras vuelas para quedarte quieto en el aire. +6% de crítico a distancia en el aire | 20 Soul of Flight + 15 Feather + 10 Soul of Light |
| **Windreader Wings** | Para cualquier Ranger. Vuelo y caída lenta. Mantén Abajo mientras vuelas para quedarte quieto en el aire. +10% de crítico a distancia en el aire | **Kestrel Wings** + 8 Shroomite Bar + 8 Ectoplasm |
| **Winged Terraspark Boots** | Las Terraspark Boots y el par de alas que quieras (de Terraria, de Eternia o de otro mod) en un solo hueco: hacen todo lo de las dos y se ven tus alas. Júntalas con otro par para cambiarlas: te devuelven las que tenían | 1 Terraspark Boots + 1 any wings + 5 Soul of Might + 5 Soul of Sight + 5 Soul of Fright |
| **Fourfold Wings** | Cuatro alas, una de cada Alma. Hacen lo de las cuatro: el picado (170 de daño en 11 casillas), 2 s más de vuelo con maná, quedarte quieto en el aire, +10% de crítico a distancia en el aire y más vuelo por cada hueco de invocación | **Meteorfall Wings** + 8 Refined Prototype Core + 10 Luminite Bar + 20 Soul of Flight |

**Tónico:** el **Coolant Draught** enfría más rápido, calienta un 15 % menos y parte a la mitad la
quemadura del sobrecalentamiento (ya no la anula: llenar al 100 % gratis no sería una decisión).

## 10. Armas por etapa — el arsenal

Cada arma está entre **0,92× y 1,00×** el arma de balas de vanilla de su etapa (contando lo que su
firma añade contra un solo enemigo). Las rápidas calientan poco con cada disparo (la Pulse SMG, 2 de
100) y las lentas mucho (el Railgun Mk II, 13). **Los prototipos de laboratorio**, los de antes del
Muro, van con balas y no calientan: son de cualquier Ranger.

(Los números, las recetas y lo que hace cada una salen del juego, de la 0.12. **Izquierdo** y
**derecho** son los clics; **mantén**, dejar el clic apretado.)

| Cuándo | Arma | Daño | Qué hace | Cómo se consigue |
|---|---|---|---|---|
| Bioma maligno, jungla e Inframundo | **Experimental Plasma Shotgun** | 9 | **Izquierdo:** Cinco gotas de plasma. **Derecho:** Bombéala, hasta 3 veces: 5 gotas más cada una | 15 Energetic Fragment + 6 Plasma Core + 10 Energy Crystal |
| Bioma maligno, jungla e Inframundo | **Pulse Launcher** | 12 | **Izquierdo:** Cargas que se pegan, hasta 10. **Derecho:** Hazlas estallar todas | 12 Energetic Fragment + 8 Energy Crystal + 3 Plasma Core |
| Bioma maligno, jungla e Inframundo | **Experimental Photon Rifle** | 28 | **Izquierdo:** Luz que rebota en los muros y deja hilos. **Derecho:** Enciende cada hilo como un rayo | 1 Space Gun + 8 Energy Crystal + 5 Plasma Core |
| Tras Skeletron | **Spark Carbine** | 11 | **Izquierdo:** Moverte la carga: los tiros cargados saltan. **Derecho:** Suelta la carga como un trueno, hasta el 600% | 8 Energetic Fragment + 6 Damaged Circuit + 8 Iron/Lead Bar |
| Tras Skeletron | **Tesla Repeater** | 15 | **Izquierdo:** Un chorro de cuentas cargadas. **Derecho:** Nodos en el aire que lanzan las cuentas como rayos | 12 Energetic Fragment + 8 Damaged Circuit + 4 Energy Crystal |
| Tras Skeletron | **Coil Pistol** | 20 | **Izquierdo:** Dispara a una moneda en el aire: hasta el 500%. **Derecho:** Lanza una moneda, 3 en el aire | 1 Flintlock Pistol + 8 Energetic Fragment + 5 Damaged Circuit |
| Tras Skeletron | **Electromagnetic Rifle** | 38 | **Izquierdo:** Los dardos vuelven norte o sur a los enemigos, y los dos chocan. **Derecho:** Da la vuelta a los imanes | 12 Energetic Fragment + 6 Energy Crystal + 10 Damaged Circuit |
| Tras Skeletron | **Unstable Plasma Cannon** | 68 | **Mantén el izquierdo** para cargar, 500% en el rojo; si te pasas, te estalla en las manos | 12 Energy Crystal + 6 Plasma Core + 10 Damaged Circuit |
| Tras Skeletron | **Railgun Prototype** | 78 | **Izquierdo:** Lento y exacto. **Derecho:** Plántalo: 500% a través de todo | 8 Plasma Core + 12 Energy Crystal + 12 Damaged Circuit |
| Inicio del hardmode | **Pulse SMG** | 26 | **Izquierdo:** Un arma pequeña con una caldera grande. **Derecho:** Suelta el vapor: hasta el 700% y 20 de calor menos | 8 Mythril/Orichalcum Bar + 14 Energy Crystal |
| Inicio del hardmode | **Plasma Carbine** | 30 | Gotas pegajosas: la 10.ª las hace estallar todas al 250% | **Spark Carbine** + 8 Mythril/Orichalcum Bar + 8 Energy Crystal |
| Inicio del hardmode | **Energy Sidearm** | 32 | Cada 8.º tiro el cargador sale volando: dispara cuando encaja, 200% | Tu regalo al despertar |
| Inicio del hardmode | **Laser Rifle** | 43 | Cada 3.er tiro dibuja una línea en el suelo que se levanta | 8 Mythril/Orichalcum Bar + 10 Energy Crystal + 6 Soul of Light |
| Inicio del hardmode | **Beam Pistol** | 52 | De cerca el rayo es un sable: 160% a todos | **Coil Pistol** + 8 Mythril/Orichalcum Bar + 4 Plasma Core + 8 Soul of Light |
| Inicio del hardmode | **Railgun Mk II** | 130 | **Izquierdo:** Varillas de acero que quedan clavadas, hasta 6. **Derecho:** El imán: vuelven todas a través de los enemigos | **Railgun Prototype** + 10 Adamantite/Titanium Bar + 2 Plasma Core + 3 Ancient Battery |
| Tras los jefes mecánicos | **Tesla Cannon** | 44 | **Izquierdo:** Rayo que salta a dos enemigos más. **Derecho:** Una bola lenta de trueno | **Tesla Repeater** + 10 Hallowed Bar + 10 Energy Crystal + 8 Soul of Night |
| Tras los jefes mecánicos | **Ion Rifle** | 55 | **Izquierdo:** Proyectiles que se curvan hacia el enemigo. **Derecho:** Tras 8 aciertos: un rayo del satélite | **Electromagnetic Rifle** + 10 Hallowed Bar + 5 Plasma Core + 8 Soul of Sight |
| Tras los jefes mecánicos | **Plasma Shotgun** | 21 | Su fogonazo se come los disparos que tiene delante y te los da | **Experimental Plasma Shotgun** + 1 Onyx Blaster + 5 Adamantite/Titanium Bar + 4 Plasma Core + 8 Soul of Might |
| Tras los jefes mecánicos | **Pulse Accelerator** | 25 | **Izquierdo:** Más rápido con cada tiro seguido. **Derecho:** Cambia de marcha con la aguja en el verde | **Pulse SMG** + 10 Chlorophyte Bar + 10 Energy Crystal + 6 Soul of Fright |
| Tras los jefes mecánicos | **Hyper Beam** | 34 | **Izquierdo:** Un rayo rápido que atraviesa. **Mantén el derecho** hasta 12 tiros y suéltalos como una ola | **Laser Rifle** + 12 Chlorophyte Bar + 12 Plasma Core + 6 Ancient Battery |
| Tras los jefes mecánicos | **Quantum Rifle** | 49 | **Izquierdo:** Proyectiles guiados que dejan una puerta donde acaban. **Derecho:** Cruza la puerta más cercana | **Ion Rifle** + 12 Chlorophyte Bar + 8 Plasma Core + 4 Ancient Battery |
| Tras los jefes mecánicos | **Photon Blaster** | 54 | **Mantén el izquierdo** en tres pasos: 260%, 560%, 1040% | **Experimental Photon Rifle** + 10 Chlorophyte Bar + 6 Plasma Core + 5 Ancient Battery, o cae de Martian Saucer (25%) |
| Tras los jefes mecánicos | **Arc Cannon** | 69 | **Mantén el izquierdo** sobre un enemigo: un chorro que muerde cada vez más | **Tesla Cannon** + 10 Chlorophyte Bar + 8 Plasma Core + 8 Soul of Fright |
| Tras Plantera | **Fusion Rifle** | 60 | **Izquierdo:** Se calienta mucho y paga pasada la línea roja. **Mantén el izquierdo:** Salen 7 celdas juntas | **Beam Pistol** + 10 Spectre Bar + 8 Plasma Core + 5 Ancient Battery |
| Tras Plantera | **Nova Cannon** | 81 | **Izquierdo:** Cada tiro es una estrella que muere al chocar. **Derecho:** Un sol pequeño que crece: dispárale | **Unstable Plasma Cannon** + 1 Super Star Shooter + 8 Spectre Bar + 8 Plasma Core + 6 Ancient Battery |
| Tras Plantera | **Neutron Launcher** | 121 | **Izquierdo:** Estrellas guiadas que atraen enemigos. **Derecho:** Una estrella pesada: dale 6 y se derrumba | **Pulse Launcher** + 10 Spectre Bar + 8 Ancient Battery + 8 Plasma Core |
| Tras el Moon Lord | **Celestial Beam** | 94 | **Izquierdo:** Cada octavo tiro hace caer una estrella. **Derecho:** Un prisma: tus rayos salen en siete colores | **Hyper Beam** + 10 Luminite Bar + 14 Nebula Fragment + 8 Ancient Battery |
| Tras el Moon Lord | **Eternia Reactor Cannon** | 117 | Sigue disparando y se abren dos cañones sobre tus hombros | **Fusion Rifle** + 14 Luminite Bar + 16 Stardust Fragment + 12 Ancient Battery, o cae de Moon Lord (11.1%) |
| Tras el Moon Lord | **Antimatter Cannon** | 254 | **Izquierdo:** Antimateria: la explosión crece con tu calor. **Derecho:** Materia: donde se juntan las dos, 300% | **Nova Cannon** + 10 Luminite Bar + 12 Vortex Fragment + 8 Ancient Battery |
| Tras el Moon Lord | **Singularity Rifle** | 362 | **Izquierdo:** Un tiro a través de todo; cada quinto abre un pozo. **Derecho:** Un agujero que traga disparos y los escupe | **Quantum Rifle** + 1 Vortex Beater + 10 Luminite Bar + 10 Ancient Battery |
| Tras el Moon Lord | **Stellar Railgun** | 443 | **Izquierdo:** A cada enemigo que golpea lo golpea otra vez. **Derecho:** Junta 4 tiros en uno: 760% | **Railgun Mk II** + 14 Luminite Bar + 16 Solar Fragment + 12 Ancient Battery |

**Los materiales:** el **Energy Crystal** y el **Plasma Core** caen de las **Meteor Heads** (1 de
cada 4 y 1 de cada 15) y de los marcianos; la **Ancient Battery**, de los enemigos de la
**Mazmorra** (1 de cada 20), de los marcianos y de algunos cofres; el **Energetic Fragment**, de las
Meteor Heads, y el **Damaged Circuit**, de la Mazmorra.

## 11. 🔁 El bucle de combate

**El ritmo:** dispara → el calor sube (la barra pasa la marca dorada) → **sigue** hasta casi el
final → **Q justo antes del disparo que te sobrecalentaría** → el rayo sale y tú sigues disparando →
otra vez.

**Contra un jefe:** antes de Moon Lord el rayo es fijo: **apunta antes de pulsar** y no lo sueltes
si el jefe se va a mover. Tras Plantera, descarga **pasada la línea roja**: la Sobrecarga paga ×1,5 y
deja el suelo ardiendo bajo el jefe. Tras Moon Lord, el rayo te sigue: barre con él.

**Contra hordas:** ponte en línea con ellos. El rayo atraviesa a todos; con Twin Coils, un segundo
rayo busca a otro; el Reactor Cannon cubre el doble.

**Si te pasas:** el arma se bloquea y te quema. Con **MELTDOWN**, llegar al 100 % ya no bloquea: sale
sola una Sobrecarga gratis (pero quema igual).

## 12. Errores comunes

- ❌ **La Q no hace nada** → mira `Esc → Controles → Class Skill`. Si dice **DISCHARGE AT 30%**, te
  falta calor.
- ❌ **Me sobrecaliento todo el rato** → estás olvidando la Q. Descarga en cuanto el calor pase la
  línea roja (o casi al final antes de Plantera).
- ❌ **Mi Descarga pega poco** → descargaste con poco calor, o paraste de disparar y lo guardado se
  enfrió. Descarga con el arma caliente y sin pausas largas.
- ❌ **El rayo falló al jefe** → antes de Moon Lord el rayo no se mueve: apunta antes, o usa el Hyper
  Beam.
- ❌ **Mi arma de vanilla no calienta** → solo las armas de energía calientan.
- ❌ **Busco el +20 % de daño de la zona crítica** → ya no existe desde la 0.10: mantener el calor solo
  da cadencia; el daño está en la Descarga.

---

## 13. Progresión por jefe — PRE-HARDMODE

> ⚠️ **Antes del Muro NO eres Energy Gunner** — eres un Ranger base, sin calor ni Descarga. Tu
> objetivo pre-HM: **subir afinidad Energy** (rama Energy del árbol) y juntar materiales.

| Jefe | Armas | Armadura | Accesorios | Cómo |
|---|---|---|---|---|
| **King Slime** | Scrap Pistol (9), Hunter's Branch (5) | Soulstone (10) | Soul of the Hunt, Hermes Boots, Cloud in a Bottle | Súbete a una plataforma y dispárale hacia abajo |
| **Eye of Cthulhu** | Rattler SMG (5), Wind Whisper (9) | Animite (16) | Soul of the Hunt, Shark Tooth Necklace | Dispara mientras flota y corre de lado cuando embiste |
| **Eater / Brain** | Chatterbox (9), Rattler SMG (5) | Animite (16) | Soul of the Hunt, Shark Tooth Necklace, Band of Regeneration | Devorador: dispara a lo largo de su cuerpo. Cerebro: primero los Creepers |
| **Queen Bee** | Experimental Photon Rifle (28), Pulse Launcher (12) | Revenite (22) | Soul of the Hunt, Shark Tooth Necklace | Esquiva sus embestidas arriba y abajo, y dispara mientras flota |
| **Skeletron** | Experimental Photon Rifle (28), Experimental Plasma Shotgun (9) | Revenite (22) | Soul of the Hunt, Obsidian Skull | Primero las manos, luego la cabeza. Acaba antes del amanecer |
| **Deerclops** | Coil Pistol (20), Spark Carbine (11) | Hunter's (17) | Soul of the Hunt, Obsidian Shield | No corras lejos: lejos de todos no se le puede hacer daño |
| **Prototype-01** | Electromagnetic Rifle (38), Tesla Repeater (15) | Hunter's (17) | Soul of the Hunt, Obsidian Shield, Lightning Boots | Copia TU clase. Sus ataques van en orden y luego descansa con el núcleo al aire: dispárale ahí |
| **Wall of Flesh** | Unstable Plasma Cannon (68), Railgun Prototype (78) | Hunter's (17) | Soul of the Hunt, Chainstring, Archery Potion, Shark Tooth Necklace | Un puente largo por el Inframundo; apunta a los ojos |

**Cómo llamar a Prototype-01:** con el **Corrupted Soul Core**. Lo vende el Eterno por 3 de oro en
cuanto llevas un Alma de clase, o se fabrica en un yunque (2 Ancient Battery + 6 Energy Crystal + 10
Damaged Circuit). Es **cuatro jefes en uno**: toma la forma de TU Alma, así que a ti te sale con un
arco, como un Ranger. Sus ataques van siempre **en el mismo orden** y al final descansa **con el
núcleo al aire**: ese es tu momento.

**Lo que suelta:** Prototype Core, Soul Alloy, el Soulforged Sabre, el accesorio de su forma (para
ti, **Chainstring**) y el **Prototype Learning Module**, que da **+5 % de experiencia para siempre**
(uno por personaje).

> ✨ **Al matar el Muro con nivel 20 te conviertes en Energy Gunner** y recibes la **Energy Sidearm**.
> Aquí empiezan el calor y la Descarga.

## 14. Progresión por jefe — HARDMODE

> Ahora SÍ eres Energy Gunner. Los desbloqueos de tu mecánica: **la línea roja al matar Plantera**,
> **el rayo que se barre al matar Moon Lord**. **Regla de oro:** no te quedes con el calor; gástalo.

| Jefe | Armas | Armadura | Accesorios | Cómo |
|---|---|---|---|---|
| **Queen Slime** | Energy Sidearm (32), Laser Rifle (43) | Coilwright (27) | Coolant Rig, Wings, Ranger Emblem | Ten una plataforma por encima de ella; a media vida vuela |
| **The Twins** | Pulse SMG (26), Beam Pistol (52) | Coilwright (27) | Heat Sink Array, Wings, Ranger Emblem | De uno en uno: primero Retinazer, que nunca deja de disparar |
| **The Destroyer** | Railgun Mk II (130), Plasma Carbine (30) | Coilwright (27) | Heat Sink Array, Wings, Cross Necklace | Lo que atraviesa le da a muchos segmentos. Sus sondas sueltan corazones |
| **Skeletron Prime** | Tesla Cannon (44), Ion Rifle (55) | Coilwright (27) | Heat Sink Array, Wings, Ranger Emblem | Ve a la cabeza, los brazos pueden esperar. Solo de noche |
| **Prototype-02** | Arc Cannon (69), Pulse Accelerator (25) | Reactor (39) | Heat Sink Array, Refractory Plating, Avenger Emblem | Se despierta con el Awakened Soul Core, cuando han caído los 3 jefes mecánicos |
| **Plantera** | Hyper Beam (34), Quantum Rifle (49) | Reactor (39) | Heat Sink Array, Refractory Plating, Avenger Emblem, Charm of Myths | Cava una arena ancha en la jungla subterránea antes de romper el bulbo |
| **Golem** | Fusion Rifle (60), Nova Cannon (81) | Fusion Exo (43) | Arc Condenser, Sniper Scope, Ankh Shield | Casi no se mueve: aléjate de sus puños |
| **Duke Fishron / Empress of Light** | Neutron Launcher (121), Fusion Rifle (60) | Fusion Exo (43) | Arc Condenser, Destroyer Emblem, Master Ninja Gear | Duque: en la playa, corre en círculos. Emperatriz: solo de noche |
| **Lunatic Cultist + Pillars** | Nova Cannon (81), Fusion Rifle (60) | Fusion Exo (43) | Arc Condenser, Celestial Shell, Sniper Scope | Nunca les des a sus copias. Luego los 4 Pilares: mata a sus ejércitos para bajar los escudos |
| **Moon Lord** | Fusion Rifle (60), Neutron Launcher (121) | Fusion Exo (43) | Arc Condenser, Celestial Shell, Ankh Shield | Dale a cada ojo mientras está abierto: las manos, la cabeza y luego el núcleo |
| **After the Moon Lord** | Celestial Beam (94), Stellar Railgun (443) | Fusion Exo (43) | Eternal Sight, Covenant of the Reactor | La Luminite y los fragmentos de los Pilares hacen tus últimas piezas |

**Cómo llamar a Prototype-02:** con el **Awakened Soul Core**. En hardmode lo vende el Eterno por 12
de oro, o se fabrica con 6 Prototype Core + 3 Soul of Might + 3 Soul of Sight + 3 Soul of Fright.
Suelta el Refined Prototype Core y el Soulforged Greatsaber.
