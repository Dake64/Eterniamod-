using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Summoner.WhipMoves;

namespace Eternia.Content.Projectiles.Summoner
{
    // The Advanced Summoner's endgame whip. Mark one foe and the entire legion erases it.
    public class LegionWhipProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 32;

        protected override float RangeMultiplier => 2.2f;

        protected override Color WhipColor => new Color(190, 140, 255);

        protected override int TagDamage => 24;

        protected override string RequiredSubclass => "Advanced Summoner";

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);

            target.AddBuff(BuffID.ShadowFlame, 240);
        }

        // THE CHARGE (D-077, 2026-12-25; Rider and his army): where it cracks, a rider comes out behind you and charges along
        // it; on the last lash of the round (ai[1]) a whole row does (WhipMoves.LegionRider).
        protected override void AtTheCrack(Vector2 tip, Vector2 along)
        {
            Vector2 aim = Projectile.velocity.SafeNormalize(Vector2.UnitX * Owner.direction), side = new Vector2(-aim.Y, aim.X);
            bool row = (int)Projectile.ai[1] >= LegionLash.RowEvery;
            int riders = row ? LegionLash.Row : 1;

            for (int i = 0; i < riders; i++)
            {
                // a wedge: the first ahead, the rest behind it on both sides, and none of them under the ground
                float lane = row ? (i % 2 == 0 ? 1f : -1f) * ((i + 1) / 2) * 13f : 0f;
                Send<LegionRider>(Owner.MountedCenter - aim * 74f + side * lane - new Vector2(0f, row ? 24f * System.Math.Abs(aim.X) : 0f), aim * 15f, LegionLash.RiderShare, (i + 1) / 2 * 3);
            }

            if (row)
            {
                SoundEngine.PlaySound(SoundID.Item129 with { Pitch = -0.4f, Volume = 0.7f }, Owner.Center);
            }
        }

        // Its own crack (D-065, 2026-12-13): the legion's lilac blade: sparks off it, and the crack
        // is a cross of light.
        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
            ParticleSystem.Spawn(new SparkParticle(tip, motion * 0.1f, new Color(240, 224, 255), 10));
        }

        protected override void Crack(Vector2 tip)
        {
            ShotFx.Twinkle(tip, new Color(240, 224, 255), 5, 16);
            ParticleBursts.Ring(tip, WhipColor, 2f, 18f, 12, 1);
        }
    }
}
