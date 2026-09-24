using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.CameraModifiers;
using Terraria.ModLoader;
using Terraria.UI;

using Eternia.Content.Passives;
using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.UI
{
    // The Elementalist's readout over the player, and what the screen does at an Ultimate.
    //
    //   THE READOUT  the five elements as five gems of art pixels in a row, the active one larger
    //                and lit, the others dim -- the cycle the mode key walks, left to right;
    //                over them the active element and its mastery ("FIRE  Lv.3"), under them the
    //                CHARGE filling in that element's colour and what the element is doing to
    //                your spells right now; above it all, ULTIMATE READY or the swap's SURGE. It
    //                replaces the 238-pixel panel ElementalistUI drew at the top of the screen.
    //   THE ULTIMATE a wash of the element's colour, a camera crack that grows with the tier, and
    //                the Ultimate's name over the player with the mastery it was cast at. The
    //                keystone's CATACLYSM walks the wash through all five colours, rings its name
    //                with them, and cracks the camera harder.
    //
    // Nothing prints a key: players rebind, and a printed key goes stale.
    public class ElementalAttunementUI : ModSystem
    {
        private const int ArtPixel = 2;
        private const int GemHalf = 2;         // a small gem: five art pixels across
        private const int ActiveGemHalf = 3;   // the active one: seven
        private const int GemSpacing = 18;
        private const int ChargeWidth = 84;

        // The screen effect running.
        private static int remainingTicks;
        private static int totalTicks;
        private static int openedTier;
        private static int openedElement;
        private static int openedLevel;
        private static bool openedCataclysm;

        public const int UltimateTicks = 40;

        public static void FireUltimate(int element, int tier, int level, bool cataclysm, Vector2 at)
        {
            openedElement = element;
            openedTier = tier;
            openedLevel = level;
            openedCataclysm = cataclysm;
            totalTicks = UltimateTicks;
            remainingTicks = totalTicks;

            if (Main.dedServ)
            {
                return;
            }

            float strength = (tier >= MechanicTier.Perfected ? 10f : tier >= MechanicTier.Deepened ? 7f : 5f)
                + (cataclysm ? 3f : 0f);

            Main.instance.CameraModifiers.Add(
                new PunchCameraModifier(at, Main.rand.NextVector2Unit(), strength, 6f, 16, 1200f, "EterniaElementalUltimate"));
        }

        public override void Unload()
        {
            remainingTicks = 0;
        }

        public override void UpdateUI(GameTime gameTime)
        {
            if (remainingTicks > 0)
            {
                remainingTicks--;
            }
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text"));

            if (index != -1)
            {
                layers.Insert(
                    index,
                    new LegacyGameInterfaceLayer(
                        "Eternia: Elemental Attunement",
                        () => EterniaUI.GuardedDraw("Elemental Attunement", DrawLayer),
                        InterfaceScaleType.UI));
            }
        }

        private bool DrawLayer()
        {
            Player player = Main.LocalPlayer;

            if (!EterniaUI.ShouldDrawWorldOverlay(player))
            {
                return true;
            }

            DrawReadout(Main.spriteBatch, player);
            DrawScreen(Main.spriteBatch, player);

            return true;
        }

        // What the active element is doing to your spells, in a line.
        private static string EffectLine(int element)
        {
            return element switch
            {
                ElementalAttunement.Fire => "+12% MAGIC  BURNS",
                ElementalAttunement.Ice => "FROSTBURN  CHILLS",
                ElementalAttunement.Lightning => "ARCS TO THE NEXT FOE",
                ElementalAttunement.Wind => "-15% MANA  +15% CAST  PIERCE",
                _ => "+12 DEF  ROCK BURSTS",
            };
        }

        // =================================================
        // THE READOUT
        // =================================================

        private static void DrawReadout(SpriteBatch spriteBatch, Player player)
        {
            var ele = player.GetModPlayer<ElementalistPlayer>();

            if (!ele.IsActiveElementalist())
            {
                return;
            }

            bool holdingMagic = player.HeldItem != null && player.HeldItem.DamageType.CountsAsClass(DamageClass.Magic);

            if (!holdingMagic && ele.ElementCharge <= 0f && ele.SurgeTimer <= 0)
            {
                return;
            }

            var skill = player.GetModPlayer<SkillPlayer>();
            int element = ele.CurrentElement;
            Color color = ElementalAttunement.ColorOf(element);
            float pulse = 0.5f + 0.5f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 6f);

            Vector2 anchor = player.MountedCenter - Main.screenPosition;
            anchor.Y -= 126f;
            anchor = EterniaUI.ClampWorldAnchored(anchor, -110, 0, 220, 90);

            int x = (int)anchor.X;
            int top = (int)anchor.Y;

            // --- The tag ------------------------------------------------------------------------
            if (ele.ChargeFull && skill.CanUseSkill())
            {
                EterniaUI.DrawPill(
                    spriteBatch,
                    new Rectangle(x - 58, top, 116, 18),
                    "ULTIMATE READY",
                    Color.Lerp(color, Color.White, 0.45f * pulse),
                    0.42f);
            }
            else if (ele.SurgeTimer > 0)
            {
                EterniaUI.DrawCenteredText(
                    spriteBatch,
                    $"SURGE {ele.SurgeTimer / 60f:0.0} s",
                    new Rectangle(x - 110, top + 2, 220, 16),
                    Color.Lerp(Color.White, color, 0.4f),
                    0.42f);
            }

            // --- The element and its mastery ------------------------------------------------
            EterniaUI.DrawCenteredText(
                spriteBatch,
                $"{ElementalAttunement.Names[element].ToUpperInvariant()}  Lv.{ele.LevelOf(element)}",
                new Rectangle(x - 110, top + 20, 220, 14),
                color,
                0.5f);

            // --- The five gems ------------------------------------------------------------------
            int gemsY = top + 44;

            for (int i = 0; i < 5; i++)
            {
                int cx = x + (i - 2) * GemSpacing;
                bool active = i == element;
                Color gem = ElementalAttunement.ColorOf(i);

                DrawGem(spriteBatch, cx, gemsY, active ? ActiveGemHalf : GemHalf, active ? gem : gem * 0.35f, active);
            }

            // --- The charge ---------------------------------------------------------------------
            int barY = gemsY + (ActiveGemHalf + 2) * ArtPixel + 4;
            float fraction = MathHelper.Clamp(ele.ElementCharge / ElementalistPlayer.MaxElementCharge, 0f, 1f);
            Color barColor = ele.ChargeFull ? Color.Lerp(color, Color.White, 0.4f * pulse) : color;

            DrawBar(spriteBatch, x - ChargeWidth / 2, barY, ChargeWidth, fraction, barColor);

            // --- What the element is doing -------------------------------------------------
            EterniaUI.DrawCenteredText(
                spriteBatch,
                EffectLine(element),
                new Rectangle(x - 110, barY + 3 * ArtPixel + 4, 220, 14),
                EterniaUI.MutedText * 0.9f,
                0.42f);
        }

        // A gem: a diamond of art pixels, a stroke around it in the panel outline so it reads over
        // any background, a lighter top-left facet on the active one.
        private static void DrawGem(SpriteBatch spriteBatch, int cx, int cy, int half, Color color, bool lit)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;

            DrawDiamond(spriteBatch, pixel, cx, cy, half + 1, EterniaUI.PanelOutline * 0.9f);
            DrawDiamond(spriteBatch, pixel, cx, cy, half, color);

            if (lit)
            {
                spriteBatch.Draw(pixel, new Rectangle(cx - ArtPixel, cy - ArtPixel * (half - 1), ArtPixel, ArtPixel), Color.Lerp(color, Color.White, 0.6f));
            }
        }

        private static void DrawDiamond(SpriteBatch spriteBatch, Texture2D pixel, int cx, int cy, int half, Color color)
        {
            for (int dy = -half; dy <= half; dy++)
            {
                int w = half - System.Math.Abs(dy);

                spriteBatch.Draw(
                    pixel,
                    new Rectangle(cx - w * ArtPixel - ArtPixel / 2, cy + dy * ArtPixel - ArtPixel / 2, (2 * w + 1) * ArtPixel, ArtPixel),
                    color);
            }
        }

        // The charge: a bar three art pixels tall, filling from the left.
        private static void DrawBar(SpriteBatch spriteBatch, int x, int y, int width, float fraction, Color color)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            int height = 3 * ArtPixel;

            spriteBatch.Draw(pixel, new Rectangle(x - ArtPixel, y - ArtPixel, width + 2 * ArtPixel, height + 2 * ArtPixel), EterniaUI.PanelOutline * 0.9f);
            spriteBatch.Draw(pixel, new Rectangle(x, y, width, height), EterniaUI.PanelShadow * 0.85f);

            int filled = (int)(width * fraction) / ArtPixel * ArtPixel;

            if (filled > 0)
            {
                spriteBatch.Draw(pixel, new Rectangle(x, y, filled, height), color);
                spriteBatch.Draw(pixel, new Rectangle(x, y, filled, ArtPixel), Color.Lerp(color, Color.White, 0.35f));
            }
        }

        // =================================================
        // THE SCREEN: the Ultimate
        // =================================================

        private static void DrawScreen(SpriteBatch spriteBatch, Player player)
        {
            if (remainingTicks <= 0)
            {
                return;
            }

            Texture2D pixel = TextureAssets.MagicPixel.Value;

            float life = remainingTicks / (float)totalTicks;      // 1 at the start, 0 at the end
            float elapsed = 1f - life;

            // CATACLYSM's wash walks through all five colours, smoothly (never a strobe).
            Color color = openedCataclysm ? CataclysmColor(elapsed) : ElementalAttunement.ColorOf(openedElement);

            float wash = openedTier >= MechanicTier.Perfected ? 0.22f : openedTier >= MechanicTier.Deepened ? 0.17f : 0.13f;

            spriteBatch.Draw(
                pixel,
                new Rectangle(0, 0, Main.screenWidth, Main.screenHeight),
                color * (wash * life));

            // The word over the player: it rises as it fades.
            Vector2 anchor = player.MountedCenter - Main.screenPosition;
            anchor = EterniaUI.ClampWorldAnchored(anchor, -200, -184, 400, 116);
            float rise = 24f * elapsed;
            float alpha = life < 0.3f ? life / 0.3f : 1f;

            string word = openedCataclysm
                ? PassiveRegistry.KeystoneName("Elemental").ToUpperInvariant()
                : ElementalAttunement.UltimateNames[openedElement];
            float wordScale = openedTier >= MechanicTier.Perfected || openedCataclysm ? 1.3f : 1.15f;
            int glowCopies = openedCataclysm ? 10 : 6 + 2 * openedTier;
            float glowSpread = 3f + openedTier;

            Rectangle wordRect =
                new Rectangle((int)anchor.X - 200, (int)(anchor.Y - 130f - rise), 400, 40);

            for (int i = 0; i < glowCopies; i++)
            {
                float angle = MathHelper.TwoPi * i / glowCopies;
                Vector2 off = angle.ToRotationVector2() * glowSpread;

                // CATACLYSM's glow is the five elements around the word.
                Color glow = openedCataclysm ? ElementalAttunement.ColorOf(i % 5) : color;

                EterniaUI.DrawCenteredText(
                    spriteBatch,
                    word,
                    new Rectangle(wordRect.X + (int)off.X, wordRect.Y + (int)off.Y, wordRect.Width, wordRect.Height),
                    glow * (0.3f * alpha),
                    wordScale);
            }

            EterniaUI.DrawCenteredText(
                spriteBatch,
                word,
                wordRect,
                Color.Lerp(color, Color.White, 0.5f) * alpha,
                wordScale);

            EterniaUI.DrawCenteredText(
                spriteBatch,
                openedCataclysm ? "all five elements" : $"{ElementalAttunement.Names[openedElement]} mastery {openedLevel}",
                new Rectangle(wordRect.X, wordRect.Bottom + 2, wordRect.Width, 20),
                EterniaUI.MutedText * alpha,
                0.6f);
        }

        // Fire to Earth across the effect's life, each colour blending into the next.
        private static Color CataclysmColor(float elapsed)
        {
            float t = MathHelper.Clamp(elapsed, 0f, 1f) * 4f;
            int from = System.Math.Min(3, (int)t);

            return Color.Lerp(ElementalAttunement.ColorOf(from), ElementalAttunement.ColorOf(from + 1), t - from);
        }
    }
}
