using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Players;

namespace Eternia.Content.Projectiles.Fighter
{
    // THE ROW OF ICE of the Mythril Brawlers' ground punch (D-077): a spike every Step pixels, one after
    // another, following the floor up and down; it stops at a wall or a drop. The last one grows as high as
    // the cursor was. Each foe is struck once by the whole row.
    //
    // ai[0]: how far it goes (+ right, - left); ai[1]: the height (world Y) the last spike reaches for.
    // Every client reads the floor for itself: the world is the same for all.
    public class IceRow : ModProjectile
    {
        public const float Step = 20f;

        private const int Most = 26;
        private const int Rise = 4, Stand = 26, Melt = 10;
        private const float Tallest = 176f;

        private static readonly Color White = new Color(244, 253, 255);
        private static readonly Color Pale = new Color(176, 232, 255);
        private static readonly Color Blue = new Color(96, 172, 236);
        private static readonly Color Deep = new Color(52, 104, 186);
        private static readonly Color Rim = new Color(24, 48, 104);

        private readonly Vector2[] foot = new Vector2[Most];
        private readonly float[] tall = new float[Most];
        private readonly int[] born = new int[Most];
        private int count;
        private bool stopped;
        private bool landed;

        // Drawn cell by cell: the texture is never used.
        public override string Texture => "ETERNIA/Content/Projectiles/Held/RuneCircle";

        private int Age => (int)Projectile.localAI[0];
        private int Way => Projectile.ai[0] >= 0f ? 1 : -1;
        private int Goal => Math.Clamp((int)(Math.Abs(Projectile.ai[0]) / Step), 1, Most);

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Most * 2 + Rise + Stand + Melt;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override bool ShouldUpdatePosition() => false;

        public override void AI()
        {
            // (two spikes in three ticks)
            if (!stopped && Age % 3 != 2)
            {
                Grow();
            }

            if (stopped && (count == 0 || Age > born[count - 1] + Rise + Stand + Melt))
            {
                Projectile.Kill();
                return;
            }

            for (int i = 0; i < count; i++)
            {
                if (!Main.dedServ && Age == born[i] + Rise + Stand)
                {
                    ShotFx.Shards(foot[i] - new Vector2(0f, tall[i] * 0.5f), Pale, 3, 2f, 0.2f, 22);
                }

                if (Age - born[i] < Rise + Stand)
                {
                    Lighting.AddLight(foot[i] - new Vector2(0f, tall[i] * 0.5f), 0.12f, 0.24f, 0.36f);
                }
            }

            Projectile.localAI[0]++;
        }

        private void Grow()
        {
            float x = Projectile.Center.X + Way * Step * count;
            float from = count == 0 ? Projectile.Center.Y : foot[count - 1].Y;

            if (count >= Goal || Floor(x, from) is not float floor)
            {
                stopped = true;

                // the end of the row is its highest, wherever it ends
                if (count > 0)
                {
                    tall[count - 1] = MathHelper.Clamp(foot[count - 1].Y - Projectile.ai[1], 52f, Tallest);
                    born[count - 1] = Age;
                    SoundEngine.PlaySound(SoundID.Item27 with { Pitch = -0.3f, Volume = 0.7f }, foot[count - 1]);
                    ShotFx.Punch(foot[count - 1], 2f, 7);
                }

                return;
            }

            foot[count] = new Vector2(x, floor);
            tall[count] = 26f + 10f * (float)Math.Sin(count * 2.3f) + 14f * count / Goal;
            born[count] = Age;
            count++;

            if (Main.dedServ)
            {
                return;
            }

            if (count % 3 == 1)
            {
                SoundEngine.PlaySound(SoundID.Item28 with { Pitch = 0.05f * count, Volume = 0.35f }, foot[count - 1]);
            }

            ParticleBursts.Puff(foot[count - 1], new Color(206, 236, 246), 1, 18);
            ShotFx.Shards(foot[count - 1], Pale, 2, 2.6f, 0.2f, 20);
        }

        // The top of the floor at x, no more than three tiles over the last one and five under it; null: a
        // wall, or nothing to stand on.
        private static float? Floor(float x, float near)
        {
            int column = (int)(x / 16f);
            int row = (int)((near + 2f) / 16f);

            if (Solid(column, row - 4))
            {
                return null;
            }

            for (int y = row - 3; y <= row + 5; y++)
            {
                if (Solid(column, y) || Platform(column, y))
                {
                    return y * 16f;
                }
            }

            return null;
        }

        private static bool Solid(int x, int y) => WorldGen.InWorld(x, y, 2) && WorldGen.SolidTile(x, y);

        private static bool Platform(int x, int y) => WorldGen.InWorld(x, y, 2) && Main.tile[x, y].HasTile && Main.tileSolidTop[Main.tile[x, y].TileType];

        // How much of its height a spike shows now.
        private float Shown(int i)
        {
            int age = Age - born[i];
            return age < Rise ? 0.3f + 0.7f * age / Rise : age < Rise + Stand ? 1f : MathHelper.Clamp(1f - (age - Rise - Stand) / (float)Melt, 0f, 1f);
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            for (int i = 0; i < count; i++)
            {
                if (Age - born[i] > 10)
                {
                    continue;       // the ice that stands no longer hurts
                }

                float height = tall[i] * Shown(i);

                if (targetHitbox.Intersects(new Rectangle((int)(foot[i].X - 13f), (int)(foot[i].Y - height), 26, (int)height + 4)))
                {
                    return true;
                }
            }

            return false;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.HitDirectionOverride = Way;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Main.player[Projectile.owner].GetModPlayer<FistMovePlayer>().Land(Projectile, target, hit, damageDone, landed ? 1f : 2f);
            landed = true;
            ShotFx.Shards(target.Center, Pale, 8, 3.4f, 0.2f, 26);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Color light = Color.Lerp(Lighting.GetColor(Projectile.Center.ToTileCoordinates()), Color.White, 0.6f);

            for (int i = 0; i < count; i++)
            {
                float height = tall[i] * Shown(i);

                if (height < 3f)
                {
                    continue;
                }

                // a crystal: it leans the way the row goes, broad at the foot, its lit face toward the left
                bool last = stopped && i == count - 1;
                float lean = Way * (0.14f + 0.12f * (float)Math.Sin(i * 1.7f));
                Vector2 up = new Vector2((float)Math.Sin(lean), -(float)Math.Cos(lean));
                float half = last ? 13f : 8f + 2f * (i % 3);
                float fade = Math.Min(1f, Shown(i) * 1.4f);
                int seed = i;
                ArtCells.Begin();

                for (int side = 0; side < (last ? 3 : 2); side++)
                {
                    // the small ones at its foot
                    float share = side == 0 ? 1f : 0.46f - 0.1f * side;
                    float off = side == 0 ? 0f : (side == 1 ? -1f : 1f) * half * 0.95f;
                    Vector2 way = side == 0 ? up : new Vector2((float)Math.Sin(lean + 0.5f * Math.Sign(off)), -(float)Math.Cos(lean + 0.5f * Math.Sign(off)));
                    float high = height * share, broad = side == 0 ? half : half * 0.6f;
                    ArtCells.Strip(foot[i] + new Vector2(off, 5f), way, high + 5f, broad, (s, b) =>
                    {
                        float f = s / (high + 5f);
                        float edge = broad * (f < 0.62f ? 1f - 0.25f * f : (1f - f) / 0.38f * 0.845f);

                        if (Math.Abs(b) > edge)
                        {
                            return Color.Transparent;
                        }

                        // three faces, cut along its length
                        float face = b / Math.Max(1f, edge);
                        bool glint = ((int)(s * 0.5f) + seed * 5) % 17 < 3 && face < -0.1f && face > -0.55f;
                        return glint || f > 0.9f ? White : face < -0.3f ? Pale : face < 0.35f ? Blue : Deep;
                    });
                }

                ArtCells.End(light, Rim, fade);
            }

            return false;
        }
    }
}
