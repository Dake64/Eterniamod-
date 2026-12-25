using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Globals;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Progression;

namespace Eternia.Content.Projectiles.Mage
{
    // TWO ELEMENTS MEET (D-077, 2026-12-24): what comes of it depends on the pair. Every one of the six strikes
    // the five foes nearest for the same; each does something of its own to them, and looks it.
    //
    // ai[1]: the pair.
    public class ReactionBurst : StaffSpell
    {
        public const int Steam = 0;        // fire and water: it blinds; they wander
        public const int Firestorm = 1;    // fire and wind: it draws them in, ablaze
        public const int Magma = 2;        // fire and earth: Hellfire
        public const int Blizzard = 3;     // water and wind: a deep chill
        public const int Mud = 4;          // water and earth: it holds them fast
        public const int Sandstorm = 5;    // wind and earth: it throws them up

        public static readonly string[] Names = { "Steam", "Firestorm", "Magma", "Blizzard", "Mud", "Sandstorm" };

        // Each one's four tones, brightest first.
        private static readonly Color[][] Tones =
        {
            new[] { new Color(252, 254, 255), new Color(214, 228, 240), new Color(158, 178, 204), new Color(98, 112, 146) },
            new[] { new Color(255, 250, 206), new Color(255, 196, 84), new Color(244, 104, 44), new Color(122, 44, 60) },
            new[] { new Color(255, 238, 160), new Color(255, 150, 48), new Color(206, 60, 34), new Color(72, 28, 32) },
            new[] { new Color(255, 255, 255), new Color(190, 238, 255), new Color(104, 184, 240), new Color(52, 86, 168) },
            new[] { new Color(182, 176, 140), new Color(128, 112, 88), new Color(86, 70, 62), new Color(42, 34, 42) },
            new[] { new Color(255, 242, 196), new Color(234, 200, 128), new Color(188, 142, 84), new Color(108, 74, 56) },
        };

        protected override int Lasts => 26;

        protected override int Size => 20;

        protected override int MostFoes => 5;

        protected override bool HasElement => false;     // (the pair says what it does)

        private int Pair => Math.Clamp((int)State, 0, Tones.Length - 1);

        private float Radius => ElementalSageScepter.ReactionRadius * (Awakened ? 1.3f : 1f);

        // The pair two elements make, whichever came first.
        public static int Of(int one, int other)
        {
            int a = Math.Min(one, other), b = Math.Max(one, other);
            return a == ElementalAttunement.Fire ? b - 1 : a == ElementalAttunement.Water ? b + 1 : Sandstorm;
        }

        protected override void Begins()
        {
            Color[] tones = Tones[Pair];
            Vector2 at = Projectile.Center;
            SoundEngine.PlaySound((Pair switch
            {
                Steam => SoundID.Item34,
                Firestorm => SoundID.Item74,
                Magma => SoundID.Item14,
                Blizzard => SoundID.Item27,
                Mud => SoundID.NPCDeath1,
                _ => SoundID.Item69,
            }) with { Volume = 0.6f, MaxInstances = 3 }, at);

            if (Mine)
            {
                CombatText.NewText(new Rectangle((int)at.X - 10, (int)at.Y - 40, 20, 10), tones[1], Names[Pair]);
            }

            ShotFx.Shards(at, tones[1], Pair is Magma or Mud ? 16 : 10, 5f, Pair is Magma or Mud ? 0.22f : 0.03f, 32, Pair != Mud, Pair is Magma or Mud ? 2 : 1);
            ShotFx.Punch(at, 1.4f, 7);

            if (Pair == Steam)
            {
                ParticleBursts.Puff(at, tones[1], 8, 40);
            }
        }

        protected override void Lives()
        {
            Lighting.AddLight(Projectile.Center, Tones[Pair][1].ToVector3() * 0.7f);

            // what a pair does to the lesser foes about it (only the server moves them)
            for (int i = 0; i < Main.maxNPCs && Pair is Firestorm or Mud or Sandstorm; i++)
            {
                NPC npc = Main.npc[i];

                if (!Light(npc) || !CircleHits(npc.Hitbox, Projectile.Center, Radius))
                {
                    continue;
                }

                if (Pair == Firestorm)
                {
                    npc.velocity = Vector2.Lerp(npc.velocity, (Projectile.Center - npc.Center) * 0.1f, 0.25f);
                }
                else if (Pair == Mud)
                {
                    npc.velocity *= 0.6f;
                }
                else if (Age == 1)
                {
                    npc.velocity = new Vector2(npc.velocity.X * 0.3f, -7f);
                }

                npc.netUpdate |= Age % 8 == 1;
            }
        }

        public override bool? CanDamage() => Age <= 4 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, Projectile.Center, Radius);

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.Knockback *= 0f;
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            switch (Pair)
            {
                case Steam:
                    target.AddBuff(BuffID.Confused, 90);
                    break;

                case Firestorm:
                    target.AddBuff(BuffID.OnFire, 300);
                    break;

                case Magma:
                    target.AddBuff(BuffID.OnFire3, 180);
                    break;

                case Blizzard:
                    ElementalStatusGlobalNPC.Chill(target, deep: true, ElementalAttunement.ChillTicks);
                    break;

                case Mud:
                    ElementalStatusGlobalNPC.Chill(target, deep: false, ElementalAttunement.ChillTicks * 2);
                    break;
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            float t = Age / (float)Lasts;
            Color[] tones = Tones[Pair];

            if (Pair is Steam or Magma or Mud)
            {
                SpellArt.Blast(Projectile.Center, Radius, t, Projectile.identity, tones);
                return false;
            }

            float swell = 1f - (1f - Math.Min(1f, t * 2f)) * (1f - Math.Min(1f, t * 2f)), fade = Math.Min(1f, (1f - t) * 3f);
            float radius = Radius * swell;

            if (Pair == Blizzard)
            {
                // a great flake: six arms, each with its needles
                SpellArt.Fill(Projectile.Center, radius, radius, (dx, dy) =>
                {
                    float away = (float)Math.Sqrt(dx * dx + dy * dy);
                    float turn = (float)Math.Atan2(dy, dx) + t * 0.5f + 20f * MathHelper.TwoPi;
                    float third = MathHelper.Pi / 3f;
                    float off = turn % third - third / 2f;
                    float s = away * (float)Math.Cos(off), b = Math.Abs(away * (float)Math.Sin(off));

                    if (s > radius)
                    {
                        return Color.Transparent;
                    }

                    float arm = 3.4f * (1f - s / radius) + 1.2f;
                    float needle = (s - b * 0.9f) % 19f;
                    bool side = needle < 3.6f && needle > 0f && b < (1f - s / radius) * radius * 0.42f + 2f && s > 8f;
                    return b < arm * 0.5f ? tones[0] : b < arm ? tones[1] : side ? (needle < 1.9f ? tones[1] : tones[2]) : b < arm + 1.6f || side ? tones[3] : away < radius * 0.3f ? Veil(tones[2], 0.5f) : Color.Transparent;
                }, fade);
                return false;
            }

            // a whirl of the two, that winds as it opens
            float wind = Pair == Firestorm ? -1f : 1f;
            SpellArt.Fill(Projectile.Center, radius, radius * 0.8f, (dx, dy) =>
            {
                dy *= 1.25f;
                float away = (float)Math.Sqrt(dx * dx + dy * dy) / radius;

                if (away > 1f)
                {
                    return Color.Transparent;
                }

                float angle = (float)Math.Atan2(dy, dx);
                float arm = (float)Math.Sin(angle * 3f + wind * (away * 6.5f + t * 13f)) + 0.35f * (float)Math.Sin(angle * 7f - wind * t * 17f + away * 4f);
                arm -= away * away * 0.9f + t * 0.7f;
                return arm > 0.52f ? tones[0] : arm > 0.12f ? tones[1] : arm > -0.34f ? tones[2] : arm > -0.72f ? Veil(tones[3], 0.75f) : Color.Transparent;
            }, fade);
            return false;
        }
    }
}
