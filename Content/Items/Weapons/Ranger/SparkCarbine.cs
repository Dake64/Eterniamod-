using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Early pre-Hardmode prototype. A light, fast carbine. Plain gun -- no Temperature.
    public class SparkCarbine : ModItem, IOwnRound
    {
        // Its own round (D-065): a tech prototype, it converts its ammo -- the ammo adds only its
        // damage, knockback and speed.
        public int Round => ModContent.ProjectileType<CarbineSpark>();

        public bool ConvertsAmmo => true;

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity,
            ref int type, ref int damage, ref float knockback) => type = Round;

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 18;
            Item.damage = 10;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 12;
            Item.useAnimation = 12;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 1.5f;
            Item.value = Item.sellPrice(silver: 25);
            Item.rare = ItemRarityID.Blue;
            Item.UseSound = SoundID.Item11;
            Item.autoReuse = true;
            Item.useAmmo = AmmoID.Bullet;
            Item.shoot = ProjectileID.PurificationPowder;
            Item.shootSpeed = 11f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EnergeticFragment>(8)
                .AddIngredient<DamagedCircuit>(6)
                .AddRecipeGroup("IronBar", 8)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
