# Guía del Peleador (Fighter) — Guerrero de Combo

> Estado al 17-09-2026: **subclase terminada**, la segunda del mod tras el Espadachín. El dueño la
> jugó y la afinó en vivo durante el día (las Puertas, el drenaje, los sets, el panel de stats):
> "yo creo que así está bien ya, el peleador ya es clase jugable". Los números son los de esa
> sesión; el balance fino contra cada jefe sigue abierto a lo que se vea jugando. El 03‑10‑2026
> las Puertas se balancearon en peleas simuladas (§2, «El balance»).

## 1. Qué eres

El Peleador pega **a puñetazos**: cada arma de puño lanza un golpe corto que **construye Combo**.
El Combo es un contador (base 20, ventana 2,5 s) que se **desvanece si dejas de pegar** — y cada
vez más rápido: medio segundo de gracia y luego la barra se vacía acelerando, así que sin pegar
una ventana de 2,5 s se va en ~1,4 s (con Adrenaline Rush, ~1,8 s). El árbol podrá frenar esa
bajada en el futuro. Y se **parte por la mitad si te pegan**. La subclase convierte ese contador
en daño, velocidad y movimiento, y lo **gasta** en abrir una Puerta.

- **Pre-hardmode** cualquier Guerrero con puños construye Combo, **y la rama de Combo ya funciona**
  desde el primer punto (daño, velocidad y movimiento por punto, tope, ventana, conservación): los
  puntos que metes para volverte Peleador pagan desde el día uno, como los de Sangrado. La
  subclase existe desde el Muro de Carne y el nivel 20 (afinidad dominante: **Combo**) y añade el **Remate** y
  la cadena que aprende a aguantar.
- **Distancia manda:** el puñetazo hace el 100 % a bocajarro (**≤ 10 bloques**), 80 % cerca
  (≤ 20), 65 % a media distancia (≤ 35) y 50 % más lejos. Pegar **cerca** es el estilo.
- **Cada puño lanza SU puñetazo y tiene SU firma:** el proyectil es la mano del arma que llevas
  (vendas, barra de nudillos, garra, guante de boxeo, cristal...) y deja el rastro de su firma;
  la firma es la única cosa que solo ese puño hace (§5). Ninguna toca el Combo.
- **Tecla de habilidad (Q por defecto):** el **Remate**.

## 2. El Remate: las Puertas

Como Rock Lee: **llega al tope de tu Combo — el que sea — y pulsa Q para sacrificar toda la
cadena y abrir la primera Puerta.** Dentro de la Puerta **cada puñetazo construye +1 Combo
extra**, así que vuelves a llenar la cadena rápido; **llega al tope otra vez y sacrifícala otra
vez: se abre la SIGUIENTE Puerta encima de la primera, que se conserva.** Y otra vez la
siguiente. Las Puertas se abren una tras otra, cada una suma su efecto a las anteriores, y todas
se cierran juntas cuando se acaba el reloj que fijó el primer sacrificio (cada Puerta encima le
suma un segundo). El bucle: subir al
tope → sacrificar → pegar como loco → subir al tope → la siguiente Puerta → … Sacrificar la cadena
no es un empate: con las Puertas abiertas eres más fuerte de lo que serías sosteniéndola, y la
recuperas dentro.

- **Cuándo:** solo al **tope** (`MAX` en el lector). Con menos, la tecla dice `COMBO 14/20` y no
  gasta nada. El tope es el que tengas (20 base, 30 con Unbroken Chain, más con sets y
  accesorios): un tope más alto sacrifica más y da más fuerza, pero **ninguna Puerta exige un
  número**.
- **Fuerza:** dos partes que se suman. Por cada punto sacrificado **en la cadena de Puertas**
  (se acumulan): +1 % daño melee, +0,5 % velocidad de ataque, +0,5 % movimiento, hasta 40
  acumulados. **Y un escalón por cada Puerta abierta: +5 % daño, +5 % velocidad, +5 %
  movimiento.** Con tope 20: la primera Puerta ya son **+25 % daño, +15 % velocidad, +15 %
  movimiento**; la tercera con 40 acumulados, **+55 / +35 / +35**. **Y crecen con el mundo:** el
  daño y la velocidad de las Puertas suben un 25 % tras Plantera y un 75 % tras Moon Lord (la
  quinta con 40 acumulados: **+114 % daño, +79 % velocidad**). El lector te lo enseña en números
  debajo del reloj (`+25% DMG  +15% SPD`). (Hasta el 03‑10‑2026 eran +1,5 / +1 / +1 por punto y
  +10 / +8 / +8 por Puerta, sin crecer con el mundo: ver «El balance» abajo.)
- **Te transformas:** el cuerpo enseña las Puertas — una sombra tenue con la primera, estelas al
  moverte con la segunda, el contorno pulsante con la tercera, los fantasmas del dash con la
  cuarta y el brillo prohibido con la quinta — y una llama del color de la Puerta sale del cuerpo
  (una lengua más por Puerta). **Y el puñetazo crece:** un 12 % más grande (sprite y caja de
  golpe) y un 6 % más rápido por Puerta, con estela del color de la Puerta; desde la tercera,
  cada golpe retumba (sonido grave y sacudida de cámara).
- **Tiempo:** el **primer** sacrificio fija el reloj a **3 s + 0,1 s por punto** (5 s con 20, 6 s
  con 30, 7 s con 40), y **cada Puerta que abres encima le suma 1 s**. Para subir tienes que volver
  al tope dentro de ese tiempo: con Breath (+1 por golpe) son unos diez puñetazos.
- **En la última Puerta del mundo** (la 3.ª al despertar, la 4.ª tras Plantera, la 5.ª tras Moon
  Lord) un sacrificio más **la aviva** (`BURNS ON`): suma fuerza (hasta los 40 acumulados) y lanza
  el Gancho, **pero no tiempo**. Con la fuerza ya al tope, avivarla solo cambia tu cadena por el
  Gancho: muchas veces vale más sostener la cadena.
- **Descanso:** cuando se cierran, **10 s** antes de poder empezar otra cadena (8 s con Ring
  General); la etiqueta del lector los cuenta (`REST 7s`). **Con Puertas abiertas la tecla nunca
  está en descanso**: el siguiente sacrificio es el objetivo.
- **Cómo se extienden:** del árbol, **Open Stance** (el reloj +25 %) e **Inner Gate** (+25 % de
  fuerza), más Relentless (cada sacrificio deja 10), Second Wind (cada sacrificio cura) y Ring
  General; de la armadura, **Titanfist** (el reloj +25 % y la fuerza +25 %). Se multiplican: con
  los dos, un primer sacrificio de 20 fija ≈ 7,8 s y cada Puerta encima suma ≈ 1,6 s.
- **El Gancho es el golpe de apertura de cada sacrificio:** lanzas un **puño enorme hacia el
  cursor** hasta 14 bloques; el primer enemigo que toca recibe **30 + 10 × Combo sacrificado** y
  sale lanzado por los aires (los jefes no se mueven, pero cobran); lo que esté a 4 bloques del
  impacto recibe la mitad. Si no hay nadie delante, la Puerta se abre igual: el estado es el
  premio, el Gancho la propina.

Las Puertas, en el orden en que se abren; cada una lleva las de abajo:

| Puerta | Sacrificio | Lo que añade | Desde |
|---|---|---|---|
| **1 · Puerta del Aliento** (Gate of Breath) | 1.º | El estado en sí; cada puñetazo construye +1 Combo más | Muro de Carne |
| **2 · Puerta del Pulso** (Gate of Pulse) | 2.º | **Cada puñetazo pulsa**: todo lo que esté a 3 bloques del enemigo golpeado recibe la mitad del golpe | Muro de Carne |
| **3 · Puerta de la Sangre** (Gate of Blood) | 3.º | Cada puñetazo **cura el 1,5 %** de su daño (mínimo 1) | Muro de Carne |
| **4 · Puerta del Hueso** (Gate of Bone) | 4.º | **Sin retroceso y ningún debuff te toca** (los que tenías se sacuden al abrirla; las penalizaciones del Alma, las enfermedades de poción/maná/Rod y las mecánicas de jefe no cuentan) | **Plantera** (Profunda) |
| **5 · Puerta del Ocaso** (Gate of Dusk) | 5.º | Al cerrarse **lanza otro Gancho** al enemigo más cercano con la cadena que reconstruiste — sin gastarla | **Moon Lord** (Perfecta) |

**Cómo evoluciona:** al despertar tienes tres Puertas (Aliento, Pulso, Sangre). **Plantera** abre
la cuarta, el Hueso — y además la cadena se parte a la mitad en vez de perderse, +3 de tope y +1 s
de ventana. **Moon Lord** abre la quinta, el Ocaso — y la cadena se queda en dos tercios, el tope
no consume ventana, +6 de tope y +2 s. El Eternal te dice cuál es la siguiente Puerta al leer tu
alma.

**El balance (03‑10‑2026).** Un jugador mató a Skeletron Prime en Modo Maestro en unos treinta
segundos con los Hallowed Knuckles. La simulación (`tools/sim_fighter_gates.ps1`, como las del
Maldito, el Elementalista y el Arquero) lo confirmó: cada sacrificio volvía a fijar el reloj —
también el de avivar la última Puerta —, el Aliento rellena la cadena en dos segundos y el descanso
era de 1,5 s, así que las Puertas no se cerraban nunca (abiertas el 94‑99 % de la pelea) y daban
**+83 % a +136 %** en cada etapa, el doble que el Estallido, la infusión y la caza. Ahora son una
ventana: el primer sacrificio fija el reloj, cada Puerta encima suma un segundo, descansan 10 s, su
fuerza es menor y crece con el mundo y con el Titanfist. Resultado: **+24 % al empezar el
hardmode, +28 % tras los mecánicos, +47 % tras Plantera, +57 % en la pelea con Moon Lord y +96 %
después** (Puertas abiertas el 45‑72 % de la pelea). Y el estallido de los Hallowed Knuckles ya no
golpea al enemigo del puñetazo (le pegaba dos veces).

**Ninguna Puerta repite el árbol** (revisado el 17‑09‑2026): el Pulso era "recibir un golpe no parte
la cadena" — eso es Thousand Cuts, que todo Peleador profundo tiene — y el Hueso daba reducción de
daño, que ya dan Rope-a-Dope y la keystone. Lo que da una Puerta es de otra clase: el pulso en
área, el robo de vida, el cuerpo que no cede, el Gancho de cierre. El Aliento (+1 Combo por
puñetazo) es el combustible de la escalera, no un bono: los nodos de Combo del árbol son
condicionales (crítico, bocajarro, tercer golpe, tras un golpe) y se suman a él.

**La apertura crece con la Puerta.** Abrir una Puerta es una ceremonia, y cada número suyo
depende de cuál abres: anillos de polvo alrededor tuyo (uno por Puerta, cada vez más anchos y
rápidos), un lavado del color de la Puerta en toda la pantalla (más hondo por Puerta), un golpe
de cámara (más fuerte y más largo), y el numeral y el nombre de la Puerta sobre ti, subiendo y
brillando (más grande y con más brillo por Puerta), con el Combo que costó debajo. Desde la
tercera sube además un pilar de chispas; el sonido se hace más grave por Puerta y desde la cuarta
ruge; la quinta abre con un destello blanco. La primera es un parpadeo y un empujón (medio
segundo); la quinta, un incendio (1,2 s) — y como se abren una tras otra, la ceremonia sube sola.

En pantalla: el número y el aura cambian al color de la Puerta (naranja, brasa, carmesí, hueso,
oro), sale su nombre y debajo del medidor de la ventana aparece un segundo medidor con el tiempo
que le queda. Al tope, la etiqueta dice qué hará la tecla: `GATE READY` (la primera), `NEXT GATE`
(la siguiente) o `BURN ON` (avivar la última); mientras descansan, cuenta el descanso
(`REST 7s`). Si la tecla falla, lo dice en grande:

| Texto | Motivo |
|---|---|
| `COMBO 14/20` | no estás al tope |
| `ON COOLDOWN` | menos de 10 s desde que se cerraron las Puertas (8 con Ring General) |
| `GATE OF PULSE - x20!` | abriste la segunda Puerta sacrificando 20 |
| `GATE OF BLOOD BURNS ON - x20!` | avivaste la última Puerta del mundo |

## 3. Los 3 niveles de tu mecánica (crecen con el mundo)

| Nivel | Se desbloquea | Qué cambia |
|---|---|---|
| **Despierta** | Muro de Carne | Tres Puertas (Aliento, Pulso, Sangre). La cadena se pierde entera cuando se acaba la ventana |
| **Profunda** | Plantera | **Se abre la Puerta del Hueso** (4.º sacrificio: sin retroceso y sin debuffs). **Las Puertas arden un 25 % más** (daño y velocidad). La ventana solo **parte la cadena por la mitad**; +3 de tope y +1 s de ventana |
| **Perfecta** | Moon Lord | **Se abre la Puerta del Ocaso** (5.º sacrificio: al cerrarse lanza otro Gancho). **Las Puertas arden un 75 % más que al despertar.** Se queda en dos tercios, **y al tope la ventana no corre**; +6 de tope y +2 s |

Al morir Plantera y Moon Lord verás el banner **YOUR MECHANIC DEEPENS** con la lección de tu
subclase.

## 4. El árbol de pasivas (rama de Combo)

Súbela en orden. Los ocho primeros (1‑1‑2‑2‑3‑3‑3‑4):

- **Combo Instinct** y **Limit Breaker** (+1 % daño melee por punto cada uno): tu daño. Es un
  stat de daño melee: abre el inventario con la cadena arriba y verás subir el daño del puño.
- **Adrenaline Rush** (+1,5 s de ventana), **Flow State** (+0,6 % velocidad por punto), **Perfect
  Rhythm** (+0,5 % movimiento por punto).
- **Rapid Blows** (críticos y bocajarro dan +1 Combo), **Unbroken Chain** (+10 de tope),
  **Thousand Cuts** (no pierdes Combo al recibir daño).

Los once profundos (13‑09‑2026; reajustados el 17‑09‑2026 tras las Puertas), costes
4‑4‑5‑5‑5‑6‑6‑6‑6‑7‑7:

| Nodo | Coste | Qué hace |
|---|---|---|
| **Counterpunch** | 4 | El primer puñetazo tras recibir un golpe da +3 Combo |
| **Follow-Through** | 4 | El Gancho vuela un 50 % más lejos y confunde 2 s al que lanza (jefes exentos) |
| **Second Wind** | 5 | Abrir una Puerta cura 1 % de vida máxima por cada 10 de Combo gastado (máx. 5 %) |
| **Sure Footing** | 5 | +1 s de ventana, y la ventana se desangra un 30 % más despacio cuando dejas de pegar |
| **Open Stance** | 5 | **Las Puertas duran un 25 % más** |
| **Relentless** | 6 | Abrir una Puerta deja 10 de Combo en vez de gastarlo todo |
| **Rope-a-Dope** | 6 | +8 % reducción de daño por encima de medio Combo |
| **One-Two** | 6 | Cada tercer puñetazo seguido al mismo enemigo da +1 Combo |
| **Inner Gate** | 6 | **Las Puertas son un 25 % más fuertes** (daño, velocidad de ataque y movimiento) |
| **Bare-Knuckle** | 7 | Los puñetazos a bocajarro dan +1 Combo más |
| **Ring General** | 7 | El descanso entre Puertas es dos segundos más corto (8 s en vez de 10) |

Qué cambió el 17‑09‑2026 y por qué: la rama tiene veinte nodos como todas (es la forma del
árbol), así que los nodos de Puerta ocupan los sitios que las Puertas habían dejado flojos.
**Knockout** se fundió en Follow-Through (el Gancho ya es el golpe de apertura, no el premio);
**Haymaker** se retiró (premiaba *sostener* la cadena al tope, con el mismo disparador y número
de la keystone, cuando una Puerta te pide *gastarla*); y la mitad de Sure Footing sobre el golpe
recibido era código muerto (requiere Thousand Cuts, que ya conserva toda la cadena), así que
ahora frena el drenaje, como se prometió al acelerarlo.

**Keystone — Perpetual Motion (8):** al tope de Combo, +15 % daño melee, +10 % velocidad y +8 %
reducción de daño. La rama completa cuesta 88 puntos: sobra a propósito.

## 5. Puños por etapa

Cada puño tiene **una firma**: la única cosa que solo él hace. Ninguna toca el Combo (eso lo hace la
subclase) y ninguna repite la de otro puño. El puñetazo que lanzas es **la mano de ese puño**
(cada una con su forma) y deja el rastro de su firma.

(Los números, las recetas y lo que hace cada una salen del juego, de la 0.12. **Izquierdo** y
**derecho** son los clics; **mantén**, dejar el clic apretado.)

| Cuándo | Arma | Daño | Qué hace | Cómo se consigue |
|---|---|---|---|---|
| Desde el principio | **Padded Fists** | 8 | Puño, codo y rodillazo; cada tercer golpe regala uno más | 12 Wood |
| Desde el principio | **Iron Knuckles** | 11 | **Izquierdo:** El golpe atraviesa a un enemigo y le da al de atrás. **Mantén el izquierdo** quieto: hasta 3 respiraciones y un golpe enorme | **Padded Fists** + 8 Iron/Lead Bar |
| Desde el principio | **Prospector's Gauntlets** | 15 | **Izquierdo:** Los enemigos sueltan más monedas. **Derecho:** Lanza una moneda; golpea cerca y el golpe salta de moneda en moneda | Cofres bajo tierra, o cae de Undead Miner (12.5%) |
| Bioma maligno, jungla e Inframundo | **Thornfist Gauntlets** | 17 | **Izquierdo:** Veneno; cada cuarto golpe a un envenenado suelta esporas. **Derecho:** Salta sobre un enemigo y trépalo | 1 Thorn Chakram + 2 Vine, o cae de Queen Bee (33.3%) |
| Bioma maligno, jungla e Inframundo | **Molten Knuckles** | 20 | **Izquierdo:** Fuego; pegarle a uno que arde calienta los nudillos. **Mantén el izquierdo** para una lluvia de golpes; suelta para el gancho | **Iron Knuckles** + 10 Hellstone Bar |
| Bioma maligno, jungla e Inframundo | **Bloodfeast Gauntlets** | 24 | **Izquierdo:** Algunos golpes beben vida; por debajo de media vida, todos. **Derecho:** Agarra a un enemigo, muérdelo y lánzalo | Cae de Eater / Brain (50%) |
| Inicio del hardmode | **Training Gauntlet** | 34 | **Izquierdo:** Cada golpe te acelera. **Derecho:** Retrocedes sin que te toquen; el siguiente golpe es un contraataque | Tu regalo al despertar (el Eterno también vende uno) |
| Inicio del hardmode | **Mythril Brawlers** | 42 | **Izquierdo:** Escarcha, y carámbanos que caen sobre los congelados. **Derecho:** Golpea el suelo: una hilera de hielo avanza | **Molten Knuckles** + 10 Mythril/Orichalcum Bar |
| Tras los jefes mecánicos | **Hallowed Knuckles** | 54 | Los críticos estallan en luz; haz clic cuando el puño brilla y sale un destello exacto | **Mythril Brawlers** + 1 Pwnhammer + 10 Hallowed Bar |
| Tras Plantera | **Nightfall Gauntlets** | 64 | Ichor; tu sombra se pone detrás del enemigo y repite cada golpe | **Hallowed Knuckles** + 1 Broken Hero Sword + 6 Hallowed Bar, o cae de Mothron (25%) |
| Tras Plantera | **Plaguebringer Fists** | 78 | Ponzoña; toca cinco puntos y la figura estalla al 390% | **Thornfist Gauntlets** + 1 Chlorophyte Warhammer + 6 Beetle Husk, o cae de Plantera (33.3%) |
| Tras el Moon Lord | **Luminite Knuckles** | 98 | **Izquierdo:** El golpe atrae a los enemigos. **Derecho:** El golpe empuja: haz los dos a uno y chocan | **Nightfall Gauntlets** + 1 Solar Eruption + 10 Luminite Bar |
| Tras el Moon Lord | **Eternal Fury** | 116 | Llama sombría; cada golpe suma Furia y a las diez tienes seis brazos más | **Plaguebringer Fists** + **Luminite Knuckles** + 4 Solar Fragment + 4 Vortex Fragment + 4 Nebula Fragment + 4 Stardust Fragment |

## 6. Armadura — la escalera del Peleador (tres sets, tres identidades)

**Armaduras:** una escalera: cada set tuyo **se hace con el anterior**. Las piezas sirven a
cualquier Guerrero; el bono de las tres, desde el segundo set, solo funciona siendo Luchador. Los
seis de los metales del mod (Soulstone, Animite, Revenite, Wraithite, Aetherium y Nullsteel) sirven
a **cualquier clase**:

| Cuándo | Set | Defensa | Las piezas | Con las tres | De qué se hace |
|---|---|---|---|---|---|
| Desde el principio | **Soulstone** | 10 | +2% de crítico / +2% de daño / +5% de velocidad al moverte | +6% de daño para la clase de tu Alma | 33 Soulstone Bar |
| Desde el principio | **Animite** | 16 | +4% de crítico / +4% de daño / +8% de velocidad al moverte | +10% de daño para la clase de tu Alma y +2 de defensa | el set Soulstone + 27 Animite Bar |
| Bioma maligno, jungla e Inframundo | **Steelbound** | 23 | +5% de crítico cuerpo a cuerpo / +7% de daño cuerpo a cuerpo / +6% de velocidad cuerpo a cuerpo y al moverte | +3 de Combo máximo, y la ventana del Combo dura 1 s más | 50 Hellstone Bar + 20 Leather |
| Bioma maligno, jungla e Inframundo | **Revenite** | 22 | +6% de crítico / +6% de daño / +10% de velocidad al moverte | +14% de daño y +5% de crítico para la clase de tu Alma, y +4 de defensa | el set Animite + 33 Revenite Bar |
| Inicio del hardmode | **Ironknuckle** | 40 | +6% de velocidad cuerpo a cuerpo / +10% de daño cuerpo a cuerpo y +6% de velocidad cuerpo a cuerpo / +6% de crítico cuerpo a cuerpo y +10% de velocidad al moverte | +8 de Combo máximo, y dura 2 s más | el set Steelbound + 31 Adamantite/Titanium Bar + 20 Soul of Night |
| Inicio del hardmode | **Wraithite** | 36 | +6% de crítico / +7% de daño / +3% de crítico y +10% de velocidad al moverte | +16% de daño para la clase de tu Alma y +4 de defensa | 48 Wraithite Bar |
| Inicio del hardmode | **Aetherium** | 46 | +8% de crítico / +9% de daño / +4% de daño y +12% de velocidad al moverte | +22% de daño y +6% de crítico para la clase de tu Alma, y +6 de defensa | el set Wraithite + 33 Aetherium Bar |
| Tras los jefes mecánicos | **Ironchain** | 53 | +8% de crítico cuerpo a cuerpo / +10% de daño cuerpo a cuerpo / +10% de velocidad cuerpo a cuerpo y +8% de velocidad al moverte | +6 de Combo máximo; un golpe recibido te quita un cuarto del Combo en vez de la mitad, y el Remate devuelve un cuarto de lo que gasta | el set Ironknuckle + 31 Hallowed Bar + 26 Soul of Might |
| Tras los jefes mecánicos | **Nullsteel** | 58 | +10% de crítico / +12% de daño / +5% de daño y +14% de velocidad al moverte | +30% de daño y +10% de crítico para la clase de tu Alma, y +8 de defensa | el set Aetherium + 40 Nullsteel Bar |
| Tras Golem | **Titanfist** | 72 | +12% de crítico cuerpo a cuerpo y +6% de daño cuerpo a cuerpo / +18% de daño cuerpo a cuerpo y +10% de velocidad cuerpo a cuerpo / +8% de crítico cuerpo a cuerpo y +12% de velocidad al moverte | +10 de Combo máximo y 2 s más de ventana. Tus Puertas duran un 25% más y queman un 25% más; el Gancho pega un 50% más y llega 4 casillas más lejos | el set Ironchain + 14 Beetle Husk + 21 Nullsteel Bar + 20 Soul of Might |

## 7. Accesorios — la familia del Combo (se funde en uno)

**Accesorios — la familia del Combo:** se funden, y la pieza fundida da lo de sus partes en **un
solo hueco** más su propio regalo (y no se lleva junto a lo que absorbió). La tabla acaba con los
que sirven a toda tu clase:

```
Brawler's Wraps ─┬─ Chain Breaker ───┐
                 └─ Endless Rhythm ──┴─ Unbroken Wraps ─┐
Eternal Bulwark ────────────────────────────────────────┴─ Iron Covenant
```

| Accesorio | Qué hace | De qué se hace |
|---|---|---|
| **Brawler's Wraps** | +3 de Combo máximo y una ventana más larga antes de perderlo | 10 Leather + 8 Iron/Lead Bar |
| **Chain Breaker** | +8 de Combo máximo | **Brawler's Wraps** + 1 Warrior Emblem + 10 Hallowed Bar |
| **Endless Rhythm** | La ventana del Combo dura 3 s más: esquiva y recolócate sin perder la cadena | **Brawler's Wraps** + 1 Power Glove + 8 Soul of Might |
| **Unbroken Wraps** | +11 de Combo máximo y 3 s más de ventana, +8% de velocidad y +8% de daño cuerpo a cuerpo | **Chain Breaker** + **Endless Rhythm** + 8 Soul of Sight |
| **Iron Covenant** | +16 de Combo máximo y 4,5 s más de ventana, +8% de velocidad y +20% de daño cuerpo a cuerpo, +12 de defensa. El Crimson Trail sube un 30% más rápido; tu aura pega un 20% más y llega un 15% más lejos | **Unbroken Wraps** + **Eternal Bulwark** + 8 Luminite Bar |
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

> El Iron Covenant y el Sanguine Covenant no se llevan juntos: los dos contienen el Bulwark. Y el
> **Adrenaline Draught** (agua + Daybloom + Blinkroot) da +5 de tope y +2 s mientras dura.

## 8. Stats — qué subir

**Afinidad de Combo**: define que seas Peleador y da +0,12 % de velocidad melee por punto (hasta
100). Después, **Power** (+0,25 % de daño por punto).

## 9. Jefes pre-hardmode — jefe a jefe

> Aquí aún no hay Remate, pero **la rama de Combo sí funciona**: Combo Instinct y Limit Breaker dan
> daño por punto, Flow State velocidad, Unbroken Chain tope, Thousand Cuts te deja la cadena al
> recibir un golpe. Con la cadena al tope los puños compiten con las espadas; sin cadena, no.
> Los accesorios de Combo (Wraps, Chain Breaker…) también cuentan desde ya. Minerales del mod
> por profundidad: **Soulstone**
> (superficie/subsuelo, set 8/14/11 barras) → **Animite** (10/16/13) → **Revenite** (cavernas
> profundas, 12/20/16). Los tres sets sirven a cualquier clase.

| Jefe | Armas | Armadura | Accesorios | Cómo |
|---|---|---|---|---|
| **King Slime** | Padded Fists (8), Iron Knuckles (11) | Soulstone (10) | Brawler's Wraps, Soul of Steel, Hermes Boots, Cloud in a Bottle | Se queda quieto entre salto y salto: pégale ahí, y limpia los slimes pequeños |
| **Eye of Cthulhu** | Prospector's Gauntlets (15), Iron Knuckles (11) | Animite (16) | Brawler's Wraps, Soul of Steel, Band of Regeneration, Shackle | Viene hacia ti: pégale en el giro tras cada embestida |
| **Eater / Brain** | Thornfist Gauntlets (17), Prospector's Gauntlets (15) | Animite (16) | Brawler's Wraps, Soul of Steel, Feral Claws | Devorador: ponte por donde pasa su cuerpo. Cerebro: primero los Creepers |
| **Queen Bee** | Bloodfeast Gauntlets (24), Thornfist Gauntlets (17) | Revenite (22) | Brawler's Wraps, Soul of Steel, Feral Claws, Shark Tooth Necklace | Embiste en línea recta: salta y pégale cuando pasa |
| **Skeletron** | Bloodfeast Gauntlets (24), Molten Knuckles (20) | Steelbound (23) | Brawler's Wraps, Soul of Steel, Feral Claws, Obsidian Skull | Primero las manos, luego la cabeza. Acaba antes del amanecer |
| **Deerclops** | Bloodfeast Gauntlets (24), Molten Knuckles (20) | Steelbound (23) | Brawler's Wraps, Soul of Steel, Obsidian Shield | Quédate cerca: lejos de todos no se le puede hacer daño. Sal de las púas de hielo |
| **Prototype-01** | Bloodfeast Gauntlets (24), Molten Knuckles (20) | Steelbound (23) | Brawler's Wraps, Soul of Steel, Obsidian Shield, Lightning Boots | Copia TU clase. Sus ataques van en orden y luego descansa con el núcleo al aire: pégale ahí |
| **Wall of Flesh** | Bloodfeast Gauntlets (24), Molten Knuckles (20) | Steelbound (23) | Brawler's Wraps, Chainbound Pauldron, Rage and Ironskin Potions | Un puente largo por el Inframundo, y nunca dejes de caminar |

**Cómo llamar a Prototype-01:** con el **Corrupted Soul Core**. Lo vende el Eterno por 3 de oro en
cuanto llevas un Alma de clase, o se fabrica en un yunque (2 Ancient Battery + 6 Energy Crystal + 10
Damaged Circuit). Es **cuatro jefes en uno**: toma la forma de TU Alma, así que a ti te sale con una
espada en la mano, como un Guerrero. Sus ataques van siempre **en el mismo orden** y al final
descansa **con el núcleo al aire**: ese es tu momento.

**Lo que suelta:** Prototype Core, Soul Alloy, el Soulforged Sabre, el accesorio de su forma (para
ti, **Chainbound Pauldron**) y el **Prototype Learning Module**, que da **+5 % de experiencia para
siempre** (uno por personaje).

## 10. Jefes hardmode — jefe a jefe

> Ahora además del daño por Combo tienes **las Puertas**, y la cadena aprende a aguantar en
> Plantera y Moon Lord. **Regla de oro:** sacrifica al tope con el jefe a tiro del Gancho; dentro
> de la Puerta pega sin parar hasta el tope otra vez y sacrifica de nuevo para abrir la siguiente
> encima; cuando se cierren, descansan 10 s: sostén la cadena al tope (su daño sigue contando) y vuelve a empezar en cuanto pase el descanso. Minerales del mod HM: **Wraithite** (cavernas) → **Aetherium** → **Nullsteel**
> (cerca del inframundo), todos con set y barra.

| Jefe | Armas | Armadura | Accesorios | Cómo |
|---|---|---|---|---|
| **Queen Slime** | Training Gauntlet (34), Mythril Brawlers (42) | Ironknuckle (40) | Brawler's Wraps, Wings, Warrior Emblem | Aterriza entre salto y salto: ese es tu momento. A media vida vuela |
| **The Twins** | Mythril Brawlers (42) | Ironknuckle (40) | Brawler's Wraps, Wings, Cross Necklace | De uno en uno: Spazmatism se acerca solo |
| **The Destroyer** | Mythril Brawlers (42), Hallowed Knuckles (54) | Ironknuckle (40) | Chain Breaker, Wings, Power Glove | Cada segmento que pasa es un golpe. Sus sondas sueltan corazones |
| **Skeletron Prime** | Hallowed Knuckles (54) | Ironchain (53) | Chain Breaker, Endless Rhythm, Wings, Warrior Emblem | Ve a la cabeza, los brazos pueden esperar. Solo de noche |
| **Prototype-02** | Hallowed Knuckles (54) | Ironchain (53) | Unbroken Wraps, Avenger Emblem, Mechanical Glove | Se despierta con el Awakened Soul Core, cuando han caído los 3 jefes mecánicos |
| **Plantera** | Hallowed Knuckles (54) | Ironchain (53) | Unbroken Wraps, Mechanical Glove, Charm of Myths | Cava una arena ancha en la jungla subterránea antes de romper el bulbo |
| **Golem** | Nightfall Gauntlets (64), Plaguebringer Fists (78) | Ironchain (53) | Unbroken Wraps, Fire Gauntlet, Ankh Shield | Casi no se mueve: quédate encima y salta sus puños |
| **Duke Fishron / Empress of Light** | Plaguebringer Fists (78), Nightfall Gauntlets (64) | Titanfist (72) | Unbroken Wraps, Celestial Stone, Master Ninja Gear | Duque: en la playa, pégale cuando embiste. Emperatriz: solo de noche |
| **Lunatic Cultist + Pillars** | Plaguebringer Fists (78), Nightfall Gauntlets (64) | Titanfist (72) | Unbroken Wraps, Celestial Shell, Ankh Shield | Nunca golpees a sus copias. Luego los 4 Pilares: mata a sus ejércitos para bajar los escudos |
| **Moon Lord** | Plaguebringer Fists (78) | Titanfist (72) | Unbroken Wraps, Celestial Shell, Ankh Shield | Pega a cada ojo mientras está abierto: las manos, la cabeza y luego el núcleo |
| **After the Moon Lord** | Luminite Knuckles (98), Eternal Fury (116) | Titanfist (72) | Eternal Bulwark, Iron Covenant | La Luminite y los fragmentos de los Pilares hacen tus últimas piezas |

**Cómo llamar a Prototype-02:** con el **Awakened Soul Core**. En hardmode lo vende el Eterno por 12
de oro, o se fabrica con 6 Prototype Core + 3 Soul of Might + 3 Soul of Sight + 3 Soul of Fright.
Suelta el Refined Prototype Core y el Soulforged Greatsaber.

## 11. Errores comunes

- ❌ **El Combo no sube de 20** → sin Unbroken Chain ni accesorios el tope es 20; y sin puños no hay cadena.
- ❌ **La Q no hace nada** → mira el texto: `COMBO 14/20` (no estás al tope: la Puerta pide toda la
  cadena) u `ON COOLDOWN` (las Puertas se cerraron hace menos de 10 s).
- ❌ **Pierdo la cadena en cada golpe recibido** → Thousand Cuts (la mantiene) o Ironchain (pierdes
  un cuarto).
- ❌ **Se me acaba la ventana al recolocarme** → Endless Rhythm / Unbroken Wraps (+3 s), Adrenaline
  Rush, Sure Footing (+1 s y el drenaje un 30 % más lento); desde Plantera la ventana solo parte la
  cadena por la mitad.
