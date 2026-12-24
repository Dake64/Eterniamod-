using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Content;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Items;

namespace Eternia.Content.Systems
{
    // A FIST AS IT IS WORN (D-078, 2026-12-24): the hand alone, as big as a hand, on the end of an arm --
    // <Fist>_Worn.png and its glow (tools/weapons/Fists.js), four frames, the wrist of all thirteen at
    // the same place. A fist that stores something says which frame it wears (IFistWeapon.WornFrame);
    // the others turn like the item on the shelf. HeldWeapon wears two of them; FistMove poses them.
    public class WornFist : ModSystem
    {
        // Where the wrist is in a frame of 34 x 32.
        private static readonly Vector2 Wrist = new Vector2(9f, 18f);
        private const int Frames = 4;

        private static readonly Dictionary<string, (Asset<Texture2D> Hand, Asset<Texture2D> Glow)> worn = new();

        // The hand at a point of the world, its knuckles along angle; frame -1: the one worn now.
        public static void Draw(Player player, Vector2 world, float angle, Color light, bool turned, float scale, int frame = -1, float opacity = 1f)
        {
            Item item = player.HeldItem;

            if (Main.dedServ || item?.ModItem is not IFistWeapon fist)
            {
                return;
            }

            (Asset<Texture2D> hand, Asset<Texture2D> glow) = Find(fist.WornTexture);

            if (hand == null)
            {
                return;
            }

            if (frame < 0)
            {
                frame = fist.WornFrame(player);
            }

            if (frame < 0)
            {
                WeaponGlow.Sprite(item, out Rectangle shelf);
                frame = shelf.Y / System.Math.Max(1, item.height);
            }

            Texture2D texture = hand.Value;
            int height = texture.Height / Frames;
            Rectangle source = new Rectangle(0, System.Math.Clamp(frame, 0, Frames - 1) * height, texture.Width, height);
            Vector2 grip = new Vector2(Wrist.X, turned ? height - Wrist.Y : Wrist.Y);
            SpriteEffects effects = turned ? SpriteEffects.FlipVertically : SpriteEffects.None;
            Main.EntitySpriteDraw(texture, world - Main.screenPosition, source, light * opacity, angle, grip, scale, effects, 0);

            if (glow != null)
            {
                Main.EntitySpriteDraw(glow.Value, world - Main.screenPosition, source, Color.White * opacity, angle, grip, scale, effects, 0);
            }
        }

        private static (Asset<Texture2D> Hand, Asset<Texture2D> Glow) Find(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return default;
            }

            if (!worn.TryGetValue(path, out var found))
            {
                found = (ModContent.HasAsset(path) ? ModContent.Request<Texture2D>(path) : null,
                    ModContent.HasAsset(path + "_Glow") ? ModContent.Request<Texture2D>(path + "_Glow") : null);
                worn[path] = found;
            }

            return found;
        }

        public override void Unload() => worn.Clear();
    }
}
