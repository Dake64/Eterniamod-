using System.Collections.Generic;
using Eternia.Content.NPCs;
using Eternia.Content.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI;

namespace Eternia.Content.UI
{
    // The first-steps checklist, on screen until a class Soul is active (FirstSteps): what to
    // do next, what is already done, and the keys as they are actually bound. While the first
    // step is "talk to the Eternal", a tag floats over the Eternal himself -- clamped to the
    // screen edge when he is off it, so it also points the way.
    //
    // It sits under the EXP bar row and hides while a full-size panel is open: a checklist
    // over the passive tree would be noise exactly when the player is doing the step.
    public class FirstStepsUI : ModSystem
    {
        // Big on purpose (owner, 2026-09-16: "mas grande la fuente de todo first steps"): this is
        // read by someone who has never seen the mod, from across the room, once.
        private const int PanelWidth = 600;
        private const int LineHeight = 28;
        private const float TitleScale = 0.72f;
        private const float StepScale = 0.8f;
        private const float PathScale = 0.72f;

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text"));

            if (index != -1)
            {
                layers.Insert(
                    index,
                    new LegacyGameInterfaceLayer(
                        "Eternia: First Steps",
                        Draw,
                        InterfaceScaleType.UI));
            }
        }

        private bool Draw()
        {
            Player player = Main.LocalPlayer;

            if (!EterniaUI.ShouldDrawWorldOverlay(player) || !FirstSteps.InFirstSteps(player))
            {
                return true;
            }

            SpriteBatch spriteBatch = Main.spriteBatch;
            FirstSteps.Step current = FirstSteps.Current(player);

            DrawChecklist(spriteBatch, current);

            if (current == FirstSteps.Step.TalkToEternal)
            {
                DrawEternalTag(spriteBatch);
            }

            return true;
        }

        // The four steps in order, the current one lit, the done ones ticked.
        private static void DrawChecklist(SpriteBatch spriteBatch, FirstSteps.Step current)
        {
            var steps = new[]
            {
                FirstSteps.Step.TalkToEternal,
                FirstSteps.Step.CraftSoul,
                FirstSteps.Step.EquipSoul,
                FirstSteps.Step.BindKeys
            };

            bool keysUnbound = !FirstSteps.MenuKeyBound || !FirstSteps.SkillKeyBound;

            int height = 44 + steps.Length * LineHeight + (keysUnbound ? LineHeight : 0) + 12;

            // Under the EXP bar row (14 + up to 82 tall), never over it.
            Rectangle panel = EterniaUI.GetTopCenterPanel(PanelWidth, height, 104);

            Color accent = EterniaUI.Brand;

            EterniaUI.DrawPanel(spriteBatch, panel, accent, 0.9f);

            EterniaUI.DrawCenteredText(
                spriteBatch,
                "FIRST STEPS",
                new Rectangle(panel.X, panel.Y + 10, panel.Width, 26),
                EterniaUI.MutedText,
                TitleScale);

            float pulse = 0.6f + 0.4f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 5f);

            int y = panel.Y + 42;

            foreach (FirstSteps.Step step in steps)
            {
                bool done = step < current;
                bool now = step == current;

                string mark = done ? "[x]" : (now ? "[>]" : "[ ]");

                Color color =
                    done ? EterniaUI.MutedText :
                    now ? Color.Lerp(Color.Gold, Color.White, pulse) :
                    Color.White * 0.75f;

                EterniaUI.DrawTrimmedText(
                    spriteBatch,
                    $"{mark} {FirstSteps.Label(step)}",
                    new Vector2(panel.X + 16, y),
                    panel.Width - 32,
                    color,
                    StepScale);

                y += LineHeight;
            }

            // An unbound key gets the path spelled out, whatever step you are on: the menu key
            // is needed from level 1, and nothing else on screen says where keys are set.
            if (keysUnbound)
            {
                EterniaUI.DrawTrimmedText(
                    spriteBatch,
                    $"    Bind keys: {FirstSteps.KeybindsPath}",
                    new Vector2(panel.X + 16, y),
                    panel.Width - 32,
                    FirstSteps.WarnColor,
                    PathScale);
            }
        }

        // "Talk to me" over the Eternal's head, bobbing; at the screen edge when he is off it.
        private static void DrawEternalTag(SpriteBatch spriteBatch)
        {
            int index = NPC.FindFirstNPC(ModContent.NPCType<EternalNPC>());

            if (index < 0)
            {
                return;
            }

            NPC eternal = Main.npc[index];

            const int Width = 300;
            const int Height = 32;

            float bob = (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 4f) * 4f;

            Vector2 anchor =
                eternal.Top - Main.screenPosition + new Vector2(0f, -34f + bob);

            anchor = EterniaUI.ClampWorldAnchored(anchor, -Width / 2, -Height, Width, Height + 12);

            Rectangle pill =
                new Rectangle((int)anchor.X - Width / 2, (int)anchor.Y - Height, Width, Height);

            EterniaUI.DrawPill(spriteBatch, pill, "THE ETERNAL - TALK TO ME", Color.Gold, 0.7f);

            // A pointer under the pill, at him.
            Texture2D pixel = TextureAssets.MagicPixel.Value;

            for (int i = 0; i < 4; i++)
            {
                spriteBatch.Draw(
                    pixel,
                    new Rectangle(pill.Center.X - (4 - i), pill.Bottom + i * 2, (4 - i) * 2, 2),
                    Color.Gold);
            }
        }
    }
}
