using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Globals;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Guardian;

namespace Eternia.Content.Projectiles.Mage
{
    // A piece of the wall, on its way.
    public class GlacierShard : StaffSpell
    {
        private static readonly Color White = new Color(244, 253, 255);
        private static readonly Color Pale = new Color(184, 234, 252);
        private static readonly Color Blue = new Color(108, 182, 232);
        private static readonly Color Rim = new Color(22, 46, 92);

        protected override int Lasts => 44;

        protected override int Size => 14;

        public override bool Steered => false;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.penetrate = 2;
            Projectile.tileCollide = true;
        }

        protected override void Lives()
        {
            Projectile.velocity.Y += 0.05f;
            Projectile.rotation += 0.12f + 0.16f * Hash((int)State);
            Lighting.AddLight(Projectile.Center, 0.08f, 0.16f, 0.24f);

            if (!Main.dedServ && Age % 3 == 0)
            {
                ParticleSystem.Spawn(new PixelParticle(Projectile.Center, Projectile.velocity * 0.1f, Pale, 16));
            }
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item27 with { Volume = 0.25f, Pitch = 0.4f, MaxInstances = 4 }, Projectile.Center);
            ShotFx.Shards(Projectile.Center, Pale, 6, 3f, 0.2f, 22);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            // a broken block: longer than wide, one corner gone
            float length = 20f + 6f * Hash((int)State + 4);
            Vector2 along = Projectile.rotation.ToRotationVector2();
            ArtCells.Begin();
            ArtCells.Strip(Projectile.Center - along * length / 2f, along, length, 7f, (s, b) =>
                Math.Abs(b) > 6.4f - 0.24f * Math.Abs(s - length * 0.4f) || s + b * 1.3f > length - 2f ? Color.Transparent : b < -2.4f ? White : b < 1.6f ? Pale : Blue);
            ArtCells.End(LitAt(Projectile.Center, 0.6f), Rim);
            return false;
        }
    }
}
