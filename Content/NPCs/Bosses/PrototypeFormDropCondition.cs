using Terraria.GameContent.ItemDropRules;
using Terraria.Localization;

namespace Eternia.Content.NPCs.Bosses
{
    // A drop for one of Prototype-01's forms alone (D-070, 2026-12-18). The form is the boss's
    // NPC.ai[0], which the server set when it spawned (from the summoner's Soul) and which every
    // client has. The bestiary lists the drop with the form it needs.
    public class PrototypeFormDropCondition : IItemDropRuleCondition
    {
        private readonly float form;
        private readonly string key;

        public PrototypeFormDropCondition(float form, string key)
        {
            this.form = form;
            this.key = key;
        }

        public bool CanDrop(DropAttemptInfo info) =>
            info.npc != null && info.npc.ModNPC is Prototype01 && info.npc.ai[0] == form;

        public bool CanShowItemDropInUI() => true;

        public string GetConditionDescription() => Language.GetTextValue("Mods.ETERNIA.DropConditions." + key);
    }
}
