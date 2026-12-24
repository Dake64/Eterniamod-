using Terraria.ID;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Fire, a spark. Obtention: King Slime drop -- not craftable. A very fast bolt. It was the
    // Lightning tier until Lightning went (2026-10-01): a spark is Fire's. FLASHPOINT: every third
    // spark that strikes flares for 60% more -- a fifth more on one foe, so 13 damage keeps it at
    // the Diamond Staff's damage per second (15 without it). It did 29 until 2026-09-25 -- 1.8x
    // that, off the first boss (the owner's report; the rule is tests/MagicDpsSourceSmokeTest.ps1).
    public class SparkRod : ElementalStaff
    {
        public override int Element => 0;

        // Awakened (the Elementalist's infusion): the spark also leaps to one more foe.
        public override int Signature => ElementalSignature.Flashpoint;

        public override void SetDefaults()
        {
            SetElementalDefaults(13, 18, 7, ItemRarityID.Blue, 15f);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 44;
            Item.height = 44;
        }

        // No recipe: dropped by King Slime.
    }
}
