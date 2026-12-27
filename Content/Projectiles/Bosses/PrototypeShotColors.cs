using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;

namespace Eternia.Content.Projectiles.Bosses
{
    // Whose shot this is, and so its colour (2026-12-11). The shots were all ice-blue, the old
    // machine's colour; now each Prototype fires its own: Prototype-01, the Failed Vessel, violet
    // like its core and its flames (D-056); Prototype-02, the Vessel Made Whole, gold, and each of the
    // four Souls in it its own (D-097): the Warrior's embers, the Mage's blue, the Ranger's green, the
    // Summoner's rose. The
    // boss writes which one fired into the shot's ai[2] when it spawns it -- Terraria sends ai[2]
    // with the shot, so every client paints it the same. The sprites are drawn in pale greys
    // (tools/gen_bolts.ps1) and take these colours as their tint.
    public static class PrototypeShotColors
    {
        public const float Failed = 0f;
        public const float Repaired = 1f;
        public const float Warrior = 2f;
        public const float Mage = 3f;
        public const float Ranger = 4f;
        public const float Summoner = 5f;

        // body, spark, light; the dust of each beside them
        private static readonly Color[] Bodies =
        {
            new Color(190, 110, 255), new Color(255, 200, 90), new Color(255, 118, 48), new Color(70, 170, 255), new Color(110, 235, 80), new Color(240, 100, 226)
        };

        private static readonly Color[] Sparks =
        {
            new Color(215, 123, 255), new Color(255, 230, 140), new Color(255, 186, 104), new Color(160, 226, 255), new Color(196, 255, 146), new Color(255, 178, 242)
        };

        private static readonly Vector3[] Lights =
        {
            new Vector3(0.55f, 0.25f, 0.9f), new Vector3(0.9f, 0.7f, 0.25f), new Vector3(0.95f, 0.45f, 0.15f), new Vector3(0.2f, 0.5f, 0.95f), new Vector3(0.35f, 0.85f, 0.25f), new Vector3(0.85f, 0.3f, 0.8f)
        };

        private static readonly int[] Dusts =
        {
            DustID.PurpleTorch, DustID.GoldFlame, DustID.Torch, DustID.IceTorch, DustID.GreenTorch, DustID.PinkTorch
        };

        private static int Whose(Projectile projectile) => (int)MathHelper.Clamp(projectile.ai[2] + 0.5f, 0f, Bodies.Length - 1f);

        // One of them, by its number (what the boss draws in the colour of the shots it is about to fire).
        public static Color Of(float whose) => Bodies[(int)whose];
        public static Color SparkOf(float whose) => Sparks[(int)whose];

        // The shot's body, with its own alpha (how additive it draws).
        public static Color Glow(Projectile projectile, byte alpha)
        {
            Color color = Bodies[Whose(projectile)];
            color.A = alpha;
            return color;
        }

        // Its sparks and bursts: a step brighter than the body.
        public static Color Spark(Projectile projectile) => Sparks[Whose(projectile)];

        public static int Dust(Projectile projectile) => Dusts[Whose(projectile)];

        public static Vector3 Light(Projectile projectile) => Lights[Whose(projectile)];
    }
}
