using Terraria.ID;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Earth, Golem drop -- not craftable. AFTERSHOCK: the rock burst every Earth bolt carries,
    // twice as wide and for half the hit, under the five foes nearest, the ground heaving up in
    // pillars of dust (it promised rock pillars and gave the Granite Core's puff). 136 damage since
    // 2026-10-01: at 88 it was 0.6x the Staff of Earth.
    public class SeismicScepter : ElementalStaff
    {
        public override int Element => 3;

        public override int Signature => ElementalSignature.Aftershock;

        public override void SetDefaults()
        {
            SetElementalDefaults(136, 28, 12, ItemRarityID.Yellow, 11f);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 56;
            Item.height = 56;
        }

        // No recipe: dropped by Golem.
    }
}
