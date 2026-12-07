using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Eternia.Content.UI
{
    public static class EterniaUI
    {
        public enum MajorPanel
        {
            Soul,
            Stats,
            Passive,
            Bosses,
            Stable
        }

        // ETERNIA'S IDENTITY LIVES HERE.
        //
        // Every panel, border and label in the mod resolves to these five, so the whole UI
        // shares one violet chrome instead of the neutral blue-grey it grew into by accident.
        //
        // What is deliberately NOT unified: colours that carry MEANING. Enemy rarity, each
        // Soul's colour and the affinity branches stay as they are, because gold reads as
        // Legendary and red reads as Bleed. Tinting those violet would trade information the
        // player reads at a glance for decoration -- the same mistake as a passive node whose
        // colour said nothing. Identity belongs to the chrome; the content keeps its meaning.
        //
        // The luminance ladder matches the old palette step for step, so contrast is preserved
        // and nothing that was readable before becomes unreadable now.
        public static readonly Color PanelBackground =
            new Color(12, 8, 20);

        public static readonly Color PanelSurface =
            new Color(24, 18, 38);

        public static readonly Color PanelSurfaceAlt =
            new Color(36, 28, 54);

        public static readonly Color Border =
            new Color(104, 84, 148);

        public static readonly Color MutedText =
            new Color(186, 176, 208);

        // The mod's signature violet, for chrome that needs an accent of its own rather than
        // borrowing one from whatever content it happens to be framing.
        public static readonly Color Brand =
            new Color(150, 110, 230);

        // The height every hub page shares (Passives, Codex, and since 2026-09-17 Stats). The
        // hub anchors its tab strip just above a page this tall, so a page taller than this
        // slides up under the tabs (the Stats page did, at 660: "ahora tapa con lo de arriba").
        // It lives here, not in the hub: the pages must not know the hub exists.
        public const int HubPageHeight = 628;

        public static Rectangle GetCenteredPanel(
            int preferredWidth,
            int preferredHeight,
            int margin = 28)
        {
            int availableWidth =
                Math.Max(1, Main.screenWidth - margin * 2);

            int availableHeight =
                Math.Max(1, Main.screenHeight - margin * 2);

            int minWidth =
                Math.Min(320, availableWidth);

            int minHeight =
                Math.Min(220, availableHeight);

            int width =
                Math.Clamp(preferredWidth, minWidth, availableWidth);

            int height =
                Math.Clamp(preferredHeight, minHeight, availableHeight);

            return new Rectangle(
                (Main.screenWidth - width) / 2,
                (Main.screenHeight - height) / 2,
                width,
                height);
        }

        public static Rectangle GetBottomLeftPanel(
            int width,
            int height,
            int marginX,
            int marginBottom)
        {
            int availableWidth =
                Math.Max(1, Main.screenWidth - marginX * 2);

            int minWidth =
                Math.Min(260, availableWidth);

            int panelWidth =
                Math.Clamp(width, minWidth, availableWidth);

            int maxHeight =
                Math.Max(1, Main.screenHeight - 24);

            int panelHeight =
                Math.Min(height, maxHeight);

            int x =
                Math.Clamp(
                    marginX,
                    0,
                    Math.Max(0, Main.screenWidth - panelWidth));

            int preferredY =
                Main.screenHeight - marginBottom - panelHeight;

            int screenMaxY =
                Math.Max(12, Main.screenHeight - panelHeight - 12);

            int y =
                Math.Clamp(preferredY, 12, screenMaxY);

            return new Rectangle(
                x,
                y,
                panelWidth,
                panelHeight);
        }

        public static Rectangle GetTopCenterPanel(
            int width,
            int height,
            int marginTop)
        {
            int availableWidth =
                Math.Max(1, Main.screenWidth - 24);

            int minWidth =
                Math.Min(200, availableWidth);

            int panelWidth =
                Math.Clamp(width, minWidth, availableWidth);

            int panelHeight =
                Math.Min(height, Math.Max(1, Main.screenHeight - 24));

            int x =
                (Main.screenWidth - panelWidth) / 2;

            int y =
                Math.Clamp(
                    marginTop,
                    8,
                    Math.Max(8, Main.screenHeight - panelHeight - 8));

            return new Rectangle(x, y, panelWidth, panelHeight);
        }

        // Places a panel inside a horizontally-centered row of total width rowWidth,
        // at offsetInRow from the row's left edge. Used to sit panels side by side.
        public static Rectangle GetTopRowPanel(
            int panelWidth,
            int height,
            int marginTop,
            int rowWidth,
            int offsetInRow)
        {
            int rowX =
                (Main.screenWidth - rowWidth) / 2;

            int panelHeight =
                Math.Min(height, Math.Max(1, Main.screenHeight - 24));

            int x =
                Math.Clamp(
                    rowX + offsetInRow,
                    6,
                    Math.Max(6, Main.screenWidth - panelWidth - 6));

            int y =
                Math.Clamp(
                    marginTop,
                    8,
                    Math.Max(8, Main.screenHeight - panelHeight - 8));

            return new Rectangle(x, y, panelWidth, panelHeight);
        }

        public static Rectangle ClampToScreen(
            Rectangle rect,
            int margin = 12)
        {
            int maxWidth =
                Math.Max(1, Main.screenWidth - margin * 2);

            int maxHeight =
                Math.Max(1, Main.screenHeight - margin * 2);

            int width =
                Math.Min(
                    rect.Width,
                    maxWidth);

            int height =
                Math.Min(
                    rect.Height,
                    maxHeight);

            int screenMarginX =
                Math.Min(
                    margin,
                    Math.Max(0, (Main.screenWidth - width) / 2));

            int screenMarginY =
                Math.Min(
                    margin,
                    Math.Max(0, (Main.screenHeight - height) / 2));

            int x =
                Math.Clamp(
                    rect.X,
                    screenMarginX,
                    Math.Max(screenMarginX, Main.screenWidth - width - screenMarginX));

            int y =
                Math.Clamp(
                    rect.Y,
                    screenMarginY,
                    Math.Max(screenMarginY, Main.screenHeight - height - screenMarginY));

            return new Rectangle(x, y, width, height);
        }

        // Shifts a player-anchored overlay so its full bounding box stays on
        // screen. `anchor` is the overlay draw position (player.Top - screen +
        // offset); offsetLeft/offsetTop/width/height describe the overlay content
        // bounds relative to that anchor (pills above the bar use a negative top).
        public static Vector2 ClampWorldAnchored(
            Vector2 anchor,
            int offsetLeft,
            int offsetTop,
            int width,
            int height,
            int margin = 6)
        {
            Rectangle bounds =
                new Rectangle(
                    (int)anchor.X + offsetLeft,
                    (int)anchor.Y + offsetTop,
                    Math.Max(1, width),
                    Math.Max(1, height));

            Rectangle clamped =
                ClampToScreen(bounds, margin);

            return new Vector2(
                anchor.X + (clamped.X - bounds.X),
                anchor.Y + (clamped.Y - bounds.Y));
        }

        // Any of the mod's full-size panels being open. They cover the middle of the screen,
        // which is exactly where the floating over-the-player readouts live.
        public static bool AnyMajorPanelOpen()
        {
            return SoulUISystem.Visible ||
                StatsUI.Visible ||
                PassiveUI.Visible ||
                BossLogUI.Visible ||
                StableUI.Visible;
        }

        // "The player exists and is in the world." The major panels gate themselves on this,
        // so it must NOT consider whether a panel is open -- doing that made every panel hide
        // itself the instant it was opened.
        // AN EXCEPTION IN A LAYER ABORTS THE REST OF THE INTERFACE -- the cursor included, which
        // is drawn after every layer of ours. tML logs it as a "silent exception" and the player
        // sees an empty panel and no mouse (the Mage's passive tree, 2026-09-19). So the hub's
        // pages draw through this: a fault is logged ONCE with its stack, said once in chat, and
        // the panel keeps its frame with a line of red instead of taking the screen down.
        private static readonly HashSet<string> reportedDrawFaults = new HashSet<string>();

        public static bool GuardedDraw(string layer, Func<bool> draw)
        {
            try
            {
                return draw();
            }
            catch (Exception e)
            {
                if (reportedDrawFaults.Add(layer))
                {
                    ModContent.GetInstance<ETERNIA.ETERNIA>().Logger.Error($"Eternia: the {layer} failed to draw: {e}");
                    Main.NewText($"Eternia: the {layer} could not be drawn (details in client.log).", 255, 80, 80);
                }

                return true;
            }
        }

        // The full-screen map is the whole screen: none of the mod's UI belongs on top of it
        // (the map draws its own cursor, and a panel of ours over it hid that cursor).
        public static bool ShouldDrawPlayerUI(Player player)
        {
            return !Main.gameMenu &&
                !Main.mapFullscreen &&
                player != null &&
                player.active &&
                !player.dead;
        }

        // Gate for readouts drawn over the player IN THE WORLD (resource bars and the like).
        // Those sit in the middle of the screen, so an open panel has to hide them: they were
        // being drawn on top of the Boss Codex, which drawing order alone never prevented.
        public static bool ShouldDrawWorldOverlay(Player player)
        {
            return ShouldDrawPlayerUI(player) && !AnyMajorPanelOpen();
        }

        // Gate for the HUD strips along the TOP of the screen (the EXP bar, the class panel, the
        // first-steps checklist): they step aside while the settings, the keybindings or the
        // full-screen map are up. Not a world overlay: an open Eternia panel does not hide them.
        // The open INVENTORY is not a reason to hide -- see TryPlaceClearOfInventory: the strips
        // get smaller and move out of its way, and only vanish when there is no room at all.
        public static bool ShouldDrawHudStrip(Player player)
        {
            return ShouldDrawPlayerUI(player) &&
                !Main.ingameOptionsWindow &&
                !Main.InGameUI.IsVisible &&
                !Main.mapFullscreen;
        }

        // THE TOP OF THE SCREEN WHILE THE VANILLA INVENTORY IS OPEN.
        //
        // The EXP bar and the class panel sit centred along the top, which is exactly where the
        // inventory opens its coin and ammo columns (owner screenshot, 2026-09-16). Hiding them
        // was the first answer; the owner preferred them SMALLER ("en vez de quitarlo solo lo
        // reduces del tamano"). So while the inventory is open the strips draw COMPACT, and a
        // strip that would still touch the inventory slides right, into the gap between the
        // coin columns and whatever vanilla keeps at the top right (the hearts and loadout
        // buttons on the first row; the minimap lower down). Only when even the compact strip
        // has no room there -- a small screen, a big UI scale -- does it step aside after all.
        //
        // In UI-space pixels (InterfaceScaleType.UI), where the inventory's geometry is fixed
        // whatever the UI scale.
        public const int InventoryRightEdge = 660;

        // What the top-right keeps busy, by row: hearts and loadout buttons up top, the minimap
        // from about 95 px down.
        public const int TopRightReserveHudRow = 500;
        public const int TopRightReserveBelowHud = 340;

        public static bool TopStripsCompact => Main.playerInventory;

        // Slides rect right of the inventory when the inventory is open. False when the strip
        // cannot fit between the inventory and the reserved top-right band: do not draw it.
        public static bool TryPlaceClearOfInventory(ref Rectangle rect, int topRightReserve)
        {
            if (!Main.playerInventory)
            {
                return true;
            }

            if (rect.X < InventoryRightEdge)
            {
                rect.X = InventoryRightEdge;
            }

            return rect.Right <= Main.screenWidth - topRightReserve;
        }

        // The top row (EXP bar + class panel) placed clear of the open inventory as one piece,
        // so the two panels never slide apart. False when the panel has no room.
        //
        // AND CLEAR OF THE HOTBAR (player report on the Workshop page, 2026-09-18: "the xp bar
        // is covering some of the items on the hotbar"). The row is centred, and on a narrow
        // screen or a big UI scale the centre of the screen IS the hotbar: at 1366 px wide the
        // row began at x=308, over slots 6-10. The row never starts left of the hotbar's right
        // edge now, and each panel of the row asks for its own room before the top-right HUD
        // (the hearts and mana): the EXP bar, first in the row, stays as long as it fits, and
        // the class panel is the one to step aside when the screen is tight.
        public const int HotbarRightEdge = 560;         // 20 + 10 slots x 52, and a gap (UI space)
        public const int TopRightReserveHearts = 380;   // the hearts, the mana and their margin

        public static bool TryGetTopRowPanel(
            int panelWidth,
            int height,
            int marginTop,
            int rowWidth,
            int offsetInRow,
            out Rectangle panel)
        {
            Rectangle row =
                new Rectangle((Main.screenWidth - rowWidth) / 2, marginTop, rowWidth, height);

            int reserve = TopRightReserveHearts;

            if (Main.playerInventory)
            {
                // The open inventory's coin and ammo columns: slide right of them, and the
                // top-right keeps its loadout buttons too.
                TryPlaceClearOfInventory(ref row, TopRightReserveHudRow);
                reserve = TopRightReserveHudRow;
            }
            else if (row.X < HotbarRightEdge)
            {
                row.X = HotbarRightEdge;
            }

            panel =
                new Rectangle(
                    row.X + offsetInRow,
                    Math.Clamp(marginTop, 8, Math.Max(8, Main.screenHeight - height - 8)),
                    panelWidth,
                    Math.Min(height, Math.Max(1, Main.screenHeight - 24)));

            // This panel's own room, before the top-right HUD.
            if (panel.Right > Main.screenWidth - reserve)
            {
                panel = Rectangle.Empty;
                return false;
            }

            return true;
        }
        public static void CloseAllMajorPanels()
        {
            SoulUISystem.Visible = false;
            StatsUI.Visible = false;
            PassiveUI.Visible = false;
            BossLogUI.Visible = false;
            StableUI.Visible = false;
        }

        public static void CloseMajorPanelsExcept(
            MajorPanel panel)
        {
            if (panel != MajorPanel.Soul)
            {
                SoulUISystem.CloseSoulPanel();
            }

            if (panel != MajorPanel.Stats)
            {
                StatsUI.Visible = false;
            }

            if (panel != MajorPanel.Passive)
            {
                PassiveUI.Visible = false;
            }

            if (panel != MajorPanel.Bosses)
            {
                BossLogUI.Visible = false;
            }

            if (panel != MajorPanel.Stable)
            {
                StableUI.Visible = false;
            }
        }

        // ---- pixel-art chrome ------------------------------------------------------
        //
        // Every panel in the mod used to be flat rectangles with hairline borders, which is
        // what made the UI read as a web page dropped into Terraria rather than as part of
        // it. Terraria's own chrome has four tells, and all of them are cheap:
        //
        //   1. THICKNESS. Its borders are 2px, not 1. A hairline reads as vector art.
        //   2. CUT CORNERS. Chamfered corners are the single clearest pixel-art signal.
        //   3. A BEVEL. Light along the top and left, dark along the bottom and right, so
        //      the panel sits above the page instead of being painted on it.
        //   4. STUDS. A rivet in each corner, which says the thing was built rather than
        //      drawn.
        //
        // These are shared helpers used from ~70 call sites, so upgrading them here changes
        // every panel, tab, chip and bar in the mod without touching a single caller.

        private const int Px = 2;

        public static readonly Color PanelHighlight =
            new Color(70, 56, 104);

        public static readonly Color PanelShadow =
            new Color(6, 4, 12);

        public static readonly Color PanelOutline =
            new Color(3, 2, 7);

        private static void Fill(
            SpriteBatch spriteBatch,
            int x,
            int y,
            int w,
            int h,
            Color color)
        {
            if (w <= 0 || h <= 0)
            {
                return;
            }

            spriteBatch.Draw(
                TextureAssets.MagicPixel.Value,
                new Rectangle(x, y, w, h),
                color);
        }

        // A filled rectangle with its corners cut away on the diagonal.
        public static void FillChamfered(
            SpriteBatch spriteBatch,
            Rectangle rect,
            Color color,
            int chamfer = 3)
        {
            if (rect.Width <= chamfer * 2 || rect.Height <= chamfer * 2)
            {
                Fill(spriteBatch, rect.X, rect.Y, rect.Width, rect.Height, color);
                return;
            }

            Fill(
                spriteBatch,
                rect.X,
                rect.Y + chamfer,
                rect.Width,
                rect.Height - chamfer * 2,
                color);

            for (int i = 0; i < chamfer; i++)
            {
                int inset = chamfer - i;

                Fill(spriteBatch, rect.X + inset, rect.Y + i, rect.Width - inset * 2, 1, color);
                Fill(spriteBatch, rect.X + inset, rect.Bottom - 1 - i, rect.Width - inset * 2, 1, color);
            }
        }

        // The outline that follows that same cut-corner shape.
        public static void DrawChamferedBorder(
            SpriteBatch spriteBatch,
            Rectangle rect,
            Color color,
            int chamfer = 3,
            int thickness = Px)
        {
            Fill(spriteBatch, rect.X + chamfer, rect.Y, rect.Width - chamfer * 2, thickness, color);
            Fill(spriteBatch, rect.X + chamfer, rect.Bottom - thickness, rect.Width - chamfer * 2, thickness, color);
            Fill(spriteBatch, rect.X, rect.Y + chamfer, thickness, rect.Height - chamfer * 2, color);
            Fill(spriteBatch, rect.Right - thickness, rect.Y + chamfer, thickness, rect.Height - chamfer * 2, color);

            for (int i = 0; i < chamfer; i++)
            {
                int inset = chamfer - i;

                Fill(spriteBatch, rect.X + inset, rect.Y + i, thickness, 1, color);
                Fill(spriteBatch, rect.Right - inset - thickness, rect.Y + i, thickness, 1, color);
                Fill(spriteBatch, rect.X + inset, rect.Bottom - 1 - i, thickness, 1, color);
                Fill(spriteBatch, rect.Right - inset - thickness, rect.Bottom - 1 - i, thickness, 1, color);
            }
        }

        // Light along the top and left, dark along the bottom and right. Inverted for a
        // sunken well -- an inset field has to look like a hole, not like a raised plate.
        private static void Bevel(
            SpriteBatch spriteBatch,
            Rectangle rect,
            Color light,
            Color dark,
            int thickness = Px,
            bool raised = true)
        {
            Color top = raised ? light : dark;
            Color bottom = raised ? dark : light;

            Fill(spriteBatch, rect.X, rect.Y, rect.Width - thickness, thickness, top);
            Fill(spriteBatch, rect.X, rect.Y, thickness, rect.Height - thickness, top);
            Fill(spriteBatch, rect.X + thickness, rect.Bottom - thickness, rect.Width - thickness, thickness, bottom);
            Fill(spriteBatch, rect.Right - thickness, rect.Y + thickness, thickness, rect.Height - thickness, bottom);
        }

        // A rivet: a lit face with a shaded underside.
        //
        // It has to sit ON the frame. Set further in it stops reading as a fixing and
        // becomes a stray dot floating in the panel's content.
        private static void Stud(
            SpriteBatch spriteBatch,
            int x,
            int y,
            Color face,
            Color shade)
        {
            Fill(spriteBatch, x, y, 4, 4, shade);
            Fill(spriteBatch, x, y, 3, 3, face);
            Fill(spriteBatch, x + 1, y + 1, 1, 1, Color.Lerp(face, Color.White, 0.6f));
        }

        // A set stone. This is the difference between a HUD and an RPG window: a rivet says
        // a machine was bolted together, a diamond says someone set a stone into the frame.
        private static void Diamond(
            SpriteBatch spriteBatch,
            int cx,
            int cy,
            int radius,
            Color face,
            Color shade)
        {
            for (int dy = -radius; dy <= radius; dy++)
            {
                int half = radius - Math.Abs(dy);
                Fill(spriteBatch, cx - half, cy + dy, half * 2 + 1, 1, shade);
            }

            // Lit on the upper-left, the same light the rest of the chrome uses.
            for (int dy = -radius; dy <= 0; dy++)
            {
                int half = radius - Math.Abs(dy);
                Fill(spriteBatch, cx - half, cy + dy, half + 1, 1, face);
            }

            if (radius >= 2)
            {
                Fill(spriteBatch, cx - 1, cy - 1, 1, 1, Color.Lerp(face, Color.White, 0.7f));
            }
        }

        private static void CornerStuds(
            SpriteBatch spriteBatch,
            Rectangle rect,
            Color face,
            Color shade,
            int inset = 3)
        {
            int r = 3;
            int c = inset + r;

            Diamond(spriteBatch, rect.X + c, rect.Y + c, r, face, shade);
            Diamond(spriteBatch, rect.Right - c - 1, rect.Y + c, r, face, shade);
            Diamond(spriteBatch, rect.X + c, rect.Bottom - c - 1, r, face, shade);
            Diamond(spriteBatch, rect.Right - c - 1, rect.Bottom - c - 1, r, face, shade);
        }

        // A rule that tapers at both ends and carries a stone in the middle. A plain 2px bar
        // under a title is chrome; this is a piece of furniture, which is what the difference
        // between "a game UI" and "an RPG UI" mostly comes down to.
        private static void Filigree(
            SpriteBatch spriteBatch,
            int x,
            int y,
            int width,
            Color accent,
            Color shade)
        {
            if (width < 48)
            {
                Fill(spriteBatch, x, y, width, Px, accent * 0.85f);
                return;
            }

            Fill(spriteBatch, x + 10, y, width - 20, 1, accent * 0.85f);
            Fill(spriteBatch, x + 22, y + 1, width - 44, 1, accent * 0.40f);

            Diamond(spriteBatch, x + width / 2, y, 3, accent, shade);
            Diamond(spriteBatch, x + 14, y, 2, accent * 0.75f, shade);
            Diamond(spriteBatch, x + width - 15, y, 2, accent * 0.75f, shade);
        }

        // Two-pixel banding. Not decoration: it gives a large flat fill a visible pixel
        // grid, which is what stops it reading as a smooth gradient.
        private static void Scanlines(
            SpriteBatch spriteBatch,
            Rectangle rect,
            Color color,
            int step = 4)
        {
            for (int y = rect.Y; y < rect.Bottom; y += step)
            {
                Fill(spriteBatch, rect.X, y, rect.Width, 1, color);
            }
        }

        // headerHeight: -1 decides by size (a window gets a 56px title band, a HUD strip gets
        // none); 0 forces no band; anything else is the band's height in pixels. A caller that
        // lays out its own text knows where its content starts and must say so -- the size
        // guess put the tooltip's underline straight through its first line.
        public static void DrawPanel(
            SpriteBatch spriteBatch,
            Rectangle rect,
            Color accent,
            float opacity = 0.92f,
            int headerHeight = -1)
        {
            // A 6px cut, not a 2px one. At panel scale a small chamfer is invisible and the
            // corner just reads as square.
            const int Chamfer = 6;

            FillChamfered(
                spriteBatch,
                new Rectangle(rect.X + 6, rect.Y + 7, rect.Width, rect.Height),
                Color.Black * 0.42f,
                Chamfer);

            FillChamfered(spriteBatch, rect, PanelOutline * opacity, Chamfer);

            Rectangle inner =
                new Rectangle(rect.X + Px, rect.Y + Px, rect.Width - Px * 2, rect.Height - Px * 2);

            FillChamfered(spriteBatch, inner, PanelBackground * opacity, Chamfer - 1);

            // A TITLE BAND ONLY BELONGS ON A PANEL BIG ENOUGH TO HAVE A TITLE.
            //
            // This same helper draws the mod's HUD strips, which are 56 to 82 pixels tall and
            // put their content exactly where a header underline lands: the EXP panel writes
            // its text at y+48 and the class panel puts its chips at y+38. A fixed underline
            // at y+54 drew straight through both -- it struck the text out and ruled a line
            // across the chips. Anything shorter than a window gets frame and fill only.
            bool hasHeader = headerHeight > 0 || (headerHeight < 0 && rect.Height >= 140);

            // 56, not 52. DrawHeader puts its subtitle at panel.Y+36 and small text runs to
            // about +52, so a rule at +54 sat right on the descenders. Four more pixels is
            // the whole fix and it costs nothing.
            int bandHeight =
                hasHeader
                    ? (headerHeight > 0 ? headerHeight : 56)
                    : Math.Max(0, rect.Height / 3);

            if (bandHeight > Chamfer)
            {
                Fill(
                    spriteBatch,
                    inner.X,
                    inner.Y + Chamfer - 1,
                    inner.Width,
                    bandHeight - (Chamfer - 1),
                    PanelSurface * opacity);
            }

            // A large flat dark rectangle is the single most "not a game" thing a panel can
            // do. Banding every third row gives the fill a visible pixel grid.
            Scanlines(
                spriteBatch,
                new Rectangle(
                    inner.X + 2,
                    inner.Y + bandHeight + 4,
                    inner.Width - 4,
                    inner.Height - bandHeight - 6),
                PanelSurface * (opacity * 0.55f),
                3);

            if (hasHeader)
            {
                Filigree(
                    spriteBatch,
                    inner.X,
                    inner.Y + bandHeight,
                    inner.Width,
                    accent * opacity,
                    PanelShadow * opacity);

                Fill(spriteBatch, inner.X, inner.Y + bandHeight + Px, inner.Width, 1, PanelShadow * opacity);
            }

            Bevel(spriteBatch, inner, PanelHighlight * (opacity * 0.85f), PanelShadow * opacity, Px);

            // The second frame. One line is a border; two lines with a gap between them is a
            // window someone built -- it is the cheapest RPG tell there is, and it reads at
            // any panel size, so the HUD strips get it too.
            Rectangle keyline =
                new Rectangle(rect.X + 5, rect.Y + 5, rect.Width - 10, rect.Height - 10);

            if (keyline.Width > 24 && keyline.Height > 20)
            {
                DrawChamferedBorder(spriteBatch, keyline, accent * (opacity * 0.32f), Chamfer - 2, 1);
            }

            // A keyline around the content well, so the body is a recessed area inside the
            // frame rather than the frame's own surface. Only where there is a header to
            // separate it from -- on a HUD strip it would just box in the strip's own text.
            if (hasHeader)
            {
                Rectangle well =
                    new Rectangle(
                        inner.X + 4,
                        inner.Y + bandHeight + 4,
                        inner.Width - 8,
                        inner.Height - bandHeight - 8);

                if (well.Width > 16 && well.Height > 16)
                {
                    DrawChamferedBorder(spriteBatch, well, PanelShadow * opacity, 3, 1);
                    Fill(spriteBatch, well.X + 3, well.Y + 1, well.Width - 6, 1, PanelHighlight * (opacity * 0.35f));
                }
            }

            // The identity stripe down the left edge, kept from the old chrome.
            Fill(spriteBatch, rect.X + Px, rect.Y + Chamfer, 3, rect.Height - Chamfer * 2, accent * 0.92f);

            DrawChamferedBorder(spriteBatch, rect, PanelOutline * opacity, Chamfer, Px);

            CornerStuds(spriteBatch, rect, accent * 0.9f, PanelShadow * opacity, 3);
        }

        // A row in a list, drawn as a plate set INTO the panel rather than painted on it:
        // cut corners, an inverted bevel so it reads as a recess, the accent along its left
        // edge and a set stone as the bullet.
        //
        // This is a new helper rather than a change to DrawBorder. DrawBorder has 31 callers
        // and most of them outline a square fill that something else drew -- giving it cut
        // corners would leave those fills poking out past their own outline.
        public static void DrawInsetPlate(
            SpriteBatch spriteBatch,
            Rectangle rect,
            Color accent,
            Color fill,
            bool bullet = true)
        {
            const int Chamfer = 3;

            FillChamfered(spriteBatch, rect, PanelOutline, Chamfer);

            Rectangle face =
                new Rectangle(rect.X + 1, rect.Y + 1, rect.Width - 2, rect.Height - 2);

            FillChamfered(spriteBatch, face, fill, Chamfer - 1);
            Bevel(spriteBatch, face, PanelHighlight * 0.55f, PanelShadow, Px, false);

            Fill(spriteBatch, face.X, face.Y + Chamfer, 3, face.Height - Chamfer * 2, accent);

            DrawChamferedBorder(spriteBatch, rect, accent * 0.42f, Chamfer, 1);

            if (bullet && rect.Height >= 20)
            {
                Diamond(spriteBatch, rect.X + 11, rect.Y + rect.Height / 2, 3, accent, PanelShadow);
            }
        }

        public static void DrawBorder(
            SpriteBatch spriteBatch,
            Rectangle rect,
            Color color,
            int thickness = 1)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;

            spriteBatch.Draw(
                pixel,
                new Rectangle(rect.X, rect.Y, rect.Width, thickness),
                color);

            spriteBatch.Draw(
                pixel,
                new Rectangle(rect.X, rect.Bottom - thickness, rect.Width, thickness),
                color);

            spriteBatch.Draw(
                pixel,
                new Rectangle(rect.X, rect.Y, thickness, rect.Height),
                color);

            spriteBatch.Draw(
                pixel,
                new Rectangle(rect.Right - thickness, rect.Y, thickness, rect.Height),
                color);
        }

        public static void DrawHeader(
            SpriteBatch spriteBatch,
            Rectangle panel,
            string title,
            string subtitle,
            Color accent)
        {
            bool showBrandPill =
                panel.Width >= 208;

            int brandWidth =
                showBrandPill
                    ? Math.Clamp(panel.Width / 4, 58, 92)
                    : 0;

            int brandReservedWidth =
                showBrandPill
                    ? brandWidth + 52
                    : 0;

            int textMaxWidth =
                Math.Max(1, panel.Width - 44 - brandReservedWidth);

            DrawTrimmedText(
                spriteBatch,
                title,
                new Vector2(panel.X + 22, panel.Y + 14),
                textMaxWidth,
                Color.White,
                0.92f);

            if (!string.IsNullOrEmpty(subtitle))
            {
                DrawTrimmedText(
                    spriteBatch,
                    subtitle,
                    new Vector2(panel.X + 24, panel.Y + 36),
                    textMaxWidth - 2,
                    MutedText,
                    0.58f);
            }

            if (showBrandPill)
            {
                // Set in far enough to leave the close button its corner. Every panel that
                // shows this pill is a window, and every window has a close button.
                DrawPill(
                    spriteBatch,
                    new Rectangle(panel.Right - brandWidth - 58, panel.Y + 14, brandWidth, 24),
                    "ETERNIA",
                    accent,
                    0.56f);
            }
        }

        public static bool DrawButton(
            SpriteBatch spriteBatch,
            Rectangle rect,
            string label,
            Color accent,
            bool enabled = true)
        {
            bool hover =
                rect.Contains(Main.MouseScreen.ToPoint());

            if (hover)
            {
                Main.LocalPlayer.mouseInterface = true;
            }

            Color fill =
                enabled
                    ? (hover ? accent : accent * 0.78f)
                    : new Color(58, 63, 72);

            // A key, not a coloured rectangle: cut corners, a lit top-left and a shaded
            // bottom-right, and it presses IN on hover -- the bevel flips and the label
            // shifts a pixel down, which is what makes a button feel like one.
            const int Chamfer = 3;
            bool pressed = enabled && hover && Main.mouseLeft;

            FillChamfered(
                spriteBatch,
                new Rectangle(rect.X + 2, rect.Y + 3, rect.Width, rect.Height),
                Color.Black * 0.35f,
                Chamfer);

            FillChamfered(spriteBatch, rect, PanelOutline, Chamfer);

            Rectangle face =
                new Rectangle(rect.X + Px, rect.Y + Px, rect.Width - Px * 2, rect.Height - Px * 2);

            FillChamfered(spriteBatch, face, fill, Chamfer - 1);

            Bevel(
                spriteBatch,
                face,
                Color.White * (enabled ? 0.34f : 0.10f),
                Color.Black * 0.42f,
                Px,
                !pressed);

            DrawChamferedBorder(spriteBatch, rect, PanelOutline, Chamfer, Px);

            Rectangle labelRect =
                pressed
                    ? new Rectangle(rect.X, rect.Y + 1, rect.Width, rect.Height)
                    : rect;

            DrawCenteredText(
                spriteBatch,
                label,
                labelRect,
                enabled ? Color.White : MutedText,
                0.56f);

            bool clicked =
                enabled &&
                hover &&
                Main.mouseLeft &&
                Main.mouseLeftRelease;

            if (clicked)
            {
                Main.mouseLeftRelease = false;
            }

            return clicked;
        }

        public static bool DrawCloseButton(
            SpriteBatch spriteBatch,
            Rectangle panel,
            Color accent)
        {
            // In the title band's top-right corner, which is where a close button belongs
            // anyway. At panel.Y+44 it straddled the band's bottom edge, so the header rule
            // ran underneath it and came out the other side.
            Rectangle closeRect =
                new Rectangle(
                    panel.Right - 46,
                    panel.Y + 15,
                    26,
                    22);

            Color closeAccent =
                Color.Lerp(accent, Color.IndianRed, 0.55f);

            return DrawButton(
                spriteBatch,
                closeRect,
                "X",
                closeAccent);
        }

        public static void DrawPill(
            SpriteBatch spriteBatch,
            Rectangle rect,
            string label,
            Color accent,
            float textScale = 0.56f)
        {
            // A chip is a small plate riveted on, so it gets the same cut corners and bevel
            // as everything else -- at this size a flat rectangle with a 1px border was the
            // most web-looking thing on screen.
            const int Chamfer = 2;

            FillChamfered(spriteBatch, rect, PanelOutline, Chamfer);

            Rectangle face =
                new Rectangle(rect.X + 1, rect.Y + 1, rect.Width - 2, rect.Height - 2);

            FillChamfered(spriteBatch, face, PanelSurfaceAlt * 0.95f, Chamfer);

            Bevel(spriteBatch, face, PanelHighlight * 0.8f, PanelShadow, 1);

            // The stripe has to live INSIDE the face, respecting the same cut corners. Set
            // against the outer rect it ran a pixel past the fill at each end and read as a
            // bar stuck on beside the chip rather than an edge of it.
            Fill(
                spriteBatch,
                face.X,
                face.Y + Chamfer,
                3,
                face.Height - Chamfer * 2,
                accent);

            DrawChamferedBorder(spriteBatch, rect, accent * 0.5f, Chamfer, 1);

            DrawTrimmedText(
                spriteBatch,
                label,
                new Vector2(rect.X + 9, rect.Y + 5),
                rect.Width - 15,
                Color.White,
                textScale);
        }

        // Shared floating resource bar that hovers over the player. It fades in/out
        // with the value (so it never sits permanently at 0), draws a polished fill
        // with a bright leading edge + gloss, pulses a glow when nearly full, and can
        // show an optional warning in place of the value. Only one class/subclass resource is
        // ever active at a time, so one shared fade alpha is enough for all callers.
        private static float resourceBarAlpha;

        public static void DrawFloatingResourceBar(
            SpriteBatch spriteBatch,
            Player player,
            string label,
            int value,
            int max,
            Color color,
            bool ready = false,
            string warning = null,
            bool alwaysShow = false,
            bool bloodTheme = false,
            float thresholdPercent = -1f)
        {
            // alwaysShow keeps the gauge on screen even at 0, so a subclass's mechanic is
            // DISCOVERABLE -- the player sees the empty gauge and learns they need to fill it.
            float target = (value > 0 || alwaysShow) ? 1f : 0f;
            resourceBarAlpha += (target - resourceBarAlpha) * 0.12f;

            if (resourceBarAlpha < 0.02f)
            {
                return;
            }

            Texture2D pixel = TextureAssets.MagicPixel.Value;

            float a = resourceBarAlpha;
            int clamped = value < 0 ? 0 : (value > max ? max : value);
            float percent = max <= 0 ? 0f : clamped / (float)max;
            bool full = clamped >= max;
            bool hot = ready || full;

            float time = Main.GlobalTimeWrappedHourly;
            float pulse =
                0.5f + 0.5f * (float)System.Math.Sin(time * 5f);

            Color bright = Color.Lerp(color, Color.White, 0.4f);

            // Gauge geometry. Default is a short SEGMENTED energy meter; the blood theme uses a
            // slightly taller vessel so the liquid, its rippling surface and the drips can read.
            const int gaugeW = 78;
            const int segs = 13;
            const int segGap = 1;
            int segW = (gaugeW - (segs - 1) * segGap) / segs;
            int segTrueW = segs * segW + (segs - 1) * segGap;

            int trueW = bloodTheme ? gaugeW : segTrueW;
            int gaugeH = bloodTheme ? 9 : 6;

            // Compact side text: always YOUR resource number. It deliberately never shows the
            // skill key -- players rebind, and a printed key silently goes stale. "Ready" is
            // already unmistakable from the pulsing fire line, the glow and the hot colour.
            // The only exception is a genuine broken state passed in as a warning.
            string sideText =
                warning ?? (full ? "MAX" : clamped.ToString());

            float labelScale = 0.46f;
            float lw = FontAssets.MouseText.Value.MeasureString(label).X * labelScale;
            float sw = FontAssets.MouseText.Value.MeasureString(sideText).X * labelScale;

            int rowW = (int)lw + 6 + trueW + 6 + (int)sw;

            Vector2 anchor = player.Top - Main.screenPosition + new Vector2(0f, -52f);
            anchor = ClampWorldAnchored(anchor, -rowW / 2, -8, rowW, 20);

            int startX = (int)anchor.X - rowW / 2;
            int midY = (int)anchor.Y;
            int gaugeX = startX + (int)lw + 6;
            int gaugeY = midY - gaugeH / 2;

            // Label (left). Muted grey by default; the blood theme bleeds it toward the
            // resource colour so the whole readout feels of a piece.
            Color labelColor = bloodTheme
                ? Color.Lerp(MutedText, color, 0.55f)
                : MutedText;
            DrawText(
                spriteBatch, label,
                new Vector2(startX, midY - 6),
                labelColor * (0.9f * a), labelScale);

            // Soft glow behind the gauge when it's hot.
            if (hot)
            {
                spriteBatch.Draw(
                    pixel,
                    new Rectangle(gaugeX - 3, gaugeY - 3, trueW + 6, gaugeH + 6),
                    color * (0.18f * pulse * a));
            }

            if (bloodTheme)
            {
                DrawBloodGauge(
                    spriteBatch, pixel, gaugeX, gaugeY, trueW, gaugeH,
                    percent, color, bright, hot, pulse, time, thresholdPercent, a);
            }
            else
            {
                int fillW = (int)(trueW * percent);

                for (int i = 0; i < segs; i++)
                {
                    int sx = gaugeX + i * (segW + segGap);
                    int segStart = i * (segW + segGap);

                    // Empty cell.
                    spriteBatch.Draw(pixel, new Rectangle(sx, gaugeY, segW, gaugeH), PanelSurface * (0.9f * a));

                    // Filled portion of this cell (partial fill stays smooth across the notches).
                    int inSeg = System.Math.Clamp(fillW - segStart, 0, segW);

                    if (inSeg > 0)
                    {
                        Color cell = hot ? Color.Lerp(color, bright, pulse) : color;
                        spriteBatch.Draw(pixel, new Rectangle(sx, gaugeY, inSeg, gaugeH), cell * (0.95f * a));
                        // top gloss line
                        spriteBatch.Draw(pixel, new Rectangle(sx, gaugeY, inSeg, 1), Color.White * (0.22f * a));
                    }
                }

                // Bright leading edge where the fill ends.
                if (fillW > 0 && fillW < trueW)
                {
                    spriteBatch.Draw(pixel, new Rectangle(gaugeX + fillW - 1, gaugeY - 1, 2, gaugeH + 2), bright * (0.9f * a));
                }

                DrawBorder(
                    spriteBatch,
                    new Rectangle(gaugeX - 1, gaugeY - 1, trueW + 2, gaugeH + 2),
                    (hot ? Color.Lerp(color, Color.White, 0.35f) * (0.5f + 0.5f * pulse) : color * 0.5f) * a);
            }

            // Side text (right): the value, or a pulsing ready key.
            DrawText(
                spriteBatch, sideText,
                new Vector2(gaugeX + trueW + 6, midY - 6),
                (ready ? bright * (0.6f + 0.4f * pulse) : Color.Lerp(color, Color.White, 0.3f)) * a,
                labelScale);
        }

        // A visceral, blood-themed variant of the floating gauge -- built for the Swordsman's
        // Crimson Trail. A clotted vessel holds arterial liquid with a rippling wet surface, a
        // trembling level edge, and drips that bleed from the fill line. All motion is
        // time-driven (no per-frame RNG) so it stays smooth and save/net-agnostic.
        private static void DrawBloodGauge(
            SpriteBatch spriteBatch,
            Texture2D pixel,
            int x, int y, int w, int h,
            float percent,
            Color color,
            Color bright,
            bool hot,
            float pulse,
            float time,
            float threshold,
            float a)
        {
            // Clotted vessel behind the blood.
            Color vessel = new Color(34, 6, 9);
            spriteBatch.Draw(pixel, new Rectangle(x, y, w, h), vessel * (0.92f * a));

            int fillW = (int)System.Math.Round(w * percent);
            fillW = System.Math.Clamp(fillW, 0, w);

            if (fillW > 0)
            {
                // Vertical blood gradient: dark settled clot at the bottom, arterial body,
                // a brighter band just under the surface.
                Color bodyLo = Color.Lerp(color, new Color(58, 0, 6), 0.5f);
                Color bodyHi = Color.Lerp(color, new Color(150, 20, 24), 0.35f);

                spriteBatch.Draw(pixel, new Rectangle(x, y, fillW, h), bodyLo * (0.96f * a));
                spriteBatch.Draw(pixel, new Rectangle(x, y, fillW, System.Math.Max(1, h / 2)), bodyHi * (0.5f * a));
                spriteBatch.Draw(pixel, new Rectangle(x, y + h - 2, fillW, 2), new Color(40, 3, 6) * (0.7f * a));

                // Rippling wet surface line across the top of the fill.
                Color menisc = Color.Lerp(color, Color.White, hot ? 0.55f : 0.32f);
                for (int cx = 0; cx < fillW; cx++)
                {
                    float s = (float)System.Math.Sin(cx * 0.5f + time * 3.2f);
                    int yTop = y + (s > 0.25f ? 0 : 1);
                    spriteBatch.Draw(
                        pixel, new Rectangle(x + cx, yTop, 1, 1),
                        menisc * ((0.45f + 0.4f * (0.5f + 0.5f * s)) * a));
                }

                // Trembling leading edge -- the level where the blood currently sits.
                if (fillW < w)
                {
                    int edgeX = x + fillW - 1 + (int)System.Math.Round(System.Math.Sin(time * 4.5f));
                    spriteBatch.Draw(pixel, new Rectangle(edgeX, y, 2, h), bright * ((hot ? 0.9f : 0.7f) * a));
                }
            }

            // Drips bleeding from the fill line. Each has its own phase so they fall out of
            // sync; a drip only shows if the blood actually reaches its column.
            int dripCount = hot ? 4 : 3;
            float fall = h + 9f;
            for (int i = 0; i < dripCount; i++)
            {
                float frac = (i + 0.5f) / dripCount;
                if (frac > percent)
                {
                    continue;
                }

                int dripX = x + (int)(frac * w);
                float phaseRaw = time * (hot ? 1.1f : 0.7f) + i * 0.41f;
                float phase = phaseRaw - (float)System.Math.Floor(phaseRaw);

                int dripY = y + h - 1 + (int)(phase * fall);
                float dropA = (1f - phase) * a;

                Color drop = Color.Lerp(color, new Color(70, 0, 6), 0.4f);
                spriteBatch.Draw(pixel, new Rectangle(dripX, dripY, 1, 2), drop * (0.85f * dropA));
                spriteBatch.Draw(pixel, new Rectangle(dripX, dripY + 2, 1, 1), drop * (0.5f * dropA));
            }

            // The FIRE LINE etched on the vessel: the level the blood must reach before the
            // technique can be spent. Faint while out of reach, a bright wet pulse once the
            // blood rises past it -- so the cost is readable at a glance, not a hidden number.
            if (threshold > 0f && threshold < 1f)
            {
                int tx = x + (int)(threshold * w);
                bool reached = percent >= threshold;

                Color mark = reached
                    ? Color.Lerp(color, Color.White, 0.65f) * (0.6f + 0.4f * pulse)
                    : new Color(168, 168, 174) * 0.45f;

                spriteBatch.Draw(pixel, new Rectangle(tx, y - 1, 1, h + 2), mark * a);
                spriteBatch.Draw(pixel, new Rectangle(tx, y - 3, 1, 2), mark * a);
            }

            // Vessel outline -- clotted red, brightening to a wet pulse when ready.
            DrawBorder(
                spriteBatch,
                new Rectangle(x - 1, y - 1, w + 2, h + 2),
                (hot
                    ? Color.Lerp(color, Color.White, 0.35f) * (0.5f + 0.5f * pulse)
                    : new Color(120, 22, 26) * 0.7f) * a);
        }

        public static void DrawProgressBar(
            SpriteBatch spriteBatch,
            Rectangle rect,
            float progress,
            Color accent,
            string label)
        {
            float clamped = Math.Clamp(progress, 0f, 1f);

            // A bar is a trough with something in it. The frame is sunken (dark on top,
            // light underneath) so it reads as a hole, and the fill is lit along its own
            // top edge with a bright leading face, so it reads as substance rather than as
            // a coloured div.
            FillChamfered(spriteBatch, rect, PanelOutline, 2);

            Rectangle well =
                new Rectangle(rect.X + 1, rect.Y + 1, rect.Width - 2, rect.Height - 2);

            FillChamfered(spriteBatch, well, PanelBackground, 2);
            Bevel(spriteBatch, well, PanelHighlight * 0.55f, PanelShadow, 1, false);

            if (clamped > 0f)
            {
                int fillWidth = Math.Max(3, (int)((well.Width - 4) * clamped));

                Rectangle fill =
                    new Rectangle(well.X + 2, well.Y + 2, fillWidth, well.Height - 4);

                Fill(spriteBatch, fill.X, fill.Y, fill.Width, fill.Height, accent * 0.9f);
                Fill(spriteBatch, fill.X, fill.Y, fill.Width, 1, Color.Lerp(accent, Color.White, 0.55f));
                Fill(spriteBatch, fill.X, fill.Bottom - 1, fill.Width, 1, Color.Lerp(accent, Color.Black, 0.45f));

                // The leading edge, so a partly-full bar has a face rather than a cut.
                if (clamped < 1f)
                {
                    Fill(
                        spriteBatch,
                        fill.Right - 1,
                        fill.Y,
                        1,
                        fill.Height,
                        Color.Lerp(accent, Color.White, 0.75f));
                }
            }

            // Notches. A smooth fill is a loading bar; pips are an RPG bar, and they also let
            // a player read roughly how far along they are without doing arithmetic on the
            // label. Spaced so a short bar gets a few and a wide one does not turn into a comb.
            int segment = Math.Max(16, well.Width / 14);

            for (int x = well.X + segment; x < well.Right - 2; x += segment)
            {
                Fill(spriteBatch, x, well.Y + 2, 1, well.Height - 4, PanelShadow * 0.85f);
            }

            DrawChamferedBorder(spriteBatch, rect, PanelOutline, 2, 1);
            DrawCenteredText(spriteBatch, label, rect, Color.White, 0.56f);
        }

        public static void DrawConnector(
            SpriteBatch spriteBatch,
            Point start,
            Point end,
            Color color,
            int thickness = 3)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            int half = Math.Max(1, thickness / 2);
            int midY = (start.Y + end.Y) / 2;

            DrawRectLine(
                spriteBatch,
                pixel,
                new Point(start.X, start.Y),
                new Point(start.X, midY),
                color,
                thickness,
                half);

            DrawRectLine(
                spriteBatch,
                pixel,
                new Point(start.X, midY),
                new Point(end.X, midY),
                color,
                thickness,
                half);

            DrawRectLine(
                spriteBatch,
                pixel,
                new Point(end.X, midY),
                new Point(end.X, end.Y),
                color,
                thickness,
                half);
        }

        // A straight (rotated) line between two points -- reads as a clean web edge,
        // unlike the right-angle DrawConnector which tangles on diagonal branches.
        public static void DrawLine(
            SpriteBatch spriteBatch,
            Vector2 start,
            Vector2 end,
            Color color,
            float thickness)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;

            Vector2 delta = end - start;
            float length = delta.Length();

            if (length < 0.5f)
            {
                return;
            }

            float rotation = (float)Math.Atan2(delta.Y, delta.X);

            // Scale is a multiplier on the texture size, so divide by the real
            // texture dimensions to get an exact length x thickness line (guards
            // against MagicPixel not being 1x1, which would draw huge wedges).
            spriteBatch.Draw(
                pixel,
                start,
                null,
                color,
                rotation,
                new Vector2(0f, pixel.Height / 2f),
                new Vector2(length / pixel.Width, thickness / pixel.Height),
                SpriteEffects.None,
                0f);
        }

        public static void DrawTooltip(
            SpriteBatch spriteBatch,
            string title,
            IEnumerable<string> lines,
            Color accent)
        {
            const int width = 408;
            const float scale = 0.7f;
            List<string> wrapped = new List<string>();

            foreach (string line in lines)
            {
                wrapped.AddRange(WrapText(line, width - 32, scale));
            }

            int desiredHeight =
                62 + wrapped.Count * 24;

            int maxHeight =
                Math.Max(96, Main.screenHeight - 32);

            int height =
                Math.Min(
                    maxHeight,
                    Math.Max(96, desiredHeight));

            Rectangle panel =
                ClampToScreen(
                    new Rectangle(
                        (int)Main.MouseScreen.X + 20,
                        (int)Main.MouseScreen.Y + 20,
                        width,
                        Math.Max(96, height)),
                    16);

            // The band's rule lands at +44 (40 plus the frame); the first line starts at +48.
            // Left to the size guess, a five-line tooltip got a 56px band and its underline
            // ran straight through "+15% damage vs bleeding enemies" -- the owner's screenshot.
            const int TooltipHeaderHeight = 40;
            const int TooltipContentStart = 48;

            DrawPanel(spriteBatch, panel, accent, 0.96f, headerHeight: TooltipHeaderHeight);
            DrawText(spriteBatch, title, new Vector2(panel.X + 18, panel.Y + 15), Color.White, 0.84f);

            int y = panel.Y + TooltipContentStart;
            foreach (string line in wrapped)
            {
                if (y + 24 > panel.Bottom - 10)
                {
                    break;
                }

                DrawText(spriteBatch, line, new Vector2(panel.X + 18, y), MutedText, scale);
                y += 24;
            }
        }

        private static string pendingTooltipTitle;
        private static IEnumerable<string> pendingTooltipLines;
        private static Color pendingTooltipAccent;

        // Queue a tooltip to be drawn at the very end of the UI pass (on top of
        // everything), so later-drawn rows/panels don't cover it. Pair with
        // DrawQueuedTooltip called last in the panel's draw.
        public static void QueueTooltip(
            string title,
            IEnumerable<string> lines,
            Color accent)
        {
            pendingTooltipTitle = title;
            pendingTooltipLines = lines;
            pendingTooltipAccent = accent;
        }

        public static void DrawQueuedTooltip(SpriteBatch spriteBatch)
        {
            if (pendingTooltipTitle == null)
            {
                return;
            }

            DrawTooltip(
                spriteBatch,
                pendingTooltipTitle,
                pendingTooltipLines,
                pendingTooltipAccent);

            pendingTooltipTitle = null;
            pendingTooltipLines = null;
        }

        public static void DrawDivider(
            SpriteBatch spriteBatch,
            int x,
            int y,
            int width,
            Color accent)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;

            spriteBatch.Draw(
                pixel,
                new Rectangle(x, y, width, 1),
                Border * 0.45f);

            spriteBatch.Draw(
                pixel,
                new Rectangle(x, y, Math.Max(24, width / 5), 1),
                accent * 0.82f);
        }

        public static void DrawText(
            SpriteBatch spriteBatch,
            string text,
            Vector2 position,
            Color color,
            float scale = 0.72f)
        {
            Utils.DrawBorderString(
                spriteBatch,
                text,
                position,
                color,
                scale);
        }

        public static void DrawWrappedText(
            SpriteBatch spriteBatch,
            string text,
            Rectangle bounds,
            Color color,
            float scale = 0.62f,
            int lineHeight = 18)
        {
            int y = bounds.Y;

            foreach (string line in WrapText(text, bounds.Width, scale))
            {
                if (y + lineHeight > bounds.Bottom)
                {
                    return;
                }

                DrawTrimmedText(
                    spriteBatch,
                    line,
                    new Vector2(bounds.X, y),
                    bounds.Width,
                    color,
                    scale);

                y += lineHeight;
            }
        }

        public static void DrawCenteredText(
            SpriteBatch spriteBatch,
            string text,
            Rectangle rect,
            Color color,
            float scale = 0.62f)
        {
            string fitted =
                FitText(
                    text,
                    Math.Max(4, rect.Width - 8),
                    scale);

            Vector2 size =
                FontAssets.MouseText.Value.MeasureString(fitted) * scale;

            DrawText(
                spriteBatch,
                fitted,
                new Vector2(
                    rect.X + (rect.Width - size.X) / 2f,
                    rect.Y + (rect.Height - size.Y) / 2f - 1f),
                color,
                scale);
        }

        public static void DrawTrimmedText(
            SpriteBatch spriteBatch,
            string text,
            Vector2 position,
            int maxWidth,
            Color color,
            float scale = 0.62f)
        {
            if (maxWidth <= 4 ||
                string.IsNullOrEmpty(text))
            {
                return;
            }

            string output = text;
            float width =
                FontAssets.MouseText.Value.MeasureString(output).X * scale;

            while (output.Length > 3 &&
                width > maxWidth)
            {
                output = output.Substring(0, output.Length - 4) + "...";
                width = FontAssets.MouseText.Value.MeasureString(output).X * scale;
            }

            if (width > maxWidth)
            {
                return;
            }

            DrawText(spriteBatch, output, position, color, scale);
        }

        public static string FitText(
            string text,
            int maxWidth,
            float scale)
        {
            if (maxWidth <= 4 ||
                string.IsNullOrEmpty(text))
            {
                return string.Empty;
            }

            string output = text;
            float width =
                FontAssets.MouseText.Value.MeasureString(output).X * scale;

            while (output.Length > 3 &&
                width > maxWidth)
            {
                output = output.Substring(0, output.Length - 4) + "...";
                width = FontAssets.MouseText.Value.MeasureString(output).X * scale;
            }

            return width <= maxWidth
                ? output
                : string.Empty;
        }

        public static List<string> WrapText(
            string text,
            int maxWidth,
            float scale)
        {
            List<string> lines = new List<string>();

            if (string.IsNullOrWhiteSpace(text))
            {
                return lines;
            }

            if (maxWidth <= 4)
            {
                return lines;
            }

            string[] words =
                text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            string current = "";

            foreach (string word in words)
            {
                float wordWidth =
                    FontAssets.MouseText.Value.MeasureString(word).X * scale;

                if (wordWidth > maxWidth)
                {
                    if (!string.IsNullOrEmpty(current))
                    {
                        lines.Add(current);
                        current = string.Empty;
                    }

                    string fittedWord =
                        FitText(word, maxWidth, scale);

                    if (!string.IsNullOrEmpty(fittedWord))
                    {
                        lines.Add(fittedWord);
                    }

                    continue;
                }

                string candidate =
                    string.IsNullOrEmpty(current)
                        ? word
                        : current + " " + word;

                float width =
                    FontAssets.MouseText.Value.MeasureString(candidate).X * scale;

                if (width <= maxWidth ||
                    string.IsNullOrEmpty(current))
                {
                    current = candidate;
                    continue;
                }

                lines.Add(current);
                current = word;
            }

            if (!string.IsNullOrEmpty(current))
            {
                lines.Add(current);
            }

            return lines;
        }

        private static void DrawRectLine(
            SpriteBatch spriteBatch,
            Texture2D pixel,
            Point start,
            Point end,
            Color color,
            int thickness,
            int half)
        {
            if (start.X == end.X)
            {
                int y = Math.Min(start.Y, end.Y);
                int height = Math.Abs(end.Y - start.Y);

                spriteBatch.Draw(
                    pixel,
                    new Rectangle(start.X - half, y, thickness, Math.Max(thickness, height)),
                    color);
            }
            else
            {
                int x = Math.Min(start.X, end.X);
                int width = Math.Abs(end.X - start.X);

                spriteBatch.Draw(
                    pixel,
                    new Rectangle(x, start.Y - half, Math.Max(thickness, width), thickness),
                    color);
            }
        }
    }
}
