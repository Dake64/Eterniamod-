using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI;

using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles;
using Eternia.Content.Tech;

namespace Eternia.Content.UI
{
    // What the screen of the one who uses a class skill does as it opens (D-086); the world's side, that
    // everyone sees, is SkillRite's. Under the game's own HUD, half see-through and under half a second
    // long: it must never hide the foe. The one that stays is the Gunslinger's -- the picture narrows while
    // the shot is called -- and it goes the moment you pull the trigger.
    public class RiteScreenUI : ModSystem
    {
        private const int Strip = 8;

        private static RiteKind kind;
        private static int age;
        private static int life;
        private static float value;
        private static float other;
        private static float aiming;

        public static void Fire(RiteKind opened, float withValue, float withOther)
        {
            kind = opened;
            value = withValue;
            other = withOther;
            age = 0;
            life = TicksFor(opened, withOther);
        }

        public static int TicksFor(RiteKind opened, float withOther) => opened switch
        {
            RiteKind.HawkEye => 26,
            RiteKind.DeadEye => 0,                               // it lasts as long as the shot is called
            RiteKind.Discharge => withOther > 0f ? 18 : 0,       // only an OVERLOAD: the rest is every few seconds
            RiteKind.Ascension => 34,
            RiteKind.PrimalForm => 28,
            RiteKind.Assemble => 28,
            _ => 0,                                              // the others' screens are in their own gauges' files
        };

        public override void Unload()
        {
            life = 0;
            aiming = 0f;
        }

        public override void UpdateUI(GameTime gameTime)
        {
            if (age < life)
            {
                age++;
            }

            Player player = Main.LocalPlayer;
            bool called = !Main.gameMenu && player.active && !player.dead &&
                player.TryGetModPlayer(out GunslingerPlayer gunslinger) && gunslinger.IsActiveGunslinger() && gunslinger.CalledTimer > 0;

            aiming = MathHelper.Clamp(aiming + (called ? 0.12f : -0.2f), 0f, 1f);
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            layers.Insert(
                0,
                new LegacyGameInterfaceLayer(
                    "Eternia: Skill Opening",
                    () => EterniaUI.GuardedDraw("Skill Opening", DrawUI),
                    InterfaceScaleType.UI));
        }

        private bool DrawUI()
        {
            if (!EterniaUI.ShouldDrawWorldOverlay(Main.LocalPlayer))
            {
                return true;
            }

            if (aiming > 0f)
            {
                Aim(aiming);
            }

            if (age < life)
            {
                Draw(kind, age / (float)life, value, other);
            }

            return true;
        }

        // t: 0 as it opens, 1 as it goes.
        public static void Draw(RiteKind opened, float t, float withValue, float withOther)
        {
            switch (opened)
            {
                case RiteKind.HawkEye: Lids(t); break;
                case RiteKind.Discharge: Glitch(t); break;
                case RiteKind.Ascension: Heaven(t); break;
                case RiteKind.PrimalForm: Claws(t); break;
                case RiteKind.Assemble: Visor(t, AssembleRules.SuitColor((SuitKind)(int)withValue)); break;
            }
        }

        private static void Box(float x, float y, float wide, float tall, Color color)
        {
            if (wide >= 1f && tall >= 1f)
            {
                Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle((int)x, (int)y, (int)wide, (int)tall), color);
            }
        }

        private static float Ease(float v) => 1f - (float)Math.Pow(1f - MathHelper.Clamp(v, 0f, 1f), 3);

        // Light, or dark, that comes in from the sides of the screen.
        private static void Edges(Color color, float reach)
        {
            const int Steps = 14;

            for (int i = 0; i < Steps; i++)
            {
                // Whole pixels, one against the next: an overlap shows as a line.
                float k = 1f - i / (float)Steps;
                int from = (int)(reach * i / Steps), to = (int)(reach * (i + 1) / Steps);
                Color step = color * (k * k);

                Box(from, 0, to - from, Main.screenHeight, step);
                Box(Main.screenWidth - to, 0, to - from, Main.screenHeight, step);
            }
        }

        // THE HAWK'S EYE: you look out from under its lids as they open.
        private static void Lids(float t)
        {
            float open = 0.16f + 1.5f * Ease(t * 1.1f);
            float dark = 0.62f * (1f - t * t);
            float middleX = Main.screenWidth / 2f, middleY = Main.screenHeight / 2f;

            for (int x = 0; x < Main.screenWidth; x += Strip)
            {
                float u = (x + Strip / 2f - middleX) / (Main.screenWidth * (0.42f + 0.3f * open));
                float room = Math.Max(0f, 1f - u * u);
                float up = middleY * open * (float)Math.Pow(room, 0.7f);
                float down = middleY * open * 0.86f * (float)Math.Pow(room, 0.95f);
                float top = (float)Math.Floor((middleY - up) / 4f) * 4f;
                float bottom = (float)Math.Ceiling((middleY + down) / 4f) * 4f;

                Box(x, 0, Strip, top, new Color(16, 9, 14) * dark);
                Box(x, bottom, Strip, Main.screenHeight - bottom, new Color(16, 9, 14) * dark);

                // Their rims, gold.
                if (room > 0f)
                {
                    Box(x, Math.Max(0f, top), Strip, top > 0f ? 6f : 0f, ArcherHunt.EyeColor * (0.95f * (1f - t)));
                    Box(x, bottom - 6f, Strip, bottom < Main.screenHeight ? 6f : 0f, Color.Gold * (0.8f * (1f - t)));
                }
            }
        }

        // DEAD EYE: the picture narrows, and the day goes the colour of an old photograph.
        private static void Aim(float strength)
        {
            float tall = (float)Math.Round(Main.screenHeight * 0.085f * Ease(strength) / 2f) * 2f;

            Box(0, 0, Main.screenWidth, Main.screenHeight, new Color(150, 92, 34) * (0.12f * strength));
            Box(0, 0, Main.screenWidth, tall, new Color(10, 7, 8) * 0.9f);
            Box(0, Main.screenHeight - tall, Main.screenWidth, tall, new Color(10, 7, 8) * 0.9f);
            Box(0, tall, Main.screenWidth, 2, new Color(255, 205, 70) * (0.7f * strength));
            Box(0, Main.screenHeight - tall - 2, Main.screenWidth, 2, new Color(255, 205, 70) * (0.7f * strength));
            Edges(new Color(20, 10, 6) * (0.5f * strength), Main.screenWidth * 0.16f);
        }

        // AN OVERLOAD: the picture tears at its sides, once.
        private static void Glitch(float t)
        {
            Edges(new Color(255, 96, 30) * (0.42f * (1f - t)), Main.screenWidth * 0.2f);

            int beat = (int)(t * 4f);

            for (int i = 0; i < 22; i++)
            {
                float tall = 2f + 2f * (int)(4f * Gauge.Hash(i * 7 + beat * 31));
                float wide = Main.screenWidth * (0.03f + 0.15f * Gauge.Hash(i * 13 + beat * 17)) * (1f - t);
                float y = (float)Math.Floor(Gauge.Hash(i * 5 + beat * 11) * Main.screenHeight / 2f) * 2f;
                bool left = i % 2 == 0;
                Color color = i % 3 == 0 ? new Color(120, 235, 255) : i % 3 == 1 ? new Color(255, 130, 50) : Color.White;

                Box(left ? 0 : Main.screenWidth - wide, y, wide, tall, color * (0.5f * (1f - t)));
            }
        }

        // THE ASCENSION: light falls down the screen from above.
        private static void Heaven(float t)
        {
            float strength = Math.Min(1f, t * 6f) * (1f - t);
            Color violet = AdvancedSummonerPlayer.AscensionColor;

            Edges(violet * (0.34f * strength), Main.screenWidth * 0.22f);

            const int Steps = 12;
            float reach = Main.screenHeight * 0.42f;

            for (int i = 0; i < Steps; i++)
            {
                int from = (int)(reach * i / Steps), to = (int)(reach * (i + 1) / Steps);
                Box(0, from, Main.screenWidth, to - from, violet * (0.26f * strength * (1f - i / (float)Steps)));
            }

            for (int i = 0; i < 26; i++)
            {
                float x = (float)Math.Floor(Gauge.Hash(i * 19 + 7) * Main.screenWidth / 2f) * 2f;
                float speed = 0.9f + 0.9f * Gauge.Hash(i * 23 + 1);
                float tall = Main.screenHeight * (0.12f + 0.2f * Gauge.Hash(i * 3 + 2));
                float y = -tall + (Main.screenHeight + tall) * Ease(t * speed);

                Box(x, y, 2f, tall, Color.Lerp(violet, Color.White, 0.4f) * (0.5f * strength));
                Box(x - 2f, y + tall * 0.7f, 6f, tall * 0.3f, violet * (0.35f * strength));
            }
        }

        // THE PRIMAL FORM: three claws across the screen, one after another.
        private static void Claws(float t)
        {
            Edges(new Color(190, 20, 16) * (0.4f * (1f - t)), Main.screenWidth * 0.2f);

            float lean = Main.screenWidth * 0.34f;

            for (int claw = 0; claw < 3; claw++)
            {
                float drawn = Ease((t - claw * 0.09f) / 0.26f);
                float fade = 1f - MathHelper.Clamp((t - 0.42f) / 0.58f, 0f, 1f);

                if (drawn <= 0f)
                {
                    continue;
                }

                float from = Main.screenWidth * (0.5f + 0.17f * claw);
                float widest = Main.screenWidth * (claw == 1 ? 0.017f : 0.012f);
                int bottom = (int)(Main.screenHeight * (0.1f + 0.8f * drawn));

                for (int y = (int)(Main.screenHeight * 0.1f); y < bottom; y += 4)
                {
                    float u = (y / (float)Main.screenHeight - 0.1f) / 0.8f;
                    float half = widest * (float)Math.Pow(Math.Sin(Math.PI * MathHelper.Clamp(u, 0f, 1f)), 0.7f) * (0.75f + 0.25f * fade);
                    float x = from - lean * u + 40f * (float)Math.Sin(u * Math.PI);

                    x = (float)Math.Floor(x / 4f) * 4f;
                    Box(x - half - 6f, y, half * 2f + 12f, 4f, new Color(120, 8, 14) * (0.55f * fade));
                    Box(x - half, y, half * 2f, 4f, new Color(255, 84, 26) * (0.8f * fade));
                    Box(x - half * 0.45f, y, half * 0.9f, 4f, new Color(255, 236, 190) * fade);
                }
            }
        }

        // ASSEMBLE: a visor comes down over your eyes and reads the field once.
        private static void Visor(float t, Color tone)
        {
            float fade = Math.Min(1f, t * 8f) * (1f - t);
            float inset = 26f + 70f * (1f - Ease(t * 1.8f));
            float arm = Main.screenHeight * 0.13f;

            for (int corner = 0; corner < 4; corner++)
            {
                bool right = corner % 2 == 1, low = corner >= 2;
                float x = right ? Main.screenWidth - inset : inset;
                float y = low ? Main.screenHeight - inset : inset;

                Box(right ? x - arm : x, y, arm, 4f, tone * fade);
                Box(x, low ? y - arm : y, 4f, arm + (low ? 4f : 0f), tone * fade);
            }

            float line = Main.screenHeight * Ease(t * 1.15f);

            Box(0, line, Main.screenWidth, 2f, Color.Lerp(tone, Color.White, 0.5f) * (0.8f * fade));

            for (int i = 1; i < 12; i++)
            {
                Box(0, line - i * 10f, Main.screenWidth, 10f, tone * (0.11f * fade * (1f - i / 12f)));
            }

            // Its net, thin, only where it has read.
            for (int x = Main.screenWidth / 2 % 64; x < Main.screenWidth; x += 64)
            {
                Box(x, Math.Max(0f, line - 200f), 2f, Math.Min(200f, line), tone * (0.14f * fade));
            }
        }
    }
}
