using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.CameraModifiers;
using Terraria.ModLoader;
using Terraria.UI;

using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.UI
{
    // The Escudero's readout over the player, and what the screen does at the Bastion.
    //
    //   THE READOUT  the Guard gauge -- A SHIELD THAT FILLS (owner, 2026-09-18: "que sea un
    //                escudo que se llene en vez de una barra"): a heater shield drawn from art
    //                pixels that fills from the point up as Guard builds, with a tag when the
    //                Bastion is ready -- or, planted, the same shield in gold draining as the
    //                stance runs down, and the count under it: what was absorbed and what the
    //                Retaliation would return RIGHT NOW. A power you can read is one you feel
    //                (the gates taught that). Under it, while the shield is up, what the
    //                reflect does at this tier -- it used to be invisible.
    //   THE PLANTING a wash of gold, a camera thud and the word over the player.
    //   THE BURST    a white-gold flash, a camera blow that grows with the damage, and the
    //                number over the player.
    //
    // Nothing prints a key: players rebind, and a printed key goes stale.
    public class GuardianBastionUI : ModSystem
    {
        // The shield: seventeen art pixels wide (odd, so the point sits on the centre), nineteen
        // tall, drawn at the mod's 2x2 scale from MagicPixel rows -- straight sides for the top
        // eight rows, then a parabola down to the point. It was a thirteen-segment bar like the
        // mod's other gauges; a shield that fills IS the Guardian's gauge.
        private const int ShieldCols = 17;
        private const int ShieldRows = 19;
        private const int ShieldStraightRows = 8;
        private const int ArtPixel = 2;
        private const int ShieldWidth = ShieldCols * ArtPixel;
        private const int ShieldHeight = ShieldRows * ArtPixel;

        // The screen effect running: 0 none, 1 the planting, 2 the retaliation.
        private static int kind;
        private static int remainingTicks;
        private static int totalTicks;
        private static int burstDamage;
        private static int burstStruck;

        public static bool IsShowing => remainingTicks > 0;

        public const int PlantTicks = 30;
        public const int BurstTicks = 45;

        public static void FirePlant(Vector2 at)
        {
            kind = 1;
            totalTicks = PlantTicks;
            remainingTicks = totalTicks;

            if (Main.dedServ)
            {
                return;
            }

            Main.instance.CameraModifiers.Add(
                new PunchCameraModifier(at, new Vector2(0f, 1f), 6f, 6f, 14, 1200f, "EterniaBastion"));
        }

        public static void FireRetaliation(int damage, int struck, Vector2 at)
        {
            kind = 2;
            totalTicks = BurstTicks;
            remainingTicks = totalTicks;
            burstDamage = damage;
            burstStruck = struck;

            if (Main.dedServ)
            {
                return;
            }

            // The blow grows with the damage: a thud for a small burst, a quake for a big one.
            float strength = MathHelper.Clamp(4f + damage / 150f, 4f, 16f);

            Main.instance.CameraModifiers.Add(
                new PunchCameraModifier(at, Main.rand.NextVector2Unit(), strength, 7f, 20, 1200f, "EterniaBastion"));
        }

        public override void Unload()
        {
            remainingTicks = 0;
            kind = 0;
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
                        "Eternia: Bastion",
                        DrawScreen,
                        InterfaceScaleType.UI));
            }
        }

        // =================================================
        // THE READOUT
        // =================================================

        public override void PostDrawInterface(SpriteBatch spriteBatch)
        {
            Player player = Main.LocalPlayer;

            if (!EterniaUI.ShouldDrawWorldOverlay(player))
            {
                return;
            }

            var guardian = player.GetModPlayer<GuardianPlayer>();

            if (!guardian.IsActiveGuardian())
            {
                return;
            }

            var bastion = player.GetModPlayer<GuardianSkillPlayer>();
            bool auraUp = guardian.AuraUp;

            if (guardian.Guard <= 0 && !auraUp && !bastion.Planted)
            {
                return;
            }

            float time = Main.GlobalTimeWrappedHourly;
            float pulse = 0.5f + 0.5f * (float)System.Math.Sin(time * 6f);

            Color guardColor = GuardianBastion.GuardColor;
            Color bastionColor = GuardianBastion.BastionColor;

            Vector2 drawPosition = player.MountedCenter - Main.screenPosition;
            // High enough that the shield and the line under it clear the head.
            drawPosition.Y -= 96f;
            // (The box is the whole readout, stance block and its numbers included.)
            drawPosition = EterniaUI.ClampWorldAnchored(drawPosition, -110, -30, 220, 110);

            int tagY = (int)drawPosition.Y - 10;
            int shieldX = (int)drawPosition.X - ShieldWidth / 2;
            int shieldY = tagY + 18;
            int underY = shieldY + ShieldHeight + 4;

            if (!bastion.Planted)
            {
                // --- Guard: the word, the meter, the tag -------------------------------------

                EterniaUI.DrawCenteredText(
                    spriteBatch,
                    "GUARD",
                    new Rectangle((int)drawPosition.X - 110, tagY, 220, 16),
                    EterniaUI.MutedText,
                    0.5f);

                if (guardian.GuardFull)
                {
                    string tag = auraUp ? "BASTION READY" : "RAISE A SHIELD";

                    EterniaUI.DrawPill(
                        spriteBatch,
                        new Rectangle((int)drawPosition.X + 8, tagY - 3, 100, 18),
                        tag,
                        Color.Lerp(auraUp ? bastionColor : guardColor, Color.White, 0.5f * pulse),
                        0.42f);
                }

                float fraction = MathHelper.Clamp(guardian.Guard / (float)GuardianBastion.GuardMax, 0f, 1f);
                Color meterColor = guardian.GuardFull ? Color.Lerp(bastionColor, Color.White, 0.4f * pulse) : guardColor;

                DrawShield(spriteBatch, shieldX, shieldY, fraction, meterColor);

                // What the reflect does at this tier, while the shield is up.
                if (auraUp)
                {
                    int tier = MechanicTier.Current();
                    string reflect =
                        tier >= MechanicTier.Perfected ? "REFLECT x1.5, 18 TILES" :
                        tier >= MechanicTier.Deepened ? "REFLECT FULL + STAGGER" :
                        "REFLECT HALF";

                    EterniaUI.DrawCenteredText(
                        spriteBatch,
                        reflect,
                        new Rectangle(shieldX - 70, underY, ShieldWidth + 140, 14),
                        EterniaUI.MutedText * 0.9f,
                        0.45f);
                }

                return;
            }

            // --- Planted: the shield in gold, draining as the stance runs down, and the count --

            EterniaUI.DrawPill(
                spriteBatch,
                new Rectangle((int)drawPosition.X - 40, tagY - 4, 80, 18),
                "BASTION",
                Color.Lerp(bastionColor, Color.White, 0.4f * pulse),
                0.42f);

            float progress =
                bastion.BastionDuration <= 0 ? 0f
                : MathHelper.Clamp(bastion.BastionTicksLeft / (float)bastion.BastionDuration, 0f, 1f);

            DrawShield(spriteBatch, shieldX, shieldY, progress, bastionColor);

            int returns = (int)(
                GuardianBastion.RetaliationDamage(bastion.Absorbed, player.statDefense, guardian.AuraDamageMultiplier(), guardian.ReturnMult())
                * guardian.AccRetaliationMult);

            EterniaUI.DrawCenteredText(
                spriteBatch,
                $"ABSORBED {bastion.Absorbed}  ->  RETURNS {returns}",
                new Rectangle(shieldX - 90, underY, ShieldWidth + 180, 14),
                Color.Lerp(bastionColor, Color.White, 0.35f + 0.25f * pulse),
                0.5f);
        }

        // =================================================
        // THE SHIELD GAUGE
        // =================================================

        // The silhouette, row by row: how many art pixels each side of the centre column.
        private static int HalfWidth(int row)
        {
            int half = ShieldCols / 2;

            if (row < ShieldStraightRows)
            {
                return half;
            }

            float u = (row - ShieldStraightRows + 1) / (float)(ShieldRows - ShieldStraightRows);

            return (int)System.Math.Round(half * (1f - u * u));
        }

        // The face inside the rim: one art pixel in from the silhouette on every side, the
        // steps of the taper included (the rim stays unbroken down to the point).
        private static int InnerHalfWidth(int row)
        {
            if (row <= 0 || row >= ShieldRows - 1)
            {
                return -1;
            }

            return System.Math.Min(HalfWidth(row - 1), System.Math.Min(HalfWidth(row), HalfWidth(row + 1))) - 1;
        }

        private static void DrawRow(SpriteBatch spriteBatch, Texture2D pixel, int shieldX, int y, int halfWidth, Color color)
        {
            if (halfWidth < 0)
            {
                return;
            }

            spriteBatch.Draw(
                pixel,
                new Rectangle(shieldX + (ShieldCols / 2 - halfWidth) * ArtPixel, y, (2 * halfWidth + 1) * ArtPixel, ArtPixel),
                color);
        }

        // A heater shield that fills from the point up: fraction 0 is an empty face, 1 a full
        // one. The stroke (the silhouette shifted an art pixel each way, in the panel outline)
        // keeps it readable over any background; the rim is the gauge's colour; the face is the
        // trough, and the filled rows the colour with a lighter edge on top, like the bars.
        private static void DrawShield(SpriteBatch spriteBatch, int shieldX, int shieldY, float fraction, Color color)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Color stroke = EterniaUI.PanelOutline * 0.9f;
            Color trough = EterniaUI.PanelShadow * 0.85f;

            foreach ((int dx, int dy) in new[] { (-ArtPixel, 0), (ArtPixel, 0), (0, -ArtPixel), (0, ArtPixel) })
            {
                for (int row = 0; row < ShieldRows; row++)
                {
                    DrawRow(spriteBatch, pixel, shieldX + dx, shieldY + dy + row * ArtPixel, HalfWidth(row), stroke);
                }
            }

            for (int row = 0; row < ShieldRows; row++)
            {
                DrawRow(spriteBatch, pixel, shieldX, shieldY + row * ArtPixel, HalfWidth(row), color * 0.85f);
            }

            int innerRows = ShieldRows - 2;
            int filled = (int)System.Math.Clamp(System.Math.Ceiling(fraction * innerRows), 0, innerRows);

            for (int row = 1; row < ShieldRows - 1; row++)
            {
                int halfWidth = InnerHalfWidth(row);
                int fromPoint = ShieldRows - 1 - row;   // 1 at the row just above the point
                bool lit = fromPoint <= filled;

                DrawRow(spriteBatch, pixel, shieldX, shieldY + row * ArtPixel, halfWidth, lit ? color : trough);

                if (lit && fromPoint == filled)
                {
                    DrawRow(spriteBatch, pixel, shieldX, shieldY + row * ArtPixel, halfWidth, Color.Lerp(color, Color.White, 0.5f));
                }
            }
        }

        // =================================================
        // THE SCREEN: the planting and the burst
        // =================================================

        private bool DrawScreen()
        {
            if (remainingTicks <= 0 || kind == 0)
            {
                return true;
            }

            Player player = Main.LocalPlayer;

            if (!EterniaUI.ShouldDrawWorldOverlay(player))
            {
                return true;
            }

            SpriteBatch spriteBatch = Main.spriteBatch;
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Color color = GuardianBastion.BastionColor;

            float life = remainingTicks / (float)totalTicks;      // 1 at the start, 0 at the end
            float elapsed = 1f - life;

            // The wash: gold for the planting, a white-gold flash for the burst.
            float wash = kind == 1 ? 0.12f : 0.22f;

            spriteBatch.Draw(
                pixel,
                new Rectangle(0, 0, Main.screenWidth, Main.screenHeight),
                color * (wash * life));

            if (kind == 2 && elapsed < 0.15f)
            {
                spriteBatch.Draw(
                    pixel,
                    new Rectangle(0, 0, Main.screenWidth, Main.screenHeight),
                    Color.White * (0.35f * (1f - elapsed / 0.15f)));
            }

            // The word over the player: it rises as it fades. Clamped like every over-the-player
            // readout, so a player at the top edge still reads it.
            Vector2 anchor = player.MountedCenter - Main.screenPosition;
            anchor = EterniaUI.ClampWorldAnchored(anchor, -200, -184, 400, 116);
            float rise = 24f * elapsed;
            float alpha = life < 0.3f ? life / 0.3f : 1f;

            string word = kind == 1 ? "BASTION" : "RETALIATION";
            float wordScale = kind == 1 ? 1.1f : 1.3f;
            int glowCopies = kind == 1 ? 6 : 10;
            float glowSpread = kind == 1 ? 3f : 5f;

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
                Color.Lerp(color, Color.White, 0.55f) * alpha,
                wordScale);

            string under = kind == 1
                ? "hold the line"
                : burstStruck > 0 ? $"{burstDamage} x {burstStruck}" : $"{burstDamage}";

            EterniaUI.DrawCenteredText(
                spriteBatch,
                under,
                new Rectangle(wordRect.X, wordRect.Bottom + 2, wordRect.Width, 20),
                EterniaUI.MutedText * alpha,
                0.6f);

            return true;
        }
    }
}
