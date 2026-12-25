using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.GunMoves;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Projectiles.Ranger.LabMoves
{
    // THE TESLA REPEATER'S NODE (D-077, 2026-12-24): one of the three coils off its rail, left in the air by itself. A bead that comes by it is caught and thrown as lightning at the foe it sees best -- through
    // every other node on the way, harder for each. So a shot goes round a corner.
    //
    // ai[0], ai[1] where it stays; ai[2] the beads it has thrown.
    public class TeslaNode : GunSpell
    {
        private const int Flight = 14;
        private const float Touch = 34f;

        private static readonly Color Steel = new Color(186, 198, 214);
        private static readonly Color Grey = new Color(96, 108, 132);
        private static readonly Color Brass = new Color(222, 172, 84);
        private static readonly Color Copper = new Color(190, 104, 52);
        private static readonly Color Dark = new Color(26, 26, 40);
        private static readonly Color Charge = new Color(150, 212, 255);

        private Vector2 from;
        private float seen;
        private int lit;

        protected override int Lasts => TeslaRepeater.NodeTicks;

        public override bool? CanDamage() => false;

        public override bool ShouldUpdatePosition() => false;

        private Vector2 Home => new Vector2(Projectile.ai[0], Projectile.ai[1]);

        public bool Stands => Age > Flight && Projectile.timeLeft > 16;

        protected override void Begins()
        {
            from = Projectile.Center;
            SoundEngine.PlaySound(SoundID.Item149 with { Volume = 0.6f, Pitch = 0.2f }, Projectile.Center);
        }

        protected override void Lives()
        {
            float t = Math.Min(1f, Age / (float)Flight);
            Projectile.Center = Vector2.Lerp(from, Home, 1f - (1f - t) * (1f - t)) + new Vector2(0f, t < 1f ? 0f : 2f * (float)Math.Sin(Age * 0.05f + Projectile.identity));

            if (Age == Flight)
            {
                SoundEngine.PlaySound(SoundID.Item93 with { Volume = 0.35f, Pitch = 0.3f }, Projectile.Center);
                ShotFx.Crackle(Projectile.Center, Charge, 3, 24f);
            }

            if (seen != Projectile.ai[2])
            {
                seen = Projectile.ai[2];
                lit = 8;
            }

            lit = Math.Max(0, lit - 1);
            Lighting.AddLight(Projectile.Center, 0.14f + 0.05f * lit, 0.24f + 0.06f * lit, 0.36f + 0.07f * lit);

            if (Mine && Stands)
            {
                Catch();
            }
        }

        private void Catch()
        {
            int type = ModContent.ProjectileType<TeslaBead>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile bead = Main.projectile[i];

                if (!bead.active || bead.owner != Projectile.owner || bead.type != type)
                {
                    continue;
                }

                Vector2 back = bead.velocity * 2f;
                float t = back.LengthSquared() < 1f ? 0f : MathHelper.Clamp(Vector2.Dot(bead.Center - Projectile.Center, back) / back.LengthSquared(), 0f, 1f);

                if (Vector2.DistanceSquared(bead.Center - back * t, Projectile.Center) < Touch * Touch && Throw(bead))
                {
                    bead.Kill();
                }
            }
        }

        // The way of it: through as many nodes as it can that see each other, to a foe the last one sees. No foe in
        // sight from any of them: the bead flies on.
        private bool Throw(Projectile bead)
        {
            Span<int> others = stackalloc int[TeslaRepeater.Nodes], way = stackalloc int[TeslaRepeater.Nodes], best = stackalloc int[TeslaRepeater.Nodes];
            int near = Others(others), count = 0;
            NPC foe = null;
            way[0] = Projectile.whoAmI;
            Longest(others[..near], way, 1, best, ref count, ref foe);

            if (foe == null)
            {
                return false;
            }

            int own = Projectile.damage;
            Projectile.damage = bead.damage;

            for (int i = 0; i < count; i++)
            {
                Projectile node = Main.projectile[best[i]];
                bool end = i == count - 1;
                Vector2 to = end ? foe.Center : Main.projectile[best[i + 1]].Center;
                Send<NodeArc>(node.Center, Vector2.Zero, end ? TeslaRepeater.ArcShare(count) : 1f, to.X, to.Y, end ? foe.whoAmI + 1 : 0f);
                node.ai[2]++;
                node.netUpdate = true;
            }

            Projectile.damage = own;
            return true;
        }

        // (three nodes at most: five ways to try)
        private static void Longest(ReadOnlySpan<int> others, Span<int> way, int length, Span<int> best, ref int count, ref NPC foe)
        {
            Vector2 at = Main.projectile[way[length - 1]].Center;

            if (length > count && Nearest(at, TeslaRepeater.ArcReach, n => Collision.CanHit(at, 0, 0, n.position, n.width, n.height)) is NPC seen)
            {
                foe = seen;
                count = length;
                way[..length].CopyTo(best);
            }

            foreach (int other in others)
            {
                Vector2 there = Main.projectile[other].Center;

                if (!way[..length].Contains(other) && Vector2.Distance(at, there) < TeslaRepeater.ArcReach && Collision.CanHit(at, 0, 0, there, 0, 0))
                {
                    way[length] = other;
                    Longest(others, way, length + 1, best, ref count, ref foe);
                }
            }
        }

        private int Others(Span<int> into)
        {
            int count = 0;

            for (int i = 0; i < Main.maxProjectiles && count < into.Length - 1; i++)
            {
                if (i != Projectile.whoAmI && Main.projectile[i] is { active: true } p && p.type == Type && p.owner == Projectile.owner && p.ModProjectile is TeslaNode { Stands: true })
                {
                    into[count++] = i;
                }
            }

            return count;
        }

        public override void OnKill(int timeLeft) => ShotFx.Shards(Projectile.Center, Steel, 6, 2.4f, 0.2f, 30, glowing: false);

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 at = Projectile.Center;
            float fade = Math.Min(1f, Projectile.timeLeft / 16f);
            ArtCells.Begin();

            // a Tesla coil in small: the ring on top, the winding, the foot
            SpellArt.Cells(at, 13f, 16f, (dx, dy) =>
            {
                float ex = dx / 12f, ey = (dy + 8f) / 5.4f, ring = ex * ex + ey * ey;

                if (ring < 1f)
                {
                    return ring < 0.2f && Math.Abs(dx) < 5f ? lit > 0 ? Color.White : Grey : ey < -0.35f ? dx < 3f ? Color.White : Steel : ey > 0.4f ? Grey : lit > 3 ? Color.White : dx < -5f ? Color.White : Steel;
                }

                if (dy >= -4f && dy < 10f)
                {
                    return Math.Abs(dx) < 3.6f ? (int)(dy + 40f) / 2 % 2 == 0 ? dx < 0f ? Brass : Copper : lit > 0 ? Charge : Dark : Color.Transparent;
                }

                return dy >= 10f && dy < 14f && Math.Abs(dx) < (dy < 12f ? 5f : 8f) ? dx < 0f ? Steel : Grey : Color.Transparent;
            });
            ArtCells.End(LitAt(at, 0.45f), Dark, fade);

            if (Age % 20 < 6 || lit > 0)
            {
                Vector2 out_ = (Hash(Age / 20 + Projectile.identity) * MathHelper.TwoPi).ToRotationVector2(), ring = at - new Vector2(0f, 8f) + out_ * new Vector2(12f, 5f);
                ShotFx.Arc(ring, ring + out_ * (12f + lit), Charge, 5f, Age / 2, fade);
            }

            return false;
        }
    }
}
