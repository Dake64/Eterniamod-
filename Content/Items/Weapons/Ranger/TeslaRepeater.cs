using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Mid pre-Hardmode prototype. A rapid-fire repeater. Plain gun -- no Temperature.
    public class TeslaRepeater : ModItem, IOwnRound, IHeldWeapon
    {
        // Held (D-069): its grip and muzzle on frame 0, from tools/weapons/LabGuns.js.
        public Vector2 HeldGrip => new Vector2(15f, 21f);

        public Vector2 HeldMuzzle => new Vector2(54f, 15f);

        public float HeldRecoil => 0.15f;

        public float HeldKickback => 3.0f;

        // Its own round (D-065): a tech prototype, it converts its ammo -- the ammo adds only its
        // damage, knockback and speed.
        public int Round => ModContent.ProjectileType<TeslaBead>();

        public bool ConvertsAmmo => true;

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity,
            ref int type, ref int damage, ref float knockback) => type = Round;

        public override void SetDefaults()
        {
            Item.width = 54;
            Item.height = 28;
            Item.damage = 14;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 10;
            Item.useAnimation = 10;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.value = Item.sellPrice(silver: 55);
            Item.rare = ItemRarityID.Green;
            Item.UseSound = SoundID.Item11;
            Item.autoReuse = true;
            Item.useAmmo = AmmoID.Bullet;
            Item.shoot = ProjectileID.PurificationPowder;
            Item.shootSpeed = 12f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EnergeticFragment>(12)
                .AddIngredient<DamagedCircuit>(8)
                .AddIngredient<EnergyCrystal>(4)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
