using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Fire, Underworld tier. Craftable from Hellstone. The strongest fire staff before the
    // Elemental Sage Scepter. MAGMA: lava tipped in an arc that runs along the ground (Mage.MagmaPour,
    // Mage.MagmaFlow). 46 damage since 2026-10-01: at 39 it was 0.8x the Demon Scythe.
    public class MagmaTome : ElementalStaff
    {
        public override int Element => 0;

        public override int Signature => ElementalSignature.Hellfire;

        protected override bool HeldAsStaff => false; // a tome, held as drawn (D-060)

        // It lies open (D-078): the hand is under its back.
        public override Vector2 HeldGrip => new Vector2(Item.width * 0.4f, Item.height * 0.86f);

        // THE POUR (D-077, 2026-12-24): a gout of lava tipped at the cursor; where it lands it runs along the
        // ground and burns (Mage.MagmaPour, Mage.MagmaFlow). Shares of the hit.
        public const float Gravity = 0.32f;
        public const float GoutShare = 0.75f;
        public const float FlowShare = 0.33f;
        public const int FlowEvery = 30;            // ticks between its burns, however many pools
        public const int FlowTicks = 260;
        public const int AwakenedFlowTicks = 390;
        public const float FlowReach = 92f;         // on the flat, the way it was going
        public const int MostPools = 5;

        protected override bool Gesture(in StaffCast cast)
        {
            Vector2 from = cast.Head(24f), to = cast.Cursor(640f);
            float ticks = MathHelper.Clamp(Vector2.Distance(from, to) / 11.5f, 10f, 50f);
            cast.Send<MagmaPour>(from, StaffCast.Lob(from, to, ticks, Gravity));
            return true;
        }

        public override void SetDefaults()
        {
            SetElementalDefaults(46, 28, 9, ItemRarityID.Orange);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 48;
            Item.height = 38;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<EmberSpark>(1)
                .AddRecipeGroup("EterniaSparkWand", 1)
                .AddIngredient(ItemID.HellstoneBar, 12)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
