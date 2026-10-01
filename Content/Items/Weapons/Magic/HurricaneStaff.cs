using Terraria.ID;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Wind, Pirate Invasion drop -- not craftable. SQUALL: a whirling gust that pierces five foes
    // and hurls them back; the Wind affinity trims mana cost and speeds projectiles further in
    // Hardmode.
    public class HurricaneStaff : ElementalStaff
    {
        public override int Element => 2;

        public override int Signature => ElementalSignature.Squall;

        public override void SetDefaults() =>
            SetElementalDefaults(73, 20, 12, ItemRarityID.Yellow, 15f);

        // No recipe: dropped during the Pirate Invasion.
    }
}
