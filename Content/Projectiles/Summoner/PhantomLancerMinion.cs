using Terraria;
using Terraria.ID;

namespace Eternia.Content.Projectiles.Summoner
{
    // Sentinel fused with golem and bound to a spectre (D-052, step 5: the seventh legionnaire,
    // after Plantera). LANCE: it waits farther out and its lunge is a long, fast charge that runs
    // the whole line -- every foe in its path is struck once. The first legionnaire that fights a
    // crowd; on one foe it is one lunge like any other (SummonDpsSourceSmokeTest).
    public class PhantomLancerMinion : LegionMinion
    {
        public const int AttackTicks = 30;

        public override int AttackInterval => AttackTicks;
        public override float HoverDistance => 150f;
        public override float LungeSpeed => 22f;
        public override int LungeTicks => 20;
        public override float MoveSpeed => 12f;
        public override float Inertia => 10f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 30;
            Projectile.height = 26;
        }

        // The charge leaves a spectral wake.
        protected override void LegionAI(NPC target)
        {
            if (!Lunging || Main.dedServ || !Main.rand.NextBool(2))
            {
                return;
            }

            Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.DungeonSpirit);
            d.velocity *= 0.2f;
            d.noGravity = true;
        }
    }
}
