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
    // THE HYPER BEAM, LET GO (D-077, 2026-12-25): one ray as wide as its shooter, through everybody, and it pushes them back while
    // it lasts. It turns, but heavily.
    //
    // ai[0] where it points; ai[1] how gathered it was, 0 to 1.
    public class KiWave : EnergyMove
    {
        private static readonly Color White = new Color(255, 252, 255);
        private static readonly Color Pink = new Color(255, 186, 248);
        private static readonly Color Magenta = new Color(236, 88, 214);
        private static readonly Color Deep = new Color(112, 34, 132);

        private float long1;

        protected override int Lasts => HyperBeam.WaveTicks;

        protected override int Every => HyperBeam.WaveTicks / HyperBeam.KiHits;

        private Vector2 Aim => Projectile.ai[0].ToRotationVector2();

        private float Half => (9f + 14f * State) * Math.Min(1f, Age / 4f) * Math.Min(1f, Projectile.timeLeft / 8f);

        public override bool ShouldUpdatePosition() => false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float at = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + Aim * long1, Half * 2f + 6f, ref at);
        }

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Zombie104 with { Volume = 0.35f + 0.35f * State, Pitch = 0.3f }, Projectile.Center);
            ShotFx.Punch(Projectile.Center, 3f + 5f * State, 20);
            ParticleBursts.Ring(Projectile.Center, Pink, 10f, 70f + 50f * State, 20, 3);
        }

        protected override void Lives()
        {
            if (Mine)
            {
                float to = (Main.MouseWorld - Owner.MountedCenter).ToRotation();
                Projectile.ai[0] = Utils.AngleTowards(Projectile.ai[0], to, 0.014f);
                Projectile.netUpdate |= Age % 6 == 0;
            }

            Vector2 aim = Aim;
            int side = aim.X < 0f ? -1 : 1;
            Owner.ChangeDir(side);
            Owner.itemAnimation = Owner.itemTime = 2;
            Owner.itemRotation = MathHelper.WrapAngle(Projectile.ai[0] - (side < 0 ? MathHelper.Pi : 0f));
            Owner.velocity = Vector2.Lerp(Owner.velocity, new Vector2(-aim.X * (1f + 2.4f * State), Owner.velocity.Y - aim.Y * 0.35f), 0.35f);
            Projectile.Center = Muzzle(aim) + aim * 6f;
            long1 = Clear(Projectile.Center, aim, HyperBeam.WaveReach);

            for (float far = 0f; far < long1; far += 48f)
            {
                Lighting.AddLight(Projectile.Center + aim * far, 1.1f, 0.5f, 1f);
            }

            if (!Main.dedServ && Age % 2 == 0)
            {
                ShotFx.Cone(Projectile.Center + aim * long1, -aim, Pink, 2, 7f, 1.1f, 16);
                Vector2 off = aim.RotatedBy(MathHelper.PiOver2) * Main.rand.NextFloatDirection() * Half;
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + off, aim * Main.rand.NextFloat(9f, 16f), White, 18, 2));
            }
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone) => ParticleBursts.Sparks(target.Center, Pink, 5, 6f, 16);

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 aim = Aim, from = Projectile.Center;
            float half = Half, end = long1 + 8f;

            if (half < 1f)
            {
                return false;
            }

            ArtCells.Begin();
            ArtCells.Strip(from - aim * 4f, aim, end, half + 8f, (s, b) =>
            {
                // round at the mouth, rolling along, with a collar every so often
                float mouth = Math.Min(1f, (float)Math.Sqrt(Math.Max(0f, s) / 22f));
                float roll = 1.8f * (float)Math.Sin(s * 0.07f - Age * 1.3f) + 1.2f * (float)Math.Sin(s * 0.19f - Age * 2.1f);
                float collar = Math.Max(0f, 1f - Math.Abs((s - Age * 26f) % 130f + (s < Age * 26f ? 130f : 0f) - 65f) / 9f) * 6f;
                float edge = half * mouth + roll + collar, a = Math.Abs(b);

                if (a > edge)
                {
                    return Color.Transparent;
                }

                return a < edge * 0.5f ? White : a < edge * 0.72f ? Pink : a < edge * 0.9f ? Magenta : Deep;
            });
            ArtCells.End(Color.White, Color.Transparent);

            // the ball it comes out of, and where it ends
            ShotFx.Halo(from, Magenta, 3, 0.6f);
            ShotFx.Flare(from, White, 10 + (int)(8f * State), 0.9f, diagonal: Age % 6 < 3);
            ShotFx.Halo(from + aim * long1, Pink, 3, 0.7f);
            return false;
        }
    }
}
