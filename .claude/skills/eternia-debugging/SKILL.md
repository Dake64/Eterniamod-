---
name: eternia-debugging
description: Cómo encontrar y arreglar un fallo en Eternia. Úsala cuando no compile, cuando el juego dé un error o se cierre al cargar el mod, cuando un objeto salga sin nombre, sin textura o sin descripción, cuando algo funcione en un jugador pero no en multijugador, o cuando el dueño reporte un bug (también desde el Discord). Dice dónde mirar (salida de compilación, client.log), las causas que ya se vieron en este proyecto y cuándo parar y preguntar.
---

# Depurar Eternia

**Primero leer, luego cambiar.** El error dice qué pasa; adivinar cuesta más. Un cambio a la vez.

## 1. Dónde mirar

| Síntoma | Dónde |
|---|---|
| No compila | la salida de `dotnet msbuild ETERNIA.csproj -restore -t:Compile -nologo -v:q`: leer el **primer** error (archivo, línea, código CS) |
| El juego falla al cargar o al jugar | `D:\Steam\steamapps\common\tModLoader\tModLoader-Logs\client.log` (su primera línea dice la versión de tML) |
| El servidor no carga el mod | `tools\mp-server-smoke.ps1` (skill `eternia-testing`) |
| Una regla rota | las pruebas de `tests/`: el `throw` dice qué esperaba |

En `client.log`, buscar desde el final hacia arriba el primer `Exception` o `ERROR` que nombre a
`ETERNIA`; la pila (`at Eternia.Content...`) da archivo y método.

## 2. Causas que ya pasaron aquí

| Síntoma | Causa | Arreglo |
|---|---|---|
| Objetos sin nombre ni descripción (claves `Mods.ETERNIA...` a la vista) | el bloque del `.hjson` no se llama exactamente `ETERNIA` (las claves distinguen mayúsculas) | skill `eternia-localization`; pasó en la 0.5 |
| Textura que no aparece o error de textura | el PNG no tiene el mismo nombre y carpeta que la clase, o la clase sobrescribe `Texture` | mirar `Texture`; regenerar el PNG desde `tools/` |
| Funciona solo, falla en multijugador (daño que no llega, efecto doble) | el estado lo escribió un cliente, o la copia remota de un jugador decidió | D-037 y D-038; skill `eternia-csharp`, sección red |
| El jugador se vuelve casi intocable con un castigo periódico | se usó `Player.Hurt` (da invencibilidad) | `ModPlayer.UpdateBadLifeRegen` (D-042) |
| "Archivo en uso" al compilar | el juego abierto (al armar el `.tmod`) u OneDrive sincronizando | compilar con `-t:Compile`, o pausar OneDrive |
| Falla todo sin motivo (git, compilación) | **disco C: lleno** (pasó el 2026-12-04) | revisar el espacio libre primero |
| Un método "no existe" tras actualizar | Steam actualizó tModLoader | buscarlo en `tModLoader.xml` (skill `eternia-vanilla-research`) |

## 3. Cómo se arregla

1. **Reproducir:** qué personaje, qué objeto, qué pasos (pedir al dueño lo que falte).
2. **Localizar:** el error, el archivo y la línea. Leer el código alrededor antes de tocar.
3. **Arreglar lo mínimo**, compilar, correr las pruebas.
4. Si el fallo puede volver, **añadir una prueba** en `tests/` que lo detecte (comprobar antes que
   el nombre no existe).
5. Decir qué probar en el juego para confirmar el arreglo.

## 4. Cuándo parar

- **Si el mismo fallo sale 3 veces seguidas** con arreglos distintos, parar: escribir lo que se
  sabe y lo que se probó, y preguntar al dueño o cambiar de enfoque. No seguir dando vueltas.
- No "arreglar" desactivando una prueba, callando un aviso o vaciando un `catch`.
- Nada que borre datos del jugador (mundos, personajes) sin preguntar.

## 5. Después

- Bug abierto o duda → `docs/PENDIENTES_Y_RIESGOS.md`. Al resolverlo se marca
  **RESUELTO (fecha)** con una línea de cómo, sin borrarlo.
- Si lo reportó un jugador en el Discord, la respuesta es simulación hasta el sí del dueño (D-045).
- Lo aprendido y comprobado sobre tModLoader → `docs/REFERENCIA_TMODLOADER.md`.
