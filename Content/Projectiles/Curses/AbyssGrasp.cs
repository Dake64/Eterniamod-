using System.IO;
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
    // THE ABYSS TAKES HOLD (D-077, 2026-12-24): the Tome of the Abyss's. Three tentacles come out of the ground, the walls or
    // the ceiling nearest the cursor -- or out of the air itself -- and wind round the foes there: one each, or
    // all three round the same one. While you hold, they squeeze, harder at each beat; lesser foes hang in them. When one
    // dies they reach for the next.
    public class AbyssGrasp : HeldCurse
    {
        public const int Arms = 3;
        private const int ReachTicks = 9;

        private readonly int[] foes = new int[Arms];            // a foe's index plus one
        private readonly Vector2[] roots = new Vector2[Arms];
        private readonly Vector2[] tips = new Vector2[Arms];
        private readonly int[] grown = new int[Arms];

        private int squeezes;

        protected override int Lasts => 60;

        protected override int Every => Math.Max(6, Beat);

        protected override int Size => 20;

        protected override int AtLeast => 14;

        protected override bool Holds(Item item) => item.ModItem is TomeOfTheAbyss;

        public override bool ShouldUpdatePosition() => false;

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.NPCDeath13 with { Volume = 0.55f, Pitch = -0.7f }, Projectile.Center);

            if (Mine)
            {
                for (int i = 0; i < Arms; i++)
                {
                    foes[i] = 0;
                    roots[i] = Root(Projectile.Center, i);
                    tips[i] = roots[i];
                }

                Grab();
                Projectile.netUpdate = true;
            }
        }

        // The nearest wall, ground or ceiling to a point, a different way for each arm; the point's own dark if there is none.
        private static Vector2 Root(Vector2 foe, int arm)
        {
            // from one side of it, then the other
            Vector2 at = foe + new Vector2(arm == 0 ? -62f : arm == 1 ? 34f : 78f, 0f);
            at = Collision.CanHitLine(foe, 1, 1, at, 1, 1) ? at : foe;
            float first = MathHelper.PiOver2 + (arm - 1) * 0.75f;
            Vector2 best = at + first.ToRotationVector2() * 90f;
            float near = float.MaxValue;

            for (int i = 0; i < 8; i++)
            {
                Vector2 way = (first + i * MathHelper.PiOver4).ToRotationVector2();

                for (float far = 24f; far < TomeOfTheAbyss.RootReach && far < near; far += 8f)
                {
                    if (Collision.SolidCollision(at + way * far, 1, 1))
                    {
                        // (what comes up from under them is preferred)
                        near = i == 0 ? far * 0.4f : far;
                        best = at + way * far;
                        break;
                    }
                }
            }

            return best;
        }

        // Which foes: the nearest to the cursor each one, then what is left round the first.
        private void Grab()
        {
            Vector2 at = Main.MouseWorld;
            Vector2 from = Owner.MountedCenter;
            at = Vector2.Distance(at, from) > TomeOfTheAbyss.Reach ? from + (at - from).SafeNormalize(Vector2.UnitX) * TomeOfTheAbyss.Reach : at;
            bool changed = false;

            for (int i = 0; i < Arms; i++)
            {
                if (Foe(i) != null)
                {
                    continue;
                }

                NPC next = Nearest(at, TomeOfTheAbyss.GrabReach, npc => Array.IndexOf(foes, npc.whoAmI + 1) < 0)
                    ?? Nearest(at, TomeOfTheAbyss.GrabReach);
                int index = next == null ? 0 : next.whoAmI + 1;

                if (index == foes[i])
                {
                    continue;
                }

                foes[i] = index;
                grown[i] = 0;
                changed = true;

                if (next != null)
                {
                    roots[i] = Root(next.Center, i);
                }
            }

            Projectile.netUpdate |= changed;
        }

        private NPC Foe(int arm)
        {
            int i = foes[arm] - 1;
            return i >= 0 && Main.npc[i].active && Main.npc[i].CanBeChasedBy() ? Main.npc[i] : null;
        }

        private int ArmsRound(NPC npc)
        {
            int count = 0;

            for (int i = 0; i < Arms; i++)
            {
                count += foes[i] == npc.whoAmI + 1 && grown[i] >= ReachTicks ? 1 : 0;
            }

            return count;
        }

        protected override void Goes()
        {
            if (Mine && Held && Age % 8 == 0)
            {
                Grab();
            }

            if (Mine && Held)
            {
                bool tooFar = true;

                for (int i = 0; i < Arms; i++)
                {
                    tooFar &= Foe(i) is not NPC npc || Vector2.Distance(npc.Center, Owner.MountedCenter) > TomeOfTheAbyss.Reach + 260f;
                }

                // nobody to hold
                if (tooFar && HeldTicks > 40)
                {
                    Release();
                }
            }

            Vector2 middle = Vector2.Zero;

            for (int i = 0; i < Arms; i++)
            {
                NPC npc = Foe(i);
                Vector2 to = Held && npc != null ? npc.Center : roots[i] + (Projectile.Center - roots[i]).SafeNormalize(-Vector2.UnitY) * (Held ? 46f + 6f * (float)Math.Sin(Age * 0.12f + i * 2f) : -20f);
                grown[i]++;
                tips[i] = Vector2.Lerp(tips[i], to, grown[i] < ReachTicks ? 0.4f : 0.6f);
                middle += tips[i] / Arms;

                if (npc != null && Held && grown[i] >= ReachTicks && Light(npc))
                {
                    // it hangs where it was taken
                    npc.velocity *= 0.5f;
                    npc.velocity.Y -= npc.noGravity ? 0f : 0.35f;
                    npc.netUpdate |= Age % 12 == 0;
                }

                if (grown[i] == ReachTicks && npc != null)
                {
                    SoundEngine.PlaySound(SoundID.NPCHit13 with { Volume = 0.4f, Pitch = -0.4f, MaxInstances = 3 }, npc.Center);
                }
            }

            if (Mine)
            {
                Projectile.Center = middle;
            }

            Lighting.AddLight(middle, 0.3f, 0.14f, 0.45f);
        }

        protected override void LetGo()
        {
            Projectile.timeLeft = 16;
        }

        public override bool? CanDamage() => Held && Age >= ReachTicks ? null : false;

        public override bool? CanHitNPC(NPC target) => ArmsRound(target) > 0 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => true;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= ArmsRound(target) * TomeOfTheAbyss.ArmShare * TomeOfTheAbyss.Squeeze(Uses);
            modifiers.Knockback *= 0f;
        }

        protected override void Curses(NPC target, NPC.HitInfo hit, int damageDone)
        {
            squeezes = 8;
            ShotFx.Shards(target.Center, CurseArt.Violet[1], 5, 3f, 0.14f, 20);
        }

        public override void SendExtraAI(BinaryWriter writer)
        {
            base.SendExtraAI(writer);

            for (int i = 0; i < Arms; i++)
            {
                writer.Write((short)foes[i]);
                writer.WriteVector2(roots[i]);
            }
        }

        public override void ReceiveExtraAI(BinaryReader reader)
        {
            base.ReceiveExtraAI(reader);

            for (int i = 0; i < Arms; i++)
            {
                int foe = reader.ReadInt16();
                Vector2 root = reader.ReadVector2();

                if (foe != foes[i] || root != roots[i])
                {
                    grown[i] = 0;
                    tips[i] = tips[i] == Vector2.Zero ? root : tips[i];
                }

                foes[i] = foe;
                roots[i] = root;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            squeezes = Math.Max(0, squeezes - 1);
            float seen = Held ? 1f : MathHelper.Clamp(Projectile.timeLeft / 12f, 0f, 1f);

            for (int i = 0; i < Arms; i++)
            {
                Arm(i, seen);
            }

            return false;
        }

        private void Arm(int arm, float seen)
        {
            Vector2 root = roots[arm], tip = tips[arm], way = tip - root;
            float length = way.Length();

            if (length < 8f)
            {
                return;
            }

            Vector2 side = new Vector2(-way.Y, way.X) / length;
            NPC foe = Foe(arm);
            bool holds = foe != null && Held && grown[arm] >= ReachTicks;
            Color[] skin = { new Color(196, 132, 232), new Color(122, 66, 176), new Color(72, 34, 118), new Color(22, 10, 44) };
            float beat = squeezes / 8f;
            int bend = arm % 2 == 0 ? 1 : -1;
            int steps = (int)(length / 3f);

            // the dark it comes out of
            SpellArt.Fill(root, 18f, 10f, (dx, dy) => dx * dx / 324f + dy * dy / 100f is float o && o < 1f ? (o > 0.7f ? CurseArt.Violet[2] : CurseArt.Black) : Color.Transparent, seen);

            ArtCells.Begin();

            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                float wave = (float)Math.Sin(t * MathHelper.Pi) * Math.Min(30f, length * 0.3f) * bend + (float)Math.Sin(t * 7f - Age * 0.13f + arm * 2f) * 7f * t * (1f - beat * 0.7f);
                Vector2 at = root + way * t + side * wave;
                int thick = Math.Max(2, (int)Math.Round(MathHelper.Lerp(Math.Min(8f, 4f + length * 0.03f), 2.4f, t) + beat));
                ArtCells.Dot(at, skin[2], thick);
                ArtCells.Dot(at - new Vector2(1.6f, 1.6f), skin[1], Math.Max(1, thick - 3));

                // suckers along the inner side
                if (i % 4 == 0 && thick > 3)
                {
                    ArtCells.Dot(at - side * bend * thick * 0.7f, skin[0], thick > 6 ? 2 : 1);
                }
            }

            // the end of it, round the foe: once and a half
            if (holds)
            {
                float rx = foe.width * 0.5f * (1f - 0.12f * beat) + 5f, ry = Math.Max(7f, foe.height * 0.16f);
                float level = (arm - 1) * foe.height * 0.26f;

                for (float a = 0f; a < MathHelper.Pi * 1.15f; a += 2.2f / rx)
                {
                    Vector2 at = foe.Center + new Vector2((float)Math.Cos(a) * rx * bend, level + (float)Math.Sin(a) * ry);
                    int thick = 4 - (int)(a * 0.7f);
                    ArtCells.Dot(at, skin[2], Math.Max(2, thick));
                    ArtCells.Dot(at - new Vector2(1f, 2f), skin[1], Math.Max(1, thick - 3));
                }
            }

            ArtCells.End(LitAt(tip, 0.7f), skin[3], seen);
        }
    }
}
