using Terraria.ID;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Nebula Pillar drop -- not craftable. Fires your element (Element = -1), or each of the four
    // in turn for anyone else: a comet of the element. ATTUNED: every bolt carries the signature of
    // its element's hardmode staff -- Phoenix, Glacier, Squall, Aftershock -- so its attack really
    // changes with the element (it said so, and only the colour changed). 190 damage since
    // 2026-10-01: at 114 it was half the Nebula Blaze.
    public class CataclysmStaff : ElementalStaff
    {
        public override int Element => -1;

        public override int Signature => ElementalSignature.Attuned;

        public override void SetDefaults()
        {
            SetElementalDefaults(190, 20, 14, ItemRarityID.Red);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 60;
            Item.height = 60;
        }

        // No recipe: dropped by the Nebula Pillar.
    }
}
