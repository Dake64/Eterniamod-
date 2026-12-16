using Microsoft.Xna.Framework;

using Eternia.Content.Particles;

using Terraria;
using Terraria.ID;

using Eternia.Content.NPCs;

namespace Eternia.Content.Projectiles.Summoner
{
    // Post-mechs Beast Tamer whip. A savage lash that leaves foes bleeding for the pack.
    public class FeralWhipProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 22;

        protected override float RangeMultiplier => 1.2f;

        protected override Color WhipColor => Color.Orange;

        protected override int TagDamage => 16;

        protected override string RequiredSubclass => "Beast Tamer";

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);

            // A real wound (BleedGlobalNPC.OpenBeastWound, 6 a second): until 2026-12-06 this was
            // vanilla's Bleeding, a PLAYER debuff -- on a foe the icon showed and nothing bled.
            if (Projectile.owner == Main.myPlayer)
            {
                BleedGlobalNPC.OpenBeastWound(Mod, target, Projectile.owner, 360);
            }
        }

        // Its own crack (D-065, 2026-12-13): a feral hide lash with a tooth: the crack snaps
        // orange, like a bite.
        private Vector2 lastMotion;

        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
            lastMotion = motion;
        }

        protected override void Crack(Vector2 tip)
        {
            ShotFx.Cone(tip, lastMotion, new Color(255, 160, 60), 4, 5f, 0.35f, 10);
            ParticleBursts.Flash(tip, new Color(255, 200, 120), 1, 2, 6);
        }
    }
}
