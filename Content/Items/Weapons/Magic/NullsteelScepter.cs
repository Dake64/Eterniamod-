using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Projectiles;

namespace Eternia.Content.Items.Weapons.Magic
{
    // The Nullsteel rung of the Mage ladder: dense soul-metal that conducts a heavy bolt.
    public class NullsteelScepter : ModItem, IHeldWeapon
    {
        // HELD BY ITS OWN LOOK (D-069, 2026-12-17): drawn in the hand by Projectiles.Held.HeldWeapon, it
        // thrusts as it casts and opens a rune circle at its head (tools/weapons/MageScepters.js draws it).
        // (held level like a gun: the hand on its dark hilt, the surge from its void)
        public Vector2 HeldGrip => new Vector2(12f, 13f);
        public Vector2 HeldMuzzle => new Vector2(43f, 13f);
        public float HeldKickback => -4f;
        public bool HeldFlash => false;
        public Color HeldCircle(Player player) => new Color(155, 67, 239);

        public override void SetDefaults()
        {
            Item.width = 52;
            Item.height = 26;
            Item.damage = 44;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 8;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 3f;
            Item.value = Item.sellPrice(gold: 6);
            Item.rare = ItemRarityID.Lime;
            Item.UseSound = SoundID.Item20;
            Item.autoReuse = true;
            Item.crit = 8;
            Item.shoot = ModContent.ProjectileType<NullsteelSurge>(); // its own void surge (D-065)
            Item.shootSpeed = 11f;
        }

        public override void AddRecipes() =>
            CreateRecipe().AddIngredient<NullsteelBar>(13).AddTile(TileID.MythrilAnvil).Register();
    }
}
