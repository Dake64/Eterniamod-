using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Accessories;

namespace Eternia.Content.Globals
{
    // How many minion slots can be worn at once (D-087). The three Summoner subclasses were weighed with
    // one count of slots a stage (tools/sim_advanced_ascension.ps1 and its two sisters): their relics, their
    // armour and one Pygmy Necklace. The game let you add the Necromantic Scroll, the Papyrus Scarab and
    // the Soul of the Pack on top, up to twice the slots of a vanilla Summoner.
    //
    // So a relic that gives slots counts for those three: they are not worn with it. The Crown and the
    // Covenants are made of the Soul of the Pack, besides (D-032: a whole does not add to its parts).
    // tests/MinionSlotsSourceSmokeTest.ps1 adds the slots up, stage by stage.
    public class MinionSlotGlobalItem : GlobalItem
    {
        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
            !(IsRelic(equippedItem) && IsCounted(incomingItem)) && !(IsRelic(incomingItem) && IsCounted(equippedItem));

        private static bool IsCounted(Item item) =>
            item.type == ItemID.NecromanticScroll || item.type == ItemID.PapyrusScarab || item.ModItem is SoulOfThePack;

        // The three families' pieces that give slots, and the Summoner's capstone.
        private static bool IsRelic(Item item) => item.ModItem is
            LegionStandard or OverclockGovernor or WarlordsBanner or HostCovenant or
            BeastlordsCollar or PrimalTotem or WildheartMantle or WildCovenant or
            FusionCapacitor or ReactivePlating or AssemblyCore or MachineCovenant or
            EternalCrown;
    }
}
