---
name: eternia-csharp
description: Cómo se escribe el código C# de Eternia con tModLoader 1.4.4.9: estructura de carpetas y espacios de nombres, patrones del proyecto, multijugador (ModPacket, quién decide) y rendimiento en código que corre cada tick. Úsala antes de crear o cambiar cualquier .cs del mod (ítems, proyectiles, NPC, ModPlayer, ModSystem, interfaz) o cuando haya tirones de FPS. Sustituye a las guías genéricas de C#/.NET, que no encajan con tModLoader.
---

# Código C# de Eternia

tModLoader **se basa en heredar** (`ModItem`, `ModProjectile`, `ModNPC`, `ModPlayer`,
`ModSystem`, `GlobalNPC`…) y corre todo en el hilo del juego, 60 veces por segundo. Por eso las
guías de C# de empresa (records por todas partes, `async`, "evita clases base") **no se aplican aquí**.

## 1. Antes de escribir

- **API real (regla 1):** buscar el método en
  `D:\Steam\steamapps\common\tModLoader\tModLoader.xml` o en el propio código del mod. Si no
  aparece, no existe en esta versión. Los tipos de Terraria (por ejemplo `PunchCameraModifier`)
  no salen en ese XML: confirmarlos con un uso que ya compile en el mod o compilando.
- Buscar si el proyecto ya tiene un patrón para lo mismo (grep en `Content/`) y seguirlo.
- Pasos pequeños: un cambio, compilar, siguiente (reglas 2 a 4).

## 2. Estructura

- La clase del mod: `ETERNIA.cs`, `namespace ETERNIA`, `class ETERNIA : Mod` (ahí está
  `HandlePacket` y el `enum EterniaMessageType`).
- El contenido: `namespace Eternia.Content.<Carpeta>` en `Content/` (Items, Projectiles, Players,
  NPCs, Globals, Buffs, Systems, UI, Progression, Particles, Passives, Souls, Tiles, Affixes,
  DamageClasses, Necromancy, Taming).
- **Una clase por archivo**, con su `.png` del mismo nombre en la misma carpeta (regla 7).
  Excepción que ya existe: los sets de armadura agrupan casco, peto y grebas en `<Set>.cs`; al
  tocar uno, seguir su patrón.
- Textos del jugador en `en-US.hjson`, no en el código (skill `eternia-localization`).

## 3. Patrones del proyecto (ya funcionan; usarlos)

| Para | Usar |
|---|---|
| Daño periódico al propio jugador | `ModPlayer.UpdateBadLifeRegen`, nunca `Player.Hurt` (D-042) |
| Saber si una subclase está activa | el `IsActive…()` de su `ModPlayer` (cruza Alma activa y `SubclassPlayer.CurrentSubclass`) |
| Un número que ve el jugador | `Content/Progression/StatCatalog.cs` (D-040) |
| Subclases terminadas | `ReleaseState.FinishedSubclasses` (D-039) |
| Interfaz | `EterniaUI` (D-035; skill `eternia-ui`) |
| Efecto sobre un NPC | un buff de NPC (D-043) |
| Partículas | `Content/Particles` (skill `eternia-vfx`) |

## 4. Multijugador (D-037, D-038)

- **El servidor escribe el estado de un NPC.** Lo que necesita para hacer daño o dar crédito
  viaja en un `ModPacket` (`Mod.GetPacket()`), con un valor nuevo en `EterniaMessageType` y su
  `case` en `ETERNIA.HandlePacket`.
- **El dueño de un jugador decide; su copia remota solo muestra.** Antes de decidir o golpear:
  `player.whoAmI == Main.myPlayer`. Nunca dejar que la copia remota aplique daño o efectos.
- Estado de un `ModPlayer` que otros deben ver: `SyncPlayer`, `CopyClientState`,
  `SendClientChanges` (los usa `SubclassPlayer`). De un NPC o proyectil: `ai[]`, `netUpdate = true`
  y, si hace falta más, `SendExtraAI`/`ReceiveExtraAI`.
- Lo visual no viaja por red: se dibuja en cada cliente y nunca en `Main.dedServ`.
- Probar siempre con `Main.netMode` en mente: un jugador, cliente y servidor dedicado.

## 5. Rendimiento (código que corre cada tick)

- En `AI()`, `Update…()`, `PostUpdate…()` y `Draw…()`, **no crear basura**: nada de LINQ
  (`.Where`, `.ToList`), `new List<>` ni textos formateados en cada tick si se puede evitar.
  Bucles `for` sobre `Main.npc` / `Main.projectile` con la comprobación `active` primero.
- Comprobar lo barato antes que lo caro: distancia al cuadrado antes que raíces o rayos.
- Texturas: pedirlas una vez y guardarlas (como `ParticleSystem.GlowTexture`), no en cada dibujo.
- Las partículas ya tienen tope (`ParticleSystem.MaxParticles` = 2500); no crear sistemas
  paralelos sin tope.
- Si el dueño nota tirones, primero medir en qué momento (qué arma, cuántos enemigos) antes de
  optimizar a ciegas.

## 6. Avisos y estilo

- Un solo aviso conocido de compilación (`HeldItemOnBackLayer.cs:80`); no añadir más.
- No silenciar avisos ni vaciar `catch` para que algo "pase".
- Comentarios en inglés, explicando el porqué (como el de `ParticleSystem.cs`).
