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
    // THE NEUTRON LAUNCHER'S STAR (D-077, 2026-12-25): a thing so heavy that it stays where it is put and the light foes go round IT. The
    // launcher's own stars fall into it and it grows heavier; and at the end, all of it, on itself.
    //
    // ai[1] the stars it has swallowed.
    public class HeavyStar : EnergyMove
    {
        private static readonly Color White = new Color(250, 254, 255);
        private static readonly Color Pale = new Color(178, 216, 255);
        private static readonly Color Blue = new Color(78, 112, 226);
        private static readonly Color Deep = new Color(24, 30, 88);

        private const int Flight = 26;
        private const float CallsFrom = 190f;

        private float shown;

        protected override int Lasts => NeutronLauncher.StarTicks;

        protected override int Size => 26;

        public override bool? CanDamage() => false;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = true;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.velocity = Vector2.Zero;
            return false;
        }

        private float Reach => NeutronLauncher.BlastReach + NeutronLauncher.ReachPerStar * State;

        protected override void Begins() => SoundEngine.PlaySound(SoundID.Item92 with { Volume = 0.7f, Pitch = -0.8f }, Projectile.Center);

        protected override void Lives()
        {
            Projectile.velocity *= Age > Flight ? 0.8f : 0.94f;
            shown = MathHelper.Lerp(shown, State, 0.2f);
            Lighting.AddLight(Projectile.Center, 0.3f, 0.45f, 1f);

            // its own shooter's stars bend to it and fall in
            if (Mine && Age > 8 && State < NeutronLauncher.MostStars)
            {
                int star = ModContent.ProjectileType<Energy.NeutronStar>();

                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    Projectile p = Main.projectile[i];

                    if (!p.active || p.owner != Projectile.owner || p.type != star)
                    {
                        continue;
                    }

                    Vector2 way = Projectile.Center - p.Center;

                    if (way.LengthSquared() > 40f * 40f)
                    {
                        if (way.LengthSquared() < CallsFrom * CallsFrom)
                        {
                            p.velocity = Vector2.Lerp(p.velocity, way.SafeNormalize(Vector2.UnitX) * Math.Max(9f, p.velocity.Length()), 0.22f);
                        }
                    }
                    else
                    {
                        p.Kill();
                        State++;
                        Projectile.netUpdate = true;
                        SoundEngine.PlaySound(SoundID.Item15 with { Volume = 0.7f, Pitch = -0.6f + 0.15f * State }, Projectile.Center);
                        ParticleBursts.Ring(Projectile.Center, Pale, 40f, 6f, 12, 2);
                        break;
                    }
                }
            }

            // round it they go: where they are pushed is across, and a little in
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                Vector2 to = Projectile.Center - npc.Center;

                if (!Light(npc) || to.LengthSquared() > Reach * Reach * 2.4f)
                {
                    continue;
                }

                float away = Math.Max(1f, to.Length());
                Vector2 inward = to / away, across = new Vector2(-inward.Y, inward.X);
                Vector2 want = across * 5.5f + inward * MathHelper.Clamp((away - 58f) * 0.09f, -4f, 6f);
                npc.velocity = Vector2.Lerp(npc.velocity, want, 0.16f + 0.02f * State);
                npc.netUpdate |= Age % 8 == 0;
            }

            if (!Main.dedServ && Age % 2 == 0)
            {
                Vector2 off = Main.rand.NextVector2CircularEdge(Reach * 0.8f, Reach * 0.8f);
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + off, -off / 22f + off.RotatedBy(MathHelper.PiOver2) / 30f, Main.rand.NextBool() ? Pale : Blue, 20, 2) { Drag = 1f });
            }

            if (Projectile.timeLeft == 14)
            {
                SoundEngine.PlaySound(SoundID.Item113 with { Volume = 0.8f, Pitch = -0.4f }, Projectile.Center);
            }
        }

        public override void OnKill(int timeLeft)
        {
            if (Mine)
            {
                Send<EnergyBlast>(Projectile.Center, Vector2.Zero, NeutronLauncher.BlastShare + NeutronLauncher.SharePerStar * State, Reach, EnergyBlast.Neutron);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float last = MathHelper.Clamp(Projectile.timeLeft / 14f, 0f, 1f), grown = Math.Min(1f, Age / 10f) * (0.25f + 0.75f * last);
            float r = (17f + 2.4f * shown) * grown, time = Age * 0.11f;
            Vector2 at = Projectile.Center;
            ShotFx.Halo(at, Blue, 4, 0.35f);
            ArtCells.Begin();

            // the ring, tilted: half of it behind, half before
            Ring(at, r, time, behind: true);
            SpellArt.Cells(at, r, r, (dx, dy) =>
            {
                float d = (float)Math.Sqrt(dx * dx + dy * dy) / Math.Max(1f, r);

                if (d > 1f)
                {
                    return Color.Transparent;
                }

                // a white pole at each end of a turning body
                float lit = -(dx + dy) / (r * 1.5f) + 0.16f * (float)Math.Sin((dy + dx * 0.36f) * 0.42f - time * 4f);
                return d < 0.3f ? White : lit > 0.48f ? White : lit > 0.02f ? Pale : lit > -0.62f ? Blue : Deep;
            });
            Ring(at, r, time, behind: false);

            for (int side = -1; side <= 1; side += 2)
            {
                Vector2 pole = new Vector2(0.34f, -0.94f) * side;
                ArtCells.Line(at + pole * r, at + pole * (r + (10f + 2.4f * shown) * grown * (Age % 6 < 3 ? 1f : 0.8f)), White, 2);
            }

            ArtCells.End(Color.White, Deep);
            return false;
        }

        private void Ring(Vector2 at, float r, float time, bool behind)
        {
            Vector2 along = new Vector2(0.94f, 0.34f), down = new Vector2(-0.34f, 0.94f);

            for (float a = 0f; a < MathHelper.TwoPi; a += 0.05f)
            {
                float s = (float)Math.Sin(a);

                if (s < 0f != behind)
                {
                    continue;
                }

                bool gap = (int)((a + time) * 5f) % 4 == 0;
                Vector2 on = at + along * (float)Math.Cos(a) * (r * 1.62f + 5f) + down * s * (r * 0.4f + 4f);
                ArtCells.Dot(on, gap ? Blue : behind ? Blue : Pale, 2);
            }
        }
    }
}
