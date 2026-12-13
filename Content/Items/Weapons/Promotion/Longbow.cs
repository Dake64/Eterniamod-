using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Projectiles.Ranger.Bows;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Items.Weapons.Promotion
{
    public class Longbow : SubclassLockedItem, IOwnRound
    {
        // Its own arrow (D-065); it keeps the arrow's effect: the ammo's arrow wears it.
        public int Round => ModContent.ProjectileType<LongbowArrow>();

        public bool ConvertsAmmo => false;

        protected override string RequiredSubclass => "Archer";

        protected override string TexturePath =>
            "ETERNIA/Content/Items/Weapons/Promotion/Longbow";

        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 34;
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
