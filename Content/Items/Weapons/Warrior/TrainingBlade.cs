using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items;

namespace Eternia.Content.Items.Weapons.Warrior
{
    public class TrainingBlade : ModItem, IBleedWeapon
    {
        // Hidden base chance to inflict Bleed; tuned further by Bleed affinity.
        public int BleedChance => 10;

        public Color SlashColor => new Color(170, 55, 55);

        public float SlashScale => 0.9f;

        public SlashStyle Style => SlashStyle.Clean;

        // A practice slash drifts; the sword default (15) flew like a bullet in the owner's hands.
        public float SlashSpeed => 7f;

        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 40;
            Item.damage = 8;
            Item.DamageType = DamageClass.Melee;
            Item.useTime = 22;
            Item.useAnimation = 22;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 4f;
            Item.value = Item.buyPrice(silver: 15);
            Item.rare = ItemRarityID.White;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Wood, 10)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
