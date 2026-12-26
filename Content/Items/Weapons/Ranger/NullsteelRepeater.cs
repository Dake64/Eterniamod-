using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.Bows;
using Eternia.Content.Projectiles.Ranger.GunMoves;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // The Nullsteel rung of the Ranger ladder: a fast soul-metal repeater.
    //
    // THE CABLE (D-077, 2026-12-24): the right button shoots a bolt with a line on it (GunMoves.CableBolt). A wall: it
    // takes you there. A light foe: it brings it. A heavy one: it takes you to it, boots first.
    public class NullsteelRepeater : ModItem, IOwnRound, IHeldWeapon
    {
        // HELD BY ITS OWN LOOK (D-069, 2026-12-17): drawn in the hand by Projectiles.Held.HeldWeapon, in both hands, rocking
        // back as it looses, no flash (tools/weapons/RangerBows.js draws it; its numbers are its frame's pixels).
        public Vector2 HeldGrip => new Vector2(21f, 27f);
        public Vector2 HeldMuzzle => new Vector2(66f, 19f);
        public float HeldKickback => 4f;
        public bool HeldFlash => false;
        public float HeldRecoil => 0.12f;
        public bool HeldTwoHanded => true;

        public const float CableShare = 0.6f;
        public const float CableReach = 416f;
        public const int PullTicks = 45;
        public const float PullSpeed = 15f;
        public const float KickShare = 2.2f;
        public const int KickSafe = 24;
        public const int CableRest = 40;

        private uint rested;

        private static bool CableOut(Player player) => StaffSpell.Find<CableBolt>(player) != null;

        // Its frames are its string (D-078): let go, drawn halfway, a bolt in the groove; and the cable out.
        public int HeldFrame(Player player) => CableOut(player) ? 3 : player.itemAnimation <= 0 ? 2 : System.Math.Clamp(3 * (player.itemAnimationMax - player.itemAnimation) / System.Math.Max(1, player.itemAnimationMax), 0, 2);

        public override void SetStaticDefaults() => ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;

        public override bool AltFunctionUse(Player player) => !CableOut(player) && Main.GameUpdateCount >= rested;

        public override bool CanConsumeAmmo(Item ammo, Player player) => player.altFunctionUse != 2;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse != 2)
            {
                return true;
            }

            rested = Main.GameUpdateCount + CableRest;
            var cast = new StaffCast(player, source, position, velocity, damage, knockback);
            cast.Cast<CableBolt>(cast.Head(30f), cast.Aim * 22f, CableShare);
            return false;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips) => GunSignatures.AddLines(Mod, tooltips, Name);

        // Its own arrow (D-065); it keeps the arrow's effect: the ammo's arrow wears it.
        public int Round => ModContent.ProjectileType<NullsteelBolt>();

        public bool ConvertsAmmo => false;

        public override void SetDefaults()
        {
            Item.width = 68;
            Item.height = 42;
            Item.damage = 46;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 18;
            Item.useAnimation = 18;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2.5f;
            Item.value = Item.sellPrice(gold: 6);
            Item.rare = ItemRarityID.Lime;
            Item.UseSound = SoundID.Item5;
            Item.autoReuse = true;
            Item.crit = 8;
            Item.useAmmo = AmmoID.Arrow;
            Item.shoot = ProjectileID.WoodenArrowFriendly;
            Item.shootSpeed = 11f;
        }

        public override void AddRecipes() =>
            CreateRecipe().AddIngredient<ReveniteLongbow>(1).AddIngredient<NullsteelBar>(10).AddTile(TileID.MythrilAnvil).Register();
    }
}
