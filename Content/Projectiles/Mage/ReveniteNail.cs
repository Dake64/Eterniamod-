using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Mage
{
    // THE REVENITE NAIL (D-077, 2026-12-24): it sticks in the foe, or the wall, it strikes, four at most. Every
    // cast, lightning runs from the first to the last of them (NailArc) through whoever stands between. The
    // right button tears them all out and calls them back.
    //
    // ai[1]: 0 flying; a foe's index plus one, stuck in it (its velocity is then its place on the foe); under
    // zero, stuck in a wall (-1) or coming back (-2).
    public class ReveniteNail : StaffSpell
    {
        private const float Wall = -1f;
        private const float Back = -2f;

        private static readonly Color Pale = new Color(255, 206, 206);
        private static readonly Color Red = new Color(236, 74, 92);
        private static readonly Color Blood = new Color(142, 26, 58);
        private static readonly Color Steel = new Color(186, 178, 196);
        private static readonly Color Dark = new Color(74, 58, 82);
        private static readonly Color Rim = new Color(30, 12, 28);

        protected override int Lasts => ReveniteScepter.NailTicks;

        protected override int Size => 12;

        protected override bool HasElement => false;

        public bool Stuck => State > 0f || State == Wall;

        public bool Returning => State == Back;

        public override bool Steered => State != 0f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = true;
        }

        public override bool ShouldUpdatePosition() => !Stuck;

        public override bool? CanDamage() => Stuck ? false : null;

        // On its caster's client: out, and home; the foe it leaves pays for it.
        public void Rip()
        {
            Projectile.velocity = Vector2.Zero;
            State = Back;
            Projectile.damage = Math.Max(1, (int)(Projectile.damage * ReveniteScepter.RipShare + 0.5f));
            Projectile.tileCollide = false;
            Projectile.timeLeft = 180;
            Projectile.netUpdate = true;
            Anew();
        }

        protected override void Begins()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
        }

        protected override void Lives()
        {
            if (State > 0f)
            {
                NPC host = Main.npc[Math.Clamp((int)State - 1, 0, Main.maxNPCs - 1)];
                Projectile.tileCollide = false;

                if (host.active && !host.dontTakeDamage)
                {
                    Projectile.Center = host.Center + Projectile.velocity;
                    Projectile.gfxOffY = host.gfxOffY;
                }
                else if (Mine)
                {
                    Projectile.Kill();
                }

                return;
            }

            if (State == Wall)
            {
                Projectile.tileCollide = false;
                return;
            }

            if (Returning)
            {
                Projectile.tileCollide = false;
                Vector2 to = Owner.MountedCenter - Projectile.Center;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, to.SafeNormalize(Vector2.UnitY) * 19f, 0.16f);
                Projectile.rotation += 0.5f;

                if (Mine && to.Length() < 26f)
                {
                    Projectile.Kill();
                }

                return;
            }

            Projectile.rotation = Projectile.velocity.ToRotation();
            Projectile.velocity.Y += Age > 24 ? 0.18f : 0f;

            if (!Main.dedServ && Age % 3 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center, -Projectile.velocity * 0.05f, Red, 16));
            }
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(SoundID.Tink with { Volume = 0.5f, Pitch = 0.4f }, Projectile.Center);
            ShotFx.Shards(Projectile.Center, Red, 6, 3f, 0.12f, 22);

            if (State == 0f && target.life > 0)
            {
                // it goes in as far as it went, no further than the foe's own middle
                State = target.whoAmI + 1;
                Projectile.velocity = (Projectile.Center - target.Center) * 0.8f;
                Projectile.timeLeft = Lasts;
                Projectile.netUpdate = true;
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (State != 0f)
            {
                return false;
            }

            Projectile.position += oldVelocity.SafeNormalize(Vector2.Zero) * 6f;
            Projectile.velocity = Vector2.Zero;
            State = Wall;
            Projectile.netUpdate = true;
            SoundEngine.PlaySound(SoundID.Dig with { Volume = 0.6f }, Projectile.Center);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            ShotFx.Shards(Projectile.Center, Red, 6, 2.4f, 0.12f, 22);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 way = Projectile.rotation.ToRotationVector2();
            float beat = 0.5f + 0.5f * (float)Math.Sin(Age * 0.12f);
            ArtCells.Begin();
            ArtCells.Strip(Projectile.Center - way * 15f, way, 26f, 6f, (s, b) =>
            {
                float a = Math.Abs(b);

                // a red gem for a head, a collar, a four sided spike
                if (s < 8f)
                {
                    float gem = (float)Math.Sqrt((s - 4f) * (s - 4f) + b * b);
                    return gem > 4.4f ? Color.Transparent : gem < 1.6f + beat ? Pale : b < 0f ? Red : Blood;
                }

                if (s < 11f)
                {
                    return a < 4f ? (b < 0f ? Steel : Dark) : Color.Transparent;
                }

                float half = 2.8f * (26f - s) / 15f + 0.4f;
                return a > half ? Color.Transparent : b < -0.3f ? Steel : Dark;
            });
            ArtCells.End(LitAt(Projectile.Center, 0.6f), Rim);
            return false;
        }
    }
}
