using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // The Summoner's line, 3 of 3: after Golem. All the Ring gave, and every 25 blows of your summons are sung back at once: 6% of
    // what they dealt, to every foe within 10 tiles of the last. Any subclass can wear it (ClassLines, D-095).
    public class Choirstone : SummonerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/Choirstone";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Yellow, 460);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Summon) += 0.10f;
            player.GetModPlayer<ClassLinePlayer>().Herd = 3;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            ClassLines.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<MenagerieRing>(1)
                .AddIngredient(ItemID.BeetleHusk, 6)
                .AddIngredient(ItemID.Ectoplasm, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
