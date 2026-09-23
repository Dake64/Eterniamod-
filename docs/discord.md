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
   canales, hilos, mensajes, webhooks y roles; leer y escribir). **Nunca Administrador.**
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
     los enlaces a otras guías apuntan a GitHub. Una guía ya publicada se **edita en su sitio**
     (nunca se borra); si encoge, los mensajes sobrantes quedan como "(end of the guide)". El ensayo
     deja cada post en `%USERPROFILE%\.eternia\guides-preview\` para revisarlo.
   - **#dev-log**: solo lectura; recibe cada `git push` del repo por un webhook de GitHub. Su URL
     queda en el portapapeles (nunca en pantalla); se pega en GitHub → el repo → Settings →
     Webhooks → Add webhook (Content type `application/json`, "Just the push event").

## El día a día

- "**Revisa el Discord**" → Claude corre `reports`, te resume lo nuevo y lo convierte en trabajo.
- "**Publiqué la 0.X**" → Claude verifica el `.tmod` subido y te enseña el anuncio en seco; con tu
  "sí" lo publica en `#announcements`.
- Al arreglar un reporte → Claude te enseña la respuesta ("Fixed in 0.X") y la etiqueta; con tu
  "sí" las pone.
- "**Actualiza las guías del Discord**" (tras cambiar una guía) → `guides` en seco y luego `-Yes`:
  edita los posts, no crea duplicados. Una guía de subclase vive en dos idiomas: el original en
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
  pasa por el seco, la invitación nunca pide Administrador, y la URL del webhook solo va al
  portapapeles.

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
```

## Estado (23-09-2026)

Montado en **Eternia Mod Discord**: bot **Eternalbot**; categoría ETERNIA con `#bug-reports`
(foro, READ FIRST fijado), `#guides` (las cinco guías publicadas, en inglés desde el mismo 23-09:
10, 19, 20, 24 y 20 mensajes) y `#dev-log` (webhook de GitHub creado; su URL se pega en el repo →
Settings → Webhooks). El `#announcements` que ya existía se dejó donde estaba, con permiso para
que el bot publique. Los ids viven en `%USERPROFILE%\.eternia\discord.json`.

Desde este equipo, `tools/discord.ps1` necesita salir a la red: en la sesión de Claude Code se
corre fuera del sandbox (dentro, falla con "No es posible conectar con el servidor remoto").
