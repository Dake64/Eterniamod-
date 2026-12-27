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
cada una dice en su tooltip lo que te cuesta. **Ninguna construye Corrupción**: eso lo hace lo que
llevas puesto. Y **14 armas vanilla con aspecto maldito** también son tuyas (la segunda tabla): con
tu maná convertido, son las únicas mágicas que se lanzan aparte de las del mod.

(Los números, las recetas y lo que hace cada una salen del juego, de la 0.12. **Izquierdo** y
**derecho** son los clics; **mantén**, dejar el clic apretado.)

| Cuándo | Arma | Daño | Qué hace | Cómo se consigue |
|---|---|---|---|---|
| Desde el principio | **Initiate's Grimoire** | 10 · 3 de Energía | **Izquierdo:** Clavos que se quedan en el enemigo y lo maldicen, hasta 5. **Derecho:** Un martillo los hunde todos | 15 Wood + 10 Cobweb |
| Bioma maligno, jungla e Inframundo | **Eclipse Staff** | 8 · 2 de Energía | **Izquierdo:** Un sol negro sobre ti lanza rayos y crece con cada uno. **Derecho:** El sol cae donde apuntas | 10 Demonite/Crimtane Bar |
| Bioma maligno, jungla e Inframundo | **Void Rod** | 20 · 6 de Energía | **Izquierdo:** Atraviesa a 3 enemigos y los arrastra. **Derecho:** Abre una boca del vacío: entra por una y sale por la otra | 8 Demonite/Crimtane Bar + 15 Cobweb |
| Bioma maligno, jungla e Inframundo | **Forbidden Tome** | 16 · 8 de Energía | **Mantén el izquierdo:** Se abren unas fauces bajo el cursor; suelta y se cierran | **Initiate's Grimoire** + 1 Vilethorn/Crimson Rod + 6 Shadow Scale/Tissue Sample |
| Bioma maligno, jungla e Inframundo | **Abyssal Codex** | 41 · 18 de Energía | **Izquierdo:** Un cráneo lento que crece al volar. **Derecho:** Muerde justo donde está | **Forbidden Tome** + 1 Water Bolt/Book of Skulls/Demon Scythe + 10 Hellstone Bar |
| Inicio del hardmode | **Cursed Apprentice Tome** | 40 · 3 de Energía | **Izquierdo:** Cada hechizo es una palabra: ALTO, CAE, RÓMPETE. **Derecho:** Trágate una palabra y di la siguiente | Tu regalo al despertar |
| Inicio del hardmode | **Grimoire of Sin** | 51 · 6 de Energía | **Izquierdo:** Salta entre enemigos y gira la rueda de los siete pecados. **Derecho:** Comete el pecado que está arriba | **Initiate's Grimoire** + 10 Mythril/Orichalcum Bar + 6 Soul of Night |
| Inicio del hardmode | **Cursed Staff** | 57 · 8 de Energía | **Izquierdo:** Las llamas se quedan donde apuntas: dibuja un círculo y se cierra. **Derecho:** Cierra el círculo ya | **Void Rod** + 10 Mythril/Orichalcum Bar + 10 Soul of Night |
| Inicio del hardmode | **Tome of the Abyss** | 64 · 10 de Energía | **Mantén el izquierdo:** Tres tentáculos sujetan a los enemigos y aprietan | **Abyssal Codex** + 1 Cursed Flames/Golden Shower + 8 Adamantite/Titanium Bar |
| Tras los jefes mecánicos | **Doom Orb** | 32 · 12 de Energía | **Izquierdo:** Suelta una bestia encadenada: 3 mordiscos por hechizo. **Derecho:** Tráela de vuelta con lo que haya mordido | **Eclipse Staff** + 10 Chlorophyte Bar + 8 Soul of Night |
| Tras los jefes mecánicos | **Book of Collapse** | 80 · 14 de Energía | Dos páginas gigantes se cierran sobre el enemigo y atraen a los demás | **Tome of the Abyss** + 10 Chlorophyte Bar + 8 Soul of Fright |
| Tras el Moon Lord | **Scepter of the End** | 105 · 16 de Energía | **Izquierdo:** Un reloj de arena sobre cada enemigo: al golpe 10 cae una hoja. **Derecho:** Caen todas las sentencias a la vez | **Cursed Staff** + 10 Luminite Bar + 6 Nebula Fragment |
| Tras el Moon Lord | **Necronomicon of Eternia** | 130 · 18 de Energía | **Izquierdo:** Lo que mata se levanta como un espectro que caza. **Derecho:** Con 100 de Corrupción: un dominio donde nada falla | **Book of Collapse** + **Scepter of the End** + 1 Nebula Arcanum + 12 Luminite Bar |

Lo que dejan (el charco, las llamas, los clavos, el espectro) también es maldición: le llegan la
Corrupción, el árbol, las marcas del Hex y la Llama sombría del Ritualist.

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

**Armaduras:** una escalera: cada set tuyo **se hace con el anterior**. Las piezas sirven a
cualquier Mago; el bono de las tres, desde el segundo set, solo funciona siendo Mago Maldito. Los
seis de los metales del mod (Soulstone, Animite, Revenite, Wraithite, Aetherium y Nullsteel) sirven
a **cualquier clase**:

| Cuándo | Set | Defensa | Las piezas | Con las tres | De qué se hace |
|---|---|---|---|---|---|
| Desde el principio | **Soulstone** | 10 | +2% de crítico / +2% de daño / +5% de velocidad al moverte | +6% de daño para la clase de tu Alma | 33 Soulstone Bar |
| Desde el principio | **Animite** | 16 | +4% de crítico / +4% de daño / +8% de velocidad al moverte | +10% de daño para la clase de tu Alma y +2 de defensa | el set Soulstone + 27 Animite Bar |
| Bioma maligno, jungla e Inframundo | **Ritualist** | 14 | +6% de crítico mágico y +40 de maná máximo / +8% de daño mágico y +40 de maná máximo / +40 de maná máximo y +8% de velocidad al moverte | Con Energía Maldita: recuperas 2 más por segundo, y tus hechizos de maldición dejan Llama sombría | 36 Demonite/Crimtane Bar + 24 Shadow Scale/Tissue Sample |
| Bioma maligno, jungla e Inframundo | **Revenite** | 22 | +6% de crítico / +6% de daño / +10% de velocidad al moverte | +14% de daño y +5% de crítico para la clase de tu Alma, y +4 de defensa | el set Animite + 33 Revenite Bar |
| Inicio del hardmode | **Hexbinder** | 27 | +6% de daño mágico y +4% de crítico mágico / +9% de daño mágico / +5% de crítico mágico y +6% de velocidad al moverte | Tras un Burst tu Corrupción vuelve un 20% más rápido, y recuperas 1 Energía más por segundo | el set Ritualist + 25 Adamantite/Titanium Bar + 20 Soul of Night |
| Inicio del hardmode | **Wraithite** | 36 | +6% de crítico / +7% de daño / +3% de crítico y +10% de velocidad al moverte | +16% de daño para la clase de tu Alma y +4 de defensa | 48 Wraithite Bar |
| Inicio del hardmode | **Aetherium** | 46 | +8% de crítico / +9% de daño / +4% de daño y +12% de velocidad al moverte | +22% de daño y +6% de crítico para la clase de tu Alma, y +6 de defensa | el set Wraithite + 33 Aetherium Bar |
| Tras los jefes mecánicos | **Nullsteel** | 58 | +10% de crítico / +12% de daño / +5% de daño y +14% de velocidad al moverte | +30% de daño y +10% de crítico para la clase de tu Alma, y +8 de defensa | el set Aetherium + 40 Nullsteel Bar |
| Tras Plantera | **Blightweave** | 30 | +8% de daño mágico y +60 de maná máximo / +16% de daño mágico y +60 de maná máximo / +8% de crítico mágico y +8% de velocidad al moverte | +40 de Corrupción puesta, y el Collapse empieza 10 puntos más arriba | el set Hexbinder + 31 Spectre Bar + 32 Soul of Night |
| Tras Plantera | **Ruinsworn** | 43 | +12% de daño mágico y +6% de crítico mágico / +14% de daño mágico y +20 de vida máxima / +8% de crítico mágico y +10% de velocidad al moverte | El poder de tu Burst es un 15% más fuerte, dura un 15% más y devuelve 20 Energía más | el set Blightweave + 21 Spectre Bar + 21 Nullsteel Bar + 20 Soul of Fright |

**El Ritualist es la armadura del camino maldito antes del Muro**, y su bono pide la Energía (Dark
Ritual). Ya como Mago Maldito, esos +2 solo corren con Corrupción, como toda tu regeneración (§4).

**Accesorios — la familia de la maldición:** se funden, y la pieza fundida da lo de sus partes en
**un solo hueco** más su propio regalo (y no se lleva junto a lo que absorbió). La tabla acaba con
los que sirven a toda tu clase:

```
Cursed Talisman ─┬─ Pact Seal ───────┐
                 └─ Blighted Heart ──┴─ Ruinstone ─┐
Eternal Grimoire ──────────────────────────────────┴─ Covenant of Ruin
```

| Accesorio | Qué hace | De qué se hace |
|---|---|---|
| **Weak Curse** | Solo ata a un Cursed Mage. +20 de Corrupción puesta. Maldición: -2 de defensa | 5 Rotten Chunk + 1 Fallen Star |
| **Blood Curse** | Solo ata a un Cursed Mage. +45 de Corrupción puesta. Maldición: -20 de vida máxima | 5 Vertebra + 3 Fallen Star |
| **Cursed Talisman** | Solo ata a un Cursed Mage. +25 de Corrupción puesta. Maldición: -10% de velocidad al moverte | 1 Shackle + 8 Demonite/Crimtane Bar + 6 Rotten Chunk |
| **Pact Seal** | Solo ata a un Cursed Mage. +60 de Corrupción puesta. Maldiciones: -10% de velocidad al moverte; las pociones de vida curan un 25% menos | **Cursed Talisman** + 1 Sorcerer Emblem + 12 Soul of Night |
| **Blighted Heart** | Solo ata a un Cursed Mage. +60 de Corrupción puesta. Maldiciones: -10% de velocidad al moverte; -30 de vida máxima | **Cursed Talisman** + 1 Philosopher's Stone + 12 Soul of Fright |
| **Ruinstone** | Solo ata a un Cursed Mage. +95 de Corrupción puesta. Maldiciones: -10% de velocidad al moverte; las pociones de vida curan un 25% menos; -30 de vida máxima | **Pact Seal** + **Blighted Heart** + 10 Ectoplasm |
| **Covenant of Ruin** | +14% de daño mágico, +60 de maná máximo. Cursed Mage: +130 de Corrupción puesta. Maldiciones (solo del Cursed Mage): -10% de velocidad al moverte; las pociones de vida curan un 25% menos; -30 de vida máxima | **Ruinstone** + **Eternal Grimoire** + 8 Luminite Bar |
| **Soul of Ember** | Para cualquier Mago. +6% de daño mágico, +40 de maná, y el maná vuelve más rápido | 12 Fallen Star + 8 Silver/Tungsten Bar, o lo vende el Eterno |
| **Crown Shard** | Para cualquier Mago. +6% de daño mágico, +4% de crítico mágico. Cuando te golpean, su runa despierta: durante 3 s tus hechizos cuestan la mitad | Cae de Prototype-01 (siempre) |
| **Eternal Grimoire** | La pieza final del Mago: sirve a todas sus mecánicas a la vez (elementos, Corrupción, el peaje de los no muertos y el pozo, que pesa un 5% más). Con el Infinity Loop, la Ruinstone o el Elemental Nexus forja un pacto | **Soul of Ember** + 1 Avenger Emblem + 12 Luminite Bar |
| **Inkwell of Stars** | Para cualquier Mago. +4% de crítico mágico, +20 de maná. Un enemigo que muere por tu magia devuelve 20 de maná, una vez por segundo como mucho | 1 Black Ink + 8 Fallen Star + 8 Revenite Bar |
| **Leyline Lantern** | Para cualquier Mago. +10% de daño y +4% de crítico mágico, +40 de maná. Lo mismo que el Inkwell; y si te quedas quieto un segundo encuentras la línea ley: +10% de daño mágico y el maná vuelve mucho más rápido hasta que te muevas | **Inkwell of Stars** + 1 Sorcerer Emblem + 12 Crystal Shard + 8 Soul of Light |
| **Starfall Astrolabe** | Para cualquier Mago. +10% de daño y +6% de crítico mágico, +60 de maná. Lo mismo que la Lantern, y cada 120 de maná o de Energía Maldita que gastas cae una estrella sobre el último enemigo que tocaste, con el 12% de los hechizos que la alimentaron | **Leyline Lantern** + 6 Beetle Husk + 8 Ectoplasm |
| **Vellum Wings** | Para cualquier Mago. Vuelo y caída lenta. Cuando se acaba el vuelo, sigue pulsando Saltar: beben tu maná 1 segundo más | 20 Soul of Flight + 1 Spell Tome + 10 Crystal Shard |
| **Starwritten Wings** | Para cualquier Mago. Vuelo y caída lenta. Cuando se acaba el vuelo, sigue pulsando Saltar: beben tu maná 2 segundos más | **Vellum Wings** + 15 Fallen Star + 8 Ectoplasm |
| **Winged Terraspark Boots** | Las Terraspark Boots y el par de alas que quieras (de Terraria, de Eternia o de otro mod) en un solo hueco: hacen todo lo de las dos y se ven tus alas. Júntalas con otro par para cambiarlas: te devuelven las que tenían | 1 Terraspark Boots + 1 any wings + 5 Soul of Might + 5 Soul of Sight + 5 Soul of Fright |
| **Fourfold Wings** | Cuatro alas, una de cada Alma. Hacen lo de las cuatro: el picado (170 de daño en 11 casillas), 2 s más de vuelo con maná, quedarte quieto en el aire, +10% de crítico a distancia en el aire y más vuelo por cada hueco de invocación | **Meteorfall Wings** + 8 Refined Prototype Core + 10 Luminite Bar + 20 Soul of Flight |

  **Cada uno da Corrupción y una maldición, nada más** (desde el 30-09-2026; antes daban Energía,
  daño y bonos del Burst). **Las dos cosas solo afectan al Mago Maldito**: antes del Muro no hacen
  nada, ni bien ni mal.

**Cuenta hasta 200:** pasado 175 entras en el Collapse (§5). Tú eliges cuántas maldiciones llevas.

**Vanilla que cuenta:** todo el daño mágico y de "todo" (Sorcerer / Celestial Emblem, Avenger /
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
Forbidden Tome abre sus fauces bajo el grupo, el Tome of the Abyss sujeta a tres, el Grimoire of Sin
salta de uno a otro y el Book of Collapse los junta; la bestia del Doom Orb te los trae a rastras.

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

| Jefe | Armas | Armadura | Accesorios | Cómo |
|---|---|---|---|---|
| **King Slime** | Initiate's Grimoire (10) | Soulstone (10) | Soul of Ember, Hermes Boots, Cloud in a Bottle | Súbete a una plataforma y dispárale hacia abajo |
| **Eye of Cthulhu** | Initiate's Grimoire (10) | Animite (16) | Soul of Ember, Band of Starpower | Dispara mientras flota y corre de lado cuando embiste |
| **Eater / Brain** | Void Rod (20), Eclipse Staff (8) | Animite (16) | Soul of Ember, Band of Regeneration | Devorador: dispara a lo largo de su cuerpo. Cerebro: primero los Creepers |
| **Queen Bee** | Forbidden Tome (16), Void Rod (20) | Ritualist (14) | Soul of Ember, Mana Flower | Esquiva sus embestidas arriba y abajo, y dispara mientras flota |
| **Skeletron** | Abyssal Codex (41), Forbidden Tome (16) | Ritualist (14) | Soul of Ember, Mana Flower, Obsidian Skull | Primero las manos, luego la cabeza. Acaba antes del amanecer |
| **Deerclops** | Abyssal Codex (41), Forbidden Tome (16) | Ritualist (14) | Soul of Ember, Mana Flower, Obsidian Shield | No corras lejos: lejos de todos no se le puede hacer daño |
| **Prototype-01** | Abyssal Codex (41), Forbidden Tome (16) | Ritualist (14) | Soul of Ember, Mana Flower, Lightning Boots | Copia TU clase. Sus ataques van en orden y luego descansa con el núcleo al aire: dispárale ahí |
| **Wall of Flesh** | Abyssal Codex (41), Forbidden Tome (16) | Ritualist (14) | Soul of Ember, Crown Shard, Magic Power and Mana Regeneration Potions | Un puente largo por el Inframundo; apunta a los ojos |

**Cómo llamar a Prototype-01:** con el **Corrupted Soul Core**. Lo vende el Eterno por 3 de oro en
cuanto llevas un Alma de clase, o se fabrica en un yunque (2 Ancient Battery + 6 Energy Crystal + 10
Damaged Circuit). Es **cuatro jefes en uno**: toma la forma de TU Alma, así que a ti te sale con una
corona y hechizos, como un Mago. Sus ataques van siempre **en el mismo orden** y al final descansa
**con el núcleo al aire**: ese es tu momento.

**Lo que suelta:** Prototype Core, Soul Alloy, el Soulforged Sabre, el accesorio de su forma (para
ti, **Crown Shard**) y el **Prototype Learning Module**, que da **+5 % de experiencia para siempre**
(uno por personaje).

> ✨ **Al matar el Muro con nivel 20 te conviertes en Mago Maldito** y recibes el **Cursed Apprentice Tome (40
> / 20 t, 3 de Energía)**. Aquí empiezan la Corrupción (tus accesorios malditos despiertan), el
> Burst y la otra mitad de los nodos.

---

## 14. Progresión por jefe — HARDMODE

> Ahora SÍ eres Mago Maldito: tienes la Corrupción, el Burst y el Collapse. Los desbloqueos de tu
> mecánica: **Profunda al matar Plantera** (poder del Burst ×1,5, descanso de 7 s), **Perfecta al
> matar Moon Lord** (×2, 5 s). **Regla de oro:** elige tu carga de maldiciones (100-170 es la
> zona), desata el Burst cuando vayas a pegar de verdad, y si tu equipo pasa la línea, desátalo
> antes de que te drene (o, con Pact of Ruin, vive ahí).

| Jefe | Armas | Armadura | Accesorios | Cómo |
|---|---|---|---|---|
| **Queen Slime** | Cursed Apprentice Tome (40), Grimoire of Sin (51) | Hexbinder (27) | Cursed Talisman, Blood Curse, Wings, Sorcerer Emblem | Ten una plataforma por encima de ella; a media vida vuela |
| **The Twins** | Cursed Staff (57), Grimoire of Sin (51) | Hexbinder (27) | Pact Seal, Blood Curse, Wings, Sorcerer Emblem | De uno en uno: primero Retinazer, que nunca deja de disparar |
| **The Destroyer** | Tome of the Abyss (64), Cursed Staff (57) | Hexbinder (27) | Pact Seal, Blood Curse, Celestial Cuffs | Lo que atraviesa le da a muchos segmentos. Sus sondas sueltan corazones |
| **Skeletron Prime** | Tome of the Abyss (64), Cursed Staff (57) | Hexbinder (27) | Pact Seal, Blood Curse, Celestial Cuffs, Sorcerer Emblem | Ve a la cabeza, los brazos pueden esperar. Solo de noche |
| **Prototype-02** | Book of Collapse (80), Doom Orb (32) | Hexbinder (27) | Pact Seal, Blighted Heart, Celestial Emblem | Se despierta con el Awakened Soul Core, cuando han caído los 3 jefes mecánicos |
| **Plantera** | Book of Collapse (80), Doom Orb (32) | Hexbinder (27) | Pact Seal, Blighted Heart, Celestial Emblem, Charm of Myths | Cava una arena ancha en la jungla subterránea antes de romper el bulbo |
| **Golem** | Book of Collapse (80), Doom Orb (32) | Blightweave (30) | Ruinstone, Celestial Emblem, Ankh Shield | Casi no se mueve: aléjate de sus puños |
| **Duke Fishron / Empress of Light** | Book of Collapse (80), Doom Orb (32) | Ruinsworn (43) | Ruinstone, Celestial Stone, Master Ninja Gear | Duque: en la playa, corre en círculos. Emperatriz: solo de noche |
| **Lunatic Cultist + Pillars** | Book of Collapse (80), Doom Orb (32) | Ruinsworn (43) | Ruinstone, Celestial Shell, Celestial Emblem | Nunca les des a sus copias. Luego los 4 Pilares: mata a sus ejércitos para bajar los escudos |
| **Moon Lord** | Book of Collapse (80) | Ruinsworn (43) | Ruinstone, Celestial Shell, Ankh Shield | Dale a cada ojo mientras está abierto: las manos, la cabeza y luego el núcleo |
| **After the Moon Lord** | Scepter of the End (105), Necronomicon of Eternia (130) | Ruinsworn (43) | Eternal Grimoire, Covenant of Ruin | La Luminite y los fragmentos de los Pilares hacen tus últimas piezas |

**Cómo llamar a Prototype-02:** con el **Awakened Soul Core**. En hardmode lo vende el Eterno por 12
de oro, o se fabrica con 6 Prototype Core + 3 Soul of Might + 3 Soul of Sight + 3 Soul of Fright.
Suelta el Refined Prototype Core y el Soulforged Greatsaber.

> ✨ **Contra jefes multi-parte (Gemelos, Destructor, Moon Lord):** desata el Burst cuando tengas
> varias partes a tiro: sus 8 s de poder valen para todos tus hechizos, y el Grimoire of Sin o el
> Book of Collapse los reparten.
