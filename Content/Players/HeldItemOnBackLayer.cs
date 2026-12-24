using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Players
{
    // Whatever you are holding rides on your back while you are not using it.
    //
    // The owner wanted the thing the "weapons on back" mods do, built in: the selected weapon
    // or tool is sheathed across the back -- hilt over the far shoulder, blade down toward the
    // near hip -- and comes off the back the moment you swing it, because from then on the
    // game draws it in your hand. No config: it is part of what the mod looks like.
    //
    // The layer sits between the back accessories and the head-back layer (over a cape, behind
    // the body), so the sheath reads as worn rather than pasted on. Between() rather than a
    // child position, so its visibility is its own. (I first blamed AfterParent(BackAcc) for
    // the sheath not showing -- a child inherits its parent's visibility -- but vanilla layers
    // are always Visible and return early inside their draw, so that was not it. The real
    // cause, found 2026-12-04 in the diagnostic's own logs: it was drawn, but INVISIBLE. Its
    // colour came from drawInfo.itemColor, which is (0,0,0,0) while the item is not in use --
    // 3714 of 3719 logged draws were fully transparent; the one that showed was the Rainbow
    // Gun, whose GetAlpha ignores the light. So the colour is now the light where the player
    // stands, the way the particles take theirs.) It draws only what the game would draw in
    // the hand:
    // items with a use animation and either damage or tool power. Nothing held out
    // permanently (torches, holdStyle != 0), nothing consumable, nothing that places, and
    // nothing that hides its own use graphic (yoyos) ever goes on the back.
    public class HeldItemOnBackLayer : PlayerDrawLayer
    {
        // The largest sword sprites are ~54px; anything past this is shrunk so it stays a
        // sheathed weapon and not a billboard.
        private const float MaxSpritePixels = 56f;

        public override Position GetDefaultPosition() => new Between(PlayerDrawLayers.BackAcc, PlayerDrawLayers.HeadBack);

        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            if (drawInfo.shadow != 0f || player.dead || player.invis || player.ghost)
            {
                return false;
            }

            bool sheathable = ShowsOnBack(player.HeldItem);
            bool visible = player.itemAnimation <= 0 && sheathable;

            // In use, the game draws it in the hand; the sheath would be a second copy.
            return visible;
        }

        public static bool ShowsOnBack(Item item)
        {
            if (item == null || item.IsAir)
            {
                return false;
            }

            // A weapon held by its own look (D-069) hides vanilla's use graphic only because it
            // draws itself in the hand; at rest it is sheathed like any other.
            bool drawsItself = item.ModItem is Items.IHeldSwing || item.ModItem is Items.IHeldWeapon;

            if (item.holdStyle != 0 || item.consumable || (item.noUseGraphic && !drawsItself))
            {
                return false;
            }

            // -1 means "places nothing"; any other value places a tile or a wall.
            if (item.createTile > -1 || item.createWall > -1 || item.useStyle == ItemUseStyleID.None)
            {
                return false;
            }

            bool weapon = item.damage > 0;
            bool tool = item.pick > 0 || item.axe > 0 || item.hammer > 0;
            return weapon || tool;
        }

        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            Item item = player.HeldItem;

            Main.instance.LoadItem(item.type);
            Texture2D texture = TextureAssets.Item[item.type].Value;
            Rectangle frame = Main.itemAnimations[item.type] != null
                ? Main.itemAnimations[item.type].GetFrame(texture)
                : texture.Frame();

            int largest = Math.Max(frame.Width, frame.Height);
            float scale = largest > MaxSpritePixels ? MaxSpritePixels / largest : 1f;

            int direction = player.direction;
            float gravity = player.gravDir;

            // Just behind the shoulder line, on the far side of the body. The walk bob lifts the
            // torso two pixels on frames 7-9 and 14-16; the sheath rides with it.
            Vector2 position = drawInfo.Position + new Vector2(player.width / 2f, player.height / 2f);
            position += new Vector2(-direction * 6f, -2f * gravity);
            int bodyFrame = player.bodyFrame.Y / player.bodyFrame.Height;
            if ((bodyFrame >= 7 && bodyFrame <= 9) || (bodyFrame >= 14 && bodyFrame <= 16))
            {
                position.Y -= 2f * gravity;
            }
            position -= Main.screenPosition;

            // Item sprites point up-right. A quarter turn puts the hilt over the far shoulder
            // and the blade down toward the near hip; facing left mirrors the sprite and the
            // turn together, and flipped gravity mirrors it again.
            float rotation = direction * MathHelper.PiOver2 * gravity;
            SpriteEffects effects = direction < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            if (gravity < 0f)
            {
                effects |= SpriteEffects.FlipVertically;
            }

            // The light where the player stands (not drawInfo.itemColor: see the note at the top),
            // passed through the item's own GetAlpha so glowing items still glow.
            Color color = item.GetAlpha(Lighting.GetColor(player.Center.ToTileCoordinates()));

            // On the Soul page's portrait (PlayerPortrait) the character is drawn in full light.
            if (player.socialIgnoreLight)
            {
                color = item.GetAlpha(Color.White);
            }

            drawInfo.DrawDataCache.Add(new DrawData(
                texture,
                position.Floor(),
                frame,
                color,
                rotation,
                frame.Size() / 2f,
                scale,
                effects,
                0));
        }
    }
}
