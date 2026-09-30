using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;

namespace Eternia.Content.Items.Weapons.Magic
{
    // The Cursed Mage's ultimate weapon. Scales directly with the Corruption you carry and
    // greatly amplifies Cursed Burst -- the peak of the class's risk/reward. Crafted from the
    // Scepter of the End. NECROMANCY: what it kills rises as a wraith that hunts the nearest foe
    // (119 -> 130: it sat at 0.6x the Lunar Flare, and the Scepter's sentence took it past it).
    public class NecronomiconOfEternia : CurseWeapon
    {
        public override int EnergyCost => 18;
        public override int Signature => CurseSignatures.Necro;
        public override float BurstMultiplier => 1.5f;

        protected override float CorruptionDamageMultiplier(int corruption) =>
            1f + corruption * 0.004f; // +80% at 200

        public override void SetDefaults() =>
            SetCurseDefaults(130, 20, ItemRarityID.Purple, 12f);

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<ScepterOfTheEnd>(1)
                .AddIngredient(ItemID.LunarBar, 15)
                .AddIngredient(ItemID.FragmentNebula, 8)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
