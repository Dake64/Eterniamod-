using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

using Eternia.Content.NPCs.Mythic;
using Eternia.Content.Players;
using Eternia.Content.Souls;
using Eternia.Content.Taming;

namespace Eternia.Content.UI
{
    // THE STABLE (D-053, step 2): a page of the Eternia menu (P) with every creature you tamed,
    // newest first. Each row: the creature drawn as itself, its name (click it to type a new one),
    // its species and slots, its quality, its level and experience, its LIFE (step 3: a bar, or
    // FAINTED, and FEED under it), its damage, and three buttons -- IN PACK / RESTING (does the
    // whistle call it?), LEAD (the leader answers the whistle first and is always in the pack) and
    // RELEASE (back to the wild, for good: it asks twice). Everything here is the local player's
    // own Stable: nothing is sent over the network.
    //
    // Typing a name follows vanilla's search bar (UISearchBar, read off tModLoader.dll): while a
    // name is being typed, PlayerInput.WritingText is set every frame, which makes the next
    // frame's keyboard input skip the game's keys (moving, P, Q, the hotbar), and
    // Main.CurrentInputTextTakerOverride keeps Enter from opening the chat. That override is
    // never cleared by the game, so StopTyping always clears it.
    public class StableUI : ModSystem
    {
        public static bool Visible;

        // The chrome wears the mod's one colour (UIIdentityPaletteSourceSmokeTest); green, grey,
        // gold and red below carry meaning (in the pack, resting, the leader, releasing).
        private static Color Accent => EterniaUI.Brand;
        private static readonly Color PackGreen = new Color(90, 170, 90);
        private static readonly Color RestGrey = new Color(92, 88, 112);
        private static readonly Color FaintRed = new Color(220, 80, 70);

        private const int RowHeight = 60;
        private const int RowGap = 6;
        private const int ButtonsWidth = 128;

        private static int scrollRow;
        private static Rectangle listArea;

        // The creature whose name is being typed (0 = none), the text so far and where it sits.
        private static int editingId;
        private static string editText = "";
        private static Rectangle editRect;
        private static readonly object TypingToken = new object();

        // RELEASE asks twice: the first click arms it for three seconds.
        private static int releaseArmedId;
        private static uint releaseArmedUntil;

        public static bool Typing => editingId != 0;

        // The tab shows for a Summoner, or for anyone who still keeps creatures.
        public static bool Available(Player player) =>
            player.GetModPlayer<EterniaPlayer>().EffectiveSoul == SoulId.Summoner ||
            player.GetModPlayer<BeastTamingPlayer>().StableCount > 0;

        internal static void OpenPanel()
        {
            Visible = true;

            EterniaUI.CloseMajorPanelsExcept(
                EterniaUI.MajorPanel.Stable);
        }

        // 840 wide from step 3 (the LIFE column and FEED); since 2026-12-20 the hub page width
        // every page shares (EterniaUI.HubPageWidth).
        public static Rectangle GetPanelRect() =>
            EterniaUI.GetCenteredPanel(EterniaUI.HubPageWidth, EterniaUI.HubPageHeight, 32);

        public override void Unload()
        {
            Visible = false;
            editingId = 0;
        }

        public override void OnWorldUnload()
        {
            Visible = false;
            StopTyping(commit: false);
        }

        public override void UpdateUI(GameTime gameTime)
        {
            if (!Visible)
            {
                if (Typing)
                {
                    StopTyping(commit: true);
                }

                return;
            }

            if (listArea.Contains(Main.MouseScreen.ToPoint()))
            {
                PlayerInput.LockVanillaMouseScroll("ETERNIA/Stable");

                int delta = PlayerInput.ScrollWheelDeltaForUI;

                if (delta != 0)
                {
                    scrollRow -= Math.Sign(delta);
                }
            }
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(l => l.Name.Equals("Vanilla: Mouse Text"));

            if (index != -1)
            {
                layers.Insert(
                    index,
                    new LegacyGameInterfaceLayer(
                        "Eternia: Stable UI",
                        () => EterniaUI.GuardedDraw("Stable UI", DrawUI),
                        InterfaceScaleType.UI));
            }
        }

        // --- Typing a name ---------------------------------------------------------------------

        private static void StartTyping(TamedCreature creature)
        {
            StopTyping(commit: true);

            editingId = creature.Id;
            editText = creature.Name;
            Main.clrInput();
            PlayerInput.WritingText = true;
            Main.CurrentInputTextTakerOverride = TypingToken;
            SoundEngine.PlaySound(SoundID.MenuTick);
        }

        public static void StopTyping(bool commit)
        {
            if (editingId != 0 && commit && !Main.gameMenu)
            {
                var taming = Main.LocalPlayer.GetModPlayer<BeastTamingPlayer>();
                TamedCreature creature = taming.FindCreature(editingId);

                if (creature != null)
                {
                    taming.Rename(creature, editText);
                }
            }

            editingId = 0;
            editText = "";

            if (Main.CurrentInputTextTakerOverride == TypingToken)
            {
                Main.CurrentInputTextTakerOverride = null;
            }
        }

        // Once a frame while a name is being typed: read the keys, Enter keeps, Esc cancels, a
        // click anywhere off the name keeps it (the click still does what it was for).
        private static void UpdateTyping(BeastTamingPlayer taming, Point mouse)
        {
            if (!Typing)
            {
                return;
            }

            if (taming.FindCreature(editingId) == null)
            {
                StopTyping(commit: false);
                return;
            }

            PlayerInput.WritingText = true;
            Main.CurrentInputTextTakerOverride = TypingToken;
            Main.instance.HandleIME();

            string text = Main.GetInputText(editText);

            if (text.Length > TamingRules.MaxNameLength)
            {
                text = text.Substring(0, TamingRules.MaxNameLength);
            }

            editText = text;

            if (Main.inputTextEnter)
            {
                StopTyping(commit: true);
                SoundEngine.PlaySound(SoundID.MenuTick);
            }
            else if (Main.inputTextEscape)
            {
                StopTyping(commit: false);
            }
            else if (Main.mouseLeft && Main.mouseLeftRelease && !editRect.Contains(mouse))
            {
                StopTyping(commit: true);
            }
        }

        // --- The page ---------------------------------------------------------------------------

        private bool DrawUI()
        {
            if (!Visible)
            {
                return true;
            }

            Player player = Main.LocalPlayer;

            if (!EterniaUI.ShouldDrawPlayerUI(player))
            {
                return true;
            }

            var taming = player.GetModPlayer<BeastTamingPlayer>();
            bool tamer = player.GetModPlayer<BeastTamerPlayer>().IsActiveBeastTamer();
            SpriteBatch spriteBatch = Main.spriteBatch;
            Rectangle panel = GetPanelRect();
            Point mouse = Main.MouseScreen.ToPoint();

            if (panel.Contains(mouse))
            {
                player.mouseInterface = true;
            }

            UpdateTyping(taming, mouse);

            EterniaUI.DrawPanel(spriteBatch, panel, Accent);
            // The page's title (D-072).
            EterniaUI.DrawPageTitle(
                spriteBatch,
                panel,
                EterniaIcons.Icon.Stable,
                "The Stable",
                "Every creature you tamed. Choose your pack and who leads it.",
                Accent);

            if (EterniaUI.DrawCloseButton(spriteBatch, panel, Accent))
            {
                Visible = false;
                StopTyping(commit: true);
                return true;
            }

            int x = panel.X + 18;
            int width = panel.Width - 36;
            int y = panel.Y + 80;

            // The summary: how many, the pack against your minion slots, the leader.
            float pack = taming.PackSlots;
            int slots = player.maxMinions;
            bool over = pack > slots + 0.01f;
            const int PillGap = 8;
            int pillW = (width - PillGap * 2) / 3;
            TamedCreature leader = taming.Leader;

            // Each chip read by its picture (2026-12-20): the paw, the minion, the crown.
            EterniaUI.DrawIconPill(spriteBatch, new Rectangle(x, y, pillW, 30), EterniaIcons.Icon.Stable,
                $"CREATURES {taming.StableCount}/{TamingRules.MaxStable}", Accent);
            EterniaUI.DrawIconPill(spriteBatch, new Rectangle(x + pillW + PillGap, y, pillW, 30), EterniaIcons.Icon.Minion,
                $"PACK {SlotsText(pack)} OF {slots} SLOTS", over ? Color.IndianRed : PackGreen);
            EterniaUI.DrawIconPill(spriteBatch, new Rectangle(x + (pillW + PillGap) * 2, y, pillW, 30), EterniaIcons.Icon.Crown,
                "LEADER " + (leader != null ? leader.Name : "none"), Color.Gold);

            y += 38;

            int fainted = 0;

            foreach (TamedCreature creature in taming.Stable)
            {
                if (creature.Fainted)
                {
                    fainted++;
                }
            }

            string hint = fainted > 0
                ? (fainted == 1 ? "1 creature has" : $"{fainted} creatures have") +
                    " fainted: they won't answer the whistle until you FEED them their food."
                : over
                ? "Your pack needs more slots than you have: the whistle calls the leader, then the newest that fit."
                : "Click a name to rename it. The whistle calls your leader first, then the rest of the pack.";

            EterniaUI.DrawTrimmedText(spriteBatch, hint, new Vector2(x + 2, y), width - 4,
                fainted > 0 || over ? new Color(255, 150, 130) : EterniaUI.MutedText, 0.6f);

            y += 20;

            string growth = tamer
                ? "They gain levels from the damage they deal, up to their species' ceiling."
                : "Only a Beast Tamer's creatures gain levels: until then they stay as you tamed them.";

            EterniaUI.DrawTrimmedText(spriteBatch, growth, new Vector2(x + 2, y), width - 4,
                tamer ? EterniaUI.MutedText : new Color(255, 200, 120), 0.6f);

            y += 26;

            listArea = new Rectangle(x, y, width, panel.Bottom - 16 - y);

            if (taming.StableCount == 0)
            {
                EterniaUI.DrawWrappedText(
                    spriteBatch,
                    "No creatures yet. As a Summoner, bring a creature under a fifth of its life with " +
                    "its food in your bag, lash it with a whip, then click it with the food in hand " +
                    "until the bar fills. The Tamer's Whistle calls them.",
                    new Rectangle(listArea.X + 12, listArea.Y + 12, listArea.Width - 24, listArea.Height - 24),
                    EterniaUI.MutedText,
                    0.66f,
                    22);

                EterniaUI.DrawQueuedTooltip(spriteBatch);
                return true;
            }

            int visibleRows = Math.Max(1, (listArea.Height + RowGap) / (RowHeight + RowGap));
            int maxScroll = Math.Max(0, taming.StableCount - visibleRows);
            scrollRow = Math.Clamp(scrollRow, 0, maxScroll);

            int rowWidth = listArea.Width - (maxScroll > 0 ? 12 : 0);
            TamedCreature released = null;

            for (int r = 0; r < visibleRows; r++)
            {
                int index = taming.StableCount - 1 - (scrollRow + r);

                if (index < 0)
                {
                    break;
                }

                TamedCreature creature = taming.Stable[index];
                var row = new Rectangle(listArea.X, listArea.Y + r * (RowHeight + RowGap), rowWidth, RowHeight);

                if (DrawRow(spriteBatch, row, creature, taming, mouse))
                {
                    released = creature;
                }
            }

            if (maxScroll > 0)
            {
                DrawScrollBar(spriteBatch, new Rectangle(listArea.Right - 6, listArea.Y, 6, listArea.Height),
                    scrollRow, maxScroll, visibleRows, taming.StableCount);
            }

            if (released != null)
            {
                taming.Release(released);
                SoundEngine.PlaySound(SoundID.Item44 with { Pitch = -0.2f, Volume = 0.6f });
                Main.NewText($"{released.Name} went back to the wild.", new Color(255, 200, 120));
            }

            if (Typing)
            {
                Main.instance.DrawWindowsIMEPanel(new Vector2(editRect.X, editRect.Bottom + 6));
            }

            EterniaUI.DrawQueuedTooltip(spriteBatch);
            return true;
        }

        // One creature. True when its RELEASE was confirmed (the caller removes it after the loop).
        private static bool DrawRow(SpriteBatch spriteBatch, Rectangle row, TamedCreature creature,
            BeastTamingPlayer taming, Point mouse)
        {
            TameSpecies species = creature.Entry;
            bool leader = creature.Id == taming.LeaderId;

            EterniaUI.DrawInsetPlate(spriteBatch, row, leader ? Color.Gold : Accent,
                creature.InPack ? EterniaUI.PanelSurfaceAlt : EterniaUI.PanelSurface, bullet: false);

            DrawPortrait(spriteBatch, creature, new Rectangle(row.X + 10, row.Y + 6, 48, 48));

            // The leader wears the crown on its portrait (2026-12-20), found at a glance down the list.
            if (leader)
            {
                EterniaIcons.Draw(spriteBatch, EterniaIcons.Icon.Crown, new Vector2(row.X + 4, row.Y + 2));
            }

            int nameX = row.X + 66;
            int nameW = (int)(row.Width * 0.19f);
            int qualX = nameX + nameW + 8;
            int qualW = (int)(row.Width * 0.10f);
            int levX = qualX + qualW + 8;
            int levW = (int)(row.Width * 0.15f);
            int lifeX = levX + levW + 10;
            int lifeW = (int)(row.Width * 0.15f);
            int dmgX = lifeX + lifeW + 10;
            int buttonsX = row.Right - 8 - ButtonsWidth;
            int dmgW = Math.Max(20, buttonsX - 8 - dmgX);

            // The name: click it to type another.
            var nameRect = new Rectangle(nameX - 4, row.Y + 5, nameW, 26);

            if (editingId == creature.Id)
            {
                editRect = nameRect;
                EterniaUI.DrawInsetPlate(spriteBatch, nameRect, Accent, EterniaUI.PanelBackground, bullet: false);

                string caret = Main.GameUpdateCount / 20 % 2 == 0 ? "|" : " ";
                EterniaUI.DrawTrimmedText(spriteBatch, editText + caret, new Vector2(nameX + 2, row.Y + 9),
                    nameW - 10, Color.White, 0.7f);
            }
            else
            {
                bool hover = nameRect.Contains(mouse);

                EterniaUI.DrawTrimmedText(spriteBatch, creature.Name, new Vector2(nameX, row.Y + 9), nameW - 6,
                    leader ? Color.Gold : hover ? new Color(255, 230, 170) : Color.White, 0.7f);

                if (hover)
                {
                    Main.LocalPlayer.mouseInterface = true;
                    EterniaUI.QueueTooltip(creature.Name, new[]
                    {
                        $"Click to rename it (up to {TamingRules.MaxNameLength} letters): Enter keeps the name, Esc cancels."
                    }, Accent);

                    if (Main.mouseLeft && Main.mouseLeftRelease)
                    {
                        Main.mouseLeftRelease = false;
                        StartTyping(creature);
                    }
                }
            }

            EterniaUI.DrawTrimmedText(spriteBatch, $"{species.DisplayName} - {SlotWord(species.Slots)}",
                new Vector2(nameX, row.Y + 35), nameW - 6, EterniaUI.MutedText, 0.56f);

            // Quality.
            int quality = creature.Quality;
            EterniaUI.DrawTrimmedText(spriteBatch, $"QUALITY {quality}", new Vector2(qualX, row.Y + 11), qualW,
                Color.White, 0.58f);
            EterniaUI.DrawTrimmedText(spriteBatch, TamingRules.Grade(quality), new Vector2(qualX, row.Y + 33), qualW,
                GradeColor(quality), 0.62f);

            if (new Rectangle(qualX, row.Y, qualW, row.Height).Contains(mouse))
            {
                EterniaUI.QueueTooltip($"Quality {quality} ({TamingRules.Grade(quality)})", new[]
                {
                    $"+{Percent(quality * TamingRules.DamagePerQuality)} damage.",
                    $"Half of how clean the taming was (every hit while it ate cost some), +{TamingRules.PerfectMealQuality} " +
                        "for a perfect meal, and more for a rarer creature.",
                    "Grades: Crude, Fair (30), Good (50), Fine (70), Perfect (90)."
                }, Accent);
            }

            // Level and experience.
            bool maxed = creature.Level >= species.MaxLevel;
            int need = TamingRules.ExperienceToNext(creature.Level);

            EterniaUI.DrawTrimmedText(spriteBatch, $"LEVEL {creature.Level} / {species.MaxLevel}",
                new Vector2(levX, row.Y + 9), levW, Color.White, 0.58f);
            EterniaUI.DrawProgressBar(spriteBatch, new Rectangle(levX, row.Y + 31, levW, 20),
                maxed ? 1f : creature.Experience / (float)need,
                maxed ? Color.Gold : new Color(110, 180, 250),
                maxed ? "MAX" : $"{creature.Experience}/{need}");

            if (new Rectangle(levX, row.Y, levW, row.Height).Contains(mouse))
            {
                EterniaUI.QueueTooltip($"Level {creature.Level} of {species.MaxLevel}", new[]
                {
                    $"+{Percent(TamingRules.LevelShare(creature.Level, species.MaxLevel))} damage " +
                        $"(+{Percent(TamingRules.LevelDamageCap)} at level {species.MaxLevel}, a little more every level).",
                    "It gains a point of experience for every point of damage it deals at a Beast Tamer's side " +
                        "(not to dummies, critters or statue spawns).",
                    $"Its species stops at level {species.MaxLevel}: what the world brings later grows further."
                }, Accent);
            }

            // Life (step 3): the bar, and FEED under it.
            DrawLife(spriteBatch, creature, taming, new Rectangle(lifeX, row.Y, lifeW, row.Height), mouse);

            // Damage.
            EterniaUI.DrawTrimmedText(spriteBatch, "DAMAGE", new Vector2(dmgX, row.Y + 11), dmgW,
                EterniaUI.MutedText, 0.54f);
            EterniaUI.DrawTrimmedText(spriteBatch, creature.Damage.ToString(), new Vector2(dmgX, row.Y + 31), dmgW,
                Color.White, 0.72f);

            if (new Rectangle(dmgX, row.Y, dmgW, row.Height).Contains(mouse))
            {
                EterniaUI.QueueTooltip($"{creature.Damage} damage", new[]
                {
                    $"Before your summon bonuses: {species.DisplayName} {species.BaseDamage}, " +
                        $"+{Percent(TamingRules.DamageBonus(creature.Quality, creature.Level, species.MaxLevel))} from its quality and level."
                }, Accent);
            }

            // The buttons.
            var packButton = new Rectangle(buttonsX, row.Y + 6, 62, 22);
            var leadButton = new Rectangle(buttonsX + 66, row.Y + 6, 62, 22);
            var releaseButton = new Rectangle(buttonsX, row.Y + 32, ButtonsWidth, 22);

            if (EterniaUI.DrawButton(spriteBatch, packButton, creature.InPack ? "IN PACK" : "RESTING",
                creature.InPack ? PackGreen : RestGrey))
            {
                taming.TogglePack(creature);
                SoundEngine.PlaySound(SoundID.MenuTick);
            }

            if (packButton.Contains(mouse))
            {
                EterniaUI.QueueTooltip(creature.InPack ? "In the pack" : "Resting", new[]
                {
                    "In the pack, it answers the whistle; resting, it stays in the Stable.",
                    "Blow the whistle again to call the pack as it is now."
                }, Accent);
            }

            if (EterniaUI.DrawButton(spriteBatch, leadButton, leader ? "LEADER" : "LEAD",
                leader ? Color.Gold * 0.85f : Accent, enabled: !leader))
            {
                taming.SetLeader(creature);
                SoundEngine.PlaySound(SoundID.MenuTick);
            }

            if (leadButton.Contains(mouse))
            {
                EterniaUI.QueueTooltip("The leader", new[]
                {
                    "The leader answers the whistle first and is always in the pack."
                }, Color.Gold);
            }

            bool armed = releaseArmedId == creature.Id && Main.GameUpdateCount < releaseArmedUntil;
            bool releaseConfirmed = false;

            if (EterniaUI.DrawButton(spriteBatch, releaseButton, armed ? "SURE? CLICK AGAIN" : "RELEASE",
                armed ? Color.IndianRed : new Color(122, 78, 78)))
            {
                if (armed)
                {
                    releaseArmedId = 0;
                    releaseConfirmed = true;
                }
                else
                {
                    releaseArmedId = creature.Id;
                    releaseArmedUntil = Main.GameUpdateCount + 180;
                }
            }

            if (releaseButton.Contains(mouse))
            {
                EterniaUI.QueueTooltip("Release", new[]
                {
                    $"It goes back to the wild, for good (the Stable holds {TamingRules.MaxStable}). Click twice."
                }, Color.IndianRed);
            }

            return releaseConfirmed;
        }

        // Its life against its maximum (a share of yours, by its size and level), or FAINTED in
        // red; under it FEED, which spends one meal of its diet from your bag to make it whole
        // and stand it up. The numbers come from TamingRules (D-040).
        private static void DrawLife(SpriteBatch spriteBatch, TamedCreature creature, BeastTamingPlayer taming,
            Rectangle column, Point mouse)
        {
            Player player = Main.LocalPlayer;
            TameSpecies species = creature.Entry;
            int maxLife = creature.MaxLife(player);
            int life = creature.Life(player);
            var bar = new Rectangle(column.X, column.Y + 7, column.Width, 20);

            if (creature.Fainted)
            {
                EterniaUI.DrawProgressBar(spriteBatch, bar, 0f, FaintRed, "");
                EterniaUI.DrawCenteredText(spriteBatch, "FAINTED", bar, FaintRed, 0.6f);
            }
            else
            {
                Color fill = creature.Health > 0.5f ? PackGreen
                    : creature.Health > 0.25f ? new Color(220, 190, 70)
                    : FaintRed;

                EterniaUI.DrawProgressBar(spriteBatch, bar, creature.Health, fill, $"{life}/{maxLife}");
            }

            if (bar.Contains(mouse))
            {
                EterniaUI.QueueTooltip(creature.Fainted ? "Fainted" : $"Life {life} of {maxLife}", new[]
                {
                    $"{Percent(TamingRules.SizeLifeShare(species.Slots))} of your maximum life ({SlotWord(species.Slots)}), " +
                        $"+{Percent(TamingRules.LifePerLevel)} for every level past the first.",
                    "Enemies' bodies and shots hurt it. At 0 it faints, leaves the fight and won't answer " +
                        "the whistle until it eats.",
                    $"Tamer whips heal it as the lash passes over it (Beast Whip {Percent(TamingRules.BeastWhipHeal)}, " +
                        $"Beastcaller {Percent(TamingRules.BeastcallerHeal)}, Wildmend {Percent(TamingRules.WildmendHeal)}): " +
                        "a Beast Tamer's. Food always does. It never heals by itself."
                }, creature.Fainted ? FaintRed : Accent);
            }

            bool hasMeal = taming.FindMeal(species.Diet) >= 0;
            bool canFeed = creature.Wounded && hasMeal;
            var feed = new Rectangle(column.X, column.Y + 32, column.Width, 22);
            string label = !creature.Wounded ? "WHOLE" : hasMeal ? "FEED" : "NO FOOD";

            if (EterniaUI.DrawButton(spriteBatch, feed, label, creature.Fainted ? FaintRed : PackGreen, enabled: canFeed))
            {
                taming.Feed(creature);
            }

            if (feed.Contains(mouse))
            {
                string diet = TameFood.DietName(species.Diet);

                EterniaUI.QueueTooltip("Feed it", new[]
                {
                    !creature.Wounded ? "It is whole: nothing to heal."
                        : hasMeal ? $"One meal of {diet} from your bag: whole again" +
                            (creature.Fainted ? ", and back on its feet. Blow the whistle to call it." : ".")
                        : $"It eats {diet}: carry some to feed it.",
                    "Plain food goes first; a gold critter or a perfect meal is kept for taming."
                }, PackGreen);
            }
        }

        // The creature as the game draws it: the sheet of the very NPC you tamed, still (and
        // dimmed while it lies fainted).
        private static void DrawPortrait(SpriteBatch spriteBatch, TamedCreature creature, Rectangle box)
        {
            if (!ContentSamples.NpcsByNetId.TryGetValue(creature.Look, out NPC sample))
            {
                return;
            }

            int npcType = sample.type;
            Main.instance.LoadNPC(npcType);

            TameSpecies species = creature.Entry;

            // A great beast: the small one, as it follows you; lying down while it is fainted.
            Texture2D texture = species.Small?.Texture ?? TextureAssets.Npc[npcType].Value;
            int frames = species.Small != null ? BeastSheet.Frames : Math.Max(1, Main.npcFrameCount[npcType]);
            int frameHeight = texture.Height / frames;
            int frame = species.Small != null && creature.Fainted
                ? BeastSheet.FallenFrame
                : Math.Clamp(species.IdleFrame >= 0 ? species.IdleFrame : species.AnimStart, 0, frames - 1);
            var source = new Rectangle(0, frame * frameHeight, texture.Width, frameHeight);

            float scale = Math.Min(1.5f, Math.Min((box.Width - 4) / (float)texture.Width, (box.Height - 4) / (float)frameHeight));
            Color color = Color.White;

            // A slime's sheet is grey: the game tints it with that slime's own colour.
            if (species.Translucent)
            {
                color = new Color(sample.color.R, sample.color.G, sample.color.B) * 0.9f;
            }

            if (creature.Fainted)
            {
                color = Color.Lerp(color, new Color(70, 70, 80), 0.6f) * 0.7f;
            }

            spriteBatch.Draw(texture, box.Center.ToVector2(), source, color, 0f,
                new Vector2(texture.Width / 2f, frameHeight / 2f), scale, SpriteEffects.None, 0f);
        }

        private static void DrawScrollBar(SpriteBatch spriteBatch, Rectangle track, int scroll, int maxScroll,
            int visible, int total)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            spriteBatch.Draw(pixel, track, EterniaUI.PanelBackground * 0.9f);

            int thumbHeight = Math.Max(24, track.Height * visible / Math.Max(1, total));
            int thumbY = track.Y + (track.Height - thumbHeight) * scroll / Math.Max(1, maxScroll);

            spriteBatch.Draw(pixel, new Rectangle(track.X + 1, thumbY, track.Width - 2, thumbHeight), Accent * 0.85f);
        }

        private static string SlotsText(float slots) =>
            slots == (int)slots ? ((int)slots).ToString() : slots.ToString("0.#");

        private static string SlotWord(float slots) =>
            slots < 1f ? "half a slot" : slots > 1f ? $"{SlotsText(slots)} slots" : "1 slot";

        private static string Percent(float fraction) => $"{fraction * 100f:0.#}%";

        private static Color GradeColor(int quality) =>
            quality >= 90 ? Color.Gold
            : quality >= 70 ? new Color(110, 210, 255)
            : quality >= 50 ? new Color(120, 220, 120)
            : quality >= 30 ? Color.White
            : new Color(160, 160, 160);
    }
}
