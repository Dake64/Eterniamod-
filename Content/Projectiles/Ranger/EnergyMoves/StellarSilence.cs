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
    // THE STELLAR RAILGUN'S OTHER SHOT (D-077, 2026-12-25): first, everything is quiet. The light of the whole screen goes out and
    // runs to the gun; one thin line says where. Then, once, the blow, from one end of the world to the other.
    //
    // ai[0] where it points.
    public class StellarSilence : EnergyMove
    {
        private static readonly Color White = new Color(255, 255, 255);
        private static readonly Color Gold = new Color(255, 226, 140);
        private static readonly Color Orange = new Color(255, 146, 60);
        private static readonly Color Red = new Color(166, 44, 52);

        private const int Tail = 34;

        protected override int Lasts => StellarRailgun.QuietTicks + Tail;

        private Vector2 Aim => Projectile.ai[0].ToRotationVector2();

        public float Gathered => MathHelper.Clamp(Age / (float)StellarRailgun.QuietTicks, 0f, 1f);

        private int Since => Age - StellarRailgun.QuietTicks;

        public override bool ShouldUpdatePosition() => false;

        public override bool? CanDamage() => Since >= 1 && Since <= 4 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float at = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + Aim * StellarRailgun.BlowReach, StellarRailgun.BlowWide, ref at);
        }

        protected override void Begins() => SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.5f, Pitch = -0.9f }, Projectile.Center);

        protected override void Lives()
        {
            if (Since < 0)
            {
                // put away, or stopped: it is over, and nothing leaves
                if (Mine && (Owner.dead || Owner.CCed || Owner.HeldItem.ModItem is not StellarRailgun))
                {
                    Projectile.Kill();
                    return;
                }

                if (Mine && Since < -12)
                {
                    float to = (Main.MouseWorld - Owner.MountedCenter).ToRotation();
                    Projectile.ai[0] = Utils.AngleTowards(Projectile.ai[0], to, 0.05f);
                    Projectile.netUpdate |= Age % 6 == 0;
                }

                Hold();

                if (!Main.dedServ && Since < -8)
                {
                    // lights from all over the screen
                    Vector2 off = Main.rand.NextVector2CircularEdge(1f, 1f) * Main.rand.NextFloat(160f, 420f);
                    int life = 26;
                    ParticleSystem.Spawn(new PixelParticle(Projectile.Center + off, -off / life, Main.rand.NextBool(3) ? White : Gold, life, 2) { Drag = 1f });
                }

                Lighting.AddLight(Projectile.Center, 0.8f * Gathered, 0.6f * Gathered, 0.3f * Gathered);

                if (Age % 20 == 10)
                {
                    SoundEngine.PlaySound(SoundID.Item15 with { Volume = 0.2f + 0.4f * Gathered, Pitch = -0.8f + 1.2f * Gathered }, Projectile.Center);
                }

                return;
            }

            Hold();

            if (Since == 0)
            {
                SoundEngine.PlaySound(SoundID.Item122 with { Volume = 1f, Pitch = -0.7f }, Projectile.Center);
                SoundEngine.PlaySound(SoundID.Item14 with { Volume = 1f, Pitch = -0.4f }, Projectile.Center);
                SoundEngine.PlaySound(SoundID.Item36 with { Volume = 0.8f, Pitch = -0.5f }, Projectile.Center);
                ShotFx.Punch(Projectile.Center, 11f, 26);
                ShotFx.Cone(Projectile.Center, Aim, Gold, 26, 12f, 0.5f, 24);

                if (Mine)
                {
                    Owner.velocity -= Aim * 8f;
                }

                for (float far = 60f; far < 1500f && !Main.dedServ; far += 46f)
                {
                    Vector2 at = Projectile.Center + Aim * far;
                    ParticleSystem.Spawn(new PixelParticle(at, Aim.RotatedBy(MathHelper.PiOver2) * Main.rand.NextFloatDirection() * 5f + Aim * 3f, Main.rand.NextBool() ? Gold : Orange, 34, 2));
                }
            }

            for (float far = 0f; far < 1600f; far += 90f)
            {
                float left = Projectile.timeLeft / (float)Tail;
                Lighting.AddLight(Projectile.Center + Aim * far, 1.6f * left, 1.2f * left, 0.6f * left);
            }
        }

        private void Hold()
        {
            Vector2 aim = Aim;
            int side = aim.X < 0f ? -1 : 1;
            Owner.ChangeDir(side);
            Owner.itemRotation = MathHelper.WrapAngle(Projectile.ai[0] - (side < 0 ? MathHelper.Pi : 0f));
            Owner.itemAnimation = Math.Max(Owner.itemAnimation, 2);
            Owner.itemTime = Math.Max(Owner.itemTime, 2);
            Projectile.Center = Muzzle(aim);

            if (Since < 0)
            {
                Owner.velocity.X *= 0.9f;
            }
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ShotFx.Twinkle(target.Center, White, 12, 18);
            ParticleBursts.Sparks(target.Center, Gold, 14, 10f, 26);
            ParticleBursts.Ring(target.Center, Orange, 8f, 60f, 16, 3);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 aim = Aim, from = Projectile.Center;

            // the whole screen goes dark, on the screen of the one who does it
            if (Mine)
            {
                float dark = Since < 0 ? 0.72f * Math.Min(1f, Gathered * 1.6f) : 0.72f * Math.Max(0f, 1f - Since / 8f);
                Vector2 screen = new Vector2(Main.screenWidth, Main.screenHeight), middle = Main.screenPosition + screen / 2f;
                Main.EntitySpriteDraw(Terraria.GameContent.TextureAssets.MagicPixel.Value, middle - Main.screenPosition, new Rectangle(0, 0, 1, 1), new Color(4, 4, 16) * dark, 0f, new Vector2(0.5f), screen * 1.6f, Microsoft.Xna.Framework.Graphics.SpriteEffects.None, 0);
            }

            if (Since < 0)
            {
                // one thin line, that runs further and further
                float reach = 1700f * Gathered * Gathered;
                ArtCells.Begin();
                ArtCells.Strip(from, aim, reach, 3f, (s, b) => Math.Abs(b) > 0.9f ? Color.Transparent : (s - Age * 14f) % 90f > -12f && (s - Age * 14f) % 90f < 0f ? White : Glow(Gold, 0.55f + 0.4f * Gathered));

                // rings that close on the mouth, and a light that packs itself there
                for (int i = 0; i < 3; i++)
                {
                    float t = (Age / 34f + i / 3f) % 1f, r = 58f * (1f - t);
                    ArtCells.Band(from, r, r + 2f, 0f, MathHelper.TwoPi, (s, b) => (int)(s * 40f + i) % 5 == 0 ? Color.Transparent : Glow(i == 1 ? White : Gold, t));
                }

                ArtCells.End(Color.White, Color.Transparent);
                ShotFx.Halo(from, Orange, 1 + (int)(3f * Gathered), 0.6f);
                ShotFx.Flare(from, White, 5 + (int)(13f * Gathered), 0.6f + 0.4f * Gathered, diagonal: Age % 6 < 3);
                return false;
            }

            float left = Projectile.timeLeft / (float)Tail, half = StellarRailgun.BlowWide * 0.62f * (float)Math.Pow(left, 1.6) * Math.Min(1f, (Since + 1) / 2f);
            float end = Math.Min(StellarRailgun.BlowReach, 1900f);

            if (half < 0.8f)
            {
                return false;
            }

            ArtCells.Begin();
            ArtCells.Strip(from, aim, end, half + 10f, (s, b) =>
            {
                float mouth = Math.Min(1f, (float)Math.Sqrt(s / 40f)), a = Math.Abs(b);
                float edge = half * mouth * (1f + 0.12f * (float)Math.Sin(s * 0.05f - Since * 2.2f) + 0.07f * (float)Math.Sin(s * 0.13f + Since * 1.4f));
                return a > edge ? Color.Transparent : a < edge * 0.55f ? White : a < edge * 0.75f ? Gold : a < edge * 0.92f ? Orange : Red;
            });

            // the rings it leaves in the air
            for (int i = 0; i < 6; i++)
            {
                Vector2 at = from + aim * (90f + 150f * i);
                float wide = 6f + Since * (2.4f - 0.2f * i), high = half + 12f + Since * 3f;
                Vector2 across = new Vector2(-aim.Y, aim.X);

                for (float a = 0f; a < MathHelper.TwoPi; a += 0.09f)
                {
                    ArtCells.Dot(at + aim * (float)Math.Cos(a) * wide * 0.4f + across * (float)Math.Sin(a) * high, Glow(i % 2 == 0 ? Gold : Orange, left), 1);
                }
            }

            ArtCells.End(Color.White, Color.Transparent);
            ShotFx.Halo(from, Gold, 6, 0.7f * left);
            ShotFx.Flare(from, White, 26, left);
            return false;
        }
    }
}
