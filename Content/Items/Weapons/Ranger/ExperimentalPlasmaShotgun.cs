using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Pre-Hardmode prototype. Fires a spread of bullets in one blast. Plain gun -- no
    // Temperature. The strongest, latest prototype before the Wall of Flesh.
    public class ExperimentalPlasmaShotgun : ModItem, IOwnRound, IHeldWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/LabGuns.js.
        public Vector2 HeldGrip => new Vector2(17f, 19f);

        public Vector2 HeldMuzzle => new Vector2(58f, 13f);

        public float HeldRecoil => 0.35f;

        public float HeldKickback => 7.0f;

        public bool HeldTwoHanded => true;

        // Its own round (D-065): a tech prototype, it converts its ammo -- the ammo adds only its
        // damage, knockback and speed.
        public int Round => ModContent.ProjectileType<PlasmaSpatter>();

        public bool ConvertsAmmo => true;

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity,
            ref int type, ref int damage, ref float knockback) => type = Round;

        private const int Pellets = 5;

        public override void SetDefaults()
        {
            Item.width = 58;
            Item.height = 28;
            Item.damage = 10;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 34;
            Item.useAnimation = 34;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 5f;
            Item.value = Item.sellPrice(silver: 80);
            Item.rare = ItemRarityID.Orange;
            Item.UseSound = SoundID.Item36;
            Item.autoReuse = true;
            Item.useAmmo = AmmoID.Bullet;
            Item.shoot = ProjectileID.PurificationPowder;
            Item.shootSpeed = 12f;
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
            for (int i = 0; i < Pellets; i++)
            {
                Vector2 spread = velocity.RotatedByRandom(MathHelper.ToRadians(14));
                spread *= 1f - Main.rand.NextFloat(0.15f);

                Projectile.NewProjectile(
                    source, position, spread, type, damage, knockback, player.whoAmI);
            }

            return false;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EnergeticFragment>(15)
                .AddIngredient<PlasmaCore>(6)
                .AddIngredient<EnergyCrystal>(10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
