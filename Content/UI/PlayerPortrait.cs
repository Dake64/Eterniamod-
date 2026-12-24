using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.ModLoader;

namespace Eternia.Content.UI
{
    // YOUR CHARACTER, ALIVE, ON A PAGE (2026-12-23, the Soul page): the armour, the dyes, the wings and
    // the weapon on the back, moving as it moves in the world, as the Codex shows its bosses.
    //
    // It is drawn the way the game does it in its own windows (UICharacter; Main.DrawClothesWindow, the
    // dresser's). The player's renderer writes straight to the screen instead of through the sprite
    // batch, so what the page has drawn so far must be sent first -- that is the End and Begin here --
    // and Immediate is what lets the dyes work.
    public class PlayerPortrait : ModSystem
    {
        // Set when it could not be drawn (another mod's layer can fail outside the world): the page
        // goes on without it instead of failing every frame.
        private static bool failed;

        public override void Unload()
        {
            failed = false;
        }

        // `feet` is where it stands, in interface pixels. False when there is no portrait to show.
        public static bool Draw(SpriteBatch spriteBatch, Player player, Point feet, int scale)
        {
            if (failed)
            {
                return false;
            }

            bool ignoresLight = player.socialIgnoreLight;
            float gravity = player.gravDir;
            int heldProjectile = player.heldProj;

            spriteBatch.End();
            spriteBatch.Begin(SpriteSortMode.Immediate, null, SamplerState.PointClamp, null, null, null, Main.UIScaleMatrix);

            try
            {
                // In full light, wherever you are: the dark of a cave would leave a black shape. On its
                // feet, even with gravity turned over. And without the projectile it holds out, which
                // would be drawn at its place in the world, on top of the page.
                player.socialIgnoreLight = true;
                player.gravDir = 1f;
                player.heldProj = -1;

                // The quarter pixel: the renderer cuts its positions to whole pixels, and a hair under
                // one would make the character tremble as the camera moves.
                Vector2 corner = new Vector2(feet.X - player.width / 2 + 0.25f, feet.Y - player.height + 0.25f);

                Main.PlayerRenderer.DrawPlayer(
                    Main.Camera, player, corner + Main.screenPosition, 0f, Vector2.Zero, 0f, player.mount.Active ? 1 : scale);
            }
            catch (Exception e)
            {
                failed = true;
                ModContent.GetInstance<ETERNIA.ETERNIA>().Logger.Warn($"Eternia: the character could not be drawn on the Soul page: {e}");
            }
            finally
            {
                player.socialIgnoreLight = ignoresLight;
                player.gravDir = gravity;
                player.heldProj = heldProjectile;

                spriteBatch.End();
                spriteBatch.Begin(SpriteSortMode.Deferred, null, null, null, null, null, Main.UIScaleMatrix);
            }

            return !failed;
        }
    }
}
