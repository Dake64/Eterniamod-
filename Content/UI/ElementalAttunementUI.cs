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
    // The Elementalist's readout over the player, and what the screen does at an infusion.
    //
    //   THE READOUT  your element's gem, of art pixels, lit; over it the element and its mastery
    //                ("FIRE  Lv.3"), under it the ELEMENTAL LINK filling in the element's colour --
    //                draining as the infusion runs -- and what the element is doing to your spells
    //                right now; above it all, LINK READY, the infusion's name and time, or the
    //                SURGE's. It showed the five elements as five gems, the cycle the mode key
    //                walked, until the Elementalist kept one (2026-10-01).
    //   THE INFUSION a wash of the element's colour, a camera crack that grows with the tier, and
    //                the infusion's name over the player with the mastery it was cast at -- or,
    //                with the keystone, "AVATAR OF FIRE" and a harder crack.
    //
    // Nothing prints a key: players rebind, and a printed key goes stale.
    public class ElementalAttunementUI : ModSystem
    {
        private const int ArtPixel = 2;
        private const int GemHalf = 4;         // nine art pixels across
        private const int LinkWidth = 84;

        // The screen effect running.
        private static int remainingTicks;
        private static int totalTicks;
        private static int openedTier;
        private static int openedElement;
        private static int openedLevel;
        private static bool openedAvatar;

        public const int InfusionScreenTicks = 40;

        public static void FireInfusion(int element, int tier, int level, bool avatar, Vector2 at)
        {
            openedElement = element;
            openedTier = tier;
            openedLevel = level;
            openedAvatar = avatar;
            totalTicks = InfusionScreenTicks;
            remainingTicks = totalTicks;

            if (Main.dedServ)
            {
                return;
            }

            float strength = (tier >= MechanicTier.Perfected ? 8f : tier >= MechanicTier.Deepened ? 6f : 4f)
                + (avatar ? 3f : 0f);

            Main.instance.CameraModifiers.Add(
                new PunchCameraModifier(at, Main.rand.NextVector2Unit(), strength, 6f, 16, 1200f, "EterniaElementalInfusion"));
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

        // What your element is doing to your spells, in a line -- and while infused, what the
        // infusion makes of them.
        private static string EffectLine(ElementalistPlayer ele)
        {
            if (ele.Infused)
            {
                return ele.InfusedElement switch
                {
                    ElementalAttunement.Fire => $"+{(int)(ele.InfusionPowerNow * 100)}%  MISSILES EXPLODE",
                    ElementalAttunement.Water => $"+{(int)(ele.InfusionPowerNow * 100)}%  PIERCE  FREEZE  HEAL",
                    ElementalAttunement.Wind => $"+{(int)(ele.InfusionPowerNow * 100)}%  MISSILES SEEK",
                    _ => $"+{(int)(ele.InfusionPowerNow * 100)}%  MISSILES SHATTER",
                };
            }

            return ele.Element switch
            {
                ElementalAttunement.Fire => "+12% MAGIC  BURNS",
                ElementalAttunement.Water => "SOAKS  CHILLS  REGEN",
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

            if (!holdingMagic && ele.Link <= 0f && ele.SurgeTimer <= 0 && !ele.Infused)
            {
                return;
            }

            var skill = player.GetModPlayer<SkillPlayer>();
            int element = ele.Infused ? ele.InfusedElement : ele.Element;
            Color color = ElementalAttunement.ColorOf(element);
            float pulse = 0.5f + 0.5f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 6f);

            Vector2 anchor = player.MountedCenter - Main.screenPosition;
            anchor.Y -= 126f;
            anchor = EterniaUI.ClampWorldAnchored(anchor, -110, 0, 220, 90);

            int x = (int)anchor.X;
            int top = (int)anchor.Y;

            // --- The tag ------------------------------------------------------------------------
            if (ele.Infused)
            {
                EterniaUI.DrawPill(
                    spriteBatch,
                    new Rectangle(x - 66, top, 132, 18),
                    $"{ElementalAttunement.InfusionNames[element]} {ele.InfusionTimer / 60f:0.0} s",
                    Color.Lerp(color, Color.White, 0.3f + 0.3f * pulse),
                    0.42f);
            }
            else if (ele.LinkFull && skill.CanUseSkill())
            {
                EterniaUI.DrawPill(
                    spriteBatch,
                    new Rectangle(x - 58, top, 116, 18),
                    "LINK READY",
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

            // --- Your element's gem: it burns while the infusion runs ------------------------------
            int gemY = top + 46;

            DrawGem(spriteBatch, x, gemY, GemHalf, ele.Infused ? Color.Lerp(color, Color.White, 0.35f * pulse) : color, true);

            // --- The Link: it fills as you cast, and drains with the infusion -----------------------
            int barY = gemY + (GemHalf + 2) * ArtPixel + 4;
            float fraction = ele.Infused
                ? MathHelper.Clamp(ele.InfusionTimer / (float)System.Math.Max(1, ele.InfusionTicksTotal), 0f, 1f)
                : MathHelper.Clamp(ele.Link / ElementalistPlayer.MaxLink, 0f, 1f);
            Color barColor = ele.Infused || ele.LinkFull ? Color.Lerp(color, Color.White, 0.4f * pulse) : color;

            DrawBar(spriteBatch, x - LinkWidth / 2, barY, LinkWidth, fraction, barColor);

            // --- What the element is doing -------------------------------------------------
            EterniaUI.DrawCenteredText(
                spriteBatch,
                EffectLine(ele),
                new Rectangle(x - 110, barY + 3 * ArtPixel + 4, 220, 14),
                EterniaUI.MutedText * 0.9f,
                0.42f);
        }

        // A gem: a diamond of art pixels, a stroke around it in the panel outline so it reads over
        // any background, a lighter top-left facet.
        private static void DrawGem(SpriteBatch spriteBatch, int cx, int cy, int half, Color color, bool lit)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;

            DrawDiamond(spriteBatch, pixel, cx, cy, half + 1, EterniaUI.PanelOutline * 0.9f);
            DrawDiamond(spriteBatch, pixel, cx, cy, half, color);

            if (lit)
            {
                spriteBatch.Draw(pixel, new Rectangle(cx - ArtPixel, cy - ArtPixel * (half - 1), ArtPixel, ArtPixel * 2), Color.Lerp(color, Color.White, 0.6f));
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

        // The Link: a bar three art pixels tall, filling from the left.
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
        // THE SCREEN: the infusion begins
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

            Color color = ElementalAttunement.ColorOf(openedElement);

            float wash = (openedTier >= MechanicTier.Perfected ? 0.2f : openedTier >= MechanicTier.Deepened ? 0.15f : 0.11f)
                + (openedAvatar ? 0.04f : 0f);

            spriteBatch.Draw(
                pixel,
                new Rectangle(0, 0, Main.screenWidth, Main.screenHeight),
                color * (wash * life));

            // The word over the player: it rises as it fades.
            Vector2 anchor = player.MountedCenter - Main.screenPosition;
            anchor = EterniaUI.ClampWorldAnchored(anchor, -200, -184, 400, 116);
            float rise = 24f * elapsed;
            float alpha = life < 0.3f ? life / 0.3f : 1f;

            string word = ElementalAttunement.InfusionNames[openedElement];
            float wordScale = openedTier >= MechanicTier.Perfected || openedAvatar ? 1.3f : 1.15f;
            int glowCopies = openedAvatar ? 10 : 6 + 2 * openedTier;
            float glowSpread = 3f + openedTier + (openedAvatar ? 1f : 0f);

            Rectangle wordRect =
                new Rectangle((int)anchor.X - 200, (int)(anchor.Y - 130f - rise), 400, 40);

            for (int i = 0; i < glowCopies; i++)
            {
                float angle = MathHelper.TwoPi * i / glowCopies;
                Vector2 off = angle.ToRotationVector2() * glowSpread;

                // The AVATAR's glow alternates the element with white.
                Color glow = openedAvatar && i % 2 == 1 ? Color.White : color;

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
                openedAvatar
                    ? $"{PassiveRegistry.KeystoneName("Elemental").ToUpperInvariant()} OF {ElementalAttunement.Names[openedElement].ToUpperInvariant()}"
                    : $"your missiles are {ElementalAttunement.Names[openedElement]}'s -- mastery {openedLevel}",
                new Rectangle(wordRect.X, wordRect.Bottom + 2, wordRect.Width, 20),
                (openedAvatar ? Color.Lerp(color, Color.White, 0.6f) : EterniaUI.MutedText) * alpha,
                0.6f);
        }
    }
}
