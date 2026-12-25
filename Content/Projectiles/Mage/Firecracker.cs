using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Mage
{
    // THE SPARK ROD'S CRACKERS (D-077, 2026-12-24): thrown at the cursor, they bounce and roll with the fuse
    // lit, and go off on the foe they touch or when it burns down. One that goes off sets off those beside
    // it, and every link of the chain bangs harder than the last: sow the floor, then drop one in.
    public class Firecracker : WaitingBlast
    {
        private static readonly Color Paper = new Color(214, 54, 44);
        private static readonly Color PaperLit = new Color(246, 112, 78);
        private static readonly Color PaperDark = new Color(142, 26, 40);
        private static readonly Color Band = new Color(255, 206, 92);
        private static readonly Color Cord = new Color(236, 224, 190);
        private static readonly Color Rim = new Color(58, 14, 26);
        private static readonly Color Spark = new Color(255, 236, 150);

        protected override int Lasts => SparkRod.FuseTicks + 40;

        protected override int Size => 10;

        protected override float Reach => SparkRod.BlastRadius * (Awakened ? SparkRod.AwakenedReach : 1f);

        protected override float ShareOf(int link) => 1f + SparkRod.LinkBonus * Math.Min(link, SparkRod.MostLinks);

        protected override void Begins()
        {
            Projectile.tileCollide = true;
            Projectile.rotation = Hash(Projectile.identity) * MathHelper.TwoPi;
        }

        protected override void Waits()
        {
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + SparkRod.Gravity, 14f);
            Projectile.rotation += Projectile.velocity.X * 0.07f;
            Vector2 fuse = Projectile.Center + new Vector2(0f, -8f).RotatedBy(Projectile.rotation);
            Lighting.AddLight(fuse, 0.4f, 0.3f, 0.1f);

            if (!Main.dedServ && Age % 2 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(fuse, new Vector2(Main.rand.NextFloat(-1f, 1f), Main.rand.NextFloat(-1.8f, -0.2f)), Main.rand.NextBool() ? Spark : Band, 12) { Gravity = 0.08f });
            }

            if (Mine && (Age >= SparkRod.FuseTicks || Touches()))
            {
                Blow(Projectile, 0);
            }
        }

        private bool Touches()
        {
            Rectangle near = Projectile.Hitbox;
            near.Inflate(7, 7);

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                if (Main.npc[i].CanBeChasedBy() && Main.npc[i].Hitbox.Intersects(near))
                {
                    return true;
                }
            }

            return false;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Projectile.velocity.X != oldVelocity.X)
            {
                Projectile.velocity.X = -oldVelocity.X * 0.6f;
            }

            if (Projectile.velocity.Y != oldVelocity.Y)
            {
                if (oldVelocity.Y > 2.5f)
                {
                    SoundEngine.PlaySound(SoundID.Dig with { Volume = 0.25f, Pitch = 0.7f }, Projectile.Center);
                }

                Projectile.velocity.Y = Math.Abs(oldVelocity.Y) > 1.6f ? -oldVelocity.Y * 0.45f : 0f;
                Projectile.velocity.X *= 0.9f;
            }

            return false;
        }

        // It bursts, and a breath later so do those beside it.
        protected override void Bursts()
        {
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.42f + 0.08f * Link, Pitch = 0.7f - 0.15f * Link, MaxInstances = 6 }, Projectile.Center);

            if (Mine)
            {
                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    Projectile p = Main.projectile[i];

                    if (p.active && p.owner == Projectile.owner && p.type == Type && p.ai[1] <= 0f && Vector2.Distance(p.Center, Projectile.Center) <= SparkRod.ChainReach * Projectile.scale)
                    {
                        Blow(p, Link + 1);
                    }
                }
            }

            if (Main.dedServ)
            {
                return;
            }

            ShotFx.Punch(Projectile.Center, 1f + 0.5f * Link, 6);
            ShotFx.Shards(Projectile.Center, PaperLit, 8, 4.5f, 0.2f, 34, false);       // the red paper
            ParticleBursts.Sparks(Projectile.Center, Spark, 10 + 3 * Link, 6f, 18);
        }

        protected override int Delay(int link) => link == 0 ? 0 : 5;

        public override bool PreDraw(ref Color lightColor)
        {
            if (Blown && Burst >= 0)
            {
                SpellArt.Blast(Projectile.Center, Radius, Burst / (float)BlastTicks, Projectile.identity, SpellArt.Fire);

                if (Burst < 6)
                {
                    ShotFx.Flare(Projectile.Center, Spark, 9 + 3 * Math.Min(Link, 3), 1f - Burst / 6f, Projectile.identity % 2 == 0);
                }

                return false;
            }

            // a red paper tube, gold at both ends, its cord burning down
            Vector2 up = new Vector2(0f, -1f).RotatedBy(Projectile.rotation);
            float left = 1f - Age / (float)SparkRod.FuseTicks;
            Color light = LitAt(Projectile.Center, 0.35f);
            ArtCells.Begin();
            ArtCells.Strip(Projectile.Center - up * 7f, up, 13f, 4.4f, (s, b) => s < 2.4f || s > 10.6f ? Band : b < -1.6f ? PaperLit : b > 1.8f ? PaperDark : Paper);
            Vector2 tip = Projectile.Center + up * 7f;

            for (int k = 0; k <= (int)(4f * left); k++)
            {
                tip += up.RotatedBy(0.5f * Math.Sin(k + Projectile.identity)) * 2f;
                ArtCells.Dot(tip, Cord);
            }

            ArtCells.End(light, Rim);
            ShotFx.Flare(tip, Spark, 1 + Age / 2 % 2, 1f, Age / 4 % 2 == 0);
            return false;
        }
    }
}
