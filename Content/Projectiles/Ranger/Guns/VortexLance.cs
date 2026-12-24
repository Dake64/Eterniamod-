using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Globals;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Guns
{
    // The Vortex Ripper's own round (D-065): a long lance of vortex light on the longest, straightest
    // wake of the guns -- the far point is never out of reach -- with motes spun off its sides. It
    // ends in a ring and a spray thrown back. Converts its ammo.
    //
    // STASIS (D-077, 2026-12-23): a round fired with the Ripper's stasis on brakes and hangs in the air,
    // harmless, a ring turning round it, until its shooter lets them all go at the cursor -- or five
    // seconds pass and it fades. ai[0]: which of the two it is in; ai[1]: how far it goes before it
    // hangs, then how long it waits to leave (they go one after another).
    public class VortexLance : GunRound
    {
        private static readonly Color Vortex = new(80, 255, 200);

        protected override Color Hue => Vortex;
        protected override Color Tail => new Color(20, 120, 110) * 0.4f;
        protected override int Width => 3;
        protected override float Length => 160f;
        protected override int Trail => 16;

        public const float Hanging = 1f, LetGo = 2f;

        private const int BrakeUpdates = 26;        // two updates a tick
        private const float LetGoSpeed = 24f;

        private Vector2 from, way;
        private float brakes;
        private int hung;

        public bool Hangs => Projectile.ai[0] == Hanging;
        private bool Waits => Projectile.ai[0] == LetGo && Projectile.ai[1] > 0f;

        // The owner's client, as it leaves the barrel: it will hang this far ahead.
        public static void Hang(Projectile round, float distance)
        {
            round.ai[0] = Hanging;
            round.ai[1] = distance;
            round.netUpdate = true;
        }

        // The owner's client: off it goes to a point, after a short wait of its own.
        public static void Release(Projectile round, Vector2 to, int wait)
        {
            round.ai[0] = LetGo;
            round.ai[1] = wait;
            round.velocity = (to - round.Center).SafeNormalize(Vector2.UnitX) * LetGoSpeed;
            round.timeLeft = 240;
            round.netUpdate = true;
        }

        public override bool ShouldUpdatePosition() => !Hangs && !Waits;

        public override bool? CanDamage() => Hangs || Waits ? false : null;

        public override void AI()
        {
            // a called shot (Dead Eye) has somewhere to be: it never hangs
            if (Hangs && Projectile.TryGetGlobalProjectile(out WeakPointGlobalProjectile shot) && shot.Homing)
            {
                Projectile.ai[0] = 0f;
            }

            if (Hangs)
            {
                Still();
                return;
            }

            if (Waits)
            {
                Projectile.ai[1]--;
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

                if (Projectile.ai[1] <= 0f)
                {
                    ShotFx.Twinkle(Projectile.Center, Color.White, 3, 8);
                    SoundEngine.PlaySound(SoundID.Item12 with { Pitch = 0.5f, Volume = 0.25f, MaxInstances = 9 }, Projectile.Center);
                }

                return;
            }

            base.AI();
        }

        private void Still()
        {
            if (hung == 0)
            {
                from = Projectile.Center;
                way = Projectile.velocity.SafeNormalize(Vector2.UnitX);
                brakes = Projectile.ai[1];
                Projectile.rotation = way.ToRotation() + MathHelper.PiOver2;

                // short of the first wall
                for (float d = 8f; d <= brakes; d += 8f)
                {
                    if (Collision.SolidCollision(from + way * d - new Vector2(4f), 8, 8))
                    {
                        brakes = d - 8f;
                        break;
                    }
                }

                if (!Main.dedServ)
                {
                    ShotFx.Muzzle(Projectile, Vortex, 3, 22f);
                }
            }

            hung++;
            float t = MathHelper.Clamp(hung / (float)BrakeUpdates, 0f, 1f);
            float gone = 1f - (1f - t) * (1f - t) * (1f - t);
            Projectile.Center = from + way * brakes * gone + new Vector2(0f, t < 1f ? 0f : (float)System.Math.Sin(hung * 0.05f + Projectile.identity) * 1.5f);

            // they turn to look where their shooter looks (on the shooter's screen)
            if (t >= 1f && Projectile.owner == Main.myPlayer)
            {
                float want = (Main.MouseWorld - Projectile.Center).ToRotation() + MathHelper.PiOver2;
                Projectile.rotation += MathHelper.WrapAngle(want - Projectile.rotation) * 0.08f;
            }

            Lighting.AddLight(Projectile.Center, Vortex.ToVector3() * 0.3f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (!Hangs && !Waits)
            {
                return base.PreDraw(ref lightColor);
            }

            float t = MathHelper.Clamp(hung / (float)BrakeUpdates, 0f, 1f);
            float left = MathHelper.Clamp(Projectile.timeLeft / 90f, 0.25f, 1f);

            if (t < 1f)
            {
                ShotFx.Ribbon(Projectile, Vortex, Tail, 2, 0.6f * (1f - t), 90f);
            }

            ShotFx.Halo(Projectile.Center, Vortex, 1, 0.35f * left);

            // the ring that holds it: eight beads, going round
            ArtCells.Begin();
            float spin = hung * 0.045f + Projectile.identity;

            for (int i = 0; i < 8; i++)
            {
                Vector2 bead = (spin + i * MathHelper.PiOver4).ToRotationVector2() * (11f * t);
                Color color = i % 4 == 0 ? Color.White : Vortex;
                ArtCells.Dot(Projectile.Center + bead, new Color(color.R, color.G, color.B, (byte)0));
            }

            ArtCells.End(Color.White, Color.Transparent, 0.75f * left);
            Body(Projectile, hung / 2, Color.White * left);
            return false;
        }

        public override void Fly(Projectile p, int age, bool heavy, Color ammo)
        {
            base.Fly(p, age, heavy, ammo);

            if (!Main.dedServ && age % 4 == 0)
            {
                Vector2 side = Forward(p).RotatedBy(MathHelper.PiOver2) * (age % 8 == 0 ? 1f : -1f);
                ParticleSystem.Spawn(new PixelParticle(p.Center, side * 1.2f, Vortex, 16));
            }
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ParticleBursts.Ring(p.Center, Vortex, 4f, 24f, 14, 1);
            ShotFx.Cone(p.Center, -p.velocity, Vortex, 5, 4f, 0.8f);
        }
    }
}
