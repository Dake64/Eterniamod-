using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Hardmode. It lengthened the Overclock (the window over your minion cap) by 5 s; since the
    // ASCENSION replaced it (D-052, step 1) it lengthens the Ascension by a second. Step 4 makes it
    // the HERALD'S HORN (the class keeps its name, so saves keep it).
    public class OverclockGovernor : SummonerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/OverclockGovernor";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Yellow, 300);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var legion = player.GetModPlayer<AdvancedSummonerPlayer>();

            legion.AccAscensionBonusTicks += 60; // +1 s

            player.GetAttackSpeed(DamageClass.Summon) += 0.08f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<CommandersSigil>(1)
                .AddIngredient(ItemID.PapyrusScarab, 1)
                .AddIngredient(ItemID.SoulofSight, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
