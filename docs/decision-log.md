# Decision log

Este archivo registra decisiones de producto/arquitectura para que una IA nueva
no las redescubra ni las contradiga.

Estados:

- Propuesta
- Aceptada
- Reemplazada
- Descartada

Formato sugerido:

```md
## YYYY-MM-DD - Decision

- Estado:
- Contexto:
- Decision:
- Consecuencias:
- Archivos relacionados:
```

## 2026-09-25 - Un efecto sobre un NPC es un buff de NPC; lo que un arma promete, lo hace

- Estado: Aceptada
- Contexto: el pase del Elementalista encontro dos familias de fallo. (1) El hielo "ralentizaba" y
  "congelaba" con `BuffID.Chilled` / `Frozen` y el rayo "electrificaba" con `BuffID.Electrified`:
  son debuffs de JUGADOR, y en un NPC no hacen nada (verificado en tModLoader.dll: un NPC solo tiene
  onFire / onFire2 / onFire3, onFrostBurn(2), poisoned, venom, shadowFlame, ichor, confused, daybreak
  y oiled). (2) Quince bastones disparaban el mismo proyectil, y cinco tooltips prometian lo que ese
  proyectil nunca hizo ("explosiones de fuego", "cristales que congelan", "rebotan entre enemigos",
  "pilares de roca", "cambia todo su estilo de juego"); el Cetro del Sabio decia "recorre los cinco
  elementos" y tiraba uno al azar.
- Decision:
  - Un efecto sobre un NPC se hace con lo que un NPC tiene (los flags de arriba) o con un ModBuff
    propio que marca un GlobalNPC (`NPC.AddBuff` lo sincroniza); nunca con un debuff de jugador. Una
    ralentizacion real quita parte del movimiento de cada tick DESPUES de la IA (la posicion), no la
    velocidad, que la IA repone en el tick siguiente.
  - La regla del 2026-07-09 (la descripcion de un nodo refleja su efecto real) vale para todo texto
    que ve el jugador: lo que el tooltip de un arma promete lo hace el codigo -- una FIRMA, fijada
    por un test -- o se borra. La mecanica la imprime el codigo (`ModifyTooltips`); el hjson guarda
    el sabor y donde se consigue el arma.
- Consecuencias: `ElementalStatusGlobalNPC` con `ElementalChill` / `ElementalDeepChill` /
  `ElementalFrozen`; `ElementalSignature` y el `ai[1]` del proyectil; tests que fallan si vuelve un
  `BuffID.(Electrified|Chilled|Frozen)` sobre un NPC o una promesa vieja al hjson.
- Archivos relacionados: Content/Globals/ElementalStatusGlobalNPC.cs,
  Content/Items/Weapons/Magic/ElementalSignature.cs, Content/Projectiles/ElementalArsenalBolt.cs,
  tests/ElementalAttunementSourceSmokeTest.ps1, tests/ElementalArsenalSourceSmokeTest.ps1.

## 2026-09-24 - Un castigo periodico es un drenaje, no un golpe; toda habilidad va en la Class Skill

- Estado: Aceptada
- Contexto: el pase del Mago Maldito encontro tres fallos de la misma familia. El Collapse era un
  `Player.Hurt` cada medio segundo: la defensa lo bajaba a 1 y cada "golpe" daba los frames de
  invencibilidad de un golpe real, asi que quedarse en el Collapse te hacia casi intocable. El
  Burst tenia tecla propia (V), leida en `PostUpdate` (para cada copia de cada jugador del
  cliente) y sin descanso. Y la Corrupcion base del equipo podia pasar sola la linea del Collapse,
  donde el Burst (que solo vacia lo lanzado) no podia bajarte.
- Decision:
  - Todo dano periodico que una mecanica le hace al propio jugador va por `UpdateBadLifeRegen`
    (`lifeRegen` negativo, `lifeRegenTime = 0`), como un debuff de fuego: atraviesa la defensa y no
    da frames de invencibilidad. Nunca `Player.Hurt` en un temporizador. La muerte se nombra en
    `PreKill` (las de regeneracion llegan como `ByOther` 8/9/10).
  - Toda habilidad activa de subclase va en la **Class Skill**, leida en `ProcessTriggers` (solo el
    dueno), con el descanso de `SkillPlayer` y un aviso que dice por que un intento falla. Ninguna
    subclase tiene tecla propia (el Ultimate del Elementalista tambien paso de la Z a la Q). La
    tecla de nota ("Change Note / Element") solo cambia un MODO: la nota del Virtuoso, el elemento
    del Elementalista; tambien se lee en `ProcessTriggers`.
  - Una escala de riesgo con una linea peligrosa no deja que el EQUIPO la cruce: lo puesto cuenta
    hasta la mitad (`CursedCorruption.GearCap`), la mitad de arriba solo se alcanza jugando, donde
    la valvula (el Burst) funciona.
  - Una keystone que cambia de efecto pero conserva su nombre y sube de costo se migra: la partida
    que la compro en el arbol viejo sin su nodo previo la pierde y recupera lo que pago
    (`PassiveRegistry.RewrittenKeystones`), igual que los nombres retirados.
- Consecuencias: el Collapse mata de verdad; el Burst descansa 10/7/5 s y viaja en multijugador;
  la tecla V ya no existe (su linea del hjson se quito); `CursedCorruptionSourceSmokeTest` lo fija.
- Archivos relacionados: `Content/Players/CursedMagePlayer.cs`,
  `Content/Progression/CursedCorruption.cs`, `Content/Systems/EterniaKeybinds.cs`,
  `Content/Passives/PassiveRegistry.cs`, `tests/CursedCorruptionSourceSmokeTest.ps1`.

## 2026-09-24 - Un arma no pasa de 1,7x una de vanilla de su etapa (DPS, no dano por golpe)

- Estado: Aceptada
- Contexto: el primer feedback de un jugador senalo armas por encima de su etapa. Los tests solo
  limitaban el dano POR GOLPE contra vanilla; la velocidad y los proyectiles extra (el tajo en cada
  golpe) llevaban el DPS a 1,6x-5,1x.
- Decision: se mide el DPS: la hoja mas su tajo a la cadencia permitida (uno cada medio segundo),
  con su parte (70 % antes del Muro, 100 % despues) y las piezas de su patron. Tope: 1,7x la
  espada de vanilla de su etapa; las ajustadas quedan en 1,5x-1,7x. El crecimiento RPG (niveles,
  stats, arbol, subclase) va encima, asi que el arma sola no debe cargarlo. Referencias de vanilla
  aproximadas y con nombre en el test, para ajustarlas si hace falta.
- Consecuencias: `SwordDpsSourceSmokeTest` lo vigila para las espadas; los puños, los escudos y
  las demas clases se miden con la misma regla cuando se revisen. Una espada nueva entra en esa
  tabla.
- Archivos relacionados: `Content/Players/SlashCadencePlayer.cs`,
  `Content/Globals/EterniaGlobalItem.cs`, `Content/Items/Weapons/*`,
  `tests/SwordDpsSourceSmokeTest.ps1`.

## 2026-09-24 - Particulas propias en vez de ParticleLibrary o Luminance

- Estado: Aceptada
- Contexto: el mod hacia sus efectos con *dust* de vanilla (161 llamadas) y dibujos a mano. Las
  librerias del Workshop (ParticleLibrary, Luminance) lo resolverian, pero como dependencia
  obligatoria. El dueño: "alguna forma de generar nuestra libreria de particulas?".
- Decision: un sistema propio en `Content/Particles/`: solo visual y local, con tope, dibujado tras
  el dust con el zoom del juego y siempre en la rejilla de 2x2 del mod (muestreo nitido, sprites
  generados desde `tools/`, escalas enteras). Los efectos nuevos lo usan; los *dust* existentes se
  quedan donde funcionan y se migran solo cuando se retoca ese efecto.
- Consecuencias: un hook de tModLoader (`On_Main.DrawDust`) a revisar cuando llegue 1.4.5. Guia de
  uso en `docs/particles.md`.
- Archivos relacionados: `Content/Particles/*`, `tools/gen_particles.ps1`,
  `tests/ParticleSystemSourceSmokeTest.ps1`.

## 2026-09-24 - Colores de dano propios en vez de depender de Colored Damage Types

- Estado: Aceptada
- Contexto: buscando librerias del Workshop, Colored Damage Types (546 mil suscriptores) coloreaba
  el dano por clase y se integraba con una llamada, pero su autor ya no lo mantiene y habria sido
  una dependencia mas. El dueño: "mejor creamos un colored damage types nosotros para el mod sin
  tener dependencia".
- Decision: Eternia pinta sola el numero de cada golpe y la linea de dano del tooltip con el color
  del Alma de su clase (escudos en dorado, criticos mas hondos). Si el jugador carga Colored Damage
  Types, Eternia se aparta. Sin ModConfig (regla del dueño): siempre encendido.
- Consecuencias: dos hooks de tModLoader (`On_NPC.StrikeNPC`, `On_CombatText.NewText`) a revisar
  cuando tModLoader pase a 1.4.5. Criterio general que deja: integraciones propias u opcionales
  (llamadas debiles como Boss Checklist) antes que librerias obligatorias.
- Archivos relacionados: `Content/DamageClasses/DamageColors.cs`,
  `Content/Systems/DamageColorSystem.cs`, `Content/Globals/DamageColorGlobalItem.cs`,
  `tests/DamageColorsSourceSmokeTest.ps1`.

## 2026-09-18 - Multiplayer: la copia remota de un jugador nunca decide ni golpea

- Estado: Aceptada (punto 4 de la lista del dueno para la 0.4, "haz todo en ese orden").
- Contexto: las posturas de las subclases (Bastion del Guardian, puertas del Peleador) nacen de
  ProcessTriggers, que solo corre en el cliente del dueno; cada otro cliente tiene una COPIA del
  jugador que corre los mismos hooks (PostUpdate, PostUpdateEquips) sin la tecla. Al sincronizar
  el estado, la copia remota podia terminar la postura por su cuenta (su temporizador) Y recibir
  el paquete del dueno: dos ceremonias, y en el peor caso dos golpes.
- Decision: en multiplayer, para cualquier estado sincronizado de un ModPlayer, el DUENO decide
  (empieza, termina, golpea) y la copia remota solo MUESTRA: aplica el estado que llega por
  paquete, corre la ceremonia compartida (sonidos, dust, texto) y cuenta su temporizador para el
  aspecto, pero nunca llama a la accion (Retaliate/Burst/Gancho) ni la termina sola -- espera la
  palabra del dueno con una gracia corta (120 ticks) y, si no llega, termina en silencio. Cada
  accion se parte en estado + ceremonia compartida + extras del dueno (UI, golpes, paquete).
  El servidor nunca se fia del indice de jugador que dice el cliente (who = whoAmI) y reenvia a
  todos menos al emisor. Lo que la copia remota necesita para derivar el mismo estado (la
  promocion bloqueada) viaja por SyncPlayer/SendClientChanges, el patron de tML.
- Consecuencias: una ceremonia por accion en cada pantalla; ningun golpe duplicado; un paquete
  perdido cuesta como mucho dos segundos de postura fantasma. Las afinidades y el arbol NO
  viajan: lo que dependa de ellos y deba verse (el radio del aura) viaja ya resuelto (ai[1] del
  proyectil). Regla para las siguientes subclases con postura (Berserker, etc.).
- Archivos relacionados: ETERNIA.cs (SubclassSync, GateOpened, Bastion), SubclassPlayer.cs,
  FighterSkillPlayer.cs, GuardianSkillPlayer.cs, DefensiveAuraProjectile.cs,
  tests/MultiplayerVisualSyncSourceSmokeTest.ps1.

## 2026-09-18 - La Q del Guardian es una postura que devuelve lo absorbido (Bastion)

- Estado: Aceptada (dueno: "si hazlo" a la propuesta de la revision).
- Contexto: el Guardian era la unica subclase con guia pendiente cuya tecla no hacia nada; su
  identidad ("tu defensa es tu dano") vivia en pulsos de aura y en un reflejo pasivo invisible.
  Las otras dos subclases terminadas tienen verbos propios: el Peleador ESCALA puertas, el
  Espadachin COSECHA heridas.
- Decision: el verbo del Guardian es AGUANTAR Y DEVOLVER. Recurso GUARDIA que solo sube con
  el escudo en alto (aciertos del aura y golpes recibidos: tanquear es el camino rapido);
  con Guardia llena, Q clava el escudo (Bastion: inmovil, inamovible, aura doble, cuenta todo
  el dano recibido) y al soltar --por tiempo, por bajar el escudo o por Q-- todo vuelve
  doblado (Represalia) con la defensa como suelo. Plantera y Moon Lord anaden capas
  (aturdir, curar), no solo numeros.
- Reglas que fija:
  - Una subclase terminada tiene un verbo propio en Q que nace de su identidad, no una
    copia con otro color de la mecanica de otra (el Bastion no es una escalera de puertas ni
    una zona de ejecucion: es una postura que eliges dejar).
  - El pago de una postura de riesgo debe ser legible en vivo: el readout imprime "ABSORBED n
    -> RETURNS m" con la MISMA formula que dispara (GuardianBastion.RetaliationDamage).
  - Lo que el jugador tiene que sentir se dibuja de verdad: el aura era polvo; ahora es un
    anillo que late y suena.
  - Las ramas de pasivas de un Guerrero funcionan antes de la promocion (Combo, Sangrado y
    ahora Defensa: el arbol y los accesorios moldean el aura de cualquier Guerrero).
- Consecuencias: GuardianBastion.cs es la unica fuente de numeros; GuardianSkillPlayer es la
  postura; los ganchos Acc* (AccGuardGainMult, AccBastionDurationMult, AccRetaliationMult,
  AccRetaliationRadiusMult) esperan a la armadura, la fusion y los nodos nuevos del pase.
- Archivos relacionados: Content/Progression/GuardianBastion.cs,
  Content/Players/GuardianPlayer.cs, Content/Players/GuardianSkillPlayer.cs,
  Content/UI/GuardianBastionUI.cs, tests/GuardianBastionSourceSmokeTest.ps1.

## 2026-09-17 - Una version se cierra con el .tmod subido, no con lo commiteado

- Estado: Aceptada (tras "verifica todo de la 0.3").
- Contexto: el CHANGELOG de la 0.2 se fue escribiendo conforme se commiteaba, dando por hecho
  que la 0.2 se publicaria al final del dia. El dueno la habia subido a las 12:00 del 16-09
  (commit eeb8876), y todo lo posterior --el grueso del Peleador-- quedo atribuido a una
  version que no lo contiene. Un jugador que leyera el CHANGELOG con la 0.2 instalada no
  encontraria nada de eso.
- Decision: el CHANGELOG describe lo que hay en el .tmod subido a Steam. Cuando el dueno diga
  "ya publique", ANTES de cerrar la version se comprueba que build se subio: las notas de
  cambios de la pagina (fecha y hora de cada subida) y la copia local del Workshop
  (`steamapps/workshop/content/1281930/3801748753/<tml>/Eternia.tmod`: el description.txt
  que lleva dentro identifica el commit; `tools/tmod-inspect.ps1 <tmod> -Extract description.txt`
  lo saca sin abrir el juego). Lo que no este en ese build pasa a la version
  siguiente. Mientras una version esta abierta, su entrada en el CHANGELOG es lo que SALDRA
  en ella, y se revisa contra el build en el momento de publicar.
- Ademas: la subida de la 0.2 no cambio la descripcion de la pagina (sigue la de la 0.1). No
  contar con que tML la refresque: tras publicar, mirar la pagina y, si hace falta, pegar
  description_workshop.txt a mano en Editar > Descripcion.
- Consecuencias: description_workshop.txt y description.txt corregidos (0.2 con sus cuatro
  puntos reales, el resto en 0.3); la memoria de la IA registra fecha y commit de cada subida.
- Archivos relacionados: description_workshop.txt, description.txt, docs/change-log.md,
  tests/ModMetadataSourceSmokeTest.ps1.

## 2026-09-17 - La luz vive en el renderizador, no en cada sprite

- Estado: Aceptada (dueno: "no podemos hacer algo para mejorar los sprites y las animaciones?").
- Contexto: 610 sprites generados por dos renderizadores que sombreaban por adyacencia al borde:
  correctos a escala 2x2, pero planos. Redibujar sprite a sprite no escala; cambiar el modelo de
  luz en el renderizador relumbra los 610 en una pasada, y los generadores siguen siendo la
  unica fuente del arte (nunca se edita un PNG a mano).
- Decision: los renderizadores implementan una luz de arriba-izquierda con gradiente por
  posicion relativa dentro de la forma (cinco tonos), tintes calidos en las luces y frios en las
  sombras, sombra de contacto entre partes y contorno mas claro en el lado iluminado; las formas
  finas conservan tres tonos. Cualquier mejora futura de acabado (dithering, especulares por
  material, contornos selectivos) entra por el mismo sitio.
- Regla general: en un pipeline de arte generado, el ACABADO es del renderizador y la FORMA es
  del generador; lo primero mejora todo a la vez, lo segundo se hace familia por familia. Antes
  de redibujar una familia, agotar lo que el renderizador puede dar.
- Consecuencias: las siguientes mejoras visibles son de forma y de movimiento (los punos como
  punos, las armas con guardas y gemas; cuadros de animacion en jefes y en el Eternal;
  glowmasks) y se deciden por familia con el dueno.
- Archivos relacionados: tools\sprite-kit.ps1, tools\vanilla-masks.ps1, tools\gen_armor.ps1,
  Content\Projectiles\FighterPunchProjectile.cs, tests\SpriteLightSourceSmokeTest.ps1.

## 2026-09-17 - Una hoja de personaje es un numero CON sus fuentes; sin ellas es relleno

- Estado: Aceptada (dueno: "esta como mas de relleno... se supone que ahi te dice tus stats como
  si fuera un personaje de MMORPG").
- Contexto: la pagina del Alma mostraba siete tarjetas de dos numeros (HP | DEF, +67 % melee |
  +10 % all...). Correctos, pero sin decir de donde salian ni que hacer con ellos: el jugador no
  podia ver que su Power valia +16 %, su Combo +8 % y el resto era equipo.
- Decision: la pagina es una hoja en dos columnas -- quien eres (Alma, subclase, tier, nivel,
  mecanica como medidor, habilidad, afinidades apuntando a la promocion, puntos) y que eres
  (totales reales de ofensa, defensa y movilidad) -- y cada numero se puede abrir: al pasar el
  raton lista sus fuentes conocidas del mod y un "el resto" honesto calculado como total menos
  lo conocido. Las fuentes son espejos de las tres clases que aplican bonos, y el test pinea
  los dos lados de cada espejo.
- Regla general: un stat que se ensena al jugador se ensena con su procedencia, o el jugador no
  puede tomar decisiones con el; y cuando la interfaz ESPEJA una formula (porque la formula vive
  donde se aplica), el test fija ambos extremos para que no deriven. (Cuando se pueda, mejor una
  sola definicion, como StatCatalog.)
- Consecuencias: la hoja lee, no aplica; anadir un bono nuevo de subclase o de hito obliga a
  anadirlo a la tabla de la hoja o "el resto" lo absorbe en silencio -- por eso los espejos de las
  subclases con guia estan pineados y los demas no (cambiaran).
- Archivos relacionados: Content\UI\SoulUI.cs, tests\CharacterSheetSourceSmokeTest.ps1,
  Content\Players\EterniaStatsPlayer.cs, Content\Players\SubclassEffectsPlayer.cs,
  Content\Players\MilestonePlayer.cs.

## 2026-09-17 - Un numero que el jugador lee vive en un solo sitio, y el panel dice para quien sirve

- Estado: Aceptada (dueno: "haz lo que sea mas conveniente" a la propuesta de mejora del panel
  de stats).
- Contexto: cada tasa por punto estaba escrita tres veces (donde se aplica, en la fila del
  panel, en el texto del efecto actual) y un test vigilaba que no derivaran. El panel no decia
  que Focus no sirve a un Guerrero ni que Precision no sirve a un Invocador, ni que los puntos
  son permanentes; y gastar 66 puntos eran 66 clics.
- Decision: un catalogo (StatCatalog) con la matematica, las palabras y la relevancia por
  clase de cada stat; todo lo demas lo lee. Gasto en bloque con la convencion de Terraria
  (clic, clic derecho, Shift). Lo permanente se dice antes de gastar. Las stats no cambian de
  numeros: esto es interfaz y estructura, no balance.
- Regla general: cuando un numero se muestra al jugador Y se aplica en el juego, vive en una
  sola definicion de la que leen los dos; un test que "vigila la deriva" es la senal de que
  falta esa definicion. Y todo lo irreversible se anuncia en el sitio donde se decide.
- Consecuencias: cambiar una tasa es una constante; anadir una stat es una entrada del
  catalogo (fila, tooltip y matematica salen solas). Queda abierta la decision de balance del
  rendimiento decreciente por stat.
- Archivos relacionados: Content\Progression\StatCatalog.cs, Content\UI\StatsUI.cs,
  Content\Players\EterniaStatsPlayer.cs, Content\Progression\ProgressionService.cs,
  tests\StatsPanelClaritySourceSmokeTest.ps1.

## 2026-09-17 - La paleta pesa mas que la silueta: una escalera de sets se pinta aparte

- Estado: Aceptada (dueno: "que no se parecieran... la del espadachin se ven todas diferentes").
- Contexto: los tres sets hardmode del Peleador tenian familias distintas entre si pero tres
  grises, y dos de ellos la silueta del set pre-hardmode. El dueno los leyo como "iguales" y
  "como el de pre-hardmode". Los del Espadachin, con dos familias compartidas entre dos de
  ellos pero vino / carmesi / negro, los leyo como "todos diferentes".
- Decision: dentro de la escalera de una subclase (con el set pre-hardmode que lleva), dos
  sets cualesquiera difieren en al menos dos de tres familias y estan pintados aparte (matiz,
  saturacion, luminosidad o acento). Los acentos del Peleador siguen a sus Puertas (naranja,
  carmesi, oro), para que la armadura cuente la misma historia que la mecanica.
- Regla general: en una lectura rapida a escala de juego la paleta decide antes que la forma;
  cuando dos sets tienen que distinguirse, primero se separan de color (matiz o saturacion), y
  luego de silueta. Tres grises con formas distintas son un solo set.
- Consecuencias: el test SubclassArmor lee la tabla del generador y falla si una escalera se
  repite; anadir un set a una escalera obliga a elegirle color y familias que no choquen.
- Anexo (mismo dia): el primer Titanfist nuevo llevaba cuernos (demonhorn) y el dueno lo leyo
  como el Hemocarnage pese al color: "la cabeza es lo primero que se lee" es regla aparte --
  ningun par de sets de Guerrero comparte casco (familia + opcion), tambien pineado. Cuando
  hagan falta mas cascos que familias, se dibuja una familia nueva (flamecrest), no se repite.
- Archivos relacionados: tools\gen_armor.ps1, docs\armor-design.md,
  tests\SubclassArmorSourceSmokeTest.ps1.

## 2026-09-17 - Un power-up se siente en tres sitios: los numeros, el cuerpo y el golpe

- Estado: Aceptada (dueno: "las puertas estan bien lo que te dan pero no siento que sea un
  verdadero powerup").
- Contexto: la fuerza de las Puertas era solo proporcional a lo sacrificado (con tope 20, la
  primera Puerta +30 % dano), el cuerpo no cambiaba (un mote de polvo) y el punetazo era el
  mismo con o sin Puerta. Un power-up que solo existe en la hoja de stats no se siente.
- Decision: cada Puerta abierta es un escalon fijo ademas de lo sacrificado (+10 / +8 / +8 %),
  para que la primera Puerta ya sea un salto y cada siguiente otro; el cuerpo se transforma con
  una capa mas por Puerta (las capas de efecto de armadura de vanilla, ya conocidas por el
  jugador como "estoy potenciado") y una llama del color de la Puerta; el golpe mismo crece,
  se acelera y deja estela, y desde la tercera Puerta retumba y sacude la camara; y el lector
  dice el bono en numeros.
- Regla general: un estado de poder tiene que verse en tres sitios a la vez -- lo que dicen los
  numeros (y que el jugador pueda leerlos), lo que le pasa al cuerpo del jugador y lo que le
  pasa a su ataque. Si falta uno, "no se siente", aunque los numeros sean correctos.
- Consecuencias: la 5.a Puerta con 40 acumulados es +110 % dano / +80 % velocidad (post-Moon
  Lord, unos segundos, tras cinco sacrificios): se prueba jugando; si sobra, bajar los escalones
  antes que los porcentajes por punto (el escalon es lo que se siente al abrir).
- Archivos relacionados: Content\Progression\FighterGates.cs, Content\Players\FighterSkillPlayer.cs,
  Content\Projectiles\FighterPunchProjectile.cs, Content\UI\FighterComboUI.cs,
  tests\FighterComboSourceSmokeTest.ps1.

## 2026-09-17 - Lo que da un estado de subclase no repite lo que da su arbol

- Estado: Aceptada (dueno: "checa que los buffos que dan las puertas no tengan en comun con el
  arbol de pasivas").
- Contexto: la Puerta del Pulso conservaba la cadena al recibir un golpe -- exactamente Thousand
  Cuts, que todo Peleador profundo tiene, asi que la Puerta no daba nada a quien mas la usa. El
  Hueso daba reduccion de dano, que ya dan Rope-a-Dope y la keystone: la Puerta solo sumaba
  numeros a un eje que el arbol ya cubre.
- Decision: cada efecto con nombre de un estado de subclase debe ser de una CLASE que su rama
  del arbol no tiene (el arbol da stats y condiciones; el estado da verbos: pulsar en area,
  robar vida, no ceder, cerrar con un golpe). La excepcion consciente es el espejo buscado
  (fuerza por Combo sacrificado frente a fuerza por Combo sostenido) y el combustible de la
  escalera (Aliento), que no es un bono sino lo que hace posible la siguiente Puerta.
- Regla general: al disenar o revisar un estado, listar sus efectos junto a los nodos de su
  rama; si dos hacen lo mismo con distinto numero, el del estado cambia de clase, no de numero.
  Y una inmunidad a debuffs siempre lleva su lista de lo que NO rechaza: penalizaciones del
  Alma, enfermedades que marcan ritmo (pocion, mana, Rod) y mecanicas de jefe.
- Consecuencias: el Pulso se convierte en control de grupo (mas dano en horda, ninguno extra
  contra un jefe solo); el Hueso protege de veneno, fuego, lentitud, etc., pero no de un golpe
  grande (eso sigue siendo del arbol). Se prueba jugando.
- Archivos relacionados: Content\Progression\FighterGates.cs, Content\Players\FighterPlayer.cs,
  Content\Players\FighterSkillPlayer.cs, Content\Items\Weapons\Fighter\FistEffects.cs,
  tests\FighterComboSourceSmokeTest.ps1.

## 2026-09-17 - Un estado por escalones se sube ESCALON A ESCALON: las Puertas abren una tras otra

- Estado: Aceptada (dueno: "cuando llegaras a tope de tu combo lo sacrifiques no importa cuanto
  sea y te de un buffo, entonces cuando sea la segunda vez el primer buffo se te conserva y se
  te agrega otro"). Reemplaza la parte "que Puerta abres lo decide cuanto gastaste" de la
  decision de las Puertas del 16-09; el resto de aquella (estado, no golpe; cinco nombres; la
  escalera crece con el mundo) sigue en pie.
- Contexto: elegir la Puerta por el tamano de un solo gasto ataba las Puertas altas a topes de
  32-40 (accesorios, sets, nodo) y hacia de cada apertura un evento aislado. La idea del dueno
  es Rock Lee: el precio de cada Puerta es el mismo gesto -- llegar al tope y sacrificarlo -- y
  lo que sube es cuantas veces seguidas lo haces.
- Decision: la tecla solo actua al tope, sea cual sea; cada sacrificio abre la siguiente Puerta
  encima de las abiertas (que se conservan), la fuerza acumula lo sacrificado, el reloj lo fija
  el ultimo sacrificio y todas cierran juntas; en la ultima Puerta del mundo un sacrificio la
  aviva. El descanso empieza al cerrar, no al abrir.
- Regla general: cuando una mecanica tiene escalones con nombre, el precio de cada escalon es
  REPETIR el gesto base, no un gesto mas grande; asi el jugador con tope 20 y el de tope 50 suben
  la misma escalera, y el tope alto se nota en fuerza, no en acceso. Y la tecla de una subclase
  nunca esta en descanso mientras su estado esta abierto si el estado se construye por pasos.
- Consecuencias: encadenar exige volver al tope dentro del reloj (unos diez punetazos con
  Breath); si en juego no da tiempo, subir BaseDurationTicks antes que bajar el tope. Se prueba
  jugando.
- Archivos relacionados: Content\Players\FighterSkillPlayer.cs, Content\Progression\FighterGates.cs,
  Content\UI\FighterComboUI.cs, Content\Systems\AwakeningCeremony.cs, Content\NPCs\EternalNPC.cs,
  tests\FighterComboSourceSmokeTest.ps1, tests\FighterPassSourceSmokeTest.ps1.

## 2026-09-17 - Una rama de veinte nodos no crece: los nodos nuevos sustituyen a los flojos

- Estado: Aceptada (dueno: "si hazle commit" a los nodos de Puerta y a que Titanfist toque la Puerta).
- Contexto: las Puertas dejaron tres ganchos sin nodo (duracion, potencia, drenaje) y la rama de
  Combo ya tenia sus 19 nodos + keystone (BranchTarget 20: la forma de la telarana radial).
  Anadir tres nodos habria hecho una rama de 23 en un arbol de ramas de 20.
- Decision: la forma del arbol manda. Un nodo nuevo entra en el sitio de uno que el diseno
  nuevo dejo flojo o muerto: se funden los dos nodos del Gancho (ya no es el premio), se retira
  el que premiaba sostener la cadena con el disparador de la keystone (contra el bucle de
  gastarla), y la mitad muerta de Sure Footing (requiere Thousand Cuts, que la anula) se
  convierte en el nodo del drenaje. La armadura definitiva de una subclase toca su mecanica
  principal (la Puerta), no un apendice (el Gancho).
- Regla general: cuando una mecanica cambia, revisar que nodos y sets la tocaban y cuales quedan
  muertos o contradictorios antes de anadir; el numero de nodos por rama es fijo. Y un nodo
  cuyo prerequisito lo anula es un bug de diseno, no un nodo debil.
- Consecuencias: la rama sigue costando 88 puntos; Open Stance y Titanfist se multiplican
  (x1,56). Los personajes de 0.1 que tenian Haymaker o Knockout (el arbol guarda NOMBRES) no
  se quedan colgados: PassiveRegistry.RetiredPassives lista cada nodo retirado con su coste,
  EterniaStatsPlayer lo quita al cargar y devuelve los puntos al entrar al mundo (11: justo
  Open Stance + Inner Gate). Regla: retirar un nodo es anadirlo a esa tabla, nunca solo borrarlo.
- Archivos relacionados: Content\Passives\PassiveRegistry.cs, Content\Players\FighterPlayer.cs,
  Content\Players\FighterSkillPlayer.cs, Content\Items\Armor\TitanfistSet.cs,
  tests\FighterPassSourceSmokeTest.ps1.

## 2026-09-17 - La ceremonia de un estado escalonado escala con el escalon: la apertura de la Puerta

- Estado: Aceptada (dueno: "que exagere la animacion depende que puerta estas abriendo de menor
  a mayor").
- Contexto: las cinco Puertas se abrian igual (40 particulas y un sonido). Un estado cuyo
  poder crece por escalones sin que se VEA el escalon no se lee: abrir la 5.a con 40 de Combo
  se sentia como abrir la 1.a con 8.
- Decision: la apertura es una ceremonia y cada numero suyo es funcion de la puerta, no una
  constante: duracion, lavado de pantalla, golpe de camara, tamano y brillo del nombre, anillos
  de polvo, tono y volumen del sonido, y capas que solo aparecen desde cierta puerta (pilar
  desde la 3.a, rugido desde la 4.a, destello blanco en la 5.a). El lado de pantalla vive en un
  ModSystem propio (GateOpeningUI, solo el que abre); el lado de mundo junto al estado
  (FighterSkillPlayer.OpenGate y UpdateOpening). Nada de la ceremonia toca stats.
- Regla general: cuando una mecanica tiene escalones con nombre, su feedback (visual, sonoro,
  de camara) debe escalar con el escalon y anadir capas nuevas en los altos, para que el
  jugador sepa cual alcanzo sin leer un numero. Aplicar a los demas tiers/estados por escalon.
- Consecuencias: la 1.a Puerta es un parpadeo y un empujon (medio segundo), la 5.a un incendio
  (1,2 s). Los numeros son primera propuesta; si en juego la 5.a molesta, bajar el lavado y el
  golpe de camara antes que quitar capas.
- Archivos relacionados: Content\UI\GateOpeningUI.cs, Content\Players\FighterSkillPlayer.cs,
  tests\FighterComboSourceSmokeTest.ps1, docs\fighter-guide.md.

## 2026-09-16 - Gastar el recurso de una subclase tiene que dar MAS que sostenerlo: las Puertas

- Estado: Aceptada (idea del dueno, "algo tipo Rock Lee").
- Contexto: el Combo alimenta las pasivas de dano del Peleador mientras se sostiene. Gastarlo
  en un golpe (onda o Gancho) quitaba tanto como daba: un finisher a empate no se usa.
- Decision: la habilidad del Peleador gasta el Combo para abrir una Puerta -- un estado cuya
  fuerza y duracion escalan con lo gastado y que rellena la cadena por dentro. Cinco puertas
  con nombre y efecto propio, acumulativas, y la escalera crece con el mundo: tres al
  Despertar, la cuarta en Plantera, la quinta en Moon Lord. El Gancho queda como golpe de
  apertura. El arbol extendera las puertas por dos ganchos (duracion, potencia), aun sin nodo.
- Regla general: cuando una subclase gasta el mismo recurso que le da su fuerza, lo que compra
  debe superar lo que sostenerlo daria, o devolverlo por dentro. Revisar con esto las demas.
- Consecuencias: el Peleador tiene un bucle con ritmo propio (abrir, pegar, cerrar cargado) y
  una progresion visible por jefes; los numeros por punto son primera propuesta.
- Archivos relacionados: Content\Progression\FighterGates.cs, Content\Players\FighterSkillPlayer.cs,
  Content\Players\FighterPlayer.cs, Content\UI\FighterComboUI.cs, tests\FighterComboSourceSmokeTest.ps1.

## 2026-09-16 - Cada subclase tiene su propio VERBO de habilidad; el Peleador lanza, no irradia

- Estado: Aceptada (dueno: "eso no seria similar al espadachin" y luego "hazlo").
- Contexto: el Remate era una onda alrededor del jugador que gastaba el Combo: recurso, Q,
  area propia. La Ejecucion Carmesi del Espadachin es recurso, Q, area propia. Cambiar numeros
  no separa dos habilidades con la misma forma.
- Decision: la habilidad de cada subclase debe diferir en FORMA, no solo en cifras. El
  Espadachin limpia una zona de lo que sangra (radial, condicional); el Peleador lanza el
  Gancho: dirigido al cursor, al primer enemigo, lo levanta del suelo, salpica poco alrededor y
  devuelve la mitad si falla. Los ganchos de equipo y nodos (dano, alcance, aturdir, quedarse
  Combo, curar, cooldown, reembolso) se conservan: mapean a un golpe dirigido sin perder nada.
- Consecuencias: contra grupos el Peleador ya no tiene AoE gratis (a cambio elige objetivo y
  direccion); contra jefes es igual de util. Al pasar las demas subclases, revisar que su
  habilidad no repita el verbo de otra.
- Archivos relacionados: Content\Players\FighterSkillPlayer.cs,
  Content\Projectiles\FighterRemateProjectile.cs, Content\Projectiles\FistBurst.cs,
  tools\gen_punches.ps1, tests\FighterComboSourceSmokeTest.ps1.

## 2026-09-16 - Una rama de pasivas paga desde el primer punto, antes de la promocion

- Estado: Aceptada (reporte del dueno: "todas las pasivas ayudan al combo pero no te sirve si
  es prehardmode hay que cambiar eso").
- Contexto: para promocionar a una subclase hay que alimentar su rama durante todo pre-hardmode.
  La rama de Sangrado siempre funciono para cualquier Guerrero; la de Combo solo para el
  Peleador ya promocionado, asi que ~20 puntos obligatorios no hacian nada hasta el Muro.
- Decision: la mecanica BASE de una subclase (el contador de Combo, el sangrado) y su rama de
  pasivas funcionan para cualquier personaje de la clase base desde el primer punto. Lo que la
  promocion anade es lo que solo la subclase tiene: su habilidad (Remate, Ejecucion Carmesi) y
  los niveles de la mecanica (Despierta, Profunda, Perfecta). Ninguna rama puede volver a ser
  "un contador que no da nada" antes del Muro.
- Consecuencias: el pre-hardmode del Peleador tiene build real (con la cadena al tope los punos
  compiten con las espadas); las demas subclases en proceso deben revisarse con esta regla
  cuando les toque su pase.
- Archivos relacionados: Content\Players\FighterPlayer.cs, Content\UI\FighterComboUI.cs,
  tests\FighterComboSourceSmokeTest.ps1, tests\SubclassRuntimeGatingSourceSmokeTest.ps1.

## 2026-09-16 - Lo que esta terminado se declara en UN sitio (ReleaseState) y el juego lo dice

- Estado: Aceptada (pedido del dueno al publicar 0.2: "la unica subclase que sirve es la del
  espadachin de sangrado y las demas siguen en proceso").
- Contexto: el mod esta publicado con diecisiete caminos de promocion alcanzables y uno solo
  terminado. Los jugadores eligen rama sin releer la pagina del Workshop, y el Muro de Carne
  sella la eleccion.
- Decision:
  - ReleaseState.FinishedSubclasses es la unica fuente de que subclases estan terminadas.
    Las descripciones (READY e IN PROGRESS) y el Eternal se derivan de ese hecho, y el test
    ReleaseState exige que coincidan con el roster real de ClassPromotionRules.
  - No se esconde ni se bloquea ninguna subclase: siguen jugables. Se AVISA: en la pagina, en
    el menu de mods y en boca del Eternal antes de que el Muro selle el camino.
  - Terminar una subclase = anadirla a FinishedSubclasses + moverla a READY en las dos
    descripciones + subir version y entrada de changelog. El test no deja hacer solo una parte.
- Consecuencias: la promesa publica es honesta y verificable; el numero de subclases (17) se
  corrigio en descripciones y guia (decian doce).
- Archivos relacionados: Content\Progression\ReleaseState.cs, Content\NPCs\EternalNPC.cs,
  description.txt, description_workshop.txt, tests\ReleaseStateSourceSmokeTest.ps1.

## 2026-09-16 - Cada arma de puno tiene UNA firma y UNA mano; el Combo sigue siendo de la subclase

- Estado: Aceptada (pedido del dueno: "haz que cada uno tenga un sprite diferente y que hagan
  cosas unicas").
- Contexto: los 13 punos se diferenciaban en dano y en "un debuff N segundos"; dos compartian
  debuff (Ichor) y el punetazo era el mismo sprite recoloreado. Los tiers se sentian como
  numeros, no como armas.
- Decision:
  - Cada puno lleva una FIRMA: la unica cosa que solo el hace (una mecanica, no solo un debuff).
    Ningun debuff es firma de dos punos. Las firmas viven en tres ganchos opcionales de
    IFistWeapon (ConfigurePunch / ModifyPunchHit / OnPunchHit) y se construyen con piezas
    compartidas (Inflict, Burst, Echo, NearestOtherEnemy) para que la siguiente arma cueste poco.
  - La regla vieja sigue: un arma NUNCA toca el Combo ni el Remate (eso es de la subclase). Una
    firma puede lanzar mas punetazos (jab, sombra) y esos construyen Combo por el camino normal,
    pero el arma no suma ni lee Combo en codigo (FistArsenal lo prohibe).
  - Un eco (punetazo lanzado por una firma) va marcado en ai[1] y nunca dispara otra firma que
    lance ecos: sin cadenas infinitas, sin "dos punos = cuatro".
  - Cada puno lanza SU MANO: forma distinta por arma (siluetas distintas por pares, no
    recolores), pintada en su material y con el rastro de su firma.
- Consecuencias: Luminite pierde Ichor y robo (ahora atrae); Eternal Fury pierde Ichor y robo
  (ahora acelera); Hallowed cambia Cursed Inferno por critico radiante. Los numeros base
  (dano, useTime, knockback, tiers) no cambian. Todo se prueba en juego: los porcentajes (jab
  1/2, calor +25 %, furia +30 %) son la primera propuesta.
- Archivos relacionados: Content/Items/IFistWeapon.cs, Content/Items/Weapons/Fighter/*.cs,
  Content/Projectiles/FighterPunchProjectile.cs, Content/Projectiles/FistBurst.cs,
  tools/gen_punches.ps1, tests/FistSignatureSourceSmokeTest.ps1,
  tests/FistPunchIdentitySourceSmokeTest.ps1, docs/fighter-guide.md.

## 2026-09-13 - Accesorios combinados: mismos numeros en un hueco, nunca apilables con sus partes

- Estado: Aceptada (pedido del dueno: "que tal si todos los accesorios los juntamos en uno").
- Contexto: el Espadachin llevaba Sigil + Chalice (2 huecos) y post-Moon Lord el Bulwark (3),
  con alas, botas y escudo peleando por el resto. Terraria resuelve esto con piezas combinadas
  (Ankh Shield, Celestial Shell) que dan la suma de sus partes en un hueco.
- Decision:
  - Una pieza combinada da LO MISMO que sus partes (Rastro x1,8 por x1,82; x2,3 por x2,34),
    redondeado hacia abajo; el premio es el hueco liberado, no mas numeros. Un test fija que el
    multiplicador combinado nunca supere el producto de las partes.
  - Una pieza combinada NO puede equiparse junto a una parte que absorba, en ambas direcciones
    (CanAccessoryBeEquippedWith). Motivo: todos los multiplicadores de Rastro se multiplican; la
    alternativa (que la parte se "apague" si esta la combinada) depende del orden de update de los
    accesorios y es fragil. Rechazar el equipamiento es lo que el jugador entiende al arrastrar.
  - La capstone del Guerrero (Eternal Bulwark) se funde en la pieza final para no obligar a elegir
    entre "la familia" y "la capstone"; la pieza final conserva lo que el Bulwark daba a las otras
    subclases.
  - Mismo molde para otras subclases si lo piden: sus accesorios de mecanica (Fighter, Guardian,
    Ranger, Summoner) pueden fundirse igual, con la misma regla de no-apilamiento.
- Archivos: Content/Items/CrimsonTrailFamily.cs, Content/Items/Accessories/{CrimsonReliquary,SanguineCovenant}.cs,
  tests/CrimsonTrailFamilySourceSmokeTest.ps1.

## 2026-09-13 - Modelo de autoridad en red: el estado de un NPC lo escribe el servidor

- Estado: Aceptada (pedido del dueno: multijugador ya).
- Contexto: los hooks de golpe de tModLoader (OnHitNPCWithItem/Proj, ModifyHit*) corren en el
  CLIENTE que golpea; el dano por tiempo, las muertes (OnKill) y el loot corren en el SERVIDOR.
  Cualquier dato que un hook de cliente escriba en un GlobalNPC (timer del sangrado, dueno,
  marcas del Requiem) NO existe en el servidor. En individual todo es el mismo proceso y no se
  nota; en linea el sangrado no hacia dano y el Codice no se registraba.
- Decision:
  - Lo que el servidor necesita para aplicar dano o repartir credito viaja en un ModPacket
    explicito, el servidor lo valida (remitente como dueno, rangos acotados) y lo repite a los
    demas clientes. El cliente aplica en local para respuesta inmediata (AddBuff quiet).
  - Un paquete lleva VALORES ya calculados (dano por tick), no referencias al estado del jugador:
    el servidor no conoce el arbol de pasivas de un jugador remoto y no debe necesitarlo.
  - Un OnKill que acredita algo a un jugador lo hace por paquete al que corresponde
    (playerInteraction para "todos los que pelearon", lastInteraction para "el que mato"); nunca
    lee Main.LocalPlayer, que en un servidor dedicado no es nadie.
  - El estado que solo importa al propio jugador (Rastro, nivel, pasivas, mejoras permanentes) se
    queda en su cliente sin sincronizar; lo que otros VEN de ti (aura, funda) es cosmetico y queda
    fuera hasta que alguien lo pida.
- Consecuencias:
  - Nueva mecanica que escriba en un GlobalNPC desde un hook de golpe = nuevo paquete o no
    funciona en linea. MultiplayerBleedSourceSmokeTest es el molde.
  - tools\mp-server-smoke.ps1 es la prueba minima de "carga en servidor"; la de dos clientes sigue
    siendo a mano.
- Archivos: ETERNIA.cs (ApplyBleed, BossLogRecord, GrimoireKill), Content/NPCs/BleedGlobalNPC.cs,
  Content/Players/WarriorBleedPlayer.cs, Content/Globals/{BossLog,NecromancerKill}GlobalNPC.cs.

## 2026-09-13 - El nivel de un mob normal parte de donde va el mundo

- Estado: Aceptada (pedido del dueno: "cuando se pase a hardmode todos los mobs enemigos
  tambien suban de nivel y ya no salgan de niveles bajos").
- Contexto: el nivel de un enemigo normal salia solo de su rareza (Common 1-4 ... Nightmare
  40-60). Servia pre-HM, pero en hardmode un zombi Common seguia en Lv.1-4: la etiqueta de nivel
  dejaba de significar nada y la progresion del mundo no se leia en los mobs.
- Decision: el nivel de un mob no-jefe = tirada de rareza + suelo por progresion del mundo
  (0 / 20 / 30 / 40 / 50 / 60 en pre-HM / hardmode / tres mecanicos / Plantera / Golem / Moon
  Lord). El suelo se SUMA para que la dispersion por rareza siga existiendo (un Nightmare sigue
  muy por encima de un Common de su misma epoca). Pre-HM se queda en 0 a proposito. Los jefes
  no usan el suelo: tienen su propia curva (BossLevelProgressionScale), decidida el 2026-09-12
  para que un King Slime Legendario no fuera inmune al equipo temprano.
- Consecuencias:
  - Mas EXP en hardmode sin tocar la formula (la EXP ya lee el nivel).
  - Si alguna franja se siente demasiado dura, la palanca es un escalon concreto de
    WorldLevelOffset, no los perfiles de rareza.
  - Las muestras del bestiario (SetDefaults sobre ContentSamples) se crean al cargar, con el
    mundo aun sin abrir: no reciben suelo. No importa: no estan en el mundo.
- Archivos: Content/Globals/EterniaGlobalNPC.cs (WorldLevelOffset, ApplyRarityProfile),
  tests/EnemyRaritySourceSmokeTest.ps1.

## 2026-09-12 - Una subclase tiene una ESCALERA de armadura en hardmode, no un set

- Estado: Aceptada (pedido del dueno: "en hardmode se ocupa la misma armadura, la
  Hemocarnage; me gustaria que agregaras mas que igual te beneficie para tu subclase de
  espadachin, y una armadura definitiva pre-Moon Lord").
- Contexto: la decision de 2026-07-16 dio UNA armadura HM por subclase. Hardmode dura del
  Muro de Carne al Moon Lord: un solo set (Adamantita, 43 def) se lleva puesto contra Golem,
  Fishron y los Pilares, y la unica alternativa era el mineral generico (Nullsteel, 58 def),
  que no toca la mecanica. Es la "misma armadura" de la queja.
- Decision:
  - Una subclase jugable puede tener una ESCALERA de sets HM (empezando por el Espadachin,
    que es la que el dueno esta jugando): un peldano por franja de jefes, defensa creciente y
    materiales que se desbloquean un jefe mas tarde cada vez (Adamantita -> Hallowed + Almas
    de Miedo -> Beetle Husk + Nullsteel + Almas de Miedo).
  - Cada peldano tiene una IDENTIDAD distinta sobre la MISMA mecanica, no "lo mismo con mas
    numero": Hemocarnage = la economia (Rastro x1,6); Gorewrought = la herida (+20 % contra
    sangrando, +3 s de sangrado, ejecucion x2); Carnifex = el verdugo (todo un poco, y un
    peaje: 15 de Rastro por enemigo que la ejecucion MATA).
  - Un peldano intermedio puede RENUNCIAR a lo que daba el anterior (Gorewrought no da Rastro)
    para que la subida sea una eleccion y no un reemplazo automatico; solo el definitivo lo
    tiene todo, y aun asi su Rastro (x1,3) queda por DEBAJO del primero, para no deshacer el
    playtest de "la barra se llena demasiado rapido".
  - El definitivo es PRE-Moon Lord de verdad: Beetle Husk (Golem), sin Luminita ni fragmentos.
    Rareza cian, defensa 72 (Beetle vanilla 68-73, nunca Solar Flare 78).
  - Los ganchos nuevos siguen el patron Acc* (reset cada frame, la armadura los re-aplica):
    WarriorBleedPlayer.AccBleedingTargetDamage / AccBleedDurationBonus y
    SwordsmanSkillPlayer.AccExecutionDamageMult / AccExecutionKillRefund. Un reembolso FIJO
    entra por CrimsonTrailPlayer.Refund, fuera de AccTrailGainMult: un numero prometido por la
    armadura no es sangre que sacaste, y no debe inflarse con los multiplicadores.
- Consecuencias:
  - SubclassArmorSourceSmokeTest sigue exigiendo "al menos un set por subclase"; la escalera
    se fija en SwordsmanArmorLadderSourceSmokeTest (orden de defensa, materiales por peldano,
    identidades, y que cada gancho se CONSUMA donde importa).
  - Las demas subclases siguen con un set HM. Si el dueno las juega y pide lo mismo, este es
    el molde: 2 peldanos mas, materiales un jefe mas tarde, identidades distintas.
- Archivos: Content/Items/Armor/{Gorewrought,Carnifex}Set.cs, Content/Players/
  {WarriorBleedPlayer,SwordsmanSkillPlayer,CrimsonTrailPlayer}.cs, tools/gen_armor.ps1
  (opciones de casco 'plume' e 'ironmask'), tests/SwordsmanArmorLadderSourceSmokeTest.ps1.

## 2026-09-10 - El arte de item se deriva del item, no de una tabla

- Estado: Aceptada
- Contexto: 303 items sin arte. Mantener a mano una tabla de forma y color para cada uno es
  inviable y se desincroniza en cuanto alguien anade un arma.
- Decision: la FORMA de un item la decide su clase base y su nombre; la PALETA la decide el
  material que su nombre nombra. Nada de tablas por item salvo donde la identidad no esta en
  un material (accesorios: forma+montura+marca; pociones: el liquido).
- Consecuencias:
  - Anadir un arma nueva le da sprite automaticamente y coherente con su tier, sin tocar el
    generador. Un arma llamada "MythrilRipper" sale de mithril porque lo dice su nombre.
  - La unicidad NO puede reclamarse sobre una firma calculada: hay que reclamarla sobre los
    pixeles renderizados, porque dos firmas distintas pueden producir la misma imagen.
  - Corolario general que ya se repite en este proyecto: "saltar si el archivo existe" es una
    proteccion falsa. Protegio los restos de ejecuciones fallidas y dejo 76 armas con arte
    viejo. Si un generador es la fuente de verdad, regenera siempre y protege lo hecho a mano
    con una lista explicita.
  - Corolario sobre el esculpido: una regla pensada para un detalle pequeno (el nucleo caliente
    de una gema de 2px) rompe todo lo grande que use el mismo material. Las reglas de sombreado
    tienen que depender del TAMANO de la region, no solo de su material.

## 2026-09-10 - Un fallo visual se nombra, no se retoca

- Estado: Aceptada
- Contexto: "parecen robots" es un veredicto valido y accionable, pero solo si se traduce a
  causas concretas antes de tocar nada. Retocar parametros a ojo ya habia fallado tres veces
  seguidas en esta misma area.
- Decision: ante un rechazo visual, ampliar el sprite y ENUMERAR las senales concretas que
  producen esa lectura, cada una con su causa en el codigo, antes de cambiar una linea. Si no
  se puede nombrar la causa, no se toca.
- Consecuencias:
  - "Robot" se descompuso en tres causas reales: cimera pintada en material acento y dibujada
    de perfil sobre un casco frontal; banda de ceja clara con dos puntos brillantes; piernas
    como tubos rectos con un bloque en la rodilla. Cada una tuvo una correccion concreta.
  - Corolario sobre el brillo: un punto de luz en cada casco convierte la linea entera en un
    escuadron de androides. Brillan tres cascos y cada uno lo justifica por ficcion.
  - Corolario sobre el detalle: acanaladuras + correas + malla en 18 px de ancho no es detalle,
    es ruido. El detalle propio de cada tipo apaga el detalle generico.
  - Los umbrales de test se calibran con el reparto medido, no con el numero que parece
    razonable. Un suelo de 3 familias por sprite marcaba como error un set carmesi+hueso que
    Calamity tambien produciria; lo correcto era exigir la mediana del conjunto.
## 2026-09-09 - Los sprites de armadura se miden, no se opinan

- Estado: Aceptada
- Contexto: Tres pasadas seguidas de retoque a ojo sobre las armaduras no convencieron al
  dueno ("se ven muy simples, como si los hizo un nino"). El mismo patron que ya se dio con las
  katanas: la intuicion no localizaba el defecto.
- Decision: Antes de tocar un generador de sprites, MEDIR una muestra grande de arte real y
  comparar con el propio con la misma herramienta. Para armaduras las metricas utiles son:
  tonos por sprite, familias de matiz, saturacion media y cambios de color por 100px pintados.
  Lo que la medicion diga es lo que se cambia; lo demas se deja.
- Consecuencias:
  - El defecto salio en dos numeros (6 tonos vs 10, 2 familias vs 5) en vez de en adjetivos, y
    la correccion fue estructural (rampas con desplazamiento de matiz + un material secundario
    real) en lugar de cosmetica.
  - Las metricas quedan fijadas en tests/ArmorSpriteQualitySourceSmokeTest.ps1, con umbrales
    justificados por la medicion (la saturacion maxima es el p90..max de Calamity, no un numero
    inventado; el primer umbral que puse a ojo marcaba como error un set dorado legitimo).
  - Los generadores llevan asertos: recorte de lienzo, y ahora calidad tonal. Un fallo de
    encuadre o un aplanado de paleta se detectan solos, no en una captura del juego.
  - Corolario: una referencia externa hay que verificarla antes de creerla. La copia local del
    repo de Calamity esta a media resolucion (bloques 2x2), lo que invalidaba conclusiones
    previas sobre densidad de pixel.


## 2026-07-16 - Armadura de subclase: pre-HM por CLASE BASE, HM por SUBCLASE

- Estado: Aceptada (decision del usuario: "quiero que el crecimiento del jugador sea unico").
- Contexto: el usuario pidio armaduras por subclase en pre-hardmode Y hardmode. Correccion
  estructural: las subclases NO existen antes del Muro de Carne (se resuelven con Main.hardMode;
  pre-HM eres una clase base). Por eso una "armadura de subclase pre-HM" es imposible.
- Decision:
  - PRE-HARDMODE: una armadura por CLASE BASE (Guerrero/Mago/Ranger/Summoner). Ya existe
    HuntersGarb ("pre-HM Ranger"), que confirma el patron.
  - HARDMODE: una armadura por SUBCLASE. El set bonus DEBE potenciar la mecanica insignia de
    esa subclase y no hacer nada para las demas -- variedad real, no stats genericos.
  - Las armaduras de MINERAL (Wraithite, Aetherium, Nullsteel, Soulstone...) siguen siendo
    GENERICAS a proposito (una decision previa): sirven al que va multiclase y cubren el hueco
    con pocas piezas. NO se convierten.
- Como se enganchan los sets a la mecanica:
  - Subclase CON gancho Acc* (Fighter, Guardian, Swordsman...): el set alimenta el Acc* como
    los accesorios (deepen del recurso).
  - Subclase SIN gancho (Infinity Mage...): el set LEE el estado publico (Overflow lleno...)
    gateado tras IsActive<Subclase>() y aplica el bonus en UpdateArmorSet. No hace falta anadir
    ganchos nuevos.
- SOLO PARA SUBCLASES JUGABLES. En v1 solo 3 subclases por clase estan desbloqueadas (allowlist
  V1VisibleAffinities). Las OCULTAS (Berserker, Stunner, Yoyo Master, Nigromante, Arcane Bard,
  Virtuoso) NO deben recibir armadura: seria craftable pero su bonus por-subclase nunca se
  activaria (nadie puede volverse esa subclase todavia). Es una trampa, como el Soul Alloy.
- Las 12 subclases JUGABLES ya tienen armadura HM que potencia su mecanica (cobertura completa).
  Pendiente: pre-HM por CLASE BASE (4 sets).
- NOTA: LichRegalia (Nigromante, oculta) ya existia como armadura muerta en v1. Queda señalado
  sin tocar -- puede ser pre-montaje para cuando se abra el Nigromante, o convendria gatearla.
- Archivos: Content/Items/Armor/{Ironknuckle,Wardplate}Set.cs (Guerrero), EverflowSet.cs
  (Infinity Mage), tests/SubclassArmorSourceSmokeTest.ps1.

## 2026-07-16 - La Ejecucion Carmesi ESCALA en 3 escalones dentro de hardmode

- Estado: Aceptada (decision del usuario: "quiero que se sienta ese poder").
- Contexto: el owner quiere que en late game la tecnica aplique sangrado a todos y limpie una
  zona entera. Correccion importante del owner: el Espadachin NO existe antes del Muro de Carne
  (`ClassPromotionRules.ResolveSubclass` recibe `Main.hardMode`; el panel dice "BASE CLASS"
  antes). Por lo tanto la escalera NO puede ser pre-hardmode -> hardmode: va entera DENTRO de
  hardmode.
- Decision: 3 escalones colgados de hitos de hardmode.
  1. FINISHER (Muro de Carne): radio 128px / 8 bloques. Solo remata lo que TU hiciste sangrar.
  2. HEMORRAGIA (Plantera): radio 192px / 12 bloques. La ejecucion aplica el sangrado ella misma
     a toda la zona -> se rompe la dependencia de marcar enemigos uno por uno.
  3. ANIQUILACION (Moon Lord): radio 320px / 20 bloques. Todo enemigo por debajo de un % de vida
     muere al instante. El umbral es 25% + 3% por Soul Tier (hasta 40% ascendido al maximo).
- GUARDARRAIL INNEGOCIABLE: los jefes estan EXENTOS del instant-kill (`IsBossLike` cubre
  `npc.boss` y `NPCID.Sets.ShouldBeCountedAsBoss`). Reciben el golpe normal. Sin esto, una sola
  tecla borraria todos los jefes del mod, Prototype-01 incluido.
- Consecuencias:
  - Soul Ascension por fin tiene una recompensa que se siente (ensancha la ventana de aniquilar).
  - El radio DEBE crecer con el escalon; el test lo verifica.
  - No colgar ningun escalon de `Main.hardMode` (redundante: la subclase ya lo exige).
  - El instant-kill pasa por el pipeline normal de dano (no pone life=0) para que loot, credito
    de kill y sincronizacion en multijugador funcionen.
- Archivos relacionados: Content/Players/SwordsmanSkillPlayer.cs,
  tests/CrimsonTrailSourceSmokeTest.ps1.

## 2026-07-16 - La Ejecucion Carmesi SE QUEDA como finisher (no AoE, no dash)

- Estado: Aceptada (decision del usuario en playtest).
- Contexto: El owner reportaba "le pico a la q y no hace nadaaa". La tecnica solo golpea
  enemigos que YA sangran dentro de 260px y cuesta 50 Rastro; al fallar solo mostraba un
  CombatText diminuto, asi que se leia como tecla muerta. Se ofrecieron 3 caminos:
  (a) estallido radial que siempre sangra a todos, (b) embestida cortante hacia adelante,
  (c) mantener el finisher pero con aviso grande + sonido.
- Decision: opcion (c). La identidad de la tecnica es REMATAR sangrado, no ser un AoE
  generico ni una herramienta de movilidad. El problema era de LEGIBILIDAD, no de diseno.
- Consecuencias:
  - No convertir la Q en AoE/dash en el futuro sin volver a preguntar.
  - Todo press fallido debe seguir explicando su motivo de forma grande y audible.
  - El costo debe seguir siendo visible (linea de disparo en la barra), no un numero oculto.
  - Correccion asociada: nunca gastar Rastro si no hay objetivo valido.
- Archivos relacionados: Content/Players/SwordsmanSkillPlayer.cs, Content/UI/CrimsonTrailUI.cs,
  Content/UI/EterniaUI.cs, tests/CrimsonTrailSourceSmokeTest.ps1.

## 2026-07-15 - La escala de vida por rareza en jefes SE QUEDA (jefes-elite aleatorios)

- Estado: Aceptada (decision del usuario).
- Contexto: EterniaGlobalNPC tira una rareza a cada NPC (jefes incluidos) y multiplica vida/dano/
  defensa x1 a x3.2. En un jefe eso da vida ALEATORIA en cada invocacion (Prototype-01: ~6000 a
  ~19000). En la auditoria del 2026-07-15 se señalo como posible problema de consistencia.
- Decision: DEJARLO COMO ESTA. Al usuario le gusta la idea de jefes-elite con dificultad variable.
  NO es un bug -> no volver a proponer quitar los MULTIPLICADORES de rareza (vida/dano/defensa)
  salvo que el usuario lo pida. El aura + el registro de "rareza mas alta" del Boss Codex se apoyan
  en esto.
- Consecuencias: los jefes (vanilla y Prototype) tienen vida variable por diseño.

- ENMIENDA (2026-07-16, tras el playtest): los multiplicadores SIGUEN en pie, pero el playtest
  descubrio que el problema real NO era la vida: era el NIVEL. Los jefes roleaban nivel 20-100 solo
  por rareza, sin relacion con el progreso -> un Rey Slime Legendary (PRIMER jefe) salia nivel ~60,
  lo que sumaba ~+20 de DEFENSA. Como Terraria resta defensa/2 a cada golpe, el equipo temprano
  quedaba clampeado a 1 de dano: pelea matematicamente imposible. Se arreglo el nivel (atado al
  progreso) y la distribucion (era mas generosa que la de enemigos normales). Ver change-log
  2026-07-16. La decision de "rarezas de jefe existen y escalan" se mantiene intacta.

## 2026-07-15 - Mejora de Souls = Ascension (tier permanente), no items de Soul mejorados

- Estado: Aceptada.
- Contexto: el Soul Alloy (drop de Prototype-01) quedo reservado "para mejora de Souls". Habia que
  elegir COMO se mejora la Soul.
- Opciones consideradas: (a) items de Soul de mayor tier que reemplazan al Soul de clase; (b) un
  nivel de Ascension permanente por jugador. Se eligio (b) por simplicidad y por encajar con la
  identidad (tu poder viene de la Soul; fortalecerla es el camino).
- Decision: `SoulTier` GLOBAL por jugador (no por SoulId) -- la mayoria de personajes juegan una
  sola clase; el tier representa "la fuerza de TU Soul" y aplica a la clase activa. Cap 5. Bonus
  pequeno por tier a la DamageClass de la clase activa + vida/defensa. SEPARADO de pasivas/afinidades
  para que el respec (SoulReforge) no lo borre -> es progreso permanente que "pesa".
- Consecuencias: el Soul Alloy ya tiene sink; hay un objetivo de farmeo a largo plazo (Prototype-01).
  Sin UI dedicada (solo tooltips) -- deuda de UX menor. Balance sin probar.
- Archivos: Content/Players/SoulAscensionPlayer.cs, Content/Items/Souls/SoulAscension.cs,
  Content/Items/Souls/ClassSoulItem.cs (tooltip).

## 2026-07-15 - Prototype-01, primer boss propio: arquitectura y alcance

- Estado: Aceptada (diseno del usuario, implementacion mia).
- Contexto: el mod no tenia bosses propios; el cabo del "jefe final de Eternia" asoma en la gear
  endgame y en la fila bloqueada del Boss Codex. El usuario entrego el diseno de "Prototype-01" y una
  serie (01/02/Omega).
- Decision (alcance): se construye SOLO Prototype-01 (Pre-Hardmode) completo y funcional, dejando la
  arquitectura abierta para 02 (HM) y Omega (post-ML) como extensiones. NO se construye "The Eternal"
  de la fila bloqueada: es otro boss (final) distinto y sigue pendiente.
- Decision (IA): maquina de estados con campos PRIVADOS (no npc.ai[]) porque es server-authoritative
  y los clientes derivan todo lo visual de la fraccion de vida; los proyectiles se generan solo en
  server/SP (`Main.netMode != MultiplayerClient`). Fases por %vida (70/35). Modulos elegidos por peso
  segun fase, sin repetir el anterior.
- Decision (arte): SIN arte propia (como todo el mod). El cuerpo reusa el sprite del Golem vanilla
  tintado + un nucleo de Soul dibujado en PreDraw; robusto (no crashea por frames). Se documenta como
  placeholder explicito.
- Decision (integracion): se apoya en los sistemas que YA existen en vez de duplicar: rareza+escala+EXP
  de EterniaGlobalNPC, cronometraje/registro de BossLogGlobalNPC, y una entrada REAL en el BossCodex.
- Decision (BossCodex lazy): el BossCodex paso de static ctor a init perezoso (`EnsureBuilt`) porque
  referenciar `ModContent.NPCType<Prototype01>()` en un static ctor correria antes de cargar el mod.
- Consecuencias: sin probar en juego (balance/IA a ojo); sin musica propia; sin treasure bag; MP sin
  auditar. Los materiales SoulAlloy quedan sin receta de uso inmediato (reservados para mejora de Souls
  futura) -- deuda consciente.
- Archivos: Content/NPCs/Bosses/Prototype01.cs, Content/Projectiles/Bosses/*, Content/Items/Bosses/*,
  Content/Items/Materials/PrototypeCore+SoulAlloy, Content/Items/Weapons/Boss/SoulforgedSabre,
  Content/Progression/BossCodex.cs.

## 2026-07-15 - Pociones de clase con hooks vanilla; Boss Codex por jugador y en singleplayer

- Estado: Aceptada.
- Contexto: el usuario pidio "pociones de clase y consumibles" y "una lista de bosses con toda
  la info: que dropea, la rareza mas alta que te ha salido, cuanto has tardado en eliminar".
- Decision (pociones): 8 consumibles universales que aplican su efecto via hooks VANILLA seguros
  (`player.GetDamage/GetCritChance/GetAttackSpeed`, `manaCost`, `whipRangeMultiplier`,
  `statDefense`, `endurance`, `lifeRegen`). Base `EterniaConsumable` + `EterniaPotionBuff`. NO se
  usaron los hooks `Acc*` de subclase (solo benefician a 1 de 12 subclases; desnivelado) ni un
  multiplicador de XP (tocaria el camino de red del EXP). Las 4 de clase base cubren melee/magia/
  ranged/invocacion, asi sirven a las 3 subclases de cada alma. Pendiente opcional: tonicos de
  mecanica (Coolant/Adrenaline/Focus...) si el usuario los quiere.
- Decision (Boss Codex): se reutiliza el sistema de rareza EXISTENTE (`EterniaGlobalNPC.rarity`,
  Common->Nightmare) como "la rareza mas alta que te ha salido". El registro es POR JUGADOR
  (`BossLogPlayer`, guardado con el personaje) y de alcance SINGLEPLAYER: se graba para
  `Main.LocalPlayer` en `OnKill` (nunca en servidor dedicado). El cronometraje usa
  `Main.GameUpdateCount` (spawn->muerte) por instancia de NPC. Un combate se considera terminado
  solo cuando NINGUNA pieza del grupo sigue viva (gusanos, Gemelos, manos del Moon Lord).
- Consecuencias: multijugador es un hueco conocido y aceptado (cada cliente registra lo que ve;
  no hay netcode para repartir el credito). El cronometraje de bosses con piezas que aparecen a
  mitad de pelea (cabeza libre del Golem) puede quedar corto -- cosmetico, sin probar en juego.
- Archivos: Content/Items/Consumables/*, Content/Buffs/*BrewBuff/*TonicBuff/EternalFeastBuff,
  Content/Progression/BossCodex.cs, Content/Players/BossLogPlayer.cs,
  Content/Globals/BossLogGlobalNPC.cs, Content/UI/BossLogUI.cs, EterniaKeybinds (tecla N).

## 2026-07-14 - Cada subclase de Invocador obtiene sus invocaciones de forma DISTINTA

- Estado: Aceptada (decision del usuario).
- Contexto: las 3 subclases del Summoner deben diferenciarse no solo por su mecanica, sino
  por COMO consigues tus invocaciones.
- Decision:
  - Beast Tamer -> las DOMA (debilitar a <=15% de vida + latigo). NO hay recetas para sus
    staves de bestia.
  - Tech Summoner -> las FABRICA. Sus drones se craftean SIEMPRE, en 2 etapas: forjas las
    piezas (Drone Chassis / Servo Core / Command Chip) con la chatarra tech que dropea en el
    mundo, y luego ENSAMBLAS el dron (cada uno de los 6 kits exige las 3 piezas + material de
    tier). Ningun dron se dropea ni se encuentra.
  - Advanced Summoner -> FUSIONA sus propias invocaciones. Solo el Wisp Lantern (la SEMILLA)
    se craftea de materiales crudos y es repetible; TODO lo demas se fusiona a partir de
    staves que YA posees, y esas staves SE CONSUMEN. Cadena: 2 Wisp -> Spirit Soldier;
    Soldier+Wisp -> Construct; Construct+Soldier -> Fusion Golem; Golem+Construct -> Arc
    Sentinel; Sentinel+Golem -> Singularity Wraith. Encaja con su afinidad "Fusion" y crea
    tension con su mecanica LEGION (quieres el roster lleno, pero fusionar te come staves ->
    hay que re-craftear semillas).
- Consecuencias: no quitar las recetas a los DroneKit. El test
  `tests/TechSummonerSourceSmokeTest.ps1` lo hace cumplir (falla si un kit pierde su receta o
  alguna de las 3 piezas). El crafteo de drones reutiliza a proposito la economia de
  materiales tech del Energy Gunner (EnergeticFragment/DamagedCircuit/EnergyCrystal/
  PlasmaCore/AncientBattery) en vez de inventar materiales nuevos.
- Archivos relacionados: Content/Items/Weapons/Summoner/*DroneKit.cs,
  Content/Items/Materials/{DroneComponent,DroneChassis,ServoCore,CommandChip}.cs,
  Content/Taming/BeastTameRegistry.cs (el contraste con la doma).

## 2026-07-14 - El Beast Tamer obtiene sus bestias DOMANDO, no crafteando

- Estado: Aceptada (decision del usuario).
- Contexto: el Beast Tamer se armo primero con staves crafteables. El usuario quiere que la
  identidad sea DOMAR criaturas para obtenerlas (como el Nigromante domina para coleccionar).
- Decision: cada una de las 6 bestias se desbloquea DOMANDO una criatura vanilla, no
  crafteando. Metodo de doma: debilitar a <=15% de vida y golpear con el latigo -> 40% de
  probabilidad -> desbloquea la bestia y entrega su staff. Se mantienen las 6 bestias y su
  progresion; solo cambia la obtencion (craft -> doma).
- Consecuencias: no hay recetas para las staves de bestia. Mapa criatura->bestia en
  BeastTameRegistry (editable). Vanilla no tiene raptor/sabertooth literales -> se usa el
  fit tematico mas cercano (Giant Flying Fox, Werewolf), reasignable. La doma funciona para
  cualquier Summoner (para coleccionar antes de la promocion a Beast Tamer).
- Archivos relacionados: Content/Taming/BeastTameRegistry.cs,
  Content/Players/BeastTamingPlayer.cs, Content/Items/Weapons/Summoner/*Totem.cs / *Fang.cs
  / Wyrmcaller.cs (sin recetas).

## 2026-07-14 - Los 3 Ranger no se solapan; el Gunner es fuego rapido, no francotirador

- Estado: Aceptada (decision del usuario).
- Contexto: las 3 subclases visibles del Ranger deben tener identidades distintas. El
  Archer ya ocupa la fantasia de precision/distancia/burst (francotirador de arco) y el
  Energy Gunner la de fuego sostenido con gestion de calor. Para el Gunner se considero una
  mecanica de "doble postura" (Precision/Supresion) que abarcaba metralletas y
  francotiradores; el usuario la descarto.
- Decision: el Gunner NO cambia de postura y NO es el francotirador. Es el pistolero de
  FUEGO RAPIDO, con mecanica de MOMENTUM (racha de fuego sostenido: sube al acertar, baja al
  parar/fallar; al tope enciende Dead Eye). La fantasia de francotirador puro (un disparo,
  mucho daño) se reserva para una FUTURA clase de francotirador dedicada.
- Consecuencias: la mecanica de Momentum favorece armas de balas rapidas (metralletas/SMG)
  por diseño; los rifles lentos apenas la mueven -> quedan como territorio de la futura
  clase. No implementar un arquetipo francotirador dentro del Gunner.
- Archivos relacionados: Content/Players/GunnerPlayer.cs,
  Content/Globals/GunnerGlobalProjectile.cs, Content/UI/GunnerUI.cs,
  Content/Passives/PassiveRegistry.cs (rama Gun).

## 2026-07-10 - El Nigromante usa Vida Reservada + drenaje de mana (NO minion slots)

- Estado: Aceptada (spec del usuario). Reemplaza al Mago del Infinito en la v1 (el
  Nigromante ya era subclase de Invocador/Shadow; el Infinito queda sin construir).
- Contexto: el Nigromante previo era un summoner de slots. El usuario redefinio la
  identidad: NO usa minion slots.
- Decision (Fase 1 - nucleo):
  - Cada invocacion RESERVA un % de la vida maxima (baja statLifeMax2 mientras exista) y
    DRENA mana por segundo. Sin cap de cantidad: el limite es cuanta vida/mana puedes
    sostener (tope de reserva 90%).
  - Si el mana se agota, se despawnea la invocacion MAS DEBIL primero (menor
    ReservePercent = menor importancia).
  - ShadowAffinity (-hasta 40%), Bone Conduit (-20%) y milestones (-hasta 30%) alivian
    la reserva (un nigromante profundo mantiene mas no-muertos).
  - BaseNecroMinion: SlotCost -> ReservePercent; ya no se auto-mata sin mana (lo gestiona
    el player); solo hace fade visual.
- Consecuencias:
  - El libro de invocacion ya no chequea slots; permite invocar mientras
    ReservedLifeFraction < 0.9.
  - Fases pendientes (spec completo): Grimorio de la Muerte (coleccion permanente),
    sistema de Almas (matar N enemigos -> drop de <Enemy> Soul -> usar en el Grimorio
    -> desbloquea la criatura), mas criaturas + almas de jefe (versiones menores).
- Archivos: Content/Players/NecromancerPlayer.cs,
  Content/Projectiles/Necromancer/BaseNecroMinion.cs + SkeletonMinion,
  Content/Items/Weapons/Summoner/BeginnerNecromancyBook.cs, UI (Necromancer/SoulUI).

## 2026-07-10 - El Mago de Maldiciones es un sistema de dos fases (energia -> corrupcion)

- Estado: Aceptada (spec del usuario).
- Contexto: la mecanica previa gateaba TODO (energia, corrupcion, burst) al Cursed Mage
  promovido, y el Burst era un buff sostenido. El usuario redefinio la identidad en dos
  fases con un Burst distinto.
- Decision:
  - PRE-HARDMODE: la Energia Maldita existe para cualquier Mago con regen FIJA; las armas
    de maldicion la gastan (no subclass-locked). No hay Corrupcion ni Burst. Es
    entrenamiento del recurso (paralelo al contador de Combo del Peleador pre-HM).
  - HARDMODE (Cursed Mage): la Corrupcion (0-200) pasa a ser el eje riesgo/recompensa
    CONTINUO -> mas regen + mas daño/vel magica, a cambio de -def/-vida/+daño recibido, y
    Colapso Maldito arriba. `TotalCorruption` = 0 fuera del Cursed Mage promovido.
  - Cursed Burst = descarga: gasta TODA la corrupcion en una explosion escalada, la
    resetea y refunde energia (antes: buff sostenido + backlash).
- Consecuencias:
  - La regen de energia ya no depende de la corrupcion pre-HM (regen fija).
  - Los accesorios de maldicion (BloodCurse/WeakCurse) siguen sumando BaseCorruption pero
    solo cuenta en HM (TotalCorruption gated); su coste de vida se mantiene.
  - Pendiente: rama Curse que moldee la mecanica; arsenal de maldicion; UI de energia
    pre-HM. Balance por tunear in-game.
- Archivos: Content/Players/CursedMagePlayer.cs, Content/UI/CursedMageUI.cs.

## 2026-07-10 - Los Escudos son una categoria de arma con Aura Defensiva (daño Generic)

- Estado: Aceptada (spec del usuario).
- Contexto: el usuario definio los "Escudos" como una categoria de arma completamente
  distinta. No hay golpe cuerpo a cuerpo tradicional: se mantiene clic izquierdo,
  el escudo se levanta y tras ~0.5s proyecta un Aura Defensiva que hace daño continuo
  a los enemigos cercanos mientras se sostenga. El "Escudero" (subclase Guardian de
  afinidad Defensa) es quien saca el maximo, pero CUALQUIER clase puede usar escudos.
- Decision:
  - Mecanica base compartida en `IShieldWeapon` + `DefensiveAuraProjectile`
    (canalizado con `Item.channel`, spin-up de 30 ticks, pulsos de daño manuales por
    radio pequeño ~2.5-3 tiles, se mata al soltar). Cada escudo define daño, intervalo
    de pulso, radio, color y un efecto de personalidad (OnAuraHit / OnAuraPulse).
  - Daño del aura = **DamageClass.Generic** (no Melee): para que "cualquier clase"
    lo use de verdad y se beneficie por igual. NO subclass-locked. Se decidio Generic
    sobre Melee precisamente por el requisito "cualquier clase puede utilizar escudos".
  - Payoff del Escudero (Guardian): `GuardianPlayer.AuraDamageMultiplier()` escala el
    aura con la Defensa (+1%/5 def) y `AuraRadiusMultiplier()` da +15% de radio, ambos
    solo si IsActiveGuardian. "Escalado del daño con la Defensa" del spec.
  - El TrainingShield (premio de promocion Guardian) se dejo INTACTO por ahora (sigue
    siendo melee LightRed, no-crafteable, subclass-locked) para no romper los tests de
    balance/promocion; convertirlo al aura es un paso posterior.
- Consecuencias:
  - La rama de pasivas de Defensa AUN es de stats planos (def/DR/vida). El spec quiere
    que las pasivas del Escudero moldeen el aura (daño, radio, efectos, duracion de
    guardia, boosts temporales) -> pendiente: rediseñar la rama como se hizo con Combo.
  - Sin recurso de "Resistencia" todavia (el spec lo menciona como futuro: mantener el
    aura podria consumirlo).
  - Balance por tunear in-game; nada probado en juego.
- Archivos relacionados: Content/Items/IShieldWeapon.cs,
  Content/Projectiles/Guardian/DefensiveAuraProjectile.cs,
  Content/Items/Weapons/Guardian/{Wooden,Iron,Corrupt,Glacial,Ember,Holy}Shield.cs,
  Content/Players/GuardianPlayer.cs.

## 2026-07-10 - El Combo del Peleador es pasivo-driven (no da bonos por si solo)

- Estado: Aceptada (spec del usuario).
- Contexto: el Fighter daba bonos directos por combo (move/atk speed, dano hasta 2x)
  y sus nodos de pasiva daban stats melee planos. El usuario definio una identidad
  distinta para el "Peleador".
- Decision:
  - El Combo por si mismo NO otorga nada. Es un contador (20 base, 2.5s) que el
    ARBOL de pasivas convierte en efectos. Esto permite builds distintas sin cambiar
    la mecanica base.
  - Los nodos de la rama Combo dejan de dar stats planos (se quitaron de
    EterniaStatsPlayer) y ahora modifican el Combo (efectos leidos en FighterPlayer
    con `HasActivePassive("<nodo>")`, que ademas satisface el test de coverage).
  - El keystone de Combo es un buff CONDICIONAL (Frenesi al maximo), manejado por
    FighterPlayer, no un bono plano en KeystonePlayer.
  - Remate = tecnica de la tecla Skill que gasta el combo (paralelo a la Ejecucion
    del Espadachin). La distancia sigue premiando el cuerpo a cuerpo (100% pegado).
- Consecuencias:
  - Un Peleador sin pasivas de Combo no obtiene beneficio del combo -> se espera que
    invierta la rama (coherente con "el arbol define la build").
  - Balance por tunear in-game.
- Archivos: `Content/Players/FighterPlayer.cs`, `FighterSkillPlayer.cs`,
  `Content/Projectiles/FighterPunchProjectile.cs`, `Content/Passives/PassiveRegistry.cs`,
  `Content/Players/EterniaStatsPlayer.cs`, `Content/Players/KeystonePlayer.cs`.

## 2026-07-09 - Un recurso es una mecanica de SUBCLASE, no de clase base

- Estado: Aceptada.
- Contexto: la clase base (sin promover) tenia su propio recurso de combate
  (Momentum / Charge / Focus / Bond): subia al pegar, decaia, y escalaba dano y
  velocidad. Genero varias iteraciones fallidas (buff, nodo de desbloqueo, barra).
  El usuario decidio quitarlo.
- Decision:
  - Las 4 clases base NO tienen recurso ni medidor. Su identidad pre-promocion son
    los `+stat` fijos de `BaseClassPlayer.PostUpdateEquips`.
  - Un "recurso" (barra/medidor + tecnica) es exclusivamente una mecanica de
    SUBCLASE. Esto refuerza que la promocion es el momento en que la clase "cobra
    vida" mecanicamente.
  - `BaseClassPlayer` se conserva solo por los `+stat` y por `IsActiveBaseClass`
    (que el test de gating exige como punto unico de chequeo).
- Consecuencias:
  - La pre-promocion es mas simple pero mas sosa; validar in-game si hace falta
    compensar los `+stat` fijos.
  - Se elimino `BaseClassResourceUI` y su test; `SoulUI` muestra "None - promote to
    gain one" en la fila Resource de una clase base.
- Archivos: `Content/Players/BaseClassPlayer.cs`, `Content/UI/SoulUI.cs`.

## 2026-07-09 - [DESCARTADA] Recursos como buff (no barras flotantes) + nodo "Core" de desbloqueo

- Estado: DESCARTADA (revertida el mismo dia). El usuario decidio que el buff+nodo
  del recurso base fue mala idea y pidio volver a la barra flotante pero mejorada.
  En su lugar: la barra flotante base ahora solo aparece cuando hay recurso (fade
  in/out) y tiene un dibujo mas pulido. La idea de "recursos como buff" para las
  subclases NO se aplico. Ver change-log 2026-07-09 (REVERT + mejora visual).
- Contexto: las barras de recurso flotando sobre el personaje se ven mal. El usuario
  pidio mostrarlas como buff y desbloquear el recurso de clase base con un nodo.
- Decision:
  - Los recursos se muestran como BUFF en la barra de buffs, no como barra flotante.
    Se usa UN solo buff dinamico (`ClassResourceBuff`) cuyo nombre/tooltip se leen en
    vivo del recurso activo -> 1 clase + 1 icono sirven para cualquier recurso (no 22
    clases/iconos). El icono se genera por codigo (orbe) por falta de arte a mano.
  - "Desbloquear con un nodo": se introduce un pseudo-branch de afinidad **"Core"**
    con 1 nodo por clase. Encaja en el sistema existente porque los grupos del arbol
    se arman dinamicamente por afinidad y `AddAffinity`/sidebar ignoran afinidades
    desconocidas; solo hubo que excluir "Core" del padding. Es la via de menor riesgo
    para meter un nodo "de clase" fuera de las ramas de afinidad.
  - Las barras viejas NO se borran: se apagan tras un flag `readonly` (mantiene verdes
    los tests source que verifican esas UIs y permite revertir). Se limpiaran cuando
    la etapa 2 este validada in-game.
  - Etapa por etapa (no todo de golpe) porque tocar las 18 barras implica 13 UIs
    (algunas interactivas) + 6 tests y no hay validacion in-game.
- Consecuencias:
  - Un jugador nuevo debe gastar 1 punto en el nodo Core para activar su recurso base
    (antes era automatico). Es intencional ("desbloqueo").
  - Etapa 2: extender el mapeo del buff a las 18 subclases y apagar sus UIs.
- Archivos: `Content/Buffs/ClassResourceBuff.cs(.png)`, `Content/Players/BaseClassPlayer.cs`,
  `Content/Passives/PassiveRegistry.cs`, `Content/UI/PassiveUI.cs` (color "Core"),
  `Content/UI/BaseClassResourceUI.cs`.

## 2026-07-09 - Balance del arbol: las descripciones deben ser honestas y el cap de afinidad no debe matar la mitad profunda de la rama

- Estado: Aceptada.
- Contexto: auditoria pedida por el usuario ("cada nodo balanceado + se ve
  crecimiento"). Dos hallazgos: (1) varias descripciones de nodo no coincidian con
  el efecto real (p. ej. Music prometia "ally buffs" pero daba self-buffs porque
  las auras multiplayer no estan implementadas); (2) `ApplyAffinityMastery` capeaba
  la afinidad en 40, pero los nodos notables de una rama ya suman ~63 -> los ~11
  nodos Minor de relleno no daban ningun stat directo (capeados).
- Decision:
  - La descripcion de cada nodo DEBE reflejar el efecto runtime real. Cuando el
    efecto "ideal" (auras a aliados) no esta implementado, la descripcion se ajusta
    al self-buff que si se aplica (no se promete lo que no se da).
  - El cap de afinidad se sube a 75 para que llenar una rama completa (notables +
    Minor) siga aportando crecimiento en vez de aplanarse a mitad de camino.
  - Los efectos "por nombre" siguen en `EterniaStatsPlayer`/subclase; los Minor
    (nombre interpolado) siguen aportando solo via afinidad -> por eso el cap
    importa para que el relleno no sea inutil.
- Consecuencias:
  - Subir el cap sube ~+5% el bonus de mastery de una rama full-invertida; queda
    por validar in-game (no trivializa por si solo, es inversion de ~20 puntos).
  - Si a futuro se implementan auras reales de soporte (Music/Arcane), habra que
    volver a alinear descripcion<->efecto.
- Archivos: `Content/Passives/PassiveRegistry.cs` (descripciones),
  `Content/Players/EterniaStatsPlayer.cs` (`AffinityCap`).

## 2026-07-09 - Cada subclase debe tener una mecanica signature (no solo stats)

- Estado: Aceptada.
- Contexto: el usuario pidio mejorar la mecanica de cada subclase al estilo del
  Espadachin. Al auditar, 5 subclases (Infinity Mage, Arcane Bard, Beast Tamer,
  Advanced Summoner, Tech Summoner) eran solo `+stat` plano, sin identidad de
  juego; las otras 13 ya tenian recurso/tecnica propios.
- Decision:
  - Cada subclase tiene su propio `ModPlayer` con una mecanica signature =
    recurso construido en combate + payoff (pasivo continuo y/o tecnica activa).
    Patron calcado del Espadachin: `IsActiveX()` para gating, `SkillKey` +
    `SkillPlayer` para la tecnica con cooldown compartido, feedback CombatText/Dust.
  - Cada una debe SENTIRSE distinta (verbo distinto): build-and-spend (Infinity),
    momento-que-decae sin gasto (Bard), frenesi de manada (Beast), sinergia por
    tropa llena + exceder tope (Advanced), bateria + escudo (Tech).
  - Los `+stat` base preexistentes en `SubclassEffectsPlayer` se conservan como
    baseline; la mecanica stackea encima (no se revierte nada existente).
- Consecuencias:
  - `SkillKey` (Q) queda multiplexado por subclase: no colisiona porque solo una
    subclase esta activa a la vez y cada handler filtra con su `IsActiveX()`.
  - El balance del baseline+mecanica queda por tunear con pruebas in-game.
- Archivos relacionados: `Content/Players/{InfinityMage,ArcaneBard,BeastTamer,
  AdvancedSummoner,TechSummoner}Player.cs`, `Content/Players/SubclassEffectsPlayer.cs`,
  `Content/Players/SkillPlayer.cs`, `Content/Systems/EterniaKeybinds.cs`.

## 2026-07-08 - Sangrado: solo espadas y chance visible (reversion de spec)

- Estado: Aceptada (revierte dos puntos del spec original del Espadachin, a
  peticion explicita del usuario).
- Contexto: el spec original decia "armas de filo compatibles" con "probabilidad
  completamente oculta". El usuario pidio cambiarlo: solo **espadas** y **mostrar
  el porcentaje**.
- Decision:
  - El sangrado se ata al **tipo de arma** via `EterniaGlobalItem.IsSword`
    (Swing/Rapier + melee, sin pick/axe/hammer). Cualquier espada, vanilla o del
    mod, lo aplica para un Guerrero activo.
  - `IBleedWeapon` deja de ser "el unico que sangra" y pasa a ser un **override de
    chance** para espadas insignia; el resto usa `DefaultSwordBleedChance`.
  - El chance es **visible** en el tooltip (solo para Guerreros activos), mostrando
    el efectivo (base + afinidad Bleed).
- Consecuencias:
  - Mecanica mas tangible: funciona con la espada que el jugador tenga, y es
    transparente. Si se quisiera limitar a espadas del mod, bastaria con exigir
    `IBleedWeapon` en `IsSword`.
- Archivos relacionados:
  - `Content/Globals/EterniaGlobalItem.cs`, `Content/Players/WarriorBleedPlayer.cs`,
    `Content/Players/SwordsmanPlayer.cs`, `Content/Items/IBleedWeapon.cs`

## 2026-07-08 - Rastro Carmesi: recurso exclusivo del Espadachin (Fase 2)

- Estado: Aceptada.
- Contexto: Fase 2 del rediseno del Espadachin. El diseno pide un recurso propio,
  ganado en combate, sin auto-regen, gastado solo por tecnicas, con barra propia y
  logica separada del sangrado.
- Decision:
  - `CrimsonTrailPlayer` guarda el recurso; solo existe/acumula con
    `IsActiveSwordsman` (reusa el helper Soul-gated); `ResetEffects` lo pone en 0
    fuera de Espadachin. Sin `PostUpdate` (nada de regeneracion automatica). Gain
    en `SwordsmanPlayer.OnHitNPCWithItem` (12 primera sangre / 6 sostener). Persiste.
  - `SwordsmanSkillPlayer` = unico sumidero: tecla `SkillKey` (Q) + cooldown
    compartido `SkillPlayer`; consume `TechniqueCost` (50) y ejecuta un burst AoE
    sobre sangrantes cercanos (`SimpleStrikeNPC`), recuperando el "EXECUTE!".
  - `CrimsonTrailUI` = barra world-anchored solo-Espadachin (clon de `BerserkerUI`).
- Consecuencias:
  - Se recupera el burst que la Fase 1 habia retirado, ahora como gasto de recurso
    (decision del usuario), cerrando el bucle: golpear -> sangrar -> cargar -> Q.
  - El recurso es local del jugador (no necesita packet MP); el burst usa el
    netcode propio de `SimpleStrikeNPC`.
- Archivos relacionados:
  - `Content/Players/CrimsonTrailPlayer.cs`, `Content/Players/SwordsmanSkillPlayer.cs`,
    `Content/UI/CrimsonTrailUI.cs`, `Content/Players/SwordsmanPlayer.cs`

## 2026-07-08 - Sangrado = mecanica del Guerrero (no del Espadachin)

- Estado: Aceptada.
- Contexto: el usuario entrego un diseno del Espadachin. Pide que el Sangrado sea
  un debuff propio del mod, de las armas de filo con probabilidad oculta, de un
  solo nivel y dano fijo, controlado por el arbol del Guerrero y reutilizable por
  futuras subclases; y que el Espadachin lo explote via un recurso aparte (Rastro
  Carmesi). Se acordo hacerlo en fases: Fase 1 = el Sangrado del Guerrero.
- Decision:
  - `BleedDebuff : ModBuff` = debuff real y visible; DoT y atribucion de owner en
    `BleedGlobalNPC` (un nivel, `BaseBleedDamage` fijo + afinidad Bleed).
  - `IBleedWeapon` marca armas de filo con `BleedChance` **oculto**; la aplicacion
    se centraliza en `WarriorBleedPlayer` (class-wide, cualquier Warrior Soul).
  - El arbol Bleed modifica atributos via afinidad (chance/duracion/dano) + pasivas
    con nombre (`Blood Flow` duracion, `Execution` dano vs sangrante).
  - El Espadachin conserva su `OnHitNPCWithItem` gateado como **maestria**
    (garantiza el sangrado); ahi enganchara el Rastro Carmesi en Fase 2.
- Consecuencias:
  - Se **reemplaza** el sistema previo de 5 stacks + "EXECUTE!" (decision explicita
    del usuario: el EXECUTE pasa a ser una tecnica del Rastro Carmesi en Fase 2).
    En la Fase 1 el Espadachin queda sin ese burst hasta que llegue la Fase 2.
  - Se reescribio `tests/SwordsmanBleedSourceSmokeTest.ps1` al nuevo diseno.
  - Los tests de gating exigen que `SwordsmanPlayer` mantenga `IsActiveSwordsman` +
    `OnHitNPCWithItem`, y que `SubclassEffectsPlayer` mantenga los 18
    `IsActiveSubclass`; ambos se respetaron.
  - Sync MP del debuff es best-effort (cliente-driven), igual que el sistema previo.
- Archivos relacionados:
  - `Content/Buffs/BleedDebuff.cs`, `Content/Items/IBleedWeapon.cs`,
    `Content/Players/WarriorBleedPlayer.cs`, `Content/NPCs/BleedGlobalNPC.cs`,
    `Content/Players/SwordsmanPlayer.cs`, `Content/Players/SubclassEffectsPlayer.cs`

## 2026-07-08 - Profundidad de los arboles de pasivas: 5 nodos por rama

- Estado: Aceptada.
- Contexto: cada rama de afinidad tenia 3 nodos; el usuario pidio "mejorar el
  arbol de pasivas de cada clase porque ahorita solo hay 3 mejoras por subclase".
- Decision: profundizar cada una de las 18 ramas a 5 nodos con escalado uniforme
  (tier 4 = coste 2 / afinidad 6; tier 5 = coste 3 / afinidad 7) y un efecto real
  codificado por nombre en `EterniaStatsPlayer`, siguiendo el patron existente.
- Consecuencias:
  - La afinidad maxima por rama sube de 12 a 25, pero la promocion sigue siendo
    RELATIVA (gana la afinidad dominante en `ClassPromotionRules`, sin umbral
    absoluto), asi que subir simetricamente todas las ramas no rompe la seleccion
    de subclase; solo abarata llegar a la rama en la que mas inviertes.
  - Los efectos nuevos son bonos planos siempre-activos (via el gran metodo de
    `EterniaStatsPlayer`); los condicionales siguen en los ModPlayer de subclase
    (Swordsman/YoyoMaster/Stunner/etc.).
- Archivos relacionados:
  - `Content/Passives/PassiveRegistry.cs`
  - `Content/Players/EterniaStatsPlayer.cs`
  - `tests/PassiveTreeDepthSourceSmokeTest.ps1`

## 2026-07-06 - Activar una Class Soul ya no regala arma inicial

- Estado: Aceptada.
- Contexto: el usuario pidio que al activar una Class Soul ya no se entregue un
  arma inicial automatica.
- Decision: eliminar el sistema de arma inicial (`GiveStarterWeaponIfNeeded` y los
  flags `*StarterGiven`). La Soul solo define la clase.
- Consecuencias:
  - Las armas de clase (TrainingBlade/ApprenticeWand/TrainingBow/TrainingWhip) YA
    eran crafteables; se simplificaron a 10 madera en la mesa de trabajo para que
    cualquier clase se arme desde el minuto 1 (evita el death-trap de la Copper
    Shortsword). Mitigacion resuelta.
- Archivos relacionados:
  - `Content/Players/EterniaPlayer.cs`
  - `tests/StarterLoadoutSourceSmokeTest.ps1`

## 2026-07-06 - Penalizacion por no tener Soul equipada (invierte fresh-player)

- Estado: Aceptada.
- Contexto: el usuario probo con una Empty Soul en inventario y esperaba castigo.
  El diseno anterior solo penalizaba al poseer una Class Soul sin equipar, y dejaba
  sin castigo al jugador sin Souls. El usuario decidio: "un cuerpo siempre ocupa
  una soul" -> castigar SIEMPRE que no haya Soul equipada.
- Decision:
  - `ApplyNoSoulPenalty` se dispara cuando `ActiveSoul == None` (ninguna Soul
    equipada), incluido el jugador recien creado. REEMPLAZA el invariante previo
    "fresh player sin Soul no recibe penalizacion".
  - Equipar cualquier Soul (Empty o Class) quita la penalizacion. Empty no activa
    clase pero cuenta como "cuerpo con alma".
  - El debuff mostrado es `SoulLessDebuff` ("Alma Perdida" / "Un cuerpo sin alma
    no sirve..."). Se elimino el debuff redundante `NoSoulDebuff` (era huerfano:
    el texto vivo se mostraba en ingles y `SoulLessDebuff` no se aplicaba nunca).
  - La penalizacion ya NO depende de escanear el inventario
    (`HasClassSoulAvailable`/`HasAnyClassSoulItem`), por lo que la "fuga" de
    guardar la Soul en el banco/Void Vault queda cerrada de raiz.
- Consecuencias:
  - Quedan 2 debuffs: `SoulLessDebuff` (sin Soul) y `SoulViolationDebuff` (arma).
  - `SoulInventory.HasAnyClassSoulItem` queda sin uso en la penalizacion (se
    conserva como API; el onboarding del NPC sigue usando `HasAnySoulItem`).
  - Actualizados `ai-handoff.md`, `current-state.md`, `gameplay-systems.md`.
- Archivos relacionados:
  - `Content/Players/EterniaPlayer.cs`
  - `Content/Buffs/SoulLessDebuff.cs` (aplicado), `Content/Buffs/NoSoulDebuff.cs` (ELIMINADO)
  - `Localization/en-US_Mods.ETERNIA.hjson`
  - `tests/NoSoulPenaltySourceSmokeTest.ps1` (nuevo), `tests/SoulInventorySourceSmokeTest.ps1`, `tests/ResourceTexturePathsSourceSmokeTest.ps1`

## 2026-07-06 - Summoner conserva sus 4 rutas (Opcion B)

- Estado: Aceptada.
- Contexto: la entrada del 2026-07-03 dejo abierta la duda A vs B. Un assessment
  del codigo confirmo que las 4 subclases de Summoner (Beast Tamer, Advanced
  Summoner, Tech Summoner, Necromancer) estan implementadas (pasiva + arma de
  recompensa), compilan y estan gateadas por Soul/subclase. No hay nada roto ni
  bloqueo tecnico; Necromancer ya reemplazo a Cartomancer en el slot Shadow.
- Decision: Opcion B. Summoner mantiene sus 4 rutas, simetrico con Mage/Ranger.
  NO se recorta a solo Necromancer.
- Consecuencias:
  - No borrar `BeastWhip`/`FusionWhip`/`TechWhip` ni sus proyectiles/rewards.
  - No hace falta migracion de save por promociones eliminadas.
  - El "P0 - Decidir y limpiar Summoner" del roadmap queda cerrado como decision,
    no como bloqueo.
- Archivos relacionados:
  - `Content/Progression/ClassPromotionRules.cs`
  - `Content/Players/SubclassEffectsPlayer.cs`
  - `Content/Players/PromotionRewardPlayer.cs`
  - `docs/roadmap-known-issues.md`

## 2026-07-06 - Eternal NPC es Town NPC permanente

- Estado: Aceptada.
- Contexto: el NPC lo spawneaba un sistema solo para jugadores sin Soul y NO
  persistia al recargar el mundo (no era townNPC), asi que desaparecia. El usuario
  lo quiere permanente como la Guia.
- Decision: `EternalNPC` ahora es Town NPC (`townNPC=true`, aiStyle Passive,
  `CanTownNPCSpawn=true`, `SetNPCNameList`). Se muda a casas vacantes y se guarda
  con el mundo -> persiste. Se conserva `EternalNPCSystem` como fallback de
  onboarding (spawnea uno homeless para jugadores sin Soul y sin casa; no duplica
  porque revisa `NPC.AnyNPCs`).
- Consecuencias:
  - Requiere textura `_Head`. Se creo `Content/NPCs/EternalNPC_Head.png` como
    PLACEHOLDER (copia del sprite del cuerpo) -> reemplazar por un head propio.
  - El jugador necesita una casa vacante para que se mude (comportamiento townNPC).
  - Tests de chat/system sin cambios (se preservaron los patrones esperados).
- Archivos relacionados:
  - `Content/NPCs/EternalNPC.cs`
  - `Content/NPCs/EternalNPC_Head.png` (placeholder)
  - `Content/Systems/EternalNPCSystem.cs`

## 2026-07-06 - CORRECCION: en-US.hjson raiz es el archivo VIVO

- Estado: Aceptada. Reemplaza a "Localizacion: fuente canonica unica" (abajo),
  que tenia los archivos AL REVES.
- Contexto: la evidencia in-game (el debuff mostraba la clave cruda
  `Mods.Eternia.Buffs.SoulLessDebuff.Description`) demostro que el mod resuelve
  `Mods.Eternia.*`, es decir el `en-US.hjson` RAIZ, que tModLoader regenera y
  gestiona. El `Localization/en-US_Mods.ETERNIA.hjson` (`Mods.ETERNIA.*`) es el
  MUERTO. El workflow asumio el nombre interno `ETERNIA` desde la clase `Mod` y se
  equivoco; el efectivo para localizacion es `Eternia`.
- Decision: `en-US.hjson` (raiz, `Mods.Eternia.*`) es la fuente VIVA y UNICA. Los
  textos reales (ej. `SoulLessDebuff` = "Lost Soul") van AHI.
- Estado de ejecucion: COMPLETADO (2026-07-06). Se porto el contenido al archivo
  vivo, se re-apuntaron los 7 tests de localizacion a `en-US.hjson`, y se vacio el
  `Localization/en-US_Mods.ETERNIA.hjson` (muerto). Sigue en disco vaciado por
  OneDrive/tModLoader; para borrarlo, sacar el repo de OneDrive y `git rm`.
- Archivos relacionados:
  - `en-US.hjson` (vivo, gestionado por tModLoader)
  - `Localization/en-US_Mods.ETERNIA.hjson` (muerto)

## 2026-07-06 - Localizacion: fuente canonica unica [REEMPLAZADA - AL REVES]

- Estado: Reemplazada (tenia los archivos invertidos; ver correccion arriba).
- Contexto: existian dos archivos de localizacion. El `en-US.hjson` raiz estaba
  100% muerto (namespace `Mods.Eternia.*`; el nombre interno del mod es
  `ETERNIA`). El archivo `Localization/en-US_Mods.ETERNIA.hjson` es el que resuelve
  in-game via auto-prefijo `Mods.ETERNIA.*`.
- Decision: `Localization/en-US_Mods.ETERNIA.hjson` es la unica fuente de verdad.
  Se elimino `en-US.hjson`. Toda localizacion nueva va SOLO al archivo canonico
  como bloques top-level (Buffs, Items, NPCs, Projectiles, Keybinds), sin envolver
  en `Mods: {...}` (eso lo hace el auto-prefijo).
- Consecuencias:
  - Los tests de localizacion apuntan solo al archivo canonico.
  - `LocalizationIntegritySourceSmokeTest.ps1` protege contra self-refs, bloques
    `Mods:` muertos, placeholders y tooltips vacios.
- Archivos relacionados:
  - `Localization/en-US_Mods.ETERNIA.hjson`
  - `tests/LocalizationIntegritySourceSmokeTest.ps1`

## 2026-07-03 - Cartomancer queda descartado

- Estado: Aceptada.
- Contexto: el usuario indico que `Cartomancer` queda descartado de momento.
- Decision: no reintroducir `Cartomancer`, `CartomancerSoul`, armas/cartas o
  proyectiles de cartas.
- Consecuencias:
  - Mantener `RemovedCartomancerResidueSmokeTest.ps1`.
  - Evitar nombres, assets o localizacion de Cartomancer.
- Archivos relacionados:
  - `tests/RemovedCartomancerResidueSmokeTest.ps1`
  - `Content/Progression/ClassPromotionRules.cs`
  - `Content/Players/PromotionRewardPlayer.cs`

## 2026-07-03 - Penalizaciones de Soul son parte central del mod

- Estado: Aceptada.
- Contexto: el usuario pidio conservar la penalizacion de matar al jugador por
  arma incorrecta y una penalizacion fuerte por no tener Soul activa.
- Decision:
  - Arma incorrecta con Class Soul activa mata al jugador.
  - Tener Class Soul disponible pero no activa aplica no-Soul penalty fuerte.
  - Jugador nuevo sin Class Soul no debe ser castigado.
- Consecuencias:
  - No suavizar estas reglas sin aprobacion explicita.
  - Cualquier sistema nuevo de arma/proyectil debe respetar `SoulRules`.
- Archivos relacionados:
  - `Content/Players/EterniaPlayer.cs`
  - `Content/Souls/SoulRules.cs`
  - `Content/Souls/SoulInventory.cs`
  - `tests/SoulRulesBehaviorSmokeTest.ps1`
  - `tests/DamageClassCompatibilitySourceSmokeTest.ps1`

## 2026-07-03 - Souls se activan como accesorios

- Estado: Aceptada.
- Contexto: el flujo correcto definido por el usuario es recibir `EmptySoul` y
  craftearla a una de las 4 Class Souls.
- Decision:
  - `EmptySoul` no activa clase.
  - Class Souls activan clase al equiparse en slot de accesorio.
  - La receta de cada Class Soul consume `EmptySoul`.
- Consecuencias:
  - No volver a un sistema de Soul slot custom sin nueva decision.
  - UI debe mostrar estado activo desde `EterniaPlayer.ActiveSoul`.
- Archivos relacionados:
  - `Content/Items/Souls/ClassSoulItem.cs`
  - `Content/Items/Souls/EmptySoul.cs`
  - `Content/Players/EterniaPlayer.cs`
  - `tests/RemovedSoulSlotSystemSourceSmokeTest.ps1`
  - `tests/SoulInventorySourceSmokeTest.ps1`

## 2026-07-03 - Summoner/Necromancer aun requiere decision final

- Estado: Reemplazada (resuelta 2026-07-06 como Opcion B).
- Contexto: el usuario pidio implementar una nueva promocion para Summoner y se
  implemento `Necromancer`, pero el codigo aun conserva `Beast Tamer`,
  `Advanced Summoner` y `Tech Summoner`.
- Decision pendiente:
  - Opcion A: Summoner promociona solo a `Necromancer`.
  - Opcion B: `Necromancer` es una ruta mas dentro de varias promociones
    Summoner temporales.
- Consecuencias:
  - Si se elige opcion A, hay que limpiar reglas, rewards, pasivas, items,
    proyectiles, saves y tests.
  - Si se elige opcion B, hay que documentarlo como direccion oficial y ajustar
    UI/copy para no prometer una sola promocion.
- Archivos relacionados:
  - `Content/Progression/ClassPromotionRules.cs`
  - `Content/Players/SubclassPlayer.cs`
  - `Content/Players/PromotionRewardPlayer.cs`
  - `Content/Projectiles/Summoner/*`
  - `Content/Items/Weapons/Promotion/BeastWhip.cs`
  - `Content/Items/Weapons/Promotion/FusionWhip.cs`
  - `Content/Items/Weapons/Promotion/TechWhip.cs`
  - `docs/roadmap-known-issues.md`

## 2026-07-03 - UI debe centralizarse en EterniaUI

- Estado: Aceptada.
- Contexto: la UI anterior tenia paneles simples, malos layouts y overflows.
- Decision:
  - Nuevas UIs deben usar `EterniaUI` para paneles, texto, botones, tooltips,
    colores y close buttons.
  - Paneles grandes deben ser mutuamente exclusivos.
  - UI player-bound debe usar `ShouldDrawPlayerUI`.
- Consecuencias:
  - Evitar nuevos paneles con coordenadas fijas sin clamp.
  - Agregar tests source-level para patrones de UI.
- Archivos relacionados:
  - `Content/UI/EterniaUI.cs`
  - `Content/UI/PassiveUI.cs`
  - `Content/UI/StatsUI.cs`
  - `Content/UI/SoulUI.cs`
  - `Content/UI/SoulUISystem.cs`
  - `tests/UIReworkSourceSmokeTest.ps1`
  - `tests/ResponsiveUILayoutSourceSmokeTest.ps1`
  - `tests/UILifecycleSourceSmokeTest.ps1`


## 2026-09-10 - Un test de asset debe probar que el juego lo puede USAR, no que el archivo existe

- Estado: Aceptada.
- Contexto:
  - El dueno probo el mod y encontro dos cosas rotas: ningun casco se podia equipar,
    y el Eternal se partia en dos al caminar.
  - La suite pasaba 131/131 con los dos fallos dentro. Los tests de sprites
    comprobaban que el PNG existiera y midiera lo correcto. Eso era cierto en ambos
    casos: los archivos estaban, y median bien.
  - Lo que faltaba era de codigo, no de arte. Sin `[AutoloadEquip]` nadie registra la
    hoja `_Head.png`, asi que `GetEquipSlot` devuelve -1 y el casco no entra en la
    ranura. Y `Main.npcFrameCount` heredado del Guia corta la tira a una altura que
    no es 56, asi que cada fotograma sale cortado. Ninguno de los dos lanza excepcion.
- Decision:
  - Un test de asset tiene que atar el archivo al codigo que lo consume. No basta
    "existe y mide X"; hay que comprobar la declaracion que hace que el juego lo use:
    el atributo que lo registra, el numero de fotogramas, la ruta que lo resuelve.
  - Los numeros que parten un sheet (frame count, ancho de celda) deben ser literales
    en el archivo del contenido, nunca heredados de un ID vanilla. Heredarlos es
    invisible hasta que se ve en pantalla.
  - Todo aserto nuevo se verifica rompiendo el codigo a proposito y viendo que salte.
    Los dos de esta entrada se verificaron asi.
- Consecuencias:
  - El resto de los sprites nuevos (armaduras `_Body`/`_Legs`, bosses, minerales,
    iconos de UI) merece la misma pasada con la pregunta correcta.
  - Los tests de sprites dejan de ser solo de imagen: ahora leen el `.cs` tambien, lo
    que los acopla al codigo a proposito.
- Archivos relacionados:
  - `Content/Items/Armor/*Set.cs`
  - `Content/NPCs/EternalNPC.cs`
  - `tests/ArmorEquipTextureSourceSmokeTest.ps1`
  - `tests/EternalNPCSpriteSourceSmokeTest.ps1`

## 2026-09-11 - El color del tajo vive en el sprite; un sprite por SlashStyle

- Estado: Aceptada.
- Contexto:
  - Las 19 espadas lanzaban cuatro medialunas blancas compartidas, tenidas por SlashColor al
    dibujar. Un tinte multiplicativo solo puede OSCURECER una mascara blanca: con un
    SlashColor de (135, 25, 30) el tajo entero es un bloque rojo oscuro y plano. No hay
    manera de tener borde oscuro, cuerpo saturado y punta casi blanca con ese esquema.
  - Medido en Calamity: 30 de 36 beams de espada llevan el color horneado en el archivo y se
    dibujan sin tinte; los pocos que son mascaras tenidas son los que se ven planos.
- Decision:
  - Un PNG por valor de SlashStyle en Content/Projectiles/Warrior/Slashes/, generado por
    tools/gen_slashes.ps1 a partir del SlashColor de su arma (leido del .cs). Los proyectiles
    lo dibujan con Color.White; SlashColor sigue mandando en polvo y luz.
  - La fuente de verdad del color sigue siendo el .cs del arma, y la coherencia la vigila un
    test (tono del sprite = tono del SlashColor). Cambiar un color sin regenerar falla la
    suite; por eso el generador entra en el repo (antes vivian todos fuera de el).
  - Los numeros que atan arte y codigo se comprueban en el test: orientacion (+x, o -y donde
    el codigo suma PiOver2), un archivo por valor del enum, y ningun par de sprites identico.
- Consecuencias:
  - Anadir un estilo = anadir un valor al enum + una silueta al generador + regenerar. Si
    falta el PNG, el mod no carga (CrimsonSlash pide las 19 texturas al arrancar).
  - GetAlpha / tintes fijos en los proyectiles que comparten esta carpeta deben ser blancos;
    un Color(150, 20, 28) sobre un sprite coloreado mata sus verdes y azules.
- Archivos relacionados:
  - `Content/Projectiles/Warrior/CrimsonSlash.cs`
  - `Content/Projectiles/Warrior/Slashes/`
  - `tools/gen_slashes.ps1`
  - `tests/SwordSlashSpriteSourceSmokeTest.ps1`
  - `docs/swordsman-weapons.md`

## 2026-09-11 - Cada invocacion tiene su hoja: 4 frames, mirando a la derecha; los latigos, la disposicion vanilla

- Estado: Aceptada.
- Contexto: las 23 invocaciones no tenian arte. Las 18 del Summoner (manada, legion, flota)
  dibujaban el icono del Summoner Soul; las 5 del Necromancer compartian un esqueleto; el
  laser del dron tomaba prestado el rayo; los 13 latigos eran una linea de MagicPixel; los
  3 latigos de promocion llevaban el icono del Soul en el inventario. Un lobo, un golem y un
  dron eran la misma bolita. El dueno pidio sprites para todo ("dale con todo").
- Decision:
  - Cada minion concreto tiene `<Clase>.png` junto a su .cs (ruta por defecto de tML; las
    bases ya no sobreescriben Texture). Hoja vertical de 4 frames del mismo tamano; la base
    de cada familia declara `Main.projFrames[Type] = Frames` (const 4) y avanza
    `Projectile.frame` en su AI. Los sprites miran a la DERECHA y `spriteDirection` los
    voltea; el dibujo por defecto de tML hace el resto (frame, flip, rotacion, escala).
  - Lenguaje por familia: la manada corre (ciclo de 4, mas rapido cuanto mas rapido vuela;
    el wyvern aletea); la legion flota (cola/brillo parpadean); la flota mantiene el rotor
    borroso y las luces encendiendose, y los drones YA NO GIRAN sobre si mismos (un canon
    que da vueltas esta mal): se inclinan con la velocidad y miran a su objetivo; los
    no-muertos arrastran los pies (los ojos y el slime derivan).
  - Latigos: hoja 22x140 = 5 frames de 22x28 (mango, tres tramos de latigo de grueso a fino,
    punta), el latigo corre HACIA ABAJO en la hoja, origen (11, 8): medido en los latigos
    vanilla decodificados (Projectile_847/848/912-914). PreDraw recorre los puntos de control
    y coloca un frame en cada uno rotado hacia el siguiente. Debajo queda un cordon fino del
    color del latigo (lo que antes era todo el dibujo) para tapar los huecos al estirar.
  - Tamanos medidos en minions vanilla decodificados (Hornet 44x38x3, UFO 38x32x4, Raven
    28x32x8, pinzon 30x20x6): 28-56 px de lado, 3-8 frames. Los nuestros: 22-56 de lado,
    4 frames, 100 % bloques 2x2.
  - Generadores en tools/: `sprite-kit.ps1` (rejilla de claves de paleta, elipse/poligono/
    segmento, rim de 1 px, tono iluminado arriba-izquierda / sombreado abajo-derecha, 2x2,
    apilado de frames, montaje), `gen_summons.ps1` (23 minions + el bolt), `gen_whips.ps1`
    (13 hojas + 3 iconos).
- Consecuencias:
  - Los iconos de BeastWhip/FusionWhip/TechWhip estan a 2x2 (40x40) mientras el resto de
    iconos de latigo siguen a 1x (48x48): es la regla de arte nuevo; el resto se re-renderiza
    cuando el dueno lo decida.
  - Hacer minions nuevos = una entrada en `$creatures` (canvas, paleta, scriptblock) y una
    clase que herede de su base; el test exige la hoja y que anime.
- Archivos relacionados:
  - `tools/sprite-kit.ps1`, `tools/gen_summons.ps1`, `tools/gen_whips.ps1`
  - `Content/Projectiles/Summoner/BeastMinion.cs`, `LegionMinion.cs`, `DroneMinion.cs`,
    `BaseEterniaWhipProjectile.cs`, `DroneLaser.cs`; `Content/Projectiles/Necromancer/BaseNecroMinion.cs`
  - `tests/SummonSpriteSourceSmokeTest.ps1`

## 2026-09-11 - La escala de pixel de Terraria es 2x2; el arte nuevo se dibuja asi

- Estado: Aceptada y COMPLETA (2026-09-12): todo el arte del mod esta a 2x2 -- armaduras,
  espadas, Eternal, invocaciones, latigos, bolts, buffs, tajos, jefes, minerales y los ~260
  iconos de item. tests/PixelScaleSourceSmokeTest.ps1 lo exige para todo PNG bajo Content.
- Contexto:
  - Sesiones anteriores concluyeron que la copia local de Calamity estaba "codificada a
    bloques 2x2" y dibujaron todo el arte del mod a 1x (un pixel de arte = un pixel de
    textura).
  - Decodificando los XNB del juego (tools/xnbdump, LZX de FNA): TODAS las texturas vanilla
    medidas son 100% bloques 2x2 uniformes -- cabeza/torso/brazos/piernas del jugador,
    Armor_Head_1, Armor_Legs_1, Armor/Armor_1, Item_4, Item_757, Projectile_132, NPC_22,
    Tiles_0. No era la copia: es el juego. Un pixel de arte son 2x2 de textura.
  - En el personaje se ve: un casco a 1x sobre un cuerpo a 2x lee como un sombrero en alta
    resolucion sobre un muneco de baja.
- Decision:
  - Todo sprite nuevo se autora a media resolucion y se escribe a 2x (bloques 2x2). Los
    tests de sprites nuevos exigen pureza 2x2 (DeveloperVanitySetSourceSmokeTest lo hace).
  - Los formatos de contenedor no cambian (40x1120, 360x224, 288x270...): lo que cambia es
    la densidad dentro.
  - Re-renderizar el arte anterior (armaduras, minerales, items, jefes, Eternal, tajos) es
    una decision del dueno, no automatica: es grande y sus generadores no estan en el repo.
- Consecuencias:
  - Los generadores nuevos entran en tools/ con lo que necesitan para reproducir el arte;
    los que lean assets del juego los decodifican a %TEMP% y nunca los copian al repo.
  - Las mascaras de pose del jugador (siluetas) son formato, no arte: se usan como cobertura.
- Archivos relacionados:
  - `tools/gen_devset.ps1`, `tools/xnbdump/Program.cs`
  - `tests/DeveloperVanitySetSourceSmokeTest.ps1`
  - `docs/armor-design.md`

## 2026-09-11 - Set de desarrollador: cae como los de vanilla, no se craftea

- Estado: Aceptada.
- Contexto: el dueno quiso un cosmetico unico suyo. Vanilla resuelve "unico de una persona"
  con los developer sets: cualquier bolsa de jefe en Expert, 1/20, el set entero, sin receta.
- Decision: DeveloperSetDropGlobalItem anade el set a toda Treasure Bag (ItemID.Sets.BossBag)
  a 1/20 con las tres piezas encadenadas por OnSuccess. Sin receta. Rareza Expert. Vanity:
  cero defensa, efectos solo visuales (estela, llama oscura, luz).
- Consecuencias: para probarlo sin farmear, el dueno lo saca con su herramienta de items;
  otros jugadores lo encuentran como cualquier set de dev.
- Archivos relacionados:
  - `Content/Items/Armor/Developer/DakesSovereignSet.cs`
  - `Content/Globals/DeveloperSetDropGlobalItem.cs`

## 2026-09-11 - El item en la mano se lleva en la espalda, de serie y sin interruptor

- Estado: Aceptada.
- Contexto: el dueno queria lo que hacen los mods de "arma en la espalda", pero dentro del
  mod y por defecto. El mod no tiene ModConfig (regla fija), asi que no hay interruptor.
- Decision: un PlayerDrawLayer (HeldItemOnBackLayer) tras los accesorios de espalda dibuja
  el item seleccionado envainado mientras no se usa. Solo armas y herramientas con animacion
  de uso; nada que se sostenga siempre, ni consumibles, ni bloques, ni yoyos.
- Consecuencias: cualquier arma nueva del mod aparece en la espalda sin hacer nada; un item
  que no deba verse ahi se excluye por sus propias propiedades (holdStyle, consumable,
  noUseGraphic), no por una lista.
- Archivos relacionados:
  - `Content/Players/HeldItemOnBackLayer.cs`
  - `tests/HeldItemOnBackSourceSmokeTest.ps1`
