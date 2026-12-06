using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Items.Accessories
{
    // After Plantera: the Legion Standard and the Herald's Horn borne as one war banner (HostFamily,
    // D-052, step 4). What both gave -- the Commander's Sigil once, the standard's slot and stronger
    // echoes, the horn's slot and longer Ascension -- and its own: the key rests two seconds less.
    // Two slots become one. Refuses every piece it absorbs.
    public class WarlordsBanner : SummonerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/WarlordsBanner";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Lime, 500);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var host = player.GetModPlayer<AdvancedSummonerPlayer>();

            // The sigil's share, once
            host.AccCommandRateMult *= 1.30f;
            player.GetDamage(DamageClass.Summon) += 0.05f;

            // The standard's share
            player.maxMinions += 1;
            host.AccEchoShare += 0.10f;

            // The horn's share
            player.maxMinions += 1;
            host.AccAscensionBonusTicks += 60;

            // The banner's own
            host.AccRestCutTicks += AscensionRules.BannerRestCutTicks;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            HostFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<LegionStandard>(1)
                .AddIngredient<OverclockGovernor>(1)
                .AddIngredient(ItemID.Ectoplasm, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
