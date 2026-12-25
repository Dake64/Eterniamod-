using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Systems;

namespace Eternia.Content.Projectiles.Ranger.GunMoves
{
    // WHAT A GUN DOES BESIDES ITS BULLETS (D-077, 2026-12-24): a viper, a wall of ice, a ghost that shoots when you
    // do... A StaffSpell with no element that strikes as a Ranged hit of the shooter's. It is no shot: the
    // weak points do not read it and Dead Eye's call is not spent on it (WeakPointGlobalProjectile.OnSpawn).
    // ai[0], ai[1] and ai[2] mean whatever each one says.
    public abstract class GunSpell : StaffSpell
    {
        protected override bool HasElement => false;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.Ranged;
        }

        protected Vector2 Shoulder => Owner.RotatedRelativePoint(Owner.MountedCenter);

        protected GunMovePlayer Moves => Owner.GetModPlayer<GunMovePlayer>();

        // Another spell out of this one, a share of its blow, with its own three numbers. On the shooter's client.
        protected Projectile Send<T>(Vector2 at, Vector2 velocity, float share, float first = 0f, float state = 0f, float third = 0f) where T : ModProjectile
        {
            int made = Projectile.NewProjectile(Projectile.GetSource_FromThis(), at, velocity, ModContent.ProjectileType<T>(),
                System.Math.Max(1, (int)(Projectile.damage * share + 0.5f)), Projectile.knockBack, Projectile.owner, first, state, third);
            return made >= 0 && made < Main.maxProjectiles ? Main.projectile[made] : null;
        }

        // A gun, drawn as a move turns it: held by a point of its frame (texture pixels), the barrel along
        // turn, upside down when it points left. shown: which of its frames.
        protected static void DrawGun(Item item, Vector2 at, float turn, Vector2 held, Color light, int shown = 0, float scale = 1f, bool? flipped = null)
        {
            if (Main.dedServ || item == null || item.IsAir)
            {
                return;
            }

            bool flip = flipped ?? System.Math.Cos(turn) < 0.0;
            Vector2 origin = flip ? new Vector2(held.X, item.height - held.Y) : held;
            WeaponGlow.Draw(item, at - Main.screenPosition, light, turn, origin, scale, flip ? SpriteEffects.FlipVertically : SpriteEffects.None, shown);
        }
    }
}
