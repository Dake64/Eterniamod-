using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Tech;

namespace Eternia.Content.Projectiles.Summoner
{
    // The Missile Drone's missile (D-054, step 3), and the Missile suit's salvo: it seeks the nearest
    // foe, speeding up, and bursts on the first foe or wall it meets (or at the end of its flight),
    // striking everything in the blast once and throwing it AWAY from the blast.
    //   ai[0]  who fired it: 0 a drone (a small blast), SuitKind.Missile the suit (a bigger one);
    //   ai[1]  1 = born bursting, AssembleRules.MissileRetortBlast wide: the Missile plates' answer to
    //          whatever strikes you, which throws everything around you away; 2 = bursting.
    // Its sheet (tools/gen_summons.ps1) is a small rocket pointing UP, its flame flickering.
    public class DroneMissile : ModProjectile
    {
        private bool Bursting => Projectile.ai[1] >= 2f;

        private int BlastSize => (int)Projectile.ai[0] == (int)SuitKind.Missile
            ? AssembleRules.MissileBlast
            : AssembleRules.DroneMissileBlast;

        // The burst's flash and smoke, once on every client (the owner bursts it; the others learn it
        // from ai[1]).
        private bool shown;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileID.Sets.MinionShot[Type] = true;
            ProjectileFx.KeepTrail(Type, 6);
        }

        // A drone's missile (ai[0] 0): the chance it knocks a piece of scrap off what it hits, set by the
        // firing drone (AssembleRules.DronePieceChance). Only the owner's copy reads it.
        public float PieceChance = AssembleRules.PieceChance;

        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 150;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override void AI()
        {
            // Born bursting (the plates' answer), or at the end of its flight.
            if (!Bursting && (Projectile.ai[1] == 1f || Projectile.timeLeft <= 3))
            {
                Burst(Projectile.ai[1] == 1f ? AssembleRules.MissileRetortBlast : BlastSize);
            }

            if (Bursting)
            {
                // Another client's missile, burst over there: grow it here too and show it.
                if (!shown)
                {
                    Projectile.Resize(BlastSize, BlastSize);
                    Show();
                }

                return;
            }

            Seek();
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;

            // Smoke and flame from the tail.
            Vector2 tail = Projectile.Center - Projectile.velocity.SafeNormalize(Vector2.Zero) * 8f;

            if (Main.rand.NextBool(2))
            {
                Dust smoke = Dust.NewDustPerfect(tail, DustID.Smoke, -Projectile.velocity * 0.1f, 120, default, 0.9f);
                smoke.noGravity = true;
            }

            Dust flame = Dust.NewDustPerfect(tail, DustID.Torch, -Projectile.velocity * 0.2f, 100, default, 1f);
            flame.noGravity = true;

            Lighting.AddLight(Projectile.Center, 0.6f, 0.35f, 0.1f);
            ProjectileFx.Animate(Projectile, 4);
        }

        // Steer toward the nearest foe within reach, speeding up as it goes.
        private void Seek()
        {
            float speed = Math.Min(AssembleRules.MissileTopSpeed, Projectile.velocity.Length() + 0.25f);
            Vector2 heading = Projectile.velocity.SafeNormalize(-Vector2.UnitY);
            float best = AssembleRules.MissileSeekRange * AssembleRules.MissileSeekRange;
            NPC target = null;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.CanBeChasedBy(Projectile))
                {
                    continue;
                }

                float distance = Vector2.DistanceSquared(npc.Center, Projectile.Center);

                if (distance < best)
                {
                    best = distance;
                    target = npc;
                }
            }

            if (target != null)
            {
                Vector2 want = (target.Center - Projectile.Center).SafeNormalize(heading);
                heading = Vector2.Lerp(heading, want, AssembleRules.MissileTurn).SafeNormalize(want);
            }

            Projectile.velocity = heading * speed;
        }

        // The missile grows to the blast and strikes everything in it once, for three ticks.
        private void Burst(int size)
        {
            Projectile.ai[1] = 2f;
            Projectile.velocity = Vector2.Zero;
            Projectile.tileCollide = false;
            Projectile.Resize(size, size);
            Projectile.timeLeft = 3;
            Show();
        }

        private void Show()
        {
            shown = true;
            float radius = Projectile.width / 2f;

            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.55f, Pitch = 0.1f }, Projectile.Center);
            ParticleBursts.Flash(Projectile.Center, AssembleRules.SuitColor(SuitKind.Missile), 2, Math.Max(4, (int)(radius / 12f)), 14);
            ParticleBursts.Ring(Projectile.Center, new Color(255, 200, 140), radius * 0.3f, radius, 16);
            ParticleBursts.Sparks(Projectile.Center, new Color(255, 170, 90), 10, 4.5f, 18);
            ParticleBursts.Puff(Projectile.Center, new Color(90, 90, 90), 6, 40);
        }

        // An explosion throws what it catches away from its heart, whichever way the missile came.
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = target.Center.X >= Projectile.Center.X ? 1 : -1;
        }

        // The first foe it touches bursts it (and is caught in the blast).
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!Bursting)
            {
                Burst(BlastSize);
                Projectile.netUpdate = true;
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (!Bursting)
            {
                Burst(BlastSize);
            }

            return false;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Bursting)
            {
                return false;
            }

            ProjectileFx.Draw(Projectile, Color.Lerp(lightColor, Color.White, 0.4f), 0.35f, new Color(255, 140, 60, 0), headFirst: true);
            return false;
        }
    }
}
