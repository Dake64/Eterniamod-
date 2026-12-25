using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Items.Weapons.Magic
{
    public class ApprenticeWand : ModItem, IHeldWeapon
    {
        // HELD BY ITS OWN LOOK (D-069, 2026-12-17): drawn in the hand by Projectiles.Held.HeldWeapon, it
        // thrusts as it casts and opens a rune circle at its head (tools/weapons/MageScepters.js draws it).
        public Vector2 HeldGrip => HeldStaff.Grip(Item, true);
        public Vector2 HeldMuzzle => HeldStaff.Head(Item, true);
        public bool HeldDiagonal => true;
        public float HeldKickback => -5f;
        public bool HeldFlash => false;
        public Color HeldCircle(Player player) => new Color(106, 184, 255);

        // THE STROKE (D-077, 2026-12-24): hold and draw a line in the air, let go and the spell runs along it
        // (Mage.InkStroke). A stroke takes the time of this many casts at most, and is worth them.
        public const int StrokeUses = 2;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(StrokeUses);

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            new StaffCast(player, source, position, velocity, damage, knockback).Send<InkStroke>(position, Vector2.Zero);
            return false;
        }

        public override void SetStaticDefaults()
        {
            Item.staff[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 44;
            Item.height = 44;
            Item.damage = 8;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 4;
            Item.useTime = 24;
            Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 2f;
            Item.noMelee = true;
            Item.value = Item.buyPrice(silver: 15);
            Item.rare = ItemRarityID.White;
            Item.UseSound = SoundID.Item20;
            Item.shoot = ModContent.ProjectileType<InkStroke>();
            Item.shootSpeed = 9f;
            Item.autoReuse = true;
            Item.channel = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Wood, 10)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
