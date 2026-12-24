using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Guardian;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Guardian
{
    // THE WALL OF ROOTS (the Plaguebringer Wall, D-077): five roots out of the ground, plaited, with thorns and
    // three mouths. No lesser foe passes it (the side that moves NPCs turns them back), small shots end in
    // it, and it eats whoever touches it: the shield's plague, again and again.
    public class RootWall : ShieldEcho
    {
        private const int Grows = 16, Withers = 24;
        private const float Tall = 118f, Wide = 40f;

        private static readonly Color Bark = new Color(126, 62, 92);
        private static readonly Color BarkDark = new Color(82, 36, 64);
        private static readonly Color BarkLit = new Color(172, 98, 122);
        private static readonly Color Vein = new Color(166, 238, 84);
        private static readonly Color Leaf = new Color(92, 170, 52);
        private static readonly Color Thorn = new Color(236, 226, 176);
        private static readonly Color Rim = new Color(36, 16, 32);

        protected override int Lasts => PlaguebringerWall.WallTicks;

        protected override int Every => PlaguebringerWall.WallEvery;

        private float Grown => (1f - (float)Math.Pow(1f - MathHelper.Clamp(Age / (float)Grows, 0f, 1f), 3)) * MathHelper.Clamp(Projectile.timeLeft / (float)Withers, 0f, 1f);

        private Rectangle Body
        {
            get
            {
                int tall = (int)(Tall * Grown);
                return new Rectangle((int)(Projectile.Center.X - Wide / 2f), (int)Projectile.Center.Y - tall, (int)Wide, tall + 4);
            }
        }

        protected override void Begins()
        {
            // one wall at a time: the old one withers
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile other = Main.projectile[i];

                if (other.active && other.owner == Projectile.owner && other.type == Type && other.whoAmI != Projectile.whoAmI)
                {
                    other.timeLeft = Math.Min(other.timeLeft, Withers);
                }
            }

            SoundEngine.PlaySound(SoundID.Item69 with { Volume = 0.7f, Pitch = 0.1f }, Projectile.Center);
            SoundEngine.PlaySound(SoundID.Grass with { Volume = 1f, Pitch = -0.5f }, Projectile.Center);

            if (!Main.dedServ)
            {
                ShotFx.Shards(Projectile.Center - new Vector2(0f, 6f), BarkLit, 16, 6f, 0.28f, 34, false);
                ParticleBursts.Puff(Projectile.Center, new Color(122, 86, 60), 7, 34);
            }
        }

        protected override void Lives()
        {
            Rectangle body = Body;
            Lighting.AddLight(Projectile.Center - new Vector2(0f, body.Height * 0.5f), 0.14f, 0.24f, 0.08f);

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile shot = Main.projectile[i];

                if (ShotWard.Stops(shot) && body.Intersects(shot.Hitbox))
                {
                    ShotWard.Break(shot, Vein);
                }
            }

            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                TurnBack(body);
            }

            if (!Main.dedServ && Age % 9 == 0)
            {
                ParticleBursts.Motes(new Vector2(body.Center.X + Main.rand.NextFloat(-Wide, Wide) * 0.6f, body.Top + Main.rand.NextFloat(body.Height)), Vein, 1, 2f, 36);
            }
        }

        // Nobody lesser walks through: whoever is in it goes back the way they came.
        private void TurnBack(Rectangle body)
        {
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || npc.friendly || npc.boss || npc.dontTakeDamage || npc.knockBackResist <= 0f || !npc.Hitbox.Intersects(body))
                {
                    continue;
                }

                int side = npc.Center.X < body.Center.X ? -1 : 1;

                if (npc.velocity.X * side < 2.2f)
                {
                    npc.velocity.X = side * 2.2f;
                    npc.netUpdate |= Main.GameUpdateCount % 6 == 0;
                }
            }
        }

        public override bool? CanDamage() => Age > 6 && Projectile.timeLeft > Withers;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Rectangle body = Body;
            body.Inflate(6, 0);
            return targetHitbox.Intersects(body);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.HitDirectionOverride = target.Center.X < Projectile.Center.X ? -1 : 1;

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            SoundEngine.PlaySound(SoundID.NPCHit1 with { Volume = 0.35f, Pitch = -0.5f }, target.Center);
            ShotFx.Shards(Vector2.Lerp(target.Center, Projectile.Center, 0.3f), Vein, 5, 2.6f, 0.2f, 20, false);
        }

        // How far to one side a root is at a height (0 the ground, 1 the top).
        private float Sway(int root, float high) =>
            (root - 2f) * 6.5f * (1f - 0.35f * high) + 6f * (float)Math.Sin(high * 5.2f + root * 2.1f) + 1.6f * high * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 1.6f + root);

        public override bool PreDraw(ref Color lightColor)
        {
            float grown = Grown;
            Color light = Color.Lerp(Lighting.GetColor(Projectile.Center.ToTileCoordinates() - new Point(0, 3)), Color.White, 0.25f);
            int[] order = { 0, 4, 1, 3, 2 };

            foreach (int root in order)
            {
                float tall = Tall * grown * (1f - 0.1f * Math.Abs(root - 2) + 0.04f * (root % 2));

                if (tall < 6f)
                {
                    continue;
                }

                ArtCells.Begin();

                for (float y = 0f; y <= tall; y += 2f)
                {
                    float high = y / Tall, tip = y / tall;
                    float half = (root == 2 ? 6.5f : 5f) * (1f - 0.72f * tip * tip) + (y < 6f ? 2f : 0f);
                    Vector2 mid = Projectile.Center + new Vector2(Sway(root, high), 4f - y);

                    for (float x = -half; x <= half; x += 2f)
                    {
                        float across = x / Math.Max(1f, half);
                        bool vein = root != 1 && Math.Abs(across - 0.1f) < 0.3f && ((int)(y * 0.5f) + root * 5) % 13 < 6;
                        ArtCells.Dot(mid + new Vector2(x, 0f), vein ? Glow(Vein, 0.9f) with { A = 255 } : across < -0.35f ? BarkLit : across > 0.4f ? BarkDark : Bark);
                    }

                    // thorns, by turns to each side
                    int knot = (int)(y * 0.5f);

                    if (knot % 9 == root % 3 && tip < 0.9f && y > 10f)
                    {
                        int side = knot / 9 % 2 == 0 ? 1 : -1;

                        for (int k = 0; k < 4; k++)
                        {
                            ArtCells.Dot(mid + new Vector2(side * (half + 2f * k), -k), Thorn);
                        }
                    }

                    if (knot % 14 == 4 + root && tip < 0.96f && y > 14f)
                    {
                        int side = knot / 14 % 2 == 0 ? -1 : 1;

                        for (int k = 0; k < 4; k++)
                        {
                            ArtCells.Dot(mid + new Vector2(side * (half + 2f + 2f * k), -2f - k), Leaf, k is 1 or 2 ? 2 : 1);
                        }
                    }
                }

                ArtCells.End(light, Rim);
            }

            for (int i = 0; i < 3 && grown > 0.75f; i++)
            {
                Mouth(i, light);
            }

            return false;
        }

        // A bud that is a mouth: it opens and shuts, each in its own time.
        private void Mouth(int i, Color light)
        {
            float high = 0.3f + 0.27f * i;
            int side = i % 2 == 0 ? 1 : -1;
            Vector2 at = Projectile.Center + new Vector2(Sway(2, high) + side * 9f, 4f - Tall * high * Grown);
            float open = 0.5f + 0.5f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 5f + i * 2.3f);
            ArtCells.Begin();

            for (float y = -8f; y <= 8f; y += 2f)
            {
                for (float x = -9f; x <= 9f; x += 2f)
                {
                    float d = x * x / 81f + y * y / 64f;

                    if (d > 1f)
                    {
                        continue;
                    }

                    bool gape = Math.Abs(y) < 1f + 5f * open * (1f - Math.Abs(x) / 10f);
                    bool tooth = gape && Math.Abs(y) > 5f * open * (1f - Math.Abs(x) / 10f) - 2f && ((int)(x + 9f) / 2) % 2 == 0;
                    ArtCells.Dot(at + new Vector2(x, y), tooth ? Thorn : gape ? new Color(60, 14, 34) : d > 0.62f ? Leaf : y < 0f ? new Color(222, 96, 128) : new Color(168, 56, 98));
                }
            }

            ArtCells.End(light, Rim);
        }
    }
}
