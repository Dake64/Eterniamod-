using System.Collections.Generic;

using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Summoner;
using Eternia.Content.Taming;

namespace Eternia.Content.Items.Weapons.Promotion
{
    // The Beast Tamer's promotion whip and its first TAMER whip (D-053 step 3): the lash heals the
    // creatures of yours it passes over (TamingRules.BeastWhipHeal) and hits foes softer than a
    // combat whip.
    // 
    // THE TAMER (D-077, 2026-12-25; the circus): the lash that passes over a creature of yours heals it, and tells it to jump:
    // it leaps at the foe you marked for LeapShare of the lash (WhipMoves.CreatureLeap), up to MostLeaps of them a lash.
    public class BeastWhip : SubclassLockedItem
    {
        public const float LeapShare = 0.3f;
        public const int MostLeaps = 2;
        public const float LeapReach = 620f;

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            base.ModifyTooltips(tooltips);
            GunSignatures.AddLines(Mod, tooltips, WhipGestures.LeftOf(Name), WhipGestures.RightOf(Name));
        }

        protected override string RequiredSubclass => "Beast Tamer";

        protected override string TexturePath =>
            "ETERNIA/Content/Items/Weapons/Promotion/BeastWhip";

        // "{0}%" in the tooltip is the heal, read from TamingRules (D-040: one place for a number).
        public override LocalizedText Tooltip =>
            base.Tooltip.WithFormatArgs(TamingRules.WhipHealPercent(Type));

        public override void SetDefaults()
        {
            Item.width = 52;
            Item.height = 52;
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
