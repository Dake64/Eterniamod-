using Terraria;
using Terraria.ID;

namespace Eternia.Content.Projectiles.Summoner
{
    // The seed of the legion. Tiny and darting -- and the raw material every fusion starts from.
    // SPARK: the quickest of the legion (a lunge every half second, light blows), and its strikes
    // set the foe alight for 2 s (On Fire!, which a foe does have).
    public class WispMinion : LegionMinion
    {
        public const int AttackTicks = 30;
        public const int SparkTicks = 120;

        public override int AttackInterval => AttackTicks;
        public override float LungeSpeed => 18f;
        public override float MoveSpeed => 11.5f;
        public override float Inertia => 9f;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, SparkTicks);
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 18;
            Projectile.height = 18;
        }

        public override void AI()
        {
            base.AI();

            if (Main.rand.NextBool(6))
            {
                Dust d = Dust.NewDustDirect(
                    Projectile.position, Projectile.width, Projectile.height,
                    DustID.PurpleTorch);

                d.noGravity = true;
            }
        }
    }
}
