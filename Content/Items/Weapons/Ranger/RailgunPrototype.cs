using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Late pre-Hardmode prototype. Slow, brutal precision shots at very high velocity -- the
    // strongest prototype, right before the Wall of Flesh. Plain gun -- no Temperature.
    public class RailgunPrototype : ModItem, IOwnRound
    {
        // Its own round (D-065): a tech prototype, it converts its ammo -- the ammo adds only its
        // damage, knockback and speed.
        public int Round => ModContent.ProjectileType<ProtoSlug>();

        public bool ConvertsAmmo => true;

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity,
            ref int type, ref int damage, ref float knockback) => type = Round;

        public override void SetDefaults()
        {
            Item.width = 54;
            Item.height = 20;
            Item.damage = 55;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 42;
            Item.useAnimation = 42;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 7f;
            Item.value = Item.sellPrice(gold: 1);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item41;
            Item.autoReuse = true;
            Item.useAmmo = AmmoID.Bullet;
            Item.shoot = ProjectileID.PurificationPowder;
            Item.shootSpeed = 20f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<PlasmaCore>(8)
                .AddIngredient<EnergyCrystal>(12)
                .AddIngredient<DamagedCircuit>(12)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
