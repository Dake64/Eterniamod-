using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories.Curses
{
    // Pre-hardmode: the safer curse, for learning the Cursed Mage's rhythm. For any Mage, every
    // curse spell costs a Cursed Energy less (never under one); once you are a Cursed Mage it
    // carries 10 worn Corruption; the curse's price is two points of defense.
    //
    // Until 2026-09-24 it was only the worn Corruption -- which does not exist before the
    // promotion, so pre-hardmode it was two points of defense for nothing -- and it could only
    // be made from Rotten Chunks: a Crimson world never saw one. Either evil's chunks now.
    public class WeakCurse : MageAccessory
    {
        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Blue, 10);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var cursedPlayer = player.GetModPlayer<CursedMagePlayer>();

            cursedPlayer.AccEnergyDiscount += 1;
            cursedPlayer.BaseCorruption += 10;

            player.statDefense -= 2;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.RottenChunk, 5)
                .AddIngredient(ItemID.FallenStar, 1)
                .AddTile(TileID.WorkBenches)
                .Register();

            // Crimson worlds use Vertebrae instead of Rotten Chunks.
            CreateRecipe()
                .AddIngredient(ItemID.Vertebrae, 5)
                .AddIngredient(ItemID.FallenStar, 1)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
