using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Particles;
using Eternia.Content.Players;

namespace Eternia.Content.Projectiles.Summoner
{
    // Early pre-Hardmode whip. Open to any Summoner (the Beast Tamer does not exist yet).
    public class LeatherWhipProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 16;

        protected override float RangeMultiplier => 0.9f;

        protected override Color WhipColor => Color.SaddleBrown;

        protected override int TagDamage => 3;

        // The foe the lasso caught (D-077, WhipMoves.LeatherLasso): the first lash on it bites.
        private bool bit;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);
            bit = Owner.GetModPlayer<WhipMovePlayer>().Roped(target);

            if (bit)
            {
                modifiers.SourceDamage *= LeatherLash.RopedShare;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);

            if (!bit)
            {
                return;
            }

            Owner.GetModPlayer<WhipMovePlayer>().LetLoose();
            ShotFx.Twinkle(target.Center, new Color(255, 236, 200), 5, 14, diagonal: true);
            ShotFx.Shards(target.Center, new Color(176, 112, 58), 6, 3f, 0.2f, 24, glowing: false);
            SoundEngine.PlaySound(SoundID.Item153 with { Pitch = 0.1f, Volume = 0.8f }, target.Center);
        }

        // Its own crack (D-065, 2026-12-13): a leather popper: no trail, and the crack is a sharp
        // pop of dust.
        // No trail: only the crack.
        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
        }

        protected override void Crack(Vector2 tip)
        {
            ParticleBursts.Flash(tip, new Color(255, 240, 220), 1, 2, 5);
            ParticleBursts.Puff(tip, new Color(170, 130, 90), 3, 20);
        }
    }
}
