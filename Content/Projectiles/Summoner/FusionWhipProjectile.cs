using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Players;

namespace Eternia.Content.Projectiles.Summoner
{
    public class FusionWhipProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 20;

        protected override float RangeMultiplier => 1.05f;

        protected override Color WhipColor => Color.LightSteelBlue;

        protected override int TagDamage => 12;

        protected override string RequiredSubclass => "Advanced Summoner";

        // THE DANCE (D-077, 2026-12-25; Dragon Ball): the foe it strikes is where two of your summons can become one
        // (WhipMovePlayer.OnHitNPCWithProj, WhipMoves.FusionTwins).
        private bool called;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);

            if (called || !Mine)
            {
                return;
            }

            called = true;
            Owner.GetModPlayer<WhipMovePlayer>().Dance(target, FullDamage);

            // two rings that meet: here is where they dance
            ParticleBursts.Ring(target.Center - new Vector2(10f, 0f), new Color(140, 178, 244), 20f, 5f, 14, 1);
            ParticleBursts.Ring(target.Center + new Vector2(10f, 0f), new Color(255, 170, 214), 20f, 5f, 14, 1);
        }

        // Its own crack (D-065, 2026-12-13): beads of pale energy: its tip twinkles, and the crack
        // is a crystal glint.
        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
            ShotFx.Twinkle(tip, new Color(224, 240, 255), 1, 10);
        }

        protected override void Crack(Vector2 tip)
        {
            ShotFx.Twinkle(tip, new Color(224, 240, 255), 4, 16, diagonal: true);
            ParticleBursts.Sparks(tip, WhipColor, 4, 2.5f, 12);
        }
    }
}
