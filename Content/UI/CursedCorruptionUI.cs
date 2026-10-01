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
    //   THE READOUT  the Corruption as A CURSED FLASK THAT FILLS: a corked flask drawn from art
    //                pixels, filling from the bottom -- what you carry in bright purple, and above
    //                it, dim, what a Burst spent and is still coming back, up to what you WEAR
    //                (since 2026-09-30 the Corruption is all worn; it showed the worn floor and the
    //                cast load on top) -- with the Collapse line marked on the glass at its
    //                height. Over the line the whole load turns red and pulses. Beside it the Cursed Energy, the ammunition, as
    //                a thin vial of its own; above it the tag (BURST READY, the key resting,
    //                COLLAPSE, or while the Burst's power runs UNLEASHED and the seconds it has
    //                left); under it what the Corruption is doing to you right now: the magic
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
        private const int ArtPixel = 2;

        // The flask, row by row: how many art pixels each side of the centre column. A lip, a
        // neck, the shoulders and a round belly -- fifteen across at its widest, odd so the neck
        // sits on the centre column.
        private static readonly int[] FlaskHalf = { 3, 2, 2, 2, 2, 3, 5, 6, 7, 7, 7, 7, 7, 7, 7, 7, 6, 6, 5, 4, 2 };

        private static int FlaskRows => FlaskHalf.Length;

        private const int FlaskCols = 15;
        private const int CorkRows = 2;
        private const int CorkHalf = 1;

        private static readonly Color Glass = new Color(196, 176, 220);
        private static readonly Color Cork = new Color(122, 88, 60);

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

            float time = Main.GlobalTimeWrappedHourly;
            float pulse = 0.5f + 0.5f * (float)System.Math.Sin(time * 6f);
            bool collapsing = mage.Collapsing;

            // The stack, top to bottom: the tag, the word, the corked flask, the cost line. Its
            // bottom sits clear of the head; the whole box is clamped like every over-the-player
            // readout, so a player at the top edge still reads it.
            Vector2 anchor = player.MountedCenter - Main.screenPosition;
            anchor.Y -= 148f;
            anchor = EterniaUI.ClampWorldAnchored(anchor, -110, 0, 220, 100);

            int x = (int)anchor.X;
            int top = (int)anchor.Y;
            int flaskW = FlaskCols * ArtPixel;
            int flaskX = x - flaskW / 2;
            int corkY = top + 36;
            int rimY = corkY + CorkRows * ArtPixel;
            int bottomY = rimY + FlaskRows * ArtPixel;

            // --- The tag: what the key would do right now ---------------------------------------
            if (mage.Unleashed)
            {
                EterniaUI.DrawPill(
                    spriteBatch,
                    new Rectangle(x - 64, top, 128, 18),
                    $"UNLEASHED {mage.BurstTicks / 60f:0.0} s",
                    Color.Lerp(CursedCorruption.CorruptionColor, Color.White, 0.45f * pulse),
                    0.42f);
            }
            else if (collapsing)
            {
                EterniaUI.DrawPill(
                    spriteBatch,
                    new Rectangle(x - 46, top, 92, 18),
                    "COLLAPSE",
                    Color.Lerp(CursedCorruption.CollapseColor, Color.White, 0.35f * pulse),
                    0.42f);
            }
            else if (c >= CursedMagePlayer.BurstMinCorruption && skill.CanUseSkill())
            {
                EterniaUI.DrawPill(
                    spriteBatch,
                    new Rectangle(x - 52, top, 104, 18),
                    "BURST READY",
                    Color.Lerp(CursedCorruption.CorruptionColor, Color.White, 0.45f * pulse),
                    0.42f);
            }
            else if (!skill.CanUseSkill())
            {
                EterniaUI.DrawCenteredText(
                    spriteBatch,
                    $"BURST IN {skill.SkillCooldown / 60f:0.0} s",
                    new Rectangle(x - 110, top + 2, 220, 16),
                    EterniaUI.MutedText * 0.85f,
                    0.42f);
            }

            // --- The word: what you carry, and while a Burst's spend climbs back, what it climbs to --
            int worn = mage.WornCorruption;

            EterniaUI.DrawCenteredText(
                spriteBatch,
                c < worn ? $"CORRUPTION {c}/{worn}" : $"CORRUPTION {c}",
                new Rectangle(x - 110, top + 20, 220, 14),
                collapsing ? Color.Lerp(CursedCorruption.CollapseColor, Color.White, 0.3f) : EterniaUI.MutedText,
                0.5f);

            // --- The flask ------------------------------------------------------------------------
            Color load = collapsing
                ? Color.Lerp(CursedCorruption.CollapseColor, Color.White, 0.25f * pulse)
                : CursedCorruption.CorruptionColor;

            DrawFlask(
                spriteBatch,
                flaskX,
                corkY,
                c / (float)CursedCorruption.Max,
                worn / (float)CursedCorruption.Max,
                mage.CollapseLine / (float)CursedCorruption.Max,
                load,
                CursedCorruption.BaseColor * 0.6f);

            // --- The energy: the ammunition, a thin vial at the flask's side ---------------------
            int energyX = flaskX - 6 * ArtPixel;
            int energyTop = rimY + 6 * ArtPixel;

            DrawEnergyVial(
                spriteBatch,
                energyX,
                energyTop,
                bottomY - energyTop,
                mage.CursedEnergy / (float)System.Math.Max(1, mage.MaxCursedEnergy));

            EterniaUI.DrawCenteredText(
                spriteBatch,
                mage.CursedEnergy.ToString(),
                new Rectangle(energyX - 20, rimY + 2, 40 + 2 * ArtPixel, 12),
                CursedCorruption.EnergyColor,
                0.38f);

            // --- What it is doing to you ---------------------------------------------------------
            if (mage.Unleashed)
            {
                // The Burst's power and its price, while it runs.
                EterniaUI.DrawCenteredText(
                    spriteBatch,
                    $"+{mage.BurstPower * 100f:0}% MAGIC   -{mage.BurstDrainPerSecond} LIFE A SECOND",
                    new Rectangle(x - 110, bottomY + 4, 220, 14),
                    Color.Lerp(CursedCorruption.CorruptionColor, CursedCorruption.CollapseColor, 0.35f),
                    0.42f);
            }
            else if (c > 0)
            {
                string cost =
                    $"+{mage.CorruptionDamageBonus() * 100f:0}% MAGIC   -{mage.DefensePenalty(c)} DEF   -{mage.LifePenalty(c)} LIFE";

                if (collapsing)
                {
                    cost = $"-{mage.CollapseDrainPerSecond} LIFE A SECOND";
                }

                EterniaUI.DrawCenteredText(
                    spriteBatch,
                    cost,
                    new Rectangle(x - 110, bottomY + 4, 220, 14),
                    collapsing ? CursedCorruption.CollapseColor : EterniaUI.MutedText * 0.9f,
                    0.42f);
            }
            else if (mage.CursedEnergy < mage.MaxCursedEnergy)
            {
                // The Energy comes from the Corruption alone (2026-09-30): at zero it stays where it
                // is, and a drop display that stops filling reads as a bug unless something says why.
                EterniaUI.DrawCenteredText(
                    spriteBatch,
                    "NO CORRUPTION, NO ENERGY",
                    new Rectangle(x - 110, bottomY + 4, 220, 14),
                    CursedCorruption.EnergyColor * 0.85f,
                    0.42f);
            }
        }

        // =================================================
        // THE FLASK
        // =================================================

        // The face inside the glass: one art pixel in from the silhouette on every side.
        private static int InnerHalfWidth(int row)
        {
            if (row <= 0 || row >= FlaskRows - 1)
            {
                return -1;
            }

            return System.Math.Min(FlaskHalf[row - 1], System.Math.Min(FlaskHalf[row], FlaskHalf[row + 1])) - 1;
        }

        private static void DrawRow(SpriteBatch spriteBatch, Texture2D pixel, int flaskX, int y, int halfWidth, Color color)
        {
            if (halfWidth < 0)
            {
                return;
            }

            spriteBatch.Draw(
                pixel,
                new Rectangle(flaskX + ((FlaskCols - 1) / 2 - halfWidth) * ArtPixel, y, (2 * halfWidth + 1) * ArtPixel, ArtPixel),
                color);
        }

        // A corked flask that fills from the bottom up: `fraction` of it lit in the load's colour,
        // and above that, up to `target` (what you wear, which the Corruption climbs back to after
        // a Burst), the part still coming back, dim; the collapse line marked on the glass. The
        // stroke (the silhouette shifted an art pixel each way, in the panel outline) keeps it
        // readable over any background -- the Infinity Mage's well is drawn the same way.
        private static void DrawFlask(
            SpriteBatch spriteBatch,
            int flaskX,
            int corkY,
            float fraction,
            float target,
            float collapseLine,
            Color load,
            Color returning)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Color stroke = EterniaUI.PanelOutline * 0.9f;
            Color trough = EterniaUI.PanelShadow * 0.85f;
            int rimY = corkY + CorkRows * ArtPixel;

            foreach ((int dx, int dy) in new[] { (-ArtPixel, 0), (ArtPixel, 0), (0, -ArtPixel), (0, ArtPixel) })
            {
                for (int row = 0; row < CorkRows; row++)
                {
                    DrawRow(spriteBatch, pixel, flaskX + dx, corkY + dy + row * ArtPixel, CorkHalf, stroke);
                }

                for (int row = 0; row < FlaskRows; row++)
                {
                    DrawRow(spriteBatch, pixel, flaskX + dx, rimY + dy + row * ArtPixel, FlaskHalf[row], stroke);
                }
            }

            for (int row = 0; row < CorkRows; row++)
            {
                DrawRow(spriteBatch, pixel, flaskX, corkY + row * ArtPixel, CorkHalf, Cork);
            }

            for (int row = 0; row < FlaskRows; row++)
            {
                DrawRow(spriteBatch, pixel, flaskX, rimY + row * ArtPixel, FlaskHalf[row], Glass * 0.85f);
            }

            int innerRows = FlaskRows - 2;
            int filled = (int)System.Math.Clamp(System.Math.Ceiling(fraction * innerRows), 0, innerRows);
            int targetRows = (int)System.Math.Clamp(System.Math.Ceiling(target * innerRows), filled, innerRows);

            for (int row = 1; row < FlaskRows - 1; row++)
            {
                int halfWidth = InnerHalfWidth(row);
                int fromBottom = FlaskRows - 1 - row;   // 1 at the row just above the bottom
                bool lit = fromBottom <= filled;
                Color color = lit ? load : fromBottom <= targetRows ? returning : trough;

                DrawRow(spriteBatch, pixel, flaskX, rimY + row * ArtPixel, halfWidth, color);

                if (lit && fromBottom == filled)
                {
                    DrawRow(spriteBatch, pixel, flaskX, rimY + row * ArtPixel, halfWidth, Color.Lerp(color, Color.White, 0.45f));
                }
            }

            // The Collapse line: a notch on each side of the glass at its height.
            int lineFromBottom = (int)System.Math.Clamp(System.Math.Round(collapseLine * innerRows), 1, innerRows);
            int lineRow = FlaskRows - 1 - lineFromBottom;
            int half = FlaskHalf[lineRow];
            int centre = flaskX + (FlaskCols - 1) / 2 * ArtPixel;
            int lineY = rimY + lineRow * ArtPixel;
            Color notch = CursedCorruption.CollapseColor;

            spriteBatch.Draw(pixel, new Rectangle(centre - (half + 2) * ArtPixel, lineY, 2 * ArtPixel, ArtPixel), notch);
            spriteBatch.Draw(pixel, new Rectangle(centre + (half + 1) * ArtPixel, lineY, 2 * ArtPixel, ArtPixel), notch);
        }

        // The energy: a thin vial two art pixels wide, filling from the bottom.
        private static void DrawEnergyVial(SpriteBatch spriteBatch, int x, int y, int height, float fraction)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            int width = 2 * ArtPixel;
            int rows = System.Math.Max(1, height / ArtPixel);
            int lit = (int)System.Math.Clamp(System.Math.Ceiling(fraction * rows), 0, rows);

            spriteBatch.Draw(pixel, new Rectangle(x - ArtPixel, y - ArtPixel, width + 2 * ArtPixel, rows * ArtPixel + 2 * ArtPixel), EterniaUI.PanelOutline * 0.9f);

            for (int row = 0; row < rows; row++)
            {
                int fromBottom = rows - row;
                Color color = fromBottom <= lit ? CursedCorruption.EnergyColor : EterniaUI.PanelShadow * 0.85f;

                spriteBatch.Draw(pixel, new Rectangle(x, y + row * ArtPixel, width, ArtPixel), color);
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
            Vector2 anchor = player.MountedCenter - Main.screenPosition;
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
