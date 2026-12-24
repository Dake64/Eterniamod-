using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Projectiles.Ranger.Bows;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Promotion
{
    public class Longbow : SubclassLockedItem, IOwnRound, IHeldWeapon
    {
        // HELD BY ITS OWN LOOK (D-069, 2026-12-17): drawn in the hand by Projectiles.Held.HeldWeapon, rocking
        // back as it looses, no flash (tools/weapons/RangerBows.js draws it; its numbers are its frame's pixels).
        public Vector2 HeldGrip => new Vector2(12f, 24f);
        public Vector2 HeldMuzzle => new Vector2(18f, 24f);
        public float HeldKickback => 3f;
        public bool HeldFlash => false;

        // Its own arrow (D-065); it keeps the arrow's effect: the ammo's arrow wears it.
        public int Round => ModContent.ProjectileType<LongbowArrow>();

        public bool ConvertsAmmo => false;

        protected override string RequiredSubclass => "Archer";

        protected override string TexturePath =>
            "ETERNIA/Content/Items/Weapons/Promotion/Longbow";

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 48;
            Item.damage = 36;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 26;
            Item.useAnimation = 26;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2.5f;
            Item.value = Item.buyPrice(gold: 2);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item5;
            Item.useAmmo = AmmoID.Arrow;
            Item.shoot = ProjectileID.WoodenArrowFriendly;
            Item.shootSpeed = 8f;
            Item.autoReuse = true;
        }
    }
}
