using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // The Summoner's line, 1 of 3: before the Wall of Flesh. What your whip strikes takes 5% more from your summons for 4 s.
    // Any subclass can wear it (ClassLines, D-095).
    public class ShepherdsBell : SummonerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/ShepherdsBell";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Orange, 60);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Summon) += 0.05f;
            player.GetModPlayer<ClassLinePlayer>().Herd = 1;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            ClassLines.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaGold", 6)
                .AddIngredient(ItemID.Leather, 4)
                .AddIngredient<ReveniteBar>(6)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
