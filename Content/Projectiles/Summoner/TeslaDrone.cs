using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Buffs;
using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Guardian;
using Eternia.Content.Projectiles.Summoner.SummonMoves;
using Eternia.Content.Tech;

namespace Eternia.Content.Projectiles.Summoner
{
    // The best pre-Hardmode build. Its bolts electrify what they hit.
    // THE ELECTRIC FENCE (D-077, 2026-12-25; the tesla coils of every base): two of them stand at the ends of a wire, one
    // over the foe and one under it, and send their current through it in turn: whatever is on it is struck. One alone
    // earths its wire on the ground. While you hold the kit the fence stands at your cursor and goes where you take it.
    // ai[1], ai[2]: where its engineer wants it (0, 0: on the foe).
    public class TeslaDrone : DroneMinion
    {
        private bool wired;
        private Vector2 end;

        public override SuitKind Suit => SuitKind.Tesla;
        public override int ShotCooldown => 38;
        protected override Vector2 Bulk => new Vector2(44f, 52f);
        public override float ShotSpeed => 12f;
        public override float Range => 640f;

        // It drifts, and when another is near a current runs from one to the other: they are testing the wire.
        protected override SummonHabit Habit => Manner;
        private static readonly SummonHabit Manner = new() { Far = 170f, Low = 20f, High = 160f, Pace = 1.8f, Loose = 26f, Least = 30, Most = 120 };
        private const int TestTicks = 14;
        private const float TestReach = 210f;

        protected override int ShotType => ModContent.ProjectileType<FencePulse>();

        // The other post, or null: it is the last, and alone.
        private Projectile Partner => Fleet.Member(Type, Rank % 2 == 0 ? Rank + 1 : Rank - 1);

        protected override void Flies(Player player, NPC target)
        {
            Steer(player);
            Vector2 middle = Projectile.ai[1] != 0f || Projectile.ai[2] != 0f ? new Vector2(Projectile.ai[1], Projectile.ai[2]) : target.Center + target.velocity;
            Projectile partner = Partner;
            int pair = Rank / 2;

            // each pair leans its own way, so two fences cross
            Vector2 up = -Vector2.UnitY.RotatedBy(pair == 0 ? 0.16f : (pair % 2 == 0 ? 1f : -1f) * (0.4f + 0.36f * ((pair + 1) / 2)));
            float half = MathHelper.Clamp(target.height / 2f + 62f, 78f, 170f);
            Vector2 post = middle + up * (partner == null || Rank % 2 == 0 ? half : -half);

            // (the lower one never goes into the floor)
            float? floor = ShieldGround.Floor(post.X, middle.Y, 0, 14);

            if (floor != null && post.Y > floor - 16f && middle.Y < floor)
            {
                post.Y = floor.Value - 16f;
            }

            Glide(post, MoveSpeed * 1.9f, 0.3f);
            wired = Vector2.DistanceSquared(Projectile.Center, post) < 60f * 60f;
            end = partner != null ? partner.Center : new Vector2(Projectile.Center.X - up.X * 40f, ShieldGround.Floor(Projectile.Center.X, Projectile.Center.Y, 0, 16) ?? middle.Y + half);
        }

        private void Steer(Player player)
        {
            if (!Mine)
            {
                return;
            }

            Vector2 to = Vector2.Zero;

            if (player.HeldItem?.ModItem is TeslaDroneKit && !player.mouseInterface)
            {
                to = Main.MouseWorld;
                Vector2 from = to - player.Center;

                if (from.Length() > TeslaDroneKit.SteerReach)
                {
                    to = player.Center + Vector2.Normalize(from) * TeslaDroneKit.SteerReach;
                }
            }

            if (Vector2.DistanceSquared(to, new Vector2(Projectile.ai[1], Projectile.ai[2])) < 36f)
            {
                return;
            }

            Projectile.ai[1] = to.X;
            Projectile.ai[2] = to.Y;
            Projectile.netUpdate |= Main.GameUpdateCount % 6 == 0 || to == Vector2.Zero;
        }

        protected override void Loads(Player player, NPC target)
        {
            if (!wired)
            {
                // it is not there yet: the shot waits
                Projectile.ai[0] = ShotCooldown - 4f;
                return;
            }

            Shoot(Projectile.Center, Vector2.Zero);
            SoundEngine.PlaySound(SoundID.Item93 with { Pitch = 0.1f, Volume = 0.25f }, Projectile.Center);
        }

        protected override float Banks(NPC target) => 0f;

        // The wire, always there, thin: it only bites when a current goes through it.
        protected override void Behind()
        {
            if (!wired || Projectile.velocity.LengthSquared() > 200f)
            {
                return;
            }

            Projectile partner = Partner;

            if (partner == null || Rank % 2 == 0)
            {
                Color tone = AssembleRules.SuitColor(Suit);
                int seed = Projectile.identity * 11 + (int)(Main.GameUpdateCount / 4) * 17;
                ShotFx.Arc(Projectile.Center, end, tone, 5f, seed, 0.5f, 1);

                if (partner == null)
                {
                    ShotFx.Halo(end, tone, 1, 0.4f);
                }
            }
        }

        protected override void Before()
        {
            if (Antic is >= 0 and < TestTicks && Partner is Projectile other && Vector2.DistanceSquared(other.Center, Projectile.Center) < TestReach * TestReach)
            {
                Color tone = AssembleRules.SuitColor(Suit);
                float k = (float)Math.Sin(MathHelper.Pi * (Antic + 1f) / (TestTicks + 1f));
                ShotFx.Arc(Projectile.Center, other.Center, tone, 8f, Projectile.identity * 11, k * 0.7f, 2);
                ShotFx.Halo(other.Center, tone, 1, k * 0.5f);
            }

            if (Charge > 0.75f)
            {
                ShotFx.Halo(Projectile.Center - new Vector2(0f, 16f), AssembleRules.SuitColor(Suit), 2, (Charge - 0.75f) * 2.4f);
            }
        }

        protected override void ConfigureShot(Projectile shot)
        {
            shot.ai[1] = end.X;
            shot.ai[2] = end.Y;
            shot.netUpdate = true;

            if (shot.ModProjectile is DroneLaser laser)
            {
                // The mod's Electrified (8 defense off): vanilla's is a PLAYER debuff and did
                // nothing to a foe until 2026-12-06.
                laser.DebuffType = ModContent.BuffType<Electrified>();
                laser.DebuffTime = 120;
            }
        }
    }
}
