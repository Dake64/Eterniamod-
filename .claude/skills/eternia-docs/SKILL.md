---
name: eternia-docs
description: Qué documento de Eternia se actualiza en cada caso y con qué forma (estado de la sesión, decisiones, pendientes, referencia técnica, tabla de contenido, change-log, CHANGELOG para jugadores, guías de subclase en español e inglés). Úsala al terminar una sesión o una tarea, al tomar una decisión, al encontrar un bug o una duda, al cambiar algo que nota el jugador, o al escribir o corregir una guía.
---

# Documentos de Eternia

Todo en **español sencillo**, salvo lo que ven los jugadores en inglés (textos del juego,
`docs/en/`, descripciones del Workshop). El punto de entrada es `CLAUDE.md` (menos de 120 líneas:
el detalle va aquí, en `docs/`).

## 1. Qué va dónde

| Pasó esto | Se escribe en | Forma |
|---|---|---|
| Termina la sesión | `docs/ESTADO_ACTUAL.md` | se reescribe: qué cambió, qué quedó a medias, siguiente paso concreto |
| Se decidió algo importante | `docs/DECISIONES.md` | `- **D-0NN** · fecha · la decisión. *Por qué:* ...` en su sección; si reemplaza otra, la vieja pasa a "Reemplazadas" |
| Un bug, una duda, algo sin probar | `docs/PENDIENTES_Y_RIESGOS.md` | con prioridad P1/P2/P3; al resolverse, **RESUELTO (fecha)** + cómo, sin borrar |
| Se comprobó un dato de tModLoader | `docs/REFERENCIA_TMODLOADER.md` | solo lo comprobado en este PC; lo dudoso va a pendientes |
| Se añadió o quitó un objeto | `docs/CONTENIDO.md` | **no se edita a mano:** `powershell -NoProfile -ExecutionPolicy Bypass -File tools\gen_content_table.ps1` (conserva la columna Estado, que marca el dueño) |
| Un cambio grande | `docs/change-log.md` | entrada con fecha (es muy largo: añadir, no releer entero) |
| Algo que nota el jugador | CHANGELOG de `description.txt` **y** `description_workshop.txt` (máx. 7900 caracteres) **y** `changelog.txt` | bajo la versión en curso (hoy la 0.9) |
| Cambió una subclase | `docs/<subclase>-guide.md` **y** `docs/en/<subclase>-guide.md`, y su tarjeta de #guides | las dos a la vez; la tarjeta: sus datos en `tools/gen_guide_cards.ps1` y su texto corto en `docs/discord-guides/` (D-066) |

## 2. Reglas

- **Las decisiones son cortas:** una línea de qué y una de por qué. El historial largo vive en
  `docs/decision-log.md`; buscar en él, no leerlo entero.
- **No se borra nada** de pendientes ni de decisiones: se marca resuelto o reemplazado.
- **Fechas absolutas** (2026-12-04), nunca "ayer" o "la semana pasada".
- **Documentos obsoletos** (`ai-handoff.md`, `current-state.md`, `claude-code-workflow.md`):
  llevan "OBSOLETO" arriba; no actualizarlos. `gameplay-systems.md`, `technical-architecture.md`
  y `testing-verification.md` tienen datos viejos (P3): no fiarse de sus cifras.
- Un documento no copia a otro: apunta a él ("ver `DECISIONES.md`, D-025").

## 3. Para jugadores

- **Nada de enlaces a GitHub** (D-046); el enlace es el Discord (discord.gg/FSdekkxq6Y).
- Una versión se cierra con el `.tmod` **subido**, no con el commit (D-044): el CHANGELOG describe
  lo que los jugadores de verdad tienen.
- La descripción del Workshop a veces hay que pegarla a mano en la página.
- Las guías en inglés se publican en #guides del Discord con `tools/discord.ps1`: **todo es
  simulación hasta el sí del dueño** (D-045), y el token nunca se pide ni se muestra.
- Cada post de #guides son **dos mensajes** (D-066): el texto corto `docs/discord-guides/<carta>.md`
  con la imagen CÓMO SE JUEGA, y la imagen TU EQUIPO con la guía completa como archivo. Las imágenes
  se regeneran con `tools\gen_guide_cards.ps1 -Name <carta>` (o `all`), nunca se retocan.

## 4. Al cerrar la sesión (CLAUDE.md, regla 11)

1. Reescribir `ESTADO_ACTUAL.md` (fecha, versiones, qué funciona, qué falta, siguiente paso).
2. Lo grande, a `change-log.md`; lo que nota el jugador, a los tres CHANGELOG.
3. Regenerar `CONTENIDO.md` si cambió el contenido.
4. Preguntar al dueño si quiere un commit (regla 5). Nunca `git push` sin permiso.
