using Terraria;

namespace Eternia.Content.Projectiles.Summoner
{
    // Two wisps fused into one. Steadier and harder-hitting -- the legion's rank and file.
    // VANGUARD: its first strike on a foe it has not struck lately hits twice as hard. It
    // remembers its last few foes, so darting between two of them does not double every blow;
    // on one foe it is a single opening strike (SummonDpsSourceSmokeTest does not count it).
    public class SpiritSoldierMinion : LegionMinion
    {
        public const int AttackTicks = 36;
        public const float VanguardMult = 2f;
        private const int Remembered = 8;

        public override int AttackInterval => AttackTicks;
        public override float MoveSpeed => 9.5f;
        public override float Inertia => 12f;

        // The last foes this soldier struck (whoAmI), oldest overwritten first; -1 = empty. Made in
        // SetDefaults, which runs for each soldier, so no two share it.
        private int[] struck;
        private int nextSlot;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = 26;
            Projectile.height = 30;
            struck = new int[Remembered];
            System.Array.Fill(struck, -1);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);

            if (System.Array.IndexOf(struck, target.whoAmI) < 0)
            {
                modifiers.SourceDamage *= VanguardMult;
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (System.Array.IndexOf(struck, target.whoAmI) >= 0)
            {
                return;
            }

            struck[nextSlot] = target.whoAmI;
            nextSlot = (nextSlot + 1) % Remembered;
        }
    }
}
