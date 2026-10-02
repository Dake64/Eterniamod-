using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Globals
{
    // THE PREY's reticle (2026-10-02, the Archer pass): four gold brackets around the foe an
    // Archer marked, drawn in the world so they sit on it whatever the zoom. Yours pulses gold --
    // orange while your Hawk's Eye runs; an ally's prey is marked in a quieter white, so a party
    // sees whom its archer hunts (the mark travels: ArcherPlayer.SendHunt).
    public class ArcherPreyGlobalNPC : GlobalNPC
    {
        public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Color? color = null;

            foreach (Player player in Main.ActivePlayers)
            {
                var archer = player.GetModPlayer<ArcherPlayer>();

                if (archer.Prey != npc.whoAmI || !archer.IsActiveArcher() || archer.PreyNpc == null)
                {
                    continue;
                }

                if (player.whoAmI == Main.myPlayer)
                {
                    float pulse = 0.75f + 0.25f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 6f);
                    color = (archer.Eye ? ArcherHunt.EyeColor : ArcherHunt.HuntColor) * pulse;
                    break;
                }

                color ??= Color.White * 0.55f;
            }

            if (color is not Color c)
            {
                return;
            }

            Rectangle box = npc.Hitbox;
            box.Inflate(8, 8);
            box.Offset((int)-screenPos.X, (int)-screenPos.Y);

            int arm = System.Math.Max(8, System.Math.Min(box.Width, box.Height) / 4);
            Texture2D pixel = TextureAssets.MagicPixel.Value;

            // Four corner brackets.
            foreach (Point corner in new[] { new Point(box.Left, box.Top), new Point(box.Right, box.Top), new Point(box.Left, box.Bottom), new Point(box.Right, box.Bottom) })
            {
                int dx = corner.X == box.Left ? 1 : -1;
                int dy = corner.Y == box.Top ? 1 : -1;

                spriteBatch.Draw(pixel, new Rectangle(dx > 0 ? corner.X : corner.X - arm, corner.Y - (dy > 0 ? 0 : 2), arm, 2), c);
                spriteBatch.Draw(pixel, new Rectangle(corner.X - (dx > 0 ? 0 : 2), dy > 0 ? corner.Y : corner.Y - arm, 2, arm), c);
            }
        }
    }
}
