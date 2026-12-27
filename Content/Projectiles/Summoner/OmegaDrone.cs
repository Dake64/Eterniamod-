using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Buffs;
using Eternia.Content.Players;
using Eternia.Content.Progression;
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
        protected override float Slots => SummonSize.Large;
        public override float ShotSpeed => 16f;
        public override float Range => 780f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 34;
            Projectile.height = 34;
        }

        // (it has a post of its own: the wedge)
        protected override SummonHabit Habit => null;

        // Where you stay, the wedge flies its round over you, one wing after the one ahead.
        private const float RoundWide = 210f;
        private const float RoundTall = 40f;
        private const float RoofHigh = 224f; // (under a roof, lower)
        private const float RoundPace = 0.0125f;

        protected override Vector2 Station(Player player)
        {
            int wing = (Rank + 1) / 2, side = Rank % 2 == 0 ? 1 : -1;
            SummonCampPlayer file = player.GetModPlayer<SummonCampPlayer>();

            if (file.Camped)
            {
                // (never one in front of another, not even where they turn: a wing's height apart)
                float turn = Main.GameUpdateCount * RoundPace - 0.3f * wing, apart = wing == 0 ? 0f : side * (18f + 28f * wing);
                float low = MathHelper.Clamp(file.Headroom(RoofHigh) / RoofHigh, 0.5f, 1f);
                return player.Center + new Vector2(RoundWide * (float)Math.Cos(turn), low * (-176f - 14f * (Ranks / 2) + apart - RoundTall * (float)Math.Sin(turn)));
            }

            // the leader goes over where you were a moment ago, and each wing a moment after the one ahead
            Vector2 way = file.Past(6 + 5 * wing);
            return way + new Vector2(-file.Facing * 50f * wing, -172f + side * 34f * wing + 4f * (float)Math.Sin(Main.GameUpdateCount * 0.05f + Rank));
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
