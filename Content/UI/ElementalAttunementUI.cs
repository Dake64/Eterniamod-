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
    //   THE READOUT  your element itself beside the player -- a flame, a wave, a gust, a rock (D-086) --
    //                dark, and lit from below as the ELEMENTAL LINK fills, then draining as the infusion
    //                runs; over it the element and its mastery ("FIRE  Lv.3"), under it LINK READY, the
    //                infusion's name and time, or the SURGE's, and what the element is doing to your
    //                spells right now. Until 2026-12-26 it was a small gem and a bar over the head; it
    //                showed the five elements as five gems, the cycle the mode key walked, until the
    //                Elementalist kept one (2026-10-01).
    //   THE INFUSION a wash of the element's colour, a camera crack that grows with the tier, and
    //                the infusion's name over the player with the mastery it was cast at -- or,
    //                with the keystone, "AVATAR OF FIRE" and a harder crack.
    //
    // Nothing prints a key: players rebind, and a printed key goes stale.
    public class ElementalAttunementUI : ModSystem
    {
        private static Gauge.Motion motion;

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
            GaugeArt art = GaugeArt.Element;
            bool ready = !ele.Infused && ele.LinkFull && skill.CanUseSkill();

            motion.Step(
                ele.Infused
                    ? ele.InfusionTimer / (float)System.Math.Max(1, ele.InfusionTicksTotal)
                    : ele.Link / ElementalistPlayer.MaxLink,
                ready);

            Rectangle at = Gauge.Place(player, art, 52, out bool onLeft);

            if (ready || ele.Infused)
            {
                art.DrawHalo(spriteBatch, at.Location, element, color * (0.4f + 0.5f * Gauge.Swell(ele.Infused ? 1.6f : 0.8f)));
            }

            // Dark, and over it what is lit, from below.
            int lit = (int)System.Math.Round(motion.Shown * (art.Tall - 2));
            art.Draw(spriteBatch, at.Location, 0, element, Color.White);
            art.DrawRows(spriteBatch, at.Location, 1, element, art.Tall - 1 - lit, lit + 1, Color.White);

            Gauge.Word(
                spriteBatch, at, onLeft, -at.Height - 14,
                $"{ElementalAttunement.Names[element].ToUpperInvariant()}  Lv.{ele.LevelOf(element)}",
                Color.Lerp(color, Color.White, 0.3f), 0.55f);

            if (ele.Infused)
            {
                Gauge.Motes(spriteBatch, new Rectangle(at.X, at.Y - 14, at.Width, at.Height), 10, 1f, color);
                Gauge.Word(
                    spriteBatch, at, onLeft, 1,
                    $"{ElementalAttunement.InfusionNames[element]} {ele.InfusionTimer / 60f:0.0} s",
                    Color.Lerp(color, Color.White, 0.3f + 0.3f * Gauge.Swell(1.6f)), 0.62f);
            }
            else if (ready)
            {
                Gauge.Burst(spriteBatch, at, motion.SinceFull, color);
                Gauge.Ready(spriteBatch, at, onLeft, "LINK READY", color);
            }
            else if (ele.SurgeTimer > 0)
            {
                Gauge.Word(spriteBatch, at, onLeft, 1, $"SURGE {ele.SurgeTimer / 60f:0.0} s", Color.Lerp(Color.White, color, 0.4f), 0.62f);
            }
            else
            {
                Gauge.Word(spriteBatch, at, onLeft, 0, $"{(int)(ele.Link * 100f / ElementalistPlayer.MaxLink)}%", Color.Lerp(Color.White, color, motion.Shown), 0.72f);
            }

            // What the element is doing, a thing a line.
            int y = 18;

            foreach (string effect in EffectLine(ele).Split("  "))
            {
                Gauge.Word(spriteBatch, at, onLeft, y, effect, EterniaUI.MutedText, 0.46f);
                y += 12;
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
            Vector2 anchor = EterniaUI.OverPlayer(player);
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
