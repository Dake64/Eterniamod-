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
criaturas de antes del Muro y empezar tu colección (todavía no suben de nivel). Te conviertes al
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

**Los cinco pasos:**

1. **Lleva su comida** en la bolsa (la dieta de cada una, en §10). Sin ella, el latigazo es un
   golpe normal: puede matarla.
2. **Debilítala** por debajo del **20 %** de su vida (30 % con Gentle Hand).
3. **Dale con el látigo**: queda **RENDIDA**. Cae, brilla en dorado, no pelea, no puede morir, y le
   salen una **barra de domado** y una **línea de tiempo** (**30 s**; 45 con Patient Hunter).
4. **Dale de comer**: con su comida en la mano, **clic sobre ella** (a 15 casillas como mucho). Cada
   comida llena una parte de la barra en 1,5 s; las fuertes piden más (de 2 a 6 comidas).
5. Con la barra llena **es tuya** y entra en tu Establo. La primera vez recibes el **Tamer's
   Whistle**.

- **Si alguien la golpea** mientras está rendida (tú u otro jugador), la barra baja un 10 % y la
  doma sale peor. Si se acaba el tiempo, se levanta y vuelve a pelear.
- **La comida perfecta** (los bichos dorados, el Golden Delight, la Golden Carp) llena la barra
  ella sola y suma calidad.
- **La calidad** (0-100): la mitad de lo limpia que fue la doma, +20 por una comida perfecta y más
  si la criatura era rara (Uncommon +5 … Nightmare +50). Notas: Crude, Fair (30), Good (50), Fine
  (70), Perfect (90). Da hasta **+15 % de daño**.
- **Los jefes nunca se doman.**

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

**Los niveles:** cada punto de daño que hace una criatura es un punto de experiencia, **solo a tu
lado siendo Beast Tamer** (muñecos, bichos y estatuas no cuentan). Del nivel L al L+1 hacen falta
100 × L × L. Cada especie tiene su **techo** (10 antes del Muro; 15, 20, 25 y 30 en hardmode) y en
él pega **un 15 % más**, repartido por los niveles. Un murciélago nunca pegará como un grifo: sigue
domando lo nuevo.

## 6. La vida y las curas

- Su vida sale de **tu vida máxima** según su tamaño: pequeña **40 %**, normal **70 %**, grande
  **120 %**, y **+3 % por nivel**.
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
    3 chorros de veneno la Hidra, 7 estrellas el Dragón. Las cinco nuevas **cambian de dibujo**.
- La barra vuelve a 0. Al terminar, **la Q descansa 15 s**.
- **Cuantas menos se transforman, más fuerte cada una:** la líder sola ×2,5; dos (tras Plantera)
  ×1,8 cada una; toda la manada (tras Moon Lord) ×1,1 cada una. El equipo y la rama multiplican
  encima ("la forma pega un X % más").

## 9. Los 3 niveles de tu mecánica (crecen con el mundo)

| Nivel | Cuándo | Qué cambia |
|---|---|---|
| **AWAKENED** | Al despertar (el Muro) | Tu líder: 12 s, ×2,5. Descanso de 15 s. |
| **DEEPENED** | Al morir **Plantera** | **Dos criaturas** (la líder y la de más nivel), ×1,8 cada una, **14 s**. Descanso de **12 s**. La Ferocidad se llena un 20 % más rápido, baja un 15 % más lento y la forma pega un 10 % más. |
| **PERFECTED** | Al morir **Moon Lord** | **Toda la manada**, ×1,1 cada una, **16 s**. Descanso de **10 s**. La Ferocidad se llena un 40 % más rápido, baja un 30 % más lento y la forma pega un 20 % más. |

> 🔔 Al morir Plantera (y luego Moon Lord), unos dos segundos después se repite la ceremonia del
> Despertar con **YOUR MECHANIC DEEPENS** y lo que ganaste.

## 10. Las criaturas

**Daño**: el de una recién domada, antes de su calidad, su nivel y tus bonos. **Techo**: su nivel
máximo. Las de antes del Muro las doma cualquier Invocador; las de hardmode, solo el Beast Tamer.

| Criatura | Dónde | Familia | Come | Huecos | Daño | Techo | Lo suyo |
|---|---|---|---|---|---|---|---|
| **Slime** | superficie | camina (salta) | fruta o setas | ½ | 4 | 10 | conserva su color |
| **Demon Eye** | superficie, de noche | vuela | carne | ½ | 4 | 10 | |
| **Cave Bat** | cuevas | vuela | insectos | ½ | 4 | 10 | rapidísimo |
| **Vulture** | desierto | vuela | carne | 1 | 9 | 10 | |
| **Crab** | océano | camina | pescado | 1 | 9 | 10 | |
| **Wall Creeper** | nidos de araña | camina | insectos | 1 | 15 | 10 | envenena |
| **Antlion Charger** | desierto | camina | insectos | 1 | 15 | 10 | |
| **Snow Flinx** | nieve | camina | fruta o setas | ½ | 7 | 10 | |
| **Ice Bat** | cuevas de hielo | vuela | insectos | ½ | 7 | 10 | enfría |
| **Hornet** | jungla | dispara | fruta o setas | 1 | 21 | 10 | aguijones que envenenan |
| **Jungle Bat** | jungla | vuela | insectos | ½ | 7 | 10 | |
| **Shark** | océano | nada | pescado | 2 | 30 | 10 | +25 % en el agua; fuera, más lento |
| **Eater of Souls** | Corrupción | vuela | carne | 1 | 15 | 10 | |
| **Crimera** | Carmesí | vuela | carne | 1 | 15 | 10 | |
| **Hellbat** | Inframundo | vuela | insectos (Lavafly) | ½ | 10 | 10 | quema |
| **Unicorn** | el Hallow | camina | fruta o setas | 1 | 32 | 15 | galopa |
| **Pigron** | cuevas de hielo | vuela | carne | 1 | 31 | 15 | |
| **Basilisk** | desierto subterráneo | camina | carne | 1 | 33 | 15 | |
| **Griffin** (nuevo) | el cielo del Hallow | vuela | su manjar | 1 | 34 | 15 | forma: SKYFALL |
| **Manticore** (nueva) | desierto, tras un jefe mecánico | camina | su manjar | 1 | 36 | 20 | púas que envenenan |
| **Phoenix** (nuevo) | Inframundo, tras un jefe mecánico | vuela | su manjar | 1 | 40 | 20 | quema; renace una vez cada vez que la llamas |
| **Hydra** (nueva, mini-jefe) | jungla, tras Plantera | camina | su manjar | 2 | 170 | 25 | escupe veneno |
| **Star Dragon** (nuevo) | el espacio, tras Moon Lord | vuela | su manjar | 2 | 210 | 30 | aliento de estrellas |

**Los manjares** se hacen en la olla (Cooking Pot): **Griffin's** (pescado cocinado, 6 polvo de
hada, 2 almas de vuelo), **Manticore's** (pescado, 4 mandíbulas de hormiga león, un alma de poder),
**Phoenix's** (3 Fireblossom, 2 barras infernales, un alma de terror), **Hydra's** (2 pescados, 2
barras de clorofita, 5 esporas de jungla) y **Star Dragon's** (pescado, 5 estrellas caídas, 2 barras
de luminita). Las mitológicas salvajes aparecen para todos y sueltan su material (Griffin Feather,
Manticore Spine, Phoenix Ember, Hydra Scale, Star Dragon Scale): con él se hace tu equipo.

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

**Armaduras:** una escalera, cada peldaño una parte del oficio (el bono de set solo funciona siendo
Beast Tamer; las piezas dan huecos y daño a cualquier Invocador):

| Set | Etapa | Piezas | Bono de set |
|---|---|---|---|
| **Wildstalker** (capucha de lobo) | Cuero + Almas de la Noche + plumas de grifo (inicio de hardmode) | +2 huecos, +14 % de daño, +6 % de velocidad de látigo, +8 % de movimiento | **LA SANGRE:** la Ferocidad se llena un 25 % más rápido y cada presa que muere sangrando da 5 más |
| **Alphahide** | Clorofita + púas de mantícora (tras los mecánicos) | +2 huecos, +22 % de daño, +10 % de velocidad de látigo, +8 % de movimiento | **LA MANADA:** tus criaturas tienen un 20 % más de vida y tus látigos de domador curan un 30 % más |
| **Primeval** (cráneo con cornamenta) | Caparazón de escarabajo + escamas de hidra + Almas de Poder (tras Golem) | +2 huecos, +34 % de daño, +10 % de movimiento | **LA FORMA:** +2 huecos, y PRIMAL FORM pega un 20 % más y dura 2 s más |

**Accesorios — la familia de la Manada:** se funden, y la pieza fundida da lo de sus partes en
**un solo hueco** más su propio regalo (y no se lleva junto a lo que absorbió):

```
Alpha's Fang ─┬─ Beastlord's Collar ──┐
              └─ Primal Totem ────────┴─ Wildheart Mantle ─┐
Eternal Crown ─────────────────────────────────────────────┴─ Covenant of the Wild
```

| Accesorio | Receta | Cualquier Invocador | El Beast Tamer |
|---|---|---|---|
| **Alpha's Fang** | 10 de cuero + 6 aguijones + 3 lianas, yunque (antes del Muro) | +5 % de daño | la Ferocidad un 30 % más rápida |
| **Beastlord's Collar** | Fang + Emblema de Invocador + 8 Almas de la Noche | +1 hueco, +5 % | lo del Fang y tus criaturas un 10 % más de vida |
| **Primal Totem** | Fang + 4 plumas de grifo + 8 Almas de Luz | +1 hueco, +5 % | lo del Fang y la forma pega un 10 % más |
| **Wildheart Mantle** | Collar + Totem + 10 de ectoplasma (tras Plantera) | +2 huecos, +5 % | todo lo anterior y la Q descansa 2 s menos (nunca menos de 5 s) |
| **Eternal Crown** | Alma de la Manada + Emblema del Vengador + 12 de luminita | +2 huecos, +14 % | la Ferocidad un 30 % más rápida y la forma un 12 % más (y lo suyo para el Advanced Summoner y el Tech Summoner) |
| **Covenant of the Wild** | Mantle + Eternal Crown + 2 escamas de Dragón Estelar + 8 de luminita | +4 huecos, +19 % | todo lo anterior (la Ferocidad un 69 % más rápida, la forma un 22 % más) y la forma dura 2 s más |

> El Beastlord's Collar y el Primal Totem se pueden llevar a la vez (dos huecos; así lo del Colmillo
> cuenta dos veces); el Wildheart Mantle los junta en uno y cuenta el Colmillo una vez. El Covenant of the Wild y el Covenant of the Host llevan la misma Corona:
> no se ponen juntos.

## 14. Los látigos

Dos familias. Los **de combate** abren la **herida de bestia** (la sangre que llena la Ferocidad) y
pegan entre 0,85 y 1 vez el látigo de vanilla de su etapa. Los **de domador** curan a tus criaturas
al pasar y pegan menos (0,70-0,85): curar es lo suyo. **En plena pelea eliges cuál llevas.**

| Látigo | Familia | Daño / ticks | Receta (etapa) | Lo suyo |
|---|---|---|---|---|
| **Beast Whip** | domador | 30 / 26 | al promover | cura un 6 %; +12 al blanco |
| **Bloodfang Whip** | combate | 31 / 25 | 10 barras de demonita o carmesí + 6 escamas, yunque (antes del Muro; cualquier Invocador) | abre la herida 5 s; +7 al blanco |
| **Beastcaller Whip** | domador | 32 / 26 | 8 barras de mitrilo u oricalco + 6 de cuero (inicio de hardmode) | cura un 8 %; +12 al blanco |
| **Feral Lash** | combate | 45 / 24 | 12 barras sagradas + 8 Almas de Poder (tras los mecánicos) | abre la herida 6 s; +16 al blanco |
| **Savage Lash** | combate | 80 / 22 | 16 de clorofita + 6 de ectoplasma (tras Plantera) | abre la herida 7 s y envenena; +20 al blanco |
| **Wildmend Lash** | domador | 66 / 24 | 14 de clorofita + 2 Life Fruit + 4 de ectoplasma (tras Plantera) | cura un 10 %; +8 al blanco |
| **Alpha's Lash** | combate | 110 / 20 | 12 de luminita + 6 fragmentos solares (tras Moon Lord) | abre la herida 8 s; +26 al blanco |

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
- ❌ **No consigo rendirla / el latigazo la mató** → no llevas su comida en la bolsa (el latigazo fue
  un golpe normal), no estaba por debajo del 20 %, es de hardmode y aún no eres Beast Tamer, o es un
  jefe.
- ❌ **La Ferocidad no sube** → nada sangra por tu herida: tus criaturas no están mordiendo, o solo
  llevas un látigo de domador (no abre herida).
- ❌ **Mis criaturas no suben de nivel** → solo suben a tu lado siendo Beast Tamer (antes de
  promover, no); los muñecos y las estatuas no cuentan; o ya están en su techo.
- ❌ **El silbato no la llama** → está desmayada (**FEED** en el Establo), descansando (ponla **IN
  PACK**) o no cabe en tus huecos (**PACK** en rojo).
- ❌ **Busco mis seis bestias de antes** → se fueron en la 0.10: sus bastones son recuerdos y los
  nodos viejos devolvieron sus puntos.

---

## 17. Progresión por jefe — PRE-HARDMODE

> ⚠️ **Antes del Muro NO eres Beast Tamer**, pero **ya domas**: empieza la colección. Tu objetivo
> pre-HM: **subir afinidad Beast** (rama Beast del árbol) y llenar tu Establo.

| Etapa | Qué hacer |
|---|---|
| **El inicio** | Un látigo cualquiera y su comida: doma un **Slime** (fruta) o un **Demon Eye** (carne: un conejo con la red). Fabrica el **Tamer's Whistle** (8 de madera) |
| **Las cuevas y los biomas** | **Wall Creeper**, **Antlion Charger**, **Snow Flinx**, **Ice Bat**, **Hornet**, **Jungle Bat**, **Shark**, **Crab** (lleva cebo, fruta y pescado) |
| **La jungla** | **Alpha's Fang** (cuero, aguijones, lianas) |
| **Eater of Worlds / Brain of Cthulhu** | **Bloodfang Whip** (barras del mal + escamas); **Eater of Souls** o **Crimera** |
| **El Inframundo** | **Hellbat** (con Lavafly) |
| **Wall of Flesh** | Con nivel 20 y la afinidad Beast por delante |

> ✨ **Al matar el Muro con nivel 20 te conviertes en Beast Tamer** y recibes el **Beast Whip**.
> Aquí empiezan la Ferocidad, PRIMAL FORM y los niveles de tus criaturas.

## 18. Progresión por jefe — HARDMODE

> Ahora SÍ eres Beast Tamer. Los desbloqueos de tu mecánica: **se transforman dos al matar
> Plantera**, **toda la manada al matar Moon Lord**. **Regla de oro:** doma lo nuevo de cada etapa;
> lo viejo se queda en su techo.

| Jefe | Criaturas | Látigos | Armadura | Accesorios |
|---|---|---|---|---|
| **Queen Slime / Los Gemelos** | Unicorn, Pigron, Basilisk, **Griffin** | Bloodfang + **Beastcaller** | **Wildstalker** | Fang → **Collar** + **Totem** |
| **The Destroyer / Skeletron Prime** | **Manticore** y **Phoenix** (salen tras el primer mecánico) | **Feral Lash** + Beastcaller | Wildstalker → **Alphahide** | Collar + Totem |
| **Prototype-02** (jefe del mod) | Manticore, Phoenix | Feral + Beastcaller | Alphahide | Collar + Totem |
| **Plantera** 🔓 se transforman dos | **Hydra** (mini-jefe de la jungla) | **Savage** + **Wildmend** | Alphahide | **Wildheart Mantle** |
| **Golem** | Hydra | Savage + Wildmend | Alphahide → **Primeval** | Wildheart Mantle |
| **Duke Fishron / Empress of Light / Lunatic Cultist** | Hydra | Savage + Wildmend | Primeval | Wildheart Mantle |
| **Moon Lord** 🔓 toda la manada | → **Star Dragon** | **Alpha's Lash** + Wildmend | Primeval | Mantle + **Eternal Crown** → **Covenant of the Wild** |

**Cómo invocar a Prototype-02:** el **Awakened Soul Core** — 6 Prototype Core (de Prototype-01) +
3 Almas de Poder + 3 de Vista + 3 de Miedo, en un yunque de Mithril/Oricalco.
