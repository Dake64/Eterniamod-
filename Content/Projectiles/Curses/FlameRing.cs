using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Curses
{
    // THE CIRCLE SHUTS (D-077, 2026-12-24): the Cursed Staff's standing flames, closed, run in on what stands between
    // them and go off together. ai[1] how many there were, ai[2] how far the furthest stood from the middle.
    public class FlameRing : CurseSpell
    {
        private const int Shuts = 16;
        private const int BlastTicks = 20;

        protected override int Lasts => Shuts + BlastTicks;

        protected override int Size => 30;

        protected override int MostFoes => 8;

        private int Burst => Age - Shuts;

        private float Radius => MathHelper.Lerp(Third, 14f, (float)Math.Pow(MathHelper.Clamp(Age / (float)Shuts, 0f, 1f), 1.8f));

        private float BlastRadius => 54f + 9f * State;

        // Whoever was inside is in it.
        private float Caught => Math.Max(BlastRadius, Third * 0.55f);

        public override bool ShouldUpdatePosition() => false;

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item34 with { Volume = 0.7f, Pitch = -0.5f }, Projectile.Center);
        }

        protected override void Lives()
        {
            Lighting.AddLight(Projectile.Center, 0.5f, 1f, 0.3f);

            if (Burst < 0)
            {
                // it drives them in before it
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC npc = Main.npc[i];

                    if (Light(npc) && Vector2.Distance(npc.Center, Projectile.Center) is float far && far < Third + 20f && far > Radius - 14f)
                    {
                        npc.velocity = (Projectile.Center - npc.Center).SafeNormalize(Vector2.Zero) * Math.Min(11f, far * 0.12f);
                        npc.netUpdate = true;
                    }
                }

                return;
            }

            if (Burst == 0)
            {
                SoundEngine.PlaySound(SoundID.Item74 with { Volume = 0.8f, Pitch = -0.2f }, Projectile.Center);
                ParticleBursts.Ring(Projectile.Center, CurseArt.Green[1], 14f, BlastRadius * 1.2f, 16, 3);
                ParticleBursts.Sparks(Projectile.Center, CurseArt.Green[0], 10 + 2 * (int)State, 8f, 26);
                ShotFx.Punch(Projectile.Center, 1.6f + 0.35f * State, 10);
            }
        }

        public override bool? CanDamage() => Burst is >= 0 and < 4 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, Caught);

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= State * CursedStaff.CloseShare;
            modifiers.Knockback *= 0.4f;
        }

        protected override void Curses(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.CursedInferno, CursedStaff.InfernoTicks * 2);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Burst >= 0)
            {
                SpellArt.Blast(Projectile.Center, BlastRadius, Burst / (float)BlastTicks, Projectile.identity, CurseArt.Green, new[] { CurseArt.Green[1], CurseArt.Green[3], CurseArt.Black, CurseArt.Black });
                return false;
            }

            float r = Radius;
            Color[] g = CurseArt.Green;
            SpellArt.Fill(Projectile.Center, r + 22f, r + 22f, (dx, dy) =>
            {
                float away = (float)Math.Sqrt(dx * dx + dy * dy);
                float thick = 7f + 11f * SpellArt.Lumps((float)Math.Atan2(dy, dx), Projectile.identity, Age * 0.5f);
                float o = (away - r) / thick;
                return o is < -0.35f or > 1f ? Color.Transparent : o < 0.05f ? CurseArt.Black : o < 0.3f ? g[0] : o < 0.62f ? g[1] : o < 0.86f ? g[2] : g[3];
            });
            return false;
        }
    }
}
