using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Curses;

namespace Eternia.Content.Items.Weapons.Magic
{
    // The last pre-Hardmode curse weapon. High damage, very high Cursed Energy cost --
    // a preview of the high-stakes Hardmode style. ABYSS (D-077, 2026-12-24): a slow skull that grows as it flies, up to
    // 40% harder at 25 tiles; it bites what it meets, or where it is when you press the right button
    // (Projectiles.Curses.AbyssSkull). (34 every 26 ticks -> 41 every 34: the big hit the guide promised.)
    public class AbyssalCodex : CurseWeapon
    {
        public override int EnergyCost => 18;
        public override int Signature => CurseSignatures.Abyss;
        protected override bool HeldAsStaff => false; // a tome, held as drawn (D-060)

        // How far it flies to be whole, what that adds to its bite, and what being told to bite adds.
        public const float GrowReach = 400f;
        public const float GrowBonus = 0.4f;
        public const float ToldBonus = 0.6f;

        protected override float SecondUsePace => 0.3f;

        // (the skull on its cover is gone while one is out)
        public override int HeldFrame(Player player) => Flying(player) ? 4 : (int)(Main.GameUpdateCount / 8 % 4);

        private static bool Flying(Player player)
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == player.whoAmI && p.ModProjectile is AbyssSkull { Flying: true })
                {
                    return true;
                }
            }

            return false;
        }

        protected override bool SecondUse(Player player) => Flying(player);

        protected override bool Gesture(in StaffCast cast)
        {
            if (!cast.Right)
            {
                Curse<AbyssSkull>(cast, cast.Head(24f), cast.Velocity);
                return true;
            }

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == cast.Player.whoAmI && p.ModProjectile is AbyssSkull skull)
                {
                    skull.Snap(told: true);
                }
            }

            return true;
        }

        public override void SetDefaults()
        {
            SetCurseDefaults(41, 34, ItemRarityID.Orange, 7f);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 52;
            Item.height = 52;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<ForbiddenTome>(1)
                .AddRecipeGroup("EterniaOldBook", 1)
                .AddIngredient(ItemID.HellstoneBar, 10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
