using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Items.Weapons.Promotion;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Summoner.WhipMoves;

namespace Eternia.Content.Projectiles.Summoner
{
    public class BeastWhipProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 18;

        protected override float RangeMultiplier => 0.95f;

        protected override Color WhipColor => Color.SandyBrown;

        protected override int TagDamage => 12;

        protected override string RequiredSubclass => "Beast Tamer";

        // THE TAMER (D-077, 2026-12-25; the circus): a creature of yours the lash passes over jumps at the foe you marked
        // (WhipMoves.CreatureLeap), once a lash, up to BeastWhip.MostLeaps of them.
        private static readonly List<Projectile> Pack = new List<Projectile>();
        private readonly int[] told = new int[BeastWhip.MostLeaps];
        private int leaps;

        protected override void Flies()
        {
            if (leaps >= told.Length || !Mine || Swing < 0.15f || !OwnerCanUseProjectile())
            {
                return;
            }

            WhipPack.Near(Projectile.owner, Owner.Center, 900f, 8, Pack);

            foreach (Projectile creature in Pack)
            {
                if (leaps >= told.Length)
                {
                    return;
                }

                if (Told(creature.identity))
                {
                    continue;
                }

                Lash();

                if (!LashTouches(creature.Hitbox) || WhipPack.Quarry(Owner, creature.Center, BeastWhip.LeapReach) is not NPC foe)
                {
                    continue;
                }

                told[leaps++] = creature.identity;
                Send<CreatureLeap>(creature.Center, Vector2.Zero, BeastWhip.LeapShare, foe.whoAmI + 1, creature.identity, CreatureLeap.Pounce);
            }
        }

        private bool Told(int identity)
        {
            for (int i = 0; i < leaps; i++)
            {
                if (told[i] == identity)
                {
                    return true;
                }
            }

            return false;
        }

        // Its own crack (D-065, 2026-12-13): a hide lash with a claw: the crack rakes three claw
        // marks along the swing.
        private Vector2 lastMotion;

        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
            lastMotion = motion;
        }

        protected override void Crack(Vector2 tip)
        {
            ShotFx.Cone(tip, lastMotion, new Color(240, 224, 192), 3, 5f, 0.25f, 10);
            ParticleBursts.Puff(tip, new Color(200, 170, 120), 2, 20);
        }
    }
}
