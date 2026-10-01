using Terraria.ID;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Fire, a spark. Obtention: King Slime drop -- not craftable. A very fast bolt. It was the
    // Lightning tier until Lightning went (2026-10-01): a spark is Fire's. 15 damage: the Diamond Staff's
    // damage per second, the first boss's reach. It did 29 until 2026-09-25 -- 1.8x that, off the
    // first boss (the owner's report; the rule is tests/MagicDpsSourceSmokeTest.ps1).
    public class SparkRod : ElementalStaff
    {
        public override int Element => 0;

        // Awakened (the Elementalist's infusion): the spark leaps to one more foe.
        public override int AwakenedSignature => ElementalSignature.Leap;

        public override void SetDefaults() =>
            SetElementalDefaults(15, 18, 7, ItemRarityID.Blue, 15f);

        // No recipe: dropped by King Slime.
    }
}
