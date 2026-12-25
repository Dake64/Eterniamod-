using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.BowMoves;
using Eternia.Content.Projectiles.Ranger.Bows;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // The first bow. THE CLICK (D-077, 2026-12-24): it is held drawn. Let go at once and the arrow is quick and light;
    // wait for the string to click, let go right then, and it is the hardest it has; past that your arm
    // tires and it goes by itself (Projectiles.Ranger.BowMoves.TrainingDraw).
    public class TrainingBow : ModItem, IOwnRound, IHeldWeapon
    {
        // HELD BY ITS OWN LOOK (D-069, 2026-12-17): drawn in the hand by Projectiles.Held.HeldWeapon, rocking
        // back as it looses, no flash (tools/weapons/ArcherBows.js draws it; its numbers are its frame's pixels).
        public Vector2 HeldGrip => new Vector2(26f, 26f);
        public Vector2 HeldMuzzle => new Vector2(34f, 26f);
        public float HeldKickback => 3f;
        public bool HeldFlash => false;

        // Its frames are its string (D-078): how far it is pulled.
        public int HeldFrame(Player player) => BowDraw.Frame<TrainingDraw>(player, Main.itemAnimations[Type]?.FrameCount ?? 1);

        public const float ClickUses = 0.8f;
        public const int ClickWindow = 10;
        public const float ClickShare = 1.35f;
        public const float EarlyShare = 0.2f;
        public const float EarlyGrowth = 0.5f;

        // Its own arrow (D-065); it keeps the arrow's effect: the ammo's arrow wears it.
        public int Round => ModContent.ProjectileType<TrainingArrow>();

        public bool ConvertsAmmo => false;

        public override void SetDefaults()
        {
            Item.width = 44;
            Item.height = 54;
            Item.damage = 9;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 27;
            Item.useAnimation = 27;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.value = Item.buyPrice(silver: 15);
            Item.rare = ItemRarityID.White;
            Item.channel = true;
            Item.autoReuse = true;
            Item.useAmmo = AmmoID.Arrow;
            Item.shoot = ProjectileID.WoodenArrowFriendly;
            Item.shootSpeed = 7f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            BowDraw.Begin<TrainingDraw>(new StaffCast(player, source, position, velocity, damage, knockback), type);
            return false;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips) => BowSignatures.AddLines(Mod, tooltips, Name);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Wood, 10)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
