using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.CameraModifiers;
using Terraria.ModLoader;
using Terraria.UI;

using Eternia.Content.Items;
using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.UI
{
    // The Cursed Mage's readout over the player, and what the screen does at the Burst.
    //
    //   THE READOUT  the Corruption as A CURSED FLASK THAT FILLS: a corked flask beside the player
    //                (flat rows over the head until 2026-12-26, D-086), filling from the bottom,
    //                its surface rolling -- what you carry in bright purple, and above
    //                it, dim, what a Burst spent and is still coming back, up to what you WEAR
    //                (since 2026-09-30 the Corruption is all worn; it showed the worn floor and the
    //                cast load on top) -- with the Collapse line marked on the glass at its
    //                height. Over the line the whole load turns red and pulses. Beside it the Cursed Energy, the ammunition, as
    //                a thin vial of its own; under it the tag (BURST READY, the key resting,
    //                COLLAPSE, or while the Burst's power runs UNLEASHED and the seconds it has
    //                left) and what the Corruption is doing to you right now: the magic
    //                damage it gives, the defense and the life it takes -- or, unleashed, the
    //                power and the life the curse eats a second. It replaces the top-of-the-screen
    //                panel CursedMageUI drew, which printed the V key.
    //                Before the promotion nothing floats: the Energy is the mana, drawn as purple
    //                drops (CursedEnergyOverlay).
    //   THE BURST    a dark flash and a purple wash, a camera crack that grows with the load,
    //                and the word over the player with the power it bought.
    //
    // Nothing prints a key: players rebind, and a printed key goes stale.
    public class CursedCorruptionUI : ModSystem
    {
        // The rows of the flask that hold the load, and of the vial that hold the energy, in art pixels.
        private const int LoadTop = 6;
        private const int LoadBottom = 27;
        private const int EnergyTop = 13;
        private const int EnergyBottom = 27;

        // The columns of its sheet: the glass, then what it holds, then the light on it.
        private const int Glass = 0, Carried = 1, Returning = 2, Collapsed = 3, Energy = 4, Shine = 5;

        private static Gauge.Motion motion;

        // The screen effect running.
        private static int remainingTicks;
        private static int totalTicks;
        private static int openedTier;
        private static int discharged;
        private static float unleashed;

        public const int BurstTicks = 36;

        public static void FireBurst(int tier, Vector2 at, int corruption, float power)
        {
            openedTier = tier;
            discharged = corruption;
            unleashed = power;
            totalTicks = BurstTicks;
            remainingTicks = totalTicks;

            if (Main.dedServ)
            {
                return;
            }

            // The crack grows with the load spent and the tier.
            float load = MathHelper.Clamp(corruption / (float)CursedCorruption.Max, 0f, 1f);
            float strength = 3f + 6f * load + (tier - MechanicTier.Awakened) * 1.5f;

            Main.instance.CameraModifiers.Add(
                new PunchCameraModifier(at, Main.rand.NextVector2Unit(), strength, 6f, 18, 1200f, "EterniaCursedBurst"));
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
                        "Eternia: Cursed Corruption",
                        () => EterniaUI.GuardedDraw("Cursed Corruption", DrawLayer),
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

        // =================================================
        // THE READOUT
        // =================================================

        private static void DrawReadout(SpriteBatch spriteBatch, Player player)
        {
            var mage = player.GetModPlayer<CursedMagePlayer>();
            bool holdingCurse = CurseArsenal.IsCurseSpell(player.HeldItem);

            // Before the promotion there is no Corruption to show, and the Energy has its own place
            // since 2026-09-30: the mana's, as purple drops (CursedEnergyOverlay). The bar that
            // floated over a Mage holding a curse weapon went with it.
            if (!mage.IsActiveCursedMage())
            {
                return;
            }

            var skill = player.GetModPlayer<SkillPlayer>();
            int c = mage.TotalCorruption;

            // Idle: no Corruption, no curse in hand, the key ready. The Energy no longer counts (it
            // waited for a full vial): with no Corruption it never refills, and the flask would
            // hang over the player for good; the drops in the mana display carry it.
            if (c <= 0 && !holdingCurse && skill.CanUseSkill() && !mage.Unleashed)
            {
                return;
            }

            bool collapsing = mage.Collapsing;
            bool ready = !mage.Unleashed && !collapsing && c >= CursedMagePlayer.BurstMinCorruption && skill.CanUseSkill();
            int worn = mage.WornCorruption;

            motion.Step(c / (float)CursedCorruption.Max, ready);

            GaugeArt art = GaugeArt.Flask;
            Rectangle at = Gauge.Place(player, art, 60, out bool onLeft);

            // --- The flask ------------------------------------------------------------------------

            if (mage.Unleashed || collapsing || ready)
            {
                Color edge = collapsing ? CursedCorruption.CollapseColor : CursedCorruption.CorruptionColor;
                art.DrawHalo(spriteBatch, at.Location, 0, edge * (0.4f + 0.5f * Gauge.Swell(ready ? 0.8f : 1.6f)));
            }

            art.Draw(spriteBatch, at.Location, Glass, 0, Color.White);

            // What a Burst spent and is coming back, dim, up to what you wear; what you carry over it.
            if (worn > c)
            {
                art.Pour(spriteBatch, at.Location, Returning, LoadTop, LoadBottom, worn / (float)CursedCorruption.Max, Color.White, 0f);
            }

            art.Pour(
                spriteBatch, at.Location, collapsing ? Collapsed : Carried, LoadTop, LoadBottom, motion.Shown, Color.White,
                collapsing || mage.Unleashed ? 1.6f : 0.9f);

            // The energy: the ammunition, a thin vial at the flask's side.
            art.Pour(
                spriteBatch, at.Location, Energy, EnergyTop, EnergyBottom,
                MathHelper.Clamp(mage.CursedEnergy / (float)System.Math.Max(1, mage.MaxCursedEnergy), 0f, 1f), Color.White, 0f);

            art.Draw(spriteBatch, at.Location, Shine, 0, Color.White * 0.6f);
            DrawCollapseLine(spriteBatch, at, mage.CollapseLine / (float)CursedCorruption.Max);

            EterniaUI.DrawCenteredText(
                spriteBatch,
                mage.CursedEnergy.ToString(),
                new Rectangle(at.X - 12, at.Y + 4, 32, 12),
                CursedCorruption.EnergyColor,
                0.45f);

            if (mage.Unleashed || collapsing)
            {
                Gauge.Motes(
                    spriteBatch, new Rectangle(at.X + 16, at.Y - 16, at.Width - 16, at.Height), 9, 1f,
                    collapsing ? CursedCorruption.CollapseColor : CursedCorruption.EnergyColor);
            }

            // --- What it is, what the key would do, and what it is doing to you --------------------

            string carried = c < worn ? $"{c}/{worn}" : $"{c}";

            if (mage.Unleashed)
            {
                // The Burst's power and its price, while it runs.
                Gauge.Word(spriteBatch, at, onLeft, 1, $"UNLEASHED {mage.BurstTicks / 60f:0.0} s", Color.Lerp(CursedCorruption.CorruptionColor, Color.White, 0.35f), 0.62f);
                Gauge.Word(
                    spriteBatch, at, onLeft, 17,
                    $"+{mage.BurstPower * 100f:0}% MAGIC   -{mage.BurstDrainPerSecond} LIFE A SECOND",
                    Color.Lerp(CursedCorruption.CorruptionColor, CursedCorruption.CollapseColor, 0.35f), 0.5f);
                Gauge.Word(spriteBatch, at, onLeft, 31, $"CORRUPTION {carried}", EterniaUI.MutedText, 0.5f);
                return;
            }

            if (collapsing)
            {
                Gauge.Word(spriteBatch, at, onLeft, 1, $"COLLAPSE {carried}", Color.Lerp(CursedCorruption.CollapseColor, Color.White, 0.35f * Gauge.Swell(1.6f)), 0.62f);
                Gauge.Word(spriteBatch, at, onLeft, 17, $"-{mage.CollapseDrainPerSecond} LIFE A SECOND", CursedCorruption.CollapseColor, 0.5f);
                return;
            }

            int under = 31;

            if (ready)
            {
                Gauge.Burst(spriteBatch, at, motion.SinceFull, CursedCorruption.EnergyColor);
                under = Gauge.Ready(spriteBatch, at, onLeft, "BURST READY", Color.Lerp(CursedCorruption.CorruptionColor, Color.White, 0.25f));
                Gauge.Word(spriteBatch, at, onLeft, under, $"CORRUPTION {carried}", EterniaUI.MutedText, 0.5f);
                under += 14;
            }
            else
            {
                Gauge.Count(spriteBatch, at, onLeft, carried, "CORRUPTION", Color.Lerp(Color.White, CursedCorruption.EnergyColor, 0.6f));
            }

            if (c > 0)
            {
                Gauge.Word(
                    spriteBatch, at, onLeft, under,
                    $"+{mage.CorruptionDamageBonus() * 100f:0}% MAGIC   -{mage.DefensePenalty(c)} DEF   -{mage.LifePenalty(c)} LIFE",
                    EterniaUI.MutedText * 0.9f, 0.45f);
                under += 13;
            }
            else if (mage.CursedEnergy < mage.MaxCursedEnergy)
            {
                // The Energy comes from the Corruption alone (2026-09-30): at zero it stays where it
                // is, and a drop display that stops filling reads as a bug unless something says why.
                Gauge.Word(spriteBatch, at, onLeft, under, "NO CORRUPTION, NO ENERGY", CursedCorruption.EnergyColor * 0.85f, 0.45f);
                under += 13;
            }

            if (!skill.CanUseSkill())
            {
                Gauge.Word(spriteBatch, at, onLeft, under, $"BURST IN {skill.SkillCooldown / 60f:0.0} s", EterniaUI.MutedText * 0.85f, 0.45f);
            }
        }

        // The Collapse line: a red notch on each side of the glass, at its height.
        private static void DrawCollapseLine(SpriteBatch spriteBatch, Rectangle at, float share)
        {
            const float BellyMiddle = 20.2f, BellyRadius = 8.7f;

            int row = LoadBottom + 1 - (int)System.Math.Round(MathHelper.Clamp(share, 0f, 1f) * (LoadBottom + 1 - LoadTop));
            float down = row - BellyMiddle;
            int half = row <= 11 ? 2 : row == 12 ? 3 : (int)System.Math.Sqrt(System.Math.Max(4f, BellyRadius * BellyRadius - down * down));

            for (int i = 0; i < 2; i++)
            {
                Gauge.Dot(spriteBatch, at.X + (18 - half - i) * GaugeArt.Pixel, at.Y + row * GaugeArt.Pixel, CursedCorruption.CollapseColor);
                Gauge.Dot(spriteBatch, at.X + (18 + half + i) * GaugeArt.Pixel, at.Y + row * GaugeArt.Pixel, CursedCorruption.CollapseColor);
            }
        }

        // =================================================
        // THE SCREEN: the Burst
        // =================================================

        private static void DrawScreen(SpriteBatch spriteBatch, Player player)
        {
            if (remainingTicks <= 0)
            {
                return;
            }

            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Color color = CursedCorruption.CorruptionColor;

            float life = remainingTicks / (float)totalTicks;      // 1 at the start, 0 at the end
            float elapsed = 1f - life;

            // A dark flash -- the curse's, not the Overload's white -- then the purple wash.
            if (elapsed < 0.15f)
            {
                spriteBatch.Draw(
                    pixel,
                    new Rectangle(0, 0, Main.screenWidth, Main.screenHeight),
                    EterniaUI.PanelOutline * (0.35f * (1f - elapsed / 0.15f)));
            }

            float wash = openedTier >= MechanicTier.Perfected ? 0.22f : openedTier >= MechanicTier.Deepened ? 0.17f : 0.13f;

            spriteBatch.Draw(
                pixel,
                new Rectangle(0, 0, Main.screenWidth, Main.screenHeight),
                color * (wash * life));

            // The word over the player: it rises as it fades.
            Vector2 anchor = EterniaUI.OverPlayer(player);
            anchor = EterniaUI.ClampWorldAnchored(anchor, -200, -184, 400, 116);
            float rise = 24f * elapsed;
            float alpha = life < 0.3f ? life / 0.3f : 1f;

            const string word = "CURSED BURST";
            float wordScale = openedTier >= MechanicTier.Perfected ? 1.3f : 1.15f;
            int glowCopies = 6 + 2 * openedTier;
            float glowSpread = 3f + openedTier;

            Rectangle wordRect =
                new Rectangle((int)anchor.X - 200, (int)(anchor.Y - 130f - rise), 400, 40);

            for (int i = 0; i < glowCopies; i++)
            {
                float angle = MathHelper.TwoPi * i / glowCopies;
                Vector2 off = angle.ToRotationVector2() * glowSpread;

                EterniaUI.DrawCenteredText(
                    spriteBatch,
                    word,
                    new Rectangle(wordRect.X + (int)off.X, wordRect.Y + (int)off.Y, wordRect.Width, wordRect.Height),
                    color * (0.3f * alpha),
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
                $"{discharged} Corruption unleashed: +{unleashed * 100f:0}% magic damage",
                new Rectangle(wordRect.X, wordRect.Bottom + 2, wordRect.Width, 20),
                EterniaUI.MutedText * alpha,
                0.6f);
        }
    }
}
