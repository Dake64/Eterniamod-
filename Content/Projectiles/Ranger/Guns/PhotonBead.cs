using Microsoft.Xna.Framework;
using Eternia.Content.Items.Weapons.Ranger;
using System.Collections.Generic;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Eternia.Content.Projectiles.Ranger.Guns
{
    // The Experimental Photon Rifle's own round (D-065): a bead of yellow light wearing a four-pointed
    // glint. It ends in a twinkle. Converts its ammo.
    //
    // It bounces (D-077), in as it goes out, and leaves its way drawn in the air (LabMoves.PhotonThread).
    public class PhotonBead : GunRound
    {
        private static readonly Color Photon = new(255, 236, 130);

        protected override Color Hue => Photon;
        protected override float Length => 70f;

        private readonly List<Vector2> way = new();

        // How many walls it has met.
        public int Bounced { get; private set; }

        public override bool PreAI()
        {
            if (way.Count == 0)
            {
                way.Add(Projectile.Center);
            }

            return true;
        }

        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            if (Bounced >= ExperimentalPhotonRifle.Bounces)
            {
                return true;
            }

            Bounced++;
            way.Add(Projectile.Center);
            Projectile.velocity = new Vector2(Projectile.velocity.X != oldVelocity.X ? -oldVelocity.X : oldVelocity.X, Projectile.velocity.Y != oldVelocity.Y ? -oldVelocity.Y : oldVelocity.Y);
            ShotFx.Twinkle(Projectile.Center, Color.White, 4, 10);
            SoundEngine.PlaySound(SoundID.Item35 with { Volume = 0.2f, Pitch = 0.5f + 0.15f * Bounced, MaxInstances = 4 }, Projectile.Center);
            return false;
        }

        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);

            if (Projectile.owner != Main.myPlayer || way.Count == 0)
            {
                return;
            }

            // (a little past the foe that stopped it)
            Vector2 on = Projectile.velocity.SafeNormalize(Vector2.Zero), end = Projectile.Center;

            for (float d = 0f; d < ExperimentalPhotonRifle.ThreadPast && !Collision.SolidCollision(end + on * 8f - new Vector2(2f), 4, 4); d += 8f)
            {
                end += on * 8f;
            }

            way.Add(end);
            ExperimentalPhotonRifle.Leave(Projectile, way.ToArray());
        }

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
