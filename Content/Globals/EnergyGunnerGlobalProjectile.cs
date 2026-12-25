using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Players;

namespace Eternia.Content.Globals
{
    // Lingering Charge (an Energy node, 2026-12-05): for 3 seconds after the Discharge's ray, the
    // Energy Gunner's energy shots hit 15% harder (EnergyShooterPlayer.ModifyWeaponDamage) -- and
    // they LOOK charged: they leave the gun a quarter bigger, so the window shows on the bolt itself.
    // (Until then this file held the old tree's Plasma Conductors: critical-zone shots that pierced,
    // burned and grew. That node, Plasma Reactor, is retired with the rest of the old branch.)
    public class EnergyGunnerGlobalProjectile : GlobalProjectile
    {
        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (source is not EntitySource_ItemUse use ||
                !EnergyShooterPlayer.IsEnergyWeapon(use.Item) ||
                projectile.owner < 0 || projectile.owner >= Main.maxPlayers)
            {
                return;
            }

            if (Main.player[projectile.owner].GetModPlayer<EnergyShooterPlayer>().ChargedShots)
            {
                projectile.scale *= 1.25f;
            }
        }

        // Where a weapon's own bolt ended (D-077): a rod stays stuck there, a mark is left. On the shooter's client.
        public override void OnKill(Projectile projectile, int timeLeft)
        {
            if (projectile.owner == Main.myPlayer && projectile.friendly && projectile.ModProjectile != null)
            {
                EnergyWeapon.Of(projectile)?.OnBoltEnd(projectile, Main.player[projectile.owner]);
            }
        }
    }
}
