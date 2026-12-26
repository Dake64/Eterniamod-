using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Tech;

namespace Eternia.Content.Projectiles.Summoner
{
    // The bolt a drone fires. Summon damage, and a minion's shot (MinionShot, 2026-12-10): a vanilla
    // whip's tag counts on it, as on the suit's shots and the missiles. Its own slim dart sprite sits beside this file (tools/gen_summons.ps1),
    // drawn pointing up and near-white: the rotation below and GetAlpha do the rest. Four frames
    // of a flickering core and a short trail of fading copies (ProjectileFx, 2026-12-05).
    // ai[0]: the drone it left (its SuitKind), for its colour and its wake. While a Scout holds a foe in its light, every
    // other drone's shot bends to it (D-077, 2026-12-25). What a drone fires that is no dart (a fence's current, a bomb,
    // a rail) is a class over this one: summon damage, a minion's shot and its share of the scrap are the same.
    public class DroneLaser : ModProjectile
    {
        // Set by the firing drone (see DroneMinion.ConfigureShot): the debuff this bolt inflicts.
        public int DebuffType = -1;
        public int DebuffTime = 120;

        // Set by the firing drone too: the chance this bolt knocks a piece of scrap off what it hits
        // (AssembleRules.DronePieceChance). Only the owner's copy reads it (TechSummonerPlayer).
        public float PieceChance = AssembleRules.PieceChance;

        protected SuitKind Kind => (SuitKind)(int)Projectile.ai[0];

        protected Color Tone => Kind == SuitKind.None ? new Color(140, 230, 255) : AssembleRules.SuitColor(Kind);

        // Does it bend to a foe in a Scout's light?
        protected virtual bool Bends => Kind != SuitKind.Scout && Kind != SuitKind.None;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileFx.KeepTrail(Type, 7);
            ProjectileID.Sets.MinionShot[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = true;
            Projectile.ignoreWater = true;
            Projectile.extraUpdates = 1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }

        // Toward the lit foe, a little at a time: it never turns back for it.
        private void Bend()
        {
            NPC lit = Main.player[Projectile.owner].GetModPlayer<DroneMinionPlayer>().Lit;

            if (lit == null)
            {
                return;
            }

            Vector2 to = lit.Center - Projectile.Center, way = Projectile.velocity.SafeNormalize(Vector2.UnitX);
            float far = to.Length();

            if (far < 8f || far > ScoutDroneKit.LightReach || Vector2.Dot(to / far, way) < 0.2f)
            {
                return;
            }

            Projectile.velocity = Vector2.Lerp(way, to / far, ScoutDroneKit.LightTurn).SafeNormalize(way) * Projectile.velocity.Length();
        }

        public override void AI()
        {
            if (Bends)
            {
                Bend();
            }

            if (Projectile.velocity != Vector2.Zero)
            {
                Projectile.rotation =
                    Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            }

            if (!Main.dedServ && Main.rand.NextBool(5))
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center, -Projectile.velocity * 0.05f + Main.rand.NextVector2Circular(0.6f, 0.6f), Tone, 14));
            }

            Lighting.AddLight(Projectile.Center, Tone.ToVector3() * 0.5f);

            // extraUpdates = 1 runs this twice a tick: 6 updates is about 3 ticks a frame.
            ProjectileFx.Animate(Projectile, 6);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // a tracer of the Repeater's is short and thick, an Omega's long, with a second line round it
            bool omega = Kind == SuitKind.Omega;
            ShotFx.Ribbon(Projectile, Color.Lerp(Tone, Color.White, 0.35f), Color.Lerp(Tone, Color.Black, 0.4f), omega || Kind == SuitKind.Repeater ? 3 : 2, 1f, omega ? 70f : Kind == SuitKind.Repeater ? 26f : 44f);

            if (omega)
            {
                ShotFx.Ribbon(Projectile, Color.White, Tone, 1, 0.8f, 56f, wave: 5f, waveLength: 26f);
            }

            ProjectileFx.Draw(Projectile, Projectile.GetAlpha(lightColor), 0.4f, headFirst: true);
            return false;
        }

        // A few sparks where it hits or fizzles (every client; nothing on a server).
        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Sparks(Projectile.Center, Tone, 4, 2.5f, 12);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (DebuffType >= 0)
            {
                target.AddBuff(DebuffType, DebuffTime);
            }
        }

        public override Color? GetAlpha(Color lightColor) => Color.Lerp(Tone, Color.White, 0.25f) with { A = 160 };
    }
}
