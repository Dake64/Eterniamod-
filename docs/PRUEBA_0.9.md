# Prueba de la 0.9 dentro del juego

Preparada el 2026-12-04. El `.tmod` ya está armado con el código de hoy
(`Mods\ETERNIA.tmod`: **ETERNIA 0.9, tModLoader 2026.10.3.1**). No hace falta compilar nada.

**Cómo usar esta lista:** haz las pruebas en orden. En cada paso dice **qué hacer** y **qué debes
ver**. Si algo no se ve como dice, anota el número del paso y sigue con la siguiente prueba.
**Si el juego muestra un error o se cierra, no pasa nada: dímelo y yo leo el `client.log`.**

Tiempo total: unos 45 minutos (la prueba 5 es la más larga), más 10 de la prueba 6 y otros 10
de la prueba 7, las dos opcionales.

---

## Prueba 1: que el mod cargue (5 min)

1. Abre **tModLoader** desde Steam.
2. Ve a **Workshop → Manage Mods** (Gestionar mods).
   - **Debes ver:** Eternia activado y con versión **0.9**. Si dice 0.8, para y dímelo (sería la
     copia del Workshop en lugar de la nueva).
3. Si pide recargar los mods, acepta.
   - **Debes ver:** vuelve al menú sin ninguna ventana de error.

## Prueba 2: personaje nuevo (10 min)

1. Crea un **personaje nuevo** (clásico) y un **mundo nuevo pequeño**. Entra.
   - **Debes ver:** debajo de la barra de EXP, la lista grande **FIRST STEPS**, con tus teclas
     reales. Y el **Eterno** aparece a tu lado (sale solo cuando no tienes ningún Alma).
2. Habla con el Eterno → botón **Empty Soul**. Conviértela en tu inventario en **Ranger Soul** y
   **equípala** en un hueco de accesorio.
   - **Debes ver:** la lista FIRST STEPS **desaparece**. La barra de EXP muestra **nivel 1**.
3. Habla otra vez con el Eterno → botón **Read my soul**.
   - **Debes ver** en el chat: *"This world lets your soul grow to level 10. Every boss it has not
     yet beaten raises the limit; King Slime is the next."* (puede decir otro jefe si el mundo ya
     mató alguno).
4. Mata unos cuantos enemigos.
   - **Debes ver:** la barra de EXP se llena poco a poco.
5. **El arma en la espalda** (arreglado hoy: antes se dibujaba, pero invisible). Selecciona el
   **Pico de cobre** y quédate quieto; luego camina hacia los dos lados.
   - **Debes ver:** el pico **cruzado en tu espalda**, con el mango sobre el hombro, que se mueve
     contigo y se voltea cuando giras. Al **usarlo**, desaparece de la espalda (está en tu mano) y
     vuelve al soltarlo. En una cueva oscura se ve oscuro, igual que tu personaje.
   - **No debe salir** en la espalda: una antorcha, un bloque, una poción ni un yoyo.

## Prueba 3: el tope de nivel y LIMIT BROKEN (10 min)

Usa un **personaje fuerte que ya tengas** (de la 0.8, nivel 12 o más) en un **mundo nuevo**. Ese
mundo empieza con tope 10. Tu personaje **conserva su nivel**: el tope solo frena que siga subiendo.

1. Entra al mundo nuevo con ese personaje.
   - **Debes ver:** la barra de EXP llena, con **"Level X   LEVEL CAP"**, y debajo qué jefe sube el
     tope (King Slime).
2. Invoca y mata al **Rey Slime** (con una Corona de Slime).
   - **Debes ver, sobre tu personaje:** un **candado dorado con el 10** que tiembla cada vez más y
     **se rompe** (la argolla sale volando, el candado se parte, saltan trozos, un anillo de luz).
     Luego el número sube contando: **LEVEL CAP 10 → 12**. La pantalla destella y la cámara da un
     golpe pequeño. La barra de EXP brilla y una luz la cruza dos veces. Un cartel lo dice con
     palabras. Suena una cerradura que cede y vidrio que se rompe.
3. Mata al **Ojo de Cthulhu** (Ojo de aspecto sospechoso).
   - **Debes ver:** otro candado, ahora **12 → 15**, un poco más fuerte que el primero.
4. Habla con el Eterno → **Read my soul**.
   - **Debes ver** que el texto ya nombra al siguiente jefe de la lista.

## Prueba 4: el Despertar espera al nivel 20 (5 min, si tienes un mundo en hardmode)

1. Entra con el **personaje nuevo de la prueba 2** (nivel bajo, con su Ranger Soul) en un mundo
   que **ya esté en hardmode**.
2. Habla con el Eterno.
   - **Debes ver:** *"The Wall has fallen, ..., but your soul is too young to awaken. At level 20
     it will."* Y el personaje **no** ha despertado ninguna subclase.

## Prueba 5: el Gunslinger (15-20 min, mundo en hardmode)

Necesitas un Ranger que haya despertado como Gunslinger. La forma más rápida:

- **Si tienes un personaje que era Gunner en la 0.8:** entra con él. **Debe** aparecer como
  **Gunslinger** (las partidas de Gunner se convierten solas).
- Si no: un Ranger de **nivel 20 o más**, con la **rama Gun** como la más alta del árbol, que mate
  al **Muro de Carne**. Al despertar debe recibir la **Training Pistol** y **250 balas de mosquete**.

1. **Primero:** `Esc → Controles` → busca **"Class Skill"** y ponle la **Q** si está vacía.
2. Mira encima de tu cabeza.
   - **Debes ver:** **seis balas**, **WEAK POINT I** y **DEAD EYE READY x5**.
3. Acércate a enemigos.
   - **Debes ver:** **rombos de colores** sobre algunos (solo tú los ves); los seis más cercanos a
     tu cursor brillan, el resto se ven tenues.
4. Dispara a un rombo.
   - **Debes ver:** un "ting" de vidrio, la **palabra del verbo** (SHATTER, INTERRUPT, CRIPPLE,
     DISARM o RUPTURE) y un golpe crítico. Ese punto queda **gris y pequeño** unos 6 segundos y
     luego vuelve.
5. Pon el cursor cerca de un rombo y pulsa **Q**.
   - **Debes ver:** **SHOT CALLED**. Tu siguiente disparo **vuela solo** al punto y pega
     **cinco veces más**. Después la tecla descansa unos 10 segundos (las balas se recargan).
6. Pulsa **Q** sin ningún rombo cerca.
   - **Debes ver:** **NO WEAK POINT**, y no gasta nada.
7. Mira 2 o 3 armas del arsenal en el inventario y en la mano (por ejemplo **Mythril Ripper**,
   **Chatterbox**, **Hellfire Repeater**; sus recetas están en `docs/gunslinger-guide.md`, §10).
   - **Debes ver:** sus dibujos nuevos, del tamaño de un arma de vanilla, que se ven bien en la
     mano y en la espalda. Con la Mythril Ripper, los rombos se ven **más grandes**.
8. Si tienes a mano un **Railgun Prototype**, una **Nullsteel Reaver** o un **Command Chip**, mira
   su icono (opcional): retocados hoy (bobinas y patas pegadas; la espada ya no es una mancha negra).

## Prueba 6: los dibujos nuevos de látigos y otros (5-10 min, opcional)

Redibujados el 2026-12-05. Usa el **personaje nuevo de la prueba 2**.

1. En una **mesa de trabajo**, fabrica el **Training Whip** (10 de madera). Si puedes, también el
   **Leather Lash** (8 de cuero y 6 lingotes de hierro, en un yunque).
   - **Debes ver en el inventario:** un **mango** abajo a la izquierda y un **cordón en S** que
     sube y se enrosca arriba, como el Leather Whip de vanilla. Ya **no** debe parecer una lupa.
2. **Azota** con cada uno, mirando a los dos lados.
   - **Debes ver:** la cuerda **trenzada** (rayitas de otro tono a lo largo) y la punta pegada al
     final, sin píxeles sueltos. El mango sale de tu mano y no parpadea entre cuadros. (Los
     látigos no van en la espalda: como en vanilla, solo se ven al azotar.)
3. Solo si ya los tienes (no hace falta buscarlos):
   - **Ursine Totem** (el oso del Beast Tamer): al correr, las **garras** solo salen bajo la pata
     que pisa el suelo.
   - El set **Carnifex** puesto: gris oscuro con rojo, y se distingue el cuerpo de su contorno.
   - **Resonant Crossbow** (Virtuoso), **Revenite Scepter** o **Nightfall Barrier**: la ballesta
     ya parece ballesta, el cetro tiene un brillo en la gema y el escudo es un eclipse con corona.

## Prueba 7: los proyectiles animados y el Eterno (10 min, opcional)

Animados el 2026-12-05: veinte proyectiles cambian de dibujo mientras vuelan, casi todos dejan
una estela y sueltan chispas al acabar. Usa el **personaje nuevo de la prueba 2**.

1. En una **mesa de trabajo**, fabrica la **Apprentice Wand** (10 de madera) y dispara a una
   pared y a un enemigo, de día y en una cueva oscura.
   - **Debes ver:** la bola de fuego con la **cola moviéndose**, una **estela** corta de copias
     que se desvanecen detrás, y **chispas naranjas** donde choca. La bola choca con la **cabeza**:
     no se mete media baldosa dentro de la pared antes de explotar.
2. Solo si ya los tienes (no hace falta buscarlos):
   - **Bonewarden Sabre:** al golpear, el hueso **sale del suelo** en dos pasos, se queda y se
     **agrieta** al final.
   - **Thornrender:** las semillas **brotan** creciendo (con hojitas), sus **espinas entran y
     salen** despacio y se **desvanecen** al acabar. Se ven bien sobre tierra oscura.
   - **Molten Gutripper:** las brasas **parpadean** y se **apagan** poco a poco.
   - **Doom Orb:** el orbe **late** como un corazón mientras gira. **Boundless Orb:** la
     singularidad se **hincha y se aclara** justo antes de estallar (sin parpadeos rápidos).
   - Arcos del Arquero (**Celestial Horizon**, **Eternal Horizon**, **Dragonbone Bow**): la
     estrella **titila**, el dragón **abre y cierra la mandíbula** y deja una estela de fantasma.
3. Si invocas a **Prototype-01**: en la fase 2, sus drones **laten rápido** mientras se preparan
   y más lento al perseguirte; las bolas de plasma y el tajo de energía dejan estela, y el tajo se
   ve **sobre la zona que golpea** (no corrido hacia un lado).
4. **El Eterno** (redibujado el 2026-12-05 como un ser sin forma): míralo parado, caminando,
   sentado en una silla y, si hay enemigos cerca, lanzando su luz. Hazlo de día y de noche.
   - **Debes ver:**
     - una capucha honda con un **vacío** por cara y **dos luces** quietas dentro;
     - ningún cuerpo: ni brazos ni piernas; debajo solo **humo** que termina en una cola y se
       deshace antes del suelo (**flota a propósito**);
     - al caminar, los bordes **ondulan**, la cola da latigazos y suben **motitas** de luz;
     - un **zarcillo de sombra** sostiene el farol con el alma blanca, que se mece y es lo único
       que lo ilumina;
     - los mismos colores de siempre: violetas oscuros, la correa de cuero y la luz lila.
   - **Revisa también:**
     - sentado, la cola se curva hacia delante sobre la silla;
     - de noche o en una cueva se distingue, aunque sea oscuro;
     - en el mapa y en la ventana de casas, su icono es la capucha con el vacío y las dos luces;
     - si hay una fiesta, el gorro queda sobre la capucha.
   - Parado no se mueve: así funcionan todos los NPC del pueblo (usan un solo dibujo quietos).

---

## Al terminar

Dime cómo fue, por ejemplo: "todo bien", o "la prueba 3, paso 2: el candado no se rompió". Con
eso yo:

- leo el `client.log` para buscar errores aunque no hayas visto ninguno;
- arreglo lo que falle;
- si todo está bien, marco estas pruebas como hechas en `PENDIENTES_Y_RIESGOS.md` y preparamos la
  publicación de la 0.9.

**Queda para otro día:** la prueba de multijugador con dos clientes (lista en
`roadmap-known-issues.md`).
