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
- Al promover recibes la **Training Pistol** (30 / 18 t) y **250 balas de mosquete**.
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

| Arma | Familia | Daño / ticks | Etapa / cómo | Firma |
|---|---|---|---|---|
| **Scrap Pistol** | Pistola | 7 / 13 | 8 barras de hierro + 5 de madera, yunque | cada 5.º disparo es una bala pesada: +60 % |
| **Twin Derringer** | Pistola | 7 / 24 ×2 | 10 barras de plata o tungsteno | los dos cañones: dos balas por disparo |
| **Rattler SMG** | Manguera | 5 / 8 | 14 de hierro + 10 de gel | 1 bala de cada 5 envenena |
| **Chatterbox** | Escopeta | 9 / 45 ×4 | 12 de oro o platino + Illegal Gun Parts | a 6 bloques o menos, cada perdigón pega un 20 % más |
| **Hellfire Repeater** | Rifle | 58 / 26 | 14 de piedra infernal | cada bala quema: el arma para el Muro |
| **Mythril Ripper** | Pistola | 40 / 12 | 12 de mitrilo u oricalco + 6 almas de luz | los puntos se ven un 30 % más grandes |
| **Autoloader** | Escopeta | 12 / 40 ×5 | 12 de adamantita o titanio + 8 almas de luz | cada 3.er disparo carga dos perdigones más |
| **Suppressor** | Pistola | 56 / 14 | 10 sagradas + 8 almas de la noche | cada verbo que hace le devuelve 1 s al Dead Eye |
| **Twin Vortex SMG** | Manguera | 13 / 10 ×2 | 10 sagradas + 8 almas de la vista | cada bala atraviesa un enemigo más |
| **Frost Sweeper** | Escopeta | 18 / 36 ×6 | 10 sagradas + 8 almas de poder + 30 de hielo | Frostburn |
| **Chlorophyte Autogun** | Rifle | 86 / 20 | 16 de clorofita | un verbo revienta en esporas: envenena a todos a 6 bloques |
| **Spectral Shredder** | Rifle | 145 / 24 | 14 barras espectrales | sus balas atraviesan paredes |
| **Storm Minigun** | Manguera | 24 / 4 | Platillo marciano (1 de cada 4) | cada 8.ª bala es un trueno: el doble |
| **Vortex Ripper** | Rifle | 180 / 18 | 18 fragmentos de vórtice, Manipulador Antiguo (antes de Moon Lord) | sus balas vuelan un 50 % más rápido |
| **Singularity Barrage** | Manguera | 50 / 4 | 18 de luminita + 14 de vórtice | cada 20.ª bala colapsa: estalla a 5 bloques, 3× la bala |

Las de vanilla también sirven (Handgun, Venus Magnum y Sniper Rifle son pistolas y rifles de lujo
para el Dead Eye).

## 11. Armadura y accesorios

**Armaduras:** una escalera, cada peldaño una parte del oficio (el bono de set solo funciona siendo
Gunslinger; las piezas dan daño y crítico a cualquier Ranger):

| Set | Etapa | Bono de set |
|---|---|---|
| **Duelist** (tricornio y casaca carmesí) | Adamantita / titanio + almas de luz | **LA VISTA:** los puntos se ven un 20 % más grandes y tus verbos duran un 20 % más |
| **Gunslinger Rig** (sombrero de ala y guardapolvo) | Clorofita + almas de poder | **EL RITMO:** tus puntos cicatrizan un 35 % menos |
| **Marshal** (sombrero alto con la estrella) | Champiñita + Nullsteel + almas del miedo (tras Golem) | **EL DISPARO:** el disparo llamado pega un 50 % más y su verbo dura un 50 % más |

**Accesorios — la familia del duelo:** se funden, y la pieza fundida da lo de sus partes en **un
solo hueco** más su propio regalo (y no se lleva junto a lo que absorbió):

```
Recoil Damper ─┬─ Hot Streak Rig ─────┐
               └─ Dead Eye Regulator ─┴─ Quickdraw Holster ─┐
Eternal Sight ──────────────────────────────────────────────┴─ Covenant of the Duel
```

| Accesorio | Receta | Qué da |
|---|---|---|
| **Recoil Damper** | Grillete + 12 de hierro + 6 de cuero, yunque | los puntos un 15 % más grandes, +5 % de velocidad |
| **Hot Streak Rig** | Damper + Emblema de Ranger + 8 almas de poder | lo del Damper, +6 % de daño y cicatrices un 20 % más cortas |
| **Dead Eye Regulator** | Damper + 8 sagradas + 8 almas de la vista | lo del Damper, +6 % de crítico, el Dead Eye 1 s menos y los verbos un 15 % más largos |
| **Quickdraw Holster** | Rig + Regulator + 10 de champiñita | las dos en un hueco, y el Dead Eye 1 s menos más (2 s en total) |
| **Eternal Sight** | Alma de la Caza + Emblema del Vengador + 12 de luminita | el remate del Ranger: alimenta las tres mecánicas |
| **Covenant of the Duel** | Holster + Eternal Sight + 8 de luminita | toda la familia y la Sight en un hueco, y el disparo llamado pega un 20 % más. No se lleva junto al Covenant of the Hunt |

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

| Jefe | Arma | Armadura | Accesorios |
|---|---|---|---|
| **King Slime** | **Scrap Pistol** (hierro + madera) | Vanilla | Hermes Boots, Cloud in a Bottle |
| **Eye of Cthulhu** | **Twin Derringer** (plata) o **Rattler SMG** (hierro + gel) | Vanilla | **Recoil Damper** |
| **Eater / Brain** | **Chatterbox** (oro + Illegal Gun Parts) | Vanilla | Recoil Damper |
| **Queen Bee / Skeletron** | Chatterbox / Twin Derringer | Vanilla | Recoil Damper, Obsidian Skull |
| **Prototype-01** (jefe del mod) | **Hellfire Repeater** (piedra infernal) | Vanilla | Recoil Damper |
| **Wall of Flesh** | Hellfire Repeater: el arma para el Muro | Vanilla | Recoil Damper, pociones de Archery |

> ✨ **Al matar el Muro con nivel 20 te conviertes en Gunslinger** y recibes la **Training Pistol** y 250
> balas. Aquí empiezan los puntos débiles y el Dead Eye.

## 15. Progresión por jefe — HARDMODE

> Ahora SÍ eres Gunslinger. Los desbloqueos de tu mecánica: **WEAK POINT II al matar Plantera**,
> **WEAK POINT III al matar Moon Lord**. **Regla de oro:** lee, elige, y guarda el Dead Eye para lo
> que cuenta.

| Jefe | Arma | Armadura | Sus puntos débiles |
|---|---|---|---|
| **Queen Slime** | **Mythril Ripper** / **Autoloader** | **Duelist** | 🔵 la corona (corta su ráfaga de cristales), 🟡 el núcleo |
| **Los Gemelos** | Mythril Ripper | Duelist | 🔵 la lente de Retinazer y la boca de Spazmatism, 🟡 atrás |
| **The Destroyer** | Twin Vortex SMG / Autoloader | Duelist | 🟢 la cabeza (lo frena), 🔵 cada segmento (apaga su láser), 🟠 las sondas |
| **Skeletron Prime** | **Suppressor** | Duelist | 🟡 la cabeza; 🔵 el cañón y el láser; 🟢 la sierra y la tenaza |
| **Prototype-02** (jefe del mod) | **Chlorophyte Autogun** | **Gunslinger Rig** | 🔵 el núcleo en el Core Vent (apaga el ataque), 🟡 el núcleo herido |
| **Plantera** 🔓 II | Chlorophyte Autogun / Frost Sweeper | Gunslinger Rig | 🔵 la boca (las semillas), 🔴 detrás; 🟢 cada gancho |
| **Golem** | **Spectral Shredder** | Gunslinger Rig → **Marshal** | 🟡 el cuerpo; 🔵 la cabeza (sus láseres); 🟢 los puños |
| **Duke Fishron** | Spectral Shredder / Storm Minigun | Marshal | 🔵 las agallas, 🔴 la cabeza |
| **Empress of Light** | Spectral Shredder | Marshal | 🔵 el núcleo de las alas, 🔴 la cabeza |
| **Lunatic Cultist** | **Vortex Ripper** | Marshal | 🔵 las manos, 🔴 la cabeza. **Los clones no tienen puntos: tú ves cuál es el real** |
| **Moon Lord** 🔓 III | Vortex Ripper → **Singularity Barrage** | Marshal | 🔵 el ojo de la frente (corta el rayo) y los de las manos, 🟡 y 🔴 el núcleo |

Accesorios: **Hot Streak Rig** y **Dead Eye Regulator** tras los mecánicos → **Quickdraw Holster** con
champiñita → **Covenant of the Duel** tras Moon Lord.

**Cómo invocar a Prototype-02:** el **Awakened Soul Core** — 6 Prototype Core (de Prototype-01) +
3 Almas de Poder + 3 de Vista + 3 de Miedo, en un yunque de Mithril/Oricalco.
