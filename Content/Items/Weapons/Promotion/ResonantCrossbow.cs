using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Promotion
{
    public class ResonantCrossbow : SubclassLockedItem, IHeldWeapon
    {
        // HELD BY ITS OWN LOOK (D-069, 2026-12-17): drawn in the hand by Projectiles.Held.HeldWeapon, in both hands, rocking
        // back as it looses, no flash (tools/weapons/RangerBows.js draws it; its numbers are its frame's pixels).
        public Vector2 HeldGrip => new Vector2(24f, 22f);
        public Vector2 HeldMuzzle => new Vector2(58f, 14f);
        public float HeldKickback => 4f;
        public bool HeldFlash => false;
        public float HeldRecoil => 0.12f;
        public bool HeldTwoHanded => true;

        protected override string RequiredSubclass => "Virtuoso";

        protected override string TexturePath =>
            "ETERNIA/Content/Items/Weapons/Promotion/ResonantCrossbow";

        public override void SetDefaults()
        {
            Item.width = 62;
            Item.height = 32;
            Item.damage = 34;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 24;
            Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.value = Item.buyPrice(gold: 2);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item5;
            Item.useAmmo = AmmoID.Arrow;
            Item.shoot = ProjectileID.WoodenArrowFriendly;
            Item.shootSpeed = 7.5f;
            Item.autoReuse = true;
        }
    }
}
