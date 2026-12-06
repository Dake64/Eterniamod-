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

**Armaduras:** una escalera, cada peldaño una parte del oficio (el bono de set solo funciona siendo
Energy Gunner; las piezas dan daño y crítico a cualquier Ranger):

| Set | Etapa | Bono de set |
|---|---|---|
| **Coilwright** (gorra con gafas de cobre y lente cian) | Adamantita / titanio + Energy Crystal + almas de luz | **EL CICLO:** la Descarga está lista con 10 % menos de calor (20 %; 15 % con Capacitor), y lo guardado se enfría la mitad de rápido |
| **Reactor Suit** | Clorofita + Plasma Core + Ancient Battery | **LA DESCARGA:** tus disparos calientan un 15 % menos (caben más) y la Descarga paga un 20 % más |
| **Fusion Exo** (casco blanco con visor naranja) | Champiñita + Nullsteel + Plasma Core (tras Golem) | **LA LÍNEA ROJA:** empieza 10 % más abajo (80 %; 75 % con Red Zone) y la Sobrecarga multiplica 0,25 más (×1,75; ×2 con Overload Coil) |

**Accesorios — la familia del reactor:** se funden, y la pieza fundida da lo de sus partes en **un
solo hueco** más su propio regalo (y no se lleva junto a lo que absorbió):

```
Coolant Rig ─┬─ Heat Sink Array ─────┐
             └─ Refractory Plating ──┴─ Arc Condenser ─┐
Eternal Sight ─────────────────────────────────────────┴─ Covenant of the Reactor
```

| Accesorio | Receta | Qué da |
|---|---|---|
| **Coolant Rig** | 12 Energetic Fragment + 8 Damaged Circuit + Grillete, yunque | disparos un 10 % más fríos, +4 % de crítico |
| **Heat Sink Array** | Rig + Emblema de Ranger + 8 Ancient Battery | lo del Rig, lo guardado se enfría un 25 % más despacio, +6 % de crítico |
| **Refractory Plating** | Rig + Escudo de Obsidiana + 6 sagradas | lo del Rig, sobrecalentarte quema la mitad, +6 de defensa |
| **Arc Condenser** | Array + Plating + 10 de champiñita | las dos en un hueco, y la Descarga paga un 15 % más |
| **Eternal Sight** | Alma de la Caza + Emblema del Vengador + 12 de luminita | el remate del Ranger: para ti, disparos un 15 % más fríos y la Descarga un 10 % más fuerte |
| **Covenant of the Reactor** | Condenser + Eternal Sight + 8 de luminita | toda la familia y la Sight en un hueco, y la Descarga paga un 20 % más (un 45 % en total) |

**Tónico:** el **Coolant Draught** enfría más rápido, calienta un 15 % menos y parte a la mitad la
quemadura del sobrecalentamiento (ya no la anula: llenar al 100 % gratis no sería una decisión).

## 10. Armas por etapa — el arsenal

Cada arma está entre **0,92× y 1,00×** el arma de balas de vanilla de su etapa (contando lo que su
firma añade contra un solo enemigo), y cada una tiene su **firma**. La columna "calor" es lo que
calienta cada disparo (sobre 100):

| Arma | Daño / ticks | Calor | Etapa / receta | Firma |
|---|---|---|---|---|
| **Energy Sidearm** | 32 / 20 | 6,7 | al promover | suena y dice **READY** en cuanto puedes descargar |
| **Pulse SMG** | 26 / 6 | 2 | 8 mitrilo/oricalco + 14 Energy Crystal | **Ráfaga fría:** tras 1 s de fuego seguido, cada disparo calienta la mitad |
| **Plasma Carbine** | 30 / 7 | 2,3 | 8 mitrilo + 12 Energy Crystal | **Balas calientes:** desde el 40 %, prenden fuego 2 s |
| **Laser Rifle** | 43 / 10 | 3,3 | 8 mitrilo + 10 Energy Crystal + 6 almas de luz | **Línea firme:** su calor no cambia; su Descarga dura un tercio más (un tercio más de golpes) |
| **Beam Pistol** | 52 / 12 | 4 | 10 mitrilo + 4 Plasma Core + 8 almas de luz | **Punta de lanza:** cada enemigo que atraviesa te da +1 de calor y guarda su daño |
| **Railgun Mk II** | 130 / 30 | 13 | 14 adamantita/titanio + 8 Plasma Core + 3 Ancient Battery | **Peso muerto:** corre caliente; desde el 60 % empuja y atraviesa el doble |
| **Plasma Shotgun** | 21 / 26 ×5 | 8,7 | 12 adamantita + 8 Plasma Core + 8 almas de poder | **A quemarropa:** a 6 bloques o menos, los perdigones estallan también sobre el blanco (+25 %) |
| **Tesla Cannon** | 44 / 9 | 3 | 12 sagradas + 14 Energy Crystal + 8 almas de la noche | **Arco extra:** desde el 70 %, salta a un enemigo más |
| **Ion Rifle** | 55 / 12 | 4 | 12 sagradas + 6 Plasma Core + 8 almas de la vista | **Carga iónica:** cada acierto carga al enemigo: tus disparos de energía le pegan un 3 % más por carga (5 como mucho, 4 s) |
| **Photon Blaster** | 54 / 11 | 3,7 | 14 clorofita + 10 Plasma Core + 5 Ancient Battery (o el Platillo marciano, 1 de cada 4) | **Empuje fotónico:** su retroceso crece con el calor, el doble al máximo |
| **Hyper Beam** | 34 / 7 | 2,3 | 16 clorofita + 14 Plasma Core + 6 Ancient Battery | **Haz sostenido:** su Descarga sigue a tu cursor ya antes de Moon Lord |
| **Pulse Accelerator** | 25 / 6 | 2 | 12 clorofita + 16 Energy Crystal + 6 almas del miedo | **Acelera:** +2 % de cadencia por disparo seguido, hasta +20 %; una pausa o una Descarga lo reinician |
| **Quantum Rifle** | 49 / 12 | 4 | 16 clorofita + 10 Plasma Core + 4 Ancient Battery | **Salto cuántico:** 1 de cada 5 disparos sale doble |
| **Arc Cannon** | 69 / 14 | 4,7 | 14 clorofita + 8 Plasma Core + 8 almas del miedo | **Electrifica:** sus arcos quitan 8 de defensa 4 s |
| **Fusion Rifle** | 60 / 11 | 4,8 | 14 espectrales + 10 Plasma Core + 5 Ancient Battery | **Corre caliente:** calienta un 30 % más, pero pasada la línea roja pega un 25 % más |
| **Neutron Launcher** | 121 / 18 | 6 | 12 espectrales + 8 Ancient Battery + 10 Plasma Core | **Gravedad:** su bola atrae un poco a los enemigos cercanos (nunca a un jefe, ni a través de paredes) |
| **Nova Cannon** | 81 / 16 | 5,3 | 12 espectrales + 12 Plasma Core + 6 Ancient Battery | **Nova:** su explosión golpea también al blanco, por un tercio |
| **Celestial Beam** | 94 / 6 | 2 | 14 luminita + 18 de nebulosa + 8 Ancient Battery | **Lluvia de estrellas:** cada 8.º disparo hace caer una estrella sobre el blanco (el doble) |
| **Antimatter Cannon** | 254 / 13 | 4,3 | 12 luminita + 15 de vórtice + 8 Ancient Battery | **Aniquilación:** su explosión crece con el calor, el doble de ancha al máximo |
| **Eternia Reactor Cannon** | 117 / 12 ×2 | 4 | 18 luminita + 20 de polvo estelar + 15 Ancient Battery (o Moon Lord, raro) | **Reactor gemelo:** su Descarga lanza dos rayos, cada uno de la mitad: a un jefe lo mismo, a una multitud el doble de terreno |
| **Singularity Rifle** | 362 / 20 | 6,7 | 14 luminita + 18 de vórtice + 10 Ancient Battery | **Singularidad:** cada 5.º disparo abre un pozo que atrae 1 s y golpea |
| **Stellar Railgun** | 443 / 34 | 11,3 | 18 luminita + 20 solares + 12 Ancient Battery | **Estela estelar:** cada enemigo que golpea recibe otro golpe, de la mitad |

Todas se fabrican en un yunque de mitrilo/oricalco (las de luminita, en el Manipulador Antiguo).
**Los materiales:** el **Energy Crystal** y el **Plasma Core** caen de las **Meteor Heads** (1 de
cada 4 y 1 de cada 15) y de los marcianos; la **Ancient Battery**, de los enemigos de la **mazmorra**
(1 de cada 20), de los marcianos y de algunos cofres. El **Energetic Fragment** (Meteor Heads) y el
**Damaged Circuit** (mazmorra) son para el Coolant Rig.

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

| Etapa | Qué hacer |
|---|---|
| **Meteorito** | Mata **Meteor Heads**: Energetic Fragment, Energy Crystal y algún Plasma Core |
| **Mazmorra** (tras Skeletron) | Damaged Circuit y alguna Ancient Battery. Fabrica el **Coolant Rig** (fragmentos + circuitos + Grillete) |
| **Wall of Flesh** | Con nivel 20 y la afinidad Energy por delante |

> ✨ **Al matar el Muro con nivel 20 te conviertes en Energy Gunner** y recibes la **Energy Sidearm**.
> Aquí empiezan el calor y la Descarga.

## 14. Progresión por jefe — HARDMODE

> Ahora SÍ eres Energy Gunner. Los desbloqueos de tu mecánica: **la línea roja al matar Plantera**,
> **el rayo que se barre al matar Moon Lord**. **Regla de oro:** no te quedes con el calor; gástalo.

| Jefe | Arma | Armadura | Accesorios |
|---|---|---|---|
| **Queen Slime / Los Gemelos** | **Laser Rifle** / **Pulse SMG** / **Beam Pistol** | **Coilwright** | Coolant Rig |
| **The Destroyer** | **Railgun Mk II** / **Plasma Shotgun** | Coilwright | Coolant Rig |
| **Skeletron Prime** | **Tesla Cannon** / **Ion Rifle** | Coilwright | **Heat Sink Array** o **Refractory Plating** |
| **Prototype-02** (jefe del mod) | **Arc Cannon** / **Pulse Accelerator** | **Reactor Suit** | Heat Sink Array |
| **Plantera** 🔓 línea roja | Arc Cannon / **Hyper Beam** | Reactor Suit | Array o Plating |
| **Golem** | **Nova Cannon** / **Fusion Rifle** | Reactor Suit → **Fusion Exo** | **Arc Condenser** |
| **Duke Fishron / Empress of Light** | Fusion Rifle / **Neutron Launcher** | Fusion Exo | Arc Condenser |
| **Lunatic Cultist** | Nova Cannon | Fusion Exo | Arc Condenser |
| **Moon Lord** 🔓 el rayo que se barre | Fusion Rifle → **Celestial Beam** / **Stellar Railgun** | Fusion Exo | Arc Condenser → **Covenant of the Reactor** |

**Cómo invocar a Prototype-02:** el **Awakened Soul Core** — 6 Prototype Core (de Prototype-01) +
3 Almas de Poder + 3 de Vista + 3 de Miedo, en un yunque de Mithril/Oricalco.
