using Terraria.ID;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Water, frozen: Ice's until Ice became Water (2026-10-01). Obtention: Ice-biome chests (see
    // ElementalChestLoot) -- not craftable. Shoots an ice crystal that soaks, chills and slows.
    public class BorealStaff : ElementalStaff
    {
        public override int Element => 1;

        // Awakened (the Elementalist's infusion): the crystal bursts into four icicles.
        public override int AwakenedSignature => ElementalSignature.Icicles;

        public override void SetDefaults() =>
            SetElementalDefaults(21, 26, 6, ItemRarityID.Blue);

        // No recipe: found in Ice-biome chests.
    }
}
