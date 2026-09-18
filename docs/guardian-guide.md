# Guía del Guardián (Guardian / Escudero) — Guerrero de Defensa

> Estado al 18-09-2026: **subclase en proceso, lista para jugarse en vivo**. El pase completo del
> Guardián está hecho (Guardia y Bastión, el aura dibujada, firmas y formas de los trece escudos,
> Rampart, la familia de accesorios, los 19 nodos de Defensa, la keystone rehecha), pero nada de
> esto lo ha jugado todavía el dueño de principio a fin. Los números son los de diseño; el
> balance jefe a jefe cambiará con lo que se vea jugando. El Eternal te avisa de que la subclase
> sigue en construcción hasta que se declare terminada.

## 1. Qué eres

El Guardián **no ataca: aguanta**. Su arma es el **escudo**: mantén pulsado el clic y el escudo
se levanta; tras medio segundo proyecta el **Aura Defensiva**, un anillo alrededor tuyo que
**pulsa daño** a todo lo que esté dentro (8–13 bloques según el escudo; cada nodo de la rama de Defensa lo ensancha, +230 % con la rama entera, y con el equipo final y el nivel de Moon Lord pasa de **50 bloques**) mientras lo mantengas
en alto. Tu daño es tu defensa: el aura de **cualquier Guerrero** con escudo suma **+1 de daño base por cada
6 puntos de defensa** (con 25 de defensa un Wooden Shield de 9 pasa a 13; con 93, un Eternal
Aegis de 86 a 101), la del Escudero promovido un 25 % más encima, y **lo ves en el arma**: los escudos tienen su propia clase de daño ("shield damage") y todo lo que sube el aura (armadura, árbol, accesorios, sets) es un stat del arma, así que el número del inventario cambia en cuanto te pones una pieza, y el aura pega exactamente ese número. Con el escudo en alto recibes un 10 % menos de daño (cualquier clase).

- **Cualquier clase** puede llevar escudo (daño Genérico: no viola las reglas del Alma). Antes de
  la promoción, **la rama de Defensa y los accesorios de escudo ya moldean el aura de cualquier
  Guerrero** (daño, radio, ritmo) y su defensa ya escala el aura, como pasa con Combo y Sangrado.
  Lo que la promoción añade es el cuarto extra, el **reflejo**, la **Guardia** y el **Bastión**.
- **El reflejo:** cada golpe que recibes se devuelve a todo lo que esté a **11 bloques** (la mitad
  del golpe + tu defensa). Es automático y crece con el mundo (§3).
- **Cada escudo tiene SU firma y SU forma** (§5): astillas, temple, escarcha, podredumbre,
  erupción, santuario, disciplina, resonancia, radiancia, eclipse, plaga, marea lunar, égida.
- Lo verás todo: el aura se **dibuja** (un anillo que destella con cada pulso que acierta), suena
  al armarse y al acertar, y sobre tu cabeza hay un **readout** con la Guardia, el estado del
  Bastión y lo que hace el reflejo a tu nivel.

## 2. La Q: Guardia, Bastión y Represalia

**GUARDIA** (0–100) sube **solo con el escudo en alto**:

| Fuente | Guardia |
|---|---|
| Un pulso que acierta | +4 (+1 por cada enemigo extra bajo el aura, tope 8) |
| Un golpe que recibes con el escudo en alto | **+12** |
| Escudo abajo | 2 s de gracia y después baja 1 punto cada 4 ticks (se vacía en ~7 s) |

Tanquear es el camino rápido: ocho golpes recibidos llenan la barra; abrazando a un solo enemigo
tarda unos 7 s. Al llenarse suena una campanada y el readout marca **BASTION READY**.

**BASTIÓN** (Q con Guardia llena y escudo en alto): clavas el escudo en el suelo **4 s**:

- No te mueves y **nada te mueve** (sin retroceso).
- El aura **dobla su radio y su ritmo** (pulsa el doble de rápido).
- Recibes un **20 % menos** de daño.
- **Cada golpe que recibes se cuenta** por su daño *antes* de tu defensa (ABSORBED en el readout).

El Bastión termina **por tiempo, por bajar el escudo o por pulsar Q otra vez** (soltar antes de
tiempo es una decisión: aguantaste el golpe grande, suelta). Y siempre termina con la

**REPRESALIA:** una explosión sobre todo lo que esté a **1,5× el radio del reflejo** (17 bloques):

> daño = (**absorbido × 2** + **defensa × 3**) × todos los multiplicadores del aura

El suelo (defensa × 3) hace que un Bastión que nadie golpeó pegue igual como un muro que cae; lo
absorbido doblado es la recompensa por aguantar. El readout te enseña en vivo **ABSORBED n →
RETURNS m** con la misma fórmula que dispara. Después, **3 s** de descanso de la tecla (la Guardia
vuelve a cero al clavar).

Si la Q no responde, el texto sobre tu cabeza dice por qué: `GUARD 64/100` (no está llena),
`RAISE A SHIELD` (no tienes el escudo en alto) u `ON COOLDOWN`.

## 3. Los 3 niveles de tu mecánica (crecen con el mundo)

| Nivel | Se desbloquea | Reflejo | Represalia |
|---|---|---|---|
| **Despierta** | Muro de Carne | Devuelve **la mitad** del golpe + tu defensa, a 11 bloques | Daño y empuje |
| **Profunda** | Plantera | Devuelve el golpe **entero** y **aturde** lo que toca (jefes un tercio) | **Aturde** lo que golpea (90 ticks; jefes 30) |
| **Perfecta** | Moon Lord | ×1,5 y **18 bloques** | **Te cura** el 10 % de lo que devuelve (tope un cuarto de tu vida) |

Además el aura pega +10 %/+20 % y llega +12 %/+24 % más lejos por nivel. Al morir Plantera y Moon
Lord verás el banner **YOUR MECHANIC DEEPENS** con la lección.

## 4. El árbol de pasivas (rama de Defensa)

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
| Last Bastion | 4 | +20 vida · el aura te cura con cada pulso y llega un 10 % más lejos |
| **Shield Wall** | 4 | La Guardia sube un 25 % más rápido · aura +10 % radio |
| **Held Ground** | 4 | El Bastión dura 1 s más · aura +10 % radio |
| **Riposte** | 5 | El reflejo llega 1,5× más lejos; el aura un 10 % más |
| **Steadfast** | 5 | La Guardia **no baja** con el escudo abajo · aura +10 % radio |
| **Counterweight** | 5 | La Represalia llega un 25 % más lejos y empuja el doble · aura +10 % radio |
| **Iron Resolve** | 6 | Clavado, recibes otro 10 % menos · aura +10 % radio |
| **Unyielding** | 6 | La Represalia pega un 20 % más · aura +10 % radio |
| **Aftershock** | 6 | Una segunda explosión, a la mitad, un segundo después de la Represalia · aura +10 % radio |
| **Phalanx** | 6 | Con el escudo en alto recibes otro 10 % menos; el aura llega un 10 % más lejos |
| **Tremor** | 7 | Clavar el escudo ya es un golpe: todo en el radio del reflejo recibe 3× tu defensa y sale despedido · aura +10 % radio |
| **Anvil** | 7 | Cada golpe contado clavado pesa 1,5× · aura +15 % radio |
| **Immovable Object** (keystone) | 8 | Con el escudo en alto, +15 % de reducción y sin retroceso (cualquier Guerrero con escudo); la Represalia devuelve lo absorbido **triplicado** |

Orden sugerido: los ocho primeros (son la base del aura), **Shield Wall** y **Steadfast** en
cuanto tengas la Q (más Bastiones), **Anvil** y **Unyielding** cuando el jefe pegue fuerte,
**Tremor** para las hordas, y la keystone al final.

## 5. Escudos por etapa (cada uno con su firma)

| Etapa | Escudo | Daño / pulso | Radio | Firma |
|---|---|---|---|---|
| Inicio | Wooden Shield (25 madera) | 9 / 20 t | 8,1 bl | **SPLINTERS:** cada tercer pulso acertado lanza 3 astillas a los enemigos a 2× el radio |
| Hierro | Iron Shield (12 hierro) | 12 / 20 t | 8,75 bl | **TEMPER:** +1 def por pulso acertado con el escudo en alto, tope 8 |
| Mal del mundo | Corrupt Shield (**drop**: Brain 1/2, Eater al morir) | 15 / 18 t | 9,4 bl | **ROT:** cada pulso quita 4 de armadura (5 pilas) para TODOS los golpes que reciba, de quien sea |
| Hielo | Glacial Shield (50 hielo + 8 plata; también en cofres subterráneos) | 17 / 18 t | 10 bl | **FROST:** ralentiza y frostburn; cada tercer pulso seguido sobre un enemigo lo **congela** |
| Infierno | Ember Shield (12 hellstone) | 20 / 16 t | 10,5 bl | **ERUPTION:** On Fire; cada cuarto pulso acertado lanza 5 ascuas que caen ardiendo a tu alrededor |
| Pre-Muro | Holy Shield (12 oro + 10 estrellas) | 24 / 16 t | 11,7 bl | **SANCTUARY:** tú y los aliados dentro del aura recibís Ironskin (+8 def) y una cura ligera |
| Promoción | **Training Shield** (recompensa; lo vende el Eternal) | 30 / 15 t | 10 bl | **DISCIPLINE:** la Guardia sube un 25 % más rápido (solo Guardián) |
| Mitrilo | Mythril Bulwark (14 mitrilo) | 33 / 16 t | 9,7 bl | **RESONANCE:** cada pulso acertado seguido hace el siguiente un 5 % más fuerte (tope +40 %); uno fallido rompe la racha |
| Sagrado | Hallowed Bulwark (14 sagrado + 8 almas de luz; drop 1/4 de los mecánicos) | 41 / 16 t | 10 bl | **RADIANCE:** Cursed Inferno; cada pulso acertado dispara una estrella al enemigo **más lejano** a 2× el radio |
| Eclipse | Nightfall Barrier (Broken Hero Sword + 12 sagrado; drop 1/4 de Mothron) | 48 / 15 t | 10,4 bl | **ECLIPSE:** Ichor; de noche el aura llega un 25 % más lejos y pega un 20 % más |
| Plantera / Golem | Plaguebringer Wall (14 clorofita + 6 beetle husk; drop 1/3 de Plantera) | 57 / 15 t | 10,8 bl | **PLAGUE:** Venom + Cursed Inferno; cada pulso apila Plaga (+4 % de daño recibido de quien sea, 5 pilas) |
| Moon Lord | Luminite Barrier (14 lunar + 6 solar) | 70 / 14 t | 11,25 bl (respira) | **LUNAR TIDE:** Ichor + cura; el aura respira entre 85 % y 135 % de su radio cada 4 s, y en la cresta pega un 20 % más |
| Cima | **Eternal Aegis** (Luminite Barrier + 6 de cada fragmento) | 86 / 14 t | 13 bl | **AEGIS:** Shadowflame + Ichor + cura; la Represalia devuelve lo absorbido **una vez más** y llega el **doble** |

Los tiempos son ticks entre pulsos (60 = 1 s): un escudo de 16 t pulsa casi 4 veces por segundo.
Las firmas que lanzan cosas (astillas, ascuas, estrella) usan proyectiles del juego pintados como
daño Genérico, así que no rompen las reglas del Alma.

## 6. Armadura — la escalera del Guardián (tres sets)

| Set | Nivel | Bonus de set | Lectura |
|---|---|---|---|
| Steelbound (pre-HM, Guerrero) | Minerales del mod | Genérico de Guerrero | Hierro remachado |
| **Wardplate** | Adamantita + almas de noche | Aura +25 % daño y +20 % radio; 64 def | Yelmo alto azul acero con latón |
| **Aegis Bulwark** | Sagrado + almas de poder | Aura +35 % daño y +20 % radio; +6 % reducción; 74 def | Oro ceremonial sobre acero azul |
| **Rampart** | Beetle Husk + Nullsteel + almas de poder (tras Golem) | **El Bastión dura un 25 % más, la Represalia llega un 25 % más lejos, la Guardia sube un 20 % más rápido**; casco +10 % aura, peto +6 % reducción, grebas +4 regen y +6 % velocidad; 93 def | Yelmo de cubo en hierro oscuro con el visor en cruz encendido de azul |

Como el aura y la Represalia escalan con la defensa, **cada punto de armadura es daño**.

## 7. Accesorios — la familia del escudo (se funde en uno)

```
Bulwark Charm ─┬─ Aegis Core ───────┐
               └─ Resonating Ward ──┴─ Wardstone ─┐
Eternal Bulwark ───────────────────────────────────┴─ Adamant Covenant
```

| Pieza | Receta | Qué da |
|---|---|---|
| Bulwark Charm (pre-HM) | Shackle + 14 hierro | Aura +12 % radio, +4 def |
| Aegis Core | Charm + Warrior Emblem + 12 sagrado | Aura +30 % daño, +8 def |
| Resonating Ward | Charm + Obsidian Shield + 10 almas de poder | El aura pulsa un 30 % más rápido y llega un 25 % más lejos, +5 def |
| **Wardstone** (post-Plantera) | Core + Ward + 10 clorofita | Lo de los dos en un hueco, +13 def, **y la Guardia sube un 15 % más rápido** |
| Eternal Bulwark (post-Moon Lord) | Soul of Steel + Avenger Emblem + 12 lunar | Aura +20 % daño y +15 % radio, +12 % melee, +12 def (y regalos al Peleador y al Espadachín) |
| **Adamant Covenant** | Wardstone + Eternal Bulwark + 8 lunar | Todo lo anterior en un hueco (+50 % aura, ×0,7 ritmo, +40 % radio, +25 def) **y la Represalia pega un 25 % más** |

Cada pieza combinada **rechaza** las que absorbe (no puedes llevar el Charm junto al Core), y los
tres covenants se rechazan entre sí porque los tres llevan el Bulwark.

## 8. Stats — qué subir

**Afinidad de Defensa**: define que seas Guardián y da +1 de defensa por cada 12 puntos (hasta
100). Después **Vitality** (+3 de vida y +0,05 % de reducción por punto: más golpes aguantados =
más Guardia y más absorbido) y **Power** (+0,25 % de daño por punto; el aura es daño Genérico, así
que lo recibe). Precision no sirve: el aura no hace críticos.

## 9. Jefes pre-hardmode — jefe a jefe

> Aquí aún no hay Q ni reflejo, pero **la rama de Defensa ya moldea tu aura** y los accesorios de
> escudo cuentan desde el primer día. El estilo es el mismo de principio a fin: **pegarte al jefe
> con el escudo en alto** y dejar que el aura trabaje. El Holy Shield con Sanctuary es el mejor
> amigo de un grupo.

| Jefe | Escudo | Armadura | Cómo |
|---|---|---|---|
| **King Slime** | Wooden / Iron | Soulstone | Se queda quieto entre saltos: métete debajo con el escudo en alto; las astillas del Wooden limpian los slimes que caen |
| **Eye of Cthulhu** | Iron (TEMPER) | Soulstone / Animite | Vuela y embiste: el aura solo pega cuando pasa por ti. Levanta el escudo antes de cada embestida — cada golpe recibido con el escudo arriba es el 10 % menos y, ya de Guardián, será Guardia |
| **Eater / Brain** | Glacial (FROST; cofres o receta) | Animite | Te dropean el **Corrupt Shield** (ROT): la herramienta para ablandar a los siguientes jefes para todo el grupo. Los segmentos del Eater se congelan de tres en tres |
| **Queen Bee** | Corrupt (ROT) / Ember (ERUPTION) | Animite / Revenite | Cuando embiste en horizontal atraviesa tu aura: pulsos gratis. Las abejas se limpian con la erupción |
| **Skeletron** | Ember / Holy | Revenite | Las manos vienen a ti: aura arriba y aguantar. La cabeza gira cerca: es cuando más pulsos entran |
| **Deerclops** | Holy (SANCTUARY) | Revenite | Lento y de pie: el escenario ideal del escudo |
| **Prototype-01** (jefe del mod) | Holy | Revenite o Steelbound | Aguanta los módulos con el escudo en alto y deja que el aura los pele |
| **Wall of Flesh** 🔓 | Holy (24 de base, ~35 con tu defensa y nodos) — pulsa casi 4 veces por segundo en área: contra la boca y los ojos a la vez rinde como una espada de 40 | Steelbound | Camina hacia atrás con el escudo en alto pegado a la boca; los Hungry mueren solos dentro del aura. Al morir: **Guardián**, Training Shield y la Q |

## 10. Jefes hardmode — jefe a jefe

> Ahora tienes la Q. **Regla de oro:** llena la Guardia aguantando lo que el jefe te tira,
> clava el Bastión cuando el jefe esté encima (o vaya a estarlo: aura doble), aguanta la
> ráfaga y suelta con Q justo después del golpe grande. Con Anvil y la keystone, un golpe de
> 200 de un jefe vuelve como 200 × 1,5 × 3 = 900 + el suelo, a todo lo que haya alrededor.

| Jefe | Escudo | Armadura / accesorios | Cómo |
|---|---|---|---|
| **Queen Slime** | Training (DISCIPLINE) | Wardplate + Bulwark Charm | Aterriza sobre ti: clava el Bastión en su aterrizaje y suelta después del pisotón |
| **Los mecánicos** | Mythril (RESONANCE) | Wardplate + Aegis Core / Resonating Ward | Destructor: sus segmentos alimentan la racha de Resonance pulso tras pulso; Gemelos: Bastión cuando Spazmatism embiste; Prime: aguanta los brazos con el escudo en alto y devuélvelos. Te dropean el **Hallowed Bulwark** (1/4) |
| **Plantera** 🔓 Profunda | Hallowed (RADIANCE) / Nightfall (ECLIPSE, de noche) | Aegis Bulwark + Wardstone | Sus ganchos y semillas llenan la Guardia rápido; clava el Bastión pegado a su bulbo. Desde aquí la Represalia **aturde** y el reflejo devuelve entero |
| **Golem** | Plaguebringer (PLAGUE; drop de Plantera o receta) | Aegis Bulwark → **Rampart** | Estático y a puñetazos: cinco pilas de Plaga en segundos, y sus puños llenan la Guardia. Rampart: Bastión más largo, Represalia más lejos |
| **Duke Fishron** | Plaguebringer | Rampart + Wardstone | Sus embestidas atraviesan el aura: Bastión con la Guardia llena antes de la tercera, y suelta al pasar |
| **Empress / Cultist** | Plaguebringer / Nightfall | Rampart | Empress de día no la abraces: es la única a la que no. Cultist: pégate a él entre teleports |
| **Pilares** | Plaguebringer | Rampart | Las hordas son la cena del aura: Tremor al clavar y Aftershock después limpian pantallas |
| **Moon Lord** 🔓 Perfecta | Luminite (LUNAR TIDE) → **Eternal Aegis** | Rampart + Adamant Covenant | Sus rayos y las bolas fantasma llenan la Guardia sola; con el Aegis la Represalia devuelve ×3 (×4 con la keystone) a 34 bloques, y desde aquí **te cura** el 10 % de lo que devuelve |

## 11. Errores comunes

- ❌ **La Guardia no sube** → solo sube con el escudo **en alto** y pulsos que **aciertan** (o
  golpes recibidos). Si nadie está en el aura, no hay Guardia: acércate.
- ❌ **La Q no hace nada** → mira el texto: `GUARD 64/100` (no está llena), `RAISE A SHIELD`
  (levanta el escudo antes de pulsar) u `ON COOLDOWN` (3 s tras la Represalia).
- ❌ **El Bastión se acaba solo** → dura 4 s; bajar el escudo (soltar el clic) lo termina. Held
  Ground (+1 s) y Rampart (+25 %) lo alargan.
- ❌ **La Represalia pega poco** → no absorbiste nada: el suelo es defensa × 3. Clava el escudo
  cuando el jefe vaya a pegarte, no cuando ya se fue. Anvil y la keystone multiplican lo absorbido.
- ❌ **La Guardia se vacía al recolocarme** → Steadfast (no baja con el escudo abajo) o vuelve a
  levantar el escudo antes de 2 s.
- ❌ **Me quedo clavado en el aire / en la lava** → el Bastión planta los pies donde estés: mira
  dónde lo clavas. Q otra vez lo suelta.
