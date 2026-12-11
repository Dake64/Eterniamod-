using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Items.Bosses.Loot
{
    // A Prototype's MASK (2026-12-11, D-059): vanity, 1 in 7 from the boss outside Expert or
    // from its bag, as vanilla's boss masks drop (ExampleMod's MinionBossMask). A full mask: the
    // wearer's own head never shows under it (ExampleMod's costume hides it the same way, by the
    // equip slot, which is known here before Item.headSlot is).
    public abstract class PrototypeMask : ModItem
    {
        public override void SetStaticDefaults()
        {
            int slot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Head);
            if (slot > 0)
            {
                ArmorIDs.Head.Sets.DrawHead[slot] = false;
            }
        }

        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.rare = ItemRarityID.Blue;
            Item.value = Item.sellPrice(silver: 75);
            Item.vanity = true;
            Item.maxStack = 1;
        }
    }
}
