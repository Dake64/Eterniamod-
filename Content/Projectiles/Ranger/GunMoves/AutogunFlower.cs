using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Ranger.GunMoves
{
    // THE CHLOROPHYTE AUTOGUN'S FLOWER (D-077, 2026-12-24): the bulb out of its magazine, planted. It roots, grows a
    // stem and a head with a barrel in it, and shoots its seeds whenever the gun it came from shoots; left
    // alone, it looks for a foe by itself, and takes its time.
    //
    // ai[0] where it looks; ai[1] the shots it has fired (they open its petals).
    public class AutogunFlower : GunSpell
    {
        private const float Stem = 40f;

        private static readonly Color Leaf = new Color(126, 214, 84);
        private static readonly Color Green = new Color(64, 146, 70);
        private static readonly Color Deep = new Color(28, 78, 58);
        private static readonly Color Petal = new Color(250, 124, 188);
        private static readonly Color Pink = new Color(196, 60, 142);
        private static readonly Color Yellow = new Color(255, 226, 112);
        private static readonly Color Dark = new Color(20, 34, 40);

        private uint firedAt;
        private int kick;
        private float seen;

        protected override int Lasts => ChlorophyteAutogun.FlowerTicks;

        public override bool? CanDamage() => false;

        public override bool ShouldUpdatePosition() => false;

        private float Grown => 1f - (float)Math.Pow(1f - Math.Min(1f, Age / 24f), 3);

        private Vector2 Head => Projectile.Center - new Vector2(3f * (float)Math.Sin(Age * 0.05f), Stem * Grown);

        // The floor under a point; over a pit it hangs on the air by its own roots.
        public static Vector2 Foot(Vector2 at) => new Vector2(at.X, Guardian.ShieldGround.Floor(at.X, at.Y, 4, 16) ?? at.Y + Stem / 2f);

        protected override void Begins()
        {
            firedAt = Main.GameUpdateCount;
            SoundEngine.PlaySound(SoundID.Grass with { Volume = 0.8f, Pitch = -0.2f }, Projectile.Center);
            ShotFx.Shards(Projectile.Center, Leaf, 10, 3f, 0.14f, 34, glowing: false);

            // one garden: the one before it withers
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile other = Main.projectile[i];

                if (other.active && other.owner == Projectile.owner && other.type == Type && other.whoAmI != Projectile.whoAmI)
                {
                    other.timeLeft = Math.Min(other.timeLeft, 16);
                }
            }
        }

        // The gun fired there: so does it. On the shooter's client.
        public void Join(Vector2 at, int damage)
        {
            if (Age < 20 || Projectile.timeLeft < 16)
            {
                return;
            }

            firedAt = Main.GameUpdateCount;
            Projectile.damage = damage;
            Seed(at);
        }

        private void Seed(Vector2 at)
        {
            Vector2 way = (at - Head).SafeNormalize(-Vector2.UnitY);
            Projectile.ai[0] = way.ToRotation();
            State++;
            Projectile.netUpdate = true;
            Spawn<FlowerSeed>(Head + way * 14f, way * 15f, ChlorophyteAutogun.SeedShare, State % 2f, false);
        }

        protected override void Lives()
        {
            if (seen != State)
            {
                seen = State;
                kick = 8;
                SoundEngine.PlaySound(SoundID.Item17 with { Volume = 0.45f, Pitch = 0.2f }, Projectile.Center);
            }

            kick = Math.Max(0, kick - 1);
            Lighting.AddLight(Head, 0.24f, 0.3f, 0.14f);

            if (!Main.dedServ && Age % 40 == 0)
            {
                ParticleBursts.Motes(Head, Yellow, 1, 8f, 50);
            }

            if (Mine && Main.GameUpdateCount - firedAt >= ChlorophyteAutogun.AloneEvery && Nearest(Head, ChlorophyteAutogun.FlowerReach, n => Collision.CanHit(Head, 0, 0, n.position, n.width, n.height)) is NPC foe)
            {
                firedAt = Main.GameUpdateCount;
                Seed(foe.Center);
            }
        }

        public override void OnKill(int timeLeft) => ShotFx.Shards(Head, Petal, 9, 2.4f, 0.05f, 50, glowing: false);

        public override bool PreDraw(ref Color lightColor)
        {
            float grown = Grown, fade = Math.Min(1f, Projectile.timeLeft / 16f);
            Vector2 foot = Projectile.Center, head = Head;
            Vector2 way = Projectile.ai[0].ToRotationVector2(), side = way.RotatedBy(MathHelper.PiOver2);
            head -= way * kick * 0.6f;
            ArtCells.Begin();

            // roots, stem, two leaves
            for (int i = -2; i <= 2; i++)
            {
                ArtCells.Line(foot + new Vector2(i * 2f, -4f), foot + new Vector2(i * 9f * grown, 2f), i % 2 == 0 ? Green : Deep, 1);
            }

            Vector2 bend = foot + new Vector2(5f, -Stem * 0.5f * grown);

            for (float t = 0f; t <= 1f; t += 0.05f)
            {
                Vector2 at = Vector2.Lerp(Vector2.Lerp(foot, bend, t), Vector2.Lerp(bend, head, t), t);
                ArtCells.Dot(at, (int)(t * 20f) % 4 == 0 ? Leaf : Green, 2);
            }

            for (int i = -1; i <= 1; i += 2)
            {
                Vector2 out_ = new Vector2(i * 0.92f, -0.4f);
                ArtCells.Strip(bend + new Vector2(0f, i * 5f), Vector2.Normalize(out_), 17f * grown, 5f, (s, b) => Math.Abs(b) > 4.4f * (float)Math.Sin(MathHelper.Pi * Math.Min(1f, s / 17f)) ? Color.Transparent : Math.Abs(b) < 1f ? Deep : b < 0f ? Leaf : Green);
            }

            if (grown > 0.5f)
            {
                // the head: petals behind, a barrel out of the middle
                float open = 0.75f + 0.25f * Math.Min(1f, kick / 6f);

                for (int i = 0; i < 6; i++)
                {
                    Vector2 out_ = (Projectile.ai[0] + MathHelper.TwoPi * (i + 0.5f) / 6f).ToRotationVector2();
                    ArtCells.Strip(head, out_, 17f * open, 6f, (s, b) => Math.Abs(b) > 1.6f + 4.2f * (float)Math.Sin(MathHelper.Pi * Math.Min(1f, s / (17f * open))) ? Color.Transparent : s < 7f ? Pink : Math.Abs(b) < 1f ? Pink : Petal);
                }

                ArtCells.Strip(head - way * 4f, way, 21f, 5f, (s, b) => Math.Abs(b) > (s > 18f ? 4.6f : s < 9f ? 4.6f : 3f) ? Color.Transparent : s > 19f ? Dark : b < -0.6f ? Yellow : s < 9f ? new Color(230, 160, 60) : Green);
            }

            ArtCells.End(LitAt(foot, 0.3f), Dark, fade);
            return false;
        }
    }
}
