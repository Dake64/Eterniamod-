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
    // THE SINGULARITY RIFLE'S HUNGER (D-077, 2026-12-25): a hole at the cursor that swallows what the foes shoot. When it is
    // full, or tired, it gives it all back, to wherever the cursor is.
    //
    // ai[1] what it has eaten, as its shooter counts it.
    public class HungryHole : EnergyMove
    {
        private static readonly Color White = new Color(255, 250, 240);
        private static readonly Color Gold = new Color(255, 206, 128);
        private static readonly Color Amber = new Color(238, 122, 60);
        private static readonly Color Violet = new Color(126, 58, 176);
        private static readonly Color Black = new Color(6, 3, 12);

        private readonly bool[] taken = new bool[Main.maxProjectiles + 1];
        private int gulp;

        protected override int Lasts => SingularityRifle.HoleTicks;

        public override bool? CanDamage() => false;

        public override bool ShouldUpdatePosition() => false;

        private float Radius => 13f + 1.5f * State;

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item113 with { Volume = 0.7f, Pitch = -0.7f }, Projectile.Center);
            ParticleBursts.Ring(Projectile.Center, Gold, 100f, 10f, 20, 3);
        }

        protected override void Lives()
        {
            gulp = Math.Max(0, gulp - 1);
            Lighting.AddLight(Projectile.Center, 0.7f, 0.45f, 0.4f);

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (!Loose(p))
                {
                    taken[i] = false;
                    continue;
                }

                Vector2 to = Projectile.Center - p.Center;
                float away = to.Length();

                if (away > SingularityRifle.HoleReach || State >= SingularityRifle.HoleMost && away > 60f)
                {
                    continue;
                }

                // it bends their way, and its mouth is the end of it (both are the server's to do)
                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    p.velocity = Vector2.Lerp(p.velocity, to / Math.Max(1f, away) * Math.Max(9f, p.velocity.Length()), 0.2f);
                    p.netUpdate |= Age % 6 == 0;
                }

                if (away < 34f + p.width / 2f && !taken[i])
                {
                    taken[i] = true;
                    gulp = 8;
                    SoundEngine.PlaySound(SoundID.Item2 with { Volume = 0.5f, Pitch = -0.6f, MaxInstances = 3 }, Projectile.Center);
                    ParticleBursts.Motes(p.Center, Gold, 5, 8f, 18);

                    if (Mine)
                    {
                        State = Math.Min(SingularityRifle.HoleMost, State + 1f);
                        Projectile.netUpdate = true;
                    }

                    if (Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        p.Kill();
                    }
                }
            }

            if (Mine && State >= SingularityRifle.HoleMost && Projectile.timeLeft > 16)
            {
                Projectile.timeLeft = 16;
                Projectile.netUpdate = true;
            }

            if (!Main.dedServ && Age % 2 == 0)
            {
                Vector2 off = Main.rand.NextVector2CircularEdge(70f, 70f);
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + off, -off / 20f + off.RotatedBy(MathHelper.PiOver2) / 24f, Main.rand.NextBool() ? Gold : Violet, 18, 2) { Drag = 1f });
            }
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item38 with { Volume = 0.7f, Pitch = -0.3f }, Projectile.Center);
            ParticleBursts.Flash(Projectile.Center, White, 1, 4, 9);
            ParticleBursts.Ring(Projectile.Center, Gold, 8f, 80f, 18, 3);

            if (!Mine)
            {
                return;
            }

            int back = SingularityRifle.HoleLeast + (int)State;
            Vector2 way = (Main.MouseWorld - Projectile.Center).SafeNormalize(Vector2.UnitX * Owner.direction);

            for (int i = 0; i < back; i++)
            {
                float off = (i - (back - 1) / 2f) * 0.11f;
                Send<SpatMatter>(Projectile.Center + way.RotatedBy(off * 2f) * 12f, way.RotatedBy(off) * (15f + 1.2f * (i % 3)), SingularityRifle.SpitShare, i);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // seen nearly from its side: the bright disc before it, the same disc bent over the top of it, and nothing in the middle
            float open = Math.Min(1f, Age / 10f) * Math.Min(1f, Projectile.timeLeft / 8f), r = Math.Max(2f, Radius * open + (gulp > 4 ? 3f : 0f)), time = Age * 0.12f;
            Vector2 at = Projectile.Center;
            ShotFx.Halo(at, Amber, 4, 0.35f);
            SpellArt.Fill(at, r * 2.9f, r * 2f, (dx, dy) =>
            {
                float d = (float)Math.Sqrt(dx * dx + dy * dy) / r, tilt = dy - dx * 0.16f;
                float disc = (float)Math.Sqrt(dx * dx + tilt * tilt * 26f) / r, a = (float)Math.Atan2(tilt * 5f, dx);
                float swirl = (float)Math.Sin(a * 2f + disc * 4f - time * 7f);

                // the disc in front
                if (tilt > 0f && disc > 1.05f && disc < 2.8f || disc > 1.5f && disc < 2.8f)
                {
                    return disc < 1.5f ? White : disc < 2f ? swirl > 0.2f ? White : Gold : disc < 2.4f ? swirl > 0.3f ? Gold : Amber : swirl > 0.2f ? Violet : Color.Transparent;
                }

                if (d < 1f)
                {
                    return Black;
                }

                // the disc behind it, bent over
                return d < 1.16f ? White : d < 1.42f ? Gold : d < 1.6f && swirl > -0.2f ? Amber : Color.Transparent;
            }, 0.98f);

            // what it holds goes round it
            ArtCells.Begin();

            for (int i = 0; i < (int)State; i++)
            {
                float a = time * 1.6f + MathHelper.TwoPi * i / Math.Max(1f, State);
                ArtCells.Dot(at + new Vector2((float)Math.Cos(a) * r * 2.2f, (float)Math.Sin(a) * r * 1.5f), White, 2);
            }

            ArtCells.End(Color.White, Violet);
            return false;
        }
    }
}
