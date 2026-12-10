using System.Collections.Generic;
using Eternia.Content.Players;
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
    //   LEFT, who you are: the Soul and the subclass with the mechanic's tier and what deepens
    //   it next, the level and its EXP; the mechanic -- its resource as a gauge, its specialty,
    //   the skill's cooldown (and the Fighter's gates); the affinities of your Soul as bars,
    //   the dominant one pointing at the promotion it buys; and the points you have spent.
    //
    //   RIGHT, what you are: OFFENSE / DEFENSE / MOBILITY (and MANA or COMMAND for the classes
    //   that have them), every row a real total the game uses -- and, on hover, WHERE IT COMES
    //   FROM: the stat points, the affinity mastery, the subclass, the milestones, the Combo
    //   and the gates for a Fighter, and "gear, buffs & other passives" for the rest. A number
    //   with its sources is what makes a sheet read as a character and not as filler.
    public class SoulUI : UIState
    {
        private const int LeftWidth = 268;
        private const int Gap = 12;
        private const int RowHeight = 26;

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

            // Centred like every other page, and the hub's page height, so the tab strip
            // stays where your hand expects it. (It used to be a draggable floating widget,
            // from back when it was the mod's only panel.)
            Rectangle panel =
                EterniaUI.GetCenteredPanel(760, EterniaUI.HubPageHeight, 32);

            if (panel.Contains(Main.MouseScreen.ToPoint()))
            {
                Main.LocalPlayer.mouseInterface = true;
            }

            Color accent =
                GetSoulColor(soulPlayer.ActiveSoul);

            EterniaUI.DrawPanel(spriteBatch, panel, accent);
            EterniaUI.DrawHeader(
                spriteBatch,
                panel,
                SoulRules.GetDisplayName(soulPlayer.ActiveSoul),
                "Character sheet: what you are, and where every number comes from.",
                accent);

            if (EterniaUI.DrawCloseButton(spriteBatch, panel, accent))
            {
                SoulUISystem.CloseSoulPanel();
                return;
            }

            Rectangle content =
                new Rectangle(
                    panel.X + 18,
                    panel.Y + 74,
                    panel.Width - 36,
                    panel.Height - 92);

            if (!soulPlayer.HasClassSoulNow)
            {
                EterniaUI.DrawWrappedText(
                    spriteBatch,
                    "Empty Soul is equipped. Choose a base class to enable EXP, passives and weapon rules -- the sheet fills in once a class Soul is active.",
                    new Rectangle(content.X, content.Y + 8, content.Width, content.Height - 8),
                    EterniaUI.MutedText,
                    0.72f,
                    22);
                return;
            }

            var sheet = new Sheet(player, soulPlayer);

            Rectangle left =
                new Rectangle(content.X, content.Y, LeftWidth, content.Height);

            Rectangle right =
                new Rectangle(
                    content.X + LeftWidth + Gap,
                    content.Y,
                    content.Width - LeftWidth - Gap,
                    content.Height);

            DrawIdentity(spriteBatch, left, sheet, accent);
            DrawStatSheet(spriteBatch, right, sheet, accent);

            EterniaUI.DrawQueuedTooltip(spriteBatch);
        }

        // =====================================================================================
        // LEFT: WHO YOU ARE
        // =====================================================================================

        private static void DrawIdentity(SpriteBatch spriteBatch, Rectangle column, Sheet sheet, Color accent)
        {
            int y = column.Y;

            // --- The Soul and the subclass -----------------------------------------------------
            Rectangle identity = new Rectangle(column.X, y, column.Width, 138);

            EterniaUI.DrawInsetPlate(spriteBatch, identity, accent, EterniaUI.PanelSurface * 0.8f, false);

            EterniaUI.DrawText(
                spriteBatch,
                sheet.ClassName.ToUpperInvariant(),
                new Vector2(identity.X + 12, identity.Y + 8),
                accent,
                1.0f);

            EterniaUI.DrawTrimmedText(
                spriteBatch,
                sheet.Promoted ? sheet.Subclass : "Not promoted yet",
                new Vector2(identity.X + 12, identity.Y + 37),
                identity.Width - 24,
                sheet.Promoted ? Color.White : EterniaUI.MutedText,
                0.8f);

            EterniaUI.DrawPill(
                spriteBatch,
                new Rectangle(identity.X + 12, identity.Y + 62, 100, 22),
                $"Level {sheet.Level}",
                Color.DeepSkyBlue,
                0.56f);

            EterniaUI.DrawPill(
                spriteBatch,
                new Rectangle(identity.X + 120, identity.Y + 62, identity.Width - 132, 22),
                sheet.Promoted ? sheet.TierName.ToUpperInvariant() : $"AWAKENS: WALL + LV {LevelCapRules.PromotionLevel}",
                sheet.Promoted ? accent : EterniaUI.MutedText,
                0.5f);

            // At the world's level cap (LevelCaps) the bar holds full and counts the EXP kept for
            // the boss that raises it.
            EterniaUI.DrawProgressBar(
                spriteBatch,
                new Rectangle(identity.X + 12, identity.Y + 90, identity.Width - 24, 22),
                sheet.ExpFraction,
                Color.DeepSkyBlue,
                sheet.AtCap
                    ? $"LEVEL CAP {sheet.Level}   {sheet.StoredExp} EXP kept"
                    : $"EXP {sheet.CurrentExp} / {sheet.ExpToNext}");

            EterniaUI.DrawTrimmedText(
                spriteBatch,
                sheet.NextDeepening,
                new Vector2(identity.X + 12, identity.Y + 116),
                identity.Width - 24,
                Color.Lerp(EterniaUI.MutedText, Color.White, 0.3f),
                0.56f);

            y = identity.Bottom + 8;

            // --- The mechanic --------------------------------------------------------------------
            Rectangle mechanic = new Rectangle(column.X, y, column.Width, 122);

            EterniaUI.DrawInsetPlate(spriteBatch, mechanic, accent, EterniaUI.PanelSurface * 0.8f, false);

            DrawSectionLabel(spriteBatch, new Rectangle(mechanic.X + 12, mechanic.Y + 6, mechanic.Width - 24, 16), "MECHANIC", accent);

            if (sheet.ResourceFraction >= 0f)
            {
                EterniaUI.DrawProgressBar(
                    spriteBatch,
                    new Rectangle(mechanic.X + 12, mechanic.Y + 30, mechanic.Width - 24, 16),
                    sheet.ResourceFraction,
                    Color.SkyBlue,
                    sheet.ResourceText);
            }
            else
            {
                EterniaUI.DrawTrimmedText(
                    spriteBatch,
                    sheet.ResourceText,
                    new Vector2(mechanic.X + 12, mechanic.Y + 30),
                    mechanic.Width - 24,
                    Color.SkyBlue,
                    0.66f);
            }

            EterniaUI.DrawTrimmedText(
                spriteBatch,
                sheet.Specialty,
                new Vector2(mechanic.X + 12, mechanic.Y + 52),
                mechanic.Width - 24,
                Color.Lerp(EterniaUI.MutedText, Color.White, 0.35f),
                0.56f);

            EterniaUI.DrawTrimmedText(
                spriteBatch,
                sheet.SkillText,
                new Vector2(mechanic.X + 12, mechanic.Y + 70),
                mechanic.Width - 24,
                sheet.SkillReady ? Color.LightGreen : EterniaUI.MutedText,
                0.6f);

            EterniaUI.DrawTrimmedText(
                spriteBatch,
                sheet.SkillDetail,
                new Vector2(mechanic.X + 12, mechanic.Y + 92),
                mechanic.Width - 24,
                Color.Lerp(EterniaUI.MutedText, Color.White, 0.25f),
                0.54f);

            y = mechanic.Bottom + 8;

            // --- The affinities: the Soul's branches, the dominant one pointing at the promotion ---
            int pointsHeight = 40;
            Rectangle affinity = new Rectangle(column.X, y, column.Width, column.Bottom - y - pointsHeight - 8);

            EterniaUI.DrawInsetPlate(spriteBatch, affinity, accent, EterniaUI.PanelSurface * 0.8f, false);

            DrawSectionLabel(spriteBatch, new Rectangle(affinity.X + 12, affinity.Y + 6, affinity.Width - 24, 16), "AFFINITY", accent);

            int barY = affinity.Y + 28;
            int barStep = System.Math.Max(14, System.Math.Min(20, (affinity.Height - 34) / System.Math.Max(1, sheet.Affinities.Count)));

            foreach ((string name, int value, bool dominant) in sheet.Affinities)
            {
                if (barY + barStep > affinity.Bottom - 4)
                {
                    break;
                }

                string label = dominant && sheet.PredictedSubclass != sheet.ClassName
                    ? $"{name}  ->  {sheet.PredictedSubclass}"
                    : name;

                EterniaUI.DrawTrimmedText(
                    spriteBatch,
                    label,
                    new Vector2(affinity.X + 12, barY),
                    affinity.Width - 84,
                    dominant ? Color.White : EterniaUI.MutedText,
                    0.56f);

                Rectangle bar = new Rectangle(affinity.Right - 72, barY + 4, 60, 8);
                Texture2D pixel = TextureAssets.MagicPixel.Value;

                spriteBatch.Draw(pixel, bar, EterniaUI.PanelShadow * 0.8f);
                spriteBatch.Draw(
                    pixel,
                    new Rectangle(bar.X, bar.Y, (int)(bar.Width * MathHelper.Clamp(value / 100f, 0f, 1f)), bar.Height),
                    (dominant ? accent : accent * 0.55f));

                barY += barStep;
            }

            // --- The points ------------------------------------------------------------------------
            Rectangle points = new Rectangle(column.X, column.Bottom - pointsHeight, column.Width, pointsHeight);

            EterniaUI.DrawTrimmedText(
                spriteBatch,
                sheet.StatPointsLine,
                new Vector2(points.X + 2, points.Y + 2),
                points.Width - 4,
                EterniaUI.MutedText,
                0.54f);

            EterniaUI.DrawTrimmedText(
                spriteBatch,
                sheet.PassivePointsLine,
                new Vector2(points.X + 2, points.Y + 20),
                points.Width - 4,
                EterniaUI.MutedText,
                0.54f);
        }

        // =====================================================================================
        // RIGHT: WHAT YOU ARE
        // =====================================================================================

        private static void DrawStatSheet(SpriteBatch spriteBatch, Rectangle column, Sheet sheet, Color accent)
        {
            EterniaUI.DrawInsetPlate(spriteBatch, column, accent, EterniaUI.PanelSurface * 0.8f, false);

            int y = column.Y + 6;
            Point mouse = Main.MouseScreen.ToPoint();

            foreach (SheetGroup group in sheet.Groups)
            {
                if (y + 24 > column.Bottom)
                {
                    break;
                }

                DrawSectionLabel(spriteBatch, new Rectangle(column.X + 12, y, column.Width - 24, 16), group.Title, accent);
                y += 24;

                foreach (SheetRow row in group.Rows)
                {
                    if (y + RowHeight > column.Bottom - 4)
                    {
                        break;
                    }

                    Rectangle rect = new Rectangle(column.X + 8, y, column.Width - 16, RowHeight);
                    bool hover = rect.Contains(mouse);

                    if (hover)
                    {
                        spriteBatch.Draw(TextureAssets.MagicPixel.Value, rect, accent * 0.12f);
                    }

                    EterniaUI.DrawText(
                        spriteBatch,
                        row.Label,
                        new Vector2(rect.X + 6, rect.Y + 4),
                        hover ? Color.White : Color.Lerp(EterniaUI.MutedText, Color.White, 0.45f),
                        0.64f);

                    // The bar under the number: a percentage row fills toward 100%, so a glance
                    // tells "a little" from "a lot" before the digits do.
                    if (row.BarFraction >= 0f)
                    {
                        Rectangle bar = new Rectangle(rect.X + 172, rect.Y + 10, rect.Width - 172 - 104, 6);
                        Texture2D pixel = TextureAssets.MagicPixel.Value;

                        spriteBatch.Draw(pixel, bar, EterniaUI.PanelShadow * 0.7f);
                        spriteBatch.Draw(
                            pixel,
                            new Rectangle(bar.X, bar.Y, (int)(bar.Width * MathHelper.Clamp(row.BarFraction, 0f, 1f)), bar.Height),
                            row.Color * 0.8f);
                    }

                    float valueWidth =
                        FontAssets.MouseText.Value.MeasureString(row.Value).X * 0.68f;

                    EterniaUI.DrawText(
                        spriteBatch,
                        row.Value,
                        new Vector2(rect.Right - 8 - valueWidth, rect.Y + 3),
                        row.Color,
                        0.68f);

                    if (hover)
                    {
                        EterniaUI.QueueTooltip(row.Label, row.Sources, row.Color);
                    }

                    y += RowHeight;
                }

                y += 6;
            }

            if (y + 16 <= column.Bottom)
            {
                EterniaUI.DrawTrimmedText(
                    spriteBatch,
                    "Hover a row to see where the number comes from.",
                    new Vector2(column.X + 14, column.Bottom - 20),
                    column.Width - 28,
                    EterniaUI.MutedText * 0.8f,
                    0.52f);
            }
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
            public SheetGroup(string title, List<SheetRow> rows)
            {
                Title = title;
                Rows = rows;
            }

            public string Title { get; }
            public List<SheetRow> Rows { get; }
        }

        private sealed class Sheet
        {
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

                Affinities.Sort((a, b) => b.Value.CompareTo(a.Value));

                if (Affinities.Count > 0 && Affinities[0].Value > 0)
                {
                    Affinities[0] = (Affinities[0].Name, Affinities[0].Value, true);
                }

                StatPointsLine =
                    $"Stat points: V {stats.Vitality} · P {stats.Power} · Pr {stats.Precision} · A {stats.Agility} · F {stats.Focus}" +
                    (stats.StatPoints > 0 ? $"  ({stats.StatPoints} unspent)" : "");

                PassivePointsLine =
                    $"Passives: {stats.UnlockedPassives.Count} nodes, {milestones.Milestones} milestones" +
                    (level.passivePoints > 0 ? $"  ({level.passivePoints} unspent)" : "");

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

                Groups.Add(new SheetGroup("OFFENSE", offense));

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

                Groups.Add(new SheetGroup("DEFENSE", defense));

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

                Groups.Add(new SheetGroup("MOBILITY", mobility));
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
                "Beast Tamer" => "+1", "Advanced Summoner" => "+1", _ => "+0",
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
