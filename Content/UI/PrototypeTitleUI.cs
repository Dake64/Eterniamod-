using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI;

namespace Eternia.Content.UI
{
    // THE NAME OF THE FORM, across the screen (D-071, 2026-12-19; the owner chose "Sí, en grande"):
    // as Prototype-01 finishes its entrance (PrototypeForm.TitleTick), its name -- "PROTOTYPE-01"
    // big, and under it what it became, "VESSEL OF THE BLADE" -- with a line in the summoner's Soul
    // colour, for two and a half seconds. Drawn on each client that is near the entrance; nothing
    // of it travels (the boss's timer, which every client runs, calls Show).
    public class PrototypeTitleUI : ModSystem
    {
        private const int DisplayTicks = 150;
        private const int FadeIn = 16;
        private const int FadeOut = 34;

        // Farther than this from the entrance, it is someone else's boss.
        private const float Reach = 3000f;

        private static int remainingTicks;
        private static string title = "";
        private static string subtitle = "";
        private static Color accent = Color.White;

        public static void Show(NPC npc, Vector2 spot, Color soulColour)
        {
            if (Main.dedServ || Main.LocalPlayer == null || Vector2.Distance(Main.LocalPlayer.Center, spot) > Reach)
            {
                return;
            }

            // A rare one is written by its rarity's own screen, at this same tick (D-081).
            if (BossRarityBannerUI.Announces(npc))
            {
                return;
            }

            // "Prototype-01, Vessel of the Blade": the name, then what it became.
            string name = npc.TypeName ?? "";
            int comma = name.IndexOf(", ");
            title = (comma > 0 ? name.Substring(0, comma) : name).ToUpperInvariant();
            subtitle = comma > 0 ? name.Substring(comma + 2).ToUpperInvariant() : "";
            accent = soulColour;
            remainingTicks = DisplayTicks;
        }

        public override void Unload()
        {
            remainingTicks = 0;
        }

        public override void OnWorldUnload()
        {
            remainingTicks = 0;
        }

        public override void UpdateUI(GameTime gameTime)
        {
            if (remainingTicks > 0)
            {
                remainingTicks--;
            }
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int index = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text"));

            if (index != -1)
            {
                layers.Insert(index, new LegacyGameInterfaceLayer("Eternia: Prototype Title", DrawTitle, InterfaceScaleType.UI));
            }
        }

        private static bool DrawTitle()
        {
            if (remainingTicks <= 0 || !EterniaUI.ShouldDrawPlayerUI(Main.LocalPlayer))
            {
                return true;
            }

            int elapsed = DisplayTicks - remainingTicks;
            float alpha = elapsed < FadeIn ? elapsed / (float)FadeIn : remainingTicks < FadeOut ? remainingTicks / (float)FadeOut : 1f;
            float open = MathHelper.Clamp(elapsed / 24f, 0f, 1f);
            open = 1f - (1f - open) * (1f - open);

            SpriteBatch spriteBatch = Main.spriteBatch;
            Vector2 centre = new Vector2(Main.screenWidth / 2f, Main.screenHeight * 0.3f);

            // The name settles in from a little larger.
            float scale = 1.25f - 0.2f * open;
            Utils.DrawBorderStringBig(spriteBatch, title, centre, Color.White * alpha, scale, 0.5f, 0.5f);

            // The line in the Soul's colour, opening from the middle.
            int width = (int)(360f * open);
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Rectangle line = new Rectangle((int)centre.X - width / 2, (int)(centre.Y + 38f), width, 3);
            spriteBatch.Draw(pixel, line, accent * (0.9f * alpha));
            spriteBatch.Draw(pixel, new Rectangle(line.X + width / 4, line.Y + 4, width / 2, 1), accent * (0.5f * alpha));

            if (subtitle.Length > 0)
            {
                Utils.DrawBorderString(spriteBatch, subtitle, centre + new Vector2(0f, 62f), Color.Lerp(accent, Color.White, 0.55f) * alpha, 1.1f, 0.5f, 0.5f);
            }

            return true;
        }
    }
}
