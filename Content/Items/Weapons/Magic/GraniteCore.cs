using Terraria.ID;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Earth tier. Obtention: Granite biome enemies (see ElementalDropsGlobalNPC) -- not
    // craftable. BOULDER: a granite stone thrown in an arc that rolls along the ground through
    // three foes, the Earth burst on every one.
    public class GraniteCore : ElementalStaff
    {
        public override int Element => 3;

        // Awakened (the Elementalist's infusion): a boulder twice as big that rolls through six.
        public override int Signature => ElementalSignature.Boulder;

        public override void SetDefaults() =>
            SetElementalDefaults(26, 30, 8, ItemRarityID.Orange, 11f);

        // No recipe: dropped by Granite Elementals / Granite Golems.
    }
}
