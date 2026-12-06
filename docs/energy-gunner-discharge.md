# Energy Gunner: la Temperatura que se gasta (diseño, 2026-12-05)

Diseñado con el dueño en cuatro rondas de `/grill-me` (respuestas: "si a todo" tres veces y
"siii esta bien"). Decisión: **D-051**. Se programa en la 0.10, en los pasos del final.

## 0. Por qué se rehace

- **Antes:** disparar calentaba el arma. De 40 a 70 % daba +10 % de daño y cadencia; de 70 a
  99 %, +20 % y críticos; al 100 % se sobrecalentaba (30 de daño verdadero, fuego, bloqueo).
- **El problema:** la mejor jugada era siempre la misma: quedarse entre 70 y 99 %. Un
  termostato, sin decisiones (el mismo fallo que el Momentum del viejo Gunner).
- **No tenía habilidad en la Q**, ni escalera de armaduras (solo Reactor Suit), ni familia de
  accesorios completa, y su rama eran 8 nodos de "+stat + un detalle".

## 1. Las reglas

1. **Solo las armas de energía calientan** (las 21 del mod y la Energy Sidearm). Las armas de
   vanilla y las del Gunslinger no. No hay candado: puedes llevar cualquier arma.
2. **La Q es la DESCARGA:** todo tu calor sale como un **rayo** que atraviesa enemigos en línea
   durante cerca de un segundo. Más calor = más fuerte. El calor queda en 0.
3. **Mínimo 30 %** de calor para descargar. **Sin enfriamiento fijo**: el coste es el calor.
4. **Mantener el calor da poco:** en las zonas calientes, solo **cadencia**. El daño grande está
   en la Descarga (D-018: gastar da más que sostener).
5. **Sobrecalentarse sigue siendo el riesgo:** duele y bloquea el arma. Así cada ciclo es una
   decisión: "¿descargo ya al 85 % o aprieto hasta el 95 % y me arriesgo?".

## 2. Lo que crece con cada jefe (los escalones de siempre)

| Escalón | Qué trae |
|---|---|
| Muro (Awakened) | La Descarga. Sobrecalentado: bloqueado hasta enfriarse al 30 % |
| Plantera (Deepened) | **La línea roja:** una Descarga al **90 %+** es una **Sobrecarga**: x1,5 y su línea se queda ardiendo 3 s donde pasó el rayo. Sobrecalentado: se libera al 60 % |
| Moon Lord (Perfected) | Sobrecalentarse **ya no bloquea** (ventila al 40 % y sigues; aún duele). La Descarga dura más y se **barre con el cursor** |

## 3. Cómo se nota (los tres sitios)

- **Números:** la barra de calor con una marca al **30 %** ("lista") y la **línea roja al 90 %**;
  la lectura dice cuánto pegará la próxima Descarga.
- **Cuerpo:** el arma suelta vapor y chispas cada vez más fuertes al calentarse.
- **Golpe:** el rayo, con un destello y un temblor que crecen con el calor gastado.

## 4. La rama Energy (19 nodos + MELTDOWN)

Los 8 nodos de antes (Energy Core, Overcharge, Plasma Reactor, Ion Surge, Fusion Cannon,
Overload, Particle Beam, Reactor Core) y la keystone **Overcharged Core** se retiran y devuelven
sus puntos (`PassiveRegistry.RetiredPassives`). **Overcharge** es especial: la rama Infinity
tiene un nodo con el mismo nombre (cuesta 6, tras Long Burn), y la partida guarda una sola lista
de nombres. Si lo tienes **sin** Long Burn, era el de Energy: se quita y te devuelve 1 punto
(`RewrittenKeystones`). Si lo tienes **con** Long Burn, es el de Infinity y se queda.

El nodo 16 se iba a llamar Residual Charge, pero ese nombre ya lo usa la rama Infinity: se llama
**Lingering Charge**. Cada carta dice primero lo que da a cualquier Ranger y luego, tras
"Energy Gunner:", lo que hace con la Descarga.

| # | Nodo | Coste | Para cualquier Ranger | Energy Gunner |
|---|---|---|---|---|
| 1 | Heat Sink | 1 | +4 % daño a distancia | El calor espera 1 s más antes de enfriarse |
| 2 | Capacitor | 1 | +4 % cadencia | La Descarga está lista desde el 25 %, no el 30 % |
| 3 | Focused Lens | 2 | +10 % crítico | El rayo es un tercio más ancho |
| 4 | Thermal Feedback | 2 | +6 % daño | Tus disparos calientan un 15 % más |
| 5 | Overclock | 3 | +8 % cadencia | El bono de la zona caliente empieza en el 30 %, no el 40 % |
| 6 | Refractory Lining | 3 | +6 defensa | Sobrecalentarte te quema un tercio menos |
| 7 | Expanded Core | 3 | +5 % daño | +20 de calor máximo |
| 8 | Scorch | 4 | +10 % crítico | La Descarga prende fuego 4 s |
| 9 | Afterglow | 4 | +5 % daño | La Descarga te deja al 15 %, no en 0 |
| 10 | Long Exposure | 4 | +5 % daño | El rayo dura un tercio más |
| 11 | Chain Reaction | 5 | +20 vida | Cada enemigo que mata la Descarga devuelve 10 % de calor |
| 12 | Red Zone | 5 | +4 % crítico | La línea roja empieza en el 85 % (desde Plantera) |
| 13 | Plasma Conduits | 5 | +5 penetración | El rayo atraviesa bloques |
| 14 | Emergency Vent | 6 | +20 vida | Un sobrecalentamiento libera el arma un 25 % antes |
| 15 | Overload Coil | 6 | +5 % daño | La Sobrecarga pega x1,75, no x1,5 |
| 16 | Lingering Charge | 6 | +4 % crítico | 3 s tras el rayo, tus disparos de energía pegan +15 % (y salen un cuarto más grandes, para que se vea) |
| 17 | Burning Ground | 7 | +5 % daño | La línea de fuego dura y quema el doble |
| 18 | Pressure Valve | 7 | +20 vida | Un sobrecalentamiento golpea a los enemigos a menos de 14 casillas por un 10 % de lo que guardaba el calor |
| 19 | Twin Coils | 7 | +5 % daño | La Descarga lanza un segundo rayo fino (mitad de ancho, no sigue al cursor) al enemigo más cercano que esté a 10° o más del primero, por un 40 % de cada golpe |
| ★ | **MELTDOWN** | 8 | — | Al 100 %, en vez de bloquearse, sale sola una Descarga gratis que **siempre** es Sobrecarga (aunque aún no hayas matado a Plantera), con su línea ardiendo; la quemadura te sigue doliendo |

Las cifras de cada carta viven en `EnergyDischargeRules` (sección "THE ENERGY BRANCH") y la
prueba `tests/EnergyBranchSourceSmokeTest.ps1` comprueba carta por carta que el código hace lo
que dice.

## 5. Armaduras (tres sets de hardmode)

| Etapa | Set | Idea del dibujo | Bono del set (solo si eres Energy Gunner) |
|---|---|---|---|
| Inicio de hardmode | **Coilwright** (nuevo) | gorra de cuero con gafas de cobre y lente cian, bobinas de cobre en los hombros, cristal de energía en el pecho | **El ciclo:** la Descarga está lista con 10 % menos de calor (20 %; 15 % con Capacitor), y al enfriarse el calor, lo guardado se enfría la mitad de rápido |
| Tras los mecánicos | **Reactor Suit** (existe) | el de ahora | **La Descarga:** tus disparos calientan un 15 % menos (caben más en el calor) y la Descarga paga un 20 % más |
| Tras Golem | **Fusion Exo** (nuevo) | casco blanco cerrado con un visor ancho naranja, hombreras de placas | **La línea roja:** empieza 10 % más abajo (80 %; 75 % con Red Zone) y la Sobrecarga multiplica 0,25 más (x1,75; x2 con Overload Coil) |

Las piezas dan lo mismo que las de su escalón en las otras escaleras de Ranger: el Coilwright
como el Duelist y el Stalker, el Reactor Suit como el Gunslinger Rig y el Hawkeye Garb, y el
Fusion Exo como el Marshal y el Sunhawk (su peto da +4 % de crítico en vez de ahorrar munición,
porque las armas de energía no gastan). Pisos que nada puede cruzar: la Descarga nunca está lista
por debajo del 10 % y la línea roja nunca baja de la zona crítica (70 %).

## 6. Accesorios (la familia del reactor)

Coolant Rig → Heat Sink Array → Refractory Plating, más una pieza nueva para la Descarga:
**Arc Condenser** (+daño de la Descarga; se iba a llamar Capacitor Bank, pero ese nombre ya es
un accesorio del Tech Summoner). Se funden por pasos hasta el **Covenant of the Reactor**, que
se une al **Eternal Sight** y rechaza los otros dos covenants de Ranger.
**Refractory Plating** ya no anula el daño del sobrecalentamiento: lo **reduce a la mitad**
(si no costara nada, siempre llenarías al 100 %).

```
Coolant Rig ─┬─ Heat Sink Array ─────┐
             └─ Refractory Plating ──┴─ Arc Condenser ─┐
Eternal Sight ─────────────────────────────────────────┴─ Covenant of the Reactor
```

| Pieza | Etapa | Lo suyo (solo cuenta si eres Energy Gunner, salvo los stats) | Receta |
|---|---|---|---|
| Coolant Rig | antes del Muro | disparos de energía calientan 10 % menos; +4 % de crítico | fragmentos, circuitos, grillete |
| Heat Sink Array | hardmode | lo del Rig + lo guardado se enfría un 25 % más despacio; +6 % de crítico | Rig + Ranger Emblem + baterías |
| Refractory Plating | hardmode | lo del Rig + el sobrecalentamiento quema la mitad; +6 de defensa | Rig + Obsidian Shield + lingotes sagrados |
| Arc Condenser | tras Plantera | todo lo anterior (el Rig una vez) + **la Descarga paga 15 % más** | Array + Plating + Shroomite |
| Covenant of the Reactor | tras el Moon Lord | el Condenser + el Eternal Sight + **la Descarga paga otro 20 % más** (en total: calor x0,765, Descarga +45 %) | Condenser + Sight + Luminita |

El **Eternal Sight** le daba al Energy Gunner "enfría 30 % más rápido"; ahora le da "la Descarga
paga 10 % más" (y sigue: disparos 15 % más fríos). Los covenants de la Caza y del Duelo copian
ese cambio. El tónico **Coolant Draught** tampoco anula ya el sobrecalentamiento: quema la mitad,
y sus disparos calientan 15 % menos (antes 30 %).

## 7. El arsenal: las 21 firmas (y la Energy Sidearm)

Se quedan las 21 armas (quitarlas rompería partidas y recetas). Cada una entre **0,85x y 1x**
de la vanilla de su etapa (la prueba `EnergyDpsSourceSmokeTest` pasa a esa ventana), y cada una
con su firma:

| Etapa | Arma | Firma |
|---|---|---|
| Promoción | Energy Sidearm | Arma de energía de verdad: sin munición, poco calor; suena al llegar al 30 % |
| Inicio HM | Laser Rifle | Línea firme: su calor por disparo no cambia; su Descarga dura un tercio más |
| Inicio HM | Pulse SMG | Ráfaga fría: tras 1 s de fuego seguido, cada disparo calienta la mitad |
| Inicio HM | Plasma Carbine | Balas calientes: desde el 40 %, queman 2 s |
| Inicio HM | Beam Pistol | Punta de lanza: cada enemigo que atraviesa le da +1 de calor |
| Inicio HM | Railgun Mk II | Peso muerto: calienta mucho; desde el 60 % empuja y atraviesa el doble |
| Tras mecánicos | Plasma Shotgun | A quemarropa: a menos de 6 bloques los perdigones estallan también sobre el blanco (+25 %) |
| Tras mecánicos | Tesla Cannon | Arco extra: desde el 70 %, su rayo salta a un enemigo más |
| Tras mecánicos | Ion Rifle | Carga iónica: cada acierto suma +3 % de daño recibido de tus armas de energía (hasta 5, 4 s) |
| Tras mecánicos | Photon Blaster | Empuje fotónico: su retroceso crece con el calor |
| Tras mecánicos | Hyper Beam | Haz sostenido: su Descarga ya se barre con el cursor antes del Moon Lord |
| Tras mecánicos | Pulse Accelerator | Acelera: +2 % de cadencia por disparo seguido, hasta +20 %; vuelve a 0 al descargar |
| Tras mecánicos | Quantum Rifle | Salto cuántico: 1 de cada 5 disparos golpea dos veces |
| Tras mecánicos | Arc Cannon | Electrifica: sus arcos quitan 8 de defensa 4 s |
| Tras Plantera | Fusion Rifle | Corre caliente: calienta un 30 % más, pero pasada la línea roja pega +25 % |
| Tras Plantera | Neutron Launcher | Gravedad: su bola atrae un poco a los enemigos cercanos |
| Tras Plantera | Nova Cannon | Nova: su explosión golpea también al blanco, por un tercio |
| Tras Moon Lord | Celestial Beam | Lluvia de estrellas: cada 8 disparos cae una estrella sobre el blanco (x2 de daño) |
| Tras Moon Lord | Antimatter Cannon | Aniquilación: su explosión crece con el calor |
| Tras Moon Lord | Eternia Reactor Cannon | Reactor gemelo: su Descarga lanza dos rayos |
| Tras Moon Lord | Singularity Rifle | Singularidad: cada 5 disparos abre un pozo que atrae 1 s |
| Tras Moon Lord | Stellar Railgun | Estela estelar: cada enemigo que golpea recibe otro golpe (x0,5) |

## 8. Los números

Por simulación, como las otras subclases: `tools/sim_energy_discharge.ps1` compara "nunca
descargar" con "descargar bien". Meta, la del Gunslinger: cerca de +10-20 % en el Muro y hasta
+90 % tras el Moon Lord, sin tocar los topes de los jefes.

La simulación juega 2 minutos contra un jefe, tick a tick, y mide tres cosas por equipo típico de
cada etapa: el arma **sin calor** (lo que mide la prueba de DPS), **nunca descargar** (aprieta el
gatillo, se sobrecalienta y espera) y **descargar bien** (descarga cuando el siguiente disparo lo
sobrecalentaría; tras Plantera eso ya es Sobrecarga). Supone que un rayo fijo acierta el 80 % de
sus golpes a un jefe que se mueve (el que se barre, todos) y la línea ardiendo, la mitad.

| Etapa (equipo) | Descargar bien, contra el arma sola | Nunca descargar |
|---|---|---|
| Muro (Coilwright + Coolant Rig; Laser, Pulse SMG, Railgun) | +14 a +22 % | la mitad |
| Tras los mecánicos (Reactor Suit + Heat Sink Array) | +20 a +28 % | algo más de la mitad |
| Tras Plantera (Fusion Exo + Arc Condenser; Nova) | +38 % | menos de la mitad |
| Pelea del Moon Lord (Fusion Rifle) | +57 % | menos de la mitad |
| Tras el Moon Lord (Fusion Exo + Reactor Covenant) | +77 a +121 % (el Reactor Cannon, el más alto) | igual que el arma, pero quemándose 150-170 de vida por minuto |

Las referencias, medidas igual: Gunslinger +11/+16/+44/+50/+94 %; Archer +16/+30/+33/+79/+114 %.
El ajuste que hizo falta para llegar aquí está en la nota del paso 6 (sección 9).

## 9. Orden de trabajo (un commit por paso, preguntando)

1. La mecánica: la Descarga en la Q, el calor nuevo, la línea roja y los escalones, la barra,
   el cuerpo y el rayo. **Programado el 2026-12-05 (compila y pasan las pruebas; sin jugar).**
   Cómo quedó:
   - Cada disparo de energía suma su calor y **guarda su daño** (el daño del arma con tus bonos,
     por cada proyectil: la escopeta guarda sus cinco perdigones). Al enfriarse, lo guardado se
     enfría en la misma proporción.
   - La Descarga paga el **30 %** de lo guardado, repartido en 6 golpes (uno cada 10 ticks) a
     todo lo que toque el rayo: 50 casillas, se para en las paredes. No hace crítico, para que
     la cifra de la barra sea exacta. Mientras dura, tus armas no disparan (las pociones sí).
     *(El paso 6 cambió esto: paga el 20 %, las armas disparan durante el rayo y un rayo más largo
     golpea más veces.)*
   - Cadencia por calor: +5 % desde el 40 % y +10 % desde el 70 %. Nada de daño ni crítico.
   - Escalones: Plantera abre la línea roja (x1,5 y la línea ardiendo: un 10 % de un golpe cada
     medio segundo durante 3 s, con fuego) y la Descarga paga +10 %; el Moon Lord: el rayo dura
     1,5 s, sigue al cursor, el sobrecalentamiento ventila al 40 % sin bloquear y paga +20 %.
   - La barra: marca dorada al 30 %, línea roja al 90 % (tenue antes de Plantera) y la lectura
     "DISCHARGE 306" u "OVERLOAD 459" con lo que pagará.
   - El cuerpo: vapor desde el 40 %, chispas desde el 70 %, chispas rojas y luz en la línea roja
     (con un anillo y un sonido al llegar). Solo lo ve el dueño: el calor no viaja por red.
   - (Los 8 nodos viejos siguieron haciendo lo suyo hasta el paso 2.)
   - Archivos: `Content/Progression/EnergyDischargeRules.cs` (las reglas y cifras),
     `Content/Projectiles/Ranger/EnergyDischarge.cs` (el rayo; su dibujo sale de
     `tools/gen_bolts.ps1`), `EnergyShooterPlayer.cs`, `EnergyHeatUI.cs`. Pruebas:
     `EnergyDischargeRulesSmokeTest.ps1` (nueva) y `EnergyGunnerTemperatureSourceSmokeTest.ps1`
     (reescrita).
2. El árbol (sección 4). **Programado el 2026-12-05 (compila y pasan las pruebas; sin jugar).**
   Cómo quedó:
   - Los 19 nodos y MELTDOWN, como en la sección 4. Lo que da a cualquier Ranger está en
     `EterniaStatsPlayer`; lo de la Descarga, en `EnergyShooterPlayer.ApplyBranch`, que lee los
     nodos cada fotograma y solo si eres Energy Gunner.
   - Las marcas de la barra se mueven con los nodos: la dorada al 25 % con Capacitor y la roja al
     85 % con Red Zone. Ahora caen justo en su porcentaje, no al borde de un segmento.
   - El rayo lleva banderas para los nodos (ancho, fuego, atravesar bloques, línea ardiendo
     doble, rayo fino).
   - Se quitó el efecto de "Plasma Conductors" de los nodos viejos (los disparos que atravesaban
     y quemaban en la zona crítica). Ese archivo ahora agranda los disparos de Lingering Charge.
   - Pruebas: `EnergyBranchSourceSmokeTest.ps1` (nueva); se pusieron al día
     `EnergyDischargeRulesSmokeTest`, `EnergyGunnerTemperatureSourceSmokeTest`,
     `PassiveRuntimeEffectsSourceSmokeTest` y `PassiveTreeDepthSourceSmokeTest` (Ranger: 65 nodos).
3. Las tres armaduras (sección 5). **Programado el 2026-12-05 (compila y pasan las pruebas; sin
   jugar).** Cómo quedó:
   - `CoilwrightSet.cs` y `FusionExoSet.cs` (nuevos) y `ReactorSuitSet.cs` (bono nuevo; pasa de
     Yellow a Lime, peto 16 → 15 de defensa, grebas +10 % → +6 % de velocidad, para quedar como
     sus pares del mismo escalón).
   - Recetas: Coilwright = barras de Adamantita/Titanio + Energy Crystal + Soul of Light; Fusion
     Exo = Shroomite + Nullsteel + Plasma Core (de los marcianos); el Reactor Suit no cambia.
   - Cuatro ganchos nuevos en `EnergyShooterPlayer` (`AccReadyDrop`, `AccStoreKeep`,
     `AccRedLineDrop`, `AccOverloadBonus`); los pisos están en `EnergyDischargeRules`.
   - Los dibujos salen de `tools/gen_armor.ps1`: dos cascos nuevos (`goggles`, `fusionhelm`) y un
     peto nuevo (`coilrig`). El revisor no da avisos.
4. La familia de accesorios (sección 6). **Programado el 2026-12-05 (compila y pasan las
   pruebas; sin jugar).** Cómo quedó:
   - `ReactorFamily.cs` (nuevo) decide qué piezas no se llevan juntas, como `DuelFamily`.
   - `ArcCondenser.cs` y `ReactorCovenant.cs` (nuevos); `CoolantRig`, `HeatSinkArray` y
     `RefractoryPlating` reescritos. La Plating baja de Yellow a Pink y ya no pide Plasma Cores
     (de los marcianos), sino lingotes sagrados.
   - El escudo de sobrecalentamiento (`AccOverheatShield`) desapareció: ahora hay un gancho
     `AccBurnMult` (x0,5 la Plating y el tónico) y `EnergyDischargeRules.BurnFor` lo aplica, sin
     que llegue nunca a 0 por diseño (30 → 15; con Refractory Lining y tónico, 5).
   - Los iconos nuevos salen de `tools/gen_items.ps1` (formas `condenser` y `reactorseal`); el
     revisor no da avisos.
   - Prueba nueva: `ReactorFamilySourceSmokeTest.ps1`; puestas al día `AccessorySourceSmokeTest`,
     `HuntFamilySourceSmokeTest`, `DuelFamilySourceSmokeTest`, `MechanicTonicsSourceSmokeTest`,
     `EnergyDischargeRulesSmokeTest`, `EnergyGunnerTemperatureSourceSmokeTest` y
     `EnergyBranchSourceSmokeTest`.
5. Las 21 firmas, la Energy Sidearm y la ventana de daño (sección 7). **Programado el 2026-12-05
   (compila y pasan las pruebas; sin jugar).** Cómo quedó:
   - `EnergySignatureRules.cs` (nuevo, sin tipos de Terraria) guarda las cifras y las reglas de
     las 21 firmas. Cada disparo lleva su firma y el calor al disparar en `ai[1]` y `ai[2]`, que
     viajan por red; `EnergyBoltSignatures.cs` (nuevo) hace lo que dice la firma cuando el disparo
     vuela y cuando golpea. Los golpes los decide el dueño del disparo; los tirones de gravedad,
     el servidor (nunca a un jefe ni a lo que no se deja empujar).
   - Dos debuffs de NPC nuevos: `Electrified` (-8 de defensa, como el Ichor) e `IonCharge`; su
     estado vive en `EnergySignatureGlobalNPC.cs`. Un proyectil nuevo: `SingularityWell.cs` (el
     pozo, 1 s, golpea un 10 % cada cuarto de segundo). Sus dibujos salen de `tools/gen_buffs.ps1`
     y `tools/gen_bolts.ps1`.
   - `IEnergyWeapon` gana perillas con valor por defecto (el calor de este disparo, el largo, el
     barrido y los rayos de la Descarga, el aviso de "lista"); `EnergyShooterPlayer` las lee del
     arma en la mano y cuenta los disparos seguidos (se corta tras 15 ticks sin disparar o al
     descargar).
   - La **Energy Sidearm** ya es un arma de energía: sin munición, dispara un `EnergyBolt`,
     3 de calor y suena ("READY") al llegar a la marca dorada.
   - **La ventana de daño 0,85x-1x** movió mucho los números (daño viejo → nuevo): Pulse SMG
     20 → 26, Plasma Carbine 24 → 30, Laser Rifle 30 → 43, Beam Pistol 34 → 52, Railgun 95 → 130
     (y 8 → 12 de calor), Plasma Shotgun 22 → 21, Tesla 40 → 44, Ion 55 (igual), Photon 78 → 54,
     Hyper Beam 60 → 34, Pulse Accelerator 42 → 25, Quantum 70 → 49, Arc 60 → 69, Fusion 90 → 60,
     Neutron 110 → 121, Nova 120 → 81, Celestial 120 → 94, Antimatter 150 → 254, Reactor 180 →
     117, Singularity 200 → 362, Stellar 260 → 443. La prueba cuenta lo que la firma añade sobre
     un solo enemigo (la escopeta x1,25, el Ion x1,15, el Accelerator y el Quantum x1,2, Fusion
     x1,25, Nova x4/3, Celestial x1,25, Singularity x1,08, Stellar x1,5). Todas quedan entre
     0,92x y 1,00x.
   - Las etiquetas de etapa de los textos se corrigieron por receta: Photon, Pulse Accelerator,
     Quantum, Arc y Hyper Beam son de tras los mecánicos; Fusion, Neutron y Nova, de tras Plantera.
   - Prueba nueva: `EnergySignaturesSourceSmokeTest.ps1` (compila las reglas solas y comprueba
     que cada arma lleva su firma); `EnergyDpsSourceSmokeTest` pasa a la ventana 0,85x-1x;
     puestas al día `EnergyBranchSourceSmokeTest` y `ReactorFamilySourceSmokeTest`.
6. La simulación y los números finales (sección 8). **Programado el 2026-12-05 (compila y pasan las
   pruebas; sin jugar).** Cómo quedó:
   - `tools/sim_energy_discharge.ps1` (nuevo) copia el calor, el enfriamiento, el bloqueo, la
     Descarga y la línea ardiendo, y compara "antes" (pasos 1 a 5) con "ahora".
   - **Lo que encontró:** con los números de los pasos 1 a 5, descargar bien rendía MENOS que el
     arma sola en casi todo (de -5 % a -58 %), y tras el Moon Lord era peor que no descargar nunca.
     Tres causas: las armas rápidas y calientes (Hyper Beam, Celestial Beam) se llenaban en un
     segundo y el rayo las dejaba sin disparar segundo y medio; las lentas se enfriaban entre
     disparo y disparo (el calor esperaba solo 8 ticks); y un rayo más largo repartía el mismo daño
     en más tiempo, así que el del Moon Lord, Long Exposure y la firma de la Laser Rifle castigaban.
   - **Los cambios** (D-051, ajuste del paso 6):
     - las armas siguen disparando mientras sale el rayo (`CanUseItem` ya no espera; la Beam
       Pistol también alimenta el calor durante el rayo);
     - el calor espera 30 ticks (medio segundo) antes de enfriarse (`VentDelayTicks`, antes 8);
     - todas las armas se llenan en 5 s de fuego (`FillSeconds`, `HeatFor`): su calor por disparo
       es su velocidad entre 3. Railgun Mk II 13 y Fusion Rifle 3,7 x 1,3 (corren calientes); la
       Energy Sidearm, 6,7. `EnergyDpsSourceSmokeTest` comprueba la regla arma por arma;
     - un golpe del rayo es siempre la sexta parte del pago (`PerStrike(total)`), así que un rayo
       más largo golpea más veces; la barra lo cuenta (`RayPays`);
     - la Descarga paga el 20 % de lo guardado (`Share`, antes 30 %);
     - los dos rayos del Reactor Cannon, la mitad cada uno (antes 60 %: daba +140 % a un jefe).
   - Textos: la carta de Long Exposure ("and strikes a third more"), el tooltip de la Laser Rifle y
     el del Reactor Cannon, y el anuncio del escalón del Moon Lord ("half again the strikes").
   - Pruebas: `EnergyDischargeRulesSmokeTest` (los nuevos números y que la simulación diga lo mismo
     que el juego), `EnergyGunnerTemperatureSourceSmokeTest` (ya no espera al rayo),
     `EnergyDpsSourceSmokeTest` (la regla del calor), `EnergySignaturesSourceSmokeTest` y
     `EnergyBranchSourceSmokeTest`.
7. La guía (español e inglés), los textos, y marcarla terminada (`ReleaseState`). **Hecho el
   2026-12-05 (compila y pasan las 189 pruebas; sin jugar).** Cómo quedó:
   - `docs/energy-gunner-guide.md` y su traducción `docs/en/energy-gunner-guide.md` (las 14
     secciones de las demás guías), enlazadas en el README y en la lista de guías de
     `ModMetadataSourceSmokeTest`, que comprueba que las dos tengan la misma forma.
   - `ReleaseState.FinishedSubclasses` suma "Energy Gunner": nueve subclases terminadas. El Eterno
     ya no avisa de "todavía se está construyendo" a quien vaya hacia él.
   - STATE OF THE MOD y CHANGELOG 0.10 en `description.txt`, `description_workshop.txt` (7587 de
     7900) y `changelog.txt`. La línea vieja del Hyper Beam (70 → 60) se quitó: el paso 5 lo dejó
     en 34, y eso ya va en la entrada del Energy Gunner.
   - `tools/discord.ps1`: la guía entra en la tabla de #guides. Ensayo hecho (sin `-Yes`): saldría
     como un post nuevo de 19 mensajes con la etiqueta Ranger; las otras nueve guías se editarían
     en su sitio. **No se publicó nada.**
