using Terraria.ID;

namespace Eternia.Content.Items.Weapons.Magic
{
    // The strongest pre-Hardmode magic weapon. Obtention: Skeletron drop -- not
    // craftable. Cycles through the four elements, one per cast (Element = -1;
    // it drew one at random until 2026-09-24), or fires your element once you are a promoted
    // Elementalist. LORE: its orb carries the signature of its element's FIRST staff -- the Ember
    // Spark's cinders, the Boreal Staff's shards, the Gale Scepter's carom, the Granite Core's
    // boulder.
    public class ElementalSageScepter : ElementalStaff
    {
        public override int Element => -1;

        // Awakened (the Elementalist's infusion): two elements a cast, yours and the next.
        public override int Signature => ElementalSignature.Lore;

        public override void SetDefaults() =>
            SetElementalDefaults(38, 24, 10, ItemRarityID.LightRed);

        // No recipe: dropped by Skeletron.
    }
}
