---
name: eternia-localization
description: Cómo se manejan los textos del juego de Eternia (nombres, tooltips, buffs, NPC, teclas, Boss Checklist) en en-US.hjson, y la futura traducción al español. Úsala al añadir o cambiar cualquier texto que vea el jugador, al hacer commit de en-US.hjson, cuando un objeto salga sin nombre o sin descripción, o si el dueño pide traducir el juego. Explica el bloque ETERNIA, que tModLoader reescribe el archivo y qué líneas nunca van a un commit.
---

# Textos del juego (localización)

## 1. Dónde viven

- **El archivo vivo es `en-US.hjson` en la RAÍZ del mod** (D-036). Forma:
  `Mods: { ETERNIA: { Keybinds, Buffs, Items, Tiles, NPCs, Projectiles, BossChecklist } }`.
- El bloque se llama **`ETERNIA`, en mayúsculas**: tModLoader nombra el mod por la carpeta y las
  claves distinguen mayúsculas. En la 0.5 el bloque se llamaba distinto y el juego salió sin
  textos.
- `Localization/en-US_Mods.ETERNIA.hjson` existe vacío y **así se queda**.
- Un ítem toma solo sus textos de `Items.<NombreDeClase>.DisplayName` y `.Tooltip`; no hace falta
  código. Para leer un texto desde el código: `Language.GetTextValue("Mods.ETERNIA....")` o
  `Mod.GetLocalization(...)` (ambos existen en esta versión).

## 2. La trampa: tModLoader reescribe el archivo

- **Al cargar el mod, tML añade entradas a `en-US.hjson` y a veces las aplana** (pasa de bloques a
  claves con puntos). Por eso `git status` casi siempre lo muestra modificado.
- **Esas líneas automáticas nunca van a un commit.** Para hacer commit de textos propios:
  1. partir de la versión guardada: `git show HEAD:en-US.hjson`;
  2. añadir SOLO las líneas propias;
  3. comparar con `git diff` antes de añadir el archivo.
- Las pruebas aceptan las dos formas (bloque y plana): `LocalizationIntegritySourceSmokeTest`,
  `LocalizationContentSourceSmokeTest`, `LocalizationParsesSourceSmokeTest`,
  `NPCLocalizationSourceSmokeTest`, `PromotionLocalizationSourceSmokeTest`.

## 3. Cómo se escriben

- **En inglés, cortos y concretos.** Los documentos van en español.
- El tooltip dice el **efecto real** (D-012, D-043) y sus números salen de `StatCatalog` (D-040)
  cuando el código los arma.
- Algunos ítems deben explicar su coste (las armas malditas) o qué recurso cargan:
  `LocalizationContentSourceSmokeTest` lo exige.
- **Nada de enlaces a GitHub** en textos para jugadores (D-046; las pruebas lo impiden). La
  puerta es el Discord.
- Antes de añadir una clave, buscar si ya existe (las claves se repiten fácil entre ítems
  parecidos).

## 4. Pendientes

- **P2:** textos de la interfaz escritos en el código y no en el `.hjson` (por ejemplo, los
  diálogos del Eterno en `Content/NPCs/EternalNPC.cs`, `GetChat`). Moverlos es un trabajo aparte:
  no mezclarlo con otro cambio.
- **Español dentro del juego:** decidido para después (`PROYECTO.md`, decisión 6: primero el
  contenido). No crear `es-ES.hjson` sin que el dueño lo pida. Cuando toque, confirmar en la wiki
  de tML o el ExampleMod de esta versión cómo se nombra el archivo de otro idioma.

## 5. Guías para jugadores (no son el juego)

Las guías de `docs/<subclase>-guide.md` (español) tienen su traducción en `docs/en/` (inglés), y
esa es la que se publica en #guides del Discord. Si cambia una, cambiar las dos (skill `eternia-docs`).
