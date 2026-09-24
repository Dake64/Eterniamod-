# La librería de partículas de Eternia

Dueño, 24-09-2026: *"alguna forma de generar nuestra librería de partículas?"*. Eternia tiene su
propio sistema de partículas, dentro del mod: ningún jugador instala nada y no depende de que otra
librería (ParticleLibrary, Luminance) se actualice cuando tModLoader pase a 1.4.5. Es lo mismo que
se hizo con los colores de daño.

Vive en `Content/Particles/`:

| Archivo | Qué es |
|---|---|
| `Particle.cs` | La partícula base: posición, velocidad, color, vida en ticks, `Progress` (0 al nacer, 1 al morir), `Update` y `Draw`. `Snap` la pone en la rejilla de 2×2 del mod. |
| `ParticleSystem.cs` | El que las guarda, las mueve y las dibuja. |
| `CoreParticles.cs` | Las piezas: `PixelParticle`, `SparkParticle`, `GlowParticle`, `RingParticle`, `SmokeParticle`. |
| `ParticleBursts.cs` | Efectos listos: `Flash`, `Ring`, `Sparks`, `Motes`, `Puff`. |
| `Glow.png`, `Smoke.png` | Sus sprites, en blanco (cada partícula los tiñe), generados por `tools/gen_particles.ps1`. |

## Las reglas

- **Solo visual y local.** Cada cliente mueve y dibuja sus partículas; nada en un servidor
  dedicado, ningún paquete. Un efecto que todos deben ver se lanza donde el juego ya corre en todos
  los clientes (una ceremonia que se sincroniza, la IA de un proyectil, un golpe).
- **Con tope** (`MaxParticles`, 2 500): pasado el tope, una partícula nueva simplemente no se crea.
  Una pantalla llena nunca cuesta FPS.
- **Se mueven con el polvo** (`PostUpdateDusts`: se paran con la pausa) y **se dibujan justo
  después** (`Main.DrawDust` cierra su propio lote de dibujo: comprobado en el IL de tModLoader),
  en el mundo y con el zoom del juego: primero la pintura (humo), luego la luz (chispas, destellos,
  anillos, que suman).
- **El píxel del mod.** Muestreo nítido (`PointClamp`), posiciones en la rejilla de 2×2, sprites
  escalados solo por pasos enteros: una partícula nunca se ve más suave que los sprites a su lado.
  Sus PNG pasan el test de escala de píxel como todos los de `Content/`.
- **Se limpian** al cerrar el mundo.

## Cómo se usa

Un efecto listo, donde haga falta (todos hacen nada en un servidor):

```csharp
using Eternia.Content.Particles;

ParticleBursts.Flash(center, color);                 // un destello
ParticleBursts.Ring(center, color, 12f, 180f);       // un anillo lanzado hacia fuera
ParticleBursts.Sparks(center, color, 24, 9f);        // chispas en todas direcciones
ParticleBursts.Motes(center, color, 12, 16f);        // motas de luz que suben
ParticleBursts.Puff(center, Color.Gray);             // una bocanada de humo
```

Una pieza suelta, con sus ajustes:

```csharp
ParticleSystem.Spawn(new PixelParticle(position, velocity, color, life: 30) { Gravity = 0.1f, Glowing = false });
```

Una partícula nueva: una clase que herede de `Particle`, con su `Update` (cómo se mueve) y su
`Draw` (cómo se ve), dibujando siempre en `Snap(...)` y, si usa un sprite nuevo, añadiéndolo a
`tools/gen_particles.ps1` (el arte se genera, no se retoca a mano).

## Dónde se usa

- **La apertura de la Sobrecarga Arcana** (Mago del Infinito): el anillo de fuego azul ya no son 36
  *dust*, sino un anillo de píxeles de luz con un destello en el centro y chispas que salen detrás;
  al cerrarse, lo que queda del bucle sube en motas de luz.

`tests/ParticleSystemSourceSmokeTest.ps1` fija las reglas de arriba.
