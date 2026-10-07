# Guía del Mago Maldito (Cursed Mage)

Guía completa para jugar al Mago Maldito de cero, como si vieras un vídeo de cómo se juega.
Todos los números salen del código a fecha de esta guía; si el balance se ajusta, revísalos.

> Estado al 01-10-2026: **subclase terminada** (la quinta, y la segunda del Mago) en la 0.7. El
> dueño la rehízo idea por idea y la da por lista; el Burst se equilibró en peleas simuladas. Si
> algo no cuadra al jugarla, dilo en el Discord (#bug-reports) y se arregla.
>
> La 0.6 trajo el pase completo: la Corrupción con su Burst en la tecla de habilidad y el Collapse
> que drena, la rama Curse escrita hasta su keystone (PACT OF RUIN), la escalera de tres sets, la
> familia de accesorios que se funde y el arsenal que imprime su precio. La 0.7 lo rehízo:
>
> 30-09-2026: **Dark Ritual, el primer nodo de la rama Curse, desbloquea la Energía Maldita**, y la
> Energía **es tu maná**: la barra de maná se vuelve **gotas moradas** en vez de estrellas (§1).
>
> Ese mismo día, más ideas del dueño: la Energía **solo sale de la Corrupción** (con 0 no vuelve
> nada); **las armas solo gastan Energía**; la Corrupción **la dan los accesorios y sets malditos
> que llevas puestos**, y cada accesorio maldito trae **su maldición**; el **Burst la gasta toda** y
> vuelve sola en 10 s; y **solo las armas malditas se lanzan con la Energía**: las 13 del mod y 14
> vanilla con aspecto maldito (§9). Y el camino tiene por fin **armadura pre-hardmode**: el set
> **Ritualista** (§10), +2 de Energía por segundo y Llama Sombría en tus maldiciones. Y **cada
> arma maldita tiene su firma y su propio proyectil** (§9), con los números revisados contra las
> demás armas: ninguna pasa del arma vanilla de su etapa.
>
> 01-10-2026: **el Burst ya no es una explosión.** Gastas tu Corrupción y durante 8 s tus hechizos
> pegan **+0,5 % por punto gastado**, mientras la maldición **te come la vida** (§5).

---

## 1. Qué eres

El Mago Maldito es el Mago cuyo **poder y veneno son lo mismo**. Te pones objetos malditos, y
cada uno te corrompe: la Corrupción te hace pegar más fuerte, lanzar más rápido y generar Energía,
y a la vez te quita defensa, vida y aguante, y cada objeto te cobra además su maldición. Tu
identidad es: **cargarte de maldiciones → pegar más fuerte cuanto más corrupto → desatarlo todo
con el CURSED BURST, pegando muchísimo más unos segundos y pagándolo con tu vida → esperar a que
vuelva.**

- **La Energía Maldita se desbloquea con Dark Ritual**, el primer nodo de la rama Curse: **tu maná
  se convierte en ella**. La barra de maná se vuelve **gotas moradas** en vez de estrellas (en los
  tres estilos: Classic, Fancy y Bars), y al tomarlo lo ves: **CURSED ENERGY** sobre ti.
  - Es el mismo depósito: su máximo es tu **maná máximo** (los Mana Crystal, Focus y el equipo de
    maná la suben) y **las pociones de maná la rellenan**.
  - **No se regenera como el maná**: la regeneración normal (y la Banda, la poción y el Cristal
    Arcano que la suben) no la toca. Vuelve a su ritmo: **3 por segundo** antes de promover (5 con
    el set Ritualista), y ya promovido **solo de la Corrupción**: cuanta más tengas, más genera, y
    **con 0 no genera nada** (§4). Aparte, los reembolsos.
  - **Las armas de maldición solo se lanzan con ella**: sin Dark Ritual no disparan, y su tooltip
    te dice por qué. Un Mago que promovió a otra subclase (Infinito, Elementalista…) conserva su
    maná normal y no las puede usar.
  - **Solo las armas malditas la usan**: las 13 del mod y 14 vanilla con aspecto maldito (§9). Las
    demás armas mágicas (Water Bolt, Space Gun, las de otras subclases) no se lanzan con Energía
    Maldita, y su tooltip lo dice. **Ninguna arma construye Corrupción**, tampoco las malditas.
- **La Corrupción** va de 0 a 200, solo existe una vez promovido y **la dan los accesorios y sets
  malditos que llevas puestos** (§4, §10). Cada punto es daño mágico, velocidad de lanzamiento y
  regeneración de Energía; cada punto cuesta defensa, vida máxima y daño recibido. **Cada accesorio
  maldito trae además su maldición**: algo negativo solo suyo. **Pasado 175, el Collapse te drena
  la vida** (§5).
- **La Q, desde 25 de Corrupción, desata el CURSED BURST** (§5): **gastas toda tu Corrupción** y
  durante 8 s tus hechizos pegan **+0,5 % por punto gastado** (+50 % con 100, +100 % con 200),
  mientras **la maldición te come 1 de vida por segundo por cada 20 puntos** (nunca te baja de 1).
  La Corrupción vuelve sola a lo que llevas puesto en 10 s, y te devuelve Energía.
- Al promover ganas además **+20 % de daño mágico** y **−20 de vida máxima** fijos.
- Lo verás todo: sobre tu cabeza hay **un frasco con corcho que se llena**: tu Corrupción en
  morado vivo y, tras un Burst, en morado tenue lo que falta por volver (`CORRUPTION 40/95`), y la
  **línea del Collapse marcada en el vidrio**; pasada la línea, todo se pone rojo y late. Al lado, un frasquito con tu Energía
  (la misma que las gotas moradas de la barra de maná);
  arriba **BURST READY**, `BURST IN 4.2 s`, **COLLAPSE** o, con el Burst activo, **UNLEASHED 6.0 s**;
  abajo lo que te está haciendo (`+25% MAGIC  -5 DEF  -20 LIFE`; con el Burst, `+100% MAGIC  -10
  LIFE A SECOND`), o `NO CORRUPTION, NO ENERGY` si estás en 0. En el cuerpo: sombra y llama sombría
  desde la mitad, sangre en el Collapse, y con el Burst estelas, un contorno que late y llama sombría
  que te sube. En multijugador los demás ven tu Burst.

## 2. Cómo te conviertes en Mago Maldito

**Antes de hardmode NO eres Mago Maldito** — eres un Mago base. Te conviertes al **matar el Muro
de Carne con nivel 20**, y la subclase la decide tu **afinidad más alta** entre las del Mago (Elemental,
**Curse**, Infinity, Shadow, Arcane).

- Para salir Mago Maldito, tu **afinidad de Curse** debe ser la mayor.
- La subes gastando puntos de pasiva en la **rama Curse** del árbol del Mago.
- Antes del Muro, habla con el **Eternal → "Read my soul"**: te dice hacia qué subclase vas.

> **Durante todo pre-hardmode: sube la rama Curse.** Es lo que garantiza salir Mago Maldito — y
> **ya trabaja antes de la promoción**: su primer nodo, **Dark Ritual, convierte tu maná en
> Energía Maldita** (sin él, las armas de maldición no se lanzan), sus primeros nodos dan daño
> mágico, penetración y crítico a cualquier Mago, y la afinidad da **+0,18 % de daño mágico por
> punto** (hasta +18 %). Lo que la promoción añade es la Corrupción (y con ella tus accesorios
> malditos, que antes del Muro no hacen nada), el Burst y la otra mitad de cada nodo.

## 3. ⚙️ Configuración obligatoria (no te la saltes)

tModLoader **no asigna la tecla de skill automáticamente**. Ve a
`Esc → Controles → "Class Skill"`. Si está en blanco, asígnale una tecla. Sin esto, el Burst no
sale nunca y parece roto. *(Es el error #1 de todo el mundo.)*

El Burst tenía una tecla propia (**V**, "Cursed Burst") hasta el 24-09-2026: ya no existe. **Es tu
Class Skill**, la misma tecla que usa toda subclase.

La tecla **P** abre tu menú (Soul / Stats / Passives / Codex en pestañas).

## 4. La Corrupción — de dónde sale y qué hace

Escala de **0 a 200**. **Solo la da lo que llevas puesto** (desde el 30-09-2026; antes la subía cada
hechizo):

| Qué | Cuánto |
|---|---|
| Lo que llevas puesto (accesorios y sets malditos) | la suma de todo, **hasta 200**: esa es tu Corrupción |
| Las armas (malditas o no) | **nada**: solo gastan Energía |
| El Cursed Burst | la **gasta toda**; vuelve sola a lo que llevas puesto en **10 s** (Hexbinder +20 %, Hex Weaver +25 %, Lingering Hex +50 % más rápido) |
| Al morir o al entrar al mundo | empiezas en 0 y vuelve a lo que llevas puesto en 10 s |

Cuanto más equipo maldito, más poder y más riesgo: con suficiente pasas la línea del Collapse (175)
y te drena hasta que desates el Burst (§5).

**Lo que te da, por punto:** +0,25 % de daño mágico (Cursed Blood: +0,375 %), +0,1 % de velocidad
de lanzamiento (Doom Bringer: +0,15 %), y **Energía más rápido**:

| Corrupción | 0 | 1-25 | 26-50 | 51-75 | 76-100 | 101-150 | 151+ |
|---|---|---|---|---|---|---|---|
| Energía por segundo | **0** | 1 | 2 | 4 | 6 | 8 | 12 |

(más Dark Ritual +1, Unholy Vigor +2, Hexbinder +1 y cada hito +1, **siempre que tengas
Corrupción**). **La Energía no se genera sola: con 0 de Corrupción no vuelve nada, ni los bonos.**
Con tu equipo maldito puesto siempre tienes Corrupción, salvo justo después de un Burst, mientras
vuelve. Antes de promover (desde Dark Ritual), como aún no existe la Corrupción, vuelve a **3 por
segundo** fijos (5 con el set Ritualista). La regeneración normal del maná nunca la toca; las
pociones de maná sí la rellenan.

**Lo que te cuesta, por punto:** −1 de defensa cada 20 (Withering Curse: la mitad), −1 de vida
máxima cada 5 (Soul Rot: cada 8), y un 0,15 % más de daño recibido (Profane Ward: la mitad). A 100
de Corrupción: **+25 % magia, +10 % velocidad, −5 defensa, −20 vida, +15 % daño recibido.**

## 5. La Q — el Cursed Burst (y el Collapse)

**CURSED BURST** (Q con 25 de Corrupción o más): **desatas la maldición a través de ti** (desde el
01-10-2026; antes era una explosión a tu alrededor).

- **Gastas toda tu Corrupción**, la de tu equipo incluida (Residual Malice guarda un cuarto), y
  durante **8 s** tus hechizos pegan **+0,5 % por punto gastado**: con 100, **+50 %**; con 200,
  **+100 %**. Desde Plantera ×1,5 y desde Moon Lord ×2 (§6).
- **El precio:** mientras dura, la maldición **te come 1 de vida por segundo por cada 20 puntos
  gastados** (con 200: 10 por segundo; **Profane Ward lo reduce a la mitad**), atravesando la
  defensa. **Nunca te baja de 1**: te deja al borde, no te mata. Y mientras dura, **la Energía vuelve
  como si aún tuvieras la Corrupción que gastaste**: el poder viene con Energía para lanzarlo.
- La Corrupción **vuelve sola a lo que llevas puesto en 10 s** (empieza a volver en cuanto la
  gastas), y **te devuelve 40 de Energía** (Malediction: 70; +20 con Sovereign of Ruin, +20 con
  Ruinsworn).
- La tecla **descansa mientras dura el poder y 10 s más** cuando se acaba (7 s desde Plantera, 5 s
  desde Moon Lord; Dark Reprieve −2 s).
- Lo que lo hace más fuerte **se suma**, no se multiplica: Blight +25 %, Cataclysmic Pact +10 %,
  Ruinsworn +15 %, el Necronomicon en la mano +15 % y PACT OF RUIN +15 % si lo desatas desde encima
  de la línea del Collapse. Widening Doom lo alarga 2 s y Ruinsworn un 15 %. Power y tus demás bonos
  de daño mágico se suman igual.
- Se ve: **estelas y un contorno que late** en tu cuerpo, llama sombría que te sube y sangre que
  cae: la maldición cobrándose.

Siempre te avisa qué pasa:
- `CORRUPTION 12/25` → te falta Corrupción
- `ON COOLDOWN` → la tecla está descansando
- `ALREADY UNLEASHED` → el poder ya está activo
- `UNLEASHED +100%` → ¡desatado!, con el poder que compraste; `THE CURSE RECEDES` cuando se acaba

**EL COLLAPSE:** desde **175** de Corrupción (190 con Malediction; Blightweave la sube 10) la
maldición **te drena 24 de vida por segundo**, atravesando cualquier defensa y sin frames de
invencibilidad, **solo mientras la tecla está lista**: ni durante el poder del Burst ni mientras
descansa después (sin salida que abrir, te mataba entre un Burst y otro). Se baja con el Burst, que
gasta toda la Corrupción. Si mueres así, el mensaje lo dice; al revivir empiezas en 0.

## 6. Los 3 niveles de tu mecánica (crecen con el mundo)

| Nivel | Se desbloquea | Poder del Burst | Por punto gastado | Descanso de la Q (tras el poder) |
|---|---|---|---|---|
| **Despierta** | Muro de Carne | ×1 | +0,5 % | 10 s |
| **Profunda** | Plantera | **×1,5** | **+0,75 %** | **7 s** |
| **Perfecta** | Moon Lord | **×2** | **+1 %** | **5 s** |

En Perfecta, desatar 200 de Corrupción te da **+200 % de daño mágico** durante 8 s, y te come 10
de vida por segundo (5 con Profane Ward).

> 🔔 **Cómo te enteras:** al morir Plantera (y luego Moon Lord), unos dos segundos después se
> repite la ceremonia del Despertar con el rótulo **YOUR MECHANIC DEEPENS** y la línea de lo que
> ganó el Burst; el chat lo repite. Sale una sola vez por personaje y por nivel.

## 7. El árbol de pasivas (rama Curse)

Diecinueve nodos escritos a mano y la keystone. Todos dan su parte de Mago normal; desde Cursed
Blood, cada uno da **además** una vuelta del bucle al Mago Maldito promovido.

| Nodo | Coste | Qué hace |
|---|---|---|
| Dark Ritual | 1 | **Tu maná se convierte en Energía Maldita** (gotas moradas; sin él no se lanza ninguna maldición) · +3 % daño mágico · +1 de Energía por segundo |
| Forbidden Hex | 1 | +4 penetración mágica |
| Cursed Blood | 2 | +15 % daño mágico · cada punto de Corrupción da la mitad más de daño |
| Withering Curse | 2 | +5 penetración · la Corrupción quita la mitad de defensa |
| Doom Bringer | 3 | +12 % daño mágico · cada punto da la mitad más de velocidad |
| Soul Rot | 3 | +5 penetración · la Corrupción quita 1 de vida cada 8 puntos, no cada 5 |
| Blight | 3 | +8 % daño mágico · el poder del Burst, un 25 % más fuerte |
| Malediction | 4 | +8 % crítico mágico · el Burst devuelve 70 (no 40) y el Collapse empieza en 190 |
| **Hex Weaver** | 4 | +3 % daño mágico · tras un Burst tu Corrupción vuelve un 25 % más rápido |
| **Lingering Hex** | 4 | +4 penetración · tras un Burst tu Corrupción vuelve un 50 % más rápido |
| **Unholy Vigor** | 5 | +20 vida máxima · +2 de Energía por segundo |
| **Black Sacrament** | 5 | +8 % daño mágico · desde 100 de Corrupción, +10 % daño mágico |
| **Grave Tithe** | 5 | +4 % crítico mágico · cada muerte mágica devuelve 6 de Energía |
| **Cataclysmic Pact** | 6 | +5 penetración · el poder del Burst, un 10 % más fuerte |
| **Widening Doom** | 6 | +5 % daño mágico · el poder del Burst dura 2 s más |
| **Profane Ward** | 6 | +4 defensa · el daño extra que recibes por la Corrupción se reduce a la mitad, y también la vida que te come el poder del Burst |
| **Dark Reprieve** | 7 | +20 vida máxima · el Burst descansa 2 s menos |
| **Residual Malice** | 7 | +5 % daño mágico · un cuarto de tu Corrupción sobrevive al Burst |
| **Sovereign of Ruin** | 7 | +4 % crítico mágico · mientras dura el poder del Burst tu magia pone Cursed Inferno, y devuelve 20 de Energía más |
| **Pact of Ruin** (keystone) | 8 | Encima de la línea del Collapse tus hechizos pegan un **30 %** más, y un Burst desatado desde ahí es **un 15 % más fuerte** |

Los ocho primeros cuestan 19 puntos; los once nuevos 62 y la keystone 8: **89 en total**.

**Orden sugerido:** **Dark Ritual el primero** (sin él no tienes Energía), los ocho primeros
antes del Muro (daño y penetración para cualquier Mago),
luego **Hex Weaver** y **Unholy Vigor** en cuanto promuevas (que la Corrupción vuelva rápido y
tener Energía es todo al principio), **Black Sacrament** (desde 100 ya pagas), **Cataclysmic Pact**, **Widening Doom** y
**Dark Reprieve** cuando el Burst sea tu momento fuerte (Plantera), **Profane Ward** si pasas mucho
tiempo arriba, y la keystone al final. **Pact of Ruin no tiene precio fijo**: el precio es el
propio Collapse. (La vieja era "+30 % daño mágico, −40 de vida" para cualquier Mago; si la tenías
comprada en el árbol viejo, al cargar la partida se te devuelven sus 5 puntos y se vuelve a
comprar en la cima.)

## 8. Stats — qué subir

**Afinidad de Curse primero** (define la subclase y da daño mágico). Después **Power** (+0,25 % de
daño de todo por punto, que se suma al poder del Burst) y
**Vitality** (+3 de vida y +0,05 % de reducción de daño por punto): la Corrupción te come vida y el
Collapse te la drena. **Precision** también sirve (+0,1 % de crítico por punto). **Focus** da +3 de
maná máximo por punto, y tu maná es tu Energía: sube tu Energía máxima (su regeneración de maná no
te sirve).

## 9. Armas por etapa — el arsenal maldito

Las armas de maldición gastan **Energía Maldita** (tu maná desde Dark Ritual; sin él no se lanzan):
cada una imprime en su tooltip lo que te cuesta un lanzamiento y lo que devuelve un golpe.
**Ninguna construye Corrupción** (hasta el 30-09-2026 lo hacían): eso lo hace lo que llevas puesto.
Todas se craftean (menos la recompensa de promoción). Y **14 armas vanilla con aspecto maldito**
también son tuyas (la segunda tabla): con tu maná convertido, son las únicas mágicas que se lanzan
aparte de las del mod.

| Etapa | Arma (receta) | Daño · Energía · ritmo | Firma |
|---|---|---|---|
| Inicio | **Initiate's Grimoire** (15 madera + 10 telaraña, mesa) | 10 · 3 · 22 t | **Maleficio:** cada golpe maldice al enemigo (hasta 5 marcas): tus maldiciones le pegan un 3 % más por marca; devuelve 2 de Energía por golpe |
| Mal (barras) | **Void Rod** (8 barras del mal + 15 telaraña, yunque) | 20 · 6 · 24 t | **Vacío:** atraviesa 3 y los arrastra en su camino; devuelve 2 por golpe |
| Mal (barras) | **Eclipse Staff** (10 barras del mal, yunque) | 7 · 2 · 9 t | **Eclipse:** un chorro rápido; cada 6.º proyectil es un sol negro, el doble de grande y de daño, que atraviesa 2 |
| Mal (escamas) | **Forbidden Tome** (8 barras + 6 escamas/muestras, yunque) | 16 · 8 · 28 t | **Prohibido:** estalla al golpear (mitad de daño a 6 casillas) y deja un charco maldito que quema 1,5 s; devuelve 2 + 1 por enemigo atrapado |
| Infierno | **Abyssal Codex** (12 infernal + 8 obsidiana, yunque) | 41 · 18 · 34 t | **Abismo:** una calavera lenta que crece al volar, hasta +40 % a 25 casillas: el golpe grande de pre-HM |
| Promoción | **Cursed Apprentice Tome** (recompensa del Muro) | 28 · 3 · 20 t | devuelve 2 por golpe |
| Primeras almas | **Grimoire of Sin** (12 mitrilo/oricalco + 6 almas de noche) | 51 · 6 · 20 t | **Pecado:** salta a 2 enemigos más, cada salto al 60 %; devuelve 3 por golpe |
| Primeras almas | **Cursed Staff** (12 mitrilo/oricalco + 10 almas de noche) | 57 · 8 · 22 t | **Llama maldita:** Fuego Maldito y un rastro de llamas que queman a quien las toca; +30 % con más de 50 de Corrupción |
| Adamantita | **Tome of the Abyss** (12 adamantita/titanio + 10 almas de noche) | 64 · 10 · 26 t | **Grieta:** estalla al golpear y la explosión suelta 3 esquirlas que buscan enemigos |
| Clorofita | **Doom Orb** (12 clorofita + 8 almas de noche) | 32 · 12 · 30 t | **Condena:** un orbe que persigue y golpea hasta 3 veces (golpeaba 10); +0,4 % de daño por punto (+80 % a 200) |
| Clorofita + terror | **Book of Collapse** (14 clorofita + 8 almas de miedo) | 80 · 14 · 24 t | **Colapso:** implosiona: golpea a los de alrededor y los jala hacia el golpe; +50 % con más de 150 |
| Moon Lord | **Scepter of the End** (12 luminita + 6 nebulosa, Manipulador Antiguo) | 105 · 16 · 22 t | **Sentencia:** atraviesa 2; 3 s después de su primer golpe, el 30 % de lo que le hizo vuelve a golpear; +0,3 % por punto (+60 % a 200) |
| Moon Lord | **Necronomicon of Eternia** (Scepter + 15 luminita + 8 nebulosa) | 130 · 18 · 20 t | **Nigromancia:** atraviesa 2; lo que mata se levanta como espectro y caza al más cercano; +0,4 % por punto (+80 %); **en la mano, el poder del Burst +15 %** |

Los tiempos son ticks por lanzamiento (60 = 1 s). Las que escalan con la Corrupción (Cursed Staff,
Doom Orb, Book of Collapse, Scepter, Necronomicon) pegan menos justo después de un Burst.

**Cada una tiene su firma y su propio proyectil** (desde el 30-09-2026: antes 11 de las 12
disparaban la misma bola morada); su tooltip la nombra (SIGNATURE). Lo que dejan atrás (el charco,
las llamas, las esquirlas, el espectro) también es maldición: le llegan la Corrupción, el árbol,
las marcas del Maleficio y la Llama Sombría del Ritualista. Ya no ponen Llama Sombría por sí solas
(esa es del Ritualista). **Ninguna pasa del arma vanilla de su etapa**, contando lo que su firma
añade contra un solo enemigo.

**Las vanilla malditas** gastan su costo de maná en Energía Maldita; su tooltip dice `CURSE` y el
costo en Energía:

| Etapa | Arma vanilla | Daño · costo | De dónde sale |
|---|---|---|---|
| Pre-HM | **Vilethorn** | 10 · 10 | los orbes de sombra (Corrupción) |
| Pre-HM | **Crimson Rod** | 12 · 30 | los corazones carmesí (Carmesí) |
| Pre-HM | **Demon Scythe** | 35 · 14 | los Demonios del Inframundo |
| Pre-HM | **Book of Skulls** | 29 · 18 | Skeletron |
| Hardmode | **Cursed Flames** | 55 · 9 | Libro de hechizos + llamas malditas (Corrupción) |
| Hardmode | **Golden Shower** | 30 · 7 | Libro de hechizos + icor (Carmesí) |
| Hardmode | **Clinger Staff** | 43 · 40 | el Mímico de la Corrupción |
| Hardmode | **Soul Drain** | 35 · 10 | el Mímico del Carmesí |
| Hardmode | **Unholy Trident** | 88 · 19 | los Red Devils del Inframundo |
| Hardmode | **Shadowflame Hex Doll** | 32 · 6 | el Goblin Summoner |
| Hardmode | **Shadowbeam Staff** | 80 · 7 | los Necromancers de la mazmorra (post-Plantera) |
| Hardmode | **Spectre Staff** | 65 · 15 | los Ragged Casters de la mazmorra |
| Hardmode | **Inferno Fork** | 70 · 18 | los Diabolists de la mazmorra |
| Hardmode | **Bat Scepter** | 45 · 6 | Pumpking (Pumpkin Moon) |

**La Energía es la correa:** con poca Corrupción las armas grandes se lanzan poco; arriba (con los
nodos, el equipo y el reembolso del Burst) se lanzan la mayor parte del tiempo. Ya no hay una
segunda reserva: un bastón de maná gasta la misma Energía. **Truco:** más maná máximo es más
Energía (Mana Crystal, Focus, Band of Starpower), y una poción de maná la rellena de golpe.

> **Contra qué jefe rinde cada arma lo dice el Códice:** en la pestaña **BY RARITY** de cada
> jefe, la columna **TIME** es cuánto tardaría el arma que llevas en la mano en matarlo.

## 10. Armadura y accesorios

- **Pre-HM — el set Ritualista, la armadura del camino maldito** (30-09-2026): 10/14/12 barras del
  mal (Demonita o Carmesí) + 6/10/8 Shadow Scales o Tissue Samples, en yunque; 14 def, rareza azul.
  Se hace en cuanto cae Eater of Worlds o Brain of Cthulhu. Las piezas son las de Emberweave: +6 %
  de crítico, +8 % de daño mágico, +8 % de velocidad y **+40 de maná máximo cada una, +120 de
  Energía**. **El bonus de set necesita la Energía (Dark Ritual)**:
  - **+2 de Energía por segundo** (5 en vez de 3 antes del Muro).
  - **Tus hechizos de maldición dejan Llama Sombría** (Shadowflame, 3 s): los del mod y los vanilla
    malditos, y lo que suelten (las espinas de la Vilethorn, la lluvia de la Crimson Rod).
  - **Sin precio**: las maldiciones son cosa de los accesorios.

  Ya como Mago Maldito, esos +2 solo corren con Corrupción, como toda tu regeneración (§4). Es una
  capucha gris carbón cuyo velo cae hasta el mentón: solo se le ven los ojos. Antes de Eater/Brain,
  el set de la Jungla es **Emberweave**: su +maná máximo es más Energía, pero su regeneración no la
  toca y su −14 % de coste de maná no toca a las armas de maldición del mod.
- **Hardmode — la escalera del Mago Maldito (tres sets):** cada uno toca **una parte distinta
  del bucle**, y el bonus de set solo funciona si eres Mago Maldito (las piezas dan poder de Mago
  a cualquiera).
  1. **Hexbinder** (10/14/12 Adamantita o Titanio + 6/8/6 Almas de Noche; 27 def, rareza rosa) —
     *la subida*: tras un Burst tu Corrupción **vuelve un 20 % más rápido**, y **+1 de Energía
     por segundo**. Un **sombrero de bruja torcido**, violeta profundo con su hebilla encendida.
     Desde que entras a Hardmode.
  2. **Blightweave** (12/18/14 barras espectrales + 10/12/10 Almas de Noche; 30 def, rareza
     amarilla) — *el borde*: **+40 de Corrupción puesta** y la **línea del Collapse 10 puntos más
     arriba**. La capucha verde rasgada. Desde Plantera.
  3. **Ruinsworn** (8/12/10 barras espectrales + 8/12/10 Nullsteel + 6/8/6 Almas de Miedo; 43 def,
     rareza cian) — *el Burst*: su poder **un 15 % más fuerte**, **dura un 15 % más** y devuelve **20
     de Energía más**. Una capucha negro-carmesí con **cuernos** de hueso y ojos de fuego violeta.
     La definitiva pre-Moon Lord.
- **Accesorios — la familia de la maldición (se funde en uno):**

  ```
  Cursed Talisman ─┬─ Pact Seal ───────┐
                   └─ Blighted Heart ──┴─ Ruinstone ─┐
  Eternal Grimoire ──────────────────────────────────┴─ Covenant of Ruin
  ```

  **Cada uno da Corrupción y una maldición, nada más** (desde el 30-09-2026; antes daban Energía,
  daño y bonos del Burst). **Las dos cosas solo afectan al Mago Maldito**: antes del Muro no hacen
  nada, ni bien ni mal.

  - **Cursed Talisman** (Grillete + 8 barras del mal + 6 trozos, yunque): **25 de Corrupción**;
    maldición: **−10 % de velocidad** (es un grillete).
  - **Pact Seal** (Talismán + Emblema de Hechicero + 12 Almas de Noche): lo del Talismán y **35
    más (60)**; maldición: **las pociones de curación curan un 25 % menos**.
  - **Blighted Heart** (Talismán + Piedra Filosofal + 12 Almas de Miedo): lo del Talismán y **35
    más (60)**; maldición: **−30 de vida**.
  - **Ruinstone** (Seal + Heart + 10 ectoplasma; post-Plantera): **los dos en un hueco** (el
    Talismán contado una vez): **95 de Corrupción** y las tres maldiciones.
  - **Eternal Grimoire** (capstone del Mago, post-Moon Lord): +14 % magia, +60 maná, y sirve a las
    cuatro mecánicas del Mago — a ti, 35 de Corrupción.
  - **Covenant of Ruin** (Ruinstone + Eternal Grimoire + 8 barras lunares, Manipulador Antiguo):
    **toda la familia y el capstone en un dedo** — **130 de Corrupción**, las tres maldiciones,
    +14 % magia, +60 maná y los regalos del Grimorio a los otros Magos. No se pone junto al
    Boundless Covenant (los dos llevan el Grimorio).
  - **Regla:** una pieza combinada **no se puede equipar junto a las piezas que absorbió**.
  - **Sueltas** (se hacen antes del Muro, en cualquier mundo): **Weak Curse** (5 trozos del mal +
    1 estrella; **20 de Corrupción**, maldición **−2 de defensa**) y **Blood Curse** (5 trozos + 3
    estrellas; **45 de Corrupción**, maldición **−20 de vida**).
- **Cuenta hasta 200:** pasado 175 entras en el Collapse (§5). Tú eliges cuántas maldiciones llevas.
- **Vanilla que cuenta:** todo el daño mágico y de "todo" (Sorcerer / Celestial Emblem, Avenger /
  Destroyer Emblem, pociones de Magic Power), el crítico mágico, y **vida y defensa** (Worm
  Scarf, Frozen Turtle Shell, pociones de Ironskin / Endurance): la Corrupción te las quita.

## 11. 🔁 El bucle de combate

**El ritmo:** tus maldiciones te cargan de Corrupción → pegas más fuerte y generas Energía → lanzas
(solo gasta Energía) → **Q cuando vayas a pegar de verdad**: el Burst gasta toda la Corrupción, te
da 8 s de poder y te devuelve Energía, y te cuesta vida → vuelve sola en 10 s → otra vez. Desde el
primer segundo de cada pelea llevas la carga de tu equipo.

**Contra un jefe:** lleva equipo para 100-170: es tu zona de daño. Desata el Burst cuando el jefe
esté a tiro y tengas Energía para lanzar sin parar esos 8 s; mientras vuelve pegas menos y generas
menos Energía. **Desde Plantera** el poder es ×1,5 y la tecla descansa 7 s; **desde Moon Lord**, ×2
y 5 s. Con **Pact of Ruin**, lleva equipo que pase la línea: tus hechizos pegan un 30 % más mientras
el Collapse te drena, y el Burst desatado desde ahí es un 15 % más fuerte.

**Contra hordas:** el Burst hace más fuertes todos tus hechizos, y los de área los reparten: el
Forbidden Tome y el Tome of the Abyss estallan al golpear, el Grimoire of Sin salta de uno a otro y
el Book of Collapse los junta; el Doom Orb persigue solo.

**Cuándo NO desatarlo:** con el jefe invulnerable o lejos, con poca vida (el Burst te come vida:
con 200 de Corrupción, hasta 80 en 8 s) o sin Energía para aprovecharlo. Lo gasta todo: pierdes la
Corrupción, su velocidad y su Energía los 10 s que tarda en volver.

> 📋 **Al morir el jefe**, el medidor de daño crece con la tarjeta **YOUR FIGHT**: golpes
> recibidos, daño recibido y muertes. Si mueres mucho, mira cuánto tiempo pasaste en el Collapse.

## 12. Errores comunes

- ❌ **La Q no hace nada** → la tecla está sin asignar (§3), o te falta Corrupción
  (`CORRUPTION 12/25`), o descansa (`ON COOLDOWN`), o ya está activo (`ALREADY UNLEASHED`).
- ❌ **Busco la V** → ya no existe: el Burst es tu Class Skill.
- ❌ **No tengo Corrupción** → la dan los **accesorios y sets malditos** que llevas puestos, y solo
  siendo Mago Maldito. Las armas no la suben.
- ❌ **Mis armas de maldición no disparan** → te falta **Dark Ritual**, el primer nodo de la rama
  Curse (el tooltip lo dice). Si promoviste a otra subclase del Mago, ya no son tuyas.
- ❌ **Mi Water Bolt (o cualquier otra arma mágica) no dispara** → tu maná es Energía Maldita:
  solo lanzas maldiciones, las 13 del mod y las 14 vanilla de §9.
- ❌ **Me quedo sin Energía** → las armas grandes cuestan mucho: sube la Corrupción (más Energía),
  desata el Burst (devuelve Energía), sube tu maná máximo o bebe una poción de maná. Un bastón de maná ya
  no es otra reserva: gasta la misma.
- ❌ **Mi maná no se regenera como antes** → ya no es maná: es Energía Maldita, y ya promovido solo
  vuelve con Corrupción (§4). **Con 0 no vuelve nada** (`NO CORRUPTION, NO ENERGY`): ponte equipo
  maldito o bebe una poción de maná.
- ❌ **Pierdo vida sin parar** → tu equipo pasa la línea del Collapse (175): **desata el Burst**, o
  quítate una maldición. Si es con el Burst activo, es su precio: dura 8 s y nunca te baja de 1.
- ❌ **Después del Burst no genero Energía** → la Corrupción vuelve en 10 s y con ella la Energía:
  desátalo con la carga llena, o acelera el regreso (Hexbinder, Hex Weaver, Lingering Hex).
- ❌ **El Burst no me dejó en cero** → Residual Malice guarda un cuarto.
- ❌ **El Burst no les hace daño a los enemigos** → ya no es una explosión: es poder para tus
  hechizos. Lanza sin parar mientras dura.
- ❌ **Morí arriba** → al revivir empiezas en 0 y la Corrupción vuelve en 10 s. Vitality y Profane
  Ward ayudan a aguantar.

---

## 13. Progresión por jefe — PRE-HARDMODE

> ⚠️ **Antes del Muro NO eres Mago Maldito todavía** — eres un Mago base. No tienes Corrupción ni
> Burst: solo la Energía, **desde que tomas Dark Ritual** (tu maná se vuelve gotas moradas; 3 por
> segundo). **La rama Curse ya es tuya**: sus primeros nodos son daño mágico y penetración para
> cualquier Mago, y la afinidad da daño mágico. Los accesorios malditos no hacen nada hasta el Muro:
> hazlos y guárdalos. **El set Ritualista sí trabaja ya**: su bonus corre desde Dark Ritual. Tu
> único objetivo pre-HM: **subir afinidad de Curse** para salir Mago Maldito.

| Jefe | Arma | Armadura | Accesorios |
|---|---|---|---|
| **King Slime** | **Initiate's Grimoire** (madera + telaraña), o **Vilethorn** / **Crimson Rod** de los orbes y corazones | Vanilla / mineral del mod | Hermes Boots, Cloud in a Bottle |
| **Eye of Cthulhu** | Initiate's Grimoire; Mana Crystals (más maná es más Energía) | Vanilla | Band of Starpower |
| **Eater / Brain** | **Void Rod** / **Eclipse Staff** con sus barras | **Ritualista** (barras + escamas que sueltan): +2 de Energía por segundo y Llama Sombría en tus maldiciones | Hazte el **Cursed Talisman** (Grillete + barras + trozos) y la **Weak Curse** para el Muro |
| **Queen Bee** | **Forbidden Tome** (barras + escamas): estalla contra sus abejas | Ritualista | Hazte la **Blood Curse** para el Muro |
| **Skeletron** | Forbidden Tome | Ritualista | Obsidian Skull |
| **Deerclops** | Forbidden Tome, **Book of Skulls** (Skeletron) | Ritualista | Band of Starpower |
| **Prototype-01** (jefe del mod) | Forbidden Tome / Demon Scythe | Ritualista | Mana Flower, botas + globo |
| **Wall of Flesh** | **Abyssal Codex** (infernal + obsidiana) para el golpe grande, **Demon Scythe** entre cargas | Ritualista | Pociones de Magic Power; al caer, ponte el Talismán y las Curses |

**Cómo invocar a Prototype-01:** el **Corrupted Soul Core** — se lo compras al Eternal por 3 de oro
en cuanto llevas un Soul de clase, o lo crafteas en un yunque con 2 Ancient Battery + 6 Energy
Crystal + 10 Damaged Circuit. Es el cierre de pre-hardmode.

> ✨ **Al matar el Muro con nivel 20 te conviertes en Mago Maldito** y recibes el **Cursed Apprentice Tome (28
> / 20 t, 3 de Energía)**. Aquí empiezan la Corrupción (tus accesorios malditos despiertan), el
> Burst y la otra mitad de los nodos.

---

## 14. Progresión por jefe — HARDMODE

> Ahora SÍ eres Mago Maldito: tienes la Corrupción, el Burst y el Collapse. Los desbloqueos de tu
> mecánica: **Profunda al matar Plantera** (poder del Burst ×1,5, descanso de 7 s), **Perfecta al
> matar Moon Lord** (×2, 5 s). **Regla de oro:** elige tu carga de maldiciones (100-170 es la
> zona), desata el Burst cuando vayas a pegar de verdad, y si tu equipo pasa la línea, desátalo
> antes de que te drene (o, con Pact of Ruin, vive ahí).

| Jefe | Arma | Armadura | Accesorios clave |
|---|---|---|---|
| **Queen Slime** | Cursed Apprentice Tome → **Grimoire of Sin** (mitrilo + almas de noche) | **Hexbinder** (Adamantita/Titanio + almas de noche): la Corrupción vuelve más rápido tras el Burst | Cursed Talisman, Weak y Blood Curse → **Pact Seal** (Talismán + Emblema de Hechicero) |
| **Los Gemelos** | Grimoire of Sin / **Cursed Staff** (+30 % pasado 50), o **Cursed Flames** / **Golden Shower** | Hexbinder | Pact Seal |
| **The Destroyer** | **Tome of the Abyss** (adamantita): estalla entre sus segmentos; con el Burst, tus hechizos los parten | Hexbinder | Pact Seal |
| **Skeletron Prime** | Tome of the Abyss / Cursed Staff | Hexbinder | Pact Seal, **Blighted Heart** si tienes la Piedra Filosofal |
| **Prototype-02** (jefe del mod) | Tome of the Abyss | Hexbinder | Pact Seal / Blighted Heart |
| **Plantera** 🔓 Profunda | **Doom Orb** (clorofita + almas de noche): persigue mientras esquivas | Hexbinder → **Blightweave** tras ella (espectral + almas de noche) | Con ectoplasma, **Ruinstone** (Seal + Heart): los dos en un hueco, 95 de Corrupción |
| **Golem** | **Book of Collapse** (clorofita + almas de miedo): lleva más de 150 de Corrupción; **Shadowbeam Staff** / **Inferno Fork** de la mazmorra | Blightweave → **Ruinsworn** (espectral + Nullsteel + almas de miedo): el Burst más fuerte | Ruinstone |
| **Duke Fishron** | Book of Collapse / Doom Orb | Ruinsworn | Ruinstone. Sus embestidas no dejan quieto a nadie: guarda el Burst para cuando se detiene entre una y otra |
| **Empress of Light** | Book of Collapse | Ruinsworn | Ruinstone, Celestial Emblem |
| **Lunatic Cultist** | Book of Collapse | Ruinsworn | Ruinstone |
| **Pilares** | Book of Collapse — y el Burst cuando cae el escudo | Ruinsworn | Ruinstone |
| **Moon Lord** 🔓 Perfecta | Book of Collapse → tras él, **Scepter of the End** y el **Necronomicon** (luminita + nebulosa): con él en la mano, el poder del Burst +15 % | Ruinsworn | **Eternal Grimoire** → con el Ruinstone y 8 barras lunares, **Covenant of Ruin**: toda la familia en un hueco |

**Cómo invocar a Prototype-02:** el **Awakened Soul Core** — 6 Prototype Core (de Prototype-01) +
3 Almas de Poder + 3 de Vista + 3 de Miedo, en un yunque de Mithril/Oricalco. Después de los tres
mecánicos.

> ✨ **Contra jefes multi-parte (Gemelos, Destructor, Moon Lord):** desata el Burst cuando tengas
> varias partes a tiro: sus 8 s de poder valen para todos tus hechizos, y el Tome of the Abyss o el
> Book of Collapse los reparten.
