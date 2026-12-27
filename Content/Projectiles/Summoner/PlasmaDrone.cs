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
    // First Hardmode build. Heavy plasma bolts that set targets ablaze.
    // THE BOMBERS (D-077, 2026-12-25; the carpet of bombs): they fly in file high over the foe behind their leader, and
    // let their bombs of plasma fall in a row on it (PlasmaDroneKit.Bombs each). Then they turn and come back.
    // ai[1]: the side it is going to; its engineer's client turns it.
    public class PlasmaDrone : DroneMinion
    {
        private const float Side = 200f;

        public override SuitKind Suit => SuitKind.Plasma;
        public override int ShotCooldown => 40;
        protected override Vector2 Bulk => new Vector2(64f, 42f);
        public override float ShotSpeed => 13f;
        public override float Range => 680f;

        // A bomber on patrol: wide, slow turns, hardly ever stopping.
        protected override SummonHabit Habit => Manner;
        private static readonly SummonHabit Manner = new() { Far = 260f, Low = 60f, High = 195f, Pace = 2.6f, Loose = 38f, Least = 8, Most = 50 };

        protected override int ShotType => ModContent.ProjectileType<PlasmaBomb>();

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 30;
            Projectile.height = 30;
        }

        protected override int Magazine => PlasmaDroneKit.Bombs;

        // The file goes when its leader does.
        private bool Goes(int side) => Rank == 0 ? Stored >= Magazine : Stored > 0 && Fleet.Member(Type, 0)?.ai[1] == -side;

        protected override void Loads(Player player, NPC target) => Store(Magazine * 2);

        protected override void Flies(Player player, NPC target)
        {
            if (Projectile.ai[1] == 0f)
            {
                Projectile.ai[1] = player.Center.X < target.Center.X ? -1f : 1f;
            }

            int side = Projectile.ai[1] < 0f ? -1 : 1;
            float x = Projectile.Center.X - target.Center.X;

            // in file: the ones behind wait, and go, a length back
            float back = Rank * Math.Min(66f, 330f / Ranks);
            Vector2 to = target.Center + new Vector2(side * (Side + back), -150f - target.height / 2f - 14f * (Rank % 2));
            float left = Math.Abs(to.X - Projectile.Center.X);
            Vector2 way = left > 70f ? new Vector2(Math.Sign(to.X - Projectile.Center.X) * 10.5f, MathHelper.Clamp((to.Y - Projectile.Center.Y) * 0.14f, -8f, 8f)) : (to - Projectile.Center) * 0.13f;
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, way, 0.2f);
            Face = left > 70f ? Math.Sign(to.X - Projectile.Center.X) : -side;

            if (!Mine)
            {
                return;
            }

            if (left < 60f && Goes(side))
            {
                Projectile.ai[1] = -side;
                Projectile.netUpdate = true;
            }

            if (left > 70f && Math.Abs(x) < 120f && Unload(6))
            {
                // it falls as a stone does, and lands on the foe
                Vector2 bay = Projectile.Center + new Vector2(0f, 14f), away = target.Center - bay;
                float time = MathHelper.Clamp((float)Math.Sqrt(Math.Max(20f, away.Y) * 2f / PlasmaBomb.Gravity) * 0.8f, 10f, 46f);
                away += target.velocity * time;
                Shoot(bay, new Vector2(away.X / time, away.Y / time - PlasmaBomb.Gravity * time / 2f));
                SoundEngine.PlaySound(SoundID.Item61 with { Pitch = 0.3f, Volume = 0.35f }, bay);
            }
        }

        protected override void ConfigureShot(Projectile shot)
        {
            if (shot.ModProjectile is DroneLaser laser)
            {
                laser.DebuffType = BuffID.OnFire;
                laser.DebuffTime = 180;
            }
        }
    }
}
