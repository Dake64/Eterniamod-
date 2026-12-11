using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;

namespace Eternia.Content.Projectiles.Bosses
{
    // Whose shot this is, and so its colour (2026-12-11). The shots were all ice-blue, the old
    // machine's colour; now each Prototype fires its own: Prototype-01, the Failed Vessel, violet
    // like its core and its flames (D-056); Prototype-02, the Vessel Repaired, gold (D-057). The
    // boss writes which one fired into the shot's ai[2] when it spawns it -- Terraria sends ai[2]
    // with the shot, so every client paints it the same. The sprites are drawn in pale greys
    // (tools/gen_bolts.ps1) and take these colours as their tint.
    public static class PrototypeShotColors
    {
        public const float Failed = 0f;
        public const float Repaired = 1f;

        public static bool IsRepaired(Projectile projectile) => projectile.ai[2] >= 0.5f;

        // The shot's body, with its own alpha (how additive it draws).
        public static Color Glow(Projectile projectile, byte alpha)
        {
            Color color = IsRepaired(projectile) ? new Color(255, 200, 90) : new Color(190, 110, 255);
            color.A = alpha;
            return color;
        }

        // Its sparks and bursts: a step brighter than the body.
        public static Color Spark(Projectile projectile) =>
            IsRepaired(projectile) ? new Color(255, 230, 140) : new Color(215, 123, 255);

        public static int Dust(Projectile projectile) =>
            IsRepaired(projectile) ? DustID.GoldFlame : DustID.PurpleTorch;

        public static Vector3 Light(Projectile projectile) =>
            IsRepaired(projectile) ? new Vector3(0.9f, 0.7f, 0.25f) : new Vector3(0.55f, 0.25f, 0.9f);
    }
}
