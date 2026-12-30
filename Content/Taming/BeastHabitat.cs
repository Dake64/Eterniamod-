using Microsoft.Xna.Framework;

namespace Eternia.Content.Taming
{
    // Where a creature lives, for the Beastkeeper's Field Guide (D-103).
    public readonly struct BeastHabitat
    {
        // The game's own landscape of the full-screen map (TextureAssets.MapBGs), and the light it is seen in.
        public readonly int Land;
        public readonly Color Sky;

        // It hangs in the air (or in the water); the others stand on the ground.
        public readonly bool Floats;

        public BeastHabitat(int land, bool floats, Color? sky = null)
        {
            Land = land;
            Floats = floats;
            Sky = sky ?? Color.White;
        }
    }
}
