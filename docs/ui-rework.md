# UI rework

## Objetivo

La UI anterior tenia paneles simples, coordenadas fijas, malos layouts y riesgo
de overflow. El rework actual busca:

- paneles consistentes;
- texto recortado o envuelto;
- estados vacios;
- botones con feedback;
- close buttons;
- tooltips;
- layouts responsive segun viewport;
- paneles grandes mutuamente exclusivos.

## Helper central

Archivo:

- `Content/UI/EterniaUI.cs`

Funciones principales:

- `GetCenteredPanel`
- `GetBottomLeftPanel`
- `ClampToScreen`
- `ShouldDrawPlayerUI`
- `CloseMajorPanelsExcept`
- `DrawPanel`
- `DrawHeader`
- `DrawButton`
- `DrawCloseButton`
- `DrawPill`
- `DrawProgressBar`
- `DrawTooltip`
- `DrawTrimmedText`
- `WrapText`
- `DrawConnector`
- `DrawTab` (las pestañas del menú P)

Al crear UI nueva, usar estos helpers antes de dibujar a mano.

## El estilo: relicario de almas (D-062, 2026-12-12)

La interfaz tiene que verse de Eternia y no un panel violeta cualquiera. El dueño eligió el
boceto B de tres. Todo vive en los ayudantes de `EterniaUI`:

- **Marco** (`DrawPanel`): piedra nocturna con bisel y vetas (`StoneGrain`), una moldura dorada
  (`Gold`, `GoldLight`, `GoldDark`) y, dentro, el fondo con líneas de escaneo.
  - En una ventana grande, la piedra mide 3 píxeles de arte. En los paneles compactos (tooltip,
    medidor del jefe, primeros pasos, tiras del HUD) mide 1, porque su texto va a 6-10 píxeles
    del borde.
- **Joya** (`Crest`): el cristal de alma del icono (`SoulCrystal`: rojo, azul, verde, ámbar y el
  centro blanco) engastado en oro. Va arriba en el centro.
  - Solo la llevan las ventanas grandes, que no pasan `headerHeight` y miden 240 o más de ancho.
  - Sobresale 7 píxeles como mucho, porque las pestañas del menú quedan 8 píxeles por encima de
    la página más alta.
- **Esquinas** (`CornerStuds` → `CornerDiamond`): un rombo de oro. En las ventanas grandes
  lleva un cristal chico.
- **Bajo el título** (`Filigree`): una regla dorada con una piedra del color del panel.
- **Textos**:
  - título en crema (`TitleText`);
  - botones de piedra teñidos por su color, con borde dorado bajo el ratón;
  - etiquetas y barras con borde dorado.
- **Pestañas** (`DrawTab`): placas de piedra; la abierta, en oro y con un rombo donde toca la
  página. Las usan el menú P y los filtros del Códice.
- **El Códice** (`BossLogUI`) tenía un marco propio (degradado, escuadras, brillo); ahora usa
  `DrawPanel` como las demás páginas del menú. Su barra de progreso baja a +68 y sus filtros a
  +94, para no pisar la regla dorada.

Los colores que significan algo (rareza, almas, ramas, subclase) no cambian. La prueba
`UIPixelArtChromeSourceSmokeTest` falla si `DrawPanel` deja de dibujar alguna de estas piezas.

## Paneles grandes

Paneles grandes actuales:

- `SoulUI`
- `StatsUI`
- `PassiveUI`

Regla:

- Solo uno debe estar abierto a la vez.
- Al abrir uno, llamar `EterniaUI.CloseMajorPanelsExcept`.
- `SoulUI` debe cerrarse via `SoulUISystem.CloseSoulPanel()` para limpiar el
  `UserInterface` state.

## Passive UI

Archivo:

- `Content/UI/PassiveUI.cs`

Estado:

- Rehecha con panel centrado, sidebar, tree area, nodos, estado sin Soul,
  estado sin pasivas, tooltips y botones.
- Usa `PassiveRegistry.GetPassivesForSoul`.
- Usa `ProgressionService.TryUnlockPassive`.
- Requiere Class Soul activa para gastar pasivas.

Riesgo pendiente:

- Algunos textos de estado vacio pueden necesitar wrapping mas estricto en
  viewports extremadamente estrechos.

## Stats UI

Archivo:

- `Content/UI/StatsUI.cs`

Estado:

- Panel centrado.
- Summary pills para level/stat/passive points.
- Rows de stats con boton `+`.
- Usa `ProgressionService.TrySpendStatPoint`.
- Tiene close button y exclusividad con otros paneles.

## Soul UI

Archivos:

- `Content/UI/SoulUI.cs`
- `Content/UI/SoulUISystem.cs`

Estado:

- Panel draggable.
- Close button.
- Usa `ShouldDrawPlayerUI`.
- Mantiene `mouseInterface` mientras se hoverea o arrastra.
- Se cierra limpiando `UserInterface` state.

## Overlays y barras

Archivos relevantes:

- `BaseClassResourceUI.cs`
- `ArcherFocusUI.cs`
- `BerserkerUI.cs`
- `CursedMageUI.cs`
- `ElementalistUI.cs`
- `EnergyHeatUI.cs`
- `FighterComboUI.cs`
- `GunnerUI.cs`
- `NecromancerUI.cs`
- `StunnerChargeUI.cs`
- `VirtuosoUI.cs`

Estado:

- Usan `EterniaUI.ShouldDrawPlayerUI`.
- La mayoria usa helpers `IsActive...` para evitar mostrar estado obsoleto de
  subclase si la Soul activa no corresponde.

Riesgo pendiente:

- Varios overlays anclados al jugador usan offsets fijos y no tienen helper
  comun de clamp/flip. En resoluciones chicas, UI scale alto o cerca de bordes
  de pantalla pueden quedar cortados.

Correccion recomendada:

- Crear en `EterniaUI` un helper de overlay anclado al jugador:
  - input: posicion world/screen, tamano, offset preferido;
  - output: rectangulo clampado a pantalla;
  - opcion de flip arriba/abajo si no cabe.
- Migrar primero:
  - `BaseClassResourceUI`
  - `ArcherFocusUI`
  - `GunnerUI`
  - `EnergyHeatUI`
  - `FighterComboUI`
  - `StunnerChargeUI`
  - `VirtuosoUI`

## Stack bottom-left

Paneles como XP, class progression y algunos recursos usan margenes bottom-left
manuales. Hoy pasan smoke tests, pero no hay stack manager real.

Correccion recomendada:

- Crear helper para reservar slots bottom-left con altura + gap.
- Evitar que cada panel tenga numeros magicos independientes.

