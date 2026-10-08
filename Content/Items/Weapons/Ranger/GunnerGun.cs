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

        // --- THE SIGNATURES (2026-10-07, the Gunslinger pass): every gun has one of its own -----
        // The shots this gun has fired (the signatures that count shots read it).
        protected int shotCount;

        // The pellets of this shot (the Autoloader's every third blast carries two more).
        protected virtual int PelletsFor(int shot) => BulletsPerShot;

        // This shot's damage multiplier (the Scrap Pistol's heavy round).
        protected virtual float DamageFor(int shot) => 1f;

        // Does this shot carry the gun's special round (the Storm Minigun's thunder, the
        // Singularity's collapse)? Its bullets are tagged, and the hit hooks read the tag.
        protected virtual bool SpecialFor(int shot) => false;

        // A bullet as it leaves the barrel (the Twin Vortex's pierce, the Spectral Shredder's phase).
        protected virtual void ModifyBullet(Projectile bullet) { }

        // Before a bullet's hit lands (the Chatterbox's point blank, the thunder round).
        public virtual void ModifyBulletHit(Projectile bullet, NPC target, Player player, ref NPC.HitModifiers modifiers) { }

        // A Gunslinger's bullet of this gun did a weak point's verb (the owner's client).
        public virtual void OnWeakPoint(Player player, NPC target, WeakVerb verb) { }

        // The weak points look this much bigger to this gun's bullets (the Mythril Ripper's sight).
        public virtual float SpotRadiusBonus => 0f;

        public override bool Shoot(
            Player player,
            EntitySource_ItemUse_WithAmmo source,
            Vector2 position,
            Vector2 velocity,
            int type,
            int damage,
            float knockback)
        {
            shotCount++;

            int pellets = PelletsFor(shotCount);
            int shotDamage = (int)System.Math.Round(damage * DamageFor(shotCount));
            bool special = SpecialFor(shotCount);

            for (int i = 0; i < pellets; i++)
            {
                Vector2 v = SpreadDegrees > 0f || pellets > 1
                    ? velocity.RotatedByRandom(MathHelper.ToRadians(SpreadDegrees))
                    : velocity;

                int p = Projectile.NewProjectile(
                    source, position, v, type, shotDamage, knockback, player.whoAmI);

                if (p < 0 || p >= Main.maxProjectiles)
                {
                    continue;
                }

                var tag = Main.projectile[p].GetGlobalProjectile<GunnerGunGlobalProjectile>();
                tag.gunType = Type;
                tag.Special = special;

                ModifyBullet(Main.projectile[p]);
            }

            return false;
        }

        public virtual void OnBulletHit(
            Projectile bullet, NPC target, Player player, NPC.HitInfo hit, int damageDone) { }

        // Is this bullet one of this gun's special rounds?
        protected static bool IsSpecial(Projectile bullet) =>
            bullet.GetGlobalProjectile<GunnerGunGlobalProjectile>().Special;
    }
}
