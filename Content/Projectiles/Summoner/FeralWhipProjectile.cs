using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.NPCs;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Summoner.WhipMoves;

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

        // TWO WHIPS (D-077, 2026-12-25; God of War). The second one, ai[1] = 1, is the mirror of the first across the way
        // you aim: they leave from both hands, open, and close on the same spot. A foe both strike is cut where
        // they cross (WhipMoves.FeralCross).
        private bool Second => Projectile.ai[1] == 1f;

        protected override void Bend(List<Vector2> points)
        {
            Vector2 aim = Projectile.velocity.SafeNormalize(Vector2.UnitX * Owner.direction), side = new Vector2(-aim.Y, aim.X);

            // both open wider than a lone lash would
            for (int i = 1; i < points.Count; i++)
            {
                Vector2 off = points[i] - points[0];
                float across = Vector2.Dot(off, side) * 1.25f;
                points[i] = points[0] + aim * Vector2.Dot(off, aim) + side * (Second ? -across : across);
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);
            modifiers.SourceDamage *= FeralLash.EachShare;
        }

        // The other one of the pair, still in the air, struck it too?
        private bool BothStruck(NPC target)
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile other = Main.projectile[i];

                if (other.active && other.owner == Projectile.owner && other.type == Type && other.ai[1] != Projectile.ai[1] && other.localNPCImmunity[target.whoAmI] != 0)
                {
                    return true;
                }
            }

            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);

            if (Mine && BothStruck(target))
            {
                Send<FeralCross>(target.Center, Vector2.Zero, FeralLash.CrossShare, target.whoAmI + 1);
            }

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
