# Una identidad por arma (2026-12-23)

El dueño: "quiero que este mod se sienta diferente pero con la esencia del terraria ... quiero que
cada arma no se sienta otra arma de la subclase si no que se sienta una identidad por arma ... una
idea con animes que hay o manwhas o otros videojuegos explota tu creatividad".

**Estado (2026-12-24): hechas la muestra de siete, las 21 espadas y los 13 puños (D-077 y D-078), sin jugar.** De la muestra:
Quicksilver Fang, Bonewarden Sabre, Exsanguinator, Prospector's Gauntlets, Book of Collapse, Vortex Ripper y
Molten Lash. Después, "sigue con las demas armas": las 18 espadas que faltaban. Lo que quedó en cada una lo
dice el comentario de su clase. **Las otras 152 armas y las 48 armaduras siguen siendo propuesta**; siguen
los escudos. La propuesta se ve animada, con los dibujos reales y un
buscador, en `docs/identidad-armas.html`. Sigue a `docs/estudio-armas.md` (D-069).

## 1. El fallo, medido en el código

- Las **20 espadas** hacen el mismo combo: abajo, arriba y remate, y las 20 alargan el remate igual
  (1,4). Cambia el dibujo que sale al final, no la forma de pelear.
- De las 212 armas, solo **4** tienen un segundo ataque propio con clic derecho: Sanguine Cleaver,
  Chatterbox, Elemental Sage Scepter y Thorn Lash. (Los grimorios del Nigromante comparten uno.)
- Los 13 puños comparten puñetazo, los 13 escudos el aura, y arcos y armas de fuego solo disparan:
  su firma cambia **qué pasa al acertar**, no **qué haces tú**.

## 2. Qué enseñan los demás

| Fuente | Lo que sirve |
|---|---|
| [Starlight River](https://starlightrivermod.wiki.gg/wiki/Weapons) (26 armas leídas) | Un truco físico por arma: varillas que se clavan, un gancho que te acerca, una campana que solo suena si la golpeas, un enemigo empalado que arrolla a otros |
| [The Stars Above](https://starsabovemod.wiki.gg/wiki/Weapons) (10 leídas) | Cada arma homenajea a un personaje y copia **cómo pelea**, no solo su aspecto. Moverte es parte del arma. El poder tiene un coste |
| [Spirit](https://spiritmod.wiki.gg/wiki/Weapons) | Cadenas que se enchufan y electrifican; minas que detonas tú |
| [Thorium](https://thoriummod.wiki.gg/wiki/Mj%C3%B6lnir), [Mod of Redemption](https://modofredemption.wiki.gg/wiki/Guard_Points) | Lanzar y recuperar con un segundo modo de defensa; guardias que cada tipo de arma rompe distinto |
| Calamity (13 armas, `estudio-armas.md`) | Movimiento propio, carga visible, remate grande |
| Bloodborne, Monster Hunter, Devil May Cry, anime y manhwa | La transformación también golpea; medidores que se llenan y se gastan; una sola imagen que recuerdas |

No se pudieron leer Terraria Overhaul (su página no existe en esa wiki) ni las listas completas de
Thorium y Redemption. No están estudiados "todos los mods": son los que mejor resuelven este problema.

## 3. Las reglas de una identidad

1. **La prueba de la silueta:** si tapas el dibujo y el color, el movimiento todavía dice qué arma es.
2. **Tres respuestas por arma:** su gesto (cómo se mueve), su decisión (qué eliges tú) y su imagen
   (el cuadro que recuerdas).
3. **Sale de su propio dibujo** (D-029): la Exsanguinator es una jeringa, así que extrae e inyecta.
4. **Ningún gesto se repite.** Una prueba automática lo vigilará.
5. **Crece con la etapa:** al empezar, una sola idea; en hardmode, dos; al final, un medidor y su suelta.
6. **Inspirado, no copiado:** ni nombres, ni dibujos, ni sonidos de otras obras.
7. **La subclase sigue mandando:** sangrado, Combo, Concentración, puntos débiles, calor y Mando
   funcionan igual; el gesto los alimenta.
8. Lo de siempre: menos de 1,7x el DPS de vanilla (D-025), como mucho 3 destellos por segundo, y en
   multijugador el dueño del arma decide y los demás lo ven.

## 4. Cómo se hace

- **Espadas:** `HeldSwing` deja de tener un combo fijo. Cada espada declara su lista de movimientos
  (tajo, estocada, giro, salto, lanzamiento), con su curva, su ritmo y su paso adelante.
- **El resto:** `HeldWeapon` gana tres estados comunes (mantener, soltar, clic derecho) y cada arma
  pone su proyectil y su gesto. Los medidores se dibujan junto al jugador, como la gota carmesí.
- **Peso:** el arma se frena 2-4 cuadros al impactar (solo ella, nunca el mundo), el cuerpo se
  inclina, y el temblor queda para lo grande.
- **Armaduras:** el efecto de `ArmorSetLooks` pasa a responder a lo que hace el jugador.
- **Orden:** primero la muestra animada (7 armas); después, por familias, un commit cada una.

**Riesgos a vigilar:** las armas que mueven al jugador (que no sirvan para volar sin fin), las que
anulan o devuelven golpes (con enfriamiento), las que agarran enemigos (nunca jefes) y las que
siguen el cursor (hay que enviarlo por red).

**Fuera por ahora:** 23 armas de subclases sin terminar o recuerdos de bestias que ya no invocan.

## 5. Las 189 armas

### Espadas (Guerrero) — HECHAS (2026-12-24), sin jugar

Cambios al programarlas: el Titans Gutcleaver también salta desde el suelo; la Dread Reaver arrastra con
cada tajo; el Silverlight Rapier vuelve a atravesar cada segundo y medio.

| Arma | Gesto | Cómo se juega | Idea de |
|---|---|---|---|
| Training Blade | Tajo dirigido | El tercer golpe depende de adónde apuntas: arriba levanta al enemigo, al frente lo empuja, abajo lo clava contra el suelo. | Esgrima de manual; Tombsmasher (Starlight River) |
| Serrated Iron Blade | Sierra trabada | Mantén pulsado: la hoja se queda clavada y sierra al enemigo. Suelta: la arrancas de un tirón y abres la herida. | Chainsaw Man, Bloodborne |
| Silverlight Rapier | Solo estocadas | Nunca hace tajos: una ráfaga de estocadas rectas. Clic derecho: atraviesas al enemigo y quedas a su espalda. | Asuna (Sword Art Online) |
| Hunters Warblade | Arma que se transforma | Clic derecho en mitad del combo: pasa de machete corto y rápido a hoja larga y lenta, y el cambio también golpea. | Armas con truco de Bloodborne |
| Bonewarden Sabre | Hoja de vértebras | La espada se desarma en huesos y se estira como un látigo rígido que dobla esquinas. Mantén para dejarla estirada. | Renji (Bleach), Ivy (Soulcalibur) |
| Corruptors Ripper | Agarre invertido | Se empuña al revés: cortes bajos y pegados. Clic derecho: dejas las fauces en el suelo como una trampa que muerde. | Ninjas de Naruto |
| Thornrender | Sembrar y florecer | Cada golpe planta una espina en el enemigo. Clic derecho: todas florecen a la vez; cuantas más, más grande. | Kurama (Yu Yu Hakusho) |
| Molten Gutripper | Hoja al rojo | Mantén: la hoja pasa de roja a blanca. Suéltala en blanco y parte el suelo; si te pasas, se enfría. | Rengoku (Demon Slayer) |
| Revenite Cleaver | Al compás del corazón | La hoja late. Golpear justo en el latido pega más y acelera el pulso; fallar el ritmo lo calma. | Hi-Fi Rush |
| Quicksilver Fang | Metal líquido | La hoja cambia de forma según la distancia del cursor: daga de cerca, espada a media distancia, lanza de lejos. | Mercurio de Fate/Zero |
| Sanguine Cleaver | Peso enorme | Mantén para cargarla sobre el hombro en tres niveles; el cuerpo se inclina y el suelo cruje. Suelta: guillotina. | Guts (Berserk), Monster Hunter |
| Hallowed Bloodletter | Tres posturas | Clic derecho cambia de alma: Fuerza (tajos amplios), Vista (estocadas largas) o Pavor (giros). Cada una con su combo. | Respiraciones de Demon Slayer, Nioh |
| Chlorophyte Hemoblade | Disco que gira | La sueltas girando y se queda serrando donde apuntas mientras mantienes; al soltar vuelve y corta de regreso. | Sango (Inuyasha) |
| Dread Reaver | Siega hacia dentro | El tajo va de fuera hacia ti y arrastra a los enemigos. A quien le queda poca vida, el remate lo cosecha. | Soul Eater |
| Titans Gutcleaver | Caída de titán | En el aire, clic derecho: caes con la hoja por delante. Cuanto más alto, mayor el cráter. | Shingeki no Kyojin, martillo de Monster Hunter |
| Crimson Requiem | Hoja hecha pétalos | Clic derecho: la espada se deshace en cien cuchillas de sangre que siguen el cursor. La campana las llama de vuelta. | Byakuya (Bleach) |
| Exsanguinator | Extraer e inyectar | Es una jeringa: cada estocada saca sangre y llena el tubo. Clic derecho: la inyectas toda, y el enemigo estalla por dentro. | Cazadores de Bloodborne |
| Nullsteel Reaver | Corte a distancia | El filo entra por una grieta y sale donde apuntas: golpea detrás de escudos y esquinas. | Obito (Naruto) |
| Soulforged Sabre | Desviar disparos | Si tu tajo toca un disparo enemigo, lo devuelve hacia el cursor. Cada devuelto carga la hoja. | Metal Gear Rising |
| Soulforged Greatsaber | Espada con gatillo | Pulsa clic derecho justo al impactar: gastas una celda de alma y el golpe estalla. Tres celdas; se recargan pegando. | Squall (Final Fantasy VIII) |
| Bloodletter Blade | Pagar con sangre | Clic derecho: das un poco de tu vida y la hoja crece con tu sangre unos segundos. | Choso (Jujutsu Kaisen) |

### Puños (Peleador) — HECHOS (2026-12-24), sin jugar

Cambios al programarlos: el gesto de los Padded Fists depende de la distancia (codo pegado, rodilla a unos
pasos), no solo del orden; en los Iron Knuckles la quietud se cuenta en tres respiraciones; la fila de hielo de
los Mythril sale con clic derecho y cierra con un pico tan alto como apuntas; los puntos de los Plaguebringer
estallan a los dos segundos y medio; los brazos de la Eternal Fury son tres pares (a 3, 6 y 10 de Furia).

| Arma | Gesto | Cómo se juega | Idea de |
|---|---|---|---|
| Padded Fists | Puño, codo, rodilla | Cada golpe del combo usa otra parte del cuerpo y llega a otra distancia; el tercero es el rodillazo. | Muay thai (Kengan Ashura) |
| Training Gauntlet | Boxeo | Es un guante de boxeo: uno, dos y gancho. Clic derecho: esquivas inclinándote, y el contragolpe pega más. | Hajime no Ippo |
| Iron Knuckles | Un solo golpe | Quédate quieto y mantén: un único puñetazo recto que atraviesa a toda la fila. | Saitama (One-Punch Man), karate |
| Prospectors Gauntlets | Moneda al aire | Clic derecho: lanzas una moneda. Golpéala y sale disparada al enemigo más cercano; con varias, rebota de una a otra. | Misaka (Railgun), ULTRAKILL |
| Thornfist Gauntlets | Garras que trepan | Clic derecho: saltas sobre el enemigo y te enganchas para desgarrarlo. Saltar te suelta con una patada. | Wolverine, Monster Hunter |
| Molten Knuckles | Lluvia de golpes | Mantén: ráfaga imparable que calienta los puños. Suelta: gancho ascendente que prende todo el calor. | Jotaro (JoJo) |
| Bloodfeast Gauntlets | Agarre y lanzamiento | Clic derecho: agarras a un enemigo pequeño y lo estrellas contra otros. A los jefes los muerdes. | Baki, lucha libre |
| Mythril Brawlers | Puño contra el suelo | Golpeas el piso y sube una fila de picos de hielo que avanza hacia el cursor. | Todoroki (My Hero Academia) |
| Hallowed Knuckles | Destello exacto | Tras cada impacto brilla un instante el puño. Golpear en ese instante desata un destello; encadenarlos sube el daño. | Destello Negro (Jujutsu Kaisen) |
| Nightfall Gauntlets | Tu sombra pelea | Tu sombra se pone al otro lado del enemigo y repite cada puñetazo un momento después. | Solo Leveling, Puño Divergente |
| Plaguebringer Fists | Puntos de presión | Cinco toques rápidos en cinco puntos. No pasa nada... y tres segundos después, estalla. | Hokuto no Ken |
| Luminite Knuckles | Atraer y repeler | Izquierdo atrae, derecho repele. Usar los dos seguidos sobre el mismo enemigo los hace chocar. | Gojo (Jujutsu Kaisen), Pain (Naruto) |
| Eternal Fury | Brazos de titán | Cada nivel de Furia te da otro par de brazos de energía, hasta seis, y todos golpean contigo. | Asura's Wrath, Netero (Hunter x Hunter) |

### Escudos (Guardián) — HECHOS (2026-12-24), sin jugar

El aura sigue siendo de todos (clic izquierdo mantenido); el gesto va encima, con el clic derecho, y no la
apaga salvo que el escudo deje el brazo. Cambios al programarlos: las fauces del Corrupt descansan seis
segundos entre presa y presa; la cúpula del Holy dura ocho segundos y rompe disparos pequeños; el Nightfall
sale detrás del enemigo más cercano al cursor; la Marea lanza una luna llena; los cuatro cuartos del Aegis
son cuatro pétalos.

| Arma | Gesto | Cómo se juega | Idea de |
|---|---|---|---|
| Wooden Shield | Empellón | Clic derecho: un empujón corto que aparta y abre hueco. | Lo básico, bien hecho |
| Training Shield | Parada exacta | Levantarlo justo antes del golpe lo anula y lo devuelve. | Sekiro |
| Iron Shield | Escudo lanzado | Clic derecho: lo lanzas y rebota entre tres enemigos. Mientras vuela, no tienes aura. | Capitán América |
| Corrupt Shield | Escudo que muerde | Quien te golpea de frente queda atrapado en sus fauces unos segundos. | Mimics de Dark Souls |
| Glacial Shield | Deslizarse | Clic derecho en movimiento: te subes al escudo y te deslizas, arrollando y dejando hielo. | Zelda: Breath of the Wild |
| Ember Shield | Volcán | Clic derecho: lo estampas en el suelo y sube un anillo de fuego que crece con los golpes que aguantaste. | Endeavor (My Hero Academia) |
| Holy Shield | Plantar el muro | Clic derecho: lo clavas en el suelo y queda una cúpula para tus aliados mientras tú peleas a mano. | Reinhardt (Overwatch) |
| Mythril Bulwark | Diapasón | Cada golpe que recibe lo hace vibrar. Clic derecho: suelta toda la vibración en una onda hacia delante. | Black Panther |
| Hallowed Bulwark | Espejo | Los disparos que recibe de frente salen convertidos en rayos de luz hacia el cursor. | Reflejos de Zelda |
| Nightfall Barrier | Paso de sombra | Clic derecho: te hundes tras el escudo y sales al otro lado del enemigo. | Shikamaru (Naruto) |
| Plaguebringer Wall | Muro vivo | Clic derecho: crece una pared de raíces que cierra el paso y se come a quien la toca. | Yamato (Naruto) |
| Luminite Barrier | Marea | El aura sube y baja como la marea. Soltar en la cresta lanza una ola lunar completa. | Barbablanca (One Piece) |
| Eternal Aegis | Cuatro cuartos | Cada golpe parado enciende un cuarto del escudo. Con los cuatro, se levanta una muralla de luz que estalla. | Rho Aias (Fate) |

### Bastones de los elementos (Elementalista y Mago) — HECHOS (2026-12-24), sin jugar

Cambios al programarlos: el Ember Spark cuelga hasta cuatro polvos con el clic derecho y chasquea con el
izquierdo; la nube del Storm Orb sigue al cursor, se carga con cada rayo que acierta y el clic derecho gasta la
carga; al fénix lo revive el siguiente que pasa por encima del huevo; el Seismic cava hacia el cursor y sale como
una corona de roca al soltar (no una fila de pilares); el Granite Core lanza la piedra más vieja si ya tiene cinco;
en el Grimorio, el clic derecho pasa la página; el tornado no recoge objetos del suelo.

| Arma | Gesto | Cómo se juega | Idea de |
|---|---|---|---|
| Apprentice Wand | Dibujar el hechizo | Mantén y traza una línea corta con el cursor: el disparo sigue tu trazo. | Witch Hat Atelier |
| Elemental Apprentice Staff | Peloteo | Tu esfera vuelve tras golpear; devuélvela a tiempo y crece hasta tres veces. | Príncipe del Tenis |
| Ember Spark | Chasquido | Un clic esparce polvo de brasa; el siguiente chasquea los dedos y arde todo el polvo. | Roy Mustang (Fullmetal Alchemist) |
| Spark Rod | Petardos | Lanza petardos que ruedan, rebotan y estallan; uno puede encender a los otros. | Bakugo (My Hero Academia) |
| Magma Tome | Verter lava | Mantén para derramar magma que corre por el terreno, baja escalones y se queda ardiendo. | Akainu (One Piece) |
| Phoenix Staff | Ave que renace | Guías al fénix con el cursor. Al morir deja un huevo; si lo golpeas, renace más grande. | El fénix de siempre |
| Boreal Staff | Lanzas en espera | Mantén: lanzas de hielo aparecen flotando a tu alrededor. Suelta y salen todas. | Frieren |
| Glacial Scepter | Muro y quiebre | Levantas un muro de hielo que frena; golpéalo tú y revienta en esquirlas hacia delante. | Rukia (Bleach) |
| Gale Scepter | Montar el viento | La cuchilla de aire te empuja al revés de donde apuntas: hacia abajo, te eleva. | Avatar: la leyenda de Aang |
| Storm Orb | Nube conductora | Dejas una nube quieta en el cielo. Clic derecho: un rayo cae de ella al cursor. | Nami (One Piece) |
| Hurricane Staff | Tornado que traga | Un tornado que diriges: recoge enemigos y objetos, crece y los escupe. | Temari (Naruto) |
| Granite Core | Roca viva | Las rocas te orbitan y te cubren. Clic derecho: las lanzas todas, y te quedas sin cubierta. | Gaara (Naruto), Toph (Avatar) |
| Seismic Scepter | Ola de pilares | Los pilares avanzan siguiendo el relieve; mantén para que la ola llegue más lejos. | Edward Elric (Fullmetal Alchemist) |
| Elemental Sage Scepter | Reacciones | Dos elementos distintos sobre el mismo enemigo reaccionan (vapor, lava, tormenta de arena...). Conserva Convergence. | Genshin Impact |
| Grimoire Of Five Elements | Sellos de mano | El orden de tus cuatro últimos hechizos decide el quinto: hay seis combinaciones por descubrir. | Sellos de Naruto |
| Cataclysm Staff | Una sola explosión | Mantén: se abre un círculo gigante en el cielo. Suelta: cae un cometa. Lento, enorme y te deja agotado. | Megumin (Konosuba) |
| Heart Of Gaia | El árbol del mundo | Plantas un árbol que crece con cada hechizo y ataca solo; pasa por cuatro estaciones, cada una de un elemento. | Yggdrasil |
| Revenite Scepter | Clavos conductores | El primer disparo deja un clavo; los siguientes hacen saltar el rayo entre todos los clavos. | Killua (Hunter x Hunter) |
| Nullsteel Scepter | Masa con inercia | Una esfera pesadísima sigue tu cursor con retraso: la balanceas como una bola de demolición. | Magia de gravedad de Fujitora (One Piece) |

### Magia infinita (Infinity Mage) — HECHAS (2026-12-24), sin jugar

Cambios al programarlas: el Mana Spark guarda cuatro luces (no cinco) y el clic derecho las lanza gratis; la
constelación tiene cinco estrellas y la última cierra la figura; el anillo del Loopstaff no vuelve a la mano, cae en
una marca del suelo donde hay que estar; el agujero del Boundless Orb se come también los disparos pequeños; por
las nueve puertas del Codex asoman las nueve armas del arsenal.

| Arma | Gesto | Cómo se juega | Idea de |
|---|---|---|---|
| Mana Spark | Cinco luces | Cuatro luces se encienden alrededor de la vara. La quinta es gratis: guárdala o gástala con clic derecho. | Frieren, magia básica |
| Infinity Tome | Talismanes | Las páginas se pegan al enemigo. Clic derecho: arden todas a la vez. | Exorcistas de papel (Tokyo Ravens) |
| Starlit Wand | Constelaciones | Cada disparo deja una estrella. Entre estrellas cercanas se tiende una línea que corta. | Saint Seiya |
| Wellspring Tome | Copa llena | Cuanto más esperas sin lanzar, más sube el agua; al lanzar se derrama toda. | El manantial del propio libro |
| Arcane Siphon | Hilos que beben | Enganchas hilos hasta a tres enemigos y les bebes maná mientras no se alejen. | Doflamingo (One Piece) |
| Recursion Scepter | Tú decides cuándo dividir | Pulsa otra vez en vuelo y el disparo se parte: uno, dos, cuatro, ocho, cada vez más pequeños. | Fractales |
| Loopstaff | Atrapar al vuelo | El hechizo vuelve a ti; atrápalo cuando brilla y el siguiente sale más rápido. | Draven (League of Legends) |
| Boundless Orb | Agujero en la mano | El orbe se queda en tu cursor atrayendo enemigos; suelta y colapsa. | Gojo (Jujutsu Kaisen) |
| Codex Of The Infinite | Puertas doradas | Mantén: se abren portales a tu espalda, hasta nueve. Suelta: llueve de todos. | Gilgamesh (Fate) |

### Maldiciones (Cursed Mage) — HECHAS (2026-12-24), sin jugar

Cambios al programarlas: el Cursed Staff no pinta un círculo, lo cierra con llamas que se quedan de pie; la Doom Orb
suelta una bestia encadenada; el Scepter cuenta golpes con un reloj de arena y termina en guillotina; el Necronomicon
cierra un dominio (100 de Corrupción y 40 de Energía). El Book of Collapse conserva su gesto; cambió su dibujo.

| Arma | Gesto | Cómo se juega | Idea de |
|---|---|---|---|
| Initiates Grimoire | Clavo y martillo | Clavas clavos malditos en el enemigo. Clic derecho: un martillazo a distancia los hunde todos. | Nobara (Jujutsu Kaisen) |
| Cursed Apprentice Tome | Palabras malditas | Cada hechizo es una palabra que se lee en pantalla: STOP frena, FALL derriba, BREAK golpea. | Inumaki (Jujutsu Kaisen) |
| Cursed Staff | Cerco de fuego | Las llamas malditas quedan en el aire. Si cierras un círculo, se contrae sobre lo de dentro. | Amaterasu (Naruto) |
| Void Rod | Dos bocas | Clic derecho abre una boca del vacío: lo que disparas por una sale por la otra. | Portal |
| Eclipse Staff | Sol negro | Mientras lanzas, un sol negro crece sobre tu cabeza. Al soltar, cae donde apuntas. | Escanor (Siete Pecados), al revés |
| Forbidden Tome | Dientes en el suelo | Se abre una boca bajo el grupo y se cierra. Cuantos más atrapa, más Energía devuelve. | Gula (Fullmetal Alchemist) |
| Abyssal Codex | La calavera crece | La calavera se agranda mientras vuela. Clic derecho: muerde donde esté; tú decides cuándo. | Gashadokuro |
| Grimoire Of Sin | Siete pecados | Cada acierto pasa al siguiente pecado de la rueda. Clic derecho usa el que toca: Gula cura, Ira golpea, Pereza frena... | Nanatsu no Taizai |
| Tome Of The Abyss | Tentáculos | Salen de paredes y suelo cercanos al cursor y sujetan; mantén para apretar. | Lovecraft |
| Doom Orb | Maldición con correa | El orbe es una bestia encadenada a ti: la sueltas, muerde, y tiras de la cadena para traerla. | Rika (Jujutsu Kaisen) |
| Book Of Collapse | El libro se cierra | Dos páginas gigantes aparecen a los lados del enemigo y se cierran de golpe. | El propio libro |
| Scepter Of The End | Cuenta atrás | Su reloj de arena se pone sobre el enemigo y baja con cada golpe. Al vaciarse, cae la sentencia. | Death Note |
| Necronomicon Of Eternia | Dominio | Clic derecho con mucha Corrupción: una cúpula se cierra unos segundos y dentro tus maldiciones no fallan. | Expansión de Dominio (Jujutsu Kaisen) |

### Arcos (Archer) — HECHOS (2026-12-24), sin jugar

Cambios al programarlos: el Training Bow mantiene y suelta en el clic; el Celestial Horizon abre su carta con el clic
derecho y las flechas llueven dentro; el Eternal Horizon se carga manteniendo. Los 19 arcos se tensan cuadro a cuadro.

| Arma | Gesto | Cómo se juega | Idea de |
|---|---|---|---|
| Training Bow | Dos tensiones | Suelta pronto, tiro rápido; espera al chasquido de la cuerda, tiro fuerte. | Tiro con arco de verdad |
| Longbow | Respiración | Tres respiraciones visibles antes de soltar; moverte las corta. | Kyudo (Tsurune) |
| Hunters Branch | Tiro en carrera | En el aire o corriendo dispara más rápido; parado, más recto. | Horizon Zero Dawn |
| Woodland Longbow | Parábola | Clic derecho: tiras al cielo y la flecha cae justo en el cursor, por encima de los muros. | Catapultas |
| Revenite Longbow | Clavar a la pared | Tensión brutal: la flecha se lleva al enemigo volando y lo clava en la pared. | Arqueros de Horizon |
| Falcon Bow | Halcón | La tercera flecha se vuelve halcón, da la vuelta y cae en picado sobre lo que marques. | Hawkeye y Falcon |
| Jungle Stinger | Colmena | La flecha es un panal que se clava y suelta avispas cada vez que vuelves a acertar. | Shino (Naruto) |
| Corrupt Hunter | Flecha gusano | La flecha se entierra y sale por debajo del enemigo. | Devoramundos |
| Crimson Hunter | Hilos de sangre | Las flechas clavadas quedan unidas a ti. Clic derecho: tiras y se arrancan todas; te curas. | Xayah (League of Legends) |
| Molten Longbow | Cortina de fuego | Un tiro al suelo deja una cortina; tus flechas que la cruzan salen encendidas. | Arqueros de asedio |
| Frostpiercer | Congelar y romper | La flecha deja al enemigo en un bloque de hielo; el siguiente impacto lo rompe en pedazos que hieren alrededor. | Hyorinmaru (Bleach) |
| Wind Whisper | Guiar la flecha | Mantén y la flecha sigue tu cursor en pleno vuelo. | Yondu (Guardianes de la Galaxia) |
| Mythril Precision Bow | Flecha sobre flecha | Acertar donde ya hay una flecha clavada la hunde más. | Robin Hood |
| Chlorophyte Sniper Bow | Raíces compartidas | Los enemigos alcanzados quedan unidos por raíces y comparten parte del daño. | Echochain (Starlight River) |
| Dragonbone Bow | Dos dragones | Tensión larga: dos dragones en espiral que cruzan la pantalla atravesándolo todo. | Hanzo (Overwatch) |
| Eclipse Recurve | Sol y luna | Alterna flecha de sol (estalla) y de luna (atraviesa). Las dos sobre el mismo enemigo hacen eclipse. | Yin y Yang |
| Temple Judgement | Pilares del templo | Las flechas clavadas en el suelo se vuelven pilares; entre pilares hay un rayo. | Trampas lihzahrd |
| Celestial Horizon | Lluvia de flechas | Mantén apuntando al cielo: marcas una zona y cae una lluvia que sigue la marca. | Archer (Fate) |
| Eternal Horizon | La línea del horizonte | El arco se agranda hasta ser de luz y un solo tiro parte la pantalla de lado a lado. | Quincy (Bleach) |

### Armas de fuego (Gunslinger) — HECHAS (2026-12-24), sin jugar

Cambios al programarlas: el Training Pistol reta a un duelo con reloj; la víbora del Rattler salta de su cesta y los
colmillos van hacia ella; el Frost Sweeper levanta un muro de hielo que se puede romper de un tiro; el fantasma del
Spectral Shredder permite cambiar de sitio con él; los cañones del Singularity se llaman y se hunden en uno. Las 17
redibujadas: sus cuadros son lo que llevan dentro (balas, calor, tambor, tormenta, alma).

| Arma | Gesto | Cómo se juega | Idea de |
|---|---|---|---|
| Training Pistol | Duelo | Enfunda sola al parar. El primer tiro tras desenfundar es el bueno. | Spaghetti western, Trigun |
| Scrap Pistol | Arma desechable | Clic derecho: la lanzas y explota según las balas que le quedaban; te montas otra en el acto. | Tediore (Borderlands) |
| Twin Derringer | Una en cada mano | Clic izquierdo, pistola izquierda; derecho, la derecha. Alternarlas sin fallar sube el ritmo. | Revy (Black Lagoon) |
| Chatterbox | La bestia muerde | Both Barrels, más: a quemarropa la boca del arma muerde y recarga un cartucho. | Doom |
| Rattler SMG | Serpiente | Las balas ondulan como una víbora y se cierran sobre el blanco cuanto más disparas. | Serpientes de cascabel |
| Hellfire Repeater | Palanca | Gira el rifle con clic derecho en el momento justo: el siguiente tiro hace estallar el fuego que dejaste. | Terminator 2 |
| Mythril Ripper | Seis balas contadas | Se ve el tambor. Clic derecho lo vacía de golpe; recargar a tiempo da una bala dorada. | Gears of War, Vash (Trigun) |
| Frost Sweeper | Perdigones quietos | Los perdigones se quedan congelados en el aire; el segundo tiro los empuja todos. | Esdeath (Akame ga Kill) |
| Autoloader | Salto de escopeta | Disparar hacia abajo te lanza hacia arriba, dos veces por salto. | ULTRAKILL, Team Fortress 2 |
| Storm Minigun | Ojo de la tormenta | Mientras gira se forma una nube encima; a máxima velocidad, caen rayos sobre lo que apuntas. | Thor |
| Chlorophyte Autogun | Arma que echa raíz | Clic derecho: la plantas como torreta-flor y sigues con otra arma unos segundos. | Plantas contra Zombis |
| Spectral Shredder | Tu fantasma dispara | Clic derecho: dejas un fantasma en tu sitio que repite tus disparos. | Danny Phantom, Bleach |
| Suppressor | Desaparecer | Un segundo sin disparar te borra de la vista. La primera bala sale desde la sombra. | John Wick, Hitman |
| Vortex Ripper | Balas detenidas | Clic derecho: tus balas se paran en el aire. Púlsalo otra vez y salen todas hacia el cursor. | Dio (JoJo), Matrix |
| Twin Vortex SMG | Gun kata | Disparas a los dos lados a la vez mientras giras; esquivar mantiene el baile. | Bayonetta, Equilibrium |
| Singularity Barrage | Muro de cañones | Cada segundo disparando abre otro cañón fantasma detrás de ti, hasta cinco. | Mami (Madoka Magica) |
| Nullsteel Repeater | Virote con cable | Clic derecho: un virote con cable que te lleva hasta la pared o el enemigo. | Equipo de maniobras (Shingeki no Kyojin) |

### Prototipos tecnológicos (cualquier Ranger) — HECHOS (2026-12-24), sin jugar

Cambios al programarlos: la Coil Pistol lanza monedas y su tiro salta de una a otra (como en ULTRAKILL) en vez de
marcar con metal; las bobinas del Tesla Repeater quedan en el aire, no en la pared; las cargas del Pulse Launcher se
quedan pegadas en vez de rebotar; la luz del Photon Rifle deja su camino dibujado y clic derecho lo enciende. Los 9
redibujados: sus cuadros son lo que llevan dentro (monedas, carga, polo, bobinas, plasma, hilos, foco).

| Arma | Gesto | Cómo se juega | Idea de |
|---|---|---|---|
| Coil Pistol | Imán | La primera bala marca con metal; las demás se curvan hacia la marca. | Magneto |
| Spark Carbine | Carga al correr | Moverte la carga de estática; el siguiente tiro la suelta. | Killua (Hunter x Hunter) |
| Electromagnetic Rifle | Dos polos | Clic derecho cambia de polo. Un enemigo positivo y uno negativo se estrellan entre sí. | Magnet Spike (Monster Hunter) |
| Tesla Repeater | Nodo en la pared | Clic derecho deja un nodo; tus rayos saltan por él y doblan esquinas. | Tesla |
| Pulse Launcher | Granadas a mando | Rebotan sin estallar hasta que tú pulsas clic derecho. | Demoman (Team Fortress 2) |
| Experimental Plasma Shotgun | Bombear | Clic derecho bombea hasta tres veces; más bombeos, más perdigones... y más retroceso. | ULTRAKILL |
| Experimental Photon Rifle | Luz que rebota | El rayo rebota en las paredes con ángulo exacto, y se ve la línea antes de tirar. | Billar, espejos |
| Railgun Prototype | Quieto y apunta | Plantas el bípode: línea de mira, silencio y un tiro que te echa atrás. | Francotiradores de anime |
| Unstable Plasma Cannon | Al borde de explotar | Cuanto más mantienes, más fuerte... y si te pasas, te estalla a ti. | Lanzadores inestables de Halo |

### Armas de energía (Energy Gunner) — HECHAS (2026-12-25), sin jugar

Las 22, con lo que quedó de verdad en el código (los números, en `Content/Progression/EnergyGestures.cs`). La tabla de
debajo es la propuesta de la que salieron. Los cuadros de cada dibujo son lo que el arma lleva dentro (carga, gotas,
varillas, marcha, puertas, tanques).

| Arma | Gesto | Cómo se juega | Idea de |
|---|---|---|---|
| Energy Sidearm | El tiro del ping | Cuando suena el ping, el siguiente tiro sale doble si lo haces a tiempo. | M1 Garand |
| Laser Rifle | Línea que estalla | Cada tercer tiro dibuja una línea en el terreno que explota un instante después. | El dios guerrero (Nausicaä) |
| Beam Pistol | Pistola con sable | De cerca, el rayo se vuelve sable y corta; de lejos, dispara. | Gundam |
| Pulse SMG | Soltar vapor | Clic derecho: expulsa el calor en un cono de vapor que empuja. | Locomotoras |
| Plasma Carbine | Pintar de plasma | Las gotas se pegan; a la décima, revientan todas. | Splatoon |
| Railgun Mk II | Varillas de vuelta | Los rieles quedan clavados. Clic derecho: un imán los trae y atraviesan de regreso. | Magneto, Rebar Launcher (Starlight River) |
| Arc Cannon | Soldador | Mantén: un arco continuo entre el cañón y el primer enemigo, que puedes pasar al siguiente. | Cazafantasmas |
| Hyper Beam | Onda cargada | Piernas firmes, carga a dos manos y un rayo enorme que te empuja hacia atrás. | Goku (Dragon Ball) |
| Ion Rifle | Satélite | El disparo marca; un segundo después cae un haz desde el cielo. | Akira |
| Photon Blaster | Brazo cañón | Tres niveles de carga con su color y su sonido; el máximo atraviesa. | Mega Man |
| Plasma Shotgun | Borrar disparos | El fogonazo deshace los proyectiles enemigos que tenga delante. | Escopetas de Halo |
| Pulse Accelerator | Cinco marchas | Acelera por marchas; clic derecho en el momento justo mete la siguiente sin perder calor. | Initial D |
| Quantum Rifle | Cambio de sitio | Un disparo deja una copia tuya. Clic derecho: te cambias por ella. | Minato (Naruto) |
| Tesla Cannon | Esfera lenta | Una bola lenta que electrocuta todo lo que pasa cerca mientras avanza. | BFG (Doom) |
| Fusion Rifle | Dos núcleos | Carga corta y siete rayos juntos; si aciertan todos, se funden en uno. | Fusil de fusión (Destiny) |
| Neutron Launcher | Estrella pesada | Los enemigos pequeños quedan orbitando la bola hasta que estalla. | Estrellas de neutrones |
| Nova Cannon | Sol de bolsillo | Dejas un sol pequeño flotando; dispárale para hacerlo estallar cuando quieras. | Escanor (Siete Pecados) |
| Antimatter Cannon | Materia y antimateria | Izquierdo lanza una esfera, derecho la contraria. Donde se tocan, se aniquilan. | Púrpura de Gojo (Jujutsu Kaisen) |
| Celestial Beam | Prisma | Clic derecho coloca un prisma: tu rayo entra blanco y sale en siete colores. | Pink Floyd, Last Prism |
| Eternia Reactor Cannon | Cañones de hombro | Al mantener, dos cañones se despliegan en tus hombros y te anclas al suelo. | Iron Man, Evangelion |
| Singularity Rifle | Traga y devuelve | El agujero se come los disparos enemigos y los escupe hacia el cursor. | Barbanegra (One Piece) |
| Stellar Railgun | Silencio y corte | Todo calla, una línea finísima cruza la pantalla y el golpe llega después. | Cañón de Evangelion (Operación Yashima) |

### Látigos (Invocador) — HECHOS (2026-12-25), sin jugar

Los 19, con lo que quedó de verdad en el código (los números, en `Content/Progression/WhipGestures.cs`). La tabla de
debajo es la propuesta de la que salieron. En el Legion Lash son jinetes en vez de lanceros a pie.

| Arma | Gesto | Cómo se juega | Idea de |
|---|---|---|---|
| Training Whip | El chasquido | Solo la punta chasquea: acertar con la punta pega más. | Indiana Jones, Castlevania |
| Leather Lash | Lazo | Clic derecho: enlazas a un enemigo pequeño y tiras de él. | Vaqueros |
| Revenite Lash | Cordón de almas | Une a tu criatura con el blanco: la criatura salta hasta él por el cordón. | Kurapika (Hunter x Hunter) |
| Nullsteel Lash | Punta por la grieta | La punta entra por una grieta y sale detrás del enemigo. | Portales |
| Thorn Lash | Abanico de púas | Barb Volley, más: las púas que fallan quedan en el suelo como abrojos. | Hiedra Venenosa |
| Bloodfang Whip | Muerde al volver | Los colmillos se enganchan a la ida y desgarran a la vuelta. | Serpientes gemelas |
| Molten Lash | Anillo de fuego | Mantén: lo giras sobre la cabeza y haces un anillo de fuego; suelta y sale en línea. | Balrog, Castlevania |
| Beast Whip | Domador | Chasquear junto a tu bestia la hace saltar sobre el blanco. | Circo |
| Beastcaller Whip | Órdenes | La dirección del chasquido manda: arriba saltan, al frente cargan, abajo te cubren. | Pokémon |
| Feral Lash | Dos látigos | Uno en cada mano, cruzados en equis; el cruce es donde más duele. | God of War |
| Savage Lash | Enredar | Se enrolla en el enemigo; seguir pulsando aprieta y sangra. | Rosewhip de Kurama (Yu Yu Hakusho) |
| Wildmend Lash | Flores que curan | Cada chasquido deja una flor; tus criaturas se curan al pasar por ella. | Orihime (Bleach) |
| Alphas Lash | Fauces del alfa | La punta es la cabeza de un lobo espectral; a la tercera, aúlla y toda la manada ataca. | Princesa Mononoke |
| Circuit Lash | Enchufar | El látigo se queda enchufado y la corriente pasa del enemigo a tus drones. | Livewire (Spirit) |
| Fusion Lash | Bola de almas | Las almas de cada golpe se juntan en la punta; clic derecho estrella la bola. | Mayales |
| Legion Lash | Carga de lanzas | A lo largo del latigazo aparece una fila de lanceros que carga. | Rider y su ejército (Fate/Zero) |
| Omega Lash | Dibujar la ruta | Mantén y traza un recorrido: la flota lo vuela disparando. | Code Geass |
| Fusion Whip | Danza de fusión | Dos invocaciones que golpean al mismo blanco se juntan un instante en un golpe doble. | Dragon Ball |
| Tech Whip | Brazo mecánico | La punta es una garra que agarra chatarra y la lanza. | Doctor Octopus |

### Invocaciones, drones y silbato (Invocador) — HECHOS (2026-12-25), sin jugar

Las 15, con lo que quedó de verdad en el código (los números, en `Content/Progression/SummonGestures.cs`). La tabla de
debajo es la propuesta de la que salieron. **Con esto quedan hechas todas las armas de esta tabla.** Fuera de ella siguen
los 12 grimorios del Necromancer y los 6 tótems y colmillos viejos (WolfFangTotem, BoarhideTotem, RaptorTalon,
UrsineTotem, SabertoothFang, Wyrmcaller), que comparten ataques.

| Arma | Gesto | Cómo se juega | Idea de |
|---|---|---|---|
| Wisp Lantern | Enjambre | Las luces te siguen en remolino; mantén y se juntan en una sola bola que embiste. | Kitsunebi |
| Spirit Banner | Falange | Los soldados forman muro de escudos delante de ti y avanzan a paso. | 300, Kingdom |
| Construct Core | Salto de roca | Saltan altísimo y caen; el suelo tiembla donde caen. | Alphonse (Fullmetal Alchemist) |
| Fusion Matrix | Agarrar y sujetar | El gólem sujeta al enemigo para que los demás peguen. | Golems de siempre |
| Sentinel Beacon | Red de luz | Entre centinelas se tienden rayos; cruzarlos duele. | Láseres de Resident Evil |
| Phantom Reliquary | Caballería | Los lanceros se alinean lejos y cargan juntos cuando marcas. | Igris (Solo Leveling) |
| Singularity Core | Surgir de la sombra | Los espectros salen de la sombra del propio enemigo. | Solo Leveling |
| Tamer Whistle | Dos silbidos | Corto llama a la manada; mantenido la trae a tu lado y la protege un momento. | Pastores |
| Scout Drone Kit | Marcar | El dron ilumina a un enemigo y los demás drones le aciertan mejor. | Titanfall |
| Repeater Drone Kit | Pasada | Cruza en línea ametrallando y vuelve a formación. | Aviones de caza |
| Tesla Drone Kit | Valla eléctrica | Dos drones tienden una valla entre ellos que mueves tú. | Jurassic Park |
| Plasma Drone Kit | Bombardero | Vuela por encima y suelta una hilera de bombas. | Bombarderos |
| Rail Drone Kit | Francotirador | Se queda lejos, enciende su mira roja y dispara cuando deja de temblar. | Ghost in the Shell |
| Missile Drone Kit | Enjambre de misiles | Una nube de misiles que se cruzan dejando humo antes de caer. | Macross |
| Omega Drone Kit | Ensamblar | Con tres o más, se juntan unos segundos en una nave de combate. | Voltron, Gurren Lagann |

## 6. Las 48 armaduras: qué se ve al jugar

### Metales de alma (cualquier clase)

| Set | Su momento |
|---|---|
| Soulstone | Al bajar de media vida, la gema del pecho late y suelta un destello suave. |
| Animite | El primer golpe tras un rato de calma deja un brillo dorado que recorre la armadura. |
| Revenite | El escarabajo del casco abre las alas al saltar. |
| Wraithite | Al esquivar o correr dejas una silueta de humo que se deshace. |
| Nullsteel | Cada baja se absorbe: la luz del enemigo vuela hasta tu pecho. |
| Aetherium | En el aire se abren alas de luz un instante; al aterrizar caen plumas. |

### Guerrero

| Set | Su momento |
|---|---|
| Steelbound | Con el Combo al máximo, los remaches se encienden uno a uno. |
| Hemocarnage | La armadura se mancha de sangre con tus golpes y se limpia con el tiempo. |
| Gorewrought | Al gastar el Rastro Carmesí, las placas se abren y respiran vapor rojo. |
| Carnifex | Con poca vida, la capucha baja y los ojos dejan dos líneas rojas al moverte. |
| Ironknuckle | Cada golpe del combo calienta los guanteletes de rojo a blanco. |
| Ironchain | Las cadenas se sueltan con el combo y giran a tu alrededor. |
| Titanfist | Al llegar al tope del combo, un titán de luz aparece detrás de ti un segundo. |
| Wardplate | Al levantar el escudo, las placas encajan y suenan a cerrojo. |
| Aegis Bulwark | Cada golpe parado enciende un hexágono de la espalda. |
| Rampart | Quieto un momento, almenas de luz se levantan a tus lados. |

### Mago

| Set | Su momento |
|---|---|
| Emberweave | Al lanzar, la orla de la túnica arde; cuanto más seguido, más sube la llama. |
| Manaweave | Los hilos dorados se iluminan según tu maná, de los pies a la cabeza. |
| Everflow | Con el pozo lleno, dos cintas de agua te rodean. |
| Boundless | Un anillo de páginas gira despacio y se abre al desatar el poder. |
| Attuner | La gema de la frente toma el color de tu elemento. |
| Prismatic | Cada elemento usado tiñe una parte de la túnica; con los cuatro, arcoíris. |
| Quintessence | Los cuatro elementos te orbitan y se lanzan con tu hechizo infundido. |
| Ritualist | Un círculo de tiza se dibuja a tus pies mientras lanzas. |
| Hexbinder | Los ojos del sombrero se abren según tu Corrupción. |
| Blightweave | Los hongos de los hombros crecen con la Corrupción y sueltan esporas al vaciarla. |
| Ruinsworn | Con la Corrupción alta, la túnica flota y sus bordes se deshacen en ceniza. |
| Lich Regalia | Cada no muerto que tienes enciende una vela a tu alrededor. |

### Ranger

| Set | Su momento |
|---|---|
| Hunters Garb | Quieto entre hojas, la capa se camufla. |
| Stalker | Al marcar a tu presa, un ojo verde brilla bajo la gorra. |
| Hawkeye Garb | Con la Concentración llena, una pluma de luz aparece en la capucha. |
| Sunhawk | Con el Ojo de Halcón, dos alas de sol se abren mientras dura. |
| Duelist | El abrigo vuela con cada disparo; un punto débil acertado hace girar la moneda del cinto. |
| Gunslinger Rig | Los casquillos saltan de la cartuchera al disparar. |
| Marshal | Al empezar Dead Eye, el sombrero baja, la estrella brilla y el viento mueve el abrigo. |
| Reactor Suit | Los tubos se llenan de luz con tu calor. |
| Coilwright | Con la Descarga lista, las bobinas chispean entre sí. |
| Fusion Exo | En OVERLOAD, el traje se abre por la espalda y suelta aletas de calor. |

### Invocador

| Set | Su momento |
|---|---|
| Packmaster | Huellas de luz de tu manada aparecen junto a las tuyas. |
| Wildstalker | Con la Ferocidad alta, los ojos de la capucha brillan y corres más inclinado. |
| Alphahide | Al llamar a la manada, la melena se eriza y ruge. |
| Primeval | En la Forma Primigenia, el cráneo baja sobre tu cara y crecen garras de luz. |
| Herald | El estandarte de la espalda ondea y se alarga con el Mando. |
| Legion Regalia | Al marcar un blanco, un galón de luz sube por la manga. |
| Ascendant | En la Ascensión, la corona se separa y flota sobre tu cabeza. |
| Salvager | La chatarra que recoges se pega un momento a la mochila. |
| Exoframe | Al ensamblar, las placas llegan volando y encajan una a una. |
| Dreadnought | Los escapes sueltan humo al ritmo de tus torretas; al ensamblar, se abren los cañones. |
