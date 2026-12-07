using Terraria;
using Terraria.ID;

namespace Eternia.Content.Projectiles.Summoner
{
    // Construct fused with soldier. First Hardmode legionnaire.
    // ARMOR-BREAKER: heavy and slow, and its blow ignores a quarter of the foe's defense; a burst
    // of sparks shows the crack.
    public class FusionGolemMinion : LegionMinion
    {
        public const int AttackTicks = 42;
        public const float DefenseKept = 0.75f;

        public override int AttackInterval => AttackTicks;
        public override float LungeSpeed => 14f;
        public override int LungeTicks => 14;
        public override float MoveSpeed => 9f;
        public override float Inertia => 14f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 34;
            Projectile.height = 34;
            Projectile.knockBack = 4f;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);

            modifiers.DefenseEffectiveness *= DefenseKept;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Main.dedServ)
            {
                return;
            }

            for (int i = 0; i < 6; i++)
            {
                Dust d = Dust.NewDustDirect(target.position, target.width, target.height, DustID.MinecartSpark);
                d.velocity = Projectile.velocity.SafeNormalize(Microsoft.Xna.Framework.Vector2.UnitX).RotatedByRandom(0.6) * Main.rand.NextFloat(2f, 5f);
                d.noGravity = true;
            }
        }
    }
}
