# El Discord de Eternia, manejado desde el repo

Dueño, 2026-09-23: *"quiero que tú puedas manejarlo y me lo dejes más fácil a mí"*. No hay
conector de Discord para Claude, así que el servidor se maneja por la API de Discord con un
**bot** que el dueño crea una sola vez, y la herramienta `tools/discord.ps1`. Con eso Claude,
desde aquí:

- lee los reportes del foro `#bug-reports` (y marca cuáles son nuevos desde la última revisión);
- abre un reporte entero con sus respuestas;
- publica el anuncio de cada versión en `#announcements` (el texto de `changelog.txt`);
- publica y mantiene al día **las guías** en el foro `#guides` (un post por guía);
- responde a un reporte y le pone la etiqueta **Fixed** cuando sale el arreglo.

El dueño solo lee: los reportes llegan ordenados por etiquetas y los anuncios salen solos.

## Lo que hace el dueño UNA vez

1. En https://discord.com/developers/applications → **New Application** ("Eternia") → **Bot** →
   **Reset Token** → copiar el token. En la misma página, activar **Message Content Intent**
   (sin eso el bot lee todos los reportes vacíos).
2. Guardar **solo el token** en `C:\Users\USUARIO\.eternia\discord-token.txt` (fuera del repo).
   **Nunca** pegarlo en un chat ni en el repo: quien lo tenga maneja el bot.
3. Decirle a Claude "ya está el token": Claude corre `tools\discord.ps1 invite` y te da un enlace;
   ábrelo, elige el servidor y pulsa **Authorize**. El bot pide solo lo que usa (gestionar
   canales, hilos, mensajes, webhooks y roles; leer y escribir; desde el 23-09 también los ajustes
   del servidor, mencionar el rol opcional de avisos, crear emojis y fijar mensajes -- ver
   `community`). **Nunca Administrador.** Abrir el enlace otra vez no duplica el bot: le da los
   permisos que pida la tabla en ese momento.
4. En el servidor: **Server Settings → Enable Community** (los foros y los canales de anuncios lo
   necesitan; es un asistente de un minuto).
5. Claude corre `setup` en seco, te enseña lo que va a crear, y con tu "sí" lo crea:
   - categoría **ETERNIA**;
   - **#announcements**: solo lectura para todos; ahí salen las versiones (se puede "seguir" desde
     otros servidores);
   - **#bug-reports**: un foro — cada reporte es un post; etiquetas Bug, Crash, Balance,
     Suggestion y **Fixed** (solo los moderadores ponen Fixed); una etiqueta obligatoria; las
     reglas de cómo reportar y un post fijado **READ FIRST**, todo en inglés;
   - **#guides**: un foro de solo lectura, un post por guía, **en inglés** (la de progresión,
     fijada, y las de Espadachín, Peleador, Guardián y Mago del Infinito, traducidas en
     `docs/en/`), con etiquetas Getting started, Warrior, Mage e In progress. `guides` convierte
     el markdown al formato de Discord: une los párrafos
     (las guías están cortadas a unas 100 columnas y Discord respeta cada salto), las tablas pasan a
     listas (Discord no dibuja tablas), cada sección `##` es un mensaje (máximo 1 900 caracteres) y
     los enlaces a otras guías van a su post en #guides (o quedan como texto si aún no lo tiene);
     cada guía se firma solo con la fecha: desde el 06-10-2026 nada manda a los jugadores a GitHub
     (el dueño: "que se metan mejor al discord"). Una guía ya publicada se **edita en su sitio**
     (nunca se borra); si encoge, los mensajes sobrantes quedan como "(end of the guide)". El ensayo
     deja cada post en `%USERPROFILE%\.eternia\guides-preview\` para revisarlo.
   - **#dev-log**: solo lectura; recibe cada `git push` del repo por un webhook de GitHub. Su URL
     queda en el portapapeles (nunca en pantalla); se pega en GitHub → el repo → Settings →
     Webhooks → Add webhook (Content type `application/json`, "Just the push event").

## La comunidad (`community`)

Dueño, 23-09-2026: *"en community agrégale cosas para que el server se sienta más vivo y también
agrega roles para luego en un futuro meter patreon"*. El servidor tenía la categoría
**💬 COMMUNITY** vacía, ningún canal para charlar y solo el rol Admin. `community` (en seco; con
`-Yes` lo hace) deja:

- **En 💬 COMMUNITY:** `#general` (el chat, con una bienvenida fijada que explica qué es Eternia y
  dónde está cada cosa; ahí caen los mensajes de "X se unió"), `#showcase` (capturas y clips),
  `#builds` (foro: una build por post, etiquetas por clase y etapa, una plantilla fijada),
  `#suggestions` (foro de ideas, votadas con 👍; solo los moderadores ponen **Planned** y
  **Added**), `#multiplayer` (buscar con quién jugar; de paso se prueba el multijugador) y
  `#patron-lounge`, **oculto**: solo lo ven el rol Patron y los admins. Pocos canales a propósito:
  en un servidor joven, una docena de salas vacías se lee como un servidor muerto.
- **Roles, ninguno con permisos** (los de @everyone bastan; un rol nunca es una puerta trasera):
  las cuatro clases con los colores del juego (`SoulUI.GetSoulColor`), dos avisos opcionales
  (**Release Pings**: `announce` los menciona al salir una versión, y a nadie más; **Playtester**:
  para avisar cuando haya algo que probar) y **Patreon**: `Awakened Soul` (bronce), `Ascended Soul`
  (plata), `Eternal Soul` (oro) y `Patron` (se lista aparte y ve `#patron-lounge`). Se renombran
  cuando haya niveles de verdad. Desde el 24-09 (*"los roles que tengo los puedes hacer q se
  dividan"*) las cuatro clases y los tres niveles también salen **por separado** en la lista de
  miembros, cada uno con su sección; quien tiene varios sale bajo el más alto (Patreon, luego
  Warrior, Mage, Ranger, Summoner). Los avisos no, que son solo notificaciones. Volver a correr
  `community` solo toca eso de un rol que ya existe: su nombre y su color son tuyos.
- **#rules** pasa a solo lectura (tus reglas no se tocan) y `#bug-reports` manda las ideas a
  `#suggestions` (su descripción y el READ FIRST, editado en su sitio).
- **Con "Manage Server"** (hay que reautorizar el bot: `invite`, abrir el enlace, Authorize):
  **Channels & Roles**, el selector de Discord que reparte los roles (dos preguntas opcionales:
  "Which class do you play?" y "What should we ping you about?"), la **pantalla de bienvenida**
  (`#rules`, `#general`, `#showcase`, `#multiplayer`, `#announcements`: Discord no admite foros
  ahí -- "Invalid channel for welcome channel" --, así que las guías, ideas y reportes los señala
  la bienvenida fijada), los mensajes de entrada en `#general`, la **descripción** del servidor y
  **AutoMod**: además del "Block Mention Spam" que trajo Community, "Block suspected spam" y
  "Block slurs and sexual content". Las reglas solo **bloquean el mensaje** y le dicen por qué a
  quien lo escribió; ninguna silencia ni expulsa a nadie.
- **Con "Create Expressions"** (el mismo enlace): los sprites del mod como **emojis**
  (`:warrior:` `:mage:` `:ranger:` `:summoner:` `:soul:` `:eternal:` `:prototype:`), ampliados
  sin suavizar a 128×128; las almas de clase marcan las respuestas del selector.
- **Las categorías**, en inglés y con emoji como las tuyas: "Canales de voz" → **🔊 VOICE** (al
  final) y ETERNIA → **⚔️ ETERNIA**; los canales de COMMUNITY en el orden de la lista, `#general`
  arriba.

Todo se puede volver a correr: lo que existe se deja, la bienvenida se edita en su sitio si cambió
el texto. Para **Patreon**, cuando exista: en Patreon → Discord, conectar el servidor y dar a cada
nivel su rol (`Awakened/Ascended/Eternal Soul`) **más** `Patron`; el rol del bot de Patreon tiene
que quedar por encima de esos roles (arrastrarlo en Ajustes del servidor → Roles).

## El día a día

- "**Revisa el Discord**" → Claude corre `reports` (los reportes y, desde que existe, las ideas de
  `#suggestions`), te resume lo nuevo y lo convierte en trabajo.
- "**Publiqué la 0.X**" → Claude verifica el `.tmod` subido (que sea esa versión y ese código) y te
  enseña el anuncio en seco; con tu "sí" lo publica en `#announcements`: las notas de
  `changelog.txt`, el enlace al Workshop, un aviso solo para quien eligió **Release Pings**, y de
  paso sale a los servidores que siguen el canal.
- **Noticias y adelantos** (`#mod-news`) → `post -To mod-news -File <texto> -Attach <imágenes>`:
  un mensaje con imágenes, en seco primero. Los textos publicados se guardan en
  `docs/discord-posts/` (con su imagen).
- Al arreglar un reporte → Claude te enseña la respuesta ("Fixed in 0.X") y la etiqueta; con tu
  "sí" las pone.
- "**Actualiza las guías del Discord**" (tras cambiar una guía) → `guides` en seco y luego `-Yes`:
  edita los posts, no crea duplicados. Lee cada post de una vez y solo edita los mensajes cuyo texto cambió
  (Discord limita las ediciones: reeditar noventa mensajes para cambiar unos números lo frenaba). Una guía de subclase vive en dos idiomas: el original en
  español en `docs/` y la traducción que publica el Discord en `docs/en/`; se cambian las dos
  (`ModMetadataSourceSmokeTest` compara sus secciones y sus filas de tabla).

## Reglas

- Todo lo que **cambia** el servidor (crear, publicar, responder, etiquetar) es **en seco** si no
  lleva `-Yes`: imprime exactamente lo que haría. Claude lo enseña y solo pasa `-Yes` cuando el
  dueño dice que sí. Leer (`status`, `reports`, `read`) no cambia nada.
- El token no se imprime nunca; vive en `%USERPROFILE%\.eternia\`, fuera del repo. Si se filtra:
  Developer Portal → Bot → **Reset Token**, y guardar el nuevo en el mismo archivo.
- El estado (ids del servidor y los canales, la última revisión) vive en
  `%USERPROFILE%\.eternia\discord.json`.
- `tests/DiscordToolSourceSmokeTest.ps1` fija las reglas: el script parsea, el token solo se lee
  (del archivo o de `ETERNIA_DISCORD_TOKEN`) y solo va a la cabecera de autorización, todo cambio
  pasa por el seco, la invitación nunca pide Administrador, la URL del webhook solo va al
  portapapeles, la herramienta nunca borra nada, ningún rol que crea da permisos, `#patron-lounge`
  está oculto, un anuncio solo menciona @Release Pings y AutoMod solo bloquea el mensaje.

## Comandos

```powershell
.\tools\discord.ps1 status
.\tools\discord.ps1 invite
.\tools\discord.ps1 setup            # en seco;  setup -Yes lo crea
.\tools\discord.ps1 reports          # -All incluye los archivados; -Limit n
.\tools\discord.ps1 read -Thread <id>
.\tools\discord.ps1 announce         # en seco; announce -Yes publica changelog.txt
.\tools\discord.ps1 reply -Thread <id> -Text "Fixed in 0.6, thanks!"   # -Yes para enviar
.\tools\discord.ps1 tag -Thread <id> -Tag Fixed                        # -Yes para poner
.\tools\discord.ps1 guides           # en seco (deja las vistas previas); guides -Yes publica o edita
.\tools\discord.ps1 community        # en seco; community -Yes crea la comunidad, los roles, la bienvenida
.\tools\discord.ps1 post -To mod-news -File .\docs\discord-posts\<post>.md -Attach .\docs\discord-posts\<post>.png   # -Yes para publicar
.\tools\discord.ps1 status -All      # el servidor entero: canales, roles, miembros, la bienvenida
```

## Estado (23-09-2026)

Montado en **Eternia Mod Discord**: bot **Eternalbot**; categoría ⚔️ ETERNIA con `#bug-reports`
(foro, READ FIRST fijado), `#guides` (las cinco guías publicadas, en inglés desde el mismo 23-09:
10, 19, 20, 24 y 20 mensajes) y `#dev-log` (webhook de GitHub creado; su URL se pega en el repo →
Settings → Webhooks). El `#announcements` que ya existía se dejó donde estaba, con permiso para
que el bot publique. Los ids viven en `%USERPROFILE%\.eternia\discord.json`.

**Comunidad completa (23-09, `community -Yes`, con el bot ya reautorizado):** 💬 COMMUNITY con
`#general` (bienvenida fijada), `#showcase`, `#builds` (plantilla fijada), `#suggestions`,
`#multiplayer` y `#patron-lounge` oculto; los diez roles; `#rules` de solo lectura; Channels &
Roles encendido (2 preguntas, 11 canales por defecto); pantalla de bienvenida; mensajes de entrada
en `#general`; 7 emojis; AutoMod con 3 reglas; descripción; 🔊 VOICE al final. La invitación
pública (discord.gg/FSdekkxq6Y) **no caduca** y cae en `#mod-news`, que ya tiene su primer post (el
adelanto del Mago del Infinito, con su imagen; 23-09). `#mod-news` es de solo lectura: `post` le
dio al bot permiso para escribir ahí (como `setup` en `#announcements`) y nada más.

Desde este equipo, `tools/discord.ps1` necesita salir a la red: en la sesión de Claude Code se
corre fuera del sandbox (dentro, falla con "No es posible conectar con el servidor remoto").
