using Microsoft.Xna.Framework;

namespace Eternia.Content.NPCs.Mythic
{
    // WRITTEN BY tools/gen_beasts.js: do not edit it by hand, paint the beasts again.
    // Each sheet: its file, how tall a frame is, the row its feet stand on, its body (the hitbox), and the points its shots
    // are born at, from the middle of the body, facing left (the Manticore: the sting, the mouth; the Hydra: its three heads).
    public static class BeastSheets
    {
        public static readonly BeastSheet Griffin = new BeastSheet("Griffin", 210, 164, 144, 84,
            new Vector2(-78f, 24f));

        public static readonly BeastSheet GriffinTamed = new BeastSheet("Griffin_Tamed", 120, 92, 78, 46,
            new Vector2(-43f, 13f));

        public static readonly BeastSheet Manticore = new BeastSheet("Manticore", 182, 170, 154, 88,
            new Vector2(-4f, -20f), new Vector2(-78f, -8f));

        public static readonly BeastSheet ManticoreTamed = new BeastSheet("Manticore_Tamed", 106, 96, 84, 48,
            new Vector2(-3f, -11f), new Vector2(-43f, -4f));

        public static readonly BeastSheet Phoenix = new BeastSheet("Phoenix", 246, 162, 136, 76,
            new Vector2(-73f, 22f));

        public static readonly BeastSheet PhoenixTamed = new BeastSheet("Phoenix_Tamed", 134, 88, 74, 42,
            new Vector2(-40f, 13f));

        public static readonly BeastSheet Hydra = new BeastSheet("Hydra", 234, 214, 218, 142,
            new Vector2(-149f, 31f), new Vector2(-135f, -42f), new Vector2(-81f, -71f));

        public static readonly BeastSheet HydraTamed = new BeastSheet("Hydra_Tamed", 120, 106, 106, 70,
            new Vector2(-73f, 17f), new Vector2(-66f, -19f), new Vector2(-40f, -33f));

        public static readonly BeastSheet StarDragon = new BeastSheet("StarDragon", 322, 240, 248, 110,
            new Vector2(-129f, 14f));

        public static readonly BeastSheet StarDragonTamed = new BeastSheet("StarDragon_Tamed", 154, 114, 112, 50,
            new Vector2(-58f, 6f));
    }
}
