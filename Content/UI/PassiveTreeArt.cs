using System;
using System.Collections.Generic;
using Eternia.Content.Passives;
using Eternia.Content.Souls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Eternia.Content.UI
{
    // HOW THE PASSIVE TREE LOOKS (D-073, 2026-12-23; the owner approved the mock with "si hazlo
    // asi"). It was cards joined by straight lines: "lo siento muy basico". Now it is a night sky
    // with the Soul in the middle, every node a stone in its setting, and paths that live.
    //
    // Only drawing: PassiveUI decides what is where, what is owned and what a click does. Every
    // helper takes the canvas's frame (clip) and draws nothing outside it.
    //
    // The settings are one sheet, PassiveTree.png, from tools/gen_passive_tree.js (never by hand,
    // D-028): cells of 112 (56 art pixels at 2x), a column per PassiveTreeLayout.Shape. It is grey:
    // the colours are given here.
    public class PassiveTreeArt : ModSystem
    {
        public enum NodeState
        {
            Locked,
            NoPoints,
            Available,
            Unlocked
        }

        private const int Cell = 112;

        // The sheet's rows, and the loose pieces of the last one.
        private const int OuterHalo = 0, InnerHalo = 1, Face = 2, Rim = 3, Pieces = 4;
        private const int WideMist = 0, MiddleMist = 1, Badge = 3;

        private static readonly Color Night = new Color(13, 11, 25);
        private static readonly Color LockedRim = new Color(92, 82, 124);
        private static readonly Color LockedFace = new Color(36, 31, 56);
        private static readonly Color Ink = new Color(22, 14, 30);

        private static Asset<Texture2D> sheet;
        private static Star[] stars;

        private static readonly Dictionary<string, EterniaIcons.Icon> iconOfNode =
            new Dictionary<string, EterniaIcons.Icon>();

        private static Texture2D Sheet =>
            (sheet ??= ModContent.Request<Texture2D>("ETERNIA/Content/UI/PassiveTree", AssetRequestMode.ImmediateLoad)).Value;

        public override void Unload()
        {
            sheet = null;
            stars = null;
            iconOfNode.Clear();
        }

        // =====================================================
        // WHAT A NODE GIVES, AS AN ICON
        // =====================================================

        // The first of these words found in a node's text names its icon. The part that belongs to
        // its subclass is read first ("... - Archer: your arrows ignore 15 of your prey's
        // defense"): nearly every node opens with the same "+5% damage", which says nothing.
        private static readonly (string Word, EterniaIcons.Icon Icon)[] EffectWords =
        {
            ("this one is fire", EterniaIcons.Icon.Flame), ("this one is water", EterniaIcons.Icon.ManaDrop),
            ("this one is wind", EterniaIcons.Icon.Dash), ("this one is earth", EterniaIcons.Icon.Stone),
            ("fire:", EterniaIcons.Icon.Flame), ("water:", EterniaIcons.Icon.ManaDrop),
            ("wind:", EterniaIcons.Icon.Dash), ("earth:", EterniaIcons.Icon.Stone),
            ("minion slot", EterniaIcons.Icon.Minion), ("sentry slot", EterniaIcons.Icon.Minion),
            ("turret", EterniaIcons.Icon.Minion),
            ("damage reduction", EterniaIcons.Icon.Helmet), ("less damage", EterniaIcons.Icon.Helmet),
            ("plates", EterniaIcons.Icon.Helmet), ("planted", EterniaIcons.Icon.Helmet),
            ("defense", EterniaIcons.Icon.Shield), ("toughness", EterniaIcons.Icon.Shield),
            ("guard ", EterniaIcons.Icon.Shield), ("shield up", EterniaIcons.Icon.Shield),
            ("reflect", EterniaIcons.Icon.Chain), ("retaliation", EterniaIcons.Icon.Chain),
            ("heal", EterniaIcons.Icon.Heart), ("life", EterniaIcons.Icon.Heart),
            ("weak point", EterniaIcons.Icon.Crosshair), ("prey", EterniaIcons.Icon.Crosshair),
            ("crit", EterniaIcons.Icon.Crosshair),
            ("armor pen", EterniaIcons.Icon.Spear), ("pierce", EterniaIcons.Icon.Spear),
            ("ignore", EterniaIcons.Icon.Spear),
            ("whip", EterniaIcons.Icon.Whip),
            ("mana regen", EterniaIcons.Icon.ManaStar), ("mana", EterniaIcons.Icon.ManaDrop),
            ("the well", EterniaIcons.Icon.Infinity),
            ("cools", EterniaIcons.Icon.Flame), ("heat", EterniaIcons.Icon.Flame),
            ("fire for", EterniaIcons.Icon.Flame), ("burn", EterniaIcons.Icon.Flame),
            ("gate", EterniaIcons.Icon.Flame),
            ("farther", EterniaIcons.Icon.Reach), ("wider", EterniaIcons.Icon.Reach),
            ("tiles", EterniaIcons.Icon.Reach), ("radius", EterniaIcons.Icon.Reach),
            ("reach", EterniaIcons.Icon.Reach),
            ("rests", EterniaIcons.Icon.Hourglass), ("longer", EterniaIcons.Icon.Hourglass),
            ("shorter", EterniaIcons.Icon.Hourglass), ("second less", EterniaIcons.Icon.Hourglass),
            ("second more", EterniaIcons.Icon.Hourglass), ("seconds", EterniaIcons.Icon.Hourglass),
            ("window", EterniaIcons.Icon.Hourglass), ("lasts", EterniaIcons.Icon.Hourglass),
            ("ready", EterniaIcons.Icon.Hourglass),
            ("move speed", EterniaIcons.Icon.Boot), ("movement", EterniaIcons.Icon.Boot),
            ("mobility", EterniaIcons.Icon.Boot),
            ("speed", EterniaIcons.Icon.Bolt), ("faster", EterniaIcons.Icon.Bolt),
            ("quicken", EterniaIcons.Icon.Bolt), ("fire rate", EterniaIcons.Icon.Bolt),
            ("knock", EterniaIcons.Icon.Fist),
            ("execution", EterniaIcons.Icon.Skull), ("corruption", EterniaIcons.Icon.Skull),
            ("kill", EterniaIcons.Icon.Skull),
            ("bleed", EterniaIcons.Icon.Blood), ("trail", EterniaIcons.Icon.Blood),
            ("harder", EterniaIcons.Icon.Star), ("stronger", EterniaIcons.Icon.Star),
            ("damage", EterniaIcons.Icon.Star), ("power", EterniaIcons.Icon.Star),
        };

        public static EterniaIcons.Icon IconOf(PassiveNode node)
        {
            if (iconOfNode.TryGetValue(node.Name, out EterniaIcons.Icon known))
            {
                return known;
            }

            // A keystone is its branch at its summit: it wears the branch's own icon.
            EterniaIcons.Icon icon = EterniaIcons.OfAffinity(node.AffinityType);

            if (node.Kind != PassiveKind.Keystone)
            {
                string text = node.Description.ToLowerInvariant();
                int own = text.IndexOf(" - ", StringComparison.Ordinal);

                if (own < 0 || !TryFindIcon(text.Substring(own), ref icon))
                {
                    TryFindIcon(own < 0 ? text : text.Substring(0, own), ref icon);
                }
            }

            iconOfNode[node.Name] = icon;
            return icon;
        }

        private static bool TryFindIcon(string text, ref EterniaIcons.Icon icon)
        {
            int first = int.MaxValue;

            foreach ((string word, EterniaIcons.Icon named) in EffectWords)
            {
                int at = text.IndexOf(word, StringComparison.Ordinal);

                if (at >= 0 && at < first)
                {
                    first = at;
                    icon = named;
                }
            }

            return first != int.MaxValue;
        }

        // =====================================================
        // THE PIECES
        // =====================================================

        internal static void Fill(SpriteBatch spriteBatch, int x, int y, int w, int h, Color color, Rectangle clip)
        {
            Rectangle seen = Rectangle.Intersect(new Rectangle(x, y, w, h), clip);

            if (seen.Width > 0 && seen.Height > 0)
            {
                spriteBatch.Draw(TextureAssets.MagicPixel.Value, seen, color);
            }
        }

        private static void Piece(
            SpriteBatch spriteBatch, int column, int row, Point center, float scale, Color color, Rectangle clip)
        {
            int size = 2 * (int)Math.Round(Cell * scale / 2f);

            EterniaUI.DrawClipped(
                spriteBatch,
                Sheet,
                new Rectangle(center.X - size / 2, center.Y - size / 2, size, size),
                new Rectangle(column * Cell, row * Cell, Cell, Cell),
                color,
                clip);
        }

        // How visible something is by its distance to the frame: names and banners fade over the
        // last pixels instead of being cut through a letter.
        private static float EdgeFade(Rectangle box, Rectangle clip)
        {
            int room = Math.Min(
                Math.Min(box.X - clip.X, clip.Right - box.Right),
                Math.Min(box.Y - clip.Y, clip.Bottom - box.Bottom));

            return MathHelper.Clamp((room + 2) / 14f, 0f, 1f);
        }

        // =====================================================
        // THE SKY
        // =====================================================

        private readonly struct Star
        {
            public Star(int x, int y, int kind, float depth, float phase)
            {
                X = x;
                Y = y;
                Kind = kind;
                Depth = depth;
                Phase = phase;
            }

            public readonly int X, Y, Kind;
            public readonly float Depth, Phase;
        }

        // The night behind the tree. The stars drift a little as the tree is dragged, the far ones
        // less than the near ones, and a few of them breathe slowly.
        public static void DrawSky(SpriteBatch spriteBatch, Rectangle area, float panX, float panY, float time)
        {
            Rectangle frame = area;
            frame.Inflate(2, 2);
            EterniaUI.DrawBorder(spriteBatch, frame, EterniaUI.GoldDark, 2);
            Fill(spriteBatch, area.X, area.Y, area.Width, area.Height, Night, area);

            if (stars == null)
            {
                var random = new Random(7);
                stars = new Star[210];

                for (int i = 0; i < stars.Length; i++)
                {
                    int roll = random.Next(100);
                    int kind = roll > 95 ? 3 : roll > 88 ? 2 : roll > 55 ? 1 : 0;
                    stars[i] = new Star(random.Next(4096), random.Next(4096), kind, 0.08f + kind * 0.06f, (float)random.NextDouble() * 6.28f);
                }
            }

            foreach (Star star in stars)
            {
                int x = area.X + 2 * (int)(Wrap(star.X + panX * star.Depth, area.Width) / 2f);
                int y = area.Y + 2 * (int)(Wrap(star.Y + panY * star.Depth, area.Height) / 2f);

                Color color = star.Kind switch
                {
                    0 => new Color(48, 42, 76),
                    1 => new Color(88, 80, 124),
                    _ => new Color(190, 180, 230) * (0.7f + 0.3f * (float)Math.Sin(time * 0.8f + star.Phase))
                };

                if (star.Kind == 3)
                {
                    Fill(spriteBatch, x - 2, y, 6, 2, color * 0.5f, area);
                    Fill(spriteBatch, x, y - 2, 2, 6, color * 0.5f, area);
                }

                Fill(spriteBatch, x, y, 2, 2, color, area);
            }
        }

        // The sky laid over what is under a few words, so they can be read.
        public static void DrawNight(SpriteBatch spriteBatch, Rectangle rect, float strength, Rectangle clip)
        {
            Fill(spriteBatch, rect.X + 2, rect.Y, rect.Width - 4, rect.Height, Night * strength, clip);
            Fill(spriteBatch, rect.X, rect.Y + 2, 2, rect.Height - 4, Night * strength, clip);
            Fill(spriteBatch, rect.Right - 2, rect.Y + 2, 2, rect.Height - 4, Night * strength, clip);
        }

        private static float Wrap(float value, float size) =>
            ((value % size) + size) % size;

        // A breath of the branch's colour behind a node; laid one over another they make its cloud.
        public static void DrawMist(SpriteBatch spriteBatch, Point center, Color color, bool owned, float zoom, Rectangle clip)
        {
            Color breath = color * (owned ? 0.05f : 0.022f);
            Piece(spriteBatch, WideMist, Pieces, center, zoom * 1.7f, breath, clip);
            Piece(spriteBatch, MiddleMist, Pieces, center, zoom * 1.7f, breath, clip);
        }

        // =====================================================
        // THE CORE
        // =====================================================

        public static void DrawRings(SpriteBatch spriteBatch, Point center, Color accent, float zoom, float time, Rectangle clip)
        {
            DrawRing(spriteBatch, center, 60f * zoom, 84, time * 0.06f, Color.Lerp(accent, Ink, 0.4f), clip);
            DrawRing(spriteBatch, center, 80f * zoom, 48, -time * 0.04f, Color.Lerp(accent, Ink, 0.65f), clip);
        }

        // `squash` lays it down: at 0.2 it is a ring seen on the ground.
        internal static void DrawRing(
            SpriteBatch spriteBatch, Point center, float radius, int dots, float turn, Color color, Rectangle clip, float squash = 1f)
        {
            for (int i = 0; i < dots; i++)
            {
                double angle = turn + i * 2.0 * Math.PI / dots;

                Fill(
                    spriteBatch,
                    center.X + 2 * (int)Math.Round(Math.Cos(angle) * radius / 2.0) - 1,
                    center.Y + 2 * (int)Math.Round(Math.Sin(angle) * radius * squash / 2.0) - 1,
                    2,
                    2,
                    color,
                    clip);
            }
        }

        // The Soul in the middle of its tree; it said "CORE".
        public static void DrawCore(
            SpriteBatch spriteBatch, Point center, SoulId soul, Color accent, float zoom, float time, Rectangle clip)
        {
            const int Column = (int)PassiveTreeLayout.Shape.Core;
            float pulse = 0.5f + 0.5f * (float)Math.Sin(time * 2f);

            Piece(spriteBatch, Column, OuterHalo, center, zoom, accent * (0.10f + 0.08f * pulse), clip);
            Piece(spriteBatch, Column, InnerHalo, center, zoom, accent * (0.18f + 0.10f * pulse), clip);
            Piece(spriteBatch, Column, Face, center, zoom, Color.Lerp(accent, Ink, 0.72f), clip);
            Piece(spriteBatch, Column, Rim, center, zoom, EterniaUI.GoldLight, clip);
            EterniaIcons.DrawClipped(spriteBatch, EterniaIcons.OfSoul(soul), center.ToVector2(), zoom * 2f, 1f, clip);
        }

        // A stone with a number in it instead of an icon: the points that wait to be spent (the heart
        // of the star of stats).
        public static void DrawHeart(
            SpriteBatch spriteBatch, PassiveTreeLayout.Shape shape, Point center, string count, Color accent, float time, Rectangle clip)
        {
            int column = (int)shape;
            float pulse = 0.5f + 0.5f * (float)Math.Sin(time * 3f);

            Piece(spriteBatch, column, OuterHalo, center, 1f, EterniaUI.GoldLight * (0.08f + 0.14f * pulse), clip);
            Piece(spriteBatch, column, InnerHalo, center, 1f, EterniaUI.GoldLight * (0.12f + 0.16f * pulse), clip);
            Piece(spriteBatch, column, Face, center, 1f, Color.Lerp(accent, Ink, 0.72f), clip);
            Piece(spriteBatch, column, Rim, center, 1f, EterniaUI.GoldLight, clip);
            CenterText(spriteBatch, count, center.X, center.Y - (count.Length > 2 ? 9 : 12), EterniaUI.GoldLight, count.Length > 2 ? 0.7f : 0.95f);
        }

        // A cloud of light with nothing in it: what stands in front of it seems to give it off.
        public static void DrawGlow(SpriteBatch spriteBatch, Point center, Color light, float zoom, Rectangle clip)
        {
            Piece(spriteBatch, WideMist, Pieces, center, zoom, light, clip);
            Piece(spriteBatch, MiddleMist, Pieces, center, zoom, light, clip);
        }

        // =====================================================
        // THE PATHS
        // =====================================================

        // How much of something you have, as a path lying down: the part you have glows with a
        // spark at its head, the rest is dim dots.
        public static void DrawVein(SpriteBatch spriteBatch, Rectangle rect, float fraction, Color color)
        {
            int y = rect.Center.Y / 2 * 2;
            int lit = 2 * (int)Math.Round(rect.Width * MathHelper.Clamp(fraction, 0f, 1f) / 2f);

            for (int x = rect.X + lit + 6; x < rect.Right - 1; x += 8)
            {
                Fill(spriteBatch, x, y, 2, 2, new Color(84, 76, 116), rect);
            }

            if (lit <= 0)
            {
                return;
            }

            Fill(spriteBatch, rect.X, y - 2, lit, 6, Color.Lerp(color, Ink, 0.5f), rect);
            Fill(spriteBatch, rect.X, y, lit, 2, Color.Lerp(color, Color.White, 0.35f), rect);
            Fill(spriteBatch, rect.X + lit - 6, y - 4, 8, 10, color * 0.35f, rect);
            Fill(spriteBatch, rect.X + lit - 2, y - 2, 2, 6, Color.White, rect);
        }

        // A path says how far you have got: one you own glows in its branch's colour with a spark
        // running up it, one you could take next is gold dashes walking toward the node, a locked
        // one is dim dots.
        public static void DrawLink(
            SpriteBatch spriteBatch, Point from, Point to, Color color, NodeState state, float zoom, float time, Rectangle clip)
        {
            int dx = to.X - from.X, dy = to.Y - from.Y;
            int steps = Math.Max(Math.Abs(dx), Math.Abs(dy)) / 2;

            if (steps < 1)
            {
                return;
            }

            bool far = zoom < 0.75f;

            if (state == NodeState.Unlocked)
            {
                Color bed = Color.Lerp(color, Ink, 0.45f);
                Color vein = Color.Lerp(color, Color.White, 0.35f);
                int half = far ? 1 : 2;

                for (int k = 0; k <= steps; k++)
                {
                    At(k, out int x, out int y);

                    if (!far && k % 2 == 0)
                    {
                        Fill(spriteBatch, x - 5, y - 5, 10, 10, color * 0.09f, clip);
                    }

                    Fill(spriteBatch, x - 1 - half, y - 1 - half, 2 + half * 2, 2 + half * 2, bed, clip);
                }

                for (int k = 0; k <= steps; k++)
                {
                    At(k, out int x, out int y);
                    Fill(spriteBatch, x - 1, y - 1, 2, 2, vein, clip);
                }

                // The spark: always the same speed, whatever the path's length.
                float run = time * 34f + (from.X * 7 + to.Y * 3) % 97;
                At((int)Wrap(run, steps), out int sx, out int sy);
                Fill(spriteBatch, sx - 3 - half, sy - 3 - half, 6 + half * 2, 6 + half * 2, vein * 0.45f, clip);
                Fill(spriteBatch, sx - half, sy - half, half * 2, half * 2, Color.White, clip);
            }
            else if (state == NodeState.Available || state == NodeState.NoPoints)
            {
                bool ready = state == NodeState.Available;
                float pulse = 0.5f + 0.5f * (float)Math.Sin(time * 3f);
                Color dash = Color.Lerp(EterniaUI.GoldLight, color, 0.35f) * (ready ? 0.65f + 0.35f * pulse : 0.45f);
                int walk = ready ? (int)(time * 10f) : 0;
                int size = far ? 2 : 4;

                for (int k = 0; k <= steps; k++)
                {
                    if (Wrap(k - walk, 7f) < 4f)
                    {
                        At(k, out int x, out int y);
                        Fill(spriteBatch, x - size / 2, y - size / 2, size, size, dash, clip);
                    }
                }
            }
            else
            {
                for (int k = 0; k <= steps; k += far ? 4 : 5)
                {
                    At(k, out int x, out int y);
                    Fill(spriteBatch, x - 1, y - 1, 2, 2, new Color(84, 76, 116), clip);
                }
            }

            void At(int k, out int x, out int y)
            {
                x = from.X + 2 * (int)Math.Round(dx * k / (2.0 * steps));
                y = from.Y + 2 * (int)Math.Round(dy * k / (2.0 * steps));
            }
        }

        // =====================================================
        // THE NODES
        // =====================================================

        // The setting: the shape says how strong the node is, the light says whose it is. Owned is
        // the brightest, then what you can take now (gold, breathing), then what you cannot pay
        // for yet (amber), then the locked.
        public static void DrawSetting(
            SpriteBatch spriteBatch,
            PassiveTreeLayout.Shape shape,
            Point center,
            Color color,
            NodeState state,
            bool hovered,
            float zoom,
            float time,
            Rectangle clip)
        {
            int column = (int)shape;
            bool noble = shape == PassiveTreeLayout.Shape.Master || shape == PassiveTreeLayout.Shape.Keystone;
            float pulse = 0.5f + 0.5f * (float)Math.Sin(time * 3f + center.X * 0.02f);

            Color rim = state switch
            {
                NodeState.Unlocked => noble ? Color.Lerp(EterniaUI.GoldLight, Color.White, 0.25f) : Color.Lerp(color, Color.White, 0.45f),
                NodeState.Available => EterniaUI.GoldLight,
                NodeState.NoPoints => new Color(206, 150, 70),
                _ => noble ? new Color(150, 112, 52) : LockedRim
            };

            Color face = state switch
            {
                NodeState.Unlocked => Color.Lerp(color, Ink, 0.45f),
                NodeState.Available => new Color(84, 64, 82),
                NodeState.NoPoints => new Color(62, 48, 44),
                _ => LockedFace
            };

            if (state == NodeState.Unlocked)
            {
                Piece(spriteBatch, column, OuterHalo, center, zoom, color * 0.16f, clip);
                Piece(spriteBatch, column, InnerHalo, center, zoom, color * 0.30f, clip);
            }
            else if (state == NodeState.Available)
            {
                Piece(spriteBatch, column, OuterHalo, center, zoom, EterniaUI.GoldLight * (0.06f + 0.14f * pulse), clip);
                Piece(spriteBatch, column, InnerHalo, center, zoom, EterniaUI.GoldLight * (0.10f + 0.16f * pulse), clip);
            }

            if (hovered)
            {
                Piece(spriteBatch, column, InnerHalo, center, zoom, Color.White * 0.35f, clip);
                face = Color.Lerp(face, Color.White, 0.12f);
            }

            Piece(spriteBatch, column, Face, center, zoom, face, clip);
            Piece(spriteBatch, column, Rim, center, zoom, rim, clip);
        }

        public static void DrawNodeIcon(
            SpriteBatch spriteBatch, EterniaIcons.Icon icon, PassiveTreeLayout.Shape shape, Point center, NodeState state, float zoom, Rectangle clip)
        {
            float fade = state switch
            {
                NodeState.Locked => 0.42f,
                NodeState.NoPoints => 0.75f,
                _ => 1f
            };

            EterniaIcons.DrawClipped(
                spriteBatch,
                icon,
                center.ToVector2(),
                shape == PassiveTreeLayout.Shape.Keystone ? zoom * 2f : zoom,
                fade,
                clip);
        }

        // What a node still costs, on a gem at its shoulder.
        public static void DrawCost(
            SpriteBatch spriteBatch, int cost, PassiveTreeLayout.Shape shape, Point center, NodeState state, float zoom, float fade, Rectangle clip)
        {
            int shoulder = 2 * (int)Math.Round(
                PassiveTreeLayout.RadiusOf(shape) * zoom * (shape == PassiveTreeLayout.Shape.Keystone ? 0.62f : 0.78f) / 2f);
            Point at = new Point(center.X + shoulder, center.Y - shoulder);
            Rectangle box = new Rectangle(at.X - 12, at.Y - 12, 24, 24);

            fade *= EdgeFade(box, clip);

            if (fade <= 0f)
            {
                return;
            }

            Color gem = state switch
            {
                NodeState.Available => new Color(172, 92, 226),
                NodeState.NoPoints => new Color(150, 84, 50),
                _ => new Color(78, 70, 108)
            };

            Piece(spriteBatch, Badge, Pieces, at, 1.5f, gem * fade, clip);
            CenterText(
                spriteBatch,
                cost.ToString(),
                at.X,
                at.Y - 8,
                (state == NodeState.Locked ? EterniaUI.MutedText : EterniaUI.TitleText) * fade,
                0.6f);
        }

        // A node's name under it, in one line or two.
        public static void DrawName(
            SpriteBatch spriteBatch, string[] lines, int width, int lineHeight, Point center, int radius, NodeState state, float scale, float fade, Rectangle clip)
        {
            Rectangle box = new Rectangle(center.X - width / 2, center.Y + radius + 3, width, lineHeight * lines.Length);

            fade *= EdgeFade(box, clip);

            if (fade <= 0f)
            {
                return;
            }

            // A breath of night behind the words: a path may run under them.
            DrawNight(spriteBatch, new Rectangle(box.X - 2, box.Y, box.Width + 4, box.Height + 2), 0.62f * fade, clip);

            Color color = state switch
            {
                NodeState.Unlocked => Color.White,
                NodeState.Available => EterniaUI.GoldLight,
                NodeState.NoPoints => new Color(222, 178, 118),
                _ => new Color(150, 140, 180)
            };

            for (int i = 0; i < lines.Length; i++)
            {
                CenterText(spriteBatch, lines[i], center.X, box.Y + i * lineHeight, color * fade, scale);
            }
        }

        private static void CenterText(SpriteBatch spriteBatch, string text, int x, int y, Color color, float scale)
        {
            float width = FontAssets.MouseText.Value.MeasureString(text).X * scale;
            EterniaUI.DrawText(spriteBatch, text, new Vector2((int)(x - width / 2f), y), color, scale);
        }

        // =====================================================
        // THE BANNERS, THE FLASH, THE KEYS
        // =====================================================

        // A branch's ribbon on the sky: its icon, its subclass and how much of it is yours. The
        // far view has room for the icon and the count only (name = null).
        public static void DrawBanner(
            SpriteBatch spriteBatch, Rectangle rect, Color color, EterniaIcons.Icon icon, string name, string count, float textScale, float fade, Rectangle clip)
        {
            fade *= EdgeFade(rect, clip);

            if (fade <= 0f)
            {
                return;
            }

            EterniaUI.FillChamfered(spriteBatch, rect, EterniaUI.PanelOutline * fade, 3);
            Rectangle body = rect;
            body.Inflate(-2, -2);
            EterniaUI.FillChamfered(spriteBatch, body, Color.Lerp(color, Ink, 0.4f) * fade, 2);
            body.Inflate(-2, -2);
            spriteBatch.Draw(TextureAssets.MagicPixel.Value, body, Color.Lerp(color, Ink, 0.8f) * fade);

            EterniaIcons.DrawClipped(
                spriteBatch, icon, new Vector2(rect.X + rect.Height / 2 + 2, rect.Center.Y), (rect.Height - 4) / 26f, fade, clip);

            int textX = rect.X + rect.Height + 6;
            int textY = rect.Center.Y - (int)(15f * textScale);

            if (name != null)
            {
                EterniaUI.DrawText(spriteBatch, name, new Vector2(textX, textY), EterniaUI.TitleText * fade, textScale);
            }

            float countWidth = FontAssets.MouseText.Value.MeasureString(count).X * textScale;
            EterniaUI.DrawText(
                spriteBatch, count, new Vector2((int)(rect.Right - 8 - countWidth), textY), EterniaUI.GoldLight * fade, textScale);
        }

        // One flash when a node is learned: its light opens and goes out (progress 0 to 1).
        public static void DrawLearned(
            SpriteBatch spriteBatch, PassiveTreeLayout.Shape shape, Point center, Color color, float progress, float zoom, Rectangle clip)
        {
            float left = 1f - progress;
            float open = 1f - left * left;
            int radius = (int)(PassiveTreeLayout.RadiusOf(shape) * zoom);
            Color light = Color.Lerp(color, Color.White, 0.5f);

            Piece(spriteBatch, (int)shape, OuterHalo, center, zoom * (1f + 0.5f * open), light * (0.55f * left), clip);
            DrawRing(spriteBatch, center, radius + 60f * zoom * open, 64, 0f, light * left, clip);
            DrawRing(spriteBatch, center, radius + 36f * zoom * open, 40, 0.1f, EterniaUI.GoldLight * left, clip);

            for (int i = 0; i < 8; i++)
            {
                double angle = i * Math.PI / 4.0 + 0.39;
                double reach = radius + 74f * zoom * open;
                Point at = new Point(
                    center.X + 2 * (int)Math.Round(Math.Cos(angle) * reach / 2.0),
                    center.Y + 2 * (int)Math.Round(Math.Sin(angle) * reach / 2.0));

                Fill(spriteBatch, at.X - 3, at.Y - 3, 6, 6, EterniaUI.GoldLight * (0.4f * left), clip);
                Fill(spriteBatch, at.X - 1, at.Y - 1, 2, 2, Color.White * left, clip);
            }
        }

        // Two rings of dots turning round the stone you are looking at (the Codex's road).
        public static void DrawChosen(SpriteBatch spriteBatch, Point center, int radius, Color color, float time, Rectangle clip)
        {
            DrawRing(spriteBatch, center, radius + 5f, radius, time * 0.5f, color, clip);
            DrawRing(spriteBatch, center, radius + 9f, radius / 2, -time * 0.35f, color * 0.6f, clip);
        }

        // A small gem on its own (the rarity a boss fell at, on the Codex's road).
        public static void DrawGem(SpriteBatch spriteBatch, Point center, Color color, Rectangle clip)
        {
            Piece(spriteBatch, Badge, Pieces, center, 1f, color, clip);
        }

        // One of the view's three keys: '-' farther, 'o' back to the core, '+' closer.
        public static void DrawViewKey(SpriteBatch spriteBatch, Rectangle rect, char sign, bool hovered, bool enabled)
        {
            EterniaUI.FillChamfered(spriteBatch, rect, EterniaUI.PanelOutline, 3);
            Rectangle body = rect;
            body.Inflate(-1, -1);
            EterniaUI.FillChamfered(spriteBatch, body, enabled ? (hovered ? EterniaUI.GoldLight : EterniaUI.Gold) : EterniaUI.GoldDark, 2);
            body.Inflate(-2, -2);
            spriteBatch.Draw(
                TextureAssets.MagicPixel.Value, body, hovered && enabled ? EterniaUI.PanelSurfaceAlt : EterniaUI.PanelSurface);

            Color ink = enabled ? EterniaUI.TitleText : EterniaUI.MutedText * 0.5f;
            int x = rect.Center.X, y = rect.Center.Y;

            if (sign == 'o')
            {
                Fill(spriteBatch, x - 3, y - 5, 6, 2, ink, rect);
                Fill(spriteBatch, x - 3, y + 3, 6, 2, ink, rect);
                Fill(spriteBatch, x - 5, y - 3, 2, 6, ink, rect);
                Fill(spriteBatch, x + 3, y - 3, 2, 6, ink, rect);
                return;
            }

            Fill(spriteBatch, x - 6, y - 1, 12, 2, ink, rect);

            if (sign == '+')
            {
                Fill(spriteBatch, x - 1, y - 6, 2, 12, ink, rect);
            }
        }
    }
}
