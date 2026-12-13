using Microsoft.Xna.Framework;

using Terraria;

namespace Eternia.Content.Projectiles.Ranger.Guns
{
    // The Experimental Photon Rifle's own round (D-065): a bead of yellow light wearing a four-pointed
    // glint. It ends in a twinkle. Converts its ammo.
    public class PhotonBead : GunRound
    {
        private static readonly Color Photon = new(255, 236, 130);

        protected override Color Hue => Photon;
        protected override float Length => 70f;

        public override void Paint(Projectile p, int age, bool heavy, Color ammo)
        {
            base.Paint(p, age, heavy, ammo);
            ShotFx.Flare(p.Center, Photon, 3 + age / 6 % 2, 0.8f);
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ShotFx.Twinkle(p.Center, Photon, 4, 14);
        }
    }
}
