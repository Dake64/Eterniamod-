using Microsoft.Xna.Framework;

using Terraria;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Warrior;

namespace Eternia.Content.Projectiles.Guardian
{
    // WHAT STOPS A SHOT (D-077, the shields): the Holy Shield's dome, the Plaguebringer's roots, the
    // Aegis's petals. Only the small ones in flight (ReturnedShot.CanTurn), never a beam or a blast.
    // Every machine looks for itself, and the one that keeps the shot ends it for all (Projectile.Kill
    // tells the rest); meanwhile nobody else sees it go on.
    public static class ShotWard
    {
        public static bool Stops(Projectile shot) => ReturnedShot.CanTurn(shot);

        public static void Break(Projectile shot, Color color)
        {
            if (!Main.dedServ)
            {
                ParticleBursts.Sparks(shot.Center, Color.Lerp(color, Color.White, 0.4f), 6, 3f, 16);
                ParticleBursts.Ring(shot.Center, color, 4f, 18f, 12, 2);
            }

            if (shot.owner == Main.myPlayer)
            {
                shot.Kill();
            }
            else
            {
                shot.active = false;
            }
        }
    }
}
