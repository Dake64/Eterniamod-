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
    // THE COIL PISTOL'S COIN (D-077, 2026-12-24): flipped up to where you look. It is metal and the pistol is a magnet: shoot
    // it, and it leaves as a rail -- to the next coin in the air, if there is one, and the last of them to
    // the nearest foe, the harder the more coins it went through.
    //
    // ai[0] the way of the slug that struck it; ai[1] 0 turning in the air, n: struck, the nth of its shot.
    public class FlippedCoin : GunSpell
    {
        public const float Gravity = 0.28f;

        private const int Hop = 4;
        private const float Touch = 20f;
        private const float Pull = 110f;

        private static readonly Color Gold = new Color(255, 214, 96);
        private static readonly Color Pale = new Color(255, 248, 204);
        private static readonly Color Bronze = new Color(182, 118, 40);
        private static readonly Color Dark = new Color(62, 34, 20);
        private static readonly Color Field = new Color(112, 190, 255);

        private int struck;

        protected override int Lasts => 90;

        protected override int Size => 12;

        public override bool? CanDamage() => false;

        public override bool ShouldUpdatePosition() => State == 0f;

        public bool Flies => State == 0f && Age > 1;

        protected override void Begins() => SoundEngine.PlaySound(SoundID.CoinPickup with { Volume = 0.7f, Pitch = 0.35f }, Projectile.Center);

        // A slug, or another coin, struck it: the nth of the shot. On the shooter's client.
        public void Strike(int nth, float way, int damage)
        {
            State = nth;
            Projectile.ai[0] = way;
            Projectile.damage = damage;
            Projectile.velocity = Vector2.Zero;
            Projectile.timeLeft = Hop + 12;
            Projectile.netUpdate = true;
        }

        protected override void Lives()
        {
            if (State > 0f)
            {
                if (++struck == 1)
                {
                    float high = Math.Min(3f, State) * 0.22f;
                    SoundEngine.PlaySound(SoundID.Item35 with { Volume = 0.7f, Pitch = 0.1f + high }, Projectile.Center);
                    ParticleBursts.Ring(Projectile.Center, Gold, 4f, 26f + 8f * State, 14, 2);
                    ShotFx.Twinkle(Projectile.Center, Color.White, 5, 12);
                }

                if (struck == Hop && Mine)
                {
                    Leave();
                }

                return;
            }

            Projectile.velocity.Y += Gravity;
            Projectile.velocity.X *= 0.99f;
            Lighting.AddLight(Projectile.Center, 0.3f, 0.24f, 0.08f);

            if (Projectile.velocity.Y > 0f && Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height))
            {
                SoundEngine.PlaySound(SoundID.CoinPickup with { Volume = 0.35f, Pitch = -0.2f }, Projectile.Center);
                ShotFx.Shards(Projectile.Center, Gold, 3, 1.6f, 0.2f, 20, glowing: false);
                Projectile.Kill();
                return;
            }

            if (Mine && Flies)
            {
                Catch();
            }
        }

        // The pistol's slugs bend to it from close by, and the one that touches it is spent on it.
        private void Catch()
        {
            int type = ModContent.ProjectileType<CoilSlug>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile slug = Main.projectile[i];

                if (!slug.active || slug.owner != Projectile.owner || slug.type != type)
                {
                    continue;
                }

                // (it goes two steps a tick: anywhere on the last two counts)
                Vector2 back = slug.velocity * 2f;
                float t = back.LengthSquared() < 1f ? 0f : MathHelper.Clamp(Vector2.Dot(slug.Center - Projectile.Center, back) / back.LengthSquared(), 0f, 1f);
                Vector2 to = Projectile.Center - (slug.Center - back * t);

                if (to.LengthSquared() < Touch * Touch)
                {
                    int damage = slug.damage;
                    float way = slug.velocity.ToRotation();
                    slug.Kill();
                    Strike(1, way, damage);
                    return;
                }

                if (to.LengthSquared() < Pull * Pull && Vector2.Dot(slug.velocity, to) > 0f)
                {
                    float speed = slug.velocity.Length();
                    slug.velocity = Vector2.Lerp(slug.velocity / speed, Vector2.Normalize(to), 0.4f).SafeNormalize(Vector2.UnitX) * speed;
                }
            }
        }

        private void Leave()
        {
            Vector2 at = Projectile.Center;
            FlippedCoin next = null;
            float near = CoilPistol.HopReach;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                if (Main.projectile[i] is { active: true } p && p.owner == Projectile.owner && p.ModProjectile is FlippedCoin { Flies: true } coin && Vector2.Distance(p.Center, at) < near)
                {
                    near = Vector2.Distance(p.Center, at);
                    next = coin;
                }
            }

            if (next != null)
            {
                Vector2 there = next.Projectile.Center;
                Send<CoinRay>(at, Vector2.Zero, 1f, there.X, there.Y);
                next.Strike((int)State + 1, Projectile.ai[0], Projectile.damage);
                return;
            }

            NPC foe = Nearest(at, CoilPistol.RailReach, n => Collision.CanHit(at, 0, 0, n.position, n.width, n.height));
            Vector2 way = foe != null ? (foe.Center - at).SafeNormalize(Vector2.UnitX) : Projectile.ai[0].ToRotationVector2();
            Vector2 end = at + way * (foe != null ? Vector2.Distance(foe.Center, at) + 90f : CoilPistol.RailReach);
            Send<CoinRay>(at, Vector2.Zero, CoilPistol.RailShare((int)State), end.X, end.Y, State);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 at = Projectile.Center;

            if (State > 0f)
            {
                // white-hot, the field shut round it
                float t = struck / (float)(Hop + 12), r = 9f * (1f - t);
                ArtCells.Begin();
                ArtCells.Band(at, r + 5f, r + 8f, 0f, MathHelper.TwoPi, (s, b) => (int)(s * 12f + struck * 0.5f) % 3 == 0 ? Color.Transparent : Field);
                SpellArt.Cells(at, r, r, (dx, dy) => dx * dx + dy * dy < r * r ? (dx * dx + dy * dy < r * r * 0.5f ? Color.White : Pale) : Color.Transparent);
                ArtCells.End(Color.White, Bronze, 1f - t);
                return false;
            }

            // end over end: a disc that is an edge twice a turn
            float turn = Age * 0.42f + Projectile.identity, wide = Math.Abs((float)Math.Cos(turn)) * 7f + 1.4f;
            bool face = Math.Cos(turn) > 0.0;
            ArtCells.Begin();
            SpellArt.Cells(at, 8f, 8f, (dx, dy) =>
            {
                float d = dx * dx / (wide * wide) + dy * dy / 49f;

                if (d > 1f)
                {
                    return Color.Transparent;
                }

                return d > 0.62f ? (dx + dy < 0f ? Pale : Bronze) : wide > 4f && Math.Abs(dx) < 1.4f && Math.Abs(dy) < 3.4f ? (face ? Bronze : Pale) : Gold;
            });
            ArtCells.End(LitAt(at, 0.6f), Dark);

            if (Age % 14 < 3)
            {
                ShotFx.Flare(at + new Vector2(-2f, -3f), Pale, 4, 0.8f);
            }

            return false;
        }
    }
}
