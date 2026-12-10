using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Taming;
using Eternia.Content.Players;
using Eternia.Content.Taming;

namespace Eternia.Content.Items.Accessories
{
    // Post-Moon Lord: the Wildheart Mantle and the Eternal Crown bound into ONE covenant -- the whole
    // pack family, and the Summoner capstone with it, on a single slot (PackFamily, D-053, step 7).
    // Everything the Mantle gave (the Fang once, +2 minions, your creatures' life, a harder form, a
    // shorter rest), everything the Crown gives (+14% summon damage, +2 minions, Ferocity and the form,
    // and its gifts to the other Summoners -- the Tech Summoner's scrap and plates, the Advanced Summoner's
    // Command and echoes -- so it stays a capstone whichever subclass you took), and the covenant's
    // own: the PRIMAL FORM lasts two seconds longer. Two slots become one. Refuses every piece it
    // absorbs, and the Covenants of the Host and the Machine (all three carry the Crown).
    public class WildCovenant : SummonerAccessory
    {
        public override string Texture => "ETERNIA/Content/Items/Accessories/WildCovenant";

        public override void SetDefaults() =>
            SetAccessoryDefaults(ItemRarityID.Purple, 900);

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var tamer = player.GetModPlayer<BeastTamerPlayer>();

            // The mantle's share (the fang once, the collar's, the totem's, the mantle's own)
            tamer.AccFerocityGainMult *= 1.30f;
            player.GetDamage(DamageClass.Summon) += 0.05f;
            player.maxMinions += 2;
            tamer.AccCreatureLife += 0.10f;
            tamer.AccFrenzyDamage += 0.10f;
            tamer.AccRestCutTicks += PrimalFormRules.MantleRestCutTicks;

            // The crown's share: the Tech Summoner and the Advanced Summoner...
            var tech = player.GetModPlayer<TechSummonerPlayer>();
            tech.AccScrapGainMult *= 1.30f;
            tech.AccPlateBonus += 0.10f;

            var host = player.GetModPlayer<AdvancedSummonerPlayer>();
            host.AccCommandRateMult *= 1.30f;
            host.AccEchoShare += 0.05f;

            // ...the Beast Tamer, and every Summoner
            tamer.AccFerocityGainMult *= 1.30f;
            tamer.AccFrenzyDamage += 0.12f;
            player.GetDamage(DamageClass.Summon) += 0.14f;
            player.maxMinions += 2;

            // The covenant's own
            tamer.AccFormBonusTicks += 120;
        }

        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            PackFamily.CanEquipTogether(equippedItem, incomingItem) && HostFamily.CanEquipTogether(equippedItem, incomingItem) &&
            TechFamily.CanEquipTogether(equippedItem, incomingItem);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<WildheartMantle>(1)
                .AddIngredient<EternalCrown>(1)
                .AddIngredient<StarDragonScale>(2)
                .AddIngredient(ItemID.LunarBar, 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
