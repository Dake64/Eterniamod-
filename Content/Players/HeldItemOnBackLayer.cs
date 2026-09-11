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
    // cause is still being diagnosed; see the logging below.) It draws only what the game
    // would draw in the hand:
    // items with a use animation and either damage or tool power. Nothing held out
    // permanently (torches, holdStyle != 0), nothing consumable, nothing that places, and
    // nothing that hides its own use graphic (yoyos) ever goes on the back.
    public class HeldItemOnBackLayer : PlayerDrawLayer
    {
        // The largest sword sprites are ~54px; anything past this is shrunk so it stays a
        // sheathed weapon and not a billboard.
        private const float MaxSpritePixels = 56f;

        public override Position GetDefaultPosition() => new Between(PlayerDrawLayers.BackAcc, PlayerDrawLayers.HeadBack);

        // DIAGNOSTIC (2026-09-11): the owner reports the sheath never shows, and I cannot see
        // the game. Once every five seconds, while the local player holds a sheathable item,
        // this writes what the layer decided and where it drew to client.log, so the next
        // play session answers the question. Remove once the cause is known.
        // Frame-based, not call-based: the first version counted calls, and since the head-only
        // render asks for visibility too, every 300th call landed on a head-only pass and the
        // main pass was never logged. Now every call in one frame out of 300 is logged.
        private static bool DiagFrame => Main.GameUpdateCount % 300 == 0;

        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            if (drawInfo.shadow != 0f || player.dead || player.invis || player.ghost)
            {
                return false;
            }

            bool sheathable = ShowsOnBack(player.HeldItem);
            bool visible = player.itemAnimation <= 0 && sheathable;

            if (player.whoAmI == Main.myPlayer && DiagFrame)
            {
                Mod.Logger.Info($"[sheath] item={player.HeldItem?.Name ?? "none"} sheathable={sheathable} itemAnimation={player.itemAnimation} visible={visible} shadow={drawInfo.shadow} headOnly={drawInfo.headOnlyRender}");
            }

            // In use, the game draws it in the hand; the sheath would be a second copy.
            return visible;
        }

        public static bool ShowsOnBack(Item item)
        {
            if (item == null || item.IsAir)
            {
                return false;
            }

            if (item.holdStyle != 0 || item.consumable || item.noUseGraphic)
            {
                return false;
            }

            if (item.createTile >= 0 || item.createWall >= 0 || item.useStyle == ItemUseStyleID.None)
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

            Color color = item.GetAlpha(drawInfo.itemColor);

            if (player.whoAmI == Main.myPlayer && DiagFrame)
            {
                Mod.Logger.Info($"[sheath] draw item={item.Name} texture={texture.Width}x{texture.Height} frame={frame} pos={position} playerScreen={drawInfo.Position - Main.screenPosition} scale={scale} rotation={rotation} color={color} effects={effects} cacheCount={drawInfo.DrawDataCache.Count}");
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
