using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger;
using Eternia.Content.Projectiles.Ranger.BowMoves;
using Eternia.Content.Projectiles.Ranger.Bows;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Crafted from Lunar fragments. Every eighth Perfect Shot calls down a rain of five stars onto
    // the target, each 40% of the arrow -- burst damage heading into the final fight. THE CHART (D-077,
    // 2026-12-24): the right click opens a ring of stars at the cursor; while it is open your arrows go up and fall
    // in it, three stars to each, and the ring drifts after the cursor and closes as it rains
    // (Projectiles.Ranger.BowMoves.HorizonMark).
    //
    // It called the rain on EVERY Perfect Shot (five stars at half the arrow) when a Perfect Shot
    // came once a full bar. Since 2026-10-02 every arrow inside the Hawk's Eye is one: that was
    // +250% on every shot of the eye; every fourth still took the Moon Lord fight's hunt past its
    // siblings' (tools\sim_archer_hunt.ps1). Counted where the arrow is loosed; the arrow carries
    // the call (ArcherBowGlobalProjectile.signatureShot), and an arrow that pierces calls it once.
    public class CelestialHorizon : ArcherBow
    {
        public override Vector2 HeldGrip => new Vector2(28f, 40f);
        public override Vector2 HeldMuzzle => new Vector2(36f, 40f);

        // Its own arrow (D-065); it converts its ammo: its signature is its arrow.
        public override int Round => ModContent.ProjectileType<HorizonArrow>();

        public override bool ConvertsAmmo => true;

        public const int StarRainEvery = 8;
        public const int Stars = 5;
        public const float StarShare = 0.4f;

        public const int ChartTicks = 420;
        public const float ChartWide = 96f;
        public const float ChartTight = 26f;
        public const float ChartSpeed = 5f;
        public const int TightAfter = 12;
        public const int Falling = 3;
        public const float FallShare = 0.46f;

        private int perfectShots;

        protected override float SecondUsePace => 0.8f;

        protected override bool SecondUse(Player player) => true;

        public override void SetDefaults()
        {
            SetBowDefaults(144, 14, ItemRarityID.Cyan, shootSpeed: 15f);
            Item.width = 62;
            Item.height = 80;
        }

        protected override bool Gesture(in StaffCast cast, int arrow)
        {
            Projectile chart = StaffSpell.Find<HorizonMark>(cast.Player);
            Vector2 at = cast.Cursor(1000f);

            if (cast.Right)
            {
                if (chart != null)
                {
                    chart.timeLeft = System.Math.Min(chart.timeLeft, 12);
                    chart.netUpdate = true;

                    // (called on yourself, or on itself, it only closes)
                    if (Vector2.Distance(Main.MouseWorld, cast.Player.Center) < 60f || Vector2.Distance(at, chart.Center) < 50f)
                    {
                        return true;
                    }
                }

                cast.Cast<HorizonMark>(at, Vector2.Zero, 1f, at.X, at.Y);
                return true;
            }

            if (chart?.ModProjectile is not HorizonMark mark || chart.timeLeft <= 12)
            {
                return false;
            }

            for (int i = 0; i < Falling; i++)
            {
                Vector2 place = chart.Center + new Vector2(Main.rand.NextFloat(-1f, 1f) * mark.Wide, Main.rand.NextFloat(-12f, 12f));
                cast.Cast<StarfallArrow>(cast.From, new Vector2(Main.rand.NextFloat(-5f, 5f), -30f), FallShare, place.X, place.Y, i * 4);
            }

            mark.Rained();
            return true;
        }

        public override void OnArrowSpawn(Projectile arrow, Player player, bool perfect)
        {
            if (perfect && ++perfectShots % StarRainEvery == 0 &&
                arrow.TryGetGlobalProjectile(out Globals.ArcherBowGlobalProjectile shot))
            {
                shot.signatureShot = true;
            }
        }

        public override void OnArrowHit(
            Projectile arrow, NPC target, Player player,
            bool perfect, NPC.HitInfo hit, int damageDone)
        {
            if (!perfect || player.whoAmI != Main.myPlayer ||
                !arrow.TryGetGlobalProjectile(out Globals.ArcherBowGlobalProjectile shot) || !shot.signatureShot)
            {
                return;
            }

            shot.signatureShot = false;

            // Rain of stars from above the target.
            for (int i = 0; i < Stars; i++)
            {
                Vector2 spawn = target.Center
                    + new Vector2(Main.rand.NextFloat(-140f, 140f), -560f);
                Vector2 vel = (target.Center - spawn).SafeNormalize(Vector2.UnitY) * 16f;

                Projectile.NewProjectile(
                    player.GetSource_ItemUse(player.HeldItem),
                    spawn,
                    vel,
                    ModContent.ProjectileType<StarShard>(),
                    (int)(arrow.damage * StarShare),
                    2f,
                    player.whoAmI);
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<MythrilPrecisionBow>(1)
                .AddIngredient(ItemID.DaedalusStormbow, 1)
                .AddIngredient(ItemID.FragmentSolar, 5)
                .AddIngredient(ItemID.FragmentVortex, 5)
                .AddIngredient(ItemID.FragmentNebula, 5)
                .AddIngredient(ItemID.FragmentStardust, 5)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
