# El Discord de Eternia, manejado desde el repo

Dueño, 2026-09-23: *"quiero que tú puedas manejarlo y me lo dejes más fácil a mí"*. No hay
conector de Discord para Claude, así que el servidor se maneja por la API de Discord con un
**bot** que el dueño crea una sola vez, y la herramienta `tools/discord.ps1`. Con eso Claude,
desde aquí:

- lee los reportes del foro `#bug-reports` (y marca cuáles son nuevos desde la última revisión);
- abre un reporte entero con sus respuestas;
- publica el anuncio de cada versión en `#announcements` (el texto de `changelog.txt`);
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
   - **#dev-log**: solo lectura; recibe cada `git push` del repo por un webhook de GitHub. Su URL
     queda en el portapapeles (nunca en pantalla); se pega en GitHub → el repo → Settings →
     Webhooks → Add webhook (Content type `application/json`, "Just the push event").

## El día a día

- "**Revisa el Discord**" → Claude corre `reports`, te resume lo nuevo y lo convierte en trabajo.
- "**Publiqué la 0.X**" → Claude verifica el `.tmod` subido y te enseña el anuncio en seco; con tu
  "sí" lo publica en `#announcements`.
- Al arreglar un reporte → Claude te enseña la respuesta ("Fixed in 0.X") y la etiqueta; con tu
  "sí" las pone.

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
```
