---
name: eternia-vanilla-research
description: Cómo averiguar datos reales de Terraria 1.4.4.9 y de tModLoader para Eternia (si un método existe, el ID o los números de un ítem vanilla, cómo hace algo vanilla, una textura de vanilla para comparar) sin fiarse de la memoria ni de la wiki. Úsala antes de usar una API que no se haya usado en el mod, al balancear contra vanilla, al copiar un comportamiento de vanilla o al investigar en la web un problema de tModLoader.
---

# Investigar vanilla y tModLoader

**Regla cero: leer lo real, no adivinar.** Primero lo que hay en este PC; la web, después.

## 1. Lo que hay en este PC (sin internet)

| Pregunta | Dónde mirar |
|---|---|
| ¿Existe este método o hook de tModLoader? | `D:\Steam\steamapps\common\tModLoader\tModLoader.xml`: `Select-String -Path '<xml>' -Pattern 'ModPlayer\.UpdateBadLifeRegen'`. Si no sale, no existe en esta versión |
| ¿Existe un tipo de Terraria (no de tML)? | no sale en ese XML: buscar un uso en `Content/` que ya compile, o compilar una prueba |
| ¿Qué versión está instalada? | la primera línea de `tModLoader-Logs\client.log` (arranque) o `REFERENCIA_TMODLOADER.md` |
| ID de un ítem vanilla | `dotnet run --project tools\xnbdump -- --itemid FlintlockPistol Megashark` |
| Textura de un ítem vanilla | `tools\sprite_check.ps1 -Path <png> -Vanilla <nombre>` la decodifica sola en `%TEMP%\eternia_vanilla` |
| Números de un ítem (daño, tiempo de uso) | en `tModLoader.dll` (`Item.SetDefaults`). Las herramientas que los leían se perdieron (P3): proponer rehacerlas en `tools/` |

**Cuidado con `xnbdump` a mano:** escribe el PNG **junto al `.xnb`** que recibe. Copiar antes el
`.xnb` a `%TEMP%\eternia_vanilla` y pasar esa copia; nunca la ruta de la carpeta del juego.

## 2. Leer el código de vanilla (descompilar)

- Para ver **cómo** hace algo vanilla (la IA de un enemigo, una fórmula), se descompila
  `tModLoader.dll` con **ILSpy** (`ilspycmd`). **No está instalado**: instalarlo
  (`dotnet tool install -g ilspycmd`, descarga de NuGet) necesita el sí del dueño.
- La salida va a una carpeta de `%TEMP%`, **nunca al repo**. El código y las texturas de Re-Logic
  no se suben ni se copian al mod: se leen, se entienden y se escribe código propio.
- Anotar lo aprendido en `docs/REFERENCIA_TMODLOADER.md` (solo lo comprobado).

## 3. La web (después)

- **La wiki de Terraria (terraria.wiki.gg) ya muestra la 1.4.5:** sus números pueden no ser los
  de la 1.4.4.9. Sirve para ideas, no para cifras.
- La wiki de tModLoader y el ExampleMod: usar la versión que coincida con la instalada.
- Para búsquedas difíciles (hilos viejos, foros muertos, repositorios), usar la skill pública
  **`game-research-websearch`**, con dos cambios para Eternia: su paso `um kb search` no aplica
  (`um` no está instalado) y su diario no va a `MODLOG.md` sino a `REFERENCIA_TMODLOADER.md` (si
  se comprobó) o a `PENDIENTES_Y_RIESGOS.md` (si es una duda).
- Nunca bajar ni usar código filtrado, juegos piratas o herramientas para saltarse protecciones.

## 4. Qué NO se instaló y por qué

Las skills públicas `mod-any-game`, `game-recon` y `reverse-engineering` (universal-modder) son
para empezar a modear un juego desde cero y dependen de su programa `um` y de un servicio de pago
de imágenes (fal). Eternia ya tiene su flujo (CLAUDE.md); de ellas se tomó la idea de "leer lo
real" y de guardar lo descompilado fuera del repo.
