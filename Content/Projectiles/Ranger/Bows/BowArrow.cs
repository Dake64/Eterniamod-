using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Projectiles.Ranger.Bows
{
    // D-065: every bow fires its own arrow. A bow's arrow is a GunRound with a Wooden Arrow's numbers
    // and its very flight -- vanilla's arrow AI, the fall included (aiStyle 1, AIType) -- and it is an
    // arrow (Projectile.arrow), so the Archer's Concentration, Perfect Shot and every bow's signature
    // read it as before. Its look: no flash (a bow has no barrel), a thinner, fainter ribbon than a
    // bullet's, the arrow's tick where it ends; a Perfect Shot is drawn bigger (GunRoundLook.MarkHeavy).
    // Sprites: tools/gen_bow_arrows.ps1.
    public abstract class BowArrow : GunRound
    {
        protected override int Width => 1;
        protected override float Length => 70f;
        protected override float HaloOpacity => 0.18f;
        protected override float Glow => 0.25f;
        protected override int TicksPerFrame => 5;
        protected override float Grow => 1.3f;
        protected override bool Flash => false;
        protected override SoundStyle KillSound => SoundID.Dig;

        public override void SetDefaults()
        {
            // A Wooden Arrow's numbers, and its flight.
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            AIType = ProjectileID.WoodenArrowFriendly;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.arrow = true;
        }

        // A Perfect Shot's arrow leaves a glint on the string as it goes.
        public override void Fly(Projectile p, int age, bool heavy, Color ammo)
        {
            base.Fly(p, age, heavy, ammo);

            if (age == 0 && heavy)
            {
                ShotFx.Twinkle(p.Center, Hue, 3, 14);
            }
        }

        // Where it ends: a few motes of its colour (an arrow does not burst like a bullet).
        public override void Burst(Projectile p, bool heavy, Color ammo)
        {
            ParticleBursts.Sparks(p.Center, ammo.A > 0 ? ammo : Hue, heavy ? 5 : 3, 2f, 14);
        }
    }
}
