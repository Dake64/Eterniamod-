using Terraria;

namespace Eternia.Content.Projectiles.Bosses
{
    // Prototype-01's soul wisps (D-056, 2026-12-11): the Failed Vessel cannot hold the Eternal's
    // soul, and what leaks out burns as violet wisps that stand flickering for a moment and then
    // hunt you (PrototypeSeeker). They replace the energy drones, which were a machine's.
    public class PrototypeSoulWisp : PrototypeSeeker
    {
        // Four frames of a flickering flame (tools/gen_bolts.ps1), and a trail of fading copies
        // once it hunts (ProjectileFx).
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

        // The flame stands upright, leaning a little with its drift, while it gathers.
        protected override void WindUp() => Projectile.rotation = Projectile.velocity.X * 0.08f;

        // A flame flickers quickly the whole time, faster while it gathers.
        protected override void Animate(bool windingUp) =>
            ProjectileFx.Animate(Projectile, windingUp ? 3 : 4);

        protected override byte GlowAlpha => 140;
    }
}
