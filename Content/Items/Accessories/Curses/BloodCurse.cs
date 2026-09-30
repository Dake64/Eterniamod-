using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories.Curses
{
    // The curse paid in blood, made before the Wall. Since 2026-09-30 a curse accessory is
    // Corruption and a curse, nothing else: 45 worn Corruption, for 20 of your maximum life. Both
    // bind a Cursed Mage alone (CursedMagePlayer.ApplyCurses), so before the promotion it does
    // nothing, good or bad. (It was 35 worn Corruption, and curse spells a tenth harder for any
    // Mage.) Either evil's chunks make it (it took only Vertebrae until 2026-09-24).
    public class BloodCurse : MageAccessory
    {
        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Orange, 20);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var cursedPlayer = player.GetModPlayer<CursedMagePlayer>();

            cursedPlayer.BaseCorruption += 45;
            cursedPlayer.CurseLife += 20;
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
