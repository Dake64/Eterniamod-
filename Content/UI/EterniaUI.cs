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

            // The Beastkeeper's Field Guide (D-103): opened by talking to them, never a tab of the menu.
            Guide,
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
        // THE SOUL RELIQUARY (2026-12-12, the owner chose it from three mock-ups: "usa la B").
        // A window is a reliquary built to hold a soul: a frame of carved NIGHT-STONE (these
        // violets are the stone), a GOLD trim inside it, and the soul crystal of the mod's
        // icon set as a crest on top (SoulCrystal / Crest below). The ladder still climbs
        // step by step, so panels read as layered and white text stays readable.
        public static readonly Color PanelBackground =
            new Color(26, 22, 40);

        public static readonly Color PanelSurface =
            new Color(38, 32, 64);

        public static readonly Color PanelSurfaceAlt =
            new Color(58, 48, 80);

        public static readonly Color Border =
            new Color(110, 96, 144);

        public static readonly Color MutedText =
            new Color(190, 178, 214);

        // The reliquary's gold: the trim inside every frame, the rule under a title, the rim
        // of a bar, the setting of the crest. Chrome, so it never stands for a rarity.
        public static readonly Color Gold =
            new Color(200, 160, 80);

        public static readonly Color GoldLight =
            new Color(240, 216, 144);

        public static readonly Color GoldDark =
            new Color(146, 97, 28);

        // A title on the reliquary is written in cream, not paper white.
        public static readonly Color TitleText =
            new Color(248, 236, 200);

        // The mod's signature violet, for chrome that needs an accent of its own rather than
        // borrowing one from whatever content it happens to be framing.
        public static readonly Color Brand =
            new Color(150, 110, 230);

        // The height every hub page shares (Passives, Codex, and since 2026-09-17 Stats). The
        // hub anchors its tab strip just above a page this tall, so a page taller than this
        // slides up under the tabs (the Stats page did, at 660: "ahora tapa con lo de arriba").
        // It lives here, not in the hub: the pages must not know the hub exists.
        public const int HubPageHeight = 628;

        // ...and the width every hub page shares (2026-12-20). The pages were 760, 560, 1120, 896
        // and 840 wide, so the window jumped on every tab and the strip of tabs floated over
        // nothing; one width lets the tabs sit ON the frame. 960: the Passives tree gives up a
        // little room, the Stats page gains it.
        public const int HubPageWidth = 960;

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

        // A point of the world where an InterfaceScaleType.UI layer has to draw to sit on it. The
        // world is drawn through the game's zoom (GameViewMatrix) and such a layer through the
        // interface scale, so `world - Main.screenPosition` is only right when both are at 100%
        // (2026-12-19: the Crimson Trail drop sat on the player instead of beside it).
        public static Vector2 WorldToUI(Vector2 world)
        {
            return Vector2.Transform(world - Main.screenPosition, Main.GameViewMatrix.TransformationMatrix) / Main.UIScale;
        }

        // Where a readout over a player anchors, in UI pixels: what `player.MountedCenter -
        // Main.screenPosition` gave at 100% zoom and interface scale. It is worked out from the top
        // of the head (MountedCenter is 21 px under it), so a readout set to clear the head still
        // clears it by the same pixels when the game is zoomed in and the body is bigger on screen:
        // the readouts keep their own size (2026-12-20, the other 15 overlays).
        public static Vector2 OverPlayer(Player player)
        {
            Vector2 head = new Vector2(0f, HeadAboveCentre);
            return WorldToUI(player.MountedCenter - head) + head;
        }

        private const float HeadAboveCentre = 21f;

        // Shifts a player-anchored overlay so its full bounding box stays on
        // screen. `anchor` is the overlay draw position (WorldToUI(player.Top) +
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
                BeastGuideUI.Visible ||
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
            BeastGuideUI.Visible = false;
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

            if (panel != MajorPanel.Guide)
            {
                BeastGuideUI.Visible = false;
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

        // The night-stone's three tones: lit edge, face, shaded edge.
        public static readonly Color PanelHighlight =
            new Color(110, 96, 144);

        private static readonly Color Stone =
            new Color(74, 62, 104);

        private static readonly Color StoneDark =
            new Color(46, 38, 72);

        public static readonly Color PanelShadow =
            new Color(12, 10, 22);

        public static readonly Color PanelOutline =
            new Color(6, 5, 12);

        // The four souls of the mod's icon (Warrior, Mage, Ranger, Summoner) round a white core.
        private static readonly Color SoulRed = new Color(176, 30, 45);
        private static readonly Color SoulBlue = new Color(74, 80, 200);
        private static readonly Color SoulGreen = new Color(62, 154, 58);
        private static readonly Color SoulAmber = new Color(208, 138, 40);
        private static readonly Color SoulSeamLit = new Color(200, 192, 232);
        private static readonly Color SoulSeamShade = new Color(140, 128, 176);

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

        // The part of a sprite that falls inside `clip`, and nothing outside it: a canvas you can
        // drag cuts its pictures at its frame (the owner, 2026-12-21, on the Passive Tree: "hay
        // varios iconos q salen del margen"). No scissor rectangle: that would need the interface's
        // sprite batch ended and begun again in the middle of a page.
        public static void DrawClipped(
            SpriteBatch spriteBatch,
            Texture2D texture,
            Rectangle destination,
            Rectangle source,
            Color color,
            Rectangle clip,
            bool mirrored = false)
        {
            Rectangle seen = Rectangle.Intersect(destination, clip);

            if (seen.Width <= 0 || seen.Height <= 0)
            {
                return;
            }

            if (seen != destination)
            {
                float across = source.Width / (float)destination.Width;
                float down = source.Height / (float)destination.Height;
                int cutLeft = mirrored ? destination.Right - seen.Right : seen.X - destination.X;

                source = new Rectangle(
                    source.X + (int)Math.Round(cutLeft * across),
                    source.Y + (int)Math.Round((seen.Y - destination.Y) * down),
                    Math.Max(1, (int)Math.Round(seen.Width * across)),
                    Math.Max(1, (int)Math.Round(seen.Height * down)));
            }

            if (mirrored)
            {
                spriteBatch.Draw(texture, seen, source, color, 0f, Vector2.Zero, SpriteEffects.FlipHorizontally, 0f);
                return;
            }

            spriteBatch.Draw(texture, seen, source, color);
        }

        // A name in two even lines when it is longer than `oneLine` letters: the names that sit
        // under a stone of the Passive Tree or of the Codex's road.
        public static string[] SplitInTwo(string name, int oneLine = 9)
        {
            if (name.Length <= oneLine)
            {
                return new[] { name };
            }

            int cut = -1;

            for (int i = 0; i < name.Length; i++)
            {
                if (name[i] == ' ' &&
                    (cut < 0 || Math.Max(i, name.Length - i) < Math.Max(cut, name.Length - cut)))
                {
                    cut = i;
                }
            }

            return cut < 0
                ? new[] { name }
                : new[] { name.Substring(0, cut), name.Substring(cut + 1) };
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

        // A gold fitting on each corner of the frame. A window's carries a small soul crystal
        // in its setting; a HUD strip, too small for one, gets the bare gold stone.
        private static void CornerStuds(
            SpriteBatch spriteBatch,
            Rectangle rect,
            Color face,
            Color shade,
            int inset = 3,
            bool crystals = false,
            float opacity = 1f)
        {
            int r = crystals ? 6 : 3;
            int c = inset + r;

            CornerDiamond(spriteBatch, rect.X + c, rect.Y + c, r, face, shade, crystals, opacity);
            CornerDiamond(spriteBatch, rect.Right - c - 1, rect.Y + c, r, face, shade, crystals, opacity);
            CornerDiamond(spriteBatch, rect.X + c, rect.Bottom - c - 1, r, face, shade, crystals, opacity);
            CornerDiamond(spriteBatch, rect.Right - c - 1, rect.Bottom - c - 1, r, face, shade, crystals, opacity);
        }

        // One corner's fitting: a gold diamond, outlined and holding a crystal on a window.
        private static void CornerDiamond(
            SpriteBatch spriteBatch,
            int x,
            int y,
            int r,
            Color face,
            Color shade,
            bool crystal,
            float opacity)
        {
            if (crystal)
            {
                Diamond(spriteBatch, x, y, r + 1, PanelOutline * opacity, PanelOutline * opacity);
            }

            Diamond(spriteBatch, x, y, r, face, shade);

            if (crystal)
            {
                SoulCrystal(spriteBatch, x, y, 1, 1, 1, opacity);
            }
        }

        // The soul crystal of the mod's icon: a kite of the four class colours round a white
        // core, outlined. Measured in ART pixels (Px x Px blocks): w is its half-width, up and
        // down how far its points reach. The mark that says "this is Eternia" on every window.
        private static void SoulCrystal(
            SpriteBatch spriteBatch,
            int cx,
            int cy,
            int w,
            int up,
            int down,
            float opacity = 1f)
        {
            for (int dy = -up - 1; dy <= down + 1; dy++)
            {
                for (int dx = -w - 1; dx <= w + 1; dx++)
                {
                    float reach = dy < 0 ? -dy / (up + 0.5f) : dy / (down + 0.5f);
                    float inside = Math.Abs(dx) / (w + 0.5f) + reach;
                    float rim = Math.Abs(dx) / (w + 1.5f) + (dy < 0 ? -dy / (up + 1.5f) : dy / (down + 1.5f));

                    Color c;

                    if (inside <= 1f)
                    {
                        float core =
                            Math.Abs(dx) / (w * 0.38f + 0.5f) +
                            Math.Abs(dy) / (Math.Max(up, down) * 0.32f + 0.5f);

                        if (core <= 1f)
                        {
                            c = Color.White;
                        }
                        else if (dx == 0 || dy == 0)
                        {
                            // The seams between the four souls catch the light on the upper left.
                            c = (dy < 0 || (dy == 0 && dx < 0)) ? SoulSeamLit : SoulSeamShade;
                        }
                        else
                        {
                            c = dy < 0
                                ? (dx < 0 ? SoulRed : SoulBlue)
                                : (dx < 0 ? SoulGreen : SoulAmber);
                        }
                    }
                    else if (rim <= 1f)
                    {
                        c = PanelOutline;
                    }
                    else
                    {
                        continue;
                    }

                    Fill(spriteBatch, cx + dx * Px - Px / 2, cy + dy * Px - Px / 2, Px, Px, c * opacity);
                }
            }
        }

        // The crest: the soul crystal set in gold on top of a window, breaking its frame -- the
        // reliquary's jewel. Only windows wear it (not tooltips, not strips). It rises 7px over
        // the top edge and no more: the hub's tabs sit 8px above the tallest page.
        private static void Crest(
            SpriteBatch spriteBatch,
            Rectangle rect,
            float opacity)
        {
            int cx = rect.X + rect.Width / 2;
            int cy = rect.Y + 10;

            Diamond(spriteBatch, cx, cy, 17, PanelOutline * opacity, PanelOutline * opacity);
            Diamond(spriteBatch, cx, cy, 15, GoldLight * opacity, GoldDark * opacity);
            Diamond(spriteBatch, cx, cy, 12, Gold * opacity, GoldDark * opacity);
            SoulCrystal(spriteBatch, cx, cy, 4, 4, 5, opacity);
        }

        // A gold rule that tapers at both ends and carries a stone in the middle, in the
        // panel's accent: the one place a window says whose it is.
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
                Fill(spriteBatch, x, y, width, Px, Gold * 0.85f);
                return;
            }

            Fill(spriteBatch, x + 10, y, width - 20, 1, GoldLight * 0.9f);
            Fill(spriteBatch, x + 10, y + 1, width - 20, 1, Gold * 0.9f);
            Fill(spriteBatch, x + 22, y + 2, width - 44, 1, GoldDark * 0.6f);

            Diamond(spriteBatch, x + width / 2, y + 1, 4, GoldLight, GoldDark);
            Diamond(spriteBatch, x + width / 2, y + 1, 2, accent, shade);
            Diamond(spriteBatch, x + 14, y + 1, 2, Gold, GoldDark);
            Diamond(spriteBatch, x + width - 15, y + 1, 2, Gold, GoldDark);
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
        // The reliquary's jewel (Crest) crowns only a full WINDOW -- one sized by guess (Soul,
        // Stats, Passives, Stable). A panel that names its own band height (a tooltip, the boss
        // meter, the first-steps card) keeps the frame and goes without.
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

            bool window = headerHeight > 0 || (headerHeight < 0 && rect.Height >= 140);

            // A GRAND window is one sized by guess (Soul, Stats, Passives, Stable): it alone wears
            // the deep stone, the crystal corners and the crest. A panel that names its own band
            // (a tooltip, the boss meter, the first-steps card) is compact and writes its text
            // 6-10px from the edge, so it keeps a thin frame and plain gold studs.
            bool grand = window && headerHeight < 0;

            // THE FRAME: night-stone, lit on the top and left, with a gold trim inside it. A
            // grand window's stone is three art pixels deep; anything else's one, so content that
            // sits close to the edge keeps its room.
            int stoneDepth = grand ? Px * 3 : Px;

            FillChamfered(spriteBatch, inner, Stone * opacity, Chamfer - 1);
            Bevel(spriteBatch, inner, PanelHighlight * opacity, StoneDark * opacity, Px);
            StoneGrain(spriteBatch, inner, stoneDepth, opacity);

            Rectangle trim =
                new Rectangle(
                    inner.X + stoneDepth,
                    inner.Y + stoneDepth,
                    inner.Width - stoneDepth * 2,
                    inner.Height - stoneDepth * 2);

            FillChamfered(spriteBatch, trim, Gold * opacity, Chamfer - 2);
            Bevel(spriteBatch, trim, GoldLight * opacity, GoldDark * opacity, 1);

            Rectangle body =
                new Rectangle(trim.X + Px, trim.Y + Px, trim.Width - Px * 2, trim.Height - Px * 2);

            FillChamfered(spriteBatch, body, PanelBackground * opacity, Chamfer - 3);

            // A TITLE BAND ONLY BELONGS ON A PANEL BIG ENOUGH TO HAVE A TITLE.
            //
            // This same helper draws the mod's HUD strips, which are 56 to 82 pixels tall and
            // put their content exactly where a header underline lands: the EXP panel writes
            // its text at y+48 and the class panel puts its chips at y+38. A fixed underline
            // at y+54 drew straight through both -- it struck the text out and ruled a line
            // across the chips. Anything shorter than a window gets frame and fill only.
            bool hasHeader = window;

            // 56, not 52. DrawHeader puts its subtitle at panel.Y+36 and small text runs to
            // about +52, so a rule at +54 sat right on the descenders. Four more pixels is
            // the whole fix and it costs nothing.
            int bandHeight =
                hasHeader
                    ? (headerHeight > 0 ? headerHeight : 56)
                    : Math.Max(0, rect.Height / 3);

            int bandBottom = inner.Y + bandHeight;

            if (bandBottom > body.Y + 3)
            {
                FillChamfered(
                    spriteBatch,
                    new Rectangle(body.X, body.Y, body.Width, bandBottom - body.Y + 3),
                    PanelSurface * opacity,
                    3);
            }

            // A large flat dark rectangle is the single most "not a game" thing a panel can
            // do. Banding every third row gives the fill a visible pixel grid.
            Scanlines(
                spriteBatch,
                new Rectangle(
                    body.X + 2,
                    bandBottom + 4,
                    body.Width - 4,
                    body.Bottom - bandBottom - 6),
                PanelSurface * (opacity * 0.45f),
                3);

            if (hasHeader)
            {
                Filigree(
                    spriteBatch,
                    inner.X,
                    bandBottom,
                    inner.Width,
                    accent * opacity,
                    PanelShadow * opacity);

                Fill(spriteBatch, body.X, bandBottom + 3, body.Width, 1, PanelShadow * opacity);

                // A keyline round the content well, so the body is a recess inside the frame.
                Rectangle well =
                    new Rectangle(
                        body.X + 2,
                        bandBottom + 5,
                        body.Width - 4,
                        body.Bottom - bandBottom - 7);

                if (well.Width > 16 && well.Height > 16)
                {
                    DrawChamferedBorder(spriteBatch, well, PanelShadow * opacity, 3, 1);
                    Fill(spriteBatch, well.X + 3, well.Y + 1, well.Width - 6, 1, PanelHighlight * (opacity * 0.25f));
                }
            }
            else
            {
                // A HUD strip has no title to carry its accent, so it keeps the identity stripe.
                Fill(spriteBatch, body.X, body.Y + 3, 2, body.Height - 6, accent * (0.92f * opacity));
            }

            DrawChamferedBorder(spriteBatch, rect, PanelOutline * opacity, Chamfer, Px);

            if (grand)
            {
                CornerStuds(spriteBatch, rect, Gold * opacity, GoldDark * opacity, 1, crystals: true, opacity: opacity);

                // A page of the hub wears no crest: its tabs sit on the top of the frame, right
                // where the crest would stand, and the SOUL tab carries the crystal instead.
                bool hubPage =
                    rect == GetCenteredPanel(HubPageWidth, HubPageHeight, 32);

                if (headerHeight < 0 && rect.Width >= 240 && !hubPage)
                {
                    Crest(spriteBatch, rect, opacity);
                }
            }
            else
            {
                CornerStuds(spriteBatch, rect, Gold * (0.95f * opacity), GoldDark * opacity, 2);
            }
        }

        // Specks in the night-stone, so the frame reads as carved stone rather than a painted
        // band. Fixed positions along each edge, so the grain never crawls as a panel moves.
        private static void StoneGrain(
            SpriteBatch spriteBatch,
            Rectangle stone,
            int depth,
            float opacity)
        {
            // One art pixel of stone is all bevel: no face left to speck.
            if (depth < Px * 2)
            {
                return;
            }

            int top = stone.Y + Px;
            int bottom = stone.Bottom - Px * 2;

            for (int x = stone.X + 10, i = 0; x < stone.Right - 12; x += 14, i++)
            {
                Fill(spriteBatch, x, top, Px, Px, (i % 3 == 0 ? PanelHighlight : StoneDark) * (opacity * 0.8f));
                Fill(spriteBatch, x + 7, bottom, Px, Px, StoneDark * opacity);
            }

            int left = stone.X + Px;
            int right = stone.Right - Px * 2;

            for (int y = stone.Y + 10, i = 0; y < stone.Bottom - 12; y += 14, i++)
            {
                Fill(spriteBatch, left, y, Px, Px, (i % 3 == 1 ? PanelHighlight : StoneDark) * (opacity * 0.8f));
                Fill(spriteBatch, right, y + 7, Px, Px, StoneDark * opacity);
            }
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
                TitleText,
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

        // THE TITLE OF A PAGE OF THE MENU (2026-12-20, D-072): the page's icon in a gold slot,
        // its name at 1.0 and one plain line of where you stand ("Level 2 · not promoted
        // yet", "3 points to spend"). On the hub's pages it takes the place of DrawHeader: the
        // icon says whose page it is, so the "ETERNIA" pill gave way to it. The name wears the page's
        // colour (the Soul's on the Soul page), as the Soul page's own title did.
        public static void DrawPageTitle(
            SpriteBatch spriteBatch,
            Rectangle panel,
            EterniaIcons.Icon icon,
            string title,
            string line,
            Color accent)
        {
            // The icon in a gold-rimmed slot, wholly inside the title band (Y+8 to Y+56). At twice
            // the size it filled the band edge to edge and its foot ran onto the gold rule under
            // it (the owner, 2026-12-21: "hay varios iconos q salen del margen").
            Rectangle slot = new Rectangle(panel.X + 20, panel.Y + 14, 36, 36);
            FillChamfered(spriteBatch, slot, PanelOutline, 4);
            FillChamfered(
                spriteBatch,
                new Rectangle(slot.X + 2, slot.Y + 2, slot.Width - 4, slot.Height - 4),
                Color.Lerp(PanelBackground, accent, 0.18f),
                3);
            DrawChamferedBorder(spriteBatch, slot, Gold * 0.85f, 4, 2);
            EterniaIcons.DrawCentered(spriteBatch, icon, slot.Center.ToVector2());

            DrawTrimmedText(
                spriteBatch,
                title,
                new Vector2(panel.X + 68, panel.Y + 11),
                panel.Width - 150,
                accent,
                1.0f);

            if (!string.IsNullOrEmpty(line))
            {
                DrawTrimmedText(
                    spriteBatch,
                    line,
                    new Vector2(panel.X + 70, panel.Y + 37),
                    panel.Width - 150,
                    Color.Lerp(MutedText, accent, 0.25f),
                    0.6f);
            }
        }

        // A pill with an icon at its left (2026-12-20): a summary chip that is read by its picture.
        // Give it 28 px of height or more: the icon is 24, and on a 26 px pill it sat on the rim.
        public static void DrawIconPill(
            SpriteBatch spriteBatch,
            Rectangle rect,
            EterniaIcons.Icon icon,
            string label,
            Color accent,
            float textScale = 0.56f)
        {
            DrawPill(spriteBatch, rect, "", accent, textScale);

            int iconX = rect.X + 6;
            EterniaIcons.Draw(spriteBatch, icon, new Vector2(iconX, rect.Y + (rect.Height - EterniaIcons.Cell) / 2));

            DrawCenteredText(
                spriteBatch,
                label,
                new Rectangle(iconX + EterniaIcons.Cell, rect.Y, rect.Right - iconX - EterniaIcons.Cell - 4, rect.Height),
                Color.White,
                textScale);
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

            // A key of night-stone tinted by its accent (the accent still says what it does:
            // red to close, green to spend), lighter under the mouse.
            Color fill =
                enabled
                    ? Color.Lerp(PanelSurfaceAlt, accent, hover ? 0.78f : 0.6f)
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

            // Under the mouse the key is rimmed in the reliquary's gold.
            if (enabled && hover)
            {
                DrawChamferedBorder(spriteBatch, face, Gold, Chamfer - 1, 1);
            }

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

        // A tab of the hub's strip: a small night-stone plate. The open page's tab is lit with
        // the accent, rimmed in gold and set with a gold stone where it meets the page, so the
        // strip reads as part of the reliquary rather than a row of flat boxes.
        public static void DrawTab(
            SpriteBatch spriteBatch,
            Rectangle rect,
            string label,
            Color accent,
            bool active,
            bool hover)
        {
            DrawTabPlate(spriteBatch, rect, accent, active, hover);

            DrawCenteredText(
                spriteBatch,
                label,
                rect,
                active ? TitleText : (hover ? Color.White : MutedText),
                0.6f);
        }

        // A tab of the hub with its icon (2026-12-20): the icon and the name as one group in the
        // middle of the plate, the icon dimmed on a closed tab. A badge (a number over the top
        // right corner) says how many points wait on that page, so they are seen from any page.
        public static void DrawTab(
            SpriteBatch spriteBatch,
            Rectangle rect,
            string label,
            Color accent,
            bool active,
            bool hover,
            EterniaIcons.Icon icon,
            int badge)
        {
            DrawTabPlate(spriteBatch, rect, accent, active, hover);

            const float TextScale = 0.6f;
            const int IconGap = 4;

            Vector2 textSize =
                FontAssets.MouseText.Value.MeasureString(label) * TextScale;

            float groupWidth = EterniaIcons.Cell + IconGap + textSize.X;
            int x = rect.X + (int)((rect.Width - groupWidth) / 2f);

            EterniaIcons.Draw(
                spriteBatch,
                icon,
                new Vector2(x, rect.Y + (rect.Height - EterniaIcons.Cell) / 2),
                1,
                active ? 1f : (hover ? 0.85f : 0.55f));

            DrawText(
                spriteBatch,
                label,
                new Vector2(x + EterniaIcons.Cell + IconGap, rect.Y + (rect.Height - textSize.Y) / 2f + 1f),
                active ? TitleText : (hover ? Color.White : MutedText),
                TextScale);

            if (badge > 0)
            {
                string count = badge > 99 ? "99" : badge.ToString();
                int cx = rect.Right - 8;
                int cy = rect.Y + 2;

                Diamond(spriteBatch, cx, cy, 10, GoldLight, GoldDark);
                Diamond(spriteBatch, cx, cy, 8, new Color(206, 64, 24), new Color(120, 30, 14));
                DrawCenteredText(spriteBatch, count, new Rectangle(cx - 10, cy - 9, 20, 20), Color.White, 0.5f);
            }
        }

        private static void DrawTabPlate(
            SpriteBatch spriteBatch,
            Rectangle rect,
            Color accent,
            bool active,
            bool hover)
        {
            const int Chamfer = 3;

            FillChamfered(spriteBatch, rect, PanelOutline, Chamfer);

            Rectangle face =
                new Rectangle(rect.X + Px, rect.Y + Px, rect.Width - Px * 2, rect.Height - Px * 2);

            Color fill =
                active ? Color.Lerp(PanelSurfaceAlt, accent, 0.45f) :
                hover ? Color.Lerp(PanelSurfaceAlt, accent, 0.2f)
                      : PanelSurface;

            FillChamfered(spriteBatch, face, fill, Chamfer - 1);
            Bevel(spriteBatch, face, PanelHighlight * (active ? 0.9f : 0.5f), PanelShadow, Px);

            DrawChamferedBorder(
                spriteBatch,
                rect,
                active ? Gold : (hover ? Gold * 0.55f : PanelOutline),
                Chamfer,
                active ? Px : 1);

            if (active)
            {
                Diamond(spriteBatch, rect.X + rect.Width / 2, rect.Bottom - 1, 3, GoldLight, GoldDark);
            }
        }

        // A socket for an icon (2026-12-20): a stone set in gold, its heart lit in the accent
        // where you are or have been, dark where you have not got to yet.
        public static void DrawSocket(
            SpriteBatch spriteBatch,
            Point center,
            int radius,
            Color accent,
            bool lit)
        {
            Diamond(spriteBatch, center.X, center.Y, radius + 2, PanelOutline, PanelOutline);
            Diamond(spriteBatch, center.X, center.Y, radius, lit ? GoldLight : Gold * 0.75f, GoldDark);
            Diamond(
                spriteBatch,
                center.X,
                center.Y,
                radius - 3,
                lit ? Color.Lerp(PanelSurfaceAlt, accent, 0.4f) : PanelSurface,
                lit ? Color.Lerp(PanelShadow, accent, 0.25f) : PanelShadow);
        }

        // THE CALL TO ACTION (2026-12-20): a gold key the width of its column, for the one thing a
        // page wants you to do next (spend your points). The owner had missed it as small grey
        // text. An icon, what waits, and on the right where the key takes you. True on a click.
        public static bool DrawGoldButton(
            SpriteBatch spriteBatch,
            Rectangle rect,
            EterniaIcons.Icon icon,
            string label,
            string hint)
        {
            bool hover =
                rect.Contains(Main.MouseScreen.ToPoint());

            if (hover)
            {
                Main.LocalPlayer.mouseInterface = true;
            }

            const int Chamfer = 3;
            bool pressed = hover && Main.mouseLeft;

            FillChamfered(spriteBatch, new Rectangle(rect.X + 2, rect.Y + 3, rect.Width, rect.Height), Color.Black * 0.35f, Chamfer);
            FillChamfered(spriteBatch, rect, PanelOutline, Chamfer);

            Rectangle face =
                new Rectangle(rect.X + Px, rect.Y + Px, rect.Width - Px * 2, rect.Height - Px * 2);

            FillChamfered(spriteBatch, face, Color.Lerp(GoldDark, Gold, hover ? 0.55f : 0.3f), Chamfer - 1);
            Bevel(spriteBatch, face, GoldLight, Color.Lerp(GoldDark, Color.Black, 0.35f), Px, !pressed);
            DrawChamferedBorder(spriteBatch, rect, hover ? GoldLight : PanelOutline, Chamfer, hover ? Px : 1);

            int shift = pressed ? 1 : 0;

            EterniaIcons.Draw(
                spriteBatch,
                icon,
                new Vector2(face.X + 10, face.Y + (face.Height - EterniaIcons.Cell) / 2 + shift));

            Vector2 labelSize = FontAssets.MouseText.Value.MeasureString(label) * 0.72f;
            DrawText(spriteBatch, label, new Vector2(face.X + 42, face.Y + (face.Height - labelSize.Y) / 2f + 2 + shift), TitleText, 0.72f);

            Vector2 hintSize = FontAssets.MouseText.Value.MeasureString(hint) * 0.6f;
            DrawText(spriteBatch, hint, new Vector2(face.Right - 12 - hintSize.X, face.Y + (face.Height - hintSize.Y) / 2f + 2 + shift), hover ? Color.White : GoldLight, 0.6f);

            bool clicked = hover && Main.mouseLeft && Main.mouseLeftRelease;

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

            DrawChamferedBorder(spriteBatch, rect, Gold * 0.7f, Chamfer, 1);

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

            Vector2 anchor = WorldToUI(player.Top) + new Vector2(0f, -52f);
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

            // The trough is rimmed in gold, like everything the reliquary holds.
            DrawChamferedBorder(spriteBatch, rect, Gold * 0.85f, 2, 1);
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
            DrawText(spriteBatch, title, new Vector2(panel.X + 18, panel.Y + 15), TitleText, 0.84f);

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
