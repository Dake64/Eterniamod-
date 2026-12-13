using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Projectiles
{
    // The Doom Orb: a homing orb that lingers and hits harder the more Corruption the wielder
    // holds. It struck every half second for its five seconds, through anything (2026-09-30:
    // "que no este muy roto comparado a las demas armas"): ten strikes a cast on a boss, while
    // MagicDps counted one -- more than twice a Magical Harp's damage a second, at the stage the
    // Chlorophyte opens. It strikes three times now (CurseSignatures.DoomStrikes), then fades.
    //
    // Four frames of a heartbeat (tools/gen_bolts.ps1), a trail of fading copies as it spins and
    // hunts (ProjectileFx, 2026-12-05), and since 2026-12-13 (D-065) a black wake in a violet
    // ribbon, shadow motes pulled round it, and a death that implodes.
    public class CurseOrb : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileFx.KeepTrail(Type, 6);
        }

        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = CurseSignatures.DoomStrikes;
            Projectile.timeLeft = 300; // ~5s
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
        }

        public override void AI()
        {
            NPC target = FindTarget();

            if (target != null)
            {
                Vector2 dir = Vector2.Normalize(target.Center - Projectile.Center);
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, dir * 9f, 0.07f);
            }

            Projectile.rotation += 0.2f;

            // Shadow motes circle in toward it.
            if (!Main.dedServ && Projectile.timeLeft % 3 == 0)
            {
                Vector2 from = Main.rand.NextVector2Unit() * 22f;
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + from, -from * 0.07f + Projectile.velocity, Doom, 14));
            }

            Lighting.AddLight(Projectile.Center, new Vector3(0.4f, 0.1f, 0.5f));

            ProjectileFx.Animate(Projectile, 6);
        }

        public override Color? GetAlpha(Color lightColor)
        {
            return new Color(180, 90, 220);
        }

        private static readonly Color Doom = new(180, 90, 220);

        public override bool PreDraw(ref Color lightColor)
        {
            ShotFx.Halo(Projectile.Center, Doom, 2, 0.3f * Projectile.Opacity);
            ShotFx.Ribbon(Projectile, Doom, Doom * 0.1f, 4, 0.5f, 100f, wave: 2f, waveLength: 30f);
            ShotFx.Ribbon(Projectile, new Color(20, 8, 30), Color.Transparent, 2, 0.9f, 80f, wave: 2f, waveLength: 30f, light: false);
            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(lightColor), 0.3f);
            return false;
        }

        // It collapses into itself and breaks apart in shadowflame (every client; nothing on a server).
        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Ring(Projectile.Center, Doom, 30f, 2f, 14, 2);
            ParticleBursts.Flash(Projectile.Center, Doom, 1, 3, 10);
            ParticleBursts.Sparks(Projectile.Center, Doom, 8, 3.5f, 18);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            int corruption = Main.player[Projectile.owner]
                .GetModPlayer<CursedMagePlayer>().TotalCorruption;

            // The orb hits harder the closer to the corruption limit you sit.
            modifiers.SourceDamage *= 1f + corruption * 0.004f; // +80% at 200
        }

        // It set Shadowflame on every hit, and raised a point of Corruption a hit, until
        // 2026-09-30: what you wear carries the Corruption now, and Shadowflame is the Ritualist's.
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            for (int i = 0; i < 6; i++)
            {
                Dust d = Dust.NewDustPerfect(target.Center, DustID.Shadowflame, Main.rand.NextVector2Circular(3f, 3f), 0, default, 1.2f);
                d.noGravity = true;
            }
        }

        private NPC FindTarget()
        {
            NPC best = null;
            float bestDist = 700f;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || npc.friendly ||
                    npc.dontTakeDamage || !npc.CanBeChasedBy())
                {
                    continue;
                }

                float dist = Vector2.Distance(Projectile.Center, npc.Center);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = npc;
                }
            }

            return best;
        }
    }
}
