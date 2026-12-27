# Guía del Pistolero (Gunslinger)

Guía completa para jugar al Gunslinger de cero, como si vieras un vídeo de cómo se juega.
Todos los números salen del código a fecha de esta guía; si el balance se ajusta, revísalos.

> Estado al 05-12-2026: **TERMINADO (salió en la 0.9)**, rehecho entero sobre la idea del dueño
> —**los puntos débiles**— y equilibrado en peleas simuladas; lo que haya que arreglar lo dirán
> quienes lo jueguen. Era el **Gunner** hasta la 0.8: corría con **Impulso** y un **Dead Eye** que se
> encendía solo. Las partidas guardadas como Gunner despiertan como Gunslinger.

---

## 1. Qué eres

El Gunslinger **no pega más fuerte: pega donde importa.** Algunos enemigos tienen **puntos
débiles** que solo tú ves —una zona y un **verbo**— y tu bala, si los cruza, hace ese verbo: les
rompe la armadura, les corta un ataque, los lisia, los desarma, los expone. Tu identidad es:
**leer al enemigo → elegir el punto → disparar en el momento → y, con la Q, el DEAD EYE: una bala
que vuela sola al punto y pega cinco veces más fuerte.**

- **Los puntos débiles** (§4): rombos de colores sobre el enemigo, cada color un verbo. Tu bala los
  hace si **su línea** los cruza; esa bala es crítica, y el punto **cicatriza** 6 s.
- **El Dead Eye** (§5): la Q elige el punto más cercano a tu cursor; tu siguiente disparo vuela a él,
  hace su verbo completo y **pega ×5** (×6 tras Moon Lord). Es tu golpe decisivo.
- **Las familias de armas** (§6): pistolas, rifles, escopetas y mangueras leen los puntos distinto.
- **Tres niveles** (§7): un punto fijo; tras Plantera, varios y en capas; tras Moon Lord, **ventanas**
  que se abren cuando el enemigo dispara, y el **COUNTERSHOT**.
- Al promover ganas además **+12 % de velocidad** y **+8 % de daño a distancia** fijos.
- Lo verás todo: sobre tu cabeza, **seis balas** (el Dead Eye recargando) con **WEAK POINT I/II/III**
  y encima **DEAD EYE READY x5**, **SHOT CALLED** o los segundos que le faltan.

## 2. Cómo te conviertes en Gunslinger

**Antes de hardmode NO eres Gunslinger** — eres un Ranger base. Te conviertes al **matar el Muro de
Carne con nivel 20**, y la subclase la decide tu **afinidad más alta** entre las del Ranger (Energy,
Bow, **Gun**, Music).

- Para salir Gunslinger, tu **afinidad Gun** debe ser la mayor: súbela con la **rama Gun** del árbol.
- Antes del Muro, habla con el **Eternal → "Read my soul"**: te dice hacia qué subclase vas.
- Al promover recibes la **Training Pistol** (38 / 18 t) y **250 balas de mosquete**.
- Los puntos débiles y el Dead Eye llegan al promover; las armas del mod ya son tuyas antes.

## 3. ⚙️ Configuración obligatoria (no te la saltes)

tModLoader **no asigna las teclas automáticamente**. Ve a `Esc → Controles` y revisa:

- **"Class Skill"** — el Dead Eye. Si está en blanco, asígnale una tecla (la Q, por ejemplo). *(Es el
  error #1 de todo el mundo.)*

La tecla **P** abre tu menú (Soul / Stats / Passives / Codex en pestañas).

## 4. Los puntos débiles

**Las cinco reglas:**

1. **Solo tú los ves.** Se dibujan sobre el enemigo: un **rombo con cuatro marcas** en las esquinas
   y la forma de su verbo dentro. Brillan los **seis más cercanos a tu cursor**; el resto son puntos
   tenues.
2. **Un punto = una zona + un verbo.** El verbo tiene siempre el mismo color y forma.
3. **Acertar hace el verbo**, y **esa bala es crítica** (un "ting" de vidrio y la palabra).
4. **Cicatriz:** el punto se cierra **6 s** en ese enemigo, para todos los jugadores (queda gris y
   pequeño, y crece hasta volver). La cadencia no multiplica nada: importa **cuándo** aciertas.
5. **Decide la línea de la bala**, no el primer píxel: su trayectoria se prolonga a través del
   enemigo, así que un núcleo en el centro **sí** se puede acertar. Los puntos miden 2 bloques como
   mínimo.

**Los verbos:**

| Verbo | Color / forma | Contra un enemigo común | Contra un jefe (topes) |
|---|---|---|---|
| **SHATTER** (romper) | 🟡 ◆ | los golpes de **todos** ignoran el 50 % de su defensa, 6 s | 25 %, 5 s como mucho |
| **INTERRUPT** (interrumpir) | 🔵 ✕ | se congela 0,75 s y lo que dispara se corta 1 s | corta la ráfaga de **esa parte** 0,75 s; una vez cada **20 s** por parte |
| **CRIPPLE** (lisiar) | 🟢 ▼ | −40 % de movimiento, 4 s; los voladores se hunden | −10 %, 3 s |
| **DISARM** (desarmar) | 🟠 ⊘ | lo que dispara se corta 4 s | — |
| **EXPOSE** (exponer, desde Plantera) | 🔴 ● | recibe un 15 % más de **todos**, 4 s | +8 % |
| **RUPTURE** (reventar) | 🟣 ★ | revienta sobre sus vecinos: una explosión de 6 bloques (2× la bala) y su veneno (Ichor, Frostburn...) | — |

**Situacionales:** algunos puntos solo cuentan **por la espalda** (la correa de una armadura:
rodéalo), **en el aire** (la tapa de un Mímico: mientras salta) o **herido** (el núcleo de un
Prototipo: bajo la mitad de su vida).

> En multijugador, tus verbos sirven a todos: un enemigo roto o expuesto recibe más de tus
> compañeros, y uno interrumpido o desarmado deja de dispararles. Eres el tirador táctico del grupo.

## 5. La Q — el DEAD EYE

- La Q elige el **punto débil abierto más cercano a tu cursor** (a 10 bloques de él; el enemigo a
  60 de ti). Si no hay ninguno: **NO WEAK POINT** y no gasta nada.
- Tu **siguiente disparo en 2 s** es un **disparo llamado**: la bala vuela sola a ese punto, hace su
  verbo **completo** (aunque sea de una manguera) y **pega ×5** (×6 tras Moon Lord).
- La tecla descansa **10 s** (8 tras Plantera, 6 tras Moon Lord), **nunca menos de 4 s**. El equipo y
  la rama la acortan.
- Úsalo **en cuanto esté listo**, sobre el punto que más importe: es el golpe que hace la mayor parte de tu
  daño extra contra un jefe.

## 6. Las familias de armas

| Familia | Cómo lee los puntos |
|---|---|
| **Pistolas y revólveres** | Verbo completo. Un disparo **tras medio segundo sin disparar** ve el punto un 50 % más grande: disparo, pausa, disparo. |
| **Rifles** | Verbo un 50 % más largo, y desde Plantera la bala hace **todos los puntos que alinea**. |
| **Escopetas** | Uno o dos perdigones en un punto: medio verbo. **Tres o más del mismo disparo: POINT BLANK**, el verbo un 50 % más largo. |
| **Mangueras** (subfusiles, minigunes) | Medio verbo; el Dead Eye les da el completo. |

Las armas de vanilla se clasifican solas: las escopetas por nombre (Boomstick, Shotgun, Tactical
Shotgun, Onyx Blaster, Quad-Barrel), **9 ticks o menos** = manguera, **30 o más** = rifle, el resto
pistola. El Dead Eye pega ×5 la bala: **cuanto más grande la bala, más vale** —las pistolas y los
rifles son tus armas; las mangueras ganan menos con él.

## 7. Los 3 niveles de tu mecánica (crecen con el mundo)

| Nivel | Cuándo | Qué cambia |
|---|---|---|
| **WEAK POINT I** | Al despertar (el Muro) | Un punto por enemigo, fijo y a veces situacional. Shatter, Interrupt, Cripple, Disarm y Rupture. |
| **WEAK POINT II** | Al morir **Plantera** | **Varios puntos** por enemigo: eliges. **Capas:** romper uno revela otro (el escudo del Paladín → su cabeza). Llega **Expose**. Los rifles alinean dos puntos. El Dead Eye descansa 8 s; tus verbos duran 1 s más y tus cicatrices un 15 % menos. |
| **WEAK POINT III** | Al morir **Moon Lord** | Los puntos de Interrupt de quien dispara se vuelven **VENTANAS**: se abren (0,8 s) cada vez que dispara, con un **anillo que se cierra**. Acertar dentro interrumpe; acertar **cuando el anillo toca el punto** (el anillo se pone dorado) es un **COUNTERSHOT**: el ataque le estalla encima (3× la bala, a él y a sus vecinos; 5× en un jefe), sus proyectiles en vuelo desaparecen y queda **BROKEN** 2 s (congelado, sin defensa; un jefe no se congela y pierde la mitad, 3 s). El Dead Eye pega ×6 y descansa 6 s; tus verbos duran 2 s más y tus cicatrices un 30 % menos. |

> 🔔 Al morir Plantera (y luego Moon Lord), unos dos segundos después se repite la ceremonia del
> Despertar con **YOUR MECHANIC DEEPENS** y lo que ganaste.

## 8. El árbol de pasivas (rama Gun)

Diecinueve nodos en cadena y la keystone. Cada uno da **un bono para cualquier Ranger** y **un giro
de los puntos débiles para el Gunslinger**:

| Nodo | Coste | Cualquier Ranger | El Gunslinger |
|---|---|---|---|
| **Quick Trigger** | 1 | +4 % de velocidad a distancia | el Dead Eye descansa 1 s menos |
| **Rapid Chamber** | 1 | +8 % de velocidad a distancia | un disparo de pistola es "calmo" tras 1/3 de segundo de silencio, no 1/2 |
| **Deadshot** | 2 | +12 % de crítico | el Dead Eye elige a 15 bloques del cursor (no 10) y espera 3 s tu disparo (no 2) |
| **Hair Trigger** | 2 | +8 % de velocidad a distancia | los puntos se ven un 15 % más grandes para tus balas |
| **Bullet Storm** | 3 | +12 % de daño a distancia | dos perdigones de un disparo ya son POINT BLANK |
| **Full Auto** | 3 | +8 % de velocidad a distancia | una manguera hace 3/4 del verbo, no la mitad |
| **Armor Piercing** | 3 | +5 de penetración | Shatter ignora el 65 % de la defensa, no el 50 % (un jefe, 25 %) |
| **Executioner** | 4 | +10 % de crítico | Interrupt congela un 50 % más |
| **Hamstring** | 4 | +6 % de daño a distancia | Cripple frena un 55 %, no un 40 % |
| **Trick Shot** | 4 | +4 % de crítico | **cualquier** arma hace todos los puntos que alinea |
| **Steady Aim** | 5 | +4 de defensa | todos tus verbos duran un 15 % más |
| **Second Wound** | 5 | +5 de penetración | tus puntos cicatrizan un 25 % menos |
| **Powder Keg** | 5 | +5 % de daño a distancia | Rupture llega un 50 % más lejos y pega un 50 % más |
| **Marked for Death** | 6 | +20 de vida | Expose da +25 %, no +15 % (un jefe, 8 %) |
| **Jammed** | 6 | +5 de penetración | Disarm corta 6 s, no 4 |
| **Dead Man's Hand** | 6 | +5 % de daño a distancia | el verbo del disparo llamado dura el doble |
| **Ricochet** | 7 | +4 % de crítico | una vez por segundo, la bala que hace un verbo rebota al punto abierto más cercano de otro enemigo (20 bloques) |
| **Hammer Back** | 7 | +20 de vida | los últimos 20 ticks de una ventana son COUNTERSHOT, no 12 |
| **High Noon** | 7 | +5 % de daño a distancia | un COUNTERSHOT pega un 50 % más y BROKEN dura 1 s más |
| **NO BLIND SPOT** (keystone) | 8 | — | cada Interrupt y cada COUNTERSHOT que logras **deja listo el Dead Eye** (un jefe sigue descansando 20 s por parte) |

(Los ocho primeros conservan sus nombres del Gunner: quien los compró los conserva. La keystone era
**TRIGGER DISCIPLINE** —+28 % de cadencia por −14 % de daño—: quien la tenía recupera sus 5 puntos, y
los nodos de relleno de la rama también se devuelven.)

## 9. Stats — qué subir

**Afinidad Gun primero** (define la subclase y da cadencia). Después **Power** (+0,25 % de daño por
punto: multiplica cada bala, **y con ellas el disparo del Dead Eye**), **Precision** (crítico: el
disparo llamado y cada bala que cruza un punto ya son críticos, pero el resto no) y **Vitality** (tu
juego es quedarte de pie y apuntar). **Focus no sirve**: es maná.

## 10. Armas por etapa — el arsenal

Cada arma está entre **0,92× y 0,96×** el arma de balas de vanilla de su etapa (misma bala), y cada
una tiene su **firma**:

(Los números, las recetas y lo que hace cada una salen del juego, de la 0.12. **Izquierdo** y
**derecho** son los clics; **mantén**, dejar el clic apretado.)

| Cuándo | Arma | Daño | Qué hace | Cómo se consigue |
|---|---|---|---|---|
| Desde el principio | **Rattler SMG** | 5 | **Izquierdo:** Supresión: una bala de cada cinco envenena. **Derecho:** La víbora ataca y se queda en su enemigo | 14 Iron/Lead Bar + 10 Gel |
| Desde el principio | **Twin Derringer** | 7 | **Izquierdo:** Pistolas: el arma izquierda. Altérnalas para acelerar. **Derecho:** El arma derecha | **Scrap Pistol** + 1 Flintlock Pistol + 6 Silver/Tungsten Bar |
| Desde el principio | **Scrap Pistol** | 9 | **Izquierdo:** Pistola: 8 balas; vacía, la lanzas y estalla. **Derecho:** Lánzala ya | 8 Iron/Lead Bar + 5 Wood |
| Bioma maligno, jungla e Inframundo | **Chatterbox** | 9 | **Izquierdo:** Escopeta: a quien está pegado a la boca lo muerde. **Derecho:** Los dos cañones: 8 perdigones | 1 Boomstick + 8 Gold/Platinum Bar + 1 Illegal Gun Parts |
| Bioma maligno, jungla e Inframundo | **Hellfire Repeater** | 58 | **Izquierdo:** Rifle: fuego en cada bala. **Derecho:** Tira de la palanca: un anillo de fuego y un tiro más fuerte | 1 Musket/The Undertaker + 10 Hellstone Bar |
| Inicio del hardmode | **Autoloader** | 12 | **Izquierdo:** Escopeta: 5 perdigones, 7 en el aire. **Derecho:** El disparo te lanza al lado contrario, dos veces | **Chatterbox** + 1 Shotgun + 6 Adamantite/Titanium Bar + 8 Soul of Light |
| Inicio del hardmode | **Training Pistol** | 38 | **Izquierdo:** Pistola. **Derecho:** Duelo: cuando el reloj hace clic, DESENFUNDA al 600% | Tu regalo al despertar (el Eterno también vende uno) |
| Inicio del hardmode | **Mythril Ripper** | 66 | **Izquierdo:** Revólver: los puntos débiles se ven un 30% más grandes. **Derecho:** Dispara todas las balas de golpe | **Twin Derringer** + 1 Phoenix Blaster + 6 Mythril/Orichalcum Bar + 6 Soul of Light |
| Tras los jefes mecánicos | **Twin Vortex SMG** | 13 | **Izquierdo:** Supresión: dos armas, y una te cubre la espalda. **Derecho:** Gun kata: en todas direcciones a la vez | **Rattler SMG** + 1 Minishark + 8 Hallowed Bar + 8 Soul of Sight |
| Tras los jefes mecánicos | **Suppressor** | 56 | Pistola: deja de disparar y te desvaneces; el tiro desde la sombra pega 500% | **Mythril Ripper** + 8 Hallowed Bar + 8 Soul of Night |
| Tras los jefes mecánicos | **Frost Sweeper** | 18 | **Izquierdo:** Escopeta: seis perdigones de escarcha. **Derecho:** Un muro de hielo; dispárale y sale volando | **Autoloader** + 8 Hallowed Bar + 8 Soul of Might + 30 Ice Block |
| Tras los jefes mecánicos | **Chlorophyte Autogun** | 86 | **Izquierdo:** Rifle: los puntos débiles sueltan esporas. **Derecho:** Planta una flor que dispara contigo | **Hellfire Repeater** + 12 Chlorophyte Bar |
| Tras Plantera | **Spectral Shredder** | 145 | **Izquierdo:** Rifle: las balas atraviesan muros. **Derecho:** Deja tu fantasma; otra vez y cambias de sitio con él | **Chlorophyte Autogun** + 10 Spectre Bar |
| Tras Golem | **Storm Minigun** | 25 | **Izquierdo:** Supresión: se junta una tormenta sobre ti; completa, suéltala al 1400%. **Derecho:** Gira los cañones | Cae de Martian Saucer (25%) |
| Tras Golem | **Vortex Ripper** | 180 | **Izquierdo:** Rifle: balas muy rápidas. **Derecho:** Estasis: hasta 9 se paran en el aire y luego salen todas | **Spectral Shredder** + 1 Vortex Beater |
| Tras el Moon Lord | **Singularity Barrage** | 43 | **Izquierdo:** Supresión: se abren cañones detrás de ti, 5 como máximo. **Derecho:** Se derrumban en el cursor | **Twin Vortex SMG** + 14 Luminite Bar + 12 Vortex Fragment |

Las de vanilla también sirven (Handgun, Venus Magnum y Sniper Rifle son pistolas y rifles de lujo
para el Dead Eye).

## 11. Armadura y accesorios

**Armaduras:** una escalera: cada set tuyo **se hace con el anterior**. Las piezas sirven a
cualquier Ranger; el bono de las tres, desde el segundo set, solo funciona siendo Gunslinger. Los
seis de los metales del mod (Soulstone, Animite, Revenite, Wraithite, Aetherium y Nullsteel) sirven
a **cualquier clase**:

| Cuándo | Set | Defensa | Las piezas | Con las tres | De qué se hace |
|---|---|---|---|---|---|
| Desde el principio | **Soulstone** | 10 | +2% de crítico / +2% de daño / +5% de velocidad al moverte | +6% de daño para la clase de tu Alma | 33 Soulstone Bar |
| Desde el principio | **Animite** | 16 | +4% de crítico / +4% de daño / +8% de velocidad al moverte | +10% de daño para la clase de tu Alma y +2 de defensa | el set Soulstone + 27 Animite Bar |
| Bioma maligno, jungla e Inframundo | **Revenite** | 22 | +6% de crítico / +6% de daño / +10% de velocidad al moverte | +14% de daño y +5% de crítico para la clase de tu Alma, y +4 de defensa | el set Animite + 33 Revenite Bar |
| Tras Skeletron | **Hunter's** | 17 | +6% de crítico a distancia / +8% de daño a distancia / +6% de velocidad a distancia y +8% de velocidad al moverte | La Concentración sube un 30% más rápido | 105 Bone + 90 Cobweb |
| Inicio del hardmode | **Duelist's** | 27 | +6% de daño a distancia y +4% de crítico a distancia / +8% de daño a distancia y +4% de crítico a distancia / +4% de crítico a distancia y +8% de velocidad al moverte | Tus balas ven los puntos débiles un 20% más grandes, y cada verbo suyo dura un 20% más | el set Hunter's + 25 Adamantite/Titanium Bar + 20 Soul of Light |
| Inicio del hardmode | **Wraithite** | 36 | +6% de crítico / +7% de daño / +3% de crítico y +10% de velocidad al moverte | +16% de daño para la clase de tu Alma y +4 de defensa | 48 Wraithite Bar |
| Inicio del hardmode | **Aetherium** | 46 | +8% de crítico / +9% de daño / +4% de daño y +12% de velocidad al moverte | +22% de daño y +6% de crítico para la clase de tu Alma, y +6 de defensa | el set Wraithite + 33 Aetherium Bar |
| Tras los jefes mecánicos | **Gunslinger's** | 39 | +10% de velocidad a distancia / +14% de daño a distancia / +6% de crítico a distancia y +8% de velocidad al moverte | El punto débil que aciertas queda en cicatriz un 35% menos | el set Duelist's + 31 Chlorophyte Bar + 26 Soul of Might |
| Tras los jefes mecánicos | **Nullsteel** | 58 | +10% de crítico / +12% de daño / +5% de daño y +14% de velocidad al moverte | +30% de daño y +10% de crítico para la clase de tu Alma, y +8 de defensa | el set Aetherium + 40 Nullsteel Bar |
| Tras Plantera | **Marshal's** | 43 | +12% de daño a distancia y +6% de crítico a distancia / +14% de daño a distancia y un 20% de no gastar munición / +8% de crítico a distancia y +10% de velocidad al moverte | El disparo llamado de Dead Eye pega un 50% más, y el verbo que hace dura un 50% más | el set Gunslinger's + 21 Shroomite Bar + 21 Nullsteel Bar + 20 Soul of Fright |

**Accesorios — la familia del duelo:** se funden, y la pieza fundida da lo de sus partes en **un
solo hueco** más su propio regalo (y no se lleva junto a lo que absorbió). La tabla acaba con los
que sirven a toda tu clase:

```
Recoil Damper ─┬─ Hot Streak Rig ─────┐
               └─ Dead Eye Regulator ─┴─ Quickdraw Holster ─┐
Eternal Sight ──────────────────────────────────────────────┴─ Covenant of the Duel
```

| Accesorio | Qué hace | De qué se hace |
|---|---|---|
| **Recoil Damper** | +5% de velocidad de ataque a distancia. Gunslinger: tus balas ven los puntos débiles un 15% más grandes | 1 Shackle + 12 Iron/Lead Bar + 6 Leather |
| **Hot Streak Rig** | +5% de velocidad y +6% de daño a distancia. Gunslinger: tus balas ven los puntos débiles un 15% más grandes, y el que aciertas queda en cicatriz un 20% menos | **Recoil Damper** + 1 Ranger Emblem + 8 Soul of Might |
| **Dead Eye Regulator** | +5% de velocidad y +6% de crítico a distancia. Gunslinger: tus balas ven los puntos débiles un 15% más grandes; Dead Eye descansa 1 s menos, y cada verbo dura un 15% más | **Recoil Damper** + 8 Hallowed Bar + 8 Soul of Sight |
| **Quickdraw Holster** | +5% de velocidad, +6% de daño y +6% de crítico a distancia. Gunslinger: tus balas ven los puntos débiles un 15% más grandes y quedan en cicatriz un 20% menos; cada verbo dura un 15% más. Dead Eye descansa 2 s menos | **Hot Streak Rig** + **Dead Eye Regulator** + 10 Shroomite Bar |
| **Covenant of the Duel** | +5% de velocidad, +20% de daño y +14% de crítico a distancia. Gunslinger: tus balas ven los puntos débiles un 30% más grandes y quedan en cicatriz un 20% menos; cada verbo dura un 25% más; Dead Eye descansa 2 s menos y su disparo llamado pega un 20% más | **Quickdraw Holster** + **Eternal Sight** + 8 Luminite Bar |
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

## 12. 🔁 El bucle de combate

**El ritmo:** mira dónde brillan los rombos → dispara a la línea del punto que importa → el verbo
sale y el punto cicatriza → **Q en cuanto esté listo**: el disparo ×5 al punto que siga abierto →
otro punto, otro verbo.

**Contra un jefe:** rómpele el **núcleo** (Shatter: tus compañeros pegan más), y desde Plantera
**exponle la cabeza**. Guarda la vista en la **parte que dispara**: corta su ráfaga (una vez cada
20 s). Tras Moon Lord, espera el **anillo dorado** para el COUNTERSHOT.

**Contra hordas:** lisia a los voladores, desarma a los arqueros, interrumpe a los magos,
**revienta** las glándulas sobre sus vecinos. Ricochet encadena puntos de uno a otro.

**Prototype-02 (y 01):** cuando abre el **Core Vent** (el núcleo azul del pecho brilla y se agranda),
**dispárale al núcleo**: el ataque se apaga entero y la máquina se queda quieta 1 s. Cada vez que se
lo apagas, la siguiente ventana es más corta: aprende a cubrirse.

## 13. Errores comunes

- ❌ **La Q dice NO WEAK POINT** → no hay un punto **abierto** cerca de tu cursor: apunta encima del
  enemigo. Un punto gris está cicatrizando.
- ❌ **No veo rombos** → no todos los enemigos tienen: la basura (slimes, zombis, murciélagos) no.
  Los jefes de otros mods tienen un núcleo en el centro.
- ❌ **Le doy al enemigo y no pasa nada** → la **línea** de tu bala no cruzó el punto; o el punto es
  situacional (por la espalda, en el aire, herido).
- ❌ **Mi minigun casi no hace verbos** → una manguera hace medio verbo; usa el Dead Eye, o Full Auto.
- ❌ **El jefe ya no se interrumpe** → cada parte descansa 20 s tras una interrupción (el rombo gris
  se llena mientras tanto).
- ❌ **Busco el Impulso** → ya no existe desde la 0.9: tu recurso es leer al enemigo y elegir el momento.

---

## 14. Progresión por jefe — PRE-HARDMODE

> ⚠️ **Antes del Muro NO eres Gunslinger** — eres un Ranger base, sin puntos débiles ni Dead Eye,
> pero **las armas del mod ya son tuyas**. Tu objetivo pre-HM: **subir afinidad Gun**.

| Jefe | Armas | Armadura | Accesorios | Cómo |
|---|---|---|---|---|
| **King Slime** | Scrap Pistol (9), Rattler SMG (5) | Soulstone (10) | Recoil Damper, Soul of the Hunt, Hermes Boots, Cloud in a Bottle | Súbete a una plataforma y dispárale hacia abajo |
| **Eye of Cthulhu** | Twin Derringer (7), Rattler SMG (5) | Animite (16) | Recoil Damper, Soul of the Hunt, Shark Tooth Necklace | Dispara mientras flota y corre de lado cuando embiste |
| **Eater / Brain** | Chatterbox (9), Twin Derringer (7) | Animite (16) | Recoil Damper, Soul of the Hunt, Shark Tooth Necklace, Band of Regeneration | Devorador: dispara a lo largo de su cuerpo. Cerebro: primero los Creepers |
| **Queen Bee** | Hellfire Repeater (58), Chatterbox (9) | Revenite (22) | Recoil Damper, Soul of the Hunt, Shark Tooth Necklace | Esquiva sus embestidas arriba y abajo, y dispara mientras flota |
| **Skeletron** | Hellfire Repeater (58), Chatterbox (9) | Revenite (22) | Recoil Damper, Soul of the Hunt, Obsidian Skull | Primero las manos, luego la cabeza. Acaba antes del amanecer |
| **Deerclops** | Hellfire Repeater (58), Chatterbox (9) | Hunter's (17) | Recoil Damper, Soul of the Hunt, Obsidian Shield | No corras lejos: lejos de todos no se le puede hacer daño |
| **Prototype-01** | Hellfire Repeater (58), Chatterbox (9) | Hunter's (17) | Recoil Damper, Soul of the Hunt, Obsidian Shield, Lightning Boots | Copia TU clase. Sus ataques van en orden y luego descansa con el núcleo al aire: dispárale ahí |
| **Wall of Flesh** | Hellfire Repeater (58) | Hunter's (17) | Recoil Damper, Chainstring, Archery Potion, Shark Tooth Necklace | Un puente largo por el Inframundo; apunta a los ojos |

**Cómo llamar a Prototype-01:** con el **Corrupted Soul Core**. Lo vende el Eterno por 3 de oro en
cuanto llevas un Alma de clase, o se fabrica en un yunque (2 Ancient Battery + 6 Energy Crystal + 10
Damaged Circuit). Es **cuatro jefes en uno**: toma la forma de TU Alma, así que a ti te sale con un
arco, como un Ranger. Sus ataques van siempre **en el mismo orden** y al final descansa **con el
núcleo al aire**: ese es tu momento.

**Lo que suelta:** Prototype Core, Soul Alloy, el Soulforged Sabre, el accesorio de su forma (para
ti, **Chainstring**) y el **Prototype Learning Module**, que da **+5 % de experiencia para siempre**
(uno por personaje).

> ✨ **Al matar el Muro con nivel 20 te conviertes en Gunslinger** y recibes la **Training Pistol** y 250
> balas. Aquí empiezan los puntos débiles y el Dead Eye.

## 15. Progresión por jefe — HARDMODE

> Ahora SÍ eres Gunslinger. Los desbloqueos de tu mecánica: **WEAK POINT II al matar Plantera**,
> **WEAK POINT III al matar Moon Lord**. **Regla de oro:** lee, elige, y guarda el Dead Eye para lo
> que cuenta.

| Jefe | Armas | Armadura | Accesorios | Cómo |
|---|---|---|---|---|
| **Queen Slime** | Training Pistol (38), Mythril Ripper (66) | Duelist's (27) | Recoil Damper, Wings, Ranger Emblem | Ten una plataforma por encima de ella; a media vida vuela |
| **The Twins** | Mythril Ripper (66), Autoloader (12) | Duelist's (27) | Recoil Damper, Wings, Ranger Emblem | De uno en uno: primero Retinazer, que nunca deja de disparar |
| **The Destroyer** | Twin Vortex SMG (13), Mythril Ripper (66) | Duelist's (27) | Recoil Damper, Wings, Cross Necklace | Lo que atraviesa le da a muchos segmentos. Sus sondas sueltan corazones |
| **Skeletron Prime** | Suppressor (56), Frost Sweeper (18) | Duelist's (27) | Recoil Damper, Wings, Ranger Emblem | Ve a la cabeza, los brazos pueden esperar. Solo de noche |
| **Prototype-02** | Chlorophyte Autogun (86), Suppressor (56) | Gunslinger's (39) | Hot Streak Rig, Dead Eye Regulator, Avenger Emblem | Se despierta con el Awakened Soul Core, cuando han caído los 3 jefes mecánicos |
| **Plantera** | Chlorophyte Autogun (86), Frost Sweeper (18) | Gunslinger's (39) | Hot Streak Rig, Dead Eye Regulator, Avenger Emblem, Charm of Myths | Cava una arena ancha en la jungla subterránea antes de romper el bulbo |
| **Golem** | Spectral Shredder (145), Chlorophyte Autogun (86) | Marshal's (43) | Quickdraw Holster, Sniper Scope, Ankh Shield | Casi no se mueve: aléjate de sus puños |
| **Duke Fishron / Empress of Light** | Spectral Shredder (145), Storm Minigun (25) | Marshal's (43) | Quickdraw Holster, Destroyer Emblem, Master Ninja Gear | Duque: en la playa, corre en círculos. Emperatriz: solo de noche |
| **Lunatic Cultist + Pillars** | Spectral Shredder (145), Storm Minigun (25) | Marshal's (43) | Quickdraw Holster, Celestial Shell, Sniper Scope | Nunca les des a sus copias. Luego los 4 Pilares: mata a sus ejércitos para bajar los escudos |
| **Moon Lord** | Vortex Ripper (180), Storm Minigun (25) | Marshal's (43) | Quickdraw Holster, Celestial Shell, Ankh Shield | Dale a cada ojo mientras está abierto: las manos, la cabeza y luego el núcleo |
| **After the Moon Lord** | Singularity Barrage (43) | Marshal's (43) | Eternal Sight, Covenant of the Duel | La Luminite y los fragmentos de los Pilares hacen tus últimas piezas |

**Cómo llamar a Prototype-02:** con el **Awakened Soul Core**. En hardmode lo vende el Eterno por 12
de oro, o se fabrica con 6 Prototype Core + 3 Soul of Might + 3 Soul of Sight + 3 Soul of Fright.
Suelta el Refined Prototype Core y el Soulforged Greatsaber.
