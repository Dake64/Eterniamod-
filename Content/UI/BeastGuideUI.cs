using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

using Eternia.Content.Globals;
using Eternia.Content.NPCs.Mythic;
using Eternia.Content.Players;
using Eternia.Content.Taming;

namespace Eternia.Content.UI
{
    // THE FIELD GUIDE (D-103, 2026-12-30). The owner: "estaria bueno meter un npc que te ayude a descubrir con que puedes
    // tamear a los animales". The Beastkeeper lends you this book: on the left every creature that can be tamed, on the
    // right the one you chose, in its land: where it lives, everything it eats, how many meals it takes and what to do.
    //
    // What the owner decided: where it lives and what it eats are ALWAYS told; the creature itself is a black shadow until
    // you have met it (BeastTamingPlayer.HasMet), and the hardmode ones wait for the Wall of Flesh to fall.
    //
    // And it is where a LESSON is paid (D-104): until you have learned a creature, the foot of its page says what the
    // Beastkeeper takes for teaching it and has the button to hand it over; afterwards, the three steps to tame it.
    //
    // Everything here is the local player's own; what goes over the network is BeastTamingPlayer's. The words are in en-US.hjson, BeastGuide.
    public class BeastGuideUI : ModSystem
    {
        public static bool Visible;

        private static Color Accent => EterniaUI.Brand;
        private static readonly Color CarryGreen = new Color(110, 205, 110);
        private static readonly Color Shadow = new Color(14, 11, 26);
        private static readonly Color ShadowPlate = new Color(74, 66, 108);
        private static readonly Color Night = new Color(13, 11, 25);

        private const int Columns = 5;
        private const int TileGap = 6;
        private const int GroupHeader = 24;
        private const int FoodCell = 32;

        private static int selected;
        private static float chosenAt;

        // The recipe of a mythic creature's meal, looked up once.
        private static readonly Dictionary<int, List<Item>> cooked = new Dictionary<int, List<Item>>();

        private static string Say(string key, params object[] args) =>
            Language.GetTextValue("Mods.ETERNIA.BeastGuide." + key, args);

        public static void OpenPanel()
        {
            Visible = true;
            EterniaUI.CloseMajorPanelsExcept(EterniaUI.MajorPanel.Guide);
            Choose(BestPage(Main.LocalPlayer));
        }

        // It opens where it helps most: a lesson you can pay for right now; if none, a creature you have learned, do not have and
        // could feed; if none, the first you do not have.
        private static int BestPage(Player player)
        {
            var taming = player.GetModPlayer<BeastTamingPlayer>();
            int first = -1;
            int feedable = -1;

            for (int i = 0; i < TameSpeciesRegistry.All.Length; i++)
            {
                TameSpecies species = TameSpeciesRegistry.All[i];

                if (Locked(species) || taming.Has(species))
                {
                    continue;
                }

                if (taming.CanLearn(species))
                {
                    return i;
                }

                if (feedable < 0 && taming.Knows(species) && TameFood.Carries(player, species.Diet))
                {
                    feedable = i;
                }

                if (first < 0)
                {
                    first = i;
                }
            }

            return feedable >= 0 ? feedable : Math.Max(0, first);
        }

        private static void Choose(int index)
        {
            selected = index;
            chosenAt = Main.GlobalTimeWrappedHourly;
        }

        private static bool Locked(TameSpecies species) => species.TamerOnly && !Main.hardMode;

        public override void Unload()
        {
            Visible = false;
            cooked.Clear();
        }

        public override void OnWorldUnload() => Visible = false;

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(l => l.Name.Equals("Vanilla: Mouse Text"));

            if (index != -1)
            {
                layers.Insert(
                    index,
                    new LegacyGameInterfaceLayer(
                        "Eternia: Beast Guide UI",
                        () => EterniaUI.GuardedDraw("Beast Guide UI", DrawUI),
                        InterfaceScaleType.UI));
            }
        }

        // --- The book ---------------------------------------------------------------------------

        private static bool DrawUI()
        {
            Player player = Main.LocalPlayer;

            if (!Visible || !EterniaUI.ShouldDrawPlayerUI(player))
            {
                return true;
            }

            var taming = player.GetModPlayer<BeastTamingPlayer>();
            SpriteBatch spriteBatch = Main.spriteBatch;
            Rectangle panel = EterniaUI.GetCenteredPanel(EterniaUI.HubPageWidth, EterniaUI.HubPageHeight, 32);
            Point mouse = Main.MouseScreen.ToPoint();

            if (panel.Contains(mouse))
            {
                player.mouseInterface = true;
            }

            EterniaUI.DrawPanel(spriteBatch, panel, Accent);
            EterniaUI.DrawPageTitle(spriteBatch, panel, EterniaIcons.Icon.Leaf, Say("Title"), Say("Subtitle"), Accent);

            if (EterniaUI.DrawCloseButton(spriteBatch, panel, Accent))
            {
                Visible = false;
                return true;
            }

            var page = new Rectangle(panel.X + 18, panel.Y + 68, panel.Width - 36, panel.Height - 84);

            // Five rows of tiles, two headings, the line that counts them and the key to the marks.
            int tile = Math.Clamp(
                Math.Min((page.Height - 126) / 5 - TileGap, (page.Width * 2 / 5) / Columns - TileGap), 34, 72);
            int gridWidth = Columns * (tile + TileGap) - TileGap;

            DrawCreatures(spriteBatch, new Rectangle(page.X, page.Y, gridWidth, page.Height), tile, player, taming, mouse);

            DrawCreature(
                spriteBatch,
                new Rectangle(page.X + gridWidth + 18, page.Y, page.Width - gridWidth - 18, page.Height),
                TameSpeciesRegistry.All[selected],
                player,
                taming,
                mouse);

            EterniaUI.DrawQueuedTooltip(spriteBatch);
            return true;
        }

        // --- The left page: every creature ------------------------------------------------------

        private static void DrawCreatures(SpriteBatch spriteBatch, Rectangle area, int tile, Player player,
            BeastTamingPlayer taming, Point mouse)
        {
            int tamed = 0, learned = 0;

            foreach (TameSpecies species in TameSpeciesRegistry.All)
            {
                tamed += taming.Has(species) ? 1 : 0;
                learned += taming.Knows(species) ? 1 : 0;
            }

            int half = (area.Width - 8) / 2;
            int total = TameSpeciesRegistry.All.Length;

            EterniaUI.DrawIconPill(spriteBatch, new Rectangle(area.X, area.Y, half, 28), EterniaIcons.Icon.Star,
                Say("LearnedCount", learned, total), Accent);
            EterniaUI.DrawIconPill(spriteBatch, new Rectangle(area.X + half + 8, area.Y, half, 28), EterniaIcons.Icon.Stable,
                Say("TamedCount", tamed, total), EterniaUI.Gold);

            int y = area.Y + 38;
            y = DrawGroup(spriteBatch, area, y, tile, false, player, taming, mouse);
            y = DrawGroup(spriteBatch, area, y + 8, tile, true, player, taming, mouse);

            // The key: what the marks and the edge say.
            y = Math.Min(y + 6, area.Bottom - 26);
            int third = area.Width / 3;
            EterniaIcons.Draw(spriteBatch, EterniaIcons.Icon.Lock, new Vector2(area.X, y));
            EterniaUI.DrawTrimmedText(spriteBatch, Say("KeyLesson"), new Vector2(area.X + 25, y + 5),
                third - 26, EterniaUI.MutedText, 0.56f);
            var key = new Rectangle(area.X + third + 5, y + 5, 15, 15);
            EterniaUI.DrawChamferedBorder(spriteBatch, key, CarryGreen, 3, 2);
            EterniaUI.DrawTrimmedText(spriteBatch, Say("KeyCarry"), new Vector2(key.Right + 6, y + 5),
                third - 27, EterniaUI.MutedText, 0.56f);
            EterniaIcons.Draw(spriteBatch, EterniaIcons.Icon.Stable, new Vector2(area.X + third * 2 + 8, y));
            EterniaUI.DrawTrimmedText(spriteBatch, Say("KeyTamed"), new Vector2(area.X + third * 2 + 36, y + 5),
                third - 36, EterniaUI.MutedText, 0.56f);
        }

        // One heading and its tiles. Returns where the next thing goes.
        private static int DrawGroup(SpriteBatch spriteBatch, Rectangle area, int y, int tile, bool hardmode, Player player,
            BeastTamingPlayer taming, Point mouse)
        {
            bool locked = hardmode && !Main.hardMode;

            EterniaUI.DrawTrimmedText(spriteBatch, Say(locked ? "GroupLocked" : hardmode ? "GroupHardmode" : "GroupEarly"),
                new Vector2(area.X + 2, y), area.Width - 4, hardmode ? EterniaUI.Gold : EterniaUI.GoldLight, 0.62f);

            y += GroupHeader;
            int at = 0;

            for (int i = 0; i < TameSpeciesRegistry.All.Length; i++)
            {
                TameSpecies species = TameSpeciesRegistry.All[i];

                if (species.TamerOnly != hardmode)
                {
                    continue;
                }

                var box = new Rectangle(
                    area.X + at % Columns * (tile + TileGap), y + at / Columns * (tile + TileGap), tile, tile);

                DrawTile(spriteBatch, box, i, species, locked, player, taming, mouse);
                at++;
            }

            return y + (at + Columns - 1) / Columns * (tile + TileGap);
        }

        private static void DrawTile(SpriteBatch spriteBatch, Rectangle box, int index, TameSpecies species, bool locked,
            Player player, BeastTamingPlayer taming, Point mouse)
        {
            if (locked)
            {
                EterniaUI.DrawInsetPlate(spriteBatch, box, EterniaUI.PanelOutline, EterniaUI.PanelBackground, false);
                EterniaIcons.DrawCentered(spriteBatch, EterniaIcons.Icon.Lock, box.Center.ToVector2(), 1, 0.45f);

                if (box.Contains(mouse))
                {
                    EterniaUI.QueueTooltip(Say("LockedTitle"), new[] { Say("LockedLine") }, EterniaUI.Gold);
                }

                return;
            }

            bool met = taming.HasMet(species);
            bool chosen = index == selected;
            bool hover = box.Contains(mouse);
            bool knows = taming.Knows(species);
            bool payable = !knows && taming.CanLearn(species);
            bool carries = knows && TameFood.Carries(player, species.Diet);

            // A shadow needs something lighter behind it.
            Color face = met
                ? Color.Lerp(EterniaUI.PanelSurfaceAlt, species.AuraColor, 0.12f)
                : ShadowPlate;

            EterniaUI.FillChamfered(spriteBatch, box, EterniaUI.PanelOutline, 4);
            EterniaUI.FillChamfered(spriteBatch, new Rectangle(box.X + 2, box.Y + 2, box.Width - 4, box.Height - 4),
                hover ? Color.Lerp(face, Color.White, 0.12f) : face, 3);

            var inner = new Rectangle(box.X + 5, box.Y + 5, box.Width - 10, box.Height - 10);
            DrawBeast(spriteBatch, species, inner, inner, !met, small: true, moving: chosen || hover);

            // A lesson that can be paid for right now calls: its edge breathes gold, and its lock is a star.
            float call = 0.55f + 0.45f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 4f);

            EterniaUI.DrawChamferedBorder(spriteBatch, box,
                chosen ? EterniaUI.GoldLight : payable ? Color.Lerp(EterniaUI.Border, EterniaUI.Gold, call) :
                carries ? CarryGreen : EterniaUI.Border, 4, 2);

            if (taming.Has(species) || !knows)
            {
                EterniaIcons.Draw(spriteBatch,
                    knows ? EterniaIcons.Icon.Stable : payable ? EterniaIcons.Icon.Star : EterniaIcons.Icon.Lock,
                    new Vector2(box.Right - 22, box.Bottom - 22), 1, knows || payable || hover ? 1f : 0.7f);
            }

            if (!hover)
            {
                return;
            }

            BeastLesson lesson = BeastLessons.Of(species);

            EterniaUI.QueueTooltip(species.DisplayName, new[]
            {
                Say(taming.Has(species) ? "StateTamedLine" : knows ? "StateLearnedLine" : met ? "StateMetLine" : "StateUnmetLine"),
                knows ? Say("Eats", TameFood.DietName(species.Diet))
                    : Say("LessonLine", lesson.Count, Lang.GetItemNameValue(lesson.Item)),
                Say(payable ? "LessonReady" : knows ? carries ? "CarryLine" : "NoCarryLine" : "LessonOwed",
                    player.CountItem(lesson.Item, 999))
            }, payable ? EterniaUI.Gold : Accent);

            if (Main.mouseLeft && Main.mouseLeftRelease)
            {
                Main.mouseLeftRelease = false;
                Choose(index);
                SoundEngine.PlaySound(SoundID.MenuTick);
            }
        }

        // --- The right page: one creature -------------------------------------------------------

        private static void DrawCreature(SpriteBatch spriteBatch, Rectangle area, TameSpecies species, Player player,
            BeastTamingPlayer taming, Point mouse)
        {
            bool met = taming.HasMet(species);
            bool has = taming.Has(species);
            const int StepsHeight = 74;

            var scene = new Rectangle(area.X, area.Y, area.Width, Math.Clamp(area.Height - 356, 96, 190));
            bool knows = taming.Knows(species);
            DrawScene(spriteBatch, scene, species, met, knows, has);

            int y = scene.Bottom + 10;

            // Where it lives.
            EterniaIcons.Draw(spriteBatch, EterniaIcons.Icon.Leaf, new Vector2(area.X, y));
            EterniaUI.DrawTrimmedText(spriteBatch, Say("LivesIn"), new Vector2(area.X + 30, y - 1), 120, EterniaUI.Gold, 0.6f);
            EterniaUI.DrawWrappedText(spriteBatch, Say("Habitat." + species.Id),
                new Rectangle(area.X + 30, y + 15, area.Width - 34, 34), EterniaUI.TitleText, 0.68f, 17);
            y += 54;

            // What it eats: every food, the ones in your bag lit up.
            bool delicacy = TameFood.IsDelicacy(species.Diet);
            int[] meals = TameFood.Meals(species.Diet);

            EterniaIcons.Draw(spriteBatch, EterniaIcons.Icon.Bag, new Vector2(area.X, y));
            EterniaUI.DrawTrimmedText(spriteBatch, Say("Eats", TameFood.DietName(species.Diet)).ToUpperInvariant(),
                new Vector2(area.X + 30, y + 3), area.Width - 190, EterniaUI.Gold, 0.6f);
            EterniaUI.DrawPill(spriteBatch, new Rectangle(area.Right - 150, y - 1, 150, 24),
                Say("MealsNeeded", species.FoodNeeded), Accent, 0.58f);
            y += 29;

            if (delicacy)
            {
                y = DrawRecipe(spriteBatch, area, y, meals[0], player, mouse);
            }
            else
            {
                y = DrawFoods(spriteBatch, area.X, y, area.Width, meals, false, player, mouse) + 6;

                int[] perfect = TameFood.PerfectMeals(species.Diet);
                EterniaUI.DrawTrimmedText(spriteBatch, Say("Perfect"),
                    new Vector2(area.X + 2, y + 8), area.Width - perfect.Length * (FoodCell + 2) - 10, EterniaUI.GoldLight, 0.62f);
                DrawFoods(spriteBatch, area.Right - perfect.Length * (FoodCell + 2) + 2, y, area.Width, perfect, true, player, mouse);
                y += FoodCell + 6;
            }

            EterniaUI.DrawWrappedText(spriteBatch, Say("Find." + (delicacy ? "Delicacy" : species.Diet.ToString())),
                new Rectangle(area.X + 2, y + 2, area.Width - 4, 34), EterniaUI.MutedText, 0.62f, 16);

            var foot = new Rectangle(area.X, area.Bottom - StepsHeight, area.Width, StepsHeight);

            if (knows)
            {
                DrawSteps(spriteBatch, foot, species);
            }
            else
            {
                DrawLesson(spriteBatch, foot, species, player, taming, mouse);
            }
        }

        // What the Beastkeeper takes for teaching it, how much of it you carry, and the button to hand it over.
        private static void DrawLesson(SpriteBatch spriteBatch, Rectangle area, TameSpecies species, Player player,
            BeastTamingPlayer taming, Point mouse)
        {
            BeastLesson lesson = BeastLessons.Of(species);
            bool ready = taming.CanLearn(species);
            bool mine = TamingGlobalNPC.CanTame(player, species);
            int carried = Math.Min(player.CountItem(lesson.Item, lesson.Count), lesson.Count);

            EterniaUI.DrawInsetPlate(spriteBatch, area, EterniaUI.Gold, EterniaUI.PanelSurfaceAlt, false);

            var cell = new Rectangle(area.X + 14, area.Y + (area.Height - 46) / 2, 46, 46);
            DrawFood(spriteBatch, cell, lesson.Item, lesson.Count, false, player, mouse);

            var button = new Rectangle(area.Right - 126, area.Y + (area.Height - 34) / 2, 114, 34);
            int x = cell.Right + 12;
            int width = button.X - x - 10;

            EterniaUI.DrawTrimmedText(spriteBatch, Say("LessonTitle"), new Vector2(x, area.Y + 9), width, EterniaUI.GoldLight, 0.62f);
            EterniaUI.DrawTrimmedText(spriteBatch, Say("LessonBring", lesson.Count, Lang.GetItemNameValue(lesson.Item)),
                new Vector2(x, area.Y + 27), width, EterniaUI.TitleText, 0.7f);
            EterniaUI.DrawTrimmedText(spriteBatch,
                mine ? Say("LessonHunt", species.DisplayName) : Say(species.TamerOnly ? "LessonTamer" : "LessonSummoner"),
                new Vector2(x, area.Y + 48), width, mine ? EterniaUI.MutedText : EterniaUI.GoldLight, 0.58f);

            if (EterniaUI.DrawButton(spriteBatch, button, ready ? Say("LessonGive") : $"{carried}/{lesson.Count}",
                ready ? CarryGreen : EterniaUI.Border, ready) && ready && taming.Learn(species))
            {
                // It comes in again, now that it is yours to tame.
                Choose(selected);
            }
        }

        // The creature in its land.
        private static void DrawScene(SpriteBatch spriteBatch, Rectangle frame, TameSpecies species, bool met, bool knows,
            bool has)
        {
            BeastHabitat home = BeastHabitats.Of(species);
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Texture2D land = TextureAssets.MapBGs[home.Land].Value;
            float time = Main.GlobalTimeWrappedHourly;
            var area = new Rectangle(frame.X + 2, frame.Y + 2, frame.Width - 4, frame.Height - 4);

            int scale = Math.Max(
                (int)Math.Ceiling((area.Width + 24) / (float)land.Width), (int)Math.Ceiling(area.Height / (float)land.Height));
            int width = land.Width * scale;
            int height = land.Height * scale;
            int slack = Math.Max(0, width - area.Width);
            int drift = (int)(slack / 2f + Math.Sin(time * 0.11f) * Math.Min(12f, slack / 2f));

            EterniaUI.DrawClipped(spriteBatch, land, new Rectangle(area.X - drift, area.Bottom - height, width, height),
                land.Bounds, home.Sky, area);

            // It comes in from the side, and rests there.
            float arrival = MathHelper.Clamp((time - chosenAt) * 3.2f, 0f, 1f);
            int slide = (int)((1f - arrival) * (1f - arrival) * 60f);
            int bob = home.Floats ? 2 * (int)Math.Round(Math.Sin(time * 1.6f) * 3f) : 0;

            // The words sit at the left; the creature has the rest.
            var stage = new Rectangle(area.X + area.Width / 3 + slide, area.Y + 8 + bob, area.Width * 2 / 3 - 16,
                area.Height - (home.Floats ? 24 : 18));

            // A pale light behind a shadow, so that it stands out in the dark of a cave.
            if (!met)
            {
                for (int x = area.X + area.Width / 3; x < area.Right; x += 4)
                {
                    float t = (float)Math.Sin(MathHelper.Pi * (x - area.X - area.Width / 3) / (area.Width * 2 / 3f));
                    spriteBatch.Draw(pixel, new Rectangle(x, area.Y, Math.Min(4, area.Right - x), area.Height),
                        new Color(176, 166, 214) * (0.4f * t * t));
                }
            }

            DrawBeast(spriteBatch, species, stage, area, !met, small: false, moving: true, stands: !home.Floats);

            // The night behind the words.
            int reach = area.Width / 2;

            for (int x = 0; x < reach; x += 4)
            {
                float t = 1f - x / (float)reach;
                spriteBatch.Draw(pixel, new Rectangle(area.X + x, area.Y, Math.Min(4, reach - x), area.Height),
                    Night * (0.82f * Math.Min(1f, t * 1.7f)));
            }

            int wordsWidth = area.Width / 2;
            EterniaUI.DrawTrimmedText(spriteBatch, species.DisplayName, new Vector2(area.X + 14, area.Y + 12), wordsWidth,
                Color.Lerp(species.AuraColor, Color.White, 0.35f), 1.05f);

            string state = Say(has ? "StateTamed" : !met ? "StateUnmet" : knows ? "StateLearned" : "StateMet");
            Color stateColor = has ? EterniaUI.Gold : !met ? EterniaUI.MutedText : knows ? CarryGreen : EterniaUI.TitleText;
            EterniaUI.DrawPill(spriteBatch, new Rectangle(area.X + 14, area.Y + 44, 128, 24), state, stateColor, 0.58f);

            if (area.Height >= 130)
            {
                EterniaUI.DrawTrimmedText(spriteBatch, Say(species.Slots == 0.5f ? "SlotHalf" : species.Slots == 1f ? "SlotOne" : "Slots",
                    species.Slots), new Vector2(area.X + 16, area.Y + 78), wordsWidth, EterniaUI.TitleText, 0.62f);
                EterniaUI.DrawTrimmedText(spriteBatch, Say(species.TamerOnly ? "WhoTamer" : "WhoSummoner"),
                    new Vector2(area.X + 16, area.Y + 97), wordsWidth, EterniaUI.TitleText, 0.62f);
            }

            EterniaUI.DrawChamferedBorder(spriteBatch, frame, EterniaUI.Gold * 0.8f, 4, 2);
        }

        // Rows of foods, wrapped. Returns the bottom of the last row.
        private static int DrawFoods(SpriteBatch spriteBatch, int x, int y, int width, int[] foods, bool perfect,
            Player player, Point mouse)
        {
            int perRow = Math.Max(1, (width + 2) / (FoodCell + 2));

            for (int i = 0; i < foods.Length; i++)
            {
                var cell = new Rectangle(x + i % perRow * (FoodCell + 2), y + i / perRow * (FoodCell + 2), FoodCell, FoodCell);
                DrawFood(spriteBatch, cell, foods[i], 0, perfect, player, mouse);
            }

            return y + (foods.Length + perRow - 1) / perRow * (FoodCell + 2);
        }

        // One food. `need` is how many a recipe asks for (0 = it is a meal, not an ingredient).
        private static void DrawFood(SpriteBatch spriteBatch, Rectangle cell, int type, int need, bool perfect, Player player,
            Point mouse)
        {
            int carried = player.CountItem(type, 999);
            bool enough = need > 0 ? carried >= need : carried > 0;
            bool hover = cell.Contains(mouse);
            Color rim = enough ? CarryGreen : perfect ? EterniaUI.Gold : EterniaUI.Border;

            EterniaUI.FillChamfered(spriteBatch, cell, EterniaUI.PanelOutline, 3);
            EterniaUI.FillChamfered(spriteBatch, new Rectangle(cell.X + 1, cell.Y + 1, cell.Width - 2, cell.Height - 2),
                Color.Lerp(EterniaUI.PanelSurface, enough ? CarryGreen : perfect ? EterniaUI.Gold : EterniaUI.PanelSurface,
                    hover ? 0.38f : 0.2f), 2);
            EterniaUI.DrawChamferedBorder(spriteBatch, cell, hover ? EterniaUI.GoldLight : rim, 3, enough || hover ? 2 : 1);

            Main.instance.LoadItem(type);
            Texture2D texture = TextureAssets.Item[type].Value;
            Rectangle frame = Main.itemAnimations[type] != null ? Main.itemAnimations[type].GetFrame(texture) : texture.Bounds;
            float scale = Math.Min(1f, (cell.Width - 6) / (float)Math.Max(frame.Width, frame.Height));

            spriteBatch.Draw(texture, cell.Center.ToVector2(), frame, Color.White, 0f,
                new Vector2(frame.Width / 2f, frame.Height / 2f), scale, SpriteEffects.None, 0f);

            if (!hover)
            {
                return;
            }

            var lines = new List<string> { carried > 0 ? Say("InBag", carried) : Say("NotInBag") };

            if (perfect)
            {
                lines.Add(Say("PerfectLine"));
            }

            if (Array.IndexOf(TameFood.Sold, type) >= 0)
            {
                lines.Add(Say("SoldLine"));
            }

            EterniaUI.QueueTooltip(Lang.GetItemNameValue(type), lines, rim);
        }

        // A mythic creature's only meal, and what it is cooked from.
        private static int DrawRecipe(SpriteBatch spriteBatch, Rectangle area, int y, int meal, Player player, Point mouse)
        {
            var big = new Rectangle(area.X, y, 48, 48);
            DrawFood(spriteBatch, big, meal, 0, false, player, mouse);

            EterniaUI.DrawTrimmedText(spriteBatch, Lang.GetItemNameValue(meal), new Vector2(big.Right + 12, y + 3),
                area.Width - 64, EterniaUI.TitleText, 0.72f);
            EterniaUI.DrawTrimmedText(spriteBatch, Say("CookedFrom"), new Vector2(big.Right + 12, y + 25), area.Width - 64,
                EterniaUI.MutedText, 0.62f);

            List<Item> parts = Ingredients(meal);
            int width = area.Width / Math.Max(1, parts.Count);

            for (int i = 0; i < parts.Count; i++)
            {
                var cell = new Rectangle(area.X + i * width, y + 58, FoodCell, FoodCell);
                DrawFood(spriteBatch, cell, parts[i].type, parts[i].stack, false, player, mouse);
                EterniaUI.DrawTrimmedText(spriteBatch, $"{parts[i].stack} {Lang.GetItemNameValue(parts[i].type)}",
                    new Vector2(cell.Right + 8, cell.Y + 9), width - FoodCell - 14, EterniaUI.TitleText, 0.62f);
            }

            return y + 98;
        }

        // Read off the real recipe, so that the guide cannot say another thing than the pot.
        private static List<Item> Ingredients(int meal)
        {
            if (cooked.TryGetValue(meal, out List<Item> known))
            {
                return known;
            }

            var parts = new List<Item>();

            for (int i = 0; i < Recipe.numRecipes; i++)
            {
                if (Main.recipe[i].createItem.type == meal)
                {
                    parts = Main.recipe[i].requiredItem;
                    break;
                }
            }

            return cooked[meal] = parts;
        }

        // What to do, in three steps. The share of life is the rule's own (TamingRules).
        private static void DrawSteps(SpriteBatch spriteBatch, Rectangle area, TameSpecies species)
        {
            const int Gap = 8;
            int width = (area.Width - Gap * 2) / 3;
            int life = (int)Math.Round(TamingRules.SubdueLife * 100f);

            for (int i = 0; i < 3; i++)
            {
                var plate = new Rectangle(area.X + i * (width + Gap), area.Y, width, area.Height);
                EterniaUI.DrawInsetPlate(spriteBatch, plate, Accent, EterniaUI.PanelSurfaceAlt, false);

                EterniaUI.DrawText(spriteBatch, (i + 1).ToString(), new Vector2(plate.X + 11, plate.Y + 8), EterniaUI.GoldLight, 0.9f);
                EterniaUI.DrawWrappedText(spriteBatch, Say("Step" + (i + 1), life),
                    new Rectangle(plate.X + 30, plate.Y + 9, plate.Width - 38, plate.Height - 12), EterniaUI.TitleText, 0.6f, 15);
            }
        }

        // --- The creature itself ----------------------------------------------------------------

        // The game's own sprite of the creature, or the mod's great beast: the small one on a tile, the wild one in its land.
        // A shadow is the same drawing, black. Whole multiples of its size while they fit, so that the pixels stay square.
        private static void DrawBeast(SpriteBatch spriteBatch, TameSpecies species, Rectangle box, Rectangle clip, bool shadow,
            bool small, bool moving, bool stands = false)
        {
            BeastSheet sheet = small ? species.Small : species.Wild;
            Color color = Color.White;
            Texture2D texture;
            int frames;

            if (sheet != null)
            {
                texture = sheet.Texture;
                frames = BeastSheet.Frames;
            }
            else
            {
                if (!ContentSamples.NpcsByNetId.TryGetValue(species.DefaultLook, out NPC sample))
                {
                    return;
                }

                Main.instance.LoadNPC(sample.type);
                texture = TextureAssets.Npc[sample.type].Value;
                frames = Math.Max(1, Main.npcFrameCount[sample.type]);

                // A slime's sheet is grey: the game tints it with that slime's own colour.
                if (species.Translucent)
                {
                    color = new Color(sample.color.R, sample.color.G, sample.color.B) * 0.9f;
                }
            }

            int frameHeight = texture.Height / frames;
            int frame = species.IdleFrame >= 0 ? species.IdleFrame : species.AnimStart;

            if (moving && (species.IdleFrame < 0 || species.Hops))
            {
                int ticks = (int)(Main.GlobalTimeWrappedHourly * 60f);
                frame = species.AnimStart + ticks / Math.Max(1, species.AnimTicks) % species.AnimFrames;
            }

            var source = new Rectangle(0, Math.Clamp(frame, 0, frames - 1) * frameHeight, texture.Width, frameHeight);
            float fit = Math.Min(box.Width / (float)texture.Width, box.Height / (float)frameHeight);
            float scale = fit >= 1f ? Math.Min((float)Math.Floor(fit), small ? 1f : 2f) : fit;
            int width = (int)(texture.Width * scale);
            int height = (int)(frameHeight * scale);

            EterniaUI.DrawClipped(
                spriteBatch,
                texture,
                new Rectangle(box.Center.X - width / 2, stands ? box.Bottom - height : box.Center.Y - height / 2, width, height),
                source,
                shadow ? Shadow : color,
                clip);
        }
    }
}
