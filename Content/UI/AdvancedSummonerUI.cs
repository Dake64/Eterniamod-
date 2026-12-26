using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

using Eternia.Content.Players;

namespace Eternia.Content.UI
{
    // The Advanced Summoner's gauge (D-052, D-086): a CROWN beside the player. COMMAND gilds it from the
    // band up while the summons fight -- marked x2 while they hit the foe you marked --; whole, it floats
    // and shines: READY. In the ASCENSION it is violet and burns down with the seconds; after it, it
    // RESTS, dark. Under it the ARMY, a light for every slot, lit the ones that are filled: the thing that
    // makes the crown fill faster. Until 2026-12-26 it was a flat bar, with a second COMMAND bar of
    // SubclassResourceUI's on top of it.
    public class AdvancedSummonerUI : ModSystem
    {
        private static Gauge.Motion motion;

        private static readonly Color Gold = new Color(255, 210, 110);

        public override void ModifyInterfaceLayers(System.Collections.Generic.List<GameInterfaceLayer> layers)
        {
            int mouseTextIndex = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text"));

            if (mouseTextIndex != -1)
            {
                layers.Insert(
                    mouseTextIndex,
                    new LegacyGameInterfaceLayer(
                        "Eternia: Advanced Summoner UI",
                        () => EterniaUI.GuardedDraw("Advanced Summoner UI", DrawUI),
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

            var summoner = player.GetModPlayer<AdvancedSummonerPlayer>();

            if (!summoner.IsActiveAdvancedSummoner())
            {
                return true;
            }

            SpriteBatch spriteBatch = Main.spriteBatch;
            GaugeArt art = GaugeArt.Crown;
            int rest = player.GetModPlayer<SkillPlayer>().SkillCooldown;
            bool ascended = summoner.Ascended;
            bool resting = !ascended && rest > 0;
            float percent = summoner.Command / AdvancedSummonerPlayer.MaxCommand;
            bool ready = !ascended && !resting && percent >= 1f;

            motion.Step(
                ascended ? (summoner.AscensionDuration <= 0 ? 0f : summoner.AscensionTicks / (float)summoner.AscensionDuration) : percent,
                ready);

            Rectangle at = Gauge.Place(player, art, 46, out bool onLeft);

            // Whole, or worn: it floats.
            Point crown = at.Location;

            if (ready || ascended)
            {
                crown.Y -= 2 + (int)System.Math.Round(Gauge.Swell(0.5f)) * GaugeArt.Pixel;
                Color glow = ascended ? AdvancedSummonerPlayer.AscensionColor : Gold;
                Rays(spriteBatch, new Vector2(at.Center.X, crown.Y + 26), glow * (0.3f + 0.25f * Gauge.Swell(0.5f)));
                art.DrawHalo(spriteBatch, crown, 0, glow * (0.4f + 0.5f * Gauge.Swell(ascended ? 1.6f : 0.8f)));
            }

            // Dark, and over it what is lit, from the band up.
            int lit = (int)System.Math.Round(motion.Shown * (art.Tall - 2));
            art.Draw(spriteBatch, crown, 0, 0, Color.White);
            art.DrawRows(spriteBatch, crown, ascended ? 2 : 1, 0, art.Tall - 1 - lit, lit + 1, resting ? Color.Gray : Color.White);

            if (ascended)
            {
                Gauge.Motes(spriteBatch, new Rectangle(at.X, at.Y - 18, at.Width, 40), 8, 1.2f, AdvancedSummonerPlayer.AscensionColor);
                Gauge.Word(spriteBatch, at, onLeft, 1, $"ASCENSION {summoner.AscensionTicks / 60f:0.0}s", AdvancedSummonerPlayer.AscensionColor, 0.62f);
            }
            else if (resting)
            {
                // Empty, or a quarter with ETERNAL HOST; Fading Glory still burns for a moment.
                Gauge.Word(spriteBatch, at, onLeft, 1, $"REST {rest / 60f:0.0}s" + (summoner.GloryTicks > 0 ? "  GLORY" : ""), Color.LightGray, 0.62f);
            }
            else if (ready)
            {
                Gauge.Burst(spriteBatch, at, motion.SinceFull, Gold);
                Gauge.Ready(spriteBatch, at, onLeft, "COMMAND - READY", Gold);
            }
            else
            {
                bool marked = summoner.Fighting && summoner.OnMarked;

                Gauge.Word(
                    spriteBatch, at, onLeft, 0,
                    $"{(int)(percent * 100f)}%" + (marked ? "  x" + summoner.MarkedMult.ToString("0.#") : ""),
                    marked ? new Color(215, 170, 255) : Color.Lerp(Color.White, Gold, motion.Shown), 0.72f);
            }

            Army(spriteBatch, at, onLeft, player);

            return true;
        }

        // The ARMY: how many slots are filled out of the cap -- a fuller army fills Command faster.
        private static void Army(SpriteBatch spriteBatch, Rectangle at, bool onLeft, Player player)
        {
            const int Row = 12;

            int cap = player.maxMinions <= 0 ? 1 : player.maxMinions;
            int across = System.Math.Min(cap, Row);
            int left = at.X + (at.Width - across * 6 + 2) / 2;
            left = onLeft ? System.Math.Min(left, at.Right - across * 6 + 2) : System.Math.Max(left, at.X);

            for (int i = 0; i < cap && i < Row * 2; i++)
            {
                float filled = MathHelper.Clamp(player.slotsMinions - i, 0f, 1f);
                int x = left + i % Row * 6;
                int y = at.Bottom + 21 + i / Row * 6;

                Gauge.Dot(spriteBatch, x, y, Color.Lerp(new Color(58, 46, 78), new Color(205, 140, 255), filled), 2);
            }

            Gauge.Word(spriteBatch, at, onLeft, (cap > Row ? 32 : 26), $"ARMY {player.slotsMinions:0.#}/{cap}", Color.MediumPurple, 0.5f);
        }

        // Light behind the crown: seven rays that turn slowly.
        private static void Rays(SpriteBatch spriteBatch, Vector2 centre, Color color)
        {
            for (int ray = 0; ray < 7; ray++)
            {
                Vector2 way = (MathHelper.TwoPi * ray / 7f + Gauge.Time * 0.5f).ToRotationVector2();

                for (int i = 9; i < 20; i++)
                {
                    Vector2 cell = centre + way * i * GaugeArt.Pixel;
                    Gauge.Dot(spriteBatch, cell.X, cell.Y, color * (1f - (i - 9) / 11f), i < 14 ? 2 : 1);
                }
            }
        }
    }
}
