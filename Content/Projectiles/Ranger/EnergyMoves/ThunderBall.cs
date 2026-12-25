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
    // THE TESLA CANNON'S GREAT BALL (D-077, 2026-12-25): slow, and it needs to touch nobody. Whoever it passes by is struck,
    // four at a time, again and again; where it ends, everybody it can see is.
    public class ThunderBall : EnergyMove
    {
        private static readonly Color White = new Color(252, 254, 255);
        private static readonly Color Pale = new Color(186, 224, 255);
        private static readonly Color Blue = new Color(94, 146, 255);
        private static readonly Color Deep = new Color(34, 40, 120);

        private const float Radius = 21f;

        protected override int Lasts => TeslaCannon.BallTicks;

        protected override int Size => 30;

        public override bool? CanDamage() => false;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = true;
        }

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item92 with { Volume = 0.8f, Pitch = -0.5f }, Projectile.Center);
            ParticleBursts.Ring(Projectile.Center, Pale, 8f, 50f, 18, 3);
        }

        protected override void Lives()
        {
            Lighting.AddLight(Projectile.Center, 0.5f, 0.7f, 1.3f);

            if (Age % 7 == 0)
            {
                ShotFx.Crackle(Projectile.Center, Pale, 2, 46f, 7, 7f);
            }

            if (Age % 30 == 1)
            {
                SoundEngine.PlaySound(SoundID.Item15 with { Volume = 0.6f, Pitch = -0.7f }, Projectile.Center);
            }

            if (Mine && Age % TeslaCannon.ZapEvery == 6)
            {
                Zap(TeslaCannon.ZapReach, TeslaCannon.ZapFoes, TeslaCannon.ZapShare);
            }
        }

        // A bolt to each of the nearest foes it sees. On the shooter's client.
        private void Zap(float reach, int most, float share)
        {
            Span<int> struck = stackalloc int[most];

            for (int n = 0; n < most; n++)
            {
                NPC best = null;
                float near = reach * reach;

                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC npc = Main.npc[i];

                    if (!npc.CanBeChasedBy() || struck.Slice(0, n).Contains(i + 1))
                    {
                        continue;
                    }

                    float away = Vector2.DistanceSquared(Vector2.Clamp(Projectile.Center, npc.TopLeft, npc.BottomRight), Projectile.Center);

                    if (away < near && Collision.CanHitLine(Projectile.Center, 1, 1, npc.position, npc.width, npc.height))
                    {
                        near = away;
                        best = npc;
                    }
                }

                if (best == null)
                {
                    break;
                }

                struck[n] = best.whoAmI + 1;
                Send<ThunderArc>(Projectile.Center, Vector2.Zero, share, best.Center.X, best.Center.Y, best.whoAmI + 1f);
            }

            if (struck[0] > 0)
            {
                SoundEngine.PlaySound(SoundID.Item93 with { Volume = 0.45f, Pitch = 0.2f, MaxInstances = 3 }, Projectile.Center);
            }
        }

        public override void OnKill(int timeLeft)
        {
            if (Mine)
            {
                Zap(TeslaCannon.LastReach, TeslaCannon.LastFoes, TeslaCannon.LastShare);
            }

            SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.8f, Pitch = -0.2f }, Projectile.Center);
            ParticleBursts.Flash(Projectile.Center, White, 2, 5, 10);
            ParticleBursts.Ring(Projectile.Center, Blue, 10f, 120f, 22, 3);
            ParticleBursts.Sparks(Projectile.Center, Pale, 18, 8f, 26);
            ShotFx.Crackle(Projectile.Center, Pale, 8, 90f, 14, 10f);
            ShotFx.Punch(Projectile.Center, 4f, 12);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float time = Age * 0.09f, r = Radius * Math.Min(1f, Age / 10f) * (1f + 0.05f * (float)Math.Sin(Age * 0.4f));
            ShotFx.Halo(Projectile.Center, Blue, 4, 0.35f);
            ArtCells.Begin();
            SpellArt.Cells(Projectile.Center, r * 1.3f, r * 1.3f, (dx, dy) =>
            {
                float d = (float)Math.Sqrt(dx * dx + dy * dy) / Math.Max(1f, r), a = (float)Math.Atan2(dy, dx);
                float edge = 1f + 0.07f * (float)Math.Sin(a * 5f + time * 7f) + 0.05f * (float)Math.Sin(a * 9f - time * 9f);

                if (d > edge)
                {
                    return Color.Transparent;
                }

                // the storm inside: veins that wind round a white heart
                float vein = Math.Abs((float)Math.Sin(a * 1.5f + d * 5f - time * 4f) + 0.5f * (float)Math.Sin(a * 4f - d * 7f + time * 6f));
                return d < 0.3f || vein < 0.14f ? White : vein < 0.34f ? Pale : d > 0.86f ? Pale : vein < 0.9f ? Blue : Deep;
            });
            ArtCells.End(Color.White, Deep);
            return false;
        }
    }
}
