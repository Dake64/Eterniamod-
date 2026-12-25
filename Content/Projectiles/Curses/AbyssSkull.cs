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
    // THE SKULL THAT GROWS (D-077, 2026-12-24): the Abyssal Codex's. Slow, and larger the further it goes; it bites the first
    // foe it touches, or -- harder, and all round it -- where it is when you press the right button.
    //
    // ai[1] 0 flying, 1 biting what it met, 2 biting because it was told. ai[2] how far it had grown (0 to 1).
    public class AbyssSkull : CurseSpell
    {
        private const int Gape = 9;                 // the jaws open, and shut
        private const int BiteTicks = Gape + 15;

        protected override int Lasts => 240;

        protected override int Size => 20;

        protected override int MostFoes => 6;

        public bool Flying => State == 0f;

        private int Bite => (int)Projectile.localAI[1];

        private float Grown => Flying ? MathHelper.Clamp(Projectile.localAI[2] / AbyssalCodex.GrowReach, 0f, 1f) : Third;

        private float Half => MathHelper.Lerp(11f, 27f, Grown) * (Flying ? 1f : 1.35f);

        private float BiteRadius => (State == 2f ? 1.35f : 1f) * MathHelper.Lerp(34f, 78f, Grown);

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = true;
        }

        // On its caster's client.
        public void Snap(bool told)
        {
            if (!Flying)
            {
                return;
            }

            Third = Grown;
            State = told ? 2f : 1f;
            Projectile.timeLeft = BiteTicks;
            Projectile.velocity *= 0.15f;
            Projectile.netUpdate = true;
        }

        protected override void Lives()
        {
            Lighting.AddLight(Projectile.Center, new Vector3(0.45f, 0.15f, 0.6f) * (0.4f + 0.5f * Grown));

            if (Flying)
            {
                Projectile.localAI[2] += Projectile.velocity.Length();

                if (!Main.dedServ && Age % 5 == 0)
                {
                    ParticleSystem.Spawn(new SmokeParticle(Projectile.Center + Main.rand.NextVector2Circular(Half, Half) * 0.5f, -Projectile.velocity * 0.12f, new Color(70, 30, 100), 28));
                }

                if (Mine && (Projectile.timeLeft <= BiteTicks || Nearest(Projectile.Center, Half * 0.9f) != null))
                {
                    Snap(false);
                }

                return;
            }

            Projectile.tileCollide = false;
            Projectile.velocity *= 0.8f;
            Projectile.localAI[1]++;

            if (Bite == 1)
            {
                SoundEngine.PlaySound(SoundID.NPCHit54 with { Volume = 0.6f, Pitch = -0.5f }, Projectile.Center);
            }

            if (Bite == Gape)
            {
                SoundEngine.PlaySound(SoundID.NPCHit2 with { Volume = 1f, Pitch = -0.7f }, Projectile.Center);
                ParticleBursts.Ring(Projectile.Center, CurseArt.Violet[1], 10f, BiteRadius, 14, 2);
                ShotFx.Shards(Projectile.Center, CurseArt.Bone[0], 6 + (int)(8f * Grown), 4f, 0.16f, 26, glowing: false);
                ShotFx.Punch(Projectile.Center, 1.2f + 2f * Grown, 9);
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Mine)
            {
                Snap(false);
            }

            Projectile.tileCollide = false;
            Projectile.velocity = Vector2.Zero;
            return false;
        }

        public override bool? CanDamage() => !Flying && Bite >= Gape && Bite < Gape + 3 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, BiteRadius);

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= 1f + AbyssalCodex.GrowBonus * Third + (State == 2f ? AbyssalCodex.ToldBonus : 0f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float half = Half, open = 0.12f + 0.1f * (float)Math.Sin(Age * 0.2f), seen = 1f;
            int facing = Projectile.velocity.X < 0f || Flying && Projectile.oldVelocity.X < 0f ? -1 : 1;
            Vector2 at = Projectile.Center;

            if (!Flying)
            {
                float t = Bite / (float)Gape;
                open = Bite < Gape - 2 ? 1.5f * (float)Math.Sin(MathHelper.PiOver2 * Math.Min(1f, t * 1.4f)) : Bite < Gape ? 0.6f : 0f;
                half *= Bite < Gape ? 0.8f + 0.25f * t : 1f;
                seen = MathHelper.Clamp((BiteTicks - Bite) / 9f, 0f, 1f);
                at -= new Vector2(0f, open * half * 0.3f);
            }
            else
            {
                // the dark it drags behind
                Vector2 back = -Projectile.velocity.SafeNormalize(Vector2.UnitX);
                ArtCells.Begin();
                ArtCells.Strip(at, back, half * 3f, half, (s, b) =>
                {
                    float left = 1f - s / (half * 3f), edge = half * 0.85f * left + (float)Math.Sin(s * 0.22f - Age * 0.35f + (b > 0f ? 2f : 0f)) * 4f * (1f - left);
                    float a = Math.Abs(b);
                    return a > edge ? Color.Transparent : a > edge * 0.62f ? Veil(CurseArt.Violet[3], 0.8f) : Veil(CurseArt.Violet[2], 0.35f + 0.4f * left);
                });
                ArtCells.End(Color.White, Color.Transparent);
            }

            CurseArt.Skull(at, half, open, facing, CurseArt.Bone, Age % 40 < 4 ? CurseArt.Violet[2] : CurseArt.Violet[1], seen);
            return false;
        }
    }
}
