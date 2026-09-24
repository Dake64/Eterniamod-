using Terraria.ID;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Earth, Golem drop -- not craftable. AFTERSHOCK: the rock burst every Earth bolt carries,
    // twice as wide and for half the hit, the ground heaving up in pillars of dust (it promised
    // rock pillars and gave the Granite Core's puff).
    public class SeismicScepter : ElementalStaff
    {
        public override int Element => 4;

        public override int Signature => ElementalSignature.Aftershock;

        public override void SetDefaults() =>
            SetElementalDefaults(104, 28, 12, ItemRarityID.Yellow, 11f);

        // No recipe: dropped by Golem.
    }
}
