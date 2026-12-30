using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;

using Eternia.Content.Taming;

namespace Eternia.Content.Globals
{
    // The eight tameable creatures that dropped nothing of their own leave a part for the Beastkeeper (D-104, BeastLessons).
    public class BeastLessonGlobalNPC : GlobalNPC
    {
        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            TameSpecies species = TameSpeciesRegistry.ByType(npc.type);

            if (species == null)
            {
                return;
            }

            BeastLesson lesson = BeastLessons.Of(species);

            if (lesson.DropsOneIn > 0)
            {
                npcLoot.Add(ItemDropRule.ByCondition(new LessonDropCondition(species), lesson.Item, lesson.DropsOneIn));
            }
        }
    }
}
