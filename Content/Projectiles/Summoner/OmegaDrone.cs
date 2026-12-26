using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Buffs;
using Eternia.Content.Projectiles.Summoner.SummonMoves;
using Eternia.Content.Tech;

namespace Eternia.Content.Projectiles.Summoner
{
    // The engineer's masterpiece. Relentless fire, long reach, piercing bolts -- a full fleet of
    // these is the Tech Summoner's endgame.
    // THE SQUADRON (D-077, 2026-12-25): they fly in a wedge over you, one on each wing of the one ahead, and on your word
    // they lock together into one warship (SummonMoves.OmegaWarship).
    public class OmegaDrone : DroneMinion
    {
        public override SuitKind Suit => SuitKind.Omega;
        public override int ShotCooldown => 24;
        protected override Vector2 Bulk => new Vector2(64f, 40f);
        public override float ShotSpeed => 16f;
        public override float Range => 780f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 34;
            Projectile.height = 34;
        }

        protected override Vector2 Station(Player player)
        {
            int wing = (Rank + 1) / 2, side = Rank % 2 == 0 ? 1 : -1;
            return player.Center + new Vector2(player.direction * (52f - 50f * wing), -150f + side * 34f * wing + 4f * (float)Math.Sin(Main.GameUpdateCount * 0.05f + Rank));
        }

        // To its place in the ship, and there it stays.
        protected override bool Called(Player player)
        {
            Projectile ship = Fleet.Ship;

            if (ship?.ModProjectile is not OmegaWarship warship)
            {
                return false;
            }

            Vector2 to = warship.Berth(Rank) + ship.velocity;
            Projectile.velocity = (to - Projectile.Center) * (Vector2.DistanceSquared(Projectile.Center, to) < 30f * 30f ? 1f : 0.2f);
            Projectile.spriteDirection = ship.spriteDirection;
            Projectile.rotation = ship.rotation;
            Projectile.ai[0] = 0f;
            return true;
        }

        protected override void ConfigureShot(Projectile shot)
        {
            shot.penetrate = 2;
            shot.scale = 1.2f;

            if (shot.ModProjectile is DroneLaser laser)
            {
                // The mod's Electrified (8 defense off): vanilla's is a PLAYER debuff and did
                // nothing to a foe until 2026-12-06.
                laser.DebuffType = ModContent.BuffType<Electrified>();
                laser.DebuffTime = 180;
            }
        }
    }
}
