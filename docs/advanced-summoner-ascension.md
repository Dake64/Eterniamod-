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
  cualquier Invocador (daño de invocación, crítico, velocidad de látigo…) y cambia la Ascensión o
  la barra del Advanced Summoner. La lista completa se enseña al dueño antes de programarla.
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
