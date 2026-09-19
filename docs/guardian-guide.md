# Guía del Guardián (Guardian / Escudero)

Guía completa para jugar al Guardián de cero, como si vieras un vídeo de cómo se juega.
Todos los números salen del código a fecha de esta guía; si el balance se ajusta, revísalos.

> Estado al 18-09-2026: **subclase en proceso, lista para jugarse en vivo**. El pase completo del
> Guardián está hecho (Guardia y Bastión, el aura dibujada, firmas y formas de los trece escudos,
> Rampart, la familia de accesorios, los 19 nodos de Defensa, la keystone rehecha), pero nada de
> esto lo ha jugado todavía el dueño de principio a fin. Los números son los de diseño; el
> balance jefe a jefe cambiará con lo que se vea jugando. El Eternal te avisa de que la subclase
> sigue en construcción hasta que se declare terminada.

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
de Carne**, y la subclase la decide tu **afinidad más alta**.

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

| Etapa | Escudo (cómo se consigue) | Daño / pulso | Radio | Firma |
|---|---|---|---|---|
| Inicio | Wooden Shield (25 madera, mesa de trabajo) | 9 / 20 t | 8,1 bl | **SPLINTERS:** cada tercer pulso acertado lanza 3 astillas a los enemigos a 2× el radio |
| Hierro | Iron Shield (12 hierro/plomo) | 12 / 20 t | 8,75 bl | **TEMPER:** +1 def por pulso acertado con el escudo en alto, tope 8 |
| Mal del mundo | Corrupt Shield (**drop**: Brain 1/2, Eater al morir) | 15 / 18 t | 9,4 bl | **ROT:** cada pulso quita 4 de armadura (5 pilas) para TODOS los golpes que reciba, de quien sea |
| Hielo | Glacial Shield (50 hielo + 8 plata/tungsteno; también en cofres subterráneos) | 17 / 18 t | 10 bl | **FROST:** ralentiza y frostburn; cada tercer pulso seguido sobre un enemigo lo **congela** |
| Infierno | Ember Shield (12 hellstone) | 20 / 16 t | 10,5 bl | **ERUPTION:** On Fire; cada cuarto pulso acertado lanza 5 ascuas que caen ardiendo a tu alrededor |
| Pre-Muro | Holy Shield (12 oro/platino + 10 estrellas caídas) | 24 / 16 t | 11,7 bl | **SANCTUARY:** tú y los aliados dentro del aura recibís Ironskin (+8 def) y una cura ligera |
| Promoción | **Training Shield** (recompensa del Muro; el Eternal lo vende por 2 de oro) | 30 / 15 t | 10 bl | **DISCIPLINE:** la Guardia sube un 25 % más rápido (solo Guardián) |
| Mitrilo | Mythril Bulwark (14 mitrilo/oricalco) | 33 / 16 t | 9,7 bl | **RESONANCE:** cada pulso acertado seguido hace el siguiente un 5 % más fuerte (tope +40 %); uno fallido rompe la racha |
| Sagrado | Hallowed Bulwark (14 sagrado + 8 almas de luz; drop 1/4 de los mecánicos) | 41 / 16 t | 10 bl | **RADIANCE:** Cursed Inferno; cada pulso acertado dispara una estrella al enemigo **más lejano** a 2× el radio |
| Eclipse | Nightfall Barrier (Broken Hero Sword + 12 sagrado; drop 1/4 de Mothron) | 48 / 15 t | 10,4 bl | **ECLIPSE:** Ichor; de noche el aura llega un 25 % más lejos y pega un 20 % más |
| Plantera / Golem | Plaguebringer Wall (14 clorofita + 6 beetle husk; drop 1/3 de Plantera) | 57 / 15 t | 10,8 bl | **PLAGUE:** Venom + Cursed Inferno; cada pulso apila Plaga (+4 % de daño recibido de quien sea, 5 pilas) |
| Moon Lord | Luminite Barrier (14 lunar + 6 fragmentos solares) | 70 / 14 t | 11,25 bl (respira) | **LUNAR TIDE:** Ichor + cura; el aura respira entre 85 % y 135 % de su radio cada 4 s, y en la cresta pega un 20 % más |
| Cima | **Eternal Aegis** (Luminite Barrier + 6 de cada fragmento, Manipulador Antiguo) | 86 / 14 t | 13 bl | **AEGIS:** Shadowflame + Ichor + cura; la Represalia devuelve lo absorbido **una vez más** y llega el **doble** |

Los tiempos son ticks entre pulsos (60 = 1 s): un escudo de 16 t pulsa casi 4 veces por segundo,
y el árbol, el Resonating Ward y el Bastión lo aceleran. El daño de la tabla es el **base**: tu
defensa, el árbol, los accesorios y los sets lo suben (§1) y lo ves en el arma. Las firmas que
lanzan cosas (astillas, ascuas, estrella) son proyectiles del juego pintados como daño Genérico.

> **Contra qué jefe rinde cada escudo lo dice el Códice:** en la pestaña **BY RARITY** de cada
> jefe, la columna **TIME** es cuánto tardaría el escudo que llevas en la mano en matarlo en esa
> rareza (pulsos reales contra su defensa). Cambia de escudo con el Códice abierto y compara.

## 10. Armadura y accesorios

- **Pre-HM:** no hay set de Guerrero orientado al escudo (Steelbound potencia Combo, otra rama).
  Usa mineral del mod (Soulstone → Animite → Revenite) o armadura vanilla: **lo que importa es la
  defensa total**, porque cada punto es daño del aura.
- **Hardmode — la escalera del Guardián (tres sets):**
  1. **Wardplate** (12/18/12 Adamantita/Titanio + 6/8/6 Almas de Noche; 64 def, rareza
     rosa-violeta) — *el aura*: **+25 % de daño y +20 % de radio**; el peto +5 % de reducción.
     Desde que entras a Hardmode.
  2. **Aegis Bulwark** (12/18/14 Hallowed + 8/10/8 Almas de Poder; 74 def, rareza lima) — *el
     muro*: **+35 % de daño y +20 % de radio, +6 % de reducción**; peto +4 % de reducción, grebas
     +3 de regen. Desde los mecánicos.
  3. **Rampart** (6/8/6 Beetle Husk + 8/12/10 barras de Nullsteel + 6/8/6 Almas de Poder; 93
     def, rareza cian) — *el Bastión*, **la definitiva pre-Moon Lord**: **el Bastión dura un
     25 % más, la Represalia llega un 25 % más lejos y la Guardia sube un 20 % más rápido**;
     casco +10 % de aura, peto +6 % de reducción, grebas +4 de regen y +6 % de velocidad. Un
     yelmo de cubo en hierro oscuro con el visor en cruz encendido. Desde Golem: te lleva por
     Fishron, la Emperatriz, el Cultista, los Pilares y es lo que llevas contra Moon Lord.
- **Accesorios — la familia del escudo (se funde en uno):**

  ```
  Bulwark Charm ─┬─ Aegis Core ───────┐
                 └─ Resonating Ward ──┴─ Wardstone ─┐
  Eternal Bulwark ───────────────────────────────────┴─ Adamant Covenant
  ```

  - **Bulwark Charm** (Shackle + 14 hierro): aura +12 % radio, +4 def. **Funciona pre-HM.**
  - **Aegis Core** (Charm + Warrior Emblem + 12 Hallowed): aura +30 % daño, +8 def.
  - **Resonating Ward** (Charm + Obsidian Shield + 10 Almas de Poder): el aura pulsa un 30 % más
    rápido y llega un 25 % más lejos, +5 def.
  - **Wardstone** (Core + Ward + 10 clorofita, yunque de Mithril; post-Plantera): **los dos en un
    solo hueco** — +30 % daño, ×0,7 ritmo, +25 % radio, +13 def, **y la Guardia sube un 15 % más
    rápido**. El premio es el hueco que libera.
  - **Eternal Bulwark** (Soul of Steel + Avenger Emblem + 12 barras lunares; post-Moon Lord): aura
    +20 % daño y +15 % radio, +12 % melee, +12 def (y regalos al Peleador y al Espadachín).
  - **Adamant Covenant** (Wardstone + Eternal Bulwark + 8 barras lunares, Manipulador Antiguo):
    **toda la familia y la capstone del Guerrero en un dedo** — +50 % aura, ×0,7 ritmo, +40 %
    radio, +25 def, Guardia ×1,15 **y la Represalia pega un 25 % más**. Tres huecos → uno.
  - **Regla:** una pieza combinada **no se puede equipar junto a las piezas que absorbió** (el
    juego lo impide al arrastrarla), y los tres covenants (Sanguine, del Peleador y Adamant) se
    rechazan entre sí porque los tres llevan el Bulwark.
- **Qué accesorios vanilla cuentan y cuáles no.** El aura hereda los bonus de **todo el daño**:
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

| Jefe | Escudo (cómo se consigue) | Armadura | Accesorios (vanilla) |
|---|---|---|---|
| **King Slime** | Wooden Shield (25 madera) → Iron Shield (12 hierro) | Soulstone (8/14 barras) o vanilla | Hermes Boots, Cloud in a Bottle, Shackle (+1 def) |
| **Eye of Cthulhu** | Iron Shield (TEMPER: +1 def por pulso, tope 8) | Soulstone / Animite | + Band of Regeneration, **Bulwark Charm** (Shackle + 14 hierro: +4 def, aura +12 % radio) |
| **Eater / Brain** | Glacial Shield (50 hielo + 8 plata; o cofres subterráneos) — te dropean el **Corrupt Shield** (Brain 1/2, Eater al morir) | Animite (10/16 barras) | + Worm Scarf / Brain of Confusion si juegas en Experto |
| **Queen Bee** | Corrupt Shield (ROT: −4 de armadura por pila, 5 pilas, para todo el grupo) o Ember Shield (12 hellstone) | Animite / Revenite | + Honey Comb (suelta abejas cada vez que te pegan — y te van a pegar mucho) |
| **Skeletron** | Ember Shield (ERUPTION) → Holy Shield (12 oro + 10 estrellas caídas) | Revenite (12/20 barras) | + Cobalt Shield (mazmorra) → **Obsidian Shield**: sin retroceso fuera del Bastión |
| **Deerclops** | Holy Shield (SANCTUARY: Ironskin y cura para ti y el grupo) | Revenite | + Obsidian Shield, Band of Regeneration |
| **Prototype-01** (jefe del mod) | Holy Shield | **Revenite** (tope pre-HM del mod) o Steelbound (hellstone; su bonus es de Combo, no del escudo, pero es la mejor defensa pre-HM) | Obsidian Shield, Cross Necklace (aquí sí: pre-HM no hay Guardia que perder), botas + globo |
| **Wall of Flesh** | Holy Shield (24 de base, ~35 con tu defensa y nodos) — pulsa casi 4 veces por segundo en área: contra la boca y los ojos a la vez rinde como una espada de 40 | Steelbound / Revenite | Wings o botas, Obsidian Shield, pociones de Ironskin / Endurance / Regeneration |

**Cómo invocar a Prototype-01:** el **Corrupted Soul Core** — se lo compras al Eternal por 3 de oro
en cuanto llevas un Soul de clase, o lo crafteas en un yunque con 2 Ancient Battery (1/20 de los
enemigos de la Mazmorra) + 6 Energy Crystal (1/4 de las Cabezas de Meteorito) + 10 Damaged Circuit
(1/2 de la Mazmorra). Todo pre-hardmode. Es el cierre de pre-hardmode: ve con el kit del Muro.
Aguanta sus módulos con el escudo en alto y deja que el aura los pele.

**Lo que suelta Prototype-01:** 8-15 Prototype Core, 2-4 Soul Alloy, el Soulforged Sabre (46, una
espada: no te sirve) y el **Prototype Learning Module**: un consumible que se alza sobre la cabeza
como un Cristal de Vida y te da **+5 % de experiencia para siempre**. Es **uno por personaje**: la
segunda copia no se puede usar y solo sirve para otro jugador o para venderla.

**El Muro:** camina hacia atrás con el escudo en alto pegado a la boca; los Hungry mueren solos
dentro del aura y cada uno que entra alimenta las astillas, ascuas o estrellas de tu firma.

> 🛡️ **Al matar el Muro te conviertes en Guardián** y recibes el **Training Shield (30 / 15 t,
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

| Jefe | Escudo | Armadura | Accesorios clave |
|---|---|---|---|
| **Queen Slime** | Training Shield (DISCIPLINE: Guardia ×1,25) | Wraithite → **Wardplate** en cuanto tengas Adamantita/Titanio (12/18/12 barras + Almas de Noche): aura +25 % daño, +20 % radio | Bulwark Charm, wings, Obsidian Shield. Aterriza sobre ti: clava el Bastión en su aterrizaje y suelta después del pisotón |
| **Los Gemelos** | Mythril Bulwark (14 mitrilo/oricalco; RESONANCE) | Wardplate | **Resonating Ward** (Charm + Obsidian Shield + 10 Almas de Poder: ritmo ×0,7, +25 % radio). Bastión cuando Spazmatism embiste: sus embestidas atraviesan el aura doble |
| **The Destroyer** | Mythril Bulwark — sus segmentos alimentan la racha de Resonance pulso tras pulso | Wardplate | Resonating Ward, Charm of Myths. Es el jefe soñado: se enrosca en tu aura y cada segmento que te toca es +12 de Guardia |
| **Skeletron Prime** | Mythril Bulwark → con los tres mecánicos muertos, **Hallowed Bulwark (41)** (14 Hallowed + 8 Almas de Luz; o drop 1/4) | Wardplate → al caer Prime, **Aegis Bulwark** (12/18/14 Hallowed + 8/10/8 Almas de Poder): aura +35 %, +6 % reducción | **Aegis Core** (Charm + Warrior Emblem + 12 Hallowed: aura +30 %, +8 def), Frozen Turtle Shell (25 % menos daño bajo media vida: más golpes aguantados). Aguanta los brazos con el escudo en alto y devuélvelos |
| **Prototype-02** (jefe del mod) | Hallowed Bulwark (RADIANCE) | Aegis Bulwark | Aegis Core + Resonating Ward, Ankh Shield en progreso |
| **Plantera** 🔓 Profunda | Hallowed Bulwark / **Nightfall Barrier (48)** de noche (Broken Hero Sword + 12 Hallowed; o drop 1/4 de Mothron) | Aegis Bulwark | Con clorofita, **Wardstone** (Core + Ward + 10 clorofita): los dos en un hueco y Guardia ×1,15. Sus ganchos y semillas llenan la Guardia rápido; clava el Bastión pegado a su bulbo. Te dropea el **Plaguebringer Wall** (1/3) |
| **Golem** | **Plaguebringer Wall (57)** (14 clorofita + 6 Beetle Husk; o el drop de Plantera) | Aegis Bulwark → con sus Beetle Husk, **Rampart** (6/8/6 Husk + 8/12/10 Nullsteel + 6/8/6 Almas de Poder): la definitiva pre-Moon Lord | Wardstone, **Paladin's Shield** (mazmorra post-Plantera: absorbe el 25 % del daño de tus aliados cercanos — en cooperativo es Guardia gratis y es exactamente tu trabajo), Celestial Stone (+10 % de todo el daño: cuenta). Estático y a puñetazos: cinco pilas de Plaga en segundos |
| **Duke Fishron** | Plaguebringer Wall | Rampart | Wardstone, Ankh Shield, wings imprescindibles, Celestial Shell. Sus embestidas atraviesan el aura: Bastión con la Guardia llena antes de la tercera, y suelta al pasar |
| **Empress of Light** | Plaguebringer / Nightfall (de noche) | Rampart | Ankh Shield, Celestial Shell. **De día no la abraces**: es la única a la que no. De noche, sí |
| **Lunatic Cultist** | Plaguebringer / Nightfall | Rampart | Pégate a él entre teleports; el reflejo devuelve entero cada bola |
| **Pilares** | Plaguebringer Wall | Rampart | Las hordas son la cena del aura: **Tremor** al clavar y **Aftershock** después limpian pantallas |
| **Moon Lord** 🔓 Perfecta | **Luminite Barrier (70)** (14 lunar + 6 solar) → tras los Pilares, **Eternal Aegis (86)** (Luminite Barrier + 6 de cada fragmento) | Rampart (Bastión ×1,25, Represalia +25 % de alcance, Guardia ×1,2) | **Eternal Bulwark** (Soul of Steel + Avenger Emblem + 12 barras lunares) → con el Wardstone y 8 barras lunares, **Adamant Covenant**: toda la familia en un hueco (+50 % aura, +25 def, Represalia +25 %). Destroyer Emblem, Celestial Shell. Sus rayos y las bolas fantasma llenan la Guardia sola; con el Aegis la Represalia devuelve ×3 (×4 con la keystone) a 34 bloques (42 con Rampart), y desde aquí **te cura** el 10 % de lo que devuelve |

**Cómo invocar a Prototype-02:** el **Awakened Soul Core** — 6 Prototype Core (de Prototype-01) +
3 Almas de Poder + 3 de Vista + 3 de Miedo, en un yunque de Mithril/Oricalco. Es decir, después de
los tres mecánicos. Dropea el **Soulforged Greatsaber (92, melee, no es escudo)** y 10-18 Refined
Prototype Core. Aguanta sus módulos con el escudo en alto, como con el primero, y clava el Bastión
cuando su fase rápida te tenga encima.

> 🛡️ **Contra jefes multi-parte (Gemelos, Destructor, Moon Lord):** cada parte que te toca con el
> escudo en alto es +12 de Guardia y cada parte dentro del aura es un pulso que acierta (+1 por
> enemigo extra). Es el mejor escenario de tu mecánica: la Guardia se llena en segundos y la
> Represalia, con su radio doble, las alcanza todas.

> **Nota de armadura:** no hay set de Guerrero pre-HM orientado al escudo (Steelbound potencia
> Combo). Hasta Wardplate, mineral del mod o vanilla — lo que importa pre-HM es la afinidad y la
> defensa total.
