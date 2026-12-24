using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Fighter;
using Eternia.Content.Particles;
using Eternia.Content.Players;

namespace Eternia.Content.Projectiles.Fighter
{
    // WHEN PULL AND PUSH MEET (D-077, the Luminite Knuckles): on a foe both of them have just moved, a
    // blue sphere and a red one close in from either side, and where they touch there is nothing left.
    //
    // ai[0]: the foe it closes on (it follows it until they meet).
    public class HollowCrash : ModProjectile
    {
        private const int Meet = 14, Blast = 16;

        private static readonly Color Blue = new Color(70, 150, 255);
        private static readonly Color Red = new Color(255, 70, 84);
        private static readonly Color Violet = new Color(190, 96, 255);

        public override string Texture => "ETERNIA/Content/Projectiles/Held/RuneCircle";

        private int Age => (int)Projectile.localAI[0];

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Meet + Blast;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
        }

        public override bool ShouldUpdatePosition() => false;

        public override void AI()
        {
            int foe = (int)Projectile.ai[0];

            if (Age < Meet && foe >= 0 && foe < Main.maxNPCs && Main.npc[foe].active)
            {
                Projectile.Center = Main.npc[foe].Center;
            }

            if (Age == 0)
            {
                SoundEngine.PlaySound(SoundID.Item15 with { Pitch = -0.4f, Volume = 0.7f }, Projectile.Center);
            }

            if (Age == Meet)
            {
                SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.3f, Volume = 0.7f }, Projectile.Center);
                SoundEngine.PlaySound(SoundID.Item122 with { Pitch = -0.2f, Volume = 0.45f }, Projectile.Center);
                ParticleBursts.Ring(Projectile.Center, Violet, 10f, LuminiteKnuckles.CrashRadius + 10f, 18, 2);
                ShotFx.Shards(Projectile.Center, Violet, 16, 6f, 0f, 26);
                ShotFx.Punch(Projectile.Center, 4.5f, 11);
            }

            if (Age >= Meet)
            {
                Lighting.AddLight(Projectile.Center, 0.7f, 0.35f, 1f);
            }

            Projectile.localAI[0]++;
        }

        public override bool? CanDamage() => Age >= Meet && Age <= Meet + 4 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            Vector2 nearest = Vector2.Clamp(Projectile.Center, targetHitbox.TopLeft(), targetHitbox.BottomRight());
            return Vector2.DistanceSquared(nearest, Projectile.Center) <= LuminiteKnuckles.CrashRadius * LuminiteKnuckles.CrashRadius;
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.Knockback *= 0.2f;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            Main.player[Projectile.owner].GetModPlayer<FistMovePlayer>().Land(Projectile, target, hit, damageDone, 1f);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 at = Projectile.Center;
            ArtCells.Begin();

            if (Age < Meet)
            {
                // the two of them, turning a quarter round it as they close
                float near = 1f - (float)Math.Pow(Age / (float)Meet, 2);
                float turn = 1.4f * (1f - near);

                for (int i = 0; i < 2; i++)
                {
                    Color colour = i == 0 ? Blue : Red;
                    Vector2 way = (turn + i * MathHelper.Pi).ToRotationVector2();
                    Orb(at + way * (12f + 74f * near), 13f, colour);

                    for (int k = 1; k <= 7; k++)
                    {
                        // the road behind it
                        float behind = MathHelper.Clamp(near + k * 0.05f, 0f, 1.2f);
                        Vector2 was = at + (turn - k * 0.09f + i * MathHelper.Pi).ToRotationVector2() * (12f + 74f * behind);
                        ArtCells.Dot(was, new Color(colour.R, colour.G, colour.B, 0) * (0.8f - 0.1f * k), Math.Max(1, 5 - k / 2));
                    }
                }

                ArtCells.End(Color.White, Color.Transparent);
                return false;
            }

            // what they leave: a hollow violet sphere that opens and thins away
            float t = (Age - Meet) / (float)Blast;
            float radius = LuminiteKnuckles.CrashRadius * (1f - (float)Math.Pow(1f - Math.Min(1f, t * 1.8f), 3));
            float wall = MathHelper.Lerp(0.75f, 0.12f, t);
            int spin = Age;
            ArtCells.Band(at, 0.5f, radius + 0.5f, 0f, MathHelper.TwoPi, (f, b) =>
            {
                if (b < 1f - wall)
                {
                    return t < 0.4f && b < 0.55f * (1f - t * 2f) ? Color.White : Color.Transparent;
                }

                float deep = (b - (1f - wall)) / wall;
                float swirl = (float)Math.Sin(f * MathHelper.TwoPi * 3f + b * 6f - spin * 0.5f);
                return deep > 0.9f ? Color.White : swirl > 0.35f ? (Math.Sin(f * MathHelper.TwoPi + spin * 0.2f) > 0 ? Blue : Red) : deep > 0.5f ? Violet : new Color(84, 30, 140);
            });
            ArtCells.End(Color.White, Color.Transparent, 0.9f * (1f - t));
            return false;
        }

        // A sphere of light: a white heart, its colour, its dark edge.
        internal static void Orb(Vector2 at, float radius, Color colour)
        {
            Color dark = new Color(colour.R / 3, colour.G / 3, colour.B / 3);
            ArtCells.Band(at, 0f, radius, 0f, MathHelper.TwoPi, (f, b) => b < 0.38f ? Color.White : b < 0.78f ? colour : dark);
        }
    }
}
