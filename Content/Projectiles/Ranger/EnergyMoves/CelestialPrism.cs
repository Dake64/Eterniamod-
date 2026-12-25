using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.GunMoves;

namespace Eternia.Content.Projectiles.Ranger.EnergyMoves
{
    // THE CELESTIAL BEAM'S PRISM (D-077, 2026-12-25): the right button leaves it in the air. A ray that goes into it comes out in its
    // seven colours, and each one finds somebody.
    //
    // ai[1] rays it has split (it flashes).
    public class CelestialPrism : EnergyMove
    {
        public static readonly Color[] Rainbow =
        {
            new Color(255, 84, 92), new Color(255, 152, 62), new Color(255, 226, 92), new Color(118, 236, 116),
            new Color(92, 216, 255), new Color(104, 128, 255), new Color(212, 108, 255),
        };

        private static readonly Color White = new Color(255, 255, 255);
        private static readonly Color Ice = new Color(196, 226, 255);
        private static readonly Color Glass = new Color(122, 152, 218);
        private static readonly Color Dark = new Color(44, 48, 108);

        private int bright;
        private float seen;

        protected override int Lasts => CelestialBeam.PrismTicks;

        protected override int Size => 26;

        public override bool? CanDamage() => false;

        public override bool ShouldUpdatePosition() => false;

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.6f, Pitch = 0.3f }, Projectile.Center);
            ParticleBursts.Ring(Projectile.Center, Ice, 40f, 8f, 16, 2);
        }

        protected override void Lives()
        {
            Lighting.AddLight(Projectile.Center, 0.6f, 0.6f, 0.8f);
            bright = Math.Max(0, bright - 1);

            if (State != seen)
            {
                seen = State;
                bright = 6;
            }

            if (!Mine)
            {
                return;
            }

            int ray = ModContent.ProjectileType<Energy.CelestialRay>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (!p.active || p.owner != Projectile.owner || p.type != ray)
                {
                    continue;
                }

                // (a ray is quicker than the prism is wide: the whole step counts)
                float at = 0f;

                if (Collision.CheckAABBvLineCollision(Projectile.Center - new Vector2(20f), new Vector2(40f), p.Center - p.velocity, p.Center + p.velocity, 6f, ref at))
                {
                    Vector2 way = p.velocity.SafeNormalize(Vector2.UnitX);
                    int blow = p.damage;
                    p.Kill();
                    Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, way, ModContent.ProjectileType<PrismFan>(),
                        Math.Max(1, (int)(blow * CelestialBeam.ColourShare)), p.knockBack, Projectile.owner);
                    State++;
                    Projectile.netUpdate |= State % 4f == 0f;
                }
            }
        }

        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < Rainbow.Length; i++)
            {
                ShotFx.Shards(Projectile.Center, Rainbow[i], 2, 3.4f, 0.15f, 28);
            }

            SoundEngine.PlaySound(SoundID.Item27 with { Volume = 0.5f, Pitch = 0.3f }, Projectile.Center);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // a long crystal that turns: three faces, each lit in its turn
            float open = Math.Min(1f, Age / 10f), bob = 2f * (float)Math.Sin(Age * 0.06f), turn = Age * 0.045f;
            Vector2 at = Projectile.Center + new Vector2(0f, bob);
            float tall = 21f * open, wide = 11f * open;
            ShotFx.Halo(at, bright > 0 ? White : Ice, bright > 0 ? 4 : 2, bright > 0 ? 0.6f : 0.3f);
            ArtCells.Begin();
            SpellArt.Cells(at, wide + 2f, tall + 2f, (dx, dy) =>
            {
                float up = dy < -tall * 0.42f ? (dy + tall) / (tall * 0.58f) : dy > tall * 0.3f ? (tall - dy) / (tall * 0.7f) : 1f;
                float half = wide * up;

                if (Math.Abs(dx) > half || up <= 0f)
                {
                    return Color.Transparent;
                }

                float across = dx / Math.Max(1f, half), seam = (float)Math.Sin(turn) * 0.62f, other = seam > 0f ? seam - 1.05f : seam + 1.05f;

                if (Math.Abs(across - seam) < 0.12f || Math.Abs(across - other) < 0.1f)
                {
                    return White;
                }

                // each face holds a band of the colours
                int face = across < Math.Min(seam, other) ? 0 : across < Math.Max(seam, other) ? 1 : 2;
                int band = (int)Math.Floor((dy + tall) / 6f + Age * 0.05f + face * 2.4f);
                Color hue = Rainbow[(band % 7 + 7) % 7];
                return bright > 0 ? Color.Lerp(hue, White, 0.55f) : face == 1 ? Color.Lerp(hue, Ice, 0.5f) : face == 0 ? Color.Lerp(hue, Ice, 0.72f) : Color.Lerp(hue, Glass, 0.6f);
            });
            ArtCells.End(White, Dark, Math.Min(1f, Projectile.timeLeft / 10f));

            if (bright > 0)
            {
                ShotFx.Flare(at, White, 12, bright / 6f);
            }

            return false;
        }
    }
}
