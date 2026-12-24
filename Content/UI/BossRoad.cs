using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.GameContent;
using Terraria.ID;

using Eternia.Content.Passives;
using Eternia.Content.Progression;

namespace Eternia.Content.UI
{
    // THE ROAD OF THE BOSSES (2026-12-23), the left half of the Codex. It was a list of plates, eight
    // to a page of twenty-one, each saying "Pre-Hardmode" or "Hardmode" again. Now it is one road on
    // the Passive Tree's sky, all of it in sight: two rows down to the Wall of Flesh, the gate in the
    // middle, three rows more to the Moon Lord. It needs no scroll and no filters.
    //
    // A stone says how far you have got, with the Tree's own lights (PassiveTreeArt): beaten, it burns
    // in the colour of the highest rarity you beat it at; the next one that raises the level cap
    // breathes in gold; the rest wait in the dark. The bosses of the main road have the big setting.
    public static class BossRoad
    {
        private const int Columns = 4;
        private const float NameScale = 0.62f;

        private static Point[] places = new Point[0];
        private static string[] names = new string[0];
        private static Rectangle placedIn;
        private static int gate;
        private static int pitch;

        // What the page knows of a boss.
        public struct Stone
        {
            public bool Beaten;
            public bool Next;
            public bool Chosen;
            public Color Color;
            public Texture2D Head;
        }

        public static bool NamesFit => pitch >= 74;

        // =====================================================
        // WHERE EVERYTHING GOES
        // =====================================================

        // Row by row, there and back like an ox at the plough, so the road never jumps.
        public static void Place(Rectangle area)
        {
            BossCodexEntry[] entries = BossCodex.Entries;

            if (placedIn == area && places.Length == entries.Length)
            {
                return;
            }

            placedIn = area;
            places = new Point[entries.Length];
            names = new string[entries.Length];
            gate = Array.FindIndex(entries, entry => entry.Id == NPCID.WallofFlesh);

            int before = RowsOf(gate);
            int after = RowsOf(entries.Length - gate - 1);
            int gateHeight = Math.Clamp(area.Height / 5, 60, 92);

            pitch = (area.Height - gateHeight - 6) / (before + after);

            int column = area.Width / Columns;
            int top = area.Y + 4;

            for (int i = 0; i < entries.Length; i++)
            {
                names[i] = NameWithin(ShortName(entries[i]), column - 4);

                if (i == gate)
                {
                    places[i] = Even(area.Center.X - area.Width / 8, top + before * pitch + gateHeight / 2);
                    continue;
                }

                int step = i < gate ? i : i - gate - 1;
                int row = step / Columns;
                int slot = row % 2 == 0 ? step % Columns : Columns - 1 - step % Columns;
                int y = top + (i < gate ? row : before + row) * pitch + (i < gate ? 0 : gateHeight);
                int sway = (int)Math.Round(Math.Sin(i * 1.9) * (NamesFit ? 3 : 2));

                places[i] = Even(
                    area.X + column * slot + column / 2,
                    y + (NamesFit ? PassiveTreeLayout.RadiusOf(PassiveTreeLayout.Shape.Master) + 4 : pitch / 2) + sway);
            }
        }

        private static int RowsOf(int count) => (count + Columns - 1) / Columns;

        // On the art's grid of two pixels.
        private static Point Even(int x, int y) => new Point(x / 2 * 2, y / 2 * 2);

        // "The Eternal  (not yet risen)" is the Eternal on the road.
        public static string ShortName(BossCodexEntry entry)
        {
            int aside = entry.Name.IndexOf('(');
            return aside < 0 ? entry.Name : entry.Name.Substring(0, aside).TrimEnd();
        }

        // One line under its stone. A name wider than its place keeps the word players call it by:
        // the Eater, the Brain, Prime, the Empress, the Cultist.
        private static string NameWithin(string name, int width)
        {
            if (FontAssets.MouseText.Value.MeasureString(name).X * NameScale <= width)
            {
                return name;
            }

            int of = name.IndexOf(" of ", StringComparison.Ordinal);
            return of > 0 ? name.Substring(0, of) : name.Substring(name.LastIndexOf(' ') + 1);
        }

        private static PassiveTreeLayout.Shape ShapeOf(int index) =>
            index == gate ? (NamesFit ? PassiveTreeLayout.Shape.Keystone : PassiveTreeLayout.Shape.Master) :
            BossGuide.OnMainRoad(index) ? PassiveTreeLayout.Shape.Master :
            PassiveTreeLayout.Shape.Strong;

        // The boss under the cursor, or -1.
        public static int Under(Point mouse)
        {
            if (placedIn.Contains(mouse))
            {
                for (int i = 0; i < places.Length; i++)
                {
                    int reach = PassiveTreeLayout.RadiusOf(ShapeOf(i)) + 2;
                    int dx = mouse.X - places[i].X, dy = mouse.Y - places[i].Y;
                    bool onStone = i == gate && NamesFit
                        ? Math.Abs(dx) + Math.Abs(dy) <= reach
                        : dx * dx + dy * dy <= reach * reach;

                    if (onStone)
                    {
                        return i;
                    }
                }
            }

            return -1;
        }

        // =====================================================
        // THE DRAWING
        // =====================================================

        public static void Draw(
            SpriteBatch spriteBatch, Rectangle area, Stone[] stones, int hovered, string before, string after, float time)
        {
            PassiveTreeArt.DrawSky(spriteBatch, area, time * 3f, 0f, time);

            // The green country before the Wall, the red one after it.
            for (int i = 0; i < places.Length; i++)
            {
                PassiveTreeArt.DrawMist(spriteBatch, places[i], i < gate ? PreHardmode : Hardmode, stones[i].Beaten, 0.9f, area);
            }

            for (int i = 1; i < places.Length; i++)
            {
                PassiveTreeArt.DrawLink(
                    spriteBatch,
                    places[i - 1],
                    places[i],
                    stones[i].Color,
                    StateOf(stones[i]),
                    1f,
                    time,
                    area);
            }

            for (int i = 0; i < places.Length; i++)
            {
                DrawStone(spriteBatch, i, stones[i], i == hovered, time, area);
            }

            // The names last: the glow of the row below must not fall on them.
            for (int i = 0; i < places.Length && NamesFit; i++)
            {
                if (i != gate)
                {
                    DrawName(spriteBatch, i, stones[i], i == hovered);
                }
            }

            DrawGateWords(spriteBatch, area, stones[gate], before, after);
        }

        private static readonly Color ChosenRing = new Color(212, 190, 255);

        public static readonly Color PreHardmode = new Color(110, 176, 120);
        public static readonly Color Hardmode = new Color(214, 92, 92);

        private static PassiveTreeArt.NodeState StateOf(Stone stone) =>
            stone.Beaten ? PassiveTreeArt.NodeState.Unlocked :
            stone.Next ? PassiveTreeArt.NodeState.Available :
            PassiveTreeArt.NodeState.Locked;

        private static void DrawStone(SpriteBatch spriteBatch, int index, Stone stone, bool hovered, float time, Rectangle clip)
        {
            Point center = places[index];
            PassiveTreeLayout.Shape shape = ShapeOf(index);
            PassiveTreeArt.NodeState state = StateOf(stone);
            int radius = PassiveTreeLayout.RadiusOf(shape);

            // Gold turns round the next one even while you look at another; the one you look at has
            // the violet of the menu.
            if (stone.Chosen || stone.Next)
            {
                PassiveTreeArt.DrawChosen(spriteBatch, center, radius, stone.Next ? EterniaUI.Gold : ChosenRing, time, clip);
            }

            PassiveTreeArt.DrawSetting(spriteBatch, shape, center, stone.Color, state, hovered || stone.Chosen, 1f, time, clip);

            // Its face, as on the map: whole pixels at its own size, twice that on the gate.
            Texture2D head = stone.Head;
            int scale = shape == PassiveTreeLayout.Shape.Keystone ? 2 : 1;
            Color tint =
                stone.Beaten ? Color.White :
                stone.Next || stone.Chosen || hovered ? new Color(206, 198, 222) :
                new Color(98, 88, 128);

            EterniaUI.DrawClipped(
                spriteBatch,
                head,
                new Rectangle(center.X - head.Width * scale / 2, center.Y - head.Height * scale / 2, head.Width * scale, head.Height * scale),
                head.Bounds,
                tint,
                clip);

            // The rarity it fell at, on a gem at its shoulder.
            if (stone.Beaten)
            {
                int shoulder = 2 * (int)Math.Round(radius * (shape == PassiveTreeLayout.Shape.Keystone ? 0.55f : 0.74f) / 2f);
                PassiveTreeArt.DrawGem(spriteBatch, new Point(center.X + shoulder, center.Y + shoulder), stone.Color, clip);
            }

            }

        private static void DrawName(SpriteBatch spriteBatch, int index, Stone stone, bool hovered)
        {
            string name = names[index];
            int width = (int)(FontAssets.MouseText.Value.MeasureString(name).X * NameScale);
            int x = places[index].X - width / 2;
            int y = places[index].Y + PassiveTreeLayout.RadiusOf(PassiveTreeLayout.Shape.Master) + 1;

            PassiveTreeArt.DrawNight(spriteBatch, new Rectangle(x - 4, y, width + 8, 14), 0.6f, placedIn);
            EterniaUI.DrawText(
                spriteBatch,
                name,
                new Vector2(x, y),
                stone.Next ? EterniaUI.GoldLight :
                stone.Beaten || stone.Chosen || hovered ? Color.White :
                new Color(162, 152, 192),
                NameScale);
        }

        // Beside the gate: how the country behind it stands, its name, and the country ahead.
        private static void DrawGateWords(SpriteBatch spriteBatch, Rectangle area, Stone stone, string before, string after)
        {
            int x = places[gate].X + PassiveTreeLayout.RadiusOf(ShapeOf(gate)) + 14;
            int y = places[gate].Y;
            int width = area.Right - 6 - x;

            Color name =
                stone.Beaten ? Color.White :
                stone.Next ? EterniaUI.GoldLight :
                new Color(170, 160, 200);

            EterniaUI.DrawTrimmedText(spriteBatch, before, new Vector2(x, y - 30), width, PreHardmode, 0.54f);
            EterniaUI.DrawTrimmedText(spriteBatch, "Wall of Flesh", new Vector2(x, y - 11), width, name, 0.74f);
            EterniaUI.DrawTrimmedText(spriteBatch, after, new Vector2(x, y + 14), width, Hardmode, 0.54f);
        }
    }
}
