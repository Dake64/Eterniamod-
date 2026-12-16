using Microsoft.Xna.Framework;

using Eternia.Content.Particles;

using Terraria;
using Terraria.ID;

using Eternia.Content.NPCs;

namespace Eternia.Content.Projectiles.Summoner
{
    // Evil-biome whip. Tears wounds open -- tagged foes bleed.
    public class BloodfangWhipProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 20;

        protected override float RangeMultiplier => 1.05f;

        protected override Color WhipColor => Color.Crimson;

        protected override int TagDamage => 7;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);

            // A real wound (BleedGlobalNPC.OpenBeastWound, 6 a second): until 2026-12-06 this was
            // vanilla's Bleeding, a PLAYER debuff -- on a foe the icon showed and nothing bled.
            if (Projectile.owner == Main.myPlayer)
            {
                BleedGlobalNPC.OpenBeastWound(Mod, target, Projectile.owner, 300);
            }
        }

        // Its own crack (D-065, 2026-12-13): a sinew with a fang: it drips blood, and the crack
        // splashes it.
        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
            ShotFx.Shards(tip, new Color(200, 30, 50), 1, 0.3f, 0.18f, 22, glowing: false);
        }

        protected override void Crack(Vector2 tip)
        {
            ShotFx.Shards(tip, new Color(200, 30, 50), 6, 2.5f, 0.2f, 24, glowing: false);
            ParticleBursts.Flash(tip, new Color(255, 96, 112), 1, 2, 6);
        }
    }
}
