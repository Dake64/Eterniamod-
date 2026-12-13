using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Eternia.Content.Projectiles;

namespace Eternia.Content.Particles
{
    // A four-pointed glint of art pixels (D-065): a star's twinkle, a photon's flash. It flares out
    // at once and shrinks by whole art pixels as it fades; Diagonal turns it 45 degrees. Drawn by
    // ShotFx.Flare, the same glint a shot draws on itself.
    public class FlareParticle : Particle
    {
        public int Arm = 3;
        public bool Diagonal;

        public override bool Additive => true;

        public FlareParticle(Vector2 position, Color color, int arm, int life, bool diagonal = false)
        {
            Position = position;
            Color = color;
            Arm = Math.Max(0, arm);
            TimeLeft = life;
            Diagonal = diagonal;
        }

        public override void Draw(SpriteBatch spriteBatch, Vector2 screenPosition)
        {
            int arm = (int)Math.Round(Arm * (1f - Progress));
            ShotFx.Flare(spriteBatch, Position, screenPosition, Color, arm, 1f - Progress * Progress, Diagonal);
        }
    }
}
