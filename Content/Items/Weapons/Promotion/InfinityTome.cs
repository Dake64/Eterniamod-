using Eternia.Content.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Promotion
{
    public class InfinityTome : SubclassLockedItem
    {
        protected override string RequiredSubclass => "Infinity Mage";

        // Its own book (the lemniscate on blue, tools/gen_items.ps1); it borrowed the Cursed
        // Apprentice Tome's art until the Infinity Mage pass (2026-09-23).
        protected override string TexturePath =>
            "ETERNIA/Content/Items/Weapons/Promotion/InfinityTome";

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.damage = 31;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 4;
            Item.useTime = 18;
            Item.useAnimation = 18;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.value = Item.buyPrice(gold: 2);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item20;
            Item.shoot = ModContent.ProjectileType<FireBoltProjectile>();
            Item.shootSpeed = 10f;
            Item.autoReuse = true;
        }
    }
}
