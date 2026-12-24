using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Eternia.Content.Particles;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Projectiles.Summoner
{
    // Hellstone whip. The best pre-Hardmode lash -- sets tagged foes ablaze.
    //
    // ai[1] = 1: the LONG lash a ring of fire leaves as (MoltenRing, D-077). It reaches LongReach times
    // as far, and where it stretches out the ground under it burns for a while (MoltenLashFire).
    public class MoltenWhipProjectile : BaseEterniaWhipProjectile
    {
        protected override int SegmentCount => 20;

        protected override float RangeMultiplier => 1.1f;

        protected override Color WhipColor => Color.OrangeRed;

        protected override int TagDamage => 9;

        public const float LongReach = 1.45f;
        private const int Fires = 7;

        private static readonly List<Vector2> Points = new List<Vector2>();
        private bool drawn, lit;

        private bool Long => Projectile.ai[1] == 1f;

        public override bool PreAI()
        {
            if (Long && !drawn)
            {
                // On every client: a remote copy's use may have run out between the ring and the lash.
                drawn = true;
                Projectile.WhipSettings.RangeMultiplier = RangeMultiplier * LongReach;

                Player player = Main.player[Projectile.owner];
                int ticks = System.Math.Max(1, (int)(player.itemAnimationMax * MoltenRing.LongTime));
                player.itemAnimation = player.itemAnimationMax = ticks;
                player.itemTime = player.itemTimeMax = ticks;
            }

            return true;
        }

        public override void PostAI()
        {
            base.PostAI();

            if (!Long || lit || Projectile.owner != Main.myPlayer || !OwnerCanUseProjectile())
            {
                return;
            }

            Projectile.GetWhipSettings(Projectile, out float timeToFlyOut, out _, out _);

            // Vanilla's lash cracks halfway through its swing and lies at full stretch two thirds in
            // (Projectile.FillWhipControlPoints): the ground catches under it there.
            if (Projectile.ai[0] < (int)(timeToFlyOut * 2f / 3f))
            {
                return;
            }

            lit = true;
            Points.Clear();
            Projectile.FillWhipControlPoints(Projectile, Points);

            if (Points.Count < 2)
            {
                return;
            }

            Vector2 hand = Points[0], tip = Points[Points.Count - 1];
            int damage = System.Math.Max(1, (int)(Main.player[Projectile.owner].GetWeaponDamage(Main.player[Projectile.owner].HeldItem) * MoltenRing.FireShare));

            for (int i = 0; i < Fires; i++)
            {
                Vector2 at = Vector2.Lerp(hand, tip, 0.25f + 0.75f * i / (Fires - 1));
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), at, Vector2.Zero,
                    ModContent.ProjectileType<MoltenLashFire>(), damage, 0f, Projectile.owner, i * 2);
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);

            target.AddBuff(BuffID.OnFire, 240);
        }

        // Its own crack (D-065, 2026-12-13): a hot chain: embers rise off it, and the crack throws
        // a spray of them.
        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
            ParticleSystem.Spawn(new PixelParticle(tip, new Vector2(Main.rand.NextFloat(-0.3f, 0.3f), -Main.rand.NextFloat(0.5f, 1.1f)), new Color(255, 170, 60), 22));
        }

        protected override void Crack(Vector2 tip)
        {
            ParticleBursts.Flash(tip, new Color(255, 128, 32), 1, 3, 8);
            ShotFx.Shards(tip, new Color(255, 180, 70), 6, 2.5f, -0.04f, 24);
        }
    }
}
