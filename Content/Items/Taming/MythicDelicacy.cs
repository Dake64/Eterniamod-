using Terraria;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Taming
{
    // A mythic creature's DELICACY (D-053 step 5): the only food it takes while it is subdued, and
    // what revives it from the Stable. Cooked at a Cooking Pot from hardmode materials, so any
    // player can make one -- only a Beast Tamer can tame with it. Held, it is fed by clicking the
    // subdued creature (BeastTamingPlayer.ProcessTriggers); it is never eaten. Drawn by
    // tools/gen_mythics.ps1.
    public abstract class MythicDelicacy : ModItem
    {
        protected abstract int Rarity { get; }
        protected abstract int SellSilver { get; }

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 22;
            Item.maxStack = 9999;
            Item.rare = Rarity;
            Item.value = Item.sellPrice(silver: SellSilver);
        }
    }
}
