using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Projectiles.Ranger.Bows;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{
    public class TrainingBow : ModItem, IOwnRound, IHeldWeapon
    {
        // HELD BY ITS OWN LOOK (D-069, 2026-12-17): drawn in the hand by Projectiles.Held.HeldWeapon, rocking
        // back as it looses, no flash (tools/weapons/RangerBows.js draws it; its numbers are its frame's pixels).
        public Vector2 HeldGrip => new Vector2(18f, 22f);
        public Vector2 HeldMuzzle => new Vector2(22f, 22f);
        public float HeldKickback => 3f;
        public bool HeldFlash => false;

        // Its own arrow (D-065); it keeps the arrow's effect: the ammo's arrow wears it.
        public int Round => ModContent.ProjectileType<TrainingArrow>();

        public bool ConvertsAmmo => false;

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 44;
            Item.damage = 9;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 27;
            Item.useAnimation = 27;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.value = Item.buyPrice(silver: 15);
            Item.rare = ItemRarityID.White;
            Item.UseSound = SoundID.Item5;
            Item.autoReuse = true;
            Item.useAmmo = AmmoID.Arrow;
            Item.shoot = ProjectileID.WoodenArrowFriendly;
            Item.shootSpeed = 7f;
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
