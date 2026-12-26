using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;

namespace Eternia.Content.Items.Accessories
{
    // Early Hardmode: the Commander's Sigil raised on a standard with the Summoner Emblem (HostFamily,
    // D-052). What the sigil gave, a slot, and its own: the Ascension's echoes carry 10% more of the
    // hit. Refuses the sigil it was forged from. (Until D-052 it made a FULL roster worth more -- the
    // Legion bonus, gone with the Overclock. Until D-087 it asked for the Necromantic Scroll, which
    // only drops after Plantera: its two sisters' first relics came a whole stage earlier.)
    public class LegionStandard : SummonerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/LegionStandard";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Pink, 220);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var host = player.GetModPlayer<AdvancedSummonerPlayer>();

            // The sigil's share
            host.AccCommandRateMult *= 1.30f;
            player.GetDamage(DamageClass.Summon) += 0.05f;

            // The standard's own
            player.maxMinions += 1;
            host.AccEchoShare += 0.10f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            HostFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<CommandersSigil>(1)
                .AddIngredient(ItemID.SummonerEmblem, 1)
                .AddIngredient(ItemID.SoulofNight, 8)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
