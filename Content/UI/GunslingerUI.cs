using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.UI
{
    // The Gunslinger's gauge (D-086): the CYLINDER of a revolver beside the player, seen from the front.
    // DEAD EYE's rest loads it round by round -- each one goes in at the top and the cylinder turns a
    // notch --; six in, it is ready and gleams; the shot called, the round under the hammer burns white
    // until you pull the trigger; fired, it spins empty. Under it the word of the key and the stage of the
    // weak points, WEAK POINT I, II or III (the points themselves are on the foes, WeakPointGlobalNPC).
    // Until 2026-12-26 it was six rectangles in a row; until 2026-10-07 the Gunner's MOMENTUM bar.
    public class GunslingerUI : ModSystem
    {
        private static Gauge.Motion motion;

        private const int NotchTicks = 12;
        private const int SpinTicks = 32;

        private static int loaded;
        private static int notch = -1;
        private static int spin;

        public override void ModifyInterfaceLayers(System.Collections.Generic.List<GameInterfaceLayer> layers)
        {
            int mouseTextIndex = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text"));

            if (mouseTextIndex != -1)
            {
                layers.Insert(
                    mouseTextIndex,
                    new LegacyGameInterfaceLayer(
                        "Eternia: Gunslinger UI",
                        () => EterniaUI.GuardedDraw("Gunslinger UI", DrawUI),
                        InterfaceScaleType.UI));
            }
        }

        private bool DrawUI()
        {
            Player player = Main.LocalPlayer;

            if (!EterniaUI.ShouldDrawWorldOverlay(player))
            {
                return true;
            }

            var gunslinger = player.GetModPlayer<GunslingerPlayer>();

            if (!gunslinger.IsActiveGunslinger())
            {
                return true;
            }

            SpriteBatch spriteBatch = Main.spriteBatch;
            var skill = player.GetModPlayer<SkillPlayer>();
            int tier = MechanicTier.Current();
            bool called = gunslinger.CalledTimer > 0;

            // Dead Eye's key, in rounds: it fills back as it rests.
            int rest = WeakPointRules.RestFor(tier, gunslinger.AccRestCut);
            float fill = skill.CanUseSkill() ? 1f : 1f - skill.SkillCooldown / (float)System.Math.Max(1, rest);
            int turn = Turn(called ? 6 : (int)System.Math.Floor(fill * 6f + 0.001f));
            bool ready = !called && loaded == 6 && skill.CanUseSkill();

            motion.Step(fill, ready);

            Rectangle at = Gauge.Place(player, GaugeArt.Cylinder, 32, out bool onLeft);
            Color gold = new Color(255, 205, 60);
            Color word;

            if (called || ready)
            {
                Color glow = called ? Color.Lerp(new Color(255, 120, 50), Color.White, 0.5f * Gauge.Swell(2f)) : gold;
                GaugeArt.Cylinder.DrawHalo(spriteBatch, at.Location, 0, glow * (0.35f + 0.5f * Gauge.Swell(called ? 2f : 0.8f)));
            }

            GaugeArt.Cylinder.Draw(spriteBatch, at.Location, turn, called ? 7 : loaded, Color.White);

            if (called)
            {
                word = Color.Lerp(gold, Color.White, Gauge.Swell(2f));
                Gauge.Word(spriteBatch, at, onLeft, 1, $"SHOT CALLED {gunslinger.CalledTimer / 60f:0.0} s", word, 0.62f);
            }
            else if (ready)
            {
                Gauge.Burst(spriteBatch, at, motion.SinceFull, gold);
                Gauge.Ready(spriteBatch, at, onLeft, $"DEAD EYE READY x{WeakPointRules.CalledShotFor(tier):0.#}", gold);
            }
            else
            {
                word = new Color(190, 190, 195);
                Gauge.Word(spriteBatch, at, onLeft, 1, $"DEAD EYE {skill.SkillCooldown / 60f:0.0} s", word, 0.62f);
            }

            Gauge.Word(spriteBatch, at, onLeft, -at.Height - 15, WeakPointRules.TierName(tier), new Color(225, 222, 232), 0.5f);

            return true;
        }

        // Loads toward the rounds there are, one notch at a time, and says how far it has turned (in
        // quarters of a notch). A round goes in at the top and the turn carries it on: the cylinder a
        // notch round with n loaded is the one at rest with the top empty, and then with n + 1.
        private static int Turn(int rounds)
        {
            if (rounds < loaded)
            {
                loaded = rounds;
                notch = -1;
                spin = SpinTicks;
            }

            if (spin > 0)
            {
                spin--;
                return spin / (spin > SpinTicks / 2 ? 1 : 3) % 4;
            }

            if (notch < 0 && rounds > loaded)
            {
                notch = 0;
            }

            if (notch < 0)
            {
                return 0;
            }

            notch += rounds - loaded > 1 ? 3 : 1;

            if (notch >= NotchTicks)
            {
                loaded++;
                notch = -1;
                return 0;
            }

            return notch * 4 / NotchTicks;
        }
    }
}
