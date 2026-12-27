using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Summoner.SummonMoves;
using Eternia.Content.Tech;

namespace Eternia.Content.Projectiles.Summoner
{
    // A sniper platform. Slow and long-ranged, and its railshots punch through a line of enemies.
    // THE SNIPER (D-077, 2026-12-25): it stays far behind you, high up, and lays a red sight on the foe. The sight trembles;
    // when it is still, it fires.
    public class RailDrone : DroneMinion
    {
        private const float SightFrom = 0.35f;

        private Vector2 at;
        private bool aims;
        private float kick;

        public override SuitKind Suit => SuitKind.Rail;
        public override int ShotCooldown => 62;
        protected override Vector2 Bulk => new Vector2(64f, 34f);
        public override float ShotSpeed => 18f;
        public override float Range => 820f;

        // A sniper: it finds a height, stays there for long, and runs its sight along the ground.
        protected override SummonHabit Habit => Manner;
        private static readonly SummonHabit Manner = new() { Far = 210f, Low = 70f, High = 195f, Pace = 2f, Loose = 30f, Least = 110, Most = 260, Floats = 0.4f };
        private const int SweepTicks = 90;
        private const float SightLength = 170f;

        // How far down its barrel points while it does: down, along and up again.
        private float Sweep => 0.5f * (float)Math.Sin(MathHelper.Pi * Through(SweepTicks));

        protected override int ShotType => ModContent.ProjectileType<RailRound>();

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 30;
            Projectile.height = 30;
        }

        private Vector2 Muzzle => Projectile.Center + (at - Projectile.Center).SafeNormalize(Vector2.UnitX) * 29f;

        protected override void Flies(Player player, NPC target)
        {
            int side = player.Center.X < target.Center.X ? -1 : 1;
            Glide(player.Center + new Vector2(side * (92f + 70f * (Rank / 3)), -52f - 38f * (Rank % 3)), MoveSpeed * 1.4f, 0.12f);
            at = target.Center;
            aims = true;
            kick *= 0.86f;
        }

        protected override void Loads(Player player, NPC target)
        {
            Vector2 way = (target.Center + target.velocity * 2f - Projectile.Center).SafeNormalize(Vector2.UnitX);
            Shoot(Projectile.Center + way * 20f, way * ShotSpeed);
            kick = 1f;
            Projectile.velocity -= way * 5f;
            SoundEngine.PlaySound(SoundID.Item67 with { Pitch = 0.2f, Volume = 0.45f }, Projectile.Center);
        }

        // Its barrel is on the foe.
        protected override float Banks(NPC target)
        {
            if (target == null)
            {
                aims = false;
                return base.Banks(target) + Projectile.spriteDirection * Sweep;
            }

            float turn = (target.Center - Projectile.Center).ToRotation();
            int way = target.Center.X >= Projectile.Center.X ? 1 : -1;
            return MathHelper.WrapAngle(turn - (way < 0 ? MathHelper.Pi : 0f)) - way * 0.3f * kick;
        }

        protected override void Behind()
        {
            if (!aims && Sweep > 0.02f)
            {
                Vector2 along = new Vector2(Projectile.spriteDirection, 0f).RotatedBy(Projectile.rotation), gun = Projectile.Center + along * 29f;
                ArtCells.Begin();

                for (float s = 0f; s < SightLength; s += 2f)
                {
                    if ((int)(s / 2f + Main.GameUpdateCount * 0.5f) % 5 != 0)
                    {
                        ArtCells.Dot(gun + along * s, new Color(255, 50, 60) with { A = 0 } * (0.5f * (1f - s / SightLength) * Math.Min(1f, Sweep * 4f)));
                    }
                }

                ArtCells.End(Color.White, Color.Transparent);
                return;
            }

            if (!aims || Charge < SightFrom)
            {
                return;
            }

            // it finds its foe: wide of it at first, and still at the end
            float k = (Charge - SightFrom) / (1f - SightFrom), still = 1f - k;
            float shake = 26f * still * still;
            Vector2 off = new Vector2((float)Math.Sin(Main.GameUpdateCount * 0.41f + Rank), (float)Math.Cos(Main.GameUpdateCount * 0.53f + Rank * 2f)) * shake;
            Vector2 from = Muzzle, to = at + off;
            Color red = new Color(255, 50, 60);
            float far = Vector2.Distance(from, to);
            ArtCells.Begin();

            for (float s = 0f; s < far; s += 2f)
            {
                if (k > 0.9f || (int)(s / 2f + Main.GameUpdateCount * 0.5f) % 5 != 0)
                {
                    ArtCells.Dot(from + (to - from) * (s / far), red with { A = 0 } * (0.3f + 0.5f * k));
                }
            }

            ArtCells.End(Color.White, Color.Transparent);
            ShotFx.Halo(to, red, 1, 0.5f + 0.5f * k);
            ShotFx.Flare(to, new Color(255, 170, 170), k > 0.9f ? 6 : 3, 0.5f + 0.5f * k);
        }

        protected override void Before()
        {
            if (kick > 0.4f)
            {
                ShotFx.Flare(Muzzle, new Color(220, 236, 255), (int)(16f * kick), kick);
                ShotFx.Halo(Muzzle, AssembleRules.SuitColor(Suit), 2, kick);
            }
        }

        protected override void ConfigureShot(Projectile shot) => shot.penetrate = RailDroneKit.Through;
    }
}
