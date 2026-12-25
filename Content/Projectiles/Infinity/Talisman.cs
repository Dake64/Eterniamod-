using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Promotion;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Infinity
{
    // THE INFINITY TOME'S TALISMANS (D-077, 2026-12-24): a strip of paper with the sign of the well in ink. It
    // flies fluttering, slaps onto the foe and stays; the right button burns them all, one after another, and
    // six on one foe make a seal: the last of them bursts for the whole.
    //
    // ai[0]: the foe it is on, plus one. ai[1]: 0; or lit, the ticks until it burns plus one. ai[2]: 1 the
    // last of a seal. Stuck, its velocity is where on the foe it is.
    public class Talisman : InfinitySpell
    {
        private const int BurnTicks = 16;

        private static readonly Color Paper = new Color(250, 240, 212);
        private static readonly Color Shade = new Color(214, 192, 160);
        private static readonly Color Ink = new Color(52, 60, 172);

        protected override int Lasts => InfinityTome.PageTicks;

        protected override int Size => 14;

        public override bool Steered => Projectile.ai[0] > 0f;

        private bool Lit => State > 0f;

        private bool Seal => Projectile.ai[2] == 1f;

        // Ticks since it caught fire: under zero, its turn has not come.
        private int Burnt => (int)Projectile.localAI[1] - (int)State;

        private float Radius => Seal ? InfinityTome.BurnRadius * 2.1f : InfinityTome.BurnRadius;

        protected override int MostFoes => Lit ? 4 : 1;

        private static readonly List<Projectile> pages = new();

        // Those a player has stuck to something, the oldest first.
        public static List<Projectile> Stuck(Player player)
        {
            pages.Clear();
            int type = ModContent.ProjectileType<Talisman>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == player.whoAmI && p.type == type && p.ai[0] > 0f && p.ai[1] == 0f)
                {
                    pages.Add(p);
                }
            }

            pages.Sort((a, b) => a.timeLeft.CompareTo(b.timeLeft));
            return pages;
        }

        // On the caster's client: all of them, a few ticks between one and the next.
        public static void BurnAll(Player player)
        {
            List<Projectile> all = Stuck(player);
            bool seal = all.Count >= InfinityTome.MostPages && all.TrueForAll(p => p.ai[0] == all[0].ai[0]);

            for (int i = 0; i < all.Count; i++)
            {
                all[i].ai[1] = 1f + i * 4;
                all[i].ai[2] = seal && i == all.Count - 1 ? 1f : 0f;
                all[i].netUpdate = true;
            }

            SoundEngine.PlaySound(SoundID.Item73 with { Volume = 0.6f, Pitch = 0.3f }, player.Center);
        }

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = true;
        }

        public override bool ShouldUpdatePosition() => Projectile.ai[0] <= 0f;

        public override bool? CanDamage() => Lit ? (Burnt is >= 0 and < 3 ? null : false) : Projectile.ai[0] > 0f ? false : null;

        protected override void Lives()
        {
            if (Lit)
            {
                if (Projectile.localAI[1]++ == 0f)
                {
                    Projectile.timeLeft = (int)State + BurnTicks;
                }

                if (Burnt == 0)
                {
                    Anew();
                    SoundEngine.PlaySound(SoundID.Item74 with { Volume = Seal ? 0.8f : 0.35f, Pitch = Seal ? -0.2f : 0.5f, MaxInstances = 4 }, Projectile.Center);
                    ParticleBursts.Sparks(Projectile.Center, PureMana.Blue[1], Seal ? 20 : 7, Seal ? 7f : 3.6f, 20);

                    if (Seal)
                    {
                        ParticleBursts.Ring(Projectile.Center, PureMana.Blue[1], 10f, Radius, 20, 2);
                        ShotFx.Punch(Projectile.Center, 2.5f, 9);
                    }
                }

                if (Burnt >= 0)
                {
                    Lighting.AddLight(Projectile.Center, new Vector3(0.4f, 0.6f, 1f));
                }
            }

            if (Projectile.ai[0] > 0f)
            {
                NPC host = Main.npc[Math.Clamp((int)Projectile.ai[0] - 1, 0, Main.maxNPCs - 1)];
                Projectile.tileCollide = false;

                if (host.active && !host.dontTakeDamage)
                {
                    Projectile.Center = host.Center + Projectile.velocity;
                    Projectile.gfxOffY = host.gfxOffY;
                }
                else if (Mine && !Lit)
                {
                    Projectile.Kill();     // (nobody left to hold it)
                }

                return;
            }

            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.velocity.Y += Age > 30 ? 0.1f : 0f;
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Lit || Projectile.ai[0] > 0f)
            {
                return;
            }

            SoundEngine.PlaySound(SoundID.Grass with { Volume = 0.6f, Pitch = 0.5f }, Projectile.Center);

            if (target.life <= 0)
            {
                Projectile.Kill();
                return;
            }

            // the seventh takes the place of the first
            if (Mine)
            {
                List<Projectile> all = Stuck(Owner);

                if (all.Count >= InfinityTome.MostPages)
                {
                    all[0].Kill();
                }
            }

            // flat on the foe, each where it fell and none quite straight
            float wide = Math.Min(target.width * 0.32f, 60f), tall = Math.Min(target.height * 0.32f, 60f);
            Vector2 at = Projectile.Center - target.Center + new Vector2(Hash(Projectile.identity) - 0.5f, Hash(Projectile.identity + 7) - 0.5f) * 18f;
            Projectile.velocity = new Vector2(MathHelper.Clamp(at.X, -wide, wide), MathHelper.Clamp(at.Y, -tall, tall));
            Projectile.ai[0] = target.whoAmI + 1;
            Projectile.timeLeft = Lasts;
            Projectile.netUpdate = true;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) =>
            Lit ? CircleHits(targetHitbox, Projectile.Center, Radius) : null;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Lit)
            {
                modifiers.SourceDamage *= InfinityTome.BurnShare + (Seal ? InfinityTome.SealShare : 0f);
                modifiers.Knockback *= Seal ? 1.5f : 0.2f;
            }
        }

        public override void OnKill(int timeLeft)
        {
            if (!Lit)
            {
                ShotFx.Shards(Projectile.Center, Paper, 5, 1.8f, 0.06f, 34, false);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Color light = LitAt(Projectile.Center, 0.55f);

            if (Lit && Burnt >= 0)
            {
                float t = Burnt / (float)BurnTicks;
                Mage.SpellArt.Blast(Projectile.Center, Radius * (Seal ? 0.95f : 0.8f), t, Projectile.identity, PureMana.Blue);

                if (Seal)
                {
                    // the sign of the well, burnt into the air: an eight laid down
                    float big = 34f + 26f * t;
                    ArtCells.Begin();

                    for (int i = 0; i < 90; i++)
                    {
                        float a = MathHelper.TwoPi * i / 90f, d = 1f + (float)Math.Sin(a) * (float)Math.Sin(a);
                        ArtCells.Dot(Projectile.Center + new Vector2((float)Math.Cos(a) / d, (float)(Math.Sin(a) * Math.Cos(a)) / d) * big, PureMana.Blue[0], 2);
                    }

                    ArtCells.End(Color.White, PureMana.Blue[2], 1f - t * t);
                }

                return false;
            }

            // a strip of paper: flying it waves like a flag, stuck it hangs
            bool stuck = Projectile.ai[0] > 0f;
            float angle = stuck ? MathHelper.PiOver2 + (Hash(Projectile.identity * 3) - 0.5f) * 0.9f + 0.05f * (float)Math.Sin(Age * 0.13f) : Projectile.rotation;
            Vector2 way = angle.ToRotationVector2(), across = way.RotatedBy(MathHelper.PiOver2);
            float wave = stuck ? 0.6f : 2.6f, soon = Lit ? 1f : 0f;
            Vector2 from = Projectile.Center - way * 13f;
            ArtCells.Begin();
            ArtCells.Strip(from, way, 26f, 10f, (s, b) =>
            {
                float bend = wave * (float)Math.Sin(s * 0.3f - Age * 0.55f) * (stuck ? s / 26f : 1f - s / 30f);
                float y = b - bend;

                if (Math.Abs(y) > 5f)
                {
                    return Color.Transparent;
                }

                if (soon > 0f && Hash((int)(s * 3f) + (int)b * 7 + Age / 3) > 0.7f)
                {
                    return PureMana.Blue[1];
                }

                // the ink: a bar at each end, and the eight between them
                float u = (s - 13f) / 6.4f, v = y / 3.4f, eight = u * u * u * u - u * u + v * v * 0.9f;
                bool bar = (s is > 2.4f and < 4.6f || s is > 21.4f and < 23.6f) && Math.Abs(y) < 3.2f;
                return bar || Math.Abs(eight) < 0.17f && Math.Abs(u) < 1.1f ? Ink : y > 2.6f || (float)Math.Cos(s * 0.3f - Age * 0.55f) * wave > 1.7f ? Shade : Paper;
            });
            ArtCells.End(light, new Color(60, 44, 74));

            if (stuck && !Lit)
            {
                ShotFx.Halo(Projectile.Center, PureMana.Blue[2], 1, 0.18f + 0.1f * (float)Math.Sin(Age * 0.1f + across.X));
            }

            return false;
        }
    }
}
