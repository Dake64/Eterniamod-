using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;

namespace Eternia.Content.Globals
{
    // Carries which Gunslinger gun fired a bullet (and whether it was the gun's special round), then
    // dispatches its on-hit signature back to the gun (burn, frost, the thunder round...). Keeps each
    // gun's effect in its own file.
    public class GunnerGunGlobalProjectile : GlobalProjectile
    {
        public override bool InstancePerEntity => true;

        public int gunType = -1;

        // The gun's special round (GunnerGun.SpecialFor): the Storm Minigun's thunder, the Singularity's collapse.
        public bool Special;

        public override void ModifyHitNPC(Projectile projectile, NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Gun(projectile, out GunnerGun gun, out Player player))
            {
                gun.ModifyBulletHit(projectile, target, player, ref modifiers);
            }
        }

        public override void OnHitNPC(
            Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Gun(projectile, out GunnerGun gun, out Player player))
            {
                gun.OnBulletHit(projectile, target, player, hit, damageDone);
            }
        }

        private bool Gun(Projectile projectile, out GunnerGun gun, out Player player)
        {
            gun = null;
            player = null;

            if (gunType < 0 ||
                projectile.owner < 0 || projectile.owner >= Main.maxPlayers)
            {
                return false;
            }

            player = Main.player[projectile.owner];

            if (player == null || !player.active)
            {
                return false;
            }

            gun = ModContent.GetModItem(gunType) as GunnerGun;
            return gun != null;
        }
    }
}
