using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Buffs;
using Eternia.Content.Particles;
using Eternia.Content.Tech;

namespace Eternia.Content.Projectiles.Summoner
{
    // The Tesla suit's arc (D-054): a bolt of lightning from the gauntlet that strikes a foe, then
    // leaps to the nearest one it has not struck, up to AssembleRules.TeslaArcHits foes, electrifying
    // each (the mod's Electrified: 8 defense off). Also the shock the Tesla's plates give whoever
    // strikes you. Its sheet (tools/gen_summons.ps1) is a jagged spark, a new zigzag every frame,
    // with a short trail and sparks along its path.
    public class TeslaArc : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileID.Sets.MinionShot[Type] = true;
            ProjectileFx.KeepTrail(Type, 6);
        }

        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = AssembleRules.TeslaArcHits;
            Projectile.timeLeft = 60;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.extraUpdates = 4;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            Dust spark = Dust.NewDustPerfect(Projectile.Center + Main.rand.NextVector2Circular(3f, 3f), DustID.Electric,
                Vector2.Zero, 100, default, 0.8f);
            spark.noGravity = true;

            if (Main.rand.NextBool(3))
            {
                Dust.NewDustPerfect(Projectile.Center, DustID.Electric, Main.rand.NextVector2Circular(1.5f, 1.5f), 100, default, 0.5f)
                    .noGravity = true;
            }

            Lighting.AddLight(Projectile.Center, 0.3f, 0.6f, 0.8f);

            // It crackles: a turn and a new zigzag every few updates (extraUpdates = 4).
            Projectile.rotation += 1.1f;
            ProjectileFx.Animate(Projectile, 8);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            ProjectileFx.Draw(Projectile, AssembleRules.SuitColor(SuitKind.Tesla), 0.5f);
            return false;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<Electrified>(), 120);
            ParticleBursts.Sparks(target.Center, AssembleRules.SuitColor(SuitKind.Tesla), 5, 3f, 12);

            if (Projectile.owner != Main.myPlayer)
            {
                return;
            }

            // Leap to the nearest foe it has not struck (its local immunity remembers who).
            NPC next = null;
            float best = AssembleRules.TeslaArcReach * AssembleRules.TeslaArcReach;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (npc.whoAmI == target.whoAmI || Projectile.localNPCImmunity[i] != 0 || !npc.CanBeChasedBy())
                {
                    continue;
                }

                float distance = Vector2.DistanceSquared(npc.Center, target.Center);

                if (distance < best)
                {
                    best = distance;
                    next = npc;
                }
            }

            if (next == null)
            {
                Projectile.Kill();
                return;
            }

            float speed = Projectile.velocity.Length();
            Projectile.Center = target.Center;
            Projectile.velocity = (next.Center - target.Center).SafeNormalize(Vector2.UnitX) * speed;
            Projectile.timeLeft = 40;
            Projectile.netUpdate = true;
        }
    }
}
