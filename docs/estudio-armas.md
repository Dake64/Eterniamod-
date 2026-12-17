# Estudio: cómo mejorar las armas (2026-12-16)

El dueño: "mejora las armas, ponte a estudiar las armas del calamity y sus proyectiles y tambien
date una idea con armas de anime y quiero q las mejores en todos los aspectos".

Este documento junta lo estudiado, cómo están hoy nuestras armas y la propuesta. Las decisiones
que tome el dueño van a `DECISIONES.md`.

## 1. Qué hace Calamity (leído en su wiki, 13 armas)

Armas leídas: Exoblade, Murasama, Galaxia, Ark of the Ancients, Biome Blade, Photoviscerator,
Heavenly Gale, Condemnation, The Oracle, Eternity, Subsuming Vortex, Gael's Greatsword, Seraphim
(<https://calamitymod.wiki.gg/wiki/Weapons>). Lo que se repite:

1. **El arma tiene su propio movimiento.** Las espadas no usan el tajo de vanilla: un proyectil
   "en la mano" dibuja el arco con su ritmo (lento-rápido-lento), su estela y su tamaño. Galaxia
   en el inventario es una nube y en la mano una hoja sólida. La velocidad de ataque no deforma el
   golpe.
2. **Combos con forma distinta en cada golpe.** Murasama: abajo, arriba y un tajo gigante cada tres.
   Ark of the Ancients: abajo-arriba. Gael: dos calaveras, una enorme y un tajo.
3. **El clic derecho es otra forma de atacar**, no otra cifra: el Exoblade embiste, el Ark para
   (y la parada recarga), el Photoviscerator lanza bengalas que se pegan, Galaxia cambia de postura.
4. **Mantener para cargar, con la carga visible** (un anillo, una estrella, el arma que crece):
   Heavenly Gale, Condemnation (carga hasta nueve flechas), Eternity, Subsuming Vortex.
5. **Acertar alimenta algo mejor:** la parada da cargas, embestir abre el tajo fuerte, los golpes
   agrandan el aura de The Oracle.
6. **Proyectiles que se transforman:** se dividen (Seraphim: seis dagas y una luz), dejan algo
   (tajos que se quedan, un monolito), siguen al enemigo, atraviesan paredes.
7. **Un remate grande:** una explosión, un colapso, una lluvia final.
8. **El arma cambia de aspecto según su estado:** Murasama envainada hasta vencer a un jefe y
   roja al soltarse; el Ark crece cuando tiene cargas.
9. **Cosas pegadas al jugador:** el tanque del Photoviscerator a la espalda, barras de carga o de
   enfriamiento sobre el personaje.
10. **Nombres y descripciones con guiños** (Metal Gear, Dark Souls, Hollow Knight, Kill la Kill).

## 2. Ideas de anime y manhwa

- **El golpe con nombre:** el remate grita su nombre (un texto flotante corto) y el mundo se frena
  un instante: destello, líneas de velocidad, el enemigo marcado.
- **"Impact frame":** en el crítico o el remate, un destello de 1-2 cuadros con los colores
  invertidos o en negro y rojo (como el Black Flash de Jujutsu Kaisen). Como mucho 3 destellos por
  segundo (fotosensibilidad, skill `eternia-vfx`).
- **Liberar el arma** (Bleach: shikai/bankai): cuando la subclase está en su estado de poder, el
  arma cambia de forma o se enciende (runas, filo de luz, aura). Encaja con la señal de poder de
  cada subclase.
- **Desenvainar** (iaido, Yamato, Murasama): un tajo rápido que sale de la vaina y deja una línea
  que corta después.
- **Armas enormes** (Berserk) que pesan: golpe lento, temblor, polvo, y el cuerpo que se inclina.
- **Estelas con forma** (Demon Slayer): el agua dibuja un dragón, el fuego una ola; aquí, una
  cinta de píxeles con forma propia por arma.
- **Círculos mágicos** (Frieren, Fate) bajo el báculo o delante del libro; **armas que llueven**
  (Gate of Babylon) para remates de invocador.
- **Sombras y ecos** (Solo Leveling): copias que repiten el golpe, aura violeta y humo.

## 3. Cómo están hoy nuestras armas (auditoría)

Lo bueno: cada arma ya tiene su dibujo con 4 cuadros (D-060) y su propio proyectil con motas,
estela, halo e impacto (D-065). Lo que falta, comparado con Calamity:

| Aspecto | Hoy | Falta |
|---|---|---|
| Movimiento en la mano | 31 armas usan el tajo de vanilla y 47 el "apuntar" de vanilla; ninguna tiene movimiento propio | tajos con ritmo y combo, retroceso de las armas de fuego, cuerda que se tensa, báculo que se alza |
| Clic derecho | 3 armas | un segundo ataque con su forma |
| Carga visible | 3 armas se mantienen pulsadas | carga que se ve y que suelta algo mejor |
| Brillo en lo oscuro | ninguna arma brilla (las armaduras sí, D-068) | hojas `_Glow` en la mano y en el suelo |
| Sonido | todas con el sonido de vanilla tal cual (las 18 espadas del Warrior, el mismo `Item1`) | tono y capas por arma (sin archivos nuevos hasta que el dueño decida, skill `eternia-sound`) |
| Golpe | sin temblor ni destello por arma | niveles: golpe, crítico, remate |
| Aspecto según estado | no | el arma "se libera" con el poder de la subclase |

Cuentas: 229 clases en `Content/Items/Weapons` (13 son bases; las de promoción incluidas).

## 4. Propuesta

Una **barra de calidad**: cada arma, al terminar, tiene las siete cosas de la tabla. Se hace igual
que las armaduras: **una muestra primero** (una arma por clase), el dueño la ve y la prueba, y luego
por familias, un commit cada una.

- Las reglas de siempre: el arte sale de `tools/` a 2x2 (D-028); el DPS no pasa de 1,7x vanilla
  (D-025): un ataque nuevo se paga con los números; lo que se ve viaja bien en multijugador
  (lo visual se dibuja en cada cliente; el golpe lo decide el dueño del arma).
- La API se confirma en esta versión antes de usarla (regla 1): el arma "en la mano" es un
  proyectil que el jugador sostiene (`heldProj`, el brazo con `SetCompositeArmFront`), como el
  ejemplo de espada propia de ExampleMod. Hay que comprobarlo antes de escribir.

**Decidido (D-069, 2026-12-16):** el dueño eligió todo + un ataque propio por arma, redibujar con
Codixel y empezar por una muestra de cuatro.
