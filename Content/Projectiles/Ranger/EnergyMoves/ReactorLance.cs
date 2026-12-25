using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.GunMoves;

namespace Eternia.Content.Projectiles.Ranger.EnergyMoves
{
    // A SHOULDER CANNON'S SHOT (D-077, 2026-12-25): a straight line to its foe, and it stops there. ai[2] which of the two (plus one).
    public class ReactorLance : LabMoves.LabRay
    {
        private static readonly Color White = new Color(255, 255, 255);
        private static readonly Color Cyan = new Color(120, 240, 255);
        private static readonly Color Blue = new Color(58, 116, 238);

        protected override int Lasts => 11;

        protected override int MostFoes => 1;

        protected override float Wide => 10f;

        protected override void Begins()
        {
            (Find<ReactorWings>(Owner)?.ModProjectile as ReactorWings)?.Kick((int)Projectile.ai[2] == 1 ? 0 : 1, End);
            ShotFx.Cone(Projectile.Center, (End - Projectile.Center).SafeNormalize(Vector2.UnitX), Cyan, 3, 5f, 0.4f, 12);

            if ((int)Projectile.ai[2] == 1)
            {
                SoundEngine.PlaySound(SoundID.Item158 with { Volume = 0.35f, Pitch = 0.2f, MaxInstances = 3 }, Projectile.Center);
            }
        }

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone) => ParticleBursts.Sparks(target.Center, Cyan, 4, 4f, 14);

        public override bool PreDraw(ref Color lightColor)
        {
            Vector2 way = End - Projectile.Center;
            float long1 = way.Length();

            if (long1 < 4f)
            {
                return false;
            }

            ArtCells.Begin();
            ArtCells.Strip(Projectile.Center, way / long1, long1, 5f, (s, b) =>
            {
                float half = 4.4f * Fade, dash = (s + Age * 18f) % 30f;
                return Math.Abs(b) > half ? Color.Transparent : Math.Abs(b) < half * 0.45f ? White : dash < 19f ? Cyan : Blue;
            });
            ArtCells.End(Color.White, Color.Transparent, Math.Min(1f, Fade * 2f));
            ShotFx.Halo(End, Cyan, 2, 0.5f * Fade);
            return false;
        }
    }
}
