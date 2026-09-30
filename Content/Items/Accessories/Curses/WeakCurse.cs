using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories.Curses
{
    // The safer curse, made before the Wall. Since 2026-09-30 a curse accessory is Corruption and
    // a curse, nothing else (the owner: "los accesorios te daran corrupcion, solo que aparte de
    // corrupcion te daran efectos negativos"): 20 worn Corruption, for two points of defense. Both
    // bind a Cursed Mage alone (CursedMagePlayer.ApplyCurses), so before the promotion it does
    // nothing, good or bad. (It was 10 worn Corruption, and curse spells a Cursed Energy cheaper
    // for any Mage.) Either evil's chunks make it (it took only Rotten Chunks until 2026-09-24).
    public class WeakCurse : MageAccessory
    {
        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Blue, 10);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var cursedPlayer = player.GetModPlayer<CursedMagePlayer>();

            cursedPlayer.BaseCorruption += 20;
            cursedPlayer.CurseDefense += 2;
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
