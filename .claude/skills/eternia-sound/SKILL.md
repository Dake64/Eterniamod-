---
name: eternia-sound
description: Cómo se usa el sonido en Eternia. Úsala al poner o cambiar el sonido de un arma, una habilidad Q, un golpe, un jefe, una interfaz o un evento (subir de nivel, el Despertar), o si el dueño pide sonidos o música propios. Dice que hoy todo usa sonidos de vanilla con tono y volumen ajustados, qué propiedades de SoundStyle existen en esta versión y qué hay que decidir antes de añadir archivos de sonido propios.
---

# Sonido en Eternia

## 1. Cómo está hoy

- **El mod no tiene archivos de sonido propios** (ni `.ogg`, ni `.wav`, ni música). Todo es sonido
  de vanilla: unas 90 llamadas a `SoundEngine.PlaySound` con `SoundID.*`.
- Para que suene distinto se ajusta el volumen y el tono del sonido de vanilla, por ejemplo
  `SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.4f, Pitch = 0.3f }, source.Center);`
  (unas 40 llamadas lo hacen así).
- Los más usados: `Item1` (golpe de arma), `MenuTick`/`MenuClose` (interfaz), `Item29`, `Item122`,
  `Roar`, `Item14` (explosión), `Item11` (disparo).

## 2. Reglas

- **El sonido acompaña al efecto:** un golpe con peso = sonido + partículas + temblor (skill
  `eternia-vfx`). Lo cotidiano suena poco; lo grande (remate, Q, jefe) suena claro.
- **Donde pasa la acción:** pasar la posición (`SoundEngine.PlaySound(estilo, posición)`) para
  que suene en el lugar; la interfaz va sin posición.
- **En el cliente que lo vive:** el sonido es local como lo visual; no se manda por red. Cuidado
  con que no suene dos veces (una por el dueño y otra por su copia remota): seguir la misma
  comprobación que el efecto visual (skill `eternia-csharp`, sección red).
- **Que no sature:** un arma rápida con el mismo sonido a todo volumen cansa. Bajar el volumen o
  variar el tono.
- Copiar la forma de una llamada que ya funciona en el mod.

## 3. Propiedades de `SoundStyle` comprobadas en esta versión

En `tModLoader.xml` (1.4.4.9+2026.10.3.1) existen, entre otras: `Pitch`, `Volume`,
`PitchVariance` (tono al azar en cada disparo), `MaxInstances` y `SoundLimitBehavior` (cuántas
copias a la vez y qué hacer al pasar el tope) y `Variants`. El mod hoy solo usa `Pitch` y `Volume`;
antes de usar otra, mirar su descripción en el XML.

## 4. Sonidos propios (aún no hay)

Añadir el primer sonido o música propios es **una decisión del dueño** (va a `DECISIONES.md`):

- de dónde sale el sonido y su licencia (nada de sonidos de otros juegos ni de Re-Logic);
- qué formato acepta tModLoader y en qué carpeta: confirmarlo en la wiki de tML o en el
  ExampleMod de **esta** versión antes de escribir código;
- el `.tmod` crece con cada archivo.

La skill pública `audio-design` no se instaló: trata de buses de mezcla y música adaptativa que
en un mod de Terraria controla el juego, no el mod.
