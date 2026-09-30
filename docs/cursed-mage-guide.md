# Guía del Mago Maldito (Cursed Mage)

Guía completa para jugar al Mago Maldito de cero, como si vieras un vídeo de cómo se juega.
Todos los números salen del código a fecha de esta guía; si el balance se ajusta, revísalos.

> Estado al 24-09-2026: **pase completo hecho, EN PROGRESO hasta que se juegue.** La Corrupción
> con su Burst en la tecla de habilidad y el Collapse que drena, la rama Curse escrita hasta su
> keystone (PACT OF RUIN), la escalera de tres sets, la familia de accesorios que se funde y el
> arsenal que imprime su precio están en la 0.6. Los números son la primera propuesta: nadie los
> ha jugado todavía. **Lo primero a mirar:** la economía de Energía de las armas grandes.
>
> 30-09-2026: **Dark Ritual, el primer nodo de la rama Curse, desbloquea la Energía Maldita**, y la
> Energía **es tu maná**: la barra de maná se vuelve **gotas moradas** en vez de estrellas (§1).

---

## 1. Qué eres

El Mago Maldito es el Mago cuyo **poder y veneno son lo mismo**. Lanzas hechizos de maldición, y
cada uno te corrompe un poco más: la Corrupción te hace pegar más fuerte y lanzar más rápido, y
a la vez te quita defensa, vida y aguante. Tu identidad es:
**lanzar → subir la Corrupción → pegar más fuerte cuanto más corrupto → detonarla con el CURSED
BURST antes de que te consuma.**

- **La Energía Maldita se desbloquea con Dark Ritual**, el primer nodo de la rama Curse: **tu maná
  se convierte en ella**. La barra de maná se vuelve **gotas moradas** en vez de estrellas (en los
  tres estilos: Classic, Fancy y Bars), y al tomarlo lo ves: **CURSED ENERGY** sobre ti.
  - Es el mismo depósito: su máximo es tu **maná máximo** (los Mana Crystal, Focus y el equipo de
    maná la suben) y **las pociones de maná la rellenan**.
  - **No se regenera como el maná**: la regeneración normal (y la Banda, la poción y el Cristal
    Arcano que la suben) no la toca. Vuelve a su ritmo: **3 por segundo** antes de promover, y ya
    promovido **solo de la Corrupción**: cuanta más tengas, más genera, y **con 0 no genera nada**
    (§4). Aparte, los reembolsos.
  - **Las armas de maldición solo se lanzan con ella**: sin Dark Ritual no disparan, y su tooltip
    te dice por qué. Un Mago que promovió a otra subclase (Infinito, Elementalista…) conserva su
    maná normal y no las puede usar.
  - **Todo hechizo la gasta**: las armas mágicas normales (vanilla o del mod) también. Se llevan
    el daño que da la Corrupción, pero **no la construyen**.
- **La Corrupción** va de 0 a 200 y solo existe una vez promovido (§4). Cada punto es daño mágico,
  velocidad de lanzamiento y regeneración de Energía; cada punto cuesta defensa, vida máxima y
  daño recibido. **Pasado 175, el Collapse te drena la vida** (§5).
- **La Q, desde 25 de Corrupción, detona el CURSED BURST** (§5): una explosión a tu alrededor por
  los puntos gastados, con Llama Sombría; vacía lo que lanzaste y te devuelve Energía.
- Al promover ganas además **+20 % de daño mágico** y **−20 de vida máxima** fijos.
- Lo verás todo: sobre tu cabeza hay **un frasco con corcho que se llena**: lo que llevas puesto en
  morado oscuro (no se vacía), lo que lanzaste en morado vivo, y la **línea del Collapse marcada
  en el vidrio**; pasada la línea, todo se pone rojo y late. Al lado, un frasquito con tu Energía
  (la misma que las gotas moradas de la barra de maná);
  arriba **BURST READY**, `BURST IN 4.2 s` o **COLLAPSE**; abajo lo que te está haciendo
  (`+25% MAGIC  -5 DEF  -20 LIFE`), o `NO CORRUPTION, NO ENERGY` si estás en 0. En el cuerpo: sombra y llama sombría desde la mitad, sangre
  en el Collapse. En multijugador los demás ven tu Burst.

## 2. Cómo te conviertes en Mago Maldito

**Antes de hardmode NO eres Mago Maldito** — eres un Mago base. Te conviertes al **matar el Muro
de Carne**, y la subclase la decide tu **afinidad más alta** entre las del Mago (Elemental,
**Curse**, Infinity, Shadow, Arcane).

- Para salir Mago Maldito, tu **afinidad de Curse** debe ser la mayor.
- La subes gastando puntos de pasiva en la **rama Curse** del árbol del Mago.
- Antes del Muro, habla con el **Eternal → "Read my soul"**: te dice hacia qué subclase vas.

> **Durante todo pre-hardmode: sube la rama Curse.** Es lo que garantiza salir Mago Maldito — y
> **ya trabaja antes de la promoción**: su primer nodo, **Dark Ritual, convierte tu maná en
> Energía Maldita** (sin él, las armas de maldición no se lanzan), sus primeros nodos dan daño
> mágico, penetración y crítico a cualquier Mago, y la afinidad da **+0,18 % de daño mágico por
> punto** (hasta +18 %). Lo que la promoción añade es la Corrupción, el Burst y la otra mitad de
> cada nodo.

## 3. ⚙️ Configuración obligatoria (no te la saltes)

tModLoader **no asigna la tecla de skill automáticamente**. Ve a
`Esc → Controles → "Class Skill"`. Si está en blanco, asígnale una tecla. Sin esto, el Burst no
sale nunca y parece roto. *(Es el error #1 de todo el mundo.)*

El Burst tenía una tecla propia (**V**, "Cursed Burst") hasta el 24-09-2026: ya no existe. **Es tu
Class Skill**, la misma tecla que usa toda subclase.

La tecla **P** abre tu menú (Soul / Stats / Passives / Codex en pestañas).

## 4. La Corrupción — cómo sube y qué hace

Escala de **0 a 200**, en dos partes:

| Qué | Cuánto |
|---|---|
| Cada hechizo de maldición (ya promovido) | lo que diga el arma: de **1** (Cursed Apprentice Tome) a **10** (Necronomicon); cada arma lo imprime en su tooltip |
| Doom Orb | **+1** por cada golpe del orbe |
| Lo que llevas puesto (accesorios, sets) | un **suelo que nunca baja**; cuenta **hasta 100** (la mitad de arriba solo se alcanza lanzando) |
| Silencio | lo lanzado baja **1 por segundo** (Lingering Hex: 1 cada 2 s) |

Hex Weaver (+15 %), Hexbinder (+20 %) y el Pact Seal / Ruinstone / Covenant (+10 %) hacen que
cada lanzamiento dé más.

**Lo que te da, por punto:** +0,25 % de daño mágico (Cursed Blood: +0,375 %), +0,1 % de velocidad
de lanzamiento (Doom Bringer: +0,15 %), y **Energía más rápido**:

| Corrupción | 0 | 1-25 | 26-50 | 51-75 | 76-100 | 101-150 | 151+ |
|---|---|---|---|---|---|---|---|
| Energía por segundo | **0** | 1 | 2 | 4 | 6 | 8 | 12 |

(más Dark Ritual +1, Unholy Vigor +2, Hexbinder +1, la familia del Talismán +1 y cada hito +1,
**siempre que tengas Corrupción**). **La Energía no se genera sola: con 0 de Corrupción no vuelve
nada, ni los bonos.** La Corrupción que llevas puesta cuenta y nunca baja, así que el equipo
maldito te deja siempre algo de Energía. Antes de promover (desde Dark Ritual), como aún no existe
la Corrupción, vuelve a **3 por segundo** fijos. La regeneración normal del maná nunca la toca; las
pociones de maná sí la rellenan.

**Lo que te cuesta, por punto:** −1 de defensa cada 20 (Withering Curse: la mitad), −1 de vida
máxima cada 5 (Soul Rot: cada 8), y un 0,15 % más de daño recibido (Profane Ward: la mitad). A 100
de Corrupción: **+25 % magia, +10 % velocidad, −5 defensa, −20 vida, +15 % daño recibido.**

## 5. La Q — el Cursed Burst (y el Collapse)

**CURSED BURST** (Q con 25 de Corrupción o más):

- Golpea a **todo enemigo a tu alrededor** por **40 + 4 por punto de Corrupción** (a 100: 440; a
  200: 840), le pone **Llama Sombría 4 s**, en un anillo de **220 + 1 píxel por punto** (a 100:
  unas 20 casillas; a 200: 26). El anillo de partículas llega justo al borde: **ves el alcance**.
- **Vacía la Corrupción que lanzaste** (lo que llevas puesto se queda; Residual Malice guarda un
  cuarto) y **te devuelve 40 de Energía** (Malediction: 70; +20 con el Blighted Heart / Ruinstone
  / Covenant, +20 con Sovereign of Ruin, +20 con Ruinsworn).
- La tecla **descansa 10 s** (7 s desde Plantera, 5 s desde Moon Lord; Dark Reprieve −2 s).
- Su daño es **fijo**: no lo suben tus bonos de daño, sino sus multiplicadores: el Necronomicon
  en la mano ×1,5, Blight ×1,5, Cataclysmic Pact +20 %, la familia +25 %, Ruinsworn +25 %, el nivel
  (§6) y PACT OF RUIN ×2 desde encima de la línea.

Siempre te avisa qué pasa:
- `CORRUPTION 12/25` → te falta Corrupción
- `ON COOLDOWN` → la tecla está descansando
- `CURSED BURST` → ¡detonada!

**EL COLLAPSE:** desde **175** de Corrupción (190 con Malediction; Blightweave y el Ruinstone /
Covenant la suben 10 cada uno) la maldición **te drena 24 de vida por segundo**, atravesando
cualquier defensa y sin frames de invencibilidad (el Covenant of Ruin lo deja en la mitad). Se
baja con el Burst. Si mueres así, el mensaje lo dice; al morir, lo lanzado se vacía.

## 6. Los 3 niveles de tu mecánica (crecen con el mundo)

| Nivel | Se desbloquea | Daño del Burst | Alcance | Descanso de la Q |
|---|---|---|---|---|
| **Despierta** | Muro de Carne | ×1 | ×1 | 10 s |
| **Profunda** | Plantera | **×1,5** | **×1,3** | **7 s** |
| **Perfecta** | Moon Lord | **×2** | **×1,6** | **5 s** |

En Perfecta, detonar una carga peligrosa **limpia la sala que la provocó**.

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
| Blight | 3 | +8 % daño mágico · el Burst pega un 50 % más |
| Malediction | 4 | +8 % crítico mágico · el Burst devuelve 70 (no 40) y el Collapse empieza en 190 |
| **Hex Weaver** | 4 | +3 % daño mágico · cada lanzamiento da un 15 % más de Corrupción |
| **Lingering Hex** | 4 | +4 penetración · lo lanzado baja la mitad de rápido |
| **Unholy Vigor** | 5 | +20 vida máxima · +2 de Energía por segundo |
| **Black Sacrament** | 5 | +8 % daño mágico · desde 100 de Corrupción, +10 % daño mágico |
| **Grave Tithe** | 5 | +4 % crítico mágico · cada muerte mágica devuelve 6 de Energía |
| **Cataclysmic Pact** | 6 | +5 penetración · el Burst pega un 20 % más |
| **Widening Doom** | 6 | +5 % daño mágico · el Burst llega un 20 % más lejos |
| **Profane Ward** | 6 | +4 defensa · el daño extra que recibes por la Corrupción se reduce a la mitad |
| **Dark Reprieve** | 7 | +20 vida máxima · el Burst descansa 2 s menos |
| **Residual Malice** | 7 | +5 % daño mágico · un cuarto de lo lanzado sobrevive al Burst |
| **Sovereign of Ruin** | 7 | +4 % crítico mágico · el Burst también pone Cursed Inferno y devuelve 20 de Energía más |
| **Pact of Ruin** (keystone) | 8 | Encima de la línea del Collapse tus hechizos pegan un **30 %** más, y un Burst detonado desde ahí pega **el doble** |

Los ocho primeros cuestan 19 puntos; los once nuevos 62 y la keystone 8: **89 en total**.

**Orden sugerido:** **Dark Ritual el primero** (sin él no tienes Energía), los ocho primeros
antes del Muro (daño y penetración para cualquier Mago),
luego **Hex Weaver** y **Unholy Vigor** en cuanto promuevas (subir y tener Energía es todo al
principio), **Black Sacrament** (desde 100 ya pagas), **Cataclysmic Pact**, **Widening Doom** y
**Dark Reprieve** cuando el Burst sea tu golpe grande (Plantera), **Profane Ward** si pasas mucho
tiempo arriba, y la keystone al final. **Pact of Ruin no tiene precio fijo**: el precio es el
propio Collapse. (La vieja era "+30 % daño mágico, −40 de vida" para cualquier Mago; si la tenías
comprada en el árbol viejo, al cargar la partida se te devuelven sus 5 puntos y se vuelve a
comprar en la cima.)

## 8. Stats — qué subir

**Afinidad de Curse primero** (define la subclase y da daño mágico). Después **Power** (+0,25 % de
daño de todo por punto: multiplica tus hechizos, aunque **no el Burst**, que tiene daño fijo) y
**Vitality** (+3 de vida y +0,05 % de reducción de daño por punto): la Corrupción te come vida y el
Collapse te la drena. **Precision** también sirve (+0,1 % de crítico por punto). **Focus** da +3 de
maná máximo por punto, y tu maná es tu Energía: sube tu Energía máxima (su regeneración de maná no
te sirve).

## 9. Armas por etapa — el arsenal maldito

Las armas de maldición gastan **Energía Maldita** (tu maná desde Dark Ritual; sin él no se lanzan):
cada una imprime en su tooltip lo que te cuesta un lanzamiento, lo que devuelve un golpe y la
Corrupción que construye. Todas se craftean (menos la recompensa de promoción).

| Etapa | Arma (receta) | Daño · Energía · ritmo | Corrupción | Firma |
|---|---|---|---|---|
| Inicio | **Initiate's Grimoire** (15 madera + 10 telaraña, mesa) | 11 · 3 · 22 t | — | devuelve 2 de Energía por golpe |
| Mal (barras) | **Void Rod** (8 barras del mal + 15 telaraña, yunque) | 17 · 6 · 24 t | — | atraviesa 3; devuelve 2 por golpe |
| Mal (barras) | **Eclipse Staff** (10 barras del mal, yunque) | 8 · 2 · 8 t | — | un chorro rápido: cada proyectil paga su Energía |
| Mal (escamas) | **Forbidden Tome** (8 barras + 6 escamas/muestras, yunque) | 20 · 8 · 28 t | — | estalla al golpear (mitad de daño a 6 casillas); devuelve 2 + 1 por enemigo atrapado |
| Infierno | **Abyssal Codex** (12 infernal + 8 obsidiana, yunque) | 34 · 18 · 26 t | — | el golpe grande de pre-HM: unos pocos lanzamientos por carga |
| Promoción | **Cursed Apprentice Tome** (recompensa del Muro) | 28 · 3 · 20 t | +1 | devuelve 2 por golpe |
| Primeras almas | **Grimoire of Sin** (12 mitrilo/oricalco + 6 almas de noche) | 51 · 6 · 20 t | +2 | devuelve 3 por golpe |
| Primeras almas | **Cursed Staff** (12 mitrilo/oricalco + 10 almas de noche) | 57 · 8 · 22 t | +3 | +30 % de daño con más de 50 de Corrupción |
| Adamantita | **Tome of the Abyss** (12 adamantita/titanio + 10 almas de noche) | 66 · 10 · 26 t | +4 | estalla al golpear, contra grupos |
| Clorofita | **Doom Orb** (12 clorofita + 8 almas de noche) | 42 · 12 · 30 t | +1 por golpe | un orbe que persigue 5 s y golpea cada medio segundo; +0,4 % de daño por punto (+80 % a 200) |
| Clorofita + terror | **Book of Collapse** (14 clorofita + 8 almas de miedo) | 80 · 14 · 24 t | +5 | +50 % de daño con más de 150 |
| Moon Lord | **Scepter of the End** (12 luminita + 6 nebulosa, Manipulador Antiguo) | 97 · 16 · 22 t | +8 | atraviesa 2; +0,3 % por punto (+60 % a 200) |
| Moon Lord | **Necronomicon of Eternia** (Scepter + 15 luminita + 8 nebulosa) | 119 · 18 · 20 t | +10 | atraviesa 2; +0,4 % por punto (+80 %); **en la mano, el Burst ×1,5** |

Los tiempos son ticks por lanzamiento (60 = 1 s). La Weak Curse le quita 1 de Energía a cada
lanzamiento (nunca menos de 1) y la Blood Curse les suma un 10 % de daño, a cualquier Mago.

**La Energía es la correa:** con poca Corrupción las armas grandes se lanzan poco; arriba (con los
nodos, el equipo y el reembolso del Burst) se lanzan la mayor parte del tiempo. Ya no hay una
segunda reserva: un bastón de maná gasta la misma Energía. **Truco:** más maná máximo es más
Energía (Mana Crystal, Focus, Band of Starpower), y una poción de maná la rellena de golpe.

> **Contra qué jefe rinde cada arma lo dice el Códice:** en la pestaña **BY RARITY** de cada
> jefe, la columna **TIME** es cuánto tardaría el arma que llevas en la mano en matarlo.

## 10. Armadura y accesorios

- **Pre-HM:** el set de Mago del mod es **Emberweave**: su **+maná máximo es más Energía**, pero su
  regeneración no la toca y su −14 % de coste de maná no toca a las armas de maldición. O vanilla
  de mago (Jungle, Meteor).
- **Hardmode — la escalera del Mago Maldito (tres sets):** cada uno toca **una parte distinta
  del bucle**, y el bonus de set solo funciona si eres Mago Maldito (las piezas dan poder de Mago
  a cualquiera).
  1. **Hexbinder** (10/14/12 Adamantita o Titanio + 6/8/6 Almas de Noche; 27 def, rareza rosa) —
     *la subida*: cada lanzamiento da un **20 % más de Corrupción** y **+1 de Energía por
     segundo**. Un **sombrero de bruja torcido**, violeta profundo con su hebilla encendida.
     Desde que entras a Hardmode.
  2. **Blightweave** (12/18/14 barras espectrales + 10/12/10 Almas de Noche; 30 def, rareza
     amarilla) — *el borde*: **+40 de Corrupción puesta** y la **línea del Collapse 10 puntos más
     arriba**. La capucha verde rasgada. Desde Plantera.
  3. **Ruinsworn** (8/12/10 barras espectrales + 8/12/10 Nullsteel + 6/8/6 Almas de Miedo; 43 def,
     rareza cian) — *el Burst*: pega un **25 % más**, llega un **15 % más lejos** y devuelve **20
     de Energía más**. Una capucha negro-carmesí con **cuernos** de hueso y ojos de fuego violeta.
     La definitiva pre-Moon Lord.
- **Accesorios — la familia de la maldición (se funde en uno):**

  ```
  Cursed Talisman ─┬─ Pact Seal ───────┐
                   └─ Blighted Heart ──┴─ Ruinstone ─┐
  Eternal Grimoire ──────────────────────────────────┴─ Covenant of Ruin
  ```

  - **Cursed Talisman** (Grillete + 8 barras del mal + 6 trozos, yunque): **+1 de Energía por
    segundo** a cualquier Mago; ya promovido, 15 de Corrupción puesta. **Funciona pre-HM.**
  - **Pact Seal** (Talismán + Emblema de Hechicero + 12 Almas de Noche) — *la carga*: lo del
    Talismán, +6 % magia, **40 de Corrupción puesta** y un 10 % más por lanzamiento.
  - **Blighted Heart** (Talismán + Piedra Filosofal + 12 Almas de Miedo) — *el Burst, pagado en
    vida*: lo del Talismán, +8 % magia por **−30 de vida**, y **el Burst pega un 25 % más y
    devuelve 20 de Energía más**.
  - **Ruinstone** (Seal + Heart + 10 ectoplasma; post-Plantera): **los dos en un hueco** (el
    Talismán contado una vez) y lo suyo: **el Collapse 10 puntos más arriba**.
  - **Eternal Grimoire** (capstone del Mago, post-Moon Lord): +14 % magia, +60 maná, y sirve a las
    cuatro mecánicas del Mago — a ti, 35 de Corrupción puesta.
  - **Covenant of Ruin** (Ruinstone + Eternal Grimoire + 8 barras lunares, Manipulador Antiguo):
    **toda la familia y el capstone en un dedo** — +28 % magia, +60 maná, todo lo anterior, los
    regalos del Grimorio a los otros Magos, y lo suyo: **el Collapse drena a la mitad**. No se
    pone junto al Boundless Covenant (los dos llevan el Grimorio).
  - **Regla:** una pieza combinada **no se puede equipar junto a las piezas que absorbió**.
  - **Sueltas, pre-HM:** **Weak Curse** (5 trozos del mal + 1 estrella; −1 de Energía por
    lanzamiento, 10 de Corrupción puesta, −2 defensa) y **Blood Curse** (5 trozos + 3 estrellas;
    +10 % daño de maldición, 35 de Corrupción puesta, −20 vida). Cualquier mundo puede hacerlas.
- **Recuerda:** lo puesto **cuenta hasta 100**. Por encima se desperdicia.
- **Vanilla que cuenta:** todo el daño mágico y de "todo" (Sorcerer / Celestial Emblem, Avenger /
  Destroyer Emblem, pociones de Magic Power), el crítico mágico, y **vida y defensa** (Worm
  Scarf, Frozen Turtle Shell, pociones de Ironskin / Endurance): la Corrupción te las quita.

## 11. 🔁 El bucle de combate

**El ritmo:** lanza maldiciones → la Corrupción sube → pegas y lanzas más, la Energía vuelve más
rápido → **por encima de 25, Q cuando haya a quién**: el Burst detona lo que lanzaste, te devuelve
Energía y te baja a tu suelo → vuelve a subir. Lo puesto te deja cerca del Burst desde el primer
segundo de cada pelea.

**Contra un jefe:** sube hasta 100-170 y quédate ahí: es tu zona de daño. Detona cuando el jefe
esté quieto, o cuando te acerques a la línea. **Desde Plantera** el Burst descansa 7 s y pega
×1,5; **desde Moon Lord**, 5 s y ×2. Con **Pact of Ruin**, cruza la línea a propósito: tus
hechizos pegan un 30 % más mientras el Collapse te drena, y el Burst desde ahí pega el doble —
detónalo antes de que la vida se acabe.

**Contra hordas:** el Burst es tu limpiador: a 150 de Corrupción llega a unas 23 casillas. El
Forbidden Tome y el Tome of the Abyss estallan al golpear; el Doom Orb persigue solo.

**Cuándo NO detonar:** con el jefe invulnerable o fuera del anillo (el Burst gasta lo lanzado:
pierdes su daño y su velocidad mientras vuelves a subir).

> 📋 **Al morir el jefe**, el medidor de daño crece con la tarjeta **YOUR FIGHT**: golpes
> recibidos, daño recibido y muertes. Si mueres mucho, mira cuánto tiempo pasaste en el Collapse.

## 12. Errores comunes

- ❌ **La Q no hace nada** → la tecla está sin asignar (§3), o te falta Corrupción
  (`CORRUPTION 12/25`), o descansa (`ON COOLDOWN`).
- ❌ **Busco la V** → ya no existe: el Burst es tu Class Skill.
- ❌ **La Corrupción no sube** → solo la construyen las **armas de maldición**, y solo ya
  promovido. Los bastones de maná no la suben.
- ❌ **Mis armas de maldición no disparan** → te falta **Dark Ritual**, el primer nodo de la rama
  Curse (el tooltip lo dice). Si promoviste a otra subclase del Mago, ya no son tuyas.
- ❌ **Me quedo sin Energía** → las armas grandes cuestan mucho: sube la Corrupción (más Energía),
  detona (el Burst devuelve), sube tu maná máximo o bebe una poción de maná. Un bastón de maná ya
  no es otra reserva: gasta la misma.
- ❌ **Mi maná no se regenera como antes** → ya no es maná: es Energía Maldita, y ya promovido solo
  vuelve con Corrupción (§4). **Con 0 no vuelve nada** (`NO CORRUPTION, NO ENERGY`): ponte equipo
  maldito (su Corrupción nunca baja) o bebe una poción de maná.
- ❌ **Pierdo vida sin parar** → estás encima de la línea del Collapse: **detona**.
- ❌ **Me puse 150 de Corrupción en equipo** → lo puesto cuenta hasta 100.
- ❌ **El Burst no me dejó en cero** → vacía lo lanzado; lo puesto se queda (y Residual Malice guarda
  un cuarto).
- ❌ **Subo Power para el Burst** → su daño es fijo: suben Power tus hechizos, no el Burst.
- ❌ **Morí arriba** → al morir, lo lanzado se vacía. Vitality y Profane Ward ayudan a aguantar.

---

## 13. Progresión por jefe — PRE-HARDMODE

> ⚠️ **Antes del Muro NO eres Mago Maldito todavía** — eres un Mago base. No tienes Corrupción ni
> Burst: solo la Energía, **desde que tomas Dark Ritual** (tu maná se vuelve gotas moradas; 3 por
> segundo, más el Talismán). **La rama Curse ya es tuya**: sus primeros nodos son daño mágico y
> penetración para cualquier Mago, y la afinidad da daño mágico. Tu único objetivo pre-HM: **subir
> afinidad de Curse** para salir Mago Maldito.

| Jefe | Arma | Armadura | Accesorios |
|---|---|---|---|
| **King Slime** | **Initiate's Grimoire** (madera + telaraña) o el Apprentice Wand del Eternal | Vanilla / mineral del mod | Hermes Boots, Cloud in a Bottle |
| **Eye of Cthulhu** | Initiate's Grimoire; Mana Crystals (más maná es más Energía) | Vanilla | Band of Starpower, **Weak Curse** (−1 de Energía por lanzamiento) |
| **Eater / Brain** | **Void Rod** / **Eclipse Staff** con sus barras | Vanilla / Jungle | Weak Curse, **Cursed Talisman** (Grillete + barras + trozos) |
| **Queen Bee** | **Forbidden Tome** (barras + escamas): estalla contra sus abejas | **Emberweave** (su maná máximo es Energía) | Cursed Talisman, Blood Curse |
| **Skeletron** | Forbidden Tome | Emberweave | Cursed Talisman, Obsidian Skull |
| **Deerclops** | Forbidden Tome, Water Bolt | Emberweave | Cursed Talisman |
| **Prototype-01** (jefe del mod) | Forbidden Tome / Demon Scythe | Emberweave | Cursed Talisman, Mana Flower, botas + globo |
| **Wall of Flesh** | **Abyssal Codex** (infernal + obsidiana) para el golpe grande, pociones de maná entre cargas | Emberweave | Cursed Talisman, pociones de Magic Power |

**Cómo invocar a Prototype-01:** el **Corrupted Soul Core** — se lo compras al Eternal por 3 de oro
en cuanto llevas un Soul de clase, o lo crafteas en un yunque con 2 Ancient Battery + 6 Energy
Crystal + 10 Damaged Circuit. Es el cierre de pre-hardmode.

> ✨ **Al matar el Muro te conviertes en Mago Maldito** y recibes el **Cursed Apprentice Tome (28
> / 20 t, 3 de Energía, +1 de Corrupción)**. Aquí empiezan la Corrupción, el Burst y la otra mitad
> de los nodos.

---

## 14. Progresión por jefe — HARDMODE

> Ahora SÍ eres Mago Maldito: tienes la Corrupción, el Burst y el Collapse. Los desbloqueos de tu
> mecánica: **Profunda al matar Plantera** (Burst ×1,5, más alcance, 7 s), **Perfecta al matar
> Moon Lord** (×2, 5 s). **Regla de oro:** sube con maldiciones, vive entre 100 y la línea, y
> detona antes de cruzarla (o, con Pact of Ruin, justo después).

| Jefe | Arma | Armadura | Accesorios clave |
|---|---|---|---|
| **Queen Slime** | Cursed Apprentice Tome → **Grimoire of Sin** (mitrilo + almas de noche) | **Hexbinder** (Adamantita/Titanio + almas de noche): subes más rápido | Cursed Talisman → **Pact Seal** (Talismán + Emblema de Hechicero) |
| **Los Gemelos** | Grimoire of Sin / **Cursed Staff** (+30 % pasado 50) | Hexbinder | Pact Seal |
| **The Destroyer** | **Tome of the Abyss** (adamantita): estalla entre sus segmentos; el Burst los alcanza todos | Hexbinder | Pact Seal |
| **Skeletron Prime** | Tome of the Abyss / Cursed Staff | Hexbinder | Pact Seal, **Blighted Heart** si tienes la Piedra Filosofal |
| **Prototype-02** (jefe del mod) | Tome of the Abyss | Hexbinder | Pact Seal / Blighted Heart |
| **Plantera** 🔓 Profunda | **Doom Orb** (clorofita + almas de noche): persigue mientras esquivas | Hexbinder → **Blightweave** tras ella (espectral + almas de noche) | Con ectoplasma, **Ruinstone** (Seal + Heart): los dos en un hueco y el Collapse más arriba |
| **Golem** | **Book of Collapse** (clorofita + almas de miedo): vive por encima de 150 | Blightweave → **Ruinsworn** (espectral + Nullsteel + almas de miedo): el Burst más fuerte | Ruinstone |
| **Duke Fishron** | Book of Collapse / Doom Orb | Ruinsworn | Ruinstone. Sus embestidas no dejan quieto a nadie: el Burst para sus Sharkrons |
| **Empress of Light** | Book of Collapse | Ruinsworn | Ruinstone, Celestial Emblem |
| **Lunatic Cultist** | Book of Collapse | Ruinsworn | Ruinstone |
| **Pilares** | Book of Collapse — y el Burst limpia cada ola | Ruinsworn | Ruinstone |
| **Moon Lord** 🔓 Perfecta | Book of Collapse → tras él, **Scepter of the End** y el **Necronomicon** (luminita + nebulosa): con él en la mano, el Burst ×1,5 | Ruinsworn | **Eternal Grimoire** → con el Ruinstone y 8 barras lunares, **Covenant of Ruin**: toda la familia en un hueco |

**Cómo invocar a Prototype-02:** el **Awakened Soul Core** — 6 Prototype Core (de Prototype-01) +
3 Almas de Poder + 3 de Vista + 3 de Miedo, en un yunque de Mithril/Oricalco. Después de los tres
mecánicos.

> ✨ **Contra jefes multi-parte (Gemelos, Destructor, Moon Lord):** el Burst golpea a cada parte
> dentro del anillo a la vez, y cada golpe les deja Llama Sombría.
