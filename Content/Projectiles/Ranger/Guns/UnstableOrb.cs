using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Ranger.Guns
{
    // The Unstable Plasma Cannon's own round (D-065): a big ball of green plasma with violet veins,
    // swelling and shrinking, spitting drops, on a thick wavering ribbon. It ends in a heavy splat,
    // a dull boom and a kick of the camera. Converts its ammo.
    //
    // ai[1] how charged it was (D-077), 0 to 1: it is that much bigger, and it bursts where it ends.
    public class UnstableOrb : GunRound
    {
        private static readonly Color Plasma = new(120, 255, 110);
        private static readonly Color Vein = new(190, 110, 255);

        protected override Color Hue => Plasma;
        protected override Color Tail => Vein * 0.3f;
        protected override int Width => 4;
        protected override float Length => 70f;
        protected override int TicksPerFrame => 3;
        protected override float HaloOpacity => 0.35f;
        protected override float Glow => 0.5f;

        // The foe it struck (index plus one): its burst is for the others.
        public int Struck { get; set; }

        public override void OnKill(int timeLeft)
        {
            base.OnKill(timeLeft);

            if (Projectile.owner == Main.myPlayer)
            {
                UnstablePlasmaCannon.Bursts(Projectile, Struck);
            }
        }

        public override void Fly(Projectile p, int age, bool heavy, Color ammo)
        {
            base.Fly(p, age, heavy, ammo);

            if (!Main.dedServ && age % 7 == 0)
            {
                ShotFx.Shards(p.Center, Main.rand.NextBool() ? Plasma : Vein, 1, 1f, 0.12f, 22);
            }
        }

        public override void Paint(Projectile p, int age, bool heavy, Color ammo)
        {
            float charge = p.ai[1];
            ShotFx.Ribbon(p, Plasma, Vein * 0.3f, 4 + (int)(5f * charge), 0.7f, Length * (1f + charge), wave: 2f + 2f * charge, waveLength: 22f);
            ShotFx.Halo(p.Center, Plasma, 2 + (int)(2f * charge), 0.3f);
            Body(p, age, Color.White, 1f + 1.2f * charge);
        }

        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ParticleBursts.Flash(p.Center, Plasma, 1, 4, 10);
            ShotFx.Shards(p.Center, Plasma, 5, 3f, 0.18f, 26);
            ShotFx.Shards(p.Center, Vein, 3, 2.5f, 0.18f, 26);
            ShotFx.Punch(p.Center, 1.5f, 8);

            if (!Main.dedServ)
            {
                SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.25f, Pitch = 0.2f }, p.Center);
            }
        }
    }
}
