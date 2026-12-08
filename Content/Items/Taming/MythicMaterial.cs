using Terraria;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Taming
{
    // What a mythic creature of the mod drops when it is hunted instead of tamed (D-053 step 5):
    // a feather, a spine, an ember, a scale. Every player finds them; the Beast Tamer's gear is
    // made of them (step 7). Drawn by tools/gen_mythics.ps1.
    public abstract class MythicMaterial : ModItem
    {
        protected abstract int Rarity { get; }
        protected abstract int SellSilver { get; }

        public override void SetDefaults()
        {
            Item.width = 24;
            Item.height = 24;
            Item.maxStack = 9999;
            Item.rare = Rarity;
            Item.value = Item.sellPrice(silver: SellSilver);
            Item.material = true;
        }
    }
}
