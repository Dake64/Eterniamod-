using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.GunMoves;

namespace Eternia.Content.Projectiles.Ranger.EnergyMoves
{
    // WHAT AN ENERGY WEAPON DOES BESIDES ITS BOLTS (D-077, 2026-12-25): a line that burns the floor, a sabre, a small
    // sun... A GunSpell -- a Ranged hit of the shooter's, no element, no shot -- that knows where the weapon in
    // the hand has its muzzle. ai[0], ai[1] and ai[2] mean whatever each one says.
    public abstract class EnergyMove : GunSpell
    {
        protected Vector2 Muzzle(Vector2 aim) => MuzzleOf(Owner, aim);

        // A foe's shot small enough to be swallowed, erased, thrown back: it flies (a boss's ray does not), and it
        // is no bigger than a man.
        public static bool Loose(Projectile p) => p.active && p.hostile && p.damage > 0 && p.width <= 60 && p.height <= 60 && p.velocity.LengthSquared() > 1.5f;

        // How far a ray goes from here before a wall.
        public static float Clear(Vector2 from, Vector2 way, float most)
        {
            for (float far = 0f; far < most; far += 8f)
            {
                Point tile = (from + way * far).ToTileCoordinates();

                if (WorldGen.InWorld(tile.X, tile.Y, 2) && WorldGen.SolidTile(tile.X, tile.Y))
                {
                    return far;
                }
            }

            return most;
        }

        public static Vector2 MuzzleOf(Player player, Vector2 aim) => player.HeldItem?.ModItem is EnergyWeapon gun
            ? gun.MuzzleAt(player, aim)
            : player.RotatedRelativePoint(player.MountedCenter) + aim * 36f;
    }
}
