using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Items.Accessories
{
    // Post-Moon Lord: the Warlord's Banner and the Eternal Crown bound into ONE covenant -- the whole
    // host family, and the Summoner capstone with it, on a single slot (HostFamily, D-052, step 4).
    // Everything the Banner gave (the sigil once, +2 minions, stronger echoes, a longer Ascension, a
    // shorter rest), everything the Crown gives (+14% summon damage, +2 minions, Command and the
    // echoes, and its gifts to the other Summoners -- the Beast Tamer's Ferocity, the Tech Summoner's
    // scrap and plates -- so it stays a capstone whichever subclass you took), and the covenant's own: the
    // Ascension hits 10% harder. Two slots become one. Refuses every piece it absorbs.
    public class HostCovenant : SummonerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/HostCovenant";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Purple, 900);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var host = player.GetModPlayer<AdvancedSummonerPlayer>();

            // The banner's share (the sigil once, the standard's, the horn's, the banner's own)
            host.AccCommandRateMult *= 1.30f;
            player.GetDamage(DamageClass.Summon) += 0.05f;
            player.maxMinions += 2;
            host.AccEchoShare += 0.10f;
            host.AccAscensionBonusTicks += 60;
            host.AccRestCutTicks += AscensionRules.BannerRestCutTicks;

            // The crown's share: the Beast Tamer and the Tech Summoner...
            var tamer = player.GetModPlayer<BeastTamerPlayer>();
            tamer.AccFerocityGainMult *= 1.30f;
            tamer.AccFrenzyDamage += 0.12f;

            var tech = player.GetModPlayer<TechSummonerPlayer>();
            tech.AccScrapGainMult *= 1.30f;
            tech.AccPlateBonus += 0.10f;

            // ...the Advanced Summoner, and every Summoner
            host.AccCommandRateMult *= 1.30f;
            host.AccEchoShare += 0.05f;
            player.GetDamage(DamageClass.Summon) += 0.14f;
            player.maxMinions += 2;

            // The covenant's own
            host.AccAscensionDamage += 0.10f;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            HostFamily.CanEquipTogether(equippedItem, incomingItem) && PackFamily.CanEquipTogether(equippedItem, incomingItem) &&
            TechFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<WarlordsBanner>(1)
                .AddIngredient<EternalCrown>(1)
                .AddIngredient(ItemID.LunarBar, 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
