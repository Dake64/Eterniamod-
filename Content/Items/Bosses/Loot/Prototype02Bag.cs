using Eternia.Content.NPCs.Bosses;

namespace Eternia.Content.Items.Bosses.Loot
{
    // Prototype-02's Treasure Bag: a Hardmode bag (PrototypeBag). Its crimson cape cloth tied
    // with a gold cord, the Vessel Repaired's crowned face on it (tools/gen_bossloot.ps1).
    public class Prototype02Bag : PrototypeBag<Prototype02>
    {
        protected override bool PreHardmode => false;
    }
}
