using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI;

using Eternia.Content.Globals;
using Eternia.Content.Players;
using Eternia.Content.Souls;
using Eternia.Content.Systems;

namespace Eternia.Content.UI
{
    // The damage meter, drawn from BossDamageMeter's snapshot: one row per player who has hurt
    // the boss, ranked, each a bar in that player's Soul colour scaled against the top damage
    // dealer (the WoW convention: the leader's bar is full, everyone else is a fraction of it),
    // with the damage, the share of the total and the DPS over the fight so far. It lives
    // bottom-right, where nothing of the mod's HUD sits, and lingers ten seconds after the
    // kill so the final tally can actually be read.
    //
    // YOUR FIGHT (0.4): once the boss is dead the panel grows a card under the rows with what
    // FightReportPlayer counted on this client -- the boss's rarity, the hits you took and what
    // they cost, your deaths, and what your subclass made of it: the Escudero's Retaliations
    // (absorbed -> returned), the Peleador's gates and peak Combo. The balance lens the owner
    // asked for ("solo necesito verificar bien el balanceado del escudero"), read at the end
    // of every fight instead of guessed.
    public class BossDamageMeterUI : ModSystem
    {
        private const int Width = 262;
        private const int RowHeight = 20;
        private const int MaxRows = 8;
        private const int HeaderHeight = 26;
        private const int LingerTicks = 600;

        private const int ReportRowHeight = 16;
        private const int ReportHeaderHeight = 22;

        private static readonly List<(string label, string value, Color color)> report =
            new List<(string, string, Color)>();

        private static readonly List<(int player, float damage)> rows =
            new List<(int, float)>();

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(l => l.Name.Equals("Vanilla: Mouse Text"));

            if (index != -1)
            {
                layers.Insert(
                    index,
                    new LegacyGameInterfaceLayer(
                        "Eternia: Boss Damage Meter",
                        Draw,
                        InterfaceScaleType.UI));
            }
        }

        private static bool Visible(out float alpha)
        {
            alpha = 1f;

            if (!BossDamageMeter.SnapshotActive)
            {
                return false;
            }

            if (!BossDamageMeter.SnapshotFinal)
            {
                return true;
            }

            uint since = Main.GameUpdateCount - BossDamageMeter.SnapshotReceivedAt;

            if (since >= LingerTicks)
            {
                BossDamageMeter.SnapshotActive = false;
                return false;
            }

            // Fade over the last two seconds of the linger.
            alpha = MathHelper.Clamp((LingerTicks - since) / 120f, 0f, 1f);
            return true;
        }

        private static void CollectRows()
        {
            rows.Clear();

            for (int i = 0; i < Main.maxPlayers; i++)
            {
                float damage = BossDamageMeter.Snapshot[i];

                if (damage > 0f && Main.player[i] != null && Main.player[i].active)
                {
                    rows.Add((i, damage));
                }
            }

            rows.Sort((a, b) => b.damage.CompareTo(a.damage));

            if (rows.Count > MaxRows)
            {
                rows.RemoveRange(MaxRows, rows.Count - MaxRows);
            }
        }

        private static Color SoulColor(Player player)
        {
            SoulId soul = player.GetModPlayer<EterniaPlayer>().EffectiveSoul;

            return soul switch
            {
                SoulId.Warrior => Color.OrangeRed,
                SoulId.Mage => Color.DeepSkyBlue,
                SoulId.Ranger => Color.LimeGreen,
                SoulId.Summoner => Color.MediumPurple,
                _ => EterniaUI.Brand,
            };
        }

        // 1234 -> "1.2k", 1234567 -> "1.23M": the numbers get long fast on a Moon Lord.
        public static string Compact(float value)
        {
            if (value >= 1_000_000f)
            {
                return $"{value / 1_000_000f:0.##}M";
            }

            if (value >= 10_000f)
            {
                return $"{value / 1_000f:0.#}k";
            }

            if (value >= 1_000f)
            {
                return $"{value / 1_000f:0.##}k";
            }

            return $"{value:0}";
        }

        // The card's lines, from the local player's FightReportPlayer: only once the fight is
        // over, only what applies (a Guardian's lines for a Guardian, a Fighter's for a Fighter,
        // either for anyone who actually used it).
        private static void CollectReport(Player local)
        {
            report.Clear();

            if (!BossDamageMeter.SnapshotFinal)
            {
                return;
            }

            var fight = local.GetModPlayer<FightReportPlayer>();

            if (fight.Tracking || string.IsNullOrEmpty(fight.BossName))
            {
                return;
            }

            report.Add(("HITS TAKEN", fight.HitsTaken == 0 ? "NONE" : fight.HitsTaken.ToString(), fight.HitsTaken == 0 ? Color.Gold : Color.White));
            report.Add(("DAMAGE TAKEN", Compact(fight.DamageTaken), Color.White));

            if (fight.Deaths > 0)
            {
                report.Add(("DEATHS", fight.Deaths.ToString(), Color.OrangeRed));
            }

            if (fight.Retaliations > 0 || local.GetModPlayer<GuardianPlayer>().IsActiveGuardian())
            {
                report.Add(("RETALIATIONS", fight.Retaliations.ToString(), Progression.GuardianBastion.BastionColor));
                report.Add(("ABSORBED > RETURNED", $"{Compact(fight.Absorbed)} > {Compact(fight.Returned)}", Progression.GuardianBastion.BastionColor));
            }

            if (fight.GatesOpened > 0 || local.GetModPlayer<FighterPlayer>().IsActiveFighter())
            {
                report.Add(("GATES OPENED", fight.GatesOpened.ToString(), Color.OrangeRed));
                report.Add(("PEAK COMBO", fight.PeakCombo.ToString(), Color.OrangeRed));
            }
        }

        private bool Draw()
        {
            if (!Visible(out float alpha))
            {
                return true;
            }

            Player local = Main.LocalPlayer;

            if (!EterniaUI.ShouldDrawPlayerUI(local))
            {
                return true;
            }

            CollectRows();

            if (rows.Count == 0)
            {
                return true;
            }

            CollectReport(local);

            SpriteBatch spriteBatch = Main.spriteBatch;
            Texture2D pixel = TextureAssets.MagicPixel.Value;

            int reportHeight =
                report.Count == 0 ? 0 : ReportHeaderHeight + report.Count * ReportRowHeight + 6;

            int height = HeaderHeight + 8 + rows.Count * RowHeight + 8 + reportHeight;

            Rectangle panel =
                new Rectangle(
                    Main.screenWidth - Width - 24,
                    Main.screenHeight - height - 36,
                    Width,
                    height);

            panel = EterniaUI.ClampToScreen(panel);

            EterniaUI.DrawPanel(spriteBatch, panel, EterniaUI.Brand, 0.92f * alpha, HeaderHeight);

            float total = 0f;
            float top = 0f;

            foreach ((int _, float damage) in rows)
            {
                total += damage;
                top = System.Math.Max(top, damage);
            }

            float seconds = System.Math.Max(1f, BossDamageMeter.SnapshotElapsedTicks / 60f);

            string title =
                BossDamageMeter.SnapshotFinal ? "DAMAGE DONE" : "DAMAGE";

            EterniaUI.DrawText(
                spriteBatch,
                title,
                new Vector2(panel.X + 10, panel.Y + 6),
                Color.White * alpha,
                0.62f);

            string subtitle =
                $"{BossDamageMeter.SnapshotName}  {(int)(seconds / 60):0}:{(int)(seconds % 60):00}";

            Vector2 subtitleSize =
                FontAssets.MouseText.Value.MeasureString(subtitle) * 0.52f;

            EterniaUI.DrawText(
                spriteBatch,
                subtitle,
                new Vector2(panel.Right - 10 - subtitleSize.X, panel.Y + 8),
                EterniaUI.MutedText * alpha,
                0.52f);

            int y = panel.Y + HeaderHeight + 8;
            int rank = 1;

            foreach ((int player, float damage) in rows)
            {
                Player who = Main.player[player];
                Color color = SoulColor(who);

                Rectangle bar =
                    new Rectangle(panel.X + 8, y + 2, panel.Width - 16, RowHeight - 4);

                // Trough, then the fill scaled to the leader; the leader's bar is full.
                spriteBatch.Draw(pixel, bar, EterniaUI.PanelSurfaceAlt * (0.9f * alpha));

                int fillWidth =
                    System.Math.Max(2, (int)((bar.Width - 2) * (damage / top)));

                Rectangle fill =
                    new Rectangle(bar.X + 1, bar.Y + 1, fillWidth, bar.Height - 2);

                spriteBatch.Draw(pixel, fill, color * (0.72f * alpha));
                spriteBatch.Draw(
                    pixel,
                    new Rectangle(fill.X, fill.Y, fill.Width, 1),
                    Color.Lerp(color, Color.White, 0.5f) * (0.9f * alpha));

                if (player == local.whoAmI)
                {
                    EterniaUI.DrawBorder(spriteBatch, bar, Color.White * (0.55f * alpha), 1);
                }

                string name = $"{rank}. {who.name}";
                string right =
                    $"{Compact(damage)}  {damage / total * 100f:0}%  {Compact(damage / seconds)}/s";

                Vector2 rightSize =
                    FontAssets.MouseText.Value.MeasureString(right) * 0.52f;

                EterniaUI.DrawText(
                    spriteBatch,
                    EterniaUI.FitText(name, bar.Width - (int)rightSize.X - 16, 0.56f),
                    new Vector2(bar.X + 4, bar.Y + 1),
                    Color.White * alpha,
                    0.56f);

                EterniaUI.DrawText(
                    spriteBatch,
                    right,
                    new Vector2(bar.Right - 4 - rightSize.X, bar.Y + 2),
                    Color.White * (0.95f * alpha),
                    0.52f);

                y += RowHeight;
                rank++;
            }

            if (report.Count > 0)
            {
                DrawReport(spriteBatch, pixel, local, panel, y + 4, alpha);
            }

            return true;
        }

        // YOUR FIGHT: a rule, the title with the boss's rarity at the right in its colour, then
        // one line per stat -- the label muted at the left, the value at the right.
        private static void DrawReport(SpriteBatch spriteBatch, Texture2D pixel, Player local, Rectangle panel, int y, float alpha)
        {
            var fight = local.GetModPlayer<FightReportPlayer>();

            spriteBatch.Draw(
                pixel,
                new Rectangle(panel.X + 8, y, panel.Width - 16, 1),
                EterniaUI.Border * (0.9f * alpha));

            EterniaUI.DrawText(
                spriteBatch,
                "YOUR FIGHT",
                new Vector2(panel.X + 10, y + 4),
                EterniaUI.Brand * alpha,
                0.56f);

            string rarity = EterniaGlobalNPC.GetRarityText(fight.BossRarity).ToUpperInvariant();
            Vector2 raritySize = FontAssets.MouseText.Value.MeasureString(rarity) * 0.52f;

            EterniaUI.DrawText(
                spriteBatch,
                rarity,
                new Vector2(panel.Right - 10 - raritySize.X, y + 5),
                EterniaGlobalNPC.GetRarityColor(fight.BossRarity) * alpha,
                0.52f);

            int lineY = y + ReportHeaderHeight;

            foreach ((string label, string value, Color color) in report)
            {
                Vector2 valueSize = FontAssets.MouseText.Value.MeasureString(value) * 0.52f;

                EterniaUI.DrawText(
                    spriteBatch,
                    label,
                    new Vector2(panel.X + 12, lineY),
                    EterniaUI.MutedText * alpha,
                    0.5f);

                EterniaUI.DrawText(
                    spriteBatch,
                    value,
                    new Vector2(panel.Right - 12 - valueSize.X, lineY),
                    color * alpha,
                    0.52f);

                lineY += ReportRowHeight;
            }
        }
    }
}
