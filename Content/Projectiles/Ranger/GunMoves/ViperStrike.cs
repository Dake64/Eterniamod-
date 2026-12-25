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
    // THE RATTLER'S VIPER (D-077, 2026-12-24): the gun lets its snake out. It strikes as far as twelve tiles, bites, and
    // stays round the one it bit; while it does, every fang the gun spits slithers there by itself
    // (Guns.RattlerFang). Its foe dead, it goes on to the next.
    //
    // ai[0] the foe it is on (index plus one), ai[1] 0 striking, 1 on a foe, 2 going home.
    public class ViperStrike : GunSpell
    {
        private static readonly Color Pale = new Color(232, 240, 160);
        private static readonly Color Green = new Color(142, 190, 66);
        private static readonly Color Deep = new Color(62, 108, 52);
        private static readonly Color Dark = new Color(26, 42, 34);
        private static readonly Color Red = new Color(232, 60, 60);

        private int on;

        protected override int Lasts => 60;

        protected override int Size => 20;

        protected override int MostFoes => 1;

        private NPC Foe => FoeOf(Projectile.ai[0]);

        // The foe a shooter's viper is on, or null.
        public static NPC MarkOf(Player player) =>
            Find<ViperStrike>(player) is Projectile viper && viper.ai[1] == 1f ? FoeOf(viper.ai[0]) : null;

        protected override void Begins() => SoundEngine.PlaySound(SoundID.Item17 with { Volume = 0.8f, Pitch = -0.5f }, Projectile.Center);

        public override bool? CanDamage() => State == 0f ? null : false;

        protected override void Lives()
        {
            if (State == 1f)
            {
                Rides();
                return;
            }

            Vector2 home = Shoulder + new Vector2(Owner.direction * 20f, 0f);

            if (State == 0f)
            {
                Projectile.velocity *= 0.985f;

                if (Mine && (Vector2.Distance(home, Projectile.Center) > RattlerSMG.ViperReach || Age > 26))
                {
                    State = 2f;
                    Projectile.netUpdate = true;
                }

                return;
            }

            // missed, or done: back into the gun
            Vector2 to = home - Projectile.Center;
            Projectile.velocity = to.SafeNormalize(Vector2.UnitY) * 20f;

            if (Mine && to.Length() < 26f)
            {
                Projectile.Kill();
            }
        }

        private void Rides()
        {
            on++;

            if (Foe is not NPC foe)
            {
                if (Mine)
                {
                    // on to the next one
                    NPC next = Nearest(Projectile.Center, RattlerSMG.ViperLeap);
                    Projectile.ai[0] = next != null ? next.whoAmI + 1f : 0f;
                    State = next != null ? 1f : 2f;
                    Projectile.netUpdate = true;
                }

                return;
            }

            Projectile.Center = Vector2.Lerp(Projectile.Center, foe.Center, on < 8 ? 0.35f : 1f);
            Projectile.velocity = Vector2.Zero;

            if (!Main.dedServ && Age % 14 == 0)
            {
                ShotFx.Shards(foe.Center + Main.rand.NextVector2Circular(foe.width * 0.4f, foe.height * 0.4f), new Color(150, 230, 60), 1, 0.4f, 0.12f, 30);
            }
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Poisoned, RattlerSMG.PoisonTicks);
            SoundEngine.PlaySound(SoundID.NPCHit1 with { Volume = 0.6f, Pitch = 0.5f }, target.Center);
            ShotFx.Shards(Projectile.Center, new Color(150, 230, 60), 9, 3.4f, 0.2f, 30);

            if (!Mine)
            {
                return;
            }

            Projectile.ai[0] = target.whoAmI + 1f;
            State = 1f;
            Projectile.timeLeft = RattlerSMG.ViperTicks;
            Projectile.netUpdate = true;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Color light = LitAt(Projectile.Center, 0.25f);

            if (State == 1f && Foe is NPC foe)
            {
                Coil(foe, light, Math.Min(1f, Projectile.timeLeft / 14f));
                return false;
            }

            // out of the muzzle: a body that waves less the harder it strikes
            Vector2 from = Shoulder + new Vector2(Owner.direction * 22f, 2f), to = Projectile.Center;
            Vector2 span = to - from;
            float length = Math.Max(1f, span.Length());
            Vector2 along = span / length, side = along.RotatedBy(MathHelper.PiOver2);
            float sway = State == 0f ? 7f : 13f;
            ArtCells.Begin();

            for (float s = 0f; s < length - 6f; s += 2f)
            {
                float t = s / length;
                Vector2 at = from + along * s + side * sway * (float)(Math.Sin(t * 13f - Age * 0.5f) * Math.Sin(t * MathHelper.Pi));
                ArtCells.Dot(at, (int)(s / 6f) % 3 == 0 ? Deep : Green, 3);
                ArtCells.Dot(at + new Vector2(0f, 2f), Pale, 1);
            }

            Head(to, (State == 2f ? -along : along).ToRotation(), State == 0f ? 1f : 0f);
            ArtCells.End(light, Dark);
            return false;
        }

        // Round the foe: two loops, slowly tightening, and the head up on its shoulder.
        private void Coil(NPC foe, Color light, float fade)
        {
            float wide = MathHelper.Clamp(foe.width * 0.5f + 5f, 13f, 70f), tall = MathHelper.Clamp(foe.height * 0.22f, 6f, 26f);
            float squeeze = 1f - 0.06f * (float)Math.Sin(Age * 0.12f);
            ArtCells.Begin();

            for (int loop = 0; loop < 2; loop++)
            {
                Vector2 middle = foe.Center + new Vector2(0f, (loop - 0.5f) * tall * 1.5f + 2f);

                // (the half behind the foe is left out: it is behind)
                for (float a = -0.2f; a < MathHelper.Pi + 0.2f; a += 2f / wide)
                {
                    Vector2 at = middle + new Vector2((float)Math.Cos(a) * wide * squeeze, (float)Math.Sin(a) * tall * 0.7f);
                    ArtCells.Dot(at, (int)(a * 6f + loop) % 3 == 0 ? Deep : Green, 3);
                    ArtCells.Dot(at + new Vector2(0f, 2f), Pale, 1);
                }
            }

            int face = Owner.Center.X < foe.Center.X ? -1 : 1;
            Vector2 head = foe.Center + new Vector2(face * wide * 0.7f, -tall * 1.3f - 6f + 2f * (float)Math.Sin(Age * 0.12f));
            ArtCells.Line(foe.Center + new Vector2(face * wide * squeeze, -tall * 0.6f), head, Green, 3);
            Head(head, face > 0 ? 0.25f : MathHelper.Pi - 0.25f, Age % 60 < 10 ? 0.7f : 0f);
            ArtCells.End(light, Dark, fade);
        }

        private static void Head(Vector2 at, float turn, float open)
        {
            Vector2 way = turn.ToRotationVector2();
            Vector2 up = Math.Cos(turn) < 0.0 ? way.RotatedBy(MathHelper.PiOver2) : way.RotatedBy(-MathHelper.PiOver2);
            ArtCells.Strip(at - way * 9f, way, 22f, 9f, (s, b) =>
            {
                float d = Vector2.Dot(way.RotatedBy(MathHelper.PiOver2), up) * b;         // + up
                float half = s < 9f ? 3f + s * 0.45f : 7f - (s - 9f) * 0.36f;
                float gape = open * Math.Max(0f, s - 7f) * 0.4f;

                if (Math.Abs(d) > half + gape || s > 9f && Math.Abs(d) < gape)
                {
                    // fangs in the open mouth
                    return open > 0.5f && s > 15f && s < 18f && Math.Abs(d) < gape && d > 0f ? new Color(255, 252, 232) : Color.Transparent;
                }

                return s > 8f && s < 11.5f && d > 2f && d < 5f ? Red : d > 0f ? (s < 5f ? Deep : Green) : Pale;
            });
        }
    }
}
