using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Eternia.Content.Globals;
using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Ranger.BowMoves
{
    // THE FROSTPIERCER'S BLOCK (D-077, 2026-12-24): the ice climbs a foe with every arrow, and the fourth closes it: a
    // block with somebody inside, stopped dead (a boss only slowed). The next arrow breaks it, on them and
    // on everybody round them.
    //
    // ai[0] the foe, ai[1] the arrows in it: at IceArrows it is a whole block.
    public class IceBlock : StuckSpell
    {
        private static readonly Color White = new Color(244, 253, 255);
        private static readonly Color Pale = new Color(178, 228, 250);
        private static readonly Color Blue = new Color(96, 172, 230);
        private static readonly Color Deep = new Color(44, 92, 168);

        private float climbed;

        protected override int Lasts => Frostpiercer.IceTicks;

        protected override int Size => 24;

        public bool Whole => State >= Frostpiercer.IceArrows;

        // An arrow more; the one that closes it stops them.
        public void Climb(NPC foe)
        {
            Feed(Frostpiercer.IceArrows);

            if (!Whole)
            {
                return;
            }

            if (foe.boss)
            {
                ElementalStatusGlobalNPC.Chill(foe, deep: true, 120);
            }
            else
            {
                ElementalStatusGlobalNPC.Freeze(foe, Frostpiercer.FreezeTicks);
            }

            SoundEngine.PlaySound(SoundID.Item28 with { Volume = 0.8f, Pitch = -0.3f }, foe.Center);
        }

        // The arrow after: it breaks. On the archer's client.
        public void Shatter(int damage)
        {
            Blow(damage * Frostpiercer.BreakShare);

            for (int i = 0; i < Frostpiercer.Shards; i++)
            {
                Vector2 way = (MathHelper.TwoPi * (i + 0.5f) / Frostpiercer.Shards).ToRotationVector2();
                Spawn<IceShard>(Projectile.Center, way * 13f, Frostpiercer.ShardShare / Frostpiercer.BreakShare, Projectile.ai[0], false);
            }

            Projectile.ai[2] = 1f;
            Projectile.timeLeft = 4;
            Projectile.netUpdate = true;
        }

        protected override void Rides(NPC foe)
        {
            climbed = MathHelper.Lerp(climbed, State / Frostpiercer.IceArrows, 0.25f);
            Projectile.velocity *= 0.8f;                    // (the block closes round the middle of them)
            Lighting.AddLight(foe.Center, 0.1f, 0.24f * climbed, 0.36f * climbed);
        }

        public override void OnKill(int timeLeft)
        {
            bool broken = Projectile.ai[2] == 1f;

            if (Main.dedServ)
            {
                return;
            }

            SoundEngine.PlaySound(SoundID.Item27 with { Volume = broken ? 1f : 0.4f, Pitch = broken ? -0.2f : 0.3f }, Projectile.Center);
            ShotFx.Shards(Projectile.Center, Pale, broken ? 22 : 8, broken ? 6f : 2.4f, 0.24f, 34);

            if (broken)
            {
                ParticleBursts.Ring(Projectile.Center, White, 10f, 74f, 16, 2);
                ShotFx.Punch(Projectile.Center, 2.4f, 8);
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (Foe is not NPC foe || climbed <= 0.02f)
            {
                return false;
            }

            // facets up from the feet; whole, it closes over the head
            float half = MathHelper.Clamp(foe.width * 0.5f + 7f, 18f, 74f), tall = MathHelper.Clamp(foe.height + 14f, 34f, 150f);
            Vector2 feet = new Vector2(foe.Center.X, Math.Min(foe.Bottom.Y, foe.Center.Y + tall * 0.5f) + 3f);
            float height = tall * climbed;
            bool whole = Whole;
            int flash = Rested < 8 ? 8 - Rested : 0;
            float fade = Math.Min(1f, Projectile.timeLeft / 10f);
            SpellArt.Fill(feet - new Vector2(0f, tall * 0.5f), half + 6f, tall * 0.5f + 6f, (dx, dy) =>
            {
                float up = tall * 0.5f - dy;

                if (up < 0f)
                {
                    return Color.Transparent;
                }

                // three spires, their tops broken
                float column = (dx + half) / (half * 2f) * 3f;
                int spire = Math.Clamp((int)column, 0, 2);
                float inside = column - spire;
                float top = height * (spire == 1 ? 1f : 0.76f + 0.1f * spire) - Math.Abs(inside - (spire == 0 ? 0.7f : 0.35f)) * 12f;
                float bulge = half * (0.9f + 0.1f * (float)Math.Sin(up / tall * 3f));

                if (Math.Abs(dx) > bulge || up > top)
                {
                    return Color.Transparent;
                }

                bool edge = Math.Abs(dx) > bulge - 2.4f || up > top - 2.4f || inside < 2.6f / half && spire > 0;
                float crack = Math.Abs((dx * 0.8f + up * 0.6f) % 23f);

                if (edge)
                {
                    return Veil(flash > 0 ? White : Pale, 0.95f);
                }

                if (crack < 1.6f && inside > 0.2f)
                {
                    return Veil(White, 0.7f);
                }

                float tone = inside + (up / tall) * 0.3f;
                return Veil(tone < 0.4f ? Pale : tone < 0.85f ? Blue : Deep, (whole ? 0.62f : 0.42f) + flash * 0.03f);
            }, fade);
            return false;
        }
    }
}
