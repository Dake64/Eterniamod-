using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Summoner
{
    public class TrainingWhipProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 14;

        protected override float RangeMultiplier => 0.82f;

        protected override Color WhipColor => Color.MediumPurple;

        protected override int TagDamage => 1;

        // ONLY THE TIP CRACKS (D-077, 2026-12-25; Indiana Jones): a foe the very end of the cord catches takes
        // the snap, and the rest of it only slaps. Keep them at the whip's length.
        private bool snapped;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);
            snapped = TipTouches(target.Hitbox);

            if (snapped)
            {
                modifiers.SourceDamage *= TrainingWhip.SnapShare;
                modifiers.Knockback *= 1.4f;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);

            if (!snapped || Main.dedServ)
            {
                return;
            }

            // CRACK: a white star, a ring that opens at once, the air torn along the cord
            List<Vector2> lash = Lash();
            Vector2 tip = lash[lash.Count - 1];
            SoundEngine.PlaySound(SoundID.Item153 with { Pitch = 0.55f, Volume = 0.9f }, tip);
            ShotFx.Twinkle(tip, new Color(255, 252, 236), 6, 12, diagonal: true);
            ParticleBursts.Ring(tip, new Color(214, 196, 240), 4f, 30f, 9, 2);
            ShotFx.Cone(tip, tip - lash[lash.Count - 3], Color.White, 4, 7f, 0.25f, 9);
        }

        // Its own crack (D-065, 2026-12-13): a plain cord: a mote off the knot, a small pop of
        // dust.

        protected override void Crack(Vector2 tip)
        {
            ParticleBursts.Puff(tip, new Color(200, 190, 220), 2, 18);
            ParticleBursts.Flash(tip, WhipColor, 1, 2, 5);
        }
    }
}
