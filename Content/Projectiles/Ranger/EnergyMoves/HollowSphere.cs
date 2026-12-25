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
    // MATTER AND ANTIMATTER, TOGETHER (D-077, 2026-12-25): a violet sphere with nothing inside, and nothing where it has been. Through
    // everybody, once each; the foes' shots it touches are not there any more.
    public class HollowSphere : EnergyMove
    {
        private static readonly Color White = new Color(255, 248, 255);
        private static readonly Color Pale = new Color(226, 184, 255);
        private static readonly Color Violet = new Color(150, 74, 246);
        private static readonly Color Deep = new Color(52, 20, 118);
        private static readonly Color Black = new Color(10, 4, 22);

        private const float Radius = 44f;

        protected override int Lasts => AntimatterCannon.HollowTicks;

        protected override int Size => 40;

        private float Grown => Math.Min(1f, Age / 7f) * Math.Min(1f, Projectile.timeLeft / 9f);

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, Radius * Grown + 6f);

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.8f, Pitch = -0.6f }, Projectile.Center);
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.6f, Pitch = -0.5f }, Projectile.Center);
            ParticleBursts.Ring(Projectile.Center, new Color(255, 138, 224), 90f, 10f, 14, 3);
            ParticleBursts.Ring(Projectile.Center, new Color(136, 214, 255), 60f, 10f, 14, 3);
            ParticleBursts.Flash(Projectile.Center, White, 2, 5, 9);
            ShotFx.Punch(Projectile.Center, 5f, 16);
        }

        protected override void Lives()
        {
            Lighting.AddLight(Projectile.Center, 0.9f, 0.5f, 1.4f);

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (Loose(p) && Vector2.Distance(p.Center, Projectile.Center) < Radius + 12f)
                {
                    ParticleBursts.Motes(p.Center, Pale, 4, 8f, 18);

                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        p.Kill();
                    }
                }
            }

            if (!Main.dedServ)
            {
                // the ground and the air come off in its way
                Vector2 off = Main.rand.NextVector2CircularEdge(Radius + 22f, Radius + 22f);
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + off, -off / 13f + Projectile.velocity, Main.rand.NextBool() ? Pale : Violet, 12, 2) { Drag = 1f });
            }

            if (Age % 10 == 1)
            {
                SoundEngine.PlaySound(SoundID.Item15 with { Volume = 0.6f, Pitch = -0.9f }, Projectile.Center);
            }
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ShotFx.Twinkle(target.Center, White, 8, 14, diagonal: true);
            ParticleBursts.Sparks(target.Center, Pale, 10, 7f, 22);
        }

        public override void OnKill(int timeLeft) => ParticleBursts.Ring(Projectile.Center, Pale, 8f, 70f, 18, 2);

        public override bool PreDraw(ref Color lightColor)
        {
            float r = Radius * Grown, time = Age * 0.13f;

            if (r < 3f)
            {
                return false;
            }

            Vector2 at = Projectile.Center, along = Projectile.velocity.SafeNormalize(Vector2.UnitX);
            ShotFx.Halo(at, Violet, 7, 0.45f);

            // what it takes with it: the way it came is dark
            SpellArt.Fill(at - along * r, r * 1.6f, r * 1.6f, (dx, dy) =>
            {
                Vector2 p = new Vector2(dx, dy) - along * r;
                float s = -Vector2.Dot(p, along) / (r * 2.4f), b = Math.Abs(p.X * along.Y - p.Y * along.X) / r;
                float half = 0.8f * (1f - s) + 0.08f * (float)Math.Sin(s * 22f + time * 9f);
                return s < 0f || s > 1f || b > half ? Color.Transparent : b > half - 0.12f ? Glow(Violet, 0.5f * (1f - s)) : Veil(Black, 0.55f * (1f - s));
            });
            SpellArt.Fill(at, r + 6f, r + 6f, (dx, dy) =>
            {
                float d = (float)Math.Sqrt(dx * dx + dy * dy) / r, a = (float)Math.Atan2(dy, dx);
                float edge = 1f + 0.05f * (float)Math.Sin(a * 7f + time * 6f) + 0.03f * (float)Math.Sin(a * 13f - time * 11f);

                if (d > edge)
                {
                    return Color.Transparent;
                }

                // hollow: a thick bright shell, arms that wind in, and black
                float arm = (float)Math.Sin(a * 3f + (float)Math.Log(d + 0.08f) * 5f + time * 8f);
                return d > edge - 0.07f ? White : d > 0.8f ? Pale : d > 0.62f ? arm > 0.1f ? Pale : Violet : d > 0.34f ? arm > 0.55f ? Violet : Deep : Black;
            }, 0.97f);
            ShotFx.Flare(at, White, 9, 0.9f * Grown, diagonal: Age % 8 < 4);
            return false;
        }
    }
}
