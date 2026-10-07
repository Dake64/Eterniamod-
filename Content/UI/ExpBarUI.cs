using Eternia.Content.Players;
using Eternia.Content.Progression;
using Eternia.Content.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace Eternia.Content.UI
{
    public class ExpBarUI : UIState
    {
        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            Player player = Main.LocalPlayer;

            // A top strip: steps aside while the settings or the map are up.
            if (!EterniaUI.ShouldDrawHudStrip(player))
            {
                return;
            }

            var levelPlayer =
                player.GetModPlayer<EterniaLevelPlayer>();

            var stats =
                player.GetModPlayer<EterniaStatsPlayer>();

            int statPoints = stats.StatPoints;
            int passivePoints = levelPlayer.passivePoints;
            bool hasPoints = statPoints > 0 || passivePoints > 0;

            // At the world's level cap (LevelCaps, 2026-10-06) the bar holds full, and the line
            // under it says which boss raises the cap and how much EXP waits for it. The points
            // hint keeps that line when there are points to spend: it is the thing to do now.
            bool capped = levelPlayer.AtCap;
            bool hasHint = hasPoints || capped;

            Color accent =
                Color.DeepSkyBlue;

            // With the inventory open the row draws compact and slides clear of the coin and
            // ammo columns (EterniaUI.TryGetTopRowPanel); when even that has no room, not at all.
            bool compact = EterniaUI.TopStripsCompact;

            int height = compact ? (hasHint ? 64 : 44) : (hasHint ? 82 : 56);

            if (!EterniaUI.TryGetTopRowPanel(
                    compact ? 272 : 368,
                    height,
                    14,
                    compact ? 558 : 750,
                    0,
                    out Rectangle panel))
            {
                return;
            }

            EterniaUI.DrawPanel(spriteBatch, panel, accent, 0.82f);

            float progress =
                capped
                    ? 1f
                    : (float)levelPlayer.currentExp /
                        System.Math.Max(1, levelPlayer.expToNextLevel);

            string label =
                capped
                    ? $"Level {levelPlayer.level}   LEVEL CAP"
                    : $"Level {levelPlayer.level}   {levelPlayer.currentExp}/{levelPlayer.expToNextLevel} EXP";

            Rectangle bar =
                compact
                    ? new Rectangle(panel.X + 10, panel.Y + 12, panel.Width - 20, 18)
                    : new Rectangle(panel.X + 12, panel.Y + 17, panel.Width - 24, 22);

            EterniaUI.DrawProgressBar(
                spriteBatch,
                bar,
                progress,
                accent,
                label);

            // LIMIT BROKEN (LimitBreakUI): the bar glows gold and a light sweeps across it, twice
            // -- the eye goes where the room to grow just opened.
            float glow = LimitBreakUI.BarGlow;

            if (glow > 0f)
            {
                Color gold = new Color(255, 205, 90);
                Texture2D pixel = Terraria.GameContent.TextureAssets.MagicPixel.Value;

                EterniaUI.DrawBorder(
                    spriteBatch,
                    new Rectangle(bar.X - 2, bar.Y - 2, bar.Width + 4, bar.Height + 4),
                    gold * glow);

                EterniaUI.DrawBorder(
                    spriteBatch,
                    new Rectangle(bar.X - 4, bar.Y - 4, bar.Width + 8, bar.Height + 8),
                    gold * (0.45f * glow));

                float sweep = LimitBreakUI.BarSweep;

                if (sweep >= 0f)
                {
                    int x = bar.X + (int)((bar.Width - 16) * sweep);

                    spriteBatch.Draw(pixel, new Rectangle(x, bar.Y + 1, 16, bar.Height - 2), Color.White * (0.45f * glow));
                    spriteBatch.Draw(pixel, new Rectangle(x + 5, bar.Y + 1, 6, bar.Height - 2), Color.White * (0.35f * glow));
                }
            }

            if (hasPoints)
            {
                string hint;

                if (statPoints > 0 && passivePoints > 0)
                {
                    hint = $"{statPoints} Stat & {passivePoints} Passive points to spend";
                }
                else if (statPoints > 0)
                {
                    hint = $"{statPoints} Stat point{(statPoints == 1 ? "" : "s")} to spend";
                }
                else
                {
                    hint = $"{passivePoints} Passive point{(passivePoints == 1 ? "" : "s")} to spend";
                }

                // ...and HOW: the hub key, as it is really bound. "3 points to spend" with no way
                // in was the first thing a new player got stuck on (FirstSteps).
                hint += FirstSteps.MenuKeyBound
                    ? $" - press {FirstSteps.MenuKeyLabel}"
                    : $" - bind '{FirstSteps.MenuKeyName}' in {FirstSteps.KeybindsPath}";

                float pulse =
                    0.6f + 0.4f * (float)System.Math.Sin(
                        Main.GlobalTimeWrappedHourly * 5f);

                Color hintColor =
                    Color.Lerp(Color.Gold, Color.White, pulse);

                EterniaUI.DrawCenteredText(
                    spriteBatch,
                    hint,
                    compact
                        ? new Rectangle(panel.X, panel.Y + 36, panel.Width, 22)
                        : new Rectangle(panel.X, panel.Y + 48, panel.Width, 24),
                    hintColor,
                    compact ? 0.48f : 0.56f);
            }
            else if (capped)
            {
                // The short boss names keep the line inside the compact strip.
                string next = LevelCaps.NextBreaker(shortName: true);
                int stored = levelPlayer.StoredExp;

                string capHint =
                    next.Length == 0 ? "The highest level a soul can reach"
                    : stored > 0 ? $"Beat {next} or any new boss ({stored:N0} EXP kept)"
                    : $"Beat {next} or any new boss to rise";

                EterniaUI.DrawCenteredText(
                    spriteBatch,
                    capHint,
                    compact
                        ? new Rectangle(panel.X, panel.Y + 36, panel.Width, 22)
                        : new Rectangle(panel.X, panel.Y + 48, panel.Width, 24),
                    new Color(150, 205, 255),
                    compact ? 0.48f : 0.56f);
            }
        }
    }
}
