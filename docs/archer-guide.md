# Guía del Arquero (Archer)

Guía completa para jugar al Arquero de cero, como si vieras un vídeo de cómo se juega.
Todos los números salen del código a fecha de esta guía; si el balance se ajusta, revísalos.

> Estado al 03-10-2026: **TERMINADO (llega en la 0.8)**, rehecho entero y con la caza equilibrada
> en peleas simuladas; lo que haya que arreglar lo dirán quienes lo jueguen. El Arquero tiene por
> fin una **habilidad en la Q**: **MARCA TU PRESA** —tus flechas le pegan más y cada una que la
> alcanza llena tu **CONCENTRACIÓN**— y, con la barra llena, abre el **OJO DE HALCÓN**: cinco
> segundos en los que **cada flecha es un Disparo Perfecto** que se tuerce hacia tu presa. (Hasta
> la 0.7 no tenía habilidad: el Disparo Perfecto salía solo con la barra llena, y la barra solo se
> llenaba si dejabas de disparar.)

---

## 1. Qué eres

El Arquero es el Ranger **del arco y de la caza**: elige una presa, la persigue y la remata con el
Ojo de Halcón. Tu identidad es:
**marcar la presa con la Q → dispararle: cada flecha que la alcanza llena la Concentración → barra
llena → Q: el OJO DE HALCÓN → cinco segundos de Disparos Perfectos que buscan a tu presa → la tecla
descansa → otra vez.**

- **La presa** (§5): la Q marca al enemigo más cercano a tu cursor. Tus flechas le pegan un 10 % más
  y **cada flecha que la alcanza llena 5 de Concentración**. Cuando cae, la marca **salta** al
  enemigo más cercano.
- **La Concentración** (0 a 100, §4): se llena cazando —cada flecha en tu presa— y con paciencia
  —sin disparar, más rápido quieto—. Cuanto más alta, más pegan tus flechas. Un golpe te la quita.
- **El Ojo de Halcón** (§5): con la barra llena, la Q lo abre. **Todas** tus flechas son Disparos
  Perfectos: un 35 % más de daño, +20 % de crítico, atraviesan armadura, vuelan más rápido y **se
  tuercen hacia tu presa**. Gasta la barra, y la tecla descansa 10 s al cerrarse.
- **La distancia** (§4): desde 10 casillas tus flechas ganan daño, hasta +40 % a 50 casillas.
- Al promover ganas además **+15 % de daño de flechas** y **+8 % de crítico a distancia** fijos.
- Lo verás todo: sobre tu cabeza, **FOCUS** con cinco rombos (la Concentración; durante el Ojo, el
  tiempo que le queda) y encima **HAWK'S EYE READY**, el Ojo con sus segundos o **EYE RESTS**; al
  lado, **PREY** si tienes presa. **Tu presa lleva cuatro esquinas doradas** (naranjas durante el
  Ojo). En multijugador los demás ven tu presa —en blanco— y tus Disparos Perfectos dorados.

## 2. Cómo te conviertes en Arquero

**Antes de hardmode NO eres Arquero** — eres un Ranger base. Te conviertes al **matar el Muro de
Carne con nivel 20**, y la subclase la decide tu **afinidad más alta** entre las del Ranger (Energy, **Bow**,
Gun, Music).

- Para salir Arquero, tu **afinidad Bow** debe ser la mayor.
- La subes gastando puntos de pasiva en la **rama Bow** del árbol del Ranger.
- Antes del Muro, habla con el **Eternal → "Read my soul"**: te dice hacia qué subclase vas.
- El Ranger base **ya aprende la Concentración**: se llena con paciencia y su bono sube tus
  flechas, pero cada disparo gasta 10. La presa, el Ojo de Halcón y los Disparos Perfectos llegan
  al promover.
- Al promover recibes el **Longbow** (36 / 26 t) y **250 flechas de madera**.

> **Durante todo pre-hardmode: sube la rama Bow.** Es lo que te hace Arquero, y sus nodos ya dan
> velocidad, crítico y daño de flechas a cualquier Ranger.

## 3. ⚙️ Configuración obligatoria (no te la saltes)

tModLoader **no asigna las teclas automáticamente**. Ve a `Esc → Controles` y revisa:

- **"Class Skill"** — marca la presa y abre el Ojo de Halcón. Si está en blanco, asígnale una tecla
  (la Q, por ejemplo). Sin esto no hay presa ni Ojo, y el Arquero parece roto. *(Es el error #1 de
  todo el mundo.)*

La tecla **P** abre tu menú (Soul / Stats / Passives / Codex en pestañas).

## 4. La Concentración — la barra, la paciencia y la distancia

**Cómo se llena:**
- **Cazando:** cada flecha que alcanza a tu presa llena **5** (Tracker: 8). Es lo que llena la barra
  en una pelea, porque disparas sin parar.
- **Con paciencia:** si no estás disparando (ni con el arco tensado), a los 0,3 s se llena sola:
  **0,9 por tick quieto** (de vacía a llena en unos 2 s) y **0,35 en movimiento**. Eagle Eye la
  acelera un 50 %. **Un enemigo a menos de 12 casillas la corta** —el Arquero quiere distancia—;
  los bichos y los aldeanos no cuentan.
- **No se llena durante el Ojo de Halcón**: el Ojo la gastó.
- **Un golpe te quita 30** (Steady Hands la mitad; Steady Nerve un 65 % menos; los niveles, §6).
- Al morir se vacía, el Ojo se cierra y pierdes la presa.

**Lo que da:** con **31 o más**, +5 % de daño y de velocidad de flecha; con **61 o más**, +10 % y
**+5 % de crítico**. Full Draw lo duplica (+10 % / +20 % y +10 % de crítico).

**La distancia (el francotirador):** a 10 casillas o menos, nada; desde ahí sube hasta **+40 % a
50 casillas** (Marksman: +60 %). Volley añade +25 % a un enemigo que todavía tiene toda la vida.

## 5. La Q — la PRESA y el OJO DE HALCÓN

**Marcar la presa** (Q, con la barra sin llenar o con el Ojo descansando):
- Marca al enemigo **más cercano a tu cursor**, a 20 casillas de él como mucho y a 70 de ti; si no
  hay ninguno ahí, al más cercano a ti. Sale **MARKED** sobre él y cuatro esquinas doradas lo
  rodean. Volver a marcar espera medio segundo. Sin nadie a tiro: **NO PREY**.
- Tus flechas le pegan un **10 % más** (Hunter's Mark +10 %, el set Stalker +10 %, el Covenant
  +10 %), y cada una que lo alcanza llena la barra.
- Si **cae por tus flechas**, la marca **salta al enemigo más cercano** a 30 casillas (Tireless
  Pursuit: a 45, y el salto llena 15). Si se va de otra forma (desaparece, lo mata otro), la pierdes.
- Con el Ojo abierto también puedes marcar otra presa: el Ojo se vuelve hacia ella.

**El OJO DE HALCÓN** (Q con la barra llena y la tecla lista; sale **HAWK'S EYE READY**):
- Si apuntas a otro enemigo, primero lo marca. Luego: **HAWK'S EYE**, un destello y un anillo
  naranja, y tu cuerpo brilla.
- Dura **5 s** (más con los niveles, Long Watch y el equipo). **Gasta toda la barra.**
- **Cada flecha que sueltes dentro es un Disparo Perfecto:** **+35 % de daño** (Storm of Arrows
  +45 %; el equipo, Sky Sovereign y los niveles suman más), **+20 % de crítico**, **ignora 15 de
  defensa** (True Flight: 30), atraviesa **3 enemigos más** con Piercing Shot, vuela un 40 % más
  rápido y es un 20 % más grande, deja **una estela dorada que ven todos**, y **se tuerce hacia tu
  presa** a 40 casillas (Keen Talons: el doble de fuerte, a 50). Vale con cualquier arco, también
  los vanilla (el Tsunami y el Phantasm incluidos).
- Al cerrarse: **THE EYE CLOSES**, y la tecla **descansa 10 s** (Unblinking: 8; el equipo resta
  más, nunca menos de 1 s). Si la barra se llena mientras descansa, ves **EYE RESTS** con los
  segundos.
- **La keystone, LEGEND OF THE HUNT:** cada **8.º Disparo Perfecto es LEGENDARIO** (**LEGENDARY
  SHOT!**): un 80 % más que una flecha normal, +50 % de crítico, ignora 40 de defensa, lo atraviesa
  todo y estalla en oro; y **cada presa que cae dentro del Ojo lo mantiene abierto 1 s más** (3 s
  como mucho por Ojo: sale **+1 s**).

## 6. Los 3 niveles de tu mecánica (crecen con el mundo)

| Nivel | Se desbloquea | El Ojo | Disparos Perfectos | Concentración |
|---|---|---|---|---|
| **Despierta** | Muro de Carne | 5 s | +35 % | — |
| **Profunda** | Plantera | **6 s** | **+10 % más** | se llena un **20 %** más rápido; un golpe quita un **15 %** menos |
| **Perfecta** | Moon Lord | **7 s** | **+20 % más** | un **40 %** más rápido; un **30 %** menos |

> 🔔 **Cómo te enteras:** al morir Plantera (y luego Moon Lord), unos dos segundos después se
> repite la ceremonia del Despertar con el rótulo **YOUR MECHANIC DEEPENS** y la línea de lo que
> ganó el Ojo; el chat lo repite. Sale una sola vez por personaje y por nivel.

## 7. El árbol de pasivas (rama Bow)

Diecinueve nodos en cadena y la keystone. Cada uno da **un bono para cualquier Ranger** y **un giro
de la caza para el Arquero**:

| Nodo | Coste | Cualquier Ranger | El Arquero |
|---|---|---|---|
| **Bow Precision** | 1 | +5 % de velocidad a distancia | tus flechas vuelan un 10 % más rápido |
| **Eagle Eye** | 1 | +10 % de crítico | la paciencia llena la barra un 50 % más rápido |
| **Hunter Instinct** | 2 | +15 % de daño de flechas | un enemigo que matas con flechas llena 22 |
| **Piercing Shot** | 2 | +5 de penetración de armadura | un Disparo Perfecto atraviesa 3 enemigos más |
| **Storm of Arrows** | 3 | +10 % de velocidad a distancia | un Disparo Perfecto pega un 45 % más, no un 35 % |
| **Marksman** | 3 | +8 % de daño a distancia | la distancia da la mitad más: hasta +60 % a 50 casillas |
| **True Flight** | 3 | +8 % de crítico | un Disparo Perfecto ignora 30 de defensa, no 15 |
| **Volley** | 4 | +8 % de velocidad a distancia | +25 % a un enemigo con toda la vida |
| **Hunter's Mark** | 4 | +6 % de daño a distancia | tus flechas pegan a tu presa un 20 % más, no un 10 % |
| **Tracker** | 4 | +4 % de crítico | cada flecha que alcanza a tu presa llena 8, no 5 |
| **Steady Hands** | 5 | +4 de defensa | un golpe te quita la mitad de Concentración |
| **Keen Talons** | 5 | +5 de penetración | en el Ojo, tus flechas se tuercen el doble, desde 50 casillas |
| **Long Watch** | 5 | +5 % de daño a distancia | el Ojo de Halcón dura 1 s más |
| **Tireless Pursuit** | 6 | +20 de vida | la marca salta hasta 45 casillas, y el salto llena 15 |
| **Exposed Prey** | 6 | +5 de penetración | tus flechas ignoran 15 de defensa de tu presa |
| **Full Draw** | 6 | +5 % de daño a distancia | el bono de la barra se duplica: +10 % desde 31, +20 % y +10 % de crítico desde 61 |
| **Flurry** | 7 | +4 % de crítico | al cerrarse el Ojo, tus arcos disparan un 15 % más rápido hasta que la tecla vuelve |
| **Unblinking** | 7 | +20 de vida | la tecla descansa 8 s tras el Ojo, no 10 |
| **Sky Sovereign** | 7 | +5 % de daño a distancia | cada Disparo Perfecto suma otro +10 % (y el Legendario) |
| **LEGEND OF THE HUNT** (keystone) | 8 | — | cada 8.º Disparo Perfecto es Legendario, y cada presa que cae dentro del Ojo lo alarga 1 s (3 s como mucho) |

(La keystone era **HAWKEYE** hasta la 0.7: +30 % de crítico por −12 % de daño, sin nada de la caza.
Quien la tenía recupera sus 5 puntos; los nodos de relleno de la rama también se devuelven.)

## 8. Stats — qué subir

**Afinidad Bow primero** (define la subclase y da crítico a distancia). Después **Power** (+0,25 %
de daño de todo por punto: multiplica cada flecha, **y con ellas los Disparos Perfectos**),
**Precision** (+0,1 % de crítico por punto: el Ojo ya suma +20 %, y el crítico dobla el golpe) y
**Vitality** (+3 de vida y +0,05 % de reducción por punto: cada golpe te quita Concentración, y
tienes que seguir disparando). **Focus no sirve**: es maná.

## 9. Arcos por etapa — el arsenal del Arquero

Todos están entre **0,85× y 1×** el arco vanilla de su etapa, contando la flecha y lo que su firma
le suma a un enemigo (el Tsunami con sus cinco flechas, el Phantasm con sus cuatro). Lo demás —la
caza, el árbol, el equipo— va encima.

(Los números, las recetas y lo que hace cada una salen del juego, de la 0.12. **Izquierdo** y
**derecho** son los clics; **mantén**, dejar el clic apretado.)

| Cuándo | Arma | Daño | Qué hace | Cómo se consigue |
|---|---|---|---|---|
| Desde el principio | **Hunter's Branch** | 5 | **Izquierdo:** Más rápido corriendo, más recto si estás quieto. **Derecho:** Salta hacia atrás soltando 2 flechas | 12 Wood + 4 Gel |
| Desde el principio | **Wind Whisper** | 9 | **Izquierdo:** Las flechas ganan velocidad al volar. **Mantén el izquierdo:** Siguen tu cursor | Cofres de las islas flotantes |
| Desde el principio | **Training Bow** | 9 | **Mantén el izquierdo** y suelta justo cuando la cuerda hace clic: 135% | 10 Wood |
| Bioma maligno, jungla e Inframundo | **Jungle Stinger** | 7 | La flecha se queda como una colmena; las siguientes le sacan avispas | 8 Stinger + 6 Jungle Spores + 3 Vine |
| Bioma maligno, jungla e Inframundo | **Woodland Longbow** | 9 | **Izquierdo:** Pega más cuanto más lejos esté el enemigo. **Derecho:** Dispara al cielo: cae sobre el cursor, por encima de cualquier muro | Lo vende el Mercader cuando cae el Eye of Cthulhu |
| Bioma maligno, jungla e Inframundo | **Falcon Bow** | 10 | **Izquierdo:** Cada tercera flecha es un halcón que se queda contigo. **Derecho:** Silba: caen todos en picada | **Hunter's Branch** + 1 Gold/Platinum Bow + 5 Demonite/Crimtane Bar |
| Bioma maligno, jungla e Inframundo | **Corrupt Hunter** | 15 | Ichor; una flecha en el suelo salta bajo el enemigo más cercano | **Training Bow** + 1 Demon Bow + 8 Shadow Scale |
| Bioma maligno, jungla e Inframundo | **Crimson Hunter** | 15 | **Izquierdo:** Las flechas quedan en el enemigo con hilos de sangre. **Derecho:** Arráncalas y bebe | **Training Bow** + 1 Tendon Bow + 8 Tissue Sample |
| Bioma maligno, jungla e Inframundo | **Revenite Longbow** | 19 | **Izquierdo:** Una flecha pesada. **Mantén el izquierdo:** Una estaca que clava al enemigo en la pared | 13 Revenite Bar |
| Bioma maligno, jungla e Inframundo | **Molten Longbow** | 24 | Una flecha en el suelo levanta una cortina de fuego: dispara a través de ella | **Corrupt Hunter** + 1 Molten Fury |
| Inicio del hardmode | **Mythril Precision Bow** | 25 | Acierta en el anillo donde está clavada tu flecha: la quinta lo atraviesa | **Falcon Bow** + 1 Mythril/Orichalcum Repeater + 6 Soul of Light |
| Inicio del hardmode | **Frostpiercer** | 26 | 4 flechas encierran al enemigo en hielo; la siguiente lo rompe | Cae de Ice Mimic (33.3%) |
| Inicio del hardmode | **Longbow** | 36 | **Mantén el izquierdo** quieto: 3 respiraciones, hasta el 360% | Tu regalo al despertar |
| Tras los jefes mecánicos | **Nullsteel Repeater** | 46 | **Izquierdo:** Una ballesta rápida. **Derecho:** Un virote con cable: te lleva a ti o trae al enemigo | **Revenite Longbow** + 10 Nullsteel Bar |
| Tras los jefes mecánicos | **Chlorophyte Sniper Bow** | 58 | **Izquierdo:** Las flechas echan raíces; dale a uno enraizado y les das a todos. **Derecho:** Tira de las raíces | **Jungle Stinger** + 1 Chlorophyte Shotbow |
| Tras Plantera | **Eclipse Recurve** | 145 | **Izquierdo:** Soles; un sol y una luna juntos hacen un eclipse. **Derecho:** Suelta lunas, que atraviesan a 4 enemigos | Cae de Mothron (20%) |
| Tras Golem | **Temple Judgement** | 174 | **Izquierdo:** Las flechas en el suelo son pilares con rayos de sol entre ellos. **Derecho:** Pon un pilar en el aire | Cae de Golem (33.3%) |
| Tras Golem | **Dragonbone Bow** | 107 | **Izquierdo:** Un dragón fantasma con cada flecha. **Mantén el izquierdo:** Dos dragones, 280% cada uno, a través de los muros | Cae de Duke Fishron (25%) |
| Tras Golem | **Celestial Horizon** | 144 | **Izquierdo:** Tus flechas suben y caen como estrellas. **Derecho:** Abre el anillo de estrellas en el cursor | **Mythril Precision Bow** + 1 Daedalus Stormbow + 5 Solar Fragment + 5 Vortex Fragment + 5 Nebula Fragment + 5 Stardust Fragment |
| Tras el Moon Lord | **Eternal Horizon** | 147 | **Izquierdo:** Cada tercer Disparo Perfecto es una Flecha Constelación. **Mantén el izquierdo:** Un solo tiro corta el cielo, 1000% | **Celestial Horizon** + 1 Phantasm + 12 Luminite Bar + 8 Stardust Fragment |

## 10. Armadura y accesorios

**Armaduras:** una escalera: cada set tuyo **se hace con el anterior**. Las piezas sirven a
cualquier Ranger; el bono de las tres, desde el segundo set, solo funciona siendo Arquero. Los seis
de los metales del mod (Soulstone, Animite, Revenite, Wraithite, Aetherium y Nullsteel) sirven a
**cualquier clase**:

| Cuándo | Set | Defensa | Las piezas | Con las tres | De qué se hace |
|---|---|---|---|---|---|
| Desde el principio | **Soulstone** | 10 | +2% de crítico / +2% de daño / +5% de velocidad al moverte | +6% de daño para la clase de tu Alma | 33 Soulstone Bar |
| Desde el principio | **Animite** | 16 | +4% de crítico / +4% de daño / +8% de velocidad al moverte | +10% de daño para la clase de tu Alma y +2 de defensa | el set Soulstone + 27 Animite Bar |
| Bioma maligno, jungla e Inframundo | **Revenite** | 22 | +6% de crítico / +6% de daño / +10% de velocidad al moverte | +14% de daño y +5% de crítico para la clase de tu Alma, y +4 de defensa | el set Animite + 33 Revenite Bar |
| Tras Skeletron | **Hunter's** | 17 | +6% de crítico a distancia / +8% de daño a distancia / +6% de velocidad a distancia y +8% de velocidad al moverte | La Concentración sube un 30% más rápido | 105 Bone + 90 Cobweb |
| Inicio del hardmode | **Stalker's** | 27 | +6% de daño a distancia y +4% de crítico a distancia / +8% de daño a distancia y +4% de crítico a distancia / +4% de crítico a distancia y +8% de velocidad al moverte | Tus flechas pegan un 10% más a tu presa, y cada una que la acierta llena un 50% más de Concentración | el set Hunter's + 25 Adamantite/Titanium Bar + 20 Soul of Night |
| Inicio del hardmode | **Wraithite** | 36 | +6% de crítico / +7% de daño / +3% de crítico y +10% de velocidad al moverte | +16% de daño para la clase de tu Alma y +4 de defensa | 48 Wraithite Bar |
| Inicio del hardmode | **Aetherium** | 46 | +8% de crítico / +9% de daño / +4% de daño y +12% de velocidad al moverte | +22% de daño y +6% de crítico para la clase de tu Alma, y +6 de defensa | el set Wraithite + 33 Aetherium Bar |
| Tras los jefes mecánicos | **Hawkeye** | 39 | +12% de crítico a distancia / +14% de daño a distancia / +6% de crítico a distancia y +8% de velocidad al moverte | La Concentración sube un 40% más rápido, y tras el Ojo de Halcón la tecla descansa 2 s menos | el set Stalker's + 31 Chlorophyte Bar + 26 Soul of Sight |
| Tras los jefes mecánicos | **Nullsteel** | 58 | +10% de crítico / +12% de daño / +5% de daño y +14% de velocidad al moverte | +30% de daño y +10% de crítico para la clase de tu Alma, y +8 de defensa | el set Aetherium + 40 Nullsteel Bar |
| Tras Plantera | **Sunhawk** | 43 | +12% de daño a distancia y +6% de crítico a distancia / +14% de daño a distancia y un 20% de no gastar munición / +8% de crítico a distancia y +10% de velocidad al moverte | Tu Ojo de Halcón dura 1 s más y sus Disparos Perfectos pegan un 15% más; al cerrarse quedan 30 de Concentración | el set Hawkeye + 21 Shroomite Bar + 21 Nullsteel Bar + 20 Soul of Flight |

**Accesorios — la familia de la caza:** se funden, y la pieza fundida da lo de sus partes en **un
solo hueco** más su propio regalo (y no se lleva junto a lo que absorbió). La tabla acaba con los
que sirven a toda tu clase:

```
Hunter's Lens ─┬─ Falcon Eye ────┐
               └─ Steady Nerve ──┴─ Huntmaster's Scope ─┐
Eternal Sight ──────────────────────────────────────────┴─ Covenant of the Hunt
```

| Accesorio | Qué hace | De qué se hace |
|---|---|---|
| **Hunter's Lens** | La Concentración sube un 25% más rápido. +4% de crítico a distancia | 1 Aglet + 8 Leather + 10 Feather |
| **Falcon Eye** | +6% de daño y +4% de crítico a distancia; la Concentración sube un 25% más rápido. Archer: tu Ojo de Halcón dura 1 s más y sus Disparos Perfectos pegan un 15% más | **Hunter's Lens** + 1 Magic Quiver + 1 Ranger Emblem |
| **Steady Nerve** | +4% de daño, +4% de crítico a distancia y +5 de defensa; la Concentración sube un 25% más rápido. Archer: un golpe te quita un 65% menos de Concentración, y cada flecha que acierta a tu presa llena un 25% más | **Hunter's Lens** + 1 Cross Necklace + 8 Hallowed Bar |
| **Huntmaster's Scope** | +10% de daño, +4% de crítico a distancia y +5 de defensa; la Concentración sube un 25% más rápido. Archer: tu Ojo de Halcón dura 1 s más y sus Disparos Perfectos pegan un 15% más; un golpe te quita un 65% menos de Concentración, y cada flecha que acierta a tu presa llena un 25% más. Tras el Ojo, la tecla descansa 1 s menos | **Falcon Eye** + **Steady Nerve** + 10 Shroomite Bar |
| **Covenant of the Hunt** | +24% de daño, +12% de crítico a distancia y +5 de defensa; la Concentración sube un 62,5% más rápido. Archer: tu Ojo de Halcón dura 1 s más y sus Disparos Perfectos pegan un 30% más; un golpe te quita un 65% menos de Concentración; cada flecha que acierta a tu presa llena un 25% más y le pega un 10% más; tras el Ojo la tecla descansa 1 s menos | **Huntmaster's Scope** + **Eternal Sight** + 8 Luminite Bar |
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

## 11. 🔁 El bucle de combate

**El ritmo:** Q para marcar → dispárale: cada flecha que la alcanza llena 5 → **barra llena: Q** →
cinco segundos de Disparos Perfectos que la buscan → la tecla descansa → vuelve a llenar la barra
(la presa sigue marcada).

**Contra un jefe:** márcalo al empezar —las esquinas doradas te dicen que sigue siendo tu presa—,
ponte **lejos** (30 a 50 casillas: hasta +40 %) y dispárale sin parar: la barra se llena en
segundos. **Abre el Ojo cuando el jefe se pueda golpear de verdad** (no cuando se vuelve
invulnerable o desaparece): son cinco segundos, se usen o no. Entre Ojos, la barra alta ya te da
+10 %. **Desde Plantera** el Ojo dura 6 s y pega más; **desde Moon Lord**, 7 s.

**Contra hordas:** marca a uno; cuando cae, la marca salta sola al siguiente. Hunter Instinct te
devuelve 22 por cada muerte, Piercing Shot atraviesa filas en el Ojo, y el Molten Longbow y el
Temple Judgement estallan entre ellos con cada Disparo Perfecto.

**Cuándo NO abrir el Ojo:** sin nada a lo que disparar, o con el jefe invulnerable: el Ojo dura lo
que dura, y la barra no se llena mientras corre.

**La paciencia es tu red:** si tienes que dejar de disparar para esquivar, la barra se llena sola
(más rápido quieto) — salvo con un enemigo encima.

> 📋 **Al morir el jefe**, el medidor de daño crece con la tarjeta **YOUR FIGHT**: golpes
> recibidos, daño recibido y muertes.

## 12. Errores comunes

- ❌ **La Q no hace nada** → la tecla está sin asignar (§3), o no hay enemigo cerca de tu cursor
  (**NO PREY**), o el Ojo descansa (**HAWK'S EYE x s**).
- ❌ **La barra no sube** → mientras disparas solo la llenan las flechas que **alcanzan a tu
  presa**: márcala (Q) y apúntale. La paciencia solo cuenta sin disparar, y no con un enemigo a
  menos de 12 casillas. Durante el Ojo no sube.
- ❌ **Perdí la presa** → cayó sin nadie a 30 casillas para saltar, o desapareció; márcala otra vez.
- ❌ **Mis Disparos Perfectos no buscan** → solo se tuercen hacia tu presa, y a 40 casillas como
  mucho (50 con Keen Talons). Sin presa, van rectos.
- ❌ **Me bajó la Concentración de golpe** → un golpe quita 30. Steady Hands, Steady Nerve y los
  niveles lo suavizan.
- ❌ **Busco el Disparo Perfecto con la barra llena** → desde la 0.8 ya no sale solo: la barra
  llena espera a la Q, y abre el Ojo.

---

## 13. Progresión por jefe — PRE-HARDMODE

> ⚠️ **Antes del Muro NO eres Arquero todavía** — eres un Ranger base. No tienes presa ni Ojo, pero
> **ya aprendes la Concentración** (la paciencia la llena, su bono sube tus flechas y cada disparo
> gasta 10) y **los arcos del mod ya son tuyos**. Tu objetivo pre-HM: **subir afinidad Bow** para
> salir Arquero.

| Jefe | Armas | Armadura | Accesorios | Cómo |
|---|---|---|---|---|
| **King Slime** | Hunter's Branch (5), Training Bow (9) | Soulstone (10) | Hunter's Lens, Soul of the Hunt, Hermes Boots, Cloud in a Bottle | Súbete a una plataforma y dispárale hacia abajo |
| **Eye of Cthulhu** | Wind Whisper (9), Hunter's Branch (5) | Animite (16) | Hunter's Lens, Soul of the Hunt, Shark Tooth Necklace | Dispara mientras flota y corre de lado cuando embiste |
| **Eater / Brain** | Falcon Bow (10), Jungle Stinger (7) | Animite (16) | Hunter's Lens, Soul of the Hunt, Shark Tooth Necklace, Band of Regeneration | Devorador: dispara a lo largo de su cuerpo. Cerebro: primero los Creepers |
| **Queen Bee** | Crimson Hunter (15), Woodland Longbow (9) | Revenite (22) | Hunter's Lens, Soul of the Hunt, Shark Tooth Necklace | Esquiva sus embestidas arriba y abajo, y dispara mientras flota |
| **Skeletron** | Molten Longbow (24), Revenite Longbow (19) | Revenite (22) | Hunter's Lens, Soul of the Hunt, Obsidian Skull | Primero las manos, luego la cabeza. Acaba antes del amanecer |
| **Deerclops** | Molten Longbow (24), Revenite Longbow (19) | Hunter's (17) | Hunter's Lens, Soul of the Hunt, Obsidian Shield | No corras lejos: lejos de todos no se le puede hacer daño |
| **Prototype-01** | Molten Longbow (24), Revenite Longbow (19) | Hunter's (17) | Hunter's Lens, Soul of the Hunt, Obsidian Shield, Lightning Boots | Copia TU clase. Sus ataques van en orden y luego descansa con el núcleo al aire: dispárale ahí |
| **Wall of Flesh** | Molten Longbow (24) | Hunter's (17) | Hunter's Lens, Chainstring, Archery Potion, Shark Tooth Necklace | Un puente largo por el Inframundo; apunta a los ojos |

**Cómo llamar a Prototype-01:** con el **Corrupted Soul Core**. Lo vende el Eterno por 3 de oro en
cuanto llevas un Alma de clase, o se fabrica en un yunque (2 Ancient Battery + 6 Energy Crystal + 10
Damaged Circuit). Es **cuatro jefes en uno**: toma la forma de TU Alma, así que a ti te sale con un
arco, como un Ranger. Sus ataques van siempre **en el mismo orden** y al final descansa **con el
núcleo al aire**: ese es tu momento.

**Lo que suelta:** Prototype Core, Soul Alloy, el Soulforged Sabre, el accesorio de su forma (para
ti, **Chainstring**) y el **Prototype Learning Module**, que da **+5 % de experiencia para siempre**
(uno por personaje).

> ✨ **Al matar el Muro con nivel 20 te conviertes en Arquero** y recibes el **Longbow (36 / 26 t)** y 250
> flechas de madera. Aquí empiezan la presa, el Ojo de Halcón y la otra mitad de los nodos.

---

## 14. Progresión por jefe — HARDMODE

> Ahora SÍ eres Arquero: tienes la presa, la Concentración entera y el Ojo de Halcón. Los
> desbloqueos de tu mecánica: **Profunda al matar Plantera** (el Ojo dura 6 s y pega más),
> **Perfecta al matar Moon Lord** (7 s). **Regla de oro:** marca, caza, y abre el Ojo donde cuente.

| Jefe | Armas | Armadura | Accesorios | Cómo |
|---|---|---|---|---|
| **Queen Slime** | Longbow (36), Mythril Precision Bow (25) | Stalker's (27) | Falcon Eye, Wings, Ranger Emblem | Ten una plataforma por encima de ella; a media vida vuela |
| **The Twins** | Mythril Precision Bow (25), Longbow (36) | Stalker's (27) | Falcon Eye, Wings, Ranger Emblem | De uno en uno: primero Retinazer, que nunca deja de disparar |
| **The Destroyer** | Frostpiercer (26), Mythril Precision Bow (25) | Stalker's (27) | Falcon Eye, Wings, Cross Necklace | Lo que atraviesa le da a muchos segmentos. Sus sondas sueltan corazones |
| **Skeletron Prime** | Frostpiercer (26), Mythril Precision Bow (25) | Stalker's (27) | Falcon Eye, Steady Nerve, Wings, Ranger Emblem | Ve a la cabeza, los brazos pueden esperar. Solo de noche |
| **Prototype-02** | Chlorophyte Sniper Bow (58), Nullsteel Repeater (46) | Hawkeye (39) | Falcon Eye, Steady Nerve, Avenger Emblem | Se despierta con el Awakened Soul Core, cuando han caído los 3 jefes mecánicos |
| **Plantera** | Chlorophyte Sniper Bow (58), Nullsteel Repeater (46) | Hawkeye (39) | Falcon Eye, Steady Nerve, Avenger Emblem, Charm of Myths | Cava una arena ancha en la jungla subterránea antes de romper el bulbo |
| **Golem** | Eclipse Recurve (145), Chlorophyte Sniper Bow (58) | Sunhawk (43) | Huntmaster's Scope, Sniper Scope, Ankh Shield | Casi no se mueve: aléjate de sus puños |
| **Duke Fishron / Empress of Light** | Temple Judgement (174), Eclipse Recurve (145) | Sunhawk (43) | Huntmaster's Scope, Destroyer Emblem, Master Ninja Gear | Duque: en la playa, corre en círculos. Emperatriz: solo de noche |
| **Lunatic Cultist + Pillars** | Dragonbone Bow (107), Temple Judgement (174) | Sunhawk (43) | Huntmaster's Scope, Celestial Shell, Sniper Scope | Nunca les des a sus copias. Luego los 4 Pilares: mata a sus ejércitos para bajar los escudos |
| **Moon Lord** | Celestial Horizon (144), Dragonbone Bow (107) | Sunhawk (43) | Huntmaster's Scope, Celestial Shell, Ankh Shield | Dale a cada ojo mientras está abierto: las manos, la cabeza y luego el núcleo |
| **After the Moon Lord** | Eternal Horizon (147) | Sunhawk (43) | Eternal Sight, Covenant of the Hunt | La Luminite y los fragmentos de los Pilares hacen tus últimas piezas |

**Cómo llamar a Prototype-02:** con el **Awakened Soul Core**. En hardmode lo vende el Eterno por 12
de oro, o se fabrica con 6 Prototype Core + 3 Soul of Might + 3 Soul of Sight + 3 Soul of Fright.
Suelta el Refined Prototype Core y el Soulforged Greatsaber.

> ✨ **Contra jefes de varias partes (Gemelos, Destructor, Moon Lord):** marca la parte a la que
> disparas; cuando cae, la marca salta a la siguiente, y el Ojo tuerce tus flechas hacia ella.
