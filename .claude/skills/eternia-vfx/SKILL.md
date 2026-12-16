---
name: eternia-vfx
description: Cómo se hacen los efectos visuales en el juego de Eternia (partículas, polvo, luz, temblor de pantalla, números flotantes, estelas de proyectiles, destellos) y cómo dar "peso" a un golpe o a una habilidad. Úsala al crear o mejorar el efecto de un arma, una habilidad Q, un jefe o un power-up, o cuando el dueño diga que algo se siente flojo o no se ve. Explica la librería de partículas propia y cómo aplicar la skill pública game-feel a Terraria.
---

# Efectos visuales de Eternia

El arte de los efectos (las texturas) lo dibujan los scripts de `tools/`: skill `eternia-sprites`
(`gen_particles.ps1`, `gen_slashes.ps1`, `gen_bolts.ps1`…). Esta skill trata del **código** que
los lanza y los mueve.

## 1. Reglas que mandan

- **Nada de librerías de otros mods** (D-041): partículas y colores de daño son propios.
- **Solo visual y local:** cada cliente dibuja lo suyo; nada en `Main.dedServ`, ningún paquete
  para un efecto. Un efecto que todos deben ver se lanza donde el código ya corre en todos los
  clientes (la IA de un proyectil, un golpe, una ceremonia sincronizada).
- **Un power-up se nota en tres sitios:** los números, el cuerpo del personaje y el golpe
  (`PROYECTO.md`). Cada subclase tiene su color; reutilizarlo.
- Todo a la rejilla de **2x2** del arte (las partículas propias ya se ajustan solas con `Snap`).

## 2. Las herramientas (todas ya usadas en el mod)

| Para | Usar | Ejemplo en el mod |
|---|---|---|
| Destello, anillo, chispas, motas, humo | `ParticleBursts.Flash / Ring / Sparks / Motes / Puff` (`Content/Particles`) | ver `docs/particles.md` |
| Partícula a medida | heredar de `Particle` o usar `PixelParticle`, `SparkParticle`, `GlowParticle`, `RingParticle`, `SmokeParticle`, y `ParticleSystem.Spawn` | `Content/Particles/CoreParticles.cs` |
| Polvo de vanilla | `Dust.NewDust` / `Dust.NewDustPerfect` | más de 250 usos |
| Luz | `Lighting.AddLight` | 50 usos |
| Temblor de pantalla | `Main.instance.CameraModifiers.Add(new PunchCameraModifier(...))` | `PrototypeBoss.cs`, `SwordsmanSkillPlayer.cs`, `FighterPunchProjectile.cs` |
| Número o palabra flotante | `CombatText.NewText` | 40 usos |
| Estela y frames de un proyectil | `ProjectileFx.KeepTrail` (en `SetStaticDefaults`), `ProjectileFx.Animate` (en `AI`), `ProjectileFx.Draw` (en `PreDraw`, que devuelve `false`) | `FireBoltProjectile.cs`; las familias por arma tienen su propio `PreDraw` (`ManaBolt.cs`) |
| El disparo propio de cada arma (D-065): estela en cinta de píxeles, halo, destello, rayo quebrado, fogonazo, esquirlas, golpe de cámara | `ShotFx` (`Content/Projectiles/ShotFx.cs`), `FlareParticle`, `ArcParticle`; la clase hereda la mecánica de su base y solo pone `FlightFx`, `PreDraw` y `OnKill` | los 23 de `Content/Projectiles/Ranger/Energy` (`TeslaOrb.cs`, `NovaCore.cs`); las balas de `Content/Projectiles/Ranger/Guns` (`GunRound`: el aspecto se puede poner sobre la bala de vanilla con `GunRoundLook`) y las flechas de `Ranger/Bows`; en los arsenales de magia, una hoja de aspecto por firma (`ManaBoltLook`, `CurseBoltLook`, `ElementalBoltLook`: `Fly`, `Paint`, `Burst`); cada látigo cambia `TipTrail` y `Crack` de `BaseEterniaWhipProjectile`; cada puño, su caso en `PunchLook` (`Swoosh`, `Impact`) |

Copiar los argumentos de un ejemplo que ya funciona en vez de adivinarlos.

**Proyectiles (`Content/Projectiles/ProjectileFx.cs`, 2026-12-05):**
- Un dardo dibujado hacia ARRIBA y más largo que su caja de golpe usa `headFirst: true`.
  Centrado, la punta se mete en las paredes antes de explotar. La prueba lo exige.
- El color: `Projectile.GetAlpha(Color.White)` si brilla solo; `GetAlpha(lightColor)` si
  `GetAlpha` ya devuelve su color.
- Para que algo crezca, usa el parámetro `grow`, no `Projectile.scale`: el Elementalista, el
  Arquero y el Artillero cambian `scale` al nacer el proyectil.
- Con `extraUpdates = 1`, `AI` corre dos veces por tick: `Animate(..., 6)` ≈ 3 ticks por frame.
- Un efecto con vida (sale, se queda, se rompe) elige el frame por edad, sin bucle
  (`BoneSpike.cs`).
- Para avisar de un estallido, que se hinche y se aclare poco a poco (`ManaSingularity.cs`),
  nunca un parpadeo rápido.

## 3. Dar peso a un golpe (game-feel, a la manera de Terraria)

La skill pública `game-feel` está instalada. Sus ideas sirven; su código es de Godot/Unity.
Cómo se traducen aquí:

| Idea de game-feel | En Eternia |
|---|---|
| Niveles de reacción (pequeño, medio, grande) | igual: un golpe normal lleva 2 o 3 cosas; un crítico, un remate o un jefe, más. Guardar el temblor fuerte para lo grande |
| Temblor por "trauma" que decae | `PunchCameraModifier`: posición, dirección, fuerza, vibraciones por segundo, fotogramas, distancia de caída y un nombre (ver `SwordsmanSkillPlayer.cs`, que sube la fuerza con el escalón). Fuerza baja para golpes normales |
| Hit-stop (congelar el tiempo) | el mod no congela el tiempo en ningún sitio, y tModLoader no trae una "escala de tiempo" como Godot o Unity. No inventarlo: si se quiere, se diseña con el dueño y se prueba en multijugador |
| Destello, partículas, número | `ParticleBursts.Flash`, `Sparks`, `CombatText` |
| Que todo vuelva a su sitio | cada efecto termina solo (vida en ticks); nada que se acumule |
| Destellos fuertes como mucho 3 por segundo | respetarlo en habilidades que se repiten (fotosensibilidad) |

Lo cotidiano (pasos, recoger cosas, disparos normales) lleva poco o nada: si todo tiembla, nada
destaca.

## 4. Flujo

1. Decir qué evento lleva el efecto (golpe, crítico, gastar el recurso, activar la Q, morir el jefe)
   y su nivel (pequeño, medio, grande).
2. Elegir 2 o 3 canales de la tabla del punto 2, más el sonido (skill `eternia-sound`).
3. Escribirlo junto al evento (no buscarlo cada tick), sin crear basura (skill `eternia-csharp`).
4. Compilar y dar al dueño los pasos para verlo; él dice si se siente bien.
5. Si hace falta una textura nueva, va por `tools/` (skill `eternia-sprites`).
