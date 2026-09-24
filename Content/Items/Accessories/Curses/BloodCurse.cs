using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories.Curses
{
    // Pre-hardmode: the curse paid in blood. For any Mage, curse spells hit a tenth harder; once
    // you are a Cursed Mage it carries 35 worn Corruption; the price is 20 of your maximum life.
    //
    // Until 2026-09-24 it was only the worn Corruption -- which does not exist before the
    // promotion, so pre-hardmode it was 20 life for nothing -- and it could only be made from
    // Vertebrae: a Corruption world never saw one. Either evil's chunks now.
    public class BloodCurse : MageAccessory
    {
        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Orange, 20);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var cursedPlayer = player.GetModPlayer<CursedMagePlayer>();

            cursedPlayer.AccCurseDamage += 0.10f;
            cursedPlayer.BaseCorruption += 35;

            player.statLifeMax2 -= 20;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Vertebrae, 5)
                .AddIngredient(ItemID.FallenStar, 3)
                .AddTile(TileID.WorkBenches)
                .Register();

            // Corruption worlds use Rotten Chunks instead of Vertebrae.
            CreateRecipe()
                .AddIngredient(ItemID.RottenChunk, 5)
                .AddIngredient(ItemID.FallenStar, 3)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
