using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Pre-Hardmode: the root of the Advanced Summoner's family (HostFamily, D-052). Command fills
    // 30% faster -- the Ascension comes around sooner -- and +5% summon damage for any Summoner.
    // Every piece of the family carries this share once.
    public class CommandersSigil : SummonerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/CommandersSigil";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Green, 60);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var host = player.GetModPlayer<AdvancedSummonerPlayer>();

            // The sigil's own
            host.AccCommandRateMult *= 1.30f;
            player.GetDamage(DamageClass.Summon) += 0.05f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            HostFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Shackle, 1)
                .AddIngredient(ItemID.Bone, 25)
                .AddRecipeGroup("EterniaSilver", 8)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
