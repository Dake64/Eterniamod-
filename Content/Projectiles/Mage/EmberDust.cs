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
    // THE EMBER SPARK'S DUST (D-077, 2026-12-24): a puff of ember dust that drifts out to the cursor and hangs
    // there. It burns nobody until the fingers snap: then all of it goes up, the puff nearest the hand first
    // and the fire running from one to the next.
    public class EmberDust : WaitingBlast
    {
        private const int Motes = 34;

        private static readonly Color Gold = new Color(255, 206, 96);
        private static readonly Color Ember = new Color(246, 122, 40);
        private static readonly Color Ash = new Color(150, 62, 36);

        protected override int Lasts => EmberSpark.DustTicks;

        protected override float Reach => EmberSpark.BlastRadius;

        protected override float ShareOf(int link) => link == 0 ? EmberSpark.FirstShare : EmberSpark.NextShare;

        protected override int Delay(int link) => link * 5;

        // Snapped: every puff a player has hanging, from the nearest to the hand outward.
        public static void Snap(Player player)
        {
            int type = Terraria.ModLoader.ModContent.ProjectileType<EmberDust>();

            for (int link = 0; ; link++)
            {
                Projectile next = null;
                float best = float.MaxValue;

                for (int i = 0; i < Main.maxProjectiles; i++)
                {
                    Projectile p = Main.projectile[i];

                    if (!p.active || p.owner != player.whoAmI || p.type != type || p.ai[1] > 0f)
                    {
                        continue;
                    }

                    float away = Vector2.DistanceSquared(p.Center, player.Center);

                    if (away < best)
                    {
                        best = away;
                        next = p;
                    }
                }

                if (next == null)
                {
                    return;
                }

                Blow(next, link);
            }
        }

        protected override void Begins()
        {
            Projectile.tileCollide = true;
            SoundEngine.PlaySound(SoundID.Item34 with { Volume = 0.3f, Pitch = 0.6f }, Projectile.Center);
        }

        // It slows as air does, and stays.
        protected override void Waits()
        {
            Projectile.velocity *= EmberSpark.DustDrag;
            Lighting.AddLight(Projectile.Center, 0.3f, 0.16f, 0.05f);

            if (!Main.dedServ && Age < 16)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + Main.rand.NextVector2Circular(8f, 8f), Projectile.velocity * 0.4f + Main.rand.NextVector2Circular(0.8f, 0.8f), Main.rand.NextBool() ? Gold : Ember, 26));
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.velocity = Vector2.Zero;
            return false;
        }

        protected override void Bursts()
        {
            SoundEngine.PlaySound(SoundID.Item74 with { Volume = 0.55f, Pitch = 0.25f - 0.08f * Link }, Projectile.Center);

            if (Main.dedServ)
            {
                return;
            }

            ParticleBursts.Flash(Projectile.Center, Gold, 1, 3, 8);
            ShotFx.Shards(Projectile.Center, Ember, 14, 5f, 0.06f, 30);
        }

        // The smoke comes when the fire is going.
        protected override void Burning(float t)
        {
            if (Burst == BlastTicks * 2 / 3)
            {
                for (int i = 0; i < 5; i++)
                {
                    ParticleSystem.Spawn(new SmokeParticle(Projectile.Center + Main.rand.NextVector2Circular(Radius, Radius) * 0.6f, new Vector2(0f, -1.1f), new Color(70, 48, 44), 34));
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Blown && Burst >= 0)
            {
                SpellArt.Blast(Projectile.Center, Radius, Burst / (float)BlastTicks, Projectile.identity, SpellArt.Fire);
                return false;
            }

            // each mote turns round the middle at its own pace, glowing and dying by turns
            float open = 1f - (float)Math.Pow(1f - MathHelper.Clamp(Age / 14f, 0f, 1f), 2);
            float fade = MathHelper.Clamp(Projectile.timeLeft / 30f, 0f, 1f);
            ArtCells.Begin();

            for (int i = 0; i < Motes; i++)
            {
                float turn = Hash(i) * MathHelper.TwoPi + Age * (0.012f + 0.02f * Hash(i + 50)) * (i % 2 == 0 ? 1f : -1f);
                float far = Radius * 0.8f * open * (float)Math.Sqrt(Hash(i + 100));
                Vector2 at = Projectile.Center + new Vector2((float)Math.Cos(turn) * far, (float)Math.Sin(turn) * far * 0.8f + 3f * (float)Math.Sin(Age * 0.05f + i));
                float glow = 0.5f + 0.5f * (float)Math.Sin(Age * 0.14f + i * 1.9f);
                ArtCells.Dot(at, glow > 0.75f ? Gold : glow > 0.35f ? Ember : Ash, i % 6 == 0 ? 2 : 1);
            }

            ArtCells.End(Color.White, Color.Transparent, fade);

            // and the haze between them, so its reach shows
            Vector2 centre = Projectile.Center;
            float reach = Radius * 0.86f * open;
            int seed = Projectile.identity;
            float time = Age * 0.03f;
            SpellArt.Fill(centre, reach, reach, (dx, dy) =>
            {
                float away = (float)Math.Sqrt(dx * dx + dy * dy);
                float edge = reach * (0.72f + 0.28f * SpellArt.Lumps((float)Math.Atan2(dy, dx), seed, time));
                return away < edge && ((int)Math.Floor(dx / 2f) + (int)Math.Floor(dy / 2f)) % 2 == 0 ? Veil(Ember, away > edge - 5f ? 0.34f : 0.13f) : Color.Transparent;
            }, fade);
            return false;
        }
    }
}
