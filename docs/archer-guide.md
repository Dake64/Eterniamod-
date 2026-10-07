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

| Arco | Dónde | Daño / tiempo | Firma |
|---|---|---|---|
| **Hunter's Branch** | 12 de madera + 4 de gel, banco de trabajo | 5 / 23 t | sus flechas vuelan un poco más rápido |
| **Woodland Longbow** | El Mercader, tras el Ojo de Cthulhu | 9 / 24 t | hasta +20 % de daño con la distancia: desde 15 casillas, del todo a 40 |
| **Falcon Bow** | 8 barras del mal + 10 de madera, yunque | 10 / 24 t | cada tercera flecha pega un 30 % más, con +15 % de crítico |
| **Wind Whisper** | Cofres de las islas del cielo | 9 / 20 t | sus flechas atraviesan uno más y aceleran |
| **Jungle Stinger** | 8 aguijones + 6 esporas + 3 lianas, yunque | 8 / 22 t | envenena, y pega un 15 % más a lo envenenado |
| **Corrupt Hunter** | 12 de demonita + 8 escamas sombrías | 15 / 18 t | Ichor: les baja la defensa |
| **Crimson Hunter** | 12 de carmesí + 8 muestras de tejido | 15 / 18 t | los críticos te curan 3 de vida |
| **Molten Longbow** | 14 de piedra infernal, yunque | 24 / 20 t | quema; un Disparo Perfecto estalla y quema a los de alrededor con la mitad del golpe |
| **Longbow** | Al promover | 36 / 26 t | — |
| **Mythril Precision Bow** | 12 de mitrilo/oricalco + 6 almas de luz | 25 / 16 t | un Disparo Perfecto ignora 20 de defensa |
| **Frostpiercer** | Ice Mimic (1 de cada 3) | 32 / 16 t | enfría y da Frostburn; un Disparo Perfecto congela a los enemigos normales |
| **Chlorophyte Sniper Bow** | 14 de clorofita | 58 / 13 t | sus flechas corrigen el rumbo hacia los enemigos cercanos |
| **Eclipse Recurve** | Mothron (1 de cada 5) | 145 / 13 t | atraviesa cuatro más, y pega un 15 % más por cada enemigo que ya atravesó |
| **Temple Judgement** | Golem (1 de cada 3) | 174 / 15 t | un Disparo Perfecto lo atraviesa todo y suelta una onda: la mitad del golpe a los de alrededor |
| **Dragonbone Bow** | Duke Fishron (1 de cada 4) | 107 / 15 t | cada flecha suelta un dragón que golpea una vez a cada enemigo de su camino, con el 60 % |
| **Celestial Horizon** | 6 fragmentos de cada pilar, Manipulador Antiguo | 144 / 14 t | cada 8.º Disparo Perfecto llama una lluvia de cinco estrellas sobre el blanco, al 40 % cada una |
| **Eternal Horizon** | 16 de luminita + 10 solar + 10 polvo estelar | 147 / 14 t | cada 3.er Disparo Perfecto suelta una Constellation Arrow: golpea una vez a cada enemigo, ignora la mitad de su defensa y pega hasta el doble con la distancia |

(Hasta la 0.8 los arcos iban de 0,5× —el Temple Judgement— a 2,4× —el Falcon Bow— su etapa: los
primeros eran arcos rápidos con todo el daño, y la flecha, contada en cada disparo, los doblaba.)

## 10. Armadura y accesorios

**Armaduras:** una escalera, cada peldaño con una parte de la caza (el bono de set solo funciona
siendo Arquero; las piezas dan daño y crítico a cualquier Ranger):

| Set | Etapa | Bono de set |
|---|---|---|
| **Hunter's Garb** | Pre-hardmode (huesos y telarañas) | la Concentración se llena un 30 % más rápido (cualquier Ranger) |
| **Stalker** | Adamantita / titanio + almas de la noche | **LA PRESA:** tus flechas le pegan un 10 % más, y cada una que la alcanza llena un 50 % más |
| **Hawkeye Garb** | Clorofita + almas de la vista | **EL RITMO:** la Concentración se llena un 40 % más rápido, y la tecla descansa 2 s menos tras el Ojo |
| **Sunhawk** | Champiñita + Nullsteel + almas de vuelo (tras Golem) | **EL OJO:** dura 1 s más, sus Disparos Perfectos pegan un 15 % más, y al cerrarse te deja 30 de Concentración |

**Accesorios — la familia de la caza:** se funden, y la pieza fundida da lo de sus partes en **un
solo hueco** más su propio regalo (y no se lleva junto a lo que absorbió):

```
Hunter's Lens ─┬─ Falcon Eye ────┐
               └─ Steady Nerve ──┴─ Huntmaster's Scope ─┐
Eternal Sight ──────────────────────────────────────────┴─ Covenant of the Hunt
```

| Accesorio | Receta | Qué da |
|---|---|---|
| **Hunter's Lens** | Aglet + 8 de cuero + 10 plumas, yunque | Concentración un 25 % más rápida, +4 % de crítico (cualquier Ranger) |
| **Falcon Eye** | Lens + Carcaj mágico + Emblema de Ranger | lo de la Lens, +6 % de daño; el Ojo dura 1 s más y sus Disparos Perfectos pegan un 15 % más |
| **Steady Nerve** | Lens + Collar de la Cruz + 8 barras sagradas | lo de la Lens, +4 % de daño y +5 de defensa; un golpe quita un 65 % menos y tu presa llena un 25 % más |
| **Huntmaster's Scope** | Falcon Eye + Steady Nerve + 10 de champiñita | las dos en un hueco, y la tecla descansa 1 s menos tras el Ojo |
| **Eternal Sight** | Alma de la Caza + Emblema del Vengador + 12 de luminita | el remate del Ranger: alimenta las tres mecánicas del Ranger |
| **Covenant of the Hunt** | Scope + Eternal Sight + 8 de luminita | toda la familia y la Eternal Sight en un hueco, y tus flechas pegan a tu presa un 10 % más |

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

| Jefe | Arco | Armadura | Accesorios |
|---|---|---|---|
| **King Slime** | **Hunter's Branch** (madera + gel) | Vanilla / mineral del mod | Hermes Boots, Cloud in a Bottle |
| **Eye of Cthulhu** | Hunter's Branch → **Falcon Bow** (barras del mal) o **Wind Whisper** (islas del cielo) | Vanilla | **Hunter's Lens** (Aglet + cuero + plumas) |
| **Eater / Brain** | **Woodland Longbow** (el Mercader, tras el Ojo) / Falcon Bow | Vanilla / **Hunter's Garb** | Hunter's Lens |
| **Queen Bee** | **Jungle Stinger** (aguijones + esporas + lianas) | Hunter's Garb | Hunter's Lens |
| **Skeletron** | **Corrupt / Crimson Hunter** (sus barras + escamas o tejido) | Hunter's Garb | Hunter's Lens, Obsidian Skull |
| **Deerclops** | Corrupt / Crimson Hunter | Hunter's Garb | Hunter's Lens |
| **Prototype-01** (jefe del mod) | **Molten Longbow** (piedra infernal) | Hunter's Garb | Hunter's Lens, botas + globo |
| **Wall of Flesh** | Molten Longbow: el mejor arco para el Muro | Hunter's Garb | Hunter's Lens, pociones de Archery |

**Cómo invocar a Prototype-01:** el **Corrupted Soul Core** — se lo compras al Eternal por 3 de oro
en cuanto llevas un Soul de clase, o lo crafteas en un yunque con 2 Ancient Battery + 6 Energy
Crystal + 10 Damaged Circuit. Es el cierre de pre-hardmode.

> ✨ **Al matar el Muro con nivel 20 te conviertes en Arquero** y recibes el **Longbow (36 / 26 t)** y 250
> flechas de madera. Aquí empiezan la presa, el Ojo de Halcón y la otra mitad de los nodos.

---

## 14. Progresión por jefe — HARDMODE

> Ahora SÍ eres Arquero: tienes la presa, la Concentración entera y el Ojo de Halcón. Los
> desbloqueos de tu mecánica: **Profunda al matar Plantera** (el Ojo dura 6 s y pega más),
> **Perfecta al matar Moon Lord** (7 s). **Regla de oro:** marca, caza, y abre el Ojo donde cuente.

| Jefe | Arco | Armadura | Accesorios clave |
|---|---|---|---|
| **Queen Slime** | Longbow → **Mythril Precision Bow** (mitrilo + almas de luz) | **Stalker** (adamantita / titanio + almas de la noche): tu presa llena más | Hunter's Lens → **Falcon Eye** (Lens + Carcaj mágico + Emblema de Ranger) |
| **Los Gemelos** | Mythril Precision Bow; márcalos uno a uno | Stalker | Falcon Eye |
| **The Destroyer** | **Frostpiercer** (Ice Mimic) o Mythril; Piercing Shot atraviesa sus segmentos | Stalker | Falcon Eye, **Steady Nerve** (Lens + Collar de la Cruz + barras sagradas) |
| **Skeletron Prime** | Frostpiercer / Mythril Precision Bow; márcalo a él, no a los brazos | Stalker | Falcon Eye + Steady Nerve |
| **Prototype-02** (jefe del mod) | **Chlorophyte Sniper Bow** (clorofita) | **Hawkeye Garb** (clorofita + almas de la vista): el Ojo vuelve antes | Falcon Eye + Steady Nerve |
| **Plantera** 🔓 Profunda | Chlorophyte Sniper Bow: corrige el rumbo hacia ella | Hawkeye Garb | Con champiñita, **Huntmaster's Scope** (Falcon Eye + Steady Nerve): las dos en un hueco |
| **Golem** | **Eclipse Recurve** (Mothron) → tras él, **Temple Judgement** (1 de cada 3) | Hawkeye Garb → **Sunhawk** (champiñita + Nullsteel + almas de vuelo): el Ojo más largo y más fuerte | Huntmaster's Scope |
| **Duke Fishron** | Temple Judgement → tras él, **Dragonbone Bow** (1 de cada 4) o el Tsunami | Sunhawk | Scope |
| **Empress of Light** | Dragonbone Bow / Tsunami | Sunhawk | Scope, Emblema del Vengador |
| **Lunatic Cultist** | Dragonbone Bow | Sunhawk | Scope |
| **Pilares** | **Celestial Horizon** (seis fragmentos de cada pilar) | Sunhawk | Scope |
| **Moon Lord** 🔓 Perfecta | Celestial Horizon → tras él, **Eternal Horizon** o el Phantasm | Sunhawk | **Eternal Sight** → con el Scope y 8 barras lunares, **Covenant of the Hunt**: toda la familia en un hueco |

**Cómo invocar a Prototype-02:** el **Awakened Soul Core** — 6 Prototype Core (de Prototype-01) +
3 Almas de Poder + 3 de Vista + 3 de Miedo, en un yunque de Mithril/Oricalco. Después de los tres
mecánicos.

> ✨ **Contra jefes de varias partes (Gemelos, Destructor, Moon Lord):** marca la parte a la que
> disparas; cuando cae, la marca salta a la siguiente, y el Ojo tuerce tus flechas hacia ella.
