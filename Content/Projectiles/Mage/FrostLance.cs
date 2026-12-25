using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Mage
{
    // THE BOREAL STAFF'S LANCES (D-077, 2026-12-24): while the button is down every cast makes a lance of ice
    // that hangs in the air behind you, turned where you aim; let go, and they all fly, one on the heels of
    // the other. The more there are, the harder each strikes. With the whole fan out, a new one sends the
    // oldest on its way. Each breaks into shards on the foe it strikes.
    //
    // ai[1]: its place in the fan (from 0) while it waits; under zero, on its way.
    public class FrostLance : StaffSpell
    {
        private const float Long = 46f;

        private static readonly Color White = new Color(246, 253, 255);
        private static readonly Color Pale = new Color(182, 232, 255);
        private static readonly Color Blue = new Color(104, 174, 240);
        private static readonly Color Deep = new Color(58, 104, 190);
        private static readonly Color Rim = new Color(26, 46, 100);

        protected override int Lasts => 60 * 20;

        protected override int Size => 12;

        // On its way it flies straight; the Cyclone may turn it then.
        public override bool Steered => Waiting;

        private bool Waiting => State >= 0f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.penetrate = 1;       // (the infusion may add to it)
        }

        public override bool? CanDamage() => Waiting ? false : null;

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.Item30 with { Volume = 0.3f, Pitch = 0.1f + 0.08f * State }, Projectile.Center);
            ParticleBursts.Motes(Projectile.Center, Pale, 4, 8f, 24);
        }

        // Its place: a fan over the shoulders, the newest the furthest back.
        private Vector2 Place()
        {
            float turn = -MathHelper.PiOver2 + Owner.direction * (0.55f - State * 0.42f);
            Vector2 at = Owner.MountedCenter + new Vector2(-Owner.direction * 8f, -2f) + turn.ToRotationVector2() * new Vector2(70f, 62f);
            return at + new Vector2(0f, 2.5f * (float)Math.Sin(Main.GameUpdateCount * 0.07f + State * 1.1f));
        }

        protected override void Lives()
        {
            Lighting.AddLight(Projectile.Center, 0.1f, 0.2f, 0.32f);

            if (!Waiting)
            {
                Projectile.tileCollide = true;
                Projectile.rotation = Projectile.velocity.ToRotation();

                if (!Main.dedServ && Age % 2 == 0)
                {
                    ParticleSystem.Spawn(new PixelParticle(Projectile.Center - Projectile.velocity, Main.rand.NextVector2Circular(0.5f, 0.5f), Main.rand.NextBool() ? White : Pale, 18));
                }

                return;
            }

            Player owner = Owner;
            Projectile.Center = Age == 1 ? Place() : Vector2.Lerp(Projectile.Center, Place(), 0.3f);

            // it points where its caster does
            float aim = owner.itemRotation + (owner.direction < 0 ? MathHelper.Pi : 0f);

            if (Mine)
            {
                aim = (Main.MouseWorld - Projectile.Center).ToRotation();
            }

            Projectile.rotation = Age == 1 ? aim : Projectile.rotation + MathHelper.WrapAngle(aim - Projectile.rotation) * 0.25f;

            if (!owner.active || owner.dead || owner.HeldItem.ModItem is not BorealStaff)
            {
                Projectile.Kill();
                return;
            }

            // let go: one after the other, by their places
            if (Mine && Projectile.localAI[1] == 0f && Age >= 5 && !owner.controlUseItem)
            {
                Projectile.localAI[1] = 1f + State * 3f;
                Projectile.damage = (int)(Projectile.damage * BorealStaff.VolleyShare(Count<FrostLance>(owner)) + 0.5f);
            }

            if (Projectile.localAI[1] > 0f && --Projectile.localAI[1] == 0f)
            {
                Fly();
            }
        }

        // Its caster's client sends it.
        public void Fly()
        {
            State = -1f;
            Projectile.velocity = (Main.MouseWorld - Projectile.Center).SafeNormalize(Vector2.UnitX) * BorealStaff.LanceSpeed;
            Projectile.timeLeft = 120;
            Projectile.netUpdate = true;
            SoundEngine.PlaySound(SoundID.Item28 with { Volume = 0.45f, Pitch = 0.25f }, Projectile.Center);
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Mine)
            {
                ElementalArsenalBolt.Shatter(Projectile, target, damageDone, Awakened);
            }
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item27 with { Volume = 0.35f, Pitch = 0.3f }, Projectile.Center);
            ShotFx.Shards(Projectile.Center, Pale, 9, 3.2f, 0.18f, 26);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float grown = Waiting ? MathHelper.Clamp(Age / 9f, 0.15f, 1f) : 1f;
            Vector2 along = Projectile.rotation.ToRotationVector2();
            float length = Long * grown;
            Vector2 back = Projectile.Center - along * length * 0.6f;

            // a lance cut from one crystal: a long head, a collar of points, a short butt; lit from above
            float up = along.X >= 0f ? 1f : -1f;
            ArtCells.Begin();
            ArtCells.Strip(back, along, length, 8f, (s, b) =>
            {
                float t = s / length;
                float half = t < 0.2f ? 1.2f + 9f * t : t < 0.34f ? 6.6f - 26f * Math.Abs(t - 0.27f) : 4.6f * (1f - (t - 0.34f) / 0.66f) + 0.5f;

                if (Math.Abs(b) > half)
                {
                    return Color.Transparent;
                }

                float side = b * up;
                return Math.Abs(b) < 1.1f && t > 0.36f ? White : side < -half * 0.3f ? Pale : side < half * 0.45f ? Blue : Deep;
            });
            ArtCells.End(LitAt(Projectile.Center, 0.6f), Rim);

            if (Waiting && (Main.GameUpdateCount + (int)State * 9) % 54 < 8)
            {
                ShotFx.Flare(back + along * length * 0.8f, White, 2);
            }

            return false;
        }
    }
}
