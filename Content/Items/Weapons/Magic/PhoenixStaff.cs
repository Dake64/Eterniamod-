using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Fire, start of Hardmode. Craftable. PHOENIX: one firebird led by the cursor, that dies in a burst, leaves
    // an egg and is born of it again (Mage.PhoenixBird). 75 damage since 2026-10-01: at 61 it was 0.76x the
    // Cursed Flames.
    public class PhoenixStaff : ElementalStaff
    {
        public override int Element => 0;

        public override int Signature => ElementalSignature.Phoenix;

        // ONE BIRD (D-077, 2026-12-24): held, it flies where the cursor leads; let go, it dies in a burst and
        // leaves an egg, and the next bird that flies over it is reborn (Mage.PhoenixBird, Mage.PhoenixEgg).
        public const int MostRebirths = 2;
        public const float RebirthBonus = 0.15f;
        public const int EggTicks = 480;
        public const float BurstShare = 1f;
        public const float BurstRadius = 76f;
        public const int BurstFoes = 5;

        protected override bool Gesture(in StaffCast cast)
        {
            cast.Send<PhoenixBird>(cast.Head(), cast.Velocity);
            return true;
        }

        public override void SetDefaults()
        {
            SetElementalDefaults(75, 22, 10, ItemRarityID.LightRed);
            Item.channel = true;
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 60;
            Item.height = 60;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<MagmaTome>(1)
                .AddRecipeGroup("EterniaFireStaff", 1)
                .AddRecipeGroup("EterniaMythril", 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
