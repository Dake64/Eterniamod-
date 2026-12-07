---
name: eternia-balance
description: Cómo se balancea Eternia contra vanilla 1.4.4.9. Úsala al crear o ajustar un arma, una armadura, un accesorio, un jefe, los niveles y stats, el árbol de pasivas o la mecánica de una subclase, o cuando el dueño pregunte si algo está roto, flojo o demasiado fuerte. Dice de dónde salen los números de vanilla, el tope de 1,7x de DPS, las pruebas de DPS y las simulaciones de tools/sim_*.ps1.
---

# Balance de Eternia

La regla de fondo: **el arma sola no carga el crecimiento RPG.** Niveles, árbol, subclase y
equipo van encima, así que cada pieza se mide contra la vanilla de su misma etapa.

## 1. Reglas que mandan (`docs/DECISIONES.md`)

- **D-025:** un arma no pasa de **1,7 veces el DPS** de la vanilla de su etapa. Las pruebas usan
  bandas más estrechas por tipo (los arcos del Archer: entre 0,85x y 1x del arco vanilla).
- **D-018:** gastar el recurso de una subclase da más que sostenerlo.
- **D-019:** un estado de subclase no repite lo que da su árbol; una rama no crece, lo nuevo
  sustituye nodos flojos.
- **D-017:** una rama de pasivas paga desde el primer punto.
- **D-022:** la vida extra de los jefes por rareza se queda. **No proponer quitarla.**
- **D-026:** topes de nivel (cada jefe del Códice sube el tope, del 10 al 100); el Despertar a
  nivel 20.
- **D-032:** un accesorio combinado da lo mismo que sus partes, en un solo hueco, y no se apila
  con ellas.
- **D-040:** un número que lee el jugador vive en un solo sitio (`Content/Progression/StatCatalog.cs`)
  y dice de dónde sale.

## 2. De dónde salen los números de vanilla

- **Del `tModLoader.dll` instalado (Terraria 1.4.4.9), nunca de la wiki:** terraria.wiki.gg ya
  muestra la 1.4.5 y sus cifras pueden no coincidir.
- ID de un ítem: `dotnet run --project tools\xnbdump -- --itemid FlintlockPistol`.
- Daño, tiempo de uso, etc.: `dotnet run --project tools\xnbdump -- --itemstats ImpStaff RavenStaff`
  (lo que escribe el `SetDefaults` de vanilla; `--projstats` para proyectiles e invocaciones).
  Lo que vive en la IA (cada cuánto dispara una invocación): `--il Terraria.Projectile AI_062`
  muestra el código del método. Cómo leer vanilla: skill `eternia-vanilla-research`.
- Cada cifra de vanilla que se use se escribe en el comentario de la prueba con su fuente
  (como hace `tests/BowDpsSourceSmokeTest.ps1`).

## 3. Cómo se mide

| Qué | Dónde |
|---|---|
| DPS de arcos, armas de fuego, de energía, magia, espadas e invocaciones | `tests/BowDpsSourceSmokeTest.ps1`, `GunDps…`, `EnergyDps…`, `MagicDps…`, `SwordDps…`, `SummonDps…` (por hueco: los bastones de la legión) |
| Mecánicas con ventanas, cargas o probabilidades | simulaciones `tools/sim_*.ps1` (advanced_ascension, archer_hunt, cursed_burst, elemental_infusion, energy_discharge, fighter_gates, gunslinger_weakpoints) |
| Lo que ve el jugador | `StatCatalog` y los tooltips (deben decir lo mismo, D-040, D-012) |

- La fórmula de DPS sobre **un** enemigo: (daño del arma + munición) x golpes que da un disparo a
  ese enemigo x disparos por segundo. Lo que suma una firma del arma sobre ese mismo enemigo
  cuenta; lo que da a un grupo (explosiones, perforación, estados) no.
- Un arsenal sin prueba de DPS se mide antes de tocarlo: se escribe su prueba primero (así nacieron `EnergyDps` y `SummonDps`).

## 4. Flujo de trabajo

1. **Leer lo que existe:** la clase del ítem, su prueba de DPS, la guía `docs/<subclase>-guide.md`
   y las decisiones de arriba.
2. **Medir antes de cambiar:** sacar la tabla (Eternia vs vanilla de su etapa, en x veces) y
   nombrar el fallo ("2,4x el Arco Demoníaco"), igual que con los sprites (D-030).
3. **Proponer al dueño** el cambio con la tabla. Las preguntas abiertas son SUYAS, no se deciden
   solas: puntos por nivel frente a las simulaciones, pasada de las armas de puño, el +25 de las
   keystones, rendimientos decrecientes (`PENDIENTES_Y_RIESGOS.md`).
4. **Cambiar la constante** en el código, ajustar la prueba (cifra y comentario con el porqué),
   compilar y pasar las 184+ pruebas.
5. **Decir qué probar en el juego**: el arma en su etapa, contra un enemigo de esa etapa, con y
   sin la subclase activa.
6. Cambio que nota el jugador → CHANGELOG (skill `eternia-docs`).

## 5. Trampas

- La fórmula de defensa es la de vanilla y no se cambia: se ajusta el número del arma o del
  enemigo. Si una cuenta depende de cuánto resta la defensa, leerlo en el código de 1.4.4.9
  (skill `eternia-vanilla-research`), no de memoria.
- La munición suma su daño en cada disparo: un arco rápido con flecha fuerte se dispara solo.
- Multigolpe (cinco flechas, perforación) contra UN enemigo: contar solo los que de verdad le dan.
- No mezclar etapas: el par vanilla es el de la misma etapa del juego (antes/después del Muro,
  Plantera, Señor de la Luna).
- Para ideas generales de progresión RPG (curvas de EXP, objetivos de golpes para matar) se puede
  pensar en los objetivos primero y derivar las tablas después, pero aquí manda la regla de
  vanilla.
