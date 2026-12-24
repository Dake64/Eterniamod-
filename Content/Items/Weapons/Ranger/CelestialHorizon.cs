using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Projectiles.Ranger;
using Eternia.Content.Projectiles.Ranger.Bows;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Crafted from Lunar fragments. Every eighth Perfect Shot calls down a rain of five stars onto
    // the target, each 40% of the arrow -- burst damage heading into the final fight.
    //
    // It called the rain on EVERY Perfect Shot (five stars at half the arrow) when a Perfect Shot
    // came once a full bar. Since 2026-10-02 every arrow inside the Hawk's Eye is one: that was
    // +250% on every shot of the eye; every fourth still took the Moon Lord fight's hunt past its
    // siblings' (tools\sim_archer_hunt.ps1). Counted where the arrow is loosed; the arrow carries
    // the call (ArcherBowGlobalProjectile.signatureShot), and an arrow that pierces calls it once.
    public class CelestialHorizon : ArcherBow
    {
        public override Vector2 HeldGrip => new Vector2(20f, 32f);
        public override Vector2 HeldMuzzle => new Vector2(26f, 32f);

        // Its own arrow (D-065); it converts its ammo: its signature is its arrow.
        public override int Round => ModContent.ProjectileType<HorizonArrow>();

        public override bool ConvertsAmmo => true;

        public const int StarRainEvery = 8;
        public const int Stars = 5;
        public const float StarShare = 0.4f;

        private int perfectShots;

        public override void SetDefaults()
        {
            SetBowDefaults(144, 14, ItemRarityID.Cyan, shootSpeed: 15f);
            Item.width = 34;
            Item.height = 64;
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
                .AddIngredient(ItemID.FragmentSolar, 6)
                .AddIngredient(ItemID.FragmentVortex, 6)
                .AddIngredient(ItemID.FragmentNebula, 6)
                .AddIngredient(ItemID.FragmentStardust, 6)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
