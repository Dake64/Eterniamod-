using Eternia.Content.Projectiles.Summoner;
using Eternia.Content.Taming;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Promotion
{
    // The Beast Tamer's promotion whip and its first TAMER whip (D-053 step 3): the lash heals the
    // creatures of yours it passes over (TamingRules.BeastWhipHeal) and hits foes softer than a
    // combat whip.
    public class BeastWhip : SubclassLockedItem
    {
        protected override string RequiredSubclass => "Beast Tamer";

        protected override string TexturePath =>
            "ETERNIA/Content/Items/Weapons/Promotion/BeastWhip";

        // "{0}%" in the tooltip is the heal, read from TamingRules (D-040: one place for a number).
        public override LocalizedText Tooltip =>
            base.Tooltip.WithFormatArgs(TamingRules.WhipHealPercent(Type));

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 40;
            Item.damage = 30;
            Item.DamageType = DamageClass.SummonMeleeSpeed;
            Item.useTime = 26;
            Item.useAnimation = 26;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 3f;
            Item.value = Item.buyPrice(gold: 2);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item152;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<BeastWhipProjectile>();
            Item.shootSpeed = 4f;
        }
    }
}
