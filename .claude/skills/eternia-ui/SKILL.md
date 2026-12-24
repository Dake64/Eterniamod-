---
name: eternia-ui
description: Cómo se hace la interfaz de Eternia (paneles, barras de recurso, HUD de subclase, botones, tooltips, banners, el árbol de pasivas). Úsala al crear o cambiar cualquier archivo de Content/UI, al mostrar un número o un texto en pantalla, o cuando el dueño diga que algo se tapa, se sale de la pantalla o no se lee. Dice qué ayudantes de EterniaUI usar, las reglas de paneles y cómo probarla.
---

# Interfaz de Eternia

## 1. Reglas que mandan

- **Toda la interfaz pasa por `EterniaUI`** (`Content/UI/EterniaUI.cs`, D-035): un solo estilo y
  paneles que no se tapan. Antes de dibujar a mano, buscar el ayudante. Detalle:
  `docs/ui-rework.md`.
- **Un número que lee el jugador sale de `StatCatalog`** (D-040), el mismo que usan los
  tooltips: panel y tooltip nunca se contradicen.
- **Cada nodo del árbol dice su efecto real** (D-012); lo que un arma promete, lo hace (D-043).
- Textos en inglés, cortos (skill `eternia-localization`). Hoy muchos textos de la interfaz están
  escritos en el código: es un pendiente (P2), no un modelo a copiar.

## 2. Los ayudantes (los más usados)

| Para | Ayudante |
|---|---|
| Colocar un panel | `GetCenteredPanel`, `GetBottomLeftPanel`, `GetTopCenterPanel`, `GetTopRowPanel` / `TryGetTopRowPanel`, `TryPlaceClearOfInventory` |
| Que no se salga de la pantalla | `ClampToScreen`, `ClampWorldAnchored` (lo pegado a algo del mundo) |
| Paneles grandes, uno a la vez | `CloseMajorPanelsExcept`, `CloseAllMajorPanels`, `AnyMajorPanelOpen` |
| Cuándo dibujar | `ShouldDrawPlayerUI`, `ShouldDrawHudStrip`, `ShouldDrawWorldOverlay` |
| Que un error no tumbe la capa | `GuardedDraw("<nombre>", ...)` dentro de la capa de interfaz |
| Dibujar | `DrawPanel`, `DrawHeader`, `DrawButton`, `DrawCloseButton`, `DrawPill`, `DrawProgressBar`, `DrawTab`, `DrawFloatingResourceBar`, `DrawConnector`, `DrawDivider` |
| Un lienzo que se arrastra (el árbol de pasivas) | `DrawClipped` y `EterniaIcons.DrawClipped`: recortan en el marco, nada se sale |
| Cielo, piedras con luz y caminos (árbol, Códice, Soul, Stats) | `PassiveTreeArt`: `DrawSky`, `DrawSetting`, `DrawLink`, `DrawChosen`, `DrawGem` |
| "Cuánto tienes de algo", como un camino con luz | `PassiveTreeArt.DrawVein` |
| El personaje del jugador en una página | `PlayerPortrait.Draw` (no llamar a `DrawPlayer` a mano: hay que cerrar y reabrir el lote) |
| Un jefe vivo en su paisaje; cómo se invoca | `BossScene.Draw`; `BossGuide` (un jefe nuevo necesita los dos, D-074) |
| Texto | `DrawText`, `DrawCenteredText`, `DrawWrappedText`, `DrawTrimmedText`, `FitText`, `WrapText` |
| Tooltips | `QueueTooltip` + `DrawQueuedTooltip` (o `DrawTooltip`) |

Ver la firma exacta en `EterniaUI.cs` antes de llamarlos.

**El estilo es un relicario de almas** (D-062): piedra nocturna, moldura dorada y el cristal de alma del icono. Lo ponen estos ayudantes; un panel nuevo que los use ya sale con él. No pintar marcos a mano. Detalle: `docs/ui-rework.md`.

## 3. Cómo se organiza

- Una interfaz por archivo en `Content/UI/` (`<Algo>UI.cs`); su capa se registra en un
  `ModSystem` con `ModifyInterfaceLayers` (31 archivos lo hacen; copiar uno parecido, por
  ejemplo `SoulUISystem.cs`).
- Paneles grandes (`SoulUI`, `StatsUI`, `PassiveUI`): solo uno abierto; al abrir uno, llamar a
  `EterniaUI.CloseMajorPanelsExcept`. `SoulUI` se cierra con `SoulUISystem.CloseSoulPanel()`.
- HUD de subclase (barras de recurso): como los que ya hay (`GunslingerUI`, `ArcherFocusUI`,
  `EnergyHeatUI`…), dibujados solo en el cliente local.
- Arte de la interfaz (iconos, marcos del HUD de energía): skill `eternia-sprites`.

## 4. Pendientes conocidos

- **P3:** los paneles de abajo a la izquierda usan cada uno su propio margen fijo; falta un
  ayudante común en `EterniaUI`. Si se toca uno, avisar y no inventar otro margen más.
- **P2:** textos de la interfaz escritos en el código en vez de en `en-US.hjson`.

## 5. Cómo probarla

Dar al dueño estos pasos (la interfaz no la ven las pruebas automáticas):

1. Abrir la interfaz nueva con la pantalla del juego en su tamaño normal.
2. Cambiar la **escala de interfaz** del juego (Ajustes) a otra y la resolución o la ventana a
   otra más pequeña: nada debe salirse ni taparse.
3. Abrir a la vez otro panel grande y el inventario: no se tapan.
4. Pasar el ratón por cada número: el tooltip dice lo mismo que el panel.

La skill pública `game-ui-ux` no está instalada: sus ejemplos son de Godot y Unity y la
interfaz de Terraria funciona distinto.
