using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Curses;

namespace Eternia.Content.Items.Weapons.Magic
{
    // Scales its damage once Corruption passes 50 -- the player's introduction to the
    // high-risk game. CURSED BLAZE (D-077, 2026-12-24): the flame flies to where you point, and there it stands and burns,
    // joined to the one before; close the circle -- with one more by the first, or with the right click -- and it
    // shuts on what is inside (Projectiles.Curses.StandingFlame, FlameRing).
    public class CursedStaff : CurseWeapon
    {
        public override int EnergyCost => 8;
        public override int Signature => CurseSignatures.Blaze;

        // The flames that stand at once, how long, how far one is joined to the last, and how near the first the
        // last must fall to close the circle by itself. Shares of the hit: what they burn, and how often;
        // each flame in the circle that shuts (only those that stand apart are counted: a heap is not a circle).
        public const int MostFlames = 8;
        public const int FewestToClose = 3;
        public const int StandTicks = 420;
        public const float JoinReach = 260f;
        public const int BurnEvery = 30;
        public const int InfernoTicks = 180;
        public const float BurnShare = 0.2f;
        public const float CloseShare = 1.2f;
        public const float ApartReach = 38f;
        private const float CloseReach = 52f;
        private const float Reach = 620f;

        private static readonly List<Projectile> flames = new();

        // The flames that stand apart from the ones before them.
        private static int Apart()
        {
            int count = 0;

            for (int i = 0; i < flames.Count; i++)
            {
                bool alone = true;

                for (int j = 0; j < i; j++)
                {
                    alone &= Vector2.Distance(flames[i].Center, flames[j].Center) >= ApartReach;
                }

                count += alone ? 1 : 0;
            }

            return count;
        }

        protected override float SecondUsePace => 0.6f;

        // (the brazier burns lower the more of its fire is out in the world)
        public override int HeldFrame(Player player)
        {
            StandingFlame.Gather(player, flames);
            return flames.Count == 0 ? (int)(Main.GameUpdateCount / 6 % 2) : flames.Count < 4 ? 2 : flames.Count < MostFlames ? 3 : 4;
        }

        protected override bool SecondUse(Player player)
        {
            StandingFlame.Gather(player, flames);
            return Apart() >= FewestToClose;
        }

        protected override bool Gesture(in StaffCast cast)
        {
            StandingFlame.Gather(cast.Player, flames);

            if (cast.Right)
            {
                Close(cast.Player);
                return true;
            }

            Vector2 from = cast.Head(30f), way = cast.Cursor(Reach) - from;
            float number = flames.Count > 0 ? flames[^1].ai[2] + 1f : 1f;
            Curse<StandingFlame>(cast, from, way.SafeNormalize(cast.Aim) * Item.shootSpeed, 1f, System.Math.Max(2f, (int)(way.Length() / Item.shootSpeed)), number);
            return true;
        }

        // A flame has come to where it stands: the oldest goes out if there are too many; does it close the circle?
        public static void Settled(Player player, Projectile flame)
        {
            StandingFlame.Gather(player, flames);

            while (flames.Count > MostFlames)
            {
                flames[0].Kill();
                flames.RemoveAt(0);
            }

            if (flames.Count > FewestToClose && flames[0] != flame && Vector2.Distance(flames[0].Center, flame.Center) < CloseReach)
            {
                Close(player);
            }
        }

        private static void Close(Player player)
        {
            StandingFlame.Gather(player, flames);
            int apart = Apart();

            if (apart < FewestToClose)
            {
                return;
            }

            Vector2 middle = Vector2.Zero;

            foreach (Projectile flame in flames)
            {
                middle += flame.Center / flames.Count;
            }

            float far = 40f;

            foreach (Projectile flame in flames)
            {
                far = System.Math.Max(far, Vector2.Distance(flame.Center, middle));
            }

            Projectile last = flames[^1];
            Projectile.NewProjectile(last.GetSource_FromThis(), middle, Vector2.Zero, ModContent.ProjectileType<FlameRing>(), last.damage, last.knockBack, player.whoAmI,
                0f, apart, System.Math.Min(far, 300f));

            foreach (Projectile flame in flames)
            {
                flame.Kill();
            }
        }

        protected override float CorruptionDamageMultiplier(int corruption) =>
            corruption > 50 ? 1.3f : 1f;

        public override void SetDefaults()
        {
            SetCurseDefaults(57, 22, ItemRarityID.LightRed, 16f);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 52;
            Item.height = 52;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<VoidRod>(1)
                .AddRecipeGroup("EterniaMythril", 10)
                .AddIngredient(ItemID.SoulofNight, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
