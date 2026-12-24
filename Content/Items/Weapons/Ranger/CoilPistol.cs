using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Pre-Hardmode prototype. A plain gun -- no Temperature (it is not an IEnergyWeapon).
    // A cheap first tech weapon that teaches the Energy Gunner's firing rhythm.
    public class CoilPistol : ModItem, IOwnRound, IHeldWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/LabGuns.js.
        public Vector2 HeldGrip => new Vector2(11f, 17f);

        public Vector2 HeldMuzzle => new Vector2(42f, 9f);

        public float HeldRecoil => 0.2f;

        public float HeldKickback => 3.0f;

        // Its own round (D-065): a tech prototype, it converts its ammo -- the ammo adds only its
        // damage, knockback and speed.
        public int Round => ModContent.ProjectileType<CoilSlug>();

        public bool ConvertsAmmo => true;

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity,
            ref int type, ref int damage, ref float knockback) => type = Round;

        public override void SetDefaults()
        {
            Item.width = 42;
            Item.height = 26;
            Item.damage = 13;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 18;
            Item.useAnimation = 18;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.value = Item.sellPrice(silver: 30);
            Item.rare = ItemRarityID.Blue;
            Item.UseSound = SoundID.Item11;
            Item.autoReuse = true;
            Item.useAmmo = AmmoID.Bullet;
            Item.shoot = ProjectileID.PurificationPowder; // replaced by ammo
            Item.shootSpeed = 10f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EnergeticFragment>(8)
                .AddIngredient<DamagedCircuit>(5)
                .AddRecipeGroup("IronBar", 10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
