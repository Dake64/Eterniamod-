# Guía del Peleador (Fighter) — Guerrero de Combo

> Estado al 13-09-2026, tras el "pase del Peleador": escalera de armadura, familia de accesorios
> fundida, 19 nodos reales en la rama de Combo y un Remate que avisa cuando falla. Nada de esto
> está jugado todavía: los números son criterio, no playtest.

## 1. Qué eres

El Peleador pega **a puñetazos**: cada arma de puño lanza un golpe corto que **construye Combo**.
El Combo es un contador (base 20, ventana 2,5 s) que se **desvanece si dejas de pegar** y se
**parte por la mitad si te pegan**. La subclase convierte ese contador en daño, velocidad y
movimiento, y lo **gasta** en un Remate.

- **Pre-hardmode** cualquier Guerrero con puños construye Combo, pero **no hace nada**: solo te
  enseña a no soltar la cadena. La subclase existe desde el Muro de Carne (afinidad dominante:
  **Combo**).
- **Distancia manda:** el puñetazo hace el 100 % a bocajarro (≤ 60 px), 80 % cerca (≤ 120), 65 %
  a media distancia (≤ 220) y 50 % al final del alcance. Pegar **pegado** es el estilo.
- **Tecla de habilidad (Q por defecto):** el **Remate**.

## 2. El Remate

Gasta **todo** el Combo (mínimo 8) en una onda a bocajarro: **30 + 10 × Combo** de daño a todo lo
que haya en **220 px (≈ 14 bloques)**, empujón 6, enfriamiento 1,5 s. Con 30 de Combo son 330 por
enemigo. Antes de gastar comprueba que haya algo en alcance; si la tecla falla, lo dice en grande:

| Texto | Motivo |
|---|---|
| `ON COOLDOWN` | 1,5 s desde el último Remate |
| `COMBO 5/8` | te faltan puntos |
| `NOTHING IN REACH` | nadie en 14 bloques |
| `REMATE x27!` | lo lanzaste con 27 de Combo |

## 3. Los 3 niveles de tu mecánica (crecen con el mundo)

| Nivel | Se desbloquea | Qué cambia |
|---|---|---|
| **Despierta** | Muro de Carne | La cadena se pierde entera cuando se acaba la ventana |
| **Profunda** | Plantera | La ventana solo **parte la cadena por la mitad**; +3 de tope y +1 s de ventana |
| **Perfecta** | Moon Lord | Se queda en dos tercios, **y al tope la ventana no corre**: el máximo dura lo que lo mantengas; +6 de tope y +2 s |

Al morir Plantera y Moon Lord verás el banner **YOUR MECHANIC DEEPENS** con la lección de tu
subclase.

## 4. El árbol de pasivas (rama de Combo)

Súbela en orden. Los ocho primeros (1‑1‑2‑2‑3‑3‑3‑4):

- **Combo Instinct** y **Limit Breaker** (+1 % daño melee por punto cada uno): tu daño.
- **Adrenaline Rush** (+1,5 s de ventana), **Flow State** (+0,6 % velocidad por punto), **Perfect
  Rhythm** (+0,5 % movimiento por punto).
- **Rapid Blows** (críticos y bocajarro dan +1 Combo), **Unbroken Chain** (+10 de tope),
  **Thousand Cuts** (no pierdes Combo al recibir daño).

Los once nuevos (13‑09‑2026), costes 4‑4‑5‑5‑5‑6‑6‑6‑6‑7‑7:

| Nodo | Coste | Qué hace |
|---|---|---|
| **Follow-Through** | 4 | El Remate llega un 50 % más lejos |
| **Counterpunch** | 4 | El primer puñetazo tras recibir un golpe da +3 Combo |
| **Haymaker** | 5 | Los puñetazos al tope de Combo pegan un 15 % más |
| **Second Wind** | 5 | El Remate cura 1 % de vida máxima por cada 10 de Combo gastado (máx. 5 %) |
| **Sure Footing** | 5 | +1 s de ventana, y un golpe recibido cuesta un tercio del Combo en vez de la mitad |
| **Knockout** | 6 | El Remate confunde 2 s a lo que golpea (jefes exentos) |
| **Relentless** | 6 | El Remate se queda 10 de Combo en vez de gastarlo todo |
| **Rope-a-Dope** | 6 | +8 % reducción de daño por encima de medio Combo |
| **One-Two** | 6 | Cada tercer puñetazo seguido al mismo enemigo da +1 Combo |
| **Bare-Knuckle** | 7 | Los puñetazos a bocajarro dan +1 Combo más |
| **Ring General** | 7 | El Remate se enfría medio segundo antes |

**Keystone — Perpetual Motion (8):** al tope de Combo, +15 % daño melee, +10 % velocidad y +8 %
reducción de daño. La rama completa cuesta 88 puntos: sobra a propósito.

## 5. Puños por etapa

| Etapa | Puño | Daño | Extra al golpear | Cómo |
|---|---|---|---|---|
| Inicio | Padded Fists | 8 | — | 12 madera |
| Inicio | Iron Knuckles | 11 | — | 8 hierro + 5 madera |
| Subterráneo | Prospector's Gauntlets | 15 | — | solo en cofres subterráneos |
| Jungla | Thornfist Gauntlets | 17 | Veneno 5 s | 12 aguijones + 6 esporas + 2 enredadera (o Queen Bee) |
| Hellstone | Molten Knuckles | 20 | En llamas 4 s | 12 hellstone + 5 madera |
| Cierre pre-HM | Bloodfeast Gauntlets | 24 | roba 2 de vida (1/3) | solo dropean: Brain of Cthulhu (1/2) / Eater of Worlds |
| Promoción | Training Gauntlet | 34 (lento) | — | regalo al volverte Peleador |
| HM temprano | Mythril Brawlers | 42 | Frostburn 4 s | 12 mithril/oricalco + 5 madera |
| Post-mecánicos | Hallowed Knuckles | 54 | Cursed Inferno 4 s | 12 Hallowed + 8 Almas de Luz |
| Post-mecánicos | Nightfall Gauntlets | 64 | Ichor 5 s | Broken Hero Sword + 12 Hallowed |
| Post-Golem | Plaguebringer Fists | 78 | Venom 5 s + Cursed Inferno 4 s | 12 Chlorophyte + 6 Beetle Husk |
| Post-Moon Lord | Luminite Knuckles | 98 | Ichor 5 s, roba 3 (1/2) | 12 barras lunares + 5 fragmentos solares |
| Endgame | Eternal Fury | 116 | Shadowflame 4 s + Ichor 5 s + robo | Luminite Knuckles + 6 de cada fragmento |

Ningún puño toca el Combo: eso lo hace la subclase. Elige por daño y por efecto.

## 6. Armadura — la escalera del Peleador (tres sets, tres identidades)

1. **Steelbound** (pre‑HM: 14/20 hellstone + cuero; 23 def): +3 de tope y +1 s. Sirve a cualquier
   Guerrero.
2. **Ironknuckle** (Adamantita/Titanio + Almas de Noche; 40 def) — *la cadena*: +8 de tope y +2 s de
   ventana. Más que construir. Desde que entras a hardmode.
3. **Ironchain** (12/18/14 Hallowed + 8/10/8 Almas de Poder; 53 def, rareza lima) — *la cadena
   aguanta*: +6 de tope, **un golpe recibido te cuesta un cuarto del Combo en vez de la mitad**, y
   el Remate **te devuelve un cuarto** de lo que gasta. Desde Skeletron Prime (hasta el 13‑09‑2026
   era un segundo set de Adamantita casi idéntico al Ironknuckle).
4. **Titanfist** (6/8/6 Beetle Husk + 8/12/10 Nullsteel + 6/8/6 Almas de Poder; 72 def, rareza
   cian) — *el remate*, **la definitiva pre‑Moon Lord**: +10 de tope, +2 s, **el Remate pega un 50 %
   más y llega 4 bloques más lejos**. Piezas: +12 % crit +6 % daño / +18 % daño +10 % velocidad /
   +8 % crit +12 % movimiento. Desde Golem.

## 7. Accesorios — la familia del Combo (se funde en uno)

- **Brawler's Wraps** (10 cuero + 8 hierro): +3 de tope, +0,75 s, +5 % velocidad.
- **Chain Breaker** (Wraps + Warrior Emblem + 10 Hallowed): +8 de tope, +8 % velocidad.
- **Endless Rhythm** (Wraps + Power Glove + 8 Almas de Poder): +3 de tope, +3 s de ventana, +8 % daño.
- **Unbroken Wraps** (Chain Breaker + Endless Rhythm + 8 Almas de Vista, yunque de Mithril): **los
  dos en un hueco** — +11 de tope, +3 s, +8 % velocidad, +8 % daño.
- **Iron Covenant** (Unbroken Wraps + Eternal Bulwark + 8 barras lunares, Manipulador Antiguo):
  **toda la familia y la capstone del Guerrero en una mano** — +16 de tope, +4,5 s, +8 % velocidad,
  +20 % daño, +12 de defensa, más lo que el Bulwark daba al Espadachín y al Escudero.
- **Regla:** una pieza combinada no se equipa junto a las que absorbió, y el Iron Covenant y el
  Sanguine Covenant no se llevan juntos (los dos contienen el Bulwark).
- **Adrenaline Draught** (agua + Daybloom + Blinkroot): +5 de tope y +2 s mientras dura.

## 8. Stats — qué subir

**Afinidad de Combo**: define que seas Peleador y da +0,12 % de velocidad melee por punto (hasta
100). Después, **Power** (+0,25 % de daño por punto).

## 9. Jefes — el kit por etapa

| Jefe | Puño | Armadura | Accesorios / notas |
|---|---|---|---|
| King Slime, Ojo | Iron Knuckles → Prospector's | mineral del mod (Soulstone/Animite) | Wraps; el Combo aún no da nada: practica no soltar la cadena |
| Brain / Eater | Thornfist (Queen Bee la dropea también) | Revenite | dropean **Bloodfeast** |
| Skeletron | Bloodfeast / Molten | Steelbound | Wraps + botas |
| Muro de Carne | Molten Knuckles (24 vs 20: Bloodfeast si te cayeron) | Steelbound | Wraps; al matarlo, **Training Gauntlet** y el Combo despierta |
| Queen Slime, mecánicos | Mythril Brawlers (42) → Training Gauntlet si prefieres el daño | **Ironknuckle** | Chain Breaker (Hallowed) y Endless Rhythm (Almas de Poder) |
| Prototype‑02, Plantera | Hallowed Knuckles (54) / Nightfall (64, Broken Hero Sword) | **Ironchain** | **Unbroken Wraps** (los dos en uno) |
| Golem, Fishron, Emperatriz, Cultista | Plaguebringer Fists (78) | **Titanfist** | Unbroken Wraps + alas + escudo |
| Moon Lord | Plaguebringer → Luminite Knuckles (98) después | Titanfist | Eternal Bulwark → **Iron Covenant** |

> Contra jefes que se mueven (Gemelos, Fishron), el Remate no es tu daño principal: es el castigo
> cuando se te acercan. Contra Plantera, Golem y el Muro, que te dejan pegar a bocajarro, sube al
> tope y remata cada 1,5 s.

## 10. Errores comunes

- ❌ **El Combo no sube de 20** → la promoción no ha ocurrido (pre‑HM) o no llevas puños.
- ❌ **La Q no hace nada** → mira el texto: `COMBO x/8` o `NOTHING IN REACH`; el Remate es a
  bocajarro, 14 bloques.
- ❌ **Pierdo la cadena en cada golpe recibido** → Thousand Cuts (la mantiene), Ironchain (pierdes
  un cuarto) o Sure Footing (un tercio).
- ❌ **Se me acaba la ventana al recolocarme** → Endless Rhythm / Unbroken Wraps (+3 s), Adrenaline
  Rush, Sure Footing; desde Plantera la ventana solo parte la cadena por la mitad.
