using System.Collections.Generic;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Summoner;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // The Nullsteel rung of the Summoner ladder: a soul-metal cord with real reach. Ungated so any
    // Summoner subclass can use it. It swung the Training Whip's lash until 2026-12-13; it has its
    // own now, with the same numbers (D-065).
    // 
    // THROUGH A RIFT (D-077, 2026-12-25; portals): halfway along, the cord goes into a hole in the air and comes out of
    // another behind the foe nearest your cursor, up to RiftReach away: it strikes from behind, for BehindShare, and no
    // wall is in its way (NullsteelLashProjectile).
    public class NullsteelLash : ModItem
    {
        public const float RiftReach = 384f;
        public const float BehindShare = 1.25f;

        public override void ModifyTooltips(List<TooltipLine> tooltips) =>
            GunSignatures.AddLines(Mod, tooltips, WhipGestures.LeftOf(Name), WhipGestures.RightOf(Name));

        public override void SetDefaults()
        {
            Item.width = 52;
            Item.height = 52;
            Item.damage = 40;
            Item.DamageType = DamageClass.SummonMeleeSpeed;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.knockBack = 4f;
            Item.value = Item.sellPrice(gold: 6);
            Item.rare = ItemRarityID.Lime;
            Item.UseSound = SoundID.Item152;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<NullsteelLashProjectile>();
            Item.shootSpeed = 6.5f;
        }

        public override void AddRecipes() =>
            CreateRecipe().AddIngredient<ReveniteLash>(1).AddIngredient<NullsteelBar>(10).AddTile(TileID.MythrilAnvil).Register();
    }
}
