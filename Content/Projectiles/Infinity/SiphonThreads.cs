using System;
using System.IO;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Infinity
{
    // THE ARCANE SIPHON'S THREADS (D-077, 2026-12-24): held, it throws a thread at a foe by the cursor, and another,
    // and a third; each drinks at every beat, deeper the longer it holds, and what it drinks runs back down
    // it to your hand. The lesser foes cannot get further from you than their thread is long. Out of reach, a
    // thread snaps; let go, they all do.
    //
    // The caster's client chooses whom to hook; the hooks travel with the projectile.
    public class SiphonThreads : HeldSpell
    {
        private readonly int[] hooked = { -1, -1, -1 };
        private readonly int[] drinks = new int[ArcaneSiphon.MostThreads];
        private readonly int[] since = new int[ArcaneSiphon.MostThreads];

        protected override bool HasElement => false;

        protected override int Lasts => 60;

        protected override int Every => Beat;

        protected override int Size => 16;

        protected override int AtLeast => 6;

        protected override bool Holds(Item item) => item.ModItem is ArcaneSiphon;

        // How many threads are out.
        public int Threads
        {
            get
            {
                int count = 0;

                foreach (int foe in hooked)
                {
                    count += foe >= 0 ? 1 : 0;
                }

                return count;
            }
        }

        private Vector2 Horn => Head(46f);

        private int Slot(NPC npc) => Array.IndexOf(hooked, npc.whoAmI);

        protected override void Goes()
        {
            Projectile.Center = Owner.MountedCenter;
            Projectile.velocity = Vector2.Zero;

            if (!Held)
            {
                Projectile.Kill();
                return;
            }

            if (Mine)
            {
                Hooks();
            }

            for (int i = 0; i < hooked.Length; i++)
            {
                if (hooked[i] < 0)
                {
                    continue;
                }

                NPC foe = Main.npc[hooked[i]];
                since[i]++;

                // the thread is only so long
                Vector2 to = Owner.MountedCenter - foe.Center;

                if (Light(foe) && to.Length() > ArcaneSiphon.Leash)
                {
                    foe.velocity = Vector2.Lerp(foe.velocity, Vector2.Normalize(to) * 7f, 0.25f);
                    foe.netUpdate |= Age % 10 == 0;
                }

                if (!Main.dedServ && Age % 4 == i % 4)
                {
                    ParticleSystem.Spawn(new PixelParticle(foe.Center + Main.rand.NextVector2Circular(10f, 10f), to.SafeNormalize(Vector2.UnitY) * 2f, PureMana.Violet[1], 18));
                }
            }

            Lighting.AddLight(Horn, new Vector3(0.5f, 0.3f, 0.9f) * (0.4f + 0.25f * Threads));
        }

        // Drops whoever is lost, and hooks who is near the cursor, a thread at a time.
        private void Hooks()
        {
            bool changed = false;

            for (int i = 0; i < hooked.Length; i++)
            {
                if (hooked[i] >= 0)
                {
                    NPC foe = Main.npc[hooked[i]];

                    if (!foe.CanBeChasedBy() || Vector2.Distance(foe.Center, Owner.MountedCenter) > ArcaneSiphon.Reach + 40f)
                    {
                        Snap(i);
                        changed = true;
                    }
                }
            }

            int free = Array.IndexOf(hooked, -1);

            if (free >= 0 && Age % 7 == 1)
            {
                NPC next = Nearest(Main.MouseWorld, ArcaneSiphon.HookNear, npc => Slot(npc) < 0
                    && Vector2.Distance(npc.Center, Owner.MountedCenter) < ArcaneSiphon.Reach
                    && Collision.CanHitLine(Owner.MountedCenter, 0, 0, npc.Center, 0, 0));

                if (next != null)
                {
                    hooked[free] = next.whoAmI;
                    drinks[free] = 0;
                    since[free] = 0;
                    Projectile.localNPCImmunity[next.whoAmI] = 0;
                    changed = true;
                    SoundEngine.PlaySound(SoundID.Item17 with { Volume = 0.6f, Pitch = -0.2f + 0.2f * free }, next.Center);
                    ParticleBursts.Sparks(next.Center, PureMana.Violet[1], 8, 3.4f, 16);
                }
            }

            Projectile.netUpdate |= changed;
        }

        private void Snap(int i)
        {
            NPC foe = Main.npc[hooked[i]];

            for (int k = 0; k < 8 && !Main.dedServ; k++)
            {
                ParticleSystem.Spawn(new PixelParticle(Vector2.Lerp(Horn, foe.Center, k / 8f), Main.rand.NextVector2Circular(1.6f, 1.6f), PureMana.Violet[1], 20) { Gravity = 0.05f });
            }

            hooked[i] = -1;
            drinks[i] = 0;
        }

        protected override void LetGo()
        {
            for (int i = 0; i < hooked.Length; i++)
            {
                if (hooked[i] >= 0)
                {
                    Snap(i);
                }
            }
        }

        // It strikes whom it has hooked, wherever they are.
        public override bool? CanHitNPC(NPC target)
        {
            int i = Slot(target);
            return i >= 0 && since[i] >= 5 ? null : false;
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => true;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            int i = Slot(target);

            if (i >= 0)
            {
                modifiers.SourceDamage *= ArcaneSiphon.DrinkShare(drinks[i]) * (i == 0 ? 1f : ArcaneSiphon.OtherThreads);
            }

            modifiers.Knockback *= 0f;
        }

        // SIPHON: every drink pays.
        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            int i = Slot(target);

            if (i < 0)
            {
                return;
            }

            drinks[i] = Math.Min(ArcaneSiphon.DeepAt, drinks[i] + 1);

            if (Mine)
            {
                PureMana.GiveBack(Owner, ManaBolt.SiphonMana, ManaBolt.SiphonOverflow);
                Projectile.netUpdate = true;
            }

            if (target.life <= 0)
            {
                Snap(i);
            }
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);

            for (int i = 0; i < hooked.Length; i++)
            {
                writer.Write((short)hooked[i]);
                writer.Write((byte)drinks[i]);
            }
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);

            for (int i = 0; i < hooked.Length; i++)
            {
                int foe = reader.ReadInt16(), drunk = reader.ReadByte();

                if (foe != hooked[i])
                {
                    since[i] = 0;
                }

                hooked[i] = foe;
                drinks[i] = drunk;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 horn = Horn;

            for (int i = 0; i < hooked.Length; i++)
            {
                if (hooked[i] >= 0)
                {
                    Thread(horn, Main.npc[hooked[i]].Center + new Vector2(0f, Main.npc[hooked[i]].gfxOffY), i);
                }
            }

            ShotFx.Halo(horn, PureMana.Violet[2], Threads > 0 ? 2 : 1, 0.5f);
            return false;
        }

        // A thread hangs in a curve and shivers; what it drinks goes down it in beads, bigger the deeper it drinks.
        private void Thread(Vector2 from, Vector2 to, int i)
        {
            float out1 = MathHelper.Clamp(since[i] / 5f, 0f, 1f), deep = drinks[i] / (float)ArcaneSiphon.DeepAt;
            to = Vector2.Lerp(from, to, out1);
            Vector2 way = to - from, side = way.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2);
            float length = way.Length(), sag = 10f + 12f * i, half = 0.6f + 1.6f * deep;
            int cells = Math.Max(4, (int)(length / 1.6f));
            ArtCells.Begin();

            for (int k = 0; k <= cells; k++)
            {
                float t = k / (float)cells, belly = 4f * t * (1f - t);
                Vector2 at = from + way * t + side * (belly * (sag * (i % 2 == 0 ? 1f : -1f) + 5f * (float)Math.Sin(Age * 0.19f + i * 2f) + 2.4f * (float)Math.Sin(t * 26f + Age * 0.5f)));

                // the beads run home: from the foe to the horn
                float bead = (t * length / 46f + Age * 0.11f + i * 0.4f) % 1f;
                bool drop = bead < 0.14f + 0.14f * deep;
                ArtCells.Dot(at, drop ? PureMana.Violet[0] : t > 0.94f ? PureMana.Violet[0] : PureMana.Violet[1], drop && deep > 0.3f ? 3 : half > 1.2f ? 2 : 1);
            }

            // its hook, three claws shut on the foe
            float turn = way.ToRotation() + 0.12f * (float)Math.Sin(Age * 0.4f);

            for (int c = -1; c <= 1; c++)
            {
                Vector2 claw = (turn + MathHelper.Pi + c * 0.95f).ToRotationVector2();
                ArtCells.Line(to, to + claw * (8f + 3f * deep), PureMana.Violet[0], 1);
                ArtCells.Line(to + claw * (8f + 3f * deep), to + (turn + c * 0.5f).ToRotationVector2() * 5f, PureMana.Violet[1], 1);
            }

            ArtCells.End(Color.White, PureMana.Violet[3], 1f);
        }
    }
}
