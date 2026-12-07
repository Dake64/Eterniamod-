using Terraria;
using Terraria.ID;

namespace Eternia.Content.Projectiles.Summoner
{
    // The final fusion: lancer and sentinel collapsed into one. Tears through defenses -- and the
    // more of them you field, the more devastating the swarm becomes.
    // VOID: its strike ignores half the foe's defense and burns it with Shadowflame for 3 s.
    public class SingularityWraithMinion : LegionMinion
    {
        public const int AttackTicks = 30;
        public const float DefenseKept = 0.5f;
        public const int VoidBurnTicks = 180;

        public override int AttackInterval => AttackTicks;
        public override float LungeSpeed => 18f;
        public override float MoveSpeed => 12f;
        public override float Inertia => 9f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 32;
            Projectile.height = 32;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);

            modifiers.DefenseEffectiveness *= DefenseKept;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.ShadowFlame, VoidBurnTicks);
        }
    }
}
