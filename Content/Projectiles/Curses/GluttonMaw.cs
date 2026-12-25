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
    // THE MAW (D-077, 2026-12-24): the Forbidden Tome opens it in the ground under where you point -- or in the air, if there
    // is none -- and it stays open while you hold, wider, drawing lesser foes in. Let go and it shuts: the longer it was
    // open the harder it bites, and the more it catches the more Energy it hands back; then it chews, twice.
    public class GluttonMaw : HeldCurse
    {
        private const int ShutTicks = 6;
        private const int ChewEvery = 11;
        private const int Chews = 2;

        private float shown = 0.3f;

        protected override int Lasts => 60;

        protected override int Size => 40;

        protected override int AtLeast => 9;

        protected override int MostFoes => 8;

        protected override bool Holds(Item item) => item.ModItem is ForbiddenTome;

        // (once it is as wide as it goes, it waits for nothing)
        protected override bool Costs => Uses < ForbiddenTome.FullUses;

        private float Fed => MathHelper.Clamp(1f + Uses, 1f, ForbiddenTome.FullUses);

        private float Wide => MathHelper.Lerp(54f, 104f, (shown - 1f) / (ForbiddenTome.FullUses - 1f));

        private int Shut => (int)Projectile.localAI[1];

        // 0 the bite, 1 and 2 the chewing.
        private int Bite => (Shut - ShutTicks) / ChewEvery;

        private bool BitesNow => !Held && Shut >= ShutTicks && Bite <= Chews && (Shut - ShutTicks) % ChewEvery < 2;

        // The first foe hands back what the tome does, each one more a point beyond.
        protected override int Refund => Bite == 0 ? base.Refund + StruckFoes - 1 : 0;

        public override bool ShouldUpdatePosition() => false;

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.NPCDeath13 with { Volume = 0.5f, Pitch = -0.5f }, Projectile.Center);
            ParticleBursts.Puff(Projectile.Center, new Color(60, 92, 50), 5, 30);
        }

        protected override void Goes()
        {
            shown = MathHelper.Lerp(shown, Fed, 0.2f);
            Lighting.AddLight(Projectile.Center - new Vector2(0f, 14f), 0.25f, 0.5f, 0.16f);

            if (Held)
            {
                float reach = Wide * 1.5f;

                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC npc = Main.npc[i];

                    if (Light(npc) && Vector2.Distance(npc.Bottom, Projectile.Center) is float far && far < reach && far > 10f)
                    {
                        npc.velocity = Vector2.Lerp(npc.velocity, (Projectile.Center - npc.Bottom) / far * 4.5f, 0.12f);
                        npc.netUpdate |= Age % 10 == 0;
                    }
                }

                if (!Main.dedServ && Age % 6 == 0)
                {
                    Vector2 at = Projectile.Center + new Vector2(Main.rand.NextFloat(-0.8f, 0.8f) * Wide, -4f);
                    ParticleSystem.Spawn(new PixelParticle(at, new Vector2(0f, -Main.rand.NextFloat(0.5f, 1.5f)), CurseArt.Green[1], 24));
                }

                return;
            }

            Projectile.localAI[1]++;

            if (Shut >= ShutTicks && Bite <= Chews && (Shut - ShutTicks) % ChewEvery == 0)
            {
                Anew();
                SoundEngine.PlaySound(SoundID.NPCHit2 with { Volume = Bite == 0 ? 0.9f : 0.5f, Pitch = Bite == 0 ? -0.5f : -0.2f }, Projectile.Center);

                if (Bite == 0)
                {
                    SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.35f, Pitch = 0.1f }, Projectile.Center);
                    ShotFx.Punch(Projectile.Center, 1f + Fed, 9);
                }

                ShotFx.Shards(Projectile.Center - new Vector2(0f, 26f), CurseArt.Green[1], Bite == 0 ? 14 : 6, 4.5f, 0.16f, 28, glowing: false);
            }
        }

        protected override void LetGo()
        {
            Projectile.timeLeft = ShutTicks + ChewEvery * Chews + 16;
        }

        public override bool? CanDamage() => BitesNow ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float half = Wide * 0.95f;
            return targetHitbox.Intersects(new Rectangle((int)(Projectile.Center.X - half), (int)(Projectile.Center.Y - Wide * 1.1f), (int)(half * 2f), (int)(Wide * 1.1f) + 16));
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= Bite == 0 ? ForbiddenTome.BiteShare(Fed) : ForbiddenTome.ChewShare;
            modifiers.Knockback *= 0f;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // how far the two halves have come up: flat on the ground, then together over what is in it
            float up = Held ? 0.1f + 0.05f * (float)Math.Sin(Age * 0.13f) : MathHelper.Clamp(Shut / (float)ShutTicks, 0.1f, 1f);
            int chew = (Shut - ShutTicks) % ChewEvery;

            if (!Held && Shut > ShutTicks && Bite < Chews)
            {
                up -= 0.16f * (float)Math.Sin(MathHelper.Pi * chew / ChewEvery);
            }

            float born = MathHelper.Clamp(Age / 7f, 0f, 1f);
            float sink = MathHelper.Clamp((Projectile.timeLeft - 1) / 12f, 0f, 1f);
            sink = Held ? born : Math.Min(born, sink);
            float length = Wide * sink;

            if (length < 6f)
            {
                return false;
            }

            Color[] g = CurseArt.Green;
            Vector2 hinge = Projectile.Center + new Vector2(0f, 6f + 22f * (1f - sink));

            // the pit between them
            SpellArt.Fill(hinge, length * 0.95f, 13f, (dx, dy) =>
            {
                float x = dx / (length * 0.95f), y = dy / 13f, away = x * x + y * y;
                return away > 1f ? Color.Transparent : away > 0.8f ? g[3] : (float)Math.Sin(dx * 0.16f + Age * 0.1f) > 0.86f && dy > -3f ? g[2] : new Color(24, 6, 22);
            }, 1f - 0.6f * up);

            ArtCells.Begin();

            for (int side = -1; side <= 1; side += 2)
            {
                float turn = MathHelper.Lerp(0.05f, 1.46f, up);
                Vector2 way = new Vector2(side * (float)Math.Cos(turn), -(float)Math.Sin(turn));
                int half = side;
                ArtCells.Strip(hinge + new Vector2(side * 4f, 0f), way, length, 30f, (s, b) =>
                {
                    // + inside the mouth, whichever half it is; it bends in like a cupped hand
                    float t = s / length;
                    float o = -b * half - 13f * 4f * t * (1f - t) + 13f;
                    float thick = 8f * (1f - 0.45f * t);

                    if (o < -thick || t > 0.985f)
                    {
                        return Color.Transparent;
                    }

                    if (o < -thick + 2f)
                    {
                        return g[3];
                    }

                    if (o < 0f)
                    {
                        float wart = Hash((int)(s / 6f) * 7 + half);
                        return wart > 0.8f && o < -3f ? g[1] : o < -thick * 0.45f ? g[2] : new Color(44, 122, 44);
                    }

                    if (o < 3f)
                    {
                        return new Color(150, 34, 66);
                    }

                    // teeth, longer toward the end
                    float tooth = Math.Abs(s / 13f % 1f - 0.5f) * 2f, tall = 7f + 10f * t;
                    return t > 0.12f && o - 3f < tall * (1f - tooth) ? (tooth < 0.36f ? CurseArt.Bone[0] : CurseArt.Bone[1]) : Color.Transparent;
                });
            }

            ArtCells.End(LitAt(hinge - new Vector2(0f, 10f), 0.75f), new Color(12, 26, 18));
            return false;
        }
    }
}
