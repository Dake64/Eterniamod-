using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Guardian;

namespace Eternia.Content.Projectiles.Ranger.BowMoves
{
    // THE CORRUPT HUNTER'S BURROW (D-077, 2026-12-24): an arrow that strikes the ground does not stop there. It turns into
    // a small devourer, runs under the dirt to the foe nearest where it went in, and comes out through them:
    // up, over, and down again.
    //
    // ai[0] the foe it hunts (index plus one), ai[1] 0 burrowing, 1 leaping.
    public class BurrowingDevourer : BowSpell
    {
        private const int Rings = 7;
        private const float Gravity = 0.42f;

        private static readonly Color[] Hide = { new Color(206, 176, 226), new Color(142, 108, 176), new Color(92, 66, 128), new Color(38, 24, 60) };
        private static readonly Color Ichor = new Color(255, 214, 70);

        private readonly Vector2[] path = new Vector2[Rings * 3 + 1];
        private int leapt;

        protected override int Lasts => 170;

        protected override int Size => 24;

        private bool Leaping => State == 1f;

        public override bool? CanDamage() => Leaping ? null : false;

        public override bool ShouldUpdatePosition() => Leaping;

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.WormDig with { Volume = 0.8f }, Projectile.Center);
            ShotFx.Shards(Projectile.Center, new Color(120, 96, 110), 8, 3f, 0.25f, 24, glowing: false);
        }

        protected override void Lives()
        {
            NPC foe = FoeOf(Projectile.ai[0]);

            if (!Leaping)
            {
                Digs(foe);
            }
            else
            {
                Projectile.velocity.Y += Gravity;
                Projectile.rotation = Projectile.velocity.ToRotation();
                leapt++;

                // (home again, under the dirt)
                if (Projectile.velocity.Y > 0f && leapt > 10 && Collision.SolidCollision(Projectile.Center - new Vector2(4f), 8, 8))
                {
                    if (Projectile.timeLeft > 14)
                    {
                        Projectile.timeLeft = 14;
                        Dirt(Projectile.Center, 6);
                    }
                }
            }

            for (int i = path.Length - 1; i > 0; i--)
            {
                path[i] = path[i - 1];
            }

            path[0] = Projectile.Center;
        }

        private void Digs(NPC foe)
        {
            float toX = foe?.Center.X ?? Projectile.Center.X;
            float step = MathHelper.Clamp(toX - Projectile.Center.X, -CorruptHunter.DigSpeed, CorruptHunter.DigSpeed);
            float x = Projectile.Center.X + step;
            float? floor = ShieldGround.Floor(x, Projectile.Center.Y - 14f, 4, 7);

            if (floor is float ground)
            {
                Projectile.Center = new Vector2(x, ground + 14f);
            }

            if (Age % 3 == 0)
            {
                Dirt(Projectile.Center - new Vector2(0f, 14f), 1);
            }

            // under them, or at the edge of a drop, or tired of it: up
            if (Mine && (foe == null || floor == null || Math.Abs(toX - x) < 10f && Age > 8 || Age > 90))
            {
                float rise = foe == null ? 90f : MathHelper.Clamp(Projectile.Center.Y - foe.Center.Y + 46f, 90f, 420f);
                float speed = (float)Math.Sqrt(2f * Gravity * rise);
                float air = speed / Gravity;
                Projectile.velocity = new Vector2(foe == null ? 0f : MathHelper.Clamp((toX - Projectile.Center.X) / air + foe.velocity.X * 0.6f, -7f, 7f), -speed);
                Projectile.velocity.X += Projectile.velocity.X >= 0f ? 1.1f : -1.1f;
                State = 1f;
                Projectile.netUpdate = true;
            }
        }

        private static void Dirt(Vector2 at, int count)
        {
            if (Main.dedServ)
            {
                return;
            }

            for (int i = 0; i < count; i++)
            {
                int dust = Dust.NewDust(at - new Vector2(8f, 6f), 16, 8, DustID.Dirt, 0f, -2.6f, 60, default, 1.2f);
                Main.dust[dust].noGravity = false;
            }
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Ichor, 300);
            SoundEngine.PlaySound(SoundID.NPCHit2 with { Volume = 0.6f, Pitch = -0.2f }, target.Center);
            ShotFx.Shards(target.Center, Ichor, 7, 3.4f, 0.2f, 26);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (!Leaping)
            {
                // the ground lifts over it
                Vector2 top = Projectile.Center - new Vector2(0f, 14f);
                ArtCells.Begin();

                for (int i = -7; i <= 7; i++)
                {
                    int tall = (int)(4.4f * Math.Cos(i * 0.21f) + Hash(i + Age / 3) * 1.6f);

                    for (int y = 0; y < tall; y++)
                    {
                        ArtCells.Dot(top + new Vector2(i * 2f, -y * 2f), y == tall - 1 ? new Color(164, 128, 150) : new Color(104, 78, 100));
                    }
                }

                ArtCells.End(LitAt(top, 0.15f), new Color(36, 24, 40));
                return false;
            }

            Color light = LitAt(Projectile.Center, 0.25f);

            // its rings, last first, each smaller than the one before
            for (int i = Rings; i >= 1; i--)
            {
                Vector2 at = path[Math.Min(path.Length - 1, i * 3 - 1)];

                if (at == Vector2.Zero || at == path[path.Length - 1] && i < Rings || Buried(at))
                {
                    continue;
                }

                float r = 10f - i * 0.95f;
                ArtCells.Begin();
                Disc(at, r, (x, y) => x * x + (y + r * 0.5f) * (y + r * 0.5f) < r * r * 0.2f ? Hide[0] : y < r * 0.1f ? Hide[1] : Hide[2]);
                ArtCells.End(light, Hide[3]);
            }

            if (Buried(Projectile.Center))
            {
                return false;
            }

            // the head: two hooked jaws open round the arrow's point, three yellow eyes
            Vector2 way = Projectile.rotation.ToRotationVector2(), side = new Vector2(-way.Y, way.X);
            float open = Projectile.velocity.Y < 0f ? 1f : 0.35f;
            ArtCells.Begin();
            Disc(Projectile.Center, 12f, (x, y) => y < -4f ? Hide[0] : y < 4f ? Hide[1] : Hide[2]);

            for (int s = -1; s <= 1; s += 2)
            {
                Vector2 root = Projectile.Center + way * 8f + side * (s * 7f);
                Vector2 bend = root + way * 9f + side * (s * 5f * open);
                Vector2 tip = bend + way * 7f - side * (s * 5f);
                ArtCells.Line(root, bend, new Color(238, 226, 196), 2);
                ArtCells.Line(bend, tip, new Color(255, 250, 230));
                ArtCells.Dot(Projectile.Center + way * 3f + side * (s * 5f), Ichor, 2);
            }

            ArtCells.Dot(Projectile.Center - way * 3f, Ichor);
            ArtCells.End(light, Hide[3]);
            return false;
        }

        // Under the ground nobody sees it.
        private static bool Buried(Vector2 at)
        {
            Point tile = at.ToTileCoordinates();
            return WorldGen.InWorld(tile.X, tile.Y, 2) && WorldGen.SolidTile(tile.X, tile.Y);
        }

        private static void Disc(Vector2 centre, float radius, Func<float, float, Color> shade)
        {
            for (float y = -radius; y <= radius; y += 2f)
            {
                for (float x = -radius; x <= radius; x += 2f)
                {
                    if (x * x + y * y <= radius * radius)
                    {
                        ArtCells.Dot(centre + new Vector2(x, y), shade(x, y));
                    }
                }
            }
        }
    }
}
