using System;
using System.Collections.Generic;
using System.Globalization;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Content;

using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

using Eternia.Content.Globals;
using Eternia.Content.Players;
using Eternia.Content.Souls;
using Eternia.Content.Systems;

namespace Eternia.Content.UI
{
    // The damage meter, drawn from BossDamageMeter's snapshot. It lives bottom-right, where nothing of
    // the mod's HUD sits, and lingers ten seconds after the kill so the final tally can be read.
    //
    // Redrawn on 2026-12-28 (D-102; the owner: "me gustaria que mejoraras esto visualmente"). It was a
    // grey line of small print over a flat block of colour, and to someone playing alone that block was
    // always full. Now:
    //
    //   THE HEAD    the boss's own face in a gold slot, its name, what it became, and the clock, on a
    //               band lit in the colour of its rarity;
    //   THE ROWS    one per player who has hurt it, ranked: their face, what they have dealt, and -- when
    //               there is someone to compare with -- a bar in their Soul's colour measured against the
    //               leader's (the WoW convention: the leader's is full), who wears the crown;
    //   THE PULSE   your damage per second as it goes (DamagePulse).
    //
    // It comes in from the side and leaves the same way.
    //
    // YOUR FIGHT (0.4): once the boss is dead the panel grows a card under the rows with what
    // FightReportPlayer counted on this client -- the boss's rarity, the hits you took and what
    // they cost, your deaths, and what your subclass made of it: the Escudero's Retaliations
    // (absorbed -> returned), the Peleador's gates and peak Combo. The balance lens the owner
    // asked for ("solo necesito verificar bien el balanceado del escudero"), read at the end
    // of every fight instead of guessed.
    public class BossDamageMeterUI : ModSystem
    {
        private const int Width = 300;
        private const int MaxRows = 8;
        private const int HeaderHeight = 52;
        private const int LingerTicks = 600;

        // A crowd gets shorter rows: eight players still fit a small screen.
        private const int Crowd = 5;
        private const int TallRow = 38;
        private const int ShortRow = 28;

        private const int PulseHeight = 52;

        private const int ReportRowHeight = 34;
        private const int ReportHeaderHeight = 24;

        private static readonly Color Live = new Color(255, 82, 74);

        private static readonly List<(string label, string value, Color color, EterniaIcons.Icon icon, bool wide)> report =
            new List<(string, string, Color, EterniaIcons.Icon, bool)>();

        private static readonly List<(int player, float damage)> rows =
            new List<(int, float)>();

        private static readonly DamagePulse pulse = new DamagePulse();

        // What is on screen on its way to what is: the totals arrive three times a second, and a row that
        // overtakes another walks to its new place.
        private static readonly float[] shownDamage = new float[Main.maxPlayers];
        private static readonly float[] shownPlace = new float[Main.maxPlayers];

        private static float open;
        private static int bossHead = -1;

        private static int RowHeight => rows.Count >= Crowd ? ShortRow : TallRow;

        // Alone there is nobody to compare with.
        private static bool Alone => rows.Count == 1;

        public override void Unload()
        {
            open = 0f;
            bossHead = -1;
            pulse.Clear();
        }

        public override void OnWorldUnload() => Unload();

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

        // Kept in step with the game, not with the frames, and also while you are dead: the pulse must
        // not lose the seconds you spent on the ground.
        public override void UpdateUI(GameTime gameTime)
        {
            if (Main.dedServ)
            {
                return;
            }

            bool here = Visible(out bool leaving) && rows.Count > 0 && !leaving;
            open = MathHelper.Clamp(open + (here ? 1f : -1f) / 22f, 0f, 1f);

            if (!BossDamageMeter.SnapshotActive)
            {
                rows.Clear();
                return;
            }

            if (pulse.Read(Main.myPlayer))
            {
                Array.Clear(shownDamage, 0, shownDamage.Length);
                Array.Clear(shownPlace, 0, shownPlace.Length);
                bossHead = -1;
            }

            CollectRows();
            FindHead();

            for (int place = 0; place < rows.Count; place++)
            {
                (int player, float damage) = rows[place];

                // A row nobody has seen yet starts where it belongs.
                shownPlace[player] = shownDamage[player] <= 0f ? place : MathHelper.Lerp(shownPlace[player], place, 0.16f);
                shownDamage[player] = Math.Abs(damage - shownDamage[player]) < 1f
                    ? damage
                    : MathHelper.Lerp(shownDamage[player], damage, 0.14f);
            }
        }

        private static bool Visible(out bool leaving)
        {
            leaving = false;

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

            leaving = since >= LingerTicks - 24;
            return true;
        }

        // The face the boss wears on the map: its own at this moment (a Prototype's is its form's), or a
        // piece's when the body has none (the Moon Lord's core). It stays after the kill.
        private static void FindHead()
        {
            if (BossDamageMeter.SnapshotFinal)
            {
                return;
            }

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!BossDamageMeter.IsFightNpc(npc))
                {
                    continue;
                }

                int slot = npc.GetBossHeadTextureIndex();

                if (slot < 0 && npc.type == NPCID.MoonLordCore)
                {
                    slot = NPCID.Sets.BossHeadTextures[NPCID.MoonLordHead];
                }

                if (slot < 0)
                {
                    continue;
                }

                bossHead = slot;

                if (npc.boss)
                {
                    return;
                }
            }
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

        // 1234 -> "1.23k", 1234567 -> "1.23M": the numbers get long fast on a Moon Lord. With a point, as the
        // rest of the English text around them: a computer in Spanish wrote "2,45k".
        public static string Compact(float value)
        {
            if (value >= 1_000_000f)
            {
                return (value / 1_000_000f).ToString("0.##", CultureInfo.InvariantCulture) + "M";
            }

            if (value >= 10_000f)
            {
                return (value / 1_000f).ToString("0.#", CultureInfo.InvariantCulture) + "k";
            }

            if (value >= 1_000f)
            {
                return (value / 1_000f).ToString("0.##", CultureInfo.InvariantCulture) + "k";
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

            report.Add(("HITS TAKEN", fight.HitsTaken == 0 ? "NONE" : fight.HitsTaken.ToString(), fight.HitsTaken == 0 ? Color.Gold : Color.White, EterniaIcons.Icon.Shield, false));
            report.Add(("DAMAGE TAKEN", Compact(fight.DamageTaken), Color.White, EterniaIcons.Icon.Heart, false));

            if (fight.Deaths > 0)
            {
                report.Add(("DEATHS", fight.Deaths.ToString(), Color.OrangeRed, EterniaIcons.Icon.Skull, false));
            }

            if (fight.Retaliations > 0 || local.GetModPlayer<GuardianPlayer>().IsActiveGuardian())
            {
                report.Add(("RETALIATIONS", fight.Retaliations.ToString(), Progression.GuardianBastion.BastionColor, EterniaIcons.Icon.Spear, false));
                report.Add(("ABSORBED > RETURNED", $"{Compact(fight.Absorbed)} > {Compact(fight.Returned)}", Progression.GuardianBastion.BastionColor, EterniaIcons.Icon.Helmet, true));
            }

            if (fight.GatesOpened > 0 || local.GetModPlayer<FighterPlayer>().IsActiveFighter())
            {
                report.Add(("GATES OPENED", fight.GatesOpened.ToString(), Color.OrangeRed, EterniaIcons.Icon.Fist, false));
                report.Add(("PEAK COMBO", fight.PeakCombo.ToString(), Color.OrangeRed, EterniaIcons.Icon.Flame, false));
            }
        }

        private bool Draw()
        {
            Player local = Main.LocalPlayer;

            if (open <= 0f || rows.Count == 0 || !EterniaUI.ShouldDrawPlayerUI(local))
            {
                return true;
            }

            CollectReport(local);

            SpriteBatch spriteBatch = Main.spriteBatch;

            int reportHeight =
                report.Count == 0 ? 0 : ReportHeaderHeight + ReportLines() * ReportRowHeight + 6;

            int height = HeaderHeight + 8 + rows.Count * RowHeight + 8 + reportHeight;
            height += PulseHeight + 6;

            Rectangle panel =
                new Rectangle(
                    Main.screenWidth - Width - 24,
                    Main.screenHeight - height - 36,
                    Width,
                    height);

            panel = EterniaUI.ClampToScreen(panel);

            // In from the edge of the screen, slowing as it arrives.
            float still = 1f - open;
            panel.X += (int)(still * still * (Main.screenWidth - panel.X + 12));

            Color rarity = BossColor(local, out bool rare);

            EterniaUI.DrawPanel(spriteBatch, panel, rarity, 0.94f, 0);

            float seconds = Math.Max(1f, BossDamageMeter.SnapshotElapsedTicks / 60f);

            DrawHead(spriteBatch, panel, rarity, rare, (int)seconds);

            float total = 0f;
            float top = 0f;
            float mine = 0f;

            foreach ((int player, float damage) in rows)
            {
                total += damage;
                top = Math.Max(top, damage);
                mine = player == local.whoAmI ? damage : mine;
            }

            int y = panel.Y + HeaderHeight + 8;

            for (int place = 0; place < rows.Count; place++)
            {
                (int player, float damage) = rows[place];

                Rectangle row =
                    new Rectangle(
                        panel.X + 10,
                        y + (int)Math.Round(shownPlace[player] * RowHeight),
                        panel.Width - 20,
                        RowHeight - 4);

                DrawRow(spriteBatch, row, Main.player[player], place, damage, total, top, seconds, player == local.whoAmI);
            }

            y += rows.Count * RowHeight;

            Rectangle well = new Rectangle(panel.X + 10, y, panel.Width - 20, PulseHeight);
            Color soul = SoulColor(local);

            pulse.Draw(spriteBatch, well, soul, mine / seconds, BossDamageMeter.SnapshotFinal);

            if (report.Count > 0)
            {
                DrawReport(spriteBatch, panel, well.Bottom + 8, local);
            }

            return true;
        }

        // The colour the fight is told in: its rarity's, when the boss has one worth telling.
        private static Color BossColor(Player local, out bool rare)
        {
            var fight = local.GetModPlayer<FightReportPlayer>();
            rare = fight.BossRarity != EterniaGlobalNPC.EnemyRarity.Common;
            return rare ? EterniaGlobalNPC.GetRarityColor(fight.BossRarity) : EterniaUI.Brand;
        }

        private static void Fill(SpriteBatch spriteBatch, int x, int y, int width, int height, Color color)
        {
            if (width > 0 && height > 0)
            {
                spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(x, y, width, height), new Rectangle(0, 0, 1, 1), color);
            }
        }

        // WHO YOU ARE FIGHTING: its face, its name, what it became ("Vessel of the Whip"), and the clock.
        private static void DrawHead(SpriteBatch spriteBatch, Rectangle panel, Color accent, bool rare, int seconds)
        {
            Rectangle band = new Rectangle(panel.X + 6, panel.Y + 6, panel.Width - 12, HeaderHeight - 8);

            // The band is lit from the boss's side and goes out toward the clock, in steps of the art grid.
            for (int x = 0; x < band.Width; x += 4)
            {
                float light = 1f - x / (float)band.Width;
                Color deep = Color.Lerp(new Color(20, 15, 34), accent, 0.08f + 0.34f * light * light);

                Fill(spriteBatch, band.X + x, band.Y, Math.Min(4, band.Width - x), band.Height, deep);
            }

            Fill(spriteBatch, band.X, band.Y, band.Width, 2, Color.White * 0.06f);

            // Embers of its colour rise behind the face.
            Gauge.Motes(
                spriteBatch,
                new Rectangle(band.X + 4, band.Y + 4, 104, band.Height - 8),
                rare ? 10 : 6,
                2.6f,
                Color.Lerp(accent, Color.White, 0.25f) * 0.75f);

            // The gold rule under it.
            Fill(spriteBatch, band.X, band.Bottom, band.Width, 1, EterniaUI.GoldLight * 0.9f);
            Fill(spriteBatch, band.X, band.Bottom + 1, band.Width, 1, EterniaUI.GoldDark);
            Fill(spriteBatch, band.X, band.Bottom + 2, band.Width, 2, EterniaUI.PanelOutline * 0.45f);

            // The face, in the gold slot the menu's pages wear.
            Rectangle slot = new Rectangle(panel.X + 11, panel.Y + 10, 36, 36);
            EterniaUI.FillChamfered(spriteBatch, slot, EterniaUI.PanelOutline, 4);
            EterniaUI.FillChamfered(
                spriteBatch,
                new Rectangle(slot.X + 2, slot.Y + 2, slot.Width - 4, slot.Height - 4),
                Color.Lerp(EterniaUI.PanelBackground, accent, 0.3f + 0.1f * Gauge.Swell(0.5f)),
                3);
            EterniaUI.DrawChamferedBorder(spriteBatch, slot, rare ? Color.Lerp(accent, EterniaUI.GoldLight, 0.35f) : EterniaUI.Gold, 4, 2);
            DrawFace(spriteBatch, slot);

            // The clock.
            string clock = $"{seconds / 60}:{seconds % 60:00}";
            Vector2 clockSize = FontAssets.MouseText.Value.MeasureString(clock) * 0.78f;
            int right = panel.Right - 14;

            EterniaUI.DrawText(spriteBatch, clock, new Vector2(right - clockSize.X, panel.Y + 9), Color.White, 0.78f);

            string state = BossDamageMeter.SnapshotFinal ? "TOTAL" : "LIVE";
            Vector2 stateSize = FontAssets.MouseText.Value.MeasureString(state) * 0.52f;

            EterniaUI.DrawText(
                spriteBatch,
                state,
                new Vector2(right - stateSize.X, panel.Y + 30),
                BossDamageMeter.SnapshotFinal ? EterniaUI.GoldLight : EterniaUI.MutedText,
                0.52f);

            if (!BossDamageMeter.SnapshotFinal)
            {
                Gauge.Dot(spriteBatch, right - stateSize.X - 9, panel.Y + 35, Live * (0.45f + 0.55f * Gauge.Swell(0.8f)), 2);
            }

            // "Prototype-01, Vessel of the Blade": the name, then what it became.
            string full = BossDamageMeter.SnapshotName ?? string.Empty;
            int comma = full.IndexOf(", ", StringComparison.Ordinal);
            string name = comma > 0 ? full.Substring(0, comma) : full;
            string rarity = EterniaGlobalNPC.GetRarityText(Main.LocalPlayer.GetModPlayer<FightReportPlayer>().BossRarity);

            string under =
                comma > 0 ? full.Substring(comma + 2) :
                rare ? rarity :
                "Boss fight";

            int x0 = slot.Right + 9;
            int room = (int)(right - Math.Max(clockSize.X, stateSize.X + 12)) - 8 - x0;

            EterniaUI.DrawText(spriteBatch, FitTo(name, room, 0.8f, 0.6f, out float nameScale), new Vector2(x0, panel.Y + 9 + (0.8f - nameScale) * 12f), EterniaUI.TitleText, nameScale);
            EterniaUI.DrawTrimmedText(spriteBatch, under, new Vector2(x0, panel.Y + 30), room, Color.Lerp(accent, Color.White, 0.4f), 0.6f);
        }

        // A long name is written smaller before it is cut ("The Eater of Worlds").
        private static string FitTo(string text, int room, float scale, float least, out float used)
        {
            float wide = FontAssets.MouseText.Value.MeasureString(text).X;
            used = wide * scale <= room ? scale : Math.Max(least, room / wide);
            return EterniaUI.FitText(text, room + 1, used);
        }

        private static void DrawFace(SpriteBatch spriteBatch, Rectangle slot)
        {
            Asset<Texture2D> asset =
                bossHead >= 0 && bossHead < TextureAssets.NpcHeadBoss.Length ? TextureAssets.NpcHeadBoss[bossHead] : null;

            if (asset == null || !asset.IsLoaded)
            {
                EterniaIcons.DrawCentered(spriteBatch, EterniaIcons.Icon.Skull, slot.Center.ToVector2());
                return;
            }

            // It may lean out of its slot a little; a giant's is made to fit.
            Texture2D face = asset.Value;
            float scale = Math.Min(1f, (slot.Width + 4f) / Math.Max(face.Width, face.Height));
            int width = (int)(face.Width * scale);
            int height = (int)(face.Height * scale);

            spriteBatch.Draw(
                face,
                new Rectangle(slot.Center.X - width / 2, slot.Center.Y - height / 2, width, height),
                new Rectangle(0, 0, face.Width, face.Height),
                Color.White);
        }

        private static void DrawRow(
            SpriteBatch spriteBatch, Rectangle row, Player who, int place, float damage, float total, float top, float seconds, bool you)
        {
            Color color = SoulColor(who);
            bool tall = row.Height >= 30;

            // Yours is the lit one.
            EterniaUI.FillChamfered(spriteBatch, row, you ? Color.Lerp(EterniaUI.PanelSurface, color, 0.16f) : EterniaUI.PanelBackground, 3);

            if (you)
            {
                EterniaUI.DrawChamferedBorder(spriteBatch, row, color * 0.55f, 3, 1);
            }

            Fill(spriteBatch, row.X, row.Y + 3, 2, row.Height - 6, color);

            // Their face, on the colour of their Soul.
            int size = tall ? 30 : 22;
            Rectangle medal = new Rectangle(row.X + 6, row.Y + (row.Height - size) / 2, size, size);
            EterniaUI.FillChamfered(spriteBatch, medal, EterniaUI.PanelOutline, 4);
            EterniaUI.FillChamfered(spriteBatch, new Rectangle(medal.X + 1, medal.Y + 1, size - 2, size - 2), Color.Lerp(EterniaUI.PanelBackground, color, 0.45f), 4);
            Main.MapPlayerRenderer.DrawPlayerHead(Main.Camera, who, medal.Center.ToVector2(), 1f, tall ? 1f : 0.75f, Main.GetPlayerHeadBordersColor(who));

            int left = medal.Right + 8;
            int right = row.Right - 8;

            if (!Alone && place == 0 && tall)
            {
                // The leader's crown, on the corner of the face (a short row has no room for it).
                EterniaIcons.Draw(spriteBatch, EterniaIcons.Icon.Crown, new Vector2(medal.X - 8, medal.Y - 12));
            }

            // What they have dealt, and how much of the whole that is.
            float line = tall ? row.Y + 2 : row.Y + 3;
            string dealt = Compact(shownDamage[who.whoAmI]);
            Vector2 dealtSize = FontAssets.MouseText.Value.MeasureString(dealt) * 0.72f;
            float dealtX = right - dealtSize.X;

            if (!Alone)
            {
                string share = $"{damage / total * 100f:0}%";
                float shareWidth = FontAssets.MouseText.Value.MeasureString(share).X * 0.64f;
                EterniaUI.DrawText(spriteBatch, share, new Vector2(right - shareWidth, line + 2), Color.Lerp(color, Color.White, 0.5f), 0.64f);
                dealtX = right - 42 - dealtSize.X;
            }

            EterniaUI.DrawText(spriteBatch, dealt, new Vector2(dealtX, line), Color.White, 0.72f);

            string rate = $"{Compact(damage / seconds)}/s";
            float rateWidth = FontAssets.MouseText.Value.MeasureString(rate).X * 0.6f;

            string name = Alone ? who.name : $"{place + 1}. {who.name}";
            EterniaUI.DrawTrimmedText(spriteBatch, name, new Vector2(left, line), (int)(dealtX - left - 8), !Alone && place == 0 ? EterniaUI.GoldLight : you ? EterniaUI.TitleText : Color.White, 0.68f);

            if (!tall)
            {
                Bar(spriteBatch, new Rectangle(left, row.Bottom - 6, right - left, 4), damage / top, color);
                return;
            }

            EterniaUI.DrawText(spriteBatch, rate, new Vector2(right - rateWidth, row.Y + 18), Color.Lerp(color, Color.White, 0.5f), 0.6f);

            if (Alone)
            {
                // Nobody to measure against: what you are, in your Soul's colour.
                string calling = who.GetModPlayer<SubclassPlayer>().CurrentSubclass;

                EterniaUI.DrawTrimmedText(
                    spriteBatch,
                    string.IsNullOrEmpty(calling) ? who.GetModPlayer<EterniaPlayer>().EffectiveSoul.ToString() : calling,
                    new Vector2(left, row.Y + 18),
                    (int)(right - rateWidth - left - 8),
                    Color.Lerp(color, Color.White, 0.35f),
                    0.6f);
                return;
            }

            Bar(spriteBatch, new Rectangle(left, row.Y + 23, right - left - 58, 8), damage / top, color);
        }

        // A sunken channel and the light in it: dark at the root, bright at the tip, notched every tenth.
        private static void Bar(SpriteBatch spriteBatch, Rectangle channel, float part, Color color)
        {
            Fill(spriteBatch, channel.X, channel.Y, channel.Width, channel.Height, new Color(12, 10, 22));

            int room = channel.Width - 2;
            int filled = Math.Max(2, (int)(room * MathHelper.Clamp(part, 0f, 1f)) / 2 * 2);
            int inner = channel.Height - 2;
            Color deep = Color.Lerp(color, new Color(20, 12, 40), 0.55f);

            for (int x = 0; x < filled; x += 4)
            {
                float along = x / (float)room;
                Fill(spriteBatch, channel.X + 1 + x, channel.Y + 1, Math.Min(4, filled - x), inner, Color.Lerp(deep, color, 0.25f + 0.75f * along / Math.Max(0.05f, part)));
            }

            Fill(spriteBatch, channel.X + 1, channel.Y + 1, filled, 1, Color.White * 0.32f);

            for (int notch = 1; notch < 10; notch++)
            {
                Fill(spriteBatch, channel.X + 1 + room * notch / 10, channel.Y + 1, 1, inner, EterniaUI.PanelOutline * 0.45f);
            }

            Fill(spriteBatch, channel.X + filled - 1, channel.Y + 1, 2, inner, Color.Lerp(color, Color.White, 0.7f));
        }

        // How many lines of tiles the report takes: two to a line, a wide one alone on its own, and a tile
        // left without a pair takes the line.
        private static int ReportLines()
        {
            int lines = 0;
            bool half = false;

            foreach (var tile in report)
            {
                if (tile.wide)
                {
                    lines++;
                    half = false;
                    continue;
                }

                lines += half ? 0 : 1;
                half = !half;
            }

            return lines;
        }

        // YOUR FIGHT: a rule, the title with the boss's rarity at the right in its colour, then a tile per
        // stat: its picture, the number, and what it is a number of.
        private static void DrawReport(SpriteBatch spriteBatch, Rectangle panel, int y, Player local)
        {
            var fight = local.GetModPlayer<FightReportPlayer>();

            Fill(spriteBatch, panel.X + 10, y, panel.Width - 20, 1, EterniaUI.Gold * 0.7f);

            EterniaUI.DrawText(
                spriteBatch,
                "YOUR FIGHT",
                new Vector2(panel.X + 11, y + 5),
                EterniaUI.TitleText,
                0.6f);

            string rarity = EterniaGlobalNPC.GetRarityText(fight.BossRarity).ToUpperInvariant();
            Vector2 raritySize = FontAssets.MouseText.Value.MeasureString(rarity) * 0.56f;

            EterniaUI.DrawText(
                spriteBatch,
                rarity,
                new Vector2(panel.Right - 12 - raritySize.X, y + 6),
                EterniaGlobalNPC.GetRarityColor(fight.BossRarity),
                0.56f);

            int full = panel.Width - 20;
            int lineY = y + ReportHeaderHeight;
            int left = panel.X + 10;

            for (int i = 0; i < report.Count; i++)
            {
                bool pair = !report[i].wide && i + 1 < report.Count && !report[i + 1].wide;

                DrawTile(spriteBatch, new Rectangle(left, lineY, pair ? (full - 4) / 2 : full, ReportRowHeight - 4), i);

                if (pair)
                {
                    i++;
                    DrawTile(spriteBatch, new Rectangle(left + (full + 4) / 2, lineY, (full - 4) / 2, ReportRowHeight - 4), i);
                }

                lineY += ReportRowHeight;
            }
        }

        private static void DrawTile(SpriteBatch spriteBatch, Rectangle tile, int index)
        {
            (string label, string value, Color color, EterniaIcons.Icon icon, bool _) = report[index];

            EterniaUI.FillChamfered(spriteBatch, tile, new Color(16, 13, 28), 3);
            EterniaUI.DrawChamferedBorder(spriteBatch, tile, EterniaUI.Border * 0.45f, 3, 1);
            EterniaIcons.Draw(spriteBatch, icon, new Vector2(tile.X + 4, tile.Y + (tile.Height - EterniaIcons.Cell) / 2));

            EterniaUI.DrawText(spriteBatch, value, new Vector2(tile.X + 33, tile.Y + 1), color, 0.66f);
            EterniaUI.DrawTrimmedText(spriteBatch, label, new Vector2(tile.X + 33, tile.Y + 16), tile.Width - 38, EterniaUI.MutedText, 0.5f);
        }
    }
}
