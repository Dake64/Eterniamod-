using Terraria.ID;

namespace Eternia.Content.Items.Weapons.Magic
{
    // The strongest pre-Hardmode magic weapon. Obtention: Skeletron drop -- not
    // craftable. Cycles through the four elements, one per cast (Element = -1;
    // it drew one at random until 2026-09-24), or fires your element once you are a promoted
    // Elementalist.
    public class ElementalSageScepter : ElementalStaff
    {
        public override int Element => -1;

        public override void SetDefaults() =>
            SetElementalDefaults(38, 24, 10, ItemRarityID.LightRed);

        // No recipe: dropped by Skeletron.
    }
}
