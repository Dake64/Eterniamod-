using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Mage
{
    // THE NULL SPHERE (D-077, 2026-12-24): a ball of soul metal heavier than it looks, on the end of nothing: the cursor
    // drags it about as if by a spring, late, and far past. It strikes by how fast it goes. Let go and it
    // falls in on itself, and drags what is near in with it.
    public class NullSphere : HeldSpell
    {
        private const int FallTicks = 22;

        private static readonly Color Lit = new Color(150, 140, 186);
        private static readonly Color Metal = new Color(84, 76, 120);
        private static readonly Color Deep = new Color(44, 38, 74);
        private static readonly Color Void = new Color(16, 10, 30);
        private static readonly Color Violet = new Color(176, 90, 255);
        private static readonly Color Pale = new Color(232, 200, 255);

        protected override int Lasts => 60;

        protected override int Every => Beat;

        protected override int Size => 40;

        protected override int AtLeast => 10;

        protected override bool HasElement => false;

        protected override bool Holds(Item item) => item.ModItem is NullsteelScepter;

        protected override int MostFoes => Held ? 0 : 5;

        private int Fallen => (int)Projectile.localAI[1];

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item113 with { Volume = 0.5f, Pitch = -0.4f }, Projectile.Center);
        }

        protected override void Goes()
        {
            if (!Held)
            {
                Projectile.localAI[1]++;
                Projectile.velocity *= 0.8f;

                for (int i = 0; i < Main.maxNPCs && Fallen < 12; i++)
                {
                    NPC npc = Main.npc[i];

                    if (Light(npc) && CircleHits(npc.Hitbox, Projectile.Center, NullsteelScepter.CollapseRadius * 1.5f))
                    {
                        npc.velocity = Vector2.Lerp(npc.velocity, (Projectile.Center - npc.Center) * 0.12f, 0.3f);
                        npc.netUpdate |= Fallen % 6 == 0;
                    }
                }

                if (Fallen == 12)
                {
                    SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.6f, Pitch = -0.3f }, Projectile.Center);
                    ParticleBursts.Ring(Projectile.Center, Violet, 10f, NullsteelScepter.CollapseRadius + 16f, 18, 2);
                    ShotFx.Shards(Projectile.Center, Violet, 16, 6f, 0.05f, 30);
                    ShotFx.Punch(Projectile.Center, 3f, 9);
                    Anew();
                }

                if (Fallen > FallTicks)
                {
                    Projectile.Kill();
                }

                return;
            }

            if (Mine)
            {
                // a spring, and a weight
                Vector2 to = Main.MouseWorld - Owner.MountedCenter;
                to = Owner.MountedCenter + (to.Length() > NullsteelScepter.Reach ? Vector2.Normalize(to) * NullsteelScepter.Reach : to) - Projectile.Center;
                Projectile.velocity = Projectile.velocity * 0.955f + to * 0.022f;

                if (Projectile.velocity.Length() > 26f)
                {
                    Projectile.velocity = Vector2.Normalize(Projectile.velocity) * 26f;
                }

                Projectile.netUpdate |= Age % 5 == 0;
            }

            float speed = Projectile.velocity.Length();
            Projectile.rotation += Projectile.velocity.X * 0.016f;
            Lighting.AddLight(Projectile.Center, 0.35f, 0.16f, 0.55f);

            if (!Main.dedServ)
            {
                Vector2 from = Projectile.Center + Main.rand.NextVector2CircularEdge(46f, 46f);
                ParticleSystem.Spawn(new PixelParticle(from, (Projectile.Center - from) * 0.07f + Projectile.velocity * 0.7f, Main.rand.NextBool(3) ? Pale : Violet, 13));

                if (speed > 12f)
                {
                    ParticleSystem.Spawn(new PixelParticle(Projectile.Center + Main.rand.NextVector2Circular(16f, 16f), Projectile.velocity * 0.1f, Violet, 22, 2));
                }
            }
        }

        protected override void LetGo()
        {
            Projectile.timeLeft = FallTicks + 4;
            Projectile.localNPCHitCooldown = -1;
            SoundEngine.PlaySound(SoundID.Item117 with { Volume = 0.5f, Pitch = -0.2f }, Projectile.Center);
        }

        public override bool? CanDamage() => Held || Fallen is >= 12 and < 16 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            CircleHits(targetHitbox, Projectile.Center, Held ? 24f : NullsteelScepter.CollapseRadius);

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= Held ? NullsteelScepter.ShareAt(Projectile.velocity.Length()) : NullsteelScepter.CollapseShare;
            modifiers.HitDirectionOverride = Held ? (Projectile.velocity.X < 0f ? -1 : 1) : null;
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            float speed = Projectile.velocity.Length();
            SoundEngine.PlaySound(SoundID.Item70 with { Volume = 0.25f + speed * 0.015f, Pitch = -0.2f, MaxInstances = 3 }, target.Center);
            ShotFx.Shards(target.Center, Violet, 4 + (int)(speed * 0.4f), 2f + speed * 0.2f, 0.08f, 24);
            ShotFx.Punch(target.Center, speed * 0.12f, 6);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float speed = Projectile.velocity.Length();

            if (!Held && Fallen >= 12)
            {
                float t = (Fallen - 12) / (float)(FallTicks - 12);
                SpellArt.Blast(Projectile.Center, NullsteelScepter.CollapseRadius, 0.12f + t * 0.88f, Projectile.identity, new[] { Pale, Violet, Metal, Void });
                return false;
            }

            float shrink = Held ? Math.Min(1f, Age / 10f) : 1f - 0.7f * Fallen / 12f;
            float radius = 20f * shrink;

            // the shadow of where it was
            if (Held && speed > 9f)
            {
                for (int i = 3; i > 0; i--)
                {
                    Vector2 at = Projectile.Center - Projectile.velocity * 0.75f * i;
                    float r = radius * (1f - 0.12f * i);
                    SpellArt.Fill(at, r, r, (dx, dy) => dx * dx + dy * dy < r * r ? Veil(i % 2 == 0 ? Metal : Violet, 0.4f - 0.09f * i) : Color.Transparent);
                }
            }

            float cos = (float)Math.Cos(Projectile.rotation), sin = (float)Math.Sin(Projectile.rotation);
            ArtCells.Begin();
            SpellArt.Cells(Projectile.Center, radius + 2f, radius + 2f, (dx, dy) =>
            {
                float away = (float)Math.Sqrt(dx * dx + dy * dy) / radius;

                if (away > 1f)
                {
                    return Color.Transparent;
                }

                // plates of metal over nothing: three seams that turn with it, and the void looks out of the middle
                float x = (dx * cos + dy * sin) / radius, y = (dy * cos - dx * sin) / radius;
                float angle = (float)Math.Atan2(y, x) + 0.5f * away;
                float seam = Math.Abs((angle / MathHelper.TwoPi * 3f + 3f) % 1f - 0.5f) * away;

                if (away < 0.34f)
                {
                    return away < 0.16f ? Pale : away < 0.25f ? Violet : Void;
                }

                if (seam < 0.055f + 0.012f * (float)Math.Sin(Age * 0.2f))
                {
                    return Violet;
                }

                float light = (-dx * 0.62f - dy * 0.78f) / radius;
                return light > 0.6f ? Pale : light > 0.28f ? Lit : light > -0.3f ? Metal : Deep;
            });
            ArtCells.End(LitAt(Projectile.Center, 0.55f), Void);
            return false;
        }
    }
}
