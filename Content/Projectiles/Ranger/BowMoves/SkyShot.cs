using System;
using Microsoft.Xna.Framework;
using Terraria;

namespace Eternia.Content.Projectiles.Ranger.BowMoves
{
    // SHOT AT THE SKY (D-077, 2026-12-24): it goes up out of sight and comes down on a place, over whatever wall
    // or roof is between. ai[0], ai[1] the place; ai[2] ticks it waits up there besides.
    public abstract class SkyShot : BowSpell
    {
        protected abstract int Rises { get; }

        // How fast it comes down, and from how high.
        protected virtual float Falls => 26f;

        protected virtual float High => 700f;

        // How far to one side it starts its fall (it slants).
        protected virtual float Slant => 0f;

        protected Vector2 Place => new Vector2(Projectile.ai[0], Projectile.ai[1]);

        private int Turns => Rises + (int)Projectile.ai[2];

        protected bool Falling => Age > Turns;

        protected bool Away => !Falling && Age > Rises;

        protected override int Lasts => 400;

        protected override int Size => 12;

        // (it strikes what is by the place, not what flies over it)
        public override bool? CanDamage() => Falling && Projectile.Center.Y > Place.Y - 220f ? null : false;

        public override bool ShouldUpdatePosition() => !Away;

        protected override void Lives()
        {
            if (Age == Turns + 1)
            {
                Projectile.Center = Place + new Vector2(-Slant, -High);
                Projectile.velocity = (Place - Projectile.Center).SafeNormalize(Vector2.UnitY) * Falls;
            }

            // the last stretch: now it meets the ground
            Projectile.tileCollide = Falling && Projectile.Center.Y > Place.Y - 44f;

            if (Projectile.velocity != Vector2.Zero)
            {
                Projectile.rotation = Projectile.velocity.ToRotation();
            }

            if (Falling && Projectile.Center.Y > Place.Y + 420f)
            {
                Projectile.Kill();
                return;
            }

            Flies();
        }

        protected virtual void Flies() { }

        // It pales as it goes up.
        protected float Seen => Falling ? 1f : MathHelper.Clamp(1.4f - Age / (float)Math.Max(1, Rises), 0f, 1f);
    }
}
