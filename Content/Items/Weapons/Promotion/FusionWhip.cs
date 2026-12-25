using System.Collections.Generic;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Items.Weapons.Promotion
{
    // THE DANCE (D-077, 2026-12-25; Dragon Ball): for MarkTicks after the lash strikes a foe, two of your summons that hit it
    // within TogetherTicks of each other become one for a moment and strike it together, DanceShare of the lash, once every
    // DanceEvery ticks at most (WhipMovePlayer, WhipMoves.FusionTwins).
    public class FusionWhip : SubclassLockedItem
    {
        public const int MarkTicks = 180;
        public const int TogetherTicks = 20;
        public const int DanceEvery = 30;
        public const float DanceShare = 0.6f;

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            base.ModifyTooltips(tooltips);
            GunSignatures.AddLines(Mod, tooltips, WhipGestures.LeftOf(Name), WhipGestures.RightOf(Name));
        }

        protected override string RequiredSubclass => "Advanced Summoner";

        protected override string TexturePath =>
            "ETERNIA/Content/Items/Weapons/Promotion/FusionWhip";

        public override void SetDefaults()
        {
            Item.width = 52;
            Item.height = 52;
            Item.damage = 26;
            Item.DamageType = DamageClass.SummonMeleeSpeed;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 2f;
            Item.value = Item.buyPrice(gold: 2);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item152;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<FusionWhipProjectile>();
            Item.shootSpeed = 4f;
        }
    }
}
