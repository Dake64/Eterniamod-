using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Players;
using Eternia.Content.Tech;

namespace Eternia.Content.Projectiles.Summoner
{
    // A rapid-fire platform. Weaker shots, but it never stops chattering.
    // THE STRAFING RUN (D-077, 2026-12-25; the gunship's pass): it waits at one side of the foe while its magazine fills
    // (RepeaterDroneKit.Magazine), dives across over it emptying it all, and turns at the other side.
    // ai[1]: the side it is going to; its engineer's client turns it, when it is full.
    public class RepeaterDrone : DroneMinion
    {
        private const float Side = 190f;
        private const int Every = 3;

        private int flash;

        public override SuitKind Suit => SuitKind.Repeater;
        public override int ShotCooldown => 26;
        protected override Vector2 Bulk => new Vector2(62f, 42f);
        public override float ShotSpeed => 12f;
        public override float Range => 600f;

        // It cannot keep still: long passes from side to side, and a roll at the end of one.
        protected override SummonHabit Habit => Manner;
        private static readonly SummonHabit Manner = new() { Far = 240f, Low = 50f, High = 190f, Pace = 3.4f, Loose = 24f, Least = 24, Most = 70 };
        private const int RollTicks = 28;

        protected override int Magazine => RepeaterDroneKit.Magazine;

        protected override void Loads(Player player, NPC target) => Store(Magazine * 2);

        protected override void Flies(Player player, NPC target)
        {
            if (Projectile.ai[1] == 0f)
            {
                Projectile.ai[1] = Projectile.Center.X < target.Center.X ? -1f : 1f;
            }

            int side = Projectile.ai[1] < 0f ? -1 : 1;
            float x = Projectile.Center.X - target.Center.X, near = 1f - MathHelper.Clamp(Math.Abs(x) / Side, 0f, 1f);
            float high = target.height / 2f + 118f + 40f * (Rank % 3) - 62f * near * near;
            Vector2 to = new Vector2(target.Center.X + side * (Side + 26f * (Rank % 3) + 30f * (Rank / 3)), target.Center.Y - high);
            float left = Math.Abs(to.X - Projectile.Center.X);

            // it crosses at one speed, and brakes at the end
            Vector2 way = left > 60f ? new Vector2(Math.Sign(to.X - Projectile.Center.X) * 12f, MathHelper.Clamp((to.Y - Projectile.Center.Y) * 0.2f, -9f, 9f)) : (to - Projectile.Center) * 0.14f;
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, way, 0.24f);
            Face = left > 60f ? Math.Sign(to.X - Projectile.Center.X) : -side;

            if (!Mine)
            {
                return;
            }

            if (left < 40f && Stored >= Magazine)
            {
                Projectile.ai[1] = -side;
                Projectile.netUpdate = true;
            }

            if (left > 60f && Math.Abs(x) < 150f && Unload(Every))
            {
                Vector2 gun = Projectile.Center + new Vector2(Face * 20f, 8f);
                Shoot(gun, (target.Center + target.velocity * 5f - gun).SafeNormalize(Vector2.UnitY).RotatedByRandom(0.05f) * ShotSpeed);
                flash = 3;
                SoundEngine.PlaySound(SoundID.Item11 with { Pitch = 0.5f, Volume = 0.35f }, gun);
            }
        }

        protected override float Banks(NPC target) => MathHelper.Clamp(Projectile.velocity.X * 0.035f, -0.45f, 0.45f) +
            MathHelper.TwoPi * Projectile.spriteDirection * MathHelper.SmoothStep(0f, 1f, Through(RollTicks));

        protected override void Before()
        {
            if (flash > 0)
            {
                flash--;
                ShotFx.Flare(Projectile.Center + new Vector2(Projectile.spriteDirection * 26f, 9f), new Color(255, 226, 150), 5, 0.9f);
            }
        }
    }
}
