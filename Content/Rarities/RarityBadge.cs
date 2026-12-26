using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Graphics;

using Terraria.GameContent;

namespace Eternia.Content.Rarities
{
    // The plate over a head: the emblem of its rarity, the rarity's name moving its own way, and
    // the level (D-081). It used to be the word in eight blurred copies on a black box.
    public static class RarityBadge
    {
        private const float Height = 22f;

        private static readonly string[] Levels = new string[256];

        // Levels are drawn for every enemy on the screen, every frame: each text is made once.
        public static string LevelText(int level)
        {
            return level >= 0 && level < Levels.Length ? Levels[level] ??= "Lv." + level : "Lv." + level;
        }

        // `foot`: the middle of the plate's lower edge, on the screen.
        public static void Draw(SpriteBatch spriteBatch, Vector2 foot, string name, int tier, int level, float time, float opacity)
        {
            RarityLook look = RarityLook.Of(tier);
            DynamicSpriteFont font = FontAssets.MouseText.Value;
            float scale = 0.78f + tier * 0.022f;
            const float LevelScale = 0.7f;
            string levelText = LevelText(level);

            float word = RarityText.Width(font, name, scale);
            float number = RarityText.Width(font, levelText, LevelScale);
            float mark = tier >= RarityLook.Uncommon ? RarityArt.MarkSize : 6f;
            float width = RarityPaint.Grid(mark + word + number + 22f);
            var at = new Vector2((float)Math.Round(foot.X - width / 2f), (float)Math.Round(foot.Y - Height));

            if (tier == RarityLook.Legendary)
            {
                // It is a hot plate: low flames along its top.
                for (float x = 2f; x < width - 2f; x += 2f)
                {
                    float ends = MathHelper.Clamp(Math.Min(x, width - x) / 16f, 0f, 1f);
                    RarityPaint.Tongue(spriteBatch, at.X + x, at.Y + 2f, 15f * ends * RarityPaint.Fire(x * 1.6f, time, 5), 2f, 0f,
                        look.Main, look.Main, look.Dark, look.Dark, 0.9f * opacity);
                }
            }

            // The plate, its corners cut by one art pixel; the high rarities end it in a point.
            Color plate = look.Deep * (0.78f * opacity);
            RarityPaint.Block(spriteBatch, at.X + 2f, at.Y, width - 4f, 2f, look.Dark * (0.9f * opacity));
            RarityPaint.Block(spriteBatch, at.X, at.Y + 2f, width, Height - 4f, plate);
            RarityPaint.Block(spriteBatch, at.X + 2f, at.Y + Height - 2f, width - 4f, 2f, look.Main * opacity);

            if (tier >= RarityLook.SuperRare)
            {
                for (int k = 0; k < 4; k++)
                {
                    float h = Height - 6f - k * 4f;
                    Color c = Color.Lerp(look.Dark, look.Main, k / 3f) * opacity;
                    RarityPaint.Block(spriteBatch, at.X - 2f - k * 2f, at.Y + (Height - h) / 2f, 2f, h, c);
                    RarityPaint.Block(spriteBatch, at.X + width + k * 2f, at.Y + (Height - h) / 2f, 2f, h, c);
                }
            }

            // A light runs along its lower edge, sooner the rarer.
            if (tier >= RarityLook.Rare)
            {
                float run = time * (0.22f + tier * 0.03f) % 1f * (width + 60f) - 30f;

                for (float x = -20f; x <= 20f; x += 2f)
                {
                    float px = RarityPaint.Grid(run + x);

                    if (px >= 2f && px < width - 2f)
                    {
                        RarityPaint.Block(spriteBatch, at.X + px, at.Y + Height - 2f, 2f, 2f, look.Light * ((1f - Math.Abs(x) / 22f) * opacity));
                    }
                }
            }

            RarityArt.DrawMark(spriteBatch, tier, at + new Vector2(1f, -1f), opacity);

            // MouseText stands 28 pixels tall with its letters in the middle.
            float middle = at.Y + Height / 2f;
            RarityText.Draw(spriteBatch, font, name, new Vector2(at.X + mark + 5f, (float)Math.Round(middle - 13f * scale)), scale, tier, opacity, time, 1f, 1.5f);

            var levelAt = new Vector2(at.X + mark + word + 13f, (float)Math.Round(middle - 13f * LevelScale));
            Color ink = new Color(12, 10, 18) * opacity;
            spriteBatch.DrawString(font, levelText, levelAt + new Vector2(1f, 1f), ink, 0f, Vector2.Zero, LevelScale, SpriteEffects.None, 0f);
            spriteBatch.DrawString(font, levelText, levelAt, new Color(236, 236, 242) * opacity, 0f, Vector2.Zero, LevelScale, SpriteEffects.None, 0f);
        }
    }
}
