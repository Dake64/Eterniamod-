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
    // THE FROST SWEEPER'S WALL (D-077, 2026-12-24): breathe on the air and it stands up solid. It keeps light foes out
    // and stops the shots a wall would stop; and a blast fired through it takes it along in splinters.
    public class IceWall : GunSpell
    {
        private const float Tall = 92f;
        private const float Wide = 30f;

        private static readonly Color White = new Color(246, 254, 255);
        private static readonly Color Pale = new Color(186, 230, 250);
        private static readonly Color Blue = new Color(112, 180, 232);
        private static readonly Color Deep = new Color(58, 104, 178);

        protected override int Lasts => FrostSweeper.WallTicks;

        public override bool? CanDamage() => false;

        public override bool ShouldUpdatePosition() => false;

        private float Grown => 1f - (float)Math.Pow(1f - Math.Min(1f, Age / 10f), 3);

        private Rectangle Body
        {
            get
            {
                int tall = (int)(Tall * Grown);
                return new Rectangle((int)(Projectile.Center.X - Wide / 2f), (int)Projectile.Center.Y - tall, (int)Wide, tall);
            }
        }

        protected override void Begins()
        {
            // one at a time
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile other = Main.projectile[i];

                if (other.active && other.owner == Projectile.owner && other.type == Type && other.whoAmI != Projectile.whoAmI)
                {
                    other.timeLeft = Math.Min(other.timeLeft, 12);
                }
            }

            SoundEngine.PlaySound(SoundID.Item28 with { Volume = 0.8f, Pitch = -0.2f }, Projectile.Center);
            ShotFx.Shards(Projectile.Center, Pale, 10, 4f, 0.22f, 30);
            ParticleBursts.Puff(Projectile.Center, new Color(206, 234, 246), 5, 30);
        }

        protected override void Lives()
        {
            Rectangle body = Body;
            Lighting.AddLight(body.Center.ToVector2(), 0.14f, 0.26f, 0.36f);

            // a foe is moved, and a foe's shot is stopped, where they are run: the server's
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC npc = Main.npc[i];

                    if (npc.active && Light(npc) && npc.Hitbox.Intersects(body))
                    {
                        // back out of it, whatever way it moves (some set their speed anew each tick)
                        float side = npc.Center.X < body.Center.X ? -1f : 1f;
                        npc.velocity.X = side * Math.Max(3f, Math.Abs(npc.velocity.X));
                        Vector2 back = npc.position + new Vector2(side * 6f, 0f);
                        npc.position = Collision.SolidCollision(back, npc.width, npc.height) ? npc.position : back;
                        npc.netUpdate |= Age % 6 == 0;
                    }
                }

                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    Projectile p = Main.projectile[i];

                    if (p.active && p.hostile && p.tileCollide && p.damage > 0 && p.Hitbox.Intersects(body))
                    {
                        p.Kill();
                    }
                }
            }

            if (!Mine || Age < 4)
            {
                return;
            }

            int shard = ModContent.ProjectileType<Guns.FrostShard>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == Projectile.owner && p.type == shard && p.Hitbox.Intersects(body))
                {
                    Shatter(p.velocity.SafeNormalize(Vector2.UnitX), p.damage);
                    return;
                }
            }
        }

        // The blast goes through it, and it goes with the blast.
        private void Shatter(Vector2 way, int damage)
        {
            Rectangle body = Body;
            Projectile.damage = damage;

            for (int i = 0; i < FrostSweeper.Splinters; i++)
            {
                float t = (i + 0.5f) / FrostSweeper.Splinters;
                Vector2 from = new Vector2(body.Center.X, body.Top + body.Height * t);
                Vector2 fan = way.RotatedBy((t - 0.5f) * 0.5f * (way.X < 0f ? -1f : 1f));
                Spawn<WallSplinter>(from, fan * (15f + 4f * Hash(i + Age)), FrostSweeper.SplinterShare, i, false);
            }

            Projectile.ai[2] = 1f;
            Projectile.netUpdate = true;
            Projectile.Kill();
        }

        public override void OnKill(int timeLeft)
        {
            Rectangle body = Body;
            bool broken = Projectile.ai[2] == 1f;
            SoundEngine.PlaySound(SoundID.Item27 with { Volume = broken ? 1f : 0.4f, Pitch = -0.2f }, body.Center.ToVector2());

            for (int i = 0; i < 5; i++)
            {
                ShotFx.Shards(new Vector2(body.Center.X, body.Top + body.Height * (i + 0.5f) / 5f), Pale, broken ? 5 : 2, broken ? 5f : 2f, 0.24f, 34);
            }

            if (broken)
            {
                ShotFx.Punch(body.Center.ToVector2(), 2.4f, 8);
                ParticleBursts.Flash(body.Center.ToVector2(), White, 1, 4, 8);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float height = Tall * Grown, fade = Math.Min(1f, Projectile.timeLeft / 12f);
            int seed = Projectile.identity;
            Vector2 foot = Projectile.Center;
            SpellArt.Fill(foot - new Vector2(0f, Tall * 0.5f), Wide * 0.9f, Tall * 0.5f + 4f, (dx, dy) =>
            {
                float up = Tall * 0.5f - dy;

                if (up < -2f || up > height)
                {
                    return Color.Transparent;
                }

                // three slabs, the middle one the tallest, their tops cut on the slant
                int slab = dx < -6f ? 0 : dx < 7f ? 1 : 2;
                float mid = slab == 0 ? -10f : slab == 1 ? 0.5f : 11f;
                float x = dx - mid, half = (slab == 1 ? 7.5f : 5.5f) + 1.6f * (1f - up / Tall);
                float top = height * (slab == 1 ? 1f : slab == 0 ? 0.74f : 0.86f) - (slab == 2 ? x + half : half - x) * 0.9f;

                if (Math.Abs(x) > half || up > top)
                {
                    return Color.Transparent;
                }

                if (Math.Abs(x) > half - 2f || up > top - 2.4f)
                {
                    return Veil(x < 0f || up > top - 2.4f ? White : Blue, 0.95f);
                }

                float crack = Math.Abs((x * 1.4f + up + seed * 11f + slab * 17f) % 31f);
                return crack < 1.6f ? Veil(White, 0.75f) : Veil(x < -1f ? Pale : up < height * 0.3f ? Deep : Blue, 0.68f);
            }, fade);
            return false;
        }
    }
}
