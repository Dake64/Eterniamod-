# Advanced Summoner: la Ascensión (diseño, 2026-12-06)

Diseñado con el dueño en tres rondas de `/grill-me` ("si a todo" las tres veces). Decisión:
**D-052**. Se programa en la 0.10 (sin publicar), en los pasos del final.

## 0. Por qué se rehace

- **Antes:** su barra (Command) se llenaba sola con el tiempo; la Q era el **Overclock** (5 s con
  +2 huecos y +25 % de velocidad de invocación, que en tModLoader solo acelera los látigos), y el
  bono **Legión** daba hasta +15 % de daño según los huecos llenos. Las Q de las tres subclases
  del Invocador eran lo mismo: "un rato de más daño" (contra D-016).
- **La idea del dueño:** "que el advanced summoner sea la versión mejorada de la clase invocador,
  que esta subclase en su árbol te dé más slots de invocación, y que su habilidad tenga que ver
  con que mejore sus invocaciones".
- Le faltaba además lo que tienen las terminadas: rama completa (tenía 8 nodos y relleno),
  escalera de armaduras (solo Legion Regalia), familia de accesorios que se funde, y su arsenal
  nunca se comparó con vanilla (no hay prueba de daño de invocaciones).

## 1. Las reglas

1. **Sirve con todas las invocaciones**, de vanilla y del mod. Sus 6 bastones (Wisp Lantern →
   Spirit Banner → Construct Core → Fusion Matrix → Sentinel Beacon → Singularity Core) son su
   arsenal propio: se fabrican fundiendo los anteriores y cada criatura ocupa medio hueco (D-014:
   el Beast Tamer doma, el Tech Summoner arma drones, el Advanced Summoner funde).
2. **Más huecos:** +1 al ascender (su estado de subclase; antes +2) y +4 en su rama (nodos 3, 8,
   13 y 18), solo para él.
3. **La barra Command** se llena **mientras tus invocaciones golpean**: con el ejército completo
   (todos los huecos llenos) tarda unos **10 s** de pelea; con menos, más (va en proporción a los
   huecos llenos). Si golpean al **enemigo marcado** (con el látigo o con el clic derecho del
   bastón), se llena el **doble** de rápido. Tras 3 s sin golpes se vacía despacio.
4. **La Q es la ASCENSIÓN** (con la barra llena): **6 s** en que tus invocaciones se ven más
   grandes y brillan, pegan un **20 %** más y cada golpe suyo lanza un **ECO**: una copia
   fantasma del golpe, con el **30 %** de su daño, que salta al enemigo más cercano que no sea el
   golpeado; si no hay otro cerca, golpea al mismo. Al usarla, la barra vuelve a 0.
5. **El descanso:** tras la Ascensión, la Q descansa **10 s**, y la barra no se llena mientras.
6. **Se van** el Overclock y el bono Legión (repetía lo que dan los huecos, D-019). **Se queda**
   la Sinergia de enjambre en sus bastones (se ajusta en el paso 5: hoy llega a +60 %).

## 2. Los escalones (crecen con el mundo)

| Escalón | Cuándo | Qué cambia |
|---|---|---|
| **I** | Al despertar (el Muro) | La Ascensión: 6 s, +20 %, un eco del 30 % |
| **II** | Muere **Plantera** | Dura **7 s** y el eco **salta a 2 enemigos** (en un enemigo solo, uno) |
| **III** | Muere el **Moon Lord** | Dura **8 s**, y **al terminar** cada invocación lanza una explosión final contra el enemigo más cercano |

Las cifras son de partida: la simulación (paso 6) las ajusta para que quede a la par de las
demás subclases (+15-20 % al empezar hardmode, cerca de +100 % tras el Moon Lord).

## 3. La rama Fusion (paso 2)

- **19 nodos y el keystone.** Los huecos en los nodos 3, 8, 13 y 18. Cada nodo da algo a
  cualquier Invocador (daño de invocación, velocidad o alcance de látigo…; nada de crítico: las
  invocaciones no hacen críticos) y cambia la Ascensión o la barra del Advanced Summoner. Lista
  aprobada por el dueño el 2026-12-06 ("si a todo"):

| # | Nodo | Coste | Cualquier Invocador | Advanced Summoner |
|---|---|---|---|---|
| 1 | Rallying Cry | 1 | +4 % daño de invocación | la barra se llena un 15 % más rápido |
| 2 | Herald's Mark | 1 | +6 % velocidad de látigo | el enemigo marcado la llena ×2,5 (antes ×2) |
| 3 | Swelling Ranks | 2 | +4 % daño de invocación | **+1 hueco** |
| 4 | Judgment | 2 | +10 % alcance de látigo | en la Ascensión, +10 % al enemigo marcado |
| 5 | Bright Halo | 3 | +5 % daño de invocación | la Ascensión dura 1 s más |
| 6 | Deep Echo | 3 | +25 % empuje de invocación | el eco lleva el 40 % (antes 30 %) |
| 7 | Far Echo | 3 | +1 hueco de centinela | el eco salta 40 bloques (antes 25) |
| 8 | Gathering Host | 4 | +4 % daño de invocación | **+1 hueco** |
| 9 | Short Vigil | 4 | +20 de vida | la Q descansa 7 s (antes 10) |
| 10 | Exaltation | 4 | +5 % daño de invocación | la Ascensión da +30 % (antes +20 %) |
| 11 | Fading Glory | 5 | +6 % velocidad de látigo | 3 s después, todavía +10 % de daño |
| 12 | Rippling Echo | 5 | +5 penetración de armadura de invocación | un eco que mata salta otra vez |
| 13 | Rising Host | 5 | +4 % daño de invocación | **+1 hueco** |
| 14 | Echoing Lash | 6 | +6 de defensa | en la Ascensión, el látigo también lanza ecos |
| 15 | Unbroken Command | 6 | +5 % daño de invocación | la barra ya no baja fuera de combate |
| 16 | Choir of Echoes | 6 | +20 de vida | el eco salta a uno más (2 desde el Despertar, 3 tras Plantera) |
| 17 | Endless Chorus | 7 | +5 % daño de invocación | cada invocación lanza ecos el doble de seguido |
| 18 | Countless Host | 7 | +4 % daño de invocación | **+1 hueco** |
| 19 | First Light | 7 | +20 de vida | la Última Luz en todos los escalones; antes del Moon Lord, a media fuerza |
| ★ | ETERNAL HOST | 8 | (ninguno) | cada muerte en la Ascensión la alarga 0,5 s (hasta +3 s); al acabar, la barra queda al 25 % |

  Con la rama entera, cualquier Invocador gana +40 % de daño de invocación, +12 % de velocidad y
  +10 % de alcance de látigo, +1 hueco de centinela, +60 de vida, +6 de defensa, +5 de
  penetración y +25 % de empuje. Los huecos de invocación son solo del Advanced Summoner.
- **Keystone ETERNAL HOST:** cada enemigo que tus invocaciones matan durante la Ascensión la
  alarga medio segundo (hasta +3 s), y al terminar deja la barra a un cuarto.
- Los 8 nodos viejos (Fusion Mind, Perfect Fusion, Ultimate Fusion, Synchronized Assault,
  Transcendent Fusion, Hive Mind, Overdrive, Singularity) y el keystone Living Swarm se retiran y
  devuelven sus puntos.

## 4. Las armaduras (paso 3)

Las piezas dan daño de invocación y huecos a cualquier Invocador; el bono de set, solo al
Advanced Summoner.

| Set | Etapa | Su parte | Bono de set (cifras de partida) |
|---|---|---|---|
| **HERALD** (nuevo) | Inicio de hardmode (adamantita/titanio + Almas de Luz) | La barra | se llena un 25 % más rápido y el enemigo marcado la llena el triple |
| **LEGION REGALIA** (rehecha) | Tras los mecánicos (clorofita) | La Ascensión | dura 1 s más y el eco pega un 10 % más |
| **ASCENDANT** (nuevo) | Tras Golem | El ejército | +2 huecos, y en la Ascensión tus invocaciones atraviesan algo más de defensa |

## 5. Los accesorios (paso 4)

```
Commander's Sigil ─┬─ Legion Standard ──┐
                   └─ Herald's Horn ────┴─ Warlord's Banner ─┐
Eternal Crown ──────────────────────────────────────────────┴─ Covenant of the Host
```

- **Commander's Sigil** (antes del Muro): la barra más rápida, +5 % de daño de invocación.
- **Legion Standard** (lleva el Necromantic Scroll, +1 hueco): lo del Sigil, ese hueco y un eco
  más fuerte.
- **Herald's Horn**: el Overclock Governor con otro nombre (la clase interna se queda, así las
  partidas lo conservan); lleva el Papyrus Scarab (+1 hueco): lo del Sigil, ese hueco y una
  Ascensión más larga.
- **Warlord's Banner** (nuevo): los dos en un hueco, y la Q descansa menos.
- **Covenant of the Host** (nuevo): todo, más el Eternal Crown, en un hueco, y la Ascensión pega
  más. Lo fundido no se lleva junto a lo que absorbió.

## 6. Los bastones y el Fusion Whip (paso 5)

- Se quedan los 6 y se fabrican igual; un **7.º bastón tras Plantera** llena el salto entre el
  Sentinel Beacon (tras los mecánicos) y el Singularity Core (tras el Moon Lord).
- Cada criatura con su **firma** (la lista se enseña al dueño antes de programarla).
- Balance: por hueco, **0,85-1x** la invocación de vanilla de su etapa, contando el medio hueco
  y la Sinergia de enjambre. Prueba nueva de daño de invocaciones.
- El **Fusion Whip** (el arma de la promoción) suena y dice **"ASCEND"** cuando la barra está
  llena. Los demás látigos no se tocan.

## 7. La simulación (paso 6)

`tools/sim_advanced_ascension.ps1`: el ejército, la barra, la Ascensión, el eco y el descanso, por
etapa, contra la misma invocación sin la Q. Ajusta las cifras de las secciones 1 y 2.

## 8. Los pasos

1. La mecánica: la barra, la Ascensión y su eco, los 3 escalones, el +1 hueco, quitar el
   Overclock y el bono Legión, la barra en pantalla y los textos.
2. La rama (19 nodos y ETERNAL HOST).
3. Las tres armaduras.
4. Los accesorios.
5. Los 7 bastones, sus firmas, el Fusion Whip y la prueba de daño de invocaciones.
6. La simulación y el ajuste de las cifras.
7. La guía (español e inglés), los textos, y marcarla terminada (`ReleaseState`).

## 9. Lo que se programó

### Paso 1, la mecánica (2026-12-06)

- **Las reglas** en `Content/Progression/AscensionRules.cs` (sin Terraria; la prueba
  `AscensionRulesSmokeTest` lo compila solo): la barra, los 3 escalones, el eco, la última luz,
  el +1 hueco. Las cifras de las secciones 1 y 2, tal cual.
- **El jugador** (`AdvancedSummonerPlayer.cs`, reescrito):
  - la barra sube con cualquier golpe de invocación (minion, centinela o sus disparos), nunca con
    el del látigo (el látigo marca); "marcado" es el enemigo de `MinionAttackTargetNPC`;
  - en descanso (la Q en enfriamiento) la barra no sube;
  - el eco: como mucho uno por invocación cada 10 ticks; busca los dos enemigos más cercanos al
    golpeado (25 bloques) y, si no hay ninguno, golpea al mismo;
  - la última luz (Moon Lord): como mucho 12 ráfagas, una por invocación, al enemigo más cercano
    (40 bloques), con el daño completo de esa invocación.
- **El eco** (`Content/Projectiles/Summoner/AscensionEcho.cs`, dibujo desde `tools/gen_bolts.ps1`):
  un proyectil que vuela al enemigo y golpea al llegar con `SimpleStrikeNPC`, desde el cliente
  del dueño. No choca como un proyectil normal y su golpe no pasa por `OnHitNPCWithProj`: un eco
  nunca crea otro (no hay cadena infinita).
- **El brillo** (`Content/Globals/AscensionGlobalProjectile.cs`): un halo detrás de TODAS las
  invocaciones del jugador ascendido, también las de vanilla. Solo las del mod (Legion, bestias,
  drones) crecen un 25 %: las IA de vanilla pueden leer el tamaño y no se tocan.
- **Multijugador:** el mensaje nuevo `EterniaMessageType.Ascension` lleva el inicio a los demás
  (el servidor lo reenvía), para que vean el brillo. Los golpes y los ecos los decide el dueño.
- **Textos:** el Despertar ("THE ASCENSION", "THE ECHO SPLITS", "THE LAST LIGHT"), el panel de
  subclases (+1 hueco) y la barra (`AdvancedSummonerUI.cs`: COMMAND, x2 en el marcado, READY o
  SET KEY, ASCENSION, REST, y la línea ARMY con los huecos).
- **Puentes hasta el paso 2:** cuatro nodos viejos de la rama siguen haciendo algo con la
  mecánica nueva (Perfect Fusion: la barra +50 %; Transcendent Fusion: +20 % más de daño en la
  Ascensión; Ultimate Fusion: eco +10 %; Overdrive: +3 s). Los ganchos del equipo ya son los
  nuevos (`AccCommandRateMult`, `AccEchoShare`, `AccAscensionBonusTicks`): el Herald's Horn
  (Overclock Governor) da +1 s, el Legion Standard y el set Legion Regalia +10 % de eco, la
  Eternal Crown +5 %. **Sus descripciones siguen viejas** hasta los pasos 2 a 4.
- **Pruebas:** `AscensionRulesSmokeTest` (nueva) y, al día, `AdvancedSummonerSourceSmokeTest`,
  `SubclassMechanicsSourceSmokeTest`, `AccessorySourceSmokeTest` y `ArmorSourceSmokeTest`.
  Compila; 190/190. **Sin jugar.**

### Paso 2, la rama (2026-12-06)

- **El árbol** (`PassiveRegistry.cs`): los 19 nodos de la sección 3, en una sola cadena, con los
  costes de las demás ramas escritas (1, 1, 2, 2, 3, 3, 3, 4, 4, 4, 5, 5, 5, 6, 6, 6, 7, 7, 7); el
  keystone **ETERNAL HOST** cuesta 8. Los 8 nodos viejos, sus 11 nodos de relleno y Living Swarm
  se retiran (`RetiredPassives`): una partida que los tenga recupera sus puntos al cargar.
- **Lo de cualquier Invocador** está en `EterniaStatsPlayer.cs`; **lo del Advanced Summoner**, en
  `AdvancedSummonerPlayer.ApplyBranch`, que lee cada nodo por su nombre. Las cifras, en
  `AscensionRules` (sección "THE FUSION BRANCH").
- **Detalles:**
  - el eco busca ya hasta 3 enemigos (Choir of Echoes), los más cercanos primero, sin crear basura;
  - el eco lleva banderas: ráfaga final (`NovaFlag`) y "salta otra vez si mata" (`RippleFlag`);
    cuando mata, se lo dice al dueño (`OnEchoKill`);
  - **ETERNAL HOST** cuenta las muertes por golpe de invocación y por eco (no por látigo); alarga
    también el descanso para que siga entero después, y manda el tiempo nuevo a los demás
    jugadores (su copia solo cambia el tiempo, sin repetir el anuncio);
  - la barra muestra el multiplicador real del marcado ("x2.5" con Herald's Mark), "GLORY"
    mientras dura Fading Glory, y en el descanso el 25 % que deja ETERNAL HOST;
  - se quitaron los "puentes" del paso 1 (Perfect Fusion, Transcendent Fusion, Ultimate Fusion y
    Overdrive).
- **Pruebas:** `FusionBranchSourceSmokeTest` (nueva: cada tarjeta contra su código, las cifras, el
  keystone y los reembolsos); al día `AscensionRulesSmokeTest`, `AdvancedSummonerSourceSmokeTest`,
  `PassiveRuntimeEffectsSourceSmokeTest` y `PassiveTreeDepthSourceSmokeTest` (Invocador: 35 nodos).
  Compila; 191/191. **Sin jugar.**

### Paso 3, las armaduras (2026-12-06)

Las piezas dan huecos y daño de invocación a cualquier Invocador; el bono de set mira primero
`IsActiveAdvancedSummoner()` y, si no lo eres, no hace nada (como las escaleras del Energy Gunner).

| Set | Etapa y receta | Defensa | Piezas | Bono de set |
|---|---|---|---|---|
| **Herald** (nuevo, rosa) | adamantita/titanio + seda + Almas de Luz | 6 / 9 / 7 | +1 hueco +6 %; +1 hueco +8 %; +6 % velocidad de látigo y +8 % de movimiento | la barra se llena un 25 % más rápido, y el marcado la llena **una vez más** (x3 en vez de x2; con Herald's Mark, x3,5) |
| **Legion Regalia** (rehecho) | clorofita + Almas de Luz (igual que antes) | 10 / 14 / 10 | sin cambios: +1 hueco +8 %; +1 hueco +14 %; +10 % látigo y +8 % movimiento | la Ascensión dura **1 s más** y el eco lleva un **10 % más** del golpe. Ya no da +2 huecos a cualquiera ni la barra +50 % |
| **Ascendant** (nuevo, cian) | Caparazones de escarabajo (Golem) + Nullsteel + Almas de Vista | 11 / 15 / 11 | +1 hueco +12 %; +1 hueco +14 %; +8 % daño y +10 % movimiento | **+2 huecos**, y en la Ascensión las invocaciones ignoran **10 de defensa** más |

- **Ganchos nuevos** en `AdvancedSummonerPlayer`: `AccMarkedBonus` (se suma al multiplicador del
  marcado, encima de Herald's Mark; la barra muestra el total) y `AccAscensionArmorPen` (solo
  mientras dura la Ascensión). Se reinician en cada fotograma, como los demás.
- **El arte** sale de `tools/gen_armor.ps1`, con dos formas de casco nuevas: `heraldcap` (gorro
  azul con un rollo color pergamino, una cola de tela por la nuca y la insignia dorada) y
  `sunburst` (gorro marfil con banda de oro y rayos de luz alrededor). Herald: capa (`mantle`) y
  botas vendadas (`wraps`); Ascendant: túnica (`robeflow`) y bajo de túnica (`robehem`). Las
  escaleras se distinguen en las tres piezas y en el color (azul real, violeta, marfil).
- **El revisor** (`sprite_check`): sin avisos de verdad; la corona da "contorno claro" porque sus
  rayos brillan (como el halo de Legion), y los petos dan el aviso de tamaño que dan todos los del
  mod.
- **Pruebas:** al día `ArmorSourceSmokeTest` (los 2 sets y el gancho de cada uno),
  `SubclassArmorSourceSmokeTest` (la puerta `IsActiveAdvancedSummoner` y la escalera de 3 sets),
  `ArmorSpriteQualitySourceSmokeTest` (44 sets, 132 iconos) y `AdvancedSummonerSourceSmokeTest`
  (los dos ganchos). Compila; 191/191. **Sin jugar.**

### Paso 4, los accesorios (2026-12-06)

Una sola familia (`Content/Items/HostFamily.cs`), como la del Energy Gunner: cada pieza combinada
da lo de sus partes en un solo hueco (el Sigil cuenta una vez), añade lo suyo y no se puede llevar
junto a lo que absorbió.

| Pieza | Etapa y receta | Para cualquier Invocador | Para el Advanced Summoner |
|---|---|---|---|
| **Commander's Sigil** | Antes del Muro (grillete, huesos, plata) | +5 % de daño | la barra un 30 % más rápida |
| **Legion Standard** | Sigil + Necromantic Scroll + 8 Almas de Noche | +1 hueco, +5 % | lo del Sigil y el eco un 10 % más |
| **Herald's Horn** (antes Overclock Governor) | Sigil + Papyrus Scarab + 10 Almas de Vista | +1 hueco, +5 % | lo del Sigil y la Ascensión 1 s más |
| **Warlord's Banner** (nuevo) | Standard + Horn + 10 de Ectoplasma (tras Plantera) | +2 huecos, +5 % | todo lo anterior y la Q descansa 2 s menos (nunca menos de 3 s) |
| **Eternal Crown** | igual que antes | +14 %, +2 huecos | la barra un 30 % más rápida y el eco un 5 % más (y lo suyo para el Beast Tamer y el Tech Summoner) |
| **Covenant of the Host** (nuevo) | Banner + Eternal Crown + 8 barras lunares | +19 %, +4 huecos | todo lo anterior (la barra un 69 % más rápida, el eco un 15 % más) y la Ascensión pega un 10 % más |

- **Cambios en las piezas viejas:** el Legion Standard daba la barra +40 % y el eco +10 %; ahora
  lleva lo del Sigil (+30 % y +5 % de daño). Su receta ya no pide el Summoner Emblem (que es suerte
  en el Muro); pide 8 Almas de Noche. El Herald's Horn ya no da velocidad de látigo; da lo del
  Sigil y +1 hueco. La clase interna sigue siendo `OverclockGovernor`: las partidas que lo tienen
  lo conservan, solo cambia su nombre en el juego.
- **Ganchos nuevos** en `AdvancedSummonerPlayer`: `AccRestCutTicks` (el descanso, con el mínimo
  de `AscensionRules.RestFor(shortVigil, cut)`) y `AccAscensionDamage` (solo en la Ascensión).
- **El arte** sale de `tools/gen_items.ps1`, con tres formas nuevas: `horn` (un cuerno de latón
  con el banderín azul del heraldo), `warbanner` (un estandarte carmesí colgado de una cruceta,
  con dos espadas cruzadas) y `hostseal` (un sello de oro con rayos de luz y una corona sobre
  marfil). El revisor solo avisa de "contorno claro": los rayos brillan a propósito y la tela del
  estandarte es más oscura que su borde (74 %).
- **Pruebas:** nueva `HostFamilySourceSmokeTest` (las sumas, las recetas, que se rechacen en los
  dos sentidos, los dibujos y los textos); al día `AccessorySourceSmokeTest`,
  `AscensionRulesSmokeTest` (el descanso recortado y su mínimo), `AdvancedSummonerSourceSmokeTest`
  y `FusionBranchSourceSmokeTest`. Compila; 192/192. **Sin jugar.**
