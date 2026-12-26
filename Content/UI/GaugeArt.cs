using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Content;

using Terraria;
using Terraria.ModLoader;

namespace Eternia.Content.UI
{
    // The drawn sheets of the subclasses' gauges (D-086, tools/gen_gauges.js): cells of one size side by
    // side, a ring of one art pixel left free round every drawing. The last cell of a sheet's first row
    // is its halo -- its outline, in white, for the code to tint and to pulse.
    // tests/SubclassGaugeSourceSmokeTest.ps1 compares these sizes with the pictures.
    public sealed class GaugeArt
    {
        // Screen pixels per art pixel (D-028).
        public const int Pixel = 2;

        public static readonly GaugeArt HawkEye = new GaugeArt("HawkEye", 27, 19, 7);
        public static readonly GaugeArt Cylinder = new GaugeArt("Cylinder", 25, 25, 4);
        public static readonly GaugeArt Cell = new GaugeArt("Cell", 15, 31, 2);
        public static readonly GaugeArt Crown = new GaugeArt("Crown", 27, 21, 3);
        public static readonly GaugeArt Paw = new GaugeArt("Paw", 27, 29, 3);
        public static readonly GaugeArt Gear = new GaugeArt("Gear", 27, 27, 9);
        public static readonly GaugeArt Fist = new GaugeArt("Fist", 23, 23, 2);
        public static readonly GaugeArt Element = new GaugeArt("Element", 25, 25, 2);
        public static readonly GaugeArt Shield = new GaugeArt("Shield", 25, 29, 3);
        public static readonly GaugeArt Drop = new GaugeArt("Drop", 21, 31, 3);
        public static readonly GaugeArt Flask = new GaugeArt("Flask", 29, 31, 6);

        private readonly string name;
        private readonly int haloColumn;
        private Asset<Texture2D> sheet;

        // One cell, in art pixels.
        public int Wide { get; }
        public int Tall { get; }

        private GaugeArt(string name, int wide, int tall, int haloColumn)
        {
            this.name = name;
            this.haloColumn = haloColumn;
            Wide = wide;
            Tall = tall;
        }

        private Texture2D Sheet =>
            (sheet ??= ModContent.Request<Texture2D>("ETERNIA/Content/UI/Gauges/" + name, AssetRequestMode.ImmediateLoad)).Value;

        // A cell with its corner at a point of the interface.
        public void Draw(SpriteBatch spriteBatch, Point at, int column, int row, Color color) =>
            DrawRows(spriteBatch, at, column, row, 0, Tall, color);

        // Only some of its art rows, where they belong: a thing filled up to a height.
        public void DrawRows(SpriteBatch spriteBatch, Point at, int column, int row, int from, int rows, Color color)
        {
            from = System.Math.Clamp(from, 0, Tall);
            rows = System.Math.Min(rows, Tall - from);

            DrawPart(spriteBatch, at, column, row, new Rectangle(0, from, Wide, rows), color);
        }

        // A piece of a cell, in its art pixels, where it belongs.
        private void DrawPart(SpriteBatch spriteBatch, Point at, int column, int row, Rectangle part, Color color)
        {
            if (Main.dedServ || part.Width <= 0 || part.Height <= 0)
            {
                return;
            }

            spriteBatch.Draw(
                Sheet,
                new Rectangle(at.X + part.X * Pixel, at.Y + part.Y * Pixel, part.Width * Pixel, part.Height * Pixel),
                new Rectangle((column * Wide + part.X) * Pixel, (row * Tall + part.Y) * Pixel, part.Width * Pixel, part.Height * Pixel),
                color);
        }

        // A liquid: the cell that is full of it, poured up to a level between two of its rows (0 to 1),
        // its surface rolling and lit.
        public void Pour(SpriteBatch spriteBatch, Point at, int column, int top, int bottom, float level, Color color, float roll = 0.9f)
        {
            if (level <= 0.005f)
            {
                return;
            }

            // Still when it is nearly empty or full to the top.
            roll *= System.Math.Min(1f, 6f * System.Math.Min(level, 1f - level));

            for (int x = 0; x < Wide; x++)
            {
                float height = level * (bottom - top + 1) + roll * (float)System.Math.Sin(Gauge.Time * 2.6f + x * 0.62f);
                int surface = System.Math.Clamp(bottom + 1 - (int)System.Math.Round(height), top, bottom);

                DrawPart(spriteBatch, at, column, 0, new Rectangle(x, surface, 1, bottom + 1 - surface), color);
                DrawPart(spriteBatch, at, column, 0, new Rectangle(x, surface, 1, 1), new Color(110, 110, 110, 0));
            }
        }

        public void DrawHalo(SpriteBatch spriteBatch, Point at, int row, Color color) =>
            Draw(spriteBatch, at, haloColumn, row, color);
    }
}
