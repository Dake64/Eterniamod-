using Eternia.Content.NPCs.Bosses;

namespace Eternia.Content.Items.Bosses.Loot
{
    // Prototype-01's Treasure Bag: a pre-Hardmode bag (PrototypeBag). Its violet rag bound with a
    // turn of chain, the Failed Vessel's face on it (tools/gen_bossloot.ps1).
    public class Prototype01Bag : PrototypeBag<Prototype01>
    {
        protected override bool PreHardmode => true;
    }
}
