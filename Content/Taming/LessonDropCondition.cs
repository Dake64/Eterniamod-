using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;

using Eternia.Content.Globals;
using Eternia.Content.Players;

namespace Eternia.Content.Taming
{
    // A part made for a lesson falls only while somebody who fought the creature could learn to tame it and has not yet (D-104).
    // The server decides it: what each player knows is told to it (BeastTamingPlayer.SyncPlayer).
    public class LessonDropCondition : IItemDropRuleCondition
    {
        private readonly TameSpecies species;

        public LessonDropCondition(TameSpecies species)
        {
            this.species = species;
        }

        public bool CanDrop(DropAttemptInfo info)
        {
            if (Wants(info.player))
            {
                return true;
            }

            for (int i = 0; info.npc != null && i < Main.maxPlayers; i++)
            {
                if (info.npc.playerInteraction[i] && Wants(Main.player[i]))
                {
                    return true;
                }
            }

            return false;
        }

        private bool Wants(Player player) =>
            player != null && player.active && TamingGlobalNPC.CanTame(player, species) &&
            !player.GetModPlayer<BeastTamingPlayer>().Knows(species);

        public bool CanShowItemDropInUI() => true;

        public string GetConditionDescription() => Language.GetTextValue("Mods.ETERNIA.BeastGuide.DropCondition");
    }
}
