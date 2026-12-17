using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Eternia.Content.Projectiles.Summoner
{
    // Jungle whip. Its barbs poison whatever they tag.
    //
    // RIGHT CLICK, BARB VOLLEY (D-069, 2026-12-16): the Thorn Lash swung 1.75 times as slow, and
    // where it cracks five barbs tear off its tip in a fan (ThornLashBarb), each a share of the
    // lash: 1 + 5 x 0.15 = 1.75 of a lash for 1.75 of its time, all landing -- the left click's
    // damage a second, thrown further.
    public class ThornWhipProjectile : BaseEterniaWhipProjectile
    {
        public const int Barbs = 5;
        public const float BarbShare = 0.15f;
        public const float VolleyTime = 1.75f;
        private const float FanDegrees = 40f;

        private static readonly List<Vector2> Points = new List<Vector2>();

        // Swung with the right click (known on its owner's client, which throws the barbs).
        private bool volley;
        private bool thrown;
        private int lashDamage;

        protected override int SegmentCount => 18;

        protected override float RangeMultiplier => 1f;

        protected override Color WhipColor => Color.OliveDrab;

        protected override int TagDamage => 5;

        public override void OnSpawn(IEntitySource source)
        {
            base.OnSpawn(source);

            volley = Main.player[Projectile.owner].altFunctionUse == 2;
            lashDamage = Projectile.damage;
        }

        public override void PostAI()
        {
            base.PostAI();

            if (!volley || thrown || Projectile.owner != Main.myPlayer || !OwnerCanUseProjectile())
            {
                return;
            }

            Projectile.GetWhipSettings(Projectile, out float timeToFlyOut, out _, out _);

            if (Projectile.ai[0] < (int)(timeToFlyOut / 2f))
            {
                return;
            }

            thrown = true;
            Points.Clear();
            Projectile.FillWhipControlPoints(Projectile, Points);

            if (Points.Count < 2)
            {
                return;
            }

            // the fan opens along the lash, from its tip
            Vector2 tip = Points[Points.Count - 1];
            Vector2 along = (tip - Points[Points.Count - 3 < 0 ? 0 : Points.Count - 3]).SafeNormalize(Vector2.UnitX * Main.player[Projectile.owner].direction);
            int damage = System.Math.Max(1, (int)(lashDamage * BarbShare));

            for (int i = 0; i < Barbs; i++)
            {
                float turn = MathHelper.ToRadians(FanDegrees * (i / (float)(Barbs - 1) - 0.5f));
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), tip, along.RotatedBy(turn) * 11f,
                    ModContent.ProjectileType<ThornLashBarb>(), damage, 1f, Projectile.owner, i);
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);

            target.AddBuff(BuffID.Poisoned, 300);
        }

        // Its own crack (D-065, 2026-12-13): a thorny vine: it sheds leaves, and the crack throws
        // thorns.
        protected override void TipTrail(Vector2 tip, Vector2 motion)
        {
            ShotFx.Shards(tip, new Color(150, 200, 70), 1, 0.4f, 0.08f, 30, glowing: false);
        }

        protected override void Crack(Vector2 tip)
        {
            ShotFx.Shards(tip, new Color(120, 160, 50), 5, 2.5f, 0.15f, 24, glowing: false);
            ShotFx.Twinkle(tip, new Color(190, 230, 110), 2, 10);
        }
    }
}
