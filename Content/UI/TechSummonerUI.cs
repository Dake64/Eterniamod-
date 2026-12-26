using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

using Eternia.Content.Players;
using Eternia.Content.Tech;

namespace Eternia.Content.UI
{
    // The Tech Summoner's gauge (D-054, D-086): a GEAR beside the player. SCRAP builds it tooth by tooth;
    // whole, it turns: ASSEMBLE is ready (or its rest is left). In the suit it is the suit's PLATES, eight
    // shells round a core in the suit's colour that go out as they break, with which suit it is, the
    // seconds left and the Rail's charge. Until 2026-12-26 it was the shared floating bar; until 2026-12-09
    // the Power Core, with a second bar of SubclassResourceUI's on top of it.
    public class TechSummonerUI : ModSystem
    {
        private static Gauge.Motion motion;

        private const int Teeth = 8;
        private const int CoreColumn = 3;
        private const int SpinRow = 2;

        private static readonly Color ScrapColor = new Color(120, 220, 255);

        private static int stage;
        private static int fresh;

        public override void ModifyInterfaceLayers(System.Collections.Generic.List<GameInterfaceLayer> layers)
        {
            int mouseTextIndex = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text"));

            if (mouseTextIndex != -1)
            {
                layers.Insert(
                    mouseTextIndex,
                    new LegacyGameInterfaceLayer(
                        "Eternia: Tech Summoner UI",
                        () => EterniaUI.GuardedDraw("Tech Summoner UI", DrawUI),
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

            var tech = player.GetModPlayer<TechSummonerPlayer>();

            if (!tech.IsActiveTechSummoner())
            {
                return true;
            }

            SpriteBatch spriteBatch = Main.spriteBatch;
            GaugeArt art = GaugeArt.Gear;
            var skill = player.GetModPlayer<SkillPlayer>();
            float scrap = tech.Scrap / TechSummonerPlayer.MaxScrap;
            bool full = tech.Scrap >= TechSummonerPlayer.MaxScrap;
            bool ready = !tech.Suited && full && skill.CanUseSkill();

            motion.Step(tech.Suited ? tech.Plates / (float)System.Math.Max(1, tech.MaxPlates) : scrap, ready);

            Rectangle at = Gauge.Place(player, art, 32, out bool onLeft);

            if (tech.Suited)
            {
                Color tone = AssembleRules.SuitColor(tech.Suit);
                int plates = (int)System.Math.Ceiling(motion.Shown * Teeth - 0.01f);
                int left = (tech.SuitTimer + 59) / 60;
                string turrets = tech.TurretCount > 0 ? $" +{tech.TurretCount}" : "";

                Lit(plates);
                art.DrawHalo(spriteBatch, at.Location, 0, tone * (0.25f + 0.35f * Gauge.Swell(0.8f)));
                art.Draw(spriteBatch, at.Location, plates, 1, Color.White);
                Core(spriteBatch, at, tone, 0.7f + 0.3f * Gauge.Swell(1.2f));

                Gauge.Word(spriteBatch, at, onLeft, 0, $"{tech.Plates}", Color.White, 0.72f);
                Gauge.Word(
                    spriteBatch, at, onLeft, 17,
                    tech.Suit == SuitKind.Rail && tech.Charge > 0
                        ? $"{tech.Suit}{turrets} {left}s  charge {tech.Charge * 100 / AssembleRules.RailChargeTicks}%"
                        : $"{tech.Suit}{turrets} {left}s",
                    tone, 0.55f);
                Gauge.Word(spriteBatch, at, onLeft, -at.Height - 14, "PLATES", EterniaUI.MutedText, 0.5f);

                return true;
            }

            Lit(full ? Teeth : (int)(motion.Shown * Teeth + 0.01f));

            if (ready)
            {
                // Whole, it turns: three frames are one tooth.
                art.DrawHalo(spriteBatch, at.Location, 0, ScrapColor * (0.3f + 0.45f * Gauge.Swell(0.8f)));
                art.Draw(spriteBatch, at.Location, (int)(Gauge.Time * 9f) % 3, SpinRow, Color.White);
                Core(spriteBatch, at, Color.Lerp(ScrapColor, Color.White, 0.5f * Gauge.Swell(0.8f)), 1f);

                Gauge.Burst(spriteBatch, at, motion.SinceFull, ScrapColor);
                Gauge.Ready(spriteBatch, at, onLeft, "ASSEMBLE", ScrapColor);
                return true;
            }

            art.Draw(spriteBatch, at.Location, stage, 0, full ? Color.Gray : Color.White);

            // The tooth that has just gone on is still hot.
            if (fresh > 0 && stage > 0)
            {
                Vector2 way = (MathHelper.TwoPi * (stage - 1) / Teeth - MathHelper.PiOver2).ToRotationVector2();
                Vector2 tooth = at.Center.ToVector2() + way * 20f;

                for (int i = 0; i < 5; i++)
                {
                    Vector2 spark = tooth + (MathHelper.TwoPi * i / 5f + stage).ToRotationVector2() * (14 - fresh) * 1.1f;
                    Gauge.Dot(spriteBatch, spark.X, spark.Y, new Color(255, 225, 150) * (fresh / 14f));
                }
            }

            if (full)
            {
                // Full, but the key is still resting.
                Gauge.Word(spriteBatch, at, onLeft, 1, $"RESTS {(skill.SkillCooldown + 59) / 60}s", new Color(180, 190, 195), 0.62f);
            }
            else
            {
                Gauge.Count(spriteBatch, at, onLeft, $"{(int)(scrap * 100f)}%", "SCRAP", Color.Lerp(Color.White, ScrapColor, motion.Shown));
            }

            return true;
        }

        private static void Lit(int now)
        {
            fresh = now > stage ? 14 : System.Math.Max(0, fresh - 1);
            stage = now;
        }

        private static void Core(SpriteBatch spriteBatch, Rectangle at, Color tone, float strength) =>
            GaugeArt.Gear.Draw(spriteBatch, at.Location, CoreColumn, SpinRow, Color.Lerp(Color.Black, tone, strength) with { A = 255 });
    }
}
