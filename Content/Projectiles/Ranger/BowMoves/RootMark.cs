using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.BowMoves
{
    // THE CHLOROPHYTE SNIPER BOW'S ROOTS (D-077, 2026-12-24): every arrow plants one in the foe it strikes, and the roots
    // find each other. A blow on one of them runs down to all the rest; and the right click pulls the roots
    // tight, squeezing each the harder the deeper they had grown, and drawing the light ones together.
    //
    // ai[0] the foe, ai[1] how deep the root is, ai[2] 0 quiet, 1 pulled tight.
    public class RootMark : StuckSpell
    {
        private static readonly Color[] Bark = { new Color(206, 244, 120), new Color(118, 196, 62), new Color(58, 128, 52), new Color(26, 62, 40) };

        private int lit;

        protected override int Lasts => ChlorophyteSniperBow.RootTicks;

        protected override int Size => 16;

        public bool Quiet => Projectile.ai[2] == 0f;

        // What struck another of them comes down the root. On the archer's client.
        public void Share(int damage)
        {
            lit = 10;
            Blow(damage * ChlorophyteSniperBow.RootShare);
        }

        public void Tighten()
        {
            lit = 16;
            Blow(Projectile.damage * ChlorophyteSniperBow.SqueezeShare * State);
            Projectile.ai[2] = 1f;
            Projectile.timeLeft = ChlorophyteSniperBow.SqueezeTicks;
            Projectile.netUpdate = true;
        }

        protected override void Rides(NPC foe)
        {
            lit = Math.Max(0, lit - 1);

            if (Quiet || !Light(foe))
            {
                return;
            }

            // tight: the light ones are drawn to the middle of all
            Vector2 middle = Vector2.Zero;
            int count = 0;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == Projectile.owner && p.type == Type && FoeOf(p.ai[0]) is NPC other)
                {
                    middle += other.Center;
                    count++;
                }
            }

            if (count > 1)
            {
                Vector2 to = middle / count - foe.Center;
                foe.velocity = to.SafeNormalize(Vector2.Zero) * Math.Min(12f, to.Length() * 0.2f);
                foe.netUpdate |= Age % 5 == 0;
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.Knockback *= 0f;

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ShotFx.Shards(target.Center, Bark[0], Quiet ? 3 : 8, 2.6f, 0.12f, 26, glowing: false);

            if (!Quiet)
            {
                SoundEngine.PlaySound(SoundID.Grass with { Volume = 0.9f, Pitch = -0.4f }, target.Center);
            }
        }

        // The one of mine planted next after this one, near enough to reach.
        private Projectile Next()
        {
            Projectile next = null;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == Projectile.owner && p.type == Type && p.identity > Projectile.identity && (next == null || p.identity < next.identity) &&
                    Vector2.Distance(p.Center, Projectile.Center) < ChlorophyteSniperBow.RootReach)
                {
                    next = p;
                }
            }

            return next;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float fade = Math.Min(1f, Projectile.timeLeft / 14f), grown = Math.Min(1f, Age / 14f);
            Projectile next = Next();

            if (next != null)
            {
                Vector2 from = Projectile.Center, to = next.Center - from;
                float far = Math.Max(1f, to.Length()), tight = Quiet ? 1f : 0.15f;
                Vector2 side = new Vector2(-to.Y, to.X) / far;
                ArtCells.Begin();

                for (float s = 0f; s < far * grown; s += 2f)
                {
                    float k = s / far, swell = (float)Math.Sin(k * MathHelper.Pi);
                    Vector2 way = from + to * k + new Vector2(0f, 26f * swell * tight);
                    float a = (float)Math.Sin(k * far * 0.05f + Projectile.identity) * 6f * swell * tight;
                    ArtCells.Dot(way + side * a, Bark[1], 2);
                    ArtCells.Dot(way - side * a * 0.8f, (int)(s / 2f) % 9 < 5 ? Bark[2] : Bark[1]);

                    // a leaf now and then; and what one of them took, running along
                    if ((int)s % 46 == 0)
                    {
                        ArtCells.Dot(way + side * (a + 6f), Bark[0], 2);
                        ArtCells.Dot(way + side * (a + 4f), Bark[1]);
                    }

                    if (lit > 0 && Math.Abs(k - (1f - lit / 12f)) < 0.08f)
                    {
                        ArtCells.Dot(way + side * a, new Color(240, 255, 180, 0), 3);
                    }
                }

                ArtCells.End(LitAt(from + to * 0.5f, 0.35f), Bark[3], fade);
            }

            // the bulb in the foe: claws out of it, one for each arrow
            int claws = (int)State + 2;
            ArtCells.Begin();

            for (int i = 0; i < claws; i++)
            {
                float turn = i * 2.4f + Projectile.identity;
                Vector2 way = turn.ToRotationVector2();
                float reach = (7f + State * 1.8f) * grown * (Quiet ? 1f : 0.6f);

                for (float s = 0f; s < reach; s += 2f)
                {
                    ArtCells.Dot(Projectile.Center + way.RotatedBy(s * 0.06f) * s, s > reach - 3f ? Bark[0] : Bark[1], s < reach * 0.5f ? 2 : 1);
                }
            }

            ArtCells.Dot(Projectile.Center, lit > 0 ? new Color(244, 255, 190) : Bark[0], 3);
            ArtCells.Dot(Projectile.Center, Bark[2]);
            ArtCells.End(LitAt(Projectile.Center, 0.4f), Bark[3], fade);
            return false;
        }
    }
}
