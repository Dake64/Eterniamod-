using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Guardian;
using Eternia.Content.Projectiles.Summoner.WhipMoves;

namespace Eternia.Content.Projectiles.Summoner
{
    // The Wildmend Lash (post-Plantera tamer whip, D-053 step 3): a living vine that heals the
    // creatures it passes over (BaseEterniaWhipProjectile reads the heal off the item that swung
    // it). A light tag: it is a shepherd's whip, not a weapon first.
    public class WildmendWhipProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 22;

        protected override float RangeMultiplier => 1.15f;

        protected override Color WhipColor => new Color(120, 210, 110);

        protected override int TagDamage => 8;

        protected override string RequiredSubclass => "Beast Tamer";

        // FLOWERS (D-077, 2026-12-25; Orihime): it leaves one where it cracks, and bursts the ones it passes over
        // (WhipMoves.WildmendFlower).
        protected override void Flies()
        {
            if (!Mine || !OwnerCanUseProjectile())
            {
                return;
            }

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                if (!Main.projectile[i].active || Main.projectile[i].owner != Projectile.owner || Main.projectile[i].ModProjectile is not WildmendFlower { Ripe: true } flower)
                {
                    continue;
                }

                Rectangle box = flower.Projectile.Hitbox;
                box.Inflate(10, 12);
                Lash();

                if (LashTouches(box))
                {
                    flower.Burst();
                }
            }
        }

        protected override void AtTheCrack(Vector2 tip, Vector2 along)
        {
            Projectile oldest = null;
            int open = 0;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile flower = Main.projectile[i];

                if (flower.active && flower.owner == Projectile.owner && flower.ModProjectile is WildmendFlower && flower.ai[1] == 0f)
                {
                    open++;
                    oldest = oldest == null || flower.timeLeft < oldest.timeLeft ? flower : oldest;
                }
            }

            if (open >= WildmendLash.MostFlowers)
            {
                oldest.Kill();
            }

            // on the floor under the tip if there is one near, or in the air where it cracked
            float? floor = ShieldGround.Floor(tip.X, tip.Y, 3, 7);
            Send<WildmendFlower>(floor is float ground ? new Vector2(tip.X, ground - 14f) : tip, Vector2.Zero, WildmendLash.PetalShare, 0f, 0f, Main.rand.Next(3));
        }

        // Its own crack (D-065, 2026-12-13): a living vine with a bloom: petals drift off it, and
        // the crack scatters them.
        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
            ParticleSystem.Spawn(new PixelParticle(tip, new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), 0.3f), new Color(244, 166, 192), 34));
        }

        protected override void Crack(Vector2 tip)
        {
            ParticleBursts.Motes(tip, new Color(244, 166, 192), 5, 8f, 30);
            ParticleBursts.Motes(tip, new Color(120, 210, 110), 3, 8f, 26);
        }
    }
}
