# El Gunslinger — Weak Points (diseño)

> Diseño cerrado el 2026-10-07. El dueño escribió la idea ("Mecánica principal: Weak Points") y
> aceptó las cuatro recomendaciones con "bueno hazlo": quitar el Impulso, rehacer el arsenal hacia
> pistolas / rifles / escopetas, llamar a la subclase **Gunslinger** y poner en la Q el **Dead Eye**
> como Disparo Certero. Los números de abajo son los iniciales; la simulación los ajusta.

**El Gunslinger no pega más fuerte: pega donde importa.**

---

## 0. Qué había y qué cambia

- La subclase se llamaba **Gunner**: fuego rápido con IMPULSO (0-100, +4 por bala que pega) y un
  DEAD EYE que se activaba solo al llegar a 100. Con un arma rápida pasabas ~70% de la pelea en
  Dead Eye sin decidir nada. 13 de sus 15 armas eran subfusiles o minigunes, entre 0.88x y 2.16x
  el arma vanilla de su etapa.
- **Ahora:** el Impulso y el Dead Eye automático se van. El recurso del Gunslinger es la
  **información** (dónde está el punto, qué hace) y el **momento** (cuándo está abierto).
- **Nombre:** "Gunner" pasa a "Gunslinger" en todas partes. Las partidas guardadas con "Gunner"
  se migran solas al cargar (`ClassPromotionRules.LegacyPromotions`).
- El nodo "Weakpoint Detection" del Yoyo Master (era solo +8% de yoyo) cambia de nombre: "Weak
  Point" es del Gunslinger.

## 1. Las cinco reglas

1. **Solo el Gunslinger los ve** (se dibujan en su pantalla).
2. **Un punto = una zona + un verbo.** El verbo tiene siempre el mismo color y forma.
3. **Acertar ejecuta el verbo**, y esa bala es crítica (sonido y número; no cambia el DPS).
4. **Cicatriz:** el punto se cierra **6 s** en ese enemigo (para todos los jugadores). La cadencia
   no multiplica el efecto.
5. **Decide la línea de la bala**, no el primer píxel que toca: en Terraria una bala choca en el
   borde más cercano del enemigo, así que se prolonga su trayectoria a través del enemigo y se
   mira si cruza el punto. Los puntos miden como mínimo 2 bloques de diámetro.

## 2. Los verbos

| Verbo | Color / forma | Enemigo común | Boss (topes) |
|---|---|---|---|
| **Shatter** (romper) | 🟡 ◆ | los golpes de todos ignoran **50%** de su defensa, 6 s | 25%, 5 s |
| **Interrupt** (interrumpir) | 🔵 ✕ | se congela **0.75 s** y sus proyectiles se cancelan mientras tanto | corta la ráfaga en curso: sus proyectiles se cancelan **0.75 s**; una vez cada **20 s** por parte del boss |
| **Cripple** (lisiar) | 🟢 ▼ | **−40%** de movimiento 4 s; los voladores se hunden | −10%, 3 s |
| **Disarm** (desarmar) | 🟠 ⊘ | sus proyectiles se cancelan **4 s** | (no se usa en bosses) |
| **Expose** (exponer, desde Plantera) | 🔴 ● | recibe **+15%** de daño de todos, 4 s, sin apilarse | +8% |
| **Rupture** (reacción) | 🟣 ★ | revienta: una explosión de 6 bloques golpea a sus vecinos (2× la bala) y les pega su veneno (Ichor, Cursed Inferno, Frostburn...) | (no se usa en bosses) |

- Cancelar proyectiles no toca la IA del boss: es seguro en cualquier boss de vanilla.
- La congelación (Interrupt) nunca se aplica a bosses ni a segmentos de gusano.

## 3. Las tres etapas (las de `MechanicTier`)

### Weak Point I — del Despertar a Plantera
- Un punto por enemigo, en un lugar fijo, a veces **situacional**:
  - **Por la espalda** (la correa de una armadura): solo cuenta si disparas desde atrás.
  - **En el aire** (la tapa del Mímico): solo mientras salta.
  - **Herido** (el núcleo de un Prototipo): solo bajo la mitad de la vida.
- Verbos: Shatter, Interrupt, Cripple, Disarm, Rupture.

### Weak Point II — después de Plantera
- **Varios puntos** por enemigo, de colores distintos: eliges.
- **Capas:** romper un punto revela otro escondido mientras dura su cicatriz (el escudo del Paladín
  → su cabeza).
- Llega **Expose**.
- **Los rifles alinean:** una bala de rifle que cruza dos puntos del mismo enemigo activa los dos.

### Weak Point III — después del Moon Lord
- Los puntos de **Interrupt** de los enemigos que disparan se vuelven **ventanas**: se abren
  **50 ticks** cada vez que el enemigo dispara, con un **anillo que se cierra** sobre el punto.
- Acertar dentro de la ventana interrumpe. Acertar en los **últimos 12 ticks** (cuando el anillo
  toca el punto) es un **COUNTERSHOT** (CONTRA): el ataque le estalla encima (3× la bala, a él y a
  sus vecinos; 5× en un boss), sus proyectiles en vuelo desaparecen y queda **BROKEN** 2 s
  (congelado e ignorando toda su defensa; un boss no se congela, ignora 50% de su defensa 3 s).
- Los demás puntos siguen como en II.

## 4. La Q — DEAD EYE (Disparo Certero)

- La Q elige el punto débil más cercano a tu cursor (a 10 bloques de él, el enemigo a 60 de ti).
- Tu siguiente disparo en **2 s** es un **CALLED SHOT**: la bala vuela sola a ese punto y lo
  activa con fuerza completa, sea cual sea el arma.
- Recarga: **10 s**; **8 s** después de Plantera; **6 s** después del Moon Lord; **nunca menos de 4 s**.
- **El disparo del Dead Eye** (el balance, ver §11): la bala llamada **pega ×5** (×6 después del
  Moon Lord). Es la recompensa de la clase: los verbos son control, y el diseño prohíbe
  "punto débil = +50 % de daño".
- Sin punto cerca: "NO WEAK POINT" y no gasta nada.
- Resuelve el *dónde*; el *cuándo* (ventanas, cicatrices, la recarga del boss) sigue siendo tuyo.

## 5. Las familias de armas

| Familia | Cómo usa los puntos |
|---|---|
| **Pistolas y revólveres** (duelo) | Efecto completo. Un disparo tras **medio segundo** sin disparar tiene el punto **50% más grande**: disparo, pausa, disparo. |
| **Rifles** (caza) | Efecto **50% más largo** y alinean dos puntos. |
| **Escopetas** (quiebre) | 1 o 2 perdigones en un punto: medio efecto. **3 o más del mismo disparo: POINT BLANK** — efecto ×1.5. |
| **Subfusiles y minigunes** (supresión) | Medio efecto. La Q les da el efecto completo. |

Las armas de vanilla se clasifican solas: las escopetas por lista (Boomstick, Shotgun, Tactical,
Onyx Blaster, Quad-Barrel), cadencia de 9 o menos = supresión, de 30 o más = rifle, el resto
pistola. Las del Gunslinger dicen su familia.

## 6. Quién tiene puntos débiles

No todos: solo donde la pelea dura más de unos segundos o hay un ataque que vale la pena cortar.
La basura (slimes, zombis, murciélagos) no tiene. Los perfiles van **por familias de
comportamiento** (alas = Cripple, mano que conjura = Interrupt, arma a distancia = Disarm,
armadura por la espalda = Shatter, glándula = Rupture, cabeza = Expose desde Plantera): se aprenden
una vez. Los enemigos de otros mods no tienen; los bosses de otros mods tienen un núcleo (Shatter)
en el centro.

Ejemplos: Arquero esqueleto (🟠 brazo), Dark Caster / Goblin Sorcerer (🔵 mano; 🔴 cabeza en II),
Armadura poseída (🟡 espalda), Arpía / Pixie (🟢 alas), Wyvern (🟢 cabeza), Mímicos (🔵 tapa, en
el aire), Ichor Sticker (🟣 Ichor), Pirate Deadeye (🟠 pistola), Paladín (🟡 escudo → 🔴 cabeza;
🟠 brazo del martillo), Necromancer / Diabolist (🔵 báculo, 🔴 cabeza), Mothron (🟢 alas),
Santa-NK1 (🟠 lanzacohetes, 🟡 núcleo), Martian Walker (🟢 patas, 🟡 núcleo).

## 7. Bosses

- **Solo interacciones elegidas a mano.** Interrupt en un boss = cancelar los proyectiles de esa
  parte 0.75 s, una vez cada 20 s por parte (compartido por todos los jugadores).
- **Prototype-01 / 02** (de Eternia): el núcleo del Alma (🟡, herido) y su **Core Vent** con
  ventana propia. El Core Vent gana **24 ticks de aviso** (para todas las clases); el núcleo se abre
  desde que empieza hasta el anillo de balas. Acertarle **apaga el ataque** (sin ondas ni anillo) y
  la máquina se queda quieta 1 s. Cada vez que se lo apagas, la siguiente ventana dura **25% menos**
  (mínimo 40%): "se cubre". Desde el Moon Lord, acertar al final es un COUNTERSHOT.
- **Vanilla:** Gemelos (🔵 lente / boca), Destroyer (🔵 cada segmento, 🟠 las sondas), Skeletron
  Prime (🔵 cañón y láser, 🟢 sierra y tenaza), Plantera (🔵 boca, 🟢 ganchos), Golem (🔵 cabeza,
  🟢 puños, 🟡 cuerpo), Duke Fishron (🔵), Emperatriz (🔵 núcleo, 🔴 cabeza), Cultista (🔵 manos;
  **los clones no tienen puntos: el Gunslinger ve cuál es el real**), Moon Lord (🔵 ojos de las
  manos y de la frente, 🟡 núcleo), Queen Slime, King Slime, Queen Bee, Deerclops, Wall of Flesh,
  y los de eventos (Pumpking, Mourning Wood, Ice Queen, Santa-NK1, Everscream, Martian Saucer,
  Betsy).
- **Topes:** ver la tabla de verbos. En Expert y Master no se tocan las ventanas de vanilla (son
  genéricas); las del Prototipo duran menos.

## 8. Visual

Pixel art a 2x, dibujado sobre el enemigo y **solo en la pantalla del Gunslinger**.
- Un **rombo con cuatro marcas** en las esquinas (una mira antigua) en el color del verbo, con su
  forma dentro.
- **Sin saturar:** brillan los 6 más cercanos a tu cursor; el resto son puntos tenues.
- **Al acertar:** el rombo se quiebra en esquirlas, suena un "ting" de vidrio y sale la palabra:
  SHATTERED, INTERRUPTED, CRIPPLED, DISARMED, EXPOSED, RUPTURED, COUNTERSHOT!, POINT BLANK!
- **Cicatriz:** el rombo queda gris y pequeño, y crece hasta volver.
- **Ventanas:** destello, el anillo que se cierra y un clic de martillo de revólver.

## 9. Riesgos que quedan

1. Medir por la línea de la bala (resuelto en la regla 5).
2. Cancelar ataques de vanilla por IA es frágil → por eso un boss de vanilla solo pierde
   proyectiles, nunca su IA. La IA solo se toca en los Prototipos, que son nuestros.
3. Multijugador: el acierto ocurre en el cliente del tirador; el efecto lo aplica el servidor y lo
   reenvía a todos (como el sangrado).
4. Después del Moon Lord vanilla casi no tiene enemigos nuevos: Weak Point III brilla en las
   repeticiones de bosses y en el futuro Prototype Omega.
5. El valor de una interrupción es supervivencia, no daño: la simulación mide Shatter y Expose; lo
   demás se juzga jugando.

## 10. Lo que se rediseñó alrededor de los verbos (hecho el 07-10-2026)

- **La rama Gun:** 19 nodos y el keystone **NO BLIND SPOT** (cada Interrupt y cada COUNTERSHOT
  logrados dejan listo el Dead Eye; en un jefe manda su descanso de 20 s). Los ocho primeros
  conservan sus nombres; TRIGGER DISCIPLINE devuelve sus 5 puntos.
- **Las armaduras:** una escalera en la que cada set es una parte del oficio (no un verbo cada uno:
  los verbos dependen del enemigo): **Duelist** (la vista: puntos un 20 % más grandes y verbos un
  20 % más largos), **Gunslinger Rig** (el ritmo: cicatrices un 35 % más cortas) y **Marshal** (el
  disparo: el disparo llamado pega un 50 % más y su verbo dura un 50 % más).
- **Los accesorios:** la familia del duelo — Recoil Damper → Hot Streak Rig / Dead Eye Regulator →
  Quickdraw Holster → con la Eternal Sight, el **Covenant of the Duel** (rechaza al Covenant of the
  Hunt: los dos llevan la Sight).
- **El arsenal:** 4 pistolas, 4 rifles, 3 escopetas y 4 mangueras, cada una con su firma, entre
  **0.92x y 0.96x** el arma de balas de vanilla de su etapa (`tests/GunDpsSourceSmokeTest.ps1`).
- **POINT BLANK** no empuja (el empuje de un cliente no se sincroniza).

## 11. El balance (`tools/sim_gunslinger_weakpoints.ps1`)

Un jefe con núcleo (Shatter), cabeza (Expose desde Plantera) y una parte que dispara (ventanas y
COUNTERSHOT desde el Moon Lord), los puntos acertados ~45 ticks después de abrirse, cinco etapas
de equipo:

| Reglas | Temprano HM | Tras mecánicos | Tras Plantera | Pelea Moon Lord | Tras Moon Lord |
|---|---|---|---|---|---|
| Tal como se escribieron | +4 % | +2 % | +9 % | +10 % | +18 % |
| **Ahora** (rifle) | **+11 %** | **+16 %** | **+44 %** | **+50 %** | **+94 %** (+33 % con manguera) |
| Referencia: el Arquero | +16 % | +30 % | +33 % | +79 % | +114 % |

Lo que cambió: el **disparo del Dead Eye** (×5, ×6 tras Moon Lord), el descanso nunca menos de 4 s,
y menos recortes de descanso en el equipo — cada segundo menos de la tecla es daño ahora (el Rig ya
no recorta: sus cicatrices son un 35 % más cortas; el Regulator 1 s, no 2; el Holster y el Pacto
2 s, no 3); el Marshal +50 % (no +30 %). Los topes del jefe no se movieron. Las mangueras ganan
menos con una sola bala decisiva: las armas precisas son las de la clase.
