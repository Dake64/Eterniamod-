using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Guns
{
    // The Pulse Launcher's own round (D-065): a green charge that beats -- a ring of light leaves it
    // with every beat. It ends in a ring. Converts its ammo.
    //
    // Where it ends it stays (D-077): the Pulse Launcher leaves a mine there (LabMoves.PulseMine).
    public class PulseCharge : GunRound
    {
        private static readonly Color Pulse = new(100, 255, 170);

        protected override Color Hue => Pulse;
        protected override float Length => 56f;

        // It has left its mine (in the foe it struck).
        public bool Left { get; set; }

        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);

            if (!Left && timeLeft > 0 && Projectile.owner == Main.myPlayer)
            {
                PulseLauncher.Leave(Projectile, null);
            }
        }

        public override void Fly(Projectile p, int age, bool heavy, Color ammo)
        {
            base.Fly(p, age, heavy, ammo);

            if (!Main.dedServ && age > 0 && age % 10 == 0)
            {
                ParticleSystem.Spawn(new RingParticle(p.Center, Pulse, 3f, 12f, 14, 1));
            }
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ParticleBursts.Ring(p.Center, Pulse, 3f, 20f, 14, 1);
            ParticleBursts.Flash(p.Center, Pulse, 1, 2, 6);
        }
    }
}
