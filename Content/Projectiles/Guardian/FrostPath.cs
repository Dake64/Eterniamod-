using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Guardian;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Guardian.Moves;

namespace Eternia.Content.Projectiles.Guardian
{
    // THE ICE THE SLED LEAVES (the Glacial Shield, D-077): while its rider goes, it grows under them, piece by
    // piece, along the floor; then it stays a while. Whoever steps on it is cut and chilled. Every client
    // reads the floor for itself, under the rider it sees.
    public class FrostPath : ShieldEcho
    {
        private const int Most = 60;
        private const float Step = 14f;

        private static readonly Color White = new Color(246, 253, 255);
        private static readonly Color Pale = new Color(178, 232, 255);
        private static readonly Color Blue = new Color(98, 172, 236);
        private static readonly Color Rim = new Color(34, 66, 124);

        private readonly Vector2[] at = new Vector2[Most];
        private readonly int[] born = new int[Most];
        private int count;
        private float last = float.MinValue;

        protected override int Lasts => GlacialShield.SledTicks + GlacialShield.IceTicks;

        protected override int Every => 40;

        protected override void Lives()
        {
            Player rider = Owner;
            bool rides = rider.active && !rider.dead && rider.ownedProjectileCounts[ModContent.ProjectileType<ShieldSled>()] > 0;

            if (rides || Age <= 2)
            {
                Projectile.Center = rider.Center;

                // (it goes further than a piece in a tick: every piece on the way)
                if (Math.Abs(rider.Center.X - last) > 200f)
                {
                    last = rider.Center.X - Step;
                }

                for (int way = Math.Sign(rider.Center.X - last); count < Most && Math.Abs(rider.Center.X - last) >= Step;)
                {
                    last += way * Step;

                    if (ShieldGround.Floor(last, rider.Bottom.Y - 4f, 1, 2) is float floor)
                    {
                        at[count] = new Vector2(last, floor);
                        born[count++] = Age;
                    }
                }

                Projectile.timeLeft = GlacialShield.IceTicks;
            }

            if (!Main.dedServ && count > 0 && Age % 6 == 0)
            {
                Vector2 some = at[Main.rand.Next(count)];
                ParticleBursts.Motes(some - new Vector2(0f, 6f), Pale, 1, 8f, 30);
            }

            for (int i = 0; i < count; i += 4)
            {
                Lighting.AddLight(at[i] - new Vector2(0f, 6f), 0.08f, 0.16f, 0.24f);
            }
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            for (int i = 0; i < count; i++)
            {
                if (targetHitbox.Intersects(new Rectangle((int)(at[i].X - Step * 0.6f), (int)at[i].Y - 14, (int)(Step * 1.2f), 16)))
                {
                    return true;
                }
            }

            return false;
        }

        protected override void Struck(NPC target, NPC.HitInfo hit) => ShotFx.Shards(new Vector2(target.Center.X, target.Bottom.Y), Pale, 5, 2.6f, 0.2f, 22);

        public override bool PreDraw(ref Color lightColor)
        {
            float fade = MathHelper.Clamp(Projectile.timeLeft / 40f, 0f, 1f);
            Color light = Color.Lerp(Lighting.GetColor((count > 0 ? at[count / 2] : Projectile.Center).ToTileCoordinates()), Color.White, 0.55f);
            ArtCells.Begin();

            for (int i = 0; i < count; i++)
            {
                float grown = MathHelper.Clamp((Age - born[i]) / 6f, 0f, 1f) * MathHelper.Lerp(0.4f, 1f, fade);

                // the glaze on the floor
                for (float x = -Step * 0.6f; x <= Step * 0.6f; x += 2f)
                {
                    ArtCells.Dot(at[i] + new Vector2(x, 0f), Pale);
                    ArtCells.Dot(at[i] + new Vector2(x, 2f), Blue);
                }

                // and the shards it stands up in, leaning back from the way it went
                int seed = i * 37 % 11;

                if (i % 2 == 0)
                {
                    float tall = (8f + seed) * grown, lean = (seed - 5) * 0.7f;

                    for (float y = 0f; y <= tall; y += 2f)
                    {
                        float part = y / Math.Max(1f, tall), half = 3.6f * (1f - part);

                        for (float x = -half; x <= half; x += 2f)
                        {
                            ArtCells.Dot(at[i] + new Vector2(x + lean * part, -y), part > 0.75f || x < -half * 0.4f ? White : x < half * 0.4f ? Pale : Blue);
                        }
                    }
                }
            }

            ArtCells.End(light, Rim, fade);
            return false;
        }
    }
}
