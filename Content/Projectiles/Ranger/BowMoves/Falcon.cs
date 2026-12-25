using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Ranger.BowMoves
{
    // THE FALCON BOW'S FALCON (D-077, 2026-12-24): every third arrow opens its wings. It stoops on the foe nearest your
    // cursor, then climbs and wheels over you with the others, three at most. Whistle (right click) and all
    // of them stoop at once.
    //
    // ai[0] the foe it is set on (index plus one), ai[1] 0 stooping, 1 wheeling, 2 leaving; ai[2] its place in the ring.
    public class Falcon : BowSpell
    {
        private static readonly Color Pale = new Color(246, 236, 214);
        private static readonly Color Sand = new Color(206, 158, 100);
        private static readonly Color Brown = new Color(136, 90, 54);
        private static readonly Color Dark = new Color(74, 46, 36);

        private int wheeled;
        private int missed;
        private int facing = 1;

        protected override int Lasts => 900;

        protected override int Size => 22;

        protected override int MostFoes => 1;

        public bool Wheeling => State == 1f;

        // Down on this foe, this hard. On its archer's client.
        public void Stoop(NPC foe, int damage)
        {
            Projectile.ai[0] = foe.whoAmI + 1f;
            State = 0f;
            missed = 0;
            Projectile.damage = damage;
            Projectile.timeLeft = Lasts;
            Anew();
            Projectile.netUpdate = true;
        }

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item32 with { Volume = 0.7f, Pitch = 0.4f }, Projectile.Center);
            ShotFx.Shards(Projectile.Center, Pale, 4, 2f, 0.04f, 40, glowing: false);
        }

        protected override void Lives()
        {
            if (Math.Abs(Projectile.velocity.X) > 0.8f)
            {
                facing = Projectile.velocity.X < 0f ? -1 : 1;
            }

            switch ((int)State)
            {
                case 0:
                    Stoops();
                    break;

                case 1:
                    Wheels();
                    break;

                default:
                    Projectile.velocity = Vector2.Lerp(Projectile.velocity, new Vector2(facing * 7f, -9f), 0.08f);
                    break;
            }
        }

        private void Stoops()
        {
            NPC foe = FoeOf(Projectile.ai[0]);

            if (foe == null || ++missed > 90)
            {
                Climb();
                return;
            }

            Vector2 to = foe.Center - Projectile.Center;
            float speed = Math.Min(24f, 10f + missed * 0.7f);
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, to.SafeNormalize(Vector2.UnitY) * speed, 0.2f);
        }

        private void Climb()
        {
            if (Mine && State == 0f)
            {
                State = 1f;
                wheeled = 0;
                Projectile.netUpdate = true;
            }
        }

        private void Wheels()
        {
            Player owner = Owner;
            float turn = Age * 0.05f + Projectile.ai[2] * MathHelper.TwoPi / FalconBow.Flock;
            Vector2 place = owner.Center + new Vector2((float)Math.Cos(turn) * 62f, -86f + (float)Math.Sin(turn) * 16f);
            Vector2 to = place - Projectile.Center;
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, to * 0.12f, 0.14f);

            if (Projectile.velocity.Length() > 15f)
            {
                Projectile.velocity *= 0.9f;
            }

            if (Mine && (++wheeled > FalconBow.WheelTicks || owner.dead || owner.HeldItem.ModItem is not FalconBow))
            {
                State = 2f;
                Projectile.timeLeft = 50;
                Projectile.netUpdate = true;
            }
        }

        public override bool? CanDamage() => State == 0f ? null : false;

        public override bool? CanHitNPC(NPC target) => target.whoAmI + 1 == (int)Projectile.ai[0] ? base.CanHitNPC(target) : false;

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(SoundID.NPCHit1 with { Volume = 0.5f, Pitch = 0.6f }, target.Center);
            ParticleBursts.Sparks(target.Center, Pale, 6, 3.5f, 14);
            ShotFx.Shards(target.Center, Sand, 3, 1.6f, 0.04f, 44, glowing: false);
            Projectile.velocity = new Vector2(facing * 6f, -11f);
            Climb();
        }

        public override bool PreDraw(ref Color lightColor)
        {
            bool stooping = State == 0f && Projectile.velocity.Y > 1f;
            float beat = (float)Math.Sin(Age * (State == 1f ? 0.22f : 0.5f));
            float wing = stooping ? -0.9f : beat;                    // (folded back in the dive)
            float lean = MathHelper.Clamp(Projectile.velocity.Y * 0.05f, -0.7f, 1.1f);
            float cos = (float)Math.Cos(lean), sin = (float)Math.Sin(lean);
            float fade = State == 2f ? Math.Min(1f, Projectile.timeLeft / 30f) : 1f;
            Color light = LitAt(Projectile.Center, 0.25f);
            int look = facing;

            if (stooping)
            {
                Vector2 way = Projectile.velocity.SafeNormalize(Vector2.UnitY);
                ArtCells.Begin();
                ArtCells.Strip(Projectile.Center - way * 10f, -way, 52f, 6f, (s, b) => Math.Abs(b) < 6f * (1f - s / 52f) && ((int)(Math.Abs(b) / 2f) + (int)(s / 6f)) % 2 == 0 ? Glow(Pale, 0.5f * (1f - s / 52f)) : Color.Transparent);
                ArtCells.End(Color.White, Color.Transparent);
            }

            SpellArt.Fill(Projectile.Center, 34f, 34f, (dx, dy) =>
            {
                float fx = dx * look;
                float x = fx * cos + dy * sin, y = -fx * sin + dy * cos;     // + toward its beak, + down
                float body = x * x / 150f + y * y / 26f;
                float hx = x - 12f, hy = y + 3f;
                Color tone;

                // the head: a dark cap, an eye, a hooked beak
                if (hx * hx + hy * hy < 24f)
                {
                    tone = hx > 0.5f && hx < 2.8f && hy > -2f && hy < 0.2f ? new Color(22, 16, 20) : hy < -0.8f ? Dark : Pale;
                }
                else if (x > 15f && x < 21f && y > -4.4f && y < -4f + (21f - x) * 0.7f)
                {
                    tone = new Color(248, 194, 70);
                }
                else if (x < -8f && x > -24f && Math.Abs(y + 0.4f) < 2f + (-8f - x) * 0.2f)
                {
                    tone = (int)((x + 40f) / 4f) % 2 == 0 ? Brown : Sand;       // a barred tail
                }
                else if (body < 1f)
                {
                    tone = y > 0f ? ((int)((x + 40f) / 3f) + (int)((y + 40f) / 3f)) % 3 == 0 ? Brown : Pale : Brown;
                }
                else
                {
                    // the near wing: from the shoulder out, swept back, its fingers barred
                    float wx = 4f - x;                                         // back from the shoulder
                    float span = wing < 0f ? -wing : wing;
                    float up = wing >= 0f ? -y - 1f : y - 0f;

                    if (stooping)
                    {
                        return x < 5f && x > -22f && y < -2f && y > -2f - 5f * (1f - (5f - x) / 27f) ? light.MultiplyRGB(Dark) : Rim(body, hx, hy);
                    }

                    float tall = 6f + 24f * span;
                    float root = up / tall;

                    if (up <= 0f || root > 1f || wx < -2f + 12f * root * root || wx > 13f + 6f * root - 8f * root * root)
                    {
                        return Rim(body, hx, hy);
                    }

                    tone = root > 0.75f ? Dark : wx > 9f + 2f * root ? ((int)(up / 4f) % 2 == 0 ? Dark : Sand) : (int)(up / 5f) % 2 == 0 ? Brown : Sand;
                }

                return light.MultiplyRGB(tone);
            }, fade);
            return false;
        }

        // A dark line round the body and the head.
        private static Color Rim(float body, float hx, float hy) =>
            body < 1.5f || hx * hx + hy * hy < 40f ? new Color(36, 22, 22) : Color.Transparent;
    }
}
