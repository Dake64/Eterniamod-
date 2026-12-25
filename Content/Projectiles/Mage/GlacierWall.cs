using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Globals;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Guardian;

namespace Eternia.Content.Projectiles.Mage
{
    // THE GLACIAL SCEPTER'S WALL (D-077, 2026-12-24): a wall of ice stood up at the cursor. Whoever wades
    // through it goes slowly. Strike it yourself with the scepter's crystal, and the whole wall breaks and
    // flies on the way the crystal went.
    public class GlacierWall : StaffSpell
    {
        private const int Grows = 12;
        private const int Prisms = 7;
        private const float Wide = 74f;

        private static readonly Color White = new Color(244, 253, 255);
        private static readonly Color Pale = new Color(184, 234, 252);
        private static readonly Color Blue = new Color(108, 182, 232);
        private static readonly Color Deep = new Color(54, 108, 178);
        private static readonly Color Rim = new Color(22, 46, 92);

        protected override int Lasts => GlacialScepter.WallTicks;

        public override bool? CanDamage() => false;

        private float Grown => (1f - (float)Math.Pow(1f - MathHelper.Clamp(Age / (float)Grows, 0f, 1f), 3)) * MathHelper.Clamp(Projectile.timeLeft / 20f, 0f, 1f);

        private Rectangle Body
        {
            get
            {
                int tall = (int)(GlacialScepter.WallTall * Grown);
                return new Rectangle((int)(Projectile.Center.X - Wide / 2f), (int)Projectile.Center.Y - tall, (int)Wide, tall + 4);
            }
        }

        // The floor under a point, or the point itself: over a pit the wall hangs in the air.
        public static Vector2 Foot(Vector2 at) => new Vector2(at.X, ShieldGround.Floor(at.X, at.Y, 6, 14) ?? at.Y + GlacialScepter.WallTall / 2f);

        protected override void Begins()
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile other = Main.projectile[i];

                if (other.active && other.owner == Projectile.owner && other.type == Type && other.whoAmI != Projectile.whoAmI)
                {
                    other.timeLeft = Math.Min(other.timeLeft, 20);
                }
            }

            SoundEngine.PlaySound(SoundID.Item28 with { Volume = 0.7f, Pitch = -0.4f }, Projectile.Center);
            ShotFx.Shards(Projectile.Center, Pale, 14, 5f, 0.25f, 30);
            ParticleBursts.Puff(Projectile.Center, new Color(208, 236, 246), 6, 34);
        }

        protected override void Lives()
        {
            Rectangle body = Body;
            Lighting.AddLight(body.Center.ToVector2(), 0.14f, 0.26f, 0.36f);

            if (!Main.dedServ && Age % 10 == 0)
            {
                ParticleBursts.Motes(new Vector2(Main.rand.Next(body.Left, body.Right), Main.rand.Next(body.Top, body.Bottom)), Pale, 1, 3f, 40);
            }

            if (!Mine)
            {
                return;
            }

            if (Age % 20 == 0)
            {
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    if (Main.npc[i].CanBeChasedBy() && Main.npc[i].Hitbox.Intersects(body))
                    {
                        ElementalStatusGlobalNPC.Chill(Main.npc[i], deep: true, 60);
                    }
                }
            }

            int bolt = ModContent.ProjectileType<ElementalArsenalBolt>();

            for (int i = 0; Age > Grows / 2 && i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == Projectile.owner && p.type == bolt && (int)p.ai[1] == ElementalSignature.Glacier && p.Hitbox.Intersects(body))
                {
                    Break(p);
                    return;
                }
            }
        }

        // The crystal strikes it: the wall goes with it.
        private void Break(Projectile crystal)
        {
            Vector2 way = crystal.velocity.SafeNormalize(Vector2.UnitX);
            int shards = GlacialScepter.WallShards + (Awakened ? GlacialScepter.AwakenedShards : 0);
            Rectangle body = Body;

            for (int i = 0; i < shards; i++)
            {
                float t = (i + 0.5f) / shards;
                Vector2 from = new Vector2(body.Center.X + (i % 2 * 2 - 1) * 14f, body.Top + body.Height * t);
                Vector2 to = body.Center.ToVector2() + way * GlacialScepter.ShardReach + way.RotatedBy(MathHelper.PiOver2) * (t - 0.5f) * GlacialScepter.ShardSpread;
                Spawn<GlacierShard>(from, (to - from).SafeNormalize(way) * (16f + 4f * Hash(i + Age)), GlacialScepter.ShardShare, i);
            }

            crystal.Kill();
            Projectile.Kill();
        }

        public override void OnKill(int timeLeft)
        {
            if (timeLeft <= 0 || Main.dedServ)
            {
                return;
            }

            Rectangle body = Body;
            SoundEngine.PlaySound(SoundID.Item27 with { Volume = 1f, Pitch = -0.35f }, body.Center.ToVector2());
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.35f, Pitch = 0.3f }, body.Center.ToVector2());
            ShotFx.Punch(body.Center.ToVector2(), 3f, 9);
            ParticleBursts.Flash(body.Center.ToVector2(), Pale, 2, 5, 10);

            for (int i = 0; i < 26; i++)
            {
                Vector2 at = new Vector2(Main.rand.Next(body.Left, body.Right), Main.rand.Next(body.Top, body.Bottom + 1));
                ParticleSystem.Spawn(new PixelParticle(at, Main.rand.NextVector2Circular(3.5f, 3.5f), i % 3 == 0 ? White : Pale, 34, i % 4 == 0 ? 2 : 1) { Gravity = 0.18f });
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float grown = Grown;
            Color light = LitAt(Projectile.Center - new Vector2(0f, 40f), 0.5f);
            int[] order = { 0, 6, 2, 4, 1, 5, 3 };

            foreach (int i in order)
            {
                float mid = i - (Prisms - 1) / 2f;
                float rise = GlacialScepter.WallTall * grown * (1f - 0.055f * mid * mid + 0.1f * (Hash(i + 3) - 0.5f));
                float lean = mid * 0.07f + 0.05f * (Hash(i + 9) - 0.5f);
                Vector2 foot = Projectile.Center + new Vector2(mid * 10.5f, 4f);
                Vector2 along = new Vector2((float)Math.Sin(lean), -(float)Math.Cos(lean));
                float half = 7.4f + 2f * Hash(i + 21);
                bool front = i % 2 == 1;

                if (rise < 4f)
                {
                    continue;
                }

                // a prism: three faces, a slanted top, a seam of light where two of them meet
                ArtCells.Begin();
                ArtCells.Strip(foot, along, rise, half + 1f, (s, b) =>
                {
                    float top = rise - 10f - b * (i % 2 == 0 ? 0.9f : -0.7f);

                    if (Math.Abs(b) > half - (s < 6f ? 0f : 0.6f) || s > top)
                    {
                        return Color.Transparent;
                    }

                    if (s > top - 3f)
                    {
                        return White;
                    }

                    bool crack = Math.Abs(b - 3f * Math.Sin(s * 0.16f + i * 2f)) < 1f && (s + i * 13f) % 44f < 18f;
                    float third = b / half;
                    Color face = third < -0.42f ? Pale : third < 0.34f ? Blue : Deep;
                    return Math.Abs(third + 0.42f) < 0.13f || crack ? White : front ? face : Color.Lerp(face, Deep, 0.35f);
                });
                ArtCells.End(light, Rim, 0.94f);
            }

            if (Age % 70 < 9)
            {
                ShotFx.Flare(Projectile.Center + new Vector2(-14f, -GlacialScepter.WallTall * 0.7f * grown), White, 3);
            }

            return false;
        }
    }
}
