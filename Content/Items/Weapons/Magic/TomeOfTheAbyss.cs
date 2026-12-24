using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Area attacks. Excellent against groups. RIFT: the blast breaks into three shards that
    // seek foes (66 -> 64: the shards count in MagicDps).
    public class TomeOfTheAbyss : CurseWeapon
    {
        public override int EnergyCost => 10;
        public override int Signature => CurseSignatures.Rift;
        protected override bool HeldAsStaff => false; // a tome, held as drawn (D-060)

        public override void SetDefaults()
        {
            SetCurseDefaults(64, 26, ItemRarityID.Lime);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 32;
            Item.height = 34;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaAdamantite", 12)
                .AddIngredient(ItemID.SoulofNight, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
