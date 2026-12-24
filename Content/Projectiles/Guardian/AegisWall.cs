using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Guardian;
using Eternia.Content.Particles;
using Eternia.Content.Players;

namespace Eternia.Content.Projectiles.Guardian
{
    // THE FOUR PETALS (the Eternal Aegis, D-077): the four quarters, awake, standing one over the other before
    // their bearer -- Solar, Vortex, Nebula, Stardust. No small shot passes them, lesser foes are pushed
    // back, and nobody in front touches who is behind. When their time is out, or its bearer says so,
    // they burst.
    //
    // ai[0] how long it has burst (0: it stands), ai[2] where it faces: it stays before its bearer and
    // follows the way they look.
    public class AegisWall : ShieldEcho
    {
        private const int Bursts = 20;
        private const float Before = 46f;

        private static readonly Color[] Petal = { new Color(255, 146, 50), new Color(60, 226, 170), new Color(236, 90, 214), new Color(84, 170, 255) };
        private static readonly Color Gold = new Color(255, 224, 150);

        private float facing = 99f;
        private int glint = 99;

        protected override int Lasts => EternalAegis.WallTicks + Bursts;

        private bool Bursting => Projectile.ai[0] > 0f;

        public static Projectile Of(Player player) => Find(player, ModContent.ProjectileType<AegisWall>()) is Projectile wall && wall.ai[0] == 0f ? wall : null;

        // Sooner than its time (its owner's client).
        public static bool Burst(Projectile wall)
        {
            wall.ai[0] = 1f;
            wall.netUpdate = true;
            return true;
        }

        protected override void Begins()
        {
            for (int i = 0; i < 4; i++)
            {
                SoundEngine.PlaySound(SoundID.Item35 with { Volume = 0.6f, Pitch = -0.4f + 0.28f * i }, Projectile.Center);
            }

            SoundEngine.PlaySound(SoundID.Item117 with { Volume = 0.5f }, Projectile.Center);
        }

        protected override void Lives()
        {
            Player owner = Owner;

            if (!owner.active || owner.dead)
            {
                Projectile.Kill();
                return;
            }

            float want = owner.direction > 0 ? 0f : MathHelper.Pi;
            facing = facing > 90f ? want : facing + MathHelper.WrapAngle(want - facing) * 0.3f;
            glint++;

            if (Bursting)
            {
                Bursted();
                return;
            }

            Projectile.Center = owner.Center + facing.ToRotationVector2() * Before;
            Lighting.AddLight(Projectile.Center, 0.8f, 0.7f, 0.7f);

            if (Projectile.timeLeft <= Bursts + 1)
            {
                Projectile.ai[0] = 1f;
            }

            if (Projectile.owner == Main.myPlayer)
            {
                owner.GetModPlayer<ShieldMovePlayer>().Cover(3);
            }

            HoldLine(owner);
        }

        private Rectangle Line => new Rectangle((int)Projectile.Center.X - 14, (int)Projectile.Center.Y - 78, 32, 130);

        private void HoldLine(Player owner)
        {
            Rectangle line = Line;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile shot = Main.projectile[i];

                if (ShotWard.Stops(shot) && line.Intersects(shot.Hitbox))
                {
                    glint = 0;
                    SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.35f, Pitch = 0.7f }, shot.Center);
                    ShotWard.Break(shot, Gold);
                }
            }

            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                return;
            }

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (npc.active && !npc.friendly && !npc.boss && !npc.dontTakeDamage && npc.knockBackResist > 0f && npc.Hitbox.Intersects(line))
                {
                    npc.velocity.X = Math.Sign(npc.Center.X - owner.Center.X) * 4.5f;
                    npc.netUpdate |= Main.GameUpdateCount % 6 == 0;
                }
            }
        }

        private void Bursted()
        {
            if (Projectile.ai[0] == 1f)
            {
                Projectile.timeLeft = Bursts;
                SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.8f, Pitch = 0.1f }, Projectile.Center);
                SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.6f, Pitch = 0.1f }, Projectile.Center);
                ShotFx.Punch(Projectile.Center, 8f, 14);

                if (!Main.dedServ)
                {
                    ParticleBursts.Flash(Projectile.Center, Color.White, 3, 8, 12);

                    for (int i = 0; i < Petal.Length; i++)
                    {
                        ParticleBursts.Sparks(Projectile.Center + new Vector2(0f, -45f + 30f * i), Petal[i], 14, 8f, 30);
                        ShotFx.Shards(Projectile.Center + new Vector2(0f, -45f + 30f * i), Petal[i], 8, 7f, 0.12f, 40);
                    }
                }
            }

            Projectile.ai[0]++;
        }

        private float BurstRadius => EternalAegis.BurstRadius * (1f - (float)Math.Pow(1f - MathHelper.Clamp(Projectile.ai[0] / 14f, 0f, 1f), 3));

        public override bool? CanDamage() => Bursting;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, BurstRadius);

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.HitDirectionOverride = target.Center.X < Owner.Center.X ? -1 : 1;

        public override bool PreDraw(ref Color lightColor)
        {
            if (Bursting)
            {
                DrawBurst();
                return false;
            }

            float come = MathHelper.Clamp(Age / 16f, 0f, 1f);
            come = 1f - (1f - come) * (1f - come);
            float shine = MathHelper.Clamp(1f - glint / 12f, 0f, 1f);
            float last = Projectile.timeLeft < Bursts + 40 ? 0.5f + 0.5f * (float)Math.Sin(Age * 0.55f) : 0f;

            for (int i = 0; i < 4; i++)
            {
                DrawPetal(i, come, Math.Max(shine, 0.6f * last));
            }

            return false;
        }

        // One petal: a pointed leaf of light bowed away from the bearer, veined, its edge bright.
        private void DrawPetal(int i, float come, float shine)
        {
            // (they stand a little high: it is the ground that covers the feet)
            float side = (float)Math.Cos(facing) >= 0f ? 1f : -1f;
            float at = facing + ((i - 1.5f) * 0.56f - 0.24f) * side * come;
            Vector2 centre = Projectile.Center - facing.ToRotationVector2() * Before;
            float r = Before + 10f + 3f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 2.6f + i);
            Vector2 middle = centre + at.ToRotationVector2() * r * (0.4f + 0.6f * come);
            Vector2 along = (at + MathHelper.PiOver2).ToRotationVector2();
            Color color = Petal[i], pale = Color.Lerp(color, Color.White, 0.65f), lit = Color.Lerp(color, Color.White, 0.25f + 0.5f * shine), deep = Color.Lerp(color, Color.Black, 0.25f);
            const float half = 26f;
            ArtCells.Begin();

            ArtCells.Strip(middle - along * half, along, half * 2f, 24f, (s, b) =>
            {
                float u = s / half - 1f;
                float outward = -b * side + 8f * u * u;                    // bowed: its two ends lie back
                float outer = 16f * (1f - u * u) * come, inner = -8f * (1f - u * u) * come;

                if (outward > outer || outward < inner)
                {
                    return Color.Transparent;
                }

                if (outward > outer - 2.5f || outward < inner + 2f)
                {
                    return pale;
                }

                bool vein = Math.Abs(outward) < 1.1f || Math.Abs((Math.Abs(u) * half - outward * 0.7f) % 8f) < 1.6f;
                return Veil(vein ? lit : Color.Lerp(deep, color, 0.4f + 0.6f * shine), vein ? 1f : 0.8f);
            });

            ArtCells.End(Color.White, Color.Transparent, 0.95f);
        }

        // The dawn: a ring in eight parts, the four colours twice round, turning as it opens.
        private void DrawBurst()
        {
            float r = BurstRadius, fade = MathHelper.Clamp(Projectile.timeLeft / 14f, 0f, 1f), turn = Projectile.ai[0] * 0.03f;
            ArtCells.Begin();

            for (int i = 0; i < 8; i++)
            {
                Color color = Petal[i % 4];
                float from = turn + i * MathHelper.PiOver4;
                ArtCells.Band(Projectile.Center, Math.Max(0f, r - 34f * fade - 4f), r, from + 0.03f, from + MathHelper.PiOver4 - 0.03f, (t, a) =>
                    Veil(a > 0.86f ? Color.White : Color.Lerp(color, Color.White, a * 0.25f), fade * (0.1f + 0.9f * a)));
            }

            ArtCells.End(Color.White, Color.Transparent);
        }
    }
}
