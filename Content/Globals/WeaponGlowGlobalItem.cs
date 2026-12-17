using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Systems;

namespace Eternia.Content.Globals
{
    // A weapon with a glow sheet (WeaponGlow) keeps its light lying on the ground too: the sheet is
    // drawn over the dropped item, on the frame its animation shows, at full brightness.
    public class WeaponGlowGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item item, bool lateInstantiation) =>
            item.ModItem != null && item.ModItem.Mod == Mod;

        public override void PostDrawInWorld(Item item, SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
        {
            Texture2D glow = WeaponGlow.For(item);

            if (glow == null)
            {
                return;
            }

            WeaponGlow.Sprite(item, out Rectangle frame);

            // where vanilla draws a dropped item: its frame centred on the item, resting on its bottom
            Vector2 at = new Vector2(item.position.X - Main.screenPosition.X + item.width / 2f,
                item.position.Y - Main.screenPosition.Y + item.height - frame.Height / 2f + 2f);

            spriteBatch.Draw(glow, at, frame, Color.White, rotation, frame.Size() / 2f, scale, SpriteEffects.None, 0f);
        }
    }
}
