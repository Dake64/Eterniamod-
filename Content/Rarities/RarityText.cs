using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Graphics;

namespace Eternia.Content.Rarities
{
    // THE NAME OF A RARITY, letter by letter, each moving the way its rarity moves (D-081):
    //   Uncommon a glint passes over it; Rare a wave of light runs along it; Super Rare is gold
    //   that catches the light; Legendary burns from below; Mythic floats; Ancient leaves an echo;
    //   Nightmare trembles, and now and then a letter goes dark.
    // The plate over a head, the tooltip of a weapon and the screen of a rare boss all call this.
    public static class RarityText
    {
        // Each letter's place in its word, measured once for each word and font.
        private static readonly Dictionary<(DynamicSpriteFont, string), float[]> Places = new Dictionary<(DynamicSpriteFont, string), float[]>();
        private static readonly string[] Letters = new string[256];

        private static readonly Vector2[] Border =
        {
            new Vector2(-1f, 0f), new Vector2(1f, 0f), new Vector2(0f, -1f), new Vector2(0f, 1f),
        };

        private static float[] PlacesOf(DynamicSpriteFont font, string text)
        {
            if (!Places.TryGetValue((font, text), out float[] places))
            {
                if (Places.Count > 200)
                {
                    Places.Clear();
                }

                places = new float[text.Length + 1];

                for (int i = 1; i <= text.Length; i++)
                {
                    places[i] = font.MeasureString(text.Substring(0, i)).X;
                }

                Places[(font, text)] = places;
            }

            return places;
        }

        private static string Letter(char c)
        {
            return c < Letters.Length ? Letters[c] ??= c.ToString() : c.ToString();
        }

        public static float Width(DynamicSpriteFont font, string text, float scale)
        {
            return PlacesOf(font, text)[text.Length] * scale;
        }

        // `arrive` 0..1: how much of the word is there; each rarity brings its letters its own way.
        public static void Draw(SpriteBatch spriteBatch, DynamicSpriteFont font, string text, Vector2 topLeft, float scale,
            int tier, float opacity, float time, float arrive = 1f, float border = 2f)
        {
            RarityLook look = RarityLook.Of(tier);
            float[] places = PlacesOf(font, text);
            float middle = (text.Length - 1) / 2f;

            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 0; i < text.Length; i++)
                {
                    if (text[i] == ' ')
                    {
                        continue;
                    }

                    // Mythic and Nightmare open from the middle; the others are written left to right.
                    float turn = tier == RarityLook.Mythic || tier == RarityLook.Nightmare
                        ? Math.Abs(i - middle) / Math.Max(1f, middle)
                        : i / (float)Math.Max(1, text.Length - 1);
                    float here = arrive >= 1f ? 1f : MathHelper.Clamp((arrive * 1.6f - turn * 0.6f) / 1f, 0f, 1f);

                    if (here <= 0f)
                    {
                        continue;
                    }

                    float ease = 1f - (1f - here) * (1f - here);
                    Color color = look.Main;
                    Color shade = look.Deep;
                    Vector2 off = Vector2.Zero;
                    float seen = ease;
                    float place = places[i] * scale;

                    switch (tier)
                    {
                        case RarityLook.Uncommon:
                        {
                            float sweep = time * 0.35f % 1f * 2.6f - 0.4f;
                            color = Color.Lerp(look.Main, Color.White, Near(turn, sweep, 0.18f));
                            break;
                        }

                        case RarityLook.Rare:
                        {
                            float wave = 0.5f + 0.5f * (float)Math.Sin(time * 4.2f - i * 0.75f);
                            color = Color.Lerp(look.Main, look.Light, wave * wave);
                            off.Y = (1f - ease) * 26f * scale;
                            break;
                        }

                        case RarityLook.SuperRare:
                        {
                            float sweep = time * 0.55f % 1f * 2f - 0.5f;
                            color = Color.Lerp(Color.Lerp(look.Dark, look.Main, 0.72f), look.Main, 0.5f + 0.5f * (float)Math.Sin(time * 3f + i));
                            color = Color.Lerp(color, look.Light, Near(turn, sweep, 0.22f));
                            off.Y = (1f - ease) * -22f * scale;
                            break;
                        }

                        case RarityLook.Legendary:
                        {
                            // The flame passes through the letter: yellow at its height, red at its low.
                            float heat = RarityPaint.Fire(place + 40f, time * 0.9f, 3) / 1.65f;
                            color = Color.Lerp(look.Main, look.Light, MathHelper.Clamp(heat * 1.5f, 0f, 1f));
                            color = Color.Lerp(Color.White, color, ease);
                            off.Y = -RarityPaint.Grid(heat * 3f * scale);
                            break;
                        }

                        case RarityLook.Mythic:
                        {
                            float sway = (float)Math.Sin(time * 2.4f + i * 0.7f);
                            color = Color.Lerp(look.Main, look.Light, 0.35f + 0.35f * sway);
                            off.Y = sway * 2.2f * scale;
                            off += new Vector2((i - middle) * 9f, 0f) * (1f - ease) * scale;
                            break;
                        }

                        case RarityLook.Ancient:
                        {
                            float beat = Near(turn, time * 0.4f % 1f * 1.6f - 0.3f, 0.2f);
                            color = Color.Lerp(look.Main, look.Light, 0.25f + 0.75f * beat);
                            color = Color.Lerp(look.Dark, color, ease);
                            break;
                        }

                        case RarityLook.Nightmare:
                        {
                            int beat = (int)(time * 14f);
                            off = new Vector2(RarityPaint.Hash(beat * 31 + i, 5) - 0.5f, RarityPaint.Hash(beat * 17 + i, 9) - 0.5f) *
                                (2.6f + 24f * (1f - ease)) * scale;
                            bool gone = RarityPaint.Hash((int)(time * 2.2f) * 13 + i, 21) > 0.9f;
                            color = gone ? look.Dark : Color.Lerp(look.Main, look.Light, RarityPaint.Hash(beat * 7 + i, 2) * 0.3f);
                            break;
                        }
                    }

                    string letter = Letter(text[i]);
                    Vector2 at = topLeft + new Vector2(place, 0f) + off;

                    if (pass == 0)
                    {
                        if (tier == RarityLook.Ancient && arrive >= 1f)
                        {
                            // The echo: where the letter was a moment ago.
                            float lag = (float)Math.Sin(time * 1.3f) * 5f * scale;
                            Put(spriteBatch, font, letter, at + new Vector2(lag, 0f), look.Dark * (0.7f * opacity), scale);
                        }

                        for (int b = 0; b < Border.Length; b++)
                        {
                            Put(spriteBatch, font, letter, at + Border[b] * border, shade * (seen * opacity), scale);
                        }
                    }
                    else
                    {
                        Put(spriteBatch, font, letter, at, color * (seen * opacity), scale);
                    }
                }
            }
        }

        private static float Near(float at, float where, float width)
        {
            return MathHelper.Clamp(1f - Math.Abs(at - where) / width, 0f, 1f);
        }

        private static void Put(SpriteBatch spriteBatch, DynamicSpriteFont font, string letter, Vector2 at, Color color, float scale)
        {
            spriteBatch.DrawString(font, letter, at, color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
        }
    }
}
