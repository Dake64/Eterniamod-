using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Projectiles;

namespace Eternia.Content.Items.Weapons.Magic
{
    // The Revenite rung of the Mage ladder. Open to any Mage (no subclass gate) -- an early-game
    // scepter has to work before the Wall of Flesh decides who you become.
    public class ReveniteScepter : ModItem, IHeldWeapon
    {
        // HELD BY ITS OWN LOOK (D-069, 2026-12-17): drawn in the hand by Projectiles.Held.HeldWeapon, it
        // thrusts as it casts and opens a rune circle at its head (tools/weapons/MageScepters.js draws it).
        // (held level like a gun: the hand on its wrapped grip, the bolt from its red crystal)
        public Vector2 HeldGrip => new Vector2(12f, 12f);
        public Vector2 HeldMuzzle => new Vector2(41f, 11f);
        public float HeldKickback => -4f;
        public bool HeldFlash => false;
        public Color HeldCircle(Player player) => new Color(224, 64, 90);

        public override void SetDefaults()
        {
            Item.width = 48;
            Item.height = 22;
            Item.damage = 17;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 6;
            Item.useTime = 21;
            Item.useAnimation = 21;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 3f;
            Item.value = Item.sellPrice(silver: 90);
            Item.rare = ItemRarityID.Green;
            Item.UseSound = SoundID.Item20;
            Item.autoReuse = true;
            Item.crit = 6;
            Item.shoot = ModContent.ProjectileType<LightningBoltProjectile>();
            Item.shootSpeed = 10f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<ReveniteBar>(13)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
