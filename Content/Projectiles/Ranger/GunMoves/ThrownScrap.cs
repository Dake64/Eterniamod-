using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.GunMoves
{
    // THE SCRAP PISTOL, THROWN (D-077, 2026-12-24): it was never going to last. End over end, it bursts on the first
    // thing it meets, harder for every round left in it; and the bits fly home and are a pistol again.
    //
    // ai[0] the rounds left in it; ai[1] 0 flying, 1 burst.
    public class ThrownScrap : GunSpell
    {
        private const int Bits = 7;
        private static readonly Color Iron = new Color(150, 150, 160);
        private static readonly Color Rust = new Color(176, 102, 62);
        private static readonly Color Fire = new Color(255, 178, 84);
        private static readonly Color Dark = new Color(46, 40, 46);

        // The least its bits take to come home; how long they have, and how long they have been at it.
        private const int Home = 16;

        private int whole = Home;
        private int since;

        protected override int Lasts => 90;

        protected override int Size => 18;

        protected override int MostFoes => 5;

        private bool Burst => State == 1f;

        private float Reach => ScrapPistol.BurstReach + 3f * Projectile.ai[0];

        protected override void Begins() => SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 0.2f }, Projectile.Center);

        public override bool ShouldUpdatePosition() => !Burst;

        public override bool? CanDamage() => Burst && since <= 3 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, Reach);

        protected override void Lives()
        {
            // (it is not in the hand)
            if (Owner.HeldItem.ModItem is ScrapPistol)
            {
                Moves.TakeGun();
            }

            if (!Burst)
            {
                Projectile.velocity.Y += 0.32f;
                Projectile.rotation += 0.34f * (Projectile.velocity.X < 0f ? -1 : 1);

                if (!Main.dedServ && Age % 3 == 0)
                {
                    ParticleSystem.Spawn(new PixelParticle(Projectile.Center, Main.rand.NextVector2Circular(0.6f, 0.6f), Fire, 14));
                }

                bool wall = Collision.SolidCollision(Projectile.position, Projectile.width, Projectile.height);

                if (Mine && (wall || Age >= ScrapPistol.RebuildTicks - Home || Nearest(Projectile.Center, 12f) != null))
                {
                    State = 1f;
                    Projectile.netUpdate = true;
                }

                return;
            }

            if (++since == 1)
            {
                // (home when the hand can fire again)
                Projectile.timeLeft = whole = Math.Max(Home, ScrapPistol.RebuildTicks - Age);
                Blast();
            }

            if (since == whole - 4)
            {
                SoundEngine.PlaySound(SoundID.Unlock with { Volume = 0.5f, Pitch = 0.3f }, Owner.Center);
            }
        }

        private void Blast()
        {
            float strong = Projectile.ai[0] / ScrapPistol.Rounds;
            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.5f + 0.3f * strong, Pitch = 0.35f - 0.3f * strong }, Projectile.Center);
            ParticleBursts.Flash(Projectile.Center, Fire, 1, 3 + (int)(2f * strong), 10);
            ParticleBursts.Ring(Projectile.Center, Fire, 8f, Reach, 14, 2);
            ParticleBursts.Puff(Projectile.Center, new Color(84, 78, 78), 6, 34);
            ShotFx.Shards(Projectile.Center, Iron, 6 + (int)(6f * strong), 5f, 0.25f, 34, glowing: false);
            ParticleBursts.Sparks(Projectile.Center, Fire, 8 + (int)(8f * strong), 6f, 20);
            ShotFx.Punch(Projectile.Center, 1.5f + 1.5f * strong, 8);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (!Burst)
            {
                Item gun = ContentSamples.ItemsByType[ModContent.ItemType<ScrapPistol>()];
                DrawGun(gun, Projectile.Center, Projectile.rotation, new Vector2(gun.width / 2f, gun.height / 2f), lightColor, 0, 1f, Projectile.velocity.X < 0f);
                return false;
            }

            // its bits: out with the blast, a breath in the air, and home to the hand
            float t = since / (float)whole;
            float back = MathHelper.Clamp((t - 0.35f) / 0.6f, 0f, 1f);
            back *= back;
            ArtCells.Begin();

            for (int i = 0; i < Bits; i++)
            {
                Vector2 way = (MathHelper.TwoPi * (i + Hash(i + Projectile.identity)) / Bits).ToRotationVector2();
                float out_ = 1f - (float)Math.Pow(1f - Math.Min(1f, t * 2.2f), 3);
                Vector2 at = Projectile.Center + way * (26f + 30f * Hash(i * 3)) * out_ + new Vector2(0f, 22f * t);
                at = Vector2.Lerp(at, Shoulder + new Vector2(Owner.direction * 10f, 2f), back);
                Vector2 along = (since * 0.3f + i).ToRotationVector2();
                float half = 3f + 3f * Hash(i * 7);
                ArtCells.Line(at - along * half, at + along * half, i % 3 == 0 ? Rust : Iron, i % 2 == 0 ? 2 : 1);
            }

            ArtCells.End(LitAt(Projectile.Center, 0.2f), Dark);
            return false;
        }
    }
}
