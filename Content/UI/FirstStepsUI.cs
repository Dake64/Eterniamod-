using System.Collections.Generic;
using Eternia.Content.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace Eternia.Content.UI
{
    // The first-steps checklist, on screen until a class Soul is active (FirstSteps): what to
    // do next, what is already done, and the keys as they are actually bound.
    //
    // It sits under the EXP bar row and hides while a full-size panel is open: a checklist
    // over the passive tree would be noise exactly when the player is doing the step.
    //
    // (A "talk to me" tag used to float over the Eternal as well; the owner asked for it to go.)
    public class FirstStepsUI : ModSystem
    {
        // Big on purpose (owner, 2026-09-16: "mas grande la fuente de todo first steps"): this is
        // read by someone who has never seen the mod, from across the room, once.
        private const int PanelWidth = 600;
        private const float TitleScale = 0.72f;
        private const float StepScale = 0.8f;
        private const float PathScale = 0.72f;

        // The chrome draws a title band this tall with a rule under it (EterniaUI.DrawPanel);
        // the title lives in the band and the list starts below the rule, never across it.
        private const int BandHeight = 56;
        private const int ListTop = BandHeight + 14;
        private const int LineHeight = 28;
        private const int BottomPad = 16;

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

            // Out of the way while talking to the Eternal (the dialog box sits exactly where this
            // panel does -- owner: "no me deja hablar... porque tapa el recuadro de conversacion"),
            // in the settings (binding the keys) or with an Eternia panel open.
            if (!EterniaUI.ShouldDrawWorldOverlay(player) ||
                !EterniaUI.ShouldDrawHudStrip(player) ||
                player.talkNPC >= 0 ||
                !FirstSteps.InFirstSteps(player))
            {
                return true;
            }

            DrawChecklist(Main.spriteBatch, FirstSteps.Current(player));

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

            int height = ListTop + steps.Length * LineHeight + (keysUnbound ? LineHeight : 0) + BottomPad;

            // Under the EXP bar row (14 + up to 82 tall), never over it. With the inventory open it
            // slides clear of the coin columns (the steps happen IN the inventory: craft, equip)
            // and, on a screen with no room for that, steps aside.
            Rectangle panel = EterniaUI.GetTopCenterPanel(PanelWidth, height, 104);

            if (!EterniaUI.TryPlaceClearOfInventory(ref panel, EterniaUI.TopRightReserveBelowHud))
            {
                return;
            }

            Color accent = EterniaUI.Brand;

            EterniaUI.DrawPanel(spriteBatch, panel, accent, 0.9f, BandHeight);

            EterniaUI.DrawCenteredText(
                spriteBatch,
                "FIRST STEPS",
                new Rectangle(panel.X, panel.Y + 17, panel.Width, 24),
                EterniaUI.MutedText,
                TitleScale);

            float pulse = 0.6f + 0.4f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 5f);

            int y = panel.Y + ListTop;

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
                    new Vector2(panel.X + 22, y),
                    panel.Width - 44,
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
                    new Vector2(panel.X + 22, y),
                    panel.Width - 44,
                    FirstSteps.WarnColor,
                    PathScale);
            }
        }
    }
}
