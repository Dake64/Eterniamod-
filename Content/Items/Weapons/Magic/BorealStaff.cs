using Terraria.ID;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Water, frozen: Ice's until Ice became Water (2026-10-01). Obtention: Ice-biome chests (see
    // ElementalChestLoot) -- not craftable. SHARDS: an ice crystal that soaks, chills and slows,
    // and breaks into two shards that fly on.
    public class BorealStaff : ElementalStaff
    {
        public override int Element => 1;

        // Awakened (the Elementalist's infusion): the crystal breaks into four icicles.
        public override int Signature => ElementalSignature.Shards;

        public override void SetDefaults()
        {
            SetElementalDefaults(21, 26, 6, ItemRarityID.Blue);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 44;
            Item.height = 44;
        }

        // No recipe: found in Ice-biome chests.
    }
}
