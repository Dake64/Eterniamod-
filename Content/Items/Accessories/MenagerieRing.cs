using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // The Summoner's line, 2 of 3: early Hardmode. All the Bell gave, and every different kind of summon you have out is 2% more
    // summon damage, up to four kinds. Any subclass can wear it (ClassLines, D-095).
    public class MenagerieRing : SummonerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/MenagerieRing";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Pink, 240);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Summon) += 0.08f;
            player.GetModPlayer<ClassLinePlayer>().Herd = 2;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            ClassLines.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<ShepherdsBell>(1)
                .AddIngredient(ItemID.SummonerEmblem, 1)
                .AddIngredient(ItemID.SpiderFang, 10)
                .AddIngredient(ItemID.SoulofLight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
