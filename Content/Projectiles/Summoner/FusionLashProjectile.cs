using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Summoner.WhipMoves;

namespace Eternia.Content.Projectiles.Summoner
{
    // The Fusion Lash's own whip (D-065, 2026-12-13): a lash of teal energy with a spike; its tip
    // twinkles and the crack opens a ring for the legion. It swung the FusionWhipProjectile until
    // then; it keeps that whip's numbers exactly (its segments, its reach, its tag, its subclass)
    // and only looks its own. Sheet from tools/gen_whips.ps1.
    public class FusionLashProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 20;

        protected override float RangeMultiplier => 1.05f;

        protected override Color WhipColor => new Color(110, 210, 200);

        protected override int TagDamage => 12;

        protected override string RequiredSubclass => "Advanced Summoner";

        // THE BALL OF SOULS (D-077, 2026-12-25; flails): ai[1], the souls it carries at its tip. A lash that strikes gathers
        // one more; the right click brings them all down (WhipMoves.SoulFlail).
        private bool gathered;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);

            if (gathered || !Mine)
            {
                return;
            }

            gathered = true;
            var memory = Owner.GetModPlayer<WhipMovePlayer>();

            if (memory.Souls >= FusionLash.MostSouls)
            {
                return;
            }

            memory.Souls++;
            ParticleBursts.Motes(target.Center, SoulFlail.Pale, 3 + memory.Souls, 12f, 30);

            if (memory.Souls == FusionLash.MostSouls)
            {
                SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.2f, Volume = 0.6f }, target.Center);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            base.PreDraw(ref lightColor);

            if (Projectile.ai[1] >= 1f)
            {
                List<Vector2> lash = Lash();
                SoulFlail.Ball(lash[lash.Count - 1], SoulFlail.RadiusOf((int)Projectile.ai[1]), Projectile.ai[0], (int)Projectile.ai[1]);
            }

            return false;
        }

        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
            ShotFx.Twinkle(tip, WhipColor, 1, 10);
        }

        protected override void Crack(Vector2 tip)
        {
            ShotFx.Twinkle(tip, new Color(224, 255, 248), 4, 16);
            ParticleBursts.Ring(tip, WhipColor, 2f, 18f, 12, 1);
        }
    }
}
