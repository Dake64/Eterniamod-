using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Curses
{
    // THE VOID'S BOLT (D-077, 2026-12-24): a spinning hole that passes through three foes and drags them with it. Into one
    // mouth of the void and out of the other (VoidMouth), once: it comes out turned on the nearest foe and may
    // strike them all again. ai[1] 1 once it has come through.
    public class VoidBolt : CurseSpell
    {
        private bool wasThrough;

        protected override int Lasts => 110;

        protected override int Size => 16;

        protected override int MostFoes => CurseSignatures.PierceOf(CurseSignatures.Void, false);

        private bool Through => State > 0f;

        protected override int Refund => Through ? 0 : base.Refund;     // (the Energy it hands back, it hands back once)

        public override void SetStaticDefaults()
        {
            ProjectileFx.KeepTrail(Type, 10);
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = true;
        }

        protected override void Lives()
        {
            Lighting.AddLight(Projectile.Center, 0.3f, 0.16f, 0.5f);

            if (Through && !wasThrough)
            {
                wasThrough = true;
                Array.Clear(Projectile.oldPos);
                ParticleBursts.Sparks(Projectile.Center, CurseArt.Violet[0], 8, 5f, 18);
                SoundEngine.PlaySound(SoundID.Item8 with { Volume = 0.55f, Pitch = 0.3f }, Projectile.Center);
            }

            if (!Main.dedServ && Age % 4 == 0)
            {
                Vector2 off = Main.rand.NextVector2Unit() * 16f;
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + off, -off * 0.08f + Projectile.velocity * 0.8f, CurseArt.Violet[1], 12));
            }

            if (Mine && !Through)
            {
                Enters();
            }
        }

        private void Enters()
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (!p.active || p.owner != Projectile.owner || p.ModProjectile is not VoidMouth mouth || Vector2.Distance(p.Center, Projectile.Center) > 30f)
                {
                    continue;
                }

                if (VoidMouth.Other(p) is not Projectile exit)
                {
                    continue;
                }

                mouth.Gulp();
                ((VoidMouth)exit.ModProjectile).Gulp();
                State = 1f;
                Projectile.Center = exit.Center;
                float speed = Projectile.velocity.Length();

                if (Nearest(exit.Center, VoidRod.SeekReach, npc => Collision.CanHitLine(exit.Center, 1, 1, npc.position, npc.width, npc.height)) is NPC foe)
                {
                    Projectile.velocity = (foe.Center - exit.Center).SafeNormalize(Vector2.UnitX) * speed;
                }

                Projectile.timeLeft = Lasts;
                Anew();
                Projectile.netUpdate = true;
                return;
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= Through ? VoidRod.ThroughShare : 1f;
            modifiers.Knockback.Base += 6f;
            modifiers.HitDirectionOverride = Projectile.velocity.X < 0f ? -1 : 1;
        }

        protected override void Curses(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ParticleBursts.Ring(target.Center, CurseArt.Violet[1], 24f, 4f, 12, 2);

            if (StruckFoes >= MostFoes && !(Mine && !Through && VoidMouthAhead()))
            {
                Projectile.timeLeft = Math.Min(Projectile.timeLeft, 8);
            }
        }

        // Spent on three foes, it still goes on to a mouth that waits for it.
        private bool VoidMouthAhead()
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == Projectile.owner && p.ModProjectile is VoidMouth && Vector2.Dot(p.Center - Projectile.Center, Projectile.velocity) > 0f)
                {
                    return true;
                }
            }

            return false;
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Ring(Projectile.Center, CurseArt.Violet[1], 26f, 2f, 14, 2);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Color[] v = CurseArt.Violet;
            float fade = MathHelper.Clamp(Projectile.timeLeft / 8f, 0f, 1f);
            ShotFx.Ribbon(Projectile, v[1], v[2] * 0.1f, 5, 0.55f * fade, 130f, wave: 3f, waveLength: 34f);
            ShotFx.Ribbon(Projectile, CurseArt.Black, Color.Transparent, 3, 0.9f * fade, 100f, wave: 3f, waveLength: 34f, light: false);

            float r = 11f, spin = Age * 0.35f;
            SpellArt.Fill(Projectile.Center, r * 1.7f, r * 1.7f, (dx, dy) =>
            {
                float away = (float)Math.Sqrt(dx * dx + dy * dy) / r, angle = (float)Math.Atan2(dy, dx);

                if (away < 0.72f)
                {
                    return CurseArt.Black;
                }

                if (away < 0.92f)
                {
                    return v[0];
                }

                // three arms torn off it as it turns
                float arm = (float)Math.Cos(3f * (angle + spin) + away * 4f);
                return away < 1.7f && arm > 0.35f + (away - 0.92f) * 0.8f ? (away < 1.2f ? v[1] : v[2]) : Color.Transparent;
            }, fade);
            return false;
        }
    }
}
