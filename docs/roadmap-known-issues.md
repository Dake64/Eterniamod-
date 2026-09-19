# Roadmap y puntos debiles

## P0 (RESUELTO 2026-07-06) - Summoner conserva 4 rutas (Opcion B)

RESUELTO: se eligio la Opcion B (ver `decision-log.md`). Summoner mantiene Beast
Tamer, Advanced Summoner, Tech Summoner y Necromancer. No era un bloqueo: las 4
rutas ya funcionaban y estaban gateadas. No se poda nada; no hace falta migracion
de save por promociones eliminadas. El texto de abajo queda como contexto
historico.

Problema (historico):

El usuario pidio descartar Cartomancer y crear una promocion nueva para
Summoner. `Necromancer` ya existe, pero el codigo actual conserva:

- `Beast Tamer`
- `Advanced Summoner`
- `Tech Summoner`
- `Necromancer`

como promociones validas de Summoner.

Riesgo:

- El diseno y el codigo pueden contradecirse.
- Saves pueden bloquearse en promociones Summoner obsoletas.
- Rewards y efectos pueden mantener contenido que ya no pertenece al mod.

Plan si se decide "Summoner solo Necromancer":

1. Cambiar `ClassPromotionRules.IsPromotionForSoul` para Summoner.
2. Cambiar `ResolveSummonerPromotion` para resolver solo Necromancer o Summoner
   base segun regla nueva.
3. Migrar `SubclassPlayer.LoadData`:
   - Si `LockedSummonerPromotion` no es `Necromancer`, convertir a `None` o
     `Necromancer` segun decision de diseno.
4. Migrar `PromotionRewardPlayer.LoadData`:
   - Quitar `Beast Tamer`, `Advanced Summoner`, `Tech Summoner` de
     `AwardedPromotions`.
5. Quitar o desactivar:
   - `BeastWhip`
   - `FusionWhip`
   - `TechWhip`
   - sus proyectiles
   - efectos/pasivas asociadas si ya no aplican.
6. Actualizar tests.
7. Correr build + suite completa.

Plan si se conservan varias promociones Summoner temporalmente:

1. Documentar explicitamente que Necromancer no es unica promocion.
2. Mantener gating runtime para cada promocion.
3. Ajustar UI para comunicar las rutas Summoner reales.
4. No borrar rewards/items.

## P1 (RESUELTO 2026-09-12) - Migracion de saves

Resuelto: SubclassPlayer y PromotionRewardPlayer escriben `SaveVersion` (1; ausente = 0),
los nombres de promocion viven en `ClassPromotionRules.*Promotions` (una sola fuente),
`LegacyPromotions` mapea nombres plegados (llevo "Infinity Mage" -> "Necromancer" hasta el
19-09, cuando el Mago del Infinito volvio como promocion viva; hoy esta vacio), `SanitizeLockedPromotion` limpia
cada bloqueo al cargar (legado -> sucesor, desconocido -> None, con log) y las recompensas
otorgadas se filtran contra el roster y se deduplican (sin mapear legado: la recompensa del
sucesor nunca se entrego). Test: tests/SaveMigrationSourceSmokeTest.ps1.

Problema (historico):

`SubclassPlayer` y `PromotionRewardPlayer` guardan strings crudos. Si se renombran
o eliminan promociones, el save puede quedar con estados imposibles.

Correccion recomendada:

- Agregar version de save.
- Sanitizar locked promotions al cargar.
- Sanitizar awarded promotions al cargar.
- Agregar smoke test de migracion source-level.

## P1 - Multijugador: netcode del sangrado hecho (2026-09-13), falta la prueba con dos clientes

Estado tras el 2026-09-13:

- HECHO: el sangrado es autoritativo en el servidor (paquete ApplyBleed: timer, dueno y dano por
  tick viajan; el servidor aplica, levanta la inmunidad y lo repite a los demas clientes). Antes
  el servidor nunca veia la herida y el sangrado no hacia dano en linea.
- HECHO: el Codice de jefes se reparte a todos los que pelearon (playerInteraction) y las
  muertes de Grimorio se acreditan al que mato; antes el servidor se saltaba ambos.
- HECHO: `tools\mp-server-smoke.ps1` levanta un servidor dedicado aislado con solo Eternia y
  comprueba que el mod carga en servidor (pasa con el .tmod construido en el juego).
- PENDIENTE (a mano): dos clientes contra un servidor. Checklist: un Guerrero abre herida y el
  OTRO cliente ve el icono y el dano por tiempo; el Rastro solo sube al dueno de la herida; la
  Q en Hemorragia abre a todos y corta a los que sangraban; un gusano (Destructor) sangra; el
  Codice se registra en los dos; la EXP se reparte por dano; el medidor de dano del jefe
  muestra a los dos jugadores en las dos pantallas.
- HECHO (2026-09-13): la EXP se reparte por CUOTA DE DANO entre los que pegaron (el servidor
  cuenta cada golpe en HitEffect y el sangrado se lo apunta a su dueno); sin cuenta, al que mato.
- CONOCIDO: lo visual que otros ven de ti (aura del Guardian, funda a la espalda) lee estado local
  no sincronizado; puede no verse en los demas. No afecta al juego.

## P1 - Prueba in-game de reload y assets

Los smoke tests no sustituyen reload real de tModLoader.

Checklist:

- Reload sin `MissingResourceException`.
- Confirmar que todos los items nuevos tienen textura o fallback valido.
- Confirmar que no queda referencia a `CartomancerSoul`.
- Confirmar que UI no explota con screen scale.
- Personaje nuevo (2026-09-16): la checklist FIRST STEPS bajo la barra de EXP (titulo en la
  banda, lista debajo de la regla) y el chat de entrada con las teclas reales; desaparece al
  equipar el Alma de clase.

## P1 (RESUELTO 2026-07-06) - Overlay clamp/position helper

RESUELTO: se agrego `EterniaUI.ClampWorldAnchored` y los 8 overlays anclados al
jugador (BaseClassResource, ArcherFocus, Berserker, EnergyHeat, Gunner,
StunnerCharge, Virtuoso, FighterCombo) rutean su drawPos por ahi. Guardado por
`tests/OverlayClampSourceSmokeTest.ps1`. Falta confirmar visualmente en juego.

Problema (historico):

Varios overlays anclados al jugador usan offsets fijos. Pueden quedar fuera de
pantalla.

Correccion recomendada:

- Crear helper en `EterniaUI` para rectangulos anclados a entidades con clamp.
- Migrar overlays uno por uno con test source-level.

## P2 - Stack manager bottom-left

Problema:

Varios paneles bottom-left usan margenes magicos independientes.

Correccion recomendada:

- Helper de stack en `EterniaUI`.
- Cada panel pide un slot con altura y gap.
- Tests que prohiban margenes hardcodeados nuevos.

## P2 - Localizacion

Duplicacion/namespaces RESUELTO (2026-07-06): la fuente viva y UNICA es la RAIZ
`en-US.hjson` (`Mods.Eternia.*`, gestionada por tModLoader). El
`Localization/en-US_Mods.ETERNIA.hjson` (`Mods.ETERNIA.*`) era el muerto y se
vacio. Los 7 tests de localizacion apuntan al archivo vivo; guardado por
`LocalizationIntegritySourceSmokeTest.ps1`. (Correccion: una consolidacion previa
tomo los archivos al reves; ver decision-log.) Falta reload in-game para confirmar
los tooltips y nombres de keybind.

Hay mucho texto en UI y tooltips. Parte ya esta en hjson, parte sigue hardcoded.

Correccion recomendada:

- Mover textos user-facing a localization cuando el contenido deje de cambiar
  tanto.
- Mantener nombres de keys estables.

## P2 - Balance

Todavia falta balance real de:

- XP.
- stats.
- afinidades.
- pasivas.
- penalties.
- rewards.
- costos de habilidades.

No balancear solo desde codigo: probar en juego.

## P3 (RESUELTO 2026-09-12) - Assets finales

Resuelto: todo PNG bajo Content es arte propio a la escala 2x2 de Terraria (572 archivos;
tests/PixelScaleSourceSmokeTest.ps1), sin ningun override de Texture que tome prestado un
placeholder; `icon.png`/`icon_small.png` son el Empty Soul en los cuatro colores de clase
(tools/gen_icon.ps1); description_workshop.txt ya no habla de "placeholder art". La UI no usa
texturas (paneles dibujados en codigo), asi que no hay sprites de UI que crear. Lo que queda
es de OJO, no de cobertura: con ~260 iconos generados habra varios que pidan segunda pasada
en juego (los mas finos: totems, bastones, colgantes).

Historico:

- Crear sprites propios para Souls, armas, proyectiles y UI.
- Revisar Workshop metadata.
- Revisar `icon.png` y `icon_small.png`.
