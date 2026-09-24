using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Eternia.Content.Particles
{
    // One particle of Eternia's own particle library (owner, 2026-09-24: "alguna forma de generar
    // nuestra libreria de particulas?"): a purely visual thing with a position, a velocity, a
    // colour, a size and a life in ticks. It never touches the world, the net or a save --
    // ParticleSystem keeps it, moves it and draws it on each client alone. A subclass says how it
    // moves (Update) and how it looks (Draw); CoreParticles has the built-in ones and
    // ParticleBursts the ready-made effects.
    public abstract class Particle
    {
        // The mod's pixel: every art pixel is a 2x2 block of screen pixels (the pixel-scale rule),
        // so a particle sits on that grid and moves by whole art pixels, like the sprites around it.
        public const int ArtPixel = 2;

        public Vector2 Position;
        public Vector2 Velocity;
        public Color Color = Color.White;

        // Ticks left to live; Lifetime is the life it was born with.
        public int TimeLeft;
        public int Lifetime { get; private set; }

        // 0 when it is born, 1 on its last tick.
        public float Progress => Lifetime <= 0 ? 1f : 1f - TimeLeft / (float)Lifetime;

        // Drawn as light that adds up (sparks, glows, rings) rather than paint that covers (smoke).
        public virtual bool Additive => false;

        internal void Begin()
        {
            Lifetime = TimeLeft;
        }

        public virtual void Update()
        {
            Position += Velocity;
        }

        public abstract void Draw(SpriteBatch spriteBatch, Vector2 screenPosition);

        // A screen point on the art-pixel grid.
        public static Vector2 Snap(Vector2 screenPoint)
        {
            return new Vector2(
                (float)Math.Floor(screenPoint.X / ArtPixel) * ArtPixel,
                (float)Math.Floor(screenPoint.Y / ArtPixel) * ArtPixel);
        }
    }
}
