using Terraria;

namespace Eternia.Content.Projectiles.Bosses
{
    // Prototype-02's wing blades (D-057, 2026-12-11): the Vessel Repaired throws the blades of
    // its wings, dark steel with a gold tip, which spin as they wind up and then hunt you
    // (PrototypeSeeker). The class keeps the name of the energy drones it replaced.
    public class PrototypeDrone : PrototypeSeeker
    {
        // Four frames of a glint running up the blade (tools/gen_bolts.ps1), and a trail of
        // fading copies once it hunts (ProjectileFx).
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
            ProjectileFx.KeepTrail(Type, 6);
        }

        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.hostile = true;
            Projectile.friendly = false;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 360;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.aiStyle = -1;
        }

        // The blade spins in place before it flies.
        protected override void WindUp() => Projectile.rotation += 0.3f;

        protected override void Animate(bool windingUp) =>
            ProjectileFx.Animate(Projectile, windingUp ? 3 : 5);

        protected override byte GlowAlpha => 235;
    }
}
