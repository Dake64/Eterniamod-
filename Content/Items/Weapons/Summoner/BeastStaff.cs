using Terraria;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Weapons.Summoner
{
    // The six staves of the old pack (wolf, boar, raptor, bear, sabertooth, wyvern), from before the
    // Beast Tamer was rebuilt around taming (D-053, 2026-12-07). Those beasts went back to the
    // wild: a staff an old save still carries is a KEEPSAKE now -- it summons nothing and it sells
    // for what it always did. Every summon now comes from taming (TamingGlobalNPC) and is called
    // with the Tamer's Whistle. The beasts themselves (their minions, base and sprites) were
    // deleted on 2026-12-07 with the owner's OK; only the staves stay, so old saves keep them.
    public abstract class BeastStaff : ModItem
    {
        protected void SetStaffDefaults(int damage, int useTime, int rare, int mana = 10)
        {
            Item.width = 38;
            Item.height = 38;
            Item.rare = rare;
            Item.value = Item.sellPrice(silver: damage);
        }
    }
}
