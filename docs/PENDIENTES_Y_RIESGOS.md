# Pendientes y riesgos

Aquí van los bugs, las dudas y lo que falta probar. Cuando algo se resuelve, se marca
**RESUELTO (fecha)** y se deja una línea de cómo; no se borra. El historial anterior (julio a
octubre) está en `roadmap-known-issues.md`.

Prioridad: **P1** = antes de publicar · **P2** = pronto · **P3** = cuando haya tiempo.

## Pruebas que faltan (dentro del juego)

**El atajo:** `/eternia kit <subclase> <jefe>` en un personaje y un mundo llamados "Kit" (`comando-de-prueba.md`, con una vuelta que cubre casi todo).

- **P1 · Las lecciones del Beastkeeper (D-104), sin mirar en el juego (2026-12-30).** Mirar: un Demon Eye sin aprender muere aunque lleves su comida; 2 Lens encienden
  HAND OVER en su página, se gastan y salen los tres pasos; el siguiente Demon Eye cae rendido; un personaje con criaturas en el Establo las tiene aprendidas; las piezas
  nuevas caen y se ven bien en la bolsa y en el suelo; y si se hace pesado (las cantidades están en `BeastLessons.cs`). En dos jugadores: que la pieza le caiga al
  Invocador que la necesita aunque el golpe final sea del otro.
- **P1 · El Beastkeeper y su Field Guide (D-103), sin mirar en el juego (2026-12-30).** Mirar: `/eternia cocinero` lo trae; que ande, hable y no se vea
  cortado; su cabeza en el mapa y en el menú de casas; que "Field Guide" cierre la charla y abra el libro; que una sombra se vuelva dibujo al ver a esa
  criatura; la tienda. Aparte, que llegue solo a una casa libre con un Invocador en el mundo. En dos jugadores: que llegue aunque el Invocador sea el otro.
- **P3 · La hoja del Eterno llama "sentado" al cuadro 16 y "hablando" a los 17-20**, pero en Terraria son el 18 y el 19 (medido con el Mercader al dibujar al
  Beastkeeper, 2026-12-30). Como no tiene cuerpo casi no se nota; arreglarlo si algún día se redibuja.
- **P1 · El medidor de daño nuevo (D-102), sin mirar en el juego (2026-12-28).** Mirar: que salga la cara del jefe y la cabeza de tu personaje, que la
  gráfica suba y baje con tus golpes, que entre y salga por el lado, y que no tape nada abajo a la derecha con tu escala de interfaz. En dos jugadores:
  la corona, las barras y que las filas cambien de sitio al adelantarse.
- **P2 · El comando de prueba (D-101), sin escribirlo en el juego (2026-12-27).** Mirar: que salga en el chat con un personaje "Kit", que con otro
  nombre solo avise, y que `/eternia jefe` traiga a Skeletron, la Queen Slime, Plantera y el Cultist. La copia del Workshop no debe tenerlo.

- **P1 · Las criaturas suben de nivel con cualquier Invocador (D-100), sin mirar en el juego (2026-12-27).** Mirar: con un Invocador sin subclase,
  la barra del Establo sube al pelear y sale "Slime: level 2!"; con otra Alma no sube. Medido en el banco: tras 15 s contra un enemigo, las tres del nivel 1 al 2.
- **P1 · Las invocaciones a pie (D-098) y las Winged Terraspark Boots (D-099), sin mirar en el juego (2026-12-27).** Mirar:
  - con muchos Phantom Lancers: camina en llano (una fila por el suelo), sube una cuesta, salta un hueco, date la vuelta (te dejan pasar),
    vuela muy alto (te siguen por el aire) y aterriza (vuelven al suelo); parado, pasean a los dos lados;
  - en un túnel, sobre plataformas, sobre agua y en un puente con vacío debajo: que no se hundan ni tiemblen;
  - que sigan peleando igual (jinetes, soldados y gólems golpean en el banco);
  - las Terraspark con alas: hazlas con dos pares distintos (el primero vuelve a la bolsa); míralas puestas, en el hueco de vanidad y teñidas;
    guarda, sal y vuelve a entrar. En dos jugadores, que el otro vea tus alas al cambiarlas.
- **P1 · Doce accesorios, nueve alas y armas de Terraria en las recetas (D-094 a D-096), sin mirar en el juego (2026-12-27).** Mirar:
  - las alas puestas, de pie, volando, planeando y mirando a los dos lados, con y sin armadura; la luz de Meteorfall, Starwritten y Windreader;
  - Guerrero: en el aire, Abajo sin Saltar: cae rápido y al aterrizar rompe el suelo. Ranger: Saltar y Abajo a la vez: se queda quieto. Mago:
    sigue con Saltar cuando se acaba el vuelo: baja el maná. Invocador: con más invocaciones vuela más;
  - que el picado no estorbe a quien usa Abajo para atravesar plataformas (solo empieza si ya está cayendo);
  - los accesorios: el brillo al matar (Inkwell), el anillo azul al quedarse quieto (Lantern), la estrella (Astrolabe), el salto (Compass), el
    aro rosa (Bell, Choirstone). Si suenan demasiado, se bajan en `ClassLinePlayer`;
  - en la guía de fabricación, que las 59 armas pidan la de Terraria con su nombre. Falta en dos jugadores.
- **P2 · Cuánto vale una línea de clase frente a la familia de la subclase.** Medidas solas, no juntas con el equipo entero. La
  más fuerte es el Astrolabe (+34 % si el Mago está quieto): la primera a bajar si se nota. Si alguien deja su
  familia por la línea, bajar la línea.
- **P1 · Tus invocaciones rinden lo que podrías domar (D-093), sin mirar en el juego (2026-12-27).** Mirar:
  - de noche, con invocaciones y sin látigo: el primer Demon Eye cae y se queda ahí 30 s; los demás mueren. Domado uno, sin comida mueren todos;
  - con su comida en la bolsa caen todos: que no estorbe al cazar. Si molesta, se deja caer solo a la primera de cada especie;
  - una rendida no despista a las invocaciones, que siguen con otra cosa. Un Invocador que no quiera domar pierde poco: una criatura por especie;
  - en dos jugadores (nunca probado): cae para quien la hirió con sus invocaciones, y las del otro tampoco la tocan en el suelo.
- **P1 · Las invocaciones con vida propia (D-092), sin mirar en el juego (2026-12-27).** Mirar:
  - quédate parado un segundo, con pocas y con muchas, de varias clases: se reparten, no paran quietas todas a la vez y no se ponen encima;
  - acércate a una (se aparta), aléjate (vuelven a la fila), ponte en una casa, en una cueva baja y en una plataforma;
  - si te distraen o van demasiado lejos o deprisa, se baja por clase en su `SummonHabit` (`Far`, `Pace`, `Least`/`Most`);
  - en una cueva baja no tienen por dónde cruzar y se quedan todas a un lado, algo juntas. Falta en dos jugadores: cada pantalla las mueve por
    su cuenta y puede haber pequeñas diferencias de sitio hasta que pelean.
- **P1 · Las invocaciones te siguen y ocupan según su tamaño (D-091), sin mirar en el juego (2026-12-27).** Mirar:
  - con 3 y con 10 invocaciones: andar, correr, parar, girarte, saltar, subir una cuesta y un túnel estrecho. Van detrás de ti, se juntan al
    parar y no se ponen encima; al darte la vuelta las cruzas un momento;
  - cada bastón, kit y criatura dice cuántos huecos ocupa, y ARMY sube eso. Con 6 huecos: 3 Omega, o 2 Hydras;
  - que una invocación grande no se sienta floja por ser menos: por hueco pega lo mismo;
  - la líder en PRIMAL FORM (x1,8) se nota. Falta en dos jugadores: las filas de los dos no se mezclan.
- **P1 · Las cinco bestias grandes (D-090), sin mirar en el juego (2026-12-26).** Vistas en imágenes y probadas en el motor. Mirar, en
  hardmode: que el aviso se vea con tiempo de apartarse; que la Mantícora y la Hidra no se atasquen en terreno real (cuevas de la jungla,
  dunas); que la domada pequeña se lea y no estorbe; que la PRIMAL FORM, ahora del tamaño salvaje, no tape la pantalla (la Hidra y el Dragón,
  y la manada entera tras Moon Lord). Falta en dos jugadores: los actos van en `NPC.ai`, y cada pantalla mueve y dibuja.
- **P2 · "Pocas y grandes" (parte de la propuesta de las bestias). RESUELTO (2026-12-27):** el dueño lo pidió; hecho en D-091, con la forma a
  x1,8 y x1,4. Lo que se había simulado: Griffin, Manticore y Phoenix a 2 huecos con
  el doble de daño, Hydra y Star Dragon a 3 con vez y media. Como la PRIMAL FORM transforma por número, la Q valdría más tras Plantera (de +51 %
  a +72 %, bajando además la forma a x1,7 y x1,6). Sin tocar hasta que lo decida.
- **P3 · `gen_poster.ps1` dibuja mal los accesorios animados** (sale la tira entera de cuadros). El póster de la 0.12 ya sale de
  `gen_guides.js news`; arreglar solo si se vuelve a usar el viejo.
- **P1 · Domar: toda bestia cae (D-089), sin mirar en el juego (2026-12-26).** Con un Invocador, de noche, un Demon Eye: látigo hasta dejarlo
  con poca vida. Debe caer y quedarse quieto, con su barra. Con carne o pescado en la bolsa pone "feed" y no muere aunque le sigas pegando;
  sin ellos pone "bring" y sí puede morir. Repetir con un murciélago y un slime, y con invocaciones fuera. Falta en dos jugadores.
- **P1 · Los látigos más finos y largos (D-088), sin mirar en el juego (2026-12-26).** Que se lean bien en movimiento, y que el alcance de los
  de hardmode (Savage, Alpha, Legion, Omega) no se sienta excesivo.
- **P1 · Los huecos de invocación (D-087), sin mirar en el juego (2026-12-26).** Mirar, con un Invocador:
  - con el Warlord's Banner (o el Wildheart Mantle, o el Assembly Core) puesto, clic derecho al Soul of the Pack: se cambian, no se suman. Lo
    mismo con el Necromantic Scroll y el Papyrus Scarab. El Pygmy Necklace sí se suma;
  - el set Packmaster completo da 2 huecos (antes 3), y pasar a Herald, Wildstalker o Salvager ya no quita ninguno;
  - un Tech Summoner recién ascendido conserva el hueco que tenía de Invocador;
  - un personaje que ya llevara dos juntos los conserva hasta que se quite uno: el juego solo lo mira al ponérselos.
- **P2 · El Invocador sigue por encima de las demás subclases, según las simulaciones.** Con la Q bien usada tras Moon Lord, 24 638 de daño por
  segundo; el Archer 10 682 y el Energy Gunner entre 8 386 y 9 777 (simulaciones distintas: orienta, no es exacto). Sin la Q, 12 432. No son
  los huecos: es la Ascensión del tercer nivel (+98 %; en las etapas anteriores, entre +17 y +52 %). **Decide el dueño** si se baja, después de jugarlo.
- **P1 · Los medidores y las aperturas de las subclases (D-086), sin mirar en el juego (2026-12-26).** Vistos solo en imágenes. Mirar:
  - el medidor a la izquierda del personaje: se lee a tu escala de interfaz, no tapa nada, y pasa a la derecha en el borde del mundo;
  - llenarlo, tenerlo listo (halo) y usar la Q: la apertura sale detrás del personaje y se va en menos de un segundo. La corona de la
    Ascensión se queda puesta hasta que acaba;
  - Advanced Summoner: ya no salen dos barras de COMMAND, una encima de otra. **RESUELTO (2026-12-26)** en el código;
  - un Swordsman con puños: la gota a la izquierda y el puño a la derecha; un Guardian con puños, el escudo a la izquierda y el puño igual;
  - Guardian: el escudo se llena de abajo arriba y salta cuando un golpe te da Guard; lleno, BASTION READY; plantado, dorado. Infinity Mage:
    la gota se llena de maná y late al desbordar. Cursed Mage: el frasco sube, avisa del colapso en rojo y el tubo de al lado es la energía;
  - con dos jugadores: cada uno ve la apertura del otro, y los efectos de pantalla solo en la suya.
- **P2 · Las guías hablan de "la barra sobre tu cabeza".** Las once de D-086, en español y en inglés. Se cambian con la versión que lo lleve.
- **P1 · El campamento de las invocaciones. REEMPLAZADO (2026-12-27)** por la fila que te sigue (D-091). Era: ya no se ponen encima: esperan a los dos lados, a 48 píxeles
  de aire o más. Medido en el motor (`engine-bench`, modos `rest`, `restturn` y `resthill`), no visto. Mirar: 3 y 10 invocaciones quietas, andar,
  girarse, un túnel estrecho (ahí atraviesan la pared, como antes) y las bestias domadas. Las de la Necromancer (sin terminar) siguen igual.
- **P1 · La cortina bajo los látigos, arreglada y sin mirar (2026-12-26).** El dueño la vio jugando la 0.12: una franja marrón enorme colgaba
  del látigo. La tenían los 19 látigos y la onda de choque de los Prototipos. **La 0.12 subida la lleva**: el arreglo va en la siguiente.
  Mirar: agitar dos o tres látigos; se ve el látigo con un cordón fino y nada debajo.
- **P1 · Las invocaciones y los látigos arreglados (D-084), sin jugar (2026-12-26).** Con el personaje `invocador`:
  - **Wisp Lantern y Spirit Banner:** clic izquierdo; las criaturas se quedan, te siguen y pelean. Llamar varias hasta llenar los huecos.
  - **Omega Lash sin subclase:** no se agita y sale "Needs the Tech Summoner" sobre ti; su descripción también lo dice.
  - **Training Whip y Leather Lash:** golpean con el botón apretado y con clics sueltos. Clic derecho del Leather Lash: el lazo.
  - **Molten Lash** con el botón apretado: lejos de todo, latigazos; con un enemigo cerca, el anillo de fuego.
  - **Con un Tech Summoner:** un dron de cada, y tres o más Omega con clic derecho (la nave). **Con un Beast Tamer:** domar un Slime y
    llamarlo con el silbato: le cae encima al enemigo.
  - **Con dos jugadores:** cada uno ve las invocaciones del otro.
- **P1 · Las recetas que parten de lo anterior (D-083), sin jugar (2026-12-26).** La tabla entera: `recetas-linajes.md`.
  - En un yunque con una Training Blade y 8 Iron Bar: sale la Serrated Iron Blade y la vieja se gasta.
  - El Guía, con un arma en su hueco, enseña en qué se convierte.
  - ¿Alguna te parece cara, barata o rara? Decir cuál. ¿Duele perder un arma con buena rareza? (ver "Decisiones que esperan").
- **P1 · Los minerales dibujados otra vez (D-082), sin jugar (2026-12-25).** Un mundo que ya tenga vetas sirve: se ven con el dibujo
  nuevo sin crear otro.
  - **Antes del Muro:** Soulstone (bajo tierra, pico 40), Animite (cavernas, pico 55), Revenite (cavernas hondas, pico 65).
    **Después:** Wraithite (cavernas, pico 100), Aetherium (hondo, pico 150), Nullsteel (junto al Inframundo, pico 200).
  - **La veta:** ¿tiene contorno contra piedra y aire, y se mezcla con la tierra? ¿Se ve algún agujero en medio? Picar un bloque
    del centro: los de alrededor cambian de borde.
  - **El color:** ¿alguno llama demasiado la atención o cansa la vista? (Revenite es el más movido.) Decir cuál.
  - **Al picar:** el polvo es del color del metal. **En el mapa:** cada veta tiene su color.
  - **En la barra rápida:** las seis menas y los seis lingotes se distinguen a tamaño normal. También Soul Alloy, Energy Crystal
    y Energetic Fragment.
  - **Colocar una mena** en la pared de una casa y junto a otros bloques.
- **P1 · Las rarezas y la llegada de un jefe raro (D-081), sin jugar (2026-12-25).** La rareza sale al azar: invocar varias veces un
  jefe fácil (King Slime, Eye of Cthulhu) hasta ver varias. Rare sale 1 de cada 5; Nightmare, 1 de cada 200.
  - **La escena:** ¿se ve la pelea debajo? ¿Dura mucho, poco o bien? ¿El sonido cae a la vez que el nombre?
  - **Nightmare:** la oscuridad se retira enseguida tras el nombre. Si molesta para esquivar, decirlo.
  - **Prototype-01 raro:** un solo nombre en pantalla (el de la rareza), a la vez que su entrada. No dos.
  - **Gemelos y Señor de la Luna:** un solo cartel, el del más raro.
  - **Aura:** pegada al cuerpo al andar, girar y saltar; también en el bestiario (ahí NO debe salir) y en los gusanos (solo la cabeza).
  - **Armas en el suelo** y su nombre en la descripción. **Tirones:** mirar los FPS con muchos enemigos raros o un jefe Legendary.
  - **Otra escala de interfaz** y una ventana pequeña: el cartel cabe entero.
  - **Con dos jugadores:** los dos ven la misma rareza; quien está lejos no ve el cartel.
- **P1 · Las 48 armaduras, segunda vuelta (D-080), sin jugar (2026-12-25).** Con un personaje de prueba y los sets a mano:
  - **De pie, andando, saltando, golpeando y con las dos direcciones:** nada se separa del cuerpo; lo de la espalda se mueve.
  - **Con alas o una capa de accesorio puestas:** ¿lo de la espalda de la armadura estorba o desaparece? (47 sets lo llevan; antes, 11).
  - **De noche o en una cueva:** solo brilla lo que es luz (visores, llamas, cristales), sin manchas del dibujo de antes.
  - **Con tinte** en casco, peto y grebas. **En el inventario:** se reconoce cada casco a tamaño normal.
  - **Cara y pelo:** en los sombreros y diademas se ve el pelo del personaje y no lo tapa el ala.
  - Lo que diga "demasiado grande" o "no se entiende": decir el nombre del set y qué parte.
- **P1 · El Prototype-02 completo (D-097), sin jugar (2026-12-27).** Un mundo en hardmode con el Awakened Soul Core y equipo de después de los
  mecánicos:
  - **La entrada:** cuatro fuegos caen y giran, se enciende el halo y el cuerpo se abre par por par. No hace daño.
  - **Fase 1:** un Alma a la vez. ¿Se ve cuál ataca por el color y por el fuego de arriba del halo? ¿Los avisos dan tiempo?
  - **Fase 2 (70 %):** dos a la vez. **Es el riesgo mayor:** pega lo mismo por golpe que antes, pero llegan dos cosas juntas. ¿Difícil o injusto?
  - **Fase 3 (35 %):** la Concordia, con las cuatro. ¿Se puede salir vivo sin saberla de memoria?
  - **El descanso:** baja cerca de ti con el halo apagado y sin defensa. ¿Llega una espada al cuerpo? ¿Dura bien?
  - **Que quepa:** mide unos 600 px de alto; con el zoom y la resolución del dueño, ¿se ven a la vez él y tú?
  - **La muerte, su cabeza en el mapa, el Códice** (se le ve la cara y la corona) **y el botín** con las cuatro gemas.
  - **Tirones:** ocho brazos, cuatro telas y el látigo se calculan cada tick.
  - **Con dos jugadores:** los dos ven el mismo ataque, la misma línea de aviso y el mismo golpe.
- **P1 · Prototype-01, segunda vuelta (D-079), sin jugar (2026-12-25).** Un mundo con el Corrupted Soul Core; se usa una vez por
  cada Alma (Guerrero, Mago, Tirador, Invocador) y otra sin Alma. Mirar en cada una:
  - **El cuerpo:** se inclina y coge impulso con cada golpe, mira hacia ti al cambiar de lado, y ninguna pieza se separa. Su
    cabeza en el mapa y en la barra es la suya.
  - **El ritmo:** ataca en series y después sus cadenas bajan y lo cuelgan con el núcleo al aire: ahí se le pega más (defensa 0).
    ¿El descanso es largo, corto o justo? ¿Se aprende el orden?
  - **Fase 2** (70 % de vida): Péndulo (sin Alma), espada lanzada, espejo, voltereta con flechas plantadas, garfio.
  - **Fase 3** (35 %): Caída libre (sin Alma), la corte de espadas, la esfera, la larga noche, la jaula. Que cada aviso dé tiempo.
  - **La jaula:** las dos costillas blancas son la salida, y se cabe por ellas. **La larga noche:** se ven las líneas en la oscuridad.
  - **El espejo:** solo uno recibe daño. **La muerte:** el fuego sube por el cuerpo nuevo entero.
  - **Códice:** el jefe sale con el cuerpo de tu Alma, sin cortarse la cabeza.
  - **Con dos jugadores:** los dos ven la misma postura y el mismo ataque a la vez.
- **P1 · Los 7 estandartes, los 7 drones y el silbato (2026-12-25, D-077 y D-078), sin jugar** (vistos en el banco).
  - **Advanced Summoner:** Wisp Lantern (8 fuegos; mantener el clic derecho y soltar), Spirit Banner (que los escudos
    paren disparos y que no estorben en cuestas), Construct Core (que caiga bien en terreno desigual y sobre enemigos que
    vuelan), Fusion Matrix (un enemigo pequeño, uno grande y un jefe), Sentinel Beacon (dos y tres: el anillo con gente
    dentro), Phantom Reliquary (carga con clic derecho; **ojo:** decir si cargan de lado a lado en cuevas), Singularity
    Core (que salga de la sombra también sin suelo cerca).
  - **Tech Summoner:** Scout (con otros drones: sus disparos se curvan), Repeater (pasadas), Tesla (uno solo, dos, y con el
    kit en la mano mover la cerca), Plasma (bombas en fila), Rail (que se quede detrás de ti), Missile (tres a la vez),
    Omega (con menos de tres y con tres; la nave seis segundos y su descanso).
  - **Beast Tamer:** Tamer's Whistle: toque corto llama; largo trae la manada y tres segundos nadie la daña; clic derecho
    abre el Establo como antes.
  - **En multijugador:** que la formación, la cerca y la nave se vean igual en las dos pantallas y que los escudos paren
    disparos una sola vez.
- **P1 · Los 19 látigos (2026-12-25, D-077 y D-078), sin jugar** (vistos en el banco). Con un Invocador.
  - **Antes del Muro (cualquier Invocador):** Training Whip (dar justo con la punta), Leather Lash (clic derecho a un
    enemigo pequeño y a uno grande; y que siga sirviendo para domar), Thorn Lash (clic derecho y ver las púas en el
    suelo), Bloodfang Whip (pegar a varios en fila), Molten Lash (mantener y soltar), Revenite Lash (con una invocación
    fuera: vuela por el cordón y vuelve a lo suyo).
  - **Beast Tamer:** Beast Whip (restallar por encima de tus criaturas), Beastcaller Whip (arriba, al frente y abajo;
    **ojo:** decir si es fácil dar la orden que quieres), Feral Lash, Savage Lash (mantener sobre un enemigo; que lo
    suelte si te alejas), Wildmend Lash (criaturas heridas sobre una flor; pegar a la flor), Alpha's Lash (tercer golpe).
  - **Advanced Summoner:** Fusion Whip (dos invocaciones distintas sobre el marcado), Fusion Lash (cinco golpes y clic
    derecho), Legion Lash (cuarto golpe). Que nada de eso llene la barra de Command: eso lo hacen las invocaciones.
  - **Tech Summoner:** Tech Whip (con chatarra en el suelo), Circuit Lash (con drones y sin ellos), Omega Lash (mantener
    el clic derecho y dibujar; **ojo:** decir si la ruta es larga o corta).
  - **Cualquiera:** Nullsteel Lash a través de una pared.
  - **En multijugador:** que el lazo, la enredadera del Savage y los saltos de las criaturas se vean igual en las dos
    pantallas, que la ruta del Omega llegue completa, y las flores y los abrojos de otro jugador.
- **P2 · Dos látigos pegan menos que en la 0.11 (2026-12-25):** Bloodfang Whip 31 → 25 y Fusion Lash 52 → 38. Con su gesto
  llegaban a 1,72 veces (los dos) la vanilla de su etapa; el tope es 1,7 (D-025). Con el gesto quedan en 1,39 y 1,25.
- **P1 · Las 22 armas de energía (2026-12-25, D-077 y D-078), sin jugar** (vistas en el banco). Con un Ranger que sea
  Energy Gunner.
  - **Inicio de hardmode:** Energy Sidearm (al oír el PING, soltar y disparar cuando el cargador cae en la mano; **ojo:**
    decir si el ritmo es difícil), Laser Rifle (el tercer tiro, con el cursor en el suelo), Beam Pistol (pegado a un
    enemigo: sable), Pulse SMG (llenar la caldera y clic derecho; también con el arma bloqueada por calor), Plasma
    Carbine (diez gotas en el mismo enemigo), Railgun Mk II (clavar varillas y clic derecho con enemigos en medio).
  - **Tras los mecánicos:** Plasma Shotgun (disparar a los proyectiles enemigos), Tesla Cannon, Ion Rifle (ocho aciertos y
    clic derecho), Photon Blaster (mantener; soltar en cada luz), Hyper Beam (mantener el clic derecho), Pulse Accelerator
    (clic derecho con la aguja en el verde; **ojo:** decir si se ve bien el reloj), Quantum Rifle (disparar y clic derecho;
    nunca debe dejarte dentro de un muro), Arc Cannon (mantener sobre un grupo).
  - **Tras Plantera:** Fusion Rifle (mantener), Neutron Launcher (clic derecho y seguir disparando a la estrella), Nova
    Cannon (dejar crecer el sol y dispararle).
  - **Tras el Señor de la Luna:** Antimatter Cannon (los dos clics, que se junten), Celestial Beam (prisma y disparar a
    través), Eternia Reactor Cannon (cinco tiros seguidos), Singularity Rifle (con un jefe que dispare), Stellar Railgun.
  - **Con la Descarga (Q):** que el calor suba igual con el clic derecho y que la Descarga siga funcionando.
  - **En multijugador:** que los disparos enemigos borrados desaparezcan en las dos pantallas, que los enemigos girando
    en la estrella se vean igual, y las puertas, el prisma, el sol y el agujero de otro jugador.
- **P1 · Los 9 prototipos del laboratorio (2026-12-24, D-077 y D-078), sin jugar** (vistos en el banco). Con cualquier
  Ranger y balas, antes del Muro.
  - **Coil Pistol**: clic derecho hacia arriba y disparar a la moneda; luego con dos y tres. **Ojo:** decir si es
    difícil darle.
  - **Spark Carbine**: correr hasta llenarla y disparar a dos enemigos juntos; llena, clic derecho.
  - **Electromagnetic Rifle**: disparar a un enemigo, clic derecho, disparar a otro. Que se arrastren y choquen.
  - **Tesla Repeater**: dejar una bobina en una esquina y disparar cerca de ella, con el enemigo detrás del muro.
  - **Pulse Launcher**: llenar un paso de cargas y clic derecho cuando pase alguien.
  - **Experimental Plasma Shotgun**: tres clics derechos y disparar pegado; que el empujón no moleste.
  - **Experimental Photon Rifle**: en una cueva cerrada, disparar a las paredes y clic derecho.
  - **Railgun Prototype**: clic derecho en el suelo, esperar a que las líneas se junten y disparar a varios en fila.
  - **Unstable Plasma Cannon**: mantener y soltar en el rojo; y pasarse una vez (quita 20 % de vida).
  - **En multijugador:** monedas, polos, bobinas, cargas e hilos en las dos pantallas; que los polos arrastren igual en
    los dos y que el estallido solo le quite vida a quien llevaba el cañón.
- **P1 · Las 17 armas de fuego (2026-12-24, D-077 y D-078), sin jugar** (vistas en el banco). Con un Gunslinger y balas.
  - **Training Pistol**: clic derecho sobre un enemigo y disparar justo cuando el reloj se cierra. **Ojo:** decir si la
    ventana es corta.
  - **Scrap Pistol**: ocho balas; se lanza sola y vuelve. Clic derecho con balas dentro: la lanza antes.
  - **Twin Derringer**: alternar izquierdo y derecho; los cañones se ponen al rojo.
  - **Chatterbox**: pegado a un enemigo; luego Both Barrels (clic derecho), que sale el doble de rápido.
  - **Rattler SMG**: clic derecho hacia un enemigo a menos de 12 bloques y seguir disparando a otro lado.
  - **Hellfire Repeater**: clic derecho (la palanca) y disparar.
  - **Mythril Ripper**: vaciarla; mientras gira el tambor, clic derecho en la parte brillante. Clic derecho cargada: todas.
  - **Autoloader**: clic derecho apuntando al suelo, dos veces. **Ojo:** que no moleste en cuevas bajas.
  - **Frost Sweeper**: clic derecho entre tú y el enemigo; luego disparar a través.
  - **Chlorophyte Autogun**: clic derecho en el suelo; disparar desde lejos.
  - **Spectral Shredder**: clic derecho, alejarse, y otra vez clic derecho. Que no meta al jugador en un muro.
  - **Suppressor**: esperar casi un segundo sin disparar (el personaje se desvanece) y disparar.
  - **Twin Vortex SMG**: clic derecho entre varios enemigos; dejarse pegar justo al empezar.
  - **Storm Minigun**: disparar hasta ver el ojo y soltar. Que los rayos no molesten a la vista.
  - **Vortex Ripper**: solo cambió su dibujo (los anillos se abren en estasis).
  - **Singularity Barrage**: cinco segundos disparando y clic derecho.
  - **Nullsteel Repeater** (cualquier Ranger): clic derecho a una pared, a un enemigo pequeño y a uno grande.
  - **En multijugador:** duelo, víbora, muro, flor, fantasma (y el cambio de sitio), kata, tormenta, cañones y cable en
    las dos pantallas; que el muro frene a los enemigos y a sus disparos en los dos.
- **P1 · Los 19 arcos (2026-12-24, D-077 y D-078), sin jugar** (vistos en el banco). Con un Archer y flechas.
  - **Training Bow**: mantener y soltar justo en el clic (la chapita salta). **Ojo:** decir si la ventana es corta.
  - **Hunter's Branch**: disparar corriendo y quieto; clic derecho en el suelo: salto hacia atrás con dos flechas.
  - **Woodland Longbow**: clic derecho con un muro en medio: la flecha cae del cielo en el cursor.
  - **Revenite Longbow** (cualquier Ranger): mantener hasta el final frente a un enemigo pequeño con una pared detrás.
  - **Falcon Bow**: cada tercera flecha es un halcón; con dos o tres volando, clic derecho.
  - **Wind Whisper**: mantener y mover el cursor: las flechas giran detrás de él.
  - **Jungle Stinger**: varias flechas al mismo enemigo (colmena y avispas) y matarlo: la colmena cae y sigue.
  - **Corrupt Hunter**: disparar al suelo cerca de un enemigo.
  - **Crimson Hunter**: cinco flechas y clic derecho; mirar que cura 12 de vida como mucho.
  - **Molten Longbow**: una flecha al suelo y disparar a través del fuego.
  - **Longbow** (promoción): quieto, tres respiros, y soltar. Moverse a mitad pierde el aire.
  - **Mythril Precision Bow**: cinco flechas en el mismo punto (el anillo).
  - **Frostpiercer**: cinco flechas a un enemigo con otros cerca.
  - **Chlorophyte Sniper Bow**: poner raíces en tres enemigos, pegar a uno, y clic derecho.
  - **Eclipse Recurve**: cuatro soles y luego una luna (clic derecho). Que el eclipse no moleste a la vista.
  - **Temple Judgement**: tres pilares (flecha al suelo o clic derecho): los rayos van entre ellos.
  - **Dragonbone Bow**: mantener hasta que brille y soltar.
  - **Celestial Horizon**: clic derecho sobre un enemigo y disparar; clic derecho sobre uno mismo la cierra.
  - **Eternal Horizon**: mantener hasta ver la línea y soltar.
  - **Los clics derechos** que solo recogen (halcones, hilos, raíces, carta) no gastan flecha. **Duda abierta:** sí
    cuentan como un uso del arco para la Concentración (podrían gastar un disparo Perfecto o Legendario).
  - **En multijugador:** halcones, hilos, colmenas, hielo, raíces, pilares, dragones y corte en las dos pantallas.
- **P1 · Las 13 armas malditas (2026-12-24, D-077 y D-078), sin jugar** (vistas en el banco). Con un Mago que tenga
  Dark Ritual; las dos últimas, con Corrupción encima. El clic derecho de estas armas no gasta Energía.
  - **Initiate's Grimoire**: cinco clavos en un enemigo (el muñeco los enseña) y clic derecho: cae un martillo.
  - **Cursed Apprentice Tome**: STOP detiene (a un jefe no), FALL tira al suelo a los que vuelan, BREAK revienta. Clic
    derecho: cambia la palabra. Ahora hace 40 de daño (antes 28).
  - **Void Rod**: clic derecho en dos sitios y disparar a uno de ellos: el disparo sale por el otro.
  - **Eclipse Staff**: mantener hasta que el sol esté grande y soltarlo con el clic derecho. Que no tape la pantalla.
  - **Forbidden Tome**: un clic = mordisco pequeño; mantener ~1 s = uno grande que arrastra.
  - **Abyssal Codex**: clic derecho justo cuando el cráneo pasa sobre el enemigo.
  - **Cursed Staff**: ocho llamas alrededor de un grupo. **Ojo:** decir si cuesta cerrar el círculo.
  - **Grimoire of Sin**: probar los siete pecados (la rueda gira con cada golpe). Decir si se entiende cuál es cuál.
  - **Tome of the Abyss**: mantener sobre tres enemigos y sobre uno solo.
  - **Doom Orb**: soltar la bestia y tirar de la cadena con el clic derecho cuando tenga algo entre los dientes.
  - **Scepter of the End**: diez golpes al mismo enemigo: cae la guillotina. Con el clic derecho, antes y más flojo.
  - **Necronomicon**: con 100 de Corrupción y 40 de Energía, clic derecho: el dominio (7 s, y 20 de descanso).
    **Ojo:** que se vea lo que pasa dentro y no moleste a la vista.
  - **En multijugador:** clavos, bocas, llamas, rueda, brazos, bestia, relojes y dominio en las dos pantallas.
- **P3 · Restos de las maldiciones de antes** (desde D-077 ningún arma los usa): `CurseOrb`, `CursedBoltProjectile`,
  `CursedMagePlayer.EclipseCasts`, `CurseMarkGlobalNPC.AddSentence` y de `CurseBolt` las firmas Hex, Void, Eclipse,
  Forbidden y su charco, Abyss, Blaze y su llama, Rift y su esquirla, Sentence. Preguntar antes de quitarlos.
- **P1 · Las 9 armas de la magia infinita (2026-12-24, D-077 y D-078), sin jugar** (vistas en el banco). Con un Mago;
  luego con un Infinity Mage, mirando que el pozo se llene igual que antes. El clic derecho de estas armas no gasta
  maná y por eso **no llena el pozo** (regla nueva).
  - **Mana Spark**: cuatro disparos (se encienden cuatro luces) y clic derecho: una estrella grande. Con menos luces,
    salen sueltas.
  - **Starlit Wand**: cinco clics alrededor de un enemigo: la figura se cierra y lo de dentro arde. Decir si cuesta
    entenderlo.
  - **Wellspring Tome**: disparo seguido = gotas; esperar a que el cáliz se llene = una ola que corre por el suelo.
  - **Infinity Tome**: seis talismanes en un enemigo y clic derecho. Ahora hace 38 de daño (antes 26), porque estaba
    a menos de la mitad de lo que toca en su etapa.
  - **Arcane Siphon**: mantener cerca de tres enemigos; devuelve maná; los normales no se alejan, un jefe sí.
  - **Recursion Scepter**: disparar y clic derecho hasta tres veces en vuelo. El cristal va lento a propósito.
  - **Loopstaff**: mirar la marca del suelo y ponerse en ella. **Ojo:** decir si moverse tanto cansa.
  - **Boundless Orb**: mantener unos tres segundos y soltar; que arrastre a los normales, nunca a un jefe, y se trague
    los disparos pequeños. Que el agujero no tape demasiado.
  - **Codex of the Infinite**: mantener hasta nueve puertas y soltar; si se sigue manteniendo, disparan de una en una.
  - **En multijugador:** las estrellas y sus líneas, los hilos, la marca del anillo, el agujero y las puertas, en el
    mismo sitio en las dos pantallas.
- **P3 · Firmas viejas del rayo de maná sin arma que las dispare** (desde D-077): de `ManaBolt` solo vuelan la chispa del
  Mana Spark y la gota del Wellspring; sobran las otras ocho y `ManaSingularity`. Preguntar antes de quitarlas.
- **P1 · Los 19 bastones (2026-12-24, D-077 y D-078), sin jugar** (vistos en el banco). Con un Mago; los de cuatro
  elementos, también con un Elementalist. El tooltip de cada uno dice cómo se juega. Mirar que el dibujo quede bien
  en la mano a los dos lados y que se entienda qué hacer sin leer.
  - **Apprentice Wand**: mantener, dibujar una curva y soltar. Decir si el trazo se siente útil o estorba.
  - **Ember Spark**: clic derecho cuatro veces, luego clic: los cuatro polvos estallan en cadena.
  - **Spark Rod**: tirar varios petardos juntos; el primero enciende a los demás. Hace 14 de daño (antes 13).
  - **Boreal**: mantener hasta seis lanzas y soltar. Con el clic corto sale una sola.
  - **Granite Core**: cinco piedras alrededor; que paren disparos pequeños; clic derecho las lanza. **Ojo:** las cinco
    primeras no vuelan solas: si se siente lento al empezar, decirlo.
  - **Gale**: apuntar abajo sube, apuntar atrás avanza; cada salto sin tocar suelo es más corto. Que no sustituya a las alas.
  - **Magma Tome**: verter en una escalera: la lava baja y quema a quien la pisa.
  - **Elemental Sage Scepter**: dos elementos seguidos sobre un enemigo = una de seis reacciones con su nombre. Hace 31
    (antes 38), porque la reacción suma.
  - **Revenite**: clavar dos o más; el rayo sale con cada uso entre los ya clavados. Clic derecho los arranca.
  - **Elemental Apprentice**: usarlo justo cuando la bola vuelve la devuelve; a la tercera estalla. Decir si cuesta mucho.
  - **Phoenix**: mantener y guiar; soltar deja un huevo; pasar el siguiente fénix por encima: renace más grande.
  - **Glacial**: clic derecho levanta el muro; romperlo con el clic izquierdo.
  - **Storm Orb**: la nube se oscurece al acertar; clic derecho suelta el rayo grande.
  - **Hurricane**: arrastra a los enemigos normales, nunca a un jefe; al soltar, los lanza.
  - **Nullsteel**: la bola pega fuerte solo si se mueve rápido; quieta hace la mitad.
  - **Seismic**: mantener hasta tres cargas y soltar.
  - **Grimorio**: probar los seis órdenes (AAAA, AABB, ABBA, ABAB, los cuatro distintos y cualquier otro).
  - **Cataclysm**: mantener unos dos segundos y medio; al soltar cae el cometa y hay un descanso.
  - **Heart of Gaia**: clic derecho planta el árbol; crece con cada uso y ataca solo. Que no tape la pantalla.
  - **En multijugador:** tornado, nube, árbol, muro y bola de metal, en el mismo sitio en las dos pantallas; los
    enemigos arrastrados, sin saltos.
- **P3 · Firmas viejas del rayo elemental sin bastón que las dispare** (desde D-077): `ElementalArsenalBolt` conserva
  las 18 formas, pero solo vuelan tres (la cuchilla del Gale, el cristal del Glacial y las esquirlas). También
  quedan sin uso `NullsteelSurge` y `FourfoldEvery/Share`. Preguntar antes de quitarlos.
- **P1 · Los 13 escudos (2026-12-24, D-077 y D-078), sin jugar** (vistos en el banco). Clic izquierdo mantenido
  = el aura, como siempre; **clic derecho = el gesto** (cada tooltip dice el suyo). Mirar que el escudo quede
  bien en la mano a los dos lados y que el aura vuelva sola cuando el escudo regresa al brazo.
  - **Wooden**: empuja a los de enfrente y no te saca de una plataforma sin querer.
  - **Training**: clic derecho justo antes del golpe: no te da, sale una media luna y se llena la Guardia. Decir
    si la ventana (12 fotogramas) es corta o larga. También vale levantar el escudo en ese instante.
  - **Iron**: rebota entre tres enemigos y vuelve; mientras vuela no hay aura. Probarlo junto a una pared.
  - **Corrupt**: solo muerde a quien te golpea con el escudo levantado; a un jefe no lo sujeta.
  - **Glacial**: mantener clic derecho: te deslizas; baja escalones, sube uno y se para en una pared. Saltar.
  - **Ember**: recibir 0, 1, 2 y 3 golpes y estamparlo: el horno sube de fuego y el anillo crece.
  - **Holy**: clavarlo, sacar otra arma y pelear dentro; los disparos pequeños mueren en la cúpula. Otro clic
    derecho con el escudo en la mano lo recoge.
  - **Mythril**: tras uno a tres golpes, la onda sale hacia el cursor y empuja más cuantos más guardó.
  - **Hallowed**: que un enemigo te dispare de frente: el disparo sale como rayo hacia el cursor.
  - **Nightfall**: sales detrás del enemigo más cercano al cursor, nunca dentro de una pared.
  - **Plaguebringer**: el muro crece en el suelo bajo el cursor; un enemigo normal no lo cruza, un jefe sí.
  - **Luminite**: soltar el clic izquierdo con el agua en lo más alto: la luna. Con el agua baja, nada.
  - **Eternal Aegis**: cuatro golpes encienden cuatro pétalos; clic derecho: la muralla, y a los 3 s estalla (o antes,
    con otro clic).
  - **En multijugador:** la cúpula y la muralla deben parar los disparos en las dos pantallas; el salto del
    Nightfall, verse igual en las dos; y el enemigo mordido por el Corrupt, quieto en las dos.
- **P1 · Los 13 puños (2026-12-24, D-077 y D-078), sin jugar** (vistos en el banco). Con un Fighter; los de
  hardmode, en hardmode. Mirar también que la mano puesta quede sobre la mano del personaje, corriendo,
  saltando y mirando a los dos lados, y que el Combo suba como antes.
  - **Padded Fists**: pegado a un enemigo salen puño, codo y rodillazo; de lejos, puñetazos normales.
  - **Training Gauntlet**: clic derecho justo cuando te van a golpear: no te da, y el siguiente puñetazo pega
    mucho más. Esquivar sin que nadie te ataque no compensa.
  - **Iron Knuckles**: quieto y manteniendo, tres respiraciones (se encienden las tres barras); al soltar, un
    golpe cruza a toda la fila. Si te mueves, no respira. Un clic corto es un puñetazo normal.
  - **Thornfist**: clic derecho hacia un enemigo: te subes, lo desgarras y él no te hace daño al tocarte (los
    demás sí). Saltar te suelta con una patada. Probarlo con un enemigo volador y junto a una pared.
  - **Molten Knuckles**: mantener cerca de un enemigo = lluvia de golpes; al soltar, el gancho.
  - **Bloodfeast**: clic derecho a un enemigo pequeño: lo levantas, lo muerdes y al soltar lo lanzas al cursor;
    daña a los que toca. A un jefe, tres mordiscos que curan. Que nadie quede dentro de una pared.
  - **Mythril**: clic derecho en el suelo: la fila de hielo sigue el terreno y baja escalones.
  - **Hallowed**: tras acertar, el puño brilla; un clic en ese brillo es el destello negro. Decir si la ventana
    (10 fotogramas) es muy corta o muy larga. Mantener pulsado no cuenta.
  - **Nightfall**: la sombra aparece al otro lado del enemigo y repite cada puñetazo.
  - **Plaguebringer**: de cerca, cinco toques; tras el quinto, el estallido a los dos segundos y medio.
  - **Luminite**: izquierdo atrae, derecho empuja; los dos seguidos sobre el mismo enemigo, el choque violeta.
  - **Eternal Fury**: brazos a 3, 6 y 10 de Furia; que no tapen demasiado la pantalla.
  - **En multijugador:** agarrar y lanzar (que el enemigo esté en el mismo sitio en las dos pantallas), trepar,
    la esquiva y el choque.
- **P3 · `gen_punches.ps1` ya no reproduce igual el Remate** (visto 2026-12-24): al volver a correrlo cambian
  unos 50 píxeles de arte de `FighterRemateProjectile.png` respecto al guardado (cambió el sombreado común).
  El guardado se dejó como estaba. Los puñetazos ya no salen de ahí, sino de `Fists.js`.
- **P1 · Las siete armas con identidad propia (2026-12-24, D-077), sin jugar** (vistas en un banco de
  pruebas, con figuras en vez de personaje; ahí no hay sonidos, red ni luz del mundo). Contra un muñeco:
  - **Quicksilver Fang** (Swordsman): cursor pegado = daga rápida; a media distancia = espada que lanza dos
    colmillos; lejos = lanza que llega al cursor. La hoja cambia de forma sin saltos.
  - **Bonewarden Sabre**: un clic, un latigazo. Mantener: la espina se queda estirada y su punta sigue al
    cursor. Con un muro de 4 bloques delante, pasa por encima y golpea detrás.
  - **Exsanguinator**: tres estocadas que acierten llenan el tubo; clic derecho, y el enemigo revienta un
    momento después. Sin sangre, el clic derecho no hace nada. Al cambiar de arma, se vacía.
  - **Prospector's Gauntlets** (Fighter): clic derecho tres veces; golpear cerca de una moneda: el golpe
    salta por las tres hasta el enemigo más cercano.
  - **Book of Collapse** (Cursed Mage): apuntar cerca de un enemigo; las páginas suben a sus lados, lo
    siguen y se cierran. Al aire, se cierran en el cursor y no golpean tras una pared. Con un jefe
    grande, que las páginas queden a sus lados.
  - **Vortex Ripper** (Gunslinger): clic derecho (se enciende el círculo de la boca) y disparar: las balas se
    quedan en el aire, giran hacia el cursor y a la novena salen todas. Clic derecho antes: salen ya. **Que
    el clic derecho no se active al abrir un cofre o una puerta ni al hablar con un NPC.** Con Dead
    Eye, la bala marcada no se detiene. Los puntos débiles funcionan con las balas soltadas.
  - **Molten Lash** (Summoner): clics sueltos = látigo normal. Mantener: anillo que crece. Soltar tras un
    segundo: latigazo largo y fuego en el suelo. Las criaturas atacan a lo que toca el anillo.
  - En los tooltips salen las cifras (15 casillas, 3 monedas y +65 %, 9 balas) y no `{0}`.
  - **En multijugador (P1, nunca hecho):** que el otro jugador vea las formas, las balas quietas, las
    páginas y el anillo, y que el daño no salga doble.
- **P1 · Las 18 espadas que faltaban (2026-12-24, D-077), sin jugar** (vistas en el banco). Con un Swordsman,
  contra un muñeco y contra enemigos normales:
  - **Training Blade**: tercer golpe apuntando arriba (levanta), al frente (empuja) y abajo (clava).
  - **Serrated Iron Blade**: mantener = sierra; soltar = tirón. **Silverlight Rapier**: solo puntadas; clic
    derecho = atravesar al enemigo sin recibir su golpe, y no más de una vez cada segundo y medio.
  - **Hunter's Warblade**: clic derecho la pliega y la despliega. **Dread Reaver**: cada tajo acerca a los
    enemigos (nunca a un jefe). **Corruptor's Ripper**: clic derecho deja unas fauces en el suelo (dos como
    mucho); al pisarlas, muerden.
  - **Thornrender**: seis tajos, seis espinas; clic derecho, florecen todas. **Revenite Cleaver**: un corazón
    late sobre el jugador; un clic en cada latido = golpe fuerte y pulso más rápido. ¿Se entiende el ritmo?
  - **Molten Gutripper**: mantener hasta que esté blanca y soltar: parte el suelo. **Soulforged Sabre**: contra
    algo que dispare; cortar el disparo o mantener el clic derecho lo devuelve hacia el cursor.
  - **Bloodletter Blade**: clic derecho quita un 5 % de vida y la hoja crece 8 segundos. **Sanguine Cleaver**:
    mantener el clic derecho hasta el tercer aro y soltar: guillotina.
  - **Hallowed Bloodletter**: clic derecho pasa de Fuerza a Vista y a Pavor. **Nullsteel Reaver**: con el cursor
    lejos, la hoja sale por una grieta allí; no a través de una pared.
  - **Soulforged Greatsaber**: clic derecho justo al impactar = estallido; las celdas se ven en la guarda.
    **Que ese clic no abra cofres ni puertas.** **Chlorophyte Hemoblade**: mantener y mover el cursor; soltar.
  - **Titan's Gutcleaver**: clic derecho desde el suelo y desde muy alto: cráter mayor y **sin daño de
    caída**; probar sobre plataformas, en agua y con montura. **Crimson Requiem**: mantener el clic derecho,
    pasear los pétalos y soltar. Su tajo normal pega algo menos que antes, porque ahora se cuentan sus marcas.
  - **En multijugador:** devolver un disparo (que no quede el original en la otra pantalla), las fauces, las
    espinas, la caída y las que siguen el cursor (Hemoblade, pétalos).
- **P1 · Las 21 espadas redibujadas (2026-12-24, D-078), sin ver en el juego** (sí en el banco de pruebas):
  - En la barra rápida, en la mano, a la espalda y tiradas en el suelo: que se reconozcan a tamaño normal.
  - **Bloodletter, Bonewarden, Nullsteel, Quicksilver y Requiem**: cuando la hoja se va (sangre, espina, grieta,
    mercurio, pétalos), en la mano queda la empuñadura entera, sin cortes y del mismo color.
  - **Sanguine Cleaver**: al cargar, sus tres pozos se llenan uno por uno. **Soulforged Greatsaber**: el tambor
    enseña las celdas que quedan y se apagan al disparar.
  - **Serrated Iron Blade**: al serrar, un brillo corre por la punta de los dientes del dibujo.
- **P3 · Sin uso desde las 18 espadas:** `SawGrind` (remate), `SanguineCharge` y el combo común
  (`HeldSwing`): ninguna espada lo usa ya. Preguntar antes de borrarlos.
- **P3 · El chasquido de los látigos cae antes de tiempo (visto 2026-12-24).** El destello y las espinas de
  la Thorn Lash salen a mitad del golpe (cuando suena, como vanilla), pero el látigo no está estirado del
  todo hasta los dos tercios (`Projectile.FillWhipControlPoints`, comprobado en el dll): el
  destello queda cerca del jugador y no en la punta. La Molten Lash ya prende el fuego a los dos tercios.
  Arreglarlo para todos toca una regla de `WhipPunchLooksSourceSmokeTest`; va con la familia de los látigos.
- **P3 · Dos remates sin uso desde D-077:** `MirrorCut` (Quicksilver Fang) y `BoneJaws` (Bonewarden Sabre).
  Preguntar antes de borrarlos.
- **RESUELTO (2026-12-26) · Las guías y el CHANGELOG no decían nada de D-077:** rehechas para la 0.12 con los datos del juego (D-085).
- **P2 · Las páginas del menú P, del mismo tamaño y con iconos (2026-12-20, D-072), sin mirar.**
  Un personaje con Alma de clase, mejor con puntos sin gastar. Abrir el menú (P) y mirar:
  - Las cinco páginas (Soul, Stats, Passives, Codex y, si se tiene, Establo) tienen el mismo
    tamaño: al cambiar de pestaña el marco no salta. Las pestañas se apoyan en el borde de arriba
    del marco, sin hueco, cada una con su icono; la abierta, más alta y en oro.
  - Con puntos de estadística sin gastar, un globito rojo con el número en la esquina de STATS (y
    en PASSIVES si hay puntos de pasivas).
  - Soul y Stats: ver el punto siguiente (D-075).
  - Cada página empieza igual: su icono grande, su nombre y una línea (Stats "N points to spend…",
    Codex "Each boss raises your level cap…").
  - Passives: ver el punto D-073.
  - Codex: ver el punto D-074.
  - Establo: los tres chips con icono y la corona en el retrato del líder.
  - Cambiar la escala de la interfaz y la resolución: nada se sale ni se tapa.
- **P2 · Soul y Stats sobre el cielo (2026-12-23, D-075), sin mirar en el juego** (vistas en el banco de
  pruebas, con un personaje y cifras de ejemplo). Menú (P):
  - **SOUL: lo primero que hay que mirar es tu personaje.** Sale en el centro, al doble de tamaño, con tu
    armadura, tintes, alas y arma a la espalda, y se mueve como en el mundo. Debe verse ENCIMA del cielo
    (no detrás), a plena luz también en una cueva o de noche, y el resto de la página, igual de nítido
    que antes. Probar: caminar, saltar, atacar, montar (sale a tamaño normal), con la gravedad al
    revés, y con otra escala de interfaz. Si no se pudiera dibujar, sale el emblema del Alma y una
    línea en `client.log` ("the character could not be drawn on the Soul page").
  - Las afinidades a los lados: el camino a cada una se enciende más cuanto más tienes; la que decide tu
    subclase (o la tuya) con el anillo de oro; las cerradas, con candado y "sealed". Pasar el ratón
    por ellas, por las tres piedras de abajo y por el personaje: sale su explicación.
  - La llave dorada: con puntos lleva a Stats o a Passives; sin puntos dice el siguiente jefe y lleva
    al Códice. La placa de abajo: el recurso, la habilidad (el anillo de oro = lista).
  - Las filas de la derecha: al pasar el ratón, de dónde sale el número, como antes.
  - Con el Alma vacía: las cuatro clases alrededor de una piedra apagada.
  - **STATS:** la estrella; la figura se abre al abrir la página y crece al gastar (destello). Clic en una
    piedra = +1, clic derecho = +10, Mayús + clic = todo, igual que el "+" de su tarjeta. **Una
    piedra apagada (no sirve a tu clase) no gasta;** su tecla "+" sí, como antes. Los números de la
    piedra, la tarjeta y el tooltip coinciden.
  - Que no baje los FPS (unas 5500 piezas por fotograma en Soul y 6400 en Stats).
- **P3 · El Establo no se tocó con D-075:** sigue con las placas de D-072. Preguntar si lo quiere igual.
- **P2 · El Códice nuevo (2026-12-23, D-074), sin mirar en el juego** (visto en el banco de pruebas,
  con botín de ejemplo: el botín real solo se ve en el juego). Menú (P) → CODEX:
  - Se abre en el siguiente jefe del mundo. La llave dorada dice el tope y quién lo sube; un clic
    vuelve a ese jefe desde cualquier otro.
  - Clic en cada piedra: el jefe entra por la derecha y se mueve en su paisaje. Vencido, a color; sin
    vencer, una sombra. Mirar sobre todo a la Reina Slime (es el cuerpo del Rey teñido de rosa), la
    Emperatriz (alas y brazos en su sitio) y las coronas de los slimes (que sigan al cuerpo).
  - Prototype-01 sale con la forma de tu Alma; con otra Alma, otra forma.
  - DROPS en Normal: el botín suelto. En Experto o Maestro: la bolsa y, debajo, lo que trae. La rueda
    lo recorre si no cabe y **la barra rápida no debe cambiar de objeto.** El borde violeta es de Eternia.
  - Los porcentajes y las condiciones coinciden con los del bestiario.
  - BY RARITY: las mismas cifras que antes; las notas de abajo no se salen.
  - Con la ventana pequeña u otra escala de interfaz: los nombres del camino se quitan y salen al
    pasar el ratón. Que no baje los FPS (unas 6300 piezas por fotograma).
- **P3 · "20 jefes" cuenta al Devorador y al Cerebro. RESUELTO (2026-12-23):** el dueño: "cuentalos
  como uno". Son 19; vencer a cualquiera de los dos suma uno, y la ficha del otro dice "Counts as one
  with the…". De paso, la ficha del que tu mundo no tiene ya no dice que cayó en él.
- **P2 · El árbol de pasivas nuevo (2026-12-23, D-073), sin mirar en el juego** (la página se vio en
  un banco de pruebas fuera del juego, no en el juego). Menú (P) → PASSIVES, con puntos:
  - Un cielo con estrellas, el emblema del Alma en el centro y tres ramas en espiral. Los nodos con
    formas distintas, su icono y su nombre debajo; nada se sale del marco, tampoco al arrastrar.
  - Rueda del ratón: el zoom va por pasos hacia donde está el ratón; en el más lejano se ve el
    árbol entero. **La barra rápida no debe cambiar de objeto al girar la rueda.** Teclas − o +
    abajo a la derecha: alejar, volver al centro, acercar.
  - Pasar el ratón por un nodo: su tarjeta con coste y "+N … affinity: closer to …". Un clic en uno
    dorado lo aprende (destello, sonido, el camino se enciende). **Apretar sobre un nodo dorado y
    arrastrar NO lo compra.**
  - Clic en la tarjeta de una rama (izquierda): la vista se desliza a su primer nodo sin aprender.
  - Lo que ya estaba comprado sigue comprado, con los mismos puntos.
  - Que no baje los FPS con la página abierta (dibuja unas 7000 piezas por fotograma).
  - Con otra escala de interfaz o la ventana pequeña: la barra pasa arriba, con las tres tarjetas.
- **P2 · El Eterno nuevo, el manto vacío (2026-12-21), sin mirar.** Tras "Build + Reload", en un
  mundo donde viva el Eterno: quieto, caminando, sentado en una silla y lanzando (cuando hay
  enemigos cerca) se ve el manto abierto con dos luces y el farol delante, sin cortes entre
  cuadros; el humo de abajo no toca el suelo. Su cabeza en el minimapa, el mapa grande y el menú
  de casas es la capucha con las dos luces.
- **P2 · El aura del Guardián, rehecha como barrera (2026-12-20), sin jugar.** Cualquier personaje
  con un escudo (mejor un Guardián, para ver el Bastión). Mirar:
  - Al levantar el escudo (clic izquierdo mantenido), el borde y los hexágonos se cierran desde
    arriba por los dos lados en medio segundo; suena la campanita y sale la primera onda.
  - De día, contra el cielo, con el escudo de madera (el más oscuro): se tiene que ver el borde.
  - Con enemigos dentro: en cada pulso una onda sale del escudo al borde, chispas en cada enemigo
    golpeado y el borde brilla al llegar la onda. Sin enemigos, la onda es más tenue.
  - Que no canse la vista con un escudo rápido (el Eternal Aegis pulsa cada 14 ticks).
  - Plantado (Bastión, la Q del Guardián): dorado, con almenas alrededor y el anillo de dentro.
  - En multijugador: el otro jugador ve las ondas y las chispas. Y que no baje el FPS con el
    radio grande del final (40 bloques).
- **P2 · El Eterno no salía en el minimapa (2026-12-20, captura del dueño).** **RESUELTO en el
  código el mismo día (guardado con los indicadores; compila; sin mirar en el juego).** `EternalNPC_Head.png` existía,
  pero a la clase le faltaba `[AutoloadHead]` (nunca lo tuvo), así que tModLoader no cargaba su
  cabeza: ni mapa, ni minimapa, ni menú de casas. Añadido; `EternalNPCSourceSmokeTest` lo exige.
  Mirar: su cabeza en el minimapa y en el mapa grande, y en el menú de casas.
- **P1 · Estandartes de casa vacíos o que desaparecen (gros oeuf en #bug-reports, 2026-12-21, sobre la
  0.11).** El Eterno no sale en la pestaña de casas, su estandarte está vacío y los de otros NPC se
  borran. **RESUELTO en el código (commit `0220ee0`, 2026-12-20); los jugadores NO lo tienen hasta
  que se suba la 0.11.1** (preparada el 2026-12-23, ver `ESTADO_ACTUAL.md`)**.** Es el mismo fallo del punto de arriba, pero peor de lo que se creía: sin
  `[AutoloadHead]` el juego pide la cabeza -1, `Main.DrawNPCHousesInWorld` da un error justo después
  de colgar el estandarte del Eterno, y los que faltaban por dibujar se pierden. La capa de
  interfaz se traga el error, así que no queda nada en `client.log`. Comprobado en los archivos: el
  `.tmod` del Workshop (0.11) no lleva el atributo; el instalado del 2026-12-23 a las 19:37, sí.
  `EternalNPCSourceSmokeTest` lo exige ahora a cualquier NPC de pueblo del mod.
  - **Mirar en el juego:** un mundo con el Eterno y otros vecinos con casa; inventario abierto y botón
    de casas: el Eterno sale en la lista, su estandarte lleva su cabeza y no falta ninguno.
  - En los tres CHANGELOG, bajo la 0.11.1. Al publicarla, etiqueta Fixed en el reporte (hilo
    1584631037504262248; contestado el 2026-12-23).
- **P2 · La gota del Crimson Trail (2026-12-19), sin jugar.** Un Espadachín (Alma de Guerrero +
  subclase Swordsman). Mirar:
  - Al lado izquierdo del personaje, a la altura de la cabeza, una gota vacía con un "0" debajo.
  - Hacer sangrar y golpear: la sangre sube suave (no a saltos), se oscurece y salen coágulos; en
    20, 40, 60, 80 y 100 cae una gota nueva a su lado (cada una de otro tamaño, sin tocarse).
  - Desde 35 escurre por delante; en 70 la muesca de la derecha se vuelve dorada, la gota late y
    gotea; en 100 dice "MAX" y se derrama por arriba.
  - Usar la Q: la sangre revienta en gotitas y las gotas de alrededor desaparecen.
  - Que el Combo encima de la cabeza y la gota no se tapen; que cerca del borde de la pantalla
    la gota no se salga; que con un panel grande abierto (Códice, árbol) no se dibuje.
  - Con la pasiva Merciless la muesca baja a 60; con la keystone Hemorrhagic Frenzy sube a 95.
  - Riesgo: `EterniaUI.DrawFloatingResourceBar` conserva su tema de sangre (`bloodTheme`), que ya
    no usa nadie. P3: preguntar al dueño antes de quitarlo.
  - Primera prueba del dueño (2026-12-19, captura): la gota salía ENCIMA del personaje. Arreglado
    el mismo día: se coloca donde está de verdad el personaje (`EterniaUI.WorldToUI`, que pasa por
    el zoom y la escala de interfaz) y, si a la izquierda no cabe, se va a la derecha. Volver a
    mirarlo con la escala de interfaz y el zoom que usa el dueño.
  - Segunda prueba del dueño (2026-12-20, captura en MAX): ya salía al lado, pero "quítala o hazla
    más pequeña, siento que no queda bien": casi tan alta como el personaje y con cinco gotas grandes
    alrededor. **Achicada el mismo día (guardada con los indicadores; compila):** la gota pasa
    de 15x21 a 9x13 píxeles de arte (de 30x42 a 18x26 en pantalla), las de alrededor de 5x7-9x13 a
    3x4-5x8, con 3 píxeles de aire entre ellas y un borde más claro para que no parezcan motitas
    negras; el número más chico. Muestra antes/ahora enseñada al dueño. Si aun así no le gusta, la
    otra salida que dio él es quitarla.
  - Tercera mirada (2026-12-20, 14:32, con el mod rearmado): "ya se ve mejor solo que siento que el
    porcentaje se ve pequeño". El número (y MAX) pasa de escala 0,42 a 0,7 (guardado; compila).
    El dueño, al verlo: "bien ya quedó" (2026-12-20): **el aspecto de la gota queda aprobado.** Falta
    lo demás de esta lista (llenarla, la Q, Merciless y Hemorrhagic Frenzy, el borde de la pantalla).

- **P2 · Los indicadores que siguen al personaje se desplazan con la escala de interfaz o el zoom
  (2026-12-19).** En la captura del dueño, el número del Combo salía bastante a la derecha del
  personaje. 15 archivos de `Content/UI` (16 sitios) colocan su dibujo con
  `player.X - Main.screenPosition`, que solo acierta con zoom e interfaz al 100 %:
  AdvancedSummoner, ArcherFocus, Berserker, CursedCorruption (2), ElementalAttunement (2),
  `EterniaUI.DrawFloatingResourceBar`, FighterCombo, GateOpening, GuardianBastion (2), Gunslinger,
  InfinityOverflow (2), LimitBreak. Arreglo: usar `EterniaUI.WorldToUI` (ya existe; hoy solo lo usa
  la gota del Crimson Trail). Falta el sí del dueño.
  **RESUELTO en el código (2026-12-20; compila; sin mirar en el juego).** El dueño: "si hazlos".
  Eran 19 sitios en 15 archivos (también EnergyHeat, StunnerCharge y Virtuoso). Los que se anclan
  arriba del personaje usan `EterniaUI.WorldToUI(player.Top)`; los que se anclan al centro, el
  ayudante nuevo `EterniaUI.OverPlayer(player)`, que convierte lo alto de la cabeza y conserva los
  mismos píxeles bajo ella, así el indicador no se mete en la cabeza con el zoom. Al 100 % todo queda
  donde estaba. `OverlayClampSourceSmokeTest` ahora prohíbe `- Main.screenPosition` en
  `Content/UI` (salvo dentro de `WorldToUI`). Falta que el dueño lo mire: con el Combo del
  Guerrero (u otra subclase con indicador encima), en Ajustes la escala de interfaz a 150 % y luego el zoom al
  máximo; el indicador debe quedar justo encima de la cabeza (ni lejos ni encima de ella), también
  caminando hacia un borde de la pantalla; y al 100 %/100 % donde estaba antes.

- **P1 · La entrada de cada forma del Prototype-01 (D-071), sin jugar (2026-12-19).** Segunda
  mirada del dueño (2026-12-20, 14:14, Guerrero): "no se ve diferente, no se siente amenazadora". El
  juego cargó el `Mods\ETERNIA.tmod` armado el 2026-12-19 a las 18:41, ANTES de la entrada rehecha
  (su ETERNIA.dll no tiene `bladeGround`, `BuriedGrip` ni `DrawGiantSword`): vio la vieja. Hay que
  volver a armar el mod (Build + Reload, o `dotnet build` con el juego cerrado) y mirarla otra vez.
  Primera
  prueba del dueño (2026-12-19, Guerrero): "no me aparece". El juego tenía el código (compilado
  18:16-18:28) y el registro no muestra errores; leyendo el código no salió el fallo. Sospecha: que
  el jefe saliera sin invocador (HEROsMod o un comando), y entonces sale sin forma y sin entrada.
  Hecho el mismo día: sin invocador, el jugador más cercano hace de invocador; y dos líneas en
  `client.log` ("Prototype-01 spawned: form N (Soul X), from ..." y "...its entrance begins") dicen
  qué pasó. Después el dueño SÍ vio la espada del Guerrero caer (la entrada sale) y la pidió más
  amenazante: rehecha el mismo día (abajo). Un mundo
  entre Esqueletrón y el Muro, un Corrupted Soul Core por forma (el Eterno lo vende) y un
  personaje con cada Alma de clase (o cambiar de Alma entre intentos). Mirar en cada una:
  - **El ritual (1 s):** al usar el núcleo la mano sube VACÍA y no suena el rugido; el núcleo sube
    sobre tu cabeza, partículas del color de tu Alma (Guerrero naranja, Mago azul, Tirador verde,
    Invocador morado) van de ti a él, brilla una vez y sale disparado hacia arriba.
  - **Guerrero (rehecha el 2026-12-19):** todo se oscurece salvo tú y late un corazón cada vez
    más rápido; SU espada (la de su mano, al doble) baja del cielo sobre una marca con anillos,
    cuelga temblando con rayos, retrocede y se entierra delante de ti (destello, temblor fuerte,
    rocas, grietas). El jefe cae sobre la empuñadura: mirar que la MANO quede justo en ella y que
    no "salte" la espada al tomarla. La arranca (rocas), la pasa por encima de ti (no debe hacer
    daño), ruge con su nombre y la hoja se encoge ardiendo; la oscuridad se va. Mirar también que
    no se vea la parte enterrada y cómo se ve con el zoom que usas (la espada mide unos 360 px).
  - **Mago:** un círculo de runas en el aire delante de ti, páginas girando hacia él, el jefe
    aparece dentro, su corona brilla y el círculo se cierra.
  - **Tirador:** una flecha verde se clava a tus pies (NO debe hacer daño); el jefe se ve lejos y
    arriba con el arco; salta y aterriza delante de ti.
  - **Invocador:** tres círculos en el suelo, de cada uno sube un sabueso (solo la parte fuera del
    suelo), aúllan y se deshacen en humo; el jefe sube del círculo grande y chasquea el látigo.
  - **El nombre:** "PROTOTYPE-01" grande en el centro, una línea del color de tu Alma y debajo
    "VESSEL OF THE BLADE/TOME/BOW/WHIP"; que no se corte con otra escala de interfaz.
  - **Las reglas:** durante los ~4 s puedes moverte y golpearlo sin que reciba daño, tocarlo no
    duele, y después la pelea empieza normal. Sin Alma de clase, la entrada de siempre (y el
    núcleo vuelve a verse en la mano y a rugir).
  - Probar también en una cueva o bajo techo (la espada, la flecha y los sabuesos buscan el
    suelo) y, si se puede, con un segundo jugador: los dos deben ver la misma entrada en el mismo
    sitio. Riesgo conocido: el otro jugador puede ver el núcleo en la mano de quien lo invoca y oír su rugido.

- **P1 · Prototype-01 en forma GUERRERO (D-070), sin jugar (2026-12-18).** Un mundo entre
  Esqueletrón y el Muro, con un Corrupted Soul Core. Mirar:
  - Con **Alma de Guerrero** puesta, usar el núcleo: que salga el caballero de hueso con capa y
    manto de cadenas, que la barra diga "Prototype-01, Vessel of the Blade", y que la espada esté
    en la mano del lado que mira hacia ti (también al cambiar de lado entre ataques).
  - Cada ataque y su aviso: el **Tajo** (la punta brilla, la espada se alza y cae; fase 2 encadena
    un tajo hacia arriba y suelta medias lunas; fase 3 remata con una estocada); la **Estocada** (una
    línea marca el camino); el **Golpe de meteoro** (columna con una barra donde cae; dos grietas de
    fuego por el suelo, que suban y bajen escalones y se apaguen en una pared o un hueco; tres
    seguidos en la fase 3); el **Torbellino** (fase 2+; mareado al final); la **Descarga del
    núcleo** (fase 3; la espada clavada; el Pistolero sigue viendo su ventana); la **Ejecución**
    (fase 3; la espada crece y arde, dos líneas en X, luego los cortes).
  - Que la espada hiera **solo** mientras corta (no al alzarse ni en reposo), y que lo que se ve
    cortar sea lo que pega, hacia los dos lados.
  - **Su botín:** al vencerlo como Guerrero, el **Chainbound Pauldron** cae sobre ti, también en
    Experto (fuera de la bolsa); vencido sin Alma u otra Alma, no cae. En el bestiario sale con su
    condición. Puesto: +6 % de daño cuerpo a cuerpo y +5 de defensa; al recibir un golpe, un anillo
    violeta y motas en el hombro, y el siguiente golpe (espada, puño o escudo) en 3 s hace +50 %
    con chispas violetas. Probar con el Espadachín, el Luchador y el Guardián.
  - La fase 3: el manto de cadenas se rompe (chispas en los hombros) y la hoja nueva se ve rota.
  - Su muerte: la espada se apaga con él mientras arde de los pies a la cabeza.
  - **Sin Alma, con el Alma vacía o con otra Alma:** que salga el 01 encadenado de siempre.
  - **Multijugador (dos clientes):** que los dos vean el mismo ataque a la vez, las mismas poses y
    los mismos avisos, y que la forma sea la de quien lo invocó. Esto también vale para el 01 de
    siempre y el 02: desde hoy solo el servidor elige el ataque y lo manda (antes cada cliente
    elegía el suyo).
- **P1 · Prototype-01 en forma MAGO (D-070), sin jugar (2026-12-18).** El mismo mundo, con **Alma
  de Mago** puesta. Mirar (detalle en `docs/prototype01-forms.md`, sección 4):
  - Que salga el hechicero flotante de túnica, con el bastón en la mano del lado que mira hacia ti
    y el tomo flotando junto a la otra mano, atado a la muñeca con una cadena que cuelga; que la
    barra diga "Prototype-01, Vessel of the Tome".
  - Las **runas**: el bastón golpea el aire, los círculos aparecen planos en el suelo (no
    enterrados ni flotando), se llenan, parpadean al final y estallan en columnas; el círculo no
    hiere, la columna sí. Fase 3: cinco seguidos que te persiguen.
  - Los **orbes**: el tomo sube sobre la cabeza, los orbes giran alrededor del tomo, cada uno
    parpadea en blanco antes de salir hacia ti.
  - El **rayo** (fase 2+): dos líneas marcan el abanico; el rayo sale del orbe del bastón y lo
    sigue al barrer (lo que se ve es lo que pega); se esquiva pegándose a él bajo el bastón o
    por detrás; fase 3 de ida y vuelta. Que no hiera fuera del barrido.
  - El **parpadeo** (fase 2+): se deshace en motas, queda solo el núcleo, no se le puede golpear,
    reaparece al otro lado y suelta el anillo de chispas (dos en fase 3).
  - La **lluvia de estrellas** (fase 3): el tomo abierto sobre la cabeza, cinco columnas con
    huecos y luego seis en los huecos; que las estrellas se vean bien sobre sus líneas.
  - La **fase 3**: la cadena del tomo se rompe (chispas en la muñeca y el tomo), quedan tres
    eslabones colgando, la túnica más corta y rasgada, el tomo quemado.
  - Su muerte: el bastón y el tomo se apagan con él.
  - Su **botín**: además del de siempre, el **Crown Shard** cae a cada jugador (solo en esta
    forma; en el bestiario sale con su condición). Puesto por un Mago: +6 % de daño mágico y +4 %
    de crítico mágico; al recibir un golpe, un anillo violeta sobre la cabeza y, durante 3
    segundos, motas violetas y los hechizos a mitad de maná (mirar el coste en el tooltip del
    arma o en cuánto baja la barra). Otro golpe solo reinicia los 3 segundos. El icono: una
    esquirla de hueso inclinada con una veta violeta, una chispa que late y motas que caen.
  - **Multijugador:** el mismo rayo hacia el mismo lado en los dos clientes, el mismo sitio al
    reaparecer, los mismos círculos y columnas de estrellas.
  - Dificultad: si se siente justo para esa etapa (daño, tiempos de aviso, cuánto se pega).
- **P1 · Prototype-01 en forma TIRADOR (D-070), sin jugar (2026-12-18).** El mismo mundo, con
  **Alma de Tirador** puesta. Mirar (detalle en `docs/prototype01-forms.md`, sección 5):
  - Que salga el cazador de capucha violeta y capa larga, en zancada, con el carcaj oscuro a la
    espalda y el arco de vértebras en la mano del lado que mira hacia ti; que la barra diga
    "Prototype-01, Vessel of the Bow".
  - La **cuerda**: de luz violeta, atada a las dos puntas del arco (no flotando). Al tensar, la
    otra mano la lleva hacia atrás con una flecha montada cuya punta asoma por delante del arco;
    al soltar, la cuerda vuelve recta.
  - La **ráfaga**: tensa, brilla la punta, y salen 3 / 4 / 5 flechas seguidas hacia ti (dos
    ráfagas en la fase 3). Las flechas vuelan de punta.
  - El **tiro marcado**: una línea tenue te sigue, luego se fija y brilla; apartarse de la línea
    lo esquiva. El tiro va muy rápido, deja estela y atraviesa la pantalla. 1 / 2 / 3 tiros.
  - La **lluvia**: dispara al cielo, dos líneas verticales marcan una franja bajo ti, y la lluvia
    no empieza antes de que acabe el aviso; salir de la franja la esquiva. Fase 3: una segunda
    franja donde estés cuando empieza la primera.
  - El **salto atrás** (fase 2+): se agacha, brilla, salta lejos de ti y en el aire suelta un
    abanico de 5 flechas (7 en la fase 3).
  - El **barrido** (fase 3): ruge, cruza el cielo en arco sobre ti disparando a donde estabas un
    momento antes; moviéndote no te da. No sale dos veces seguidas.
  - La **fase 3**: la capucha arde y queda como corona de llamas, la capa más corta, la bandolera
    rota con los dos cabos brillando, las flechas del carcaj encendidas, el arco agrietado.
  - Su muerte: el arco y los brazos se apagan con él.
  - **Multijugador:** el mismo tiro marcado hacia el mismo sitio en los dos clientes, el barrido
    del mismo lado, las mismas franjas y el salto hacia el mismo lado.
  - Dificultad: si se siente justo (sobre todo el tiro marcado y la doble franja de la fase 3).
  - Su **botín**: además del de siempre, el **Chainstring** cae a cada jugador (solo en esta
    forma; en el bestiario sale con su condición). Puesto por un Tirador: +6 % de daño a distancia
    y +4 % de crítico; al recibir un golpe, un anillo violeta y motas en la mano durante 3
    segundos. El siguiente disparo destella y deja una estela violeta: hace +50 % y, con arco o
    arma de balas, atraviesa a todos los enemigos (a cada uno una vez). Una escopeta: toda la
    ráfaga cuenta como un disparo. Un cohete debe seguir estallando al chocar. Con dos jugadores,
    el otro también ve la estela. El icono: una espiral de cadena violeta con una cola larga y
    puntas de hueso.
- **P1 · Prototype-01 en forma INVOCADOR (D-070), sin jugar (2026-12-19).** El mismo mundo, con
  **Alma de Invocador** puesta. Mirar (detalle en `docs/prototype01-forms.md`, sección 6):
  - Que salga el domador de abrigo largo, con la jaula de costillas en el pecho (almas brillando
    dentro), el cuello de púas, la mano alzada con la runa en la palma y el látigo en la mano del
    lado que mira hacia ti; que la barra diga "Prototype-01, Vessel of the Whip".
  - El **látigo**: la cadena sale del final del mango (no flotando), cuelga en reposo, sigue al
    brazo con retraso al echarse atrás y restalla por delante con el garfio de hueso en la punta.
    Antes de cada chasquido brilla el garfio. Solo hace daño mientras restalla (la mitad de fuera).
  - La **jauría**: alza la mano, salen círculos de runas a tus lados y de ellos trepan sabuesos
    (mientras trepan no muerden). Corren por el suelo, saltan paredes, se lanzan al acercarse y se
    deshacen en huesos a los 5 segundos. Nunca más de 6. Que no se queden atascados ni caigan por
    el suelo; que bajen por plataformas si estás debajo.
  - El **enjambre**: salen alas de la jaula, te rodean sin hacer daño, se ponen blancas poco a poco
    y se lanzan a través de ti, una tras otra.
  - Desde la fase 2: cada chasquido **azuza** a los sabuesos vivos (saltan hacia ti a la vez), y el
    **tótem**: azota el suelo, una grieta de luz y sale la columna con el cráneo; antes de cada
    disparo crece la llama de su boca y el disparo sale de la boca. Nunca más de 3.
  - La **Legión** (fase 3): se eleva, tres oleadas de sabuesos (uno por lado) y alas, y acaba con
    un chasquido que lanza a toda la jauría.
  - La **fase 3**: la jaula revienta (barrotes rotos hacia fuera, encendidos), el abrigo corto,
    las púas del cuello ardiendo, las criaturas con llamas (los sabuesos en el lomo, las alas en
    los bordes, el tótem con la columna agrietada de luz).
  - Su muerte: la jaula estalla, el látigo y el brazo se apagan con él.
  - **Multijugador:** las mismas criaturas en el mismo sitio en los dos clientes, el mismo látigo
    a la vez, los sabuesos saltando juntos al azuzar.
  - Dificultad: si la pantalla se llena demasiado (sobre todo la Legión con alas y tótems a la vez).
  - Su **botín**: además del de siempre, el **Whipclaw** (el garfio del látigo) cae a cada jugador
    (solo en esta forma; en el bestiario sale con su condición). Puesto por un Invocador: +6 % de
    daño de invocación; al recibir un golpe, un anillo violeta y, durante 3 segundos, motas
    violetas suben de cada invocación tuya y sus golpes sueltan chispas violetas: hacen +50 %
    (esbirros, centinelas y látigos; mirar el número que sale). Otro golpe dentro de esos 3
    segundos no lo suma, solo lo alarga. Quitarse el garfio lo corta. El icono: una garra curva de
    hueso con una grieta violeta, saliendo de un aro de metal.
    **Riesgo de balance:** no tiene espera; contra un jefe que te pega cada 2 o 3 segundos, el
    +50 % queda casi siempre puesto. Si se siente roto, la salida es una espera (por ejemplo, que
    no pueda volver a encenderse hasta 5 s después de apagarse); lo decide el dueño al jugarlo.
- **P1 · La muestra de 4 armas mejoradas (D-069), sin jugar (2026-12-17).** Un mundo al final de
  antes del Muro (infierno, bioma maligno, Esqueletrón, Jungla). Mirar, arma por arma:
  - **Molten Gutripper** (Alma de Guerrero): que la espada se vea en la mano al blandir, con el
    brazo siguiéndola, hacia los dos lados y en el aire; el combo abajo-arriba-remate (el remate
    más lento, desde detrás de la cabeza); la grieta de magma en el suelo bajo la punta (también al
    borde de un hueco: sin suelo, sale en el aire); que el tajo de sangre siga saliendo; que el
    sangrado, el Rastro Carmesí (Espadachín) y el +20 % de la Warblade sigan funcionando con el
    golpe; que el temblor solo llegue en el remate; que la espada siga en la espalda al no usarla.
  - **Chatterbox** (Alma de Ranger): que se vea con las dos manos y retroceda, con el fogonazo en
    la boca de la bestia, hacia los dos lados; clic derecho (Both Barrels): 8 perdigones, el humo y
    el anillo, el empujón hacia atrás (que no sirva para volar), y que dejando pulsado repita.
  - **Elemental Sage Scepter** (Alma de Mago): el empuje al lanzar y el círculo rúnico del color
    de cada elemento; clic derecho (Convergence): los cuatro elementos saliendo del círculo y
    cruzándose en el cursor, el triple de maná; de cerca de una pared, que no salgan dentro de ella.
  - **Thorn Lash** (Alma de Invocador): clic derecho (Barb Volley), un latigazo más lento y cinco
    púas en abanico desde la punta que envenenan y marcan al enemigo para las invocaciones; que un
    no-Invocador no pueda lanzar las púas; que la gota de veneno brille en una cueva.
  - En todas: el dibujo nuevo a 1x en la ranura, en la mano y tirado en el suelo (con su brillo);
    en multijugador, que el otro jugador vea el tajo, el arma en la mano y el disparo grande.
- **P1 · Todas las familias de armas de D-069, sin jugar (2026-12-17/18).** Espadas (20), escudos
  (13), puños (13), magia (40), promoción (5), arcos (21), armas de fuego (46), látigos (18),
  grimorios (12), estandartes (7), drones (7) y el silbato. Mirar en cada familia, con dos o tres
  armas: el dibujo a 1x en la ranura y su animación; en la mano al usarla, hacia los dos lados y
  apuntando arriba y abajo (que la mano agarre el mango y el disparo salga de la boca, del arco o de
  la cabeza del bastón: si no, el número que hay que corregir es `HeldGrip`/`HeldMuzzle` de esa
  arma); que los arcos no den fogonazo y las armas de fuego sí; que los estandartes (ahora en
  diagonal) se vean bien en la mano; que los grimorios se vean abiertos al sostenerlos; que los
  látigos sigan latigueando igual; tirada en el suelo con su brillo.
  - **Bug del dueño (2026-12-19), arreglado sin jugar:** el remate de las espadas (el círculo que
    explota de la Revenite y los de otras) "siempre sale abajo". Ahora sale delante, donde la hoja
    cruza tu puntería (`HeldSwing.StrikePoint`). Probar: con la Revenite Cleaver, tres golpes
    seguidos apuntando a un enemigo a tu altura; el tercero (el remate, que baja por encima de la
    cabeza) debe dejar el círculo sobre el enemigo, no en el suelo. Igual apuntando hacia arriba y
    hacia los dos lados. Con la Molten Gutripper, la grieta debe abrirse en el suelo delante de ti.
- **P2 · Dudas de alcance de D-069 (para el dueño, 2026-12-18).** (1) En las familias que ya tenían
  una FIRMA propia por arma (escudos, puños, magia, arcos, armas de fuego, látigos), su "ataque
  propio" se dejó como esa firma; solo la muestra tiene clic derecho nuevo. ¿Quiere un clic derecho
  nuevo en más armas? (2) Las armas de promoción de subclases sin terminar (Arcane Bard, Stunner,
  Yoyo Master, Berserker, Virtuoso) solo se redibujaron y se animaron. (3) Los 6 bastones de bestia
  (recuerdos desde D-053) no se redibujaron. (4) Los grimorios del Nigromante se dibujaron ABIERTOS
  y los estandartes de la Legión pasaron de verticales a diagonales: ¿le gusta así?
- **P2 · Las 48 armaduras redibujadas (D-067) y sus efectos (D-068), sin jugar (2026-12-16).** Mirar:
  que cada pieza siga al cuerpo en todas las poses; que el brillo (`_Glow`) quede justo encima en
  cabeza, torso, brazos, hombros, piernas y capa, también con un tinte; que en una cueva oscura
  solo brille lo que es luz; que el efecto de set salga con las tres piezas (y en vanidad) y no
  con dos; que el anillo de aura de los 14 sets de cima no tape la señal de poder de la subclase;
  y en multijugador, que el otro jugador vea los efectos sin tirones.
- ~~**P2 · Los 70 accesorios con diseño propio (D-063), sin jugar**~~ **RESUELTO (2026-12-16):** el
  dueño los probó: "ya los probé, se ven bien". (Guerrero 2026-12-13; Ranger,
  Mago e Invocador 2026-12-16). Mirar: que cada uno se mueva (4 fotogramas) en la ranura del
  inventario y tirado en el suelo, sin verse los cuatro apilados; que se lea a 1x en la ranura; que
  el tooltip siga siendo el suyo. Las piezas del Necromancer siguen quietas (D-061).

- ~~**P1 · Cargar la 0.9 con tModLoader 2026.10.3.1.**~~ **RESUELTO (2026-12-05):** cargó sin
  errores al publicarla (`client.log`).
- **P1 · Lo nuevo de la 0.9, ya publicado y sin jugar:** topes de nivel, el Despertar a nivel 20,
  LIMIT BROKEN y el Gunslinger completo. Lista paso a paso: `docs/PRUEBA_0.9.md`. Vigilar
  #bug-reports.
- **P1 · Multijugador con dos clientes** contra un servidor: nunca se ha hecho. Lista de qué
  revisar en `roadmap-known-issues.md` (sangrado visible en el otro cliente, Códice en los dos,
  EXP repartida por daño, medidor de daño del jefe). Incluir ahora al Gunslinger y sus puntos
  débiles.
- **P1 · Los Prototipos rediseñados, sin jugar (2026-12-11):** los dibujos nuevos, sus ataques,
  la hoja de la fase 3 y sus muertes. Lo más delicado es la muerte:
  - que el botín, el Códice y el mensaje de jefe vencido lleguen al final, una sola vez;
  - que en multijugador el jefe muera en todos los clientes a la vez. El cliente lo da por muerto
    cuando le llega el golpe final del servidor (un `InstantKill`). Se supone que el paquete
    lleva esa marca, pero no se ha comprobado;
  - que leer los píxeles del dibujo (`GetData`, la primera vez en el mod) no dé error en
    `client.log`.
- **P1 · El botín de los Prototipos, sin jugar (2026-12-11, D-059):**
  - **Experto:** que caiga una bolsa por jugador y se abra con clic derecho;
  - **Normal:** que el botín caiga suelto, sin bolsa;
  - **la máscara:** que tape la cabeza entera y se vea bien al andar y al saltar;
  - **el trofeo:** que se cuelgue en una pared y, al romperlo, devuelva el trofeo de ese jefe (no
    el del otro, porque comparten bloque);
  - **Maestro:** que la reliquia caiga, que la estatua flote sobre el pedestal mirando al lado
    elegido, y que al colocarla se vea la estatua en la vista previa.

  Es la primera vez que el mod tiene muebles y bloques que dibujan algo encima (`SpecialDraw`).
- **P2 · Lo que el dueño decide del botín (D-059):**
  - la música propia de los jefes (hace falta el archivo de audio; hoy suena la de vanilla);
  - si cada bolsa trae un objeto exclusivo de Experto, como las de vanilla.
- **P2 · Subclases publicadas sin jugar:** Cursed Mage, Elementalist y Archer. Esperar reportes
  en el Discord.
- **P2 · Personaje nuevo:** la lista "FIRST STEPS" bajo la barra de EXP y el mensaje con las
  teclas reales; debe desaparecer al equipar el Alma de clase.
- **P1 · La funda en la espalda (D-034):** arreglada el 2026-12-04 (se dibujaba transparente:
  tomaba `drawInfo.itemColor`, que vale 0 mientras no se usa el ítem). Sin ver en el juego:
  `docs/PRUEBA_0.9.md`, prueba 2, paso 5. Si sale mal colocada o del revés, ajustar el
  desplazamiento (-6 px) y el giro en `HeldItemOnBackLayer.cs`.
- **P2 · Los proyectiles animados (2026-12-05):** 20 con frames y casi todos con estela
  (`ProjectileFx`). Sin ver en el juego: `PRUEBA_0.9.md`, prueba 7. Mirar sobre todo dos cosas:
  - **Alineación.** Los dardos llevan la caja de golpe en la cabeza (`headFirst`). Los tajos
    Soul Slash y Prototype Energy Slash ahora se dibujan centrados en su caja. Que el dibujo de
    tModLoader los dejaba descentrados se dedujo de cómo vanilla coloca el sprite (y de que
    existan `DrawOffsetX` y `DrawOriginOffsetY`), pero no se ha visto.
  - **Ritmo.** El de cada animación se ajusta con el segundo número de `ProjectileFx.Animate`.
- **P2 · El Eterno sin forma (2026-12-05, D-050):** sin ver en el juego (`PRUEBA_0.9.md`,
  prueba 7, paso 4). Revisar:
  - que flotar se vea bien: la cola acaba unos 2 píxeles de arte sobre la línea del suelo;
  - que sentado encaje en la silla;
  - que el gorro de fiesta (`HatOffsetY` 4 en `EternalNPC.cs`) caiga sobre la capucha (su pico
    está en la misma fila que el del dibujo viejo);
  - que de noche se distinga: es oscuro a propósito y solo lo ilumina su farol.
  - El rediseño humano del mismo día (capucha dorada, capa, botas) lo rechazó el dueño; no se
    guardó en ningún commit.
- **P3 · Idea: que el Eterno ondule también quieto.** Hoy, parado, usa un solo dibujo, como
  todos los NPC del pueblo (`AnimationType = NPCID.Guide`). Hacerlo necesitaría su propio
  `FindFrame` y probar que no rompa sentarse ni lanzar. Solo si el dueño lo pide.

## Por hacer

- **P3 · Los 12 grimorios del Necromancer comparten ataques** y quedaron fuera de "cada arma pelea a su manera" (D-077). Nadie puede
  usarlos todavía (D-061): se hacen al terminar esa subclase.
- **RESUELTO (2026-12-26) · Las guías (es/en) decían las recetas viejas** (D-083): sus tablas las escribe ahora `node tools/gen_guide_tables.js`.
- **RESUELTO (2026-12-26) · Palabras en español en los textos en inglés del juego:** eran 27, no tres. "Gancho" es ahora "Hook",
  "Escudero" es "Guardian" y "Remate" (Ironchain) es "a sacrifice". En las armaduras, el escudo, el árbol, el Eterno y el Despertar.
- **P3 · Las doce imágenes `<carta>-gear.png`** de `docs/discord-guides` ya no se usan (D-085), ni el `-Gear` que las dibuja en
  `gen_guide_cards.ps1`; `start-gear.png` sí. Preguntar antes de borrarlas.
- **P3 · `gen_items.ps1` crearía `StaffCast.png`**, un icono que nadie usa: toma `StaffCast.cs` (no es un objeto) por un arma
  (desde el 2026-12-24). Si sale un `??` con ese nombre al correrlo, no meterlo en el commit. Arreglo: que se salte las clases que
  no son objetos.
- ~~**P1 · Publicar la 0.9**~~ **HECHO (2026-12-05):** subida por el dueño y verificada
  (SHA-256 igual al build local); anunciada; guías, #mod-news y el hilo "Level caps" (Added) al
  día. Detalle en `change-log.md`.
- **P1 · La descripción de la página del Workshop es la de septiembre:** habla del Gunner y su
  Momentum, dice "Twelve subclasses" y no trae la invitación al Discord. tModLoader no la cambia
  al actualizar. El dueño la pega a mano en Steam ("Editar título y descripción"). OJO: desde el
  2026-12-05 el archivo ya dice 0.10 (sin publicar); el texto de la 0.9 se copia con
  `git show 4647150:description_workshop.txt | Set-Clipboard` (es solo ASCII, no se estropea).
- **P1 · Efectos de jugador puestos a enemigos: los 17, ARREGLADOS (2026-12-06), sin jugar.** Un
  enemigo solo reacciona a 28 de los efectos de vanilla (los que `NPC.UpdateNPC_BuffSetFlags`
  convierte en una marca, leído del `tModLoader.dll` 1.4.4.9). Slow, Chilled, Frozen, Electrified
  y Bleeding son de JUGADOR: puestos a un enemigo, salía el icono y no pasaba nada. Ahora:
  frenados → el frío del mod (`ElementalStatusGlobalNPC.Chill`: 40 % menos de movimiento, 15 % a
  los jefes) en el Glacial Shield, el Re-Mi-Re del Virtuoso, el oso y el jabalí del Beast Tamer y
  el Construct; el Frostpiercer enfría y su Perfect Shot congela (`Freeze`); las descargas → el
  `Electrified` del mod (-8 de defensa contra todos los golpes) en los drones Tesla y Omega, el
  látigo Omega y el Sentinel; el sangrado de las bestias (Raptor, Sabertooth, Wyvern y los látigos
  Bloodfang, Feral y Savage) → una **herida de bestia** del mod (`BleedGlobalNPC.OpenBeastWound`,
  6 de daño por segundo, viaja en el mismo paquete que la del Guerrero y nunca le quita su
  herida abierta). `tests/NpcDebuffSourceSmokeTest.ps1` falla si vuelve a aparecer uno. Mirar en
  el juego: que cada uno se note (azul y lento, congelado, chispas de sangre, menos defensa), y la
  herida de bestia con dos jugadores (un Guerrero y un Beast Tamer sobre el mismo enemigo).
- **P2 · Las 8 subclases a medias** (lista en `ESTADO_ACTUAL.md`). El Energy Gunner se terminó el
  2026-12-05 (D-051) y el **Advanced Summoner** el 2026-12-06 (D-052, los 7 pasos programados,
  `docs/advanced-summoner-ascension.md`); los dos sin jugar. La siguiente, elegida por el dueño el
  2026-12-07: el **Beast Tamer**, DISEÑADO (D-053, `docs/beast-tamer-taming.md`: domar al estilo
  que pidió, vida y desmayo, PRIMAL FORM): 10 pasos y una fase 2 (las bestias
  imponentes). Es la subclase más grande del mod. **Paso 1 programado el 2026-12-07** (domar y llamar).
- **P1 · El domado (Beast Tamer, paso 1), sin jugar** (2026-12-07). Mirar: que el latigazo con su
  comida en la bolsa rinda a la criatura en el 20 % sin matarla; que caiga, no pegue ni muera, y que
  tus invocaciones no la ataquen; la barra, la línea del tiempo y "feed: …"; que el clic con la
  comida la gaste (y no te la comas ni sueltes el conejo); la calidad en el chat; el silbato con la
  primera doma; las 15 especies dibujadas bien (cuadros de animación del Snow Flinx, el Antlion
  Charger y el buitre, sobre todo), que miren hacia donde van y que las que caminan no se atasquen;
  el tiburón en el agua y fuera; el aviso de las partidas viejas y los bastones como recuerdo.
  **En multijugador nunca se ha probado** (rendir, dar de comer y domar pasan por el servidor).
- **P1 · El Establo (Beast Tamer, paso 2), sin jugar** (2026-12-07). Mirar: la pestaña STABLE (solo
  para un Invocador o quien guarda criaturas) y el clic derecho del silbato; que nada se salga ni se
  tape con otra escala de interfaz o una ventana pequeña; **escribir un nombre**: que no mueva al
  personaje ni abra el menú (P) o la Q, que Enter guarde sin abrir el chat, que Esc cancele, que
  después el chat se abra normal con Enter; la rueda baja la lista sin cambiar el objeto de la
  barra rápida; IN PACK / RESTING, LEAD y RELEASE (dos clics; si estaba fuera, se va); el silbato
  llama al líder primero y no saca a las que descansan; una criatura nueva entra al grupo si cabe;
  un Beast Tamer ve subir el nivel ("Name: level N!") y su daño; antes de promover no sube; el
  veneno del avispón. Los retratos de las 15 especies (cuadro quieto) bien centrados.
- **P1 · La vida y el desmayo (Beast Tamer, paso 3), sin jugar** (2026-12-07). Mirar: que los
  enemigos (cuerpo y disparos) les quiten vida y salga el número; la barrita bajo una criatura
  herida (y que la vea el otro jugador en multijugador); que no reciba golpes seguidos (40 ticks);
  que una criatura rendida no la hiera; a 0: humo, "Name fainted!", la línea del chat y que se vaya;
  que el silbato no la llame y avise; que el latigazo del Beast Whip, el Beastcaller o la Wildmend
  Lash la cure al pasar por encima (+N verde, una vez por latigazo) y que los látigos de pelea no;
  que otro Invocador no cure con ellos; FEED en el Establo (gasta la comida normal antes que un
  bicho dorado; NO FOOD sin comida; levanta a la desmayada); la página de 840 de ancho con otra
  escala de interfaz; el tooltip de los látigos con su %. **Riesgos:** las cifras de vida y
  curación son provisionales (paso 9); un rayo largo (láser de jefe) usa `Projectile.Colliding`,
  sin probar; si muchos disparos hostiles llenan la pantalla, mirar los FPS con 10 criaturas fuera.
- **P1 · La Ferocidad y PRIMAL FORM (Beast Tamer, paso 4), sin jugar** (2026-12-08). Mirar: que
  las mordidas hagan sangrar (gotas rojas) y la barra FEROCITY suba solo mientras sangran (más
  rápido con 2 o 3 enemigos), que una presa que muere sangrando dé un salto de 10, que a los 5 s
  sin sangre baje; llena, que diga PRIMAL FORM / READY; la Q sin criaturas fuera avisa y no gasta
  nada; con criaturas: rugido, destello, "PRIMAL FORM!", la criatura crece, brilla en su color,
  deja estela, y la barra cuenta los segundos; luego "rest Ns". Cada familia: un caminante salta y
  cae con onda (polvo y anillo), un volador se lanza en línea recta, el avispón dispara 5
  aguijones en abanico, el tiburón muerde más seguido. Que el desmayo acabe la forma. Que solo salga
  UNA barra. En multijugador: que el otro jugador vea la forma (tamaño, brillo, estela) y que las
  presas que mueren en el servidor sí llenen la barra. **Riesgos:** las cifras son provisionales
  (pasos 8 y 9); un caminante que crece pegado a una pared no crece hasta tener sitio (se dibuja
  grande igual); el SWOOP y el POUNCE los calcula cada cliente y el del dueño corrige la posición,
  así que en otra pantalla pueden verse un poco a saltos; los números del equipo del Beast Tamer
  (que ahora multiplican la forma) se revisan en el paso 7. La propuesta decía "PRIMAL FORM [Q]",
  pero la barra no escribe la tecla (regla de las barras: el jugador la cambia).
- **P1 · Las criaturas de hardmode (Beast Tamer, paso 5), sin jugar** (2026-12-08). Mirar: con un
  Beast Tamer en hardmode, que el Unicornio, el Pigron (los tres colores) y el Basilisco se rindan
  llevando su comida y se vean bien como invocación (el Unicornio galopa; cuadros leídos de vanilla);
  que otro Invocador NO pueda rendirlos. Las cinco nuevas: que aparezcan donde y cuando dicen
  (Grifo: Hallow, más en el cielo; Mantícora: desierto tras un mecánico; Fénix: Inframundo tras
  un mecánico; Hidra: jungla tras Plantera, rara, una sola; Dragón estelar: espacio tras Moon Lord,
  una sola), que su IA se vea bien (el Grifo da vueltas y se lanza; la Mantícora carga y dispara 3
  púas; el Fénix flota, lanza llamas y renace con "REBORN!"; la Hidra camina y escupe de sus tres
  cabezas; el Dragón da vueltas y echa estrellas), que sus disparos hieran al jugador y a las
  criaturas domadas, que suelten su material, que el manjar se cocine en la olla y que solo ese
  manjar las alimente ("bring a Griffin's Delicacy"). Domadas: que disparen (la Mantícora, la
  Hidra, el Dragón; el Fénix solo en la forma), que en PRIMAL FORM cambien de dibujo y hagan lo
  suyo (SKYFALL, abanicos, anillo, cono) y que el Fénix renazca una vez por llamada. En
  multijugador: que los disparos salvajes salgan del servidor y los vean todos. **Riesgos:** el
  arte es una primera pasada (`tools/gen_mythics.ps1`); la Mantícora usa la IA del Unicornio y la
  Hidra la de caminar de vanilla (`aiStyle` 26 y 3) con una hoja propia: puede que alguna pose o
  salto se vea raro; las probabilidades de aparición, las vidas y los daños son provisionales
  (pasos 8 y 9); el sonido de los disparos salvajes en multijugador solo suena en el servidor (no
  se oye: se ve el disparo).
- **P1 · La rama Beast (Beast Tamer, paso 6), sin jugar** (2026-12-08). Mirar: que una partida
  con nodos viejos de la rama Beast (Wild Bond... Apex Alpha) los pierda y recupere sus puntos al
  cargar; que cada nodo nuevo diga y haga lo suyo (el bono simple con cualquier Invocador; el giro,
  solo como Beast Tamer): Gentle Hand rinde al 30 % (también en multijugador: el servidor recibe
  la línea en el paquete), Patient Hunter (la raya bajo la barra dura 45 s), los cuatro huecos,
  Will to Live ("holds on!" una vez por llamada), Alpha's Call (dos transformadas antes de
  Plantera) y la keystone WILD HUNT (la barra dice "hunt N%" durante la forma; llena al acabar:
  "THE HUNT GOES ON!" y la forma vuelve a empezar). **Riesgo:** WILD HUNT puede encadenar formas
  sin fin en eventos con muchos enemigos (necesita 7 a 10 presas por forma); lo mide la
  simulación (paso 9).
- **P1 · El equipo del Beast Tamer (paso 7), sin jugar** (2026-12-08). Mirar: los tres sets
  (Wildstalker, Alphahide, Primeval) puestos en el jugador (orejas de lobo; cráneo con cornamenta)
  y sus bonos solo como Beast Tamer (con otra subclase, el texto sale pero no hace nada); que el
  Alphahide viejo de un inventario siga siendo el mismo objeto (mismo nombre de clase) con su
  receta nueva; la familia: que una pieza no se pueda poner junto a lo que lleva dentro (Collar con
  Colmillo, Manto con Collar o Totem, Covenant of the Wild con la Corona o con el Covenant of the
  Host); que la Q descanse menos con el Manto pero nunca menos de 5 s. **Riesgo:** el Primeval y el
  Covenant juntos dan +4 s de forma, y con Long Hunt +3 s más; con WILD HUNT puede pesar. Lo mide la
  simulación (paso 9).
- **P1 · El balance del Beast Tamer (paso 8), sin jugar** (2026-12-08). Mirar: cada criatura contra
  enemigos de su etapa (las de superficie bajaron a 4 de daño; la Hidra subió de 90 a 170 y el
  Dragón estelar de 150 a 210); el Avispón pica más seguido; el tooltip de nivel del Establo ("+X %
  damage (+15 % at level N...)"); el Beastcaller y el Feral pegan menos; el Savage y el Wildmend
  ahora piden ectoplasma. Las parejas de tras Moon Lord (1,2 x Raven; el Kaleidoscope para el
  látigo) son provisionales, como las del Advanced Summoner.
- **P1 · La simulación del Beast Tamer (paso 9), sin jugar** (2026-12-09). Mirar: que la líder sola
  en su forma (x1,8 desde D-091) se note sin romper el inicio de hardmode; que la manada entera tras Moon Lord no
  barra a los jefes; que la WILD HUNT se repita una vez y no más ("THE HUNT GOES ON!" una sola vez
  seguida); cuánto aguantan las criaturas contra un jefe (1 s sin recibir golpes tras cada uno) y si
  el látigo de domador alcanza en Expert. La simulación SUPONE cuántos tiros de un abanico dan a un
  jefe y que la criatura lo toca todo el rato: el juego lo dirá.
- **P1 · El Beast Tamer terminado (paso 10), sin jugar** (2026-12-09). Mirar: que el Alpha's Lash
  haga sangrar (el número de la herida sobre el enemigo y la Ferocidad que sube); que el Despertar
  diga "your combat whips make foes bleed"; que el Eterno ya no avise de que el Beast Tamer "se
  está construyendo"; y que la guía (`docs/beast-tamer-guide.md`) diga lo que pasa en el juego.
- **P1 · ASSEMBLE (Tech Summoner, paso 1), sin jugar** (2026-12-09). Mirar: que los disparos de los
  drones suelten chatarra (y 3 piezas al matar), que caiga, rebote y se pare en el suelo, que vuele
  hacia ti de cerca y llene la barra (20 piezas); que no salga dentro del traje; con la barra llena
  y sin drones, el aviso. La Q: que los drones vuelen y se peguen sin temblar al correr, saltar,
  montar o ir en minecart; que el clic dispare al cursor y la mano no use el arma (ni el pico ni
  bloques); las placas (un golpe pequeño no quita vida, uno grande pasa con menos fuerza y las
  rompe), los drones cayendo con chispas 5 s; la Q otra vez lo suelta; el descanso en la barra.
  **En multijugador nunca se ha probado** (el otro jugador debe ver los drones pegados, y no la
  chatarra). Riesgo: si el dueño cambia de arma en medio del traje o abre el inventario, que nada
  se dispare sin querer.
- **P1 · Los siete trajes (Tech Summoner, pasos 2 y 3), sin jugar** (2026-12-09). El MISSILE
  (paso 3): fabricar el kit tras Plantera; que el dron dispare misiles que buscan y explotan y
  empujan hacia fuera; con su traje, el abanico de tres desde el hombro, y que al golpearte con el
  cuerpo un enemigo las placas estallen y alejen a todo lo de alrededor. Los ESCALONES (paso 4), con
  `/` o un mundo tras Plantera y tras el Moon Lord y dos o más tipos de dron fuera: "ASSEMBLE: X
  +1!" y una torreta que dispara sola desde su dron (sin atravesar paredes); tras el Moon Lord,
  "+N", todas las torretas y que se noten sus armaduras (velocidad, placas, respuestas). La RAMA
  (paso 5): que un personaje con nodos Tech viejos recupere sus puntos al cargar; comprar nodos y
  ver cada efecto (los huecos en la hoja del Alma, las placas más gruesas, "FINAL PLATE!", "THE
  ASSEMBLY GOES ON!" con la keystone y la barra llena al acabar el traje). Las ARMADURAS (paso 6):
  ver puestas las dos nuevas (la máscara de soldador y la cabeza de máquina) caminando y saltando,
  y que cada bono solo funcione siendo Tech Summoner. Los ACCESORIOS (paso 7): que una pieza no se
  ponga junto a las suyas, y que los tres pactos y la Corona se rechacen entre sí. LA SIMULACIÓN
  (paso 9): que con el equipo de su etapa la barra tarde unos 4-11 s contra un jefe (sin equipo,
  bastante más), y que un jefe no rompa las placas antes de los 10 s del traje a cada rato (la
  simulación no lo cuenta). Mirar, traje por traje (con
  varios drones del mismo tipo fuera; el traje es el del tipo que más tienes): que el arma salga
  del brazo hacia el cursor y el dron del brazo apunte; el Scout tuerce un poco; la minigun acelera
  al mantener y frena al soltar; el arco Tesla salta y electrifica; la bola de plasma estalla al
  tocar, en pared o al segundo y quema; el Rail carga (la barra dice "charge N%") y el rayo
  atraviesa la fila sin pasar paredes; el Omega dispara ráfagas de tres. La armadura: el Scout corre
  y salta más, el Rail va más lento; con el Tesla o el Plasma, que el que te golpea reciba la
  descarga o el estallido; con el Repeater, que la chatarra siga cayendo. Que el daño no se dispare
  ni se quede corto (lo fija la simulación del paso 9). En multijugador: el brillo y los drones
  pegados en el otro jugador.
- **P2 · Los drones y la legión pegaban con los bonos de invocación DOBLES** (arreglado 2026-12-10,
  paso 8 del Tech Summoner; sin jugar). El kit de dron y el bastón de la legión daban a su esbirro el
  daño que ya traía los bonos, y el esbirro los sumaba otra vez (con +50 % de daño de invocación, un
  dron pegaba x2,25). Ahora usan el daño del ítem, como ExampleMod. **El Advanced Summoner nota el
  cambio:** con equipo, su legión pega menos que antes en el juego (las pruebas de DPS miden sin
  bonos y no cambian). Mirar con el DPS Meter que los drones y la legión pegan lo que dicen.
- **P3 · Los drones disparan siempre; las parejas vanilla, no** (2026-12-10, paso 8): un dron se mide
  contra una invocación vanilla pegando al ritmo máximo que le deja su reloj, que una invocación que
  embiste casi nunca alcanza. Un dron dispara a distancia sin perder tiempo, así que en el juego puede
  quedar algo por encima. Lo mismo pasa con la legión y las criaturas. El dueño lo mide con el DPS
  Meter.
- **P3 · Queda crítico de invocación falso en la rama Shadow** (visto 2026-12-10, paso 5 del Tech
  Summoner): "Wraith Form" da +8 % de crítico de invocación y los esbirros no hacen críticos. Es del
  Necromancer (subclase a medias); arreglarlo cuando se rehaga su rama.
- **P3 · La WILD HUNT no hace nada contra un jefe solo** (2026-12-09, visto en la simulación): durante
  la forma no muere ninguna presa, así que no se repite. Es la keystone de las multitudes y de los
  jefes con esbirros. Si el dueño quiere que también pese contra un jefe solo, hay que darle otro
  giro (no se tocó).
- **P2 · Los látigos de antes del Muro pegan de más** (2026-12-08, visto al medir el paso 8). Son de
  cualquier Invocador: Leather Lash 1,15x el Leather Whip, Thorn Lash 1,47x el Snapthorn, Bloodfang
  1,38x el Spinal Tap y Molten Lash 1,35x el Firecracker (daño x golpes por segundo, vanilla
  1.4.4.9). Bajo el tope de 1,7x (D-025), pero por encima de la ventana 0,85-1x de las demás armas.
  **Decide el dueño** si se bajan (no se tocaron).
- **P1 · La Ascensión del Advanced Summoner, sin jugar** (paso 1, 2026-12-06). Mirar: que la
  barra suba solo mientras las invocaciones golpean (no con el látigo), unos 20 s con todos los
  huecos llenos (paso 6) y el doble de rápido sobre el enemigo marcado; que baje despacio al parar; que el
  eco salte a otro enemigo (o al mismo si está solo) y que no se dispare de más con invocaciones
  muy rápidas; el brillo detrás de las invocaciones de vanilla (que no tape ni se vea raro en
  centinelas o gusanos como el Stardust Dragon); que las del mod crezcan sin salirse de su sitio;
  REST 15 s (12 tras Plantera, 10 tras el Moon Lord); los escalones de Plantera (2 ecos, 7 s) y
  Moon Lord (8 s, x1,3, eco del 40 % y las ráfagas finales); y en
  multijugador, que el otro jugador vea el brillo.
- ~~**P2 · Advanced Summoner, textos viejos hasta su paso**~~ **RESUELTO (2026-12-06):** la rama
  (paso 2), el set Legion Regalia (paso 3) y los accesorios (paso 4) ya dicen lo que hacen.
- **P1 · La rama Fusion, sin jugar** (paso 2, 2026-12-06). Mirar: que una partida con los nodos
  viejos recupere sus puntos al cargar; que los 4 huecos salgan en ARMY solo siendo Advanced
  Summoner (con otra subclase del Invocador, no); "x2.5" con Herald's Mark; que el eco salte a 3
  con Choir of Echoes tras Plantera y que Endless Chorus no llene la pantalla de ecos; Rippling
  Echo (un eco que mata salta otra vez, una sola vez); Echoing Lash con el látigo; "GLORY" tras la
  Ascensión con Fading Glory; First Light antes del Moon Lord; ETERNAL HOST (la barra cuenta más
  segundos al matar, como mucho +3 s, el descanso sigue entero y al acabar la barra queda al 25 %);
  y en multijugador, que el otro jugador vea el brillo durante los segundos de más.
- **P1 · Las armaduras del Advanced Summoner, sin jugar** (paso 3, 2026-12-06). Mirar: que las
  recetas salgan en su etapa (Herald con adamantita o titanio y seda; Ascendant tras Golem); que
  las piezas den huecos y daño a cualquier Invocador, pero el bono de set solo al Advanced Summoner
  (con el Beast Tamer o el Tech Summoner puestos, el set no hace nada); Herald: la barra más rápida
  y "x3" sobre el marcado ("x3.5" con Herald's Mark); Legion Regalia: la Ascensión dura 7 s en
  vez de 6 (escalón I) y los ecos pegan más; Ascendant: +2 en ARMY y que en la Ascensión se note
  la defensa ignorada contra enemigos duros. Y el arte: el gorro del Herald (que la cola por la
  nuca y el pelo se vean bien al andar) y los rayos de la corona del Ascendant en cada fotograma.
- **P1 · Los accesorios del Advanced Summoner, sin jugar** (paso 4, 2026-12-06). Mirar: que las
  recetas salgan (el Legion Standard ya no pide el Summoner Emblem; el Warlord's Banner tras
  Plantera; el Covenant of the Host en el Manipulador Antiguo); que una pieza no se pueda poner
  junto a otra que la contiene (el Sigil con el Standard, la Eternal Crown con el Covenant), en los
  dos órdenes; que el Overclock Governor de una partida vieja salga como Herald's Horn; el
  descanso de la Q 2 s más corto con el Banner (REST); los huecos en ARMY; y que la barra no se
  llene demasiado rápido con todo puesto (el paso 6 lo midió: se llenaba en 1-2 s; con la barra de
  20 s tarda 3-5 s con todo puesto y el jefe marcado).
- **P1 · El ajuste del paso 6 de la Ascensión, sin jugar** (2026-12-06,
  `tools/sim_advanced_ascension.ps1`). Mirar: que la Ascensión se sienta más rara pero más fuerte
  (un ciclo de unos 20-25 s), que marcar al jefe se note en la barra, y que tras el Moon Lord pegue
  de verdad (x1,3, eco del 40 %). Con el DPS Meter: la misma pelea pulsando la Q y sin pulsarla; la
  simulación espera +17 % al inicio de hardmode y cerca del doble tras el Moon Lord.
- **P1 · Los 7 bastones del Advanced Summoner, sin jugar** (paso 5, 2026-12-06). Mirar: que las
  criaturas den vueltas alrededor del enemigo y se lancen contra él por turnos (no todas a la vez),
  sin quedarse pegadas ni temblar; que entre embestida y embestida no hagan daño; cada firma (el
  fuego del Wisp, el doble del Spirit Soldier al cambiar de enemigo, el enemigo lento del Construct,
  las chispas del Golem, el Electrified del Sentinel, la carga larga del Phantom Lancer a través de
  una fila, la Shadowflame del Wraith); las recetas (el Phantom Reliquary tras Plantera; el
  Singularity Core ahora pide el Reliquary); el "ASCEND" del Fusion Whip una sola vez por barra
  llena; y el arte del relicario y del lancero. **Con el DPS Meter**, en su etapa: un bastón con
  siete criaturas vivas contra la invocación vanilla de la tabla (`SummonDpsSourceSmokeTest`) con
  los mismos huecos.
- **P2 · Dos números de los bastones por medir en el juego** (paso 5, 2026-12-06). (1) El par del
  Singularity Core es **provisional** (1,2 veces el Raven Staff): medir el Stardust Dragon y el
  Stardust Cell con el DPS Meter y fijarlo. (2) El Flinx, la Vampire Frog y la Spider de vanilla
  comparten **un solo reloj de golpe por tipo** sobre cada enemigo (`usesIDStaticNPCImmunity`, leído
  del `tModLoader.dll`): con el ejército completo contra un jefe solo, la legión les saca ventaja,
  aunque por hueco empaten. Decidir con el dueño si se mide así o se deja.
- ~~**P3 · Beast, "Alpha Beast" dice "+10% summon knockback" pero da +100 %**~~ **RESUELTO
  (2026-12-08):** la rama Beast se escribió entera (paso 6 del Beast Tamer, D-053): Alpha Beast se
  retiró con reembolso, y el nodo nuevo de empuje (Primal Might) da el +25 % que dice;
  `BeastBranchSourceSmokeTest` comprueba cada tarjeta contra el código.
- **P1 · La Descarga del Energy Gunner, sin jugar** (paso 1, 2026-12-05; números del paso 6).
  Mirar: que el rayo salga recto de la mano y se pare en las paredes; que la cifra de la barra
  coincida con el daño (6 golpes iguales a un enemigo quieto, menos su defensa; 8 con la Laser
  Rifle o Long Exposure, 9 tras el Moon Lord); que las armas SIGAN disparando mientras sale el rayo
  (paso 6) y que eso se vea bien; la Sobrecarga y su línea ardiendo tras Plantera; el barrido con
  el cursor tras el Moon Lord; y en multijugador, que el otro jugador vea el rayo y su giro.
- **P1 · El ajuste del paso 6 espera el visto bueno del dueño** (2026-12-05, D-051): las armas ya no
  se paran durante el rayo, el calor espera medio segundo, todas se llenan en 5 s, un rayo largo
  golpea más veces y la Descarga paga el 20 %. Sale de la simulación, no de jugar. Mirar el ritmo:
  una Descarga cada 4-5 s de fuego seguido; si se siente lento o rápido, se cambia
  `EnergyDischargeRules.FillSeconds` (y el calor de las armas con él; la prueba de DPS lo vigila).
- **P2 · Nunca descargar cuesta la mitad del daño antes del Moon Lord** (paso 6): quien no use la Q
  se sobrecalienta y espera. Es a propósito (la Q es la subclase, y la Energy Sidearm avisa con
  "READY"), pero un jugador nuevo puede sentir el arma floja. Tras el Moon Lord, sobrecalentarse
  ya no bloquea: "nunca descargar" iguala al arma, pagando 150-170 de vida por minuto en quemaduras.
- **P1 · La rama Energy, sin jugar** (paso 2, 2026-12-05). Mirar: que una partida con nodos
  viejos los pierda y recupere sus puntos al cargar; que las marcas de la barra se muevan con
  Capacitor (25 %) y Red Zone (85 %); MELTDOWN al llegar al 100 % (rayo solo, Sobrecarga, sin
  bloqueo, pero quema); Pressure Valve (que el estallido golpee y, en multijugador, que el daño
  llegue al servidor: usa `SimpleStrikeNPC` desde el cliente del dueño); Twin Coils (que el
  segundo rayo busque a otro enemigo y no tiemble la pantalla dos veces); Plasma Conduits
  (atraviesa bloques).
- **P3 · Overcharge con Long Burn:** quien compró el Overcharge VIEJO de Energy (1 punto) y además
  tiene Long Burn (Infinity) se queda con el Overcharge de Infinity (cuesta 6) sin pagar la
  diferencia: la lista de nodos no distingue de qué rama era. Caso raro (necesita las dos ramas
  en la misma partida); se deja así.
- **P1 · Las armaduras del Energy Gunner, sin jugar** (paso 3, 2026-12-05). Mirar: cómo se ven
  puestas el Coilwright y el Fusion Exo (de pie, andando, saltando; la lente de las gafas y el
  visor no deben parpadear), sus iconos a 1x; que con el Coilwright la marca dorada baje al 20 % y
  con el Fusion Exo la roja al 80 %; y que el bono no haga nada si no eres Energy Gunner.
- **P3 · Reactor Suit, material difícil:** pide 30 Plasma Cores, que tras los mecánicos solo
  sueltan las Meteor Heads (1 de cada 15); los marcianos (1 de cada 4) llegan después de Golem.
  Ya era así antes del paso 3. El paso 5 no tocó las recetas: sigue abierto.
- ~~**P2 · Energy Gunner, textos del calor viejo**~~ **RESUELTO (pasos 3 a 5, 2026-12-05):** el
  Reactor Suit (paso 3); los accesorios y el tónico Coolant Draught, que ya no anula el daño del
  sobrecalentamiento, solo lo parte a la mitad (paso 4); las 22 armas de energía (paso 5;
  `EnergySignaturesSourceSmokeTest` rechaza las frases viejas).
- **P1 · Los accesorios del Energy Gunner, sin jugar** (paso 4, 2026-12-05). Mirar: que el juego
  no deje llevar juntas las piezas de la familia (Rig con Array, Condenser con sus partes,
  Reactor Covenant con Eternal Sight o los otros covenants); que el sobrecalentamiento queme 15
  con la Plating y 8 con Plating + tónico; que con el Array lo guardado se enfríe más despacio; y
  la cifra "DISCHARGE" de la barra subiendo con el Condenser (+15 %) y el Covenant (+45 %).
- **P1 · Las 21 firmas y la Energy Sidearm, sin jugar** (paso 5, 2026-12-05). Mirar, arma por
  arma, que la firma se note (lista en `energy-gunner-discharge.md`, sección 7). Lo más dudoso:
  - **La gravedad** (Neutron Launcher, pozo del Singularity Rifle): que el tirón se sienta (no
    tira de lo que está detrás de una pared); que nunca mueva a un jefe; en multijugador lo hace el
    servidor (los otros clientes lo ven con el `netUpdate` cada 10 ticks: puede verse a saltos).
  - **Las cargas del Ion Rifle** las cuenta cada dueño en su copia del NPC: dos Energy Gunners
    sobre el mismo enemigo no suman sus cargas (cada uno ve las suyas). Aceptable de momento.
  - **La Beam Pistol** da +1 de calor y su daño por cada enemigo que atraviesa: en una multitud
    puede llenar la barra muy rápido. Ver si hay que bajar el +1.
  - **El aviso de la Sidearm** ("READY" y un sonido) debe sonar una vez al cruzar la marca dorada,
    no en cada disparo.
  - **Los daños se movieron mucho** para entrar en la ventana 0,85x-1x (Antimatter 150 → 254,
    Singularity 200 → 362, Stellar 260 → 443; Hyper Beam 60 → 34, Pulse Accelerator 42 → 25,
    Nova 120 → 81). Una partida en curso los nota al instante.
- **P3 · Energy Gunner, el cuerpo solo lo ve el dueño:** el calor no viaja por red, así que el
  vapor y las chispas del arma no se ven en la copia de otro jugador (el rayo sí). Si se quiere,
  sincronizar el porcentaje de calor con `SendClientChanges`.
- ~~**P2 · Yoyo Master:** renombrar su nodo "Weakpoint Detection"~~ **RESUELTO (2026-12-05):**
  ahora es **Taut String**. Una partida que lo compró con el nombre viejo lo conserva con el nuevo
  (`PassiveRegistry.RenamedPassives`, al cargar; sin reembolso y sin romper la cadena).
- **P3 · Yoyo Master, Taut String:** su tarjeta dice "+8% yoyo crit", pero el código da +8 % de
  daño (`YoyoMasterPlayer`, `SourceDamage`). Arreglarlo en la pasada del Yoyo Master.
- ~~**P2 · Arsenal de energía sin prueba de DPS**~~ **RESUELTO (2026-12-05):**
  `tests/EnergyDpsSourceSmokeTest.ps1`, con el tope de D-025 (1,7x la vanilla de su etapa, según
  la receta). Solo el Hyper Beam pasaba (1,89x el Megashark): bajó de 70 a 60 de daño (1,62x).
  ~~Para la pasada del Energy Gunner~~ **HECHO en el paso 5 (2026-12-05):** los textos dicen la
  etapa de su receta; las armas lentas que perforan subieron; la prueba pasó a la ventana del
  Gunslinger (0,85x a 1x) y todas quedan entre 0,92x y 1,00x.
- ~~**P2 · Arte:** la Training Pistol conserva el dibujo genérico de septiembre~~ **RESUELTO
  (2026-12-05):** redibujada con las armas del Gunslinger (`gen_items.ps1`, 18x11 de arte como la
  Flintlock). Además, el juego NO mostraba su dibujo: tomaba prestada el Alma del Ranger.
- ~~**P2 · Ocho armas de promoción mostraban otra textura**~~ **RESUELTO (2026-12-05):** la
  Training Pistol, el Longbow, la Resonant Crossbow y la Energy Sidearm mostraban el Alma del
  Ranger; la Impact Mace, un escudo; la Rage Cleaver y la Practice Yoyo, el guantelete del Fighter;
  el Arcane Focus, un bastón. Ahora cada una muestra su propio PNG, y
  `ResourceTexturePathsSourceSmokeTest` lo exige.
- **P2 · Sprites de promoción pequeños:** la Energy Sidearm (67 % de la Flintlock) y la Practice
  Yoyo (60 % de la Wood Yoyo) son las formas genéricas de su familia. Redibujarlas en la pasada de
  su subclase. La Resonant Crossbow da aviso de ruido (48 %).
- ~~**P2 · `WeakPointBurst` usa prestada la textura del puñetazo**~~ **NO ES UN FALLO
  (2026-12-05):** es un área de golpe invisible (`PreDraw` devuelve `false`); lo que se ve son
  las partículas. Carga una textura solo porque tModLoader lo exige, igual que otros cinco
  proyectiles invisibles del mod (`FistBurst`, `TitanShockwave`…).
- **P2 · La Training Pistol no tiene descripción** (`Tooltip: ""` en `en-US.hjson`).
- **P2 · Sprites a mejorar** (auditoría con `tools/sprite_check.ps1`, 2026-12-04: 337 iconos sin
  armaduras, 48 con avisos; reglas en la skill `eternia-sprites`):
  - *Piezas flotando sueltas:* ~~las bobinas de los tres railguns y las patas de Command Chip y
    Prototype Learning Module~~ **RESUELTO (2026-12-04)**. ~~Soul Ascension, Gale Scepter, Storm
    Orb, Construct Core, Fusion Matrix, Sentinel Beacon, Singularity Core~~ **RESUELTO
    (2026-12-05):** 0 sueltos medidos.
  - *Poco contraste, se ven apagados:* ~~Nullsteel Reaver (0,17)~~ **RESUELTO (2026-12-04)**.
    ~~Thorn y Revenite Lash, Apprentice Wand, Primal Totem, Starlit Wand, Revenite Scepter,
    Resonant Crossbow~~ **RESUELTO (2026-12-05):** ahora de 0,45 a 0,57 (vanilla: 0,37-0,86).
  - ~~*Los 18 látigos tienen la misma silueta de lupa*~~ **RESUELTO (2026-12-05):** mango y
    cordón en S como vanilla (`WhipCoilPath` en `sprite-kit.ps1`), con una marca por familia.
  - ~~*Contorno claro:* Damaged Circuit, Nightfall Barrier, Primal Totem, Primal
    Convergence~~ **RESUELTO (2026-12-05)** (Nightfall Barrier: el disco de sombra era del
    color del contorno, 0 % → 81 %; ahora lleva corona). Los demás son estilo, ver la skill:
    Soulforged Greatsaber, Crimson Requiem y los tres puñetazos (lo que brilla), Crimson
    Reliquary (vidrio, como las pociones de vanilla) y Primordial Covenant (gemas en el borde).
  - *Sombreado de almohada:* Bonewarden Sabre, Molten Gutripper, Thornrender: vanilla hace lo
    mismo en sus espadas curvas (Muramasa +0,95). Glacial Shield: el rombo de hielo del centro
    brilla a propósito. Se dejan.
  - *Estilo, no error* (lista completa en la skill `eternia-sprites`): la luz de las katanas, el
    ruido de la Scrap Pistol, el contorno claro de lo que brilla, las chispas de las
    animaciones, el poco contraste de los proyectiles de energía, los cascos con cresta.
  - ~~Falta pasar las armaduras~~ **HECHO (2026-12-05):** iconos medidos; arreglados Carnifex
    (0,32 → 0,48) y el halo de Legion Regalia. Las hojas puestas solo cambiaron de color.
  - **Sin ver en el juego:** todo lo anterior (ver `PRUEBA_0.9.md`).
- **P2 · Textos de la interfaz** que siguen escritos en el código y no en `en-US.hjson`.
- **P3 · Paneles de abajo a la izquierda:** cada uno usa su propio margen fijo; falta un ayudante
  común en `EterniaUI`.
- ~~**P3 · Aviso de compilación** en `Content/Players/HeldItemOnBackLayer.cs:80`.~~ **RESUELTO
  (2026-12-04):** `createTile > -1` (-1 = "no coloca nada"); compila sin avisos.
- ~~**P3 · Lector de números de vanilla:** las herramientas `ilitems`/`ilstore` se perdieron (vivían
  en una carpeta temporal).~~ **RESUELTO (2026-12-06):** rehecho dentro de `tools/xnbdump`
  (`--itemstats`, `--projstats` e `--il`); lee el código de vanilla sin ejecutarlo. Comprobado con
  los arcos de `BowDpsSourceSmokeTest` (Iron Bow 8/28, Demon Bow 14/25, Tsunami 53/24).
- **P3 · Documentos viejos con datos desactualizados:** `gameplay-systems.md` (el Invocador aún
  lista al Nigromante), `technical-architecture.md` (datos de guardado de julio) y
  `testing-verification.md` (habla de 49 pruebas).

## Decisiones que esperan al dueño

- ~~¿La corrección de las invocaciones va en la 0.11.2?~~ **NO: todo sale como 0.12 (2026-12-26)**, y la 0.11.2 ya no hace falta. La 0.11.2 preparada solo trae el icono del Eterno, y en la versión
  pública el Beast Tamer, el Advanced Summoner y el Tech Summoner no tienen invocaciones. Son 5 archivos y unas 10 líneas; ya
  probado en una copia. Recomendado: sí, antes de subirla.
- ~~**¿Las criaturas suben de nivel con cualquier Invocador? (2026-12-27.)**~~ **SÍ ("haz todo", 2026-12-27):** D-100. Antes solo ganaban experiencia si eres Beast Tamer; el dueño vio que las suyas
  matan y no suben (su personaje aún no tiene subclase).
- ~~**¿Le gusta el Prototype-02 completo? (2026-12-27.)**~~ **SÍ ("si hazlo", 2026-12-27):** en el juego, D-097.
- **¿Se borran los ataques viejos de los Prototipos? (2026-12-27.)** *(Corregido el mismo día: no se puede borrar la lista entera.)* El 02 ya no usa la
  lista compartida de `PrototypeBoss` (embestida, plasma, lanza, drones, latigazo), pero el **01 todavía dispara** varios (en el banco, el de Mago:
  `PrototypePlasmaBolt`, `PrototypeClawSlash`, `PrototypeChainLash` y `PrototypeSoulWisp`). Lo que solo era del 02 habría que mirarlo uno a uno.
  No estorban.
- **¿Qué pasa con la rareza del arma que se gasta? (2026-12-26.)** Cada arma nueva saca la suya al azar, así que una Legendary gastada
  en la siguiente se pierde. Opciones: dejarlo así; o que la nueva herede la de la vieja con un escalón menos.
- ~~¿Le entramos al **Energy Gunner** como siguiente subclase?~~ **SÍ (2026-12-05):** D-051.
- ~~**Efectos de jugador puestos a enemigos:** ¿se arreglan los 16 que quedan?~~ **SÍ (2026-12-06):** arreglados.
- **Advanced Summoner tras los mecánicos (+44 %):** la simulación del paso 6 deja la Ascensión a
  la par de las hermanas en todas las etapas menos esa (Gunslinger +16 %, Archer +30 %, Energy
  +20-28 %). Lo que la sube son los nodos del medio de la rama (Exaltation, Deep Echo, Short
  Vigil: 5-7 puntos cada uno) y tres piezas de Ascensión a la vez (Legion Regalia, Standard y
  Horn); con solo los primeros nodos sería +27 %. ¿Se deja (la rama paga, D-017) o se bajan esos
  nodos o piezas? (`docs/advanced-summoner-ascension.md`, sección 9, paso 6.)
- **Advanced Summoner, el Flinx, la Vampire Frog y la Spider de vanilla** comparten un reloj de
  golpe por tipo: con el ejército completo contra un jefe, la legión les saca ventaja aunque por
  hueco empaten (P2 de arriba). ¿Se mide así o se deja?
- ~~**Domado:** ¿hace falta LLEVAR su comida para rendir a una criatura?~~ **SÍ (2026-12-07):** se queda (D-053).
- ~~**Establo:** ¿se queda el botón RELEASE?~~ **SÍ (2026-12-07):** el dueño dejó la decisión a Claude
  ("haz lo más conveniente"); se queda, con dos clics, porque el Establo tiene tope (60).
- **Establo: las cifras de los niveles** (+3 % por nivel, 100 x L x L de experiencia, techo 10 antes
  del Muro) son provisionales hasta la simulación (paso 9).
- ~~**Domado:** ¿se borran los archivos del sistema viejo?~~ **SÍ (2026-12-07):** borrados las 6
  bestias, su base, sus PNG, su parte de `gen_summons.ps1` y `BeastTameRegistry.cs`; los 6 bastones
  quedan como recuerdo.
- **¿Cuándo se publica la 0.10?** Ya lleva tres subclases terminadas (Energy Gunner, Advanced
  Summoner y Beast Tamer, 2026-12-09) y 12 efectos arreglados, nada jugado todavía.
- **Puntos por nivel:** ¿se ajustan a lo que dicen las simulaciones?
- **Armas de puño:** ¿pasada de balance contra vanilla?
- **Keystones:** ¿el +25 se queda?
- **Rendimientos decrecientes** en stats: ¿sí o no?
- **#dev-log del Discord:** ¿conectar el webhook de GitHub? (la URL va solo al portapapeles).
- ~~**Látigos:** ¿rediseño la silueta de los 18?~~ **HECHO (2026-12-05).**
- **Proyectiles por arma:** las tres familias que cambian de dibujo según el arma (`ManaBolt` del
  Infinito, `CurseBolt` del Maldito, `ElementalArsenalBolt` del Elementalista: 46 dibujos) ya
  giran, tiemblan y dejan estela por código, pero no tienen frames. ¿Se animan también? Es
  trabajo largo: un diseño de 4 frames por dibujo y que su `PreDraw` lea el frame.
- **Plugin de Aseprite** (OpenScaleOrg, trae 5 de las skills pedidas: pixel-art, pixel-animation,
  pixel-dithering, sprite-export, aseprite-live): ¿instalarlo? Necesita instalar `uv` (Python),
  un servidor con 125 herramientas y una extensión en Aseprite (`D:\aseritee\build\bin`) que pide
  acceso a red. Y choca con D-028: el arte del mod sale de scripts, no se dibuja a mano. Sin
  instalar (2026-12-04).

## Riesgos

- **El disco C: anda justo de espacio** (se llenó por completo el 2026-12-04; tras liberar quedaron
  4,4 GB). Sin espacio fallan la compilación, git, OneDrive y el juego. Si un comando falla sin
  motivo claro, revisar primero el espacio libre.
- **La carpeta del mod está dentro de OneDrive.** OneDrive puede bloquear archivos mientras
  sincroniza (falla la compilación con "archivo en uso") o crear copias en conflicto. Si pasa,
  pausar OneDrive mientras se compila.
- ~~**240 commits sin subir a GitHub.**~~ **RESUELTO (2026-12-04):** `git push` con el sí del
  dueño; la rama `soul-penalty-english-townnpc` quedó al día en GitHub (`b72e0e7`).
- **tModLoader se actualiza solo por Steam** (pasó de 2026.8.3.0 a 2026.10.3.1). Una actualización
  puede cambiar métodos. Tras cada actualización: compilar y abrir el juego.
- **tModLoader reescribe `en-US.hjson` al cargar.** Si esas líneas automáticas entran en un commit,
  ensucian el historial. Nunca añadirlas a un commit.
- **Las pruebas revisan el código, no el juego.** Algo puede pasar las 184 y fallar al jugar.
- **Discord:** publicar o borrar no se deshace del todo. Todo es simulación hasta el sí del dueño,
  nunca se borran mensajes y el token no sale de `%USERPROFILE%\.eternia`.
- **Multijugador:** lo visual que otros ven de ti (aura del Guardián, funda en la espalda) usa
  datos locales y puede no verse en los demás. No afecta al juego.

## Pulido de las 4 nuevas: revisión de código (2026-12-10, a medias)

El dueño eligió pulir primero los bugs de las cuatro subclases nuevas; las 6 a medias quedan para
después. Revisados: TechSummonerPlayer, DroneMinion, SuitWeapon, DroneMissile, ScrapSystem,
EnergyShooterPlayer, AdvancedSummonerPlayer (+ paquete Ascension), AscensionEcho, TamingGlobalNPC
(+ paquetes Tame*), TamedCreatureMinion (vida, golpes, disparos), BeastTamingPlayer, BeastTamerPlayer.
Falta: StableUI (a fondo), LegionMinion, EnergyDischarge, OverloadDrop, PlasmaOrb/TeslaArc/RailBeam,
MythicCreature/MythicShot, las armaduras y accesorios. Hallazgos, SIN arreglar todavía:
- **P2 · Sobrecalentar da invulnerabilidad** (Energy Gunner, desde julio): `Overheat()` usa
  `Player.Hurt`, que da ~0,7 s de inmunidad, se puede esquivar (las placas del Tech, un Black Belt)
  y resta defensa aunque el comentario dice "true damage". Con MELTDOWN pasa a menudo. Propuesta:
  restar la vida a mano (`statLife`, `KillMe` si llega a 0, sincronizar la vida) sin inmunidad.
- **P3 · Domar con el Establo lleno:** si dos criaturas se doman a la vez y el Establo se llena,
  la segunda desaparece y el mensaje dice igual "joined your stable" (`BeastTamingPlayer.ReceiveTame`).
- **P3 · Visual en multijugador:** la explosión de respuesta de las placas del Missile se ve del
  tamaño pequeño en las pantallas de los demás (`DroneMissile.AI`, rama `!shown`).
- **P3 · Comida gastada sin respuesta:** en multijugador la comida se gasta aunque el servidor
  rechace la comida (la criatura ya despertó).
