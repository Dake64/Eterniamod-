---
name: eternia-design
description: Cómo se diseña contenido nuevo en Eternia (una subclase, su mecánica y su habilidad Q, un arma, un set de armadura, un accesorio, un jefe o un NPC) y el tono de sus textos e historia. Úsala cuando el dueño quiera una subclase nueva o terminar una de las 10 a medias, proponga una idea de juego, o pida nombres, descripciones o lore. Dice qué hace "terminada" a una subclase, las decisiones de diseño que mandan y que las ideas se pasan antes por /grill-me.
---

# Diseño de contenido de Eternia

Lo que es el mod, qué entra y qué no: `docs/PROYECTO.md`. Lo que está hecho y a medias:
`docs/ESTADO_ACTUAL.md`. Esta skill dice **cómo** se diseña lo nuevo.

## 1. Antes de diseñar

- **La idea es del dueño.** Una subclase o mecánica nueva se pasa primero por `/grill-me` (está
  instalada) hasta que el dueño la tenga clara. No se programa una idea a medio definir.
- **Prioridad del dueño:** primero terminar las subclases a medias (eran 10; quedan 8 desde el Advanced
  Summoner, 2026-12-06), luego el balance, luego el arte (`PROYECTO.md`, decisión 7). La siguiente se
  elige con el dueño (lista en `ESTADO_ACTUAL.md`).
- Leer la guía de una subclase terminada parecida (`docs/<subclase>-guide.md`) para copiar la
  forma, no el contenido.

## 2. Qué hace "terminada" a una subclase

Las 10 terminadas tienen todo esto (y solo entonces entran en
`ReleaseState.FinishedSubclasses`, D-039, la única lista):

1. **Mecánica propia**, no "+10 % de daño" (D-010), con su barra de recurso si la usa (las barras
   son de la subclase, no de la clase base, D-011).
2. **Habilidad en la Class Skill (Q)** con un **verbo distinto** en forma, no solo en cifras
   (D-016). Gastar el recurso da más que sostenerlo (D-018).
3. **Rama completa del árbol de pasivas**, que paga desde el primer punto (D-017), sin repetir lo
   que da el estado de la subclase (D-019). Cada nodo dice su efecto real (D-012).
4. **Escalera de armaduras** de hardmode, cada set con su paleta (D-027, D-031).
5. **Familia de accesorios**; los combinados dan lo mismo que sus partes (D-032).
6. **Arsenal balanceado contra vanilla** (skill `eternia-balance`).
7. **Guía** en `docs/<subclase>-guide.md` y su traducción en `docs/en/` (skill `eternia-docs`).

## 3. Reglas de diseño que mandan

- Las reglas del Alma son duras a propósito (D-001, D-004): no suavizarlas sin que lo pida el dueño.
- Las subclases de una misma clase **no se solapan** (D-021 para los Ranger; D-014 para el
  Invocador: cada una consigue sus invocaciones de otra forma).
- Un efecto sobre un NPC es un buff de NPC; lo que el arma promete, lo hace (D-043).
- Un power-up se nota en **tres sitios**: los números, el cuerpo del personaje y el golpe
  (`PROYECTO.md`, Estilo). Efectos: skill `eternia-vfx`; sonido: `eternia-sound`.
- Tiene que funcionar en un jugador **y** en multijugador (skill `eternia-csharp`, sección red).
- **No entra:** diseñar para otros mods, dependencias obligatorias, el Cartomante (D-003),
  enlaces a GitHub para jugadores (D-046).

## 4. Enemigos y jefes

- El nivel de un enemigo normal sale del progreso del mundo (D-024); la vida extra de jefes por
  rareza se queda (D-022).
- Para la IA (estados, persecución, ataques), la skill pública `game-ai` sirve para pensar la
  estructura (estados claros, que no "vea" a través de paredes, que no tiemble entre dos estados).
  Pero el código sigue a Terraria: la IA de un NPC vive en `AI()` y su estado en `NPC.ai[]`, que
  el servidor escribe (D-037). Ejemplo propio: `Content/NPCs/Bosses/PrototypeBoss.cs`.

## 5. Nombres, textos e historia (lore)

- Textos del juego **en inglés, cortos y concretos**. Documentos en español.
- La forma de un ítem sale de su clase y su nombre; la paleta, de su material (D-029). El nombre
  manda en el sprite: elegirlo pensando en cómo se va a dibujar.
- **No hay un documento de historia.** Lo que existe: el Eterno (NPC del pueblo que entrega el Alma,
  D-006; un ser **sin forma** y misterioso, con su paleta de siempre, D-050), las Almas, el
  Despertar, el Códice de Jefes y los Prototipos. Sus diálogos están en
  `Content/NPCs/EternalNPC.cs` (`GetChat`).
- **No inventar historia por cuenta propia.** Si una tarea la necesita, proponer 2 o 3 opciones
  cortas y que el dueño elija; lo elegido se apunta en `DECISIONES.md`.

## 6. Al terminar un diseño

- La decisión nueva va a `docs/DECISIONES.md` (formato D-0NN, con su porqué).
- Lo que quede pendiente va a `docs/PENDIENTES_Y_RIESGOS.md`.
- Programar en pasos pequeños, compilando cada uno (CLAUDE.md, reglas 2 a 4).
