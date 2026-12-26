using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Summoner;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Summoner.SummonMoves
{
    // A BOMB OF PLASMA (Plasma drones; D-077, 2026-12-25): it falls, and bursts on the first thing it meets, on all round
    // it, once. ai[1]: 1 once it has burst.
    public class PlasmaBomb : DroneLaser
    {
        public const float Gravity = 0.36f;
        private const int BurstTicks = 15;

        private bool shown;

        public override string Texture => "ETERNIA/Content/Projectiles/Held/RuneCircle";

        protected override bool Bends => false;

        private bool Burst => Projectile.ai[1] == 1f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.width = Projectile.height = 14;
            Projectile.penetrate = -1;
            Projectile.extraUpdates = 0;
            Projectile.timeLeft = 120;
            Projectile.localNPCHitCooldown = -1;
        }

        public override bool? CanDamage() => !Burst || Projectile.timeLeft > BurstTicks - 3 ? null : false;

        public override void AI()
        {
            if (Burst)
            {
                Show();
                return;
            }

            Projectile.velocity.Y += Gravity;
            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Lighting.AddLight(Projectile.Center, Tone.ToVector3() * 0.6f);

            if (!Main.dedServ && Main.rand.NextBool(2))
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center, -Projectile.velocity * 0.08f + Main.rand.NextVector2Circular(0.8f, 0.8f), Tone, 16));
            }

            if (Projectile.timeLeft <= 2)
            {
                Go();
            }
        }

        private void Go()
        {
            if (Burst)
            {
                return;
            }

            Projectile.ai[1] = 1f;
            Projectile.velocity = Vector2.Zero;
            Projectile.tileCollide = false;
            Projectile.timeLeft = BurstTicks;
            Projectile.Resize(PlasmaDroneKit.Blast, PlasmaDroneKit.Blast);
            Projectile.netUpdate = true;
            Show();
        }

        // Once, on every client: the others learn from ai[1] that it burst.
        private void Show()
        {
            if (shown)
            {
                return;
            }

            shown = true;

            if (Projectile.width < PlasmaDroneKit.Blast)
            {
                Projectile.tileCollide = false;
                Projectile.Resize(PlasmaDroneKit.Blast, PlasmaDroneKit.Blast);
                Projectile.timeLeft = Math.Min(Projectile.timeLeft, BurstTicks);
            }

            if (Main.dedServ)
            {
                return;
            }

            SoundEngine.PlaySound(SoundID.Item14 with { Pitch = 0.4f, Volume = 0.3f }, Projectile.Center);
            ParticleBursts.Sparks(Projectile.Center, Tone, 6, 4.5f, 18);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
            Go();
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Go();
            return false;
        }

        public override void OnKill(int timeLeft)
        {
        }

        private static readonly Color[] Tones = { new Color(255, 240, 250), new Color(255, 150, 220), new Color(214, 70, 190), new Color(96, 30, 120) };

        public override bool PreDraw(ref Color lightColor)
        {
            if (Burst)
            {
                SpellArt.Blast(Projectile.Center, PlasmaDroneKit.Blast * 0.62f, 1f - Projectile.timeLeft / (float)BurstTicks, Projectile.identity, Tones);
                return false;
            }

            // a drop: round below, drawn out behind
            Vector2 back = -Projectile.velocity.SafeNormalize(Vector2.UnitY), at = Projectile.Center;
            ShotFx.Halo(at, Tone, 1, 0.7f);
            ArtCells.Begin();
            ArtCells.Strip(at - back * 7f, back, 32f, 8f, (s, b) =>
            {
                float wide = s < 7f ? (float)Math.Sqrt(Math.Max(0f, 49f - (7f - s) * (7f - s))) : 7f * (1f - (s - 7f) / 25f);
                float d = Math.Abs(b) / Math.Max(0.5f, wide) + s * 0.012f;
                return Math.Abs(b) > wide ? Color.Transparent : d < 0.45f ? Tones[0] : d < 0.85f ? Tones[1] : Tones[2];
            });
            ArtCells.End(Color.White, Tones[3]);
            return false;
        }
    }
}
