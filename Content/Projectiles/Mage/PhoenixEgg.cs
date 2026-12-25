using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Mage
{
    // What the phoenix leaves (D-077): an egg among embers. It hurts nobody; a bird that flies over it is reborn.
    // ai[1]: how many times its bird had been.
    public class PhoenixEgg : StaffSpell
    {
        private static readonly Color Shell = new Color(232, 92, 38);
        private static readonly Color ShellLit = new Color(255, 160, 74);
        private static readonly Color ShellDark = new Color(150, 34, 34);
        private static readonly Color Vein = new Color(255, 236, 160);
        private static readonly Color Rim = new Color(66, 14, 24);

        protected override int Lasts => PhoenixStaff.EggTicks;

        protected override int Size => 18;

        public override bool? CanDamage() => false;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.tileCollide = true;
        }

        protected override void Lives()
        {
            Projectile.velocity.X *= 0.95f;
            Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.12f, 6f);
            float beat = 0.5f + 0.5f * (float)Math.Sin(Age * 0.12f);
            Lighting.AddLight(Projectile.Center, 0.5f + 0.3f * beat, 0.24f + 0.14f * beat, 0.06f);

            if (!Main.dedServ && Age % 5 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center + new Vector2(Main.rand.NextFloat(-12f, 12f), 8f), new Vector2(0f, Main.rand.NextFloat(-1.4f, -0.4f)), SpellArt.Fire[Main.rand.Next(1, 3)], 30));
            }
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            Projectile.velocity = Vector2.Zero;
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item27 with { Volume = 0.4f, Pitch = -0.2f }, Projectile.Center);
            ShotFx.Shards(Projectile.Center, ShellLit, 10, 3.5f, 0.2f, 30, true, 2);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // it beats like a heart, faster when little is left
            float rate = Projectile.timeLeft < 120 ? 0.34f : 0.14f;
            float beat = Math.Max(0f, (float)Math.Sin(Age * rate));
            float big = 1f + 0.1f * State + 0.05f * beat;
            float fade = MathHelper.Clamp(Projectile.timeLeft / 20f, 0f, 1f);
            ShotFx.Halo(Projectile.Center, SpellArt.Fire[2], 1 + (int)State, (0.35f + 0.35f * beat) * fade);
            ArtCells.Begin();

            // embers for a nest
            for (int i = 0; i < 9; i++)
            {
                ArtCells.Dot(Projectile.Center + new Vector2(-14f + 3.5f * i, 8f + (i % 2) * 2f), Hash(i + Age / 9) > 0.5f ? SpellArt.Fire[2] : SpellArt.Fire[3], 2);
            }

            SpellArt.Cells(Projectile.Center - new Vector2(0f, 3f), 14f * big, 16f * big, (dx, dy) =>
            {
                float x = dx / big, y = dy / big;
                float half = y < 0f ? 8.6f * (float)Math.Sqrt(Math.Max(0f, 1f - y * y / 156f)) : 8.6f * (float)Math.Sqrt(Math.Max(0f, 1f - y * y / 90f));

                if (Math.Abs(x) > half)
                {
                    return Color.Transparent;
                }

                bool vein = Math.Abs(x - 3f * Math.Sin(y * 0.6f)) < 1f || Math.Abs(y + 2f - 2f * Math.Sin(x * 0.7f + 1f)) < 1f && x > -4f;
                float light = -x * 0.09f - y * 0.06f;
                return vein && beat > 0.15f ? Vein : light > 0.42f ? ShellLit : light > -0.35f ? Shell : ShellDark;
            });
            ArtCells.End(Color.White, Rim, fade);
            return false;
        }
    }
}
