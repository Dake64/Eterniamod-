using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;

namespace Eternia.Content.Items.Weapons.Warrior
{
    // Early pre-hardmode bleed sword: fast and jagged. Low per-hit but the fastest
    // swing here, so it keeps bleed up better than anything at its tier.
    public class SerratedIronBlade : ModItem, IBleedWeapon
    {
        // Signature bleed chance (percent); tuned further by Bleed affinity.
        public int BleedChance => 16;

        public Color SlashColor => new Color(225, 65, 55);

        public float SlashScale => 0.8f;

        public SlashStyle Style => SlashStyle.Ripping;

        // The burst is three slashes strung out along the line (EterniaGlobalItem.Shoot); at 8
        // the saw's ragged spray stays short and readable instead of racing off screen.
        public float SlashSpeed => 8f;

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 40;
            Item.damage = 11;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 17;
            Item.useAnimation = 17;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 3f;
            Item.value = Item.buyPrice(silver: 25);
            Item.rare = ItemRarityID.White;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("IronBar", 8)
                .AddIngredient(ItemID.Wood, 5)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
