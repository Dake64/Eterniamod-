using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Curses;

namespace Eternia.Content.Items.Weapons.Magic
{
    // A rapid, low-cost stream (a "continuous beam" approximated as fast auto-fire) that
    // drains Cursed Energy gradually while you hold it. Teaches sustained management.
    // ECLIPSE (D-077, 2026-12-24): a black sun rises over your head; the rays come out of it and it grows with each; the
    // right click lets it fall where you point (Projectiles.Curses.EclipseSun, EclipseRay). 7 -> 8: every sixth bolt
    // was a small sun of twice the blow, and it is in the ray now.
    public class EclipseStaff : CurseWeapon
    {
        public override int EnergyCost => 2;
        public override int Signature => CurseSignatures.Eclipse;

        // The rays that fill it, the fewest it falls with, and what each is worth when it does.
        public const float FullSun = 24f;
        public const float SunShare = 0.6f;
        private const float FewestToFall = 6f;
        private const float Reach = 700f;

        protected override float SecondUsePace => 2.5f;

        private static EclipseSun Sun(Player player)
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == player.whoAmI && p.ModProjectile is EclipseSun { Overhead: true } sun)
                {
                    return sun;
                }
            }

            return null;
        }

        // (its ring fills as the sun does)
        public override int HeldFrame(Player player)
        {
            float grown = (Sun(player)?.Projectile.ai[1] ?? 0f) / FullSun;
            return grown <= 0f ? 0 : grown < 0.34f ? 1 : grown < 0.67f ? 2 : grown < 1f ? 3 : 4;
        }

        protected override bool SecondUse(Player player) => Sun(player)?.Projectile.ai[1] >= FewestToFall;

        protected override bool Gesture(in StaffCast cast)
        {
            EclipseSun sun = Sun(cast.Player);

            if (cast.Right)
            {
                sun?.Drop(cast.Cursor(Reach), cast.Damage);
                return true;
            }

            sun ??= Curse<EclipseSun>(cast, cast.Player.MountedCenter - new Vector2(0f, 70f), Vector2.Zero)?.ModProjectile as EclipseSun;

            if (sun == null)
            {
                return false;
            }

            // out of the sun, and to the cursor: over whatever you hide behind, if it can see it
            Vector2 from = sun.Projectile.Center, way = (Main.MouseWorld - from).SafeNormalize(cast.Aim);
            Curse<EclipseRay>(cast, from + way * sun.Radius, way.RotatedByRandom(0.04f) * Item.shootSpeed);
            sun.Feed();
            return true;
        }

        public override void SetDefaults()
        {
            SetCurseDefaults(8, 9, ItemRarityID.Green, 14f);
            // the sprite's own frame: HeldStaff places the grip and the head by it
            Item.width = 52;
            Item.height = 52;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup("EterniaEvilBar", 10)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
