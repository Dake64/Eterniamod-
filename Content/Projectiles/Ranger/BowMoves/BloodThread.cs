using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.BowMoves
{
    // THE CRIMSON HUNTER'S THREADS (D-077, 2026-12-24): each arrow stays in, tied to your bow by a thread of the foe's own
    // blood. The right click pulls them all out at once: every barb that was in tears its share, the foe
    // comes a step toward you, and what runs down the threads is yours to drink.
    //
    // ai[0] the foe, ai[1] the barbs in it, ai[2] 1 pulled.
    public class BloodThread : StuckSpell
    {
        private static readonly Color Bright = new Color(255, 96, 88);
        private static readonly Color Blood = new Color(206, 30, 52);
        private static readonly Color Dark = new Color(118, 10, 38);

        protected override int Lasts => Projectile.ai[2] == 1f ? 12 : CrimsonHunter.ThreadTicks;

        protected override int Size => 14;

        public bool Taut => Projectile.ai[2] == 0f;

        // Out with them all. On the archer's client; the life it gives back.
        public int Pull()
        {
            Blow(Projectile.damage * CrimsonHunter.BarbShare * State);
            Projectile.ai[2] = 1f;
            Projectile.timeLeft = 12;
            Projectile.netUpdate = true;
            return (int)State * CrimsonHunter.DrinkPerBarb;
        }

        protected override void Rides(NPC foe)
        {
            if (Mine && Taut && (Owner.dead || Vector2.Distance(Owner.Center, foe.Center) > 1100f))
            {
                Projectile.Kill();
                return;
            }

            if (!Main.dedServ && Taut && Age % 16 == 0)
            {
                ShotFx.Shards(Projectile.Center, Blood, 1, 0.4f, 0.16f, 24, glowing: false);
            }
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = Owner.Center.X < target.Center.X ? -1 : 1;
            modifiers.Knockback += 2f;
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(SoundID.NPCHit13 with { Volume = 0.8f, Pitch = -0.2f }, target.Center);
            ShotFx.Shards(target.Center, Blood, 6 + (int)State * 3, 4.6f, 0.24f, 34, glowing: false);
            ParticleBursts.Ring(target.Center, Bright, 30f, 6f, 12, 2);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 hand = Owner.MountedCenter + new Vector2(Owner.direction * 12f, -2f);
            Vector2 to = Projectile.Center - hand;
            float far = to.Length();
            int barbs = (int)State;
            float pulled = Taut ? 0f : 1f - Projectile.timeLeft / 12f;

            if (far > 4f)
            {
                Vector2 side = new Vector2(-to.Y, to.X) / far;
                float sag = (Taut ? 20f : 0f) * Math.Min(1f, far / 260f);
                ArtCells.Begin();

                for (int t = 0; t < Math.Min(3, (barbs + 1) / 2); t++)
                {
                    float phase = t * 2.1f + Age * 0.05f;

                    for (float s = 0f; s < far; s += 2f)
                    {
                        float k = s / far;

                        if (k > 1f - pulled)
                        {
                            break;
                        }

                        Vector2 at = hand + to * k + new Vector2(0f, sag * 4f * k * (1f - k)) + side * ((float)Math.Sin(k * 9f + phase) * 3f * (float)Math.Sin(k * MathHelper.Pi) * (t == 0 ? 0.6f : 1.4f));
                        ArtCells.Dot(at, t == 0 ? Blood : Dark);

                        // drops run down it toward the bow
                        if ((int)(s + Age * 3f + t * 40f) % 74 < 5)
                        {
                            ArtCells.Dot(at, Bright, 2);
                        }
                    }
                }

                ArtCells.End(LitAt(hand + to * 0.5f, 0.5f), Color.Transparent);
            }

            // the barbs, standing out of the foe on the side they came in by
            if (Taut)
            {
                Vector2 back = -to / Math.Max(1f, far);
                ArtCells.Begin();

                for (int i = 0; i < barbs; i++)
                {
                    float turn = (Hash(i * 7 + Projectile.identity) - 0.5f) * 1.5f;
                    Vector2 way = back.RotatedBy(turn);
                    Vector2 from = Projectile.Center + new Vector2(-back.Y, back.X) * ((Hash(i * 3 + 1) - 0.5f) * 20f);
                    Vector2 wide = new Vector2(-way.Y, way.X);
                    ArtCells.Line(from, from + way * 22f, new Color(214, 188, 160));

                    // three feathers a side, swept back, and the bead of blood where it went in
                    for (int f = 0; f < 3; f++)
                    {
                        Vector2 root = from + way * (12f + f * 4f);
                        ArtCells.Line(root, root + wide * 4f + way * 5f, f == 1 ? Bright : Blood);
                        ArtCells.Line(root, root - wide * 4f + way * 5f, f == 1 ? Blood : Dark);
                    }

                    ArtCells.Dot(from, Bright, 2);
                }

                ArtCells.End(LitAt(Projectile.Center, 0.3f), new Color(44, 6, 20));
            }

            return false;
        }
    }
}
