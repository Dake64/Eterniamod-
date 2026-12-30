# Guía del Domador de Bestias (Beast Tamer)

Guía completa para jugar al Beast Tamer de cero, como si vieras un vídeo de cómo se juega.
Todos los números salen del código a fecha de esta guía; si el balance se ajusta, revísalos.

> Estado al 09-12-2026: **TERMINADO (sale en la 0.10)**, rehecho entero sobre el diseño del dueño
> —**lo que domas es lo que obtienes**— y equilibrado contra vanilla (cada criatura pega por hueco
> entre 0,85 y 1 vez la invocación de vanilla de su etapa) y en peleas simuladas
> (`tools/sim_beast_primal.ps1`). Nadie lo ha jugado todavía: lo que haya que arreglar lo dirán
> quienes lo jueguen. Hasta la 0.9 tenía seis bestias fijas en bastones y un Rugido Primal.

---

## 1. Qué eres

El Beast Tamer **doma criaturas de verdad**: el murciélago que rindes es **ese** murciélago, con su
dibujo, y pelea a tu lado. Las guardas en tu **Establo**, les pones nombre, suben de nivel y eliges
cuáles salen. Tu identidad es: **domar → elegir tu manada → hacer sangrar → PRIMAL FORM.**

- **Domar** (§4): rindes con el látigo a una criatura débil y le das su comida. Cualquier
  Invocador doma las 15 de antes del Muro; en hardmode, **solo tú**, las 8 de hardmode.
- **El Establo** (§5): todas tus criaturas, con su nombre, nivel, calidad y vida. El **silbato**
  llama a tu manada.
- **Tienen vida** (§6): a 0 se **desmayan** y no vuelven hasta que comen. Solo las curan **los
  látigos de domador** y **su comida**.
- **La FEROCIDAD** (§7): se llena con **sangre**, mientras tus enemigos sangran por tu herida de
  bestia.
- **PRIMAL FORM** (§8): la Q con la barra llena. **Tu líder se transforma**: crece, brilla, pega
  **2,5 veces más** y ataca a la manera de su familia.
- **Tres niveles** (§9): tras Plantera se transforman **dos**; tras Moon Lord, **toda la manada**.
- Al promover ganas **+1 hueco de invocación** y **+15 % de daño de invocación**; tu rama del
  árbol te da **4 huecos más** (solo a ti).
- Lo verás sobre tu cabeza: **FEROCITY** con su número mientras se llena, **PRIMAL FORM** con
  **READY** cuando está llena, **rest 8s** mientras la Q descansa y, durante la forma, los segundos
  que le quedan (y **hunt 40%** si tienes la WILD HUNT).

## 2. Cómo te conviertes en Beast Tamer

**Antes de hardmode NO eres Beast Tamer**: eres un Invocador base. **Pero ya puedes domar** las 15
criaturas de antes del Muro y empezar tu colección, y **ya suben de nivel** peleando. Te conviertes al
**matar el Muro de Carne con nivel 20**, y la subclase la decide tu **afinidad más alta** entre las
del Invocador (**Beast**, **Fusion**, **Tech**).

- Para salir Beast Tamer, tu **afinidad Beast** debe ser la mayor: súbela con la **rama Beast**
  del árbol.
- Antes del Muro, habla con el **Eternal → "Read my soul"**: te dice hacia qué subclase vas.
- Al promover recibes el **Beast Whip** (30 de daño, 26 ticks; tus invocaciones pegan **+12** a su
  blanco). Es tu primer **látigo de domador**: cura un **6 %** de su vida a cada criatura tuya por
  la que pasa.

## 3. ⚙️ Configuración obligatoria (no te la saltes)

tModLoader **no asigna las teclas automáticamente**. Ve a `Esc → Controles` y revisa:

- **"Class Skill"**: PRIMAL FORM. Si está en blanco, asígnale una tecla (la Q, por ejemplo).
  *(Es el error #1 de todo el mundo.)*

La tecla **P** abre tu menú (Soul / Stats / Passives / Codex / **Stable** en pestañas).

## 4. Domar

**Antes de nada: apréndela.** Solo puedes domar lo que el **Beastkeeper** te ha enseñado. Caza unas pocas de esa criatura, llévale lo que
sueltan (de 2 a 5 piezas; la lista, en §10), abre su **Field Guide** y pulsa **HAND OVER** en su página. Es una vez por especie y se guarda
con tu personaje. El **Slime** es gratis, y las que ya tenías en el Establo cuentan como aprendidas. Mientras no la hayas aprendido es una
presa como otra cualquiera: ni tu látigo ni tus invocaciones la rinden.

**Los cinco pasos:**

1. **Lleva su comida** en la bolsa (la dieta de cada una, en §10). Con ella, tu látigo y tus
   invocaciones nunca la matan. Sin ella tampoco, **si aún no tienes una de su especie** (una a la
   vez); si ya la tienes, puede morir.
2. **Debilítala** por debajo del **20 %** de su vida (30 % con Gentle Hand).
3. **Dale con el látigo, o deja que tus invocaciones lo hagan**: queda **RENDIDA**. Cae al suelo y se queda quieta, no pelea, y le salen
   una **barra de domado** y una **línea de tiempo** (**30 s**; 45 con Patient Hunter). Debajo pone lo
   que come: **feed** si lo llevas, **bring** si te falta.
4. **Dale de comer**: con su comida en la mano, **clic sobre ella** (a 15 casillas como mucho). Cada
   comida llena una parte de la barra en 1,5 s; las fuertes piden más (de 2 a 6 comidas).
5. Con la barra llena **es tuya** y entra en tu Establo. La primera vez recibes el **Tamer's
   Whistle**.

- **Si alguien la golpea** mientras está rendida (tú u otro jugador), la barra baja un 10 % y la
  doma sale peor. Las invocaciones no la tocan. Si se acaba el tiempo, se levanta y vuelve a
  pelear; si no le diste de comer y no llevas su comida, esa ya puede morir.
- **La comida perfecta** (los bichos dorados, el Golden Delight, la Golden Carp) llena la barra
  ella sola y suma calidad.
- **La calidad** (0-100): la mitad de lo limpia que fue la doma, +20 por una comida perfecta y más
  si la criatura era rara (Uncommon +5 … Nightmare +50). Notas: Crude, Fair (30), Good (50), Fine
  (70), Perfect (90). Da hasta **+15 % de daño**.
- **Los jefes nunca se doman.**

**¿No sabes qué come?** También te lo dice el **Beastkeeper**, el cocinero de bestias: llega a una casa libre en cuanto alguien
del mundo lleva el Alma de Invocador. Su **Field Guide** dice dónde vive cada criatura y todo lo que come (las que aún no
has visto salen en sombra; las de hardmode, al caer el Muro). Vende una red y una comida sencilla de cada tipo.

| Dieta | Comida |
|---|---|
| Carne | bichos atrapados con la red (Bunny, Bird, Squirrel, Frog, Mouse, Duck…) o pescado |
| Fruta o setas | las frutas (Apple, Banana…), Mushroom, Glowing Mushroom |
| Insectos | cebo: Worm, Firefly, Grasshopper, Lavafly… |
| Pescado | Bass y los demás peces |
| Manjar | cada criatura mitológica tiene el suyo, hecho en la olla (§10) |

## 5. El Establo y el silbato

**El Establo** es la pestaña **STABLE** del menú (P); también se abre con **clic derecho en el
silbato**. Guarda hasta **60** criaturas, una fila cada una:

- su **retrato** y su **nombre** (clic para escribir otro, hasta 16 letras), su especie y sus huecos;
- su **calidad** y su nota, su **nivel** con la barra de experiencia, su **vida** (con **FEED**) y
  su **daño**;
- **IN PACK / RESTING** (si el silbato la llama), **LEAD** (el líder) y **RELEASE** (soltarla para
  siempre; pide dos clics).

**El silbato** (Tamer's Whistle; 8 de madera en la mesa de trabajo) manda a casa a las que están
fuera y llama a tu **manada**: primero el líder, luego las demás de la más nueva a la más vieja,
las que quepan en tus huecos (**PACK** sale en rojo si no caben). Las que descansan o están
desmayadas no salen.

**El líder** es la primera que domas, hasta que eliges otra: es la que se transforma.

**Los niveles:** cada punto de daño que hace una criatura es un punto de experiencia, **con
cualquier Invocador**, también antes de tener subclase (muñecos, bichos y estatuas no cuentan). Del nivel L al L+1 hacen falta
100 × L × L. Cada especie tiene su **techo** (10 antes del Muro; 15, 20, 25 y 30 en hardmode) y en
él pega **un 15 % más**, repartido por los niveles. Un murciélago nunca pegará como un grifo: sigue
domando lo nuevo.

## 6. La vida y las curas

- Su vida sale de **tu vida máxima** según su tamaño: pequeña **40 %**, normal **70 %**, grande
  **120 %**, de leyenda (Hydra, Star Dragon) **160 %**, y **+3 % por nivel**.
- Los enemigos la hieren: un cuerpo con su daño, un disparo con el doble. La defensa de la criatura
  original quita la mitad de su valor. Tras cada golpe, **1 s** sin poder herirla.
- **A 0 se desmaya**: se va del combate y el silbato **no la llama** hasta que coma. Nunca se pierde.
- **Solo dos curas:**
  - **los látigos de domador**: curan a cada criatura tuya por la que pasa el latigazo, una vez
    por latigazo (Beast Whip **6 %**, Beastcaller **8 %**, Wildmend **10 %** de su vida; ×1,5 con
    Mending Lash y un 30 % más con el set Alphahide). A los enemigos les pegan menos;
  - **FEED** en el Establo: gasta una comida de su dieta, la deja **entera** y, si estaba
    desmayada, **la levanta**.
- Nada más: ni descansar ni el tiempo. Una criatura herida sigue herida.

> Pegada todo el rato a un jefe de su etapa, una criatura aguanta unos 12-22 s (en Expert, 5-9).
> Con un látigo de domador en la mano, en clásico la curas más rápido de lo que la hieren.

## 7. La FEROCIDAD

**Las cinco reglas:**

1. **Se llena con sangre**: **+4 por segundo** por cada enemigo que sangra por **tu** herida de
   bestia (3 a la vez como mucho: 12 por segundo; 4 con Deep Wounds).
2. **La herida la abren** los golpes de tus criaturas (3 s; cada golpe la alarga 1,5 s, hasta 8 s)
   y tus **látigos de combate** (Bloodfang, Feral, Savage, Alpha's). Los de domador, no.
3. **Cada presa que muere sangrando** da **+10** de golpe (15 con Feast of Prey; 5 más con el set
   Wildstalker).
4. Sin sangre, espera **5 s** y luego se vacía (de llena a vacía en 30 s).
5. **Golpear no la llena** y tenerla llena no da nada: **gastarla**, sí. Durante la forma no se
   llena.

> El equipo la llena más rápido: el Alpha's Fang (y cada pieza que lo lleva) un 30 %, el set
> Wildstalker un 25 %, Scent of Blood un 25 %. Contra un jefe solo sangra uno: sin equipo tarda 25 s;
> con el equipo de su etapa y la rama, de 10 a 17 s.

## 8. La Q — PRIMAL FORM

Con la barra llena, pulsa la Q:

- **Tu líder se transforma** (si no está fuera, la de más nivel). Si no tienes ninguna fuera, la
  Ferocidad no se gasta y un aviso te dice que toques el silbato.
- Dura **12 s**: crece un 50 %, se rodea de un aura de su color, le brillan los ojos y deja estela.
  **Pega 2,5 veces más**, se mueve un 40 % más rápido y recibe dos tercios de cada golpe.
  Transformarse **no cura**; si las transformadas se desmayan o vuelven al Establo, la forma acaba.
- **Ataca a la manera de su familia:**
  - **POUNCE** (las que caminan): cada poco salta hacia su presa y al caer suelta una onda.
  - **SWOOP** (las que vuelan): se lanza en línea recta atravesando a su presa. El Grifo acaba cada
    picado en **SKYFALL**, una onda más grande.
  - **VOLLEY** (el Avispón): cada disparo es un abanico de 5 aguijones.
  - **FRENZY** (el Tiburón): muerde el doble de seguido y sus heridas duran el doble.
  - Las mitológicas, además, disparan **un abanico**: 5 púas la Mantícora, un anillo de 8 llamas el Fénix,
    3 chorros de veneno la Hidra, 7 estrellas el Dragón. Las cinco **crecen hasta su
    tamaño salvaje**.
- La barra vuelve a 0. Al terminar, **la Q descansa 15 s**.
- **Cuantas menos se transforman, más fuerte cada una:** la líder sola ×1,8; dos (tras Plantera)
  ×1,4 cada una; toda la manada (tras Moon Lord) ×1,1 cada una. El equipo y la rama multiplican
  encima ("la forma pega un X % más").

## 9. Los 3 niveles de tu mecánica (crecen con el mundo)

| Nivel | Cuándo | Qué cambia |
|---|---|---|
| **AWAKENED** | Al despertar (el Muro) | Tu líder: 12 s, ×1,8. Descanso de 15 s. |
| **DEEPENED** | Al morir **Plantera** | **Dos criaturas** (la líder y la de más nivel), ×1,4 cada una, **14 s**. Descanso de **12 s**. La Ferocidad se llena un 20 % más rápido, baja un 15 % más lento y la forma pega un 10 % más. |
| **PERFECTED** | Al morir **Moon Lord** | **Toda la manada**, ×1,1 cada una, **16 s**. Descanso de **10 s**. La Ferocidad se llena un 40 % más rápido, baja un 30 % más lento y la forma pega un 20 % más. |

> 🔔 Al morir Plantera (y luego Moon Lord), unos dos segundos después se repite la ceremonia del
> Despertar con **YOUR MECHANIC DEEPENS** y lo que ganaste.

## 10. Las criaturas

**Daño**: el de una recién domada, antes de su calidad, su nivel y tus bonos. **Techo**: su nivel
máximo. Las de antes del Muro las doma cualquier Invocador; las de hardmode, solo el Beast Tamer. **Lección**: lo que pide el
Beastkeeper por enseñártela (de una a seis cacerías).

| Criatura | Dónde | Familia | Come | Huecos | Daño | Techo | Lo suyo | Lección |
|---|---|---|---|---|---|---|---|---|
| **Slime** | superficie | camina (salta) | fruta o setas | ½ | 4 | 10 | conserva su color | gratis |
| **Demon Eye** | superficie, de noche | vuela | carne | ½ | 4 | 10 | | 2 Lens |
| **Cave Bat** | cuevas | vuela | insectos | ½ | 4 | 10 | rapidísimo | 3 Cave Bat Wing |
| **Vulture** | desierto | vuela | carne | 1 | 9 | 10 | | 2 Vulture Feather |
| **Crab** | océano | camina | pescado | 1 | 9 | 10 | | 2 Crab Claw |
| **Wall Creeper** | nidos de araña | camina | insectos | 1 | 15 | 10 | envenena | 2 Wall Creeper Leg |
| **Antlion Charger** | desierto | camina | insectos | 1 | 15 | 10 | | 2 Antlion Mandible |
| **Snow Flinx** | nieve | camina | fruta o setas | ½ | 7 | 10 | | 4 Flinx Fur |
| **Ice Bat** | cuevas de hielo | vuela | insectos | ½ | 7 | 10 | enfría | 3 Ice Bat Fang |
| **Hornet** | jungla | dispara | fruta o setas | 1 | 21 | 10 | aguijones que envenenan | 3 Stinger |
| **Jungle Bat** | jungla | vuela | insectos | ½ | 7 | 10 | | 3 Jungle Bat Ear |
| **Shark** | océano | nada | pescado | 2 | 30 | 10 | +25 % en el agua; fuera, más lento | 3 Shark Fin |
| **Eater of Souls** | Corrupción | vuela | carne | 1 | 15 | 10 | | 2 Rotten Chunk |
| **Crimera** | Carmesí | vuela | carne | 1 | 15 | 10 | | 2 Vertebra |
| **Hellbat** | Inframundo | vuela | insectos (Lavafly) | ½ | 10 | 10 | quema | 3 Hellbat Claw |
| **Unicorn** | el Hallow | camina | fruta o setas | 1 | 32 | 15 | galopa | 3 Unicorn Horn |
| **Pigron** | cuevas de hielo contagiadas (Corrupción, Carmesí o Sagrado) | vuela | carne | 1 | 31 | 15 | | 2 Pigron Snout |
| **Basilisk** | desierto subterráneo | camina | carne | 1 | 33 | 15 | | 5 Sturdy Fossil |
| **Griffin** (nuevo) | el cielo del Hallow | vuela | su manjar | 2 | 63 | 15 | forma: SKYFALL | 3 Griffin Feather |
| **Manticore** (nueva) | desierto, tras un jefe mecánico | camina | su manjar | 2 | 68 | 20 | púas que envenenan | 3 Manticore Spine |
| **Phoenix** (nuevo) | Inframundo, tras un jefe mecánico | vuela | su manjar | 2 | 77 | 20 | quema; renace una vez cada vez que la llamas | 3 Phoenix Ember |
| **Hydra** (nueva, mini-jefe) | jungla, tras Plantera | camina | su manjar | 3 | 245 | 25 | escupe veneno | 3 Hydra Scale |
| **Star Dragon** (nuevo) | el espacio, tras Moon Lord | vuela | su manjar | 3 | 300 | 30 | aliento de estrellas | 3 Star Dragon Scale |

**Los manjares** se hacen en la olla (Cooking Pot): **Griffin's** (pescado cocinado, 6 polvo de
hada, 2 almas de vuelo), **Manticore's** (pescado, 4 mandíbulas de hormiga león, un alma de poder),
**Phoenix's** (3 Fireblossom, 2 barras infernales, un alma de terror), **Hydra's** (2 pescados, 2
barras de clorofita, 5 esporas de jungla) y **Star Dragon's** (pescado, 5 estrellas caídas, 2 barras
de luminita). Las mitológicas salvajes aparecen para todos y sueltan su material (Griffin Feather,
Manticore Spine, Phoenix Ember, Hydra Scale, Star Dragon Scale): con él se hace tu equipo.

**Cazar a las cinco grandes.** Salvajes son enormes, y pelean por turnos: rondan, **avisan**, atacan y descansan. El aviso es siempre
igual: se paran, rugen y les brilla el sitio de donde viene el golpe. Apártate entonces y pégales mientras descansan. Con poca vida
se cansan: babean, van más lentas y avisan más tiempo; es el momento del látigo. Solo hay una de cada a la vez.

| Bestia | Vida | Qué hace |
|---|---|---|
| **Griffin** | 1200 | se lanza en picado; a media vida, dos veces seguidas |
| **Manticore** | 2800 | púas de la cola (3; a media vida, 5) y, al turno siguiente, un salto |
| **Phoenix** | 1800 | un abanico de llamas; cada tercera vez cruza el cielo y las deja caer. Renace una vez |
| **Hydra** | 9000 | sus tres cabezas escupen una tras otra (a media vida, dos rondas); de cerca, embiste |
| **Star Dragon** | 18000 | un chorro de estrellas y, al turno siguiente, cae como un cometa (a media vida, dos) |

## 11. El árbol de pasivas (rama Beast)

Diecinueve nodos en cadena y la keystone. Cada uno da **un bono para cualquier Invocador** y **un
giro del domado, la vida o PRIMAL FORM para el Beast Tamer**. Los **huecos** de los nodos 3, 8, 13
y 18 son solo para el Beast Tamer:

| Nodo | Coste | Cualquier Invocador | El Beast Tamer |
|---|---|---|---|
| **Scent of Blood** | 1 | +4 % de daño de invocación | la Ferocidad se llena un 25 % más rápido |
| **Gentle Hand** | 1 | +6 % de velocidad de látigo | rindes al 30 % de vida, no al 20 % |
| **Growing Pack** | 2 | +4 % de daño de invocación | **+1 hueco** |
| **Mending Lash** | 2 | +10 % de alcance de látigo | tus látigos de domador curan ×1,5 |
| **Thick Hide** | 3 | +5 % de daño de invocación | tus criaturas tienen un 15 % más de vida |
| **Primal Might** | 3 | +25 % de empuje de invocación | la forma pega un 15 % más y empuja el doble |
| **Patient Hunter** | 3 | +1 hueco de centinela | rendida 45 s, no 30, y come el doble de rápido |
| **Den of Many** | 4 | +4 % de daño de invocación | **+1 hueco** |
| **Lingering Rage** | 4 | +20 de vida | la Ferocidad espera 10 s antes de bajar, y baja un 40 % más lento |
| **Feast of Prey** | 4 | +5 % de daño de invocación | una presa que muere sangrando da 15, no 10 |
| **Long Hunt** | 5 | +6 % de velocidad de látigo | la forma dura 3 s más |
| **Deep Wounds** | 5 | +5 de penetración de invocación | cuentan 4 enemigos sangrando a la vez, no 3 |
| **Great Pack** | 5 | +4 % de daño de invocación | **+1 hueco** |
| **Will to Live** | 6 | +6 de defensa | una vez por llamada, el golpe que la desmayaría la deja a 1 de vida |
| **Ironhide Form** | 6 | +5 % de daño de invocación | la forma recibe la mitad de cada golpe, no dos tercios |
| **Seasoned Pack** | 6 | +20 de vida | tus criaturas ganan experiencia un 50 % más rápido |
| **Swift Return** | 7 | +5 % de daño de invocación | la Q descansa 4 s menos tras la forma (nunca menos de 5 s) |
| **Boundless Pack** | 7 | +4 % de daño de invocación | **+1 hueco** |
| **Alpha's Call** | 7 | +20 de vida | se transforma una criatura más (dos antes de Plantera, tres antes de Moon Lord) |
| **WILD HUNT** (keystone) | 8 | — | durante la forma, las presas que mueren sangrando siguen llenando la Ferocidad; si está llena al acabar, la forma empieza otra vez sin descanso, **una vez** (la segunda acaba con su descanso) |

(Los nodos de antes —Wild Bond, Alpha Beast, Primal Instinct, Pack Leader, Savage Alpha, Feral
Roar, Bloodhound, Apex Predator— y la keystone Apex Alpha se retiraron en la 0.10: quien los tenía
recupera sus puntos.)

## 12. Stats — qué subir

**Afinidad Beast primero** (define la subclase). Después **Power** (+% a todo el daño: tus
criaturas también), **Vitality** (tu vida es la vida de tus criaturas: crecen con ella) y
**Agility** (moverte mientras tu manada pelea). **Precision no sirve: las invocaciones nunca hacen
crítico.** **Focus casi no sirve**: el silbato no gasta maná.

## 13. Armadura y accesorios

**Armaduras:** una escalera: cada set tuyo **se hace con el anterior**. Las piezas sirven a
cualquier Invocador; el bono de las tres, desde el segundo set, solo funciona siendo Beast Tamer.
Los seis de los metales del mod (Soulstone, Animite, Revenite, Wraithite, Aetherium y Nullsteel)
sirven a **cualquier clase**:

| Cuándo | Set | Defensa | Las piezas | Con las tres | De qué se hace |
|---|---|---|---|---|---|
| Desde el principio | **Soulstone** | 10 | +2% de crítico / +2% de daño / +5% de velocidad al moverte | +6% de daño para la clase de tu Alma | 33 Soulstone Bar |
| Desde el principio | **Animite** | 16 | +4% de crítico / +4% de daño / +8% de velocidad al moverte | +10% de daño para la clase de tu Alma y +2 de defensa | el set Soulstone + 27 Animite Bar |
| Bioma maligno, jungla e Inframundo | **Revenite** | 22 | +6% de crítico / +6% de daño / +10% de velocidad al moverte | +14% de daño y +5% de crítico para la clase de tu Alma, y +4 de defensa | el set Animite + 33 Revenite Bar |
| Bioma maligno, jungla e Inframundo | **Packmaster's** | 14 | +1 invocación / +10% de daño de invocación / +5% de daño de invocación y +8% de velocidad al moverte | +1 invocación, y las marcas de tu látigo muerden más | 36 Bee Wax + 20 Leather |
| Inicio del hardmode | **Wildstalker** | 22 | +1 invocación y +6% de daño de invocación / +1 invocación y +8% de daño de invocación / +6% de velocidad de látigo y +8% de velocidad al moverte | La Ferocidad sube un 25% más rápido, y cada presa que muere sangrando da 5 más | el set Packmaster's + 21 Leather + 20 Soul of Night + 7 Griffin Feather |
| Inicio del hardmode | **Wraithite** | 36 | +6% de crítico / +7% de daño / +3% de crítico y +10% de velocidad al moverte | +16% de daño para la clase de tu Alma y +4 de defensa | 48 Wraithite Bar |
| Inicio del hardmode | **Aetherium** | 46 | +8% de crítico / +9% de daño / +4% de daño y +12% de velocidad al moverte | +22% de daño y +6% de crítico para la clase de tu Alma, y +6 de defensa | el set Wraithite + 33 Aetherium Bar |
| Tras los jefes mecánicos | **Alphahide** | 34 | +1 invocación y +8% de daño de invocación / +1 invocación y +14% de daño de invocación / +10% de velocidad de látigo y +8% de velocidad al moverte | Tus criaturas tienen un 20% más de vida, y tus látigos de domador curan un 30% más | el set Wildstalker + 26 Chlorophyte Bar + 7 Manticore Spine |
| Tras los jefes mecánicos | **Nullsteel** | 58 | +10% de crítico / +12% de daño / +5% de daño y +14% de velocidad al moverte | +30% de daño y +10% de crítico para la clase de tu Alma, y +8 de defensa | el set Aetherium + 40 Nullsteel Bar |
| Tras Golem | **Primeval** | 37 | +1 invocación y +12% de daño de invocación / +1 invocación y +14% de daño de invocación / +8% de daño de invocación y +10% de velocidad al moverte | +2 huecos de invocación, y la PRIMAL FORM pega un 20% más y dura 2 s más | el set Alphahide + 14 Beetle Husk + 4 Hydra Scale + 20 Soul of Might |

**Accesorios — la familia de la Manada:** se funden, y la pieza fundida da lo de sus partes en **un
solo hueco** más su propio regalo (y no se lleva junto a lo que absorbió). La tabla acaba con los
que sirven a toda tu clase:

```
Alpha's Fang ─┬─ Beastlord's Collar ──┐
              └─ Primal Totem ────────┴─ Wildheart Mantle ─┐
Eternal Crown ─────────────────────────────────────────────┴─ Covenant of the Wild
```

| Accesorio | Qué hace | De qué se hace |
|---|---|---|
| **Alpha's Fang** | +5% de daño de invocación. Beast Tamer: la Ferocidad sube un 30% más rápido | 10 Leather + 6 Stinger + 3 Vine |
| **Beastlord's Collar** | +5% de daño de invocación y +1 invocación. Beast Tamer: la Ferocidad sube un 30% más rápido, y tus criaturas tienen un 10% más de vida | **Alpha's Fang** + 1 Summoner Emblem + 8 Soul of Night |
| **Primal Totem** | +5% de daño de invocación y +1 invocación. Beast Tamer: la Ferocidad sube un 30% más rápido, y la PRIMAL FORM pega un 10% más | **Alpha's Fang** + 4 Griffin Feather + 8 Soul of Light |
| **Wildheart Mantle** | +5% de daño de invocación y +2 invocaciones. Beast Tamer: la Ferocidad sube un 30% más rápido; tus criaturas tienen un 10% más de vida; la PRIMAL FORM pega un 10% más, y después la tecla descansa 2 s menos | **Beastlord's Collar** + **Primal Totem** + 10 Ectoplasm |
| **Covenant of the Wild** | +19% de daño de invocación y +4 invocaciones. Beast Tamer: la Ferocidad sube un 69% más rápido; tus criaturas tienen un 10% más de vida; la PRIMAL FORM pega un 22% más y dura 2 s más, y después la tecla descansa 2 s menos | **Wildheart Mantle** + **Eternal Crown** + 2 Star Dragon Scale + 8 Luminite Bar |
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

> El Beastlord's Collar y el Primal Totem se pueden llevar a la vez (dos huecos; así lo del Colmillo
> cuenta dos veces); el Wildheart Mantle los junta en uno y cuenta el Colmillo una vez. El Covenant of the Wild y el Covenant of the Host llevan la misma Corona:
> no se ponen juntos.

> **Cuántas invocaciones caben:** los accesorios de esta familia que dan invocaciones, y la Eternal
> Crown, se llevan con el Pygmy Necklace, pero no con el Soul of the Pack, el Necromantic Scroll ni
> el Papyrus Scarab: con clic derecho se cambia uno por el otro.

## 14. Los látigos

Dos familias. Los **de combate** abren la **herida de bestia** (la sangre que llena la Ferocidad) y
pegan entre 0,85 y 1 vez el látigo de vanilla de su etapa. Los **de domador** curan a tus criaturas
al pasar y pegan menos (0,70-0,85): curar es lo suyo. **En plena pelea eliges cuál llevas.**

(Los números, las recetas y lo que hace cada una salen del juego, de la 0.12. **Izquierdo** y
**derecho** son los clics; **mantén**, dejar el clic apretado.)

| Cuándo | Arma | Daño | Qué hace | Cómo se consigue |
|---|---|---|---|---|
| Desde el principio | **Tamer's Whistle** | — | **Izquierdo:** Llama a tu manada, el líder primero. **Derecho:** El Establo. HOLD: vienen a tu lado, sin daño durante 3 s | 8 Wood |
| Desde el principio | **Training Whip** | 8 | Solo la punta restalla: 160% ahí | 10 Wood |
| Desde el principio | **Leather Lash** | 15 | **Izquierdo:** Marca enemigos y debilita a las bestias por domar. **Derecho:** El lazo: arrastra a un enemigo pequeño hasta tus pies | **Training Whip** + 6 Leather + 6 Iron/Lead Bar |
| Bioma maligno, jungla e Inframundo | **Thorn Lash** | 23 | **Izquierdo:** Veneno; las púas que fallan echan raíz. **Derecho:** Una ráfaga de 5 púas venenosas | 1 Snapthorn + 4 Vine |
| Bioma maligno, jungla e Inframundo | **Revenite Lash** | 16 | Una cuerda a tu criatura más cercana, que vuela contra el enemigo | 13 Revenite Bar |
| Bioma maligno, jungla e Inframundo | **Bloodfang Whip** | 25 | Muerde al ir y desgarra al volver; los marcados sangran | **Leather Lash** + 8 Demonite/Crimtane Bar + 6 Shadow Scale/Tissue Sample |
| Bioma maligno, jungla e Inframundo | **Molten Lash** | 40 | **Izquierdo:** Prende a los marcados. **Mantén el izquierdo:** Un anillo de fuego que crece; suelta y azota | **Leather Lash** + 10 Hellstone Bar |
| Inicio del hardmode | **Beast Whip** | 30 | Cura a tus criaturas un 6%; dos de ellas saltan sobre el enemigo | Tu regalo al despertar |
| Inicio del hardmode | **Beastcaller Whip** | 32 | Cura un 8%. Hacia arriba, adelante o abajo: tres órdenes para la manada | **Leather Lash** + 1 Spinal Tap + 8 Mythril/Orichalcum Bar |
| Tras los jefes mecánicos | **Feral Lash** | 45 | Dos látigos; donde se cruzan, un corte del 35% más | **Bloodfang Whip** + 1 Durendal + 8 Soul of Might |
| Tras los jefes mecánicos | **Nullsteel Lash** | 40 | Su punta sale detrás del enemigo, hasta a 24 casillas, a través de los muros | **Revenite Lash** + 10 Nullsteel Bar |
| Tras Plantera | **Wildmend Lash** | 66 | Cura un 10% y abre flores que siguen curando | **Beastcaller Whip** + 14 Chlorophyte Bar + 2 Life Fruit + 4 Ectoplasm |
| Tras Plantera | **Savage Lash** | 80 | **Izquierdo:** Hace sangrar y envenena. **Mantén el izquierdo:** Se enrosca en el enemigo y aprieta | **Feral Lash** + 12 Chlorophyte Bar + 6 Ectoplasm |
| Tras el Moon Lord | **Alpha's Lash** | 110 | Un lobo fantasma: cada 3.er latigazo muerde al 140% y la manada salta | **Savage Lash** + 10 Luminite Bar + 6 Solar Fragment |

Los látigos de hardmode y el Beast Whip son solo del Beast Tamer.

## 15. 🔁 El bucle de combate

**El ritmo:** silbato → sale tu manada (el líder primero) → muerden y el enemigo sangra → la
Ferocidad sube (el látigo de combate mantiene la herida abierta) → **PRIMAL FORM** con **READY** →
**Q** → 12 s de forma → descanso → otra vez. **Cambia de látigo** según haga falta: de combate para
la sangre, de domador cuando tu manada está herida.

**Contra un jefe:** sangra uno solo, así que la barra tarda (de 10 a 17 s con equipo y la rama). Lleva un látigo de
domador a mano: un jefe desmaya a tus criaturas. La WILD HUNT no se repite aquí: durante la forma no
muere ninguna presa.

**Contra hordas:** sangran hasta tres a la vez (cuatro con Deep Wounds) y cada presa que cae llena
la barra de golpe. Con la WILD HUNT, la forma se repite una vez seguida.

## 16. Errores comunes

- ❌ **La Q no hace nada** → mira `Esc → Controles → Class Skill`. Si la barra no dice **READY**,
  aún no está llena; si dice **rest**, la Q descansa; si sale **"No creature is out"**, toca el
  silbato.
- ❌ **No consigo rendirla / el latigazo la mató** → no llevas su comida en la bolsa (sin ella,
  y con una de su especie ya en el Establo, el golpe puede matarla), no estaba por debajo del 20 %, es de hardmode y aún no eres Beast Tamer, o es un
  jefe.
- ❌ **La Ferocidad no sube** → nada sangra por tu herida: tus criaturas no están mordiendo, o solo
  llevas un látigo de domador (no abre herida).
- ❌ **Mis criaturas no suben de nivel** → solo suben con tu Alma de Invocador puesta; los muñecos
  y las estatuas no cuentan; o ya están en su techo.
- ❌ **El silbato no la llama** → está desmayada (**FEED** en el Establo), descansando (ponla **IN
  PACK**) o no cabe en tus huecos (**PACK** en rojo).
- ❌ **Busco mis seis bestias de antes** → se fueron en la 0.10: sus bastones son recuerdos y los
  nodos viejos devolvieron sus puntos.

---

## 17. Progresión por jefe — PRE-HARDMODE

> ⚠️ **Antes del Muro NO eres Beast Tamer**, pero **ya domas**: empieza la colección. Tu objetivo
> pre-HM: **subir afinidad Beast** (rama Beast del árbol) y llenar tu Establo.

| Jefe | Armas | Armadura | Accesorios | Cómo |
|---|---|---|---|---|
| **King Slime** | Tamer's Whistle, Leather Lash (15) | Soulstone (10) | Soul of the Pack, Hermes Boots, Cloud in a Bottle | Quédate en una plataforma y no le quites el látigo al Rey. **Doma:** Slime, Cave Bat, Demon Eye |
| **Eye of Cthulhu** | Leather Lash (15) | Animite (16) | Soul of the Pack, Band of Regeneration | Corre de lado por una plataforma larga y no le quites el látigo. **Doma:** Crab, Vulture, Snow Flinx |
| **Eater / Brain** | Thorn Lash (23), Leather Lash (15) | Animite (16) | Alpha's Fang, Band of Regeneration, Feral Claws (your whip) | Devorador: dale a cualquier segmento. Cerebro: primero los Creepers. **Doma:** Hornet, Shark, Wall Creeper |
| **Queen Bee** | Bloodfang Whip (25), Thorn Lash (23) | Revenite (22) | Alpha's Fang, Feral Claws (your whip) | Pelea a cielo abierto: limpia su colmena antes de despertarla. **Doma:** Eater of Souls or Crimera |
| **Skeletron** | Molten Lash (40), Bloodfang Whip (25) | Packmaster's (14) | Alpha's Fang, Pygmy Necklace (Witch Doctor) | Marca una mano, luego la otra, luego la cabeza. Acaba antes del amanecer. **Doma:** Hellbat (with a Lavafly) |
| **Deerclops** | Molten Lash (40), Bloodfang Whip (25) | Packmaster's (14) | Alpha's Fang, Pygmy Necklace, Bewitching Table | No corras lejos: lejos de todos no se le puede hacer daño |
| **Prototype-01** | Molten Lash (40), Bloodfang Whip (25) | Packmaster's (14) | Alpha's Fang, Pygmy Necklace, Lightning Boots | Copia TU clase. Sus ataques van en orden y luego descansa con el núcleo al aire: azótalo ahí |
| **Wall of Flesh** | Molten Lash (40), Bloodfang Whip (25) | Packmaster's (14) | Alpha's Fang, Whipclaw, Summoning Potion, Bewitching Table | Un puente largo por el Inframundo; no le quites el látigo a la boca |

**Cómo llamar a Prototype-01:** con el **Corrupted Soul Core**. Lo vende el Eterno por 3 de oro en
cuanto llevas un Alma de clase, o se fabrica en un yunque (2 Ancient Battery + 6 Energy Crystal + 10
Damaged Circuit). Es **cuatro jefes en uno**: toma la forma de TU Alma, así que a ti te sale con un
látigo y sus criaturas, como un Invocador. Sus ataques van siempre **en el mismo orden** y al final
descansa **con el núcleo al aire**: ese es tu momento.

**Lo que suelta:** Prototype Core, Soul Alloy, el Soulforged Sabre, el accesorio de su forma (para
ti, **Whipclaw**) y el **Prototype Learning Module**, que da **+5 % de experiencia para siempre**
(uno por personaje).

> ✨ **Al matar el Muro con nivel 20 te conviertes en Beast Tamer** y recibes el **Beast Whip**.
> Aquí empiezan la Ferocidad, PRIMAL FORM y los niveles de tus criaturas.

## 18. Progresión por jefe — HARDMODE

> Ahora SÍ eres Beast Tamer. Los desbloqueos de tu mecánica: **se transforman dos al matar
> Plantera**, **toda la manada al matar Moon Lord**. **Regla de oro:** doma lo nuevo de cada etapa;
> lo viejo se queda en su techo.

| Jefe | Armas | Armadura | Accesorios | Cómo |
|---|---|---|---|---|
| **Queen Slime** | Beast Whip (30), Beastcaller Whip (32) | Packmaster's (14) | Beastlord's Collar, Primal Totem, Wings, Summoner Emblem | Márcala a ella, no a sus slimes. A media vida vuela. **Doma:** Unicorn, Pigron, Basilisk |
| **The Twins** | Beastcaller Whip (32) | Wildstalker (22) | Beastlord's Collar, Primal Totem, Wings, Summoner Emblem | Marca a uno hasta que caiga, luego al otro. **Doma:** Griffin |
| **The Destroyer** | Beastcaller Whip (32) | Wildstalker (22) | Beastlord's Collar, Primal Totem, Wings, Pygmy Necklace | Marca cualquier segmento y quédate arriba. Sus sondas sueltan corazones. **Doma:** Manticore, Phoenix |
| **Skeletron Prime** | Feral Lash (45), Beastcaller Whip (32) | Wildstalker (22) | Beastlord's Collar, Primal Totem, Wings, Summoner Emblem | Marca la cabeza, no los brazos. Solo de noche |
| **Prototype-02** | Feral Lash (45), Nullsteel Lash (40) | Alphahide (34) | Beastlord's Collar, Primal Totem, Avenger Emblem | Se despierta con el Awakened Soul Core, cuando han caído los 3 jefes mecánicos |
| **Plantera** | Feral Lash (45), Nullsteel Lash (40) | Alphahide (34) | Beastlord's Collar, Primal Totem, Avenger Emblem, Charm of Myths | Cava una arena ancha en la jungla subterránea antes de romper el bulbo |
| **Golem** | Savage Lash (80), Wildmend Lash (66) | Alphahide (34) | Wildheart Mantle, Hercules Beetle, Pygmy Necklace | Casi no se mueve: tu manada trabaja y tú saltas sus puños. **Doma:** Hydra |
| **Duke Fishron / Empress of Light** | Savage Lash (80), Wildmend Lash (66) | Primeval (37) | Wildheart Mantle, Pygmy Necklace, Master Ninja Gear | Duque: en la playa, corre en círculos. Emperatriz: solo de noche |
| **Lunatic Cultist + Pillars** | Savage Lash (80), Wildmend Lash (66) | Primeval (37) | Wildheart Mantle, Pygmy Necklace, Celestial Shell | Nunca marques a sus copias. Luego los 4 Pilares: mata a sus ejércitos para bajar los escudos |
| **Moon Lord** | Savage Lash (80), Wildmend Lash (66) | Primeval (37) | Wildheart Mantle, Pygmy Necklace, Ankh Shield | Marca cada ojo mientras está abierto: las manos, la cabeza y luego el núcleo |
| **After the Moon Lord** | Alpha's Lash (110), Wildmend Lash (66) | Primeval (37) | Eternal Crown, Covenant of the Wild | La Luminite y los fragmentos de los Pilares hacen tus últimas piezas. **Doma:** Star Dragon |

**Cómo llamar a Prototype-02:** con el **Awakened Soul Core**. En hardmode lo vende el Eterno por 12
de oro, o se fabrica con 6 Prototype Core + 3 Soul of Might + 3 Soul of Sight + 3 Soul of Fright.
Suelta el Refined Prototype Core y el Soulforged Greatsaber.
