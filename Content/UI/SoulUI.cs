using System.Collections.Generic;
using Eternia.Content.Players;
using Eternia.Content.Passives;
using Eternia.Content.Progression;
using Eternia.Content.Souls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI;

namespace Eternia.Content.UI
{
    // THE CHARACTER SHEET. Owner, 2026-09-17, on the old Soul page (seven cards of two numbers
    // each): "esta bien pero le falta algo para que sea mas notable... esta como de relleno...
    // se supone que ahi te dice tus stats como si fuera un personaje de MMORPG". So the page
    // is a sheet now, in two columns:
    //
    //   LEFT, who you are: the level and its EXP; the one thing to do next, on a gold key; your
    //   character on a night sky with the affinities of its Soul round it and the road to its
    //   subclass under it (SoulConstellation); and the mechanic -- its resource as a gauge, its
    //   specialty, the skill's cooldown (and the Fighter's gates).
    //
    //   RIGHT, what you are: OFFENSE / DEFENSE / MOBILITY (and MANA or COMMAND for the classes
    //   that have them), every row a real total the game uses -- and, on hover, WHERE IT COMES
    //   FROM: the stat points, the affinity mastery, the subclass, the milestones, the Combo
    //   and the gates for a Fighter, and "gear, buffs & other passives" for the rest. A number
    //   with its sources is what makes a sheet read as a character and not as filler.
    public class SoulUI : UIState
    {
        // 2026-12-20 (owner: "quiero que nos enfoquemos en todas estas interfaces si puedes
        // mejorarlas dimelas te puedes apoyar con pixel art"): the page is the hub's width now,
        // every row wears an icon (EterniaIcons), the left column tells a PATH instead of a code
        // ("AWAKENS: WALL + LV 20"), the affinities say which subclass each one leads to and which
        // are still sealed (D-061), and the zeros on the right go quiet.
        // 2026-12-23 (owner, on the Passive Tree and the Codex: "mejora el indice de soul y stats para
        // que se vean igual"): the same sky, stones and lit paths as those two pages.
        private const int LeftWidth = 508;
        private const int Gap = 16;
        private const int ExpHeight = 22;      // tall enough for its words
        private const int KeyHeight = 32;
        private const int SmallRow = 21;       // a row of the sheet on a small window; 27 or more on the full page
        private const int TallRow = 36;

        private static readonly Color Offense = new Color(232, 118, 92);
        private static readonly Color Defense = new Color(112, 168, 232);
        private static readonly Color Mobility = new Color(124, 204, 120);
        private static readonly Color Quiet = new Color(120, 110, 150);

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            Player player = Main.LocalPlayer;

            if (!EterniaUI.ShouldDrawPlayerUI(player))
            {
                return;
            }

            var soulPlayer =
                player.GetModPlayer<EterniaPlayer>();

            if (!soulPlayer.HasAnySoul)
            {
                return;
            }

            // Centred like every other page, the size every page of the hub shares, so the tabs
            // rest on its frame. (It used to be a draggable floating widget, from back when it
            // was the mod's only panel.)
            Rectangle panel =
                EterniaUI.GetCenteredPanel(EterniaUI.HubPageWidth, EterniaUI.HubPageHeight, 32);

            if (panel.Contains(Main.MouseScreen.ToPoint()))
            {
                Main.LocalPlayer.mouseInterface = true;
            }

            Color accent =
                GetSoulColor(soulPlayer.ActiveSoul);

            EterniaUI.DrawPanel(spriteBatch, panel, accent);

            if (EterniaUI.DrawCloseButton(spriteBatch, panel, accent))
            {
                SoulUISystem.CloseSoulPanel();
                return;
            }

            Rectangle content =
                new Rectangle(
                    panel.X + 18,
                    panel.Y + 68,
                    panel.Width - 36,
                    panel.Height - 68 - 18);

            if (!soulPlayer.HasClassSoulNow)
            {
                EterniaUI.DrawPageTitle(spriteBatch, panel, EterniaIcons.Icon.Soul, SoulRules.GetDisplayName(soulPlayer.ActiveSoul), "Choose a base class", accent);
                DrawEmptySoul(spriteBatch, content);
                return;
            }

            var sheet = new Sheet(player, soulPlayer);

            EterniaUI.DrawPageTitle(
                spriteBatch,
                panel,
                EterniaIcons.OfSoul(sheet.Soul),
                SoulRules.GetDisplayName(soulPlayer.ActiveSoul),
                sheet.Promoted
                    ? $"Level {sheet.Level}  ·  {sheet.Subclass}  ·  {sheet.TierName}"
                    : $"Level {sheet.Level}  ·  not promoted yet",
                accent);

            int leftWidth = System.Math.Min(LeftWidth, (int)(content.Width * 0.55f));

            Rectangle left =
                new Rectangle(content.X, content.Y, leftWidth, content.Height);

            Rectangle right =
                new Rectangle(
                    content.X + leftWidth + Gap,
                    content.Y,
                    content.Width - leftWidth - Gap,
                    content.Height);

            if (DrawIdentity(spriteBatch, left, player, sheet, accent))
            {
                // The gold key opened another page: this one is closed, stop drawing it.
                return;
            }

            DrawStatSheet(spriteBatch, right, sheet, accent);

            EterniaUI.DrawQueuedTooltip(spriteBatch);
        }

        // =====================================================================================
        // LEFT: WHO YOU ARE
        // =====================================================================================

        private static readonly SoulId[] baseSouls = { SoulId.Warrior, SoulId.Ranger, SoulId.Mage, SoulId.Summoner };

        // An Empty Soul has no class yet: the sky is there, and the stone in it is dark.
        private static void DrawEmptySoul(SpriteBatch spriteBatch, Rectangle content)
        {
            Rectangle sky = content;
            sky.Inflate(-2, -2);
            float time = Main.GlobalTimeWrappedHourly;
            Point heart = new Point(sky.Center.X / 2 * 2, (sky.Center.Y - 50) / 2 * 2);

            PassiveTreeArt.DrawSky(spriteBatch, sky, time * 3f, 0f, time);
            PassiveTreeArt.DrawRing(spriteBatch, heart, 66, 84, time * 0.06f, Quiet, sky);
            PassiveTreeArt.DrawRing(spriteBatch, heart, 72, 40, -time * 0.04f, Quiet * 0.6f, sky);

            // The four classes that wait, two on each side, with the way to each still dark.
            int step = System.Math.Min(130, (sky.Width / 2 - 76 - 50) / 2);

            for (int i = 0; i < baseSouls.Length; i++)
            {
                SoulId soul = baseSouls[i];
                int side = i < 2 ? -1 : 1;
                int far = i == 0 || i == 3 ? 2 : 1;
                Point place = new Point((heart.X + side * (76 + step * far)) / 2 * 2, heart.Y);
                int radius = PassiveTreeLayout.RadiusOf(PassiveTreeLayout.Shape.Master);
                int from = far == 1 ? 76 : 76 + step + radius;

                PassiveTreeArt.DrawMist(spriteBatch, place, GetSoulColor(soul), true, 0.8f, sky);
                PassiveTreeArt.DrawLink(
                    spriteBatch,
                    new Point(heart.X + side * from, heart.Y),
                    new Point(place.X - side * radius, heart.Y),
                    Quiet,
                    PassiveTreeArt.NodeState.Locked,
                    1f,
                    time,
                    sky);
                PassiveTreeArt.DrawSetting(
                    spriteBatch, PassiveTreeLayout.Shape.Master, place, GetSoulColor(soul), PassiveTreeArt.NodeState.NoPoints, false, 1f, time, sky);
                EterniaIcons.DrawClipped(spriteBatch, EterniaIcons.OfSoul(soul), place.ToVector2(), 1f, 0.9f, sky);
                EterniaUI.DrawCenteredText(
                    spriteBatch,
                    ClassPromotionRules.GetBaseClassName(soul),
                    new Rectangle(place.X - 60, place.Y + radius + 8, 120, 14),
                    Color.Lerp(GetSoulColor(soul), Color.White, 0.45f),
                    0.62f);
            }
            PassiveTreeArt.DrawSetting(spriteBatch, PassiveTreeLayout.Shape.Core, heart, Quiet, PassiveTreeArt.NodeState.Locked, false, 1f, time, sky);
            EterniaIcons.DrawClipped(spriteBatch, EterniaIcons.Icon.Soul, heart.ToVector2(), 2f, 0.6f, sky);

            int width = System.Math.Min(560, sky.Width - 40);

            EterniaUI.DrawWrappedText(
                spriteBatch,
                "Empty Soul is equipped. Choose a base class to enable EXP, passives and weapon rules -- the sheet fills in once a class Soul is active.",
                new Rectangle(sky.Center.X - width / 2, heart.Y + 92, width, sky.Bottom - heart.Y - 96),
                EterniaUI.MutedText,
                0.72f,
                22);
        }

        // True when the gold key was clicked and opened another page.
        private static bool DrawIdentity(SpriteBatch spriteBatch, Rectangle column, Player player, Sheet sheet, Color accent)
        {
            Point mouse = Main.MouseScreen.ToPoint();

            // At the world's level cap (LevelCaps) the bar holds full and counts the EXP kept for
            // the boss that raises it.
            EterniaUI.DrawProgressBar(
                spriteBatch,
                new Rectangle(column.X, column.Y, column.Width, ExpHeight),
                sheet.ExpFraction,
                Color.DeepSkyBlue,
                sheet.AtCap
                    ? $"LEVEL CAP {sheet.Level}   {sheet.StoredExp} EXP kept"
                    : $"Level {sheet.Level}   ·   EXP {sheet.CurrentExp} / {sheet.ExpToNext}");

            if (DrawNextKey(spriteBatch, new Rectangle(column.X, column.Y + ExpHeight + 6, column.Width, KeyHeight), sheet))
            {
                return true;
            }

            // A short window gives the sky what the skill's description took: it is on the hover.
            int mechanicHeight = !sheet.Promoted ? 38 : column.Height >= 430 ? 104 : 62;
            Rectangle mechanic = new Rectangle(column.X, column.Bottom - mechanicHeight, column.Width, mechanicHeight);
            int top = column.Y + ExpHeight + KeyHeight + 18;
            Rectangle sky = new Rectangle(column.X + 2, top, column.Width - 4, mechanic.Y - 10 - top);

            DrawConstellation(spriteBatch, sky, player, sheet, accent, mouse);
            DrawMechanic(spriteBatch, mechanic, sheet, accent);
            return false;
        }

        // The one thing to do next, in the Codex's place for it: spend your points; and with none
        // left, the boss that raises your level cap.
        private static bool DrawNextKey(SpriteBatch spriteBatch, Rectangle rect, Sheet sheet)
        {
            if (sheet.UnspentStatPoints > 0 || sheet.UnspentPassivePoints > 0)
            {
                bool stats = sheet.UnspentStatPoints > 0;
                int count = stats ? sheet.UnspentStatPoints : sheet.UnspentPassivePoints;
                string what = stats
                    ? (count == 1 ? "stat point" : "stat points")
                    : (count == 1 ? "passive point" : "passive points");

                if (EterniaUI.DrawGoldButton(
                    spriteBatch,
                    rect,
                    stats ? EterniaIcons.Icon.Stats : EterniaIcons.Icon.Passives,
                    $"{count} {what} to spend",
                    stats ? "Open Stats  >" : "Open Passives  >"))
                {
                    if (stats)
                    {
                        StatsUI.OpenPanel();
                    }
                    else
                    {
                        PassiveUI.OpenPanel();
                    }

                    return true;
                }

                return false;
            }

            int next = BossGuide.NextEntry(LevelCaps.DefeatedMask(), WorldGen.crimson);

            if (EterniaUI.DrawGoldButton(
                spriteBatch,
                rect,
                EterniaIcons.Icon.Codex,
                next < 0 ? "Every boss has fallen" : $"Next: {BossRoad.ShortName(BossCodex.Entries[next])}",
                next < 0 ? "Open Codex  >" : $"level cap +{BossGuide.CapStep(next)}  >"))
            {
                BossLogUI.OpenPanel();
                return true;
            }

            return false;
        }

        private static readonly List<SoulConstellation.Star> stars = new List<SoulConstellation.Star>();

        private static void DrawConstellation(SpriteBatch spriteBatch, Rectangle sky, Player player, Sheet sheet, Color accent, Point mouse)
        {
            stars.Clear();

            foreach ((string name, int value, bool dominant) in sheet.Affinities)
            {
                string leadsTo = LeadsTo(name);

                stars.Add(new SoulConstellation.Star
                {
                    Name = name,
                    LeadsTo = leadsTo,
                    Value = value,
                    Open = ClassPromotionRules.IsAffinityOpen(name),
                    // Once you have a subclass it is yours: a higher affinity does not change it.
                    Chosen = sheet.Promoted ? leadsTo == sheet.Subclass : dominant,
                    Color = PassiveUI.GetAffinityColor(name),
                });
            }

            SoulConstellation.Draw(
                spriteBatch,
                sky,
                player,
                sheet.Soul,
                accent,
                sheet.Promoted ? "AFFINITY" : "AFFINITY  ·  the highest decides your subclass",
                stars,
                PathOf(sheet),
                mouse,
                Main.GlobalTimeWrappedHourly,
                out int star,
                out int step,
                out bool hero);

            if (star >= 0 && stars[star].LeadsTo != null)
            {
                SoulConstellation.Star at = stars[star];

                EterniaUI.QueueTooltip(
                    at.Open ? $"{at.Name}  {at.Value}" : at.Name,
                    at.Open
                        ? new[]
                        {
                            $"Leads to the {at.LeadsTo}.",
                            sheet.Promoted
                                ? (at.Chosen ? "Your subclass: it is yours for good." : "Your subclass is already chosen.")
                                : "At the promotion, your highest open affinity picks your subclass.",
                            "It grows with the nodes of its branch in the passive tree."
                        }
                        : new[] { $"Leads to the {at.LeadsTo}, still being built.", "Sealed: it counts for nothing until a future version opens it." },
                    at.Open ? at.Color : Quiet);
            }
            else if (step >= 0)
            {
                EterniaUI.QueueTooltip(sheet.Promoted ? sheet.Subclass : "Your path", new[] { sheet.NextDeepening }, accent);
            }
            else if (hero)
            {
                EterniaUI.QueueTooltip(
                    player.name,
                    new[] { $"Level {sheet.Level} {(sheet.Promoted ? sheet.Subclass : sheet.ClassName)}", sheet.StatPointsLine, sheet.PassivePointsLine },
                    accent);
            }
        }

        // Three stones of the road. Before the promotion: your Soul -> the Wall of Flesh and the
        // level -> the subclass your affinity points at. After it: your subclass -> Plantera -> the
        // Moon Lord, the bosses that deepen and perfect its mechanic (MechanicTier).
        private static SoulConstellation.Step[] PathOf(Sheet sheet)
        {
            EterniaIcons.Icon[] icons = new EterniaIcons.Icon[3];
            string[] names = new string[3];
            string[] notes = new string[3];
            bool[] lit = new bool[3];

            if (!sheet.Promoted)
            {
                bool predicted = sheet.PredictedSubclass != sheet.ClassName && LeadsFrom(sheet.PredictedSubclass) != null;

                icons[0] = EterniaIcons.OfSoul(sheet.Soul); names[0] = sheet.ClassName; notes[0] = "now"; lit[0] = true;
                icons[1] = EterniaIcons.Icon.WallOfFlesh; names[1] = "Wall of Flesh"; notes[1] = $"+ level {LevelCapRules.PromotionLevel}"; lit[1] = Main.hardMode;
                icons[2] = predicted ? EterniaIcons.OfAffinity(LeadsFrom(sheet.PredictedSubclass)) : EterniaIcons.Icon.Soul;
                names[2] = predicted ? $"{sheet.PredictedSubclass}?" : "Your subclass";
                notes[2] = predicted ? "your affinity" : "your affinity decides";
                lit[2] = false;
            }
            else
            {
                string affinity = LeadsFrom(sheet.Subclass);

                icons[0] = affinity != null ? EterniaIcons.OfAffinity(affinity) : EterniaIcons.OfSoul(sheet.Soul); names[0] = sheet.Subclass; notes[0] = "Awakened"; lit[0] = true;
                icons[1] = EterniaIcons.Icon.Plantera; names[1] = "Plantera"; notes[1] = "Deepened"; lit[1] = sheet.Tier >= MechanicTier.Deepened;
                icons[2] = EterniaIcons.Icon.MoonLord; names[2] = "Moon Lord"; notes[2] = "Perfected"; lit[2] = sheet.Tier >= MechanicTier.Perfected;
            }

            var steps = new SoulConstellation.Step[3];

            for (int i = 0; i < steps.Length; i++)
            {
                steps[i] = new SoulConstellation.Step { Icon = icons[i], Name = names[i], Note = notes[i], Lit = lit[i] };
            }

            return steps;
        }

        // --- The mechanic: its stone (gold turns round it while the skill is ready), the gauge and its words ---
        private static void DrawMechanic(SpriteBatch spriteBatch, Rectangle mechanic, Sheet sheet, Color accent)
        {
            EterniaUI.DrawInsetPlate(spriteBatch, mechanic, accent, EterniaUI.PanelSurface * 0.8f, false);

            if (!sheet.Promoted)
            {
                // Before the promotion there is nothing to show but what is coming: one line, not
                // four lines of "yours at the promotion" in four colours.
                EterniaIcons.Draw(spriteBatch, EterniaIcons.Icon.Lock, new Vector2(mechanic.X + 10, mechanic.Y + 7), 1, 0.7f);
                EterniaUI.DrawTrimmedText(
                    spriteBatch,
                    "Your subclass brings its own mechanic, with its class skill.",
                    new Vector2(mechanic.X + 42, mechanic.Y + 11),
                    mechanic.Width - 54,
                    Color.Lerp(EterniaUI.MutedText, Color.White, 0.3f),
                    0.62f);
                return;
            }

            Point stone = new Point((mechanic.X + 44) / 2 * 2, mechanic.Center.Y / 2 * 2);
            string affinity = LeadsFrom(sheet.Subclass);
            PassiveTreeLayout.Shape shape = mechanic.Height < 100 ? PassiveTreeLayout.Shape.Small : PassiveTreeLayout.Shape.Master;
            float time = Main.GlobalTimeWrappedHourly;

            if (sheet.SkillReady)
            {
                PassiveTreeArt.DrawChosen(spriteBatch, stone, PassiveTreeLayout.RadiusOf(shape), EterniaUI.Gold, time, mechanic);
            }

            PassiveTreeArt.DrawSetting(
                spriteBatch,
                shape,
                stone,
                accent,
                sheet.SkillReady ? PassiveTreeArt.NodeState.Unlocked : PassiveTreeArt.NodeState.Locked,
                false,
                1f,
                time,
                mechanic);
            EterniaIcons.DrawClipped(
                spriteBatch,
                affinity != null ? EterniaIcons.OfAffinity(affinity) : EterniaIcons.OfSoul(sheet.Soul),
                stone.ToVector2(),
                1f,
                sheet.SkillReady ? 1f : 0.6f,
                mechanic);

            int x = mechanic.X + 88;
            int width = mechanic.Right - 12 - x;

            if (sheet.ResourceFraction >= 0f)
            {
                EterniaUI.DrawProgressBar(
                    spriteBatch,
                    new Rectangle(x, mechanic.Y + 9, width, 18),
                    sheet.ResourceFraction,
                    accent,
                    sheet.ResourceText);
            }
            else
            {
                EterniaUI.DrawTrimmedText(spriteBatch, sheet.ResourceText, new Vector2(x, mechanic.Y + 9), width, Color.White, 0.66f);
            }

            if (mechanic.Height < 100)
            {
                EterniaUI.DrawTrimmedText(
                    spriteBatch, sheet.SkillText, new Vector2(x, mechanic.Y + 35), width, sheet.SkillReady ? Color.LightGreen : EterniaUI.MutedText, 0.62f);

                if (mechanic.Contains(Main.MouseScreen.ToPoint()))
                {
                    EterniaUI.QueueTooltip(sheet.Subclass, new[] { sheet.Specialty, sheet.SkillDetail }, accent);
                }

                return;
            }

            EterniaUI.DrawTrimmedText(
                spriteBatch,
                sheet.Specialty,
                new Vector2(x, mechanic.Y + 33),
                width,
                Color.Lerp(EterniaUI.MutedText, Color.White, 0.45f),
                0.58f);

            // Green means one thing on this page: the skill is ready.
            EterniaUI.DrawTrimmedText(
                spriteBatch,
                sheet.SkillText,
                new Vector2(x, mechanic.Y + 54),
                width,
                sheet.SkillReady ? Color.LightGreen : EterniaUI.MutedText,
                0.62f);

            EterniaUI.DrawTrimmedText(
                spriteBatch,
                sheet.SkillDetail,
                new Vector2(x, mechanic.Y + 76),
                width,
                EterniaUI.MutedText,
                0.56f);
        }

        // The subclass an affinity leads to, and back (ClassPromotionRules.PromotionAffinity).
        private static string LeadsTo(string affinity)
        {
            foreach (KeyValuePair<string, string> pair in ClassPromotionRules.PromotionAffinity)
            {
                if (pair.Value == affinity)
                {
                    return pair.Key;
                }
            }

            return null;
        }

        private static string LeadsFrom(string subclass)
        {
            return subclass != null && ClassPromotionRules.PromotionAffinity.TryGetValue(subclass, out string affinity) ? affinity : null;
        }

        // =====================================================================================
        // RIGHT: WHAT YOU ARE
        // =====================================================================================

        private static void DrawStatSheet(SpriteBatch spriteBatch, Rectangle column, Sheet sheet, Color accent)
        {
            EterniaUI.DrawInsetPlate(spriteBatch, column, accent, EterniaUI.PanelSurface * 0.8f, false);

            Point mouse = Main.MouseScreen.ToPoint();

            // The rows share the height there is: a Warrior's eleven stand wide, a Summoner's fifteen
            // still fit a small window.
            int count = 0;

            foreach (SheetGroup group in sheet.Groups)
            {
                count += group.Rows.Count;
            }

            const int HeadHeight = 24, GroupGap = 8, FootHeight = 24;
            int room = column.Height - 10 - FootHeight - sheet.Groups.Count * (HeadHeight + GroupGap);
            int rowHeight = System.Math.Clamp(room / System.Math.Max(1, count), SmallRow, TallRow);
            int y = column.Y + 8;

            foreach (SheetGroup group in sheet.Groups)
            {
                if (y + 24 > column.Bottom)
                {
                    break;
                }

                DrawSectionLabel(spriteBatch, new Rectangle(column.X + 14, y, column.Width - 26, 16), group.Title, group.Color);
                y += HeadHeight;

                foreach (SheetRow row in group.Rows)
                {
                    if (y + rowHeight > column.Bottom - 4)
                    {
                        break;
                    }

                    Rectangle rect = new Rectangle(column.X + 8, y, column.Width - 16, rowHeight);
                    int middle = rect.Y + rowHeight / 2;
                    bool hover = rect.Contains(mouse);

                    // A row at zero goes quiet -- dim icon, dim words, no bar -- so the rows that
                    // DO something stand out instead of a column of empty bars.
                    bool quiet = IsZero(row.Value);

                    if (hover)
                    {
                        spriteBatch.Draw(TextureAssets.MagicPixel.Value, rect, group.Color * 0.14f);
                    }

                    EterniaIcons.Draw(spriteBatch, RowIcon(row.Label, sheet.Soul), new Vector2(rect.X + 4, middle - EterniaIcons.Cell / 2), 1, quiet ? 0.4f : 1f);

                    EterniaUI.DrawText(
                        spriteBatch,
                        row.Label,
                        new Vector2(rect.X + 34, middle - 9),
                        hover ? Color.White : quiet ? Quiet : Color.Lerp(EterniaUI.MutedText, Color.White, 0.45f),
                        0.64f);

                    // Beside the number, a path like the Tree's: a percentage lights it toward 100%, so
                    // a glance tells "a little" from "a lot" before the digits do.
                    if (!quiet && row.BarFraction > 0f && rect.Width >= 330)
                    {
                        PassiveTreeArt.DrawVein(
                            spriteBatch,
                            new Rectangle(rect.X + 178, middle - 5, rect.Width - 178 - 84, 10),
                            row.BarFraction,
                            row.Color);
                    }

                    float valueWidth =
                        FontAssets.MouseText.Value.MeasureString(row.Value).X * 0.68f;

                    EterniaUI.DrawText(
                        spriteBatch,
                        row.Value,
                        new Vector2(rect.Right - 8 - valueWidth, middle - 10),
                        quiet ? Quiet : row.Color,
                        0.68f);

                    if (hover)
                    {
                        EterniaUI.QueueTooltip(row.Label, row.Sources, row.Color);
                    }

                    y += rowHeight;
                }

                y += GroupGap;
            }

            if (y + 16 <= column.Bottom)
            {
                EterniaUI.DrawTrimmedText(
                    spriteBatch,
                    "Hover a row to see where the number comes from.",
                    new Vector2(column.X + 14, column.Bottom - 22),
                    column.Width - 28,
                    EterniaUI.MutedText * 0.8f,
                    0.52f);
            }
        }

        // The icon of a row of the sheet; "<class> damage" wears its Soul's.
        private static EterniaIcons.Icon RowIcon(string label, SoulId soul) => label switch
        {
            "All damage" => EterniaIcons.Icon.Star,
            "Critical chance" => EterniaIcons.Icon.Crosshair,
            "Attack speed" or "Cast speed" => EterniaIcons.Icon.Bolt,
            "Armor penetration" => EterniaIcons.Icon.Spear,
            "Minion slots" => EterniaIcons.Icon.Minion,
            "Whip speed" => EterniaIcons.Icon.Whip,
            "Mana cost" => EterniaIcons.Icon.ManaDrop,
            "Life" => EterniaIcons.Icon.Heart,
            "Defense" => EterniaIcons.Icon.Shield,
            "Damage reduction" => EterniaIcons.Icon.Helmet,
            "Life regen" => EterniaIcons.Icon.Regen,
            "Mana" or "Mana regen" => EterniaIcons.Icon.ManaStar,
            "Move speed" => EterniaIcons.Icon.Boot,
            "Run speed" => EterniaIcons.Icon.Dash,
            _ => EterniaIcons.OfSoul(soul),
        };

        // "+0%", "0", "0 / s": every digit a zero. Read without allocating; it runs per row, per frame.
        private static bool IsZero(string value)
        {
            bool anyDigit = false;

            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];

                if (c >= '1' && c <= '9')
                {
                    return false;
                }

                if (c == '0')
                {
                    anyDigit = true;
                }
            }

            return anyDigit;
        }

        private static void DrawSectionLabel(SpriteBatch spriteBatch, Rectangle rect, string text, Color accent)
        {
            EterniaUI.DrawText(spriteBatch, text, new Vector2(rect.X, rect.Y), accent * 0.95f, 0.56f);

            spriteBatch.Draw(
                TextureAssets.MagicPixel.Value,
                new Rectangle(rect.X, rect.Bottom + 1, rect.Width, 1),
                accent * 0.30f);
        }

        private static Color GetSoulColor(SoulId soul)
        {
            return soul switch
            {
                SoulId.Warrior => Color.OrangeRed,
                SoulId.Mage => Color.DeepSkyBlue,
                SoulId.Ranger => Color.LimeGreen,
                SoulId.Summoner => Color.MediumPurple,
                _ => Color.Gray
            };
        }

        // =====================================================================================
        // THE SHEET: every number, read once a frame, with its sources
        // =====================================================================================

        private readonly struct SheetRow
        {
            public SheetRow(string label, string value, Color color, float barFraction, IEnumerable<string> sources)
            {
                Label = label;
                Value = value;
                Color = color;
                BarFraction = barFraction;
                Sources = sources;
            }

            public string Label { get; }
            public string Value { get; }
            public Color Color { get; }
            public float BarFraction { get; }          // < 0: no bar
            public IEnumerable<string> Sources { get; }
        }

        private readonly struct SheetGroup
        {
            public SheetGroup(string title, Color color, List<SheetRow> rows)
            {
                Title = title;
                Color = color;
                Rows = rows;
            }

            public string Title { get; }
            public Color Color { get; }
            public List<SheetRow> Rows { get; }
        }

        private sealed class Sheet
        {
            public SoulId Soul;
            public int Tier;
            public int UnspentStatPoints;
            public int UnspentPassivePoints;
            public string ClassName;
            public string Subclass;
            public bool Promoted;
            public string PredictedSubclass;
            public int Level;
            public int CurrentExp;
            public int ExpToNext;
            public float ExpFraction;
            public bool AtCap;
            public int StoredExp;
            public string TierName;
            public string NextDeepening;
            public string ResourceText;
            public float ResourceFraction = -1f;
            public string Specialty;
            public string SkillText;
            public string SkillDetail;
            public bool SkillReady;
            public List<(string Name, int Value, bool Dominant)> Affinities = new();
            public string StatPointsLine;
            public string PassivePointsLine;
            public List<SheetGroup> Groups = new();

            public Sheet(Player player, EterniaPlayer soulPlayer)
            {
                var stats = player.GetModPlayer<EterniaStatsPlayer>();
                var level = player.GetModPlayer<EterniaLevelPlayer>();
                var subclassPlayer = player.GetModPlayer<SubclassPlayer>();
                var skill = player.GetModPlayer<SkillPlayer>();
                var milestones = player.GetModPlayer<MilestonePlayer>();

                SoulId soul = soulPlayer.ActiveSoul;
                Soul = soul;

                ClassName = ClassPromotionRules.GetBaseClassName(soul);
                Subclass = subclassPlayer.CurrentSubclass;
                Promoted = Subclass != ClassName && Subclass != ClassPromotionRules.None;
                PredictedSubclass = subclassPlayer.PredictedSubclass();

                Level = level.level;
                CurrentExp = level.currentExp;
                ExpToNext = level.expToNextLevel;
                AtCap = level.AtCap;
                StoredExp = level.StoredExp;
                ExpFraction = AtCap ? 1f : ExpToNext <= 0 ? 0f : MathHelper.Clamp(CurrentExp / (float)ExpToNext, 0f, 1f);

                int tier = MechanicTier.Current();
                Tier = tier;
                TierName = MechanicTier.Name(tier);
                NextDeepening = !Promoted
                    ? $"The Wall of Flesh and level {LevelCapRules.PromotionLevel} grant your subclass (the Eternal reads your soul)."
                    : tier < MechanicTier.Deepened
                        ? "Next: Plantera deepens your mechanic."
                        : tier < MechanicTier.Perfected
                            ? "Next: the Moon Lord perfects your mechanic."
                            : "Your mechanic is in its final form.";

                ResourceText = SubclassResourceText(player, Subclass);
                ResourceFraction = SubclassResourceFraction(player, Subclass);
                Specialty = SubclassSpecialty(Subclass);

                SkillReady = skill.CanUseSkill();
                SkillText = !Promoted
                    ? "Skill: yours at the promotion"
                    : SkillReady
                        ? "Skill: READY"
                        : $"Skill: ready in {skill.SkillCooldown / 60f:0.0} s";
                SkillDetail = SkillDetailFor(player, Subclass);

                foreach ((string name, int value) in AffinitiesOf(soul, stats))
                {
                    Affinities.Add((name, value, false));
                }

                // The open affinities first, highest first; the sealed ones (D-061) after them. The
                // dominant one is the highest OPEN one, the one the promotion would really read.
                Affinities.Sort((a, b) =>
                {
                    bool aOpen = ClassPromotionRules.IsAffinityOpen(a.Name);
                    bool bOpen = ClassPromotionRules.IsAffinityOpen(b.Name);
                    return aOpen != bOpen ? (aOpen ? -1 : 1) : b.Value.CompareTo(a.Value);
                });

                if (Affinities.Count > 0 && Affinities[0].Value > 0 && ClassPromotionRules.IsAffinityOpen(Affinities[0].Name))
                {
                    Affinities[0] = (Affinities[0].Name, Affinities[0].Value, true);
                }

                UnspentStatPoints = stats.StatPoints;
                UnspentPassivePoints = level.passivePoints;

                // Spelled out (it was "V 0 · P 0 · Pr 0 · A 0 · F 0").
                StatPointsLine =
                    $"Vitality {stats.Vitality} · Power {stats.Power} · Precision {stats.Precision} · Agility {stats.Agility} · Focus {stats.Focus}";

                int nodes = stats.UnlockedPassives.Count;
                int marks = milestones.Milestones;
                PassivePointsLine =
                    $"Passives: {nodes} {(nodes == 1 ? "node" : "nodes")} · {marks} {(marks == 1 ? "milestone" : "milestones")}";

                BuildGroups(player, soul, stats, milestones);
            }

            // ---------------------------------------------------------------------------------
            // The rows and their sources
            // ---------------------------------------------------------------------------------

            private void BuildGroups(Player player, SoulId soul, EterniaStatsPlayer stats, MilestonePlayer milestones)
            {
                DamageClass dc = soul switch
                {
                    SoulId.Mage => DamageClass.Magic,
                    SoulId.Ranger => DamageClass.Ranged,
                    SoulId.Summoner => DamageClass.Summon,
                    _ => DamageClass.Melee,
                };

                string dcName = soul switch
                {
                    SoulId.Mage => "Magic",
                    SoulId.Ranger => "Ranged",
                    SoulId.Summoner => "Summon",
                    _ => "Melee",
                };

                int m = milestones.Milestones;
                var fighter = player.GetModPlayer<FighterPlayer>();
                var gates = player.GetModPlayer<FighterSkillPlayer>();
                bool isFighter = Subclass == "Fighter";
                var infinity = player.GetModPlayer<InfinityMagePlayer>();
                bool isInfinity = Subclass == "Infinity Mage";

                // --- OFFENSE -------------------------------------------------------------------
                var offense = new List<SheetRow>();

                {
                    float total = player.GetTotalDamage(dc).ApplyTo(100f) - 100f;
                    var parts = new Parts(total, "%");

                    parts.Add("Power stat", stats.Power * StatCatalog.PowerDamagePerPoint * 100f);
                    parts.Add("Affinity mastery", AffinityDamage(soul, stats) * 100f);
                    parts.Add("Subclass", SubclassDamage(Subclass) * 100f);
                    parts.Add("Milestones", MilestoneDamage(Subclass, m) * 100f);

                    if (isFighter || fighter.IsActiveWarrior())
                    {
                        parts.Add("Combo (held)", (fighter.GetComboMultiplier() - 1f) * 100f);
                    }

                    if (isFighter)
                    {
                        parts.Add("Gates (open)", gates.GateDamageBonus * 100f);
                    }

                    // The Infinity Mage: the well's weight and the Overload, with the arsenal in hand (InfinityMagePlayer.PostUpdateEquips).
                    if (isInfinity)
                    {
                        parts.Add("Overflow (the well)", infinity.WellWeightBonus() * 100f);
                        parts.Add("Overload (open)", infinity.OverloadDamageBonus() * 100f);
                    }

                    offense.Add(new SheetRow($"{dcName} damage", $"+{total:0}%", Color.OrangeRed, total / 100f, parts.Lines("gear, buffs & other passives")));
                }

                {
                    float generic = player.GetDamage(DamageClass.Generic).ApplyTo(100f) - 100f;
                    var parts = new Parts(generic, "%");
                    parts.Add("Power stat", stats.Power * StatCatalog.PowerDamagePerPoint * 100f);
                    offense.Add(new SheetRow("All damage", $"+{generic:0}%", Color.Orange, generic / 100f, parts.Lines("gear, buffs & other passives")));
                }

                {
                    float crit = player.GetTotalCritChance(dc);
                    var parts = new Parts(crit, "%");
                    parts.Add("Precision stat", stats.Precision * StatCatalog.PrecisionCritPerPoint);
                    parts.Add("Affinity mastery", AffinityCrit(soul, stats));
                    parts.Add("Subclass", SubclassCrit(Subclass));
                    parts.Add("Milestones", MilestoneCrit(Subclass, m));
                    offense.Add(new SheetRow("Critical chance", $"{crit:0.#}%", Color.Gold, crit / 100f, parts.Lines("base 4%, gear, buffs & other passives")));
                }

                {
                    float speed = (player.GetTotalAttackSpeed(dc) - 1f) * 100f;
                    var parts = new Parts(speed, "%");
                    parts.Add("Affinity mastery", AffinityAttackSpeed(soul, stats) * 100f);
                    parts.Add("Subclass", SubclassAttackSpeed(Subclass) * 100f);
                    parts.Add("Milestones", MilestoneAttackSpeed(Subclass, m) * 100f);

                    if (fighter.IsActiveWarrior() && fighter.HasActivePassive("Flow State"))
                    {
                        parts.Add("Flow State (Combo)", fighter.Combo * 0.6f);
                    }

                    if (isFighter)
                    {
                        parts.Add("Gates (open)", gates.GateAttackSpeedBonus * 100f);
                    }

                    offense.Add(new SheetRow(soul == SoulId.Mage ? "Cast speed" : "Attack speed", $"+{speed:0}%", Color.LightGreen, speed / 100f, parts.Lines("gear, buffs & other passives")));
                }

                {
                    float pen = player.GetTotalArmorPenetration(dc);
                    var parts = new Parts(pen, "");
                    parts.Add("Affinity mastery", AffinityArmorPen(soul, stats));
                    parts.Add("Subclass", SubclassArmorPen(Subclass));
                    parts.Add("Milestones", MilestoneArmorPen(Subclass, m));
                    offense.Add(new SheetRow("Armor penetration", $"{pen:0}", Color.SandyBrown, -1f, parts.Lines("gear & buffs")));
                }

                if (soul == SoulId.Summoner)
                {
                    offense.Add(new SheetRow("Minion slots", $"{player.maxMinions}", Color.MediumPurple, -1f, new[] { $"Total: {player.maxMinions}", "Subclass: " + SubclassMinions(Subclass), "The rest: gear, buffs & passives" }));
                    float whip = (player.GetTotalAttackSpeed(DamageClass.SummonMeleeSpeed) - 1f) * 100f;
                    offense.Add(new SheetRow("Whip speed", $"+{whip:0}%", Color.LightSteelBlue, whip / 100f, new[] { $"Total: +{whip:0}%", "Gear, buffs & passives" }));
                }

                if (soul == SoulId.Mage)
                {
                    float cost = (player.manaCost - 1f) * 100f;
                    var parts = new Parts(cost, "%");
                    parts.Add("Subclass", SubclassManaCost(Subclass) * 100f);
                    parts.Add("Milestones", MilestoneManaCost(Subclass, m) * 100f);

                    // Overloaded, every spell is free: the whole cost, whatever it was, is the Overload's.
                    if (isInfinity && infinity.Overloaded && infinity.WieldingArsenal)
                    {
                        parts.Add("Overload (open)", -100f);
                    }

                    offense.Add(new SheetRow("Mana cost", $"{(cost >= 0 ? "+" : "")}{cost:0}%", Color.Cyan, -1f, parts.Lines("gear, buffs & passives")));
                }

                Groups.Add(new SheetGroup("OFFENSE", Offense, offense));

                // --- DEFENSE -------------------------------------------------------------------
                var defense = new List<SheetRow>();

                {
                    int life = player.statLifeMax2;
                    var parts = new Parts(life, "");
                    parts.Add("Base & life crystals", player.statLifeMax);
                    parts.Add("Vitality stat", stats.Vitality * StatCatalog.VitalityHpPerPoint);
                    defense.Add(new SheetRow("Life", $"{life}", Color.IndianRed, -1f, parts.Lines("gear, buffs & passives")));
                }

                {
                    int def = player.statDefense;
                    var parts = new Parts(def, "");
                    parts.Add("Affinity mastery", AffinityDefense(soul, stats));
                    parts.Add("Subclass", SubclassDefense(Subclass));
                    parts.Add("Milestones", MilestoneDefense(Subclass, m));
                    defense.Add(new SheetRow("Defense", $"{def}", Color.SteelBlue, -1f, parts.Lines("armour, accessories & buffs")));
                }

                {
                    float reduction = player.endurance * 100f;
                    var parts = new Parts(reduction, "%");
                    parts.Add("Vitality stat", stats.Vitality * StatCatalog.VitalityEndurancePerPoint * 100f);
                    parts.Add("Subclass", SubclassReduction(Subclass) * 100f);
                    parts.Add("Milestones", MilestoneReduction(Subclass, m) * 100f);

                    if (Subclass == "Guardian")
                    {
                        var guardianPlayer = player.GetModPlayer<GuardianPlayer>();
                        parts.Add("Shield up (guard)", guardianPlayer.AuraUp ? ShieldPlayer.GuardEndurance * 100f : 0f);
                        parts.Add("Bastion (planted)", player.GetModPlayer<GuardianSkillPlayer>().Planted ? GuardianBastion.BastionEndurance * 100f : 0f);
                    }

                    defense.Add(new SheetRow("Damage reduction", $"{reduction:0.#}%", Color.LightSkyBlue, reduction / 100f, parts.Lines("gear, buffs & other passives")));
                }

                defense.Add(new SheetRow("Life regen", $"{player.lifeRegen / 2f:0.#} / s", Color.PaleGreen, -1f, new[] { $"Total: {player.lifeRegen / 2f:0.#} life per second", "Regeneration, gear, buffs & passives" }));

                if (soul == SoulId.Mage || soul == SoulId.Summoner)
                {
                    int mana = player.statManaMax2;
                    var parts = new Parts(mana, "");
                    parts.Add("Base & mana crystals", player.statManaMax);
                    parts.Add("Focus stat", stats.Focus * StatCatalog.FocusManaPerPoint);
                    parts.Add("Affinity mastery", AffinityMana(soul, stats));
                    parts.Add("Subclass", SubclassMana(Subclass));
                    parts.Add("Milestones", MilestoneMana(Subclass, m));
                    defense.Add(new SheetRow("Mana", $"{mana}", Color.Cyan, -1f, parts.Lines("gear, buffs & passives")));
                    defense.Add(new SheetRow("Mana regen", $"{player.manaRegen}", Color.Cyan, -1f, new[] { $"Total: {player.manaRegen}", $"Focus stat: +{stats.Focus / StatCatalog.FocusPointsPerManaRegen}", "The rest: regeneration, gear & buffs" }));
                }

                Groups.Add(new SheetGroup("DEFENSE", Defense, defense));

                // --- MOBILITY ------------------------------------------------------------------
                var mobility = new List<SheetRow>();

                {
                    float move = (player.moveSpeed - 1f) * 100f;
                    var parts = new Parts(move, "%");
                    parts.Add("Agility stat", stats.Agility * StatCatalog.AgilityMoveSpeedPerPoint * 100f);
                    parts.Add("Affinity mastery", AffinityMove(soul, stats) * 100f);
                    parts.Add("Subclass", SubclassMove(Subclass) * 100f);
                    parts.Add("Milestones", MilestoneMove(Subclass, m) * 100f);

                    if (fighter.IsActiveWarrior() && fighter.HasActivePassive("Perfect Rhythm"))
                    {
                        parts.Add("Perfect Rhythm (Combo)", fighter.Combo * 0.5f);
                    }

                    if (isFighter)
                    {
                        parts.Add("Gates (open)", gates.GateMoveSpeedBonus * 100f);
                    }

                    mobility.Add(new SheetRow("Move speed", $"{(move >= 0 ? "+" : "")}{move:0}%", Color.LimeGreen, move / 100f, parts.Lines("boots, wings, buffs & other passives")));
                }

                {
                    float run = (player.maxRunSpeed / 3f - 1f) * 100f;   // 3 is a bare player's top speed
                    var parts = new Parts(run, "%");
                    parts.Add("Agility stat", stats.Agility * StatCatalog.AgilityRunSpeedPerPoint * 100f);
                    mobility.Add(new SheetRow("Run speed", $"{(run >= 0 ? "+" : "")}{run:0}%", Color.LimeGreen, run / 100f, parts.Lines("boots, mounts & buffs")));
                }

                Groups.Add(new SheetGroup("MOBILITY", Mobility, mobility));
            }

            // Sums the known sources of a total and words the remainder honestly.
            private sealed class Parts
            {
                private readonly float total;
                private readonly string unit;
                private readonly List<(string, float)> known = new();

                public Parts(float total, string unit)
                {
                    this.total = total;
                    this.unit = unit;
                }

                public void Add(string source, float value)
                {
                    if (System.Math.Abs(value) >= 0.05f)
                    {
                        known.Add((source, value));
                    }
                }

                public IEnumerable<string> Lines(string restLabel)
                {
                    var lines = new List<string> { $"Total: {Format(total)}" };
                    float sum = 0f;

                    foreach ((string source, float value) in known)
                    {
                        lines.Add($"{source}: {Format(value)}");
                        sum += value;
                    }

                    float rest = total - sum;

                    if (System.Math.Abs(rest) >= 0.05f)
                    {
                        lines.Add($"The rest ({restLabel}): {Format(rest)}");
                    }

                    return lines;
                }

                private string Format(float value)
                {
                    string sign = value > 0f && unit == "%" ? "+" : "";
                    return $"{sign}{value:0.#}{unit}";
                }
            }

            // --- The mod's own sources, by class and subclass (mirrors EterniaStatsPlayer.
            // ApplyAffinityMastery, SubclassEffectsPlayer and MilestonePlayer) ---------------

            private static int Cap(int affinity) => System.Math.Min(affinity, 100);

            private static float AffinityDamage(SoulId soul, EterniaStatsPlayer s) => soul switch
            {
                SoulId.Warrior => (Cap(s.BleedAffinity) + Cap(s.RageAffinity)) * 0.0018f,
                SoulId.Ranger => Cap(s.EnergyAffinity) * 0.0018f,
                SoulId.Mage => (Cap(s.ElementalAffinity) + Cap(s.CurseAffinity)) * 0.0018f,
                SoulId.Summoner => (Cap(s.BeastAffinity) + Cap(s.ShadowAffinity)) * 0.0018f,
                _ => 0f,
            };

            private static float AffinityCrit(SoulId soul, EterniaStatsPlayer s) => soul switch
            {
                SoulId.Warrior => Cap(s.PrecisionAffinity) * 0.12f,
                SoulId.Ranger => Cap(s.BowAffinity) * 0.12f,
                _ => 0f,
            };

            // The Summoner's Tech affinity: armor penetration (EterniaStatsPlayer; it was a crit summons
            // never land until 2026-12-10).
            private static float AffinityArmorPen(SoulId soul, EterniaStatsPlayer s) =>
                soul == SoulId.Summoner ? Cap(s.TechAffinity) / 10 : 0f;

            private static float AffinityAttackSpeed(SoulId soul, EterniaStatsPlayer s) => soul switch
            {
                SoulId.Warrior => Cap(s.ComboAffinity) * 0.0012f,
                SoulId.Ranger => Cap(s.GunAffinity) * 0.0012f,
                SoulId.Summoner => Cap(s.FusionAffinity) * 0.0012f,
                _ => 0f,
            };

            private static int AffinityDefense(SoulId soul, EterniaStatsPlayer s) =>
                soul == SoulId.Warrior ? Cap(s.DefenseAffinity) / 12 : 0;

            private static float AffinityMove(SoulId soul, EterniaStatsPlayer s) =>
                soul == SoulId.Ranger ? Cap(s.MusicAffinity) * 0.0015f : 0f;

            private static int AffinityMana(SoulId soul, EterniaStatsPlayer s) =>
                soul == SoulId.Mage ? Cap(s.InfinityAffinity) / 4 : 0;

            private static float SubclassDamage(string sub) => sub switch
            {
                "Swordsman" => 0.10f, "Stunner" => 0.08f, "Gunslinger" => 0.08f, "Energy Gunner" => 0.12f,
                "Elementalist" => 0.15f, "Cursed Mage" => 0.20f, "Necromancer" => 0.10f,
                "Beast Tamer" => 0.15f, "Tech Summoner" => 0.12f, _ => 0f,
            };

            private static float SubclassCrit(string sub) => sub switch
            {
                "Yoyo Master" => 10f, "Archer" => 8f, "Energy Gunner" => 5f, _ => 0f,
            };

            private static float SubclassAttackSpeed(string sub) => sub switch
            {
                "Fighter" => 0.12f, "Gunslinger" => 0.12f, "Advanced Summoner" => 0.10f, _ => 0f,
            };

            private static float SubclassArmorPen(string sub) => sub == "Swordsman" ? 5f : 0f;

            // The Mage's mana (SubclassEffectsPlayer): the Infinity Mage's flat well and discount.
            private static int SubclassMana(string sub) => sub switch { "Infinity Mage" => 20, "Necromancer" => 20, _ => 0 };

            private static float SubclassManaCost(string sub) => sub == "Infinity Mage" ? -0.15f : 0f;

            private static int SubclassDefense(string sub) => sub switch { "Guardian" => 8, "Tech Summoner" => 5, _ => 0 };

            private static float SubclassReduction(string sub) => sub == "Guardian" ? 0.08f : 0f;

            private static float SubclassMove(string sub) => sub switch
            {
                "Fighter" => 0.10f, "Virtuoso" => 0.05f, "Arcane Bard" => 0.08f, _ => 0f,
            };

            private static string SubclassMinions(string sub) => sub switch
            {
                "Beast Tamer" => "+1", "Advanced Summoner" => "+1", "Tech Summoner" => "+1", _ => "+0",
            };

            private static float MilestoneDamage(string sub, int m) => m * (sub switch
            {
                "Swordsman" => 0.04f, "Fighter" => 0.02f, "Yoyo Master" => 0.02f, "Berserker" => 0.05f,
                "Stunner" => 0.03f, "Energy Gunner" => 0.03f, "Gunslinger" => 0.02f,
                "Elementalist" => 0.05f, "Cursed Mage" => 0.04f, "Arcane Bard" => 0.03f,
                "Beast Tamer" => 0.05f, "Advanced Summoner" => 0.02f, "Tech Summoner" => 0.02f, _ => 0f,
            });

            private static float MilestoneCrit(string sub, int m) => m * (sub switch
            {
                "Yoyo Master" => 3f, "Energy Gunner" => 3f, _ => 0f,
            });

            private static float MilestoneAttackSpeed(string sub, int m) => m * (sub switch
            {
                "Fighter" => 0.03f, "Gunslinger" => 0.04f, "Advanced Summoner" => 0.04f, _ => 0f,
            });

            private static float MilestoneArmorPen(string sub, int m) => m * (sub switch
            {
                "Swordsman" => 2f, "Cursed Mage" => 2f, "Tech Summoner" => 2f, _ => 0f,
            });

            private static int MilestoneDefense(string sub, int m) => sub == "Guardian" ? m * 3 : 0;

            private static int MilestoneMana(string sub, int m) => sub == "Infinity Mage" ? m * 8 : 0;

            private static float MilestoneManaCost(string sub, int m) => sub == "Infinity Mage" ? m * -0.02f : 0f;

            private static float MilestoneReduction(string sub, int m) => sub == "Guardian" ? m * 0.02f : 0f;

            private static float MilestoneMove(string sub, int m) => m * (sub switch
            {
                "Virtuoso" => 0.03f, "Arcane Bard" => 0.03f, _ => 0f,
            });

            private static IEnumerable<(string, int)> AffinitiesOf(SoulId soul, EterniaStatsPlayer s)
            {
                switch (soul)
                {
                    case SoulId.Warrior:
                        yield return ("Bleed", s.BleedAffinity);
                        yield return ("Combo", s.ComboAffinity);
                        yield return ("Defense", s.DefenseAffinity);
                        yield return ("Precision", s.PrecisionAffinity);
                        yield return ("Rage", s.RageAffinity);
                        yield return ("Control", s.ControlAffinity);
                        break;
                    case SoulId.Mage:
                        yield return ("Elemental", s.ElementalAffinity);
                        yield return ("Curse", s.CurseAffinity);
                        yield return ("Infinity", s.InfinityAffinity);
                        yield return ("Arcane", s.ArcaneAffinity);
                        break;
                    case SoulId.Ranger:
                        yield return ("Energy", s.EnergyAffinity);
                        yield return ("Bow", s.BowAffinity);
                        yield return ("Gun", s.GunAffinity);
                        yield return ("Music", s.MusicAffinity);
                        break;
                    case SoulId.Summoner:
                        yield return ("Beast", s.BeastAffinity);
                        yield return ("Fusion", s.FusionAffinity);
                        yield return ("Tech", s.TechAffinity);
                        yield return ("Shadow", s.ShadowAffinity);
                        break;
                }
            }

            // ---------------------------------------------------------------------------------
            // The mechanic's words
            // ---------------------------------------------------------------------------------

            private static string SkillDetailFor(Player player, string subclass)
            {
                switch (subclass)
                {
                    case "Fighter":
                        var fighter = player.GetModPlayer<FighterPlayer>();
                        var gates = player.GetModPlayer<FighterSkillPlayer>();

                        if (gates.GateOpen)
                        {
                            return $"{FighterGates.NameOf(gates.GateTier)} open, {gates.GateTicksLeft / 60f:0.0} s -- +{gates.GateDamageBonus * 100f:0}% damage";
                        }

                        return fighter.AtMaxCombo
                            ? "At max Combo: sacrifice it to open the first gate"
                            : $"Reach max Combo ({fighter.EffectiveMaxCombo}) to open a gate";
                    case "Swordsman":
                        return "Crimson Execution: executes everything bleeding nearby";
                    case "Elementalist":
                        var elem = player.GetModPlayer<ElementalistPlayer>();

                        return elem.Infused
                            ? $"{ElementalAttunement.InfusionNames[elem.InfusedElement]}: your missiles are infused ({elem.InfusionTimer / 60f:0.0} s)"
                            : elem.LinkFull
                                ? $"{ElementalAttunement.InfusionNames[elem.Element]}: the Elemental Link is full -- infuse your missiles"
                                : $"Cast any spell to fill the Elemental Link ({(int)elem.Link}/{ElementalistPlayer.MaxLink})";
                    case "Cursed Mage":
                        var cursed = player.GetModPlayer<CursedMagePlayer>();

                        if (cursed.Unleashed)
                        {
                            return $"UNLEASHED: +{cursed.BurstPower * 100f:0}% magic damage, {cursed.BurstTicks / 60f:0.0} s left -- the curse eats {cursed.BurstDrainPerSecond} life a second";
                        }

                        if (cursed.Collapsing)
                        {
                            return $"COLLAPSE: the curse drains {cursed.CollapseDrainPerSecond} life a second -- unleash it";
                        }

                        return cursed.TotalCorruption >= CursedCorruption.BurstMin
                            ? CursedCorruption.BurstText(MechanicTier.Current())
                            : $"Wear curse gear to carry {CursedCorruption.BurstMin} Corruption, then unleash it";
                    case "Infinity Mage":
                        var infinityMage = player.GetModPlayer<InfinityMagePlayer>();

                        if (infinityMage.Overloaded)
                        {
                            return $"Overloaded: {infinityMage.OverloadTicksLeft / 60f:0.0} s left -- your arsenal casts free, +{infinityMage.OverloadDamageBonus() * 100f:0}% damage, {infinityMage.OrbitingDrops().Count} drops fire with it, your mana shields you";
                        }

                        return infinityMage.OverflowFull
                            ? "The well is full: open the Arcane Overload"
                            : $"Fill the well to {(int)InfinityOverflow.Max} by casting (never another subclass's weapon; more per cast the more it costs)";
                    case "Guardian":
                        var guardian = player.GetModPlayer<GuardianPlayer>();
                        var bastion = player.GetModPlayer<GuardianSkillPlayer>();

                        if (bastion.Planted)
                        {
                            int returns = GuardianBastion.RetaliationDamage(bastion.Absorbed, player.statDefense, guardian.AuraDamageMultiplier());
                            return $"Planted: {bastion.BastionTicksLeft / 60f:0.0} s left, {bastion.Absorbed} absorbed -- the Retaliation returns {returns}";
                        }

                        return guardian.GuardFull
                            ? (guardian.AuraUp ? "Guard full: plant the shield for a Bastion" : "Guard full: raise a shield, then plant it")
                            : $"Build Guard to {GuardianBastion.GuardMax} with the shield up (pulses that land, blows taken)";
                    case "Warrior":
                    case "Mage":
                    case "Ranger":
                    case "Summoner":
                        return "The passive tree's dominant affinity decides it";
                    default:
                        return "";
                }
            }

            // Themed one-liner: what this subclass's mechanic is about.
            private static string SubclassSpecialty(string subclass) => subclass switch
            {
                "Warrior" => "Not promoted - build affinity to promote",
                "Mage" => "Not promoted - build affinity to promote",
                "Ranger" => "Not promoted - build affinity to promote",
                "Summoner" => "Not promoted - build affinity to promote",
                "Swordsman" => "Bleed swords + Crimson Execution",
                "Fighter" => "The Combo, and the gates it opens",
                "Guardian" => "The shield's aura, the reflect, and the Bastion",
                "Yoyo Master" => "Precision stacks into True Strike",
                "Berserker" => "Rage builds into an Overrage frenzy",
                "Stunner" => "Charge melee to stun on hit",
                "Archer" => "Mark your prey; at a full bar, the Hawk's Eye",
                "Gunslinger" => "Shoot the weak points; Dead Eye calls the shot",
                "Energy Gunner" => "Build heat, then spend it all on the Discharge",
                "Virtuoso" => "Play note melodies for buffs",
                "Elementalist" => "One element, the chain you fed, and the missiles its Link infuses",
                "Cursed Mage" => "Corruption: power and poison, and the Burst that unleashes it",
                "Infinity Mage" => "The Mage perfected: the well, and the Overload it opens",
                "Arcane Bard" => "Keep the Crescendo momentum going",
                "Necromancer" => "Reserve life + mana to raise a soul-collected army",
                "Beast Tamer" => "Tame creatures; their blood turns one PRIMAL",
                "Advanced Summoner" => "The Summoner improved: more slots, and the Ascension",
                "Tech Summoner" => "Your drones drop scrap; ASSEMBLE them into a suit",
                _ => "-"
            };

            // The subclass's live resource, as a fraction for the gauge (or -1 when it has no
            // scale of its own).
            private static float SubclassResourceFraction(Player player, string subclass)
            {
                switch (subclass)
                {
                    case "Swordsman":
                        return player.GetModPlayer<CrimsonTrailPlayer>().CrimsonTrail / 100f;
                    case "Fighter":
                        var fighter = player.GetModPlayer<FighterPlayer>();
                        return fighter.EffectiveMaxCombo <= 0 ? 0f : fighter.Combo / (float)fighter.EffectiveMaxCombo;
                    case "Guardian":
                        return player.GetModPlayer<GuardianPlayer>().Guard / (float)GuardianBastion.GuardMax;
                    case "Yoyo Master":
                        return player.GetModPlayer<YoyoMasterPlayer>().precisionStacks / 5f;
                    case "Stunner":
                        var stunner = player.GetModPlayer<StunnerPlayer>();
                        return stunner.MaxCharge <= 0 ? 0f : stunner.Charge / (float)stunner.MaxCharge;
                    case "Archer":
                        return player.GetModPlayer<ArcherPlayer>().Focus / 100f;
                    case "Gunslinger":
                        // Dead Eye's key: full when it is ready, filling back as it rests.
                        var deadEye = player.GetModPlayer<SkillPlayer>();
                        return deadEye.CanUseSkill() ? 1f : 1f - deadEye.SkillCooldown / (float)WeakPointRules.RestFor(MechanicTier.Current(), player.GetModPlayer<GunslingerPlayer>().AccRestCut);
                    case "Energy Gunner":
                        return player.GetModPlayer<EnergyShooterPlayer>().HeatPercent / 100f;
                    case "Virtuoso":
                        return player.GetModPlayer<VirtuosoPlayer>().Notes.Count / 3f;
                    case "Elementalist":
                        return player.GetModPlayer<ElementalistPlayer>().Link / ElementalistPlayer.MaxLink;
                    case "Cursed Mage":
                        return player.GetModPlayer<CursedMagePlayer>().TotalCorruption / (float)CursedCorruption.Max;
                    case "Infinity Mage":
                        var infinityGauge = player.GetModPlayer<InfinityMagePlayer>();
                        return infinityGauge.Overloaded
                            ? (infinityGauge.OverloadDuration <= 0 ? 0f : infinityGauge.OverloadTicksLeft / (float)infinityGauge.OverloadDuration)
                            : infinityGauge.Overflow / InfinityOverflow.Max;
                    case "Arcane Bard":
                        return player.GetModPlayer<ArcaneBardPlayer>().Crescendo / 100f;
                    case "Necromancer":
                        return player.GetModPlayer<NecromancerPlayer>().ReservedLifeFraction;
                    case "Beast Tamer":
                        return player.GetModPlayer<BeastTamerPlayer>().Ferocity / 100f;
                    case "Advanced Summoner":
                        return player.GetModPlayer<AdvancedSummonerPlayer>().Command / 100f;
                    case "Tech Summoner":
                        return player.GetModPlayer<TechSummonerPlayer>().Scrap / TechSummonerPlayer.MaxScrap;
                    default:
                        return -1f;
                }
            }

            // The subclass's live resource, in words. Un-promoted base classes have no resource
            // at all (removed on purpose); each promotion shows its own mechanic's value.
            private static string SubclassResourceText(Player player, string subclass)
            {
                switch (subclass)
                {
                    case "Warrior":
                    case "Mage":
                    case "Ranger":
                    case "Summoner":
                        return "No resource yet - promote to gain one";

                    case "Swordsman":
                        return $"Crimson Trail {player.GetModPlayer<CrimsonTrailPlayer>().CrimsonTrail}/100";
                    case "Fighter":
                        var fighter = player.GetModPlayer<FighterPlayer>();
                        return $"Combo {fighter.Combo}/{fighter.EffectiveMaxCombo}";
                    case "Guardian":
                        var guardian = player.GetModPlayer<GuardianPlayer>();
                        var bastion = player.GetModPlayer<GuardianSkillPlayer>();
                        return bastion.Planted
                            ? $"Bastion {bastion.BastionTicksLeft / 60f:0.0} s, absorbed {bastion.Absorbed}"
                            : $"Guard {guardian.Guard}/{GuardianBastion.GuardMax}" + (guardian.AuraUp ? " (shield up)" : "");
                    case "Yoyo Master":
                        return $"Precision {player.GetModPlayer<YoyoMasterPlayer>().precisionStacks}/5";
                    case "Berserker":
                        var berserker = player.GetModPlayer<BerserkerPlayer>();
                        return berserker.Overrage
                            ? $"Rage {berserker.Rage} (OVERRAGE)"
                            : $"Rage {berserker.Rage}";
                    case "Stunner":
                        var stunner = player.GetModPlayer<StunnerPlayer>();
                        return $"Charge {stunner.Charge}/{stunner.MaxCharge}";

                    case "Archer":
                        var ar = player.GetModPlayer<ArcherPlayer>();
                        return ar.Eye
                            ? $"HAWK'S EYE {ar.EyeTimer / 60f:0.0} s"
                            : ar.EyeReady
                                ? "Focus 100/100 (HAWK'S EYE READY)"
                                : $"Focus {(int)ar.Focus}/100";
                    case "Gunslinger":
                        var gn = player.GetModPlayer<GunslingerPlayer>();
                        var gnKey = player.GetModPlayer<SkillPlayer>();
                        return gn.CalledTimer > 0
                            ? "DEAD EYE: shot called"
                            : gnKey.CanUseSkill()
                                ? $"{WeakPointRules.TierName(MechanicTier.Current())} (DEAD EYE READY)"
                                : $"{WeakPointRules.TierName(MechanicTier.Current())} (Dead Eye {gnKey.SkillCooldown / 60f:0.0} s)";
                    case "Energy Gunner":
                        var eg = player.GetModPlayer<EnergyShooterPlayer>();
                        return eg.Overheated
                            ? "Heat: OVERHEATED"
                            : eg.AtRedLine
                                ? $"Heat {(int)eg.HeatPercent}% (OVERLOAD {eg.NextDischarge})"
                                : eg.DischargeReady
                                    ? $"Heat {(int)eg.HeatPercent}% (DISCHARGE {eg.NextDischarge})"
                                    : $"Heat {(int)eg.HeatPercent}%";
                    case "Virtuoso":
                        return $"Notes {player.GetModPlayer<VirtuosoPlayer>().Notes.Count}/3";

                    case "Elementalist":
                        var elementalist = player.GetModPlayer<ElementalistPlayer>();
                        return $"{elementalist.ElementName} Lv.{elementalist.MasteryLevel}, Link {(int)elementalist.Link}/{ElementalistPlayer.MaxLink}";
                    case "Cursed Mage":
                        var cursedLoad = player.GetModPlayer<CursedMagePlayer>();
                        return $"Corruption {cursedLoad.TotalCorruption}/{CursedCorruption.Max}"
                            + (cursedLoad.Collapsing ? " (COLLAPSE)" : cursedLoad.WornCorruption > 0 ? $" ({cursedLoad.WornCorruption} worn)" : "")
                            + $", energy {cursedLoad.CursedEnergy}/{cursedLoad.MaxCursedEnergy}";
                    case "Infinity Mage":
                        var infinityWell = player.GetModPlayer<InfinityMagePlayer>();
                        return infinityWell.Overloaded
                            ? $"Overload {infinityWell.OverloadTicksLeft / 60f:0.0} s"
                            : $"Overflow {(int)infinityWell.Overflow}/{(int)InfinityOverflow.Max}" + (infinityWell.Brimming ? " (brimming)" : "");
                    case "Arcane Bard":
                        return $"Crescendo {(int)player.GetModPlayer<ArcaneBardPlayer>().Crescendo}/100";

                    case "Necromancer":
                        var necro = player.GetModPlayer<NecromancerPlayer>();
                        return $"Reserved life {(int)(necro.ReservedLifeFraction * 100)}% ({necro.ActiveNecroSummons} undead)";
                    case "Beast Tamer":
                        return $"Ferocity {(int)player.GetModPlayer<BeastTamerPlayer>().Ferocity}/100";
                    case "Advanced Summoner":
                        return $"Command {(int)player.GetModPlayer<AdvancedSummonerPlayer>().Command}/100";
                    case "Tech Summoner":
                        return $"Scrap {(int)player.GetModPlayer<TechSummonerPlayer>().Scrap}/100";

                    default:
                        return "-";
                }
            }
        }
    }
}
