# El comando de prueba (D-101)

Te deja en un segundo con una subclase lista para un jefe: nivel, puntos, pasivas, armas, armadura, accesorios, alas, vida, pociones, munición y,
si eres Beast Tamer, sus criaturas. **Solo existe en este PC:** los jugadores no lo tienen.

## Cómo se usa

1. En el juego: "Compilar y recargar".
2. Crea un personaje llamado **Kit** y un mundo llamado **Kit** (o que empiecen así: "Kit 2"). Con otros nombres no hace nada.
3. Entra, pulsa Intro para abrir el chat y escribe `/eternia kit swordsman plantera`.

| Escribes | Hace |
|---|---|
| `/eternia` | la lista de subclases y jefes |
| `/eternia kit <subclase> <jefe>` | te viste para ese jefe, con todos los anteriores ya vencidos |
| `/eternia siguiente` | la misma subclase, contra el jefe que sigue |
| `/eternia jefe` | trae a Skeletron, la Queen Slime, Plantera o el Lunatic Cultist (los demás se llaman con lo que llevas en la mochila) |
| `/eternia noche`, `/eternia dia` | cambia la hora |
| `/eternia cocinero` | trae al Beastkeeper a tu lado, sin tener que hacerle una casa (D-103) |
| `/eternia cocinero todo` | y además te da lo que piden todas las lecciones que te faltan (D-104) |

**Subclases:** swordsman, fighter, guardian, infinity, cursed, elementalist, archer, gunslinger, energy, beast, advanced, tech (o en español:
espadachin, peleador, escudero, infinito, maldito, elementalista, arquero, pistolero, energia, domador, legion, drones).

**Jefes:** kingslime, ojo, eater, abeja, skeletron, deerclops, prototipo1, muro, queenslime, gemelos, destroyer, prime, prototipo2, plantera, golem,
duke, cultista, moonlord, final.

**Ojo:** cada kit borra lo que lleve encima ese personaje. Antes del Muro no hay subclase todavía: llevas las pasivas de su rama, como en una
partida normal.

## Una vuelta para verlo todo (unos 5 minutos cada una)

Cubre casi todo lo que está "sin jugar" en `PENDIENTES_Y_RIESGOS.md`.

| Kit | Qué mirar |
|---|---|
| `beast eater`, con el silbato | las criaturas te siguen, pasean cuando paras y suben de nivel |
| `beast eater` y luego `/eternia cocinero` | el Beastkeeper: háblale, abre "Field Guide" y paga una lección (con `cocinero todo` llevas lo que piden) |
| `beast prototipo2` | las bestias grandes; la pelea del 02 (ocho brazos, varios ataques a la vez) |
| `advanced plantera` | las invocaciones en fila detrás de ti; los jinetes, por el suelo; el látigo sin la cortina |
| `tech golem` | los drones y los constructos, y sus huecos |
| `swordsman`, `cursed`, `archer` y `beast` contra `prototipo1` | cada clase despierta una forma distinta del 01: llegada, nombre en grande, arma |
| `swordsman plantera` | la gota junto a ti, la habilidad y las dos espadas |
| `guardian golem` | el medidor del escudo y el aura |
| `fighter plantera`, `cursed plantera`, `elementalist plantera`, `infinity plantera` | la barra propia de cada una y el arranque de su habilidad |
| `archer plantera`, `gunslinger plantera`, `energy plantera` | lo mismo, y los disparos |
| cualquiera con `final` | armadura del final, alas de cuatro clases, menús (Alma, números, árbol, Códice) |

Si algo falla, dime el kit y qué hiciste: con eso lo repito yo aquí.

## Por dentro

`tools/gen_kits.js` escribe `tools/kits.txt` con las mismas rutas de las guías (`tools/guides/routes.txt`); si cambian, se vuelve a ejecutar. El
código está en `Content/Testing/` y no se carga si falta ese archivo. Todo se comprueba en el motor con
`tools\engine-bench.ps1 "WoodenSword|All|0|40|kit"`.
