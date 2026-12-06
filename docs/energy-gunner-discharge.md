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
**Capacitor Bank** (+daño de la Descarga). Se funden por pasos hasta el **Covenant of the
Reactor**, que se une al **Eternal Sight** y rechaza los otros dos covenants de Ranger.
**Refractory Plating** ya no anula el daño del sobrecalentamiento: lo **reduce a la mitad**
(si no costara nada, siempre llenarías al 100 %).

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
| Tras Moon Lord | Celestial Beam | Lluvia de estrellas: cada 8 disparos cae una estrella sobre el blanco |
| Tras Moon Lord | Antimatter Cannon | Aniquilación: su explosión crece con el calor |
| Tras Moon Lord | Eternia Reactor Cannon | Reactor gemelo: su Descarga lanza dos rayos |
| Tras Moon Lord | Singularity Rifle | Singularidad: cada 5 disparos abre un pozo que atrae 1 s |
| Tras Moon Lord | Stellar Railgun | Estela estelar: cada disparo deja una estela que golpea otra vez (x0,5) |

## 8. Los números

Por simulación, como las otras subclases: `tools/sim_energy_discharge.ps1` compara "nunca
descargar" con "descargar bien". Meta, la del Gunslinger: cerca de +10-20 % en el Muro y hasta
+90 % tras el Moon Lord, sin tocar los topes de los jefes.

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
4. La familia de accesorios.
5. Las 21 firmas, la Energy Sidearm y la ventana de daño.
6. La simulación y los números finales.
7. La guía (español e inglés), los textos, y marcarla terminada (`ReleaseState`).
