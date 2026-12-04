# Eternia: el proyecto

## La idea en una frase

Un mod RPG para Terraria donde tu personaje tiene un **Alma de clase** (Guerrero, Mago, Ranger
o Invocador). El Alma decide qué armas puedes usar, y tus decisiones de juego deciden en qué
**subclase** te conviertes al vencer al Muro de Carne.

## Cómo se juega (el bucle)

1. El Eterno (un NPC del pueblo) te da un Alma Vacía. La conviertes en el Alma de tu clase y
   te la equipas como accesorio.
2. Subes de nivel peleando. Gastas puntos de stats y de pasivas (un árbol por clase).
3. Al vencer al Muro de Carne, la rama del árbol en la que más invertiste decide tu subclase
   (el Despertar). Cada subclase tiene su mecánica propia, su habilidad en la tecla Q, su
   arsenal, su escalera de armaduras y su familia de accesorios.
4. La mecánica se hace más fuerte en Plantera y en el Señor de la Luna.

Extras: los Prototipos 01 y 02 (jefes propios), el Códice de Jefes, enemigos con rareza y
nivel, pociones de clase, tónicos de mecánica, la Ascensión del Alma y los topes de nivel
(cada jefe sube el tope, del 10 al 100).

Las reglas del Alma son duras a propósito: usar un arma de otra clase con un Alma de clase
puesta te mata, y no llevar ninguna Alma te debilita.

## Las 18 subclases

Con el nombre que usa el juego (en inglés):

| Clase | Subclases |
|---|---|
| Guerrero (Warrior) | Swordsman (Espadachín), Fighter (Peleador), Guardian, Berserker, Stunner, Yoyo Master |
| Mago (Mage) | Elementalist, Cursed Mage, Infinity Mage, Necromancer, Arcane Bard |
| Ranger | Energy Gunner, Archer (Arquero), Gunslinger, Virtuoso |
| Invocador (Summoner) | Beast Tamer, Advanced Summoner, Tech Summoner |

Cuáles están terminadas y cuáles a medias: ver `ESTADO_ACTUAL.md`.

## Qué SÍ entra

- Contenido propio con la misma calidad que vanilla: armas, armaduras, accesorios, jefes, NPC.
- Cada subclase con una mecánica única (no solo "+10 % de daño") y un verbo de habilidad
  distinto al de las demás.
- Balance medido contra vanilla 1.4.4.9 (simulaciones en `tools/sim_*.ps1`).
- Funcionar en un jugador **y** en multijugador (servidor con amigos).
- Guías para jugadores en español e inglés, publicadas en el Discord.

## Qué NO entra

- Diseñar o balancear para otros mods (Calamity, etc.). Solo se pide que el juego no se
  rompa si están instalados.
- Dependencias obligatorias de otros mods (partículas y colores de daño son propios).
- El Cartomante (descartado para siempre).
- Enlaces a GitHub para los jugadores: la puerta del mod es el Discord.
- Por ahora, traducir el juego al español (primero terminar el contenido).

## Para quién es

Jugadores de Terraria con tModLoader que quieren una partida más RPG: elegir un rol, verlo
crecer y sentir que su personaje es distinto al de los demás. La comunidad está en el Discord
(discord.gg/FSdekkxq6Y), donde reportan bugs y piden cosas.

## Estilo

- **Arte:** pixel art al estilo de Terraria, a escala 2x2, generado desde `tools/`. Cada
  escalera de armaduras se distingue por su paleta, no solo por su silueta.
- **Juego:** los números que lee el jugador viven en un solo sitio y dicen de dónde salen. Un
  power-up se nota en tres sitios: los números, el cuerpo del personaje y el golpe.
- **Textos del juego:** en inglés, cortos y concretos.

## Decisiones del dueño (preguntas de preparación, respondidas "sí a todo", 2026-12-04)

1. Los documentos de relevo de julio no se borran: llevan arriba "OBSOLETO, ver CLAUDE.md".
2. `DECISIONES.md` es una lista corta de las decisiones vigentes; `decision-log.md` queda
   como historial largo.
3. La tabla `CONTENIDO.md` se genera desde el código; la columna Estado la marca el dueño.
4. Eternia debe funcionar en un jugador y en multijugador.
5. No se diseña para otros mods, pero no debe romperse con ellos.
6. El español dentro del juego queda para después; primero el contenido.
7. Prioridad: primero terminar las 10 subclases a medias (cada una con mecánica única),
   luego el balance contra vanilla, luego el arte.
8. Documentos en español sencillo; código y textos del juego en inglés.
