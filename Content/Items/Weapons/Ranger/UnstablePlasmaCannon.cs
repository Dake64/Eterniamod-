using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Late pre-Hardmode prototype. A heavy plasma cannon: slow, hard-hitting, big knockback.
    // Plain gun -- no Temperature.
    public class UnstablePlasmaCannon : ModItem, IOwnRound
    {
        // Its own round (D-065): a tech prototype, it converts its ammo -- the ammo adds only its
        // damage, knockback and speed.
        public int Round => ModContent.ProjectileType<UnstableOrb>();

        public bool ConvertsAmmo => true;

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity,
            ref int type, ref int damage, ref float knockback) => type = Round;

        public override void SetDefaults()
        {
            Item.width = 52;
            Item.height = 24;
            Item.damage = 34;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 32;
            Item.useAnimation = 32;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 6f;
            Item.value = Item.sellPrice(silver: 95);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item36;
            Item.autoReuse = true;
            Item.useAmmo = AmmoID.Bullet;
            Item.shoot = ProjectileID.PurificationPowder;
            Item.shootSpeed = 12f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EnergyCrystal>(12)
                .AddIngredient<PlasmaCore>(6)
                .AddIngredient<DamagedCircuit>(10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
