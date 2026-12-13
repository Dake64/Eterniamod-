using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;

using Eternia.Content.Projectiles;

namespace Eternia.Content.Particles
{
    // A crackle of lightning from one point to another (D-065): a jagged line of art pixels, pinned at
    // both ends, that changes shape every other tick and fades out. Drawn by ShotFx.Arc.
    public class ArcParticle : Particle
    {
        public Vector2 To;
        public float Jag = 8f;
        public int Width = 1;

        private int seed;

        public override bool Additive => true;

        public ArcParticle(Vector2 from, Vector2 to, Color color, int life, float jag = 8f, int width = 1)
        {
            Position = from;
            To = to;
            Color = color;
            TimeLeft = life;
            Jag = jag;
            Width = width;
            seed = Main.rand.Next(100000);
        }

        public override void Update()
        {
            if (TimeLeft % 2 == 0)
            {
                seed += 7919;
            }
        }

        public override void Draw(SpriteBatch spriteBatch, Vector2 screenPosition)
        {
            ShotFx.Arc(spriteBatch, Position, To, screenPosition, Color, Jag, seed, 1f - Progress, Width);
        }
    }
}
