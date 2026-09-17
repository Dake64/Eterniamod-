using System.Collections.Generic;
using Eternia.Content.Progression;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics.CameraModifiers;
using Terraria.ModLoader;
using Terraria.UI;

namespace Eternia.Content.UI
{
    // THE OPENING: what the screen does when the Peleador opens a gate (FighterSkillPlayer).
    // Owner, 2026-09-17: "cada vez que abras una puerta tenga animacion y que exagere la
    // animacion depende que puerta estas abriendo de menor a mayor". So every number here is a
    // function of the gate: the first is a flash and a nudge, the fifth is a blaze.
    //
    //   - a wash of the gate's colour over the whole screen (deeper per gate),
    //   - the camera punched (harder and longer per gate),
    //   - the gate's numeral and name over the player, rising and glowing (bigger, more glow,
    //     longer per gate), with the Combo it cost under it,
    //   - and for the last gate a white flare at the first frame.
    //
    // The world side -- rings of dust, the pillar, the sound -- is in FighterSkillPlayer.Open
    // Gate, next to the state itself. All of it is the opener's screen only, like the aura.
    public class GateOpeningUI : ModSystem
    {
        private static int remainingTicks;
        private static int totalTicks;
        private static int gate;
        private static int spent;

        public static bool IsShowing => remainingTicks > 0;

        // How long the opening lasts, by gate: half a second for the first, a second and a
        // quarter for the fifth.
        public static int TicksFor(int gate) => 22 + 10 * gate;

        // The wash at its deepest, by gate: a tint for the first, a third of the screen for
        // the fifth.
        public static float WashFor(int gate) => 0.05f + 0.06f * gate;

        public static void Fire(int openedGate, int comboSpent, Vector2 at)
        {
            gate = openedGate;
            spent = comboSpent;
            totalTicks = TicksFor(gate);
            remainingTicks = totalTicks;

            if (Main.dedServ)
            {
                return;
            }

            // The camera: a nudge for the first gate, a blow for the fifth.
            Main.instance.CameraModifiers.Add(
                new PunchCameraModifier(
                    at,
                    Main.rand.NextVector2Unit(),
                    1.5f + 2.5f * gate,
                    5f + gate,
                    6 + 5 * gate,
                    1200f,
                    "EterniaGate"));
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
                        "Eternia: Gate Opening",
                        Draw,
                        InterfaceScaleType.UI));
            }
        }

        private bool Draw()
        {
            if (remainingTicks <= 0 || gate <= 0)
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
            Color color = FighterGates.ColorOf(gate);

            float life = remainingTicks / (float)totalTicks;      // 1 at the start, 0 at the end
            float elapsed = 1f - life;

            // The wash: strongest at the first frame, gone by the end.
            spriteBatch.Draw(
                pixel,
                new Rectangle(0, 0, Main.screenWidth, Main.screenHeight),
                color * (WashFor(gate) * life));

            // The fifth gate flares white for its first frames.
            if (gate >= 5 && elapsed < 0.2f)
            {
                spriteBatch.Draw(
                    pixel,
                    new Rectangle(0, 0, Main.screenWidth, Main.screenHeight),
                    Color.White * (0.45f * (1f - elapsed / 0.2f)));
            }

            // The name over the player: it rises as it fades, and grows with the gate. Clamped
            // like every over-the-player readout, so a player at the top edge still reads it.
            Vector2 anchor = player.MountedCenter - Main.screenPosition;
            anchor = EterniaUI.ClampWorldAnchored(anchor, -200, -184, 400, 116);
            float rise = 24f * elapsed;
            float alpha = life < 0.3f ? life / 0.3f : 1f;

            float nameScale = 0.9f + 0.15f * gate;
            int glowCopies = 4 + 2 * gate;
            float glowSpread = 2f + gate;

            Rectangle nameRect =
                new Rectangle((int)anchor.X - 200, (int)(anchor.Y - 130f - rise), 400, 40);

            Rectangle numeralRect =
                new Rectangle(nameRect.X, nameRect.Y - 30, nameRect.Width, 26);

            string numeral = new[] { "", "I", "II", "III", "IV", "V" }[gate];
            string name = FighterGates.NameOf(gate).ToUpper();

            for (int i = 0; i < glowCopies; i++)
            {
                float angle = MathHelper.TwoPi * i / glowCopies;
                Vector2 off = angle.ToRotationVector2() * glowSpread;

                EterniaUI.DrawCenteredText(
                    spriteBatch,
                    name,
                    new Rectangle(nameRect.X + (int)off.X, nameRect.Y + (int)off.Y, nameRect.Width, nameRect.Height),
                    color * (0.3f * alpha),
                    nameScale);
            }

            EterniaUI.DrawCenteredText(
                spriteBatch,
                numeral,
                numeralRect,
                Color.Lerp(color, Color.White, 0.5f) * alpha,
                0.7f + 0.1f * gate);

            EterniaUI.DrawCenteredText(
                spriteBatch,
                name,
                nameRect,
                Color.Lerp(color, Color.White, 0.55f) * alpha,
                nameScale);

            EterniaUI.DrawCenteredText(
                spriteBatch,
                $"x{spent}",
                new Rectangle(nameRect.X, nameRect.Bottom + 2, nameRect.Width, 20),
                EterniaUI.MutedText * alpha,
                0.6f);

            return true;
        }
    }
}
