using Terraria.ID;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Nebula Pillar drop -- not craftable. Fires the active element (Element = -1), or each of the
    // five in turn for anyone else. ATTUNED: every bolt carries the signature of its element's
    // hardmode staff -- Phoenix, Glacier, Ricochet, Squall, Aftershock -- so its attack really
    // changes with the element (it said so, and only the colour changed).
    public class CataclysmStaff : ElementalStaff
    {
        public override int Element => -1;

        public override bool Attuned => true;

        public override string SignatureName => "Attuned";
        public override string SignatureText =>
            "carries your element's hardmode signature: Phoenix, Glacier, Ricochet, Squall or Aftershock";

        public override void SetDefaults() =>
            SetElementalDefaults(135, 20, 14, ItemRarityID.Red);

        // No recipe: dropped by the Nebula Pillar.
    }
}
