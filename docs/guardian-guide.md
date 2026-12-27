# Guía del Guardián (Guardian / Escudero)

Guía completa para jugar al Guardián de cero, como si vieras un vídeo de cómo se juega.
Todos los números salen del código a fecha de esta guía; si el balance se ajusta, revísalos.

> Estado al 19-09-2026: **subclase terminada** (la tercera, tras el Espadachín y el Peleador). El
> pase completo está hecho (Guardia y Bastión, el aura dibujada, firmas y formas de los trece
> escudos, Rampart, la familia de accesorios, los 19 nodos de Defensa, la keystone rehecha) y el
> dueño la jugó y la balanceó en vivo durante el 18-09 (el daño de los escudos, la defensa del
> árbol, el alcance del aura). Los números de esta guía son los que salen en la 0.4.

---

## 1. Qué eres

El Guardián es el **muro que devuelve los golpes**. Tu identidad no es pegar — es:
**levantar el escudo → dejar que el aura pulse daño a todo lo que te rodea → aguantar los golpes
para llenar la Guardia → clavar el Bastión → devolverlo todo de golpe en una Represalia.**

- Tu arma es el **escudo**: mantén pulsado el clic y se levanta; tras medio segundo proyecta el
  **Aura Defensiva**, un anillo (8–13 bloques según el escudo) que pulsa daño a todo lo que esté
  dentro mientras lo mantengas en alto. Con el escudo en alto recibes un **10 % menos** de daño.
- **Tu daño es tu defensa.** El aura de cualquier Guerrero con escudo suma **+1 de daño base por
  cada 6 puntos de defensa** (con 25 de defensa un Wooden Shield de 9 pasa a 13; con 93, un
  Eternal Aegis de 86 a 101), y el Guardián promovido un 25 % más encima. Los escudos tienen su
  propia clase de daño ("shield damage"): todo lo que sube el aura (armadura, árbol, accesorios,
  sets) es un stat del arma, **el número del inventario cambia en cuanto te pones una pieza**, y
  el aura pega exactamente ese número.
- **El reflejo** (desde la promoción): cada golpe que recibes se devuelve a todo lo que esté a
  **11 bloques** (la mitad del golpe + tu defensa). Automático; crece con el mundo (§6).
- **Cada escudo tiene SU firma y SU forma** (§9): astillas, temple, escarcha, podredumbre,
  erupción, santuario, disciplina, resonancia, radiancia, eclipse, plaga, marea lunar, égida.
- Lo verás todo: el aura se **dibuja** (un anillo que destella con cada pulso que acierta), suena
  al armarse y al acertar, y sobre tu cabeza hay un **readout**: la Guardia es **un escudo que se
  llena desde la punta** (clavado, el mismo escudo en oro que se vacía con el Bastión), con el
  estado del Bastión y lo que hace el reflejo a tu nivel. En multijugador los demás ven tu
  Bastión igual.

## 2. Cómo te conviertes en Guardián

**Antes de hardmode NO eres Guardián** — eres un Guerrero base. Te conviertes al **matar el Muro
de Carne con nivel 20**, y la subclase la decide tu **afinidad más alta**.

- Para salir Guardián, tu **afinidad de Defensa** debe ser la mayor.
- La subes gastando puntos de pasiva en la **rama de Defensa**.
- Antes del Muro, habla con el **Eternal → "Read my soul"**: te dice hacia qué subclase vas.

> **Durante todo pre-hardmode: sube la rama de Defensa.** Es lo que garantiza salir Guardián — y,
> a diferencia de otras ramas, **ya trabaja antes de la promoción**: cada nodo ensancha tu aura y
> varios la hacen pegar más o pulsar más rápido (§7). Un Guerrero con escudo juega a Guardián
> desde el primer día; lo que la promoción añade es el cuarto extra de daño, el reflejo, la
> Guardia y el Bastión.

## 3. ⚙️ Configuración obligatoria (no te la saltes)

tModLoader **no asigna la tecla de skill automáticamente**. Ve a
`Esc → Controles → "Class Skill"`. Si está en blanco, asígnale una tecla. Sin esto, tu
habilidad no hace nada y parece rota. *(Es el error #1 de todo el mundo.)*

La tecla **P** abre tu menú (Soul / Stats / Passives / Codex en pestañas). (Era la M hasta el
19-09-2026: la M es el mapa completo del juego, y una sola pulsación abría los dos.)

## 4. La barra — cómo se carga la Guardia

Barra de **0 a 100**. Regla de oro:

> **Solo sube con el escudo EN ALTO.** Escudo abajo, no hay Guardia.

| Fuente | Cuánto |
|---|---|
| Un pulso del aura que **acierta** | **+4** (+1 por cada enemigo extra bajo el aura, tope 8) |
| Un golpe que **recibes** con el escudo en alto | **+12** |
| Escudo abajo | 2 s de gracia; después baja 1 punto cada 4 ticks (se vacía en ~7 s) |

Multiplicadores: Shield Wall ×1,25 (árbol), Training Shield ×1,25 (mientras lo sostienes),
Wardstone ×1,15, Rampart ×1,2. **Steadfast** hace que no baje nunca con el escudo abajo.

Tanquear es el camino rápido: **ocho golpes recibidos llenan el escudo**; abrazando a un solo
enemigo tarda unos 7 s. Al llenarse suena una campanada y el readout marca **BASTION READY**. Es
un recurso que **construyes aguantando**, no algo que esté siempre lleno.

## 5. La Q — Bastión y Represalia

**BASTIÓN** (Q con la Guardia llena y el escudo en alto): clavas el escudo en el suelo **4 s**.

- No te mueves y **nada te mueve** (sin retroceso).
- El aura **dobla su radio y su ritmo** (pulsa el doble de rápido).
- Recibes un **20 % menos** de daño.
- **Cada golpe que recibes se cuenta** por su daño *antes* de tu defensa (`ABSORBED` en el readout).
- La Guardia vuelve a cero al clavar. Held Ground (+1 s) y Rampart (×1,25) lo alargan.

El Bastión termina **por tiempo, por bajar el escudo o por pulsar Q otra vez** (soltar antes de
tiempo es una decisión: aguantaste el golpe grande, suelta). Y siempre termina con la

**REPRESALIA:** una explosión sobre todo lo que esté a **17 bloques** (1,5× el radio del reflejo):

> **daño = (absorbido × 2 + defensa × 3) × todos los multiplicadores del aura**

El suelo (defensa × 3) hace que un Bastión que nadie golpeó pegue igual, como un muro que cae; lo
absorbido doblado es la recompensa por aguantar. Con la keystone es **triplicado**, y el Eternal
Aegis suma **una vez más**. El readout te enseña en vivo **ABSORBED n → RETURNS m** con la misma
fórmula que dispara. Después, **3 s** de descanso de la tecla.

Siempre te avisa qué pasa:
- `GUARD 64/100` → te falta cargar
- `RAISE A SHIELD` → no tienes el escudo en alto (levántalo antes de pulsar)
- `ON COOLDOWN` → los 3 s tras la Represalia
- `BASTION` → clavado; `RETALIATION - 900!` → ¡devuelto!

## 6. Los 3 niveles de tu mecánica (crecen con el mundo)

| Nivel | Se desbloquea | Reflejo | Represalia |
|---|---|---|---|
| **Despierta** | Muro de Carne | Devuelve **la mitad** del golpe + tu defensa, a 11 bloques | Daño y empuje |
| **Profunda** | Plantera | Devuelve el golpe **entero** y **aturde** 1 s lo que toca (jefes un tercio) | **Aturde** lo que golpea (1,5 s; jefes 0,5 s) |
| **Perfecta** | Moon Lord | ×1,5, aturde 2 s y llega a **18 bloques** | **Te cura** el 10 % de lo que devuelve (tope un cuarto de tu vida) |

> 🔔 **Cómo te enteras:** al morir Plantera (y luego Moon Lord), unos dos segundos después se
> repite la ceremonia del Despertar con el rótulo **YOUR MECHANIC DEEPENS** y una línea con lo que
> cambió (`The RETALIATION STUNS what it hits` / `The RETALIATION HEALS you`); el chat lo repite.
> Sale una sola vez por personaje y por nivel; si tu mundo ya iba por Plantera, lo verás al
> entrar la próxima vez.

## 7. El árbol de pasivas (rama de Defensa)

Diecinueve nodos escritos a mano y la keystone; ningún nodo repite lo que dan la armadura o los
accesorios: cada uno cambia **cómo** funciona el muro, y **todos ensanchan el aura** (+230 % de
radio con la rama entera: el árbol es la mayor fuente de alcance del Guardián).

| Nodo | Coste | Qué hace |
|---|---|---|
| Shield Training | 1 | +2 def · aura +20 % radio |
| Iron Wall | 1 | +4 def · aura +10 % daño y +30 % radio |
| Fortress Body | 2 | +6 % reducción · aura +15 % daño y +10 % radio |
| Bulwark | 2 | +5 def · aura +10 % radio |
| Unbreakable | 3 | +5 % reducción · el aura pulsa un 15 % más rápido y llega un 10 % más lejos |
| Aegis | 3 | +5 def · aura +20 % daño y +15 % radio |
| Stonewall | 3 | +4 % reducción · el aura pulsa un 15 % más rápido y llega un 10 % más lejos |
| Last Bastion | 4 | +20 vida · el aura te cura con cada pulso (2 de vida, la mitad de las veces) y llega un 10 % más lejos |
| **Shield Wall** | 4 | La Guardia sube un 25 % más rápido · aura +10 % radio |
| **Held Ground** | 4 | El Bastión dura 1 s más · aura +10 % radio |
| **Riposte** | 5 | El reflejo llega 1,5× más lejos; el aura un 10 % más |
| **Steadfast** | 5 | La Guardia **no baja** con el escudo abajo · aura +10 % radio |
| **Counterweight** | 5 | La Represalia llega un 25 % más lejos y empuja el doble · aura +10 % radio |
| **Iron Resolve** | 6 | Clavado, recibes otro 10 % menos · aura +10 % radio |
| **Unyielding** | 6 | La Represalia pega un 20 % más · aura +10 % radio |
| **Aftershock** | 6 | Una segunda explosión, a la mitad, un segundo después de la Represalia · aura +10 % radio |
| **Phalanx** | 6 | Con el escudo en alto recibes otro 10 % menos; el aura llega un 10 % más lejos |
| **Tremor** | 7 | Clavar el escudo ya es un golpe: todo a 11 bloques recibe 3× tu defensa y sale despedido · aura +10 % radio |
| **Anvil** | 7 | Cada golpe contado clavado pesa 1,5× · aura +15 % radio |
| **Immovable Object** (keystone) | 8 | Con el escudo en alto, +15 % de reducción y sin retroceso (cualquier Guerrero con escudo); la Represalia devuelve lo absorbido **triplicado** |

Los ocho primeros cuestan 19 puntos y son la base del aura (daño, ritmo, radio, la cura de Last
Bastion); los once nuevos cuestan 61 y la keystone 8: **88 en total**. Un Guardián puro llega a
la keystone farmeando post-Moon Lord — a propósito: el árbol tiene que sobrar para que elegir
importe.

**Orden sugerido:** los ocho primeros, **Shield Wall** y **Steadfast** en cuanto tengas la Q (más
Bastiones), **Anvil** y **Unyielding** cuando el jefe pegue fuerte, **Tremor** para las hordas, y
la keystone al final. A diferencia de la del Espadachín, **esta keystone no tiene precio**: es
reducción y retroceso cero con el escudo en alto y ×3 en la Represalia. Cógela.

## 8. Stats — qué subir

**Afinidad de Defensa, sin dudar.** Es doblemente valiosa: define que seas Guardián **Y** da +1
de defensa por cada 12 puntos (hasta 100) — y cada punto de defensa es daño del aura, suelo de la
Represalia y daño del reflejo. Después **Vitality** (+3 de vida y +0,05 % de reducción por punto:
más golpes aguantados = más Guardia y más absorbido) y **Power** (+0,25 % de daño por punto: el
aura hereda los bonus de "todo el daño"). **Precision no sirve**: el aura no hace críticos.

## 9. Escudos por etapa (cada uno con su firma)

Cualquier escudo sirve a cualquier clase (no viola las reglas del Alma); el Training Shield es el
único que solo puede usar un Guardián. Como el aura pega **el número que ves en el arma** y pulsa
a un ritmo fijo, **elige por daño y por firma**.

(Los números, las recetas y lo que hace cada una salen del juego, de la 0.12. **Izquierdo** y
**derecho** son los clics; **mantén**, dejar el clic apretado.)

| Cuándo | Arma | Daño | Qué hace | Cómo se consigue |
|---|---|---|---|---|
| Desde el principio | **Wooden Shield** | 9 | **Izquierdo:** Cada tercer pulso lanza astillas. **Derecho:** Empuja a quien tengas delante | 25 Wood |
| Desde el principio | **Iron Shield** | 12 | **Izquierdo:** Cada pulso que acierta suma 1 de defensa, 8 como máximo. **Derecho:** Lánzalo: rebota entre 3 enemigos | **Wooden Shield** + 10 Iron/Lead Bar |
| Desde el principio | **Glacial Shield** | 17 | **Izquierdo:** Frena, escarcha y congela. **Derecho:** Móntalo como un trineo y embiste | 1 Ice Blade/Ice Boomerang + 50 Ice Block, o cofres bajo tierra |
| Desde el principio | **Holy Shield** | 24 | **Izquierdo:** Te cura a ti y a tu equipo dentro del aura. **Derecho:** Plántalo: una cúpula de luz durante 8 s | **Iron Shield** + 1 Spear/Trident + 6 Gold/Platinum Bar + 10 Fallen Star |
| Bioma maligno, jungla e Inframundo | **Corrupt Shield** | 15 | **Izquierdo:** Cada pulso quita 4 de armadura, hasta cinco veces. **Cuando te golpean:** Sus fauces atrapan a quien te golpeó | Cae de Eater / Brain (50%) |
| Bioma maligno, jungla e Inframundo | **Ember Shield** | 20 | **Izquierdo:** Prende a los enemigos; cada cuarto pulso lanza brasas. **Derecho:** Golpéalo contra el suelo: un anillo de fuego | **Iron Shield** + 10 Hellstone Bar |
| Inicio del hardmode | **Training Shield** | 30 | **Izquierdo:** La Guardia sube un 25% más rápido. **Derecho, una parada** justo antes del golpe: vuelve multiplicado por 4 | Tu regalo al despertar (el Eterno también vende uno) |
| Inicio del hardmode | **Mythril Bulwark** | 33 | **Izquierdo:** Escarcha; los pulsos seguidos pegan cada vez más. **Derecho:** Suelta en una ola los golpes que aguantó | **Ember Shield** + 1 Mythril/Orichalcum Halberd |
| Tras los jefes mecánicos | **Hallowed Bulwark** | 41 | **Izquierdo:** Infierno maldito, y una estrella al enemigo más lejano. **En alto:** Los disparos pequeños vuelven como luz | **Holy Shield** + 1 Gungnir + 8 Soul of Light, o cae de cualquier jefe mecánico (25%) |
| Tras Plantera | **Nightfall Barrier** | 48 | **Izquierdo:** Ichor; de noche llega más lejos y pega más. **Derecho:** Pasas por lo oscuro hasta la espalda del enemigo | **Hallowed Bulwark** + 1 Broken Hero Sword + 6 Hallowed Bar, o cae de Mothron (25%) |
| Tras Plantera | **Plaguebringer Wall** | 57 | **Izquierdo:** Ponzoña, y una Plaga con la que reciben más daño. **Derecho:** Hace crecer un muro vivo durante 6 s | **Mythril Bulwark** + 1 Chlorophyte Partisan + 6 Beetle Husk, o cae de Plantera (33.3%) |
| Tras el Moon Lord | **Luminite Barrier** | 70 | **Izquierdo:** Ichor; el aura respira como la marea. **Al bajarlo** en la cresta: lanza una luna llena | **Nightfall Barrier** + 1 Daybreak + 10 Luminite Bar |
| Tras el Moon Lord | **Eternal Aegis** | 86 | **Izquierdo:** El aura más grande: la Represalia devuelve más, al doble de distancia. **Derecho:** Cuatro pétalos que ningún disparo pasa | **Plaguebringer Wall** + **Luminite Barrier** + 4 Solar Fragment + 4 Vortex Fragment + 4 Nebula Fragment + 4 Stardust Fragment |

Cada escudo **pulsa** a su ritmo (de tres a cuatro veces por segundo), y el árbol, el Resonating
Ward y el Bastión lo aceleran. El daño de la tabla es el **base**: tu defensa, el árbol, los
accesorios y los sets lo suben (§1) y lo ves en el arma. Desde la 0.12 cada escudo tiene además **un
segundo movimiento** en el clic derecho.

> **Contra qué jefe rinde cada escudo lo dice el Códice:** en la pestaña **BY RARITY** de cada
> jefe, la columna **TIME** es cuánto tardaría el escudo que llevas en la mano en matarlo en esa
> rareza (pulsos reales contra su defensa). Cambia de escudo con el Códice abierto y compara.

## 10. Armadura y accesorios

**Armaduras:** una escalera: cada set tuyo **se hace con el anterior**. Las piezas sirven a
cualquier Guerrero; el bono de las tres, desde el segundo set, solo funciona siendo Guardián. Los
seis de los metales del mod (Soulstone, Animite, Revenite, Wraithite, Aetherium y Nullsteel) sirven
a **cualquier clase**:

| Cuándo | Set | Defensa | Las piezas | Con las tres | De qué se hace |
|---|---|---|---|---|---|
| Desde el principio | **Soulstone** | 10 | +2% de crítico / +2% de daño / +5% de velocidad al moverte | +6% de daño para la clase de tu Alma | 33 Soulstone Bar |
| Desde el principio | **Animite** | 16 | +4% de crítico / +4% de daño / +8% de velocidad al moverte | +10% de daño para la clase de tu Alma y +2 de defensa | el set Soulstone + 27 Animite Bar |
| Bioma maligno, jungla e Inframundo | **Steelbound** | 23 | +5% de crítico cuerpo a cuerpo / +7% de daño cuerpo a cuerpo / +6% de velocidad cuerpo a cuerpo y al moverte | +3 de Combo máximo, y la ventana del Combo dura 1 s más | 50 Hellstone Bar + 20 Leather |
| Bioma maligno, jungla e Inframundo | **Revenite** | 22 | +6% de crítico / +6% de daño / +10% de velocidad al moverte | +14% de daño y +5% de crítico para la clase de tu Alma, y +4 de defensa | el set Animite + 33 Revenite Bar |
| Inicio del hardmode | **Wardplate** | 50 | +4 de defensa / +6 de defensa y +5% de reducción de daño / +4 de defensa | Tu aura pega un 25% más y llega más lejos | el set Steelbound + 31 Adamantite/Titanium Bar + 20 Soul of Night |
| Inicio del hardmode | **Wraithite** | 36 | +6% de crítico / +7% de daño / +3% de crítico y +10% de velocidad al moverte | +16% de daño para la clase de tu Alma y +4 de defensa | 48 Wraithite Bar |
| Inicio del hardmode | **Aetherium** | 46 | +8% de crítico / +9% de daño / +4% de daño y +12% de velocidad al moverte | +22% de daño y +6% de crítico para la clase de tu Alma, y +6 de defensa | el set Wraithite + 33 Aetherium Bar |
| Tras los jefes mecánicos | **Aegis Bulwark** | 60 | +4 de defensa / +6 de defensa y +4% de reducción de daño / +4 de defensa y la vida vuelve más rápido | +35% de daño y +20% de radio del aura. El aura crece con la Defensa | el set Wardplate + 31 Hallowed Bar + 26 Soul of Might |
| Tras los jefes mecánicos | **Nullsteel** | 58 | +10% de crítico / +12% de daño / +5% de daño y +14% de velocidad al moverte | +30% de daño y +10% de crítico para la clase de tu Alma, y +8 de defensa | el set Aetherium + 40 Nullsteel Bar |
| Tras Golem | **Rampart** | 79 | +4 de defensa y +10% de daño del aura / +6 de defensa y +6% de reducción de daño / +4 de defensa, la vida vuelve más rápido y +6% de velocidad al moverte | Tu Bastión dura un 25% más y la Represalia llega un 25% más lejos; la Guardia sube un 20% más rápido | el set Aegis Bulwark + 14 Beetle Husk + 21 Nullsteel Bar + 20 Soul of Might |

Lo que cuenta es la **defensa total**: cada punto es daño del aura. El bono del Steelbound es para
el Combo, pero tu primer set de hardmode se hace con él.

**Accesorios — la familia del escudo:** se funden, y la pieza fundida da lo de sus partes en **un
solo hueco** más su propio regalo (y no se lleva junto a lo que absorbió). La tabla acaba con los
que sirven a toda tu clase:

```
Bulwark Charm ─┬─ Aegis Core ───────┐
               └─ Resonating Ward ──┴─ Wardstone ─┐
Eternal Bulwark ───────────────────────────────────┴─ Adamant Covenant
```

| Accesorio | Qué hace | De qué se hace |
|---|---|---|
| **Bulwark Charm** | Tu aura llega un 12% más lejos. +4 de defensa | 1 Shackle + 14 Iron/Lead Bar |
| **Aegis Core** | +30% de daño del aura. El aura ya crece con la Defensa, así que la que da esta pieza cuenta dos veces | **Bulwark Charm** + 1 Warrior Emblem + 12 Hallowed Bar |
| **Resonating Ward** | El aura late un 30% más rápido y llega un 25% más lejos | **Bulwark Charm** + 1 Obsidian Shield + 10 Soul of Might |
| **Wardstone** | Tu aura pega un 30% más, late un 30% más rápido y llega un 25% más lejos; +13 de defensa. La Guardia sube un 15% más rápido | **Aegis Core** + **Resonating Ward** + 10 Chlorophyte Bar |
| **Adamant Covenant** | Tu aura pega un 50% más, late un 30% más rápido y llega un 40% más lejos; la Guardia sube un 15% más rápido; +12% de daño cuerpo a cuerpo, +25 de defensa. La Represalia pega un 25% más; +5 de Combo máximo y 1,5 s más; el Crimson Trail sube un 30% más rápido | **Wardstone** + **Eternal Bulwark** + 8 Luminite Bar |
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

**Qué accesorios vanilla cuentan y cuáles no.** El aura hereda los bonus de **todo el daño**:
Avenger Emblem, Destroyer Emblem, Celestial Stone / Shell, la poción de Wrath y el stat Power
**sí** la suben. Los de **melee** — Warrior Emblem, Fire Gauntlet, Feral Claws, la velocidad de
ataque — **no** (no es melee ni es un arma que se balancee), y el crit — Rage, Precision —
tampoco (el aura no hace críticos). Lo que siempre vale: **defensa** (Ironskin, Obsidian /
Ankh Shield) y **reducción** (Endurance, Frozen Turtle Shell, Worm Scarf).

## 11. 🔁 El bucle de combate

**Contra grupos:** escudo en alto y métete en medio → el aura pulsa a todos → cada pulso que
acierta da +4 (+1 por enemigo extra) → la barra se llena sola → **Q** clavado en el centro: aura
doble, pulsa el doble, y al terminar la Represalia (con **Tremor** al clavar y **Aftershock**
después) limpia la pantalla.

**Contra un jefe:** pégate a él con el escudo en alto (10 % menos de daño, el aura trabaja) →
deja que te pegue: **ocho golpes llenan la Guardia** → cuando el jefe esté encima o vaya a
estarlo, **Q**: Bastión → aguanta la ráfaga (20 % menos de daño, todo lo que entra se cuenta) →
suelta con **Q** justo después del golpe grande, o deja que caiga a los 4 s. Con Anvil y la
keystone, un golpe de 200 vuelve como 200 × 1,5 × 3 = 900 + el suelo (defensa × 3), × los
multiplicadores del aura, a todo lo que haya a 17 bloques.

**Desde Plantera** la Represalia **aturde** (1,5 s; jefes 0,5 s) y el reflejo devuelve el golpe
entero: la horda que se te echa encima se queda quieta a cada golpe que te da. **Desde Moon
Lord** la Represalia **te cura** el 10 % de lo que devuelve: el Bastión pasa de "aguantar" a
"recuperar".

**Cuándo NO clavar:** en el aire, en la lava, o con el jefe lejos y de camino a otro sitio (un
Bastión que nadie golpea devuelve solo el suelo). Y recuerda que clavar la Guardia la pone a cero:
si el jefe está a punto de irse, mejor guardarla.

> 📋 **Al morir el jefe**, el medidor de daño crece con la tarjeta **YOUR FIGHT**: golpes
> recibidos, daño recibido, muertes, y para ti **RETALIATIONS** y **ABSORBED > RETURNED**. Si lo
> devuelto es poco, clavaste tarde; si absorbiste mucho y devolviste poco, te falta Anvil o la
> keystone. Es tu hoja de balance de cada pelea.

## 12. Errores comunes

- ❌ **La Q no hace nada** → la tecla está sin asignar (§3).
- ❌ **La Guardia no sube** → solo sube con el escudo **en alto** y pulsos que **aciertan** (o
  golpes recibidos). Si nadie está en el aura, no hay Guardia: acércate.
- ❌ **Sale `RAISE A SHIELD`** → levanta el escudo (mantén el clic) antes de pulsar Q.
- ❌ **El Bastión se acaba solo** → dura 4 s; bajar el escudo (soltar el clic) lo termina. Held
  Ground y Rampart lo alargan.
- ❌ **La Represalia pega poco** → no absorbiste nada: el suelo es defensa × 3. Clava el escudo
  cuando el jefe vaya a pegarte, no cuando ya se fue. Anvil y la keystone multiplican lo absorbido.
- ❌ **La Guardia se vacía al recolocarme** → Steadfast (no baja con el escudo abajo) o vuelve a
  levantar el escudo antes de 2 s.
- ❌ **Me quedo clavado en el aire / en la lava** → el Bastión planta los pies donde estés: mira
  dónde lo clavas. Q otra vez lo suelta.
- ❌ **El daño del escudo no cambia con el Warrior Emblem / Fire Gauntlet** → son de melee; el aura
  hereda solo "todo el daño" (§10). Ponte defensa.
- ❌ **Subes stats que no sean Afinidad de Defensa** → dejas daño, Guardia y Represalia en la mesa.
- ❌ **Morí clavado / con la Guardia llena** → al morir el Bastión termina sin Represalia, la
  Guardia se vacía y (para el Peleador) las Puertas se cierran. El muro cayó: se levanta de nuevo.

---

## 13. Progresión por jefe — PRE-HARDMODE

> ⚠️ **Antes del Muro NO eres Guardián todavía** — eres un Guerrero base. No tienes Guardia, ni
> Bastión, ni reflejo. Pero **el aura ya es tuya**: cualquier escudo la proyecta, tu defensa ya
> es su daño base (+1 por cada 6), y la rama de Defensa y el **Bulwark Charm** ya la moldean. Tu
> único objetivo pre-HM: **subir afinidad de Defensa** en el árbol para salir Guardián, y
> **defensa total** en el cuerpo. El estilo es el mismo de principio a fin: **pegarte al jefe con
> el escudo en alto** y dejar que el aura trabaje. El Holy Shield con Sanctuary es el mejor amigo
> de un grupo.

**Minerales del mod pre-HM** (aparecen desde el inicio, por profundidad): **Soulstone** (T1,
superficie/subsuelo) → **Animite** (T2) → **Revenite** (T3, cavernas profundas). Cada uno tiene
set de armadura y barra propios.

| Jefe | Armas | Armadura | Accesorios | Cómo |
|---|---|---|---|---|
| **King Slime** | Wooden Shield (9), Iron Shield (12) | Soulstone (10) | Bulwark Charm, Soul of Steel, Hermes Boots, Cloud in a Bottle | Se queda quieto entre salto y salto: pégale ahí, y limpia los slimes pequeños |
| **Eye of Cthulhu** | Iron Shield (12), Glacial Shield (17) | Animite (16) | Bulwark Charm, Soul of Steel, Band of Regeneration, Shackle | Viene hacia ti: pégale en el giro tras cada embestida |
| **Eater / Brain** | Holy Shield (24), Glacial Shield (17) | Animite (16) | Bulwark Charm, Soul of Steel, Feral Claws | Devorador: ponte por donde pasa su cuerpo. Cerebro: primero los Creepers |
| **Queen Bee** | Holy Shield (24), Corrupt Shield (15) | Revenite (22) | Bulwark Charm, Soul of Steel, Feral Claws, Shark Tooth Necklace | Embiste en línea recta: salta y pégale cuando pasa |
| **Skeletron** | Holy Shield (24), Ember Shield (20) | Revenite (22) | Bulwark Charm, Soul of Steel, Feral Claws, Obsidian Skull | Primero las manos, luego la cabeza. Acaba antes del amanecer |
| **Deerclops** | Holy Shield (24), Ember Shield (20) | Steelbound (23) | Bulwark Charm, Soul of Steel, Obsidian Shield | Quédate cerca: lejos de todos no se le puede hacer daño. Sal de las púas de hielo |
| **Prototype-01** | Holy Shield (24), Ember Shield (20) | Steelbound (23) | Bulwark Charm, Soul of Steel, Obsidian Shield, Lightning Boots | Copia TU clase. Sus ataques van en orden y luego descansa con el núcleo al aire: pégale ahí |
| **Wall of Flesh** | Holy Shield (24), Ember Shield (20) | Steelbound (23) | Bulwark Charm, Chainbound Pauldron, Rage and Ironskin Potions | Un puente largo por el Inframundo, y nunca dejes de caminar |

**Cómo llamar a Prototype-01:** con el **Corrupted Soul Core**. Lo vende el Eterno por 3 de oro en
cuanto llevas un Alma de clase, o se fabrica en un yunque (2 Ancient Battery + 6 Energy Crystal + 10
Damaged Circuit). Es **cuatro jefes en uno**: toma la forma de TU Alma, así que a ti te sale con una
espada en la mano, como un Guerrero. Sus ataques van siempre **en el mismo orden** y al final
descansa **con el núcleo al aire**: ese es tu momento.

**Lo que suelta:** Prototype Core, Soul Alloy, el Soulforged Sabre, el accesorio de su forma (para
ti, **Chainbound Pauldron**) y el **Prototype Learning Module**, que da **+5 % de experiencia para
siempre** (uno por personaje).

**El Muro:** camina hacia atrás con el escudo en alto pegado a la boca; los Hungry mueren solos
dentro del aura y cada uno que entra alimenta las astillas, ascuas o estrellas de tu firma.

> 🛡️ **Al matar el Muro con nivel 20 te conviertes en Guardián** y recibes el **Training Shield (30 / 15 t,
> DISCIPLINE)** — tu arma insignia, la que enseña el Bastión. Aquí empiezan la Guardia, la Q y el
> reflejo, y el aura gana su cuarto extra. Desde aquí, la defensa que llevas puesta cuenta tres
> veces: aura, suelo de la Represalia y reflejo.

---

## 14. Progresión por jefe — HARDMODE

> Ahora SÍ eres Guardián: tienes Guardia, Bastión, Represalia y reflejo. Los desbloqueos de tu
> mecánica: **Profunda al matar Plantera** (aturde), **Perfecta al matar Moon Lord** (te cura).
> **Regla de oro:** llena la Guardia aguantando lo que el jefe te tira, clava el Bastión cuando el
> jefe esté encima (aura doble), aguanta la ráfaga y suelta con Q justo después del golpe grande.

**Minerales del mod HM** (se siembran al entrar en Hardmode): **Wraithite** (cavernas) →
**Aetherium** (cavernas profundas) → **Nullsteel** (cerca del inframundo). Los tres tienen set y
barra; Nullsteel además es la barra de **Rampart**.

| Jefe | Armas | Armadura | Accesorios | Cómo |
|---|---|---|---|---|
| **Queen Slime** | Training Shield (30), Mythril Bulwark (33) | Wardplate (50) | Bulwark Charm, Wings, Warrior Emblem | Aterriza entre salto y salto: ese es tu momento. A media vida vuela |
| **The Twins** | Mythril Bulwark (33) | Wardplate (50) | Bulwark Charm, Wings, Cross Necklace | De uno en uno: Spazmatism se acerca solo |
| **The Destroyer** | Hallowed Bulwark (41), Mythril Bulwark (33) | Wardplate (50) | Bulwark Charm, Wings, Power Glove | Cada segmento que pasa es un golpe. Sus sondas sueltan corazones |
| **Skeletron Prime** | Hallowed Bulwark (41) | Aegis Bulwark (60) | Aegis Core, Wings, Warrior Emblem | Ve a la cabeza, los brazos pueden esperar. Solo de noche |
| **Prototype-02** | Hallowed Bulwark (41) | Aegis Bulwark (60) | Aegis Core, Resonating Ward, Avenger Emblem, Mechanical Glove | Se despierta con el Awakened Soul Core, cuando han caído los 3 jefes mecánicos |
| **Plantera** | Hallowed Bulwark (41) | Aegis Bulwark (60) | Wardstone, Mechanical Glove, Charm of Myths | Cava una arena ancha en la jungla subterránea antes de romper el bulbo |
| **Golem** | Nightfall Barrier (48), Plaguebringer Wall (57) | Aegis Bulwark (60) | Wardstone, Fire Gauntlet, Ankh Shield | Casi no se mueve: quédate encima y salta sus puños |
| **Duke Fishron / Empress of Light** | Plaguebringer Wall (57), Nightfall Barrier (48) | Rampart (79) | Wardstone, Celestial Stone, Master Ninja Gear | Duque: en la playa, pégale cuando embiste. Emperatriz: solo de noche |
| **Lunatic Cultist + Pillars** | Plaguebringer Wall (57), Nightfall Barrier (48) | Rampart (79) | Wardstone, Celestial Shell, Ankh Shield | Nunca golpees a sus copias. Luego los 4 Pilares: mata a sus ejércitos para bajar los escudos |
| **Moon Lord** | Plaguebringer Wall (57) | Rampart (79) | Wardstone, Celestial Shell, Ankh Shield | Pega a cada ojo mientras está abierto: las manos, la cabeza y luego el núcleo |
| **After the Moon Lord** | Luminite Barrier (70), Eternal Aegis (86) | Rampart (79) | Eternal Bulwark, Adamant Covenant | La Luminite y los fragmentos de los Pilares hacen tus últimas piezas |

**Cómo llamar a Prototype-02:** con el **Awakened Soul Core**. En hardmode lo vende el Eterno por 12
de oro, o se fabrica con 6 Prototype Core + 3 Soul of Might + 3 Soul of Sight + 3 Soul of Fright.
Suelta el Refined Prototype Core y el Soulforged Greatsaber.

> 🛡️ **Contra jefes multi-parte (Gemelos, Destructor, Moon Lord):** cada parte que te toca con el
> escudo en alto es +12 de Guardia y cada parte dentro del aura es un pulso que acierta (+1 por
> enemigo extra). Es el mejor escenario de tu mecánica: la Guardia se llena en segundos y la
> Represalia, con su radio doble, las alcanza todas.
