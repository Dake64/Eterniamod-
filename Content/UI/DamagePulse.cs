using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria.GameContent;

using Eternia.Content.Systems;

namespace Eternia.Content.UI
{
    // THE PULSE OF A FIGHT (D-102): your damage per second, second by second, as a mountain range the
    // meter draws under the rows. Alone, a bar is always full and says nothing; this shows the burst of
    // a skill, the lull while you run, and at the end the whole fight in one picture.
    //
    // It reads the snapshots the meter already receives three times a second (BossDamageMeter): what
    // you had done then and what you have done now. Nothing new travels, nothing is counted twice.
    public class DamagePulse
    {
        // Each reading is the damage of the last second, not of the last third of one: a slow weapon
        // would draw a comb instead of a hill.
        private const int Window = 3;

        // Screen pixels to a column (two art pixels).
        private const int Column = 4;

        private readonly List<float> perSecond = new List<float>();
        private readonly float[] totals = new float[Window + 1];
        private readonly int[] ticks = new int[Window + 1];

        private uint lastReading;

        // The height of the picture, and the height it is settling to.
        private float ceiling;
        private float wanted = 1f;

        public float Peak { get; private set; }

        public void Clear()
        {
            perSecond.Clear();
            Array.Clear(totals, 0, totals.Length);
            Array.Clear(ticks, 0, ticks.Length);
            Peak = 0f;
            ceiling = 0f;
            wanted = 1f;
        }

        // Called every tick; it only reads when a new snapshot is in. True when a new fight began, so
        // that whoever keeps something else about the last one lets go of it too.
        public bool Read(int player)
        {
            ceiling = MathHelper.Lerp(ceiling, wanted, 0.12f);

            if (BossDamageMeter.SnapshotReceivedAt == lastReading)
            {
                return false;
            }

            lastReading = BossDamageMeter.SnapshotReceivedAt;

            float total = BossDamageMeter.Snapshot[player];
            int elapsed = BossDamageMeter.SnapshotElapsedTicks;
            bool fresh = elapsed < ticks[Window] || total < totals[Window];

            if (fresh)
            {
                Clear();
            }

            Array.Copy(totals, 1, totals, 0, Window);
            Array.Copy(ticks, 1, ticks, 0, Window);
            totals[Window] = total;
            ticks[Window] = elapsed;

            float reading = (totals[Window] - totals[0]) * 60f / Math.Max(20, ticks[Window] - ticks[0]);

            // The fight closes with a snapshot of its own, sooner than the others: it adds no second.
            if (!BossDamageMeter.SnapshotFinal)
            {
                perSecond.Add(reading);
                Peak = Math.Max(Peak, reading);
            }

            return fresh;
        }

        // The room its words take, over the hills.
        private const int Words = 17;

        // The last seconds while it goes on (the newest at the right); the whole fight, squeezed into the
        // same room, once it is over.
        public void Draw(SpriteBatch spriteBatch, Rectangle well, Color color, float average, bool whole)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Rectangle dot = new Rectangle(0, 0, 1, 1);

            void Fill(int x, int y, int width, int height, Color c)
            {
                if (width > 0 && height > 0)
                {
                    spriteBatch.Draw(pixel, new Rectangle(x, y, width, height), dot, c);
                }
            }

            EterniaUI.FillChamfered(spriteBatch, well, new Color(12, 10, 22), 2);

            Rectangle inside = new Rectangle(well.X + 2, well.Y + 2, well.Width - 4, well.Height - 4);
            int columns = inside.Width / Column;
            int count = perSecond.Count;
            bool squeezed = whole && count > columns;
            int shown = Math.Min(columns, count);

            // The tallest hill in sight sets the height, and the picture settles to it instead of jumping.
            wanted = 1f;

            for (int i = 0; i < shown; i++)
            {
                wanted = Math.Max(wanted, At(i, shown, squeezed));
            }

            // Its first picture has nothing to settle from.
            ceiling = ceiling < 1f ? wanted : ceiling;

            int room = inside.Height - Words;
            int left = whole ? inside.X : inside.Right - shown * Column;

            // Quarter lines, so that a height can be judged.
            for (int line = 1; line < 4; line++)
            {
                for (int x = inside.X + 2; x < inside.Right - 2; x += 8)
                {
                    Fill(x, inside.Bottom - room * line / 4, 2, 1, EterniaUI.Border * 0.3f);
                }
            }

            Color deep = Color.Lerp(color, new Color(20, 12, 40), 0.62f);
            Color lit = Color.Lerp(color, Color.White, 0.55f);
            int before = -1;

            for (int i = 0; i < shown; i++)
            {
                int height = (int)Math.Round(MathHelper.Clamp(At(i, shown, squeezed) / ceiling, 0f, 1f) * room / 2f) * 2;
                int x = left + i * Column;
                int top = inside.Bottom - height;

                // Dark at the foot, the Soul's colour at the top, in three bands of its own height.
                Fill(x, top, Column, height, deep);
                Fill(x, top, Column, height * 2 / 3, Color.Lerp(deep, color, 0.45f));
                Fill(x, top, Column, height / 3, Color.Lerp(deep, color, 0.8f));

                if (height > 0)
                {
                    Fill(x, top, Column, 2, lit);
                }

                // The ridge is one line: a step up or down is walked, not skipped.
                if (before >= 0 && Math.Abs(before - height) > 2)
                {
                    int high = Math.Max(before, height);
                    Fill(before > height ? x - 2 : x, inside.Bottom - high, 2, Math.Abs(before - height), lit);
                }

                before = height;
            }

            // What you do on average over the fight: a dotted gold line.
            int mean = inside.Bottom - (int)(MathHelper.Clamp(average / ceiling, 0f, 1f) * room);

            for (int x = inside.X; x < inside.Right - 2 && average > 0f; x += 8)
            {
                Fill(x, mean, 4, 1, EterniaUI.GoldLight * 0.8f);
            }

            // Now: a light on the ridge that breathes.
            if (!whole && shown > 0)
            {
                Gauge.Dot(spriteBatch, inside.Right - 3, inside.Bottom - before - 1, Color.Lerp(lit, Color.White, Gauge.Swell(1.1f)), 2);
            }

            EterniaUI.DrawChamferedBorder(spriteBatch, well, EterniaUI.Border * 0.55f, 2, 1);

            EterniaUI.DrawText(spriteBatch, "DAMAGE PER SECOND", new Vector2(well.X + 7, well.Y + 2), EterniaUI.MutedText, 0.52f);

            string peak = $"PEAK {BossDamageMeterUI.Compact(Peak)}";
            float wide = FontAssets.MouseText.Value.MeasureString(peak).X * 0.58f;
            EterniaUI.DrawText(spriteBatch, peak, new Vector2(well.Right - 7 - wide, well.Y + 1), lit, 0.58f);
        }

        // What a column shows: a reading, or the highest of those that fall in it when the whole fight is
        // squeezed in -- an average would flatten the bursts it is there to show.
        private float At(int column, int shown, bool squeezed)
        {
            if (!squeezed)
            {
                return perSecond[perSecond.Count - shown + column];
            }

            int from = column * perSecond.Count / shown;
            int to = Math.Max(from + 1, (column + 1) * perSecond.Count / shown);
            float high = 0f;

            for (int i = from; i < to; i++)
            {
                high = Math.Max(high, perSecond[i]);
            }

            return high;
        }
    }
}
