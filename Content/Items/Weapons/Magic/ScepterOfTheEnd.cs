using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Curses;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Base-endgame curse weapon. It gets stronger the more Corruption you carry. SENTENCE (D-077, 2026-12-24): an hourglass
    // over each foe it strikes; every blow lets a grain through, and with the last the sentence falls. The right
    // click passes them all at once, for the grains that have run (Projectiles.Curses.EndScythe, EndGlass).
    // (97 -> 105: it sat at 0.44x the Lunar Flare, the lowest of every mage weapon's endgame.)
    public class ScepterOfTheEnd : CurseWeapon
    {
        public override int EnergyCost => 16;
        public override int Signature => CurseSignatures.Sentence;

        // The blows a glass takes to run out and how long it waits for the next; what each grain is worth when the
        // sentence falls by itself, and when it is called early, a share of the hit.
        public const int FullGlass = 10;
        public const int GlassTicks = 360;
        public const float FullShare = 0.45f;
        public const float EarlyShare = 0.25f;
        private const int FewestGrains = 2;

        protected override float SecondUsePace => 0.8f;

        // The grains run in the fullest of a player's glasses.
        private static int MostGrains(Player player)
        {
            int most = 0;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];
                most = p.active && p.owner == player.whoAmI && p.ModProjectile is EndGlass { Waits: true } glass ? System.Math.Max(most, glass.Grains) : most;
            }

            return most;
        }

        // (its own glass runs with theirs)
        public override int HeldFrame(Player player) => System.Math.Min(4, (MostGrains(player) * 4 + FullGlass - 1) / FullGlass);

        protected override bool SecondUse(Player player) => MostGrains(player) >= FewestGrains;

        protected override bool Gesture(in StaffCast cast)
        {
            if (!cast.Right)
            {
                Curse<EndScythe>(cast, cast.Head(38f), cast.Velocity);
                return true;
            }

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == cast.Player.whoAmI && p.ModProjectile is EndGlass glass)
                {
                    glass.Pass();
                }
            }

            return true;
        }

        protected override float CorruptionDamageMultiplier(int corruption) =>
            1f + corruption * 0.003f; // +60% at 200

        public override void SetDefaults()
        {
            SetCurseDefaults(105, 22, ItemRarityID.Red, 12f);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 60;
            Item.height = 60;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<CursedStaff>(1)
                .AddIngredient(ItemID.LunarBar, 10)
                .AddIngredient(ItemID.FragmentNebula, 6)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
