using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Content;

using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Eternia.Content.Systems
{
    // THE GLOW OF A WEAPON (D-069, 2026-12-16). A weapon redrawn by tools/gen_weapons.js writes what
    // its drawing calls light -- a forge-hot edge, a crack of magma, lit gems, a bead of venom -- alone
    // on <Item>_Glow.png, laid out like its own sheet. Whatever draws the weapon (its swing, its held
    // look, the item lying in the world) draws that sheet over it at full brightness, so the light
    // keeps shining in a cave. One answer per item type: its glow sheet, or none.
    public class WeaponGlow : ModSystem
    {
        private static readonly Dictionary<int, Asset<Texture2D>> glowOf = new Dictionary<int, Asset<Texture2D>>();
        private static readonly Dictionary<int, (Asset<Texture2D> Art, Asset<Texture2D> Glow)> hiltOf = new Dictionary<int, (Asset<Texture2D> Art, Asset<Texture2D> Glow)>();

        // The glow sheet drawn over this item, or null (and always null on a server).
        public static Texture2D For(Item item)
        {
            if (Main.dedServ || item?.ModItem == null)
            {
                return null;
            }

            if (!glowOf.TryGetValue(item.type, out Asset<Texture2D> glow))
            {
                string path = item.ModItem.Texture + "_Glow";
                glow = ModContent.HasAsset(path) ? ModContent.Request<Texture2D>(path) : null;
                glowOf[item.type] = glow;
            }

            return glow?.Value;
        }

        // The hilt alone (<Item>_Hilt.png and its own glow sheet, D-078): one picture laid out like a frame
        // of the item, for the moves where the blade has left it -- a whip, a stream of mercury, petals.
        // Null when the item has none (and always on a server).
        public static Texture2D Hilt(Item item, out Texture2D glow)
        {
            glow = null;

            if (Main.dedServ || item?.ModItem == null)
            {
                return null;
            }

            if (!hiltOf.TryGetValue(item.type, out var hilt))
            {
                string path = item.ModItem.Texture + "_Hilt";
                hilt = (ModContent.HasAsset(path) ? ModContent.Request<Texture2D>(path) : null,
                    ModContent.HasAsset(path + "_Glow") ? ModContent.Request<Texture2D>(path + "_Glow") : null);
                hiltOf[item.type] = hilt;
            }

            glow = hilt.Glow?.Value;
            return hilt.Art?.Value;
        }

        // The item's sprite (loaded) and the frame of its animation showing now.
        public static Texture2D Sprite(Item item, out Rectangle frame)
        {
            Main.instance.LoadItem(item.type);
            Texture2D texture = TextureAssets.Item[item.type].Value;
            frame = Main.itemAnimations[item.type] != null
                ? Main.itemAnimations[item.type].GetFrame(texture)
                : texture.Frame();
            return texture;
        }

        // The item drawn as a held thing is drawn: lit by the world, then its glow at full strength.
        // shown: which of its frames (-1: the one its animation is at).
        public static void Draw(Item item, Vector2 screen, Color light, float rotation, Vector2 origin, float scale, SpriteEffects effects, int shown = -1)
        {
            Texture2D texture = Sprite(item, out Rectangle frame);

            if (shown >= 0)
            {
                frame.Y = shown * item.height;
                frame.Height = item.height;
            }

            Main.EntitySpriteDraw(texture, screen, frame, light, rotation, origin, scale, effects, 0);

            Texture2D glow = For(item);

            if (glow != null)
            {
                Main.EntitySpriteDraw(glow, screen, frame, Color.White, rotation, origin, scale, effects, 0);
            }
        }

        public override void Unload()
        {
            glowOf.Clear();
            hiltOf.Clear();
        }
    }
}
