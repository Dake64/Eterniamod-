using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Progression;

using S = Eternia.Content.Progression.EnergySignatureRules;

namespace Eternia.Content.Projectiles.Ranger
{
    // The Singularity Rifle's signature (D-051, step 5): every fifth shot opens a well where it
    // strikes. For a second it pulls the foes within twelve tiles toward it (the SERVER moves them,
    // EnergyBoltSignatures.Tug; a boss stays put) and, every quarter second, strikes them for a tenth
    // of the shot that opened it (the owner's client strikes; SimpleStrikeNPC syncs). It never
    // touches anything by itself: friendly is off, the strikes are its whole damage. Its dark swirl
    // comes from tools/gen_bolts.ps1.
    public class SingularityWell : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
        }

        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.timeLeft = S.WellTicks;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
        }

        public override void AI()
        {
            Projectile.velocity = Vector2.Zero;
            Projectile.rotation -= 0.25f;

            EnergyBoltSignatures.Tug(Projectile.Center, S.WellRange, 0.6f);

            if (Projectile.owner == Main.myPlayer && Projectile.timeLeft % S.WellPulseTicks == 0)
            {
                Pulse();
            }

            ProjectileFx.Animate(Projectile, 4);
            Lighting.AddLight(Projectile.Center, 0.35f, 0.15f, 0.55f);

            if (!Main.dedServ)
            {
                for (int i = 0; i < 2; i++)
                {
                    Vector2 from = Projectile.Center + Main.rand.NextVector2CircularEdge(S.WellRange * 0.6f, S.WellRange * 0.6f);
                    Dust d = Dust.NewDustPerfect(from, DustID.Shadowflame, (Projectile.Center - from) * 0.08f, 100, default, 1.1f);
                    d.noGravity = true;
                }
            }
        }

        // A quarter-second strike on every foe in the well's reach.
        private void Pulse()
        {
            int damage = System.Math.Max(1, (int)(Projectile.damage * S.WellShare));
            float rangeSq = S.WellRange * S.WellRange;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || npc.friendly || npc.dontTakeDamage || !npc.CanBeChasedBy() ||
                    Vector2.DistanceSquared(Projectile.Center, npc.Center) > rangeSq)
                {
                    continue;
                }

                int direction = npc.Center.X < Projectile.Center.X ? 1 : -1;
                npc.SimpleStrikeNPC(damage, direction, false, 0f, DamageClass.Ranged);
            }
        }

        public override Color? GetAlpha(Color lightColor) => new Color(200, 160, 255, 200);

        public override bool PreDraw(ref Color lightColor)
        {
            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(lightColor), 0f, grow: 1f + (1f - Projectile.timeLeft / (float)S.WellTicks) * 0.3f);
            return false;
        }
    }
}
