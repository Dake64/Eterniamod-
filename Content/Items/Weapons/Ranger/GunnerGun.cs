using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Globals;
using Eternia.Content.Progression;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Base for every Gunslinger firearm (the class was the Gunner until 2026-10-07). Any bullet gun
    // reads the WEAK POINTS (WeakPointGlobalProjectile); these say their FAMILY -- how they read
    // them -- instead of being classified by their speed like vanilla's. Guns differ by fire rate,
    // bullets-per-shot and spread; a few carry an on-hit signature via OnBulletHit (dispatched by
    // GunnerGunGlobalProjectile).
    public abstract class GunnerGun : ModItem
    {
        protected virtual int BulletsPerShot => 1;
        protected virtual float SpreadDegrees => 0f;

        // Pistol, rifle, shotgun or suppression: by default what its speed and pellets make it.
        public virtual GunFamily Family => BulletsPerShot >= 3
            ? GunFamily.Shotgun
            : WeakPointRules.Classify(Item.useTime, false);

        protected void SetGunDefaults(
            int damage, int useTime, int rare, float shootSpeed = 14f, float knockBack = 2f)
        {
            Item.width = 40;
            Item.height = 22;
            Item.damage = damage;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = useTime;
            Item.useAnimation = useTime;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = knockBack;
            Item.rare = rare;
            Item.value = Item.sellPrice(silver: damage);
            Item.UseSound = SoundID.Item11;
            Item.autoReuse = true;
            Item.useAmmo = AmmoID.Bullet;
            Item.shoot = ProjectileID.PurificationPowder; // replaced by the ammo's projectile
            Item.shootSpeed = shootSpeed;
        }

        public override bool Shoot(
            Player player,
            EntitySource_ItemUse_WithAmmo source,
            Vector2 position,
            Vector2 velocity,
            int type,
            int damage,
            float knockback)
        {
            for (int i = 0; i < BulletsPerShot; i++)
            {
                Vector2 v = SpreadDegrees > 0f || BulletsPerShot > 1
                    ? velocity.RotatedByRandom(MathHelper.ToRadians(SpreadDegrees))
                    : velocity;

                int p = Projectile.NewProjectile(
                    source, position, v, type, damage, knockback, player.whoAmI);

                Main.projectile[p]
                    .GetGlobalProjectile<GunnerGunGlobalProjectile>().gunType = Type;
            }

            return false;
        }

        public virtual void OnBulletHit(
            Projectile bullet, NPC target, Player player, NPC.HitInfo hit, int damageDone) { }
    }
}
