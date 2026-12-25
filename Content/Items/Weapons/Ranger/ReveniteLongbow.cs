using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Ranger.BowMoves;
using Eternia.Content.Projectiles.Ranger.Bows;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // The Revenite rung of the Ranger ladder. Open to any Ranger (no subclass gate) -- it is an
    // early-game bow, so it must be usable before the Wall of Flesh decides who you become.
    //
    // THE STAKE (D-077, 2026-12-24): drawn as far as your arms go, what leaves is a stake: it takes a light foe with
    // it and nails it to the wall (Projectiles.Ranger.BowMoves.CarryingStake).
    public class ReveniteLongbow : ModItem, IOwnRound, IHeldWeapon
    {
        // HELD BY ITS OWN LOOK (D-069, 2026-12-17): drawn in the hand by Projectiles.Held.HeldWeapon, rocking
        // back as it looses, no flash (tools/weapons/ArcherBows.js draws it; its numbers are its frame's pixels).
        public Vector2 HeldGrip => new Vector2(28f, 30f);
        public Vector2 HeldMuzzle => new Vector2(36f, 30f);
        public float HeldKickback => 3f;
        public bool HeldFlash => false;

        // Its frames are its string (D-078): how far it is pulled.
        public int HeldFrame(Player player) => BowDraw.Frame<ReveniteDraw>(player, Main.itemAnimations[Type]?.FrameCount ?? 1);

        public const float DrawUses = 2.2f;
        public const float StakeShare = 2.3f;
        public const float StakeSpeed = 21f;
        public const float DriveShare = 0.9f;
        public const int DriveDelay = 14;
        public const int PinTicks = 90;

        // Its own arrow (D-065); it keeps the arrow's effect: the ammo's arrow wears it.
        public int Round => ModContent.ProjectileType<ReveniteArrow>();

        public bool ConvertsAmmo => false;

        public override void SetDefaults()
        {
            Item.width = 50;
            Item.height = 62;
            Item.damage = 19;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 22;
            Item.useAnimation = 22;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2.5f;
            Item.value = Item.sellPrice(silver: 90);
            Item.rare = ItemRarityID.Green;
            Item.channel = true;
            Item.autoReuse = true;
            Item.crit = 6;
            Item.useAmmo = AmmoID.Arrow;
            Item.shoot = ProjectileID.WoodenArrowFriendly;
            Item.shootSpeed = 9.5f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            BowDraw.Begin<ReveniteDraw>(new StaffCast(player, source, position, velocity, damage, knockback), type);
            return false;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips) => BowSignatures.AddLines(Mod, tooltips, Name);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<ReveniteBar>(13)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
