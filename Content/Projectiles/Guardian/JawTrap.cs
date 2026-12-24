using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Guardian;
using Eternia.Content.NPCs;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Guardian
{
    // THE JAWS (the Corrupt Shield, D-077): two rows of teeth that close on whoever struck the shield, and
    // chew. ai[0] is the foe; ai[1] is 1 if it can be held (GrippedNPC.Fits): held, it neither moves nor
    // hurts anyone until they let go. A boss, or something too big, is only bitten twice.
    public class JawTrap : ShieldEcho
    {
        private static readonly Color Gum = new Color(126, 58, 122);
        private static readonly Color Flesh = new Color(178, 92, 160);
        private static readonly Color Tooth = new Color(240, 230, 200);
        private static readonly Color Dark = new Color(38, 16, 46);
        private static readonly Color Bile = new Color(170, 220, 70);

        protected override int Lasts => CorruptShield.ChewTicks;

        protected override int Every => CorruptShield.BiteEvery - 2;

        private bool Holds => Projectile.ai[1] > 0f;

        private NPC Foe => Main.npc[(int)Projectile.ai[0]];

        private float wide = 34f;

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.NPCDeath13 with { Volume = 0.6f, Pitch = 0.2f }, Projectile.Center);

            if (!Holds)
            {
                Projectile.timeLeft = CorruptShield.BossChewTicks;
            }
        }

        protected override void Lives()
        {
            NPC foe = Foe;

            if (!foe.active)
            {
                Projectile.Kill();
                return;
            }

            wide = MathHelper.Clamp(Math.Max(foe.width, foe.height) * 0.5f + 14f, 26f, 58f);
            Projectile.Center = foe.Center;

            if (Holds)
            {
                GrippedNPC.Hold(foe);
            }

            if (Shut(Age) && !Shut(Age - 1))
            {
                SoundEngine.PlaySound(SoundID.NPCHit1 with { Volume = 0.6f, Pitch = -0.4f }, foe.Center);

                if (!Main.dedServ)
                {
                    ShotFx.Shards(foe.Center, Bile, 7, 3.4f, 0.22f, 24, false);
                    ParticleBursts.Sparks(foe.Center, Flesh, 5, 3f, 16);
                }
            }
        }

        // Open to shut and back, once every BiteEvery ticks: shut for the last third.
        private static bool Shut(int age) => age > 4 && Phase(age) >= 0.62f;

        private static float Phase(int age) => (age % CorruptShield.BiteEvery) / (float)CorruptShield.BiteEvery;

        public override bool? CanDamage() => Shut(Age);

        public override bool? CanHitNPC(NPC target) => target.whoAmI == (int)Projectile.ai[0] ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => true;

        public override bool PreDraw(ref Color lightColor)
        {
            float phase = Phase(Age);
            float open = phase < 0.45f ? 1f - 0.15f * phase : phase < 0.62f ? MathHelper.Lerp(0.9f, 0f, (phase - 0.45f) / 0.17f) : 0.1f * (float)Math.Abs(Math.Sin(Age * 1.1f));
            float come = MathHelper.Clamp(Age / 5f, 0f, 1f), leave = MathHelper.Clamp(Projectile.timeLeft / 8f, 0f, 1f);
            open = MathHelper.Lerp(1.7f, open, come) + (1f - leave) * 0.9f;
            Color light = Color.Lerp(Lighting.GetColor(Projectile.Center.ToTileCoordinates()), Color.White, 0.35f);

            for (int side = -1; side <= 1; side += 2)
            {
                Jaw(side, open * wide * 0.62f, light, come * leave);
            }

            return false;
        }

        // One jaw: a bow of gum, and the teeth along its inside, the middle ones the longest.
        private void Jaw(int side, float apart, Color light, float fade)
        {
            float w = wide;
            Vector2 mid = Projectile.Center + new Vector2(0f, side * apart);
            ArtCells.Begin();

            for (float x = -w; x <= w; x += 2f)
            {
                float u = x / w;
                float bow = w * 0.42f * (1f - u * u);                                // how far back the gum bows here
                float thick = 5f + 6f * (1f - u * u);

                for (float d = 0f; d <= thick; d += 2f)
                {
                    float y = side * (bow * 0.9f + d);
                    ArtCells.Dot(mid + new Vector2(x, y), d < 2f ? Dark : d > thick - 3f ? Gum : Flesh);
                }

                // a tooth every ten pixels, each a point toward the other jaw
                float along = Math.Abs(x + (side > 0 ? 5f : 0f)) % 10f;
                float inTooth = Math.Abs(along - 5f) / 5f;
                float tall = (8f + 8f * (1f - u * u)) * (1f - inTooth);

                for (float d = 0f; d < tall; d += 2f)
                {
                    ArtCells.Dot(mid + new Vector2(x, side * (bow * 0.9f - d)), d > tall * 0.6f ? Color.White : Tooth);
                }
            }

            ArtCells.End(light, Dark, fade);
        }
    }
}
