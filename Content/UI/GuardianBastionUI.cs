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
    //                escudo que se llene en vez de una barra"): beside the player, bare iron that
    //                takes its enamel from the point up as Guard builds, jolts at each blow it
    //                takes, and burns at its edge when the Bastion is ready -- or, planted, the
    //                same shield in gold draining as the stance runs down, and the count under
    //                it: what was absorbed and what the Retaliation would return RIGHT NOW. A
    //                power you can read is one you feel (the gates taught that). Under it, while
    //                the shield is up, what the reflect does at this tier -- it used to be
    //                invisible. (Drawn from flat rows over the head until 2026-12-26, D-086: the
    //                owner, "te falto mejorar la barrita del escudero".)
    //   THE PLANTING a wash of gold, a camera thud and the word over the player.
    //   THE BURST    a white-gold flash, a camera blow that grows with the damage, and the
    //                number over the player.
    //
    // Nothing prints a key: players rebind, and a printed key goes stale.
    public class GuardianBastionUI : ModSystem
    {
        // The shield's rows that fill, in art pixels: from the point to the top of the rim.
        private const int ShieldTop = 1;
        private const int ShieldPoint = 27;

        private static Gauge.Motion motion;
        private static int lastGuard;
        private static float jolt;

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

            // A blow taken or a pulse that landed: the shield jolts.
            jolt = guardian.Guard > lastGuard ? 1f : jolt * 0.86f;
            lastGuard = guardian.Guard;

            if (guardian.Guard <= 0 && !auraUp && !bastion.Planted)
            {
                motion.Step(0f, false);
                return;
            }

            GaugeArt art = GaugeArt.Shield;
            Color guardColor = GuardianBastion.GuardColor;
            Color bastionColor = GuardianBastion.BastionColor;
            Rectangle at = Gauge.Place(player, art, 46, out bool onLeft);
            Point shield = at.Location;

            if (!bastion.Planted)
            {
                // --- Guard: the shield takes its enamel, and what it would do ------------------

                float fraction = MathHelper.Clamp(guardian.Guard / (float)GuardianBastion.GuardMax, 0f, 1f);
                bool ready = guardian.GuardFull && auraUp;
                motion.Step(fraction, ready);
                shield.Y -= jolt > 0.5f ? GaugeArt.Pixel : 0;

                if (guardian.GuardFull)
                {
                    art.DrawHalo(spriteBatch, shield, 0, (auraUp ? bastionColor : guardColor) * (0.4f + 0.5f * Gauge.Swell(0.8f)));
                }
                else if (jolt > 0.05f)
                {
                    art.DrawHalo(spriteBatch, shield, 0, guardColor * (0.8f * jolt));
                }

                DrawShield(spriteBatch, shield, motion.Shown, 1);

                int under = 31;

                if (ready)
                {
                    Gauge.Burst(spriteBatch, at, motion.SinceFull, bastionColor);
                    under = Gauge.Ready(spriteBatch, at, onLeft, "BASTION READY", bastionColor);
                }
                else if (guardian.GuardFull)
                {
                    Gauge.Word(spriteBatch, at, onLeft, 1, "RAISE A SHIELD", Color.Lerp(guardColor, Color.White, 0.35f * Gauge.Swell()), 0.62f);
                }
                else
                {
                    Gauge.Count(spriteBatch, at, onLeft, $"{(int)(fraction * 100f)}%", "GUARD", Color.Lerp(Color.White, guardColor, 0.6f));
                }

                // What the reflect does at this tier, while the shield is up.
                if (auraUp)
                {
                    int tier = MechanicTier.Current();
                    string reflect =
                        tier >= MechanicTier.Perfected ? "REFLECT x1.5, 18 TILES" :
                        tier >= MechanicTier.Deepened ? "REFLECT FULL + STAGGER" :
                        "REFLECT HALF";

                    Gauge.Word(spriteBatch, at, onLeft, under, reflect, EterniaUI.MutedText * 0.9f, 0.45f);
                }

                return;
            }

            // --- Planted: the shield in gold, draining as the stance runs down, and the count --

            float progress =
                bastion.BastionDuration <= 0 ? 0f
                : MathHelper.Clamp(bastion.BastionTicksLeft / (float)bastion.BastionDuration, 0f, 1f);

            motion.Step(progress, false);

            art.DrawHalo(spriteBatch, shield, 0, bastionColor * (0.55f + 0.4f * Gauge.Swell(1.4f)));
            DrawShield(spriteBatch, shield, motion.Shown, 2);
            Gauge.Motes(spriteBatch, new Rectangle(at.X, at.Y - 14, at.Width, at.Height), 9, 1.1f, bastionColor);

            int returns = (int)(
                GuardianBastion.RetaliationDamage(bastion.Absorbed, player.statDefense, guardian.AuraDamageMultiplier(), guardian.ReturnMult())
                * guardian.AccRetaliationMult);

            Gauge.Word(spriteBatch, at, onLeft, 1, $"BASTION {bastion.BastionTicksLeft / 60f:0.0} s", bastionColor, 0.62f);
            Gauge.Word(spriteBatch, at, onLeft, 17, $"RETURNS {returns}", Color.Lerp(bastionColor, Color.White, 0.35f + 0.25f * Gauge.Swell()), 0.62f);
            Gauge.Word(spriteBatch, at, onLeft, 33, $"ABSORBED {bastion.Absorbed}", EterniaUI.MutedText, 0.5f);
        }

        // Bare iron, and over it, from the point up, the look it is filling with (1 the Guard's enamel,
        // 2 the Bastion's gold); where the two meet, a line of light.
        private static void DrawShield(SpriteBatch spriteBatch, Point at, float fraction, int look)
        {
            GaugeArt art = GaugeArt.Shield;
            art.Draw(spriteBatch, at, 0, 0, Color.White);

            int rows = ShieldPoint + 1 - ShieldTop;
            int filled = (int)System.Math.Clamp(System.Math.Ceiling(fraction * rows), 0, rows);

            if (filled <= 0)
            {
                return;
            }

            int from = filled == rows ? 0 : ShieldPoint + 1 - filled;
            art.DrawRows(spriteBatch, at, look, 0, from, art.Tall - from, Color.White);

            if (filled < rows)
            {
                art.DrawRows(spriteBatch, at, look, 0, from, 1, new Color(150, 150, 150, 0));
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
            Vector2 anchor = EterniaUI.OverPlayer(player);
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
