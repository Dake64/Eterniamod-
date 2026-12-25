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

namespace Eternia.Content.Items.Weapons.Promotion
{
    // The promoted Archer's bow. THREE BREATHS (D-077, 2026-12-24): stand still with it drawn and three come, one after
    // another; the arrow leaves with all of them in it. A step loses the one you were on
    // (Projectiles.Ranger.BowMoves.LongbowDraw).
    public class Longbow : SubclassLockedItem, IOwnRound, IHeldWeapon
    {
        // HELD BY ITS OWN LOOK (D-069, 2026-12-17): drawn in the hand by Projectiles.Held.HeldWeapon, rocking
        // back as it looses, no flash (tools/weapons/ArcherBows.js draws it; its numbers are its frame's pixels).
        public Vector2 HeldGrip => new Vector2(24f, 34f);
        public Vector2 HeldMuzzle => new Vector2(32f, 34f);
        public float HeldKickback => 3f;
        public bool HeldFlash => false;

        // Its frames are its string (D-078): how far it is pulled.
        public int HeldFrame(Player player) => BowDraw.Frame<LongbowDraw>(player, Main.itemAnimations[Type]?.FrameCount ?? 1);

        public const int Breaths = 3;
        public const float BreathUses = 0.84f;
        public const int LastBreathArmorPen = 15;

        // What the arrow carries, by the breaths taken (none: loosed on the move).
        public static float ShareOf(int breaths) => breaths switch
        {
            0 => 0.85f,
            1 => 1f,
            2 => 2.15f,
            _ => 3.6f,
        };

        // Its own arrow (D-065); it keeps the arrow's effect: the ammo's arrow wears it.
        public int Round => ModContent.ProjectileType<LongbowArrow>();

        public bool ConvertsAmmo => false;

        protected override string RequiredSubclass => "Archer";

        protected override string TexturePath =>
            "ETERNIA/Content/Items/Weapons/Promotion/Longbow";

        public override void SetDefaults()
        {
            Item.width = 44;
            Item.height = 70;
            Item.damage = 36;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 26;
            Item.useAnimation = 26;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2.5f;
            Item.value = Item.buyPrice(gold: 2);
            Item.rare = ItemRarityID.LightRed;
            Item.channel = true;
            Item.useAmmo = AmmoID.Arrow;
            Item.shoot = ProjectileID.WoodenArrowFriendly;
            Item.shootSpeed = 8f;
            Item.autoReuse = true;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            BowDraw.Begin<LongbowDraw>(new StaffCast(player, source, position, velocity, damage, knockback), type);
            return false;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            BowSignatures.AddLines(Mod, tooltips, Name);
            base.ModifyTooltips(tooltips);
        }
    }
}
