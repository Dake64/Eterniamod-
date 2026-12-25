using System.Collections.Generic;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Items.Weapons.Promotion
{
    // THE CLAW (D-077, 2026-12-25; Doctor Octopus): the end of it is a hand. It picks up the scrap it passes over, up to MostScrap,
    // and every TearEvery-th lash that strikes tears a piece off the foe; the next lash hurls all it holds, HurlShare each
    // (WhipMoves.HurledScrap). What it picked up falls again where it hits, to be gathered.
    public class TechWhip : SubclassLockedItem
    {
        public const int MostScrap = 3;
        public const int TearEvery = 3;
        public const float HurlShare = 0.25f;

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            base.ModifyTooltips(tooltips);
            GunSignatures.AddLines(Mod, tooltips, WhipGestures.LeftOf(Name), WhipGestures.RightOf(Name));
        }

        protected override string RequiredSubclass => "Tech Summoner";

        protected override string TexturePath =>
            "ETERNIA/Content/Items/Weapons/Promotion/TechWhip";

        public override void SetDefaults()
        {
            Item.width = 52;
            Item.height = 52;
            Item.damage = 32;
            Item.DamageType = DamageClass.SummonMeleeSpeed;
            Item.useTime = 24;
            Item.useAnimation = 24;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 3f;
            Item.value = Item.buyPrice(gold: 2);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item152;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<TechWhipProjectile>();
            Item.shootSpeed = 4f;
        }
    }
}
